using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record BounceStatistics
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
    /// Bounce count per bounce classification
    /// </summary>
    [JsonPropertyName("bounces")]
    public required IReadOnlyList<Bounce> Bounces
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BounceStatistics? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FromTimestamp.ValueEquals(other.FromTimestamp)
            && ToTimestamp.ValueEquals(other.ToTimestamp)
            && Bounces.ValueEquals(other.Bounces)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FromTimestamp);
        hash.AddValue(ToTimestamp);
        hash.AddValue(Bounces);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
