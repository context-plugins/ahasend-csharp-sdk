using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IdempotentReplayedCreateSuppression>))]
public sealed class IdempotentReplayedCreateSuppression : OpenStringEnum<IdempotentReplayedCreateSuppression>
{
    private IdempotentReplayedCreateSuppression(string value) : base(value)
    {
    }

    public static readonly IdempotentReplayedCreateSuppression True = new("true");

    public static readonly IdempotentReplayedCreateSuppression False = new("false");

    public TResult Match<TResult>(Func<TResult> onTrue, Func<TResult> onFalse, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == True => onTrue(),
            _ when this == False => onFalse(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrue, Action onFalse, Action<string> otherwise)
    {
        if (this == True) onTrue();
        else if (this == False) onFalse();
        else otherwise(Value);
    }
}
