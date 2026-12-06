using System.Text.Json.Serialization;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

/// <summary>
/// Names at most <c>subscription_status</c>. An empty object is legal and names
/// no status: on a new membership that means <c>confirmed</c>, and on one that
/// already exists it leaves the stored status exactly as it is. A property
/// that is not writable is rejected with 400 naming it.
/// </summary>
public record UpsertListContactRequest
{
    /// <summary>
    /// Null and omission are one case and name no status. <c>complained</c> is
    /// the mailbox provider's verdict rather than the caller's and is
    /// rejected with 400.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscription_status")]
    public SubscriptionStatusUpsertListContactRequest? SubscriptionStatus { get; init; }
}
