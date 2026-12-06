using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record AccessDeniedResponseError
{
    /// <summary>
    /// The reason your request failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
