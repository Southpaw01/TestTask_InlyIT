using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestTask_InlyIT_WPF.Data.Requests;
using TestTask_InlyIT_WPF.Model;

namespace TestTask_InlyIT_WPF.Services
{
    public class MovieManager(ApiService apiService, IMovieRepository movieRepository)
    {
        private readonly ApiService _apiService = apiService;
        private readonly IMovieRepository _movieRepository = movieRepository;

        private const int pageSize = 20;

        public async Task<List<Movie>> LoadMoviesPageAsync(int page, FilterRequest filterRequest)
        {
            if (!await _movieRepository.AnyAsync())
            {
                await LoadNewFromApiAsync();
            }

            var movies = await _movieRepository.GetMoviesPageAsync(page, pageSize, filterRequest);
            return movies;
        }

        public async Task<bool> LoadNewFromApiAsync()
        {
            var movies = await _apiService.GetMoviesAsync();

            if (movies.Count == 0)
                return false;

            await _movieRepository.SaveMoviesAsync(movies);
            return true;
        }

        public async Task ResetDatabaseAsync()
        {
            await _movieRepository.ClearNonFavoriteAsync();
            await LoadNewFromApiAsync();
        }

        public async Task SetFavoriteAsync(int movieId, bool isFavorite)
        {
            await _movieRepository.SetFavoriteAsync(movieId, isFavorite);
        }

        public async Task DeleteAsync(int movieId)
        {
            await _movieRepository.DeleteAsync(movieId);
        }
    }
}
