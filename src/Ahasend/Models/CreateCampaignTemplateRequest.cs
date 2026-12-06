using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

/// <summary>
/// A new campaign template.
/// </summary>
public record CreateCampaignTemplateRequest
{
    /// <summary>
    /// Campaign template name. Spaces around it are dropped.
    /// </summary>
    [JsonPropertyName("name")]
    [StringLength(255, MinimumLength = 1)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Required when <c>content</c> holds neither <c>mjml</c> nor <c>html</c>. <c>content.mjml</c> means <c>advanced</c> and <c>content.html</c> means <c>html</c>; an <c>editor</c> that disagrees with the content is refused.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("editor")]
    public TemplateEditorCreateCampaignTemplateRequest? Editor { get; init; }

    /// <summary>
    /// The content, by the rules of <c>TemplateContentInput</c>. A campaign template has no draft, so where those rules name the draft, they mean the campaign template itself.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public TemplateContentInputCreateCampaignTemplateRequest? Content { get; init; }
}
