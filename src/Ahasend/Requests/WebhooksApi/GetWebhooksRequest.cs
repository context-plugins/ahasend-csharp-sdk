using System;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Requests.WebhooksApi;

/// <summary>
/// The inputs of the GetWebhooks operation.
/// </summary>
public sealed record GetWebhooksRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Filter by enabled status
    /// </summary>
    public bool? Enabled { get; init; }

    /// <summary>
    /// Filter by reception event trigger
    /// </summary>
    public bool? OnReception { get; init; }

    /// <summary>
    /// Filter by delivery event trigger
    /// </summary>
    public bool? OnDelivered { get; init; }

    /// <summary>
    /// Filter by transient error event trigger
    /// </summary>
    public bool? OnTransientError { get; init; }

    /// <summary>
    /// Filter by failure event trigger
    /// </summary>
    public bool? OnFailed { get; init; }

    /// <summary>
    /// Filter by bounce event trigger
    /// </summary>
    public bool? OnBounced { get; init; }

    /// <summary>
    /// Filter by suppression event trigger
    /// </summary>
    public bool? OnSuppressed { get; init; }

    /// <summary>
    /// Filter by open event trigger
    /// </summary>
    public bool? OnOpened { get; init; }

    /// <summary>
    /// Filter by click event trigger
    /// </summary>
    public bool? OnClicked { get; init; }

    /// <summary>
    /// Filter by suppression creation event trigger
    /// </summary>
    public bool? OnSuppressionCreated { get; init; }

    /// <summary>
    /// Filter by DNS error event trigger
    /// </summary>
    public bool? OnDnsError { get; init; }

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
