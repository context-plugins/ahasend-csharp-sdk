using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

/// <summary>
/// A static, private, single opt-in container of contacts, and the unit a
/// campaign targets.
/// </summary>
public record ContactList
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "contact_list";

    /// <summary>
    /// Unique identifier for the list
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// When the list was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the list was last updated
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// List name; names are not unique within an account
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Free-text description; empty when none was given
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Always present; an empty array when the list carries no tags
    /// </summary>
    [JsonPropertyName("tags")]
    public required IReadOnlyList<string> Tags
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list's subscribers: the members a campaign to this list would
    /// reach. A member counts when its membership is <c>confirmed</c> and the
    /// contact is enabled, not unsubscribed from everything, and not found
    /// invalid by validation. It is the same number the dashboard shows.
    /// </summary>
    [JsonPropertyName("contact_count")]
    [Minimum(0)]
    public required int ContactCount { get; init; }

    public virtual bool Equals(ContactList? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Id.ValueEquals(other.Id)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && ContactCount.ValueEquals(other.ContactCount);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Id);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(ContactCount);

        return hash.ToHashCode();
    }
}
