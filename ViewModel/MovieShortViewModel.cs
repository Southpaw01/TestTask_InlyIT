using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TestTask_InlyIT_WPF.Data;
using TestTask_InlyIT_WPF.Helpers;
using TestTask_InlyIT_WPF.Model;
using TestTask_InlyIT_WPF.Services;

namespace TestTask_InlyIT_WPF.ViewModel
{
    public class MovieShortViewModel(Movie movie, MovieManager movieManager, INavigationService navigation) : ViewModelBase
    {
        private readonly Movie _movie = movie;
        private readonly MovieManager _movieManager = movieManager;
        private readonly INavigationService _navigation = navigation;

        public event EventHandler? RequestDelete;

        public string Name { get => _movie.Name; }

        public int? Year { get => _movie.Year; }

        public string PosterUrlPreview { get => _movie.PosterUrlPreview; }

        public string CountryName { get => _movie.GetFirstCountry(); }

        public string CountriesNames { get => _movie.GetCountriesNamesAsString(); }

        public bool IsFavorite
        {
            get => _movie.IsFavorite;
            set
            {
                if (_movie.IsFavorite != value)
                {
                    _movie.IsFavorite = value;
                    OnPropertyChanged(nameof(IsFavorite));
                }
            }
        }

        public ICommand ToggleFavoriteCommand => new RelayCommand(async (_) => await ToggleFavoriteAsync());

        private async Task ToggleFavoriteAsync()
        {
            IsFavorite = !IsFavorite;
            await _movieManager.SetFavoriteAsync(_movie.Id, IsFavorite);
        }

        public ICommand DeleteCommand => new RelayCommand(async (_) => await DeleteAsync());

        private async Task DeleteAsync()
        {
            await _movieManager.DeleteAsync(_movie.Id);

            RequestDelete?.Invoke(this, EventArgs.Empty);
        }

        public ICommand ToMovieDetailCommand => new RelayCommand((_) => ToMovieDetail());

        private void ToMovieDetail()
        {
            _navigation.NavigateTo<MovieDetailViewModel>(_movie);
        }

    }
}
