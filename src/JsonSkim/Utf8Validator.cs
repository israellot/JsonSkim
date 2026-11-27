using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Text.Json;
using System.Text.Unicode;

namespace JsonSkim;

// Lookup4 adapted from simdjson v5.3.0 (MIT, see THIRD-PARTY-NOTICES).
// https://github.com/simdjson/simdjson/blob/v5.3.0/src/generic/stage1/utf8_lookup4_algorithm.h
internal static class Utf8Validator
{
    internal const int BlockSize = 64;

    internal static JsonException InvalidSequence(long byteOffset) => new($"Invalid UTF-8 at byte {byteOffset}.");

    private const byte TooShort = 1, TooLong = 2, Overlong3 = 4, TooLarge = 8, Surrogate = 16,
        Overlong2 = 32, Overlong4OrTooLarge = 64, TwoContinuations = 128;
    private const byte Carry = TooShort | TooLong | TwoContinuations;
    private const byte LargeLead = Carry | TooLarge | Overlong4OrTooLarge;

    // Three nibble lookups classify adjacent byte pairs. A flag survives only when
    // all three nibbles agree. The high bit means both bytes are continuations.
    private static readonly Vector128<byte> PrevHigh = Vector128.Create(
        TooLong, TooLong, TooLong, TooLong, TooLong, TooLong, TooLong, TooLong,
        TwoContinuations, TwoContinuations, TwoContinuations, TwoContinuations,
        TooShort | Overlong2, TooShort, TooShort | Overlong3 | Surrogate, TooShort | TooLarge | Overlong4OrTooLarge);
    private static readonly Vector128<byte> PrevLow = Vector128.Create(
        Carry | Overlong3 | Overlong2 | Overlong4OrTooLarge, Carry | Overlong2, Carry, Carry,
        Carry | TooLarge, LargeLead, LargeLead, LargeLead,
        LargeLead, LargeLead, LargeLead, LargeLead, LargeLead, LargeLead | Surrogate, LargeLead, LargeLead);
    private static readonly Vector128<byte> ThisHigh = Vector128.Create(
        TooShort, TooShort, TooShort, TooShort, TooShort, TooShort, TooShort, TooShort,
        TooLong | Overlong2 | TwoContinuations | Overlong3 | Overlong4OrTooLarge,
        TooLong | Overlong2 | TwoContinuations | Overlong3 | TooLarge,
        TooLong | Overlong2 | TwoContinuations | Surrogate | TooLarge,
        TooLong | Overlong2 | TwoContinuations | Surrogate | TooLarge,
        TooShort, TooShort, TooShort, TooShort);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector128<byte> Check(Vector128<byte> previous, Vector128<byte> current)
    {
        var prev1 = AdvSimd.ExtractVector128(previous, current, 15);
        var prev2 = AdvSimd.ExtractVector128(previous, current, 14);
        var prev3 = AdvSimd.ExtractVector128(previous, current, 13);
        var pair = AdvSimd.Arm64.VectorTableLookup(PrevHigh, AdvSimd.ShiftRightLogical(prev1, 4))
                 & AdvSimd.Arm64.VectorTableLookup(PrevLow, prev1 & Vector128.Create((byte)15))
                 & AdvSimd.Arm64.VectorTableLookup(ThisHigh, AdvSimd.ShiftRightLogical(current, 4));
        // A third or fourth continuation byte is required when a suitable lead
        // occurs two or three positions back. XOR detects both missing and extra bytes.
        var continuation = AdvSimd.SubtractSaturate(prev2, Vector128.Create((byte)0x60))
                         | AdvSimd.SubtractSaturate(prev3, Vector128.Create((byte)0x70));
        return pair ^ (continuation & Vector128.Create(TwoContinuations));
    }

    internal static bool IsValidTailOrFallback(ReadOnlySpan<byte> utf8)
    {
        if (!Vector128.IsHardwareAccelerated || !AdvSimd.Arm64.IsSupported || utf8.Length < BlockSize)
            return Utf8.IsValid(utf8);

        // The scalar remainder can start at any of the last 63 bytes. Validate
        // this region once, backing up to the lead if the boundary splits a rune.
        int tail = utf8.Length - BlockSize;
        int firstPossibleLead = Math.Max(0, tail - 3);
        while (tail > firstPossibleLead && (utf8[tail] & 0xc0) == 0x80) tail--;
        return Utf8.IsValid(utf8[tail..]);
    }

    // The string classifier already loaded these exact 64 bytes. Non-ASCII
    // bytes are legal only in strings. Other JSON tokens consume ASCII only;
    // an exactly reused skipped container was validated on its first visit.
    internal static bool IsValidStringBlock(ReadOnlySpan<byte> input, int index, Vector128<byte> a,
        Vector128<byte> b, Vector128<byte> c, Vector128<byte> d)
    {
        // A window can start in the middle of a scalar. Use the actual preceding
        // bytes so the lookup4 back-references work without an aligned stream.
        Vector128<byte> previous;
        if (index >= 16)
        {
            previous = Vector128.LoadUnsafe(ref MemoryMarshal.GetReference(input), (nuint)(index - 16));
        }
        else
        {
            Span<byte> prefix = stackalloc byte[16];
            prefix.Clear();
            input[..index].CopyTo(prefix[(16 - index)..]);
            previous = Vector128.LoadUnsafe(ref MemoryMarshal.GetReference(prefix));
        }
        var errors = (Check(previous, a) | Check(a, b)) | (Check(b, c) | Check(c, d));
        if (errors != Vector128<byte>.Zero) return false;

        // At most one scalar can extend past this window. Check it here even
        // if the next window is entirely ASCII or the source ends here.
        int end = index + BlockSize;
        int lead = d[15] >= 0xc0 ? end - 1 :
                   d[14] >= 0xe0 ? end - 2 :
                   d[13] >= 0xf0 ? end - 3 : -1;
        return lead < 0 || Rune.DecodeFromUtf8(input[lead..], out _, out _) == OperationStatus.Done;
    }
}
