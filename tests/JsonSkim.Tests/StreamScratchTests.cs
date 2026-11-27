using System.Buffers;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Xunit;

namespace JsonSkim.Tests;

public class StreamScratchTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FailedSequenceReleasesOversizedScratchWhileStillAlive(bool throwOnRead)
    {
        byte[] json = Encoding.UTF8.GetBytes("[\"" + new string('x', 160_000));
        var fault = new IOException("Interrupted token read.");
        using var stream = throwOnRead ? new FaultAtEndStream(json, fault) : new MemoryStream(json);
        var sequence = JsonSkimParser.EnumerateArray<string>(stream);
        var scratch = ObserveFailedToken(Captured<StreamProjectionReader>(sequence), () =>
        {
            using var items = sequence.GetEnumerator();
            if (throwOnRead)
                Assert.Same(fault, Assert.Throws<IOException>(() => items.MoveNext()));
            else
                Assert.Throws<JsonException>(() => items.MoveNext());
        });

        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        Assert.False(scratch.TryGetTarget(out _));
        Assert.True(stream.CanRead);
        GC.KeepAlive(sequence);
    }

    [Fact]
    public void MissingColonReleasesOversizedPropertyNameScratch()
    {
        byte[] json = Encoding.UTF8.GetBytes("{\"" + new string('x', 160_000) + "\"}");
        using var stream = new MemoryStream(json);
        var reader = new StreamProjectionReader(stream, 64);
        reader.BeginObject();
        var scratch = ObserveFailedToken(reader, () =>
            Assert.Throws<JsonException>(() => { reader.ReadPropertyName(int.MaxValue, out _); }));

        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        Assert.False(scratch.TryGetTarget(out _));
        GC.KeepAlive(reader);
    }

    // Remember the actual backing array, independently of whether the cursor replaced
    // its writer. Drop the test's own strong references before forcing collection.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference<byte[]> ObserveFailedToken(StreamProjectionReader reader, Action fail)
    {
        var writer = Captured<ArrayBufferWriter<byte>>(reader);
        fail();
        Assert.True(writer.WrittenCount > 64 * 1024);
        Assert.True(MemoryMarshal.TryGetArray(writer.WrittenMemory, out var segment));
        return new WeakReference<byte[]>(segment.Array!);
    }

    // Locate the captured cursor by type so the test is independent of iterator field names.
    private static T Captured<T>(object owner) where T : class =>
        owner.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(field => field.FieldType == typeof(T)).Select(field => field.GetValue(owner)).OfType<T>().First();

    private sealed class FaultAtEndStream(byte[] bytes, IOException fault) : MemoryStream(bytes)
    {
        public override int Read(byte[] buffer, int offset, int count) =>
            Position == Length ? throw fault : base.Read(buffer, offset, count);
    }
}
