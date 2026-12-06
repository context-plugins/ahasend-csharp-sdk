using System;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Requests.Messages;

/// <summary>
/// The inputs of the GetMessages operation.
/// </summary>
public sealed record GetMessagesRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Filter by comma-separated list of message statuses. Allowed values are:
    /// <c>Received</c>, <c>Delivered</c>, <c>Opened</c>, <c>Clicked</c>, <c>Deferred</c>, <c>Bounced</c>, <c>Failed</c>, <c>Suppressed</c>,
    /// <c>Sandbox Delivered</c>, <c>Sandbox Deferred</c>, <c>Sandbox Failed</c>, <c>Sandbox Bounced</c>,
    /// and <c>Sandbox Suppressed</c>.
    /// <para>
    /// Delivery and engagement statuses are cumulative: <c>Delivered</c> also matches messages
    /// currently marked <c>Opened</c> or <c>Clicked</c>, and <c>Opened</c> also matches messages currently
    /// marked <c>Clicked</c>.
    /// </para>
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// Sender email address (must be from domain in API key scopes)
    /// </summary>
    [Format(FormatKind.Email)]
    public string? Sender { get; init; }

    /// <summary>
    /// Recipient email address
    /// </summary>
    [Format(FormatKind.Email)]
    public string? Recipient { get; init; }

    /// <summary>
    /// Filter by subject text
    /// </summary>
    public string? Subject { get; init; }

    /// <summary>
    /// Filter by message ID header (same ID returned by CreateMessage API)
    /// </summary>
    public string? MessageIdHeader { get; init; }

    /// <summary>
    /// Filter by comma-separated list of tags (max 20)
    /// </summary>
    public string? Tags { get; init; }

    /// <summary>
    /// Filter messages created after this time (RFC3339 format)
    /// </summary>
    public DateTimeOffset? FromTime { get; init; }

    /// <summary>
    /// Filter messages created before this time (RFC3339 format)
    /// </summary>
    public DateTimeOffset? ToTime { get; init; }

    /// <summary>
    /// Maximum number of items to return (1-100)
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// Pagination cursor for the next page. Provide the value provided in <c>next_cursor</c> from the response.
    /// </summary>
    public string? After { get; init; }

    /// <summary>
    /// Pagination cursor for the previous page.
    /// </summary>
    public string? Before { get; init; }
}
