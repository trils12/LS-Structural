using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public class ModelEtabsViewModel : ObservableObject
{
	[CompilerGenerated]
	private Document JGdmak97Y9l;

	private StructuralModel3D xDbmaAXuKSQ;

	private int eWpmaFlXf0h;

	[CompilerGenerated]
	private ObservableCollection<GridAxisData> GwsmaYPJ9Zd = new ObservableCollection<GridAxisData>();

	[CompilerGenerated]
	private ObservableCollection<GridAxisData> PYnmadW92WZ = new ObservableCollection<GridAxisData>();

	[CompilerGenerated]
	private ObservableCollection<StoryLevelData> EBxmapGdo1q = new ObservableCollection<StoryLevelData>();

	private string zNjmat7AaGv = "6.0, 7.5, 6.0";

	private string jCFmazRiXij = "5.0, 6.0, 5.0";

	private int L9PmKVVdyBU = 10;

	private double Ek2mKn4o6ND = 3.6;

	private double bJxmKsbo5ep = 4.2;

	private bool QkDmKHPDwNM;

	private string SoHmKU1euwH = "B25";

	[CompilerGenerated]
	private readonly ObservableCollection<string> I5smKLo6PmH = new ObservableCollection<string> { "B15", "B20", "B22.5", "B25", "B30", "B35", "B40", "B45", "B50", "B60" };

	private double s9pmKCSieWw = 400.0;

	private double SyWmKik95mm = 600.0;

	private double rp3mKeN6u39 = 300.0;

	private double yFQmKleCv0X = 600.0;

	private double i71mKMCAckI = 200.0;

	private double iydmK9R4YZT = 400.0;

	private double HOhmKxbDuoC = 250.0;

	private double eLBmKmtOBbg = 150.0;

	private double YSrmKjgjb6L = 1500.0;

	private double nJcmKNwkpyh = 1500.0;

	private double eUYmKcB8lZt = 800.0;

	[CompilerGenerated]
	private ObservableCollection<SectionItemData> xE4mKTZ92j2 = new ObservableCollection<SectionItemData>();

	[CompilerGenerated]
	private ObservableCollection<MaterialItemData> KV5mK3XH6Un = new ObservableCollection<MaterialItemData>();

	[CompilerGenerated]
	private readonly ObservableCollection<SectionItemData> EG3mKZ9f7jc = new ObservableCollection<SectionItemData>();

	[CompilerGenerated]
	private readonly ObservableCollection<SectionItemData> wVMmKPSX4aJ = new ObservableCollection<SectionItemData>();

	[CompilerGenerated]
	private readonly ObservableCollection<SectionItemData> Cq6mKRYmnJo = new ObservableCollection<SectionItemData>();

	private SectionItemData bI3mKJ2SUTm;

	private SectionItemData lu0mKDTuGKj;

	private SectionItemData ukpmKbmk81I;

	private SectionItemData NTEmKvxvrTP;

	private MaterialItemData GYHmKBRJ2pA;

	private string rLimKGTmX9m = "Sàn Văn phòng (TTk: 1.2 / HTk: 2.0 kN/m2)";

	[CompilerGenerated]
	private readonly ObservableCollection<string> dU5mKhWdy5D = new ObservableCollection<string> { "Sàn Căn hộ / Phòng ở (TTk: 1.5 / HTk: 1.5 kN/m2)", "Sàn Văn phòng (TTk: 1.2 / HTk: 2.0 kN/m2)", "Sàn Hành lang / Sảnh (TTk: 1.5 / HTk: 3.0 kN/m2)", "Sàn Thương mại / Siêu thị (TTk: 1.5 / HTk: 4.0 kN/m2)", "Sàn Garage / Đậu xe (TTk: 1.5 / HTk: 2.5 kN/m2)", "Sàn Mái / Sân thượng (TTk: 2.5 / HTk: 1.5 kN/m2)" };

	private double x1cmKw1xyxg = 3.5;

	private string QfdmKQkeQbY = "II-B";

	[CompilerGenerated]
	private readonly ObservableCollection<string> mIqmK6cKylK = new ObservableCollection<string> { "I-A", "I-B", "II-A", "II-B", "III-A", "III-B", "IV-A", "IV-B", "V-A", "V-B" };

	private string MbQmKr7ipZf = "B";

	[CompilerGenerated]
	private readonly ObservableCollection<string> C1rmKXFxP3o = new ObservableCollection<string> { "A", "B", "C", "D" };

	private ObservableCollection<WindStoryLoad> mDlmK0Eirah = new ObservableCollection<WindStoryLoad>();

	private bool LagmK2HOcHK = true;

	private bool KNtmKfHwmNo = true;

	private bool TeDmKI8gJ66 = true;

	private bool cqLmKyWU45j = true;

	private bool bT9mKSH6Vhv = true;

	private bool SWkmKWAZyP7 = true;

	private bool AM3mK85U94h = true;

	private bool kJSmK5hsUq3 = true;

	private bool rcemKuCoZCL = true;

	private bool o0QmK1ZpaDE;

	private bool RT3mK7wVCb1;

	private bool yn9mKOivJkS;

	private bool Kq0mKqJe3OY;

	private bool xgkmKgqDqMj;

	private bool RbPmKarAsbC;

	private bool XuimKKmAbQF;

	private bool OknmKELYkKa;

	private double y9HmK4Vkeih = 1.2;

	private double J1umKo685uv = 2.0;

	private double sVqmKkgtq7U = 3.5;

	private bool Wm4mKAcCgy4;

	private bool RrxmKFM0dfT;

	private bool ftAmKYubbrA;

	private bool oP9mKdpcmHI;

	private bool MBEmKplQ8LM;

	private bool ONSmKtDZSUL;

	private bool wKImKzZVfF4;

	private bool GmRmEVu4yNj;

	[CompilerGenerated]
	private LoadPatternNames yjYmEn2Z9uW = new LoadPatternNames();

	[CompilerGenerated]
	private ObservableCollection<LoadComboDefinitionItem> cl5mEsmdn8V = new ObservableCollection<LoadComboDefinitionItem>();

	[CompilerGenerated]
	private ObservableCollection<NamedLoadItem> kSFmEHqOg2K = new ObservableCollection<NamedLoadItem>();

	[CompilerGenerated]
	private ObservableCollection<FloorLoadItem> WgQmEUXRBc0 = new ObservableCollection<FloorLoadItem>();

	private NamedLoadItem K4imELd6oLD;

	private FloorLoadItem ewAmEC29LtK;

	private bool GbSmEiObfWJ = true;

	private bool z93mEe93CuA;

	private string ReSmElGbDAK = "";

	[CompilerGenerated]
	private ObservableCollection<string> FvnmEMGqOE7 = new ObservableCollection<string>();

	private ObservableCollection<string> y14mE9VffoP = new ObservableCollection<string>();

	private string o64mExpNw5O = "";

	private int bWsmEmiwtex;

	[CompilerGenerated]
	private ObservableCollection<EtabsSectionGroupItem> QRXmEjObcuo = new ObservableCollection<EtabsSectionGroupItem>();

	[CompilerGenerated]
	private ObservableCollection<EtabsSectionGroupItem> EqvmENKarog = new ObservableCollection<EtabsSectionGroupItem>();

	[CompilerGenerated]
	private ObservableCollection<EtabsSectionGroupItem> ACkmEcDHwAf = new ObservableCollection<EtabsSectionGroupItem>();

	[CompilerGenerated]
	private ObservableCollection<EtabsSectionGroupItem> tgImETCHOFH = new ObservableCollection<EtabsSectionGroupItem>();

	[CompilerGenerated]
	private ObservableCollection<EtabsElementItem> XCJmE3DLSs9 = new ObservableCollection<EtabsElementItem>();

	[CompilerGenerated]
	private ObservableCollection<string> kYsmEZA94St = new ObservableCollection<string>();

	private ObservableCollection<string> DA8mEPOg822 = new ObservableCollection<string>();

	private string zL5mER2sQap = "";

	private ObservableCollection<string> PLOmEJM8KFG = new ObservableCollection<string>();

	private string dgcmEDbtLli = "";

	private ObservableCollection<string> ag4mEbKxX3y = new ObservableCollection<string>();

	private string IxumEv3lXhR = "";

	private string vWUmEBSiqRp = "";

	private double ThWmEGWCVZM = 400.0;

	private double R2qmEhDIS2y = 600.0;

	private double G48mEwC4iIf;

	[CompilerGenerated]
	private readonly ICommand mVamEQPwaWu;

	[CompilerGenerated]
	private readonly ICommand NpvmE6jdGyB;

	[CompilerGenerated]
	private readonly ICommand PF3mEr7IwEM;

	[CompilerGenerated]
	private readonly ICommand PlvmEXdD3MG;

	[CompilerGenerated]
	private readonly ICommand TopmE0pyMhQ;

	[CompilerGenerated]
	private readonly ICommand AQhmE2F5XSb;

	[CompilerGenerated]
	private readonly ICommand iexmEfhVLWg;

	[CompilerGenerated]
	private readonly ICommand v9LmEI8seQo;

	[CompilerGenerated]
	private readonly ICommand re9mEyjbqch;

	[CompilerGenerated]
	private readonly ICommand J5tmESsuB9G;

	[CompilerGenerated]
	private readonly ICommand r6imEWQ2Ceg;

	[CompilerGenerated]
	private readonly ICommand TxYmE84aRaL;

	[CompilerGenerated]
	private readonly ICommand AoUmE53HuoQ;

	[CompilerGenerated]
	private readonly ICommand lZJmEu1DOUT;

	[CompilerGenerated]
	private readonly ICommand Sp8mE1WPpIG;

	private DrawingToolMode XJImE77ScfY;

	private double IfSmEO297nl = 1.0;

	[CompilerGenerated]
	private ObservableCollection<LineSegment3DData> QdomEqHpUWv = new ObservableCollection<LineSegment3DData>();

	[CompilerGenerated]
	private ObservableCollection<NamedPoint3D> WQMmEglm8am = new ObservableCollection<NamedPoint3D>();

	private bool eYKmEak8Gxj = true;

	private bool cvomEKrYXVl = true;

	private bool qMrmEE59U18 = true;

	private bool KrnmE4paRR4 = true;

	private bool qI5mEoKBaEk = true;

	private bool XXmmEkLJ4ib = true;

	private bool uBrmEA0Wxl7;

	private bool kElmEFSIXFF = true;

	private Stack<string> kLcmEY7ZWrF = new Stack<string>();

	private Stack<string> unHmEdr65Oh = new Stack<string>();

	private RelayCommand OTLmEp8pqjn;

	private RelayCommand K5jmEt23aBN;

	private RelayCommand eXZmEzE0aKb;

	private RelayCommand Q9Am4VSa4u0;

	private RelayCommand dRgm4nTkUtA;

	private RelayCommand iqHm4sWNV5q;

	private RelayCommand OvHm4Hgd9Fg;

	[CompilerGenerated]
	private readonly ICommand iL4m4UcTxIu;

	[CompilerGenerated]
	private readonly ICommand nqFm4LLSfUQ;

	[CompilerGenerated]
	private readonly ICommand Blrm4CYPpMR;

	[CompilerGenerated]
	private readonly ICommand nP1m4iWVaDE;

	[CompilerGenerated]
	private readonly ICommand KEUm4etfWFC;

	[CompilerGenerated]
	private readonly ICommand FYMm4lRVd9d;

	[CompilerGenerated]
	private readonly ICommand M3Jm4MsiFbZ;

	[CompilerGenerated]
	private readonly ICommand wiRm498JXZp;

	[CompilerGenerated]
	private readonly ICommand Ci8m4xpfKmP;

	[CompilerGenerated]
	private readonly ICommand WF9m4mJMC7o;

	[CompilerGenerated]
	private readonly ICommand bLlm4jsdFrW;

	private List<object> AA3m4NZUQxA = new List<object>();

	[CompilerGenerated]
	private Action klym4cEQSpn;

	private readonly ExternalEvent z6Sm4TXb1yE;

	private readonly ModelEtabsRevitBuilderHandler XkTm43OJ1ph;

	private bool T5xm4ZPR2yR;

	internal static object Jhg8qV6wtc8lrwstK7Jk;

	public Document Doc
	{
		[CompilerGenerated]
		get
		{
			return JGdmak97Y9l;
		}
		[CompilerGenerated]
		set
		{
			JGdmak97Y9l = value;
		}
	}

	public StructuralModel3D Model
	{
		get
		{
			return xDbmaAXuKSQ;
		}
		set
		{
			xDbmaAXuKSQ = value;
			OnPropertyChanged("Model");
		}
	}

	public int SelectedMainTabIndex
	{
		get
		{
			return eWpmaFlXf0h;
		}
		set
		{
			eWpmaFlXf0h = value;
			OnPropertyChanged("SelectedMainTabIndex");
			if (value == 1)
			{
				XMtmgauIPrr();
			}
		}
	}

	public ObservableCollection<GridAxisData> XGridsList
	{
		[CompilerGenerated]
		get
		{
			return GwsmaYPJ9Zd;
		}
		[CompilerGenerated]
		set
		{
			GwsmaYPJ9Zd = value;
		}
	}

	public ObservableCollection<GridAxisData> YGridsList
	{
		[CompilerGenerated]
		get
		{
			return PYnmadW92WZ;
		}
		[CompilerGenerated]
		set
		{
			PYnmadW92WZ = value;
		}
	}

	public ObservableCollection<StoryLevelData> StoriesList
	{
		[CompilerGenerated]
		get
		{
			return EBxmapGdo1q;
		}
		[CompilerGenerated]
		set
		{
			EBxmapGdo1q = value;
		}
	}

	public string XGridSpacingsText
	{
		get
		{
			return zNjmat7AaGv;
		}
		set
		{
			zNjmat7AaGv = value;
			OnPropertyChanged("XGridSpacingsText");
			VMTmg695RQs();
		}
	}

	public string YGridSpacingsText
	{
		get
		{
			return jCFmazRiXij;
		}
		set
		{
			jCFmazRiXij = value;
			OnPropertyChanged("YGridSpacingsText");
			VMTmg695RQs();
		}
	}

	public int NumberOfStories
	{
		get
		{
			return L9PmKVVdyBU;
		}
		set
		{
			L9PmKVVdyBU = Math.Max(1, value);
			OnPropertyChanged("NumberOfStories");
			VMTmg695RQs();
		}
	}

	public double TypicalStoryHeight
	{
		get
		{
			return Ek2mKn4o6ND;
		}
		set
		{
			Ek2mKn4o6ND = value;
			OnPropertyChanged("TypicalStoryHeight");
			VMTmg695RQs();
		}
	}

	public double BaseStoryHeight
	{
		get
		{
			return bJxmKsbo5ep;
		}
		set
		{
			bJxmKsbo5ep = value;
			OnPropertyChanged("BaseStoryHeight");
			VMTmg695RQs();
		}
	}

	public bool IsCustomBoundaryMode
	{
		get
		{
			return QkDmKHPDwNM;
		}
		set
		{
			QkDmKHPDwNM = value;
			OnPropertyChanged("IsCustomBoundaryMode");
			VMTmg695RQs();
		}
	}

	public string SelectedConcreteMaterial
	{
		get
		{
			return SoHmKU1euwH;
		}
		set
		{
			SoHmKU1euwH = value;
			OnPropertyChanged("SelectedConcreteMaterial");
			if (Model != null)
			{
				Model.ConcreteMaterial = value;
			}
		}
	}

	public ObservableCollection<string> ConcreteMaterials
	{
		[CompilerGenerated]
		get
		{
			return I5smKLo6PmH;
		}
	}

	public double ColumnB
	{
		get
		{
			return s9pmKCSieWw;
		}
		set
		{
			s9pmKCSieWw = value;
			OnPropertyChanged("ColumnB");
		}
	}

	public double ColumnH
	{
		get
		{
			return SyWmKik95mm;
		}
		set
		{
			SyWmKik95mm = value;
			OnPropertyChanged("ColumnH");
		}
	}

	public double BeamB
	{
		get
		{
			return rp3mKeN6u39;
		}
		set
		{
			rp3mKeN6u39 = value;
			OnPropertyChanged("BeamB");
		}
	}

	public double BeamH
	{
		get
		{
			return yFQmKleCv0X;
		}
		set
		{
			yFQmKleCv0X = value;
			OnPropertyChanged("BeamH");
		}
	}

	public double SubBeamB
	{
		get
		{
			return i71mKMCAckI;
		}
		set
		{
			i71mKMCAckI = value;
			OnPropertyChanged("SubBeamB");
		}
	}

	public double SubBeamH
	{
		get
		{
			return iydmK9R4YZT;
		}
		set
		{
			iydmK9R4YZT = value;
			OnPropertyChanged("SubBeamH");
		}
	}

	public double WallThickness
	{
		get
		{
			return HOhmKxbDuoC;
		}
		set
		{
			HOhmKxbDuoC = value;
			OnPropertyChanged("WallThickness");
		}
	}

	public double SlabThickness
	{
		get
		{
			return eLBmKmtOBbg;
		}
		set
		{
			eLBmKmtOBbg = value;
			OnPropertyChanged("SlabThickness");
		}
	}

	public double FootingB
	{
		get
		{
			return YSrmKjgjb6L;
		}
		set
		{
			YSrmKjgjb6L = value;
			OnPropertyChanged("FootingB");
		}
	}

	public double FootingL
	{
		get
		{
			return nJcmKNwkpyh;
		}
		set
		{
			nJcmKNwkpyh = value;
			OnPropertyChanged("FootingL");
		}
	}

	public double FootingH
	{
		get
		{
			return eUYmKcB8lZt;
		}
		set
		{
			eUYmKcB8lZt = value;
			OnPropertyChanged("FootingH");
		}
	}

	public ObservableCollection<SectionItemData> DefinedSectionsList
	{
		[CompilerGenerated]
		get
		{
			return xE4mKTZ92j2;
		}
		[CompilerGenerated]
		set
		{
			xE4mKTZ92j2 = value;
		}
	}

	public ObservableCollection<MaterialItemData> DefinedMaterialsList
	{
		[CompilerGenerated]
		get
		{
			return KV5mK3XH6Un;
		}
		[CompilerGenerated]
		set
		{
			KV5mK3XH6Un = value;
		}
	}

	public ObservableCollection<SectionItemData> QuickColumnSections
	{
		[CompilerGenerated]
		get
		{
			return EG3mKZ9f7jc;
		}
	}

	public ObservableCollection<SectionItemData> QuickBeamSections
	{
		[CompilerGenerated]
		get
		{
			return wVMmKPSX4aJ;
		}
	}

	public ObservableCollection<SectionItemData> QuickSlabSections
	{
		[CompilerGenerated]
		get
		{
			return Cq6mKRYmnJo;
		}
	}

	public SectionItemData SelectedQuickColumnSection
	{
		get
		{
			return bI3mKJ2SUTm;
		}
		set
		{
			bI3mKJ2SUTm = value;
			OnPropertyChanged("SelectedQuickColumnSection");
			if (value != null && value.B > 0.0 && value.H > 0.0)
			{
				ColumnB = value.B;
				ColumnH = value.H;
			}
		}
	}

	public SectionItemData SelectedQuickBeamSection
	{
		get
		{
			return lu0mKDTuGKj;
		}
		set
		{
			lu0mKDTuGKj = value;
			OnPropertyChanged("SelectedQuickBeamSection");
			if (value != null && value.B > 0.0 && value.H > 0.0)
			{
				BeamB = value.B;
				BeamH = value.H;
			}
		}
	}

	public SectionItemData SelectedQuickSlabSection
	{
		get
		{
			return ukpmKbmk81I;
		}
		set
		{
			ukpmKbmk81I = value;
			OnPropertyChanged("SelectedQuickSlabSection");
			if (value != null && value.H > 0.0)
			{
				SlabThickness = value.H;
			}
		}
	}

	public SectionItemData SelectedDefinedSection
	{
		get
		{
			return NTEmKvxvrTP;
		}
		set
		{
			NTEmKvxvrTP = value;
			OnPropertyChanged("SelectedDefinedSection");
		}
	}

	public MaterialItemData SelectedDefinedMaterial
	{
		get
		{
			return GYHmKBRJ2pA;
		}
		set
		{
			GYHmKBRJ2pA = value;
			OnPropertyChanged("SelectedDefinedMaterial");
		}
	}

	public string SelectedSlabOccupancy
	{
		get
		{
			return rLimKGTmX9m;
		}
		set
		{
			rLimKGTmX9m = value;
			OnPropertyChanged("SelectedSlabOccupancy");
			pmemg89DMmE();
		}
	}

	public ObservableCollection<string> SlabOccupancies
	{
		[CompilerGenerated]
		get
		{
			return dU5mKhWdy5D;
		}
	}

	public double DefaultWallLoad
	{
		get
		{
			return x1cmKw1xyxg;
		}
		set
		{
			x1cmKw1xyxg = value;
			OnPropertyChanged("DefaultWallLoad");
			if (Model != null)
			{
				Model.DefaultWallLoad = value;
			}
		}
	}

	public string SelectedWindZone
	{
		get
		{
			return QfdmKQkeQbY;
		}
		set
		{
			QfdmKQkeQbY = value;
			OnPropertyChanged("SelectedWindZone");
			ujhmgWQhimm();
		}
	}

	public ObservableCollection<string> WindZones
	{
		[CompilerGenerated]
		get
		{
			return mIqmK6cKylK;
		}
	}

	public string SelectedTerrainType
	{
		get
		{
			return MbQmKr7ipZf;
		}
		set
		{
			MbQmKr7ipZf = value;
			OnPropertyChanged("SelectedTerrainType");
			ujhmgWQhimm();
		}
	}

	public ObservableCollection<string> TerrainTypes
	{
		[CompilerGenerated]
		get
		{
			return C1rmKXFxP3o;
		}
	}

	public ObservableCollection<WindStoryLoad> WindStoryLoadsList
	{
		get
		{
			return mDlmK0Eirah;
		}
		set
		{
			mDlmK0Eirah = value;
			OnPropertyChanged("WindStoryLoadsList");
		}
	}

	public bool ShowGrids
	{
		get
		{
			return LagmK2HOcHK;
		}
		set
		{
			LagmK2HOcHK = value;
			OnPropertyChanged("ShowGrids");
			ItkmgKfcPB3();
		}
	}

	public bool ShowColumns
	{
		get
		{
			return KNtmKfHwmNo;
		}
		set
		{
			KNtmKfHwmNo = value;
			OnPropertyChanged("ShowColumns");
			ItkmgKfcPB3();
		}
	}

	public bool ShowBeams
	{
		get
		{
			return TeDmKI8gJ66;
		}
		set
		{
			TeDmKI8gJ66 = value;
			OnPropertyChanged("ShowBeams");
			ItkmgKfcPB3();
		}
	}

	public bool ShowWalls
	{
		get
		{
			return cqLmKyWU45j;
		}
		set
		{
			cqLmKyWU45j = value;
			OnPropertyChanged("ShowWalls");
			ItkmgKfcPB3();
		}
	}

	public bool ShowSlabs
	{
		get
		{
			return bT9mKSH6Vhv;
		}
		set
		{
			bT9mKSH6Vhv = value;
			OnPropertyChanged("ShowSlabs");
			ItkmgKfcPB3();
		}
	}

	public bool ShowOpenings
	{
		get
		{
			return SWkmKWAZyP7;
		}
		set
		{
			SWkmKWAZyP7 = value;
			OnPropertyChanged("ShowOpenings");
			ItkmgKfcPB3();
		}
	}

	public bool ShowFootings
	{
		get
		{
			return AM3mK85U94h;
		}
		set
		{
			AM3mK85U94h = value;
			OnPropertyChanged("ShowFootings");
			ItkmgKfcPB3();
		}
	}

	public bool ShowWindLoads
	{
		get
		{
			return kJSmK5hsUq3;
		}
		set
		{
			kJSmK5hsUq3 = value;
			OnPropertyChanged("ShowWindLoads");
			ItkmgKfcPB3();
		}
	}

	public bool ShowDimensions
	{
		get
		{
			return rcemKuCoZCL;
		}
		set
		{
			rcemKuCoZCL = value;
			OnPropertyChanged("ShowDimensions");
			ItkmgKfcPB3();
		}
	}

	public bool ShowLabels
	{
		get
		{
			return o0QmK1ZpaDE;
		}
		set
		{
			o0QmK1ZpaDE = value;
			OnPropertyChanged("ShowLabels");
			ItkmgKfcPB3();
		}
	}

	public bool ShowSections
	{
		get
		{
			return RT3mK7wVCb1;
		}
		set
		{
			RT3mK7wVCb1 = value;
			OnPropertyChanged("ShowSections");
			ItkmgKfcPB3();
		}
	}

	public bool ShowColumnLabels
	{
		get
		{
			return yn9mKOivJkS;
		}
		set
		{
			yn9mKOivJkS = value;
			OnPropertyChanged("ShowColumnLabels");
			ItkmgKfcPB3();
		}
	}

	public bool ShowColumnSections
	{
		get
		{
			return Kq0mKqJe3OY;
		}
		set
		{
			Kq0mKqJe3OY = value;
			OnPropertyChanged("ShowColumnSections");
			ItkmgKfcPB3();
		}
	}

	public bool ShowBeamLabels
	{
		get
		{
			return xgkmKgqDqMj;
		}
		set
		{
			xgkmKgqDqMj = value;
			OnPropertyChanged("ShowBeamLabels");
			ItkmgKfcPB3();
		}
	}

	public bool ShowBeamSections
	{
		get
		{
			return RbPmKarAsbC;
		}
		set
		{
			RbPmKarAsbC = value;
			OnPropertyChanged("ShowBeamSections");
			ItkmgKfcPB3();
		}
	}

	public bool ShowSlabLabels
	{
		get
		{
			return XuimKKmAbQF;
		}
		set
		{
			XuimKKmAbQF = value;
			OnPropertyChanged("ShowSlabLabels");
			ItkmgKfcPB3();
		}
	}

	public bool ShowSlabSections
	{
		get
		{
			return OknmKELYkKa;
		}
		set
		{
			OknmKELYkKa = value;
			OnPropertyChanged("ShowSlabSections");
			ItkmgKfcPB3();
		}
	}

	public double LoadSDL
	{
		get
		{
			return y9HmK4Vkeih;
		}
		set
		{
			y9HmK4Vkeih = value;
			OnPropertyChanged("LoadSDL");
		}
	}

	public double LoadLIVE
	{
		get
		{
			return J1umKo685uv;
		}
		set
		{
			J1umKo685uv = value;
			OnPropertyChanged("LoadLIVE");
		}
	}

	public double LoadWALL
	{
		get
		{
			return sVqmKkgtq7U;
		}
		set
		{
			sVqmKkgtq7U = value;
			OnPropertyChanged("LoadWALL");
		}
	}

	public bool ShowLoadSDL
	{
		get
		{
			return Wm4mKAcCgy4;
		}
		set
		{
			Wm4mKAcCgy4 = value;
			OnPropertyChanged("ShowLoadSDL");
			ItkmgKfcPB3();
		}
	}

	public bool ShowLoadLIVE
	{
		get
		{
			return RrxmKFM0dfT;
		}
		set
		{
			RrxmKFM0dfT = value;
			OnPropertyChanged("ShowLoadLIVE");
			ItkmgKfcPB3();
		}
	}

	public bool ShowLoadWALL
	{
		get
		{
			return ftAmKYubbrA;
		}
		set
		{
			ftAmKYubbrA = value;
			OnPropertyChanged("ShowLoadWALL");
			ItkmgKfcPB3();
		}
	}

	public bool ShowLoadWIND
	{
		get
		{
			return oP9mKdpcmHI;
		}
		set
		{
			oP9mKdpcmHI = value;
			OnPropertyChanged("ShowLoadWIND");
			ItkmgKfcPB3();
		}
	}

	public bool ShowWindXDon
	{
		get
		{
			return MBEmKplQ8LM;
		}
		set
		{
			MBEmKplQ8LM = value;
			OnPropertyChanged("ShowWindXDon");
			ItkmgKfcPB3();
		}
	}

	public bool ShowWindXHut
	{
		get
		{
			return ONSmKtDZSUL;
		}
		set
		{
			ONSmKtDZSUL = value;
			OnPropertyChanged("ShowWindXHut");
			ItkmgKfcPB3();
		}
	}

	public bool ShowWindYDon
	{
		get
		{
			return wKImKzZVfF4;
		}
		set
		{
			wKImKzZVfF4 = value;
			OnPropertyChanged("ShowWindYDon");
			ItkmgKfcPB3();
		}
	}

	public bool ShowWindYHut
	{
		get
		{
			return GmRmEVu4yNj;
		}
		set
		{
			GmRmEVu4yNj = value;
			OnPropertyChanged("ShowWindYHut");
			ItkmgKfcPB3();
		}
	}

	public LoadPatternNames LoadCasesConfig
	{
		[CompilerGenerated]
		get
		{
			return yjYmEn2Z9uW;
		}
		[CompilerGenerated]
		set
		{
			yjYmEn2Z9uW = value;
		}
	}

	public ObservableCollection<LoadComboDefinitionItem> LoadCombosList
	{
		[CompilerGenerated]
		get
		{
			return cl5mEsmdn8V;
		}
		[CompilerGenerated]
		set
		{
			cl5mEsmdn8V = value;
		}
	}

	public ObservableCollection<NamedLoadItem> WallLoadPresets
	{
		[CompilerGenerated]
		get
		{
			return kSFmEHqOg2K;
		}
		[CompilerGenerated]
		set
		{
			kSFmEHqOg2K = value;
		}
	}

	public ObservableCollection<FloorLoadItem> SlabLoadPresets
	{
		[CompilerGenerated]
		get
		{
			return WgQmEUXRBc0;
		}
		[CompilerGenerated]
		set
		{
			WgQmEUXRBc0 = value;
		}
	}

	public NamedLoadItem SelectedWallLoadPreset
	{
		get
		{
			return K4imELd6oLD;
		}
		set
		{
			K4imELd6oLD = value;
			OnPropertyChanged("SelectedWallLoadPreset");
		}
	}

	public FloorLoadItem SelectedSlabLoadPreset
	{
		get
		{
			return ewAmEC29LtK;
		}
		set
		{
			ewAmEC29LtK = value;
			OnPropertyChanged("SelectedSlabLoadPreset");
		}
	}

	public bool IsPlanViewMode
	{
		get
		{
			return GbSmEiObfWJ;
		}
		set
		{
			GbSmEiObfWJ = value;
			if (value)
			{
				z93mEe93CuA = false;
			}
			OnPropertyChanged("IsPlanViewMode");
			OnPropertyChanged("IsElevationViewMode");
			ItkmgKfcPB3();
		}
	}

	public bool IsElevationViewMode
	{
		get
		{
			return z93mEe93CuA;
		}
		set
		{
			z93mEe93CuA = value;
			if (value)
			{
				GbSmEiObfWJ = false;
			}
			OnPropertyChanged("IsElevationViewMode");
			OnPropertyChanged("IsPlanViewMode");
			ItkmgKfcPB3();
		}
	}

	public string SelectedElevationGrid
	{
		get
		{
			return ReSmElGbDAK;
		}
		set
		{
			ReSmElGbDAK = value;
			OnPropertyChanged("SelectedElevationGrid");
			ItkmgKfcPB3();
		}
	}

	public ObservableCollection<string> ElevationGridsList
	{
		[CompilerGenerated]
		get
		{
			return FvnmEMGqOE7;
		}
		[CompilerGenerated]
		set
		{
			FvnmEMGqOE7 = value;
		}
	}

	public ObservableCollection<string> StoryNamesList
	{
		get
		{
			return y14mE9VffoP;
		}
		set
		{
			y14mE9VffoP = value;
			OnPropertyChanged("StoryNamesList");
		}
	}

	public string SelectedPlanStoryName
	{
		get
		{
			return o64mExpNw5O;
		}
		set
		{
			o64mExpNw5O = value;
			OnPropertyChanged("SelectedPlanStoryName");
			ItkmgKfcPB3();
		}
	}

	public int SelectedElementCount
	{
		get
		{
			return bWsmEmiwtex;
		}
		set
		{
			bWsmEmiwtex = value;
			OnPropertyChanged("SelectedElementCount");
		}
	}

	public ObservableCollection<EtabsSectionGroupItem> ColumnSummaryList
	{
		[CompilerGenerated]
		get
		{
			return QRXmEjObcuo;
		}
		[CompilerGenerated]
		set
		{
			QRXmEjObcuo = value;
		}
	}

	public ObservableCollection<EtabsSectionGroupItem> BeamSummaryList
	{
		[CompilerGenerated]
		get
		{
			return EqvmENKarog;
		}
		[CompilerGenerated]
		set
		{
			EqvmENKarog = value;
		}
	}

	public ObservableCollection<EtabsSectionGroupItem> SlabSummaryList
	{
		[CompilerGenerated]
		get
		{
			return ACkmEcDHwAf;
		}
		[CompilerGenerated]
		set
		{
			ACkmEcDHwAf = value;
		}
	}

	public ObservableCollection<EtabsSectionGroupItem> SectionSummaryList
	{
		[CompilerGenerated]
		get
		{
			return tgImETCHOFH;
		}
		[CompilerGenerated]
		set
		{
			tgImETCHOFH = value;
		}
	}

	public ObservableCollection<EtabsElementItem> AllMembersList
	{
		[CompilerGenerated]
		get
		{
			return XCJmE3DLSs9;
		}
		[CompilerGenerated]
		set
		{
			XCJmE3DLSs9 = value;
		}
	}

	public ObservableCollection<string> ExistingSectionsList
	{
		[CompilerGenerated]
		get
		{
			return kYsmEZA94St;
		}
		[CompilerGenerated]
		set
		{
			kYsmEZA94St = value;
		}
	}

	public ObservableCollection<string> RevitColumnFamilies
	{
		get
		{
			return DA8mEPOg822;
		}
		set
		{
			DA8mEPOg822 = value;
			OnPropertyChanged("RevitColumnFamilies");
		}
	}

	public string SelectedColumnFamily
	{
		get
		{
			return zL5mER2sQap;
		}
		set
		{
			zL5mER2sQap = value;
			OnPropertyChanged("SelectedColumnFamily");
		}
	}

	public ObservableCollection<string> RevitBeamFamilies
	{
		get
		{
			return PLOmEJM8KFG;
		}
		set
		{
			PLOmEJM8KFG = value;
			OnPropertyChanged("RevitBeamFamilies");
		}
	}

	public string SelectedBeamFamily
	{
		get
		{
			return dgcmEDbtLli;
		}
		set
		{
			dgcmEDbtLli = value;
			OnPropertyChanged("SelectedBeamFamily");
		}
	}

	public ObservableCollection<string> RevitFloorTypes
	{
		get
		{
			return ag4mEbKxX3y;
		}
		set
		{
			ag4mEbKxX3y = value;
			OnPropertyChanged("RevitFloorTypes");
		}
	}

	public string SelectedFloorType
	{
		get
		{
			return IxumEv3lXhR;
		}
		set
		{
			IxumEv3lXhR = value;
			OnPropertyChanged("SelectedFloorType");
		}
	}

	public string SelectedFilterSection
	{
		get
		{
			return vWUmEBSiqRp;
		}
		set
		{
			vWUmEBSiqRp = value;
			OnPropertyChanged("SelectedFilterSection");
		}
	}

	public double ChangeB
	{
		get
		{
			return ThWmEGWCVZM;
		}
		set
		{
			ThWmEGWCVZM = value;
			OnPropertyChanged("ChangeB");
		}
	}

	public double ChangeH
	{
		get
		{
			return R2qmEhDIS2y;
		}
		set
		{
			R2qmEhDIS2y = value;
			OnPropertyChanged("ChangeH");
		}
	}

	public double ChangeRotation
	{
		get
		{
			return G48mEwC4iIf;
		}
		set
		{
			G48mEwC4iIf = value;
			OnPropertyChanged("ChangeRotation");
		}
	}

	public ICommand ExportEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return mVamEQPwaWu;
		}
	}

	public ICommand ExportRobotCommand
	{
		[CompilerGenerated]
		get
		{
			return NpvmE6jdGyB;
		}
	}

	public ICommand CreateRevitModelCommand
	{
		[CompilerGenerated]
		get
		{
			return PF3mEr7IwEM;
		}
	}

	public ICommand SaveTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return PlvmEXdD3MG;
		}
	}

	public ICommand LoadTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return TopmE0pyMhQ;
		}
	}

	public ICommand ResetViewCommand
	{
		[CompilerGenerated]
		get
		{
			return AQhmE2F5XSb;
		}
	}

	public ICommand BatchChangeSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return iexmEfhVLWg;
		}
	}

	public ICommand ApplySelectedSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return v9LmEI8seQo;
		}
	}

	public ICommand SelectBySectionCommand
	{
		[CompilerGenerated]
		get
		{
			return re9mEyjbqch;
		}
	}

	public ICommand ApplySectionToFilterSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return J5tmESsuB9G;
		}
	}

	public ICommand ApplyGlobalLoadsCommand
	{
		[CompilerGenerated]
		get
		{
			return r6imEWQ2Ceg;
		}
	}

	public ICommand AssignLocalLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return TxYmE84aRaL;
		}
	}

	public ICommand AssignWallLoadToSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return AoUmE53HuoQ;
		}
	}

	public ICommand AssignSlabLoadToSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return lZJmEu1DOUT;
		}
	}

	public ICommand ClearSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return Sp8mE1WPpIG;
		}
	}

	public DrawingToolMode CurrentDrawingTool
	{
		get
		{
			return XJImE77ScfY;
		}
		set
		{
			XJImE77ScfY = value;
			OnPropertyChanged("CurrentDrawingTool");
		}
	}

	public double BeamOffsetDistance
	{
		get
		{
			return IfSmEO297nl;
		}
		set
		{
			IfSmEO297nl = value;
			OnPropertyChanged("BeamOffsetDistance");
		}
	}

	public ObservableCollection<LineSegment3DData> ReferenceLines
	{
		[CompilerGenerated]
		get
		{
			return QdomEqHpUWv;
		}
		[CompilerGenerated]
		set
		{
			QdomEqHpUWv = value;
		}
	}

	public ObservableCollection<NamedPoint3D> ReferencePoints
	{
		[CompilerGenerated]
		get
		{
			return WQMmEglm8am;
		}
		[CompilerGenerated]
		set
		{
			WQMmEglm8am = value;
		}
	}

	public bool EnableSnapGrid
	{
		get
		{
			return eYKmEak8Gxj;
		}
		set
		{
			eYKmEak8Gxj = value;
			OnPropertyChanged("EnableSnapGrid");
		}
	}

	public bool EnableSnapEndpoint
	{
		get
		{
			return cvomEKrYXVl;
		}
		set
		{
			cvomEKrYXVl = value;
			OnPropertyChanged("EnableSnapEndpoint");
		}
	}

	public bool EnableSnapMidpoint
	{
		get
		{
			return qMrmEE59U18;
		}
		set
		{
			qMrmEE59U18 = value;
			OnPropertyChanged("EnableSnapMidpoint");
		}
	}

	public bool EnableSnapIntersection
	{
		get
		{
			return KrnmE4paRR4;
		}
		set
		{
			KrnmE4paRR4 = value;
			OnPropertyChanged("EnableSnapIntersection");
		}
	}

	public bool EnableSnapCenter
	{
		get
		{
			return qI5mEoKBaEk;
		}
		set
		{
			qI5mEoKBaEk = value;
			OnPropertyChanged("EnableSnapCenter");
		}
	}

	public bool EnableSnapPerpendicular
	{
		get
		{
			return XXmmEkLJ4ib;
		}
		set
		{
			XXmmEkLJ4ib = value;
			OnPropertyChanged("EnableSnapPerpendicular");
		}
	}

	public bool EnableSnapOrtho
	{
		get
		{
			return uBrmEA0Wxl7;
		}
		set
		{
			uBrmEA0Wxl7 = value;
			OnPropertyChanged("EnableSnapOrtho");
		}
	}

	public bool EnableSnapNearest
	{
		get
		{
			return kElmEFSIXFF;
		}
		set
		{
			kElmEFSIXFF = value;
			OnPropertyChanged("EnableSnapNearest");
		}
	}

	public ICommand UndoCommand
	{
		get
		{
			if (OTLmEp8pqjn == null)
			{
				OTLmEp8pqjn = new RelayCommand((object object_2) =>
				{
					sXPmgGT9vx2();
				});
			}
			return OTLmEp8pqjn;
		}
	}

	public ICommand RedoCommand
	{
		get
		{
			if (K5jmEt23aBN == null)
			{
				K5jmEt23aBN = new RelayCommand((object object_2) =>
				{
					Yo6mghl60IZ();
				});
			}
			return K5jmEt23aBN;
		}
	}

	public ICommand SetDrawingToolCommand
	{
		get
		{
			if (eXZmEzE0aKb == null)
			{
				eXZmEzE0aKb = new RelayCommand((object object_2) =>
				{
					DrawingToolMode result;
					if (object_2 is DrawingToolMode currentDrawingTool)
					{
						CurrentDrawingTool = currentDrawingTool;
					}
					else if (object_2 is string value && Enum.TryParse<DrawingToolMode>(value, out result))
					{
						CurrentDrawingTool = result;
					}
				});
			}
			return eXZmEzE0aKb;
		}
	}

	public ICommand DeleteSelectedElementsCommand
	{
		get
		{
			if (Q9Am4VSa4u0 == null)
			{
				Q9Am4VSa4u0 = new RelayCommand((object object_2) =>
				{
					pLqmguqfZC8();
				});
			}
			return Q9Am4VSa4u0;
		}
	}

	public ICommand ClearRefObjectsCommand
	{
		get
		{
			if (dRgm4nTkUtA == null)
			{
				dRgm4nTkUtA = new RelayCommand((object object_2) =>
				{
					ReferenceLines.Clear();
					ReferencePoints.Clear();
					ItkmgKfcPB3();
				});
			}
			return dRgm4nTkUtA;
		}
	}

	public ICommand AddWallPresetCommand
	{
		get
		{
			if (iqHm4sWNV5q == null)
			{
				iqHm4sWNV5q = new RelayCommand((object object_2) =>
				{
					vc3mgwPly1y();
				});
			}
			return iqHm4sWNV5q;
		}
	}

	public ICommand AddSlabPresetCommand
	{
		get
		{
			if (OvHm4Hgd9Fg == null)
			{
				OvHm4Hgd9Fg = new RelayCommand((object object_2) =>
				{
					SQ4mgQM7A1U();
				});
			}
			return OvHm4Hgd9Fg;
		}
	}

	public ICommand AddXGridCommand
	{
		[CompilerGenerated]
		get
		{
			return iL4m4UcTxIu;
		}
	}

	public ICommand DeleteXGridCommand
	{
		[CompilerGenerated]
		get
		{
			return nqFm4LLSfUQ;
		}
	}

	public ICommand AddYGridCommand
	{
		[CompilerGenerated]
		get
		{
			return Blrm4CYPpMR;
		}
	}

	public ICommand DeleteYGridCommand
	{
		[CompilerGenerated]
		get
		{
			return nP1m4iWVaDE;
		}
	}

	public ICommand AddStoryCommand
	{
		[CompilerGenerated]
		get
		{
			return KEUm4etfWFC;
		}
	}

	public ICommand DuplicateStoryCommand
	{
		[CompilerGenerated]
		get
		{
			return FYMm4lRVd9d;
		}
	}

	public ICommand DeleteStoryCommand
	{
		[CompilerGenerated]
		get
		{
			return M3Jm4MsiFbZ;
		}
	}

	public ICommand AddSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return wiRm498JXZp;
		}
	}

	public ICommand DeleteSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return Ci8m4xpfKmP;
		}
	}

	public ICommand AddMaterialCommand
	{
		[CompilerGenerated]
		get
		{
			return WF9m4mJMC7o;
		}
	}

	public ICommand DeleteMaterialCommand
	{
		[CompilerGenerated]
		get
		{
			return bLlm4jsdFrW;
		}
	}

	public List<object> SelectedElements
	{
		get
		{
			return AA3m4NZUQxA;
		}
		set
		{
			AA3m4NZUQxA = value;
			OnPropertyChanged("SelectedElements");
			SelectedElementCount = AA3m4NZUQxA?.Count ?? 0;
		}
	}

	public event Action OnCanvasRedrawRequested
	{
		[CompilerGenerated]
		add
		{
			Action action = klym4cEQSpn;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref klym4cEQSpn, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = klym4cEQSpn;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref klym4cEQSpn, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void oMvmgBIyl67()
	{
		if (Model == null)
		{
			return;
		}
		try
		{
			string text = JsonConvert.SerializeObject(Model);
			if (kLcmEY7ZWrF.Count <= 0 || !(kLcmEY7ZWrF.Peek() == text))
			{
				kLcmEY7ZWrF.Push(text);
				unHmEdr65Oh.Clear();
			}
		}
		catch
		{
		}
	}

	public void sXPmgGT9vx2()
	{
		if (kLcmEY7ZWrF.Count == 0 || Model == null)
		{
			return;
		}
		try
		{
			string text = JsonConvert.SerializeObject(Model);
			unHmEdr65Oh.Push(text);
			string text2 = kLcmEY7ZWrF.Pop();
			while (kLcmEY7ZWrF.Count > 0 && text2 == text)
			{
				text2 = kLcmEY7ZWrF.Pop();
			}
			StructuralModel3D structuralModel3D = JsonConvert.DeserializeObject<StructuralModel3D>(text2);
			if (structuralModel3D != null)
			{
				Model = structuralModel3D;
				utSmgSin6PP();
				ItkmgKfcPB3();
			}
		}
		catch
		{
		}
	}

	public void Yo6mghl60IZ()
	{
		if (unHmEdr65Oh.Count == 0 || Model == null)
		{
			return;
		}
		try
		{
			string text = JsonConvert.SerializeObject(Model);
			kLcmEY7ZWrF.Push(text);
			string text2 = unHmEdr65Oh.Pop();
			while (unHmEdr65Oh.Count > 0 && text2 == text)
			{
				text2 = unHmEdr65Oh.Pop();
			}
			StructuralModel3D structuralModel3D = JsonConvert.DeserializeObject<StructuralModel3D>(text2);
			if (structuralModel3D != null)
			{
				Model = structuralModel3D;
				utSmgSin6PP();
				ItkmgKfcPB3();
			}
		}
		catch
		{
		}
	}

	private void vc3mgwPly1y()
	{
		NamedLoadItem pZyRgsmOtTCoSJgNRjV4 = new NamedLoadItem
		{
			Name = $"Tường Mới {WallLoadPresets.Count + 1}",
			LoadValue = 2.5
		};
		WallLoadPresets.Add(pZyRgsmOtTCoSJgNRjV4);
		SelectedWallLoadPreset = pZyRgsmOtTCoSJgNRjV4;
	}

	private void SQ4mgQM7A1U()
	{
		FloorLoadItem floorLoadItem2 = new FloorLoadItem
		{
			Name = $"Công Năng Mới {SlabLoadPresets.Count + 1}",
			SDL = 1.5,
			LIVE = 2.0
		};
		SlabLoadPresets.Add(floorLoadItem2);
		SelectedSlabLoadPreset = floorLoadItem2;
	}

	public ModelEtabsViewModel(Document document_1, ExternalEvent externalEvent_1 = null, ModelEtabsRevitBuilderHandler modelEtabsRevitBuilderHandler_1 = null)
	{
		Doc = document_1;
		z6Sm4TXb1yE = externalEvent_1;
		XkTm43OJ1ph = modelEtabsRevitBuilderHandler_1;
		Model = new StructuralModel3D();
		UbEmasprfZ8();
		mVamEQPwaWu = new RelayCommand((object object_2) =>
		{
			ExecuteExportEtabs();
		});
		NpvmE6jdGyB = new RelayCommand((object object_2) =>
		{
			ExecuteExportRobot();
		});
		PF3mEr7IwEM = new RelayCommand((object object_2) =>
		{
			mclmgE3eK2R();
		});
		PlvmEXdD3MG = new RelayCommand((object object_2) =>
		{
			Hl1mg4y4qyW();
		});
		TopmE0pyMhQ = new RelayCommand((object object_2) =>
		{
			rBwmgoeP5Xk();
		});
		AQhmE2F5XSb = new RelayCommand((object object_2) =>
		{
			ItkmgKfcPB3();
		});
		iexmEfhVLWg = new RelayCommand((object object_2) =>
		{
			iwlmgkPK0O8();
		});
		v9LmEI8seQo = new RelayCommand((object object_2) =>
		{
			Y73mgAXRmpf();
		});
		re9mEyjbqch = new RelayCommand((object object_2) =>
		{
			laNmgFLh0mi();
		});
		J5tmESsuB9G = new RelayCommand((object object_2) =>
		{
			WTTmgYAZMs0();
		});
		r6imEWQ2Ceg = new RelayCommand((object object_2) =>
		{
			rsimgpK3OqE();
		});
		TxYmE84aRaL = new RelayCommand((object object_2) =>
		{
			kZ1maVhjKRP();
		});
		AoUmE53HuoQ = new RelayCommand((object object_2) =>
		{
			HR7mgtsPqxC();
		});
		lZJmEu1DOUT = new RelayCommand((object object_2) =>
		{
			mrWmgzmEoRK();
		});
		Sp8mE1WPpIG = new RelayCommand((object object_2) =>
		{
			BK5manBThhA();
		});
		iL4m4UcTxIu = new RelayCommand((object object_2) =>
		{
			mjKmaCD3aoS();
		});
		nqFm4LLSfUQ = new RelayCommand((object object_2) =>
		{
			Ly4mai2eXKD();
		});
		Blrm4CYPpMR = new RelayCommand((object object_2) =>
		{
			J6BmaeQp5Dw();
		});
		nP1m4iWVaDE = new RelayCommand((object object_2) =>
		{
			mfsmalvgBPY();
		});
		KEUm4etfWFC = new RelayCommand((object object_2) =>
		{
			HM1maMN3QBj();
		});
		FYMm4lRVd9d = new RelayCommand((object object_2) =>
		{
			sdbmaxyoaIS();
		});
		M3Jm4MsiFbZ = new RelayCommand((object object_2) =>
		{
			VCEma9Cb4iW();
		});
		wiRm498JXZp = new RelayCommand((object object_2) =>
		{
			y7cmamSG6ik();
		});
		Ci8m4xpfKmP = new RelayCommand((object object_2) =>
		{
			Lk1majWEOo1();
		});
		WF9m4mJMC7o = new RelayCommand((object object_2) =>
		{
			NXVmaNbLQk4();
		});
		bLlm4jsdFrW = new RelayCommand((object object_2) =>
		{
			ajLmac5KeEg();
		});
		oAcmaUVqgs2();
		WallLoadPresets.Clear();
		WallLoadPresets.Add(new NamedLoadItem
		{
			Name = "Tường 200 gạch ống",
			LoadValue = 3.5
		});
		WallLoadPresets.Add(new NamedLoadItem
		{
			Name = "Tường 100 gạch ống",
			LoadValue = 1.8
		});
		WallLoadPresets.Add(new NamedLoadItem
		{
			Name = "Tường thu hồi / Lan can",
			LoadValue = 1.2
		});
		WallLoadPresets.Add(new NamedLoadItem
		{
			Name = "Lan can kính / Nhẹ",
			LoadValue = 0.5
		});
		SelectedWallLoadPreset = WallLoadPresets.FirstOrDefault();
		SlabLoadPresets.Clear();
		SlabLoadPresets.Add(new FloorLoadItem
		{
			Name = "Sàn Văn phòng (TT: 1.2 / HT: 2.0)",
			SDL = 1.2,
			LIVE = 2.0
		});
		SlabLoadPresets.Add(new FloorLoadItem
		{
			Name = "Sàn Hành lang (TT: 1.2 / HT: 3.0)",
			SDL = 1.2,
			LIVE = 3.0
		});
		SlabLoadPresets.Add(new FloorLoadItem
		{
			Name = "Sàn Vệ sinh (TT: 2.0 / HT: 1.5)",
			SDL = 2.0,
			LIVE = 1.5
		});
		SlabLoadPresets.Add(new FloorLoadItem
		{
			Name = "Sàn Mái (TT: 1.5 / HT: 0.75)",
			SDL = 1.5,
			LIVE = 0.75
		});
		SelectedSlabLoadPreset = SlabLoadPresets.FirstOrDefault();
		LoadCombosList.Add(new LoadComboDefinitionItem
		{
			Name = "COMB1",
			ComboType = "Linear Add",
			Formula = "1.1*DEAD + 1.1*SDL + 1.2*LIVE"
		});
		LoadCombosList.Add(new LoadComboDefinitionItem
		{
			Name = "COMB2",
			ComboType = "Linear Add",
			Formula = "1.1*DEAD + 1.1*SDL + 1.2*LIVE + 1.2*WINX"
		});
		LoadCombosList.Add(new LoadComboDefinitionItem
		{
			Name = "COMB3",
			ComboType = "Linear Add",
			Formula = "1.1*DEAD + 1.1*SDL + 1.2*LIVE - 1.2*WINX"
		});
		LoadCombosList.Add(new LoadComboDefinitionItem
		{
			Name = "COMB4",
			ComboType = "Linear Add",
			Formula = "1.1*DEAD + 1.1*SDL + 1.2*LIVE + 1.2*WINY"
		});
		LoadCombosList.Add(new LoadComboDefinitionItem
		{
			Name = "COMB5",
			ComboType = "Linear Add",
			Formula = "1.1*DEAD + 1.1*SDL + 1.2*LIVE - 1.2*WINY"
		});
		LoadCombosList.Add(new LoadComboDefinitionItem
		{
			Name = "COMB6",
			ComboType = "Linear Add",
			Formula = "1.1*DEAD + 1.1*SDL + 0.9*LIVE + 0.9*WINX"
		});
		LoadCombosList.Add(new LoadComboDefinitionItem
		{
			Name = "COMB_BAO",
			ComboType = "Envelope",
			Formula = "COMB1..COMB6"
		});
		StructuralModel3D structuralModel3D = ModelEtabsDataStorage.WCimqa4OYoJ(document_1);
		if (structuralModel3D == null)
		{
			VMTmg695RQs();
			return;
		}
		Model = structuralModel3D;
		e8rmaHvWdC6();
	}

	public void VMTmg695RQs()
	{
		if (Model == null)
		{
			Model = new StructuralModel3D();
		}
		Model.XGrids.Clear();
		double num = 0.0;
		Model.XGrids.Add(new GridAxisData
		{
			Name = "1",
			Spacing = 0.0,
			Position = num,
			IsXAxis = true
		});
		string[] array = XGridSpacingsText.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
		int num2 = 2;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (double.TryParse(array2[i].Trim(), out var result) && !(result <= 0.0))
			{
				num += result;
				Model.XGrids.Add(new GridAxisData
				{
					Name = num2.ToString(),
					Spacing = result,
					Position = num,
					IsXAxis = true
				});
				num2++;
			}
		}
		Model.YGrids.Clear();
		double num3 = 0.0;
		Model.YGrids.Add(new GridAxisData
		{
			Name = "A",
			Spacing = 0.0,
			Position = num3,
			IsXAxis = false
		});
		string[] array3 = YGridSpacingsText.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
		char c = 'B';
		array2 = array3;
		for (int i = 0; i < array2.Length; i++)
		{
			if (double.TryParse(array2[i].Trim(), out var result2) && !(result2 <= 0.0))
			{
				num3 += result2;
				Model.YGrids.Add(new GridAxisData
				{
					Name = c.ToString(),
					Spacing = result2,
					Position = num3,
					IsXAxis = false
				});
				c = (char)(c + 1);
			}
		}
		T5xm4ZPR2yR = true;
		try
		{
			XGridsList.Clear();
			foreach (GridAxisData xGrid in Model.XGrids)
			{
				XGridsList.Add(xGrid);
			}
			YGridsList.Clear();
			foreach (GridAxisData yGrid in Model.YGrids)
			{
				YGridsList.Add(yGrid);
			}
			Model.Stories.Clear();
			StoryNamesList.Clear();
			StoriesList.Clear();
			double num4 = 0.0;
			StoryLevelData item = new StoryLevelData
			{
				Name = "Base",
				Height = 0.0,
				Elevation = num4,
				Index = 0
			};
			Model.Stories.Add(item);
			StoryNamesList.Add("Base");
			StoriesList.Add(item);
			for (int j = 1; j <= NumberOfStories; j++)
			{
				double num5 = ((j != 1) ? TypicalStoryHeight : BaseStoryHeight);
				num4 += num5;
				string text = "Tầng " + j;
				StoryLevelData item2 = new StoryLevelData
				{
					Name = text,
					Height = num5,
					Elevation = num4,
					Index = j
				};
				Model.Stories.Add(item2);
				StoryNamesList.Add(text);
				StoriesList.Add(item2);
			}
			if (StoryNamesList.Count > 1)
			{
				SelectedPlanStoryName = StoryNamesList.Last();
			}
		}
		finally
		{
			T5xm4ZPR2yR = false;
		}
		pYAmgrqSlEI();
		utSmgSin6PP();
	}

	private void pYAmgrqSlEI()
	{
		XGridsList.CollectionChanged -= YrbmgXK2MGi;
		XGridsList.CollectionChanged += YrbmgXK2MGi;
		YGridsList.CollectionChanged -= YrbmgXK2MGi;
		YGridsList.CollectionChanged += YrbmgXK2MGi;
		StoriesList.CollectionChanged -= WU2mg0YnFW0;
		StoriesList.CollectionChanged += WU2mg0YnFW0;
		foreach (GridAxisData xGrids in XGridsList)
		{
			xGrids.PropertyChanged -= ddMmg2uo8sH;
			xGrids.PropertyChanged += ddMmg2uo8sH;
		}
		foreach (GridAxisData yGrids in YGridsList)
		{
			yGrids.PropertyChanged -= ddMmg2uo8sH;
			yGrids.PropertyChanged += ddMmg2uo8sH;
		}
		foreach (StoryLevelData stories in StoriesList)
		{
			stories.PropertyChanged -= T5FmgfdbbjL;
			stories.PropertyChanged += T5FmgfdbbjL;
		}
	}

	private void YrbmgXK2MGi(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (!T5xm4ZPR2yR)
		{
			MNTmgICfdQ2();
			pYAmgrqSlEI();
		}
	}

	private void WU2mg0YnFW0(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (!T5xm4ZPR2yR)
		{
			IZ5mgyfZ9aa();
			pYAmgrqSlEI();
		}
	}

	private void ddMmg2uo8sH(object sender, PropertyChangedEventArgs e)
	{
		if (!T5xm4ZPR2yR)
		{
			MNTmgICfdQ2();
		}
	}

	private void T5FmgfdbbjL(object sender, PropertyChangedEventArgs e)
	{
		if (!T5xm4ZPR2yR)
		{
			IZ5mgyfZ9aa();
		}
	}

	public void MNTmgICfdQ2()
	{
		T5xm4ZPR2yR = true;
		try
		{
			double num = 0.0;
			for (int i = 0; i < XGridsList.Count; i++)
			{
				if (i == 0)
				{
					XGridsList[i].Position = 0.0;
				}
				else
				{
					num += XGridsList[i].Spacing;
					XGridsList[i].Position = Math.Round(num, 3);
				}
				XGridsList[i].IsXAxis = true;
			}
			double num2 = 0.0;
			for (int j = 0; j < YGridsList.Count; j++)
			{
				if (j != 0)
				{
					num2 += YGridsList[j].Spacing;
					YGridsList[j].Position = Math.Round(num2, 3);
				}
				else
				{
					YGridsList[j].Position = 0.0;
				}
				YGridsList[j].IsXAxis = false;
			}
			Model.XGrids = XGridsList.ToList();
			Model.YGrids = YGridsList.ToList();
			utSmgSin6PP();
		}
		finally
		{
			T5xm4ZPR2yR = false;
		}
	}

	public void IZ5mgyfZ9aa()
	{
		T5xm4ZPR2yR = true;
		try
		{
			double num = 0.0;
			StoryNamesList.Clear();
			for (int i = 0; i < StoriesList.Count; i++)
			{
				StoriesList[i].Index = i;
				if (i != 0)
				{
					num += StoriesList[i].Height;
					StoriesList[i].Elevation = Math.Round(num, 3);
				}
				else
				{
					StoriesList[i].Elevation = 0.0;
				}
				StoryNamesList.Add(StoriesList[i].Name);
			}
			Model.Stories = StoriesList.ToList();
			if (StoryNamesList.Count > 0 && string.IsNullOrEmpty(SelectedPlanStoryName))
			{
				SelectedPlanStoryName = StoryNamesList.Last();
			}
			utSmgSin6PP();
		}
		finally
		{
			T5xm4ZPR2yR = false;
		}
	}

	public void utSmgSin6PP()
	{
		Model.Columns.Clear();
		Model.Beams.Clear();
		Model.Walls.Clear();
		Model.Slabs.Clear();
		Model.Footings.Clear();
		foreach (GridAxisData xGrid in Model.XGrids)
		{
			foreach (GridAxisData yGrid in Model.YGrids)
			{
				Model.Footings.Add(new FootingMember3D
				{
					Name = "F_" + xGrid.Name + yGrid.Name,
					CenterPoint = new Point3DData(xGrid.Position, yGrid.Position, 0.0),
					B = FootingB,
					L = FootingL,
					H = FootingH,
					IsFixedSupport = true
				});
			}
		}
		for (int i = 1; i < Model.Stories.Count; i++)
		{
			StoryLevelData storyLevelData = Model.Stories[i];
			StoryLevelData storyLevelData2 = Model.Stories[i - 1];
			foreach (GridAxisData xGrid2 in Model.XGrids)
			{
				foreach (GridAxisData yGrid2 in Model.YGrids)
				{
					Model.Columns.Add(new ColumnMember3D
					{
						Name = "C_" + xGrid2.Name + yGrid2.Name + "_" + storyLevelData.Name,
						BottomPoint = new Point3DData(xGrid2.Position, yGrid2.Position, storyLevelData2.Elevation),
						TopPoint = new Point3DData(xGrid2.Position, yGrid2.Position, storyLevelData.Elevation),
						B = ColumnB,
						H = ColumnH,
						Material = SelectedConcreteMaterial,
						StoryName = storyLevelData.Name
					});
				}
			}
			for (int j = 0; j < Model.YGrids.Count; j++)
			{
				GridAxisData gridAxisData = Model.YGrids[j];
				bool isEdgeBeam = j == 0 || j == Model.YGrids.Count - 1;
				for (int k = 0; k < Model.XGrids.Count - 1; k++)
				{
					GridAxisData gridAxisData2 = Model.XGrids[k];
					GridAxisData gridAxisData3 = Model.XGrids[k + 1];
					Model.Beams.Add(new BeamMember3D
					{
						Name = "DX_" + gridAxisData2.Name + "-" + gridAxisData3.Name + "_" + gridAxisData.Name + "_" + storyLevelData.Name,
						StartPoint = new Point3DData(gridAxisData2.Position, gridAxisData.Position, storyLevelData.Elevation),
						EndPoint = new Point3DData(gridAxisData3.Position, gridAxisData.Position, storyLevelData.Elevation),
						B = BeamB,
						H = BeamH,
						Material = SelectedConcreteMaterial,
						IsEdgeBeam = isEdgeBeam,
						StoryName = storyLevelData.Name
					});
				}
			}
			for (int l = 0; l < Model.XGrids.Count; l++)
			{
				GridAxisData gridAxisData4 = Model.XGrids[l];
				bool isEdgeBeam2 = l == 0 || l == Model.XGrids.Count - 1;
				for (int m = 0; m < Model.YGrids.Count - 1; m++)
				{
					GridAxisData gridAxisData5 = Model.YGrids[m];
					GridAxisData gridAxisData6 = Model.YGrids[m + 1];
					Model.Beams.Add(new BeamMember3D
					{
						Name = "DY_" + gridAxisData4.Name + "_" + gridAxisData5.Name + "-" + gridAxisData6.Name + "_" + storyLevelData.Name,
						StartPoint = new Point3DData(gridAxisData4.Position, gridAxisData5.Position, storyLevelData.Elevation),
						EndPoint = new Point3DData(gridAxisData4.Position, gridAxisData6.Position, storyLevelData.Elevation),
						B = BeamB,
						H = BeamH,
						Material = SelectedConcreteMaterial,
						IsEdgeBeam = isEdgeBeam2,
						StoryName = storyLevelData.Name
					});
				}
			}
			for (int n = 0; n < Model.XGrids.Count - 1; n++)
			{
				for (int num = 0; num < Model.YGrids.Count - 1; num++)
				{
					double position = Model.XGrids[n].Position;
					double position2 = Model.XGrids[n + 1].Position;
					double position3 = Model.YGrids[num].Position;
					double position4 = Model.YGrids[num + 1].Position;
					double elevation = storyLevelData.Elevation;
					SlabPanel3D slabPanel3D = new SlabPanel3D();
					slabPanel3D.Name = "Slab_" + Model.XGrids[n].Name + "-" + Model.XGrids[n + 1].Name + "_" + Model.YGrids[num].Name + "-" + Model.YGrids[num + 1].Name + "_" + storyLevelData.Name;
					slabPanel3D.BoundaryPoints = new List<Point3DData>
					{
						new Point3DData(position, position3, elevation),
						new Point3DData(position2, position3, elevation),
						new Point3DData(position2, position4, elevation),
						new Point3DData(position, position4, elevation)
					};
					slabPanel3D.Thickness = SlabThickness;
					slabPanel3D.Material = SelectedConcreteMaterial;
					slabPanel3D.StoryName = storyLevelData.Name;
					slabPanel3D.IsRigidDiaphragm = true;
					SlabPanel3D slabPanel3D2 = slabPanel3D;
					zYgmg5jZEVW(SelectedSlabOccupancy, out var double_, out var double_2);
					slabPanel3D2.DeadLoadSdl = double_;
					slabPanel3D2.LiveLoad = double_2;
					Model.Slabs.Add(slabPanel3D2);
				}
			}
		}
		ujhmgWQhimm();
		C7LmgdyaGiF();
		XMtmgauIPrr();
	}

	public void ujhmgWQhimm()
	{
		if (Model == null)
		{
			return;
		}
		Model.WindConfig.WindZone = SelectedWindZone;
		Model.WindConfig.TerrainType = SelectedTerrainType;
		List<WindStoryLoad> list = ModelEtabsWindCalculator.pN2mgUHiXtt(Model);
		WindStoryLoadsList.Clear();
		foreach (WindStoryLoad item in list)
		{
			WindStoryLoadsList.Add(item);
		}
	}

	private void pmemg89DMmE()
	{
		if (Model == null || Model.Slabs == null)
		{
			return;
		}
		zYgmg5jZEVW(SelectedSlabOccupancy, out var double_, out var double_2);
		foreach (SlabPanel3D slab in Model.Slabs)
		{
			slab.DeadLoadSdl = double_;
			slab.LiveLoad = double_2;
		}
	}

	private void zYgmg5jZEVW(string string_12, out double double_21, out double double_22)
	{
		double_21 = 1.2;
		double_22 = 2.0;
		if (string.IsNullOrEmpty(string_12))
		{
			return;
		}
		if (!string_12.Contains("Căn hộ"))
		{
			if (!string_12.Contains("Văn phòng"))
			{
				if (string_12.Contains("Hành lang"))
				{
					double_21 = 1.5;
					double_22 = 3.0;
				}
				else if (string_12.Contains("Thương mại"))
				{
					double_21 = 1.5;
					double_22 = 4.0;
				}
				else if (!string_12.Contains("Garage"))
				{
					if (string_12.Contains("Sân thượng"))
					{
						double_21 = 2.5;
						double_22 = 1.5;
					}
				}
				else
				{
					double_21 = 1.5;
					double_22 = 2.5;
				}
			}
			else
			{
				double_21 = 1.2;
				double_22 = 2.0;
			}
		}
		else
		{
			double_21 = 1.5;
			double_22 = 1.5;
		}
	}

	public void pLqmguqfZC8()
	{
		if (SelectedElements == null || SelectedElements.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (object item8 in SelectedElements.ToList())
		{
			if (item8 is ColumnMember3D item)
			{
				Model.Columns.Remove(item);
				num++;
			}
			else if (!(item8 is BeamMember3D item2))
			{
				if (!(item8 is SlabPanel3D item3))
				{
					if (!(item8 is WallPanel3D item4))
					{
						if (!(item8 is FootingMember3D item5))
						{
							if (item8 is ReferenceLine3D item6)
							{
								Model.RefLines.Remove(item6);
								num++;
							}
							else if (item8 is OpeningPanel3D item7)
							{
								Model.Openings.Remove(item7);
								num++;
							}
						}
						else
						{
							Model.Footings.Remove(item5);
							num++;
						}
					}
					else
					{
						Model.Walls.Remove(item4);
						num++;
					}
				}
				else
				{
					Model.Slabs.Remove(item3);
					num++;
				}
			}
			else
			{
				Model.Beams.Remove(item2);
				num++;
			}
		}
		SelectedElements.Clear();
		SelectedElementCount = 0;
		C7LmgdyaGiF();
		ItkmgKfcPB3();
	}

	public void AddBeam(Point3DData p1, Point3DData p2, double b, double h)
	{
		if (Model == null)
		{
			return;
		}
		oMvmgBIyl67();
		object obj;
		if (!string.IsNullOrEmpty(SelectedPlanStoryName))
		{
			obj = SelectedPlanStoryName;
		}
		else
		{
			StoryLevelData? storyLevelData = Model.Stories.LastOrDefault();
			if (storyLevelData == null)
			{
				obj = null;
			}
			else
			{
				obj = storyLevelData.Name;
				if (obj != null)
				{
					goto IL_002e;
				}
			}
			obj = "Tầng 10";
		}
		goto IL_002e;
		IL_002e:
		string jhtvEyA5s1B = (string)obj;
		double z = Model.Stories.FirstOrDefault((StoryLevelData s) => string.Equals(s.Name, jhtvEyA5s1B, StringComparison.OrdinalIgnoreCase))?.Elevation ?? p1.Z;
		p1 = new Point3DData(p1.X, p1.Y, z);
		p2 = new Point3DData(p2.X, p2.Y, z);
		BeamMember3D item = new BeamMember3D
		{
			Name = $"D{Model.Beams.Count + 1}",
			StoryName = jhtvEyA5s1B,
			StartPoint = p1,
			EndPoint = p2,
			B = ((b <= 0.0) ? BeamB : b),
			H = ((h <= 0.0) ? BeamH : h),
			IsEdgeBeam = false
		};
		Model.Beams.Add(item);
		C7LmgdyaGiF();
		ItkmgKfcPB3();
	}

	public void KSWmg10K3Mj(Point3DData point3DData_0, Point3DData point3DData_1, Point3DData point3DData_2, double double_21, double double_22, int int_2 = 12)
	{
		if (Model == null)
		{
			return;
		}
		oMvmgBIyl67();
		double x = point3DData_0.X;
		double y = point3DData_0.Y;
		double x2 = point3DData_1.X;
		double y2 = point3DData_1.Y;
		double x3 = point3DData_2.X;
		double y3 = point3DData_2.Y;
		double num = 2.0 * (x * (y2 - y3) + x2 * (y3 - y) + x3 * (y - y2));
		double num2;
		double num3;
		double num4;
		double num5;
		bool flag;
		double num8;
		object obj;
		if (Math.Abs(num) >= 1E-06)
		{
			num2 = ((x * x + y * y) * (y2 - y3) + (x2 * x2 + y2 * y2) * (y3 - y) + (x3 * x3 + y3 * y3) * (y - y2)) / num;
			num3 = ((x * x + y * y) * (x3 - x2) + (x2 * x2 + y2 * y2) * (x - x3) + (x3 * x3 + y3 * y3) * (x2 - x)) / num;
			num4 = Math.Sqrt((x - num2) * (x - num2) + (y - num3) * (y - num3));
			double double_23 = Math.Atan2(y - num3, x - num2);
			double double_24 = Math.Atan2(y2 - num3, x2 - num2);
			double double_25 = Math.Atan2(y3 - num3, x3 - num2);
			num5 = CeYmaKSZQTl(double_23);
			double num6 = CeYmaKSZQTl(double_24);
			double num7 = CeYmaKSZQTl(double_25);
			flag = false;
			flag = ((!(num5 >= num6)) ? ((!(num7 > num5) || num7 >= num6) ? true : false) : ((!(num7 <= num6) && num7 < num5) ? true : false));
			num8 = ((!flag) ? (num6 - num5) : (num5 - num6));
			if (!(num8 >= 0.0))
			{
				num8 += Math.PI * 2.0;
			}
			if (!string.IsNullOrEmpty(SelectedPlanStoryName))
			{
				obj = SelectedPlanStoryName;
			}
			else
			{
				StoryLevelData? storyLevelData = Model.Stories.LastOrDefault();
				if (storyLevelData == null)
				{
					obj = null;
				}
				else
				{
					obj = storyLevelData.Name;
					if (obj != null)
					{
						goto IL_014e;
					}
				}
				obj = "Tầng 10";
			}
			goto IL_014e;
		}
		AddBeam(point3DData_0, point3DData_1, double_21, double_22);
		return;
		IL_014e:
		string VGAvEWX92rF = (string)obj;
		double z = Model.Stories.FirstOrDefault((StoryLevelData s) => string.Equals(s.Name, VGAvEWX92rF, StringComparison.OrdinalIgnoreCase))?.Elevation ?? point3DData_0.Z;
		Point3DData startPoint = new Point3DData(point3DData_0.X, point3DData_0.Y, z);
		for (int num9 = 1; num9 <= int_2; num9++)
		{
			double num10 = (double)num9 / (double)int_2;
			double num11 = (flag ? (num5 - num10 * num8) : (num5 + num10 * num8));
			Point3DData point3DData = ((num9 != int_2) ? new Point3DData(num2 + num4 * Math.Cos(num11), num3 + num4 * Math.Sin(num11), z) : new Point3DData(point3DData_1.X, point3DData_1.Y, z));
			BeamMember3D item = new BeamMember3D
			{
				Name = $"D{Model.Beams.Count + 1}",
				StoryName = VGAvEWX92rF,
				StartPoint = startPoint,
				EndPoint = point3DData,
				B = ((double_21 <= 0.0) ? BeamB : double_21),
				H = ((double_22 <= 0.0) ? BeamH : double_22),
				IsEdgeBeam = false
			};
			Model.Beams.Add(item);
			startPoint = point3DData;
		}
		C7LmgdyaGiF();
		ItkmgKfcPB3();
	}

	public void l1Emg77xcI5(List<Point3DData> list_1, double double_21)
	{
		if (Model == null || list_1 == null || list_1.Count < 3)
		{
			return;
		}
		oMvmgBIyl67();
		object obj;
		if (!string.IsNullOrEmpty(SelectedPlanStoryName))
		{
			obj = SelectedPlanStoryName;
		}
		else
		{
			StoryLevelData? storyLevelData = Model.Stories.LastOrDefault();
			if (storyLevelData != null)
			{
				obj = storyLevelData.Name;
				if (obj != null)
				{
					goto IL_0038;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Tầng 10";
		}
		goto IL_0038;
		IL_0038:
		string KeHvEuAe5qX = (string)obj;
		double ot6vE1roT20 = Model.Stories.FirstOrDefault((StoryLevelData s) => string.Equals(s.Name, KeHvEuAe5qX, StringComparison.OrdinalIgnoreCase))?.Elevation ?? 0.0;
		List<Point3DData> boundaryPoints = list_1.Select((Point3DData pt) => new Point3DData(pt.X, pt.Y, ot6vE1roT20)).ToList();
		SlabPanel3D item = new SlabPanel3D
		{
			Name = $"S{Model.Slabs.Count + 1}",
			StoryName = KeHvEuAe5qX,
			Thickness = ((double_21 <= 0.0) ? SlabThickness : double_21),
			BoundaryPoints = boundaryPoints,
			DeadLoad = (SelectedSlabLoadPreset?.SDL ?? 1.2),
			LiveLoad = (SelectedSlabLoadPreset?.LIVE ?? 2.0)
		};
		Model.Slabs.Add(item);
		C7LmgdyaGiF();
		ItkmgKfcPB3();
	}

	public void SFVmgOg0TLk(List<Point3DData> list_1)
	{
		if (Model == null || list_1 == null || list_1.Count < 3)
		{
			return;
		}
		oMvmgBIyl67();
		object obj;
		if (!string.IsNullOrEmpty(SelectedPlanStoryName))
		{
			obj = SelectedPlanStoryName;
		}
		else
		{
			StoryLevelData? storyLevelData = Model.Stories.LastOrDefault();
			if (storyLevelData != null)
			{
				obj = storyLevelData.Name;
				if (obj != null)
				{
					goto IL_0035;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Tầng 10";
		}
		goto IL_0035;
		IL_0035:
		string EdOvEqrjNBU = (string)obj;
		double b63vEgry3uu = Model.Stories.FirstOrDefault((StoryLevelData s) => string.Equals(s.Name, EdOvEqrjNBU, StringComparison.OrdinalIgnoreCase))?.Elevation ?? 0.0;
		List<Point3DData> boundaryPoints = list_1.Select((Point3DData pt) => new Point3DData(pt.X, pt.Y, b63vEgry3uu)).ToList();
		OpeningPanel3D item = new OpeningPanel3D
		{
			Name = $"OP{Model.Openings.Count + 1}",
			StoryName = EdOvEqrjNBU,
			BoundaryPoints = boundaryPoints
		};
		Model.Openings.Add(item);
		C7LmgdyaGiF();
		ItkmgKfcPB3();
	}

	public void XKemgqSPtok(Point3DData point3DData_0, double double_21, double double_22, double double_23)
	{
		if (Model == null)
		{
			return;
		}
		oMvmgBIyl67();
		object obj;
		if (string.IsNullOrEmpty(SelectedPlanStoryName))
		{
			StoryLevelData? storyLevelData = Model.Stories.LastOrDefault();
			if (storyLevelData == null)
			{
				obj = null;
			}
			else
			{
				obj = storyLevelData.Name;
				if (obj != null)
				{
					goto IL_0045;
				}
			}
			obj = "Tầng 10";
		}
		else
		{
			obj = SelectedPlanStoryName;
		}
		goto IL_0045;
		IL_0045:
		string f7JvEKhxRs5 = (string)obj;
		StoryLevelData storyLevelData2 = Model.Stories.FirstOrDefault((StoryLevelData s) => string.Equals(s.Name.Trim(), f7JvEKhxRs5.Trim(), StringComparison.OrdinalIgnoreCase)) ?? Model.Stories.FirstOrDefault();
		double num = storyLevelData2?.Elevation ?? 0.0;
		double z = num - (storyLevelData2?.Height ?? 3.6);
		ColumnMember3D item = new ColumnMember3D
		{
			Name = $"C{Model.Columns.Count + 1}",
			StoryName = f7JvEKhxRs5,
			BottomPoint = new Point3DData(point3DData_0.X, point3DData_0.Y, z),
			TopPoint = new Point3DData(point3DData_0.X, point3DData_0.Y, num),
			B = ((double_21 <= 0.0) ? ColumnB : double_21),
			H = ((double_22 <= 0.0) ? ColumnH : double_22),
			Rotation = double_23
		};
		Model.Columns.Add(item);
		C7LmgdyaGiF();
		ItkmgKfcPB3();
	}

	public void n4Xmggi6fBg(Point3DData point3DData_0)
	{
		if (Model != null)
		{
			FootingMember3D item = new FootingMember3D
			{
				Name = $"F{Model.Footings.Count + 1}",
				CenterPoint = new Point3DData(point3DData_0.X, point3DData_0.Y, 0.0),
				B = 1500.0,
				L = 1500.0,
				H = 600.0
			};
			Model.Footings.Add(item);
			ItkmgKfcPB3();
		}
	}

	public void XMtmgauIPrr()
	{
		ItkmgKfcPB3();
	}

	public void ItkmgKfcPB3()
	{
		klym4cEQSpn?.Invoke();
	}

	private void ExecuteExportEtabs()
	{
		ModelEtabsDataStorage.WXvmqgkUsMU(Doc, Model);
		if (!EtabsModelBuilder.OUrmglMa2Kt(Model, out var string_))
		{
			MessageBox.Show("Lỗi xuất ETABS: " + string_, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		else
		{
			MessageBox.Show("Xuất mô hình sang ETABS thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void ExecuteExportRobot()
	{
		ModelEtabsDataStorage.WXvmqgkUsMU(Doc, Model);
		if (RobotModelBuilder.lbxmgND2Spx(Model, out var string_))
		{
			MessageBox.Show("Xuất mô hình sang Robot Structural thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			MessageBox.Show("Lỗi xuất Robot: " + string_, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void mclmgE3eK2R()
	{
		ModelEtabsDataStorage.WXvmqgkUsMU(Doc, Model);
		if (z6Sm4TXb1yE != null && XkTm43OJ1ph != null)
		{
			XkTm43OJ1ph.ModelToBuild = Model;
			XkTm43OJ1ph.SelectedColumnFamily = SelectedColumnFamily;
			XkTm43OJ1ph.SelectedBeamFamily = SelectedBeamFamily;
			XkTm43OJ1ph.SelectedFloorType = SelectedFloorType;
			z6Sm4TXb1yE.Raise();
		}
		else
		{
			MessageBox.Show("Không tìm thấy kết nối External Event với Revit. Hãy mở lại công cụ từ Ribbon.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void Hl1mg4y4qyW()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Model Etabs Template (*.modeletabs)|*.modeletabs",
			DefaultExt = ".modeletabs",
			FileName = "Template_" + DateTime.Now.ToString("yyyyMMdd_HHmmss")
		};
		if (saveFileDialog.ShowDialog() == true)
		{
			try
			{
				ModelEtabsDataStorage.lrXmqEbm14v(saveFileDialog.FileName, Model);
				MessageBox.Show("Đã lưu mẫu Template thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi lưu Template:\n" + ex.Message + "\n\nChi tiết:\n" + ex.StackTrace, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void rBwmgoeP5Xk()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Model Etabs Template (*.modeletabs)|*.modeletabs",
			DefaultExt = ".modeletabs"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			StructuralModel3D structuralModel3D = ModelEtabsDataStorage.HbqmqoIL4W7(openFileDialog.FileName);
			if (structuralModel3D == null)
			{
				MessageBox.Show("Lỗi khi nạp Template hoặc tệp không hợp lệ.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			Model = structuralModel3D;
			e8rmaHvWdC6();
			MessageBox.Show("Đã nạp Template thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi nạp Template:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void iwlmgkPK0O8()
	{
		if (SelectedElements == null || SelectedElements.Count == 0)
		{
			return;
		}
		foreach (object selectedElement in SelectedElements)
		{
			if (selectedElement is BeamMember3D beamMember3D)
			{
				beamMember3D.B = BeamB;
				beamMember3D.H = BeamH;
			}
			else if (selectedElement is ColumnMember3D columnMember3D)
			{
				columnMember3D.B = ColumnB;
				columnMember3D.H = ColumnH;
			}
			else if (!(selectedElement is WallPanel3D wallPanel3D))
			{
				if (selectedElement is SlabPanel3D slabPanel3D)
				{
					slabPanel3D.Thickness = SlabThickness;
				}
			}
			else
			{
				wallPanel3D.Thickness = WallThickness;
			}
		}
		C7LmgdyaGiF();
		ItkmgKfcPB3();
	}

	private void Y73mgAXRmpf()
	{
		if (SelectedElements == null || SelectedElements.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (object selectedElement in SelectedElements)
		{
			if (!(selectedElement is ColumnMember3D columnMember3D))
			{
				if (selectedElement is BeamMember3D beamMember3D)
				{
					if (!(ChangeB <= 0.0))
					{
						beamMember3D.B = ChangeB;
					}
					if (!(ChangeH <= 0.0))
					{
						beamMember3D.H = ChangeH;
					}
					num++;
				}
				else if (!(selectedElement is SlabPanel3D slabPanel3D))
				{
					if (selectedElement is WallPanel3D wallPanel3D)
					{
						double num2;
						if (ChangeB <= 0.0)
						{
							num2 = ((!(ChangeH <= 0.0)) ? ChangeH : wallPanel3D.Thickness);
						}
						else
						{
							num2 = ChangeB;
						}
						if (!(num2 <= 0.0))
						{
							wallPanel3D.Thickness = num2;
						}
						num++;
					}
				}
				else
				{
					double num3;
					if (ChangeH <= 0.0)
					{
						num3 = ((ChangeB > 0.0) ? ChangeB : slabPanel3D.Thickness);
					}
					else
					{
						num3 = ChangeH;
					}
					if (!(num3 <= 0.0))
					{
						slabPanel3D.Thickness = num3;
					}
					num++;
				}
			}
			else
			{
				if (!(ChangeB <= 0.0))
				{
					columnMember3D.B = ChangeB;
				}
				if (!(ChangeH <= 0.0))
				{
					columnMember3D.H = ChangeH;
				}
				columnMember3D.Rotation = ChangeRotation;
				num++;
			}
		}
		C7LmgdyaGiF();
		ItkmgKfcPB3();
		MessageBox.Show($"Đã cập nhật tiết diện thành công cho {num} đối tượng đang chọn!", "Hoàn tất", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void laNmgFLh0mi()
	{
		if (Model == null)
		{
			return;
		}
		List<EtabsSectionGroupItem> list = SectionSummaryList.Where((EtabsSectionGroupItem s) => s.IsSelected).ToList();
		if (list.Count == 0)
		{
			return;
		}
		List<object> list2 = new List<object>();
		foreach (EtabsSectionGroupItem mcovEkgqsGs in list)
		{
			if (!(mcovEkgqsGs.Category == "Cột"))
			{
				if (!(mcovEkgqsGs.Category == "Dầm"))
				{
					if (mcovEkgqsGs.Category == "Sàn")
					{
						list2.AddRange(Model.Slabs.Where((SlabPanel3D s) => s.StoryName == mcovEkgqsGs.StoryName && $"h={s.Thickness}mm" == mcovEkgqsGs.SectionName));
					}
				}
				else
				{
					list2.AddRange(Model.Beams.Where((BeamMember3D b) => b.StoryName == mcovEkgqsGs.StoryName && $"{b.B}x{b.H}" == mcovEkgqsGs.SectionName));
				}
			}
			else
			{
				list2.AddRange(Model.Columns.Where((ColumnMember3D c) => c.StoryName == mcovEkgqsGs.StoryName && $"{c.B}x{c.H}" == mcovEkgqsGs.SectionName));
			}
		}
		SelectedElements = list2;
		ItkmgKfcPB3();
	}

	private void WTTmgYAZMs0()
	{
		if (!(ChangeB > 0.0) || !(ChangeH > 0.0))
		{
			return;
		}
		List<EtabsSectionGroupItem> list = SectionSummaryList.Where((EtabsSectionGroupItem s) => s.IsSelected).ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (EtabsSectionGroupItem ySNvEdnUbw0 in list)
		{
			if (!(ySNvEdnUbw0.Category == "Cột"))
			{
				if (ySNvEdnUbw0.Category == "Dầm")
				{
					foreach (BeamMember3D item in Model.Beams.Where((BeamMember3D b) => b.StoryName == ySNvEdnUbw0.StoryName && $"{b.B}x{b.H}" == ySNvEdnUbw0.SectionName))
					{
						item.B = ChangeB;
						item.H = ChangeH;
					}
				}
				else
				{
					if (!(ySNvEdnUbw0.Category == "Sàn"))
					{
						continue;
					}
					foreach (SlabPanel3D item2 in Model.Slabs.Where((SlabPanel3D s) => s.StoryName == ySNvEdnUbw0.StoryName && $"h={s.Thickness}mm" == ySNvEdnUbw0.SectionName))
					{
						item2.Thickness = ChangeH;
					}
				}
				continue;
			}
			foreach (ColumnMember3D item3 in Model.Columns.Where((ColumnMember3D c) => c.StoryName == ySNvEdnUbw0.StoryName && $"{c.B}x{c.H}" == ySNvEdnUbw0.SectionName))
			{
				item3.B = ChangeB;
				item3.H = ChangeH;
				item3.Rotation = ChangeRotation;
			}
		}
		C7LmgdyaGiF();
		ItkmgKfcPB3();
	}

	public void C7LmgdyaGiF()
	{
		if (Model == null)
		{
			return;
		}
		ColumnSummaryList.Clear();
		BeamSummaryList.Clear();
		SlabSummaryList.Clear();
		SectionSummaryList.Clear();
		AllMembersList.Clear();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (var item4 in from c in Model.Columns
			group c by new
			{
				StoryName = c.StoryName,
				Sec = $"{c.B}x{c.H}",
				Rotation = c.Rotation
			} into x
			orderby x.Key.StoryName, x.Key.Sec
			select x)
		{
			ColumnMember3D columnMember3D = item4.First();
			EtabsSectionGroupItem item = new EtabsSectionGroupItem
			{
				StoryName = item4.Key.StoryName,
				Category = "Cột",
				SectionName = item4.Key.Sec,
				Count = item4.Count(),
				B = columnMember3D.B,
				H = columnMember3D.H,
				Rotation = columnMember3D.Rotation
			};
			ColumnSummaryList.Add(item);
			SectionSummaryList.Add(item);
		}
		foreach (var item5 in from b in Model.Beams
			group b by new
			{
				StoryName = b.StoryName,
				Sec = $"{b.B}x{b.H}"
			} into x
			orderby x.Key.StoryName, x.Key.Sec
			select x)
		{
			BeamMember3D beamMember3D = item5.First();
			EtabsSectionGroupItem item2 = new EtabsSectionGroupItem
			{
				StoryName = item5.Key.StoryName,
				Category = "Dầm",
				SectionName = item5.Key.Sec,
				Count = item5.Count(),
				B = beamMember3D.B,
				H = beamMember3D.H
			};
			BeamSummaryList.Add(item2);
			SectionSummaryList.Add(item2);
		}
		foreach (var item6 in from s in Model.Slabs
			group s by new
			{
				StoryName = s.StoryName,
				Sec = $"h={s.Thickness}mm"
			} into x
			orderby x.Key.StoryName, x.Key.Sec
			select x)
		{
			SlabPanel3D slabPanel3D = item6.First();
			EtabsSectionGroupItem item3 = new EtabsSectionGroupItem
			{
				StoryName = item6.Key.StoryName,
				Category = "Sàn",
				SectionName = item6.Key.Sec,
				Count = item6.Count(),
				B = 0.0,
				H = slabPanel3D.Thickness
			};
			SlabSummaryList.Add(item3);
			SectionSummaryList.Add(item3);
		}
		foreach (ColumnMember3D column in Model.Columns)
		{
			string text = $"{column.B}x{column.H}";
			hashSet.Add(text);
			AllMembersList.Add(new EtabsElementItem
			{
				Category = "Cột",
				Name = column.Name,
				StoryName = column.StoryName,
				SectionName = text,
				B = column.B,
				H = column.H,
				RawElement = column
			});
		}
		foreach (BeamMember3D beam in Model.Beams)
		{
			string text2 = $"{beam.B}x{beam.H}";
			hashSet.Add(text2);
			AllMembersList.Add(new EtabsElementItem
			{
				Category = ((!beam.IsSubBeam) ? "Dầm chính" : "Dầm phụ"),
				Name = beam.Name,
				StoryName = beam.StoryName,
				SectionName = text2,
				B = beam.B,
				H = beam.H,
				RawElement = beam
			});
		}
		foreach (SlabPanel3D slab in Model.Slabs)
		{
			string text3 = $"h={slab.Thickness}mm";
			hashSet.Add(text3);
			AllMembersList.Add(new EtabsElementItem
			{
				Category = "Sàn",
				Name = slab.Name,
				StoryName = slab.StoryName,
				SectionName = text3,
				B = 0.0,
				H = slab.Thickness,
				RawElement = slab
			});
		}
		ExistingSectionsList.Clear();
		foreach (string item7 in hashSet.OrderBy((string x) => x))
		{
			ExistingSectionsList.Add(item7);
		}
		if (ExistingSectionsList.Count > 0 && string.IsNullOrEmpty(SelectedFilterSection))
		{
			SelectedFilterSection = ExistingSectionsList.First();
		}
		ElevationGridsList.Clear();
		foreach (GridAxisData xGrid in Model.XGrids)
		{
			ElevationGridsList.Add("Trục " + xGrid.Name);
		}
		foreach (GridAxisData yGrid in Model.YGrids)
		{
			ElevationGridsList.Add("Trục " + yGrid.Name);
		}
		if (ElevationGridsList.Count > 0 && string.IsNullOrEmpty(SelectedElevationGrid))
		{
			SelectedElevationGrid = ElevationGridsList.First();
		}
	}

	private void rsimgpK3OqE()
	{
		if (Model == null)
		{
			return;
		}
		foreach (SlabPanel3D slab in Model.Slabs)
		{
			slab.DeadLoad = LoadSDL;
			slab.LiveLoad = LoadLIVE;
		}
		foreach (BeamMember3D beam in Model.Beams)
		{
			beam.WallLoad = LoadWALL;
		}
		ujhmgWQhimm();
		ItkmgKfcPB3();
		MessageBox.Show($"Đã gán tải trọng toàn bộ mô hình thành công:\n• SDL (Tĩnh tải): {LoadSDL} kN/m²\n• LIVE (Hoạt tải): {LoadLIVE} kN/m²\n• WALL (Tải tường): {LoadWALL} kN/m", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void HR7mgtsPqxC()
	{
		if (SelectedElements == null || SelectedElements.Count == 0)
		{
			MessageBox.Show("Vui lòng quét chọn các Dầm trên màn hình trước khi gán tải tường!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		double num = ((SelectedWallLoadPreset == null) ? LoadWALL : SelectedWallLoadPreset.LoadValue);
		int num2 = 0;
		foreach (object selectedElement in SelectedElements)
		{
			if (selectedElement is BeamMember3D beamMember3D)
			{
				beamMember3D.WallLoad = num;
				num2++;
			}
		}
		ItkmgKfcPB3();
		MessageBox.Show($"Đã gán tải tường = {num} kN/m thành công cho {num2} Dầm đang chọn!", "Hoàn tất", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void mrWmgzmEoRK()
	{
		if (SelectedElements == null || SelectedElements.Count == 0)
		{
			MessageBox.Show("Vui lòng quét chọn các Sàn trên màn hình trước khi gán tải!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		double num = ((SelectedSlabLoadPreset == null) ? LoadSDL : SelectedSlabLoadPreset.SDL);
		double num2 = ((SelectedSlabLoadPreset == null) ? LoadLIVE : SelectedSlabLoadPreset.LIVE);
		int num3 = 0;
		foreach (object selectedElement in SelectedElements)
		{
			if (selectedElement is SlabPanel3D slabPanel3D)
			{
				slabPanel3D.DeadLoad = num;
				slabPanel3D.LiveLoad = num2;
				num3++;
			}
		}
		ItkmgKfcPB3();
		MessageBox.Show($"Đã gán Tĩnh tải SDL={num} kN/m², Hoạt tải LIVE={num2} kN/m² cho {num3} ô Sàn đang chọn!", "Hoàn tất", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void kZ1maVhjKRP()
	{
		if (SelectedElements != null && SelectedElements.Count != 0)
		{
			MessageBox.Show($"Đã gán tải trọng cục bộ cho {SelectedElements.Count} đối tượng đang chọn!", "Hoàn tất", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	public void BK5manBThhA()
	{
		SelectedElements = new List<object>();
		XMtmgauIPrr();
	}

	public void UbEmasprfZ8()
	{
		if (Doc == null)
		{
			return;
		}
		try
		{
			List<string> list = (from n in (from FamilySymbol s in new FilteredElementCollector(Doc).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_StructuralColumns)
					select s.FamilyName).Distinct()
				orderby n
				select n).ToList();
			RevitColumnFamilies = new ObservableCollection<string>(list);
			SelectedColumnFamily = list.FirstOrDefault((string f) => f.IndexOf("Concrete", StringComparison.OrdinalIgnoreCase) >= 0 || f.IndexOf("Bê tông", StringComparison.OrdinalIgnoreCase) >= 0 || f.IndexOf("Rectangular", StringComparison.OrdinalIgnoreCase) >= 0) ?? list.FirstOrDefault() ?? "";
			List<string> list2 = (from n in (from FamilySymbol s in new FilteredElementCollector(Doc).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_StructuralFraming)
					select s.FamilyName).Distinct()
				orderby n
				select n).ToList();
			RevitBeamFamilies = new ObservableCollection<string>(list2);
			SelectedBeamFamily = list2.FirstOrDefault((string f) => f.IndexOf("Concrete", StringComparison.OrdinalIgnoreCase) >= 0 || f.IndexOf("Bê tông", StringComparison.OrdinalIgnoreCase) >= 0 || f.IndexOf("Rectangular", StringComparison.OrdinalIgnoreCase) >= 0) ?? list2.FirstOrDefault() ?? "";
			List<string> list3 = (from n in (from FloorType ft in new FilteredElementCollector(Doc).OfClass(typeof(FloorType))
					select ft.Name).Distinct()
				orderby n
				select n).ToList();
			RevitFloorTypes = new ObservableCollection<string>(list3);
			SelectedFloorType = list3.FirstOrDefault((string f) => f.IndexOf("Concrete", StringComparison.OrdinalIgnoreCase) >= 0 || f.IndexOf("Bê tông", StringComparison.OrdinalIgnoreCase) >= 0 || f.IndexOf("Sàn", StringComparison.OrdinalIgnoreCase) >= 0) ?? list3.FirstOrDefault() ?? "";
		}
		catch
		{
		}
	}

	public void e8rmaHvWdC6()
	{
		if (Model == null)
		{
			return;
		}
		T5xm4ZPR2yR = true;
		try
		{
			XGridsList.Clear();
			foreach (GridAxisData xGrid in Model.XGrids)
			{
				XGridsList.Add(xGrid);
			}
			YGridsList.Clear();
			foreach (GridAxisData yGrid in Model.YGrids)
			{
				YGridsList.Add(yGrid);
			}
			StoriesList.Clear();
			StoryNamesList.Clear();
			foreach (StoryLevelData story in Model.Stories)
			{
				StoriesList.Add(story);
				StoryNamesList.Add(story.Name);
			}
			if (StoryNamesList.Count > 1)
			{
				SelectedPlanStoryName = StoryNamesList.Last();
			}
			if (Model.DefinedSections != null && Model.DefinedSections.Count > 0)
			{
				DefinedSectionsList.Clear();
				foreach (SectionItemData definedSection in Model.DefinedSections)
				{
					DefinedSectionsList.Add(definedSection);
				}
				oCEmaLjQhRu();
			}
			if (Model.DefinedMaterials != null && Model.DefinedMaterials.Count > 0)
			{
				DefinedMaterialsList.Clear();
				foreach (MaterialItemData definedMaterial in Model.DefinedMaterials)
				{
					DefinedMaterialsList.Add(definedMaterial);
				}
			}
			C7LmgdyaGiF();
		}
		finally
		{
			T5xm4ZPR2yR = false;
		}
		ItkmgKfcPB3();
	}

	public void oAcmaUVqgs2()
	{
		if (DefinedSectionsList.Count == 0)
		{
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "C200x200",
				Category = "Cột",
				B = 200.0,
				H = 200.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "C220x220",
				Category = "Cột",
				B = 220.0,
				H = 220.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "C250x250",
				Category = "Cột",
				B = 250.0,
				H = 250.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "C300x300",
				Category = "Cột",
				B = 300.0,
				H = 300.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "C350x350",
				Category = "Cột",
				B = 350.0,
				H = 350.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "C400x400",
				Category = "Cột",
				B = 400.0,
				H = 400.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "C400x600",
				Category = "Cột",
				B = 400.0,
				H = 600.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "C500x500",
				Category = "Cột",
				B = 500.0,
				H = 500.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "D200x300",
				Category = "Dầm",
				B = 200.0,
				H = 300.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "D200x350",
				Category = "Dầm",
				B = 200.0,
				H = 350.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "D200x400",
				Category = "Dầm",
				B = 200.0,
				H = 400.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "D220x400",
				Category = "Dầm",
				B = 220.0,
				H = 400.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "D250x500",
				Category = "Dầm",
				B = 250.0,
				H = 500.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "D300x500",
				Category = "Dầm",
				B = 300.0,
				H = 500.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "D300x600",
				Category = "Dầm",
				B = 300.0,
				H = 600.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "D400x700",
				Category = "Dầm",
				B = 400.0,
				H = 700.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "S100",
				Category = "Sàn",
				B = 0.0,
				H = 100.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "S120",
				Category = "Sàn",
				B = 0.0,
				H = 120.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "S150",
				Category = "Sàn",
				B = 0.0,
				H = 150.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "S200",
				Category = "Sàn",
				B = 0.0,
				H = 200.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "V200",
				Category = "Vách",
				B = 0.0,
				H = 200.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "V250",
				Category = "Vách",
				B = 0.0,
				H = 250.0,
				Material = "B25"
			});
			DefinedSectionsList.Add(new SectionItemData
			{
				Name = "V300",
				Category = "Vách",
				B = 0.0,
				H = 300.0,
				Material = "B25"
			});
		}
		if (DefinedMaterialsList.Count == 0)
		{
			DefinedMaterialsList.Add(new MaterialItemData
			{
				Name = "B20",
				Type = "Bê tông",
				ElasticModulus = 27500.0,
				UnitWeight = 25.0,
				Poisson = 0.2
			});
			DefinedMaterialsList.Add(new MaterialItemData
			{
				Name = "B22.5",
				Type = "Bê tông",
				ElasticModulus = 29000.0,
				UnitWeight = 25.0,
				Poisson = 0.2
			});
			DefinedMaterialsList.Add(new MaterialItemData
			{
				Name = "B25",
				Type = "Bê tông",
				ElasticModulus = 30000.0,
				UnitWeight = 25.0,
				Poisson = 0.2
			});
			DefinedMaterialsList.Add(new MaterialItemData
			{
				Name = "B30",
				Type = "Bê tông",
				ElasticModulus = 32500.0,
				UnitWeight = 25.0,
				Poisson = 0.2
			});
			DefinedMaterialsList.Add(new MaterialItemData
			{
				Name = "B35",
				Type = "Bê tông",
				ElasticModulus = 34500.0,
				UnitWeight = 25.0,
				Poisson = 0.2
			});
			DefinedMaterialsList.Add(new MaterialItemData
			{
				Name = "CB240-T",
				Type = "Cốt thép",
				ElasticModulus = 210000.0,
				UnitWeight = 78.5,
				Poisson = 0.3
			});
			DefinedMaterialsList.Add(new MaterialItemData
			{
				Name = "CB300-V",
				Type = "Cốt thép",
				ElasticModulus = 200000.0,
				UnitWeight = 78.5,
				Poisson = 0.3
			});
			DefinedMaterialsList.Add(new MaterialItemData
			{
				Name = "CB400-V",
				Type = "Cốt thép",
				ElasticModulus = 200000.0,
				UnitWeight = 78.5,
				Poisson = 0.3
			});
			DefinedMaterialsList.Add(new MaterialItemData
			{
				Name = "CB500-V",
				Type = "Cốt thép",
				ElasticModulus = 200000.0,
				UnitWeight = 78.5,
				Poisson = 0.3
			});
			DefinedMaterialsList.Add(new MaterialItemData
			{
				Name = "SS400",
				Type = "Thép hình",
				ElasticModulus = 206000.0,
				UnitWeight = 78.5,
				Poisson = 0.3
			});
			DefinedMaterialsList.Add(new MaterialItemData
			{
				Name = "Q235",
				Type = "Thép hình",
				ElasticModulus = 206000.0,
				UnitWeight = 78.5,
				Poisson = 0.3
			});
			DefinedMaterialsList.Add(new MaterialItemData
			{
				Name = "Q345",
				Type = "Thép hình",
				ElasticModulus = 206000.0,
				UnitWeight = 78.5,
				Poisson = 0.3
			});
		}
		oCEmaLjQhRu();
	}

	public void oCEmaLjQhRu()
	{
		QuickColumnSections.Clear();
		QuickBeamSections.Clear();
		QuickSlabSections.Clear();
		foreach (SectionItemData definedSections in DefinedSectionsList)
		{
			if (definedSections.Category == "Cột")
			{
				QuickColumnSections.Add(definedSections);
			}
			else if (definedSections.Category == "Dầm")
			{
				QuickBeamSections.Add(definedSections);
			}
			else if (definedSections.Category == "Sàn")
			{
				QuickSlabSections.Add(definedSections);
			}
		}
		if (SelectedQuickColumnSection == null)
		{
			SelectedQuickColumnSection = QuickColumnSections.FirstOrDefault((SectionItemData sectionItemData_4) => sectionItemData_4.B == ColumnB && sectionItemData_4.H == ColumnH) ?? QuickColumnSections.FirstOrDefault();
		}
		if (SelectedQuickBeamSection == null)
		{
			SelectedQuickBeamSection = QuickBeamSections.FirstOrDefault((SectionItemData sectionItemData_4) => sectionItemData_4.B == BeamB && sectionItemData_4.H == BeamH) ?? QuickBeamSections.FirstOrDefault();
		}
		if (SelectedQuickSlabSection == null)
		{
			SelectedQuickSlabSection = QuickSlabSections.FirstOrDefault((SectionItemData sectionItemData_4) => sectionItemData_4.H == SlabThickness) ?? QuickSlabSections.FirstOrDefault();
		}
	}

	private void mjKmaCD3aoS()
	{
		double num = ((XGridsList.Count <= 0) ? 0.0 : XGridsList.Last().Position);
		double num2 = 6.0;
		string name = (XGridsList.Count + 1).ToString();
		GridAxisData item = new GridAxisData
		{
			Name = name,
			Spacing = num2,
			Position = num + num2,
			IsXAxis = true
		};
		XGridsList.Add(item);
	}

	private void Ly4mai2eXKD()
	{
		if (XGridsList.Count > 1)
		{
			XGridsList.RemoveAt(XGridsList.Count - 1);
		}
	}

	private void J6BmaeQp5Dw()
	{
		double num = ((YGridsList.Count <= 0) ? 0.0 : YGridsList.Last().Position);
		double num2 = 6.0;
		string name = ((char)(65 + YGridsList.Count)).ToString();
		GridAxisData item = new GridAxisData
		{
			Name = name,
			Spacing = num2,
			Position = num + num2,
			IsXAxis = false
		};
		YGridsList.Add(item);
	}

	private void mfsmalvgBPY()
	{
		if (YGridsList.Count > 1)
		{
			YGridsList.RemoveAt(YGridsList.Count - 1);
		}
	}

	private void HM1maMN3QBj()
	{
		double num = ((StoriesList.Count <= 0) ? 0.0 : StoriesList.Last().Elevation);
		double num2 = ((TypicalStoryHeight <= 0.0) ? 3.6 : TypicalStoryHeight);
		int count = StoriesList.Count;
		string name = $"Tầng {count}";
		StoryLevelData item = new StoryLevelData
		{
			Index = count,
			Name = name,
			Height = num2,
			Elevation = Math.Round(num + num2, 3)
		};
		StoriesList.Add(item);
	}

	private void VCEma9Cb4iW()
	{
		if (StoriesList.Count <= 2)
		{
			return;
		}
		StoryLevelData pKrv4U8LbU9 = StoriesList.Last();
		StoriesList.Remove(pKrv4U8LbU9);
		if (Model != null)
		{
			Model.Columns.RemoveAll((ColumnMember3D c) => c.StoryName == pKrv4U8LbU9.Name);
			Model.Beams.RemoveAll((BeamMember3D b) => b.StoryName == pKrv4U8LbU9.Name);
			Model.Slabs.RemoveAll((SlabPanel3D s) => s.StoryName == pKrv4U8LbU9.Name);
			Model.Openings.RemoveAll((OpeningPanel3D o) => o.StoryName == pKrv4U8LbU9.Name);
			C7LmgdyaGiF();
			ItkmgKfcPB3();
		}
	}

	private void sdbmaxyoaIS()
	{
		if (StoriesList.Count < 2 || Model == null)
		{
			return;
		}
		oMvmgBIyl67();
		object obj;
		if (!string.IsNullOrEmpty(SelectedPlanStoryName))
		{
			obj = SelectedPlanStoryName;
		}
		else
		{
			StoryLevelData? storyLevelData = StoriesList.LastOrDefault();
			if (storyLevelData == null)
			{
				obj = null;
			}
			else
			{
				obj = storyLevelData.Name;
				if (obj != null)
				{
					goto IL_003c;
				}
			}
			obj = "Tầng 1";
		}
		goto IL_003c;
		IL_003c:
		string Kxov4xhA36o = (string)obj;
		StoryLevelData storyLevelData2 = StoriesList.FirstOrDefault((StoryLevelData s) => string.Equals(s.Name, Kxov4xhA36o, StringComparison.OrdinalIgnoreCase));
		if (storyLevelData2 == null)
		{
			return;
		}
		double elevation = StoriesList.Last().Elevation;
		double num = ((storyLevelData2.Height <= 0.0) ? 3.6 : storyLevelData2.Height);
		int count = StoriesList.Count;
		string text = $"Tầng {count}";
		double ag2v4mEEbEC = Math.Round(elevation + num, 3);
		T5xm4ZPR2yR = true;
		try
		{
			StoryLevelData item = new StoryLevelData
			{
				Index = count,
				Name = text,
				Height = num,
				Elevation = ag2v4mEEbEC
			};
			StoriesList.Add(item);
			Model.Stories = StoriesList.ToList();
			StoryNamesList.Add(text);
			SelectedPlanStoryName = text;
			foreach (ColumnMember3D item2 in Model.Columns.Where((ColumnMember3D c) => c.StoryName == Kxov4xhA36o).ToList())
			{
				Model.Columns.Add(new ColumnMember3D
				{
					Name = $"C_{text}_{Model.Columns.Count + 1}",
					StoryName = text,
					BottomPoint = new Point3DData(item2.BottomPoint.X, item2.BottomPoint.Y, elevation),
					TopPoint = new Point3DData(item2.TopPoint.X, item2.TopPoint.Y, ag2v4mEEbEC),
					B = item2.B,
					H = item2.H,
					Rotation = item2.Rotation,
					Material = item2.Material
				});
			}
			foreach (BeamMember3D item3 in Model.Beams.Where((BeamMember3D b) => b.StoryName == Kxov4xhA36o).ToList())
			{
				Model.Beams.Add(new BeamMember3D
				{
					Name = $"D_{text}_{Model.Beams.Count + 1}",
					StoryName = text,
					StartPoint = new Point3DData(item3.StartPoint.X, item3.StartPoint.Y, ag2v4mEEbEC),
					EndPoint = new Point3DData(item3.EndPoint.X, item3.EndPoint.Y, ag2v4mEEbEC),
					B = item3.B,
					H = item3.H,
					Material = item3.Material,
					IsEdgeBeam = item3.IsEdgeBeam,
					WallLoad = item3.WallLoad
				});
			}
			foreach (SlabPanel3D item4 in Model.Slabs.Where((SlabPanel3D s) => s.StoryName == Kxov4xhA36o).ToList())
			{
				Model.Slabs.Add(new SlabPanel3D
				{
					Name = $"S_{text}_{Model.Slabs.Count + 1}",
					StoryName = text,
					Thickness = item4.Thickness,
					Material = item4.Material,
					BoundaryPoints = item4.BoundaryPoints.Select((Point3DData p) => new Point3DData(p.X, p.Y, ag2v4mEEbEC)).ToList(),
					DeadLoad = item4.DeadLoad,
					LiveLoad = item4.LiveLoad
				});
			}
			foreach (OpeningPanel3D item5 in Model.Openings.Where((OpeningPanel3D o) => o.StoryName == Kxov4xhA36o).ToList())
			{
				Model.Openings.Add(new OpeningPanel3D
				{
					Name = $"OP_{text}_{Model.Openings.Count + 1}",
					StoryName = text,
					BoundaryPoints = item5.BoundaryPoints.Select((Point3DData p) => new Point3DData(p.X, p.Y, ag2v4mEEbEC)).ToList()
				});
			}
			C7LmgdyaGiF();
		}
		finally
		{
			T5xm4ZPR2yR = false;
		}
		ItkmgKfcPB3();
	}

	private void y7cmamSG6ik()
	{
		SectionItemData item = new SectionItemData
		{
			Name = $"D200x{400 + DefinedSectionsList.Count * 50}",
			Category = "Dầm",
			B = 200.0,
			H = 400 + DefinedSectionsList.Count * 50,
			Material = (SelectedConcreteMaterial ?? "B25")
		};
		DefinedSectionsList.Add(item);
		oCEmaLjQhRu();
	}

	private void Lk1majWEOo1()
	{
		if (SelectedDefinedSection != null && DefinedSectionsList.Contains(SelectedDefinedSection))
		{
			DefinedSectionsList.Remove(SelectedDefinedSection);
			oCEmaLjQhRu();
		}
	}

	private void NXVmaNbLQk4()
	{
		MaterialItemData item = new MaterialItemData
		{
			Name = $"B{20 + DefinedMaterialsList.Count * 5}",
			Type = "Bê tông",
			ElasticModulus = 30000.0,
			UnitWeight = 25.0,
			Poisson = 0.2
		};
		DefinedMaterialsList.Add(item);
	}

	private void ajLmac5KeEg()
	{
		if (SelectedDefinedMaterial != null && DefinedMaterialsList.Contains(SelectedDefinedMaterial))
		{
			DefinedMaterialsList.Remove(SelectedDefinedMaterial);
		}
	}

	[CompilerGenerated]
	private void g9EmaT4d5gV(object object_2)
	{
		sXPmgGT9vx2();
	}

	[CompilerGenerated]
	private void iwAma3e4O64(object object_2)
	{
		Yo6mghl60IZ();
	}

	[CompilerGenerated]
	private void K5VmaZGeU0l(object object_2)
	{
		DrawingToolMode result;
		if (object_2 is DrawingToolMode currentDrawingTool)
		{
			CurrentDrawingTool = currentDrawingTool;
		}
		else if (object_2 is string value && Enum.TryParse<DrawingToolMode>(value, out result))
		{
			CurrentDrawingTool = result;
		}
	}

	[CompilerGenerated]
	private void WcGmaP0WFG8(object object_2)
	{
		pLqmguqfZC8();
	}

	[CompilerGenerated]
	private void m2emaROEqTj(object object_2)
	{
		ReferenceLines.Clear();
		ReferencePoints.Clear();
		ItkmgKfcPB3();
	}

	[CompilerGenerated]
	private void JVdmaJnNWf3(object object_2)
	{
		vc3mgwPly1y();
	}

	[CompilerGenerated]
	private void GkgmaDrvnPX(object object_2)
	{
		SQ4mgQM7A1U();
	}

	[CompilerGenerated]
	private void Swomab571oW(object object_2)
	{
		ExecuteExportEtabs();
	}

	[CompilerGenerated]
	private void TwqmavcfFO7(object object_2)
	{
		ExecuteExportRobot();
	}

	[CompilerGenerated]
	private void JmcmaBrrUh5(object object_2)
	{
		mclmgE3eK2R();
	}

	[CompilerGenerated]
	private void JU1maGCd08k(object object_2)
	{
		Hl1mg4y4qyW();
	}

	[CompilerGenerated]
	private void agmmahchLrN(object object_2)
	{
		rBwmgoeP5Xk();
	}

	[CompilerGenerated]
	private void L5fmawQUj6J(object object_2)
	{
		ItkmgKfcPB3();
	}

	[CompilerGenerated]
	private void iW9maQwh9b1(object object_2)
	{
		iwlmgkPK0O8();
	}

	[CompilerGenerated]
	private void SAcma6ovcI9(object object_2)
	{
		Y73mgAXRmpf();
	}

	[CompilerGenerated]
	private void wQ6marb8cVY(object object_2)
	{
		laNmgFLh0mi();
	}

	[CompilerGenerated]
	private void eQbmaXHGyqp(object object_2)
	{
		WTTmgYAZMs0();
	}

	[CompilerGenerated]
	private void cdRma0USjSi(object object_2)
	{
		rsimgpK3OqE();
	}

	[CompilerGenerated]
	private void V9mma21Ov3f(object object_2)
	{
		kZ1maVhjKRP();
	}

	[CompilerGenerated]
	private void iJhmafdSIdn(object object_2)
	{
		HR7mgtsPqxC();
	}

	[CompilerGenerated]
	private void qJZmaIJXwEV(object object_2)
	{
		mrWmgzmEoRK();
	}

	[CompilerGenerated]
	private void puYmayY9k5F(object object_2)
	{
		BK5manBThhA();
	}

	[CompilerGenerated]
	private void Ra8maS60lf5(object object_2)
	{
		mjKmaCD3aoS();
	}

	[CompilerGenerated]
	private void HR0maWHKvcy(object object_2)
	{
		Ly4mai2eXKD();
	}

	[CompilerGenerated]
	private void uRNma8Ibanr(object object_2)
	{
		J6BmaeQp5Dw();
	}

	[CompilerGenerated]
	private void Xfdma5uwRUi(object object_2)
	{
		mfsmalvgBPY();
	}

	[CompilerGenerated]
	private void Gggmau3BXdx(object object_2)
	{
		HM1maMN3QBj();
	}

	[CompilerGenerated]
	private void buZma1lfQyo(object object_2)
	{
		sdbmaxyoaIS();
	}

	[CompilerGenerated]
	private void xo3ma7Epl4w(object object_2)
	{
		VCEma9Cb4iW();
	}

	[CompilerGenerated]
	private void SRYmaOMmdyf(object object_2)
	{
		y7cmamSG6ik();
	}

	[CompilerGenerated]
	private void ANKmaq3ONx7(object object_2)
	{
		Lk1majWEOo1();
	}

	[CompilerGenerated]
	private void NIhmagoh0yg(object object_2)
	{
		NXVmaNbLQk4();
	}

	[CompilerGenerated]
	private void nhemaaoQJqw(object object_2)
	{
		ajLmac5KeEg();
	}

	[CompilerGenerated]
	internal static double CeYmaKSZQTl(double double_21)
	{
		while (double_21 < 0.0)
		{
			double_21 += Math.PI * 2.0;
		}
		while (double_21 >= Math.PI * 2.0)
		{
			double_21 -= Math.PI * 2.0;
		}
		return double_21;
	}

	[CompilerGenerated]
	private bool cR7maEHPhml(SectionItemData sectionItemData_4)
	{
		if (sectionItemData_4.B != ColumnB)
		{
			return false;
		}
		return sectionItemData_4.H == ColumnH;
	}

	[CompilerGenerated]
	private bool Myema42e9c8(SectionItemData sectionItemData_4)
	{
		if (sectionItemData_4.B != BeamB)
		{
			return false;
		}
		return sectionItemData_4.H == BeamH;
	}

	[CompilerGenerated]
	private bool FEqmaopG4aO(SectionItemData sectionItemData_4)
	{
		return sectionItemData_4.H == SlabThickness;
	}

	internal static bool YF125p6wzVPeR7kiZiN2()
	{
		return Jhg8qV6wtc8lrwstK7Jk == null;
	}
}
