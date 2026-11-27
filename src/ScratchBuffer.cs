using System.Buffers;
using System.Runtime.CompilerServices;

namespace IsraelLot.SimdJson;

// The caller owns the initial span and disposes the buffer after consuming its data.
// Only overflow storage is rented. The caller can retain an owned initial array.
internal ref struct ScratchBuffer<T>(Span<T> initialBuffer, bool clearOnReturn = false) where T : unmanaged
{
    private readonly bool _clearOnReturn = clearOnReturn;
    private Span<T> _buffer = initialBuffer;
    private T[]? _rented;
    private int _count;

    internal readonly int Count => _count;
    internal readonly Span<T> WrittenSpan => _buffer[.._count];
    internal readonly T[] RentedArray => _rented ?? throw new InvalidOperationException("The buffer is not rented.");

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Add(T value)
    {
        if (_count == _buffer.Length)
            Grow(1);
        _buffer[_count++] = value;
    }

    internal Span<T> GetSpan(int sizeHint)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sizeHint);
        if (sizeHint > _buffer.Length - _count)
            Grow(sizeHint);
        return _buffer[_count..];
    }

    internal void Advance(int count)
    {
        if ((uint)count > (uint)(_buffer.Length - _count))
            throw new ArgumentOutOfRangeException(nameof(count));
        _count += count;
    }

    internal readonly T Peek() => _buffer[_count - 1];

    internal T Pop()
    {
        T value = Peek();
        _count--;
        if (_clearOnReturn) _buffer[_count] = default;
        return value;
    }

    private void Grow(int sizeHint)
    {
        long required = (long)_count + sizeHint;
        if (required > Array.MaxLength)
            throw new OutOfMemoryException();
        int capacity = (int)Math.Min(Array.MaxLength, Math.Max(required, Math.Max(16, (long)_buffer.Length * 2)));
        T[] larger = ArrayPool<T>.Shared.Rent(capacity);
        WrittenSpan.CopyTo(larger);
        ReturnRental();
        _buffer = _rented = larger;
    }

    private readonly void ReturnRental()
    {
        if (_rented is null) return;
        if (_clearOnReturn) WrittenSpan.Clear();
        ArrayPool<T>.Shared.Return(_rented);
    }

    internal void Dispose()
    {
        ReturnRental();
        this = default;
    }
}
