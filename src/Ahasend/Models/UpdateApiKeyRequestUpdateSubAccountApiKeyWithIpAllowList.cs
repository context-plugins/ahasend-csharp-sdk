using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record UpdateApiKeyRequestUpdateSubAccountApiKeyWithIpAllowList
{
    [JsonPropertyName("ip_allow_list")]
    public required IReadOnlyList<JsonElement> IpAllowList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateApiKeyRequestUpdateSubAccountApiKeyWithIpAllowList? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IpAllowList.ValueEquals(other.IpAllowList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IpAllowList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
