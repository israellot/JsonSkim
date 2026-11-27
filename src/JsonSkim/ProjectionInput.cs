using System.Buffers;
using System.ComponentModel;
using System.Text;
using System.Text.Json;

namespace JsonSkim;

/// <summary>Temporary UTF-8 storage for a generated UTF-16 entry point.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly ref struct ProjectionInput
{
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);

    /// <summary>Gets the transcoded JSON bytes.</summary>
    public ReadOnlySpan<byte> Bytes { get; }

    /// <summary>Encodes the input into caller-provided scratch space or an owned array.</summary>
    public ProjectionInput(ReadOnlySpan<char> json, Span<byte> scratch)
    {
        int length = ByteCount(json);
        var storage = length <= scratch.Length ? scratch : new byte[length];
        Bytes = storage[..Encode(json, storage)];
    }

    /// <summary>Completes use of the input. Its backing storage is owned by the caller or the GC.</summary>
    public void Dispose() { }

    /// <summary>Transcodes and decodes one document within the lifetime of its temporary storage.</summary>
    public static T Decode<T>(ReadOnlySpan<char> json, int maxDepth, Func<ReadOnlySpan<byte>, int, T> decode)
    {
        ArgumentNullException.ThrowIfNull(decode);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDepth);
        int length = ByteCount(json);
        byte[]? rented = null;
        Span<byte> storage = length <= 512 ? stackalloc byte[length] : (rented = ArrayPool<byte>.Shared.Rent(length));
        try
        {
            int written = Encode(json, storage[..length]);
            return decode(storage[..written], maxDepth);
        }
        finally
        {
            if (rented != null)
            {
                storage[..length].Clear();
                ArrayPool<byte>.Shared.Return(rented);
            }
        }
    }

    private static int ByteCount(ReadOnlySpan<char> json)
    {
        try { return StrictUtf8.GetByteCount(json); }
        catch (EncoderFallbackException error) { throw new JsonException($"Invalid UTF-16 at character {error.Index}.", error); }
    }

    private static int Encode(ReadOnlySpan<char> json, Span<byte> storage)
    {
        try { return StrictUtf8.GetBytes(json, storage); }
        catch (EncoderFallbackException error) { throw new JsonException($"Invalid UTF-16 at character {error.Index}.", error); }
    }
}
