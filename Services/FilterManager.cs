using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestTask_InlyIT_WPF.Data;
using TestTask_InlyIT_WPF.Model;

namespace TestTask_InlyIT_WPF.Services
{
    public class FilterManager(ApiService apiService, IFilterRepository filterRepository)
    {
        private readonly ApiService _apiService = apiService;
        private readonly IFilterRepository _filterRepository = filterRepository;

        public async Task InitializeFiltersAsync()
        {
            var hasGenres = await _filterRepository.HasGenresAsync();
            var hasCountries = await _filterRepository.HasCountriesAsync();

            if (hasGenres && hasCountries)
                return;

            var filterResponse = await _apiService.GetFiltersAsync();

            if (!hasGenres)
            {
                var genres = filterResponse.Genres
                    .Select(g => new GenreEntity
                    {
                        Id = g.Id,
                        Name = g.Name
                    }).ToList();

                await _filterRepository.AddGenresAsync(genres);
            }

            if (!hasCountries)
            {
                var countries = filterResponse.Countries
                    .Select(c => new CountryEntity
                    {
                        Id = c.Id,
                        Name = c.Name
                    }).ToList();

                await _filterRepository.AddCountriesAsync(countries);
            }
        }

        public async Task<List<Genre>> GetGenresAsync() { 
            var genres = await _filterRepository.GetGenresAsync();

            genres.Insert(0, new Genre { Id = 0, Name = "Не выбрано" });

            return genres;
        }

        public async Task<List<Country>> GetCountriesAsync()
        {
            var countries = await _filterRepository.GetCountriesAsync();

            countries.Insert(0, new Country { Id = 0, Name = "Не выбрано" });

            return countries;
        }
            
    }
}
