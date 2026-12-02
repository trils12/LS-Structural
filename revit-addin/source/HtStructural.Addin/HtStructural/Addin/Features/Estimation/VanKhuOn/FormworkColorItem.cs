using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Estimation.VanKhuOn;

public class FormworkColorItem : INotifyPropertyChanged
{
	private string reusHgNRsT7;

	[CompilerGenerated]
	private string O9IsHaK3UPR;

	[CompilerGenerated]
	private string teLsHK50ZHS;

	[CompilerGenerated]
	private string af9sHECNUCY;

	private static object KxptHKwHxcvtqRg6ggA6;

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return O9IsHaK3UPR;
		}
		[CompilerGenerated]
		set
		{
			O9IsHaK3UPR = value;
		}
	}

	public string DisplayNameVi
	{
		[CompilerGenerated]
		get
		{
			return teLsHK50ZHS;
		}
		[CompilerGenerated]
		set
		{
			teLsHK50ZHS = value;
		}
	}

	public string DefaultColorHex
	{
		[CompilerGenerated]
		get
		{
			return af9sHECNUCY;
		}
		[CompilerGenerated]
		set
		{
			af9sHECNUCY = value;
		}
	}

	public string ColorHex
	{
		get
		{
			return reusHgNRsT7;
		}
		set
		{
			if (reusHgNRsT7 != value)
			{
				reusHgNRsT7 = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ColorHex"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Brush"));
			}
		}
	}

	public SolidColorBrush Brush
	{
		get
		{
			try
			{
				if (string.IsNullOrWhiteSpace(reusHgNRsT7))
				{
					return Brushes.Gray;
				}
				SolidColorBrush solidColorBrush = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(reusHgNRsT7));
				((Freezable)solidColorBrush).Freeze();
				return solidColorBrush;
			}
			catch
			{
				return Brushes.Gray;
			}
		}
	}

	public Autodesk.Revit.DB.Color RevitColor
	{
		get
		{
			try
			{
				if (string.IsNullOrWhiteSpace(reusHgNRsT7))
				{
					return new Autodesk.Revit.DB.Color(128, 128, 128);
				}
				string text = reusHgNRsT7.TrimStart('#');
				byte red = byte.Parse(text.Substring(0, 2), NumberStyles.HexNumber);
				byte green = byte.Parse(text.Substring(2, 2), NumberStyles.HexNumber);
				byte blue = byte.Parse(text.Substring(4, 2), NumberStyles.HexNumber);
				return new Autodesk.Revit.DB.Color(red, green, blue);
			}
			catch
			{
				return new Autodesk.Revit.DB.Color(128, 128, 128);
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	internal static bool NGLenkwHmQuDXrN5Daxi()
	{
		return KxptHKwHxcvtqRg6ggA6 == null;
	}
}
