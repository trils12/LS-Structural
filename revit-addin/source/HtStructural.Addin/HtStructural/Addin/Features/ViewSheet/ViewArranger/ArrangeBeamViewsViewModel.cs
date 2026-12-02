using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Data;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Services;
using HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

namespace HtStructural.Addin.Features.ViewSheet.ViewArranger;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

using View = Autodesk.Revit.DB.View;

public class ArrangeBeamViewsViewModel : INotifyPropertyChanged
{
	private readonly Document D9DLHS8xoUr;

	private static readonly Dictionary<string, BoundingBoxXYZ> axeLHWAF1aF;

	private static readonly HashSet<string> bhCLH8hT39C;

	[CompilerGenerated]
	private readonly Dictionary<ElementId, BeamViewSizeInfo> J4pLH5c2uRN = new Dictionary<ElementId, BeamViewSizeInfo>();

	[CompilerGenerated]
	private readonly Dictionary<string, List<BeamViewSizeInfo>> V3BLHupnMO3 = new Dictionary<string, List<BeamViewSizeInfo>>(StringComparer.OrdinalIgnoreCase);

	private List<BeamViewSizeInfo> mTdLH1SJml3 = new List<BeamViewSizeInfo>();

	[CompilerGenerated]
	private readonly ObservableCollection<VirtualSheet> DuvLH7ZhDMs = new ObservableCollection<VirtualSheet>();

	private VirtualSheet dSALHOUWTiO;

	[CompilerGenerated]
	private Action GyyLHqTr0g0;

	[CompilerGenerated]
	private ObservableCollection<BeamViewItem> AyyLHgMa1Em = new ObservableCollection<BeamViewItem>();

	[CompilerGenerated]
	private ObservableCollection<BeamSheetItem> SdWLHaNNKR1 = new ObservableCollection<BeamSheetItem>();

	[CompilerGenerated]
	private ICollectionView C6wLHKVQ9KZ;

	[CompilerGenerated]
	private ICollectionView qyjLHEaiQqt;

	private string QvbLH4tsGwe = string.Empty;

	private string A5oLHobXgd9 = string.Empty;

	private bool V51LHkHQj5D = true;

	private bool vcOLHAeDRd1 = true;

	private string wFPLHFoerkK = "MCN";

	[CompilerGenerated]
	private XYZ CPSLHYUlFOy;

	[CompilerGenerated]
	private XYZ aTfLHd58PVp;

	private double sbfLHpr1Y3J = 400.0;

	private double TpgLHt8Uqne = -100.0;

	private bool o3RLHzda0Sy;

	private string IvvLUVxj5Af = "{OriginalName} ĐOẠN {Index}-{Total}";

	[CompilerGenerated]
	private ObservableCollection<FamilySymbol> xL7LUnUdQA3;

	private FamilySymbol ktTLUsObhTW;

	private bool GWHLUHFOwRg;

	private bool np9LUU8iG5M;

	private string kbSLULlaHWt = "Chưa chọn vùng bố trí";

	private double AW6LUChlWLS = 15.0;

	private double dy2LUiJAr9y = 15.0;

	private double JoRLUekvhsD = 10.0;

	private double lrYLUlLCUhd = 10.0;

	private double xDVLUM3j42y = 15.0;

	private double o7cLU9oxXUj = 10.0;

	private double GWtLUxQQ18b = 15.0;

	private double AS8LUmSi3cU = 5.0;

	private double dhbLUjdWfP8 = 5.0;

	private double h60LUN8UF9Q = 5.0;

	private int lHOLUcDtCHV = 1;

	private ObservableCollection<ViewportTypeItem> M0xLUTyWBHT = new ObservableCollection<ViewportTypeItem>();

	private ViewportTypeItem XO8LU3R6ywZ;

	private bool E8PLUZrWas6;

	private bool BmtLUPY59cr;

	private ObservableCollection<TitleBlockTypeItem> QwVLURotU81 = new ObservableCollection<TitleBlockTypeItem>();

	private TitleBlockTypeItem mInLUJ9764V;

	private ViewportTypeItem qEWLUDWYepH;

	internal static object QXYsWuwXGXQwuovOfeQV;

	public Dictionary<ElementId, BeamViewSizeInfo> ViewSizeCache
	{
		[CompilerGenerated]
		get
		{
			return J4pLH5c2uRN;
		}
	}

	public Dictionary<string, List<BeamViewSizeInfo>> BeamToMcnViewsMap
	{
		[CompilerGenerated]
		get
		{
			return V3BLHupnMO3;
		}
	}

	public ObservableCollection<VirtualSheet> VirtualSheets
	{
		[CompilerGenerated]
		get
		{
			return DuvLH7ZhDMs;
		}
	}

	public VirtualSheet SelectedVirtualSheet
	{
		get
		{
			return dSALHOUWTiO;
		}
		set
		{
			dSALHOUWTiO = value;
			QArLsYCUZVl("SelectedVirtualSheet");
		}
	}

	public ObservableCollection<BeamViewItem> Views
	{
		[CompilerGenerated]
		get
		{
			return AyyLHgMa1Em;
		}
		[CompilerGenerated]
		set
		{
			AyyLHgMa1Em = value;
		}
	}

	public ObservableCollection<BeamSheetItem> Sheets
	{
		[CompilerGenerated]
		get
		{
			return SdWLHaNNKR1;
		}
		[CompilerGenerated]
		set
		{
			SdWLHaNNKR1 = value;
		}
	}

	public ICollectionView FilteredViews
	{
		[CompilerGenerated]
		get
		{
			return C6wLHKVQ9KZ;
		}
		[CompilerGenerated]
		set
		{
			C6wLHKVQ9KZ = value;
		}
	}

	public ICollectionView FilteredSheets
	{
		[CompilerGenerated]
		get
		{
			return qyjLHEaiQqt;
		}
		[CompilerGenerated]
		set
		{
			qyjLHEaiQqt = value;
		}
	}

	public string SearchViewText
	{
		get
		{
			return QvbLH4tsGwe;
		}
		set
		{
			QvbLH4tsGwe = value;
			QArLsYCUZVl("SearchViewText");
			ICollectionView filteredViews = FilteredViews;
			if (filteredViews != null)
			{
				filteredViews.Refresh();
			}
		}
	}

	public string SearchSheetText
	{
		get
		{
			return A5oLHobXgd9;
		}
		set
		{
			A5oLHobXgd9 = value;
			QArLsYCUZVl("SearchSheetText");
			ICollectionView filteredSheets = FilteredSheets;
			if (filteredSheets != null)
			{
				filteredSheets.Refresh();
			}
		}
	}

	public bool IsOptionA
	{
		get
		{
			return V51LHkHQj5D;
		}
		set
		{
			if (V51LHkHQj5D != value)
			{
				V51LHkHQj5D = value;
				QArLsYCUZVl("IsOptionA");
				QArLsYCUZVl("IsOptionB");
				sfVLHiAdt3q();
			}
		}
	}

	public bool IsOptionB
	{
		get
		{
			return !IsOptionA;
		}
		set
		{
			if (value)
			{
				IsOptionA = false;
			}
		}
	}

	public bool AutoSplitExceedingViews
	{
		get
		{
			return vcOLHAeDRd1;
		}
		set
		{
			vcOLHAeDRd1 = value;
			QArLsYCUZVl("AutoSplitExceedingViews");
			sfVLHiAdt3q();
		}
	}

	public string McnPrefix
	{
		get
		{
			return wFPLHFoerkK;
		}
		set
		{
			wFPLHFoerkK = value;
			QArLsYCUZVl("McnPrefix");
			sfVLHiAdt3q();
		}
	}

	public XYZ Pick1
	{
		[CompilerGenerated]
		get
		{
			return CPSLHYUlFOy;
		}
		[CompilerGenerated]
		set
		{
			CPSLHYUlFOy = value;
		}
	}

	public XYZ Pick2
	{
		[CompilerGenerated]
		get
		{
			return aTfLHd58PVp;
		}
		[CompilerGenerated]
		set
		{
			aTfLHd58PVp = value;
		}
	}

	public double SplitOffset
	{
		get
		{
			return sbfLHpr1Y3J;
		}
		set
		{
			sbfLHpr1Y3J = value;
			QArLsYCUZVl("SplitOffset");
		}
	}

	public double BreakLineExtension
	{
		get
		{
			return TpgLHt8Uqne;
		}
		set
		{
			TpgLHt8Uqne = value;
			QArLsYCUZVl("BreakLineExtension");
		}
	}

	public bool UseMarkNaming
	{
		get
		{
			return o3RLHzda0Sy;
		}
		set
		{
			o3RLHzda0Sy = value;
			QArLsYCUZVl("UseMarkNaming");
			K89LsoS8C3K();
		}
	}

	public string NamingFormat
	{
		get
		{
			return IvvLUVxj5Af;
		}
		set
		{
			IvvLUVxj5Af = value;
			QArLsYCUZVl("NamingFormat");
		}
	}

	public ObservableCollection<FamilySymbol> BreakLineFamilies
	{
		[CompilerGenerated]
		get
		{
			return xL7LUnUdQA3;
		}
		[CompilerGenerated]
		set
		{
			xL7LUnUdQA3 = value;
		}
	}

	public FamilySymbol SelectedBreakLine
	{
		get
		{
			return ktTLUsObhTW;
		}
		set
		{
			ktTLUsObhTW = value;
			QArLsYCUZVl("SelectedBreakLine");
		}
	}

	public bool HasPickedRegion
	{
		get
		{
			return GWHLUHFOwRg;
		}
		set
		{
			GWHLUHFOwRg = value;
			QArLsYCUZVl("HasPickedRegion");
			QArLsYCUZVl("HasLayoutRegion");
			sfVLHiAdt3q();
		}
	}

	public bool HasLayoutRegion
	{
		get
		{
			if (!HasPickedRegion)
			{
				return np9LUU8iG5M;
			}
			return true;
		}
	}

	public string PickStatus
	{
		get
		{
			return kbSLULlaHWt;
		}
		set
		{
			kbSLULlaHWt = value;
			QArLsYCUZVl("PickStatus");
		}
	}

	public double McdVerticalSpacing
	{
		get
		{
			return AW6LUChlWLS;
		}
		set
		{
			AW6LUChlWLS = value;
			QArLsYCUZVl("McdVerticalSpacing");
			sfVLHiAdt3q();
		}
	}

