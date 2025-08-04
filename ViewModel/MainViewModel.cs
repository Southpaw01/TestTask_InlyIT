using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using TestTask_InlyIT_WPF.Helpers;
using TestTask_InlyIT_WPF.Services;

namespace TestTask_InlyIT_WPF.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        private readonly INavigationService _navigation;

        public MainViewModel(INavigationService navigation)
        {
            _navigation = navigation;

            if (_navigation is NavigationService navService)
                navService.OnViewModelChanged += vm => Content = vm;

            _navigation.NavigateTo<MovieListViewModel>();
        }

        private ViewModelBase _content;
        public ViewModelBase Content
        {
            get => _content;
            set
            {
                _content = value;
                OnPropertyChanged();
            }
        }

        #region Commands

        public ICommand ToFavoritesCommand => new RelayCommand(_ =>
            _navigation.NavigateTo<MovieFavoriteListViewModel>());

        public ICommand ToMoviesCommand => new RelayCommand(_ =>
            _navigation.NavigateTo<MovieListViewModel>());

        #endregion
    }
}
