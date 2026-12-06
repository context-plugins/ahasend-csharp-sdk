using System;
using Ahasend.Models;

namespace Ahasend.Requests.Routes;

/// <summary>
/// The inputs of the UpdateRoute operation.
/// </summary>
public sealed record UpdateRouteOperationRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Route ID
    /// </summary>
    public required Guid RouteId { get; init; }

    public required UpdateRouteRequest Body { get; init; }
}
