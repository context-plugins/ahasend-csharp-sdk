using System;
using Ahasend.Models;

namespace Ahasend.Requests.Lists;

/// <summary>
/// The inputs of the UpdateList operation.
/// </summary>
public sealed record UpdateListRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// List ID
    /// </summary>
    public required Guid ListId { get; init; }

    public required UpdateContactListRequest Body { get; init; }
}
