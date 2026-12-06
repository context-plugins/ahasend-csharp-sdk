using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// <c>added</c> created the membership, <c>already_member</c> found one and left
/// it untouched whatever its status, <c>not_found</c> matched no contact in
/// this account, and <c>invalid</c> was decidable from the payload alone.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutcomeAhaSendApiV2ListsApi>))]
public sealed class OutcomeAhaSendApiV2ListsApi : OpenStringEnum<OutcomeAhaSendApiV2ListsApi>
{
    private OutcomeAhaSendApiV2ListsApi(string value) : base(value)
    {
    }

    public static readonly OutcomeAhaSendApiV2ListsApi Added = new("added");

    public static readonly OutcomeAhaSendApiV2ListsApi AlreadyMember = new("already_member");

    public static readonly OutcomeAhaSendApiV2ListsApi NotFound = new("not_found");

    public static readonly OutcomeAhaSendApiV2ListsApi Invalid = new("invalid");

    public TResult Match<TResult>(Func<TResult> onAdded,
        Func<TResult> onAlreadyMember,
        Func<TResult> onNotFound,
        Func<TResult> onInvalid,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Added => onAdded(),
            _ when this == AlreadyMember => onAlreadyMember(),
            _ when this == NotFound => onNotFound(),
            _ when this == Invalid => onInvalid(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdded,
        Action onAlreadyMember,
        Action onNotFound,
        Action onInvalid,
        Action<string> otherwise)
    {
        if (this == Added) onAdded();
        else if (this == AlreadyMember) onAlreadyMember();
        else if (this == NotFound) onNotFound();
        else if (this == Invalid) onInvalid();
        else otherwise(Value);
    }
}
