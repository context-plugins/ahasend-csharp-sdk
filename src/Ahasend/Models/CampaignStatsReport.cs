using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// The campaign's stored report, which is recounted from its recipients from time to time.
/// </summary>
public record CampaignStatsReport
{
    /// <summary>
    /// When the report was counted
    /// </summary>
    [JsonPropertyName("computed_at")]
    public required DateTimeOffset ComputedAt { get; init; }

    /// <summary>
    /// The recipients the report counted, the base of <c>bounce_rate</c> and <c>deferral_rate</c>
    /// </summary>
    [JsonPropertyName("recipients")]
    public required int Recipients { get; init; }

    /// <summary>
    /// Contacts who opened, each once, without bots
    /// </summary>
    [JsonPropertyName("openers")]
    public required int Openers { get; init; }

    /// <summary>
    /// Contacts who clicked, each once, without bots
    /// </summary>
    [JsonPropertyName("clickers")]
    public required int Clickers { get; init; }

    /// <summary>
    /// Recipients that bounced or failed
    /// </summary>
    [JsonPropertyName("bounces")]
    public required int Bounces { get; init; }

    /// <summary>
    /// Recipients whose delivery was deferred
    /// </summary>
    [JsonPropertyName("deferrals")]
    public required int Deferrals { get; init; }

    /// <summary>
    /// Recipients by status, under the names the dashboard's report shows, such as <c>Queued</c>, <c>Delivered</c>, <c>Bounced</c> or <c>Administratively Bounced</c>. Each name is a <c>status</c> of List Campaign Recipients.
    /// </summary>
    [JsonPropertyName("by_status")]
    public required IReadOnlyDictionary<string, int> ByStatus
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Bounces by bounce classification. <c>Unknown</c> counts the bounces with no classification and has no recipient page; every other key is a <c>bounce_classification</c> of List Campaign Recipients.
    /// </summary>
    [JsonPropertyName("by_bounce_classification")]
    public required IReadOnlyDictionary<string, int> ByBounceClassification
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CampaignStatsReport? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ComputedAt.ValueEquals(other.ComputedAt)
            && Recipients.ValueEquals(other.Recipients)
            && Openers.ValueEquals(other.Openers)
            && Clickers.ValueEquals(other.Clickers)
            && Bounces.ValueEquals(other.Bounces)
            && Deferrals.ValueEquals(other.Deferrals)
            && ByStatus.ValueEquals(other.ByStatus)
            && ByBounceClassification.ValueEquals(other.ByBounceClassification)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ComputedAt);
        hash.AddValue(Recipients);
        hash.AddValue(Openers);
        hash.AddValue(Clickers);
        hash.AddValue(Bounces);
        hash.AddValue(Deferrals);
        hash.AddValue(ByStatus);
        hash.AddValue(ByBounceClassification);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
