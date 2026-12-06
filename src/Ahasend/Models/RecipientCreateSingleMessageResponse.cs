using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;
using Ahasend.Core.Validation;
using Ahasend.Core.Validation.Attributes;

namespace Ahasend.Models;

public record RecipientCreateSingleMessageResponse
{
    /// <summary>
    /// Recipient email address
    /// </summary>
    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Display name for the recipient. It can hold any Unicode text; the API encodes it for the header. On a send with substitutions or a template, a name with non-ASCII text can use <c>{{ name }}</c> references only; other template syntax in it is refused.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Substitution data for the recipient. Used with jinja2 templating language for dynamic content. In the HTML and AMP bodies, values are HTML-escaped; write <c>{{ name|safe }}</c> to insert a value as HTML. The subject, the headers and the text body get values as they are. On a template send, to fill a <c>list</c> variable, send an array; the template's <c>variables</c> show the fields each element needs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("substitutions")]
    public IReadOnlyDictionary<string, JsonElement>? Substitutions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecipientCreateSingleMessageResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Email.ValueEquals(other.Email)
            && Name.ValueEquals(other.Name)
            && Substitutions.ValueEquals(other.Substitutions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Email);
        hash.AddValue(Name);
        hash.AddValue(Substitutions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
