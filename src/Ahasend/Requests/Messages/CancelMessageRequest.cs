using System;

namespace Ahasend.Requests.Messages;

/// <summary>
/// The inputs of the CancelMessage operation.
/// </summary>
public sealed record CancelMessageRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Message API ID. Accepts the generated Message-ID returned by <see href="https://ahasend.com/docs/api-reference/messages/create-message">Create Message</see> or <see href="https://ahasend.com/docs/api-reference/messages/create-template-message">Create Template Message</see>, for example <c>&lt;uuid@example.com&gt;</c>, or the bare UUID portion.
    /// </summary>
    public required string MessageId { get; init; }
}
