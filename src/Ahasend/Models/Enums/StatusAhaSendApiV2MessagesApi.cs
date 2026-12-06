using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// Status of the message
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAhaSendApiV2MessagesApi>))]
public sealed class StatusAhaSendApiV2MessagesApi : OpenStringEnum<StatusAhaSendApiV2MessagesApi>
{
    private StatusAhaSendApiV2MessagesApi(string value) : base(value)
    {
    }

    public static readonly StatusAhaSendApiV2MessagesApi Queued = new("queued");

    public static readonly StatusAhaSendApiV2MessagesApi Scheduled = new("scheduled");

    public static readonly StatusAhaSendApiV2MessagesApi Error = new("error");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onScheduled,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Scheduled => onScheduled(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued, Action onScheduled, Action onError, Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Scheduled) onScheduled();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
