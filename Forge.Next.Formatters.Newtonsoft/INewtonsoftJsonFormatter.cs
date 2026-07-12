using global::Newtonsoft.Json;

namespace Forge.Next.Formatters.Newtonsoft;

/// <summary>
/// Interface for INewtonsoftJsonFormatter
/// </summary>
/// <typeparam name="T">The type of object to be serialized and deserialized.</typeparam>
public interface INewtonsoftJsonFormatter<T> : IDataFormatter<T>
{

    /// <summary>
    /// Gets or sets the serializer settings for the formatter.
    /// </summary>
    JsonSerializerSettings SerializerSettings { get; set; }

}
