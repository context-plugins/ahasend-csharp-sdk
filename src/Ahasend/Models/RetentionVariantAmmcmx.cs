using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

/// <summary>
/// Retention settings for the message, overrides default account settings
/// </summary>
public record RetentionVariantAmmcmx
{
    /// <summary>
    /// Number of days to retain metadata
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    [Minimum(1)]
    [Maximum(30)]
    public int? Metadata { get; init; }

    /// <summary>
    /// Number of days to retain data
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    [Minimum(0)]
    [Maximum(30)]
    public int? Data { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
