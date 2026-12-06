using System;

namespace Ahasend.Requests.Subaccounts;

/// <summary>
/// The inputs of the GetSubAccountsUsage operation.
/// </summary>
public sealed record GetSubAccountsUsageRequest
{
    /// <summary>
    /// Parent account ID
    /// </summary>
    public required Guid AccountId { get; init; }
}
