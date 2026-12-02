using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.WallDetailing;

public class WallDetailModel : ObservableObject
{
	[CompilerGenerated]
	private List<WallStory> E5unaZ91oGV = new List<WallStory>();

	[CompilerGenerated]
	private string PmKnaP2Der0;

	private double g9dnaRLAk2U = 25.0;

	[CompilerGenerated]
	private ObservableCollection<WallMainRebarConfig> HfDnaJursky = new ObservableCollection<WallMainRebarConfig>();

	[CompilerGenerated]
	private ObservableCollection<WallStirrupConfig> TaHnaD06TI5 = new ObservableCollection<WallStirrupConfig>();

	private double hi0nabR2cSd = 40.0;

	private bool hC1navFxsxh;

	private double qB5naBxZhYs = 100.0;

	private bool gVonaGvq5gH = true;

	private double HBHnahOVP9o = 50.0;

	private double wLUnawiLK7C = 700.0;

	private double Kp3naQle0DJ = 400.0;

	private double kXIna6T69sp = 300.0;

	private double wLEnarHbgPi = 150.0;

	private double BDpnaX6v36E = 4.0;

	private bool sqwna0bxAXq;

	private double p9pna2KTK6y = 51.0;

	private double j9Hnaf6tfif = 30.0;

	private double IJOnaIk0Nax = 30.0;

	private double BCynayOCtdw = 300.0;

	private double BhXnaSWlKvw = 150.0;

	private string P3InaWs01OO = "Comments";

	private string j2Xna8dknLP;

	private static object VQATrGhpSBYo090usCYr;

	public List<WallStory> Stories
	{
		[CompilerGenerated]
		get
		{
			return E5unaZ91oGV;
		}
		[CompilerGenerated]
		set
		{
			E5unaZ91oGV = value;
		}
	}

	public string HostMark
	{
		[CompilerGenerated]
		get
		{
			return PmKnaP2Der0;
		}
		[CompilerGenerated]
		set
		{
			PmKnaP2Der0 = value;
		}
	}

	public double Cover
	{
		get
		{
			return g9dnaRLAk2U;
		}
		set
		{
			g9dnaRLAk2U = value;
			OnPropertyChanged("Cover");
		}
	}

	public ObservableCollection<WallMainRebarConfig> MainRebarList
	{
		[CompilerGenerated]
		get
		{
			return HfDnaJursky;
		}
		[CompilerGenerated]
		set
		{
			HfDnaJursky = value;
		}
	}

	public ObservableCollection<WallStirrupConfig> StirrupList
	{
		[CompilerGenerated]
		get
		{
			return TaHnaD06TI5;
		}
		[CompilerGenerated]
		set
		{
			TaHnaD06TI5 = value;
		}
	}

	public double LapLengthMultiplier
	{
		get
		{
			return hi0nabR2cSd;
		}
		set
		{
			hi0nabR2cSd = value;
			OnPropertyChanged("LapLengthMultiplier");
		}
	}

	public bool EnableSoleSplicing
	{
		get
		{
			return hC1navFxsxh;
		}
		set
		{
			hC1navFxsxh = value;
			OnPropertyChanged("EnableSoleSplicing");
		}
	}

	public double SpliceGap
	{
		get
		{
			return qB5naBxZhYs;
		}
		set
		{
			qB5naBxZhYs = value;
			OnPropertyChanged("SpliceGap");
		}
	}

	public bool UseSpliceGapAuto
	{
		get
		{
			return gVonaGvq5gH;
		}
		set
		{
			gVonaGvq5gH = value;
			OnPropertyChanged("UseSpliceGapAuto");
			OnPropertyChanged("UseSpliceGapManual");
		}
	}

	public bool UseSpliceGapManual
	{
		get
		{
			return !gVonaGvq5gH;
		}
		set
		{
			UseSpliceGapAuto = !value;
		}
	}

	public double StirrupOffset
	{
		get
		{
			return HBHnahOVP9o;
		}
		set
		{
			HBHnahOVP9o = value;
			OnPropertyChanged("StirrupOffset");
		}
	}

	public double FoundationHeight
	{
		get
		{
			return wLUnawiLK7C;
		}
		set
		{
			wLUnawiLK7C = value;
			OnPropertyChanged("FoundationHeight");
		}
	}

	public double DowelHorizontalBend
	{
		get
		{
			return Kp3naQle0DJ;
		}
		set
		{
			Kp3naQle0DJ = value;
			OnPropertyChanged("DowelHorizontalBend");
		}
	}

	public double TopAnchorLength
	{
		get
		{
			return kXIna6T69sp;
		}
		set
		{
			kXIna6T69sp = value;
			OnPropertyChanged("TopAnchorLength");
		}
	}

	public double TopAnchorHorizontal
	{
		get
		{
			return wLEnarHbgPi;
		}
		set
		{
			wLEnarHbgPi = value;
			OnPropertyChanged("TopAnchorHorizontal");
		}
	}

	public double SupportZoneDivisor
	{
		get
		{
			return BDpnaX6v36E;
		}
		set
		{
			BDpnaX6v36E = value;
			OnPropertyChanged("SupportZoneDivisor");
		}
	}

	public bool SplitDowelRebar
	{
		get
		{
			return sqwna0bxAXq;
		}
		set
		{
			sqwna0bxAXq = value;
			OnPropertyChanged("SplitDowelRebar");
		}
	}

	public double SectionOffsetThreshold
	{
		get
		{
			return p9pna2KTK6y;
		}
		set
		{
			p9pna2KTK6y = value;
			OnPropertyChanged("SectionOffsetThreshold");
		}
	}

	public double CutRebarLapMultiplier
	{
		get
		{
			return j9Hnaf6tfif;
		}
		set
		{
			j9Hnaf6tfif = value;
			OnPropertyChanged("CutRebarLapMultiplier");
		}
	}

	public double CutRebarBendMultiplier
	{
		get
		{
			return IJOnaIk0Nax;
		}
		set
		{
			IJOnaIk0Nax = value;
			OnPropertyChanged("CutRebarBendMultiplier");
		}
	}

	public double DefaultBeamHeight
	{
		get
		{
			return BCynayOCtdw;
		}
		set
		{
			BCynayOCtdw = value;
			OnPropertyChanged("DefaultBeamHeight");
		}
	}

	public double StraightBarOffsetThreshold
	{
		get
		{
			return BhXnaSWlKvw;
		}
		set
		{
			BhXnaSWlKvw = value;
			OnPropertyChanged("StraightBarOffsetThreshold");
		}
	}

	public string SelectedLevelParameter
	{
		get
		{
			return P3InaWs01OO;
		}
		set
		{
			P3InaWs01OO = value;
			OnPropertyChanged("SelectedLevelParameter");
		}
	}

	public string SelectedQuantityParameter
	{
		get
		{
			return j2Xna8dknLP;
		}
		set
		{
			j2Xna8dknLP = value;
			OnPropertyChanged("SelectedQuantityParameter");
		}
	}

	internal static bool jpWb3RhpWJjT3WE0YArl()
	{
		return VQATrGhpSBYo090usCYr == null;
	}
}
