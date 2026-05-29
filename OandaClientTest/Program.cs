
using OandaClient;

Console.WriteLine("Hello, World!");

await Task.Run(static async () => {
    var client = new OandaClientTest();

    var list = new List<string> { "EUR_USD", "USD_JPY" };
    var streaming = client.StreamingTest("EUR_USD,GBP_USD");

    Console.WriteLine("Ready to stop");

    //var accountIds = await OandaClientTest.GetAccountList();

    //foreach (var a in accountIds)
    //{
    //    Console.WriteLine("AccountId: " + a);
    //}

    //var accountId = accountIds[0];

    //var instruments = await OandaClientTest.GetInstrument(accountId);
    //foreach (var instrument in instruments)
    //{
    //    Console.WriteLine($"{instrument.Name} {instrument.DisplayName}");
    //}

    //var historicalData = await OandaClientTest.GetHistoricalData();
    //foreach (var historical in historicalData)
    //{
    //    Console.WriteLine($"{historical.Time.ToString()} {historical.Mid.O} {historical.Mid.C}");
    //}
});

Console.ReadKey();