using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace TestTask_InlyIT_WPF.Converters
{
    public class RatingToColorConverter : IValueConverter
    {
        private static readonly SolidColorBrush FallbackColor = Brushes.Black;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return FallbackColor;

            string raw = value.ToString();

            if (!double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out double rating))
                return FallbackColor;

            rating = Math.Clamp(rating, 0, 10);

            Color start, middle, end;
            start = (Color)ColorConverter.ConvertFromString("#E74C3C");
            middle = (Color)ColorConverter.ConvertFromString("#F1C40F");
            end = (Color)ColorConverter.ConvertFromString("#2ECC71");

            Color result;

            if (rating <= 5)
            {
                double t = rating / 5;
                result = InterpolateColor(start, middle, t);
            }
            else
            {
                double t = (rating - 5) / 5;
                result = InterpolateColor(middle, end, t);
            }

            return new SolidColorBrush(result);
        }

        private static Color InterpolateColor(Color from, Color to, double t)
        {
            byte r = (byte)(from.R + (to.R - from.R) * t);
            byte g = (byte)(from.G + (to.G - from.G) * t);
            byte b = (byte)(from.B + (to.B - from.B) * t);
            return Color.FromRgb(r, g, b);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
