using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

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
[JsonConverter(typeof(StringEnumConverter<TemplateEditor>))]
public sealed class TemplateEditor : OpenStringEnum<TemplateEditor>
{
    private TemplateEditor(string value) : base(value)
    {
    }

    public static readonly TemplateEditor Advanced = new("advanced");

    public static readonly TemplateEditor Simple = new("simple");

    public static readonly TemplateEditor Html = new("html");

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
