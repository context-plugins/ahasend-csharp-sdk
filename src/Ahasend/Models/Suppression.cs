using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

public record Suppression
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "suppression";

    /// <summary>
    /// Unique identifier for the suppression
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// When the suppression was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// Suppressed email address
    /// </summary>
    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Domain for which the email is suppressed
    /// </summary>
    [JsonPropertyName("domain")]
    public required string Domain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Reason for suppression
    /// </summary>
    [JsonPropertyName("reason")]
    public required string Reason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether a bulk wipe must keep this suppression. Read-only. True when
    /// AhaSend recorded the recipient's own decision -- they unsubscribed, or they
    /// reported a message as spam. It is not derived from the <c>reason</c> you send:
    /// suppressions you create yourself are never protected, whatever reason they
    /// carry, so your own wipe can always clear them. Suppressions predating this
    /// field are also protected when they record a complaint under the earlier
    /// <c>FBL Abuse Report</c> spelling, which nothing writes any more. It says nothing
    /// about whether the address can be mailed, which <c>expires_at</c> alone answers,
    /// and it does not exempt the row from expiring.
    /// </summary>
    [JsonPropertyName("protected")]
    public required bool Protected { get; init; }

    /// <summary>
    /// When the suppression expires
    /// </summary>
    [JsonPropertyName("expires_at")]
    public required DateTimeOffset ExpiresAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
