using System.Text.Json.Serialization;

namespace Ahasend.Models;

/// <summary>
/// Optional. An empty body restores without publishing.
/// </summary>
public record RestoreTemplateVersionRequest
{
    /// <summary>
    /// Publish the draft once the version is restored into it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publish")]
    public bool? Publish { get; init; } = false;
}
