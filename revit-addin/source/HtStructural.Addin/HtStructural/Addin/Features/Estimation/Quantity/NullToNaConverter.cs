using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public class NullToNaConverter : IValueConverter
{
	private readonly string gL9njmmfVFa;

	private static object UQxvs0hKxIbbDLykfgmP;

	public NullToNaConverter(string string_1)
	{
		gL9njmmfVFa = string_1;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is ComponentSelectionItem componentSelectionItem)
		{
			return componentSelectionItem.bQJnmphcx5Z(gL9njmmfVFa);
		}
		return "N/A";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool O3C0TFhKmc0nJNQ7jrMk()
	{
		return UQxvs0hKxIbbDLykfgmP == null;
	}
}
