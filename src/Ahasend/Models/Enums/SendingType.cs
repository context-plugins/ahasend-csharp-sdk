using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// The type of email that you send from the domain. Omit to leave the current value unchanged. Null and empty values are refused. A change applies to new messages in a maximum of five minutes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SendingType>))]
public sealed class SendingType : OpenStringEnum<SendingType>
{
    private SendingType(string value) : base(value)
    {
    }

    public static readonly SendingType Transactional = new("transactional");

    public static readonly SendingType Marketing = new("marketing");

    public TResult Match<TResult>(Func<TResult> onTransactional,
        Func<TResult> onMarketing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Transactional => onTransactional(),
            _ when this == Marketing => onMarketing(),
            _ => otherwise(Value)
        };

    public void Match(Action onTransactional, Action onMarketing, Action<string> otherwise)
    {
        if (this == Transactional) onTransactional();
        else if (this == Marketing) onMarketing();
        else otherwise(Value);
    }
}
