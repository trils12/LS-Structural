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
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.ViewModels;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Annotation.Dimension.Foundation;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Floor = Autodesk.Revit.DB.Floor;

public class FoundationDimViewModel : ObservableObject
{
	[CompilerGenerated]
	private FoundationDimAction fqcHloUqWSX;

	private readonly UIDocument HLGHlkeEj2m;

	private readonly Document rf2HlA8HTEg;

	private readonly object FDkHlFjPkrH;

	private List<DimensionType> kaEHlYsw9sa = new List<DimensionType>();

	private DimensionType gxjHldJllmB;

	private double uVcHlp7JqJ7 = 500.0;

	private bool weFHltQ7ELM;

	private bool QUFHlzTjqwY = true;

	private bool G0FHMVYHA06;

	private bool ROcHMn71boT = true;

	private bool V1HHMs8iFr2;

	private ObservableCollection<FoundationFamilyItem> whuHMHwOZsl = new ObservableCollection<FoundationFamilyItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationFamilyItem> j00HMUUKptt = new ObservableCollection<FoundationFamilyItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationFamilyItem> B8jHMLmynbt = new ObservableCollection<FoundationFamilyItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationFamilyFilterItem> WsUHMCItbmc = new ObservableCollection<FoundationFamilyFilterItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationFamilyFilterItem> x1vHMik0Tev = new ObservableCollection<FoundationFamilyFilterItem>();

	private string v0vHMeZrKn3 = string.Empty;

	[CompilerGenerated]
	private readonly ICommand skNHMllKAS5;

	[CompilerGenerated]
	private readonly ICommand hZoHMMewrBY;

	[CompilerGenerated]
	private readonly ICommand TSWHM9LXljL;

	[CompilerGenerated]
	private readonly ICommand a33HMx3REic;

	[CompilerGenerated]
	private readonly ICommand nYqHMmkvjGE;

	[CompilerGenerated]
	private readonly ICommand q2BHMjhGdXb;

	[CompilerGenerated]
	private readonly ICommand POYHMNi59kq;

	[CompilerGenerated]
	private readonly ICommand uoJHMcsNlG4;

	[CompilerGenerated]
	private readonly ICommand bpGHMTfpnLQ;

	private readonly Dictionary<string, Dictionary<string, int>> SMAHM3nxQrE = new Dictionary<string, Dictionary<string, int>>();

	private readonly Dictionary<FoundationDimKind, (HashSet<string>, HashSet<string>)> zaSHMZBnrWt = new Dictionary<FoundationDimKind, (HashSet<string>, HashSet<string>)>();

	private Dictionary<string, string> ojiHMPNlO6f;

	private static object V7divSwmMhvfVlc4i2CR;

	public FoundationDimAction PendingAction
	{
		[CompilerGenerated]
		get
		{
			return fqcHloUqWSX;
		}
		[CompilerGenerated]
		private set
		{
			fqcHloUqWSX = value;
		}
	}

	public List<DimensionType> DimensionTypes
	{
		get
		{
			return kaEHlYsw9sa;
		}
		set
		{
			kaEHlYsw9sa = value;
			OnPropertyChanged("DimensionTypes");
		}
	}

	public DimensionType SelectedDimensionType
	{
		get
		{
			return gxjHldJllmB;
		}
		set
		{
			gxjHldJllmB = value;
			OnPropertyChanged("SelectedDimensionType");
		}
	}

	public double OffsetToFoundation
	{
		get
		{
			return uVcHlp7JqJ7;
		}
		set
		{
			uVcHlp7JqJ7 = value;
			OnPropertyChanged("OffsetToFoundation");
		}
	}

	public bool CreateOverallDimension
	{
		get
		{
			return weFHltQ7ELM;
		}
		set
		{
			weFHltQ7ELM = value;
			OnPropertyChanged("CreateOverallDimension");
		}
	}

	public bool DimTop
	{
		get
		{
			return QUFHlzTjqwY;
		}
		set
		{
			QUFHlzTjqwY = value;
			OnPropertyChanged("DimTop");
		}
	}

