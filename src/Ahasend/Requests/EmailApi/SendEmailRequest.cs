using Ahasend.Models;

namespace Ahasend.Requests.EmailApi;

/// <summary>
/// The inputs of the SendEmail operation.
/// </summary>
public sealed record SendEmailRequest
{
    /// <summary>
    /// Email object.
    /// </summary>
    public required Email Body { get; init; }
}
