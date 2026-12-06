using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Ahasend.Models;

/// <summary>
/// The content, by the rules of <c>TemplateContentInput</c>. A campaign template has no draft, so where those rules name the draft, they mean the campaign template itself. For a <c>simple</c> campaign template, send only <c>text</c>.
/// </summary>
public record TemplateContentInputUpdateCampaignTemplateRequest
{
    /// <summary>
    /// The MJML source. Only for <c>advanced</c> templates. It is compiled in
    /// strict mode, and every problem strict validation finds is refused
    /// with its line. Images must use full <c>https://</c> URLs: the API cannot
    /// upload files.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mjml")]
    [MinLength(1)]
    public string? Mjml { get; init; }

    /// <summary>
    /// The HTML. Only for <c>html</c> templates; the HTML of a <c>simple</c>
    /// template can be changed only in the dashboard. Images and
    /// stylesheets must use full <c>https://</c> URLs: the API cannot upload
    /// files.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("html")]
    [MinLength(1)]
    public string? Html { get; init; }

    /// <summary>
    /// The plain text version. Null makes it from the HTML.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    /// <summary>
    /// Accepted so a read <c>content</c> can be sent back, and ignored. The text rules decide it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text_is_custom")]
    public bool? TextIsCustom { get; init; }
}
