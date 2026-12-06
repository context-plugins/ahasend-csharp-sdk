using System;

namespace Ahasend.Requests.Campaigns;

/// <summary>
/// The inputs of the DeleteCampaign operation.
/// </summary>
public sealed record DeleteCampaignRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Campaign ID
    /// </summary>
    public required Guid CampaignId { get; init; }
}
