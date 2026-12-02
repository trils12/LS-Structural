using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Data;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Services;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

using View = Autodesk.Revit.DB.View;

public class ArrangeFoundationViewsViewModel : INotifyPropertyChanged
{
	private readonly Document KiRUYyCpxOD;

	private bool aErUYSmQRNq;

	private bool EiJUYWS51DW;

	private readonly Dictionary<ElementId, FoundationViewMarkMatch> BPwUY8xRLja = new Dictionary<ElementId, FoundationViewMarkMatch>();

	[CompilerGenerated]
	private readonly Dictionary<ElementId, FoundationViewSizeInfo> oH4UY5BVAkL = new Dictionary<ElementId, FoundationViewSizeInfo>();

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationVirtualSheet> jsqUYuyPkjs = new ObservableCollection<FoundationVirtualSheet>();

	private FoundationVirtualSheet qn2UY1cI3Ir;

	[CompilerGenerated]
	private Action d6tUY7TFq62;

	[CompilerGenerated]
	private ObservableCollection<FoundationViewItem> AHOUYOD5KSk = new ObservableCollection<FoundationViewItem>();

	[CompilerGenerated]
	private ObservableCollection<FoundationSheetItem> sTvUYqlATlF = new ObservableCollection<FoundationSheetItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationViewGroup> WkGUYgyh9Lb = new ObservableCollection<FoundationViewGroup>();

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationViewAssignment> jXhUYaLKT2Y = new ObservableCollection<FoundationViewAssignment>();

	[CompilerGenerated]
	private ICollectionView Hj4UYKvAMr4;

	[CompilerGenerated]
	private ICollectionView iUhUYESp8LD;

	[CompilerGenerated]
	private ICollectionView uvLUY4j9e63;

	private string dkCUYo7kibj;

	private string mgdUYk8QrsS = string.Empty;

	private string xQRUYAR1X1J = string.Empty;

	private bool VeDUYFN1LIx = true;

	private int IVWUYYxfQZ1;

	private string SxwUYdjhodK = "LOP TREN;LT;TOP;THEP TREN";

	private string XcHUYpVkiqf = "LOP DUOI;LD;BOTTOM;THEP DUOI";

	[CompilerGenerated]
	private XYZ diIUYtHfsbC;

	[CompilerGenerated]
	private XYZ dk4UYzJjRsJ;

	private bool UU9UdV1VqfB;

	private string xbDUdnKkxqs = "Chua chon vung bo tri";

	private double hXpUdsNLFPW = 15.0;

	private string UT0UdHBKxZR = "15";

	private double kjyUdUvqQob = 20.0;

	private string CqlUdLruMau = "20";

	private double LmHUdCyQ6yV;

	private string BYrUdiPZurP = "0";

	private double jqEUdeTFEc4;

	private string rByUdlTCf3q = "0";

	private double wy1UdM6FvEN;

	private string IVGUd9WqZS6 = "0";

	private double XMKUdxvSayp = 5.0;

	private string FVTUdmoXCwJ = "5";

	private int TdJUdj8INer = 1;

	private ObservableCollection<FoundationArrangerTypeItem> VAGUdNYGWBn = new ObservableCollection<FoundationArrangerTypeItem>();

	private FoundationArrangerTypeItem a3BUdcEUVGi;

	private FoundationArrangerTypeItem ujdUdT8Tn0R;

	internal static object NkQfs1w6uCu8N7b7CyEt;

	public Dictionary<ElementId, FoundationViewSizeInfo> ViewSizeCache
	{
		[CompilerGenerated]
		get
		{
			return oH4UY5BVAkL;
		}
	}

	public ObservableCollection<FoundationVirtualSheet> VirtualSheets
	{
		[CompilerGenerated]
		get
		{
			return jsqUYuyPkjs;
		}
	}

	public FoundationVirtualSheet SelectedVirtualSheet
	{
		get
		{
			return qn2UY1cI3Ir;
		}
		set
		{
			qn2UY1cI3Ir = value;
			Iu3UYiwebGx("SelectedVirtualSheet");
		}
	}

	public ObservableCollection<FoundationViewItem> Views
	{
		[CompilerGenerated]
		get
		{
			return AHOUYOD5KSk;
		}
		[CompilerGenerated]
		set
		{
			AHOUYOD5KSk = value;
		}
	}

	public ObservableCollection<FoundationSheetItem> Sheets
	{
		[CompilerGenerated]
		get
		{
			return sTvUYqlATlF;
		}
		[CompilerGenerated]
		set
		{
			sTvUYqlATlF = value;
		}
	}

	public ObservableCollection<FoundationViewGroup> FoundationGroups
	{
		[CompilerGenerated]
		get
		{
			return WkGUYgyh9Lb;
		}
	}

	public ObservableCollection<FoundationViewAssignment> UnassignedFoundationViews
	{
		[CompilerGenerated]
		get
		{
			return jXhUYaLKT2Y;
		}
	}

	public ICollectionView FilteredViews
	{
		[CompilerGenerated]
		get
		{
			return Hj4UYKvAMr4;
		}
		[CompilerGenerated]
		set
		{
			Hj4UYKvAMr4 = value;
		}
	}

	public ICollectionView FilteredSheets
	{
		[CompilerGenerated]
		get
		{
			return iUhUYESp8LD;
		}
		[CompilerGenerated]
		set
		{
			iUhUYESp8LD = value;
		}
	}

	public ICollectionView FilteredFoundationGroups
	{
		[CompilerGenerated]
		get
		{
			return uvLUY4j9e63;
		}
		[CompilerGenerated]
		set
		{
			uvLUY4j9e63 = value;
		}
	}

	public string GroupingStatus
	{
		get
		{
			return dkCUYo7kibj;
		}
		set
		{
			dkCUYo7kibj = value;
			Iu3UYiwebGx("GroupingStatus");
		}
	}

	public string SearchViewText
	{
		get
		{
			return mgdUYk8QrsS;
		}
		set
		{
			mgdUYk8QrsS = value;
			Iu3UYiwebGx("SearchViewText");
			ICollectionView filteredViews = FilteredViews;
			if (filteredViews != null)
			{
				filteredViews.Refresh();
			}
			ICollectionView filteredFoundationGroups = FilteredFoundationGroups;
			if (filteredFoundationGroups != null)
			{
				filteredFoundationGroups.Refresh();
			}
		}
	}

