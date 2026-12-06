using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record DeliveryTimeStatistics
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
    /// Average delivery time in seconds
    /// </summary>
    [JsonPropertyName("avg_delivery_time")]
    public required double AvgDeliveryTime { get; init; }

    /// <summary>
    /// Number of messages
    /// </summary>
    [JsonPropertyName("delivered_count")]
    public required int DeliveredCount { get; init; }

    [JsonPropertyName("delivery_times")]
    public required IReadOnlyList<DeliveryTimeDeliveryTimeStatistics> DeliveryTimes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeliveryTimeStatistics? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FromTimestamp.ValueEquals(other.FromTimestamp)
            && ToTimestamp.ValueEquals(other.ToTimestamp)
            && AvgDeliveryTime.ValueEquals(other.AvgDeliveryTime)
            && DeliveredCount.ValueEquals(other.DeliveredCount)
            && DeliveryTimes.ValueEquals(other.DeliveryTimes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FromTimestamp);
        hash.AddValue(ToTimestamp);
        hash.AddValue(AvgDeliveryTime);
        hash.AddValue(DeliveredCount);
        hash.AddValue(DeliveryTimes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
