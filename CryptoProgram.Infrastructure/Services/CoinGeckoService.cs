using CryptoProgram.Core.Dtos;
using CryptoProgram.Core.Interfaces;
using Microsoft.Extensions.Options;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace CryptoProgram.Infrastructure.Services
{
    public class CoinGeckoService : ICryptoService
    {
        private readonly HttpClient _httpClient;

        private List<CoinDto> _cachedCoins = new();
        private DateTime _lastUpdateTime = DateTime.MinValue;

        private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(5);
        public CoinGeckoService(IHttpClientFactory httpClient)
        {
            _httpClient = httpClient.CreateClient("CoinGecko");
        }

        public async Task<IEnumerable<CoinDto>> GetTopCoinsAsync(int count)
        {

            if (_cachedCoins.Count >= count && (DateTime.Now - _lastUpdateTime) < _cacheDuration)
            {
                return _cachedCoins.Take(count);
            }

            var url = $"coins/markets?vs_currency=usd&order=market_cap_desc&per_page={count}";
            var response = await _httpClient.GetFromJsonAsync<List<CoinDto>>(url);

            if (response != null)
            {
                _cachedCoins = response;    
                _lastUpdateTime = DateTime.Now; 
            }

            return _cachedCoins;
        }

    }
}
