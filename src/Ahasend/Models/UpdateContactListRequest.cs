using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;

namespace Ahasend.Models;

/// <summary>
/// A partial list update. An omitted or null property leaves the stored
/// value unchanged; a present <c>tags</c> array replaces the stored tags, and an
/// empty one clears them. A property that is not writable is rejected with
/// 400 naming it.
/// </summary>
public record UpdateContactListRequest
{
    /// <summary>
    /// Trimmed before it is measured and stored, exactly as on create. The
    /// bound counts characters rather than bytes, and a name that is empty
    /// after trimming is rejected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [StringLength(255, MinimumLength = 1)]
    public string? Name { get; init; }

    /// <summary>
    /// Trimmed and bounded exactly as on create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(1000)]
    public string? Description { get; init; }

    /// <summary>
    /// Normalized and bounded exactly as on create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<string>? Tags { get; init; }

    public virtual bool Equals(UpdateContactListRequest? other)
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
