using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record SubAccount
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "sub_account";

    /// <summary>
    /// Unique identifier for the sub account
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// Parent account ID
    /// </summary>
    [JsonPropertyName("parent_account_id")]
    public required Guid ParentAccountId { get; init; }

    /// <summary>
    /// When the sub account was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// Sub account name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Account website, stored as a bare domain such as <c>acme.com</c>
    /// </summary>
    [JsonPropertyName("website")]
    [MaxLength(255)]
    public required string Website
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Current sub-account status
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAhaSendApiV2SubAccountsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional monthly cap; 0 means no cap
    /// </summary>
    [JsonPropertyName("monthly_credit")]
    [Minimum(0)]
    public required long MonthlyCredit { get; init; }

    /// <summary>
    /// Number of domains owned by the sub account
    /// </summary>
    [JsonPropertyName("domain_count")]
    [Minimum(0)]
    public required long DomainCount { get; init; }

    /// <summary>
    /// Number of direct members on the sub account
    /// </summary>
    [JsonPropertyName("member_count")]
    [Minimum(0)]
    public required long MemberCount { get; init; }

    /// <summary>
    /// Last recorded sub-account email activity
    /// </summary>
    [JsonPropertyName("last_activity_at")]
    public required DateTimeOffset? LastActivityAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
