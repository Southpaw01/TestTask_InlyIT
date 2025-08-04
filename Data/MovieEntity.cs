using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestTask_InlyIT_WPF.Data
{
    public class MovieEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        public string? NameRu { get; set; }
        public string? NameEn { get; set; }
        public string? NameOriginal { get; set; }
        public double? RatingKinopoisk { get; set; }
        public double? RatingImdb { get; set; }
        public int? Year { get; set; }
        public string? Type { get; set; }
        public string? PosterUrl { get; set; }
        public string? PosterUrlPreview { get; set; }
        public bool IsFavorite { get; set; }

        public ICollection<GenreEntity> Genres { get; set; } = [];
        public ICollection<CountryEntity> Countries { get; set; } = [];
    }
}
