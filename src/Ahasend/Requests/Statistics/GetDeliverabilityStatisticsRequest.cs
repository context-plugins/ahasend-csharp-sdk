using System;
using Ahasend.Models.Enums;

namespace Ahasend.Requests.Statistics;

/// <summary>
/// The inputs of the GetDeliverabilityStatistics operation.
/// </summary>
public sealed record GetDeliverabilityStatisticsRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Filter statistics after this datetime (RFC3339 format)
    /// </summary>
    public DateTimeOffset? FromTime { get; init; }

    /// <summary>
    /// Filter statistics before this datetime (RFC3339 format)
    /// </summary>
    public DateTimeOffset? ToTime { get; init; }

    /// <summary>
    /// Comma-separated sender domains; the key must authorize every requested domain
    /// </summary>
    public string? SenderDomain { get; init; }

    /// <summary>
    /// Filter by a comma separated list of recipient domains
    /// </summary>
    public string? RecipientDomains { get; init; }

    /// <summary>
    /// Filter by tags (comma-separated)
    /// </summary>
    public string? Tags { get; init; }

    /// <summary>
    /// Group by time period
    /// </summary>
    public GroupBy GroupBy { get; init; } = GroupBy.Day;
}
