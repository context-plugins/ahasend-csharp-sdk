using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;

namespace Ahasend.Models;

/// <summary>
/// The writable list projection. A property that is not writable is
/// rejected with 400 naming it.
/// </summary>
public record CreateContactListRequest
{
    /// <summary>
    /// Trimmed before it is measured and stored. The bound counts
    /// characters rather than bytes, and a name that is empty after
    /// trimming is rejected.
    /// </summary>
    [JsonPropertyName("name")]
    [StringLength(255, MinimumLength = 1)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Trimmed before it is measured and stored. The bound counts
    /// characters rather than bytes. Null and omission both store an empty
    /// description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(1000)]
    public string? Description { get; init; }

    /// <summary>
    /// Each tag is trimmed, empty tags are dropped, and duplicates are
    /// collapsed; at most 50 tags may survive that normalization. A null
    /// element is rejected rather than read as an empty string. Null and
    /// omission both store an empty array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<string>? Tags { get; init; }

    public virtual bool Equals(CreateContactListRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Tags);

        return hash.ToHashCode();
    }
}
