using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Ahasend.Models;

/// <summary>
/// Changes to a campaign template. A field left out is not changed or checked. The editor never changes.
/// </summary>
public record UpdateCampaignTemplateRequest
{
    /// <summary>
    /// Campaign template name. Spaces around it are dropped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [StringLength(255, MinimumLength = 1)]
    public string? Name { get; init; }

    /// <summary>
    /// The content, by the rules of <c>TemplateContentInput</c>. A campaign template has no draft, so where those rules name the draft, they mean the campaign template itself. For a <c>simple</c> campaign template, send only <c>text</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public TemplateContentInputUpdateCampaignTemplateRequest? Content { get; init; }
}
