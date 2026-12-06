using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// The result of the sandbox send
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SandboxResult>))]
public sealed class SandboxResult : OpenStringEnum<SandboxResult>
{
    private SandboxResult(string value) : base(value)
    {
    }

    public static readonly SandboxResult Deliver = new("deliver");

    public static readonly SandboxResult Bounce = new("bounce");

    public static readonly SandboxResult Defer = new("defer");

    public static readonly SandboxResult Fail = new("fail");

    public static readonly SandboxResult Suppress = new("suppress");

    public TResult Match<TResult>(Func<TResult> onDeliver,
        Func<TResult> onBounce,
        Func<TResult> onDefer,
        Func<TResult> onFail,
        Func<TResult> onSuppress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Deliver => onDeliver(),
            _ when this == Bounce => onBounce(),
            _ when this == Defer => onDefer(),
            _ when this == Fail => onFail(),
            _ when this == Suppress => onSuppress(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeliver,
        Action onBounce,
        Action onDefer,
        Action onFail,
        Action onSuppress,
        Action<string> otherwise)
    {
        if (this == Deliver) onDeliver();
        else if (this == Bounce) onBounce();
        else if (this == Defer) onDefer();
        else if (this == Fail) onFail();
        else if (this == Suppress) onSuppress();
        else otherwise(Value);
    }
}
