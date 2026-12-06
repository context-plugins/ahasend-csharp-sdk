using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// A template's content. A key that does not apply to the template's
/// editor is left out, and so are <c>mjml</c>, <c>html</c> and <c>text</c> when they are
/// empty.
/// </summary>
public record TemplateContent
{
    /// <summary>
    /// The MJML source. Only for <c>advanced</c> templates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mjml")]
    public string? Mjml { get; init; }

    /// <summary>
    /// The HTML of an <c>html</c> template, or the HTML made from the design of a <c>simple</c> template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("html")]
    public string? Html { get; init; }

    /// <summary>
    /// The plain text version of the email.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    /// <summary>
    /// Whether the text was written rather than made from the HTML. A text made from the HTML is made again whenever the design changes.
    /// </summary>
    [JsonPropertyName("text_is_custom")]
    public required bool TextIsCustom { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
