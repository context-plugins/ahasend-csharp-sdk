using System;

namespace Ahasend.Requests.Templates;

/// <summary>
/// The inputs of the DiscardTemplateDraft operation.
/// </summary>
public sealed record DiscardTemplateDraftRequest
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
