using System;
using Ahasend.Models.AnyOf;

namespace Ahasend.Requests.Subaccounts;

/// <summary>
/// The inputs of the UpdateSubAccount operation.
/// </summary>
public sealed record UpdateSubAccountOperationRequest
{
    /// <summary>
    /// Parent account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Sub account ID
    /// </summary>
    public required Guid SubAccountId { get; init; }

    public required UpdateSubAccountRequestUpdateSubAccountAnyOf Body { get; init; }
}
