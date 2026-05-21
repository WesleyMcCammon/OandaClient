using System.Text.Json.Serialization;

namespace OandaClient;

public class OandaInstrumentsResponse
{
    [JsonPropertyName("instruments")]
    public List<Instrument> Instruments { get; set; } = default!;

    [JsonPropertyName("lastTransactionID")]
    public string LastTransactionID { get; set; } = string.Empty;
}