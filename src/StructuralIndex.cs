using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;

namespace IsraelLot.SimdJson;

internal enum ScannerBackend { Scalar, Arm64, Avx2 }

internal static class StructuralIndex
{
    internal const int StackCapacity = 64;

    internal static ScannerBackend ActiveBackend =>
        Avx2.IsSupported ? ScannerBackend.Avx2 :
        AdvSimd.Arm64.IsSupported ? ScannerBackend.Arm64 : ScannerBackend.Scalar;

    internal static void Build(scoped ReadOnlySpan<byte> input, ref ScratchBuffer<int> offsets) =>
        Build(input, ref offsets, ActiveBackend);

    internal static void Build(scoped ReadOnlySpan<byte> input, ref ScratchBuffer<int> offsets, ScannerBackend backend)
    {
        var state = new ScanState();
        int offset = 0;
        if (backend != ScannerBackend.Scalar)
        {
            for (; offset <= input.Length - 64; offset += 64)
            {
                var block = input.Slice(offset, 64);
                var masks = backend == ScannerBackend.Avx2 ? ClassifyAvx2(block) : ClassifyArm64(block);
                if (masks.Backslash == 0 && !state.Escaped)
                    AddStructuralOffsets(masks, offset, ref offsets, ref state);
                else
                    AddEscapedBlock(block, masks, offset, ref offsets, ref state);
            }
        }
        ScanScalar(input[offset..], offset, ref offsets, ref state);
    }

    private struct ScanState
    {
        public bool InsideString;
        public bool Escaped;
        public bool PreviousScalar;
    }

    private static void ScanScalar(scoped ReadOnlySpan<byte> bytes, int offset, ref ScratchBuffer<int> offsets, ref ScanState state)
    {
        for (int i = 0; i < bytes.Length; i++)
        {
            byte value = bytes[i];
            if (state.InsideString)
            {
                if (state.Escaped) state.Escaped = false;
                else if (value == (byte)'\\') state.Escaped = true;
                else if (value == (byte)'"') state.InsideString = false;
                continue;
            }

            switch (value)
            {
                case (byte)'"':
                    state.InsideString = true;
                    goto case (byte)'{';
                case (byte)'{': case (byte)'}': case (byte)'[': case (byte)']': case (byte)',': case (byte)':':
                    offsets.Add(offset + i);
                    state.PreviousScalar = false;
                    break;
                case (byte)' ': case (byte)'\t': case (byte)'\r': case (byte)'\n':
                    state.PreviousScalar = false;
                    break;
                default:
                    if (!state.PreviousScalar) offsets.Add(offset + i);
                    state.PreviousScalar = true;
                    break;
            }
        }
    }

    private static void AddStructuralOffsets(Masks masks, int offset, ref ScratchBuffer<int> offsets, ref ScanState state)
    {
        ulong quoted = QuotedLanes(masks.Quote, state.InsideString);
        EmitOffsets(masks, quoted, offset, ref offsets, ref state);
    }

    private static void AddEscapedBlock(scoped ReadOnlySpan<byte> block, Masks masks, int offset, ref ScratchBuffer<int> offsets, ref ScanState state)
    {
        bool nextEscaped = state.Escaped;
        ulong quotes = UnescapedQuotes(masks.Quote, masks.Backslash, ref nextEscaped);
        ulong quoted = QuotedLanes(quotes, state.InsideString);
        if ((masks.Backslash & ~quoted) != 0)
        {
            // Backslashes outside strings do not escape anything. Preserve scalar
            // offsets even for malformed input so stage two reports the same error.
            ScanScalar(block, offset, ref offsets, ref state);
            return;
        }
        state.Escaped = nextEscaped;
        EmitOffsets(masks with { Quote = quotes }, quoted, offset, ref offsets, ref state);
    }

