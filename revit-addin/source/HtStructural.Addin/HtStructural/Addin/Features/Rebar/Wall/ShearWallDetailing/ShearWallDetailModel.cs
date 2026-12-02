using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Wall.WallDetailing;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

public class ShearWallDetailModel : ObservableObject
{
	[CompilerGenerated]
	private List<ShearWallStory> T9YnqR7OvMQ = new List<ShearWallStory>();

	[CompilerGenerated]
	private string m1snqJrQ4qd;

	private double bTtnqDj7pSN = 25.0;

	[CompilerGenerated]
	private ObservableCollection<WallMainRebarConfig> HQanqbKFGVl = new ObservableCollection<WallMainRebarConfig>();

	[CompilerGenerated]
	private ObservableCollection<WallStirrupConfig> wY6nqvFvslp = new ObservableCollection<WallStirrupConfig>();

	private double qEhnqB0LHQl = 40.0;

	private double kKtnqGDf0hO = 50.0;

	private double CKNnqhpw9cg = 150.0;

	private double xfunqwdXSvZ = 50.0;

	private int o0ynqQ0I12F = 3;

	private int FiWnq6E1KOx = 2;

	private double dUqnqrD0BZf = 300.0;

	private double smfnqX9ciDa = 300.0;

	private double k9Rnq0Ad1Dc = 500.0;

	private bool fFsnq2YsBfm = true;

	private double OyVnqfipO2v = 1000.0;

	private double xZRnqIbJAND;

	private double eSOnqynYJH4 = 50.0;

	private double PWxnqS7BDSj = 50.0;

	private string sxCnqWMQJ8C = "Comments";

	private string jYQnq81t380;

	private RebarHookTypeItem M3Tnq5H6379;

	private RebarHookTypeItem a1DnquuQ11J;

	private RebarBarTypeItem BnInq1HMFs8;

	private double Jopnq7HJ4yH = 400.0;

	private CouplingBeamDiagonalType P0EnqOASkUs = CouplingBeamDiagonalType.FullCrossCages;

	private RebarBarTypeItem whjnqqH4fSB;

	private RebarBarTypeItem VgCnqgM9p09;

	private double Rctnqawxcqf = 100.0;

	private RebarHookTypeItem s7KnqKTk0a1;

	private bool byMnqEw91Kl = true;

	private bool NfEnq4p1RUr = true;

	private double pwinqoDq0L0 = 40.0;

	private double iR4nqk4Hde8 = 650.0;

	private bool TLDnqAbTrxt = true;

	private double xRbnqFfgSxA = 40.0;

	private double P1TnqYa46LS = 500.0;

	private bool XMNnqdmGHHm = true;

	private bool zBinqpQoePW = true;

	private bool J7unqtOrPFL = true;

	private bool tCBnqzDRUyT = true;

	private bool bWhngVTlgXZ = true;

	private double tZgngns0YBY = 0.25;

	private string qCongsIqPWi = "<Toàn bộ>";

	[CompilerGenerated]
	private ObservableCollection<RebarBarTypeItem> it9ngH6TZnn = new ObservableCollection<RebarBarTypeItem>();

	[CompilerGenerated]
	private ObservableCollection<RebarHookTypeItem> OfmngUb4uOq = new ObservableCollection<RebarHookTypeItem>();

	internal static object hMAUfNhpNwyiFvAiL6PN;

	public List<ShearWallStory> Stories
	{
		[CompilerGenerated]
		get
		{
			return T9YnqR7OvMQ;
		}
		[CompilerGenerated]
		set
		{
			T9YnqR7OvMQ = value;
		}
	}

	public string HostMark
	{
		[CompilerGenerated]
		get
		{
			return m1snqJrQ4qd;
		}
		[CompilerGenerated]
		set
		{
			m1snqJrQ4qd = value;
		}
	}

	public double Cover
	{
		get
		{
			return bTtnqDj7pSN;
		}
		set
		{
			bTtnqDj7pSN = value;
			OnPropertyChanged("Cover");
		}
	}

