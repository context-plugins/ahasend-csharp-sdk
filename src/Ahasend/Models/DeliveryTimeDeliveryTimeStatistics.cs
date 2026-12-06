using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// Delivery times per recipient domain
/// </summary>
public record DeliveryTimeDeliveryTimeStatistics
{
    /// <summary>
    /// The recipient domain
    /// </summary>
    [JsonPropertyName("recipient_domain")]
    public required string RecipientDomain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The average time from reception to delivery in seconds
    /// </summary>
    [JsonPropertyName("delivery_time")]
    public required double DeliveryTime { get; init; }

    /// <summary>
    /// Number of delivered messages included in the average
    /// </summary>
    [JsonPropertyName("count")]
    public required long Count { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
