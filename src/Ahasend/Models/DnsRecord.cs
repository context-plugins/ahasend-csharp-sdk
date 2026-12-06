using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record DnsRecord
{
    /// <summary>
    /// DNS record type (e.g., CNAME, TXT, MX)
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Human-readable DNS record label
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    /// <summary>
    /// DNS record host/name
    /// </summary>
    [JsonPropertyName("host")]
    public required string Host
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// DNS record content/value
    /// </summary>
    [JsonPropertyName("content")]
    public required string Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether this DNS record is required for domain verification
    /// </summary>
    [JsonPropertyName("required")]
    public required bool Required { get; init; }

    /// <summary>
    /// Whether this DNS record has been propagated and verified
    /// </summary>
    [JsonPropertyName("propagated")]
    public required bool Propagated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
