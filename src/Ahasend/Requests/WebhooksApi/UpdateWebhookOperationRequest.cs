using System;
using Ahasend.Models;

namespace Ahasend.Requests.WebhooksApi;

/// <summary>
/// The inputs of the UpdateWebhook operation.
/// </summary>
public sealed record UpdateWebhookOperationRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Webhook ID
    /// </summary>
    public required Guid WebhookId { get; init; }

    public required UpdateWebhookRequest Body { get; init; }
}
