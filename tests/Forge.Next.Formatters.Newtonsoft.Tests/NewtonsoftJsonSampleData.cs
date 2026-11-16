namespace Forge.Next.Formatters.Newtonsoft.Tests;

/// <summary>
/// A simple, JSON-serializable data-transfer object used by the formatter tests.
/// Newtonsoft.Json works with public types that expose public read/write properties.
/// </summary>
public class NewtonsoftJsonSampleData
{
    /// <summary>A sample string property.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>A sample integer property.</summary>
    public int Value { get; set; }
}
