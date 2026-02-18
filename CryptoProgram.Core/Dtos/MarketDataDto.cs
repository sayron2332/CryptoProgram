using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CryptoProgram.Core.Dtos
{
    public class MarketDataDto
    {
        [JsonPropertyName("current_price")]
        public Dictionary<string, decimal> CurrentPrice { get; set; } = new();

        [JsonPropertyName("total_volume")]
        public Dictionary<string, decimal> TotalVolume { get; set; } = new();

        [JsonPropertyName("price_change_24h")]
        public decimal PriceChange24h { get; set; }
        public decimal PriceUsd => CurrentPrice.GetValueOrDefault("usd");
        public decimal VolumeUsd => TotalVolume.GetValueOrDefault("usd");
    }
}
