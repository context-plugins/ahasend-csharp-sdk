using System;

namespace Ahasend.Requests.Accounts;

/// <summary>
/// The inputs of the GetAccountMembers operation.
/// </summary>
public sealed record GetAccountMembersRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }
}
