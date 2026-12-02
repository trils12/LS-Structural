using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

public class ShearWallOpening : ObservableObject
{
	private string TZenOxcCWuH = "Opening";

	private double qg4nOmmqqw5;

	private double amYnOjQbK9K;

	private double R12nONI9DeU = 900.0;

	private double zGHnOcArDl1 = 2100.0;

	internal static object K58G9LhpC4usUUY4XYDm;

	public string Name
	{
		get
		{
			return TZenOxcCWuH;
		}
		set
		{
			TZenOxcCWuH = value;
			OnPropertyChanged("Name");
		}
	}

	public double OffsetX
	{
		get
		{
			return qg4nOmmqqw5;
		}
		set
		{
			qg4nOmmqqw5 = value;
			OnPropertyChanged("OffsetX");
		}
	}

	public double OffsetZ
	{
		get
		{
			return amYnOjQbK9K;
		}
		set
		{
			amYnOjQbK9K = value;
			OnPropertyChanged("OffsetZ");
		}
	}

	public double Width
	{
		get
		{
			return R12nONI9DeU;
		}
		set
		{
			R12nONI9DeU = value;
			OnPropertyChanged("Width");
		}
	}

	public double Height
	{
		get
		{
			return zGHnOcArDl1;
		}
		set
		{
			zGHnOcArDl1 = value;
			OnPropertyChanged("Height");
		}
	}

	internal static bool OcA0Rjhpii5yOQ5FeK6a()
	{
		return K58G9LhpC4usUUY4XYDm == null;
	}
}
