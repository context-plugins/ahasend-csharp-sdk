using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IdempotentReplayedBatchUpsertContacts>))]
public sealed class IdempotentReplayedBatchUpsertContacts : OpenStringEnum<IdempotentReplayedBatchUpsertContacts>
{
    private IdempotentReplayedBatchUpsertContacts(string value) : base(value)
    {
    }

    public static readonly IdempotentReplayedBatchUpsertContacts False = new("false");

    public TResult Match<TResult>(Func<TResult> onFalse, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == False => onFalse(),
            _ => otherwise(Value)
        };

    public void Match(Action onFalse, Action<string> otherwise)
    {
        if (this == False) onFalse();
        else otherwise(Value);
    }
}
