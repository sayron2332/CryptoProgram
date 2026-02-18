using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CryptoProgram.Core.Dtos
{
    public class TickerDto
    {
        [JsonPropertyName("market")]
        public MarketInfo Market { get; set; } = new();

        [JsonPropertyName("last")]
        public decimal LastPrice { get; set; }

        [JsonPropertyName("volume")]
        public decimal Volume { get; set; }
        public string MarketName => Market.Name;
    }
}
