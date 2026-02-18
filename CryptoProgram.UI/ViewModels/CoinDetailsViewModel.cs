using CryptoProgram.Core.Dtos;
using CryptoProgram.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CryptoProgram.UI.ViewModels
{
    public class CoinDetailsViewModel : INotifyPropertyChanged
    {
        private readonly ICryptoService _apiService;
        private DetailedCoinDto? _coin;

        public event PropertyChangedEventHandler? PropertyChanged;

        public DetailedCoinDto? Coin
        {
            get => _coin;
            set { _coin = value; OnPropertyChanged(); }
        }

        public CoinDetailsViewModel(ICryptoService apiService)
        {
            _apiService = apiService;
        }

        public async Task LoadCoinDetailsAsync(string id)
        {
           
            var data = await _apiService.GetCoinByIdAsync(id);
            Coin = data;
        }

        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
