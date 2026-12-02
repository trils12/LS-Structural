using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using System.Xml.Serialization;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotRobotTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class TinhCotRobotTCVNViewModel : INotifyPropertyChanged
{
	private RobotTableView sybmhqMLemh;

	private string TR9mhg27ujJ = "Chua ket noi";

	private RobotColumnConnector uMtmhakrTEM;

	private bool Mf2mhKyDrCu;

	private List<RobotColumnForce> TsdmhELgwPO = new List<RobotColumnForce>();

	private double Ksamh4EUPsl = 300.0;

	private double YDKmhoWyvpi = 600.0;

	private double Tq2mhk06VAt = 30.0;

	private double bnBmhAjChXT = 20.0;

	private int KAqmhFkSXeZ = 3;

	private int XaQmhYP2mYN = 4;

	private ConcreteGrade L0Wmhd2cAtn = ConcreteGrade.B25;

	private RebarGrade tsamhpL6vpY = RebarGrade.CB400V;

	private double dOQmht2nMdW = 0.85;

	private bool e12mhzsZ5Ad;

	private double b3ImwVYVb5K = 2.0;

	private double PsKmwnr3lDc = 1.1;

	private double NDgmwsrWqCC = 7800.0;

	private double QmZmwHnma7f = 0.7;

	private double UlBmwU0JPst = 0.7;

	private bool kpymwLIFv7p = true;

	private bool Lc1mwCBog3y;

	private string VMtmwiP7rXg = "San sang";

	private int Y1nmwedKbIn;

	private int Cy0mwlaxgaA;

	private double V0ZmwMueVvf;

	private string COamw90sTNH = "";

	private readonly Document CAKmwxOanLp;

	private readonly RobotColumnApplyHandler YtCmwmC0uJ4;

	private readonly ExternalEvent fWXmwj3fUxY;

	[CompilerGenerated]
	private Action qCbmwNgGDnW;

	[CompilerGenerated]
	private Action U1GmwcfDPDP;

	[CompilerGenerated]
	private readonly ObservableCollection<string> QOemwTeu8yN = new ObservableCollection<string> { "Đen (Black)", "Đỏ (Red)", "Xanh lam (Blue)", "Tím (Magenta)" };

	private string H4Tmw3qBEx2 = "Xanh lam (Blue)";

	private double NlNmwZP4b68 = 1.6;

	private double LZImwPCN9Af = 300.0;

	private bool VitmwRx8Y2D;

	private bool AS8mwJtedtv = true;

	private bool xrvmwDYufqm = true;

	private bool tuAmwb4YdbT = true;

	private bool L3smwvquXql;

	private string LeamwB5guCh;

	private bool E7PmwGkMrPl;

	private List<ColumnCheckResult> FFXmwhF3KPF = new List<ColumnCheckResult>();

	private Dictionary<string, (int, int, double)> fsLmwwknCv3 = new Dictionary<string, (int, int, double)>();

	private string iAcmwQ83Wl3;

	private bool KjSmw6nE6tN = true;

	private bool D1Lmwr4QEF9 = true;

	private bool PR6mwXL9nRO = true;

	private bool qACmw0XeDpy = true;

	private bool j5Vmw2xDhlk;

	private bool w12mwfuGjQR = true;

	private bool FtgmwIsiZoN = true;

	private List<ColumnPlanItem> ATJmwy9C3WS = new List<ColumnPlanItem>();

	private ObservableCollection<string> Bd5mwSl2EDK = new ObservableCollection<string>();

	private List<double> xQdmwWWpxSG = new List<double>();

	private List<double> a2vmw8U7yhJ = new List<double>();

	private List<string> iEtmw531ma3 = new List<string>();

	private List<string> qoKmwu6keiP = new List<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<FrameSectionAssignment> ltMmw1fsid7;

	[CompilerGenerated]
	private readonly ObservableCollection<RectFrameSection> crimw7yj4ne;

	[CompilerGenerated]
	private readonly ObservableCollection<RobotColumnForce> udZmwO95YoR;

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> LhGmwqhcOvi;

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> y8vmwg7MC1c;

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> wpOmwaq3mBh;

	private string UgnmwKsTnxw = "";

	private string fKwmwEyWe6y = "";

	[CompilerGenerated]
	private readonly ObservableCollection<string> FxUmw4U9piV = new ObservableCollection<string>();

	private double TJcmwoQFJ2y = 3.0;

	[CompilerGenerated]
	private readonly ObservableCollection<ColumnCheckResult> Mlbmwk4gp00;

	[CompilerGenerated]
	private List<InteractionCurvePoint> g1AmwAHGLEu;

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> Dj7mwFkGJA5 = new ObservableCollection<FilterOptionItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> xXcmwYkiAgU = new ObservableCollection<FilterOptionItem>();

	private bool zbYmwd2cM45;

	private bool C1UmwpMxc7p;

	private ColumnCheckResult FKxmwtatDFR;

	private bool kjMmwz7dpy2;

	private ColumnCheckResult mUjmQVmJgjr;

	private string wCnmQnNr1aW = "";

	[CompilerGenerated]
	private readonly ICommand J6KmQsFi2v5;

	[CompilerGenerated]
	private readonly ICommand Tg5mQHhrrgE;

	[CompilerGenerated]
	private readonly ICommand oM6mQUsuunX;

	[CompilerGenerated]
	private readonly ICommand LVKmQLtdxNO;

	[CompilerGenerated]
	private readonly ICommand VywmQCTxhYm;

	[CompilerGenerated]
	private readonly ICommand bB2mQijhoj3;

	[CompilerGenerated]
	private readonly ICommand uRKmQear964;

	[CompilerGenerated]
	private readonly ICommand WmrmQlVLuaI;

	[CompilerGenerated]
	private readonly ICommand pWMmQMNg8NH;

	[CompilerGenerated]
	private readonly ICommand kYEmQ9ygtid;

	[CompilerGenerated]
	private readonly ICommand OPnmQxlsFYi;

	[CompilerGenerated]
	private readonly ICommand GyrmQmjDyPX;

	[CompilerGenerated]
	private readonly ICommand uxFmQjT1BcR;

	[CompilerGenerated]
	private readonly ICommand qtKmQNu3k4e;

	[CompilerGenerated]
	private readonly ICommand CqNmQcrG4xt;

	[CompilerGenerated]
	private readonly ICommand yfQmQTF6uZg;

	[CompilerGenerated]
	private readonly ICommand O7RmQ3P5ABS;

	[CompilerGenerated]
	private readonly ICommand lesmQZYjKSU;

	[CompilerGenerated]
	private readonly ICommand JYhmQPvLjCj;

	[CompilerGenerated]
	private readonly ICommand v5ImQRy9FbM;

	[CompilerGenerated]
	private readonly ICommand vrMmQJixTa9;

	[CompilerGenerated]
	private readonly ICommand U5amQDcJd3w;

	[CompilerGenerated]
	private readonly ICommand ajfmQb4NVvu;

	[CompilerGenerated]
	private readonly ICommand HIOmQv682Ng;

	[CompilerGenerated]
	private readonly ICommand Wp4mQBaGQ5J;

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> UmjmQGQrMTl;

	[CompilerGenerated]
	private readonly ObservableCollection<EdgeBarLimit> bwVmQh7a9v6;

	[CompilerGenerated]
	private ObservableCollection<FilterOptionItem> GLpmQwPMVAD = new ObservableCollection<FilterOptionItem>();

	[CompilerGenerated]
	private ObservableCollection<StirrupSpacingOption> pOqmQQwKeq9 = new ObservableCollection<StirrupSpacingOption>();

	[CompilerGenerated]
	private readonly ICommand DfJmQ6qnbd6;

	[CompilerGenerated]
	private readonly ICommand hHsmQrqCIvq;

	[CompilerGenerated]
	private readonly ICommand VJMmQXE3lcj;

	[CompilerGenerated]
	private readonly ICommand dXHmQ0I31Yk;

	[CompilerGenerated]
	private readonly ICommand QgumQ2NgD6T;

	private static readonly int[] isemQfN0MdX;

	internal static object v9n9lW6bdFOc3E1CeGl9;

	public bool EnableCoaxialGrouping
	{
		get
		{
			return kpymwLIFv7p;
		}
		set
		{
			kpymwLIFv7p = value;
			BYGmhru1x4I("EnableCoaxialGrouping");
		}
	}

	public bool ReadOnlySelection
	{
		get
		{
			return Lc1mwCBog3y;
		}
		set
		{
			Lc1mwCBog3y = value;
			BYGmhru1x4I("ReadOnlySelection");
		}
	}

	public Action RequestHideUI
	{
		[CompilerGenerated]
		get
		{
			return qCbmwNgGDnW;
		}
		[CompilerGenerated]
		set
		{
			qCbmwNgGDnW = value;
		}
	}

	public Action RequestShowUI
	{
		[CompilerGenerated]
		get
		{
			return U1GmwcfDPDP;
		}
		[CompilerGenerated]
		set
		{
			U1GmwcfDPDP = value;
		}
	}

	public ObservableCollection<string> TextColors
	{
		[CompilerGenerated]
		get
		{
			return QOemwTeu8yN;
		}
	}

	public string SelectedTextColor
	{
		get
		{
			return H4Tmw3qBEx2;
		}
		set
		{
			H4Tmw3qBEx2 = value;
			BYGmhru1x4I("SelectedTextColor");
		}
	}

	public double TextHeightMm
	{
		get
		{
			return NlNmwZP4b68;
		}
		set
		{
			NlNmwZP4b68 = value;
			BYGmhru1x4I("TextHeightMm");
		}
	}

	public double TextOffsetMm
	{
		get
		{
			return LZImwPCN9Af;
		}
		set
		{
			LZImwPCN9Af = value;
			BYGmhru1x4I("TextOffsetMm");
		}
	}

	public bool UseManualPick
	{
		get
		{
			return VitmwRx8Y2D;
		}
		set
		{
			VitmwRx8Y2D = value;
			BYGmhru1x4I("UseManualPick");
		}
	}

	public bool ShowTotalRebar
	{
		get
		{
			return AS8mwJtedtv;
		}
		set
		{
			AS8mwJtedtv = value;
			BYGmhru1x4I("ShowTotalRebar");
		}
	}

	public bool ShowSteelRatio
	{
		get
		{
			return xrvmwDYufqm;
		}
		set
		{
			xrvmwDYufqm = value;
			BYGmhru1x4I("ShowSteelRatio");
		}
	}

	public bool ShowLabel
	{
		get
		{
			return tuAmwb4YdbT;
		}
		set
		{
			tuAmwb4YdbT = value;
			BYGmhru1x4I("ShowLabel");
		}
	}

	public bool ShowUniqueName
	{
		get
		{
			return L3smwvquXql;
		}
		set
		{
			L3smwvquXql = value;
			BYGmhru1x4I("ShowUniqueName");
		}
	}

	public string SelectedStoryToDraw
	{
		get
		{
			return LeamwB5guCh;
		}
		set
		{
			LeamwB5guCh = value;
			BYGmhru1x4I("SelectedStoryToDraw");
		}
	}

	public ObservableCollection<FrameSectionAssignment> FrameAssignments
	{
		[CompilerGenerated]
		get
		{
			return ltMmw1fsid7;
		}
	}

	public ObservableCollection<RectFrameSection> FrameSections
	{
		[CompilerGenerated]
		get
		{
			return crimw7yj4ne;
		}
	}

	public ObservableCollection<RobotColumnForce> ColumnForces
	{
		[CompilerGenerated]
		get
		{
			return udZmwO95YoR;
		}
	}

	public RobotTableView ActiveTableView
	{
		get
		{
			return sybmhqMLemh;
		}
		set
		{
			sybmhqMLemh = value;
			BYGmhru1x4I("ActiveTableView");
			BYGmhru1x4I("IsColumnForceView");
			BYGmhru1x4I("IsFrameSectionsView");
			BYGmhru1x4I("IsFrameAssignmentView");
		}
	}

	public bool IsColumnForceView => ActiveTableView == RobotTableView.ColumnForce;

	public bool IsFrameSectionsView => ActiveTableView == RobotTableView.FrameSections;

	public bool IsFrameAssignmentView => ActiveTableView == RobotTableView.FrameAssignment;

	public string RobotStatus
	{
		get
		{
			return TR9mhg27ujJ;
		}
		set
		{
			TR9mhg27ujJ = value;
			BYGmhru1x4I("RobotStatus");
		}
	}

	public ObservableCollection<FilterOptionItem> ComboFilters
	{
		[CompilerGenerated]
		get
		{
			return LhGmwqhcOvi;
		}
	}

	public ObservableCollection<FilterOptionItem> StoryFilters
	{
		[CompilerGenerated]
		get
		{
			return y8vmwg7MC1c;
		}
	}

	public ObservableCollection<FilterOptionItem> ColumnFilters
	{
		[CompilerGenerated]
		get
		{
			return wpOmwaq3mBh;
		}
	}

	public bool ShowFilters => Mf2mhKyDrCu;

	public ObservableCollection<string> AvailableCombos
	{
		[CompilerGenerated]
		get
		{
			return FxUmw4U9piV;
		}
	}

	public string LongTermCombo1
	{
		get
		{
			return UgnmwKsTnxw;
		}
		set
		{
			UgnmwKsTnxw = value;
			BYGmhru1x4I("LongTermCombo1");
		}
	}

	public string LongTermCombo2
	{
		get
		{
			return fKwmwEyWe6y;
		}
		set
		{
			fKwmwEyWe6y = value;
			BYGmhru1x4I("LongTermCombo2");
		}
	}

	public double Cx
	{
		get
		{
			return Ksamh4EUPsl;
		}
		set
		{
			Ksamh4EUPsl = value;
			BYGmhru1x4I("Cx");
			BYGmhru1x4I("TotalBars");
			BYGmhru1x4I("TotalSteelArea");
			BYGmhru1x4I("SteelRatio");
			BYGmhru1x4I("SteelRatioWarning");
			BYGmhru1x4I("HasSteelRatioWarning");
		}
	}

	public double Cy
	{
		get
		{
			return YDKmhoWyvpi;
		}
		set
		{
			YDKmhoWyvpi = value;
			BYGmhru1x4I("Cy");
			BYGmhru1x4I("TotalBars");
			BYGmhru1x4I("TotalSteelArea");
			BYGmhru1x4I("SteelRatio");
			BYGmhru1x4I("SteelRatioWarning");
			BYGmhru1x4I("HasSteelRatioWarning");
		}
	}

	public double Cover
	{
		get
		{
			return Tq2mhk06VAt;
		}
		set
		{
			Tq2mhk06VAt = value;
			BYGmhru1x4I("Cover");
		}
	}

	public double BarDiameter
	{
		get
		{
			return bnBmhAjChXT;
		}
		set
		{
			bnBmhAjChXT = value;
			BYGmhru1x4I("BarDiameter");
			BYGmhru1x4I("TotalSteelArea");
			BYGmhru1x4I("SteelRatio");
			BYGmhru1x4I("SteelRatioWarning");
			BYGmhru1x4I("HasSteelRatioWarning");
		}
	}

	public int Nx
	{
		get
		{
			return KAqmhFkSXeZ;
		}
		set
		{
			KAqmhFkSXeZ = value;
			BYGmhru1x4I("Nx");
			BYGmhru1x4I("TotalBars");
			BYGmhru1x4I("TotalSteelArea");
			BYGmhru1x4I("SteelRatio");
			BYGmhru1x4I("SteelRatioWarning");
			BYGmhru1x4I("HasSteelRatioWarning");
		}
	}

	public int Ny
	{
		get
		{
			return XaQmhYP2mYN;
		}
		set
		{
			XaQmhYP2mYN = value;
			BYGmhru1x4I("Ny");
			BYGmhru1x4I("TotalBars");
			BYGmhru1x4I("TotalSteelArea");
			BYGmhru1x4I("SteelRatio");
			BYGmhru1x4I("SteelRatioWarning");
			BYGmhru1x4I("HasSteelRatioWarning");
		}
	}

	public int TotalBars => 2 * (Nx + Ny) - 4;

	public double SingleBarArea => Math.PI * BarDiameter * BarDiameter / 4.0;

	public double TotalSteelArea => Math.Round((double)TotalBars * SingleBarArea, 0);

	public double SteelRatio => Math.Round((double)TotalBars * SingleBarArea / (Cx * Cy) * 100.0, 2);

	public ConcreteGrade ConcreteGrade
	{
		get
		{
			return L0Wmhd2cAtn;
		}
		set
		{
			L0Wmhd2cAtn = value;
			BYGmhru1x4I("ConcreteGrade");
			BYGmhru1x4I("RbDisplay");
			BYGmhru1x4I("RsDisplay");
		}
	}

	public RebarGrade RebarGrade
	{
		get
		{
			return tsamhpL6vpY;
		}
		set
		{
			tsamhpL6vpY = value;
			BYGmhru1x4I("RebarGrade");
			BYGmhru1x4I("RsDisplay");
		}
	}

	public double GammaB
	{
		get
		{
			return dOQmht2nMdW;
		}
		set
		{
			dOQmht2nMdW = value;
			BYGmhru1x4I("GammaB");
			BYGmhru1x4I("RbDisplay");
		}
	}

	public bool UseCustomPhiL
	{
		get
		{
			return e12mhzsZ5Ad;
		}
		set
		{
			e12mhzsZ5Ad = value;
			BYGmhru1x4I("UseCustomPhiL");
		}
	}

	public double CustomPhiLValue
	{
		get
		{
			return b3ImwVYVb5K;
		}
		set
		{
			b3ImwVYVb5K = value;
			BYGmhru1x4I("CustomPhiLValue");
		}
	}

	public double FsThreshold
	{
		get
		{
			return PsKmwnr3lDc;
		}
		set
		{
			PsKmwnr3lDc = value;
			BYGmhru1x4I("FsThreshold");
		}
	}

	public string RbDisplay
	{
		get
		{
			ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(ConcreteGrade);
			double value = concrete.Rb * GammaB;
			if (GammaB == 1.0)
			{
				return $"Rb={value:F2}";
			}
			return $"Rb={concrete.Rb}×{GammaB}={value:F3}";
		}
	}

	public string RsDisplay
	{
		get
		{
			RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(RebarGrade);
			return $"Rs={b05F6bjIu0jYBC0XB7u3.Rs} MPa";
		}
	}

	public double ColumnHeight
	{
		get
		{
			return NDgmwsrWqCC;
		}
		set
		{
			NDgmwsrWqCC = value;
			BYGmhru1x4I("ColumnHeight");
		}
	}

	public double PsiX
	{
		get
		{
			return QmZmwHnma7f;
		}
		set
		{
			QmZmwHnma7f = value;
			BYGmhru1x4I("PsiX");
		}
	}

	public double PsiY
	{
		get
		{
			return UlBmwU0JPst;
		}
		set
		{
			UlBmwU0JPst = value;
			BYGmhru1x4I("PsiY");
		}
	}

	public int ForceLineCount => ColumnForces.Count;

	public int ComboCount => ColumnForces.Select((RobotColumnForce f) => f.Combo).Distinct().Count();

	public double MaxSteelRatioLimit
	{
		get
		{
			return TJcmwoQFJ2y;
		}
		set
		{
			TJcmwoQFJ2y = value;
			BYGmhru1x4I("MaxSteelRatioLimit");
			BYGmhru1x4I("SteelRatioWarning");
			BYGmhru1x4I("HasSteelRatioWarning");
			R07mhi1cfEV();
		}
	}

	public string SteelRatioWarning
	{
		get
		{
			double steelRatio = SteelRatio;
			if (steelRatio >= 0.5)
			{
				if (steelRatio <= MaxSteelRatioLimit)
				{
					return null;
				}
				return $"⚠ μ = {steelRatio:F2}% > {MaxSteelRatioLimit:F1}% (vuot ham luong cho phep)";
			}
			return $"⚠ μ = {steelRatio:F2}% < 0.5% (thieu thep toi thieu)";
		}
	}

	public bool HasSteelRatioWarning => SteelRatioWarning != null;

	public ObservableCollection<ColumnCheckResult> CheckResults
	{
		[CompilerGenerated]
		get
		{
			return Mlbmwk4gp00;
		}
	}

	public List<InteractionCurvePoint> DiagramPoints
	{
		[CompilerGenerated]
		get
		{
			return g1AmwAHGLEu;
		}
		[CompilerGenerated]
		private set
		{
			g1AmwAHGLEu = value;
		}
	}

	public bool ShowWorstOnly
	{
		get
		{
			return E7PmwGkMrPl;
		}
		set
		{
			E7PmwGkMrPl = value;
			BYGmhru1x4I("ShowWorstOnly");
			R07mhi1cfEV();
		}
	}

	public ObservableCollection<FilterOptionItem> ResultStories
	{
		[CompilerGenerated]
		get
		{
			return Dj7mwFkGJA5;
		}
	}

	public ObservableCollection<FilterOptionItem> ResultLabels
	{
		[CompilerGenerated]
		get
		{
			return xXcmwYkiAgU;
		}
	}

	public bool ShowFailedFsOnly
	{
		get
		{
			return zbYmwd2cM45;
		}
		set
		{
			zbYmwd2cM45 = value;
			BYGmhru1x4I("ShowFailedFsOnly");
			R07mhi1cfEV();
		}
	}

	public bool ShowOverSteelRatioOnly
	{
		get
		{
			return C1UmwpMxc7p;
		}
		set
		{
			C1UmwpMxc7p = value;
			BYGmhru1x4I("ShowOverSteelRatioOnly");
			R07mhi1cfEV();
		}
	}

	public string StatusText
	{
		get
		{
			return VMtmwiP7rXg;
		}
		set
		{
			VMtmwiP7rXg = value;
			BYGmhru1x4I("StatusText");
		}
	}

	public int PassCount
	{
		get
		{
			return Y1nmwedKbIn;
		}
		set
		{
			Y1nmwedKbIn = value;
			BYGmhru1x4I("PassCount");
		}
	}

	public int FailCount
	{
		get
		{
			return Cy0mwlaxgaA;
		}
		set
		{
			Cy0mwlaxgaA = value;
			BYGmhru1x4I("FailCount");
		}
	}

	public double FsMin
	{
		get
		{
			return V0ZmwMueVvf;
		}
		set
		{
			V0ZmwMueVvf = value;
			BYGmhru1x4I("FsMin");
		}
	}

	public string FsMinCombo
	{
		get
		{
			return COamw90sTNH;
		}
		set
		{
			COamw90sTNH = value;
			BYGmhru1x4I("FsMinCombo");
		}
	}

	public ColumnCheckResult WorstResult
	{
		get
		{
			return FKxmwtatDFR;
		}
		set
		{
			FKxmwtatDFR = value;
			BYGmhru1x4I("WorstResult");
		}
	}

	public bool HasDetailedResult
	{
		get
		{
			return kjMmwz7dpy2;
		}
		set
		{
			kjMmwz7dpy2 = value;
			BYGmhru1x4I("HasDetailedResult");
		}
	}

	public ColumnCheckResult SelectedCheckResult
	{
		get
		{
			return mUjmQVmJgjr;
		}
		set
		{
			mUjmQVmJgjr = value;
			BYGmhru1x4I("SelectedCheckResult");
			if (value != null)
			{
				Nr8mhZbpewF(value);
			}
		}
	}

	public string CurrentGroupInfo
	{
		get
		{
			return wCnmQnNr1aW;
		}
		set
		{
			wCnmQnNr1aW = value;
			BYGmhru1x4I("CurrentGroupInfo");
		}
	}

	public ObservableCollection<string> PlanStories => Bd5mwSl2EDK;

	public List<ColumnPlanItem> PlanColumnItems => ATJmwy9C3WS;

	public List<double> GridXs => xQdmwWWpxSG;

	public List<string> GridXNames => iEtmw531ma3;

	public List<double> GridYs => a2vmw8U7yhJ;

	public List<string> GridYNames => qoKmwu6keiP;

	public string PlanViewStory
	{
		get
		{
			return iAcmwQ83Wl3;
		}
		set
		{
			iAcmwQ83Wl3 = value;
			BYGmhru1x4I("PlanViewStory");
			jKUmGp7ROyr();
		}
	}

	public bool ShowPlanLabel
	{
		get
		{
			return KjSmw6nE6tN;
		}
		set
		{
			KjSmw6nE6tN = value;
			BYGmhru1x4I("ShowPlanLabel");
			BYGmhru1x4I("PlanColumnItems");
		}
	}

	public bool ShowPlanSection
	{
		get
		{
			return D1Lmwr4QEF9;
		}
		set
		{
			D1Lmwr4QEF9 = value;
			BYGmhru1x4I("ShowPlanSection");
			BYGmhru1x4I("PlanColumnItems");
		}
	}

	public bool ShowPlanRebar
	{
		get
		{
			return PR6mwXL9nRO;
		}
		set
		{
			PR6mwXL9nRO = value;
			BYGmhru1x4I("ShowPlanRebar");
			BYGmhru1x4I("PlanColumnItems");
		}
	}

	public bool ShowPlanFS
	{
		get
		{
			return qACmw0XeDpy;
		}
		set
		{
			qACmw0XeDpy = value;
			BYGmhru1x4I("ShowPlanFS");
			BYGmhru1x4I("PlanColumnItems");
		}
	}

	public bool ShowPlanSteelRatio
	{
		get
		{
			return j5Vmw2xDhlk;
		}
		set
		{
			j5Vmw2xDhlk = value;
			BYGmhru1x4I("ShowPlanSteelRatio");
			BYGmhru1x4I("PlanColumnItems");
		}
	}

	public bool ShowPlanGrid
	{
		get
		{
			return w12mwfuGjQR;
		}
		set
		{
			w12mwfuGjQR = value;
			BYGmhru1x4I("ShowPlanGrid");
			BYGmhru1x4I("PlanColumnItems");
		}
	}

	public bool ShowPlanDim
	{
		get
		{
			return FtgmwIsiZoN;
		}
		set
		{
			FtgmwIsiZoN = value;
			BYGmhru1x4I("ShowPlanDim");
			BYGmhru1x4I("PlanColumnItems");
		}
	}

	public ICommand CalculateCommand
	{
		[CompilerGenerated]
		get
		{
			return J6KmQsFi2v5;
		}
	}

	public ICommand SaveSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return Tg5mQHhrrgE;
		}
	}

	public ICommand LoadSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return oM6mQUsuunX;
		}
	}

	public ICommand ImportEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return LVKmQLtdxNO;
		}
	}

	public ICommand ConnectRobotCommand
	{
		[CompilerGenerated]
		get
		{
			return VywmQCTxhYm;
		}
	}

	public ICommand ReadForcesCommand
	{
		[CompilerGenerated]
		get
		{
			return bB2mQijhoj3;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return uRKmQear964;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return WmrmQlVLuaI;
		}
	}

	public ICommand SelectAllStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return pWMmQMNg8NH;
		}
	}

	public ICommand DeselectAllStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return kYEmQ9ygtid;
		}
	}

	public ICommand SelectAllColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return OPnmQxlsFYi;
		}
	}

	public ICommand DeselectAllColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return GyrmQmjDyPX;
		}
	}

	public ICommand SuggestRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return uxFmQjT1BcR;
		}
	}

	public ICommand ApplyFilterCommand
	{
		[CompilerGenerated]
		get
		{
			return qtKmQNu3k4e;
		}
	}

	public ICommand ApplyToRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return CqNmQcrG4xt;
		}
	}

	public ICommand ApplyDesignToRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return yfQmQTF6uZg;
		}
	}

	public ICommand UpdateSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return O7RmQ3P5ABS;
		}
	}

	public ICommand DrawSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return lesmQZYjKSU;
		}
	}

	public ICommand DrawAllCommand
	{
		[CompilerGenerated]
		get
		{
			return JYhmQPvLjCj;
		}
	}

	public ICommand ClearLocksCommand
	{
		[CompilerGenerated]
		get
		{
			return v5ImQRy9FbM;
		}
	}

	public ICommand UpdateRebarFromGridCommand
	{
		[CompilerGenerated]
		get
		{
			return vrMmQJixTa9;
		}
	}

	public ICommand WriteUniqueNameCommand
	{
		[CompilerGenerated]
		get
		{
			return U5amQDcJd3w;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return ajfmQb4NVvu;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return HIOmQv682Ng;
		}
	}

	public ICommand ApplyRebarToAllStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return Wp4mQBaGQ5J;
		}
	}

	public bool HasManualOverrides => fsLmwwknCv3.Count > 0;

	public List<ColumnCheckResult> AllCheckResults => FFXmwhF3KPF;

	public ObservableCollection<FilterOptionItem> DiameterFilters
	{
		[CompilerGenerated]
		get
		{
			return UmjmQGQrMTl;
		}
	}

	public ObservableCollection<EdgeBarLimit> EdgeBarLimits
	{
		[CompilerGenerated]
		get
		{
			return bwVmQh7a9v6;
		}
	}

	public ObservableCollection<FilterOptionItem> StirrupDiameterFilters
	{
		[CompilerGenerated]
		get
		{
			return GLpmQwPMVAD;
		}
		[CompilerGenerated]
		set
		{
			GLpmQwPMVAD = value;
		}
	}

	public ObservableCollection<StirrupSpacingOption> StirrupSpacingConfigs
	{
		[CompilerGenerated]
		get
		{
			return pOqmQQwKeq9;
		}
		[CompilerGenerated]
		set
		{
			pOqmQQwKeq9 = value;
		}
	}

	public ICommand AddStirrupSpacingCommand
	{
		[CompilerGenerated]
		get
		{
			return DfJmQ6qnbd6;
		}
	}

	public ICommand DeleteStirrupSpacingCommand
	{
		[CompilerGenerated]
		get
		{
			return hHsmQrqCIvq;
		}
	}

	public ICommand ResetStirrupConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return VJMmQXE3lcj;
		}
	}

	public ICommand OpenRebarConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return dXHmQ0I31Yk;
		}
	}

	public ICommand OpenTextAnnotationConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return QgumQ2NgD6T;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public TinhCotRobotTCVNViewModel(Document document_1 = null)
	{
		if (document_1 != null)
		{
			CAKmwxOanLp = document_1;
			YtCmwmC0uJ4 = new RobotColumnApplyHandler(this, CAKmwxOanLp);
			fWXmwj3fUxY = ExternalEvent.Create(YtCmwmC0uJ4);
		}
		ltMmw1fsid7 = new ObservableCollection<FrameSectionAssignment>();
		crimw7yj4ne = new ObservableCollection<RectFrameSection>();
		udZmwO95YoR = new ObservableCollection<RobotColumnForce>();
		Mlbmwk4gp00 = new ObservableCollection<ColumnCheckResult>();
		DiagramPoints = new List<InteractionCurvePoint>();
		LhGmwqhcOvi = new ObservableCollection<FilterOptionItem>();
		y8vmwg7MC1c = new ObservableCollection<FilterOptionItem>();
		wpOmwaq3mBh = new ObservableCollection<FilterOptionItem>();
		J6KmQsFi2v5 = new RobotColumnRelayCommand(GarmhsFD3nk);
		Tg5mQHhrrgE = new RobotColumnRelayCommand(Eb3mhhx7IsS);
		oM6mQUsuunX = new RobotColumnRelayCommand(Eywmhw2CARP);
		LVKmQLtdxNO = new RobotColumnRelayCommand(RW7mhHLJAjc);
		VywmQCTxhYm = new RobotColumnRelayCommand(TmEmhUBDvIl);
		bB2mQijhoj3 = new RobotColumnRelayCommand(vIMmhLQg2OL, (object object_1) => Mf2mhKyDrCu);
		uxFmQjT1BcR = new RobotColumnRelayCommand(ATCmhbWXGZV);
		qtKmQNu3k4e = new RobotColumnRelayCommand(HOymhD3sMNE);
		O7RmQ3P5ABS = new RobotColumnRelayCommand(C5kmhPFrGbs);
		vrMmQJixTa9 = new RobotColumnRelayCommand(ScqmhR8FjEf);
		lesmQZYjKSU = new RobotColumnRelayCommand(eKYmhTpV9Hn);
		JYhmQPvLjCj = new RobotColumnRelayCommand(sIOmh3BQqU0);
		uRKmQear964 = new RobotColumnRelayCommand((object object_1) =>
		{
			qYemhCHRfZQ(ComboFilters, bool_19: true);
		});
		WmrmQlVLuaI = new RobotColumnRelayCommand((object object_1) =>
		{
			qYemhCHRfZQ(ComboFilters, bool_19: false);
		});
		pWMmQMNg8NH = new RobotColumnRelayCommand((object object_1) =>
		{
			qYemhCHRfZQ(StoryFilters, bool_19: true);
		});
		kYEmQ9ygtid = new RobotColumnRelayCommand((object object_1) =>
		{
			qYemhCHRfZQ(StoryFilters, bool_19: false);
		});
		OPnmQxlsFYi = new RobotColumnRelayCommand((object object_1) =>
		{
			qYemhCHRfZQ(ColumnFilters, bool_19: true);
		});
		GyrmQmjDyPX = new RobotColumnRelayCommand((object object_1) =>
		{
			qYemhCHRfZQ(ColumnFilters, bool_19: false);
		});
		v5ImQRy9FbM = new RobotColumnRelayCommand((object object_1) =>
		{
			fsLmwwknCv3.Clear();
			BYGmhru1x4I("HasManualOverrides");
			StatusText = "Đã xóa toàn bộ khóa thép chỉnh tay. Hãy bấm F5 để tự động đề xuất lại.";
		});
		U5amQDcJd3w = new RobotColumnRelayCommand(Qi8mhvBwQGU, (object object_1) => Mf2mhKyDrCu && CheckResults.Count > 0);
		ajfmQb4NVvu = new RobotColumnRelayCommand(Y2kmhGBR4Qi);
		HIOmQv682Ng = new RobotColumnRelayCommand(HDZmhBcFWXs);
		CqNmQcrG4xt = new RobotColumnRelayCommand(DSvmhQ6fQqF);
		yfQmQTF6uZg = new RobotColumnRelayCommand(H7Pmh6iKxsX);
		Wp4mQBaGQ5J = new RobotColumnRelayCommand(sosmhJhD1T8);
		UmjmQGQrMTl = new ObservableCollection<FilterOptionItem>();
		int[] array = isemQfN0MdX;
		foreach (int num2 in array)
		{
			DiameterFilters.Add(new FilterOptionItem
			{
				Name = $"d{num2}",
				IsSelected = (num2 <= 25)
			});
		}
		bwVmQh7a9v6 = new ObservableCollection<EdgeBarLimit>
		{
			new EdgeBarLimit
			{
				EdgeLimit = 150.0,
				MaxBars = 2
			},
			new EdgeBarLimit
			{
				EdgeLimit = 240.0,
				MaxBars = 2
			},
			new EdgeBarLimit
			{
				EdgeLimit = 290.0,
				MaxBars = 3
			},
			new EdgeBarLimit
			{
				EdgeLimit = 340.0,
				MaxBars = 3
			},
			new EdgeBarLimit
			{
				EdgeLimit = 390.0,
				MaxBars = 4
			},
			new EdgeBarLimit
			{
				EdgeLimit = 440.0,
				MaxBars = 4
			},
			new EdgeBarLimit
			{
				EdgeLimit = 490.0,
				MaxBars = 5
			},
			new EdgeBarLimit
			{
				EdgeLimit = 540.0,
				MaxBars = 5
			},
			new EdgeBarLimit
			{
				EdgeLimit = 590.0,
				MaxBars = 5
			},
			new EdgeBarLimit
			{
				EdgeLimit = 640.0,
				MaxBars = 5
			},
			new EdgeBarLimit
			{
				EdgeLimit = 690.0,
				MaxBars = 7
			},
			new EdgeBarLimit
			{
				EdgeLimit = 740.0,
				MaxBars = 7
			},
			new EdgeBarLimit
			{
				EdgeLimit = 790.0,
				MaxBars = 7
			},
			new EdgeBarLimit
			{
				EdgeLimit = 840.0,
				MaxBars = 7
			},
			new EdgeBarLimit
			{
				EdgeLimit = 890.0,
				MaxBars = 9
			},
			new EdgeBarLimit
			{
				EdgeLimit = 940.0,
				MaxBars = 9
			},
			new EdgeBarLimit
			{
				EdgeLimit = 990.0,
				MaxBars = 9
			},
			new EdgeBarLimit
			{
				EdgeLimit = 1040.0,
				MaxBars = 9
			}
		};
		dXHmQ0I31Yk = new RobotColumnRelayCommand(I5pmGzXmPnU);
		StirrupDiameterFilters = new ObservableCollection<FilterOptionItem>();
		StirrupSpacingConfigs = new ObservableCollection<StirrupSpacingOption>();
		Lclmh99XO2Q();
		DfJmQ6qnbd6 = new RobotColumnRelayCommand((object object_1) =>
		{
			StirrupSpacingConfigs.Add(new StirrupSpacingOption
			{
				IsSelected = true,
				StepSupport = 100,
				StepSpan = 200
			});
		});
		hHsmQrqCIvq = new RobotColumnRelayCommand((object object_1) =>
		{
			if (!(object_1 is StirrupSpacingOption item) || !StirrupSpacingConfigs.Contains(item))
			{
				if (StirrupSpacingConfigs.Count > 0)
				{
					StirrupSpacingConfigs.RemoveAt(StirrupSpacingConfigs.Count - 1);
				}
			}
			else
			{
				StirrupSpacingConfigs.Remove(item);
			}
		});
		VJMmQXE3lcj = new RobotColumnRelayCommand((object object_1) =>
		{
			Lclmh99XO2Q();
		});
	}

	private void jKUmGp7ROyr()
	{
		ATJmwy9C3WS.Clear();
		if (FFXmwhF3KPF.Count == 0)
		{
			return;
		}
		IEnumerable<ColumnCheckResult> source = FFXmwhF3KPF.AsEnumerable();
		if (!string.IsNullOrEmpty(iAcmwQ83Wl3))
		{
			source = source.Where((ColumnCheckResult columnCheckResult_2) => columnCheckResult_2.Story == iAcmwQ83Wl3);
		}
		List<ColumnPlanItem> aTJmwy9C3WS = (from r in source
			group r by r.Label).Select((IGrouping<string, ColumnCheckResult> g) =>
		{
			ColumnCheckResult columnCheckResult = g.OrderBy((ColumnCheckResult r) => r.FS).First();
			double result = 300.0;
			double result2 = 300.0;
			string[] array = columnCheckResult.SectionDisplay.Split('x');
			if (array.Length == 2)
			{
				double.TryParse(array[0], out result);
				double.TryParse(array[1], out result2);
			}
			return new ColumnPlanItem
			{
				Label = columnCheckResult.Label,
				OriginalName = columnCheckResult.OriginalName,
				UniqueName = columnCheckResult.UniqueName,
				X = columnCheckResult.X,
				Y = columnCheckResult.Y,
				Cx = result,
				Cy = result2,
				SectionDisplay = columnCheckResult.SectionDisplay,
				RebarDisplay = columnCheckResult.RebarDisplay,
				SteelRatio = columnCheckResult.SteelRatio,
				FS = columnCheckResult.FS,
				IsPass = columnCheckResult.IsPass,
				IsOverSteelRatio = columnCheckResult.IsOverSteelRatio
			};
		}).ToList();
		ATJmwy9C3WS = aTJmwy9C3WS;
		BYGmhru1x4I("PlanColumnItems");
	}

	private void BPcmGtnpMOv()
	{
		Bd5mwSl2EDK.Clear();
		foreach (string item in (from s in FFXmwhF3KPF.Select((ColumnCheckResult r) => r.Story).Distinct()
			orderby s
			select s).ToList())
		{
			Bd5mwSl2EDK.Add(item);
		}
		if (Bd5mwSl2EDK.Count > 0 && string.IsNullOrEmpty(iAcmwQ83Wl3))
		{
			PlanViewStory = Bd5mwSl2EDK.First();
		}
	}

	private void I5pmGzXmPnU(object object_1)
	{
		if (StirrupDiameterFilters == null || StirrupDiameterFilters.Count == 0 || StirrupSpacingConfigs == null || StirrupSpacingConfigs.Count == 0)
		{
			Lclmh99XO2Q();
		}
		new RebarConfigWindow(this).ShowDialog();
		if (CheckResults.Count > 0)
		{
			GarmhsFD3nk(null);
		}
	}

	private RectColumnSection uyrmhVMGZcj()
	{
		return new RectColumnSection
		{
			Cx = Cx,
			Cy = Cy,
			Cover = Cover,
			BarDiameter = BarDiameter,
			Nx = Nx,
			Ny = Ny,
			ColumnHeight = ColumnHeight,
			PsiX = PsiX,
			PsiY = PsiY,
			ConcreteGrade = ConcreteGrade,
			RebarGrade = RebarGrade,
			GammaB = GammaB,
			UseCustomPhiL = UseCustomPhiL,
			CustomPhiLValue = CustomPhiLValue
		};
	}

	private void jGsmhnlV7vK(RectColumnSection rectColumnSection_0, string string_8, string string_9, string string_10, List<ColumnComboForce> list_8)
	{
		double num = rectColumnSection_0.Cy / 2.0 - rectColumnSection_0.Cover - rectColumnSection_0.BarDiameter / 2.0;
		double num2 = rectColumnSection_0.Cx / 2.0 - rectColumnSection_0.Cover - rectColumnSection_0.BarDiameter / 2.0;
		foreach (ColumnComboForce u3xvg7An6um in list_8)
		{
			double num3 = 0.0;
			double num4 = 0.0;
			bool flag = false;
			if (!string.IsNullOrEmpty(LongTermCombo1) && LongTermCombo1 != "<Không chọn>")
			{
				RobotColumnForce robotColumnForce = TsdmhELgwPO.FirstOrDefault((RobotColumnForce f) =>
				{
					bool num7;
					if (!string.IsNullOrEmpty(string_8))
					{
						num7 = f.UniqueName == string_8;
					}
					else
					{
						if (!(f.Story == string_9))
						{
							goto IL_004c;
						}
						num7 = f.Label == string_10;
					}
					if (num7 && !(Math.Abs(f.Station - u3xvg7An6um.Station) >= 0.01))
					{
						return f.Combo == LongTermCombo1;
					}
					goto IL_004c;
					IL_004c:
					return false;
				});
				if (robotColumnForce != null)
				{
					num3 += Math.Abs(robotColumnForce.M2) + Math.Max(0.0, robotColumnForce.P) * num / 1000.0;
					num4 += Math.Abs(robotColumnForce.M3) + Math.Max(0.0, robotColumnForce.P) * num2 / 1000.0;
					flag = true;
				}
			}
			if (!string.IsNullOrEmpty(LongTermCombo2) && LongTermCombo2 != "<Không chọn>")
			{
				RobotColumnForce robotColumnForce2 = TsdmhELgwPO.FirstOrDefault((RobotColumnForce f) =>
				{
					bool num7;
					if (!string.IsNullOrEmpty(string_8))
					{
						num7 = f.UniqueName == string_8;
					}
					else
					{
						if (!(f.Story == string_9))
						{
							goto IL_002a;
						}
						num7 = f.Label == string_10;
					}
					if (num7 && Math.Abs(f.Station - u3xvg7An6um.Station) < 0.01)
					{
						return f.Combo == LongTermCombo2;
					}
					goto IL_002a;
					IL_002a:
					return false;
				});
				if (robotColumnForce2 != null)
				{
					num3 += Math.Abs(robotColumnForce2.M2) + Math.Max(0.0, robotColumnForce2.P) * num / 1000.0;
					num4 += Math.Abs(robotColumnForce2.M3) + Math.Max(0.0, robotColumnForce2.P) * num2 / 1000.0;
					flag = true;
				}
			}
			double num5 = Math.Abs(u3xvg7An6um.M22_kNm) + Math.Max(0.0, 0.0 - u3xvg7An6um.P_kN) * num / 1000.0;
			double num6 = Math.Abs(u3xvg7An6um.M33_kNm) + Math.Max(0.0, 0.0 - u3xvg7An6um.P_kN) * num2 / 1000.0;
			u3xvg7An6um.Ratio_ML_X = ((flag && !(num5 <= 1E-06)) ? (num3 / num5) : 1.0);
			u3xvg7An6um.Ratio_ML_Y = ((flag && !(num6 <= 1E-06)) ? (num4 / num6) : 1.0);
			if (!(u3xvg7An6um.Ratio_ML_X <= 1.0))
			{
				u3xvg7An6um.Ratio_ML_X = 1.0;
			}
			if (u3xvg7An6um.Ratio_ML_Y > 1.0)
			{
				u3xvg7An6um.Ratio_ML_Y = 1.0;
			}
		}
	}

	private void GarmhsFD3nk(object object_1)
	{
		try
		{
			CheckResults.Clear();
			if (ColumnForces.Count == 0)
			{
				StatusText = "Chua co noi luc. Nhap tu Robot hoac them thu cong.";
				return;
			}
			Dictionary<string, string> dictionary = FrameAssignments.ToDictionary((FrameSectionAssignment a) => a.UniqueName, (FrameSectionAssignment a) => a.AnalysisSect);
			Dictionary<string, (double, double)> dictionary2 = FrameSections.ToDictionary((RectFrameSection s) => s.Name, (RectFrameSection s) => (Cx: s.Depth_t3, Cy: s.Width_t2));
			List<IGrouping<string, RobotColumnForce>> list = (from f in ColumnForces
				group f by f.UniqueName).ToList();
			bool flag = dictionary.Count > 0 && dictionary2.Count > 0;
			List<double> ienumerable_ = XgEmhxoy80i();
			List<(int, int)> ienumerable_2 = xThmhmdSfNm();
			foreach (IGrouping<string, RobotColumnForce> item in list)
			{
				string key = item.Key;
				RobotColumnForce robotColumnForce = item.First();
				string story = robotColumnForce.Story;
				string label = robotColumnForce.Label;
				double height = robotColumnForce.Height;
				double num = ((robotColumnForce.Cx <= 0.0) ? Cx : robotColumnForce.Cx);
				double num2 = ((robotColumnForce.Cy <= 0.0) ? Cy : robotColumnForce.Cy);
				if (flag && dictionary.TryGetValue(key, out var value) && dictionary2.TryGetValue(value, out var value2))
				{
					(num, num2) = value2;
				}
				double num3 = ((height <= 0.0) ? ColumnHeight : height);
				RectColumnSection rectColumnSection2 = new RectColumnSection
				{
					Cx = num,
					Cy = num2,
					Cover = Cover,
					BarDiameter = BarDiameter,
					Nx = Nx,
					Ny = Ny,
					ColumnHeight = num3,
					PsiX = PsiX,
					PsiY = PsiY,
					ConcreteGrade = ConcreteGrade,
					RebarGrade = RebarGrade,
					GammaB = GammaB,
					UseCustomPhiL = UseCustomPhiL,
					CustomPhiLValue = CustomPhiLValue
				};
				List<ColumnComboForce> list2 = item.Select((RobotColumnForce f) => new ColumnComboForce
				{
					Combo = f.Combo,
					Station = f.Station,
					P_kN = 0.0 - f.P,
					V2_kN = f.V2,
					V3_kN = f.V3,
					M22_kNm = f.M2,
					M33_kNm = f.M3
				}).ToList();
				jGsmhnlV7vK(rectColumnSection2, key, story, label, list2);
				string key2 = story + "|" + label;
				if (fsLmwwknCv3.TryGetValue(key2, out var value3))
				{
					(rectColumnSection2.Nx, rectColumnSection2.Ny, rectColumnSection2.BarDiameter) = value3;
				}
				else
				{
					dlmmhcYZUrJ(rectColumnSection2, list2);
				}
				string rebarDisplay = $"{rectColumnSection2.TotalBars}d{rectColumnSection2.BarDiameter:F0}";
				string sectionDisplay = $"{num:F0}x{num2:F0}";
				List<InteractionCurvePoint> list_ = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: true);
				List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: false);
				foreach (ColumnComboForce item2 in list2)
				{
					ColumnCheckResult columnCheckResult = ColumnCapacityCalculator.d5umj5y594B(rectColumnSection2, item2, list_, list_2, ienumerable_, ienumerable_2);
					columnCheckResult.Story = story;
					columnCheckResult.Group = label;
					columnCheckResult.Label = label;
					columnCheckResult.OriginalName = robotColumnForce.OriginalName;
					columnCheckResult.UniqueName = key;
					columnCheckResult.SectionDisplay = sectionDisplay;
					columnCheckResult.HeightDisplay = num3;
					columnCheckResult.X = robotColumnForce.X;
					columnCheckResult.Y = robotColumnForce.Y;
					columnCheckResult.ZBase = robotColumnForce.ZBase;
					columnCheckResult.RebarDisplay = rebarDisplay;
					columnCheckResult.Nx = rectColumnSection2.Nx;
					columnCheckResult.Ny = rectColumnSection2.Ny;
					columnCheckResult.BarDiameter = rectColumnSection2.BarDiameter;
					columnCheckResult.SteelRatio = rectColumnSection2.SteelRatio;
					columnCheckResult.MaxSteelRatioLimit = MaxSteelRatioLimit;
					CheckResults.Add(columnCheckResult);
				}
			}
			ColumnCheckResult columnCheckResult2 = CheckResults.OrderBy((ColumnCheckResult r) => r.FS).First();
			RectColumnSection lH0bRJmNir0TehZsfJSF_ = new RectColumnSection
			{
				Cx = double.Parse(columnCheckResult2.SectionDisplay.Split('x')[0]),
				Cy = double.Parse(columnCheckResult2.SectionDisplay.Split('x')[1]),
				Cover = Cover,
				BarDiameter = BarDiameter,
				Nx = Nx,
				Ny = Ny,
				ColumnHeight = columnCheckResult2.HeightDisplay,
				PsiX = PsiX,
				PsiY = PsiY,
				ConcreteGrade = ConcreteGrade,
				RebarGrade = RebarGrade,
				GammaB = GammaB
			};
			List<InteractionCurvePoint> list_3 = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: true);
			List<InteractionCurvePoint> list_4 = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: false);
			DiagramPoints = ColumnCapacityCalculator.fwOmjyPP9iy(list_3, list_4, columnCheckResult2.Mx_star, columnCheckResult2.My_star, columnCheckResult2.Mxy_star);
			BYGmhru1x4I("DiagramPoints");
			FFXmwhF3KPF = CheckResults.ToList();
			BPcmGtnpMOv();
			PassCount = Enumerable.Count(CheckResults, (ColumnCheckResult r) => r.IsPass);
			FailCount = Enumerable.Count(CheckResults, (ColumnCheckResult r) => !r.IsPass);
			if (CheckResults.Count > 0)
			{
				ColumnCheckResult columnCheckResult3 = CheckResults.OrderBy((ColumnCheckResult r) => r.FS).First();
				FsMin = columnCheckResult3.FS;
				FsMinCombo = columnCheckResult3.Combo;
				WorstResult = columnCheckResult3;
				HasDetailedResult = true;
			}
			StatusText = $"Da kiem tra {CheckResults.Count} to hop ({list.Count} nhom): {PassCount} dat, {FailCount} khong dat, FS_min = {FsMin:F2} ({FsMinCombo})";
			R07mhi1cfEV();
			if (CheckResults.Count > 0)
			{
				SelectedCheckResult = CheckResults.OrderBy((ColumnCheckResult r) => r.FS).First();
			}
		}
		catch (Exception ex)
		{
			StatusText = "Loi: " + ex.Message;
		}
	}

	private void RW7mhHLJAjc(object object_1)
	{
		TmEmhUBDvIl(object_1);
	}

	private void TmEmhUBDvIl(object object_1)
	{
		try
		{
			RobotStatus = "Dang ket noi...";
			RobotApplicationConnector robotApplicationConnector2 = new RobotApplicationConnector();
			if (!robotApplicationConnector2.Connect())
			{
				RobotStatus = "Không thể kết nối Robot. Hãy chắc chắn phần mềm đang mở.";
				Mf2mhKyDrCu = false;
				BYGmhru1x4I("ShowFilters");
				return;
			}
			uMtmhakrTEM = new RobotColumnConnector(robotApplicationConnector2);
			string text = uMtmhakrTEM.eHPmBu50tRW();
			if (string.IsNullOrWhiteSpace(text))
			{
				RobotStatus = "LỖI: Bị kẹt bởi tiến trình Robot chạy ngầm (Zombie Process)!";
				Mf2mhKyDrCu = false;
				MessageBox.Show("Robot Structural Analysis trả về một dự án trống rỗng!\n\nĐiều này là do COM bị móc vào một tiến trình 'Robot.exe' đang chạy ngầm trong máy tính (Zombie Process).\n\nCÁCH XỬ LÝ:\n1. Mở Task Manager (Ctrl + Shift + Esc).\n2. Tìm các tiến trình 'Robot Structural Analysis' nào không có giao diện hiển thị, nhấp chuột phải và chọn End Task (Dừng).\n3. Bấm lại nút Kết nối ở đây.", "Bẫy Zombie Process", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			Mf2mhKyDrCu = true;
			string text2 = "[" + text + "]";
			RobotStatus = "Đã kết nối " + text2;
			ComboFilters.Clear();
			AvailableCombos.Clear();
			AvailableCombos.Add("<Không chọn>");
			List<string> list = uMtmhakrTEM.TcEmB1puBjf();
			foreach (string item in list)
			{
				ComboFilters.Add(new FilterOptionItem
				{
					Name = item,
					IsSelected = true
				});
				AvailableCombos.Add(item);
			}
			LongTermCombo1 = "<Không chọn>";
			LongTermCombo2 = "<Không chọn>";
			StoryFilters.Clear();
			List<string> list2 = uMtmhakrTEM.MMNmB7Ipd3v();
			foreach (string item2 in list2)
			{
				StoryFilters.Add(new FilterOptionItem
				{
					Name = item2,
					IsSelected = true
				});
			}
			if (list2.Count > 0)
			{
				SelectedStoryToDraw = list2[0];
			}
			BYGmhru1x4I("ShowFilters");
			RobotStatus = $"Đã kết nối {text2}. {list.Count} tổ hợp, {list2.Count} tầng. Chọn rồi bấm 'Đọc Nội Lực'.";
		}
		catch (Exception ex)
		{
			RobotStatus = "Loi: " + ex.Message;
			Mf2mhKyDrCu = false;
			BYGmhru1x4I("ShowFilters");
		}
	}

	private void vIMmhLQg2OL(object object_1)
	{
		try
		{
			if (uMtmhakrTEM == null || !Mf2mhKyDrCu)
			{
				RobotStatus = "Chua ket noi. Bam 'Ket Noi Robot' truoc.";
				return;
			}
			List<string> list = (from f in ComboFilters
				where f.IsSelected
				select f.Name).ToList();
			if (!string.IsNullOrEmpty(LongTermCombo1) && LongTermCombo1 != "<Không chọn>" && !list.Contains(LongTermCombo1))
			{
				list.Add(LongTermCombo1);
			}
			if (!string.IsNullOrEmpty(LongTermCombo2) && LongTermCombo2 != "<Không chọn>" && !list.Contains(LongTermCombo2))
			{
				list.Add(LongTermCombo2);
			}
			List<string> list2 = (from f in StoryFilters
				where f.IsSelected
				select f.Name).ToList();
			if (list.Count == 0)
			{
				RobotStatus = "Chua chon Combo nao!";
			}
			else if (list2.Count != 0)
			{
				ColumnForces.Clear();
				List<RobotColumnForce> list3 = new List<RobotColumnForce>();
				if (!ReadOnlySelection)
				{
					foreach (string item in list2)
					{
						List<RobotColumnForce> list4 = uMtmhakrTEM.ScdmBOmWwNe(item, list, EnableCoaxialGrouping);
						if (list4 != null && list4.Count > 0)
						{
							list3.AddRange(list4);
						}
					}
				}
				else
				{
					List<RobotColumnForce> list5 = uMtmhakrTEM.ScdmBOmWwNe("Tất cả", list, EnableCoaxialGrouping, bool_1: true);
					if (list5 != null && list5.Count > 0)
					{
						list3.AddRange(list5);
					}
				}
				TsdmhELgwPO = new List<RobotColumnForce>(list3);
				foreach (RobotColumnForce item2 in list3)
				{
					ColumnForces.Add(item2);
				}
				if (list3.Count > 0)
				{
					double num = list3.Max((RobotColumnForce x) => x.Height);
					if (!(num <= 0.0))
					{
						ColumnHeight = num;
					}
					RobotColumnForce robotColumnForce = list3.FirstOrDefault((RobotColumnForce x) => !(x.Cx <= 0.0) && x.Cy > 0.0);
					if (robotColumnForce != null)
					{
						Cx = robotColumnForce.Cx;
						Cy = robotColumnForce.Cy;
					}
				}
				ColumnFilters.Clear();
				List<string> list6 = (from x in list3.Select((RobotColumnForce f) => f.Label).Distinct()
					orderby x
					select x).ToList();
				foreach (string item3 in list6)
				{
					ColumnFilters.Add(new FilterOptionItem
					{
						Name = item3,
						IsSelected = true
					});
				}
				BYGmhru1x4I("ForceLineCount");
				BYGmhru1x4I("ComboCount");
				RobotStatus = $"Da doc {list6.Count} cot, {list3.Count} dong noi luc";
				StatusText = $"Robot: {list3.Count} dong tu {list.Count} combos, {list2.Count} tangs";
				uMtmhakrTEM.RO5mBaB2F1y(out var list_, out var list_2, out var list_3, out var list_4);
				xQdmwWWpxSG = list_;
				iEtmw531ma3 = list_2;
				a2vmw8U7yhJ = list_3;
				qoKmwu6keiP = list_4;
				BYGmhru1x4I("GridXs");
				BYGmhru1x4I("GridYs");
			}
			else
			{
				RobotStatus = "Chua chon Tầng nao!";
			}
		}
		catch (Exception ex)
		{
			RobotStatus = "Loi: " + ex.Message;
		}
	}

	private void qYemhCHRfZQ(ObservableCollection<FilterOptionItem> observableCollection_14, bool bool_19)
	{
		foreach (FilterOptionItem item in observableCollection_14)
		{
			item.IsSelected = bool_19;
		}
	}

	private void R07mhi1cfEV()
	{
		if (FFXmwhF3KPF.Count == 0)
		{
			return;
		}
		List<string> list_ = (from x in FFXmwhF3KPF.Select((ColumnCheckResult x) => x.Story).Distinct()
			orderby x
			select x).ToList();
		rvYmheAwRta(ResultStories, list_);
		List<string> list_2 = (from x in FFXmwhF3KPF.Select((ColumnCheckResult x) => x.Label).Distinct()
			orderby x
			select x).ToList();
		rvYmheAwRta(ResultLabels, list_2);
		CheckResults.Clear();
		IEnumerable<ColumnCheckResult> source = FFXmwhF3KPF.AsEnumerable();
		source = from r in source
			group r by $"{r.Story}|{r.Label}|{r.Combo}" into g
			select g.OrderBy((ColumnCheckResult r) => r.FS).First();
		List<string> I62vgaPuLvj = (from f in ResultStories
			where f.IsSelected
			select f.Name).ToList();
		List<string> RVhvgKIjpSB = (from f in ResultLabels
			where f.IsSelected
			select f.Name).ToList();
		if (I62vgaPuLvj.Count > 0)
		{
			source = source.Where((ColumnCheckResult r) => I62vgaPuLvj.Contains(r.Story));
		}
		if (RVhvgKIjpSB.Count > 0)
		{
			source = source.Where((ColumnCheckResult r) => RVhvgKIjpSB.Contains(r.Label));
		}
		if (E7PmwGkMrPl)
		{
			source = from r in source
				group r by r.Story + "|" + r.Label into g
				select g.OrderBy((ColumnCheckResult r) => r.FS).First();
		}
		if (zbYmwd2cM45)
		{
			source = source.Where((ColumnCheckResult r) => !r.IsPass);
		}
		if (C1UmwpMxc7p)
		{
			source = source.Where((ColumnCheckResult r) => r.IsOverSteelRatio);
		}
		foreach (ColumnCheckResult item in source)
		{
			CheckResults.Add(item);
		}
		string text = "Hien thi ";
		if (!E7PmwGkMrPl && !zbYmwd2cM45 && !C1UmwpMxc7p && I62vgaPuLvj.Count == 0 && RVhvgKIjpSB.Count == 0)
		{
			text += "tat ca";
		}
		text += $" {CheckResults.Count} dong (tu {FFXmwhF3KPF.Count} tong)";
		StatusText = text;
	}

	private void rvYmheAwRta(ObservableCollection<FilterOptionItem> observableCollection_14, List<string> list_8)
	{
		List<FilterOptionItem> source = observableCollection_14.ToList();
		foreach (FilterOptionItem item in source.Where((FilterOptionItem e) => !list_8.Contains(e.Name)).ToList())
		{
			item.PropertyChanged -= GSOmhlTxmZH;
			observableCollection_14.Remove(item);
		}
		foreach (string GTWvgkEFuEo in list_8)
		{
			if (!source.Any((FilterOptionItem e) => e.Name == GTWvgkEFuEo))
			{
				FilterOptionItem filterOptionItem = new FilterOptionItem
				{
					Name = GTWvgkEFuEo,
					IsSelected = false
				};
				filterOptionItem.PropertyChanged += GSOmhlTxmZH;
				observableCollection_14.Add(filterOptionItem);
			}
		}
		List<FilterOptionItem> list = observableCollection_14.OrderBy((FilterOptionItem f) => f.Name).ToList();
		observableCollection_14.Clear();
		foreach (FilterOptionItem item2 in list)
		{
			observableCollection_14.Add(item2);
		}
	}

	private void GSOmhlTxmZH(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			R07mhi1cfEV();
		}
	}

	private int[] KbvmhMXTTK7()
	{
		int[] array = (from f in DiameterFilters
			where f.IsSelected
			select int.Parse(f.Name.Replace("d", "")) into d
			orderby d
			select d).ToArray();
		if (array.Length != 0)
		{
			return array;
		}
		return isemQfN0MdX;
	}

	public void Lclmh99XO2Q()
	{
		StirrupDiameterFilters.Clear();
		StirrupDiameterFilters.Add(new FilterOptionItem
		{
			Name = "d6",
			IsSelected = false
		});
		StirrupDiameterFilters.Add(new FilterOptionItem
		{
			Name = "d8",
			IsSelected = true
		});
		StirrupDiameterFilters.Add(new FilterOptionItem
		{
			Name = "d10",
			IsSelected = true
		});
		StirrupDiameterFilters.Add(new FilterOptionItem
		{
			Name = "d12",
			IsSelected = false
		});
		StirrupSpacingConfigs.Clear();
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 100,
			StepSpan = 200
		});
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 100,
			StepSpan = 150
		});
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 120,
			StepSpan = 200
		});
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 150,
			StepSpan = 200
		});
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 100,
			StepSpan = 100
		});
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 150,
			StepSpan = 150
		});
	}

	public List<double> XgEmhxoy80i()
	{
		List<double> list = (from d in StirrupDiameterFilters.Where((FilterOptionItem f) => f.IsSelected).Select((FilterOptionItem f) =>
			{
				double.TryParse(f.Name.Replace("d", "").Replace("D", ""), out var result);
				return result;
			})
			where d > 0.0
			orderby d
			select d).ToList();
		if (list.Count > 0)
		{
			return list;
		}
		return new List<double> { 8.0, 10.0 };
	}

	public List<(int, int)> xThmhmdSfNm()
	{
		List<(int, int)> list = (from c in StirrupSpacingConfigs
			where c.IsSelected && c.StepSupport > 0 && c.StepSpan > 0
			select (StepSupport: c.StepSupport, StepSpan: c.StepSpan)).ToList();
		if (list.Count > 0)
		{
			return list;
		}
		return new List<(int, int)>
		{
			(100, 200),
			(100, 150),
			(150, 200)
		};
	}

	private int SXTmhjUANPM(double double_14)
	{
		foreach (EdgeBarLimit item in EdgeBarLimits.OrderBy((EdgeBarLimit x) => x.EdgeLimit).ToList())
		{
			if (!(double_14 > item.EdgeLimit))
			{
				return item.MaxBars;
			}
		}
		return 99;
	}

	private bool exAmhNPv3TQ(RectColumnSection rectColumnSection_0, List<ColumnComboForce> list_8, out int int_5, out int int_6, out int int_7, out double double_14, bool bool_19 = false)
	{
		int_5 = 0;
		int_6 = 0;
		int_7 = 0;
		double_14 = 0.0;
		if (list_8.Count != 0)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			double num4 = -1.0;
			double barDiameter = rectColumnSection_0.BarDiameter;
			int nx = rectColumnSection_0.Nx;
			int ny = rectColumnSection_0.Ny;
			double cx = rectColumnSection_0.Cx;
			double cy = rectColumnSection_0.Cy;
			double cover = rectColumnSection_0.Cover;
			int[] array = KbvmhMXTTK7();
			List<double> ienumerable_ = XgEmhxoy80i();
			List<(int, int)> ienumerable_2 = xThmhmdSfNm();
			int[] array2 = array;
			foreach (int num5 in array2)
			{
				int val = SXTmhjUANPM(cx);
				int val2 = SXTmhjUANPM(cy);
				int val3 = Math.Max(2, (int)((cx - 2.0 * cover) / ((double)num5 + 50.0)) + 1);
				int val4 = Math.Max(2, (int)((cy - 2.0 * cover) / ((double)num5 + 50.0)) + 1);
				val3 = Math.Min(val3, val);
				val4 = Math.Min(val4, val2);
				val3 = Math.Min(val3, 10);
				val4 = Math.Min(val4, 10);
				for (int j = 4; j <= val3 + val4; j++)
				{
					List<(int, int)> list = new List<(int, int)>();
					for (int k = 2; k <= Math.Min(j - 2, val3); k++)
					{
						int num6 = j - k;
						if (num6 >= 2 && num6 <= val4)
						{
							list.Add((k, num6));
						}
					}
					double iYyvgFmqJG7 = cx / cy;
					list = list.OrderBy(((int nx, int ny) p) => Math.Abs((double)p.nx / (double)p.ny - iYyvgFmqJG7)).ToList();
					foreach (var item3 in list)
					{
						int item = item3.Item1;
						int item2 = item3.Item2;
						rectColumnSection_0.BarDiameter = num5;
						rectColumnSection_0.Nx = item;
						rectColumnSection_0.Ny = item2;
						double steelRatio = rectColumnSection_0.SteelRatio;
						if ((!bool_19 && steelRatio > MaxSteelRatioLimit) || steelRatio < 0.5)
						{
							continue;
						}
						List<InteractionCurvePoint> list_9 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection_0, bool_0: true);
						List<InteractionCurvePoint> list_10 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection_0, bool_0: false);
						bool flag = true;
						double num7 = double.MaxValue;
						foreach (ColumnComboForce item4 in list_8)
						{
							ColumnCheckResult columnCheckResult = ColumnCapacityCalculator.d5umj5y594B(rectColumnSection_0, item4, list_9, list_10, ienumerable_, ienumerable_2);
							if (!(columnCheckResult.FS >= num7))
							{
								num7 = columnCheckResult.FS;
							}
							if (!columnCheckResult.IsPass || columnCheckResult.FS < FsThreshold)
							{
								flag = false;
							}
						}
						if (!flag)
						{
							if (num7 > num4)
							{
								num4 = num7;
								num = num5;
								num2 = item;
								num3 = item2;
							}
							continue;
						}
						int_5 = num5;
						int_6 = item;
						int_7 = item2;
						double_14 = num7;
						rectColumnSection_0.BarDiameter = barDiameter;
						rectColumnSection_0.Nx = nx;
						rectColumnSection_0.Ny = ny;
						return true;
					}
				}
			}
			if (num4 > 0.0)
			{
				int_5 = num;
				int_6 = num2;
				int_7 = num3;
				double_14 = num4;
			}
			rectColumnSection_0.BarDiameter = barDiameter;
			rectColumnSection_0.Nx = nx;
			rectColumnSection_0.Ny = ny;
			return false;
		}
		return false;
	}

	private void dlmmhcYZUrJ(RectColumnSection rectColumnSection_0, List<ColumnComboForce> list_8)
	{
		if (!exAmhNPv3TQ(rectColumnSection_0, list_8, out var int_, out var int_2, out var int_3, out var double_))
		{
			if (!exAmhNPv3TQ(rectColumnSection_0, list_8, out int_, out int_2, out int_3, out double_, bool_19: true))
			{
				if (int_ > 0 && int_2 > 0 && int_3 > 0)
				{
					rectColumnSection_0.BarDiameter = int_;
					rectColumnSection_0.Nx = int_2;
					rectColumnSection_0.Ny = int_3;
				}
			}
			else
			{
				rectColumnSection_0.BarDiameter = int_;
				rectColumnSection_0.Nx = int_2;
				rectColumnSection_0.Ny = int_3;
			}
		}
		else
		{
			rectColumnSection_0.BarDiameter = int_;
			rectColumnSection_0.Nx = int_2;
			rectColumnSection_0.Ny = int_3;
		}
	}

	private void eKYmhTpV9Hn(object object_1)
	{
		ColumnCheckResult selectedCheckResult = SelectedCheckResult;
		if (selectedCheckResult != null)
		{
			RectColumnSection lH0bRJmNir0TehZsfJSF_ = uyrmhVMGZcj();
			List<InteractionCurvePoint> list_ = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: true);
			List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: false);
			DiagramPoints = ColumnCapacityCalculator.fwOmjyPP9iy(list_, list_2, selectedCheckResult.Mx_star, selectedCheckResult.My_star, selectedCheckResult.Mxy_star);
			BYGmhru1x4I("DiagramPoints");
			CurrentGroupInfo = $"{selectedCheckResult.Label} @ {selectedCheckResult.Story} ({selectedCheckResult.SectionDisplay}, H={selectedCheckResult.HeightDisplay:F0})";
			StatusText = "Bieu do: " + selectedCheckResult.Label + " @ " + selectedCheckResult.Story;
		}
		else
		{
			StatusText = "Hay chon 1 dong ket qua truoc.";
		}
	}

	private void sIOmh3BQqU0(object object_1)
	{
		if (CheckResults.Count != 0)
		{
			ColumnCheckResult columnCheckResult = CheckResults.OrderBy((ColumnCheckResult r) => r.FS).First();
			string[] array = columnCheckResult.SectionDisplay.Split('x');
			double cx = double.Parse(array[0]);
			double cy = double.Parse(array[1]);
			RectColumnSection lH0bRJmNir0TehZsfJSF_ = new RectColumnSection
			{
				Cx = cx,
				Cy = cy,
				Cover = Cover,
				BarDiameter = BarDiameter,
				Nx = Nx,
				Ny = Ny,
				ColumnHeight = columnCheckResult.HeightDisplay,
				PsiX = PsiX,
				PsiY = PsiY,
				ConcreteGrade = ConcreteGrade,
				RebarGrade = RebarGrade,
				GammaB = GammaB,
				UseCustomPhiL = UseCustomPhiL,
				CustomPhiLValue = CustomPhiLValue
			};
			List<InteractionCurvePoint> list_ = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: true);
			List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: false);
			DiagramPoints = ColumnCapacityCalculator.fwOmjyPP9iy(list_, list_2, columnCheckResult.Mx_star, columnCheckResult.My_star, columnCheckResult.Mxy_star);
			BYGmhru1x4I("DiagramPoints");
			CurrentGroupInfo = $"Worst: {columnCheckResult.Label} @ {columnCheckResult.Story} (FS={columnCheckResult.FS:F2})";
			StatusText = $"Bieu do worst case: {columnCheckResult.Label} @ {columnCheckResult.Story}, FS={columnCheckResult.FS:F2}";
		}
		else
		{
			StatusText = "Chua co ket qua. Nhan Tinh Toan truoc.";
		}
	}

	private void Nr8mhZbpewF(ColumnCheckResult columnCheckResult_2)
	{
		if (!string.IsNullOrEmpty(columnCheckResult_2.SectionDisplay))
		{
			string[] array = columnCheckResult_2.SectionDisplay.Split('x');
			if (array.Length == 2)
			{
				if (double.TryParse(array[0], out var result))
				{
					Cx = result;
				}
				if (double.TryParse(array[1], out var result2))
				{
					Cy = result2;
				}
			}
		}
		if (!(columnCheckResult_2.HeightDisplay <= 0.0))
		{
			ColumnHeight = columnCheckResult_2.HeightDisplay;
		}
		if (!(columnCheckResult_2.BarDiameter <= 0.0))
		{
			BarDiameter = columnCheckResult_2.BarDiameter;
		}
		if (columnCheckResult_2.Nx > 0)
		{
			Nx = columnCheckResult_2.Nx;
		}
		if (columnCheckResult_2.Ny > 0)
		{
			Ny = columnCheckResult_2.Ny;
		}
		CurrentGroupInfo = $"{columnCheckResult_2.Label} @ {columnCheckResult_2.Story} ({columnCheckResult_2.SectionDisplay}, H={columnCheckResult_2.HeightDisplay:F0})";
		RectColumnSection lH0bRJmNir0TehZsfJSF_ = uyrmhVMGZcj();
		List<InteractionCurvePoint> list_ = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: true);
		List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: false);
		DiagramPoints = ColumnCapacityCalculator.fwOmjyPP9iy(list_, list_2, columnCheckResult_2.Mx_star, columnCheckResult_2.My_star, columnCheckResult_2.Mxy_star);
		BYGmhru1x4I("DiagramPoints");
		WorstResult = columnCheckResult_2;
		HasDetailedResult = true;
	}

	private void C5kmhPFrGbs(object object_1)
	{
		try
		{
			ColumnCheckResult jwvvgpRd0Jx = SelectedCheckResult;
			if (jwvvgpRd0Jx != null)
			{
				RectColumnSection rectColumnSection2 = uyrmhVMGZcj();
				List<RobotColumnForce> source = ColumnForces.Where((RobotColumnForce f) => f.Story == jwvvgpRd0Jx.Story && f.Label == jwvvgpRd0Jx.Label).ToList();
				List<ColumnComboForce> list = source.Select((RobotColumnForce f) => new ColumnComboForce
				{
					Combo = f.Combo,
					Station = f.Station,
					P_kN = 0.0 - f.P,
					V2_kN = f.V2,
					V3_kN = f.V3,
					M22_kNm = f.M2,
					M33_kNm = f.M3
				}).ToList();
				if (list.Count != 0)
				{
					jGsmhnlV7vK(rectColumnSection2, jwvvgpRd0Jx.UniqueName, jwvvgpRd0Jx.Story, jwvvgpRd0Jx.Label, list);
					List<InteractionCurvePoint> list_ = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: true);
					List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: false);
					DiagramPoints = ColumnCapacityCalculator.fwOmjyPP9iy(list_, list_2, jwvvgpRd0Jx.Mx_star, jwvvgpRd0Jx.My_star, jwvvgpRd0Jx.Mxy_star);
					BYGmhru1x4I("DiagramPoints");
					string rebarDisplay = $"{rectColumnSection2.TotalBars}d{rectColumnSection2.BarDiameter:F0}";
					string text = $"{rectColumnSection2.Cx:F0}x{rectColumnSection2.Cy:F0}";
					fsLmwwknCv3[jwvvgpRd0Jx.Story + "|" + jwvvgpRd0Jx.Label] = (rectColumnSection2.Nx, rectColumnSection2.Ny, rectColumnSection2.BarDiameter);
					BYGmhru1x4I("HasManualOverrides");
					List<double> ienumerable_ = XgEmhxoy80i();
					List<(int, int)> ienumerable_2 = xThmhmdSfNm();
					List<ColumnCheckResult> list2 = FFXmwhF3KPF.Where((ColumnCheckResult r) => r.Story == jwvvgpRd0Jx.Story && r.Label == jwvvgpRd0Jx.Label).ToList();
					foreach (ColumnCheckResult zFpvgzeRA6m in list2)
					{
						ColumnComboForce columnComboForce = list.FirstOrDefault((ColumnComboForce l) => l.Combo == zFpvgzeRA6m.Combo && Math.Abs(l.Station - zFpvgzeRA6m.Station) < 0.01);
						if (columnComboForce != null)
						{
							ColumnCheckResult columnCheckResult = ColumnCapacityCalculator.d5umj5y594B(rectColumnSection2, columnComboForce, list_, list_2, ienumerable_, ienumerable_2);
							zFpvgzeRA6m.Nz = columnCheckResult.Nz;
							zFpvgzeRA6m.Mx_star = columnCheckResult.Mx_star;
							zFpvgzeRA6m.My_star = columnCheckResult.My_star;
							zFpvgzeRA6m.Mxy_star = columnCheckResult.Mxy_star;
							zFpvgzeRA6m.Eta_x = columnCheckResult.Eta_x;
							zFpvgzeRA6m.Eta_y = columnCheckResult.Eta_y;
							zFpvgzeRA6m.Theta = columnCheckResult.Theta;
							zFpvgzeRA6m.FS = columnCheckResult.FS;
							zFpvgzeRA6m.UpdateCalculation(columnCheckResult);
							zFpvgzeRA6m.SectionDisplay = text;
							zFpvgzeRA6m.HeightDisplay = rectColumnSection2.ColumnHeight;
							RobotColumnForce robotColumnForce = source.FirstOrDefault();
							if (robotColumnForce != null)
							{
								zFpvgzeRA6m.X = robotColumnForce.X;
								zFpvgzeRA6m.Y = robotColumnForce.Y;
								zFpvgzeRA6m.ZBase = robotColumnForce.ZBase;
							}
							zFpvgzeRA6m.RebarDisplay = rebarDisplay;
							zFpvgzeRA6m.Nx = rectColumnSection2.Nx;
							zFpvgzeRA6m.Ny = rectColumnSection2.Ny;
							zFpvgzeRA6m.BarDiameter = rectColumnSection2.BarDiameter;
							zFpvgzeRA6m.SteelRatio = rectColumnSection2.SteelRatio;
							zFpvgzeRA6m.MaxSteelRatioLimit = MaxSteelRatioLimit;
						}
					}
					BYGmhru1x4I("CheckResults");
					PassCount = Enumerable.Count(CheckResults, (ColumnCheckResult r) => r.IsPass);
					FailCount = Enumerable.Count(CheckResults, (ColumnCheckResult r) => !r.IsPass);
					if (CheckResults.Count > 0)
					{
						ColumnCheckResult columnCheckResult2 = CheckResults.OrderBy((ColumnCheckResult r) => r.FS).First();
						FsMin = columnCheckResult2.FS;
						FsMinCombo = columnCheckResult2.Combo;
						WorstResult = columnCheckResult2;
					}
					jKUmGp7ROyr();
					CurrentGroupInfo = $"{jwvvgpRd0Jx.Label} @ {jwvvgpRd0Jx.Story} ({text}, H={rectColumnSection2.ColumnHeight:F0})";
					StatusText = $"Cap nhat nhom {jwvvgpRd0Jx.Label}@{jwvvgpRd0Jx.Story}: {Enumerable.Count(list2, (ColumnCheckResult r) => r.IsPass)}/{list2.Count} dat, mu={rectColumnSection2.SteelRatio:F2}%";
				}
				else
				{
					StatusText = "Khong tim thay noi luc cho nhom nay.";
				}
			}
			else
			{
				StatusText = "Hay chon 1 dong ket qua truoc.";
			}
		}
		catch (Exception ex)
		{
			StatusText = "Loi cap nhat: " + ex.Message;
		}
	}

	private void ScqmhR8FjEf(object object_1)
	{
		try
		{
			if (FFXmwhF3KPF.Count == 0)
			{
				StatusText = "Chua co ket qua. Nhan Tinh Toan (F5) truoc.";
				return;
			}
			Dictionary<string, (int, int, double)> dictionary = (from r in CheckResults
				group r by r.Story + "|" + r.Label).ToDictionary((IGrouping<string, ColumnCheckResult> g) => g.Key, (IGrouping<string, ColumnCheckResult> g) =>
			{
				ColumnCheckResult columnCheckResult4 = g.First();
				return (Nx: columnCheckResult4.Nx, Ny: columnCheckResult4.Ny, D: columnCheckResult4.BarDiameter);
			});
			Dictionary<string, string> dictionary2 = FrameAssignments.ToDictionary((FrameSectionAssignment a) => a.UniqueName, (FrameSectionAssignment a) => a.AnalysisSect);
			Dictionary<string, (double, double)> dictionary3 = FrameSections.ToDictionary((RectFrameSection s) => s.Name, (RectFrameSection s) => (Cx: s.Depth_t3, Cy: s.Width_t2));
			bool flag = dictionary2.Count > 0 && dictionary3.Count > 0;
			List<double> ienumerable_ = XgEmhxoy80i();
			List<(int, int)> ienumerable_2 = xThmhmdSfNm();
			List<IGrouping<string, ColumnCheckResult>> list = (from r in FFXmwhF3KPF
				group r by r.Story + "|" + r.Label).ToList();
			int num = 0;
			foreach (IGrouping<string, ColumnCheckResult> item in list)
			{
				int num2;
				int num3;
				double num4;
				if (dictionary.TryGetValue(item.Key, out var value))
				{
					(num2, num3, num4) = value;
					fsLmwwknCv3[item.Key] = (num2, num3, num4);
				}
				else
				{
					ColumnCheckResult columnCheckResult = item.First();
					num2 = columnCheckResult.Nx;
					num3 = columnCheckResult.Ny;
					num4 = columnCheckResult.BarDiameter;
				}
				if (num2 < 2 || num3 < 2 || num4 <= 0.0)
				{
					continue;
				}
				ColumnCheckResult xnyvantQiGf = item.First();
				double num5 = Cx;
				double num6 = Cy;
				(double, double) value3;
				if (!flag || !dictionary2.TryGetValue(xnyvantQiGf.UniqueName, out var value2))
				{
					if (!string.IsNullOrEmpty(xnyvantQiGf.SectionDisplay))
					{
						string[] array = xnyvantQiGf.SectionDisplay.Split('x');
						if (array.Length == 2)
						{
							if (double.TryParse(array[0], out var result))
							{
								num5 = result;
							}
							if (double.TryParse(array[1], out var result2))
							{
								num6 = result2;
							}
						}
					}
				}
				else if (dictionary3.TryGetValue(value2, out value3))
				{
					(num5, num6) = value3;
				}
				double num7 = ((!(xnyvantQiGf.HeightDisplay > 0.0)) ? ColumnHeight : xnyvantQiGf.HeightDisplay);
				RectColumnSection rectColumnSection2 = new RectColumnSection
				{
					Cx = num5,
					Cy = num6,
					Cover = Cover,
					BarDiameter = num4,
					Nx = num2,
					Ny = num3,
					ColumnHeight = num7,
					PsiX = PsiX,
					PsiY = PsiY,
					ConcreteGrade = ConcreteGrade,
					RebarGrade = RebarGrade,
					GammaB = GammaB,
					UseCustomPhiL = UseCustomPhiL,
					CustomPhiLValue = CustomPhiLValue
				};
				string rebarDisplay = $"{rectColumnSection2.TotalBars}d{rectColumnSection2.BarDiameter:F0}";
				string sectionDisplay = $"{num5:F0}x{num6:F0}";
				List<ColumnComboForce> list2 = (from f in ColumnForces.Where((RobotColumnForce f) => f.Story == xnyvantQiGf.Story && f.Label == xnyvantQiGf.Label).ToList()
					select new ColumnComboForce
					{
						Combo = f.Combo,
						Station = f.Station,
						P_kN = 0.0 - f.P,
						V2_kN = f.V2,
						V3_kN = f.V3,
						M22_kNm = f.M2,
						M33_kNm = f.M3
					}).ToList();
				jGsmhnlV7vK(rectColumnSection2, xnyvantQiGf.UniqueName, xnyvantQiGf.Story, xnyvantQiGf.Label, list2);
				List<InteractionCurvePoint> list_ = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: true);
				List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: false);
				foreach (ColumnCheckResult PynvaHgPGHg in item)
				{
					ColumnComboForce columnComboForce = list2.FirstOrDefault((ColumnComboForce l) => l.Combo == PynvaHgPGHg.Combo && Math.Abs(l.Station - PynvaHgPGHg.Station) < 0.01);
					if (columnComboForce != null)
					{
						ColumnCheckResult columnCheckResult2 = ColumnCapacityCalculator.d5umj5y594B(rectColumnSection2, columnComboForce, list_, list_2, ienumerable_, ienumerable_2);
						PynvaHgPGHg.Nz = columnCheckResult2.Nz;
						PynvaHgPGHg.Mx_star = columnCheckResult2.Mx_star;
						PynvaHgPGHg.My_star = columnCheckResult2.My_star;
						PynvaHgPGHg.Mxy_star = columnCheckResult2.Mxy_star;
						PynvaHgPGHg.Eta_x = columnCheckResult2.Eta_x;
						PynvaHgPGHg.Eta_y = columnCheckResult2.Eta_y;
						PynvaHgPGHg.Theta = columnCheckResult2.Theta;
						PynvaHgPGHg.FS = columnCheckResult2.FS;
						PynvaHgPGHg.UpdateCalculation(columnCheckResult2);
						PynvaHgPGHg.SectionDisplay = sectionDisplay;
						PynvaHgPGHg.HeightDisplay = num7;
						PynvaHgPGHg.RebarDisplay = rebarDisplay;
						PynvaHgPGHg.Nx = num2;
						PynvaHgPGHg.Ny = num3;
						PynvaHgPGHg.BarDiameter = num4;
						PynvaHgPGHg.SteelRatio = rectColumnSection2.SteelRatio;
						PynvaHgPGHg.MaxSteelRatioLimit = MaxSteelRatioLimit;
					}
				}
				num++;
			}
			BYGmhru1x4I("HasManualOverrides");
			List<ColumnCheckResult> list3 = CheckResults.ToList();
			CheckResults.Clear();
			foreach (ColumnCheckResult item2 in list3)
			{
				CheckResults.Add(item2);
			}
			PassCount = Enumerable.Count(CheckResults, (ColumnCheckResult r) => r.IsPass);
			FailCount = Enumerable.Count(CheckResults, (ColumnCheckResult r) => !r.IsPass);
			if (CheckResults.Count > 0)
			{
				ColumnCheckResult columnCheckResult3 = CheckResults.OrderBy((ColumnCheckResult r) => r.FS).First();
				FsMin = columnCheckResult3.FS;
				FsMinCombo = columnCheckResult3.Combo;
				WorstResult = columnCheckResult3;
			}
			jKUmGp7ROyr();
			StatusText = $"Da cap nhat {num} nhom cot: {PassCount} dat, {FailCount} khong dat, FS_min={FsMin:F2}";
		}
		catch (Exception ex)
		{
			StatusText = "Loi cap nhat tu bang: " + ex.Message;
		}
	}

	private void sosmhJhD1T8(object object_1)
	{
		try
		{
			ColumnCheckResult columnCheckResult = SelectedCheckResult ?? (object_1 as ColumnCheckResult);
			if (columnCheckResult == null)
			{
				StatusText = "Hay chon 1 dong de lam mau thep truoc.";
			}
			else
			{
				if (FFXmwhF3KPF.Count == 0)
				{
					return;
				}
				int nx = columnCheckResult.Nx;
				int ny = columnCheckResult.Ny;
				double barDiameter = columnCheckResult.BarDiameter;
				string oyovaLjeeC4 = columnCheckResult.Label;
				int num = 0;
				foreach (ColumnCheckResult item in CheckResults.Where((ColumnCheckResult x) => x.Label == oyovaLjeeC4))
				{
					if (item.Nx != nx || item.Ny != ny || Math.Abs(item.BarDiameter - barDiameter) > 0.1)
					{
						item.Nx = nx;
						item.Ny = ny;
						item.BarDiameter = barDiameter;
						num++;
					}
				}
				if (num <= 0)
				{
					StatusText = "Toan bo cot " + oyovaLjeeC4 + " da cap nhat thep nay roi.";
					return;
				}
				ScqmhR8FjEf(null);
				StatusText = $"Da dong bo thep ({nx}x{ny} d{barDiameter:F0}) cho toan bo cot {oyovaLjeeC4}.";
			}
		}
		catch (Exception ex)
		{
			StatusText = "Loi khi ap dung thep cot: " + ex.Message;
		}
	}

	private void HOymhD3sMNE(object object_1)
	{
		if (TsdmhELgwPO.Count != 0)
		{
			HashSet<string> bocva9qxG9O = (from f in ColumnFilters
				where f.IsSelected
				select f.Name).ToHashSet();
			HashSet<string> yDMvaMpUqEm = (from f in StoryFilters
				where f.IsSelected
				select f.Name).ToHashSet();
			HashSet<string> PTHvaxTeEDG = (from f in ComboFilters
				where f.IsSelected
				select f.Name).ToHashSet();
			IEnumerable<RobotColumnForce> enumerable = TsdmhELgwPO.AsEnumerable();
			if (yDMvaMpUqEm.Count > 0 && yDMvaMpUqEm.Count < StoryFilters.Count)
			{
				enumerable = enumerable.Where((RobotColumnForce f) => yDMvaMpUqEm.Contains(f.Story));
			}
			if (bocva9qxG9O.Count > 0 && bocva9qxG9O.Count < ColumnFilters.Count)
			{
				enumerable = enumerable.Where((RobotColumnForce f) => bocva9qxG9O.Contains(f.Label));
			}
			if (PTHvaxTeEDG.Count > 0 && PTHvaxTeEDG.Count < ComboFilters.Count)
			{
				enumerable = enumerable.Where((RobotColumnForce f) => PTHvaxTeEDG.Contains(f.Combo));
			}
			ColumnForces.Clear();
			foreach (RobotColumnForce item in enumerable)
			{
				ColumnForces.Add(item);
			}
			BYGmhru1x4I("ForceLineCount");
			BYGmhru1x4I("ComboCount");
			StatusText = $"Da loc: {ColumnForces.Count}/{TsdmhELgwPO.Count} dong noi luc";
		}
		else
		{
			StatusText = "Chua co du lieu. Doc tu Robot truoc.";
		}
	}

	private void ATCmhbWXGZV(object object_1)
	{
		try
		{
			if (ColumnForces.Count != 0)
			{
				List<RobotColumnForce> list = ((SelectedCheckResult == null) ? ColumnForces.ToList() : ColumnForces.Where((RobotColumnForce robotColumnForce_0) => robotColumnForce_0.Story == SelectedCheckResult.Story && robotColumnForce_0.Label == SelectedCheckResult.Label).ToList());
				if (list.Count == 0)
				{
					list = ColumnForces.ToList();
				}
				List<ColumnComboForce> list2 = list.Select((RobotColumnForce f) => new ColumnComboForce
				{
					Combo = f.Combo,
					Station = f.Station,
					P_kN = 0.0 - f.P,
					V2_kN = f.V2,
					V3_kN = f.V3,
					M22_kNm = f.M2,
					M33_kNm = f.M3
				}).ToList();
				if (list2.Count == 0)
				{
					StatusText = "Khong co noi luc nao sau khi loc.";
					return;
				}
				StatusText = "Dang tim bo tri thep toi uu...";
				RectColumnSection rectColumnSection2 = uyrmhVMGZcj();
				jGsmhnlV7vK(rectColumnSection2, SelectedCheckResult?.UniqueName, SelectedCheckResult?.Story, SelectedCheckResult?.Label, list2);
				if (exAmhNPv3TQ(rectColumnSection2, list2, out var int_, out var int_2, out var int_3, out var double_))
				{
					BarDiameter = int_;
					Nx = int_2;
					Ny = int_3;
					rectColumnSection2.BarDiameter = int_;
					rectColumnSection2.Nx = int_2;
					rectColumnSection2.Ny = int_3;
					StatusText = $"De xuat: {rectColumnSection2.TotalBars}d{int_} (As={rectColumnSection2.TotalSteelArea:F0}mm2, mu={rectColumnSection2.SteelRatio:F2}%, FS_min={double_:F2})";
				}
				else if (!exAmhNPv3TQ(rectColumnSection2, list2, out int_, out int_2, out int_3, out double_, bool_19: true))
				{
					StatusText = "Khong tim thay bo tri thep nao (toi da 10 thanh moi phuong) dat an toan. Vui long tang tiet dien!";
				}
				else
				{
					BarDiameter = int_;
					Nx = int_2;
					Ny = int_3;
					rectColumnSection2.BarDiameter = int_;
					rectColumnSection2.Nx = int_2;
					rectColumnSection2.Ny = int_3;
					StatusText = $"Canh bao: Phai mo rong ham luong thep. De xuat: {rectColumnSection2.TotalBars}d{int_} (mu={rectColumnSection2.SteelRatio:F2}% > Max, FS_min={double_:F2})";
				}
				C5kmhPFrGbs(null);
			}
			else
			{
				StatusText = "Chua co noi luc. Nhap tu Robot truoc.";
			}
		}
		catch (Exception ex)
		{
			StatusText = "Loi de xuat: " + ex.Message;
		}
	}

	private void Qi8mhvBwQGU(object object_1)
	{
		if (uMtmhakrTEM != null && uMtmhakrTEM.IsConnected)
		{
			if (CheckResults.Count != 0)
			{
				try
				{
					int num = 0;
					int num2 = 0;
					Dictionary<string, ColumnCheckResult> dictionary = new Dictionary<string, ColumnCheckResult>();
					foreach (RobotColumnForce GcuvajgwfUB in TsdmhELgwPO)
					{
						if (!dictionary.ContainsKey(GcuvajgwfUB.UniqueName))
						{
							ColumnCheckResult columnCheckResult = FFXmwhF3KPF.FirstOrDefault((ColumnCheckResult r) => r.Label == GcuvajgwfUB.Label && r.Story == GcuvajgwfUB.Story);
							if (columnCheckResult != null)
							{
								dictionary[GcuvajgwfUB.UniqueName] = columnCheckResult;
							}
						}
					}
					foreach (KeyValuePair<string, ColumnCheckResult> item in dictionary)
					{
						string PA4vaclcWgH = item.Key;
						ColumnCheckResult value = item.Value;
						string text = value.SteelRatio.ToString("F2");
						string text2 = value.RebarDisplay + "(" + text + "%)";
						string text3 = text2;
						if (!(PA4vaclcWgH == text3))
						{
							bool flag = uMtmhakrTEM.YiEmBgayAor(PA4vaclcWgH, text3);
							int num3 = 1;
							while (!flag && num3 <= 50)
							{
								text3 = text2 + "_" + value.Label;
								if (num3 > 1)
								{
									text3 += $"_{num3}";
								}
								if (PA4vaclcWgH == text3)
								{
									flag = true;
									break;
								}
								flag = uMtmhakrTEM.YiEmBgayAor(PA4vaclcWgH, text3);
								num3++;
							}
							if (!flag)
							{
								num2++;
							}
							else
							{
								num++;
								foreach (RobotColumnForce item2 in TsdmhELgwPO.Where((RobotColumnForce f) => f.UniqueName == PA4vaclcWgH))
								{
									item2.UniqueName = text3;
								}
							}
						}
					}
					uMtmhakrTEM.RefreshView();
					StatusText = $"Ghi UniqueName: {num} thành công, {num2} trùng/lỗi.";
					HOymhD3sMNE(null);
					return;
				}
				catch (Exception ex)
				{
					StatusText = "Loi khi ghi Etabs: " + ex.Message;
					return;
				}
			}
			StatusText = "Chua co ket qua tinh toan.";
		}
		else
		{
			StatusText = "Chua ket noi ETABS.";
		}
	}

	private void HDZmhBcFWXs(object object_1)
	{
		if (CheckResults.Count == 0)
		{
			StatusText = "Chua co ket qua de xuat (Hay bam Tinh toan truoc).";
			return;
		}
		try
		{
			ExportSelectionWindow exportSelectionWindow2 = new ExportSelectionWindow(CheckResults.Select((ColumnCheckResult r) => r.Label).Distinct().ToList());
			if (exportSelectionWindow2.ShowDialog() == true)
			{
				List<string> IXuvaJkiZE9 = exportSelectionWindow2.SelectedLabels;
				if (IXuvaJkiZE9 == null || IXuvaJkiZE9.Count == 0)
				{
					StatusText = "Khong co cau kien nao duoc chon de xuat.";
					return;
				}
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "HTML Files|*.html",
					Title = "Chọn file lưu HTML Phụ lục Cột",
					FileName = "ThuyetMinh_TinhCot.html"
				};
				if (saveFileDialog.ShowDialog() == true)
				{
					StatusText = "Dang xuat HTML Phu luc tinh cot...";
					string yiWvabgUwkO = saveFileDialog.FileName;
					RectColumnSection H7hvav1BOs6 = uyrmhVMGZcj();
					HashSet<string> eP2vaDAH8J9 = (from f in ComboFilters
						where f.IsSelected
						select f.Name).ToHashSet();
					List<ColumnCheckResult> ONHvaBwbT3c = FFXmwhF3KPF.Where((ColumnCheckResult r) =>
					{
						if (!IXuvaJkiZE9.Contains(r.Label))
						{
							return false;
						}
						return eP2vaDAH8J9.Count == 0 || eP2vaDAH8J9.Count == ComboFilters.Count || eP2vaDAH8J9.Contains(r.Combo);
					}).ToList();
					if (ONHvaBwbT3c.Count == 0 && IXuvaJkiZE9.Count == 0)
					{
						ONHvaBwbT3c = FFXmwhF3KPF.ToList();
					}
					Dispatcher WKivaGZWUw0 = Dispatcher.CurrentDispatcher;
					Task.Run(() =>
					{
						try
						{
							RobotColumnHtmlReportBuilder.kDSmGI3QJbg(yiWvabgUwkO, "Dự Án Structural", H7hvav1BOs6, ONHvaBwbT3c);
							WKivaGZWUw0.Invoke((Action)(() =>
							{
								StatusText = "Da xuat Phu luc HTML Cot thanh cong!";
								Process.Start(new ProcessStartInfo
								{
									FileName = yiWvabgUwkO,
									UseShellExecute = true
								});
							}));
						}
						catch (Exception ex2)
						{
							Exception ex3 = ex2;
							Exception ex4 = ex3;
							WKivaGZWUw0.Invoke<string>((Func<string>)(() => StatusText = "Loi xuat HTML: " + ex4.Message));
						}
					});
				}
				else
				{
					StatusText = "Đã hủy xuất báo cáo HTML.";
				}
			}
			else
			{
				StatusText = "Da huy xuat HTML.";
			}
		}
		catch (Exception ex)
		{
			StatusText = "Loi khoi tao xuat HTML: " + ex.Message;
		}
	}

	private void Y2kmhGBR4Qi(object object_1)
	{
		if (CheckResults.Count == 0)
		{
			StatusText = "Chưa có kết quả để xuất (Hãy bấm Tính toán trước).";
			return;
		}
		try
		{
			ExportSelectionWindow exportSelectionWindow2 = new ExportSelectionWindow(CheckResults.Select((ColumnCheckResult r) => r.Label).Distinct().ToList());
			if (exportSelectionWindow2.ShowDialog() != true)
			{
				StatusText = "Da huy xuat Excel.";
				return;
			}
			List<string> VbtvafI6qIO = exportSelectionWindow2.SelectedLabels;
			if (VbtvafI6qIO != null && VbtvafI6qIO.Count != 0)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "Thư mục xuất|*.folder",
					Title = "Chọn Chọn Thư Mục lưu các file Excel (Mỗi cột 1 file)",
					FileName = "Chon_Thu_Muc_Xuat_Bao_Cao"
				};
				if (saveFileDialog.ShowDialog() == true)
				{
					StatusText = "Đang xuất báo cáo Excel hàng loạt...";
					string Eb9vayZLyXu = Path.GetDirectoryName(saveFileDialog.FileName);
					RectColumnSection r68vaWqR7n1 = uyrmhVMGZcj();
					HashSet<string> Ul7vaIB8NeG = (from f in ComboFilters
						where f.IsSelected
						select f.Name).ToHashSet();
					List<ColumnCheckResult> LxyvaSwNEf4 = FFXmwhF3KPF.Where((ColumnCheckResult r) => VbtvafI6qIO.Contains(r.Label) && (Ul7vaIB8NeG.Count == 0 || Ul7vaIB8NeG.Count == ComboFilters.Count || Ul7vaIB8NeG.Contains(r.Combo))).ToList();
					if (LxyvaSwNEf4.Count == 0 && VbtvafI6qIO.Count == 0)
					{
						LxyvaSwNEf4 = FFXmwhF3KPF.ToList();
					}
					Dispatcher PWRva8ImJ64 = Dispatcher.CurrentDispatcher;
					Task.Run(() =>
					{
						try
						{
							RobotColumnExcelExporter.UIxmBWRlP2n(Eb9vayZLyXu, LxyvaSwNEf4, r68vaWqR7n1, (string msg) =>
							{
								PWRva8ImJ64.Invoke<string>((Func<string>)(() => StatusText = msg));
							});
							PWRva8ImJ64.Invoke((Action)(() =>
							{
								StatusText = "Xuất thành công toàn bộ cấu kiện vào thư mục!";
								Process.Start(new ProcessStartInfo
								{
									FileName = Eb9vayZLyXu,
									UseShellExecute = true
								});
							}));
						}
						catch (Exception ex2)
						{
							Exception ex3 = ex2;
							Exception ex4 = ex3;
							PWRva8ImJ64.Invoke<string>((Func<string>)(() => StatusText = "Lỗi xuất Excel: " + ex4.Message));
						}
					});
				}
				else
				{
					StatusText = "Đã hủy xuất báo cáo Excel.";
				}
			}
			else
			{
				StatusText = "Khong co cau kien nao duoc chon de xuat.";
			}
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi khởi tạo xuất Excel: " + ex.Message;
		}
	}

	private void Eb3mhhx7IsS(object object_1)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Robot Column Session (*.robotcol)|*.robotcol",
			Title = "Lưu Phiên Tính Toán Cột",
			FileName = "PhienCotRobot_" + DateTime.Now.ToString("yyyyMMdd")
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			TinhCotRobotProjectData tinhCotRobotProjectData = new TinhCotRobotProjectData
			{
				ConcreteGrade = ConcreteGrade.ToString(),
				RebarGrade = RebarGrade.ToString(),
				GammaB = GammaB,
				FsThreshold = FsThreshold,
				PsiX = PsiX,
				PsiY = PsiY,
				MaxSteelRatioLimit = MaxSteelRatioLimit,
				GlobalCover = Cover,
				ColumnHeight = ColumnHeight,
				LongTermCombo1 = LongTermCombo1,
				LongTermCombo2 = LongTermCombo2,
				FrameAssignments = FrameAssignments.ToList(),
				FrameSections = FrameSections.ToList(),
				ColumnForces = ColumnForces.ToList()
			};
			foreach (KeyValuePair<string, (int, int, double)> item in fsLmwwknCv3)
			{
				tinhCotRobotProjectData.ManualOverrides.Add(new RobotRebarLayoutEntry
				{
					Key = item.Key,
					Nx = item.Value.Item1,
					Ny = item.Value.Item2,
					Diam = item.Value.Item3
				});
			}
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(TinhCotRobotProjectData));
			using (FileStream stream = new FileStream(saveFileDialog.FileName, FileMode.Create))
			{
				xmlSerializer.Serialize(stream, tinhCotRobotProjectData);
			}
			MessageBox.Show("Đã lưu phiên làm việc tính cột thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi lưu file: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void Eywmhw2CARP(object object_1)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Robot Column Session (*.robotcol)|*.robotcol",
			Title = "Nạp Phiên Tính Toán Cột"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			TinhCotRobotProjectData tinhCotRobotProjectData = null;
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(TinhCotRobotProjectData));
			using (FileStream stream = new FileStream(openFileDialog.FileName, FileMode.Open))
			{
				tinhCotRobotProjectData = (TinhCotRobotProjectData)xmlSerializer.Deserialize(stream);
			}
			if (tinhCotRobotProjectData == null)
			{
				return;
			}
			if (Enum.TryParse<ConcreteGrade>(tinhCotRobotProjectData.ConcreteGrade, out var result))
			{
				ConcreteGrade = result;
			}
			if (Enum.TryParse<RebarGrade>(tinhCotRobotProjectData.RebarGrade, out var result2))
			{
				RebarGrade = result2;
			}
			GammaB = tinhCotRobotProjectData.GammaB;
			FsThreshold = tinhCotRobotProjectData.FsThreshold;
			PsiX = tinhCotRobotProjectData.PsiX;
			PsiY = tinhCotRobotProjectData.PsiY;
			MaxSteelRatioLimit = tinhCotRobotProjectData.MaxSteelRatioLimit;
			Cover = tinhCotRobotProjectData.GlobalCover;
			ColumnHeight = tinhCotRobotProjectData.ColumnHeight;
			FrameAssignments.Clear();
			foreach (FrameSectionAssignment frameAssignment in tinhCotRobotProjectData.FrameAssignments)
			{
				FrameAssignments.Add(frameAssignment);
			}
			FrameSections.Clear();
			foreach (RectFrameSection frameSection in tinhCotRobotProjectData.FrameSections)
			{
				FrameSections.Add(frameSection);
			}
			TsdmhELgwPO.Clear();
			ColumnForces.Clear();
			foreach (RobotColumnForce columnForce in tinhCotRobotProjectData.ColumnForces)
			{
				TsdmhELgwPO.Add(columnForce);
				ColumnForces.Add(columnForce);
			}
			List<string> list = (from c in tinhCotRobotProjectData.ColumnForces.Select((RobotColumnForce f) => f.Combo).Distinct()
				orderby c
				select c).ToList();
			ComboFilters.Clear();
			AvailableCombos.Clear();
			AvailableCombos.Add("<Không chọn>");
			foreach (string item in list)
			{
				ComboFilters.Add(new FilterOptionItem
				{
					Name = item,
					IsSelected = true
				});
				AvailableCombos.Add(item);
			}
			List<string> list2 = (from s in tinhCotRobotProjectData.ColumnForces.Select((RobotColumnForce f) => f.Story).Distinct()
				orderby s
				select s).ToList();
			StoryFilters.Clear();
			foreach (string item2 in list2)
			{
				StoryFilters.Add(new FilterOptionItem
				{
					Name = item2,
					IsSelected = true
				});
			}
			if (list.Contains(tinhCotRobotProjectData.LongTermCombo1))
			{
				LongTermCombo1 = tinhCotRobotProjectData.LongTermCombo1;
			}
			if (list.Contains(tinhCotRobotProjectData.LongTermCombo2))
			{
				LongTermCombo2 = tinhCotRobotProjectData.LongTermCombo2;
			}
			fsLmwwknCv3.Clear();
			if (tinhCotRobotProjectData.ManualOverrides != null)
			{
				foreach (RobotRebarLayoutEntry manualOverride in tinhCotRobotProjectData.ManualOverrides)
				{
					fsLmwwknCv3[manualOverride.Key] = (manualOverride.Nx, manualOverride.Ny, manualOverride.Diam);
				}
			}
			BYGmhru1x4I("HasManualOverrides");
			StatusText = $"Nạp phiên thành công! Đọc được {ColumnForces.Count} dòng nội lực.";
			Mf2mhKyDrCu = true;
			BYGmhru1x4I("ShowFilters");
			GarmhsFD3nk(null);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void DSvmhQ6fQqF(object object_1)
	{
		if (CheckResults.Count != 0 && !string.IsNullOrEmpty(SelectedStoryToDraw))
		{
			if (fWXmwj3fUxY == null || YtCmwmC0uJ4 == null)
			{
				StatusText = "Chưa khởi tạo Handler Revit (thiếu Document).";
				return;
			}
			YtCmwmC0uJ4.CurrentAction = RobotColumnApplyHandler.ApplyAction.DrawText;
			fWXmwj3fUxY.Raise();
		}
		else
		{
			StatusText = "Chưa có KQ hoặc chưa chọn tầng để Ghi Text Revit.";
		}
	}

	private void H7Pmh6iKxsX(object object_1)
	{
		if (FFXmwhF3KPF.Count != 0)
		{
			if (fWXmwj3fUxY == null || YtCmwmC0uJ4 == null)
			{
				StatusText = "Chua khoi tao Handler Revit (thieu Document).";
				return;
			}
			YtCmwmC0uJ4.CurrentAction = RobotColumnApplyHandler.ApplyAction.UpdateColumnType;
			fWXmwj3fUxY.Raise();
		}
		else
		{
			StatusText = "Chua co ket qua tinh toan de gan vao Revit.";
		}
	}

	protected void BYGmhru1x4I([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	static TinhCotRobotTCVNViewModel()
	{
		isemQfN0MdX = new int[8] { 14, 16, 18, 20, 22, 25, 28, 32 };
	}

	[CompilerGenerated]
	private bool TjImhX0jYEg(object object_1)
	{
		return Mf2mhKyDrCu;
	}

	[CompilerGenerated]
	private void F2Qmh0Nhx2V(object object_1)
	{
		qYemhCHRfZQ(ComboFilters, bool_19: true);
	}

	[CompilerGenerated]
	private void E0wmh2QbI5Q(object object_1)
	{
		qYemhCHRfZQ(ComboFilters, bool_19: false);
	}

	[CompilerGenerated]
	private void E0lmhfYMVGi(object object_1)
	{
		qYemhCHRfZQ(StoryFilters, bool_19: true);
	}

	[CompilerGenerated]
	private void C1rmhIvKFgb(object object_1)
	{
		qYemhCHRfZQ(StoryFilters, bool_19: false);
	}

	[CompilerGenerated]
	private void ECcmhyWgX3t(object object_1)
	{
		qYemhCHRfZQ(ColumnFilters, bool_19: true);
	}

	[CompilerGenerated]
	private void MTDmhSdrZyt(object object_1)
	{
		qYemhCHRfZQ(ColumnFilters, bool_19: false);
	}

	[CompilerGenerated]
	private void Fl8mhW4J2kt(object object_1)
	{
		fsLmwwknCv3.Clear();
		BYGmhru1x4I("HasManualOverrides");
		StatusText = "Đã xóa toàn bộ khóa thép chỉnh tay. Hãy bấm F5 để tự động đề xuất lại.";
	}

	[CompilerGenerated]
	private bool f5lmh83K5Om(object object_1)
	{
		if (Mf2mhKyDrCu)
		{
			return CheckResults.Count > 0;
		}
		return false;
	}

	[CompilerGenerated]
	private void jwKmh5pR18j(object object_1)
	{
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 100,
			StepSpan = 200
		});
	}

	[CompilerGenerated]
	private void xAHmhudn6J2(object object_1)
	{
		if (!(object_1 is StirrupSpacingOption item) || !StirrupSpacingConfigs.Contains(item))
		{
			if (StirrupSpacingConfigs.Count > 0)
			{
				StirrupSpacingConfigs.RemoveAt(StirrupSpacingConfigs.Count - 1);
			}
		}
		else
		{
			StirrupSpacingConfigs.Remove(item);
		}
	}

	[CompilerGenerated]
	private void wyZmh1hdUfV(object object_1)
	{
		Lclmh99XO2Q();
	}

	[CompilerGenerated]
	private bool MGgmh7nU0mR(ColumnCheckResult columnCheckResult_2)
	{
		return columnCheckResult_2.Story == iAcmwQ83Wl3;
	}

	[CompilerGenerated]
	private bool i3vmhOlX0Zo(RobotColumnForce robotColumnForce_0)
	{
		if (robotColumnForce_0.Story == SelectedCheckResult.Story)
		{
			return robotColumnForce_0.Label == SelectedCheckResult.Label;
		}
		return false;
	}

	internal static bool iAySBF6bpVIEMF0BVj1j()
	{
		return v9n9lW6bdFOc3E1CeGl9 == null;
	}
}
