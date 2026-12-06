using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// Credential scope - "global" or "scoped"
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Scope>))]
public sealed class Scope : OpenStringEnum<Scope>
{
    private Scope(string value) : base(value)
    {
    }

    public static readonly Scope Global = new("global");

    public static readonly Scope Scoped = new("scoped");

    public TResult Match<TResult>(Func<TResult> onGlobal, Func<TResult> onScoped, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Global => onGlobal(),
            _ when this == Scoped => onScoped(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobal, Action onScoped, Action<string> otherwise)
    {
        if (this == Global) onGlobal();
        else if (this == Scoped) onScoped();
        else otherwise(Value);
    }
}
