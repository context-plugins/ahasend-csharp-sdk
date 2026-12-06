using System;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;
using Ahasend.Models.Enums;

namespace Ahasend.Models;

/// <summary>
/// A reason the campaign cannot be sent yet.
/// </summary>
public record CampaignIssue
{
    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>sender_missing</c>: the campaign has no complete sender, or its domain was deleted.</description></item>
    ///   <item><description><c>lists_missing</c>: the campaign has no list that still exists.</description></item>
    ///   <item><description><c>subject_missing</c>: the campaign has no subject.</description></item>
    ///   <item><description><c>preheader_missing</c>: the campaign has no preview text.</description></item>
    ///   <item><description><c>design_missing</c>: the campaign has no design, or its design has no HTML.</description></item>
    ///   <item><description><c>text_broken</c>: the subject, the preview text or the design holds template syntax that cannot be rendered, so every message would fail.</description></item>
    ///   <item><description><c>text_unchecked</c>: the subject, the preview text and the design could not be checked right now. Nothing is wrong with them that is known; try again in a moment. Under load it can come and go between reads.</description></item>
    ///   <item><description><c>unsubscribe_link_missing</c>: the HTML does not use <c>{{ unsubscribe_url }}</c>, with or without filters.</description></item>
    /// </list>
    /// </summary>
    [JsonPropertyName("code")]
    public required Code Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What to do, in the words the dashboard uses.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
