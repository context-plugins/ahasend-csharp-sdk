using System;

namespace Ahasend.Requests.Templates;

/// <summary>
/// The inputs of the GetTemplateVersion operation.
/// </summary>
public sealed record GetTemplateVersionRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Template ID
    /// </summary>
    public required Guid TemplateId { get; init; }

    /// <summary>
    /// Version ID
    /// </summary>
    public required Guid VersionId { get; init; }
}
