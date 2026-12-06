using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Ahasend.Models;

/// <summary>
/// Changes to a template. A field left out is not changed or checked,
/// apart from a custom text kept beside a new design.
/// Every field but <c>name</c> goes to the draft, as a dashboard save does,
/// and a draft equal to the published copy is not kept. The draft is
/// shared with the dashboard: <c>publish: true</c>, like Publish Template,
/// publishes the whole draft, including changes made in the dashboard.
/// <c>name</c> changes at once, as the last step. The editor never changes.
/// </summary>
public record UpdateTemplateRequest
{
    /// <summary>
    /// Template name. Spaces around it are dropped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [StringLength(255, MinimumLength = 1)]
    public string? Name { get; init; }

    /// <summary>
    /// The subject. Null or an empty string clears it. Line breaks become spaces and spaces around it are dropped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subject")]
    [MaxLength(998)]
    public string? Subject { get; init; }

    /// <summary>
    /// The preview text. Null or an empty string clears it. Line breaks become spaces and spaces around it are dropped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preheader")]
    [MaxLength(500)]
    public string? Preheader { get; init; }

    /// <summary>
    /// The default sender. It replaces the address and the name together, so a missing <c>name</c> clears the name; the reply-to is kept. Null clears the sender and the reply-to. <c>email</c> must be on a domain of this account with valid DNS records that is not paused.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("from")]
    public TemplateAddressInput? From { get; init; }

    /// <summary>
    /// The default reply-to address. Null clears it. It needs a sender, and its <c>name</c> must be empty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reply_to")]
    public TemplateAddressInput? ReplyTo { get; init; }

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
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public TemplateContentInput? Content { get; init; }

    /// <summary>
    /// Publish the draft once it is written. With only <c>publish: true</c>, the request publishes the draft.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publish")]
    public bool? Publish { get; init; } = false;
}
