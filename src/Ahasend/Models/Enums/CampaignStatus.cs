using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Enum;

namespace Ahasend.Models.Enums;

/// <summary>
/// Where the campaign is in its life. Only a <c>draft</c> can be changed or
/// deleted.
/// <list type="bullet">
///   <item><description><c>draft</c>: being prepared.</description></item>
///   <item><description><c>validating</c>: scheduled, and its lists are being checked.</description></item>
///   <item><description><c>waiting_for_review</c>: held for a review before it sends.</description></item>
///   <item><description><c>scheduled</c>: accepted, waiting for its send time.</description></item>
///   <item><description><c>sending</c>: sending now.</description></item>
///   <item><description><c>paused</c>: sending stopped for now; <c>status_reason</c> says why.</description></item>
///   <item><description><c>sent</c>: every message was sent.</description></item>
///   <item><description><c>canceled</c>: stopped before it finished; <c>status_reason</c> says why.</description></item>
///   <item><description><c>failed</c>: could not be sent; <c>status_reason</c> says why.</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CampaignStatus>))]
public sealed class CampaignStatus : OpenStringEnum<CampaignStatus>
{
    private CampaignStatus(string value) : base(value)
    {
    }

    public static readonly CampaignStatus Draft = new("draft");

    public static readonly CampaignStatus Validating = new("validating");

    public static readonly CampaignStatus WaitingForReview = new("waiting_for_review");

    public static readonly CampaignStatus Scheduled = new("scheduled");

    public static readonly CampaignStatus Sending = new("sending");

    public static readonly CampaignStatus Paused = new("paused");

    public static readonly CampaignStatus Sent = new("sent");

    public static readonly CampaignStatus Canceled = new("canceled");

    public static readonly CampaignStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onValidating,
        Func<TResult> onWaitingForReview,
        Func<TResult> onScheduled,
        Func<TResult> onSending,
        Func<TResult> onPaused,
        Func<TResult> onSent,
        Func<TResult> onCanceled,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Validating => onValidating(),
            _ when this == WaitingForReview => onWaitingForReview(),
            _ when this == Scheduled => onScheduled(),
            _ when this == Sending => onSending(),
            _ when this == Paused => onPaused(),
            _ when this == Sent => onSent(),
            _ when this == Canceled => onCanceled(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onValidating,
        Action onWaitingForReview,
        Action onScheduled,
        Action onSending,
        Action onPaused,
        Action onSent,
        Action onCanceled,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Validating) onValidating();
        else if (this == WaitingForReview) onWaitingForReview();
        else if (this == Scheduled) onScheduled();
        else if (this == Sending) onSending();
        else if (this == Paused) onPaused();
        else if (this == Sent) onSent();
        else if (this == Canceled) onCanceled();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
