using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// The editor of the design. Without <c>content</c> the campaign gets an empty design of this editor, which the dashboard's editor opens. With <c>content</c>, it is required when the content holds neither <c>mjml</c> nor <c>html</c>, and must agree with it otherwise. Not accepted with <c>template_id</c>, whose editor the design keeps.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TemplateEditorCreateCampaignRequest>))]
public sealed class TemplateEditorCreateCampaignRequest : OpenStringEnum<TemplateEditorCreateCampaignRequest>
{
    private TemplateEditorCreateCampaignRequest(string value) : base(value)
    {
    }

    public static readonly TemplateEditorCreateCampaignRequest Advanced = new("advanced");

    public static readonly TemplateEditorCreateCampaignRequest Simple = new("simple");

    public static readonly TemplateEditorCreateCampaignRequest Html = new("html");

    public TResult Match<TResult>(Func<TResult> onAdvanced,
        Func<TResult> onSimple,
        Func<TResult> onHtml,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Advanced => onAdvanced(),
            _ when this == Simple => onSimple(),
            _ when this == Html => onHtml(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdvanced, Action onSimple, Action onHtml, Action<string> otherwise)
    {
        if (this == Advanced) onAdvanced();
        else if (this == Simple) onSimple();
        else if (this == Html) onHtml();
        else otherwise(Value);
    }
}
