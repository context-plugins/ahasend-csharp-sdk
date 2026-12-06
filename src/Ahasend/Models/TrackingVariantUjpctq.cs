using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// Tracking settings for the message, overrides default account settings
/// </summary>
public record TrackingVariantUjpctq
{
    /// <summary>
    /// Whether to track opens
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("open")]
    public bool? Open { get; init; }

    /// <summary>
    /// Whether to track clicks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("click")]
    public bool? Click { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
