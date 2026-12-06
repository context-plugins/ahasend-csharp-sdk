using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// Null and omission are one case and name no status. <c>complained</c> is
/// the mailbox provider's verdict rather than the caller's and is
/// rejected with 400.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SubscriptionStatusUpsertListContactRequest>))]
public sealed class SubscriptionStatusUpsertListContactRequest : OpenStringEnum<SubscriptionStatusUpsertListContactRequest>
{
    private SubscriptionStatusUpsertListContactRequest(string value) : base(value)
    {
    }

    public static readonly SubscriptionStatusUpsertListContactRequest Confirmed = new("confirmed");

    public static readonly SubscriptionStatusUpsertListContactRequest Unconfirmed = new("unconfirmed");

    public static readonly SubscriptionStatusUpsertListContactRequest Unsubscribed = new("unsubscribed");

    public TResult Match<TResult>(Func<TResult> onConfirmed,
        Func<TResult> onUnconfirmed,
        Func<TResult> onUnsubscribed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Confirmed => onConfirmed(),
            _ when this == Unconfirmed => onUnconfirmed(),
            _ when this == Unsubscribed => onUnsubscribed(),
            _ => otherwise(Value)
        };

    public void Match(Action onConfirmed, Action onUnconfirmed, Action onUnsubscribed, Action<string> otherwise)
    {
        if (this == Confirmed) onConfirmed();
        else if (this == Unconfirmed) onUnconfirmed();
        else if (this == Unsubscribed) onUnsubscribed();
        else otherwise(Value);
    }
}
