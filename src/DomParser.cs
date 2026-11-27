using System.Buffers;
using System.Buffers.Text;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Unicode;

namespace IsraelLot.SimdJson;

internal ref struct DomParser
{
    private enum Expected { Value, FirstArrayValue, FirstObjectKey, Key, Colon, AfterValue }

    private readonly ReadOnlySpan<byte> input;
    private readonly int baseOffset;
    private readonly int maxDepth;
    private readonly bool borrowInput;
    private ScratchBuffer<TapeEntry> tape;
    private ScratchBuffer<byte> strings;
    private ScratchBuffer<int> containers;
    private int position;
    private Expected expected;
    private SimdJsonError error;

    private DomParser(ReadOnlySpan<byte> input, int baseOffset, int maxDepth, bool borrowInput,
        Span<TapeEntry> entries, Span<byte> stringBytes, Span<int> nesting)
    {
        this.input = input;
        this.baseOffset = baseOffset;
        this.maxDepth = maxDepth;
        this.borrowInput = borrowInput;
        tape = new(entries, clearOnReturn: true);
        strings = new(stringBytes, clearOnReturn: true);
        containers = new(nesting);
        expected = Expected.Value;
    }

    internal static bool TryParse(ReadOnlySpan<byte> utf8, int maxDepth,
        [NotNullWhen(true)] out SimdJsonDocument? document, out SimdJsonError error) =>
        TryParseCore(utf8, null, maxDepth, out document, out error);

    internal static bool TryParseBorrowed(ReadOnlyMemory<byte> utf8, int maxDepth,
        [NotNullWhen(true)] out BorrowedSimdJsonDocument? document, out SimdJsonError error)
    {
        if (TryParseCore(utf8.Span, utf8, maxDepth, out var result, out error))
        {
            document = (BorrowedSimdJsonDocument)result;
            return true;
        }
        document = null;
        return false;
    }

    private static bool TryParseCore(ReadOnlySpan<byte> utf8, ReadOnlyMemory<byte>? source, int maxDepth,
        [NotNullWhen(true)] out SimdJsonDocument? document, out SimdJsonError error)
    {
        document = null;
        if (!Utf8.IsValid(utf8))
        {
            int offset = 0;
            while (Rune.DecodeFromUtf8(utf8[offset..], out _, out int count) == OperationStatus.Done)
                offset += count;
            error = new(SimdJsonErrorCode.InvalidUtf8, offset);
            return false;
        }

        int bom = utf8.StartsWith("\uFEFF"u8) ? 3 : 0;
        var input = utf8[bom..];
        var offsets = new ScratchBuffer<int>(stackalloc int[StructuralIndex.StackCapacity]);
        try
        {
            StructuralIndex.Build(input, ref offsets);
            return BuildDocument(input, offsets.WrittenSpan, source, bom, maxDepth, out document, out error);
        }
        finally
        {
            offsets.Dispose();
        }
    }

    private static bool BuildDocument(ReadOnlySpan<byte> input, ReadOnlySpan<int> indexes, ReadOnlyMemory<byte>? source,
        int bom, int maxDepth,
        [NotNullWhen(true)] out SimdJsonDocument? document, out SimdJsonError error)
    {
        const int smallTapeSize = 32;
        Span<TapeEntry> smallTape = stackalloc TapeEntry[smallTapeSize];
        int capacity = 0;
        if (indexes.Length > smallTapeSize * 2)
        {
            int entries = 0;
            foreach (int index in indexes)
            {
                if (input[index] is not ((byte)']' or (byte)'}' or (byte)',' or (byte)':'))
                    entries++;
            }
            // A complete document with n entries has at least 2*n-1 structural offsets.
            // A truncated sequence of open containers can violate this bound. Let the
            // parser reject it at the usual location, with storage growing only as needed.
            if (entries <= indexes.Length / 2 + indexes.Length % 2)
                capacity = entries;
        }
        bool borrowed = source.HasValue;
        TapeEntry[]? ownedTape = !borrowed && capacity > 0 ? GC.AllocateUninitializedArray<TapeEntry>(capacity) : null;
        // Borrowed documents keep the tape rental until disposal. Start with an empty span
        // so the first tape entry always goes into a transferable rental, even for tiny inputs.
        Span<TapeEntry> entriesBuffer = ownedTape is not null ? ownedTape : borrowed ? default : smallTape;
        Span<byte> smallStrings = stackalloc byte[128];
        var parser = new DomParser(input, bom, maxDepth, borrowed, entriesBuffer,
            borrowed ? default : smallStrings, stackalloc int[32]);
        try
        {
            if (borrowed && capacity > 0) parser.tape.GetSpan(capacity);
            if (!parser.ReadDocument(indexes))
            {
                document = null;
                error = parser.error;
                return false;
            }
            if (source is { } memory)
            {
                int decodedCount = parser.strings.Count;
                var decoded = decodedCount == 0 ? Array.Empty<byte>() : parser.strings.RentedArray;
                document = new BorrowedSimdJsonDocument(parser.tape.RentedArray, parser.tape.Count, decoded, decodedCount, memory[bom..]);
                // The document now owns the rentals; leave cleanup to it only after construction.
                parser.tape = default;
                parser.strings = default;
            }
            else
            {
                document = new SimdJsonDocument(ownedTape ?? parser.tape.WrittenSpan.ToArray(), parser.strings.WrittenSpan.ToArray());
            }
            error = default;
            return true;
        }
        finally
        {
            parser.tape.Dispose();
            parser.strings.Dispose();
            parser.containers.Dispose();
        }
    }

    private bool ReadDocument(scoped ReadOnlySpan<int> indexes)
    {
        foreach (int index in indexes)
        {
            if (!SkipWhitespaceTo(index) || !ReadToken()) return false;
        }

        if (!SkipWhitespaceTo(input.Length)) return false;
        return (expected == Expected.AfterValue && containers.Count == 0) ||
            Fail(SimdJsonErrorCode.InvalidSyntax, position);
    }

    private bool SkipWhitespaceTo(int end)
    {
        if (position == end) return true;
        if (position > end) return Fail(SimdJsonErrorCode.InvalidSyntax, end);
        int invalid = input[position..end].IndexOfAnyExcept(" \t\r\n"u8);
        if (invalid >= 0) return Fail(SimdJsonErrorCode.InvalidSyntax, position + invalid);
        position = end;
        return true;
    }

    private bool ReadToken()
    {
        byte first = input[position];
        switch (expected)
        {
            case Expected.FirstObjectKey:
                if (first == '}') return CloseContainer();
                goto case Expected.Key;
            case Expected.Key:
                if (first != '"') return Fail(SimdJsonErrorCode.InvalidSyntax, position);
                if (!ReadString()) return false;
                expected = Expected.Colon;
                return true;
            case Expected.Colon:
                if (first != ':') return Fail(SimdJsonErrorCode.InvalidSyntax, position);
                position++;
                expected = Expected.Value;
                return true;
            case Expected.AfterValue:
                if (containers.Count == 0) return Fail(SimdJsonErrorCode.InvalidSyntax, position);
                bool isObject = tape.WrittenSpan[containers.Peek()].Kind == TapeKind.Object;
                if (first == (isObject ? '}' : ']')) return CloseContainer();
                if (first != ',') return Fail(SimdJsonErrorCode.InvalidSyntax, position);
                position++;
                expected = isObject ? Expected.Key : Expected.Value;
                return true;
            case Expected.FirstArrayValue:
                if (first == ']') return CloseContainer();
                goto case Expected.Value;
            default:
            case Expected.Value:
                expected = Expected.AfterValue;
                return first switch
                {
                    (byte)'{' => OpenContainer(TapeKind.Object),
                    (byte)'[' => OpenContainer(TapeKind.Array),
                    (byte)'"' => ReadString(),
                    (byte)'t' => ReadLiteral("true"u8, TapeKind.True),
                    (byte)'f' => ReadLiteral("false"u8, TapeKind.False),
                    (byte)'n' => ReadLiteral("null"u8, TapeKind.Null),
                    (byte)'-' or >= (byte)'0' and <= (byte)'9' => ReadNumber(),
                    _ => Fail(SimdJsonErrorCode.InvalidSyntax, position)
                };
        }
    }

    private bool OpenContainer(TapeKind kind)
    {
        if (containers.Count >= maxDepth) return Fail(SimdJsonErrorCode.DepthExceeded, position);
        containers.Add(tape.Count);
        tape.Add(new(kind, 0, 0));
        expected = kind == TapeKind.Object ? Expected.FirstObjectKey : Expected.FirstArrayValue;
        position++;
        return true;
    }

    private bool CloseContainer()
    {
        int index = containers.Pop();
        ref var container = ref tape.WrittenSpan[index];
        container = container with { End = tape.Count };
        expected = Expected.AfterValue;
        position++;
        return true;
    }

    private bool ReadLiteral(scoped ReadOnlySpan<byte> literal, TapeKind kind)
    {
        var remaining = input[position..];
        if (!remaining.StartsWith(literal))
        {
            int matched = remaining.CommonPrefixLength(literal);
            return Fail(SimdJsonErrorCode.InvalidSyntax, position + matched);
        }
        position += literal.Length;
        tape.Add(new(kind, 0, 0));
        return true;
    }

    private bool ReadNumber()
    {
        int start = position;
        if (Consume((byte)'-') && position == input.Length)
            return Fail(SimdJsonErrorCode.InvalidSyntax, position);
        if (Consume((byte)'0'))
        {
            if (position < input.Length && IsDigit(input[position]))
                return Fail(SimdJsonErrorCode.InvalidSyntax, position);
        }
        else if (!ReadDigits()) return false;

        bool fraction = Consume((byte)'.');
        if (fraction && !ReadDigits()) return false;
        bool exponent = Consume((byte)'e') || Consume((byte)'E');
        int exponentDigits = 0;
        if (exponent)
        {
            if (!Consume((byte)'-')) Consume((byte)'+');
            int digitsStart = position;
            if (!ReadDigits()) return false;
            exponentDigits = position - digitsStart;
        }
        var token = input[start..position];
        if (fraction || exponent)
        {
            // A token this short has magnitude below 10^209 before scaling, and a
            // two-digit exponent can scale it by at most 10^99. The result is finite.
            // Use the existing conversion for longer or extreme tokens to validate
            // range and retain that conversion rather than repeating it on access.
            if (borrowInput && token.Length <= 209 && exponentDigits <= 2)
            {
                tape.Add(new(TapeKind.BorrowedDouble, token.Length, start));
                return true;
            }
            if (!Utf8Parser.TryParse(token, out double number, out int count) ||
                count != token.Length || !double.IsFinite(number))
                return Fail(SimdJsonErrorCode.NumberOutOfRange, start);
            tape.Add(new(TapeKind.Double, 0, BitConverter.DoubleToInt64Bits(number)));
        }
        else if (borrowInput)
        {
            return AddBorrowedInteger(token, start);
        }
        else if (Utf8Parser.TryParse(token, out long signed, out int count) && count == token.Length)
        {
            tape.Add(new(TapeKind.Int64, 0, signed));
        }
        else if (token[0] != '-' && Utf8Parser.TryParse(token, out ulong unsigned, out count) &&
            count == token.Length)
        {
            tape.Add(new(TapeKind.UInt64, 0, unchecked((long)unsigned)));
        }
        else return Fail(SimdJsonErrorCode.NumberOutOfRange, start);
        return true;
    }

    private bool AddBorrowedInteger(scoped ReadOnlySpan<byte> token, int start)
    {
        bool negative = token[0] == '-';
        var digits = negative ? token[1..] : token;
        var kind = TapeKind.BorrowedInt64;
        if (digits.Length == 19)
        {
            var limit = negative ? "9223372036854775808"u8 : "9223372036854775807"u8;
            if (digits.SequenceCompareTo(limit) > 0)
            {
                if (negative) return Fail(SimdJsonErrorCode.NumberOutOfRange, start);
                kind = TapeKind.BorrowedUInt64;
            }
        }
        else if (digits.Length > 19)
        {
            if (negative || digits.Length != 20 || digits.SequenceCompareTo("18446744073709551615"u8) > 0)
                return Fail(SimdJsonErrorCode.NumberOutOfRange, start);
            kind = TapeKind.BorrowedUInt64;
        }

        tape.Add(new(kind, token.Length, start));
        return true;
    }

    private static bool IsDigit(byte b) => b is >= (byte)'0' and <= (byte)'9';

    private bool ReadDigits()
    {
        int start = position;
        while (position < input.Length && IsDigit(input[position])) position++;
        return position != start || Fail(SimdJsonErrorCode.InvalidSyntax, position);
    }

    private bool Consume(byte value)
    {
        if (position >= input.Length || input[position] != value) return false;
        position++;
        return true;
    }

    private bool ReadString()
    {
        int start = strings.Count;
        int sourceStart = ++position;
        while (position < input.Length)
        {
            var bytes = input[position..];
            int special = bytes.IndexOfAny((byte)'"', (byte)'\\');
            var literal = special < 0 ? bytes : bytes[..special];
            int control = literal.IndexOfAnyInRange((byte)0, (byte)0x1F);
            if (control >= 0) return Fail(SimdJsonErrorCode.InvalidString, position + control);
            if (special < 0) break;
            if (borrowInput && position == sourceStart && bytes[special] == '"')
            {
                // A negative offset marks a slice of the original UTF-8. Escaped strings
                // below get a nonnegative offset into the document's decoded string arena.
                tape.Add(new(TapeKind.String, 0, ((long)special << 32) | (uint)~sourceStart));
                position += special + 1;
                return true;
            }
            if (!literal.IsEmpty)
            {
                literal.CopyTo(strings.GetSpan(literal.Length));
                strings.Advance(literal.Length);
            }
            position += special;
            if (Consume((byte)'"'))
            {
                int length = strings.Count - start;
                tape.Add(new(TapeKind.String, 0, ((long)length << 32) | (uint)start));
                return true;
            }
            position++; // backslash
            if (!ReadEscape()) return false;
        }
        return Fail(SimdJsonErrorCode.InvalidString, input.Length);
    }

    private bool ReadEscape()
    {
        if (position == input.Length) return Fail(SimdJsonErrorCode.InvalidString, position);
        byte escape = input[position++];
        if (escape == 'u') return ReadEscapedRune();
        int decoded = escape switch
        {
            (byte)'"' or (byte)'/' or (byte)'\\' => escape,
            (byte)'b' => '\b',
            (byte)'f' => '\f',
            (byte)'n' => '\n',
            (byte)'r' => '\r',
            (byte)'t' => '\t',
            _ => -1
        };
        if (decoded < 0) return Fail(SimdJsonErrorCode.InvalidString, position - 1);
        strings.GetSpan(1)[0] = (byte)decoded;
        strings.Advance(1);
        return true;
    }

    private bool ReadEscapedRune()
    {
        int start = position;
        if (!ReadHexQuad(out char first)) return false;
        if (!Rune.TryCreate(first, out var rune))
        {
            if (!char.IsHighSurrogate(first)) return Fail(SimdJsonErrorCode.InvalidString, start);
            if (!Consume((byte)'\\') || !Consume((byte)'u'))
                return Fail(SimdJsonErrorCode.InvalidString, position);
            int secondStart = position;
            if (!ReadHexQuad(out char second)) return false;
            if (!Rune.TryCreate(first, second, out rune))
                return Fail(SimdJsonErrorCode.InvalidString, secondStart);
        }
        int written = rune.EncodeToUtf8(strings.GetSpan(4));
        strings.Advance(written);
        return true;
    }

    private bool ReadHexQuad(out char codeUnit)
    {
        int value = 0;
        codeUnit = default;
        for (int i = 0; i < 4; i++)
        {
            if (position == input.Length) return Fail(SimdJsonErrorCode.InvalidString, position);
            byte c = input[position];
            int digit = c switch
            {
                >= (byte)'0' and <= (byte)'9' => c - '0',
                >= (byte)'A' and <= (byte)'F' => c - 'A' + 10,
                >= (byte)'a' and <= (byte)'f' => c - 'a' + 10,
                _ => -1
            };
            if (digit < 0) return Fail(SimdJsonErrorCode.InvalidString, position);
            value = (value << 4) | digit;
            position++;
        }
        codeUnit = (char)value;
        return true;
    }

    private bool Fail(SimdJsonErrorCode code, int at)
    {
        error = new(code, baseOffset + at);
        return false;
    }
}
