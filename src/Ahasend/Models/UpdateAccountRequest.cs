using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

public record UpdateAccountRequest
{
    /// <summary>
    /// Account name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [MaxLength(255)]
    public string? Name { get; init; }

    /// <summary>
    /// Account website. A domain such as <c>acme.com</c>, or an http(s) URL such as <c>https://acme.com</c>, which is reduced to its host before it is stored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("website")]
    [MaxLength(255)]
    public string? Website { get; init; }

    /// <summary>
    /// Account description (used for account verification)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("about")]
    public string? About { get; init; }

    /// <summary>
    /// Default open tracking setting
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("track_opens")]
    public bool? TrackOpens { get; init; }

    /// <summary>
    /// Default click tracking setting
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("track_clicks")]
    public bool? TrackClicks { get; init; }

    /// <summary>
    /// Whether to reject bad recipients
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reject_bad_recipients")]
    public bool? RejectBadRecipients { get; init; }

    /// <summary>
    /// Whether to reject mistyped recipients
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reject_mistyped_recipients")]
    public bool? RejectMistypedRecipients { get; init; }

    /// <summary>
    /// Default message metadata retention in days
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message_metadata_retention")]
    [Minimum(1)]
    [Maximum(30)]
    public int? MessageMetadataRetention { get; init; }

    /// <summary>
    /// Default message data retention in days
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message_data_retention")]
    [Minimum(0)]
    [Maximum(30)]
    public int? MessageDataRetention { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
