using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Controls;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Annotation.Dimension.Beam;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class AutoDimRebarMcdViewModel : ObservableObject
{
	public enum BeamDetailType
	{
		MainBeam,
		SecondaryBeam
	}

	public class MFUkI7PePMNDEcju9o35
	{
		[CompilerGenerated]
		private string BMCPeRyjCV4;

		[CompilerGenerated]
		private Autodesk.Revit.DB.View yUDPeJT37Qo;

		private static object RrkVcY0HiMx0oY0ZHmG8;

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return BMCPeRyjCV4;
			}
			[CompilerGenerated]
			set
			{
				BMCPeRyjCV4 = value;
			}
		}

		public Autodesk.Revit.DB.View Element
		{
			[CompilerGenerated]
			get
			{
				return yUDPeJT37Qo;
			}
			[CompilerGenerated]
			set
			{
				yUDPeJT37Qo = value;
			}
		}

		public MFUkI7PePMNDEcju9o35(string string_1, Autodesk.Revit.DB.View view_1)
		{
			DisplayName = string_1;
			Element = view_1;
		}

		internal static bool OhGdj60HeOw17uTNvG7E()
		{
			return RrkVcY0HiMx0oY0ZHmG8 == null;
		}
	}

	public class yOuOcaPeDUCcBqsjB650 : ISelectionFilter
	{
		internal static object sxJIW40HMNygmiLABBTX;

		public bool AllowElement(Element element_0)
		{
			if (element_0?.Category != null)
			{
				BuiltInCategory builtInCategory = element_0.Category.BuiltInCategory;
				if (builtInCategory == BuiltInCategory.OST_StructuralColumns || builtInCategory == BuiltInCategory.OST_Columns || builtInCategory == BuiltInCategory.OST_StructuralFraming)
				{
					return true;
				}
				return builtInCategory == BuiltInCategory.OST_StructuralFoundation;
			}
			return false;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool bphI2S0H9WUCYVftjxxg()
		{
			return sxJIW40HMNygmiLABBTX == null;
		}
	}

	public enum ManualGeometryType
	{
		Support,
		Span
	}

	public class NjMnBWPebLWkkkbOAVKh : ObservableObject
	{
		[CompilerGenerated]
		private readonly Guid NYjPeBKKbSY = Guid.NewGuid();

		[CompilerGenerated]
		private ManualGeometryType BuXPeGmngPC;

		[CompilerGenerated]
		private ElementId zTXPehg94yK;

		private double c1dPewOl3Ss;

		private double zh1PeQy5N7O;

		[CompilerGenerated]
		private double zHPPe6ffMKI;

		[CompilerGenerated]
		private double Xg5PerQGoAM;

		[CompilerGenerated]
		private double jXaPeXGTy5J;

		private string b97Pe0OQMMd;

		private static object T84lWP0HcLBIKdYkNIdY;

		public Guid Id
		{
			[CompilerGenerated]
			get
			{
				return NYjPeBKKbSY;
			}
		}

		public ManualGeometryType Type
		{
			[CompilerGenerated]
			get
			{
				return BuXPeGmngPC;
			}
			[CompilerGenerated]
			set
			{
				BuXPeGmngPC = value;
			}
		}

		public ElementId HostId
		{
			[CompilerGenerated]
			get
			{
				return zTXPehg94yK;
			}
			[CompilerGenerated]
			set
			{
				zTXPehg94yK = value;
			}
		}

		public double ValueMM
		{
			get
			{
				return zh1PeQy5N7O;
			}
			set
			{
				zh1PeQy5N7O = value;
				OnPropertyChanged("ValueMM");
				foFPevBkYEZ();
			}
		}

		public double CenterU
		{
			[CompilerGenerated]
			get
			{
				return zHPPe6ffMKI;
			}
			[CompilerGenerated]
			set
			{
				zHPPe6ffMKI = value;
			}
		}

		public double StartU
		{
			[CompilerGenerated]
			get
			{
				return Xg5PerQGoAM;
			}
			[CompilerGenerated]
			set
			{
				Xg5PerQGoAM = value;
			}
		}

		public double EndU
		{
			[CompilerGenerated]
			get
			{
				return jXaPeXGTy5J;
			}
			[CompilerGenerated]
			set
			{
				jXaPeXGTy5J = value;
			}
		}

		public string Description
		{
			get
			{
				return b97Pe0OQMMd;
			}
			set
			{
				b97Pe0OQMMd = value;
				OnPropertyChanged("Description");
			}
		}

		public NjMnBWPebLWkkkbOAVKh(ManualGeometryType manualGeometryType_1, double double_5, double double_6, double double_7, double double_8)
		{
			Type = manualGeometryType_1;
			ValueMM = double_5;
			CenterU = double_6;
			StartU = double_7;
			EndU = double_8;
			foFPevBkYEZ();
		}

		private void foFPevBkYEZ()
		{
			if (Type != ManualGeometryType.Support)
			{
				Description = $"Nhịp (Dài={ValueMM:F0})";
			}
			else
			{
				Description = $"Gối (Rộng={ValueMM:F0})";
			}
		}

		internal static bool JDgqhN0HT5MhMhQHjj29()
		{
			return T84lWP0HcLBIKdYkNIdY == null;
		}
	}

	private readonly AutoDimRebarMcdService zgUU1Zj2QDG;

	private readonly UIDocument PcGU1P9vamF;

	private readonly Document R4xU1RHNj59;

	[CompilerGenerated]
	private List<FamilyInstance> WU2U1JLZis0;

	[CompilerGenerated]
	private Autodesk.Revit.DB.View tQEU1D8H72f;

	[CompilerGenerated]
	private bool KEGU1bSc2kk;

	[CompilerGenerated]
	private ObservableCollection<SelectableFamilyItem> X9RU1vBMJqL = new ObservableCollection<SelectableFamilyItem>();

	private bool M7uU1BDbmoA;

	[CompilerGenerated]
	private bool deHU1G1ojh2 = true;

	[CompilerGenerated]
	private int BfZU1hUs0rA;

	[CompilerGenerated]
	private readonly List<ElementId> gvDU1wprmjB = new List<ElementId>();

	private string V1IU1QV8bjV = "San sang";

	private StatusLevel StjU16avnSm;

	private AutoMcnDamViewModel JySU1rj49Fj;

	private AutoDimRebarMcdHandler IP1U1XV82G1;

	private ExternalEvent bI3U103W8qt;

	[CompilerGenerated]
	private ICommand pkTU12g3Mbd;

	[CompilerGenerated]
	private ICommand F96U1fIRptO;

	[CompilerGenerated]
	private ICommand cHPU1ICMuUv;

	[CompilerGenerated]
	private ICommand rK4U1yHH8dU;

	[CompilerGenerated]
	private ICommand X4wU1SbnanF;

	[CompilerGenerated]
	private ICommand i4yU1WGtwP2;

	[CompilerGenerated]
	private ICommand KjAU18nZmGQ;

	[CompilerGenerated]
	private ICommand SiKU154mE8i;

	[CompilerGenerated]
	private ICommand VghU1ugUlDX;

	[CompilerGenerated]
	private ICommand MIWU11ireWm;

	[CompilerGenerated]
	private ICommand aYlU17N91LO;

	[CompilerGenerated]
	private ICommand HdFU1OWUlXD;

	[CompilerGenerated]
	private ICommand HkVU1qDjcaQ;

	[CompilerGenerated]
	private ICommand jWQU1g2YIng;

	[CompilerGenerated]
	private ICommand odDU1aPnYfV;

	[CompilerGenerated]
	private Action OjDU1KOgY0W;

	[CompilerGenerated]
	private Action vogU1Ek8Ebm;

	[CompilerGenerated]
	private Action xYTU14SQy1S;

	[CompilerGenerated]
	private HashSet<ElementId> iNlU1o8m19p = new HashSet<ElementId>();

	[CompilerGenerated]
	private List<SupportAnchorPoint> rh8U1ksDeE6;

	private string f8YU1AZL2Yy = "";

	private bool G81U1F4Ah4D = true;

	private bool StEU1Yctro2 = true;

	private bool nZBU1dS7Sc7 = true;

	private bool FkeU1pg6RAM = true;

	private bool L1bU1t5uCvY = true;

	private bool KpSU1zPmExh = true;

	private double IcuU7VALjo1 = 250.0;

	private double pAYU7nCERFF = 250.0;

	private double f4TU7spo6So = 250.0;

	private double TdSU7Hp3DK2 = 200.0;

	private double vqfU7Ui03MC = 150.0;

	private double oKgU7LDprmF = 150.0;

	private double pTxU7CuBNWc = 100.0;

	private double mWXU7inVbPm = 100.0;

	[CompilerGenerated]
	private ObservableCollection<string> jMVU7exeJ3y = new ObservableCollection<string>();

	private bool J2hU7lavVBO;

	private string jkXU7MkEK7I;

	private string JiNU79JqQdF;

	private string o2wU7xpqieN;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<DimensionType>> moLU7mxZ1tY;

	private ElementDisplayItem<DimensionType> ACiU7jP9ZnP;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> S2NU7NI1Ne1;

	private ElementDisplayItem<FamilySymbol> zvpU7c0qU3r;

	private ElementDisplayItem<FamilySymbol> He9U7TNJKtd;

	private ElementDisplayItem<FamilySymbol> dfrU73jSc5n;

	private ElementDisplayItem<FamilySymbol> pkOU7ZpVLTm;

	private ElementDisplayItem<FamilySymbol> s5lU7PF7te3;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<MultiReferenceAnnotationType>> YsJU7R3v6ys;

	private ElementDisplayItem<MultiReferenceAnnotationType> F8HU7J2uI1E;

	private double JYLU7DGL6wY = 250.0;

	private double vJIU7bBsZwY = 5.5;

	private double DGGU7vm9XVL = 1.0;

	private double y7bU7BCji1m = 12.0;

	private double YZvU7GYJlLt = 1.5;

	private double IjkU7hBiaWX = 50.0;

	private double WY9U7wVbaPD = 5.0;

	private double BUCU7Qa0RVq = 4.0;

	private bool asUU76K6hMs = true;

	private bool O0fU7r2UllW = true;

	private bool OShU7XxFp8i = true;

	private bool GEdU70MI9Ji = true;

	private bool tvFU72yAPL1 = true;

	private bool oOKU7f6f2Hq = true;

	private double FksU7IJWIP9 = 410.0;

	private double MGPU7yq49om = 820.0;

	private double BqGU7SXep8C = 1200.0;

	private double dTOU7WN7bVP = 600.0;

	private bool BVXU78hKtGT = true;

	private double E2HU75pbxpw = 600.0;

	private double qocU7uCOE2p = 800.0;

	private double CEwU71FLMBg = 150.0;

	private double Y2EU77i192N = -800.0;

	private double JpRU7OmR1Xx = 50.0;

	private double UpRU7qxOh72 = 300.0;

	private double PJgU7gkfZQe = 200.0;

	private double xooU7aKBZg7 = 200.0;

	private double xEEU7KPcWvj = 280.0;

	private double o50U7El69Nx = 280.0;

	private double OiXU74rX2GW = 350.0;

	private double hnvU7oT5xoW = 350.0;

	private double fPeU7kCYSJv;

	private double FwZU7A3qTTA = 350.0;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> Fq3U7FJY362;

	private ElementDisplayItem<FamilySymbol> XO8U7Y8RAuC;

	private double FY5U7d5cfWD = 200.0;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<SpotDimensionType>> FGUU7pwirbK;

	private ElementDisplayItem<SpotDimensionType> ARHU7ti8JcW;

	private double zxtU7zbDFyV = -500.0;

	private bool QEpUOVBJjoT = true;

	private BeamDetailType cygUOnsWmAB;

	private bool ckkUOsWIfvg = true;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<GraphicsStyle>> V3sUOHq4VYY;

	private ElementDisplayItem<GraphicsStyle> RBDUOUMOOYh;

	private double MZIUOL498cx = 50.0;

	private int q0RUOChnP5G;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ViewFamilyType>> Xx6UOiZaH5G;

	private ElementDisplayItem<ViewFamilyType> BbXUOeqcghU;

	[CompilerGenerated]
	private ObservableCollection<MFUkI7PePMNDEcju9o35> xI7UOlpZIOC;

	private MFUkI7PePMNDEcju9o35 wg4UOMMjTfZ;

	private MFUkI7PePMNDEcju9o35 OJSUO9escPE;

	private string AD5UOxPmlt6 = "CHI TIẾT DẦM {Mark}";

	[CompilerGenerated]
	private string dhOUOmenPJQ;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ViewFamilyType>> fhJUOjynNmF;

	private ElementDisplayItem<ViewFamilyType> b6hUON81rxx;

	private bool AujUOchelCJ = true;

	private bool AlbUOTrOEYB = true;

	private bool IZYUO3nmW3a = true;

	private bool NnAUOZHcQas = true;

	private bool nV9UOP4WNWf = true;

	private bool OynUORNeeL7 = true;

	private double IFcUOJrxJc2 = 0.12;

	private double asLUODItsnL = 0.5;

	private double bFRUObomPkb = 0.88;

	private bool GooUOvSgLP5 = true;

	private bool LEYUOBWIZqI;

	private bool DUmUOGPsVK2;

	private double HpXUOhewyww = 350.0;

	private double Eq5UOwYSk55 = 350.0;

	private double y4CUOQGjpsc = 600.0;

	private double xIDUO6rbfZi = 600.0;

	private double UN9UOrlPthx = 600.0;

	private double D5kUOXRAa84 = 500.0;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ViewSheet>> OkUUO0FNCP2;

	private ElementDisplayItem<ViewSheet> ki6UO2lcddf;

	private bool o7wUOf9mliZ = true;

	private bool VdaUOIMZ3RS = true;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ElementType>> zoiUOyn73CX;

	private ElementDisplayItem<ElementType> sivUOSBKrm8;

	private ElementDisplayItem<ElementType> SZHUOWnA84t;

	private double f15UO8bfKfB = 30.0;

	private bool iXdUO55VSD3;

	private bool yvSUOu0K9Ga;

	private bool o7xUO1vv5Th = true;

	private bool JdxUO7yfDoq = true;

	private bool i50UOOFtmL6 = true;

	private bool ko9UOqAwgxl;

	private bool rdEUOgpu1NO;

	[CompilerGenerated]
	private ObservableCollection<NjMnBWPebLWkkkbOAVKh> qrwUOa92pQP = new ObservableCollection<NjMnBWPebLWkkkbOAVKh>();

	private NjMnBWPebLWkkkbOAVKh JnFUOKjTeKF;

	private static object beTY0JwhaE4wKCHdDuOP;

	public List<FamilyInstance> SelectedBeams
	{
		[CompilerGenerated]
		get
		{
			return WU2U1JLZis0;
		}
		[CompilerGenerated]
		set
		{
			WU2U1JLZis0 = value;
		}
	}

	public Autodesk.Revit.DB.View TargetView
	{
		[CompilerGenerated]
		get
		{
			return tQEU1D8H72f;
		}
		[CompilerGenerated]
		set
		{
			tQEU1D8H72f = value;
		}
	}

	public bool IsAutoDetectMode
	{
		[CompilerGenerated]
		get
		{
			return KEGU1bSc2kk;
		}
		[CompilerGenerated]
		set
		{
			KEGU1bSc2kk = value;
		}
	}

	public ObservableCollection<SelectableFamilyItem> FoundationTypes
	{
		[CompilerGenerated]
		get
		{
			return X9RU1vBMJqL;
		}
		[CompilerGenerated]
		set
		{
			X9RU1vBMJqL = value;
		}
	}

	public bool SuppressSuccessMessage
	{
		get
		{
			return M7uU1BDbmoA;
		}
		set
		{
			M7uU1BDbmoA = value;
			OnPropertyChanged("SuppressSuccessMessage");
		}
	}

	public bool IsIncludeMidSpanSection
	{
		[CompilerGenerated]
		get
		{
			return deHU1G1ojh2;
		}
		[CompilerGenerated]
		set
		{
			deHU1G1ojh2 = value;
		}
	}

	public int OverrideMcdScale
	{
		[CompilerGenerated]
		get
		{
			return BfZU1hUs0rA;
		}
		[CompilerGenerated]
		set
		{
			BfZU1hUs0rA = value;
		}
	}

	public List<ElementId> CreatedMcnViewIds
	{
		[CompilerGenerated]
		get
		{
			return gvDU1wprmjB;
		}
	}

	public string StatusText
	{
		get
		{
			return V1IU1QV8bjV;
		}
		set
		{
			V1IU1QV8bjV = value;
			OnPropertyChanged("StatusText");
		}
	}

	public StatusLevel StatusType
	{
		get
		{
			return StjU16avnSm;
		}
		set
		{
			StjU16avnSm = value;
			OnPropertyChanged("StatusType");
		}
	}

	public AutoMcnDamViewModel McnConfig
	{
		get
		{
			return JySU1rj49Fj;
		}
		set
		{
			JySU1rj49Fj = value;
			OnPropertyChanged("McnConfig");
		}
	}

	public ICommand ExecuteCommand
	{
		[CompilerGenerated]
		get
		{
			return pkTU12g3Mbd;
		}
		[CompilerGenerated]
		private set
		{
			pkTU12g3Mbd = value;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return F96U1fIRptO;
		}
		[CompilerGenerated]
		private set
		{
			F96U1fIRptO = value;
		}
	}

	public ICommand SaveSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return cHPU1ICMuUv;
		}
		[CompilerGenerated]
		private set
		{
			cHPU1ICMuUv = value;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return rK4U1yHH8dU;
		}
		[CompilerGenerated]
		private set
		{
			rK4U1yHH8dU = value;
		}
	}

	public ICommand BrowseConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return X4wU1SbnanF;
		}
		[CompilerGenerated]
		private set
		{
			X4wU1SbnanF = value;
		}
	}

	public ICommand FilterSupportsCommand
	{
		[CompilerGenerated]
		get
		{
			return i4yU1WGtwP2;
		}
		[CompilerGenerated]
		private set
		{
			i4yU1WGtwP2 = value;
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return KjAU18nZmGQ;
		}
		[CompilerGenerated]
		private set
		{
			KjAU18nZmGQ = value;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return SiKU154mE8i;
		}
		[CompilerGenerated]
		private set
		{
			SiKU154mE8i = value;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return VghU1ugUlDX;
		}
		[CompilerGenerated]
		private set
		{
			VghU1ugUlDX = value;
		}
	}

	public ICommand MoveUpCommand
	{
		[CompilerGenerated]
		get
		{
			return MIWU11ireWm;
		}
		[CompilerGenerated]
		private set
		{
			MIWU11ireWm = value;
		}
	}

	public ICommand MoveDownCommand
	{
		[CompilerGenerated]
		get
		{
			return aYlU17N91LO;
		}
		[CompilerGenerated]
		private set
		{
			aYlU17N91LO = value;
		}
	}

	public ICommand PickSequentialCommand
	{
		[CompilerGenerated]
		get
		{
			return HdFU1OWUlXD;
		}
		[CompilerGenerated]
		private set
		{
			HdFU1OWUlXD = value;
		}
	}

	public ICommand PickBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return HkVU1qDjcaQ;
		}
		[CompilerGenerated]
		private set
		{
			HkVU1qDjcaQ = value;
		}
	}

	public ICommand RemoveManualItemCommand
	{
		[CompilerGenerated]
		get
		{
			return jWQU1g2YIng;
		}
		[CompilerGenerated]
		private set
		{
			jWQU1g2YIng = value;
		}
	}

	public ICommand ClearManualItemsCommand
	{
		[CompilerGenerated]
		get
		{
			return odDU1aPnYfV;
		}
		[CompilerGenerated]
		private set
		{
			odDU1aPnYfV = value;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return OjDU1KOgY0W;
		}
		[CompilerGenerated]
		set
		{
			OjDU1KOgY0W = value;
		}
	}

	public Action HideAction
	{
		[CompilerGenerated]
		get
		{
			return vogU1Ek8Ebm;
		}
		[CompilerGenerated]
		set
		{
			vogU1Ek8Ebm = value;
		}
	}

	public Action ShowAction
	{
		[CompilerGenerated]
		get
		{
			return xYTU14SQy1S;
		}
		[CompilerGenerated]
		set
		{
			xYTU14SQy1S = value;
		}
	}

	public HashSet<ElementId> SelectedSupportIds
	{
		[CompilerGenerated]
		get
		{
			return iNlU1o8m19p;
		}
		[CompilerGenerated]
		set
		{
			iNlU1o8m19p = value;
		}
	}

	public List<SupportAnchorPoint> FilteredAnchors
	{
		[CompilerGenerated]
		get
		{
			return rh8U1ksDeE6;
		}
		[CompilerGenerated]
		set
		{
			rh8U1ksDeE6 = value;
		}
	}

	public string FilterSupportStatus
	{
		get
		{
			return f8YU1AZL2Yy;
		}
		set
		{
			f8YU1AZL2Yy = value;
			OnPropertyChanged("FilterSupportStatus");
		}
	}

	public bool IsCreateDim
	{
		get
		{
			return G81U1F4Ah4D;
		}
		set
		{
			G81U1F4Ah4D = value;
			OnPropertyChanged("IsCreateDim");
		}
	}

	public bool IsCreateTagMainRebar
	{
		get
		{
			return StEU1Yctro2;
		}
		set
		{
			StEU1Yctro2 = value;
			OnPropertyChanged("IsCreateTagMainRebar");
		}
	}

	public bool IsCreateTagExtraRebar
	{
		get
		{
			return nZBU1dS7Sc7;
		}
		set
		{
			nZBU1dS7Sc7 = value;
			OnPropertyChanged("IsCreateTagExtraRebar");
		}
	}

	public bool IsCreateTagStirrup
	{
		get
		{
			return FkeU1pg6RAM;
		}
		set
		{
			FkeU1pg6RAM = value;
			OnPropertyChanged("IsCreateTagStirrup");
		}
	}

	public bool IsCreateBreakLine
	{
		get
		{
			return L1bU1t5uCvY;
		}
		set
		{
			L1bU1t5uCvY = value;
			OnPropertyChanged("IsCreateBreakLine");
		}
	}

	public bool IsCreateSpotElevation
	{
		get
		{
			return KpSU1zPmExh;
		}
		set
		{
			KpSU1zPmExh = value;
			OnPropertyChanged("IsCreateSpotElevation");
		}
	}

	public double McnDimOffsetYMM
	{
		get
		{
			return IcuU7VALjo1;
		}
		set
		{
			IcuU7VALjo1 = value;
			OnPropertyChanged("McnDimOffsetYMM");
		}
	}

	public double McnMainTagOffsetXMM
	{
		get
		{
			return pAYU7nCERFF;
		}
		set
		{
			pAYU7nCERFF = value;
			OnPropertyChanged("McnMainTagOffsetXMM");
		}
	}

	public double McnStirrupTagOffsetXMM
	{
		get
		{
			return f4TU7spo6So;
		}
		set
		{
			f4TU7spo6So = value;
			OnPropertyChanged("McnStirrupTagOffsetXMM");
		}
	}

	public double McnSideTagOffsetYMM
	{
		get
		{
			return TdSU7Hp3DK2;
		}
		set
		{
			TdSU7Hp3DK2 = value;
			OnPropertyChanged("McnSideTagOffsetYMM");
		}
	}

	public double McnSpotElevOffsetXMM
	{
		get
		{
			return vqfU7Ui03MC;
		}
		set
		{
			vqfU7Ui03MC = value;
			OnPropertyChanged("McnSpotElevOffsetXMM");
		}
	}

	public double McnSpotElevOffsetYMM
	{
		get
		{
			return oKgU7LDprmF;
		}
		set
		{
			oKgU7LDprmF = value;
			OnPropertyChanged("McnSpotElevOffsetYMM");
		}
	}

	public double McnBreakLineOffsetXMM
	{
		get
		{
			return pTxU7CuBNWc;
		}
		set
		{
			pTxU7CuBNWc = value;
			OnPropertyChanged("McnBreakLineOffsetXMM");
		}
	}

	public double McnBreakLineOffsetYMM
	{
		get
		{
			return mWXU7inVbPm;
		}
		set
		{
			mWXU7inVbPm = value;
			OnPropertyChanged("McnBreakLineOffsetYMM");
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return jMVU7exeJ3y;
		}
		[CompilerGenerated]
		set
		{
			jMVU7exeJ3y = value;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return jkXU7MkEK7I;
		}
		set
		{
			if (!(jkXU7MkEK7I != value))
			{
				return;
			}
			jkXU7MkEK7I = value;
			OnPropertyChanged("SelectedConfigItem");
			if (!string.IsNullOrEmpty(value))
			{
				SelectedConfigName = value;
				if (!J2hU7lavVBO && File.Exists(pfDUuFmPn0N(value)))
				{
					C9tU1Hhfj99();
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return JiNU79JqQdF;
		}
		set
		{
			bool flag = JiNU79JqQdF != value;
			if (flag)
			{
				JiNU79JqQdF = value;
				OnPropertyChanged("SelectedConfigName");
			}
			if (SavedConfigs.Contains(value))
			{
				if (jkXU7MkEK7I != value)
				{
					SelectedConfigItem = value;
				}
			}
			else if (jkXU7MkEK7I != null)
			{
				SelectedConfigItem = null;
			}
			if (flag && !J2hU7lavVBO && !string.IsNullOrEmpty(value) && File.Exists(pfDUuFmPn0N(value)) && !SavedConfigs.Contains(value))
			{
				C9tU1Hhfj99();
			}
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return o2wU7xpqieN;
		}
		set
		{
			o2wU7xpqieN = value;
			OnPropertyChanged("ConfigFolderPath");
		}
	}

	public ICommand HelpCommand => new RelayCommand(zH2U1C3QKwH);

	public ObservableCollection<ElementDisplayItem<DimensionType>> DimensionTypes
	{
		[CompilerGenerated]
		get
		{
			return moLU7mxZ1tY;
		}
		[CompilerGenerated]
		set
		{
			moLU7mxZ1tY = value;
		}
	}

	public ElementDisplayItem<DimensionType> SelectedDimensionType
	{
		get
		{
			return ACiU7jP9ZnP;
		}
		set
		{
			ACiU7jP9ZnP = value;
			OnPropertyChanged("SelectedDimensionType");
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> TagTypes
	{
		[CompilerGenerated]
		get
		{
			return S2NU7NI1Ne1;
		}
		[CompilerGenerated]
		set
		{
			S2NU7NI1Ne1 = value;
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedTagType
	{
		get
		{
			return zvpU7c0qU3r;
		}
		set
		{
			zvpU7c0qU3r = value;
			OnPropertyChanged("SelectedTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedTagTypeRight
	{
		get
		{
			return He9U7TNJKtd;
		}
		set
		{
			He9U7TNJKtd = value;
			OnPropertyChanged("SelectedTagTypeRight");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedStirrupTagType
	{
		get
		{
			return dfrU73jSc5n;
		}
		set
		{
			dfrU73jSc5n = value;
			OnPropertyChanged("SelectedStirrupTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedSingleRebarTagType
	{
		get
		{
			return pkOU7ZpVLTm;
		}
		set
		{
			pkOU7ZpVLTm = value;
			OnPropertyChanged("SelectedSingleRebarTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedLeftStirrupTagType
	{
		get
		{
			return s5lU7PF7te3;
		}
		set
		{
			s5lU7PF7te3 = value;
			OnPropertyChanged("SelectedLeftStirrupTagType");
		}
	}

	public ObservableCollection<ElementDisplayItem<MultiReferenceAnnotationType>> MultiRebarTagTypes
	{
		[CompilerGenerated]
		get
		{
			return YsJU7R3v6ys;
		}
		[CompilerGenerated]
		set
		{
			YsJU7R3v6ys = value;
		}
	}

	public ElementDisplayItem<MultiReferenceAnnotationType> SelectedMultiRebarTagType
	{
		get
		{
			return F8HU7J2uI1E;
		}
		set
		{
			F8HU7J2uI1E = value;
			OnPropertyChanged("SelectedMultiRebarTagType");
		}
	}

	public double TagOffsetMM
	{
		get
		{
			if (McnConfig != null)
			{
				return McnConfig.TagOffsetMM;
			}
			return JYLU7DGL6wY;
		}
		set
		{
			JYLU7DGL6wY = value;
			if (McnConfig != null)
			{
				McnConfig.TagOffsetMM = value;
			}
			OnPropertyChanged("TagOffsetMM");
		}
	}

	public double TagHeightMM
	{
		get
		{
			if (McnConfig != null)
			{
				return McnConfig.TagHeightMM;
			}
			return vJIU7bBsZwY;
		}
		set
		{
			vJIU7bBsZwY = value;
			if (McnConfig != null)
			{
				McnConfig.TagHeightMM = value;
			}
			OnPropertyChanged("TagHeightMM");
		}
	}

	public double TagPaddingMM
	{
		get
		{
			if (McnConfig == null)
			{
				return DGGU7vm9XVL;
			}
			return McnConfig.TagPaddingMM;
		}
		set
		{
			DGGU7vm9XVL = value;
			if (McnConfig != null)
			{
				McnConfig.TagPaddingMM = value;
			}
			OnPropertyChanged("TagPaddingMM");
		}
	}

	public double MaxDeviationMM
	{
		get
		{
			if (McnConfig != null)
			{
				return McnConfig.MaxDeviationMM;
			}
			return y7bU7BCji1m;
		}
		set
		{
			y7bU7BCji1m = value;
			if (McnConfig != null)
			{
				McnConfig.MaxDeviationMM = value;
			}
			OnPropertyChanged("MaxDeviationMM");
		}
	}

	public double RebarOffsetFactor
	{
		get
		{
			if (McnConfig == null)
			{
				return YZvU7GYJlLt;
			}
			return McnConfig.RebarOffsetFactor;
		}
		set
		{
			YZvU7GYJlLt = value;
			if (McnConfig != null)
			{
				McnConfig.RebarOffsetFactor = value;
			}
			OnPropertyChanged("RebarOffsetFactor");
		}
	}

	public double OuterTagGapMM
	{
		get
		{
			if (McnConfig == null)
			{
				return IjkU7hBiaWX;
			}
			return McnConfig.OuterTagGapMM;
		}
		set
		{
			IjkU7hBiaWX = value;
			if (McnConfig != null)
			{
				McnConfig.OuterTagGapMM = value;
			}
			OnPropertyChanged("OuterTagGapMM");
		}
	}

	public double DimTagOffsetMM
	{
		get
		{
			if (McnConfig == null)
			{
				return WY9U7wVbaPD;
			}
			return McnConfig.DimTagOffsetMM;
		}
		set
		{
			WY9U7wVbaPD = value;
			if (McnConfig != null)
			{
				McnConfig.DimTagOffsetMM = value;
			}
			OnPropertyChanged("DimTagOffsetMM");
		}
	}

	public double OuterTagSpacingMM
	{
		get
		{
			if (McnConfig != null)
			{
				return McnConfig.OuterTagSpacingMM;
			}
			return BUCU7Qa0RVq;
		}
		set
		{
			BUCU7Qa0RVq = value;
			if (McnConfig != null)
			{
				McnConfig.OuterTagSpacingMM = value;
			}
			OnPropertyChanged("OuterTagSpacingMM");
		}
	}

	public bool IsCreateMcnDim
	{
		get
		{
			return asUU76K6hMs;
		}
		set
		{
			asUU76K6hMs = value;
			OnPropertyChanged("IsCreateMcnDim");
		}
	}

	public bool IsCreateMcnMainTag
	{
		get
		{
			return O0fU7r2UllW;
		}
		set
		{
			O0fU7r2UllW = value;
			OnPropertyChanged("IsCreateMcnMainTag");
		}
	}

	public bool IsCreateMcnStirrupTag
	{
		get
		{
			return OShU7XxFp8i;
		}
		set
		{
			OShU7XxFp8i = value;
			OnPropertyChanged("IsCreateMcnStirrupTag");
		}
	}

	public bool IsCreateMcnSideTag
	{
		get
		{
			return GEdU70MI9Ji;
		}
		set
		{
			GEdU70MI9Ji = value;
			OnPropertyChanged("IsCreateMcnSideTag");
		}
	}

	public bool IsCreateMcnSpotElevation
	{
		get
		{
			return tvFU72yAPL1;
		}
		set
		{
			tvFU72yAPL1 = value;
			OnPropertyChanged("IsCreateMcnSpotElevation");
		}
	}

	public bool IsCreateMcnBreakLine
	{
		get
		{
			return oOKU7f6f2Hq;
		}
		set
		{
			oOKU7f6f2Hq = value;
			OnPropertyChanged("IsCreateMcnBreakLine");
		}
	}

	public double DimOffsetL1
	{
		get
		{
			return FksU7IJWIP9;
		}
		set
		{
			FksU7IJWIP9 = value;
			OnPropertyChanged("DimOffsetL1");
		}
	}

	public double DimOffsetL2
	{
		get
		{
			return MGPU7yq49om;
		}
		set
		{
			MGPU7yq49om = value;
			OnPropertyChanged("DimOffsetL2");
		}
	}

	public double DimOffsetL3
	{
		get
		{
			return BqGU7SXep8C;
		}
		set
		{
			BqGU7SXep8C = value;
			OnPropertyChanged("DimOffsetL3");
		}
	}

	public double BeamHeightDimOffsetXMM
	{
		get
		{
			return dTOU7WN7bVP;
		}
		set
		{
			dTOU7WN7bVP = value;
			OnPropertyChanged("BeamHeightDimOffsetXMM");
		}
	}

	public bool SkipMidZoneStirrups
	{
		get
		{
			return BVXU78hKtGT;
		}
		set
		{
			BVXU78hKtGT = value;
			OnPropertyChanged("SkipMidZoneStirrups");
		}
	}

	public double TagOffset
	{
		get
		{
			return E2HU75pbxpw;
		}
		set
		{
			E2HU75pbxpw = value;
			OnPropertyChanged("TagOffset");
		}
	}

	public double TagOffsetX_Left
	{
		get
		{
			return qocU7uCOE2p;
		}
		set
		{
			qocU7uCOE2p = value;
			OnPropertyChanged("TagOffsetX_Left");
		}
	}

	public double TagOffsetX_Mid
	{
		get
		{
			return CEwU71FLMBg;
		}
		set
		{
			CEwU71FLMBg = value;
			OnPropertyChanged("TagOffsetX_Mid");
		}
	}

	public double TagOffsetX_Right
	{
		get
		{
			return Y2EU77i192N;
		}
		set
		{
			Y2EU77i192N = value;
			OnPropertyChanged("TagOffsetX_Right");
		}
	}

	public double SideBarTagOffsetY
	{
		get
		{
			return JpRU7OmR1Xx;
		}
		set
		{
			JpRU7OmR1Xx = value;
			OnPropertyChanged("SideBarTagOffsetY");
		}
	}

	public double TagShoulderLength
	{
		get
		{
			return UpRU7qxOh72;
		}
		set
		{
			UpRU7qxOh72 = value;
			OnPropertyChanged("TagShoulderLength");
		}
	}

	public double MainTopOffsetY
	{
		get
		{
			return PJgU7gkfZQe;
		}
		set
		{
			PJgU7gkfZQe = value;
			OnPropertyChanged("MainTopOffsetY");
		}
	}

	public double MainBottomOffsetY
	{
		get
		{
			return xooU7aKBZg7;
		}
		set
		{
			xooU7aKBZg7 = value;
			OnPropertyChanged("MainBottomOffsetY");
		}
	}

	public double ExtraTopOffsetY
	{
		get
		{
			return xEEU7KPcWvj;
		}
		set
		{
			xEEU7KPcWvj = value;
			OnPropertyChanged("ExtraTopOffsetY");
		}
	}

	public double ExtraBottomOffsetY
	{
		get
		{
			return o50U7El69Nx;
		}
		set
		{
			o50U7El69Nx = value;
			OnPropertyChanged("ExtraBottomOffsetY");
		}
	}

	public double SameLayerExtraTopOffsetY
	{
		get
		{
			return OiXU74rX2GW;
		}
		set
		{
			OiXU74rX2GW = value;
			OnPropertyChanged("SameLayerExtraTopOffsetY");
		}
	}

	public double SameLayerExtraBottomOffsetY
	{
		get
		{
			return hnvU7oT5xoW;
		}
		set
		{
			hnvU7oT5xoW = value;
			OnPropertyChanged("SameLayerExtraBottomOffsetY");
		}
	}

	public double StirrupTagOffsetX
	{
		get
		{
			return fPeU7kCYSJv;
		}
		set
		{
			fPeU7kCYSJv = value;
			OnPropertyChanged("StirrupTagOffsetX");
		}
	}

	public double StirrupTagOffsetY
	{
		get
		{
			return FwZU7A3qTTA;
		}
		set
		{
			FwZU7A3qTTA = value;
			OnPropertyChanged("StirrupTagOffsetY");
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> BreakLineTypes
	{
		[CompilerGenerated]
		get
		{
			return Fq3U7FJY362;
		}
		[CompilerGenerated]
		set
		{
			Fq3U7FJY362 = value;
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedBreakLineType
	{
		get
		{
			return XO8U7Y8RAuC;
		}
		set
		{
			XO8U7Y8RAuC = value;
			OnPropertyChanged("SelectedBreakLineType");
		}
	}

	public double BreakLineOffsetMM
	{
		get
		{
			return FY5U7d5cfWD;
		}
		set
		{
			FY5U7d5cfWD = value;
			OnPropertyChanged("BreakLineOffsetMM");
		}
	}

	public ObservableCollection<ElementDisplayItem<SpotDimensionType>> SpotElevationTypes
	{
		[CompilerGenerated]
		get
		{
			return FGUU7pwirbK;
		}
		[CompilerGenerated]
		set
		{
			FGUU7pwirbK = value;
		}
	}

	public ElementDisplayItem<SpotDimensionType> SelectedSpotElevationType
	{
		get
		{
			return ARHU7ti8JcW;
		}
		set
		{
			ARHU7ti8JcW = value;
			OnPropertyChanged("SelectedSpotElevationType");
		}
	}

	public double SpotElevationOffsetXMM
	{
		get
		{
			return zxtU7zbDFyV;
		}
		set
		{
			zxtU7zbDFyV = value;
			OnPropertyChanged("SpotElevationOffsetXMM");
		}
	}

	public bool IsClear2D
	{
		get
		{
			return QEpUOVBJjoT;
		}
		set
		{
			QEpUOVBJjoT = value;
			OnPropertyChanged("IsClear2D");
		}
	}

	public BeamDetailType SelectedBeamDetailType
	{
		get
		{
			return cygUOnsWmAB;
		}
		set
		{
			cygUOnsWmAB = value;
			OnPropertyChanged("SelectedBeamDetailType");
			OnPropertyChanged("IsMainBeam");
			OnPropertyChanged("IsSecondaryBeam");
		}
	}

	public bool IsMainBeam
	{
		get
		{
			return SelectedBeamDetailType == BeamDetailType.MainBeam;
		}
		set
		{
			if (value)
			{
				SelectedBeamDetailType = BeamDetailType.MainBeam;
			}
		}
	}

	public bool IsSecondaryBeam
	{
		get
		{
			return SelectedBeamDetailType == BeamDetailType.SecondaryBeam;
		}
		set
		{
			if (value)
			{
				SelectedBeamDetailType = BeamDetailType.SecondaryBeam;
			}
		}
	}

	public bool IsCreateRebarEndSymbol
	{
		get
		{
			return ckkUOsWIfvg;
		}
		set
		{
			ckkUOsWIfvg = value;
			OnPropertyChanged("IsCreateRebarEndSymbol");
		}
	}

	public ObservableCollection<ElementDisplayItem<GraphicsStyle>> LineStyles
	{
		[CompilerGenerated]
		get
		{
			return V3sUOHq4VYY;
		}
		[CompilerGenerated]
		set
		{
			V3sUOHq4VYY = value;
		}
	}

	public ElementDisplayItem<GraphicsStyle> SelectedRebarEndLineStyle
	{
		get
		{
			return RBDUOUMOOYh;
		}
		set
		{
			RBDUOUMOOYh = value;
			OnPropertyChanged("SelectedRebarEndLineStyle");
		}
	}

	public double RebarEndLineLengthMM
	{
		get
		{
			return MZIUOL498cx;
		}
		set
		{
			MZIUOL498cx = value;
			OnPropertyChanged("RebarEndLineLengthMM");
		}
	}

	public int SelectedTabIndex
	{
		get
		{
			return q0RUOChnP5G;
		}
		set
		{
			q0RUOChnP5G = value;
			OnPropertyChanged("SelectedTabIndex");
		}
	}

	public ObservableCollection<ElementDisplayItem<ViewFamilyType>> McdViewTypes
	{
		[CompilerGenerated]
		get
		{
			return Xx6UOiZaH5G;
		}
		[CompilerGenerated]
		set
		{
			Xx6UOiZaH5G = value;
		}
	}

	public ElementDisplayItem<ViewFamilyType> SelectedMcdViewType
	{
		get
		{
			return BbXUOeqcghU;
		}
		set
		{
			BbXUOeqcghU = value;
			OnPropertyChanged("SelectedMcdViewType");
		}
	}

	public ObservableCollection<MFUkI7PePMNDEcju9o35> ViewTemplates
	{
		[CompilerGenerated]
		get
		{
			return xI7UOlpZIOC;
		}
		[CompilerGenerated]
		set
		{
			xI7UOlpZIOC = value;
		}
	}

	public MFUkI7PePMNDEcju9o35 SelectedMcdViewTemplate
	{
		get
		{
			return wg4UOMMjTfZ;
		}
		set
		{
			wg4UOMMjTfZ = value;
			OnPropertyChanged("SelectedMcdViewTemplate");
		}
	}

	public MFUkI7PePMNDEcju9o35 SelectedMcnViewTemplate
	{
		get
		{
			return OJSUO9escPE;
		}
		set
		{
			OJSUO9escPE = value;
			OnPropertyChanged("SelectedMcnViewTemplate");
		}
	}

	public string McdNamingRule
	{
		get
		{
			return AD5UOxPmlt6;
		}
		set
		{
			AD5UOxPmlt6 = value;
			OnPropertyChanged("McdNamingRule");
		}
	}

	public string OverrideBeamMark
	{
		[CompilerGenerated]
		get
		{
			return dhOUOmenPJQ;
		}
		[CompilerGenerated]
		set
		{
			dhOUOmenPJQ = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<ViewFamilyType>> SectionTypes
	{
		[CompilerGenerated]
		get
		{
			return fhJUOjynNmF;
		}
		[CompilerGenerated]
		set
		{
			fhJUOjynNmF = value;
		}
	}

	public ElementDisplayItem<ViewFamilyType> SelectedSectionType
	{
		get
		{
			return b6hUON81rxx;
		}
		set
		{
			b6hUON81rxx = value;
			OnPropertyChanged("SelectedSectionType");
		}
	}

	public bool IsCompareGeometry
	{
		get
		{
			return AujUOchelCJ;
		}
		set
		{
			AujUOchelCJ = value;
			OnPropertyChanged("IsCompareGeometry");
		}
	}

	public bool IsCompareMainRebar
	{
		get
		{
			return AlbUOTrOEYB;
		}
		set
		{
			AlbUOTrOEYB = value;
			OnPropertyChanged("IsCompareMainRebar");
		}
	}

	public bool IsCompareExtraRebar
	{
		get
		{
			return IZYUO3nmW3a;
		}
		set
		{
			IZYUO3nmW3a = value;
			OnPropertyChanged("IsCompareExtraRebar");
		}
	}

	public bool IsCompareStirrup
	{
		get
		{
			return NnAUOZHcQas;
		}
		set
		{
			NnAUOZHcQas = value;
			OnPropertyChanged("IsCompareStirrup");
		}
	}

	public bool IsCompareRebarNumber
	{
		get
		{
			return nV9UOP4WNWf;
		}
		set
		{
			nV9UOP4WNWf = value;
			OnPropertyChanged("IsCompareRebarNumber");
		}
	}

	public bool IsForceAllSections
	{
		get
		{
			return OynUORNeeL7;
		}
		set
		{
			OynUORNeeL7 = value;
			OnPropertyChanged("IsForceAllSections");
		}
	}

	public double SectionRatio1
	{
		get
		{
			return IFcUOJrxJc2;
		}
		set
		{
			IFcUOJrxJc2 = value;
			OnPropertyChanged("SectionRatio1");
		}
	}

	public double SectionRatio2
	{
		get
		{
			return asLUODItsnL;
		}
		set
		{
			asLUODItsnL = value;
			OnPropertyChanged("SectionRatio2");
		}
	}

	public double SectionRatio3
	{
		get
		{
			return bFRUObomPkb;
		}
		set
		{
			bFRUObomPkb = value;
			OnPropertyChanged("SectionRatio3");
		}
	}

	public bool IsMcnUseColumnSpan
	{
		get
		{
			return GooUOvSgLP5;
		}
		set
		{
			GooUOvSgLP5 = value;
			OnPropertyChanged("IsMcnUseColumnSpan");
		}
	}

	public bool IsMcnUseFoundationSpan
	{
		get
		{
			return LEYUOBWIZqI;
		}
		set
		{
			LEYUOBWIZqI = value;
			OnPropertyChanged("IsMcnUseFoundationSpan");
		}
	}

	public bool UseSectionDistanceMode
	{
		get
		{
			return DUmUOGPsVK2;
		}
		set
		{
			DUmUOGPsVK2 = value;
			OnPropertyChanged("UseSectionDistanceMode");
		}
	}

	public double SectionDistanceLeftMM
	{
		get
		{
			return HpXUOhewyww;
		}
		set
		{
			HpXUOhewyww = value;
			OnPropertyChanged("SectionDistanceLeftMM");
		}
	}

	public double SectionDistanceRightMM
	{
		get
		{
			return Eq5UOwYSk55;
		}
		set
		{
			Eq5UOwYSk55 = value;
			OnPropertyChanged("SectionDistanceRightMM");
		}
	}

	public double SectionCropOffsetTop
	{
		get
		{
			return y4CUOQGjpsc;
		}
		set
		{
			y4CUOQGjpsc = value;
			OnPropertyChanged("SectionCropOffsetTop");
		}
	}

	public double SectionCropOffsetBottom
	{
		get
		{
			return xIDUO6rbfZi;
		}
		set
		{
			xIDUO6rbfZi = value;
			OnPropertyChanged("SectionCropOffsetBottom");
		}
	}

	public double SectionCropOffsetSide
	{
		get
		{
			return UN9UOrlPthx;
		}
		set
		{
			UN9UOrlPthx = value;
			OnPropertyChanged("SectionCropOffsetSide");
		}
	}

	public double SectionFarClipOffset
	{
		get
		{
			return D5kUOXRAa84;
		}
		set
		{
			D5kUOXRAa84 = value;
			OnPropertyChanged("SectionFarClipOffset");
		}
	}

	public ObservableCollection<ElementDisplayItem<ViewSheet>> Sheets
	{
		[CompilerGenerated]
		get
		{
			return OkUUO0FNCP2;
		}
		[CompilerGenerated]
		set
		{
			OkUUO0FNCP2 = value;
		}
	}

	public ElementDisplayItem<ViewSheet> SelectedSheet
	{
		get
		{
			return ki6UO2lcddf;
		}
		set
		{
			ki6UO2lcddf = value;
			OnPropertyChanged("SelectedSheet");
		}
	}

	public bool IsPlaceOnSheet
	{
		get
		{
			return o7wUOf9mliZ;
		}
		set
		{
			o7wUOf9mliZ = value;
			OnPropertyChanged("IsPlaceOnSheet");
		}
	}

	public bool IsAutoDetectSheet
	{
		get
		{
			return VdaUOIMZ3RS;
		}
		set
		{
			VdaUOIMZ3RS = value;
			OnPropertyChanged("IsAutoDetectSheet");
		}
	}

	public ObservableCollection<ElementDisplayItem<ElementType>> ViewportTypes
	{
		[CompilerGenerated]
		get
		{
			return zoiUOyn73CX;
		}
		[CompilerGenerated]
		set
		{
			zoiUOyn73CX = value;
		}
	}

	public ElementDisplayItem<ElementType> SelectedViewportType
	{
		get
		{
			return sivUOSBKrm8;
		}
		set
		{
			sivUOSBKrm8 = value;
			OnPropertyChanged("SelectedViewportType");
		}
	}

	public ElementDisplayItem<ElementType> SelectedMcdViewportType
	{
		get
		{
			return SZHUOWnA84t;
		}
		set
		{
			SZHUOWnA84t = value;
			OnPropertyChanged("SelectedMcdViewportType");
		}
	}

	public double ViewportLabelOffsetMM
	{
		get
		{
			return f15UO8bfKfB;
		}
		set
		{
			f15UO8bfKfB = value;
			OnPropertyChanged("ViewportLabelOffsetMM");
		}
	}

	public bool IsCreateMcnWithTag
	{
		get
		{
			return iXdUO55VSD3;
		}
		set
		{
			iXdUO55VSD3 = value;
			OnPropertyChanged("IsCreateMcnWithTag");
		}
	}

	public bool IsShowSupportSelection
	{
		get
		{
			return yvSUOu0K9Ga;
		}
		set
		{
			yvSUOu0K9Ga = value;
			OnPropertyChanged("IsShowSupportSelection");
		}
	}

	public bool IsSupportColumn
	{
		get
		{
			return o7xUO1vv5Th;
		}
		set
		{
			o7xUO1vv5Th = value;
			OnPropertyChanged("IsSupportColumn");
		}
	}

	public bool IsSupportFoundation
	{
		get
		{
			return JdxUO7yfDoq;
		}
		set
		{
			JdxUO7yfDoq = value;
			OnPropertyChanged("IsSupportFoundation");
		}
	}

	public bool IsSupportBeam
	{
		get
		{
			return i50UOOFtmL6;
		}
		set
		{
			i50UOOFtmL6 = value;
			OnPropertyChanged("IsSupportBeam");
		}
	}

	public bool IsPriorityFoundationSupport
	{
		get
		{
			return ko9UOqAwgxl;
		}
		set
		{
			ko9UOqAwgxl = value;
			OnPropertyChanged("IsPriorityFoundationSupport");
		}
	}

	public bool IsUseManualGeometry
	{
		get
		{
			return rdEUOgpu1NO;
		}
		set
		{
			rdEUOgpu1NO = value;
			OnPropertyChanged("IsUseManualGeometry");
		}
	}

	public ObservableCollection<NjMnBWPebLWkkkbOAVKh> ManualItems
	{
		[CompilerGenerated]
		get
		{
			return qrwUOa92pQP;
		}
		[CompilerGenerated]
		set
		{
			qrwUOa92pQP = value;
		}
	}

	public NjMnBWPebLWkkkbOAVKh SelectedManualItem
	{
		get
		{
			return JnFUOKjTeKF;
		}
		set
		{
			JnFUOKjTeKF = value;
			OnPropertyChanged("SelectedManualItem");
			if (value != null && value.HostId != null)
			{
				try
				{
					List<ElementId> elementIds = new List<ElementId> { value.HostId };
					PcGU1P9vamF.Selection.SetElementIds(elementIds);
				}
				catch
				{
				}
			}
		}
	}

	public void lFHUugGi3uG(string string_7, StatusLevel statusLevel_1 = StatusLevel.Info)
	{
		StatusText = string_7;
		StatusType = statusLevel_1;
	}

	public AutoDimRebarMcdViewModel(UIDocument uidocument_1, List<FamilyInstance> list_3)
	{
		PcGU1P9vamF = uidocument_1;
		R4xU1RHNj59 = uidocument_1.Document;
		SelectedBeams = list_3;
		zgUU1Zj2QDG = new AutoDimRebarMcdService();
		McnConfig = new AutoMcnDamViewModel(PcGU1P9vamF);
		M5QUuk3RUCQ();
		x9PUuYpXnPg();
		Jp8U1s7yyf3();
		C9tU1Hhfj99();
		zQmU1iu4H2a();
		IP1U1XV82G1 = new AutoDimRebarMcdHandler(this, zgUU1Zj2QDG);
		bI3U103W8qt = ExternalEvent.Create(IP1U1XV82G1);
		ndJUuarw87j();
	}

	private void ndJUuarw87j()
	{
		ExecuteCommand = new RelayCommand(SGcU1LxSKSn);
		CloseCommand = new RelayCommand(Close);
		SaveSettingsCommand = new RelayCommand(bpVU1UxQ6S2);
		DeleteConfigCommand = new RelayCommand(L4NUud8SBEy);
		BrowseConfigFolderCommand = new RelayCommand(sqUUuoh2Rnj);
		FilterSupportsCommand = new RelayCommand(J2EU1eFIEpT);
		AddConfigCommand = new RelayCommand(RZgUupQ1Skq);
		ImportConfigCommand = new RelayCommand(FFNUutPZnKY);
		ExportConfigCommand = new RelayCommand(qJLUuzKZm8t);
		MoveUpCommand = new RelayCommand(hL9U1VifSma);
		MoveDownCommand = new RelayCommand(jWAU1nHG9xw);
		PickSequentialCommand = new RelayCommand(aOVU1x2vOsf);
		PickBeamsCommand = new RelayCommand(sx3U1mvt21F);
		RemoveManualItemCommand = new RelayCommand(xW4U1NppM1i);
		ClearManualItemsCommand = new RelayCommand(T3WU1T8OE39);
	}

	private static void LrIUuKpDQ1a(object object_2)
	{
	}

	private void Close(object obj)
	{
		CloseAction?.Invoke();
	}

	private void GPFUuE5QDXr()
	{
		System.Windows.Application current = System.Windows.Application.Current;
		if (current == null)
		{
			return;
		}
		Dispatcher dispatcher = ((DispatcherObject)current).Dispatcher;
		if (dispatcher == null)
		{
			return;
		}
		dispatcher.Invoke((Action)(() =>
		{
			System.Windows.Application current2 = System.Windows.Application.Current;
			Window window = ((current2 != null) ? current2.Windows.OfType<Window>().FirstOrDefault((Window w) =>
			{
				if (!w.IsActive)
				{
					string title = w.Title;
					if (title == null || !title.Contains("AutoDim"))
					{
						return w.Title?.Contains("MCD") ?? false;
					}
				}
				return true;
			}) : null);
			if (window != null)
			{
				window.Activate();
				window.Focus();
			}
		}));
	}

	private string mKbUu4N7Zxy()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "AutoDimRebarMcd");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return text;
		}
		return ConfigFolderPath;
	}

	private void sqUUuoh2Rnj(object object_2)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Chọn thư mục lưu cấu hình";
		if (Directory.Exists(ConfigFolderPath))
		{
			folderBrowserDialog.SelectedPath = ConfigFolderPath;
		}
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ConfigFolderPath = folderBrowserDialog.SelectedPath;
			L7YUuAXO8vF();
			x9PUuYpXnPg();
		}
	}

	private void M5QUuk3RUCQ()
	{
		try
		{
			string path = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "AutoDimRebarMcd"), "machine.json");
			if (File.Exists(path))
			{
				string value = File.ReadAllText(path);
				var anonymousTypeObject = new
				{
					ConfigFolderPath = ""
				};
				var anon = JsonConvert.DeserializeAnonymousType(value, anonymousTypeObject);
				if (!string.IsNullOrEmpty(anon.ConfigFolderPath) && Directory.Exists(anon.ConfigFolderPath))
				{
					ConfigFolderPath = anon.ConfigFolderPath;
				}
			}
		}
		catch
		{
		}
	}

	private void L7YUuAXO8vF()
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "AutoDimRebarMcd");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string path = Path.Combine(text, "machine.json");
			string contents = JsonSerializerHelper.McUnYeWLV6q(new { ConfigFolderPath });
			File.WriteAllText(path, contents);
		}
		catch
		{
		}
	}

	private string pfDUuFmPn0N(string string_7)
	{
		if (string.IsNullOrEmpty(string_7))
		{
			string_7 = "Default";
		}
		return Path.Combine(mKbUu4N7Zxy(), string_7 + ".json");
	}

	private void x9PUuYpXnPg()
	{
		J2hU7lavVBO = true;
		try
		{
			string selectedConfigName = SelectedConfigName;
			SavedConfigs.Clear();
			string path = mKbUu4N7Zxy();
			if (Directory.Exists(path))
			{
				string[] files = Directory.GetFiles(path, "*.json");
				foreach (string path2 in files)
				{
					SavedConfigs.Add(Path.GetFileNameWithoutExtension(path2));
				}
			}
			if (!SavedConfigs.Contains("Default"))
			{
				SavedConfigs.Insert(0, "Default");
			}
			if (string.IsNullOrEmpty(selectedConfigName) || !SavedConfigs.Contains(selectedConfigName))
			{
				if (string.IsNullOrEmpty(SelectedConfigName))
				{
					SelectedConfigName = "Default";
				}
			}
			else
			{
				SelectedConfigName = selectedConfigName;
			}
		}
		finally
		{
			J2hU7lavVBO = false;
		}
	}

	private void L4NUud8SBEy(object object_2)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show("Warning", "Cannot delete Default config.");
			return;
		}
		string path = pfDUuFmPn0N(SelectedConfigName);
		if (File.Exists(path) && Autodesk.Revit.UI.TaskDialog.Show("Confirm", "Delete configuration '" + SelectedConfigName + "'?", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
		{
			string selectedConfigName = SelectedConfigName;
			File.Delete(path);
			x9PUuYpXnPg();
			SelectedConfigName = "Default";
			lFHUugGi3uG("✓ Đã xóa cấu hình '" + selectedConfigName + "'", StatusLevel.Warning);
		}
	}

	private void RZgUupQ1Skq(object object_2)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseEnterTemplateBeforeAdd);
		}
		else if (!SavedConfigs.Contains(SelectedConfigName))
		{
			bpVU1UxQ6S2(null);
			x9PUuYpXnPg();
			lFHUugGi3uG($"✓ Đã tạo cấu hình mới '{SelectedConfigName}' ({DateTime.Now:HH:mm:ss})", StatusLevel.Success);
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_CreatedTemplate, SelectedConfigName));
		}
		else
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, "Template '" + SelectedConfigName + "' đã tồn tại. Bấm 'Cập Nhật' để lưu thay đổi.");
		}
	}

	private void FFNUutPZnKY(object object_2)
	{
		try
		{
			using OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "JSON Files (*.json)|*.json";
			openFileDialog.Title = "Import Template";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				string fileName = openFileDialog.FileName;
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
				string destFileName = pfDUuFmPn0N(fileNameWithoutExtension);
				File.Copy(fileName, destFileName, overwrite: true);
				x9PUuYpXnPg();
				SelectedConfigName = fileNameWithoutExtension;
				lFHUugGi3uG("✓ Đã tải vào cấu hình '" + fileNameWithoutExtension + "'", StatusLevel.Success);
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_ImportedTemplate, fileNameWithoutExtension));
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorImport + ex.Message);
		}
	}

	private void qJLUuzKZm8t(object object_2)
	{
		try
		{
			if (!string.IsNullOrEmpty(SelectedConfigName))
			{
				using (SaveFileDialog saveFileDialog = new SaveFileDialog())
				{
					saveFileDialog.Filter = "JSON Files (*.json)|*.json";
					saveFileDialog.Title = "Export Template";
					saveFileDialog.FileName = SelectedConfigName + ".json";
					if (saveFileDialog.ShowDialog() == DialogResult.OK)
					{
						string text = pfDUuFmPn0N(SelectedConfigName);
						if (File.Exists(text))
						{
							File.Copy(text, saveFileDialog.FileName, overwrite: true);
							lFHUugGi3uG("✓ Đã xuất cấu hình '" + SelectedConfigName + "'", StatusLevel.Success);
							Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_ExportedTemplate, SelectedConfigName));
						}
						else
						{
							bpVU1UxQ6S2(null);
							text = pfDUuFmPn0N(SelectedConfigName);
							if (File.Exists(text))
							{
								File.Copy(text, saveFileDialog.FileName, overwrite: true);
								lFHUugGi3uG("✓ Đã xuất cấu hình '" + SelectedConfigName + "'", StatusLevel.Success);
								Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_ExportedTemplate, SelectedConfigName));
							}
						}
					}
					return;
				}
			}
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectTemplate);
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorExport + ex.Message);
		}
	}

	private void hL9U1VifSma(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num > 0)
			{
				J2hU7lavVBO = true;
				SavedConfigs.Move(num, num - 1);
				J2hU7lavVBO = false;
			}
		}
	}

	private void jWAU1nHG9xw(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num >= 0 && num < SavedConfigs.Count - 1)
			{
				J2hU7lavVBO = true;
				SavedConfigs.Move(num, num + 1);
				J2hU7lavVBO = false;
			}
		}
	}

	private void Jp8U1s7yyf3()
	{
		List<DimensionType> source = (from DimensionType x in new FilteredElementCollector(R4xU1RHNj59).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear
			orderby x.Name
			select x).ToList();
		DimensionTypes = new ObservableCollection<ElementDisplayItem<DimensionType>>(source.Select((DimensionType x) => new ElementDisplayItem<DimensionType>(x.Name, x)));
		List<FamilySymbol> source2 = (from FamilySymbol x in new FilteredElementCollector(R4xU1RHNj59).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags)
			orderby x.Name
			select x).ToList();
		TagTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(source2.Select((FamilySymbol x) => new ElementDisplayItem<FamilySymbol>(x.Name, x)));
		List<MultiReferenceAnnotationType> source3 = (from MultiReferenceAnnotationType x in new FilteredElementCollector(R4xU1RHNj59).OfClass(typeof(MultiReferenceAnnotationType))
			orderby x.Name
			select x).ToList();
		MultiRebarTagTypes = new ObservableCollection<ElementDisplayItem<MultiReferenceAnnotationType>>(source3.Select((MultiReferenceAnnotationType x) => new ElementDisplayItem<MultiReferenceAnnotationType>(x.Name, x)));
		if (MultiRebarTagTypes.Any())
		{
			SelectedMultiRebarTagType = MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName.Contains("BS-A3_SL")) ?? MultiRebarTagTypes.FirstOrDefault();
		}
		List<ViewFamilyType> source4 = (from ViewFamilyType x in new FilteredElementCollector(R4xU1RHNj59).OfClass(typeof(ViewFamilyType))
			where x.ViewFamily == ViewFamily.Detail
			orderby x.Name
			select x).ToList();
		SectionTypes = new ObservableCollection<ElementDisplayItem<ViewFamilyType>>(source4.Select((ViewFamilyType x) => new ElementDisplayItem<ViewFamilyType>(x.Name, x)));
		List<ViewFamilyType> source5 = (from ViewFamilyType x in new FilteredElementCollector(R4xU1RHNj59).OfClass(typeof(ViewFamilyType))
			where x.ViewFamily == ViewFamily.Detail || x.ViewFamily == ViewFamily.Section
			orderby x.Name
			select x).ToList();
		McdViewTypes = new ObservableCollection<ElementDisplayItem<ViewFamilyType>>(source5.Select((ViewFamilyType x) => new ElementDisplayItem<ViewFamilyType>(x.Name, x)));
		List<MFUkI7PePMNDEcju9o35> list = new List<MFUkI7PePMNDEcju9o35>
		{
			new MFUkI7PePMNDEcju9o35("<None>", null)
		};
		foreach (Autodesk.Revit.DB.View item in (from v in new FilteredElementCollector(R4xU1RHNj59).OfClass(typeof(Autodesk.Revit.DB.View)).Cast<Autodesk.Revit.DB.View>().Where((Autodesk.Revit.DB.View v) =>
			{
				if (!v.IsTemplate)
				{
					return false;
				}
				return v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail || v.ViewType == ViewType.Elevation;
			})
			orderby v.Name
			select v).ToList())
		{
			list.Add(new MFUkI7PePMNDEcju9o35(item.Name, item));
		}
		ViewTemplates = new ObservableCollection<MFUkI7PePMNDEcju9o35>(list);
		List<FamilySymbol> source6 = (from FamilySymbol x in new FilteredElementCollector(R4xU1RHNj59).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
			orderby x.Name
			select x).ToList();
		BreakLineTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(source6.Select((FamilySymbol x) => new ElementDisplayItem<FamilySymbol>(x.Name, x)));
		List<SpotDimensionType> source7 = (from SpotDimensionType x in new FilteredElementCollector(R4xU1RHNj59).OfClass(typeof(SpotDimensionType))
			orderby x.Name
			select x).ToList();
		SpotElevationTypes = new ObservableCollection<ElementDisplayItem<SpotDimensionType>>(source7.Select((SpotDimensionType x) => new ElementDisplayItem<SpotDimensionType>(x.Name, x)));
		List<GraphicsStyle> source8 = (from x in new FilteredElementCollector(R4xU1RHNj59).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().Where((GraphicsStyle gs) =>
			{
				if (gs.GraphicsStyleCategory.Id.Value == -2000051L)
				{
					return true;
				}
				return gs.GraphicsStyleCategory.Parent != null && gs.GraphicsStyleCategory.Parent.Id.Value == -2000051L;
			})
			orderby x.Name
			select x).ToList();
		LineStyles = new ObservableCollection<ElementDisplayItem<GraphicsStyle>>(source8.Select((GraphicsStyle x) => new ElementDisplayItem<GraphicsStyle>(x.Name, x)));
		List<ViewSheet> source9 = (from ViewSheet x in new FilteredElementCollector(R4xU1RHNj59).OfClass(typeof(ViewSheet))
			orderby x.SheetNumber
			select x).ToList();
		Sheets = new ObservableCollection<ElementDisplayItem<ViewSheet>>(source9.Select((ViewSheet x) => new ElementDisplayItem<ViewSheet>(x.SheetNumber + " - " + x.Name, x)));
		List<ElementType> source10 = (from ElementType x in from x in new FilteredElementCollector(R4xU1RHNj59).OfClass(typeof(ElementType)).WhereElementIsElementType()
				where x.get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString() == "Viewport"
				select x
			orderby x.Name
			select x).ToList();
		ViewportTypes = new ObservableCollection<ElementDisplayItem<ElementType>>(source10.Select((ElementType x) => new ElementDisplayItem<ElementType>(x.Name, x)));
		List<ElementId> list2 = (from x in new FilteredElementCollector(R4xU1RHNj59).WhereElementIsNotElementType().WherePasses(new ElementMulticategoryFilter(new List<BuiltInCategory> { BuiltInCategory.OST_StructuralFoundation })).ToList()
			select x.GetTypeId()).Distinct().ToList();
		List<SelectableFamilyItem> list3 = new List<SelectableFamilyItem>();
		foreach (ElementId item2 in list2)
		{
			if (!(item2 == ElementId.InvalidElementId) && R4xU1RHNj59.GetElement(item2) is ElementType elementType)
			{
				list3.Add(new SelectableFamilyItem
				{
					Name = elementType.Name,
					IsSelected = true,
					FamilyId = item2
				});
			}
		}
		FoundationTypes = new ObservableCollection<SelectableFamilyItem>(list3.OrderBy((SelectableFamilyItem x) => x.Name));
	}

	public void C9tU1Hhfj99()
	{
		string path = pfDUuFmPn0N(SelectedConfigName);
		AutoDimRebarMcdSettings JKjPet5fdGn = AutoDimRebarMcdSettings.Load(path);
		DimOffsetL1 = ((JKjPet5fdGn.DimOffsetL1 != 0.0) ? JKjPet5fdGn.DimOffsetL1 : 410.0);
		DimOffsetL2 = ((JKjPet5fdGn.DimOffsetL2 != 0.0) ? JKjPet5fdGn.DimOffsetL2 : 820.0);
		DimOffsetL3 = ((JKjPet5fdGn.DimOffsetL3 != 0.0) ? JKjPet5fdGn.DimOffsetL3 : 1200.0);
		BeamHeightDimOffsetXMM = JKjPet5fdGn.BeamHeightDimOffsetXMM;
		SkipMidZoneStirrups = JKjPet5fdGn.SkipMidZoneStirrups;
		IsCreateDim = JKjPet5fdGn.IsCreateDim;
		IsCreateTagMainRebar = JKjPet5fdGn.IsCreateTagMainRebar;
		IsCreateTagExtraRebar = JKjPet5fdGn.IsCreateTagExtraRebar;
		IsCreateTagStirrup = JKjPet5fdGn.IsCreateTagStirrup;
		IsCreateBreakLine = JKjPet5fdGn.IsCreateBreakLine;
		IsCreateSpotElevation = JKjPet5fdGn.IsCreateSpotElevation;
		IsUseManualGeometry = JKjPet5fdGn.IsUseManualGeometry;
		TagOffsetX_Left = JKjPet5fdGn.TagOffsetX_Left;
		TagOffsetX_Mid = JKjPet5fdGn.TagOffsetX_Mid;
		TagOffsetX_Right = JKjPet5fdGn.TagOffsetX_Right;
		SideBarTagOffsetY = JKjPet5fdGn.SideBarTagOffsetY;
		TagShoulderLength = JKjPet5fdGn.TagShoulderLength;
		MainTopOffsetY = JKjPet5fdGn.MainTopOffsetY;
		MainBottomOffsetY = JKjPet5fdGn.MainBottomOffsetY;
		ExtraTopOffsetY = JKjPet5fdGn.ExtraTopOffsetY;
		ExtraBottomOffsetY = JKjPet5fdGn.ExtraBottomOffsetY;
		SameLayerExtraTopOffsetY = JKjPet5fdGn.SameLayerExtraTopOffsetY;
		SameLayerExtraBottomOffsetY = JKjPet5fdGn.SameLayerExtraBottomOffsetY;
		StirrupTagOffsetX = JKjPet5fdGn.StirrupTagOffsetX;
		StirrupTagOffsetY = ((JKjPet5fdGn.StirrupTagOffsetY != 0.0) ? JKjPet5fdGn.StirrupTagOffsetY : 410.0);
		IsCompareGeometry = JKjPet5fdGn.IsCompareGeometry;
		IsCompareMainRebar = JKjPet5fdGn.IsCompareMainRebar;
		IsCompareExtraRebar = JKjPet5fdGn.IsCompareExtraRebar;
		IsCompareStirrup = JKjPet5fdGn.IsCompareStirrup;
		IsCompareRebarNumber = JKjPet5fdGn.IsCompareRebarNumber;
		IsForceAllSections = JKjPet5fdGn.IsForceAllSections;
		SectionRatio1 = JKjPet5fdGn.SectionRatio1;
		SectionRatio2 = JKjPet5fdGn.SectionRatio2;
		SectionRatio3 = JKjPet5fdGn.SectionRatio3;
		IsMcnUseColumnSpan = JKjPet5fdGn.IsMcnUseColumnSpan;
		IsMcnUseFoundationSpan = JKjPet5fdGn.IsMcnUseFoundationSpan;
		UseSectionDistanceMode = JKjPet5fdGn.UseSectionDistanceMode;
		SectionDistanceLeftMM = JKjPet5fdGn.SectionDistanceLeftMM;
		SectionDistanceRightMM = JKjPet5fdGn.SectionDistanceRightMM;
		SectionCropOffsetTop = JKjPet5fdGn.SectionCropOffsetTop;
		SectionCropOffsetBottom = JKjPet5fdGn.SectionCropOffsetBottom;
		SectionCropOffsetSide = JKjPet5fdGn.SectionCropOffsetSide;
		SectionFarClipOffset = JKjPet5fdGn.SectionFarClipOffset;
		if (McdViewTypes != null && McdViewTypes.Any())
		{
			SelectedMcdViewType = McdViewTypes.FirstOrDefault((ElementDisplayItem<ViewFamilyType> x) => x.DisplayName == JKjPet5fdGn.SelectedMcdViewTypeName) ?? McdViewTypes.FirstOrDefault((ElementDisplayItem<ViewFamilyType> x) => x.DisplayName.IndexOf("MCD", StringComparison.OrdinalIgnoreCase) >= 0) ?? McdViewTypes.FirstOrDefault();
		}
		if (ViewTemplates != null && ViewTemplates.Any())
		{
			SelectedMcdViewTemplate = ViewTemplates.FirstOrDefault((MFUkI7PePMNDEcju9o35 x) => x.DisplayName == JKjPet5fdGn.SelectedMcdViewTemplateName) ?? ViewTemplates.FirstOrDefault((MFUkI7PePMNDEcju9o35 x) => x.DisplayName == "<None>") ?? ViewTemplates.FirstOrDefault();
			SelectedMcnViewTemplate = ViewTemplates.FirstOrDefault((MFUkI7PePMNDEcju9o35 x) => x.DisplayName == JKjPet5fdGn.SelectedMcnViewTemplateName) ?? ViewTemplates.FirstOrDefault((MFUkI7PePMNDEcju9o35 x) => x.DisplayName == "<None>") ?? ViewTemplates.FirstOrDefault();
		}
		McdNamingRule = (string.IsNullOrWhiteSpace(JKjPet5fdGn.McdNamingRule) ? "CHI TIẾT DẦM {Mark}" : JKjPet5fdGn.McdNamingRule);
		if (SectionTypes != null && SectionTypes.Any())
		{
			SelectedSectionType = SectionTypes.FirstOrDefault((ElementDisplayItem<ViewFamilyType> x) => x.DisplayName == JKjPet5fdGn.SelectedSectionTypeName) ?? SectionTypes.FirstOrDefault();
		}
		if (DimensionTypes != null && DimensionTypes.Any())
		{
			SelectedDimensionType = DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> x) => x.DisplayName == JKjPet5fdGn.SelectedDimensionTypeName) ?? DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> x) => x.DisplayName.Contains("BS - Linear 2.0mm F-0.8 Arial")) ?? DimensionTypes.FirstOrDefault();
		}
		if (TagTypes == null || !TagTypes.Any())
		{
			goto IL_0448;
		}
		SelectedTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == JKjPet5fdGn.SelectedTagTypeName) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT_SL&DK_BOT")) ?? TagTypes.FirstOrDefault();
		SelectedTagTypeRight = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == JKjPet5fdGn.SelectedTagTypeName_Right) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_T_RT_SL&DK_BOT")) ?? TagTypes.FirstOrDefault();
		SelectedStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == JKjPet5fdGn.SelectedStirrupTagTypeName) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT_DK&KC_MID")) ?? TagTypes.FirstOrDefault();
		SelectedSingleRebarTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == JKjPet5fdGn.SelectedSingleRebarTagTypeName) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("@BSA3-RT_BOT")) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT_SL&DK_BOT")) ?? TagTypes.FirstOrDefault();
		SelectedLeftStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == JKjPet5fdGn.SelectedLeftStirrupTagTypeName) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_T_RT_DK&KC_MID")) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_T_RT_DK&KC_BOT")) ?? TagTypes.FirstOrDefault();
		ObservableCollection<ElementDisplayItem<MultiReferenceAnnotationType>> multiRebarTagTypes = MultiRebarTagTypes;
		object obj;
		if (multiRebarTagTypes != null)
		{
			obj = multiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName == JKjPet5fdGn.SelectedMultiRebarTagTypeName);
			if (obj != null)
			{
				goto IL_0e21;
			}
		}
		else
		{
			obj = null;
		}
		obj = MultiRebarTagTypes?.FirstOrDefault();
		goto IL_0e21;
		IL_0e21:
		SelectedMultiRebarTagType = (ElementDisplayItem<MultiReferenceAnnotationType>)obj;
		goto IL_0448;
		IL_0448:
		if (BreakLineTypes != null && BreakLineTypes.Any())
		{
			SelectedBreakLineType = BreakLineTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == JKjPet5fdGn.SelectedBreakLineTypeName) ?? BreakLineTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("1-20")) ?? BreakLineTypes.FirstOrDefault();
		}
		BreakLineOffsetMM = JKjPet5fdGn.BreakLineOffsetMM;
		if (SpotElevationTypes != null && SpotElevationTypes.Any())
		{
			SelectedSpotElevationType = SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> x) => x.DisplayName == JKjPet5fdGn.SelectedSpotElevationTypeName) ?? SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> x) => x.DisplayName.Contains("BS-2-Cao độ mặt đứng")) ?? SpotElevationTypes.FirstOrDefault();
		}
		SpotElevationOffsetXMM = JKjPet5fdGn.SpotElevationOffsetXMM;
		if (LineStyles != null && LineStyles.Any())
		{
			SelectedRebarEndLineStyle = LineStyles.FirstOrDefault((ElementDisplayItem<GraphicsStyle> x) => x.DisplayName == JKjPet5fdGn.SelectedRebarEndLineStyleName) ?? LineStyles.FirstOrDefault((ElementDisplayItem<GraphicsStyle> x) => x.DisplayName.Contains("<Thin Lines>")) ?? LineStyles.FirstOrDefault((ElementDisplayItem<GraphicsStyle> x) => x.DisplayName.Contains("Thin Lines")) ?? LineStyles.FirstOrDefault();
		}
		RebarEndLineLengthMM = JKjPet5fdGn.RebarEndLineLengthMM;
		IsCreateRebarEndSymbol = JKjPet5fdGn.IsCreateRebarEndSymbol;
		if (Sheets != null && Sheets.Any())
		{
			SelectedSheet = Sheets.FirstOrDefault((ElementDisplayItem<ViewSheet> x) => x.DisplayName == JKjPet5fdGn.SelectedSheetName) ?? Sheets.FirstOrDefault();
		}
		IsPlaceOnSheet = JKjPet5fdGn.IsPlaceOnSheet;
		IsAutoDetectSheet = JKjPet5fdGn.IsAutoDetectSheet;
		if (ViewportTypes != null && ViewportTypes.Any())
		{
			SelectedViewportType = ViewportTypes.FirstOrDefault((ElementDisplayItem<ElementType> x) => x.DisplayName == JKjPet5fdGn.SelectedViewportTypeName) ?? ViewportTypes.FirstOrDefault((ElementDisplayItem<ElementType> x) => x.DisplayName.Contains("MC") || x.DisplayName.Contains("view")) ?? ViewportTypes.FirstOrDefault();
			SelectedMcdViewportType = ViewportTypes.FirstOrDefault((ElementDisplayItem<ElementType> x) => x.DisplayName == JKjPet5fdGn.SelectedMcdViewportTypeName) ?? ViewportTypes.FirstOrDefault();
		}
		ViewportLabelOffsetMM = JKjPet5fdGn.ViewportLabelOffsetMM;
		IsCreateMcnWithTag = JKjPet5fdGn.IsCreateMcnWithTag;
		IsCreateMcnDim = JKjPet5fdGn.IsCreateMcnDim;
		IsCreateMcnMainTag = JKjPet5fdGn.IsCreateMcnMainTag;
		IsCreateMcnStirrupTag = JKjPet5fdGn.IsCreateMcnStirrupTag;
		IsCreateMcnSideTag = JKjPet5fdGn.IsCreateMcnSideTag;
		IsCreateMcnSpotElevation = JKjPet5fdGn.IsCreateMcnSpotElevation;
		IsCreateMcnBreakLine = JKjPet5fdGn.IsCreateMcnBreakLine;
		McnDimOffsetYMM = JKjPet5fdGn.McnDimOffsetYMM;
		McnMainTagOffsetXMM = JKjPet5fdGn.McnMainTagOffsetXMM;
		McnStirrupTagOffsetXMM = JKjPet5fdGn.McnStirrupTagOffsetXMM;
		McnSideTagOffsetYMM = JKjPet5fdGn.McnSideTagOffsetYMM;
		McnSpotElevOffsetXMM = JKjPet5fdGn.McnSpotElevOffsetXMM;
		McnSpotElevOffsetYMM = JKjPet5fdGn.McnSpotElevOffsetYMM;
		McnBreakLineOffsetXMM = JKjPet5fdGn.McnBreakLineOffsetXMM;
		McnBreakLineOffsetYMM = JKjPet5fdGn.McnBreakLineOffsetYMM;
		IsShowSupportSelection = JKjPet5fdGn.IsShowSupportSelection;
		IsSupportColumn = JKjPet5fdGn.IsSupportColumn;
		IsSupportFoundation = JKjPet5fdGn.IsSupportFoundation;
		IsSupportBeam = JKjPet5fdGn.IsSupportBeam;
		IsPriorityFoundationSupport = JKjPet5fdGn.IsPriorityFoundationSupport;
		if (JKjPet5fdGn.SelectedFoundationTypes == null || JKjPet5fdGn.SelectedFoundationTypes.Count <= 0 || FoundationTypes == null)
		{
			if (FoundationTypes != null)
			{
				foreach (SelectableFamilyItem foundationType in FoundationTypes)
				{
					foundationType.IsSelected = true;
				}
			}
		}
		else
		{
			foreach (SelectableFamilyItem foundationType2 in FoundationTypes)
			{
				foundationType2.IsSelected = JKjPet5fdGn.SelectedFoundationTypes.Contains(foundationType2.Name);
			}
		}
		if (McnConfig != null)
		{
			if (!string.IsNullOrEmpty(JKjPet5fdGn.SelectedMcnDimensionTypeName) && McnConfig.DimensionTypes != null)
			{
				McnConfig.SelectedDimensionType = McnConfig.DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> x) => x.DisplayName == JKjPet5fdGn.SelectedMcnDimensionTypeName) ?? McnConfig.DimensionTypes.FirstOrDefault();
			}
			if (McnConfig.TagTypes != null && McnConfig.TagTypes.Any())
			{
				if (!string.IsNullOrEmpty(JKjPet5fdGn.SelectedMcnTagTypeName))
				{
					McnConfig.SelectedTagType = McnConfig.TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == JKjPet5fdGn.SelectedMcnTagTypeName) ?? McnConfig.TagTypes.FirstOrDefault();
				}
				if (!string.IsNullOrEmpty(JKjPet5fdGn.SelectedSingleRebarTagTypeName))
				{
					McnConfig.SelectedSingleRebarTagType = McnConfig.TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == JKjPet5fdGn.SelectedSingleRebarTagTypeName) ?? McnConfig.TagTypes.FirstOrDefault();
				}
				if (!string.IsNullOrEmpty(JKjPet5fdGn.SelectedMcnStirrupTagTypeName))
				{
					McnConfig.SelectedStirrupTagType = McnConfig.TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == JKjPet5fdGn.SelectedMcnStirrupTagTypeName) ?? McnConfig.TagTypes.FirstOrDefault();
				}
				if (!string.IsNullOrEmpty(JKjPet5fdGn.SelectedLeftStirrupTagTypeName))
				{
					McnConfig.SelectedLeftStirrupTagType = McnConfig.TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == JKjPet5fdGn.SelectedLeftStirrupTagTypeName) ?? McnConfig.TagTypes.FirstOrDefault();
				}
			}
			if (McnConfig.MultiRebarTagTypes != null && !string.IsNullOrEmpty(JKjPet5fdGn.SelectedMultiRebarTagTypeName))
			{
				McnConfig.SelectedMultiRebarTagType = McnConfig.MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName == JKjPet5fdGn.SelectedMultiRebarTagTypeName) ?? McnConfig.MultiRebarTagTypes.FirstOrDefault();
			}
			if (McnConfig.BreakLineTypes != null && !string.IsNullOrEmpty(JKjPet5fdGn.SelectedMcnBreakLineTypeName))
			{
				McnConfig.SelectedBreakLineType = McnConfig.BreakLineTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == JKjPet5fdGn.SelectedMcnBreakLineTypeName) ?? McnConfig.BreakLineTypes.FirstOrDefault();
			}
			if (McnConfig.SpotElevationTypes != null && !string.IsNullOrEmpty(JKjPet5fdGn.SelectedMcnSpotElevationTypeName))
			{
				McnConfig.SelectedSpotElevationType = McnConfig.SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> x) => x.DisplayName == JKjPet5fdGn.SelectedMcnSpotElevationTypeName) ?? McnConfig.SpotElevationTypes.FirstOrDefault();
			}
			McnConfig.BreakLineOffsetMM = ((JKjPet5fdGn.McnBreakLineOffsetMM <= 0.0) ? 50.0 : JKjPet5fdGn.McnBreakLineOffsetMM);
			McnConfig.IsCreateDim = JKjPet5fdGn.IsCreateMcnDim;
			McnConfig.IsCreateMainTag = JKjPet5fdGn.IsCreateMcnMainTag;
			McnConfig.IsCreateStirrupTag = JKjPet5fdGn.IsCreateMcnStirrupTag;
			McnConfig.IsCreateSideTag = JKjPet5fdGn.IsCreateMcnSideTag;
			McnConfig.IsCreateBreakLine = JKjPet5fdGn.IsCreateMcnBreakLine;
			McnConfig.IsCreateSpotElevation = JKjPet5fdGn.IsCreateMcnSpotElevation;
			McnConfig.TagOffsetMM = JKjPet5fdGn.TagOffsetMM;
			McnConfig.TagHeightMM = JKjPet5fdGn.TagHeightMM;
			McnConfig.TagPaddingMM = JKjPet5fdGn.TagPaddingMM;
			McnConfig.MaxDeviationMM = JKjPet5fdGn.MaxDeviationMM;
			McnConfig.RebarOffsetFactor = JKjPet5fdGn.RebarOffsetFactor;
			McnConfig.OuterTagGapMM = JKjPet5fdGn.OuterTagGapMM;
			McnConfig.DimTagOffsetMM = JKjPet5fdGn.DimTagOffsetMM;
			McnConfig.OuterTagSpacingMM = JKjPet5fdGn.OuterTagSpacingMM;
		}
		lFHUugGi3uG("Đã tải cấu hình: '" + SelectedConfigName + "'");
	}

	private void bpVU1UxQ6S2(object object_2)
	{
		try
		{
			AutoDimRebarMcdSettings autoDimRebarMcdSettings = new AutoDimRebarMcdSettings
			{
				SelectedDimensionTypeName = SelectedDimensionType?.DisplayName,
				SelectedTagTypeName = SelectedTagType?.DisplayName,
				SelectedTagTypeName_Right = SelectedTagTypeRight?.DisplayName,
				SelectedStirrupTagTypeName = SelectedStirrupTagType?.DisplayName,
				DimOffsetL1 = DimOffsetL1,
				DimOffsetL2 = DimOffsetL2,
				DimOffsetL3 = DimOffsetL3,
				BeamHeightDimOffsetXMM = BeamHeightDimOffsetXMM,
				SkipMidZoneStirrups = SkipMidZoneStirrups,
				IsCreateDim = IsCreateDim,
				IsCreateTagMainRebar = IsCreateTagMainRebar,
				IsCreateTagExtraRebar = IsCreateTagExtraRebar,
				IsCreateTagStirrup = IsCreateTagStirrup,
				IsCreateBreakLine = IsCreateBreakLine,
				IsCreateSpotElevation = IsCreateSpotElevation,
				IsUseManualGeometry = IsUseManualGeometry,
				TagOffsetX_Left = TagOffsetX_Left,
				TagOffsetX_Mid = TagOffsetX_Mid,
				TagOffsetX_Right = TagOffsetX_Right,
				TagShoulderLength = TagShoulderLength,
				SideBarTagOffsetY = SideBarTagOffsetY,
				MainTopOffsetY = MainTopOffsetY,
				MainBottomOffsetY = MainBottomOffsetY,
				ExtraTopOffsetY = ExtraTopOffsetY,
				ExtraBottomOffsetY = ExtraBottomOffsetY,
				SameLayerExtraTopOffsetY = SameLayerExtraTopOffsetY,
				SameLayerExtraBottomOffsetY = SameLayerExtraBottomOffsetY,
				StirrupTagOffsetX = StirrupTagOffsetX,
				StirrupTagOffsetY = StirrupTagOffsetY,
				SelectedBreakLineTypeName = SelectedBreakLineType?.DisplayName,
				BreakLineOffsetMM = BreakLineOffsetMM,
				SelectedSpotElevationTypeName = SelectedSpotElevationType?.DisplayName,
				SpotElevationOffsetXMM = SpotElevationOffsetXMM,
				IsCreateRebarEndSymbol = IsCreateRebarEndSymbol,
				SelectedRebarEndLineStyleName = SelectedRebarEndLineStyle?.DisplayName,
				RebarEndLineLengthMM = RebarEndLineLengthMM,
				SelectedSectionTypeName = SelectedSectionType?.DisplayName,
				IsCompareGeometry = IsCompareGeometry,
				IsCompareMainRebar = IsCompareMainRebar,
				IsCompareExtraRebar = IsCompareExtraRebar,
				IsCompareStirrup = IsCompareStirrup,
				IsCompareRebarNumber = IsCompareRebarNumber,
				IsForceAllSections = IsForceAllSections,
				SectionRatio1 = SectionRatio1,
				SectionRatio2 = SectionRatio2,
				SectionRatio3 = SectionRatio3,
				IsMcnUseColumnSpan = IsMcnUseColumnSpan,
				IsMcnUseFoundationSpan = IsMcnUseFoundationSpan,
				UseSectionDistanceMode = UseSectionDistanceMode,
				SectionDistanceLeftMM = SectionDistanceLeftMM,
				SectionDistanceRightMM = SectionDistanceRightMM,
				SectionCropOffsetTop = SectionCropOffsetTop,
				SectionCropOffsetBottom = SectionCropOffsetBottom,
				SectionCropOffsetSide = SectionCropOffsetSide,
				SectionFarClipOffset = SectionFarClipOffset,
				IsPlaceOnSheet = IsPlaceOnSheet,
				IsAutoDetectSheet = IsAutoDetectSheet,
				SelectedSheetName = SelectedSheet?.DisplayName,
				SelectedViewportTypeName = SelectedViewportType?.DisplayName,
				SelectedMcdViewportTypeName = SelectedMcdViewportType?.DisplayName,
				ViewportLabelOffsetMM = ViewportLabelOffsetMM,
				SelectedMcdViewTypeName = SelectedMcdViewType?.DisplayName
			};
			MFUkI7PePMNDEcju9o35 selectedMcdViewTemplate = SelectedMcdViewTemplate;
			object obj;
			if (selectedMcdViewTemplate == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedMcdViewTemplate.DisplayName;
				if (obj != null)
				{
					goto IL_037c;
				}
			}
			obj = "<None>";
			goto IL_037c;
			IL_0399:
			object obj2;
			autoDimRebarMcdSettings.SelectedMcnViewTemplateName = (string)obj2;
			autoDimRebarMcdSettings.McdNamingRule = (string.IsNullOrWhiteSpace(McdNamingRule) ? "CHI TIẾT DẦM {Mark}" : McdNamingRule);
			autoDimRebarMcdSettings.IsCreateMcnWithTag = IsCreateMcnWithTag;
			autoDimRebarMcdSettings.SelectedMcnDimensionTypeName = McnConfig?.SelectedDimensionType?.DisplayName;
			autoDimRebarMcdSettings.SelectedMcnTagTypeName = McnConfig?.SelectedTagType?.DisplayName;
			autoDimRebarMcdSettings.SelectedSingleRebarTagTypeName = McnConfig?.SelectedSingleRebarTagType?.DisplayName;
			autoDimRebarMcdSettings.SelectedMcnStirrupTagTypeName = McnConfig?.SelectedStirrupTagType?.DisplayName;
			autoDimRebarMcdSettings.SelectedLeftStirrupTagTypeName = McnConfig?.SelectedLeftStirrupTagType?.DisplayName;
			autoDimRebarMcdSettings.SelectedMultiRebarTagTypeName = McnConfig?.SelectedMultiRebarTagType?.DisplayName;
			autoDimRebarMcdSettings.SelectedMcnBreakLineTypeName = McnConfig?.SelectedBreakLineType?.DisplayName;
			autoDimRebarMcdSettings.SelectedMcnSpotElevationTypeName = McnConfig?.SelectedSpotElevationType?.DisplayName;
			autoDimRebarMcdSettings.McnBreakLineOffsetMM = McnConfig?.BreakLineOffsetMM ?? 50.0;
			autoDimRebarMcdSettings.IsCreateMcnDim = McnConfig?.IsCreateDim ?? true;
			autoDimRebarMcdSettings.IsCreateMcnMainTag = McnConfig?.IsCreateMainTag ?? true;
			autoDimRebarMcdSettings.IsCreateMcnStirrupTag = McnConfig?.IsCreateStirrupTag ?? true;
			autoDimRebarMcdSettings.IsCreateMcnSideTag = McnConfig?.IsCreateSideTag ?? true;
			autoDimRebarMcdSettings.IsCreateMcnSpotElevation = McnConfig?.IsCreateSpotElevation ?? true;
			autoDimRebarMcdSettings.IsCreateMcnBreakLine = McnConfig?.IsCreateBreakLine ?? true;
			autoDimRebarMcdSettings.McnDimOffsetYMM = McnDimOffsetYMM;
			autoDimRebarMcdSettings.McnMainTagOffsetXMM = McnMainTagOffsetXMM;
			autoDimRebarMcdSettings.McnStirrupTagOffsetXMM = McnStirrupTagOffsetXMM;
			autoDimRebarMcdSettings.McnSideTagOffsetYMM = McnSideTagOffsetYMM;
			autoDimRebarMcdSettings.McnSpotElevOffsetXMM = McnSpotElevOffsetXMM;
			autoDimRebarMcdSettings.McnSpotElevOffsetYMM = McnSpotElevOffsetYMM;
			autoDimRebarMcdSettings.McnBreakLineOffsetXMM = McnBreakLineOffsetXMM;
			autoDimRebarMcdSettings.McnBreakLineOffsetYMM = McnBreakLineOffsetYMM;
			autoDimRebarMcdSettings.IsShowSupportSelection = IsShowSupportSelection;
			autoDimRebarMcdSettings.IsSupportColumn = IsSupportColumn;
			autoDimRebarMcdSettings.IsSupportFoundation = IsSupportFoundation;
			autoDimRebarMcdSettings.IsSupportBeam = IsSupportBeam;
			autoDimRebarMcdSettings.IsPriorityFoundationSupport = IsPriorityFoundationSupport;
			autoDimRebarMcdSettings.SelectedMcnConfigName = SelectedConfigName;
			autoDimRebarMcdSettings.TagOffsetMM = McnConfig?.TagOffsetMM ?? TagOffsetMM;
			autoDimRebarMcdSettings.TagHeightMM = McnConfig?.TagHeightMM ?? TagHeightMM;
			autoDimRebarMcdSettings.TagPaddingMM = McnConfig?.TagPaddingMM ?? TagPaddingMM;
			autoDimRebarMcdSettings.MaxDeviationMM = McnConfig?.MaxDeviationMM ?? MaxDeviationMM;
			autoDimRebarMcdSettings.RebarOffsetFactor = McnConfig?.RebarOffsetFactor ?? RebarOffsetFactor;
			autoDimRebarMcdSettings.OuterTagGapMM = McnConfig?.OuterTagGapMM ?? OuterTagGapMM;
			autoDimRebarMcdSettings.DimTagOffsetMM = McnConfig?.DimTagOffsetMM ?? DimTagOffsetMM;
			autoDimRebarMcdSettings.OuterTagSpacingMM = McnConfig?.OuterTagSpacingMM ?? OuterTagSpacingMM;
			ObservableCollection<SelectableFamilyItem> foundationTypes = FoundationTypes;
			object obj3;
			if (foundationTypes != null)
			{
				obj3 = (from x in foundationTypes
					where x.IsSelected
					select x.Name).ToList();
				if (obj3 != null)
				{
					goto IL_071d;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = new List<string>();
			goto IL_071d;
			IL_071d:
			autoDimRebarMcdSettings.SelectedFoundationTypes = (List<string>)obj3;
			if (string.IsNullOrEmpty(SelectedConfigName))
			{
				SelectedConfigName = "Default";
			}
			string path = pfDUuFmPn0N(SelectedConfigName);
			autoDimRebarMcdSettings.Save(path);
			if (!SavedConfigs.Contains(SelectedConfigName))
			{
				x9PUuYpXnPg();
			}
			lFHUugGi3uG($"✓ Đã cập nhật cấu hình '{SelectedConfigName}' ({DateTime.Now:HH:mm:ss})", StatusLevel.Success);
			if (object_2 != null)
			{
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_SavedConfig, SelectedConfigName));
			}
			return;
			IL_037c:
			autoDimRebarMcdSettings.SelectedMcdViewTemplateName = (string)obj;
			MFUkI7PePMNDEcju9o35 selectedMcnViewTemplate = SelectedMcnViewTemplate;
			if (selectedMcnViewTemplate != null)
			{
				obj2 = selectedMcnViewTemplate.DisplayName;
				if (obj2 != null)
				{
					goto IL_0399;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "<None>";
			goto IL_0399;
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Error", Strings.Common_Msg_ErrorSaveConfig + ex.Message);
		}
	}

	private void SGcU1LxSKSn(object object_2)
	{
		bpVU1UxQ6S2(null);
		IP1U1XV82G1.Request = RequestId.Execute;
		bI3U103W8qt.Raise();
	}

	private void zH2U1C3QKwH(object object_2)
	{
		try
		{
			string text = null;
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			if (!string.IsNullOrEmpty(executingAssembly.Location))
			{
				text = Path.GetDirectoryName(executingAssembly.Location);
			}
			if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(executingAssembly.CodeBase))
			{
				text = Path.GetDirectoryName(Uri.UnescapeDataString(new UriBuilder(executingAssembly.CodeBase).Path));
			}
			if (string.IsNullOrEmpty(text))
			{
				Autodesk.Revit.UI.TaskDialog.Show("Error", Strings.Common_Msg_CannotDetermineToolDir);
				return;
			}
			string[] array = new string[2] { "AutoDimTagRebarDamMcd_UserGuide.pdf", "AutoDimTagRebarDamMcd_UserGuide.md" };
			string text2 = null;
			string path = Path.Combine("Features", "Annotation", "Dimension", "Beam", "AutoDimTagRebarDamMcd", "Resources");
			string text3 = Path.Combine(text, path);
			string text4 = Path.Combine(text, "Resources");
			string text5 = text;
			string[] array2 = array;
			foreach (string path2 in array2)
			{
				string text6 = Path.Combine(text3, path2);
				if (!File.Exists(text6))
				{
					string text7 = Path.Combine(text4, path2);
					if (!File.Exists(text7))
					{
						string text8 = Path.Combine(text5, path2);
						if (File.Exists(text8))
						{
							text2 = text8;
							break;
						}
						continue;
					}
					text2 = text7;
					break;
				}
				text2 = text6;
				break;
			}
			if (string.IsNullOrEmpty(text2))
			{
				Autodesk.Revit.UI.TaskDialog.Show("Help", $"Không tìm thấy file hướng dẫn (.pdf hoặc .md).\nĐã tìm trong:\n{text3}\n{text4}\n{text5}");
			}
			else
			{
				Process.Start(new ProcessStartInfo(text2)
				{
					UseShellExecute = true
				});
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Error", Strings.Common_Msg_ErrorOpenGuide + ex.Message);
		}
	}

	public void zQmU1iu4H2a()
	{
		try
		{
			Autodesk.Revit.DB.View activeView = R4xU1RHNj59.ActiveView;
			List<SupportAnchorPoint> first = (IsSupportColumn ? BeamSupportDetector.kmXUqNUD8IB(R4xU1RHNj59, activeView, SelectedBeams) : new List<SupportAnchorPoint>());
			List<SupportAnchorPoint> second = ((!IsSupportBeam) ? new List<SupportAnchorPoint>() : BeamSupportDetector.BrRUqyxOtpT(R4xU1RHNj59, activeView, SelectedBeams));
			List<ElementId> list_ = FoundationTypes?.Where((SelectableFamilyItem x) => x.IsSelected).Select((SelectableFamilyItem x) => x.FamilyId).ToList();
			List<SupportAnchorPoint> list = Enumerable.Concat(second: IsSupportFoundation ? BeamSupportDetector.v4iUqccU378(R4xU1RHNj59, activeView, SelectedBeams, null, list_) : new List<SupportAnchorPoint>(), first: first.Concat(second)).ToList();
			if (SelectedBeams != null && SelectedBeams.Any())
			{
				BoundingBoxXYZ boundingBoxXYZ = BeamSupportDetector.tt6UqJ1sEAZ(SelectedBeams, activeView);
				if (boundingBoxXYZ != null)
				{
					double AA8Pln8MJt7 = boundingBoxXYZ.Min.X;
					double d7ZPlshfOBN = boundingBoxXYZ.Max.X;
					if (!list.Any((SupportAnchorPoint a) => Math.Abs(a.U - AA8Pln8MJt7) < 0.3))
					{
						list.Add(new SupportAnchorPoint
						{
							U = AA8Pln8MJt7,
							Reference = null,
							fOJUq99JWaB = BeamSupportDetector.E12Uq0tT4pA(activeView, new XYZ(AA8Pln8MJt7, 0.0, 0.0)),
							IsSupport = false
						});
					}
					if (!list.Any((SupportAnchorPoint a) => Math.Abs(a.U - d7ZPlshfOBN) < 0.3))
					{
						list.Add(new SupportAnchorPoint
						{
							U = d7ZPlshfOBN,
							Reference = null,
							fOJUq99JWaB = BeamSupportDetector.E12Uq0tT4pA(activeView, new XYZ(d7ZPlshfOBN, 0.0, 0.0)),
							IsSupport = false
						});
					}
				}
			}
			FilteredAnchors = list.OrderBy((SupportAnchorPoint a) => a.U).ToList();
			emXU1luS2ro(FilteredAnchors);
		}
		catch (Exception ex)
		{
			LrIUuKpDQ1a("AutoDetectInitialSupports error: " + ex.Message);
		}
	}

	private void J2EU1eFIEpT(object object_2)
	{
		try
		{
			Autodesk.Revit.DB.View activeView = R4xU1RHNj59.ActiveView;
			List<SupportAnchorPoint> first = (IsSupportColumn ? BeamSupportDetector.kmXUqNUD8IB(R4xU1RHNj59, activeView, SelectedBeams) : new List<SupportAnchorPoint>());
			List<SupportAnchorPoint> second = ((!IsSupportBeam) ? new List<SupportAnchorPoint>() : BeamSupportDetector.BrRUqyxOtpT(R4xU1RHNj59, activeView, SelectedBeams));
			List<ElementId> list_ = FoundationTypes?.Where((SelectableFamilyItem x) => x.IsSelected).Select((SelectableFamilyItem x) => x.FamilyId).ToList();
			List<SupportAnchorPoint> second2 = ((!IsSupportFoundation) ? new List<SupportAnchorPoint>() : BeamSupportDetector.v4iUqccU378(R4xU1RHNj59, activeView, SelectedBeams, null, list_));
			List<ElementId> list = (from a in first.Concat(second).Concat(second2)
				where a.IsSupport && a.zwYUqxkfXqh != null
				select a.zwYUqxkfXqh).Distinct().ToList();
			if (list.Count != 0)
			{
				List<ElementId> list2 = new List<ElementId>();
				List<ElementId> list3 = new List<ElementId>();
				List<ElementId> list4 = new List<ElementId>();
				foreach (ElementId item in list)
				{
					Element element = R4xU1RHNj59.GetElement(item);
					if (element == null)
					{
						continue;
					}
					Category category = element.Category;
					if (category != null)
					{
						if (category.BuiltInCategory == BuiltInCategory.OST_StructuralColumns || category.BuiltInCategory == BuiltInCategory.OST_Columns)
						{
							list2.Add(item);
						}
						else if (category.BuiltInCategory != BuiltInCategory.OST_StructuralFoundation)
						{
							list3.Add(item);
						}
						else
						{
							list4.Add(item);
						}
					}
				}
				PcGU1P9vamF.Selection.SetElementIds(list);
				FilterSupportStatus = $"Da tim {list.Count} goi. Chon goi muon giu (Finish/Esc de dung tat ca)...";
				List<SupportAnchorPoint> source = first.Concat(second).Concat(second2).ToList();
				try
				{
					HideAction?.Invoke();
					yOuOcaPeDUCcBqsjB650 selectionFilter = new yOuOcaPeDUCcBqsjB650();
					IList<Reference> list5 = PcGU1P9vamF.Selection.PickObjects(ObjectType.Element, selectionFilter, "Chon cac goi muon GIU (cot/dam/mong). Nhan Finish khi xong, Esc de dung tat ca.");
					SelectedSupportIds.Clear();
					foreach (Reference item2 in list5)
					{
						SelectedSupportIds.Add(item2.ElementId);
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					SelectedSupportIds.Clear();
				}
				finally
				{
					ShowAction?.Invoke();
				}
				if (SelectedSupportIds.Count <= 0)
				{
					FilteredAnchors = source.OrderBy((SupportAnchorPoint a) => a.U).ToList();
					FilterSupportStatus = $"Su dung tat ca {list.Count} goi (Cot:{list2.Count} Dam:{list3.Count} Mong:{list4.Count}).";
					PcGU1P9vamF.Selection.SetElementIds(new List<ElementId>());
				}
				else
				{
					LrIUuKpDQ1a("=== FILTER SUPPORTS: COMPUTING FILTERED ANCHORS ===");
					LrIUuKpDQ1a($"SelectedSupportIds.Count = {SelectedSupportIds.Count}");
					List<SupportAnchorPoint> list6 = new List<SupportAnchorPoint>();
					foreach (ElementId selectedSupportId in SelectedSupportIds)
					{
						Element element2 = R4xU1RHNj59.GetElement(selectedSupportId);
						if (element2 != null)
						{
							BoundingBoxXYZ boundingBoxXYZ = element2.get_BoundingBox((Autodesk.Revit.DB.View)null);
							if (boundingBoxXYZ != null)
							{
								XYZ min = boundingBoxXYZ.Min;
								XYZ max = boundingBoxXYZ.Max;
								double val = BeamSupportDetector.BKEUqX76Twd(activeView, new XYZ(min.X, min.Y, (min.Z + max.Z) / 2.0));
								double val2 = BeamSupportDetector.BKEUqX76Twd(activeView, new XYZ(max.X, max.Y, (min.Z + max.Z) / 2.0));
								double num = Math.Min(val, val2);
								double num2 = Math.Max(val, val2);
								list6.Add(new SupportAnchorPoint
								{
									U = num,
									IsSupport = true,
									zwYUqxkfXqh = selectedSupportId,
									fOJUq99JWaB = new XYZ(num, 0.0, 0.0)
								});
								list6.Add(new SupportAnchorPoint
								{
									U = num2,
									IsSupport = true,
									zwYUqxkfXqh = selectedSupportId,
									fOJUq99JWaB = new XYZ(num2, 0.0, 0.0)
								});
								LrIUuKpDQ1a($"  E{selectedSupportId.Value}: viewU=[{num:F2},{num2:F2}]");
							}
						}
					}
					List<SupportAnchorPoint> list7 = source.Where((SupportAnchorPoint a) => !a.IsSupport).ToList();
					if (list7.Count > 0)
					{
						double kStPlUguftV = list7.Min((SupportAnchorPoint a) => a.U);
						double N0oPlLbh063 = list7.Max((SupportAnchorPoint a) => a.U);
						list6.AddRange(list7.Where((SupportAnchorPoint a) => !(Math.Abs(a.U - kStPlUguftV) >= 0.1) || Math.Abs(a.U - N0oPlLbh063) < 0.1));
					}
					FilteredAnchors = list6.OrderBy((SupportAnchorPoint a) => a.U).ToList();
					FilterSupportStatus = $"Da chon {SelectedSupportIds.Count}/{list.Count} goi. ({FilteredAnchors.Count} anchors)";
					PcGU1P9vamF.Selection.SetElementIds(SelectedSupportIds.ToList());
				}
				emXU1luS2ro(FilteredAnchors);
				GPFUuE5QDXr();
			}
			else
			{
				FilterSupportStatus = "Không tìm thấy gối nào.";
			}
		}
		catch (Exception ex2)
		{
			FilterSupportStatus = string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message);
		}
	}

	private void emXU1luS2ro(List<SupportAnchorPoint> list_3)
	{
		if (list_3 == null || list_3.Count == 0)
		{
			return;
		}
		List<NjMnBWPebLWkkkbOAVKh> list = new List<NjMnBWPebLWkkkbOAVKh>();
		List<NjMnBWPebLWkkkbOAVKh> list2 = new List<NjMnBWPebLWkkkbOAVKh>();
		foreach (IGrouping<ElementId, SupportAnchorPoint> item in from a in list_3.Where((SupportAnchorPoint a) => a.IsSupport && a.zwYUqxkfXqh != null).ToList()
			group a by a.zwYUqxkfXqh)
		{
			List<double> source = item.Select((SupportAnchorPoint a) => a.U).ToList();
			double num = source.Min();
			double num2 = source.Max();
			double double_ = (num + num2) / 2.0;
			double num3 = Math.Abs(num2 - num) * 304.8;
			if (!(num3 < 10.0))
			{
				list2.Add(new NjMnBWPebLWkkkbOAVKh(ManualGeometryType.Support, num3, double_, num, num2)
				{
					HostId = item.Key
				});
			}
		}
		list2 = list2.OrderBy((NjMnBWPebLWkkkbOAVKh s) => s.CenterU).ToList();
		double num4 = list_3.Min((SupportAnchorPoint a) => a.U);
		double num5 = list_3.Max((SupportAnchorPoint a) => a.U);
		double num6 = num4;
		foreach (NjMnBWPebLWkkkbOAVKh item2 in list2)
		{
			if (!(item2.StartU - num6 <= 0.05))
			{
				double num7 = num6;
				double startU = item2.StartU;
				double double_2 = (num7 + startU) / 2.0;
				double double_3 = (startU - num7) * 304.8;
				list.Add(new NjMnBWPebLWkkkbOAVKh(ManualGeometryType.Span, double_3, double_2, num7, startU));
			}
			list.Add(item2);
			num6 = item2.EndU;
		}
		if (!(num5 - num6 <= 0.05))
		{
			double num8 = num6;
			double num9 = num5;
			double double_4 = (num8 + num9) / 2.0;
			double double_5 = (num9 - num8) * 304.8;
			list.Add(new NjMnBWPebLWkkkbOAVKh(ManualGeometryType.Span, double_5, double_4, num8, num9));
		}
		ManualItems.Clear();
		foreach (NjMnBWPebLWkkkbOAVKh item3 in list)
		{
			ManualItems.Add(item3);
		}
		IsUseManualGeometry = true;
	}

	private void VjlU1MCa3o0(object object_2)
	{
		IP1U1XV82G1.Request = RequestId.PickSupport;
		bI3U103W8qt.Raise();
	}

	private void JW3U19WAvl1(object object_2)
	{
		IP1U1XV82G1.Request = RequestId.PickSpan;
		bI3U103W8qt.Raise();
	}

	private void aOVU1x2vOsf(object object_2)
	{
		IP1U1XV82G1.Request = RequestId.PickSequential;
		bI3U103W8qt.Raise();
	}

	private void sx3U1mvt21F(object object_2)
	{
		IP1U1XV82G1.Request = RequestId.PickBeams;
		bI3U103W8qt.Raise();
	}

	private void uwHU1j9eoUW(ManualGeometryType manualGeometryType_0, string string_7)
	{
		try
		{
			Window window = System.Windows.Application.Current.Windows.OfType<Window>().FirstOrDefault((Window w) =>
			{
				if (!w.IsActive)
				{
					string title = w.Title;
					if (title == null || !title.Contains("AutoDim"))
					{
						return w.Title?.Contains("Mcd") ?? false;
					}
				}
				return true;
			});
			window?.Hide();
			XYZ xyz_ = PcGU1P9vamF.Selection.PickPoint("Pick điểm BẮT ĐẦU " + string_7);
			XYZ xyz_2 = PcGU1P9vamF.Selection.PickPoint("Pick điểm KẾT THÚC " + string_7);
			Autodesk.Revit.DB.View activeView = R4xU1RHNj59.ActiveView;
			double num = BeamSupportDetector.BKEUqX76Twd(activeView, xyz_);
			double num2 = BeamSupportDetector.BKEUqX76Twd(activeView, xyz_2);
			double double_ = Math.Abs(num - num2) * 304.8;
			double double_2 = (num + num2) / 2.0;
			NjMnBWPebLWkkkbOAVKh item = new NjMnBWPebLWkkkbOAVKh(manualGeometryType_0, double_, double_2, Math.Min(num, num2), Math.Max(num, num2));
			ManualItems.Add(item);
			ObnU13LF9Ck();
			window?.Show();
			GPFUuE5QDXr();
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			System.Windows.Application.Current.Windows.OfType<Window>().FirstOrDefault((Window w) =>
			{
				if (!w.IsActive)
				{
					string title = w.Title;
					if (title == null || !title.Contains("AutoDim"))
					{
						return w.Title?.Contains("Mcd") ?? false;
					}
				}
				return true;
			})?.Show();
			GPFUuE5QDXr();
		}
		catch (Exception ex2)
		{
			System.Windows.Application.Current.Windows.OfType<Window>().FirstOrDefault((Window w) =>
			{
				if (!w.IsActive)
				{
					string title = w.Title;
					if (title == null || !title.Contains("AutoDim"))
					{
						return w.Title?.Contains("Mcd") ?? false;
					}
				}
				return true;
			})?.Show();
			Autodesk.Revit.UI.TaskDialog.Show("Error", Strings.Common_Msg_ErrorPick + ex2.Message);
		}
	}

	private void xW4U1NppM1i(object object_2)
	{
		if (!(object_2 is NjMnBWPebLWkkkbOAVKh njMnBWPebLWkkkbOAVKh))
		{
			return;
		}
		double num = (ManualItems.Any() ? ManualItems.Min((NjMnBWPebLWkkkbOAVKh x) => x.StartU) : 0.0);
		double num2 = ((!ManualItems.Any()) ? 0.0 : ManualItems.Max((NjMnBWPebLWkkkbOAVKh x) => x.EndU));
		ManualItems.Remove(njMnBWPebLWkkkbOAVKh);
		if (ManualItems.Any())
		{
			double num3 = ManualItems.Min((NjMnBWPebLWkkkbOAVKh x) => x.StartU);
			double num4 = ManualItems.Max((NjMnBWPebLWkkkbOAVKh x) => x.EndU);
			if (!(Math.Abs(njMnBWPebLWkkkbOAVKh.StartU - num) >= 0.01))
			{
				num = num3;
			}
			if (!(Math.Abs(njMnBWPebLWkkkbOAVKh.EndU - num2) >= 0.01))
			{
				num2 = num4;
			}
			Vf3U1c8ZfGk(num, num2);
		}
	}

	private void Vf3U1c8ZfGk(double double_47, double double_48)
	{
		List<NjMnBWPebLWkkkbOAVKh> list = (from x in ManualItems
			where x.Type == ManualGeometryType.Support
			orderby x.CenterU
			select x).ToList();
		List<NjMnBWPebLWkkkbOAVKh> list2 = new List<NjMnBWPebLWkkkbOAVKh>();
		double num = double_47;
		foreach (NjMnBWPebLWkkkbOAVKh item in list)
		{
			if (!(item.StartU - num <= 0.05))
			{
				double num2 = num;
				double startU = item.StartU;
				double double_49 = (num2 + startU) / 2.0;
				double double_50 = (startU - num2) * 304.8;
				list2.Add(new NjMnBWPebLWkkkbOAVKh(ManualGeometryType.Span, double_50, double_49, num2, startU));
			}
			list2.Add(item);
			num = item.EndU;
		}
		if (!(double_48 - num <= 0.05))
		{
			double num3 = num;
			double double_51 = (num3 + double_48) / 2.0;
			double double_52 = (double_48 - num3) * 304.8;
			list2.Add(new NjMnBWPebLWkkkbOAVKh(ManualGeometryType.Span, double_52, double_51, num3, double_48));
		}
		ManualItems.Clear();
		foreach (NjMnBWPebLWkkkbOAVKh item2 in list2)
		{
			ManualItems.Add(item2);
		}
	}

	private void T3WU1T8OE39(object object_2)
	{
		ManualItems.Clear();
	}

	private void ObnU13LF9Ck()
	{
		List<NjMnBWPebLWkkkbOAVKh> list = ManualItems.OrderBy((NjMnBWPebLWkkkbOAVKh x) => x.CenterU).ToList();
		ManualItems.Clear();
		foreach (NjMnBWPebLWkkkbOAVKh item in list)
		{
			ManualItems.Add(item);
		}
	}

	internal static bool rRwJvWwhKbOTUgOQYL8X()
	{
		return beTY0JwhaE4wKCHdDuOP == null;
	}
}
