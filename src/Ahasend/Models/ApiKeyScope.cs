using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record ApiKeyScope
{
    /// <summary>
    /// Unique identifier for the scope
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// When the scope was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the scope was last updated
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// ID of the API key this scope belongs to
    /// </summary>
    [JsonPropertyName("api_key_id")]
    public required Guid ApiKeyId { get; init; }

    /// <summary>
    /// The scope string
    /// </summary>
    [JsonPropertyName("scope")]
    public required string Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Domain ID for domain-specific scopes; always present and null for non-domain scopes
    /// </summary>
    [JsonPropertyName("domain_id")]
    public required Guid? DomainId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
