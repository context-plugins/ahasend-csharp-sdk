using System;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Requests.Campaigns;

/// <summary>
/// The inputs of the ListCampaigns operation.
/// </summary>
public sealed record ListCampaignsRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Only campaigns in this status.
    /// </summary>
    public CampaignStatus? Status { get; init; }

    /// <summary>
    /// Maximum number of items to return (1-100)
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// Pagination cursor for the next page. Provide the value from <c>next_cursor</c> in the response.
    /// </summary>
    public string? After { get; init; }

    /// <summary>
    /// Pagination cursor for the previous page. Provide the value from <c>previous_cursor</c> in the response.
    /// </summary>
    public string? Before { get; init; }
}
