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
/// A partial contact update. Omitted or null scalar fields and a null
/// attributes object leave stored values unchanged. A present attributes
/// object is merged; a null member removes that attribute key.
/// </summary>
public record UpdateContactRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, JsonElement>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    public virtual bool Equals(UpdateContactRequest? other)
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
