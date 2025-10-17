using System.Globalization;

namespace AllSet.Converters
{
    public class CalendarDateStyleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is CalendarDay day)
            {
                if (day.IsSelected)
                {
                    return Colors.Blue; // Selected date - blue background
                }
                else if (day.IsToday)
                {
                    return Colors.LightBlue; // Today - light blue background
                }
                else if (!day.IsCurrentMonth)
                {
                    return Colors.LightGray; // Other month - gray background
                }
                else
                {
                    return Colors.Transparent; // Current month - transparent background
                }
            }
            return Colors.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class CalendarDateTextColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is CalendarDay day)
            {
                if (day.IsSelected)
                {
                    return Colors.White; // Selected date - white text
                }
                else if (!day.IsCurrentMonth)
                {
                    return Colors.Gray; // Other month - gray text
                }
                else
                {
                    return Colors.Black; // Current month - black text
                }
            }
            return Colors.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class CalendarDateFontAttributesConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is CalendarDay day)
            {
                if (day.IsToday)
                {
                    return FontAttributes.Bold; // Today - bold text
                }
                else
                {
                    return FontAttributes.None; // Other dates - normal text
                }
            }
            return FontAttributes.None;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}


