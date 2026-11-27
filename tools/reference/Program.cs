using System.Globalization;
using System.Text;
using System.Text.Json;
using IsraelLot.SimdJson;

if (args.Length == 2 && args[1] == "--projections")
    return ProjectionConformance.Check(File.ReadLines(args[0]));

if (args.Length is < 1 or > 2 || (args.Length == 2 && args[1] != "--borrowed"))
    return 2;

bool borrowed = args.Length == 2;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
using var output = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false));
foreach (var path in File.ReadLines(args[0]))
{
    byte[] input = File.ReadAllBytes(path);
    if (borrowed)
    {
        if (SimdJsonDocument.TryParseBorrowed(input, out var document, out _))
        {
            using (document)
                WriteValue(document.Root, output);
        }
        else
            output.Write('!');
    }
    else if (SimdJsonDocument.TryParse(input, out var owned, out _))
        WriteValue(owned.Root, output);
    else
        output.Write('!');
    output.WriteLine();
}
return 0;

static void WriteValue(SimdJsonElement value, TextWriter output)
{
    switch (value.ValueKind)
    {
        case JsonValueKind.Array:
            output.Write("[ ");
            foreach (var child in value.EnumerateArray())
                WriteValue(child, output);
            output.Write("] ");
            break;
        case JsonValueKind.Object:
            output.Write("{ ");
            foreach (var property in value.EnumerateObject())
            {
                WriteText('K', property.Name, output);
                WriteValue(property.Value, output);
            }
            output.Write("} ");
            break;
        case JsonValueKind.String:
            WriteText('S', value.GetString(), output);
            break;
        case JsonValueKind.Number:
            switch (value.NumberKind)
            {
                case SimdJsonNumberKind.Int64:
                    output.Write($"I{value.GetInt64()} ");
                    break;
                case SimdJsonNumberKind.UInt64:
                    output.Write($"U{value.GetUInt64()} ");
                    break;
                case SimdJsonNumberKind.Double:
                    output.Write($"D{BitConverter.DoubleToUInt64Bits(value.GetDouble()):X16} ");
                    break;
                default:
                    throw new InvalidOperationException($"Unexpected number kind {value.NumberKind}");
            }
            break;
        case JsonValueKind.True:
        case JsonValueKind.False:
            output.Write(value.GetBoolean() ? "true " : "false ");
            break;
        case JsonValueKind.Null:
            output.Write("null ");
            break;
        default:
            throw new InvalidOperationException($"Unexpected value kind {value.ValueKind}");
    }
}

static void WriteText(char tag, string text, TextWriter output)
{
    output.Write(tag);
    output.Write(Convert.ToHexString(Encoding.UTF8.GetBytes(text)));
    output.Write(' ');
}
