using CryptoProgram.Core.Dtos;
using CryptoProgram.Core.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;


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
            try
            {
                var url = $"coins/markets?vs_currency=usd&order=market_cap_desc&per_page={count}";
                var response = await _httpClient.GetFromJsonAsync<List<CoinDto>>(url);

                if (response != null)
                {
                    _cachedCoins = response;
                    _lastUpdateTime = DateTime.Now;
                }
                return _cachedCoins;
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                throw new Exception("CoinGecko API limit reached. Please wait a minute and try again.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                return _cachedCoins;
            }
        }

        public async Task<DetailedCoinDto> GetCoinByIdAsync(string id)
        {
            try
            {
                string url = $"coins/{id}?localization=false&tickers=true&market_data=true";
                var response = await _httpClient.GetFromJsonAsync<DetailedCoinDto>(url);
                return response!;
            }
            catch (Exception ex)
            {
                
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                return null!;
            }
        }
    }
}
