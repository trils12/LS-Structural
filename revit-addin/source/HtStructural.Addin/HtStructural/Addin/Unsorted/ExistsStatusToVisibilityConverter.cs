using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;

namespace HtStructural.Addin.Unsorted;

public class ExistsStatusToVisibilityConverter : IValueConverter
{
	[CompilerGenerated]
	private bool kOy0v0neYJ;

	private static object iQPBBnh1GAf1QkQg6fjg;

	public bool IsInverted
	{
		[CompilerGenerated]
		get
		{
			return kOy0v0neYJ;
		}
		[CompilerGenerated]
		set
		{
			kOy0v0neYJ = value;
		}
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is string text))
		{
			return Visibility.Collapsed;
		}
		bool flag = text == "Đã tồn tại";
		return (!((!IsInverted) ? (!flag) : flag)) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool uYF3oUh1hQiMq9yQRMpb()
	{
		return iQPBBnh1GAf1QkQg6fjg == null;
	}
}
