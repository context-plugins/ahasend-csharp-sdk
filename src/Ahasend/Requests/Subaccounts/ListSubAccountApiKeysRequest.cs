using System;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Requests.Subaccounts;

/// <summary>
/// The inputs of the ListSubAccountApiKeys operation.
/// </summary>
public sealed record ListSubAccountApiKeysRequest
{
    /// <summary>
    /// Parent account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Sub account ID
    /// </summary>
    public required Guid SubAccountId { get; init; }

    /// <summary>
    /// Maximum number of items to return (1-100)
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// Pagination cursor for the next page. Provide the value from <c>next_cursor</c> in the response.
    /// </summary>
    public string? After { get; init; }

    /// <summary>
    /// Pagination cursor for the previous page. Provide the value from <c>previous_cursor</c> in the response.
    /// </summary>
    public string? Before { get; init; }
}
