using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace LOLTracker.Converters
{
    public class BoolToWinLoseConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool b ? (b ? "Win" : "Lose") : "—";

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class BoolToWinLoseColorConverter : IValueConverter
    {
        private static readonly SolidColorBrush WinBrush = new(Color.FromRgb(0x1a, 0x8a, 0x4c));
        private static readonly SolidColorBrush LoseBrush = new(Color.FromRgb(0xc0, 0x39, 0x2b));

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool b ? (b ? WinBrush : LoseBrush) : LoseBrush;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class BoolToWinLoseBgConverter : IValueConverter
    {
        private static readonly SolidColorBrush WinBrush = new(Color.FromArgb(0x30, 0x1a, 0x8a, 0x4c));
        private static readonly SolidColorBrush LoseBrush = new(Color.FromArgb(0x30, 0xc0, 0x39, 0x2b));

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool b ? (b ? WinBrush : LoseBrush) : LoseBrush;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class WinrateToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double wr)
            {
                if (wr >= 55) return new SolidColorBrush(Color.FromRgb(0x1a, 0x8a, 0x4c));
                if (wr <= 45) return new SolidColorBrush(Color.FromRgb(0xc0, 0x39, 0x2b));
            }
            return new SolidColorBrush(Color.FromRgb(0x9a, 0xa4, 0xb8));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class KdaToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double kda)
            {
                if (kda >= 3) return new SolidColorBrush(Color.FromRgb(0xc8, 0x9b, 0x3c));
                if (kda <= 1) return new SolidColorBrush(Color.FromRgb(0xc0, 0x39, 0x2b));
            }
            return new SolidColorBrush(Color.FromRgb(0x9a, 0xa4, 0xb8));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool b && b ? Visibility.Visible : Visibility.Collapsed;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class InverseBoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool b && !b ? Visibility.Visible : Visibility.Collapsed;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class ViewToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter is string p && value != null)
                return value.ToString() == p ? Visibility.Visible : Visibility.Collapsed;
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value != null ? Visibility.Visible : Visibility.Collapsed;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class StringFormatConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => string.Format(parameter?.ToString() ?? "{0}", value);

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
