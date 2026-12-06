using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// Webhook scope
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScopeAhaSendApiV2WebhooksApi>))]
public sealed class ScopeAhaSendApiV2WebhooksApi : OpenStringEnum<ScopeAhaSendApiV2WebhooksApi>
{
    private ScopeAhaSendApiV2WebhooksApi(string value) : base(value)
    {
    }

    public static readonly ScopeAhaSendApiV2WebhooksApi Global = new("global");

    public static readonly ScopeAhaSendApiV2WebhooksApi Scoped = new("scoped");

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
