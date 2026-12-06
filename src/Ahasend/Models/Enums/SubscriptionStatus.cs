using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// Per-list consent, independent of the contact's account-wide
/// <c>unsubscribed</c> flag. <c>complained</c> is the mailbox provider's verdict
/// and is never writable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SubscriptionStatus>))]
public sealed class SubscriptionStatus : OpenStringEnum<SubscriptionStatus>
{
    private SubscriptionStatus(string value) : base(value)
    {
    }

    public static readonly SubscriptionStatus Unconfirmed = new("unconfirmed");

    public static readonly SubscriptionStatus Confirmed = new("confirmed");

    public static readonly SubscriptionStatus Unsubscribed = new("unsubscribed");

    public static readonly SubscriptionStatus Complained = new("complained");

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
