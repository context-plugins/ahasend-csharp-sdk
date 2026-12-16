using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// A recipient of a campaign.
/// </summary>
public record CampaignRecipient
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "campaign_recipient";

    /// <summary>
    /// Contact ID
    /// </summary>
    [JsonPropertyName("contact_id")]
    public required Guid ContactId { get; init; }

    /// <summary>
    /// The address the campaign sent to
    /// </summary>
    [JsonPropertyName("email")]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Name of the list the contact was sent to from
    /// </summary>
    [JsonPropertyName("list_name")]
    public required string ListName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status, under the name the dashboard's report shows, as a key of <c>by_status</c>
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The bounce classification. Null when it has none.
    /// </summary>
    [JsonPropertyName("bounce_classification")]
    public required string? BounceClassification { get; init; }

    /// <summary>
    /// The bounce reason. Null when it has none.
    /// </summary>
    [JsonPropertyName("bounce_reason")]
    public required string? BounceReason { get; init; }

    /// <summary>
    /// The receiving server's bounce message. Null when it has none.
    /// </summary>
    [JsonPropertyName("bounce_message")]
    public required string? BounceMessage { get; init; }

    /// <summary>
    /// Delivery attempts
    /// </summary>
    [JsonPropertyName("attempts")]
    public required int Attempts { get; init; }

    /// <summary>
    /// When the recipient was added to the send
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the recipient last changed
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
