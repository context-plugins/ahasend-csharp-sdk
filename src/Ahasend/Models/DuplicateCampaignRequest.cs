using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Ahasend.Models;

/// <summary>
/// The copy's name. Without one the copy is named <c>Copy of</c> and the source's name, cut to 255 characters.
/// </summary>
public record DuplicateCampaignRequest
{
    /// <summary>
    /// Name of the copy. Spaces around it are dropped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [StringLength(255, MinimumLength = 1)]
    public string? Name { get; init; }
}
