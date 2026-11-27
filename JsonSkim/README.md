# JsonSkim

JsonSkim decodes selected fields from one complete UTF-8 JSON value into a statically declared .NET 10 type. A source generator emits a typed decoder for each registered root. Unknown fields are validated and skipped without building a DOM.

```csharp
using JsonSkim;
using System.Text.Json.Serialization;

var json = """{"status":503,"body":{"samples":[1,2,3]},"ElapsedUs":8100}"""u8;
RequestKey key = RequestContext.DeserializeRequestKey(json);
RequestKey[]? keys = RequestContext.DeserializeRequestKeyArray("""[{"status":200}]"""u8);

[JsonSkimSerializable(typeof(RequestKey))]
[JsonSkimSerializable(typeof(RequestKey[]))]
internal static partial class RequestContext { }

internal readonly record struct RequestKey(
    [property: JsonPropertyName("status")] int Status,
    long ElapsedUs);
```

An unmanaged result can be assigned directly to a slot in a caller's `stackalloc RequestKey[32]` span. Strings and collections own their storage and survive input-buffer reuse. A JSON array decoded to `T[]` allocates a managed array.

## Supported types

The following types work at the root, as projected members, and as collection elements.

| Family | Supported targets |
| --- | --- |
| Models | Concrete classes, structs, records, and readonly record structs with a usable construction contract |
| Collections | One-dimensional and jagged arrays, `List<T>`, `Dictionary<string,T>`, and concrete subclasses of either collection with an accessible parameterless constructor |
| Scalars | Strings, chars, booleans, signed and unsigned 8/16/32/64/128-bit integers, `Half`, `float`, `double`, and `decimal` |
| Other values | Numeric enums using their underlying integer range, `Guid`, `DateTime`, `DateTimeOffset`, `DateOnly`, `TimeOnly`, `TimeSpan`, and nullable forms of supported value types |
| Binary | `byte[]` decoded from a Base64 JSON string |

Each generated method is named `Deserialize` plus the CLR type name. For example, `int[]` generates `DeserializeInt32Array`, and `int?` generates `DeserializeNullableInt32`. Use separate contexts for roots with the same generated method name.

## Models and validation

- Input is a BOM-free JSON value in a `ReadOnlySpan<byte>`. The decoder validates the entire document, including UTF-8 and escapes in ignored values. The default nesting limit is 64. Malformed input, a missing required property, or a value incompatible with the declared type throws `JsonException`.
- Member names are case-sensitive after unescaping. Use `[JsonPropertyName]` and `[JsonIgnore]` to control the mapping. Public setters and `init` accessors are supported. Use `[JsonInclude]` for fields or accessible non-public members.
- A later duplicate supplies the final value. C# `required` and `[JsonRequired]` check presence, so an explicit `null` counts for a nullable member. A constructor marked `[SetsRequiredMembers]` satisfies C# required members. Explicit `[JsonRequired]` still checks the input.
- JsonSkim prefers a public parameterless constructor, or the sole public constructor when parameterized. Use `[JsonConstructor]` to select an accessible constructor. Its parameters bind to CLR member names case-insensitively and must match their types. JSON names can differ. Absent arguments use their optional defaults or the type's default value.
- An omitted writable or init-only member keeps the value set by its initializer or constructor. This can differ from .NET 10 source-generated System.Text.Json for omitted init-only members. For models combining constructor arguments with other setters, JsonSkim binds the arguments first and applies the setters in JSON order. When those setters are present, it traverses the object a second time.
- String enum names, collection interfaces, custom converters, polymorphic type selection, and DOM targets are outside the v1 contract. Unsupported model shapes produce generator diagnostics.

## Dictionaries and named collections

Use `Dictionary<string, T>` for an object whose names are data. Register the dictionary itself or declare it as a model property. Keys are owned strings, `{}` produces an empty dictionary, and `null` produces a null dictionary.

```csharp
using JsonSkim;

var counts = CountsContext.DeserializeStatusCounts("""{"ok":2,"OK":3}"""u8);
Console.WriteLine(counts!["ok"]); // 3

internal sealed class StatusCounts : Dictionary<string, int>
{
    public StatusCounts() : base(StringComparer.OrdinalIgnoreCase) { }
}

[JsonSkimSerializable(typeof(StatusCounts))]
internal static partial class CountsContext { }
```

A named collection is constructed as its declared type. Dictionary keys use its comparer, and each JSON member becomes an entry, including names matching extra CLR properties on the subclass. Lists preserve element order.

The NuGet package includes the generator. For development via project references, reference `JsonSkim/JsonSkim.csproj` and reference `generator/IsraelLot.SimdJson.Generator.csproj` with `OutputItemType="Analyzer"` and `ReferenceOutputAssembly="false"`.
