using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTron;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class TinhCotTronViewModel : INotifyPropertyChanged
{
	private string rJTmiwSgFEs = "Chua ket noi";

	private EtabsCircularColumnConnector K2vmiQJpcBJ;

	private bool y5cmi6biACv;

	private List<EtabsColumnForce> urWmirB5riH = new List<EtabsColumnForce>();

	private double llWmiXZP77b = 600.0;

	private double QE7mi05mgnd = 30.0;

	private double QC8mi2Ir5aF = 20.0;

	private int D9ymif5beO8 = 8;

	private ConcreteGrade H28miI395eU = ConcreteGrade.B25;

	private RebarGrade pvWmiyDL31L = RebarGrade.CB400V;

	private double PtNmiSqYJ5g = 0.85;

	private bool m01miWOiNds;

	private double N39mi8rBkLf = 2.0;

	private bool sW7mi5VkTZI;

	private double SdLmiucFa0p = 1.1;

	private double wbKmi1Dq12l = 3600.0;

	private double HlNmi7Xvb20 = 0.7;

	private Dictionary<string, double> YnjmiOlgRnq = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, double> RxNmiqpOije = new Dictionary<string, double>();

	private string DNfmigLReV4 = "San sang";

	private int UPbmiaTncYY;

	private int Xp5miKCNLnx;

	private double z36miEbZU3g;

	private string K3Emi46W68t = "";

	private bool hNOmioo2BMd;

	private bool f0bmikLJUdr;

	private bool J96miAfnIxl;

	private List<CircularColumnCheckItem> UK2miFhcmEJ = new List<CircularColumnCheckItem>();

	private Dictionary<string, (int, double)> T0AmiYkGjwM = new Dictionary<string, (int, double)>();

	private CircularColumnCheckItem rdrmidS4Xir;

	private string GYkmipx2BAq = "";

	private bool Tvdmit4Ioa0;

	private string wffmizR1mrB = "<Không chọn>";

	private string hK9meVqC53F = "<Không chọn>";

	private string cTomenKrmIc;

	private bool uV0mesH7NsZ;

	private string UUDmeHKYuaE;

	private CircularColumnCheckItem ltLmeUwKwnJ;

	private bool cjNmeLSPsl9 = true;

	private bool U34meCdAKqZ;

	private bool LrumeisXwcx = true;

	private double QSXmeeoMqDU = 15.0;

	private bool uj8melwn8BA = true;

	private bool uMGmeMo6g8Y = true;

	private bool SYTme90xYCS = true;

	private bool mOymexxu4up = true;

	private bool YB3memnCto9;

	private bool LjFmejDkNrc = true;

	private bool M1EmeN8J51t = true;

	private List<CircularColumnPlanItem> GHvmecMHVDM = new List<CircularColumnPlanItem>();

	private ObservableCollection<string> Qs5meTZaHb5 = new ObservableCollection<string>();

	private List<double> kbwme3n9Rus = new List<double>();

	private List<double> mDjmeZriaPY = new List<double>();

	private List<string> zFfmePl0TJs = new List<string>();

	private List<string> vNlmeRMjSuI = new List<string>();

	private EtabsExportData qg2meJCnYra;

	private bool DLmmeDcvAZw = true;

	private bool TNMmebTGMrp = true;

	private bool IoqmevZxFet = true;

	private bool EdwmeB6oygA = true;

	private bool BgameGQE7Jl;

	private bool SHJmehD7I5A;

	private bool qKxmew0eZ0a = true;

	private bool PIKmeQYFtj1 = true;

	private bool MVCme69xuKM = true;

	private bool a3lmerFqu51 = true;

	private bool rtEmeXtyDJ8;

	private CircularColumnCheckItem AsSme0qRse1;

	private string Pyome2BfoSZ;

	private CircularColumnCheckItem VhFmefKOrav;

	private ObservableCollection<ColumnGridLine> SRGmeI6tw2v = new ObservableCollection<ColumnGridLine>();

	private ObservableCollection<ColumnGridLine> Mr9meyyXr1F = new ObservableCollection<ColumnGridLine>();

	private string NoVmeSiUvX1;

	private string w8MmeWsglhi;

	private double YSNme81VCYv;

	private bool Siyme511kWo;

	private readonly Document xeSmeuxBVDm;

	private ObservableCollection<FilterOptionItem> VDMme1x1Zo3 = new ObservableCollection<FilterOptionItem>();

	private ObservableCollection<FilterOptionItem> OiXme7veW75 = new ObservableCollection<FilterOptionItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FrameSectionAssignment> qi7meOsqwX4;

	[CompilerGenerated]
	private readonly ObservableCollection<CircularFrameSection> wU8meqobo2I;

	[CompilerGenerated]
	private readonly ObservableCollection<EtabsColumnForce> IrImegEGi5c;

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> z8mmeayNEEJ;

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> UB2meKeq7y0;

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> Ie5meEldObr;

	[CompilerGenerated]
	private readonly ObservableCollection<string> RfAme42bvmn;

	[CompilerGenerated]
	private readonly ObservableCollection<CircularColumnCheckItem> hNomeojNTu8;

	private List<InteractionCurvePoint> aC0mekFQtmE;

	[CompilerGenerated]
	private double TnImeApPoQm;

	[CompilerGenerated]
	private double gCVmeFnii6j;

	[CompilerGenerated]
	private double zxCmeYiceGA;

	[CompilerGenerated]
	private double WyEmeduh2ao;

	[CompilerGenerated]
	private double mvUmepUN43p;

	[CompilerGenerated]
	private double kLKmet3VRep;

	public static readonly double[] dsomezrj3I4;

	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> urvmlVJ9QHt;

	private double pk6mlniblyc = 5.0;

	[CompilerGenerated]
	private readonly ObservableCollection<CircularColumnCheckItem> Yi5mlsFn0n6 = new ObservableCollection<CircularColumnCheckItem>();

	[CompilerGenerated]
	private Action LxSmlHRDgqy;

	[CompilerGenerated]
	private readonly ObservableCollection<CircularColumnCheckItem> NZymlU8bDok = new ObservableCollection<CircularColumnCheckItem>();

	[CompilerGenerated]
	private Action JSXmlLavIxe;

	[CompilerGenerated]
	private readonly ICommand A7HmlCNRhUK;

	[CompilerGenerated]
	private readonly ICommand kaXmli0TWn6;

	[CompilerGenerated]
	private readonly ICommand qdKmleFNDkK;

	[CompilerGenerated]
	private readonly ICommand wdFmllIGY7B;

	[CompilerGenerated]
	private readonly ICommand hWTmlMvaZTO;

	[CompilerGenerated]
	private readonly ICommand UJmml93PUsj;

	[CompilerGenerated]
	private readonly ICommand u74mlx90jCF;

	[CompilerGenerated]
	private readonly ICommand awOmlmJcSNS;

	[CompilerGenerated]
	private readonly ICommand At5mljSArn5;

	[CompilerGenerated]
	private readonly ICommand A1PmlNuCpA7;

	[CompilerGenerated]
	private readonly ICommand xW3mlcLBFBr;

	[CompilerGenerated]
	private readonly ICommand K7hmlTQ45kG;

	[CompilerGenerated]
	private readonly ICommand x62ml3qQmES;

	[CompilerGenerated]
	private readonly ICommand dNymlZrUjmP;

	[CompilerGenerated]
	private readonly ICommand cKImlPBLtA3;

	[CompilerGenerated]
	private readonly ICommand BcwmlRynGLx;

	[CompilerGenerated]
	private readonly ICommand RQRmlJxAo2p;

	[CompilerGenerated]
	private readonly ICommand MTNmlDhFEb3;

	[CompilerGenerated]
	private readonly ICommand Fc5mlbxCN1O;

	[CompilerGenerated]
	private readonly ICommand dabmlvU6Nxy;

	[CompilerGenerated]
	private readonly ICommand DnmmlB69ugJ;

	[CompilerGenerated]
	private readonly ICommand mCLmlGeYheE;

	[CompilerGenerated]
	private readonly ICommand k8WmlhjAAZ3;

	[CompilerGenerated]
	private readonly ICommand v5NmlwqG2Pg;

	[CompilerGenerated]
	private readonly ICommand JIqmlQHeeoL;

	[CompilerGenerated]
	private readonly ICommand XE7ml6FAV7U;

	[CompilerGenerated]
	private Action O3kmlrJOtMS;

	[CompilerGenerated]
	private Action QxsmlXDkccu;

	private bool aZHml0FH8cl;

	internal static object E28wEG6RW0AyNVl4XltM;

	public ObservableCollection<FrameSectionAssignment> FrameAssignments
	{
		[CompilerGenerated]
		get
		{
			return qi7meOsqwX4;
		}
	}

	public ObservableCollection<CircularFrameSection> CircularFrameSections
	{
		[CompilerGenerated]
		get
		{
			return wU8meqobo2I;
		}
	}

	public ObservableCollection<EtabsColumnForce> ColumnForces
	{
		[CompilerGenerated]
		get
		{
			return IrImegEGi5c;
		}
	}

	public string EtabsStatus
	{
		get
		{
			return rJTmiwSgFEs;
		}
		set
		{
			rJTmiwSgFEs = value;
			JkrmimMv6xl("EtabsStatus");
		}
	}

	public ObservableCollection<FilterOptionItem> ComboFilters
	{
		[CompilerGenerated]
		get
		{
			return z8mmeayNEEJ;
		}
	}

	public ObservableCollection<FilterOptionItem> StoryFilters
	{
		[CompilerGenerated]
		get
		{
			return UB2meKeq7y0;
		}
	}

	public ObservableCollection<FilterOptionItem> ColumnFilters
	{
		[CompilerGenerated]
		get
		{
			return Ie5meEldObr;
		}
	}

	public ObservableCollection<string> AvailableCombos
	{
		[CompilerGenerated]
		get
		{
			return RfAme42bvmn;
		}
	}

	public bool ShowFilters => y5cmi6biACv;

	public string LongTermCombo1
	{
		get
		{
			return wffmizR1mrB;
		}
		set
		{
			wffmizR1mrB = value;
			JkrmimMv6xl("LongTermCombo1");
			S5FmCKddNUk(null);
		}
	}

	public string LongTermCombo2
	{
		get
		{
			return hK9meVqC53F;
		}
		set
		{
			hK9meVqC53F = value;
			JkrmimMv6xl("LongTermCombo2");
			S5FmCKddNUk(null);
		}
	}

	public double Diameter
	{
		get
		{
			return llWmiXZP77b;
		}
		set
		{
			llWmiXZP77b = value;
			JkrmimMv6xl("Diameter");
			JkrmimMv6xl("TotalSteelArea");
			JkrmimMv6xl("SteelRatio");
			JkrmimMv6xl("SteelRatioWarning");
			JkrmimMv6xl("HasSteelRatioWarning");
			eD7mCY8ryI0(null);
		}
	}

	public double Cover
	{
		get
		{
			return QE7mi05mgnd;
		}
		set
		{
			QE7mi05mgnd = value;
			JkrmimMv6xl("Cover");
			eD7mCY8ryI0(null);
		}
	}

	public double BarDiameter
	{
		get
		{
			return QC8mi2Ir5aF;
		}
		set
		{
			QC8mi2Ir5aF = value;
			JkrmimMv6xl("BarDiameter");
			JkrmimMv6xl("TotalSteelArea");
			JkrmimMv6xl("SteelRatio");
			JkrmimMv6xl("SteelRatioWarning");
			JkrmimMv6xl("HasSteelRatioWarning");
			eD7mCY8ryI0(null);
		}
	}

	public int BarCount
	{
		get
		{
			return D9ymif5beO8;
		}
		set
		{
			D9ymif5beO8 = value;
			JkrmimMv6xl("BarCount");
			JkrmimMv6xl("TotalSteelArea");
			JkrmimMv6xl("SteelRatio");
			JkrmimMv6xl("SteelRatioWarning");
			JkrmimMv6xl("HasSteelRatioWarning");
			eD7mCY8ryI0(null);
		}
	}

	public double TotalSteelArea => Math.Round((double)BarCount * Math.PI * BarDiameter * BarDiameter / 400.0, 1);

	public double SteelRatio
	{
		get
		{
			double num = Math.PI * Diameter * Diameter / 4.0;
			if (num >= 1.0)
			{
				return Math.Round((double)BarCount * Math.PI * BarDiameter * BarDiameter / 4.0 / num * 100.0, 2);
			}
			return 0.0;
		}
	}

	public string SteelRatioWarning
	{
		get
		{
			double steelRatio = SteelRatio;
			if (steelRatio >= 0.2)
			{
				if (steelRatio <= 5.0)
				{
					return "";
				}
				return "> 5.00% (vuot qua)";
			}
			return "< 0.20% (khong dat)";
		}
	}

	public bool HasSteelRatioWarning => !string.IsNullOrEmpty(SteelRatioWarning);

	public ConcreteGrade ConcreteGrade
	{
		get
		{
			return H28miI395eU;
		}
		set
		{
			H28miI395eU = value;
			JkrmimMv6xl("ConcreteGrade");
			eD7mCY8ryI0(null);
		}
	}

	public RebarGrade RebarGrade
	{
		get
		{
			return pvWmiyDL31L;
		}
		set
		{
			pvWmiyDL31L = value;
			JkrmimMv6xl("RebarGrade");
			eD7mCY8ryI0(null);
		}
	}

	public double GammaB
	{
		get
		{
			return PtNmiSqYJ5g;
		}
		set
		{
			PtNmiSqYJ5g = value;
			JkrmimMv6xl("GammaB");
			eD7mCY8ryI0(null);
		}
	}

	public bool UseCustomPhiL
	{
		get
		{
			return m01miWOiNds;
		}
		set
		{
			m01miWOiNds = value;
			JkrmimMv6xl("UseCustomPhiL");
		}
	}

	public double CustomPhiLValue
	{
		get
		{
			return N39mi8rBkLf;
		}
		set
		{
			N39mi8rBkLf = value;
			JkrmimMv6xl("CustomPhiLValue");
		}
	}

	public bool SeismicMinRatio
	{
		get
		{
			return sW7mi5VkTZI;
		}
		set
		{
			sW7mi5VkTZI = value;
			JkrmimMv6xl("SeismicMinRatio");
		}
	}

	public double FsThreshold
	{
		get
		{
			return SdLmiucFa0p;
		}
		set
		{
			SdLmiucFa0p = value;
			JkrmimMv6xl("FsThreshold");
		}
	}

	public double ColumnHeight
	{
		get
		{
			return wbKmi1Dq12l;
		}
		set
		{
			wbKmi1Dq12l = value;
			JkrmimMv6xl("ColumnHeight");
		}
	}

	public double Psi
	{
		get
		{
			return HlNmi7Xvb20;
		}
		set
		{
			HlNmi7Xvb20 = value;
			JkrmimMv6xl("Psi");
			eD7mCY8ryI0(null);
		}
	}

	public ObservableCollection<CircularColumnCheckItem> CheckResults
	{
		[CompilerGenerated]
		get
		{
			return hNomeojNTu8;
		}
	}

	public List<InteractionCurvePoint> DiagramPoints
	{
		get
		{
			return aC0mekFQtmE;
		}
		private set
		{
			aC0mekFQtmE = value;
			JkrmimMv6xl("DiagramPoints");
		}
	}

	public double N0_kN
	{
		[CompilerGenerated]
		get
		{
			return TnImeApPoQm;
		}
		[CompilerGenerated]
		private set
		{
			TnImeApPoQm = value;
		}
	}

	public double Nt_kN
	{
		[CompilerGenerated]
		get
		{
			return gCVmeFnii6j;
		}
		[CompilerGenerated]
		private set
		{
			gCVmeFnii6j = value;
		}
	}

	public double M0_kNm
	{
		[CompilerGenerated]
		get
		{
			return zxCmeYiceGA;
		}
		[CompilerGenerated]
		private set
		{
			zxCmeYiceGA = value;
		}
	}

	public double Nb_kN
	{
		[CompilerGenerated]
		get
		{
			return WyEmeduh2ao;
		}
		[CompilerGenerated]
		private set
		{
			WyEmeduh2ao = value;
		}
	}

	public double Mb_kNm
	{
		[CompilerGenerated]
		get
		{
			return mvUmepUN43p;
		}
		[CompilerGenerated]
		private set
		{
			mvUmepUN43p = value;
		}
	}

	public double XiR
	{
		[CompilerGenerated]
		get
		{
			return kLKmet3VRep;
		}
		[CompilerGenerated]
		private set
		{
			kLKmet3VRep = value;
		}
	}

	public string StatusText
	{
		get
		{
			return DNfmigLReV4;
		}
		set
		{
			DNfmigLReV4 = value;
			JkrmimMv6xl("StatusText");
		}
	}

	public int PassCount
	{
		get
		{
			return UPbmiaTncYY;
		}
		set
		{
			UPbmiaTncYY = value;
			JkrmimMv6xl("PassCount");
		}
	}

	public int FailCount
	{
		get
		{
			return Xp5miKCNLnx;
		}
		set
		{
			Xp5miKCNLnx = value;
			JkrmimMv6xl("FailCount");
		}
	}

	public double FsMin
	{
		get
		{
			return z36miEbZU3g;
		}
		set
		{
			z36miEbZU3g = value;
			JkrmimMv6xl("FsMin");
		}
	}

	public string FsMinCombo
	{
		get
		{
			return K3Emi46W68t;
		}
		set
		{
			K3Emi46W68t = value;
			JkrmimMv6xl("FsMinCombo");
		}
	}

	public bool ShowWorstOnly
	{
		get
		{
			return hNOmioo2BMd;
		}
		set
		{
			hNOmioo2BMd = value;
			JkrmimMv6xl("ShowWorstOnly");
			yKEminHQVyk();
		}
	}

	public bool ShowFailedFsOnly
	{
		get
		{
			return f0bmikLJUdr;
		}
		set
		{
			f0bmikLJUdr = value;
			JkrmimMv6xl("ShowFailedFsOnly");
			yKEminHQVyk();
		}
	}

	public bool ShowOverSteelRatioOnly
	{
		get
		{
			return J96miAfnIxl;
		}
		set
		{
			J96miAfnIxl = value;
			JkrmimMv6xl("ShowOverSteelRatioOnly");
			yKEminHQVyk();
		}
	}

	public bool HasManualOverrides => T0AmiYkGjwM.Count > 0;

	public ObservableCollection<FilterOptionItem> DiameterFilters
	{
		[CompilerGenerated]
		get
		{
			return urvmlVJ9QHt;
		}
	}

	public double MaxSteelRatioLimit
	{
		get
		{
			return pk6mlniblyc;
		}
		set
		{
			pk6mlniblyc = value;
			JkrmimMv6xl("MaxSteelRatioLimit");
			JkrmimMv6xl("SteelRatioWarning");
			JkrmimMv6xl("HasSteelRatioWarning");
			eD7mCY8ryI0(null);
			yKEminHQVyk();
		}
	}

	public CircularColumnCheckItem SelectedCheckResult
	{
		get
		{
			return rdrmidS4Xir;
		}
		set
		{
			rdrmidS4Xir = value;
			JkrmimMv6xl("SelectedCheckResult");
			if (value != null)
			{
				xAkmCppxusG(value);
			}
		}
	}

	public string CurrentGroupInfo
	{
		get
		{
			return GYkmipx2BAq;
		}
		set
		{
			GYkmipx2BAq = value;
			JkrmimMv6xl("CurrentGroupInfo");
		}
	}

	public bool HasDetailedResult
	{
		get
		{
			return Tvdmit4Ioa0;
		}
		set
		{
			Tvdmit4Ioa0 = value;
			JkrmimMv6xl("HasDetailedResult");
		}
	}

	public string SummaryLine
	{
		get
		{
			double value = MaterialPropertyTables.GetConcrete(ConcreteGrade).Rb * GammaB;
			double rs = MaterialPropertyTables.yBfjIkkTI0I(RebarGrade).Rs;
			return $"{BarCount}d{BarDiameter:F0} | As={TotalSteelArea:F1}cm2 | mu={SteelRatio:F2}% | Rb={value:F1}MPa | Rs={rs:F0}MPa";
		}
	}

	public ObservableCollection<FilterOptionItem> ResultStories
	{
		get
		{
			return VDMme1x1Zo3;
		}
		set
		{
			VDMme1x1Zo3 = value;
			JkrmimMv6xl("ResultStories");
		}
	}

	public ObservableCollection<FilterOptionItem> ResultLabels
	{
		get
		{
			return OiXme7veW75;
		}
		set
		{
			OiXme7veW75 = value;
			JkrmimMv6xl("ResultLabels");
		}
	}

	public int ForceLineCount => ColumnForces?.Count ?? 0;

	public int ComboCount
	{
		get
		{
			ObservableCollection<FilterOptionItem> comboFilters = ComboFilters;
			if (comboFilters != null)
			{
				return Enumerable.Count(comboFilters, (FilterOptionItem f) => f.IsSelected);
			}
			return 0;
		}
	}

	public ObservableCollection<string> PlanStories
	{
		get
		{
			return Qs5meTZaHb5;
		}
		set
		{
			JkrmimMv6xl("PlanStories");
		}
	}

	public string PlanViewStory
	{
		get
		{
			return cTomenKrmIc;
		}
		set
		{
			cTomenKrmIc = value;
			JkrmimMv6xl("PlanViewStory");
			YJOmisiLMPq();
		}
	}

	public bool ShowPlanDetailPanel
	{
		get
		{
			return uV0mesH7NsZ;
		}
		set
		{
			uV0mesH7NsZ = value;
			JkrmimMv6xl("ShowPlanDetailPanel");
		}
	}

	public string SelectedColumnLabel
	{
		get
		{
			return UUDmeHKYuaE;
		}
		set
		{
			UUDmeHKYuaE = value;
			JkrmimMv6xl("SelectedColumnLabel");
		}
	}

	public ObservableCollection<CircularColumnCheckItem> SelectedColumnStack
	{
		[CompilerGenerated]
		get
		{
			return Yi5mlsFn0n6;
		}
	}

	public CircularColumnCheckItem SelectedPlanDetailItem
	{
		get
		{
			return ltLmeUwKwnJ;
		}
		set
		{
			ltLmeUwKwnJ = value;
			JkrmimMv6xl("SelectedPlanDetailItem");
			LxSmlHRDgqy?.Invoke();
		}
	}

	public bool EnableAutoGroup
	{
		get
		{
			return cjNmeLSPsl9;
		}
		set
		{
			cjNmeLSPsl9 = value;
			JkrmimMv6xl("EnableAutoGroup");
		}
	}

	public bool GroupByAngle
	{
		get
		{
			return U34meCdAKqZ;
		}
		set
		{
			U34meCdAKqZ = value;
			JkrmimMv6xl("GroupByAngle");
		}
	}

	public bool ShowPlanGroup
	{
		get
		{
			return LrumeisXwcx;
		}
		set
		{
			LrumeisXwcx = value;
			JkrmimMv6xl("ShowPlanGroup");
		}
	}

	public double PlanTextOffset
	{
		get
		{
			return QSXmeeoMqDU;
		}
		set
		{
			QSXmeeoMqDU = value;
			JkrmimMv6xl("PlanTextOffset");
		}
	}

	public bool ShowPlanLabel
	{
		get
		{
			return uj8melwn8BA;
		}
		set
		{
			uj8melwn8BA = value;
			JkrmimMv6xl("ShowPlanLabel");
		}
	}

	public bool ShowPlanSection
	{
		get
		{
			return uMGmeMo6g8Y;
		}
		set
		{
			uMGmeMo6g8Y = value;
			JkrmimMv6xl("ShowPlanSection");
		}
	}

	public bool ShowPlanRebar
	{
		get
		{
			return SYTme90xYCS;
		}
		set
		{
			SYTme90xYCS = value;
			JkrmimMv6xl("ShowPlanRebar");
		}
	}

	public bool ShowPlanFS
	{
		get
		{
			return mOymexxu4up;
		}
		set
		{
			mOymexxu4up = value;
			JkrmimMv6xl("ShowPlanFS");
		}
	}

	public bool ShowPlanSteelRatio
	{
		get
		{
			return YB3memnCto9;
		}
		set
		{
			YB3memnCto9 = value;
			JkrmimMv6xl("ShowPlanSteelRatio");
		}
	}

	public bool ShowPlanGrid
	{
		get
		{
			return LjFmejDkNrc;
		}
		set
		{
			LjFmejDkNrc = value;
			JkrmimMv6xl("ShowPlanGrid");
		}
	}

	public bool ShowPlanDim
	{
		get
		{
			return M1EmeN8J51t;
		}
		set
		{
			M1EmeN8J51t = value;
			JkrmimMv6xl("ShowPlanDim");
		}
	}

	public List<CircularColumnPlanItem> PlanColumnItems
	{
		get
		{
			return GHvmecMHVDM;
		}
		set
		{
			GHvmecMHVDM = value;
			JkrmimMv6xl("PlanColumnItems");
		}
	}

	public List<double> GridXs => kbwme3n9Rus;

	public List<double> GridYs => mDjmeZriaPY;

	public List<string> GridXNames => zFfmePl0TJs;

	public List<string> GridYNames => vNlmeRMjSuI;

	public EtabsExportData Etabs3DModelData
	{
		get
		{
			return qg2meJCnYra;
		}
		set
		{
			qg2meJCnYra = value;
			JkrmimMv6xl("Etabs3DModelData");
		}
	}

	public bool Show3DSlabs
	{
		get
		{
			return DLmmeDcvAZw;
		}
		set
		{
			DLmmeDcvAZw = value;
			JkrmimMv6xl("Show3DSlabs");
		}
	}

	public bool Show3DBeams
	{
		get
		{
			return TNMmebTGMrp;
		}
		set
		{
			TNMmebTGMrp = value;
			JkrmimMv6xl("Show3DBeams");
		}
	}

	public bool Show3DColumns
	{
		get
		{
			return IoqmevZxFet;
		}
		set
		{
			IoqmevZxFet = value;
			JkrmimMv6xl("Show3DColumns");
		}
	}

	public bool Show3DGrids
	{
		get
		{
			return EdwmeB6oygA;
		}
		set
		{
			EdwmeB6oygA = value;
			JkrmimMv6xl("Show3DGrids");
		}
	}

	public bool Show3DColorByFS
	{
		get
		{
			return BgameGQE7Jl;
		}
		set
		{
			BgameGQE7Jl = value;
			JkrmimMv6xl("Show3DColorByFS");
		}
	}

	public bool Show3DColumnAsLine
	{
		get
		{
			return SHJmehD7I5A;
		}
		set
		{
			SHJmehD7I5A = value;
			JkrmimMv6xl("Show3DColumnAsLine");
		}
	}

	public bool Show3DLabel
	{
		get
		{
			return qKxmew0eZ0a;
		}
		set
		{
			qKxmew0eZ0a = value;
			JkrmimMv6xl("Show3DLabel");
		}
	}

	public bool Show3DSection
	{
		get
		{
			return PIKmeQYFtj1;
		}
		set
		{
			PIKmeQYFtj1 = value;
			JkrmimMv6xl("Show3DSection");
		}
	}

	public bool Show3DRebar
	{
		get
		{
			return MVCme69xuKM;
		}
		set
		{
			MVCme69xuKM = value;
			JkrmimMv6xl("Show3DRebar");
		}
	}

	public bool Show3DFS
	{
		get
		{
			return a3lmerFqu51;
		}
		set
		{
			a3lmerFqu51 = value;
			JkrmimMv6xl("Show3DFS");
		}
	}

	public bool Show3DSteelRatio
	{
		get
		{
			return rtEmeXtyDJ8;
		}
		set
		{
			rtEmeXtyDJ8 = value;
			JkrmimMv6xl("Show3DSteelRatio");
		}
	}

	public CircularColumnCheckItem Selected3DColumn
	{
		get
		{
			return AsSme0qRse1;
		}
		set
		{
			AsSme0qRse1 = value;
			JkrmimMv6xl("Selected3DColumn");
			if (value != null)
			{
				BlpmiL2wPxn(value.UniqueName);
			}
			JkrmimMv6xl("HasSelected3DColumn");
		}
	}

	public string Selected3DColumnLabel
	{
		get
		{
			return Pyome2BfoSZ;
		}
		set
		{
			Pyome2BfoSZ = value;
			JkrmimMv6xl("Selected3DColumnLabel");
		}
	}

	public ObservableCollection<CircularColumnCheckItem> Selected3DColumnStack
	{
		[CompilerGenerated]
		get
		{
			return NZymlU8bDok;
		}
	}

	public bool HasSelected3DColumn => Selected3DColumn != null;

	public CircularColumnCheckItem Selected3DPlanDetailItem
	{
		get
		{
			return VhFmefKOrav;
		}
		set
		{
			VhFmefKOrav = value;
			JkrmimMv6xl("Selected3DPlanDetailItem");
			JSXmlLavIxe?.Invoke();
		}
	}

	public ObservableCollection<ColumnGridLine> AxisXButtons => SRGmeI6tw2v;

	public ObservableCollection<ColumnGridLine> AxisYButtons => Mr9meyyXr1F;

	public string Active3DGridName
	{
		get
		{
			return NoVmeSiUvX1;
		}
		set
		{
			NoVmeSiUvX1 = value;
			JkrmimMv6xl("Active3DGridName");
		}
	}

	public string Active3DGridDir
	{
		get
		{
			return w8MmeWsglhi;
		}
		set
		{
			w8MmeWsglhi = value;
			JkrmimMv6xl("Active3DGridDir");
		}
	}

	public double Active3DGridCoord
	{
		get
		{
			return YSNme81VCYv;
		}
		set
		{
			YSNme81VCYv = value;
			JkrmimMv6xl("Active3DGridCoord");
		}
	}

	public ICommand CalculateCommand
	{
		[CompilerGenerated]
		get
		{
			return A7HmlCNRhUK;
		}
	}

	public ICommand ConnectEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return kaXmli0TWn6;
		}
	}

	public ICommand ReadForcesCommand
	{
		[CompilerGenerated]
		get
		{
			return qdKmleFNDkK;
		}
	}

	public ICommand SuggestRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return wdFmllIGY7B;
		}
	}

	public ICommand ApplyFilterCommand
	{
		[CompilerGenerated]
		get
		{
			return hWTmlMvaZTO;
		}
	}

	public ICommand UpdateRebarFromGridCommand
	{
		[CompilerGenerated]
		get
		{
			return UJmml93PUsj;
		}
	}

	public ICommand SelectAllResultStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return u74mlx90jCF;
		}
	}

	public ICommand DeselectAllResultStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return awOmlmJcSNS;
		}
	}

	public ICommand SelectAllResultLabelsCommand
	{
		[CompilerGenerated]
		get
		{
			return At5mljSArn5;
		}
	}

	public ICommand DeselectAllResultLabelsCommand
	{
		[CompilerGenerated]
		get
		{
			return A1PmlNuCpA7;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return xW3mlcLBFBr;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return K7hmlTQ45kG;
		}
	}

	public ICommand SelectAllStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return x62ml3qQmES;
		}
	}

	public ICommand DeselectAllStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return dNymlZrUjmP;
		}
	}

	public ICommand SelectAllColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return cKImlPBLtA3;
		}
	}

	public ICommand DeselectAllColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return BcwmlRynGLx;
		}
	}

	public ICommand ClearLocksCommand
	{
		[CompilerGenerated]
		get
		{
			return RQRmlJxAo2p;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return MTNmlDhFEb3;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return Fc5mlbxCN1O;
		}
	}

	public ICommand DrawSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return dabmlvU6Nxy;
		}
	}

	public ICommand DrawAllCommand
	{
		[CompilerGenerated]
		get
		{
			return DnmmlB69ugJ;
		}
	}

	public ICommand CopyQuantityToOtherStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return mCLmlGeYheE;
		}
	}

	public ICommand CopyDiameterToOtherStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return k8WmlhjAAZ3;
		}
	}

	public ICommand Copy3DQuantityToOtherStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return v5NmlwqG2Pg;
		}
	}

	public ICommand Copy3DDiameterToOtherStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return JIqmlQHeeoL;
		}
	}

	public ICommand SwitchToAxisCommand
	{
		[CompilerGenerated]
		get
		{
			return XE7ml6FAV7U;
		}
	}

	public IReadOnlyList<CircularColumnCheckItem> AllCheckResults => UK2miFhcmEJ;

	public Action RequestHideUI
	{
		[CompilerGenerated]
		get
		{
			return O3kmlrJOtMS;
		}
		[CompilerGenerated]
		set
		{
			O3kmlrJOtMS = value;
		}
	}

	public Action RequestShowUI
	{
		[CompilerGenerated]
		get
		{
			return QxsmlXDkccu;
		}
		[CompilerGenerated]
		set
		{
			QxsmlXDkccu = value;
		}
	}

	public event Action OnPlanDetailItemSelected
	{
		[CompilerGenerated]
		add
		{
			Action action = LxSmlHRDgqy;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref LxSmlHRDgqy, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = LxSmlHRDgqy;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref LxSmlHRDgqy, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action On3DDetailItemSelected
	{
		[CompilerGenerated]
		add
		{
			Action action = JSXmlLavIxe;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref JSXmlLavIxe, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = JSXmlLavIxe;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref JSXmlLavIxe, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public TinhCotTronViewModel(Document document_1 = null)
	{
		xeSmeuxBVDm = document_1;
		qi7meOsqwX4 = new ObservableCollection<FrameSectionAssignment>();
		wU8meqobo2I = new ObservableCollection<CircularFrameSection>();
		IrImegEGi5c = new ObservableCollection<EtabsColumnForce>();
		hNomeojNTu8 = new ObservableCollection<CircularColumnCheckItem>();
		DiagramPoints = new List<InteractionCurvePoint>();
		z8mmeayNEEJ = new ObservableCollection<FilterOptionItem>();
		UB2meKeq7y0 = new ObservableCollection<FilterOptionItem>();
		Ie5meEldObr = new ObservableCollection<FilterOptionItem>();
		RfAme42bvmn = new ObservableCollection<string>();
		A7HmlCNRhUK = new CircularColumnRelayCommand(Rs2mC4cqs2N);
		kaXmli0TWn6 = new CircularColumnRelayCommand(CXZmCalZGJJ);
		qdKmleFNDkK = new CircularColumnRelayCommand(S5FmCKddNUk, (object object_1) => y5cmi6biACv);
		wdFmllIGY7B = new CircularColumnRelayCommand(pxXmCkxVcur);
		hWTmlMvaZTO = new CircularColumnRelayCommand(nhpmCEmUSk7);
		UJmml93PUsj = new CircularColumnRelayCommand(ujhmCAIjUKI);
		xW3mlcLBFBr = new CircularColumnRelayCommand((object object_1) =>
		{
			tQ9miHyO9qP(ComboFilters, bool_29: true);
		});
		K7hmlTQ45kG = new CircularColumnRelayCommand((object object_1) =>
		{
			tQ9miHyO9qP(ComboFilters, bool_29: false);
		});
		x62ml3qQmES = new CircularColumnRelayCommand((object object_1) =>
		{
			tQ9miHyO9qP(StoryFilters, bool_29: true);
		});
		dNymlZrUjmP = new CircularColumnRelayCommand((object object_1) =>
		{
			tQ9miHyO9qP(StoryFilters, bool_29: false);
		});
		cKImlPBLtA3 = new CircularColumnRelayCommand((object object_1) =>
		{
			tQ9miHyO9qP(ColumnFilters, bool_29: true);
		});
		BcwmlRynGLx = new CircularColumnRelayCommand((object object_1) =>
		{
			tQ9miHyO9qP(ColumnFilters, bool_29: false);
		});
		RQRmlJxAo2p = new CircularColumnRelayCommand((object object_1) =>
		{
			T0AmiYkGjwM.Clear();
			JkrmimMv6xl("HasManualOverrides");
			StatusText = "Da xoa toan bo khoa thep chinh tay. Hay bam F5 de tu dong de xuat lai.";
		});
		MTNmlDhFEb3 = new CircularColumnRelayCommand(LpAmCtaXSeK);
		Fc5mlbxCN1O = new CircularColumnRelayCommand(eGZmCz1LQAf);
		dabmlvU6Nxy = new CircularColumnRelayCommand(KJamCFO6cI8);
		DnmmlB69ugJ = new CircularColumnRelayCommand(J2AmCd10rPX);
		u74mlx90jCF = new CircularColumnRelayCommand((object object_1) =>
		{
			tQ9miHyO9qP(VDMme1x1Zo3, bool_29: true);
			yKEminHQVyk();
		});
		awOmlmJcSNS = new CircularColumnRelayCommand((object object_1) =>
		{
			tQ9miHyO9qP(VDMme1x1Zo3, bool_29: false);
			yKEminHQVyk();
		});
		At5mljSArn5 = new CircularColumnRelayCommand((object object_1) =>
		{
			tQ9miHyO9qP(OiXme7veW75, bool_29: true);
			yKEminHQVyk();
		});
		A1PmlNuCpA7 = new CircularColumnRelayCommand((object object_1) =>
		{
			tQ9miHyO9qP(OiXme7veW75, bool_29: false);
			yKEminHQVyk();
		});
		mCLmlGeYheE = new CircularColumnRelayCommand(Cppmiej9s5q);
		k8WmlhjAAZ3 = new CircularColumnRelayCommand(zsSmildJKDe);
		v5NmlwqG2Pg = new CircularColumnRelayCommand(SW0miMYkpk3);
		JIqmlQHeeoL = new CircularColumnRelayCommand(J0rmi9pMbFw);
		XE7ml6FAV7U = new CircularColumnRelayCommand(Y9PmixJH150);
		urvmlVJ9QHt = new ObservableCollection<FilterOptionItem>();
		double[] array = dsomezrj3I4;
		foreach (double value in array)
		{
			DiameterFilters.Add(new FilterOptionItem
			{
				Name = $"d{value}",
				IsSelected = true
			});
		}
	}

	private void CXZmCalZGJJ(object object_1)
	{
		try
		{
			K2vmiQJpcBJ = new EtabsCircularColumnConnector();
			y5cmi6biACv = K2vmiQJpcBJ.IsConnected;
			if (!y5cmi6biACv)
			{
				EtabsStatus = "Khong the ket noi";
				StatusText = "Ket noi ETABS that bai.";
				return;
			}
			EtabsStatus = "Da ket noi ETABS thanh cong";
			List<string> list = K2vmiQJpcBJ.O1BmCGtxPKx();
			ComboFilters.Clear();
			AvailableCombos.Clear();
			AvailableCombos.Add("<Không chọn>");
			foreach (string item in list)
			{
				ComboFilters.Add(new FilterOptionItem
				{
					Name = item,
					IsSelected = false
				});
				AvailableCombos.Add(item);
			}
			LongTermCombo1 = "<Không chọn>";
			LongTermCombo2 = "<Không chọn>";
			List<string> list2 = K2vmiQJpcBJ.yhmmChgJFsU();
			StoryFilters.Clear();
			foreach (string item2 in list2)
			{
				StoryFilters.Add(new FilterOptionItem
				{
					Name = item2,
					IsSelected = true
				});
			}
			Qs5meTZaHb5.Clear();
			Qs5meTZaHb5.Add("<Tất cả>");
			foreach (string item3 in list2)
			{
				Qs5meTZaHb5.Add(item3);
			}
			JkrmimMv6xl("PlanStories");
			if (Qs5meTZaHb5.Count <= 1)
			{
				if (Qs5meTZaHb5.Count > 0)
				{
					PlanViewStory = Qs5meTZaHb5[0];
				}
			}
			else
			{
				PlanViewStory = Qs5meTZaHb5[1];
			}
			YnjmiOlgRnq = K2vmiQJpcBJ.b5WmCwVx0Bi();
			if (YnjmiOlgRnq.Count > 0)
			{
				ColumnHeight = YnjmiOlgRnq.Values.First();
			}
			(kbwme3n9Rus, zFfmePl0TJs, mDjmeZriaPY, vNlmeRMjSuI) = K2vmiQJpcBJ.BYFmCIV5uWd();
			JkrmimMv6xl("ShowFilters");
			StatusText = $"Ket noi thanh cong. {list.Count} combos, {list2.Count} stories.";
		}
		catch (Exception ex)
		{
			EtabsStatus = "Loi ket noi";
			StatusText = "Loi: " + ex.Message;
		}
	}

	private void S5FmCKddNUk(object object_1)
	{
		if (!y5cmi6biACv || K2vmiQJpcBJ == null)
		{
			return;
		}
		try
		{
			List<string> list = (from f in ComboFilters
				where f.IsSelected
				select f.Name).ToList();
			if (list.Count != 0)
			{
				List<string> list2 = K2vmiQJpcBJ.uPMmCQyrbYc();
				if (list2.Count == 0)
				{
					list2 = K2vmiQJpcBJ.nxlmC62cXBQ();
				}
				if (list2.Count == 0)
				{
					StatusText = "Khong tim thay cot nao trong ETABS.";
					return;
				}
				List<FrameSectionAssignment> list3 = K2vmiQJpcBJ.bxdmCr4MIJI(list2);
				FrameAssignments.Clear();
				foreach (FrameSectionAssignment item5 in list3)
				{
					FrameAssignments.Add(item5);
				}
				List<string> list_ = list3.Select((FrameSectionAssignment a) => a.AnalysisSect).Distinct().ToList();
				List<CircularFrameSection> list4 = K2vmiQJpcBJ.X9ZmCXQ1ZiG(list_);
				CircularFrameSections.Clear();
				foreach (CircularFrameSection item6 in list4)
				{
					CircularFrameSections.Add(item6);
				}
				RxNmiqpOije.Clear();
				Dictionary<string, double> dictionary = list4.ToDictionary((CircularFrameSection s) => s.Name, (CircularFrameSection s) => s.Diameter);
				foreach (FrameSectionAssignment item7 in list3)
				{
					if (dictionary.TryGetValue(item7.AnalysisSect, out var value))
					{
						RxNmiqpOije[item7.UniqueName] = value;
					}
				}
				List<string> list5 = RxNmiqpOije.Keys.ToList();
				if (list5.Count != 0)
				{
					List<string> list6 = new List<string>(list);
					if (!string.IsNullOrEmpty(LongTermCombo1) && LongTermCombo1 != "<Không chọn>" && !list6.Contains(LongTermCombo1))
					{
						list6.Add(LongTermCombo1);
					}
					if (!string.IsNullOrEmpty(LongTermCombo2) && LongTermCombo2 != "<Không chọn>" && !list6.Contains(LongTermCombo2))
					{
						list6.Add(LongTermCombo2);
					}
					List<EtabsColumnForce> list7 = K2vmiQJpcBJ.TclmC2Uemgl(list5, list6);
					urWmirB5riH = list7;
					ColumnFilters.Clear();
					foreach (string item8 in (from l in urWmirB5riH.Select((EtabsColumnForce f) => f.Label).Distinct()
						orderby l
						select l).ToList())
					{
						ColumnFilters.Add(new FilterOptionItem
						{
							Name = item8,
							IsSelected = true
						});
					}
					nhpmCEmUSk7(null);
					try
					{
						(List<double>, List<string>, List<double>, List<string>) tuple = K2vmiQJpcBJ.BYFmCIV5uWd();
						List<double> item = tuple.Item1;
						List<string> item2 = tuple.Item2;
						List<double> item3 = tuple.Item3;
						List<string> item4 = tuple.Item4;
						kbwme3n9Rus = item;
						zFfmePl0TJs = item2;
						mDjmeZriaPY = item3;
						vNlmeRMjSuI = item4;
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
					if (kbwme3n9Rus != null)
					{
						for (int num = 0; num < kbwme3n9Rus.Count; num++)
						{
							string name = ((zFfmePl0TJs == null || num >= zFfmePl0TJs.Count) ? (num + 1).ToString() : zFfmePl0TJs[num]);
							AxisXButtons.Add(new ColumnGridLine
							{
								Name = name,
								Direction = "X",
								Coordinate = kbwme3n9Rus[num]
							});
						}
					}
					if (mDjmeZriaPY != null)
					{
						for (int num2 = 0; num2 < mDjmeZriaPY.Count; num2++)
						{
							string name2 = ((vNlmeRMjSuI != null && num2 < vNlmeRMjSuI.Count) ? vNlmeRMjSuI[num2] : ((char)(65 + num2)).ToString());
							AxisYButtons.Add(new ColumnGridLine
							{
								Name = name2,
								Direction = "Y",
								Coordinate = mDjmeZriaPY[num2]
							});
						}
					}
					StatusText = $"Doc thanh cong {urWmirB5riH.Count} dong noi luc tu {list5.Count} cot tron, {list.Count} combos.";
					JkrmimMv6xl("ForceLineCount");
					JkrmimMv6xl("ComboCount");
				}
				else
				{
					StatusText = "Cac cot duoc chon KHONG co tiet dien hinh tron (Concrete Circle).";
				}
			}
			else
			{
				StatusText = "Hay chon it nhat 1 Load Combo.";
			}
		}
		catch (Exception ex)
		{
			StatusText = "Loi doc noi luc: " + ex.Message;
		}
	}

	private void nhpmCEmUSk7(object object_1)
	{
		HashSet<string> V5OvnH1YEZJ = (from f in ComboFilters
			where f.IsSelected
			select f.Name).ToHashSet();
		HashSet<string> tQEvnUXRQE8 = (from f in StoryFilters
			where f.IsSelected
			select f.Name).ToHashSet();
		HashSet<string> SUYvnLx7CaO = (from f in ColumnFilters
			where f.IsSelected
			select f.Name).ToHashSet();
		List<EtabsColumnForce> list = urWmirB5riH.Where((EtabsColumnForce f) => V5OvnH1YEZJ.Contains(f.Combo) && tQEvnUXRQE8.Contains(f.Story) && SUYvnLx7CaO.Contains(f.Label)).ToList();
		ColumnForces.Clear();
		foreach (EtabsColumnForce item in list)
		{
			ColumnForces.Add(item);
		}
	}

	private void Rs2mC4cqs2N(object object_1)
	{
		try
		{
			CircularColumnSection kF7UJXmUKJ5y05X24ZWX_ = fm0miVTpbEC();
			List<InteractionCurvePoint> list = CircularColumnCalculator.GjymUfLLiu3(kF7UJXmUKJ5y05X24ZWX_);
			(double, double, double, double, double, double) tuple = CircularColumnCalculator.eVMmUWDl6E3(kF7UJXmUKJ5y05X24ZWX_, list);
			N0_kN = Math.Round(tuple.Item1, 1);
			Nt_kN = Math.Round(tuple.Item2, 1);
			M0_kNm = Math.Round(tuple.Item3, 2);
			Nb_kN = Math.Round(tuple.Item4, 1);
			Mb_kNm = Math.Round(tuple.Item5, 2);
			XiR = Math.Round(tuple.Item6, 4);
			JkrmimMv6xl("N0_kN");
			JkrmimMv6xl("Nt_kN");
			JkrmimMv6xl("M0_kNm");
			JkrmimMv6xl("Nb_kN");
			JkrmimMv6xl("Mb_kNm");
			JkrmimMv6xl("XiR");
			DiagramPoints = list;
			List<EtabsColumnForce> source = ColumnForces.ToList();
			if (UK2miFhcmEJ != null)
			{
				foreach (CircularColumnCheckItem item in UK2miFhcmEJ)
				{
					item.PropertyChanged -= fRnmiCsRAWU;
				}
			}
			UK2miFhcmEJ.Clear();
			foreach (IGrouping<string, EtabsColumnForce> item2 in (from f in source
				group f by f.UniqueName).ToList())
			{
				string q2GvnCoqsy3 = item2.Key;
				string label = item2.First().Label;
				string story = item2.First().Story;
				double x = item2.First().X;
				double y = item2.First().Y;
				double zBase = item2.First().ZBase;
				double num = Diameter;
				if (RxNmiqpOije.TryGetValue(q2GvnCoqsy3, out var value) && value > 0.0)
				{
					num = value;
				}
				double num2 = ColumnHeight;
				if (YnjmiOlgRnq.TryGetValue(story, out var value2) && value2 > 10.0)
				{
					num2 = value2;
				}
				string sectionDisplay = $"D{num:F0}";
				CircularColumnSection circularColumnSection2 = fm0miVTpbEC();
				circularColumnSection2.D = num;
				double num3 = Math.Max(circularColumnSection2.Rs_circle, 0.0) / 1000.0;
				bool flag = (!string.IsNullOrEmpty(LongTermCombo1) && LongTermCombo1 != "<Không chọn>") || (!string.IsNullOrEmpty(LongTermCombo2) && LongTermCombo2 != "<Không chọn>");
				List<CircularColumnComboForce> list2 = new List<CircularColumnComboForce>();
				foreach (EtabsColumnForce iMbvnMme6EG in item2)
				{
					double num4 = 0.0;
					double num5 = 0.0;
					double num6 = 0.0;
					if (!string.IsNullOrEmpty(LongTermCombo1) && LongTermCombo1 != "<Không chọn>")
					{
						EtabsColumnForce etabsColumnForce = urWmirB5riH.FirstOrDefault((EtabsColumnForce etabsColumnForce3) => etabsColumnForce3.UniqueName == q2GvnCoqsy3 && !(Math.Abs(etabsColumnForce3.Station - iMbvnMme6EG.Station) >= 1E-06) && etabsColumnForce3.Combo == LongTermCombo1);
						if (etabsColumnForce != null)
						{
							num4 += Math.Abs(etabsColumnForce.M3);
							num5 += Math.Abs(etabsColumnForce.M2);
							num6 += Math.Abs(etabsColumnForce.P);
						}
					}
					if (!string.IsNullOrEmpty(LongTermCombo2) && LongTermCombo2 != "<Không chọn>")
					{
						EtabsColumnForce etabsColumnForce2 = urWmirB5riH.FirstOrDefault((EtabsColumnForce etabsColumnForce3) => etabsColumnForce3.UniqueName == q2GvnCoqsy3 && !(Math.Abs(etabsColumnForce3.Station - iMbvnMme6EG.Station) >= 1E-06) && etabsColumnForce3.Combo == LongTermCombo2);
						if (etabsColumnForce2 != null)
						{
							num4 += Math.Abs(etabsColumnForce2.M3);
							num5 += Math.Abs(etabsColumnForce2.M2);
							num6 += Math.Abs(etabsColumnForce2.P);
						}
					}
					double ratio_ML;
					if (flag)
					{
						double num7 = Math.Abs(iMbvnMme6EG.P);
						double num8 = Math.Abs(iMbvnMme6EG.M3) + num7 * num3;
						double num9 = Math.Abs(iMbvnMme6EG.M2) + num7 * num3;
						double num10 = num4 + num6 * num3;
						double num11 = num5 + num6 * num3;
						double num12 = ((num8 <= 1E-06) ? 1.0 : (num10 / num8));
						double num13 = ((num9 <= 1E-06) ? 1.0 : (num11 / num9));
						if (!(num12 <= 1.0))
						{
							num12 = 1.0;
						}
						if (!(num13 <= 1.0))
						{
							num13 = 1.0;
						}
						ratio_ML = Math.Max(num12, num13);
					}
					else
					{
						ratio_ML = 1.0;
					}
					list2.Add(new CircularColumnComboForce
					{
						Combo = iMbvnMme6EG.Combo,
						Station = iMbvnMme6EG.Station,
						P_kN = iMbvnMme6EG.P,
						V2_kN = iMbvnMme6EG.V2,
						V3_kN = iMbvnMme6EG.V3,
						M22_kNm = iMbvnMme6EG.M2,
						M33_kNm = iMbvnMme6EG.M3,
						Ratio_ML = ratio_ML
					});
				}
				CircularColumnSection circularColumnSection3 = fm0miVTpbEC();
				circularColumnSection3.D = num;
				circularColumnSection3.ColumnHeight = num2;
				if (T0AmiYkGjwM.TryGetValue(q2GvnCoqsy3, out var value3))
				{
					(circularColumnSection3.BarCount, circularColumnSection3.BarDiameter) = value3;
				}
				else
				{
					List<int> list_ = cNZmCo0iLwj();
					CircularColumnCalculator.YmvmU8CoQ8s(circularColumnSection3, list2, FsThreshold, list_, MaxSteelRatioLimit);
				}
				List<InteractionCurvePoint> list_2 = CircularColumnCalculator.GjymUfLLiu3(circularColumnSection3);
				foreach (CircularColumnComboForce item3 in list2)
				{
					CircularColumnCheckItem circularColumnCheckItem2 = CircularColumnCalculator.JPGmUyfGsGf(circularColumnSection3, item3, list_2);
					circularColumnCheckItem2.Story = story;
					circularColumnCheckItem2.Label = label;
					circularColumnCheckItem2.UniqueName = q2GvnCoqsy3;
					circularColumnCheckItem2.SectionDisplay = sectionDisplay;
					circularColumnCheckItem2.HeightDisplay = num2;
					circularColumnCheckItem2.X = x;
					circularColumnCheckItem2.Y = y;
					circularColumnCheckItem2.ZBase = zBase;
					circularColumnCheckItem2.MaxSteelRatioLimit = MaxSteelRatioLimit;
					circularColumnCheckItem2.PropertyChanged += fRnmiCsRAWU;
					UK2miFhcmEJ.Add(circularColumnCheckItem2);
				}
			}
			VDMme1x1Zo3.Clear();
			foreach (string item4 in from s in UK2miFhcmEJ.Select((CircularColumnCheckItem r) => r.Story).Distinct()
				orderby s
				select s)
			{
				FilterOptionItem filterOptionItem = new FilterOptionItem
				{
					Name = item4,
					IsSelected = true
				};
				filterOptionItem.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					if (e.PropertyName == "IsSelected")
					{
						yKEminHQVyk();
					}
				};
				VDMme1x1Zo3.Add(filterOptionItem);
			}
			JkrmimMv6xl("ResultStories");
			OiXme7veW75.Clear();
			foreach (string item5 in from l in UK2miFhcmEJ.Select((CircularColumnCheckItem r) => r.Label).Distinct()
				orderby l
				select l)
			{
				FilterOptionItem filterOptionItem2 = new FilterOptionItem
				{
					Name = item5,
					IsSelected = true
				};
				filterOptionItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					if (e.PropertyName == "IsSelected")
					{
						yKEminHQVyk();
					}
				};
				OiXme7veW75.Add(filterOptionItem2);
			}
			JkrmimMv6xl("ResultLabels");
			yKEminHQVyk();
			PassCount = Enumerable.Count(UK2miFhcmEJ, (CircularColumnCheckItem r) => r.IsPass);
			FailCount = Enumerable.Count(UK2miFhcmEJ, (CircularColumnCheckItem r) => !r.IsPass);
			if (UK2miFhcmEJ.Count > 0)
			{
				CircularColumnCheckItem circularColumnCheckItem3 = UK2miFhcmEJ.OrderBy((CircularColumnCheckItem r) => r.FS).First();
				FsMin = circularColumnCheckItem3.FS;
				FsMinCombo = circularColumnCheckItem3.Label + "/" + circularColumnCheckItem3.Combo;
			}
			YJOmisiLMPq();
			if (!string.IsNullOrEmpty(SelectedColumnLabel))
			{
				O9PmiU4FiRi(SelectedColumnLabel);
			}
			if (!string.IsNullOrEmpty(Selected3DColumnLabel))
			{
				BlpmiL2wPxn(Selected3DColumnLabel);
			}
			StatusText = $"Tinh toan xong. {PassCount} dat, {FailCount} khong dat. FS_min = {FsMin:F3}";
		}
		catch (Exception ex)
		{
			StatusText = "Loi tinh toan: " + ex.Message;
		}
	}

	private List<int> cNZmCo0iLwj()
	{
		return (from f in DiameterFilters
			where f.IsSelected
			select int.Parse(f.Name.Replace("d", "")) into d
			orderby d
			select d).ToList();
	}

	private void pxXmCkxVcur(object object_1)
	{
		try
		{
			if (UK2miFhcmEJ.Count == 0)
			{
				StatusText = "Hay doc noi luc va bam F5 truoc.";
				return;
			}
			List<int> list_ = cNZmCo0iLwj();
			List<IGrouping<string, EtabsColumnForce>> list = (from f in ColumnForces
				group f by f.UniqueName).ToList();
			int num = 0;
			foreach (IGrouping<string, EtabsColumnForce> item in list)
			{
				string key = item.Key;
				if (!T0AmiYkGjwM.ContainsKey(key))
				{
					CircularColumnSection circularColumnSection2 = fm0miVTpbEC();
					if (RxNmiqpOije.TryGetValue(key, out var value) && value > 0.0)
					{
						circularColumnSection2.D = value;
					}
					string story = item.First().Story;
					if (YnjmiOlgRnq.TryGetValue(story, out var value2) && value2 > 10.0)
					{
						circularColumnSection2.ColumnHeight = value2;
					}
					List<CircularColumnComboForce> list_2 = item.Select((EtabsColumnForce f) => new CircularColumnComboForce
					{
						Combo = f.Combo,
						Station = f.Station,
						P_kN = f.P,
						V2_kN = f.V2,
						V3_kN = f.V3,
						M22_kNm = f.M2,
						M33_kNm = f.M3,
						Ratio_ML = 1.0
					}).ToList();
					CircularColumnCalculator.YmvmU8CoQ8s(circularColumnSection2, list_2, SdLmiucFa0p, list_);
					T0AmiYkGjwM[key] = (circularColumnSection2.BarCount, circularColumnSection2.BarDiameter);
					num++;
				}
			}
			JkrmimMv6xl("HasManualOverrides");
			Rs2mC4cqs2N(null);
			StatusText = $"De xuat xong cho {num} cot. FS threshold = {SdLmiucFa0p:F2}";
		}
		catch (Exception ex)
		{
			StatusText = "Loi de xuat: " + ex.Message;
		}
	}

	private void ujhmCAIjUKI(object object_1)
	{
		try
		{
			foreach (CircularColumnCheckItem checkResult in CheckResults)
			{
				string uniqueName = checkResult.UniqueName;
				if (checkResult.BarCount > 0 && checkResult.BarDiameter > 0.0)
				{
					T0AmiYkGjwM[uniqueName] = (checkResult.BarCount, checkResult.BarDiameter);
				}
			}
			JkrmimMv6xl("HasManualOverrides");
			Rs2mC4cqs2N(null);
			StatusText = $"Cap nhat thep tu DataGrid thanh cong. {T0AmiYkGjwM.Count} cot da khoa.";
		}
		catch (Exception ex)
		{
			StatusText = "Loi cap nhat: " + ex.Message;
		}
	}

	private void KJamCFO6cI8(object object_1)
	{
		if (rdrmidS4Xir != null)
		{
			xAkmCppxusG(rdrmidS4Xir);
		}
		else
		{
			StatusText = "Chua chon dong nao.";
		}
	}

	private void eD7mCY8ryI0(object object_1)
	{
		try
		{
			if (aZHml0FH8cl || rdrmidS4Xir == null || UK2miFhcmEJ.Count == 0 || urWmirB5riH == null)
			{
				return;
			}
			CircularColumnCheckItem circularColumnCheckItem2 = rdrmidS4Xir;
			string ppLvnj3yCXN = circularColumnCheckItem2.UniqueName;
			T0AmiYkGjwM[ppLvnj3yCXN] = (BarCount, BarDiameter);
			double d = Diameter;
			if (RxNmiqpOije.TryGetValue(ppLvnj3yCXN, out var value) && !(value <= 0.0))
			{
				d = value;
			}
			CircularColumnSection circularColumnSection2 = fm0miVTpbEC();
			circularColumnSection2.D = d;
			List<InteractionCurvePoint> list = CircularColumnCalculator.GjymUfLLiu3(circularColumnSection2);
			List<CircularColumnCheckItem> list2 = UK2miFhcmEJ.Where((CircularColumnCheckItem r) => r.UniqueName == ppLvnj3yCXN).ToList();
			List<CircularColumnComboForce> source = (from f in urWmirB5riH
				where f.UniqueName == ppLvnj3yCXN
				select new CircularColumnComboForce
				{
					Combo = f.Combo,
					Station = f.Station,
					P_kN = f.P,
					V2_kN = f.V2,
					V3_kN = f.V3,
					M22_kNm = f.M2,
					M33_kNm = f.M3
				}).ToList();
			foreach (CircularColumnCheckItem H8bvncY2iuO in list2)
			{
				CircularColumnComboForce circularColumnComboForce = source.FirstOrDefault((CircularColumnComboForce l) => l.Combo == H8bvncY2iuO.Combo && Math.Abs(l.Station - H8bvncY2iuO.Station) < 0.01);
				if (circularColumnComboForce != null)
				{
					CircularColumnCheckItem circularColumnCheckItem3 = CircularColumnCalculator.JPGmUyfGsGf(circularColumnSection2, circularColumnComboForce, list);
					H8bvncY2iuO.Nz = circularColumnCheckItem3.Nz;
					H8bvncY2iuO.Mx_star = circularColumnCheckItem3.Mx_star;
					H8bvncY2iuO.My_star = circularColumnCheckItem3.My_star;
					H8bvncY2iuO.Mxy_star = circularColumnCheckItem3.Mxy_star;
					H8bvncY2iuO.E1x = circularColumnCheckItem3.E1x;
					H8bvncY2iuO.E1y = circularColumnCheckItem3.E1y;
					H8bvncY2iuO.Eax = circularColumnCheckItem3.Eax;
					H8bvncY2iuO.Eay = circularColumnCheckItem3.Eay;
					H8bvncY2iuO.E0x = circularColumnCheckItem3.E0x;
					H8bvncY2iuO.E0y = circularColumnCheckItem3.E0y;
					H8bvncY2iuO.LambdaX = circularColumnCheckItem3.LambdaX;
					H8bvncY2iuO.LambdaY = circularColumnCheckItem3.LambdaY;
					H8bvncY2iuO.Kbx = circularColumnCheckItem3.Kbx;
					H8bvncY2iuO.Kby = circularColumnCheckItem3.Kby;
					H8bvncY2iuO.NcrX = circularColumnCheckItem3.NcrX;
					H8bvncY2iuO.NcrY = circularColumnCheckItem3.NcrY;
					H8bvncY2iuO.D_stiffness_X = circularColumnCheckItem3.D_stiffness_X;
					H8bvncY2iuO.D_stiffness_Y = circularColumnCheckItem3.D_stiffness_Y;
					H8bvncY2iuO.EtaX = circularColumnCheckItem3.EtaX;
					H8bvncY2iuO.EtaY = circularColumnCheckItem3.EtaY;
					H8bvncY2iuO.FS = circularColumnCheckItem3.FS;
					H8bvncY2iuO.SteelRatio = circularColumnSection2.SteelRatio;
					H8bvncY2iuO.BarCount = circularColumnSection2.BarCount;
					H8bvncY2iuO.BarDiameter = circularColumnSection2.BarDiameter;
					H8bvncY2iuO.MaxSteelRatioLimit = MaxSteelRatioLimit;
					H8bvncY2iuO.RebarDisplay = $"{circularColumnSection2.BarCount}d{circularColumnSection2.BarDiameter:F0}";
				}
			}
			JkrmimMv6xl("CheckResults");
			PassCount = Enumerable.Count(CheckResults, (CircularColumnCheckItem r) => r.IsPass);
			FailCount = Enumerable.Count(CheckResults, (CircularColumnCheckItem r) => !r.IsPass);
			if (CheckResults.Count > 0)
			{
				CircularColumnCheckItem circularColumnCheckItem4 = CheckResults.OrderBy((CircularColumnCheckItem x) => x.FS).First();
				FsMin = circularColumnCheckItem4.FS;
				FsMinCombo = circularColumnCheckItem4.Combo;
			}
			(double, double, double, double, double, double) tuple = CircularColumnCalculator.eVMmUWDl6E3(circularColumnSection2, list);
			N0_kN = Math.Round(tuple.Item1, 1);
			Nt_kN = Math.Round(tuple.Item2, 1);
			M0_kNm = Math.Round(tuple.Item3, 2);
			Nb_kN = Math.Round(tuple.Item4, 1);
			Mb_kNm = Math.Round(tuple.Item5, 2);
			XiR = Math.Round(tuple.Item6, 4);
			JkrmimMv6xl("N0_kN");
			JkrmimMv6xl("Nt_kN");
			JkrmimMv6xl("M0_kNm");
			JkrmimMv6xl("Nb_kN");
			JkrmimMv6xl("Mb_kNm");
			JkrmimMv6xl("XiR");
			DiagramPoints = list;
			CurrentGroupInfo = $"{circularColumnCheckItem2.Label} @ {circularColumnCheckItem2.Story} ({circularColumnCheckItem2.SectionDisplay}, H={circularColumnSection2.ColumnHeight:F0})";
			JkrmimMv6xl("SummaryLine");
		}
		catch (Exception ex)
		{
			StatusText = "Loi cap nhat cot: " + ex.Message;
		}
	}

	private void J2AmCd10rPX(object object_1)
	{
		if (CheckResults.Count != 0)
		{
			CircularColumnCheckItem circularColumnCheckItem2 = CheckResults.OrderBy((CircularColumnCheckItem r) => r.FS).First();
			xAkmCppxusG(circularColumnCheckItem2);
			CurrentGroupInfo = $"Worst: {circularColumnCheckItem2.Label} @ {circularColumnCheckItem2.Story} (FS={circularColumnCheckItem2.FS:F2})";
			StatusText = $"Bieu do worst case: {circularColumnCheckItem2.Label} @ {circularColumnCheckItem2.Story}, FS={circularColumnCheckItem2.FS:F2}";
		}
		else
		{
			StatusText = "Chua co ket qua. Nhan Tinh Toan truoc.";
		}
	}

	private void xAkmCppxusG(CircularColumnCheckItem circularColumnCheckItem_3)
	{
		aZHml0FH8cl = true;
		try
		{
			if (!string.IsNullOrEmpty(circularColumnCheckItem_3.SectionDisplay) && double.TryParse(circularColumnCheckItem_3.SectionDisplay.Replace("D", "").Replace("d", ""), out var result) && !(result <= 0.0))
			{
				Diameter = result;
			}
			if (!(circularColumnCheckItem_3.HeightDisplay <= 0.0))
			{
				ColumnHeight = circularColumnCheckItem_3.HeightDisplay;
			}
			if (!(circularColumnCheckItem_3.BarDiameter <= 0.0))
			{
				BarDiameter = circularColumnCheckItem_3.BarDiameter;
			}
			if (circularColumnCheckItem_3.BarCount > 0)
			{
				BarCount = circularColumnCheckItem_3.BarCount;
			}
			CurrentGroupInfo = $"{circularColumnCheckItem_3.Label} @ {circularColumnCheckItem_3.Story} ({circularColumnCheckItem_3.SectionDisplay}, H={circularColumnCheckItem_3.HeightDisplay:F0})";
			JkrmimMv6xl("SummaryLine");
			CircularColumnSection kF7UJXmUKJ5y05X24ZWX_ = fm0miVTpbEC();
			List<InteractionCurvePoint> list = CircularColumnCalculator.GjymUfLLiu3(kF7UJXmUKJ5y05X24ZWX_);
			(double, double, double, double, double, double) tuple = CircularColumnCalculator.eVMmUWDl6E3(kF7UJXmUKJ5y05X24ZWX_, list);
			N0_kN = Math.Round(tuple.Item1, 1);
			Nt_kN = Math.Round(tuple.Item2, 1);
			M0_kNm = Math.Round(tuple.Item3, 2);
			Nb_kN = Math.Round(tuple.Item4, 1);
			Mb_kNm = Math.Round(tuple.Item5, 2);
			XiR = Math.Round(tuple.Item6, 4);
			JkrmimMv6xl("N0_kN");
			JkrmimMv6xl("Nt_kN");
			JkrmimMv6xl("M0_kNm");
			JkrmimMv6xl("Nb_kN");
			JkrmimMv6xl("Mb_kNm");
			JkrmimMv6xl("XiR");
			DiagramPoints = list;
			HasDetailedResult = true;
			StatusText = "Bieu do: " + circularColumnCheckItem_3.Label + " @ " + circularColumnCheckItem_3.Story;
		}
		finally
		{
			aZHml0FH8cl = false;
		}
	}

	private void LpAmCtaXSeK(object object_1)
	{
		try
		{
			if (UK2miFhcmEJ.Count != 0)
			{
				using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
				{
					folderBrowserDialog.Description = "Chọn thư mục lưu file Excel";
					folderBrowserDialog.ShowNewFolderButton = true;
					if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
					{
						StatusText = "Đang xuất dữ liệu...";
						CircularColumnExcelExporter.x92mCu8Zygv(folderBrowserDialog.SelectedPath, UK2miFhcmEJ.ToList(), fm0miVTpbEC(), (string string_10) =>
						{
							((DispatcherObject)System.Windows.Application.Current).Dispatcher.Invoke((Action)(() =>
							{
								StatusText = string_10;
							}));
						});
						StatusText = "Xuất Excel thành công vào thư mục: " + folderBrowserDialog.SelectedPath;
						Process.Start("explorer.exe", folderBrowserDialog.SelectedPath);
					}
					return;
				}
			}
			StatusText = "Khong co du lieu de xuat.";
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi xuất Excel: " + ex.Message;
		}
	}

	private void eGZmCz1LQAf(object object_1)
	{
		try
		{
			if (UK2miFhcmEJ.Count == 0)
			{
				StatusText = "Khong co du lieu de xuat.";
				return;
			}
			using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			folderBrowserDialog.Description = "Chọn thư mục lưu file HTML";
			folderBrowserDialog.ShowNewFolderButton = true;
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				CircularColumnHtmlReportBuilder.carmU76qPRq(folderBrowserDialog.SelectedPath, "CotTron", fm0miVTpbEC(), UK2miFhcmEJ.ToList());
				StatusText = "Xuất HTML thành công vào thư mục: " + folderBrowserDialog.SelectedPath;
			}
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi xuất HTML: " + ex.Message;
		}
	}

	private CircularColumnSection fm0miVTpbEC()
	{
		return new CircularColumnSection
		{
			D = Diameter,
			Cover = Cover,
			BarDiameter = BarDiameter,
			BarCount = BarCount,
			ColumnHeight = ColumnHeight,
			Psi = Psi,
			ConcreteGrade = ConcreteGrade,
			RebarGrade = RebarGrade,
			GammaB = GammaB,
			UseCustomPhiL = UseCustomPhiL,
			CustomPhiLValue = CustomPhiLValue,
			SeismicMinRatio = SeismicMinRatio
		};
	}

	private void yKEminHQVyk()
	{
		CheckResults.Clear();
		IEnumerable<CircularColumnCheckItem> source = UK2miFhcmEJ;
		HashSet<string> miRvnJyYkap = (from f in VDMme1x1Zo3
			where f.IsSelected
			select f.Name).ToHashSet();
		HashSet<string> IvCvnDqN1Xm = (from f in OiXme7veW75
			where f.IsSelected
			select f.Name).ToHashSet();
		if (miRvnJyYkap.Count > 0)
		{
			source = source.Where((CircularColumnCheckItem r) => miRvnJyYkap.Contains(r.Story));
		}
		if (IvCvnDqN1Xm.Count > 0)
		{
			source = source.Where((CircularColumnCheckItem r) => IvCvnDqN1Xm.Contains(r.Label));
		}
		if (ShowWorstOnly)
		{
			source = from r in source
				group r by r.UniqueName into g
				select g.OrderBy((CircularColumnCheckItem r) => r.FS).First();
		}
		if (ShowFailedFsOnly)
		{
			source = source.Where((CircularColumnCheckItem r) => !r.IsPass);
		}
		if (ShowOverSteelRatioOnly)
		{
			source = source.Where((CircularColumnCheckItem r) => r.IsOverSteelRatio);
		}
		foreach (CircularColumnCheckItem item in source.OrderBy((CircularColumnCheckItem r) => r.LabelSortValue))
		{
			CheckResults.Add(item);
		}
	}

	private void YJOmisiLMPq()
	{
		string NA8vnBXbphg = cTomenKrmIc;
		if (NA8vnBXbphg == "<Tất cả>")
		{
			NA8vnBXbphg = PlanStories.FirstOrDefault((string s) => s != "<Tất cả>");
		}
		if (string.IsNullOrEmpty(NA8vnBXbphg) || UK2miFhcmEJ.Count == 0)
		{
			return;
		}
		List<CircularColumnPlanItem> planColumnItems = (from r in UK2miFhcmEJ
			where r.Story == NA8vnBXbphg
			group r by r.UniqueName).Select((IGrouping<string, CircularColumnCheckItem> g) =>
		{
			CircularColumnCheckItem circularColumnCheckItem2 = g.OrderBy((CircularColumnCheckItem r) => r.FS).First();
			double d = Diameter;
			if (RxNmiqpOije.TryGetValue(circularColumnCheckItem2.UniqueName, out var value) && value > 0.0)
			{
				d = value;
			}
			return new CircularColumnPlanItem
			{
				Label = circularColumnCheckItem2.Label,
				UniqueName = circularColumnCheckItem2.UniqueName,
				X = circularColumnCheckItem2.X,
				Y = circularColumnCheckItem2.Y,
				D = d,
				SectionDisplay = circularColumnCheckItem2.SectionDisplay,
				RebarDisplay = circularColumnCheckItem2.RebarDisplay,
				SteelRatio = circularColumnCheckItem2.SteelRatio,
				FS = circularColumnCheckItem2.FS,
				IsPass = circularColumnCheckItem2.IsPass,
				IsOverSteelRatio = circularColumnCheckItem2.IsOverSteelRatio
			};
		}).ToList();
		PlanColumnItems = planColumnItems;
	}

	private void tQ9miHyO9qP(ObservableCollection<FilterOptionItem> observableCollection_16, bool bool_29)
	{
		foreach (FilterOptionItem item in observableCollection_16)
		{
			item.IsSelected = bool_29;
		}
	}

	public void O9PmiU4FiRi(string string_10)
	{
		SelectedColumnStack.Clear();
		if (string.IsNullOrEmpty(string_10))
		{
			return;
		}
		CircularColumnCheckItem circularColumnCheckItem2 = UK2miFhcmEJ.FirstOrDefault((CircularColumnCheckItem r) => r.UniqueName == string_10);
		SelectedColumnLabel = ((circularColumnCheckItem2 == null) ? string_10 : circularColumnCheckItem2.Label);
		foreach (CircularColumnCheckItem item in (from r in UK2miFhcmEJ
			where r.UniqueName == string_10
			group r by r.Story into g
			select g.OrderBy((CircularColumnCheckItem r) => r.FS).First() into r
			orderby r.ZBase descending
			select r).ToList())
		{
			SelectedColumnStack.Add(item);
		}
		CircularColumnCheckItem circularColumnCheckItem3 = SelectedColumnStack.FirstOrDefault((CircularColumnCheckItem r) => r.Story == PlanViewStory);
		SelectedPlanDetailItem = circularColumnCheckItem3 ?? SelectedColumnStack.FirstOrDefault();
	}

	public void BlpmiL2wPxn(string string_10)
	{
		Selected3DColumnStack.Clear();
		if (string.IsNullOrEmpty(string_10))
		{
			return;
		}
		CircularColumnCheckItem circularColumnCheckItem2 = UK2miFhcmEJ.FirstOrDefault((CircularColumnCheckItem r) => r.UniqueName == string_10);
		Selected3DColumnLabel = ((circularColumnCheckItem2 == null) ? string_10 : circularColumnCheckItem2.Label);
		foreach (CircularColumnCheckItem item in (from r in UK2miFhcmEJ
			where r.UniqueName == string_10
			group r by r.Story into g
			select g.OrderBy((CircularColumnCheckItem r) => r.FS).First() into r
			orderby r.ZBase descending
			select r).ToList())
		{
			Selected3DColumnStack.Add(item);
		}
		if (Selected3DColumn == null)
		{
			Selected3DPlanDetailItem = Selected3DColumnStack.FirstOrDefault();
			return;
		}
		CircularColumnCheckItem circularColumnCheckItem3 = Selected3DColumnStack.FirstOrDefault((CircularColumnCheckItem item) => item.Story == Selected3DColumn.Story);
		if (circularColumnCheckItem3 != null)
		{
			AsSme0qRse1 = circularColumnCheckItem3;
			VhFmefKOrav = circularColumnCheckItem3;
			JkrmimMv6xl("Selected3DColumn");
			JkrmimMv6xl("Selected3DPlanDetailItem");
		}
	}

	private void fRnmiCsRAWU(object sender, PropertyChangedEventArgs e)
	{
		if (!Siyme511kWo && sender is CircularColumnCheckItem circularColumnCheckItem2 && (e.PropertyName == "BarCount" || e.PropertyName == "BarDiameter"))
		{
			kZ5miiTjWgu(circularColumnCheckItem2.UniqueName, circularColumnCheckItem2.BarCount, circularColumnCheckItem2.BarDiameter, circularColumnCheckItem2);
		}
	}

	private void kZ5miiTjWgu(string string_10, int int_3, double double_17, CircularColumnCheckItem circularColumnCheckItem_3)
	{
		try
		{
			Siyme511kWo = true;
			foreach (CircularColumnCheckItem item in UK2miFhcmEJ.Where((CircularColumnCheckItem r) => r.UniqueName == string_10).ToList())
			{
				if (item != circularColumnCheckItem_3)
				{
					item.BarCount = int_3;
					item.BarDiameter = double_17;
				}
			}
			foreach (CircularColumnCheckItem item2 in SelectedColumnStack)
			{
				if (item2.UniqueName == string_10 && item2 != circularColumnCheckItem_3)
				{
					item2.BarCount = int_3;
					item2.BarDiameter = double_17;
				}
			}
			foreach (CircularColumnCheckItem item3 in Selected3DColumnStack)
			{
				if (item3.UniqueName == string_10 && item3 != circularColumnCheckItem_3)
				{
					item3.BarCount = int_3;
					item3.BarDiameter = double_17;
				}
			}
		}
		finally
		{
			Siyme511kWo = false;
		}
	}

	private void Cppmiej9s5q(object object_1)
	{
		if (!(object_1 is CircularColumnCheckItem circularColumnCheckItem2))
		{
			return;
		}
		int num = 0;
		foreach (CircularColumnCheckItem item in SelectedColumnStack)
		{
			if (item != circularColumnCheckItem2)
			{
				item.BarCount = circularColumnCheckItem2.BarCount;
				num++;
			}
		}
		if (num > 0)
		{
			ujhmCAIjUKI(null);
		}
	}

	private void zsSmildJKDe(object object_1)
	{
		if (!(object_1 is CircularColumnCheckItem circularColumnCheckItem2))
		{
			return;
		}
		int num = 0;
		foreach (CircularColumnCheckItem item in SelectedColumnStack)
		{
			if (item != circularColumnCheckItem2)
			{
				item.BarDiameter = circularColumnCheckItem2.BarDiameter;
				num++;
			}
		}
		if (num > 0)
		{
			ujhmCAIjUKI(null);
		}
	}

	private void SW0miMYkpk3(object object_1)
	{
		if (!(object_1 is CircularColumnCheckItem circularColumnCheckItem2))
		{
			return;
		}
		int num = 0;
		foreach (CircularColumnCheckItem item in Selected3DColumnStack)
		{
			if (item != circularColumnCheckItem2)
			{
				item.BarCount = circularColumnCheckItem2.BarCount;
				num++;
			}
		}
		if (num > 0)
		{
			ujhmCAIjUKI(null);
		}
	}

	private void J0rmi9pMbFw(object object_1)
	{
		if (!(object_1 is CircularColumnCheckItem circularColumnCheckItem2))
		{
			return;
		}
		int num = 0;
		foreach (CircularColumnCheckItem item in Selected3DColumnStack)
		{
			if (item != circularColumnCheckItem2)
			{
				item.BarDiameter = circularColumnCheckItem2.BarDiameter;
				num++;
			}
		}
		if (num > 0)
		{
			ujhmCAIjUKI(null);
		}
	}

	private void Y9PmixJH150(object object_1)
	{
		if (object_1 is ColumnGridLine columnGridLine2)
		{
			Active3DGridName = columnGridLine2.Name;
			Active3DGridDir = columnGridLine2.Direction;
			Active3DGridCoord = columnGridLine2.Coordinate;
		}
	}

	protected void JkrmimMv6xl([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	static TinhCotTronViewModel()
	{
		dsomezrj3I4 = new double[8] { 14.0, 16.0, 18.0, 20.0, 22.0, 25.0, 28.0, 32.0 };
	}

	[CompilerGenerated]
	private bool m9nmij9aSqT(object object_1)
	{
		return y5cmi6biACv;
	}

	[CompilerGenerated]
	private void K0EmiN54xLj(object object_1)
	{
		tQ9miHyO9qP(ComboFilters, bool_29: true);
	}

	[CompilerGenerated]
	private void bXRmiccHl6o(object object_1)
	{
		tQ9miHyO9qP(ComboFilters, bool_29: false);
	}

	[CompilerGenerated]
	private void iUUmiThDDwt(object object_1)
	{
		tQ9miHyO9qP(StoryFilters, bool_29: true);
	}

	[CompilerGenerated]
	private void FPNmi3Ry0Dh(object object_1)
	{
		tQ9miHyO9qP(StoryFilters, bool_29: false);
	}

	[CompilerGenerated]
	private void dJFmiZOyv53(object object_1)
	{
		tQ9miHyO9qP(ColumnFilters, bool_29: true);
	}

	[CompilerGenerated]
	private void eDDmiPTrUyd(object object_1)
	{
		tQ9miHyO9qP(ColumnFilters, bool_29: false);
	}

	[CompilerGenerated]
	private void AeJmiR9cOBU(object object_1)
	{
		T0AmiYkGjwM.Clear();
		JkrmimMv6xl("HasManualOverrides");
		StatusText = "Da xoa toan bo khoa thep chinh tay. Hay bam F5 de tu dong de xuat lai.";
	}

	[CompilerGenerated]
	private void cKQmiJLhkTW(object object_1)
	{
		tQ9miHyO9qP(VDMme1x1Zo3, bool_29: true);
		yKEminHQVyk();
	}

	[CompilerGenerated]
	private void ECCmiDOGmf1(object object_1)
	{
		tQ9miHyO9qP(VDMme1x1Zo3, bool_29: false);
		yKEminHQVyk();
	}

	[CompilerGenerated]
	private void EyXmibnbDyq(object object_1)
	{
		tQ9miHyO9qP(OiXme7veW75, bool_29: true);
		yKEminHQVyk();
	}

	[CompilerGenerated]
	private void En6mivjhfcc(object object_1)
	{
		tQ9miHyO9qP(OiXme7veW75, bool_29: false);
		yKEminHQVyk();
	}

	[CompilerGenerated]
	private void GKsmiBbdkQa(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			yKEminHQVyk();
		}
	}

	[CompilerGenerated]
	private void pebmiGGAJJu(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			yKEminHQVyk();
		}
	}

	[CompilerGenerated]
	private void raOmihAVEWE(string string_10)
	{
		((DispatcherObject)System.Windows.Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			StatusText = string_10;
		}));
	}

	internal static bool uwFfRL6R8kjmP4eFny52()
	{
		return E28wEG6RW0AyNVl4XltM == null;
	}
}
