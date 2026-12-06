using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

/// <summary>
/// Who published a version.
/// </summary>
public record TemplatePublisher
{
    /// <summary>
    /// <c>user</c> for a version published in the dashboard, <c>api_key</c> for one published through the API
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeEnum Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user's ID, as Get Account Members shows it, also for a user removed from the account since; or the API key's ID.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
