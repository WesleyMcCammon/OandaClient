using OandaClient.Model;
using System.Net.Http.Headers;
using System.Text.Json;

namespace OandaClient;

public class OandaHistoricalDataService
{
    private readonly HttpClient _httpClient;
    private IDictionary<HistoricalDataCache, List<Candle>> _historicalDataCache = 
        new Dictionary<HistoricalDataCache, List<Candle>>();

    public OandaHistoricalDataService(bool usePractice = true)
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
            new AuthenticationHeaderValue("Bearer", Security.ApiToken);
    }

    public async Task<List<Candle>> LoadDaily(string instrument)
    {
        IEnumerable<KeyValuePair<HistoricalDataCache, List<Candle>>> cacheSearch =
            _historicalDataCache
            .Where(h => h.Key.Symbol == instrument &&
                h.Key.Date == DateTime.Now.Date &&
                h.Key.TimeFrame == "D" &&
                h.Key.TimeFrameLength == 1);

        if (cacheSearch.Any()) return cacheSearch.First().Value;
        
        var candles = await GetCandlesAsync(instrument, "D", 30);
        _historicalDataCache.Add(new HistoricalDataCache
            {
                Date = DateTime.Now,
                Symbol = instrument,
                TimeFrame = "D",
                TimeFrameLength = 1
            }, candles);

        return candles;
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
