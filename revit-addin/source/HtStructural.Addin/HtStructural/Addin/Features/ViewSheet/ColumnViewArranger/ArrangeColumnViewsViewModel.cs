using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Data;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Services;
using HtStructural.Addin.Features.ViewSheet.ViewArranger;

namespace HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

using View = Autodesk.Revit.DB.View;

public class ArrangeColumnViewsViewModel : INotifyPropertyChanged
{
	public class xQ8jqkPcdGhNDQUoBwLA
	{
		[CompilerGenerated]
		private string gEGPcpyBj7O;

		[CompilerGenerated]
		private List<ColumnViewSizeInfo> qNmPctS6E8F = new List<ColumnViewSizeInfo>();

		[CompilerGenerated]
		private List<ColumnViewSizeInfo> FdMPczZXjux = new List<ColumnViewSizeInfo>();

		internal static object wAet7W0lzAymk1eZxltf;

		public string CoreName
		{
			[CompilerGenerated]
			get
			{
				return gEGPcpyBj7O;
			}
			[CompilerGenerated]
			set
			{
				gEGPcpyBj7O = value;
			}
		}

		public List<ColumnViewSizeInfo> McdViews
		{
			[CompilerGenerated]
			get
			{
				return qNmPctS6E8F;
			}
			[CompilerGenerated]
			set
			{
				qNmPctS6E8F = value;
			}
		}

		public List<ColumnViewSizeInfo> McnViews
		{
			[CompilerGenerated]
			get
			{
				return FdMPczZXjux;
			}
			[CompilerGenerated]
			set
			{
				FdMPczZXjux = value;
			}
		}

		public bool HasMcn => McnViews.Count > 0;

		internal static bool sd8EO00MV0xdqgswyOEK()
		{
			return wAet7W0lzAymk1eZxltf == null;
		}
	}

	private readonly Document RspUzr7DMJM;

	private List<View> px6UzXeDB4X = new List<View>();

	private bool belUz0Reebm;

	[CompilerGenerated]
	private readonly Dictionary<ElementId, ColumnViewSizeInfo> vkcUz28Z8PH = new Dictionary<ElementId, ColumnViewSizeInfo>();

	[CompilerGenerated]
	private readonly Dictionary<string, List<ColumnViewSizeInfo>> eZXUzfJGd7x = new Dictionary<string, List<ColumnViewSizeInfo>>(StringComparer.OrdinalIgnoreCase);

	private List<ColumnViewSizeInfo> EHwUzI6vTMk = new List<ColumnViewSizeInfo>();

	[CompilerGenerated]
	private readonly ObservableCollection<ColumnVirtualSheet> JgRUzyS5xEu = new ObservableCollection<ColumnVirtualSheet>();

	private ColumnVirtualSheet aDfUzSDvWGS;

	[CompilerGenerated]
	private Action GyZUzWp0t2r;

	[CompilerGenerated]
	private ObservableCollection<ColumnViewItem> PCvUz8gwPiZ = new ObservableCollection<ColumnViewItem>();

	[CompilerGenerated]
	private ObservableCollection<ColumnSheetItem> WnpUz5bGHMS = new ObservableCollection<ColumnSheetItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<ColumnViewGroup> VrXUzuUUinO = new ObservableCollection<ColumnViewGroup>();

	[CompilerGenerated]
	private readonly ObservableCollection<ColumnMcnViewItem> qvsUz17Ru4P = new ObservableCollection<ColumnMcnViewItem>();

	private string u6iUz7J8WDg;

	[CompilerGenerated]
	private ICollectionView oxXUzOBXwmR;

	[CompilerGenerated]
	private ICollectionView XuiUzqYfTAI;

	[CompilerGenerated]
	private ICollectionView fsZUzgBPjQI;

	private string AMOUzaIjGq5 = string.Empty;

	private string v8uUzKCyhtM = string.Empty;

	private bool AeSUzEyAQDG = true;

	private bool nK4Uz4gx246 = true;

	private string hSrUzo6yy5E = "MCN";

	private string igQUzk7v09U = "CHI TIẾT CỘT {Column}\nCHI TIET COT {Column}\nMCC {Column}\nMCD {Column}";

	private string KrFUzA6l3UF = "{Column} MCN {Level}\nMCN {Column} {Level}\n{Column}_MC_{Level}\n{Column} MC {Level}";

	[CompilerGenerated]
	private XYZ HXUUzFth6Ij;

	[CompilerGenerated]
	private XYZ bFdUzYVunpY;

	private double X7mUzdEgrrA = 400.0;

	private double G2qUzpx3KxD = -100.0;

	private bool aZUUztExuiN;

	private string kEYUzzPrjE8 = "{OriginalName} ĐOẠN {Index}-{Total}";

	[CompilerGenerated]
	private ObservableCollection<FamilySymbol> ncKLVVKsBIy;

	private FamilySymbol bXbLVniDJLq;

	private bool E1RLVsye2gX;

	private bool Qf6LVHnWKdX;

	private ObservableCollection<ColumnViewArrangerTitleBlockOption> Hh3LVUIiuwK = new ObservableCollection<ColumnViewArrangerTitleBlockOption>();

	private ColumnViewArrangerTitleBlockOption WorLVLa720k;

	private bool OrRLVCPwsK2;

	private string u1kLViIpdqr = "Chưa chọn vùng bố trí";

	private double jBaLVeyCjE8 = 15.0;

	private double eJBLVl9du5h = 15.0;

	private double AXSLVMxGNpk = 10.0;

	private double hAaLV9kN6h9 = 15.0;

	private double qvCLVxU2qk9 = 10.0;

	private double pT2LVm1GJ3N = 15.0;

	private double EebLVjjBJ2F = 5.0;

	private int rcmLVNWIb2J = 1;

	private ObservableCollection<ColumnArrangerTypeItem> HrNLVcBb5cX = new ObservableCollection<ColumnArrangerTypeItem>();

	private ColumnArrangerTypeItem thLLVTEnQK6;

	private ColumnArrangerTypeItem rjHLV3mLTuH;

	private static object wN8qU2wryPWVTMDWexJf;

	public Dictionary<ElementId, ColumnViewSizeInfo> ViewSizeCache
	{
		[CompilerGenerated]
		get
		{
			return vkcUz28Z8PH;
		}
	}

	public Dictionary<string, List<ColumnViewSizeInfo>> ColumnToMcnViewsMap
	{
		[CompilerGenerated]
		get
		{
			return eZXUzfJGd7x;
		}
	}

	public ObservableCollection<ColumnVirtualSheet> VirtualSheets
	{
		[CompilerGenerated]
		get
		{
			return JgRUzyS5xEu;
		}
	}

	public ColumnVirtualSheet SelectedVirtualSheet
	{
		get
		{
			return aDfUzSDvWGS;
		}
		set
		{
			aDfUzSDvWGS = value;
			U62UtkqL5UC("SelectedVirtualSheet");
		}
	}

	public ObservableCollection<ColumnViewItem> Views
	{
		[CompilerGenerated]
		get
		{
			return PCvUz8gwPiZ;
		}
		[CompilerGenerated]
		set
		{
			PCvUz8gwPiZ = value;
		}
	}

	public ObservableCollection<ColumnSheetItem> Sheets
	{
		[CompilerGenerated]
		get
		{
			return WnpUz5bGHMS;
		}
		[CompilerGenerated]
		set
		{
			WnpUz5bGHMS = value;
		}
	}

	public ObservableCollection<ColumnViewGroup> ColumnGroups
	{
		[CompilerGenerated]
		get
		{
			return VrXUzuUUinO;
		}
	}

	public ObservableCollection<ColumnMcnViewItem> UnassignedMcns
	{
		[CompilerGenerated]
		get
		{
			return qvsUz17Ru4P;
		}
	}

	public string GroupingStatus
	{
		get
		{
			return u6iUz7J8WDg;
		}
		set
		{
			u6iUz7J8WDg = value;
			U62UtkqL5UC("GroupingStatus");
		}
	}

	public ICollectionView FilteredViews
	{
		[CompilerGenerated]
		get
		{
			return oxXUzOBXwmR;
		}
		[CompilerGenerated]
		set
		{
			oxXUzOBXwmR = value;
		}
	}

	public ICollectionView FilteredSheets
	{
		[CompilerGenerated]
		get
		{
			return XuiUzqYfTAI;
		}
		[CompilerGenerated]
		set
		{
			XuiUzqYfTAI = value;
		}
	}

	public ICollectionView FilteredColumnGroups
	{
		[CompilerGenerated]
		get
		{
			return fsZUzgBPjQI;
		}
		[CompilerGenerated]
		set
		{
			fsZUzgBPjQI = value;
		}
	}

	public string SearchViewText
	{
		get
		{
			return AMOUzaIjGq5;
		}
		set
		{
			AMOUzaIjGq5 = value;
			U62UtkqL5UC("SearchViewText");
			ICollectionView filteredViews = FilteredViews;
			if (filteredViews != null)
			{
				filteredViews.Refresh();
			}
			ICollectionView filteredColumnGroups = FilteredColumnGroups;
			if (filteredColumnGroups != null)
			{
				filteredColumnGroups.Refresh();
			}
		}
	}