	public double McdHorizontalSpacing
	{
		get
		{
			return dy2LUiJAr9y;
		}
		set
		{
			dy2LUiJAr9y = value;
			QArLsYCUZVl("McdHorizontalSpacing");
			sfVLHiAdt3q();
		}
	}

	public double McnHorizontalSpacing
	{
		get
		{
			return JoRLUekvhsD;
		}
		set
		{
			JoRLUekvhsD = value;
			QArLsYCUZVl("McnHorizontalSpacing");
			sfVLHiAdt3q();
		}
	}

	public double McnRowVerticalSpacing
	{
		get
		{
			return lrYLUlLCUhd;
		}
		set
		{
			lrYLUlLCUhd = value;
			QArLsYCUZVl("McnRowVerticalSpacing");
			sfVLHiAdt3q();
		}
	}

	public double McnToMcdHorizontalSpacing
	{
		get
		{
			return xDVLUM3j42y;
		}
		set
		{
			xDVLUM3j42y = value;
			QArLsYCUZVl("McnToMcdHorizontalSpacing");
			sfVLHiAdt3q();
		}
	}

	public double McnToMcdVerticalSpacing
	{
		get
		{
			return o7cLU9oxXUj;
		}
		set
		{
			o7cLU9oxXUj = value;
			QArLsYCUZVl("McnToMcdVerticalSpacing");
			sfVLHiAdt3q();
		}
	}

	public double LabelOffsetX
	{
		get
		{
			return GWtLUxQQ18b;
		}
		set
		{
			GWtLUxQQ18b = value;
			QArLsYCUZVl("LabelOffsetX");
		}
	}

	public double LabelOffsetY
	{
		get
		{
			return AS8LUmSi3cU;
		}
		set
		{
			AS8LUmSi3cU = value;
			QArLsYCUZVl("LabelOffsetY");
		}
	}

	public double McdLabelOffsetY
	{
		get
		{
			return dhbLUjdWfP8;
		}
		set
		{
			dhbLUjdWfP8 = value;
			QArLsYCUZVl("McdLabelOffsetY");
		}
	}

	public double McnLabelOffsetY
	{
		get
		{
			return h60LUN8UF9Q;
		}
		set
		{
			h60LUN8UF9Q = value;
			QArLsYCUZVl("McnLabelOffsetY");
		}
	}

	public int LabelAlign
	{
		get
		{
			return lHOLUcDtCHV;
		}
		set
		{
			lHOLUcDtCHV = value;
			QArLsYCUZVl("LabelAlign");
			QArLsYCUZVl("IsLabelLeft");
			QArLsYCUZVl("IsLabelCenter");
			QArLsYCUZVl("IsLabelRight");
		}
	}

	public bool IsLabelLeft
	{
		get
		{
			return LabelAlign == 0;
		}
		set
		{
			if (value)
			{
				LabelAlign = 0;
			}
		}
	}

	public bool IsLabelCenter
	{
		get
		{
			return LabelAlign == 1;
		}
		set
		{
			if (value)
			{
				LabelAlign = 1;
			}
		}
	}

	public bool IsLabelRight
	{
		get
		{
			return LabelAlign == 2;
		}
		set
		{
			if (value)
			{
				LabelAlign = 2;
			}
		}
	}

	public ObservableCollection<ViewportTypeItem> ViewportTypes
	{
		get
		{
			return M0xLUTyWBHT;
		}
		set
		{
			M0xLUTyWBHT = value;
			QArLsYCUZVl("ViewportTypes");
		}
	}

	public ViewportTypeItem SelectedMcdViewportType
	{
		get
		{
			return XO8LU3R6ywZ;
		}
		set
		{
			XO8LU3R6ywZ = value;
			QArLsYCUZVl("SelectedMcdViewportType");
		}
	}

	public ObservableCollection<TitleBlockTypeItem> TitleBlocks
	{
		get
		{
			return QwVLURotU81;
		}
		set
		{
			QwVLURotU81 = value;
			QArLsYCUZVl("TitleBlocks");
		}
	}

	public TitleBlockTypeItem SelectedTitleBlock
	{
		get
		{
			return mInLUJ9764V;
		}
		set
		{
			if (mInLUJ9764V != value)
			{
				mInLUJ9764V = value;
				QArLsYCUZVl("SelectedTitleBlock");
				if (!BmtLUPY59cr)
				{
					GWHLUHFOwRg = false;
					QArLsYCUZVl("HasPickedRegion");
					QArLsYCUZVl("HasLayoutRegion");
					sfVLHiAdt3q();
				}
			}
		}
	}

	public ViewportTypeItem SelectedMcnViewportType
	{
		get
		{
			return qEWLUDWYepH;
		}
		set
		{
			qEWLUDWYepH = value;
			QArLsYCUZVl("SelectedMcnViewportType");
		}
	}

