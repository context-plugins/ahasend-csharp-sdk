using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

/// <summary>
/// A campaign as List Campaigns returns it, without its lists, content and issues.
/// </summary>
public record CampaignListItem
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "campaign";

    /// <summary>
    /// Campaign ID
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// When the campaign was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the campaign's own fields last changed
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Campaign name, as it appears in the dashboard. Recipients do not see it.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The subject line. Null until one is set.
    /// </summary>
    [JsonPropertyName("subject")]
    public required string? Subject { get; init; }

    /// <summary>
    /// The preview text, which most inboxes show after the subject. Null until one is set.
    /// </summary>
    [JsonPropertyName("preheader")]
    public required string? Preheader { get; init; }

    /// <summary>
    /// The sender. Null until a complete sender is set, and when its domain was deleted. <c>name</c> is an empty string when the campaign has no sender name, so the object can be sent back as it is.
    /// </summary>
    [JsonPropertyName("from")]
    public required Address? From { get; init; }

    /// <summary>
    /// The reply-to address. Null when none is set.
    /// </summary>
    [JsonPropertyName("reply_to")]
    [Format(FormatKind.Email)]
    public required string? ReplyTo { get; init; }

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
    [JsonPropertyName("status")]
    public required CampaignStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Why the campaign is in its status, when there is a reason to give. Null otherwise.
    /// </summary>
    [JsonPropertyName("status_reason")]
    public required string? StatusReason { get; init; }

    /// <summary>
    /// When the campaign sends or sent, in UTC. Null until it is scheduled.
    /// </summary>
    [JsonPropertyName("send_at")]
    public required DateTimeOffset? SendAt { get; init; }

    /// <summary>
    /// When a send that reached the account's daily marketing limit continues, in UTC. Null otherwise.
    /// </summary>
    [JsonPropertyName("send_resumes_at")]
    public required DateTimeOffset? SendResumesAt { get; init; }

    /// <summary>
    /// When the send ended, in UTC. Null until then.
    /// </summary>
    [JsonPropertyName("finished_at")]
    public required DateTimeOffset? FinishedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
