using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

public record CreateRouteRequest
{
    /// <summary>
    /// Route name
    /// </summary>
    [JsonPropertyName("name")]
    [MaxLength(255)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Webhook URL for the route
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Recipient filter
    /// </summary>
    [JsonPropertyName("recipient")]
    [MaxLength(255)]
    public required string Recipient
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether to include attachments in webhooks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachments")]
    public bool? Attachments { get; init; } = false;

    /// <summary>
    /// Whether to include headers in webhooks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headers")]
    public bool? Headers { get; init; } = false;

    /// <summary>
    /// Whether to group by message ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group_by_message_id")]
    public bool? GroupByMessageId { get; init; } = false;

    /// <summary>
    /// Whether to strip reply content
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strip_replies")]
    public bool? StripReplies { get; init; } = false;

    /// <summary>
    /// Whether the route is enabled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; } = true;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
