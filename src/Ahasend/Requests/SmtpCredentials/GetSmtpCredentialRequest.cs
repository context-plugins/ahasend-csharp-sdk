using System;

namespace Ahasend.Requests.SmtpCredentials;

/// <summary>
/// The inputs of the GetSmtpCredential operation.
/// </summary>
public sealed record GetSmtpCredentialRequest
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
