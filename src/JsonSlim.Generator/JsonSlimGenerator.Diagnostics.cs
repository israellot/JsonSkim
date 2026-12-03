using Microsoft.CodeAnalysis;

namespace JsonSlim.Generator;

public sealed partial class JsonSlimGenerator
{
    private static class Rules
    {
        internal static readonly DiagnosticDescriptor UnsupportedType = new(
            "JSONSLIM001", "Unsupported model type",
            "Type '{0}' on '{1}' is unsupported for direct deserialization",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor InvalidParserName = new(
            "JSONSLIM002", "Invalid parser name",
            "Invalid JsonSlim parser name '{0}'",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor InvalidNamespace = new(
            "JSONSLIM003", "Invalid parser namespace",
            "Invalid JsonSlim root namespace '{0}'",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor ParserConflict = new(
            "JSONSLIM004", "Parser name already in use",
            "JsonSlim parser name '{0}' is already declared",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor MissingRoot = new(
            "JSONSLIM005", "Missing assembly root",
            "An assembly registration requires a closed root type",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor MisplacedRoot = new(
            "JSONSLIM006", "Invalid model registration",
            "Annotate the model with [JsonSlimSerializable], or register a closed type on the assembly",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor OpenRoot = new(
            "JSONSLIM007", "Open generic registration",
            "JsonSlim registration '{0}' must be a closed type",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor InaccessibleType = new(
            "JSONSLIM008", "Inaccessible decoder type",
            "Type '{0}' must be closed and accessible to the generated parser",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor InvalidModel = new(
            "JSONSLIM009", "Invalid model declaration",
            "'{0}' must be concrete and accessible to the generated parser",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor AmbiguousConstructor = new(
            "JSONSLIM010", "Invalid JSON constructor",
            "'{0}' needs an unambiguous accessible JSON constructor",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor CollectionConstructor = new(
            "JSONSLIM011", "Invalid collection constructor",
            "Collection '{0}' needs an accessible parameterless constructor",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor RequiredCollectionMember = new(
            "JSONSLIM012", "Required collection member",
            "Collection '{0}' needs a constructor marked [SetsRequiredMembers] because only its entries are read from JSON",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor ExcludedRequiredMember = new(
            "JSONSLIM013", "Required member excluded",
            "Required member '{0}' needs [JsonInclude], [DataMember], or a constructor marked [SetsRequiredMembers] for a C# required member",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor InaccessibleMember = new(
            "JSONSLIM014", "Inaccessible included member",
            "{0} of '{1}' is inaccessible to the generated parser",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor NullPropertyName = new(
            "JSONSLIM015", "Null JSON name",
            "'{0}' has a null JSON property name",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor UnboundParameter = new(
            "JSONSLIM016", "Unbound constructor parameter",
            "Constructor parameter '{0}' must match one CLR member by name and type",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor UnreadableRequiredMember = new(
            "JSONSLIM017", "Unreadable required member",
            "Required member '{0}' must be readable from JSON",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor DuplicateName = new(
            "JSONSLIM018", "Duplicate JSON name",
            "Duplicate JSON property name '{0}' in '{1}'",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor NoBindableMembers = new(
            "JSONSLIM019", "No bindable members",
            "'{0}' has no bindable JSON members. Use a writable member or a matching constructor parameter, " +
            "or mark intentionally omitted members with [JsonIgnore].",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor UnsupportedAttribute = new(
            "JSONSLIM020", "Unsupported JSON attribute",
            "'{0}' uses unsupported {1}",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor UnsupportedCallback = new(
            "JSONSLIM021", "Unsupported JSON callback",
            "'{0}' uses unsupported deserialization callbacks",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor ExpandingRecursion = new(
            "JSONSLIM022", "Expanding generic recursion",
            "Recursive generic model '{0}' changes the type arguments of '{1}'",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor ShadowedTypeParameter = new(
            "JSONSLIM023", "Ambiguous generic parameter",
            "Nested type '{0}' reuses a generic parameter name in its enclosing type",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor UnsupportedDefault = new(
            "JSONSLIM024", "Unsupported parameter default",
            "Unsupported constructor default for '{0}'",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor FacadeDeclaration = new(
            "JSONSLIM025", "Parser declaration failed",
            "Cannot declare the JsonSlim parser '{0}'",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor InvalidPropertyName = new(
            "JSONSLIM026", "Invalid Unicode in JSON property name",
            "The JSON property name on '{0}' contains an unpaired UTF-16 surrogate",
            "JsonSlim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor InvalidDataMember = new(
            "JSONSLIM027", "Unbindable data member",
            "Data member '{0}' must be an instance field or non-indexed property with a writable value or a matching constructor parameter",
            "JsonSlim", DiagnosticSeverity.Error, true);
    }

    private sealed class ContractException(ISymbol symbol, DiagnosticDescriptor rule, params object[] arguments) : Exception
    {
        public Location? Location { get; } = symbol.Locations.FirstOrDefault(l => l.IsInSource);

        public Diagnostic At(Location? site, IEnumerable<Location>? related = null) =>
            Diagnostic.Create(rule, site, related, null, arguments);
    }
}
