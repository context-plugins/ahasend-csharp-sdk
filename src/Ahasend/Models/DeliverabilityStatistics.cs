using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record DeliverabilityStatistics
{
    /// <summary>
    /// Start time of the statistics bucket
    /// </summary>
    [JsonPropertyName("from_timestamp")]
    public required DateTimeOffset FromTimestamp { get; init; }

    /// <summary>
    /// End time of the statistics bucket
    /// </summary>
    [JsonPropertyName("to_timestamp")]
    public required DateTimeOffset ToTimestamp { get; init; }

    /// <summary>
    /// Number of messages accepted for delivery
    /// </summary>
    [JsonPropertyName("reception_count")]
    public required int ReceptionCount { get; init; }

    /// <summary>
    /// Number of messages delivered
    /// </summary>
    [JsonPropertyName("delivered_count")]
    public required int DeliveredCount { get; init; }

    /// <summary>
    /// Number of messages deferred
    /// </summary>
    [JsonPropertyName("deferred_count")]
    public required int DeferredCount { get; init; }

    /// <summary>
    /// Number of messages bounced
    /// </summary>
    [JsonPropertyName("bounced_count")]
    public required int BouncedCount { get; init; }

    /// <summary>
    /// Number of messages failed
    /// </summary>
    [JsonPropertyName("failed_count")]
    public required int FailedCount { get; init; }

    /// <summary>
    /// Number of messages suppressed
    /// </summary>
    [JsonPropertyName("suppressed_count")]
    public required int SuppressedCount { get; init; }

    /// <summary>
    /// Number of messages opened at least once
    /// </summary>
    [JsonPropertyName("opened_count")]
    public required int OpenedCount { get; init; }

    /// <summary>
    /// Number of messages that have at least one link in them clicked.
    /// </summary>
    [JsonPropertyName("clicked_count")]
    public required int ClickedCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
