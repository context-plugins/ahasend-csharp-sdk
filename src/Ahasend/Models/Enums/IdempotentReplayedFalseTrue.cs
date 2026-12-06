using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IdempotentReplayedFalseTrue>))]
public sealed class IdempotentReplayedFalseTrue : OpenStringEnum<IdempotentReplayedFalseTrue>
{
    private IdempotentReplayedFalseTrue(string value) : base(value)
    {
    }

    public static readonly IdempotentReplayedFalseTrue True = new("true");

    public static readonly IdempotentReplayedFalseTrue False = new("false");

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
