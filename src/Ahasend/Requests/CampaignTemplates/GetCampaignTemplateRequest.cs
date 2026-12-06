using System;

namespace Ahasend.Requests.CampaignTemplates;

/// <summary>
/// The inputs of the GetCampaignTemplate operation.
/// </summary>
public sealed record GetCampaignTemplateRequest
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
