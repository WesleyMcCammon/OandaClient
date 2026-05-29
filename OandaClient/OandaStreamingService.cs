using OandaClient.Model;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OandaClient;

public delegate void OandaStreamingEventHandler(PriceResponse message);
public class OandaStreamingService
{
    private string _accountId = string.Empty;
    public event OandaStreamingEventHandler OandaStreamingEventHandler = default!;

    public OandaStreamingService(string accountId)
    {
        _accountId = accountId;
    }

    public async void StartStreaming(string instruments)
    {
        using var httpClient = new HttpClient
        {
            Timeout = Timeout.InfiniteTimeSpan // Streaming should not timeout
        };

        // Set authorization header
        httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", Security.ApiToken);

        // Build streaming URL
        var url = $"{Security.PracticeUrl}/v3/accounts/{_accountId}/pricing/stream?instruments={instruments}";

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        using var response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead
        );

        response.EnsureSuccessStatusCode();

        // Read the stream line-by-line
        using var stream = await response.Content.ReadAsStreamAsync();
        using var reader = new StreamReader(stream);

        Console.WriteLine("Streaming started. Press Ctrl+C to stop.\n");

        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            if (!string.IsNullOrWhiteSpace(line))
            {
                var options = new JsonSerializerOptions
                {
                    NumberHandling = JsonNumberHandling.AllowReadingFromString
                };
                if (line != null)
                {
                    PriceResponse? price = JsonSerializer.Deserialize<PriceResponse>(line, new JsonSerializerOptions
                    {
                        NumberHandling = JsonNumberHandling.AllowReadingFromString
                    });
                    
                    if (price != null)
                        if (OandaStreamingEventHandler != null) OandaStreamingEventHandler(price);
                }
            }
        }
    }
}
