using ErrorOr;
using System.Text;
using Xunit;

namespace Forge.Next.Formatters.Newtonsoft.Tests;

/// <summary>
/// Tests of <see cref="DataFormatterExtensions"/> from Forge.Next.Formatters, applied to
/// <see cref="NewtonsoftJsonFormatter{T}"/>: the formatter is an <see cref="IDataFormatter{T}"/>, so the GZip-aware
/// extension methods compose with it. A call on a stream reaches the extension only when it names
/// <c>compress</c> / <c>decompress</c>; without them it binds to the formatter's own method. A call on a
/// <see cref="FileInfo"/> always reaches the extension.
/// </summary>
public class DataFormatterExtensionsTests
{
    /// <summary>The two bytes every GZip stream starts with.</summary>
    private static readonly byte[] GZipMagic = new byte[] { 0x1F, 0x8B };

    /// <summary>
    /// <c>compress: true</c> writes GZip data (it starts with <c>1F 8B</c>), and <c>decompress: true</c> reads
    /// the object back.
    /// </summary>
    [Fact]
    public async Task WriteAsyncThenReadAsync_CompressedStream_RoundTripsObject_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        NewtonsoftJsonSampleData original = new NewtonsoftJsonSampleData { Name = "gzip", Value = 5 };
        using MemoryStream buffer = new MemoryStream();

        // Act (write): serialize and compress through the extension method.
        ErrorOr<Success> writeResult = await formatter.WriteAsync(original, buffer, compress: true);
        Assert.False(writeResult.IsError);
        byte[] written = buffer.ToArray();

        // Act (read): rewind, decompress and deserialize.
        buffer.Position = 0;
        ErrorOr<NewtonsoftJsonSampleData?> readResult = await formatter.ReadAsync(buffer, decompress: true);

        // Assert: GZip on the wire, the same object back.
        Assert.Equal(GZipMagic, written.Take(2).ToArray());
        Assert.False(readResult.IsError);
        Assert.Equal("gzip", readResult.Value!.Name);
        Assert.Equal(5, readResult.Value!.Value);
    }

    /// <summary>
    /// <c>compress: false</c> and <c>decompress: false</c> pass the plain JSON through.
    /// </summary>
    [Fact]
    public async Task WriteAsyncThenReadAsync_UncompressedStream_RoundTripsObject_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        NewtonsoftJsonSampleData original = new NewtonsoftJsonSampleData { Name = "plain", Value = 6 };
        using MemoryStream buffer = new MemoryStream();

        // Act (write)
        ErrorOr<Success> writeResult = await formatter.WriteAsync(original, buffer, compress: false);
        Assert.False(writeResult.IsError);
        string json = Encoding.UTF8.GetString(buffer.ToArray());

        // Act (read)
        buffer.Position = 0;
        ErrorOr<NewtonsoftJsonSampleData?> readResult = await formatter.ReadAsync(buffer, decompress: false);

        // Assert: plain JSON on the wire, the same object back.
        Assert.StartsWith("{", json);
        Assert.False(readResult.IsError);
        Assert.Equal("plain", readResult.Value!.Name);
        Assert.Equal(6, readResult.Value!.Value);
    }

    /// <summary>
    /// The <see cref="FileInfo"/> overloads write a compressed file and read it back (compression is their
    /// default).
    /// </summary>
    [Fact]
    public async Task WriteAsyncThenReadAsync_File_RoundTripsObject_Test()
    {
        // Arrange: a file of its own in the temporary folder.
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        NewtonsoftJsonSampleData original = new NewtonsoftJsonSampleData { Name = "file", Value = 8 };
        FileInfo file = new FileInfo(Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json.gz"));

        try
        {
            // Act
            ErrorOr<Success> writeResult = await formatter.WriteAsync(original, file);
            ErrorOr<NewtonsoftJsonSampleData?> readResult = await formatter.ReadAsync(file);

            // Assert: the file is GZip, and the same object comes back.
            Assert.False(writeResult.IsError);
            Assert.Equal(GZipMagic, File.ReadAllBytes(file.FullName).Take(2).ToArray());
            Assert.False(readResult.IsError);
            Assert.Equal("file", readResult.Value!.Name);
            Assert.Equal(8, readResult.Value!.Value);
        }
        finally
        {
            // Cleanup
            file.Refresh();
            if (file.Exists) file.Delete();
        }
    }

    /// <summary>
    /// A cancelled token passes through the extension to the formatter, whose
    /// <see cref="OperationCanceledException"/> reaches the caller.
    /// </summary>
    [Fact]
    public async Task WriteAsync_CompressedStreamCancelledToken_ThrowsOperationCanceledException_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using MemoryStream buffer = new MemoryStream();
        using CancellationTokenSource cts = new CancellationTokenSource();
        cts.Cancel();

        // Act + Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => formatter.WriteAsync(new NewtonsoftJsonSampleData { Name = "x", Value = 1 }, buffer, compress: true, cancellationToken: cts.Token));
        Assert.Equal(0, buffer.Length);
    }
}
