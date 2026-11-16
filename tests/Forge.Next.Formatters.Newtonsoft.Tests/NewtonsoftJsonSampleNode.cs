namespace Forge.Next.Formatters.Newtonsoft.Tests;

/// <summary>
/// A node of a linked object graph, used to build circular references: with the default
/// <c>PreserveReferencesHandling.Objects</c> the formatter must write and read back a cycle.
/// </summary>
public class NewtonsoftJsonSampleNode
{
    /// <summary>The name of the node, to tell the nodes apart after a round trip.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The next node; pointing back to an earlier node makes a cycle.</summary>
    public NewtonsoftJsonSampleNode? Next { get; set; }
}
