using System;

namespace Ahasend.Requests.Subaccounts;

/// <summary>
/// The inputs of the DeleteSubAccountApiKey operation.
/// </summary>
public sealed record DeleteSubAccountApiKeyRequest
{
    /// <summary>
    /// Parent account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Sub account ID
    /// </summary>
    public required Guid SubAccountId { get; init; }

    /// <summary>
    /// API key ID
    /// </summary>
    public required Guid KeyId { get; init; }
}
