using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record SuspendSubAccountRequest
{
    /// <summary>
    /// Reason for the pause. When this call starts the pause, the dashboard of the sub account shows it as a note.
    /// </summary>
    [JsonPropertyName("reason")]
    [StringLength(500, MinimumLength = 1)]
    public required string Reason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
