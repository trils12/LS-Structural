using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ColumnGroupModel : ObservableObject
{
	[CompilerGenerated]
	private List<ColumnStoryModel> y9Lnrl0mRHh = new List<ColumnStoryModel>();

	[CompilerGenerated]
	private List<ColumnStoryModel> Mx5nrMu7vvI = new List<ColumnStoryModel>();

	[CompilerGenerated]
	private ObservableCollection<ColumnLevelBoundary> K6Tnr9w6wfd = new ObservableCollection<ColumnLevelBoundary>();

	[CompilerGenerated]
	private string QxvnrxlIWLf;

	[CompilerGenerated]
	private string cjWnrmilsWf = string.Empty;

	[CompilerGenerated]
	private int aX5nrj8ss6H = 1;

	private ColumnSplicePositionMode G3vnrN8lLfL;

	private string G4Rnrcd6LnU;

	private double KfmnrTI9pAE = 25.0;

	private bool byNnr34Y2ab;

	private string MBknrZInkSH = "";

	private string PsenrPUmZy2 = "";

	[CompilerGenerated]
	private ObservableCollection<RebarSetModel> ptqnrRGQBak = new ObservableCollection<RebarSetModel>();

	[CompilerGenerated]
	private ObservableCollection<ColumnMainRebarItem> XGAnrJk45bh = new ObservableCollection<ColumnMainRebarItem>();

	[CompilerGenerated]
	private ObservableCollection<ColumnStirrupItem> xeNnrDTgrOY = new ObservableCollection<ColumnStirrupItem>();

	[CompilerGenerated]
	private ObservableCollection<ColumnStructuralStirrupItem> LRRnrbFbKgP = new ObservableCollection<ColumnStructuralStirrupItem>();

	private double utWnrv5e5ev = 40.0;

	private double I3LnrB9tahB = 100.0;

	private double k4BnrGd3p3o = 51.0;

	private bool ewKnrhp8lMn;

	private bool EMfnrw7wogk;

	private double S9HnrQq264K = 6.0;

	private double uqrnr6fVW8r = 1.0;

	private double KEMnrrhCnyE = 200.0;

	private bool tUBnrX6I2oI = true;

	private string yXxnr0fgtqc;

	private string aCAnr2kyjXm;

	private double MV6nrfvXUrZ = 50.0;

	private double DUtnrIbAdof = 4.0;

	private double hHDnryvgCR0 = 700.0;

	private bool HtPnrSTEx8a;

	private bool juFnrW9i3Di;

	private bool n6Vnr8aZpYN;

	private FoundationDowelStirrupMode gaJnr5PIViU;

	private int za9nru20y7v = 3;

	private double CfEnr1NF3L2 = 300.0;

	private double eognr710iey = 400.0;

	private bool axNnrOA6yri;

	private List<double> EDcnrqw6Sxr = new List<double>();

	private double MXqnrgWs3Qw = 300.0;

	private bool qWNnraioaP9 = true;

	private double nvKnrKO6M7P = 100.0;

	private bool C7AnrEf0DcB;

	private double NcDnr4yPj0Q = 500.0;

	private double V2inroc8IKQ = 1000.0;

	private int sG4nrkw53JB = 50;

	private double whfnrAFqPKv = 0.167;

	private double lfRnrF8QOYy = 30.0;

	private double jiqnrYVUkqw = 30.0;

	private double GopnrdwFmC2 = 51.0;

	private bool mQBnrpV7lER = true;

	private double jLZnrteghmV = 0.25;

	private bool XwynrzbNIft = true;

	private bool LCknXVrHc3H = true;

	private bool niknXnsXBca = true;

	private bool bcbnXsihCRv = true;

	private bool YranXHdqXRp = true;

	private int c5EnXUwkEJQ;

	private string BI2nXLIVteB = "";

	private string TBGnXCF2CIn = "";

	private bool KV5nXiHofda;

	private bool cg3nXeCrBPs;

	private string oM6nXls0DUf = "Chưa xuất";

	private string yNgnXM95615 = "#1F2430";

	private string wLNnX9oA8cE = "#94A3B8";

	private string CIBnXxU242k = "Cột này chưa được xuất sang bản vẽ Drafting Sheet";

	internal static object k3ZGOwhFlwYfUb8iMV3P;

	public List<ColumnStoryModel> Stories
	{
		[CompilerGenerated]
		get
		{
			return y9Lnrl0mRHh;
		}
		[CompilerGenerated]
		set
		{
			y9Lnrl0mRHh = value;
		}
	}

	public List<ColumnStoryModel> RawStories
	{
		[CompilerGenerated]
		get
		{
			return Mx5nrMu7vvI;
		}
		[CompilerGenerated]
		set
		{
			Mx5nrMu7vvI = value;
		}
	}

	public ObservableCollection<ColumnLevelBoundary> LevelBoundaries
	{
		[CompilerGenerated]
		get
		{
			return K6Tnr9w6wfd;
		}
		[CompilerGenerated]
		set
		{
			K6Tnr9w6wfd = value;
		}
	}

	public string HostMark
	{
		[CompilerGenerated]
		get
		{
			return QxvnrxlIWLf;
		}
		[CompilerGenerated]
		set
		{
			QxvnrxlIWLf = value;
		}
	}

	public string Mark => HostMark;

	public string MasterGroupKey
	{
		[CompilerGenerated]
		get
		{
			return cjWnrmilsWf;
		}
		[CompilerGenerated]
		set
		{
			cjWnrmilsWf = value;
		}
	}

	public int GroupCount
	{
		[CompilerGenerated]
		get
		{
			return aX5nrj8ss6H;
		}
		[CompilerGenerated]
		set
		{
			aX5nrj8ss6H = value;
		}
	}

	public ColumnSplicePositionMode SplicePositionMode
	{
		get
		{
			return G3vnrN8lLfL;
		}
		set
		{
			G3vnrN8lLfL = value;
			OnPropertyChanged("SplicePositionMode");
		}
	}

	public string Summary
	{
		get
		{
			return G4Rnrcd6LnU;
		}
		set
		{
			G4Rnrcd6LnU = value;
			OnPropertyChanged("Summary");
		}
	}

	public double Cover
	{
		get
		{
			return KfmnrTI9pAE;
		}
		set
		{
			KfmnrTI9pAE = value;
			OnPropertyChanged("Cover");
		}
	}

	public bool EnableBeamJointStirrups
	{
		get
		{
			return byNnr34Y2ab;
		}
		set
		{
			byNnr34Y2ab = value;
			OnPropertyChanged("EnableBeamJointStirrups");
		}
	}

	public string StructuralHookCLink
	{
		get
		{
			return MBknrZInkSH;
		}
		set
		{
			MBknrZInkSH = value;
			OnPropertyChanged("StructuralHookCLink");
		}
	}

	public string StructuralHookClosed
	{
		get
		{
			return PsenrPUmZy2;
		}
		set
		{
			PsenrPUmZy2 = value;
			OnPropertyChanged("StructuralHookClosed");
		}
	}

	public ObservableCollection<RebarSetModel> RebarSets
	{
		[CompilerGenerated]
		get
		{
			return ptqnrRGQBak;
		}
		[CompilerGenerated]
		set
		{
			ptqnrRGQBak = value;
		}
	}

	public ObservableCollection<ColumnMainRebarItem> MainRebarList
	{
		[CompilerGenerated]
		get
		{
			return XGAnrJk45bh;
		}
		[CompilerGenerated]
		set
		{
			XGAnrJk45bh = value;
		}
	}

	public ObservableCollection<ColumnStirrupItem> StirrupList
	{
		[CompilerGenerated]
		get
		{
			return xeNnrDTgrOY;
		}
		[CompilerGenerated]
		set
		{
			xeNnrDTgrOY = value;
		}
	}

	public ObservableCollection<ColumnStructuralStirrupItem> StructuralStirrupList
	{
		[CompilerGenerated]
		get
		{
			return LRRnrbFbKgP;
		}
		[CompilerGenerated]
		set
		{
			LRRnrbFbKgP = value;
		}
	}

	public double LapLengthMultiplier
	{
		get
		{
			return utWnrv5e5ev;
		}
		set
		{
			utWnrv5e5ev = value;
			OnPropertyChanged("LapLengthMultiplier");
		}
	}

	public double StirrupSpacingZone
	{
		get
		{
			return I3LnrB9tahB;
		}
		set
		{
			I3LnrB9tahB = value;
			OnPropertyChanged("StirrupSpacingZone");
		}
	}

	public double MaxCrankOffset
	{
		get
		{
			return k4BnrGd3p3o;
		}
		set
		{
			k4BnrGd3p3o = value;
			OnPropertyChanged("MaxCrankOffset");
		}
	}

	public bool EnableSpliceCrank
	{
		get
		{
			return ewKnrhp8lMn;
		}
		set
		{
			ewKnrhp8lMn = value;
			OnPropertyChanged("EnableSpliceCrank");
		}
	}

	public bool GroupRebarPerColumn
	{
		get
		{
			return EMfnrw7wogk;
		}
		set
		{
			EMfnrw7wogk = value;
			OnPropertyChanged("GroupRebarPerColumn");
		}
	}

	public double SpliceCrankSlope
	{
		get
		{
			return S9HnrQq264K;
		}
		set
		{
			S9HnrQq264K = ((value > 0.0) ? value : 6.0);
			OnPropertyChanged("SpliceCrankSlope");
		}
	}

	public double SpliceCrankOffsetMultiplier
	{
		get
		{
			return uqrnr6fVW8r;
		}
		set
		{
			uqrnr6fVW8r = value;
			OnPropertyChanged("SpliceCrankOffsetMultiplier");
		}
	}

	public double StirrupSpacingCenter
	{
		get
		{
			return KEMnrrhCnyE;
		}
		set
		{
			KEMnrrhCnyE = value;
			OnPropertyChanged("StirrupSpacingCenter");
		}
	}

	public bool EnableAutoPartition
	{
		get
		{
			return tUBnrX6I2oI;
		}
		set
		{
			tUBnrX6I2oI = value;
			OnPropertyChanged("EnableAutoPartition");
		}
	}

	public string SelectedLevelParameter
	{
		get
		{
			return yXxnr0fgtqc;
		}
		set
		{
			yXxnr0fgtqc = value;
			OnPropertyChanged("SelectedLevelParameter");
		}
	}

	public string SelectedQuantityParameter
	{
		get
		{
			return aCAnr2kyjXm;
		}
		set
		{
			aCAnr2kyjXm = value;
			OnPropertyChanged("SelectedQuantityParameter");
		}
	}

	public double StirrupOffset
	{
		get
		{
			return MV6nrfvXUrZ;
		}
		set
		{
			MV6nrfvXUrZ = value;
			OnPropertyChanged("StirrupOffset");
		}
	}

	public double SupportZoneDivisor
	{
		get
		{
			return DUtnrIbAdof;
		}
		set
		{
			DUtnrIbAdof = value;
			OnPropertyChanged("SupportZoneDivisor");
		}
	}

	public double FoundationHeight
	{
		get
		{
			return hHDnryvgCR0;
		}
		set
		{
			hHDnryvgCR0 = value;
			OnPropertyChanged("FoundationHeight");
		}
	}

	public bool HasFoundationBelow
	{
		get
		{
			return HtPnrSTEx8a;
		}
		set
		{
			HtPnrSTEx8a = value;
			OnPropertyChanged("HasFoundationBelow");
		}
	}

	public bool SeparateFoundationDowels
	{
		get
		{
			return juFnrW9i3Di;
		}
		set
		{
			juFnrW9i3Di = value;
			OnPropertyChanged("SeparateFoundationDowels");
		}
	}

	public bool EnableFoundationDowelStirrup
	{
		get
		{
			return n6Vnr8aZpYN;
		}
		set
		{
			n6Vnr8aZpYN = value;
			OnPropertyChanged("EnableFoundationDowelStirrup");
		}
	}

	public FoundationDowelStirrupMode FoundationDowelStirrupMode
	{
		get
		{
			return gaJnr5PIViU;
		}
		set
		{
			gaJnr5PIViU = value;
			OnPropertyChanged("FoundationDowelStirrupMode");
			OnPropertyChanged("IsFoundationDowelStirrupByCount");
			OnPropertyChanged("IsFoundationDowelStirrupBySpacing");
		}
	}

	public bool IsFoundationDowelStirrupByCount
	{
		get
		{
			return gaJnr5PIViU == FoundationDowelStirrupMode.ByCount;
		}
		set
		{
			if (value)
			{
				FoundationDowelStirrupMode = FoundationDowelStirrupMode.ByCount;
			}
		}
	}

	public bool IsFoundationDowelStirrupBySpacing
	{
		get
		{
			return gaJnr5PIViU == FoundationDowelStirrupMode.BySpacing;
		}
		set
		{
			if (value)
			{
				FoundationDowelStirrupMode = FoundationDowelStirrupMode.BySpacing;
			}
		}
	}

	public int FoundationDowelStirrupCount
	{
		get
		{
			return za9nru20y7v;
		}
		set
		{
			za9nru20y7v = value;
			OnPropertyChanged("FoundationDowelStirrupCount");
		}
	}

	public double FoundationDowelStirrupSpacing
	{
		get
		{
			return CfEnr1NF3L2;
		}
		set
		{
			CfEnr1NF3L2 = value;
			OnPropertyChanged("FoundationDowelStirrupSpacing");
		}
	}

	public double DowelHorizontalBend
	{
		get
		{
			return eognr710iey;
		}
		set
		{
			eognr710iey = value;
			OnPropertyChanged("DowelHorizontalBend");
		}
	}

	public bool ReverseFoundationDowelBend
	{
		get
		{
			return axNnrOA6yri;
		}
		set
		{
			axNnrOA6yri = value;
			OnPropertyChanged("ReverseFoundationDowelBend");
		}
	}

	public List<double> DowelHookAngles
	{
		get
		{
			return EDcnrqw6Sxr;
		}
		set
		{
			EDcnrqw6Sxr = value;
			OnPropertyChanged("DowelHookAngles");
		}
	}

	public double TopAnchorLength
	{
		get
		{
			return MXqnrgWs3Qw;
		}
		set
		{
			MXqnrgWs3Qw = value;
			OnPropertyChanged("TopAnchorLength");
		}
	}

	public bool EnableSoleSplicing
	{
		get
		{
			return qWNnraioaP9;
		}
		set
		{
			qWNnraioaP9 = value;
			OnPropertyChanged("EnableSoleSplicing");
		}
	}

	public double SpliceGap
	{
		get
		{
			return nvKnrKO6M7P;
		}
		set
		{
			nvKnrKO6M7P = value;
			OnPropertyChanged("SpliceGap");
		}
	}

	public bool UseSpliceGapAuto
	{
		get
		{
			return C7AnrEf0DcB;
		}
		set
		{
			C7AnrEf0DcB = value;
			OnPropertyChanged("UseSpliceGapAuto");
			OnPropertyChanged("UseSpliceGapManual");
		}
	}

	public bool UseSpliceGapManual
	{
		get
		{
			return !C7AnrEf0DcB;
		}
		set
		{
			UseSpliceGapAuto = !value;
		}
	}

	public double SoleSpliceLowerOffset
	{
		get
		{
			return NcDnr4yPj0Q;
		}
		set
		{
			NcDnr4yPj0Q = value;
			OnPropertyChanged("SoleSpliceLowerOffset");
		}
	}

	public double SoleSpliceUpperOffset
	{
		get
		{
			return V2inroc8IKQ;
		}
		set
		{
			V2inroc8IKQ = value;
			OnPropertyChanged("SoleSpliceUpperOffset");
		}
	}

	public int StirrupZoneRounding
	{
		get
		{
			return sG4nrkw53JB;
		}
		set
		{
			sG4nrkw53JB = value;
			OnPropertyChanged("StirrupZoneRounding");
		}
	}

	public double SectionOffsetRatio
	{
		get
		{
			return whfnrAFqPKv;
		}
		set
		{
			whfnrAFqPKv = value;
			OnPropertyChanged("SectionOffsetRatio");
		}
	}

	public double CutRebarLapMultiplier
	{
		get
		{
			return lfRnrF8QOYy;
		}
		set
		{
			lfRnrF8QOYy = value;
			OnPropertyChanged("CutRebarLapMultiplier");
		}
	}

	public double CutRebarBendMultiplier
	{
		get
		{
			return jiqnrYVUkqw;
		}
		set
		{
			jiqnrYVUkqw = value;
			OnPropertyChanged("CutRebarBendMultiplier");
		}
	}

	public double SectionOffsetThreshold
	{
		get
		{
			return GopnrdwFmC2;
		}
		set
		{
			GopnrdwFmC2 = value;
			OnPropertyChanged("SectionOffsetThreshold");
		}
	}

	public bool ShowConcrete3D
	{
		get
		{
			return mQBnrpV7lER;
		}
		set
		{
			mQBnrpV7lER = value;
			OnPropertyChanged("ShowConcrete3D");
		}
	}

	public double ConcreteOpacity
	{
		get
		{
			return jLZnrteghmV;
		}
		set
		{
			jLZnrteghmV = value;
			OnPropertyChanged("ConcreteOpacity");
		}
	}

	public bool ShowWireframe3D
	{
		get
		{
			return XwynrzbNIft;
		}
		set
		{
			XwynrzbNIft = value;
			OnPropertyChanged("ShowWireframe3D");
		}
	}

	public bool ShowMainRebar3D
	{
		get
		{
			return LCknXVrHc3H;
		}
		set
		{
			LCknXVrHc3H = value;
			OnPropertyChanged("ShowMainRebar3D");
		}
	}

	public bool ShowFoundationDowel3D
	{
		get
		{
			return niknXnsXBca;
		}
		set
		{
			niknXnsXBca = value;
			OnPropertyChanged("ShowFoundationDowel3D");
		}
	}

	public bool ShowStirrups3D
	{
		get
		{
			return bcbnXsihCRv;
		}
		set
		{
			bcbnXsihCRv = value;
			OnPropertyChanged("ShowStirrups3D");
		}
	}

	public bool ShowStructuralStirrups3D
	{
		get
		{
			return YranXHdqXRp;
		}
		set
		{
			YranXHdqXRp = value;
			OnPropertyChanged("ShowStructuralStirrups3D");
		}
	}

	public int SelectedRightTabIndex
	{
		get
		{
			return c5EnXUwkEJQ;
		}
		set
		{
			c5EnXUwkEJQ = value;
			OnPropertyChanged("SelectedRightTabIndex");
		}
	}

	public string BoundSheetNumber
	{
		get
		{
			return BI2nXLIVteB;
		}
		set
		{
			if (BI2nXLIVteB != value)
			{
				BI2nXLIVteB = value;
				OnPropertyChanged("BoundSheetNumber");
			}
		}
	}

	public string BoundSheetUniqueId
	{
		get
		{
			return TBGnXCF2CIn;
		}
		set
		{
			if (TBGnXCF2CIn != value)
			{
				TBGnXCF2CIn = value;
				OnPropertyChanged("BoundSheetUniqueId");
			}
		}
	}

	public bool HasBoundSheet
	{
		get
		{
			return KV5nXiHofda;
		}
		set
		{
			if (KV5nXiHofda != value)
			{
				KV5nXiHofda = value;
				OnPropertyChanged("HasBoundSheet");
			}
		}
	}

	public bool IsSheetOutOfSync
	{
		get
		{
			return cg3nXeCrBPs;
		}
		set
		{
			if (cg3nXeCrBPs != value)
			{
				cg3nXeCrBPs = value;
				OnPropertyChanged("IsSheetOutOfSync");
			}
		}
	}

	public string SheetSyncBadgeText
	{
		get
		{
			return oM6nXls0DUf;
		}
		set
		{
			if (oM6nXls0DUf != value)
			{
				oM6nXls0DUf = value;
				OnPropertyChanged("SheetSyncBadgeText");
			}
		}
	}

	public string SheetSyncBadgeBg
	{
		get
		{
			return yNgnXM95615;
		}
		set
		{
			if (yNgnXM95615 != value)
			{
				yNgnXM95615 = value;
				OnPropertyChanged("SheetSyncBadgeBg");
			}
		}
	}

	public string SheetSyncBadgeFg
	{
		get
		{
			return wLNnX9oA8cE;
		}
		set
		{
			if (wLNnX9oA8cE != value)
			{
				wLNnX9oA8cE = value;
				OnPropertyChanged("SheetSyncBadgeFg");
			}
		}
	}

	public string SheetSyncTooltip
	{
		get
		{
			return CIBnXxU242k;
		}
		set
		{
			if (CIBnXxU242k != value)
			{
				CIBnXxU242k = value;
				OnPropertyChanged("SheetSyncTooltip");
			}
		}
	}

	public ColumnLevelBoundary IKDnrLHBT3p(int int_4)
	{
		if (Stories == null || LevelBoundaries == null || int_4 < 0 || int_4 >= Stories.Count - 1)
		{
			return null;
		}
		int neSTzNLBe7n = ((Stories[int_4].TopBoundaryIndex < 0) ? int_4 : Stories[int_4].TopBoundaryIndex);
		ColumnLevelBoundary columnLevelBoundary = LevelBoundaries.FirstOrDefault((ColumnLevelBoundary b) => b.BoundaryIndex == neSTzNLBe7n);
		if (columnLevelBoundary == null)
		{
			if (neSTzNLBe7n < 0 || neSTzNLBe7n >= LevelBoundaries.Count)
			{
				return null;
			}
			columnLevelBoundary = LevelBoundaries[neSTzNLBe7n];
		}
		return columnLevelBoundary;
	}

	public ColumnLevelBoundary psFnrCrEvdi(int int_4)
	{
		if (Stories == null || LevelBoundaries == null || int_4 <= 0 || int_4 >= Stories.Count)
		{
			return null;
		}
		int UYMTzTAwMyK;
		if (Stories[int_4].BottomBoundaryIndex >= 0)
		{
			UYMTzTAwMyK = Stories[int_4].BottomBoundaryIndex;
		}
		else
		{
			UYMTzTAwMyK = ((Stories[int_4 - 1].TopBoundaryIndex < 0) ? (int_4 - 1) : Stories[int_4 - 1].TopBoundaryIndex);
		}
		ColumnLevelBoundary columnLevelBoundary = LevelBoundaries.FirstOrDefault((ColumnLevelBoundary b) => b.BoundaryIndex == UYMTzTAwMyK);
		if (columnLevelBoundary == null)
		{
			if (UYMTzTAwMyK < 0 || UYMTzTAwMyK >= LevelBoundaries.Count)
			{
				return null;
			}
			columnLevelBoundary = LevelBoundaries[UYMTzTAwMyK];
		}
		return columnLevelBoundary;
	}

	public void a7YnrijRegA()
	{
		if (MainRebarList.Count > 0 && StirrupList.Count > 0)
		{
			ColumnMainRebarItem e1PfANn6ROr4BGvUDCjF_ = MainRebarList[0];
			ColumnStirrupItem columnStirrupItem2 = StirrupList[0];
			string text = i4enrecE9mL(e1PfANn6ROr4BGvUDCjF_);
			string text2 = ((columnStirrupItem2.DistributionType != StirrupDistributionType.Uniform && Math.Abs(columnStirrupItem2.SpacingSupport - columnStirrupItem2.SpacingCenter) >= 0.5 && !(columnStirrupItem2.SpacingCenter <= 0.0)) ? $"{columnStirrupItem2.Diameter}a{columnStirrupItem2.SpacingSupport:0}/{columnStirrupItem2.SpacingCenter:0}" : $"{columnStirrupItem2.Diameter}a{columnStirrupItem2.SpacingSupport:0}");
			Summary = text + " + " + text2;
		}
	}

	private string i4enrecE9mL(ColumnMainRebarItem columnMainRebarItem_0)
	{
		if (columnMainRebarItem_0 != null)
		{
			double num = ((Stories != null && Stories.Count > 0) ? Stories[0].SectionB : columnMainRebarItem_0.SectionB);
			if (num <= 0.0 || !(num < 150.0))
			{
				int arg = 4;
				int arg2 = Math.Max(0, (columnMainRebarItem_0.QuantityB - 2) * 2);
				int arg3 = Math.Max(0, (columnMainRebarItem_0.QuantityH - 2) * 2);
				string text = columnMainRebarItem_0.EffectiveCornerDia ?? columnMainRebarItem_0.Diameter ?? "";
				string arg4 = columnMainRebarItem_0.EffectiveSideBDia ?? text;
				string arg5 = columnMainRebarItem_0.EffectiveSideHDia ?? text;
				List<string> sEUTzPeCLAs = new List<string>();
				Dictionary<string, int> JseTzZ7yKMM = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
				Action<string, int> action = (string diaKey, int cnt) =>
				{
					if (cnt > 0 && !string.IsNullOrEmpty(diaKey))
					{
						if (!JseTzZ7yKMM.ContainsKey(diaKey))
						{
							sEUTzPeCLAs.Add(diaKey);
							JseTzZ7yKMM[diaKey] = 0;
						}
						JseTzZ7yKMM[diaKey] += cnt;
					}
				};
				action(text, arg);
				action(arg4, arg2);
				action(arg5, arg3);
				if (sEUTzPeCLAs.Count <= 0)
				{
					int value = Math.Max(4, columnMainRebarItem_0.QuantityB * 2 + Math.Max(0, (columnMainRebarItem_0.QuantityH - 2) * 2));
					return $"{value}{columnMainRebarItem_0.Diameter}";
				}
				List<string> list = new List<string>();
				foreach (string item in sEUTzPeCLAs)
				{
					list.Add($"{JseTzZ7yKMM[item]}{item}");
				}
				return string.Join("+", list);
			}
			int value2 = Math.Max(2, columnMainRebarItem_0.QuantityH);
			return $"{value2}{columnMainRebarItem_0.EffectiveCornerDia}";
		}
		return "";
	}

	internal static bool AmqOxyhFM82C2BZG5xXR()
	{
		return k3ZGOwhFlwYfUb8iMV3P == null;
	}
}
