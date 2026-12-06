using System;
using System.ComponentModel.DataAnnotations;
using Ahasend.Models;

namespace Ahasend.Requests.Subaccounts;

/// <summary>
/// The inputs of the CreateSubAccountApiKey operation.
/// </summary>
public sealed record CreateSubAccountApiKeyRequest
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
    /// Optional idempotency key for safe request retries. Must be a unique string for each logical request.
    /// An identical request with a completed stored outcome returns the original status and body. An in-progress
    /// execution returns 409, a changed method/path/body returns 422, and a released 5xx execution may run again.
    /// Keys for non-secret responses expire after 24 hours. API-key create responses include a one-time <c>secret_key</c>,
    /// so successful encrypted replay responses for those operations expire after 5 minutes.
    /// </summary>
    [MaxLength(255)]
    public string? IdempotencyKey { get; init; }

    public required CreateApiKeyRequest Body { get; init; }
}
