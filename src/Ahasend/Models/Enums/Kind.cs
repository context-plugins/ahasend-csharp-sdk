using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// What kind of value to send for this variable.
/// <para>
/// - <c>value</c>: text or a number that appears in the email, such as a
///   first name.
/// - <c>condition</c>: used only to decide whether a part of the email is
///   shown, for example "show this section if <c>vip</c> is set". It never
///   appears in the email. To make it set, send a value that is not
///   empty, such as <c>true</c> or <c>"yes"</c>. To make it not set, leave it
///   out or send <c>""</c>, <c>false</c>, <c>0</c>, <c>null</c>, <c>[]</c> or <c>{}</c>. The strings
///   <c>"false"</c> and <c>"0"</c> are not empty, so they make it set. A rule
///   can also compare it, for example "show this section if <c>plan</c>
///   equals <c>gold</c>"; then send a value that meets the rule to show
///   the section.
/// - <c>list</c>: an array. A section of the email is repeated once for
///   each element, for example one row per product in an order.
///   <c>item_fields</c> names the fields each element should have.
/// </para>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Kind>))]
public sealed class Kind : OpenStringEnum<Kind>
{
    private Kind(string value) : base(value)
    {
    }

    public static readonly Kind ValueMember = new("value");

    public static readonly Kind Condition = new("condition");

    public static readonly Kind List = new("list");

    public TResult Match<TResult>(Func<TResult> onValueMember,
        Func<TResult> onCondition,
        Func<TResult> onList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ValueMember => onValueMember(),
            _ when this == Condition => onCondition(),
            _ when this == List => onList(),
            _ => otherwise(Value)
        };

    public void Match(Action onValueMember, Action onCondition, Action onList, Action<string> otherwise)
    {
        if (this == ValueMember) onValueMember();
        else if (this == Condition) onCondition();
        else if (this == List) onList();
        else otherwise(Value);
    }
}
