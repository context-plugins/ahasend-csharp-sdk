using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

public record CreateSubAccountRequest
{
    /// <summary>
    /// Human-readable name for the sub account; leading and trailing whitespace is trimmed and the result must not be blank
    /// </summary>
    [JsonPropertyName("name")]
    [StringLength(255, MinimumLength = 1)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Account website. A domain such as <c>acme.com</c>, or an http(s) URL such as <c>https://acme.com</c>, which is reduced to its host before it is stored
    /// </summary>
    [JsonPropertyName("website")]
    [MaxLength(255)]
    public required string Website
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional monthly cap; 0 means no cap
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monthly_credit")]
    [Minimum(0)]
    [Maximum(1000000000)]
    public long? MonthlyCredit { get; init; } = 0L;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
