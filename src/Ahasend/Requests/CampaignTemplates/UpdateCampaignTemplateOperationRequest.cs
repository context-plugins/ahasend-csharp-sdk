using System;
using System.ComponentModel.DataAnnotations;
using Ahasend.Models;

namespace Ahasend.Requests.CampaignTemplates;

/// <summary>
/// The inputs of the UpdateCampaignTemplate operation.
/// </summary>
public sealed record UpdateCampaignTemplateOperationRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Campaign template ID
    /// </summary>
    public required Guid TemplateId { get; init; }

    /// <summary>
    /// Optional idempotency key for safe request retries. Must be a unique string for each logical request.
    /// An identical request with a completed stored outcome returns the original status and body. An in-progress
    /// execution returns 409, a changed method/path/body returns 422, and a released 5xx execution may run again.
    /// Keys for non-secret responses expire after 24 hours. API-key create responses include a one-time <c>secret_key</c>,
    /// so successful encrypted replay responses for those operations expire after 5 minutes.
    /// </summary>
    [MaxLength(255)]
    public string? IdempotencyKey { get; init; }

    public required UpdateCampaignTemplateRequest Body { get; init; }
}
