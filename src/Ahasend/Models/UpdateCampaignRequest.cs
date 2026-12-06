using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

/// <summary>
/// Changes to a draft campaign. A field left out is neither changed nor
/// checked. The design's editor never changes.
/// </summary>
public record UpdateCampaignRequest
{
    /// <summary>
    /// Campaign name. Spaces around it are dropped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [StringLength(255, MinimumLength = 1)]
    public string? Name { get; init; }

    /// <summary>
    /// The subject line, cleaned as on create. Null clears it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subject")]
    public string? Subject { get; init; }

    /// <summary>
    /// The preview text, cleaned as on create. Null clears it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preheader")]
    public string? Preheader { get; init; }

    /// <summary>
    /// The sender, as on create. Null clears the sender; <c>reply_to</c> stays as it is.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("from")]
    public TemplateAddressInput? From { get; init; }

    /// <summary>
    /// The reply-to address, as on create. Null clears it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reply_to")]
    [Format(FormatKind.Email)]
    public string? ReplyTo { get; init; }

    /// <summary>
    /// The lists to send to, which replace the campaign's lists, as on create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("list_ids")]
    [MinLength(1)]
    [MaxLength(50)]
    public IReadOnlyList<Guid>? ListIds { get; init; }

    /// <summary>
    /// The content of the design, by the rules of <c>TemplateContentInput</c>, in the design's editor. For a <c>simple</c> design, send only <c>text</c>. A campaign with no design yet needs <c>mjml</c> or <c>html</c>, which sets its editor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public TemplateContentInputUpdateCampaignRequest? Content { get; init; }

    public virtual bool Equals(UpdateCampaignRequest? other)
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
            && Content.ValueEquals(other.Content);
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
        hash.AddValue(Content);

        return hash.ToHashCode();
    }
}
