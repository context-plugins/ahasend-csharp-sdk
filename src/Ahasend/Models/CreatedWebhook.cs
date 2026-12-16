using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record CreatedWebhook
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "webhook";

    /// <summary>
    /// Unique identifier for the webhook
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// When the webhook was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the webhook was last updated
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Webhook name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Webhook URL
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether the webhook is enabled
    /// </summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    /// Trigger on message reception
    /// </summary>
    [JsonPropertyName("on_reception")]
    public required bool OnReception { get; init; }

    /// <summary>
    /// Trigger on message delivery
    /// </summary>
    [JsonPropertyName("on_delivered")]
    public required bool OnDelivered { get; init; }

    /// <summary>
    /// Trigger on transient errors
    /// </summary>
    [JsonPropertyName("on_transient_error")]
    public required bool OnTransientError { get; init; }

    /// <summary>
    /// Trigger on permanent failures
    /// </summary>
    [JsonPropertyName("on_failed")]
    public required bool OnFailed { get; init; }

    /// <summary>
    /// Trigger on bounces
    /// </summary>
    [JsonPropertyName("on_bounced")]
    public required bool OnBounced { get; init; }

    /// <summary>
    /// Trigger on suppressions
    /// </summary>
    [JsonPropertyName("on_suppressed")]
    public required bool OnSuppressed { get; init; }

    /// <summary>
    /// Trigger on opens
    /// </summary>
    [JsonPropertyName("on_opened")]
    public required bool OnOpened { get; init; }

    /// <summary>
    /// Trigger on clicks
    /// </summary>
    [JsonPropertyName("on_clicked")]
    public required bool OnClicked { get; init; }

    /// <summary>
    /// Trigger on suppression creation
    /// </summary>
    [JsonPropertyName("on_suppression_created")]
    public required bool OnSuppressionCreated { get; init; }

    /// <summary>
    /// Trigger on DNS errors
    /// </summary>
    [JsonPropertyName("on_dns_error")]
    public required bool OnDnsError { get; init; }

    /// <summary>
    /// Webhook scope
    /// </summary>
    [JsonPropertyName("scope")]
    public required ScopeAhaSendApiV2WebhooksApi Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Domains this webhook applies to. Always present; global webhooks return an empty array.
    /// </summary>
    [JsonPropertyName("domains")]
    public required IReadOnlyList<string> Domains
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of successful calls
    /// </summary>
    [JsonPropertyName("success_count")]
    [Minimum(0)]
    public required int SuccessCount { get; init; }

    /// <summary>
    /// Number of unsuccessful calls
    /// </summary>
    [JsonPropertyName("error_count")]
    [Minimum(0)]
    public required int ErrorCount { get; init; }

    /// <summary>
    /// Number of consecutive failed calls. Reset to zero by the next
    /// successful call.
    /// </summary>
    [JsonPropertyName("errors_since_last_success")]
    [Minimum(0)]
    public required int ErrorsSinceLastSuccess { get; init; }

    /// <summary>
    /// When the webhook was last called
    /// </summary>
    [JsonPropertyName("last_request_at")]
    public required DateTimeOffset? LastRequestAt { get; init; }

    /// <summary>
    /// Webhook signing secret. Returned only when the webhook is created.
    /// </summary>
    [JsonPropertyName("secret")]
    public required string Secret
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreatedWebhook? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Id.ValueEquals(other.Id)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Name.ValueEquals(other.Name)
            && Url.ValueEquals(other.Url)
            && Enabled.ValueEquals(other.Enabled)
            && OnReception.ValueEquals(other.OnReception)
            && OnDelivered.ValueEquals(other.OnDelivered)
            && OnTransientError.ValueEquals(other.OnTransientError)
            && OnFailed.ValueEquals(other.OnFailed)
            && OnBounced.ValueEquals(other.OnBounced)
            && OnSuppressed.ValueEquals(other.OnSuppressed)
            && OnOpened.ValueEquals(other.OnOpened)
            && OnClicked.ValueEquals(other.OnClicked)
            && OnSuppressionCreated.ValueEquals(other.OnSuppressionCreated)
            && OnDnsError.ValueEquals(other.OnDnsError)
            && Scope.ValueEquals(other.Scope)
            && Domains.ValueEquals(other.Domains)
            && SuccessCount.ValueEquals(other.SuccessCount)
            && ErrorCount.ValueEquals(other.ErrorCount)
            && ErrorsSinceLastSuccess.ValueEquals(other.ErrorsSinceLastSuccess)
            && LastRequestAt.ValueEquals(other.LastRequestAt)
            && Secret.ValueEquals(other.Secret)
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
        hash.AddValue(Name);
        hash.AddValue(Url);
        hash.AddValue(Enabled);
        hash.AddValue(OnReception);
        hash.AddValue(OnDelivered);
        hash.AddValue(OnTransientError);
        hash.AddValue(OnFailed);
        hash.AddValue(OnBounced);
        hash.AddValue(OnSuppressed);
        hash.AddValue(OnOpened);
        hash.AddValue(OnClicked);
        hash.AddValue(OnSuppressionCreated);
        hash.AddValue(OnDnsError);
        hash.AddValue(Scope);
        hash.AddValue(Domains);
        hash.AddValue(SuccessCount);
        hash.AddValue(ErrorCount);
        hash.AddValue(ErrorsSinceLastSuccess);
        hash.AddValue(LastRequestAt);
        hash.AddValue(Secret);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
