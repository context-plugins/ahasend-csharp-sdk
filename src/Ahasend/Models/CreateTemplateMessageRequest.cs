using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record CreateTemplateMessageRequest
{
    /// <summary>
    /// The ID of one of this account's transactional templates. List Templates returns the IDs.
    /// </summary>
    [JsonPropertyName("template_id")]
    public required Guid TemplateId { get; init; }

    /// <summary>
    /// The sender. Leave it out to send from the template's default sender. A <c>from</c> given here is used even when the template has a default sender, and it must have an <c>email</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("from")]
    public AddressCreateTemplateMessageRequest? From { get; init; }

    /// <summary>
    /// Each recipient gets a separate message. This does not set the To header to more than one address.
    /// <para>
    /// A recipient's <c>substitutions</c> hold its values for the template's variables. They are the only place for these values. To fill a <c>list</c> variable, send an array; the template's <c>variables</c> show the fields each element needs.
    /// </para>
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
    /// If provided, the reply-to header in headers must not be provided. When the request has neither, the template's reply-to is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reply_to")]
    public AddressCreateTemplateMessageRequestVariantBtwdpm? ReplyTo { get; init; }

    /// <summary>
    /// Email subject line. When it is left out, empty or only spaces, the template's published subject is used.
    /// <para>
    /// A <c>{{ variable }}</c> in the subject, yours or the template's, resolves for every recipient from that recipient's <c>substitutions</c> and the reserved variables, whatever else the subject contains -- an emoji or an accented character included. A variable with no value becomes empty.
    /// </para>
    /// <para>
    /// Pad the braces with ordinary spaces: a variable written with non-ASCII whitespace inside them is not reliably recognised.
    /// </para>
    /// <para>
    /// On a subject that carries a <c>{{ variable }}</c> and an emoji or an accented character, template syntax other than a variable -- <c>{% ... %}</c>, <c>{# ... #}</c> or an unclosed brace -- is rejected. A substitution value is rejected for any of <c>{{</c>, <c>{%</c> or <c>{#</c>, a <c>{{ ... }}</c> included, and so is a subject whose values combine into one of them.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subject")]
    public string? Subject { get; init; }

    /// <summary>
    /// File attachments. For an inline image, set the attachment's <c>content_id</c> to a value wrapped in angle brackets (e.g. <c>&lt;image1@example.com&gt;</c>). The template's HTML can then show it with <c>cid:</c> (e.g. <c>&lt;img src="cid:image1@example.com"&gt;</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachments")]
    public IReadOnlyList<AttachmentAhaSendApiV2MessagesApi>? Attachments { get; init; }

    /// <summary>
    /// Custom email headers. Each name must be visible ASCII with no space and no colon. reply-to header cannot be provided if reply_to is provided, message-id will be ignored and automatically generated.
    /// <para>
    /// A <c>{{ variable }}</c> in a value resolves from the recipient's <c>substitutions</c> and the reserved variables. On a template whose design uses <c>unsubscribe_url</c>, a <c>List-Unsubscribe</c> or <c>List-Unsubscribe-Post</c> header given here is dropped.
    /// </para>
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

    public virtual bool Equals(CreateTemplateMessageRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TemplateId.ValueEquals(other.TemplateId)
            && From.ValueEquals(other.From)
            && Recipients.ValueEquals(other.Recipients)
            && ReplyTo.ValueEquals(other.ReplyTo)
            && Subject.ValueEquals(other.Subject)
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
        hash.AddValue(TemplateId);
        hash.AddValue(From);
        hash.AddValue(Recipients);
        hash.AddValue(ReplyTo);
        hash.AddValue(Subject);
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
