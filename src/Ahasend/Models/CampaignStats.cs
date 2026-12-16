using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// The numbers of a campaign. The counters are live; <c>report</c> is the
/// stored report, which is recounted from time to time. A request
/// never counts: when the report is missing or old, it asks for a
/// recount and answers what is stored, so read again later for the
/// new numbers.
/// </summary>
public record CampaignStats
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "campaign_stats";

    /// <summary>
    /// Campaign ID
    /// </summary>
    [JsonPropertyName("campaign_id")]
    public required Guid CampaignId { get; init; }

    /// <summary>
    /// Recipients the campaign sends to
    /// </summary>
    [JsonPropertyName("recipients")]
    public required int Recipients { get; init; }

    /// <summary>
    /// Messages delivered
    /// </summary>
    [JsonPropertyName("delivered")]
    public required int Delivered { get; init; }

    /// <summary>
    /// Opens, without bots
    /// </summary>
    [JsonPropertyName("opens")]
    public required int Opens { get; init; }

    /// <summary>
    /// Clicks, without bots
    /// </summary>
    [JsonPropertyName("clicks")]
    public required int Clicks { get; init; }

    /// <summary>
    /// Recipients who unsubscribed
    /// </summary>
    [JsonPropertyName("unsubscribes")]
    public required int Unsubscribes { get; init; }

    /// <summary>
    /// Recipients who marked the message as spam
    /// </summary>
    [JsonPropertyName("complaints")]
    public required int Complaints { get; init; }

    /// <summary>
    /// The stored report. Null until the campaign's first recount.
    /// </summary>
    [JsonPropertyName("report")]
    public required CampaignStatsReport? Report { get; init; }

    /// <summary>
    /// Percentages from 0 to 100 with two decimals. Each is null while <c>report</c> is null or its base is zero.
    /// </summary>
    [JsonPropertyName("rates")]
    public required CampaignStatsRates Rates
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// True while the last recount of the report failed, so <c>report</c> may be old.
    /// </summary>
    [JsonPropertyName("recount_failed")]
    public required bool RecountFailed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