	public string SearchSheetText
	{
		get
		{
			return xQRUYAR1X1J;
		}
		set
		{
			xQRUYAR1X1J = value;
			Iu3UYiwebGx("SearchSheetText");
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
			return VeDUYFN1LIx;
		}
		set
		{
			if (VeDUYFN1LIx != value)
			{
				VeDUYFN1LIx = value;
				Iu3UYiwebGx("IsOptionA");
				Iu3UYiwebGx("IsOptionB");
				OwaUYbI2CCx();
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

	public int LayoutMode
	{
		get
		{
			return IVWUYYxfQZ1;
		}
		set
		{
			IVWUYYxfQZ1 = value;
			Iu3UYiwebGx("LayoutMode");
			OwaUYbI2CCx();
		}
	}

	public string TopRebarKeywords
	{
		get
		{
			return SxwUYdjhodK;
		}
		set
		{
			SxwUYdjhodK = value;
			Iu3UYiwebGx("TopRebarKeywords");
			y4jUYc0m7Mn();
			OwaUYbI2CCx();
		}
	}

	public string BottomRebarKeywords
	{
		get
		{
			return XcHUYpVkiqf;
		}
		set
		{
			XcHUYpVkiqf = value;
			Iu3UYiwebGx("BottomRebarKeywords");
			y4jUYc0m7Mn();
			OwaUYbI2CCx();
		}
	}

	public XYZ Pick1
	{
		[CompilerGenerated]
		get
		{
			return diIUYtHfsbC;
		}
		[CompilerGenerated]
		set
		{
			diIUYtHfsbC = value;
		}
	}

	public XYZ Pick2
	{
		[CompilerGenerated]
		get
		{
			return dk4UYzJjRsJ;
		}
		[CompilerGenerated]
		set
		{
			dk4UYzJjRsJ = value;
		}
	}

	public bool HasPickedRegion
	{
		get
		{
			return UU9UdV1VqfB;
		}
		set
		{
			UU9UdV1VqfB = value;
			Iu3UYiwebGx("HasPickedRegion");
			OwaUYbI2CCx();
		}
	}

	public string PickStatus
	{
		get
		{
			return xbDUdnKkxqs;
		}
		set
		{
			xbDUdnKkxqs = value;
			Iu3UYiwebGx("PickStatus");
		}
	}

	public double FoundationVerticalSpacing
	{
		get
		{
			return hXpUdsNLFPW;
		}
		set
		{
			hXpUdsNLFPW = value;
			Iu3UYiwebGx("FoundationVerticalSpacing");
			OwaUYbI2CCx();
		}
	}

	public string FoundationVerticalSpacingStr
	{
		get
		{
			return UT0UdHBKxZR;
		}
		set
		{
			UT0UdHBKxZR = value;
			Iu3UYiwebGx("FoundationVerticalSpacingStr");
			if (double.TryParse(value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				hXpUdsNLFPW = result;
				Iu3UYiwebGx("FoundationVerticalSpacing");
				OwaUYbI2CCx();
			}
		}
	}

	public double FoundationHorizontalSpacing
	{
		get
		{
			return kjyUdUvqQob;
		}
		set
		{
			kjyUdUvqQob = value;
			Iu3UYiwebGx("FoundationHorizontalSpacing");
			OwaUYbI2CCx();
		}
	}

	public string FoundationHorizontalSpacingStr
	{
		get
		{
			return CqlUdLruMau;
		}
		set
		{
			CqlUdLruMau = value;
			Iu3UYiwebGx("FoundationHorizontalSpacingStr");
			if (double.TryParse(value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				kjyUdUvqQob = result;
				Iu3UYiwebGx("FoundationHorizontalSpacing");
				OwaUYbI2CCx();
			}
		}
	}

	public double ViewWidthOffset
	{
		get
		{
			return LmHUdCyQ6yV;
		}
		set
		{
			LmHUdCyQ6yV = value;
			Iu3UYiwebGx("ViewWidthOffset");
			OwaUYbI2CCx();
		}
	}

	public string ViewWidthOffsetStr
	{
		get
		{
			return BYrUdiPZurP;
		}
		set
		{
			BYrUdiPZurP = value;
			Iu3UYiwebGx("ViewWidthOffsetStr");
			if (double.TryParse(value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				LmHUdCyQ6yV = result;
				Iu3UYiwebGx("ViewWidthOffset");
				OwaUYbI2CCx();
			}
		}
	}

	public double ViewHeightOffset
	{
		get
		{
			return jqEUdeTFEc4;
		}
		set
		{
			jqEUdeTFEc4 = value;
			Iu3UYiwebGx("ViewHeightOffset");
			OwaUYbI2CCx();
		}
	}

	public string ViewHeightOffsetStr
	{
		get
		{
			return rByUdlTCf3q;
		}
		set
		{
			rByUdlTCf3q = value;
			Iu3UYiwebGx("ViewHeightOffsetStr");
			if (double.TryParse(value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				jqEUdeTFEc4 = result;
				Iu3UYiwebGx("ViewHeightOffset");
				OwaUYbI2CCx();
			}
		}
	}

	public double LabelOffsetX
	{
		get
		{
			return wy1UdM6FvEN;
		}
		set
		{
			wy1UdM6FvEN = value;
			Iu3UYiwebGx("LabelOffsetX");
		}
	}

	public string LabelOffsetXStr
	{
		get
		{
			return IVGUd9WqZS6;
		}
		set
		{
			IVGUd9WqZS6 = value;
			Iu3UYiwebGx("LabelOffsetXStr");
			if (double.TryParse(value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				wy1UdM6FvEN = result;
				Iu3UYiwebGx("LabelOffsetX");
			}
		}
	}

	public double LabelOffsetY
	{
		get
		{
			return XMKUdxvSayp;
		}
		set
		{
			XMKUdxvSayp = value;
			Iu3UYiwebGx("LabelOffsetY");
		}
	}

	public string LabelOffsetYStr
	{
		get
		{
			return FVTUdmoXCwJ;
		}
		set
		{
			FVTUdmoXCwJ = value;
			Iu3UYiwebGx("LabelOffsetYStr");
			if (double.TryParse(value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				XMKUdxvSayp = result;
				Iu3UYiwebGx("LabelOffsetY");
			}
		}
	}

	public int LabelAlign
	{
		get
		{
			return TdJUdj8INer;
		}
		set
		{
			TdJUdj8INer = value;
			Iu3UYiwebGx("LabelAlign");
			Iu3UYiwebGx("IsLabelLeft");
			Iu3UYiwebGx("IsLabelCenter");
			Iu3UYiwebGx("IsLabelRight");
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

	public ObservableCollection<FoundationArrangerTypeItem> ViewportTypes
	{
		get
		{
			return VAGUdNYGWBn;
		}
		set
		{
			VAGUdNYGWBn = value;
			Iu3UYiwebGx("ViewportTypes");
		}
	}

	public FoundationArrangerTypeItem SelectedMcdViewportType
	{
		get
		{
			return a3BUdcEUVGi;
		}
		set
		{
			a3BUdcEUVGi = value;
			Iu3UYiwebGx("SelectedMcdViewportType");
		}
	}

	public FoundationArrangerTypeItem SelectedMcnViewportType
	{
		get
		{
			return ujdUdT8Tn0R;
		}
		set
		{
			ujdUdT8Tn0R = value;
			Iu3UYiwebGx("SelectedMcnViewportType");
		}
	}

	public event Action LayoutUpdated
	{
		[CompilerGenerated]
		add
		{
			Action action = d6tUY7TFq62;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref d6tUY7TFq62, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = d6tUY7TFq62;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref d6tUY7TFq62, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void Iu3UYiwebGx([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public ArrangeFoundationViewsViewModel(UIApplication uiapplication_0)
	{
		KiRUYyCpxOD = uiapplication_0.ActiveUIDocument.Document;
		aErUYSmQRNq = true;
		ArrangeFoundationViewsSettings yxdPcjqFp8u = ArrangeFoundationViewsSettingsStorage.yDbsCfp9ZI3();
		TopRebarKeywords = yxdPcjqFp8u.TopRebarKeywords;
		BottomRebarKeywords = yxdPcjqFp8u.BottomRebarKeywords;
		IsOptionA = yxdPcjqFp8u.IsOptionA;
		FoundationVerticalSpacing = yxdPcjqFp8u.FoundationVerticalSpacing;
		UT0UdHBKxZR = yxdPcjqFp8u.FoundationVerticalSpacing.ToString(CultureInfo.InvariantCulture);
		FoundationHorizontalSpacing = yxdPcjqFp8u.FoundationHorizontalSpacing;
		CqlUdLruMau = yxdPcjqFp8u.FoundationHorizontalSpacing.ToString(CultureInfo.InvariantCulture);
		LabelOffsetX = yxdPcjqFp8u.LabelOffsetX;
		IVGUd9WqZS6 = yxdPcjqFp8u.LabelOffsetX.ToString(CultureInfo.InvariantCulture);
		LabelOffsetY = yxdPcjqFp8u.LabelOffsetY;
		FVTUdmoXCwJ = yxdPcjqFp8u.LabelOffsetY.ToString(CultureInfo.InvariantCulture);
		LabelAlign = yxdPcjqFp8u.LabelAlign;
		LayoutMode = yxdPcjqFp8u.LayoutMode;
		ViewWidthOffset = yxdPcjqFp8u.ViewWidthOffset;
		BYrUdiPZurP = yxdPcjqFp8u.ViewWidthOffset.ToString(CultureInfo.InvariantCulture);
		ViewHeightOffset = yxdPcjqFp8u.ViewHeightOffset;
		rByUdlTCf3q = yxdPcjqFp8u.ViewHeightOffset.ToString(CultureInfo.InvariantCulture);
		yAPUYMM4aBC();
		List<FoundationArrangerTypeItem> list = (from ElementType x in new FilteredElementCollector(KiRUYyCpxOD).OfClass(typeof(ElementType))
			where ((Element)x).get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString() == "Viewport"
			orderby x.Name
			select new FoundationArrangerTypeItem(x)).ToList();
		ViewportTypes = new ObservableCollection<FoundationArrangerTypeItem>(list);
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
			return object_1 is FoundationViewItem foundationViewItem && foundationViewItem.Name.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0;
		};
		LWRUYl2P8vC();
		FilteredSheets = CollectionViewSource.GetDefaultView(Sheets);
		FilteredSheets.Filter = (object object_1) =>
		{
			if (string.IsNullOrWhiteSpace(SearchSheetText))
			{
				return true;
			}
			if (!(object_1 is FoundationSheetItem foundationSheetItem2))
			{
				return false;
			}
			return foundationSheetItem2.SheetNumber.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) >= 0 || foundationSheetItem2.SheetName.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) >= 0;
		};
		if (!string.IsNullOrEmpty(yxdPcjqFp8u.SelectedMcdViewportTypeName) && ViewportTypes != null)
		{
			FoundationArrangerTypeItem foundationArrangerTypeItem = ViewportTypes.FirstOrDefault((FoundationArrangerTypeItem x) => x.Name == yxdPcjqFp8u.SelectedMcdViewportTypeName);
			if (foundationArrangerTypeItem != null)
			{
				SelectedMcdViewportType = foundationArrangerTypeItem;
			}
		}
		if (!string.IsNullOrEmpty(yxdPcjqFp8u.SelectedMcnViewportTypeName) && ViewportTypes != null)
		{
			FoundationArrangerTypeItem foundationArrangerTypeItem2 = ViewportTypes.FirstOrDefault((FoundationArrangerTypeItem x) => x.Name == yxdPcjqFp8u.SelectedMcnViewportTypeName);
			if (foundationArrangerTypeItem2 != null)
			{
				SelectedMcnViewportType = foundationArrangerTypeItem2;
			}
		}
		aErUYSmQRNq = false;
		OwaUYbI2CCx();
	}

	public void Xm7UYedgBYp()
	{
		ArrangeFoundationViewsSettings arrangeFoundationViewsSettings = new ArrangeFoundationViewsSettings
		{
			TopRebarKeywords = TopRebarKeywords,
			BottomRebarKeywords = BottomRebarKeywords,
			IsOptionA = IsOptionA,
			FoundationVerticalSpacing = FoundationVerticalSpacing,
			FoundationHorizontalSpacing = FoundationHorizontalSpacing,
			LabelOffsetX = LabelOffsetX,
			LabelOffsetY = LabelOffsetY,
			LabelAlign = LabelAlign
		};
		FoundationArrangerTypeItem selectedMcdViewportType = SelectedMcdViewportType;
		object obj;
		if (selectedMcdViewportType != null)
		{
			obj = selectedMcdViewportType.Name;
			if (obj != null)
			{
				goto IL_007d;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_007d;
		IL_00a2:
		object obj2;
		arrangeFoundationViewsSettings.SelectedMcnViewportTypeName = (string)obj2;
		arrangeFoundationViewsSettings.LayoutMode = LayoutMode;
		arrangeFoundationViewsSettings.ViewWidthOffset = ViewWidthOffset;
		arrangeFoundationViewsSettings.ViewHeightOffset = ViewHeightOffset;
		ArrangeFoundationViewsSettingsStorage.IsesC2Q7M9X(arrangeFoundationViewsSettings);
		return;
		IL_007d:
		arrangeFoundationViewsSettings.SelectedMcdViewportTypeName = (string)obj;
		FoundationArrangerTypeItem selectedMcnViewportType = SelectedMcnViewportType;
		if (selectedMcnViewportType == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedMcnViewportType.Name;
			if (obj2 != null)
			{
				goto IL_00a2;
			}
		}
		obj2 = "";
		goto IL_00a2;
	}

	private void LWRUYl2P8vC()
	{
		FilteredFoundationGroups = CollectionViewSource.GetDefaultView(FoundationGroups);
		FilteredFoundationGroups.Filter = (object object_1) =>
		{
			if (string.IsNullOrWhiteSpace(SearchViewText))
			{
				return true;
			}
			return object_1 is FoundationViewGroup foundationViewGroup2 && (foundationViewGroup2.CoreName.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0 || foundationViewGroup2.Views.Any((FoundationViewAssignment foundationViewAssignment_0) => foundationViewAssignment_0.Name.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0));
		};
		Iu3UYiwebGx("FilteredFoundationGroups");
	}

	private void yAPUYMM4aBC()
	{
		List<View> list = new List<View>();
		bool flag = false;
		if (KiRUYyCpxOD.ActiveView is ViewSheet viewSheet)
		{
			list = (from id in viewSheet.GetAllPlacedViews()
				select KiRUYyCpxOD.GetElement(id) as View into v
				where v != null
				where v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail || v.ViewType == ViewType.DraftingView || v.ViewType == ViewType.EngineeringPlan || v.ViewType == ViewType.FloorPlan
				where !v.IsTemplate
				select v).ToList();
			if (list.Any())
			{
				flag = true;
			}
		}
		if (!flag)
		{
			list = (from View v in new FilteredElementCollector(KiRUYyCpxOD).OfClass(typeof(View))
				where v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail || v.ViewType == ViewType.DraftingView || v.ViewType == ViewType.EngineeringPlan || v.ViewType == ViewType.FloorPlan
				where !v.IsTemplate
				select v).ToList();
		}
		BPwUY8xRLja.Clear();
		FoundationMarkMatcher foundationMarkMatcher2 = FoundationViewMarkHelper.FTDUAyU7r4H(KiRUYyCpxOD);
		foreach (View item in list)
		{
			HashSet<string> hashSet_ = foundationMarkMatcher2.UWHUA6ka9hQ(item.Name);
			FoundationViewMarkMatch value = FoundationViewMarkHelper.x9VUAS3kWDw(KiRUYyCpxOD, item, foundationMarkMatcher2, hashSet_);
			BPwUY8xRLja[item.Id] = value;
		}
		HashSet<string> JaDPc3GDaOp = new HashSet<string>(from x in BPwUY8xRLja.Values
			where !x.IsSectionLike && x.MatchingMarks.Count == 1
			select x.MatchingMarks.First(), StringComparer.OrdinalIgnoreCase);
		List<View> list2 = list.Where((View view) =>
		{
			FoundationViewMarkMatch foundationViewMarkMatch2 = BPwUY8xRLja[view.Id];
			if (foundationViewMarkMatch2.MatchingMarks.Count != 1)
			{
				return false;
			}
			return !foundationViewMarkMatch2.IsSectionLike || JaDPc3GDaOp.Contains(foundationViewMarkMatch2.MatchingMarks.First());
		}).ToList();
		foreach (View item2 in list2)
		{
			try
			{
				FoundationViewItem foundationViewItem = new FoundationViewItem(item2);
				foundationViewItem.PropertyChanged += DiNUY9qItDP;
				if (flag)
				{
					foundationViewItem.IsSelected = true;
				}
				Views.Add(foundationViewItem);
			}
			catch
			{
			}
		}
		Views = new ObservableCollection<FoundationViewItem>(Views.OrderBy((FoundationViewItem s) => s.Name));
		foreach (ViewSheet item3 in (from ViewSheet s in new FilteredElementCollector(KiRUYyCpxOD).OfClass(typeof(ViewSheet))
			orderby s.SheetNumber
			select s).ToList())
		{
			FoundationSheetItem foundationSheetItem2 = new FoundationSheetItem(item3);
			foundationSheetItem2.PropertyChanged += RCbUYxL0ZfW;
			Sheets.Add(foundationSheetItem2);
		}
		KUfUYNcxvRy(list2);
		y4jUYc0m7Mn();
	}

	private void DiNUY9qItDP(object sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "IsSelected") || aErUYSmQRNq || EiJUYWS51DW)
		{
			return;
		}
		foreach (FoundationViewGroup foundationGroup in FoundationGroups)
		{
			foundationGroup.Sb6UFNSDwfK();
		}
		OwaUYbI2CCx();
	}

	private void RCbUYxL0ZfW(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			OwaUYbI2CCx();
		}
	}

	public IEnumerable<FoundationViewItem> E1dUYmZbBHB()
	{
		return Views.Where((FoundationViewItem s) => s.IsSelected);
	}

	public IEnumerable<FoundationSheetItem> jrAUYjcDayI()
	{
		return Sheets.Where((FoundationSheetItem s) => s.IsSelected);
	}

	private void KUfUYNcxvRy(List<View> list_0)
	{
		ViewSizeCache.Clear();
		foreach (View item in list_0)
		{
			try
			{
				ViewSizeCache[item.Id] = new FoundationViewSizeInfo
				{
					Id = item.Id,
					Name = item.Name,
					Width = fHYUY6xykPN(item),
					Height = QH7UYr0mgj8(item)
				};
			}
			catch
			{
			}
		}
	}

	private void y4jUYc0m7Mn()
	{
		if (aErUYSmQRNq && Views.Count == 0)
		{
			return;
		}
		EiJUYWS51DW = true;
		try
		{
			FoundationGroups.Clear();
			UnassignedFoundationViews.Clear();
			Dictionary<string, FoundationViewGroup> dictionary = new Dictionary<string, FoundationViewGroup>(StringComparer.OrdinalIgnoreCase);
			BeamNaturalStringComparer comparer = new BeamNaturalStringComparer();
			foreach (FoundationViewItem item in Views.OrderBy((FoundationViewItem x) => x.Name, comparer))
			{
				BPwUY8xRLja.TryGetValue(item.Id, out var value);
				string text = ((value != null && value.MatchingMarks.Count == 1) ? value.MatchingMarks.First().Trim() : string.Empty);
				FoundationViewAssignment foundationViewAssignment = new FoundationViewAssignment
				{
					ViewItem = item,
					Kind = tEQUYTS01cQ(item.Name, value),
					Status = ((value != null && value.IsSectionLike) ? "Đã ghép theo Mark và mặt phẳng cắt" : "Đã ghép theo Mark và category móng")
				};
				if (!string.IsNullOrWhiteSpace(text))
				{
					if (!dictionary.TryGetValue(text, out var value2))
					{
						value2 = (dictionary[text] = new FoundationViewGroup
						{
							CoreName = text
						});
					}
					value2.Views.Add(foundationViewAssignment);
				}
				else
				{
					item.IsSelected = false;
					foundationViewAssignment.Status = "Không xác định được duy nhất một Mark móng";
					UnassignedFoundationViews.Add(foundationViewAssignment);
				}
			}
			foreach (FoundationViewGroup item2 in dictionary.Values.OrderBy((FoundationViewGroup x) => x.CoreName, comparer))
			{
				FoundationGroups.Add(item2);
				item2.Sb6UFNSDwfK();
			}
			GroupingStatus = $"Đã xác thực {Views.Count} View theo Mark + category; {FoundationGroups.Count} nhóm móng.";
			LWRUYl2P8vC();
			Iu3UYiwebGx("FoundationGroups");
			Iu3UYiwebGx("UnassignedFoundationViews");
		}
		finally
		{
			EiJUYWS51DW = false;
		}
	}

	private FoundationViewKind tEQUYTS01cQ(string string_11, FoundationViewMarkMatch foundationViewMarkMatch_0)
	{
		if (foundationViewMarkMatch_0 == null || !foundationViewMarkMatch_0.IsSectionLike)
		{
			string[] string_12 = TopRebarKeywords.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			string[] string_13 = BottomRebarKeywords.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			if (OwbUYGuU24k(string_11, string_12))
			{
				return FoundationViewKind.TopRebar;
			}
			if (!OwbUYGuU24k(string_11, string_13))
			{
				return FoundationViewKind.Other;
			}
			return FoundationViewKind.BottomRebar;
		}
		return FoundationViewKind.Section;
	}

	public FoundationViewKind mvxUY36WyHm(ElementId elementId_0)
	{
		foreach (FoundationViewGroup foundationGroup in FoundationGroups)
		{
			FoundationViewAssignment foundationViewAssignment = foundationGroup.Views.FirstOrDefault((FoundationViewAssignment x) => x.Id != null && x.Id.Equals(elementId_0));
			if (foundationViewAssignment != null)
			{
				return foundationViewAssignment.Kind;
			}
		}
		return FoundationViewKind.Other;
	}

	public List<FoundationViewGroupData> vo4UYZI79I3()
	{
		return (from g in FoundationGroups
			where g.Views.Any((FoundationViewAssignment x) => x.ViewItem != null && x.ViewItem.IsSelected)
			select new FoundationViewGroupData
			{
				CoreName = g.CoreName,
				SectionViewIds = (from x in g.Views
					where x.Kind == FoundationViewKind.Section && x.ViewItem.IsSelected
					select x.Id).ToList(),
				TopRebarViewIds = (from x in g.Views
					where x.Kind == FoundationViewKind.TopRebar && x.ViewItem.IsSelected
					select x.Id).ToList(),
				BottomRebarViewIds = (from x in g.Views
					where x.Kind == FoundationViewKind.BottomRebar && x.ViewItem.IsSelected
					select x.Id).ToList(),
				OtherViewIds = (from x in g.Views
					where x.Kind == FoundationViewKind.Other && x.ViewItem.IsSelected
					select x.Id).ToList()
			}).ToList();
	}

	public void x3rUYP9Zeu4(FoundationViewGroup foundationViewGroup_0, FoundationViewGroup foundationViewGroup_1)
	{
		if (foundationViewGroup_0 != null && foundationViewGroup_1 != null && foundationViewGroup_0 != foundationViewGroup_1)
		{
			int num = FoundationGroups.IndexOf(foundationViewGroup_0);
			int num2 = FoundationGroups.IndexOf(foundationViewGroup_1);
			if (num >= 0 && num2 >= 0)
			{
				FoundationGroups.Move(num, num2);
				OwaUYbI2CCx();
			}
		}
	}

	public void l2EUYROcM3H(FoundationViewAssignment foundationViewAssignment_0, FoundationViewGroup foundationViewGroup_0, int int_2 = -1)
	{
		if (foundationViewAssignment_0 == null || foundationViewGroup_0 == null)
		{
			return;
		}
		FoundationViewGroup foundationViewGroup2 = FoundationGroups.FirstOrDefault((FoundationViewGroup g) => g.Views.Contains(foundationViewAssignment_0));
		if (foundationViewGroup2 == foundationViewGroup_0 && int_2 >= 0)
		{
			int num = foundationViewGroup2.Views.IndexOf(foundationViewAssignment_0);
			if (num >= 0 && num < int_2)
			{
				int_2--;
			}
		}
		foreach (FoundationViewGroup foundationGroup in FoundationGroups)
		{
			foundationGroup.Views.Remove(foundationViewAssignment_0);
		}
		UnassignedFoundationViews.Remove(foundationViewAssignment_0);
		if (foundationViewAssignment_0.ViewItem != null)
		{
			foundationViewAssignment_0.ViewItem.IsSelected = true;
		}
		foundationViewAssignment_0.Status = "Đã chỉnh thủ công";
		if (int_2 < 0 || int_2 > foundationViewGroup_0.Views.Count)
		{
			foundationViewGroup_0.Views.Add(foundationViewAssignment_0);
		}
		else
		{
			foundationViewGroup_0.Views.Insert(int_2, foundationViewAssignment_0);
		}
		foreach (FoundationViewGroup foundationGroup2 in FoundationGroups)
		{
			foundationGroup2.Sb6UFNSDwfK();
		}
		OwaUYbI2CCx();
	}

	public void csLUYJ1JttI(FoundationViewAssignment foundationViewAssignment_0)
	{
		if (foundationViewAssignment_0 == null)
		{
			return;
		}
		foreach (FoundationViewGroup foundationGroup in FoundationGroups)
		{
			foundationGroup.Views.Remove(foundationViewAssignment_0);
		}
		if (!UnassignedFoundationViews.Contains(foundationViewAssignment_0))
		{
			UnassignedFoundationViews.Add(foundationViewAssignment_0);
		}
		if (foundationViewAssignment_0.ViewItem != null)
		{
			foundationViewAssignment_0.ViewItem.IsSelected = false;
		}
		foundationViewAssignment_0.Status = "Đã loại khỏi bố trí";
		foreach (FoundationViewGroup foundationGroup2 in FoundationGroups)
		{
			foundationGroup2.Sb6UFNSDwfK();
		}
		OwaUYbI2CCx();
	}

	public void JJ3UYDVaq2W()
	{
		y4jUYc0m7Mn();
		OwaUYbI2CCx();
	}

	public void OwaUYbI2CCx()
	{
		if (aErUYSmQRNq || EiJUYWS51DW)
		{
			return;
		}
		VirtualSheets.Clear();
		SelectedVirtualSheet = null;
		if (ViewSizeCache.Count == 0)
		{
			d6tUY7TFq62?.Invoke();
		}
		else if (E1dUYmZbBHB().ToList().Count != 0)
		{
			double num = ((!HasPickedRegion) ? 2.7591863517060364 : Math.Abs(Pick1.X - Pick2.X));
			double num2 = ((!HasPickedRegion) ? 1.9488188976377951 : Math.Abs(Pick1.Y - Pick2.Y));
			double num3 = FoundationVerticalSpacing / 304.8;
			double num4 = FoundationHorizontalSpacing / 304.8;
			List<FoundationViewSizeGroup> list = new List<FoundationViewSizeGroup>();
			foreach (FoundationViewGroup foundationGroup in FoundationGroups)
			{
				FoundationViewSizeGroup foundationViewSizeGroup2 = new FoundationViewSizeGroup
				{
					CoreName = foundationGroup.CoreName
				};
				foreach (FoundationViewAssignment item2 in foundationGroup.Views.Where((FoundationViewAssignment foundationViewAssignment) => foundationViewAssignment.ViewItem != null && foundationViewAssignment.ViewItem.IsSelected))
				{
					if (!ViewSizeCache.TryGetValue(item2.Id, out var value))
					{
						continue;
					}
					FoundationViewSizeInfo item = new FoundationViewSizeInfo
					{
						Id = value.Id,
						Name = value.Name,
						Width = value.Width + ViewWidthOffset / 304.8,
						Height = value.Height + ViewHeightOffset / 304.8
					};
					if (item2.Kind != FoundationViewKind.Section)
					{
						if (item2.Kind != FoundationViewKind.TopRebar)
						{
							if (item2.Kind != FoundationViewKind.BottomRebar)
							{
								foundationViewSizeGroup2.OtherViews.Add(item);
							}
							else
							{
								foundationViewSizeGroup2.BottomRebarViews.Add(item);
							}
						}
						else
						{
							foundationViewSizeGroup2.TopRebarViews.Add(item);
						}
					}
					else
					{
						foundationViewSizeGroup2.SectionViews.Add(item);
					}
				}
				if (foundationViewSizeGroup2.SectionViews.Count + foundationViewSizeGroup2.TopRebarViews.Count + foundationViewSizeGroup2.BottomRebarViews.Count + foundationViewSizeGroup2.OtherViews.Count > 0)
				{
					list.Add(foundationViewSizeGroup2);
				}
			}
			int num5 = 1;
			FoundationVirtualSheet foundationVirtualSheet = new FoundationVirtualSheet
			{
				SheetIndex = 1,
				Width = num,
				Height = num2
			};
			foundationVirtualSheet.CurrentRowGroup = new FoundationSheetRowGroup
			{
				TopY = 0.0
			};
			foundationVirtualSheet.RowGroups.Add(foundationVirtualSheet.CurrentRowGroup);
			VirtualSheets.Add(foundationVirtualSheet);
			double num6 = 0.0;
			List<(FoundationViewBlock, double, double)> list2 = new List<(FoundationViewBlock, double, double)>();
			foreach (FoundationViewSizeGroup item3 in list)
			{
				FoundationViewBlock nGpIhfUF0an4XWDtUgD9 = null;
				if (LayoutMode == 0)
				{
					FoundationViewBlock nGpIhfUF0an4XWDtUgD10 = H8GUYBylGyk(item3, 1, num3, num4);
					if (num6 <= 0.0 || !(num6 + nGpIhfUF0an4XWDtUgD10.Width > num))
					{
						nGpIhfUF0an4XWDtUgD9 = nGpIhfUF0an4XWDtUgD10;
					}
					else
					{
						FoundationViewBlock nGpIhfUF0an4XWDtUgD11 = H8GUYBylGyk(item3, 3, num3, num4);
						if (!(num6 + nGpIhfUF0an4XWDtUgD11.Width > num))
						{
							nGpIhfUF0an4XWDtUgD9 = nGpIhfUF0an4XWDtUgD11;
						}
						else
						{
							FoundationViewBlock nGpIhfUF0an4XWDtUgD12 = H8GUYBylGyk(item3, 2, num3, num4);
							if (num6 + nGpIhfUF0an4XWDtUgD12.Width <= num)
							{
								nGpIhfUF0an4XWDtUgD9 = nGpIhfUF0an4XWDtUgD12;
							}
						}
					}
					if (nGpIhfUF0an4XWDtUgD9 == null)
					{
						nGpIhfUF0an4XWDtUgD9 = nGpIhfUF0an4XWDtUgD10;
					}
				}
				else
				{
					nGpIhfUF0an4XWDtUgD9 = H8GUYBylGyk(item3, LayoutMode, num3, num4);
				}
				if (!(num6 <= 0.0) && num6 + nGpIhfUF0an4XWDtUgD9.Width > num)
				{
					LJyUYvt52h1(foundationVirtualSheet.CurrentRowGroup, list2);
					list2.Clear();
					double maxBlockHeight = foundationVirtualSheet.CurrentRowGroup.MaxBlockHeight;
					double num7 = foundationVirtualSheet.CurrentRowGroup.TopY - maxBlockHeight - num3;
					if (!(0.0 - num7 + nGpIhfUF0an4XWDtUgD9.Height <= num2))
					{
						num5++;
						foundationVirtualSheet = new FoundationVirtualSheet
						{
							SheetIndex = num5,
							Width = num,
							Height = num2
						};
						foundationVirtualSheet.CurrentRowGroup = new FoundationSheetRowGroup
						{
							TopY = 0.0
						};
						foundationVirtualSheet.RowGroups.Add(foundationVirtualSheet.CurrentRowGroup);
						VirtualSheets.Add(foundationVirtualSheet);
						num6 = 0.0;
					}
					else
					{
						foundationVirtualSheet.CurrentRowGroup = new FoundationSheetRowGroup
						{
							TopY = num7
						};
						foundationVirtualSheet.RowGroups.Add(foundationVirtualSheet.CurrentRowGroup);
						num6 = 0.0;
					}
				}
				FoundationSheetRowGroup currentRowGroup = foundationVirtualSheet.CurrentRowGroup;
				if (!(nGpIhfUF0an4XWDtUgD9.Height <= currentRowGroup.MaxBlockHeight))
				{
					currentRowGroup.MaxBlockHeight = nGpIhfUF0an4XWDtUgD9.Height;
				}
				list2.Add((nGpIhfUF0an4XWDtUgD9, num6, currentRowGroup.TopY));
				num6 += nGpIhfUF0an4XWDtUgD9.Width + num4;
			}
			LJyUYvt52h1(foundationVirtualSheet.CurrentRowGroup, list2);
			foreach (FoundationVirtualSheet virtualSheet in VirtualSheets)
			{
				foreach (FoundationSheetRowGroup rowGroup in virtualSheet.RowGroups)
				{
					foreach (FoundationViewportLayout viewport in rowGroup.Viewports)
					{
						double x = viewport.X + viewport.Width / 2.0;
						double y = virtualSheet.Height + viewport.Y - viewport.Height / 2.0;
						virtualSheet.Viewports.Add(new FoundationViewportLayout
						{
							ViewId = viewport.ViewId,
							Name = viewport.Name,
							X = x,
							Y = y,
							Width = viewport.Width,
							Height = viewport.Height
						});
					}
				}
			}
			if (VirtualSheets.Any())
			{
				SelectedVirtualSheet = VirtualSheets.First();
			}
			d6tUY7TFq62?.Invoke();
		}
		else
		{
			d6tUY7TFq62?.Invoke();
		}
	}

	private void LJyUYvt52h1(FoundationSheetRowGroup foundationSheetRowGroup_0, List<(FoundationViewBlock, double, double)> list_0)
	{
		double maxBlockHeight = foundationSheetRowGroup_0.MaxBlockHeight;
		foreach (var item in list_0)
		{
			double num = 0.0 - (maxBlockHeight - item.Item1.Height);
			foreach (FoundationBlockViewport viewport in item.Item1.Viewports)
			{
				double x = item.Item2 + viewport.LocalX;
				double y = item.Item3 + viewport.LocalY + num;
				foundationSheetRowGroup_0.Viewports.Add(new FoundationViewportLayout
				{
					ViewId = viewport.ViewId,
					Name = viewport.Name,
					X = x,
					Y = y,
					Width = viewport.Width,
					Height = viewport.Height
				});
			}
		}
	}

	private FoundationViewBlock H8GUYBylGyk(FoundationViewSizeGroup foundationViewSizeGroup_0, int int_2, double double_5, double double_6)
	{
		FoundationViewBlock nGpIhfUF0an4XWDtUgD9 = new FoundationViewBlock();
		List<FoundationViewSizeInfo> sectionViews = foundationViewSizeGroup_0.SectionViews;
		List<FoundationViewSizeInfo> topRebarViews = foundationViewSizeGroup_0.TopRebarViews;
		List<FoundationViewSizeInfo> bottomRebarViews = foundationViewSizeGroup_0.BottomRebarViews;
		List<FoundationViewSizeInfo> otherViews = foundationViewSizeGroup_0.OtherViews;
		int num = int_2;
		if (int_2 == 0)
		{
			num = 1;
		}
		if (num != 1)
		{
			if (num != 2)
			{
				double num2 = 0.0;
				double num3 = 0.0;
				List<FoundationBlockViewport> list = new List<FoundationBlockViewport>();
				double num4 = 0.0;
				List<FoundationViewSizeInfo> list2 = new List<FoundationViewSizeInfo>();
				list2.AddRange(topRebarViews);
				list2.AddRange(bottomRebarViews);
				if (list2.Any())
				{
					num2 = list2.Max((FoundationViewSizeInfo v) => v.Width);
					foreach (FoundationViewSizeInfo item in list2)
					{
						list.Add(new FoundationBlockViewport
						{
							ViewId = item.Id,
							Name = item.Name,
							Width = item.Width,
							Height = item.Height,
							LocalX = 0.0,
							LocalY = num4 - item.Height
						});
						num4 -= item.Height + double_5;
					}
					num3 = 0.0 - num4 - double_5;
					foreach (FoundationBlockViewport item2 in list)
					{
						item2.LocalX = (num2 - item2.Width) / 2.0;
					}
				}
				double num5 = 0.0;
				double num6 = 0.0;
				List<FoundationBlockViewport> list3 = new List<FoundationBlockViewport>();
				double num7 = 0.0;
				if (sectionViews.Any())
				{
					num5 = sectionViews.Max((FoundationViewSizeInfo v) => v.Width);
					foreach (FoundationViewSizeInfo item3 in sectionViews)
					{
						list3.Add(new FoundationBlockViewport
						{
							ViewId = item3.Id,
							Name = item3.Name,
							Width = item3.Width,
							Height = item3.Height,
							LocalX = 0.0,
							LocalY = num7 - item3.Height
						});
						num7 -= item3.Height + double_5;
					}
					num6 = 0.0 - num7 - double_5;
					foreach (FoundationBlockViewport item4 in list3)
					{
						item4.LocalX = (num5 - item4.Width) / 2.0;
					}
				}
				double num8 = 0.0;
				double num9 = Math.Max(num3, num6);
				if (list.Any() && list3.Any())
				{
					double num10 = 0.0 - num9;
					double num11 = num10 - (0.0 - num3);
					foreach (FoundationBlockViewport item5 in list)
					{
						item5.LocalY += num11;
						nGpIhfUF0an4XWDtUgD9.Viewports.Add(item5);
					}
					double num12 = num10 - (0.0 - num6);
					foreach (FoundationBlockViewport item6 in list3)
					{
						item6.LocalX += num2 + double_6;
						item6.LocalY += num12;
						nGpIhfUF0an4XWDtUgD9.Viewports.Add(item6);
					}
					num8 = num2 + double_6 + num5;
				}
				else if (list.Any())
				{
					nGpIhfUF0an4XWDtUgD9.Viewports.AddRange(list);
					num8 = num2;
				}
				else if (list3.Any())
				{
					nGpIhfUF0an4XWDtUgD9.Viewports.AddRange(list3);
					num8 = num5;
				}
				double num13 = 0.0;
				double num14 = 0.0;
				List<FoundationBlockViewport> list4 = new List<FoundationBlockViewport>();
				double num15 = 0.0 - num9 - ((num9 <= 0.0) ? 0.0 : double_5);
				if (otherViews.Any())
				{
					num13 = otherViews.Max((FoundationViewSizeInfo v) => v.Width);
					foreach (FoundationViewSizeInfo item7 in otherViews)
					{
						list4.Add(new FoundationBlockViewport
						{
							ViewId = item7.Id,
							Name = item7.Name,
							Width = item7.Width,
							Height = item7.Height,
							LocalX = 0.0,
							LocalY = num15 - item7.Height
						});
						num15 -= item7.Height + double_5;
					}
					num14 = 0.0 - num15 - double_5 - num9 - ((num9 <= 0.0) ? 0.0 : double_5);
					double num16 = Math.Max(num8, num13);
					if (!(num16 <= num8))
					{
						double num17 = (num16 - num8) / 2.0;
						foreach (FoundationBlockViewport viewport in nGpIhfUF0an4XWDtUgD9.Viewports)
						{
							viewport.LocalX += num17;
						}
						num8 = num16;
					}
					foreach (FoundationBlockViewport item8 in list4)
					{
						item8.LocalX = (num16 - item8.Width) / 2.0;
						nGpIhfUF0an4XWDtUgD9.Viewports.Add(item8);
					}
					num9 += num14 + ((num9 <= 0.0) ? 0.0 : double_5);
				}
				nGpIhfUF0an4XWDtUgD9.Width = num8;
				nGpIhfUF0an4XWDtUgD9.Height = num9;
			}
			else
			{
				List<FoundationViewSizeInfo> list5 = new List<FoundationViewSizeInfo>();
				list5.AddRange(sectionViews);
				list5.AddRange(topRebarViews);
				list5.AddRange(bottomRebarViews);
				list5.AddRange(otherViews);
				if (list5.Count == 0)
				{
					return nGpIhfUF0an4XWDtUgD9;
				}
				double num18 = 0.0;
				double num19 = list5.Max((FoundationViewSizeInfo v) => v.Width);
				foreach (FoundationViewSizeInfo item9 in list5)
				{
					nGpIhfUF0an4XWDtUgD9.Viewports.Add(new FoundationBlockViewport
					{
						ViewId = item9.Id,
						Name = item9.Name,
						Width = item9.Width,
						Height = item9.Height,
						LocalX = 0.0,
						LocalY = num18 - item9.Height
					});
					num18 -= item9.Height + double_5;
				}
				nGpIhfUF0an4XWDtUgD9.Width = num19;
				nGpIhfUF0an4XWDtUgD9.Height = 0.0 - num18 - double_5;
				foreach (FoundationBlockViewport viewport2 in nGpIhfUF0an4XWDtUgD9.Viewports)
				{
					viewport2.LocalX = (num19 - viewport2.Width) / 2.0;
				}
			}
		}
		else
		{
			List<FoundationViewSizeInfo> list6 = new List<FoundationViewSizeInfo>();
			list6.AddRange(bottomRebarViews);
			list6.AddRange(topRebarViews);
			list6.AddRange(sectionViews);
			list6.AddRange(otherViews);
			if (list6.Count == 0)
			{
				return nGpIhfUF0an4XWDtUgD9;
			}
			double num20 = 0.0;
			double num21 = list6.Max((FoundationViewSizeInfo v) => v.Height);
			foreach (FoundationViewSizeInfo item10 in list6)
			{
				nGpIhfUF0an4XWDtUgD9.Viewports.Add(new FoundationBlockViewport
				{
					ViewId = item10.Id,
					Name = item10.Name,
					Width = item10.Width,
					Height = item10.Height,
					LocalX = num20,
					LocalY = (0.0 - (num21 - item10.Height)) / 2.0
				});
				num20 += item10.Width + double_6;
			}
			nGpIhfUF0an4XWDtUgD9.Width = num20 - double_6;
			nGpIhfUF0an4XWDtUgD9.Height = num21;
		}
		return nGpIhfUF0an4XWDtUgD9;
	}

	public bool OwbUYGuU24k(string string_11, string[] string_12)
	{
		string text = GcsUYQjw49v(string_11);
		foreach (string string_13 in string_12)
		{
			string value = GcsUYQjw49v(string_13);
			if (text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private HashSet<string> gInUYhQLXUW(Document document_1, ElementId elementId_0)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (document_1 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return hashSet;
		}
		if (!(document_1.GetElement(elementId_0) is View { IsTemplate: false, ViewType: not ViewType.DraftingView } view))
		{
			return hashSet;
		}
		try
		{
			foreach (Element item in new FilteredElementCollector(document_1, view.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements())
			{
				string text = item.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()?.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					hashSet.Add(text);
				}
			}
		}
		catch
		{
		}
		return hashSet;
	}

	private string nJBUYw78oRP(string string_11, string[] string_12, string[] string_13, string[] string_14)
	{
		if (!string.IsNullOrWhiteSpace(string_11))
		{
			string input = GcsUYQjw49v(string_11);
			foreach (string item in string_12.Concat(string_13).Concat(string_14).Concat(new string[23]
			{
				"CHI TIET MONG", "CHI TIẾT MÓNG", "MAT BANG MONG", "MẶT BẰNG MÓNG", "MAT CAT MONG", "MẶT CẮT MÓNG", "MONG", "MÓNG", "THEP", "THÉP",
				"BẢN VẼ", "BAN VE", "CHI TIET", "CHI TIẾT", "MAT BANG", "MẶT BẰNG", "MAT CAT", "MẶT CẮT", "MCC", "MCD",
				"MCN", "MC", "MB"
			}))
			{
				if (!string.IsNullOrWhiteSpace(item))
				{
					string str = GcsUYQjw49v(item);
					input = Regex.Replace(input, "\\b" + Regex.Escape(str) + "\\b", "", RegexOptions.IgnoreCase);
					input = Regex.Replace(input, Regex.Escape(str), "", RegexOptions.IgnoreCase);
				}
			}
			input = Regex.Replace(input, "\\s*\\(\\s*(đoạn|doan)\\s+\\d+([-/\\s]+\\d+)?\\s*\\)", "", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "\\b(đoạn|doan)\\s+\\d+([-/\\s]+\\d+)?", "", RegexOptions.IgnoreCase);
			input = input.Trim('_', ' ', '-', '(', ')');
			if (string.IsNullOrWhiteSpace(input))
			{
				input = GcsUYQjw49v(string_11).Trim();
			}
			return input;
		}
		return "";
	}

	private string GcsUYQjw49v(string string_11)
	{
		if (!string.IsNullOrEmpty(string_11))
		{
			string[] array = new string[134]
			{
				"á", "à", "ả", "ã", "ạ", "â", "ấ", "ầ", "ẩ", "ẫ",
				"ậ", "ă", "ắ", "ằ", "ẳ", "ẵ", "ặ", "đ", "é", "è",
				"ẻ", "ẽ", "ẹ", "ê", "ế", "ề", "ể", "ễ", "ệ", "í",
				"ì", "ỉ", "ĩ", "ị", "ó", "ò", "ỏ", "õ", "ọ", "ô",
				"ố", "ồ", "ổ", "ỗ", "ộ", "ơ", "ớ", "ờ", "ở", "ỡ",
				"ợ", "ú", "ù", "ủ", "ũ", "ụ", "ư", "ứ", "ừ", "ử",
				"ữ", "ự", "ý", "ỳ", "ỷ", "ỹ", "ỵ", "Á", "À", "Ả",
				"Ã", "Ạ", "Â", "Ấ", "Ầ", "Ẩ", "Ẫ", "Ậ", "Ă", "Ắ",
				"Ằ", "Ẳ", "Ẵ", "Ặ", "Đ", "É", "È", "E", "Ẽ", "Ẹ",
				"Ê", "Ế", "Ề", "Ể", "Ễ", "Ệ", "Í", "Ì", "Ỉ", "Ĩ",
				"Ị", "Ó", "Ò", "Ỏ", "Õ", "Q", "Ô", "Ố", "Ồ", "Ổ",
				"Ỗ", "Ộ", "Ơ", "Ớ", "Ờ", "Ở", "Ỡ", "Ợ", "Ú", "Ù",
				"Ủ", "Ũ", "Ụ", "Ư", "Ứ", "Ừ", "Ử", "Ữ", "Ự", "Ý",
				"À", "Ỷ", "Ỹ", "Ỵ"
			};
			string[] array2 = new string[134]
			{
				"a", "a", "a", "a", "a", "a", "a", "a", "a", "a",
				"a", "a", "a", "a", "a", "a", "a", "d", "e", "e",
				"e", "e", "e", "e", "e", "e", "e", "e", "e", "i",
				"i", "i", "i", "i", "o", "o", "o", "o", "o", "o",
				"o", "o", "o", "o", "o", "o", "o", "o", "o", "o",
				"o", "u", "u", "u", "u", "u", "u", "u", "u", "u",
				"u", "u", "y", "y", "y", "y", "y", "A", "A", "A",
				"A", "A", "A", "A", "A", "A", "A", "A", "A", "A",
				"A", "A", "A", "A", "D", "E", "E", "E", "E", "E",
				"E", "E", "E", "E", "E", "E", "I", "I", "I", "I",
				"I", "O", "O", "O", "O", "O", "O", "O", "O", "O",
				"O", "O", "O", "O", "O", "O", "O", "O", "U", "U",
				"U", "U", "U", "U", "U", "U", "U", "U", "U", "Y",
				"A", "Y", "Y", "Y"
			};
			for (int i = 0; i < array.Length; i++)
			{
				string_11 = string_11.Replace(array[i], array2[i]);
			}
			return string_11;
		}
		return "";
	}

	private double fHYUY6xykPN(View view_0)
	{
		double num = 1.0;
		if (view_0.CropBoxActive)
		{
			if (rr3UYXmFRAm(view_0, out var double_, out var double_2, out var _, out var _))
			{
				num = (double_2 - double_) / (double)view_0.Scale;
				try
				{
					Parameter parameter = ((Element)view_0).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
					if (parameter == null || parameter.AsInteger() != 1)
					{
						num += 0.049212598425196846;
					}
					else
					{
						ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
						if (cropRegionShapeManager != null)
						{
							num += cropRegionShapeManager.LeftAnnotationCropOffset + cropRegionShapeManager.RightAnnotationCropOffset;
						}
					}
				}
				catch
				{
					num += 0.049212598425196846;
				}
			}
		}
		else
		{
			try
			{
				BoundingBoxUV outline = view_0.Outline;
				if (outline != null)
				{
					num = outline.Max.U - outline.Min.U + 0.016404199475065617;
				}
			}
			catch
			{
			}
		}
		return num;
	}

	private double QH7UYr0mgj8(View view_0)
	{
		double result = 1.0;
		double num = 0.11482939632545931;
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
					result = outline.Max.V - outline.Min.V + 0.09842519685039369;
				}
			}
			catch
			{
			}
		}
		else if (rr3UYXmFRAm(view_0, out double_, out double_2, out double_3, out double_4))
		{
			result = (double_4 - double_3) / (double)view_0.Scale;
			try
			{
				Parameter parameter = ((Element)view_0).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
				if (parameter != null && parameter.AsInteger() == 1)
				{
					ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
					if (cropRegionShapeManager != null)
					{
						result += cropRegionShapeManager.TopAnnotationCropOffset + cropRegionShapeManager.BottomAnnotationCropOffset;
					}
				}
			}
			catch
			{
			}
			result += num;
		}
		return result;
	}

	private bool rr3UYXmFRAm(View view_0, out double double_5, out double double_6, out double double_7, out double double_8)
	{
		double_5 = 0.0;
		double_6 = 0.0;
		double_7 = 0.0;
		double_8 = 0.0;
		if (view_0 == null)
		{
			return false;
		}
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
							double_5 = num;
							double_6 = num2;
							double_7 = num3;
							double_8 = num4;
							return true;
						}
					}
				}
			}
			catch
			{
			}
			BoundingBoxXYZ cropBox = view_0.CropBox;
			if (cropBox == null)
			{
				return false;
			}
			double_5 = cropBox.Min.X;
			double_6 = cropBox.Max.X;
			double_7 = cropBox.Min.Y;
			double_8 = cropBox.Max.Y;
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private bool LJMUY0CxDqV(object object_1)
	{
		if (!string.IsNullOrWhiteSpace(SearchViewText))
		{
			if (object_1 is FoundationViewItem foundationViewItem)
			{
				return foundationViewItem.Name.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private bool oZGUY2bnyx8(object object_1)
	{
		if (!string.IsNullOrWhiteSpace(SearchSheetText))
		{
			if (object_1 is FoundationSheetItem foundationSheetItem2)
			{
				if (foundationSheetItem2.SheetNumber.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) < 0)
				{
					return foundationSheetItem2.SheetName.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) >= 0;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private bool AdlUYfbRXgC(object object_1)
	{
		if (!string.IsNullOrWhiteSpace(SearchViewText))
		{
			if (object_1 is FoundationViewGroup foundationViewGroup2)
			{
				if (foundationViewGroup2.CoreName.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				return foundationViewGroup2.Views.Any((FoundationViewAssignment foundationViewAssignment_0) => foundationViewAssignment_0.Name.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private bool ht1UYIV6DJa(FoundationViewAssignment foundationViewAssignment_0)
	{
		return foundationViewAssignment_0.Name.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	internal static bool tA5KUTw61pcICEX5JiXI()
	{
		return NkQfs1w6uCu8N7b7CyEt == null;
	}
}
