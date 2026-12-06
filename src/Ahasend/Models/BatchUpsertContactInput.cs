using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

/// <summary>
/// One create-or-update input. On update, omitted or null scalar fields
/// leave stored values unchanged. On create, omitted or null fields use
/// the same defaults as <c>CreateContactRequest</c>. A present attributes
/// object is merged and null attribute members remove existing keys.
/// </summary>
public record BatchUpsertContactInput
{
    /// <summary>
    /// Contact email; trimmed and lowercased before duplicate classification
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public Status? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status_reason")]
    public string? StatusReason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unsubscribed")]
    public bool? Unsubscribed { get; init; }

    /// <summary>
    /// A present object is merged; null members remove existing keys.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, JsonElement>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    public virtual bool Equals(BatchUpsertContactInput? other)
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
