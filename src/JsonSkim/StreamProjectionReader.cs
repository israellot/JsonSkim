using System.Buffers;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace JsonSkim;

/// <summary>Forward-only UTF-8 cursor used by generated parsers. The caller owns the stream.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class StreamProjectionReader
{
    private readonly Stream source;
    private readonly int maxDepth;
    private readonly byte[] buffer = new byte[8192];
    private const int InitialContainerStackSize = 64;
    // Keep routine tokens reusable without retaining outliers in a long-lived sequence.
    private const int MaxRetainedTokenCapacity = 64 * 1024;
    private ArrayBufferWriter<byte> token = new();
    private int enumerationStarted;
    private int offset, end, depth;
    private long bufferStart;
    private bool eof;

    /// <summary>Starts a synchronous cursor at the current stream position and leaves the stream open.</summary>
    /// <param name="source">A readable stream positioned at the first UTF-8 byte.</param>
    /// <param name="maxDepth">The maximum number of open JSON containers, including the root.</param>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxDepth"/> is less than one.</exception>
    public StreamProjectionReader(Stream source, int maxDepth)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDepth);
        this.source = source;
        this.maxDepth = maxDepth;
    }

    [DoesNotReturn]
    private void Fail()
    {
        long position = bufferStart + offset;
        // At a grammar error a non-ASCII byte may itself be malformed, even
        // outside a string. Preserve the syntax-error position for valid runes.
        if (offset < end && buffer[offset] >= 0x80)
            ReadUtf8Sequence(stackalloc byte[4]);
        throw new JsonException($"Unexpected JSON at byte {position}.");
    }

    /// <summary>Reports a missing required property at the end of the current object.</summary>
    [DoesNotReturn]
    public void ThrowMissingProperty(string name) =>
        throw new JsonException($"Missing required property '{name}' at byte {bufferStart + offset}.");

    private int Peek()
    {
        if (offset < end) return buffer[offset];
        if (eof) return -1;
        bufferStart += end;
        offset = 0;
        end = source.Read(buffer, 0, buffer.Length);
        eof = end == 0;
        return eof ? -1 : buffer[0];
    }

    private int NextToken()
    {
        int c;
        while ((c = Peek()) is ' ' or '\t' or '\r' or '\n') offset++;
        return c;
    }

    private void Expect(int c)
    {
        if (Peek() != c) Fail();
        offset++;
    }

    private void Literal(ReadOnlySpan<byte> literal)
    {
        foreach (byte c in literal) Expect(c);
    }

    /// <summary>Consumes a null value if present.</summary>
    public bool TryReadNull()
    {
        if (NextToken() != 'n') return false;
        Literal("null"u8);
        return true;
    }

    /// <summary>Checks for the end of the document after a complete value.</summary>
    public void Complete()
    {
        if (NextToken() != -1 || depth != 0) Fail();
    }

    /// <summary>Enters the array at the cursor.</summary>
    public void BeginArray() => Begin('[');
    /// <summary>Claims the forward-only cursor for one enumeration and enters its top-level array.</summary>
    /// <exception cref="InvalidOperationException">Enumeration has already started on this cursor.</exception>
    public void BeginArrayEnumeration()
    {
        if (Interlocked.Exchange(ref enumerationStarted, 1) != 0)
            throw new InvalidOperationException("A JsonSkim stream array can only be enumerated once.");
        BeginArray();
    }

    /// <summary>Enters the object at the cursor.</summary>
    public void BeginObject() => Begin('{');

    private void Begin(int opening)
    {
        if (NextToken() != opening || depth >= maxDepth) Fail();
        if (depth >= ProjectionReader.StackCheckDepth && !RuntimeHelpers.TryEnsureSufficientExecutionStack())
            throw new JsonException("Insufficient execution stack for the requested JSON nesting depth.");
        offset++;
        depth++;
    }

    /// <summary>Positions the cursor at the first member or consumes the closing delimiter.</summary>
    public bool HasMembers(byte closing)
    {
        if (NextToken() != closing) return true;
        offset++;
        depth--;
        return false;
    }

    /// <summary>Consumes a comma before the next member or the closing delimiter.</summary>
    public bool MoreMembers(byte closing)
    {
        if (!HasMembers(closing)) return false;
        Expect(',');
        return true;
    }

    private void Colon()
    {
        NextToken();
        Expect(':');
    }

    /// <summary>Reads an owned dictionary key and advances to its value.</summary>
    public string ReadDictionaryKey()
    {
        string key = ReadScalar().ReadString();
        Colon();
        return key;
    }

    /// <summary>Returns a property token valid until the next token read. Oversized names return a nonmatching sentinel.</summary>
    /// <param name="maxRawLength">The largest encoded name, in bytes, that could match a selected property.</param>
    /// <param name="escaped">Whether the returned name contains JSON escapes.</param>
    /// <returns>The encoded name without quotes, or a single invalid UTF-8 byte if it exceeds the limit.</returns>
    public ReadOnlySpan<byte> ReadPropertyName(int maxRawLength, out bool escaped)
    {
        NextToken();
        token.ResetWrittenCount();
        try
        {
            // Only names small enough to match a selected member need to survive a refill.
            bool fits = StringToken(maxRawLength, out escaped);
            Colon();
            if (fits) return token.WrittenSpan;
            escaped = false;
            return [(byte)0xFF]; // Cannot match any UTF-8 property name, including the empty name.
        }
        finally
        {
            ReleaseOversizedToken();
        }
    }

    private void Capture(ReadOnlySpan<byte> chunk, ref int remaining)
    {
        if (remaining < 0) return;
        if (chunk.Length > remaining)
        {
            remaining = -1;
            return;
        }
        token.Write(chunk);
        remaining -= chunk.Length;
    }

    private static readonly SearchValues<byte> PlainStringBytes =
        SearchValues.Create(Enumerable.Range(32, 96).Where(i => i is not ('"' or '\\')).Select(i => (byte)i).ToArray());

    // Capture just the contents. A negative limit validates and discards arbitrarily large text.
    private bool StringToken(int limit, out bool escaped)
    {
        Expect('"');
        escaped = false;
        Span<byte> special = stackalloc byte[12];
        while (true)
        {
            int c = Peek();
            if (c < 32) Fail();
            var available = buffer.AsSpan(offset, end - offset);
            int plain = available.IndexOfAnyExcept(PlainStringBytes);
            if (plain != 0)
            {
                if (plain < 0) plain = available.Length;
                Capture(available[..plain], ref limit);
                offset += plain;
                continue;
            }
            if (c >= 0x80)
            {
                int bytes = ReadUtf8Sequence(special);
                Capture(special[..bytes], ref limit);
                continue;
            }
            offset++;
            if (c == '"') return limit >= 0;
            escaped = true;
            int length = ReadEscape(special);
            Capture(special[..length], ref limit);
        }
    }

    // The caller is positioned at a non-ASCII lead byte. Decode in place when
    // possible, keeping the lead's absolute offset if the sequence spans reads.
    private int ReadUtf8Sequence(Span<byte> scratch)
    {
        long start = bufferStart + offset;
        var available = buffer.AsSpan(offset, end - offset);
        var status = Rune.DecodeFromUtf8(available, out _, out int length);
        if (status == OperationStatus.Done)
        {
            available[..length].CopyTo(scratch);
            offset += length;
            return length;
        }
        if (status == OperationStatus.NeedMoreData)
        {
            available.CopyTo(scratch);
            length = available.Length;
            offset = end;
            while (Peek() >= 0)
            {
                scratch[length++] = buffer[offset++];
                status = Rune.DecodeFromUtf8(scratch[..length], out _, out _);
                if (status == OperationStatus.Done) return length;
                if (status != OperationStatus.NeedMoreData) break;
            }
        }
        throw Utf8Validator.InvalidSequence(start);
    }

    // A complete escape, including a surrogate pair, fits in twelve bytes. Only
    // advance over the bytes the decoder accepted; the rest belong to the next token.
    private int ReadEscape(Span<byte> scratch)
    {
        scratch[0] = (byte)'\\';
        int buffered = 1;
        while (true)
        {
            int take = Math.Min(end - offset, scratch.Length - buffered);
            buffer.AsSpan(offset, take).CopyTo(scratch[buffered..]);
            int index = 1;
            var status = ProjectionReader.DecodeEscape(scratch[..(buffered + take)], ref index, out _);
            offset += index - buffered;
            if (status == OperationStatus.Done) return index;
            if (status == OperationStatus.InvalidData || Peek() < 0) Fail();
            buffered = index;
        }
    }

    /// <summary>Returns a cursor over the current scalar. Consume it before reading another token from this stream cursor.</summary>
    public ProjectionReader ReadScalar()
    {
        token.ResetWrittenCount();
        int first = NextToken();
        long tokenStart = bufferStart + offset;
        try
        {
            Scalar(first, capture: true);
            return new ProjectionReader(token.WrittenSpan, maxDepth, tokenStart);
        }
        finally
        {
            ReleaseOversizedToken();
        }
    }

    private void ReleaseOversizedToken()
    {
        if (token.Capacity > MaxRetainedTokenCapacity) token = new();
    }

    private void Scalar(int first, bool capture)
    {
        switch (first)
        {
            case '"':
                if (capture) token.Write("\""u8);
                StringToken(capture ? int.MaxValue : -1, out _);
                if (capture) token.Write("\""u8);
                return;
            case 'n': ReadLiteral("null"u8, capture); return;
            case 't': ReadLiteral("true"u8, capture); return;
            case 'f': ReadLiteral("false"u8, capture); return;
            default: Number(capture); return;
        }
    }

    private void ReadLiteral(ReadOnlySpan<byte> literal, bool capture)
    {
        Literal(literal);
        if (capture) token.Write(literal);
    }

    // NumberGrammarTests also runs these grammar and delimiter cases against the span scanner.
    private void Number(bool capture)
    {
        if (Peek() == '-') Take();
        if (Peek() == '0') Take();
        else Digits();
        if (Peek() == '.')
        {
            Take();
            Digits();
        }
        if (Peek() is 'e' or 'E')
        {
            Take();
            if (Peek() is '+' or '-') Take();
            Digits();
        }

        void Digits()
        {
            if (Peek() is < '0' or > '9') Fail();
            do { Take(); } while (Peek() is >= '0' and <= '9');
        }
        void Take()
        {
            if (capture)
            {
                token.GetSpan(1)[0] = buffer[offset];
                token.Advance(1);
            }
            offset++;
        }
    }

    /// <summary>Consumes one complete value and validates any ignored descendants.</summary>
    public void SkipValue()
    {
        int c = NextToken();
        if (c is not ('[' or '{'))
        {
            Scalar(c, capture: false);
            return;
        }
        SkipContainer();
    }

    private void SkipContainer()
    {
        Span<byte> closings = stackalloc byte[InitialContainerStackSize];
        int count = 0;
        while (true)
        {
            int c = NextToken();
            if (c is '[' or '{')
            {
                Begin(c);
                byte closing = c == '[' ? (byte)']' : (byte)'}';
                if (HasMembers(closing))
                {
                    if (count == closings.Length)
                    {
                        var larger = new byte[checked(count * 2)];
                        closings.CopyTo(larger);
                        closings = larger;
                    }
                    closings[count++] = closing;
                    if (closing == '}') SkipName();
                    continue;
                }
            }
            else Scalar(c, capture: false);

            while (count > 0 && !MoreMembers(closings[count - 1])) count--;
            if (count == 0) return;
            if (closings[count - 1] == '}') SkipName();
        }
    }

    private void SkipName()
    {
        NextToken();
        StringToken(-1, out _);
        Colon();
    }
}
