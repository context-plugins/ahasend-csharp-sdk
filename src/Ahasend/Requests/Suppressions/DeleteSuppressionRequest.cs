using System;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Requests.Suppressions;

/// <summary>
/// The inputs of the DeleteSuppression operation.
/// </summary>
public sealed record DeleteSuppressionRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Email address
    /// </summary>
    [Format(FormatKind.Email)]
    public required string Email { get; init; }

    /// <summary>
    /// Optional domain filter
    /// </summary>
    public string? Domain { get; init; }
}
