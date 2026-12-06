using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record PaginationInfo
{
    /// <summary>
    /// Whether more items exist after the last item of this page
    /// </summary>
    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    /// <summary>
    /// Pass as <c>after</c> to fetch the next page
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// Pass as <c>before</c> to fetch the previous page; absent on a <c>before</c> page when the start of the list has been reached
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("previous_cursor")]
    public string? PreviousCursor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
