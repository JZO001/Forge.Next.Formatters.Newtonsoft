using ErrorOr;
using global::Newtonsoft.Json;
using System.Text;
using Xunit;

namespace Forge.Next.Formatters.Newtonsoft.Tests;

/// <summary>
/// Unit tests for <see cref="NewtonsoftJsonFormatter{T}"/>, which serializes objects to JSON and back
/// using <see cref="Newtonsoft.Json.JsonConvert"/>. As with the other serialization formatters, the
/// two-stream read overload is intentionally unimplemented and returns a "forbidden" error.
/// </summary>
public class NewtonsoftJsonFormatterTests
{
    /// <summary>
    /// The default serializer settings must be a non-null instance carrying the documented defaults:
    /// ISO date handling, populated default values, no indentation, included null values and object
    /// reference preservation.
    /// </summary>
    [Fact]
    public void SerializerSettings_Default_CarriesDocumentedDefaults_Test()
    {
        // Act
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();

        // Assert: every default value matches the specification.
        Assert.NotNull(formatter.SerializerSettings);
        Assert.Equal(DateFormatHandling.IsoDateFormat, formatter.SerializerSettings.DateFormatHandling);
        Assert.Equal(DefaultValueHandling.Populate, formatter.SerializerSettings.DefaultValueHandling);
        Assert.Equal(Formatting.None, formatter.SerializerSettings.Formatting);
        Assert.Equal(NullValueHandling.Include, formatter.SerializerSettings.NullValueHandling);
        Assert.Equal(PreserveReferencesHandling.Objects, formatter.SerializerSettings.PreserveReferencesHandling);
    }

    /// <summary>
    /// <see cref="NewtonsoftJsonFormatter{T}.CreateDefaultSettings"/> must return a fresh instance on
    /// every call so that mutating one formatter's settings does not affect another.
    /// </summary>
    [Fact]
    public void CreateDefaultSettings_ReturnsFreshInstance_Test()
    {
        // Act
        JsonSerializerSettings first = NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>.CreateDefaultSettings();
        JsonSerializerSettings second = NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>.CreateDefaultSettings();

        // Assert: distinct instances.
        Assert.NotSame(first, second);
    }

    /// <summary>
    /// The serializer settings property must be assignable (round-trips the value).
    /// </summary>
    [Fact]
    public void SerializerSettings_Set_StoresValue_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        JsonSerializerSettings settings = new JsonSerializerSettings { Formatting = Formatting.Indented };

        // Act
        formatter.SerializerSettings = settings;

