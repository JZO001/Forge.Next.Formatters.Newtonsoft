using ErrorOr;

namespace Forge.Next.Formatters.Newtonsoft.Tests.ReadmeSamples;

// The README's "Dependency injection" sample of an injected formatter, word for word (see ReadmeSamplesTests).

/// <summary>The README's example of a service that gets the formatter from the container.</summary>
public sealed class DocumentStore
{
    private readonly INewtonsoftJsonFormatter<Document> _json;

    // The formatter is injected by the container.
    public DocumentStore(INewtonsoftJsonFormatter<Document> json) => _json = json;

    public async Task<byte[]> SerializeAsync(Document doc, CancellationToken ct)
    {
        using MemoryStream buffer = new MemoryStream();
        ErrorOr<Success> result = await _json.WriteAsync(doc, buffer, ct);
        if (result.IsError)
            throw new InvalidOperationException(result.FirstError.Description);

        return buffer.ToArray();
    }
}
