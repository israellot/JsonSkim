using System.Buffers;

namespace IsraelLot.SimdJson;

/// <summary>A read-only JSON document backed by caller-supplied UTF-8 memory and rented parser storage.</summary>
/// <remarks>
/// Keep the input valid and unchanged until disposal. Multiple readers may use the document concurrently.
/// Finish all reads, including use of UTF-8 views, before disposal or release of the input.
/// Disposing the document invalidates its elements, properties, and enumerators.
/// </remarks>
public sealed class BorrowedSimdJsonDocument : SimdJsonDocument, IDisposable
{
    private readonly int _entryCount;
    private readonly int _decodedCount;
    private byte[]? _exposedStrings;

    internal BorrowedSimdJsonDocument(TapeEntry[] rentedTape, int entryCount, byte[] decodedStrings,
        int decodedCount, ReadOnlyMemory<byte> source) : base(rentedTape, decodedStrings)
    {
        _entryCount = entryCount;
        _decodedCount = decodedCount;
        Source = source;
    }

    internal ReadOnlyMemory<byte> Source { get; private set; }

    internal ReadOnlySpan<byte> NumberBytes(TapeEntry entry) => Source.Span.Slice((int)entry.Data, entry.End);

    // A caller can retain a span independently of the document. Keep pool memory
    // private and take a single stable snapshot when a public escaped-text view is requested.
    internal byte[] ExposedStrings()
    {
        var existing = Volatile.Read(ref _exposedStrings);
        if (existing is not null) return existing;
        var snapshot = _strings.AsSpan(0, _decodedCount).ToArray();
        return Interlocked.CompareExchange(ref _exposedStrings, snapshot, null) ?? snapshot;
    }

    /// <summary>Returns rented buffers. The caller can then reuse or release its input.</summary>
    public void Dispose()
    {
        var tape = Interlocked.Exchange(ref _tape, null);
        if (tape is null) return;

        Source = default;
        _exposedStrings = null;
        if (_decodedCount > 0)
        {
            _strings.AsSpan(0, _decodedCount).Clear();
            ArrayPool<byte>.Shared.Return(_strings);
        }
        _strings = [];
        tape.AsSpan(0, _entryCount).Clear();
        ArrayPool<TapeEntry>.Shared.Return(tape);
    }
}
