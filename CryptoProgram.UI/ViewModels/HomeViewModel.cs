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

        private List<CoinDto> _filteredCoins = new(); 
        private string _searchText = string.Empty;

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

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                ApplyFilter(); 
            }
        }
        public ObservableCollection<CoinDto> AllCoins { get; } = new();

        public event Action<string>? OnCoinSelected;

        private CoinDto? _selectedCoin;
        public CoinDto? SelectedCoin
        {
            get => _selectedCoin;
            set
            {
                _selectedCoin = value;
                OnPropertyChanged();

                if (_selectedCoin != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Монета обрана: {_selectedCoin.Id}"); 
                    OnCoinSelected?.Invoke(_selectedCoin.Id);
                }
            }
        }
        public HomeViewModel(ICryptoService apiService)
        {
            _apiService = apiService;
            LoadDataCommand = new RelayCommand(_ => LoadData());
            LoadData();
        }
        private void ApplyFilter()
        {
            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? _filteredCoins
                : _filteredCoins.Where(c =>
                    c.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    c.Symbol.Contains(SearchText, StringComparison.OrdinalIgnoreCase)).ToList();

            AllCoins.Clear();
            foreach (var coin in filtered)
            {
                AllCoins.Add(coin);
            }
        }
        private async void LoadData()
        {
            if (!int.TryParse(CoinsCount, out int count) || count <= 0)
            {
                count = 10;
            }

            try
            {
                var coins = await _apiService.GetTopCoinsAsync(count);

                if (coins != null)
                {
                    _filteredCoins = coins.ToList();
                    ApplyFilter();
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message, "API Limit",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
            }

        }

        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
