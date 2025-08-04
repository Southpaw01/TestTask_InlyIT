using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestTask_InlyIT_WPF.Model
{
    public class Movie
    {
        [JsonProperty("kinopoiskId")]
        public int Id { get; set; }

        [JsonProperty("nameRu")]
        public string? NameRu { get; set; }

        [JsonProperty("nameEn")]
        public string? NameEn { get; set; }

        [JsonProperty("nameOriginal")]
        public string? NameOriginal { get; set; }

        [JsonProperty("countries")]
        public List<Country> Countries { get; set; } = [];

        [JsonProperty("genres")]
        public List<Genre> Genres { get; set; } = [];

        [JsonProperty("ratingKinopoisk")]
        public double? RatingKinopoisk { get; set; }

        [JsonProperty("ratingImdb")]
        public double? RatingImdb { get; set; }

        [JsonProperty("year")]
        public int? Year { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("posterUrl")]
        public string? PosterUrl { get; set; }

        [JsonProperty("posterUrlPreview")]
        public string? PosterUrlPreview { get; set; }

        public bool IsFavorite { get; set; }

        public string Name =>
                           !string.IsNullOrEmpty(NameRu) ? NameRu :
                           !string.IsNullOrEmpty(NameEn) ? NameEn :
                           NameOriginal;

        public string GetFirstCountry()
        {
            if (Countries.Count > 0)
            {
                return Countries.First().Name;
            }

            return "";
        }

        public string GetCountriesNamesAsString()
        {
            if (Countries == null || Countries.Count == 0)
                return string.Empty;

            return string.Join(", ", Countries.Select(c => c.Name));
        }

        public string GetGenresAsString()
        {
            if (Genres == null || Genres.Count == 0)
                return string.Empty;

            return string.Join(", ", Genres.Select(g => g.Name));
        }
    }
}
