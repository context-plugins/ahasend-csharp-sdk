using System.Text.Json.Serialization;
using Ahasend.Core.Models;

namespace Ahasend.Models;

public record UpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit
{
    [JsonPropertyName("monthly_credit")]
    public required int MonthlyCredit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