	public ObservableCollection<WallMainRebarConfig> MainRebarList
	{
		[CompilerGenerated]
		get
		{
			return HQanqbKFGVl;
		}
		[CompilerGenerated]
		set
		{
			HQanqbKFGVl = value;
		}
	}

	public ObservableCollection<WallStirrupConfig> StirrupList
	{
		[CompilerGenerated]
		get
		{
			return wY6nqvFvslp;
		}
		[CompilerGenerated]
		set
		{
			wY6nqvFvslp = value;
		}
	}

	public double LapLengthMultiplier
	{
		get
		{
			return qEhnqB0LHQl;
		}
		set
		{
			qEhnqB0LHQl = value;
			OnPropertyChanged("LapLengthMultiplier");
		}
	}

	public double StirrupOffset
	{
		get
		{
			return kKtnqGDf0hO;
		}
		set
		{
			kKtnqGDf0hO = value;
			OnPropertyChanged("StirrupOffset");
		}
	}

	public double SlabDepth
	{
		get
		{
			return CKNnqhpw9cg;
		}
		set
		{
			CKNnqhpw9cg = value;
			OnPropertyChanged("SlabDepth");
		}
	}

	public double BottomTieOffset
	{
		get
		{
			return xfunqwdXSvZ;
		}
		set
		{
			xfunqwdXSvZ = value;
			OnPropertyChanged("BottomTieOffset");
		}
	}

	public int ConnVertCountX
	{
		get
		{
			return o0ynqQ0I12F;
		}
		set
		{
			o0ynqQ0I12F = value;
			OnPropertyChanged("ConnVertCountX");
		}
	}

	public int ConnVertCountY
	{
		get
		{
			return FiWnq6E1KOx;
		}
		set
		{
			FiWnq6E1KOx = value;
			OnPropertyChanged("ConnVertCountY");
		}
	}

	public double HookLength
	{
		get
		{
			return dUqnqrD0BZf;
		}
		set
		{
			dUqnqrD0BZf = value;
			OnPropertyChanged("HookLength");
		}
	}

	public double FoundationHookLength
	{
		get
		{
			return smfnqX9ciDa;
		}
		set
		{
			smfnqX9ciDa = value;
			OnPropertyChanged("FoundationHookLength");
		}
	}

	public double FoundationDowelLength
	{
		get
		{
			return k9Rnq0Ad1Dc;
		}
		set
		{
			k9Rnq0Ad1Dc = value;
			OnPropertyChanged("FoundationDowelLength");
		}
	}

	public bool SeparateFoundationDowel
	{
		get
		{
			return fFsnq2YsBfm;
		}
		set
		{
			fFsnq2YsBfm = value;
			OnPropertyChanged("SeparateFoundationDowel");
		}
	}

	public double WaitLength
	{
		get
		{
			return OyVnqfipO2v;
		}
		set
		{
			OyVnqfipO2v = value;
			OnPropertyChanged("WaitLength");
		}
	}

	public double BoundaryOffsetFromIntersection
	{
		get
		{
			return xZRnqIbJAND;
		}
		set
		{
			xZRnqIbJAND = value;
			OnPropertyChanged("BoundaryOffsetFromIntersection");
		}
	}

	public double WebOffsetFromIntersection
	{
		get
		{
			return eSOnqynYJH4;
		}
		set
		{
			eSOnqynYJH4 = value;
			OnPropertyChanged("WebOffsetFromIntersection");
		}
	}

	public double WebOffsetFromBoundary
	{
		get
		{
			return PWxnqS7BDSj;
		}
		set
		{
			PWxnqS7BDSj = value;
			OnPropertyChanged("WebOffsetFromBoundary");
		}
	}

	public string SelectedLevelParameter
	{
		get
		{
			return sxCnqWMQJ8C;
		}
		set
		{
			sxCnqWMQJ8C = value;
			OnPropertyChanged("SelectedLevelParameter");
		}
	}

	public string SelectedQuantityParameter
	{
		get
		{
			return jYQnq81t380;
		}
		set
		{
			jYQnq81t380 = value;
			OnPropertyChanged("SelectedQuantityParameter");
		}
	}

