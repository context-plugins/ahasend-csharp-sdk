using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record CreateDomainRequest
{
    /// <summary>
    /// Fully qualified domain name
    /// </summary>
    [JsonPropertyName("domain")]
    [Format(FormatKind.Hostname)]
    public required string Domain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// DKIM Private Key for the domain. Only RSA keys with a minimum key size of 1024 bits are supported.
    /// <para>
    /// <b>Note:</b> This parameter is only supported on <see href="https://ahasend.com/partners">Platform Partner</see> accounts.
    /// </para>
    /// <para>
    /// &lt;Note&gt;Key size of at least 1024 bits is supported; 2048 bit keys are strongly recommended for improved security.&lt;/Note&gt;
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dkim_private_key")]
    public string? DkimPrivateKey { get; init; }

    /// <summary>
    /// Optional custom tracking subdomain. Omit to use the default on create. Applies to both manual-DNS and managed-DNS domains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tracking_subdomain")]
    public string? TrackingSubdomain { get; init; }

    /// <summary>
    /// Optional custom return-path subdomain. Omit to use the default on create. Applies to both manual-DNS and managed-DNS domains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("return_path_subdomain")]
    public string? ReturnPathSubdomain { get; init; }

    /// <summary>
    /// Optional custom subscription management subdomain. Omit to use the default on create. Applies to both manual-DNS and managed-DNS domains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscription_subdomain")]
    public string? SubscriptionSubdomain { get; init; }

    /// <summary>
    /// Optional custom media subdomain. Omit to use the default on create. Applies to both manual-DNS and managed-DNS domains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("media_subdomain")]
    public string? MediaSubdomain { get; init; }

    /// <summary>
    /// Optional custom DKIM rotation interval in days. Only supported for managed DNS domains on eligible plans.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dkim_rotation_interval_days")]
    public int? DkimRotationIntervalDays { get; init; }

    /// <summary>
    /// Optional custom DKIM selector for the domain. Omit, send null, or send an empty or whitespace-only string to use the default selector (no per-domain override); the value is trimmed before it is interpreted, so whitespace-only input is treated as empty.
    /// <para>
    /// When provided, it is normalized to lowercase and must be a single DNS label: 1-62 characters using lowercase letters, numbers, and hyphens only, without a leading or trailing hyphen.
    /// </para>
    /// <para>
    /// <b>Note:</b> This parameter is only supported on <see href="https://ahasend.com/partners">Platform Partner</see> accounts.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dkim_selector")]
    public string? DkimSelector { get; init; }

    /// <summary>
    /// The type of email that you send from the domain. Omit to create a transactional domain. Null and empty values are refused.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sending_type")]
    public SendingTypeCreateDomainRequest? SendingType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
