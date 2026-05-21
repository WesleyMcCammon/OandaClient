namespace OandaClient;

public class Candle
{
    public bool Complete { get; set; }
    public string Time { get; set; } = string.Empty;
    public int Volume { get; set; }
    public Mid Mid { get; set; } = default!;
}
