using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record UpdateApiKeyRequestUpdateSubAccountApiKey
{
    [JsonPropertyName("scopes")]
    public required IReadOnlyList<JsonElement> Scopes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateApiKeyRequestUpdateSubAccountApiKey? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Scopes.ValueEquals(other.Scopes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Scopes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
