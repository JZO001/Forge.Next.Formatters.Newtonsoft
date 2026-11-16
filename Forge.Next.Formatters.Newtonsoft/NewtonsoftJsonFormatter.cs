using ErrorOr;
using Forge.Next.Shared;
using global::Newtonsoft.Json;
using System.Text;

namespace Forge.Next.Formatters.Newtonsoft;

/// <summary>
/// Implementation of INewtonsoftJsonFormatter, serializing objects to JSON and back using
/// Newtonsoft.Json (Json.NET). Newtonsoft.Json has no native asynchronous (de)serialization, so the
/// serialization work itself is synchronous while stream I/O is performed asynchronously.
/// </summary>
/// <typeparam name="T">The type of object to be serialized and deserialized.</typeparam>
public class NewtonsoftJsonFormatter<T> : INewtonsoftJsonFormatter<T>
{

    /// <summary>
    /// Gets or sets the serializer settings for the formatter. Defaults to the settings produced by
    /// <see cref="CreateDefaultSettings"/> (ISO dates, populated default values, no indentation,
    /// included null values and object reference preservation).
    /// </summary>
    public JsonSerializerSettings SerializerSettings { get; set; } = CreateDefaultSettings();

    /// <summary>
    /// Creates a new <see cref="JsonSerializerSettings"/> instance carrying the formatter's default
    /// configuration. A fresh instance is returned on every call so that callers may safely mutate it
    /// without affecting other formatter instances.
    /// </summary>
    /// <returns>A new, mutable <see cref="JsonSerializerSettings"/> instance with the default configuration.</returns>
    public static JsonSerializerSettings CreateDefaultSettings()
    {
        return new JsonSerializerSettings()
        {
            DateFormatHandling = DateFormatHandling.IsoDateFormat,
            DefaultValueHandling = DefaultValueHandling.Populate,
            Formatting = Formatting.None,
            NullValueHandling = NullValueHandling.Include,
            PreserveReferencesHandling = PreserveReferencesHandling.Objects
        };
    }

    /// <summary>
    /// Reads and deserializes an object of type T from the provided input stream asynchronously.
    /// </summary>
    /// <param name="inputStream">The input stream containing the JSON data.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous read operation. The task result contains the deserialized object of type T, or a <c>Validation</c> error with the description <c>inputStream</c> when <paramref name="inputStream"/> is <c>null</c> (since 3.2.0; before, an <c>Unexpected</c> error).</returns>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> requested cancellation (since 3.2.0 thrown, not returned as an error).</exception>
    public Task<ErrorOr<T?>> ReadAsync(Stream inputStream, CancellationToken cancellationToken = default)
    {
        if (inputStream is null) return Task.FromResult((ErrorOr<T?>)Error.Validation(description: nameof(inputStream)));

        return this.ProtectAsync<NewtonsoftJsonFormatter<T>, T?>(async (_, _) =>
        {
            // Checked before the read on every target; on net48 the read itself does not take the token.
            cancellationToken.ThrowIfCancellationRequested();

            using StreamReader reader = new StreamReader(inputStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: Consts.DefaultBufferSize, leaveOpen: true);

#if NET7_0_OR_GREATER
            string json = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
#else
            string json = await reader.ReadToEndAsync().ConfigureAwait(false);
#endif

            return JsonConvert.DeserializeObject<T>(json, SerializerSettings);
        }, rethrowCancellation: true, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Reads and deserializes an object of type T from the provided input stream and writes it to the specified output stream asynchronously. This method is not implemented and will return a forbidden error.
    /// </summary>
    /// <param name="inputStream">The input stream containing the JSON data.</param>
    /// <param name="outputStream">The output stream where the JSON data should be written.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous read and write operation. The task result contains a Success or an Error.</returns>
    public Task<ErrorOr<Success>> ReadAsync(Stream inputStream, Stream outputStream, CancellationToken cancellationToken = default)
    {
        return Task.FromResult((ErrorOr<Success>)Error.Forbidden(description: "Method not implemented."));
    }

    /// <summary>
    /// Serializes an object of type T and writes it to the provided output stream asynchronously.
    /// </summary>
    /// <param name="data">The object of type T to be serialized.</param>
    /// <param name="outputStream">The output stream where the JSON data should be written.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous write operation. The task result contains a Success, a <c>Validation</c> error with the description <c>data</c> or <c>outputStream</c> when that argument is <c>null</c>, or an Error.</returns>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> requested cancellation (since 3.2.0 thrown, not returned as an error).</exception>
    public Task<ErrorOr<Success>> WriteAsync(T data, Stream outputStream, CancellationToken cancellationToken = default)
    {
        if (data is null) return Task.FromResult((ErrorOr<Success>)Error.Validation(description: nameof(data)));
        if (outputStream is null) return Task.FromResult((ErrorOr<Success>)Error.Validation(description: nameof(outputStream)));

        return this.ProtectAsync<NewtonsoftJsonFormatter<T>, Success>(async (_, _) =>
        {
            // Checked before the synchronous serialization, so a cancelled call neither serializes nor writes.
            cancellationToken.ThrowIfCancellationRequested();

            string json = JsonConvert.SerializeObject(data, SerializerSettings);

            byte[] bytes = Encoding.UTF8.GetBytes(json);

            await outputStream.WriteAsync(bytes, 0, bytes.Length, cancellationToken).ConfigureAwait(false);

            return Result.Success;
        }, rethrowCancellation: true, cancellationToken: cancellationToken);
    }

}
