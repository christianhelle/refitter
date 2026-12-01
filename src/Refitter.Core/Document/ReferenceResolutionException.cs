namespace Refitter.Core;

/// <summary>
/// Thrown when an OpenAPI document contains a <c>$ref</c> that Refitter refuses to resolve, such as a
/// remote reference (when remote references are disabled) or a local reference that escapes the input
/// document's directory tree. URL credentials are removed from the message.
/// </summary>
public sealed class ReferenceResolutionException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReferenceResolutionException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public ReferenceResolutionException(string message)
        : base(UriCredentialRedactor.Redact(message))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ReferenceResolutionException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public ReferenceResolutionException(string message, Exception innerException)
        : base(UriCredentialRedactor.Redact(message), innerException)
    {
    }

    /// <summary>
    /// Finds a <see cref="ReferenceResolutionException"/> in the exception or any of its inner exceptions.
    /// A policy rejection is fatal and must never be retried with another loading strategy.
    /// </summary>
    internal static ReferenceResolutionException? FindIn(Exception? exception)
    {
        for (var current = exception; current != null; current = current.InnerException)
        {
            if (current is ReferenceResolutionException rejection)
                return rejection;
        }

        return null;
    }
}
