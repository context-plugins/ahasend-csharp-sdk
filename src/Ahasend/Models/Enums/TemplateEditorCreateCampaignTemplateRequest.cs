using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// Required when <c>content</c> holds neither <c>mjml</c> nor <c>html</c>. <c>content.mjml</c> means <c>advanced</c> and <c>content.html</c> means <c>html</c>; an <c>editor</c> that disagrees with the content is refused.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TemplateEditorCreateCampaignTemplateRequest>))]
public sealed class TemplateEditorCreateCampaignTemplateRequest : OpenStringEnum<TemplateEditorCreateCampaignTemplateRequest>
{
    private TemplateEditorCreateCampaignTemplateRequest(string value) : base(value)
    {
    }

    public static readonly TemplateEditorCreateCampaignTemplateRequest Advanced = new("advanced");

    public static readonly TemplateEditorCreateCampaignTemplateRequest Simple = new("simple");

    public static readonly TemplateEditorCreateCampaignTemplateRequest Html = new("html");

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
