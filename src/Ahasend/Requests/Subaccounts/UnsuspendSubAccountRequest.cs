using System;

namespace Ahasend.Requests.Subaccounts;

/// <summary>
/// The inputs of the UnsuspendSubAccount operation.
/// </summary>
public sealed record UnsuspendSubAccountRequest
{
    /// <summary>
    /// Parent account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Sub account ID
    /// </summary>
    public required Guid SubAccountId { get; init; }
}
