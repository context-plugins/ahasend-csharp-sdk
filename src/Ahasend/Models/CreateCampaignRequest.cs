using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

/// <summary>
/// A new draft campaign. Every field but <c>name</c> can be set later with
/// Update Campaign. The design comes from at most one source: an
/// <c>editor</c>, <c>content</c>, both, or a <c>template_id</c>. With none of them the
/// campaign has no design yet.
/// </summary>
public record CreateCampaignRequest
{
    /// <summary>
    /// Campaign name. Spaces around it are dropped.
    /// </summary>
    [JsonPropertyName("name")]
    [StringLength(255, MinimumLength = 1)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The subject line. Line breaks become spaces and spaces around it are dropped; an empty subject is no subject.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subject")]
    public string? Subject { get; init; }

    /// <summary>
    /// The preview text, cleaned as <c>subject</c> is.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preheader")]
    public string? Preheader { get; init; }

    /// <summary>
    /// The sender. <c>email</c> must be on a domain of this account with valid DNS. A paused domain is accepted here and refused when the campaign is sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("from")]
    public TemplateAddressInput? From { get; init; }

    /// <summary>
    /// The reply-to address, an address only, without a display name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reply_to")]
    [Format(FormatKind.Email)]
    public string? ReplyTo { get; init; }

    /// <summary>
    /// The lists to send to, in order. A list named twice counts once. Each must be a list of this account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("list_ids")]
    [MinLength(1)]
    [MaxLength(50)]
    public IReadOnlyList<Guid>? ListIds { get; init; }

    /// <summary>
    /// The editor of the design. Without <c>content</c> the campaign gets an empty design of this editor, which the dashboard's editor opens. With <c>content</c>, it is required when the content holds neither <c>mjml</c> nor <c>html</c>, and must agree with it otherwise. Not accepted with <c>template_id</c>, whose editor the design keeps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("editor")]
    public TemplateEditorCreateCampaignRequest? Editor { get; init; }

    /// <summary>
    /// The content of the design, by the rules of <c>TemplateContentInput</c>. A campaign has no draft, so where those rules name the draft, they mean the campaign's design. Not accepted with <c>template_id</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public TemplateContentInputCreateCampaignRequest? Content { get; init; }

    /// <summary>
    /// A campaign template whose design the campaign copies. The copy is the campaign's own; later changes to the template do not reach it. A campaign template with no HTML is refused.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("template_id")]
    public Guid? TemplateId { get; init; }

    public virtual bool Equals(CreateCampaignRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Subject.ValueEquals(other.Subject)
            && Preheader.ValueEquals(other.Preheader)
            && From.ValueEquals(other.From)
            && ReplyTo.ValueEquals(other.ReplyTo)
            && ListIds.ValueEquals(other.ListIds)
            && Editor.ValueEquals(other.Editor)
            && Content.ValueEquals(other.Content)
            && TemplateId.ValueEquals(other.TemplateId);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Subject);
        hash.AddValue(Preheader);
        hash.AddValue(From);
        hash.AddValue(ReplyTo);
        hash.AddValue(ListIds);
        hash.AddValue(Editor);
        hash.AddValue(Content);
        hash.AddValue(TemplateId);

        return hash.ToHashCode();
    }
}
