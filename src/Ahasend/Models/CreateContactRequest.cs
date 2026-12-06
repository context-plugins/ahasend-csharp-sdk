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
/// Creates an account-global contact without list membership. Writable
/// attribute keys and types are derived from definitions managed in the
/// dashboard. Validation metadata, membership, and activity are not
/// writable.
/// </summary>
public record CreateContactRequest
{
    /// <summary>
    /// Contact email; trimmed and lowercased before persistence
    /// </summary>
    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("first_name")]
    public string? FirstName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_name")]
    public string? LastName { get; init; }

    /// <summary>
    /// Defaults to <c>enabled</c> when omitted or null
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusCreateContactRequest? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status_reason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// Only <c>true</c> creates an initial UTC unsubscription timestamp
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unsubscribed")]
    public bool? Unsubscribed { get; init; }

    /// <summary>
    /// Values are validated against dashboard-managed account attribute
    /// definitions. Attribute members cannot be null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, CanonicalContactAttributeValue>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    public virtual bool Equals(CreateContactRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Email.ValueEquals(other.Email)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && Unsubscribed.ValueEquals(other.Unsubscribed)
            && Attributes.ValueEquals(other.Attributes);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Email);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(Unsubscribed);
        hash.AddValue(Attributes);

        return hash.ToHashCode();
    }
}
