using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OandaClient;

public class OandaInstrumentsResponse
{
    [JsonPropertyName("instruments")]
    public List<Instrument> Instruments { get; set; } = default!;

    [JsonPropertyName("lastTransactionID")]
    public string LastTransactionID { get; set; } = string.Empty;
}

public class Instrument
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; } = string.Empty;

    [JsonPropertyName("pipLocation")]
    public int PipLocation { get; set; }

    [JsonPropertyName("displayPrecision")]
    public int DisplayPrecision { get; set; }

    [JsonPropertyName("tradeUnitsPrecision")]
    public int TradeUnitsPrecision { get; set; }

    [JsonPropertyName("minimumTradeSize")]
    public string MinimumTradeSize { get; set; } = string.Empty;

    [JsonPropertyName("maximumTrailingStopDistance")]
    public string MaximumTrailingStopDistance { get; set; } = string.Empty;

    [JsonPropertyName("minimumTrailingStopDistance")]
    public string MinimumTrailingStopDistance { get; set; } = string.Empty;

    [JsonPropertyName("maximumPositionSize")]
    public string MaximumPositionSize { get; set; } = string.Empty;

    [JsonPropertyName("maximumOrderUnits")]
    public string MaximumOrderUnits { get; set; } = string.Empty;

    [JsonPropertyName("marginRate")]
    public string MarginRate { get; set; } = string.Empty;

    [JsonPropertyName("guaranteedStopLossOrderMode")]
    public string GuaranteedStopLossOrderMode { get; set; } = string.Empty;

    [JsonPropertyName("tags")]
    public List<Tag> Tags { get; set; } = default!;

    [JsonPropertyName("financing")]
    public Financing Financing { get; set; } = default!;
}

public class Tag
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class Financing
{
    [JsonPropertyName("longRate")]
    public string LongRate { get; set; } = string.Empty;

    [JsonPropertyName("shortRate")]
    public string ShortRate { get; set; } = string.Empty;

    [JsonPropertyName("financingDaysOfWeek")]
    public List<FinancingDayOfWeek> FinancingDaysOfWeek { get; set; } = default!;
}

public class FinancingDayOfWeek
{
    [JsonPropertyName("dayOfWeek")]
    public string DayOfWeek { get; set; } = string.Empty;

    [JsonPropertyName("daysCharged")]
    public int DaysCharged { get; set; }
}

public class OandaInstrumentService
{
    private readonly HttpClient _httpClient;
    private readonly string _accountId;

    public OandaInstrumentService(string apiToken, string accountId)
    {
        _accountId = accountId;

        _httpClient = new HttpClient
        {
            //BaseAddress = new Uri("https://api-fxtrade.oanda.com/")
            // For practice account use:
            BaseAddress = new Uri("https://api-fxpractice.oanda.com/")
        };

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", apiToken);
    }

    public async Task<List<Instrument>> GetInstrumentsAsync()
    {
        var url = $"v3/accounts/{_accountId}/instruments";

        var response = await _httpClient.GetAsync(url);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<OandaInstrumentsResponse>(json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return result?.Instruments ?? new List<Instrument>();
    }
}
