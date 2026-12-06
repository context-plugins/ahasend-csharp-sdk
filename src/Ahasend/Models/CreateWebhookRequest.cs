using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record CreateWebhookRequest
{
    /// <summary>
    /// Webhook name
    /// </summary>
    [JsonPropertyName("name")]
    [MaxLength(255)]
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
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; } = true;

    /// <summary>
    /// Trigger on message reception
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_reception")]
    public bool? OnReception { get; init; } = false;

    /// <summary>
    /// Trigger on message delivery
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_delivered")]
    public bool? OnDelivered { get; init; } = false;

    /// <summary>
    /// Trigger on transient errors
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_transient_error")]
    public bool? OnTransientError { get; init; } = false;

    /// <summary>
    /// Trigger on permanent failures
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_failed")]
    public bool? OnFailed { get; init; } = false;

    /// <summary>
    /// Trigger on bounces
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_bounced")]
    public bool? OnBounced { get; init; } = false;

    /// <summary>
    /// Trigger on suppressions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_suppressed")]
    public bool? OnSuppressed { get; init; } = false;

    /// <summary>
    /// Trigger on opens
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_opened")]
    public bool? OnOpened { get; init; } = false;

    /// <summary>
    /// Trigger on clicks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_clicked")]
    public bool? OnClicked { get; init; } = false;

    /// <summary>
    /// Trigger on suppression creation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_suppression_created")]
    public bool? OnSuppressionCreated { get; init; } = false;

    /// <summary>
    /// Trigger on DNS errors
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_dns_error")]
    public bool? OnDnsError { get; init; } = false;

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
    /// For <c>scoped</c>, a non-empty array is required. For <c>global</c>, this may
    /// be omitted, null, empty, or non-empty; supplied values are accepted
    /// but ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domains")]
    public IReadOnlyList<string>? Domains { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateWebhookRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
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
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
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
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
