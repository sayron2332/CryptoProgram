using System.IO;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using CryptoProgram.Core;
using CryptoProgram.Infrastructure;
using CryptoProgram.UI.ViewModels;
using CryptoProgram.UI.Views;

namespace CryptoProgram.UI
{
    public partial class App : Application
    {
        private readonly IHost _host;
        public App()
        {

            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                   
                    var connectionString = context.Configuration.GetConnectionString("DefaultConnection");
                    services.AddDbContext(connectionString!);
                    services.AddInfrastructureServices();
                    services.AddGenericRepository();
                 

                    //Add ViewModels
                    services.AddSingleton<MainViewModel>();
                    services.AddTransient<HomeViewModel>();
                    services.AddTransient<ConverterViewModel>();
                    //Add Views
                    services.AddSingleton<MainWindow>();
                    services.AddTransient<HomeView>();
                    services.AddTransient<ConverterView>();
                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
           
            await _host.StartAsync();
            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            using (_host)
            {
                await _host.StopAsync();
            }
            base.OnExit(e);
        }
    }
}