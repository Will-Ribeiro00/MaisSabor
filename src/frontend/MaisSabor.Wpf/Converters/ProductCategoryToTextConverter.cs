using MaisSabor.Domain.Enums;
using System.Globalization;
using System.Windows.Data;

namespace MaisSabor.Wpf.Converters;

public class ProductCategoryToTextConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            ProductCategory.Protein => "Proteína",
            ProductCategory.SideDish => "Acompanhamento",
            ProductCategory.Drink => "Bebida",
            ProductCategory.Dessert => "Sobremesa",
            _ => string.Empty
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
