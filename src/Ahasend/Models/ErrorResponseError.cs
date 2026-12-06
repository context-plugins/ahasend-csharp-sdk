using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// Human-readable API error. The server currently sends no stable machine
/// error code. In particular, clients must not parse <c>message</c> to
/// distinguish IP-allow-list, scope, ownership, plan, self-lockout,
/// suppression-duplicate, or other errors that share an HTTP status.
/// </summary>
public record ErrorResponseError
{
    /// <summary>
    /// Error description
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
