using System.Buffers;
using System.Security.Cryptography;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using JsonSkim;

namespace RequestKeyStudy;

public struct RequestKey
{
    public int Status { get; set; }
    public long ElapsedUs { get; set; }
}

[JsonSkimSerializable(typeof(RequestKey))]
internal static partial class SkimContext { }

[JsonSerializable(typeof(RequestKey))]
internal partial class FrameworkContext : JsonSerializerContext { }

internal sealed class RequestCorpus
{
    internal const int Count = 1024;
    internal const int Seed = 20261127;
    internal byte[][] Records { get; } = new byte[Count][];
    internal RequestKey[] Keys { get; } = new RequestKey[Count];

    internal RequestCorpus()
    {
        var orderRandom = new Random(Seed);
        var data = new Random(17);
        int[] order = [0, 1, 2, 3, 4, 5, 6];
        var buffer = new ArrayBufferWriter<byte>();
        using var writer = new Utf8JsonWriter(buffer, new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int before = 0, between = 0, after = 0, statusFirst = 0, failed = 0;
        long total = 0;
        var offsets = new List<int>(Count * 2);
        for (int i = 0; i < Count; i++)
        {
            var key = new RequestKey { Status = data.Next(5) == 0 ? 503 : 200, ElapsedUs = data.NextInt64(1, 9_000_000_000) };
            Keys[i] = key;
            if (key.Status >= 500) failed++;
            orderRandom.Shuffle(order);
            int status = Array.IndexOf(order, 0), elapsed = Array.IndexOf(order, 1), body = Array.IndexOf(order, 2);
            if (status < elapsed) statusFirst++;
            if (body < Math.Min(status, elapsed)) before++;
            else if (body > Math.Max(status, elapsed)) after++;
            else between++;

            buffer.Clear();
            writer.Reset(buffer);
            writer.WriteStartObject();
            foreach (int field in order)
            {
                if (field <= 1) offsets.Add(checked((int)(writer.BytesCommitted + writer.BytesPending)));
                switch (field)
                {
                    case 0: writer.WriteNumber("Status", key.Status); break;
                    case 1: writer.WriteNumber("ElapsedUs", key.ElapsedUs); break;
                    case 2:
                        writer.WriteStartObject("body");
                        writer.WriteNumber("Status", 418);
                        writer.WriteNumber("requestId", i);
                        writer.WriteString("message", $"ação\nreq-{i} \"{new string((char)('a' + i % 26), 512 + i % 17 * 192)}\"");
                        writer.WriteEndObject();
                        break;
                    case 3:
                        writer.WriteStartArray("samples");
                        for (int j = 0; j < 40 + i % 31; j++) writer.WriteNumberValue(i * 37 + j);
                        writer.WriteEndArray();
                        break;
                    case 4: writer.WriteString("trace", $"req/{i}/us-east/processor"); break;
                    case 5: writer.WriteBoolean("cached", i % 3 == 0); break;
                    case 6: writer.WriteString("path", $"/api/v1/items/{i}"); break;
                }
            }
            writer.WriteEndObject();
            writer.Flush();
            Records[i] = buffer.WrittenSpan.ToArray();
            total += Records[i].Length;
            digest.AppendData(Records[i]);
        }
        offsets.Sort();
        Console.WriteLine($"Corpus seed={Seed}, records={Count}, bytes={total}, failures={failed}, Status first={statusFirst}, " +
            $"body before/between/after={before}/{between}/{after}, member prefix bytes min/median/max={offsets[0]}/{offsets[offsets.Count / 2]}/{offsets[^1]}, " +
            $"SHA256={Convert.ToHexString(digest.GetHashAndReset())}");
    }
}
