using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

public record CreatedRoute
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "route";

    /// <summary>
    /// Unique identifier for the route
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// When the route was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the route was last updated
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Route name
    /// </summary>
    [JsonPropertyName("name")]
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
    /// Recipient filter; an empty string means no recipient filter
    /// </summary>
    [JsonPropertyName("recipient")]
    public required string Recipient
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether to include attachments in route payload
    /// </summary>
    [JsonPropertyName("attachments")]
    public required bool Attachments { get; init; }

    /// <summary>
    /// Whether to include headers in route payload
    /// </summary>
    [JsonPropertyName("headers")]
    public required bool Headers { get; init; }

    /// <summary>
    /// Whether to group by message ID
    /// </summary>
    [JsonPropertyName("group_by_message_id")]
    public required bool GroupByMessageId { get; init; }

    /// <summary>
    /// Whether to strip reply content
    /// </summary>
    [JsonPropertyName("strip_replies")]
    public required bool StripReplies { get; init; }

    /// <summary>
    /// Whether the route is enabled
    /// </summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    /// Number of successful calls
    /// </summary>
    [JsonPropertyName("success_count")]
    [Minimum(0)]
    public required int SuccessCount { get; init; }

    /// <summary>
    /// Number of unsuccessful calls
    /// </summary>
    [JsonPropertyName("error_count")]
    [Minimum(0)]
    public required int ErrorCount { get; init; }

    /// <summary>
    /// Number of consecutive failed calls. Reset to zero by the next
    /// successful call.
    /// </summary>
    [JsonPropertyName("errors_since_last_success")]
    [Minimum(0)]
    public required int ErrorsSinceLastSuccess { get; init; }

    /// <summary>
    /// When the route was last called
    /// </summary>
    [JsonPropertyName("last_request_at")]
    public required DateTimeOffset? LastRequestAt { get; init; }

    /// <summary>
    /// Route signing secret. Returned only when the route is created.
    /// </summary>
    [JsonPropertyName("secret")]
    public required string Secret
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
