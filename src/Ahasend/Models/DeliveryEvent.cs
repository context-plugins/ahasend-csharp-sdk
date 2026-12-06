using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record DeliveryEvent
{
    /// <summary>
    /// Timestamp of the delivery event
    /// </summary>
    [JsonPropertyName("time")]
    public required DateTimeOffset Time { get; init; }

    /// <summary>
    /// Log message for the delivery event
    /// </summary>
    [JsonPropertyName("log")]
    public required string Log
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Status of the delivery event
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
