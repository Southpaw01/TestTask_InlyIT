using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualBasic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using TestTask_InlyIT_WPF.Data;
using TestTask_InlyIT_WPF.Data.Requests;
using TestTask_InlyIT_WPF.Helpers;
using TestTask_InlyIT_WPF.Model;
using TestTask_InlyIT_WPF.Services;

namespace TestTask_InlyIT_WPF.ViewModel
{
    public class MovieListViewModelBase : ViewModelBase
    {
        public virtual bool IsSpecialElementsVisible => true;

        protected readonly MovieManager _movieManager;
        protected readonly FilterManager _filterManager;

        protected FilterRequest _currentFilter = new();

        public MovieListViewModelBase(MovieManager movieManager, FilterManager filterManager)
        {
            _movieManager = movieManager;
            _filterManager = filterManager;

            Task.Run(InitializeFiltersAsync);
        }

        public async Task InitializeFiltersAsync()
        {
            Genres = new ObservableCollection<Genre>(await _filterManager.GetGenresAsync());
            SelectedGenre = Genres.First();
            Countries = new ObservableCollection<Country>(await _filterManager.GetCountriesAsync());
            SelectedCountry = Countries.First();
        }

        public ObservableCollection<Genre> Genres { get; set; } = [];
        public ObservableCollection<Country> Countries { get; set; } = [];
        public ObservableCollection<SortOption> SortOptions { get; } = new(Enum.GetValues(typeof(SortOption)).Cast<SortOption>());

        protected string _pageTitle;
        public string PageTitle
        {
            get => _pageTitle;
        }

        protected Genre _selectedGenre;
        public Genre SelectedGenre
        {
            get => _selectedGenre;
            set
            {
                if (_selectedGenre != value)
                {
                    _selectedGenre = value;
                    OnPropertyChanged();

                    _currentFilter.GenreId = _selectedGenre?.Id;
                }
            }
        }

        protected Country _selectedCountry;
        public Country SelectedCountry
        {
            get => _selectedCountry;
            set
            {
                if (_selectedCountry != value)
                {
                    _selectedCountry = value;
                    OnPropertyChanged();

                    _currentFilter.CountryId = _selectedCountry?.Id;
                }
            }
        }

        protected SortOption _selectedSortOption;
        public SortOption SelectedSortOption
        {
            get => _selectedSortOption;
            set
            {
                if (_selectedSortOption != value)
                {
                    _selectedSortOption = value;
                    OnPropertyChanged();

                    _currentFilter.SortBy = _selectedSortOption;
                }
            }
        }

        public bool IsSortAscending
        {
            get => _currentFilter.SortOrder;
            set
            {
                if (_currentFilter.SortOrder != value)
                {
                    _currentFilter.SortOrder = value;
                    OnPropertyChanged(nameof(IsSortAscending));
                }
            }
        }

        protected bool _isFilterVisible = true;
        public bool IsFilterVisible
        {
            get => _isFilterVisible;
            set
            {
                _isFilterVisible = value;
                OnPropertyChanged();
            }
        }

        protected bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (_isLoading != value)
                {
                    _isLoading = value;
                    OnPropertyChanged();
                }
            }
        }

        protected int currentPageIndex = 1;
        protected bool isEndOfData = false;

        public bool IsEndOfData
        {
            get => !isEndOfData;
            set
            {
                if (isEndOfData != value)
                {
                    isEndOfData = value;
                    OnPropertyChanged(nameof(IsEndOfData));
                }
            }
        }

        protected ObservableCollection<MovieShortViewModel> _movies = [];
        public ObservableCollection<MovieShortViewModel> Movies
        {
            get => _movies;
            set
            {
                _movies = value;
                OnPropertyChanged(nameof(Movies));
            }
        }

        public ICommand LoadMoreCommand => new RelayCommand(async (_) => await RunWithLoading(LoadMoreAsync));
        public ICommand ResetCommand => new RelayCommand(async (_) => await RunWithLoading(ResetAsync));
        public ICommand ApplyFiltersCommand => new RelayCommand(async (_) => await RunWithLoading(ApplyFiltersAsync));
        public ICommand ToggleFilterCommand => new RelayCommand((_) => IsFilterVisible = !IsFilterVisible);

        public async Task InitializeMovies()
        {
            await RunWithLoading(LoadMoreAsync);
        }

        protected async Task RunWithLoading(Func<Task> action)
        {
            if (IsLoading) return;
            IsLoading = true;
            try
            {
                await Task.Yield();
                await Task.Delay(1000); // Для теста индикатора загрузки
                await action();
            }
            finally
            {
                IsLoading = false;
            }
        }

        protected async Task LoadMoreAsync()
        {
            var newMovies = await _movieManager.LoadMoviesPageAsync(currentPageIndex, _currentFilter);

            if (newMovies.Count == 0)
            {
                IsEndOfData = true;
            }
            else
            {
                foreach (var movie in newMovies)
                {
                    var msvm = ActivatorUtilities.CreateInstance<MovieShortViewModel>(
                        App.Services, movie, _movieManager);

                    Movies.Add(msvm);
                    msvm.RequestDelete += (s, e) => Movies.Remove(msvm);
                }

                currentPageIndex++;
            }
        }

        protected async Task ApplyFiltersAsync()
        {
            ResetPaginationAndClearMovies();
            await LoadMoreAsync();
        }

        protected async Task ResetAsync()
        {
            await _movieManager.ResetDatabaseAsync();
            ResetPaginationAndClearMovies();
            await LoadMoreAsync();
        }

        protected void ResetPaginationAndClearMovies()
        {
            currentPageIndex = 1;
            IsEndOfData = false;
            Movies.Clear();
        }
    }
}
