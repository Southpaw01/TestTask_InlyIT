using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.DirectoryServices;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;

namespace TestTask_InlyIT_WPF.Data.Requests
{
    public enum SortOption
    {
        Name,
        KinopoiskRating,
        ImdbRating,
        Year
    }

    public class FilterRequest
    {
        public int? GenreId { get; set; }
        public int? CountryId { get; set; }
        public SortOption SortBy { get; set; }
        public bool SortOrder { get; set; }

        public int? YearFrom { get; set; }
        public int? YearTo { get; set; }

        public bool? IsFavorite { get ; set; } 
    }
}
