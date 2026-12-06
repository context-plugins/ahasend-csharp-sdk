using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>sender_missing</c>: the campaign has no complete sender, or its domain was deleted.</description></item>
///   <item><description><c>lists_missing</c>: the campaign has no list that still exists.</description></item>
///   <item><description><c>subject_missing</c>: the campaign has no subject.</description></item>
///   <item><description><c>preheader_missing</c>: the campaign has no preview text.</description></item>
///   <item><description><c>design_missing</c>: the campaign has no design, or its design has no HTML.</description></item>
///   <item><description><c>text_broken</c>: the subject, the preview text or the design holds template syntax that cannot be rendered, so every message would fail.</description></item>
///   <item><description><c>text_unchecked</c>: the subject, the preview text and the design could not be checked right now. Nothing is wrong with them that is known; try again in a moment. Under load it can come and go between reads.</description></item>
///   <item><description><c>unsubscribe_link_missing</c>: the HTML does not use <c>{{ unsubscribe_url }}</c>, with or without filters.</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code SenderMissing = new("sender_missing");

    public static readonly Code ListsMissing = new("lists_missing");

    public static readonly Code SubjectMissing = new("subject_missing");

    public static readonly Code PreheaderMissing = new("preheader_missing");

    public static readonly Code DesignMissing = new("design_missing");

    public static readonly Code TextBroken = new("text_broken");

    public static readonly Code TextUnchecked = new("text_unchecked");

    public static readonly Code UnsubscribeLinkMissing = new("unsubscribe_link_missing");

    public TResult Match<TResult>(Func<TResult> onSenderMissing,
        Func<TResult> onListsMissing,
        Func<TResult> onSubjectMissing,
        Func<TResult> onPreheaderMissing,
        Func<TResult> onDesignMissing,
        Func<TResult> onTextBroken,
        Func<TResult> onTextUnchecked,
        Func<TResult> onUnsubscribeLinkMissing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SenderMissing => onSenderMissing(),
            _ when this == ListsMissing => onListsMissing(),
            _ when this == SubjectMissing => onSubjectMissing(),
            _ when this == PreheaderMissing => onPreheaderMissing(),
            _ when this == DesignMissing => onDesignMissing(),
            _ when this == TextBroken => onTextBroken(),
            _ when this == TextUnchecked => onTextUnchecked(),
            _ when this == UnsubscribeLinkMissing => onUnsubscribeLinkMissing(),
            _ => otherwise(Value)
        };

    public void Match(Action onSenderMissing,
        Action onListsMissing,
        Action onSubjectMissing,
        Action onPreheaderMissing,
        Action onDesignMissing,
        Action onTextBroken,
        Action onTextUnchecked,
        Action onUnsubscribeLinkMissing,
        Action<string> otherwise)
    {
        if (this == SenderMissing) onSenderMissing();
        else if (this == ListsMissing) onListsMissing();
        else if (this == SubjectMissing) onSubjectMissing();
        else if (this == PreheaderMissing) onPreheaderMissing();
        else if (this == DesignMissing) onDesignMissing();
        else if (this == TextBroken) onTextBroken();
        else if (this == TextUnchecked) onTextUnchecked();
        else if (this == UnsubscribeLinkMissing) onUnsubscribeLinkMissing();
        else otherwise(Value);
    }
}
