using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Ahasend.Models;

/// <summary>
/// The content of the design, by the rules of <c>TemplateContentInput</c>, in the design's editor. For a <c>simple</c> design, send only <c>text</c>. A campaign with no design yet needs <c>mjml</c> or <c>html</c>, which sets its editor.
/// </summary>
public record TemplateContentInputUpdateCampaignRequest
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
