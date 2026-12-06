using System;
using System.Text.Json.Serialization;

namespace Ahasend.Models;

/// <summary>
/// When to send. Without <c>send_at</c> the campaign is sent now.
/// </summary>
public record SendCampaignRequest
{
    /// <summary>
    /// The time to send, in RFC 3339, at least 1 minute ahead. <c>null</c> is refused.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("send_at")]
    public DateTimeOffset? SendAt { get; init; }
}