    // Adapted from simdjson's json_escape_scanner (v5.3.0, MIT).
    // Each run alternates active backslashes and escaped bytes. The subtraction
    // propagates a borrow through a run, independent of the number of backslashes.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ulong UnescapedQuotes(ulong quotes, ulong slashes, ref bool pendingEscape)
    {
        const ulong oddLanes = 0xAAAAAAAAAAAAAAAAUL;
        ulong carry = pendingEscape ? 1UL : 0UL;
        ulong candidates = slashes & ~carry;
        ulong alternating = unchecked(((candidates << 1) | oddLanes) - candidates) ^ oddLanes;
        ulong escaped = alternating ^ (slashes | carry);
        pendingEscape = ((alternating & slashes) >> 63) != 0;
        return quotes & ~escaped;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ulong QuotedLanes(ulong quoted, bool insideString)
    {
        // Prefix parity is set from each opening quote through the byte before its closing quote.
        quoted ^= quoted << 1;
        quoted ^= quoted << 2;
        quoted ^= quoted << 4;
        quoted ^= quoted << 8;
        quoted ^= quoted << 16;
        quoted ^= quoted << 32;
        return insideString ? ~quoted : quoted;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void EmitOffsets(Masks masks, ulong quoted, int offset, ref ScratchBuffer<int> offsets, ref ScanState state)
    {
        ulong outside = ~(quoted | masks.Quote);
        ulong scalar = masks.Ordinary & outside;
        ulong previous = (scalar << 1) | (state.PreviousScalar ? 1ul : 0ul);
        ulong starts = (masks.Quote & quoted) | (masks.Punctuation & outside) | (scalar & ~previous);
        state.InsideString = (quoted >> 63) != 0;
        state.PreviousScalar = (scalar >> 63) != 0;
        while (starts != 0)
        {
            offsets.Add(offset + BitOperations.TrailingZeroCount(starts));
            starts &= starts - 1;
        }
    }

    private readonly record struct Masks(ulong Punctuation, ulong Ordinary, ulong Quote, ulong Backslash)
    {
        internal Masks Append(Masks next, int shift) => new(
            Punctuation | (next.Punctuation << shift), Ordinary | (next.Ordinary << shift),
            Quote | (next.Quote << shift), Backslash | (next.Backslash << shift));
    }

    // Each bit identifies one high/low nibble combination: brackets, comma, colon, control
    // whitespace, or space. Intersecting the two lookups avoids treating non-ASCII as syntax.
    private static readonly Vector128<byte> Low = Vector128.Create(
        (byte)16, 0, 0, 0, 0, 0, 0, 0, 0, 8, 12, 1, 2, 9, 0, 0);
    private static readonly Vector128<byte> High = Vector128.Create(
        (byte)8, 0, 18, 4, 0, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0);

    private static Masks ClassifyArm64(ReadOnlySpan<byte> block)
    {
        ref byte first = ref MemoryMarshal.GetReference(block);
        var a = Classify16(Vector128.LoadUnsafe(ref first));
        var b = Classify16(Vector128.LoadUnsafe(ref first, 16));
        var c = Classify16(Vector128.LoadUnsafe(ref first, 32));
        var d = Classify16(Vector128.LoadUnsafe(ref first, 48));
        return a.Append(b, 16).Append(c, 32).Append(d, 48);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Masks Classify16(Vector128<byte> v)
    {
        var tags = AdvSimd.Arm64.VectorTableLookup(Low, v & Vector128.Create((byte)15)) &
                   AdvSimd.Arm64.VectorTableLookup(High, AdvSimd.ShiftRightLogical(v, 4));
        return new(
            (~Vector128.Equals(tags & Vector128.Create((byte)7), Vector128<byte>.Zero)).ExtractMostSignificantBits(),
            Vector128.Equals(tags, Vector128<byte>.Zero).ExtractMostSignificantBits(),
            Vector128.Equals(v, Vector128.Create((byte)'"')).ExtractMostSignificantBits(),
            Vector128.Equals(v, Vector128.Create((byte)'\\')).ExtractMostSignificantBits());
    }

    private static Masks ClassifyAvx2(ReadOnlySpan<byte> block)
    {
        ref byte first = ref MemoryMarshal.GetReference(block);
        return Classify32(Vector256.LoadUnsafe(ref first)).Append(Classify32(Vector256.LoadUnsafe(ref first, 32)), 32);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Masks Classify32(Vector256<byte> v)
    {
        var nibble = Vector256.Create((byte)15);
        var tags = Avx2.Shuffle(Vector256.Create(Low, Low), v & nibble) &
                   Avx2.Shuffle(Vector256.Create(High, High), (v.AsUInt16() >> 4).AsByte() & nibble);
        return new(
            (~Vector256.Equals(tags & Vector256.Create((byte)7), Vector256<byte>.Zero)).ExtractMostSignificantBits(),
            Vector256.Equals(tags, Vector256<byte>.Zero).ExtractMostSignificantBits(),
            Vector256.Equals(v, Vector256.Create((byte)'"')).ExtractMostSignificantBits(),
            Vector256.Equals(v, Vector256.Create((byte)'\\')).ExtractMostSignificantBits());
    }
}
