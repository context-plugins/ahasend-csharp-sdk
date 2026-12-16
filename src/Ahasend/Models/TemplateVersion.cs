using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// One published version of a template, without its content.
/// </summary>
public record TemplateVersion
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
