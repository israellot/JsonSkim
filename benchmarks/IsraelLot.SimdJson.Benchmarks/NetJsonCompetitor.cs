using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;

internal static class NetJsonCompetitor
{
    private static readonly UTF8Encoding Utf8 = new(false, true);

    static NetJsonCompetitor()
    {
        NetJSON.NetJSON.SerializeAs = static member =>
            member.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? member.Name;
    }

    // NetJSON accepts UTF-16 text. The input conversion is part of the measured operation.
    internal static T Read<T>(ReadOnlySpan<byte> utf8) =>
        NetJSON.NetJSON.Deserialize<T>(Utf8.GetString(utf8));
}
