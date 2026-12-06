using System;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Requests.Lists;

/// <summary>
/// The inputs of the GetListContacts operation.
/// </summary>
public sealed record GetListContactsRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// List ID
    /// </summary>
    public required Guid ListId { get; init; }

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

    /// <summary>
    /// Exact email filter. The value is normalized before it is
    /// compared, so one that is empty or all whitespace filters nothing
    /// and the full collection is returned. It is compared against the
    /// address as stored, so an address that was stored unnormalized
    /// renders normalized in this collection and is still not matched by
    /// this filter.
    /// </summary>
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    /// <summary>
    /// Embed the whole contact in every item. Requires the <c>contacts:read</c>
    /// scope in addition to <c>lists:read</c>.
    /// </summary>
    public bool? IncludeContacts { get; init; }
}
