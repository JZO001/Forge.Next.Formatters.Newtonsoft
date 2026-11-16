namespace Forge.Next.Formatters.Newtonsoft.Tests.ReadmeSamples;

// The README's "Node" sample ("Round-trip circular object references"), word for word (see ReadmeSamplesTests).

/// <summary>A linked node of the README's circular-reference recipe.</summary>
public class Node
{
    public string Name { get; set; } = string.Empty;
    public Node? Next { get; set; }
}
