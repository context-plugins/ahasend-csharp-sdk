using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SendingTypeGetDomains>))]
public sealed class SendingTypeGetDomains : OpenStringEnum<SendingTypeGetDomains>
{
    private SendingTypeGetDomains(string value) : base(value)
    {
    }

    public static readonly SendingTypeGetDomains Transactional = new("transactional");

    public static readonly SendingTypeGetDomains Marketing = new("marketing");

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
