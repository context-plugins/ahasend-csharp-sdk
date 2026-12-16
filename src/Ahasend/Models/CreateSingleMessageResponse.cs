using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record CreateSingleMessageResponse
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "message";

    /// <summary>
    /// Message ID (null if the message was not sent)
    /// </summary>
    [JsonPropertyName("id")]
    public required string? Id { get; init; }

    [JsonPropertyName("recipient")]
    public required RecipientCreateSingleMessageResponse Recipient
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Status of the message
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAhaSendApiV2MessagesApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Error message if the message was not sent
    /// </summary>
    [JsonPropertyName("error")]
    public required string? Error { get; init; }

    /// <summary>
    /// Provided if the request contained a schedule
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public MessageScheduleCreateSingleMessageResponse? Schedule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
