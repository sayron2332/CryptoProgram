using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CryptoProgram.Core.Dtos
{
    public class DetailedCoinDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;

        [JsonPropertyName("market_data")]
        public MarketDataDto MarketData { get; set; } = new();

        [JsonPropertyName("tickers")]
        public List<TickerDto> Tickers { get; set; } = new();
    }
}
