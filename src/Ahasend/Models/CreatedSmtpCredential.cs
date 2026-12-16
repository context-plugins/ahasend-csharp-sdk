using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record CreatedSmtpCredential
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "credential_smtp";

    /// <summary>
    /// Unique identifier for the SMTP credential
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// When the credential was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the credential was last updated
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Credential name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// SMTP username
    /// </summary>
    [JsonPropertyName("username")]
    public required string Username
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether this is a sandbox credential
    /// </summary>
    [JsonPropertyName("sandbox")]
    public required bool Sandbox { get; init; }

    /// <summary>
    /// Credential scope
    /// </summary>
    [JsonPropertyName("scope")]
    public required ScopeVariantWghoqa Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Domains this credential can send from. Always present; global credentials return an empty array.
    /// </summary>
    [JsonPropertyName("domains")]
    public required IReadOnlyList<string> Domains
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// SMTP password. Returned only when the credential is created.
    /// </summary>
    [JsonPropertyName("password")]
    public required string Password
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreatedSmtpCredential? other)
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
            && Username.ValueEquals(other.Username)
            && Sandbox.ValueEquals(other.Sandbox)
            && Scope.ValueEquals(other.Scope)
            && Domains.ValueEquals(other.Domains)
            && Password.ValueEquals(other.Password)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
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
        hash.AddValue(Username);
        hash.AddValue(Sandbox);
        hash.AddValue(Scope);
        hash.AddValue(Domains);
        hash.AddValue(Password);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
