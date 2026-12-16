using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.AnyOf;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

/// <summary>
/// Public contact projection. Attribute reads are legacy-safe: values can
/// contain null, booleans, numbers, strings, arrays, or nested objects even
/// though new writes accept only canonical dashboard-defined values.
/// </summary>
public record ContactAhaSendApiV2ListsApi
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "contact";

    /// <summary>
    /// Unique identifier for the contact
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// When the contact was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the contact was last updated
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Normalized contact email address
    /// </summary>
    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("first_name")]
    public required string FirstName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("last_name")]
    public required string LastName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status_reason")]
    public required string StatusReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("unsubscribed")]
    public required bool Unsubscribed { get; init; }

    [JsonPropertyName("unsubscribed_at")]
    public required DateTimeOffset? UnsubscribedAt { get; init; }

    [JsonPropertyName("attributes")]
    public required IReadOnlyDictionary<string, JsonValueContact> Attributes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonPropertyName("validation_status")]
    public required ValidationStatus ValidationStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("last_validated_at")]
    public required DateTimeOffset? LastValidatedAt { get; init; }

    public virtual bool Equals(ContactAhaSendApiV2ListsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Id.ValueEquals(other.Id)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Email.ValueEquals(other.Email)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && Unsubscribed.ValueEquals(other.Unsubscribed)
            && UnsubscribedAt.ValueEquals(other.UnsubscribedAt)
            && Attributes.ValueEquals(other.Attributes)
            && ValidationStatus.ValueEquals(other.ValidationStatus)
            && LastValidatedAt.ValueEquals(other.LastValidatedAt);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Id);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Email);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(Unsubscribed);
        hash.AddValue(UnsubscribedAt);
        hash.AddValue(Attributes);
        hash.AddValue(ValidationStatus);
        hash.AddValue(LastValidatedAt);

        return hash.ToHashCode();
    }
}
