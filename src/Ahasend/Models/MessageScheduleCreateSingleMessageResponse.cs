using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// Provided if the request contained a schedule
/// </summary>
public record MessageScheduleCreateSingleMessageResponse
{
    /// <summary>
    /// The time to make the first attempt for delivering the message. Must be RFC3339 format, in the future, and within 7 days of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("first_attempt")]
    public DateTimeOffset? FirstAttempt { get; init; }

    /// <summary>
    /// Expire and drop the message if not delivered by this time. Must be RFC3339 format, in the future, and within 8 days of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expires")]
    public DateTimeOffset? Expires { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
