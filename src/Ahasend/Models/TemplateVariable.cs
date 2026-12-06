using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

public record TemplateVariable
{
    /// <summary>
    /// Variable name as the design writes it, for example <c>first_name</c>
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether each recipient of a send has to supply a value for this
    /// variable. A variable the design wraps in a fallback is not required.
    /// <para>
    /// <c>email</c> and <c>unsubscribe_url</c> are never required: the send
    /// supplies them for each recipient and replaces a value the
    /// recipient gives. <c>email</c> is the recipient's address.
    /// <c>unsubscribe_url</c> is a link made for the recipient, and the
    /// message then carries <c>List-Unsubscribe</c> and
    /// <c>List-Unsubscribe-Post</c> headers for it; a <c>List-Unsubscribe</c> or
    /// <c>List-Unsubscribe-Post</c> in the request's <c>headers</c> is dropped.
    /// </para>
    /// </summary>
    [JsonPropertyName("required")]
    public required bool Required { get; init; }

    /// <summary>
    /// What kind of value to send for this variable.
    /// <para>
    /// - <c>value</c>: text or a number that appears in the email, such as a
    ///   first name.
    /// - <c>condition</c>: used only to decide whether a part of the email is
    ///   shown, for example "show this section if <c>vip</c> is set". It never
    ///   appears in the email. To make it set, send a value that is not
    ///   empty, such as <c>true</c> or <c>"yes"</c>. To make it not set, leave it
    ///   out or send <c>""</c>, <c>false</c>, <c>0</c>, <c>null</c>, <c>[]</c> or <c>{}</c>. The strings
    ///   <c>"false"</c> and <c>"0"</c> are not empty, so they make it set. A rule
    ///   can also compare it, for example "show this section if <c>plan</c>
    ///   equals <c>gold</c>"; then send a value that meets the rule to show
    ///   the section.
    /// - <c>list</c>: an array. A section of the email is repeated once for
    ///   each element, for example one row per product in an order.
    ///   <c>item_fields</c> names the fields each element should have.
    /// </para>
    /// </summary>
    [JsonPropertyName("kind")]
    public required Kind Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Only for a <c>list</c> variable. The fields the repeated section uses
    /// from each element. Send each element as an object with these
    /// fields. A field an element does not have is taken from the
    /// variable of the same name in <c>substitutions</c>, if there is one.
    /// <para>
    /// For example, if <c>items</c> has <c>item_fields</c> <c>["name", "price"]</c>,
    /// send:
    /// </para>
    /// <code>
    /// {
    ///   "items": [
    ///     {"name": "Linen shirt", "price": "€49"},
    ///     {"name": "Canvas tote", "price": "€19"}
    ///   ]
    /// }
    /// </code>
    /// <para>
    /// A section that shows each element as it is, such as a list of
    /// tags, uses the field <c>value</c>. If <c>item_fields</c> is <c>["value"]</c>, you
    /// can send plain values, such as <c>["new", "sale"]</c>. Empty when the
    /// section uses nothing from its elements: send one element, of any
    /// kind, for each time the section repeats.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("item_fields")]
    public IReadOnlyList<string>? ItemFields { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TemplateVariable? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Required.ValueEquals(other.Required)
            && Kind.ValueEquals(other.Kind)
            && ItemFields.ValueEquals(other.ItemFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Required);
        hash.AddValue(Kind);
        hash.AddValue(ItemFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
