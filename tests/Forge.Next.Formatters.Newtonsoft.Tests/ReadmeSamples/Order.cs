namespace Forge.Next.Formatters.Newtonsoft.Tests.ReadmeSamples;

/// <summary>
/// The order of the README's "Use a custom JsonConverter" recipe. The README does not declare it; this is the
/// smallest type its sample needs.
/// </summary>
public class Order
{
    /// <summary>The status that the recipe writes as a string.</summary>
    public OrderStatus Status { get; set; }
}
