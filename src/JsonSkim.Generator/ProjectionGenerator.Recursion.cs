using Microsoft.CodeAnalysis;

namespace JsonSkim.Generator;

public sealed partial class ProjectionGenerator
{
    private sealed partial class Binder
    {
        // Replay the reader path using the ancestor's type parameters. For example,
        // Chain<T,U> -> Chain<U,int> forwards U and drops T. Node<T> -> Node<List<T>>
        // wraps T and feeds it back into its own slot, creating unbounded readers.
        private bool ExpandsOnCycle(int ancestor, int parent, ISymbol member)
        {
            var path = new Stack<ISymbol>();
            path.Push(member);
            for (int i = parent; i != ancestor; i = origins[i].Parent)
                path.Push(origins[i].Via);

            var definition = (INamedTypeSymbol)readers[ancestor].OriginalDefinition;
            ITypeSymbol? projected = definition;
            foreach (var step in path)
            {
                projected = ProjectChild(projected, step);
                if (projected == null) return true;
            }
            if (projected is not INamedTypeSymbol next ||
                !SymbolEqualityComparer.Default.Equals(next.OriginalDefinition, definition))
                return true;

            var parameters = DeclaringTypes(definition).SelectMany(t => t.TypeParameters).ToArray();
            var arguments = DeclaringTypes(next).SelectMany(t => t.TypeArguments).ToArray();
            for (int slot = 0; slot < arguments.Length; slot++)
            {
                for (int source = 0; source < parameters.Length; source++)
                {
                    // A nested argument can grow indefinitely only if its source
                    // also depends (directly or transitively) on the destination.
                    if (ContainsTypeArgument(arguments[slot], parameters[source]) &&
                        DependsOn(source, slot, new HashSet<int>()))
                        return true;
                }
            }
            return false;

            bool DependsOn(int slot, int target, HashSet<int> visited)
            {
                if (slot == target) return true;
                if (!visited.Add(slot)) return false;
                for (int i = 0; i < parameters.Length; i++)
                {
                    if ((SymbolEqualityComparer.Default.Equals(arguments[slot], parameters[i]) ||
                        ContainsTypeArgument(arguments[slot], parameters[i])) && DependsOn(i, target, visited))
                        return true;
                }
                return false;
            }
        }

        private ITypeSymbol? ProjectChild(ITypeSymbol parent, ISymbol step)
        {
            ITypeSymbol? child = null;
            if (step is IPropertySymbol or IFieldSymbol)
            {
                for (var type = parent as INamedTypeSymbol; type != null; type = type.BaseType)
                {
                    if (!SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, step.ContainingType.OriginalDefinition))
                        continue;
                    var member = type.GetMembers(step.Name).FirstOrDefault(m =>
                        SymbolEqualityComparer.Default.Equals(m.OriginalDefinition, step.OriginalDefinition));
                    child = member switch { IPropertySymbol p => p.Type, IFieldSymbol f => f.Type, _ => null };
                    break;
                }
            }
            else if (parent is IArrayTypeSymbol array) child = array.ElementType;
            else if (framework.CollectionBase(parent) is { } collection) child = collection.TypeArguments.Last();

            return child is INamedTypeSymbol nullable && nullable.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T
                ? nullable.TypeArguments[0] : child;
        }
    }
}
