using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// Webhook scope. Omit or send null to keep the current scope.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScopeUpdateWebhookRequest>))]
public sealed class ScopeUpdateWebhookRequest : OpenStringEnum<ScopeUpdateWebhookRequest>
{
    private ScopeUpdateWebhookRequest(string value) : base(value)
    {
    }

    public static readonly ScopeUpdateWebhookRequest Global = new("global");

    public static readonly ScopeUpdateWebhookRequest Scoped = new("scoped");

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
