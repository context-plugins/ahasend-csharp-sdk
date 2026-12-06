using System;
using System.ComponentModel.DataAnnotations;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Requests.Campaigns;

/// <summary>
/// The inputs of the ListCampaignRecipients operation.
/// </summary>
public sealed record ListCampaignRecipientsRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Campaign ID
    /// </summary>
    public required Guid CampaignId { get; init; }

    /// <summary>
    /// A status as a key of the stats' <c>by_status</c> names it, such as <c>Queued</c>, <c>Delivered</c> or <c>Administratively Bounced</c>.
    /// </summary>
    [StringLength(64, MinimumLength = 1)]
    public string? Status { get; init; }

    /// <summary>
    /// A key of the stats' <c>by_bounce_classification</c>, except <c>Unknown</c>, which has no recipient page.
    /// </summary>
    [StringLength(255, MinimumLength = 1)]
    public string? BounceClassification { get; init; }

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
    /// Pagination cursor for the previous page. Provide the value from <c>previous_cursor</c> in the response. An empty page past the last recipient has no <c>previous_cursor</c>; read the first page with no cursor.
    /// </summary>
    public string? Before { get; init; }
}
