using System;

namespace Ahasend.Requests.Contacts;

/// <summary>
/// The inputs of the DeleteContact operation.
/// </summary>
public sealed record DeleteContactRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Contact UUID or email address. Percent-encode an email exactly once
    /// as a path segment; SDK callers pass the raw email value.
    /// </summary>
    public required string IdOrEmail { get; init; }
}
