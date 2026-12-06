using System;

namespace Ahasend.Requests.Templates;

/// <summary>
/// The inputs of the GetTemplateDraft operation.
/// </summary>
public sealed record GetTemplateDraftRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Template ID
    /// </summary>
    public required Guid TemplateId { get; init; }
}
