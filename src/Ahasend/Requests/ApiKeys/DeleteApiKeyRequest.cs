using System;

namespace Ahasend.Requests.ApiKeys;

/// <summary>
/// The inputs of the DeleteApiKey operation.
/// </summary>
public sealed record DeleteApiKeyRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// API Key ID
    /// </summary>
    public required Guid KeyId { get; init; }
}
