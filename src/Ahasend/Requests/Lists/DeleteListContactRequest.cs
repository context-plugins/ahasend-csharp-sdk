using System;

namespace Ahasend.Requests.Lists;

/// <summary>
/// The inputs of the DeleteListContact operation.
/// </summary>
public sealed record DeleteListContactRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// List ID
    /// </summary>
    public required Guid ListId { get; init; }

    /// <summary>
    /// Contact UUID or email address. Percent-encode an email exactly once
    /// as a path segment; SDK callers pass the raw email value.
    /// </summary>
    public required string IdOrEmail { get; init; }
}
