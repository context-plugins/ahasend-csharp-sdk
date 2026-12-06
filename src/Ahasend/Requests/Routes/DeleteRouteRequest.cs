using System;

namespace Ahasend.Requests.Routes;

/// <summary>
/// The inputs of the DeleteRoute operation.
/// </summary>
public sealed record DeleteRouteRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Route ID
    /// </summary>
    public required Guid RouteId { get; init; }
}
