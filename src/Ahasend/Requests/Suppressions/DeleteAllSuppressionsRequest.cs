using System;

namespace Ahasend.Requests.Suppressions;

/// <summary>
/// The inputs of the DeleteAllSuppressions operation.
/// </summary>
public sealed record DeleteAllSuppressionsRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Optional domain filter
    /// </summary>
    public string? Domain { get; init; }
}
