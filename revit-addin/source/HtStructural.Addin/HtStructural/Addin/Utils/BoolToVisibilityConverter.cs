using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;

namespace HtStructural.Addin.Utils;

public class BoolToVisibilityConverter : IValueConverter
{
	[CompilerGenerated]
	private bool dC8npZiy4Wv;

	internal static object QUVuuFwnIa9osii15LSM;

	public bool Inverse
	{
		[CompilerGenerated]
		get
		{
			return dC8npZiy4Wv;
		}
		[CompilerGenerated]
		set
		{
			dC8npZiy4Wv = value;
		}
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num;
		bool flag = default;
		if (!(value is bool))
		{
			num = 0;
		}
		else
		{
			flag = (bool)value;
			num = 1;
		}
		bool flag2 = (byte)((uint)num & (flag ? 1u : 0u)) != 0;
		if (parameter is string text && text.Equals("Inverse", StringComparison.OrdinalIgnoreCase))
		{
			flag2 = !flag2;
		}
		if (Inverse)
		{
			flag2 = !flag2;
		}
		return (!flag2) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool OLvf2CwnyP9H4PO2lCbG()
	{
		return QUVuuFwnIa9osii15LSM == null;
	}
}
