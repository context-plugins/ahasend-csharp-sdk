using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;

namespace Ahasend.Models;

/// <summary>
/// The addresses to send a test to.
/// </summary>
public record TestCampaignRequest
{
    /// <summary>
    /// 1 to 5 addresses, counted after addresses that differ only in case are dropped. An entry may carry a display name, such as <c>Ann &lt;ann@example.com&gt;</c>; the test goes to the address alone.
    /// </summary>
    [JsonPropertyName("to")]
    [MinLength(1)]
    public required IReadOnlyList<string> To
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual bool Equals(TestCampaignRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return To.ValueEquals(other.To);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(To);

        return hash.ToHashCode();
    }
}
