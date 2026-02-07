using CryptoProgram.Core.Dtos;
using CryptoProgram.Core.Interfaces;
using CryptoProgram.UI.Commands;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CryptoProgram.UI.ViewModels
{
    public class HomeViewModel : INotifyPropertyChanged
    {
        private readonly ICryptoService _apiService;
        public event PropertyChangedEventHandler? PropertyChanged;
        public ICommand LoadDataCommand { get; }

        private string _coinsCount = "10"; 
        public string CoinsCount
        {
            get => _coinsCount;
            set
            {
                _coinsCount = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<CoinDto> TopCoins { get; } = new();

        public HomeViewModel(ICryptoService apiService)
        {
            _apiService = apiService;
            LoadDataCommand = new RelayCommand(_ => LoadData());
            LoadData();
        }

        private async void LoadData()
        {
            if (!int.TryParse(CoinsCount, out int count) || count <= 0)
            {
                count = 10;
            }
               
            var coins = await _apiService.GetTopCoinsAsync(count);
            TopCoins.Clear();
            foreach (var coin in coins)
            {
                TopCoins.Add(coin);
            } 
            
        }

        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