	public RebarHookTypeItem BdTieHook
	{
		get
		{
			return M3Tnq5H6379;
		}
		set
		{
			M3Tnq5H6379 = value;
			OnPropertyChanged("BdTieHook");
		}
	}

	public RebarHookTypeItem WebHorizHook
	{
		get
		{
			return a1DnquuQ11J;
		}
		set
		{
			a1DnquuQ11J = value;
			OnPropertyChanged("WebHorizHook");
		}
	}

	public RebarBarTypeItem WebCrossTieBar
	{
		get
		{
			return BnInq1HMFs8;
		}
		set
		{
			BnInq1HMFs8 = value;
			OnPropertyChanged("WebCrossTieBar");
		}
	}

	public double WebCrossTieSpacing
	{
		get
		{
			return Jopnq7HJ4yH;
		}
		set
		{
			Jopnq7HJ4yH = value;
			OnPropertyChanged("WebCrossTieSpacing");
		}
	}

	public CouplingBeamDiagonalType CouplingBeamType
	{
		get
		{
			return P0EnqOASkUs;
		}
		set
		{
			P0EnqOASkUs = value;
			OnPropertyChanged("CouplingBeamType");
		}
	}

	public RebarBarTypeItem DiagonalMainBar
	{
		get
		{
			return whjnqqH4fSB;
		}
		set
		{
			whjnqqH4fSB = value;
			OnPropertyChanged("DiagonalMainBar");
		}
	}

	public RebarBarTypeItem DiagonalTieBar
	{
		get
		{
			return VgCnqgM9p09;
		}
		set
		{
			VgCnqgM9p09 = value;
			OnPropertyChanged("DiagonalTieBar");
		}
	}

	public double DiagonalTieSpacing
	{
		get
		{
			return Rctnqawxcqf;
		}
		set
		{
			Rctnqawxcqf = value;
			OnPropertyChanged("DiagonalTieSpacing");
		}
	}

	public RebarHookTypeItem DiagonalTieHook
	{
		get
		{
			return s7KnqKTk0a1;
		}
		set
		{
			s7KnqKTk0a1 = value;
			OnPropertyChanged("DiagonalTieHook");
		}
	}

	public bool HasBottomCornerRebar
	{
		get
		{
			return byMnqEw91Kl;
		}
		set
		{
			byMnqEw91Kl = value;
			OnPropertyChanged("HasBottomCornerRebar");
		}
	}

	public bool IsDiagonalAnchorRatioMode
	{
		get
		{
			return NfEnq4p1RUr;
		}
		set
		{
			NfEnq4p1RUr = value;
			OnPropertyChanged("IsDiagonalAnchorRatioMode");
			OnPropertyChanged("IsDiagonalAnchorFixedMode");
		}
	}

	public bool IsDiagonalAnchorFixedMode
	{
		get
		{
			return !NfEnq4p1RUr;
		}
		set
		{
			NfEnq4p1RUr = !value;
			OnPropertyChanged("IsDiagonalAnchorRatioMode");
			OnPropertyChanged("IsDiagonalAnchorFixedMode");
		}
	}

	public double DiagonalAnchorRatio
	{
		get
		{
			return pwinqoDq0L0;
		}
		set
		{
			pwinqoDq0L0 = value;
			OnPropertyChanged("DiagonalAnchorRatio");
		}
	}

	public double DiagonalAnchorFixed
	{
		get
		{
			return iR4nqk4Hde8;
		}
		set
		{
			iR4nqk4Hde8 = value;
			OnPropertyChanged("DiagonalAnchorFixed");
		}
	}

	public bool IsHorizAnchorRatioMode
	{
		get
		{
			return TLDnqAbTrxt;
		}
		set
		{
			TLDnqAbTrxt = value;
			OnPropertyChanged("IsHorizAnchorRatioMode");
			OnPropertyChanged("IsHorizAnchorFixedMode");
		}
	}

