using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

public record SubAccountUsageBreakdown
{
    /// <summary>
    /// Account ID for this usage bucket
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_id")]
    public Guid? AccountId { get; init; }

    /// <summary>
    /// Sub account name when this bucket is for a sub account
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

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
