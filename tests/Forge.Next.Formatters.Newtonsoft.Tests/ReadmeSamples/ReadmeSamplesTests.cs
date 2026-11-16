using ErrorOr;
using global::Newtonsoft.Json;
using global::Newtonsoft.Json.Converters;
using global::Newtonsoft.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using System.Text;
using System.Text.RegularExpressions;
using Xunit;

namespace Forge.Next.Formatters.Newtonsoft.Tests.ReadmeSamples;

/// <summary>
/// Compiles and runs the C# samples of the repository's <c>README.md</c>, so that a rename in Forge.Next.Formatters or in
/// this package breaks the build here instead of a reader's code. Every sample stands between a "README sample" begin
/// and end comment, word for word as in the README; the README's types are in the other files of this folder.
/// <see cref="Readme_EveryCompiledBlock_AppearsWordForWord_Test"/> checks that the two stay the same: change a sample in
/// both places. What a sample takes as given (a <c>formatter</c>, a <c>person</c>) is set up before it; what it promises
/// in its comments is asserted after it.
/// </summary>
public class ReadmeSamplesTests
{
    /// <summary>A using directive, which the README's blocks have at the top and the test files at theirs.</summary>
    private static readonly Regex UsingDirective = new Regex(@"^using\s+(static\s+)?[\w.]+\s*;(\s*//.*)?$");

    /// <summary>
    /// Every <c>csharp</c> block of the README that is not marked "not compiled" appears in this folder's sources, line
    /// by line, with the same text: only the indentation and the using directives may differ.
    /// </summary>
    [Fact]
    public void Readme_EveryCompiledBlock_AppearsWordForWord_Test()
    {
        // Arrange: the README and the sources of this folder, found from the test's output folder upwards.
        DirectoryInfo root = FindRepositoryRoot();
        string[] readme = File.ReadAllLines(Path.Combine(root.FullName, "README.md"));
        string samplesFolder = Path.Combine(root.FullName, "tests", "Forge.Next.Formatters.Newtonsoft.Tests", "ReadmeSamples");
        string sources = Normalize(Directory.GetFiles(samplesFolder, "*.cs").SelectMany(File.ReadAllLines));

        // Act: collect the blocks whose text is not found.
        List<string> blocks = ReadCompiledBlocks(readme);
        List<string> missing = blocks.Select(Normalize).Where(block => block.Length > 0 && !sources.Contains(block)).ToList();

        // Assert: there are samples, and each of them is in the sources.
        Assert.True(blocks.Count >= 15, $"Only {blocks.Count} compiled csharp blocks found in the README.");
        Assert.True(missing.Count == 0, "README samples not found word for word in ReadmeSamples:\n\n" + string.Join("\n\n", missing));
    }

    /// <summary>"Working with ErrorOr&lt;T&gt; results": the functional match reports the person read.</summary>
    [Fact]
    public async Task WorkingWithErrorOrResults_Sample_MatchesTheValue_Test()
    {
        // Arrange: what the sample takes as given.
        NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>();
        using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes("{\"Name\":\"Ada\",\"Age\":36}"));

        // Act: README sample begins.
        ErrorOr<Person?> result = await formatter.ReadAsync(stream);

        // 1) Imperative check
        if (result.IsError)
        {
            Error error = result.FirstError;
            Console.WriteLine($"Failed: {error.Type} - {error.Description}");
        }
        else
        {
            Person? value = result.Value;
            // use value...
        }

        // 2) Functional Match (from the ErrorOr package)
        string message = result.Match(
            value => $"Got {value?.Name}",
            errors => $"Failed: {errors[0].Description}");
        // README sample ends.

