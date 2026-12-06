using System;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Requests.Suppressions;

/// <summary>
/// The inputs of the GetSuppressions operation.
/// </summary>
public sealed record GetSuppressionsRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Filter by domain
    /// </summary>
    public string? Domain { get; init; }

    /// <summary>
    /// Email address
    /// </summary>
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    /// <summary>
    /// Filter suppressions created after this time (RFC3339 format)
    /// </summary>
    public DateTimeOffset? FromTime { get; init; }

    /// <summary>
    /// Filter suppressions created before this time (RFC3339 format)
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
    /// Pagination cursor for the previous page. Provide the value provided in <c>previous_cursor</c> from the response.
    /// </summary>
    public string? Before { get; init; }
}
