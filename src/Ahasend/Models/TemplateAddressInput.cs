using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

/// <summary>
/// An address in a template write, in the shape a Template answers it.
/// </summary>
public record TemplateAddressInput
{
    /// <summary>
    /// The email address.
    /// </summary>
    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
