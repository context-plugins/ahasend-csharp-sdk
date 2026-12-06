using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;

namespace Ahasend.Models;

public record BatchUpsertContactsRequest
{
    [JsonPropertyName("data")]
    [MinLength(1)]
    [MaxLength(1000)]
    public required IReadOnlyList<BatchUpsertContactInput> Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual bool Equals(BatchUpsertContactsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Data.ValueEquals(other.Data);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Data);

        return hash.ToHashCode();
    }
}
