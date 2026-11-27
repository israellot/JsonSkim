using System.Buffers.Binary;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace JsonSkim;

public ref partial struct ProjectionReader
{
    /// <summary>Consumes one JSON value, validating the grammar of any nested arrays and objects.</summary>
    public void SkipValue()
    {
        SkipWhitespace();
        if ((uint)position >= (uint)input.Length) Fail();
        byte value = input[position];
        if (value is (byte)'{' or (byte)'[')
            SkipOrReuseContainer();
        else
            SkipScalar(value);
    }

    private struct ValidatedRegion
    {
        public int Start, Length, Depth;
        public uint Tag;
    }

    [InlineArray(4)]
    private struct ValidatedRegions { private ValidatedRegion first; }

    // Feeds can repeat entire unselected objects or arrays. A complete container is
    // self-delimiting. Its bytes can be reused only within this input, after an exact
    // match, and with at least as much nesting depth available as on the first visit.
    private void SkipOrReuseContainer()
    {
        const int minimumLength = 128;
        var remaining = input[position..];
        if (remaining.Length < minimumLength)
        {
            SkipContainer();
            return;
        }

        // Look past common opening keys to cheaply reject mismatches. A matching tag
        // still requires the exact byte comparison and the original depth check.
        uint tag = BinaryPrimitives.ReadUInt32LittleEndian(remaining[(minimumLength / 2)..]);
        for (int slot = 0; slot < 4; slot++)
        {
            var previous = recentContainers[slot];
            if (previous.Tag == tag && previous.Length > 0 && depth <= previous.Depth &&
                remaining.StartsWith(input.Slice(previous.Start, previous.Length)))
            {
                position += previous.Length;
                return;
            }
        }

        int start = position;
        SkipContainer();
        int length = position - start;
        if (length >= minimumLength)
        {
            recentContainers[nextRegion] = new ValidatedRegion { Start = start, Length = length, Depth = depth, Tag = tag };
            nextRegion = (nextRegion + 1) & 3;
        }
    }

    // Each bit records one open container (0 = array, 1 = object). Only custom
    // depth limits above 64 need additional storage. The low bit is the top.
    private struct ClosingStack
    {
        private const int PackedCapacity = sizeof(ulong) * 8;
        private ulong kinds;
        private byte[]? spill;
        public int Count { get; private set; }

        public readonly byte Top => Count > PackedCapacity ? spill![Count - PackedCapacity - 1] :
            (kinds & 1) == 0 ? (byte)']' : (byte)'}';

        public void Push(byte closing)
        {
            if (Count < PackedCapacity)
                kinds = (kinds << 1) | (closing == '}' ? 1u : 0u);
            else
            {
                int index = Count - PackedCapacity;
                if (spill == null || index == spill.Length)
                    Array.Resize(ref spill, (int)Math.Min(Array.MaxLength, Math.Max(16L, (long)index * 2)));
                spill[index] = closing;
            }
            Count++;
        }

        public void Pop()
        {
            if (--Count < PackedCapacity) kinds >>= 1;
        }
    }

    private void SkipContainer()
    {
        ClosingStack containers = default;
        int nextNumericProbe = position;
    ReadValue:
        if ((uint)position >= (uint)input.Length) Fail();
        byte value = input[position];
        if (value is (byte)'[' or (byte)'{')
        {
            if (containers.Count >= maxDepth - depth) Fail();
            if (value == '[' && position >= nextNumericProbe && position <= input.Length - 32
                && (input[position + 1] == '[' || input[position + 1] == '-' || (uint)(input[position + 1] - '0') <= 9))
            {
                if (TrySkipNumericArrays(input, position, maxDepth - depth - containers.Count, out nextNumericProbe))
                {
                    position = nextNumericProbe;
                    goto AfterValue;
                }
            }
            byte close = value == '[' ? (byte)']' : (byte)'}';
            containers.Push(close);
            position++;
            SkipWhitespace();
            if (position < input.Length && input[position] == close)
            {
                position++;
                containers.Pop();
            }
            else if (value == '{')
                goto ReadKey;
            else
                goto ReadValue;
        }
        else
            SkipScalar(value);

    AfterValue:
        if (containers.Count == 0) return;
        SkipWhitespace();
        if ((uint)position >= (uint)input.Length) Fail();
        byte separator = input[position];
        byte closing = containers.Top;
        if (separator == closing)
        {
            position++;
            containers.Pop();
            goto AfterValue;
        }
        if (separator != ',') Fail();
        position++;
        SkipWhitespace();
        if (closing == ']') goto ReadValue;

    ReadKey:
        if (!TryPlainName(out _))
        {
            ReadRawString();
            AfterName();
        }
        goto ReadValue;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SkipScalar(byte value)
    {
        switch (value)
        {
            case (byte)'"':
                if (TryGetPlainStringEnd(position + 1, out int end))
                    position = end + 1;
                else
                    ReadRawString();
                break;
            case (byte)'n' when input[position..].StartsWith("null"u8):
            case (byte)'t' when input[position..].StartsWith("true"u8):
                position += 4;
                break;
            case (byte)'f' when input[position..].StartsWith("false"u8):
                position += 5;
                break;
            case (byte)'-':
            case >= (byte)'0' and <= (byte)'9':
                SkipNumberToken();
                break;
            default:
                FailScalar();
                break;
        }
    }

    private void SkipNumberToken()
    {
        int end = NumberEnd(input, position);
        if (end < 0)
        {
            position = ~end;
            Fail();
        }
        position = end;
    }

    // NumberGrammarTests exercises this scanner and StreamProjectionReader.Number with the same cases.
    // Returns the end of the token, or the complemented offset of its first syntax error.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int NumberEnd(ReadOnlySpan<byte> bytes, int i)
    {
        if ((uint)i < (uint)bytes.Length && bytes[i] == '-') i++;
        if ((uint)i >= (uint)bytes.Length || (uint)(bytes[i] - '0') > 9) return ~i;
        if (bytes[i++] != '0')
            i = EndOfDigits(bytes, i);
        else if ((uint)i < (uint)bytes.Length && (uint)(bytes[i] - '0') <= 9)
            return ~i;

        if ((uint)i < (uint)bytes.Length && bytes[i] == '.')
        {
            i++;
            if ((uint)i >= (uint)bytes.Length || (uint)(bytes[i] - '0') > 9) return ~i;
            i = EndOfDigits(bytes, i + 1);
        }
        if ((uint)i < (uint)bytes.Length && (bytes[i] | 0x20) == 'e')
        {
            i++;
            if ((uint)i < (uint)bytes.Length && bytes[i] is (byte)'+' or (byte)'-') i++;
            if ((uint)i >= (uint)bytes.Length || (uint)(bytes[i] - '0') > 9) return ~i;
            i = EndOfDigits(bytes, i + 1);
        }
        return i;
    }

    // Compact numeric arrays (including nested arrays) need only a bracket depth.
    // A different value type or whitespace resumes the general grammar. On fallback
    // the caller skips further probes through the already examined prefix.
    private static bool TrySkipNumericArrays(ReadOnlySpan<byte> bytes, int start, int availableDepth, out int end)
    {
        int level = 1;
        int i = start + 1;
        while ((uint)i < (uint)bytes.Length)
        {
            while (bytes[i] == '[')
            {
                if (++level > availableDepth || (uint)++i >= (uint)bytes.Length) goto Fallback;
                if (bytes[i] == ']') goto CloseArrays;
            }
            i = NumberEnd(bytes, i);
            if (i < 0)
            {
                i = ~i;
                break;
            }
        CloseArrays:
            while ((uint)i < (uint)bytes.Length && bytes[i] == ']')
            {
                i++;
                if (--level == 0)
                {
                    end = i;
                    return true;
                }
            }
            if ((uint)i >= (uint)bytes.Length || bytes[i] != ',') break;
            i++;
        }
    Fallback:
        end = i;
        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int EndOfDigits(ReadOnlySpan<byte> bytes, int i)
    {
        // A word of ASCII digits has no high bit set in any lane after adding
        // (0x7f - '9') or subtracting '0'. This handles long decimal runs eight at a time.
        // NumberEnd supplies an index in [0, Length]. The loop guard proves all
        // eight bytes are readable; the tail below keeps its single-byte guard.
        ref byte first = ref MemoryMarshal.GetReference(bytes);
        while (i <= bytes.Length - 8)
        {
            ulong word = Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref first, (nuint)(uint)i));
            if (!BitConverter.IsLittleEndian) word = BinaryPrimitives.ReverseEndianness(word);
            ulong nonDigits = ((word + 0x4646464646464646UL) | (word - 0x3030303030303030UL)) & 0x8080808080808080UL;
            // A digit causes neither carry nor borrow into the next byte, so the
            // lowest marked byte is always the first non-digit.
            if (nonDigits != 0) return i + (BitOperations.TrailingZeroCount(nonDigits) >> 3);
            i += 8;
        }
        while ((uint)i < (uint)bytes.Length && (uint)(bytes[i] - '0') <= 9) i++;
        return i;
    }
}
