using CryptoProgram.Core.Interfaces;
using CryptoProgram.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http;

namespace CryptoProgram.Core
{
    public static class ServiceExtensions
    {
       
        public static IServiceCollection AddCoreServices(this IServiceCollection services)
        {
            services.AddHttpClient("CoinGecko", client =>
            {
                client.BaseAddress = new Uri("https://api.coingecko.com/api/v3/");
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
               
            });
            services.AddSingleton<ICryptoService, CoinGeckoService>();
            return services;
        }
       
       
    }
}
