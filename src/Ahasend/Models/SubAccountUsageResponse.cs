using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record SubAccountUsageResponse
{
    [JsonPropertyName("billing_period")]
    public required BillingPeriod BillingPeriod
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Currency code used for cost allocation
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Method used to allocate the pooled parent invoice cost
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("allocation_method")]
    public string AllocationMethod { get; private init; } = "proportional";

    /// <summary>
    /// Disclaimer explaining that allocated cost is not standalone sub-account pricing
    /// </summary>
    [JsonPropertyName("allocation_note")]
    public required string AllocationNote
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("parent")]
    public required Parent Parent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Per-sub-account usage and allocated cost
    /// </summary>
    [JsonPropertyName("sub_accounts")]
    public required IReadOnlyList<SubAccountSubAccountUsageResponse> SubAccounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Aggregated usage from sub accounts deleted during the period; still billed to the parent and not identified individually
    /// </summary>
    [JsonPropertyName("removed_sub_accounts")]
    public required SubAccountUsageBreakdownSubAccountUsageResponse RemovedSubAccounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("total")]
    public required SubAccountUsageBreakdown Total
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SubAccountUsageResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BillingPeriod.ValueEquals(other.BillingPeriod)
            && Currency.ValueEquals(other.Currency)
            && AllocationMethod.ValueEquals(other.AllocationMethod)
            && AllocationNote.ValueEquals(other.AllocationNote)
            && Parent.ValueEquals(other.Parent)
            && SubAccounts.ValueEquals(other.SubAccounts)
            && RemovedSubAccounts.ValueEquals(other.RemovedSubAccounts)
            && Total.ValueEquals(other.Total)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BillingPeriod);
        hash.AddValue(Currency);
        hash.AddValue(AllocationMethod);
        hash.AddValue(AllocationNote);
        hash.AddValue(Parent);
        hash.AddValue(SubAccounts);
        hash.AddValue(RemovedSubAccounts);
        hash.AddValue(Total);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
