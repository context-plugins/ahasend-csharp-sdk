using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record MessageAttachment
{
    /// <summary>
    /// Original filename of the attachment
    /// </summary>
    [JsonPropertyName("filename")]
    public required string Filename
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Base64 encoded attachment content
    /// </summary>
    [JsonPropertyName("content")]
    public required string Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// MIME content type of the attachment
    /// </summary>
    [JsonPropertyName("content_type")]
    public required string ContentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Content-ID for inline attachments
    /// </summary>
    [JsonPropertyName("content_id")]
    public required string ContentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
