using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IdempotentReplayed>))]
public sealed class IdempotentReplayed : OpenStringEnum<IdempotentReplayed>
{
    private IdempotentReplayed(string value) : base(value)
    {
    }

    public static readonly IdempotentReplayed True = new("true");

    public TResult Match<TResult>(Func<TResult> onTrue, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == True => onTrue(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrue, Action<string> otherwise)
    {
        if (this == True) onTrue();
        else otherwise(Value);
    }
}
