using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

/// <summary>
/// The sender. Leave it out to send from the template's default sender. A <c>from</c> given here is used even when the template has a default sender, and it must have an <c>email</c>.
/// </summary>
public record AddressCreateTemplateMessageRequest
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
