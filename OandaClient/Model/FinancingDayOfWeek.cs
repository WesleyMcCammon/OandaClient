using System.Text.Json.Serialization;

namespace OandaClient;

public class FinancingDayOfWeek
{
    [JsonPropertyName("dayOfWeek")]
    public string DayOfWeek { get; set; } = string.Empty;

    [JsonPropertyName("daysCharged")]
    public int DaysCharged { get; set; }
}