	public string SearchSheetText
	{
		get
		{
			return v8uUzKCyhtM;
		}
		set
		{
			v8uUzKCyhtM = value;
			U62UtkqL5UC("SearchSheetText");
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
			return AeSUzEyAQDG;
		}
		set
		{
			if (AeSUzEyAQDG != value)
			{
				AeSUzEyAQDG = value;
				U62UtkqL5UC("IsOptionA");
				U62UtkqL5UC("IsOptionB");
				OEkUz9sePUH();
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
			return nK4Uz4gx246;
		}
		set
		{
			nK4Uz4gx246 = value;
			U62UtkqL5UC("AutoSplitExceedingViews");
			OEkUz9sePUH();
		}
	}

	public string McnPrefix
	{
		get
		{
			return hSrUzo6yy5E;
		}
		set
		{
			hSrUzo6yy5E = value;
			U62UtkqL5UC("McnPrefix");
			xVgUzUk0EMl();
			OEkUz9sePUH();
		}
	}

	public string McdNamePatterns
	{
		get
		{
			return igQUzk7v09U;
		}
		set
		{
			igQUzk7v09U = (string.IsNullOrWhiteSpace(value) ? "CHI TIẾT CỘT {Column}\nCHI TIET COT {Column}\nMCC {Column}\nMCD {Column}" : value);
			U62UtkqL5UC("McdNamePatterns");
		}
	}

	public string McnNamePatterns
	{
		get
		{
			return KrFUzA6l3UF;
		}
		set
		{
			KrFUzA6l3UF = ((!string.IsNullOrWhiteSpace(value)) ? value : "{Column} MCN {Level}\nMCN {Column} {Level}\n{Column}_MC_{Level}\n{Column} MC {Level}");
			U62UtkqL5UC("McnNamePatterns");
		}
	}

	public XYZ Pick1
	{
		[CompilerGenerated]
		get
		{
			return HXUUzFth6Ij;
		}
		[CompilerGenerated]
		set
		{
			HXUUzFth6Ij = value;
		}
	}

	public XYZ Pick2
	{
		[CompilerGenerated]
		get
		{
			return bFdUzYVunpY;
		}
		[CompilerGenerated]
		set
		{
			bFdUzYVunpY = value;
		}
	}

	public double SplitOffset
	{
		get
		{
			return X7mUzdEgrrA;
		}
		set
		{
			X7mUzdEgrrA = value;
			U62UtkqL5UC("SplitOffset");
		}
	}

	public double BreakLineExtension
	{
		get
		{
			return G2qUzpx3KxD;
		}
		set
		{
			G2qUzpx3KxD = value;
			U62UtkqL5UC("BreakLineExtension");
		}
	}

	public bool UseMarkNaming
	{
		get
		{
			return aZUUztExuiN;
		}
		set
		{
			aZUUztExuiN = value;
			U62UtkqL5UC("UseMarkNaming");
			lEoUtKWZpae();
		}
	}

	public string NamingFormat
	{
		get
		{
			return kEYUzzPrjE8;
		}
		set
		{
			kEYUzzPrjE8 = value;
			U62UtkqL5UC("NamingFormat");
		}
	}

	public ObservableCollection<FamilySymbol> BreakLineFamilies
	{
		[CompilerGenerated]
		get
		{
			return ncKLVVKsBIy;
		}
		[CompilerGenerated]
		set
		{
			ncKLVVKsBIy = value;
		}
	}

	public FamilySymbol SelectedBreakLine
	{
		get
		{
			return bXbLVniDJLq;
		}
		set
		{
			bXbLVniDJLq = value;
			U62UtkqL5UC("SelectedBreakLine");
		}
	}

	public bool HasPickedRegion
	{
		get
		{
			return E1RLVsye2gX;
		}
		set
		{
			E1RLVsye2gX = value;
			if (value)
			{
				Qf6LVHnWKdX = true;
			}
			U62UtkqL5UC("HasPickedRegion");
			U62UtkqL5UC("HasLayoutRegion");
			OEkUz9sePUH();
		}
	}

	public bool HasLayoutRegion
	{
		get
		{
			if (Qf6LVHnWKdX)
			{
				return true;
			}
			return E1RLVsye2gX;
		}
		private set
		{
			if (Qf6LVHnWKdX != value)
			{
				Qf6LVHnWKdX = value;
				U62UtkqL5UC("HasLayoutRegion");
			}
		}
	}

	public ObservableCollection<ColumnViewArrangerTitleBlockOption> TitleBlocks
	{
		get
		{
			return Hh3LVUIiuwK;
		}
		set
		{
			Hh3LVUIiuwK = value;
			U62UtkqL5UC("TitleBlocks");
		}
	}

	public ColumnViewArrangerTitleBlockOption SelectedTitleBlock
	{
		get
		{
			return WorLVLa720k;
		}
		set
		{
			if (WorLVLa720k != value)
			{
				WorLVLa720k = value;
				U62UtkqL5UC("SelectedTitleBlock");
				if (!OrRLVCPwsK2 && WorLVLa720k != null)
				{
					E1RLVsye2gX = false;
					U62UtkqL5UC("HasPickedRegion");
					OEkUz9sePUH();
				}
			}
		}
	}

	public string PickStatus
	{
		get
		{
			return u1kLViIpdqr;
		}
		set
		{
			u1kLViIpdqr = value;
			U62UtkqL5UC("PickStatus");
		}
	}

	public double McdVerticalSpacing
	{
		get
		{
			return jBaLVeyCjE8;
		}
		set
		{
			jBaLVeyCjE8 = value;
			U62UtkqL5UC("McdVerticalSpacing");
			OEkUz9sePUH();
		}
	}

	public double McdHorizontalSpacing
	{
		get
		{
			return eJBLVl9du5h;
		}
		set
		{
			eJBLVl9du5h = value;
			U62UtkqL5UC("McdHorizontalSpacing");
			OEkUz9sePUH();
		}
	}

	public double McnHorizontalSpacing
	{
		get
		{
			return AXSLVMxGNpk;
		}
		set
		{
			AXSLVMxGNpk = value;
			U62UtkqL5UC("McnHorizontalSpacing");
			OEkUz9sePUH();
		}
	}

	public double McnToMcdHorizontalSpacing
	{
		get
		{
			return hAaLV9kN6h9;
		}
		set
		{
			hAaLV9kN6h9 = value;
			U62UtkqL5UC("McnToMcdHorizontalSpacing");
			OEkUz9sePUH();
		}
	}

	public double McnToMcdVerticalSpacing
	{
		get
		{
			return qvCLVxU2qk9;
		}
		set
		{
			qvCLVxU2qk9 = value;
			U62UtkqL5UC("McnToMcdVerticalSpacing");
			OEkUz9sePUH();
		}
	}

	public double LabelOffsetX
	{
		get
		{
			return pT2LVm1GJ3N;
		}
		set
		{
			pT2LVm1GJ3N = value;
			U62UtkqL5UC("LabelOffsetX");
		}
	}

	public double LabelOffsetY
	{
		get
		{
			return EebLVjjBJ2F;
		}
		set
		{
			EebLVjjBJ2F = value;
			U62UtkqL5UC("LabelOffsetY");
		}
	}

	public int LabelAlign
	{
		get
		{
			return rcmLVNWIb2J;
		}
		set
		{
			rcmLVNWIb2J = value;
			U62UtkqL5UC("LabelAlign");
			U62UtkqL5UC("IsLabelLeft");
			U62UtkqL5UC("IsLabelCenter");
			U62UtkqL5UC("IsLabelRight");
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

	public ObservableCollection<ColumnArrangerTypeItem> ViewportTypes
	{
		get
		{
			return HrNLVcBb5cX;
		}
		set
		{
			HrNLVcBb5cX = value;
			U62UtkqL5UC("ViewportTypes");
		}
	}

	public ColumnArrangerTypeItem SelectedMcdViewportType
	{
		get
		{
			return thLLVTEnQK6;
		}
		set
		{
			thLLVTEnQK6 = value;
			U62UtkqL5UC("SelectedMcdViewportType");
		}
	}

	public ColumnArrangerTypeItem SelectedMcnViewportType
	{
		get
		{
			return rjHLV3mLTuH;
		}
		set
		{
			rjHLV3mLTuH = value;
			U62UtkqL5UC("SelectedMcnViewportType");
		}
	}

	public event Action LayoutUpdated
	{
		[CompilerGenerated]
		add
		{
			Action action = GyZUzWp0t2r;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref GyZUzWp0t2r, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = GyZUzWp0t2r;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref GyZUzWp0t2r, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void lEoUtKWZpae()
	{
		if (UseMarkNaming)
		{
			NamingFormat = "CHI TIẾT CỘT {Mark} - ĐOẠN {Index}-{Total}";
		}
		else
		{
			NamingFormat = "{OriginalName} Đoạn {Index}-{Total}";
		}
	}

	public void QTNUtE0EqF9()
	{
		E1RLVsye2gX = false;
		U62UtkqL5UC("HasPickedRegion");
		OEkUz9sePUH();
	}

	private void hHoUt4ajeyC()
	{
		if (TitleBlocks == null || TitleBlocks.Count == 0)
		{
			return;
		}
		ViewSheet viewSheet = null;
		ColumnSheetItem columnSheetItem = w4YUzseXgUy().FirstOrDefault();
		if (columnSheetItem != null)
		{
			viewSheet = RspUzr7DMJM.GetElement(columnSheetItem.Id) as ViewSheet;
		}
		else if (RspUzr7DMJM.ActiveView is ViewSheet viewSheet2)
		{
			viewSheet = viewSheet2;
		}
		if (viewSheet == null)
		{
			return;
		}
		FamilyInstance xdXPTn8CkDq = new FilteredElementCollector(RspUzr7DMJM, viewSheet.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
			.FirstOrDefault();
		if (xdXPTn8CkDq?.Symbol != null)
		{
			ColumnViewArrangerTitleBlockOption columnViewArrangerTitleBlockOption = TitleBlocks.FirstOrDefault((ColumnViewArrangerTitleBlockOption x) => x.Id == xdXPTn8CkDq.Symbol.Id);
			if (columnViewArrangerTitleBlockOption != null && WorLVLa720k != columnViewArrangerTitleBlockOption)
			{
				OrRLVCPwsK2 = true;
				SelectedTitleBlock = columnViewArrangerTitleBlockOption;
				OrRLVCPwsK2 = false;
			}
		}
	}

	private bool Ya1Uto8WYZY(out double double_9, out double double_10)
	{
		if (HasPickedRegion && Pick1 != null && Pick2 != null)
		{
			double_9 = Math.Abs(Pick1.X - Pick2.X);
			double_10 = Math.Abs(Pick1.Y - Pick2.Y);
			if (double_9 > 0.1 && double_10 > 0.1)
			{
				HasLayoutRegion = true;
				return true;
			}
		}
		ViewSheet viewSheet = null;
		ColumnSheetItem columnSheetItem = w4YUzseXgUy().FirstOrDefault();
		if (columnSheetItem == null)
		{
			if (RspUzr7DMJM.ActiveView is ViewSheet viewSheet2)
			{
				viewSheet = viewSheet2;
			}
		}
		else
		{
			viewSheet = RspUzr7DMJM.GetElement(columnSheetItem.Id) as ViewSheet;
		}
		if (viewSheet != null)
		{
			FamilyInstance familyInstance = new FilteredElementCollector(RspUzr7DMJM, viewSheet.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
				.FirstOrDefault();
			if (familyInstance != null)
			{
				BoundingBoxXYZ boundingBoxXYZ = ArrangeBeamViewsViewModel.cqnLHBWhQ5K(familyInstance);
				if (boundingBoxXYZ != null)
				{
					double num = Math.Abs(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X);
					double num2 = Math.Abs(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y);
					if (num > 0.1 && num2 > 0.1)
					{
						Pick1 = new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, 0.0);
						Pick2 = new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, 0.0);
						double_9 = num;
						double_10 = num2;
						HasLayoutRegion = true;
						int value = (int)Math.Round(num * 304.8);
						int value2 = (int)Math.Round(num2 * 304.8);
						PickStatus = $"Vùng khung tên ({viewSheet.SheetNumber}): {value}x{value2} mm";
						return true;
					}
				}
			}
		}
		if (SelectedTitleBlock?.Symbol != null)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = ArrangeBeamViewsViewModel.bR4LHv9bhhJ(RspUzr7DMJM, SelectedTitleBlock.Symbol);
			if (boundingBoxXYZ2 != null)
			{
				double num3 = Math.Abs(boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X);
				double num4 = Math.Abs(boundingBoxXYZ2.Max.Y - boundingBoxXYZ2.Min.Y);
				if (num3 > 0.1 && num4 > 0.1)
				{
					Pick1 = new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, 0.0);
					Pick2 = new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, 0.0);
					double_9 = num3;
					double_10 = num4;
					HasLayoutRegion = true;
					int value3 = (int)Math.Round(num3 * 304.8);
					int value4 = (int)Math.Round(num4 * 304.8);
					PickStatus = $"Vùng khung tên ({SelectedTitleBlock.DisplayName}): {value3}x{value4} mm";
					return true;
				}
			}
		}
		double_9 = 2.7591863517060364;
		double_10 = 1.9488188976377951;
		HasLayoutRegion = false;
		return false;
	}

	protected void U62UtkqL5UC([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public ArrangeColumnViewsViewModel(UIApplication uiapplication_0)
	{
		RspUzr7DMJM = uiapplication_0.ActiveUIDocument.Document;
		ArrangeColumnViewsSettings TWSPTCsG61J = ArrangeColumnViewsSettingsStorage.PE8sCQvcIX7();
		igQUzk7v09U = ((!string.IsNullOrWhiteSpace(TWSPTCsG61J.McdNamePatterns)) ? TWSPTCsG61J.McdNamePatterns : "CHI TIẾT CỘT {Column}\nCHI TIET COT {Column}\nMCC {Column}\nMCD {Column}");
		KrFUzA6l3UF = ((!string.IsNullOrWhiteSpace(TWSPTCsG61J.McnNamePatterns)) ? TWSPTCsG61J.McnNamePatterns : "{Column} MCN {Level}\nMCN {Column} {Level}\n{Column}_MC_{Level}\n{Column} MC {Level}");
		Q5aUtF9Zmeh();
		List<FamilySymbol> list = (from FamilySymbol x in new FilteredElementCollector(RspUzr7DMJM).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
			where x.Name.Contains("Break") || x.FamilyName.Contains("Break") || x.Name.Contains("Net ngat") || x.Name.Contains("nét ngắt")
			select x).ToList();
		BreakLineFamilies = new ObservableCollection<FamilySymbol>(list);
		if (BreakLineFamilies.Any())
		{
			SelectedBreakLine = BreakLineFamilies.First();
		}
		List<ColumnArrangerTypeItem> list2 = (from ElementType x in new FilteredElementCollector(RspUzr7DMJM).OfClass(typeof(ElementType))
			where ((Element)x).get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString() == "Viewport"
			orderby x.Name
			select new ColumnArrangerTypeItem(x)).ToList();
		ViewportTypes = new ObservableCollection<ColumnArrangerTypeItem>(list2);
		if (ViewportTypes.Any())
		{
			SelectedMcdViewportType = ViewportTypes.FirstOrDefault();
			SelectedMcnViewportType = ViewportTypes.FirstOrDefault();
		}
		List<ColumnViewArrangerTitleBlockOption> list3 = (from FamilySymbol x in new FilteredElementCollector(RspUzr7DMJM).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_TitleBlocks)
			select new ColumnViewArrangerTitleBlockOption(x) into x
			orderby x.DisplayName
			select x).ToList();
		TitleBlocks = new ObservableCollection<ColumnViewArrangerTitleBlockOption>(list3);
		if (TitleBlocks.Any())
		{
			OrRLVCPwsK2 = true;
			SelectedTitleBlock = TitleBlocks.FirstOrDefault();
			OrRLVCPwsK2 = false;
		}
		kppUtYHZ8na();
		FilteredSheets = CollectionViewSource.GetDefaultView(Sheets);
		FilteredSheets.Filter = (object object_1) =>
		{
			if (string.IsNullOrWhiteSpace(SearchSheetText))
			{
				return true;
			}
			if (!(object_1 is ColumnSheetItem columnSheetItem))
			{
				return false;
			}
			return columnSheetItem.SheetNumber.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) >= 0 || columnSheetItem.SheetName.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) >= 0;
		};
		try
		{
			View gXFPTeUlS8E = RspUzr7DMJM.ActiveView;
			if (gXFPTeUlS8E != null && (gXFPTeUlS8E.ViewType == ViewType.Section || gXFPTeUlS8E.ViewType == ViewType.Detail))
			{
				ColumnViewItem kqOs6UpS9hA30Mx8u6l = Views.FirstOrDefault((ColumnViewItem s) => s.Id == gXFPTeUlS8E.Id);
				if (kqOs6UpS9hA30Mx8u6l != null)
				{
					kqOs6UpS9hA30Mx8u6l.IsSelected = true;
				}
			}
		}
		catch
		{
		}
		AutoSplitExceedingViews = TWSPTCsG61J.AutoSplitExceedingViews;
		McnPrefix = TWSPTCsG61J.McnPrefix;
		IsOptionA = TWSPTCsG61J.IsOptionA;
		SplitOffset = TWSPTCsG61J.SplitOffset;
		BreakLineExtension = TWSPTCsG61J.BreakLineExtension;
		UseMarkNaming = TWSPTCsG61J.UseMarkNaming;
		NamingFormat = TWSPTCsG61J.NamingFormat;
		McdVerticalSpacing = TWSPTCsG61J.McdVerticalSpacing;
		McdHorizontalSpacing = TWSPTCsG61J.McdHorizontalSpacing;
		McnHorizontalSpacing = TWSPTCsG61J.McnHorizontalSpacing;
		McnToMcdHorizontalSpacing = TWSPTCsG61J.McnToMcdHorizontalSpacing;
		McnToMcdVerticalSpacing = TWSPTCsG61J.McnToMcdVerticalSpacing;
		LabelOffsetX = TWSPTCsG61J.LabelOffsetX;
		LabelOffsetY = TWSPTCsG61J.LabelOffsetY;
		LabelAlign = TWSPTCsG61J.LabelAlign;
		if (!string.IsNullOrEmpty(TWSPTCsG61J.SelectedBreakLineFamilyName) && BreakLineFamilies != null)
		{
			FamilySymbol familySymbol = BreakLineFamilies.FirstOrDefault((FamilySymbol x) => x.Name == TWSPTCsG61J.SelectedBreakLineFamilyName);
			if (familySymbol != null)
			{
				SelectedBreakLine = familySymbol;
			}
		}
		if (!string.IsNullOrEmpty(TWSPTCsG61J.SelectedMcdViewportTypeName) && ViewportTypes != null)
		{
			ColumnArrangerTypeItem columnArrangerTypeItem2 = ViewportTypes.FirstOrDefault((ColumnArrangerTypeItem x) => x.Name == TWSPTCsG61J.SelectedMcdViewportTypeName);
			if (columnArrangerTypeItem2 != null)
			{
				SelectedMcdViewportType = columnArrangerTypeItem2;
			}
		}
		if (!string.IsNullOrEmpty(TWSPTCsG61J.SelectedMcnViewportTypeName) && ViewportTypes != null)
		{
			ColumnArrangerTypeItem columnArrangerTypeItem3 = ViewportTypes.FirstOrDefault((ColumnArrangerTypeItem x) => x.Name == TWSPTCsG61J.SelectedMcnViewportTypeName);
			if (columnArrangerTypeItem3 != null)
			{
				SelectedMcnViewportType = columnArrangerTypeItem3;
			}
		}
		if (!string.IsNullOrEmpty(TWSPTCsG61J.SelectedTitleBlockName) && TitleBlocks != null)
		{
			ColumnViewArrangerTitleBlockOption columnViewArrangerTitleBlockOption = TitleBlocks.FirstOrDefault((ColumnViewArrangerTitleBlockOption x) => x.DisplayName == TWSPTCsG61J.SelectedTitleBlockName || x.Symbol?.Name == TWSPTCsG61J.SelectedTitleBlockName);
			if (columnViewArrangerTitleBlockOption != null)
			{
				OrRLVCPwsK2 = true;
				SelectedTitleBlock = columnViewArrangerTitleBlockOption;
				OrRLVCPwsK2 = false;
			}
		}
		hHoUt4ajeyC();
		OEkUz9sePUH();
	}

	public void iPdUtAZpV63()
	{
		ArrangeColumnViewsSettings arrangeColumnViewsSettings = new ArrangeColumnViewsSettings
		{
			AutoSplitExceedingViews = AutoSplitExceedingViews,
			McnPrefix = McnPrefix,
			McdNamePatterns = McdNamePatterns,
			McnNamePatterns = McnNamePatterns,
			IsOptionA = IsOptionA,
			SplitOffset = SplitOffset,
			BreakLineExtension = BreakLineExtension,
			UseMarkNaming = UseMarkNaming,
			NamingFormat = NamingFormat,
			McdVerticalSpacing = McdVerticalSpacing,
			McdHorizontalSpacing = McdHorizontalSpacing,
			McnHorizontalSpacing = McnHorizontalSpacing,
			McnToMcdHorizontalSpacing = McnToMcdHorizontalSpacing,
			McnToMcdVerticalSpacing = McnToMcdVerticalSpacing,
			LabelOffsetX = LabelOffsetX,
			LabelOffsetY = LabelOffsetY,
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
				goto IL_00e3;
			}
		}
		obj = "";
		goto IL_00e3;
		IL_00fa:
		object obj2;
		arrangeColumnViewsSettings.SelectedMcdViewportTypeName = (string)obj2;
		ColumnArrangerTypeItem selectedMcnViewportType = SelectedMcnViewportType;
		object obj3;
		if (selectedMcnViewportType == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = selectedMcnViewportType.Name;
			if (obj3 != null)
			{
				goto IL_0111;
			}
		}
		obj3 = "";
		goto IL_0111;
		IL_0152:
		object obj4;
		arrangeColumnViewsSettings.SelectedTitleBlockName = (string)obj4;
		ArrangeColumnViewsSettingsStorage.sI1sCw0ZpLJ(arrangeColumnViewsSettings);
		return;
		IL_0111:
		arrangeColumnViewsSettings.SelectedMcnViewportTypeName = (string)obj3;
		ColumnViewArrangerTitleBlockOption selectedTitleBlock = SelectedTitleBlock;
		if (selectedTitleBlock != null)
		{
			obj4 = selectedTitleBlock.DisplayName;
			if (obj4 != null)
			{
				goto IL_0152;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "";
		goto IL_0152;
		IL_00e3:
		arrangeColumnViewsSettings.SelectedBreakLineFamilyName = (string)obj;
		ColumnArrangerTypeItem selectedMcdViewportType = SelectedMcdViewportType;
		if (selectedMcdViewportType == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedMcdViewportType.Name;
			if (obj2 != null)
			{
				goto IL_00fa;
			}
		}
		obj2 = "";
		goto IL_00fa;
	}

	private void Q5aUtF9Zmeh()
	{
		px6UzXeDB4X = (from View v in new FilteredElementCollector(RspUzr7DMJM).OfClass(typeof(View))
			where v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail || v.ViewType == ViewType.DraftingView
			where !v.IsTemplate
			select v).ToList();
		rrqUtpNx9ZM();
		foreach (ViewSheet item in (from ViewSheet s in new FilteredElementCollector(RspUzr7DMJM).OfClass(typeof(ViewSheet))
			orderby s.SheetNumber
			select s).ToList())
		{
			ColumnSheetItem columnSheetItem = new ColumnSheetItem(item);
			columnSheetItem.PropertyChanged += m7TUzVoPEfa;
			Sheets.Add(columnSheetItem);
		}
	}

	private void kppUtYHZ8na()
	{
		FilteredViews = CollectionViewSource.GetDefaultView(Views);
		FilteredViews.Filter = (object object_1) =>
		{
			if (string.IsNullOrWhiteSpace(SearchViewText))
			{
				return true;
			}
			return object_1 is ColumnViewItem kqOs6UpS9hA30Mx8u6l && kqOs6UpS9hA30Mx8u6l.Name.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0;
		};
		U62UtkqL5UC("FilteredViews");
	}

	private void CqRUtd7mwe9()
	{
		FilteredColumnGroups = CollectionViewSource.GetDefaultView(ColumnGroups);
		FilteredColumnGroups.Filter = (object object_1) =>
		{
			if (string.IsNullOrWhiteSpace(SearchViewText))
			{
				return true;
			}
			if (!(object_1 is ColumnViewGroup columnViewGroup))
			{
				return false;
			}
			return columnViewGroup.CoreName.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0 || columnViewGroup.DisplayName.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0 || columnViewGroup.McnViews.Any((ColumnMcnViewItem do2qmEUp7ruN8PokBVQ7_0) => do2qmEUp7ruN8PokBVQ7_0.Name.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0);
		};
		U62UtkqL5UC("FilteredColumnGroups");
	}

	private void rrqUtpNx9ZM()
	{
		if (px6UzXeDB4X == null)
		{
			px6UzXeDB4X = new List<View>();
		}
		belUz0Reebm = true;
		HashSet<ElementId> hashSet = new HashSet<ElementId>(from x in Views
			where x.IsSelected
			select x.Id);
		HashSet<ElementId> XKpPTxMuEqX = new HashSet<ElementId>();
		if (RspUzr7DMJM.ActiveView is ViewSheet viewSheet)
		{
			foreach (ElementId allPlacedView in viewSheet.GetAllPlacedViews())
			{
				XKpPTxMuEqX.Add(allPlacedView);
			}
		}
		List<View> list = px6UzXeDB4X.Where((View v) => ViewNamePatternParser.TrbUprvWbQa(v.Name, McdNamePatterns, out var _)).ToList();
		List<View> list2 = list.Where((View v) => XKpPTxMuEqX.Contains(v.Id)).ToList();
		List<View> list3 = ((list2.Count <= 0) ? list : list2);
		foreach (ColumnViewItem view in Views)
		{
			view.PropertyChanged -= pTfUtzoFZWe;
		}
		Views = new ObservableCollection<ColumnViewItem>();
		foreach (View item in list3.OrderBy((View v) => v.Name, new ColumnViewArrangerService.x4WmbRPcO9qh1B7hNYxj()))
		{
			ColumnViewItem kqOs6UpS9hA30Mx8u6l = new ColumnViewItem(item);
			kqOs6UpS9hA30Mx8u6l.PropertyChanged += pTfUtzoFZWe;
			kqOs6UpS9hA30Mx8u6l.IsSelected = list2.Count > 0 || hashSet.Contains(item.Id);
			Views.Add(kqOs6UpS9hA30Mx8u6l);
		}
		kppUtYHZ8na();
		FR6UzHnH37A(list3);
		belUz0Reebm = false;
		OEkUz9sePUH();
	}

	public void N6hUttvXSJA()
	{
		px6UzXeDB4X = (from View v in new FilteredElementCollector(RspUzr7DMJM).OfClass(typeof(View))
			where v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail || v.ViewType == ViewType.DraftingView
			where !v.IsTemplate
			select v).ToList();
		rrqUtpNx9ZM();
	}

	private void pTfUtzoFZWe(object sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "IsSelected") || belUz0Reebm)
		{
			return;
		}
		foreach (ColumnViewGroup columnGroup in ColumnGroups)
		{
			columnGroup.q7CUpoyZrIJ();
		}
		OEkUz9sePUH();
	}

