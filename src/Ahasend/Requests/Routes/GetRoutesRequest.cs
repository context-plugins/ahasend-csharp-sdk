using System;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Requests.Routes;

/// <summary>
/// The inputs of the GetRoutes operation.
/// </summary>
public sealed record GetRoutesRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Domain to filter routes by. Required when using a domain-scoped routes:read:{domain} API key.
    /// </summary>
    public string? Domain { get; init; }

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
