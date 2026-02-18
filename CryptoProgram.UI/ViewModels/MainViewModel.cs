using CryptoProgram.UI.Commands;
using CryptoProgram.UI.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace CryptoProgram.UI.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private readonly IServiceProvider _serviceProvider;
        private Page? _currentPage;
        public ICommand NavigateToHomeCommand { get; set; } = null!;
        public Page? CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = value;
                OnPropertyChanged();
            }
        }

        public MainViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            NavigateToHomeCommand = new RelayCommand(
               _ => NavigateToHome(),
               _ => !(CurrentPage is HomeView)
            );
            NavigateToHome();
        }

        private async void NavigateToDetails(string coinId)
        {
            var detailsView = _serviceProvider.GetRequiredService<CoinDetailsView>();
            if (detailsView.DataContext is CoinDetailsViewModel vm)
            {
                await vm.LoadCoinDetailsAsync(coinId);
            }
            CurrentPage = detailsView;
        }
        private void NavigateToHome()
        {
            var homeView = _serviceProvider.GetRequiredService<HomeView>();
            if (homeView.DataContext is HomeViewModel vm)
            {
                vm.OnCoinSelected -= NavigateToDetails;
                vm.OnCoinSelected += NavigateToDetails;
            }
            CurrentPage = homeView;
        }
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

    }
}
