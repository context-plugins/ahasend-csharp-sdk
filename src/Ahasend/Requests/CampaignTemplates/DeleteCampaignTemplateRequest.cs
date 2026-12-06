using System;

namespace Ahasend.Requests.CampaignTemplates;

/// <summary>
/// The inputs of the DeleteCampaignTemplate operation.
/// </summary>
public sealed record DeleteCampaignTemplateRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Campaign template ID
    /// </summary>
    public required Guid TemplateId { get; init; }
}
