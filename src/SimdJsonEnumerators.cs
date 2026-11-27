using System.Collections;
using System.Text;

namespace IsraelLot.SimdJson;

/// <summary>A JSON property name and its associated value.</summary>
public readonly struct SimdJsonProperty
{
    private readonly SimdJsonDocument? _document;
    private readonly int _key;

    internal SimdJsonProperty(SimdJsonDocument document, int key)
    {
        _document = document;
        _key = key;
    }

    private SimdJsonDocument Document =>
        _document ?? throw new InvalidOperationException("This JSON property is undefined.");

    /// <summary>The unescaped name as a .NET string.</summary>
    public string Name => Encoding.UTF8.GetString(Document.StringBytes(_key));

    /// <summary>A view of the unescaped UTF-8 property name.</summary>
    /// <remarks>A borrowed document snapshots decoded text on the first UTF-8 view of an escaped string or name.</remarks>
    public ReadOnlySpan<byte> NameUtf8 => Document.StringBytes(_key, exposeSpan: true);

    /// <summary>The value associated with this occurrence of the property.</summary>
    public SimdJsonElement Value
    {
        get
        {
            var document = Document;
            document.ThrowIfDisposed();
            return new(document, _key + 1);
        }
    }
}

// For an object the key precedes each child value on the tape. Container end
// offsets allow both enumerators to advance in constant time per child.
internal struct TapeCursor
{
    private readonly SimdJsonDocument? _document;
    private readonly int _start;
    private readonly int _end;
    private int _next;
    private int _current;

    internal TapeCursor(SimdJsonDocument document, int container)
    {
        _document = document;
        _start = container + 1;
        _end = document.Entry(container).End;
        _next = _start;
        _current = -1;
    }

    internal readonly SimdJsonDocument Document => _document!;

    internal readonly int Current
    {
        get
        {
            _document?.ThrowIfDisposed();
            return _document is not null && _current >= 0
                ? _current
                : throw new InvalidOperationException("The enumerator is not positioned on a member.");
        }
    }

    internal bool MoveNext(int valueOffset)
    {
        if (_next >= _end)
        {
            _document?.ThrowIfDisposed();
            _current = -1;
            return false;
        }
        _current = _next;
        _next = Document.Next(_current + valueOffset);
        return true;
    }

    internal void Reset()
    {
        _document?.ThrowIfDisposed();
        _next = _start;
        _current = -1;
    }
}

/// <summary>A value-type enumerator over the immediate children of a JSON array.</summary>
public struct SimdJsonArrayEnumerator : IEnumerable<SimdJsonElement>, IEnumerator<SimdJsonElement>
{
    private TapeCursor _cursor;

    internal SimdJsonArrayEnumerator(SimdJsonDocument document, int index) => _cursor = new(document, index);

    /// <inheritdoc/>
    public readonly SimdJsonElement Current => new(_cursor.Document, _cursor.Current);
    readonly object IEnumerator.Current => Current;

    /// <inheritdoc/>
    public bool MoveNext() => _cursor.MoveNext(valueOffset: 0);

    /// <summary>Returns an enumerator positioned before the first array element.</summary>
    public readonly SimdJsonArrayEnumerator GetEnumerator()
    {
        var copy = this;
        copy._cursor.Reset();
        return copy;
    }

    readonly IEnumerator<SimdJsonElement> IEnumerable<SimdJsonElement>.GetEnumerator() => GetEnumerator();
    readonly IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    void IEnumerator.Reset() => _cursor.Reset();

    /// <inheritdoc/>
    public readonly void Dispose() { }
}

/// <summary>A value-type enumerator over an object's properties in source order.</summary>
public struct SimdJsonObjectEnumerator : IEnumerable<SimdJsonProperty>, IEnumerator<SimdJsonProperty>
{
    private TapeCursor _cursor;

    internal SimdJsonObjectEnumerator(SimdJsonDocument document, int index) => _cursor = new(document, index);

    /// <inheritdoc/>
    public readonly SimdJsonProperty Current => new(_cursor.Document, _cursor.Current);
    readonly object IEnumerator.Current => Current;

    /// <inheritdoc/>
    public bool MoveNext() => _cursor.MoveNext(valueOffset: 1);

    /// <summary>Returns an enumerator positioned before the first object property.</summary>
    public readonly SimdJsonObjectEnumerator GetEnumerator()
    {
        var copy = this;
        copy._cursor.Reset();
        return copy;
    }

    readonly IEnumerator<SimdJsonProperty> IEnumerable<SimdJsonProperty>.GetEnumerator() => GetEnumerator();
    readonly IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    void IEnumerator.Reset() => _cursor.Reset();

    /// <inheritdoc/>
    public readonly void Dispose() { }
}
