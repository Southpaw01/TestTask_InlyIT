using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using TestTask_InlyIT_WPF.Data.Requests;

namespace TestTask_InlyIT_WPF.Converters
{
    public class SortOptionToStringConverter : IValueConverter
    {
        private static readonly Dictionary<SortOption, string> Map = new()
    {
        { SortOption.Name, "Название" },
        { SortOption.KinopoiskRating, "Рейтинг Кинопоиска" },
        { SortOption.ImdbRating, "Рейтинг IMDb" },
        { SortOption.Year, "Год" }
    };

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is SortOption option && Map.TryGetValue(option, out var displayName))
                return displayName;
            return value?.ToString() ?? "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