	public event Action LayoutUpdated
	{
		[CompilerGenerated]
		add
		{
			Action action = GyyLHqTr0g0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref GyyLHqTr0g0, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = GyyLHqTr0g0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref GyyLHqTr0g0, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void K89LsoS8C3K()
	{
		if (!UseMarkNaming)
		{
			NamingFormat = "{OriginalName} Đoạn {Index}-{Total}";
		}
		else
		{
			NamingFormat = "CHI TIẾT DẦM {Mark} - ĐOẠN {Index}-{Total}";
		}
	}

	public void g4TLskkCMon()
	{
		GWHLUHFOwRg = false;
		QArLsYCUZVl("HasPickedRegion");
		QArLsYCUZVl("HasLayoutRegion");
		sfVLHiAdt3q();
	}

	public void e5BLsA7axio(IEnumerable<BeamViewItem> ienumerable_0, bool bool_7)
	{
		if (ienumerable_0 == null)
		{
			return;
		}
		E8PLUZrWas6 = true;
		try
		{
			foreach (BeamViewItem item in ienumerable_0)
			{
				item.IsArrangeOnSheet = bool_7;
			}
		}
		finally
		{
			E8PLUZrWas6 = false;
		}
		gnpLHCvsbHy();
		sfVLHiAdt3q();
	}

	private void S5NLsFlwPnS()
	{
		BeamSheetItem beamSheetItem2 = PC2LHHtx1Y4().FirstOrDefault();
		if (beamSheetItem2 == null || !(D9DLHS8xoUr.GetElement(beamSheetItem2.Id) is ViewSheet viewSheet) || !(new FilteredElementCollector(D9DLHS8xoUr, viewSheet.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).FirstOrDefault() is FamilyInstance familyInstance))
		{
			return;
		}
		ElementId vHFP3JgvMGN = familyInstance.GetTypeId();
		TitleBlockTypeItem titleBlockTypeItem = TitleBlocks?.FirstOrDefault((TitleBlockTypeItem x) => x.Id == vHFP3JgvMGN);
		if (titleBlockTypeItem == null || mInLUJ9764V == titleBlockTypeItem)
		{
			return;
		}
		BmtLUPY59cr = true;
		try
		{
			SelectedTitleBlock = titleBlockTypeItem;
		}
		finally
		{
			BmtLUPY59cr = false;
		}
	}

	protected void QArLsYCUZVl([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public ArrangeBeamViewsViewModel(UIApplication uiapplication_0)
	{
		D9DLHS8xoUr = uiapplication_0.ActiveUIDocument.Document;
		List<View> list_ = AE3LszffnWJ();
		List<TitleBlockTypeItem> list = (from FamilySymbol x in new FilteredElementCollector(D9DLHS8xoUr).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol))
			orderby x.FamilyName, x.Name
			select new TitleBlockTypeItem(x)).ToList();
		TitleBlocks = new ObservableCollection<TitleBlockTypeItem>(list);
		List<FamilySymbol> list2 = (from FamilySymbol x in new FilteredElementCollector(D9DLHS8xoUr).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
			where x.Name.Contains("Break") || x.FamilyName.Contains("Break") || x.Name.Contains("Net ngat") || x.Name.Contains("nét ngắt")
			select x).ToList();
		BreakLineFamilies = new ObservableCollection<FamilySymbol>(list2);
		if (BreakLineFamilies.Any())
		{
			SelectedBreakLine = BreakLineFamilies.First();
		}
		List<ViewportTypeItem> list3 = (from ElementType x in new FilteredElementCollector(D9DLHS8xoUr).OfClass(typeof(ElementType))
			where ((Element)x).get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString() == "Viewport"
			orderby x.Name
			select new ViewportTypeItem(x)).ToList();
		ViewportTypes = new ObservableCollection<ViewportTypeItem>(list3);
		if (ViewportTypes.Any())
		{
			SelectedMcdViewportType = ViewportTypes.FirstOrDefault();
			SelectedMcnViewportType = ViewportTypes.FirstOrDefault();
		}
		FilteredViews = CollectionViewSource.GetDefaultView(Views);
		FilteredViews.Filter = (object object_1) =>
		{
			if (string.IsNullOrWhiteSpace(SearchViewText))
			{
				return true;
			}
			return object_1 is BeamViewItem beamViewItem2 && beamViewItem2.Name.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0;
		};
		FilteredSheets = CollectionViewSource.GetDefaultView(Sheets);
		FilteredSheets.Filter = (object object_1) =>
		{
			if (string.IsNullOrWhiteSpace(SearchSheetText))
			{
				return true;
			}
			if (!(object_1 is BeamSheetItem beamSheetItem2))
			{
				return false;
			}
			return beamSheetItem2.SheetNumber.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) >= 0 || beamSheetItem2.SheetName.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) >= 0;
		};
		try
		{
			View z4XP3wEWfCY = D9DLHS8xoUr.ActiveView;
			if (z4XP3wEWfCY != null && (z4XP3wEWfCY.ViewType == ViewType.Section || z4XP3wEWfCY.ViewType == ViewType.Detail))
			{
				BeamViewItem beamViewItem = Views.FirstOrDefault((BeamViewItem s) => s.Id == z4XP3wEWfCY.Id);
				if (beamViewItem != null)
				{
					beamViewItem.IsMcd = true;
					beamViewItem.IsArrangeOnSheet = true;
				}
			}
		}
		catch
		{
		}
		ArrangeBeamViewsSettings wuTP3GKwNF2 = ArrangeBeamViewsConfigStorage.D8CsCb3riIq();
		AutoSplitExceedingViews = wuTP3GKwNF2.AutoSplitExceedingViews;
		McnPrefix = wuTP3GKwNF2.McnPrefix;
		IsOptionA = wuTP3GKwNF2.IsOptionA;
		SplitOffset = wuTP3GKwNF2.SplitOffset;
		BreakLineExtension = wuTP3GKwNF2.BreakLineExtension;
		UseMarkNaming = wuTP3GKwNF2.UseMarkNaming;
		NamingFormat = wuTP3GKwNF2.NamingFormat;
		McdVerticalSpacing = wuTP3GKwNF2.McdVerticalSpacing;
		McdHorizontalSpacing = wuTP3GKwNF2.McdHorizontalSpacing;
		McnHorizontalSpacing = wuTP3GKwNF2.McnHorizontalSpacing;
		McnRowVerticalSpacing = wuTP3GKwNF2.McnRowVerticalSpacing;
		McnToMcdHorizontalSpacing = wuTP3GKwNF2.McnToMcdHorizontalSpacing;
		McnToMcdVerticalSpacing = wuTP3GKwNF2.McnToMcdVerticalSpacing;
		LabelOffsetX = wuTP3GKwNF2.LabelOffsetX;
		LabelOffsetY = wuTP3GKwNF2.LabelOffsetY;
		McdLabelOffsetY = wuTP3GKwNF2.McdLabelOffsetY;
		McnLabelOffsetY = wuTP3GKwNF2.McnLabelOffsetY;
		LabelAlign = wuTP3GKwNF2.LabelAlign;
		if (!string.IsNullOrEmpty(wuTP3GKwNF2.SelectedBreakLineFamilyName) && BreakLineFamilies != null)
		{
			FamilySymbol familySymbol = BreakLineFamilies.FirstOrDefault((FamilySymbol x) => x.Name == wuTP3GKwNF2.SelectedBreakLineFamilyName);
			if (familySymbol != null)
			{
				SelectedBreakLine = familySymbol;
			}
		}
		if (!string.IsNullOrEmpty(wuTP3GKwNF2.SelectedMcdViewportTypeName) && ViewportTypes != null)
		{
			ViewportTypeItem viewportTypeItem2 = ViewportTypes.FirstOrDefault((ViewportTypeItem x) => x.Name == wuTP3GKwNF2.SelectedMcdViewportTypeName);
			if (viewportTypeItem2 != null)
			{
				SelectedMcdViewportType = viewportTypeItem2;
			}
		}
		if (!string.IsNullOrEmpty(wuTP3GKwNF2.SelectedMcnViewportTypeName) && ViewportTypes != null)
		{
			ViewportTypeItem viewportTypeItem3 = ViewportTypes.FirstOrDefault((ViewportTypeItem x) => x.Name == wuTP3GKwNF2.SelectedMcnViewportTypeName);
			if (viewportTypeItem3 != null)
			{
				SelectedMcnViewportType = viewportTypeItem3;
			}
		}
		jVsLHLX7Xne(list_);
		BmtLUPY59cr = true;
		try
		{
			S5NLsFlwPnS();
			if (SelectedTitleBlock == null && !string.IsNullOrEmpty(wuTP3GKwNF2.SelectedTitleBlockName) && TitleBlocks != null)
			{
				SelectedTitleBlock = TitleBlocks.FirstOrDefault((TitleBlockTypeItem x) => x.DisplayName == wuTP3GKwNF2.SelectedTitleBlockName);
			}
			if (SelectedTitleBlock == null && TitleBlocks != null && TitleBlocks.Any())
			{
				if (new FilteredElementCollector(D9DLHS8xoUr).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).FirstOrDefault() is FamilyInstance familyInstance)
				{
					ElementId SOGP36npIoA = familyInstance.GetTypeId();
					SelectedTitleBlock = TitleBlocks.FirstOrDefault((TitleBlockTypeItem x) => x.Id == SOGP36npIoA);
				}
				if (SelectedTitleBlock == null)
				{
					SelectedTitleBlock = TitleBlocks.FirstOrDefault();
				}
			}
		}
		finally
		{
			BmtLUPY59cr = false;
		}
		sfVLHiAdt3q();
	}

	private void zgZLsdVZfjY(object sender, PropertyChangedEventArgs e)
	{
		if (!E8PLUZrWas6 && (e.PropertyName == "Role" || e.PropertyName == "IsArrangeOnSheet"))
		{
			gnpLHCvsbHy();
			sfVLHiAdt3q();
		}
	}

	private void IPxLspXWGYI(object sender, PropertyChangedEventArgs e)
	{
		if (!E8PLUZrWas6 && e.PropertyName == "IsSelected")
		{
			S5NLsFlwPnS();
			sfVLHiAdt3q();
		}
	}

	public void HIoLstxYCCv()
	{
		ArrangeBeamViewsSettings arrangeBeamViewsSettings = new ArrangeBeamViewsSettings
		{
			AutoSplitExceedingViews = AutoSplitExceedingViews,
			McnPrefix = McnPrefix,
			IsOptionA = IsOptionA,
			SplitOffset = SplitOffset,
			BreakLineExtension = BreakLineExtension,
			UseMarkNaming = UseMarkNaming,
			NamingFormat = NamingFormat,
			McdVerticalSpacing = McdVerticalSpacing,
			McdHorizontalSpacing = McdHorizontalSpacing,
			McnHorizontalSpacing = McnHorizontalSpacing,
			McnRowVerticalSpacing = McnRowVerticalSpacing,
			McnToMcdHorizontalSpacing = McnToMcdHorizontalSpacing,
			McnToMcdVerticalSpacing = McnToMcdVerticalSpacing,
			LabelOffsetX = LabelOffsetX,
			LabelOffsetY = LabelOffsetY,
			McdLabelOffsetY = McdLabelOffsetY,
			McnLabelOffsetY = McnLabelOffsetY,
			LabelAlign = LabelAlign
		};
		FamilySymbol selectedBreakLine = SelectedBreakLine;
		object obj;
		if (selectedBreakLine == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedBreakLine.Name;
			if (obj != null)
			{
				goto IL_00ef;
			}
		}
		obj = "";
		goto IL_00ef;
		IL_010c:
		object obj2;
		arrangeBeamViewsSettings.SelectedTitleBlockName = (string)obj2;
		ViewportTypeItem selectedMcdViewportType = SelectedMcdViewportType;
		object obj3;
		if (selectedMcdViewportType != null)
		{
			obj3 = selectedMcdViewportType.Name;
			if (obj3 != null)
			{
				goto IL_0123;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "";
		goto IL_0123;
		IL_015c:
		object obj4;
		arrangeBeamViewsSettings.SelectedMcnViewportTypeName = (string)obj4;
		ArrangeBeamViewsConfigStorage.XGTsCDtcR47(arrangeBeamViewsSettings);
		return;
		IL_0123:
		arrangeBeamViewsSettings.SelectedMcdViewportTypeName = (string)obj3;
		ViewportTypeItem selectedMcnViewportType = SelectedMcnViewportType;
		if (selectedMcnViewportType == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = selectedMcnViewportType.Name;
			if (obj4 != null)
			{
				goto IL_015c;
			}
		}
		obj4 = "";
		goto IL_015c;
		IL_00ef:
		arrangeBeamViewsSettings.SelectedBreakLineFamilyName = (string)obj;
		TitleBlockTypeItem selectedTitleBlock = SelectedTitleBlock;
		if (selectedTitleBlock != null)
		{
			obj2 = selectedTitleBlock.DisplayName;
			if (obj2 != null)
			{
				goto IL_010c;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_010c;
	}

	private List<View> AE3LszffnWJ()
	{
		ViewSheet viewSheet = D9DLHS8xoUr.ActiveView as ViewSheet;
		List<View> list = (from View v in new FilteredElementCollector(D9DLHS8xoUr).OfClass(typeof(View))
			where v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail
			where !v.IsTemplate
			select v).ToList();
		foreach (View item in list)
		{
			try
			{
				BeamViewItem beamViewItem = new BeamViewItem(item);
				beamViewItem.PropertyChanged += zgZLsdVZfjY;
				Views.Add(beamViewItem);
			}
			catch
			{
			}
		}
		Views = new ObservableCollection<BeamViewItem>(Views.OrderBy((BeamViewItem s) => s.Name));
		foreach (ViewSheet item2 in (from ViewSheet s in new FilteredElementCollector(D9DLHS8xoUr).OfClass(typeof(ViewSheet))
			orderby s.SheetNumber
			select s).ToList())
		{
			BeamSheetItem beamSheetItem2 = new BeamSheetItem(item2);
			beamSheetItem2.PropertyChanged += IPxLspXWGYI;
			if (viewSheet != null && item2.Id == viewSheet.Id)
			{
				beamSheetItem2.IsSelected = true;
			}
			Sheets.Add(beamSheetItem2);
		}
		return list;
	}

	public IEnumerable<BeamViewItem> BLKLHVYXbsO()
	{
		return Views.Where((BeamViewItem s) => s.Role == BeamViewRole.Mcd && s.IsArrangeOnSheet);
	}

	public IEnumerable<BeamViewItem> KEELHnvhC5R()
	{
		return Views.Where((BeamViewItem s) => s.Role == BeamViewRole.Mcn || s.Role == BeamViewRole.McnNamedBeamDetail);
	}

	public IEnumerable<BeamViewItem> iuMLHsCwtv1()
	{
		return Views.Where((BeamViewItem s) => s.Role != BeamViewRole.None && s.IsArrangeOnSheet);
	}

	public IEnumerable<BeamSheetItem> PC2LHHtx1Y4()
	{
		return Sheets.Where((BeamSheetItem s) => s.IsSelected);
	}

	private bool bNjLHUTy3QV(ElementId elementId_0)
	{
		return Views.Any((BeamViewItem item) => item.Id == elementId_0 && item.Role == BeamViewRole.McnNamedBeamDetail);
	}

	private void jVsLHLX7Xne(List<View> list_1)
	{
		ViewSizeCache.Clear();
		BeamToMcnViewsMap.Clear();
		mTdLH1SJml3.Clear();
		List<View> list = (from item in KEELHnvhC5R()
			select D9DLHS8xoUr.GetElement(item.Id) as View into view
			where view != null
			select view).ToList();
		foreach (View item in list)
		{
			try
			{
				double beamTopOffset = PPcLHlpRQhY(item, out var bool_);
				mTdLH1SJml3.Add(new BeamViewSizeInfo
				{
					Id = item.Id,
					Name = item.Name,
					Width = Be0LH9PoRFF(item),
					Height = gxYLHx2ryxM(item),
					BeamTopOffset = beamTopOffset,
					HasBeamTopReference = bool_,
					UsesMcdViewportType = bNjLHUTy3QV(item.Id),
					IsMcn = true
				});
			}
			catch
			{
			}
		}
		Dictionary<ElementId, View> yItP3yC5SBp = list.ToDictionary((View v) => v.Id);
		foreach (View b2XP3uaClSl in from item in BLKLHVYXbsO()
			select D9DLHS8xoUr.GetElement(item.Id) as View into view
			where view != null
			select view)
		{
			try
			{
				double beamTopOffset2 = PPcLHlpRQhY(b2XP3uaClSl, out var bool_2);
				BeamViewSizeInfo value = new BeamViewSizeInfo
				{
					Id = b2XP3uaClSl.Id,
					Name = b2XP3uaClSl.Name,
					Width = Be0LH9PoRFF(b2XP3uaClSl),
					Height = gxYLHx2ryxM(b2XP3uaClSl),
					BeamTopOffset = beamTopOffset2,
					HasBeamTopReference = bool_2,
					IsMcn = false
				};
				ViewSizeCache[b2XP3uaClSl.Id] = value;
				string cTIP3OvA2ud = oM6LHcQ7N3O(b2XP3uaClSl.Name);
				if (string.IsNullOrWhiteSpace(cTIP3OvA2ud))
				{
					cTIP3OvA2ud = b2XP3uaClSl.Name;
				}
				if (!BeamToMcnViewsMap.ContainsKey(cTIP3OvA2ud))
				{
					List<BeamViewSizeInfo> value2 = (from v in mTdLH1SJml3
						where v.Id != b2XP3uaClSl.Id
						where gpuLHTuBpR9(v.Name, cTIP3OvA2ud)
						where yItP3yC5SBp.TryGetValue(v.Id, out var value3) && l07LHNGHpYJ(b2XP3uaClSl, value3)
						select v).ToList();
					BeamToMcnViewsMap[cTIP3OvA2ud] = value2;
				}
			}
			catch
			{
			}
		}
		foreach (View item2 in from item in KEELHnvhC5R()
			where item.IsArrangeOnSheet
			select D9DLHS8xoUr.GetElement(item.Id) as View into view
			where view != null
			select view)
		{
			if (!ViewSizeCache.ContainsKey(item2.Id))
			{
				double beamTopOffset3 = PPcLHlpRQhY(item2, out var bool_3);
				ViewSizeCache[item2.Id] = new BeamViewSizeInfo
				{
					Id = item2.Id,
					Name = item2.Name,
					Width = Be0LH9PoRFF(item2),
					Height = gxYLHx2ryxM(item2),
					BeamTopOffset = beamTopOffset3,
					HasBeamTopReference = bool_3,
					UsesMcdViewportType = bNjLHUTy3QV(item2.Id),
					IsMcn = true
				};
			}
		}
	}

	private void gnpLHCvsbHy()
	{
		List<View> list_ = (from xmcFEJLn5THjyTRDJc06_0 in Views
			select D9DLHS8xoUr.GetElement(xmcFEJLn5THjyTRDJc06_0.Id) as View into view
			where view != null
			select view).ToList();
		jVsLHLX7Xne(list_);
	}

	public void sfVLHiAdt3q()
	{
		VirtualSheets.Clear();
		SelectedVirtualSheet = null;
		HashSet<ElementId> NsuP3okku4o = new HashSet<ElementId>(from beamViewSizeInfo4 in BeamToMcnViewsMap.Values.SelectMany((List<BeamViewSizeInfo> values) => values)
			select beamViewSizeInfo4.Id);
		List<BeamViewItem> list = (from beamViewItem in iuMLHsCwtv1()
			where beamViewItem.Role == BeamViewRole.Mcd || !NsuP3okku4o.Contains(beamViewItem.Id)
			select beamViewItem).ToList();
		string string_ = null;
		BoundingBoxXYZ boundingBoxXYZ = ((!HasPickedRegion) ? hPZLHPUe64Z(out string_) : null);
		bool flag = boundingBoxXYZ != null;
		if (np9LUU8iG5M != flag)
		{
			np9LUU8iG5M = flag;
			QArLsYCUZVl("HasLayoutRegion");
		}
		if (boundingBoxXYZ == null)
		{
			if (!HasPickedRegion && !string.IsNullOrWhiteSpace(string_))
			{
				PickStatus = string_;
			}
		}
		else
		{
			Pick1 = new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, 0.0);
			Pick2 = new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, 0.0);
			PickStatus = $"Đã đọc vùng bố trí Sheets: {Math.Abs(Pick1.X - Pick2.X) * 304.8:0} x {Math.Abs(Pick1.Y - Pick2.Y) * 304.8:0} mm.";
		}
		bool hasLayoutRegion = HasLayoutRegion;
		double WJ3P3FaVrD4 = ((!hasLayoutRegion) ? 2.7591863517060364 : Math.Abs(Pick1.X - Pick2.X));
		double num = ((!hasLayoutRegion) ? 1.9488188976377951 : Math.Abs(Pick1.Y - Pick2.Y));
		double num2 = McdVerticalSpacing / 304.8;
		double num3 = McdHorizontalSpacing / 304.8;
		double num4 = McnHorizontalSpacing / 304.8;
		double double_ = McnRowVerticalSpacing / 304.8;
		double num5 = McnToMcdHorizontalSpacing / 304.8;
		double num6 = McnToMcdVerticalSpacing / 304.8;
		Func<BeamViewSizeInfo, bool> ySWP3AMwqIk = (BeamViewSizeInfo vSize) =>
		{
			if (vSize != null)
			{
				string text2 = oM6LHcQ7N3O(vSize.Name);
				if (!string.IsNullOrWhiteSpace(text2))
				{
					if (!BeamToMcnViewsMap.TryGetValue(text2, out var value4))
					{
						return false;
					}
					return value4.Count > 0;
				}
				return false;
			}
			return false;
		};
		List<BeamViewSizeInfo> list2 = new List<BeamViewSizeInfo>();
		foreach (BeamViewItem item5 in list)
		{
			if (ViewSizeCache.TryGetValue(item5.Id, out var value))
			{
				list2.Add(value);
			}
		}
		ColumnViewArrangerService.x4WmbRPcO9qh1B7hNYxj comparer = new ColumnViewArrangerService.x4WmbRPcO9qh1B7hNYxj();
		list2 = (from v in list2
			orderby (!ySWP3AMwqIk(v)) ? 1 : 0, (v.Width > WJ3P3FaVrD4) ? 1 : 0
			select v).ThenBy((BeamViewSizeInfo v) => v.Name, comparer).ToList();
		List<VirtualSheetLayoutState> list3 = new List<VirtualSheetLayoutState>();
		if (!(WJ3P3FaVrD4 > 0.01))
		{
			WJ3P3FaVrD4 = 2.7591863517060364;
		}
		if (!(num > 0.01))
		{
			num = 1.9488188976377951;
		}
		VirtualSheet virtualSheet2 = new VirtualSheet
		{
			SheetIndex = 1,
			Width = WJ3P3FaVrD4,
			Height = num
		};
		if (ViewSizeCache.Count != 0 && list2.Count != 0)
		{
			VirtualSheet virtualSheet3 = new VirtualSheet
			{
				SheetIndex = 1,
				Width = WJ3P3FaVrD4,
				Height = num
			};
			VirtualSheets.Add(virtualSheet3);
			list3.Add(new VirtualSheetLayoutState
			{
				Sheet = virtualSheet3,
				CurrentY = 0.0,
				SharedRowX = 0.0,
				SharedRowMaxHeight = 0.0,
				IsSharedRowActive = false
			});
			foreach (BeamViewSizeInfo item6 in list2)
			{
				string text = oM6LHcQ7N3O(item6.Name);
				if (string.IsNullOrWhiteSpace(text))
				{
					text = item6.Name;
				}
				List<BeamViewSizeInfo> list4 = new List<BeamViewSizeInfo>();
				if (BeamToMcnViewsMap.TryGetValue(text, out var value2))
				{
					list4 = value2.OrderBy((BeamViewSizeInfo v) => v.Name, comparer).ToList();
				}
				if (!(D9DLHS8xoUr.GetElement(item6.Id) is View view))
				{
					continue;
				}
				BeamViewSplitter beamViewSplitter2 = new BeamViewSplitter(D9DLHS8xoUr);
				List<BeamViewSplitter.MbrNI9PZx6hdUZtyICgk> list5 = new List<BeamViewSplitter.MbrNI9PZx6hdUZtyICgk>();
				double width = item6.Width;
				double double_2 = (WJ3P3FaVrD4 * 304.8 - 40.0) * (double)view.Scale;
				list5 = ((!item6.IsMcn && AutoSplitExceedingViews && !(width <= WJ3P3FaVrD4)) ? beamViewSplitter2.RKqLUzDI6Fx(view, double_2, SplitOffset) : beamViewSplitter2.RKqLUzDI6Fx(view, 1000000000.0, SplitOffset));
				if (list5.Count == 0)
				{
					continue;
				}
				List<View> list_ = new List<View>();
				if (list4.Count > 0)
				{
					list_ = (from v in list4
						select D9DLHS8xoUr.GetElement(v.Id) as View into v
						where v != null
						select v).ToList();
				}
				Dictionary<int, List<ElementId>> dictionary = BeamViewSplitter.XbxLLnlnf50(view, list5, list_);
				double num7 = UKvLHZdYJ1v(list5, item6.Height, dictionary, WJ3P3FaVrD4, num2, num4, double_, num5, num6);
				VirtualSheetLayoutState virtualSheetLayoutState2 = list3.Last();
				bool flag2 = false;
				VirtualSheetLayoutState virtualSheetLayoutState3 = virtualSheetLayoutState2;
				double num8 = virtualSheetLayoutState3.CurrentY;
				double num9 = virtualSheetLayoutState3.SharedRowMaxHeight;
				bool flag3 = false;
				bool flag4 = list4.Count == 0 && list5.Count == 1 && list5[0].WidthOnSheet <= WJ3P3FaVrD4;
				if (!(virtualSheetLayoutState3.IsSharedRowActive & flag4) || !(virtualSheetLayoutState3.SharedRowX + list5[0].WidthOnSheet <= WJ3P3FaVrD4))
				{
					if (virtualSheetLayoutState3.IsSharedRowActive)
					{
						num8 -= virtualSheetLayoutState3.SharedRowMaxHeight + num2;
						num9 = 0.0;
					}
				}
				else
				{
					flag3 = true;
					num9 = Math.Max(virtualSheetLayoutState3.SharedRowMaxHeight, item6.Height);
				}
				double num10 = num8;
				num10 = (flag3 ? (num10 - num9) : (num10 - num7));
				if (!(num8 < -0.01) || num10 >= 0.0 - num)
				{
					flag2 = true;
				}
				if (!flag2)
				{
					int sheetIndex = list3.Count + 1;
					VirtualSheet virtualSheet4 = new VirtualSheet
					{
						SheetIndex = sheetIndex,
						Width = WJ3P3FaVrD4,
						Height = num
					};
					VirtualSheets.Add(virtualSheet4);
					virtualSheetLayoutState2 = new VirtualSheetLayoutState
					{
						Sheet = virtualSheet4,
						CurrentY = 0.0,
						SharedRowX = 0.0,
						SharedRowMaxHeight = 0.0,
						IsSharedRowActive = false
					};
					list3.Add(virtualSheetLayoutState2);
				}
				double num11 = virtualSheetLayoutState2.CurrentY;
				double num12 = virtualSheetLayoutState2.SharedRowX;
				double num13 = virtualSheetLayoutState2.SharedRowMaxHeight;
				bool isSharedRowActive = virtualSheetLayoutState2.IsSharedRowActive;
				List<BeamViewSizeInfo> list6 = new List<BeamViewSizeInfo>();
				for (int num14 = 0; num14 < list5.Count; num14++)
				{
					if (!dictionary.TryGetValue(num14, out var value3))
					{
						continue;
					}
					foreach (ElementId IVWP3pHuwQ6 in value3)
					{
						BeamViewSizeInfo beamViewSizeInfo = mTdLH1SJml3.FirstOrDefault((BeamViewSizeInfo c) => c.Id == IVWP3pHuwQ6);
						if (beamViewSizeInfo != null)
						{
							list6.Add(beamViewSizeInfo);
						}
					}
				}
				if (list6.Count != 0 || list5.Count != 1 || !(list5[0].WidthOnSheet <= WJ3P3FaVrD4))
				{
					if (isSharedRowActive)
					{
						num11 -= num13 + num2;
						num12 = 0.0;
						num13 = 0.0;
						isSharedRowActive = false;
					}
					double height = item6.Height;
					double num15 = num11;
					for (int num16 = 0; num16 < list5.Count; num16++)
					{
						double widthOnSheet = list5[num16].WidthOnSheet;
						double x = 0.0;
						double num17 = num15 - (double)num16 * (height + num2);
						string name = ((list5.Count <= 1) ? item6.Name : $"{item6.Name} Đoạn {num16 + 1}-{list5.Count}");
						VirtualViewportPlacement item = new VirtualViewportPlacement
						{
							ViewId = item6.Id,
							Name = name,
							X = x,
							Y = num17,
							Width = widthOnSheet,
							Height = height,
							BeamTopY = (item6.HasBeamTopReference ? new double?(num17 - item6.BeamTopOffset) : ((double?)null)),
							IsMcn = item6.IsMcn
						};
						virtualSheetLayoutState2.Sheet.Viewports.Add(item);
					}
					double num18 = num15 - (double)(list5.Count - 1) * (height + num2) - height;
					Queue<BeamViewSizeInfo> queue = new Queue<BeamViewSizeInfo>(list6);
					for (int num19 = 0; num19 < list5.Count; num19++)
					{
						double widthOnSheet2 = list5[num19].WidthOnSheet;
						double num20 = num15 - (double)num19 * (height + num2);
						double num21 = widthOnSheet2 + num5;
						while (queue.Count > 0)
						{
							BeamViewSizeInfo beamViewSizeInfo2 = queue.Peek();
							if (num21 + beamViewSizeInfo2.Width > WJ3P3FaVrD4)
							{
								break;
							}
							bool flag5 = item6.HasBeamTopReference && beamViewSizeInfo2.HasBeamTopReference;
							double num22 = num20 - item6.BeamTopOffset;
							double y = (flag5 ? (num22 + beamViewSizeInfo2.BeamTopOffset) : (num20 - (height - beamViewSizeInfo2.Height) / 2.0));
							VirtualViewportPlacement item2 = new VirtualViewportPlacement
							{
								ViewId = beamViewSizeInfo2.Id,
								Name = beamViewSizeInfo2.Name,
								X = num21,
								Y = y,
								Width = beamViewSizeInfo2.Width,
								Height = beamViewSizeInfo2.Height,
								BeamTopY = (flag5 ? new double?(num22) : ((double?)null)),
								UsesMcdViewportType = beamViewSizeInfo2.UsesMcdViewportType,
								IsMcn = true
							};
							virtualSheetLayoutState2.Sheet.Viewports.Add(item2);
							num21 += beamViewSizeInfo2.Width + num4;
							queue.Dequeue();
						}
					}
					if (queue.Count > 0)
					{
						double num23 = num18 - num6;
						while (queue.Count > 0)
						{
							double num24 = 0.0;
							double num25 = 0.0;
							while (queue.Count > 0)
							{
								BeamViewSizeInfo beamViewSizeInfo3 = queue.Peek();
								if (!(num24 + beamViewSizeInfo3.Width <= WJ3P3FaVrD4) && num24 > 0.0)
								{
									break;
								}
								VirtualViewportPlacement item3 = new VirtualViewportPlacement
								{
									ViewId = beamViewSizeInfo3.Id,
									Name = beamViewSizeInfo3.Name,
									X = num24,
									Y = num23,
									Width = beamViewSizeInfo3.Width,
									Height = beamViewSizeInfo3.Height,
									UsesMcdViewportType = beamViewSizeInfo3.UsesMcdViewportType,
									IsMcn = true
								};
								virtualSheetLayoutState2.Sheet.Viewports.Add(item3);
								num24 += beamViewSizeInfo3.Width + num4;
								if (!(beamViewSizeInfo3.Height <= num25))
								{
									num25 = beamViewSizeInfo3.Height;
								}
								queue.Dequeue();
							}
							num23 -= num25 + num2;
						}
						num11 = num23;
					}
					else
					{
						num11 = num18 - num2;
					}
					isSharedRowActive = false;
					num12 = 0.0;
					num13 = 0.0;
				}
				else
				{
					double widthOnSheet3 = list5[0].WidthOnSheet;
					double height2 = item6.Height;
					if (isSharedRowActive && num12 + widthOnSheet3 > WJ3P3FaVrD4)
					{
						num11 -= num13 + num2;
						num12 = 0.0;
						num13 = 0.0;
					}
					isSharedRowActive = true;
					double x2 = num12;
					double num26 = num11;
					VirtualViewportPlacement item4 = new VirtualViewportPlacement
					{
						ViewId = item6.Id,
						Name = item6.Name,
						X = x2,
						Y = num26,
						Width = widthOnSheet3,
						Height = height2,
						BeamTopY = (item6.HasBeamTopReference ? new double?(num26 - item6.BeamTopOffset) : ((double?)null)),
						IsMcn = item6.IsMcn
					};
					virtualSheetLayoutState2.Sheet.Viewports.Add(item4);
					num12 += widthOnSheet3 + num3;
					if (!(height2 <= num13))
					{
						num13 = height2;
					}
				}
				virtualSheetLayoutState2.CurrentY = num11;
				virtualSheetLayoutState2.SharedRowX = num12;
				virtualSheetLayoutState2.SharedRowMaxHeight = num13;
				virtualSheetLayoutState2.IsSharedRowActive = isSharedRowActive;
			}
			if (VirtualSheets.Any())
			{
				SelectedVirtualSheet = VirtualSheets.First();
			}
			GyyLHqTr0g0?.Invoke();
		}
		else
		{
			VirtualSheets.Add(virtualSheet2);
			SelectedVirtualSheet = virtualSheet2;
			GyyLHqTr0g0?.Invoke();
		}
	}

	private bool yi5LHe3COlb(View view_0)
	{
		if (view_0 != null)
		{
			string name = view_0.Name;
			if (name.IndexOf("MCD", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (view_0.CropBoxActive && view_0.CropBox != null)
				{
					BoundingBoxXYZ cropBox = view_0.CropBox;
					double num = cropBox.Max.X - cropBox.Min.X;
					double num2 = cropBox.Max.Y - cropBox.Min.Y;
					if (num2 > 0.0 && num / num2 < 2.0)
					{
						return true;
					}
				}
				if ((!string.IsNullOrEmpty(McnPrefix) && name.IndexOf(McnPrefix, StringComparison.OrdinalIgnoreCase) >= 0) || name.IndexOf("MCN", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("MC ", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("MC:", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Mặt cắt", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				return name.IndexOf("Mat cat", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return false;
		}
		return false;
	}

	private double PPcLHlpRQhY(View view_0, out bool bool_7)
	{
		bool_7 = false;
		if (view_0?.CropBox == null || !view_0.CropBoxActive || view_0.Scale <= 0)
		{
			return 0.0;
		}
		if (gEdLHjPL3FH(view_0, out var _, out var _, out var _, out var double_4))
		{
			try
			{
				IList<Element> list = new FilteredElementCollector(D9DLHS8xoUr, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements();
				if (list.Count != 0)
				{
					Transform inverse = view_0.CropBox.Transform.Inverse;
					double num = double.MinValue;
					foreach (Element item in list)
					{
						BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox(view_0);
						if (boundingBoxXYZ != null)
						{
							foreach (XYZ item2 in TtxLHMtv0Pi(boundingBoxXYZ))
							{
								num = Math.Max(num, inverse.OfPoint(item2).Y);
							}
						}
					}
					if (num != double.MinValue)
					{
						bool_7 = true;
						return Math.Max(0.0, (double_4 - num) / (double)view_0.Scale);
					}
					return 0.0;
				}
				return 0.0;
			}
			catch
			{
				return 0.0;
			}
		}
		return 0.0;
	}

	private static IEnumerable<XYZ> TtxLHMtv0Pi(BoundingBoxXYZ boundingBoxXYZ_0)
	{
		double[] array = new double[2]
		{
			boundingBoxXYZ_0.Min.X,
			boundingBoxXYZ_0.Max.X
		};
		foreach (double x in array)
		{
			double[] array2 = new double[2]
			{
				boundingBoxXYZ_0.Min.Y,
				boundingBoxXYZ_0.Max.Y
			};
			foreach (double y in array2)
			{
				double[] array3 = new double[2]
				{
					boundingBoxXYZ_0.Min.Z,
					boundingBoxXYZ_0.Max.Z
				};
				foreach (double z in array3)
				{
					yield return new XYZ(x, y, z);
				}
			}
		}
	}

	private double Be0LH9PoRFF(View view_0)
	{
		double result = 1.0;
		double double_;
		double double_2;
		double double_3;
		double double_4;
		if (!view_0.CropBoxActive)
		{
			try
			{
				BoundingBoxUV outline = view_0.Outline;
				if (outline != null)
				{
					result = outline.Max.U - outline.Min.U + 0.016404199475065617;
				}
			}
			catch
			{
			}
		}
		else if (gEdLHjPL3FH(view_0, out double_, out double_2, out double_3, out double_4))
		{
			result = (double_2 - double_) / (double)view_0.Scale + 25.0 / 381.0;
		}
		return result;
	}

	private double gxYLHx2ryxM(View view_0)
	{
		double result = 1.0;
		if (view_0.CropBoxActive)
		{
			if (gEdLHjPL3FH(view_0, out var _, out var _, out var double_3, out var double_4))
			{
				result = (double_4 - double_3) / (double)view_0.Scale + 25.0 / 762.0;
			}
		}
		else
		{
			try
			{
				BoundingBoxUV outline = view_0.Outline;
				if (outline != null)
				{
					result = outline.Max.V - outline.Min.V + 25.0 / 762.0;
				}
			}
			catch
			{
			}
		}
		return result;
	}

	private bool JpnLHmptC34(string string_5)
	{
		if (!string.IsNullOrEmpty(string_5))
		{
			if (string_5.IndexOf("MCD", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if ((!string.IsNullOrEmpty(McnPrefix) && string_5.IndexOf(McnPrefix, StringComparison.OrdinalIgnoreCase) >= 0) || string_5.IndexOf("MCN", StringComparison.OrdinalIgnoreCase) >= 0 || string_5.IndexOf("MC ", StringComparison.OrdinalIgnoreCase) >= 0 || string_5.IndexOf("MC:", StringComparison.OrdinalIgnoreCase) >= 0 || string_5.IndexOf("Mặt cắt", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				return string_5.IndexOf("Mat cat", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return false;
		}
		return false;
	}

	private bool gEdLHjPL3FH(View view_0, out double double_12, out double double_13, out double double_14, out double double_15)
	{
		double_12 = 0.0;
		double_13 = 0.0;
		double_14 = 0.0;
		double_15 = 0.0;
		if (view_0 != null)
		{
			if (view_0.CropBoxActive)
			{
				try
				{
					ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
					if (cropRegionShapeManager != null)
					{
						IList<CurveLoop> cropShape = cropRegionShapeManager.GetCropShape();
						if (cropShape != null && cropShape.Count > 0)
						{
							Transform inverse = view_0.CropBox.Transform.Inverse;
							double num = double.MaxValue;
							double num2 = double.MinValue;
							double num3 = double.MaxValue;
							double num4 = double.MinValue;
							bool flag = false;
							foreach (CurveLoop item in cropShape)
							{
								foreach (Curve item2 in item)
								{
									for (int i = 0; i < 2; i++)
									{
										XYZ endPoint = item2.GetEndPoint(i);
										XYZ xYZ = inverse.OfPoint(endPoint);
										if (!(xYZ.X >= num))
										{
											num = xYZ.X;
										}
										if (!(xYZ.X <= num2))
										{
											num2 = xYZ.X;
										}
										if (!(xYZ.Y >= num3))
										{
											num3 = xYZ.Y;
										}
										if (!(xYZ.Y <= num4))
										{
											num4 = xYZ.Y;
										}
										flag = true;
									}
								}
							}
							if (flag)
							{
								double_12 = num;
								double_13 = num2;
								double_14 = num3;
								double_15 = num4;
								return true;
							}
						}
					}
				}
				catch
				{
				}
				BoundingBoxXYZ cropBox = view_0.CropBox;
				if (cropBox != null)
				{
					double_12 = cropBox.Min.X;
					double_13 = cropBox.Max.X;
					double_14 = cropBox.Min.Y;
					double_15 = cropBox.Max.Y;
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private bool l07LHNGHpYJ(View view_0, View view_1, double double_12 = 500.0)
	{
		if (view_0 == null || view_1 == null)
		{
			return false;
		}
		if (view_1.ViewType != ViewType.DraftingView)
		{
			try
			{
				if (view_0.CropBox == null || !view_0.CropBoxActive)
				{
					return true;
				}
				if (!gEdLHjPL3FH(view_0, out var double_13, out var double_14, out var _, out var _))
				{
					return true;
				}
				XYZ xYZ = view_0.CropBox.Transform.Inverse.OfPoint(view_1.Origin);
				double num = double_12 / 304.8;
				return !(xYZ.X < double_13 - num) && xYZ.X <= double_14 + num;
			}
			catch
			{
				return true;
			}
		}
		return true;
	}

	private string oM6LHcQ7N3O(string string_5)
	{
		string input = string_5;
		string[] array = new string[6] { "CHI TIẾT DẦM", "CHI TIET DAM", "CHI TIẾT", "CHI TIET", "MCD", "MCN" };
		foreach (string pattern in array)
		{
			input = Regex.Replace(input, pattern, "", RegexOptions.IgnoreCase);
		}
		input = Regex.Replace(input, "\\s*\\(\\s*(đoạn|doan)\\s+\\d+([-/\\s]+\\d+)?\\s*\\)", "", RegexOptions.IgnoreCase);
		input = Regex.Replace(input, "\\b(đoạn|doan)\\s+\\d+([-/\\s]+\\d+)?", "", RegexOptions.IgnoreCase);
		return input.Trim('_', ' ', '-');
	}

	private bool gpuLHTuBpR9(string string_5, string string_6)
	{
		if (string.IsNullOrEmpty(string_5) || string.IsNullOrEmpty(string_6))
		{
			return false;
		}
		foreach (string item in jF9LH3oRwyi(string_6))
		{
			int num = string_5.IndexOf(item, StringComparison.OrdinalIgnoreCase);
			while (num >= 0)
			{
				if (num <= 0 || !char.IsLetterOrDigit(string_5[num - 1]))
				{
					int num2 = num + item.Length;
					if (num2 == string_5.Length)
					{
						return true;
					}
					char c = string_5[num2];
					if (!char.IsLetterOrDigit(c))
					{
						if (num2 + 1 >= string_5.Length || !char.IsDigit(string_5[num2 + 1]) || (c != '-' && c != '_' && c != ' '))
						{
							return true;
						}
						num = string_5.IndexOf(item, num + 1, StringComparison.OrdinalIgnoreCase);
					}
					else
					{
						num = string_5.IndexOf(item, num + 1, StringComparison.OrdinalIgnoreCase);
					}
				}
				else
				{
					num = string_5.IndexOf(item, num + 1, StringComparison.OrdinalIgnoreCase);
				}
			}
		}
		return false;
	}

	private List<string> jF9LH3oRwyi(string string_5)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(string_5))
		{
			string[] array = string_5.Replace(" và ", ",").Replace(" va ", ",").Split(new char[4] { ',', ';', '&', '+' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim('_', ' ', '-');
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(text);
				}
			}
			if (list.Count == 0)
			{
				list.Add(string_5);
			}
			return list;
		}
		return list;
	}

	private double UKvLHZdYJ1v(List<BeamViewSplitter.MbrNI9PZx6hdUZtyICgk> list_1, double double_12, Dictionary<int, List<ElementId>> dictionary_3, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		if (list_1 == null || list_1.Count == 0)
		{
			return 0.0;
		}
		double num = 0.0 - ((double)list_1.Count * double_12 + (double)(list_1.Count - 1) * double_14);
		double num2 = num;
		List<BeamViewSizeInfo> list = new List<BeamViewSizeInfo>();
		for (int i = 0; i < list_1.Count; i++)
		{
			if (!dictionary_3.TryGetValue(i, out var value))
			{
				continue;
			}
			foreach (ElementId LdjP3zbYgIj in value)
			{
				BeamViewSizeInfo beamViewSizeInfo = mTdLH1SJml3.FirstOrDefault((BeamViewSizeInfo c) => c.Id == LdjP3zbYgIj);
				if (beamViewSizeInfo != null)
				{
					list.Add(beamViewSizeInfo);
				}
			}
		}
		Queue<BeamViewSizeInfo> queue = new Queue<BeamViewSizeInfo>(list);
		for (int num3 = 0; num3 < list_1.Count; num3++)
		{
			double widthOnSheet = list_1[num3].WidthOnSheet;
			double num4 = widthOnSheet + double_17;
			double num5 = (double)(-num3) * (double_12 + double_14) - double_12 / 2.0;
			while (queue.Count > 0)
			{
				BeamViewSizeInfo beamViewSizeInfo2 = queue.Peek();
				if (num4 + beamViewSizeInfo2.Width > double_13)
				{
					break;
				}
				double num6 = num5 - beamViewSizeInfo2.Height / 2.0;
				if (!(num6 >= num2))
				{
					num2 = num6;
				}
				num4 += beamViewSizeInfo2.Width + double_15;
				queue.Dequeue();
			}
		}
		if (queue.Count > 0)
		{
			double num7 = num - double_18;
			while (queue.Count > 0)
			{
				double num8 = 0.0;
				double num9 = 0.0;
				while (queue.Count > 0)
				{
					BeamViewSizeInfo beamViewSizeInfo3 = queue.Peek();
					if (!(num8 + beamViewSizeInfo3.Width <= double_13) && !(num8 <= 0.0))
					{
						break;
					}
					num8 += beamViewSizeInfo3.Width + double_15;
					if (!(beamViewSizeInfo3.Height <= num9))
					{
						num9 = beamViewSizeInfo3.Height;
					}
					queue.Dequeue();
				}
				num7 -= num9;
				if (!(num7 >= num2))
				{
					num2 = num7;
				}
				if (queue.Count > 0)
				{
					num7 -= double_16;
				}
			}
		}
		return 0.0 - num2;
	}

	private BoundingBoxXYZ hPZLHPUe64Z(out string string_5)
	{
		return w15LHbETal9(out string_5);
	}

	private BoundingBoxXYZ SGuLHRdpME5(out string string_5)
	{
		string_5 = null;
		List<BeamSheetItem> list = PC2LHHtx1Y4().ToList();
		if (list.Count == 0)
		{
			string_5 = "Chưa chọn Sheet đích để đọc khung tên.";
			return null;
		}
		ElementId id = list[0].Id;
		if (D9DLHS8xoUr.GetElement(id) is ViewSheet viewSheet)
		{
			if (!(new FilteredElementCollector(D9DLHS8xoUr, viewSheet.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).FirstOrDefault() is FamilyInstance object_))
			{
				string_5 = "Sheet " + viewSheet.SheetNumber + " không có khung tên.";
				return null;
			}
			BoundingBoxXYZ boundingBoxXYZ = cqnLHBWhQ5K(object_);
			if (boundingBoxXYZ == null)
			{
				string_5 = "Không tìm thấy line Sheets trong khung tên " + R08LHJiQyGb(object_) + ". Đã quét family: " + bKKLHDI0Djc(object_);
			}
			return boundingBoxXYZ;
		}
		string_5 = "Không thể đọc Sheet đích đã chọn.";
		return null;
	}

	private static string R08LHJiQyGb(object object_1)
	{
		FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
		object obj;
		if (symbol == null)
		{
			obj = null;
		}
		else
		{
			Family family = symbol.Family;
			if (family == null)
			{
				obj = null;
			}
			else
			{
				obj = family.Name;
				if (obj != null)
				{
					goto IL_0012;
				}
			}
		}
		obj = "(không rõ family)";
		goto IL_0012;
		IL_0012:
		FamilySymbol symbol2 = ((FamilyInstance)object_1).Symbol;
		object obj2;
		if (symbol2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = symbol2.Name;
			if (obj2 != null)
			{
				goto IL_0044;
			}
		}
		obj2 = ((Element)object_1).Name;
		goto IL_0044;
		IL_0044:
		string text = (string)obj2;
		return (string?)obj + " : " + text;
	}

	private static string bKKLHDI0Djc(object object_1)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		Document document = null;
		try
		{
			document = ((Element)object_1).Document.EditFamily(((FamilyInstance)object_1).Symbol.Family);
			using IEnumerator<CurveElement> enumerator = new FilteredElementCollector(document).OfClass(typeof(CurveElement)).Cast<CurveElement>().GetEnumerator();
			object obj;
			for (; enumerator.MoveNext(); hashSet.Add((string)obj))
			{
				CurveElement current = enumerator.Current;
				Element lineStyle = current.LineStyle;
				if (lineStyle == null)
				{
					obj = null;
				}
				else
				{
					obj = lineStyle.Name;
					if (obj != null)
					{
						continue;
					}
				}
				obj = "(không có LineStyle)";
			}
		}
		catch
		{
			return "không thể mở family";
		}
		finally
		{
			document?.Close(saveModified: false);
		}
		if (hashSet.Count == 0)
		{
			return "không có CurveElement";
		}
		return string.Join(", ", hashSet.OrderBy((string entry) => entry).Take(12));
	}

	private BoundingBoxXYZ w15LHbETal9(out string string_5)
	{
		string_5 = null;
		FamilyInstance familyInstance = null;
		List<BeamSheetItem> list = PC2LHHtx1Y4().ToList();
		if (list.Count > 0)
		{
			ElementId id = list[0].Id;
			if (D9DLHS8xoUr.GetElement(id) is ViewSheet viewSheet)
			{
				List<FamilyInstance> source = new FilteredElementCollector(D9DLHS8xoUr, viewSheet.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
					.ToList();
				familyInstance = ((SelectedTitleBlock != null) ? (source.FirstOrDefault((FamilyInstance familyInstance_0) => familyInstance_0.GetTypeId() == SelectedTitleBlock.Id) ?? source.FirstOrDefault()) : source.FirstOrDefault());
			}
		}
		if (familyInstance == null && SelectedTitleBlock?.Symbol != null)
		{
			familyInstance = new FilteredElementCollector(D9DLHS8xoUr).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
				.FirstOrDefault((FamilyInstance familyInstance_0) => familyInstance_0.GetTypeId() == SelectedTitleBlock.Id);
			if (familyInstance == null)
			{
				BoundingBoxXYZ boundingBoxXYZ = bR4LHv9bhhJ(D9DLHS8xoUr, SelectedTitleBlock.Symbol);
				if (boundingBoxXYZ != null)
				{
					return boundingBoxXYZ;
				}
			}
		}
		if (familyInstance == null)
		{
			string_5 = "Chưa chọn Khung tên hoặc Sheet đích để đọc vùng bố trí.";
			return null;
		}
		BoundingBoxXYZ boundingBoxXYZ2 = cqnLHBWhQ5K(familyInstance);
		if (boundingBoxXYZ2 == null)
		{
			string_5 = "Không đọc được vùng bố trí từ khung tên " + R08LHJiQyGb(familyInstance) + ".";
		}
		return boundingBoxXYZ2;
	}

	public static BoundingBoxXYZ bR4LHv9bhhJ(Document document_1, object object_1)
	{
		if (document_1 == null || object_1 == null)
		{
			return null;
		}
		string text = document_1.GetHashCode().ToString();
		Family family = ((FamilySymbol)object_1).Family;
		object obj;
		if (family == null)
		{
			obj = null;
		}
		else
		{
			obj = family.UniqueId;
			if (obj != null)
			{
				goto IL_00e2;
			}
		}
		obj = ((Element)object_1).UniqueId;
		goto IL_00e2;
		IL_00e2:
		string text2 = text + ":" + (string?)obj;
		if (!axeLHWAF1aF.TryGetValue(text2, out var value))
		{
			if (bhCLH8hT39C.Contains(text2))
			{
				return null;
			}
			value = kxFLHhdKNE9(document_1, (FamilySymbol)object_1);
			if (value == null)
			{
				bhCLH8hT39C.Add(text2);
				return null;
			}
			axeLHWAF1aF[text2] = value;
		}
		return new BoundingBoxXYZ
		{
			Min = new XYZ(Math.Min(value.Min.X, value.Max.X), Math.Min(value.Min.Y, value.Max.Y), 0.0),
			Max = new XYZ(Math.Max(value.Min.X, value.Max.X), Math.Max(value.Min.Y, value.Max.Y), 0.0)
		};
	}

	public static BoundingBoxXYZ cqnLHBWhQ5K(object object_1)
	{
		if (object_1 == null)
		{
			return null;
		}
		string text = ((Element)object_1).Document.GetHashCode().ToString();
		FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
		object obj;
		if (symbol != null)
		{
			Family family = symbol.Family;
			if (family == null)
			{
				obj = null;
			}
			else
			{
				obj = family.UniqueId;
				if (obj != null)
				{
					goto IL_0263;
				}
			}
		}
		else
		{
			obj = null;
		}
		obj = ((FamilyInstance)object_1).Symbol?.UniqueId;
		goto IL_0263;
		IL_0263:
		string text2 = text + ":" + (string?)obj;
		if (!axeLHWAF1aF.TryGetValue(text2, out var value))
		{
			value = ((!bhCLH8hT39C.Contains(text2)) ? h4CLHGX0Dr2(object_1) : null);
			if (value == null)
			{
				bhCLH8hT39C.Add(text2);
			}
			if (value == null)
			{
				try
				{
					View a_ = ((Element)object_1).Document.GetElement(((Element)object_1).OwnerViewId) as View;
					BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox(a_) ?? ((Element)object_1).get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						double num = Math.Abs(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X);
						double num2 = Math.Abs(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y);
						if (!(num <= 0.1) && num2 > 0.1)
						{
							double num3 = Math.Min(num, num2) * 0.03;
							double num4 = ((num <= num2 * 1.15) ? num3 : (num * 0.14));
							return new BoundingBoxXYZ
							{
								Min = new XYZ(boundingBoxXYZ.Min.X + num3, boundingBoxXYZ.Min.Y + num3, 0.0),
								Max = new XYZ(boundingBoxXYZ.Max.X - num4, boundingBoxXYZ.Max.Y - num3, 0.0)
							};
						}
					}
				}
				catch
				{
				}
				return null;
			}
			axeLHWAF1aF[text2] = value;
			if (value == null)
			{
				return null;
			}
			axeLHWAF1aF[text2] = value;
		}
		Transform transform = ((Instance)object_1).GetTransform();
		XYZ xYZ = transform.OfPoint(value.Min);
		XYZ xYZ2 = transform.OfPoint(value.Max);
		return new BoundingBoxXYZ
		{
			Min = new XYZ(Math.Min(xYZ.X, xYZ2.X), Math.Min(xYZ.Y, xYZ2.Y), 0.0),
			Max = new XYZ(Math.Max(xYZ.X, xYZ2.X), Math.Max(xYZ.Y, xYZ2.Y), 0.0)
		};
	}

	private static BoundingBoxXYZ h4CLHGX0Dr2(object object_1)
	{
		if (((FamilyInstance)object_1)?.Symbol == null)
		{
			return null;
		}
		return kxFLHhdKNE9(((Element)object_1).Document, ((FamilyInstance)object_1).Symbol);
	}

	private static BoundingBoxXYZ kxFLHhdKNE9(Document document_1, FamilySymbol familySymbol_1)
	{
		if (document_1 == null || familySymbol_1?.Family == null)
		{
			return null;
		}
		Document document = null;
		try
		{
			document = document_1.EditFamily(familySymbol_1.Family);
			List<CurveElement> source = (from CurveElement ce in new FilteredElementCollector(document).OfClass(typeof(CurveElement))
				where ce.GeometryCurve != null
				select ce).ToList();
			List<Curve> list = (from curveElement in source
				where string.Equals(curveElement.LineStyle?.Name, "Sheets", StringComparison.OrdinalIgnoreCase)
				select curveElement.GeometryCurve).ToList();
			if (list.Count > 0)
			{
				return V9lLHwNLJcx(list);
			}
			List<Curve> list2 = source.Select((CurveElement ce) => ce.GeometryCurve).ToList();
			if (list2.Count > 0)
			{
				BoundingBoxXYZ boundingBoxXYZ = V9lLHwNLJcx(list2);
				if (boundingBoxXYZ != null)
				{
					return WZyLHQxSwAq(list2, boundingBoxXYZ);
				}
			}
			return null;
		}
		catch
		{
			return null;
		}
		finally
		{
			document?.Close(saveModified: false);
		}
	}

	private static BoundingBoxXYZ V9lLHwNLJcx(List<Curve> list_1)
	{
		if (list_1 == null || list_1.Count == 0)
		{
			return null;
		}
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MinValue;
		bool flag = false;
		foreach (Curve item in list_1)
		{
			if (item.IsBound)
			{
				XYZ endPoint = item.GetEndPoint(0);
				XYZ endPoint2 = item.GetEndPoint(1);
				num = Math.Min(num, Math.Min(endPoint.X, endPoint2.X));
				num2 = Math.Min(num2, Math.Min(endPoint.Y, endPoint2.Y));
				num3 = Math.Max(num3, Math.Max(endPoint.X, endPoint2.X));
				num4 = Math.Max(num4, Math.Max(endPoint.Y, endPoint2.Y));
				flag = true;
			}
		}
		if (!flag || num3 <= num || !(num4 > num2))
		{
			return null;
		}
		return new BoundingBoxXYZ
		{
			Min = new XYZ(num, num2, 0.0),
			Max = new XYZ(num3, num4, 0.0)
		};
	}

	private static BoundingBoxXYZ WZyLHQxSwAq(List<Curve> list_1, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		double x = boundingBoxXYZ_0.Min.X;
		double y = boundingBoxXYZ_0.Min.Y;
		double x2 = boundingBoxXYZ_0.Max.X;
		double y2 = boundingBoxXYZ_0.Max.Y;
		double num = x2 - x;
		double num2 = y2 - y;
		if (!(num > 0.1) || !(num2 > 0.1))
		{
			return boundingBoxXYZ_0;
		}
		double num3 = x;
		double num4 = y;
		double num5 = x2;
		double num6 = y2;
		double? num7 = null;
		double num8 = 0.11482939632545931;
		foreach (Curve item in list_1)
		{
			if (!(item is Line { IsBound: not false } line))
			{
				continue;
			}
			XYZ endPoint = line.GetEndPoint(0);
			XYZ endPoint2 = line.GetEndPoint(1);
			double num9 = Math.Abs(endPoint.X - endPoint2.X);
			double num10 = Math.Abs(endPoint.Y - endPoint2.Y);
			if (num9 >= 0.002 || !(num10 >= 0.75 * num2))
			{
				if (!(num10 < 0.002) || !(num9 >= 0.65 * num))
				{
					continue;
				}
				double num11 = 0.5 * (endPoint.Y + endPoint2.Y);
				if (num11 <= y + 0.002 || !(num11 <= y + num8))
				{
					if (num11 < y2 - 0.002 && num11 >= y2 - num8 && num11 < num6)
					{
						num6 = num11;
					}
				}
				else if (num11 > num4)
				{
					num4 = num11;
				}
				continue;
			}
			double num12 = 0.5 * (endPoint.X + endPoint2.X);
			if (num12 <= x + 0.002 || !(num12 <= x + num8))
			{
				if (num12 < x + 0.65 * num || !(num12 <= x2 - 0.06 * num))
				{
					if (num12 < x2 - 0.002 && num12 >= x2 - num8 && !num7.HasValue && num12 < num5)
					{
						num5 = num12;
					}
				}
				else if (!num7.HasValue || num12 < num7.Value)
				{
					num7 = num12;
				}
			}
			else if (num12 > num3)
			{
				num3 = num12;
			}
		}
		if (num7.HasValue)
		{
			num5 = num7.Value;
		}
		if (num5 - num3 <= 0.4 * num || !(num6 - num4 > 0.4 * num2))
		{
			return boundingBoxXYZ_0;
		}
		return new BoundingBoxXYZ
		{
			Min = new XYZ(num3, num4, 0.0),
			Max = new XYZ(num5, num6, 0.0)
		};
	}

	private static BoundingBoxXYZ K52LH6tfgYD(object object_1)
	{
		Document document = null;
		try
		{
			document = ((Element)object_1).Document.EditFamily(((FamilyInstance)object_1).Symbol.Family);
			List<Curve> list = (from CurveElement curveElement in new FilteredElementCollector(document).OfClass(typeof(CurveElement))
				where string.Equals(curveElement.LineStyle?.Name, "Sheets", StringComparison.OrdinalIgnoreCase)
				select curveElement.GeometryCurve into curve
				where curve != null
				select curve).ToList();
			if (list.Count == 0)
			{
				return null;
			}
			double num = double.MaxValue;
			double num2 = double.MaxValue;
			double num3 = double.MinValue;
			double num4 = double.MinValue;
			foreach (Curve item in list)
			{
				XYZ endPoint = item.GetEndPoint(0);
				XYZ endPoint2 = item.GetEndPoint(1);
				num = Math.Min(num, Math.Min(endPoint.X, endPoint2.X));
				num2 = Math.Min(num2, Math.Min(endPoint.Y, endPoint2.Y));
				num3 = Math.Max(num3, Math.Max(endPoint.X, endPoint2.X));
				num4 = Math.Max(num4, Math.Max(endPoint.Y, endPoint2.Y));
			}
			return new BoundingBoxXYZ
			{
				Min = new XYZ(num, num2, 0.0),
				Max = new XYZ(num3, num4, 0.0)
			};
		}
		catch
		{
			return null;
		}
		finally
		{
			document?.Close(saveModified: false);
		}
	}

	private static void m6lLHr8Ca2k(object object_1, Document document_1, ref double double_12, ref double double_13, ref double double_14, ref double double_15, ref bool bool_7)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (item is Line { GraphicsStyleId: var graphicsStyleId } line)
			{
				if (graphicsStyleId != null && graphicsStyleId != ElementId.InvalidElementId && document_1.GetElement(graphicsStyleId) is GraphicsStyle { GraphicsStyleCategory: not null } graphicsStyle && graphicsStyle.GraphicsStyleCategory.Name.Equals("Sheets", StringComparison.OrdinalIgnoreCase))
				{
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					double_12 = Math.Min(double_12, Math.Min(endPoint.X, endPoint2.X));
					double_13 = Math.Max(double_13, Math.Max(endPoint.X, endPoint2.X));
					double_14 = Math.Min(double_14, Math.Min(endPoint.Y, endPoint2.Y));
					double_15 = Math.Max(double_15, Math.Max(endPoint.Y, endPoint2.Y));
					bool_7 = true;
				}
			}
			else
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				try
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						m6lLHr8Ca2k(instanceGeometry, document_1, ref double_12, ref double_13, ref double_14, ref double_15, ref bool_7);
					}
				}
				catch
				{
				}
				if (bool_7)
				{
					continue;
				}
				try
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (symbolGeometry != null)
					{
						Transform transform = geometryInstance.Transform;
						oE6LHXVWKcc(symbolGeometry, document_1, transform, ref double_12, ref double_13, ref double_14, ref double_15, ref bool_7);
					}
				}
				catch
				{
				}
			}
		}
	}

	private static void oE6LHXVWKcc(object object_1, Document document_1, Transform transform_0, ref double double_12, ref double double_13, ref double double_14, ref double double_15, ref bool bool_7)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is Line { GraphicsStyleId: var graphicsStyleId } line))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				try
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (symbolGeometry != null)
					{
						Transform transform_1 = transform_0.Multiply(geometryInstance.Transform);
						oE6LHXVWKcc(symbolGeometry, document_1, transform_1, ref double_12, ref double_13, ref double_14, ref double_15, ref bool_7);
					}
				}
				catch
				{
				}
			}
			else if (graphicsStyleId != null && graphicsStyleId != ElementId.InvalidElementId && document_1.GetElement(graphicsStyleId) is GraphicsStyle { GraphicsStyleCategory: not null } graphicsStyle && graphicsStyle.GraphicsStyleCategory.Name.Equals("Sheets", StringComparison.OrdinalIgnoreCase))
			{
				XYZ xYZ = transform_0.OfPoint(line.GetEndPoint(0));
				XYZ xYZ2 = transform_0.OfPoint(line.GetEndPoint(1));
				double_12 = Math.Min(double_12, Math.Min(xYZ.X, xYZ2.X));
				double_13 = Math.Max(double_13, Math.Max(xYZ.X, xYZ2.X));
				double_14 = Math.Min(double_14, Math.Min(xYZ.Y, xYZ2.Y));
				double_15 = Math.Max(double_15, Math.Max(xYZ.Y, xYZ2.Y));
				bool_7 = true;
			}
		}
	}

	static ArrangeBeamViewsViewModel()
	{
		axeLHWAF1aF = new Dictionary<string, BoundingBoxXYZ>();
		bhCLH8hT39C = new HashSet<string>();
	}

	[CompilerGenerated]
	private bool wCSLH0kDEFv(object object_1)
	{
		if (string.IsNullOrWhiteSpace(SearchViewText))
		{
			return true;
		}
		if (object_1 is BeamViewItem beamViewItem)
		{
			return beamViewItem.Name.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	[CompilerGenerated]
	private bool PSWLH2YwFIm(object object_1)
	{
		if (!string.IsNullOrWhiteSpace(SearchSheetText))
		{
			if (object_1 is BeamSheetItem beamSheetItem2)
			{
				if (beamSheetItem2.SheetNumber.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				return beamSheetItem2.SheetName.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private View q7HLHf7BHkn(BeamViewItem xmcFEJLn5THjyTRDJc06_0)
	{
		return D9DLHS8xoUr.GetElement(xmcFEJLn5THjyTRDJc06_0.Id) as View;
	}

	[CompilerGenerated]
	private bool qWoLHIpceWR(FamilyInstance familyInstance_0)
	{
		return familyInstance_0.GetTypeId() == SelectedTitleBlock.Id;
	}

	[CompilerGenerated]
	private bool mqtLHyyKusr(FamilyInstance familyInstance_0)
	{
		return familyInstance_0.GetTypeId() == SelectedTitleBlock.Id;
	}

	internal static bool FN6XvFwXhyO4EsDCo2IS()
	{
		return QXYsWuwXGXQwuovOfeQV == null;
	}
}
