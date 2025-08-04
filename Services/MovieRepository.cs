using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestTask_InlyIT_WPF.Data;
using TestTask_InlyIT_WPF.Data.Requests;
using TestTask_InlyIT_WPF.Model;
using TestTask_InlyIT_WPF.Services;

public class MovieRepository(IMapper mapper) : IMovieRepository
{
    private readonly IMapper _mapper = mapper;

    public async Task<bool> AnyAsync()
    {
        using var db = new AppDbContext();
        return await db.Movies.AnyAsync();
    }

    public async Task<List<Movie>> GetMoviesPageAsync(int page, int pageSize, FilterRequest filter)
    {
        using var db = new AppDbContext();

        var query = db.Movies
            .Include(m => m.Genres)
            .Include(m => m.Countries)
            .AsQueryable();

        if (filter.GenreId.HasValue && filter.GenreId.Value != 0)
        {
            query = query.Where(m => m.Genres.Any(g => g.Id == filter.GenreId.Value));
        }

        if (filter.CountryId.HasValue && filter.CountryId.Value != 0)
        {
            query = query.Where(m => m.Countries.Any(c => c.Id == filter.CountryId.Value));
        }

        if (filter.YearFrom.HasValue)
        {
            query = query.Where(m => m.Year >= filter.YearFrom.Value);
        }

        if (filter.IsFavorite.HasValue && filter.IsFavorite == true)
        {
            query = query.Where(m => m.IsFavorite == filter.IsFavorite.Value);
        }

        if (filter.YearTo.HasValue)
        {
            query = query.Where(m => m.Year <= filter.YearTo.Value);
        }

        query = filter.SortBy switch
        {
            SortOption.Name => filter.SortOrder
                ? query.OrderBy(m => m.NameRu)
                : query.OrderByDescending(m => m.NameRu),

            SortOption.ImdbRating => filter.SortOrder
                ? query.OrderBy(m => m.RatingImdb)
                : query.OrderByDescending(m => m.RatingImdb),

            SortOption.KinopoiskRating => filter.SortOrder
                ? query.OrderBy(m => m.RatingKinopoisk)
                : query.OrderByDescending(m => m.RatingKinopoisk),

            SortOption.Year => filter.SortOrder
                ? query.OrderBy(m => m.Year)
                : query.OrderByDescending(m => m.Year),

            _ => query.OrderBy(m => m.Id)
        };

        var entities = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return _mapper.Map<List<Movie>>(entities);
    }

    public async Task<Movie?> GetByIdAsync(int id)
    {
        return null;
    }

    public async Task DeleteAsync(int movieId)
    {
        using var db = new AppDbContext();

        var movie = await db.Movies
            .Include(m => m.Genres)
            .Include(m => m.Countries)
            .FirstOrDefaultAsync(m => m.Id == movieId);

        if (movie == null)
            return;

        movie.Genres.Clear();
        movie.Countries.Clear();

        db.Movies.Remove(movie);

        await db.SaveChangesAsync();
    }

    public async Task SaveMoviesAsync(List<Movie> movies)
    {
        using var db = new AppDbContext();

        foreach (var movie in movies)
        {
            var movieEntity = _mapper.Map<MovieEntity>(movie);

            movieEntity.Genres.Clear();
            foreach (var genreFromApi in movie.Genres)
            {
                var existingGenre = db.Genres.Local.FirstOrDefault(g => g.Name == genreFromApi.Name)
                    ?? await db.Genres.FirstOrDefaultAsync(g => g.Name == genreFromApi.Name);

                if (existingGenre == null)
                {
                    existingGenre = new GenreEntity { Name = genreFromApi.Name };
                    db.Genres.Add(existingGenre);
                }
                movieEntity.Genres.Add(existingGenre);
            }

            movieEntity.Countries.Clear();
            foreach (var countryFromApi in movie.Countries)
            {
                var existingCountry = db.Countries.Local.FirstOrDefault(c => c.Name == countryFromApi.Name)
                    ?? await db.Countries.FirstOrDefaultAsync(c => c.Name == countryFromApi.Name);

                if (existingCountry == null)
                {
                    existingCountry = new CountryEntity { Name = countryFromApi.Name };
                    db.Countries.Add(existingCountry);
                }
                movieEntity.Countries.Add(existingCountry);
            }

            var existingMovie = db.Movies.Local.FirstOrDefault(m => m.Id == movieEntity.Id)
                ?? await db.Movies
                    .Include(m => m.Genres)
                    .Include(m => m.Countries)
                    .FirstOrDefaultAsync(m => m.Id == movieEntity.Id);

            if (existingMovie == null)
            {
                await db.Movies.AddAsync(movieEntity);
            }
            else
            {
                var oldIsFavorite = existingMovie.IsFavorite;

                db.Entry(existingMovie).CurrentValues.SetValues(movieEntity);

                existingMovie.IsFavorite = oldIsFavorite;

                existingMovie.Genres.Clear();
                foreach (var g in movieEntity.Genres)
                    existingMovie.Genres.Add(g);

                existingMovie.Countries.Clear();
                foreach (var c in movieEntity.Countries)
                    existingMovie.Countries.Add(c);
            }
        }

        await db.SaveChangesAsync();
    }

    public async Task ClearNonFavoriteAsync()
    {
        using var db = new AppDbContext();

        var nonFavoriteMovies = await db.Movies
            .Where(m => !m.IsFavorite)
            .ToListAsync();

        db.Movies.RemoveRange(nonFavoriteMovies);
        await db.SaveChangesAsync();
    }

    public async Task<List<int>> GetAllMovieIdsAsync()
    {
        using var db = new AppDbContext();
        return await db.Movies.Select(m => m.Id).ToListAsync();
    }

    public async Task<int> GetTotalCountAsync()
    {
        using var db = new AppDbContext();
        return await db.Movies.CountAsync();
    }

    public async Task SetFavoriteAsync(int movieId, bool isFavorite)
    {
        using var db = new AppDbContext();

        var movie = await db.Movies.FindAsync(movieId);
        if (movie != null)
        {
            movie.IsFavorite = isFavorite;
            await db.SaveChangesAsync();
        }
    }
}
