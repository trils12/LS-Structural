using System.Runtime.CompilerServices;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.WallDetailing;

public class WallMainRebarConfig : ObservableObject
{
	private string QE0ngXCjLD6;

	private int ehRng09NsOb;

	[CompilerGenerated]
	private double FE3ng2RL2mx;

	[CompilerGenerated]
	private double hNdngfK4XP6;

	private WallRebarDistributionType VB6ngIHPTn2;

	private string lnVngyMBaqj = "D16";

	private double JopngS1uCof = 200.0;

	private int iSTngWOL0rs;

	private string KUOng8ti2NT = "D14";

	private double Efwng5MqOFb = 200.0;

	private double BxanguAhe23 = 400.0;

	private double HYong18uOqq = 100.0;

	private int y84ng7JOXnP = 6;

	private int ASangOOrvhL = 8;

	private int Mr8ngqhixKZ = 2;

	private int nQQnggbAlb5 = 2;

	private bool vktngacugI0;

	private bool uZ4ngKS2baL;

	private bool OcEngE6E5Go;

	internal static object YX7XxNhpXamFdKj6pKm3;

	public string StoryName
	{
		get
		{
			return QE0ngXCjLD6;
		}
		set
		{
			QE0ngXCjLD6 = value;
			OnPropertyChanged("StoryName");
		}
	}

	public int StoryIndex
	{
		get
		{
			return ehRng09NsOb;
		}
		set
		{
			ehRng09NsOb = value;
			OnPropertyChanged("StoryIndex");
		}
	}

	public double SectionB
	{
		[CompilerGenerated]
		get
		{
			return FE3ng2RL2mx;
		}
		[CompilerGenerated]
		set
		{
			FE3ng2RL2mx = value;
		}
	}

	public double SectionH
	{
		[CompilerGenerated]
		get
		{
			return hNdngfK4XP6;
		}
		[CompilerGenerated]
		set
		{
			hNdngfK4XP6 = value;
		}
	}

	public WallRebarDistributionType DistributionType
	{
		get
		{
			return VB6ngIHPTn2;
		}
		set
		{
			if (VB6ngIHPTn2 != value)
			{
				VB6ngIHPTn2 = value;
				OnPropertyChanged("DistributionType");
				OnPropertyChanged("IsUniform");
				OnPropertyChanged("IsConcentratedEnds");
			}
		}
	}

	public bool IsUniform
	{
		get
		{
			return DistributionType == WallRebarDistributionType.Uniform;
		}
		set
		{
			if (value)
			{
				DistributionType = WallRebarDistributionType.Uniform;
			}
		}
	}

	public bool IsConcentratedEnds
	{
		get
		{
			return DistributionType == WallRebarDistributionType.ConcentratedEnds;
		}
		set
		{
			if (value)
			{
				DistributionType = WallRebarDistributionType.ConcentratedEnds;
			}
		}
	}

	public string PrimaryDiameter
	{
		get
		{
			return lnVngyMBaqj;
		}
		set
		{
			lnVngyMBaqj = value;
			OnPropertyChanged("PrimaryDiameter");
		}
	}

	public double PrimarySpacing
	{
		get
		{
			return JopngS1uCof;
		}
		set
		{
			JopngS1uCof = value;
			OnPropertyChanged("PrimarySpacing");
		}
	}

	public int TotalQuantity
	{
		get
		{
			return iSTngWOL0rs;
		}
		set
		{
			iSTngWOL0rs = value;
			OnPropertyChanged("TotalQuantity");
		}
	}

	public string SecondaryDiameter
	{
		get
		{
			return KUOng8ti2NT;
		}
		set
		{
			KUOng8ti2NT = value;
			OnPropertyChanged("SecondaryDiameter");
		}
	}

	public double SecondarySpacing
	{
		get
		{
			return Efwng5MqOFb;
		}
		set
		{
			Efwng5MqOFb = value;
			OnPropertyChanged("SecondarySpacing");
		}
	}

	public double EndZoneLength
	{
		get
		{
			return BxanguAhe23;
		}
		set
		{
			BxanguAhe23 = value;
			OnPropertyChanged("EndZoneLength");
		}
	}

	public double EndZoneSpacing
	{
		get
		{
			return HYong18uOqq;
		}
		set
		{
			HYong18uOqq = value;
			OnPropertyChanged("EndZoneSpacing");
		}
	}

	public int EndZoneQuantityX
	{
		get
		{
			return y84ng7JOXnP;
		}
		set
		{
			y84ng7JOXnP = value;
			OnPropertyChanged("EndZoneQuantityX");
		}
	}

	public int CenterQuantityX
	{
		get
		{
			return ASangOOrvhL;
		}
		set
		{
			ASangOOrvhL = value;
			OnPropertyChanged("CenterQuantityX");
		}
	}

	public int QuantityY
	{
		get
		{
			return Mr8ngqhixKZ;
		}
		set
		{
			Mr8ngqhixKZ = value;
			OnPropertyChanged("QuantityY");
		}
	}

	public int QuantityLayers
	{
		get
		{
			return nQQnggbAlb5;
		}
		set
		{
			nQQnggbAlb5 = value;
			OnPropertyChanged("QuantityLayers");
		}
	}

	public bool IsDowel
	{
		get
		{
			return vktngacugI0;
		}
		set
		{
			vktngacugI0 = value;
			OnPropertyChanged("IsDowel");
		}
	}

	public bool HasTopAnchor
	{
		get
		{
			return uZ4ngKS2baL;
		}
		set
		{
			uZ4ngKS2baL = value;
			OnPropertyChanged("HasTopAnchor");
		}
	}

	public bool HasBoundaryY
	{
		get
		{
			return OcEngE6E5Go;
		}
		set
		{
			OcEngE6E5Go = value;
			OnPropertyChanged("HasBoundaryY");
		}
	}

	internal static bool gLdSeEhp0J6yFePARhhW()
	{
		return YX7XxNhpXamFdKj6pKm3 == null;
	}
}
