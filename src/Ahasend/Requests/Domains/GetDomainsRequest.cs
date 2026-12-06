using System;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Requests.Domains;

/// <summary>
/// The inputs of the GetDomains operation.
/// </summary>
public sealed record GetDomainsRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Filter results by DNS validation status
    /// </summary>
    public bool? DnsValid { get; init; }

    /// <summary>
    /// Filter results by sending type
    /// </summary>
    public SendingTypeGetDomains? SendingType { get; init; }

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
