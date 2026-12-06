using System;
using Ahasend.Models;

namespace Ahasend.Requests.Subaccounts;

/// <summary>
/// The inputs of the SuspendSubAccount operation.
/// </summary>
public sealed record SuspendSubAccountOperationRequest
{
    /// <summary>
    /// Parent account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Sub account ID
    /// </summary>
    public required Guid SubAccountId { get; init; }

    public required SuspendSubAccountRequest Body { get; init; }
}
