using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

#if JSONSKIM
namespace JsonSkim;
#else
namespace IsraelLot.SimdJson;
#endif

public ref partial struct ProjectionReader
{
    // Cache quote, escape and control positions. Nearby keys and values often
    // share a block, so they can all use the same four vector loads.
    private ReadOnlySpan<byte> ReadRawString() => ReadRawString(out _);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool TryGetPlainStringEnd(int start, out int end)
    {
        end = start;
        if (!TryGetStringStops(start, out ulong stops) || stops == 0) return false;
        end += BitOperations.TrailingZeroCount(stops);
        // The set bit identifies a lane of a fully in-bounds 64-byte block.
        return Unsafe.Add(ref MemoryMarshal.GetReference(input), end) == '"';
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool TryGetStringStops(int start, out ulong stops)
    {
        int lane = start - stringBlockEnd + 64;
        if (Vector128.IsHardwareAccelerated && (uint)lane >= 64 && start <= input.Length - 64)
        {
            stringStops = GetStringStops(start);
            stringBlockEnd = start + 64;
            lane = 0;
        }
        stops = stringStops >> lane;
        return (uint)lane < 64;
    }

    private ReadOnlySpan<byte> ReadRawString(out bool escaped)
    {
        escaped = false;
        if (!Consume((byte)'"')) Fail();
        int start = position;
        int i = start;
        while (i < input.Length)
        {
            if (TryGetStringStops(i, out ulong remaining))
            {
                if (remaining == 0)
                {
                    i = stringBlockEnd;
                    continue;
                }
                i += BitOperations.TrailingZeroCount(remaining);
            }
            byte c = input[i++];
            if (c == '"')
            {
                position = i;
                return input.Slice(start, i - start - 1);
            }
            if (c == '\\')
            {
                escaped = true;
                if (TryReadEscape(input, ref i, out _)) continue;
            }
            else if (c >= 32) continue;
            position = i - 1;
            Fail();
        }
        position = i;
        Fail();
        return default;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ulong GetStringStops(int start)
    {
        ref byte first = ref MemoryMarshal.GetReference(input);
        var rawA = Vector128.LoadUnsafe(ref first, (nuint)start);
        var rawB = Vector128.LoadUnsafe(ref first, (nuint)(start + 16));
        var rawC = Vector128.LoadUnsafe(ref first, (nuint)(start + 32));
        var rawD = Vector128.LoadUnsafe(ref first, (nuint)(start + 48));
        if (AdvSimd.Arm64.IsSupported && AdvSimd.Arm64.MaxAcross((rawA | rawB) | (rawC | rawD)).ToScalar() >= 0x80
            && !ProjectionUtf8.IsValidStringBlock(input, start, rawA, rawB, rawC, rawD))
        {
            if (!validateOnlyConsumed) Fail();
            // SIMD lookahead can include bytes beyond a first-match result. Verify the
            // exact prefix at completion before attributing this error to consumed text.
            recheckPrefixUtf8 = true;
        }

        var a = StringStops16(rawA);
        var b = StringStops16(rawB);
        var c = StringStops16(rawC);
        var d = StringStops16(rawD);
        if (AdvSimd.Arm64.IsSupported)
        {
            // Each flagged lane contributes its bit within a group of eight.
            // Three pairwise sums pack 64 lanes into the low eight bytes.
            var weights = Vector128.Create(0x8040201008040201UL).AsByte();
            var ab = AdvSimd.Arm64.AddPairwise(a & weights, b & weights);
            var cd = AdvSimd.Arm64.AddPairwise(c & weights, d & weights);
            var pairs = AdvSimd.Arm64.AddPairwise(ab, cd);
            return AdvSimd.Arm64.AddPairwise(pairs, pairs).AsUInt64().ToScalar();
        }
        return a.ExtractMostSignificantBits() | ((ulong)b.ExtractMostSignificantBits() << 16) |
            ((ulong)c.ExtractMostSignificantBits() << 32) | ((ulong)d.ExtractMostSignificantBits() << 48);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector128<byte> StringStops16(Vector128<byte> value) =>
        Vector128.Equals(value, Vector128.Create((byte)'"')) |
        Vector128.Equals(value, Vector128.Create((byte)'\\')) |
        Vector128.LessThan(value, Vector128.Create((byte)32));
}
