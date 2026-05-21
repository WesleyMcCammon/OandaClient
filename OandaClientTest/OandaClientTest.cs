using OandaClient;

public static class OandaClientTest
{
    public static string apiToken = "90deb5a929e382e757addafec2e37b6b-5bc5012291a7d6cf5921b2cde2481948";
    public static async Task<string[]> GetAccountList()
    {
        var service = new OandaAccountService(apiToken, usePractice: true);
        var accounts = await service.GetAccountsAsync();
        var list = new List<string>();

        foreach (var account in accounts)
        {
            list.Add(account.Id);
        }

        return list.ToArray();
    }

    public static async Task<List<Instrument>> GetInstrument(string accountId)
    {
        var service = new OandaInstrumentService(apiToken, accountId);
        return await service.GetInstrumentsAsync();
    }

    public static async Task<List<Candle>> GetHistoricalData()
    {
        var service = new OandaHistoricalDataService(apiToken, usePractice: true);

        return await service.GetCandlesAsync(
            instrument: "EUR_USD",
            granularity: "M5",
            count: 200
        );
    }
}

