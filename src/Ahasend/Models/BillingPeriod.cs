using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record BillingPeriod
{
    /// <summary>
    /// Billing period start
    /// </summary>
    [JsonPropertyName("start")]
    public required DateTimeOffset Start { get; init; }

    /// <summary>
    /// Billing period end
    /// </summary>
    [JsonPropertyName("end")]
    public required DateTimeOffset End { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
