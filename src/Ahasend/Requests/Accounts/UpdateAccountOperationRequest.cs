using System;
using Ahasend.Models;

namespace Ahasend.Requests.Accounts;

/// <summary>
/// The inputs of the UpdateAccount operation.
/// </summary>
public sealed record UpdateAccountOperationRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    public required UpdateAccountRequest Body { get; init; }
}
