using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace OandaClient;

public class OandaHistoricalDataService
{
    private readonly HttpClient _httpClient;

    public OandaHistoricalDataService(string apiToken, bool usePractice = true)
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(
                usePractice
                    ? "https://api-fxpractice.oanda.com/"
                    : "https://api-fxtrade.oanda.com/"
            )
        };

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", apiToken);
    }

    public async Task<List<Candle>> GetCandlesAsync(
        string instrument = "EUR_USD",
        string granularity = "H1",
        int count = 500)
    {
        var url =
            $"v3/instruments/{instrument}/candles" +
            $"?count={count}" +
            $"&granularity={granularity}" +
            $"&price=M";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<OandaCandlesResponse>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return result?.Candles ?? new List<Candle>();
    }
}
public class OandaCandlesResponse
{
    public List<Candle> Candles { get; set; } = default!;
}

public class Candle
{
    public bool Complete { get; set; }
    public string Time { get; set; } = string.Empty;
    public int Volume { get; set; }
    public Mid Mid { get; set; } = default!;
}

public class Mid
{
    public string O { get; set; } = string.Empty; // Open
    public string H { get; set; } = string.Empty; // High
    public string L { get; set; } = string.Empty; // Low
    public string C { get; set; } = string.Empty; // Close
}