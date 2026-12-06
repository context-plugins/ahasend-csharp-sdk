using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// <c>user</c> for a version published in the dashboard, <c>api_key</c> for one published through the API
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum User = new("user");

    public static readonly TypeEnum ApiKey = new("api_key");

    public TResult Match<TResult>(Func<TResult> onUser, Func<TResult> onApiKey, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == ApiKey => onApiKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onApiKey, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == ApiKey) onApiKey();
        else otherwise(Value);
    }
}
