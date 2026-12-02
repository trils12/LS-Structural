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
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongbang;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class TinhmongbangViewModel : ObservableObject
{
	private class F4SVDjbVzM2Jt7IGPIFM
	{
		[CompilerGenerated]
		private double MN7bnVTEEgW;

		[CompilerGenerated]
		private double vhRbnn1iOPQ;

		private static object WPM0JJfgehNWIgewJFjF;

		public double Start
		{
			[CompilerGenerated]
			get
			{
				return MN7bnVTEEgW;
			}
			[CompilerGenerated]
			set
			{
				MN7bnVTEEgW = value;
			}
		}

		public double End
		{
			[CompilerGenerated]
			get
			{
				return vhRbnn1iOPQ;
			}
			[CompilerGenerated]
			set
			{
				vhRbnn1iOPQ = value;
			}
		}

		public F4SVDjbVzM2Jt7IGPIFM(double double_2, double double_3)
		{
			Start = double_2;
			End = double_3;
		}

		internal static bool wSD5C7fglgjCF1hjwLpZ()
		{
			return WPM0JJfgehNWIgewJFjF == null;
		}
	}

	private UIDocument eCtxHaCbueo;

	private Document wtXxHKA0wM8;

	private readonly MongBangEtabsReader OVfxHEM38Xo;

	private readonly RobotApiConnector T5FxH4h2ex7;

	private List<BeamEtabsForceSet> RBmxHoofoNV = new List<BeamEtabsForceSet>();

	private readonly ContinuousFootingHandler Yf3xHkjjv5Q;

	private readonly ExternalEvent hTNxHAKDgy4;

	[CompilerGenerated]
	private readonly ICommand UftxHFe77Ls;

	[CompilerGenerated]
	private readonly ICommand ewExHYhFtvf;

	[CompilerGenerated]
	private readonly ICommand FvaxHd10G40;

	[CompilerGenerated]
	private readonly ICommand LxGxHpu5mpC;

	[CompilerGenerated]
	private readonly ICommand NPwxHteN2lL;

	[CompilerGenerated]
	private readonly ICommand fJSxHztZ5MA;

	[CompilerGenerated]
	private readonly ICommand OZbxUVeAm7x;

	[CompilerGenerated]
	private readonly ICommand K4yxUnSTRgm;

	[CompilerGenerated]
	private readonly ICommand JDPxUswm90d;

	[CompilerGenerated]
	private readonly ICommand RoJxUHLbFrX;

	[CompilerGenerated]
	private readonly ICommand t7rxUUr0bPp;

	[CompilerGenerated]
	private readonly ICommand e3CxULDbaUF;

	[CompilerGenerated]
	private ICommand F1ZxUCWZUkX;

	[CompilerGenerated]
	private readonly ICommand OrLxUibjZfn;

	[CompilerGenerated]
	private readonly ICommand K9pxUeHd89b;

	[CompilerGenerated]
	private readonly ICommand eVvxUlFHmKp;

	[CompilerGenerated]
	private readonly ICommand B2fxUMZkRH5;

	[CompilerGenerated]
	private readonly ICommand hptxU9HC5Pk;

	[CompilerGenerated]
	private readonly ICommand zUQxUx5bLRv;

	[CompilerGenerated]
	private readonly ObservableCollection<EtabsForceResult> tnVxUmaefgZ = new ObservableCollection<EtabsForceResult>();

	[CompilerGenerated]
	private readonly ObservableCollection<EtabsBeamForceItem> gg5xUj8FaWF = new ObservableCollection<EtabsBeamForceItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> Y6kxUNg8x62 = new ObservableCollection<string> { "ETABS", "SAFE" };

	private double BcYxUcL0min = 50.0;

	private double GQRxUT0l0QN = 50.0;

	private double O8AxU3kLTnv = 1.2;

	private double q2IxUZO2ZQg = 1.2;

	[CompilerGenerated]
	private readonly List<string> MGmxUPTtec5 = new List<string>
	{
		"B15", "B20", "B22.5", "B25", "B30", "B35", "B40", "B45", "B50", "B55",
		"B60"
	};

	[CompilerGenerated]
	private readonly List<string> oJtxUR6JlQO = new List<string> { "CB300-V", "CB400-V", "CB500-V" };

	private string eXsxUJ9Fuqo = "B25";

	private string SinxUDsl60K = "CB400-V";

	[CompilerGenerated]
	private readonly ObservableCollection<CheckableItem> Y4AxUb9Rotl;

	[CompilerGenerated]
	private readonly ObservableCollection<SlabDesignResult> JwdxUvsIUTR = new ObservableCollection<SlabDesignResult>();

	private string ng4xUBTgIyN = "B25";

	private string WUQxUGwFSgN = "CB400-V";

	private string YLAxUh6776a = "CB240-T";

	private double NIMxUwFWOt5 = 45.0;

	private string qEuxUQSAjE8 = "1.1";

	private string n8lxU60Sb49;

	private string UkVxUrI6IHD;

	[CompilerGenerated]
	private readonly ObservableCollection<SlabComboSelectionItem> bv8xUXXImMG = new ObservableCollection<SlabComboSelectionItem>();

	private string U9UxU0qhw4a;

	private string nbwxU2USZ4d;

	private bool UPxxUf2Pp6q = true;

	[CompilerGenerated]
	private readonly ObservableCollection<GradeBeamBatchItem> bCIxUIIOZJ2 = new ObservableCollection<GradeBeamBatchItem>();

	private GradeBeamBatchItem cWAxUyEfh35;

	private string dvXxUSsc4j5 = "ETABS";

	private ObservableCollection<AnalysisProcessItem> QnIxUWjOeFF = new ObservableCollection<AnalysisProcessItem>();

	private AnalysisProcessItem qlexU8WPDgZ;

	private bool OUrxU54mPOT;

	private string SmsxUuncGUa;

	private string vFExU1XyqpK;

	[CompilerGenerated]
	private readonly ObservableCollection<string> QLmxU71GMZt = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> sVPxUOeRecE = new ObservableCollection<string>();

	private string JKsxUqPcKMU;

	private string gyUxUg9N0sV;

	private string WfsxUaHdKyR;

	private string l19xUKfVIo5;

	private string X91xUEw0Hto;

	private bool YtdxU40xxd0;

	private string sIaxUoJFWi1;

	[CompilerGenerated]
	private readonly ObservableCollection<string> P1fxUk0bRne = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> FNGxUAeTUPf = new ObservableCollection<string>();

	private string TXIxUFi1nlI;

	private string oEixUYPYHb6;

	private string rOIxUdW1GKq;

	private bool JGdxUpg3BM7 = true;

	private bool lWyxUtDYGcE = true;

	private bool OoQxUzqU2aH = true;

	private bool N6oxLV8FPw2 = true;

	private bool LOSxLnOPI7A = true;

	private bool ArixLs5MrVy = true;

	private bool hvpxLHUmVAe;

	private bool VwSxLU0sTOA;

	private bool v7uxLLVqmu9;

	private bool aARxLCUM0Ti;

	private bool IvBxLiNvrqs;

	private bool vT9xLetMikU = true;

	private bool M87xLlMeNMC = true;

	private bool f5fxLM4WMU5 = true;

	private bool SLxxL9S9VXW;

	private bool R9nxLxljoby;

	private bool mPDxLmNR8WW;

	private bool LwNxLjILH8R;

	private ContinuousFootingProfile JqUxLNRmEEE;

	[CompilerGenerated]
	private readonly Array cWbxLcBiUaG = Enum.GetValues(typeof(FootingAlignmentMode));

	[CompilerGenerated]
	private EventHandler cFjxLTWddKo;

	[CompilerGenerated]
	private List<dynamic> ldOxL3BNQ87 = new List<object>();

	[CompilerGenerated]
	private List<dynamic> YqHxLZg7r5S = new List<object>();

	[CompilerGenerated]
	private List<dynamic> PfvxLPu67GI = new List<object>();

	[CompilerGenerated]
	private List<dynamic> N7XxLR6mR4j = new List<object>();

	[CompilerGenerated]
	private List<dynamic> IFKxLJb1x3o = new List<object>();

	[CompilerGenerated]
	private List<dynamic> vSxxLDpw8de = new List<object>();

	private bool sObxLbtGcyL = true;

	private bool jmrxLv6Nuib = true;

	private bool YltxLBmZ55W = true;

	[CompilerGenerated]
	private readonly ObservableCollection<string> sZ5xLGj9jYW = new ObservableCollection<string>();

	private string t3DxLhv43Uc;

	private double QanxLwFchNI = 150.0;

	private List<dynamic> t1sxLQnliJB = new List<object>();

	[CompilerGenerated]
	private ObservableCollection<StripFootingOnCanvas> uhMxL6pMf0U = new ObservableCollection<StripFootingOnCanvas>();

	[CompilerGenerated]
	private List<JointPad> pLMxLr8psuf = new List<JointPad>();

	private int vd3xLX173NS;

	[CompilerGenerated]
	private readonly List<string> PwuxL0vACw4 = new List<string> { "Nhập thủ công", "Theo Rtc / S_max", "Theo CT Bowles" };

	private double HmcxL2OMpTn = 200.0;

	private double QFTxLfMKyHN = 8.0;

	private double nmKxLIylvsq = 2.5;

	private double zHrxLy0xi1O = 10000.0;

	private bool oDhxLSfK3Om = true;

	private double ku8xLWW1P0j;

	private int gV3xL8RTEJU = -1;

	[CompilerGenerated]
	private Action yVtxL5YNEla;

	private bool lmYxLurcWj1;

	internal static object wJ2DVA6CUaCPPC2feJYE;

	public ICommand ScanProcessesCommand
	{
		[CompilerGenerated]
		get
		{
			return UftxHFe77Ls;
		}
	}

	public ICommand ConnectEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return ewExHYhFtvf;
		}
	}

	public ICommand LoadEtabsDataCommand
	{
		[CompilerGenerated]
		get
		{
			return FvaxHd10G40;
		}
	}

	public ICommand ExportToEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return LxGxHpu5mpC;
		}
	}

	public ICommand ConnectRobotCommand
	{
		[CompilerGenerated]
		get
		{
			return NPwxHteN2lL;
		}
	}

	public ICommand LoadRobotDataCommand
	{
		[CompilerGenerated]
		get
		{
			return fJSxHztZ5MA;
		}
	}

	public ICommand ExportToRobotCommand
	{
		[CompilerGenerated]
		get
		{
			return OZbxUVeAm7x;
		}
	}

	public ICommand ExportAutoCADCommand
	{
		[CompilerGenerated]
		get
		{
			return K4yxUnSTRgm;
		}
	}

	public ICommand ImportAutoCADCommand
	{
		[CompilerGenerated]
		get
		{
			return JDPxUswm90d;
		}
	}

	public ICommand ClearAutoCADDataCommand
	{
		[CompilerGenerated]
		get
		{
			return RoJxUHLbFrX;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return t7rxUUr0bPp;
		}
	}

	public ICommand ApplyToSelectedFootingCommand
	{
		[CompilerGenerated]
		get
		{
			return e3CxULDbaUF;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return F1ZxUCWZUkX;
		}
		[CompilerGenerated]
		set
		{
			F1ZxUCWZUkX = value;
		}
	}

	public ICommand ImportCapStripsCommand
	{
		[CompilerGenerated]
		get
		{
			return OrLxUibjZfn;
		}
	}

	public ICommand CalculateGradeBeamSteelCommand
	{
		[CompilerGenerated]
		get
		{
			return K9pxUeHd89b;
		}
	}

	public ICommand SyncEtabsStripForcesCommand
	{
		[CompilerGenerated]
		get
		{
			return eVvxUlFHmKp;
		}
	}

	public ICommand SyncEtabsBeamForcesCommand
	{
		[CompilerGenerated]
		get
		{
			return B2fxUMZkRH5;
		}
	}

	public ICommand SaveSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return hptxU9HC5Pk;
		}
	}

	public ICommand LoadSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return zUQxUx5bLRv;
		}
	}

	public ObservableCollection<EtabsForceResult> EtabsStripForces
	{
		[CompilerGenerated]
		get
		{
			return tnVxUmaefgZ;
		}
	}

	public ObservableCollection<EtabsBeamForceItem> EtabsBeamForces
	{
		[CompilerGenerated]
		get
		{
			return gg5xUj8FaWF;
		}
	}

	public ObservableCollection<string> AvailableSoftwares
	{
		[CompilerGenerated]
		get
		{
			return Y6kxUNg8x62;
		}
	}

	public double CapCoverTop
	{
		get
		{
			return BcYxUcL0min;
		}
		set
		{
			BcYxUcL0min = value;
			OnPropertyChanged("CapCoverTop");
		}
	}

	public double CapCoverBot
	{
		get
		{
			return GQRxUT0l0QN;
		}
		set
		{
			GQRxUT0l0QN = value;
			OnPropertyChanged("CapCoverBot");
		}
	}

	public double CapSafetyFactorTop
	{
		get
		{
			return O8AxU3kLTnv;
		}
		set
		{
			O8AxU3kLTnv = value;
			OnPropertyChanged("CapSafetyFactorTop");
		}
	}

	public double CapSafetyFactorBot
	{
		get
		{
			return q2IxUZO2ZQg;
		}
		set
		{
			q2IxUZO2ZQg = value;
			OnPropertyChanged("CapSafetyFactorBot");
		}
	}

	public List<string> ConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return MGmxUPTtec5;
		}
	}

	public List<string> RebarGrades
	{
		[CompilerGenerated]
		get
		{
			return oJtxUR6JlQO;
		}
	}

	public string SelectedCapConcreteGrade
	{
		get
		{
			return eXsxUJ9Fuqo;
		}
		set
		{
			eXsxUJ9Fuqo = value;
			OnPropertyChanged("SelectedCapConcreteGrade");
		}
	}

	public string SelectedCapRebarGrade
	{
		get
		{
			return SinxUDsl60K;
		}
		set
		{
			SinxUDsl60K = value;
			OnPropertyChanged("SelectedCapRebarGrade");
		}
	}

	public ObservableCollection<CheckableItem> AllowedRebarDiameters
	{
		[CompilerGenerated]
		get
		{
			return Y4AxUb9Rotl;
		}
	}

	public ObservableCollection<SlabDesignResult> CapStripDesignResults
	{
		[CompilerGenerated]
		get
		{
			return JwdxUvsIUTR;
		}
	}

	public string SelectedBeamMat
	{
		get
		{
			return ng4xUBTgIyN;
		}
		set
		{
			ng4xUBTgIyN = value;
			OnPropertyChanged("SelectedBeamMat");
		}
	}

	public string SelectedBeamLongRebarGrade
	{
		get
		{
			return WUQxUGwFSgN;
		}
		set
		{
			WUQxUGwFSgN = value;
			OnPropertyChanged("SelectedBeamLongRebarGrade");
		}
	}

	public string SelectedBeamStirrupRebarGrade
	{
		get
		{
			return YLAxUh6776a;
		}
		set
		{
			YLAxUh6776a = value;
			OnPropertyChanged("SelectedBeamStirrupRebarGrade");
		}
	}

	public double GradeBeamCover
	{
		get
		{
			return NIMxUwFWOt5;
		}
		set
		{
			NIMxUwFWOt5 = value;
			OnPropertyChanged("GradeBeamCover");
		}
	}

	public string BeamSafetyFactor
	{
		get
		{
			return qEuxUQSAjE8;
		}
		set
		{
			qEuxUQSAjE8 = value;
			OnPropertyChanged("BeamSafetyFactor");
		}
	}

	public string SelectedBeamUlsCombo
	{
		get
		{
			return n8lxU60Sb49;
		}
		set
		{
			n8lxU60Sb49 = value;
			OnPropertyChanged("SelectedBeamUlsCombo");
			RBmxHoofoNV?.Clear();
		}
	}

	public string SelectedSlabUlsCombo
	{
		get
		{
			return UkVxUrI6IHD;
		}
		set
		{
			UkVxUrI6IHD = value;
			OnPropertyChanged("SelectedSlabUlsCombo");
		}
	}

	public ObservableCollection<SlabComboSelectionItem> AvailableSlabUlsCombos
	{
		[CompilerGenerated]
		get
		{
			return bv8xUXXImMG;
		}
	}

	public string SelectedBeamSlsCombo
	{
		get
		{
			return U9UxU0qhw4a;
		}
		set
		{
			U9UxU0qhw4a = value;
			OnPropertyChanged("SelectedBeamSlsCombo");
			RBmxHoofoNV?.Clear();
		}
	}

	public string SelectedBeamSlsLongCombo
	{
		get
		{
			return nbwxU2USZ4d;
		}
		set
		{
			nbwxU2USZ4d = value;
			OnPropertyChanged("SelectedBeamSlsLongCombo");
			RBmxHoofoNV?.Clear();
		}
	}

	public bool AutoCheckCrack
	{
		get
		{
			return UPxxUf2Pp6q;
		}
		set
		{
			UPxxUf2Pp6q = value;
			OnPropertyChanged("AutoCheckCrack");
		}
	}

	public ObservableCollection<GradeBeamBatchItem> GradeBeamDesignResults
	{
		[CompilerGenerated]
		get
		{
			return bCIxUIIOZJ2;
		}
	}

	public GradeBeamBatchItem SelectedGradeBeamResult
	{
		get
		{
			return cWAxUyEfh35;
		}
		set
		{
			cWAxUyEfh35 = value;
			OnPropertyChanged("SelectedGradeBeamResult");
		}
	}

	public ObservableCollection<string> EtabsConcreteMatNames => Materials;

	public ObservableCollection<string> AllComboNames => ReactionCombos;

	public string TargetSoftware
	{
		get
		{
			return dvXxUSsc4j5;
		}
		set
		{
			dvXxUSsc4j5 = value;
			OnPropertyChanged("TargetSoftware");
			WUQxs4xqHcJ(null);
		}
	}

	public ObservableCollection<AnalysisProcessItem> RunningInstances
	{
		get
		{
			return QnIxUWjOeFF;
		}
		set
		{
			QnIxUWjOeFF = value;
			OnPropertyChanged("RunningInstances");
		}
	}

	public AnalysisProcessItem SelectedInstance
	{
		get
		{
			return qlexU8WPDgZ;
		}
		set
		{
			qlexU8WPDgZ = value;
			OnPropertyChanged("SelectedInstance");
		}
	}

	public bool IsEtabsConnected
	{
		get
		{
			return OUrxU54mPOT;
		}
		set
		{
			OUrxU54mPOT = value;
			OnPropertyChanged("IsEtabsConnected");
		}
	}

	public string ConnectedEtabsFile
	{
		get
		{
			return SmsxUuncGUa;
		}
		set
		{
			SmsxUuncGUa = value;
			OnPropertyChanged("ConnectedEtabsFile");
		}
	}

	public string StatusMessage
	{
		get
		{
			return vFExU1XyqpK;
		}
		set
		{
			vFExU1XyqpK = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public ObservableCollection<string> Stories
	{
		[CompilerGenerated]
		get
		{
			return QLmxU71GMZt;
		}
	}

	public ObservableCollection<string> Materials
	{
		[CompilerGenerated]
		get
		{
			return sVPxUOeRecE;
		}
	}

	public string SelectedStory
	{
		get
		{
			return WfsxUaHdKyR;
		}
		set
		{
			WfsxUaHdKyR = value;
			OnPropertyChanged("SelectedStory");
			RBmxHoofoNV?.Clear();
		}
	}

	public string SelectedExportStory
	{
		get
		{
			return l19xUKfVIo5;
		}
		set
		{
			l19xUKfVIo5 = value;
			OnPropertyChanged("SelectedExportStory");
		}
	}

	public string SelectedMaterial
	{
		get
		{
			return X91xUEw0Hto;
		}
		set
		{
			X91xUEw0Hto = value;
			OnPropertyChanged("SelectedMaterial");
		}
	}

	public bool IsRobotConnected
	{
		get
		{
			return YtdxU40xxd0;
		}
		set
		{
			YtdxU40xxd0 = value;
			OnPropertyChanged("IsRobotConnected");
		}
	}

	public string ConnectedRobotFile
	{
		get
		{
			return sIaxUoJFWi1;
		}
		set
		{
			sIaxUoJFWi1 = value;
			OnPropertyChanged("ConnectedRobotFile");
		}
	}

	public ObservableCollection<string> RobotStories
	{
		[CompilerGenerated]
		get
		{
			return P1fxUk0bRne;
		}
	}

	public ObservableCollection<string> RobotMaterials
	{
		[CompilerGenerated]
		get
		{
			return FNGxUAeTUPf;
		}
	}

	public string SelectedRobotStory
	{
		get
		{
			return TXIxUFi1nlI;
		}
		set
		{
			TXIxUFi1nlI = value;
			OnPropertyChanged("SelectedRobotStory");
		}
	}

	public string SelectedRobotExportStory
	{
		get
		{
			return oEixUYPYHb6;
		}
		set
		{
			oEixUYPYHb6 = value;
			OnPropertyChanged("SelectedRobotExportStory");
		}
	}

	public string SelectedRobotMaterial
	{
		get
		{
			return rOIxUdW1GKq;
		}
		set
		{
			rOIxUdW1GKq = value;
			OnPropertyChanged("SelectedRobotMaterial");
		}
	}

	public bool ShowGrid
	{
		get
		{
			return JGdxUpg3BM7;
		}
		set
		{
			JGdxUpg3BM7 = value;
			OnPropertyChanged("ShowGrid");
		}
	}

	public bool ShowColumns
	{
		get
		{
			return lWyxUtDYGcE;
		}
		set
		{
			lWyxUtDYGcE = value;
			OnPropertyChanged("ShowColumns");
		}
	}

	public bool ShowBeams
	{
		get
		{
			return OoQxUzqU2aH;
		}
		set
		{
			OoQxUzqU2aH = value;
			OnPropertyChanged("ShowBeams");
		}
	}

	public bool ShowSlabs
	{
		get
		{
			return N6oxLV8FPw2;
		}
		set
		{
			N6oxLV8FPw2 = value;
			OnPropertyChanged("ShowSlabs");
		}
	}

	public bool ShowFootingSlab
	{
		get
		{
			return LOSxLnOPI7A;
		}
		set
		{
			LOSxLnOPI7A = value;
			OnPropertyChanged("ShowFootingSlab");
		}
	}

	public bool ShowFootingBeam
	{
		get
		{
			return ArixLs5MrVy;
		}
		set
		{
			ArixLs5MrVy = value;
			OnPropertyChanged("ShowFootingBeam");
		}
	}

	public bool ShowBeamRebar
	{
		get
		{
			return hvpxLHUmVAe;
		}
		set
		{
			hvpxLHUmVAe = value;
			OnPropertyChanged("ShowBeamRebar");
		}
	}

	public bool ShowBeamRebarLong
	{
		get
		{
			return VwSxLU0sTOA;
		}
		set
		{
			VwSxLU0sTOA = value;
			OnPropertyChanged("ShowBeamRebarLong");
		}
	}

	public bool ShowBeamRebarStir
	{
		get
		{
			return v7uxLLVqmu9;
		}
		set
		{
			v7uxLLVqmu9 = value;
			OnPropertyChanged("ShowBeamRebarStir");
		}
	}

	public bool ShowCapRebarTop
	{
		get
		{
			return aARxLCUM0Ti;
		}
		set
		{
			aARxLCUM0Ti = value;
			OnPropertyChanged("ShowCapRebarTop");
		}
	}

	public bool ShowCapRebarBot
	{
		get
		{
			return IvBxLiNvrqs;
		}
		set
		{
			IvBxLiNvrqs = value;
			OnPropertyChanged("ShowCapRebarBot");
		}
	}

	public bool ShowBeamLabels
	{
		get
		{
			return vT9xLetMikU;
		}
		set
		{
			vT9xLetMikU = value;
			OnPropertyChanged("ShowBeamLabels");
		}
	}

	public bool ShowBeamSections
	{
		get
		{
			return M87xLlMeNMC;
		}
		set
		{
			M87xLlMeNMC = value;
			OnPropertyChanged("ShowBeamSections");
		}
	}

	public bool IsPlacingMode
	{
		get
		{
			return f5fxLM4WMU5;
		}
		set
		{
			f5fxLM4WMU5 = value;
			OnPropertyChanged("IsPlacingMode");
			if (value)
			{
				zRfxsKNrW6b("IsPlacingMode");
			}
		}
	}

	public bool IsTwoPointMode
	{
		get
		{
			return SLxxL9S9VXW;
		}
		set
		{
			SLxxL9S9VXW = value;
			OnPropertyChanged("IsTwoPointMode");
			if (value)
			{
				zRfxsKNrW6b("IsTwoPointMode");
			}
		}
	}

	public bool IsColumnSweepMode
	{
		get
		{
			return R9nxLxljoby;
		}
		set
		{
			R9nxLxljoby = value;
			OnPropertyChanged("IsColumnSweepMode");
			if (value)
			{
				zRfxsKNrW6b("IsColumnSweepMode");
			}
		}
	}

	public bool IsColumnToFootingMode
	{
		get
		{
			return mPDxLmNR8WW;
		}
		set
		{
			mPDxLmNR8WW = value;
			OnPropertyChanged("IsColumnToFootingMode");
			if (value)
			{
				zRfxsKNrW6b("IsColumnToFootingMode");
			}
		}
	}

	public bool IsJoinMode
	{
		get
		{
			return LwNxLjILH8R;
		}
		set
		{
			LwNxLjILH8R = value;
			OnPropertyChanged("IsJoinMode");
			if (value)
			{
				zRfxsKNrW6b("IsJoinMode");
			}
		}
	}

	public ContinuousFootingProfile Profile
	{
		get
		{
			return JqUxLNRmEEE;
		}
		set
		{
			JqUxLNRmEEE = value;
			OnPropertyChanged("Profile");
		}
	}

	public Array AlignmentModes
	{
		[CompilerGenerated]
		get
		{
			return cWbxLcBiUaG;
		}
	}

	public List<dynamic> GridLinesX
	{
		[CompilerGenerated]
		get
		{
			return ldOxL3BNQ87;
		}
		[CompilerGenerated]
		set
		{
			ldOxL3BNQ87 = value;
		}
	}

	public List<dynamic> GridLinesY
	{
		[CompilerGenerated]
		get
		{
			return YqHxLZg7r5S;
		}
		[CompilerGenerated]
		set
		{
			YqHxLZg7r5S = value;
		}
	}

	public List<dynamic> Columns
	{
		[CompilerGenerated]
		get
		{
			return PfvxLPu67GI;
		}
		[CompilerGenerated]
		set
		{
			PfvxLPu67GI = value;
		}
	}

	public List<dynamic> Beams
	{
		[CompilerGenerated]
		get
		{
			return N7XxLR6mR4j;
		}
		[CompilerGenerated]
		set
		{
			N7XxLR6mR4j = value;
		}
	}

	public List<dynamic> Slabs
	{
		[CompilerGenerated]
		get
		{
			return IFKxLJb1x3o;
		}
		[CompilerGenerated]
		set
		{
			IFKxLJb1x3o = value;
		}
	}

	public List<dynamic> RefColumns
	{
		[CompilerGenerated]
		get
		{
			return vSxxLDpw8de;
		}
		[CompilerGenerated]
		set
		{
			vSxxLDpw8de = value;
		}
	}

	public bool ShowRefColumns
	{
		get
		{
			return sObxLbtGcyL;
		}
		set
		{
			sObxLbtGcyL = value;
			OnPropertyChanged("ShowRefColumns");
		}
	}

	public bool ShowColumnForceP
	{
		get
		{
			return jmrxLv6Nuib;
		}
		set
		{
			jmrxLv6Nuib = value;
			OnPropertyChanged("ShowColumnForceP");
		}
	}

	public bool ShowRequiredArea
	{
		get
		{
			return YltxLBmZ55W;
		}
		set
		{
			YltxLBmZ55W = value;
			OnPropertyChanged("ShowRequiredArea");
		}
	}

	public ObservableCollection<string> ReactionCombos
	{
		[CompilerGenerated]
		get
		{
			return sZ5xLGj9jYW;
		}
	}

	public string SelectedReactionCombo
	{
		get
		{
			return t3DxLhv43Uc;
		}
		set
		{
			t3DxLhv43Uc = value;
			OnPropertyChanged("SelectedReactionCombo");
		}
	}

	public double SoilBearingCapacity
	{
		get
		{
			return QanxLwFchNI;
		}
		set
		{
			QanxLwFchNI = value;
			OnPropertyChanged("SoilBearingCapacity");
		}
	}

	public ObservableCollection<StripFootingOnCanvas> TempFootings
	{
		[CompilerGenerated]
		get
		{
			return uhMxL6pMf0U;
		}
		[CompilerGenerated]
		set
		{
			uhMxL6pMf0U = value;
		}
	}

	public List<JointPad> JointPads
	{
		[CompilerGenerated]
		get
		{
			return pLMxLr8psuf;
		}
		[CompilerGenerated]
		set
		{
			pLMxLr8psuf = value;
		}
	}

	public int SelectedKsMethodIndex
	{
		get
		{
			return vd3xLX173NS;
		}
		set
		{
			vd3xLX173NS = value;
			OnPropertyChanged("SelectedKsMethodIndex");
			OnPropertyChanged("IsManualKs");
			OnPropertyChanged("ShowRtcInput");
			OnPropertyChanged("ShowSettlementInput");
			OnPropertyChanged("ShowSFInput");
			pTaxsEmvIuF();
		}
	}

	public List<string> KsMethods
	{
		[CompilerGenerated]
		get
		{
			return PwuxL0vACw4;
		}
	}

	public double BearingCapacityRtc
	{
		get
		{
			return HmcxL2OMpTn;
		}
		set
		{
			HmcxL2OMpTn = value;
			OnPropertyChanged("BearingCapacityRtc");
			pTaxsEmvIuF();
		}
	}

	public double ExpectedSettlementS
	{
		get
		{
			return QFTxLfMKyHN;
		}
		set
		{
			QFTxLfMKyHN = value;
			OnPropertyChanged("ExpectedSettlementS");
			pTaxsEmvIuF();
		}
	}

	public double BowlesSafetyFactor
	{
		get
		{
			return nmKxLIylvsq;
		}
		set
		{
			nmKxLIylvsq = value;
			OnPropertyChanged("BowlesSafetyFactor");
			pTaxsEmvIuF();
		}
	}

	public bool IsManualKs => SelectedKsMethodIndex == 0;

	public bool ShowRtcInput => SelectedKsMethodIndex > 0;

	public bool ShowSettlementInput => SelectedKsMethodIndex == 1;

	public bool ShowSFInput => SelectedKsMethodIndex == 2;

	public double KsSubgrade
	{
		get
		{
			return zHrxLy0xi1O;
		}
		set
		{
			zHrxLy0xi1O = value;
			OnPropertyChanged("KsSubgrade");
		}
	}

	public bool ShouldReleaseBase
	{
		get
		{
			return oDhxLSfK3Om;
		}
		set
		{
			oDhxLSfK3Om = value;
			OnPropertyChanged("ShouldReleaseBase");
		}
	}

	public double ExportZOffset
	{
		get
		{
			return ku8xLWW1P0j;
		}
		set
		{
			ku8xLWW1P0j = value;
			OnPropertyChanged("ExportZOffset");
		}
	}

	public int SelectedFootingIndex
	{
		get
		{
			return gV3xL8RTEJU;
		}
		set
		{
			gV3xL8RTEJU = value;
			OnPropertyChanged("SelectedFootingIndex");
		}
	}

	public Action CloseRequested
	{
		[CompilerGenerated]
		get
		{
			return yVtxL5YNEla;
		}
		[CompilerGenerated]
		set
		{
			yVtxL5YNEla = value;
		}
	}

	public event EventHandler OnEtabsDataLoaded
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = cFjxLTWddKo;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref cFjxLTWddKo, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = cFjxLTWddKo;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref cFjxLTWddKo, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public TinhmongbangViewModel(UIDocument uidocument_0)
	{
		eCtxHaCbueo = uidocument_0;
		wtXxHKA0wM8 = uidocument_0.Document;
		OVfxHEM38Xo = new MongBangEtabsReader();
		T5FxH4h2ex7 = new RobotApiConnector();
		JqUxLNRmEEE = new ContinuousFootingProfile();
		Yf3xHkjjv5Q = new ContinuousFootingHandler();
		hTNxHAKDgy4 = ExternalEvent.Create(Yf3xHkjjv5Q);
		ewExHYhFtvf = new RelayCommand(l2vxsovy7cV);
		FvaxHd10G40 = new RelayCommand(zlyxskX1Y1J);
		LxGxHpu5mpC = new RelayCommand(RdGxsAKqhHp);
		UftxHFe77Ls = new RelayCommand(WUQxs4xqHcJ);
		WUQxs4xqHcJ(null);
		Profile = new ContinuousFootingProfile
		{
			B = 1200.0,
			H = 300.0,
			Bd = 300.0,
			Hd = 600.0
		};
		NPwxHteN2lL = new RelayCommand(jGFxsFp9nsN);
		fJSxHztZ5MA = new RelayCommand(mRWxsY9p9nS);
		OZbxUVeAm7x = new RelayCommand(jD2xsd6kgfI);
		K4yxUnSTRgm = new RelayCommand(gI0xspo76PI);
		JDPxUswm90d = new RelayCommand(c48xstjibuE);
		RoJxUHLbFrX = new RelayCommand(BHMxszdbcAm);
		t7rxUUr0bPp = new RelayCommand(NVCxHV4WR2O, CanApply);
		e3CxULDbaUF = new RelayCommand(Um4xHsqRtL9, ziIxHUDE0eJ);
		CloseCommand = new RelayCommand(jXkxHLFutve);
		Y4AxUb9Rotl = new ObservableCollection<CheckableItem>
		{
			new CheckableItem
			{
				Name = "D10",
				IsChecked = false
			},
			new CheckableItem
			{
				Name = "D12",
				IsChecked = false
			},
			new CheckableItem
			{
				Name = "D14",
				IsChecked = true
			},
			new CheckableItem
			{
				Name = "D16",
				IsChecked = true
			},
			new CheckableItem
			{
				Name = "D18",
				IsChecked = true
			},
			new CheckableItem
			{
				Name = "D20",
				IsChecked = true
			},
			new CheckableItem
			{
				Name = "D22",
				IsChecked = true
			},
			new CheckableItem
			{
				Name = "D25",
				IsChecked = true
			},
			new CheckableItem
			{
				Name = "D28",
				IsChecked = true
			},
			new CheckableItem
			{
				Name = "D32",
				IsChecked = true
			}
		};
		OrLxUibjZfn = new RelayCommand((object object_2) =>
		{
			lmexHc918bl();
		});
		K9pxUeHd89b = new RelayCommand((object object_2) =>
		{
			yiIxHbfR1S6();
		});
		eVvxUlFHmKp = new RelayCommand((object object_2) =>
		{
			RRTxHT0Abrv();
		});
		B2fxUMZkRH5 = new RelayCommand((object object_2) =>
		{
			d9KxH33akxL();
		});
		hptxU9HC5Pk = new RelayCommand((object object_2) =>
		{
			FQ2xHWL68pB();
		});
		zUQxUx5bLRv = new RelayCommand((object object_2) =>
		{
			WyhxH8OfJuD();
		});
	}

	private void zRfxsKNrW6b(string string_22)
	{
		if (string_22 != "IsPlacingMode" && f5fxLM4WMU5)
		{
			f5fxLM4WMU5 = false;
			OnPropertyChanged("IsPlacingMode");
		}
		if (string_22 != "IsTwoPointMode" && SLxxL9S9VXW)
		{
			SLxxL9S9VXW = false;
			OnPropertyChanged("IsTwoPointMode");
		}
		if (string_22 != "IsColumnSweepMode" && R9nxLxljoby)
		{
			R9nxLxljoby = false;
			OnPropertyChanged("IsColumnSweepMode");
		}
		if (string_22 != "IsColumnToFootingMode" && mPDxLmNR8WW)
		{
			mPDxLmNR8WW = false;
			OnPropertyChanged("IsColumnToFootingMode");
		}
		if (string_22 != "IsJoinMode" && LwNxLjILH8R)
		{
			LwNxLjILH8R = false;
			OnPropertyChanged("IsJoinMode");
		}
	}

	private void pTaxsEmvIuF()
	{
		if (SelectedKsMethodIndex != 1)
		{
			if (SelectedKsMethodIndex == 2)
			{
				KsSubgrade = Math.Round(40.0 * nmKxLIylvsq * HmcxL2OMpTn, 0);
			}
		}
		else if (QFTxLfMKyHN > 0.0)
		{
			KsSubgrade = Math.Round(HmcxL2OMpTn / (QFTxLfMKyHN / 100.0), 0);
		}
	}

	private void WUQxs4xqHcJ(object object_2)
	{
		try
		{
			List<AnalysisProcessItem> list = new List<AnalysisProcessItem>();
			Process[] processesByName = Process.GetProcessesByName(TargetSoftware);
			foreach (Process process in processesByName)
			{
				try
				{
					string text = process.MainWindowTitle;
					if (string.IsNullOrWhiteSpace(text))
					{
						text = TargetSoftware;
					}
					list.Add(new AnalysisProcessItem
					{
						Pid = process.Id,
						Title = text
					});
				}
				catch
				{
				}
			}
			RunningInstances = new ObservableCollection<AnalysisProcessItem>(list);
			if (RunningInstances.Count <= 0)
			{
				SelectedInstance = null;
			}
			else
			{
				SelectedInstance = RunningInstances[0];
			}
		}
		catch
		{
		}
	}

	private void l2vxsovy7cV(object object_2)
	{
		try
		{
			IsEtabsConnected = false;
			if (!OVfxHEM38Xo.Connect(TargetSoftware, SelectedInstance?.Pid))
			{
				MessageBox.Show("Khong the ket noi " + TargetSoftware + ". Vui long kiem tra lai.", "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			if (TargetSoftware == "SAFE")
			{
				OVfxHEM38Xo.nmixVtg6v45();
			}
			ConnectedEtabsFile = OVfxHEM38Xo.qpOxVF7f9mc();
			List<string> list = OVfxHEM38Xo.UNgxVYxfdad();
			Stories.Clear();
			foreach (string item in list)
			{
				Stories.Add(item);
			}
			if (Stories.Count > 0)
			{
				SelectedStory = Stories[0];
				SelectedExportStory = Stories[0];
			}
			List<string> list2 = OVfxHEM38Xo.FgIxVdxRGKq();
			Materials.Clear();
			foreach (string item2 in list2)
			{
				Materials.Add(item2);
			}
			if (Materials.Count > 0)
			{
				SelectedMaterial = Materials[0];
				SelectedBeamMat = Materials[0];
			}
			List<string> list3 = OVfxHEM38Xo.qlaxVkRcsEv();
			ReactionCombos.Clear();
			AvailableSlabUlsCombos.Clear();
			foreach (string item3 in list3)
			{
				ReactionCombos.Add(item3);
				AvailableSlabUlsCombos.Add(new SlabComboSelectionItem
				{
					Name = item3,
					IsSelected = (item3.ToUpper().Contains("BAO") || item3.ToUpper().Contains("ULS"))
				});
			}
			if (ReactionCombos.Count > 0)
			{
				SelectedReactionCombo = ReactionCombos.FirstOrDefault((string c) => c.ToUpper().Contains("ULS") || c.ToUpper().Contains("BAO")) ?? ReactionCombos[0];
				SelectedBeamUlsCombo = ReactionCombos.FirstOrDefault((string c) => c.ToUpper().Contains("ULS") || c.ToUpper().Contains("BAO")) ?? ReactionCombos[0];
				SelectedBeamSlsCombo = ReactionCombos.FirstOrDefault((string c) => c.ToUpper().Contains("SLS1") || (c.ToUpper().Contains("SLS") && !c.ToUpper().Contains("LONG")) || c.ToUpper().Contains("TC") || c.ToUpper().Contains("NGAN")) ?? ReactionCombos[0];
				SelectedBeamSlsLongCombo = ReactionCombos.FirstOrDefault((string c) => c.ToUpper().Contains("LONG") || c.ToUpper().Contains("SLS2") || c.ToUpper().Contains("DH") || c.ToUpper().Contains("DAI")) ?? ReactionCombos[0];
				SelectedSlabUlsCombo = ReactionCombos.FirstOrDefault((string c) => c.ToUpper().Contains("ULS") || c.ToUpper().Contains("BAO")) ?? ReactionCombos[0];
			}
			IsEtabsConnected = true;
			MessageBox.Show("Ket noi " + TargetSoftware + " thanh cong!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi ket noi " + TargetSoftware + ": " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void zlyxskX1Y1J(object object_2)
	{
		if (!IsEtabsConnected || string.IsNullOrEmpty(SelectedStory))
		{
			return;
		}
		try
		{
			if (!string.IsNullOrEmpty(SelectedReactionCombo))
			{
				t1sxLQnliJB = OVfxHEM38Xo.jAoxVA73xvZ(SelectedReactionCombo);
			}
			OVfxHEM38Xo.C3sxVzq0OH8(SelectedStory, out List<object> gridX, out List<object> gridY, out List<object> columns, out List<object> beams, out List<object> slabs, out List<object> refColumns);
			List<object> list = new List<object>();
			foreach (dynamic item in columns)
			{
				double p = 0.0;
				foreach (dynamic item2 in t1sxLQnliJB)
				{
					if (Math.Abs(item.X - item2.X) < 0.1 && Math.Abs(item.Y - item2.Y) < 0.1)
					{
						p = item2.P;
						break;
					}
				}
				list.Add(new
				{
					Name = (object)item.Name,
					X = (object)item.X,
					Y = (object)item.Y,
					Width = (object)item.Width,
					Height = (object)item.Height,
					Angle = (object)item.Angle,
					P = p
				});
			}
			List<object> list2 = new List<object>();
			foreach (dynamic item3 in refColumns)
			{
				double p2 = 0.0;
				foreach (dynamic item4 in t1sxLQnliJB)
				{
					if (Math.Abs(item3.X - item4.X) < 0.1 && Math.Abs(item3.Y - item4.Y) < 0.1)
					{
						p2 = item4.P;
						break;
					}
				}
				list2.Add(new
				{
					Name = (object)item3.Name,
					X = (object)item3.X,
					Y = (object)item3.Y,
					Width = (object)item3.Width,
					Height = (object)item3.Height,
					Angle = (object)item3.Angle,
					Story = (object)item3.Story,
					P = p2
				});
			}
			GridLinesX = gridX;
			GridLinesY = gridY;
			Columns = list;
			Beams = beams;
			Slabs = slabs;
			RefColumns = list2;
			if (SelectedStory != JKsxUqPcKMU)
			{
				TempFootings.Clear();
				JointPads.Clear();
				JKsxUqPcKMU = SelectedStory;
			}
			string text = $"Tang: {SelectedStory}\nLuoi X: {gridX.Count} | Luoi Y: {gridY.Count}\nCot: {columns.Count} | Dam: {beams.Count} | San: {slabs.Count}";
			if (gridX.Count == 0 && gridY.Count == 0 && columns.Count == 0 && beams.Count == 0)
			{
				MessageBox.Show("Khong tai duoc du lieu tu ETABS cho tang '" + SelectedStory + "'.\n\n" + text, "Canh bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else
			{
				MessageBox.Show("Tai du lieu ETABS thanh cong!\n\n" + text, "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			cFjxLTWddKo?.Invoke(this, EventArgs.Empty);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi tai du lieu ETABS:\n" + ex.Message + "\n\nStack:\n" + ex.StackTrace, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void RdGxsAKqhHp(object object_2)
	{
		if (IsEtabsConnected && TempFootings.Count != 0)
		{
			try
			{
				string string_ = SelectedMaterial ?? "4000Psi";
				string text = SelectedExportStory ?? SelectedStory;
				int value = OVfxHEM38Xo.jtZxnscYxEl(text, TempFootings.ToList(), Profile.H, string_, KsSubgrade, Profile.Bd, Profile.Hd, ExportZOffset);
				int num = 0;
				if (ShouldReleaseBase && text == "Base")
				{
					num = OVfxHEM38Xo.mABxnUUjH5p();
				}
				string text2 = $"Da xuat {value} mong bang vao ETABS thanh cong!";
				if (!(KsSubgrade <= 0.0))
				{
					text2 += $"\nHe so nen Ks = {KsSubgrade:F0} kN/m3 da gan.";
				}
				if (num > 0)
				{
					text2 += $"\nDa giai phong {num} nut Base ve tu do.";
				}
				MessageBox.Show(text2, "Thanh cong", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Loi xuat ETABS: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Chua co mong bang de xuat, hoac ETABS chua ket noi.", "Loi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void jGFxsFp9nsN(object object_2)
	{
		try
		{
			if (!T5FxH4h2ex7.Connect())
			{
				return;
			}
			ConnectedRobotFile = T5FxH4h2ex7.HRnxsHabOd6();
			List<string> list = T5FxH4h2ex7.hKVxsU1qxPf();
			RobotStories.Clear();
			foreach (string item in list)
			{
				RobotStories.Add(item);
			}
			if (RobotStories.Count > 0)
			{
				SelectedRobotStory = RobotStories[0];
				SelectedRobotExportStory = RobotStories[0];
			}
			List<string> list2 = T5FxH4h2ex7.s0txsLATLDj();
			RobotMaterials.Clear();
			foreach (string item2 in list2)
			{
				RobotMaterials.Add(item2);
			}
			if (RobotMaterials.Count > 0)
			{
				SelectedRobotMaterial = RobotMaterials[0];
			}
			IsRobotConnected = true;
			MessageBox.Show("Kết nối Robot Structural thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi kết nối Robot: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void mRWxsY9p9nS(object object_2)
	{
		if (!IsRobotConnected || string.IsNullOrEmpty(SelectedRobotStory))
		{
			return;
		}
		try
		{
			T5FxH4h2ex7.bYDxsC1xXJw(SelectedRobotStory, out List<object> gridX, out List<object> gridY, out List<object> columns, out List<object> beams, out List<object> slabs, out List<object> refColumns);
			GridLinesX = gridX;
			GridLinesY = gridY;
			Columns = columns;
			Beams = beams;
			Slabs = slabs;
			RefColumns = refColumns;
			if (SelectedRobotStory != gyUxUg9N0sV)
			{
				TempFootings.Clear();
				JointPads.Clear();
				gyUxUg9N0sV = SelectedRobotStory;
			}
			string text = $"Tầng: {SelectedRobotStory}\nLưới X: {gridX.Count} | Lưới Y: {gridY.Count}\nCột: {columns.Count} | Dầm: {beams.Count} | Sàn: {slabs.Count}";
			if (gridX.Count != 0 || gridY.Count != 0 || columns.Count != 0 || beams.Count != 0)
			{
				MessageBox.Show("Tải dữ liệu Robot thành công!\n\n" + text, "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show("Không tải được dữ liệu từ Robot cho tầng '" + SelectedRobotStory + "'.\n\n" + text, "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			cFjxLTWddKo?.Invoke(this, EventArgs.Empty);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi tải dữ liệu Robot:\n" + ex.Message + "\n\nStack:\n" + ex.StackTrace, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void jD2xsd6kgfI(object object_2)
	{
		if (!IsRobotConnected || TempFootings.Count == 0)
		{
			MessageBox.Show("Chưa có móng băng để xuất, hoặc Robot chưa kết nối.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		try
		{
			string string_ = SelectedRobotMaterial ?? "B25";
			string string_2 = SelectedRobotExportStory ?? SelectedRobotStory;
			int value = T5FxH4h2ex7.w8uxsignL6Q(string_2, TempFootings.ToList(), Profile.H, string_, KsSubgrade, Profile.Bd, Profile.Hd, ExportZOffset);
			string text = $"Đã xuất {value} móng băng (Bản & Dầm) vào Robot thành công!";
			if (KsSubgrade > 0.0)
			{
				text += $"\nHệ số nền Kz = {KsSubgrade:F0} kN/m3 đã gán cho Bản móng.";
			}
			MessageBox.Show(text, "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi xuất Robot: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void gI0xspo76PI(object object_2)
	{
		if (TempFootings.Count != 0 || GridLinesX.Count != 0 || GridLinesY.Count != 0)
		{
			try
			{
				using AutoCadConnector autoCadConnector = new AutoCadConnector();
				if (!autoCadConnector.Connect())
				{
					MessageBox.Show("Không thể kết nối AutoCAD. Hãy mở AutoCAD lên trước.", "Lỗi CAD", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
				else
				{
					autoCadConnector.u2WxV5fmcOr(GridLinesX, GridLinesY, Columns, TempFootings);
					MessageBox.Show("Đã trích lưới, cột và móng băng sang AutoCAD để bạn vẽ/Sửa lại bản móng bằng Polyline.\nSau khi sửa xong lưới, vui lòng ấn 'Nhập CAD' để dựng.", "Hoàn Hành", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi AutoCAD: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Chưa có dữ liệu để xuất sang AutoCAD.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void c48xstjibuE(object object_2)
	{
		try
		{
			using AutoCadConnector autoCadConnector = new AutoCadConnector();
			if (!autoCadConnector.Connect())
			{
				MessageBox.Show("Không thể kết nối AutoCAD. Hãy mở AutoCAD lên trước.", "Lỗi CAD", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			autoCadConnector.gcaxVu1RWpr(out var list_);
			if (list_.Count > 0)
			{
				TempFootings.Clear();
				foreach (StripFootingOnCanvas item in list_)
				{
					TempFootings.Add(item);
				}
				MessageBox.Show($"Đã đọc thành công {list_.Count} đoạn móng từ AutoCAD.", "Hoàn Thành", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show("Không tìm thấy Polyline (Bản móng) nào trên layer HT-STRIPFOOTING, hoặc Line trên layer HT-BEAM.", "Không có dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi Nhập AutoCAD: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void BHMxszdbcAm(object object_2)
	{
		if (MessageBox.Show("Bạn có muốn xóa dữ liệu CAD và vẽ lại từ mặt bằng ETABS?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			TempFootings.Clear();
			MessageBox.Show("Đã xóa dữ liệu móng. Vui lòng bấm các nút 'Ghép / Joins' hoặc load lại tầng", "Hoàn tất", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void NVCxHV4WR2O(object object_2)
	{
		if (TempFootings.Count != 0)
		{
			fVaxHntZevh((UIApplication uiapplication_0) =>
			{
				wtXxHKA0wM8 = (eCtxHaCbueo = uiapplication_0.ActiveUIDocument).Document;
				new ContinuousFootingModeler(wtXxHKA0wM8);
			});
		}
	}

	private void fVaxHntZevh(Action<UIApplication> action_1)
	{
		Yf3xHkjjv5Q.ferxnM2TgxT(action_1);
		hTNxHAKDgy4.Raise();
	}

	private bool CanApply(object obj)
	{
		return TempFootings.Count > 0;
	}

	private void Um4xHsqRtL9(object object_2)
	{
		if (SelectedFootingIndex >= 0 && SelectedFootingIndex < TempFootings.Count)
		{
			YQNxHHaKCh1(new List<int> { SelectedFootingIndex });
		}
	}

	public void YQNxHHaKCh1(IEnumerable<int> ienumerable_0)
	{
		foreach (int item in ienumerable_0)
		{
			if (item < 0 || item >= TempFootings.Count)
			{
				continue;
			}
			StripFootingOnCanvas stripFootingOnCanvas = TempFootings[item];
			if (stripFootingOnCanvas.BeamLine != null && stripFootingOnCanvas.BeamLine.Count >= 2)
			{
				stripFootingOnCanvas.Profile = Profile.Clone();
				double num = stripFootingOnCanvas.Profile.B / 1000.0 / 2.0;
				double num2 = stripFootingOnCanvas.Profile.E / 1000.0;
				if (stripFootingOnCanvas.FrameLine == null || stripFootingOnCanvas.FrameLine.Count < 2)
				{
					return;
				}
				double x = stripFootingOnCanvas.FrameLine[0].X;
				double y = stripFootingOnCanvas.FrameLine[0].Y;
				double x2 = stripFootingOnCanvas.FrameLine[stripFootingOnCanvas.FrameLine.Count - 1].X;
				double y2 = stripFootingOnCanvas.FrameLine[stripFootingOnCanvas.FrameLine.Count - 1].Y;
				double num3 = x2 - x;
				double num4 = y2 - y;
				double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
				if (!(num5 >= 0.01))
				{
					return;
				}
				double num6 = num3 / num5;
				double num7 = num4 / num5;
				double num8 = 0.0 - num7;
				double num9 = num6;
				double num10 = x + num8 * num2;
				double num11 = y + num9 * num2;
				double num12 = x2 + num8 * num2;
				double num13 = y2 + num9 * num2;
				num10 -= num6 * num;
				num11 -= num7 * num;
				num12 += num6 * num;
				num13 += num7 * num;
				stripFootingOnCanvas.BeamLine.Clear();
				stripFootingOnCanvas.BeamLine.Add(new StripCoordinate(num10, num11));
				stripFootingOnCanvas.BeamLine.Add(new StripCoordinate(num12, num13));
				new List<List<StripCoordinate>>();
				stripFootingOnCanvas.SlabProfiles.Clear();
				double x3 = num10 + num8 * num;
				double y3 = num11 + num9 * num;
				double x4 = num10 - num8 * num;
				double y4 = num11 - num9 * num;
				double x5 = num12 - num8 * num;
				double y5 = num13 - num9 * num;
				double x6 = num12 + num8 * num;
				double y6 = num13 + num9 * num;
				stripFootingOnCanvas.SlabProfiles.Add(new List<StripCoordinate>
				{
					new StripCoordinate(x3, y3),
					new StripCoordinate(x4, y4),
					new StripCoordinate(x5, y5),
					new StripCoordinate(x6, y6)
				});
			}
		}
		OnPropertyChanged("TempFootings");
	}

	private bool ziIxHUDE0eJ(object object_2)
	{
		if (SelectedFootingIndex < 0)
		{
			return false;
		}
		return SelectedFootingIndex < TempFootings.Count;
	}

	private void jXkxHLFutve(object object_2)
	{
		CloseRequested?.Invoke();
	}

	public void gvKxHCSFYXm(string string_22, double double_11, bool bool_23)
	{
		foreach (StripFootingOnCanvas tempFooting in TempFootings)
		{
			if (tempFooting.GridName == string_22)
			{
				return;
			}
		}
		double num = 0.15;
		double num2 = Profile.B / 1000.0;
		double num3 = Profile.E / 1000.0;
		double num4 = num2 / 2.0;
		List<double> list = new List<double>();
		List<object> list2 = new List<object>();
		foreach (dynamic column in Columns)
		{
			list2.Add(column);
		}
		foreach (dynamic refColumn in RefColumns)
		{
			list2.Add(refColumn);
		}
		foreach (dynamic item in list2)
		{
			double num5 = (double)item.X;
			double num6 = (double)item.Y;
			if (!bool_23)
			{
				if (Math.Abs(num6 - double_11) < num)
				{
					list.Add(num5);
				}
			}
			else if (Math.Abs(num5 - double_11) < num)
			{
				list.Add(num6);
			}
		}
		list = (from v in list.Select((double v) => Math.Round(v, 3)).Distinct()
			orderby v
			select v).ToList();
		if (list.Count < 2)
		{
			return;
		}
		for (int num7 = 0; num7 < list.Count - 1; num7++)
		{
			double num8 = list[num7];
			double num9 = list[num7 + 1];
			double num10 = num8;
			double num11 = num9;
			if (num7 == 0)
			{
				num10 -= num4;
			}
			if (num7 == list.Count - 2)
			{
				num11 += num4;
			}
			StripFootingOnCanvas stripFootingOnCanvas = new StripFootingOnCanvas
			{
				GridName = string_22,
				SegmentIndex = num7,
				Profile = Profile.Clone()
			};
			if (bool_23)
			{
				double num12 = (stripFootingOnCanvas.CenterX = double_11 + num3);
				stripFootingOnCanvas.CenterY = (num8 + num9) / 2.0;
				stripFootingOnCanvas.StartX = double_11;
				stripFootingOnCanvas.StartY = num8;
				stripFootingOnCanvas.EndX = double_11;
				stripFootingOnCanvas.EndY = num9;
				List<StripCoordinate> list3 = new List<StripCoordinate>();
				list3.Add(new StripCoordinate(num12 - num4, num10));
				list3.Add(new StripCoordinate(num12 + num4, num10));
				list3.Add(new StripCoordinate(num12 + num4, num11));
				list3.Add(new StripCoordinate(num12 - num4, num11));
				stripFootingOnCanvas.SlabProfiles.Add(list3);
				stripFootingOnCanvas.BeamLine.Add(new StripCoordinate(num12, num10));
				stripFootingOnCanvas.BeamLine.Add(new StripCoordinate(num12, num11));
				stripFootingOnCanvas.FrameLine.Add(new StripCoordinate(double_11, num8));
				stripFootingOnCanvas.FrameLine.Add(new StripCoordinate(double_11, num9));
			}
			else
			{
				double num14 = double_11 + num3;
				stripFootingOnCanvas.CenterX = (num8 + num9) / 2.0;
				stripFootingOnCanvas.CenterY = num14;
				stripFootingOnCanvas.StartX = num8;
				stripFootingOnCanvas.StartY = double_11;
				stripFootingOnCanvas.EndX = num9;
				stripFootingOnCanvas.EndY = double_11;
				List<StripCoordinate> list4 = new List<StripCoordinate>();
				list4.Add(new StripCoordinate(num10, num14 - num4));
				list4.Add(new StripCoordinate(num11, num14 - num4));
				list4.Add(new StripCoordinate(num11, num14 + num4));
				list4.Add(new StripCoordinate(num10, num14 + num4));
				stripFootingOnCanvas.SlabProfiles.Add(list4);
				stripFootingOnCanvas.BeamLine.Add(new StripCoordinate(num10, num14));
				stripFootingOnCanvas.BeamLine.Add(new StripCoordinate(num11, num14));
				stripFootingOnCanvas.FrameLine.Add(new StripCoordinate(num8, double_11));
				stripFootingOnCanvas.FrameLine.Add(new StripCoordinate(num9, double_11));
			}
			TempFootings.Add(stripFootingOnCanvas);
		}
	}

	public void CMvxHiRjyp9()
	{
		TempFootings.Clear();
		JointPads.Clear();
		if (Beams == null || Beams.Count == 0)
		{
			return;
		}
		double num = Profile.E / 1000.0;
		for (int i = 0; i < Beams.Count; i++)
		{
			dynamic val = Beams[i];
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			string gridName = $"GM{i + 1}";
			try
			{
				num2 = (double)val.StartX;
				num3 = (double)val.StartY;
				num4 = (double)val.EndX;
				num5 = (double)val.EndY;
				if (!string.IsNullOrEmpty((string)val.Name))
				{
					gridName = (string)val.Name;
				}
			}
			catch
			{
				continue;
			}
			double num6 = yMLxHlOSwg7(num2, num3, num4, num5);
			double num7 = num6 / 1000.0 / 2.0;
			double num8 = num4 - num2;
			double num9 = num5 - num3;
			double num10 = Math.Sqrt(num8 * num8 + num9 * num9);
			if (!(num10 < 0.01))
			{
				double num11 = num8 / num10;
				double num12 = num9 / num10;
				double num13 = 0.0 - num12;
				double num14 = num11;
				double num15 = num2 + num13 * num;
				double num16 = num3 + num14 * num;
				double num17 = num4 + num13 * num;
				double num18 = num5 + num14 * num;
				double num19 = num15 - num11 * num7;
				double num20 = num16 - num12 * num7;
				double num21 = num17 + num11 * num7;
				double num22 = num18 + num12 * num7;
				double x = num19 + num13 * num7;
				double y = num20 + num14 * num7;
				double x2 = num19 - num13 * num7;
				double y2 = num20 - num14 * num7;
				double x3 = num21 - num13 * num7;
				double y3 = num22 - num14 * num7;
				double x4 = num21 + num13 * num7;
				double y4 = num22 + num14 * num7;
				StripFootingOnCanvas stripFootingOnCanvas = new StripFootingOnCanvas
				{
					GridName = gridName,
					SegmentIndex = 0,
					CenterX = (num2 + num4) / 2.0,
					CenterY = (num3 + num5) / 2.0,
					StartX = num2,
					StartY = num3,
					EndX = num4,
					EndY = num5,
					Profile = Profile.Clone()
				};
				stripFootingOnCanvas.Profile.B = num6;
				List<StripCoordinate> list = new List<StripCoordinate>();
				list.Add(new StripCoordinate(x, y));
				list.Add(new StripCoordinate(x2, y2));
				list.Add(new StripCoordinate(x3, y3));
				list.Add(new StripCoordinate(x4, y4));
				stripFootingOnCanvas.SlabProfiles.Add(list);
				stripFootingOnCanvas.BeamLine.Add(new StripCoordinate(num19, num20));
				stripFootingOnCanvas.BeamLine.Add(new StripCoordinate(num21, num22));
				stripFootingOnCanvas.FrameLine.Add(new StripCoordinate(num2, num3));
				stripFootingOnCanvas.FrameLine.Add(new StripCoordinate(num4, num5));
				TempFootings.Add(stripFootingOnCanvas);
			}
		}
		fpDxHjbYlDH();
		OnPropertyChanged("TempFootings");
	}

	public void XlxxHecnkRR(double double_11, double double_12, double double_13, double double_14)
	{
		VpMxHMY178n(double_11, double_12, double_13, double_14);
	}

	private double yMLxHlOSwg7(double double_11, double double_12, double double_13, double double_14)
	{
		if (SoilBearingCapacity > 0.0)
		{
			double num = double_13 - double_11;
			double num2 = double_14 - double_12;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (num3 >= 0.01)
			{
				double num4 = 0.0;
				foreach (dynamic column in Columns)
				{
					try
					{
						double num5 = (double)column.X;
						double num6 = (double)column.Y;
						double num7 = Math.Abs(num2 * num5 - num * num6 + double_13 * double_12 - double_14 * double_11) / num3;
						double num8 = (num5 - double_11) * num + (num6 - double_12) * num2;
						if (num7 < 0.5 && num8 >= -0.1 && num8 <= num3 * num3 + 0.1)
						{
							double num9 = (double)column.P;
							if (num9 > 0.0)
							{
								num4 += num9;
							}
						}
					}
					catch
					{
					}
				}
				if (num4 <= 0.0)
				{
					return Profile.B;
				}
				return Math.Max(Math.Ceiling(num4 / SoilBearingCapacity / num3 * 10.0) * 100.0, Profile.B);
			}
			return Profile.B;
		}
		return Profile.B;
	}

	private void VpMxHMY178n(double double_11, double double_12, double double_13, double double_14)
	{
		double num = yMLxHlOSwg7(double_11, double_12, double_13, double_14);
		double num2 = num / 1000.0;
		double num3 = Profile.E / 1000.0;
		double num4 = num2 / 2.0;
		bool flag;
		double num5;
		double num6;
		double num7;
		double num8;
		if (flag = Math.Abs(double_11 - double_13) < Math.Abs(double_12 - double_14))
		{
			num5 = (double_11 + double_13) / 2.0;
			num6 = num5 + num3;
			num7 = Math.Min(double_12, double_14);
			num8 = Math.Max(double_12, double_14);
		}
		else
		{
			num5 = (double_12 + double_14) / 2.0;
			num6 = num5 + num3;
			num7 = Math.Min(double_11, double_13);
			num8 = Math.Max(double_11, double_13);
		}
		if (Math.Abs(num8 - num7) >= 0.01)
		{
			StripFootingOnCanvas stripFootingOnCanvas = new StripFootingOnCanvas
			{
				GridName = $"P({num7:F1},{num8:F1})",
				SegmentIndex = 0,
				Profile = Profile.Clone()
			};
			stripFootingOnCanvas.Profile.B = num;
			if (flag)
			{
				stripFootingOnCanvas.CenterX = num6;
				stripFootingOnCanvas.CenterY = (num7 + num8) / 2.0;
				stripFootingOnCanvas.StartX = num6;
				stripFootingOnCanvas.StartY = num7;
				stripFootingOnCanvas.EndX = num6;
				stripFootingOnCanvas.EndY = num8;
				List<StripCoordinate> list = new List<StripCoordinate>();
				list.Add(new StripCoordinate(num6 - num4, num7));
				list.Add(new StripCoordinate(num6 + num4, num7));
				list.Add(new StripCoordinate(num6 + num4, num8));
				list.Add(new StripCoordinate(num6 - num4, num8));
				stripFootingOnCanvas.SlabProfiles.Add(list);
				stripFootingOnCanvas.BeamLine.Add(new StripCoordinate(num6, num7));
				stripFootingOnCanvas.BeamLine.Add(new StripCoordinate(num6, num8));
				stripFootingOnCanvas.FrameLine.Add(new StripCoordinate(num5, num7));
				stripFootingOnCanvas.FrameLine.Add(new StripCoordinate(num5, num8));
			}
			else
			{
				stripFootingOnCanvas.CenterX = (num7 + num8) / 2.0;
				stripFootingOnCanvas.CenterY = num6;
				stripFootingOnCanvas.StartX = num7;
				stripFootingOnCanvas.StartY = num6;
				stripFootingOnCanvas.EndX = num8;
				stripFootingOnCanvas.EndY = num6;
				List<StripCoordinate> list2 = new List<StripCoordinate>();
				list2.Add(new StripCoordinate(num7, num6 - num4));
				list2.Add(new StripCoordinate(num8, num6 - num4));
				list2.Add(new StripCoordinate(num8, num6 + num4));
				list2.Add(new StripCoordinate(num7, num6 + num4));
				stripFootingOnCanvas.SlabProfiles.Add(list2);
				stripFootingOnCanvas.BeamLine.Add(new StripCoordinate(num7, num6));
				stripFootingOnCanvas.BeamLine.Add(new StripCoordinate(num8, num6));
				stripFootingOnCanvas.FrameLine.Add(new StripCoordinate(num7, num5));
				stripFootingOnCanvas.FrameLine.Add(new StripCoordinate(num8, num5));
			}
			TempFootings.Add(stripFootingOnCanvas);
		}
	}

	public void V82xH9BZ9sh(double double_11, double double_12, double double_13, double double_14, string string_22 = null, bool bool_23 = true, bool bool_24 = true)
	{
		double num = yMLxHlOSwg7(double_11, double_12, double_13, double_14);
		double num2 = num / 1000.0 / 2.0;
		double num3 = double_13 - double_11;
		double num4 = double_14 - double_12;
		double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
		if (num5 >= 0.01)
		{
			double num6 = num3 / num5;
			double num7 = num4 / num5;
			double num8 = 0.0 - num7;
			double num9 = num6;
			double num10 = Profile.E / 1000.0;
			double num11 = double_11 + num8 * num10;
			double num12 = double_12 + num9 * num10;
			double num13 = double_13 + num8 * num10;
			double num14 = double_14 + num9 * num10;
			double num15 = (bool_23 ? (num11 - num6 * num2) : num11);
			double num16 = (bool_23 ? (num12 - num7 * num2) : num12);
			double num17 = ((!bool_24) ? num13 : (num13 + num6 * num2));
			double num18 = ((!bool_24) ? num14 : (num14 + num7 * num2));
			double x = num15 + num8 * num2;
			double y = num16 + num9 * num2;
			double x2 = num15 - num8 * num2;
			double y2 = num16 - num9 * num2;
			double x3 = num17 - num8 * num2;
			double y3 = num18 - num9 * num2;
			double x4 = num17 + num8 * num2;
			double y4 = num18 + num9 * num2;
			StripFootingOnCanvas stripFootingOnCanvas = new StripFootingOnCanvas
			{
				GridName = (string_22 ?? $"Col({double_11:F1},{double_12:F1})-({double_13:F1},{double_14:F1})"),
				SegmentIndex = 0,
				CenterX = (double_11 + double_13) / 2.0,
				CenterY = (double_12 + double_14) / 2.0,
				StartX = double_11,
				StartY = double_12,
				EndX = double_13,
				EndY = double_14,
				Profile = Profile.Clone()
			};
			stripFootingOnCanvas.Profile.B = num;
			List<StripCoordinate> list = new List<StripCoordinate>();
			list.Add(new StripCoordinate(x, y));
			list.Add(new StripCoordinate(x2, y2));
			list.Add(new StripCoordinate(x3, y3));
			list.Add(new StripCoordinate(x4, y4));
			stripFootingOnCanvas.SlabProfiles.Add(list);
			stripFootingOnCanvas.BeamLine.Add(new StripCoordinate(num15, num16));
			stripFootingOnCanvas.BeamLine.Add(new StripCoordinate(num17, num18));
			stripFootingOnCanvas.FrameLine.Add(new StripCoordinate(double_11, double_12));
			stripFootingOnCanvas.FrameLine.Add(new StripCoordinate(double_13, double_14));
			TempFootings.Add(stripFootingOnCanvas);
		}
	}

	public bool bqsxHx38439(double double_11, double double_12)
	{
		if (TempFootings.Count != 0)
		{
			double num = double.MaxValue;
			double double_13 = 0.0;
			double double_14 = 0.0;
			foreach (StripFootingOnCanvas tempFooting in TempFootings)
			{
				if (tempFooting.BeamLine.Count < 2)
				{
					continue;
				}
				double x = tempFooting.BeamLine[0].X;
				double y = tempFooting.BeamLine[0].Y;
				double x2 = tempFooting.BeamLine[1].X;
				double y2 = tempFooting.BeamLine[1].Y;
				double num2 = x2 - x;
				double num3 = y2 - y;
				double num4 = num2 * num2 + num3 * num3;
				if (!(num4 < 0.0001))
				{
					double val = ((double_11 - x) * num2 + (double_12 - y) * num3) / num4;
					val = Math.Max(0.0, Math.Min(1.0, val));
					double num5 = x + val * num2;
					double num6 = y + val * num3;
					double num7 = Math.Sqrt(Math.Pow(double_11 - num5, 2.0) + Math.Pow(double_12 - num6, 2.0));
					if (!(num7 < 0.05) && num7 < num)
					{
						num = num7;
						double_13 = num5;
						double_14 = num6;
					}
				}
			}
			if (!(num < double.MaxValue) || !(num >= 0.05))
			{
				return false;
			}
			V82xH9BZ9sh(double_11, double_12, double_13, double_14, "Col→Strip");
			return true;
		}
		return false;
	}

	private List<F4SVDjbVzM2Jt7IGPIFM> dexxHmyZ2TP(List<F4SVDjbVzM2Jt7IGPIFM> list_12, double double_11, double double_12)
	{
		List<F4SVDjbVzM2Jt7IGPIFM> list = new List<F4SVDjbVzM2Jt7IGPIFM>();
		foreach (F4SVDjbVzM2Jt7IGPIFM item in list_12)
		{
			if (!(double_12 > item.Start) || !(double_11 < item.End))
			{
				list.Add(item);
				continue;
			}
			if (!(item.Start >= double_11))
			{
				list.Add(new F4SVDjbVzM2Jt7IGPIFM(item.Start, double_11));
			}
			if (double_12 < item.End)
			{
				list.Add(new F4SVDjbVzM2Jt7IGPIFM(double_12, item.End));
			}
		}
		return list;
	}

	public void fpDxHjbYlDH()
	{
		JointPads.Clear();
		List<StripFootingOnCanvas> list = new List<StripFootingOnCanvas>();
		List<StripFootingOnCanvas> list2 = new List<StripFootingOnCanvas>();
		foreach (StripFootingOnCanvas tempFooting in TempFootings)
		{
			if (tempFooting.BeamLine != null && tempFooting.BeamLine.Count >= 2)
			{
				double num = Math.Abs(tempFooting.BeamLine[1].X - tempFooting.BeamLine[0].X);
				if (Math.Abs(tempFooting.BeamLine[1].Y - tempFooting.BeamLine[0].Y) <= num)
				{
					list2.Add(tempFooting);
				}
				else
				{
					list.Add(tempFooting);
				}
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			StripFootingOnCanvas stripFootingOnCanvas = list[i];
			double num2 = stripFootingOnCanvas.Profile.B / 2000.0;
			double num3 = stripFootingOnCanvas.BeamLine[0].X;
			double num4 = stripFootingOnCanvas.BeamLine[0].Y;
			double num5 = stripFootingOnCanvas.BeamLine[1].X;
			double num6 = stripFootingOnCanvas.BeamLine[1].Y;
			if (!(num4 <= num6))
			{
				double num7 = num3;
				num3 = num5;
				num5 = num7;
				double num8 = num4;
				num4 = num6;
				num6 = num8;
			}
			double num9 = Math.Sqrt((num5 - num3) * (num5 - num3) + (num6 - num4) * (num6 - num4));
			if (!(num9 >= 0.01))
			{
				continue;
			}
			List<F4SVDjbVzM2Jt7IGPIFM> list3 = new List<F4SVDjbVzM2Jt7IGPIFM>
			{
				new F4SVDjbVzM2Jt7IGPIFM(0.0, num9)
			};
			for (int j = 0; j < i; j++)
			{
				StripFootingOnCanvas stripFootingOnCanvas2 = list[j];
				double num10 = (stripFootingOnCanvas2.BeamLine[0].X + stripFootingOnCanvas2.BeamLine[1].X) / 2.0;
				if (!(Math.Abs((num3 + num5) / 2.0 - num10) > 0.05))
				{
					double val = (stripFootingOnCanvas2.BeamLine[0].Y - num4) / (num6 - num4) * num9;
					double val2 = (stripFootingOnCanvas2.BeamLine[1].Y - num4) / (num6 - num4) * num9;
					double double_ = Math.Min(val, val2);
					double double_2 = Math.Max(val, val2);
					list3 = dexxHmyZ2TP(list3, double_, double_2);
				}
			}
			stripFootingOnCanvas.SlabProfiles.Clear();
			double num11 = (num5 - num3) / num9;
			double num12 = (num6 - num4) / num9;
			double num13 = 0.0 - num12;
			double num14 = num11;
			foreach (F4SVDjbVzM2Jt7IGPIFM item in list3)
			{
				if (!(item.End - item.Start < 0.05))
				{
					double num15 = num3 + num11 * item.Start;
					double num16 = num4 + num12 * item.Start;
					double num17 = num3 + num11 * item.End;
					double num18 = num4 + num12 * item.End;
					stripFootingOnCanvas.SlabProfiles.Add(new List<StripCoordinate>
					{
						new StripCoordinate(num15 + num13 * num2, num16 + num14 * num2),
						new StripCoordinate(num15 - num13 * num2, num16 - num14 * num2),
						new StripCoordinate(num17 - num13 * num2, num18 - num14 * num2),
						new StripCoordinate(num17 + num13 * num2, num18 + num14 * num2)
					});
				}
			}
		}
		for (int k = 0; k < list2.Count; k++)
		{
			StripFootingOnCanvas stripFootingOnCanvas3 = list2[k];
			double num19 = stripFootingOnCanvas3.Profile.B / 2000.0;
			double num20 = stripFootingOnCanvas3.BeamLine[0].X;
			double num21 = stripFootingOnCanvas3.BeamLine[0].Y;
			double num22 = stripFootingOnCanvas3.BeamLine[1].X;
			double num23 = stripFootingOnCanvas3.BeamLine[1].Y;
			if (num20 > num22)
			{
				double num24 = num20;
				num20 = num22;
				num22 = num24;
				double num25 = num21;
				num21 = num23;
				num23 = num25;
			}
			double num26 = Math.Sqrt((num22 - num20) * (num22 - num20) + (num23 - num21) * (num23 - num21));
			if (num26 < 0.01)
			{
				continue;
			}
			double num27 = (num21 + num23) / 2.0;
			List<F4SVDjbVzM2Jt7IGPIFM> list4 = new List<F4SVDjbVzM2Jt7IGPIFM>
			{
				new F4SVDjbVzM2Jt7IGPIFM(0.0, num26)
			};
			foreach (StripFootingOnCanvas item2 in list)
			{
				double num28 = item2.Profile.B / 2000.0;
				double num29 = Math.Min(item2.BeamLine[0].Y, item2.BeamLine[1].Y);
				double num30 = Math.Max(item2.BeamLine[0].Y, item2.BeamLine[1].Y);
				double num31 = (item2.BeamLine[0].X + item2.BeamLine[1].X) / 2.0;
				if (!(num27 < num29 - num28) && !(num27 > num30 + num28) && !(num31 < num20 - num19 - 0.5) && !(num31 > num22 + num19 + 0.5))
				{
					double double_3 = num31 - num28 - num20;
					double double_4 = num31 + num28 - num20;
					list4 = dexxHmyZ2TP(list4, double_3, double_4);
				}
			}
			for (int l = 0; l < k; l++)
			{
				StripFootingOnCanvas stripFootingOnCanvas4 = list2[l];
				double num32 = (stripFootingOnCanvas4.BeamLine[0].Y + stripFootingOnCanvas4.BeamLine[1].Y) / 2.0;
				if (!(Math.Abs(num27 - num32) > 0.05))
				{
					double val3 = (stripFootingOnCanvas4.BeamLine[0].X - num20) / (num22 - num20) * num26;
					double val4 = (stripFootingOnCanvas4.BeamLine[1].X - num20) / (num22 - num20) * num26;
					double double_5 = Math.Min(val3, val4);
					double double_6 = Math.Max(val3, val4);
					list4 = dexxHmyZ2TP(list4, double_5, double_6);
				}
			}
			stripFootingOnCanvas3.SlabProfiles.Clear();
			double num33 = (num22 - num20) / num26;
			double num34 = (num23 - num21) / num26;
			double num35 = 0.0 - num34;
			double num36 = num33;
			foreach (F4SVDjbVzM2Jt7IGPIFM item3 in list4)
			{
				if (!(item3.End - item3.Start < 0.05))
				{
					double num37 = num20 + num33 * item3.Start;
					double num38 = num21 + num34 * item3.Start;
					double num39 = num20 + num33 * item3.End;
					double num40 = num21 + num34 * item3.End;
					stripFootingOnCanvas3.SlabProfiles.Add(new List<StripCoordinate>
					{
						new StripCoordinate(num37 + num35 * num19, num38 + num36 * num19),
						new StripCoordinate(num37 - num35 * num19, num38 - num36 * num19),
						new StripCoordinate(num39 - num35 * num19, num40 - num36 * num19),
						new StripCoordinate(num39 + num35 * num19, num40 + num36 * num19)
					});
				}
			}
		}
	}

	public bool unmxHNG8Zpb(int int_2, int int_3)
	{
		if (int_2 < 0 || int_2 >= TempFootings.Count)
		{
			return false;
		}
		if (int_3 < 0 || int_3 >= TempFootings.Count)
		{
			return false;
		}
		if (int_2 != int_3)
		{
			StripFootingOnCanvas stripFootingOnCanvas = TempFootings[int_2];
			StripFootingOnCanvas stripFootingOnCanvas2 = TempFootings[int_3];
			if (stripFootingOnCanvas.BeamLine.Count < 2 || stripFootingOnCanvas2.BeamLine.Count < 2)
			{
				return false;
			}
			double num = Math.Abs(stripFootingOnCanvas.BeamLine[1].X - stripFootingOnCanvas.BeamLine[0].X);
			double num2 = Math.Abs(stripFootingOnCanvas.BeamLine[1].Y - stripFootingOnCanvas.BeamLine[0].Y);
			double num3 = Math.Abs(stripFootingOnCanvas2.BeamLine[1].X - stripFootingOnCanvas2.BeamLine[0].X);
			double num4 = Math.Abs(stripFootingOnCanvas2.BeamLine[1].Y - stripFootingOnCanvas2.BeamLine[0].Y);
			bool flag = num2 > num;
			bool flag2 = num4 > num3;
			StripFootingOnCanvas stripFootingOnCanvas3;
			StripFootingOnCanvas stripFootingOnCanvas4;
			if (!flag & flag2)
			{
				stripFootingOnCanvas3 = stripFootingOnCanvas;
				stripFootingOnCanvas4 = stripFootingOnCanvas2;
			}
			else
			{
				if (!flag || flag2)
				{
					return false;
				}
				stripFootingOnCanvas3 = stripFootingOnCanvas2;
				stripFootingOnCanvas4 = stripFootingOnCanvas;
			}
			double num5 = stripFootingOnCanvas4.Profile.B / 2000.0;
			double num6 = stripFootingOnCanvas3.Profile.B / 2000.0;
			double num7 = stripFootingOnCanvas3.BeamLine[0].X;
			double num8 = stripFootingOnCanvas3.BeamLine[0].Y;
			double num9 = stripFootingOnCanvas3.BeamLine[1].X;
			double num10 = stripFootingOnCanvas3.BeamLine[1].Y;
			if (!(num7 <= num9))
			{
				double num11 = num7;
				num7 = num9;
				num9 = num11;
				double num12 = num8;
				num8 = num10;
				num10 = num12;
			}
			double num13 = Math.Sqrt((num9 - num7) * (num9 - num7) + (num10 - num8) * (num10 - num8));
			if (num13 >= 0.01)
			{
				double num14 = (num9 - num7) / num13;
				double num15 = (num10 - num8) / num13;
				double num16 = 0.0 - num15;
				double num17 = num14;
				double num18 = (stripFootingOnCanvas4.BeamLine[0].X + stripFootingOnCanvas4.BeamLine[1].X) / 2.0;
				double num19 = (num8 + num10) / 2.0;
				double num20 = (num18 - num7) * num14 + (num19 - num8) * num15;
				double num21 = num20 - num5;
				double num22 = num20 + num5;
				List<F4SVDjbVzM2Jt7IGPIFM> list = new List<F4SVDjbVzM2Jt7IGPIFM>();
				foreach (List<StripCoordinate> slabProfile in stripFootingOnCanvas3.SlabProfiles)
				{
					if (slabProfile.Count >= 4)
					{
						double val = ((slabProfile[0].X + slabProfile[1].X) / 2.0 - num7) * num14 + ((slabProfile[0].Y + slabProfile[1].Y) / 2.0 - num8) * num15;
						double val2 = ((slabProfile[2].X + slabProfile[3].X) / 2.0 - num7) * num14 + ((slabProfile[2].Y + slabProfile[3].Y) / 2.0 - num8) * num15;
						list.Add(new F4SVDjbVzM2Jt7IGPIFM(Math.Min(val, val2), Math.Max(val, val2)));
					}
				}
				if (list.Count == 0)
				{
					return false;
				}
				List<F4SVDjbVzM2Jt7IGPIFM> list2 = new List<F4SVDjbVzM2Jt7IGPIFM>();
				foreach (F4SVDjbVzM2Jt7IGPIFM item2 in list)
				{
					if (!(num22 > item2.Start) || num21 >= item2.End)
					{
						list2.Add(item2);
						continue;
					}
					if (item2.Start < num21)
					{
						list2.Add(new F4SVDjbVzM2Jt7IGPIFM(item2.Start, num21));
					}
					if (num22 < item2.End)
					{
						list2.Add(new F4SVDjbVzM2Jt7IGPIFM(num22, item2.End));
					}
				}
				stripFootingOnCanvas3.SlabProfiles.Clear();
				foreach (F4SVDjbVzM2Jt7IGPIFM item3 in list2)
				{
					if (!(item3.End - item3.Start < 0.05))
					{
						double num23 = num7 + num14 * item3.Start;
						double num24 = num8 + num15 * item3.Start;
						double num25 = num7 + num14 * item3.End;
						double num26 = num8 + num15 * item3.End;
						List<StripCoordinate> item = new List<StripCoordinate>
						{
							new StripCoordinate(num23 + num16 * num6, num24 + num17 * num6),
							new StripCoordinate(num23 - num16 * num6, num24 - num17 * num6),
							new StripCoordinate(num25 - num16 * num6, num26 - num17 * num6),
							new StripCoordinate(num25 + num16 * num6, num26 + num17 * num6)
						};
						stripFootingOnCanvas3.SlabProfiles.Add(item);
					}
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private void lmexHc918bl()
	{
		if (OVfxHEM38Xo.IsConnected)
		{
			try
			{
				StatusMessage = "Dang dong bo Strip tu ETABS/SAFE...";
				EtabsDataReader etabsDataReader2 = new EtabsDataReader();
				etabsDataReader2.IfL9hlmCh7P(OVfxHEM38Xo.SapModel);
				List<EtabsForceResult> list = etabsDataReader2.DWw9hZptrDl();
				if (list == null || list.Count == 0)
				{
					string messageBoxText = (StatusMessage = "Khong tim thay dai Strip nao trong model! Hay chac chan ban da ve Design Strip va chay phan tich trong ETABS/SAFE.");
					MessageBox.Show(messageBoxText, "Canh bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					return;
				}
				string iMhbnHcaE9n = SelectedStory;
				object obj;
				if (string.IsNullOrEmpty(iMhbnHcaE9n))
				{
					EtabsForceResult? etabsForceResult = list.FirstOrDefault();
					if (etabsForceResult == null)
					{
						obj = null;
					}
					else
					{
						obj = etabsForceResult.Story;
						if (obj != null)
						{
							goto IL_009c;
						}
					}
					obj = "";
					goto IL_009c;
				}
				int num = iMhbnHcaE9n.IndexOf('(');
				if (num > 0)
				{
					iMhbnHcaE9n = iMhbnHcaE9n.Substring(0, num).Trim();
				}
				goto IL_00a1;
				IL_0274:
				List<string> cCQbnUShy3K;
				string text2;
				cCQbnUShy3K.Add(text2);
				goto IL_00f6;
				IL_0272:
				object obj2;
				text2 = (string)obj2;
				goto IL_0274;
				IL_00a1:
				cCQbnUShy3K = (from x in AvailableSlabUlsCombos
					where x.IsSelected
					select x.Name).ToList();
				if (cCQbnUShy3K.Count != 0)
				{
					goto IL_00f6;
				}
				text2 = SelectedSlabUlsCombo;
				if (string.IsNullOrEmpty(text2))
				{
					ObservableCollection<string> allComboNames = AllComboNames;
					if (allComboNames == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = allComboNames.FirstOrDefault();
						if (obj2 != null)
						{
							goto IL_0272;
						}
					}
					obj2 = "ENV_UCOMBC";
					goto IL_0272;
				}
				goto IL_0274;
				IL_00f6:
				List<EtabsForceResult> list2 = list.Where((EtabsForceResult s) => string.Equals(s.Story, iMhbnHcaE9n, StringComparison.OrdinalIgnoreCase) && cCQbnUShy3K.Any((string c) => string.Equals(s.ComboName, c, StringComparison.OrdinalIgnoreCase))).ToList();
				if (list2.Count == 0)
				{
					List<string> values = list.Select((EtabsForceResult s) => s.Story).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
					List<string> values2 = list.Select((EtabsForceResult s) => s.ComboName).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
					string value = string.Join(", ", values);
					string value2 = string.Join(", ", values2);
					string messageBoxText2 = (StatusMessage = $"Khong tim thay dai Strip nao o tang '{iMhbnHcaE9n}' voi cac Combo da chon!\n\nDu lieu Strip hien co trong mo hinh:\n- Tang: {value}\n- Combo: {value2}\n\nVui long kiem tra lai thiet lap thiet ke Strip hoac chon lai to hop.");
					MessageBox.Show(messageBoxText2, "Canh bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				else
				{
					CapStripDesignResults.Clear();
					foreach (var item in (from s in list2
						group s by new { s.Story, s.StripName, s.Direction }).ToList())
					{
						EtabsForceResult etabsForceResult2 = item.OrderBy((EtabsForceResult s) => s.NegativeMoment).FirstOrDefault() ?? item.First();
						SlabDesignResult slabDesignResult = LjrxHZZuMdw(etabsForceResult2, SelectedCapConcreteGrade, SelectedCapRebarGrade, CapCoverTop, CapCoverBot, bool_23: true);
						slabDesignResult.StripData.ComboName = etabsForceResult2.ComboName;
						CapStripDesignResults.Add(slabDesignResult);
						EtabsForceResult etabsForceResult3 = item.OrderByDescending((EtabsForceResult s) => s.PositiveMoment).FirstOrDefault() ?? item.First();
						SlabDesignResult slabDesignResult2 = LjrxHZZuMdw(etabsForceResult3, SelectedCapConcreteGrade, SelectedCapRebarGrade, CapCoverTop, CapCoverBot, bool_23: false);
						slabDesignResult2.StripData.ComboName = etabsForceResult3.ComboName;
						CapStripDesignResults.Add(slabDesignResult2);
					}
					string messageBoxText3 = (StatusMessage = $"Da hoan tat dong bo va tinh toan thep cho {list2.Count} dai Strip tai tang {iMhbnHcaE9n}!");
					MessageBox.Show(messageBoxText3, "Hoan thanh", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				return;
				IL_009c:
				iMhbnHcaE9n = (string)obj;
				goto IL_00a1;
			}
			catch (Exception ex)
			{
				string statusMessage = "Loi dong bo Strip: " + ex.Message;
				StatusMessage = statusMessage;
				MessageBox.Show(ex.ToString(), "Loi he thong", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		string messageBoxText4 = (StatusMessage = "Chua ket noi ETABS/SAFE! Vui long bam 'Ket Noi' o thanh cong cu phia tren truoc.");
		MessageBox.Show(messageBoxText4, "Canh bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void RRTxHT0Abrv()
	{
		if (!OVfxHEM38Xo.IsConnected)
		{
			string messageBoxText = (StatusMessage = "Chua ket noi ETABS/SAFE! Vui long bam Ket noi truoc.");
			MessageBox.Show(messageBoxText, "Canh bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		try
		{
			StatusMessage = "Dang dong bo noi luc Strip tu ETABS/SAFE...";
			EtabsStripForces.Clear();
			EtabsDataReader etabsDataReader2 = new EtabsDataReader();
			etabsDataReader2.IfL9hlmCh7P(OVfxHEM38Xo.SapModel);
			List<EtabsForceResult> list = etabsDataReader2.DWw9hZptrDl();
			if (list == null || list.Count == 0)
			{
				string messageBoxText2 = (StatusMessage = "Khong tim thay dai Strip nao trong model! Hay chac chan ban da ve Design Strip va chay phan tich trong ETABS/SAFE.");
				MessageBox.Show(messageBoxText2, "Canh bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			string kcZbnibRxdh = SelectedStory;
			if (!string.IsNullOrEmpty(kcZbnibRxdh))
			{
				int num = kcZbnibRxdh.IndexOf('(');
				if (num > 0)
				{
					kcZbnibRxdh = kcZbnibRxdh.Substring(0, num).Trim();
				}
			}
			List<string> tZ1bnevA7v3 = (from x in AvailableSlabUlsCombos
				where x.IsSelected
				select x.Name).ToList();
			string text3;
			object obj;
			if (tZ1bnevA7v3.Count == 0)
			{
				text3 = SelectedSlabUlsCombo;
				if (string.IsNullOrEmpty(text3))
				{
					ObservableCollection<string> allComboNames = AllComboNames;
					if (allComboNames != null)
					{
						obj = allComboNames.FirstOrDefault();
						if (obj != null)
						{
							goto IL_00b8;
						}
					}
					else
					{
						obj = null;
					}
					obj = "ENV_UCOMBC";
					goto IL_00b8;
				}
				goto IL_00b9;
			}
			goto IL_00c5;
			IL_00b9:
			tZ1bnevA7v3.Add(text3);
			goto IL_00c5;
			IL_00b8:
			text3 = (string)obj;
			goto IL_00b9;
			IL_00c5:
			List<EtabsForceResult> list2 = list.Where((EtabsForceResult s) => string.Equals(s.Story, kcZbnibRxdh, StringComparison.OrdinalIgnoreCase) && tZ1bnevA7v3.Any((string c) => string.Equals(s.ComboName, c, StringComparison.OrdinalIgnoreCase))).ToList();
			if (list2.Count != 0)
			{
				foreach (EtabsForceResult item in list2)
				{
					EtabsStripForces.Add(item);
				}
				string text4 = string.Join(", ", tZ1bnevA7v3);
				if (text4.Length > 40)
				{
					text4 = text4.Substring(0, 37) + "...";
				}
				string messageBoxText3 = (StatusMessage = $"Da dong bo noi luc tu ETABS/SAFE: {EtabsStripForces.Count} Strip tai tang {kcZbnibRxdh} (Combo: {text4}).");
				MessageBox.Show(messageBoxText3, "Thanh cong", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			List<string> values = list.Select((EtabsForceResult s) => s.Story).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
			List<string> values2 = list.Select((EtabsForceResult s) => s.ComboName).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
			string value = string.Join(", ", values);
			string value2 = string.Join(", ", values2);
			string messageBoxText4 = (StatusMessage = $"Khong tim thay luc Strip o tang '{kcZbnibRxdh}' voi cac Combo da chon!\n\nDu lieu Strip hien co trong mo hinh:\n- Tang: {value}\n- Combo: {value2}\n\nVui long kiem tra lai thiet lap luc Strip hoac chon lai to hop.");
			MessageBox.Show(messageBoxText4, "Canh bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		catch (Exception ex)
		{
			string statusMessage = "Loi dong bo noi luc Strip: " + ex.Message;
			StatusMessage = statusMessage;
			MessageBox.Show(ex.ToString(), "Loi he thong", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void d9KxH33akxL()
	{
		if (OVfxHEM38Xo.IsConnected)
		{
			try
			{
				StatusMessage = "Dang dong bo noi luc Dam tu ETABS...";
				EtabsBeamForces.Clear();
				RBmxHoofoNV.Clear();
				string text = SelectedStory;
				if (!string.IsNullOrEmpty(text))
				{
					int num = text.IndexOf('(');
					if (num > 0)
					{
						text = text.Substring(0, num).Trim();
					}
				}
				EtabsConnection etabsConnection = new EtabsConnection(OVfxHEM38Xo.SapModel);
				cSapModel sapModel = OVfxHEM38Xo.SapModel;
				try
				{
					sapModel.SetPresentUnits(eUnits.kN_m_C);
				}
				catch
				{
				}
				string text2 = SelectedBeamUlsCombo;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = SelectedReactionCombo;
				}
				if (!string.IsNullOrEmpty(text2))
				{
					goto IL_00a1;
				}
				ObservableCollection<string> allComboNames = AllComboNames;
				object obj2;
				if (allComboNames == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = allComboNames.FirstOrDefault();
					if (obj2 != null)
					{
						goto IL_0356;
					}
				}
				obj2 = "ENV_UCOMBC";
				goto IL_0356;
				IL_0356:
				text2 = (string)obj2;
				goto IL_00a1;
				IL_00a1:
				string selectedBeamSlsCombo = SelectedBeamSlsCombo;
				string selectedBeamSlsLongCombo = SelectedBeamSlsLongCombo;
				int NumberNames = 0;
				string[] MyName = null;
				if (sapModel.FrameObj.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null && NumberNames > 0)
				{
					List<string> list = new List<string>();
					string[] array = MyName;
					foreach (string text3 in array)
					{
						string Label = "";
						string Story = "";
						if (sapModel.FrameObj.GetLabelFromName(text3, ref Label, ref Story) == 0 && string.Equals(Story, text, StringComparison.OrdinalIgnoreCase))
						{
							string Point = "";
							string Point2 = "";
							if (sapModel.FrameObj.GetPoints(text3, ref Point, ref Point2) == 0)
							{
								double X = 0.0;
								double Y = 0.0;
								double Z = 0.0;
								double X2 = 0.0;
								double Y2 = 0.0;
								double Z2 = 0.0;
								sapModel.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
								sapModel.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
								double num2 = Math.Abs(X2 - X);
								double num3 = Math.Abs(Y2 - Y);
								if (Math.Abs(Z2 - Z) <= 0.3 || !(num2 + num3 < 0.3))
								{
									list.Add(text3);
								}
							}
						}
					}
					foreach (string item in list)
					{
						EtabsBeamForceItem etabsBeamForceItem = null;
						EtabsBeamForceItem etabsBeamForceItem2 = null;
						EtabsBeamForceItem etabsBeamForceItem3 = null;
						try
						{
							etabsBeamForceItem = etabsConnection.YvHj0KwEfN8(item, text2);
							if (etabsBeamForceItem != null)
							{
								etabsBeamForceItem.BeamElement = item;
								etabsBeamForceItem.LoadCaseCombo = text2;
								EtabsBeamForces.Add(etabsBeamForceItem);
							}
						}
						catch
						{
						}
						if (!string.IsNullOrEmpty(selectedBeamSlsCombo))
						{
							try
							{
								etabsBeamForceItem2 = etabsConnection.YvHj0KwEfN8(item, selectedBeamSlsCombo);
								if (etabsBeamForceItem2 != null)
								{
									etabsBeamForceItem2.BeamElement = item;
									etabsBeamForceItem2.LoadCaseCombo = selectedBeamSlsCombo;
									EtabsBeamForces.Add(etabsBeamForceItem2);
								}
							}
							catch
							{
							}
						}
						if (!string.IsNullOrEmpty(selectedBeamSlsLongCombo))
						{
							try
							{
								etabsBeamForceItem3 = etabsConnection.YvHj0KwEfN8(item, selectedBeamSlsLongCombo);
								if (etabsBeamForceItem3 != null)
								{
									etabsBeamForceItem3.BeamElement = item;
									etabsBeamForceItem3.LoadCaseCombo = selectedBeamSlsLongCombo;
									EtabsBeamForces.Add(etabsBeamForceItem3);
								}
							}
							catch
							{
							}
						}
						if (etabsBeamForceItem != null)
						{
							RBmxHoofoNV.Add(new BeamEtabsForceSet
							{
								BeamName = item,
								UlsForces = etabsBeamForceItem,
								SlsForces = etabsBeamForceItem2,
								SlsLongForces = etabsBeamForceItem3
							});
						}
					}
				}
				StatusMessage = $"Da dong bo noi luc tu ETABS: {EtabsBeamForces.Count} Dam tai tang {text} (Combo ULS: {text2}).";
				return;
			}
			catch (Exception ex)
			{
				StatusMessage = "Loi dong bo noi luc Dam: " + ex.Message;
				return;
			}
		}
		StatusMessage = "Chua ket noi ETABS/SAFE! Vui long bam Ket noi truoc.";
	}

	private SlabDesignResult LjrxHZZuMdw(EtabsForceResult etabsForceResult_0, string string_22, string string_23, double double_11, double double_12, bool bool_23)
	{
		double value = 0.0;
		if (!bool_23 || !(etabsForceResult_0.NegativeMoment < 0.0))
		{
			if (!bool_23 && !(etabsForceResult_0.PositiveMoment <= 0.0))
			{
				value = etabsForceResult_0.PositiveMoment;
			}
		}
		else
		{
			value = Math.Abs(etabsForceResult_0.NegativeMoment);
		}
		SlabDesignResult slabDesignResult = new SlabDesignResult
		{
			StripData = etabsForceResult_0,
			Location = ((!bool_23) ? "Lớp Dưới (Nhịp +)" : "Lớp Trên (Gối -)"),
			Moment = Math.Round(value, 2)
		};
		double num = ((etabsForceResult_0.StripWidth <= 0.001) ? 1.0 : etabsForceResult_0.StripWidth);
		double num2 = num * 1000.0;
		double num3 = ((!bool_23) ? double_12 : double_11);
		double num4 = etabsForceResult_0.StripThickness - num3 - 8.0;
		slabDesignResult.H0 = Math.Round(num4, 1);
		if (slabDesignResult.Moment <= 0.0)
		{
			slabDesignResult.IsOk = true;
			slabDesignResult.StatusMessage = "ĐẠT";
			slabDesignResult.As_req = 0.0;
			slabDesignResult.Rho = 0.0;
		}
		else
		{
			double item = YWtxHR6PTAo(string_22).Item1;
			(double, double, double, double) tuple = gPxxHJGZHPm(string_23);
			double item2 = tuple.Item1;
			double item3 = tuple.Item4;
			double num5 = item * 0.9;
			double num6 = (bool_23 ? CapSafetyFactorTop : CapSafetyFactorBot);
			double num7 = slabDesignResult.Moment * num6;
			double num8 = num7 * 1000000.0 / (num5 * num2 * num4 * num4);
			slabDesignResult.Alpha_m = Math.Round(num8, 3);
			double num9 = item3 * (1.0 - 0.5 * item3);
			if (!(num8 > num9))
			{
				double num10 = 1.0 - Math.Sqrt(1.0 - 2.0 * num8);
				slabDesignResult.Xi = Math.Round(num10, 3);
				double num11 = 1.0 - 0.5 * num10;
				slabDesignResult.Zeta = Math.Round(num11, 3);
				double num12 = num7 * 1000000.0 / (item2 * num11 * num4) / num;
				slabDesignResult.As_req = Math.Round(num12, 0);
				slabDesignResult.Rho = Math.Round(num12 / (1000.0 * num4) * 100.0, 3);
				slabDesignResult.IsOk = true;
				slabDesignResult.StatusMessage = "ĐẠT";
			}
			else
			{
				slabDesignResult.IsOk = false;
				slabDesignResult.StatusMessage = "αm > αR (Tăng h bản)";
			}
		}
		(slabDesignResult.RebarLayout, slabDesignResult.AsProv) = QwQxHPvffUB(slabDesignResult.As_req);
		if (slabDesignResult.Moment > 0.0 && slabDesignResult.AsProv > 0.0)
		{
			try
			{
				ConcreteGrade concreteGrade = kWNxHG1Bdyg(string_22);
				RebarGrade longitudinalRebarGrade = oCNxHhWUliq(string_23);
				double num13 = slabDesignResult.Moment * ((!bool_23) ? CapSafetyFactorBot : CapSafetyFactorTop) / 1.15;
				double momentServiceL = num13 * 0.75;
				CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(new BeamDesignInput
				{
					Width = 1000.0,
					Height = etabsForceResult_0.StripThickness,
					Cover = num3,
					ConcreteGrade = concreteGrade,
					LongitudinalRebarGrade = longitudinalRebarGrade,
					MomentM = slabDesignResult.Moment * (bool_23 ? CapSafetyFactorTop : CapSafetyFactorBot),
					MomentServiceS = num13,
					MomentServiceL = momentServiceL,
					CrackLimitShort = 0.4,
					CrackLimitLong = 0.3,
					SpanLength = ((etabsForceResult_0.Length <= 0.01) ? 2000.0 : (etabsForceResult_0.Length * 1000.0)),
					BoundaryCondition = BeamBoundaryCondition.SimpleSupport,
					LongitudinalBarDiameter = 16.0
				}, slabDesignResult.AsProv, 0.0, num3, num3);
				slabDesignResult.CrackWidth = Math.Round(Math.Max(crackCheckResult.AcrcLong, crackCheckResult.AcrcShort), 3);
				slabDesignResult.IsPassCrack = crackCheckResult.IsPass;
				if (!slabDesignResult.IsPassCrack)
				{
					slabDesignResult.IsOk = false;
					slabDesignResult.StatusMessage = $"Nứt: {slabDesignResult.CrackWidth:F3}mm > 0.3mm (Tăng thép/h bản)";
				}
			}
			catch
			{
				slabDesignResult.CrackWidth = 0.0;
				slabDesignResult.IsPassCrack = true;
			}
		}
		return slabDesignResult;
	}

	private (string, double) QwQxHPvffUB(double double_11)
	{
		if (double_11 > 0.0)
		{
			List<int> list = (from d in AllowedRebarDiameters.Where((CheckableItem x) => x.IsChecked).Select((CheckableItem x) =>
				{
					Match match = Regex.Match(x.Name, "\\d+");
					int result;
					return (match.Success && int.TryParse(match.Value, out result)) ? result : 0;
				})
				where d > 0
				orderby d
				select d).ToList();
			if (list.Count == 0)
			{
				list = new List<int> { 12, 14, 16 };
			}
			List<int> list2 = new List<int> { 200, 150, 120, 100 };
			List<(string, double, int, int)> list3 = new List<(string, double, int, int)>();
			foreach (int item2 in list)
			{
				foreach (int item3 in list2)
				{
					double item = 1000.0 / (double)item3 * (Math.PI * (double)item2 * (double)item2 / 4.0);
					list3.Add(($"d{item2}a{item3}", item, item2, item3));
				}
			}
			List<(string, double, int, int)> list4 = list3.Where(((string Name, double As, int diameter, int spacing) c) => c.As >= double_11).OrderBy(((string Name, double As, int diameter, int spacing) c) => c.As).ThenByDescending(((string Name, double As, int diameter, int spacing) c) => c.spacing)
				.ToList();
			if (list4.Count <= 0)
			{
				(string, double, int, int) tuple = list3.OrderByDescending(((string Name, double As, int diameter, int spacing) c) => c.As).FirstOrDefault();
				return (tuple.Item1, Math.Round(tuple.Item2, 0));
			}
			return (list4[0].Item1, Math.Round(list4[0].Item2, 0));
		}
		List<int> list5 = (from d in AllowedRebarDiameters.Where((CheckableItem x) => x.IsChecked).Select((CheckableItem x) =>
			{
				Match match = Regex.Match(x.Name, "\\d+");
				int result;
				return (match.Success && int.TryParse(match.Value, out result)) ? result : 0;
			})
			where d > 0
			orderby d
			select d).ToList();
		int num = ((list5.Count <= 0) ? 10 : list5[0]);
		double value = 5.0 * (Math.PI * (double)num * (double)num / 4.0);
		return ($"d{num}a200", Math.Round(value, 0));
	}

	private (double, double, double) YWtxHR6PTAo(string string_22)
	{
		if (string_22 != null)
		{
			int length = string_22.Length;
			if (length == 3)
			{
				switch (string_22[1])
				{
				case '6':
					if (string_22 == "B60")
					{
						return (33.0, 1.8, 40000.0);
					}
					break;
				case '1':
					if (string_22 == "B15")
					{
						return (8.5, 0.75, 24000.0);
					}
					break;
				case '2':
					if (string_22 == "B20")
					{
						return (11.5, 0.9, 27500.0);
					}
					if (string_22 == "B25")
					{
						return (14.5, 1.05, 30000.0);
					}
					break;
				case '3':
					if (string_22 == "B30")
					{
						return (17.0, 1.15, 32500.0);
					}
					if (string_22 == "B35")
					{
						return (19.5, 1.3, 34500.0);
					}
					break;
				case '4':
					if (string_22 == "B40")
					{
						return (22.0, 1.4, 36000.0);
					}
					if (string_22 == "B45")
					{
						return (25.0, 1.5, 37500.0);
					}
					break;
				case '5':
					if (string_22 == "B50")
					{
						return (27.5, 1.6, 39000.0);
					}
					if (string_22 == "B55")
					{
						return (30.0, 1.7, 39500.0);
					}
					break;
				}
			}
			else if (length == 5)
			{
				char c = string_22[3];
				if (c == '.')
				{
					if (string_22 == "B22.5")
					{
						return (13.0, 1.0, 28500.0);
					}
				}
				else if (c == '_' && string_22 == "B22_5")
				{
					return (13.0, 1.0, 28500.0);
				}
			}
		}
		return (14.5, 1.05, 30000.0);
	}

	private (double, double, double, double) gPxxHJGZHPm(string string_22)
	{
		return string_22 switch
		{
			"CB240-T" => (210.0, 210.0, 200000.0, 0.615), 
			"CB300-V" => (280.0, 280.0, 200000.0, 0.571), 
			"CB400-V" => (350.0, 350.0, 200000.0, 0.533), 
			"CB500-V" => (435.0, 400.0, 200000.0, 0.493), 
			_ => (350.0, 350.0, 200000.0, 0.533), 
		};
	}

	private string wj4xHDUdm7Q(double double_11, double double_12)
	{
		double num = double.MaxValue;
		string result = "";
		foreach (dynamic column in Columns)
		{
			double num2 = Math.Sqrt(Math.Pow((double)column.X - double_11, 2.0) + Math.Pow((double)column.Y - double_12, 2.0));
			if (num2 < num)
			{
				num = num2;
				result = (string)column.Name;
			}
		}
		if (num >= 0.8)
		{
			return $"{double_11:F1}, {double_12:F1}";
		}
		return result;
	}

	private void yiIxHbfR1S6()
	{
		if (!OVfxHEM38Xo.IsConnected)
		{
			string messageBoxText = (StatusMessage = "Chua ket noi ETABS! Vui long bam 'Ket Noi' o thanh cong cu phia tren truoc.");
			MessageBox.Show(messageBoxText, "Canh bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		if (TempFootings == null || TempFootings.Count == 0)
		{
			CMvxHiRjyp9();
		}
		if (TempFootings != null && TempFootings.Count != 0)
		{
			try
			{
				if (RBmxHoofoNV == null || RBmxHoofoNV.Count == 0)
				{
					StatusMessage = "Dang tu dong dong bo noi luc tu ETABS...";
					d9KxH33akxL();
				}
				if (RBmxHoofoNV != null && RBmxHoofoNV.Count != 0)
				{
					StatusMessage = "Dang dong bo va tinh toan thep dam mong...";
					EtabsConnection etabsConnection = new EtabsConnection(OVfxHEM38Xo.SapModel);
					string text2 = SelectedStory;
					if (string.IsNullOrEmpty(text2))
					{
						text2 = Stories.FirstOrDefault() ?? "Base";
					}
					int num = text2.IndexOf('(');
					if (num > 0)
					{
						text2 = text2.Substring(0, num).Trim();
					}
					cSapModel sapModel = OVfxHEM38Xo.SapModel;
					try
					{
						sapModel.SetPresentUnits(eUnits.kN_m_C);
					}
					catch
					{
					}
					int NumberNames = 0;
					string[] MyName = null;
					if (sapModel.FrameObj.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null && NumberNames != 0)
					{
						Dictionary<StripFootingOnCanvas, List<(string, double, double, bool)>> dictionary = new Dictionary<StripFootingOnCanvas, List<(string, double, double, bool)>>();
						foreach (StripFootingOnCanvas tempFooting in TempFootings)
						{
							if (tempFooting.FrameLine != null && tempFooting.FrameLine.Count >= 2)
							{
								dictionary[tempFooting] = new List<(string, double, double, bool)>();
								double x = tempFooting.FrameLine[0].X;
								double y = tempFooting.FrameLine[0].Y;
								double x2 = tempFooting.FrameLine[1].X;
								double y2 = tempFooting.FrameLine[1].Y;
								double num2 = x2 - x;
								double num3 = y2 - y;
								double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
								if (num4 >= 0.0001)
								{
									double num5 = num2 / num4;
									double num6 = num3 / num4;
									string[] array = MyName;
									foreach (string text3 in array)
									{
										string Label = "";
										string Story = "";
										if (sapModel.FrameObj.GetLabelFromName(text3, ref Label, ref Story) == 0 && string.Equals(Story, text2, StringComparison.OrdinalIgnoreCase))
										{
											string Point = "";
											string Point2 = "";
											if (sapModel.FrameObj.GetPoints(text3, ref Point, ref Point2) == 0)
											{
												double X = 0.0;
												double Y = 0.0;
												double Z = 0.0;
												double X2 = 0.0;
												double Y2 = 0.0;
												double Z2 = 0.0;
												sapModel.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
												sapModel.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
												double num7 = Math.Abs(X2 - X);
												double num8 = Math.Abs(Y2 - Y);
												if (Math.Abs(Z2 - Z) <= 0.3 || !(num7 + num8 < 0.3))
												{
													double num9 = Math.Abs(num6 * X - num5 * Y + (num5 * y - num6 * x));
													double num10 = Math.Abs(num6 * X2 - num5 * Y2 + (num5 * y - num6 * x));
													if (num9 < 0.25 && num10 < 0.25)
													{
														double num11 = ((X - x) * num5 + (Y - y) * num6) / num4;
														double num12 = ((X2 - x) * num5 + (Y2 - y) * num6) / num4;
														double num13 = Math.Min(num11, num12);
														double num14 = Math.Max(num11, num12);
														double num15 = 0.25 / num4;
														if (num13 < 1.0 + num15 && num14 > 0.0 - num15)
														{
															bool item = num11 > num12;
															dictionary[tempFooting].Add((text3, num13, num14, item));
														}
													}
												}
											}
										}
									}
								}
							}
						}
						if (dictionary.Values.Sum((List<(string name, double tStart, double tEnd, bool isReverse)> v) => v.Count) == 0)
						{
							string messageBoxText2 = (StatusMessage = "Khong tim thay bat ky dam ETABS nao trung toa do voi cac doan mong tren Canvas! Vui long kiem tra lai toa do mong.");
							MessageBox.Show(messageBoxText2, "Canh bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
						else
						{
							GradeBeamDesignResults.Clear();
							BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
							double double_ = VEpxHBsBda9();
							int num16 = 0;
							for (int num17 = 0; num17 < TempFootings.Count; num17++)
							{
								StripFootingOnCanvas stripFootingOnCanvas = TempFootings[num17];
								if (dictionary.TryGetValue(stripFootingOnCanvas, out var value) && value.Count != 0)
								{
									List<(string, double, double, bool)> list = value.OrderBy(((string name, double tStart, double tEnd, bool isReverse) m) => m.tStart).ToList();
									for (int num18 = 0; num18 < list.Count; num18++)
									{
										(string, double, double, bool) uOvbnmcFRd2 = list[num18];
										double double_2 = stripFootingOnCanvas.Profile.Bd;
										double double_3 = stripFootingOnCanvas.Profile.Hd;
										try
										{
											string PropName = "";
											string SAuto = "";
											if (sapModel.FrameObj.GetSection(uOvbnmcFRd2.Item1, ref PropName, ref SAuto) == 0 && !string.IsNullOrEmpty(PropName))
											{
												string FileName = "";
												string MatProp = "";
												double T = 0.0;
												double T2 = 0.0;
												int Color = 0;
												string Notes = "";
												string GUID = "";
												if (sapModel.PropFrame.GetRectangle(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Color, ref Notes, ref GUID) == 0 && T2 > 0.0 && T > 0.0)
												{
													double_2 = T2 * 1000.0;
													double_3 = T * 1000.0;
												}
											}
										}
										catch
										{
										}
										double X3 = 0.0;
										double Y3 = 0.0;
										double Z3 = 0.0;
										double X4 = 0.0;
										double Y4 = 0.0;
										double Z4 = 0.0;
										double num19 = 4000.0;
										try
										{
											string Point3 = "";
											string Point4 = "";
											if (sapModel.FrameObj.GetPoints(uOvbnmcFRd2.Item1, ref Point3, ref Point4) == 0)
											{
												sapModel.PointObj.GetCoordCartesian(Point3, ref X3, ref Y3, ref Z3);
												sapModel.PointObj.GetCoordCartesian(Point4, ref X4, ref Y4, ref Z4);
												num19 = Math.Sqrt(Math.Pow(X4 - X3, 2.0) + Math.Pow(Y4 - Y3, 2.0)) * 1000.0;
											}
										}
										catch
										{
										}
										if (!(num19 >= 10.0))
										{
											num19 = 4000.0;
										}
										EtabsBeamForceItem etabsBeamForceItem = null;
										EtabsBeamForceItem etabsBeamForceItem_ = null;
										EtabsBeamForceItem etabsBeamForceItem_2 = null;
										BeamEtabsForceSet beamEtabsForceSet2 = RBmxHoofoNV.FirstOrDefault((BeamEtabsForceSet c) => string.Equals(c.BeamName, uOvbnmcFRd2.Item1, StringComparison.OrdinalIgnoreCase));
										if (beamEtabsForceSet2 == null)
										{
											try
											{
												etabsBeamForceItem = etabsConnection.YvHj0KwEfN8(uOvbnmcFRd2.Item1, SelectedBeamUlsCombo);
											}
											catch
											{
											}
											if (!string.IsNullOrEmpty(SelectedBeamSlsCombo))
											{
												try
												{
													etabsBeamForceItem_ = etabsConnection.YvHj0KwEfN8(uOvbnmcFRd2.Item1, SelectedBeamSlsCombo);
												}
												catch
												{
												}
											}
											if (!string.IsNullOrEmpty(SelectedBeamSlsLongCombo))
											{
												try
												{
													etabsBeamForceItem_2 = etabsConnection.YvHj0KwEfN8(uOvbnmcFRd2.Item1, SelectedBeamSlsLongCombo);
												}
												catch
												{
												}
											}
										}
										else
										{
											etabsBeamForceItem = beamEtabsForceSet2.UlsForces;
											etabsBeamForceItem_ = beamEtabsForceSet2.SlsForces;
											etabsBeamForceItem_2 = beamEtabsForceSet2.SlsLongForces;
										}
										if (etabsBeamForceItem == null)
										{
											etabsBeamForceItem = new EtabsBeamForceItem
											{
												BeamElement = uOvbnmcFRd2.Item1
											};
										}
										string Label2 = "";
										string Story2 = "";
										sapModel.FrameObj.GetLabelFromName(uOvbnmcFRd2.Item1, ref Label2, ref Story2);
										if (string.IsNullOrEmpty(Label2))
										{
											Label2 = uOvbnmcFRd2.Item1;
										}
										string text5 = $"GM{num17 + 1}";
										string string_ = $"{text5}.{num18 + 1}";
										GradeBeamBatchItem gradeBeamBatchItem = i17xH2rRa22(text5, string_, Label2, uOvbnmcFRd2.Item1, double_2, double_3, num19, "Start", etabsBeamForceItem, etabsBeamForceItem_, etabsBeamForceItem_2, uOvbnmcFRd2.Item4, X3, Y3, X4, Y4);
										GradeBeamBatchItem gradeBeamBatchItem2 = i17xH2rRa22(text5, string_, Label2, uOvbnmcFRd2.Item1, double_2, double_3, num19, "Mid", etabsBeamForceItem, etabsBeamForceItem_, etabsBeamForceItem_2, uOvbnmcFRd2.Item4, X3, Y3, X4, Y4);
										GradeBeamBatchItem gradeBeamBatchItem3 = i17xH2rRa22(text5, string_, Label2, uOvbnmcFRd2.Item1, double_2, double_3, num19, "End", etabsBeamForceItem, etabsBeamForceItem_, etabsBeamForceItem_2, uOvbnmcFRd2.Item4, X3, Y3, X4, Y4);
										gradeBeamBatchItem.IsFirstInGroup = true;
										d6qxHrFcJoT(gradeBeamBatchItem, config, double_);
										d6qxHrFcJoT(gradeBeamBatchItem2, config, double_);
										d6qxHrFcJoT(gradeBeamBatchItem3, config, double_);
										YMCxHXWZ3Pi(gradeBeamBatchItem, gradeBeamBatchItem2, gradeBeamBatchItem3);
										string string_2 = wj4xHDUdm7Q(X3, Y3);
										string string_3 = wj4xHDUdm7Q(X4, Y4);
										gradeBeamBatchItem.Details = VXBxHIWBWja(gradeBeamBatchItem.Id, gradeBeamBatchItem.GroupDetailName, string_2, string_3, gradeBeamBatchItem.EtabsName, gradeBeamBatchItem.b, gradeBeamBatchItem.h, gradeBeamBatchItem.SpanLength, gradeBeamBatchItem.Location, gradeBeamBatchItem);
										gradeBeamBatchItem2.Details = VXBxHIWBWja(gradeBeamBatchItem2.Id, gradeBeamBatchItem2.GroupDetailName, string_2, string_3, gradeBeamBatchItem2.EtabsName, gradeBeamBatchItem2.b, gradeBeamBatchItem2.h, gradeBeamBatchItem2.SpanLength, gradeBeamBatchItem2.Location, gradeBeamBatchItem2);
										gradeBeamBatchItem3.Details = VXBxHIWBWja(gradeBeamBatchItem3.Id, gradeBeamBatchItem3.GroupDetailName, string_2, string_3, gradeBeamBatchItem3.EtabsName, gradeBeamBatchItem3.b, gradeBeamBatchItem3.h, gradeBeamBatchItem3.SpanLength, gradeBeamBatchItem3.Location, gradeBeamBatchItem3);
										GradeBeamDesignResults.Add(gradeBeamBatchItem);
										GradeBeamDesignResults.Add(gradeBeamBatchItem2);
										GradeBeamDesignResults.Add(gradeBeamBatchItem3);
										num16++;
									}
								}
							}
							if (num16 == 0)
							{
								string messageBoxText3 = (StatusMessage = "Khong co dam mong nao duoc tinh toan! Hay chac chan rang ban da dong bo dung dam hoac co dam matched.");
								MessageBox.Show(messageBoxText3, "Canh bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
							}
							else
							{
								string messageBoxText4 = (StatusMessage = $"Da hoan tat tinh toan thep cho {num16} dam mong!");
								MessageBox.Show(messageBoxText4, "Hoan thanh", MessageBoxButton.OK, MessageBoxImage.Asterisk);
							}
						}
					}
					else
					{
						string messageBoxText5 = (StatusMessage = "Khong lay duoc danh sach Frame tu ETABS o tang " + text2 + "!");
						MessageBox.Show(messageBoxText5, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
					}
				}
				else
				{
					string messageBoxText6 = (StatusMessage = "Khong the dong bo noi luc tu ETABS. Hay chac chan mo dung model, da chay phan tich (Run Analysis) va chon dung ten cac To hop tai SLS/ULS.");
					MessageBox.Show(messageBoxText6, "Canh bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				return;
			}
			catch (Exception ex)
			{
				string statusMessage = "Loi tinh thep dam mong: " + ex.Message;
				StatusMessage = statusMessage;
				MessageBox.Show(ex.ToString(), "Loi he thong", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		string messageBoxText7 = (StatusMessage = "Chua co mong bang tren Canvas! Vui long ve hoac tao mong bang tai tab 'Mo Hinh Mong Bang' truoc.");
		MessageBox.Show(messageBoxText7, "Canh bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private string auGxHvUH8FP(string string_22, string string_23, string string_24, BeamSpanDesignInput beamSpanDesignInput_0, SpanRebarResult spanRebarResult_0)
	{
		StringBuilder stringBuilder2;
		StringBuilder stringBuilder = (stringBuilder2 = new StringBuilder());
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(59, 3, stringBuilder2);
		handler.AppendLiteral("====== DIEN GIAI CHI TIET THIET KE DAM MONG: ");
		handler.AppendFormatted(string_22);
		handler.AppendLiteral(" (");
		handler.AppendFormatted(string_23);
		handler.AppendLiteral(" -> ");
		handler.AppendFormatted(string_24);
		handler.AppendLiteral(") ======");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(38, 2, stringBuilder2);
		handler.AppendLiteral("Kich thuoc tiet dien: b = ");
		handler.AppendFormatted(beamSpanDesignInput_0.Width);
		handler.AppendLiteral(" mm, h = ");
		handler.AppendFormatted(beamSpanDesignInput_0.Height);
		handler.AppendLiteral(" mm");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(49, 2, stringBuilder2);
		handler.AppendLiteral("Lop bao ve a = ");
		handler.AppendFormatted(beamSpanDesignInput_0.Cover);
		handler.AppendLiteral(" mm -> Chieu cao lam viec h0 = ");
		handler.AppendFormatted(beamSpanDesignInput_0.Height - beamSpanDesignInput_0.Cover);
		handler.AppendLiteral(" mm");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(44, 3, stringBuilder2);
		handler.AppendLiteral("Vat lieu: Be tong ");
		handler.AppendFormatted(beamSpanDesignInput_0.ConcreteGrade);
		handler.AppendLiteral(", Cot thep doc ");
		handler.AppendFormatted(beamSpanDesignInput_0.LongitudinalRebarGrade);
		handler.AppendLiteral(", Thep dai ");
		handler.AppendFormatted(beamSpanDesignInput_0.StirrupRebarGrade);
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
		handler.AppendLiteral("Chieu dai nhip L = ");
		handler.AppendFormatted(beamSpanDesignInput_0.SpanLength, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- 1. TINH TOAN COT THEP DOC ---");
		stringBuilder.AppendLine("* GOI TRAI (Start):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
		handler.AppendLiteral("  - Moment uon tinh toan M_ult = ");
		handler.AppendFormatted(beamSpanDesignInput_0.M_supLeft, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(70, 3, stringBuilder2);
		handler.AppendLiteral("  - As yeu cau (Flexure+Crack+Min) As_yc = ");
		handler.AppendFormatted(spanRebarResult_0.Section_SupLeft.As_yc, "F2");
		handler.AppendLiteral(" cm2 (Uon: ");
		handler.AppendFormatted(spanRebarResult_0.Section_SupLeft.As_flex, "F2");
		handler.AppendLiteral(" cm2, Nut: ");
		handler.AppendFormatted(spanRebarResult_0.Section_SupLeft.As_crack, "F2");
		handler.AppendLiteral(" cm2)");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder.AppendLine($"  - Rebar bo tri: {spanRebarResult_0.Top_Left} (As_prov = {spanRebarResult_0.AsTop_Left_Provided:F2} cm2) -> " + ((!spanRebarResult_0.FlexPass_SupLeft) ? "KHONG DAT" : "DAT"));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("* GIUA NHIP (Span):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
		handler.AppendLiteral("  - Moment uon tinh toan M_ult = ");
		handler.AppendFormatted(beamSpanDesignInput_0.M_span, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(50, 3, stringBuilder2);
		handler.AppendLiteral("  - As yeu cau As_yc = ");
		handler.AppendFormatted(spanRebarResult_0.Section_Span.As_yc, "F2");
		handler.AppendLiteral(" cm2 (Uon: ");
		handler.AppendFormatted(spanRebarResult_0.Section_Span.As_flex, "F2");
		handler.AppendLiteral(" cm2, Nut: ");
		handler.AppendFormatted(spanRebarResult_0.Section_Span.As_crack, "F2");
		handler.AppendLiteral(" cm2)");
		stringBuilder11.AppendLine(ref handler);
		string value = (string.IsNullOrEmpty(spanRebarResult_0.Bottom_AddSpan) ? spanRebarResult_0.Bottom_CS : (spanRebarResult_0.Bottom_CS + " + " + spanRebarResult_0.Bottom_AddSpan));
		stringBuilder.AppendLine($"  - Rebar bo tri: {value} (As_prov = {spanRebarResult_0.AsBottom_Provided:F2} cm2) -> " + (spanRebarResult_0.FlexPass_Span ? "DAT" : "KHONG DAT"));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("* GOI PHAI (End):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
		handler.AppendLiteral("  - Moment uon tinh toan M_ult = ");
		handler.AppendFormatted(beamSpanDesignInput_0.M_supRight, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(50, 3, stringBuilder2);
		handler.AppendLiteral("  - As yeu cau As_yc = ");
		handler.AppendFormatted(spanRebarResult_0.Section_SupRight.As_yc, "F2");
		handler.AppendLiteral(" cm2 (Uon: ");
		handler.AppendFormatted(spanRebarResult_0.Section_SupRight.As_flex, "F2");
		handler.AppendLiteral(" cm2, Nut: ");
		handler.AppendFormatted(spanRebarResult_0.Section_SupRight.As_crack, "F2");
		handler.AppendLiteral(" cm2)");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder.AppendLine($"  - Rebar bo tri: {spanRebarResult_0.Top_Right} (As_prov = {spanRebarResult_0.AsTop_Right_Provided:F2} cm2) -> " + (spanRebarResult_0.FlexPass_SupRight ? "DAT" : "KHONG DAT"));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- 2. TINH TOAN THEP DAI (CAT) ---");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
		handler.AppendLiteral("  - Luc cat lon nhat tai goi: Q_max = ");
		handler.AppendFormatted(Math.Max(beamSpanDesignInput_0.Q_left, beamSpanDesignInput_0.Q_right), "F2");
		handler.AppendLiteral(" kN");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("  - Thep dai vung goi: ");
		handler.AppendFormatted(spanRebarResult_0.Stirrup_Support);
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
		handler.AppendLiteral("  - Thep dai vung nhip: ");
		handler.AppendFormatted(spanRebarResult_0.Stirrup_Mid);
		stringBuilder16.AppendLine(ref handler);
		stringBuilder.AppendLine("  - Kiem tra dieu kien cat: " + ((!spanRebarResult_0.ShearPass_Left || !spanRebarResult_0.ShearPass_Right) ? "KHONG DAT" : "DAT"));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- 3. KIEM TRA KHA NANG THI CONG ---");
		stringBuilder.AppendLine("  - Tieu chi khoang ho cot thep: " + spanRebarResult_0.ConstructabilityNote);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("=> KET LUAN CHUNG: " + (spanRebarResult_0.IsAllPass ? "DAT YEU CAU THIET KE" : "KHONG DAT"));
		return stringBuilder.ToString();
	}

	private double VEpxHBsBda9()
	{
		if (!double.TryParse(qEuxUQSAjE8, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return 1.1;
		}
		return result;
	}

	private ConcreteGrade kWNxHG1Bdyg(string string_22)
	{
		if (!string.IsNullOrEmpty(string_22))
		{
			string text = string_22.ToUpper().Replace(".", "_").Replace(" ", "");
			if (text.Contains("B15"))
			{
				return ConcreteGrade.B15;
			}
			if (text.Contains("B20"))
			{
				return ConcreteGrade.B20;
			}
			if (!text.Contains("B22_5") && !text.Contains("B225"))
			{
				if (!text.Contains("B25"))
				{
					if (text.Contains("B30"))
					{
						return ConcreteGrade.B30;
					}
					if (text.Contains("B35"))
					{
						return ConcreteGrade.B35;
					}
					if (!text.Contains("B40"))
					{
						if (text.Contains("B45"))
						{
							return ConcreteGrade.B45;
						}
						if (text.Contains("B50"))
						{
							return ConcreteGrade.B50;
						}
						return ConcreteGrade.B25;
					}
					return ConcreteGrade.B40;
				}
				return ConcreteGrade.B25;
			}
			return ConcreteGrade.B22_5;
		}
		return ConcreteGrade.B25;
	}

	private RebarGrade oCNxHhWUliq(string string_22)
	{
		if (string.IsNullOrEmpty(string_22))
		{
			return RebarGrade.CB400V;
		}
		string text = string_22.ToUpper().Replace("-", "").Replace(" ", "");
		if (text.Contains("CB240T"))
		{
			return RebarGrade.CB240T;
		}
		if (text.Contains("CB300T"))
		{
			return RebarGrade.CB300T;
		}
		if (text.Contains("CB300V"))
		{
			return RebarGrade.CB300V;
		}
		if (!text.Contains("CB400V"))
		{
			if (!text.Contains("CB500V"))
			{
				return RebarGrade.CB400V;
			}
			return RebarGrade.CB500V;
		}
		return RebarGrade.CB400V;
	}

	private void UcMxHwtJN7x(object object_2, double double_11)
	{
		if (lmYxLurcWj1 || !(object_2 is GradeBeamBatchItem gradeBeamBatchItem))
		{
			return;
		}
		lmYxLurcWj1 = true;
		try
		{
			foreach (GradeBeamBatchItem gradeBeamDesignResult in GradeBeamDesignResults)
			{
				if (gradeBeamDesignResult != gradeBeamBatchItem && Math.Abs(gradeBeamDesignResult.Cover - double_11) > 0.1)
				{
					gradeBeamDesignResult.Cover = double_11;
				}
			}
		}
		finally
		{
			lmYxLurcWj1 = false;
		}
	}

	private void u1oxHQ2pfhv(object sender, PropertyChangedEventArgs e)
	{
		if ((!(e.PropertyName == "RebarProvidedTop") && !(e.PropertyName == "RebarProvidedBot")) || !(sender is GradeBeamBatchItem gradeBeamBatchItem))
		{
			return;
		}
		kWNxHG1Bdyg(SelectedBeamMat);
		oCNxHhWUliq(SelectedBeamLongRebarGrade);
		oCNxHhWUliq(SelectedBeamStirrupRebarGrade);
		if (e.PropertyName == "RebarProvidedTop")
		{
			if (gradeBeamBatchItem.MomentServiceLTop <= 0.0 && !(gradeBeamBatchItem.MomentServiceSTop > 0.0))
			{
				gradeBeamBatchItem.CrackWidthTop = 0.0;
				gradeBeamBatchItem.IsPassCrackTop = true;
			}
			else
			{
				BeamDesignInput beamDesignInput = cRYxH6tqNbg(gradeBeamBatchItem, gradeBeamBatchItem.MomentTop, gradeBeamBatchItem.ACalcTop, gradeBeamBatchItem.MomentServiceSTop, gradeBeamBatchItem.MomentServiceLTop);
				beamDesignInput.LongitudinalBarDiameter = ysYxHSZN5Dh(gradeBeamBatchItem.RebarProvidedTop);
				CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(beamDesignInput, gradeBeamBatchItem.AsProvidedTopArea, gradeBeamBatchItem.AsProvidedBotArea, gradeBeamBatchItem.ACalcTop, gradeBeamBatchItem.ACalcBot);
				gradeBeamBatchItem.CrackWidthTop = Math.Round(Math.Max(crackCheckResult.AcrcLong, crackCheckResult.AcrcShort), 3);
				gradeBeamBatchItem.IsPassCrackTop = crackCheckResult.IsPass;
			}
		}
		if (e.PropertyName == "RebarProvidedBot")
		{
			if (gradeBeamBatchItem.MomentServiceLBot <= 0.0 && gradeBeamBatchItem.MomentServiceSBot <= 0.0)
			{
				gradeBeamBatchItem.CrackWidthBot = 0.0;
				gradeBeamBatchItem.IsPassCrackBot = true;
			}
			else
			{
				BeamDesignInput beamDesignInput2 = cRYxH6tqNbg(gradeBeamBatchItem, gradeBeamBatchItem.MomentBot, gradeBeamBatchItem.ACalcBot, gradeBeamBatchItem.MomentServiceSBot, gradeBeamBatchItem.MomentServiceLBot);
				beamDesignInput2.LongitudinalBarDiameter = ysYxHSZN5Dh(gradeBeamBatchItem.RebarProvidedBot);
				CrackCheckResult crackCheckResult2 = BeamCrackCalculator.Calculate(beamDesignInput2, gradeBeamBatchItem.AsProvidedBotArea, gradeBeamBatchItem.AsProvidedTopArea, gradeBeamBatchItem.ACalcBot, gradeBeamBatchItem.ACalcTop);
				gradeBeamBatchItem.CrackWidthBot = Math.Round(Math.Max(crackCheckResult2.AcrcLong, crackCheckResult2.AcrcShort), 3);
				gradeBeamBatchItem.IsPassCrackBot = crackCheckResult2.IsPass;
			}
		}
		string string_ = wj4xHDUdm7Q(gradeBeamBatchItem.X1, gradeBeamBatchItem.Y1);
		string string_2 = wj4xHDUdm7Q(gradeBeamBatchItem.X2, gradeBeamBatchItem.Y2);
		gradeBeamBatchItem.Details = VXBxHIWBWja(gradeBeamBatchItem.Id, gradeBeamBatchItem.GroupDetailName, string_, string_2, gradeBeamBatchItem.EtabsName, gradeBeamBatchItem.b, gradeBeamBatchItem.h, gradeBeamBatchItem.SpanLength, gradeBeamBatchItem.Location, gradeBeamBatchItem);
	}

	private BeamDesignInput cRYxH6tqNbg(GradeBeamBatchItem gradeBeamBatchItem_1, double double_11, double double_12, double double_13 = 0.0, double double_14 = 0.0)
	{
		ConcreteGrade concreteGrade = kWNxHG1Bdyg(SelectedBeamMat);
		RebarGrade longitudinalRebarGrade = oCNxHhWUliq(SelectedBeamLongRebarGrade);
		RebarGrade stirrupRebarGrade = oCNxHhWUliq(SelectedBeamStirrupRebarGrade);
		return new BeamDesignInput
		{
			ConcreteGrade = concreteGrade,
			LongitudinalRebarGrade = longitudinalRebarGrade,
			StirrupRebarGrade = stirrupRebarGrade,
			Width = gradeBeamBatchItem_1.b,
			Height = gradeBeamBatchItem_1.h,
			Cover = double_12,
			MomentM = double_11,
			MomentServiceS = double_13,
			MomentServiceL = double_14,
			SpanLength = gradeBeamBatchItem_1.SpanLength,
			BoundaryCondition = BeamBoundaryCondition.ContinuousBeam,
			CrackLimitShort = 0.4,
			CrackLimitLong = 0.3
		};
	}

	private void d6qxHrFcJoT(GradeBeamBatchItem gradeBeamBatchItem_1, BeamRebarConfig beamRebarConfig_0, double double_11)
	{
		ConcreteGrade grade = kWNxHG1Bdyg(SelectedBeamMat);
		oCNxHhWUliq(SelectedBeamLongRebarGrade);
		RebarGrade rebarGrade_ = oCNxHhWUliq(SelectedBeamStirrupRebarGrade);
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(grade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
		double rbt = concrete.Rbt;
		double rsw = b05F6bjIu0jYBC0XB7u3.Rsw;
		gradeBeamBatchItem_1.Rbt = rbt;
		gradeBeamBatchItem_1.Rsw = rsw;
		BeamDesignInput input = cRYxH6tqNbg(gradeBeamBatchItem_1, gradeBeamBatchItem_1.MomentTop, gradeBeamBatchItem_1.Cover);
		if (gradeBeamBatchItem_1.MomentTop <= 0.0)
		{
			gradeBeamBatchItem_1.AsRequiredTop = 0.0;
			gradeBeamBatchItem_1.RebarProvidedTop = BeamRebarArranger.TKhjwy4WyQH(gradeBeamBatchItem_1.b, 0.0, beamRebarConfig_0);
		}
		else
		{
			BeamFlexureResult beamFlexureResult2 = BeamFlexureCalculator.Calculate(input);
			gradeBeamBatchItem_1.AsRequiredTop = Math.Round(beamFlexureResult2.AsRequired, 2);
			gradeBeamBatchItem_1.RebarProvidedTop = BeamRebarArranger.TKhjwy4WyQH(gradeBeamBatchItem_1.b, gradeBeamBatchItem_1.AsRequiredTop * double_11, beamRebarConfig_0);
		}
		if (!(gradeBeamBatchItem_1.MomentTop <= 0.0))
		{
			BeamFlexureResult beamFlexureResult3 = BeamFlexureCalculator.Calculate(cRYxH6tqNbg(gradeBeamBatchItem_1, gradeBeamBatchItem_1.MomentTop, gradeBeamBatchItem_1.ACalcTop));
			gradeBeamBatchItem_1.AsRequiredTop = Math.Round(beamFlexureResult3.AsRequired, 2);
			gradeBeamBatchItem_1.EvaluatePassFail();
		}
		BeamDesignInput input2 = cRYxH6tqNbg(gradeBeamBatchItem_1, gradeBeamBatchItem_1.MomentBot, gradeBeamBatchItem_1.Cover);
		if (gradeBeamBatchItem_1.MomentBot <= 0.0)
		{
			gradeBeamBatchItem_1.AsRequiredBot = 0.0;
			gradeBeamBatchItem_1.RebarProvidedBot = BeamRebarArranger.TKhjwy4WyQH(gradeBeamBatchItem_1.b, 0.0, beamRebarConfig_0);
		}
		else
		{
			BeamFlexureResult beamFlexureResult4 = BeamFlexureCalculator.Calculate(input2);
			gradeBeamBatchItem_1.AsRequiredBot = Math.Round(beamFlexureResult4.AsRequired, 2);
			gradeBeamBatchItem_1.RebarProvidedBot = BeamRebarArranger.TKhjwy4WyQH(gradeBeamBatchItem_1.b, gradeBeamBatchItem_1.AsRequiredBot * double_11, beamRebarConfig_0);
		}
		if (!(gradeBeamBatchItem_1.MomentBot <= 0.0))
		{
			BeamFlexureResult beamFlexureResult5 = BeamFlexureCalculator.Calculate(cRYxH6tqNbg(gradeBeamBatchItem_1, gradeBeamBatchItem_1.MomentBot, gradeBeamBatchItem_1.ACalcBot));
			gradeBeamBatchItem_1.AsRequiredBot = Math.Round(beamFlexureResult5.AsRequired, 2);
			gradeBeamBatchItem_1.EvaluatePassFail();
		}
		if (!(gradeBeamBatchItem_1.MomentServiceLTop <= 0.0) || gradeBeamBatchItem_1.MomentServiceSTop > 0.0)
		{
			BeamDesignInput beamDesignInput = cRYxH6tqNbg(gradeBeamBatchItem_1, gradeBeamBatchItem_1.MomentTop, gradeBeamBatchItem_1.ACalcTop, gradeBeamBatchItem_1.MomentServiceSTop, gradeBeamBatchItem_1.MomentServiceLTop);
			beamDesignInput.LongitudinalBarDiameter = ysYxHSZN5Dh(gradeBeamBatchItem_1.RebarProvidedTop);
			CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(beamDesignInput, gradeBeamBatchItem_1.AsProvidedTopArea, gradeBeamBatchItem_1.AsProvidedBotArea, gradeBeamBatchItem_1.ACalcTop, gradeBeamBatchItem_1.ACalcBot);
			gradeBeamBatchItem_1.CrackWidthTop = Math.Round(Math.Max(crackCheckResult.AcrcLong, crackCheckResult.AcrcShort), 3);
			gradeBeamBatchItem_1.IsPassCrackTop = crackCheckResult.IsPass;
		}
		else
		{
			gradeBeamBatchItem_1.CrackWidthTop = 0.0;
			gradeBeamBatchItem_1.IsPassCrackTop = true;
		}
		if (!(gradeBeamBatchItem_1.MomentServiceLBot <= 0.0) || !(gradeBeamBatchItem_1.MomentServiceSBot <= 0.0))
		{
			BeamDesignInput beamDesignInput2 = cRYxH6tqNbg(gradeBeamBatchItem_1, gradeBeamBatchItem_1.MomentBot, gradeBeamBatchItem_1.ACalcBot, gradeBeamBatchItem_1.MomentServiceSBot, gradeBeamBatchItem_1.MomentServiceLBot);
			beamDesignInput2.LongitudinalBarDiameter = ysYxHSZN5Dh(gradeBeamBatchItem_1.RebarProvidedBot);
			CrackCheckResult crackCheckResult2 = BeamCrackCalculator.Calculate(beamDesignInput2, gradeBeamBatchItem_1.AsProvidedBotArea, gradeBeamBatchItem_1.AsProvidedTopArea, gradeBeamBatchItem_1.ACalcBot, gradeBeamBatchItem_1.ACalcTop);
			gradeBeamBatchItem_1.CrackWidthBot = Math.Round(Math.Max(crackCheckResult2.AcrcLong, crackCheckResult2.AcrcShort), 3);
			gradeBeamBatchItem_1.IsPassCrackBot = crackCheckResult2.IsPass;
		}
		else
		{
			gradeBeamBatchItem_1.CrackWidthBot = 0.0;
			gradeBeamBatchItem_1.IsPassCrackBot = true;
		}
		BeamDesignInput beamDesignInput3 = cRYxH6tqNbg(gradeBeamBatchItem_1, 0.0, Math.Max(gradeBeamBatchItem_1.ACalcTop, gradeBeamBatchItem_1.ACalcBot));
		beamDesignInput3.ShearQ = gradeBeamBatchItem_1.ShearQ;
		BeamShearCalculator.Calculate(beamDesignInput3);
		gradeBeamBatchItem_1.QswRequired = 0.0;
		BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH = BeamRebarArranger.u5bjwWiO0qa(gradeBeamBatchItem_1.b, gradeBeamBatchItem_1.h, gradeBeamBatchItem_1.ShearQ, beamRebarConfig_0, gradeBeamBatchItem_1.Location);
		gradeBeamBatchItem_1.StirrupLegs = ihEFFOBcapKuAA1X8AH.wIcBcKCwBUx;
		gradeBeamBatchItem_1.StirrupDiam = ihEFFOBcapKuAA1X8AH.Diameter;
		gradeBeamBatchItem_1.StirrupSpacing = ihEFFOBcapKuAA1X8AH.Spacing;
		gradeBeamBatchItem_1.StirrupProvided = ihEFFOBcapKuAA1X8AH.ToString();
		gradeBeamBatchItem_1.EvaluatePassFail();
	}

	private void YMCxHXWZ3Pi(GradeBeamBatchItem gradeBeamBatchItem_1, GradeBeamBatchItem gradeBeamBatchItem_2, GradeBeamBatchItem gradeBeamBatchItem_3)
	{
		ConcreteGrade concreteGrade_ = kWNxHG1Bdyg(SelectedBeamMat);
		RebarGrade rebarGrade_ = oCNxHhWUliq(SelectedBeamLongRebarGrade);
		RebarGrade rebarGrade_2 = oCNxHhWUliq(SelectedBeamStirrupRebarGrade);
		YFRxH0aSVwT(gradeBeamBatchItem_1, gradeBeamBatchItem_1, concreteGrade_, rebarGrade_, rebarGrade_2, bool_23: true);
		YFRxH0aSVwT(gradeBeamBatchItem_1, gradeBeamBatchItem_1, concreteGrade_, rebarGrade_, rebarGrade_2, bool_23: false);
		YFRxH0aSVwT(gradeBeamBatchItem_2, gradeBeamBatchItem_2, concreteGrade_, rebarGrade_, rebarGrade_2, bool_23: true);
		YFRxH0aSVwT(gradeBeamBatchItem_2, gradeBeamBatchItem_2, concreteGrade_, rebarGrade_, rebarGrade_2, bool_23: false);
		YFRxH0aSVwT(gradeBeamBatchItem_3, gradeBeamBatchItem_3, concreteGrade_, rebarGrade_, rebarGrade_2, bool_23: true);
		YFRxH0aSVwT(gradeBeamBatchItem_3, gradeBeamBatchItem_3, concreteGrade_, rebarGrade_, rebarGrade_2, bool_23: false);
	}

	private void YFRxH0aSVwT(GradeBeamBatchItem gradeBeamBatchItem_1, GradeBeamBatchItem gradeBeamBatchItem_2, ConcreteGrade concreteGrade_0, RebarGrade rebarGrade_0, RebarGrade rebarGrade_1, bool bool_23)
	{
		double value = ((!bool_23) ? gradeBeamBatchItem_1.MomentServiceSBot : gradeBeamBatchItem_1.MomentServiceSTop);
		double value2 = (bool_23 ? gradeBeamBatchItem_1.MomentServiceLTop : gradeBeamBatchItem_1.MomentServiceLBot);
		double num = (bool_23 ? gradeBeamBatchItem_1.AsProvidedTopArea : gradeBeamBatchItem_1.AsProvidedBotArea);
		double aspProvided = (bool_23 ? gradeBeamBatchItem_2.AsProvidedBotArea : gradeBeamBatchItem_2.AsProvidedTopArea);
		double num2 = ((!bool_23) ? gradeBeamBatchItem_1.ACalcBot : gradeBeamBatchItem_1.ACalcTop);
		double a_p = (bool_23 ? gradeBeamBatchItem_2.ACalcBot : gradeBeamBatchItem_2.ACalcTop);
		string string_ = ((!bool_23) ? gradeBeamBatchItem_1.RebarProvidedBot : gradeBeamBatchItem_1.RebarProvidedTop);
		if (!(Math.Abs(value) > 0.001) || !(num > 0.0))
		{
			if (!bool_23)
			{
				gradeBeamBatchItem_1.CrackWidthBot = 0.0;
				gradeBeamBatchItem_1.IsPassCrackBot = true;
			}
			else
			{
				gradeBeamBatchItem_1.CrackWidthTop = 0.0;
				gradeBeamBatchItem_1.IsPassCrackTop = true;
			}
			return;
		}
		CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(new BeamDesignInput
		{
			Width = gradeBeamBatchItem_1.b,
			Height = gradeBeamBatchItem_1.h,
			Cover = num2,
			ConcreteGrade = concreteGrade_0,
			LongitudinalRebarGrade = rebarGrade_0,
			StirrupRebarGrade = rebarGrade_1,
			MomentM = 0.0,
			ShearQ = 0.0,
			MomentServiceS = Math.Abs(value),
			MomentServiceL = Math.Abs(value2),
			SpanLength = gradeBeamBatchItem_1.SpanLength,
			BoundaryCondition = BeamBoundaryCondition.ContinuousBeam,
			LongitudinalBarDiameter = ysYxHSZN5Dh(string_)
		}, num, aspProvided, num2, a_p);
		if (!bool_23)
		{
			gradeBeamBatchItem_1.CrackWidthBot = Math.Round(Math.Max(crackCheckResult.AcrcLong, crackCheckResult.AcrcShort), 3);
			gradeBeamBatchItem_1.IsPassCrackBot = crackCheckResult.IsPass;
		}
		else
		{
			gradeBeamBatchItem_1.CrackWidthTop = Math.Round(Math.Max(crackCheckResult.AcrcLong, crackCheckResult.AcrcShort), 3);
			gradeBeamBatchItem_1.IsPassCrackTop = crackCheckResult.IsPass;
		}
	}

	private GradeBeamBatchItem i17xH2rRa22(string string_22, string string_23, string string_24, string string_25, double double_11, double double_12, double double_13, string string_26, EtabsBeamForceItem etabsBeamForceItem_0, EtabsBeamForceItem etabsBeamForceItem_1, EtabsBeamForceItem etabsBeamForceItem_2, bool bool_23, double double_14, double double_15, double double_16, double double_17)
	{
		GradeBeamBatchItem gradeBeamBatchItem = new GradeBeamBatchItem
		{
			Id = string_22,
			GroupName = string_22,
			GroupDetailName = string_23,
			RevitBeamName = string_24,
			EtabsName = string_25,
			b = double_11,
			h = double_12,
			SpanLength = double_13,
			Location = string_26,
			Cover = GradeBeamCover,
			StoryName = SelectedStory,
			X1 = double_14,
			Y1 = double_15,
			X2 = double_16,
			Y2 = double_17
		};
		EtabsBeamForceItem etabsBeamForceItem = t3XxHfDOTSr(etabsBeamForceItem_0, bool_23);
		EtabsBeamForceItem etabsBeamForceItem2 = t3XxHfDOTSr(etabsBeamForceItem_1, bool_23);
		EtabsBeamForceItem etabsBeamForceItem3 = t3XxHfDOTSr(etabsBeamForceItem_2, bool_23);
		if (etabsBeamForceItem != null)
		{
			if (string_26 == "Start")
			{
				gradeBeamBatchItem.MomentTop = Math.Round(etabsBeamForceItem.M3_Start_Top, 2);
				gradeBeamBatchItem.MomentBot = Math.Round(etabsBeamForceItem.M3_Start_Bot, 2);
				gradeBeamBatchItem.ShearQ = Math.Round(etabsBeamForceItem.V2_Start, 2);
			}
			else if (string_26 == "End")
			{
				gradeBeamBatchItem.MomentTop = Math.Round(etabsBeamForceItem.M3_End_Top, 2);
				gradeBeamBatchItem.MomentBot = Math.Round(etabsBeamForceItem.M3_End_Bot, 2);
				gradeBeamBatchItem.ShearQ = Math.Round(etabsBeamForceItem.V2_End, 2);
			}
			else
			{
				gradeBeamBatchItem.MomentTop = Math.Round(etabsBeamForceItem.M3_Mid_Top, 2);
				gradeBeamBatchItem.MomentBot = Math.Round(etabsBeamForceItem.M3_Mid_Bot, 2);
				gradeBeamBatchItem.ShearQ = Math.Round((etabsBeamForceItem.V2_Start + etabsBeamForceItem.V2_End) / 2.0, 2);
			}
		}
		if (etabsBeamForceItem2 != null)
		{
			if (!(string_26 == "Start"))
			{
				if (string_26 == "End")
				{
					gradeBeamBatchItem.MomentServiceSTop = Math.Round(etabsBeamForceItem2.M3_End_Top, 2);
					gradeBeamBatchItem.MomentServiceSBot = Math.Round(etabsBeamForceItem2.M3_End_Bot, 2);
				}
				else
				{
					gradeBeamBatchItem.MomentServiceSTop = Math.Round(etabsBeamForceItem2.M3_Mid_Top, 2);
					gradeBeamBatchItem.MomentServiceSBot = Math.Round(etabsBeamForceItem2.M3_Mid_Bot, 2);
				}
			}
			else
			{
				gradeBeamBatchItem.MomentServiceSTop = Math.Round(etabsBeamForceItem2.M3_Start_Top, 2);
				gradeBeamBatchItem.MomentServiceSBot = Math.Round(etabsBeamForceItem2.M3_Start_Bot, 2);
			}
		}
		if (etabsBeamForceItem3 != null)
		{
			if (!(string_26 == "Start"))
			{
				if (!(string_26 == "End"))
				{
					gradeBeamBatchItem.MomentServiceLTop = Math.Round(etabsBeamForceItem3.M3_Mid_Top, 2);
					gradeBeamBatchItem.MomentServiceLBot = Math.Round(etabsBeamForceItem3.M3_Mid_Bot, 2);
				}
				else
				{
					gradeBeamBatchItem.MomentServiceLTop = Math.Round(etabsBeamForceItem3.M3_End_Top, 2);
					gradeBeamBatchItem.MomentServiceLBot = Math.Round(etabsBeamForceItem3.M3_Start_Bot, 2);
				}
			}
			else
			{
				gradeBeamBatchItem.MomentServiceLTop = Math.Round(etabsBeamForceItem3.M3_Start_Top, 2);
				gradeBeamBatchItem.MomentServiceLBot = Math.Round(etabsBeamForceItem3.M3_Start_Bot, 2);
			}
		}
		if (etabsBeamForceItem2 != null)
		{
			gradeBeamBatchItem.M3_7Points_Sls = etabsBeamForceItem2.M3_7Points;
		}
		if (etabsBeamForceItem3 != null)
		{
			gradeBeamBatchItem.M3_7Points_Long = etabsBeamForceItem3.M3_7Points;
		}
		gradeBeamBatchItem.CoverChanged += UcMxHwtJN7x;
		gradeBeamBatchItem.PropertyChanged += u1oxHQ2pfhv;
		return gradeBeamBatchItem;
	}

	private EtabsBeamForceItem t3XxHfDOTSr(EtabsBeamForceItem etabsBeamForceItem_0, bool bool_23)
	{
		if (etabsBeamForceItem_0 != null)
		{
			if (!bool_23)
			{
				return etabsBeamForceItem_0;
			}
			EtabsBeamForceItem etabsBeamForceItem = new EtabsBeamForceItem
			{
				BeamElement = etabsBeamForceItem_0.BeamElement,
				LoadCaseCombo = etabsBeamForceItem_0.LoadCaseCombo,
				M3_Start_Top = etabsBeamForceItem_0.M3_End_Top,
				M3_Start_Bot = etabsBeamForceItem_0.M3_End_Bot,
				M3_End_Top = etabsBeamForceItem_0.M3_Start_Top,
				M3_End_Bot = etabsBeamForceItem_0.M3_Start_Bot,
				M3_Mid_Top = etabsBeamForceItem_0.M3_Mid_Top,
				M3_Mid_Bot = etabsBeamForceItem_0.M3_Mid_Bot,
				V2_Start = etabsBeamForceItem_0.V2_End,
				V2_End = etabsBeamForceItem_0.V2_Start
			};
			if (etabsBeamForceItem_0.M3_7Points != null && etabsBeamForceItem_0.M3_7Points.Length == 7)
			{
				etabsBeamForceItem.M3_7Points = Enumerable.Reverse(etabsBeamForceItem_0.M3_7Points).ToArray();
			}
			return etabsBeamForceItem;
		}
		return null;
	}

	private string VXBxHIWBWja(string string_22, string string_23, string string_24, string string_25, string string_26, double double_11, double double_12, double double_13, string string_27, GradeBeamBatchItem gradeBeamBatchItem_1)
	{
		StringBuilder stringBuilder2;
		StringBuilder stringBuilder = (stringBuilder2 = new StringBuilder());
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(59, 3, stringBuilder2);
		handler.AppendLiteral("====== DIEN GIAI CHI TIET THIET KE DAM MONG: ");
		handler.AppendFormatted(string_23);
		handler.AppendLiteral(" (");
		handler.AppendFormatted(string_24);
		handler.AppendLiteral(" -> ");
		handler.AppendFormatted(string_25);
		handler.AppendLiteral(") ======");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(22, 2, stringBuilder2);
		handler.AppendLiteral("Frame ETABS: ");
		handler.AppendFormatted(string_26);
		handler.AppendLiteral(" | Tang: ");
		handler.AppendFormatted(SelectedStory);
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
		handler.AppendLiteral("Vi tri mat cat: ");
		handler.AppendFormatted(string_27);
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(38, 2, stringBuilder2);
		handler.AppendLiteral("Kich thuoc tiet dien: b = ");
		handler.AppendFormatted(double_11, "F0");
		handler.AppendLiteral(" mm, h = ");
		handler.AppendFormatted(double_12, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
		handler.AppendLiteral("Chieu dai nhip L = ");
		handler.AppendFormatted(double_13, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder2);
		handler.AppendLiteral("Lop bao ve a = ");
		handler.AppendFormatted(GradeBeamCover, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(40, 3, stringBuilder2);
		handler.AppendLiteral("Vat lieu: Be tong ");
		handler.AppendFormatted(SelectedBeamMat);
		handler.AppendLiteral(", Thep doc ");
		handler.AppendFormatted(SelectedBeamLongRebarGrade);
		handler.AppendLiteral(", Thep dai ");
		handler.AppendFormatted(SelectedBeamStirrupRebarGrade);
		stringBuilder9.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- 1. TINH TOAN COT THEP DOC ---");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(46, 2, stringBuilder2);
		handler.AppendLiteral("  - Tho Tren (Top): M_ult = ");
		handler.AppendFormatted(gradeBeamBatchItem_1.MomentTop, "F2");
		handler.AppendLiteral(" kNm, M_ser = ");
		handler.AppendFormatted(gradeBeamBatchItem_1.MomentServiceSTop, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder.AppendLine($"    As_yc = {gradeBeamBatchItem_1.AsRequiredTop:F2} cm2, Thep chon: {gradeBeamBatchItem_1.RebarProvidedTop} (As_prov = {gradeBeamBatchItem_1.AsProvidedTopArea:F2} cm2) -> " + ((!gradeBeamBatchItem_1.IsPassTop) ? "FAIL" : "DAT"));
		stringBuilder.AppendLine($"    Be rong khe nut acrc = {gradeBeamBatchItem_1.CrackWidthTop:F3} mm -> " + (gradeBeamBatchItem_1.IsPassCrackTop ? "DAT" : "FAIL"));
		stringBuilder.AppendLine();
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(46, 2, stringBuilder2);
		handler.AppendLiteral("  - Tho Duoi (Bot): M_ult = ");
		handler.AppendFormatted(gradeBeamBatchItem_1.MomentBot, "F2");
		handler.AppendLiteral(" kNm, M_ser = ");
		handler.AppendFormatted(gradeBeamBatchItem_1.MomentServiceSBot, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder.AppendLine($"    As_yc = {gradeBeamBatchItem_1.AsRequiredBot:F2} cm2, Thep chon: {gradeBeamBatchItem_1.RebarProvidedBot} (As_prov = {gradeBeamBatchItem_1.AsProvidedBotArea:F2} cm2) -> " + ((!gradeBeamBatchItem_1.IsPassBot) ? "FAIL" : "DAT"));
		stringBuilder.AppendLine($"    Be rong khe nut acrc = {gradeBeamBatchItem_1.CrackWidthBot:F3} mm -> " + ((!gradeBeamBatchItem_1.IsPassCrackBot) ? "FAIL" : "DAT"));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- 2. TINH TOAN COT THEP DAI ---");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(29, 1, stringBuilder2);
		handler.AppendLiteral("  - Luc cat thiet ke: Q = ");
		handler.AppendFormatted(gradeBeamBatchItem_1.ShearQ, "F2");
		handler.AppendLiteral(" kN");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(39, 4, stringBuilder2);
		handler.AppendLiteral("  - Cot dai bo tri: ");
		handler.AppendFormatted(gradeBeamBatchItem_1.StirrupProvided);
		handler.AppendLiteral(" (Legs: ");
		handler.AppendFormatted(gradeBeamBatchItem_1.StirrupLegs);
		handler.AppendLiteral(", d: ");
		handler.AppendFormatted(gradeBeamBatchItem_1.StirrupDiam);
		handler.AppendLiteral(", s: ");
		handler.AppendFormatted(gradeBeamBatchItem_1.StirrupSpacing);
		handler.AppendLiteral(")");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder.AppendLine($"  - Kha nang chiu cat: Qu = {gradeBeamBatchItem_1.QuProvided:F2} kN -> " + (gradeBeamBatchItem_1.IsPassShear ? "DAT" : "FAIL"));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("=> KET LUAN CHUNG: " + ((gradeBeamBatchItem_1.IsPassTop && gradeBeamBatchItem_1.IsPassBot && gradeBeamBatchItem_1.IsPassShear && gradeBeamBatchItem_1.IsPassCrack) ? "DAT YEU CAU THIET KE" : "KHONG DAT YEU CAU"));
		return stringBuilder.ToString();
	}

	private static string UBAxHyMOyxb(string string_22)
	{
		if (string.IsNullOrWhiteSpace(string_22))
		{
			return string_22;
		}
		return string_22.Split('+')[0].Trim();
	}

	private static int ysYxHSZN5Dh(string string_22)
	{
		if (!string.IsNullOrWhiteSpace(string_22))
		{
			try
			{
				string[] array = string_22.ToLower().Split('+')[0].Trim().Split('d');
				if (array.Length == 2 && int.TryParse(array[1], out var result))
				{
					return result;
				}
			}
			catch
			{
			}
			return 18;
		}
		return 0;
	}

	private void FQ2xHWL68pB()
	{
		try
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "HT Structural Strip Footing (*.htstripfooting)|*.htstripfooting",
				DefaultExt = ".htstripfooting",
				FileName = "TinhMongBang_Session.htstripfooting"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				MongBangProjectState suemEAxCOeXVpa1p2wmO_ = new MongBangProjectState
				{
					Profile = Profile,
					TempFootings = TempFootings.ToList(),
					JointPads = JointPads.ToList(),
					CapStripDesignResults = CapStripDesignResults.ToList(),
					GradeBeamDesignResults = GradeBeamDesignResults.ToList(),
					EtabsStripForces = EtabsStripForces.ToList(),
					EtabsBeamForces = EtabsBeamForces.ToList(),
					GridLinesXJson = JsonConvert.SerializeObject(GridLinesX),
					GridLinesYJson = JsonConvert.SerializeObject(GridLinesY),
					ColumnsJson = JsonConvert.SerializeObject(Columns),
					BeamsJson = JsonConvert.SerializeObject(Beams),
					SlabsJson = JsonConvert.SerializeObject(Slabs),
					RefColumnsJson = JsonConvert.SerializeObject(RefColumns),
					BaseReactionsJson = JsonConvert.SerializeObject(t1sxLQnliJB),
					CapCoverTop = CapCoverTop,
					CapCoverBot = CapCoverBot,
					CapSafetyFactorTop = CapSafetyFactorTop,
					CapSafetyFactorBot = CapSafetyFactorBot,
					SelectedCapConcreteGrade = SelectedCapConcreteGrade,
					SelectedCapRebarGrade = SelectedCapRebarGrade,
					AllowedRebarDiameters = AllowedRebarDiameters.ToList(),
					SelectedSlabUlsCombo = SelectedSlabUlsCombo,
					AvailableSlabUlsCombos = AvailableSlabUlsCombos.ToList(),
					SelectedBeamMat = SelectedBeamMat,
					SelectedBeamLongRebarGrade = SelectedBeamLongRebarGrade,
					SelectedBeamStirrupRebarGrade = SelectedBeamStirrupRebarGrade,
					GradeBeamCover = GradeBeamCover,
					BeamSafetyFactor = BeamSafetyFactor,
					SelectedBeamUlsCombo = SelectedBeamUlsCombo,
					SelectedBeamSlsCombo = SelectedBeamSlsCombo,
					SelectedBeamSlsLongCombo = SelectedBeamSlsLongCombo,
					AutoCheckCrack = AutoCheckCrack,
					SelectedKsMethodIndex = SelectedKsMethodIndex,
					BearingCapacityRtc = BearingCapacityRtc,
					ExpectedSettlementS = ExpectedSettlementS,
					BowlesSafetyFactor = BowlesSafetyFactor,
					KsSubgrade = KsSubgrade,
					ShouldReleaseBase = ShouldReleaseBase,
					ExportZOffset = ExportZOffset,
					SoilBearingCapacity = SoilBearingCapacity,
					ShowGrid = ShowGrid,
					ShowColumns = ShowColumns,
					ShowBeams = ShowBeams,
					ShowSlabs = ShowSlabs,
					ShowFootingSlab = ShowFootingSlab,
					ShowFootingBeam = ShowFootingBeam,
					ShowBeamRebar = ShowBeamRebar,
					ShowBeamRebarLong = ShowBeamRebarLong,
					ShowBeamRebarStir = ShowBeamRebarStir,
					ShowCapRebarTop = ShowCapRebarTop,
					ShowCapRebarBot = ShowCapRebarBot,
					ShowBeamLabels = ShowBeamLabels,
					ShowBeamSections = ShowBeamSections,
					ShowRefColumns = ShowRefColumns,
					ShowColumnForceP = ShowColumnForceP,
					ShowRequiredArea = ShowRequiredArea,
					TargetSoftware = TargetSoftware,
					ConnectedEtabsFile = ConnectedEtabsFile,
					SelectedStory = SelectedStory,
					SelectedExportStory = SelectedExportStory,
					SelectedMaterial = SelectedMaterial,
					Stories = Stories.ToList(),
					Materials = Materials.ToList(),
					ReactionCombos = ReactionCombos.ToList(),
					SelectedReactionCombo = SelectedReactionCombo
				};
				MongBangProfileDatabase.jOpxiYqFOhs(saveFileDialog.FileName, suemEAxCOeXVpa1p2wmO_);
				MessageBox.Show("Lưu phiên tính móng băng thành công:\n" + Path.GetFileName(saveFileDialog.FileName), "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi lưu phiên: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void WyhxH8OfJuD()
	{
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "HT Structural Strip Footing (*.htstripfooting)|*.htstripfooting",
				DefaultExt = ".htstripfooting",
				Title = "Mở Phiên Tính Toán Móng Băng"
			};
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			MongBangProjectState mongBangProjectState = MongBangProfileDatabase.K2YxidbQcIf(openFileDialog.FileName);
			if (mongBangProjectState == null)
			{
				throw new Exception("Không thể đọc dữ liệu từ file đã chọn.");
			}
			if (mongBangProjectState.Profile != null)
			{
				Profile = mongBangProjectState.Profile;
			}
			TempFootings.Clear();
			foreach (StripFootingOnCanvas item in mongBangProjectState.TempFootings ?? new List<StripFootingOnCanvas>())
			{
				TempFootings.Add(item);
			}
			JointPads.Clear();
			if (mongBangProjectState.JointPads != null)
			{
				JointPads.AddRange(mongBangProjectState.JointPads);
			}
			CapStripDesignResults.Clear();
			foreach (SlabDesignResult item2 in mongBangProjectState.CapStripDesignResults ?? new List<SlabDesignResult>())
			{
				CapStripDesignResults.Add(item2);
			}
			GradeBeamDesignResults.Clear();
			foreach (GradeBeamBatchItem item3 in mongBangProjectState.GradeBeamDesignResults ?? new List<GradeBeamBatchItem>())
			{
				GradeBeamDesignResults.Add(item3);
			}
			EtabsStripForces.Clear();
			foreach (EtabsForceResult item4 in mongBangProjectState.EtabsStripForces ?? new List<EtabsForceResult>())
			{
				EtabsStripForces.Add(item4);
			}
			EtabsBeamForces.Clear();
			foreach (EtabsBeamForceItem item5 in mongBangProjectState.EtabsBeamForces ?? new List<EtabsBeamForceItem>())
			{
				EtabsBeamForces.Add(item5);
			}
			try
			{
				if (!string.IsNullOrEmpty(mongBangProjectState.GridLinesXJson))
				{
					GridLinesX = JsonConvert.DeserializeObject<List<object>>(mongBangProjectState.GridLinesXJson) ?? new List<object>();
				}
				if (!string.IsNullOrEmpty(mongBangProjectState.GridLinesYJson))
				{
					GridLinesY = JsonConvert.DeserializeObject<List<object>>(mongBangProjectState.GridLinesYJson) ?? new List<object>();
				}
				if (!string.IsNullOrEmpty(mongBangProjectState.ColumnsJson))
				{
					Columns = JsonConvert.DeserializeObject<List<object>>(mongBangProjectState.ColumnsJson) ?? new List<object>();
				}
				if (!string.IsNullOrEmpty(mongBangProjectState.BeamsJson))
				{
					Beams = JsonConvert.DeserializeObject<List<object>>(mongBangProjectState.BeamsJson) ?? new List<object>();
				}
				if (!string.IsNullOrEmpty(mongBangProjectState.SlabsJson))
				{
					Slabs = JsonConvert.DeserializeObject<List<object>>(mongBangProjectState.SlabsJson) ?? new List<object>();
				}
				if (!string.IsNullOrEmpty(mongBangProjectState.RefColumnsJson))
				{
					RefColumns = JsonConvert.DeserializeObject<List<object>>(mongBangProjectState.RefColumnsJson) ?? new List<object>();
				}
				if (!string.IsNullOrEmpty(mongBangProjectState.BaseReactionsJson))
				{
					t1sxLQnliJB = JsonConvert.DeserializeObject<List<object>>(mongBangProjectState.BaseReactionsJson) ?? new List<object>();
				}
			}
			catch
			{
			}
			CapCoverTop = mongBangProjectState.CapCoverTop;
			CapCoverBot = mongBangProjectState.CapCoverBot;
			CapSafetyFactorTop = mongBangProjectState.CapSafetyFactorTop;
			CapSafetyFactorBot = mongBangProjectState.CapSafetyFactorBot;
			if (!string.IsNullOrEmpty(mongBangProjectState.SelectedCapConcreteGrade))
			{
				SelectedCapConcreteGrade = mongBangProjectState.SelectedCapConcreteGrade;
			}
			if (!string.IsNullOrEmpty(mongBangProjectState.SelectedCapRebarGrade))
			{
				SelectedCapRebarGrade = mongBangProjectState.SelectedCapRebarGrade;
			}
			if (mongBangProjectState.AllowedRebarDiameters != null && mongBangProjectState.AllowedRebarDiameters.Count > 0)
			{
				AllowedRebarDiameters.Clear();
				foreach (CheckableItem allowedRebarDiameter in mongBangProjectState.AllowedRebarDiameters)
				{
					AllowedRebarDiameters.Add(allowedRebarDiameter);
				}
			}
			if (!string.IsNullOrEmpty(mongBangProjectState.SelectedSlabUlsCombo))
			{
				SelectedSlabUlsCombo = mongBangProjectState.SelectedSlabUlsCombo;
			}
			if (mongBangProjectState.AvailableSlabUlsCombos != null && mongBangProjectState.AvailableSlabUlsCombos.Count > 0)
			{
				AvailableSlabUlsCombos.Clear();
				foreach (SlabComboSelectionItem availableSlabUlsCombo in mongBangProjectState.AvailableSlabUlsCombos)
				{
					AvailableSlabUlsCombos.Add(availableSlabUlsCombo);
				}
			}
			if (!string.IsNullOrEmpty(mongBangProjectState.SelectedBeamMat))
			{
				SelectedBeamMat = mongBangProjectState.SelectedBeamMat;
			}
			if (!string.IsNullOrEmpty(mongBangProjectState.SelectedBeamLongRebarGrade))
			{
				SelectedBeamLongRebarGrade = mongBangProjectState.SelectedBeamLongRebarGrade;
			}
			if (!string.IsNullOrEmpty(mongBangProjectState.SelectedBeamStirrupRebarGrade))
			{
				SelectedBeamStirrupRebarGrade = mongBangProjectState.SelectedBeamStirrupRebarGrade;
			}
			GradeBeamCover = mongBangProjectState.GradeBeamCover;
			if (!string.IsNullOrEmpty(mongBangProjectState.BeamSafetyFactor))
			{
				BeamSafetyFactor = mongBangProjectState.BeamSafetyFactor;
			}
			if (!string.IsNullOrEmpty(mongBangProjectState.SelectedBeamUlsCombo))
			{
				SelectedBeamUlsCombo = mongBangProjectState.SelectedBeamUlsCombo;
			}
			if (!string.IsNullOrEmpty(mongBangProjectState.SelectedBeamSlsCombo))
			{
				SelectedBeamSlsCombo = mongBangProjectState.SelectedBeamSlsCombo;
			}
			if (!string.IsNullOrEmpty(mongBangProjectState.SelectedBeamSlsLongCombo))
			{
				SelectedBeamSlsLongCombo = mongBangProjectState.SelectedBeamSlsLongCombo;
			}
			AutoCheckCrack = mongBangProjectState.AutoCheckCrack;
			SelectedKsMethodIndex = mongBangProjectState.SelectedKsMethodIndex;
			BearingCapacityRtc = mongBangProjectState.BearingCapacityRtc;
			ExpectedSettlementS = mongBangProjectState.ExpectedSettlementS;
			BowlesSafetyFactor = mongBangProjectState.BowlesSafetyFactor;
			KsSubgrade = mongBangProjectState.KsSubgrade;
			ShouldReleaseBase = mongBangProjectState.ShouldReleaseBase;
			ExportZOffset = mongBangProjectState.ExportZOffset;
			SoilBearingCapacity = mongBangProjectState.SoilBearingCapacity;
			ShowGrid = mongBangProjectState.ShowGrid;
			ShowColumns = mongBangProjectState.ShowColumns;
			ShowBeams = mongBangProjectState.ShowBeams;
			ShowSlabs = mongBangProjectState.ShowSlabs;
			ShowFootingSlab = mongBangProjectState.ShowFootingSlab;
			ShowFootingBeam = mongBangProjectState.ShowFootingBeam;
			ShowBeamRebar = mongBangProjectState.ShowBeamRebar;
			ShowBeamRebarLong = mongBangProjectState.ShowBeamRebarLong;
			ShowBeamRebarStir = mongBangProjectState.ShowBeamRebarStir;
			ShowCapRebarTop = mongBangProjectState.ShowCapRebarTop;
			ShowCapRebarBot = mongBangProjectState.ShowCapRebarBot;
			ShowBeamLabels = mongBangProjectState.ShowBeamLabels;
			ShowBeamSections = mongBangProjectState.ShowBeamSections;
			ShowRefColumns = mongBangProjectState.ShowRefColumns;
			ShowColumnForceP = mongBangProjectState.ShowColumnForceP;
			ShowRequiredArea = mongBangProjectState.ShowRequiredArea;
			if (!string.IsNullOrEmpty(mongBangProjectState.TargetSoftware))
			{
				TargetSoftware = mongBangProjectState.TargetSoftware;
			}
			if (!string.IsNullOrEmpty(mongBangProjectState.ConnectedEtabsFile))
			{
				ConnectedEtabsFile = mongBangProjectState.ConnectedEtabsFile;
				IsEtabsConnected = true;
			}
			if (mongBangProjectState.Stories != null && mongBangProjectState.Stories.Count > 0)
			{
				Stories.Clear();
				foreach (string story in mongBangProjectState.Stories)
				{
					Stories.Add(story);
				}
			}
			if (mongBangProjectState.Materials != null && mongBangProjectState.Materials.Count > 0)
			{
				Materials.Clear();
				foreach (string material in mongBangProjectState.Materials)
				{
					Materials.Add(material);
				}
			}
			if (mongBangProjectState.ReactionCombos != null && mongBangProjectState.ReactionCombos.Count > 0)
			{
				ReactionCombos.Clear();
				foreach (string reactionCombo in mongBangProjectState.ReactionCombos)
				{
					ReactionCombos.Add(reactionCombo);
				}
			}
			if (!string.IsNullOrEmpty(mongBangProjectState.SelectedStory))
			{
				SelectedStory = mongBangProjectState.SelectedStory;
			}
			if (!string.IsNullOrEmpty(mongBangProjectState.SelectedExportStory))
			{
				SelectedExportStory = mongBangProjectState.SelectedExportStory;
			}
			if (!string.IsNullOrEmpty(mongBangProjectState.SelectedMaterial))
			{
				SelectedMaterial = mongBangProjectState.SelectedMaterial;
			}
			if (!string.IsNullOrEmpty(mongBangProjectState.SelectedReactionCombo))
			{
				SelectedReactionCombo = mongBangProjectState.SelectedReactionCombo;
			}
			cFjxLTWddKo?.Invoke(this, EventArgs.Empty);
			MessageBox.Show("Nạp phiên thành công:\n" + Path.GetFileName(openFileDialog.FileName), "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi nạp phiên: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	[CompilerGenerated]
	private void VX1xH5yRofB(object object_2)
	{
		lmexHc918bl();
	}

	[CompilerGenerated]
	private void PHTxHueItB7(object object_2)
	{
		yiIxHbfR1S6();
	}

	[CompilerGenerated]
	private void GY9xH1kVchH(object object_2)
	{
		RRTxHT0Abrv();
	}

	[CompilerGenerated]
	private void DgNxH738xpR(object object_2)
	{
		d9KxH33akxL();
	}

	[CompilerGenerated]
	private void hQRxHOKenCY(object object_2)
	{
		FQ2xHWL68pB();
	}

	[CompilerGenerated]
	private void JgvxHqx1bYd(object object_2)
	{
		WyhxH8OfJuD();
	}

	[CompilerGenerated]
	private void gmtxHg4bxeC(UIApplication uiapplication_0)
	{
		wtXxHKA0wM8 = (eCtxHaCbueo = uiapplication_0.ActiveUIDocument).Document;
		new ContinuousFootingModeler(wtXxHKA0wM8);
	}

	internal static bool CiYpb16CLpeqJe9k5u3X()
	{
		return wJ2DVA6CUaCPPC2feJYE == null;
	}
}