        // Assert
        Assert.Same(settings, formatter.SerializerSettings);
    }

    /// <summary>
    /// A null data object on write yields a validation error naming "data".
    /// </summary>
    [Fact]
    public async Task WriteAsync_NullData_ReturnsValidationError_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using MemoryStream output = new MemoryStream();

        // Act
        ErrorOr<Success> result = await formatter.WriteAsync(null!, output);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(ErrorType.Validation, result.FirstError.Type);
        Assert.Equal("data", result.FirstError.Description);
    }

    /// <summary>
    /// A null output stream on write yields a validation error naming "outputStream".
    /// </summary>
    [Fact]
    public async Task WriteAsync_NullOutputStream_ReturnsValidationError_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();

        // Act
        ErrorOr<Success> result = await formatter.WriteAsync(new NewtonsoftJsonSampleData(), null!);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(ErrorType.Validation, result.FirstError.Type);
        Assert.Equal("outputStream", result.FirstError.Description);
    }

    /// <summary>
    /// The argument checks come before the cancellation: a null data object with an already cancelled token
    /// still yields the validation error, not an <see cref="OperationCanceledException"/>.
    /// </summary>
    [Fact]
    public async Task WriteAsync_NullDataAndCancelledToken_ReturnsValidationError_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using MemoryStream output = new MemoryStream();

        // Act
        ErrorOr<Success> result = await formatter.WriteAsync(null!, output, new CancellationToken(canceled: true));

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(ErrorType.Validation, result.FirstError.Type);
        Assert.Equal("data", result.FirstError.Description);
    }

    /// <summary>
    /// A null input stream on read yields a validation error naming "inputStream", checked before any work
    /// (since 3.2.0, as <c>SystemJsonFormatter&lt;T&gt;</c> does since Forge.Next.Formatters 3.4.0).
    /// </summary>
    [Fact]
    public async Task ReadAsync_NullInputStream_ReturnsValidationError_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();

        // Act
        ErrorOr<NewtonsoftJsonSampleData?> result = await formatter.ReadAsync((Stream)null!);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(ErrorType.Validation, result.FirstError.Type);
        Assert.Equal("inputStream", result.FirstError.Description);
    }

    /// <summary>
    /// The null check of the input stream comes before the cancellation: a null stream with an already
    /// cancelled token still yields the validation error.
    /// </summary>
    [Fact]
    public async Task ReadAsync_NullInputStreamAndCancelledToken_ReturnsValidationError_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();

        // Act
        ErrorOr<NewtonsoftJsonSampleData?> result = await formatter.ReadAsync((Stream)null!, new CancellationToken(canceled: true));

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(ErrorType.Validation, result.FirstError.Type);
        Assert.Equal("inputStream", result.FirstError.Description);
    }

    /// <summary>
    /// The two-stream read overload is not implemented and must always return a "forbidden" error with
    /// the documented description.
    /// </summary>
    [Fact]
    public async Task ReadAsync_WithOutputStream_ReturnsForbidden_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using MemoryStream input = new MemoryStream();
        using MemoryStream output = new MemoryStream();

        // Act
        ErrorOr<Success> result = await formatter.ReadAsync(input, output);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(ErrorType.Forbidden, result.FirstError.Type);
        Assert.Equal("Method not implemented.", result.FirstError.Description);
    }

    /// <summary>
    /// Full round-trip: an object serialized with <c>WriteAsync</c> must deserialize back into an equal
    /// object with <c>ReadAsync</c>.
    /// </summary>
    [Fact]
    public async Task WriteAsyncThenReadAsync_RoundTripsObject_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        NewtonsoftJsonSampleData original = new NewtonsoftJsonSampleData { Name = "Forge", Value = 99 };
        using MemoryStream buffer = new MemoryStream();

        // Act (write): serialize to JSON.
        ErrorOr<Success> writeResult = await formatter.WriteAsync(original, buffer);
        Assert.False(writeResult.IsError);

        // Act (read): rewind and deserialize.
        buffer.Position = 0;
        ErrorOr<NewtonsoftJsonSampleData?> readResult = await formatter.ReadAsync(buffer);

        // Assert: the deserialized object has the same values.
        Assert.False(readResult.IsError);
        Assert.NotNull(readResult.Value);
        Assert.Equal(original.Name, readResult.Value!.Name);
        Assert.Equal(original.Value, readResult.Value!.Value);
    }

    /// <summary>
    /// With the default settings (<see cref="PreserveReferencesHandling.Objects"/>) a circular object graph is
    /// written without looping and read back as a cycle: the JSON carries a "$ref", and the restored graph points
    /// back to the very same instance.
    /// </summary>
    [Fact]
    public async Task WriteAsyncThenReadAsync_CircularReference_RoundTripsWithDefaultSettings_Test()
    {
        // Arrange: A -> B -> A.
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleNode> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleNode>();
        NewtonsoftJsonSampleNode a = new NewtonsoftJsonSampleNode { Name = "A" };
        NewtonsoftJsonSampleNode b = new NewtonsoftJsonSampleNode { Name = "B" };
        a.Next = b;
        b.Next = a;
        using MemoryStream buffer = new MemoryStream();

        // Act (write)
        ErrorOr<Success> writeResult = await formatter.WriteAsync(a, buffer);
        Assert.False(writeResult.IsError);
        string json = Encoding.UTF8.GetString(buffer.ToArray());

        // Act (read)
        buffer.Position = 0;
        ErrorOr<NewtonsoftJsonSampleNode?> readResult = await formatter.ReadAsync(buffer);

        // Assert: the reference metadata is written, and the cycle is rebuilt.
        Assert.Contains("\"$ref\"", json);
        Assert.False(readResult.IsError);
        NewtonsoftJsonSampleNode restored = readResult.Value!;
        Assert.Equal("A", restored.Name);
        Assert.Equal("B", restored.Next!.Name);
        Assert.Same(restored, restored.Next.Next);
    }

    /// <summary>
    /// The default settings enable <see cref="PreserveReferencesHandling.Objects"/>, so the emitted JSON
    /// must contain the Json.NET reference-tracking metadata property ("$id"). This proves the default
    /// settings are actually applied during serialization.
    /// </summary>
    [Fact]
    public async Task WriteAsync_DefaultSettings_EmitReferenceMetadata_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using MemoryStream buffer = new MemoryStream();

        // Act
        ErrorOr<Success> writeResult = await formatter.WriteAsync(new NewtonsoftJsonSampleData { Name = "x", Value = 1 }, buffer);

        // Assert
        Assert.False(writeResult.IsError);
        string json = Encoding.UTF8.GetString(buffer.ToArray());
        Assert.Contains("\"$id\"", json);
    }

    /// <summary>
    /// The configured <see cref="JsonSerializerSettings"/> must actually be used while serializing. A
    /// custom instance with indented formatting is applied and the emitted JSON is checked for a line
    /// break, which only appears when indentation is enabled.
    /// </summary>
    [Fact]
    public async Task WriteAsync_UsesConfiguredSerializerSettings_Test()
    {
        // Arrange: indented formatting is a clearly observable option.
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>
        {
            SerializerSettings = new JsonSerializerSettings { Formatting = Formatting.Indented }
        };
        using MemoryStream buffer = new MemoryStream();

        // Act
        ErrorOr<Success> writeResult = await formatter.WriteAsync(new NewtonsoftJsonSampleData { Name = "x", Value = 1 }, buffer);

        // Assert: success and the JSON is indented (contains a newline).
        Assert.False(writeResult.IsError);
        string json = Encoding.UTF8.GetString(buffer.ToArray());
        Assert.Contains("\n", json);
    }

    /// <summary>
    /// The JSON is written as UTF-8 without a byte order mark: the first byte is the opening brace, not the
    /// <c>EF BB BF</c> preamble.
    /// </summary>
    [Fact]
    public async Task WriteAsync_WritesUtf8WithoutByteOrderMark_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using MemoryStream buffer = new MemoryStream();

        // Act
        ErrorOr<Success> writeResult = await formatter.WriteAsync(new NewtonsoftJsonSampleData { Name = "árvíztűrő", Value = 1 }, buffer);

        // Assert: no preamble, and the non-ASCII name is UTF-8.
        Assert.False(writeResult.IsError);
        byte[] bytes = buffer.ToArray();
        Assert.Equal((byte)'{', bytes[0]);
        Assert.Contains("árvíztűrő", Encoding.UTF8.GetString(bytes));
    }

    /// <summary>
    /// An input that starts with a UTF-8 byte order mark is read: the <see cref="StreamReader"/> detects and
    /// skips the preamble.
    /// </summary>
    [Fact]
    public async Task ReadAsync_InputWithByteOrderMark_ReadsObject_Test()
    {
        // Arrange: the preamble followed by the JSON.
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        byte[] preamble = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true).GetPreamble();
        byte[] json = Encoding.UTF8.GetBytes("{\"Name\":\"bom\",\"Value\":7}");
        using MemoryStream input = new MemoryStream(preamble.Concat(json).ToArray());

        // Act
        ErrorOr<NewtonsoftJsonSampleData?> result = await formatter.ReadAsync(input);

        // Assert
        Assert.False(result.IsError);
        Assert.Equal("bom", result.Value!.Name);
        Assert.Equal(7, result.Value!.Value);
    }

    /// <summary>
    /// The JSON literal <c>null</c> is a valid document: the read succeeds and its value is <c>null</c>.
    /// </summary>
    [Fact]
    public async Task ReadAsync_JsonNull_ReturnsNullValue_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using MemoryStream input = new MemoryStream(Encoding.UTF8.GetBytes("null"));

        // Act
        ErrorOr<NewtonsoftJsonSampleData?> result = await formatter.ReadAsync(input);

        // Assert
        Assert.False(result.IsError);
        Assert.Null(result.Value);
    }

    /// <summary>
    /// An empty input is not an error for Json.NET: the read succeeds and its value is <c>null</c>.
    /// </summary>
    [Fact]
    public async Task ReadAsync_EmptyStream_ReturnsNullValue_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using MemoryStream input = new MemoryStream();

        // Act
        ErrorOr<NewtonsoftJsonSampleData?> result = await formatter.ReadAsync(input);

        // Assert
        Assert.False(result.IsError);
        Assert.Null(result.Value);
    }

    /// <summary>
    /// The read starts at the stream's current position: bytes before it are not part of the JSON.
    /// </summary>
    [Fact]
    public async Task ReadAsync_ReadsFromCurrentPosition_Test()
    {
        // Arrange: a prefix that is not JSON, then the document; the position is after the prefix.
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        byte[] prefix = Encoding.UTF8.GetBytes("not json");
        byte[] json = Encoding.UTF8.GetBytes("{\"Name\":\"after\",\"Value\":3}");
        using MemoryStream input = new MemoryStream(prefix.Concat(json).ToArray());
        input.Position = prefix.Length;

        // Act
        ErrorOr<NewtonsoftJsonSampleData?> result = await formatter.ReadAsync(input);

        // Assert
        Assert.False(result.IsError);
        Assert.Equal("after", result.Value!.Name);
    }

    /// <summary>
    /// The read leaves the caller's stream open and does not rewind it: it stays readable, at its end.
    /// </summary>
    [Fact]
    public async Task ReadAsync_LeavesStreamOpenAtEnd_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using MemoryStream input = new MemoryStream(Encoding.UTF8.GetBytes("{\"Name\":\"x\",\"Value\":1}"));

        // Act
        ErrorOr<NewtonsoftJsonSampleData?> result = await formatter.ReadAsync(input);

        // Assert: still open (CanRead) and at the end.
        Assert.False(result.IsError);
        Assert.True(input.CanRead);
        Assert.Equal(input.Length, input.Position);
    }

    /// <summary>
    /// The write leaves the caller's stream open and does not rewind it: it stays writable, at the end of the
    /// written JSON.
    /// </summary>
    [Fact]
    public async Task WriteAsync_LeavesStreamOpenAtEnd_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using MemoryStream output = new MemoryStream();

        // Act
        ErrorOr<Success> result = await formatter.WriteAsync(new NewtonsoftJsonSampleData { Name = "x", Value = 1 }, output);

        // Assert: still open (CanWrite), something written, and the position is at its end.
        Assert.False(result.IsError);
        Assert.True(output.CanWrite);
        Assert.True(output.Length > 0);
        Assert.Equal(output.Length, output.Position);
    }

    /// <summary>
    /// Feeding non-JSON content to <c>ReadAsync</c> causes the deserializer to throw; the <c>ProtectAsync</c>
    /// wrapper converts that into an <c>Unexpected</c> error in Forge.Next.Shared's shape: the code
    /// <c>General.Unexpected</c> and the metadata <c>type</c>, <c>message</c> and <c>stackTrace</c>.
    /// </summary>
    [Fact]
    public async Task ReadAsync_InvalidJson_ReturnsUnexpectedError_Test()
    {
        // Arrange: bytes that are not valid JSON.
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using MemoryStream input = new MemoryStream(Encoding.UTF8.GetBytes("this is not json"));

        // Act
        ErrorOr<NewtonsoftJsonSampleData?> result = await formatter.ReadAsync(input);

        // Assert: one Unexpected error per exception in the chain; the first is Json.NET's reader exception.
        Assert.True(result.IsError);
        Error error = result.FirstError;
        Assert.Equal(ErrorType.Unexpected, error.Type);
        Assert.Equal("General.Unexpected", error.Code);
        Assert.NotNull(error.Metadata);
        Assert.StartsWith(typeof(JsonReaderException).FullName!, (string)error.Metadata!["type"]);
        Assert.True(error.Metadata.ContainsKey("message"));
        Assert.True(error.Metadata.ContainsKey("stackTrace"));
    }

    /// <summary>
    /// A token cancelled before the call makes the read throw <see cref="OperationCanceledException"/> (since
    /// 3.2.0; before, an <c>Unexpected</c> error), without reading: the stream stays at its start. On <c>net48</c>
    /// this runs the branch whose read does not take the token, so only the check before it observes the token.
    /// </summary>
    [Fact]
    public async Task ReadAsync_CancelledToken_ThrowsOperationCanceledException_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using MemoryStream input = new MemoryStream(Encoding.UTF8.GetBytes("{\"Name\":\"x\",\"Value\":1}"));
        using CancellationTokenSource cts = new CancellationTokenSource();
        cts.Cancel();

        // Act + Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => formatter.ReadAsync(input, cts.Token));
        Assert.Equal(0, input.Position);
    }

    /// <summary>
    /// A token cancelled before the call makes the write throw <see cref="OperationCanceledException"/> (since
    /// 3.2.0; before, an <c>Unexpected</c> error), and nothing is written.
    /// </summary>
    [Fact]
    public async Task WriteAsync_CancelledToken_ThrowsOperationCanceledException_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using MemoryStream output = new MemoryStream();
        using CancellationTokenSource cts = new CancellationTokenSource();
        cts.Cancel();

        // Act + Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => formatter.WriteAsync(new NewtonsoftJsonSampleData { Name = "x", Value = 1 }, output, cts.Token));
        Assert.Equal(0, output.Length);
    }

    /// <summary>
    /// Only the caller's own cancellation is thrown: an <see cref="OperationCanceledException"/> that the stream
    /// throws by itself, while the caller's token is not cancelled (an inner timeout, for example), comes back as
    /// an <c>Unexpected</c> error.
    /// </summary>
    [Fact]
    public async Task ReadAsync_InnerCancellation_ReturnsUnexpectedError_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using InnerCancellationStream input = new InnerCancellationStream();

        // Act
        ErrorOr<NewtonsoftJsonSampleData?> result = await formatter.ReadAsync(input, CancellationToken.None);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(ErrorType.Unexpected, result.FirstError.Type);
    }
}
