using System;

namespace Ahasend.Requests.Campaigns;

/// <summary>
/// The inputs of the GetCampaignStats operation.
/// </summary>
public sealed record GetCampaignStatsRequest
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
