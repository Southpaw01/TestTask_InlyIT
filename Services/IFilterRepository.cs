using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestTask_InlyIT_WPF.Data;
using TestTask_InlyIT_WPF.Model;

namespace TestTask_InlyIT_WPF.Services
{
    public interface IFilterRepository
    {
        Task<bool> HasGenresAsync();
        Task<bool> HasCountriesAsync();
        Task AddGenresAsync(List<GenreEntity> genres);
        Task AddCountriesAsync(List<CountryEntity> countries);

        Task<List<Genre>> GetGenresAsync();
        Task<List<Country>> GetCountriesAsync();
    }
}
