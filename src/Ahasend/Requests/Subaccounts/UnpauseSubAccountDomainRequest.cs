using System;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Requests.Subaccounts;

/// <summary>
/// The inputs of the UnpauseSubAccountDomain operation.
/// </summary>
public sealed record UnpauseSubAccountDomainRequest
{
    /// <summary>
    /// Parent account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Sub account ID
    /// </summary>
    public required Guid SubAccountId { get; init; }

    /// <summary>
    /// Domain name
    /// </summary>
    [Format(FormatKind.Hostname)]
    public required string Domain { get; init; }
}
