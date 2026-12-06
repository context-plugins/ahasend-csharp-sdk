using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Outcome>))]
public sealed class Outcome : OpenStringEnum<Outcome>
{
    private Outcome(string value) : base(value)
    {
    }

    public static readonly Outcome Created = new("created");

    public static readonly Outcome Updated = new("updated");

    public static readonly Outcome Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onUpdated,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Updated => onUpdated(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated, Action onUpdated, Action onFailed, Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Updated) onUpdated();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
