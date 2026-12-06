using System;

namespace Ahasend.Requests.Subaccounts;

/// <summary>
/// The inputs of the DeleteSubAccount operation.
/// </summary>
public sealed record DeleteSubAccountRequest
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
