using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.Unsorted;

public class CheckNameLocalizationConverter : IValueConverter
{
	private static object Iglc60hyGCvGNOwT70YD;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is string text))
		{
			return value;
		}
		if (text != null)
		{
			switch (text.Length)
			{
			case 18:
			{
				char c = text[17];
				if (c != 'X')
				{
					if (c == 'Y' && text == "On dinh lat truc Y")
					{
						return "Ổn định lật trục Y";
					}
				}
				else if (text == "On dinh lat truc X")
				{
					return "Ổn định lật trục X";
				}
				break;
			}
			case 13:
				if (text == "On dinh truot")
				{
					return "Ổn định trượt";
				}
				break;
			case 16:
			{
				char c = text[15];
				if (c != 'X')
				{
					if (c == 'Y' && text == "Ham luong thep Y")
					{
						return "Hàm lượng thép Y";
					}
				}
				else if (text == "Ham luong thep X")
				{
					return "Hàm lượng thép X";
				}
				break;
			}
			case 14:
			{
				char c = text[13];
				if (c != '1')
				{
					if (c == '2' && text == "Choc thung TH2")
					{
						return "Chọc thủng TH2";
					}
				}
				else if (text == "Choc thung TH1")
				{
					return "Chọc thủng TH1";
				}
				break;
			}
			}
		}
		return text;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool eMHNQ0hyhjV0km8mTCyx()
	{
		return Iglc60hyGCvGNOwT70YD == null;
	}
}
