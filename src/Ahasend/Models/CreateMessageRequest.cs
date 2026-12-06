using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record CreateMessageRequest
{
    [JsonPropertyName("from")]
    public required Address From
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This does not set the To header to multiple addresses, it sends a separate message for each recipient
    /// </summary>
    [JsonPropertyName("recipients")]
    [MinLength(1)]
    [MaxLength(100)]
    public required IReadOnlyList<Recipient> Recipients
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If provided, the reply-to header in headers array must not be provided
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reply_to")]
    public AddressVariantNldmvk? ReplyTo { get; init; }

    /// <summary>
    /// Email subject line.
    /// <para>
    /// A <c>{{ variable }}</c> in a subject resolves, whatever else the subject contains -- an emoji or an accented character included -- for every recipient whose message carries substitutions, the request's own <c>substitutions</c> or that recipient's. A recipient with neither is sent nothing to render, so their subject arrives exactly as written, braces and all.
    /// </para>
    /// <para>
    /// Pad the braces with ordinary spaces: a variable written with non-ASCII whitespace inside them is not reliably recognised.
    /// </para>
    /// <para>
    /// On a subject that is being resolved and carries an emoji or an accented character, template syntax other than a variable -- <c>{% ... %}</c>, <c>{# ... #}</c> or an unclosed brace -- is rejected. A substitution value is rejected for any of <c>{{</c>, <c>{%</c> or <c>{#</c>, a <c>{{ ... }}</c> included, and so is a subject whose values combine into one of them.
    /// </para>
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
    /// Custom email headers. Each name must be visible ASCII with no space and no colon. reply-to header cannot be provided if reply_to is provided, message-id will be ignored and automatically generated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headers")]
    public IReadOnlyDictionary<string, string>? Headers
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Global substitutions, recipient substitutions override global. In the HTML and AMP bodies, values are HTML-escaped; write <c>{{ name|safe }}</c> to insert a value as HTML. The subject, the headers and the text body get values as they are.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("substitutions")]
    public IReadOnlyDictionary<string, JsonElement>? Substitutions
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

    public virtual bool Equals(CreateMessageRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return From.ValueEquals(other.From)
            && Recipients.ValueEquals(other.Recipients)
            && ReplyTo.ValueEquals(other.ReplyTo)
            && Subject.ValueEquals(other.Subject)
            && TextContent.ValueEquals(other.TextContent)
            && HtmlContent.ValueEquals(other.HtmlContent)
            && AmpContent.ValueEquals(other.AmpContent)
            && Attachments.ValueEquals(other.Attachments)
            && Headers.ValueEquals(other.Headers)
            && Substitutions.ValueEquals(other.Substitutions)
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
        hash.AddValue(Recipients);
        hash.AddValue(ReplyTo);
        hash.AddValue(Subject);
        hash.AddValue(TextContent);
        hash.AddValue(HtmlContent);
        hash.AddValue(AmpContent);
        hash.AddValue(Attachments);
        hash.AddValue(Headers);
        hash.AddValue(Substitutions);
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
