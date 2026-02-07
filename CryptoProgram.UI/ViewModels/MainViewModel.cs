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
        public ICommand NavigateToConverterCommand { get; set; } = null!;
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
            CreateNavigationCommands();
            NavigateToHome();
        }

        private void CreateNavigationCommands()
        {
            NavigateToHomeCommand = new RelayCommand(
               _ => NavigateToHome(),
               _ => !(CurrentPage is HomeView)
            );

            NavigateToConverterCommand = new RelayCommand(
                _ => NavigateToConverter(),
                _ => !(CurrentPage is ConverterView)
            );
        }
        private void NavigateToHome()
        {
            CurrentPage = _serviceProvider.GetRequiredService<HomeView>();
        }
        private void NavigateToConverter()
        {
            CurrentPage = _serviceProvider.GetRequiredService<ConverterView>();
        }
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

    }
}
