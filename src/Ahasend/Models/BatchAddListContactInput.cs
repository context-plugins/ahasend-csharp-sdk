using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

/// <summary>
/// Names exactly one of <c>email</c> or <c>id</c>; a null names neither. No contact
/// is created here.
/// <para>
/// None of that is a request-level rejection, which is why it is stated
/// here rather than constrained above: an entry that names neither
/// identifier, names both, or carries any other property is reported
/// <c>invalid</c> at its own position inside a 200, and one naming nobody in
/// this account is reported <c>not_found</c>.
/// </para>
/// </summary>
public record BatchAddListContactInput
{
    /// <summary>
    /// Contact email; trimmed and lowercased before duplicates are counted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    /// <summary>
    /// Contact ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
