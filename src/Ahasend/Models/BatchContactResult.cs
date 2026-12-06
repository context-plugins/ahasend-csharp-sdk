using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record BatchContactResult
{
    [JsonPropertyName("position")]
    [Minimum(0)]
    public required int Position { get; init; }

    /// <summary>
    /// Normalized input email, or empty when the input email was not a string
    /// </summary>
    [JsonPropertyName("email")]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outcome")]
    public required Outcome Outcome
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Public contact projection. Attribute reads are legacy-safe: values can
    /// contain null, booleans, numbers, strings, arrays, or nested objects even
    /// though new writes accept only canonical dashboard-defined values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public Contact? Contact { get; init; }

    /// <summary>
    /// Caller-safe reason present only for failed records
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }
}
