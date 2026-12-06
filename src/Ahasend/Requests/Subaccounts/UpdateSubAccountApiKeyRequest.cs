using System;
using Ahasend.Models.AnyOf;

namespace Ahasend.Requests.Subaccounts;

/// <summary>
/// The inputs of the UpdateSubAccountApiKey operation.
/// </summary>
public sealed record UpdateSubAccountApiKeyRequest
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

    public required UpdateApiKeyRequestUpdateApiKeyAnyOf Body { get; init; }
}
