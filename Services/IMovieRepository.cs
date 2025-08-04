using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestTask_InlyIT_WPF.Data.Requests;
using TestTask_InlyIT_WPF.Model;

namespace TestTask_InlyIT_WPF.Services
{
    public interface IMovieRepository
    {
        Task<Movie?> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task SaveMoviesAsync(List<Movie> movies);
        Task<bool> AnyAsync();
        Task<List<Movie>> GetMoviesPageAsync(int page, int pageSize, FilterRequest filter);
        Task ClearNonFavoriteAsync();
        Task<List<int>> GetAllMovieIdsAsync();
        Task<int> GetTotalCountAsync();
        Task SetFavoriteAsync(int movieId, bool isFavorite);

    }
}
