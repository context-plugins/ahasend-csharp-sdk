using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// Percentages from 0 to 100 with two decimals. Each is null while <c>report</c> is null or its base is zero.
/// </summary>
public record CampaignStatsRates
{
    /// <summary>
    /// Openers out of <c>delivered</c>, at most 100
    /// </summary>
    [JsonPropertyName("open_rate")]
    public required double? OpenRate { get; init; }

    /// <summary>
    /// Clickers out of <c>delivered</c>, at most 100
    /// </summary>
    [JsonPropertyName("click_rate")]
    public required double? ClickRate { get; init; }

    /// <summary>
    /// Bounces out of <c>report.recipients</c>
    /// </summary>
    [JsonPropertyName("bounce_rate")]
    public required double? BounceRate { get; init; }

    /// <summary>
    /// Deferrals out of <c>report.recipients</c>
    /// </summary>
    [JsonPropertyName("deferral_rate")]
    public required double? DeferralRate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
