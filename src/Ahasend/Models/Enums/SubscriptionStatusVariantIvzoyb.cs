using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SubscriptionStatusVariantIvzoyb>))]
public sealed class SubscriptionStatusVariantIvzoyb : OpenStringEnum<SubscriptionStatusVariantIvzoyb>
{
    private SubscriptionStatusVariantIvzoyb(string value) : base(value)
    {
    }

    public static readonly SubscriptionStatusVariantIvzoyb Unconfirmed = new("unconfirmed");

    public static readonly SubscriptionStatusVariantIvzoyb Confirmed = new("confirmed");

    public static readonly SubscriptionStatusVariantIvzoyb Unsubscribed = new("unsubscribed");

    public static readonly SubscriptionStatusVariantIvzoyb Complained = new("complained");

    public TResult Match<TResult>(Func<TResult> onUnconfirmed,
        Func<TResult> onConfirmed,
        Func<TResult> onUnsubscribed,
        Func<TResult> onComplained,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unconfirmed => onUnconfirmed(),
            _ when this == Confirmed => onConfirmed(),
            _ when this == Unsubscribed => onUnsubscribed(),
            _ when this == Complained => onComplained(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnconfirmed,
        Action onConfirmed,
        Action onUnsubscribed,
        Action onComplained,
        Action<string> otherwise)
    {
        if (this == Unconfirmed) onUnconfirmed();
        else if (this == Confirmed) onConfirmed();
        else if (this == Unsubscribed) onUnsubscribed();
        else if (this == Complained) onComplained();
        else otherwise(Value);
    }
}
