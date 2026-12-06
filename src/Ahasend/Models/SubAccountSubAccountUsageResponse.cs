using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

public record SubAccountSubAccountUsageResponse
{
    /// <summary>
    /// Account ID for this usage bucket
    /// </summary>
    [JsonPropertyName("account_id")]
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Sub account name when this bucket is for a sub account
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of received messages in the billing period
    /// </summary>
    [JsonPropertyName("reception_count")]
    [Minimum(0)]
    public required long ReceptionCount { get; init; }

    /// <summary>
    /// Proportional allocated cost for this usage bucket
    /// </summary>
    [JsonPropertyName("allocated_cost")]
    [Minimum(0.0)]
    public required double AllocatedCost { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
