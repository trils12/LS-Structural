using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Xml.Serialization;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

using Parameter = Autodesk.Revit.DB.Parameter;

public class TinhCotTCVNViewModel : INotifyPropertyChanged
{
	private EtabsTableView y11mPdN7XdN;

	private string vahmPpD9o0u = "Chua ket noi";

	private EtabsColumnConnector xidmPt0YWBo;

	private bool gn0mPzCIGdT;

	private List<EtabsColumnForce> NcxmRVSD15D = new List<EtabsColumnForce>();

	private double DeWmRnn472l = 500.0;

	private double bV5mRsd6ZIt = 220.0;

	private double neOmRHLRgHO = 30.0;

	private double TkemRUoptlB = 20.0;

	private int CUemRLJTmJM = 3;

	private int MATmRCKFouW = 4;

	private ConcreteGrade YXUmRiexul7 = ConcreteGrade.B20;

	private RebarGrade shTmReZZKkG = RebarGrade.CB400V;

	private RebarGrade aR5mRlrp1ao;

	private double crGmRMnF0H4 = 0.85;

	private bool z3cmR9MeNBJ;

	private double j1EmRxYwJ8e = 2.0;

	private double Vv9mRmgqpCk = 1.1;

	private ColumnDisplayThemeSettings xLpmRjlLmRE;

	private ColumnThemePalette ydYmRN02MC5;

	private bool oGdmRcCdFuX = true;

	private bool RhkmRT7kdQS = true;

	private double ruXmR3iXeQZ = 3700.0;

	private double B3SmRZsr0HM = 0.8;

	private double S1xmRPrlTuU = 0.8;

	private double zQlmRRkUxvX = 700.0;

	private double Il2mRJ0IyXU = 400.0;

	private double nsHmRDckxC3 = 300.0;

	private double hv0mRb4uRYX = 100.0;

	private string NGvmRvXFdrq = "San sang";

	private int a5gmRBv5LZ5;

	private int wQxmRGgCu0q;

	private double X7hmRhSff67;

	private string kSgmRwpdPRW = "";

	private bool FqomRQy74gZ;

	private readonly Document zHpmR6XyINT;

	private readonly ColumnDesignApplyHandler tkbmRrL2JZs;

	private readonly ExternalEvent uyWmRXkkuyT;

	[CompilerGenerated]
	private Action IoymR05w0Pv;

	[CompilerGenerated]
	private Action kW6mR2yvnYC;

	[CompilerGenerated]
	private readonly ObservableCollection<string> WQ5mRfT36aW = new ObservableCollection<string> { "Đen (Black)", "Đỏ (Red)", "Xanh lam (Blue)", "Tím (Magenta)" };

	private string QMimRIsB5KB = "Xanh lam (Blue)";

	private double IElmRynfAbs = 1.6;

	private double CNVmRSUjcdo = 300.0;

	private bool LykmRWtSYvA;

	private bool kTLmR8QZF19 = true;

	private bool MUfmR5kY5Eg = true;

	private bool slKmRuhZSVe = true;

	private bool PTPmR1hOrFQ;

	private string E5kmR7dmPIi;

	private bool Es0mROYghBe;

	private List<ColumnCheckResult> ttGmRqayxhm = new List<ColumnCheckResult>();

	private Dictionary<string, (int, int, double)> E8cmRg1DoCk = new Dictionary<string, (int, int, double)>();

	private string VlFmRacxSj1;

	private bool Gs1mRKIY3er;

	private string zQ2mRERCh3T;

	[CompilerGenerated]
	private readonly ObservableCollection<ColumnCheckResult> LVRmR4KD2Ik = new ObservableCollection<ColumnCheckResult>();

	private ColumnCheckResult pbhmRonUWVD;

	[CompilerGenerated]
	private Action FjlmRkXCWKG;

	private bool Y8KmRAahhPr = true;

	private bool d9gmRFJgUpg;

	private bool DhCmRYQJxlS = true;

	private double Oi5mRdP2JKt = 15.0;

	private bool HabmRpLBNBO = true;

	private bool TrmmRt6fKSE = true;

	private bool YlumRzv7eM6 = true;

	private bool rttmJVZu2ej = true;

	private bool MaYmJnQg7ZL;

	private bool XB0mJsHXxXN = true;

	private bool v9NmJHYQTkV = true;

	private List<ColumnPlanItem> OBpmJUfre4t = new List<ColumnPlanItem>();

	private ObservableCollection<string> yrKmJL4kvYy = new ObservableCollection<string>();

	private List<double> pnqmJCTlmSa = new List<double>();

	private List<double> lMMmJipFdIV = new List<double>();

	private List<string> YXSmJeFMVYj = new List<string>();

	private List<string> qxgmJlZGVZK = new List<string>();

	private bool Cr5mJMEoFRk;

	private EtabsExportData vpbmJ9QkDJ3;

	private bool G7amJx6bFDX = true;

	private bool ShVmJmrI98L = true;

	private bool B9vmJj6Km7S = true;

	private bool PfPmJN8uXG1 = true;

	private ColorMode3D vkYmJcRjr2t;

	private string Ha5mJT3lHmd = "GC";

	private bool CUCmJ3CQ4WO;

	private bool cv3mJZnD5ag;

	private bool wRfmJPewIKk = true;

	private bool UmfmJR9my1I = true;

	private bool d8GmJJlcaPl = true;

	private bool Fg8mJDZXFiJ = true;

	private bool Au8mJbpHSrN;

	private ColumnCheckResult rMKmJvl8Ugs;

	private string iRRmJBOauOi;

	private ColumnCheckResult qPtmJGpji5j;

	private ObservableCollection<ColumnGridLine> T4RmJhy6vJC = new ObservableCollection<ColumnGridLine>();

	private ObservableCollection<ColumnGridLine> ReUmJwLlpeb = new ObservableCollection<ColumnGridLine>();

	private string To7mJQAUcuK;

	private string EwVmJ6Vm80y;

	private double e9VmJrBuXdh;

	private XYZ y0JmJXHMcec;

	private XYZ CqOmJ0w4rjm;

	private double IkTmJ2n7sQC;

	private double fxomJfHa5Bv;

	private double kMpmJIwDve4;

	private double EFlmJyQPRx8;

	private double j6NmJSn0oGG;

	private double wgGmJWfXhIT;

	private double AYnmJ8oDIr0;

	private int WmCmJ5TZ4vE;

	private int p6AmJujsIUm;

	[CompilerGenerated]
	private readonly ObservableCollection<FrameSectionAssignment> GDdmJ1Oobbg;

	[CompilerGenerated]
	private readonly ObservableCollection<RectFrameSection> sAqmJ7ZDiI4;

	[CompilerGenerated]
	private readonly ObservableCollection<EtabsColumnForce> inZmJOQxgSH;

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> smcmJqwIgUl;

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> oJ3mJgf2clf;

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> NpQmJadtU6S;

	private string soZmJKRIP1H = "";

	private string Xi6mJESi7wy = "";

	[CompilerGenerated]
	private readonly ObservableCollection<string> qwXmJ45Xwbe = new ObservableCollection<string>();

	[CompilerGenerated]
	private Action HNqmJoPVsyg;

	[CompilerGenerated]
	private Action vc0mJkRTGUO;

	[CompilerGenerated]
	private Action PvomJAruTiM;

	[CompilerGenerated]
	private Action yBimJFLsBbI;

	[CompilerGenerated]
	private Func<Dictionary<string, string>> ulemJYx6m2y;

	[CompilerGenerated]
	private Func<Window> FJsmJdLMyS0;

	private double fnamJpih5en = 3.0;

	[CompilerGenerated]
	private readonly ObservableCollection<ColumnCheckResult> mWemJtPJUT3;

	[CompilerGenerated]
	private List<InteractionCurvePoint> hpHmJzO5fYT;

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> oEumDVRMpUv = new ObservableCollection<FilterOptionItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> uUsmDnlduvA = new ObservableCollection<FilterOptionItem>();

	private bool KfhmDsOG6Tu;

	private bool xCdmDHDxeQt;

	private ColumnCheckResult RtPmDUUOktd;

	private bool LICmDLf3xUt;

	private ColumnCheckResult zOJmDCMKiq5;

	private string swkmDiT7rEx = "";

	private string mEMmDeRtjjY;

	[CompilerGenerated]
	private readonly ObservableCollection<StoryMapItem> UxZmDlFR6wZ = new ObservableCollection<StoryMapItem>();

	[CompilerGenerated]
	private readonly ICommand dC6mDMltTtN;

	[CompilerGenerated]
	private readonly ICommand UGJmD9pA1DR;

	[CompilerGenerated]
	private readonly ICommand GYDmDxJbG8X;

	[CompilerGenerated]
	private readonly ICommand cGQmDmln8md;

	private string cy3mDjbdCed;

	[CompilerGenerated]
	private readonly ObservableCollection<ColumnCheckResult> bmEmDNUZPCn = new ObservableCollection<ColumnCheckResult>();

	[CompilerGenerated]
	private Action QeQmDcNjGPU;

	[CompilerGenerated]
	private readonly ObservableCollection<ColumnGridLine> IMWmDTqeMWv = new ObservableCollection<ColumnGridLine>();

	private ColumnGridLine AWimD3BoQSR;

	[CompilerGenerated]
	private Action DcgmDZcgWMO;

	private bool zpDmDP1oJZg = true;

	private bool renmDRMQbPl = true;

	private bool Bo2mDJZBuEb = true;

	private bool BCImDDYRvyY;

	private bool A2HmDbwhX0s = true;

	[CompilerGenerated]
	private readonly ICommand Ys3mDv5ETs4;

	[CompilerGenerated]
	private readonly ICommand AgUmDBURTGm;

	private string oTbmDGmj3ZH = "<Tất cả>";

	[CompilerGenerated]
	private readonly ICommand VYHmDhcNX0T;

	[CompilerGenerated]
	private readonly ICommand t0AmDwcbEIi;

	[CompilerGenerated]
	private readonly ICommand K7RmDQKUeOf;

	[CompilerGenerated]
	private readonly ICommand HrHmD6LwCcx;

	[CompilerGenerated]
	private readonly ICommand xsKmDrNBSv6;

	[CompilerGenerated]
	private readonly ICommand AG5mDXd7AJ8;

	[CompilerGenerated]
	private readonly ICommand RaRmD0axfF6;

	[CompilerGenerated]
	private readonly ICommand xDNmD2WVUQp;

	[CompilerGenerated]
	private readonly ICommand BJRmDf0RAXU;

	[CompilerGenerated]
	private readonly ICommand VkKmDI0quB1;

	[CompilerGenerated]
	private readonly ICommand XAamDyqbmIJ;

	[CompilerGenerated]
	private readonly ICommand RD7mDSZjg4b;

	[CompilerGenerated]
	private readonly ICommand RYOmDWBOfir;

	[CompilerGenerated]
	private readonly ICommand auxmD8URWIr;

	[CompilerGenerated]
	private readonly ICommand pKdmD5wTyXR;

	[CompilerGenerated]
	private readonly ICommand v4dmDunt39O;

	[CompilerGenerated]
	private readonly ICommand QimmD1Gys86;

	[CompilerGenerated]
	private readonly ICommand zXRmD7DW0Zx;

	[CompilerGenerated]
	private readonly ICommand ic5mDO3tkuD;

	[CompilerGenerated]
	private readonly ICommand dV7mDq2k459;

	[CompilerGenerated]
	private readonly ICommand TIxmDgmeear;

	[CompilerGenerated]
	private readonly ICommand y24mDacZ7EJ;

	[CompilerGenerated]
	private readonly ICommand ch1mDKZIQAt;

	[CompilerGenerated]
	private readonly ICommand MrKmDEL9v77;

	[CompilerGenerated]
	private readonly ICommand EGTmD44cJCT;

	[CompilerGenerated]
	private readonly ICommand LVvmDowAGi0;

	[CompilerGenerated]
	private readonly ICommand balmDkc216f;

	[CompilerGenerated]
	private readonly ICommand fi0mDAi9IXq;

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> t2jmDFKGTSn;

	[CompilerGenerated]
	private readonly ObservableCollection<EdgeBarLimit> MODmDYA6Ply;

	[CompilerGenerated]
	private ObservableCollection<FilterOptionItem> A7WmDdGZY71 = new ObservableCollection<FilterOptionItem>();

	[CompilerGenerated]
	private ObservableCollection<StirrupSpacingOption> sWhmDpdVq9X = new ObservableCollection<StirrupSpacingOption>();

	[CompilerGenerated]
	private readonly ICommand LCdmDtNRsw3;

	[CompilerGenerated]
	private readonly ICommand K6rmDzmEmu1;

	[CompilerGenerated]
	private readonly ICommand CMFmbVlhgA7;

	[CompilerGenerated]
	private readonly ICommand uKnmbn3bLtl;

	[CompilerGenerated]
	private readonly ICommand V26mbsaCpIY;

	[CompilerGenerated]
	private readonly ICommand l1MmbHFJhBP;

	[CompilerGenerated]
	private readonly ICommand WDFmbUbj3G9;

	[CompilerGenerated]
	private readonly ICommand lAtmbLbmmxI;

	[CompilerGenerated]
	private readonly ICommand FwXmbCPZuaI;

	[CompilerGenerated]
	private readonly ICommand kTdmbiDYPD3;

	[CompilerGenerated]
	private readonly ICommand mdlmbekqdVU;

	[CompilerGenerated]
	private readonly ICommand jp7mblLQk1y;

	[CompilerGenerated]
	private readonly ICommand ceTmbMFNIY8;

	[CompilerGenerated]
	private readonly ICommand t1Nmb9kpd7x;

	[CompilerGenerated]
	private readonly ICommand QdJmbxsb9AS;

	private bool WwVmbm9OD4u;

	private static readonly int[] LQPmbjAUOm1;

	private static object uRLrQQ6bmGhBMC58i26J;

	public Action RequestHideUI
	{
		[CompilerGenerated]
		get
		{
			return IoymR05w0Pv;
		}
		[CompilerGenerated]
		set
		{
			IoymR05w0Pv = value;
		}
	}

	public Action RequestShowUI
	{
		[CompilerGenerated]
		get
		{
			return kW6mR2yvnYC;
		}
		[CompilerGenerated]
		set
		{
			kW6mR2yvnYC = value;
		}
	}

	public ObservableCollection<string> TextColors
	{
		[CompilerGenerated]
		get
		{
			return WQ5mRfT36aW;
		}
	}

	public string SelectedTextColor
	{
		get
		{
			return QMimRIsB5KB;
		}
		set
		{
			QMimRIsB5KB = value;
			Ub0mP8ElPlO("SelectedTextColor");
		}
	}

	public double TextHeightMm
	{
		get
		{
			return IElmRynfAbs;
		}
		set
		{
			IElmRynfAbs = value;
			Ub0mP8ElPlO("TextHeightMm");
		}
	}

	public double TextOffsetMm
	{
		get
		{
			return CNVmRSUjcdo;
		}
		set
		{
			CNVmRSUjcdo = value;
			Ub0mP8ElPlO("TextOffsetMm");
		}
	}

	public bool UseManualPick
	{
		get
		{
			return LykmRWtSYvA;
		}
		set
		{
			LykmRWtSYvA = value;
			Ub0mP8ElPlO("UseManualPick");
		}
	}

	public bool ShowTotalRebar
	{
		get
		{
			return kTLmR8QZF19;
		}
		set
		{
			kTLmR8QZF19 = value;
			Ub0mP8ElPlO("ShowTotalRebar");
		}
	}

	public bool ShowSteelRatio
	{
		get
		{
			return MUfmR5kY5Eg;
		}
		set
		{
			MUfmR5kY5Eg = value;
			Ub0mP8ElPlO("ShowSteelRatio");
		}
	}

	public bool ShowLabel
	{
		get
		{
			return slKmRuhZSVe;
		}
		set
		{
			slKmRuhZSVe = value;
			Ub0mP8ElPlO("ShowLabel");
		}
	}

	public bool ShowUniqueName
	{
		get
		{
			return PTPmR1hOrFQ;
		}
		set
		{
			PTPmR1hOrFQ = value;
			Ub0mP8ElPlO("ShowUniqueName");
		}
	}

	public string SelectedStoryToDraw
	{
		get
		{
			return E5kmR7dmPIi;
		}
		set
		{
			E5kmR7dmPIi = value;
			Ub0mP8ElPlO("SelectedStoryToDraw");
		}
	}

	public IReadOnlyList<ColumnCheckResult> AllCheckResults => ttGmRqayxhm;

	public IReadOnlyList<EtabsColumnForce> AllForces => NcxmRVSD15D;

	public bool ShowPlanDetailPanel
	{
		get
		{
			return Gs1mRKIY3er;
		}
		set
		{
			Gs1mRKIY3er = value;
			Ub0mP8ElPlO("ShowPlanDetailPanel");
		}
	}

	public string SelectedColumnLabel
	{
		get
		{
			return zQ2mRERCh3T;
		}
		set
		{
			zQ2mRERCh3T = value;
			Ub0mP8ElPlO("SelectedColumnLabel");
		}
	}

	public ObservableCollection<ColumnCheckResult> SelectedColumnStack
	{
		[CompilerGenerated]
		get
		{
			return LVRmR4KD2Ik;
		}
	}

	public ColumnCheckResult SelectedPlanDetailItem
	{
		get
		{
			return pbhmRonUWVD;
		}
		set
		{
			pbhmRonUWVD = value;
			Ub0mP8ElPlO("SelectedPlanDetailItem");
			FjlmRkXCWKG?.Invoke();
		}
	}

	public ObservableCollection<FrameSectionAssignment> FrameAssignments
	{
		[CompilerGenerated]
		get
		{
			return GDdmJ1Oobbg;
		}
	}

	public ObservableCollection<RectFrameSection> FrameSections
	{
		[CompilerGenerated]
		get
		{
			return sAqmJ7ZDiI4;
		}
	}

	public ObservableCollection<EtabsColumnForce> ColumnForces
	{
		[CompilerGenerated]
		get
		{
			return inZmJOQxgSH;
		}
	}

	public EtabsTableView ActiveTableView
	{
		get
		{
			return y11mPdN7XdN;
		}
		set
		{
			y11mPdN7XdN = value;
			Ub0mP8ElPlO("ActiveTableView");
			Ub0mP8ElPlO("IsColumnForceView");
			Ub0mP8ElPlO("IsFrameSectionsView");
			Ub0mP8ElPlO("IsFrameAssignmentView");
		}
	}

	public bool IsColumnForceView => ActiveTableView == EtabsTableView.ColumnForce;

	public bool IsFrameSectionsView => ActiveTableView == EtabsTableView.FrameSections;

	public bool IsFrameAssignmentView => ActiveTableView == EtabsTableView.FrameAssignment;

	public string EtabsStatus
	{
		get
		{
			return vahmPpD9o0u;
		}
		set
		{
			vahmPpD9o0u = value;
			Ub0mP8ElPlO("EtabsStatus");
		}
	}

	public ObservableCollection<FilterOptionItem> ComboFilters
	{
		[CompilerGenerated]
		get
		{
			return smcmJqwIgUl;
		}
	}

	public ObservableCollection<FilterOptionItem> StoryFilters
	{
		[CompilerGenerated]
		get
		{
			return oJ3mJgf2clf;
		}
	}

	public ObservableCollection<FilterOptionItem> ColumnFilters
	{
		[CompilerGenerated]
		get
		{
			return NpQmJadtU6S;
		}
	}

	public bool ShowFilters => gn0mPzCIGdT;

	public ObservableCollection<string> AvailableCombos
	{
		[CompilerGenerated]
		get
		{
			return qwXmJ45Xwbe;
		}
	}

	public string LongTermCombo1
	{
		get
		{
			return soZmJKRIP1H;
		}
		set
		{
			soZmJKRIP1H = value;
			Ub0mP8ElPlO("LongTermCombo1");
		}
	}

	public string LongTermCombo2
	{
		get
		{
			return Xi6mJESi7wy;
		}
		set
		{
			Xi6mJESi7wy = value;
			Ub0mP8ElPlO("LongTermCombo2");
		}
	}

	public double Cx
	{
		get
		{
			return DeWmRnn472l;
		}
		set
		{
			DeWmRnn472l = value;
			Ub0mP8ElPlO("Cx");
			Ub0mP8ElPlO("TotalBars");
			Ub0mP8ElPlO("TotalSteelArea");
			Ub0mP8ElPlO("SteelRatio");
			Ub0mP8ElPlO("SteelRatioWarning");
			Ub0mP8ElPlO("HasSteelRatioWarning");
		}
	}

	public double Cy
	{
		get
		{
			return bV5mRsd6ZIt;
		}
		set
		{
			bV5mRsd6ZIt = value;
			Ub0mP8ElPlO("Cy");
			Ub0mP8ElPlO("TotalBars");
			Ub0mP8ElPlO("TotalSteelArea");
			Ub0mP8ElPlO("SteelRatio");
			Ub0mP8ElPlO("SteelRatioWarning");
			Ub0mP8ElPlO("HasSteelRatioWarning");
		}
	}

	public double Cover
	{
		get
		{
			return neOmRHLRgHO;
		}
		set
		{
			neOmRHLRgHO = value;
			Ub0mP8ElPlO("Cover");
		}
	}

	public double BarDiameter
	{
		get
		{
			return TkemRUoptlB;
		}
		set
		{
			TkemRUoptlB = value;
			Ub0mP8ElPlO("BarDiameter");
			Ub0mP8ElPlO("TotalSteelArea");
			Ub0mP8ElPlO("SteelRatio");
			Ub0mP8ElPlO("SteelRatioWarning");
			Ub0mP8ElPlO("HasSteelRatioWarning");
		}
	}

	public int Nx
	{
		get
		{
			return CUemRLJTmJM;
		}
		set
		{
			CUemRLJTmJM = value;
			Ub0mP8ElPlO("Nx");
			Ub0mP8ElPlO("TotalBars");
			Ub0mP8ElPlO("TotalSteelArea");
			Ub0mP8ElPlO("SteelRatio");
			Ub0mP8ElPlO("SteelRatioWarning");
			Ub0mP8ElPlO("HasSteelRatioWarning");
		}
	}

	public int Ny
	{
		get
		{
			return MATmRCKFouW;
		}
		set
		{
			MATmRCKFouW = value;
			Ub0mP8ElPlO("Ny");
			Ub0mP8ElPlO("TotalBars");
			Ub0mP8ElPlO("TotalSteelArea");
			Ub0mP8ElPlO("SteelRatio");
			Ub0mP8ElPlO("SteelRatioWarning");
			Ub0mP8ElPlO("HasSteelRatioWarning");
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
			return YXUmRiexul7;
		}
		set
		{
			YXUmRiexul7 = value;
			Ub0mP8ElPlO("ConcreteGrade");
			Ub0mP8ElPlO("RbDisplay");
			Ub0mP8ElPlO("RsDisplay");
		}
	}

	public RebarGrade RebarGrade
	{
		get
		{
			return shTmReZZKkG;
		}
		set
		{
			shTmReZZKkG = value;
			Ub0mP8ElPlO("RebarGrade");
			Ub0mP8ElPlO("RsDisplay");
		}
	}

	public RebarGrade StirrupGrade
	{
		get
		{
			return aR5mRlrp1ao;
		}
		set
		{
			if (aR5mRlrp1ao != value)
			{
				aR5mRlrp1ao = value;
				Ub0mP8ElPlO("StirrupGrade");
				Ub0mP8ElPlO("RswDisplay");
			}
		}
	}

	public double GammaB
	{
		get
		{
			return crGmRMnF0H4;
		}
		set
		{
			crGmRMnF0H4 = value;
			Ub0mP8ElPlO("GammaB");
			Ub0mP8ElPlO("RbDisplay");
		}
	}

	public ColumnDisplayThemeSettings DisplayTheme => xLpmRjlLmRE;

	public ColumnThemePalette CurrentPalette => ydYmRN02MC5;

	public bool IsDarkBackground
	{
		get
		{
			return xLpmRjlLmRE.Mode == ColumnCanvasThemeMode.Dark;
		}
		set
		{
			if (value && xLpmRjlLmRE.Mode != ColumnCanvasThemeMode.Dark)
			{
				xLpmRjlLmRE.Mode = ColumnCanvasThemeMode.Dark;
				ColumnDisplayThemeStorage.Save(xLpmRjlLmRE);
				LqFmZrgAImy();
				Ub0mP8ElPlO("IsDarkBackground");
				Ub0mP8ElPlO("IsWhiteBackground");
			}
		}
	}

	public bool IsWhiteBackground
	{
		get
		{
			return xLpmRjlLmRE.Mode == ColumnCanvasThemeMode.White;
		}
		set
		{
			if (value && xLpmRjlLmRE.Mode != ColumnCanvasThemeMode.White)
			{
				xLpmRjlLmRE.Mode = ColumnCanvasThemeMode.White;
				ColumnDisplayThemeStorage.Save(xLpmRjlLmRE);
				LqFmZrgAImy();
				Ub0mP8ElPlO("IsWhiteBackground");
				Ub0mP8ElPlO("IsDarkBackground");
			}
		}
	}

	public bool ForceWhiteOnExport
	{
		get
		{
			return xLpmRjlLmRE.ForceWhiteOnExport;
		}
		set
		{
			if (xLpmRjlLmRE.ForceWhiteOnExport != value)
			{
				xLpmRjlLmRE.ForceWhiteOnExport = value;
				ColumnDisplayThemeStorage.Save(xLpmRjlLmRE);
				Ub0mP8ElPlO("ForceWhiteOnExport");
			}
		}
	}

	public bool ShowSection
	{
		get
		{
			return oGdmRcCdFuX;
		}
		set
		{
			oGdmRcCdFuX = value;
			Ub0mP8ElPlO("ShowSection");
		}
	}

	public bool ShowSafetyFactor
	{
		get
		{
			return RhkmRT7kdQS;
		}
		set
		{
			RhkmRT7kdQS = value;
			Ub0mP8ElPlO("ShowSafetyFactor");
		}
	}

	public Action ExportActiveViewPngHandler
	{
		[CompilerGenerated]
		get
		{
			return vc0mJkRTGUO;
		}
		[CompilerGenerated]
		set
		{
			vc0mJkRTGUO = value;
		}
	}

	public Action CopyActiveViewPngHandler
	{
		[CompilerGenerated]
		get
		{
			return PvomJAruTiM;
		}
		[CompilerGenerated]
		set
		{
			PvomJAruTiM = value;
		}
	}

	public Action ExportBatchImagesHandler
	{
		[CompilerGenerated]
		get
		{
			return yBimJFLsBbI;
		}
		[CompilerGenerated]
		set
		{
			yBimJFLsBbI = value;
		}
	}

