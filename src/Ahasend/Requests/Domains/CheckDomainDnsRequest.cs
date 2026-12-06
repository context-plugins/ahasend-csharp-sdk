using System;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Requests.Domains;

/// <summary>
/// The inputs of the CheckDomainDns operation.
/// </summary>
public sealed record CheckDomainDnsRequest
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
