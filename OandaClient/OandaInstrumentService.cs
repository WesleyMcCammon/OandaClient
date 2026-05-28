using OandaClient.Model;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OandaClient;

public class OandaInstrumentService
{
    private readonly HttpClient _httpClient;
    private readonly string _accountId;

    public OandaInstrumentService(string accountId)
    {
        _accountId = accountId;

        _httpClient = new HttpClient
        {
            //BaseAddress = new Uri("https://api-fxtrade.oanda.com/")
            // For practice account use:
            BaseAddress = new Uri("https://api-fxpractice.oanda.com/")
        };

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", Security.ApiToken);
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
