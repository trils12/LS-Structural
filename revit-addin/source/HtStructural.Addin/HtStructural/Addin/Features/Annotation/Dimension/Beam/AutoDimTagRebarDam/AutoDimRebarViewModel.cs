using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDam;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class AutoDimRebarViewModel : ObservableObject
{
	public class ConfigData
	{
		internal static object zAl9sB0ebqNUK0SkLBKA;

		public int ViewScale { get; set; }

		public bool IsCreateDim { get; set; } = true;

		public bool IsCreateMainTag { get; set; } = true;

		public bool IsCreateStirrupTag { get; set; } = true;

		public bool IsCreateSideTag { get; set; } = true;

		public bool IsCreateBreakLine { get; set; } = true;

		public bool IsCreateSpotElevation { get; set; } = true;

		public double? DimOffsetXMM { get; set; }

		public double? DimOffsetYMM { get; set; }

		public double? TagOffsetMM { get; set; }

		public double? StirrupTagOffsetMM { get; set; }

		public bool IsStirrupTagLeft { get; set; }

		public double? StirrupTagShoulderLengthMM { get; set; }

		public double? StirrupTagOffsetYMM { get; set; }

		public double? CrosstieTagOffsetYMM { get; set; }

		public double? VerticalCrosstieTagOffsetYMM { get; set; }

		public double? MraOffsetYMM { get; set; }

		public double? MraInsideOffsetYMM { get; set; }

		public double? SideRebarOffsetYMM { get; set; }

		public double? StrengtheningTagOffsetYMM { get; set; }

		public double? BreakLineOffsetMM { get; set; }

		public double? SpotElevationOffsetXMM { get; set; }

		public string SelectedDimensionTypeName { get; set; }

		public string SelectedTagTypeName { get; set; }

		public string SelectedStirrupTagTypeName { get; set; }

		public string SelectedLeftStirrupTagTypeName { get; set; }

		public string SelectedSameLayerTagTypeName { get; set; }

		public string SelectedMultiRebarTagTypeName { get; set; }

		public string SelectedBreakLineTypeName { get; set; }

		public string SelectedSpotElevationTypeName { get; set; }

		internal static bool rKq58A0evfhJBH0AmKl4()
		{
			return zAl9sB0ebqNUK0SkLBKA == null;
		}
	}

	public class GlobalConfig
	{
		internal static object uv2vP40eGrm9jdOTqDjg;

		public string ConfigFolderPath { get; set; }

		internal static bool d2oqIP0eh9p1Y0or6FkD()
		{
			return uv2vP40eGrm9jdOTqDjg == null;
		}
	}

	private readonly AutoDimRebarService cSfUoqe4nWf;

	private UIDocument ukSUogPvcre;

	private Document Cp1UoaID7Uu;

	private AutoDimRebarHandler QfNUoKEuoFW;

	private ExternalEvent BCFUoEsHUCd;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<MultiReferenceAnnotationType>> hKpUo4vSnP4;

	private ElementDisplayItem<MultiReferenceAnnotationType> qS0UooZe2Qv;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> AgIUokUm4qJ;

	private ElementDisplayItem<FamilySymbol> j9cUoAQjVNY;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<SpotDimensionType>> d6VUoFZJvbb;

	private ElementDisplayItem<SpotDimensionType> e8aUoYFxV2q;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<DimensionType>> v7YUodoSmMQ;

	private ElementDisplayItem<DimensionType> vnVUop6QWR5;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> nrOUotq8SRI;

	private ElementDisplayItem<FamilySymbol> skOUozhLYOd;

	private ElementDisplayItem<FamilySymbol> x50UkVpAnEk;

	private ElementDisplayItem<FamilySymbol> KfnUknWf7UT;

	private ElementDisplayItem<FamilySymbol> hEDUksPgv37;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ViewSheet>> qttUkHfTigL;

	private ElementDisplayItem<ViewSheet> mwQUkU35cGV;

	private int R5nUkLQD2Wm = 25;

	private double grNUkCpHYYV = 300.0;

	private double OyEUkiVxGoP = 200.0;

	private double ikgUkeaEy9b = 250.0;

	private double qpWUklPpmn5;

	private double ldqUkMgWLWu = 250.0;

	private double V5MUk9b8xxj = -150.0;

	private double OxoUkxOjs32 = 40.0;

	private double NMIUkmu1Uyh = 200.0;

	private double JcVUkj2IIru = 320.0;

	private bool c7GUkNdqswi = true;

	private double qveUkcSRPsg = 120.0;

	private double n7KUkTODuot = 15.0;

	private double CtVUk3e5Gwt = 15.0;

	private double j1XUkZMOSdk = 150.0;

	private double EUAUkPCNV77 = 50.0;

	private double IXGUkR8fIDo = -250.0;

	private bool vlIUkJBtii0 = true;

	private bool vDFUkDcBFrq = true;

	private bool vv0UkbpMCgv = true;

	private bool WAlUkvx5mmi = true;

	private bool X1nUkBejNvv = true;

	private bool EUlUkGErvBE = true;

	[CompilerGenerated]
	private ObservableCollection<string> RV6UkhMPp47 = new ObservableCollection<string>();

	private string bn4Ukwd125G;

	private string kQIUkQ0tfP1;

	private string oXBUk6rIeBS;

	[CompilerGenerated]
	private ICommand KKvUkrrFDwl;

	[CompilerGenerated]
	private readonly ICommand hfTUkXFPCQF;

	[CompilerGenerated]
	private readonly ICommand QfHUk00MRfc;

	[CompilerGenerated]
	private readonly ICommand u1mUk2rhWM0;

	[CompilerGenerated]
	private readonly ICommand HEUUkfv52HJ;

	[CompilerGenerated]
	private ICommand Hk3UkIRw04j;

	[CompilerGenerated]
	private ICommand McCUkyxJIqd;

	[CompilerGenerated]
	private ICommand KWrUkS0bT71;

	[CompilerGenerated]
	private ICommand LZWUkWGGDRg;

	[CompilerGenerated]
	private ICommand fyMUk8uvHmf;

	[CompilerGenerated]
	private ICommand CE7Uk5xkhK4;

	[CompilerGenerated]
	private Action WTIUkui8kHr;

	internal static object aBEhKswQXrVCjW8rM4ip;

	public ObservableCollection<ElementDisplayItem<MultiReferenceAnnotationType>> MultiRebarTagTypes
	{
		[CompilerGenerated]
		get
		{
			return hKpUo4vSnP4;
		}
		[CompilerGenerated]
		set
		{
			hKpUo4vSnP4 = value;
		}
	}

	public ElementDisplayItem<MultiReferenceAnnotationType> SelectedMultiRebarTagType
	{
		get
		{
			return qS0UooZe2Qv;
		}
		set
		{
			qS0UooZe2Qv = value;
			OnPropertyChanged("SelectedMultiRebarTagType");
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> BreakLineTypes
	{
		[CompilerGenerated]
		get
		{
			return AgIUokUm4qJ;
		}
		[CompilerGenerated]
		set
		{
			AgIUokUm4qJ = value;
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedBreakLineType
	{
		get
		{
			return j9cUoAQjVNY;
		}
		set
		{
			j9cUoAQjVNY = value;
			OnPropertyChanged("SelectedBreakLineType");
		}
	}

	public ObservableCollection<ElementDisplayItem<SpotDimensionType>> SpotElevationTypes
	{
		[CompilerGenerated]
		get
		{
			return d6VUoFZJvbb;
		}
		[CompilerGenerated]
		set
		{
			d6VUoFZJvbb = value;
		}
	}

	public ElementDisplayItem<SpotDimensionType> SelectedSpotElevationType
	{
		get
		{
			return e8aUoYFxV2q;
		}
		set
		{
			e8aUoYFxV2q = value;
			OnPropertyChanged("SelectedSpotElevationType");
		}
	}

	public ObservableCollection<ElementDisplayItem<DimensionType>> DimensionTypes
	{
		[CompilerGenerated]
		get
		{
			return v7YUodoSmMQ;
		}
		[CompilerGenerated]
		set
		{
			v7YUodoSmMQ = value;
		}
	}

	public ElementDisplayItem<DimensionType> SelectedDimensionType
	{
		get
		{
			return vnVUop6QWR5;
		}
		set
		{
			vnVUop6QWR5 = value;
			OnPropertyChanged("SelectedDimensionType");
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> TagTypes
	{
		[CompilerGenerated]
		get
		{
			return nrOUotq8SRI;
		}
		[CompilerGenerated]
		set
		{
			nrOUotq8SRI = value;
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedTagType
	{
		get
		{
			return skOUozhLYOd;
		}
		set
		{
			skOUozhLYOd = value;
			OnPropertyChanged("SelectedTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedStirrupTagType
	{
		get
		{
			return x50UkVpAnEk;
		}
		set
		{
			x50UkVpAnEk = value;
			OnPropertyChanged("SelectedStirrupTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedLeftStirrupTagType
	{
		get
		{
			return KfnUknWf7UT;
		}
		set
		{
			KfnUknWf7UT = value;
			OnPropertyChanged("SelectedLeftStirrupTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedSameLayerTagType
	{
		get
		{
			return hEDUksPgv37;
		}
		set
		{
			hEDUksPgv37 = value;
			OnPropertyChanged("SelectedSameLayerTagType");
		}
	}

	public ObservableCollection<ElementDisplayItem<ViewSheet>> Sheets
	{
		[CompilerGenerated]
		get
		{
			return qttUkHfTigL;
		}
		[CompilerGenerated]
		set
		{
			qttUkHfTigL = value;
		}
	}

	public ElementDisplayItem<ViewSheet> SelectedSheet
	{
		get
		{
			return mwQUkU35cGV;
		}
		set
		{
			mwQUkU35cGV = value;
			OnPropertyChanged("SelectedSheet");
		}
	}

	public int ViewScale
	{
		get
		{
			return R5nUkLQD2Wm;
		}
		set
		{
			R5nUkLQD2Wm = value;
			OnPropertyChanged("ViewScale");
		}
	}

	public double DimOffsetXMM
	{
		get
		{
			return grNUkCpHYYV;
		}
		set
		{
			grNUkCpHYYV = value;
			OnPropertyChanged("DimOffsetXMM");
		}
	}

	public double DimOffsetYMM
	{
		get
		{
			return OyEUkiVxGoP;
		}
		set
		{
			OyEUkiVxGoP = value;
			OnPropertyChanged("DimOffsetYMM");
		}
	}

	public double TagOffsetMM
	{
		get
		{
			return ikgUkeaEy9b;
		}
		set
		{
			ikgUkeaEy9b = value;
			OnPropertyChanged("TagOffsetMM");
		}
	}

	public double MainTagOffsetXMM
	{
		get
		{
			return qpWUklPpmn5;
		}
		set
		{
			qpWUklPpmn5 = value;
			OnPropertyChanged("MainTagOffsetXMM");
		}
	}

	public double StirrupTagOffsetMM
	{
		get
		{
			return ldqUkMgWLWu;
		}
		set
		{
			ldqUkMgWLWu = value;
			OnPropertyChanged("StirrupTagOffsetMM");
		}
	}

	public double StirrupTagOffsetYMM
	{
		get
		{
			return V5MUk9b8xxj;
		}
		set
		{
			V5MUk9b8xxj = value;
			OnPropertyChanged("StirrupTagOffsetYMM");
		}
	}

	public double CrosstieTagOffsetYMM
	{
		get
		{
			return OxoUkxOjs32;
		}
		set
		{
			OxoUkxOjs32 = value;
			OnPropertyChanged("CrosstieTagOffsetYMM");
		}
	}

	public double VerticalCrosstieTagOffsetYMM
	{
		get
		{
			return NMIUkmu1Uyh;
		}
		set
		{
			NMIUkmu1Uyh = value;
			OnPropertyChanged("VerticalCrosstieTagOffsetYMM");
		}
	}

	public double StirrupTagShoulderLengthMM
	{
		get
		{
			return JcVUkj2IIru;
		}
		set
		{
			JcVUkj2IIru = value;
			OnPropertyChanged("StirrupTagShoulderLengthMM");
		}
	}

	public bool IsStirrupTagLeft
	{
		get
		{
			return c7GUkNdqswi;
		}
		set
		{
			c7GUkNdqswi = value;
			OnPropertyChanged("IsStirrupTagLeft");
		}
	}

	public double MraOffsetYMM
	{
		get
		{
			return qveUkcSRPsg;
		}
		set
		{
			qveUkcSRPsg = value;
			OnPropertyChanged("MraOffsetYMM");
		}
	}

	public double MraInsideOffsetYMM
	{
		get
		{
			return n7KUkTODuot;
		}
		set
		{
			n7KUkTODuot = value;
			OnPropertyChanged("MraInsideOffsetYMM");
		}
	}

	public double SideRebarOffsetYMM
	{
		get
		{
			return CtVUk3e5Gwt;
		}
		set
		{
			CtVUk3e5Gwt = value;
			OnPropertyChanged("SideRebarOffsetYMM");
		}
	}

	public double StrengtheningTagOffsetYMM
	{
		get
		{
			return j1XUkZMOSdk;
		}
		set
		{
			j1XUkZMOSdk = value;
			OnPropertyChanged("StrengtheningTagOffsetYMM");
		}
	}

	public double BreakLineOffsetMM
	{
		get
		{
			return EUAUkPCNV77;
		}
		set
		{
			EUAUkPCNV77 = value;
			OnPropertyChanged("BreakLineOffsetMM");
		}
	}

	public double SpotElevationOffsetXMM
	{
		get
		{
			return IXGUkR8fIDo;
		}
		set
		{
			IXGUkR8fIDo = value;
			OnPropertyChanged("SpotElevationOffsetXMM");
		}
	}

	public bool IsCreateDim
	{
		get
		{
			return vlIUkJBtii0;
		}
		set
		{
			vlIUkJBtii0 = value;
			OnPropertyChanged("IsCreateDim");
		}
	}

	public bool IsCreateMainTag
	{
		get
		{
			return vDFUkDcBFrq;
		}
		set
		{
			vDFUkDcBFrq = value;
			OnPropertyChanged("IsCreateMainTag");
		}
	}

	public bool IsCreateStirrupTag
	{
		get
		{
			return vv0UkbpMCgv;
		}
		set
		{
			vv0UkbpMCgv = value;
			OnPropertyChanged("IsCreateStirrupTag");
		}
	}

	public bool IsCreateSideTag
	{
		get
		{
			return WAlUkvx5mmi;
		}
		set
		{
			WAlUkvx5mmi = value;
			OnPropertyChanged("IsCreateSideTag");
		}
	}

	public bool IsCreateBreakLine
	{
		get
		{
			return X1nUkBejNvv;
		}
		set
		{
			X1nUkBejNvv = value;
			OnPropertyChanged("IsCreateBreakLine");
		}
	}

	public bool IsCreateSpotElevation
	{
		get
		{
			return EUlUkGErvBE;
		}
		set
		{
			EUlUkGErvBE = value;
			OnPropertyChanged("IsCreateSpotElevation");
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return RV6UkhMPp47;
		}
		[CompilerGenerated]
		set
		{
			RV6UkhMPp47 = value;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return bn4Ukwd125G;
		}
		set
		{
			if (bn4Ukwd125G != value)
			{
				bn4Ukwd125G = value;
				OnPropertyChanged("SelectedConfigItem");
				if (!string.IsNullOrEmpty(value))
				{
					SelectedConfigName = value;
					ByWUofIPuMY(null);
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return kQIUkQ0tfP1;
		}
		set
		{
			if (!(kQIUkQ0tfP1 != value))
			{
				return;
			}
			kQIUkQ0tfP1 = value;
			OnPropertyChanged("SelectedConfigName");
			if (SavedConfigs.Contains(value))
			{
				if (bn4Ukwd125G != value)
				{
					SelectedConfigItem = value;
				}
			}
			else if (bn4Ukwd125G != null)
			{
				SelectedConfigItem = null;
			}
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return oXBUk6rIeBS;
		}
		set
		{
			oXBUk6rIeBS = value;
			OnPropertyChanged("ConfigFolderPath");
		}
	}

	public ICommand BrowseConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return KKvUkrrFDwl;
		}
		[CompilerGenerated]
		set
		{
			KKvUkrrFDwl = value;
		}
	}

	public ICommand ExecuteCommand
	{
		[CompilerGenerated]
		get
		{
			return hfTUkXFPCQF;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return QfHUk00MRfc;
		}
	}

	public ICommand SaveSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return u1mUk2rhWM0;
		}
	}

	public ICommand LoadSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return HEUUkfv52HJ;
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return Hk3UkIRw04j;
		}
		[CompilerGenerated]
		private set
		{
			Hk3UkIRw04j = value;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return McCUkyxJIqd;
		}
		[CompilerGenerated]
		private set
		{
			McCUkyxJIqd = value;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return KWrUkS0bT71;
		}
		[CompilerGenerated]
		private set
		{
			KWrUkS0bT71 = value;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return LZWUkWGGDRg;
		}
		[CompilerGenerated]
		private set
		{
			LZWUkWGGDRg = value;
		}
	}

	public ICommand MoveUpCommand
	{
		[CompilerGenerated]
		get
		{
			return fyMUk8uvHmf;
		}
		[CompilerGenerated]
		private set
		{
			fyMUk8uvHmf = value;
		}
	}

	public ICommand MoveDownCommand
	{
		[CompilerGenerated]
		get
		{
			return CE7Uk5xkhK4;
		}
		[CompilerGenerated]
		private set
		{
			CE7Uk5xkhK4 = value;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return WTIUkui8kHr;
		}
		[CompilerGenerated]
		set
		{
			WTIUkui8kHr = value;
		}
	}

	public AutoDimRebarViewModel(UIDocument uidocument_1)
	{
		ukSUogPvcre = uidocument_1;
		Cp1UoaID7Uu = uidocument_1.Document;
		cSfUoqe4nWf = new AutoDimRebarService();
		x66UoGTaBgS();
		S3jUownw5BJ();
		KhkUoBHDhEI();
		hfTUkXFPCQF = new RelayCommand(jVXUouuxRUD);
		QfHUk00MRfc = new RelayCommand(Close);
		u1mUk2rhWM0 = new RelayCommand(BIsUo2Kt0j2);
		HEUUkfv52HJ = new RelayCommand(ByWUofIPuMY);
		BrowseConfigFolderCommand = new RelayCommand(xTOUo6oeRmL);
		AddConfigCommand = new RelayCommand(x7AUoI7N8Vf);
		DeleteConfigCommand = new RelayCommand(sP9Uoy71aVH);
		ImportConfigCommand = new RelayCommand(J4CUoSFkY5b);
		ExportConfigCommand = new RelayCommand(dkYUoWW0fDF);
		MoveUpCommand = new RelayCommand(swlUo8gnLLR);
		MoveDownCommand = new RelayCommand(nPnUo5D6TVc);
		QfNUoKEuoFW = new AutoDimRebarHandler(this, cSfUoqe4nWf);
		BCFUoEsHUCd = ExternalEvent.Create(QfNUoKEuoFW);
	}

	private void KhkUoBHDhEI()
	{
		VA3Uo0OXaUe();
		try
		{
			if (!string.IsNullOrEmpty(SelectedConfigName))
			{
				ByWUofIPuMY(null);
			}
			else if (File.Exists(vvnUoXWpM4J()))
			{
				ByWUofIPuMY(null);
			}
		}
		catch
		{
		}
	}

	private void x66UoGTaBgS()
	{
		List<DimensionType> list = (from DimensionType x in new FilteredElementCollector(Cp1UoaID7Uu).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear
			orderby x.Name
			select x).ToList();
		DimensionTypes = new ObservableCollection<ElementDisplayItem<DimensionType>>();
		foreach (DimensionType item in list)
		{
			DimensionTypes.Add(new ElementDisplayItem<DimensionType>(item.Name, item));
		}
		if (DimensionTypes.Any())
		{
			SelectedDimensionType = DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> x) => x.DisplayName.Contains("BS - Linear 2.0mm")) ?? DimensionTypes.FirstOrDefault();
		}
		List<FamilySymbol> list2 = (from FamilySymbol x in new FilteredElementCollector(Cp1UoaID7Uu).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags)
			orderby x.Name
			select x).ToList();
		TagTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>();
		foreach (FamilySymbol item2 in list2)
		{
			TagTypes.Add(new ElementDisplayItem<FamilySymbol>(item2.Name, item2));
		}
		if (TagTypes.Any())
		{
			SelectedTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT")) ?? TagTypes.FirstOrDefault();
			SelectedStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT")) ?? TagTypes.FirstOrDefault();
			SelectedLeftStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_T_RT")) ?? TagTypes.FirstOrDefault();
			SelectedSameLayerTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT")) ?? TagTypes.FirstOrDefault();
		}
		List<ViewSheet> list3 = (from ViewSheet x in new FilteredElementCollector(Cp1UoaID7Uu).OfClass(typeof(ViewSheet))
			where !x.IsPlaceholder
			orderby x.SheetNumber
			select x).ToList();
		Sheets = new ObservableCollection<ElementDisplayItem<ViewSheet>>();
		foreach (ViewSheet item3 in list3)
		{
			Sheets.Add(new ElementDisplayItem<ViewSheet>(item3.SheetNumber + " - " + item3.Name, item3));
		}
		if (Sheets.Any())
		{
			SelectedSheet = Sheets.FirstOrDefault();
		}
		List<MultiReferenceAnnotationType> list4 = (from MultiReferenceAnnotationType x in new FilteredElementCollector(Cp1UoaID7Uu).OfClass(typeof(MultiReferenceAnnotationType))
			orderby x.Name
			select x).ToList();
		MultiRebarTagTypes = new ObservableCollection<ElementDisplayItem<MultiReferenceAnnotationType>>();
		foreach (MultiReferenceAnnotationType item4 in list4)
		{
			MultiRebarTagTypes.Add(new ElementDisplayItem<MultiReferenceAnnotationType>(item4.Name, item4));
		}
		if (MultiRebarTagTypes.Any())
		{
			SelectedMultiRebarTagType = MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName.Contains("BS-A3_SL")) ?? MultiRebarTagTypes.FirstOrDefault();
		}
		List<FamilySymbol> list5 = (from FamilySymbol x in new FilteredElementCollector(Cp1UoaID7Uu).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
			orderby x.Name
			select x).ToList();
		BreakLineTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>();
		foreach (FamilySymbol item5 in list5)
		{
			BreakLineTypes.Add(new ElementDisplayItem<FamilySymbol>(item5.Name, item5));
		}
		if (BreakLineTypes.Any())
		{
			SelectedBreakLineType = BreakLineTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("1-20")) ?? BreakLineTypes.FirstOrDefault();
		}
		List<SpotDimensionType> list6 = (from SpotDimensionType x in new FilteredElementCollector(Cp1UoaID7Uu).OfClass(typeof(SpotDimensionType))
			orderby x.Name
			select x).ToList();
		SpotElevationTypes = new ObservableCollection<ElementDisplayItem<SpotDimensionType>>();
		foreach (SpotDimensionType item6 in list6)
		{
			SpotElevationTypes.Add(new ElementDisplayItem<SpotDimensionType>(item6.Name, item6));
		}
		if (SpotElevationTypes.Any())
		{
			SelectedSpotElevationType = SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> x) => x.DisplayName.Contains("BS-2")) ?? SpotElevationTypes.FirstOrDefault();
		}
	}

	private string NHMUoh99gsx()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "AutoDimRebar");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "global.json");
	}

	private void S3jUownw5BJ()
	{
		try
		{
			string path = NHMUoh99gsx();
			if (File.Exists(path))
			{
				GlobalConfig globalConfig = JsonSerializerHelper.cGBnYC0I6N9<GlobalConfig>(File.ReadAllText(path));
				if (globalConfig != null && !string.IsNullOrEmpty(globalConfig.ConfigFolderPath) && Directory.Exists(globalConfig.ConfigFolderPath))
				{
					ConfigFolderPath = globalConfig.ConfigFolderPath;
					return;
				}
			}
		}
		catch
		{
		}
		ConfigFolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "AutoDimRebar");
	}

	private void ELxUoQb7kGd()
	{
		try
		{
			string contents = JsonSerializerHelper.McUnYeWLV6q(new GlobalConfig
			{
				ConfigFolderPath = ConfigFolderPath
			});
			File.WriteAllText(NHMUoh99gsx(), contents);
		}
		catch
		{
		}
	}

	private void xTOUo6oeRmL(object object_2)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.SelectedPath = ConfigFolderPath;
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ConfigFolderPath = folderBrowserDialog.SelectedPath;
			ELxUoQb7kGd();
			VA3Uo0OXaUe();
		}
	}

	private string vBfUorekOlg()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "AutoDimRebar");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return text;
		}
		return ConfigFolderPath;
	}

	private string vvnUoXWpM4J(string string_3 = null)
	{
		string path = vBfUorekOlg();
		string path2 = ((!string.IsNullOrEmpty(string_3)) ? (string_3 + ".json") : "settings.json");
		return Path.Combine(path, path2);
	}

	private void VA3Uo0OXaUe()
	{
		SavedConfigs.Clear();
		string path = vBfUorekOlg();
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
		if (string.IsNullOrEmpty(SelectedConfigName))
		{
			SelectedConfigName = "Default";
		}
	}

	private void BIsUo2Kt0j2(object object_2)
	{
		try
		{
			string contents = JsonSerializerHelper.McUnYeWLV6q(new ConfigData
			{
				ViewScale = ViewScale,
				IsCreateDim = IsCreateDim,
				IsCreateMainTag = IsCreateMainTag,
				IsCreateStirrupTag = IsCreateStirrupTag,
				IsCreateSideTag = IsCreateSideTag,
				IsCreateBreakLine = IsCreateBreakLine,
				IsCreateSpotElevation = IsCreateSpotElevation,
				DimOffsetXMM = DimOffsetXMM,
				DimOffsetYMM = DimOffsetYMM,
				TagOffsetMM = TagOffsetMM,
				StirrupTagOffsetMM = StirrupTagOffsetMM,
				IsStirrupTagLeft = IsStirrupTagLeft,
				StirrupTagShoulderLengthMM = StirrupTagShoulderLengthMM,
				StirrupTagOffsetYMM = StirrupTagOffsetYMM,
				CrosstieTagOffsetYMM = CrosstieTagOffsetYMM,
				VerticalCrosstieTagOffsetYMM = VerticalCrosstieTagOffsetYMM,
				MraOffsetYMM = MraOffsetYMM,
				MraInsideOffsetYMM = MraInsideOffsetYMM,
				SideRebarOffsetYMM = SideRebarOffsetYMM,
				StrengtheningTagOffsetYMM = StrengtheningTagOffsetYMM,
				BreakLineOffsetMM = BreakLineOffsetMM,
				SpotElevationOffsetXMM = SpotElevationOffsetXMM,
				SelectedDimensionTypeName = SelectedDimensionType?.DisplayName,
				SelectedTagTypeName = SelectedTagType?.DisplayName,
				SelectedStirrupTagTypeName = SelectedStirrupTagType?.DisplayName,
				SelectedLeftStirrupTagTypeName = SelectedLeftStirrupTagType?.DisplayName,
				SelectedSameLayerTagTypeName = SelectedSameLayerTagType?.DisplayName,
				SelectedMultiRebarTagTypeName = SelectedMultiRebarTagType?.DisplayName,
				SelectedBreakLineTypeName = SelectedBreakLineType?.DisplayName,
				SelectedSpotElevationTypeName = SelectedSpotElevationType?.DisplayName
			});
			File.WriteAllText(vvnUoXWpM4J(SelectedConfigName), contents);
			VA3Uo0OXaUe();
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_SavedConfig, SelectedConfigName));
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Error", Strings.Common_Msg_ErrorSaveConfig2 + ex.Message);
		}
	}

	private void ByWUofIPuMY(object object_2)
	{
		try
		{
			string path = vvnUoXWpM4J(SelectedConfigName);
			if (!File.Exists(path))
			{
				path = vvnUoXWpM4J("settings");
				if (!File.Exists(path))
				{
					VA3Uo0OXaUe();
					return;
				}
			}
			string string_ = File.ReadAllText(path);
			ConfigData EEXPNhtxFHG = JsonSerializerHelper.cGBnYC0I6N9<ConfigData>(string_);
			if (EEXPNhtxFHG == null)
			{
				return;
			}
			ViewScale = ((EEXPNhtxFHG.ViewScale <= 0) ? 25 : EEXPNhtxFHG.ViewScale);
			IsCreateDim = EEXPNhtxFHG.IsCreateDim;
			IsCreateMainTag = EEXPNhtxFHG.IsCreateMainTag;
			IsCreateStirrupTag = EEXPNhtxFHG.IsCreateStirrupTag;
			IsCreateSideTag = EEXPNhtxFHG.IsCreateSideTag;
			IsCreateBreakLine = EEXPNhtxFHG.IsCreateBreakLine;
			IsCreateSpotElevation = EEXPNhtxFHG.IsCreateSpotElevation;
			DimOffsetXMM = ((!EEXPNhtxFHG.DimOffsetXMM.HasValue) ? 300.0 : EEXPNhtxFHG.DimOffsetXMM.Value);
			DimOffsetYMM = (EEXPNhtxFHG.DimOffsetYMM.HasValue ? EEXPNhtxFHG.DimOffsetYMM.Value : 300.0);
			TagOffsetMM = ((!EEXPNhtxFHG.TagOffsetMM.HasValue) ? 500.0 : EEXPNhtxFHG.TagOffsetMM.Value);
			StirrupTagOffsetMM = ((!EEXPNhtxFHG.StirrupTagOffsetMM.HasValue) ? 250.0 : EEXPNhtxFHG.StirrupTagOffsetMM.Value);
			IsStirrupTagLeft = EEXPNhtxFHG.IsStirrupTagLeft;
			StirrupTagShoulderLengthMM = (EEXPNhtxFHG.StirrupTagShoulderLengthMM.HasValue ? EEXPNhtxFHG.StirrupTagShoulderLengthMM.Value : 15.0);
			StirrupTagOffsetYMM = (EEXPNhtxFHG.StirrupTagOffsetYMM.HasValue ? EEXPNhtxFHG.StirrupTagOffsetYMM.Value : (-150.0));
			if (EEXPNhtxFHG.CrosstieTagOffsetYMM.HasValue)
			{
				CrosstieTagOffsetYMM = EEXPNhtxFHG.CrosstieTagOffsetYMM.Value;
			}
			if (EEXPNhtxFHG.VerticalCrosstieTagOffsetYMM.HasValue)
			{
				VerticalCrosstieTagOffsetYMM = EEXPNhtxFHG.VerticalCrosstieTagOffsetYMM.Value;
			}
			if (EEXPNhtxFHG.MraOffsetYMM.HasValue)
			{
				MraOffsetYMM = EEXPNhtxFHG.MraOffsetYMM.Value;
			}
			if (EEXPNhtxFHG.MraInsideOffsetYMM.HasValue)
			{
				MraInsideOffsetYMM = EEXPNhtxFHG.MraInsideOffsetYMM.Value;
			}
			if (EEXPNhtxFHG.SideRebarOffsetYMM.HasValue)
			{
				SideRebarOffsetYMM = EEXPNhtxFHG.SideRebarOffsetYMM.Value;
			}
			if (EEXPNhtxFHG.StrengtheningTagOffsetYMM.HasValue)
			{
				StrengtheningTagOffsetYMM = EEXPNhtxFHG.StrengtheningTagOffsetYMM.Value;
			}
			BreakLineOffsetMM = ((!EEXPNhtxFHG.BreakLineOffsetMM.HasValue) ? 500.0 : EEXPNhtxFHG.BreakLineOffsetMM.Value);
			SpotElevationOffsetXMM = (EEXPNhtxFHG.SpotElevationOffsetXMM.HasValue ? EEXPNhtxFHG.SpotElevationOffsetXMM.Value : (-250.0));
			if (!string.IsNullOrEmpty(EEXPNhtxFHG.SelectedDimensionTypeName))
			{
				SelectedDimensionType = DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> x) => x.DisplayName == EEXPNhtxFHG.SelectedDimensionTypeName);
			}
			if (!string.IsNullOrEmpty(EEXPNhtxFHG.SelectedTagTypeName))
			{
				SelectedTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == EEXPNhtxFHG.SelectedTagTypeName);
			}
			if (!string.IsNullOrEmpty(EEXPNhtxFHG.SelectedStirrupTagTypeName))
			{
				SelectedStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == EEXPNhtxFHG.SelectedStirrupTagTypeName);
			}
			if (!string.IsNullOrEmpty(EEXPNhtxFHG.SelectedLeftStirrupTagTypeName))
			{
				SelectedLeftStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == EEXPNhtxFHG.SelectedLeftStirrupTagTypeName);
			}
			if (!string.IsNullOrEmpty(EEXPNhtxFHG.SelectedSameLayerTagTypeName))
			{
				SelectedSameLayerTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == EEXPNhtxFHG.SelectedSameLayerTagTypeName);
			}
			if (!string.IsNullOrEmpty(EEXPNhtxFHG.SelectedMultiRebarTagTypeName))
			{
				SelectedMultiRebarTagType = MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName == EEXPNhtxFHG.SelectedMultiRebarTagTypeName);
			}
			if (!string.IsNullOrEmpty(EEXPNhtxFHG.SelectedBreakLineTypeName))
			{
				SelectedBreakLineType = BreakLineTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == EEXPNhtxFHG.SelectedBreakLineTypeName);
			}
			if (!string.IsNullOrEmpty(EEXPNhtxFHG.SelectedSpotElevationTypeName))
			{
				SelectedSpotElevationType = SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> x) => x.DisplayName == EEXPNhtxFHG.SelectedSpotElevationTypeName);
			}
			if (object_2 != null)
			{
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_LoadedConfig, SelectedConfigName));
			}
		}
		catch (Exception ex)
		{
			if (object_2 != null)
			{
				Autodesk.Revit.UI.TaskDialog.Show("Error", Strings.Common_Msg_ErrorLoadConfig + ex.Message);
			}
		}
	}

	private void x7AUoI7N8Vf(object object_2)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseEnterTemplateBeforeAdd);
			return;
		}
		if (SavedConfigs.Contains(SelectedConfigName))
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, "Template '" + SelectedConfigName + "' đã tồn tại. Bấm 'Lưu Cài đặt' để cập nhật.");
			return;
		}
		BIsUo2Kt0j2(null);
		VA3Uo0OXaUe();
		Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_CreatedTemplate, SelectedConfigName));
	}

	private void sP9Uoy71aVH(object object_2)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show("Warning", "Cannot delete Default config.");
			return;
		}
		string path = vvnUoXWpM4J(SelectedConfigName);
		if (File.Exists(path) && Autodesk.Revit.UI.TaskDialog.Show("Confirm", "Delete configuration '" + SelectedConfigName + "'?", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
		{
			File.Delete(path);
			VA3Uo0OXaUe();
			SelectedConfigName = "Default";
			ByWUofIPuMY(null);
		}
	}

	private void J4CUoSFkY5b(object object_2)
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
				string destFileName = vvnUoXWpM4J(fileNameWithoutExtension);
				File.Copy(fileName, destFileName, overwrite: true);
				VA3Uo0OXaUe();
				SelectedConfigName = fileNameWithoutExtension;
				ByWUofIPuMY(null);
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_ImportedTemplate, fileNameWithoutExtension));
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorImport + ex.Message);
		}
	}

	private void dkYUoWW0fDF(object object_2)
	{
		try
		{
			if (string.IsNullOrEmpty(SelectedConfigName))
			{
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectTemplate);
				return;
			}
			using SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "JSON Files (*.json)|*.json";
			saveFileDialog.Title = "Export Template";
			saveFileDialog.FileName = SelectedConfigName + ".json";
			if (saveFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			string text = vvnUoXWpM4J(SelectedConfigName);
			if (!File.Exists(text))
			{
				BIsUo2Kt0j2(null);
				text = vvnUoXWpM4J(SelectedConfigName);
				if (File.Exists(text))
				{
					File.Copy(text, saveFileDialog.FileName, overwrite: true);
					Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_ExportedTemplate, SelectedConfigName));
				}
			}
			else
			{
				File.Copy(text, saveFileDialog.FileName, overwrite: true);
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_ExportedTemplate, SelectedConfigName));
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorExport + ex.Message);
		}
	}

	private void swlUo8gnLLR(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num > 0)
			{
				SavedConfigs.Move(num, num - 1);
			}
		}
	}

	private void nPnUo5D6TVc(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num < SavedConfigs.Count - 1 && num >= 0)
			{
				SavedConfigs.Move(num, num + 1);
			}
		}
	}

	private void jVXUouuxRUD(object object_2)
	{
		QfNUoKEuoFW.Request = RequestId.Execute;
		BCFUoEsHUCd.Raise();
	}

	public void NIEUo1CoF8l(UIDocument uidocument_1)
	{
		try
		{
			ukSUogPvcre = uidocument_1;
			Cp1UoaID7Uu = uidocument_1.Document;
			cSfUoqe4nWf.Log("=== Execute Command Started (Modeless) ===");
			Autodesk.Revit.DB.View activeView = Cp1UoaID7Uu.ActiveView;
			bool flag = activeView is ViewSection && (activeView.ViewType == ViewType.Section || activeView.ViewType == ViewType.Detail || activeView.ViewType == ViewType.Elevation);
			ICollection<ElementId> collection = ukSUogPvcre.Selection.GetElementIds();
			if ((collection.Count == 0) & flag)
			{
				collection = new FilteredElementCollector(Cp1UoaID7Uu, activeView.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance)).ToElementIds();
			}
			if (collection.Count != 0)
			{
				using (Transaction transaction = new Transaction(Cp1UoaID7Uu, "Auto Dim Beam Section"))
				{
					transaction.Start();
					foreach (ElementId item in collection)
					{
						Element element = Cp1UoaID7Uu.GetElement(item);
						if (!(element is FamilyInstance familyInstance) || familyInstance.Category.Id.bqynAg4Pog4() != -2001320)
						{
							if (element is Viewport viewport)
							{
								cSfUoqe4nWf.Log($"Processing Viewport: {viewport.Id}");
								if (Cp1UoaID7Uu.GetElement(viewport.ViewId) is ViewSection viewSection)
								{
									List<FamilyInstance> source = new FilteredElementCollector(Cp1UoaID7Uu, viewSection.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
										.ToList();
									if (source.Any())
									{
										FamilyInstance familyInstance2 = source.First();
										cSfUoqe4nWf.Log($"-> Found Beam {familyInstance2.Id} in View {viewSection.Name}");
										if (viewSection.Scale != ViewScale)
										{
											viewSection.Scale = ViewScale;
										}
										rbMUo7R7A0l(Cp1UoaID7Uu, viewSection, familyInstance2);
									}
									else
									{
										cSfUoqe4nWf.Log("-> No framing found in View " + viewSection.Name);
									}
								}
							}
						}
						else
						{
							cSfUoqe4nWf.Log($"Processing Beam: {familyInstance.Id}");
							ViewSection viewSection2 = null;
							viewSection2 = ((!flag) ? cSfUoqe4nWf.HdeU4AlQQRk(Cp1UoaID7Uu, familyInstance) : (activeView as ViewSection));
							if (viewSection2 != null)
							{
								rbMUo7R7A0l(Cp1UoaID7Uu, viewSection2, familyInstance);
								if (SelectedSheet != null && !flag)
								{
									cSfUoqe4nWf.IhiU4tLOAvQ(Cp1UoaID7Uu, SelectedSheet.Element, viewSection2, new XYZ(0.0, 0.0, 0.0));
								}
							}
						}
					}
					transaction.Commit();
					return;
				}
			}
			cSfUoqe4nWf.Log("No elements selected.");
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, "Please select Beams or Viewports first.");
		}
		catch (Exception ex)
		{
			cSfUoqe4nWf.Log("Execute Exception: " + ex.Message);
			Autodesk.Revit.UI.TaskDialog.Show("Error", ex.Message);
		}
	}

	private void rbMUo7R7A0l(Document document_1, ViewSection viewSection_0, FamilyInstance familyInstance_0)
	{
		FM8UoO2vFD9(document_1, viewSection_0);
		document_1.Regenerate();
		if (IsCreateDim && SelectedDimensionType != null)
		{
			double double_ = DimOffsetXMM / 304.8;
			double double_2 = DimOffsetYMM / 304.8;
			cSfUoqe4nWf.r74U4FEO8hd(document_1, viewSection_0, familyInstance_0, SelectedDimensionType.Element, double_, double_2);
		}
		if ((IsCreateMainTag || IsCreateStirrupTag || IsCreateSideTag) && SelectedTagType != null && SelectedMultiRebarTagType != null)
		{
			List<Rebar> list_ = cSfUoqe4nWf.M7sU4zlyMPV(familyInstance_0);
			double double_3 = TagOffsetMM / 304.8;
			double double_4 = MainTagOffsetXMM / 304.8;
			double double_5 = StirrupTagOffsetMM / 304.8;
			double double_6 = StirrupTagOffsetYMM / 304.8;
			double double_7 = CrosstieTagOffsetYMM / 304.8;
			double double_8 = VerticalCrosstieTagOffsetYMM / 304.8;
			double double_9 = StirrupTagShoulderLengthMM / 304.8;
			double double_10 = MraOffsetYMM / 304.8;
			double double_11 = MraInsideOffsetYMM / 304.8;
			double double_12 = SideRebarOffsetYMM / 304.8;
			double double_13 = StrengtheningTagOffsetYMM / 304.8;
			ElementId elementId = SelectedStirrupTagType?.Element.Id;
			ElementId elementId2 = SelectedLeftStirrupTagType?.Element.Id;
			ElementId elementId_ = SelectedSameLayerTagType?.Element.Id;
			ElementId elementId_2 = ((!IsCreateMainTag) ? null : SelectedTagType.Element.Id);
			ElementId elementId_3 = (IsCreateMainTag ? SelectedMultiRebarTagType.Element.Id : null);
			ElementId elementId_4 = (IsCreateStirrupTag ? elementId : null);
			ElementId elementId_5 = ((!IsCreateStirrupTag) ? null : elementId2);
			cSfUoqe4nWf.sGvUoeiy3Iw(document_1, viewSection_0, familyInstance_0, list_, elementId_2, elementId_3, double_3, double_4, double_5, double_6, double_7, double_8, double_10, double_11, double_12, double_13, IsStirrupTagLeft, double_9, elementId_4, elementId_5, elementId_, IsCreateSideTag);
		}
		if (IsCreateBreakLine && SelectedBreakLineType != null)
		{
			cSfUoqe4nWf.Log("Placing BreakLine: " + SelectedBreakLineType.DisplayName);
			double double_14 = BreakLineOffsetMM / 304.8;
			cSfUoqe4nWf.eXbUoNd9Awa(document_1, viewSection_0, familyInstance_0, SelectedBreakLineType.Element, double_14);
		}
		if (IsCreateSpotElevation && SelectedSpotElevationType != null)
		{
			cSfUoqe4nWf.Log("Placing SpotElevation: " + SelectedSpotElevationType.DisplayName);
			double double_15 = SpotElevationOffsetXMM / 304.8;
			cSfUoqe4nWf.qC5UoDiEPdM(document_1, viewSection_0, familyInstance_0, SelectedSpotElevationType.Element, double_15);
		}
	}

	private void FM8UoO2vFD9(Document document_1, Autodesk.Revit.DB.View view_0)
	{
		try
		{
			List<ElementId> list = new List<ElementId>();
			cSfUoqe4nWf.Log($"[DeleteExistingAnnotations] Flags: Dim={IsCreateDim}, Main={IsCreateMainTag}, Stirrup={IsCreateStirrupTag}, Side={IsCreateSideTag}, Spot={IsCreateSpotElevation}, Break={IsCreateBreakLine}");
			HashSet<ElementId> hashSet = new HashSet<ElementId>();
			if (!IsCreateMainTag)
			{
				foreach (MultiReferenceAnnotation item in new FilteredElementCollector(document_1, view_0.Id).OfCategory(BuiltInCategory.OST_MultiReferenceAnnotations).WhereElementIsNotElementType().Cast<MultiReferenceAnnotation>())
				{
					try
					{
						foreach (ElementId dependentElement in item.GetDependentElements(null))
						{
							hashSet.Add(dependentElement);
						}
						hashSet.Add(item.Id);
					}
					catch
					{
					}
				}
			}
			if (IsCreateDim)
			{
				foreach (ElementId item2 in new FilteredElementCollector(document_1, view_0.Id).OfCategory(BuiltInCategory.OST_Dimensions).WhereElementIsNotElementType().ToElementIds())
				{
					if (!hashSet.Contains(item2))
					{
						list.Add(item2);
					}
				}
			}
			if (IsCreateMainTag)
			{
				ICollection<ElementId> collection = new FilteredElementCollector(document_1, view_0.Id).OfCategory(BuiltInCategory.OST_MultiReferenceAnnotations).WhereElementIsNotElementType().ToElementIds();
				list.AddRange(collection);
			}
			if (IsCreateStirrupTag || IsCreateSideTag)
			{
				foreach (IndependentTag item3 in new FilteredElementCollector(document_1, view_0.Id).OfCategory(BuiltInCategory.OST_RebarTags).WhereElementIsNotElementType().Cast<IndependentTag>())
				{
					bool flag = false;
					bool flag2 = false;
					try
					{
						ElementId elementId = null;
						try
						{
							ISet<ElementId> taggedLocalElementIds = item3.GetTaggedLocalElementIds();
							if (taggedLocalElementIds != null && taggedLocalElementIds.Count > 0)
							{
								elementId = taggedLocalElementIds.First();
							}
						}
						catch
						{
						}
						if (elementId != null && document_1.GetElement(elementId) is Rebar rebar)
						{
							flag2 = true;
							if (document_1.GetElement(rebar.GetShapeId()) is RebarShape { RebarStyle: RebarStyle.StirrupTie })
							{
								flag = true;
							}
						}
					}
					catch
					{
					}
					if (flag2)
					{
						if (!flag)
						{
							if (IsCreateSideTag)
							{
								list.Add(item3.Id);
							}
						}
						else if (IsCreateStirrupTag)
						{
							list.Add(item3.Id);
						}
					}
					else if (IsCreateStirrupTag && IsCreateSideTag)
					{
						list.Add(item3.Id);
					}
				}
			}
			if (IsCreateSpotElevation)
			{
				ICollection<ElementId> collection2 = new FilteredElementCollector(document_1, view_0.Id).OfCategory(BuiltInCategory.OST_SpotElevations).WhereElementIsNotElementType().ToElementIds();
				list.AddRange(collection2);
			}
			if (IsCreateBreakLine)
			{
				ICollection<ElementId> collection3 = new FilteredElementCollector(document_1, view_0.Id).OfCategory(BuiltInCategory.OST_DetailComponents).WhereElementIsNotElementType().ToElementIds();
				list.AddRange(collection3);
			}
			if (IsCreateSpotElevation)
			{
				foreach (CurveElement item4 in new FilteredElementCollector(document_1, view_0.Id).OfCategory(BuiltInCategory.OST_Lines).WhereElementIsNotElementType().Cast<CurveElement>())
				{
					if (item4.LineStyle != null && item4.LineStyle.Name == "<Invisible lines>")
					{
						list.Add(item4.Id);
					}
				}
			}
			if (list.Any())
			{
				list = list.Distinct().ToList();
				cSfUoqe4nWf.Log($"[DeleteExistingAnnotations] Deleting {list.Count} elements.");
				document_1.Delete(list);
			}
			else
			{
				cSfUoqe4nWf.Log("[DeleteExistingAnnotations] Nothing to delete.");
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Warning", "Could not clear existing annotations: " + ex.Message);
		}
	}

	private void Close(object obj)
	{
		CloseAction?.Invoke();
	}

	internal static bool pyuT17wQ0KA1qDj0FacZ()
	{
		return aBEhKswQXrVCjW8rM4ip == null;
	}
}
