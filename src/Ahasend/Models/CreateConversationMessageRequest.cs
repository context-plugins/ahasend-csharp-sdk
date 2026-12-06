using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record CreateConversationMessageRequest
{
    [JsonPropertyName("from")]
    public required Address From
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This parameter can set the <c>To</c> header to multiple addresses. The combined to, cc, and bcc recipient count must not exceed 50.
    /// </summary>
    [JsonPropertyName("to")]
    [MinLength(1)]
    [MaxLength(50)]
    public required IReadOnlyList<Address> To
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This parameter can set the <c>CC</c> header to multiple addresses. Do not include <c>cc</c> in the headers array. The combined to, cc, and bcc recipient count must not exceed 50.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cc")]
    [MinLength(1)]
    [MaxLength(50)]
    public IReadOnlyList<Address>? Cc { get; init; }

    /// <summary>
    /// Addresses that get a copy of the message without appearing in any of its headers. The combined to, cc, and bcc recipient count must not exceed 50.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bcc")]
    [MinLength(1)]
    [MaxLength(50)]
    public IReadOnlyList<Address>? Bcc { get; init; }

    /// <summary>
    /// If provided, the reply-to header in headers array must not be provided
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reply_to")]
    public AddressVariantNldmvk? ReplyTo { get; init; }

    /// <summary>
    /// Email subject line
    /// </summary>
    [JsonPropertyName("subject")]
    public required string Subject
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Plain text content. Required if html_content is empty
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text_content")]
    public string? TextContent { get; init; }

    /// <summary>
    /// HTML content. Required if text_content is empty
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("html_content")]
    public string? HtmlContent { get; init; }

    /// <summary>
    /// AMP HTML content
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amp_content")]
    public string? AmpContent { get; init; }

    /// <summary>
    /// File attachments. For inline images, set the attachment's <c>content_id</c> to a value wrapped in angle brackets (e.g. <c>&lt;image1@example.com&gt;</c>) and reference it from <c>html_content</c> with <c>cid:</c> (e.g. <c>&lt;img src="cid:image1@example.com"&gt;</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachments")]
    public IReadOnlyList<AttachmentAhaSendApiV2MessagesApi>? Attachments { get; init; }

    /// <summary>
    /// Custom email headers. Each name must be visible ASCII with no space and no colon. <c>cc</c> and <c>reply-to</c> headers cannot be provided if <c>reply_to</c> or <c>cc</c> parameters are provided, message-id will be ignored and automatically generated. A <c>to</c> header is ignored; the <c>to</c> parameter sets the To header.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headers")]
    public IReadOnlyDictionary<string, string>? Headers
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Tags for categorizing messages
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<string>? Tags { get; init; }

    /// <summary>
    /// If true, the message will be sent to the sandbox environment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sandbox")]
    public bool? Sandbox { get; init; } = false;

    /// <summary>
    /// The result of the sandbox send
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sandbox_result")]
    public SandboxResult? SandboxResult { get; init; }

    /// <summary>
    /// Tracking settings for the message, overrides default account settings
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tracking")]
    public TrackingVariantUjpctq? Tracking { get; init; }

    /// <summary>
    /// Retention settings for the message, overrides default account settings
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retention")]
    public RetentionVariantAmmcmx? Retention { get; init; }

    /// <summary>
    /// Schedule for message delivery
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public MessageScheduleVariantUffyfm? Schedule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateConversationMessageRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return From.ValueEquals(other.From)
            && To.ValueEquals(other.To)
            && Cc.ValueEquals(other.Cc)
            && Bcc.ValueEquals(other.Bcc)
            && ReplyTo.ValueEquals(other.ReplyTo)
            && Subject.ValueEquals(other.Subject)
            && TextContent.ValueEquals(other.TextContent)
            && HtmlContent.ValueEquals(other.HtmlContent)
            && AmpContent.ValueEquals(other.AmpContent)
            && Attachments.ValueEquals(other.Attachments)
            && Headers.ValueEquals(other.Headers)
            && Tags.ValueEquals(other.Tags)
            && Sandbox.ValueEquals(other.Sandbox)
            && SandboxResult.ValueEquals(other.SandboxResult)
            && Tracking.ValueEquals(other.Tracking)
            && Retention.ValueEquals(other.Retention)
            && Schedule.ValueEquals(other.Schedule)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(From);
        hash.AddValue(To);
        hash.AddValue(Cc);
        hash.AddValue(Bcc);
        hash.AddValue(ReplyTo);
        hash.AddValue(Subject);
        hash.AddValue(TextContent);
        hash.AddValue(HtmlContent);
        hash.AddValue(AmpContent);
        hash.AddValue(Attachments);
        hash.AddValue(Headers);
        hash.AddValue(Tags);
        hash.AddValue(Sandbox);
        hash.AddValue(SandboxResult);
        hash.AddValue(Tracking);
        hash.AddValue(Retention);
        hash.AddValue(Schedule);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