	public bool DimBottom
	{
		get
		{
			return G0FHMVYHA06;
		}
		set
		{
			G0FHMVYHA06 = value;
			OnPropertyChanged("DimBottom");
		}
	}

	public bool DimLeft
	{
		get
		{
			return ROcHMn71boT;
		}
		set
		{
			ROcHMn71boT = value;
			OnPropertyChanged("DimLeft");
		}
	}

	public bool DimRight
	{
		get
		{
			return V1HHMs8iFr2;
		}
		set
		{
			V1HHMs8iFr2 = value;
			OnPropertyChanged("DimRight");
		}
	}

	public ObservableCollection<FoundationFamilyItem> FoundationFamilies
	{
		get
		{
			return whuHMHwOZsl;
		}
		set
		{
			whuHMHwOZsl = value;
			OnPropertyChanged("FoundationFamilies");
		}
	}

	public ObservableCollection<FoundationFamilyItem> IsolatedFamilies
	{
		[CompilerGenerated]
		get
		{
			return j00HMUUKptt;
		}
	}

	public ObservableCollection<FoundationFamilyItem> PileFamilies
	{
		[CompilerGenerated]
		get
		{
			return B8jHMLmynbt;
		}
	}

	public ObservableCollection<FoundationFamilyFilterItem> IsolatedSubcategories
	{
		[CompilerGenerated]
		get
		{
			return WsUHMCItbmc;
		}
	}

	public ObservableCollection<FoundationFamilyFilterItem> PileSubcategories
	{
		[CompilerGenerated]
		get
		{
			return x1vHMik0Tev;
		}
	}

	public bool HasHighlightedIsolated => IsolatedFamilies.Any((FoundationFamilyItem x) => x.IsHighlighted);

	public bool HasHighlightedPile => PileFamilies.Any((FoundationFamilyItem x) => x.IsHighlighted);

	public string StatusText
	{
		get
		{
			return v0vHMeZrKn3;
		}
		set
		{
			v0vHMeZrKn3 = value;
			OnPropertyChanged("StatusText");
		}
	}

	public ICommand DimAllFoundationsCommand
	{
		[CompilerGenerated]
		get
		{
			return skNHMllKAS5;
		}
	}

	public ICommand SelectFoundationsCommand
	{
		[CompilerGenerated]
		get
		{
			return hZoHMMewrBY;
		}
	}

	public ICommand SelectAllFamiliesCommand
	{
		[CompilerGenerated]
		get
		{
			return TSWHM9LXljL;
		}
	}

	public ICommand DeselectAllFamiliesCommand
	{
		[CompilerGenerated]
		get
		{
			return a33HMx3REic;
		}
	}

