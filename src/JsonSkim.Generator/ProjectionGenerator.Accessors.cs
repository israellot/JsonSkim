using Microsoft.CodeAnalysis;

namespace JsonSkim.Generator;

public sealed partial class ProjectionGenerator
{
    private sealed partial class Binder
    {
        private static IEnumerable<INamedTypeSymbol> DeclaringTypes(INamedTypeSymbol type)
        {
            if (type.ContainingType != null)
                foreach (var outer in DeclaringTypes(type.ContainingType)) yield return outer;
            yield return type;
        }

        // UnsafeAccessor binds against the declaring type's open signature. Mirror its generic
        // parameters on the helper, then specialize the helper at each generated call site.
        private CodeReference Accessor(IMethodSymbol method, string suffix = "")
        {
            var arguments = DeclaringTypes(method.ContainingType).SelectMany(t => t.TypeArguments).Select(TypeName);
            return new CodeReference(TypeArguments(arguments) + ".Invoke" + suffix, BindAccessor(method.OriginalDefinition));
        }

        private static string TypeArguments(IEnumerable<string> names)
        {
            string args = string.Join(", ", names);
            return args.Length == 0 ? "" : "<" + args + ">";
        }

        private static AccessorDeclaration BindAccessor(IMethodSymbol method)
        {
            var owner = method.ContainingType;
            var parameters = DeclaringTypes(owner).SelectMany(t => t.TypeParameters).ToArray();
            if (parameters.Select(p => p.Name).Distinct().Count() != parameters.Length)
                throw new ContractException(owner, Rules.ShadowedTypeParameter, owner);
            string header = TypeArguments(parameters.Select(p => "@" + p.Name));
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
            const string runtime = "global::System.Runtime.CompilerServices.";
            bool constructor = method.MethodKind == MethodKind.Constructor;
            string kind = constructor ? "Constructor" :
                $"Method, Name = {Microsoft.CodeAnalysis.CSharp.SymbolDisplay.FormatLiteral(method.MetadataName, true)}";
            string attribute = $"[{runtime}UnsafeAccessor({runtime}UnsafeAccessorKind.{kind})]";
            var args = new List<string>();
            if (!constructor) args.Add($"{(owner.IsValueType ? "ref " : "")}{TypeName(owner)} instance");
            args.AddRange(method.Parameters.Select(p => $"{TypeName(p.Type)} arg{p.Ordinal}"));
            return new AccessorDeclaration(header, attribute,
                $"internal static extern {(constructor ? TypeName(owner) : "void")} Invoke({string.Join(", ", args)});");
        }
    }
}
