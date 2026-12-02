using System.ComponentModel;
using System.Windows.Media;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Unsorted;

public class DarkThemeColors : INotifyPropertyChanged
{
	private static DarkThemeColors GbaseTF6P6r;

	private SolidColorBrush eaNse3EYPP7;

	private SolidColorBrush iUJseZ0OJtG;

	private SolidColorBrush Mo5sePaypul;

	private SolidColorBrush iAeseRSOHCE;

	private SolidColorBrush d3sseJElTjP;

	private SolidColorBrush nHyseDR3dLR;

	private static object SWgW1DwL9YflrMZS8wV3;

	public static DarkThemeColors Instance => GbaseTF6P6r ?? (GbaseTF6P6r = new DarkThemeColors());

	public SolidColorBrush BackgroundColor
	{
		get
		{
			return eaNse3EYPP7;
		}
		set
		{
			eaNse3EYPP7 = value;
			iEusecZFcAP("BackgroundColor");
		}
	}

	public SolidColorBrush ItemBackgroundColor
	{
		get
		{
			return iUJseZ0OJtG;
		}
		set
		{
			iUJseZ0OJtG = value;
			iEusecZFcAP("ItemBackgroundColor");
		}
	}

	public SolidColorBrush ForegroundColor
	{
		get
		{
			return Mo5sePaypul;
		}
		set
		{
			Mo5sePaypul = value;
			iEusecZFcAP("ForegroundColor");
		}
	}

	public SolidColorBrush BorderColor
	{
		get
		{
			return iAeseRSOHCE;
		}
		set
		{
			iAeseRSOHCE = value;
			iEusecZFcAP("BorderColor");
		}
	}

	public SolidColorBrush SelectedColor
	{
		get
		{
			return d3sseJElTjP;
		}
		set
		{
			d3sseJElTjP = value;
			iEusecZFcAP("SelectedColor");
		}
	}

	public SolidColorBrush HoverColor
	{
		get
		{
			return nHyseDR3dLR;
		}
		set
		{
			nHyseDR3dLR = value;
			iEusecZFcAP("HoverColor");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private DarkThemeColors()
	{
		LTvseNmr69u();
	}

	public void LTvseNmr69u()
	{
		bool flag = false;
		try
		{
			flag = UIThemeManager.CurrentTheme == UITheme.Dark;
		}
		catch
		{
			flag = false;
		}
		if (flag)
		{
			BackgroundColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#222933"));
			ItemBackgroundColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2b2b2b"));
			ForegroundColor = new SolidColorBrush(Colors.WhiteSmoke);
			BorderColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#444444"));
			SelectedColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#35496a"));
			HoverColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3e3e42"));
		}
		else
		{
			BackgroundColor = new SolidColorBrush(Colors.White);
			ItemBackgroundColor = new SolidColorBrush(Colors.White);
			ForegroundColor = new SolidColorBrush(Colors.Black);
			BorderColor = new SolidColorBrush(Colors.LightGray);
			SelectedColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#cce8ff"));
			HoverColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#e5f3ff"));
		}
	}

	protected void iEusecZFcAP(string string_0)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_0));
	}

	internal static bool Dr1G8RwLxCUqj30TV2y2()
	{
		return SWgW1DwL9YflrMZS8wV3 == null;
	}
}
