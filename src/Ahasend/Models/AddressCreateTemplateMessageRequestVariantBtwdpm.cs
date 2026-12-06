using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

/// <summary>
/// If provided, the reply-to header in headers must not be provided. When the request has neither, the template's reply-to is used.
/// </summary>
public record AddressCreateTemplateMessageRequestVariantBtwdpm
{
    /// <summary>
    /// The email address. A <c>from</c> address must be on a domain defined in your account with valid DNS records.
    /// </summary>
    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display name shown with the address. It can hold any Unicode text; the API encodes it for the header. On a send with substitutions or a template, a name with non-ASCII text can use <c>{{ name }}</c> references only; other template syntax in it is refused.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
