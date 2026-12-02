using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ColumnStirrupItem : ObservableObject
{
	private string aoen6yBTUwe;

	private int jVAn6SVs6U5;

	private string dRvn6WHam8y = "D6";

	private string UpRn680HPyG = "M_T1";

	private string NnTn65AC2uq = "Stirrup - 90 deg";

	private StirrupDistributionType Sjhn6ucrpCY = StirrupDistributionType.ThreeZone;

	private double KGnn61qWe1p = 100.0;

	private double h5Dn67kKjRM = 200.0;

	internal static object n29TcMhFV6TTqJkiLxy3;

	public string StoryName
	{
		get
		{
			return aoen6yBTUwe;
		}
		set
		{
			aoen6yBTUwe = value;
			OnPropertyChanged("StoryName");
		}
	}

	public int StoryIndex
	{
		get
		{
			return jVAn6SVs6U5;
		}
		set
		{
			jVAn6SVs6U5 = value;
			OnPropertyChanged("StoryIndex");
		}
	}

	public string Diameter
	{
		get
		{
			return dRvn6WHam8y;
		}
		set
		{
			dRvn6WHam8y = value;
			OnPropertyChanged("Diameter");
		}
	}

	public string Shape
	{
		get
		{
			return UpRn680HPyG;
		}
		set
		{
			UpRn680HPyG = value;
			OnPropertyChanged("Shape");
		}
	}

	public string Hook
	{
		get
		{
			return NnTn65AC2uq;
		}
		set
		{
			NnTn65AC2uq = value;
			OnPropertyChanged("Hook");
		}
	}

	public StirrupDistributionType DistributionType
	{
		get
		{
			return Sjhn6ucrpCY;
		}
		set
		{
			if (Sjhn6ucrpCY != value)
			{
				Sjhn6ucrpCY = value;
				OnPropertyChanged("DistributionType");
				OnPropertyChanged("IsUniform");
				OnPropertyChanged("IsTwoZone");
				OnPropertyChanged("IsThreeZone");
				OnPropertyChanged("IsLapZone");
			}
		}
	}

	public bool IsUniform
	{
		get
		{
			return DistributionType == StirrupDistributionType.Uniform;
		}
		set
		{
			if (value)
			{
				DistributionType = StirrupDistributionType.Uniform;
			}
		}
	}

	public bool IsTwoZone
	{
		get
		{
			return DistributionType == StirrupDistributionType.TwoZone;
		}
		set
		{
			if (value)
			{
				DistributionType = StirrupDistributionType.TwoZone;
			}
		}
	}

	public bool IsThreeZone
	{
		get
		{
			return DistributionType == StirrupDistributionType.ThreeZone;
		}
		set
		{
			if (value)
			{
				DistributionType = StirrupDistributionType.ThreeZone;
			}
		}
	}

	public bool IsLapZone
	{
		get
		{
			return DistributionType == StirrupDistributionType.LapZone;
		}
		set
		{
			if (value)
			{
				DistributionType = StirrupDistributionType.LapZone;
			}
		}
	}

	public double SpacingSupport
	{
		get
		{
			return KGnn61qWe1p;
		}
		set
		{
			KGnn61qWe1p = value;
			OnPropertyChanged("SpacingSupport");
		}
	}

	public double SpacingCenter
	{
		get
		{
			return h5Dn67kKjRM;
		}
		set
		{
			h5Dn67kKjRM = value;
			OnPropertyChanged("SpacingCenter");
		}
	}

	internal static bool ujsbr0hFnsI5WHoM6r7k()
	{
		return n29TcMhFV6TTqJkiLxy3 == null;
	}
}
