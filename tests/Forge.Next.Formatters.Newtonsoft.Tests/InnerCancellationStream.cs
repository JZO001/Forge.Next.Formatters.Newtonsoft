namespace Forge.Next.Formatters.Newtonsoft.Tests;

/// <summary>
/// A readable stream whose reads throw <see cref="OperationCanceledException"/> on their own, without the caller's
/// token being cancelled: it stands for an inner timeout or a cancellation that belongs to somebody else. The formatter
/// rethrows only the caller's own cancellation, so this one must come back as an error.
/// </summary>
public sealed class InnerCancellationStream : Stream
{
    /// <summary>The stream can be read (every read throws).</summary>
    public override bool CanRead => true;

    /// <summary>The stream cannot seek.</summary>
    public override bool CanSeek => false;

    /// <summary>The stream cannot be written.</summary>
    public override bool CanWrite => false;

    /// <summary>Not supported: the stream cannot seek.</summary>
    public override long Length => throw new NotSupportedException();

    /// <summary>Not supported: the stream cannot seek.</summary>
    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    /// <summary>Nothing to flush.</summary>
    public override void Flush()
    {
    }

    /// <summary>Always throws <see cref="OperationCanceledException"/>, as if an inner operation was cancelled.</summary>
    /// <param name="buffer">Not used.</param>
    /// <param name="offset">Not used.</param>
    /// <param name="count">Not used.</param>
    /// <returns>Never returns.</returns>
    public override int Read(byte[] buffer, int offset, int count)
    {
        throw new OperationCanceledException("Inner cancellation.");
    }

    /// <summary>
    /// Returns a faulted task with <see cref="OperationCanceledException"/>. The <see cref="StreamReader"/> reads
    /// through this overload on every target (on .NET the <c>Memory&lt;byte&gt;</c> overload of the base class forwards
    /// array-backed buffers here).
    /// </summary>
    /// <param name="buffer">Not used.</param>
    /// <param name="offset">Not used.</param>
    /// <param name="count">Not used.</param>
    /// <param name="cancellationToken">Not used: the cancellation is the stream's own.</param>
    /// <returns>A task that fails with <see cref="OperationCanceledException"/>.</returns>
    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        return Task.FromException<int>(new OperationCanceledException("Inner cancellation."));
    }

    /// <summary>Not supported: the stream cannot seek.</summary>
    /// <param name="offset">Not used.</param>
    /// <param name="origin">Not used.</param>
    /// <returns>Never returns.</returns>
    public override long Seek(long offset, SeekOrigin origin)
    {
        throw new NotSupportedException();
    }

    /// <summary>Not supported: the stream cannot seek.</summary>
    /// <param name="value">Not used.</param>
    public override void SetLength(long value)
    {
        throw new NotSupportedException();
    }

    /// <summary>Not supported: the stream cannot be written.</summary>
    /// <param name="buffer">Not used.</param>
    /// <param name="offset">Not used.</param>
    /// <param name="count">Not used.</param>
    public override void Write(byte[] buffer, int offset, int count)
    {
        throw new NotSupportedException();
    }
}
