using System;

namespace Ahasend.Requests.Lists;

/// <summary>
/// The inputs of the GetList operation.
/// </summary>
public sealed record GetListRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// List ID
    /// </summary>
    public required Guid ListId { get; init; }
}
