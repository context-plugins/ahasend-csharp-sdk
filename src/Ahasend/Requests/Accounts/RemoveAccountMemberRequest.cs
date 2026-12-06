using System;

namespace Ahasend.Requests.Accounts;

/// <summary>
/// The inputs of the RemoveAccountMember operation.
/// </summary>
public sealed record RemoveAccountMemberRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// User ID
    /// </summary>
    public required Guid UserId { get; init; }
}
