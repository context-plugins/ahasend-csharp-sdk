using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

public record UpdateRouteRequest
{
    /// <summary>
    /// Route name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [MaxLength(255)]
    public string? Name { get; init; }

    /// <summary>
    /// Webhook URL for the route
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public string? Url { get; init; }

    /// <summary>
    /// Recipient filter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recipient")]
    [MaxLength(255)]
    public string? Recipient { get; init; }

    /// <summary>
    /// Whether to include attachments in webhooks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachments")]
    public bool? Attachments { get; init; }

    /// <summary>
    /// Whether to include headers in webhooks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headers")]
    public bool? Headers { get; init; }

    /// <summary>
    /// Whether to group by message ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group_by_message_id")]
    public bool? GroupByMessageId { get; init; }

    /// <summary>
    /// Whether to strip reply content
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strip_replies")]
    public bool? StripReplies { get; init; }

    /// <summary>
    /// Whether the route is enabled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
