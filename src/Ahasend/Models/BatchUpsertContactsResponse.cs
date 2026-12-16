using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

public record BatchUpsertContactsResponse
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "list";

    [JsonPropertyName("created")]
    [Minimum(0)]
    public required int Created { get; init; }

    [JsonPropertyName("updated")]
    [Minimum(0)]
    public required int Updated { get; init; }

    [JsonPropertyName("failed")]
    [Minimum(0)]
    public required int Failed { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<BatchContactResult> Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual bool Equals(BatchUpsertContactsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Created.ValueEquals(other.Created)
            && Updated.ValueEquals(other.Updated)
            && Failed.ValueEquals(other.Failed)
            && Data.ValueEquals(other.Data);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Created);
        hash.AddValue(Updated);
        hash.AddValue(Failed);
        hash.AddValue(Data);

        return hash.ToHashCode();
    }
}
