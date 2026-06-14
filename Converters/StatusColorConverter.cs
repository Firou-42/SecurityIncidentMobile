using System.Globalization;
using SecurityIncidentMobile.Models;

namespace SecurityIncidentMobile.Converters;

public class StatusColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is IncidentStatus status)
        {
            return status switch
            {
                IncidentStatus.Зарегистрирован => Colors.Red,
                IncidentStatus.В_Анализе => Colors.Orange,
                IncidentStatus.Локализован => Colors.Gold,
                IncidentStatus.Устранён => Colors.Green,
                IncidentStatus.Ложное_Срабатывание => Colors.Gray,
                _ => Colors.Black
            };
        }
        return Colors.Black;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class IsNotNullOrEmptyConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string str)
            return !string.IsNullOrWhiteSpace(str);
        return false;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class StatsButtonColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isActive && isActive)
            return Colors.DarkBlue;
        return Colors.Gray;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}