using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestTask_InlyIT_WPF.Data;
using TestTask_InlyIT_WPF.Model;

namespace TestTask_InlyIT_WPF.Services
{
    public class FilterRepository(IMapper mapper) : IFilterRepository
    {
        private readonly IMapper _mapper = mapper;

        public async Task<bool> HasGenresAsync()
        {
            using var db = new AppDbContext();
            return await db.Genres.AnyAsync();
        }

        public async Task<bool> HasCountriesAsync()
        {
            using var db = new AppDbContext();
            return await db.Countries.AnyAsync();
        }

        public async Task AddGenresAsync(List<GenreEntity> genres)
        {
            using var db = new AppDbContext();
            db.Genres.AddRange(genres);
            await db.SaveChangesAsync();
        }

        public async Task AddCountriesAsync(List<CountryEntity> countries)
        {
            using var db = new AppDbContext();
            db.Countries.AddRange(countries);
            await db.SaveChangesAsync();
        }

        public async Task<List<Genre>> GetGenresAsync()
        {
            using var db = new AppDbContext();

            var entities = await db.Genres
                .OrderByDescending(g => g.Movies.Count)
                .ToListAsync();

            return _mapper.Map<List<Genre>>(entities);
        }

        public async Task<List<Country>> GetCountriesAsync()
        {
            using var db = new AppDbContext();

            var entities = await db.Countries
                .OrderByDescending(c => c.Movies.Count)
                .ToListAsync();

            return _mapper.Map<List<Country>>(entities);
        }
    }
}
