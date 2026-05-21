using System.Text.Json.Serialization;

namespace OandaClient;

public class Tag
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}