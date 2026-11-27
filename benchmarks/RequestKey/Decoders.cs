using System.Text.Json;
using System.Text.Unicode;

namespace RequestKeyStudy;

internal interface IRequestDecoder
{
    static abstract RequestKey Decode(ReadOnlySpan<byte> json);
}

internal struct Skim : IRequestDecoder
{
    public static RequestKey Decode(ReadOnlySpan<byte> json) => JsonSkimParser.Deserialize<RequestKey>(json);
}

internal struct Framework : IRequestDecoder
{
    public static RequestKey Decode(ReadOnlySpan<byte> json) =>
        JsonSerializer.Deserialize(json, FrameworkContext.Default.RequestKey);
}

internal struct HandWritten : IRequestDecoder
{
    public static RequestKey Decode(ReadOnlySpan<byte> json)
    {
        var reader = new Utf8JsonReader(json);
        if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject) throw new JsonException();
        var result = new RequestKey();
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                if (reader.Read()) throw new JsonException();
                return result;
            }
            if (reader.TokenType != JsonTokenType.PropertyName) throw new JsonException();
            bool status = reader.ValueTextEquals("Status"u8);
            bool elapsed = !status && reader.ValueTextEquals("ElapsedUs"u8);
            if (!reader.Read()) throw new JsonException();
            if (status) result.Status = reader.GetInt32();
            else if (elapsed) result.ElapsedUs = reader.GetInt64();
            else reader.Skip();
        }
        throw new JsonException();
    }
}

// Utf8JsonReader.Skip() and STJ can leave Unicode in ignored strings unchecked.
// Charge this pass to the matched-validation controls. Also measure both stock APIs directly.
internal struct CheckedUnicode<T> : IRequestDecoder where T : struct, IRequestDecoder
{
    public static RequestKey Decode(ReadOnlySpan<byte> json)
    {
        if (!Utf8.IsValid(json)) throw new JsonException();
        // Only escaped surrogate code units require extra validation beyond JSON grammar.
        var remaining = json;
        int index;
        while ((index = remaining.IndexOf("\\u"u8)) >= 0)
        {
            remaining = remaining[(index + 2)..];
            if (!remaining.IsEmpty && (remaining[0] | 32) == 'd')
            {
                ValidateEscapedStrings(json);
                break;
            }
        }
        return T.Decode(json);
    }

    private static void ValidateEscapedStrings(ReadOnlySpan<byte> json)
    {
        var reader = new Utf8JsonReader(json);
        while (reader.Read())
            if (reader.ValueIsEscaped && reader.TokenType is JsonTokenType.String or JsonTokenType.PropertyName)
                _ = reader.GetString();
    }
}
