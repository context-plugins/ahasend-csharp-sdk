using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;

namespace Ahasend.Models;

public record PaginatedContactListsResponse
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "list";

    [JsonPropertyName("data")]
    public required IReadOnlyList<ContactList> Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("pagination")]
    public required ContactPagination Pagination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual bool Equals(PaginatedContactListsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Data.ValueEquals(other.Data)
            && Pagination.ValueEquals(other.Pagination);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Data);
        hash.AddValue(Pagination);

        return hash.ToHashCode();
    }
}