	public bool IsHorizAnchorFixedMode
	{
		get
		{
			return !TLDnqAbTrxt;
		}
		set
		{
			TLDnqAbTrxt = !value;
			OnPropertyChanged("IsHorizAnchorRatioMode");
			OnPropertyChanged("IsHorizAnchorFixedMode");
		}
	}

	public double HorizAnchorRatio
	{
		get
		{
			return xRbnqFfgSxA;
		}
		set
		{
			xRbnqFfgSxA = value;
			OnPropertyChanged("HorizAnchorRatio");
		}
	}

	public double HorizAnchorFixed
	{
		get
		{
			return P1TnqYa46LS;
		}
		set
		{
			P1TnqYa46LS = value;
			OnPropertyChanged("HorizAnchorFixed");
		}
	}

	public bool ShowConcrete3D
	{
		get
		{
			return XMNnqdmGHHm;
		}
		set
		{
			XMNnqdmGHHm = value;
			OnPropertyChanged("ShowConcrete3D");
		}
	}

	public bool ShowWireframe3D
	{
		get
		{
			return zBinqpQoePW;
		}
		set
		{
			zBinqpQoePW = value;
			OnPropertyChanged("ShowWireframe3D");
		}
	}

	public bool ShowVerticalRebar3D
	{
		get
		{
			return J7unqtOrPFL;
		}
		set
		{
			J7unqtOrPFL = value;
			OnPropertyChanged("ShowVerticalRebar3D");
		}
	}

	public bool ShowHorizontalRebar3D
	{
		get
		{
			return tCBnqzDRUyT;
		}
		set
		{
			tCBnqzDRUyT = value;
			OnPropertyChanged("ShowHorizontalRebar3D");
		}
	}

	public bool ShowCLinks3D
	{
		get
		{
			return bWhngVTlgXZ;
		}
		set
		{
			bWhngVTlgXZ = value;
			OnPropertyChanged("ShowCLinks3D");
		}
	}

	public double ConcreteOpacity
	{
		get
		{
			return tZgngns0YBY;
		}
		set
		{
			tZgngns0YBY = value;
			OnPropertyChanged("ConcreteOpacity");
		}
	}

	public string SelectedElevationSegmentName
	{
		get
		{
			return qCongsIqPWi;
		}
		set
		{
			qCongsIqPWi = value;
			OnPropertyChanged("SelectedElevationSegmentName");
		}
	}

	public ObservableCollection<RebarBarTypeItem> AvailableBarTypes
	{
		[CompilerGenerated]
		get
		{
			return it9ngH6TZnn;
		}
		[CompilerGenerated]
		set
		{
			it9ngH6TZnn = value;
		}
	}

	public ObservableCollection<RebarHookTypeItem> AvailableHookTypes
	{
		[CompilerGenerated]
		get
		{
			return OfmngUb4uOq;
		}
		[CompilerGenerated]
		set
		{
			OfmngUb4uOq = value;
		}
	}

	public double UMjnqZ0IHv3(double double_18)
	{
		double num = ((double_18 <= 0.0) ? 20.0 : double_18);
		if (!IsDiagonalAnchorRatioMode)
		{
			if (!(DiagonalAnchorFixed <= 0.0))
			{
				return DiagonalAnchorFixed;
			}
			return 650.0;
		}
		return ((!(DiagonalAnchorRatio <= 0.0)) ? DiagonalAnchorRatio : 40.0) * num;
	}

	public double Pp7nqP4rWE9(double double_18)
	{
		double num = ((double_18 <= 0.0) ? 16.0 : double_18);
		if (!IsHorizAnchorRatioMode)
		{
			if (!(HorizAnchorFixed <= 0.0))
			{
				return HorizAnchorFixed;
			}
			return 500.0;
		}
		return ((!(HorizAnchorRatio <= 0.0)) ? HorizAnchorRatio : 40.0) * num;
	}

	internal static bool Ad1xOFhpcLMsn1ch5Y2X()
	{
		return hMAUfNhpNwyiFvAiL6PN == null;
	}
}
