using Microsoft.CodeAnalysis;

namespace JsonSkim.Generator;

public sealed partial class JsonSkimGenerator
{
    private static class Rules
    {
        internal static readonly DiagnosticDescriptor UnsupportedType = new(
            "JSONSKIM001", "Unsupported model type",
            "Type '{0}' on '{1}' is unsupported for direct deserialization",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor InvalidParserName = new(
            "JSONSKIM002", "Invalid parser name",
            "Invalid JsonSkim parser name '{0}'",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor InvalidNamespace = new(
            "JSONSKIM003", "Invalid parser namespace",
            "Invalid JsonSkim root namespace '{0}'",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor ParserConflict = new(
            "JSONSKIM004", "Parser name already in use",
            "JsonSkim parser name '{0}' is already declared",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor MissingRoot = new(
            "JSONSKIM005", "Missing assembly root",
            "An assembly registration requires a closed root type",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor MisplacedRoot = new(
            "JSONSKIM006", "Invalid model registration",
            "Annotate the model with [JsonSkimSerializable], or register a closed type on the assembly",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor OpenRoot = new(
            "JSONSKIM007", "Open generic registration",
            "JsonSkim registration '{0}' must be a closed type",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor InaccessibleType = new(
            "JSONSKIM008", "Inaccessible decoder type",
            "Type '{0}' must be closed and accessible to the generated parser",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor InvalidModel = new(
            "JSONSKIM009", "Invalid model declaration",
            "'{0}' must be concrete and accessible to the generated parser",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor AmbiguousConstructor = new(
            "JSONSKIM010", "Invalid JSON constructor",
            "'{0}' needs an unambiguous accessible JSON constructor",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor CollectionConstructor = new(
            "JSONSKIM011", "Invalid collection constructor",
            "Collection '{0}' needs an accessible parameterless constructor",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor RequiredCollectionMember = new(
            "JSONSKIM012", "Required collection member",
            "Collection '{0}' needs a constructor marked [SetsRequiredMembers] because only its entries are read from JSON",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor ExcludedRequiredMember = new(
            "JSONSKIM013", "Required member excluded",
            "Required member '{0}' needs [JsonInclude], [DataMember], or a constructor marked [SetsRequiredMembers] for a C# required member",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor InaccessibleMember = new(
            "JSONSKIM014", "Inaccessible included member",
            "{0} of '{1}' is inaccessible to the generated parser",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor NullPropertyName = new(
            "JSONSKIM015", "Null JSON name",
            "'{0}' has a null JSON property name",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor UnboundParameter = new(
            "JSONSKIM016", "Unbound constructor parameter",
            "Constructor parameter '{0}' must match one CLR member by name and type",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor UnreadableRequiredMember = new(
            "JSONSKIM017", "Unreadable required member",
            "Required member '{0}' must be readable from JSON",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor DuplicateName = new(
            "JSONSKIM018", "Duplicate JSON name",
            "Duplicate JSON property name '{0}' in '{1}'",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor NoBindableMembers = new(
            "JSONSKIM019", "No bindable members",
            "'{0}' has no bindable JSON members. Use a writable member or a matching constructor parameter, " +
            "or mark intentionally omitted members with [JsonIgnore].",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor UnsupportedAttribute = new(
            "JSONSKIM020", "Unsupported JSON attribute",
            "'{0}' uses unsupported {1}",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor UnsupportedCallback = new(
            "JSONSKIM021", "Unsupported JSON callback",
            "'{0}' uses unsupported deserialization callbacks",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor ExpandingRecursion = new(
            "JSONSKIM022", "Expanding generic recursion",
            "Recursive generic model '{0}' changes the type arguments of '{1}'",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor ShadowedTypeParameter = new(
            "JSONSKIM023", "Ambiguous generic parameter",
            "Nested type '{0}' reuses a generic parameter name in its enclosing type",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor UnsupportedDefault = new(
            "JSONSKIM024", "Unsupported parameter default",
            "Unsupported constructor default for '{0}'",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor FacadeDeclaration = new(
            "JSONSKIM025", "Parser declaration failed",
            "Cannot declare the JsonSkim parser '{0}'",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor InvalidPropertyName = new(
            "JSONSKIM026", "Invalid Unicode in JSON property name",
            "The JSON property name on '{0}' contains an unpaired UTF-16 surrogate",
            "JsonSkim", DiagnosticSeverity.Error, true);

        internal static readonly DiagnosticDescriptor InvalidDataMember = new(
            "JSONSKIM027", "Unbindable data member",
            "Data member '{0}' must be an instance field or non-indexed property with a writable value or a matching constructor parameter",
            "JsonSkim", DiagnosticSeverity.Error, true);
    }

    private sealed class ContractException(ISymbol symbol, DiagnosticDescriptor rule, params object[] arguments) : Exception
    {
        public Location? Location { get; } = symbol.Locations.FirstOrDefault(l => l.IsInSource);

        public Diagnostic At(Location? site, IEnumerable<Location>? related = null) =>
            Diagnostic.Create(rule, site, related, null, arguments);
    }
}
