using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

public record BatchAddListContactsResponse
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "list";

    /// <summary>
    /// Entries whose membership this request created
    /// </summary>
    [JsonPropertyName("added")]
    [Minimum(0)]
    public required int Added { get; init; }

    /// <summary>
    /// Entries reported <c>already_member</c>
    /// </summary>
    [JsonPropertyName("skipped")]
    [Minimum(0)]
    public required int Skipped { get; init; }

    /// <summary>
    /// Entries reported <c>not_found</c> or <c>invalid</c>
    /// </summary>
    [JsonPropertyName("failed")]
    [Minimum(0)]
    public required int Failed { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<BatchListContactResult> Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual bool Equals(BatchAddListContactsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Added.ValueEquals(other.Added)
            && Skipped.ValueEquals(other.Skipped)
            && Failed.ValueEquals(other.Failed)
            && Data.ValueEquals(other.Data);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Added);
        hash.AddValue(Skipped);
        hash.AddValue(Failed);
        hash.AddValue(Data);

        return hash.ToHashCode();
    }
}
