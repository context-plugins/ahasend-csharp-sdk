using System;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Requests.Domains;

/// <summary>
/// The inputs of the DeleteDomain operation.
/// </summary>
public sealed record DeleteDomainRequest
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
}
