using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record AttachmentAhaSendApiV2MessagesApi
{
    /// <summary>
    /// If true, data must be encoded using base64. Otherwise, data will be interpreted as UTF-8
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("base64")]
    public bool? Base64 { get; init; } = false;

    /// <summary>
    /// Either plaintext or base64 encoded attachment data (depending on base64 field)
    /// </summary>
    [JsonPropertyName("data")]
    public required string Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The MIME type of the attachment
    /// </summary>
    [JsonPropertyName("content_type")]
    public required string ContentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The disposition of the attachment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content_disposition")]
    public string? ContentDisposition { get; init; }

    /// <summary>
    /// Content-ID that lets you reference this attachment as an inline image from your HTML.
    /// <para>
    /// The value <b>must be wrapped in angle brackets</b>, matching the MIME <c>Content-ID</c> header format — for example <c>"&lt;image1@example.com&gt;"</c>. Reference it from <c>html_content</c> <b>without</b> the brackets, e.g. <c>&lt;img src="cid:image1@example.com"&gt;</c>.
    /// </para>
    /// <para>
    /// If the angle brackets are omitted, the file is delivered as a regular (downloadable) attachment instead of rendering inline.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content_id")]
    public string? ContentId { get; init; }

    /// <summary>
    /// The filename of the attachment
    /// </summary>
    [JsonPropertyName("file_name")]
    public required string FileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
