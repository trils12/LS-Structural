using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

public class FloorLoadLayer : ObservableObject
{
	private string sbenZ3rBD1H = string.Empty;

	private double UrwnZZ1ZMUH;

	private double g44nZP9oBlC;

	private double gQQnZRactBU;

	private static object WpsQJMhEd59rHl8kEmS4;

	public string Name
	{
		get
		{
			return sbenZ3rBD1H;
		}
		set
		{
			sbenZ3rBD1H = value;
			OnPropertyChanged("Name");
		}
	}

	public double Thickness
	{
		get
		{
			return UrwnZZ1ZMUH;
		}
		set
		{
			UrwnZZ1ZMUH = value;
			OnPropertyChanged("Thickness");
			OnPropertyChanged("Load");
			OnPropertyChanged("DesignLoad");
		}
	}

	public double UnitWeight
	{
		get
		{
			return g44nZP9oBlC;
		}
		set
		{
			g44nZP9oBlC = value;
			OnPropertyChanged("UnitWeight");
			OnPropertyChanged("Load");
			OnPropertyChanged("DesignLoad");
		}
	}

	public double LoadFactor
	{
		get
		{
			return gQQnZRactBU;
		}
		set
		{
			gQQnZRactBU = value;
			OnPropertyChanged("LoadFactor");
			OnPropertyChanged("DesignLoad");
		}
	}

	public double Load
	{
		get
		{
			if (Thickness != 0.0)
			{
				return Thickness / 1000.0 * UnitWeight;
			}
			return UnitWeight;
		}
	}

	public double DesignLoad => Load * LoadFactor;

	internal static bool DxV9RWhEpFW7GE8wjAq1()
	{
		return WpsQJMhEd59rHl8kEmS4 == null;
	}
}
