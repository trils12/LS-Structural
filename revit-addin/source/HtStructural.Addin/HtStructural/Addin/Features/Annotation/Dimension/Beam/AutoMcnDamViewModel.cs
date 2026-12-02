using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoMcnDam;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam;

public class AutoMcnDamViewModel : ObservableObject
{
	public class ConfigData
	{
		private static object vEJk2S0iytoUAfIWywhA;

		public int ViewScale { get; set; }

		public bool IsCreateDim { get; set; } = true;

		public bool IsCreateMainTag { get; set; } = true;

		public bool IsCreateStirrupTag { get; set; } = true;

		public bool IsCreateSideTag { get; set; } = true;

		public bool IsCreateBreakLine { get; set; } = true;

		public bool IsCreateSpotElevation { get; set; } = true;

		public double? TagOffsetMM { get; set; }

		public double? TagHeightMM { get; set; }

		public double? TagPaddingMM { get; set; }

		public double? MaxDeviationMM { get; set; }

		public double? BreakLineOffsetMM { get; set; }

		public double? RebarOffsetFactor { get; set; }

		public double? OuterTagGapMM { get; set; }

		public double? DimTagOffsetMM { get; set; }

		public double? OuterTagSpacingMM { get; set; }

		public string SelectedDimensionTypeName { get; set; }

		public string SelectedTagTypeName { get; set; }

		public string SelectedSingleRebarTagTypeName { get; set; }

		public string SelectedStirrupTagTypeName { get; set; }

		public string SelectedLeftStirrupTagTypeName { get; set; }

		public string SelectedMultiRebarTagTypeName { get; set; }

		public string SelectedBreakLineTypeName { get; set; }

		public string SelectedSpotElevationTypeName { get; set; }

		public string SelectedViewportTypeName { get; set; }

		internal static bool Fp3few0iSl1CwhWbpjrA()
		{
			return vEJk2S0iytoUAfIWywhA == null;
		}
	}

	public class GlobalConfig
	{
		internal static object Wet2QS0i8GBcpGRfl9et;

		public string ConfigFolderPath { get; set; }

		internal static bool GoAZZe0i5eFmENdkuB5b()
		{
			return Wet2QS0i8GBcpGRfl9et == null;
		}
	}

	private readonly AutoMcnDamService VxSUE4E7O1A;

	private UIDocument Wx4UEoXZ2Co;

	private Document UmlUEkb1ulx;

	private AutoMcnDamHandler kqxUEAdyRBs;

	private ExternalEvent MlwUEFo4Np3;

	[CompilerGenerated]
	private Action N36UEYlYh5Q;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<MultiReferenceAnnotationType>> tgtUEdLkIRr;

	private ElementDisplayItem<MultiReferenceAnnotationType> N2mUEpHEOtV;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> oJHUEt2RGjC;

	private ElementDisplayItem<FamilySymbol> JCqUEzsIxfs;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<SpotDimensionType>> T79U4VteIFH;

	private ElementDisplayItem<SpotDimensionType> sRLU4nm8Owu;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<DimensionType>> Y3hU4s6oO6I;

	private ElementDisplayItem<DimensionType> mYZU4HVYuwR;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ElementType>> PbUU4UGf55N;

	private ElementDisplayItem<ElementType> Vu1U4LFFAhM;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> TglU4ClJcGa;

	private ElementDisplayItem<FamilySymbol> JrWU4iuWGUu;

	private ElementDisplayItem<FamilySymbol> v17U4eGWfuQ;

	private ElementDisplayItem<FamilySymbol> LZQU4lpK3Gx;

	private ElementDisplayItem<FamilySymbol> aOHU4Mbxb25;

	private double lh0U49ax91O = 2.0;

	private double M3nU4xD8o9u = 100.0;

	private double Cd6U4m2WWby = 6.0;

	private double XTmU4jQtW78 = 4.0;

	private int eoBU4NQn6cq = 25;

	private double ompU4chWBjv = 300.0;

	private double dvqU4TShuak = 7.0;

	private double PJaU43aCTLr = 0.5;

	private double q39U4ZWw1cd = 12.0;

	private double LFtU4PtZixu = 50.0;

	private bool lQvU4Rhl9r6 = true;

	private bool m8RU4JiXVjy = true;

	private bool nJtU4DBbTpU = true;

	private bool WcLU4bQulAZ = true;

