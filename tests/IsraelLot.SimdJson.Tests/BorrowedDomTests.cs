using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Xunit;

namespace IsraelLot.SimdJson.Tests;

public class BorrowedDomTests
{
    [Fact]
    public void PlainNamesAndValuesPointIntoTheOriginalMemorySlice()
    {
        ReadOnlySpan<byte> json = """{"café":"🌲","caf\u00e9":"a\n\uD83D\uDE80","empty":""}"""u8;
        byte[] source = [0xff, 0xef, 0xbb, 0xbf, .. json, 0xff];
        using var document = SimdJsonDocument.ParseBorrowed(source.AsMemory(1, source.Length - 2));

        var properties = document.Root.EnumerateObject().ToArray();
        Assert.Equal(new[] { "café", "café", "empty" }, properties.Select(p => p.Name));
        var name = properties[0].NameUtf8;
        var text = properties[0].Value.GetUtf8String();
        var sourceName = source.AsSpan(source.AsSpan().IndexOf("café"u8));
        var sourceText = source.AsSpan(source.AsSpan().IndexOf("🌲"u8));
        Assert.True(Unsafe.AreSame(ref MemoryMarshal.GetReference(name), ref MemoryMarshal.GetReference(sourceName)));
        Assert.True(Unsafe.AreSame(ref MemoryMarshal.GetReference(text), ref MemoryMarshal.GetReference(sourceText)));
        Assert.True(text.SequenceEqual("🌲"u8));
        Assert.Equal("🌲", document.Root.GetProperty("café"u8).GetString());
        Assert.True(properties[1].NameUtf8.SequenceEqual("café"u8));
        Assert.Equal("a\n🚀", properties[1].Value.GetString());
        Assert.True(properties[2].Value.GetUtf8String().IsEmpty);

        var output = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(output))
            document.WriteTo(writer);
        var written = SimdJsonDocument.Parse(output.WrittenSpan).Root.EnumerateObject().ToArray();
        Assert.Equal(properties.Select(p => (p.Name, p.Value.GetString())),
                     written.Select(p => (p.Name, p.Value.GetString())));
    }

    [Fact]
    public void PublicEscapedUtf8ViewsNeverExposeReturnedPoolStorage()
    {
        var doc = SimdJsonDocument.ParseBorrowed("""{"a\nb":"v\tu"}"""u8.ToArray());
        var property = doc.Root.EnumerateObject().Single();
        Parallel.For(0, 12, _ =>
        {
            Assert.True(property.NameUtf8.SequenceEqual("a\nb"u8));
            Assert.True(property.Value.GetUtf8String().SequenceEqual("v\tu"u8));
        });
        var name = property.NameUtf8;
        var value = property.Value.GetUtf8String();
        doc.Dispose();
        using var replacement = SimdJsonDocument.ParseBorrowed("""{"c\nd":"w\tx"}"""u8.ToArray());
        // A stale span cannot enforce disposal. It must never reveal the next pool renter's data.
        Assert.True(name.SequenceEqual("a\nb"u8));
        Assert.True(value.SequenceEqual("v\tu"u8));
    }

    [Fact]
    public void WriterCallbackCannotExposeAnotherDocumentsEscapedString()
    {
        // Both JSON inputs decode to plain ASCII. The writer can copy their UTF-8
        // directly into the output buffer after invoking the caller's GetMemory.
        using var source = SimdJsonDocument.ParseBorrowed("\"\\u0041B\""u8.ToArray());
        BorrowedSimdJsonDocument? replacement = null;
        var output = new CallbackBufferWriter(() =>
        {
            source.Dispose();
            replacement = SimdJsonDocument.ParseBorrowed("\"\\u0058Y\""u8.ToArray());
        });
        try
        {
            using (var writer = new Utf8JsonWriter(output))
                source.WriteTo(writer);
            Assert.NotNull(replacement);
            Assert.True(output.Written.SequenceEqual("\"AB\""u8));
        }
        finally
        {
            replacement?.Dispose();
        }
    }

    private sealed class CallbackBufferWriter(Action callback) : IBufferWriter<byte>
    {
        private readonly ArrayBufferWriter<byte> _output = new();
        private Action? _beforeFirstRequest = callback;
        public ReadOnlySpan<byte> Written => _output.WrittenSpan;
        public void Advance(int count) => _output.Advance(count);
        public Span<byte> GetSpan(int sizeHint = 0) => GetMemory(sizeHint).Span;
        public Memory<byte> GetMemory(int sizeHint = 0)
        {
            var action = _beforeFirstRequest;
            _beforeFirstRequest = null;
            action?.Invoke();
            return _output.GetMemory(sizeHint);
        }
    }

    [Fact]
    public void DisposedViewsRejectAccessWhileAReplacementDocumentIsLive()
    {
        byte[] input = """{"items":[1,2],"s":"x\ny","other":false}"""u8.ToArray();
        var document = SimdJsonDocument.ParseBorrowed(input);
        var root = document.Root;
        var properties = root.EnumerateObject();
        Assert.True(properties.MoveNext());
        var property = properties.Current;
        var items = property.Value.EnumerateArray();
        Assert.True(items.MoveNext());
        var first = items.Current;
        var escaped = root.GetProperty("s"u8);

        document.Dispose();
        using var replacement = SimdJsonDocument.ParseBorrowed(input);
        document.Dispose();
        Assert.Throws<ObjectDisposedException>(() => document.Root);
        Assert.Throws<ObjectDisposedException>(() => root.ValueKind);
        Assert.Throws<ObjectDisposedException>(() => property.Name);
        Assert.Throws<ObjectDisposedException>(() => property.Value);
        Assert.Throws<ObjectDisposedException>(() => items.Current);
        Assert.Throws<ObjectDisposedException>(() => items.MoveNext());
        Assert.Throws<ObjectDisposedException>(() => properties.Current);
        Assert.Throws<ObjectDisposedException>(() => properties.MoveNext());
        Assert.Throws<ObjectDisposedException>(() => first.GetInt64());
        Assert.Throws<ObjectDisposedException>(() => escaped.GetString());
        Assert.Equal("x\ny", replacement.Root.GetProperty("s"u8).GetString());
    }

    [Fact]
    public void FailedLargeParsesHaveOwnedModeDiagnosticsAndPreserveLiveDocuments()
    {
        var json = new StringBuilder("[");
        for (int i = 0; i < 300; i++)
            json.Append("""{"s":"a\tb","n":-1},""");
        byte[] invalid = Encoding.UTF8.GetBytes(json + "\"\\uD800\"]");
        byte[] valid = Encoding.UTF8.GetBytes(json + "null]");
        Assert.False(SimdJsonDocument.TryParse(invalid, out _, out var expected));

        Assert.True(SimdJsonDocument.TryParseBorrowed(valid, out var first, out var ok));
        Assert.Equal(default, ok);
        using (first)
        {
            for (int i = 0; i < 3; i++)
            {
                Assert.False(SimdJsonDocument.TryParseBorrowed(invalid, out var failed, out var error));
                Assert.Null(failed);
                Assert.Equal(expected, error);
                using var next = SimdJsonDocument.ParseBorrowed(valid);
                Assert.Equal(301, next.Root.EnumerateArray().Count());
            }
            Assert.Equal("a\tb", first.Root.EnumerateArray().First().GetProperty("s"u8).GetString());
            Assert.Equal(expected, Assert.Throws<SimdJsonException>(() => SimdJsonDocument.ParseBorrowed(invalid)).Error);
        }
    }

    [Fact]
    public void DiagnosticsUseTheMemorySliceAsOriginAndRespectMaximumDepth()
    {
        byte[] invalid = [0xff, 0xef, 0xbb, 0xbf, (byte)'[', (byte)'"', 0xc0, (byte)'"', (byte)']'];
        Assert.False(SimdJsonDocument.TryParseBorrowed(invalid.AsMemory(1), out var failed, out var error));
        Assert.Null(failed);
        Assert.Equal(new SimdJsonError(SimdJsonErrorCode.InvalidUtf8, 5), error);
        byte[] nested = "[[1]]"u8.ToArray();
        Assert.False(SimdJsonDocument.TryParseBorrowed(nested, out _, out error, maxDepth: 1));
        Assert.Equal(new SimdJsonError(SimdJsonErrorCode.DepthExceeded, 1), error);
        using var doc = SimdJsonDocument.ParseBorrowed(nested, maxDepth: 2);
        Assert.Equal(1L, doc.Root.EnumerateArray().Single().EnumerateArray().Single().GetInt64());
        Assert.Throws<ArgumentOutOfRangeException>(() => SimdJsonDocument.ParseBorrowed(nested, maxDepth: 0));
    }
}
