using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// The type of email that you send from the domain. Omit to create a transactional domain. Null and empty values are refused.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SendingTypeCreateDomainRequest>))]
public sealed class SendingTypeCreateDomainRequest : OpenStringEnum<SendingTypeCreateDomainRequest>
{
    private SendingTypeCreateDomainRequest(string value) : base(value)
    {
    }

    public static readonly SendingTypeCreateDomainRequest Transactional = new("transactional");

    public static readonly SendingTypeCreateDomainRequest Marketing = new("marketing");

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
