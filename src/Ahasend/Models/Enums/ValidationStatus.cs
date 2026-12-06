using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ValidationStatus>))]
public sealed class ValidationStatus : OpenStringEnum<ValidationStatus>
{
    private ValidationStatus(string value) : base(value)
    {
    }

    public static readonly ValidationStatus Unvalidated = new("unvalidated");

    public static readonly ValidationStatus Valid = new("valid");

    public static readonly ValidationStatus Invalid = new("invalid");

    public static readonly ValidationStatus Risky = new("risky");

    public static readonly ValidationStatus Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onUnvalidated,
        Func<TResult> onValid,
        Func<TResult> onInvalid,
        Func<TResult> onRisky,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unvalidated => onUnvalidated(),
            _ when this == Valid => onValid(),
            _ when this == Invalid => onInvalid(),
            _ when this == Risky => onRisky(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnvalidated,
        Action onValid,
        Action onInvalid,
        Action onRisky,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Unvalidated) onUnvalidated();
        else if (this == Valid) onValid();
        else if (this == Invalid) onInvalid();
        else if (this == Risky) onRisky();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
