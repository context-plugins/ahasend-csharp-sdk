using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// Current sub-account status
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAhaSendApiV2SubAccountsApi>))]
public sealed class StatusAhaSendApiV2SubAccountsApi : OpenStringEnum<StatusAhaSendApiV2SubAccountsApi>
{
    private StatusAhaSendApiV2SubAccountsApi(string value) : base(value)
    {
    }

    public static readonly StatusAhaSendApiV2SubAccountsApi Active = new("active");

    public static readonly StatusAhaSendApiV2SubAccountsApi Suspended = new("suspended");

    public static readonly StatusAhaSendApiV2SubAccountsApi ParentSuspended = new("parent-suspended");

    public static readonly StatusAhaSendApiV2SubAccountsApi Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onSuspended,
        Func<TResult> onParentSuspended,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Suspended => onSuspended(),
            _ when this == ParentSuspended => onParentSuspended(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onSuspended,
        Action onParentSuspended,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Suspended) onSuspended();
        else if (this == ParentSuspended) onParentSuspended();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
