using System;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Requests.Contacts;

/// <summary>
/// The inputs of the GetContacts operation.
/// </summary>
public sealed record GetContactsRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Maximum number of contacts to return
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
    /// Normalized exact email filter
    /// </summary>
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    /// <summary>
    /// Contact status filter
    /// </summary>
    public Status? Status { get; init; }

    /// <summary>
    /// Filter by global subscription state
    /// </summary>
    public bool? Subscribed { get; init; }

    /// <summary>
    /// Include contacts created at or after this RFC3339 time
    /// </summary>
    public DateTimeOffset? FromTime { get; init; }

    /// <summary>
    /// Include contacts created at or before this RFC3339 time
    /// </summary>
    public DateTimeOffset? ToTime { get; init; }
}
