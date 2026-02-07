using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CryptoProgram.Core.Dtos
{
    public class CoinDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
        [JsonPropertyName("symbol")] 
        public string Symbol { get; set; } = string.Empty;
        [JsonPropertyName("name")] 
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("current_price")]
        public decimal Price { get; set; }

        [JsonPropertyName("price_change_percentage_24h")]
        public double Change24h { get; set; }
    }
}
