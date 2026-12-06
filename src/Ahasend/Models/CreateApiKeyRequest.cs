using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record CreateApiKeyRequest
{
    /// <summary>
    /// Human-readable label for the API key; must not be empty
    /// </summary>
    [JsonPropertyName("label")]
    [StringLength(255, MinimumLength = 1)]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Array of scope strings to grant to this API key
    /// </summary>
    [JsonPropertyName("scopes")]
    [MinLength(1)]
    public required IReadOnlyList<string> Scopes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional list of source IPs allowed to authenticate with this key. Each entry is a CIDR block (e.g. <c>203.0.113.0/24</c>) or a bare IPv4/IPv6 address (stored as a <c>/32</c> or <c>/128</c>). Entries are canonicalized (host bits are masked) and de-duplicated. The allow-all prefixes <c>0.0.0.0/0</c> and <c>::/0</c> are rejected, and at most 100 entries are allowed after de-duplication. Omit the field or pass an empty array to leave the key usable from any IP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ip_allow_list")]
    public IReadOnlyList<string>? IpAllowList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateApiKeyRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Label.ValueEquals(other.Label)
            && Scopes.ValueEquals(other.Scopes)
            && IpAllowList.ValueEquals(other.IpAllowList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Label);
        hash.AddValue(Scopes);
        hash.AddValue(IpAllowList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
