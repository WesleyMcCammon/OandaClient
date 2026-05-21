using System.Text.Json.Serialization;

namespace OandaClient;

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