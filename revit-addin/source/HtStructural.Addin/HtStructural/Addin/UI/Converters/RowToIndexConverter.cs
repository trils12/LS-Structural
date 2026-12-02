using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace HtStructural.Addin.UI.Converters;

public class RowToIndexConverter : IValueConverter
{
	private static object mY6KjQhyQv6hBqJFgO3A;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		DependencyObject val = (DependencyObject)((value is DependencyObject) ? value : null);
		if (val != null)
		{
			DataGridRow dataGridRow = G1N9srtxJW<DataGridRow>(val);
			if (dataGridRow != null)
			{
				return (dataGridRow.GetIndex() + 1).ToString();
			}
		}
		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	private static T G1N9srtxJW<T>(DependencyObject dependencyObject_0) where T : DependencyObject
	{
		DependencyObject parent = VisualTreeHelper.GetParent(dependencyObject_0);
		if (parent != null)
		{
			T val = (T)(object)((parent is T) ? parent : null);
			if (val == null)
			{
				return G1N9srtxJW<T>(parent);
			}
			return val;
		}
		return default;
	}

	internal static bool uTesbwhy66KqtC8SEoLP()
	{
		return mY6KjQhyQv6hBqJFgO3A == null;
	}
}
