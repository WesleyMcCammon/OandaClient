using System;
using System.Collections.Generic;
using System.Text;

namespace OandaClient.Model;

public class HistoricalDataCache
{
    public string Symbol { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Now;
    public string TimeFrame { get; set; } = string.Empty;
    public int TimeFrameLength { get; set; }
}
