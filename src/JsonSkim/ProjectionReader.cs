using System.Buffers;
using System.Buffers.Binary;
using System.Buffers.Text;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace JsonSkim;

/// <summary>UTF-8 cursor used by generated POCO deserializers.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public ref partial struct ProjectionReader
{
    internal const int StackCheckDepth = 64;
    /// <summary>The default maximum number of nested JSON containers.</summary>
    public const int DefaultMaxDepth = 64;

    private readonly ReadOnlySpan<byte> input;
    private readonly int maxDepth;
    private readonly long inputOffset;
    private readonly bool useUtf16Offsets;
    private int depth;
    private int position;
    private int stringBlockEnd;
    private ulong stringStops;
    private ValidatedRegions recentContainers;
    private int nextRegion;

    /// <summary>Starts reading one UTF-8 JSON value.</summary>
    public ProjectionReader(ReadOnlySpan<byte> utf8, int maxDepth = DefaultMaxDepth) : this(utf8, maxDepth, 0) { }

    /// <summary>Creates a reader for the generated UTF-8 or transcoded UTF-16 entry point.</summary>
    public static ProjectionReader Create(ReadOnlySpan<byte> utf8, int maxDepth, bool useUtf16Offsets) =>
        new(utf8, maxDepth, 0, useUtf16Offsets);

    internal ProjectionReader(ReadOnlySpan<byte> utf8, int maxDepth, long inputOffset, bool useUtf16Offsets = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDepth);
        if (!Utf8Validator.IsValidTailOrFallback(utf8)) ThrowInvalidUtf8(utf8, inputOffset);
        this.inputOffset = inputOffset;
        this.useUtf16Offsets = useUtf16Offsets;
        input = utf8;
        this.maxDepth = maxDepth;
        position = 0;
        depth = 0;
        SkipWhitespace();
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private readonly void Fail() => FailAt(position);

    [DoesNotReturn]
    private readonly void FailAt(int index)
    {
        if (index < input.Length && input[index] >= 0x80 &&
            Rune.DecodeFromUtf8(input[index..], out _, out _) != OperationStatus.Done)
            throw Utf8Validator.InvalidSequence(inputOffset + index);
        throw new JsonException($"Unexpected JSON at {FormatPosition(index)}.");
    }

    private readonly string FormatPosition(int index)
    {
        if (!useUtf16Offsets) return $"byte {inputOffset + index}";
        return $"character {Encoding.UTF8.GetCharCount(input[..index])}";
    }

    // Literal fast paths match whole tokens. On failure, recover the cursor
    // position that a streaming comparison reaches before its first mismatch.
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private readonly void FailScalar()
    {
        var bytes = input[position..];
        ReadOnlySpan<byte> literal = bytes.IsEmpty ? default : bytes[0] switch
        {
            (byte)'n' => "null"u8,
            (byte)'t' => "true"u8,
            (byte)'f' => "false"u8,
            _ => default
        };
        int matched = bytes.CommonPrefixLength(literal);
        FailAt(matched < literal.Length ? position + matched : position);
    }

    // Locate the first invalid sequence only after the fast validator has rejected the input.
    [DoesNotReturn]
    private static void ThrowInvalidUtf8(ReadOnlySpan<byte> utf8, long inputOffset)
    {
        int index = 0;
        while (index < utf8.Length && Rune.DecodeFromUtf8(utf8[index..], out _, out int consumed) == OperationStatus.Done)
            index += consumed;
        throw Utf8Validator.InvalidSequence(inputOffset + index);
    }

    /// <summary>Reports a missing required property at the end of the current object.</summary>
    [DoesNotReturn]
    public readonly void ThrowMissingProperty(string name) =>
        throw new JsonException($"Missing required property '{name}' at {FormatPosition(position)}.");

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SkipWhitespace()
    {
        int i = position;
        if ((uint)i >= (uint)input.Length || input[i] > ' ') return;
        while (i < input.Length)
        {
            byte c = input[i];
            if (c == ' ')
            {
                if (i <= input.Length - 8)
                {
                    ulong difference = BinaryPrimitives.ReadUInt64LittleEndian(input[i..]) ^ 0x2020202020202020UL;
                    i += BitOperations.TrailingZeroCount(difference) >> 3;
                    continue;
                }
            }
            else if (c is not ((byte)'\n' or (byte)'\t' or (byte)'\r')) break;
            i++;
        }
        position = i;
    }

    private bool Consume(byte b)
    {
        if ((uint)position >= (uint)input.Length || input[position] != b) return false;
        position++;
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void AfterName()
    {
        // Compact and space-separated members can advance straight to the value.
        int i = position;
        if (i < input.Length - 2 && input[i] == ':')
        {
            if (input[i + 1] == ' ' && input[i + 2] > ' ')
            {
                position = i + 2;
                return;
            }
            if (input[i + 1] > ' ')
            {
                position = i + 1;
                return;
            }
        }

        SkipWhitespace();
        if (!Consume((byte)':')) Fail();
        SkipWhitespace();
    }

    /// <summary>Checks that the entire input contains exactly the value just read.</summary>
    public void Complete()
    {
        SkipWhitespace();
        if (position != input.Length || depth != 0) Fail();
    }

    /// <summary>Consumes a null value if present.</summary>
    public bool TryReadNull()
    {
        if ((uint)position >= (uint)input.Length || input[position] != 'n') return false;
        if (!input[position..].StartsWith("null"u8)) FailScalar();
        position += 4;
        return true;
    }

    private void BeginContainer(byte opening)
    {
        if (depth >= maxDepth || !Consume(opening)) Fail();
        // Generated readers for recursive POCOs nest calls. A caller can raise the JSON
        // depth limit above the default, so check the execution stack on that path.
        if (depth >= StackCheckDepth && !RuntimeHelpers.TryEnsureSufficientExecutionStack())
            throw new JsonException("Insufficient execution stack for the requested JSON nesting depth.");
        depth++;
    }

    /// <summary>Enters the object at the cursor.</summary>
    public void BeginObject() => BeginContainer((byte)'{');

    /// <summary>Enters the array at the cursor.</summary>
    public void BeginArray() => BeginContainer((byte)'[');

    /// <summary>Positions the cursor at the first member, or consumes an empty container's closing delimiter.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool HasMembers(byte closing)
    {
        SkipWhitespace();
        if (!Consume(closing)) return true;
        depth--;
        return false;
    }

    /// <summary>Consumes a comma before the next member or the closing delimiter after the last member.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoreMembers(byte closing)
    {
        SkipWhitespace();
        if ((uint)position >= (uint)input.Length) Fail();
        byte delimiter = input[position];
        if (delimiter == ',')
        {
            position++;
            SkipWhitespace();
            return true;
        }
        if (delimiter != closing) Fail();
        position++;
        depth--;
        return false;
    }

    // A compact unescaped name, its colon and the value start often lie inside
    // one classified string block. Consume the whole member prefix in that case.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool TryPlainName(out ReadOnlySpan<byte> name)
    {
        ref byte origin = ref MemoryMarshal.GetReference(input);
        name = default;
        if ((uint)position >= (uint)input.Length || Unsafe.Add(ref origin, position) != '"') return false;
        int start = position + 1;
        if (!TryGetPlainStringEnd(start, out int end) || end >= input.Length - 2 || Unsafe.Add(ref origin, end + 1) != ':')
            return false;

        int value = end + 2;
        if (Unsafe.Add(ref origin, value) == ' ') value++;
        if ((uint)value >= (uint)input.Length || Unsafe.Add(ref origin, value) <= ' ') return false;
        // The closing quote is in the classified input block and the colon/value
        // bounds above guarantee that the entire property name is inside the input.
        name = MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref origin, start), end - start);
        position = value;
        return true;
    }

    /// <summary>Reads an object property name and positions the cursor at its value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<byte> ReadPropertyName(out bool escaped)
    {
        if (TryPlainName(out var name))
        {
            escaped = false;
            return name;
        }
        name = ReadRawString(out escaped);
        AfterName();
        return name;
    }

    /// <summary>Returns an owned, unescaped dictionary key and positions the cursor at its value.</summary>
    public string ReadDictionaryKey()
    {
        if (TryPlainName(out var name)) return Encoding.UTF8.GetString(name);
        string key = ReadString();
        AfterName();
        return key;
    }

    // Start just after the backslash. On success index points past the escape.
    // On failure it points at the first invalid byte or at the end of an incomplete prefix.
    internal static OperationStatus DecodeEscape(ReadOnlySpan<byte> bytes, ref int index, out Rune rune)
    {
        rune = default;
        if (index == bytes.Length) return OperationStatus.NeedMoreData;
        byte mark = bytes[index];
        if (mark != 'u')
        {
            int scalar = mark switch
            {
                (byte)'"' or (byte)'/' or (byte)'\\' => mark,
                (byte)'b' => '\b',
                (byte)'f' => '\f',
                (byte)'n' => '\n',
                (byte)'r' => '\r',
                (byte)'t' => '\t',
                _ => -1
            };
            if (!Rune.TryCreate(scalar, out rune)) return OperationStatus.InvalidData;
            index++;
            return OperationStatus.Done;
        }

        index++;
        var status = ReadEscapeCodeUnit(bytes, ref index, expectLow: false, out char first);
        if (status != OperationStatus.Done) return status;
        if (Rune.TryCreate(first, out rune)) return OperationStatus.Done;

        int matched = bytes[index..].CommonPrefixLength("\\u"u8);
        index += matched;
        if (matched != 2) return index == bytes.Length ? OperationStatus.NeedMoreData : OperationStatus.InvalidData;
        status = ReadEscapeCodeUnit(bytes, ref index, expectLow: true, out char second);
        if (status == OperationStatus.Done) rune = new Rune(first, second);
        return status;
    }

    private static OperationStatus ReadEscapeCodeUnit(ReadOnlySpan<byte> bytes, ref int index, bool expectLow, out char result)
    {
        result = default;
        int value = 0;
        for (int i = 0; i < 4; i++)
        {
            if (index == bytes.Length) return OperationStatus.NeedMoreData;
            int c = bytes[index];
            int digit = c - '0';
            if ((uint)digit > 9)
            {
                digit = (c | 32) - 'a';
                if ((uint)digit > 5) return OperationStatus.InvalidData;
                digit += 10;
            }
            value = (value << 4) + digit;
            // A low surrogate begins with DC..DF. Reject an impossible prefix as soon
            // as it is known, including when the next stream read would end at EOF.
            if ((i == 0 && expectLow && digit != 0xD) ||
                (i == 1 && (value is >= 0xDC and <= 0xDF) != expectLow))
                return OperationStatus.InvalidData;
            index++;
        }
        result = (char)value;
        return OperationStatus.Done;
    }

    /// <summary>Compares a validated property token against a decoded ordinal UTF-8 name.</summary>
    public static bool NameEquals(ReadOnlySpan<byte> rawName, ReadOnlySpan<byte> expectedUtf8)
    {
        if (rawName.Length == expectedUtf8.Length)
            return rawName.SequenceEqual(expectedUtf8) && !expectedUtf8.Contains((byte)'\\');
        if (rawName.Length < expectedUtf8.Length) return false;
        int slash = rawName.IndexOf((byte)'\\');
        if (slash < 0) return false;

        Span<byte> encoded = stackalloc byte[4];
        while (slash >= 0)
        {
            if (!expectedUtf8.StartsWith(rawName[..slash])) return false;
            expectedUtf8 = expectedUtf8[slash..];
            int consumed = slash + 1;
            if (DecodeEscape(rawName, ref consumed, out var rune) != OperationStatus.Done) return false;
            int length = rune.EncodeToUtf8(encoded);
            if (!expectedUtf8.StartsWith(encoded[..length])) return false;
            expectedUtf8 = expectedUtf8[length..];
            rawName = rawName[consumed..];
            slash = rawName.IndexOf((byte)'\\');
        }
        return expectedUtf8.SequenceEqual(rawName);
    }

    /// <summary>Materializes the current JSON string as a .NET string.</summary>
    public string ReadString()
    {
        int start = position;
        var raw = ReadRawString(out bool escaped);
        if (!escaped) return Encoding.UTF8.GetString(raw);
        var stringReader = new Utf8JsonReader(input[start..position]);
        stringReader.Read();
        return stringReader.GetString()!;
    }

    /// <summary>Reads a JSON boolean.</summary>
    public bool ReadBoolean()
    {
        var bytes = input[position..];
        if (bytes.StartsWith("true"u8)) { position += 4; return true; }
        if (bytes.StartsWith("false"u8)) { position += 5; return false; }
        FailScalar();
        return false;
    }

    private ReadOnlySpan<byte> ReadNumberToken()
    {
        int start = position;
        SkipNumberToken();
        return input[start..position];
    }

    private interface INumberParser<T>
    {
        static abstract bool TryParse(ReadOnlySpan<byte> bytes, out T value, out int consumed);
    }

    // Static dispatch selects the Utf8Parser overload at compile time for both JIT and Native AOT.
    private readonly struct NumberParser :
        INumberParser<int>, INumberParser<long>, INumberParser<uint>, INumberParser<ulong>,
        INumberParser<double>, INumberParser<byte>, INumberParser<sbyte>, INumberParser<short>,
        INumberParser<ushort>, INumberParser<float>, INumberParser<decimal>
    {
        public static bool TryParse(ReadOnlySpan<byte> bytes, out int value, out int consumed) =>
            Utf8Parser.TryParse(bytes, out value, out consumed);
        public static bool TryParse(ReadOnlySpan<byte> bytes, out long value, out int consumed) =>
            Utf8Parser.TryParse(bytes, out value, out consumed);
        public static bool TryParse(ReadOnlySpan<byte> bytes, out uint value, out int consumed) =>
            Utf8Parser.TryParse(bytes, out value, out consumed);
        public static bool TryParse(ReadOnlySpan<byte> bytes, out ulong value, out int consumed) =>
            Utf8Parser.TryParse(bytes, out value, out consumed);
        public static bool TryParse(ReadOnlySpan<byte> bytes, out double value, out int consumed) =>
            Utf8Parser.TryParse(bytes, out value, out consumed);
        public static bool TryParse(ReadOnlySpan<byte> bytes, out byte value, out int consumed) =>
            Utf8Parser.TryParse(bytes, out value, out consumed);
        public static bool TryParse(ReadOnlySpan<byte> bytes, out sbyte value, out int consumed) =>
            Utf8Parser.TryParse(bytes, out value, out consumed);
        public static bool TryParse(ReadOnlySpan<byte> bytes, out short value, out int consumed) =>
            Utf8Parser.TryParse(bytes, out value, out consumed);
        public static bool TryParse(ReadOnlySpan<byte> bytes, out ushort value, out int consumed) =>
            Utf8Parser.TryParse(bytes, out value, out consumed);
        public static bool TryParse(ReadOnlySpan<byte> bytes, out float value, out int consumed) =>
            Utf8Parser.TryParse(bytes, out value, out consumed);
        public static bool TryParse(ReadOnlySpan<byte> bytes, out decimal value, out int consumed) =>
            Utf8Parser.TryParse(bytes, out value, out consumed);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T ReadNumber<T, TParser>() where TParser : INumberParser<T>
    {
        int start = position;
        var token = ReadNumberToken();
        if (!TParser.TryParse(token, out var value, out int consumed) || consumed != token.Length)
            throw NumberError<T>(start);
        return value;
    }

    private readonly JsonException NumberError<T>(int start, Exception? cause = null)
    {
        bool integer = typeof(T) != typeof(decimal) && typeof(T) != typeof(float) &&
            typeof(T) != typeof(double) && typeof(T) != typeof(Half);
        string reason = integer && input[start..position].IndexOfAny((byte)'.', (byte)'e', (byte)'E') >= 0
            ? "Expected an integer" : "Number out of range";
        return new JsonException($"{reason} for {typeof(T).Name} at {FormatPosition(start)}.", cause);
    }

    /// <summary>Reads an enum's underlying integer and identifies the enum in conversion errors.</summary>
    public TInteger ReadEnumNumber<TEnum, TInteger>() where TEnum : struct, Enum
        where TInteger : struct, IBinaryInteger<TInteger>, IMinMaxValue<TInteger>
    {
        int start = position;
        var token = ReadNumberToken();
        var style = TInteger.IsNegative(TInteger.MinValue) ? NumberStyles.AllowLeadingSign : NumberStyles.None;
        if (!TInteger.TryParse(token, style, CultureInfo.InvariantCulture, out var value))
            throw NumberError<TEnum>(start);
        return value;
    }

    /// <summary>Reads a JSON number as <see langword="int"/>.</summary>
    public int ReadInt32() => ReadNumber<int, NumberParser>();

    /// <summary>Reads a JSON number as <see langword="long"/>.</summary>
    public long ReadInt64() => ReadNumber<long, NumberParser>();

    /// <summary>Reads a JSON number as <see langword="uint"/>.</summary>
    public uint ReadUInt32() => ReadNumber<uint, NumberParser>();

    /// <summary>Reads a JSON number as <see langword="ulong"/>.</summary>
    public ulong ReadUInt64() => ReadNumber<ulong, NumberParser>();

    /// <summary>Reads a JSON number as <see langword="double"/>.</summary>
    public double ReadDouble() => ReadNumber<double, NumberParser>();

    /// <summary>Reads a JSON number as <see langword="byte"/>.</summary>
    public byte ReadByte() => ReadNumber<byte, NumberParser>();

    /// <summary>Reads a JSON number as <see langword="sbyte"/>.</summary>
    public sbyte ReadSByte() => ReadNumber<sbyte, NumberParser>();

    /// <summary>Reads a JSON number as <see langword="short"/>.</summary>
    public short ReadInt16() => ReadNumber<short, NumberParser>();

    /// <summary>Reads a JSON number as <see langword="ushort"/>.</summary>
    public ushort ReadUInt16() => ReadNumber<ushort, NumberParser>();

    /// <summary>Reads a JSON number as <see langword="float"/>.</summary>
    public float ReadSingle() => ReadNumber<float, NumberParser>();

    /// <summary>Reads a JSON number as <see langword="decimal"/>.</summary>
    public decimal ReadDecimal() => ReadNumber<decimal, NumberParser>();

    private Utf8JsonReader ReadQuotedScalar()
    {
        int start = position;
        ReadRawString();
        var reader = new Utf8JsonReader(input[start..position]);
        reader.Read();
        return reader;
    }

    // Use the framework's exact temporal and wide-number formats on the validated token.
    private static readonly JsonSerializerOptions ScalarOptions = new();

    private T ReadConvertedScalar<T>(JsonConverter<T> converter, bool quoted)
    {
        int start = position;
        if (quoted) ReadRawString();
        else ReadNumberToken();
        var token = new Utf8JsonReader(input[start..position]);
        token.Read();
        try { return converter.Read(ref token, typeof(T), ScalarOptions)!; }
        catch (Exception error) when (error is FormatException or InvalidOperationException)
        {
            if (!quoted) throw NumberError<T>(start, error);
            throw new JsonException($"Invalid {typeof(T).Name} at {FormatPosition(start)}.", error);
        }
    }

    /// <summary>Reads a single UTF-16 character from a JSON string.</summary>
    public char ReadChar() => ReadConvertedScalar(JsonMetadataServices.CharConverter, true);
    /// <summary>Reads a date without a time component.</summary>
    public DateOnly ReadDateOnly() => ReadConvertedScalar(JsonMetadataServices.DateOnlyConverter, true);
    /// <summary>Reads a time of day.</summary>
    public TimeOnly ReadTimeOnly() => ReadConvertedScalar(JsonMetadataServices.TimeOnlyConverter, true);
    /// <summary>Reads a duration.</summary>
    public TimeSpan ReadTimeSpan() => ReadConvertedScalar(JsonMetadataServices.TimeSpanConverter, true);
    /// <summary>Reads a half-precision number.</summary>
    public Half ReadHalf() => ReadConvertedScalar(JsonMetadataServices.HalfConverter, false);
    /// <summary>Reads a signed 128-bit integer.</summary>
    public Int128 ReadInt128() => ReadConvertedScalar(JsonMetadataServices.Int128Converter, false);
    /// <summary>Reads an unsigned 128-bit integer.</summary>
    public UInt128 ReadUInt128() => ReadConvertedScalar(JsonMetadataServices.UInt128Converter, false);

    /// <summary>Reads a JSON string using the System.Text.Json Guid format.</summary>
    public Guid ReadGuid()
    {
        var reader = ReadQuotedScalar();
        if (!reader.TryGetGuid(out var value)) Fail();
        return value;
    }

    /// <summary>Reads a JSON string using the System.Text.Json DateTime format.</summary>
    public DateTime ReadDateTime()
    {
        var reader = ReadQuotedScalar();
        if (!reader.TryGetDateTime(out var value)) Fail();
        return value;
    }

    /// <summary>Reads a JSON string using the System.Text.Json DateTimeOffset format.</summary>
    public DateTimeOffset ReadDateTimeOffset()
    {
        var reader = ReadQuotedScalar();
        if (!reader.TryGetDateTimeOffset(out var value)) Fail();
        return value;
    }

    /// <summary>Reads a base64-encoded JSON string as a byte array.</summary>
    public byte[] ReadByteArray()
    {
        var reader = ReadQuotedScalar();
        if (!reader.TryGetBytesFromBase64(out var value)) Fail();
        return value;
    }
}
