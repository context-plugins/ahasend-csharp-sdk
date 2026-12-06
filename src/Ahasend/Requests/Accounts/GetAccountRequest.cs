using System;

namespace Ahasend.Requests.Accounts;

/// <summary>
/// The inputs of the GetAccount operation.
/// </summary>
public sealed record GetAccountRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }
}
