using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record CreateSmtpCredentialRequest
{
    /// <summary>
    /// Credential name
    /// </summary>
    [JsonPropertyName("name")]
    [MaxLength(255)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether this is a sandbox credential
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sandbox")]
    public bool? Sandbox { get; init; } = false;

    /// <summary>
    /// Credential scope - "global" or "scoped"
    /// </summary>
    [JsonPropertyName("scope")]
    public required Scope Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// For <c>scoped</c>, a non-empty array is required. For <c>global</c>, this may
    /// be omitted, null, empty, or non-empty; supplied values are accepted
    /// but ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domains")]
    public IReadOnlyList<string>? Domains { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateSmtpCredentialRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Sandbox.ValueEquals(other.Sandbox)
            && Scope.ValueEquals(other.Scope)
            && Domains.ValueEquals(other.Domains)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Sandbox);
        hash.AddValue(Scope);
        hash.AddValue(Domains);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
