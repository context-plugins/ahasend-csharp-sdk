using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record Attachment
{
    /// <summary>
    /// The attachment data. If the base64 field is true, this data must be encoded using base64. Otherwise, it will be interpreted as UTF-8.
    /// </summary>
    [JsonPropertyName("data")]
    public required string Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If set to true, data needs to be encoded using base64. Otherwise data will be interpreted as UTF-8.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("base64")]
    public bool? Base64 { get; init; }

    [JsonPropertyName("content_type")]
    public required string ContentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If specified, this attachment will be added as an inline attachment and a multipart/related MIME container will be generated in the message to hold it and the textual content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content_id")]
    public string? ContentId { get; init; }

    [JsonPropertyName("file_name")]
    public required string FileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
