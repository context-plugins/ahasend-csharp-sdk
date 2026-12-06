using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// A refusal. A campaign with issues is refused with <c>campaign is not ready to send</c> and the issues that block the request; every other refusal has only <c>message</c>.
/// </summary>
public record CampaignNotReadyError
{
    /// <summary>
    /// Error message
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The issues that block the request, in the order of <c>CampaignIssue</c>. For a test, every issue but <c>unsubscribe_link_missing</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issues")]
    public IReadOnlyList<CampaignIssue>? Issues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CampaignNotReadyError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Message.ValueEquals(other.Message)
            && Issues.ValueEquals(other.Issues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Message);
        hash.AddValue(Issues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
