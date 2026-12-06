using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// Role to assign to the user
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoleAddMemberRequest>))]
public sealed class RoleAddMemberRequest : OpenStringEnum<RoleAddMemberRequest>
{
    private RoleAddMemberRequest(string value) : base(value)
    {
    }

    public static readonly RoleAddMemberRequest Administrator = new("Administrator");

    public static readonly RoleAddMemberRequest Developer = new("Developer");

    public static readonly RoleAddMemberRequest Analyst = new("Analyst");

    public static readonly RoleAddMemberRequest BillingManager = new("Billing Manager");

    public TResult Match<TResult>(Func<TResult> onAdministrator,
        Func<TResult> onDeveloper,
        Func<TResult> onAnalyst,
        Func<TResult> onBillingManager,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Administrator => onAdministrator(),
            _ when this == Developer => onDeveloper(),
            _ when this == Analyst => onAnalyst(),
            _ when this == BillingManager => onBillingManager(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdministrator,
        Action onDeveloper,
        Action onAnalyst,
        Action onBillingManager,
        Action<string> otherwise)
    {
        if (this == Administrator) onAdministrator();
        else if (this == Developer) onDeveloper();
        else if (this == Analyst) onAnalyst();
        else if (this == BillingManager) onBillingManager();
        else otherwise(Value);
    }
}
