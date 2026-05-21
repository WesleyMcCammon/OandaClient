using System.Text.Json.Serialization;

namespace OandaClient;

public class Financing
{
    [JsonPropertyName("longRate")]
    public string LongRate { get; set; } = string.Empty;

    [JsonPropertyName("shortRate")]
    public string ShortRate { get; set; } = string.Empty;

    [JsonPropertyName("financingDaysOfWeek")]
    public List<FinancingDayOfWeek> FinancingDaysOfWeek { get; set; } = default!;
}
