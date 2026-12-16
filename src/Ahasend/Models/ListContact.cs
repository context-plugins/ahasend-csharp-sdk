using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

/// <summary>
/// One contact's membership of one list. It carries no id of its own: a
/// membership is addressed by the <c>(list_id, contact_id)</c> pair.
/// </summary>
public record ListContact
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "list_contact";

    /// <summary>
    /// The list this membership is on
    /// </summary>
    [JsonPropertyName("list_id")]
    public required Guid ListId { get; init; }

    /// <summary>
    /// The contact this membership belongs to
    /// </summary>
    [JsonPropertyName("contact_id")]
    public required Guid ContactId { get; init; }

    /// <summary>
    /// The contact's normalized email address
    /// </summary>
    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Per-list consent, independent of the contact's account-wide
    /// <c>unsubscribed</c> flag. <c>complained</c> is the mailbox provider's verdict
    /// and is never writable.
    /// </summary>
    [JsonPropertyName("subscription_status")]
    public required SubscriptionStatus SubscriptionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When consent was given. Set when the membership becomes
    /// <c>confirmed</c> and left alone afterwards, so it records when consent
    /// was given rather than when it was last re-asserted.
    /// </summary>
    [JsonPropertyName("subscribed_at")]
    public required DateTimeOffset? SubscribedAt { get; init; }

    /// <summary>
    /// When the membership became <c>unsubscribed</c>, or when the complaint
    /// landed for a <c>complained</c> membership. Cleared when the membership
    /// becomes <c>confirmed</c> again.
    /// </summary>
    [JsonPropertyName("unsubscribed_at")]
    public required DateTimeOffset? UnsubscribedAt { get; init; }

    /// <summary>
    /// When the membership was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the membership was last updated
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The whole contact. Present only on `GET
    /// /v2/accounts/{account_id}/lists/{list_id}/contacts` with
    /// <c>include_contacts=true</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public ContactListContact? Contact { get; init; }

    /// <summary>
    /// The list this membership is on. Present only on `GET
    /// /v2/accounts/{account_id}/contacts/{id_or_email}/lists`.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("list")]
    public EmbeddedContactListListContact? List { get; init; }
}
