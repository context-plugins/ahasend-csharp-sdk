using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// A template's draft: the changes saved in the dashboard or through the
/// API that are not published yet. Sends use the published copy until the
/// draft is published.
/// </summary>
public record TemplateDraft
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "template_draft";

    /// <summary>
    /// The template the draft belongs to
    /// </summary>
    [JsonPropertyName("template_id")]
    public required Guid TemplateId { get; init; }

    /// <summary>
    /// When the draft last changed
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The draft's subject
    /// </summary>
    [JsonPropertyName("subject")]
    public required string Subject
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The draft's preview text
    /// </summary>
    [JsonPropertyName("preheader")]
    public required string Preheader
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Every variable the draft uses, as a send would require them once the draft is published
    /// </summary>
    [JsonPropertyName("variables")]
    public required IReadOnlyList<TemplateVariable> Variables
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The draft's default sender. Null when it has none.
    /// </summary>
    [JsonPropertyName("from")]
    public required Address? From { get; init; }

    /// <summary>
    /// The draft's default reply-to address. Null when it has none. Its <c>name</c> is always empty.
    /// </summary>
    [JsonPropertyName("reply_to")]
    public required Address? ReplyTo { get; init; }

    /// <summary>
    /// The draft's content. Null when the draft has no body.
    /// </summary>
    [JsonPropertyName("content")]
    public required TemplateContent? Content { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TemplateDraft? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && TemplateId.ValueEquals(other.TemplateId)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Subject.ValueEquals(other.Subject)
            && Preheader.ValueEquals(other.Preheader)
            && Variables.ValueEquals(other.Variables)
            && From.ValueEquals(other.From)
            && ReplyTo.ValueEquals(other.ReplyTo)
            && Content.ValueEquals(other.Content)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(TemplateId);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Subject);
        hash.AddValue(Preheader);
        hash.AddValue(Variables);
        hash.AddValue(From);
        hash.AddValue(ReplyTo);
        hash.AddValue(Content);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
