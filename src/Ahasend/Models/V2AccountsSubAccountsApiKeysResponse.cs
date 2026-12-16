using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record V2AccountsSubAccountsApiKeysResponse
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "api_key";

    /// <summary>
    /// Unique identifier for the API key
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// When the API key was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the API key was last updated
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// When the API key was last used (updates every 5-10 minutes)
    /// </summary>
    [JsonPropertyName("last_used_at")]
    public required DateTimeOffset? LastUsedAt { get; init; }

    /// <summary>
    /// Account ID this API key belongs to
    /// </summary>
    [JsonPropertyName("account_id")]
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Human-readable label for the API key
    /// </summary>
    [JsonPropertyName("label")]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Public portion of the API key
    /// </summary>
    [JsonPropertyName("public_key")]
    public required string PublicKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Scopes granted to this API key
    /// </summary>
    [JsonPropertyName("scopes")]
    public required IReadOnlyList<ApiKeyScope> Scopes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Source IPs allowed to authenticate with this API key, as canonical CIDR blocks (a bare address is stored as a <c>/32</c> for IPv4 or <c>/128</c> for IPv6). Always present; an empty array means the key may be used from any source IP. When non-empty, an authenticated request whose client IP is not covered by an entry is rejected with HTTP 403 on every v2 endpoint, regardless of the key's scopes.
    /// </summary>
    [JsonPropertyName("ip_allow_list")]
    public required IReadOnlyList<string> IpAllowList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One-time secret key. Store it immediately. Exact
    /// successful idempotent replays return the same secret
    /// during the 5-minute encrypted replay window.
    /// </summary>
    [JsonPropertyName("secret_key")]
    public required string SecretKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2AccountsSubAccountsApiKeysResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Id.ValueEquals(other.Id)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && LastUsedAt.ValueEquals(other.LastUsedAt)
            && AccountId.ValueEquals(other.AccountId)
            && Label.ValueEquals(other.Label)
            && PublicKey.ValueEquals(other.PublicKey)
            && Scopes.ValueEquals(other.Scopes)
            && IpAllowList.ValueEquals(other.IpAllowList)
            && SecretKey.ValueEquals(other.SecretKey)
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
        hash.AddValue(LastUsedAt);
        hash.AddValue(AccountId);
        hash.AddValue(Label);
        hash.AddValue(PublicKey);
        hash.AddValue(Scopes);
        hash.AddValue(IpAllowList);
        hash.AddValue(SecretKey);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
