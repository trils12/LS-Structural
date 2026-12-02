using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Autodesk.Revit.DB;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public class MongBangStripModel : MongBangObservableObject
{
	[CompilerGenerated]
	private string xSgC46Ubopy;

	[CompilerGenerated]
	private List<long> Jn9C4rINs0A = new List<long>();

	[CompilerGenerated]
	private List<MongBangStripInstance> TlkC4XQanJV = new List<MongBangStripInstance>();

	private bool iJXC40iPHcn;

	private bool x5gC42suokt;

	private string IyCC4fAS0FV = string.Empty;

	private string RRsC4IlsKf3 = "MB1";

	private string XvHC4yqo4M0 = "";

	private int LBaC4StbyM0 = 1;

	private string JBTC4WxAmGN = "";

	private bool xtwC48opjqx;

	private double mgYC45WEHPx;

	private MongBangStripStatus ytMC4uxRcQO;

	private double xAOC410qTwt;

	private double uPTC47TmZiG;

	private double OrkC4OrpgmM;

	private double TceC4q4l9Tv;

	private string f1QC4gAuUKE = "B25";

	private string t5cC4ag7jmL = "CB400-V";

	private string V7MC4KiKpZB = "CB300-V";

	private double waAC4ECInlf = 100.0;

	private double ejqC44vgxXC = 100.0;

	private bool aXgC4oLxBpL = true;

	private bool ihHC4kHNgLT = true;

	private bool fH9C4AWEZ4M = true;

	private bool k4VC4Fia9TU = true;

	private bool Me4C4YBfusW;

	private bool FhbC4d2I6xQ;

	private bool kHkC4p8PnLm;

	private bool xDaC4tPVPQT = true;

	private MongBangSectionCutMode gdpC4zFj0uP;

	private double HqbCoVoxGsj;

	private double pfXConhMhsg;

	private string rreCosKKpW4 = "";

	private string vdKCoHx6joP = "KC-MB-01";

	private double alICoUfJA9s;

	private double DphCoLMV8cP;

	private double glvCoCHgVrB;

	private double URLCoihLEtP;

	private double YxvCoeu559O;

	private double MjTCol32vF9;

	private double D8SCoMnRAR8;

	private double IISCo9mvxGj;

	[CompilerGenerated]
	private Dictionary<int, Point> rvuCoxeVUVH = new Dictionary<int, Point>();

	[CompilerGenerated]
	private List<double> MB0ComKe0sR = new List<double>();

	private double DYwCojkb6dG = 1600.0;

	private double PTxCoNcKwPB = 500.0;

	private double lj6CocQCfF7 = 600.0;

	private double jNtCoTdBLIN = 300.0;

	private double CyyCo3dd7Mw;

	private double TdaCoZXJATA;

	private double viRCoPW8aHk = 250.0;

	private double PQVCoRL8X56 = 200.0;

	private double lvXCoJDjinS = 150.0;

	private bool UBqCoDlZeIV;

	private double yn0CobKZ6pk = 10000.0;

	private double V8XCovTB7Rl;

	private double IQpCoBqueOq;

	[CompilerGenerated]
	private ObservableCollection<MongBangSupport> lM3CoGtrn5S = new ObservableCollection<MongBangSupport>();

	[CompilerGenerated]
	private HashSet<long> xaQCohtdjWS = new HashSet<long>();

	[CompilerGenerated]
	private ObservableCollection<MongBangStirrupSpan> BfFCowjy04D = new ObservableCollection<MongBangStirrupSpan>();

	private double sDxCoQgtBxu;

	private string gK9Co6EVEWe = "MẶT CẮT: TẠI TRỤC 1 (GỐI CỘT)";

	[CompilerGenerated]
	private ObservableCollection<MongBangSectionLocation> WVWCorT9Zti = new ObservableCollection<MongBangSectionLocation>();

	private MongBangSectionLocation nCtCoXDcukM;

	[CompilerGenerated]
	private MongBangRebarItem zd7Co0JmHZi = new MongBangRebarItem(MongBangRebarType.SpreadingBottom, "Thấp:", "D12", 0, 100.0);

	private double fQ4Co2ApFSj = 200.0;

	private bool N2XCofTjvvr = true;

	private bool NQKCoI4TXao = true;

	[CompilerGenerated]
	private MongBangRebarItem EyECoyqD0Ec = new MongBangRebarItem(MongBangRebarType.SpreadingTop, "Trên:", "D12", 0, 200.0);

	[CompilerGenerated]
	private MongBangRebarItem XDkCoSSyRH9 = new MongBangRebarItem(MongBangRebarType.BeamBottom, "Lớp dưới 1:", "D20", 4);

	[CompilerGenerated]
	private MongBangRebarItem geICoWNsLCZ = new MongBangRebarItem(MongBangRebarType.BeamBottom, "Lớp dưới 2:", "D20", 4)
	{
		IsEnabled = false
	};

	[CompilerGenerated]
	private ObservableCollection<MongBangExtraRebar> WNdCo82OOHe = new ObservableCollection<MongBangExtraRebar>
	{
		new MongBangExtraRebar("Trục 1", "D20", 2),
		new MongBangExtraRebar("Trục 2", "D20", 2)
	};

	private bool y43Co5MQNie;

	[CompilerGenerated]
	private MongBangRebarItem paPCouRqj5d = new MongBangRebarItem(MongBangRebarType.BeamTop, "Lớp trên 1:", "D16", 4);

	[CompilerGenerated]
	private MongBangRebarItem sNYCo1ta8Vt = new MongBangRebarItem(MongBangRebarType.BeamTop, "Lớp trên 2:", "D16", 4)
	{
		IsEnabled = false
	};

	[CompilerGenerated]
	private ObservableCollection<MongBangExtraRebar> cwOCo79Ihnh = new ObservableCollection<MongBangExtraRebar>
	{
		new MongBangExtraRebar("Nhịp 1", "D16", 2)
	};

	private bool Ea1CoOs1HKD;

	[CompilerGenerated]
	private MongBangRebarItem d7bCoqXSNJO = new MongBangRebarItem(MongBangRebarType.BeamStirrup, "Thép đai:", "D8", 0, 200.0);

	private string drJCog2xeWP = "135_deg";

	[CompilerGenerated]
	private MongBangRebarItem qSiCoaYObLp = new MongBangRebarItem(MongBangRebarType.SideBar, "Giữa:", "D12", 2);

	[CompilerGenerated]
	private MongBangRebarItem C3oCoK7LZNK = new MongBangRebarItem(MongBangRebarType.SideTie, "Thép đai:", "D8", 0, 500.0);

	private string W6VCoEKEYdI = "135_deg";

	[CompilerGenerated]
	private MongBangRebarItem fm3Co4rXBHf = new MongBangRebarItem(MongBangRebarType.SingleLegStirrup, "Thép đai:", "D8", 0, 500.0);

	private bool E72CooQ0Uak = true;

	[CompilerGenerated]
	private List<int[]> uFxCok46NRO = new List<int[]>();

	private string ljRCoA7RsXT = "";

	private string vE8CoFMM5Oi = "135_deg";

	private bool gRTCoY7hPPR = true;

	private bool hp6Codfyu9G;

	private int UZMCopv10IQ = 30;

	private double JqOCotgKOH6 = 50.0;

	private double yLGCozG7v27 = 25.0;

	private double OF7CkVomGTS = 50.0;

	private double EMgCknauT3u = 6.0;

	private double YylCksys2GI = 4.0;

	private double KS1CkHR1sEC = 40.0;

	private double CYNCkUmGoVr = 40.0;

	private double GwiCkL3kAiM = 200.0;

	private double Pe2CkCA9LFO = 200.0;

	[CompilerGenerated]
	private bool HUhCkiGujHa;

	[CompilerGenerated]
	private XYZ btMCkeBqSsV;

	[CompilerGenerated]
	private XYZ PEBCklL7V8v;

	private string ufXCkMoQGIu = "@HT_RebarTag";

	private string NGSCk92BAY8 = "Bản móng lớp dưới";

	private string Ex7Ckx88hdU = "Bản móng lớp trên";

	private string QxGCkmMM9Ss = "Chủ dưới";

	private string gCtCkjl55RJ = "Chủ trên";

	private string Hq1CkNVdCC0 = "Đai chính Mid";

	private string f98CkcCUuCw = "Đai chính Gối";

	private string y0CCkTvxPhB = "Đai chính Mid";

	private string c9ACk3vfsVE = "Thép dọc Hông";

	private string puQCkZpVRuK = "Đai thép dọc Hông";

	private string eGtCkPfaQs0 = "Đai đứng C mid";

	private string HxOCkRshoHJ = "Đai đứng C Gối";

	private string nZACkJSh6Hj = "Đai đứng C mid";

	private string kuYCkD3Sq8k = "Đai kín cấu tạo";

	private string VbJCkbc05yY = "Gia cường trên";

	private string nAuCkv3twpo = "Gia cường dưới";

	private string H18CkBrrj1k = "X";

	private string UohCkGqeQp6 = "Y";

	private string C6TCkhIjbpw = "Other";

	private string J7qCkw9TCc0 = "HT_REBAR_DIRECTION";

	internal static object silTGxwp27hyGVslDQKk;

	public string ElementName
	{
		[CompilerGenerated]
		get
		{
			return xSgC46Ubopy;
		}
		[CompilerGenerated]
		set
		{
			xSgC46Ubopy = value;
		}
	}

	public List<long> HostElementIds
	{
		[CompilerGenerated]
		get
		{
			return Jn9C4rINs0A;
		}
		[CompilerGenerated]
		set
		{
			Jn9C4rINs0A = value;
		}
	}

	public long PrimaryHostId
	{
		get
		{
			if (HostElementIds == null || HostElementIds.Count <= 0)
			{
				return 0L;
			}
			return HostElementIds[0];
		}
	}

	public List<MongBangStripInstance> GroupedInstances
	{
		[CompilerGenerated]
		get
		{
			return TlkC4XQanJV;
		}
		[CompilerGenerated]
		set
		{
			TlkC4XQanJV = value;
		}
	}

	public bool IsChecked
	{
		get
		{
			return iJXC40iPHcn;
		}
		set
		{
			if (iJXC40iPHcn != value)
			{
				iJXC40iPHcn = value;
				xrHCEcTLJ7U("IsChecked");
			}
		}
	}

	public bool HasGeometryMismatchWarning
	{
		get
		{
			return x5gC42suokt;
		}
		set
		{
			if (x5gC42suokt != value)
			{
				x5gC42suokt = value;
				xrHCEcTLJ7U("HasGeometryMismatchWarning");
			}
		}
	}

	public string GeometryMismatchNote
	{
		get
		{
			return IyCC4fAS0FV;
		}
		set
		{
			string text = value ?? string.Empty;
			if (IyCC4fAS0FV != text)
			{
				IyCC4fAS0FV = text;
				xrHCEcTLJ7U("GeometryMismatchNote");
			}
		}
	}

	public string StripMark
	{
		get
		{
			return RRsC4IlsKf3;
		}
		set
		{
			string text = (string.IsNullOrWhiteSpace(value) ? "MB1" : value.Trim());
			bool flag = RRsC4IlsKf3 != text;
			RRsC4IlsKf3 = text;
			if (ElementName != text)
			{
				ElementName = text;
				xrHCEcTLJ7U("ElementName");
			}
			if (flag)
			{
				xrHCEcTLJ7U("StripMark");
			}
			xrHCEcTLJ7U("DisplaySummary");
		}
	}

	public string AxisLabel
	{
		get
		{
			return XvHC4yqo4M0;
		}
		set
		{
			XvHC4yqo4M0 = value ?? "";
			xrHCEcTLJ7U("AxisLabel");
		}
	}

	public int StripCount
	{
		get
		{
			return LBaC4StbyM0;
		}
		set
		{
			int num = Math.Max(1, value);
			if (LBaC4StbyM0 != num)
			{
				LBaC4StbyM0 = num;
				xrHCEcTLJ7U("StripCount");
				xrHCEcTLJ7U("DisplaySummary");
			}
		}
	}

	public string LevelName
	{
		get
		{
			return JBTC4WxAmGN;
		}
		set
		{
			JBTC4WxAmGN = value ?? "";
			xrHCEcTLJ7U("LevelName");
		}
	}

	public bool HasTopElevation
	{
		get
		{
			return xtwC48opjqx;
		}
		set
		{
			if (xtwC48opjqx != value)
			{
				xtwC48opjqx = value;
				xrHCEcTLJ7U("HasTopElevation");
			}
		}
	}

	public double TopElevationMm
	{
		get
		{
			return mgYC45WEHPx;
		}
		set
		{
			double num = Math.Round(value, 1);
			if (!(Math.Abs(mgYC45WEHPx - num) <= 0.0001) || !xtwC48opjqx)
			{
				mgYC45WEHPx = num;
				xtwC48opjqx = true;
				xrHCEcTLJ7U("TopElevationMm");
				xrHCEcTLJ7U("HasTopElevation");
			}
		}
	}

	public MongBangStripStatus Status
	{
		get
		{
			return ytMC4uxRcQO;
		}
		set
		{
			if (ytMC4uxRcQO != value)
			{
				ytMC4uxRcQO = value;
				xrHCEcTLJ7U("Status");
				xrHCEcTLJ7U("StatusLabel");
			}
		}
	}

	public string StatusLabel => Status switch
	{
		MongBangStripStatus.Exported2D => "2D OK", 
		MongBangStripStatus.Rebar3DCreated => "3D OK", 
		MongBangStripStatus.Configured2D => "Đã sửa", 
		_ => "Mới", 
	};

	public string DisplaySummary => $"{StripMark} ({Width:0}x{BeamWidth:0}x{TotalHeight:0} - L={Length:0}mm - {((Spans != null) ? Spans.Count : 0)} nhịp)";

	public double StartWorldXMm
	{
		get
		{
			return xAOC410qTwt;
		}
		set
		{
			xAOC410qTwt = value;
			xrHCEcTLJ7U("StartWorldXMm");
		}
	}

	public double StartWorldYMm
	{
		get
		{
			return uPTC47TmZiG;
		}
		set
		{
			uPTC47TmZiG = value;
			xrHCEcTLJ7U("StartWorldYMm");
		}
	}

	public double EndWorldXMm
	{
		get
		{
			return OrkC4OrpgmM;
		}
		set
		{
			OrkC4OrpgmM = value;
			xrHCEcTLJ7U("EndWorldXMm");
		}
	}

	public double EndWorldYMm
	{
		get
		{
			return TceC4q4l9Tv;
		}
		set
		{
			TceC4q4l9Tv = value;
			xrHCEcTLJ7U("EndWorldYMm");
		}
	}

	public string ConcreteGrade
	{
		get
		{
			return f1QC4gAuUKE;
		}
		set
		{
			f1QC4gAuUKE = value ?? "B25";
			xrHCEcTLJ7U("ConcreteGrade");
		}
	}

	public string MainSteelGrade
	{
		get
		{
			return t5cC4ag7jmL;
		}
		set
		{
			t5cC4ag7jmL = value ?? "CB400-V";
			xrHCEcTLJ7U("MainSteelGrade");
		}
	}

	public string StirrupSteelGrade
	{
		get
		{
			return V7MC4KiKpZB;
		}
		set
		{
			V7MC4KiKpZB = value ?? "CB300-V";
			xrHCEcTLJ7U("StirrupSteelGrade");
		}
	}

	public double LeanConcreteThickMm
	{
		get
		{
			return waAC4ECInlf;
		}
		set
		{
			waAC4ECInlf = Math.Max(0.0, value);
			xrHCEcTLJ7U("LeanConcreteThickMm");
		}
	}

	public double LeanConcreteOffsetMm
	{
		get
		{
			return ejqC44vgxXC;
		}
		set
		{
			ejqC44vgxXC = Math.Max(0.0, value);
			xrHCEcTLJ7U("LeanConcreteOffsetMm");
		}
	}

	public bool ShowLeanConcrete
	{
		get
		{
			return aXgC4oLxBpL;
		}
		set
		{
			aXgC4oLxBpL = value;
			xrHCEcTLJ7U("ShowLeanConcrete");
		}
	}

	public bool ShowMcd
	{
		get
		{
			return ihHC4kHNgLT;
		}
		set
		{
			ihHC4kHNgLT = value;
			xrHCEcTLJ7U("ShowMcd");
		}
	}

	public bool ShowMcn
	{
		get
		{
			return fH9C4AWEZ4M;
		}
		set
		{
			fH9C4AWEZ4M = value;
			xrHCEcTLJ7U("ShowMcn");
		}
	}

	public bool ShowAnnotations
	{
		get
		{
			return k4VC4Fia9TU;
		}
		set
		{
			k4VC4Fia9TU = value;
			xrHCEcTLJ7U("ShowAnnotations");
		}
	}

	public bool ShowSchedule
	{
		get
		{
			return Me4C4YBfusW;
		}
		set
		{
			Me4C4YBfusW = value;
			xrHCEcTLJ7U("ShowSchedule");
		}
	}

	public bool ShowTitleBlock
	{
		get
		{
			return FhbC4d2I6xQ;
		}
		set
		{
			FhbC4d2I6xQ = value;
			xrHCEcTLJ7U("ShowTitleBlock");
		}
	}

	public bool ShowExplodedBars
	{
		get
		{
			return kHkC4p8PnLm;
		}
		set
		{
			if (kHkC4p8PnLm != value)
			{
				kHkC4p8PnLm = value;
				xrHCEcTLJ7U("ShowExplodedBars");
			}
		}
	}

	public bool ShowLinkArrows
	{
		get
		{
			return xDaC4tPVPQT;
		}
		set
		{
			if (xDaC4tPVPQT != value)
			{
				xDaC4tPVPQT = value;
				xrHCEcTLJ7U("ShowLinkArrows");
			}
		}
	}

	public MongBangSectionCutMode SectionCutMode
	{
		get
		{
			return gdpC4zFj0uP;
		}
		set
		{
			gdpC4zFj0uP = value;
			xrHCEcTLJ7U("SectionCutMode");
		}
	}

	public double McdScale
	{
		get
		{
			return HqbCoVoxGsj;
		}
		set
		{
			HqbCoVoxGsj = Math.Max(0.0, value);
			xrHCEcTLJ7U("McdScale");
		}
	}

	public double McnScale
	{
		get
		{
			return pfXConhMhsg;
		}
		set
		{
			pfXConhMhsg = Math.Max(0.0, value);
			xrHCEcTLJ7U("McnScale");
		}
	}

	public string CustomViewName
	{
		get
		{
			return rreCosKKpW4;
		}
		set
		{
			rreCosKKpW4 = value ?? "";
			xrHCEcTLJ7U("CustomViewName");
		}
	}

	public string CustomSheetNumber
	{
		get
		{
			return vdKCoHx6joP;
		}
		set
		{
			vdKCoHx6joP = value ?? "KC-MB-01";
			xrHCEcTLJ7U("CustomSheetNumber");
		}
	}

	public double McdOffsetXScene
	{
		get
		{
			return alICoUfJA9s;
		}
		set
		{
			alICoUfJA9s = value;
			xrHCEcTLJ7U("McdOffsetXScene");
		}
	}

	public double McdOffsetYScene
	{
		get
		{
			return DphCoLMV8cP;
		}
		set
		{
			DphCoLMV8cP = value;
			xrHCEcTLJ7U("McdOffsetYScene");
		}
	}

	public double McnRowOffsetXScene
	{
		get
		{
			return glvCoCHgVrB;
		}
		set
		{
			glvCoCHgVrB = value;
			xrHCEcTLJ7U("McnRowOffsetXScene");
		}
	}

	public double McnRowOffsetYScene
	{
		get
		{
			return URLCoihLEtP;
		}
		set
		{
			URLCoihLEtP = value;
			xrHCEcTLJ7U("McnRowOffsetYScene");
		}
	}

	public double ScheduleOffsetXScene
	{
		get
		{
			return YxvCoeu559O;
		}
		set
		{
			YxvCoeu559O = value;
			xrHCEcTLJ7U("ScheduleOffsetXScene");
		}
	}

	public double ScheduleOffsetYScene
	{
		get
		{
			return MjTCol32vF9;
		}
		set
		{
			MjTCol32vF9 = value;
			xrHCEcTLJ7U("ScheduleOffsetYScene");
		}
	}

	public double ExplodedOffsetXScene
	{
		get
		{
			return D8SCoMnRAR8;
		}
		set
		{
			D8SCoMnRAR8 = value;
			xrHCEcTLJ7U("ExplodedOffsetXScene");
		}
	}

	public double ExplodedOffsetYScene
	{
		get
		{
			return IISCo9mvxGj;
		}
		set
		{
			IISCo9mvxGj = value;
			xrHCEcTLJ7U("ExplodedOffsetYScene");
		}
	}

	public Dictionary<int, Point> CustomTagOffsetsScene
	{
		[CompilerGenerated]
		get
		{
			return rvuCoxeVUVH;
		}
		[CompilerGenerated]
		set
		{
			rvuCoxeVUVH = value;
		}
	}

	public List<double> CustomSectionCutStations
	{
		[CompilerGenerated]
		get
		{
			return MB0ComKe0sR;
		}
		[CompilerGenerated]
		set
		{
			MB0ComKe0sR = value;
		}
	}

	public double Width
	{
		get
		{
			return DYwCojkb6dG;
		}
		set
		{
			DYwCojkb6dG = value;
			xrHCEcTLJ7U("Width");
			xrHCEcTLJ7U("DisplaySummary");
		}
	}

	public double BeamWidth
	{
		get
		{
			return PTxCoNcKwPB;
		}
		set
		{
			PTxCoNcKwPB = value;
			xrHCEcTLJ7U("BeamWidth");
			xrHCEcTLJ7U("DisplaySummary");
		}
	}

	public double Height
	{
		get
		{
			return lj6CocQCfF7;
		}
		set
		{
			double num = Math.Max(0.0, value);
			if (!(Math.Abs(lj6CocQCfF7 - num) >= 1E-06) && Math.Abs(TotalHeight - num) < 1E-06)
			{
				return;
			}
			lj6CocQCfF7 = num;
			if (num < viRCoPW8aHk + PQVCoRL8X56)
			{
				if (num < viRCoPW8aHk)
				{
					viRCoPW8aHk = num;
					PQVCoRL8X56 = 0.0;
					lvXCoJDjinS = 0.0;
				}
				else
				{
					PQVCoRL8X56 = num - viRCoPW8aHk;
					lvXCoJDjinS = 0.0;
				}
			}
			else
			{
				lvXCoJDjinS = num - viRCoPW8aHk - PQVCoRL8X56;
			}
			xrHCEcTLJ7U("Height");
			xrHCEcTLJ7U("H1");
			xrHCEcTLJ7U("H2");
			xrHCEcTLJ7U("H3");
			xrHCEcTLJ7U("TotalHeight");
			xrHCEcTLJ7U("DisplaySummary");
		}
	}

	public double SlabThickness
	{
		get
		{
			return jNtCoTdBLIN;
		}
		set
		{
			jNtCoTdBLIN = value;
			xrHCEcTLJ7U("SlabThickness");
		}
	}

	public double B1
	{
		get
		{
			return CyyCo3dd7Mw;
		}
		set
		{
			CyyCo3dd7Mw = value;
			xrHCEcTLJ7U("B1");
		}
	}

	public double B2
	{
		get
		{
			return TdaCoZXJATA;
		}
		set
		{
			TdaCoZXJATA = value;
			xrHCEcTLJ7U("B2");
		}
	}

	public double H1
	{
		get
		{
			return viRCoPW8aHk;
		}
		set
		{
			viRCoPW8aHk = Math.Max(0.0, value);
			lj6CocQCfF7 = viRCoPW8aHk + PQVCoRL8X56 + lvXCoJDjinS;
			xrHCEcTLJ7U("H1");
			xrHCEcTLJ7U("Height");
			xrHCEcTLJ7U("TotalHeight");
			xrHCEcTLJ7U("DisplaySummary");
		}
	}

	public double H2
	{
		get
		{
			return PQVCoRL8X56;
		}
		set
		{
			PQVCoRL8X56 = Math.Max(0.0, value);
			lj6CocQCfF7 = viRCoPW8aHk + PQVCoRL8X56 + lvXCoJDjinS;
			xrHCEcTLJ7U("H2");
			xrHCEcTLJ7U("Height");
			xrHCEcTLJ7U("TotalHeight");
			xrHCEcTLJ7U("DisplaySummary");
		}
	}

	public double H3
	{
		get
		{
			return lvXCoJDjinS;
		}
		set
		{
			lvXCoJDjinS = Math.Max(0.0, value);
			lj6CocQCfF7 = viRCoPW8aHk + PQVCoRL8X56 + lvXCoJDjinS;
			xrHCEcTLJ7U("H3");
			xrHCEcTLJ7U("Height");
			xrHCEcTLJ7U("TotalHeight");
			xrHCEcTLJ7U("DisplaySummary");
		}
	}

	public double TotalHeight => H1 + H2 + H3;

	public bool IsEccentric
	{
		get
		{
			return UBqCoDlZeIV;
		}
		set
		{
			UBqCoDlZeIV = value;
			xrHCEcTLJ7U("IsEccentric");
		}
	}

	public double Length
	{
		get
		{
			return yn0CobKZ6pk;
		}
		set
		{
			yn0CobKZ6pk = value;
			xrHCEcTLJ7U("Length");
			xrHCEcTLJ7U("DisplaySummary");
		}
	}

	public double EffectiveStart
	{
		get
		{
			return V8XCovTB7Rl;
		}
		set
		{
			V8XCovTB7Rl = value;
			xrHCEcTLJ7U("EffectiveStart");
		}
	}

	public double EffectiveEnd
	{
		get
		{
			if (!(IQpCoBqueOq <= 0.0))
			{
				return IQpCoBqueOq;
			}
			return yn0CobKZ6pk;
		}
		set
		{
			IQpCoBqueOq = value;
			xrHCEcTLJ7U("EffectiveEnd");
		}
	}

	public ObservableCollection<MongBangSupport> Supports
	{
		[CompilerGenerated]
		get
		{
			return lM3CoGtrn5S;
		}
		[CompilerGenerated]
		set
		{
			lM3CoGtrn5S = value;
		}
	}

	public HashSet<long> ExcludedSupportIds
	{
		[CompilerGenerated]
		get
		{
			return xaQCohtdjWS;
		}
		[CompilerGenerated]
		set
		{
			xaQCohtdjWS = value;
		}
	}

	public ObservableCollection<MongBangStirrupSpan> Spans
	{
		[CompilerGenerated]
		get
		{
			return BfFCowjy04D;
		}
		[CompilerGenerated]
		set
		{
			BfFCowjy04D = value;
		}
	}

	public double SectionStation
	{
		get
		{
			return sDxCoQgtBxu;
		}
		set
		{
			sDxCoQgtBxu = Math.Max(0.0, Math.Min(value, (Length <= 0.0) ? 100000.0 : Length));
			xrHCEcTLJ7U("SectionStation");
			I4xC4BSMslk();
		}
	}

	public string SectionTitle
	{
		get
		{
			return gK9Co6EVEWe;
		}
		set
		{
			gK9Co6EVEWe = value;
			xrHCEcTLJ7U("SectionTitle");
		}
	}

	public ObservableCollection<MongBangSectionLocation> SectionPresets
	{
		[CompilerGenerated]
		get
		{
			return WVWCorT9Zti;
		}
		[CompilerGenerated]
		set
		{
			WVWCorT9Zti = value;
		}
	}

	public MongBangSectionLocation SelectedPreset
	{
		get
		{
			return nCtCoXDcukM;
		}
		set
		{
			nCtCoXDcukM = value;
			xrHCEcTLJ7U("SelectedPreset");
			if (value != null)
			{
				SectionStation = value.Station;
			}
		}
	}

	public MongBangRebarItem SpreadingLow
	{
		[CompilerGenerated]
		get
		{
			return zd7Co0JmHZi;
		}
		[CompilerGenerated]
		set
		{
			zd7Co0JmHZi = value;
		}
	}

	public double SpreadingLowHookLength
	{
		get
		{
			return fQ4Co2ApFSj;
		}
		set
		{
			fQ4Co2ApFSj = value;
			xrHCEcTLJ7U("SpreadingLowHookLength");
		}
	}

	public bool SpreadingLowHasLeftHook
	{
		get
		{
			return N2XCofTjvvr;
		}
		set
		{
			N2XCofTjvvr = value;
			xrHCEcTLJ7U("SpreadingLowHasLeftHook");
		}
	}

	public bool SpreadingLowHasRightHook
	{
		get
		{
			return NQKCoI4TXao;
		}
		set
		{
			NQKCoI4TXao = value;
			xrHCEcTLJ7U("SpreadingLowHasRightHook");
		}
	}

	public MongBangRebarItem SpreadingHigh
	{
		[CompilerGenerated]
		get
		{
			return EyECoyqD0Ec;
		}
		[CompilerGenerated]
		set
		{
			EyECoyqD0Ec = value;
		}
	}

	public MongBangRebarItem MainBottom
	{
		[CompilerGenerated]
		get
		{
			return XDkCoSSyRH9;
		}
		[CompilerGenerated]
		set
		{
			XDkCoSSyRH9 = value;
		}
	}

	public MongBangRebarItem MainBottomLayer2
	{
		[CompilerGenerated]
		get
		{
			return geICoWNsLCZ;
		}
		[CompilerGenerated]
		set
		{
			geICoWNsLCZ = value;
		}
	}

	public ObservableCollection<MongBangExtraRebar> MainBottomExtraList
	{
		[CompilerGenerated]
		get
		{
			return WNdCo82OOHe;
		}
		[CompilerGenerated]
		set
		{
			WNdCo82OOHe = value;
		}
	}

	public bool IsMainBottomExtraEnabled
	{
		get
		{
			return y43Co5MQNie;
		}
		set
		{
			y43Co5MQNie = value;
			xrHCEcTLJ7U("IsMainBottomExtraEnabled");
		}
	}

	public MongBangRebarItem MainTop
	{
		[CompilerGenerated]
		get
		{
			return paPCouRqj5d;
		}
		[CompilerGenerated]
		set
		{
			paPCouRqj5d = value;
		}
	}

	public MongBangRebarItem MainTopLayer2
	{
		[CompilerGenerated]
		get
		{
			return sNYCo1ta8Vt;
		}
		[CompilerGenerated]
		set
		{
			sNYCo1ta8Vt = value;
		}
	}

	public ObservableCollection<MongBangExtraRebar> MainTopExtraList
	{
		[CompilerGenerated]
		get
		{
			return cwOCo79Ihnh;
		}
		[CompilerGenerated]
		set
		{
			cwOCo79Ihnh = value;
		}
	}

	public bool IsMainTopExtraEnabled
	{
		get
		{
			return Ea1CoOs1HKD;
		}
		set
		{
			Ea1CoOs1HKD = value;
			xrHCEcTLJ7U("IsMainTopExtraEnabled");
		}
	}

	public MongBangRebarItem MainStirrup
	{
		[CompilerGenerated]
		get
		{
			return d7bCoqXSNJO;
		}
		[CompilerGenerated]
		set
		{
			d7bCoqXSNJO = value;
		}
	}

	public string MainStirrupHook
	{
		get
		{
			return drJCog2xeWP;
		}
		set
		{
			drJCog2xeWP = value;
			xrHCEcTLJ7U("MainStirrupHook");
		}
	}

	public MongBangRebarItem SideBar
	{
		[CompilerGenerated]
		get
		{
			return qSiCoaYObLp;
		}
		[CompilerGenerated]
		set
		{
			qSiCoaYObLp = value;
		}
	}

	public MongBangRebarItem SideTie
	{
		[CompilerGenerated]
		get
		{
			return C3oCoK7LZNK;
		}
		[CompilerGenerated]
		set
		{
			C3oCoK7LZNK = value;
		}
	}

	public string SideTieHook
	{
		get
		{
			return W6VCoEKEYdI;
		}
		set
		{
			W6VCoEKEYdI = value;
			xrHCEcTLJ7U("SideTieHook");
		}
	}

	public MongBangRebarItem SingleLegStirrup
	{
		[CompilerGenerated]
		get
		{
			return fm3Co4rXBHf;
		}
		[CompilerGenerated]
		set
		{
			fm3Co4rXBHf = value;
		}
	}

	public bool HasSideConstruction
	{
		get
		{
			return E72CooQ0Uak;
		}
		set
		{
			E72CooQ0Uak = value;
			xrHCEcTLJ7U("HasSideConstruction");
		}
	}

	public List<int[]> SingleStirrupPairs
	{
		[CompilerGenerated]
		get
		{
			return uFxCok46NRO;
		}
		[CompilerGenerated]
		set
		{
			uFxCok46NRO = value;
		}
	}

	public string SingleStirrupPairString
	{
		get
		{
			return ljRCoA7RsXT;
		}
		set
		{
			ljRCoA7RsXT = value;
			SingleStirrupPairs = new List<int[]>();
			if (string.IsNullOrWhiteSpace(value))
			{
				xrHCEcTLJ7U("SingleStirrupPairString");
				return;
			}
			string[] array = value.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('-');
				int result3;
				if (array2.Length == 2 && int.TryParse(array2[0].Trim(), out var result) && int.TryParse(array2[1].Trim(), out var result2))
				{
					if (result > 0 && result2 > 0)
					{
						SingleStirrupPairs.Add(new int[2]
						{
							result - 1,
							result2 - 1
						});
					}
				}
				else if (array2.Length == 1 && int.TryParse(array2[0].Trim(), out result3) && result3 > 0)
				{
					SingleStirrupPairs.Add(new int[2]
					{
						result3 - 1,
						result3 - 1
					});
				}
			}
			xrHCEcTLJ7U("SingleStirrupPairString");
		}
	}

	public string SingleStirrupHook
	{
		get
		{
			return vE8CoFMM5Oi;
		}
		set
		{
			vE8CoFMM5Oi = value;
			xrHCEcTLJ7U("SingleStirrupHook");
		}
	}

	public bool HasSingleLegStirrup
	{
		get
		{
			return gRTCoY7hPPR;
		}
		set
		{
			gRTCoY7hPPR = value;
			xrHCEcTLJ7U("HasSingleLegStirrup");
		}
	}

	public bool UseClosedStirrup
	{
		get
		{
			return hp6Codfyu9G;
		}
		set
		{
			hp6Codfyu9G = value;
			xrHCEcTLJ7U("UseClosedStirrup");
		}
	}

	public int Cover
	{
		get
		{
			return UZMCopv10IQ;
		}
		set
		{
			UZMCopv10IQ = value;
			xrHCEcTLJ7U("Cover");
		}
	}

	public double RoundingStepMM
	{
		get
		{
			return JqOCotgKOH6;
		}
		set
		{
			JqOCotgKOH6 = Math.Max(1.0, value);
			xrHCEcTLJ7U("RoundingStepMM");
		}
	}

	public double MainBottomOffsetMM
	{
		get
		{
			return yLGCozG7v27;
		}
		set
		{
			yLGCozG7v27 = Math.Max(0.0, value);
			xrHCEcTLJ7U("MainBottomOffsetMM");
		}
	}

	public double ExtraBottomOffsetMM
	{
		get
		{
			return OF7CkVomGTS;
		}
		set
		{
			OF7CkVomGTS = Math.Max(0.0, value);
			xrHCEcTLJ7U("ExtraBottomOffsetMM");
		}
	}

	public double TopZoneRatio
	{
		get
		{
			return EMgCknauT3u;
		}
		set
		{
			EMgCknauT3u = value;
			xrHCEcTLJ7U("TopZoneRatio");
		}
	}

	public double BottomZoneRatio
	{
		get
		{
			return YylCksys2GI;
		}
		set
		{
			YylCksys2GI = value;
			xrHCEcTLJ7U("BottomZoneRatio");
		}
	}

	public double AnchorageTopFactor
	{
		get
		{
			return KS1CkHR1sEC;
		}
		set
		{
			KS1CkHR1sEC = value;
			xrHCEcTLJ7U("AnchorageTopFactor");
		}
	}

	public double AnchorageBottomFactor
	{
		get
		{
			return CYNCkUmGoVr;
		}
		set
		{
			CYNCkUmGoVr = value;
			xrHCEcTLJ7U("AnchorageBottomFactor");
		}
	}

	public double AnchorageTopLength
	{
		get
		{
			return GwiCkL3kAiM;
		}
		set
		{
			GwiCkL3kAiM = value;
			xrHCEcTLJ7U("AnchorageTopLength");
		}
	}

	public double AnchorageBottomLength
	{
		get
		{
			return Pe2CkCA9LFO;
		}
		set
		{
			Pe2CkCA9LFO = value;
			xrHCEcTLJ7U("AnchorageBottomLength");
		}
	}

	public bool HasManualAxis
	{
		[CompilerGenerated]
		get
		{
			return HUhCkiGujHa;
		}
		[CompilerGenerated]
		set
		{
			HUhCkiGujHa = value;
		}
	}

	public XYZ ManualAxisStart
	{
		[CompilerGenerated]
		get
		{
			return btMCkeBqSsV;
		}
		[CompilerGenerated]
		set
		{
			btMCkeBqSsV = value;
		}
	}

	public XYZ ManualAxisEnd
	{
		[CompilerGenerated]
		get
		{
			return PEBCklL7V8v;
		}
		[CompilerGenerated]
		set
		{
			PEBCklL7V8v = value;
		}
	}

	public string TagParamName
	{
		get
		{
			return ufXCkMoQGIu;
		}
		set
		{
			ufXCkMoQGIu = value;
			xrHCEcTLJ7U("TagParamName");
		}
	}

	public string TagSpreadingLow
	{
		get
		{
			return NGSCk92BAY8;
		}
		set
		{
			NGSCk92BAY8 = value;
			xrHCEcTLJ7U("TagSpreadingLow");
		}
	}

	public string TagSpreadingHigh
	{
		get
		{
			return Ex7Ckx88hdU;
		}
		set
		{
			Ex7Ckx88hdU = value;
			xrHCEcTLJ7U("TagSpreadingHigh");
		}
	}

	public string TagMainBottom
	{
		get
		{
			return QxGCkmMM9Ss;
		}
		set
		{
			QxGCkmMM9Ss = value;
			xrHCEcTLJ7U("TagMainBottom");
		}
	}

	public string TagMainTop
	{
		get
		{
			return gCtCkjl55RJ;
		}
		set
		{
			gCtCkjl55RJ = value;
			xrHCEcTLJ7U("TagMainTop");
		}
	}

	public string TagMainStirrup
	{
		get
		{
			return Hq1CkNVdCC0;
		}
		set
		{
			Hq1CkNVdCC0 = value;
			xrHCEcTLJ7U("TagMainStirrup");
		}
	}

	public string TagMainStirrupDense
	{
		get
		{
			return f98CkcCUuCw;
		}
		set
		{
			f98CkcCUuCw = value;
			xrHCEcTLJ7U("TagMainStirrupDense");
		}
	}

	public string TagMainStirrupSpan
	{
		get
		{
			return y0CCkTvxPhB;
		}
		set
		{
			y0CCkTvxPhB = value;
			xrHCEcTLJ7U("TagMainStirrupSpan");
		}
	}

	public string TagSideBar
	{
		get
		{
			return c9ACk3vfsVE;
		}
		set
		{
			c9ACk3vfsVE = value;
			xrHCEcTLJ7U("TagSideBar");
		}
	}

	public string TagSideTie
	{
		get
		{
			return puQCkZpVRuK;
		}
		set
		{
			puQCkZpVRuK = value;
			xrHCEcTLJ7U("TagSideTie");
		}
	}

	public string TagSingleLegStirrup
	{
		get
		{
			return eGtCkPfaQs0;
		}
		set
		{
			eGtCkPfaQs0 = value;
			xrHCEcTLJ7U("TagSingleLegStirrup");
		}
	}

	public string TagSingleLegStirrupDense
	{
		get
		{
			return HxOCkRshoHJ;
		}
		set
		{
			HxOCkRshoHJ = value;
			xrHCEcTLJ7U("TagSingleLegStirrupDense");
		}
	}

	public string TagSingleLegStirrupSpan
	{
		get
		{
			return nZACkJSh6Hj;
		}
		set
		{
			nZACkJSh6Hj = value;
			xrHCEcTLJ7U("TagSingleLegStirrupSpan");
		}
	}

	public string TagClosedStirrup
	{
		get
		{
			return kuYCkD3Sq8k;
		}
		set
		{
			kuYCkD3Sq8k = value;
			xrHCEcTLJ7U("TagClosedStirrup");
		}
	}

	public string TagMainTopExtra
	{
		get
		{
			return VbJCkbc05yY;
		}
		set
		{
			VbJCkbc05yY = value;
			xrHCEcTLJ7U("TagMainTopExtra");
		}
	}

	public string TagMainBottomExtra
	{
		get
		{
			return nAuCkv3twpo;
		}
		set
		{
			nAuCkv3twpo = value;
			xrHCEcTLJ7U("TagMainBottomExtra");
		}
	}

	public string DirectionXText
	{
		get
		{
			return H18CkBrrj1k;
		}
		set
		{
			H18CkBrrj1k = value;
			xrHCEcTLJ7U("DirectionXText");
		}
	}

	public string DirectionYText
	{
		get
		{
			return UohCkGqeQp6;
		}
		set
		{
			UohCkGqeQp6 = value;
			xrHCEcTLJ7U("DirectionYText");
		}
	}

	public string DirectionOtherText
	{
		get
		{
			return C6TCkhIjbpw;
		}
		set
		{
			C6TCkhIjbpw = value;
			xrHCEcTLJ7U("DirectionOtherText");
		}
	}

	public string SelectedDirectionParameter
	{
		get
		{
			return J7qCkw9TCc0;
		}
		set
		{
			J7qCkw9TCc0 = value;
			xrHCEcTLJ7U("SelectedDirectionParameter");
		}
	}

	public List<MongBangStripInstance> EabC4JSU4Nf()
	{
		MongBangStripInstance item = MongBangStripInstance.OJgC4iQDVay(this);
		if (GroupedInstances == null || GroupedInstances.Count == 0)
		{
			return new List<MongBangStripInstance> { item };
		}
		List<MongBangStripInstance> list = new List<MongBangStripInstance>(GroupedInstances.Count);
		list.Add(item);
		for (int i = 1; i < GroupedInstances.Count; i++)
		{
			if (GroupedInstances[i] != null)
			{
				list.Add(GroupedInstances[i]);
			}
		}
		return list;
	}

	public List<long> tuqC4DusyI6()
	{
		List<long> list = new List<long>();
		HashSet<long> hashSet = new HashSet<long>();
		if (HostElementIds != null)
		{
			foreach (long hostElementId in HostElementIds)
			{
				if (hostElementId > 0L && hashSet.Add(hostElementId))
				{
					list.Add(hostElementId);
				}
			}
		}
		if (GroupedInstances != null)
		{
			foreach (MongBangStripInstance groupedInstance in GroupedInstances)
			{
				if (groupedInstance?.HostElementIds == null)
				{
					continue;
				}
				foreach (long hostElementId2 in groupedInstance.HostElementIds)
				{
					if (hostElementId2 > 0L && hashSet.Add(hostElementId2))
					{
						list.Add(hostElementId2);
					}
				}
			}
		}
		return list;
	}

	public bool W6LC4bJXIyg(MongBangStripModel akwrFHC4PUYRcdoe76H6_0)
	{
		if (akwrFHC4PUYRcdoe76H6_0 == null || this == akwrFHC4PUYRcdoe76H6_0)
		{
			return false;
		}
		if (GroupedInstances == null)
		{
			GroupedInstances = new List<MongBangStripInstance>();
		}
		if (GroupedInstances.Count == 0)
		{
			GroupedInstances.Add(MongBangStripInstance.OJgC4iQDVay(this));
		}
		else
		{
			GroupedInstances[0] = MongBangStripInstance.OJgC4iQDVay(this);
		}
		HashSet<long> Y1qRjq9ryPX = new HashSet<long>();
		foreach (MongBangStripInstance groupedInstance in GroupedInstances)
		{
			if (groupedInstance?.HostElementIds == null)
			{
				continue;
			}
			foreach (long hostElementId in groupedInstance.HostElementIds)
			{
				if (hostElementId > 0L)
				{
					Y1qRjq9ryPX.Add(hostElementId);
				}
			}
		}
		List<MongBangStripInstance> list = akwrFHC4PUYRcdoe76H6_0.EabC4JSU4Nf();
		int num = 0;
		bool flag = false;
		List<string> list2 = new List<string>();
		if (!string.IsNullOrWhiteSpace(AxisLabel))
		{
			string[] array = AxisLabel.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				string t = text.Trim();
				if (!string.IsNullOrWhiteSpace(t) && !list2.Any((string a) => string.Equals(a, t, StringComparison.OrdinalIgnoreCase)))
				{
					list2.Add(t);
				}
			}
		}
		foreach (MongBangStripInstance item in list)
		{
			if (item == null || (item.HostElementIds != null && item.HostElementIds.Any((long id) => id > 0L && Y1qRjq9ryPX.Contains(id))))
			{
				continue;
			}
			GroupedInstances.Add(new MongBangStripInstance
			{
				HostElementIds = ((item.HostElementIds != null) ? new List<long>(item.HostElementIds) : new List<long>()),
				StartWorldXMm = item.StartWorldXMm,
				StartWorldYMm = item.StartWorldYMm,
				EndWorldXMm = item.EndWorldXMm,
				EndWorldYMm = item.EndWorldYMm,
				Length = item.Length,
				Width = item.Width,
				BeamWidth = item.BeamWidth,
				B1 = item.B1,
				B2 = item.B2,
				Height = item.Height,
				AxisLabel = (item.AxisLabel ?? string.Empty)
			});
			if (item.HostElementIds != null)
			{
				foreach (long hostElementId2 in item.HostElementIds)
				{
					if (hostElementId2 > 0L)
					{
						Y1qRjq9ryPX.Add(hostElementId2);
					}
				}
			}
			num++;
			if (!(Math.Abs(item.Width - Width) <= 50.0) || Math.Abs(item.Height - TotalHeight) > 50.0 || Math.Abs(item.Length - Length) > 50.0)
			{
				flag = true;
			}
			if (string.IsNullOrWhiteSpace(item.AxisLabel))
			{
				continue;
			}
			string[] array = item.AxisLabel.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text2 in array)
			{
				string t2 = text2.Trim();
				if (!string.IsNullOrWhiteSpace(t2) && !list2.Any((string a) => string.Equals(a, t2, StringComparison.OrdinalIgnoreCase)))
				{
					list2.Add(t2);
				}
			}
		}
		if (num <= 0)
		{
			return false;
		}
		StripCount = Math.Max(GroupedInstances.Count, StripCount + Math.Max(1, akwrFHC4PUYRcdoe76H6_0.StripCount));
		if (list2.Count > 0)
		{
			AxisLabel = string.Join(", ", list2);
		}
		if (flag)
		{
			HasGeometryMismatchWarning = true;
			GeometryMismatchNote = "Lưu ý: Nhóm " + StripMark + " có móng cùng tên nhưng chênh kích thước > 50mm. Vui lòng kiểm tra lại Mark trong Revit.";
		}
		xrHCEcTLJ7U("DisplaySummary");
		return true;
	}

	public void MbOC4vQ27cZ()
	{
		SectionPresets.Clear();
		if (Supports != null)
		{
			for (int i = 0; i < Supports.Count; i++)
			{
				MongBangSupport mongBangSupport = Supports[i];
				string text = (string.IsNullOrEmpty(mongBangSupport.ElementName) ? $"Trục {i + 1}" : mongBangSupport.ElementName);
				SectionPresets.Add(new MongBangSectionLocation
				{
					DisplayName = text + " (Gối)",
					Station = mongBangSupport.Station,
					LocationType = "Support",
					TargetIndex = i
				});
				if (Spans != null && i < Spans.Count)
				{
					MongBangStirrupSpan mongBangStirrupSpan = Spans[i];
					double station = (mongBangStirrupSpan.StartStation + mongBangStirrupSpan.EndStation) / 2.0;
					SectionPresets.Add(new MongBangSectionLocation
					{
						DisplayName = "Giữa " + mongBangStirrupSpan.Name + " (L/2)",
						Station = station,
						LocationType = "Span",
						TargetIndex = i
					});
				}
			}
		}
		if (SectionPresets.Count > 0 && nCtCoXDcukM == null)
		{
			nCtCoXDcukM = SectionPresets[0];
			xrHCEcTLJ7U("SelectedPreset");
			sDxCoQgtBxu = nCtCoXDcukM.Station;
			xrHCEcTLJ7U("SectionStation");
		}
		I4xC4BSMslk();
	}

	public void I4xC4BSMslk()
	{
		MongBangSectionLocation mongBangSectionLocation2 = ((SectionPresets != null) ? SectionPresets.FirstOrDefault((MongBangSectionLocation mongBangSectionLocation_1) => Math.Abs(mongBangSectionLocation_1.Station - SectionStation) <= 150.0) : null);
		if (mongBangSectionLocation2 != null)
		{
			SectionTitle = $"MẶT CẮT: {mongBangSectionLocation2.DisplayName.ToUpper()} (X = {SectionStation:F0} mm)";
		}
		else
		{
			SectionTitle = $"MẶT CẮT TẠI X = {SectionStation:F0} mm";
		}
	}

	public void NgCC4GWmq2R(MongBangStripModel akwrFHC4PUYRcdoe76H6_0)
	{
		if (akwrFHC4PUYRcdoe76H6_0 == null || this == akwrFHC4PUYRcdoe76H6_0)
		{
			return;
		}
		Vt5C4wTH5ak(SpreadingLow, akwrFHC4PUYRcdoe76H6_0.SpreadingLow);
		akwrFHC4PUYRcdoe76H6_0.SpreadingLowHookLength = SpreadingLowHookLength;
		akwrFHC4PUYRcdoe76H6_0.SpreadingLowHasLeftHook = SpreadingLowHasLeftHook;
		akwrFHC4PUYRcdoe76H6_0.SpreadingLowHasRightHook = SpreadingLowHasRightHook;
		Vt5C4wTH5ak(SpreadingHigh, akwrFHC4PUYRcdoe76H6_0.SpreadingHigh);
		Vt5C4wTH5ak(MainBottom, akwrFHC4PUYRcdoe76H6_0.MainBottom);
		Vt5C4wTH5ak(MainBottomLayer2, akwrFHC4PUYRcdoe76H6_0.MainBottomLayer2);
		Vt5C4wTH5ak(MainTop, akwrFHC4PUYRcdoe76H6_0.MainTop);
		Vt5C4wTH5ak(MainTopLayer2, akwrFHC4PUYRcdoe76H6_0.MainTopLayer2);
		Vt5C4wTH5ak(MainStirrup, akwrFHC4PUYRcdoe76H6_0.MainStirrup);
		akwrFHC4PUYRcdoe76H6_0.MainStirrupHook = MainStirrupHook;
		Vt5C4wTH5ak(SideBar, akwrFHC4PUYRcdoe76H6_0.SideBar);
		Vt5C4wTH5ak(SideTie, akwrFHC4PUYRcdoe76H6_0.SideTie);
		akwrFHC4PUYRcdoe76H6_0.SideTieHook = SideTieHook;
		Vt5C4wTH5ak(SingleLegStirrup, akwrFHC4PUYRcdoe76H6_0.SingleLegStirrup);
		akwrFHC4PUYRcdoe76H6_0.SingleStirrupHook = SingleStirrupHook;
		akwrFHC4PUYRcdoe76H6_0.HasSideConstruction = HasSideConstruction;
		akwrFHC4PUYRcdoe76H6_0.HasSingleLegStirrup = HasSingleLegStirrup;
		akwrFHC4PUYRcdoe76H6_0.UseClosedStirrup = UseClosedStirrup;
		akwrFHC4PUYRcdoe76H6_0.SingleStirrupPairs = new List<int[]>();
		if (SingleStirrupPairs != null)
		{
			foreach (int[] singleStirrupPair in SingleStirrupPairs)
			{
				if (singleStirrupPair != null && singleStirrupPair.Length >= 2)
				{
					akwrFHC4PUYRcdoe76H6_0.SingleStirrupPairs.Add(new int[2]
					{
						singleStirrupPair[0],
						singleStirrupPair[1]
					});
				}
			}
		}
		akwrFHC4PUYRcdoe76H6_0.ljRCoA7RsXT = ljRCoA7RsXT;
		akwrFHC4PUYRcdoe76H6_0.xrHCEcTLJ7U("SingleStirrupPairString");
		akwrFHC4PUYRcdoe76H6_0.Cover = Cover;
		akwrFHC4PUYRcdoe76H6_0.RoundingStepMM = RoundingStepMM;
		akwrFHC4PUYRcdoe76H6_0.MainBottomOffsetMM = MainBottomOffsetMM;
		akwrFHC4PUYRcdoe76H6_0.ExtraBottomOffsetMM = ExtraBottomOffsetMM;
		akwrFHC4PUYRcdoe76H6_0.TopZoneRatio = TopZoneRatio;
		akwrFHC4PUYRcdoe76H6_0.BottomZoneRatio = BottomZoneRatio;
		akwrFHC4PUYRcdoe76H6_0.AnchorageTopFactor = AnchorageTopFactor;
		akwrFHC4PUYRcdoe76H6_0.AnchorageBottomFactor = AnchorageBottomFactor;
		akwrFHC4PUYRcdoe76H6_0.AnchorageTopLength = AnchorageTopLength;
		akwrFHC4PUYRcdoe76H6_0.AnchorageBottomLength = AnchorageBottomLength;
		akwrFHC4PUYRcdoe76H6_0.TagParamName = TagParamName;
		akwrFHC4PUYRcdoe76H6_0.TagSpreadingLow = TagSpreadingLow;
		akwrFHC4PUYRcdoe76H6_0.TagSpreadingHigh = TagSpreadingHigh;
		akwrFHC4PUYRcdoe76H6_0.TagMainBottom = TagMainBottom;
		akwrFHC4PUYRcdoe76H6_0.TagMainTop = TagMainTop;
		akwrFHC4PUYRcdoe76H6_0.TagMainStirrup = TagMainStirrup;
		akwrFHC4PUYRcdoe76H6_0.TagMainStirrupDense = TagMainStirrupDense;
		akwrFHC4PUYRcdoe76H6_0.TagMainStirrupSpan = TagMainStirrupSpan;
		akwrFHC4PUYRcdoe76H6_0.TagSideBar = TagSideBar;
		akwrFHC4PUYRcdoe76H6_0.TagSideTie = TagSideTie;
		akwrFHC4PUYRcdoe76H6_0.TagSingleLegStirrup = TagSingleLegStirrup;
		akwrFHC4PUYRcdoe76H6_0.TagSingleLegStirrupDense = TagSingleLegStirrupDense;
		akwrFHC4PUYRcdoe76H6_0.TagSingleLegStirrupSpan = TagSingleLegStirrupSpan;
		akwrFHC4PUYRcdoe76H6_0.TagClosedStirrup = TagClosedStirrup;
		akwrFHC4PUYRcdoe76H6_0.TagMainTopExtra = TagMainTopExtra;
		akwrFHC4PUYRcdoe76H6_0.TagMainBottomExtra = TagMainBottomExtra;
		akwrFHC4PUYRcdoe76H6_0.DirectionXText = DirectionXText;
		akwrFHC4PUYRcdoe76H6_0.DirectionYText = DirectionYText;
		akwrFHC4PUYRcdoe76H6_0.DirectionOtherText = DirectionOtherText;
		akwrFHC4PUYRcdoe76H6_0.SelectedDirectionParameter = SelectedDirectionParameter;
		akwrFHC4PUYRcdoe76H6_0.ConcreteGrade = ConcreteGrade;
		akwrFHC4PUYRcdoe76H6_0.MainSteelGrade = MainSteelGrade;
		akwrFHC4PUYRcdoe76H6_0.StirrupSteelGrade = StirrupSteelGrade;
		akwrFHC4PUYRcdoe76H6_0.LeanConcreteThickMm = LeanConcreteThickMm;
		akwrFHC4PUYRcdoe76H6_0.LeanConcreteOffsetMm = LeanConcreteOffsetMm;
		akwrFHC4PUYRcdoe76H6_0.ShowLeanConcrete = ShowLeanConcrete;
		if (!akwrFHC4PUYRcdoe76H6_0.HasTopElevation && HasTopElevation)
		{
			akwrFHC4PUYRcdoe76H6_0.TopElevationMm = TopElevationMm;
		}
		akwrFHC4PUYRcdoe76H6_0.ShowMcd = ShowMcd;
		akwrFHC4PUYRcdoe76H6_0.ShowMcn = ShowMcn;
		akwrFHC4PUYRcdoe76H6_0.ShowAnnotations = ShowAnnotations;
		akwrFHC4PUYRcdoe76H6_0.ShowSchedule = ShowSchedule;
		akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock = ShowTitleBlock;
		akwrFHC4PUYRcdoe76H6_0.ShowExplodedBars = ShowExplodedBars;
		akwrFHC4PUYRcdoe76H6_0.ShowLinkArrows = ShowLinkArrows;
		akwrFHC4PUYRcdoe76H6_0.SectionCutMode = SectionCutMode;
		akwrFHC4PUYRcdoe76H6_0.McdScale = McdScale;
		akwrFHC4PUYRcdoe76H6_0.McnScale = McnScale;
		if (akwrFHC4PUYRcdoe76H6_0.Spans != null && akwrFHC4PUYRcdoe76H6_0.Spans.Count > 0)
		{
			for (int i = 0; i < akwrFHC4PUYRcdoe76H6_0.Spans.Count; i++)
			{
				MongBangStirrupSpan sr7Rj4v5OtN = akwrFHC4PUYRcdoe76H6_0.Spans[i];
				MongBangStirrupSpan mongBangStirrupSpan = null;
				if (Spans != null && Spans.Count > 0)
				{
					mongBangStirrupSpan = Spans.FirstOrDefault((MongBangStirrupSpan s) => s.Index == sr7Rj4v5OtN.Index) ?? Spans[Math.Min(i, Spans.Count - 1)];
				}
				if (mongBangStirrupSpan != null)
				{
					sr7Rj4v5OtN.Diameter = mongBangStirrupSpan.Diameter;
					sr7Rj4v5OtN.LayoutType = ((sr7Rj4v5OtN.Length >= 1000.0) ? mongBangStirrupSpan.LayoutType : "Rải đều");
					sr7Rj4v5OtN.Spacing = mongBangStirrupSpan.Spacing;
					sr7Rj4v5OtN.SpacingDense = mongBangStirrupSpan.SpacingDense;
				}
				else
				{
					sr7Rj4v5OtN.Diameter = MainStirrup.Diameter;
					sr7Rj4v5OtN.Spacing = MainStirrup.Spacing;
				}
			}
		}
		akwrFHC4PUYRcdoe76H6_0.IsMainTopExtraEnabled = IsMainTopExtraEnabled;
		akwrFHC4PUYRcdoe76H6_0.MainTopExtraList.Clear();
		if (IsMainTopExtraEnabled && akwrFHC4PUYRcdoe76H6_0.Spans != null && akwrFHC4PUYRcdoe76H6_0.Spans.Count > 0)
		{
			MongBangExtraRebar tdvGTmCE4s93oJLUNXU6 = ((MainTopExtraList == null || MainTopExtraList.Count <= 0) ? null : MainTopExtraList[0]);
			for (int num = 0; num < akwrFHC4PUYRcdoe76H6_0.Spans.Count; num++)
			{
				MongBangStirrupSpan bcMRjkwiw05 = akwrFHC4PUYRcdoe76H6_0.Spans[num];
				MongBangExtraRebar tdvGTmCE4s93oJLUNXU7 = null;
				if (MainTopExtraList != null && MainTopExtraList.Count > 0)
				{
					tdvGTmCE4s93oJLUNXU7 = MainTopExtraList.FirstOrDefault((MongBangExtraRebar x) => string.Equals(x.LocationName, bcMRjkwiw05.Name, StringComparison.OrdinalIgnoreCase));
					if (tdvGTmCE4s93oJLUNXU7 == null && num < MainTopExtraList.Count)
					{
						tdvGTmCE4s93oJLUNXU7 = MainTopExtraList[num];
					}
				}
				if (tdvGTmCE4s93oJLUNXU7 == null || !tdvGTmCE4s93oJLUNXU7.IsValid)
				{
					if (tdvGTmCE4s93oJLUNXU6 != null && tdvGTmCE4s93oJLUNXU6.IsValid && bcMRjkwiw05.Length >= 2000.0)
					{
						akwrFHC4PUYRcdoe76H6_0.MainTopExtraList.Add(new MongBangExtraRebar
						{
							LocationName = bcMRjkwiw05.Name,
							Diameter = tdvGTmCE4s93oJLUNXU6.Diameter,
							Quantity = tdvGTmCE4s93oJLUNXU6.Quantity,
							LeftOffset = null,
							RightOffset = null
						});
					}
				}
				else
				{
					akwrFHC4PUYRcdoe76H6_0.MainTopExtraList.Add(new MongBangExtraRebar
					{
						LocationName = bcMRjkwiw05.Name,
						Diameter = tdvGTmCE4s93oJLUNXU7.Diameter,
						Quantity = tdvGTmCE4s93oJLUNXU7.Quantity,
						LeftOffset = tdvGTmCE4s93oJLUNXU7.LeftOffset,
						RightOffset = tdvGTmCE4s93oJLUNXU7.RightOffset
					});
				}
			}
		}
		akwrFHC4PUYRcdoe76H6_0.IsMainBottomExtraEnabled = IsMainBottomExtraEnabled;
		akwrFHC4PUYRcdoe76H6_0.MainBottomExtraList.Clear();
		if (IsMainBottomExtraEnabled && akwrFHC4PUYRcdoe76H6_0.Supports != null && akwrFHC4PUYRcdoe76H6_0.Supports.Count > 0)
		{
			List<MongBangSupport> list = akwrFHC4PUYRcdoe76H6_0.Supports.Where((MongBangSupport s) => s?.IsActive ?? false).ToList();
			if (list.Count == 0)
			{
				list = akwrFHC4PUYRcdoe76H6_0.Supports.Where((MongBangSupport s) => s != null).ToList();
			}
			MongBangExtraRebar tdvGTmCE4s93oJLUNXU8 = ((MainBottomExtraList != null && MainBottomExtraList.Count > 0) ? MainBottomExtraList[0] : null);
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				string FtERjF7V6q1 = $"Trục {num2 + 1}";
				MongBangExtraRebar tdvGTmCE4s93oJLUNXU9 = null;
				if (MainBottomExtraList != null && MainBottomExtraList.Count > 0)
				{
					tdvGTmCE4s93oJLUNXU9 = MainBottomExtraList.FirstOrDefault((MongBangExtraRebar x) => string.Equals(x.LocationName, FtERjF7V6q1, StringComparison.OrdinalIgnoreCase));
					if (tdvGTmCE4s93oJLUNXU9 == null && num2 < MainBottomExtraList.Count)
					{
						tdvGTmCE4s93oJLUNXU9 = MainBottomExtraList[num2];
					}
					if (tdvGTmCE4s93oJLUNXU9 == null)
					{
						tdvGTmCE4s93oJLUNXU9 = tdvGTmCE4s93oJLUNXU8;
					}
				}
				if (tdvGTmCE4s93oJLUNXU9 != null && tdvGTmCE4s93oJLUNXU9.IsValid)
				{
					bool flag = MainBottomExtraList != null && num2 < MainBottomExtraList.Count && tdvGTmCE4s93oJLUNXU9 == MainBottomExtraList[num2];
					akwrFHC4PUYRcdoe76H6_0.MainBottomExtraList.Add(new MongBangExtraRebar
					{
						LocationName = FtERjF7V6q1,
						Diameter = tdvGTmCE4s93oJLUNXU9.Diameter,
						Quantity = tdvGTmCE4s93oJLUNXU9.Quantity,
						LeftOffset = (flag ? tdvGTmCE4s93oJLUNXU9.LeftOffset : ((double?)null)),
						RightOffset = (flag ? tdvGTmCE4s93oJLUNXU9.RightOffset : ((double?)null))
					});
				}
			}
		}
		if (akwrFHC4PUYRcdoe76H6_0.Status == MongBangStripStatus.Unconfigured)
		{
			akwrFHC4PUYRcdoe76H6_0.Status = MongBangStripStatus.Configured2D;
		}
		akwrFHC4PUYRcdoe76H6_0.xrHCEcTLJ7U("DisplaySummary");
	}

	public void wSrC4h2PFcr(MongBangStripModel akwrFHC4PUYRcdoe76H6_0)
	{
		NgCC4GWmq2R(akwrFHC4PUYRcdoe76H6_0);
	}

	private static void Vt5C4wTH5ak(MongBangRebarItem mongBangRebarItem_10, MongBangRebarItem mongBangRebarItem_11)
	{
		if (mongBangRebarItem_10 != null && mongBangRebarItem_11 != null)
		{
			mongBangRebarItem_11.IsEnabled = mongBangRebarItem_10.IsEnabled;
			mongBangRebarItem_11.Diameter = mongBangRebarItem_10.Diameter;
			mongBangRebarItem_11.Quantity = mongBangRebarItem_10.Quantity;
			mongBangRebarItem_11.Spacing = mongBangRebarItem_10.Spacing;
		}
	}

	[CompilerGenerated]
	private bool lGZC4Q0X0kC(MongBangSectionLocation mongBangSectionLocation_1)
	{
		return Math.Abs(mongBangSectionLocation_1.Station - SectionStation) <= 150.0;
	}

	internal static bool eI0802wpfp26Fnovisye()
	{
		return silTGxwp27hyGVslDQKk == null;
	}
}
