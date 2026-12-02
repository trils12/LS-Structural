using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnHienAnalyticalModel;

public class NodeConnectivitySettings : ObservableObject
{
	private double gS2jxzoyqBU = 5.0;

	private string SaajmVQYt53 = "#2E7D32";

	private string sHdjmnjwp0A = "#D32F2F";

	private int e3CjmsD5UQT;

	private int SvHjmH3v286;

	internal static object aGeBhV60qHARGuNMkDcM;

	public double ToleranceMm
	{
		get
		{
			return gS2jxzoyqBU;
		}
		set
		{
			gS2jxzoyqBU = value;
			OnPropertyChanged("ToleranceMm");
		}
	}

	public string ConnectedColorHex
	{
		get
		{
			return SaajmVQYt53;
		}
		set
		{
			SaajmVQYt53 = value;
			OnPropertyChanged("ConnectedColorHex");
			OnPropertyChanged("ConnectedBrush");
		}
	}

	public string UnconnectedColorHex
	{
		get
		{
			return sHdjmnjwp0A;
		}
		set
		{
			sHdjmnjwp0A = value;
			OnPropertyChanged("UnconnectedColorHex");
			OnPropertyChanged("UnconnectedBrush");
		}
	}

	public int ConnectedCount
	{
		get
		{
			return e3CjmsD5UQT;
		}
		set
		{
			e3CjmsD5UQT = value;
			OnPropertyChanged("ConnectedCount");
			OnPropertyChanged("TotalCount");
		}
	}

	public int UnconnectedCount
	{
		get
		{
			return SvHjmH3v286;
		}
		set
		{
			SvHjmH3v286 = value;
			OnPropertyChanged("UnconnectedCount");
			OnPropertyChanged("TotalCount");
		}
	}

	public int TotalCount => ConnectedCount + UnconnectedCount;

	public SolidColorBrush ConnectedBrush
	{
		get
		{
			try
			{
				return new SolidColorBrush((Color)ColorConverter.ConvertFromString(ConnectedColorHex ?? "#2E7D32"));
			}
			catch
			{
				return new SolidColorBrush(Colors.Green);
			}
		}
	}

	public SolidColorBrush UnconnectedBrush
	{
		get
		{
			try
			{
				return new SolidColorBrush((Color)ColorConverter.ConvertFromString(UnconnectedColorHex ?? "#D32F2F"));
			}
			catch
			{
				return new SolidColorBrush(Colors.Red);
			}
		}
	}

	internal static bool V0dX9M60gm7HsghB11bD()
	{
		return aGeBhV60qHARGuNMkDcM == null;
	}
}
