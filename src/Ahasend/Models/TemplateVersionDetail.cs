using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record TemplateVersionDetail
{
    /// <summary>
    /// Object type identifier
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "template_version";

    /// <summary>
    /// Version ID
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// The version number, counted from 1 for each template
    /// </summary>
    [JsonPropertyName("version")]
    public required int Version { get; init; }

    /// <summary>
    /// When the version was published
    /// </summary>
    [JsonPropertyName("published_at")]
    public required DateTimeOffset PublishedAt { get; init; }

    /// <summary>
    /// Who published the version. Null when this is not known, as for versions made before versions recorded it, or when the user or API key was deleted for good.
    /// </summary>
    [JsonPropertyName("published_by")]
    public required TemplatePublisher? PublishedBy { get; init; }

    /// <summary>
    /// The version's subject
    /// </summary>
    [JsonPropertyName("subject")]
    public required string Subject
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version's preview text
    /// </summary>
    [JsonPropertyName("preheader")]
    public required string Preheader
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Every variable the version uses, as saved when the version was
    /// published. A version published before kinds were recorded shows
    /// every variable as <c>value</c>, with no <c>item_fields</c>; save and
    /// publish the template again to get a version that records them.
    /// </summary>
    [JsonPropertyName("variables")]
    public required IReadOnlyList<TemplateVariable> Variables
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version's default sender. Null when it has none.
    /// </summary>
    [JsonPropertyName("from")]
    public required Address? From { get; init; }

    /// <summary>
    /// The version's default reply-to address. Null when it has none. Its <c>name</c> is always empty.
    /// </summary>
    [JsonPropertyName("reply_to")]
    public required Address? ReplyTo { get; init; }

    /// <summary>
    /// The version's content. Null when the version has no body.
    /// </summary>
    [JsonPropertyName("content")]
    public required TemplateContent? Content { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TemplateVersionDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Id.ValueEquals(other.Id)
            && Version.ValueEquals(other.Version)
            && PublishedAt.ValueEquals(other.PublishedAt)
            && PublishedBy.ValueEquals(other.PublishedBy)
            && Subject.ValueEquals(other.Subject)
            && Preheader.ValueEquals(other.Preheader)
            && Variables.ValueEquals(other.Variables)
            && From.ValueEquals(other.From)
            && ReplyTo.ValueEquals(other.ReplyTo)
            && Content.ValueEquals(other.Content)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Id);
        hash.AddValue(Version);
        hash.AddValue(PublishedAt);
        hash.AddValue(PublishedBy);
        hash.AddValue(Subject);
        hash.AddValue(Preheader);
        hash.AddValue(Variables);
        hash.AddValue(From);
        hash.AddValue(ReplyTo);
        hash.AddValue(Content);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
