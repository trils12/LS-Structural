
namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class WallLoadLevelItem : ObservableObject
{
	private string KNvnEBRBwCQ;

	private double XcNnEGHMGfB;

	private double x1UnEhi1V3i;

	private double JpBnEwtH3GO = 200.0;

	private double quTnEQDEaIg;

	private double o9GnE6wn73p;

	private double g40nErCCewk;

	private bool WkvnEXrlEHy;

	internal static object eCPMGvhtWUmoikgSraEV;

	public bool IsRevitLevel => WkvnEXrlEHy;

	public string Name
	{
		get
		{
			return KNvnEBRBwCQ;
		}
		set
		{
			KNvnEBRBwCQ = value;
			OnPropertyChanged("Name");
		}
	}

	public double Elevation => XcNnEGHMGfB;

	public double FloorHeight => x1UnEhi1V3i;

	public double BeamHeight
	{
		get
		{
			return JpBnEwtH3GO;
		}
		set
		{
			if (JpBnEwtH3GO != value)
			{
				JpBnEwtH3GO = value;
				OnPropertyChanged("BeamHeight");
				if (WkvnEXrlEHy)
				{
					double num = x1UnEhi1V3i * 1000.0 - JpBnEwtH3GO;
					WallHeight = ((num <= 0.0) ? 0.0 : num);
				}
			}
		}
	}

	public double WallHeight
	{
		get
		{
			return quTnEQDEaIg;
		}
		set
		{
			if (quTnEQDEaIg != value)
			{
				quTnEQDEaIg = value;
				OnPropertyChanged("WallHeight");
			}
		}
	}

	public double StandardLoad
	{
		get
		{
			return o9GnE6wn73p;
		}
		set
		{
			o9GnE6wn73p = value;
			OnPropertyChanged("StandardLoad");
		}
	}

	public double DesignLoad
	{
		get
		{
			return g40nErCCewk;
		}
		set
		{
			g40nErCCewk = value;
			OnPropertyChanged("DesignLoad");
		}
	}

	public WallLoadLevelItem(string string_1, double double_6, double double_7, bool bool_1, double? nullable_0 = null)
	{
		KNvnEBRBwCQ = string_1;
		XcNnEGHMGfB = double_6;
		x1UnEhi1V3i = double_7;
		WkvnEXrlEHy = bool_1;
		if (!bool_1)
		{
			quTnEQDEaIg = nullable_0 ?? 900.0;
		}
		else
		{
			quTnEQDEaIg = x1UnEhi1V3i * 1000.0 - JpBnEwtH3GO;
		}
	}

	internal static bool wtDZ1fht89dJJTKmNrwD()
	{
		return eCPMGvhtWUmoikgSraEV == null;
	}
}
