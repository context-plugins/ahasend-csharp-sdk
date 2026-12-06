using System;
using Ahasend.Models.AnyOf;

namespace Ahasend.Requests.ApiKeys;

/// <summary>
/// The inputs of the UpdateApiKey operation.
/// </summary>
public sealed record UpdateApiKeyOperationRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// API Key ID
    /// </summary>
    public required Guid KeyId { get; init; }

    public required UpdateApiKeyRequestUpdateApiKeyAnyOf Body { get; init; }
}
