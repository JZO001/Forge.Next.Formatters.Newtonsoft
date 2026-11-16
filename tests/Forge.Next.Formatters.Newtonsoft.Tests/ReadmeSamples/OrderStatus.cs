namespace Forge.Next.Formatters.Newtonsoft.Tests.ReadmeSamples;

/// <summary>
/// The status of an <see cref="Order"/>. The README does not declare it; its sample says that without the converter
/// <see cref="Shipped"/> is written as 2, so that is its value here.
/// </summary>
public enum OrderStatus
{
    /// <summary>Not processed yet.</summary>
    Pending = 0,

    /// <summary>Being processed.</summary>
    Processing = 1,

    /// <summary>Sent to the customer.</summary>
    Shipped = 2
}
