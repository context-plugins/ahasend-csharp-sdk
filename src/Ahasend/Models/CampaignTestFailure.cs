using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// An address the mail server refused.
/// </summary>
public record CampaignTestFailure
{
    /// <summary>
    /// The address as the mail server reported it, which can be one the request did not hold.
    /// </summary>
    [JsonPropertyName("email")]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Why the address was refused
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