	public ICommand SelectAllSubcategoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return nYqHMmkvjGE;
		}
	}

	public ICommand DeselectAllSubcategoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return q2BHMjhGdXb;
		}
	}

	public ICommand ShowSubcategoryHelpCommand
	{
		[CompilerGenerated]
		get
		{
			return POYHMNi59kq;
		}
	}

	public ICommand SwapFamilyKindCommand
	{
		[CompilerGenerated]
		get
		{
			return uoJHMcsNlG4;
		}
	}

	public ICommand MoveHighlightedCommand
	{
		[CompilerGenerated]
		get
		{
			return bpGHMTfpnLQ;
		}
	}

	public HashSet<string> VLDHlNjtuH6(FoundationDimKind foundationDimKind_0)
	{
		return (from x in rfGHlTkW0fA(foundationDimKind_0)
			where x.IsSelected
			select x.Name).ToHashSet();
	}

	public HashSet<string> wv2HlcDqPAy(FoundationDimKind foundationDimKind_0)
	{
		return (from x in rfGHlTkW0fA(foundationDimKind_0)
			select x.Name).ToHashSet();
	}

	private ObservableCollection<FoundationFamilyFilterItem> rfGHlTkW0fA(FoundationDimKind foundationDimKind_0)
	{
		if (foundationDimKind_0 == FoundationDimKind.Isolated)
		{
			return IsolatedSubcategories;
		}
		return PileSubcategories;
	}

	private ObservableCollection<FoundationFamilyItem> mcZHl3osod3(FoundationDimKind foundationDimKind_0)
	{
		if (foundationDimKind_0 == FoundationDimKind.Isolated)
		{
			return IsolatedFamilies;
		}
		return PileFamilies;
	}

	public FoundationDimViewModel(UIDocument uidocument_1, Document document_1)
	{
		HLGHlkeEj2m = uidocument_1;
		rf2HlA8HTEg = document_1;
		FDkHlFjPkrH = document_1.ActiveView;
		skNHMllKAS5 = new BeamRelayCommand(plCHl1FYi91);
		hZoHMMewrBY = new BeamRelayCommand(SelectFoundations);
		TSWHM9LXljL = new BeamRelayCommand((object object_3) =>
		{
			FsGHlG82biB(object_3, bool_5: true);
		});
		a33HMx3REic = new BeamRelayCommand((object object_3) =>
		{
			FsGHlG82biB(object_3, bool_5: false);
		});
		nYqHMmkvjGE = new BeamRelayCommand((object object_3) =>
		{
			FRHHlhoL7xU(object_3, bool_5: true);
		});
		q2BHMjhGdXb = new BeamRelayCommand((object object_3) =>
		{
			FRHHlhoL7xU(object_3, bool_5: false);
		});
		POYHMNi59kq = new BeamRelayCommand(RLbHlImq1cI);
		uoJHMcsNlG4 = new BeamRelayCommand(SrGHlb87O9U);
		bpGHMTfpnLQ = new BeamRelayCommand(fBlHlv8pXDv);
		WNMHlZKTD9b();
	}

	public void WNMHlZKTD9b()
	{
		kaEHlYsw9sa = (from DimensionType x in new FilteredElementCollector(rf2HlA8HTEg).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear
			orderby x.Name
			select x).ToList();
		aVJHlyOj9WP();
		MNZHlPyyVwm();
		FoundationGridDimSettings foundationGridDimSettings_ = dcfHlS8AIAS();
		ydwHlJPWhMZ();
		IFSHlRHb1Ud(FoundationDimKind.Isolated, foundationGridDimSettings_);
		IFSHlRHb1Ud(FoundationDimKind.PileCap, foundationGridDimSettings_);
		X3MHlXY36H5();
	}

	private void MNZHlPyyVwm()
	{
		SMAHM3nxQrE.Clear();
		List<FamilyInstance> list = (from f in new FilteredElementCollector(rf2HlA8HTEg, ((Element)FDkHlFjPkrH).Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().OfType<FamilyInstance>()
			where f.Symbol != null && f.Symbol.Family != null
			group f by f.Symbol.Id.ToString() into g
			select g.First()).ToList();
		using Options options = new Options
		{
			ComputeReferences = false,
			View = (View)FDkHlFjPkrH,
			IncludeNonVisibleObjects = false
		};
		foreach (FamilyInstance item in list)
		{
			string key = item.Symbol.Family.Name + ":" + item.Symbol.Name;
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			try
			{
				GeometryElement geometryElement = ((Element)item).get_Geometry(options);
				if (geometryElement != null)
				{
					lBcHl04wQEf(geometryElement, dictionary);
				}
			}
			catch
			{
			}
			SMAHM3nxQrE[key] = dictionary;
		}
	}

	private void IFSHlRHb1Ud(FoundationDimKind foundationDimKind_0, FoundationGridDimSettings foundationGridDimSettings_0 = null)
	{
		ObservableCollection<FoundationFamilyFilterItem> observableCollection = rfGHlTkW0fA(foundationDimKind_0);
		Dictionary<string, bool> dictionary = observableCollection.ToDictionary((FoundationFamilyFilterItem x) => x.Name, (FoundationFamilyFilterItem x) => x.IsSelected);
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		foreach (FoundationFamilyItem item in mcZHl3osod3(foundationDimKind_0))
		{
			if (item.IsFloorBased || !SMAHM3nxQrE.TryGetValue(item.UniqueKey, out var value))
			{
				continue;
			}
			foreach (KeyValuePair<string, int> item2 in value)
			{
				dictionary2[item2.Key] = ((!dictionary2.TryGetValue(item2.Key, out var value2)) ? item2.Value : (value2 + item2.Value));
			}
		}
		zaSHMZBnrWt.TryGetValue(foundationDimKind_0, out var value3);
		observableCollection.Clear();
		foreach (KeyValuePair<string, int> item3 in dictionary2.OrderBy((KeyValuePair<string, int> x) => x.Key))
		{
			bool isSelected = true;
			if (!dictionary.TryGetValue(item3.Key, out var value4))
			{
				if (value3.Item2 != null && value3.Item1 != null && value3.Item1.Count > 0 && value3.Item2.Contains(item3.Key))
				{
					isSelected = value3.Item1.Contains(item3.Key);
				}
			}
			else
			{
				isSelected = value4;
			}
			observableCollection.Add(new FoundationFamilyFilterItem
			{
				Name = item3.Key,
				Count = item3.Value,
				IsSelected = isSelected
			});
		}
	}

	private void ydwHlJPWhMZ()
	{
		IsolatedFamilies.Clear();
		PileFamilies.Clear();
		foreach (FoundationFamilyItem item in whuHMHwOZsl)
		{
			item.IsHighlighted = false;
			mcZHl3osod3(item.Kind).Add(item);
		}
		OnPropertyChanged("HasHighlightedIsolated");
		OnPropertyChanged("HasHighlightedPile");
	}

	private void L32HlDY6mcZ(IEnumerable<FoundationFamilyItem> ienumerable_0)
	{
		List<FoundationFamilyItem> list = ienumerable_0?.Where((FoundationFamilyItem x) => x != null).ToList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		foreach (FoundationFamilyItem item in list)
		{
			item.Kind = ((item.Kind == FoundationDimKind.Isolated) ? FoundationDimKind.PileCap : FoundationDimKind.Isolated);
			item.IsManualKind = true;
		}
		ydwHlJPWhMZ();
		IFSHlRHb1Ud(FoundationDimKind.Isolated);
		IFSHlRHb1Ud(FoundationDimKind.PileCap);
		X3MHlXY36H5();
	}

	private void SrGHlb87O9U(object object_3)
	{
		if (object_3 is FoundationFamilyItem foundationFamilyItem)
		{
			L32HlDY6mcZ(new FoundationFamilyItem[1] { foundationFamilyItem });
		}
	}

	private void fBlHlv8pXDv(object object_3)
	{
		FoundationDimKind foundationDimKind_ = PedHlBc02rZ(object_3);
		L32HlDY6mcZ((from x in mcZHl3osod3(foundationDimKind_)
			where x.IsHighlighted
			select x).ToList());
	}

	private static FoundationDimKind PedHlBc02rZ(object object_3)
	{
		if (!(object_3 is FoundationDimKind))
		{
			if (string.Equals(object_3?.ToString(), "PileCap", StringComparison.OrdinalIgnoreCase))
			{
				return FoundationDimKind.PileCap;
			}
			return FoundationDimKind.Isolated;
		}
		return (FoundationDimKind)object_3;
	}

	private void FsGHlG82biB(object object_3, bool bool_5)
	{
		foreach (FoundationFamilyItem item in mcZHl3osod3(PedHlBc02rZ(object_3)))
		{
			item.IsSelected = bool_5;
		}
		X3MHlXY36H5();
	}

	private void FRHHlhoL7xU(object object_3, bool bool_5)
	{
		foreach (FoundationFamilyFilterItem item in rfGHlTkW0fA(PedHlBc02rZ(object_3)))
		{
			item.IsSelected = bool_5;
		}
	}

	public static FoundationDimKind twQHlw92TQO(string string_1, string string_2, bool bool_5)
	{
		if (bool_5)
		{
			return FoundationDimKind.PileCap;
		}
		string yltZCtJeTW3 = ApJHlQI38OJ(string_1 + " " + string_2).ToLowerInvariant();
		if (!new string[3] { "coc", "pile", "dai" }.Any((string k) => yltZCtJeTW3.Contains(k)))
		{
			return FoundationDimKind.Isolated;
		}
		return FoundationDimKind.PileCap;
	}

	private static string ApJHlQI38OJ(string string_1)
	{
		if (!string.IsNullOrEmpty(string_1))
		{
			string text = string_1.Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD);
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			string text2 = text;
			foreach (char c in text2)
			{
				if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
		}
		return string.Empty;
	}

	public FoundationDimKind pH9Hl6QRGa5(Element element_0)
	{
		string yhZZiVnwNdH = null;
		if (!(element_0 is FamilyInstance { Symbol: var symbol } familyInstance) || symbol?.Family == null)
		{
			if (element_0 is Floor { FloorType: not null } floor)
			{
				yhZZiVnwNdH = "Slab:" + floor.FloorType.Name;
			}
		}
		else
		{
			yhZZiVnwNdH = familyInstance.Symbol.Family.Name + ":" + familyInstance.Symbol.Name;
		}
		FoundationFamilyItem foundationFamilyItem = ((yhZZiVnwNdH == null) ? null : whuHMHwOZsl.FirstOrDefault((FoundationFamilyItem x) => x.UniqueKey == yhZZiVnwNdH));
		if (foundationFamilyItem == null)
		{
			if (element_0 is FamilyInstance { Symbol: var symbol2 } familyInstance2 && symbol2?.Family != null)
			{
				return twQHlw92TQO(familyInstance2.Symbol.Family.Name, familyInstance2.Symbol.Name, bool_5: false);
			}
			return FoundationDimKind.PileCap;
		}
		return foundationFamilyItem.Kind;
	}

	private void BC4HlrfOIvo(object sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "IsHighlighted"))
		{
			if (e.PropertyName == "IsSelected")
			{
				X3MHlXY36H5();
			}
		}
		else
		{
			OnPropertyChanged("HasHighlightedIsolated");
			OnPropertyChanged("HasHighlightedPile");
		}
	}

	private void X3MHlXY36H5()
	{
		int num = Enumerable.Count(IsolatedFamilies, (FoundationFamilyItem x) => x.IsSelected);
		int num2 = Enumerable.Count(PileFamilies, (FoundationFamilyItem x) => x.IsSelected);
		StatusText = string.Format(DetailingStrings.FoundationGridDim_StatusFormat, num, num2);
	}

	private void lBcHl04wQEf(GeometryElement geometryElement_0, Dictionary<string, int> dictionary_3)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is GeometryInstance geometryInstance))
			{
				if (!(item is Solid solid))
				{
					if (item is Curve curve)
					{
						E2UHl25IsMU(dyQHlfECy1a(curve.GraphicsStyleId), dictionary_3);
					}
				}
				else if (!solid.Faces.IsEmpty)
				{
					E2UHl25IsMU(dyQHlfECy1a(solid.GraphicsStyleId), dictionary_3);
				}
				continue;
			}
			GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
			if (!(instanceGeometry != null))
			{
				GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
				if (symbolGeometry != null)
				{
					lBcHl04wQEf(symbolGeometry, dictionary_3);
				}
			}
			else
			{
				lBcHl04wQEf(instanceGeometry, dictionary_3);
			}
		}
	}

	private void E2UHl25IsMU(string string_1, Dictionary<string, int> dictionary_3)
	{
		if (!string.IsNullOrEmpty(string_1))
		{
			dictionary_3[string_1] = ((!dictionary_3.TryGetValue(string_1, out var value)) ? 1 : (value + 1));
		}
	}

	private string dyQHlfECy1a(ElementId elementId_0)
	{
		if (!(elementId_0 == null) && !(elementId_0 == ElementId.InvalidElementId))
		{
			Category category = (rf2HlA8HTEg.GetElement(elementId_0) as GraphicsStyle)?.GraphicsStyleCategory;
			if (category == null || string.IsNullOrEmpty(category.Name))
			{
				return "<Không gán Subcategory>";
			}
			return category.Name;
		}
		return "<Không gán Subcategory>";
	}

	private void RLbHlImq1cI(object object_3)
	{
		TaskDialog taskDialog = new TaskDialog(Strings.Common_Dialog_Notice);
		taskDialog.MainInstruction = DetailingStrings.FoundationGridDim_HuongDanSubcategoryTieuDe;
		taskDialog.MainContent = DetailingStrings.FoundationGridDim_HuongDanSubcategoryNoiDung;
		taskDialog.CommonButtons = TaskDialogCommonButtons.Close;
		taskDialog.Show();
	}

	private void aVJHlyOj9WP()
	{
		whuHMHwOZsl.Clear();
		List<Element> source = new FilteredElementCollector(rf2HlA8HTEg, ((Element)FDkHlFjPkrH).Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToList();
		List<FoundationFamilyItem> first = (from f in source.OfType<FamilyInstance>()
			where f.Symbol != null && f.Symbol.Family != null
			group f by new
			{
				FamilyName = f.Symbol.Family.Name,
				TypeName = f.Symbol.Name
			} into g
			select new FoundationFamilyItem
			{
				FamilyName = g.Key.FamilyName,
				TypeName = g.Key.TypeName,
				Count = g.Count(),
				IsFloorBased = false,
				IsSelected = true
			} into x
			orderby x.FamilyName, x.TypeName
			select x).ToList();
		List<FoundationFamilyItem> second = (from f in source.OfType<Floor>()
			where f.FloorType != null
			group f by f.FloorType.Name into g
			select new FoundationFamilyItem
			{
				FamilyName = "Foundation Slab",
				TypeName = g.Key,
				Count = g.Count(),
				IsFloorBased = true,
				IsSelected = true
			} into x
			orderby x.TypeName
			select x).ToList();
		foreach (FoundationFamilyItem item in first.Concat(second))
		{
			item.Kind = twQHlw92TQO(item.FamilyName, item.TypeName, item.IsFloorBased);
			item.IsManualKind = false;
			item.PropertyChanged += BC4HlrfOIvo;
			whuHMHwOZsl.Add(item);
		}
	}

	private FoundationGridDimSettings dcfHlS8AIAS()
	{
		string path = K9vHl5g0jmm();
		if (File.Exists(path))
		{
			try
			{
				string json = File.ReadAllText(path, Encoding.UTF8);
				FoundationGridDimSettings mPFZiU9dQZi = JsonSerializer.Deserialize<FoundationGridDimSettings>(json);
				if (mPFZiU9dQZi != null)
				{
					SelectedDimensionType = kaEHlYsw9sa.FirstOrDefault((DimensionType x) => x.Name == mPFZiU9dQZi.DimensionTypeName) ?? kaEHlYsw9sa.FirstOrDefault();
					OffsetToFoundation = mPFZiU9dQZi.OffsetToFoundation;
					CreateOverallDimension = mPFZiU9dQZi.CreateOverallDimension;
					DimTop = mPFZiU9dQZi.DimTop;
					DimBottom = mPFZiU9dQZi.DimBottom;
					DimLeft = mPFZiU9dQZi.DimLeft;
					DimRight = mPFZiU9dQZi.DimRight;
					ojiHMPNlO6f = mPFZiU9dQZi.FamilyKindMap ?? new Dictionary<string, string>();
					foreach (FoundationFamilyItem item in whuHMHwOZsl)
					{
						if (ojiHMPNlO6f.TryGetValue(item.UniqueKey, out var value) && Enum.TryParse<FoundationDimKind>(value, out var result))
						{
							item.Kind = result;
							item.IsManualKind = true;
						}
					}
					zaSHMZBnrWt[FoundationDimKind.Isolated] = QaAHlWd0noZ(mPFZiU9dQZi.IsolatedSelectedSubcategories ?? mPFZiU9dQZi.SelectedSubcategories, mPFZiU9dQZi.IsolatedKnownSubcategories ?? mPFZiU9dQZi.KnownSubcategories);
					zaSHMZBnrWt[FoundationDimKind.PileCap] = QaAHlWd0noZ(mPFZiU9dQZi.PileSelectedSubcategories ?? mPFZiU9dQZi.SelectedSubcategories, mPFZiU9dQZi.PileKnownSubcategories ?? mPFZiU9dQZi.KnownSubcategories);
				}
				return mPFZiU9dQZi;
			}
			catch
			{
				ElementId eTaZiCAIPYM = rf2HlA8HTEg.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
				SelectedDimensionType = kaEHlYsw9sa.FirstOrDefault((DimensionType x) => x.Id == eTaZiCAIPYM) ?? kaEHlYsw9sa.FirstOrDefault();
				return null;
			}
		}
		ElementId GesZisyMi7W = rf2HlA8HTEg.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
		SelectedDimensionType = kaEHlYsw9sa.FirstOrDefault((DimensionType x) => x.Id == GesZisyMi7W) ?? kaEHlYsw9sa.FirstOrDefault();
		return null;
	}

	private static (HashSet<string>, HashSet<string>) QaAHlWd0noZ(List<string> list_1, List<string> list_2)
	{
		HashSet<string> hashSet = ((list_1 == null) ? new HashSet<string>() : list_1.ToHashSet());
		HashSet<string> item = ((list_2 != null && list_2.Count > 0) ? list_2.ToHashSet() : hashSet);
		return (hashSet, item);
	}

	public void xh6Hl8ONNIK()
	{
		FoundationGridDimSettings foundationGridDimSettings = new FoundationGridDimSettings
		{
			DimensionTypeName = SelectedDimensionType?.Name,
			OffsetToFoundation = OffsetToFoundation,
			CreateOverallDimension = CreateOverallDimension,
			DimTop = DimTop,
			DimBottom = DimBottom,
			DimLeft = DimLeft,
			DimRight = DimRight,
			IsolatedSelectedSubcategories = (from x in IsolatedSubcategories
				where x.IsSelected
				select x.Name).ToList(),
			IsolatedKnownSubcategories = IsolatedSubcategories.Select((FoundationFamilyFilterItem x) => x.Name).ToList(),
			PileSelectedSubcategories = (from x in PileSubcategories
				where x.IsSelected
				select x.Name).ToList(),
			PileKnownSubcategories = PileSubcategories.Select((FoundationFamilyFilterItem x) => x.Name).ToList()
		};
		if (ojiHMPNlO6f != null)
		{
			foreach (KeyValuePair<string, string> item in ojiHMPNlO6f)
			{
				foundationGridDimSettings.FamilyKindMap[item.Key] = item.Value;
			}
		}
		foreach (FoundationFamilyItem item2 in whuHMHwOZsl)
		{
			if (!item2.IsManualKind)
			{
				foundationGridDimSettings.FamilyKindMap.Remove(item2.UniqueKey);
			}
			else
			{
				foundationGridDimSettings.FamilyKindMap[item2.UniqueKey] = item2.Kind.ToString();
			}
		}
		try
		{
			string path = K9vHl5g0jmm();
			string directoryName = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonSerializer.Serialize(foundationGridDimSettings, new JsonSerializerOptions
			{
				WriteIndented = true
			});
			File.WriteAllText(path, contents);
		}
		catch
		{
		}
	}

	private string K9vHl5g0jmm()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "FoundationGridDimSettings.json");
	}

	private void RM3HluQRWNv(object object_3, FoundationDimAction foundationDimAction_1)
	{
		PendingAction = foundationDimAction_1;
		if (object_3 is Window window)
		{
			try
			{
				window.DialogResult = true;
			}
			catch
			{
				window.Close();
			}
		}
	}

	private void plCHl1FYi91(object object_3)
	{
		RM3HluQRWNv(object_3, FoundationDimAction.DimAll);
	}

	private void SelectFoundations(object parameter)
	{
		RM3HluQRWNv(parameter, FoundationDimAction.PickAndDim);
	}

	public void LrkHl7d1lFb()
	{
		try
		{
			xh6Hl8ONNIK();
			List<FoundationFamilyItem> source = FoundationFamilies.Where((FoundationFamilyItem x) => x.IsSelected).ToList();
			HashSet<string> mV5ZilZNsrw = (from x in source
				where !x.IsFloorBased
				select x.UniqueKey).ToHashSet();
			HashSet<string> wPcZiMAFLOY = (from x in source
				where x.IsFloorBased
				select x.TypeName).ToHashSet();
			if (mV5ZilZNsrw.Count == 0 && wPcZiMAFLOY.Count == 0)
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_SelectAtLeast1FoundationType);
				return;
			}
			List<Element> source2 = new FilteredElementCollector(rf2HlA8HTEg, ((Element)FDkHlFjPkrH).Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToList();
			List<Element> first = (from f in source2.OfType<FamilyInstance>()
				where f.Symbol != null && f.Symbol.Family != null && mV5ZilZNsrw.Contains(f.Symbol.Family.Name + ":" + f.Symbol.Name)
				select f).Cast<Element>().ToList();
			List<Element> second = (from f in source2.OfType<Floor>()
				where f.FloorType != null && wPcZiMAFLOY.Contains(f.FloorType.Name)
				select f).Cast<Element>().ToList();
			List<Element> list = first.Concat(second).ToList();
			if (list.Count != 0)
			{
				int num = new FoundationDimService(HLGHlkeEj2m, this).x3V3FJUQei(list);
				if (num <= 0)
				{
					TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_NoDimCreatedCheckGrid);
				}
				else
				{
					TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_CreatedDimForFoundations, num, list.Count));
				}
			}
			else
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoFoundationOfType);
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, ex.Message);
		}
	}

	public void VP0HlOgINcC()
	{
		try
		{
			xh6Hl8ONNIK();
			List<FoundationFamilyItem> source = FoundationFamilies.Where((FoundationFamilyItem x) => x.IsSelected).ToList();
			HashSet<string> hashSet_ = (from x in source
				where !x.IsFloorBased
				select x.UniqueKey).ToHashSet();
			HashSet<string> hashSet_2 = (from x in source
				where x.IsFloorBased
				select x.TypeName).ToHashSet();
			IList<Reference> list;
			try
			{
				list = HLGHlkeEj2m.Selection.PickObjects(ObjectType.Element, new FoundationElementSelectionFilter(hashSet_, hashSet_2), "Chọn các móng để dim (ESC để hủy)");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return;
			}
			if (list == null || list.Count == 0)
			{
				return;
			}
			List<Element> list2 = (from reference_0 in list
				select rf2HlA8HTEg.GetElement(reference_0) into f
				where f != null
				select f).ToList();
			if (list2.Count == 0)
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoValidFoundation);
				return;
			}
			int num = new FoundationDimService(HLGHlkeEj2m, this).x3V3FJUQei(list2);
			if (num > 0)
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_CreatedDimForFoundations, num, list2.Count));
			}
			else
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_NoDimCreatedCheckGrid);
			}
		}
		catch (Exception ex2)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, ex2.Message);
		}
	}

	public bool g7tHlqvuTl2()
	{
		PendingAction = FoundationDimAction.None;
		FoundationGridDimWindow foundationGridDimWindow = new FoundationGridDimWindow
		{
			DataContext = this
		};
		try
		{
			Process currentProcess = Process.GetCurrentProcess();
			if (currentProcess.MainWindowHandle != IntPtr.Zero)
			{
				new WindowInteropHelper(foundationGridDimWindow).Owner = currentProcess.MainWindowHandle;
			}
		}
		catch
		{
		}
		return foundationGridDimWindow.ShowDialog() == true;
	}

	[CompilerGenerated]
	private void n4lHlg3WkaR(object object_3)
	{
		FsGHlG82biB(object_3, bool_5: true);
	}

	[CompilerGenerated]
	private void YOcHla5Au1g(object object_3)
	{
		FsGHlG82biB(object_3, bool_5: false);
	}

	[CompilerGenerated]
	private void BKjHlKvUS1T(object object_3)
	{
		FRHHlhoL7xU(object_3, bool_5: true);
	}

	[CompilerGenerated]
	private void MJGHlENVdG1(object object_3)
	{
		FRHHlhoL7xU(object_3, bool_5: false);
	}

	[CompilerGenerated]
	private Element MQCHl4hr5fF(Reference reference_0)
	{
		return rf2HlA8HTEg.GetElement(reference_0);
	}

	internal static bool mDZgKhwm96rl3BR69ARN()
	{
		return V7divSwmMhvfVlc4i2CR == null;
	}
}
