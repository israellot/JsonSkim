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
    private readonly byte[]? rented;
    /// <summary>Gets the transcoded JSON bytes.</summary>
    public ReadOnlySpan<byte> Bytes { get; }

    /// <summary>Encodes the input into the supplied scratch space or a rented array.</summary>
    public ProjectionInput(ReadOnlySpan<char> json, Span<byte> scratch)
    {
        try
        {
            int size = StrictUtf8.GetByteCount(json);
            var storage = size <= scratch.Length ? scratch : (rented = ArrayPool<byte>.Shared.Rent(size));
            int length = StrictUtf8.GetBytes(json, storage);
            Bytes = storage[..length];
        }
        catch (EncoderFallbackException error)
        {
            Dispose();
            throw new JsonException($"Invalid UTF-16 at character {error.Index}.", error);
        }
    }

    /// <summary>Returns any rented backing array. The bytes can no longer be used after disposal.</summary>
    public void Dispose()
    {
        if (rented != null) ArrayPool<byte>.Shared.Return(rented);
    }
}