	private bool aQ4U4v0NmgC = true;

	private bool q5gU4BY5EmO = true;

	[CompilerGenerated]
	private ObservableCollection<string> RXVU4GT5RaA = new ObservableCollection<string>();

	private string jcsU4hFE5w3;

	private string eGHU4ws9DDP;

	private string OjNU4Q5sNQ4;

	[CompilerGenerated]
	private ICommand z9GU469DdDF;

	[CompilerGenerated]
	private ICommand uwoU4rx62l9;

	[CompilerGenerated]
	private ICommand IviU4XmhQbf;

	[CompilerGenerated]
	private ICommand NLKU40DXjHg;

	[CompilerGenerated]
	private ICommand mvSU42d0ddC;

	[CompilerGenerated]
	private ICommand xGSU4foYtxZ;

	[CompilerGenerated]
	private ICommand pgnU4ITHTuf;

	[CompilerGenerated]
	private ICommand ND2U4yqPsLL;

	[CompilerGenerated]
	private ICommand PaMU4SvACnC;

	[CompilerGenerated]
	private ICommand FfWU4WHVdVu;

	[CompilerGenerated]
	private ICommand pmDU48PZVST;

	internal static object oMNNYvwQNCy6rgHkAcba;

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return N36UEYlYh5Q;
		}
		[CompilerGenerated]
		set
		{
			N36UEYlYh5Q = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<MultiReferenceAnnotationType>> MultiRebarTagTypes
	{
		[CompilerGenerated]
		get
		{
			return tgtUEdLkIRr;
		}
		[CompilerGenerated]
		set
		{
			tgtUEdLkIRr = value;
		}
	}

	public ElementDisplayItem<MultiReferenceAnnotationType> SelectedMultiRebarTagType
	{
		get
		{
			return N2mUEpHEOtV;
		}
		set
		{
			N2mUEpHEOtV = value;
			OnPropertyChanged("SelectedMultiRebarTagType");
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> BreakLineTypes
	{
		[CompilerGenerated]
		get
		{
			return oJHUEt2RGjC;
		}
		[CompilerGenerated]
		set
		{
			oJHUEt2RGjC = value;
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedBreakLineType
	{
		get
		{
			return JCqUEzsIxfs;
		}
		set
		{
			JCqUEzsIxfs = value;
			OnPropertyChanged("SelectedBreakLineType");
		}
	}

	public ObservableCollection<ElementDisplayItem<SpotDimensionType>> SpotElevationTypes
	{
		[CompilerGenerated]
		get
		{
			return T79U4VteIFH;
		}
		[CompilerGenerated]
		set
		{
			T79U4VteIFH = value;
		}
	}

	public ElementDisplayItem<SpotDimensionType> SelectedSpotElevationType
	{
		get
		{
			return sRLU4nm8Owu;
		}
		set
		{
			sRLU4nm8Owu = value;
			OnPropertyChanged("SelectedSpotElevationType");
		}
	}

	public ObservableCollection<ElementDisplayItem<DimensionType>> DimensionTypes
	{
		[CompilerGenerated]
		get
		{
			return Y3hU4s6oO6I;
		}
		[CompilerGenerated]
		set
		{
			Y3hU4s6oO6I = value;
		}
	}

	public ElementDisplayItem<DimensionType> SelectedDimensionType
	{
		get
		{
			return mYZU4HVYuwR;
		}
		set
		{
			mYZU4HVYuwR = value;
			OnPropertyChanged("SelectedDimensionType");
		}
	}

	public ObservableCollection<ElementDisplayItem<ElementType>> ViewportTypes
	{
		[CompilerGenerated]
		get
		{
			return PbUU4UGf55N;
		}
		[CompilerGenerated]
		set
		{
			PbUU4UGf55N = value;
		}
	}

	public ElementDisplayItem<ElementType> SelectedViewportType
	{
		get
		{
			return Vu1U4LFFAhM;
		}
		set
		{
			Vu1U4LFFAhM = value;
			OnPropertyChanged("SelectedViewportType");
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> TagTypes
	{
		[CompilerGenerated]
		get
		{
			return TglU4ClJcGa;
		}
		[CompilerGenerated]
		set
		{
			TglU4ClJcGa = value;
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedTagType
	{
		get
		{
			return JrWU4iuWGUu;
		}
		set
		{
			JrWU4iuWGUu = value;
			OnPropertyChanged("SelectedTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedStirrupTagType
	{
		get
		{
			return v17U4eGWfuQ;
		}
		set
		{
			v17U4eGWfuQ = value;
			OnPropertyChanged("SelectedStirrupTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedLeftStirrupTagType
	{
		get
		{
			return LZQU4lpK3Gx;
		}
		set
		{
			LZQU4lpK3Gx = value;
			OnPropertyChanged("SelectedLeftStirrupTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedSingleRebarTagType
	{
		get
		{
			return aOHU4Mbxb25;
		}
		set
		{
			aOHU4Mbxb25 = value;
			OnPropertyChanged("SelectedSingleRebarTagType");
		}
	}

	public double RebarOffsetFactor
	{
		get
		{
			return lh0U49ax91O;
		}
		set
		{
			lh0U49ax91O = value;
			OnPropertyChanged("RebarOffsetFactor");
		}
	}

	public double OuterTagGapMM
	{
		get
		{
			return M3nU4xD8o9u;
		}
		set
		{
			M3nU4xD8o9u = value;
			OnPropertyChanged("OuterTagGapMM");
		}
	}

	public double DimTagOffsetMM
	{
		get
		{
			return Cd6U4m2WWby;
		}
		set
		{
			Cd6U4m2WWby = value;
			OnPropertyChanged("DimTagOffsetMM");
		}
	}

	public double OuterTagSpacingMM
	{
		get
		{
			return XTmU4jQtW78;
		}
		set
		{
			XTmU4jQtW78 = value;
			OnPropertyChanged("OuterTagSpacingMM");
		}
	}

	public int ViewScale
	{
		get
		{
			return eoBU4NQn6cq;
		}
		set
		{
			eoBU4NQn6cq = value;
			OnPropertyChanged("ViewScale");
		}
	}

	public double TagOffsetMM
	{
		get
		{
			return ompU4chWBjv;
		}
		set
		{
			ompU4chWBjv = value;
			OnPropertyChanged("TagOffsetMM");
		}
	}

	public double TagHeightMM
	{
		get
		{
			return dvqU4TShuak;
		}
		set
		{
			dvqU4TShuak = value;
			OnPropertyChanged("TagHeightMM");
		}
	}

	public double TagPaddingMM
	{
		get
		{
			return PJaU43aCTLr;
		}
		set
		{
			PJaU43aCTLr = value;
			OnPropertyChanged("TagPaddingMM");
		}
	}

	public double MaxDeviationMM
	{
		get
		{
			return q39U4ZWw1cd;
		}
		set
		{
			q39U4ZWw1cd = value;
			OnPropertyChanged("MaxDeviationMM");
		}
	}

	public double BreakLineOffsetMM
	{
		get
		{
			return LFtU4PtZixu;
		}
		set
		{
			LFtU4PtZixu = value;
			OnPropertyChanged("BreakLineOffsetMM");
		}
	}

	public bool IsCreateDim
	{
		get
		{
			return lQvU4Rhl9r6;
		}
		set
		{
			lQvU4Rhl9r6 = value;
			OnPropertyChanged("IsCreateDim");
		}
	}

	public bool IsCreateMainTag
	{
		get
		{
			return m8RU4JiXVjy;
		}
		set
		{
			m8RU4JiXVjy = value;
			OnPropertyChanged("IsCreateMainTag");
		}
	}

	public bool IsCreateStirrupTag
	{
		get
		{
			return nJtU4DBbTpU;
		}
		set
		{
			nJtU4DBbTpU = value;
			OnPropertyChanged("IsCreateStirrupTag");
		}
	}

	public bool IsCreateSideTag
	{
		get
		{
			return WcLU4bQulAZ;
		}
		set
		{
			WcLU4bQulAZ = value;
			OnPropertyChanged("IsCreateSideTag");
		}
	}

	public bool IsCreateBreakLine
	{
		get
		{
			return aQ4U4v0NmgC;
		}
		set
		{
			aQ4U4v0NmgC = value;
			OnPropertyChanged("IsCreateBreakLine");
		}
	}

	public bool IsCreateSpotElevation
	{
		get
		{
			return q5gU4BY5EmO;
		}
		set
		{
			q5gU4BY5EmO = value;
			OnPropertyChanged("IsCreateSpotElevation");
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return RXVU4GT5RaA;
		}
		[CompilerGenerated]
		set
		{
			RXVU4GT5RaA = value;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return jcsU4hFE5w3;
		}
		set
		{
			if (jcsU4hFE5w3 != value)
			{
				jcsU4hFE5w3 = value;
				OnPropertyChanged("SelectedConfigItem");
				if (!string.IsNullOrEmpty(value))
				{
					SelectedConfigName = value;
					WcrUEuYvWMr(null);
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return eGHU4ws9DDP;
		}
		set
		{
			if (!(eGHU4ws9DDP != value))
			{
				return;
			}
			eGHU4ws9DDP = value;
			OnPropertyChanged("SelectedConfigName");
			if (SavedConfigs.Contains(value))
			{
				if (jcsU4hFE5w3 != value)
				{
					SelectedConfigItem = value;
				}
			}
			else if (jcsU4hFE5w3 != null)
			{
				SelectedConfigItem = null;
			}
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return OjNU4Q5sNQ4;
		}
		set
		{
			OjNU4Q5sNQ4 = value;
			OnPropertyChanged("ConfigFolderPath");
		}
	}

	public ICommand BrowseConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return z9GU469DdDF;
		}
		[CompilerGenerated]
		set
		{
			z9GU469DdDF = value;
		}
	}

	public ICommand ExecuteCommand
	{
		[CompilerGenerated]
		get
		{
			return uwoU4rx62l9;
		}
		[CompilerGenerated]
		set
		{
			uwoU4rx62l9 = value;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return IviU4XmhQbf;
		}
		[CompilerGenerated]
		set
		{
			IviU4XmhQbf = value;
		}
	}

	public ICommand SaveSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return NLKU40DXjHg;
		}
		[CompilerGenerated]
		set
		{
			NLKU40DXjHg = value;
		}
	}

	public ICommand LoadSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return mvSU42d0ddC;
		}
		[CompilerGenerated]
		set
		{
			mvSU42d0ddC = value;
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return xGSU4foYtxZ;
		}
		[CompilerGenerated]
		set
		{
			xGSU4foYtxZ = value;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return pgnU4ITHTuf;
		}
		[CompilerGenerated]
		set
		{
			pgnU4ITHTuf = value;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return ND2U4yqPsLL;
		}
		[CompilerGenerated]
		set
		{
			ND2U4yqPsLL = value;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return PaMU4SvACnC;
		}
		[CompilerGenerated]
		set
		{
			PaMU4SvACnC = value;
		}
	}

	public ICommand MoveUpCommand
	{
		[CompilerGenerated]
		get
		{
			return FfWU4WHVdVu;
		}
		[CompilerGenerated]
		set
		{
			FfWU4WHVdVu = value;
		}
	}

	public ICommand MoveDownCommand
	{
		[CompilerGenerated]
		get
		{
			return pmDU48PZVST;
		}
		[CompilerGenerated]
		set
		{
			pmDU48PZVST = value;
		}
	}

	public AutoMcnDamViewModel(UIDocument uidocument_1)
	{
		Wx4UEoXZ2Co = uidocument_1;
		UmlUEkb1ulx = uidocument_1.Document;
		VxSUE4E7O1A = new AutoMcnDamService();
		RIGUE0OErWq();
		jp8UEfoTDNN();
		RgDUEXwo5Tq();
		ExecuteCommand = new RelayCommand(PjOUEKjkfU9);
		CloseCommand = new RelayCommand(Close);
		SaveSettingsCommand = new RelayCommand(j46UE5qBR5j);
		LoadSettingsCommand = new RelayCommand(WcrUEuYvWMr);
		BrowseConfigFolderCommand = new RelayCommand(dGVUEyjQYsT);
		AddConfigCommand = new RelayCommand(MZVUE1plqmf);
		DeleteConfigCommand = new RelayCommand(J5uUE7WC2br);
		ImportConfigCommand = new RelayCommand(TFZUEOHKmOl);
		ExportConfigCommand = new RelayCommand(wG6UEqg4ZZZ);
		MoveUpCommand = new RelayCommand(GudUEg7110w);
		MoveDownCommand = new RelayCommand(dmdUEaO57cZ);
		kqxUEAdyRBs = new AutoMcnDamHandler(this, VxSUE4E7O1A);
		MlwUEFo4Np3 = ExternalEvent.Create(kqxUEAdyRBs);
	}

	public AutoMcnDamViewModel(Document document_1)
	{
		UmlUEkb1ulx = document_1;
		VxSUE4E7O1A = new AutoMcnDamService();
		RIGUE0OErWq();
		jp8UEfoTDNN();
		RgDUEXwo5Tq();
		ExecuteCommand = new RelayCommand(PjOUEKjkfU9);
		CloseCommand = new RelayCommand(Close);
		SaveSettingsCommand = new RelayCommand(j46UE5qBR5j);
		LoadSettingsCommand = new RelayCommand(WcrUEuYvWMr);
		BrowseConfigFolderCommand = new RelayCommand(dGVUEyjQYsT);
		AddConfigCommand = new RelayCommand(MZVUE1plqmf);
		DeleteConfigCommand = new RelayCommand(J5uUE7WC2br);
		ImportConfigCommand = new RelayCommand(TFZUEOHKmOl);
		ExportConfigCommand = new RelayCommand(wG6UEqg4ZZZ);
		MoveUpCommand = new RelayCommand(GudUEg7110w);
		MoveDownCommand = new RelayCommand(dmdUEaO57cZ);
		kqxUEAdyRBs = new AutoMcnDamHandler(this, VxSUE4E7O1A);
		MlwUEFo4Np3 = ExternalEvent.Create(kqxUEAdyRBs);
	}

	private void RgDUEXwo5Tq()
	{
		NmAUE8SHAHP();
		try
		{
			if (!string.IsNullOrEmpty(SelectedConfigName))
			{
				WcrUEuYvWMr(null);
			}
		}
		catch
		{
		}
	}

	private void RIGUE0OErWq()
	{
		List<DimensionType> list = (from DimensionType x in new FilteredElementCollector(UmlUEkb1ulx).OfClass(typeof(DimensionType))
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
		List<FamilySymbol> list2 = (from FamilySymbol x in new FilteredElementCollector(UmlUEkb1ulx).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags)
			orderby x.Name
			select x).ToList();
		TagTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>();
		foreach (FamilySymbol item2 in list2)
		{
			TagTypes.Add(new ElementDisplayItem<FamilySymbol>(item2.Name, item2));
		}
		if (TagTypes.Any())
		{
			SelectedTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT_SL&DK_BOT")) ?? TagTypes.FirstOrDefault();
			SelectedSingleRebarTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("@BSA3-RT_BOT")) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT_SL&DK_BOT")) ?? TagTypes.FirstOrDefault();
			SelectedStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT_DK&KC_BOT")) ?? TagTypes.FirstOrDefault();
			SelectedLeftStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_T_RT_DK&KC_BOT")) ?? TagTypes.FirstOrDefault();
		}
		List<MultiReferenceAnnotationType> list3 = (from MultiReferenceAnnotationType x in new FilteredElementCollector(UmlUEkb1ulx).OfClass(typeof(MultiReferenceAnnotationType))
			orderby x.Name
			select x).ToList();
		MultiRebarTagTypes = new ObservableCollection<ElementDisplayItem<MultiReferenceAnnotationType>>();
		foreach (MultiReferenceAnnotationType item3 in list3)
		{
			MultiRebarTagTypes.Add(new ElementDisplayItem<MultiReferenceAnnotationType>(item3.Name, item3));
		}
		if (MultiRebarTagTypes.Any())
		{
			SelectedMultiRebarTagType = MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName.Contains("BS-A3_SL")) ?? MultiRebarTagTypes.FirstOrDefault();
		}
		List<FamilySymbol> list4 = (from FamilySymbol x in new FilteredElementCollector(UmlUEkb1ulx).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
			orderby x.Name
			select x).ToList();
		BreakLineTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>();
		foreach (FamilySymbol item4 in list4)
		{
			BreakLineTypes.Add(new ElementDisplayItem<FamilySymbol>(item4.Name, item4));
		}
		if (BreakLineTypes.Any())
		{
			SelectedBreakLineType = BreakLineTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("Break Line")) ?? BreakLineTypes.FirstOrDefault();
		}
		List<SpotDimensionType> list5 = (from SpotDimensionType x in new FilteredElementCollector(UmlUEkb1ulx).OfClass(typeof(SpotDimensionType))
			orderby x.Name
			select x).ToList();
		SpotElevationTypes = new ObservableCollection<ElementDisplayItem<SpotDimensionType>>();
		foreach (SpotDimensionType item5 in list5)
		{
			SpotElevationTypes.Add(new ElementDisplayItem<SpotDimensionType>(item5.Name, item5));
		}
		if (SpotElevationTypes.Any())
		{
			SelectedSpotElevationType = SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> x) => x.DisplayName.Contains("BS-2")) ?? SpotElevationTypes.FirstOrDefault();
		}
		List<ElementType> list6 = (from ElementType x in from x in new FilteredElementCollector(UmlUEkb1ulx).OfClass(typeof(ElementType))
				where x.get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString() == "Viewport"
				select x
			orderby x.Name
			select x).ToList();
		ViewportTypes = new ObservableCollection<ElementDisplayItem<ElementType>>();
		foreach (ElementType item6 in list6)
		{
			ViewportTypes.Add(new ElementDisplayItem<ElementType>(item6.Name, item6));
		}
		if (ViewportTypes.Any())
		{
			SelectedViewportType = ViewportTypes.FirstOrDefault();
		}
	}

	private string oJNUE2WISXJ()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "AutoMcnDam");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "global.json");
	}

	private void jp8UEfoTDNN()
	{
		try
		{
			string path = oJNUE2WISXJ();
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
		ConfigFolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "AutoMcnDam");
	}

	private void SYXUEIgME30()
	{
		try
		{
			string contents = JsonSerializerHelper.McUnYeWLV6q(new GlobalConfig
			{
				ConfigFolderPath = ConfigFolderPath
			});
			File.WriteAllText(oJNUE2WISXJ(), contents);
		}
		catch
		{
		}
	}

	private void dGVUEyjQYsT(object object_2)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.SelectedPath = ConfigFolderPath;
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ConfigFolderPath = folderBrowserDialog.SelectedPath;
			SYXUEIgME30();
			NmAUE8SHAHP();
		}
	}

	private string FEXUESkb4Tv()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "AutoMcnDam");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return text;
		}
		return ConfigFolderPath;
	}

	private string r85UEWUSctL(string string_3 = null)
	{
		string path = FEXUESkb4Tv();
		string path2 = (string.IsNullOrEmpty(string_3) ? "settings.json" : (string_3 + ".json"));
		return Path.Combine(path, path2);
	}

	private void NmAUE8SHAHP()
	{
		SavedConfigs.Clear();
		string path = FEXUESkb4Tv();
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

	private void j46UE5qBR5j(object object_2)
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
				TagOffsetMM = TagOffsetMM,
				TagHeightMM = TagHeightMM,
				TagPaddingMM = TagPaddingMM,
				MaxDeviationMM = MaxDeviationMM,
				BreakLineOffsetMM = BreakLineOffsetMM,
				RebarOffsetFactor = RebarOffsetFactor,
				OuterTagGapMM = OuterTagGapMM,
				DimTagOffsetMM = DimTagOffsetMM,
				OuterTagSpacingMM = OuterTagSpacingMM,
				SelectedDimensionTypeName = SelectedDimensionType?.DisplayName,
				SelectedTagTypeName = SelectedTagType?.DisplayName,
				SelectedSingleRebarTagTypeName = SelectedSingleRebarTagType?.DisplayName,
				SelectedStirrupTagTypeName = SelectedStirrupTagType?.DisplayName,
				SelectedLeftStirrupTagTypeName = SelectedLeftStirrupTagType?.DisplayName,
				SelectedMultiRebarTagTypeName = SelectedMultiRebarTagType?.DisplayName,
				SelectedBreakLineTypeName = SelectedBreakLineType?.DisplayName,
				SelectedSpotElevationTypeName = SelectedSpotElevationType?.DisplayName,
				SelectedViewportTypeName = SelectedViewportType?.DisplayName
			});
			File.WriteAllText(r85UEWUSctL(SelectedConfigName), contents);
			NmAUE8SHAHP();
			if (object_2 != null)
			{
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_SavedConfig, SelectedConfigName));
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Error", Strings.Common_Msg_ErrorSaveConfig2 + ex.Message);
		}
	}

	private void WcrUEuYvWMr(object object_2)
	{
		try
		{
			string path = r85UEWUSctL(SelectedConfigName);
			if (!File.Exists(path))
			{
				path = r85UEWUSctL("settings");
				if (!File.Exists(path))
				{
					NmAUE8SHAHP();
					return;
				}
			}
			string string_ = File.ReadAllText(path);
			ConfigData RchPjS8SHP6 = JsonSerializerHelper.cGBnYC0I6N9<ConfigData>(string_);
			if (RchPjS8SHP6 == null)
			{
				return;
			}
			ViewScale = ((RchPjS8SHP6.ViewScale <= 0) ? 25 : RchPjS8SHP6.ViewScale);
			IsCreateDim = RchPjS8SHP6.IsCreateDim;
			IsCreateMainTag = RchPjS8SHP6.IsCreateMainTag;
			IsCreateStirrupTag = RchPjS8SHP6.IsCreateStirrupTag;
			IsCreateSideTag = RchPjS8SHP6.IsCreateSideTag;
			IsCreateBreakLine = RchPjS8SHP6.IsCreateBreakLine;
			IsCreateSpotElevation = RchPjS8SHP6.IsCreateSpotElevation;
			TagOffsetMM = (RchPjS8SHP6.TagOffsetMM.HasValue ? RchPjS8SHP6.TagOffsetMM.Value : 300.0);
			TagHeightMM = ((!RchPjS8SHP6.TagHeightMM.HasValue) ? 7.0 : RchPjS8SHP6.TagHeightMM.Value);
			TagPaddingMM = (RchPjS8SHP6.TagPaddingMM.HasValue ? RchPjS8SHP6.TagPaddingMM.Value : 0.5);
			MaxDeviationMM = (RchPjS8SHP6.MaxDeviationMM.HasValue ? RchPjS8SHP6.MaxDeviationMM.Value : 12.0);
			BreakLineOffsetMM = (RchPjS8SHP6.BreakLineOffsetMM.HasValue ? RchPjS8SHP6.BreakLineOffsetMM.Value : 50.0);
			RebarOffsetFactor = ((!RchPjS8SHP6.RebarOffsetFactor.HasValue) ? 2.0 : RchPjS8SHP6.RebarOffsetFactor.Value);
			OuterTagGapMM = (RchPjS8SHP6.OuterTagGapMM.HasValue ? RchPjS8SHP6.OuterTagGapMM.Value : 100.0);
			DimTagOffsetMM = (RchPjS8SHP6.DimTagOffsetMM.HasValue ? RchPjS8SHP6.DimTagOffsetMM.Value : 6.0);
			OuterTagSpacingMM = (RchPjS8SHP6.OuterTagSpacingMM.HasValue ? RchPjS8SHP6.OuterTagSpacingMM.Value : 4.0);
			if (!string.IsNullOrEmpty(RchPjS8SHP6.SelectedDimensionTypeName))
			{
				SelectedDimensionType = DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> x) => x.DisplayName == RchPjS8SHP6.SelectedDimensionTypeName);
			}
			if (!string.IsNullOrEmpty(RchPjS8SHP6.SelectedTagTypeName))
			{
				SelectedTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == RchPjS8SHP6.SelectedTagTypeName);
			}
			if (string.IsNullOrEmpty(RchPjS8SHP6.SelectedSingleRebarTagTypeName))
			{
				if (TagTypes.Any())
				{
					SelectedSingleRebarTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("@BSA3-RT_BOT")) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT_SL&DK_BOT")) ?? TagTypes.FirstOrDefault();
				}
			}
			else
			{
				SelectedSingleRebarTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == RchPjS8SHP6.SelectedSingleRebarTagTypeName);
			}
			if (!string.IsNullOrEmpty(RchPjS8SHP6.SelectedStirrupTagTypeName))
			{
				SelectedStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == RchPjS8SHP6.SelectedStirrupTagTypeName);
			}
			if (!string.IsNullOrEmpty(RchPjS8SHP6.SelectedLeftStirrupTagTypeName))
			{
				SelectedLeftStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == RchPjS8SHP6.SelectedLeftStirrupTagTypeName);
			}
			if (!string.IsNullOrEmpty(RchPjS8SHP6.SelectedMultiRebarTagTypeName))
			{
				SelectedMultiRebarTagType = MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> x) => x.DisplayName == RchPjS8SHP6.SelectedMultiRebarTagTypeName);
			}
			if (!string.IsNullOrEmpty(RchPjS8SHP6.SelectedBreakLineTypeName))
			{
				SelectedBreakLineType = BreakLineTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == RchPjS8SHP6.SelectedBreakLineTypeName);
			}
			if (!string.IsNullOrEmpty(RchPjS8SHP6.SelectedSpotElevationTypeName))
			{
				SelectedSpotElevationType = SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> x) => x.DisplayName == RchPjS8SHP6.SelectedSpotElevationTypeName);
			}
			if (string.IsNullOrEmpty(RchPjS8SHP6.SelectedViewportTypeName))
			{
				if (ViewportTypes != null && ViewportTypes.Any())
				{
					SelectedViewportType = ViewportTypes.FirstOrDefault();
				}
			}
			else
			{
				SelectedViewportType = ViewportTypes.FirstOrDefault((ElementDisplayItem<ElementType> x) => x.DisplayName == RchPjS8SHP6.SelectedViewportTypeName);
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

	private void MZVUE1plqmf(object object_2)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseEnterTemplateBeforeAdd);
		}
		else if (!SavedConfigs.Contains(SelectedConfigName))
		{
			j46UE5qBR5j(null);
			NmAUE8SHAHP();
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_CreatedTemplate, SelectedConfigName));
		}
		else
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, "Template '" + SelectedConfigName + "' đã tồn tại. Bấm 'Lưu' để cập nhật.");
		}
	}

	private void J5uUE7WC2br(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName) && !(SelectedConfigName == "Default"))
		{
			string path = r85UEWUSctL(SelectedConfigName);
			if (File.Exists(path) && Autodesk.Revit.UI.TaskDialog.Show("Confirm", "Delete configuration '" + SelectedConfigName + "'?", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
			{
				File.Delete(path);
				NmAUE8SHAHP();
				SelectedConfigName = "Default";
				WcrUEuYvWMr(null);
			}
		}
		else
		{
			Autodesk.Revit.UI.TaskDialog.Show("Warning", "Cannot delete Default config.");
		}
	}

	private void TFZUEOHKmOl(object object_2)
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
				string destFileName = r85UEWUSctL(fileNameWithoutExtension);
				File.Copy(fileName, destFileName, overwrite: true);
				NmAUE8SHAHP();
				SelectedConfigName = fileNameWithoutExtension;
				WcrUEuYvWMr(null);
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_ImportedTemplate, fileNameWithoutExtension));
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorImport + ex.Message);
		}
	}

	private void wG6UEqg4ZZZ(object object_2)
	{
		try
		{
			using SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "JSON Files (*.json)|*.json";
			saveFileDialog.Title = "Export Template";
			saveFileDialog.FileName = SelectedConfigName + ".json";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				string text = r85UEWUSctL(SelectedConfigName);
				if (File.Exists(text))
				{
					File.Copy(text, saveFileDialog.FileName, overwrite: true);
					Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, "Xuất cấu hình mẫu thành công!");
				}
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, "Lỗi khi xuất cấu hình: " + ex.Message);
		}
	}

	private void GudUEg7110w(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigItem))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigItem);
			if (num > 0)
			{
				string selectedConfigItem = SelectedConfigItem;
				SavedConfigs.RemoveAt(num);
				SavedConfigs.Insert(num - 1, selectedConfigItem);
				SelectedConfigItem = selectedConfigItem;
			}
		}
	}

	private void dmdUEaO57cZ(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigItem))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigItem);
			if (num >= 0 && num < SavedConfigs.Count - 1)
			{
				string selectedConfigItem = SelectedConfigItem;
				SavedConfigs.RemoveAt(num);
				SavedConfigs.Insert(num + 1, selectedConfigItem);
				SelectedConfigItem = selectedConfigItem;
			}
		}
	}

	private void Close(object obj)
	{
		CloseAction?.Invoke();
	}

	private void PjOUEKjkfU9(object object_2)
	{
		kqxUEAdyRBs.Request = RequestId.Execute;
		MlwUEFo4Np3.Raise();
	}

	public void mIdUEEffMP4(UIDocument uidocument_1)
	{
		try
		{
			VxSUE4E7O1A.gy7UEnlPjl0(uidocument_1, this);
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Error", "Lỗi thực thi lệnh vẽ MCN dầm: " + ex.Message);
		}
	}

	internal static bool tfKweEwQc4EG9fgughEM()
	{
		return oMNNYvwQNCy6rgHkAcba == null;
	}
}
