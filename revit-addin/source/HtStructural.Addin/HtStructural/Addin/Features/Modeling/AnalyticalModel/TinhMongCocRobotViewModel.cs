using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using System.Xml.Serialization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongCocRobot;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class TinhMongCocRobotViewModel : MongCocBindableBase
{
	private readonly RobotMongCocConnector Mff9Om6aCbi;

	[CompilerGenerated]
	private readonly List<string> vNX9OjrPyF0 = new List<string> { "B20", "B25", "B30", "B35", "B40", "B45" };

	[CompilerGenerated]
	private readonly List<string> h8G9ONDCbSf = new List<string> { "CB300-V", "CB400-V", "CB500-V" };

	[CompilerGenerated]
	private readonly List<string> iY59OcaNw4O = new List<string>
	{
		"Vuông 200×200", "Vuông 250×250", "Vuông 300×300", "Vuông 350×350", "Vuông 400×400", "Vuông 450×450", "Tròn D400", "Tròn D600", "Tròn D800", "Tròn D1000",
		"Tròn D1200"
	};

	private object a7P9OT6Ga8c;

	[CompilerGenerated]
	private readonly Array vy89O3qoJNL = Enum.GetValues(typeof(PileType));

	[CompilerGenerated]
	private readonly Array N6t9OZDXatk = Enum.GetValues(typeof(SoilType));

	[CompilerGenerated]
	private readonly Array boN9OPRyGVg = Enum.GetValues(typeof(ImportanceClass));

	[CompilerGenerated]
	private readonly Array Dsv9ORFMiQT = Enum.GetValues(typeof(CapacityCalculationMethod));

	[CompilerGenerated]
	private static readonly List<string> akx9OJqGKXr;

	[CompilerGenerated]
	private readonly ObservableCollection<WindComboFilterItem> luT9ODQQv4x = new ObservableCollection<WindComboFilterItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FilterItem> Hff9ObNRFFJ = new ObservableCollection<FilterItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> eFB9Ovn9VOO = new ObservableCollection<string>();

	private object WWL9OBkn2HT;

	[CompilerGenerated]
	private readonly ObservableCollection<string> CoF9OG9Ksyp = new ObservableCollection<string>();

	private object Eyf9OhUC7Gp;

	[CompilerGenerated]
	private readonly ObservableCollection<string> WSG9Ow5ej3M = new ObservableCollection<string>();

	private object hrU9OQt1o9y;

	private object XG69O6mxQbN;

	[CompilerGenerated]
	private readonly ICommand hb19OrEVEmv;

	[CompilerGenerated]
	private readonly ObservableCollection<string> MZd9OX6JfYV = new ObservableCollection<string>();

	private readonly Dictionary<string, double> Cfd9O07XvHR = new Dictionary<string, double>();

	private object iTs9O2RB3n3;

	private object bqv9OfZoecl;

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationCheckResult> VCX9OIPu8DA = new ObservableCollection<FoundationCheckResult>();

	private object ESP9OyZP4Zo;

	private bool rn89OSjJHJk;

	[CompilerGenerated]
	private readonly ObservableCollection<PileReactionResult> d4Z9OWZum4o = new ObservableCollection<PileReactionResult>();

	[CompilerGenerated]
	private readonly ICommand zfM9O8xjKvV;

	[CompilerGenerated]
	private readonly ICommand e5E9O5MWrsx;

	[CompilerGenerated]
	private readonly ICommand TZt9OuWpCeW;

	[CompilerGenerated]
	private readonly ICommand TyL9O1Int7W;

	[CompilerGenerated]
	private readonly ICommand Ca99O7ybm6i;

	[CompilerGenerated]
	private readonly ICommand iZd9OOSCbWk;

	[CompilerGenerated]
	private readonly ICommand nHX9Oq3H49A;

	[CompilerGenerated]
	private readonly ICommand A4a9OgNIWQn;

	[CompilerGenerated]
	private readonly ICommand m049Oag0orR;

	[CompilerGenerated]
	private readonly ICommand hZy9OK3G38u;

	[CompilerGenerated]
	private readonly PileInfo oX39OE06vxy;

	[CompilerGenerated]
	private readonly DesignParameters buq9O4bL2M5;

	[CompilerGenerated]
	private readonly PileBearingCapacity TtK9OodwkpU;

	[CompilerGenerated]
	private readonly ObservableCollection<SoilLayer> r929Ok0d8yd;

	[CompilerGenerated]
	private readonly ObservableCollection<SptDataPoint> t3y9OA5EBEc;

	[CompilerGenerated]
	private readonly ObservableCollection<PileSegmentResult> PnX9OF9o5TY;

	private string cIc9OYHDxdb = "HK1";

	private double Nns9OdnVUOp;

	[CompilerGenerated]
	private readonly ICommand Vdr9OpC9gBZ;

	private bool Twd9Ot9qbHp;

	private string gwG9Ozee5x4 = "Sẵn sàng";

	[CompilerGenerated]
	private readonly ObservableCollection<EtabsColumnReaction> kbA9qVcJTLi;

	[CompilerGenerated]
	private readonly ObservableCollection<EtabsColumnReaction> br19qnKdJDR;

	[CompilerGenerated]
	private readonly ICommand bXY9qs00qJo;

	[CompilerGenerated]
	private readonly ICommand Two9qHnEqmo;

	[CompilerGenerated]
	private readonly ICommand xRM9qUtHqSR;

	[CompilerGenerated]
	private readonly ICommand Iy19qLei8gV;

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationCheckResult> oEL9qCavlPn;

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationBeamItem> ofy9qi9ltMV = new ObservableCollection<FoundationBeamItem>();

	private double FFf9qetdQf1 = 300.0;

	private double fcB9qlHWBc4 = 500.0;

	private string pgj9qMcRYWj = "300x500";

	[CompilerGenerated]
	private readonly ObservableCollection<string> qWg9q9g1qqs = new ObservableCollection<string>();

	private object YXo9qxnsLYs;

	private bool oos9qm5ERj8 = true;

	private bool uCM9qjhxl6v = true;

	private bool Vm49qNoFZ8Y = true;

	private bool QnU9qcxfN5j = true;

	private bool Y5I9qTtLi3D = true;

	private bool wQB9q36c9Lj = true;

	private bool hC69qZixo0H = true;

	private object kBl9qPAlaGU;

	private bool Js79qRrUByp = true;

	private bool m9Y9qJr5T4E;

	private bool AJB9qD1PESt;

	private bool wrB9qbKRCEB;

	private bool Erx9qv6JUHa = true;

	private bool wRQ9qB5hxEH;

	[CompilerGenerated]
	private readonly ICommand aEG9qGtGx6j;

	[CompilerGenerated]
	private readonly ICommand LEn9qhkqV3w;

	[CompilerGenerated]
	private readonly ICommand fZc9qwlrv0e;

	[CompilerGenerated]
	private readonly ICommand x0P9qQ3FrpB;

	[CompilerGenerated]
	private readonly ICommand BMx9q6K1DRS;

	[CompilerGenerated]
	private readonly ICommand VEt9qrcftL3;

	[CompilerGenerated]
	private readonly ICommand h4T9qXV24Hq;

	[CompilerGenerated]
	private readonly ICommand VUL9q0yDUuk;

	[CompilerGenerated]
	private readonly ICommand SNK9q2wGssW;

	[CompilerGenerated]
	private readonly ICommand jJF9qfOGR63;

	[CompilerGenerated]
	private readonly ICommand sZG9qIEiiN8;

	[CompilerGenerated]
	private readonly ICommand GCQ9qySvBq3;

	[CompilerGenerated]
	private List<dynamic> cj39qSOCIp5 = new List<object>();

	[CompilerGenerated]
	private List<dynamic> CTU9qWgqEIu = new List<object>();

	[CompilerGenerated]
	private List<dynamic> RXx9q82TIDE = new List<object>();

	[CompilerGenerated]
	private List<dynamic> nDH9q5evbmy = new List<object>();

	[CompilerGenerated]
	private List<dynamic> LgR9quR7n9D = new List<object>();

	[CompilerGenerated]
	private readonly ObservableCollection<PileFootingPointResult> Q3w9q1dQCLi = new ObservableCollection<PileFootingPointResult>();

	private double eRP9q701l58 = 1.0;

	private double cX39qOAsjEF = 100.0;

	private double J7T9qqokY7i;

	internal static object lqX5te6sxOKYFkCSr6pn;

	public List<string> ConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return vNX9OjrPyF0;
		}
	}

	public List<string> RebarGrades
	{
		[CompilerGenerated]
		get
		{
			return h8G9ONDCbSf;
		}
	}

	public List<string> PileSections
	{
		[CompilerGenerated]
		get
		{
			return iY59OcaNw4O;
		}
	}

	public string SelectedPileSection
	{
		get
		{
			return (string)a7P9OT6Ga8c;
		}
		set
		{
			if (LWC9A8iJWmY(ref Unsafe.As<object, string>(ref a7P9OT6Ga8c), value, "SelectedPileSection"))
			{
				xKv91drOnWc(value);
			}
		}
	}

	public Array PileTypes
	{
		[CompilerGenerated]
		get
		{
			return vy89O3qoJNL;
		}
	}

	public Array SoilTypes
	{
		[CompilerGenerated]
		get
		{
			return N6t9OZDXatk;
		}
	}

	public Array ImportanceClasses
	{
		[CompilerGenerated]
		get
		{
			return boN9OPRyGVg;
		}
	}

	public Array CalcMethods
	{
		[CompilerGenerated]
		get
		{
			return Dsv9ORFMiQT;
		}
	}

	public static List<string> SoilTypeValues
	{
		[CompilerGenerated]
		get
		{
			return akx9OJqGKXr;
		}
	}

	public ObservableCollection<WindComboFilterItem> ComboFilters
	{
		[CompilerGenerated]
		get
		{
			return luT9ODQQv4x;
		}
	}

	public ObservableCollection<FilterItem> StoryFilters
	{
		[CompilerGenerated]
		get
		{
			return Hff9ObNRFFJ;
		}
	}

	public ObservableCollection<string> RobotSpringProperties
	{
		[CompilerGenerated]
		get
		{
			return eFB9Ovn9VOO;
		}
	}

	public string SelectedSpringProperty
	{
		get
		{
			return (string)WWL9OBkn2HT;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref WWL9OBkn2HT), value, "SelectedSpringProperty");
		}
	}

	public ObservableCollection<string> RobotSlabSections
	{
		[CompilerGenerated]
		get
		{
			return CoF9OG9Ksyp;
		}
	}

	public string SelectedSlabSection
	{
		get
		{
			return (string)Eyf9OhUC7Gp;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref Eyf9OhUC7Gp), value, "SelectedSlabSection");
		}
	}

	public ObservableCollection<string> RobotConcreteMatNames
	{
		[CompilerGenerated]
		get
		{
			return WSG9Ow5ej3M;
		}
	}

	public string SelectedConcreteMat
	{
		get
		{
			return (string)hrU9OQt1o9y;
		}
		set
		{
			if (LWC9A8iJWmY(ref Unsafe.As<object, string>(ref hrU9OQt1o9y), value, "SelectedConcreteMat"))
			{
				SelectedBeamMat = value;
			}
		}
	}

	public string SelectedBeamMat
	{
		get
		{
			return (string)XG69O6mxQbN;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref XG69O6mxQbN), value, "SelectedBeamMat");
		}
	}

	public ICommand CreateSlabSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return hb19OrEVEmv;
		}
	}

	public ObservableCollection<string> RobotStoryItems
	{
		[CompilerGenerated]
		get
		{
			return MZd9OX6JfYV;
		}
	}

	public string SelectedModelStory
	{
		get
		{
			return (string)iTs9O2RB3n3;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref iTs9O2RB3n3), value, "SelectedModelStory");
		}
	}

	public string SelectedCheckStory
	{
		get
		{
			return (string)bqv9OfZoecl;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref bqv9OfZoecl), value, "SelectedCheckStory");
		}
	}

	public ObservableCollection<FoundationCheckResult> ModelFoundations
	{
		[CompilerGenerated]
		get
		{
			return VCX9OIPu8DA;
		}
	}

	public FoundationCheckResult SelectedCheckResult
	{
		get
		{
			return (FoundationCheckResult)ESP9OyZP4Zo;
		}
		set
		{
			if (ESP9OyZP4Zo != null)
			{
				((MongCocBindableBase)ESP9OyZP4Zo).PropertyChanged -= d6J91plnCLq;
			}
			if (LWC9A8iJWmY(ref Unsafe.As<object, FoundationCheckResult>(ref ESP9OyZP4Zo), value, "SelectedCheckResult"))
			{
				uqH97nrHOx8();
				if (ESP9OyZP4Zo != null)
				{
					((MongCocBindableBase)ESP9OyZP4Zo).PropertyChanged += d6J91plnCLq;
				}
			}
		}
	}

	public ObservableCollection<PileReactionResult> SelectedPileHeadForces
	{
		[CompilerGenerated]
		get
		{
			return d4Z9OWZum4o;
		}
	}

	public ICommand AddSoilLayerCommand
	{
		[CompilerGenerated]
		get
		{
			return zfM9O8xjKvV;
		}
	}

	public ICommand RemoveSoilLayerCommand
	{
		[CompilerGenerated]
		get
		{
			return e5E9O5MWrsx;
		}
	}

	public ICommand CalculateSptCommand
	{
		[CompilerGenerated]
		get
		{
			return TZt9OuWpCeW;
		}
	}

	public ICommand AddSptPointCommand
	{
		[CompilerGenerated]
		get
		{
			return TyL9O1Int7W;
		}
	}

	public ICommand RemoveSptPointCommand
	{
		[CompilerGenerated]
		get
		{
			return Ca99O7ybm6i;
		}
	}

	public ICommand ImportSptExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return iZd9OOSCbWk;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return nHX9Oq3H49A;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return A4a9OgNIWQn;
		}
	}

	public ICommand SelectAllStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return m049Oag0orR;
		}
	}

	public ICommand DeselectAllStoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return hZy9OK3G38u;
		}
	}

	public PileInfo Pile
	{
		[CompilerGenerated]
		get
		{
			return oX39OE06vxy;
		}
	}

	public DesignParameters DesignParams
	{
		[CompilerGenerated]
		get
		{
			return buq9O4bL2M5;
		}
	}

	public PileBearingCapacity BearingCapacity
	{
		[CompilerGenerated]
		get
		{
			return TtK9OodwkpU;
		}
	}

	public ObservableCollection<SoilLayer> SoilLayers
	{
		[CompilerGenerated]
		get
		{
			return r929Ok0d8yd;
		}
	}

	public ObservableCollection<SptDataPoint> SptDataPoints
	{
		[CompilerGenerated]
		get
		{
			return t3y9OA5EBEc;
		}
	}

	public ObservableCollection<PileSegmentResult> SegmentResults
	{
		[CompilerGenerated]
		get
		{
			return PnX9OF9o5TY;
		}
	}

	public string BoreholeId
	{
		get
		{
			return cIc9OYHDxdb;
		}
		set
		{
			LWC9A8iJWmY(ref cIc9OYHDxdb, value, "BoreholeId");
		}
	}

	public double CustomRk
	{
		get
		{
			return Nns9OdnVUOp;
		}
		set
		{
			LWC9A8iJWmY(ref Nns9OdnVUOp, value, "CustomRk");
			if (DesignParams.CalcMethod == CapacityCalculationMethod.NhapTay)
			{
				fLq979jv5Cd();
			}
		}
	}

	public ICommand CalculateCapacityCommand
	{
		[CompilerGenerated]
		get
		{
			return Vdr9OpC9gBZ;
		}
	}

	public bool IsRobotConnected
	{
		get
		{
			return Twd9Ot9qbHp;
		}
		set
		{
			LWC9A8iJWmY(ref Twd9Ot9qbHp, value, "IsRobotConnected");
		}
	}

	public string StatusMessage
	{
		get
		{
			return gwG9Ozee5x4;
		}
		set
		{
			LWC9A8iJWmY(ref gwG9Ozee5x4, value, "StatusMessage");
		}
	}

	public ObservableCollection<EtabsColumnReaction> RobotReactions
	{
		[CompilerGenerated]
		get
		{
			return kbA9qVcJTLi;
		}
	}

	public ObservableCollection<EtabsColumnReaction> FilteredReactions
	{
		[CompilerGenerated]
		get
		{
			return br19qnKdJDR;
		}
	}

	public ICommand ConnectRobotCommand
	{
		[CompilerGenerated]
		get
		{
			return bXY9qs00qJo;
		}
	}

	public ICommand ReadForcesCommand
	{
		[CompilerGenerated]
		get
		{
			return Two9qHnEqmo;
		}
	}

	public ICommand SaveSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return xRM9qUtHqSR;
		}
	}

	public ICommand LoadSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return Iy19qLei8gV;
		}
	}

	public ObservableCollection<FoundationCheckResult> CheckResults
	{
		[CompilerGenerated]
		get
		{
			return oEL9qCavlPn;
		}
	}

	public ObservableCollection<FoundationBeamItem> GradeBeams
	{
		[CompilerGenerated]
		get
		{
			return ofy9qi9ltMV;
		}
	}

	public double BeamWidth
	{
		get
		{
			return FFf9qetdQf1;
		}
		set
		{
			LWC9A8iJWmY(ref FFf9qetdQf1, value, "BeamWidth");
			vAa97TTjTdR();
		}
	}

	public double BeamHeight
	{
		get
		{
			return fcB9qlHWBc4;
		}
		set
		{
			LWC9A8iJWmY(ref fcB9qlHWBc4, value, "BeamHeight");
			vAa97TTjTdR();
		}
	}

	public string BeamSectionDisplay
	{
		get
		{
			return pgj9qMcRYWj;
		}
		set
		{
			LWC9A8iJWmY(ref pgj9qMcRYWj, value, "BeamSectionDisplay");
		}
	}

	public ObservableCollection<string> EtabsFrameSections
	{
		[CompilerGenerated]
		get
		{
			return qWg9q9g1qqs;
		}
	}

	public string SelectedFrameSection
	{
		get
		{
			return (string)YXo9qxnsLYs;
		}
		set
		{
			if (LWC9A8iJWmY(ref Unsafe.As<object, string>(ref YXo9qxnsLYs), value, "SelectedFrameSection"))
			{
				QI297cdNmca(value);
			}
		}
	}

	public bool IsPlacingMode
	{
		get
		{
			return oos9qm5ERj8;
		}
		set
		{
			oos9qm5ERj8 = value;
			OnPropertyChanged("IsPlacingMode");
		}
	}

	public bool ShowGrid
	{
		get
		{
			return uCM9qjhxl6v;
		}
		set
		{
			uCM9qjhxl6v = value;
			OnPropertyChanged("ShowGrid");
		}
	}

	public bool ShowColumns
	{
		get
		{
			return Vm49qNoFZ8Y;
		}
		set
		{
			Vm49qNoFZ8Y = value;
			OnPropertyChanged("ShowColumns");
		}
	}

	public bool ShowBeams
	{
		get
		{
			return QnU9qcxfN5j;
		}
		set
		{
			QnU9qcxfN5j = value;
			OnPropertyChanged("ShowBeams");
		}
	}

	public bool ShowSlabs
	{
		get
		{
			return Y5I9qTtLi3D;
		}
		set
		{
			Y5I9qTtLi3D = value;
			OnPropertyChanged("ShowSlabs");
		}
	}

	public bool ShowRobotSlabs
	{
		get
		{
			return wQB9q36c9Lj;
		}
		set
		{
			wQB9q36c9Lj = value;
			OnPropertyChanged("ShowRobotSlabs");
		}
	}

	public bool ShowCheckText
	{
		get
		{
			return hC69qZixo0H;
		}
		set
		{
			hC69qZixo0H = value;
			OnPropertyChanged("ShowCheckText");
		}
	}

	public PileFootingPointResult SelectedPileCheckResult
	{
		get
		{
			return (PileFootingPointResult)kBl9qPAlaGU;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, PileFootingPointResult>(ref kBl9qPAlaGU), value, "SelectedPileCheckResult");
		}
	}

	public bool ShowFoundationMark
	{
		get
		{
			return Js79qRrUByp;
		}
		set
		{
			Js79qRrUByp = value;
			OnPropertyChanged("ShowFoundationMark");
		}
	}

	public bool ShowFoundationSize
	{
		get
		{
			return m9Y9qJr5T4E;
		}
		set
		{
			m9Y9qJr5T4E = value;
			OnPropertyChanged("ShowFoundationSize");
		}
	}

	public bool ShowPunchingStatus
	{
		get
		{
			return AJB9qD1PESt;
		}
		set
		{
			AJB9qD1PESt = value;
			OnPropertyChanged("ShowPunchingStatus");
		}
	}

	public bool ShowFs
	{
		get
		{
			return wrB9qbKRCEB;
		}
		set
		{
			wrB9qbKRCEB = value;
			OnPropertyChanged("ShowFs");
		}
	}

	public bool ShowBeamMark
	{
		get
		{
			return Erx9qv6JUHa;
		}
		set
		{
			Erx9qv6JUHa = value;
			OnPropertyChanged("ShowBeamMark");
		}
	}

	public bool ShowBeamSize
	{
		get
		{
			return wRQ9qB5hxEH;
		}
		set
		{
			wRQ9qB5hxEH = value;
			OnPropertyChanged("ShowBeamSize");
		}
	}

	public ICommand CalculateFoundationCommand
	{
		[CompilerGenerated]
		get
		{
			return aEG9qGtGx6j;
		}
	}

	public ICommand ApplyToRobotCommand
	{
		[CompilerGenerated]
		get
		{
			return LEn9qhkqV3w;
		}
	}

	public ICommand ExportAutoCADCommand
	{
		[CompilerGenerated]
		get
		{
			return fZc9qwlrv0e;
		}
	}

	public ICommand ImportAutoCADCommand
	{
		[CompilerGenerated]
		get
		{
			return x0P9qQ3FrpB;
		}
	}

	public ICommand DeleteBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return BMx9q6K1DRS;
		}
	}

	public ICommand CreateBeamSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return VEt9qrcftL3;
		}
	}

	public ICommand AutoLayoutBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return h4T9qXV24Hq;
		}
	}

	public ICommand ReadPileReactionsCommand
	{
		[CompilerGenerated]
		get
		{
			return VUL9q0yDUuk;
		}
	}

	public ICommand ReadRobotPlanAndReactionsCommand
	{
		[CompilerGenerated]
		get
		{
			return SNK9q2wGssW;
		}
	}

	public ICommand UpdateSelectedBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return jJF9qfOGR63;
		}
	}

	public ICommand ClearAllBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return sZG9qIEiiN8;
		}
	}

	public ICommand ClearAutoCADDataCommand
	{
		[CompilerGenerated]
		get
		{
			return GCQ9qySvBq3;
		}
	}

	public List<dynamic> GridLinesX
	{
		[CompilerGenerated]
		get
		{
			return cj39qSOCIp5;
		}
		[CompilerGenerated]
		set
		{
			cj39qSOCIp5 = value;
		}
	}

	public List<dynamic> GridLinesY
	{
		[CompilerGenerated]
		get
		{
			return CTU9qWgqEIu;
		}
		[CompilerGenerated]
		set
		{
			CTU9qWgqEIu = value;
		}
	}

	public List<dynamic> EtabsColumns
	{
		[CompilerGenerated]
		get
		{
			return RXx9q82TIDE;
		}
		[CompilerGenerated]
		set
		{
			RXx9q82TIDE = value;
		}
	}

	public List<dynamic> EtabsBeams
	{
		[CompilerGenerated]
		get
		{
			return nDH9q5evbmy;
		}
		[CompilerGenerated]
		set
		{
			nDH9q5evbmy = value;
		}
	}

	public List<dynamic> EtabsSlabs
	{
		[CompilerGenerated]
		get
		{
			return LgR9quR7n9D;
		}
		[CompilerGenerated]
		set
		{
			LgR9quR7n9D = value;
		}
	}

	public ObservableCollection<PileFootingPointResult> PileCheckResults
	{
		[CompilerGenerated]
		get
		{
			return Q3w9q1dQCLi;
		}
	}

	public double CheckGammaN
	{
		get
		{
			return eRP9q701l58;
		}
		set
		{
			LWC9A8iJWmY(ref eRP9q701l58, value, "CheckGammaN");
		}
	}

	public double CheckQr
	{
		get
		{
			return cX39qOAsjEF;
		}
		set
		{
			LWC9A8iJWmY(ref cX39qOAsjEF, value, "CheckQr");
		}
	}

	public double CheckWPile
	{
		get
		{
			return J7T9qqokY7i;
		}
		set
		{
			LWC9A8iJWmY(ref J7T9qqokY7i, value, "CheckWPile");
		}
	}

	public TinhMongCocRobotViewModel()
	{
		Mff9Om6aCbi = new RobotMongCocConnector();
		oX39OE06vxy = new PileInfo();
		Pile.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			BearingCapacity.Pvl = PileDesignCalculator.DZj9AP4pmOa(Pile);
		};
		buq9O4bL2M5 = new DesignParameters
		{
			GammaK = 1.5
		};
		TtK9OodwkpU = new PileBearingCapacity();
		r929Ok0d8yd = new ObservableCollection<SoilLayer>
		{
			new SoilLayer
			{
				Name = "Lớp 1",
				Type = "Sét pha",
				Thickness = 1.5,
				IL = 0.5,
				SPT = 3.0,
				Cu = 25.0,
				IsCohesive = true
			},
			new SoilLayer
			{
				Name = "Lớp 2",
				Type = "Sét pha",
				Thickness = 5.5,
				IL = 0.5,
				SPT = 4.0,
				Cu = 25.0,
				IsCohesive = true
			},
			new SoilLayer
			{
				Name = "Lớp 3",
				Type = "Cát mịn",
				Thickness = 3.5,
				IL = 0.0,
				SPT = 6.0,
				Cu = 0.0,
				IsCohesive = false
			},
			new SoilLayer
			{
				Name = "Lớp 4",
				Type = "Cát mịn",
				Thickness = 1.7,
				IL = 0.0,
				SPT = 10.0,
				Cu = 0.0,
				IsCohesive = false
			},
			new SoilLayer
			{
				Name = "Lớp 5",
				Type = "Cát vừa",
				Thickness = 14.8,
				IL = 0.0,
				SPT = 14.0,
				Cu = 0.0,
				IsCohesive = false
			},
			new SoilLayer
			{
				Name = "Lớp 6",
				Type = "Cát thô",
				Thickness = 11.2,
				IL = 0.0,
				SPT = 25.0,
				Cu = 0.0,
				IsCohesive = false
			},
			new SoilLayer
			{
				Name = "Lớp 7",
				Type = "Cát thô",
				Thickness = 11.8,
				IL = 0.0,
				SPT = 50.0,
				Cu = 0.0,
				IsCohesive = false
			}
		};
		t3y9OA5EBEc = new ObservableCollection<SptDataPoint>
		{
			new SptDataPoint
			{
				Depth = 0.0,
				SptValue = 0.0
			},
			new SptDataPoint
			{
				Depth = 1.0,
				SptValue = 4.0
			},
			new SptDataPoint
			{
				Depth = 2.0,
				SptValue = 3.0
			},
			new SptDataPoint
			{
				Depth = 3.0,
				SptValue = 3.0
			},
			new SptDataPoint
			{
				Depth = 4.0,
				SptValue = 5.0
			},
			new SptDataPoint
			{
				Depth = 5.5,
				SptValue = 6.0
			},
			new SptDataPoint
			{
				Depth = 10.0,
				SptValue = 8.0
			},
			new SptDataPoint
			{
				Depth = 12.0,
				SptValue = 12.0
			},
			new SptDataPoint
			{
				Depth = 14.0,
				SptValue = 13.0
			},
			new SptDataPoint
			{
				Depth = 15.0,
				SptValue = 13.0
			},
			new SptDataPoint
			{
				Depth = 16.0,
				SptValue = 13.0
			},
			new SptDataPoint
			{
				Depth = 18.0,
				SptValue = 14.0
			},
			new SptDataPoint
			{
				Depth = 20.0,
				SptValue = 12.0
			},
			new SptDataPoint
			{
				Depth = 25.0,
				SptValue = 15.0
			},
			new SptDataPoint
			{
				Depth = 28.0,
				SptValue = 15.0
			},
			new SptDataPoint
			{
				Depth = 30.0,
				SptValue = 17.0
			},
			new SptDataPoint
			{
				Depth = 31.0,
				SptValue = 20.0
			},
			new SptDataPoint
			{
				Depth = 32.0,
				SptValue = 25.0
			},
			new SptDataPoint
			{
				Depth = 33.0,
				SptValue = 20.0
			},
			new SptDataPoint
			{
				Depth = 35.0,
				SptValue = 27.0
			},
			new SptDataPoint
			{
				Depth = 40.0,
				SptValue = 30.0
			},
			new SptDataPoint
			{
				Depth = 41.0,
				SptValue = 24.0
			},
			new SptDataPoint
			{
				Depth = 42.0,
				SptValue = 32.0
			},
			new SptDataPoint
			{
				Depth = 45.0,
				SptValue = 50.0
			},
			new SptDataPoint
			{
				Depth = 46.0,
				SptValue = 50.0
			},
			new SptDataPoint
			{
				Depth = 48.0,
				SptValue = 50.0
			},
			new SptDataPoint
			{
				Depth = 49.0,
				SptValue = 50.0
			},
			new SptDataPoint
			{
				Depth = 50.0,
				SptValue = 50.0
			}
		};
		PnX9OF9o5TY = new ObservableCollection<PileSegmentResult>();
		kbA9qVcJTLi = new ObservableCollection<EtabsColumnReaction>();
		br19qnKdJDR = new ObservableCollection<EtabsColumnReaction>();
		oEL9qCavlPn = new ObservableCollection<FoundationCheckResult>();
		fLq979jv5Cd();
		bXY9qs00qJo = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			KCm97j4Sk7X();
		});
		Two9qHnEqmo = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			MHA97NtutT2();
		}, (object object_12) => IsRobotConnected);
		xRM9qUtHqSR = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			tmE97x8tNiq();
		}, (object object_12) => CheckResults != null && CheckResults.Any());
		Iy19qLei8gV = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			HvB97mdCcEt();
		});
		Vdr9OpC9gBZ = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			fLq979jv5Cd();
		});
		aEG9qGtGx6j = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			Hae97bwbH39();
		}, (object object_12) => FilteredReactions.Any());
		LEn9qhkqV3w = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			diq97GhXosD();
		}, (object object_12) => CheckResults.Any((FoundationCheckResult r) => r.IsPass));
		fZc9qwlrv0e = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			ArX97h138KE();
		}, (object object_12) => ModelFoundations.Count > 0);
		x0P9qQ3FrpB = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			ovD97wQVDav();
		});
		BMx9q6K1DRS = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			kVo97RJKldV(object_12 as FoundationBeamItem);
		});
		zfM9O8xjKvV = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			fNp97UIn5Lt();
		});
		e5E9O5MWrsx = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			YJn97La9vcO();
		}, (object object_12) => SoilLayers.Count > 0);
		TZt9OuWpCeW = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			DesignParams.CalcMethod = CapacityCalculationMethod.SPT;
			fLq979jv5Cd();
		});
		TyL9O1Int7W = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			pau97CtF4Mw();
		});
		Ca99O7ybm6i = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			MRW97iqVJnt();
		}, (object object_12) => SptDataPoints.Count > 0);
		iZd9OOSCbWk = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			OXI97enS2jx();
		});
		nHX9Oq3H49A = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			tqP97sfYqRx(ComboFilters, bool_15: true);
		});
		A4a9OgNIWQn = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			tqP97sfYqRx(ComboFilters, bool_15: false);
		});
		m049Oag0orR = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			tqP97sfYqRx(StoryFilters, bool_15: true);
		});
		hZy9OK3G38u = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			tqP97sfYqRx(StoryFilters, bool_15: false);
		});
		hb19OrEVEmv = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			KLm97vSHuFJ();
		}, (object object_12) => IsRobotConnected);
		VEt9qrcftL3 = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			Yut97BcPPVL();
		}, (object object_12) => IsRobotConnected);
		h4T9qXV24Hq = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			Dgt97JqHCJv(null);
		});
		VUL9q0yDUuk = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			GAe9731ADD5();
		});
		SNK9q2wGssW = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			QqL97ZhMmjt();
		});
		jJF9qfOGR63 = new TinhMongCocRobotRelayCommand(UDv97raLvim);
		sZG9qIEiiN8 = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			o8A97Xf1PFx();
		});
		GCQ9qySvBq3 = new TinhMongCocRobotRelayCommand((object object_12) =>
		{
			f7u970ciTuB();
		});
	}

	private void xKv91drOnWc(string string_3)
	{
		if (!string.IsNullOrEmpty(string_3))
		{
			Match match = Regex.Match(string_3, "\\d+");
			if (match.Success && double.TryParse(match.Value, out var result))
			{
				Pile.Diameter = result;
				Pile.Shape = ((string_3.IndexOf("Tròn", StringComparison.OrdinalIgnoreCase) < 0) ? PileShape.Vuong : PileShape.Tron);
				DesignParams.SpacingA = 3.0 * result;
				fLq979jv5Cd();
			}
		}
	}

	private void d6J91plnCLq(object sender, PropertyChangedEventArgs e)
	{
		if (rn89OSjJHJk || ESP9OyZP4Zo == null)
		{
			return;
		}
		if (!(e.PropertyName == "SelectedLayoutId") && !(e.PropertyName == "UserRotation") && !(e.PropertyName == "IsMirrored"))
		{
			if (e.PropertyName == "SelectedEdgeIndex" || e.PropertyName == "SelectedPositionIndex")
			{
				vMI91tpcdIR();
			}
			else if (e.PropertyName == "IsOffsetMode")
			{
				OnPropertyChanged("SelectedCheckResult");
			}
		}
		else
		{
			IOm91zwIswq();
		}
	}

	private void vMI91tpcdIR()
	{
		if (ESP9OyZP4Zo != null && ((FoundationCheckResult)ESP9OyZP4Zo).FoundationLayout?.SlabProfile != null)
		{
			List<(double, double)> slabProfile = ((FoundationCheckResult)ESP9OyZP4Zo).FoundationLayout.SlabProfile;
			if (slabProfile.Count >= 3)
			{
				(double, double) tuple = PileGroupGeometryHelper.pJMmoosj4AV(((FoundationCheckResult)ESP9OyZP4Zo).SelectedEdgeIndex switch
				{
					3 => "Right", 
					1 => "Top", 
					2 => "Left", 
					0 => "Bottom", 
					_ => "Bottom", 
				}, ((FoundationCheckResult)ESP9OyZP4Zo).SelectedPositionIndex switch
				{
					2 => "Right", 
					1 => "Middle", 
					0 => "Left", 
					_ => "Middle", 
				}, slabProfile);
				((FoundationCheckResult)ESP9OyZP4Zo).UserOffsetX = tuple.Item1;
				((FoundationCheckResult)ESP9OyZP4Zo).UserOffsetY = tuple.Item2;
				OnPropertyChanged("SelectedCheckResult");
			}
		}
	}

	private void IOm91zwIswq()
	{
		if (ESP9OyZP4Zo == null)
		{
			return;
		}
		rn89OSjJHJk = true;
		try
		{
			if (RobotReactions.FirstOrDefault((EtabsColumnReaction etabsColumnReaction_0) => etabsColumnReaction_0.UniqueName == ((FoundationCheckResult)ESP9OyZP4Zo).EtabsUniqueName && etabsColumnReaction_0.Combo == ((FoundationCheckResult)ESP9OyZP4Zo).Combo) != null)
			{
				int pileCount = ((FoundationCheckResult)ESP9OyZP4Zo).PileCount;
				int selectedLayoutId = ((FoundationCheckResult)ESP9OyZP4Zo).SelectedLayoutId;
				FoundationCheckResult foundationCheckResult = PileDesignCalculator.xxm9ARA9M9v((FoundationCheckResult)ESP9OyZP4Zo, Pile, BearingCapacity, DesignParams, selectedLayoutId, pileCount, ((FoundationCheckResult)ESP9OyZP4Zo).UserRotation, ((FoundationCheckResult)ESP9OyZP4Zo).IsMirrored, J6397DFQOfB(((FoundationCheckResult)ESP9OyZP4Zo).Combo));
				((FoundationCheckResult)ESP9OyZP4Zo).Ld = foundationCheckResult.Ld;
				((FoundationCheckResult)ESP9OyZP4Zo).Bd = foundationCheckResult.Bd;
				((FoundationCheckResult)ESP9OyZP4Zo).SlabArea = foundationCheckResult.SlabArea;
				((FoundationCheckResult)ESP9OyZP4Zo).FoundationLayout = foundationCheckResult.FoundationLayout;
				((FoundationCheckResult)ESP9OyZP4Zo).NdMax = foundationCheckResult.NdMax;
				((FoundationCheckResult)ESP9OyZP4Zo).NdMin = foundationCheckResult.NdMin;
				((FoundationCheckResult)ESP9OyZP4Zo).Efficiency = foundationCheckResult.Efficiency;
				((FoundationCheckResult)ESP9OyZP4Zo).IsPass = foundationCheckResult.IsPass;
				((FoundationCheckResult)ESP9OyZP4Zo).Details = foundationCheckResult.Details;
				((FoundationCheckResult)ESP9OyZP4Zo).PileCount = ((foundationCheckResult.PileCount <= 0) ? pileCount : foundationCheckResult.PileCount);
				if (((FoundationCheckResult)ESP9OyZP4Zo).IsOffsetMode)
				{
					vMI91tpcdIR();
				}
				uqH97nrHOx8();
				OnPropertyChanged("SelectedCheckResult");
			}
		}
		finally
		{
			rn89OSjJHJk = false;
		}
	}

	public void xBS97VOE2Ww(IEnumerable<FoundationCheckResult> ienumerable_0, double double_6)
	{
		int num = 0;
		foreach (FoundationCheckResult RlyD43cDX1c in ienumerable_0)
		{
			if (RlyD43cDX1c == null)
			{
				continue;
			}
			RlyD43cDX1c.UserRotation = double_6;
			if (RobotReactions.FirstOrDefault((EtabsColumnReaction r) => r.UniqueName == RlyD43cDX1c.EtabsUniqueName && r.Combo == RlyD43cDX1c.Combo) != null)
			{
				FoundationCheckResult foundationCheckResult = PileDesignCalculator.xxm9ARA9M9v(RlyD43cDX1c, Pile, BearingCapacity, DesignParams, RlyD43cDX1c.SelectedLayoutId, RlyD43cDX1c.PileCount, double_6, RlyD43cDX1c.IsMirrored, J6397DFQOfB(RlyD43cDX1c.Combo));
				RlyD43cDX1c.FoundationLayout = foundationCheckResult.FoundationLayout;
				RlyD43cDX1c.Ld = foundationCheckResult.Ld;
				RlyD43cDX1c.Bd = foundationCheckResult.Bd;
				RlyD43cDX1c.SlabArea = foundationCheckResult.SlabArea;
				RlyD43cDX1c.NdMax = foundationCheckResult.NdMax;
				RlyD43cDX1c.NdMin = foundationCheckResult.NdMin;
				RlyD43cDX1c.Efficiency = foundationCheckResult.Efficiency;
				RlyD43cDX1c.IsPass = foundationCheckResult.IsPass;
				RlyD43cDX1c.Details = foundationCheckResult.Details;
				if (RlyD43cDX1c.IsOffsetMode && RlyD43cDX1c.FoundationLayout?.SlabProfile != null)
				{
					string[] array = new string[4] { "Bottom", "Top", "Left", "Right" };
					string[] array2 = new string[3] { "Left", "Middle", "Right" };
					string string_ = ((RlyD43cDX1c.SelectedEdgeIndex >= 0 && RlyD43cDX1c.SelectedEdgeIndex < array.Length) ? array[RlyD43cDX1c.SelectedEdgeIndex] : "Bottom");
					string string_2 = ((RlyD43cDX1c.SelectedPositionIndex >= 0 && RlyD43cDX1c.SelectedPositionIndex < array2.Length) ? array2[RlyD43cDX1c.SelectedPositionIndex] : "Middle");
					(double, double) tuple = PileGroupGeometryHelper.pJMmoosj4AV(string_, string_2, RlyD43cDX1c.FoundationLayout.SlabProfile);
					RlyD43cDX1c.UserOffsetX = tuple.Item1;
					RlyD43cDX1c.UserOffsetY = tuple.Item2;
				}
				num++;
			}
		}
		if (num > 0)
		{
			OnPropertyChanged("SelectedCheckResult");
			StatusMessage = $"Da ap dung goc xoay {double_6:F0} cho {num} mong.";
		}
	}

	private void uqH97nrHOx8()
	{
		SelectedPileHeadForces.Clear();
		if (((FoundationCheckResult)ESP9OyZP4Zo)?.FoundationLayout?.PileCoordinates == null)
		{
			return;
		}
		List<(double, double)> pileCoordinates = ((FoundationCheckResult)ESP9OyZP4Zo).FoundationLayout.PileCoordinates;
		int count = pileCoordinates.Count;
		if (count == 0)
		{
			return;
		}
		double num = ((BearingCapacity.Rd <= 0.0) ? 1.0 : BearingCapacity.Rd);
		EtabsColumnReaction etabsColumnReaction = RobotReactions.FirstOrDefault((EtabsColumnReaction etabsColumnReaction_0) => etabsColumnReaction_0.UniqueName == ((FoundationCheckResult)ESP9OyZP4Zo).EtabsUniqueName && etabsColumnReaction_0.Combo == ((FoundationCheckResult)ESP9OyZP4Zo).Combo);
		if (etabsColumnReaction == null)
		{
			int num2 = 1;
			{
				foreach (var item in pileCoordinates)
				{
					SelectedPileHeadForces.Add(new PileReactionResult
					{
						PileName = $"C{num2}",
						Xi = item.Item1,
						Yi = item.Item2,
						Nd = ((FoundationCheckResult)ESP9OyZP4Zo).NdMax,
						PercentRd = ((FoundationCheckResult)ESP9OyZP4Zo).NdMax / num * 100.0
					});
					num2++;
				}
				return;
			}
		}
		double num3 = Math.Abs(etabsColumnReaction.P);
		double num4 = ((((FoundationCheckResult)ESP9OyZP4Zo).SlabArea <= 0.0) ? 1.0 : ((FoundationCheckResult)ESP9OyZP4Zo).SlabArea);
		double num5 = DesignParams.GammaConcrete * num4 * DesignParams.PileCapHeight;
		double num6 = DesignParams.GammaSoil * num4 * (DesignParams.DepthFoundation - DesignParams.PileCapHeight);
		double num7 = num3 + num5 + num6;
		double num8 = Math.Abs(etabsColumnReaction.M2) + Math.Abs(etabsColumnReaction.V3) * DesignParams.PileCapHeight;
		double num9 = Math.Abs(etabsColumnReaction.M3) + Math.Abs(etabsColumnReaction.V2) * DesignParams.PileCapHeight;
		double num10 = 0.0;
		double num11 = 0.0;
		foreach (var item2 in pileCoordinates)
		{
			num10 += item2.Item1 * item2.Item1;
			num11 += item2.Item2 * item2.Item2;
		}
		int num12 = 1;
		foreach (var item3 in pileCoordinates)
		{
			double num13 = num7 / (double)count + ((num11 <= 0.0) ? 0.0 : (num8 * item3.Item2 / num11)) + ((num10 <= 0.0) ? 0.0 : (num9 * item3.Item1 / num10));
			SelectedPileHeadForces.Add(new PileReactionResult
			{
				PileName = $"C{num12}",
				Xi = Math.Round(item3.Item1, 2),
				Yi = Math.Round(item3.Item2, 2),
				Nd = Math.Round(num13, 1),
				PercentRd = Math.Round(num13 / num * 100.0, 1)
			});
			num12++;
		}
	}

	private void tqP97sfYqRx(IEnumerable<FilterItem> ienumerable_0, bool bool_15)
	{
		foreach (FilterItem item in ienumerable_0)
		{
			item.IsChecked = bool_15;
		}
		xAR97HwMfN1();
	}

	private void xAR97HwMfN1()
	{
		HashSet<string> hashSet = new HashSet<string>(from f in ComboFilters
			where f.IsChecked
			select f.Name);
		HashSet<string> hashSet2 = new HashSet<string>(from f in StoryFilters
			where f.IsChecked
			select f.Name);
		FilteredReactions.Clear();
		foreach (EtabsColumnReaction robotReaction in RobotReactions)
		{
			if (hashSet.Contains(robotReaction.Combo) && hashSet2.Contains(robotReaction.Story))
			{
				FilteredReactions.Add(robotReaction);
			}
		}
	}

	private void fNp97UIn5Lt()
	{
		int value = SoilLayers.Count + 1;
		SoilLayers.Add(new SoilLayer
		{
			Name = $"Lớp {value}",
			Type = "Sét pha",
			Thickness = 3.0,
			SPT = 10.0,
			IL = 0.5,
			Cu = 20.0,
			IsCohesive = true
		});
	}

	private void YJn97La9vcO()
	{
		if (SoilLayers.Count > 0)
		{
			SoilLayers.RemoveAt(SoilLayers.Count - 1);
		}
	}

	private void pau97CtF4Mw()
	{
		double depth = ((SptDataPoints.Count <= 0) ? 0.0 : (SptDataPoints.Last().Depth + 1.0));
		SptDataPoints.Add(new SptDataPoint
		{
			Depth = depth,
			SptValue = 0.0
		});
	}

	private void MRW97iqVJnt()
	{
		if (SptDataPoints.Count > 0)
		{
			SptDataPoints.RemoveAt(SptDataPoints.Count - 1);
		}
	}

	private void OXI97enS2jx()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "Import dữ liệu SPT",
			Filter = "Excel Files (*.xlsx;*.xls)|*.xlsx;*.xls|CSV Files (*.csv;*.txt)|*.csv;*.txt|All Files (*.*)|*.*",
			DefaultExt = ".xlsx"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		string fileName = openFileDialog.FileName;
		List<SptDataPoint> list = new List<SptDataPoint>();
		try
		{
			string text = Path.GetExtension(fileName).ToLower();
			list = ((text == ".csv" || text == ".txt") ? w8N97lqnngY(fileName) : bGB97Mlardb(fileName));
			if (list.Count == 0)
			{
				MessageBox.Show("Không tìm thấy dữ liệu SPT hợp lệ.\nFile cần có 2 cột: Cao độ (m) và N-SPT.", "Import SPT", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			SptDataPoints.Clear();
			foreach (SptDataPoint item in list.OrderBy((SptDataPoint p) => p.Depth))
			{
				SptDataPoints.Add(item);
			}
			StatusMessage = $"Đã import {list.Count} điểm SPT từ {Path.GetFileName(fileName)}";
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi đọc file: " + ex.Message, "Import SPT", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private List<SptDataPoint> w8N97lqnngY(string string_3)
	{
		List<SptDataPoint> list = new List<SptDataPoint>();
		string[] array = File.ReadAllLines(string_3, Encoding.UTF8);
		foreach (string text in array)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				string[] array2 = text.Split(new char[3] { '\t', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length >= 2 && double.TryParse(array2[0].Trim(), out var result) && double.TryParse(array2[1].Trim(), out var result2))
				{
					list.Add(new SptDataPoint
					{
						Depth = result,
						SptValue = result2
					});
				}
			}
		}
		return list;
	}

	private List<SptDataPoint> bGB97Mlardb(string string_3)
	{
		List<SptDataPoint> list = new List<SptDataPoint>();
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				val2 = val.Workbooks.Open(string_3, ReadOnly: true);
				dynamic val3 = val2.Sheets[1];
				dynamic val4 = val3.UsedRange;
				int num = val4.Rows.Count;
				_ = (int)val4.Columns.Count;
				int num2 = 1;
				try
				{
					if (val4.Cells[1, 1].Value2 is string)
					{
						num2 = 2;
					}
				}
				catch
				{
					num2 = 2;
				}
				for (int i = num2; i <= num; i++)
				{
					try
					{
						dynamic val5 = val4.Cells[i, 1].Value2;
						dynamic val6 = val4.Cells[i, 2].Value2;
						dynamic val7 = val5 == null;
						if (!(val7 ? true : false) && !((val7 | (val6 == null)) ? true : false))
						{
							double depth = Convert.ToDouble(val5);
							double sptValue = Convert.ToDouble(val6);
							list.Add(new SptDataPoint
							{
								Depth = depth,
								SptValue = sptValue
							});
						}
					}
					catch
					{
					}
				}
				return list;
			}
			return w8N97lqnngY(string_3);
		}
		finally
		{
			try
			{
				if (val2 != null)
				{
					val2.Close(false);
					Marshal.ReleaseComObject(val2);
				}
				if (val != null)
				{
					val.Quit();
					Marshal.ReleaseComObject(val);
				}
			}
			catch
			{
			}
		}
	}

	private void fLq979jv5Cd()
	{
		PileBearingCapacity pileBearingCapacity = null;
		SegmentResults.Clear();
		if (DesignParams.CalcMethod != CapacityCalculationMethod.SPT)
		{
			pileBearingCapacity = ((DesignParams.CalcMethod == CapacityCalculationMethod.CoLyDat) ? PileDesignCalculator.UVl9Aj77tEq(Pile, SoilLayers.ToList()) : new PileBearingCapacity
			{
				Rk = CustomRk,
				Qb = 0.0,
				QbForce = 0.0,
				QfForce = 0.0
			});
		}
		else
		{
			List<PileSegmentResult> list = PileDesignCalculator.HBb9ADcF1Gu(Pile, SoilLayers.ToList(), SptDataPoints.ToList(), out var pileBearingCapacity_);
			pileBearingCapacity = pileBearingCapacity_;
			foreach (PileSegmentResult item in list)
			{
				SegmentResults.Add(item);
			}
		}
		BearingCapacity.Rk = pileBearingCapacity.Rk;
		BearingCapacity.Rd = pileBearingCapacity.Rk / DesignParams.GammaK;
		BearingCapacity.Pvl = PileDesignCalculator.DZj9AP4pmOa(Pile);
		BearingCapacity.QbForce = pileBearingCapacity.QbForce;
		BearingCapacity.QfForce = pileBearingCapacity.QfForce;
	}

	private void tmE97x8tNiq()
	{
		try
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Robot Pile Session|*.robotpile",
				Title = "Lưu phiên làm việc",
				FileName = $"MongCocRobot_{DateTime.Now:yyyyMMdd_HHmm}.robotpile"
			};
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			RobotPileSessionData robotPileSessionData = new RobotPileSessionData
			{
				Pile = Pile,
				DesignParams = DesignParams,
				CustomRk = CustomRk,
				SoilLayers = new List<SoilLayer>(SoilLayers),
				SptDataPoints = new List<SptDataPoint>(SptDataPoints),
				SelectedSpringProperty = SelectedSpringProperty,
				SelectedSlabSection = SelectedSlabSection,
				SelectedConcreteMat = SelectedConcreteMat,
				SelectedBeamMat = SelectedBeamMat,
				SelectedFrameSection = SelectedFrameSection,
				SelectedModelStory = SelectedModelStory,
				SelectedCheckStory = SelectedCheckStory,
				ComboFilters = new List<WindComboFilterItem>(ComboFilters),
				StoryFilters = new List<FilterItem>(StoryFilters),
				RobotReactions = new List<EtabsColumnReaction>(RobotReactions),
				GradeBeams = new List<FoundationBeamItem>(GradeBeams),
				ShowGrid = ShowGrid,
				ShowColumns = ShowColumns,
				ShowBeams = ShowBeams,
				ShowSlabs = ShowSlabs,
				ShowRobotSlabs = ShowRobotSlabs,
				ShowCheckText = ShowCheckText,
				ShowFoundationMark = ShowFoundationMark,
				ShowFoundationSize = ShowFoundationSize,
				ShowPunchingStatus = ShowPunchingStatus,
				ShowFs = ShowFs,
				ShowBeamMark = ShowBeamMark,
				ShowBeamSize = ShowBeamSize
			};
			foreach (FoundationCheckResult modelFoundation in ModelFoundations)
			{
				robotPileSessionData.Overrides.Add(new FoundationOverrideDto
				{
					EtabsUniqueName = modelFoundation.EtabsUniqueName,
					Combo = modelFoundation.Combo,
					UserRotation = modelFoundation.UserRotation,
					IsMirrored = modelFoundation.IsMirrored,
					SelectedLayoutId = modelFoundation.SelectedLayoutId,
					IsOffsetMode = modelFoundation.IsOffsetMode,
					SelectedEdgeIndex = modelFoundation.SelectedEdgeIndex,
					SelectedPositionIndex = modelFoundation.SelectedPositionIndex,
					UserOffsetX = modelFoundation.UserOffsetX,
					UserOffsetY = modelFoundation.UserOffsetY,
					PileCount = modelFoundation.PileCount
				});
			}
			using (StreamWriter textWriter = new StreamWriter(saveFileDialog.FileName, append: false, Encoding.UTF8))
			{
				new XmlSerializer(typeof(RobotPileSessionData)).Serialize(textWriter, robotPileSessionData);
			}
			StatusMessage = "Đã lưu phiên làm việc thành công!";
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi lưu phiên: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void HvB97mdCcEt()
	{
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "Robot Pile Session|*.robotpile",
				Title = "Nạp phiên làm việc"
			};
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			RobotPileSessionData robotPileSessionData;
			using (StreamReader textReader = new StreamReader(openFileDialog.FileName, Encoding.UTF8))
			{
				robotPileSessionData = (RobotPileSessionData)new XmlSerializer(typeof(RobotPileSessionData)).Deserialize(textReader);
			}
			if (robotPileSessionData == null)
			{
				return;
			}
			if (robotPileSessionData.Pile != null)
			{
				Pile.Type = robotPileSessionData.Pile.Type;
				Pile.Shape = robotPileSessionData.Pile.Shape;
				Pile.Diameter = robotPileSessionData.Pile.Diameter;
				Pile.Length = robotPileSessionData.Pile.Length;
				Pile.TopElevation = robotPileSessionData.Pile.TopElevation;
				Pile.EtaFactor = robotPileSessionData.Pile.EtaFactor;
				Pile.ConcreteGrade = robotPileSessionData.Pile.ConcreteGrade;
				Pile.RebarGrade = robotPileSessionData.Pile.RebarGrade;
				Pile.RebarCount = robotPileSessionData.Pile.RebarCount;
				Pile.RebarDiameter = robotPileSessionData.Pile.RebarDiameter;
			}
			if (robotPileSessionData.DesignParams != null)
			{
				DesignParams.ImpClass = robotPileSessionData.DesignParams.ImpClass;
				DesignParams.GammaK = robotPileSessionData.DesignParams.GammaK;
				DesignParams.GammaConcrete = robotPileSessionData.DesignParams.GammaConcrete;
				DesignParams.GammaSoil = robotPileSessionData.DesignParams.GammaSoil;
				DesignParams.DepthFoundation = robotPileSessionData.DesignParams.DepthFoundation;
				DesignParams.PileCapHeight = robotPileSessionData.DesignParams.PileCapHeight;
				DesignParams.CapConcreteGrade = robotPileSessionData.DesignParams.CapConcreteGrade;
				DesignParams.CapRebarGrade = robotPileSessionData.DesignParams.CapRebarGrade;
				DesignParams.MomentFactor = robotPileSessionData.DesignParams.MomentFactor;
				DesignParams.CalcMethod = robotPileSessionData.DesignParams.CalcMethod;
				DesignParams.SpacingA = robotPileSessionData.DesignParams.SpacingA;
				DesignParams.EdgeMarginC = robotPileSessionData.DesignParams.EdgeMarginC;
				DesignParams.GammaTb = robotPileSessionData.DesignParams.GammaTb;
				if (robotPileSessionData.DesignParams.AllowedRebarDiameters != null)
				{
					DesignParams.AllowedRebarDiameters.Clear();
					foreach (FilterItem allowedRebarDiameter in robotPileSessionData.DesignParams.AllowedRebarDiameters)
					{
						DesignParams.AllowedRebarDiameters.Add(allowedRebarDiameter);
					}
				}
			}
			CustomRk = robotPileSessionData.CustomRk;
			if (robotPileSessionData.SoilLayers != null)
			{
				SoilLayers.Clear();
				foreach (SoilLayer soilLayer in robotPileSessionData.SoilLayers)
				{
					SoilLayers.Add(soilLayer);
				}
			}
			if (robotPileSessionData.SptDataPoints != null)
			{
				SptDataPoints.Clear();
				foreach (SptDataPoint sptDataPoint in robotPileSessionData.SptDataPoints)
				{
					SptDataPoints.Add(sptDataPoint);
				}
			}
			fLq979jv5Cd();
			SelectedSpringProperty = robotPileSessionData.SelectedSpringProperty;
			SelectedSlabSection = robotPileSessionData.SelectedSlabSection;
			SelectedConcreteMat = robotPileSessionData.SelectedConcreteMat;
			SelectedBeamMat = robotPileSessionData.SelectedBeamMat;
			SelectedFrameSection = robotPileSessionData.SelectedFrameSection;
			SelectedModelStory = robotPileSessionData.SelectedModelStory;
			SelectedCheckStory = robotPileSessionData.SelectedCheckStory;
			ShowGrid = robotPileSessionData.ShowGrid;
			ShowColumns = robotPileSessionData.ShowColumns;
			ShowBeams = robotPileSessionData.ShowBeams;
			ShowSlabs = robotPileSessionData.ShowSlabs;
			ShowRobotSlabs = robotPileSessionData.ShowRobotSlabs;
			ShowCheckText = robotPileSessionData.ShowCheckText;
			ShowFoundationMark = robotPileSessionData.ShowFoundationMark;
			ShowFoundationSize = robotPileSessionData.ShowFoundationSize;
			ShowPunchingStatus = robotPileSessionData.ShowPunchingStatus;
			ShowFs = robotPileSessionData.ShowFs;
			ShowBeamMark = robotPileSessionData.ShowBeamMark;
			ShowBeamSize = robotPileSessionData.ShowBeamSize;
			if (robotPileSessionData.ComboFilters != null)
			{
				ComboFilters.Clear();
				foreach (WindComboFilterItem comboFilter in robotPileSessionData.ComboFilters)
				{
					ComboFilters.Add(comboFilter);
				}
			}
			if (robotPileSessionData.StoryFilters != null)
			{
				StoryFilters.Clear();
				foreach (FilterItem storyFilter in robotPileSessionData.StoryFilters)
				{
					StoryFilters.Add(storyFilter);
				}
			}
			if (robotPileSessionData.RobotReactions != null)
			{
				RobotReactions.Clear();
				foreach (EtabsColumnReaction robotReaction in robotPileSessionData.RobotReactions)
				{
					RobotReactions.Add(robotReaction);
				}
			}
			xAR97HwMfN1();
			if (FilteredReactions.Count > 0)
			{
				Hae97bwbH39();
				if (robotPileSessionData.Overrides != null && robotPileSessionData.Overrides.Count > 0)
				{
					foreach (FoundationOverrideDto aXRD4ssDGjK in robotPileSessionData.Overrides)
					{
						FoundationCheckResult foundationCheckResult = ModelFoundations.FirstOrDefault((FoundationCheckResult r) => r.EtabsUniqueName == aXRD4ssDGjK.EtabsUniqueName && r.Combo == aXRD4ssDGjK.Combo);
						if (foundationCheckResult != null)
						{
							foundationCheckResult.PileCount = aXRD4ssDGjK.PileCount;
							foundationCheckResult.SelectedLayoutId = aXRD4ssDGjK.SelectedLayoutId;
							foundationCheckResult.UserRotation = aXRD4ssDGjK.UserRotation;
							foundationCheckResult.IsMirrored = aXRD4ssDGjK.IsMirrored;
							foundationCheckResult.IsOffsetMode = aXRD4ssDGjK.IsOffsetMode;
							foundationCheckResult.SelectedEdgeIndex = aXRD4ssDGjK.SelectedEdgeIndex;
							foundationCheckResult.SelectedPositionIndex = aXRD4ssDGjK.SelectedPositionIndex;
							foundationCheckResult.UserOffsetX = aXRD4ssDGjK.UserOffsetX;
							foundationCheckResult.UserOffsetY = aXRD4ssDGjK.UserOffsetY;
							foundationCheckResult.PropertyChanged -= d6J91plnCLq;
							EtabsColumnReaction etabsColumnReaction = RobotReactions.FirstOrDefault((EtabsColumnReaction r) => r.UniqueName == aXRD4ssDGjK.EtabsUniqueName && r.Combo == aXRD4ssDGjK.Combo);
							if (etabsColumnReaction != null)
							{
								FoundationCheckResult foundationCheckResult2 = PileDesignCalculator.xxm9ARA9M9v(new FoundationCheckResult
								{
									Label = etabsColumnReaction.Label,
									EtabsUniqueName = etabsColumnReaction.UniqueName,
									EtabsLabel = etabsColumnReaction.Label,
									Combo = etabsColumnReaction.Combo,
									SubColumns = new ObservableCollection<EtabsColumnReaction> { etabsColumnReaction },
									ColGroupWidth = etabsColumnReaction.ColWidth,
									ColGroupHeight = etabsColumnReaction.ColHeight,
									X = etabsColumnReaction.X,
									Y = etabsColumnReaction.Y,
									Z = etabsColumnReaction.Z
								}, Pile, BearingCapacity, DesignParams, aXRD4ssDGjK.SelectedLayoutId, aXRD4ssDGjK.PileCount, aXRD4ssDGjK.UserRotation, aXRD4ssDGjK.IsMirrored, J6397DFQOfB(aXRD4ssDGjK.Combo));
								foundationCheckResult.FoundationLayout = foundationCheckResult2.FoundationLayout;
								foundationCheckResult.Ld = foundationCheckResult2.Ld;
								foundationCheckResult.Bd = foundationCheckResult2.Bd;
								foundationCheckResult.SlabArea = foundationCheckResult2.SlabArea;
								foundationCheckResult.NdMax = foundationCheckResult2.NdMax;
								foundationCheckResult.NdMin = foundationCheckResult2.NdMin;
								foundationCheckResult.Efficiency = foundationCheckResult2.Efficiency;
								foundationCheckResult.IsPass = foundationCheckResult2.IsPass;
								foundationCheckResult.Details = foundationCheckResult2.Details;
							}
							foundationCheckResult.PropertyChanged += d6J91plnCLq;
						}
					}
					OnPropertyChanged("RefreshEtabsCanvas");
				}
			}
			if (robotPileSessionData.GradeBeams != null)
			{
				GradeBeams.Clear();
				foreach (FoundationBeamItem gradeBeam in robotPileSessionData.GradeBeams)
				{
					GradeBeams.Add(gradeBeam);
				}
			}
			StatusMessage = "Đã nạp phiên làm việc thành công!";
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi nạp phiên: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void KCm97j4Sk7X()
	{
		StatusMessage = "Đang kết nối đến Robot...";
		try
		{
			Mff9Om6aCbi.qen91lyOpYf();
			IsRobotConnected = Mff9Om6aCbi.IsConnected;
			if (IsRobotConnected)
			{
				string text = Mff9Om6aCbi.EtE91MrxHQK();
				if (string.IsNullOrWhiteSpace(text))
				{
					StatusMessage = "LỖI: Bị kẹt bởi tiến trình Robot chạy ngầm (Zombie Process)!";
					IsRobotConnected = false;
					MessageBox.Show("Robot Structural Analysis trả về một dự án trống rỗng!\n\nĐiều này là do COM bị móc vào một tiến trình 'Robot.exe' đang chạy ngầm trong máy tính (Zombie Process).\n\nCÁCH XỬ LÝ:\n1. Mở Task Manager (Ctrl + Shift + Esc).\n2. Tìm các tiến trình 'Robot Structural Analysis' nào không có giao diện hiển thị, nhấp chuột phải và chọn End Task (Dừng).\n3. Bấm lại nút Kết nối ở đây.", "Bẫy Zombie Process", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					return;
				}
				StatusMessage = "Đã kết nối Robot: [" + text + "]";
				List<string> list = Mff9Om6aCbi.fpt919dixY9();
				ComboFilters.Clear();
				foreach (string item3 in list)
				{
					double windMultiplier = ((item3.IndexOf("GIO", StringComparison.OrdinalIgnoreCase) < 0 && item3.IndexOf("WIND", StringComparison.OrdinalIgnoreCase) < 0) ? 1.0 : 1.2);
					ComboFilters.Add(new WindComboFilterItem
					{
						Name = item3,
						IsChecked = false,
						WindMultiplier = windMultiplier
					});
				}
				List<string> list2 = Mff9Om6aCbi.WKU91xnlQSR();
				StoryFilters.Clear();
				if (list2 != null && list2.Count > 0)
				{
					foreach (string item4 in list2)
					{
						StoryFilters.Add(new FilterItem
						{
							Name = item4,
							IsChecked = true
						});
					}
				}
				RobotSpringProperties.Clear();
				foreach (string item5 in Mff9Om6aCbi.ulv91Qkuh9W())
				{
					RobotSpringProperties.Add(item5);
				}
				if (RobotSpringProperties.Count > 0)
				{
					SelectedSpringProperty = RobotSpringProperties[0];
				}
				RobotSlabSections.Clear();
				foreach (string item6 in Mff9Om6aCbi.Eif91PNAvPp())
				{
					RobotSlabSections.Add(item6);
				}
				if (RobotSlabSections.Count > 0)
				{
					SelectedSlabSection = RobotSlabSections[0];
				}
				RobotConcreteMatNames.Clear();
				foreach (string item7 in Mff9Om6aCbi.PXh91RX0ZZX())
				{
					RobotConcreteMatNames.Add(item7);
				}
				if (RobotConcreteMatNames.Count > 0)
				{
					SelectedConcreteMat = RobotConcreteMatNames[0];
					SelectedBeamMat = RobotConcreteMatNames[0];
				}
				EtabsFrameSections.Clear();
				foreach (string item8 in Mff9Om6aCbi.URZ910Jb8D9())
				{
					EtabsFrameSections.Add(item8);
				}
				if (EtabsFrameSections.Count > 0)
				{
					SelectedFrameSection = EtabsFrameSections[0];
				}
				RobotStoryItems.Clear();
				Cfd9O07XvHR.Clear();
				foreach (var item9 in Mff9Om6aCbi.nVY91myNQl4())
				{
					string item = item9.Item1;
					double item2 = item9.Item2;
					string text2 = $"{item} (Z={item2:F1}m)";
					RobotStoryItems.Add(text2);
					Cfd9O07XvHR[text2] = item2;
				}
				if (RobotStoryItems.Count > 0)
				{
					SelectedModelStory = RobotStoryItems[0];
				}
				StatusMessage = $"Đã kết nối. {list.Count} tổ hợp, {StoryFilters.Count} tầng, {RobotSpringProperties.Count} spring, {RobotSlabSections.Count} tiết diện đài. Hãy tick chọn combo rồi bấm Đọc Nội Lực.";
			}
			else
			{
				StatusMessage = "Robot không chạy hoặc không truy cập được COM API.";
			}
		}
		catch (Exception ex)
		{
			IsRobotConnected = false;
			StatusMessage = "Lỗi kết nối Robot: " + ex.Message;
		}
	}

	private void MHA97NtutT2()
	{
		if (!IsRobotConnected)
		{
			return;
		}
		List<string> list = (from f in ComboFilters
			where f.IsChecked
			select f.Name).ToList();
		if (list.Count != 0)
		{
			StatusMessage = "Đang đọc nội lực từ Robot...";
			List<string> list2 = Mff9Om6aCbi.GPX91jcixbp();
			if (list2.Count == 0)
			{
				list2 = Mff9Om6aCbi.yos91ymMs4T();
				if (list2.Count == 0)
				{
					StatusMessage = "Hãy chọn các cột trong Robot trước khi bấm đọc nội lực.";
					return;
				}
				StatusMessage = $"Tự động lấy {list2.Count} cột chân đế từ Robot...";
			}
			List<EtabsColumnReaction> list3 = Mff9Om6aCbi.FaA91TtOP5N(list2, list);
			RobotReactions.Clear();
			FilteredReactions.Clear();
			foreach (EtabsColumnReaction item in list3)
			{
				RobotReactions.Add(item);
				FilteredReactions.Add(item);
			}
			List<string> list4 = list3.Select((EtabsColumnReaction r) => r.Story).Distinct().ToList();
			StoryFilters.Clear();
			foreach (string item2 in list4)
			{
				StoryFilters.Add(new FilterItem
				{
					Name = item2,
					IsChecked = true
				});
			}
			StatusMessage = $"Đã tải {list3.Count} bản ghi cho {list2.Count} cột × {list.Count} tổ hợp.";
		}
		else
		{
			StatusMessage = "Hãy tick chọn ít nhất 1 tổ hợp trước khi đọc nội lực.";
		}
	}

	private void QI297cdNmca(string string_3)
	{
		if (!string.IsNullOrEmpty(string_3))
		{
			Match match = Regex.Match(string_3, "(\\d{3,4})[xX*](\\d{3,4})");
			if (match.Success && double.TryParse(match.Groups[1].Value, out var result) && double.TryParse(match.Groups[2].Value, out var result2))
			{
				BeamWidth = result;
				BeamHeight = result2;
			}
		}
	}

	private void vAa97TTjTdR()
	{
		BeamSectionDisplay = $"{BeamWidth:F0}x{BeamHeight:F0}";
	}

	private void GAe9731ADD5()
	{
		if (Mff9Om6aCbi == null || !Mff9Om6aCbi.IsConnected)
		{
			StatusMessage = "Chưa kết nối Robot.";
			return;
		}
		List<string> list = Mff9Om6aCbi.t5q91fClmvw();
		if (list.Count == 0)
		{
			StatusMessage = "Vui lòng quét chọn các Điểm (Point) cọc trên Robot để lấy nội lực.";
			return;
		}
		List<string> list2 = (from c in ComboFilters
			where c.IsChecked
			select c.Name).ToList();
		if (list2.Count != 0)
		{
			List<PileFootingPointResult> list3 = Mff9Om6aCbi.WPx911CEvIv(list, list2);
			PileCheckResults.Clear();
			double rd = BearingCapacity.Rd;
			foreach (PileFootingPointResult item in list3)
			{
				double num = item.NdMax + CheckWPile;
				double num2 = item.NdMin + CheckWPile;
				double num3 = J6397DFQOfB(item.NdMaxCombo);
				double num4 = rd * num3;
				item.RatioNen = ((!(num4 <= 0.0) && !(CheckGammaN <= 0.0)) ? (num / (num4 / CheckGammaN)) : 0.0);
				item.StatusNen = ((item.RatioNen > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
				item.StatusNho = ((num2 < 0.0) ? "BỊ NHỔ" : "KHÔNG BỊ NHỔ");
				item.StatusHieuSuat = ((!(rd <= 0.0) && !(item.RatioNen < 0.7)) ? $"TỐT ({item.RatioNen * 100.0:F0}%)" : $"LÃNG PHÍ ({item.RatioNen * 100.0:F0}%)");
				item.RatioCat = ((CheckQr <= 0.0) ? 0.0 : (item.QMax / CheckQr));
				item.StatusCat = ((item.RatioCat > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
				item.DrawingText = $"{item.PointName}\n{num:F1} kN\n{item.StatusNen}";
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
				handler.AppendLiteral("--- KIỂM TRA PHẢN LỰC CỌC TẠI ");
				handler.AppendFormatted(item.PointName);
				handler.AppendLiteral(" ---");
				stringBuilder3.AppendLine(ref handler);
				stringBuilder.AppendLine("1. THÔNG SỐ CỌC & DATA NỘI LỰC:");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
				handler.AppendLiteral("   + Lực ngang giới hạn: Qr = ");
				handler.AppendFormatted(CheckQr, "F1");
				handler.AppendLiteral(" kN");
				stringBuilder4.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(44, 1, stringBuilder2);
				handler.AppendLiteral("   + Trọng lượng cọc cộng thêm: W_pile = ");
				handler.AppendFormatted(CheckWPile, "F1");
				handler.AppendLiteral(" kN");
				stringBuilder5.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
				handler.AppendLiteral("   + Sức chịu tải thiết kế: Rd = ");
				handler.AppendFormatted(BearingCapacity.Rd, "F1");
				handler.AppendLiteral(" kN");
				stringBuilder6.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
				handler.AppendLiteral("   + Hệ số tầm quan trọng: γn = ");
				handler.AppendFormatted(CheckGammaN, "F2");
				stringBuilder7.AppendLine(ref handler);
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("2. NÉN (TẢI MAX):");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
				handler.AppendLiteral("   + Lực nén lớn nhất từ Robot (Combo ");
				handler.AppendFormatted(item.NdMaxCombo);
				handler.AppendLiteral("): P_max = ");
				handler.AppendFormatted(item.NdMax, "F1");
				handler.AppendLiteral(" kN");
				stringBuilder8.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder9 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(53, 3, stringBuilder2);
				handler.AppendLiteral("   + Tổng lực nén: N_max = P_max + W_pile = ");
				handler.AppendFormatted(item.NdMax, "F1");
				handler.AppendLiteral(" + ");
				handler.AppendFormatted(CheckWPile, "F1");
				handler.AppendLiteral(" = ");
				handler.AppendFormatted(num, "F1");
				handler.AppendLiteral(" kN");
				stringBuilder9.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder10 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(55, 2, stringBuilder2);
				handler.AppendLiteral("   + Khả năng chịu tải có xét gió: R_wind = Rd * ");
				handler.AppendFormatted(J6397DFQOfB(item.NdMaxCombo), "F1");
				handler.AppendLiteral(" = ");
				handler.AppendFormatted(rd * J6397DFQOfB(item.NdMaxCombo), "F1");
				handler.AppendLiteral(" kN");
				stringBuilder10.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder11 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
				handler.AppendLiteral("   + Sức khang nén cho phép: [R] = R_wind / γn = ");
				handler.AppendFormatted(rd * J6397DFQOfB(item.NdMaxCombo) / CheckGammaN, "F1");
				handler.AppendLiteral(" kN");
				stringBuilder11.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder12 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(31, 3, stringBuilder2);
				handler.AppendLiteral("   + Tỷ số N_max / [R] = ");
				handler.AppendFormatted(num, "F1");
				handler.AppendLiteral(" / ");
				handler.AppendFormatted((!(rd * J6397DFQOfB(item.NdMaxCombo) <= 0.0) && !(CheckGammaN <= 0.0)) ? (rd * J6397DFQOfB(item.NdMaxCombo) / CheckGammaN) : 1.0, "F1");
				handler.AppendLiteral(" = ");
				handler.AppendFormatted(item.RatioNen, "F2");
				stringBuilder12.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(30, 2, stringBuilder2);
				handler.AppendLiteral("   => Kết luận: ");
				handler.AppendFormatted(item.StatusNen);
				handler.AppendLiteral(" | Hiệu suất: ");
				handler.AppendFormatted(item.StatusHieuSuat);
				stringBuilder13.AppendLine(ref handler);
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("3. NHỔ (TẢI MIN):");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder14 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(61, 2, stringBuilder2);
				handler.AppendLiteral("   + Lực nén min từ Robot (Combo ");
				handler.AppendFormatted(item.NdMinCombo);
				handler.AppendLiteral("): P_min = ");
				handler.AppendFormatted(item.NdMin, "F1");
				handler.AppendLiteral(" kN (Âm = Bị nhổ)");
				stringBuilder14.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder15 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
				handler.AppendLiteral("   + Tổng lực nén min: N_min = P_min + W_pile = ");
				handler.AppendFormatted(num2, "F1");
				handler.AppendLiteral(" kN");
				stringBuilder15.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder16 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
				handler.AppendLiteral("   => Kết luận: ");
				handler.AppendFormatted(item.StatusNho);
				stringBuilder16.AppendLine(ref handler);
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("4. CẮT (LỰC NGANG MAX):");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder17 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(45, 2, stringBuilder2);
				handler.AppendLiteral("   + Lực ngang lớn nhất (Combo ");
				handler.AppendFormatted(item.QMaxCombo);
				handler.AppendLiteral("): Q_max = ");
				handler.AppendFormatted(item.QMax, "F1");
				handler.AppendLiteral(" kN");
				stringBuilder17.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder18 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("   + Tỷ số Q_max / Qr = ");
				handler.AppendFormatted(item.RatioCat, "F2");
				stringBuilder18.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder19 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
				handler.AppendLiteral("   => Kết luận: ");
				handler.AppendFormatted(item.StatusCat);
				stringBuilder19.AppendLine(ref handler);
				item.Details = stringBuilder.ToString();
				PileCheckResults.Add(item);
			}
			StatusMessage = $"Đã đọc và kiểm tra {PileCheckResults.Count} phản lực cọc.";
			OnPropertyChanged("PileCheckResults");
		}
		else
		{
			StatusMessage = "Vui lòng chọn Tải Trọng (Combos) bên tab 'Tải Trọng từ Robot' trước.";
		}
	}

	private void QqL97ZhMmjt()
	{
		if (Mff9Om6aCbi.IsConnected)
		{
			List<string> list = (from c in ComboFilters
				where c.IsChecked
				select c.Name).ToList();
			if (list.Count != 0)
			{
				StatusMessage = "Đang đọc hình học + phản lực từ Robot...";
				Mff9Om6aCbi.kFB918j9Gnk(out List<object> gridX, out List<object> gridY);
				GridLinesX = gridX;
				GridLinesY = gridY;
				string text = (string.IsNullOrEmpty(SelectedModelStory) ? "Base" : SelectedModelStory);
				int num = text.IndexOf('(');
				if (num > 0)
				{
					text = text.Substring(0, num).Trim();
				}
				Mff9Om6aCbi.cDU91u04enf(text, out List<object> cols, out List<object> bms, out List<object> slbs);
				EtabsColumns = cols;
				EtabsBeams = bms;
				EtabsSlabs = slbs;
				List<string> list_ = Mff9Om6aCbi.MdO91I3XHAN();
				List<PileFootingPointResult> list2 = Mff9Om6aCbi.WPx911CEvIv(list_, list);
				PileCheckResults.Clear();
				double rd = BearingCapacity.Rd;
				int num2 = 0;
				foreach (PileFootingPointResult item in list2)
				{
					if (Math.Abs(item.NdMax) >= 0.1 || !(Math.Abs(item.NdMin) < 0.1) || !(Math.Abs(item.QMax) < 0.1))
					{
						double num3 = item.NdMax + CheckWPile;
						double num4 = item.NdMin + CheckWPile;
						double num5 = J6397DFQOfB(item.NdMaxCombo);
						double num6 = rd * num5;
						item.RatioNen = ((!(num6 <= 0.0) && !(CheckGammaN <= 0.0)) ? (num3 / (num6 / CheckGammaN)) : 0.0);
						item.StatusNen = ((item.RatioNen > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
						item.StatusNho = ((num4 < 0.0) ? "BỊ NHỔ" : "KHÔNG BỊ NHỔ");
						item.StatusHieuSuat = ((!(rd <= 0.0) && !(item.RatioNen < 0.7)) ? $"TỐT ({item.RatioNen * 100.0:F0}%)" : $"LÃNG PHÍ ({item.RatioNen * 100.0:F0}%)");
						item.RatioCat = ((CheckQr <= 0.0) ? 0.0 : (item.QMax / CheckQr));
						item.StatusCat = ((item.RatioCat > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
						item.DrawingText = $"{item.PointName}\n{num3:F0} kN ({item.RatioNen * 100.0:F0}%)";
						StringBuilder stringBuilder = new StringBuilder();
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder3 = stringBuilder2;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
						handler.AppendLiteral("--- KIỂM TRA PHẢN LỰC CỌC TẠI ");
						handler.AppendFormatted(item.PointName);
						handler.AppendLiteral(" ---");
						stringBuilder3.AppendLine(ref handler);
						stringBuilder.AppendLine("1. THÔNG SỐ CỌC & DATA NỘI LỰC:");
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder4 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
						handler.AppendLiteral("   + Lực ngang giới hạn: Qr = ");
						handler.AppendFormatted(CheckQr, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder4.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder5 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(44, 1, stringBuilder2);
						handler.AppendLiteral("   + Trọng lượng cọc cộng thêm: W_pile = ");
						handler.AppendFormatted(CheckWPile, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder5.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder6 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
						handler.AppendLiteral("   + Sức chịu tải thiết kế: Rd = ");
						handler.AppendFormatted(BearingCapacity.Rd, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder6.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder7 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
						handler.AppendLiteral("   + Hệ số tầm quan trọng: γn = ");
						handler.AppendFormatted(CheckGammaN, "F2");
						stringBuilder7.AppendLine(ref handler);
						stringBuilder.AppendLine();
						stringBuilder.AppendLine("2. NÉN (TẢI MAX):");
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder8 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
						handler.AppendLiteral("   + Lực nén lớn nhất từ Robot (Combo ");
						handler.AppendFormatted(item.NdMaxCombo);
						handler.AppendLiteral("): P_max = ");
						handler.AppendFormatted(item.NdMax, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder8.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder9 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(53, 3, stringBuilder2);
						handler.AppendLiteral("   + Tổng lực nén: N_max = P_max + W_pile = ");
						handler.AppendFormatted(item.NdMax, "F1");
						handler.AppendLiteral(" + ");
						handler.AppendFormatted(CheckWPile, "F1");
						handler.AppendLiteral(" = ");
						handler.AppendFormatted(num3, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder9.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder10 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(55, 2, stringBuilder2);
						handler.AppendLiteral("   + Khả năng chịu tải có xét gió: R_wind = Rd * ");
						handler.AppendFormatted(J6397DFQOfB(item.NdMaxCombo), "F1");
						handler.AppendLiteral(" = ");
						handler.AppendFormatted(rd * J6397DFQOfB(item.NdMaxCombo), "F1");
						handler.AppendLiteral(" kN");
						stringBuilder10.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder11 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
						handler.AppendLiteral("   + Sức khang nén cho phép: [R] = R_wind / γn = ");
						handler.AppendFormatted(rd * J6397DFQOfB(item.NdMaxCombo) / CheckGammaN, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder11.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder12 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(31, 3, stringBuilder2);
						handler.AppendLiteral("   + Tỷ số N_max / [R] = ");
						handler.AppendFormatted(num3, "F1");
						handler.AppendLiteral(" / ");
						handler.AppendFormatted((!(rd * J6397DFQOfB(item.NdMaxCombo) <= 0.0) && !(CheckGammaN <= 0.0)) ? (rd * J6397DFQOfB(item.NdMaxCombo) / CheckGammaN) : 1.0, "F1");
						handler.AppendLiteral(" = ");
						handler.AppendFormatted(item.RatioNen, "F2");
						stringBuilder12.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder13 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(30, 2, stringBuilder2);
						handler.AppendLiteral("   => Kết luận: ");
						handler.AppendFormatted(item.StatusNen);
						handler.AppendLiteral(" | Hiệu suất: ");
						handler.AppendFormatted(item.StatusHieuSuat);
						stringBuilder13.AppendLine(ref handler);
						stringBuilder.AppendLine();
						stringBuilder.AppendLine("3. NHỔ (TẢI MIN):");
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder14 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(61, 2, stringBuilder2);
						handler.AppendLiteral("   + Lực nén min từ Robot (Combo ");
						handler.AppendFormatted(item.NdMinCombo);
						handler.AppendLiteral("): P_min = ");
						handler.AppendFormatted(item.NdMin, "F1");
						handler.AppendLiteral(" kN (Âm = Bị nhổ)");
						stringBuilder14.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder15 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
						handler.AppendLiteral("   + Tổng lực nén min: N_min = P_min + W_pile = ");
						handler.AppendFormatted(num4, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder15.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder16 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
						handler.AppendLiteral("   => Kết luận: ");
						handler.AppendFormatted(item.StatusNho);
						stringBuilder16.AppendLine(ref handler);
						stringBuilder.AppendLine();
						stringBuilder.AppendLine("4. CẮT (LỰC NGANG MAX):");
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder17 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(45, 2, stringBuilder2);
						handler.AppendLiteral("   + Lực ngang lớn nhất (Combo ");
						handler.AppendFormatted(item.QMaxCombo);
						handler.AppendLiteral("): Q_max = ");
						handler.AppendFormatted(item.QMax, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder17.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder18 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
						handler.AppendLiteral("   + Tỷ số Q_max / Qr = ");
						handler.AppendFormatted(item.RatioCat, "F2");
						stringBuilder18.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder19 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
						handler.AppendLiteral("   => Kết luận: ");
						handler.AppendFormatted(item.StatusCat);
						stringBuilder19.AppendLine(ref handler);
						item.Details = stringBuilder.ToString();
						PileCheckResults.Add(item);
						num2++;
					}
				}
				StatusMessage = $"Đã đọc và cập nhật {num2} cọc từ Robot.";
				OnPropertyChanged("PileCheckResults");
				SelectedCheckStory = text;
				OnPropertyChanged("RefreshEtabsCanvas");
			}
			else
			{
				StatusMessage = "Vui lòng Tick chọn ít nhất 1 Tải Trọng (Combos) bên trên.";
			}
		}
		else
		{
			StatusMessage = "Vui lòng Kết Nối Robot trước.";
		}
	}

	public void NqC97PNKc0D(string string_3)
	{
		if (Mff9Om6aCbi != null && Mff9Om6aCbi.IsConnected && !string.IsNullOrEmpty(string_3))
		{
			string text = string_3;
			int num = string_3.IndexOf('(');
			if (num > 0)
			{
				text = string_3.Substring(0, num).Trim();
			}
			Mff9Om6aCbi.cDU91u04enf(text, out List<object> cols, out List<object> bms, out List<object> slbs);
			EtabsColumns = cols;
			EtabsBeams = bms;
			EtabsSlabs = slbs;
			StatusMessage = $"Da tai hinh hoc tang {text}: {cols.Count} cot, {bms.Count} dam, {slbs.Count} san.";
			OnPropertyChanged("RefreshEtabsCanvas");
		}
	}

	private void kVo97RJKldV(FoundationBeamItem foundationBeamItem_0)
	{
		if (foundationBeamItem_0 != null && GradeBeams.Contains(foundationBeamItem_0))
		{
			GradeBeams.Remove(foundationBeamItem_0);
			StatusMessage = "Da xoa dam noi " + foundationBeamItem_0.StartNodeLabel + " - " + foundationBeamItem_0.EndNodeLabel;
		}
	}

	private void Dgt97JqHCJv(object object_12)
	{
		if (ModelFoundations.Count >= 2)
		{
			GradeBeams.Clear();
			List<FoundationCheckResult> list = ModelFoundations.ToList();
			double mv9D4HLhkTE = 0.2;
			if (!ShowBeams)
			{
				ShowBeams = true;
			}
			foreach (FoundationCheckResult UXvD4CvdO5f in list)
			{
				FoundationCheckResult foundationCheckResult = (from f2 in list
					where !(f2.Y <= UXvD4CvdO5f.Y + mv9D4HLhkTE) && Math.Abs(f2.X - UXvD4CvdO5f.X) <= mv9D4HLhkTE
					orderby f2.Y
					select f2).FirstOrDefault();
				if (foundationCheckResult != null)
				{
					GradeBeams.Add(new FoundationBeamItem
					{
						Id = $"DM{GradeBeams.Count + 1}",
						StartNodeLabel = UXvD4CvdO5f.Label,
						EndNodeLabel = foundationCheckResult.Label,
						StartX = UXvD4CvdO5f.X,
						StartY = UXvD4CvdO5f.Y,
						EndX = foundationCheckResult.X,
						EndY = foundationCheckResult.Y,
						SectionName = BeamSectionDisplay
					});
				}
				FoundationCheckResult foundationCheckResult2 = (from f2 in list
					where !(f2.X <= UXvD4CvdO5f.X + mv9D4HLhkTE) && Math.Abs(f2.Y - UXvD4CvdO5f.Y) <= mv9D4HLhkTE
					orderby f2.X
					select f2).FirstOrDefault();
				if (foundationCheckResult2 != null)
				{
					GradeBeams.Add(new FoundationBeamItem
					{
						Id = $"DM{GradeBeams.Count + 1}",
						StartNodeLabel = UXvD4CvdO5f.Label,
						EndNodeLabel = foundationCheckResult2.Label,
						StartX = UXvD4CvdO5f.X,
						StartY = UXvD4CvdO5f.Y,
						EndX = foundationCheckResult2.X,
						EndY = foundationCheckResult2.Y,
						SectionName = BeamSectionDisplay
					});
				}
			}
			StatusMessage = $"Đã tự động tạo {GradeBeams.Count} dầm móng.";
		}
		else
		{
			StatusMessage = "Cần ít nhất 2 móng để tự động nối dầm.";
		}
	}

	private double J6397DFQOfB(string string_3)
	{
		return ComboFilters.FirstOrDefault((WindComboFilterItem c) => string.Equals(c.Name, string_3, StringComparison.OrdinalIgnoreCase))?.WindMultiplier ?? 1.0;
	}

	private void Hae97bwbH39()
	{
		if (FilteredReactions.Count == 0)
		{
			StatusMessage = "Chưa có nội lực để tính toán!";
			return;
		}
		fLq979jv5Cd();
		if (!(BearingCapacity.Rd <= 0.0))
		{
			CheckResults.Clear();
			StatusMessage = "Đang tính toán bố trí cọc...";
			List<string> list = (from r in FilteredReactions
				where r.IsSelected
				select r.Label).Distinct().ToList();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			for (int num = 0; num < list.Count; num++)
			{
				dictionary[list[num]] = $"M{num + 1}";
			}
			foreach (EtabsColumnReaction item in FilteredReactions.Where((EtabsColumnReaction r) => r.IsSelected))
			{
				FoundationCheckResult foundationCheckResult = PileDesignCalculator.xxm9ARA9M9v(new FoundationCheckResult
				{
					Label = item.Label,
					EtabsUniqueName = item.UniqueName,
					EtabsLabel = item.Label,
					Combo = item.Combo,
					SubColumns = new ObservableCollection<EtabsColumnReaction> { item },
					ColGroupWidth = item.ColWidth,
					ColGroupHeight = item.ColHeight,
					X = item.X,
					Y = item.Y,
					Z = item.Z
				}, Pile, BearingCapacity, DesignParams, 0, 0, 0.0, bool_0: false, J6397DFQOfB(item.Combo));
				if (dictionary.TryGetValue(item.Label, out var value))
				{
					foundationCheckResult.Label = value;
				}
				foundationCheckResult.X = item.X;
				foundationCheckResult.Y = item.Y;
				foundationCheckResult.Z = item.Z;
				foundationCheckResult.ColWidth = item.ColWidth;
				foundationCheckResult.ColHeight = item.ColHeight;
				CheckResults.Add(foundationCheckResult);
			}
			ModelFoundations.Clear();
			foreach (FoundationCheckResult item2 in from r in CheckResults
				where r.IsPass
				group r by r.Label into g
				select g.OrderByDescending((FoundationCheckResult r) => r.PileCount).First())
			{
				ModelFoundations.Add(item2);
			}
			StatusMessage = $"Tính xong {CheckResults.Count} kết quả → {ModelFoundations.Count} móng sẽ model.";
		}
		else
		{
			StatusMessage = "Lỗi sức chịu tải! Rd đang bằng 0.";
		}
	}

	private void KLm97vSHuFJ()
	{
		if (!IsRobotConnected)
		{
			StatusMessage = "Mất kết nối Robot.";
			return;
		}
		if (string.IsNullOrEmpty(SelectedConcreteMat))
		{
			StatusMessage = "Chưa chọn vật liệu bê tông đài cọc!";
			return;
		}
		double pileCapHeight = DesignParams.PileCapHeight;
		string string_ = $"F{pileCapHeight * 1000.0:F0}_{SelectedConcreteMat}";
		Mff9Om6aCbi.yoL91ZrLCUO();
		string text = Mff9Om6aCbi.z0g91JO3RjI(string_, pileCapHeight, SelectedConcreteMat);
		if (string.IsNullOrEmpty(text))
		{
			StatusMessage = "Không thể tạo tiết diện đài. Kiểm tra vật liệu và kết nối Robot.";
			return;
		}
		if (!RobotSlabSections.Contains(text))
		{
			RobotSlabSections.Add(text);
		}
		SelectedSlabSection = text;
		StatusMessage = $"Đã tạo tiết diện đài: {text} (h = {pileCapHeight * 1000.0:F0} mm, BT: {SelectedConcreteMat})";
	}

	private void Yut97BcPPVL()
	{
		if (IsRobotConnected)
		{
			if (string.IsNullOrEmpty(SelectedBeamMat))
			{
				StatusMessage = "Chưa chọn vật liệu bê tông dầm móng!";
				return;
			}
			double beamWidth = BeamWidth;
			double beamHeight = BeamHeight;
			string string_ = $"GM_{beamWidth:F0}x{beamHeight:F0}_{SelectedBeamMat}";
			Mff9Om6aCbi.yoL91ZrLCUO();
			string text = Mff9Om6aCbi.SZa912H7KW6(string_, beamHeight / 1000.0, beamWidth / 1000.0, SelectedBeamMat);
			if (!string.IsNullOrEmpty(text))
			{
				if (!EtabsFrameSections.Contains(text))
				{
					EtabsFrameSections.Add(text);
				}
				SelectedFrameSection = text;
				StatusMessage = $"Đã tạo tiết diện dầm: {text} (b={beamWidth:F0}, h={beamHeight:F0}, BT: {SelectedBeamMat})";
			}
			else
			{
				StatusMessage = "Không thể tạo tiết diện dầm. Kiểm tra vật liệu và kết nối Robot.";
			}
		}
		else
		{
			StatusMessage = "Mất kết nối Robot.";
		}
	}

	private void diq97GhXosD()
	{
		if (IsRobotConnected)
		{
			if (string.IsNullOrEmpty(SelectedSpringProperty))
			{
				StatusMessage = "Chưa chọn Point Spring Property!";
			}
			else if (!string.IsNullOrEmpty(SelectedModelStory) && Cfd9O07XvHR.ContainsKey(SelectedModelStory))
			{
				if (ModelFoundations.Count == 0)
				{
					StatusMessage = "Không có móng nào để xuất. Hãy tính toán trước.";
					return;
				}
				double num = Cfd9O07XvHR[SelectedModelStory];
				StatusMessage = $"Đang tạo {ModelFoundations.Count} đài cọc tại {SelectedModelStory}...";
				Mff9Om6aCbi.yoL91ZrLCUO();
				Mff9Om6aCbi.RyD91rvqNK7(num);
				int num2 = 0;
				int num3 = 0;
				string string_ = ((!string.IsNullOrEmpty(SelectedFrameSection)) ? SelectedFrameSection : "");
				if (GradeBeams != null && GradeBeams.Count > 0)
				{
					foreach (FoundationBeamItem gradeBeam in GradeBeams)
					{
						if (!string.IsNullOrEmpty(Mff9Om6aCbi.Rl091XQUX5P(gradeBeam.StartX, gradeBeam.StartY, gradeBeam.EndX, gradeBeam.EndY, num, string_)))
						{
							num3++;
						}
					}
				}
				foreach (FoundationCheckResult modelFoundation in ModelFoundations)
				{
					double x = modelFoundation.X;
					double y = modelFoundation.Y;
					_ = modelFoundation.Z;
					if (modelFoundation.FoundationLayout.SlabProfile == null || modelFoundation.FoundationLayout.SlabProfile.Count < 3)
					{
						Mff9Om6aCbi.mqV91Bm5GJ8(x + modelFoundation.UserOffsetX + modelFoundation.FoundationOffsetX, y + modelFoundation.UserOffsetY + modelFoundation.FoundationOffsetY, num, modelFoundation.Ld, modelFoundation.Bd, SelectedSlabSection ?? string.Empty);
					}
					else
					{
						Mff9Om6aCbi.GQ591G3gM2X(x + modelFoundation.UserOffsetX, y + modelFoundation.UserOffsetY, num, modelFoundation.FoundationLayout.SlabProfile, SelectedSlabSection ?? string.Empty);
					}
					double double_ = 1.0;
					foreach (var pileCoordinate in modelFoundation.FoundationLayout.PileCoordinates)
					{
						Mff9Om6aCbi.Cwe916VfFg6(x + modelFoundation.UserOffsetX + pileCoordinate.X, y + modelFoundation.UserOffsetY + pileCoordinate.Y, num, SelectedSpringProperty, double_);
					}
					num2++;
				}
				if (num2 > 0 || num3 > 0)
				{
					Mff9Om6aCbi.RunAnalysis();
					string value = ((!string.IsNullOrEmpty(SelectedSlabSection)) ? ("TDDai: " + SelectedSlabSection) : "chua gan tiet dien dai");
					string value2 = ((num3 <= 0) ? "" : $" | {num3} dam mong");
					StatusMessage = $"Da model {num2} mong tai {SelectedModelStory} | Spring: {SelectedSpringProperty} | {value}{value2}.";
				}
			}
			else
			{
				StatusMessage = "Chưa chọn tầng bố trí móng!";
			}
		}
		else
		{
			StatusMessage = "Mất kết nối Robot.";
		}
	}

	private void ArX97h138KE()
	{
		AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD (Robot): Bat dau phuong thuc...");
		if (ModelFoundations.Count != 0)
		{
			StatusMessage = "Đang kết nối AutoCAD...";
			try
			{
				using AutoCadFoundationExporter autoCadFoundationExporter2 = new AutoCadFoundationExporter();
				if (!autoCadFoundationExporter2.Connect())
				{
					AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD (Robot): Connect that bai.");
					MessageBox.Show("Không thể kết nối AutoCAD. Hãy mở AutoCAD trước.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
					return;
				}
				StatusMessage = "Đang xuất dữ liệu sang AutoCAD...";
				string text = null;
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Title = "Lưu bản vẽ AutoCAD",
					Filter = "AutoCAD Drawing (*.dwg)|*.dwg",
					DefaultExt = ".dwg",
					FileName = ((!string.IsNullOrEmpty(SelectedModelStory)) ? ("MatBangMongCoc_" + SelectedModelStory + ".dwg") : "MatBangMongCoc.dwg")
				};
				if (saveFileDialog.ShowDialog() == true)
				{
					text = saveFileDialog.FileName;
				}
				if (string.IsNullOrEmpty(text))
				{
					AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD (Robot): Huy lua chon save file.");
					StatusMessage = "Đã hủy xuất AutoCAD.";
					return;
				}
				AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD (Robot): Duong dan save = " + text);
				double double_ = 300.0;
				if (string.IsNullOrEmpty(SelectedPileSection) || !SelectedPileSection.Contains("D"))
				{
					if (!string.IsNullOrEmpty(SelectedPileSection))
					{
						string[] array = SelectedPileSection.Split('x', '×');
						if (array.Length != 0 && double.TryParse(array[0], out var result))
						{
							double_ = result;
						}
					}
				}
				else
				{
					string[] array2 = SelectedPileSection.Split('x', '×', 'D');
					if (array2.Length <= 1 || !double.TryParse(array2[1], out var result2))
					{
						if (array2.Length != 0 && double.TryParse(array2[0], out var result3))
						{
							double_ = result3;
						}
					}
					else
					{
						double_ = result2;
					}
				}
				AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD (Robot): SelectedPileSection = " + SelectedPileSection + ", pileDiameter = " + double_);
				List<FoundationColumnItem> list_ = ModelFoundations.Select((FoundationCheckResult f) => new FoundationColumnItem
				{
					X = f.X,
					Y = f.Y,
					Width = f.ColWidth / 1000.0,
					Height = f.ColHeight / 1000.0
				}).ToList();
				List<FoundationBeamLine> list_2 = GradeBeams.Select((FoundationBeamItem b) => new FoundationBeamLine
				{
					X1 = b.StartX,
					Y1 = b.StartY,
					X2 = b.EndX,
					Y2 = b.EndY
				}).ToList();
				List<AutoCadGridLineDto> list = new List<AutoCadGridLineDto>();
				if (GridLinesX != null)
				{
					foreach (object item3 in GridLinesX)
					{
						if (item3 is AutoCadGridLineDto item)
						{
							list.Add(item);
						}
					}
				}
				List<AutoCadGridLineDto> list2 = new List<AutoCadGridLineDto>();
				if (GridLinesY != null)
				{
					foreach (object item4 in GridLinesY)
					{
						if (item4 is AutoCadGridLineDto item2)
						{
							list2.Add(item2);
						}
					}
				}
				if ((list.Count == 0 || list2.Count == 0) && ModelFoundations.Count > 0)
				{
					AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD (Robot): Tu dong tao luoi truc ao");
					List<double> list3 = (from x in ModelFoundations.Select((FoundationCheckResult f) => Math.Round(f.X, 3)).Distinct()
						orderby x
						select x).ToList();
					list = new List<AutoCadGridLineDto>();
					for (int num = 0; num < list3.Count; num++)
					{
						list.Add(new AutoCadGridLineDto
						{
							Name = (num + 1).ToString(),
							Value = list3[num]
						});
					}
					List<double> list4 = (from y in ModelFoundations.Select((FoundationCheckResult f) => Math.Round(f.Y, 3)).Distinct()
						orderby y
						select y).ToList();
					list2 = new List<AutoCadGridLineDto>();
					for (int num2 = 0; num2 < list4.Count; num2++)
					{
						list2.Add(new AutoCadGridLineDto
						{
							Name = ((char)(65 + num2)).ToString(),
							Value = list4[num2]
						});
					}
				}
				autoCadFoundationExporter2.eZX9oUfsugw();
				autoCadFoundationExporter2.k4S9oCmB9w6(list, list2, list_, list_2, ModelFoundations.ToList(), double_);
				if (!string.IsNullOrEmpty(text))
				{
					autoCadFoundationExporter2.SaveAs(text);
				}
				StatusMessage = "Đã xuất mặt bằng sang AutoCAD thành công.";
				MessageBox.Show("Đã xuất mặt bằng sang AutoCAD thành công.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD (Robot): Xuat AutoCAD hoan toan thanh cong.");
				return;
			}
			catch (Exception ex)
			{
				AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD (Robot): Loi xay ra", ex);
				StatusMessage = "Lỗi xuất AutoCAD: " + ex.Message;
				MessageBox.Show("Lỗi xuất AutoCAD:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		AutoCadFoundationExporter.tD99oHNvHvj("VM ExportAutoCAD (Robot): Khong co ModelFoundations de xuat.");
		MessageBox.Show("Chưa có dữ liệu móng để xuất.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void ovD97wQVDav()
	{
		StatusMessage = "Đang đọc dữ liệu từ AutoCAD...";
		Thread thread = new Thread(() =>
		{
			try
			{
				ComMessageFilter.XDD9ALUT0If();
				using AutoCadPileCapReader autoCadPileCapReader2 = new AutoCadPileCapReader();
				if (!autoCadPileCapReader2.Connect())
				{
					((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
					{
						MessageBox.Show("Không thể kết nối AutoCAD. Hãy mở AutoCAD có chứa mặt bằng.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
					}));
				}
				else
				{
					List<PileCapLayout> kbaD49GApiK = autoCadPileCapReader2.gOr9o2Uw2Tc();
					List<FoundationBeamSegment> beams = autoCadPileCapReader2.QbK9ofKIkUm();
					((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
					{
						if (kbaD49GApiK.Count != 0 || beams.Count != 0)
						{
							Ptp97Qd45re(kbaD49GApiK);
							Udp976cS6pF(beams);
							StatusMessage = $"Đã nhập AutoCAD: {kbaD49GApiK.Count} móng, {beams.Count} dầm.";
							OnPropertyChanged("ModelFoundations");
							OnPropertyChanged("GradeBeams");
							MessageBox.Show($"Đã đọc thành công {kbaD49GApiK.Count} móng, {beams.Count} dầm.", "Nhập AutoCAD", MessageBoxButton.OK, MessageBoxImage.Asterisk);
						}
						else
						{
							MessageBox.Show("Không tìm thấy dữ liệu đài cọc (Layer: HT-PILECAP) hoặc dầm móng (Layer: HT-BEAM) trong AutoCAD.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
					}));
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
				{
					StatusMessage = "Lỗi nhập AutoCAD: " + ex3.Message;
					MessageBox.Show("Lỗi nhập AutoCAD:\n" + ex3.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				}));
			}
			finally
			{
				ComMessageFilter.tvB9AC3metq();
			}
		});
		thread.SetApartmentState(ApartmentState.STA);
		thread.IsBackground = true;
		thread.Start();
	}

	private void Ptp97Qd45re(List<PileCapLayout> list_9)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		foreach (PileCapLayout guWD4clWWY5 in list_9)
		{
			FoundationCheckResult foundationCheckResult = ModelFoundations.FirstOrDefault((FoundationCheckResult m) => m.Label == guWD4clWWY5.Label);
			if (foundationCheckResult == null)
			{
				continue;
			}
			double num = guWD4clWWY5.X / 1000.0;
			double num2 = guWD4clWWY5.Y / 1000.0;
			List<(double, double)> list = new List<(double, double)>();
			foreach (Point pile in guWD4clWWY5.Piles)
			{
				Point current = pile;
				double num3 = current.X / 1000.0;
				double num4 = current.Y / 1000.0;
				list.Add((num3 - foundationCheckResult.X, num4 - foundationCheckResult.Y));
			}
			List<(double, double)> list2 = new List<(double, double)>();
			foreach (Point boundaryPoint in guWD4clWWY5.BoundaryPoints)
			{
				Point current2 = boundaryPoint;
				double num5 = current2.X / 1000.0;
				double num6 = current2.Y / 1000.0;
				list2.Add((num5 - foundationCheckResult.X, num6 - foundationCheckResult.Y));
			}
			if (foundationCheckResult.FoundationLayout != null)
			{
				foundationCheckResult.FoundationLayout.PileCoordinates = list;
				foundationCheckResult.FoundationLayout.SlabProfile = list2;
				foundationCheckResult.PileCount = list.Count;
			}
			foundationCheckResult.FoundationOffsetX = num - foundationCheckResult.X;
			foundationCheckResult.FoundationOffsetY = num2 - foundationCheckResult.Y;
			foundationCheckResult.UserOffsetX = 0.0;
			foundationCheckResult.UserOffsetY = 0.0;
			foundationCheckResult.FoundationRotation = 0.0;
		}
	}

	private void Udp976cS6pF(List<FoundationBeamSegment> list_9)
	{
		GradeBeams.Clear();
		int num = 1;
		foreach (FoundationBeamSegment item in list_9)
		{
			string sectionName = (string.IsNullOrEmpty(item.SectionName) ? $"{BeamWidth}x{BeamHeight}" : item.SectionName);
			GradeBeams.Add(new FoundationBeamItem
			{
				Id = $"B{num++}",
				StartX = item.StartX / 1000.0,
				StartY = item.StartY / 1000.0,
				EndX = item.EndX / 1000.0,
				EndY = item.EndY / 1000.0,
				SectionName = sectionName
			});
		}
	}

	private void UDv97raLvim(object object_12)
	{
		int num = 0;
		if (object_12 is DataGrid dataGrid)
		{
			foreach (FoundationBeamItem item in dataGrid.SelectedItems.Cast<FoundationBeamItem>().ToList())
			{
				item.SectionName = $"{BeamWidth}x{BeamHeight}";
				num++;
			}
		}
		else
		{
			foreach (FoundationBeamItem item2 in GradeBeams.Where((FoundationBeamItem x) => x.IsSelected))
			{
				item2.SectionName = $"{BeamWidth}x{BeamHeight}";
				num++;
			}
		}
		if (num <= 0)
		{
			MessageBox.Show("Vui lòng chọn dầm trên danh sách để cập nhật.\n(Cách chọn: Click đè và kéo thả chuột trên các dòng)", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		StatusMessage = $"Đã cập nhật tiết diện cho {num} dầm móng thành {BeamWidth}x{BeamHeight}.";
		OnPropertyChanged("GradeBeams");
		CollectionViewSource.GetDefaultView(GradeBeams).Refresh();
		OnPropertyChanged("GradeBeamsUpdated");
	}

	private void o8A97Xf1PFx()
	{
		if (MessageBox.Show("Bạn có chắc chắn muốn xóa tất cả dầm đang có trên màn hình?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			GradeBeams.Clear();
			StatusMessage = "Đã xóa toàn bộ dầm móng trên mặt bằng.";
			OnPropertyChanged("GradeBeamsUpdated");
		}
	}

	private void f7u970ciTuB()
	{
		if (MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ dữ liệu dầm móng đã nhập từ AutoCAD và khôi phục lại vị trí gốc Đài Móng từ Robot không?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		GradeBeams.Clear();
		foreach (FoundationCheckResult modelFoundation in ModelFoundations)
		{
			if (modelFoundation.FoundationOffsetX != 0.0 || modelFoundation.FoundationOffsetY != 0.0 || modelFoundation.RotationZ != 0.0 || modelFoundation.UserOffsetX != 0.0 || modelFoundation.UserOffsetY != 0.0)
			{
				modelFoundation.FoundationOffsetX = 0.0;
				modelFoundation.FoundationOffsetY = 0.0;
				modelFoundation.UserOffsetX = 0.0;
				modelFoundation.UserOffsetY = 0.0;
				modelFoundation.RotationZ = 0.0;
				if (modelFoundation.SubColumns != null && modelFoundation.SubColumns.Count > 0)
				{
					FoundationCheckResult foundationCheckResult = PileDesignCalculator.xxm9ARA9M9v(modelFoundation, Pile, BearingCapacity, DesignParams, modelFoundation.SelectedLayoutId, modelFoundation.PileCount, modelFoundation.UserRotation, modelFoundation.IsMirrored, J6397DFQOfB(modelFoundation.Combo));
					modelFoundation.FoundationLayout = foundationCheckResult.FoundationLayout;
				}
			}
		}
		StatusMessage = "Đã xóa dữ liệu AutoCAD và khôi phục mốc Robot gốc.";
		OnPropertyChanged("ModelFoundations");
		OnPropertyChanged("GradeBeams");
	}

	static TinhMongCocRobotViewModel()
	{
		akx9OJqGKXr = new List<string> { "Đất sỏi sạn", "Cát thô", "Cát vừa", "Cát mịn", "Cát bụi", "Cát pha", "Sét pha", "Sét" };
	}

	[CompilerGenerated]
	private void qG19723dlvb(object? sender, PropertyChangedEventArgs e)
	{
		BearingCapacity.Pvl = PileDesignCalculator.DZj9AP4pmOa(Pile);
	}

	[CompilerGenerated]
	private void fpp97ftORPD(object object_12)
	{
		KCm97j4Sk7X();
	}

	[CompilerGenerated]
	private void dml97IQQlqJ(object object_12)
	{
		MHA97NtutT2();
	}

	[CompilerGenerated]
	private bool jPW97yvjbQD(object object_12)
	{
		return IsRobotConnected;
	}

	[CompilerGenerated]
	private void Ugw97SlpFJv(object object_12)
	{
		tmE97x8tNiq();
	}

	[CompilerGenerated]
	private bool MNd97WINwV8(object object_12)
	{
		if (CheckResults == null)
		{
			return false;
		}
		return CheckResults.Any();
	}

	[CompilerGenerated]
	private void Obu978IRvWp(object object_12)
	{
		HvB97mdCcEt();
	}

	[CompilerGenerated]
	private void Dd0975aFaud(object object_12)
	{
		fLq979jv5Cd();
	}

	[CompilerGenerated]
	private void sNE97uZ6d6s(object object_12)
	{
		Hae97bwbH39();
	}

	[CompilerGenerated]
	private bool xVm971EEIuI(object object_12)
	{
		return FilteredReactions.Any();
	}

	[CompilerGenerated]
	private void Nm0977acXgD(object object_12)
	{
		diq97GhXosD();
	}

	[CompilerGenerated]
	private bool fkc97OxOBhd(object object_12)
	{
		return CheckResults.Any((FoundationCheckResult r) => r.IsPass);
	}

	[CompilerGenerated]
	private void bpL97qx1J8Z(object object_12)
	{
		ArX97h138KE();
	}

	[CompilerGenerated]
	private bool R7D97g4FZfD(object object_12)
	{
		return ModelFoundations.Count > 0;
	}

	[CompilerGenerated]
	private void sYx97a9Xnp0(object object_12)
	{
		ovD97wQVDav();
	}

	[CompilerGenerated]
	private void oMh97KMNF8o(object object_12)
	{
		kVo97RJKldV(object_12 as FoundationBeamItem);
	}

	[CompilerGenerated]
	private void SH697EnBH6Y(object object_12)
	{
		fNp97UIn5Lt();
	}

	[CompilerGenerated]
	private void SUv974UPRXr(object object_12)
	{
		YJn97La9vcO();
	}

	[CompilerGenerated]
	private bool KHD97oZ4yVy(object object_12)
	{
		return SoilLayers.Count > 0;
	}

	[CompilerGenerated]
	private void xRQ97kZGZl5(object object_12)
	{
		DesignParams.CalcMethod = CapacityCalculationMethod.SPT;
		fLq979jv5Cd();
	}

	[CompilerGenerated]
	private void FU797A1aVIX(object object_12)
	{
		pau97CtF4Mw();
	}

	[CompilerGenerated]
	private void yfl97Fs5SHM(object object_12)
	{
		MRW97iqVJnt();
	}

	[CompilerGenerated]
	private bool Wt197YEUQPR(object object_12)
	{
		return SptDataPoints.Count > 0;
	}

	[CompilerGenerated]
	private void Dhu97de0YP9(object object_12)
	{
		OXI97enS2jx();
	}

	[CompilerGenerated]
	private void L2Y97pkuB9Q(object object_12)
	{
		tqP97sfYqRx(ComboFilters, bool_15: true);
	}

	[CompilerGenerated]
	private void xJM97tAhxaV(object object_12)
	{
		tqP97sfYqRx(ComboFilters, bool_15: false);
	}

	[CompilerGenerated]
	private void ia997zh1ShL(object object_12)
	{
		tqP97sfYqRx(StoryFilters, bool_15: true);
	}

	[CompilerGenerated]
	private void oSO9OVIf3Wv(object object_12)
	{
		tqP97sfYqRx(StoryFilters, bool_15: false);
	}

	[CompilerGenerated]
	private void Grt9OnhGV09(object object_12)
	{
		KLm97vSHuFJ();
	}

	[CompilerGenerated]
	private bool iMv9Os9srD9(object object_12)
	{
		return IsRobotConnected;
	}

	[CompilerGenerated]
	private void doW9OHiSauS(object object_12)
	{
		Yut97BcPPVL();
	}

	[CompilerGenerated]
	private bool XXh9OUtrbu5(object object_12)
	{
		return IsRobotConnected;
	}

	[CompilerGenerated]
	private void mUj9OLVIjxd(object object_12)
	{
		Dgt97JqHCJv(null);
	}

	[CompilerGenerated]
	private void XjY9OCiXx82(object object_12)
	{
		GAe9731ADD5();
	}

	[CompilerGenerated]
	private void rWD9OiSkETg(object object_12)
	{
		QqL97ZhMmjt();
	}

	[CompilerGenerated]
	private void qEO9OexZSBl(object object_12)
	{
		o8A97Xf1PFx();
	}

	[CompilerGenerated]
	private void Gfu9Oli9WxP(object object_12)
	{
		f7u970ciTuB();
	}

	[CompilerGenerated]
	private bool U559OMfekit(EtabsColumnReaction etabsColumnReaction_0)
	{
		if (etabsColumnReaction_0.UniqueName == ((FoundationCheckResult)ESP9OyZP4Zo).EtabsUniqueName)
		{
			return etabsColumnReaction_0.Combo == ((FoundationCheckResult)ESP9OyZP4Zo).Combo;
		}
		return false;
	}

	[CompilerGenerated]
	private bool SS39O9JsEga(EtabsColumnReaction etabsColumnReaction_0)
	{
		if (etabsColumnReaction_0.UniqueName == ((FoundationCheckResult)ESP9OyZP4Zo).EtabsUniqueName)
		{
			return etabsColumnReaction_0.Combo == ((FoundationCheckResult)ESP9OyZP4Zo).Combo;
		}
		return false;
	}

	[CompilerGenerated]
	private void bx99OxoYC6Q()
	{
		try
		{
			ComMessageFilter.XDD9ALUT0If();
			using AutoCadPileCapReader autoCadPileCapReader2 = new AutoCadPileCapReader();
			if (!autoCadPileCapReader2.Connect())
			{
				((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
				{
					MessageBox.Show("Không thể kết nối AutoCAD. Hãy mở AutoCAD có chứa mặt bằng.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				}));
				return;
			}
			List<PileCapLayout> kbaD49GApiK = autoCadPileCapReader2.gOr9o2Uw2Tc();
			List<FoundationBeamSegment> beams = autoCadPileCapReader2.QbK9ofKIkUm();
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				if (kbaD49GApiK.Count != 0 || beams.Count != 0)
				{
					Ptp97Qd45re(kbaD49GApiK);
					Udp976cS6pF(beams);
					StatusMessage = $"Đã nhập AutoCAD: {kbaD49GApiK.Count} móng, {beams.Count} dầm.";
					OnPropertyChanged("ModelFoundations");
					OnPropertyChanged("GradeBeams");
					MessageBox.Show($"Đã đọc thành công {kbaD49GApiK.Count} móng, {beams.Count} dầm.", "Nhập AutoCAD", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				else
				{
					MessageBox.Show("Không tìm thấy dữ liệu đài cọc (Layer: HT-PILECAP) hoặc dầm móng (Layer: HT-BEAM) trong AutoCAD.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
			}));
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception ex3 = ex2;
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				StatusMessage = "Lỗi nhập AutoCAD: " + ex3.Message;
				MessageBox.Show("Lỗi nhập AutoCAD:\n" + ex3.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}));
		}
		finally
		{
			ComMessageFilter.tvB9AC3metq();
		}
	}

	internal static bool mddLZ06smUvCRaxVRVg1()
	{
		return lqX5te6sxOKYFkCSr6pn == null;
	}
}
