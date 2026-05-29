using OandaClient;
using OandaClient.Model;
using System.Net.Http.Headers;

public class OandaClientTest
{
    public static string apiToken = "90deb5a929e382e757addafec2e37b6b-5bc5012291a7d6cf5921b2cde2481948";
    public static async Task<string[]> GetAccountList()
    {
        var service = new OandaAccountService(true);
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
        var service = new OandaInstrumentService(accountId);
        return await service.GetInstrumentsAsync();
    }

    public static async Task<List<Candle>> GetHistoricalData()
    {
        var service = new OandaHistoricalDataService(true);

        return await service.GetCandlesAsync(
            instrument: "EUR_USD",
            granularity: "M5",
            count: 200
        );
    }

    public async Task<OandaStreamingService> StreamingTest(string instruments)
    {
        var streamingService = new OandaStreamingService("101-001-12575852-001");
        streamingService.OandaStreamingEventHandler += this.StreamingService_OandaStreamingEventHandler;
        streamingService.StartStreaming(instruments);

        return streamingService;
    }

    private void StreamingService_OandaStreamingEventHandler(PriceResponse message)
    {
        Console.WriteLine($"{message.Instrument} {message.CloseoutBid} {message.CloseoutAsk}");
    }

    public void DisposeHandler(ref OandaStreamingService streamingService) {
        streamingService.OandaStreamingEventHandler -= this.StreamingService_OandaStreamingEventHandler;
    }
}

/*
 * {"type":"PRICE","time":"2026-05-29T12:06:23.624381857Z","bids":[{"price":"1.16436","liquidity":500000},{"price":"1.16435","liquidity":500000},{"price":"1.16434","liquidity":2000000},{"price":"1.16433","liquidity":2000000},{"price":"1.16432","liquidity":5000000},{"price":"1.16430","liquidity":10000000},{"price":"1.16427","liquidity":10000000}],"asks":[{"price":"1.16453","liquidity":500000},{"price":"1.16455","liquidity":2500000},{"price":"1.16456","liquidity":2000000},{"price":"1.16457","liquidity":5000000},{"price":"1.16460","liquidity":10000000},{"price":"1.16463","liquidity":10000000}],"closeoutBid":"1.16427","closeoutAsk":"1.16463","status":"tradeable","tradeable":true,"instrument":"EUR_USD"}
*/