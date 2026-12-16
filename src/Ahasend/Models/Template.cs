using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record Template
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "template";

    /// <summary>
    /// Pass as <c>template_id</c> to <see href="https://ahasend.com/docs/api-reference/messages/create-template-message">Create Template Message</see> to send this template
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// When the template was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the template's name or published content last changed
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Template name, as it appears in the dashboard
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The published subject, set on the template page. Empty until one is published, and overridden by a send that names its own <c>subject</c>.
    /// </summary>
    [JsonPropertyName("subject")]
    public required string Subject
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The published preview text, injected into the delivered HTML when it is set
    /// </summary>
    [JsonPropertyName("preheader")]
    public required string Preheader
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Every variable the design uses. A send of this template takes the
    /// values only from each recipient's <c>substitutions</c>. Every recipient
    /// must give a value for each required variable; if one does not, the
    /// request is rejected and no message is sent. Each variable's <c>kind</c>
    /// says what shape of value to send.
    /// </summary>
    [JsonPropertyName("variables")]
    public required IReadOnlyList<TemplateVariable> Variables
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The default sender, used by a send that names no <c>from</c>. Null when the template has none, and then every send must name one.
    /// </summary>
    [JsonPropertyName("from")]
    public required Address? From { get; init; }

    /// <summary>
    /// The default reply-to address, used by a send that sets no reply-to, also one that names its own <c>from</c>. Null when the template has none. It has the shape of a send request's <c>reply_to</c>; its <c>name</c> is always empty.
    /// </summary>
    [JsonPropertyName("reply_to")]
    public required Address? ReplyTo { get; init; }

    /// <summary>
    /// The editor the template is designed with. It never changes after the
    /// template is created.
    /// <para>
    /// - <c>advanced</c>: designed in MJML, with the dashboard's advanced editor.
    /// - <c>simple</c>: designed with the dashboard's simple editor. Its HTML is
    ///   made from the design and can be read but not changed through the API.
    /// - <c>html</c>: an HTML template, uploaded or written by hand.
    /// </para>
    /// </summary>
    [JsonPropertyName("editor")]
    public required TemplateEditor Editor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether the template has a draft, changes saved in the dashboard or through the API that are not published yet. Get Template Draft returns it.
    /// </summary>
    [JsonPropertyName("has_draft")]
    public required bool HasDraft { get; init; }

    /// <summary>
    /// The published content. Null when the published copy has no body, as for a template that was never published. List Templates leaves this field out; every other operation that returns a Template sets it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public TemplateContent? Content { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Template? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Id.ValueEquals(other.Id)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Name.ValueEquals(other.Name)
            && Subject.ValueEquals(other.Subject)
            && Preheader.ValueEquals(other.Preheader)
            && Variables.ValueEquals(other.Variables)
            && From.ValueEquals(other.From)
            && ReplyTo.ValueEquals(other.ReplyTo)
            && Editor.ValueEquals(other.Editor)
            && HasDraft.ValueEquals(other.HasDraft)
            && Content.ValueEquals(other.Content)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Id);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Name);
        hash.AddValue(Subject);
        hash.AddValue(Preheader);
        hash.AddValue(Variables);
        hash.AddValue(From);
        hash.AddValue(ReplyTo);
        hash.AddValue(Editor);
        hash.AddValue(HasDraft);
        hash.AddValue(Content);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
