using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record Message
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "message";

    /// <summary>
    /// When the message was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the message was last updated
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// When the message was sent
    /// </summary>
    [JsonPropertyName("sent_at")]
    public required DateTimeOffset? SentAt { get; init; }

    /// <summary>
    /// When the message was delivered
    /// </summary>
    [JsonPropertyName("delivered_at")]
    public required DateTimeOffset? DeliveredAt { get; init; }

    /// <summary>
    /// When the message data will be purged
    /// </summary>
    [JsonPropertyName("retain_until")]
    public required DateTimeOffset RetainUntil { get; init; }

    /// <summary>
    /// Message direction
    /// </summary>
    [JsonPropertyName("direction")]
    public required Direction Direction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether this is a bounce notification
    /// </summary>
    [JsonPropertyName("is_bounce_notification")]
    public required bool IsBounceNotification { get; init; }

    /// <summary>
    /// Classification of bounce if applicable
    /// </summary>
    [JsonPropertyName("bounce_classification")]
    public required string BounceClassification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of delivery attempts for this message
    /// </summary>
    [JsonPropertyName("delivery_attempts")]
    public required IReadOnlyList<DeliveryEvent> DeliveryAttempts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Message-ID header value
    /// </summary>
    [JsonPropertyName("message_id")]
    public required string MessageId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// API-generated message ID
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid? Id { get; init; }

    /// <summary>
    /// Message subject
    /// </summary>
    [JsonPropertyName("subject")]
    public required string Subject
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tags associated with the message
    /// </summary>
    [JsonPropertyName("tags")]
    public required IReadOnlyList<string> Tags
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sender email address
    /// </summary>
    [JsonPropertyName("sender")]
    [Format(FormatKind.Email)]
    public required string Sender
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Recipient email address
    /// </summary>
    [JsonPropertyName("recipient")]
    [Format(FormatKind.Email)]
    public required string Recipient
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Current message status
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of delivery attempts
    /// </summary>
    [JsonPropertyName("num_attempts")]
    public required int NumAttempts { get; init; }

    /// <summary>
    /// Number of clicks tracked for this message
    /// </summary>
    [JsonPropertyName("click_count")]
    public required int ClickCount { get; init; }

    /// <summary>
    /// Number of opens tracked for this message
    /// </summary>
    [JsonPropertyName("open_count")]
    public required int OpenCount { get; init; }

    /// <summary>
    /// ID of the original message (for bounce messages)
    /// </summary>
    [JsonPropertyName("reference_message_id")]
    public required long? ReferenceMessageId { get; init; }

    /// <summary>
    /// Domain ID this message was sent from
    /// </summary>
    [JsonPropertyName("domain_id")]
    public required Guid DomainId { get; init; }

    /// <summary>
    /// Account ID this message belongs to
    /// </summary>
    [JsonPropertyName("account_id")]
    public required Guid AccountId { get; init; }

    /// <summary>
    /// The transactional template the message was sent from with <see href="https://ahasend.com/docs/api-reference/messages/create-template-message">Create Template Message</see>. Null for any other message, including SMTP mail, dashboard test sends and messages sent before this field was added. The template may have been deleted since.
    /// </summary>
    [JsonPropertyName("template_id")]
    public required Guid? TemplateId { get; init; }

    /// <summary>
    /// Original raw email content in RFC822 format. Omitted when message content is unavailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public string? Content { get; init; }

    /// <summary>
    /// Parsed message content. Omitted when message content is unavailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content_parsed")]
    public MessageContentParsedMessage? ContentParsed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Message? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && SentAt.ValueEquals(other.SentAt)
            && DeliveredAt.ValueEquals(other.DeliveredAt)
            && RetainUntil.ValueEquals(other.RetainUntil)
            && Direction.ValueEquals(other.Direction)
            && IsBounceNotification.ValueEquals(other.IsBounceNotification)
            && BounceClassification.ValueEquals(other.BounceClassification)
            && DeliveryAttempts.ValueEquals(other.DeliveryAttempts)
            && MessageId.ValueEquals(other.MessageId)
            && Id.ValueEquals(other.Id)
            && Subject.ValueEquals(other.Subject)
            && Tags.ValueEquals(other.Tags)
            && Sender.ValueEquals(other.Sender)
            && Recipient.ValueEquals(other.Recipient)
            && Status.ValueEquals(other.Status)
            && NumAttempts.ValueEquals(other.NumAttempts)
            && ClickCount.ValueEquals(other.ClickCount)
            && OpenCount.ValueEquals(other.OpenCount)
            && ReferenceMessageId.ValueEquals(other.ReferenceMessageId)
            && DomainId.ValueEquals(other.DomainId)
            && AccountId.ValueEquals(other.AccountId)
            && TemplateId.ValueEquals(other.TemplateId)
            && Content.ValueEquals(other.Content)
            && ContentParsed.ValueEquals(other.ContentParsed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(SentAt);
        hash.AddValue(DeliveredAt);
        hash.AddValue(RetainUntil);
        hash.AddValue(Direction);
        hash.AddValue(IsBounceNotification);
        hash.AddValue(BounceClassification);
        hash.AddValue(DeliveryAttempts);
        hash.AddValue(MessageId);
        hash.AddValue(Id);
        hash.AddValue(Subject);
        hash.AddValue(Tags);
        hash.AddValue(Sender);
        hash.AddValue(Recipient);
        hash.AddValue(Status);
        hash.AddValue(NumAttempts);
        hash.AddValue(ClickCount);
        hash.AddValue(OpenCount);
        hash.AddValue(ReferenceMessageId);
        hash.AddValue(DomainId);
        hash.AddValue(AccountId);
        hash.AddValue(TemplateId);
        hash.AddValue(Content);
        hash.AddValue(ContentParsed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
