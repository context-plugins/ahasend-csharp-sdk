using System;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Requests.Lists;

/// <summary>
/// The inputs of the GetContactLists operation.
/// </summary>
public sealed record GetContactListsRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Contact UUID or email address. Percent-encode an email exactly once
    /// as a path segment; SDK callers pass the raw email value.
    /// </summary>
    public required string IdOrEmail { get; init; }

    /// <summary>
    /// Maximum number of memberships to return
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// Cursor for the next page; cannot be combined with <c>before</c>
    /// </summary>
    public string? After { get; init; }

    /// <summary>
    /// Cursor for the previous page; cannot be combined with <c>after</c>
    /// </summary>
    public string? Before { get; init; }

    /// <summary>
    /// Per-list consent filter
    /// </summary>
    public SubscriptionStatusVariantIvzoyb? SubscriptionStatus { get; init; }
}
