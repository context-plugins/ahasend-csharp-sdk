using System;

namespace Ahasend.Requests.SmtpCredentials;

/// <summary>
/// The inputs of the DeleteSmtpCredential operation.
/// </summary>
public sealed record DeleteSmtpCredentialRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// SMTP Credential ID
    /// </summary>
    public required Guid SmtpCredentialId { get; init; }
}