        // Assert
        Assert.Equal("Got Ada", message);
    }

    /// <summary>"The default JsonSerializerSettings": the listing of the defaults compiles.</summary>
    [Fact]
    public void DefaultJsonSerializerSettings_Sample_Compiles_Test()
    {
        // Act: README sample begins.
        new JsonSerializerSettings
        {
            DateFormatHandling         = DateFormatHandling.IsoDateFormat,
            DefaultValueHandling       = DefaultValueHandling.Populate,
            Formatting                 = Formatting.None,
            NullValueHandling          = NullValueHandling.Include,
            PreserveReferencesHandling = PreserveReferencesHandling.Objects
        };
        // README sample ends.

        // Assert: nothing to run; the values themselves are checked by
        // NewtonsoftJsonFormatterTests.SerializerSettings_Default_CarriesDocumentedDefaults_Test.
    }

    /// <summary>"PreserveReferencesHandling and the $id metadata": with the feature off, no "$id" is written.</summary>
    [Fact]
    public async Task PreserveReferencesHandlingOff_Sample_WritesNoMetadata_Test()
    {
        // Act: README sample begins.
        NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>
        {
            SerializerSettings = new JsonSerializerSettings
            {
                PreserveReferencesHandling = PreserveReferencesHandling.None
            }
        };
        // README sample ends.

        // Assert
        using MemoryStream buffer = new MemoryStream();
        await formatter.WriteAsync(new Person { Name = "Ada", Age = 36 }, buffer);
        Assert.DoesNotContain("$id", Encoding.UTF8.GetString(buffer.ToArray()));
    }

    /// <summary>"A note about streams and Position": after the rewind the same person is read back.</summary>
    [Fact]
    public async Task StreamsAndPosition_Sample_ReadsBackAfterRewind_Test()
    {
        // Arrange: what the sample takes as given.
        NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>();
        Person person = new Person { Name = "Ada", Age = 36 };

        // Act: README sample begins.
        using MemoryStream buffer = new MemoryStream();
        await formatter.WriteAsync(person, buffer);

        buffer.Position = 0;                     // <-- rewind before reading
        ErrorOr<Person?> read = await formatter.ReadAsync(buffer);
        // README sample ends.

        // Assert
        Assert.False(read.IsError);
        Assert.Equal("Ada", read.Value!.Name);
    }

    /// <summary>"Example — depend on the interface": <see cref="ProfileSerializer"/> saves indented JSON.</summary>
    [Fact]
    public async Task ProfileSerializer_Sample_SavesIndentedJson_Test()
    {
        // Arrange
        ProfileSerializer serializer = new ProfileSerializer(new NewtonsoftJsonFormatter<Person>());

        // Act
        byte[] bytes = await serializer.SaveAsync(new Person { Name = "Ada", Age = 36 }, CancellationToken.None);

        // Assert: the settings changed through the interface are used.
        string json = Encoding.UTF8.GetString(bytes);
        Assert.Contains("\"Ada\"", json);
        Assert.Contains("\n", json);
    }

    /// <summary>"SerializerSettings": the defaults are read, then replaced.</summary>
    [Fact]
    public void SerializerSettings_Sample_InspectsAndReplaces_Test()
    {
        // Act: README sample begins.
        NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>();

        // Inspect the defaults...
        Formatting f = formatter.SerializerSettings.Formatting; // Formatting.None

        // ...or replace them wholesale.
        formatter.SerializerSettings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Ignore
        };
        // README sample ends.

        // Assert
        Assert.Equal(Formatting.None, f);
        Assert.Equal(Formatting.Indented, formatter.SerializerSettings.Formatting);
    }

    /// <summary>"CreateDefaultSettings()": the defaults with one property changed.</summary>
    [Fact]
    public void CreateDefaultSettings_Sample_KeepsTheOtherDefaults_Test()
    {
        // Act: README sample begins.
        JsonSerializerSettings settings = NewtonsoftJsonFormatter<Person>.CreateDefaultSettings();
        settings.Formatting = Formatting.Indented; // keep the other defaults, change only formatting

        NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person> { SerializerSettings = settings };
        // README sample ends.

        // Assert
        Assert.Equal(Formatting.Indented, formatter.SerializerSettings.Formatting);
        Assert.Equal(PreserveReferencesHandling.Objects, formatter.SerializerSettings.PreserveReferencesHandling);
    }

    /// <summary>"WriteAsync / ReadAsync — full round-trip": the person comes back.</summary>
    [Fact]
    public async Task FullRoundTrip_Sample_RestoresThePerson_Test()
    {
        // Act: README sample begins.
        NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>();
        Person person = new Person { Name = "Ada", Age = 36 };

        // Serialize to JSON
        using MemoryStream json = new MemoryStream();
        ErrorOr<Success> write = await formatter.WriteAsync(person, json);
        if (write.IsError) throw new InvalidOperationException(write.FirstError.Description);

        // Deserialize (rewind first!)
        json.Position = 0;
        ErrorOr<Person?> read = await formatter.ReadAsync(json);
        Person restored = read.Value!;   // Name = "Ada", Age = 36
        // README sample ends.

        // Assert
        Assert.Equal("Ada", restored.Name);
        Assert.Equal(36, restored.Age);
    }

    /// <summary>"ReadAsync(inputStream, outputStream) — not implemented": the Forbidden error.</summary>
    [Fact]
    public async Task TwoStreamReadAsync_Sample_ReturnsForbidden_Test()
    {
        // Arrange: what the sample takes as given.
        NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>();

        // Act: README sample begins.
        ErrorOr<Success> forbidden = await formatter.ReadAsync(new MemoryStream(), new MemoryStream());
        // forbidden.IsError == true
        // forbidden.FirstError.Type == ErrorType.Forbidden
        // forbidden.FirstError.Description == "Method not implemented."
        // README sample ends.

        // Assert
        Assert.True(forbidden.IsError);
        Assert.Equal(ErrorType.Forbidden, forbidden.FirstError.Type);
        Assert.Equal("Method not implemented.", forbidden.FirstError.Description);
    }

    /// <summary>"WriteAsync / ReadAsync — validation of null arguments": the three Validation errors.</summary>
    [Fact]
    public async Task NullArguments_Sample_ReturnValidationErrors_Test()
    {
        // Arrange: what the sample takes as given.
        NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>();

        // Act: README sample begins.
        // null data -> Validation error, Description = "data"
        ErrorOr<Success> nullData = await formatter.WriteAsync(null!, new MemoryStream());
        // nullData.FirstError.Type == ErrorType.Validation, Description == "data"

        // null output stream -> Validation error, Description = "outputStream"
        ErrorOr<Success> nullOut = await formatter.WriteAsync(new Person(), null!);
        // nullOut.FirstError.Type == ErrorType.Validation, Description == "outputStream"

        // null input stream -> Validation error, Description = "inputStream" (since 3.2.0)
        ErrorOr<Person?> nullIn = await formatter.ReadAsync(null!);
        // nullIn.FirstError.Type == ErrorType.Validation, Description == "inputStream"
        // README sample ends.

        // Assert
        Assert.Equal(ErrorType.Validation, nullData.FirstError.Type);
        Assert.Equal("data", nullData.FirstError.Description);
        Assert.Equal(ErrorType.Validation, nullOut.FirstError.Type);
        Assert.Equal("outputStream", nullOut.FirstError.Description);
        Assert.Equal(ErrorType.Validation, nullIn.FirstError.Type);
        Assert.Equal("inputStream", nullIn.FirstError.Description);
    }

    /// <summary>"ServiceCollectionExtensions": the container resolves the formatter.</summary>
    [Fact]
    public void ServiceCollectionExtensions_Sample_ResolvesTheFormatter_Test()
    {
        // Act: README sample begins.
        ServiceCollection services = new ServiceCollection();
        services.AddForgeNewtonsoftJsonFormatterAsScoped(); // or AddForgeNewtonsoftJsonFormatterAsSingleton()

        using ServiceProvider provider = services.BuildServiceProvider();
        using IServiceScope scope = provider.CreateScope();

        INewtonsoftJsonFormatter<Person> json = scope.ServiceProvider.GetRequiredService<INewtonsoftJsonFormatter<Person>>();
        // json is a NewtonsoftJsonFormatter<Person>
        // README sample ends.

        // Assert
        Assert.IsType<NewtonsoftJsonFormatter<Person>>(json);
    }

    /// <summary>"Dependency injection": <see cref="DocumentStore"/> serializes a document.</summary>
    [Fact]
    public async Task DocumentStore_Sample_SerializesTheDocument_Test()
    {
        // Arrange
        DocumentStore store = new DocumentStore(new NewtonsoftJsonFormatter<Document>());

        // Act
        byte[] bytes = await store.SerializeAsync(new Document { Title = "Report" }, CancellationToken.None);

        // Assert
        Assert.Contains("\"Report\"", Encoding.UTF8.GetString(bytes));
    }

    /// <summary>"Customize the serializer settings": indented, camel-cased JSON.</summary>
    [Fact]
    public async Task CustomizeTheSerializerSettings_Sample_WritesIndentedCamelCase_Test()
    {
        // Act: README sample begins.
        NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>
        {
            SerializerSettings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                NullValueHandling = NullValueHandling.Ignore,
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            }
        };

        using MemoryStream buffer = new MemoryStream();
        await formatter.WriteAsync(new Person { Name = "Ada", Age = 36 }, buffer);
        // JSON is indented and uses camelCased property names ("name", "age").
        // README sample ends.

        // Assert
        string json = Encoding.UTF8.GetString(buffer.ToArray());
        Assert.Contains("\"name\"", json);
        Assert.Contains("\"age\"", json);
        Assert.Contains("\n", json);
    }

    /// <summary>"Round-trip circular object references": the cycle is rebuilt.</summary>
    [Fact]
    public async Task CircularObjectReferences_Sample_RebuildsTheCycle_Test()
    {
        // Act: README sample begins.
        Node a = new Node { Name = "A" };
        Node b = new Node { Name = "B" };
        a.Next = b;
        b.Next = a;                      // circular reference

        NewtonsoftJsonFormatter<Node> formatter = new NewtonsoftJsonFormatter<Node>(); // defaults preserve references

        using MemoryStream buffer = new MemoryStream();
        await formatter.WriteAsync(a, buffer);               // does not loop forever

        buffer.Position = 0;
        ErrorOr<Node?> read = await formatter.ReadAsync(buffer);
        Node restored = read.Value!;
        // restored.Next!.Next is the same instance as restored (cycle rebuilt via $ref)
        // README sample ends.

        // Assert
        Assert.Same(restored, restored.Next!.Next);
    }

    /// <summary>"Use a custom JsonConverter": the enum is written as a string.</summary>
    [Fact]
    public async Task CustomJsonConverter_Sample_WritesTheEnumAsString_Test()
    {
        // Act: README sample begins.
        NewtonsoftJsonFormatter<Order> formatter = new NewtonsoftJsonFormatter<Order>();

        // Serialize enums as strings, for example.
        formatter.SerializerSettings.Converters.Add(new StringEnumConverter());

        using MemoryStream buffer = new MemoryStream();
        await formatter.WriteAsync(new Order { Status = OrderStatus.Shipped }, buffer);
        // "Status":"Shipped" instead of "Status":2
        // README sample ends.

        // Assert
        Assert.Contains("\"Status\":\"Shipped\"", Encoding.UTF8.GetString(buffer.ToArray()));
    }

    /// <summary>"Compress JSON with GZip": GZip on the stream, and the person back.</summary>
    [Fact]
    public async Task CompressJsonWithGZip_Sample_RoundTripsCompressed_Test()
    {
        // Act: README sample begins.
        NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>();
        Person person = new Person { Name = "Ada", Age = 36 };

        // Serialize to JSON AND GZip-compress into a stream.
        using MemoryStream buffer = new MemoryStream();
        await formatter.WriteAsync(person, buffer, compress: true);    // extension method from the base package

        // Read back: GZip-decompress AND deserialize.
        buffer.Position = 0;
        ErrorOr<Person?> read = await formatter.ReadAsync(buffer, decompress: true);
        Person restored = read.Value!;
        // README sample ends.

        // Assert: the stream holds GZip data (1F 8B), and the person comes back.
        byte[] bytes = buffer.ToArray();
        Assert.Equal(0x1F, bytes[0]);
        Assert.Equal(0x8B, bytes[1]);
        Assert.Equal("Ada", restored.Name);
    }

    /// <summary>"Persist an object to a compressed file": the file is written and read back.</summary>
    [Fact]
    public async Task PersistToACompressedFile_Sample_RoundTripsThroughTheFile_Test()
    {
        // The sample's relative path is under the test's working folder; it is removed afterwards.
        try
        {
            // Act: README sample begins.
            NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>();
            FileInfo file = new FileInfo("people/ada.json.gz");
            file.Directory!.Create();

            Person person = new Person { Name = "Ada", Age = 36 };

            // Serialize to JSON, GZip-compress, and write to the file in one call.
            ErrorOr<Success> saved = await formatter.WriteAsync(person, file);   // compress: true (default)

            // Load: decompress and deserialize in one call.
            ErrorOr<Person?> loaded = await formatter.ReadAsync(file);           // decompress: true (default)
            Person restored = loaded.Value!;
            // README sample ends.

            // Assert
            Assert.False(saved.IsError);
            Assert.Equal("Ada", restored.Name);
            Assert.Equal(36, restored.Age);
        }
        finally
        {
            // Cleanup
            DirectoryInfo people = new DirectoryInfo("people");
            if (people.Exists) people.Delete(recursive: true);
        }
    }

    /// <summary>"Error handling reference": the errors as the comments describe them.</summary>
    [Fact]
    public async Task ErrorHandlingReference_Sample_ReturnsTheDescribedErrors_Test()
    {
        // Act: README sample begins.
        NewtonsoftJsonFormatter<Person> formatter = new NewtonsoftJsonFormatter<Person>();

        // null data -> Validation error, Description = parameter name
        ErrorOr<Success> nullData = await formatter.WriteAsync(null!, new MemoryStream());
        // nullData.IsError == true
        // nullData.FirstError.Type == ErrorType.Validation
        // nullData.FirstError.Description == "data"

        // Unimplemented stream-to-stream read -> Forbidden
        ErrorOr<Success> forbidden = await formatter.ReadAsync(new MemoryStream(), new MemoryStream());
        // forbidden.FirstError.Type == ErrorType.Forbidden
        // forbidden.FirstError.Description == "Method not implemented."

        // Malformed JSON -> Unexpected error (not an exception)
        using MemoryStream garbage = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("this is not json"));
        ErrorOr<Person?> corrupt = await formatter.ReadAsync(garbage);
        // corrupt.IsError == true
        // corrupt.FirstError.Type == ErrorType.Unexpected
        // corrupt.FirstError.Metadata!["type"] names the exception (Newtonsoft.Json.JsonReaderException, …)

        // Your own cancellation -> OperationCanceledException (not an error)
        using CancellationTokenSource cts = new CancellationTokenSource();
        cts.Cancel();
        try
        {
            await formatter.ReadAsync(new MemoryStream(), cts.Token);
        }
        catch (OperationCanceledException)
        {
            // the read was cancelled by the caller
        }
        // README sample ends.

        // Assert
        Assert.Equal("data", nullData.FirstError.Description);
        Assert.Equal(ErrorType.Forbidden, forbidden.FirstError.Type);
        Assert.Equal(ErrorType.Unexpected, corrupt.FirstError.Type);
        Assert.StartsWith(typeof(JsonReaderException).FullName!, (string)corrupt.FirstError.Metadata!["type"]);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => formatter.ReadAsync(new MemoryStream(), cts.Token));
    }

    /// <summary>
    /// Finds the repository root: the first folder above the test's output folder that holds the solution file.
    /// </summary>
    /// <returns>The repository root.</returns>
    private static DirectoryInfo FindRepositoryRoot()
    {
        DirectoryInfo? folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "Forge.Next.Formatters.Newtonsoft.slnx")))
        {
            folder = folder.Parent;
        }

        Assert.True(folder is not null, $"No Forge.Next.Formatters.Newtonsoft.slnx above {AppContext.BaseDirectory}.");
        return folder!;
    }

    /// <summary>
    /// Reads the README's <c>csharp</c> blocks, except those whose preceding non-empty line is a
    /// <c>&lt;!-- not compiled</c> comment.
    /// </summary>
    /// <param name="readme">The lines of the README.</param>
    /// <returns>The text of each block, its lines joined with new lines.</returns>
    private static List<string> ReadCompiledBlocks(string[] readme)
    {
        List<string> blocks = new List<string>();
        for (int i = 0; i < readme.Length; i++)
        {
            if (readme[i].Trim() != "```csharp") continue;

            // The marker, if any, is the nearest non-empty line above the fence.
            int previous = i - 1;
            while (previous >= 0 && readme[previous].Trim().Length == 0) previous--;
            bool compiled = previous < 0 || !readme[previous].TrimStart().StartsWith("<!-- not compiled", StringComparison.Ordinal);

            // The block runs to the closing fence.
            int end = i + 1;
            while (end < readme.Length && readme[end].Trim() != "```") end++;

            if (compiled) blocks.Add(string.Join("\n", readme.Skip(i + 1).Take(end - i - 1)));
            i = end;
        }

        return blocks;
    }

    /// <summary>
    /// Normalizes code for the comparison: each line trimmed, the empty lines and the using directives left out, and
    /// the result wrapped in new lines, so that a block matches whole lines only.
    /// </summary>
    /// <param name="code">The code, as one text.</param>
    /// <returns>The normalized code, or an empty string when nothing is left.</returns>
    private static string Normalize(string code)
    {
        return Normalize(code.Split('\n'));
    }

    /// <summary>
    /// Normalizes code for the comparison: each line trimmed, the empty lines and the using directives left out, and
    /// the result wrapped in new lines, so that a block matches whole lines only.
    /// </summary>
    /// <param name="lines">The lines of the code.</param>
    /// <returns>The normalized code, or an empty string when nothing is left.</returns>
    private static string Normalize(IEnumerable<string> lines)
    {
        List<string> kept = lines
            .Select(line => line.Trim())
            .Where(line => line.Length > 0 && !UsingDirective.IsMatch(line))
            .ToList();

        return kept.Count == 0 ? string.Empty : "\n" + string.Join("\n", kept) + "\n";
    }
}
