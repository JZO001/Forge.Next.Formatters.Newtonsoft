using ErrorOr;
using global::Newtonsoft.Json;
using System.Text;
using Xunit;

namespace Forge.Next.Formatters.Newtonsoft.Tests;

/// <summary>
/// A simple, JSON-serializable data-transfer object used by <see cref="NewtonsoftJsonFormatterTests"/>.
/// Newtonsoft.Json works with public types that expose public read/write properties.
/// </summary>
public class NewtonsoftJsonSampleData
{
    /// <summary>A sample string property.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>A sample integer property.</summary>
    public int Value { get; set; }
}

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
    /// The single-stream read overload does not guard its input explicitly; a null stream makes the
    /// underlying <see cref="System.IO.StreamReader"/> throw, which the <c>ProtectAsync</c> wrapper
    /// converts into an errored result. We therefore only assert that the operation reports an error.
    /// </summary>
    [Fact]
    public async Task ReadAsync_NullInputStream_ReturnsError_Test()
    {
        // Arrange
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();

        // Act
        ErrorOr<NewtonsoftJsonSampleData?> result = await formatter.ReadAsync((Stream)null!);

        // Assert
        Assert.True(result.IsError);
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
    /// Feeding non-JSON content to <c>ReadAsync</c> causes the deserializer to throw; the
    /// <c>ProtectAsync</c> wrapper must convert that into an error result.
    /// </summary>
    [Fact]
    public async Task ReadAsync_InvalidJson_ReturnsError_Test()
    {
        // Arrange: bytes that are not valid JSON.
        NewtonsoftJsonFormatter<NewtonsoftJsonSampleData> formatter = new NewtonsoftJsonFormatter<NewtonsoftJsonSampleData>();
        using MemoryStream input = new MemoryStream(Encoding.UTF8.GetBytes("this is not json"));

        // Act
        ErrorOr<NewtonsoftJsonSampleData?> result = await formatter.ReadAsync(input);

        // Assert
        Assert.True(result.IsError);
    }
}
