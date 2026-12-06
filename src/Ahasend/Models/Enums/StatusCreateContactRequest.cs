using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// Defaults to <c>enabled</c> when omitted or null
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCreateContactRequest>))]
public sealed class StatusCreateContactRequest : OpenStringEnum<StatusCreateContactRequest>
{
    private StatusCreateContactRequest(string value) : base(value)
    {
    }

    public static readonly StatusCreateContactRequest Enabled = new("enabled");

    public static readonly StatusCreateContactRequest Disabled = new("disabled");

    public static readonly StatusCreateContactRequest Blocked = new("blocked");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onBlocked,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == Blocked => onBlocked(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action onBlocked, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == Blocked) onBlocked();
        else otherwise(Value);
    }
}
