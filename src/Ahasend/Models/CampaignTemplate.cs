using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

/// <summary>
/// A design a campaign copies when it is made from it. A campaign template has no draft, no versions, no subject and no sender; the campaign owns its subject and sender.
/// </summary>
public record CampaignTemplate
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "campaign_template";

    /// <summary>
    /// Campaign template ID
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// When the campaign template was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the campaign template last changed
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Campaign template name, as it appears in the dashboard
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The content. Null when the campaign template has neither HTML nor text, as for one created without content. A campaign can be made from the campaign template only once it has HTML. List Campaign Templates leaves this field out; every other operation that returns a CampaignTemplate sets it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public TemplateContent? Content { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
