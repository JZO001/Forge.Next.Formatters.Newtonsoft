using ErrorOr;
using global::Newtonsoft.Json;

namespace Forge.Next.Formatters.Newtonsoft.Tests.ReadmeSamples;

// The README's "Example — depend on the interface" sample, word for word (see ReadmeSamplesTests).

/// <summary>The README's example of a class that depends on <see cref="INewtonsoftJsonFormatter{T}"/>.</summary>
public sealed class ProfileSerializer
{
    private readonly INewtonsoftJsonFormatter<Person> _formatter;

    // Injected by the DI container (see "Dependency injection").
    public ProfileSerializer(INewtonsoftJsonFormatter<Person> formatter)
    {
        _formatter = formatter;

        // The settings are configurable through the interface:
        _formatter.SerializerSettings.Formatting = Formatting.Indented;
    }

    public async Task<byte[]> SaveAsync(Person person, CancellationToken ct)
    {
        using MemoryStream buffer = new MemoryStream();
        ErrorOr<Success> result = await _formatter.WriteAsync(person, buffer, ct);
        if (result.IsError)
            throw new InvalidOperationException(result.FirstError.Description);

        return buffer.ToArray();
    }
}
