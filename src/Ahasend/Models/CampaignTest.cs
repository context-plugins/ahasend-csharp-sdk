using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// What a test send did.
/// </summary>
public record CampaignTest
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "campaign_test";

    /// <summary>
    /// The addresses the mail server accepted
    /// </summary>
    [JsonPropertyName("sent_to")]
    public required IReadOnlyList<string> SentTo
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The addresses the mail server refused
    /// </summary>
    [JsonPropertyName("failed")]
    public required IReadOnlyList<CampaignTestFailure> Failed
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// True when the mail server took the request but its answer could not be read. The test may have gone out; <c>sent_to</c> and <c>failed</c> are empty. Check the inboxes before you send another.
    /// </summary>
    [JsonPropertyName("result_unknown")]
    public required bool ResultUnknown { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CampaignTest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && SentTo.ValueEquals(other.SentTo)
            && Failed.ValueEquals(other.Failed)
            && ResultUnknown.ValueEquals(other.ResultUnknown)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(SentTo);
        hash.AddValue(Failed);
        hash.AddValue(ResultUnknown);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