	public Func<Dictionary<string, string>> CaptureOverviewImagesHandler
	{
		[CompilerGenerated]
		get
		{
			return ulemJYx6m2y;
		}
		[CompilerGenerated]
		set
		{
			ulemJYx6m2y = value;
		}
	}

	public Func<Window> GetOwnerWindow
	{
		[CompilerGenerated]
		get
		{
			return FJsmJdLMyS0;
		}
		[CompilerGenerated]
		set
		{
			FJsmJdLMyS0 = value;
		}
	}

	public bool UseCustomPhiL
	{
		get
		{
			return z3cmR9MeNBJ;
		}
		set
		{
			z3cmR9MeNBJ = value;
			Ub0mP8ElPlO("UseCustomPhiL");
		}
	}

	public double CustomPhiLValue
	{
		get
		{
			return j1EmRxYwJ8e;
		}
		set
		{
			j1EmRxYwJ8e = value;
			Ub0mP8ElPlO("CustomPhiLValue");
		}
	}

	public double FsThreshold
	{
		get
		{
			return Vv9mRmgqpCk;
		}
		set
		{
			Vv9mRmgqpCk = value;
			Ub0mP8ElPlO("FsThreshold");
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

	public string RswDisplay => $"Rsw={MaterialPropertyTables.yBfjIkkTI0I(StirrupGrade).Rsw:F0} MPa";

	public double ColumnHeight
	{
		get
		{
			return ruXmR3iXeQZ;
		}
		set
		{
			ruXmR3iXeQZ = value;
			Ub0mP8ElPlO("ColumnHeight");
		}
	}

	public double PsiX
	{
		get
		{
			return B3SmRZsr0HM;
		}
		set
		{
			B3SmRZsr0HM = value;
			Ub0mP8ElPlO("PsiX");
		}
	}

	public double PsiY
	{
		get
		{
			return S1xmRPrlTuU;
		}
		set
		{
			S1xmRPrlTuU = value;
			Ub0mP8ElPlO("PsiY");
		}
	}

	private ColumnCheckResult ActiveCheckResult
	{
		get
		{
			if (Selected3DPlanDetailItem == null)
			{
				if (SelectedCheckResult != null)
				{
					return SelectedCheckResult;
				}
				return null;
			}
			return Selected3DPlanDetailItem;
		}
	}

	public double FoundationHeight
	{
		get
		{
			if (ActiveCheckResult == null)
			{
				return zQlmRRkUxvX;
			}
			return ActiveCheckResult.FoundationHeight;
		}
		set
		{
			zQlmRRkUxvX = value;
			Ub0mP8ElPlO("FoundationHeight");
			if (ActiveCheckResult != null)
			{
				ActiveCheckResult.FoundationHeight = value;
				p31mZXZC4kI(ActiveCheckResult.Group ?? ActiveCheckResult.Label, (ColumnCheckResult r) =>
				{
					r.FoundationHeight = value;
				}, ActiveCheckResult);
			}
		}
	}

	public double DowelHorizontalBend
	{
		get
		{
			if (ActiveCheckResult != null)
			{
				return ActiveCheckResult.DowelHorizontalBend;
			}
			return Il2mRJ0IyXU;
		}
		set
		{
			Il2mRJ0IyXU = value;
			Ub0mP8ElPlO("DowelHorizontalBend");
			if (ActiveCheckResult != null)
			{
				ActiveCheckResult.DowelHorizontalBend = value;
				p31mZXZC4kI(ActiveCheckResult.Group ?? ActiveCheckResult.Label, (ColumnCheckResult r) =>
				{
					r.DowelHorizontalBend = value;
				}, ActiveCheckResult);
			}
		}
	}

	public double TopAnchorLength
	{
		get
		{
			if (ActiveCheckResult != null)
			{
				return ActiveCheckResult.TopAnchorLength;
			}
			return nsHmRDckxC3;
		}
		set
		{
			nsHmRDckxC3 = value;
			Ub0mP8ElPlO("TopAnchorLength");
			if (ActiveCheckResult != null)
			{
				ActiveCheckResult.TopAnchorLength = value;
				p31mZXZC4kI(ActiveCheckResult.Group ?? ActiveCheckResult.Label, (ColumnCheckResult r) =>
				{
					r.TopAnchorLength = value;
				}, ActiveCheckResult);
			}
		}
	}

	public double SpliceGap
	{
		get
		{
			if (ActiveCheckResult != null)
			{
				return ActiveCheckResult.SpliceGap;
			}
			return hv0mRb4uRYX;
		}
		set
		{
			hv0mRb4uRYX = value;
			Ub0mP8ElPlO("SpliceGap");
			if (ActiveCheckResult != null)
			{
				ActiveCheckResult.SpliceGap = value;
				p31mZXZC4kI(ActiveCheckResult.Group ?? ActiveCheckResult.Label, (ColumnCheckResult r) =>
				{
					r.SpliceGap = value;
				}, ActiveCheckResult);
			}
		}
	}

	public int ForceLineCount => ColumnForces.Count;

	public int ComboCount => ColumnForces.Select((EtabsColumnForce f) => f.Combo).Distinct().Count();

	public double MaxSteelRatioLimit
	{
		get
		{
			return fnamJpih5en;
		}
		set
		{
			fnamJpih5en = value;
			Ub0mP8ElPlO("MaxSteelRatioLimit");
			Ub0mP8ElPlO("SteelRatioWarning");
			Ub0mP8ElPlO("HasSteelRatioWarning");
			aYPmZpOJLWT();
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
				return $"Cảnh báo: μ = {steelRatio:F2}% > {MaxSteelRatioLimit:F1}% (vượt hàm lượng cho phép)";
			}
			return $"Cảnh báo: μ = {steelRatio:F2}% < 0.5% (thiếu thép tối thiểu)";
		}
	}

	public bool HasSteelRatioWarning => SteelRatioWarning != null;

	public ObservableCollection<ColumnCheckResult> CheckResults
	{
		[CompilerGenerated]
		get
		{
			return mWemJtPJUT3;
		}
	}

	public List<InteractionCurvePoint> DiagramPoints
	{
		[CompilerGenerated]
		get
		{
			return hpHmJzO5fYT;
		}
		[CompilerGenerated]
		private set
		{
			hpHmJzO5fYT = value;
		}
	}

	public bool ShowWorstOnly
	{
		get
		{
			return Es0mROYghBe;
		}
		set
		{
			Es0mROYghBe = value;
			Ub0mP8ElPlO("ShowWorstOnly");
			aYPmZpOJLWT();
		}
	}

	public ObservableCollection<FilterOptionItem> ResultStories
	{
		[CompilerGenerated]
		get
		{
			return oEumDVRMpUv;
		}
	}

	public ObservableCollection<FilterOptionItem> ResultLabels
	{
		[CompilerGenerated]
		get
		{
			return uUsmDnlduvA;
		}
	}

	public bool ShowFailedFsOnly
	{
		get
		{
			return KfhmDsOG6Tu;
		}
		set
		{
			KfhmDsOG6Tu = value;
			Ub0mP8ElPlO("ShowFailedFsOnly");
			aYPmZpOJLWT();
		}
	}

	public bool ShowOverSteelRatioOnly
	{
		get
		{
			return xCdmDHDxeQt;
		}
		set
		{
			xCdmDHDxeQt = value;
			Ub0mP8ElPlO("ShowOverSteelRatioOnly");
			aYPmZpOJLWT();
		}
	}

	public string StatusText
	{
		get
		{
			return NGvmRvXFdrq;
		}
		set
		{
			NGvmRvXFdrq = value;
			Ub0mP8ElPlO("StatusText");
		}
	}

	public bool IsConstructiveStirrupEnabled
	{
		get
		{
			return FqomRQy74gZ;
		}
		set
		{
			FqomRQy74gZ = value;
			Ub0mP8ElPlO("IsConstructiveStirrupEnabled");
		}
	}

	public int PassCount
	{
		get
		{
			return a5gmRBv5LZ5;
		}
		set
		{
			a5gmRBv5LZ5 = value;
			Ub0mP8ElPlO("PassCount");
		}
	}

	public int FailCount
	{
		get
		{
			return wQxmRGgCu0q;
		}
		set
		{
			wQxmRGgCu0q = value;
			Ub0mP8ElPlO("FailCount");
		}
	}

	public double FsMin
	{
		get
		{
			return X7hmRhSff67;
		}
		set
		{
			X7hmRhSff67 = value;
			Ub0mP8ElPlO("FsMin");
		}
	}

	public string FsMinCombo
	{
		get
		{
			return kSgmRwpdPRW;
		}
		set
		{
			kSgmRwpdPRW = value;
			Ub0mP8ElPlO("FsMinCombo");
		}
	}

	public ColumnCheckResult WorstResult
	{
		get
		{
			return RtPmDUUOktd;
		}
		set
		{
			RtPmDUUOktd = value;
			Ub0mP8ElPlO("WorstResult");
		}
	}

	public bool HasDetailedResult
	{
		get
		{
			return LICmDLf3xUt;
		}
		set
		{
			LICmDLf3xUt = value;
			Ub0mP8ElPlO("HasDetailedResult");
		}
	}

	public ColumnCheckResult SelectedCheckResult
	{
		get
		{
			return zOJmDCMKiq5;
		}
		set
		{
			zOJmDCMKiq5 = value;
			Ub0mP8ElPlO("SelectedCheckResult");
			if (value != null)
			{
				IU1mPlkD0Ys(value);
			}
			Ub0mP8ElPlO("FoundationHeight");
			Ub0mP8ElPlO("DowelHorizontalBend");
			Ub0mP8ElPlO("TopAnchorLength");
			Ub0mP8ElPlO("SpliceGap");
		}
	}

	public string CurrentGroupInfo
	{
		get
		{
			return swkmDiT7rEx;
		}
		set
		{
			swkmDiT7rEx = value;
			Ub0mP8ElPlO("CurrentGroupInfo");
		}
	}

	public List<string> ColumnGroups => (from r in ttGmRqayxhm
		select r.Group into g
		where !string.IsNullOrEmpty(g)
		select g).Distinct().OrderBy((string g) => g, new TinhCotTCVNNaturalStringComparer()).ToList();

	public string SelectedColumnGroup
	{
		get
		{
			return mEMmDeRtjjY;
		}
		set
		{
			if (!(mEMmDeRtjjY != value))
			{
				return;
			}
			mEMmDeRtjjY = value;
			Ub0mP8ElPlO("SelectedColumnGroup");
			EditingGroupName = value;
			if (!string.IsNullOrEmpty(value))
			{
				List<ColumnCheckResult> list = (from r in ttGmRqayxhm
					where r.Group == value
					orderby r.ZBase
					select r).ToList();
				if (list.Count > 0)
				{
					Selected3DColumn = list[0];
					SelectedCheckResult = list[0];
				}
			}
		}
	}

	public ObservableCollection<string> PlanStories => yrKmJL4kvYy;

	public List<ColumnPlanItem> PlanColumnItems => OBpmJUfre4t;

	public List<double> GridXs => pnqmJCTlmSa;

	public List<string> GridXNames => YXSmJeFMVYj;

	public List<double> GridYs => lMMmJipFdIV;

	public List<string> GridYNames => qxgmJlZGVZK;

	public string PlanViewStory
	{
		get
		{
			return VlFmRacxSj1;
		}
		set
		{
			VlFmRacxSj1 = value;
			Ub0mP8ElPlO("PlanViewStory");
			zpwmZIwkhbc();
		}
	}

	public bool EnableAutoGroup
	{
		get
		{
			return Y8KmRAahhPr;
		}
		set
		{
			Y8KmRAahhPr = value;
			Ub0mP8ElPlO("EnableAutoGroup");
			FkUmZFMepJl();
		}
	}

	public bool GroupByAngle
	{
		get
		{
			return d9gmRFJgUpg;
		}
		set
		{
			d9gmRFJgUpg = value;
			Ub0mP8ElPlO("GroupByAngle");
			FkUmZFMepJl();
		}
	}

	public bool ShowPlanGroup
	{
		get
		{
			return DhCmRYQJxlS;
		}
		set
		{
			DhCmRYQJxlS = value;
			Ub0mP8ElPlO("ShowPlanGroup");
			Ub0mP8ElPlO("PlanColumnItems");
		}
	}

	public double PlanTextOffset
	{
		get
		{
			return Oi5mRdP2JKt;
		}
		set
		{
			Oi5mRdP2JKt = value;
			Ub0mP8ElPlO("PlanTextOffset");
			Ub0mP8ElPlO("PlanColumnItems");
		}
	}

	public bool ShowPlanLabel
	{
		get
		{
			return HabmRpLBNBO;
		}
		set
		{
			HabmRpLBNBO = value;
			Ub0mP8ElPlO("ShowPlanLabel");
			Ub0mP8ElPlO("PlanColumnItems");
		}
	}

	public bool ShowPlanSection
	{
		get
		{
			return TrmmRt6fKSE;
		}
		set
		{
			TrmmRt6fKSE = value;
			Ub0mP8ElPlO("ShowPlanSection");
			Ub0mP8ElPlO("PlanColumnItems");
		}
	}

	public bool ShowPlanRebar
	{
		get
		{
			return YlumRzv7eM6;
		}
		set
		{
			YlumRzv7eM6 = value;
			Ub0mP8ElPlO("ShowPlanRebar");
			Ub0mP8ElPlO("PlanColumnItems");
		}
	}

	public bool ShowPlanFS
	{
		get
		{
			return rttmJVZu2ej;
		}
		set
		{
			rttmJVZu2ej = value;
			Ub0mP8ElPlO("ShowPlanFS");
			Ub0mP8ElPlO("PlanColumnItems");
		}
	}

	public bool ShowPlanSteelRatio
	{
		get
		{
			return MaYmJnQg7ZL;
		}
		set
		{
			MaYmJnQg7ZL = value;
			Ub0mP8ElPlO("ShowPlanSteelRatio");
			Ub0mP8ElPlO("PlanColumnItems");
		}
	}

	public bool ShowPlanGrid
	{
		get
		{
			return XB0mJsHXxXN;
		}
		set
		{
			XB0mJsHXxXN = value;
			Ub0mP8ElPlO("ShowPlanGrid");
			Ub0mP8ElPlO("PlanColumnItems");
		}
	}

	public bool ShowPlanDim
	{
		get
		{
			return v9NmJHYQTkV;
		}
		set
		{
			v9NmJHYQTkV = value;
			Ub0mP8ElPlO("ShowPlanDim");
			Ub0mP8ElPlO("PlanColumnItems");
		}
	}

	public EtabsExportData Etabs3DModelData
	{
		get
		{
			return vpbmJ9QkDJ3;
		}
		set
		{
			vpbmJ9QkDJ3 = value;
			Ub0mP8ElPlO("Etabs3DModelData");
			g1cmP2KoPgn();
		}
	}

	public XYZ RevitPt1
	{
		get
		{
			return y0JmJXHMcec;
		}
		set
		{
			y0JmJXHMcec = value;
			Ub0mP8ElPlO("RevitPt1");
		}
	}

	public XYZ RevitPt2
	{
		get
		{
			return CqOmJ0w4rjm;
		}
		set
		{
			CqOmJ0w4rjm = value;
			Ub0mP8ElPlO("RevitPt2");
		}
	}

	public double EtabsPt1X
	{
		get
		{
			return IkTmJ2n7sQC;
		}
		set
		{
			IkTmJ2n7sQC = value;
			Ub0mP8ElPlO("EtabsPt1X");
			jLTmPfIaH4x();
		}
	}

	public double EtabsPt1Y
	{
		get
		{
			return fxomJfHa5Bv;
		}
		set
		{
			fxomJfHa5Bv = value;
			Ub0mP8ElPlO("EtabsPt1Y");
			jLTmPfIaH4x();
		}
	}

	public double EtabsPt2X
	{
		get
		{
			return kMpmJIwDve4;
		}
		set
		{
			kMpmJIwDve4 = value;
			Ub0mP8ElPlO("EtabsPt2X");
			jLTmPfIaH4x();
		}
	}

	public double EtabsPt2Y
	{
		get
		{
			return EFlmJyQPRx8;
		}
		set
		{
			EFlmJyQPRx8 = value;
			Ub0mP8ElPlO("EtabsPt2Y");
			jLTmPfIaH4x();
		}
	}

	public double TranslationX
	{
		get
		{
			return j6NmJSn0oGG;
		}
		set
		{
			j6NmJSn0oGG = value;
			Ub0mP8ElPlO("TranslationX");
		}
	}

	public double TranslationY
	{
		get
		{
			return wgGmJWfXhIT;
		}
		set
		{
			wgGmJWfXhIT = value;
			Ub0mP8ElPlO("TranslationY");
		}
	}

	public double RotationAngle
	{
		get
		{
			return AYnmJ8oDIr0;
		}
		set
		{
			AYnmJ8oDIr0 = value;
			Ub0mP8ElPlO("RotationAngle");
		}
	}

	public int IsMappedCount
	{
		get
		{
			return WmCmJ5TZ4vE;
		}
		set
		{
			WmCmJ5TZ4vE = value;
			Ub0mP8ElPlO("IsMappedCount");
		}
	}

	public int UnmappedCount
	{
		get
		{
			return p6AmJujsIUm;
		}
		set
		{
			p6AmJujsIUm = value;
			Ub0mP8ElPlO("UnmappedCount");
		}
	}

	public ObservableCollection<StoryMapItem> StoryMapCollection
	{
		[CompilerGenerated]
		get
		{
			return UxZmDlFR6wZ;
		}
	}

	public ICommand PickTwoPointsCommand
	{
		[CompilerGenerated]
		get
		{
			return dC6mDMltTtN;
		}
	}

	public ICommand AutoAlignGridsCommand
	{
		[CompilerGenerated]
		get
		{
			return UGJmD9pA1DR;
		}
	}

	public ICommand RunAutoMappingCommand
	{
		[CompilerGenerated]
		get
		{
			return GYDmDxJbG8X;
		}
	}

	public ICommand ApplyDesignToRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return cGQmDmln8md;
		}
	}

	public bool Show3DSlabs
	{
		get
		{
			return G7amJx6bFDX;
		}
		set
		{
			G7amJx6bFDX = value;
			Ub0mP8ElPlO("Show3DSlabs");
		}
	}

	public bool Show3DBeams
	{
		get
		{
			return ShVmJmrI98L;
		}
		set
		{
			ShVmJmrI98L = value;
			Ub0mP8ElPlO("Show3DBeams");
		}
	}

	public bool Show3DColumns
	{
		get
		{
			return B9vmJj6Km7S;
		}
		set
		{
			B9vmJj6Km7S = value;
			Ub0mP8ElPlO("Show3DColumns");
		}
	}

	public bool Show3DGrids
	{
		get
		{
			return PfPmJN8uXG1;
		}
		set
		{
			PfPmJN8uXG1 = value;
			Ub0mP8ElPlO("Show3DGrids");
		}
	}

	public ColorMode3D SelectedColorMode
	{
		get
		{
			return vkYmJcRjr2t;
		}
		set
		{
			vkYmJcRjr2t = value;
			Ub0mP8ElPlO("SelectedColorMode");
		}
	}

	public string GroupPrefix
	{
		get
		{
			return Ha5mJT3lHmd;
		}
		set
		{
			Ha5mJT3lHmd = value;
			Ub0mP8ElPlO("GroupPrefix");
			FkUmZFMepJl();
		}
	}

	public bool AssignGroupToMark
	{
		get
		{
			return CUCmJ3CQ4WO;
		}
		set
		{
			CUCmJ3CQ4WO = value;
			Ub0mP8ElPlO("AssignGroupToMark");
		}
	}

	public bool Show3DColumnAsLine
	{
		get
		{
			return cv3mJZnD5ag;
		}
		set
		{
			cv3mJZnD5ag = value;
			Ub0mP8ElPlO("Show3DColumnAsLine");
		}
	}

	public bool Show3DLabel
	{
		get
		{
			return wRfmJPewIKk;
		}
		set
		{
			wRfmJPewIKk = value;
			Ub0mP8ElPlO("Show3DLabel");
		}
	}

	public bool Show3DSection
	{
		get
		{
			return UmfmJR9my1I;
		}
		set
		{
			UmfmJR9my1I = value;
			Ub0mP8ElPlO("Show3DSection");
		}
	}

	public bool Show3DRebar
	{
		get
		{
			return d8GmJJlcaPl;
		}
		set
		{
			d8GmJJlcaPl = value;
			Ub0mP8ElPlO("Show3DRebar");
		}
	}

	public bool Show3DFS
	{
		get
		{
			return Fg8mJDZXFiJ;
		}
		set
		{
			Fg8mJDZXFiJ = value;
			Ub0mP8ElPlO("Show3DFS");
		}
	}

	public bool Show3DSteelRatio
	{
		get
		{
			return Au8mJbpHSrN;
		}
		set
		{
			Au8mJbpHSrN = value;
			Ub0mP8ElPlO("Show3DSteelRatio");
		}
	}

	public string Selected3DColumnLabel
	{
		get
		{
			return iRRmJBOauOi;
		}
		set
		{
			iRRmJBOauOi = value;
			Ub0mP8ElPlO("Selected3DColumnLabel");
			EditingGroupName = value;
		}
	}

	public string EditingGroupName
	{
		get
		{
			return cy3mDjbdCed;
		}
		set
		{
			cy3mDjbdCed = value;
			Ub0mP8ElPlO("EditingGroupName");
		}
	}

	public ObservableCollection<ColumnCheckResult> Selected3DColumnStack
	{
		[CompilerGenerated]
		get
		{
			return bmEmDNUZPCn;
		}
	}

	public ColumnCheckResult Selected3DPlanDetailItem
	{
		get
		{
			return qPtmJGpji5j;
		}
		set
		{
			qPtmJGpji5j = value;
			Ub0mP8ElPlO("Selected3DPlanDetailItem");
			if (value != null && rMKmJvl8Ugs != value)
			{
				Selected3DColumn = value;
			}
			QeQmDcNjGPU?.Invoke();
			Ub0mP8ElPlO("FoundationHeight");
			Ub0mP8ElPlO("DowelHorizontalBend");
			Ub0mP8ElPlO("TopAnchorLength");
			Ub0mP8ElPlO("SpliceGap");
		}
	}

	public ColumnCheckResult Selected3DColumn
	{
		get
		{
			return rMKmJvl8Ugs;
		}
		set
		{
			rMKmJvl8Ugs = value;
			Ub0mP8ElPlO("Selected3DColumn");
			Ub0mP8ElPlO("HasSelected3DColumn");
			Ub0mP8ElPlO("Selected3DColumnStatusBrush");
			Ub0mP8ElPlO("Selected3DColumnStatusColorHex");
			Ub0mP8ElPlO("Selected3DColumnFSBrush");
			if (value != null)
			{
				string text = value.Group ?? value.Label;
				if (mEMmDeRtjjY != text)
				{
					mEMmDeRtjjY = text;
					Ub0mP8ElPlO("SelectedColumnGroup");
				}
				if (!(Selected3DColumnLabel != text))
				{
					ColumnCheckResult columnCheckResult = Selected3DColumnStack.FirstOrDefault((ColumnCheckResult item) => item.Story == value.Story);
					if (columnCheckResult != null && qPtmJGpji5j != columnCheckResult)
					{
						qPtmJGpji5j = columnCheckResult;
						Ub0mP8ElPlO("Selected3DPlanDetailItem");
					}
				}
				else
				{
					fB9mZoNJMQL(text);
				}
			}
			else
			{
				if (mEMmDeRtjjY != null)
				{
					mEMmDeRtjjY = null;
					Ub0mP8ElPlO("SelectedColumnGroup");
				}
				Selected3DColumnLabel = null;
				Selected3DColumnStack.Clear();
			}
		}
	}

	public bool HasSelected3DColumn => rMKmJvl8Ugs != null;

	public Brush Selected3DColumnStatusBrush
	{
		get
		{
			ColumnThemePalette currentPalette = CurrentPalette;
			if (rMKmJvl8Ugs == null)
			{
				if (currentPalette != null)
				{
					return currentPalette.TextMuted;
				}
				return Brushes.Gray;
			}
			if (rMKmJvl8Ugs.IsPass)
			{
				if (rMKmJvl8Ugs.IsOverSteelRatio)
				{
					if (currentPalette != null)
					{
						return currentPalette.WarningBrush;
					}
					return Brushes.Orange;
				}
				if (currentPalette == null)
				{
					return Brushes.Green;
				}
				return currentPalette.ColumnPassStroke;
			}
			if (currentPalette != null)
			{
				return currentPalette.ColumnFailStroke;
			}
			return Brushes.Red;
		}
	}

	public string Selected3DColumnStatusColorHex
	{
		get
		{
			ColumnThemeColorSet columnThemeColorSet = CurrentPalette?.Colors;
			if (rMKmJvl8Ugs == null)
			{
				return "#888888";
			}
			object obj;
			if (!rMKmJvl8Ugs.IsPass)
			{
				if (columnThemeColorSet != null)
				{
					obj = columnThemeColorSet.ColumnFailStrokeHex;
					if (obj != null)
					{
						goto IL_003a;
					}
				}
				else
				{
					obj = null;
				}
				obj = "#F87171";
				goto IL_003a;
			}
			object obj2;
			if (!rMKmJvl8Ugs.IsOverSteelRatio)
			{
				if (columnThemeColorSet == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = columnThemeColorSet.ColumnPassStrokeHex;
					if (obj2 != null)
					{
						goto IL_0026;
					}
				}
				obj2 = "#34D399";
				goto IL_0026;
			}
			object obj3;
			if (columnThemeColorSet == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = columnThemeColorSet.ChartCurveFsThresholdHex;
				if (obj3 != null)
				{
					goto IL_0082;
				}
			}
			obj3 = "#F59E0B";
			goto IL_0082;
			IL_0026:
			return (string)obj2;
			IL_003a:
			return (string)obj;
			IL_0082:
			return (string)obj3;
		}
	}

	public Brush Selected3DColumnFSBrush
	{
		get
		{
			ColumnThemePalette currentPalette = CurrentPalette;
			if (rMKmJvl8Ugs != null)
			{
				if (rMKmJvl8Ugs.IsPass)
				{
					if (currentPalette == null)
					{
						return Brushes.Green;
					}
					return currentPalette.HeatNormalBrush;
				}
				if (currentPalette != null)
				{
					return currentPalette.HeatCriticalBrush;
				}
				return Brushes.Red;
			}
			if (currentPalette == null)
			{
				return Brushes.Gray;
			}
			return currentPalette.TextMuted;
		}
	}

	public ObservableCollection<ColumnGridLine> AxisXButtons
	{
		get
		{
			return T4RmJhy6vJC;
		}
		set
		{
			T4RmJhy6vJC = value;
			Ub0mP8ElPlO("AxisXButtons");
		}
	}

	public ObservableCollection<ColumnGridLine> AxisYButtons
	{
		get
		{
			return ReUmJwLlpeb;
		}
		set
		{
			ReUmJwLlpeb = value;
			Ub0mP8ElPlO("AxisYButtons");
		}
	}

	public ObservableCollection<ColumnGridLine> AvailableGrids
	{
		[CompilerGenerated]
		get
		{
			return IMWmDTqeMWv;
		}
	}

	public ColumnGridLine SelectedElevationGrid
	{
		get
		{
			return AWimD3BoQSR;
		}
		set
		{
			if (AWimD3BoQSR != value)
			{
				AWimD3BoQSR = value;
				Ub0mP8ElPlO("SelectedElevationGrid");
				OnElevationGridChanged?.Invoke();
			}
		}
	}

	public Action OnElevationGridChanged
	{
		[CompilerGenerated]
		get
		{
			return DcgmDZcgWMO;
		}
		[CompilerGenerated]
		set
		{
			DcgmDZcgWMO = value;
		}
	}

	public bool ShowElevSection
	{
		get
		{
			return zpDmDP1oJZg;
		}
		set
		{
			zpDmDP1oJZg = value;
			Ub0mP8ElPlO("ShowElevSection");
			OnElevationGridChanged?.Invoke();
		}
	}

	public bool ShowElevRebar
	{
		get
		{
			return renmDRMQbPl;
		}
		set
		{
			renmDRMQbPl = value;
			Ub0mP8ElPlO("ShowElevRebar");
			OnElevationGridChanged?.Invoke();
		}
	}

	public bool ShowElevFS
	{
		get
		{
			return Bo2mDJZBuEb;
		}
		set
		{
			Bo2mDJZBuEb = value;
			Ub0mP8ElPlO("ShowElevFS");
			OnElevationGridChanged?.Invoke();
		}
	}

	public bool ShowElevSteelRatio
	{
		get
		{
			return BCImDDYRvyY;
		}
		set
		{
			BCImDDYRvyY = value;
			Ub0mP8ElPlO("ShowElevSteelRatio");
			OnElevationGridChanged?.Invoke();
		}
	}

	public bool ShowElevStoryHeight
	{
		get
		{
			return A2HmDbwhX0s;
		}
		set
		{
			A2HmDbwhX0s = value;
			Ub0mP8ElPlO("ShowElevStoryHeight");
			OnElevationGridChanged?.Invoke();
		}
	}

	public ICommand GridPrevCommand
	{
		[CompilerGenerated]
		get
		{
			return Ys3mDv5ETs4;
		}
	}

	public ICommand GridNextCommand
	{
		[CompilerGenerated]
		get
		{
			return AgUmDBURTGm;
		}
	}

	public string Active3DGridName
	{
		get
		{
			return To7mJQAUcuK;
		}
		set
		{
			To7mJQAUcuK = value;
			Ub0mP8ElPlO("Active3DGridName");
		}
	}

	public string Active3DGridDir
	{
		get
		{
			return EwVmJ6Vm80y;
		}
		set
		{
			EwVmJ6Vm80y = value;
			Ub0mP8ElPlO("Active3DGridDir");
		}
	}

	public double Active3DGridCoord
	{
		get
		{
			return e9VmJrBuXdh;
		}
		set
		{
			e9VmJrBuXdh = value;
			Ub0mP8ElPlO("Active3DGridCoord");
		}
	}

	public string View3DStory
	{
		get
		{
			return oTbmDGmj3ZH;
		}
		set
		{
			oTbmDGmj3ZH = value;
			Ub0mP8ElPlO("View3DStory");
		}
	}

	public ICommand CalculateCommand
	{
		[CompilerGenerated]
		get
		{
			return VYHmDhcNX0T;
		}
	}

	public ICommand ImportEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return t0AmDwcbEIi;
		}
	}

	public ICommand ConnectEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return K7RmDQKUeOf;
		}
	}

	public ICommand ReadForcesCommand
	{
		[CompilerGenerated]
		get
		{
			return HrHmD6LwCcx;
		}
	}

	public ICommand SwitchToAxisCommand
	{
		[CompilerGenerated]
		get
		{
			return xsKmDrNBSv6;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return AG5mDXd7AJ8;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return RaRmD0axfF6;
		}
	}

	public ICommand SelectAllStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return xDNmD2WVUQp;
		}
	}

	public ICommand DeselectAllStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return BJRmDf0RAXU;
		}
	}

	public ICommand SelectAllColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return VkKmDI0quB1;
		}
	}

	public ICommand DeselectAllColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return XAamDyqbmIJ;
		}
	}

	public ICommand SaveSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return RD7mDSZjg4b;
		}
	}

	public ICommand LoadSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return RYOmDWBOfir;
		}
	}

	public ICommand SuggestRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return auxmD8URWIr;
		}
	}

	public ICommand ApplyFilterCommand
	{
		[CompilerGenerated]
		get
		{
			return pKdmD5wTyXR;
		}
	}

	public ICommand ApplyToRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return v4dmDunt39O;
		}
	}

	public ICommand ClearRevitDesignCommand
	{
		[CompilerGenerated]
		get
		{
			return QimmD1Gys86;
		}
	}

	public ICommand UpdateSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return zXRmD7DW0Zx;
		}
	}

	public ICommand DrawSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return ic5mDO3tkuD;
		}
	}

	public ICommand DrawAllCommand
	{
		[CompilerGenerated]
		get
		{
			return dV7mDq2k459;
		}
	}

	public ICommand ClearLocksCommand
	{
		[CompilerGenerated]
		get
		{
			return TIxmDgmeear;
		}
	}

	public ICommand UpdateRebarFromGridCommand
	{
		[CompilerGenerated]
		get
		{
			return y24mDacZ7EJ;
		}
	}

	public ICommand CopyQuantityToOtherStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return ch1mDKZIQAt;
		}
	}

	public ICommand CopyDiameterToOtherStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return MrKmDEL9v77;
		}
	}

	public ICommand WriteUniqueNameCommand
	{
		[CompilerGenerated]
		get
		{
			return EGTmD44cJCT;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return LVvmDowAGi0;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return balmDkc216f;
		}
	}

	public ICommand ApplyRebarToAllStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return fi0mDAi9IXq;
		}
	}

	public bool HasManualOverrides => E8cmRg1DoCk.Count > 0;

	public ObservableCollection<FilterOptionItem> DiameterFilters
	{
		[CompilerGenerated]
		get
		{
			return t2jmDFKGTSn;
		}
	}

	public ObservableCollection<EdgeBarLimit> EdgeBarLimits
	{
		[CompilerGenerated]
		get
		{
			return MODmDYA6Ply;
		}
	}

	public ObservableCollection<FilterOptionItem> StirrupDiameterFilters
	{
		[CompilerGenerated]
		get
		{
			return A7WmDdGZY71;
		}
		[CompilerGenerated]
		set
		{
			A7WmDdGZY71 = value;
		}
	}

	public ObservableCollection<StirrupSpacingOption> StirrupSpacingConfigs
	{
		[CompilerGenerated]
		get
		{
			return sWhmDpdVq9X;
		}
		[CompilerGenerated]
		set
		{
			sWhmDpdVq9X = value;
		}
	}

	public ICommand AddStirrupSpacingCommand
	{
		[CompilerGenerated]
		get
		{
			return LCdmDtNRsw3;
		}
	}

	public ICommand DeleteStirrupSpacingCommand
	{
		[CompilerGenerated]
		get
		{
			return K6rmDzmEmu1;
		}
	}

	public ICommand ResetStirrupConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return CMFmbVlhgA7;
		}
	}

	public ICommand OpenRebarConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return uKnmbn3bLtl;
		}
	}

	public ICommand OpenTextAnnotationConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return V26mbsaCpIY;
		}
	}

	public ICommand OpenColorConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return l1MmbHFJhBP;
		}
	}

	public ICommand ToggleCanvasThemeCommand
	{
		[CompilerGenerated]
		get
		{
			return WDFmbUbj3G9;
		}
	}

	public ICommand ExportActiveImageCommand
	{
		[CompilerGenerated]
		get
		{
			return lAtmbLbmmxI;
		}
	}

	public ICommand CopyActiveImageCommand
	{
		[CompilerGenerated]
		get
		{
			return FwXmbCPZuaI;
		}
	}

	public ICommand ExportBatchImagesCommand
	{
		[CompilerGenerated]
		get
		{
			return kTdmbiDYPD3;
		}
	}

	public ICommand Copy3DQuantityToOtherStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return mdlmbekqdVU;
		}
	}

	public ICommand Copy3DDiameterToOtherStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return jp7mblLQk1y;
		}
	}

	public ICommand SelectPreviousGroupCommand
	{
		[CompilerGenerated]
		get
		{
			return ceTmbMFNIY8;
		}
	}

	public ICommand SelectNextGroupCommand
	{
		[CompilerGenerated]
		get
		{
			return t1Nmb9kpd7x;
		}
	}

	public ICommand RenameSelectedGroupCommand
	{
		[CompilerGenerated]
		get
		{
			return QdJmbxsb9AS;
		}
	}

	public event Action OnPlanDetailItemSelected
	{
		[CompilerGenerated]
		add
		{
			Action action = FjlmRkXCWKG;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref FjlmRkXCWKG, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = FjlmRkXCWKG;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref FjlmRkXCWKG, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action OnDisplayThemeChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = HNqmJoPVsyg;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref HNqmJoPVsyg, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = HNqmJoPVsyg;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref HNqmJoPVsyg, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action On3DDetailItemSelected
	{
		[CompilerGenerated]
		add
		{
			Action action = QeQmDcNjGPU;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref QeQmDcNjGPU, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = QeQmDcNjGPU;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref QeQmDcNjGPU, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public TinhCotTCVNViewModel(Document document_1 = null)
	{
		if (document_1 != null)
		{
			zHpmR6XyINT = document_1;
			tkbmRrL2JZs = new ColumnDesignApplyHandler(this, zHpmR6XyINT);
			uyWmRXkkuyT = ExternalEvent.Create(tkbmRrL2JZs);
		}
		xLpmRjlLmRE = ColumnDisplayThemeStorage.Load();
		ydYmRN02MC5 = ColumnThemePalette.YMXmm2YcRFS(xLpmRjlLmRE);
		GDdmJ1Oobbg = new ObservableCollection<FrameSectionAssignment>();
		sAqmJ7ZDiI4 = new ObservableCollection<RectFrameSection>();
		inZmJOQxgSH = new ObservableCollection<EtabsColumnForce>();
		mWemJtPJUT3 = new ObservableCollection<ColumnCheckResult>();
		DiagramPoints = new List<InteractionCurvePoint>();
		smcmJqwIgUl = new ObservableCollection<FilterOptionItem>();
		oJ3mJgf2clf = new ObservableCollection<FilterOptionItem>();
		NpQmJadtU6S = new ObservableCollection<FilterOptionItem>();
		VYHmDhcNX0T = new CircularColumnRelayCommand(t4amZKES4H5);
		t0AmDwcbEIi = new CircularColumnRelayCommand(pPAmZEgM1Z1);
		K7RmDQKUeOf = new CircularColumnRelayCommand(OYLmZklWenb);
		HrHmD6LwCcx = new CircularColumnRelayCommand(IP6mZAxTyUx, (object object_1) => gn0mPzCIGdT);
		auxmD8URWIr = new CircularColumnRelayCommand(C1omPBqcwKA);
		pKdmD5wTyXR = new CircularColumnRelayCommand(JpSmPbSfSky);
		zXRmD7DW0Zx = new CircularColumnRelayCommand(ks9mPMSUe40);
		y24mDacZ7EJ = new CircularColumnRelayCommand(WwQmP9cpbG3);
		ch1mDKZIQAt = new CircularColumnRelayCommand(eUymPZYasXD);
		MrKmDEL9v77 = new CircularColumnRelayCommand(gFcmPPryy6I);
		ic5mDO3tkuD = new CircularColumnRelayCommand(xQTmPigGZAK);
		dV7mDq2k459 = new CircularColumnRelayCommand(bHBmPeoOTVL);
		AG5mDXd7AJ8 = new CircularColumnRelayCommand((object object_1) =>
		{
			ULOmZd1hvPG(ComboFilters, bool_43: true);
		});
		RaRmD0axfF6 = new CircularColumnRelayCommand((object object_1) =>
		{
			ULOmZd1hvPG(ComboFilters, bool_43: false);
		});
		xDNmD2WVUQp = new CircularColumnRelayCommand((object object_1) =>
		{
			ULOmZd1hvPG(StoryFilters, bool_43: true);
		});
		BJRmDf0RAXU = new CircularColumnRelayCommand((object object_1) =>
		{
			ULOmZd1hvPG(StoryFilters, bool_43: false);
		});
		VkKmDI0quB1 = new CircularColumnRelayCommand((object object_1) =>
		{
			ULOmZd1hvPG(ColumnFilters, bool_43: true);
		});
		XAamDyqbmIJ = new CircularColumnRelayCommand((object object_1) =>
		{
			ULOmZd1hvPG(ColumnFilters, bool_43: false);
		});
		TIxmDgmeear = new CircularColumnRelayCommand((object object_1) =>
		{
			E8cmRg1DoCk.Clear();
			Ub0mP8ElPlO("HasManualOverrides");
			StatusText = "Đã xóa toàn bộ khóa thép chỉnh tay. Hãy bấm F5 để tự động đề xuất lại.";
		});
		EGTmD44cJCT = new CircularColumnRelayCommand(aK7mPG0lDOH, (object object_1) => gn0mPzCIGdT && CheckResults.Count > 0);
		LVvmDowAGi0 = new CircularColumnRelayCommand(hA7mPwGBH1p);
		balmDkc216f = new CircularColumnRelayCommand(faImPhqeJoC);
		v4dmDunt39O = new CircularColumnRelayCommand(iR6mPQQXixK);
		QimmD1Gys86 = new CircularColumnRelayCommand(PpSmP6UQMvb);
		fi0mDAi9IXq = new CircularColumnRelayCommand(eMjmPDoZVWZ);
		RD7mDSZjg4b = new CircularColumnRelayCommand(JbvmPrr999D);
		RYOmDWBOfir = new CircularColumnRelayCommand(sBLmPXdFloY);
		xsKmDrNBSv6 = new CircularColumnRelayCommand(kKJmP0UQb8n);
		dC6mDMltTtN = new CircularColumnRelayCommand(sxSmPIx4vCc);
		UGJmD9pA1DR = new CircularColumnRelayCommand(RXqmPytCy35);
		GYDmDxJbG8X = new CircularColumnRelayCommand(nWfmPS20gal);
		cGQmDmln8md = new CircularColumnRelayCommand(ekRmPWU3Jtr);
		ceTmbMFNIY8 = new CircularColumnRelayCommand(ziUmPxNVYiv);
		t1Nmb9kpd7x = new CircularColumnRelayCommand(aF9mPmiwLcW);
		QdJmbxsb9AS = new CircularColumnRelayCommand(ynVmPjJFG2c);
		Ys3mDv5ETs4 = new CircularColumnRelayCommand(MTKmZ2tKT8g);
		AgUmDBURTGm = new CircularColumnRelayCommand(JNQmZfZe8b5);
		t2jmDFKGTSn = new ObservableCollection<FilterOptionItem>();
		int[] lQPmbjAUOm = LQPmbjAUOm1;
		foreach (int num2 in lQPmbjAUOm)
		{
			DiameterFilters.Add(new FilterOptionItem
			{
				Name = $"d{num2}",
				IsSelected = (num2 <= 25)
			});
		}
		MODmDYA6Ply = new ObservableCollection<EdgeBarLimit>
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
		uKnmbn3bLtl = new CircularColumnRelayCommand(qp1mZSCQhZK);
		V26mbsaCpIY = new CircularColumnRelayCommand(aE5mZWSXnVY);
		l1MmbHFJhBP = new CircularColumnRelayCommand(hndmZ8QK0wc);
		WDFmbUbj3G9 = new CircularColumnRelayCommand((object object_1) =>
		{
			IsWhiteBackground = !IsWhiteBackground;
		});
		lAtmbLbmmxI = new CircularColumnRelayCommand((object object_1) =>
		{
			L9QmZ5EL7NY();
		});
		FwXmbCPZuaI = new CircularColumnRelayCommand((object object_1) =>
		{
			wZ6mZuDa8L9();
		});
		kTdmbiDYPD3 = new CircularColumnRelayCommand((object object_1) =>
		{
			W9ymZ1aXuvC();
		});
		mdlmbekqdVU = new CircularColumnRelayCommand(pxkmPRILaVN);
		jp7mblLQk1y = new CircularColumnRelayCommand(RbbmPJ1VrKU);
		StirrupDiameterFilters = new ObservableCollection<FilterOptionItem>();
		StirrupSpacingConfigs = new ObservableCollection<StirrupSpacingOption>();
		fNemPn4SGwi();
		LCdmDtNRsw3 = new CircularColumnRelayCommand((object object_1) =>
		{
			StirrupSpacingConfigs.Add(new StirrupSpacingOption
			{
				IsSelected = true,
				StepSupport = 100,
				StepSpan = 200
			});
		});
		K6rmDzmEmu1 = new CircularColumnRelayCommand((object object_1) =>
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
		CMFmbVlhgA7 = new CircularColumnRelayCommand((object object_1) =>
		{
			fNemPn4SGwi();
		});
	}

	private void LqFmZrgAImy()
	{
		ydYmRN02MC5 = ColumnThemePalette.YMXmm2YcRFS(xLpmRjlLmRE);
		Ub0mP8ElPlO("DisplayTheme");
		Ub0mP8ElPlO("CurrentPalette");
		Ub0mP8ElPlO("IsDarkBackground");
		Ub0mP8ElPlO("IsWhiteBackground");
		Ub0mP8ElPlO("ForceWhiteOnExport");
		Ub0mP8ElPlO("Selected3DColumnStatusBrush");
		Ub0mP8ElPlO("Selected3DColumnFSBrush");
		HNqmJoPVsyg?.Invoke();
	}

	private void p31mZXZC4kI(string string_17, Action<ColumnCheckResult> action_9, ColumnCheckResult columnCheckResult_5 = null)
	{
		if (Cr5mJMEoFRk || string.IsNullOrEmpty(string_17))
		{
			return;
		}
		Cr5mJMEoFRk = true;
		try
		{
			foreach (ColumnCheckResult item in ttGmRqayxhm.Where((ColumnCheckResult r) => (r.Group ?? r.Label) == string_17).ToList())
			{
				if (item != columnCheckResult_5)
				{
					action_9(item);
				}
			}
		}
		finally
		{
			Cr5mJMEoFRk = false;
		}
	}

	public void MEOmZ0MKO2h()
	{
		AvailableGrids.Clear();
		if (AxisXButtons != null)
		{
			foreach (ColumnGridLine axisXButton in AxisXButtons)
			{
				AvailableGrids.Add(axisXButton);
			}
		}
		if (AxisYButtons != null)
		{
			foreach (ColumnGridLine axisYButton in AxisYButtons)
			{
				AvailableGrids.Add(axisYButton);
			}
		}
		if (AvailableGrids.Count <= 0 || (SelectedElevationGrid != null && AvailableGrids.Contains(SelectedElevationGrid)))
		{
			return;
		}
		ColumnGridLine columnGridLine2 = AvailableGrids[0];
		int num = -1;
		List<EtabsFrameInfo> list = Etabs3DModelData?.Frames;
		if (list == null || list.Count <= 0)
		{
			if (ttGmRqayxhm != null && ttGmRqayxhm.Count > 0)
			{
				foreach (ColumnGridLine availableGrid in AvailableGrids)
				{
					bool flag = availableGrid.Direction == "X";
					int num2 = 0;
					foreach (ColumnCheckResult item in ttGmRqayxhm)
					{
						if ((!flag) ? (Math.Abs(item.Y - availableGrid.Coordinate) <= 0.5) : (Math.Abs(item.X - availableGrid.Coordinate) <= 0.5))
						{
							num2++;
						}
					}
					if (num2 > num)
					{
						num = num2;
						columnGridLine2 = availableGrid;
					}
				}
			}
		}
		else
		{
			foreach (ColumnGridLine availableGrid2 in AvailableGrids)
			{
				bool flag2 = availableGrid2.Direction == "X";
				int num3 = 0;
				foreach (EtabsFrameInfo item2 in list)
				{
					if (item2.FrameType == "Column" && (flag2 ? (Math.Abs(item2.X1 - availableGrid2.Coordinate) <= 0.5) : (Math.Abs(item2.Y1 - availableGrid2.Coordinate) <= 0.5)))
					{
						num3++;
					}
				}
				if (num3 > num)
				{
					num = num3;
					columnGridLine2 = availableGrid2;
				}
			}
		}
		SelectedElevationGrid = ((num <= 0) ? AvailableGrids[0] : columnGridLine2);
	}

	private void MTKmZ2tKT8g(object object_1)
	{
		if (AvailableGrids != null && AvailableGrids.Count != 0)
		{
			int num = ((SelectedElevationGrid != null) ? AvailableGrids.IndexOf(SelectedElevationGrid) : 0);
			int index = ((num <= 0) ? (AvailableGrids.Count - 1) : (num - 1));
			SelectedElevationGrid = AvailableGrids[index];
		}
	}

	private void JNQmZfZe8b5(object object_1)
	{
		if (AvailableGrids != null && AvailableGrids.Count != 0)
		{
			int num = ((SelectedElevationGrid != null) ? AvailableGrids.IndexOf(SelectedElevationGrid) : 0);
			int index = ((num < AvailableGrids.Count - 1) ? (num + 1) : 0);
			SelectedElevationGrid = AvailableGrids[index];
		}
	}

	private void zpwmZIwkhbc()
	{
		OBpmJUfre4t.Clear();
		if (ttGmRqayxhm.Count == 0)
		{
			return;
		}
		string pO0vbCkFgEv = VlFmRacxSj1;
		if (pO0vbCkFgEv == "<Tất cả>")
		{
			pO0vbCkFgEv = PlanStories.FirstOrDefault((string s) => s != "<Tất cả>");
		}
		IEnumerable<ColumnCheckResult> source = ttGmRqayxhm.AsEnumerable();
		if (!string.IsNullOrEmpty(pO0vbCkFgEv))
		{
			source = source.Where((ColumnCheckResult r) => r.Story == pO0vbCkFgEv);
		}
		Dictionary<string, ColumnCheckResult> dictionary = (from r in source
			group r by r.Group).ToDictionary((IGrouping<string, ColumnCheckResult> g) => g.Key, (IGrouping<string, ColumnCheckResult> g) => g.OrderBy((ColumnCheckResult r) => r.FS).First());
		List<EtabsColumnForce> list = (from f in NcxmRVSD15D
			where f.Story == pO0vbCkFgEv
			group f by f.UniqueName into g
			select g.First()).ToList();
		List<ColumnPlanItem> list2 = new List<ColumnPlanItem>();
		foreach (EtabsColumnForce item in list)
		{
			if (dictionary.TryGetValue(item.Group ?? item.Label, out var value))
			{
				double result = 300.0;
				double result2 = 300.0;
				string[] array = value.SectionDisplay.Split('x');
				if (array.Length == 2)
				{
					double.TryParse(array[0], out result);
					double.TryParse(array[1], out result2);
				}
				list2.Add(new ColumnPlanItem
				{
					Group = (item.Group ?? item.Label),
					Label = item.Label,
					OriginalName = value.OriginalName,
					UniqueName = item.UniqueName,
					X = item.X,
					Y = item.Y,
					Angle = item.Angle,
					Cx = result,
					Cy = result2,
					SectionDisplay = value.SectionDisplay,
					RebarDisplay = value.RebarDisplay,
					SteelRatio = value.SteelRatio,
					FS = value.FS,
					IsPass = value.IsPass,
					IsOverSteelRatio = value.IsOverSteelRatio
				});
			}
		}
		OBpmJUfre4t = list2;
		Ub0mP8ElPlO("PlanColumnItems");
	}

	private void M9qmZyAEU2m()
	{
		string planViewStory = PlanViewStory;
		yrKmJL4kvYy.Clear();
		yrKmJL4kvYy.Add("<Tất cả>");
		foreach (string item in (from s in ttGmRqayxhm.Select((ColumnCheckResult r) => r.Story).Distinct()
			orderby s
			select s).ToList())
		{
			yrKmJL4kvYy.Add(item);
		}
		if (!string.IsNullOrEmpty(planViewStory) && yrKmJL4kvYy.Contains(planViewStory))
		{
			PlanViewStory = planViewStory;
		}
		else if (yrKmJL4kvYy.Count > 1)
		{
			PlanViewStory = yrKmJL4kvYy[1];
		}
		else if (yrKmJL4kvYy.Count > 0)
		{
			PlanViewStory = yrKmJL4kvYy[0];
		}
		if (string.IsNullOrEmpty(View3DStory) || !yrKmJL4kvYy.Contains(View3DStory))
		{
			View3DStory = "<Tất cả>";
		}
	}

	private void qp1mZSCQhZK(object object_1)
	{
		if (StirrupDiameterFilters == null || StirrupDiameterFilters.Count == 0 || StirrupSpacingConfigs == null || StirrupSpacingConfigs.Count == 0)
		{
			fNemPn4SGwi();
		}
		RebarConfigWindow rebarConfigWindow2 = new RebarConfigWindow(this);
		Window window = GetOwnerWindow?.Invoke();
		if (window != null)
		{
			rebarConfigWindow2.Owner = window;
		}
		rebarConfigWindow2.ShowDialog();
	}

	private void aE5mZWSXnVY(object object_1)
	{
		TextAnnotationConfigWindow textAnnotationConfigWindow2 = new TextAnnotationConfigWindow(this);
		Window window = GetOwnerWindow?.Invoke();
		if (window != null)
		{
			textAnnotationConfigWindow2.Owner = window;
		}
		textAnnotationConfigWindow2.ShowDialog();
	}

	private void hndmZ8QK0wc(object object_1)
	{
		ColumnColorConfigWindow fQtgU6mmxNI6Oalraf92 = new ColumnColorConfigWindow(DisplayTheme);
		Window window = GetOwnerWindow?.Invoke();
		if (window != null)
		{
			fQtgU6mmxNI6Oalraf92.Owner = window;
		}
		if (fQtgU6mmxNI6Oalraf92.ShowDialog() == true && fQtgU6mmxNI6Oalraf92.ResultSettings != null)
		{
			xLpmRjlLmRE = fQtgU6mmxNI6Oalraf92.ResultSettings.Clone();
			xLpmRjlLmRE.EnsureInitialized();
			ColumnDisplayThemeStorage.Save(xLpmRjlLmRE);
			LqFmZrgAImy();
			StatusText = "Da cap nhat bang mau hien thi CAD/BIM.";
		}
	}

	private void L9QmZ5EL7NY()
	{
		ExportActiveViewPngHandler?.Invoke();
	}

	private void wZ6mZuDa8L9()
	{
		CopyActiveViewPngHandler?.Invoke();
	}

	private void W9ymZ1aXuvC()
	{
		ExportBatchImagesHandler?.Invoke();
	}

	private static bool kejmZ7NvRiI(string string_17, out double double_27, out double double_28)
	{
		double_27 = 0.0;
		double_28 = 0.0;
		if (!string.IsNullOrWhiteSpace(string_17))
		{
			string[] array = string_17.Split('x');
			if (array.Length == 2)
			{
				if (double.TryParse(array[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double_27))
				{
					return double.TryParse(array[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double_28);
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static Dictionary<(string, double, string), EtabsColumnForce> fvqmZOa4hom(List<EtabsColumnForce> list_7)
	{
		Dictionary<(string, double, string), EtabsColumnForce> dictionary = new Dictionary<(string, double, string), EtabsColumnForce>();
		if (list_7 != null)
		{
			foreach (EtabsColumnForce item in list_7)
			{
				if (item != null)
				{
					(string, double, string) key = (item.UniqueName ?? "", Math.Round(item.Station, 3), item.Combo ?? "");
					if (!dictionary.ContainsKey(key))
					{
						dictionary[key] = item;
					}
				}
			}
			return dictionary;
		}
		return dictionary;
	}

	private static void YgRmZqiHsur(RectColumnSection rectColumnSection_0, List<EtabsColumnForce> list_7, Dictionary<(string, double, string), EtabsColumnForce> dictionary_1, string string_17, string string_18, out List<ColumnComboForce> list_8)
	{
		list_8 = new List<ColumnComboForce>();
		if (list_7 == null || list_7.Count == 0)
		{
			return;
		}
		double num = Math.Max(1.0, rectColumnSection_0.Cy / 2.0 - rectColumnSection_0.Cover - rectColumnSection_0.BarDiameter / 2.0);
		double num2 = Math.Max(1.0, rectColumnSection_0.Cx / 2.0 - rectColumnSection_0.Cover - rectColumnSection_0.BarDiameter / 2.0);
		bool flag = !string.IsNullOrEmpty(string_17) && string_17 != "<Không chọn>";
		bool flag2 = !string.IsNullOrEmpty(string_18) && string_18 != "<Không chọn>";
		foreach (EtabsColumnForce item3 in list_7)
		{
			double num3 = 0.0;
			double num4 = 0.0;
			bool flag3 = false;
			double item = Math.Round(item3.Station, 3);
			string item2 = item3.UniqueName ?? "";
			if (flag && dictionary_1.TryGetValue((item2, item, string_17), out var value))
			{
				num3 += Math.Abs(value.M2) + Math.Max(0.0, 0.0 - value.P) * num / 1000.0;
				num4 += Math.Abs(value.M3) + Math.Max(0.0, 0.0 - value.P) * num2 / 1000.0;
				flag3 = true;
			}
			if (flag2 && dictionary_1.TryGetValue((item2, item, string_18), out var value2))
			{
				num3 += Math.Abs(value2.M2) + Math.Max(0.0, 0.0 - value2.P) * num / 1000.0;
				num4 += Math.Abs(value2.M3) + Math.Max(0.0, 0.0 - value2.P) * num2 / 1000.0;
				flag3 = true;
			}
			double num5 = Math.Abs(item3.M2) + Math.Max(0.0, 0.0 - item3.P) * num / 1000.0;
			double num6 = Math.Abs(item3.M3) + Math.Max(0.0, 0.0 - item3.P) * num2 / 1000.0;
			double num7 = ((flag3 && !(num5 <= 1E-06)) ? (num3 / num5) : 1.0);
			double num8 = ((flag3 && !(num6 <= 1E-06)) ? (num4 / num6) : 1.0);
			if (!(num7 <= 1.0))
			{
				num7 = 1.0;
			}
			if (!(num8 <= 1.0))
			{
				num8 = 1.0;
			}
			list_8.Add(new ColumnComboForce
			{
				Combo = item3.Combo,
				Station = item3.Station,
				P_kN = item3.P,
				V2_kN = item3.V2,
				V3_kN = item3.V3,
				M22_kNm = item3.M2,
				M33_kNm = item3.M3,
				Ratio_ML_X = num7,
				Ratio_ML_Y = num8
			});
		}
	}

	private RectColumnSection jkKmZgIjevB()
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
			StirrupGrade = StirrupGrade,
			GammaB = GammaB,
			UseCustomPhiL = UseCustomPhiL,
			CustomPhiLValue = CustomPhiLValue
		};
	}

	private bool ynlmZaitFCK()
	{
		if (!(MaterialPropertyTables.GetConcrete(ConcreteGrade).Rb > 0.0) || MaterialPropertyTables.yBfjIkkTI0I(RebarGrade).Rs <= 0.0)
		{
			LicenseGuard.tOJnY6IkaNh(bool_1: false);
			Ub0mP8ElPlO("RbDisplay");
			Ub0mP8ElPlO("RsDisplay");
			Ub0mP8ElPlO("RswDisplay");
		}
		if (!(MaterialPropertyTables.GetConcrete(ConcreteGrade).Rb > 0.0) || MaterialPropertyTables.yBfjIkkTI0I(RebarGrade).Rs <= 0.0)
		{
			StatusText = "Chưa xác thực được cường độ vật liệu (Rb=0, Rs=0). Vui lòng kiểm tra kết nối mạng và đăng nhập License.";
			return false;
		}
		return true;
	}

	private void t4amZKES4H5(object object_1)
	{
		try
		{
			if (ttGmRqayxhm != null)
			{
				foreach (ColumnCheckResult item in ttGmRqayxhm)
				{
					item.PropertyChanged -= rK1mPcyVGOf;
				}
			}
			CheckResults.Clear();
			if (ColumnForces.Count != 0)
			{
				if (!ynlmZaitFCK())
				{
					return;
				}
				Dictionary<string, string> dictionary = (from a in FrameAssignments
					where !string.IsNullOrWhiteSpace(a.UniqueName)
					group a by a.UniqueName).ToDictionary((IGrouping<string, FrameSectionAssignment> g) => g.Key, (IGrouping<string, FrameSectionAssignment> g) => g.First().AnalysisSect);
				Dictionary<string, (double, double)> dictionary2 = (from s in FrameSections
					where !string.IsNullOrWhiteSpace(s.Name)
					group s by s.Name).ToDictionary((IGrouping<string, RectFrameSection> g) => g.Key, (IGrouping<string, RectFrameSection> g) =>
				{
					RectFrameSection rectFrameSection = g.First();
					return (Cx: rectFrameSection.Depth_t3, Cy: rectFrameSection.Width_t2);
				});
				var list = (from f in ColumnForces
					group f by new { f.Group, f.Story }).ToList();
				bool flag = dictionary.Count > 0 && dictionary2.Count > 0;
				foreach (var item2 in list)
				{
					List<EtabsColumnForce> list2 = item2.ToList();
					EtabsColumnForce etabsColumnForce = list2[0];
					string LAivbeffjJu = item2.Key.Story;
					string text = item2.Key.Group ?? etabsColumnForce.Label;
					List<string> list3 = (from l in list2.Select((EtabsColumnForce f) => f.Label).Distinct()
						orderby l
						select l).ToList();
					string label = text;
					if (list3.Count > 0 && text != list3[0])
					{
						label = text + " (" + string.Join(", ", list3) + ")";
					}
					string uniqueName = etabsColumnForce.UniqueName;
					double height = etabsColumnForce.Height;
					double num = Cx;
					double num2 = Cy;
					if (flag && !string.IsNullOrEmpty(uniqueName) && dictionary.TryGetValue(uniqueName, out var value) && !string.IsNullOrEmpty(value) && dictionary2.TryGetValue(value, out var value2))
					{
						(num, num2) = value2;
					}
					double num3 = ((!(height > 0.0)) ? ColumnHeight : height);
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
						StirrupGrade = StirrupGrade,
						GammaB = GammaB,
						UseCustomPhiL = UseCustomPhiL,
						CustomPhiLValue = CustomPhiLValue
					};
					HashSet<string> vsWvblmqC4f = new HashSet<string>(from f in list2
						select f.UniqueName into u
						where !string.IsNullOrEmpty(u)
						select u);
					List<EtabsColumnForce> list_ = (from f in list2
						group f by (UniqueName: f.UniqueName ?? "", Station: Math.Round(f.Station, 3), Combo: f.Combo ?? "") into g
						select g.First()).ToList();
					Dictionary<(string, double, string), EtabsColumnForce> dictionary_ = fvqmZOa4hom(NcxmRVSD15D.Where((EtabsColumnForce f) =>
					{
						if (!(f.Story == LAivbeffjJu))
						{
							return false;
						}
						return vsWvblmqC4f.Count == 0 || vsWvblmqC4f.Contains(f.UniqueName ?? "");
					}).ToList());
					YgRmZqiHsur(rectColumnSection2, list_, dictionary_, LongTermCombo1, LongTermCombo2, out var list_2);
					string key = LAivbeffjJu + "|" + text;
					if (E8cmRg1DoCk.TryGetValue(key, out var value3))
					{
						(rectColumnSection2.Nx, rectColumnSection2.Ny, rectColumnSection2.BarDiameter) = value3;
					}
					else
					{
						fw2mPCfG4t6(rectColumnSection2, list_2);
					}
					string rebarDisplay = $"{rectColumnSection2.TotalBars}d{rectColumnSection2.BarDiameter:F0}";
					string sectionDisplay = $"{num:F0}x{num2:F0}";
					List<InteractionCurvePoint> list_3 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: true);
					List<InteractionCurvePoint> list_4 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: false);
					foreach (ColumnComboForce item3 in list_2)
					{
						ColumnCheckResult columnCheckResult = ColumnCapacityCalculator.d5umj5y594B(rectColumnSection2, item3, list_3, list_4, CFJmPsEHgPR(), F0pmPHvUwup());
						columnCheckResult.Story = LAivbeffjJu;
						columnCheckResult.Group = text;
						columnCheckResult.Label = label;
						columnCheckResult.UniqueName = string.Join(",", list2.Select((EtabsColumnForce f) => f.UniqueName).Distinct());
						columnCheckResult.SectionDisplay = sectionDisplay;
						columnCheckResult.HeightDisplay = num3;
						columnCheckResult.X = etabsColumnForce.X;
						columnCheckResult.Y = etabsColumnForce.Y;
						columnCheckResult.ZBase = etabsColumnForce.ZBase;
						columnCheckResult.Angle = etabsColumnForce.Angle;
						columnCheckResult.RebarDisplay = rebarDisplay;
						columnCheckResult.Nx = rectColumnSection2.Nx;
						columnCheckResult.Ny = rectColumnSection2.Ny;
						columnCheckResult.BarDiameter = rectColumnSection2.BarDiameter;
						columnCheckResult.FoundationHeight = zQlmRRkUxvX;
						columnCheckResult.DowelHorizontalBend = Il2mRJ0IyXU;
						columnCheckResult.TopAnchorLength = nsHmRDckxC3;
						columnCheckResult.SpliceGap = hv0mRb4uRYX;
						columnCheckResult.SteelRatio = rectColumnSection2.SteelRatio;
						columnCheckResult.MaxSteelRatioLimit = MaxSteelRatioLimit;
						columnCheckResult.PropertyChanged += rK1mPcyVGOf;
						CheckResults.Add(columnCheckResult);
					}
				}
				ColumnCheckResult columnCheckResult2 = CheckResults.OrderBy((ColumnCheckResult r) => r.FS).FirstOrDefault();
				if (columnCheckResult2 != null)
				{
					if (!kejmZ7NvRiI(columnCheckResult2.SectionDisplay, out var double_, out var double_2))
					{
						double_ = Cx;
						double_2 = Cy;
					}
					RectColumnSection lH0bRJmNir0TehZsfJSF_ = new RectColumnSection
					{
						Cx = double_,
						Cy = double_2,
						Cover = Cover,
						BarDiameter = ((columnCheckResult2.BarDiameter <= 0.0) ? BarDiameter : columnCheckResult2.BarDiameter),
						Nx = ((columnCheckResult2.Nx <= 0) ? Nx : columnCheckResult2.Nx),
						Ny = ((columnCheckResult2.Ny <= 0) ? Ny : columnCheckResult2.Ny),
						ColumnHeight = ((columnCheckResult2.HeightDisplay <= 0.0) ? ColumnHeight : columnCheckResult2.HeightDisplay),
						PsiX = PsiX,
						PsiY = PsiY,
						ConcreteGrade = ConcreteGrade,
						RebarGrade = RebarGrade,
						StirrupGrade = StirrupGrade,
						GammaB = GammaB,
						UseCustomPhiL = UseCustomPhiL,
						CustomPhiLValue = CustomPhiLValue
					};
					List<InteractionCurvePoint> list_5 = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: true);
					List<InteractionCurvePoint> list_6 = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: false);
					DiagramPoints = ColumnCapacityCalculator.fwOmjyPP9iy(list_5, list_6, columnCheckResult2.Mx_star, columnCheckResult2.My_star, columnCheckResult2.Mxy_star);
					Ub0mP8ElPlO("DiagramPoints");
				}
				ttGmRqayxhm = CheckResults.ToList();
				Ub0mP8ElPlO("ColumnGroups");
				M9qmZyAEU2m();
				zpwmZIwkhbc();
				if (!string.IsNullOrEmpty(SelectedColumnLabel))
				{
					SCKmZ4ANF9E(SelectedColumnLabel);
				}
				if (!string.IsNullOrEmpty(Selected3DColumnLabel))
				{
					fB9mZoNJMQL(Selected3DColumnLabel);
				}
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
				aYPmZpOJLWT();
				if (CheckResults.Count > 0)
				{
					SelectedCheckResult = CheckResults.OrderBy((ColumnCheckResult r) => r.FS).First();
				}
			}
			else
			{
				StatusText = "Chua co noi luc. Nhap tu ETABS hoac them thu cong.";
			}
		}
		catch (Exception ex)
		{
			StatusText = "Loi: " + ex.Message;
		}
	}

	private void pPAmZEgM1Z1(object object_1)
	{
		OYLmZklWenb(object_1);
	}

	public void SCKmZ4ANF9E(string string_17)
	{
		SelectedColumnStack.Clear();
		SelectedColumnLabel = string_17;
		if (string.IsNullOrEmpty(string_17))
		{
			return;
		}
		foreach (ColumnCheckResult item in (from r in ttGmRqayxhm
			where r.Group == string_17
			group r by r.Story into g
			select g.OrderBy((ColumnCheckResult r) => r.FS).First() into r
			orderby r.ZBase descending
			select r).ToList())
		{
			SelectedColumnStack.Add(item);
		}
	}

	public void fB9mZoNJMQL(string string_17)
	{
		Selected3DColumnStack.Clear();
		Selected3DColumnLabel = string_17;
		if (string.IsNullOrEmpty(string_17))
		{
			return;
		}
		foreach (ColumnCheckResult item in (from r in ttGmRqayxhm
			where r.Group == string_17
			group r by r.Story into g
			select g.OrderBy((ColumnCheckResult r) => r.FS).First() into r
			orderby r.ZBase descending
			select r).ToList())
		{
			Selected3DColumnStack.Add(item);
		}
		ColumnCheckResult columnCheckResult = null;
		if (Selected3DColumn != null)
		{
			columnCheckResult = Selected3DColumnStack.FirstOrDefault((ColumnCheckResult item) => item.Story == Selected3DColumn.Story);
		}
		if (columnCheckResult == null)
		{
			columnCheckResult = Selected3DColumnStack.FirstOrDefault();
		}
		if (columnCheckResult != null)
		{
			rMKmJvl8Ugs = columnCheckResult;
			qPtmJGpji5j = columnCheckResult;
			Ub0mP8ElPlO("Selected3DColumn");
			Ub0mP8ElPlO("Selected3DPlanDetailItem");
			QeQmDcNjGPU?.Invoke();
		}
	}

	private void OYLmZklWenb(object object_1)
	{
		try
		{
			EtabsStatus = "Dang ket noi...";
			xidmPt0YWBo = new EtabsColumnConnector();
			gn0mPzCIGdT = true;
			EtabsStatus = "Da ket noi ETABS";
			ComboFilters.Clear();
			AvailableCombos.Clear();
			AvailableCombos.Add("<Không chọn>");
			List<string> list = xidmPt0YWBo.imAm30WMBqZ();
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
			List<string> list2 = xidmPt0YWBo.rAWm32OfB8W();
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
			Ub0mP8ElPlO("ShowFilters");
			EtabsStatus = $"Da ket noi. {list.Count} combos, {list2.Count} tangs. Chon roi bam 'Doc Noi Luc'.";
		}
		catch (Exception ex)
		{
			EtabsStatus = "Loi: " + ex.Message;
			gn0mPzCIGdT = false;
			Ub0mP8ElPlO("ShowFilters");
		}
	}

	private void IP6mZAxTyUx(object object_1)
	{
		try
		{
			if (xidmPt0YWBo != null && xidmPt0YWBo.IsConnected)
			{
				List<string> list = xidmPt0YWBo.NLSm3fOD7vU();
				if (list.Count == 0)
				{
					list = xidmPt0YWBo.Gsgm3InomR8();
					if (list.Count == 0)
					{
						EtabsStatus = "Khong tim thay Cot (chua ky tu C) nao trong mo hinh ETABS!";
						return;
					}
					EtabsStatus = $"Tu dong lay {list.Count} cot tu mo hinh.";
				}
				List<string> list2 = (from f in ComboFilters
					where f.IsSelected
					select f.Name).ToList();
				List<string> list3 = (from f in StoryFilters
					where f.IsSelected
					select f.Name).ToList();
				if (list2.Count != 0)
				{
					FrameAssignments.Clear();
					List<FrameSectionAssignment> source = xidmPt0YWBo.Lg6m3yPTylw(list);
					List<string> list_ = (from a in source
						select a.AnalysisSect into value2
						where !string.IsNullOrWhiteSpace(value2)
						select value2).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
					FrameSections.Clear();
					List<RectFrameSection> list4 = xidmPt0YWBo.Y0Tm3S6RCq6(list_);
					foreach (RectFrameSection item5 in list4)
					{
						FrameSections.Add(item5);
					}
					HashSet<string> HP3vb3V7shc = new HashSet<string>(list4.Select((RectFrameSection s) => s.Name), StringComparer.OrdinalIgnoreCase);
					List<FrameSectionAssignment> list5 = source.Where((FrameSectionAssignment a) => HP3vb3V7shc.Contains(a.AnalysisSect)).ToList();
					HashSet<string> RPyvbZ3GUYk = new HashSet<string>(list5.Select((FrameSectionAssignment a) => a.UniqueName), StringComparer.OrdinalIgnoreCase);
					int num = list.Count - RPyvbZ3GUYk.Count;
					list = list.Where((string item5) => RPyvbZ3GUYk.Contains(item5)).ToList();
					foreach (FrameSectionAssignment item6 in list5)
					{
						FrameAssignments.Add(item6);
					}
					if (list.Count != 0)
					{
						if (list4.Count > 0)
						{
							RectFrameSection rectFrameSection = list4.First();
							Cx = rectFrameSection.Depth_t3;
							Cy = rectFrameSection.Width_t2;
						}
						Dictionary<string, double> dictionary = new Dictionary<string, double>();
						foreach (string item7 in list)
						{
							double num2 = xidmPt0YWBo.oOum35lAYPI(item7);
							if (num2 > 0.0)
							{
								dictionary[item7] = Math.Round(num2, 0);
							}
						}
						ColumnForces.Clear();
						List<EtabsColumnForce> list6 = xidmPt0YWBo.UDTm38FNYmX(list, list2);
						foreach (EtabsColumnForce item8 in list6)
						{
							if (dictionary.TryGetValue(item8.UniqueName, out var value))
							{
								item8.Height = value;
							}
						}
						if (list3.Count > 0)
						{
							HashSet<string> dZKvbRJlO3Z = new HashSet<string>(list3);
							list6 = list6.Where((EtabsColumnForce f) => dZKvbRJlO3Z.Contains(f.Story)).ToList();
						}
						wGVmZYlxxLK(list6);
						double num3 = ((list6.Count <= 0) ? 0.0 : list6.Max((EtabsColumnForce f) => f.Height));
						if (!(num3 <= 0.0))
						{
							ColumnHeight = num3;
						}
						else if (dictionary.Count > 0)
						{
							double num4 = dictionary.Values.Max();
							if (num4 > 0.0)
							{
								ColumnHeight = num4;
							}
						}
						NcxmRVSD15D = new List<EtabsColumnForce>(list6);
						ColumnForces.Clear();
						foreach (EtabsColumnForce item9 in list6)
						{
							ColumnForces.Add(item9);
						}
						ColumnFilters.Clear();
						foreach (string item10 in (from x in list6.Select((EtabsColumnForce f) => f.Label).Distinct()
							orderby x
							select x).ToList())
						{
							ColumnFilters.Add(new FilterOptionItem
							{
								Name = item10,
								IsSelected = true
							});
						}
						Ub0mP8ElPlO("ForceLineCount");
						Ub0mP8ElPlO("ComboCount");
						EtabsStatus = ((num <= 0) ? $"Da doc {list.Count} cot chu nhat, {list6.Count} dong noi luc" : $"Da doc {list.Count} cot chu nhat, loai {num} cot khong phu hop, {list6.Count} dong noi luc");
						StatusText = $"ETABS: {list6.Count} dong tu {list2.Count} combos, {list3.Count} tangs";
						try
						{
							(List<double>, List<string>, List<double>, List<string>) tuple = xidmPt0YWBo.qWKm31lW4nQ();
							List<double> item = tuple.Item1;
							List<string> item2 = tuple.Item2;
							List<double> item3 = tuple.Item3;
							List<string> item4 = tuple.Item4;
							pnqmJCTlmSa = item;
							YXSmJeFMVYj = item2;
							lMMmJipFdIV = item3;
							qxgmJlZGVZK = item4;
						}
						catch
						{
						}
						try
						{
							EtabsImportReader etabsImportReader = new EtabsImportReader();
							if (etabsImportReader.OLymtc8aEYe())
							{
								Etabs3DModelData = etabsImportReader.gfTmtTbhwcZ();
							}
						}
						catch
						{
						}
						AxisXButtons.Clear();
						AxisYButtons.Clear();
						if (pnqmJCTlmSa != null)
						{
							for (int num5 = 0; num5 < pnqmJCTlmSa.Count; num5++)
							{
								string name = ((YXSmJeFMVYj == null || num5 >= YXSmJeFMVYj.Count) ? (num5 + 1).ToString() : YXSmJeFMVYj[num5]);
								AxisXButtons.Add(new ColumnGridLine
								{
									Name = name,
									Direction = "X",
									Coordinate = pnqmJCTlmSa[num5]
								});
							}
						}
						if (lMMmJipFdIV != null)
						{
							for (int num6 = 0; num6 < lMMmJipFdIV.Count; num6++)
							{
								string name2 = ((qxgmJlZGVZK == null || num6 >= qxgmJlZGVZK.Count) ? ((char)(65 + num6)).ToString() : qxgmJlZGVZK[num6]);
								AxisYButtons.Add(new ColumnGridLine
								{
									Name = name2,
									Direction = "Y",
									Coordinate = lMMmJipFdIV[num6]
								});
							}
						}
						MEOmZ0MKO2h();
					}
					else
					{
						ColumnForces.Clear();
						NcxmRVSD15D.Clear();
						ColumnFilters.Clear();
						Ub0mP8ElPlO("ForceLineCount");
						Ub0mP8ElPlO("ComboCount");
						EtabsStatus = "Khong co cot tiet dien chu nhat de doc noi luc.";
						StatusText = $"Da loai {num} cot tron hoac tiet dien khong phai chu nhat.";
					}
				}
				else
				{
					EtabsStatus = "Chua chon Combo nao!";
				}
			}
			else
			{
				EtabsStatus = "Chua ket noi. Bam 'Ket Noi ETABS' truoc.";
			}
		}
		catch (Exception ex)
		{
			EtabsStatus = "Loi: " + ex.Message;
		}
	}

	private void FkUmZFMepJl()
	{
		if (NcxmRVSD15D.Count > 0)
		{
			wGVmZYlxxLK(NcxmRVSD15D);
			JpSmPbSfSky(null);
			if (CheckResults.Count > 0)
			{
				t4amZKES4H5(null);
			}
		}
	}

	private void wGVmZYlxxLK(List<EtabsColumnForce> list_7)
	{
		if (EnableAutoGroup)
		{
			if (list_7 == null || list_7.Count == 0)
			{
				return;
			}
			Dictionary<string, string> dictionary = (from a in FrameAssignments
				where !string.IsNullOrWhiteSpace(a.UniqueName)
				group a by a.UniqueName).ToDictionary((IGrouping<string, FrameSectionAssignment> g) => g.Key, (IGrouping<string, FrameSectionAssignment> g) => g.First().AnalysisSect);
			Dictionary<string, (double, double)> dictionary2 = (from s in FrameSections
				where !string.IsNullOrWhiteSpace(s.Name)
				group s by s.Name).ToDictionary((IGrouping<string, RectFrameSection> g) => g.Key, (IGrouping<string, RectFrameSection> g) =>
			{
				RectFrameSection rectFrameSection = g.First();
				return (Cx: Math.Round(rectFrameSection.Depth_t3, 0), Cy: Math.Round(rectFrameSection.Width_t2, 0));
			});
			double SGsvbDKKUav = list_7.Min((EtabsColumnForce f) => f.ZBase);
			Dictionary<string, (string, double, double, int, double)> dictionary3 = new Dictionary<string, (string, double, double, int, double)>();
			foreach (string l4ZvbBPMydS in list_7.Select((EtabsColumnForce f) => f.Label).Distinct().ToList())
			{
				List<EtabsColumnForce> list = (from f in list_7
					where f.Label == l4ZvbBPMydS
					group f by new { f.Story, f.UniqueName } into g
					select g.First() into f
					orderby f.ZBase descending, f.UniqueName
					select f).ToList();
				string text = "";
				double num = 0.0;
				foreach (EtabsColumnForce item5 in list)
				{
					double num2 = 300.0;
					double num3 = 300.0;
					if (!string.IsNullOrEmpty(item5.UniqueName) && dictionary.TryGetValue(item5.UniqueName, out var value) && !string.IsNullOrEmpty(value) && dictionary2.TryGetValue(value, out var value2))
					{
						(num2, num3) = value2;
					}
					if (num2 * num3 > num)
					{
						num = num2 * num3;
					}
					text += $"{item5.Story}_{num2}x{num3}";
					if (GroupByAngle)
					{
						double num4 = (item5.Angle % 180.0 + 180.0) % 180.0;
						if (!(num4 < 179.9))
						{
							num4 = 0.0;
						}
						text += $"_a{Math.Round(num4, 0)}";
					}
					text += "|";
				}
				double item = list.Min((EtabsColumnForce f) => f.ZBase);
				double item2 = list.Max((EtabsColumnForce f) => f.ZBase);
				int item3 = list.Select((EtabsColumnForce f) => f.Story).Distinct().Count();
				dictionary3[l4ZvbBPMydS] = (text, item, item2, item3, num);
			}
			List<IGrouping<string, KeyValuePair<string, (string, double, double, int, double)>>> source = dictionary3.GroupBy((KeyValuePair<string, (string Signature, double MinZ, double MaxZ, int StoryCount, double MaxArea)> kvp) => kvp.Value.Signature).ToList();
			Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
			TinhCotTCVNNaturalStringComparer yy8vbb0RW2f = new TinhCotTCVNNaturalStringComparer();
			var source2 = source.Select((IGrouping<string, KeyValuePair<string, (string Signature, double MinZ, double MaxZ, int StoryCount, double MaxArea)>> g) =>
			{
				KeyValuePair<string, (string, double, double, int, double)> keyValuePair = g.First();
				double num7 = g.Min((KeyValuePair<string, (string Signature, double MinZ, double MaxZ, int StoryCount, double MaxArea)> kvp) => kvp.Value.MinZ);
				double maxZ = g.Max((KeyValuePair<string, (string Signature, double MinZ, double MaxZ, int StoryCount, double MaxArea)> kvp) => kvp.Value.MaxZ);
				int item4 = keyValuePair.Value.Item4;
				double maxArea = g.Max((KeyValuePair<string, (string Signature, double MinZ, double MaxZ, int StoryCount, double MaxArea)> kvp) => kvp.Value.MaxArea);
				bool isPlanted = num7 - SGsvbDKKUav > 1.0;
				string minLabel = g.Select((KeyValuePair<string, (string Signature, double MinZ, double MaxZ, int StoryCount, double MaxArea)> kvp) => kvp.Key).OrderBy((string x) => x, yy8vbb0RW2f).First();
				return new
				{
					Group = g,
					MinZ = num7,
					MaxZ = maxZ,
					StoryCount = item4,
					MaxArea = maxArea,
					IsPlanted = isPlanted,
					MinLabel = minLabel
				};
			}).ToList();
			var list2 = source2.Where(g => !g.IsPlanted).OrderByDescending(g => g.StoryCount).ThenByDescending(g => g.MaxArea)
				.ThenBy(g => g.MinLabel, yy8vbb0RW2f)
				.ToList();
			var list3 = source2.Where(g => g.IsPlanted).OrderBy(g => g.MinZ).ThenByDescending(g => g.StoryCount)
				.ThenByDescending(g => g.MaxArea)
				.ThenBy(g => g.MinLabel, yy8vbb0RW2f)
				.ToList();
			string text2 = ((!string.IsNullOrEmpty(GroupPrefix)) ? GroupPrefix : "GC");
			int num5 = 1;
			foreach (var item6 in list2)
			{
				string value3 = $"{text2}{num5++}";
				foreach (KeyValuePair<string, (string, double, double, int, double)> item7 in item6.Group)
				{
					dictionary4[item7.Key] = value3;
				}
			}
			string value4 = ((!text2.Equals("C", StringComparison.OrdinalIgnoreCase)) ? (text2 + "c") : "Cc");
			int num6 = 1;
			foreach (var item8 in list3)
			{
				string value5 = $"{value4}{num6++}";
				foreach (KeyValuePair<string, (string, double, double, int, double)> item9 in item8.Group)
				{
					dictionary4[item9.Key] = value5;
				}
			}
			{
				foreach (EtabsColumnForce item10 in list_7)
				{
					if (dictionary4.TryGetValue(item10.Label, out var value6))
					{
						item10.Group = value6;
					}
				}
				return;
			}
		}
		foreach (EtabsColumnForce item11 in list_7)
		{
			item11.Group = item11.Label;
		}
	}

	private void ULOmZd1hvPG(ObservableCollection<FilterOptionItem> observableCollection_19, bool bool_43)
	{
		foreach (FilterOptionItem item in observableCollection_19)
		{
			item.IsSelected = bool_43;
		}
	}

	private void aYPmZpOJLWT()
	{
		if (ttGmRqayxhm.Count == 0)
		{
			return;
		}
		List<string> list_ = (from x in ttGmRqayxhm.Select((ColumnCheckResult x) => x.Story).Distinct()
			orderby x
			select x).ToList();
		mwNmZtMM1kO(ResultStories, list_);
		List<string> list_2 = (from x in ttGmRqayxhm.Select((ColumnCheckResult x) => x.Label).Distinct()
			orderby x
			select x).ToList();
		mwNmZtMM1kO(ResultLabels, list_2);
		CheckResults.Clear();
		IEnumerable<ColumnCheckResult> source = ttGmRqayxhm.AsEnumerable();
		source = from r in source
			group r by $"{r.Story}|{r.Label}|{r.Combo}" into g
			select g.OrderBy((ColumnCheckResult r) => r.FS).First();
		List<string> lDpvbw5HQtA = (from f in ResultStories
			where f.IsSelected
			select f.Name).ToList();
		List<string> k4KvbQvouH8 = (from f in ResultLabels
			where f.IsSelected
			select f.Name).ToList();
		if (lDpvbw5HQtA.Count > 0)
		{
			source = source.Where((ColumnCheckResult r) => lDpvbw5HQtA.Contains(r.Story));
		}
		if (k4KvbQvouH8.Count > 0)
		{
			source = source.Where((ColumnCheckResult r) => k4KvbQvouH8.Contains(r.Label));
		}
		if (Es0mROYghBe)
		{
			source = from r in source
				group r by r.Story + "|" + r.Label into g
				select g.OrderBy((ColumnCheckResult r) => r.FS).First();
		}
		if (KfhmDsOG6Tu)
		{
			source = source.Where((ColumnCheckResult r) => !r.IsPass);
		}
		if (xCdmDHDxeQt)
		{
			source = source.Where((ColumnCheckResult r) => r.IsOverSteelRatio);
		}
		foreach (ColumnCheckResult item in source)
		{
			CheckResults.Add(item);
		}
		string text = "Hien thi ";
		if (!Es0mROYghBe && !KfhmDsOG6Tu && !xCdmDHDxeQt && lDpvbw5HQtA.Count == 0 && k4KvbQvouH8.Count == 0)
		{
			text += "tat ca";
		}
		text += $" {CheckResults.Count} dong (tu {ttGmRqayxhm.Count} tong)";
		StatusText = text;
	}

	private void mwNmZtMM1kO(ObservableCollection<FilterOptionItem> observableCollection_19, List<string> list_7)
	{
		List<FilterOptionItem> source = observableCollection_19.ToList();
		foreach (FilterOptionItem item in source.Where((FilterOptionItem e) => !list_7.Contains(e.Name)).ToList())
		{
			item.PropertyChanged -= GlCmZzNuKL1;
			observableCollection_19.Remove(item);
		}
		foreach (string ug1vb0o8IWW in list_7)
		{
			if (!source.Any((FilterOptionItem e) => e.Name == ug1vb0o8IWW))
			{
				FilterOptionItem filterOptionItem = new FilterOptionItem
				{
					Name = ug1vb0o8IWW,
					IsSelected = false
				};
				filterOptionItem.PropertyChanged += GlCmZzNuKL1;
				observableCollection_19.Add(filterOptionItem);
			}
		}
		List<FilterOptionItem> list = observableCollection_19.OrderBy((FilterOptionItem f) => f.Name).ToList();
		observableCollection_19.Clear();
		foreach (FilterOptionItem item2 in list)
		{
			observableCollection_19.Add(item2);
		}
	}

	private void GlCmZzNuKL1(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			aYPmZpOJLWT();
		}
	}

	private int[] KDHmPVwXIXY()
	{
		int[] array = (from f in DiameterFilters
			where f.IsSelected
			select int.Parse(f.Name.Replace("d", "")) into d
			orderby d
			select d).ToArray();
		if (array.Length == 0)
		{
			return LQPmbjAUOm1;
		}
		return array;
	}

	public void fNemPn4SGwi()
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

	public List<double> CFJmPsEHgPR()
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

	public List<(int, int)> F0pmPHvUwup()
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

	private int q94mPU0e5ar(double double_27)
	{
		foreach (EdgeBarLimit item in EdgeBarLimits.OrderBy((EdgeBarLimit x) => x.EdgeLimit).ToList())
		{
			if (!(double_27 > item.EdgeLimit))
			{
				return item.MaxBars;
			}
		}
		return 99;
	}

	private bool eM9mPL7QFWZ(RectColumnSection rectColumnSection_0, List<ColumnComboForce> list_7, out int int_7, out int int_8, out int int_9, out double double_27, bool bool_43 = false)
	{
		int_7 = 0;
		int_8 = 0;
		int_9 = 0;
		double_27 = 0.0;
		if (list_7.Count != 0)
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
			int[] array = KDHmPVwXIXY();
			foreach (int num5 in array)
			{
				int val = q94mPU0e5ar(cx);
				int val2 = q94mPU0e5ar(cy);
				int val3 = Math.Max(2, (int)Math.Floor((cx - 2.0 * cover - (double)num5) / ((double)num5 + 50.0)) + 1);
				int val4 = Math.Max(2, (int)Math.Floor((cy - 2.0 * cover - (double)num5) / ((double)num5 + 50.0)) + 1);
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
					double PoXvbfKjfqK = cx / cy;
					list = list.OrderBy(((int nx, int ny) p) => Math.Abs((double)p.nx / (double)p.ny - PoXvbfKjfqK)).ToList();
					foreach (var item3 in list)
					{
						int item = item3.Item1;
						int item2 = item3.Item2;
						rectColumnSection_0.BarDiameter = num5;
						rectColumnSection_0.Nx = item;
						rectColumnSection_0.Ny = item2;
						double steelRatio = rectColumnSection_0.SteelRatio;
						if ((!bool_43 && steelRatio > MaxSteelRatioLimit) || steelRatio < 0.5)
						{
							continue;
						}
						List<InteractionCurvePoint> list_8 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection_0, bool_0: true);
						List<InteractionCurvePoint> list_9 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection_0, bool_0: false);
						bool flag = true;
						double num7 = double.MaxValue;
						foreach (ColumnComboForce item4 in list_7)
						{
							ColumnCheckResult columnCheckResult = ColumnCapacityCalculator.d5umj5y594B(rectColumnSection_0, item4, list_8, list_9, CFJmPsEHgPR(), F0pmPHvUwup());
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
						int_7 = num5;
						int_8 = item;
						int_9 = item2;
						double_27 = num7;
						rectColumnSection_0.BarDiameter = barDiameter;
						rectColumnSection_0.Nx = nx;
						rectColumnSection_0.Ny = ny;
						return true;
					}
				}
			}
			if (num4 >= 0.0)
			{
				int_7 = num;
				int_8 = num2;
				int_9 = num3;
				double_27 = num4;
			}
			rectColumnSection_0.BarDiameter = barDiameter;
			rectColumnSection_0.Nx = nx;
			rectColumnSection_0.Ny = ny;
			return false;
		}
		return false;
	}

	private void fw2mPCfG4t6(RectColumnSection rectColumnSection_0, List<ColumnComboForce> list_7)
	{
		if (!eM9mPL7QFWZ(rectColumnSection_0, list_7, out var int_, out var int_2, out var int_3, out var double_))
		{
			if (!eM9mPL7QFWZ(rectColumnSection_0, list_7, out int_, out int_2, out int_3, out double_, bool_43: true))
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

	private void xQTmPigGZAK(object object_1)
	{
		if (!ynlmZaitFCK())
		{
			return;
		}
		ColumnCheckResult selectedCheckResult = SelectedCheckResult;
		if (selectedCheckResult != null)
		{
			if (!kejmZ7NvRiI(selectedCheckResult.SectionDisplay, out var double_, out var double_2))
			{
				double_ = Cx;
				double_2 = Cy;
			}
			RectColumnSection lH0bRJmNir0TehZsfJSF_ = new RectColumnSection
			{
				Cx = double_,
				Cy = double_2,
				Cover = Cover,
				BarDiameter = ((selectedCheckResult.BarDiameter <= 0.0) ? BarDiameter : selectedCheckResult.BarDiameter),
				Nx = ((selectedCheckResult.Nx <= 0) ? Nx : selectedCheckResult.Nx),
				Ny = ((selectedCheckResult.Ny <= 0) ? Ny : selectedCheckResult.Ny),
				ColumnHeight = ((selectedCheckResult.HeightDisplay <= 0.0) ? ColumnHeight : selectedCheckResult.HeightDisplay),
				PsiX = PsiX,
				PsiY = PsiY,
				ConcreteGrade = ConcreteGrade,
				RebarGrade = RebarGrade,
				StirrupGrade = StirrupGrade,
				GammaB = GammaB,
				UseCustomPhiL = UseCustomPhiL,
				CustomPhiLValue = CustomPhiLValue
			};
			List<InteractionCurvePoint> list_ = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: true);
			List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: false);
			DiagramPoints = ColumnCapacityCalculator.fwOmjyPP9iy(list_, list_2, selectedCheckResult.Mx_star, selectedCheckResult.My_star, selectedCheckResult.Mxy_star);
			Ub0mP8ElPlO("DiagramPoints");
			CurrentGroupInfo = $"{selectedCheckResult.Label} @ {selectedCheckResult.Story} ({selectedCheckResult.SectionDisplay}, H={selectedCheckResult.HeightDisplay:F0})";
			StatusText = "Bieu do: " + selectedCheckResult.Label + " @ " + selectedCheckResult.Story;
		}
		else
		{
			StatusText = "Hay chon 1 dong ket qua truoc.";
		}
	}

	private void bHBmPeoOTVL(object object_1)
	{
		if (!ynlmZaitFCK())
		{
			return;
		}
		if (CheckResults.Count == 0)
		{
			StatusText = "Chua co ket qua. Nhan Tinh Toan truoc.";
			return;
		}
		ColumnCheckResult columnCheckResult = CheckResults.OrderBy((ColumnCheckResult r) => r.FS).First();
		if (!kejmZ7NvRiI(columnCheckResult.SectionDisplay, out var double_, out var double_2))
		{
			double_ = Cx;
			double_2 = Cy;
		}
		RectColumnSection lH0bRJmNir0TehZsfJSF_ = new RectColumnSection
		{
			Cx = double_,
			Cy = double_2,
			Cover = Cover,
			BarDiameter = ((columnCheckResult.BarDiameter <= 0.0) ? BarDiameter : columnCheckResult.BarDiameter),
			Nx = ((columnCheckResult.Nx <= 0) ? Nx : columnCheckResult.Nx),
			Ny = ((columnCheckResult.Ny <= 0) ? Ny : columnCheckResult.Ny),
			ColumnHeight = ((columnCheckResult.HeightDisplay <= 0.0) ? ColumnHeight : columnCheckResult.HeightDisplay),
			PsiX = PsiX,
			PsiY = PsiY,
			ConcreteGrade = ConcreteGrade,
			RebarGrade = RebarGrade,
			StirrupGrade = StirrupGrade,
			GammaB = GammaB,
			UseCustomPhiL = UseCustomPhiL,
			CustomPhiLValue = CustomPhiLValue
		};
		List<InteractionCurvePoint> list_ = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: true);
		List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: false);
		DiagramPoints = ColumnCapacityCalculator.fwOmjyPP9iy(list_, list_2, columnCheckResult.Mx_star, columnCheckResult.My_star, columnCheckResult.Mxy_star);
		Ub0mP8ElPlO("DiagramPoints");
		CurrentGroupInfo = $"Worst: {columnCheckResult.Label} @ {columnCheckResult.Story} (FS={columnCheckResult.FS:F2})";
		StatusText = $"Bieu do worst case: {columnCheckResult.Label} @ {columnCheckResult.Story}, FS={columnCheckResult.FS:F2}";
	}

	private void IU1mPlkD0Ys(ColumnCheckResult columnCheckResult_5)
	{
		if (!string.IsNullOrEmpty(columnCheckResult_5.SectionDisplay))
		{
			string[] array = columnCheckResult_5.SectionDisplay.Split('x');
			if (array.Length == 2)
			{
				if (double.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					Cx = result;
				}
				if (double.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					Cy = result2;
				}
			}
		}
		if (!(columnCheckResult_5.HeightDisplay <= 0.0))
		{
			ColumnHeight = columnCheckResult_5.HeightDisplay;
		}
		if (!(columnCheckResult_5.BarDiameter <= 0.0))
		{
			BarDiameter = columnCheckResult_5.BarDiameter;
		}
		if (columnCheckResult_5.Nx > 0)
		{
			Nx = columnCheckResult_5.Nx;
		}
		if (columnCheckResult_5.Ny > 0)
		{
			Ny = columnCheckResult_5.Ny;
		}
		CurrentGroupInfo = $"{columnCheckResult_5.Label} @ {columnCheckResult_5.Story} ({columnCheckResult_5.SectionDisplay}, H={columnCheckResult_5.HeightDisplay:F0})";
		RectColumnSection lH0bRJmNir0TehZsfJSF_ = jkKmZgIjevB();
		List<InteractionCurvePoint> list_ = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: true);
		List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: false);
		DiagramPoints = ColumnCapacityCalculator.fwOmjyPP9iy(list_, list_2, columnCheckResult_5.Mx_star, columnCheckResult_5.My_star, columnCheckResult_5.Mxy_star);
		Ub0mP8ElPlO("DiagramPoints");
		WorstResult = columnCheckResult_5;
		HasDetailedResult = true;
	}

	private void ks9mPMSUe40(object object_1)
	{
		try
		{
			if (!ynlmZaitFCK())
			{
				return;
			}
			ColumnCheckResult sRqvbWbeQxP = SelectedCheckResult;
			if (sRqvbWbeQxP != null)
			{
				RectColumnSection rectColumnSection2 = jkKmZgIjevB();
				string pyXvb8BZ8Gb = ((!string.IsNullOrEmpty(sRqvbWbeQxP.Group)) ? sRqvbWbeQxP.Group : sRqvbWbeQxP.Label);
				HashSet<string> fSIvb5YqppY = new HashSet<string>(from s in (sRqvbWbeQxP.UniqueName ?? "").Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
					select s.Trim());
				List<EtabsColumnForce> list = NcxmRVSD15D.Where((EtabsColumnForce f) => f.Story == sRqvbWbeQxP.Story && ((!string.IsNullOrEmpty(pyXvb8BZ8Gb) && (f.Group ?? f.Label) == pyXvb8BZ8Gb) || fSIvb5YqppY.Contains(f.UniqueName ?? "") || f.Label == sRqvbWbeQxP.Label)).ToList();
				List<EtabsColumnForce> list2 = (from f in list
					group f by (UniqueName: f.UniqueName ?? "", Station: Math.Round(f.Station, 3), Combo: f.Combo ?? "") into g
					select g.First()).ToList();
				if (list2.Count != 0)
				{
					Dictionary<(string, double, string), EtabsColumnForce> dictionary_ = fvqmZOa4hom(list);
					YgRmZqiHsur(rectColumnSection2, list2, dictionary_, LongTermCombo1, LongTermCombo2, out var list_);
					List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: true);
					List<InteractionCurvePoint> list_3 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: false);
					DiagramPoints = ColumnCapacityCalculator.fwOmjyPP9iy(list_2, list_3, sRqvbWbeQxP.Mx_star, sRqvbWbeQxP.My_star, sRqvbWbeQxP.Mxy_star);
					Ub0mP8ElPlO("DiagramPoints");
					if (!string.IsNullOrEmpty(pyXvb8BZ8Gb))
					{
						E8cmRg1DoCk[sRqvbWbeQxP.Story + "|" + pyXvb8BZ8Gb] = (rectColumnSection2.Nx, rectColumnSection2.Ny, rectColumnSection2.BarDiameter);
						Ub0mP8ElPlO("HasManualOverrides");
					}
					string rebarDisplay = $"{rectColumnSection2.TotalBars}d{rectColumnSection2.BarDiameter:F0}";
					string text = $"{rectColumnSection2.Cx:F0}x{rectColumnSection2.Cy:F0}";
					List<ColumnCheckResult> first = ttGmRqayxhm.Where((ColumnCheckResult r) => r.Story == sRqvbWbeQxP.Story && ((!string.IsNullOrEmpty(pyXvb8BZ8Gb) && (r.Group ?? r.Label) == pyXvb8BZ8Gb) || r.Label == sRqvbWbeQxP.Label)).ToList();
					List<ColumnCheckResult> list3 = CheckResults.Where((ColumnCheckResult r) =>
					{
						if (!(r.Story == sRqvbWbeQxP.Story))
						{
							return false;
						}
						return (!string.IsNullOrEmpty(pyXvb8BZ8Gb) && (r.Group ?? r.Label) == pyXvb8BZ8Gb) || r.Label == sRqvbWbeQxP.Label;
					}).ToList();
					List<ColumnCheckResult> list4 = first.Concat(list3).Distinct().ToList();
					Cr5mJMEoFRk = true;
					try
					{
						EtabsColumnForce etabsColumnForce = list2.FirstOrDefault();
						foreach (ColumnCheckResult RgOvb1OTLEK in list4)
						{
							ColumnComboForce columnComboForce = list_.FirstOrDefault((ColumnComboForce l) => l.Combo == RgOvb1OTLEK.Combo && Math.Abs(l.Station - RgOvb1OTLEK.Station) < 0.01);
							if (columnComboForce != null)
							{
								ColumnCheckResult columnCheckResult = ColumnCapacityCalculator.d5umj5y594B(rectColumnSection2, columnComboForce, list_2, list_3, CFJmPsEHgPR(), F0pmPHvUwup());
								RgOvb1OTLEK.Nz = columnCheckResult.Nz;
								RgOvb1OTLEK.Mx_star = columnCheckResult.Mx_star;
								RgOvb1OTLEK.My_star = columnCheckResult.My_star;
								RgOvb1OTLEK.Mxy_star = columnCheckResult.Mxy_star;
								RgOvb1OTLEK.Eta_x = columnCheckResult.Eta_x;
								RgOvb1OTLEK.Eta_y = columnCheckResult.Eta_y;
								RgOvb1OTLEK.Theta = columnCheckResult.Theta;
								RgOvb1OTLEK.FS = columnCheckResult.FS;
								RgOvb1OTLEK.UpdateCalculation(columnCheckResult);
								RgOvb1OTLEK.SectionDisplay = text;
								RgOvb1OTLEK.HeightDisplay = rectColumnSection2.ColumnHeight;
								if (etabsColumnForce != null)
								{
									RgOvb1OTLEK.X = etabsColumnForce.X;
									RgOvb1OTLEK.Y = etabsColumnForce.Y;
									RgOvb1OTLEK.ZBase = etabsColumnForce.ZBase;
									RgOvb1OTLEK.Angle = etabsColumnForce.Angle;
								}
								RgOvb1OTLEK.Nx = rectColumnSection2.Nx;
								RgOvb1OTLEK.Ny = rectColumnSection2.Ny;
								RgOvb1OTLEK.BarDiameter = rectColumnSection2.BarDiameter;
								RgOvb1OTLEK.RebarDisplay = rebarDisplay;
								RgOvb1OTLEK.SteelRatio = rectColumnSection2.SteelRatio;
								RgOvb1OTLEK.MaxSteelRatioLimit = MaxSteelRatioLimit;
							}
						}
					}
					finally
					{
						Cr5mJMEoFRk = false;
					}
					Ub0mP8ElPlO("CheckResults");
					zpwmZIwkhbc();
					if (!string.IsNullOrEmpty(SelectedColumnLabel) && SelectedColumnLabel == pyXvb8BZ8Gb)
					{
						SCKmZ4ANF9E(SelectedColumnLabel);
					}
					if (!string.IsNullOrEmpty(Selected3DColumnLabel) && Selected3DColumnLabel == pyXvb8BZ8Gb)
					{
						fB9mZoNJMQL(Selected3DColumnLabel);
					}
					PassCount = Enumerable.Count(CheckResults, (ColumnCheckResult r) => r.IsPass);
					FailCount = Enumerable.Count(CheckResults, (ColumnCheckResult r) => !r.IsPass);
					if (CheckResults.Count > 0)
					{
						ColumnCheckResult columnCheckResult2 = CheckResults.OrderBy((ColumnCheckResult r) => r.FS).First();
						FsMin = columnCheckResult2.FS;
						FsMinCombo = columnCheckResult2.Combo;
						WorstResult = columnCheckResult2;
					}
					CurrentGroupInfo = $"{sRqvbWbeQxP.Label} @ {sRqvbWbeQxP.Story} ({text}, H={rectColumnSection2.ColumnHeight:F0})";
					StatusText = $"Cap nhat nhom {pyXvb8BZ8Gb}@{sRqvbWbeQxP.Story}: {Enumerable.Count(list3, (ColumnCheckResult r) => r.IsPass)}/{list3.Count} dat, mu={rectColumnSection2.SteelRatio:F2}%";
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

	private void WwQmP9cpbG3(object object_1)
	{
		try
		{
			if (ttGmRqayxhm.Count == 0)
			{
				StatusText = "Chua co ket qua. Nhan Tinh Toan (F5) truoc.";
				return;
			}
			foreach (KeyValuePair<string, (int, int, double)> item in (from r in CheckResults
				group r by r.Story + "|" + r.Group).ToDictionary((IGrouping<string, ColumnCheckResult> g) => g.Key, (IGrouping<string, ColumnCheckResult> g) =>
			{
				ColumnCheckResult columnCheckResult = g.First();
				return (Nx: columnCheckResult.Nx, Ny: columnCheckResult.Ny, D: columnCheckResult.BarDiameter);
			}))
			{
				E8cmRg1DoCk[item.Key] = item.Value;
			}
			foreach (ColumnCheckResult item2 in SelectedColumnStack)
			{
				string key = item2.Story + "|" + item2.Group;
				E8cmRg1DoCk[key] = (item2.Nx, item2.Ny, item2.BarDiameter);
			}
			foreach (ColumnCheckResult item3 in Selected3DColumnStack)
			{
				string key2 = item3.Story + "|" + item3.Group;
				E8cmRg1DoCk[key2] = (item3.Nx, item3.Ny, item3.BarDiameter);
			}
			Ub0mP8ElPlO("HasManualOverrides");
			t4amZKES4H5(null);
			StatusText = "Da tinh toan lai toan bo du lieu dua tren bo tri thep cap nhat.";
		}
		catch (Exception ex)
		{
			StatusText = "Loi khi cap nhat thep: " + ex.Message;
		}
	}

	private void ziUmPxNVYiv(object object_1)
	{
		List<string> columnGroups = ColumnGroups;
		if (columnGroups != null && columnGroups.Count != 0)
		{
			int num = columnGroups.IndexOf(SelectedColumnGroup);
			if (num > 0)
			{
				SelectedColumnGroup = columnGroups[num - 1];
			}
			else
			{
				SelectedColumnGroup = columnGroups[columnGroups.Count - 1];
			}
		}
	}

	private void aF9mPmiwLcW(object object_1)
	{
		List<string> columnGroups = ColumnGroups;
		if (columnGroups != null && columnGroups.Count != 0)
		{
			int num = columnGroups.IndexOf(SelectedColumnGroup);
			if (num < 0 || num >= columnGroups.Count - 1)
			{
				SelectedColumnGroup = columnGroups[0];
			}
			else
			{
				SelectedColumnGroup = columnGroups[num + 1];
			}
		}
	}

	private void ynVmPjJFG2c(object object_1)
	{
		string text = ((!string.IsNullOrEmpty(Selected3DColumnLabel)) ? Selected3DColumnLabel : SelectedColumnGroup);
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(EditingGroupName))
		{
			pn1mPNCU7vU(text, EditingGroupName);
		}
	}

	public void pn1mPNCU7vU(string string_17, string string_18)
	{
		if (string.IsNullOrWhiteSpace(string_17) || string.IsNullOrWhiteSpace(string_18))
		{
			return;
		}
		string_18 = string_18.Trim();
		if (string_17 == string_18)
		{
			return;
		}
		if (ttGmRqayxhm != null)
		{
			foreach (ColumnCheckResult item in ttGmRqayxhm.Where((ColumnCheckResult x) => x.Group == string_17))
			{
				item.OldGroup = string_18;
				item.Group = string_18;
				if (item.Label == null || !item.Label.StartsWith(string_17))
				{
					if (item.Label == string_17)
					{
						item.Label = string_18;
					}
				}
				else
				{
					item.Label = string_18 + item.Label.Substring(string_17.Length);
				}
			}
		}
		if (NcxmRVSD15D != null)
		{
			foreach (EtabsColumnForce item2 in NcxmRVSD15D.Where((EtabsColumnForce x) => x.Group == string_17))
			{
				item2.Group = string_18;
			}
		}
		foreach (string item3 in E8cmRg1DoCk.Keys.Where((string k) => k.EndsWith("|" + string_17)).ToList())
		{
			(int, int, double) value = E8cmRg1DoCk[item3];
			string key = item3.Substring(0, item3.Length - string_17.Length - 1) + "|" + string_18;
			E8cmRg1DoCk[key] = value;
			E8cmRg1DoCk.Remove(item3);
		}
		Ub0mP8ElPlO("ColumnGroups");
		if (mEMmDeRtjjY == string_17)
		{
			mEMmDeRtjjY = string_18;
			Ub0mP8ElPlO("SelectedColumnGroup");
		}
		if (iRRmJBOauOi == string_17)
		{
			iRRmJBOauOi = string_18;
			Ub0mP8ElPlO("Selected3DColumnLabel");
			fB9mZoNJMQL(string_18);
		}
		if (SelectedColumnLabel == string_17)
		{
			SelectedColumnLabel = string_18;
			SCKmZ4ANF9E(string_18);
		}
		cy3mDjbdCed = string_18;
		Ub0mP8ElPlO("EditingGroupName");
		zpwmZIwkhbc();
		StatusText = $"Đã đổi tên nhóm từ {string_17} thành {string_18}.";
	}

	private void rK1mPcyVGOf(object sender, PropertyChangedEventArgs e)
	{
		if (Cr5mJMEoFRk || WwVmbm9OD4u)
		{
			return;
		}
		ColumnCheckResult GInvbABHW9T = sender as ColumnCheckResult;
		if (GInvbABHW9T == null)
		{
			return;
		}
		if (!(e.PropertyName == "Group"))
		{
			if (e.PropertyName == "Nx" || e.PropertyName == "Ny" || e.PropertyName == "BarDiameter")
			{
				GUMmP3KSuP4(GInvbABHW9T.Story, GInvbABHW9T.Group, GInvbABHW9T.Nx, GInvbABHW9T.Ny, GInvbABHW9T.BarDiameter, GInvbABHW9T);
			}
			else if (!(e.PropertyName == "FoundationHeight"))
			{
				if (!(e.PropertyName == "DowelHorizontalBend"))
				{
					if (!(e.PropertyName == "TopAnchorLength"))
					{
						if (e.PropertyName == "SpliceGap")
						{
							JY0mPTKLHQ8(GInvbABHW9T.Group ?? GInvbABHW9T.Label, (ColumnCheckResult r) =>
							{
								r.SpliceGap = GInvbABHW9T.SpliceGap;
							}, GInvbABHW9T);
						}
					}
					else
					{
						JY0mPTKLHQ8(GInvbABHW9T.Group ?? GInvbABHW9T.Label, (ColumnCheckResult r) =>
						{
							r.TopAnchorLength = GInvbABHW9T.TopAnchorLength;
						}, GInvbABHW9T);
					}
				}
				else
				{
					JY0mPTKLHQ8(GInvbABHW9T.Group ?? GInvbABHW9T.Label, (ColumnCheckResult r) =>
					{
						r.DowelHorizontalBend = GInvbABHW9T.DowelHorizontalBend;
					}, GInvbABHW9T);
				}
			}
			else
			{
				JY0mPTKLHQ8(GInvbABHW9T.Group ?? GInvbABHW9T.Label, (ColumnCheckResult r) =>
				{
					r.FoundationHeight = GInvbABHW9T.FoundationHeight;
				}, GInvbABHW9T);
			}
		}
		else if (!string.IsNullOrEmpty(GInvbABHW9T.OldGroup) && !string.IsNullOrEmpty(GInvbABHW9T.Group) && GInvbABHW9T.OldGroup != GInvbABHW9T.Group)
		{
			WwVmbm9OD4u = true;
			try
			{
				pn1mPNCU7vU(GInvbABHW9T.OldGroup, GInvbABHW9T.Group);
			}
			finally
			{
				WwVmbm9OD4u = false;
			}
		}
	}

	private void JY0mPTKLHQ8(string string_17, Action<ColumnCheckResult> action_9, ColumnCheckResult columnCheckResult_5)
	{
		try
		{
			Cr5mJMEoFRk = true;
			foreach (ColumnCheckResult item in ttGmRqayxhm.Where((ColumnCheckResult r) => (r.Group ?? r.Label) == string_17).ToList())
			{
				if (item != columnCheckResult_5)
				{
					action_9(item);
				}
			}
		}
		finally
		{
			Cr5mJMEoFRk = false;
		}
	}

	private void GUMmP3KSuP4(string string_17, string string_18, int int_7, int int_8, double double_27, ColumnCheckResult columnCheckResult_5)
	{
		try
		{
			Cr5mJMEoFRk = true;
			foreach (ColumnCheckResult item in ttGmRqayxhm.Where((ColumnCheckResult r) => r.Story == string_17 && r.Group == string_18).ToList())
			{
				if (item != columnCheckResult_5)
				{
					item.Nx = int_7;
					item.Ny = int_8;
					item.BarDiameter = double_27;
				}
			}
			foreach (ColumnCheckResult item2 in SelectedColumnStack)
			{
				if (item2.Story == string_17 && item2.Group == string_18 && item2 != columnCheckResult_5)
				{
					item2.Nx = int_7;
					item2.Ny = int_8;
					item2.BarDiameter = double_27;
				}
			}
		}
		finally
		{
			Cr5mJMEoFRk = false;
		}
	}

	private void eUymPZYasXD(object object_1)
	{
		if (!(object_1 is ColumnCheckResult columnCheckResult))
		{
			return;
		}
		int num = 0;
		foreach (ColumnCheckResult item in SelectedColumnStack)
		{
			if (item != columnCheckResult)
			{
				item.Nx = columnCheckResult.Nx;
				item.Ny = columnCheckResult.Ny;
				num++;
			}
		}
		if (num > 0)
		{
			WwQmP9cpbG3(null);
		}
	}

	private void gFcmPPryy6I(object object_1)
	{
		if (!(object_1 is ColumnCheckResult columnCheckResult))
		{
			return;
		}
		int num = 0;
		foreach (ColumnCheckResult item in SelectedColumnStack)
		{
			if (item != columnCheckResult)
			{
				item.BarDiameter = columnCheckResult.BarDiameter;
				num++;
			}
		}
		if (num > 0)
		{
			WwQmP9cpbG3(null);
		}
	}

	private void pxkmPRILaVN(object object_1)
	{
		if (!(object_1 is ColumnCheckResult columnCheckResult))
		{
			return;
		}
		int num = 0;
		foreach (ColumnCheckResult item in Selected3DColumnStack)
		{
			if (item != columnCheckResult)
			{
				item.Nx = columnCheckResult.Nx;
				item.Ny = columnCheckResult.Ny;
				num++;
			}
		}
		if (num > 0)
		{
			WwQmP9cpbG3(null);
		}
	}

	private void RbbmPJ1VrKU(object object_1)
	{
		if (!(object_1 is ColumnCheckResult columnCheckResult))
		{
			return;
		}
		int num = 0;
		foreach (ColumnCheckResult item in Selected3DColumnStack)
		{
			if (item != columnCheckResult)
			{
				item.BarDiameter = columnCheckResult.BarDiameter;
				num++;
			}
		}
		if (num > 0)
		{
			WwQmP9cpbG3(null);
		}
	}

	private void eMjmPDoZVWZ(object object_1)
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
				if (ttGmRqayxhm.Count == 0)
				{
					return;
				}
				int nx = columnCheckResult.Nx;
				int ny = columnCheckResult.Ny;
				double barDiameter = columnCheckResult.BarDiameter;
				string AT9vvVPVOgw = columnCheckResult.Group;
				int num = 0;
				foreach (ColumnCheckResult item in ttGmRqayxhm.Where((ColumnCheckResult x) => x.Group == AT9vvVPVOgw))
				{
					if (item.Nx != nx || item.Ny != ny || Math.Abs(item.BarDiameter - barDiameter) > 0.1)
					{
						item.Nx = nx;
						item.Ny = ny;
						item.BarDiameter = barDiameter;
						E8cmRg1DoCk[item.Story + "|" + AT9vvVPVOgw] = (nx, ny, barDiameter);
						num++;
					}
				}
				if (num <= 0)
				{
					StatusText = "Toan bo group " + AT9vvVPVOgw + " da cap nhat thep nay roi.";
					return;
				}
				WwQmP9cpbG3(null);
				StatusText = $"Da dong bo thep ({nx}x{ny} d{barDiameter:F0}) cho toan bo group {AT9vvVPVOgw}.";
			}
		}
		catch (Exception ex)
		{
			StatusText = "Loi khi ap dung thep cot: " + ex.Message;
		}
	}

	private void JpSmPbSfSky(object object_1)
	{
		if (NcxmRVSD15D.Count != 0)
		{
			HashSet<string> bKkvvC4U76r = (from f in ColumnFilters
				where f.IsSelected
				select f.Name).ToHashSet();
			HashSet<string> yBHvvL0ESyu = (from f in StoryFilters
				where f.IsSelected
				select f.Name).ToHashSet();
			HashSet<string> NiyvviFYxk0 = (from f in ComboFilters
				where f.IsSelected
				select f.Name).ToHashSet();
			IEnumerable<EtabsColumnForce> enumerable = NcxmRVSD15D.AsEnumerable();
			if (yBHvvL0ESyu.Count > 0 && yBHvvL0ESyu.Count < StoryFilters.Count)
			{
				enumerable = enumerable.Where((EtabsColumnForce f) => yBHvvL0ESyu.Contains(f.Story));
			}
			if (bKkvvC4U76r.Count > 0 && bKkvvC4U76r.Count < ColumnFilters.Count)
			{
				enumerable = enumerable.Where((EtabsColumnForce f) => bKkvvC4U76r.Contains(f.Label));
			}
			if (NiyvviFYxk0.Count > 0 && NiyvviFYxk0.Count < ComboFilters.Count)
			{
				enumerable = enumerable.Where((EtabsColumnForce f) => NiyvviFYxk0.Contains(f.Combo));
			}
			ColumnForces.Clear();
			foreach (EtabsColumnForce item in enumerable)
			{
				ColumnForces.Add(item);
			}
			Ub0mP8ElPlO("ForceLineCount");
			Ub0mP8ElPlO("ComboCount");
			StatusText = $"Da loc: {ColumnForces.Count}/{NcxmRVSD15D.Count} dong noi luc";
		}
		else
		{
			StatusText = "Chua co du lieu. Doc tu ETABS truoc.";
		}
	}

	private static string AsKmPvTBPAM(string string_17, string string_18, string string_19)
	{
		if (!string.IsNullOrEmpty(string_17))
		{
			IEnumerable<string> values = from s in string_17.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
				select s.Trim() into s
				select string.Equals(s, string_18, StringComparison.Ordinal) ? string_19 : s;
			return string.Join(",", values);
		}
		return string_17;
	}

	private void C1omPBqcwKA(object object_1)
	{
		try
		{
			if (!ynlmZaitFCK())
			{
				return;
			}
			if (ColumnForces.Count != 0 || NcxmRVSD15D.Count != 0)
			{
				ColumnCheckResult uKTvvxBsiVp = SelectedCheckResult;
				List<EtabsColumnForce> list;
				if (uKTvvxBsiVp != null)
				{
					string VUJvvmZn4Pd = (string.IsNullOrEmpty(uKTvvxBsiVp.Group) ? uKTvvxBsiVp.Label : uKTvvxBsiVp.Group);
					HashSet<string> xwLvvjD0D2s = new HashSet<string>(from s in (uKTvvxBsiVp.UniqueName ?? "").Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
						select s.Trim());
					list = (from f in NcxmRVSD15D.Where((EtabsColumnForce f) =>
						{
							if (!(f.Story == uKTvvxBsiVp.Story))
							{
								return false;
							}
							return (!string.IsNullOrEmpty(VUJvvmZn4Pd) && (f.Group ?? f.Label) == VUJvvmZn4Pd) || xwLvvjD0D2s.Contains(f.UniqueName ?? "") || f.Label == uKTvvxBsiVp.Label;
						})
						group f by (UniqueName: f.UniqueName ?? "", Station: Math.Round(f.Station, 3), Combo: f.Combo ?? "") into g
						select g.First()).ToList();
					if (list.Count == 0)
					{
						list = ColumnForces.ToList();
					}
				}
				else
				{
					list = ColumnForces.ToList();
				}
				if (list.Count == 0)
				{
					StatusText = "Khong co noi luc nao sau khi loc.";
					return;
				}
				StatusText = "Dang tim bo tri thep toi uu...";
				RectColumnSection rectColumnSection2 = jkKmZgIjevB();
				Dictionary<(string, double, string), EtabsColumnForce> dictionary_ = fvqmZOa4hom((NcxmRVSD15D.Count <= 0) ? list : NcxmRVSD15D);
				YgRmZqiHsur(rectColumnSection2, list, dictionary_, LongTermCombo1, LongTermCombo2, out var list_);
				if (!eM9mPL7QFWZ(rectColumnSection2, list_, out var int_, out var int_2, out var int_3, out var double_))
				{
					if (eM9mPL7QFWZ(rectColumnSection2, list_, out int_, out int_2, out int_3, out double_, bool_43: true))
					{
						BarDiameter = int_;
						Nx = int_2;
						Ny = int_3;
						rectColumnSection2.BarDiameter = int_;
						rectColumnSection2.Nx = int_2;
						rectColumnSection2.Ny = int_3;
						StatusText = $"Canh bao: Phai mo rong ham luong thep. De xuat: {rectColumnSection2.TotalBars}d{int_} (mu={rectColumnSection2.SteelRatio:F2}% > Max, FS_min={double_:F2})";
					}
					else
					{
						StatusText = "Khong tim thay bo tri thep nao (toi da 10 thanh moi phuong) dat an toan. Vui long tang tiet dien!";
					}
				}
				else
				{
					BarDiameter = int_;
					Nx = int_2;
					Ny = int_3;
					rectColumnSection2.BarDiameter = int_;
					rectColumnSection2.Nx = int_2;
					rectColumnSection2.Ny = int_3;
					StatusText = $"De xuat: {rectColumnSection2.TotalBars}d{int_} (As={rectColumnSection2.TotalSteelArea:F0}mm2, mu={rectColumnSection2.SteelRatio:F2}%, FS_min={double_:F2})";
				}
				if (SelectedCheckResult != null)
				{
					ks9mPMSUe40(null);
				}
			}
			else
			{
				StatusText = "Chua co noi luc. Nhap tu ETABS truoc.";
			}
		}
		catch (Exception ex)
		{
			StatusText = "Loi de xuat: " + ex.Message;
		}
	}

	private void aK7mPG0lDOH(object object_1)
	{
		if (xidmPt0YWBo != null && xidmPt0YWBo.IsConnected)
		{
			if (CheckResults.Count != 0)
			{
				try
				{
					int num = 0;
					int num2 = 0;
					Dictionary<string, ColumnCheckResult> dictionary = new Dictionary<string, ColumnCheckResult>();
					foreach (EtabsColumnForce SaavvcI25Mo in NcxmRVSD15D)
					{
						if (!string.IsNullOrEmpty(SaavvcI25Mo.UniqueName) && !dictionary.ContainsKey(SaavvcI25Mo.UniqueName))
						{
							ColumnCheckResult columnCheckResult = ttGmRqayxhm.FirstOrDefault((ColumnCheckResult r) => r.Group == SaavvcI25Mo.Group && r.Story == SaavvcI25Mo.Story);
							if (columnCheckResult != null)
							{
								dictionary[SaavvcI25Mo.UniqueName] = columnCheckResult;
							}
						}
					}
					foreach (KeyValuePair<string, ColumnCheckResult> item in dictionary)
					{
						string P0xvvRwqC5F = item.Key;
						ColumnCheckResult value = item.Value;
						string text = value.SteelRatio.ToString("F2", CultureInfo.InvariantCulture);
						string text2 = value.RebarDisplay + "(" + text + "%)";
						string text3 = text2;
						if (!(P0xvvRwqC5F == text3))
						{
							bool flag = xidmPt0YWBo.L3cm3uLdxfX(P0xvvRwqC5F, text3);
							int num3 = 1;
							while (!flag && num3 <= 50)
							{
								text3 = text2 + "_" + value.Label;
								if (num3 > 1)
								{
									text3 += $"_{num3}";
								}
								if (P0xvvRwqC5F == text3)
								{
									flag = true;
									break;
								}
								flag = xidmPt0YWBo.L3cm3uLdxfX(P0xvvRwqC5F, text3);
								num3++;
							}
							if (!flag)
							{
								num2++;
							}
							else
							{
								num++;
								foreach (EtabsColumnForce item2 in NcxmRVSD15D.Where((EtabsColumnForce f) => f.UniqueName == P0xvvRwqC5F))
								{
									item2.UniqueName = text3;
								}
								foreach (EtabsColumnForce item3 in ColumnForces.Where((EtabsColumnForce f) => f.UniqueName == P0xvvRwqC5F))
								{
									item3.UniqueName = text3;
								}
								foreach (FrameSectionAssignment item4 in FrameAssignments.Where((FrameSectionAssignment a) => a.UniqueName == P0xvvRwqC5F))
								{
									item4.UniqueName = text3;
								}
								foreach (ColumnCheckResult item5 in ttGmRqayxhm)
								{
									item5.UniqueName = AsKmPvTBPAM(item5.UniqueName, P0xvvRwqC5F, text3);
								}
								foreach (ColumnCheckResult checkResult in CheckResults)
								{
									checkResult.UniqueName = AsKmPvTBPAM(checkResult.UniqueName, P0xvvRwqC5F, text3);
								}
								foreach (ColumnPlanItem item6 in OBpmJUfre4t.Where((ColumnPlanItem p) => p.UniqueName == P0xvvRwqC5F))
								{
									item6.UniqueName = text3;
								}
							}
						}
					}
					xidmPt0YWBo.RefreshView();
					Ub0mP8ElPlO("PlanColumnItems");
					StatusText = $"Ghi UniqueName: {num} thanh cong, {num2} trung/loi.";
					JpSmPbSfSky(null);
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

	private void faImPhqeJoC(object object_1)
	{
		if (CheckResults.Count == 0)
		{
			StatusText = "Chua co ket qua de xuat (Hay bam Tinh toan truoc).";
			return;
		}
		try
		{
			ExportSelectionWindow exportSelectionWindow2 = new ExportSelectionWindow(CheckResults.Select((ColumnCheckResult r) => string.IsNullOrEmpty(r.Group) ? r.Label : r.Group).Distinct().OrderBy((string x) => x, new TinhCotTCVNNaturalStringComparer())
				.ToList());
			Window window = GetOwnerWindow?.Invoke();
			if (window != null)
			{
				exportSelectionWindow2.Owner = window;
			}
			if (exportSelectionWindow2.ShowDialog() == true)
			{
				List<string> lYCvvQ6Que0 = exportSelectionWindow2.SelectedLabels;
				if (lYCvvQ6Que0 == null || lYCvvQ6Que0.Count == 0)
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
					string ybYvvra8u9I = saveFileDialog.FileName;
					RectColumnSection Po3vvXuRLmK = jkKmZgIjevB();
					HashSet<string> LKKvv6dfrbF = (from f in ComboFilters
						where f.IsSelected
						select f.Name).ToHashSet();
					List<ColumnCheckResult> cCMvv0FUwXW = ttGmRqayxhm.Where((ColumnCheckResult r) =>
					{
						if (!lYCvvQ6Que0.Contains((!string.IsNullOrEmpty(r.Group)) ? r.Group : r.Label))
						{
							return false;
						}
						return LKKvv6dfrbF.Count == 0 || LKKvv6dfrbF.Count == ComboFilters.Count || LKKvv6dfrbF.Contains(r.Combo);
					}).ToList();
					if (cCMvv0FUwXW.Count == 0 && lYCvvQ6Que0.Count == 0)
					{
						cCMvv0FUwXW = ttGmRqayxhm.ToList();
					}
					Dictionary<string, string> quEvv20Rjg1 = null;
					try
					{
						quEvv20Rjg1 = CaptureOverviewImagesHandler?.Invoke();
					}
					catch
					{
						quEvv20Rjg1 = null;
					}
					Dispatcher M1FvvfwwSOj = Dispatcher.CurrentDispatcher;
					Task.Run(() =>
					{
						try
						{
							ColumnHtmlReportBuilder.JudmZeLnTg9(ybYvvra8u9I, "Dự Án Structural", Po3vvXuRLmK, cCMvv0FUwXW, bool_0: false, quEvv20Rjg1);
							M1FvvfwwSOj.Invoke((Action)(() =>
							{
								StatusText = "Da xuat Phu luc HTML Cot thanh cong!";
								Process.Start(new ProcessStartInfo
								{
									FileName = ybYvvra8u9I,
									UseShellExecute = true
								});
							}));
						}
						catch (Exception ex2)
						{
							Exception ex3 = ex2;
							Exception ex4 = ex3;
							M1FvvfwwSOj.Invoke<string>((Func<string>)(() => StatusText = "Loi xuat HTML: " + ex4.Message));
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

	private void hA7mPwGBH1p(object object_1)
	{
		if (CheckResults.Count == 0)
		{
			StatusText = "Chưa có kết quả để xuất (Hãy bấm Tính toán trước).";
			return;
		}
		try
		{
			ExportSelectionWindow exportSelectionWindow2 = new ExportSelectionWindow(CheckResults.Select((ColumnCheckResult r) => string.IsNullOrEmpty(r.Group) ? r.Label : r.Group).Distinct().OrderBy((string x) => x, new TinhCotTCVNNaturalStringComparer())
				.ToList());
			Window window = GetOwnerWindow?.Invoke();
			if (window != null)
			{
				exportSelectionWindow2.Owner = window;
			}
			if (exportSelectionWindow2.ShowDialog() != true)
			{
				StatusText = "Da huy xuat Excel.";
				return;
			}
			List<string> H8Rvv7LMTMh = exportSelectionWindow2.SelectedLabels;
			if (H8Rvv7LMTMh != null && H8Rvv7LMTMh.Count != 0)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "Thư mục xuất|*.folder",
					Title = "Chọn Thư Mục lưu các file Excel (Mỗi cột 1 file)",
					FileName = "Chon_Thu_Muc_Xuat_Bao_Cao"
				};
				if (saveFileDialog.ShowDialog() == true)
				{
					StatusText = "Đang xuất báo cáo Excel hàng loạt...";
					string bY7vvqcvpTy = Path.GetDirectoryName(saveFileDialog.FileName);
					RectColumnSection RDNvvapwQRo = jkKmZgIjevB();
					HashSet<string> BNFvvOskKJl = (from f in ComboFilters
						where f.IsSelected
						select f.Name).ToHashSet();
					List<ColumnCheckResult> JubvvgKs4X7 = ttGmRqayxhm.Where((ColumnCheckResult r) =>
					{
						if (!H8Rvv7LMTMh.Contains((!string.IsNullOrEmpty(r.Group)) ? r.Group : r.Label))
						{
							return false;
						}
						return BNFvvOskKJl.Count == 0 || BNFvvOskKJl.Count == ComboFilters.Count || BNFvvOskKJl.Contains(r.Combo);
					}).ToList();
					if (JubvvgKs4X7.Count == 0 && H8Rvv7LMTMh.Count == 0)
					{
						JubvvgKs4X7 = ttGmRqayxhm.ToList();
					}
					Dispatcher J1avvKJ0n0x = Dispatcher.CurrentDispatcher;
					Task.Run(() =>
					{
						try
						{
							ColumnExcelReportExporter.MZTm3E1uFbc(bY7vvqcvpTy, JubvvgKs4X7, RDNvvapwQRo, (string msg) =>
							{
								J1avvKJ0n0x.Invoke<string>((Func<string>)(() => StatusText = msg));
							});
							J1avvKJ0n0x.Invoke((Action)(() =>
							{
								StatusText = "Xuất thành công toàn bộ cấu kiện vào thư mục!";
								Process.Start(new ProcessStartInfo
								{
									FileName = bY7vvqcvpTy,
									UseShellExecute = true
								});
							}));
						}
						catch (Exception ex2)
						{
							Exception ex3 = ex2;
							Exception ex4 = ex3;
							J1avvKJ0n0x.Invoke<string>((Func<string>)(() => StatusText = "Lỗi xuất Excel: " + ex4.Message));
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

	private void iR6mPQQXixK(object object_1)
	{
		if (CheckResults.Count == 0 || string.IsNullOrEmpty(SelectedStoryToDraw))
		{
			StatusText = "Chưa có KQ hoặc chưa chọn tầng để Ghi Text Revit.";
			return;
		}
		if (uyWmRXkkuyT == null)
		{
			StatusText = "Chưa khởi tạo Handler Revit (thiếu Document).";
			return;
		}
		tkbmRrL2JZs.CurrentAction = ColumnDesignApplyHandler.ApplyAction.DrawText;
		uyWmRXkkuyT.Raise();
	}

	private void PpSmP6UQMvb(object object_1)
	{
		if (MessageBox.Show("Ban co chac chan muon xoa toan bo thong tin thiet ke cot da ghi vao Revit trong View nay?", "Xac nhan xoa", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
		{
			if (uyWmRXkkuyT == null)
			{
				StatusText = "Chưa khởi tạo Handler Revit (thiếu Document).";
				return;
			}
			tkbmRrL2JZs.CurrentAction = ColumnDesignApplyHandler.ApplyAction.ClearDesign;
			uyWmRXkkuyT.Raise();
		}
	}

	private void JbvmPrr999D(object object_1)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "HT Structural Column Database (*.htcolumn)|*.htcolumn|Etabs Column Session (*.etabscolumn)|*.etabscolumn",
			DefaultExt = ".htcolumn",
			Title = "Lưu Phiên Tính Toán Cột ETABS"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			TinhCotProjectData tinhCotProjectData = new TinhCotProjectData
			{
				Version = "2.0-SQLITE",
				Cx = Cx,
				Cy = Cy,
				Cover = Cover,
				BarDiameter = BarDiameter,
				Nx = Nx,
				Ny = Ny,
				ConcreteGrade = ConcreteGrade.ToString(),
				RebarGrade = RebarGrade.ToString(),
				StirrupGrade = StirrupGrade.ToString(),
				GammaB = GammaB,
				UseCustomPhiL = UseCustomPhiL,
				CustomPhiLValue = CustomPhiLValue,
				FsThreshold = FsThreshold,
				ColumnHeight = ColumnHeight,
				PsiX = PsiX,
				PsiY = PsiY,
				MaxSteelRatioLimit = MaxSteelRatioLimit,
				LongTermCombo1 = LongTermCombo1,
				LongTermCombo2 = LongTermCombo2,
				SelectedTextColor = SelectedTextColor,
				TextHeightMm = TextHeightMm,
				TextOffsetMm = TextOffsetMm,
				FoundationHeight = FoundationHeight,
				DowelHorizontalBend = DowelHorizontalBend,
				TopAnchorLength = TopAnchorLength,
				SpliceGap = SpliceGap,
				ShowWorstOnly = ShowWorstOnly,
				ShowFailedFsOnly = ShowFailedFsOnly,
				ShowOverSteelRatioOnly = ShowOverSteelRatioOnly,
				ShowTotalRebar = ShowTotalRebar,
				ShowSteelRatio = ShowSteelRatio,
				ShowLabel = ShowLabel,
				ShowSection = ShowSection,
				ShowSafetyFactor = ShowSafetyFactor,
				ShowUniqueName = ShowUniqueName,
				UseManualPick = UseManualPick,
				DisplayTheme = DisplayTheme?.Clone(),
				ShowPlanLabel = ShowPlanLabel,
				ShowPlanSection = ShowPlanSection,
				ShowPlanRebar = ShowPlanRebar,
				ShowPlanFS = ShowPlanFS,
				ShowPlanSteelRatio = ShowPlanSteelRatio,
				ShowPlanGrid = ShowPlanGrid,
				ShowPlanDim = ShowPlanDim,
				SelectedColorMode = SelectedColorMode,
				GroupPrefix = GroupPrefix,
				AssignGroupToMark = AssignGroupToMark,
				RevitPt1X = ((RevitPt1 != null) ? UnitUtils.ConvertFromInternalUnits(RevitPt1.X, UnitTypeId.Meters) : 0.0),
				RevitPt1Y = ((RevitPt1 != null) ? UnitUtils.ConvertFromInternalUnits(RevitPt1.Y, UnitTypeId.Meters) : 0.0),
				EtabsPt1X = EtabsPt1X,
				EtabsPt1Y = EtabsPt1Y,
				RotationAngle = RotationAngle,
				StoryMapItems = StoryMapCollection.ToList(),
				SelectedStoryToDraw = SelectedStoryToDraw,
				PlanViewStory = PlanViewStory,
				FrameAssignments = FrameAssignments.ToList(),
				FrameSections = FrameSections.ToList(),
				ColumnForces = ((NcxmRVSD15D.Count <= 0) ? ColumnForces.ToList() : NcxmRVSD15D.ToList()),
				CheckResults = ((ttGmRqayxhm.Count <= 0) ? CheckResults.ToList() : ttGmRqayxhm.ToList()),
				PlanColumnItems = ((OBpmJUfre4t == null) ? new List<ColumnPlanItem>() : OBpmJUfre4t.ToList()),
				ManualOverrides = E8cmRg1DoCk.Select((KeyValuePair<string, (int Nx, int Ny, double d)> m) => new ColumnRebarLayoutEntry
				{
					Key = m.Key,
					Nx = m.Value.Nx,
					Ny = m.Value.Ny,
					BarD = m.Value.d
				}).ToList(),
				GridXs = GridXs.ToList(),
				GridXNames = GridXNames.ToList(),
				GridYs = GridYs.ToList(),
				GridYNames = GridYNames.ToList(),
				Etabs3DModelData = Etabs3DModelData,
				ComboFilters = ComboFilters.ToList(),
				StoryFilters = StoryFilters.ToList(),
				ColumnFilters = ColumnFilters.ToList(),
				StirrupDiameterFilters = StirrupDiameterFilters.ToList(),
				StirrupSpacingConfigs = StirrupSpacingConfigs.ToList()
			};
			if (Path.GetExtension(saveFileDialog.FileName)?.ToLowerInvariant() == ".etabscolumn")
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(TinhCotProjectData));
				using StreamWriter textWriter = new StreamWriter(saveFileDialog.FileName, append: false, Encoding.UTF8);
				xmlSerializer.Serialize(textWriter, tinhCotProjectData);
			}
			else
			{
				TinhCotProjectSqliteStore.ooom3bwVoFL(saveFileDialog.FileName, tinhCotProjectData);
			}
			StatusText = "Lưu phiên thành công: " + Path.GetFileName(saveFileDialog.FileName);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi lưu file: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void sBLmPXdFloY(object object_1)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Tất cả phiên tính cột (*.htcolumn;*.etabscolumn)|*.htcolumn;*.etabscolumn|HT Structural Column Database (*.htcolumn)|*.htcolumn|Etabs Column Session (*.etabscolumn)|*.etabscolumn",
			DefaultExt = ".htcolumn",
			Title = "Mở Phiên Tính Toán Cột ETABS"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			TinhCotProjectData tinhCotProjectData;
			if (TinhCotProjectSqliteStore.Ymwm3JB1iQY(openFileDialog.FileName))
			{
				tinhCotProjectData = TinhCotProjectSqliteStore.mk0m3vclfG3(openFileDialog.FileName);
			}
			else
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(TinhCotProjectData));
				using StreamReader textReader = new StreamReader(openFileDialog.FileName, Encoding.UTF8);
				tinhCotProjectData = (TinhCotProjectData)xmlSerializer.Deserialize(textReader);
			}
			Cx = tinhCotProjectData.Cx;
			Cy = tinhCotProjectData.Cy;
			Cover = tinhCotProjectData.Cover;
			BarDiameter = tinhCotProjectData.BarDiameter;
			Nx = tinhCotProjectData.Nx;
			Ny = tinhCotProjectData.Ny;
			if (Enum.TryParse<ConcreteGrade>(tinhCotProjectData.ConcreteGrade, out var result))
			{
				ConcreteGrade = result;
			}
			if (Enum.TryParse<RebarGrade>(tinhCotProjectData.RebarGrade, out var result2))
			{
				RebarGrade = result2;
			}
			if (!string.IsNullOrEmpty(tinhCotProjectData.StirrupGrade) && Enum.TryParse<RebarGrade>(tinhCotProjectData.StirrupGrade, out var result3))
			{
				StirrupGrade = result3;
			}
			GammaB = tinhCotProjectData.GammaB;
			UseCustomPhiL = tinhCotProjectData.UseCustomPhiL;
			CustomPhiLValue = tinhCotProjectData.CustomPhiLValue;
			FsThreshold = tinhCotProjectData.FsThreshold;
			ColumnHeight = tinhCotProjectData.ColumnHeight;
			PsiX = tinhCotProjectData.PsiX;
			PsiY = tinhCotProjectData.PsiY;
			MaxSteelRatioLimit = tinhCotProjectData.MaxSteelRatioLimit;
			LongTermCombo1 = tinhCotProjectData.LongTermCombo1;
			LongTermCombo2 = tinhCotProjectData.LongTermCombo2;
			FoundationHeight = tinhCotProjectData.FoundationHeight;
			DowelHorizontalBend = tinhCotProjectData.DowelHorizontalBend;
			TopAnchorLength = tinhCotProjectData.TopAnchorLength;
			SpliceGap = tinhCotProjectData.SpliceGap;
			SelectedTextColor = tinhCotProjectData.SelectedTextColor;
			TextHeightMm = tinhCotProjectData.TextHeightMm;
			TextOffsetMm = tinhCotProjectData.TextOffsetMm;
			if (tinhCotProjectData.DisplayTheme != null)
			{
				tinhCotProjectData.DisplayTheme.EnsureInitialized();
				xLpmRjlLmRE = tinhCotProjectData.DisplayTheme;
				LqFmZrgAImy();
			}
			Es0mROYghBe = tinhCotProjectData.ShowWorstOnly;
			KfhmDsOG6Tu = tinhCotProjectData.ShowFailedFsOnly;
			xCdmDHDxeQt = tinhCotProjectData.ShowOverSteelRatioOnly;
			Ub0mP8ElPlO("ShowWorstOnly");
			Ub0mP8ElPlO("ShowFailedFsOnly");
			Ub0mP8ElPlO("ShowOverSteelRatioOnly");
			ShowTotalRebar = tinhCotProjectData.ShowTotalRebar;
			ShowSteelRatio = tinhCotProjectData.ShowSteelRatio;
			ShowLabel = tinhCotProjectData.ShowLabel;
			ShowSection = tinhCotProjectData.ShowSection;
			ShowSafetyFactor = tinhCotProjectData.ShowSafetyFactor;
			ShowUniqueName = tinhCotProjectData.ShowUniqueName;
			UseManualPick = tinhCotProjectData.UseManualPick;
			ShowPlanLabel = tinhCotProjectData.ShowPlanLabel;
			ShowPlanSection = tinhCotProjectData.ShowPlanSection;
			ShowPlanRebar = tinhCotProjectData.ShowPlanRebar;
			ShowPlanFS = tinhCotProjectData.ShowPlanFS;
			ShowPlanSteelRatio = tinhCotProjectData.ShowPlanSteelRatio;
			ShowPlanGrid = tinhCotProjectData.ShowPlanGrid;
			ShowPlanDim = tinhCotProjectData.ShowPlanDim;
			vkYmJcRjr2t = tinhCotProjectData.SelectedColorMode;
			Ha5mJT3lHmd = (string.IsNullOrEmpty(tinhCotProjectData.GroupPrefix) ? "GC" : tinhCotProjectData.GroupPrefix);
			CUCmJ3CQ4WO = tinhCotProjectData.AssignGroupToMark;
			Ub0mP8ElPlO("SelectedColorMode");
			Ub0mP8ElPlO("GroupPrefix");
			Ub0mP8ElPlO("AssignGroupToMark");
			y0JmJXHMcec = ((Math.Abs(tinhCotProjectData.RevitPt1X) <= 1E-09 && !(Math.Abs(tinhCotProjectData.RevitPt1Y) > 1E-09)) ? null : new XYZ(UnitUtils.ConvertToInternalUnits(tinhCotProjectData.RevitPt1X, UnitTypeId.Meters), UnitUtils.ConvertToInternalUnits(tinhCotProjectData.RevitPt1Y, UnitTypeId.Meters), 0.0));
			CqOmJ0w4rjm = null;
			IkTmJ2n7sQC = tinhCotProjectData.EtabsPt1X;
			fxomJfHa5Bv = tinhCotProjectData.EtabsPt1Y;
			AYnmJ8oDIr0 = tinhCotProjectData.RotationAngle;
			Ub0mP8ElPlO("RevitPt1");
			Ub0mP8ElPlO("RevitPt2");
			Ub0mP8ElPlO("EtabsPt1X");
			Ub0mP8ElPlO("EtabsPt1Y");
			Ub0mP8ElPlO("RotationAngle");
			E8cmRg1DoCk.Clear();
			foreach (ColumnRebarLayoutEntry item in tinhCotProjectData.ManualOverrides ?? new List<ColumnRebarLayoutEntry>())
			{
				E8cmRg1DoCk[item.Key] = (item.Nx, item.Ny, item.BarD);
			}
			Ub0mP8ElPlO("HasManualOverrides");
			FrameAssignments.Clear();
			foreach (FrameSectionAssignment item2 in tinhCotProjectData.FrameAssignments ?? new List<FrameSectionAssignment>())
			{
				FrameAssignments.Add(item2);
			}
			FrameSections.Clear();
			foreach (RectFrameSection item3 in tinhCotProjectData.FrameSections ?? new List<RectFrameSection>())
			{
				FrameSections.Add(item3);
			}
			ColumnForces.Clear();
			NcxmRVSD15D.Clear();
			AvailableCombos.Clear();
			foreach (EtabsColumnForce item4 in tinhCotProjectData.ColumnForces ?? new List<EtabsColumnForce>())
			{
				ColumnForces.Add(item4);
				NcxmRVSD15D.Add(item4);
			}
			List<string> list = ColumnForces.Select((EtabsColumnForce c) => c.Combo).Distinct().ToList();
			AvailableCombos.Add("<Không chọn>");
			foreach (string item5 in list)
			{
				AvailableCombos.Add(item5);
			}
			ComboFilters.Clear();
			foreach (FilterOptionItem item6 in tinhCotProjectData.ComboFilters ?? new List<FilterOptionItem>())
			{
				ComboFilters.Add(item6);
			}
			StoryFilters.Clear();
			foreach (FilterOptionItem item7 in tinhCotProjectData.StoryFilters ?? new List<FilterOptionItem>())
			{
				StoryFilters.Add(item7);
			}
			ColumnFilters.Clear();
			foreach (FilterOptionItem item8 in tinhCotProjectData.ColumnFilters ?? new List<FilterOptionItem>())
			{
				ColumnFilters.Add(item8);
			}
			if (tinhCotProjectData.StirrupDiameterFilters != null && tinhCotProjectData.StirrupDiameterFilters.Count > 0)
			{
				StirrupDiameterFilters.Clear();
				foreach (FilterOptionItem stirrupDiameterFilter in tinhCotProjectData.StirrupDiameterFilters)
				{
					StirrupDiameterFilters.Add(stirrupDiameterFilter);
				}
			}
			if (tinhCotProjectData.StirrupSpacingConfigs != null && tinhCotProjectData.StirrupSpacingConfigs.Count > 0)
			{
				StirrupSpacingConfigs.Clear();
				foreach (StirrupSpacingOption stirrupSpacingConfig in tinhCotProjectData.StirrupSpacingConfigs)
				{
					StirrupSpacingConfigs.Add(stirrupSpacingConfig);
				}
			}
			if (StirrupDiameterFilters.Count == 0 || StirrupSpacingConfigs.Count == 0)
			{
				fNemPn4SGwi();
			}
			pnqmJCTlmSa.Clear();
			pnqmJCTlmSa.AddRange(tinhCotProjectData.GridXs ?? new List<double>());
			YXSmJeFMVYj.Clear();
			YXSmJeFMVYj.AddRange(tinhCotProjectData.GridXNames ?? new List<string>());
			lMMmJipFdIV.Clear();
			lMMmJipFdIV.AddRange(tinhCotProjectData.GridYs ?? new List<double>());
			qxgmJlZGVZK.Clear();
			qxgmJlZGVZK.AddRange(tinhCotProjectData.GridYNames ?? new List<string>());
			Etabs3DModelData = tinhCotProjectData.Etabs3DModelData;
			if (tinhCotProjectData.StoryMapItems != null && tinhCotProjectData.StoryMapItems.Count > 0)
			{
				StoryMapCollection.Clear();
				foreach (StoryMapItem storyMapItem in tinhCotProjectData.StoryMapItems)
				{
					StoryMapCollection.Add(storyMapItem);
				}
			}
			AxisXButtons.Clear();
			AxisYButtons.Clear();
			if (pnqmJCTlmSa != null)
			{
				for (int num = 0; num < pnqmJCTlmSa.Count; num++)
				{
					string name = ((YXSmJeFMVYj == null || num >= YXSmJeFMVYj.Count) ? (num + 1).ToString() : YXSmJeFMVYj[num]);
					AxisXButtons.Add(new ColumnGridLine
					{
						Name = name,
						Direction = "X",
						Coordinate = pnqmJCTlmSa[num]
					});
				}
			}
			if (lMMmJipFdIV != null)
			{
				for (int num2 = 0; num2 < lMMmJipFdIV.Count; num2++)
				{
					string name2 = ((qxgmJlZGVZK != null && num2 < qxgmJlZGVZK.Count) ? qxgmJlZGVZK[num2] : ((char)(65 + num2)).ToString());
					AxisYButtons.Add(new ColumnGridLine
					{
						Name = name2,
						Direction = "Y",
						Coordinate = lMMmJipFdIV[num2]
					});
				}
			}
			MEOmZ0MKO2h();
			if (ttGmRqayxhm != null)
			{
				foreach (ColumnCheckResult item9 in ttGmRqayxhm)
				{
					item9.PropertyChanged -= rK1mPcyVGOf;
				}
			}
			ttGmRqayxhm.Clear();
			CheckResults.Clear();
			foreach (ColumnCheckResult item10 in tinhCotProjectData.CheckResults ?? new List<ColumnCheckResult>())
			{
				if (tinhCotProjectData.Version != "2.0-NM3D" && tinhCotProjectData.Version != "2.0-SQLITE" && !(tinhCotProjectData.Version ?? "").StartsWith("2.0"))
				{
					item10.FS = 0.0;
					item10.CalculationIssue = "Kết quả phiên cũ: cần tính lại bằng mô hình N-Mx-My.";
				}
				item10.PropertyChanged += rK1mPcyVGOf;
				ttGmRqayxhm.Add(item10);
				CheckResults.Add(item10);
			}
			Ub0mP8ElPlO("ColumnGroups");
			PassCount = Enumerable.Count(ttGmRqayxhm, (ColumnCheckResult r) => r.IsPass);
			FailCount = Enumerable.Count(ttGmRqayxhm, (ColumnCheckResult r) => !r.IsPass);
			IsMappedCount = Enumerable.Count(ttGmRqayxhm, (ColumnCheckResult r) => r.IsMapped);
			UnmappedCount = Enumerable.Count(ttGmRqayxhm, (ColumnCheckResult r) => !r.IsMapped);
			if (ttGmRqayxhm.Count <= 0)
			{
				FsMin = 0.0;
				FsMinCombo = "";
				WorstResult = null;
				HasDetailedResult = false;
			}
			else
			{
				ColumnCheckResult columnCheckResult = ttGmRqayxhm.OrderBy((ColumnCheckResult r) => r.FS).First();
				FsMin = columnCheckResult.FS;
				FsMinCombo = columnCheckResult.Combo;
				WorstResult = columnCheckResult;
				HasDetailedResult = true;
			}
			OBpmJUfre4t.Clear();
			foreach (ColumnPlanItem item11 in tinhCotProjectData.PlanColumnItems ?? new List<ColumnPlanItem>())
			{
				if (tinhCotProjectData.Version != "2.0-NM3D" && tinhCotProjectData.Version != "2.0-SQLITE" && !(tinhCotProjectData.Version ?? "").StartsWith("2.0"))
				{
					item11.FS = 0.0;
					item11.IsPass = false;
				}
				OBpmJUfre4t.Add(item11);
			}
			if (!string.IsNullOrEmpty(tinhCotProjectData.SelectedStoryToDraw))
			{
				SelectedStoryToDraw = tinhCotProjectData.SelectedStoryToDraw;
			}
			if (!string.IsNullOrEmpty(tinhCotProjectData.PlanViewStory))
			{
				VlFmRacxSj1 = tinhCotProjectData.PlanViewStory;
				Ub0mP8ElPlO("PlanViewStory");
			}
			gn0mPzCIGdT = true;
			EtabsStatus = "Đã nạp file (Offline Mode)";
			StatusText = "Nạp phiên thành công: " + Path.GetFileName(openFileDialog.FileName);
			M9qmZyAEU2m();
			zpwmZIwkhbc();
			aYPmZpOJLWT();
			if (CheckResults.Count > 0)
			{
				SelectedCheckResult = CheckResults.OrderBy((ColumnCheckResult r) => r.FS).First();
			}
			if (string.IsNullOrEmpty(Selected3DColumnLabel))
			{
				if (ttGmRqayxhm.Count > 0)
				{
					string text = ttGmRqayxhm.FirstOrDefault((ColumnCheckResult r) => !string.IsNullOrEmpty(r.Group))?.Group;
					if (!string.IsNullOrEmpty(text))
					{
						fB9mZoNJMQL(text);
					}
				}
			}
			else
			{
				fB9mZoNJMQL(Selected3DColumnLabel);
			}
			CommandManager.InvalidateRequerySuggested();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi định dạng file hoặc phiên bản cũ không tương thích:\n" + ex.Message, "Lỗi Nạp Dữ Liệu", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void kKJmP0UQb8n(object object_1)
	{
		if (object_1 is ColumnGridLine columnGridLine2)
		{
			Active3DGridName = columnGridLine2.Name;
			Active3DGridDir = columnGridLine2.Direction;
			Active3DGridCoord = columnGridLine2.Coordinate;
		}
	}

	public void g1cmP2KoPgn()
	{
		if (Etabs3DModelData?.Stories == null || zHpmR6XyINT == null)
		{
			return;
		}
		StoryMapCollection.Clear();
		List<Level> source = (from Level l in new FilteredElementCollector(zHpmR6XyINT).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		using IEnumerator<EtabsStoryInfo> enumerator = Etabs3DModelData.Stories.OrderBy((EtabsStoryInfo s) => s.Elevation).GetEnumerator();
		StoryMapItem storyMapItem;
		object obj;
		Level level;
		StoryMapItem item;
		for (; enumerator.MoveNext(); storyMapItem.RevitLevelName = (string)obj, storyMapItem.RevitElevation = ((level != null) ? UnitUtils.ConvertFromInternalUnits(level.Elevation, UnitTypeId.Meters) : 0.0), item = storyMapItem, StoryMapCollection.Add(item))
		{
			EtabsStoryInfo current = enumerator.Current;
			double xj2vvp5qJQj = UnitUtils.ConvertToInternalUnits(current.Elevation, UnitTypeId.Meters);
			level = source.OrderBy((Level l) => Math.Abs(l.Elevation - xj2vvp5qJQj)).FirstOrDefault();
			storyMapItem = new StoryMapItem
			{
				EtabsStory = current.Name,
				EtabsElevation = current.Elevation
			};
			if (level == null)
			{
				obj = null;
			}
			else
			{
				obj = level.Name;
				if (obj != null)
				{
					continue;
				}
			}
			obj = "";
		}
	}

	public void jLTmPfIaH4x()
	{
		if (RevitPt1 == null || RevitPt2 == null)
		{
			TranslationX = 0.0;
			TranslationY = 0.0;
			RotationAngle = 0.0;
			return;
		}
		double num = UnitUtils.ConvertFromInternalUnits(RevitPt1.X, UnitTypeId.Meters);
		double num2 = UnitUtils.ConvertFromInternalUnits(RevitPt1.Y, UnitTypeId.Meters);
		double num3 = UnitUtils.ConvertFromInternalUnits(RevitPt2.X, UnitTypeId.Meters);
		double num4 = UnitUtils.ConvertFromInternalUnits(RevitPt2.Y, UnitTypeId.Meters);
		double x = num3 - num;
		double num5 = Math.Atan2(num4 - num2, x);
		double x2 = EtabsPt2X - EtabsPt1X;
		double num6 = Math.Atan2(EtabsPt2Y - EtabsPt1Y, x2);
		RotationAngle = (num6 - num5) * 180.0 / Math.PI;
		StatusText = $"Đã tính toán mốc tọa độ: Góc xoay = {RotationAngle:F2}°";
		nWfmPS20gal(null);
	}

	private void sxSmPIx4vCc(object object_1)
	{
		if (uyWmRXkkuyT != null)
		{
			tkbmRrL2JZs.CurrentAction = ColumnDesignApplyHandler.ApplyAction.PickPoints;
			uyWmRXkkuyT.Raise();
		}
		else
		{
			StatusText = "Chưa khởi tạo Handler Revit (thiếu Document).";
		}
	}

	private void RXqmPytCy35(object object_1)
	{
		if (zHpmR6XyINT == null)
		{
			StatusText = "Chưa kết nối Revit (thiếu Document).";
			return;
		}
		if (ttGmRqayxhm.Count == 0 && CheckResults.Count == 0)
		{
			StatusText = "Chưa có dữ liệu tính toán từ ETABS.";
			return;
		}
		if (Etabs3DModelData != null && Etabs3DModelData.Grids != null && Etabs3DModelData.Grids.Count != 0)
		{
			try
			{
				StatusText = "Đang tự động khớp hệ lưới trục Revit - ETABS...";
				List<Grid> list = new FilteredElementCollector(zHpmR6XyINT).OfClass(typeof(Grid)).Cast<Grid>().ToList();
				if (list.Count == 0)
				{
					StatusText = "Không tìm thấy lưới trục trong mô hình Revit.";
				}
				else
				{
					List<(Line, double)> list2 = new List<(Line, double)>();
					List<(Line, double)> list3 = new List<(Line, double)>();
					foreach (Grid item4 in list)
					{
						Line line = item4.Curve as Line;
						if (!(line == null))
						{
							string AiAvvzwvxmj = (item4.Name ?? "").Trim();
							if (!string.IsNullOrEmpty(AiAvvzwvxmj))
							{
								EtabsGridInfo etabsGridInfo = Etabs3DModelData.Grids.FirstOrDefault((EtabsGridInfo g) => string.Equals((g.Name ?? "").Trim(), AiAvvzwvxmj, StringComparison.OrdinalIgnoreCase));
								if (etabsGridInfo != null)
								{
									if (!(etabsGridInfo.Direction == "X"))
									{
										if (etabsGridInfo.Direction == "Y")
										{
											list3.Add((line, etabsGridInfo.Coordinate));
										}
									}
									else
									{
										list2.Add((line, etabsGridInfo.Coordinate));
									}
								}
							}
						}
					}
					List<(double, double, double, double)> list4 = new List<(double, double, double, double)>();
					foreach (var item5 in list2)
					{
						XYZ direction = item5.Item1.Direction;
						double num = Math.Sqrt(direction.X * direction.X + direction.Y * direction.Y);
						if (!(num < 1E-06))
						{
							double num2 = direction.X / num;
							double num3 = direction.Y / num;
							double num4 = UnitUtils.ConvertFromInternalUnits(item5.Item1.Origin.X, UnitTypeId.Meters);
							double num5 = UnitUtils.ConvertFromInternalUnits(item5.Item1.Origin.Y, UnitTypeId.Meters);
							foreach (var item6 in list3)
							{
								XYZ direction2 = item6.Item1.Direction;
								double num6 = Math.Sqrt(direction2.X * direction2.X + direction2.Y * direction2.Y);
								if (!(num6 < 1E-06))
								{
									double num7 = direction2.X / num6;
									double num8 = direction2.Y / num6;
									double num9 = num2 * num8 - num3 * num7;
									if (!(Math.Abs(num9) < 0.2))
									{
										double num10 = UnitUtils.ConvertFromInternalUnits(item6.Item1.Origin.X, UnitTypeId.Meters);
										double num11 = UnitUtils.ConvertFromInternalUnits(item6.Item1.Origin.Y, UnitTypeId.Meters);
										double num12 = num10 - num4;
										double num13 = num11 - num5;
										double num14 = (num12 * num8 - num13 * num7) / num9;
										double item = num4 + num14 * num2;
										double item2 = num5 + num14 * num3;
										list4.Add((item, item2, item5.Item2, item6.Item2));
									}
								}
							}
						}
					}
					if (list4.Count != 0)
					{
						(double, double, double, double) tuple = list4[0];
						(double, double, double, double) tuple2 = list4[0];
						double num15 = 0.0;
						for (int num16 = 0; num16 < list4.Count; num16++)
						{
							for (int num17 = num16 + 1; num17 < list4.Count; num17++)
							{
								double num18 = list4[num17].Item1 - list4[num16].Item1;
								double num19 = list4[num17].Item2 - list4[num16].Item2;
								double num20 = Math.Sqrt(num18 * num18 + num19 * num19);
								if (num20 > num15)
								{
									num15 = num20;
									tuple = list4[num16];
									tuple2 = list4[num17];
								}
							}
						}
						double num21 = 0.0;
						XYZ cqOmJ0w4rjm;
						double num24;
						double eFlmJyQPRx;
						if (!(num15 > 0.1))
						{
							Line item3 = list3.FirstOrDefault().Item1;
							if (item3 != null)
							{
								double num22;
								for (num22 = (0.0 - Math.Atan2(item3.Direction.Y, item3.Direction.X)) * 180.0 / Math.PI; num22 > 90.0; num22 -= 180.0)
								{
								}
								for (; num22 < -90.0; num22 += 180.0)
								{
								}
								num21 = ((Math.Abs(num22) >= 0.05) ? num22 : 0.0);
							}
							double num23 = num21 * Math.PI / 180.0;
							cqOmJ0w4rjm = new XYZ(UnitUtils.ConvertToInternalUnits(tuple.Item1, UnitTypeId.Meters), UnitUtils.ConvertToInternalUnits(tuple.Item2 + 10.0, UnitTypeId.Meters), 0.0);
							num24 = tuple.Item3 - 10.0 * Math.Sin(num23);
							eFlmJyQPRx = tuple.Item4 + 10.0 * Math.Cos(num23);
						}
						else
						{
							double num25 = Math.Atan2(tuple2.Item2 - tuple.Item2, tuple2.Item1 - tuple.Item1);
							for (num21 = (Math.Atan2(tuple2.Item4 - tuple.Item4, tuple2.Item3 - tuple.Item3) - num25) * 180.0 / Math.PI; num21 > 180.0; num21 -= 360.0)
							{
							}
							for (; num21 < -180.0; num21 += 360.0)
							{
							}
							if (!(Math.Abs(num21) >= 0.05))
							{
								num21 = 0.0;
							}
							cqOmJ0w4rjm = new XYZ(UnitUtils.ConvertToInternalUnits(tuple2.Item1, UnitTypeId.Meters), UnitUtils.ConvertToInternalUnits(tuple2.Item2, UnitTypeId.Meters), 0.0);
							num24 = tuple2.Item3;
							eFlmJyQPRx = tuple2.Item4;
						}
						y0JmJXHMcec = new XYZ(UnitUtils.ConvertToInternalUnits(tuple.Item1, UnitTypeId.Meters), UnitUtils.ConvertToInternalUnits(tuple.Item2, UnitTypeId.Meters), 0.0);
						CqOmJ0w4rjm = cqOmJ0w4rjm;
						IkTmJ2n7sQC = tuple.Item3;
						fxomJfHa5Bv = tuple.Item4;
						kMpmJIwDve4 = num24;
						EFlmJyQPRx8 = eFlmJyQPRx;
						AYnmJ8oDIr0 = num21;
						Ub0mP8ElPlO("RevitPt1");
						Ub0mP8ElPlO("RevitPt2");
						Ub0mP8ElPlO("EtabsPt1X");
						Ub0mP8ElPlO("EtabsPt1Y");
						Ub0mP8ElPlO("EtabsPt2X");
						Ub0mP8ElPlO("EtabsPt2Y");
						Ub0mP8ElPlO("RotationAngle");
						double value = tuple.Item3 - tuple.Item1;
						double value2 = tuple.Item4 - tuple.Item2;
						StatusText = $"Tự động khớp lưới trục thành công! Gốc Δ=({value:F3}, {value2:F3})m, Góc xoay={num21:F2}°.";
						nWfmPS20gal(null);
					}
					else
					{
						StatusText = "Không tìm thấy đủ cặp lưới trục giao nhau trùng tên để tự động khớp.";
					}
				}
				return;
			}
			catch (Exception ex)
			{
				StatusText = "Lỗi khi tự động khớp lưới trục: " + ex.Message;
				return;
			}
		}
		StatusText = "Không có dữ liệu lưới trục từ ETABS.";
	}

	private void nWfmPS20gal(object object_1)
	{
		if (zHpmR6XyINT == null)
		{
			StatusText = "Chưa kết nối Revit (thiếu Document).";
			return;
		}
		if (ttGmRqayxhm.Count != 0 || CheckResults.Count != 0)
		{
			try
			{
				StatusText = "Đang quét cột và thực hiện khớp hình học...";
				List<FamilyInstance> list = new FilteredElementCollector(zHpmR6XyINT).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().Cast<FamilyInstance>()
					.ToList();
				List<RevitColumnInfo> list2 = new List<RevitColumnInfo>();
				foreach (FamilyInstance item in list)
				{
					if (!(item.Location is LocationPoint locationPoint))
					{
						continue;
					}
					ElementId elementId = ((Element)item).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM)?.AsElementId();
					ElementId elementId2 = ((Element)item).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM)?.AsElementId();
					Level level = ((elementId != null && elementId != ElementId.InvalidElementId) ? (zHpmR6XyINT.GetElement(elementId) as Level) : null);
					Level obj = ((elementId2 != null && elementId2 != ElementId.InvalidElementId) ? (zHpmR6XyINT.GetElement(elementId2) as Level) : null);
					object obj2;
					if (level != null)
					{
						obj2 = level.Name;
						if (obj2 != null)
						{
							goto IL_00fa;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "";
					goto IL_00fa;
					IL_00fa:
					string baseLevelName = (string)obj2;
					object obj3;
					if (obj != null)
					{
						obj3 = obj.Name;
						if (obj3 != null)
						{
							goto IL_0111;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = "";
					goto IL_0111;
					IL_0111:
					string topLevelName = (string)obj3;
					double num = ((Element)item).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM)?.AsDouble() ?? 0.0;
					double num2 = ((Element)item).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM)?.AsDouble() ?? 0.0;
					double z_Base = (level?.Elevation ?? 0.0) + num;
					double z_Top = (obj?.Elevation ?? 0.0) + num2;
					double width = 0.0;
					double height = 0.0;
					if (zHpmR6XyINT.GetElement(item.GetTypeId()) is FamilySymbol familySymbol)
					{
						Parameter parameter = ((Element)familySymbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
						Parameter parameter2 = ((Element)familySymbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
						if (parameter == null || !parameter.HasValue || parameter2 == null || !parameter2.HasValue)
						{
							Parameter parameter3 = ((Element)familySymbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_DIAMETER);
							if (parameter3 != null && parameter3.HasValue)
							{
								parameter = parameter3;
								parameter2 = parameter3;
							}
						}
						string[] array = new string[8] { "Width", "B", "b", "W", "w", "Cổ cột b", "Bề rộng", "Chiều rộng" };
						string[] array2 = new string[8] { "Depth", "H", "h", "D", "d", "Height", "Cổ cột h", "Chiều cao" };
						Parameter parameter4 = parameter;
						if (parameter4 == null || !parameter4.HasValue)
						{
							string[] array3 = array;
							foreach (string name in array3)
							{
								parameter4 = item.LookupParameter(name);
								if (parameter4 != null && parameter4.HasValue && parameter4.StorageType == StorageType.Double)
								{
									break;
								}
							}
							if (parameter4 == null || !parameter4.HasValue)
							{
								array3 = array;
								foreach (string name2 in array3)
								{
									parameter4 = familySymbol.LookupParameter(name2);
									if (parameter4 != null && parameter4.HasValue && parameter4.StorageType == StorageType.Double)
									{
										break;
									}
								}
							}
						}
						Parameter parameter5 = parameter2;
						if (parameter5 == null || !parameter5.HasValue)
						{
							string[] array3 = array2;
							foreach (string name3 in array3)
							{
								parameter5 = item.LookupParameter(name3);
								if (parameter5 != null && parameter5.HasValue && parameter5.StorageType == StorageType.Double)
								{
									break;
								}
							}
							if (parameter5 == null || !parameter5.HasValue)
							{
								array3 = array2;
								foreach (string name4 in array3)
								{
									parameter5 = familySymbol.LookupParameter(name4);
									if (parameter5 != null && parameter5.HasValue && parameter5.StorageType == StorageType.Double)
									{
										break;
									}
								}
							}
						}
						if (parameter4 != null && parameter4.HasValue)
						{
							width = UnitUtils.ConvertFromInternalUnits(parameter4.AsDouble(), UnitTypeId.Millimeters);
						}
						if (parameter5 != null && parameter5.HasValue)
						{
							height = UnitUtils.ConvertFromInternalUnits(parameter5.AsDouble(), UnitTypeId.Millimeters);
						}
					}
					RevitColumnInfo revitColumnInfo2 = new RevitColumnInfo
					{
						UniqueId = item.UniqueId,
						Id = item.Id.bqynAg4Pog4()
					};
					Parameter parameter6 = ((Element)item).get_Parameter(BuiltInParameter.DOOR_NUMBER);
					object obj4;
					if (parameter6 == null)
					{
						obj4 = null;
					}
					else
					{
						obj4 = parameter6.AsString();
						if (obj4 != null)
						{
							goto IL_043b;
						}
					}
					obj4 = "";
					goto IL_043b;
					IL_043b:
					revitColumnInfo2.Mark = (string)obj4;
					revitColumnInfo2.FamilyName = item.Symbol.FamilyName;
					revitColumnInfo2.TypeName = item.Name;
					revitColumnInfo2.Width = width;
					revitColumnInfo2.Height = height;
					revitColumnInfo2.RotationAngle = locationPoint.Rotation;
					revitColumnInfo2.X_Revit = locationPoint.Point.X;
					revitColumnInfo2.Y_Revit = locationPoint.Point.Y;
					revitColumnInfo2.Z_Base = z_Base;
					revitColumnInfo2.Z_Top = z_Top;
					revitColumnInfo2.BaseLevelName = baseLevelName;
					revitColumnInfo2.TopLevelName = topLevelName;
					list2.Add(revitColumnInfo2);
				}
				int num3 = 0;
				int num4 = 0;
				double num5 = RotationAngle * Math.PI / 180.0;
				double num6 = Math.Cos(num5);
				double num7 = Math.Sin(num5);
				double num8 = ((RevitPt1 != null) ? UnitUtils.ConvertFromInternalUnits(RevitPt1.X, UnitTypeId.Meters) : 0.0);
				double num9 = ((RevitPt1 != null) ? UnitUtils.ConvertFromInternalUnits(RevitPt1.Y, UnitTypeId.Meters) : 0.0);
				Dictionary<string, string> dictionary = (from a in FrameAssignments
					where !string.IsNullOrEmpty(a.UniqueName)
					group a by a.UniqueName).ToDictionary((IGrouping<string, FrameSectionAssignment> g) => g.Key, (IGrouping<string, FrameSectionAssignment> g) => g.First().AnalysisSect);
				Dictionary<string, (double, double)> dictionary2 = (from s in FrameSections
					where !string.IsNullOrEmpty(s.Name)
					group s by s.Name).ToDictionary((IGrouping<string, RectFrameSection> g) => g.Key, (IGrouping<string, RectFrameSection> g) => (Cx: g.First().Depth_t3, Cy: g.First().Width_t2));
				IEnumerable<ColumnCheckResult> source;
				if (ttGmRqayxhm.Count > 0)
				{
					IEnumerable<ColumnCheckResult> enumerable = ttGmRqayxhm;
					source = enumerable;
				}
				else
				{
					IEnumerable<ColumnCheckResult> enumerable = CheckResults;
					source = enumerable;
				}
				List<ColumnCheckResult> list3 = source.ToList();
				foreach (ColumnCheckResult tYsvBnfVNk2 in list3)
				{
					tYsvBnfVNk2.IsMapped = false;
					tYsvBnfVNk2.RevitColumnUniqueId = "";
					tYsvBnfVNk2.RevitColumnMark = "";
					tYsvBnfVNk2.RevitSizeDisplay = "";
					tYsvBnfVNk2.IsSizeMatched = false;
					RevitColumnInfo revitColumnInfo3 = null;
					double num10 = double.MaxValue;
					foreach (RevitColumnInfo item2 in list2)
					{
						double num11 = UnitUtils.ConvertFromInternalUnits(item2.Z_Base, UnitTypeId.Meters);
						double num12 = UnitUtils.ConvertFromInternalUnits(item2.Z_Top, UnitTypeId.Meters);
						double num13 = tYsvBnfVNk2.ZBase + tYsvBnfVNk2.HeightDisplay / 2000.0;
						if (!(num13 < num11 - 0.2) && !(num13 > num12 + 0.2))
						{
							double num14 = UnitUtils.ConvertFromInternalUnits(item2.X_Revit, UnitTypeId.Meters);
							double num15 = UnitUtils.ConvertFromInternalUnits(item2.Y_Revit, UnitTypeId.Meters);
							double num16 = num14 - num8;
							double num17 = num15 - num9;
							double num18 = num16 * num6 - num17 * num7 + EtabsPt1X;
							double num19 = num16 * num7 + num17 * num6 + EtabsPt1Y;
							double num20 = num18 - tYsvBnfVNk2.X;
							double num21 = num19 - tYsvBnfVNk2.Y;
							double num22 = Math.Sqrt(num20 * num20 + num21 * num21);
							if (num22 < num10 && num22 < 0.3)
							{
								num10 = num22;
								revitColumnInfo3 = item2;
							}
						}
					}
					if (revitColumnInfo3 != null)
					{
						tYsvBnfVNk2.IsMapped = true;
						tYsvBnfVNk2.RevitColumnUniqueId = revitColumnInfo3.UniqueId;
						tYsvBnfVNk2.RevitColumnMark = revitColumnInfo3.Mark;
						try
						{
							Element element = zHpmR6XyINT.GetElement(revitColumnInfo3.UniqueId);
							if (element != null)
							{
								string text = element.LookupParameter("HT_Cot_Nhan_Etabs")?.AsString();
								if (!string.IsNullOrEmpty(text) && text.IndexOf('|') >= 0)
								{
									string[] array4 = text.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
									if (array4.Length > 1)
									{
										string[] array3 = array4[1].Trim().Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
										for (int i = 0; i < array3.Length; i++)
										{
											string[] array5 = array3[i].Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries);
											if (array5.Length == 2)
											{
												string text2 = array5[0].Trim().ToUpperInvariant();
												if (double.TryParse(array5[1].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
												{
													switch (text2)
													{
													case "KD":
														tYsvBnfVNk2.TopAnchorLength = result;
														break;
													case "KM":
														tYsvBnfVNk2.DowelHorizontalBend = result;
														break;
													case "SL":
														tYsvBnfVNk2.SpliceGap = result;
														break;
													case "HM":
														tYsvBnfVNk2.FoundationHeight = result;
														break;
													}
												}
											}
										}
									}
								}
							}
						}
						catch (Exception)
						{
						}
						if (!kejmZ7NvRiI(tYsvBnfVNk2.SectionDisplay, out var double_, out var double_2))
						{
							double_ = Cx;
							double_2 = Cy;
						}
						List<string> RRsvBsx78TV = (from s in (tYsvBnfVNk2.UniqueName ?? "").Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
							select s.Trim()).ToList();
						EtabsColumnForce etabsColumnForce = NcxmRVSD15D.FirstOrDefault((EtabsColumnForce f) => RRsvBsx78TV.Contains(f.UniqueName) && f.Story == tYsvBnfVNk2.Story);
						if (etabsColumnForce != null && dictionary.TryGetValue(etabsColumnForce.UniqueName, out var value) && dictionary2.TryGetValue(value, out var value2))
						{
							(double_, double_2) = value2;
						}
						tYsvBnfVNk2.RevitSizeDisplay = $"{revitColumnInfo3.Width:F0}x{revitColumnInfo3.Height:F0}";
						bool flag = (!(Math.Abs(revitColumnInfo3.Width - double_) >= 5.0) && !(Math.Abs(revitColumnInfo3.Height - double_2) >= 5.0)) || (!(Math.Abs(revitColumnInfo3.Width - double_2) >= 5.0) && Math.Abs(revitColumnInfo3.Height - double_) < 5.0);
						tYsvBnfVNk2.IsSizeMatched = flag;
						if (!flag)
						{
							num4++;
						}
						num3++;
					}
				}
				IsMappedCount = num3;
				UnmappedCount = list3.Count - num3;
				if (ttGmRqayxhm.Count > 0)
				{
					aYPmZpOJLWT();
				}
				StatusText = $"Khớp hình học hoàn tất: {num3}/{list3.Count} dòng đã map ({num4} dòng lệch tiết diện).";
				Ub0mP8ElPlO("CheckResults");
				return;
			}
			catch (Exception ex2)
			{
				StatusText = "Lỗi khi khớp hình học: " + ex2.Message;
				return;
			}
		}
		StatusText = "Chưa có dữ liệu tính toán từ ETABS.";
	}

	private void ekRmPWU3Jtr(object object_1)
	{
		if (ttGmRqayxhm.Count != 0 || CheckResults.Count != 0)
		{
			try
			{
				string text = ColumnConfigRepository.IcvsLhCqYKD().ConfigFolderPath;
				if (string.IsNullOrEmpty(text))
				{
					text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "ColumnDetailing");
				}
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				IEnumerable<ColumnCheckResult> source;
				if (ttGmRqayxhm.Count > 0)
				{
					IEnumerable<ColumnCheckResult> enumerable = ttGmRqayxhm;
					source = enumerable;
				}
				else
				{
					IEnumerable<ColumnCheckResult> enumerable = CheckResults;
					source = enumerable;
				}
				List<ColumnCheckResult> list = source.Where((ColumnCheckResult r) => r.IsMapped && !string.IsNullOrEmpty(r.RevitColumnUniqueId)).ToList();
				if (list.Count == 0)
				{
					StatusText = "Không tìm thấy cột Revit nào được khớp tọa độ để gán thép.";
				}
				else
				{
					List<IGrouping<string, ColumnCheckResult>> list2 = (from c in list
						group c by c.RevitColumnMark).ToList();
					int num = 0;
					foreach (IGrouping<string, ColumnCheckResult> item in list2)
					{
						string key = item.Key;
						if (!string.IsNullOrEmpty(key))
						{
							List<ColumnCheckResult> list3 = (from r in item
								group r by r.Story into sg
								select sg.OrderBy((ColumnCheckResult r) => r.FS).First() into r
								orderby r.ZBase
								select r).ToList();
							ColumnCheckResult columnCheckResult = list3.FirstOrDefault();
							ColumnConfigRepository.ColumnConfigData columnConfigData = new ColumnConfigRepository.ColumnConfigData
							{
								HostMark = key,
								LastSaved = DateTime.Now,
								Cover = Cover,
								FoundationHeight = (columnCheckResult?.FoundationHeight ?? 700.0),
								DowelHorizontalBend = (columnCheckResult?.DowelHorizontalBend ?? 400.0),
								TopAnchorLength = (columnCheckResult?.TopAnchorLength ?? 300.0),
								SpliceGap = (columnCheckResult?.SpliceGap ?? 100.0),
								UseSpliceGapAuto = (columnCheckResult != null && columnCheckResult.SpliceGap == 0.0),
								EnableSoleSplicing = (columnCheckResult != null && columnCheckResult.SpliceGap > 0.0)
							};
							for (int num2 = 0; num2 < list3.Count; num2++)
							{
								ColumnCheckResult PsdvBUYAfnM = list3[num2];
								int num3 = StoryMapCollection.Select((StoryMapItem item, int idx) => new { item, idx }).FirstOrDefault(x => x.item.EtabsStory == PsdvBUYAfnM.Story)?.idx ?? num2;
								string diameter = ((PsdvBUYAfnM.StirrupDiameter <= 0.0) ? "8" : PsdvBUYAfnM.StirrupDiameter.ToString("F0", CultureInfo.InvariantCulture));
								int num4 = ((PsdvBUYAfnM.StirrupSpacingSupport <= 0) ? 100 : PsdvBUYAfnM.StirrupSpacingSupport);
								int num5 = ((PsdvBUYAfnM.StirrupSpacingSpan <= 0) ? 200 : PsdvBUYAfnM.StirrupSpacingSpan);
								columnConfigData.MainRebars.Add(new ColumnConfigRepository.MainRebarConfig
								{
									StoryIndex = num3,
									Diameter = PsdvBUYAfnM.BarDiameter.ToString("F0", CultureInfo.InvariantCulture),
									QuantityB = PsdvBUYAfnM.Nx,
									QuantityH = PsdvBUYAfnM.Ny,
									Cover = Cover,
									IsDowel = (num3 == 0)
								});
								columnConfigData.Stirrups.Add(new ColumnConfigRepository.StirrupConfig
								{
									StoryIndex = num3,
									Diameter = diameter,
									SpacingSupport = num4,
									SpacingCenter = num5,
									DistributionType = "TwoZones"
								});
							}
							ColumnConfigRepository.BB9sL6QgMkS(text, key, columnConfigData);
							if (columnCheckResult != null && !string.IsNullOrEmpty(columnCheckResult.RevitColumnUniqueId))
							{
								ColumnConfigRepository.BB9sL6QgMkS(text, columnCheckResult.RevitColumnUniqueId, columnConfigData);
							}
							num++;
						}
					}
					tkbmRrL2JZs.CurrentAction = ColumnDesignApplyHandler.ApplyAction.UpdateColumnType;
					uyWmRXkkuyT.Raise();
					StatusText = $"Đã gán và lưu cấu hình thép cho {num} trục cột Revit.";
				}
				return;
			}
			catch (Exception ex)
			{
				StatusText = "Lỗi khi gán thép thiết kế: " + ex.Message;
				return;
			}
		}
		StatusText = "Chưa có dữ liệu tính toán từ ETABS.";
	}

	protected void Ub0mP8ElPlO([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	static TinhCotTCVNViewModel()
	{
		LQPmbjAUOm1 = new int[8] { 14, 16, 18, 20, 22, 25, 28, 32 };
	}

	[CompilerGenerated]
	private bool xJ2mP5G3tNS(object object_1)
	{
		return gn0mPzCIGdT;
	}

	[CompilerGenerated]
	private void jtBmPu3aBj2(object object_1)
	{
		ULOmZd1hvPG(ComboFilters, bool_43: true);
	}

	[CompilerGenerated]
	private void KQZmP1i8O5H(object object_1)
	{
		ULOmZd1hvPG(ComboFilters, bool_43: false);
	}

	[CompilerGenerated]
	private void jNfmP7sot17(object object_1)
	{
		ULOmZd1hvPG(StoryFilters, bool_43: true);
	}

	[CompilerGenerated]
	private void YNfmPO3wgP5(object object_1)
	{
		ULOmZd1hvPG(StoryFilters, bool_43: false);
	}

	[CompilerGenerated]
	private void zIAmPqQWXIc(object object_1)
	{
		ULOmZd1hvPG(ColumnFilters, bool_43: true);
	}

	[CompilerGenerated]
	private void fJ1mPgdhPkG(object object_1)
	{
		ULOmZd1hvPG(ColumnFilters, bool_43: false);
	}

	[CompilerGenerated]
	private void J3jmPa0BfdU(object object_1)
	{
		E8cmRg1DoCk.Clear();
		Ub0mP8ElPlO("HasManualOverrides");
		StatusText = "Đã xóa toàn bộ khóa thép chỉnh tay. Hãy bấm F5 để tự động đề xuất lại.";
	}

	[CompilerGenerated]
	private bool zHXmPKdUtfV(object object_1)
	{
		if (gn0mPzCIGdT)
		{
			return CheckResults.Count > 0;
		}
		return false;
	}

	[CompilerGenerated]
	private void Q2XmPEtYQmW(object object_1)
	{
		IsWhiteBackground = !IsWhiteBackground;
	}

	[CompilerGenerated]
	private void PXMmP4fDNM4(object object_1)
	{
		L9QmZ5EL7NY();
	}

	[CompilerGenerated]
	private void zp0mPovVhdS(object object_1)
	{
		wZ6mZuDa8L9();
	}

	[CompilerGenerated]
	private void e3bmPkqvJG7(object object_1)
	{
		W9ymZ1aXuvC();
	}

	[CompilerGenerated]
	private void rKImPAVUUeA(object object_1)
	{
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 100,
			StepSpan = 200
		});
	}

	[CompilerGenerated]
	private void arFmPFMHkLC(object object_1)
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
	private void x1PmPYPdmjG(object object_1)
	{
		fNemPn4SGwi();
	}

	internal static bool brlMBq6bjTp9EhrLZwPy()
	{
		return uRLrQQ6bmGhBMC58i26J == null;
	}
}
