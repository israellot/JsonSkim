using Microsoft.CodeAnalysis;

namespace JsonSlim.Generator;

public sealed partial class JsonSlimGenerator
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
        private CodeReference Accessor(ISymbol member, string suffix = "")
        {
            var arguments = DeclaringTypes(member.ContainingType).SelectMany(t => t.TypeArguments).Select(TypeName);
            return new CodeReference(TypeArguments(arguments) + ".Invoke" + suffix, BindAccessor(member.OriginalDefinition));
        }

        private static string TypeArguments(IEnumerable<string> names)
        {
            string args = string.Join(", ", names);
            return args.Length == 0 ? "" : "<" + args + ">";
        }

        private static AccessorDeclaration BindAccessor(ISymbol member)
        {
            var owner = member.ContainingType;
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
            string receiver = $"{(owner.IsValueType ? "ref " : "")}{TypeName(owner)} instance";
            string name = Microsoft.CodeAnalysis.CSharp.SymbolDisplay.FormatLiteral(member.MetadataName, true);
            if (member is IFieldSymbol field)
                return new AccessorDeclaration(header, $"[{runtime}UnsafeAccessor({runtime}UnsafeAccessorKind.Field, Name = {name})]",
                    $"internal static extern ref {TypeName(field.Type)} Invoke({receiver});");

            var method = (IMethodSymbol)member;
            bool constructor = method.MethodKind == MethodKind.Constructor;
            string kind = constructor ? "Constructor" : $"Method, Name = {name}";
            string attribute = $"[{runtime}UnsafeAccessor({runtime}UnsafeAccessorKind.{kind})]";
            var args = new List<string>();
            if (!constructor) args.Add(receiver);
            args.AddRange(method.Parameters.Select(p => $"{TypeName(p.Type)} arg{p.Ordinal}"));
            return new AccessorDeclaration(header, attribute,
                $"internal static extern {(constructor ? TypeName(owner) : "void")} Invoke({string.Join(", ", args)});");
        }
    }
}
