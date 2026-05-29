using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OandaClient.Model;

public class PriceResponse
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("time")]
    public DateTime Time { get; set; }

    [JsonPropertyName("bids")]
    public List<PriceLevel> Bids { get; set; } = default!;

    [JsonPropertyName("asks")]
    public List<PriceLevel> Asks { get; set; } = default!;

    [JsonPropertyName("closeoutBid")]
    public string CloseoutBid { get; set; } = string.Empty;

    [JsonPropertyName("closeoutAsk")]
    public string CloseoutAsk { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("tradeable")]
    public bool Tradeable { get; set; }

    [JsonPropertyName("instrument")]
    public string Instrument { get; set; } = string.Empty;
}

public class PriceLevel
{
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public decimal Price { get; set; }

    [JsonPropertyName("liquidity")]
    public int Liquidity { get; set; }
}
