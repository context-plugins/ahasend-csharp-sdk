using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// The type of email that you send from the domain. The sending type affects your deliverability. Marketing email from a transactional domain can get your account paused.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SendingTypeDomain>))]
public sealed class SendingTypeDomain : OpenStringEnum<SendingTypeDomain>
{
    private SendingTypeDomain(string value) : base(value)
    {
    }

    public static readonly SendingTypeDomain Transactional = new("transactional");

    public static readonly SendingTypeDomain Marketing = new("marketing");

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
