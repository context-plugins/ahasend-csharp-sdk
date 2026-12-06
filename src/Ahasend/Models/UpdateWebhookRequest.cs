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

/// <summary>
/// Partial update. Omitted and null scalar fields leave their stored values
/// unchanged. Domain transition rules depend on the webhook's existing
/// scope and are described on <c>domains</c>.
/// </summary>
public record UpdateWebhookRequest
{
    /// <summary>
    /// Webhook name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [MaxLength(255)]
    public string? Name { get; init; }

    /// <summary>
    /// Webhook URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public string? Url { get; init; }

    /// <summary>
    /// Whether the webhook is enabled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// Trigger on message reception
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_reception")]
    public bool? OnReception { get; init; }

    /// <summary>
    /// Trigger on message delivery
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_delivered")]
    public bool? OnDelivered { get; init; }

    /// <summary>
    /// Trigger on transient errors
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_transient_error")]
    public bool? OnTransientError { get; init; }

    /// <summary>
    /// Trigger on permanent failures
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_failed")]
    public bool? OnFailed { get; init; }

    /// <summary>
    /// Trigger on bounces
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_bounced")]
    public bool? OnBounced { get; init; }

    /// <summary>
    /// Trigger on suppressions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_suppressed")]
    public bool? OnSuppressed { get; init; }

    /// <summary>
    /// Trigger on opens
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_opened")]
    public bool? OnOpened { get; init; }

    /// <summary>
    /// Trigger on clicks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_clicked")]
    public bool? OnClicked { get; init; }

    /// <summary>
    /// Trigger on suppression creation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_suppression_created")]
    public bool? OnSuppressionCreated { get; init; }

    /// <summary>
    /// Trigger on DNS errors
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_dns_error")]
    public bool? OnDnsError { get; init; }

    /// <summary>
    /// Webhook scope. Omit or send null to keep the current scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scope")]
    public ScopeUpdateWebhookRequest? Scope { get; init; }

    /// <summary>
    /// Omit or send null to leave domain associations unchanged. An array
    /// replaces associations when the resulting scope is <c>scoped</c>; <c>[]</c>
    /// explicitly clears them. Changing a global webhook to <c>scoped</c>
    /// requires a non-empty array in the same request and otherwise
    /// returns HTTP 400. Changing to <c>global</c> clears all associations;
    /// supplied domains are ignored when the resulting scope is global.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domains")]
    public IReadOnlyList<string>? Domains { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateWebhookRequest? other)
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
