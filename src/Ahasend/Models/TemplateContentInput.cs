using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Ahasend.Models;

/// <summary>
/// The content of a template write. It holds at most one of <c>mjml</c> and
/// <c>html</c>, and at least one of <c>mjml</c>, <c>html</c> and <c>text</c>. The <c>content</c>
/// of an <c>advanced</c> or <c>html</c> draft, or of the Template when it has no
/// draft, can be sent back as it is: an <c>mjml</c> or <c>html</c> equal to the
/// current one is held to the size limit but not compiled again or held
/// to the HTML checks, and keeps the stored HTML. While a draft exists,
/// the Template's <c>content</c> is the published copy's, and sending it back
/// replaces the draft's design. Leave <c>content</c> out of a write that does
/// not change it. For a <c>simple</c> template, send back only <c>text</c>: its
/// <c>html</c> can be changed only in the dashboard.
/// <para>
/// The text follows these rules:
/// - Beside a new <c>mjml</c> or <c>html</c>, a missing <c>text</c> keeps the draft's
///   text when it is custom, and that text must still render, as a sent
///   text must; otherwise, and on a create, it makes the text from the
///   new HTML. A null <c>text</c> makes the text from the new
///   HTML, and so does a <c>text</c> equal to a text made from an earlier
///   HTML: the draft's made text, or the published copy's made text when
///   the draft does not hold that text as custom. A read <c>content</c> can
///   so be sent back with a changed design. Any other <c>text</c> is stored
///   as made when it equals the text made from the new HTML, and as
///   custom otherwise. To keep a made text beside a new design, send the
///   design first and the text in a second request.
/// - Otherwise a <c>text</c> equal to the draft's custom text keeps it; one
///   equal to the text made from the draft's HTML is stored as made; any
///   other is stored as custom. A null <c>text</c> makes the text again from
///   the draft's HTML, and is refused when there is no HTML.
/// </para>
/// <para>
/// Line ends written as CRLF are stored as LF, and a blank text is
/// refused. <c>mjml</c>, <c>html</c> and a custom <c>text</c> each have a size limit.
/// </para>
/// </summary>
public record TemplateContentInput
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
