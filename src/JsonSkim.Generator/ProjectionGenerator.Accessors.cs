using Microsoft.CodeAnalysis;

namespace JsonSkim.Generator;

public sealed partial class ProjectionGenerator
{
    private sealed partial class Emitter
    {
        private readonly List<IMethodSymbol> accessors = new();

        private static IEnumerable<INamedTypeSymbol> DeclaringTypes(INamedTypeSymbol type)
        {
            if (type.ContainingType != null)
                foreach (var outer in DeclaringTypes(type.ContainingType)) yield return outer;
            yield return type;
        }

        // UnsafeAccessor binds against the declaring type's open signature. Mirror its generic
        // parameters on the helper, then specialize the helper at each generated call site.
        private string Accessor(IMethodSymbol method)
        {
            var definition = method.OriginalDefinition;
            int id = accessors.FindIndex(m => SymbolEqualityComparer.Default.Equals(m, definition));
            if (id < 0)
            {
                id = accessors.Count;
                accessors.Add(definition);
            }
            return $"{PrivateName("__JsonSkimAccess", id)}{TypeArguments(DeclaringTypes(method.ContainingType).SelectMany(t => t.TypeArguments).Select(TypeName))}.Invoke";
        }

        private static string TypeArguments(IEnumerable<string> names)
        {
            string args = string.Join(", ", names);
            return args.Length == 0 ? "" : "<" + args + ">";
        }

        private void EmitAccessors()
        {
            for (int i = 0; i < accessors.Count; i++)
            {
                var method = accessors[i];
                var owner = method.ContainingType;
                var parameters = DeclaringTypes(owner).SelectMany(t => t.TypeParameters).ToArray();
                if (parameters.Select(p => p.Name).Distinct().Count() != parameters.Length)
                    throw new ContractException(owner, $"Nested type '{owner}' reuses a generic parameter name in its enclosing type.");
                string header = $"private static class {PrivateName("__JsonSkimAccess", i)}{TypeArguments(parameters.Select(p => "@" + p.Name))}";
                foreach (var p in parameters)
                {
                    var constraints = new List<string>();
                    if (p.HasUnmanagedTypeConstraint) constraints.Add("unmanaged");
                    else if (p.HasValueTypeConstraint) constraints.Add("struct");
                    else if (p.HasReferenceTypeConstraint) constraints.Add("class");
                    else if (p.HasNotNullConstraint) constraints.Add("notnull");
                    constraints.AddRange(p.ConstraintTypes.Select(TypeName));
                    if (p.HasConstructorConstraint && !p.HasValueTypeConstraint && !p.HasUnmanagedTypeConstraint) constraints.Add("new()");
                    if (constraints.Count > 0) header += $" where @{p.Name} : {string.Join(", ", constraints)}";
                }
                Open(header);
                const string runtime = "global::System.Runtime.CompilerServices.";
                bool constructor = method.MethodKind == MethodKind.Constructor;
                string kind = constructor ? "Constructor" : $"Method, Name = {Microsoft.CodeAnalysis.CSharp.SymbolDisplay.FormatLiteral(method.MetadataName, true)}";
                Line($"[{runtime}UnsafeAccessor({runtime}UnsafeAccessorKind.{kind})]");
                var args = new List<string>();
                if (!constructor) args.Add($"{(owner.IsValueType ? "ref " : "")}{TypeName(owner)} instance");
                args.AddRange(method.Parameters.Select(p => $"{TypeName(p.Type)} arg{p.Ordinal}"));
                Line($"internal static extern {(constructor ? TypeName(owner) : "void")} Invoke({string.Join(", ", args)});");
                Close();
            }
        }
    }
}
