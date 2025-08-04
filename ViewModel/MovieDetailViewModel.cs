using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TestTask_InlyIT_WPF.Helpers;
using TestTask_InlyIT_WPF.Model;
using TestTask_InlyIT_WPF.Services;

namespace TestTask_InlyIT_WPF.ViewModel
{
    public class MovieDetailViewModel(Movie movie, MovieManager movieManager, INavigationService navigation) : ViewModelBase
    {
        private readonly Movie _movie = movie;
        private readonly MovieManager _movieManager = movieManager;
        private readonly INavigationService _navigation = navigation;

        public string NameRu
        {
            get
            {
                if (_movie.NameRu != null)
                {
                    return _movie.NameRu;
                }

                return "Отсутствует";
            }
        }

        public string NameEn
        {
            get
            {
                if (_movie.NameEn != null)
                {
                    return _movie.NameEn;
                }

                return "Отсутствует";
            }
        }

        public string NameOriginal
        {
            get
            {
                if (_movie.NameOriginal != null)
                {
                    return _movie.NameOriginal;
                }

                return "-";
            }
        }

        public List<Country> Countries { get => _movie.Countries; }

        public List<Genre> Genres { get => _movie.Genres; }

        public string RatingKinopoisk
        {
            get
            {
                if (_movie.RatingKinopoisk != null)
                {
                    return _movie.RatingKinopoisk.ToString();
                }

                return "-";
            }
        }

        public string RatingImdb
        {
            get
            {
                if (_movie.RatingImdb != null)
                {
                    return _movie.RatingImdb.ToString();
                }

                return "-";
            }
        }

        public string Year
        {
            get
            {
                if (_movie.Year != null)
                {
                    return _movie.Year.ToString();
                }

                return "Неизвестен";
            }
        }

        public string PosterUrl { get => _movie.PosterUrl ?? string.Empty; }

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

        public ICommand ToBackCommand => new RelayCommand((_) => ToBack());

        private void ToBack()
        {
            _navigation.GoBack();
        }
    }
}
