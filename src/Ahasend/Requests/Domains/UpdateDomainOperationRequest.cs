using System;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models;

namespace Ahasend.Requests.Domains;

/// <summary>
/// The inputs of the UpdateDomain operation.
/// </summary>
public sealed record UpdateDomainOperationRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Domain name
    /// </summary>
    [Format(FormatKind.Hostname)]
    public required string Domain { get; init; }

    public required UpdateDomainRequest Body { get; init; }
}