	private void m7TUzVoPEfa(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			hHoUt4ajeyC();
			OEkUz9sePUH();
		}
	}

	public IEnumerable<ColumnViewItem> T3MUzn3KC3K()
	{
		return Views.Where((ColumnViewItem s) => s.IsSelected);
	}

	public IEnumerable<ColumnSheetItem> w4YUzseXgUy()
	{
		return Sheets.Where((ColumnSheetItem s) => s.IsSelected);
	}

	private void FR6UzHnH37A(List<View> list_2)
	{
		ViewSizeCache.Clear();
		ColumnToMcnViewsMap.Clear();
		EHwUzI6vTMk.Clear();
		HashSet<ElementId> lYyPTc92LhS = new HashSet<ElementId>(list_2.Select((View v) => v.Id));
		foreach (View item in (from v in px6UzXeDB4X
			where ViewNamePatternParser.TrbUprvWbQa(v.Name, McnNamePatterns, out var _)
			where !lYyPTc92LhS.Contains(v.Id)
			select v).ToList())
		{
			try
			{
				ColumnViewSizeInfo columnViewSizeInfo2 = new ColumnViewSizeInfo
				{
					Id = item.Id,
					Name = item.Name,
					Width = wc9UzmP0OXc(item),
					Height = dg9Uzjdd5Zy(item),
					IsMcn = true,
					Elevation = I8cUzxkZdC5(item),
					ColumnMarks = LXgUzNMJgBD(RspUzr7DMJM, item.Id)
				};
				EHwUzI6vTMk.Add(columnViewSizeInfo2);
				ViewSizeCache[item.Id] = columnViewSizeInfo2;
			}
			catch
			{
			}
		}
		List<ColumnViewSizeInfo> list = new List<ColumnViewSizeInfo>();
		foreach (View item2 in list_2)
		{
			try
			{
				ColumnViewSizeInfo columnViewSizeInfo3 = new ColumnViewSizeInfo
				{
					Id = item2.Id,
					Name = item2.Name,
					Width = wc9UzmP0OXc(item2),
					Height = dg9Uzjdd5Zy(item2),
					IsMcn = false,
					Elevation = I8cUzxkZdC5(item2),
					ColumnMarks = LXgUzNMJgBD(RspUzr7DMJM, item2.Id)
				};
				ViewSizeCache[item2.Id] = columnViewSizeInfo3;
				list.Add(columnViewSizeInfo3);
			}
			catch
			{
			}
		}
		kkgUzLb07UT(list);
	}

	private void xVgUzUk0EMl()
	{
		kkgUzLb07UT((from columnViewItem_0 in Views
			where ViewSizeCache.ContainsKey(columnViewItem_0.Id)
			select ViewSizeCache[columnViewItem_0.Id]).ToList());
	}

	private void kkgUzLb07UT(List<ColumnViewSizeInfo> list_2)
	{
		ColumnGroups.Clear();
		UnassignedMcns.Clear();
		ColumnToMcnViewsMap.Clear();
		ColumnViewArrangerService.x4WmbRPcO9qh1B7hNYxj comparer = new ColumnViewArrangerService.x4WmbRPcO9qh1B7hNYxj();
		Dictionary<string, ColumnViewGroup> dictionary = new Dictionary<string, ColumnViewGroup>(StringComparer.OrdinalIgnoreCase);
		foreach (ColumnViewSizeInfo mfcPT3SoZci in list_2.OrderBy((ColumnViewSizeInfo x) => x.Name, comparer))
		{
			string text = ((!ViewNamePatternParser.TrbUprvWbQa(mfcPT3SoZci.Name, McdNamePatterns, out var bZJsIHUpvOOJaghPOPoY_)) ? mfcPT3SoZci.Name : bZJsIHUpvOOJaghPOPoY_.ColumnCode);
			string key = ViewNamePatternParser.E1mUpXwbtqg(text);
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = (dictionary[key] = new ColumnViewGroup
				{
					CoreName = text
				});
			}
			ColumnViewItem kqOs6UpS9hA30Mx8u6l = Views.FirstOrDefault((ColumnViewItem x) => x.Id == mfcPT3SoZci.Id);
			if (kqOs6UpS9hA30Mx8u6l != null)
			{
				value.McdViews.Add(kqOs6UpS9hA30Mx8u6l);
			}
		}
		foreach (ColumnViewGroup item2 in dictionary.Values.OrderBy((ColumnViewGroup x) => x.CoreName, comparer).ToList())
		{
			ColumnGroups.Add(item2);
		}
		foreach (ColumnViewSizeInfo A8kPTRPRXx0 in EHwUzI6vTMk.OrderBy((ColumnViewSizeInfo x) => x.Elevation).ThenBy((ColumnViewSizeInfo x) => x.Name, comparer))
		{
			if (!ViewNamePatternParser.TrbUprvWbQa(A8kPTRPRXx0.Name, McnNamePatterns, out var viewNameMatch_2))
			{
				continue;
			}
			string w9pPTvhdD5P = ViewNamePatternParser.E1mUpXwbtqg(viewNameMatch_2.ColumnCode);
			List<ColumnViewGroup> list = ColumnGroups.Where((ColumnViewGroup g) => ViewNamePatternParser.E1mUpXwbtqg(g.CoreName) == w9pPTvhdD5P).ToList();
			ColumnViewGroup columnViewGroup2 = ((list.Count != 1) ? null : list[0]);
			if (columnViewGroup2 == null)
			{
				string R0hPTGSAGm0 = ViewNamePatternParser.bKjUp0FLVMJ(viewNameMatch_2.ColumnCode);
				List<ColumnViewGroup> list2 = ColumnGroups.Where((ColumnViewGroup g) => ViewNamePatternParser.bKjUp0FLVMJ(g.CoreName) == R0hPTGSAGm0).ToList();
				if (list2.Count == 1)
				{
					columnViewGroup2 = list2[0];
				}
			}
			if (columnViewGroup2 == null && A8kPTRPRXx0.ColumnMarks.Count > 0)
			{
				List<ColumnViewGroup> list3 = ColumnGroups.Where((ColumnViewGroup g) => (from columnViewItem_0 in g.McdViews
					select ViewSizeCache.TryGetValue(columnViewItem_0.Id, out var value2) ? value2 : null into info
					where info != null
					select info).Any((ColumnViewSizeInfo info) => info.ColumnMarks.Overlaps(A8kPTRPRXx0.ColumnMarks))).ToList();
				if (list3.Count == 1)
				{
					columnViewGroup2 = list3[0];
				}
			}
			ColumnMcnViewItem item = new ColumnMcnViewItem
			{
				ViewInfo = A8kPTRPRXx0,
				Level = viewNameMatch_2.Level,
				Status = ((columnViewGroup2 != null) ? "Đã ghép tự động" : "Chưa ghép hoặc có nhiều MCD phù hợp")
			};
			if (columnViewGroup2 == null)
			{
				UnassignedMcns.Add(item);
			}
			else
			{
				columnViewGroup2.McnViews.Add(item);
			}
		}
		foreach (ColumnViewGroup columnGroup in ColumnGroups)
		{
			ColumnToMcnViewsMap[columnGroup.CoreName] = columnGroup.McnViews.Select((ColumnMcnViewItem x) => x.ViewInfo).ToList();
			columnGroup.q7CUpoyZrIJ();
		}
		GroupingStatus = $"Nhận diện: {list_2.Count} MCD, {EHwUzI6vTMk.Count} MCN; {UnassignedMcns.Count} MCN chưa ghép.";
		CqRUtd7mwe9();
		U62UtkqL5UC("ColumnGroups");
		U62UtkqL5UC("UnassignedMcns");
	}

	public void jwrUzCr0KCB()
	{
		xVgUzUk0EMl();
		OEkUz9sePUH();
	}

	public List<ColumnViewGroupData> j88UzigZOhK()
	{
		return (from g in ColumnGroups
			where g.IsSelected
			select new ColumnViewGroupData
			{
				CoreName = g.CoreName,
				McdViewIds = g.McdViews.Select((ColumnViewItem x) => x.Id).ToList(),
				McnViewIds = g.McnViews.Select((ColumnMcnViewItem x) => x.Id).ToList()
			}).ToList();
	}

	public void x11UzeYyYmu(ColumnViewGroup columnViewGroup_0, ColumnViewGroup columnViewGroup_1)
	{
		if (columnViewGroup_0 != null && columnViewGroup_1 != null && columnViewGroup_0 != columnViewGroup_1)
		{
			int num = ColumnGroups.IndexOf(columnViewGroup_0);
			int num2 = ColumnGroups.IndexOf(columnViewGroup_1);
			if (num >= 0 && num2 >= 0)
			{
				ColumnGroups.Move(num, num2);
				OEkUz9sePUH();
			}
		}
	}

	public void Cl9UzlDQdrU(ColumnMcnViewItem do2qmEUp7ruN8PokBVQ7_0, ColumnViewGroup columnViewGroup_0, int int_1 = -1)
	{
		if (do2qmEUp7ruN8PokBVQ7_0 == null || columnViewGroup_0 == null)
		{
			return;
		}
		ColumnViewGroup columnViewGroup = ColumnGroups.FirstOrDefault((ColumnViewGroup g) => g.McnViews.Contains(do2qmEUp7ruN8PokBVQ7_0));
		if (columnViewGroup == columnViewGroup_0 && int_1 >= 0)
		{
			int num = columnViewGroup.McnViews.IndexOf(do2qmEUp7ruN8PokBVQ7_0);
			if (num >= 0 && num < int_1)
			{
				int_1--;
			}
		}
		foreach (ColumnViewGroup columnGroup in ColumnGroups)
		{
			columnGroup.McnViews.Remove(do2qmEUp7ruN8PokBVQ7_0);
		}
		UnassignedMcns.Remove(do2qmEUp7ruN8PokBVQ7_0);
		do2qmEUp7ruN8PokBVQ7_0.Status = "Đã chỉnh thủ công";
		if (int_1 < 0 || int_1 > columnViewGroup_0.McnViews.Count)
		{
			columnViewGroup_0.McnViews.Add(do2qmEUp7ruN8PokBVQ7_0);
		}
		else
		{
			columnViewGroup_0.McnViews.Insert(int_1, do2qmEUp7ruN8PokBVQ7_0);
		}
		foreach (ColumnViewGroup columnGroup2 in ColumnGroups)
		{
			columnGroup2.q7CUpoyZrIJ();
		}
		OEkUz9sePUH();
	}

	public void D0kUzMFD3s4(ColumnMcnViewItem do2qmEUp7ruN8PokBVQ7_0)
	{
		if (do2qmEUp7ruN8PokBVQ7_0 == null)
		{
			return;
		}
		foreach (ColumnViewGroup columnGroup in ColumnGroups)
		{
			columnGroup.McnViews.Remove(do2qmEUp7ruN8PokBVQ7_0);
		}
		if (!UnassignedMcns.Contains(do2qmEUp7ruN8PokBVQ7_0))
		{
			UnassignedMcns.Add(do2qmEUp7ruN8PokBVQ7_0);
		}
		do2qmEUp7ruN8PokBVQ7_0.Status = "Đã loại khỏi bố trí";
		foreach (ColumnViewGroup columnGroup2 in ColumnGroups)
		{
			columnGroup2.q7CUpoyZrIJ();
		}
		OEkUz9sePUH();
	}

	public void OEkUz9sePUH()
	{
		VirtualSheets.Clear();
		SelectedVirtualSheet = null;
		Ya1Uto8WYZY(out var double_, out var double_2);
		ColumnVirtualSheet columnVirtualSheet2 = new ColumnVirtualSheet
		{
			SheetIndex = 1,
			Width = double_,
			Height = double_2
		};
		columnVirtualSheet2.CurrentRow = new ColumnSheetRow
		{
			TopY = 0.0
		};
		columnVirtualSheet2.Rows.Add(columnVirtualSheet2.CurrentRow);
		VirtualSheets.Add(columnVirtualSheet2);
		SelectedVirtualSheet = columnVirtualSheet2;
		if (ViewSizeCache.Count != 0)
		{
			if (T3MUzn3KC3K().ToList().Count != 0)
			{
				double num = double_;
				double num2 = double_2;
				double num3 = McdVerticalSpacing / 304.8;
				double num4 = McdHorizontalSpacing / 304.8;
				double num5 = McnHorizontalSpacing / 304.8;
				double num6 = McnToMcdHorizontalSpacing / 304.8;
				double num7 = McnToMcdVerticalSpacing / 304.8;
				List<xQ8jqkPcdGhNDQUoBwLA> list = new List<xQ8jqkPcdGhNDQUoBwLA>();
				foreach (ColumnViewGroup item5 in ColumnGroups.Where((ColumnViewGroup g) => g.IsSelected))
				{
					xQ8jqkPcdGhNDQUoBwLA xQ8jqkPcdGhNDQUoBwLA2 = new xQ8jqkPcdGhNDQUoBwLA
					{
						CoreName = item5.CoreName
					};
					foreach (ColumnViewItem mcdView in item5.McdViews)
					{
						if (ViewSizeCache.TryGetValue(mcdView.Id, out var value))
						{
							xQ8jqkPcdGhNDQUoBwLA2.McdViews.Add(value);
						}
					}
					xQ8jqkPcdGhNDQUoBwLA2.McnViews = (from columnMcnViewItem in item5.McnViews
						select columnMcnViewItem.ViewInfo into columnViewSizeInfo3
						where columnViewSizeInfo3 != null
						select columnViewSizeInfo3).ToList();
					if (xQ8jqkPcdGhNDQUoBwLA2.McdViews.Count > 0)
					{
						list.Add(xQ8jqkPcdGhNDQUoBwLA2);
					}
				}
				int num8 = 1;
				VirtualSheets.Clear();
				ColumnVirtualSheet columnVirtualSheet3 = new ColumnVirtualSheet
				{
					SheetIndex = 1,
					Width = num,
					Height = num2
				};
				columnVirtualSheet3.CurrentRow = new ColumnSheetRow
				{
					TopY = 0.0
				};
				columnVirtualSheet3.Rows.Add(columnVirtualSheet3.CurrentRow);
				VirtualSheets.Add(columnVirtualSheet3);
				double num9 = 0.0;
				double num10 = 0.0;
				double num11 = 0.0;
				foreach (xQ8jqkPcdGhNDQUoBwLA item6 in list)
				{
					List<ColumnViewportLayout> list2 = new List<ColumnViewportLayout>();
					foreach (ColumnViewSizeInfo mcdView2 in item6.McdViews)
					{
						if (!AutoSplitExceedingViews || !(mcdView2.Height > num2))
						{
							list2.Add(new ColumnViewportLayout
							{
								ViewId = mcdView2.Id,
								Name = mcdView2.Name,
								Width = mcdView2.Width,
								Height = mcdView2.Height,
								IsMcn = false
							});
							continue;
						}
						double num12 = num2 - 50.0 / 381.0;
						if (num12 <= 0.1)
						{
							num12 = num2;
						}
						int num13 = (int)Math.Ceiling(mcdView2.Height / num12);
						double height = mcdView2.Height / (double)num13;
						for (int num14 = 0; num14 < num13; num14++)
						{
							string name = $"{mcdView2.Name} Đoạn {num14 + 1}-{num13}";
							list2.Add(new ColumnViewportLayout
							{
								ViewId = mcdView2.Id,
								Name = name,
								Width = mcdView2.Width,
								Height = height,
								IsMcn = false
							});
						}
					}
					double num15 = 0.0;
					double num16 = 0.0;
					foreach (ColumnViewportLayout item7 in list2)
					{
						if (!(item7.Width <= num15))
						{
							num15 = item7.Width;
						}
						if (item7.Height > num16)
						{
							num16 = item7.Height;
						}
					}
					List<List<ColumnViewSizeInfo>> list3 = new List<List<ColumnViewSizeInfo>>();
					List<double> list4 = new List<double>();
					List<double> list5 = new List<double>();
					double num17 = 0.0;
					double num18 = 0.0;
					for (int num19 = 0; num19 < item6.McnViews.Count; num19++)
					{
						ColumnViewSizeInfo columnViewSizeInfo2 = item6.McnViews[num19];
						if (!(columnViewSizeInfo2.Width <= num17))
						{
							num17 = columnViewSizeInfo2.Width;
						}
						if (num19 > 0)
						{
							num18 += num7;
						}
						num18 += columnViewSizeInfo2.Height;
					}
					if (item6.McnViews.Count > 0)
					{
						List<ColumnViewSizeInfo> list6 = new List<ColumnViewSizeInfo>();
						double num20 = 0.0;
						double num21 = 0.0;
						foreach (ColumnViewSizeInfo mcnView in item6.McnViews)
						{
							if (list6.Count > 0 && num20 + num7 + mcnView.Height > num2)
							{
								list3.Add(list6);
								list4.Add(num21);
								list5.Add(num20);
								list6 = new List<ColumnViewSizeInfo>();
								num20 = 0.0;
								num21 = 0.0;
							}
							if (list6.Count > 0)
							{
								num20 += num7;
							}
							num20 += mcnView.Height;
							num21 = Math.Max(num21, mcnView.Width);
							list6.Add(mcnView);
						}
						if (list6.Count > 0)
						{
							list3.Add(list6);
							list4.Add(num21);
							list5.Add(num20);
						}
					}
					double num22 = 0.0;
					double val = 0.0;
					if (list3.Count > 0)
					{
						num22 = list4.Sum() + (double)(list3.Count - 1) * num5;
						val = list5.Max();
					}
					bool flag = false;
					double num23 = 0.0;
					double num24 = 0.0;
					if (list2.Count != 1 || list3.Count > 1 || !(num16 + num18 + num7 <= num2))
					{
						flag = false;
						num23 = list2.Sum((ColumnViewportLayout s) => s.Width) + (double)(list2.Count - 1) * num4;
						if (list3.Count > 0)
						{
							num23 += num6 + num22;
						}
						num24 = Math.Max(num16, val);
					}
					else
					{
						flag = true;
						num23 = Math.Max(num15, num17);
						num24 = num16 + num18 + num7;
					}
					if (!(num9 <= 0.0) && num9 + num23 > num)
					{
						if (columnVirtualSheet3.CurrentRow != null)
						{
							columnVirtualSheet3.CurrentRow.MaxHeight = num11;
						}
						num9 = 0.0;
						num10 = num10 - num11 - num3;
						num11 = 0.0;
						columnVirtualSheet3.CurrentRow = new ColumnSheetRow
						{
							TopY = num10
						};
						columnVirtualSheet3.Rows.Add(columnVirtualSheet3.CurrentRow);
					}
					if (!(num10 - num24 >= 0.0 - num2) && (num9 > 0.0 || num10 < 0.0))
					{
						if (columnVirtualSheet3.CurrentRow != null)
						{
							if (columnVirtualSheet3.CurrentRow.Viewports.Count <= 0)
							{
								columnVirtualSheet3.Rows.Remove(columnVirtualSheet3.CurrentRow);
							}
							else
							{
								columnVirtualSheet3.CurrentRow.MaxHeight = num11;
							}
						}
						num8++;
						columnVirtualSheet3 = new ColumnVirtualSheet
						{
							SheetIndex = num8,
							Width = num,
							Height = num2
						};
						columnVirtualSheet3.CurrentRow = new ColumnSheetRow
						{
							TopY = 0.0
						};
						columnVirtualSheet3.Rows.Add(columnVirtualSheet3.CurrentRow);
						VirtualSheets.Add(columnVirtualSheet3);
						num9 = 0.0;
						num10 = 0.0;
						num11 = 0.0;
					}
					if (flag)
					{
						List<ColumnViewSizeInfo> list7 = ((list3.Count <= 0) ? new List<ColumnViewSizeInfo>() : list3[0]);
						double num25 = ((list5.Count <= 0) ? 0.0 : list5[0]);
						double num26 = num10 - num25;
						foreach (ColumnViewSizeInfo item8 in list7)
						{
							double x = num9 + (num23 - item8.Width) / 2.0;
							double y = num26 + item8.Height;
							ColumnViewportLayout item = new ColumnViewportLayout
							{
								ViewId = item8.Id,
								Name = item8.Name,
								X = x,
								Y = y,
								Width = item8.Width,
								Height = item8.Height,
								IsMcn = true
							};
							columnVirtualSheet3.Viewports.Add(item);
							columnVirtualSheet3.CurrentRow.Viewports.Add(item);
							num26 += item8.Height + num7;
						}
						ColumnViewportLayout dXA2C4UtBVFPva68f0R2 = list2[0];
						double x2 = num9 + (num23 - dXA2C4UtBVFPva68f0R2.Width) / 2.0;
						double y2 = num10 - num25 - num7;
						ColumnViewportLayout item2 = new ColumnViewportLayout
						{
							ViewId = dXA2C4UtBVFPva68f0R2.ViewId,
							Name = dXA2C4UtBVFPva68f0R2.Name,
							X = x2,
							Y = y2,
							Width = dXA2C4UtBVFPva68f0R2.Width,
							Height = dXA2C4UtBVFPva68f0R2.Height,
							IsMcn = false
						};
						columnVirtualSheet3.Viewports.Add(item2);
						columnVirtualSheet3.CurrentRow.Viewports.Add(item2);
					}
					else
					{
						double num27 = num9;
						foreach (ColumnViewportLayout item9 in list2)
						{
							ColumnViewportLayout item3 = new ColumnViewportLayout
							{
								ViewId = item9.ViewId,
								Name = item9.Name,
								X = num27,
								Y = num10,
								Width = item9.Width,
								Height = item9.Height,
								IsMcn = false
							};
							columnVirtualSheet3.Viewports.Add(item3);
							columnVirtualSheet3.CurrentRow.Viewports.Add(item3);
							num27 += item9.Width + num4;
						}
						if (list3.Count > 0)
						{
							double num28 = num9 + list2.Sum((ColumnViewportLayout s) => s.Width) + (double)(list2.Count - 1) * num4 + num6;
							for (int num29 = 0; num29 < list3.Count; num29++)
							{
								List<ColumnViewSizeInfo> list8 = list3[num29];
								double num30 = list5[num29];
								double num31 = num10 - num30;
								foreach (ColumnViewSizeInfo item10 in list8)
								{
									double y3 = num31 + item10.Height;
									ColumnViewportLayout item4 = new ColumnViewportLayout
									{
										ViewId = item10.Id,
										Name = item10.Name,
										X = num28,
										Y = y3,
										Width = item10.Width,
										Height = item10.Height,
										IsMcn = true
									};
									columnVirtualSheet3.Viewports.Add(item4);
									columnVirtualSheet3.CurrentRow.Viewports.Add(item4);
									num31 += item10.Height + num7;
								}
								num28 += list4[num29] + num5;
							}
						}
					}
					num11 = Math.Max(num11, num24);
					num9 += num23 + num4;
				}
				if (columnVirtualSheet3.CurrentRow != null)
				{
					if (columnVirtualSheet3.CurrentRow.Viewports.Count <= 0)
					{
						columnVirtualSheet3.Rows.Remove(columnVirtualSheet3.CurrentRow);
					}
					else
					{
						columnVirtualSheet3.CurrentRow.MaxHeight = num11;
					}
				}
				double num32 = 0.049212598425196846;
				try
				{
					string contents = $"\n--- [DEBUG VIEWMODEL] Start Align ---\n  maxHeight (feet): {num2}\n  labelMargin (feet): {num32}\n  Sheets Count: {VirtualSheets.Count}\n";
					File.AppendAllText("c:\\Temp\\HtRebarLog.txt", contents);
				}
				catch
				{
				}
				foreach (ColumnVirtualSheet virtualSheet in VirtualSheets)
				{
					if (virtualSheet.Rows.Count == 0)
					{
						continue;
					}
					double[] array = new double[virtualSheet.Rows.Count];
					int num33 = virtualSheet.Rows.Count - 1;
					array[num33] = 0.0 - num2 + num32;
					for (int num34 = num33 - 1; num34 >= 0; num34--)
					{
						double num35 = array[num34 + 1];
						double maxHeight = virtualSheet.Rows[num34 + 1].MaxHeight;
						array[num34] = num35 + maxHeight + num3;
					}
					try
					{
						string text = $"  SheetIndex: {virtualSheet.SheetIndex}, Rows Count: {virtualSheet.Rows.Count}\n";
						for (int num36 = 0; num36 < virtualSheet.Rows.Count; num36++)
						{
							text += $"    Row {num36}: targetBottomY={array[num36]}, MaxHeight={virtualSheet.Rows[num36].MaxHeight}\n";
						}
						File.AppendAllText("c:\\Temp\\HtRebarLog.txt", text);
					}
					catch
					{
					}
					for (int num37 = 0; num37 < virtualSheet.Rows.Count; num37++)
					{
						ColumnSheetRow columnSheetRow2 = virtualSheet.Rows[num37];
						double num38 = array[num37];
						List<ColumnViewportLayout> viewports = columnSheetRow2.Viewports;
						if (viewports.Count == 0)
						{
							continue;
						}
						List<List<ColumnViewportLayout>> list9 = new List<List<ColumnViewportLayout>>();
						foreach (ColumnViewportLayout item11 in viewports)
						{
							bool flag2 = false;
							foreach (List<ColumnViewportLayout> item12 in list9)
							{
								if (!(Math.Abs(item12[0].X + item12[0].Width / 2.0 - (item11.X + item11.Width / 2.0)) >= 0.2))
								{
									item12.Add(item11);
									flag2 = true;
									break;
								}
							}
							if (!flag2)
							{
								list9.Add(new List<ColumnViewportLayout> { item11 });
							}
						}
						list9 = list9.OrderBy((List<ColumnViewportLayout> col) => col[0].X + col[0].Width / 2.0).ToList();
						double[] array2 = new double[list9.Count];
						for (int num39 = 0; num39 < list9.Count; num39++)
						{
							List<ColumnViewportLayout> list10 = list9[num39];
							double num40 = double.MaxValue;
							foreach (ColumnViewportLayout item13 in list10)
							{
								double num41 = item13.Y - item13.Height;
								if (num41 < num40)
								{
									num40 = num41;
								}
							}
							double value2 = (array2[num39] = num38 - num40);
							try
							{
								string contents2 = $"      Col {num39}: currentColBottom={num40}, shiftY={value2}\n";
								File.AppendAllText("c:\\Temp\\HtRebarLog.txt", contents2);
							}
							catch
							{
							}
						}
						for (int num42 = 0; num42 < list9.Count; num42++)
						{
							double num43 = array2[num42];
							if (!(Math.Abs(num43) > 0.001))
							{
								continue;
							}
							foreach (ColumnViewportLayout item14 in list9[num42])
							{
								item14.Y += num43;
							}
						}
					}
				}
				if (VirtualSheets.Any())
				{
					SelectedVirtualSheet = VirtualSheets.First();
				}
				GyZUzWp0t2r?.Invoke();
			}
			else
			{
				GyZUzWp0t2r?.Invoke();
			}
		}
		else
		{
			GyZUzWp0t2r?.Invoke();
		}
	}

	private double I8cUzxkZdC5(View view_0)
	{
		if (view_0 == null)
		{
			return 0.0;
		}
		try
		{
			if (view_0.GenLevel != null)
			{
				return view_0.GenLevel.Elevation;
			}
			Parameter parameter = ((Element)view_0).get_Parameter(BuiltInParameter.PLAN_VIEW_LEVEL);
			if (parameter != null && parameter.HasValue)
			{
				ElementId elementId = parameter.AsElementId();
				if (elementId != ElementId.InvalidElementId && view_0.Document.GetElement(elementId) is Level { Elevation: var elevation })
				{
					return elevation;
				}
			}
			if (view_0.Origin != null)
			{
				return view_0.Origin.Z;
			}
		}
		catch
		{
		}
		return 0.0;
	}

	private double wc9UzmP0OXc(View view_0)
	{
		double num = ((!VjvUzcAfbpF(view_0.Name)) ? 0.049212598425196846 : (25.0 / 762.0));
		double num2 = 1.0;
		if (!view_0.CropBoxActive)
		{
			try
			{
				BoundingBoxUV outline = view_0.Outline;
				if (outline != null)
				{
					num2 = outline.Max.U - outline.Min.U + 0.016404199475065617;
				}
			}
			catch
			{
			}
		}
		else
		{
			if (OyqUzZ1My25(view_0, out var double_, out var double_2, out var _, out var _))
			{
				num2 = (double_2 - double_) / (double)view_0.Scale + num;
			}
			try
			{
				Parameter parameter = ((Element)view_0).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
				if (parameter != null && parameter.AsInteger() == 1)
				{
					ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
					if (cropRegionShapeManager != null)
					{
						num2 += cropRegionShapeManager.LeftAnnotationCropOffset + cropRegionShapeManager.RightAnnotationCropOffset;
					}
				}
			}
			catch
			{
			}
		}
		if (VjvUzcAfbpF(view_0.Name))
		{
			double num3 = 0.21325459317585302;
			if (num2 > num3)
			{
				num2 = num3;
			}
		}
		return num2;
	}

	private double dg9Uzjdd5Zy(View view_0)
	{
		double num = (VjvUzcAfbpF(view_0.Name) ? 0.08202099737532809 : 0.11482939632545931);
		double num2 = 1.0;
		if (!view_0.CropBoxActive)
		{
			try
			{
				BoundingBoxUV outline = view_0.Outline;
				if (outline != null)
				{
					num2 = outline.Max.V - outline.Min.V + 0.09842519685039369;
				}
			}
			catch
			{
			}
		}
		else
		{
			if (OyqUzZ1My25(view_0, out var _, out var _, out var double_3, out var double_4))
			{
				num2 = (double_4 - double_3) / (double)view_0.Scale + num;
			}
			try
			{
				Parameter parameter = ((Element)view_0).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
				if (parameter != null && parameter.AsInteger() == 1)
				{
					ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
					if (cropRegionShapeManager != null)
					{
						num2 += cropRegionShapeManager.TopAnnotationCropOffset + cropRegionShapeManager.BottomAnnotationCropOffset;
					}
				}
			}
			catch
			{
			}
		}
		if (VjvUzcAfbpF(view_0.Name))
		{
			double num3 = 125.0 / 762.0;
			if (num2 > num3)
			{
				num2 = num3;
			}
		}
		return num2;
	}

	private HashSet<string> LXgUzNMJgBD(Document document_1, ElementId elementId_0)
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
			foreach (Element item in new FilteredElementCollector(document_1, view.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements())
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

	private bool VjvUzcAfbpF(string string_8)
	{
		if (!string.IsNullOrWhiteSpace(string_8))
		{
			if (ViewNamePatternParser.TrbUprvWbQa(string_8, McnNamePatterns, out var _))
			{
				return true;
			}
			if ((!string.IsNullOrWhiteSpace(McnPrefix) && string_8.IndexOf(McnPrefix, StringComparison.OrdinalIgnoreCase) >= 0) || string_8.IndexOf("MCN", StringComparison.OrdinalIgnoreCase) >= 0 || string_8.IndexOf("MC ", StringComparison.OrdinalIgnoreCase) >= 0 || string_8.IndexOf("Mặt cắt", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			return string_8.IndexOf("Mat cat", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	private static bool I6XUzTBfDwp(string string_8)
	{
		if (string.IsNullOrWhiteSpace(string_8))
		{
			return false;
		}
		string text = string_8.Trim();
		string[] array = new string[28]
		{
			"MÓNG", "MONG", "FOOTING", "FOUNDATION", "ĐÀI", "DAI", "ĐM", "DM", "DẦM MÓNG", "DAM MONG",
			"GIẰNG MÓNG", "GIANG MONG", "CỌC", "COC", "PILE", "DẦM", "DAM", "BEAM", "GIRDER", "VÁCH",
			"VACH", "WALL", "SHEARWALL", "SÀN", "SAN", "SLAB", "THANG", "STAIR"
		};
		int num = 0;
		while (true)
		{
			if (num >= array.Length)
			{
				if (Regex.IsMatch(text, "^\\s*(F|M|MB|MD|MCoc)[-_\\s]?\\d+", RegexOptions.IgnoreCase))
				{
					break;
				}
				if (Regex.IsMatch(text, "^\\s*(B|D|DB|DC|DS)[-_\\s]?\\d+", RegexOptions.IgnoreCase))
				{
					return true;
				}
				if (Regex.IsMatch(text, "^\\s*(W|SW)[-_\\s]?\\d+", RegexOptions.IgnoreCase))
				{
					return true;
				}
				return false;
			}
			string value = array[num];
			if (text.IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0)
			{
				num++;
				continue;
			}
			return true;
		}
		return true;
	}

	private static bool uOOUz3ybH5r(Document document_1, ElementId elementId_0)
	{
		if (document_1 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return false;
		}
		try
		{
			if (document_1.GetElement(elementId_0) is View { IsTemplate: false, ViewType: not ViewType.DraftingView } view)
			{
				return new FilteredElementCollector(document_1, view.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElementIds()
					.Count > 0;
			}
			return false;
		}
		catch
		{
		}
		return false;
	}

	private bool OyqUzZ1My25(View view_0, out double double_9, out double double_10, out double double_11, out double double_12)
	{
		double_9 = 0.0;
		double_10 = 0.0;
		double_11 = 0.0;
		double_12 = 0.0;
		if (view_0 != null)
		{
			if (!view_0.CropBoxActive)
			{
				return false;
			}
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
							double_9 = num;
							double_10 = num2;
							double_11 = num3;
							double_12 = num4;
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
			double_9 = cropBox.Min.X;
			double_10 = cropBox.Max.X;
			double_11 = cropBox.Min.Y;
			double_12 = cropBox.Max.Y;
			return true;
		}
		return false;
	}

	private string oGkUzPBsQcJ(string string_8)
	{
		if (string.IsNullOrWhiteSpace(string_8))
		{
			return "";
		}
		string input = string_8;
		string[] array = new string[6] { "CHI TIẾT CỘT", "CHI TIET COT", "CHI TIẾT", "CHI TIET", "MCC", "MCD" };
		foreach (string pattern in array)
		{
			input = Regex.Replace(input, pattern, "", RegexOptions.IgnoreCase);
		}
		input = Regex.Replace(input, "\\s*\\(\\s*(đoạn|doan)\\s+\\d+([-/\\s]+\\d+)?\\s*\\)", "", RegexOptions.IgnoreCase);
		input = Regex.Replace(input, "\\b(đoạn|doan)\\s+\\d+([-/\\s]+\\d+)?", "", RegexOptions.IgnoreCase);
		return input.Trim('_', ' ', '-');
	}

	private string nD4UzR6yBPt(string string_8)
	{
		if (string.IsNullOrWhiteSpace(string_8))
		{
			return "";
		}
		return Regex.Replace(Regex.Replace(string_8, "[\\s_.-]+\\d+$", "", RegexOptions.IgnoreCase), "\\s*\\(\\s*\\d+\\s*\\)$", "", RegexOptions.IgnoreCase).Trim('_', ' ', '-');
	}

	private List<ColumnViewSizeInfo> RxrUzJDM623(string string_8, HashSet<string> hashSet_0, List<ColumnViewSizeInfo> list_2, HashSet<string> hashSet_1)
	{
		List<ColumnViewSizeInfo> list = new List<ColumnViewSizeInfo>();
		string text = nD4UzR6yBPt(string_8);
		foreach (ColumnViewSizeInfo item in list_2)
		{
			if (I6XUzTBfDwp(item.Name))
			{
				continue;
			}
			string text2 = epGUzb2CYRO(item.Name, 0);
			if (!string.IsNullOrEmpty(text2) && hashSet_1 != null && hashSet_1.Contains(text2) && !text2.Equals(string_8, StringComparison.OrdinalIgnoreCase) && !text2.Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (!mdOUzDwLHTO(item.Name, string_8, hashSet_1))
			{
				if (string.IsNullOrEmpty(text) || text.Equals(string_8, StringComparison.OrdinalIgnoreCase) || !mdOUzDwLHTO(item.Name, text, hashSet_1))
				{
					if (hashSet_0 != null && hashSet_0.Count > 0 && item.ColumnMarks != null && item.ColumnMarks.Count > 0 && hashSet_0.Overlaps(item.ColumnMarks) && (string.IsNullOrEmpty(text2) || text2.Equals(string_8, StringComparison.OrdinalIgnoreCase) || text2.Equals(text, StringComparison.OrdinalIgnoreCase)))
					{
						list.Add(item);
					}
				}
				else
				{
					list.Add(item);
				}
			}
			else
			{
				list.Add(item);
			}
		}
		return list.Distinct().ToList();
	}

	private bool mdOUzDwLHTO(string string_8, string string_9, HashSet<string> hashSet_0)
	{
		if (string.IsNullOrEmpty(string_8) || string.IsNullOrEmpty(string_9))
		{
			return false;
		}
		int num = string_8.IndexOf(string_9, StringComparison.OrdinalIgnoreCase);
		while (num >= 0)
		{
			if (num <= 0 || !char.IsLetterOrDigit(string_8[num - 1]))
			{
				int num2 = num + string_9.Length;
				if (num2 == string_8.Length)
				{
					return true;
				}
				char c = string_8[num2];
				switch (c)
				{
				case ' ':
				case ')':
				case ',':
				case '/':
				case ':':
				case ';':
				case '\\':
					return true;
				case '-':
				case '.':
				case '_':
					if (num2 + 1 < string_8.Length && char.IsLetterOrDigit(string_8[num2 + 1]))
					{
						string text = epGUzb2CYRO(string_8, num);
						if (!string.IsNullOrEmpty(text) && hashSet_0 != null && hashSet_0.Contains(text) && !text.Equals(string_9, StringComparison.OrdinalIgnoreCase))
						{
							num = string_8.IndexOf(string_9, num + 1, StringComparison.OrdinalIgnoreCase);
							break;
						}
					}
					return true;
				default:
					if (char.IsLetterOrDigit(c))
					{
						num = string_8.IndexOf(string_9, num + 1, StringComparison.OrdinalIgnoreCase);
						break;
					}
					return true;
				}
			}
			else
			{
				num = string_8.IndexOf(string_9, num + 1, StringComparison.OrdinalIgnoreCase);
			}
		}
		return false;
	}

	private string epGUzb2CYRO(string string_8, int int_1)
	{
		if (string.IsNullOrWhiteSpace(string_8) || int_1 < 0 || int_1 >= string_8.Length)
		{
			return "";
		}
		string text = string_8;
		if (int_1 == 0)
		{
			string[] array = new string[8] { "CHI TIẾT CỘT", "CHI TIET COT", "CHI TIẾT", "CHI TIET", "MCC", "MCD", "DETAIL VIEW:", "SECTION:" };
			foreach (string str in array)
			{
				text = Regex.Replace(text, "^\\s*" + Regex.Escape(str) + "\\s*", "", RegexOptions.IgnoreCase);
			}
		}
		int j;
		for (j = 0; j < text.Length && text[j] != ' ' && text[j] != '\t'; j++)
		{
		}
		string text2 = text.Substring(0, j).Trim();
		int num = text2.IndexOf("MCN", StringComparison.OrdinalIgnoreCase);
		if (num <= 0)
		{
			int num2 = text2.IndexOf("_MC", StringComparison.OrdinalIgnoreCase);
			if (num2 > 0)
			{
				text2 = text2.Substring(0, num2);
			}
		}
		else
		{
			text2 = text2.Substring(0, num);
		}
		return text2.Trim('_', '-', '.', ' ', '(');
	}

	[CompilerGenerated]
	private bool TiEUzvxof4D(object object_1)
	{
		if (!string.IsNullOrWhiteSpace(SearchSheetText))
		{
			if (object_1 is ColumnSheetItem columnSheetItem)
			{
				if (columnSheetItem.SheetNumber.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) < 0)
				{
					return columnSheetItem.SheetName.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) >= 0;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private bool E8BUzBPt7fI(object object_1)
	{
		if (string.IsNullOrWhiteSpace(SearchViewText))
		{
			return true;
		}
		if (!(object_1 is ColumnViewItem kqOs6UpS9hA30Mx8u6l))
		{
			return false;
		}
		return kqOs6UpS9hA30Mx8u6l.Name.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	[CompilerGenerated]
	private bool NaXUzGuk4Ex(object object_1)
	{
		if (string.IsNullOrWhiteSpace(SearchViewText))
		{
			return true;
		}
		if (object_1 is ColumnViewGroup columnViewGroup)
		{
			if (columnViewGroup.CoreName.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0 || columnViewGroup.DisplayName.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			return columnViewGroup.McnViews.Any((ColumnMcnViewItem do2qmEUp7ruN8PokBVQ7_0) => do2qmEUp7ruN8PokBVQ7_0.Name.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0);
		}
		return false;
	}

	[CompilerGenerated]
	private bool NIQUzhuMtHS(ColumnMcnViewItem do2qmEUp7ruN8PokBVQ7_0)
	{
		return do2qmEUp7ruN8PokBVQ7_0.Name.IndexOf(SearchViewText, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	[CompilerGenerated]
	private bool LTbUzwCm9Wu(ColumnViewItem columnViewItem_0)
	{
		return ViewSizeCache.ContainsKey(columnViewItem_0.Id);
	}

	[CompilerGenerated]
	private ColumnViewSizeInfo HvoUzQoHHk6(ColumnViewItem columnViewItem_0)
	{
		return ViewSizeCache[columnViewItem_0.Id];
	}

	[CompilerGenerated]
	private ColumnViewSizeInfo bt5Uz6IAmU6(ColumnViewItem columnViewItem_0)
	{
		if (ViewSizeCache.TryGetValue(columnViewItem_0.Id, out var value))
		{
			return value;
		}
		return null;
	}

	internal static bool n5rdj6wrSGCwlmmRThJA()
	{
		return wN8qU2wryPWVTMDWexJf == null;
	}
}
