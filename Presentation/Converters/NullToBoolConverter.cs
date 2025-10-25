// File: Presentation/Converters/NullToBoolConverter.cs
using System;
using System.Globalization;
using System.Windows.Data;

namespace Presentation.Converters
{
    public class NullToBoolConverter : IValueConverter
    {
        public bool Invert { get; set; } = false;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var isNotNull = value != null;
            return Invert ? !isNotNull : isNotNull;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}


