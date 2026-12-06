using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models;

/// <summary>
/// Parsed message content. Omitted when message content is unavailable.
/// </summary>
public record MessageContentParsedMessage
{
    /// <summary>
    /// Array of message content parts (text, HTML, etc.)
    /// </summary>
    [JsonPropertyName("parts")]
    public required IReadOnlyList<MessageContentPart> Parts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Array of message attachments
    /// </summary>
    [JsonPropertyName("attachments")]
    public required IReadOnlyList<MessageAttachment> Attachments
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Email headers as key-value pairs (values are arrays to handle multiple headers with same name)
    /// </summary>
    [JsonPropertyName("headers")]
    public required IReadOnlyDictionary<string, JsonElement> Headers
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MessageContentParsedMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Parts.ValueEquals(other.Parts)
            && Attachments.ValueEquals(other.Attachments)
            && Headers.ValueEquals(other.Headers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Parts);
        hash.AddValue(Attachments);
        hash.AddValue(Headers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
