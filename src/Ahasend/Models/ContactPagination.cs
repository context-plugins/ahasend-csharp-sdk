using System.Text.Json.Serialization;

namespace Ahasend.Models;

public record ContactPagination
{
    /// <summary>
    /// Whether another page exists in the requested direction
    /// </summary>
    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    /// <summary>
    /// Pass as <c>after</c> to fetch the next page
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }

    /// <summary>
    /// Pass as <c>before</c> to fetch the previous page
    /// </summary>
    [JsonPropertyName("previous_cursor")]
    public required string? PreviousCursor { get; init; }
}
