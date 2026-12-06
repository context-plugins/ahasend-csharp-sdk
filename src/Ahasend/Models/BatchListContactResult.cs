using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

/// <summary>
/// One entry's outcome. <c>position</c> is the entry's index in the request
/// array and the only handle an entry that named no single identifier
/// carries.
/// </summary>
public record BatchListContactResult
{
    [JsonPropertyName("position")]
    [Minimum(0)]
    public required int Position { get; init; }

    /// <summary>
    /// The normalized input email, echoed only when the entry named one
    /// identifier and it decoded to a non-empty string. An entry whose
    /// <c>email</c> was not a string or was empty once trimmed, and one naming
    /// both identifiers, carry <c>position</c> alone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary>
    /// The input contact ID, echoed only when the entry named one that
    /// parsed as a UUID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

    /// <summary>
    /// <c>added</c> created the membership, <c>already_member</c> found one and left
    /// it untouched whatever its status, <c>not_found</c> matched no contact in
    /// this account, and <c>invalid</c> was decidable from the payload alone.
    /// </summary>
    [JsonPropertyName("outcome")]
    public required OutcomeAhaSendApiV2ListsApi Outcome
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The membership, present on <c>added</c> and on <c>already_member</c>, where
    /// it is the row as it stands.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("membership")]
    public ListContactBatchListContactResult? Membership { get; init; }

    /// <summary>
    /// Caller-safe reason present only on <c>not_found</c> and <c>invalid</c>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }
}
