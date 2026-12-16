using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record Account
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "account";

    /// <summary>
    /// Unique identifier for the account
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// Parent account ID when this account is a sub account
    /// </summary>
    [JsonPropertyName("parent_account_id")]
    public required Guid? ParentAccountId { get; init; }

    /// <summary>
    /// When the account was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the account was last updated
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Account name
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
    /// Account description
    /// </summary>
    [JsonPropertyName("about")]
    public required string About
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Default open tracking setting
    /// </summary>
    [JsonPropertyName("track_opens")]
    public required bool TrackOpens { get; init; }

    /// <summary>
    /// Default click tracking setting
    /// </summary>
    [JsonPropertyName("track_clicks")]
    public required bool TrackClicks { get; init; }

    /// <summary>
    /// Whether to reject bad recipients
    /// </summary>
    [JsonPropertyName("reject_bad_recipients")]
    public required bool RejectBadRecipients { get; init; }

    /// <summary>
    /// Whether to reject mistyped recipients
    /// </summary>
    [JsonPropertyName("reject_mistyped_recipients")]
    public required bool RejectMistypedRecipients { get; init; }

    /// <summary>
    /// Default message metadata retention in days
    /// </summary>
    [JsonPropertyName("message_metadata_retention")]
    public required int MessageMetadataRetention { get; init; }

    /// <summary>
    /// Default message data retention in days
    /// </summary>
    [JsonPropertyName("message_data_retention")]
    public required int MessageDataRetention { get; init; }

    /// <summary>
    /// Account owner user ID
    /// </summary>
    [JsonPropertyName("owner_id")]
    public required Guid OwnerId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
