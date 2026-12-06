using System;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Requests.Lists;

/// <summary>
/// The inputs of the GetLists operation.
/// </summary>
public sealed record GetListsRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Maximum number of lists to return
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
    /// Case-insensitive substring match on the list name. <c>%</c>, <c>_</c>, and <c>\</c>
    /// match literally rather than as wildcards. The value is trimmed
    /// before it is matched, so one that is empty or all whitespace filters
    /// nothing and the full collection is returned.
    /// </summary>
    public string? Name { get; init; }
}
