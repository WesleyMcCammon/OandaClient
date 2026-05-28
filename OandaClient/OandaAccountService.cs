using OandaClient.Model;
using System.Net.Http.Headers;
using System.Text.Json;

namespace OandaClient;

public class OandaAccountService
{
    private readonly HttpClient _httpClient;
    public OandaAccountService(bool usePractice = true)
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

    public async Task<List<AccountSummary>> GetAccountsAsync()
    {
        var response = await _httpClient.GetAsync("v3/accounts");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<OandaAccountsResponse>(json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return result?.Accounts ?? new List<AccountSummary>();
    }
}





// {"accounts":[{"id":"101-001-12575852-001","tags":[]}]}