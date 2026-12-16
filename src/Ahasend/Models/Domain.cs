using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record Domain
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "domain";

    /// <summary>
    /// Unique identifier for the domain
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// When the domain was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the domain was last updated
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The domain name
    /// </summary>
    [JsonPropertyName("domain")]
    public required string DomainValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Account ID this domain belongs to
    /// </summary>
    [JsonPropertyName("account_id")]
    public required Guid AccountId { get; init; }

    /// <summary>
    /// DNS records required for domain verification
    /// </summary>
    [JsonPropertyName("dns_records")]
    public required IReadOnlyList<DnsRecord> DnsRecords
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When DNS records were last checked
    /// </summary>
    [JsonPropertyName("last_dns_check_at")]
    public required DateTimeOffset? LastDnsCheckAt { get; init; }

    /// <summary>
    /// Whether all required DNS records are properly configured
    /// </summary>
    [JsonPropertyName("dns_valid")]
    public required bool DnsValid { get; init; }

    /// <summary>
    /// Custom tracking subdomain. Null means the account or product default is used. Applies to both manual-DNS and managed-DNS domains.
    /// </summary>
    [JsonPropertyName("tracking_subdomain")]
    public required string? TrackingSubdomain { get; init; }

    /// <summary>
    /// Custom return-path subdomain. Null means the account or product default is used. Applies to both manual-DNS and managed-DNS domains.
    /// </summary>
    [JsonPropertyName("return_path_subdomain")]
    public required string? ReturnPathSubdomain { get; init; }

    /// <summary>
    /// Custom subscription management subdomain. Null means the account or product default is used. Applies to both manual-DNS and managed-DNS domains.
    /// </summary>
    [JsonPropertyName("subscription_subdomain")]
    public required string? SubscriptionSubdomain { get; init; }

    /// <summary>
    /// Custom media subdomain. Null means the account or product default is used. Applies to both manual-DNS and managed-DNS domains.
    /// </summary>
    [JsonPropertyName("media_subdomain")]
    public required string? MediaSubdomain { get; init; }

    /// <summary>
    /// Custom DKIM rotation interval in days. Null means the account default is used. Only supported for managed DNS domains.
    /// </summary>
    [JsonPropertyName("dkim_rotation_interval_days")]
    public required int? DkimRotationIntervalDays { get; init; }

    /// <summary>
    /// Per-domain DKIM selector override. Null means no per-domain override is set.
    /// <para>
    /// This reports the configured per-domain override only, not the effective selector used for DKIM signing. The effective selector is resolved separately and can differ — for example, a selector locked after DNS verification takes precedence over this override.
    /// </para>
    /// </summary>
    [JsonPropertyName("dkim_selector")]
    public required string? DkimSelector { get; init; }

    /// <summary>
    /// Whether the standby DKIM slot is ready for rotation.
    /// </summary>
    [JsonPropertyName("rotation_ready")]
    public required bool RotationReady { get; init; }

    /// <summary>
    /// Optional recipient address for delivery status notifications.
    /// </summary>
    [JsonPropertyName("dsn_recipient")]
    public required string? DsnRecipient { get; init; }

    /// <summary>
    /// The type of email that you send from the domain. The sending type affects your deliverability. Marketing email from a transactional domain can get your account paused.
    /// </summary>
    [JsonPropertyName("sending_type")]
    public required SendingTypeDomain SendingType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether sending from the domain is paused. While the domain is paused, new email from it is refused, and you cannot delete or rename it. Your other domains continue to send.
    /// </summary>
    [JsonPropertyName("paused")]
    public required bool Paused { get; init; }

    /// <summary>
    /// When sending from the domain was paused. Null when the domain is not paused.
    /// </summary>
    [JsonPropertyName("paused_at")]
    public required DateTimeOffset? PausedAt { get; init; }

    /// <summary>
    /// The reason of the pause. Null when the domain is not paused.
    /// <list type="bullet">
    ///   <item><description><c>bounce_rate</c>: too many recent emails from the domain bounced.</description></item>
    /// </list>
    /// </summary>
    [JsonPropertyName("pause_reason")]
    public required string? PauseReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Domain? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Id.ValueEquals(other.Id)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && DomainValue.ValueEquals(other.DomainValue)
            && AccountId.ValueEquals(other.AccountId)
            && DnsRecords.ValueEquals(other.DnsRecords)
            && LastDnsCheckAt.ValueEquals(other.LastDnsCheckAt)
            && DnsValid.ValueEquals(other.DnsValid)
            && TrackingSubdomain.ValueEquals(other.TrackingSubdomain)
            && ReturnPathSubdomain.ValueEquals(other.ReturnPathSubdomain)
            && SubscriptionSubdomain.ValueEquals(other.SubscriptionSubdomain)
            && MediaSubdomain.ValueEquals(other.MediaSubdomain)
            && DkimRotationIntervalDays.ValueEquals(other.DkimRotationIntervalDays)
            && DkimSelector.ValueEquals(other.DkimSelector)
            && RotationReady.ValueEquals(other.RotationReady)
            && DsnRecipient.ValueEquals(other.DsnRecipient)
            && SendingType.ValueEquals(other.SendingType)
            && Paused.ValueEquals(other.Paused)
            && PausedAt.ValueEquals(other.PausedAt)
            && PauseReason.ValueEquals(other.PauseReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Id);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(DomainValue);
        hash.AddValue(AccountId);
        hash.AddValue(DnsRecords);
        hash.AddValue(LastDnsCheckAt);
        hash.AddValue(DnsValid);
        hash.AddValue(TrackingSubdomain);
        hash.AddValue(ReturnPathSubdomain);
        hash.AddValue(SubscriptionSubdomain);
        hash.AddValue(MediaSubdomain);
        hash.AddValue(DkimRotationIntervalDays);
        hash.AddValue(DkimSelector);
        hash.AddValue(RotationReady);
        hash.AddValue(DsnRecipient);
        hash.AddValue(SendingType);
        hash.AddValue(Paused);
        hash.AddValue(PausedAt);
        hash.AddValue(PauseReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
