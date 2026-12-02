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
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Unsorted;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Wall.WallDetailing;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

using Geometry = System.Windows.Media.Geometry;
using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class ShearWallDetailingViewModel : ObservableObject
{
	private class uV44X6Zy5YfdCDStPGOf
	{
		[CompilerGenerated]
		private double? xpXZyuZdiTm;

		[CompilerGenerated]
		private double? x72Zy1rNMWR;

		[CompilerGenerated]
		private double? bcDZy7KbY0e;

		[CompilerGenerated]
		private double? mePZyOUfbto;

		[CompilerGenerated]
		private int? XqQZyqo5BiP;

		[CompilerGenerated]
		private int? wHSZygI87Kw;

		[CompilerGenerated]
		private int? EwuZyabb8dc;

		[CompilerGenerated]
		private Dictionary<string, int> J0YZyKKjgxa;

		[CompilerGenerated]
		private Dictionary<string, int> r2aZyEIU3E8;

		private static object PHLsUBXWfX0pids5rLmD;

		public double? CustomLcStart
		{
			[CompilerGenerated]
			get
			{
				return xpXZyuZdiTm;
			}
			[CompilerGenerated]
			set
			{
				xpXZyuZdiTm = value;
			}
		}

		public double? CustomLcEnd
		{
			[CompilerGenerated]
			get
			{
				return x72Zy1rNMWR;
			}
			[CompilerGenerated]
			set
			{
				x72Zy1rNMWR = value;
			}
		}

		public double? CustomLcMidLeft
		{
			[CompilerGenerated]
			get
			{
				return bcDZy7KbY0e;
			}
			[CompilerGenerated]
			set
			{
				bcDZy7KbY0e = value;
			}
		}

		public double? CustomLcMidRight
		{
			[CompilerGenerated]
			get
			{
				return mePZyOUfbto;
			}
			[CompilerGenerated]
			set
			{
				mePZyOUfbto = value;
			}
		}

		public int? CustomBdVertCountStart
		{
			[CompilerGenerated]
			get
			{
				return XqQZyqo5BiP;
			}
			[CompilerGenerated]
			set
			{
				XqQZyqo5BiP = value;
			}
		}

		public int? CustomBdVertCountEnd
		{
			[CompilerGenerated]
			get
			{
				return wHSZygI87Kw;
			}
			[CompilerGenerated]
			set
			{
				wHSZygI87Kw = value;
			}
		}

		public int? CustomBdVertCountMid
		{
			[CompilerGenerated]
			get
			{
				return EwuZyabb8dc;
			}
			[CompilerGenerated]
			set
			{
				EwuZyabb8dc = value;
			}
		}

		public Dictionary<string, int> ZoneQuantities
		{
			[CompilerGenerated]
			get
			{
				return J0YZyKKjgxa;
			}
			[CompilerGenerated]
			set
			{
				J0YZyKKjgxa = value;
			}
		}

		public Dictionary<string, int> ZoneTransverseCount
		{
			[CompilerGenerated]
			get
			{
				return r2aZyEIU3E8;
			}
			[CompilerGenerated]
			set
			{
				r2aZyEIU3E8 = value;
			}
		}

		internal static bool EjqY3yXWIsaEHaCsLuqB()
		{
			return PHLsUBXWfX0pids5rLmD == null;
		}
	}

	private struct GCwI3GZy4qmHHNy16nQV
	{
		public double X;

		public double Y;

		public double Radius;

		public string Color;
	}

	private Document wVxUsKXUUdS;

	private object W7DUsEwp8BL;

	private uV44X6Zy5YfdCDStPGOf LcwUs4Rove8;

	private Dispatcher zVOUsod9yot;

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItem> JycUsk9cfOn = new ObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewShapeItem> tbFUsAYU2Cb = new ObservableCollection<PreviewShapeItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItem> jQ6UsFm3YV1 = new ObservableCollection<PreviewTextItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItem> af4UsYt4CWX = new ObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewShapeItem> VPDUsdtVLRy = new ObservableCollection<PreviewShapeItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItem> QwUUspnoecl = new ObservableCollection<PreviewTextItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItem> dk6UstWXvcl = new ObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewShapeItem> B9iUszDQO8Y = new ObservableCollection<PreviewShapeItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItem> PpbUHV3TJSy = new ObservableCollection<PreviewTextItem>();

	[CompilerGenerated]
	private ObservableCollection<string> uEGUHnxvvic = new ObservableCollection<string>();

	private int i8UUHsgxrNw;

	[CompilerGenerated]
	private Action la5UHHC5ZSX;

	private double AlEUHUA7D8G = 1.0;

	private double ukFUHLIIcUO;

	private double GMTUHCXbHuS;

	private double TJ2UHiUwMrN = 900.0;

	private double bqTUHeTEjY2 = 600.0;

	private readonly List<GCwI3GZy4qmHHNy16nQV> qpvUHlrWFBf = new List<GCwI3GZy4qmHHNy16nQV>();

	private object KAHUHMuStTQ;

	private string l9oUH969YHN;

	private ShearWallStory cG9UHxAN1Py;

	private bool mruUHmo4AKj;

	private ObservableCollection<string> H0HUHjhb5HP = new ObservableCollection<string>();

	private ObservableCollection<ShearWallSegment> r5EUHNKYHrk;

	private WallStirrupConfig zOyUHcZuZ73;

	private bool VGCUHTtTu4p = true;

	private bool j6wUH369iUm = true;

	private bool KegUHZfNc0q;

	private bool grgUHPttaSY;

	[CompilerGenerated]
	private readonly ICommand PRFUHRewUF0;

	[CompilerGenerated]
	private readonly ICommand vLQUHJlDfLl;

	[CompilerGenerated]
	private readonly ICommand sevUHD60T7U;

	[CompilerGenerated]
	private readonly ICommand uNPUHbCJgBE;

	[CompilerGenerated]
	private readonly ICommand pKsUHv9UbBd;

	[CompilerGenerated]
	private readonly ICommand Pc1UHBSdBYf;

	[CompilerGenerated]
	private readonly ICommand JGIUHGisKbd;

	[CompilerGenerated]
	private readonly ICommand qelUHh8HMyn;

	[CompilerGenerated]
	private readonly ICommand k80UHwyHVJ3;

	[CompilerGenerated]
	private readonly ICommand klNUHQPXURy;

	[CompilerGenerated]
	private readonly ICommand bAuUH6xwi2b;

	[CompilerGenerated]
	private readonly ICommand SAqUHr5m3gd;

	[CompilerGenerated]
	private readonly ICommand sqBUHXBQIDZ;

	[CompilerGenerated]
	private readonly ICommand MfCUH03RLac;

	private int bTYUH2fogUl;

	private bool iUPUHflOQon;

	private bool GinUHID94IO = true;

	private double HelUHyyyIY2 = 4.0;

	private double eMDUHSNEbHY = 600.0;

	private double? zr2UHWyGGEC;

	private int? w6DUH8xjw6J;

	private int? LtxUH5XUQaA;

	private bool CcEUHuqg7Iu;

	[CompilerGenerated]
	private ObservableCollection<ShearWallSelectableItem> NH9UH1p9iEj = new ObservableCollection<ShearWallSelectableItem>();

	private bool TyIUH74Q8t6;

	internal static object Rlob01wcaKH87reioSRj;

	public ShearWallDetailModel Model => (ShearWallDetailModel)W7DUsEwp8BL;

	public ObservableCollection<PreviewLineItem> CanvasLines
	{
		[CompilerGenerated]
		get
		{
			return JycUsk9cfOn;
		}
	}

	public ObservableCollection<PreviewShapeItem> CanvasShapes
	{
		[CompilerGenerated]
		get
		{
			return tbFUsAYU2Cb;
		}
	}

	public ObservableCollection<PreviewTextItem> CanvasTexts
	{
		[CompilerGenerated]
		get
		{
			return jQ6UsFm3YV1;
		}
	}

	public ObservableCollection<PreviewLineItem> SectionLines
	{
		[CompilerGenerated]
		get
		{
			return af4UsYt4CWX;
		}
	}

	public ObservableCollection<PreviewShapeItem> SectionShapes
	{
		[CompilerGenerated]
		get
		{
			return VPDUsdtVLRy;
		}
	}

	public ObservableCollection<PreviewTextItem> SectionTexts
	{
		[CompilerGenerated]
		get
		{
			return QwUUspnoecl;
		}
	}

	public ObservableCollection<PreviewLineItem> ElevationLines
	{
		[CompilerGenerated]
		get
		{
			return dk6UstWXvcl;
		}
	}

	public ObservableCollection<PreviewShapeItem> ElevationShapes
	{
		[CompilerGenerated]
		get
		{
			return B9iUszDQO8Y;
		}
	}

	public ObservableCollection<PreviewTextItem> ElevationTexts
	{
		[CompilerGenerated]
		get
		{
			return PpbUHV3TJSy;
		}
	}

	public ObservableCollection<string> AvailableElevationSegments
	{
		[CompilerGenerated]
		get
		{
			return uEGUHnxvvic;
		}
		[CompilerGenerated]
		set
		{
			uEGUHnxvvic = value;
		}
	}

	public int SelectedRightTabIndex
	{
		get
		{
			return i8UUHsgxrNw;
		}
		set
		{
			i8UUHsgxrNw = value;
			OnPropertyChanged("SelectedRightTabIndex");
			UpdateCanvas();
		}
	}

	public ShearWallSegment SelectedSegment
	{
		get
		{
			return (ShearWallSegment)KAHUHMuStTQ;
		}
		set
		{
			if (KAHUHMuStTQ != null)
			{
				((ObservableObject)KAHUHMuStTQ).PropertyChanged -= Py5UsH8VkPs;
			}
			KAHUHMuStTQ = value;
			if (KAHUHMuStTQ != null)
			{
				((ObservableObject)KAHUHMuStTQ).PropertyChanged += Py5UsH8VkPs;
				if (!string.IsNullOrEmpty(((ShearWallSegment)KAHUHMuStTQ).Name))
				{
					((ShearWallDetailModel)W7DUsEwp8BL).SelectedElevationSegmentName = ((ShearWallSegment)KAHUHMuStTQ).Name;
					OnPropertyChanged("SelectedElevationSegmentName");
				}
			}
			OnPropertyChanged("SelectedSegment");
			UpdateCanvas();
		}
	}

	public string HighlightedZoneId
	{
		get
		{
			return l9oUH969YHN;
		}
		set
		{
			l9oUH969YHN = value;
			OnPropertyChanged("HighlightedZoneId");
			UpdateCanvas();
		}
	}

	public ShearWallStory SelectedStory
	{
		get
		{
			return cG9UHxAN1Py;
		}
		set
		{
			cG9UHxAN1Py = value;
			OnPropertyChanged("SelectedStory");
			u3fUsU4RNkE();
			UpdateCanvas(refreshGridData: true);
		}
	}

	public bool IsSettingsOpen
	{
		get
		{
			return mruUHmo4AKj;
		}
		set
		{
			mruUHmo4AKj = value;
			OnPropertyChanged("IsSettingsOpen");
		}
	}

	public ObservableCollection<string> AvailableRebarParameters
	{
		get
		{
			return H0HUHjhb5HP;
		}
		set
		{
			H0HUHjhb5HP = value;
			OnPropertyChanged("AvailableRebarParameters");
		}
	}

	public string SelectedLevelParameter
	{
		get
		{
			return ((ShearWallDetailModel)W7DUsEwp8BL)?.SelectedLevelParameter;
		}
		set
		{
			if (W7DUsEwp8BL != null)
			{
				((ShearWallDetailModel)W7DUsEwp8BL).SelectedLevelParameter = value;
				OnPropertyChanged("SelectedLevelParameter");
			}
		}
	}

	public string SelectedQuantityParameter
	{
		get
		{
			return ((ShearWallDetailModel)W7DUsEwp8BL)?.SelectedQuantityParameter;
		}
		set
		{
			if (W7DUsEwp8BL != null)
			{
				((ShearWallDetailModel)W7DUsEwp8BL).SelectedQuantityParameter = value;
				OnPropertyChanged("SelectedQuantityParameter");
			}
		}
	}

	public string SelectedElevationSegmentName
	{
		get
		{
			return ((ShearWallDetailModel)W7DUsEwp8BL)?.SelectedElevationSegmentName;
		}
		set
		{
			if (W7DUsEwp8BL == null || !(((ShearWallDetailModel)W7DUsEwp8BL).SelectedElevationSegmentName != value))
			{
				return;
			}
			((ShearWallDetailModel)W7DUsEwp8BL).SelectedElevationSegmentName = value;
			OnPropertyChanged("SelectedElevationSegmentName");
			if (cG9UHxAN1Py != null && !string.IsNullOrEmpty(value))
			{
				ShearWallSegment shearWallSegment2 = cG9UHxAN1Py.Segments.FirstOrDefault((ShearWallSegment s) => s.Name == value);
				if (shearWallSegment2 != null && KAHUHMuStTQ != shearWallSegment2)
				{
					SelectedSegment = shearWallSegment2;
				}
			}
			bBNUs6XmBHt();
		}
	}

	public ObservableCollection<ShearWallSegment> CurrentSegments
	{
		get
		{
			if (r5EUHNKYHrk == null)
			{
				r5EUHNKYHrk = new ObservableCollection<ShearWallSegment>();
				u3fUsU4RNkE();
			}
			return r5EUHNKYHrk;
		}
	}

	public WallStirrupConfig SelectedStirrup
	{
		get
		{
			return zOyUHcZuZ73;
		}
		set
		{
			zOyUHcZuZ73 = value;
			OnPropertyChanged("SelectedStirrup");
			UpdateCanvas(refreshGridData: true);
		}
	}

	public bool ShowElevationVertBars
	{
		get
		{
			return VGCUHTtTu4p;
		}
		set
		{
			if (VGCUHTtTu4p != value)
			{
				VGCUHTtTu4p = value;
				OnPropertyChanged("ShowElevationVertBars");
				bBNUs6XmBHt();
			}
		}
	}

	public bool ShowElevationDiagBars
	{
		get
		{
			return j6wUH369iUm;
		}
		set
		{
			if (j6wUH369iUm != value)
			{
				j6wUH369iUm = value;
				OnPropertyChanged("ShowElevationDiagBars");
				bBNUs6XmBHt();
			}
		}
	}

	public bool ShowElevationTies
	{
		get
		{
			return KegUHZfNc0q;
		}
		set
		{
			if (KegUHZfNc0q != value)
			{
				KegUHZfNc0q = value;
				OnPropertyChanged("ShowElevationTies");
				bBNUs6XmBHt();
			}
		}
	}

	public bool ShowElevationWebHoriz
	{
		get
		{
			return grgUHPttaSY;
		}
		set
		{
			if (grgUHPttaSY != value)
			{
				grgUHPttaSY = value;
				OnPropertyChanged("ShowElevationWebHoriz");
				bBNUs6XmBHt();
			}
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return PRFUHRewUF0;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return vLQUHJlDfLl;
		}
	}

	public ICommand SaveConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return sevUHD60T7U;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return uNPUHbCJgBE;
		}
	}

	public ICommand OpenConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return pKsUHv9UbBd;
		}
	}

	public ICommand OpenGeneralSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return Pc1UHBSdBYf;
		}
	}

	public ICommand ApplyQuickLayoutCommand
	{
		[CompilerGenerated]
		get
		{
			return JGIUHGisKbd;
		}
	}

	public ICommand CheckAllQuickWallsCommand
	{
		[CompilerGenerated]
		get
		{
			return qelUHh8HMyn;
		}
	}

	public ICommand UncheckAllQuickWallsCommand
	{
		[CompilerGenerated]
		get
		{
			return k80UHwyHVJ3;
		}
	}

	public ICommand ClearTableDataCommand
	{
		[CompilerGenerated]
		get
		{
			return klNUHQPXURy;
		}
	}

	public ICommand CopySegmentConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return bAuUH6xwi2b;
		}
	}

	public ICommand PasteSegmentConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return SAqUHr5m3gd;
		}
	}

	public ICommand ClearSegmentConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return sqBUHXBQIDZ;
		}
	}

	public ICommand CloseQuickLayoutCommand
	{
		[CompilerGenerated]
		get
		{
			return MfCUH03RLac;
		}
	}

	public int SelectedLeftTabIndex
	{
		get
		{
			return bTYUH2fogUl;
		}
		set
		{
			bTYUH2fogUl = value;
			OnPropertyChanged("SelectedLeftTabIndex");
		}
	}

	public bool IsQuickLayoutOpen
	{
		get
		{
			return iUPUHflOQon;
		}
		set
		{
			iUPUHflOQon = value;
			if (value)
			{
				Y4pUsZcbK9K();
			}
			OnPropertyChanged("IsQuickLayoutOpen");
		}
	}

	public bool IsQuickLcRatioMode
	{
		get
		{
			return GinUHID94IO;
		}
		set
		{
			GinUHID94IO = value;
			OnPropertyChanged("IsQuickLcRatioMode");
			OnPropertyChanged("IsQuickLcFixedMode");
		}
	}

	public bool IsQuickLcFixedMode
	{
		get
		{
			return !GinUHID94IO;
		}
		set
		{
			GinUHID94IO = !value;
			OnPropertyChanged("IsQuickLcFixedMode");
			OnPropertyChanged("IsQuickLcRatioMode");
		}
	}

	public double QuickLcRatio
	{
		get
		{
			return HelUHyyyIY2;
		}
		set
		{
			HelUHyyyIY2 = value;
			OnPropertyChanged("QuickLcRatio");
		}
	}

	public double QuickLcFixed
	{
		get
		{
			return eMDUHSNEbHY;
		}
		set
		{
			eMDUHSNEbHY = value;
			OnPropertyChanged("QuickLcFixed");
		}
	}

	public double? QuickLc
	{
		get
		{
			return zr2UHWyGGEC;
		}
		set
		{
			zr2UHWyGGEC = value;
			OnPropertyChanged("QuickLc");
		}
	}

	public int? QuickBdQty
	{
		get
		{
			return w6DUH8xjw6J;
		}
		set
		{
			w6DUH8xjw6J = value;
			OnPropertyChanged("QuickBdQty");
		}
	}

	public int? QuickWebQty
	{
		get
		{
			return LtxUH5XUQaA;
		}
		set
		{
			LtxUH5XUQaA = value;
			OnPropertyChanged("QuickWebQty");
		}
	}

	public bool QuickApplyToAllStories
	{
		get
		{
			return CcEUHuqg7Iu;
		}
		set
		{
			CcEUHuqg7Iu = value;
			OnPropertyChanged("QuickApplyToAllStories");
		}
	}

	public ObservableCollection<ShearWallSelectableItem> QuickWallNames
	{
		[CompilerGenerated]
		get
		{
			return NH9UH1p9iEj;
		}
		[CompilerGenerated]
		set
		{
			NH9UH1p9iEj = value;
		}
	}

	public event Action On3DSceneNeedsUpdate
	{
		[CompilerGenerated]
		add
		{
			Action action = la5UHHC5ZSX;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref la5UHHC5ZSX, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = la5UHHC5ZSX;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref la5UHHC5ZSX, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void tkPUssMephs(double double_7, double double_8)
	{
		if (double_7 > 100.0 && !(double_8 <= 100.0))
		{
			TJ2UHiUwMrN = double_7;
			bqTUHeTEjY2 = double_8;
		}
	}

	private void Py5UsH8VkPs(object sender, PropertyChangedEventArgs e)
	{
		if (!TyIUH74Q8t6 && (e.PropertyName == "CustomLcStart" || e.PropertyName == "CustomLcEnd" || e.PropertyName == "CustomLcMidLeft" || e.PropertyName == "CustomLcMidRight" || e.PropertyName == "LcStartInput" || e.PropertyName == "LcEndInput" || e.PropertyName == "LcMidLeftInput" || e.PropertyName == "LcMidRightInput" || e.PropertyName == "Web1Input" || e.PropertyName == "Web2Input" || e.PropertyName == "Web3Input"))
		{
			UpdateCanvas(refreshGridData: true);
		}
	}

	private void u3fUsU4RNkE()
	{
		if (r5EUHNKYHrk == null)
		{
			r5EUHNKYHrk = new ObservableCollection<ShearWallSegment>();
		}
		r5EUHNKYHrk.Clear();
		if (cG9UHxAN1Py != null)
		{
			foreach (ShearWallSegment segment in cG9UHxAN1Py.Segments)
			{
				r5EUHNKYHrk.Add(segment);
			}
		}
		OnPropertyChanged("CurrentSegments");
		if (r5EUHNKYHrk.Count > 0)
		{
			string P8SZSzL1g6G = SelectedSegment?.Name;
			ShearWallSegment selectedSegment = r5EUHNKYHrk.FirstOrDefault((ShearWallSegment s) => s.Name == P8SZSzL1g6G) ?? r5EUHNKYHrk[0];
			SelectedSegment = selectedSegment;
		}
	}

	public ShearWallDetailingViewModel(Document document_1, ShearWallDetailModel shearWallDetailModel_0)
	{
		wVxUsKXUUdS = document_1;
		W7DUsEwp8BL = shearWallDetailModel_0;
		zVOUsod9yot = Dispatcher.CurrentDispatcher;
		foreach (ShearWallStory story in ((ShearWallDetailModel)W7DUsEwp8BL).Stories)
		{
			List<ShearWallSegment> list = ShearWallTopologyHelper.Jrfn7zvmXJG(story.Segments.ToList());
			story.Segments.Clear();
			foreach (ShearWallSegment item in list)
			{
				story.Segments.Add(item);
			}
			List<ShearWallTopologySegment> source = (story.CachedTopology = ShearWallTopologyHelper.di6nOsiKRJ6(story));
			foreach (ShearWallSegment vsMZykTUb4T in story.Segments)
			{
				ShearWallTopologySegment shearWallTopologySegment = source.FirstOrDefault((ShearWallTopologySegment w) => w.Segment == vsMZykTUb4T);
				if (shearWallTopologySegment != null)
				{
					vsMZykTUb4T.HasMidConns = shearWallTopologySegment.MidConns.Count > 0;
				}
				vsMZykTUb4T.PropertyChanged += GEBUsCxIXdk;
			}
		}
		PRFUHRewUF0 = new BeamRelayCommand((object object_4) =>
		{
			ExecuteApply(object_4 as Window);
		});
		vLQUHJlDfLl = new BeamRelayCommand((object p) =>
		{
			(p as Window)?.Close();
		});
		sevUHD60T7U = new BeamRelayCommand((object object_4) =>
		{
			wwyUsDYjpDS();
		});
		uNPUHbCJgBE = new BeamRelayCommand((object object_4) =>
		{
			MmRUsRrDoy5();
		});
		pKsUHv9UbBd = new BeamRelayCommand((object object_4) =>
		{
			YVgUsJRvnt1();
		});
		Pc1UHBSdBYf = new BeamRelayCommand((object object_4) =>
		{
			SelectedLeftTabIndex = ((SelectedLeftTabIndex == 0) ? 1 : 0);
		});
		JGIUHGisKbd = new BeamRelayCommand((object object_4) =>
		{
			WrhUsPXkKOa();
		});
		MfCUH03RLac = new BeamRelayCommand((object object_4) =>
		{
			IsQuickLayoutOpen = false;
		});
		qelUHh8HMyn = new BeamRelayCommand((object object_4) =>
		{
			foreach (ShearWallSelectableItem quickWallName in QuickWallNames)
			{
				quickWallName.IsSelected = true;
			}
		});
		k80UHwyHVJ3 = new BeamRelayCommand((object object_4) =>
		{
			foreach (ShearWallSelectableItem quickWallName2 in QuickWallNames)
			{
				quickWallName2.IsSelected = false;
			}
		});
		klNUHQPXURy = new BeamRelayCommand((object object_4) =>
		{
			S0AUsBux1L9();
		});
		bAuUH6xwi2b = new BeamRelayCommand((object object_4) =>
		{
			qJkUsGum3yn(object_4 as ShearWallSegment);
		});
		SAqUHr5m3gd = new BeamRelayCommand((object object_4) =>
		{
			XtVUshKWJJ4(object_4 as ShearWallSegment);
		});
		sqBUHXBQIDZ = new BeamRelayCommand((object object_4) =>
		{
			c7kUswujrsn(object_4 as ShearWallSegment);
		});
		A8KUsl9j6rM();
		EoxUsbURl9B();
		vnuUsvKccuu();
		((ObservableObject)W7DUsEwp8BL).PropertyChanged += gTZUsiMQ8UF;
		mdFUse6E0rU();
		UpdateCanvas(refreshGridData: true);
	}

	public void TfYUsLcVZXA(Dispatcher dispatcher_1)
	{
		zVOUsod9yot = dispatcher_1;
	}

	private void GEBUsCxIXdk(object sender, PropertyChangedEventArgs e)
	{
		if (!TyIUH74Q8t6 && sender is ShearWallSegment yxOT5wnOTfOTCh0IgV7q_ && Enumerable.Contains(new string[11]
		{
			"CustomLcStart", "CustomLcEnd", "CustomLcMidLeft", "CustomLcMidRight", "LcStartInput", "LcEndInput", "LcMidLeftInput", "LcMidRightInput", "Web1Input", "Web2Input",
			"Web3Input"
		}, e.PropertyName))
		{
			lY4UsQBwky8(yxOT5wnOTfOTCh0IgV7q_);
			UpdateCanvas(refreshGridData: true);
		}
	}

	private void gTZUsiMQ8UF(object sender, PropertyChangedEventArgs e)
	{
		UpdateCanvas(refreshGridData: true);
	}

	private void mdFUse6E0rU()
	{
		if (wVxUsKXUUdS == null)
		{
			return;
		}
		AvailableRebarParameters.Clear();
		List<string> list = new List<string> { "", "Comments", "Partition", "Mark", "Image", "Schedule Level" };
		HashSet<string> hashSet = new HashSet<string>(list);
		foreach (string item in list)
		{
			AvailableRebarParameters.Add(item);
		}
		try
		{
			if (new FilteredElementCollector(wVxUsKXUUdS).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().FirstElement() is Rebar rebar)
			{
				{
					foreach (Parameter parameter in rebar.Parameters)
					{
						if (!parameter.IsReadOnly && parameter.Definition != null)
						{
							string name = parameter.Definition.Name;
							if (!hashSet.Contains(name))
							{
								AvailableRebarParameters.Add(name);
								hashSet.Add(name);
							}
						}
					}
					return;
				}
			}
			DefinitionBindingMapIterator definitionBindingMapIterator = wVxUsKXUUdS.ParameterBindings.ForwardIterator();
			while (definitionBindingMapIterator.MoveNext())
			{
				Definition key = definitionBindingMapIterator.Key;
				if (!(definitionBindingMapIterator.Current is ElementBinding { Categories: not null } elementBinding))
				{
					continue;
				}
				bool flag = false;
				foreach (Category category in elementBinding.Categories)
				{
					if (category != null && category.Id.bqynAg4Pog4() == -2009000)
					{
						flag = true;
						break;
					}
				}
				if (flag && !hashSet.Contains(key.Name))
				{
					AvailableRebarParameters.Add(key.Name);
					hashSet.Add(key.Name);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void A8KUsl9j6rM()
	{
		List<RebarBarTypeItem> list = (from x in (from RebarBarType x in new FilteredElementCollector(wVxUsKXUUdS).OfClass(typeof(RebarBarType))
				orderby x.Name
				select x).ToList()
			select new RebarBarTypeItem
			{
				Id = x.Id,
				Name = x.Name,
				BarModelDiameter = x.BarModelDiameter,
				RawType = x
			}).ToList();
		((ShearWallDetailModel)W7DUsEwp8BL).AvailableBarTypes.Clear();
		foreach (RebarBarTypeItem item3 in list)
		{
			((ShearWallDetailModel)W7DUsEwp8BL).AvailableBarTypes.Add(item3);
		}
		RebarBarTypeItem rebarBarTypeItem2 = list.FirstOrDefault((RebarBarTypeItem x) => x.Name.Contains("D16")) ?? list.FirstOrDefault();
		RebarBarTypeItem rebarBarTypeItem3 = list.FirstOrDefault((RebarBarTypeItem x) => x.Name.Contains("D10")) ?? list.FirstOrDefault();
		RebarBarTypeItem webVertBar = list.FirstOrDefault((RebarBarTypeItem x) => x.Name.Contains("D12")) ?? list.FirstOrDefault();
		RebarBarTypeItem webHorizBar = list.FirstOrDefault((RebarBarTypeItem x) => x.Name.Contains("D10")) ?? list.FirstOrDefault();
		RebarBarTypeItem webCrossTieBar = list.FirstOrDefault((RebarBarTypeItem x) => x.Name.Contains("D8") || x.Name.Contains("D10")) ?? list.FirstOrDefault();
		RebarBarTypeItem diagonalMainBar = list.FirstOrDefault((RebarBarTypeItem x) => x.Name.Contains("D20") || x.Name.Contains("D16")) ?? rebarBarTypeItem2;
		RebarBarTypeItem diagonalTieBar = list.FirstOrDefault((RebarBarTypeItem x) => x.Name.Contains("D8") || x.Name.Contains("D6")) ?? rebarBarTypeItem3;
		List<RebarHookTypeItem> list2 = (from x in (from RebarHookType x in new FilteredElementCollector(wVxUsKXUUdS).OfClass(typeof(RebarHookType))
				where x.Style == RebarStyle.StirrupTie
				orderby x.Name
				select x).ToList()
			select new RebarHookTypeItem
			{
				Id = x.Id,
				Name = x.Name,
				RawType = x
			}).ToList();
		((ShearWallDetailModel)W7DUsEwp8BL).AvailableHookTypes.Clear();
		foreach (RebarHookTypeItem item4 in list2)
		{
			((ShearWallDetailModel)W7DUsEwp8BL).AvailableHookTypes.Add(item4);
		}
		RebarHookTypeItem rebarHookTypeItem2 = list2.FirstOrDefault((RebarHookTypeItem x) => x.Name.Contains("135")) ?? list2.FirstOrDefault();
		((ShearWallDetailModel)W7DUsEwp8BL).DiagonalMainBar = diagonalMainBar;
		((ShearWallDetailModel)W7DUsEwp8BL).DiagonalTieBar = diagonalTieBar;
		((ShearWallDetailModel)W7DUsEwp8BL).DiagonalTieHook = rebarHookTypeItem2;
		((ShearWallDetailModel)W7DUsEwp8BL).DiagonalTieSpacing = 100.0;
		((ShearWallDetailModel)W7DUsEwp8BL).CouplingBeamType = CouplingBeamDiagonalType.FullCrossCages;
		((ShearWallDetailModel)W7DUsEwp8BL).HasBottomCornerRebar = true;
		((ShearWallDetailModel)W7DUsEwp8BL).BdTieHook = rebarHookTypeItem2;
		((ShearWallDetailModel)W7DUsEwp8BL).WebHorizHook = rebarHookTypeItem2;
		((ShearWallDetailModel)W7DUsEwp8BL).WebCrossTieBar = webCrossTieBar;
		((ShearWallDetailModel)W7DUsEwp8BL).WebCrossTieSpacing = 400.0;
		foreach (ShearWallStory story in ((ShearWallDetailModel)W7DUsEwp8BL).Stories)
		{
			story.BdVertBar = rebarBarTypeItem2;
			story.BdTieBar = rebarBarTypeItem3;
			story.WebVertBar = webVertBar;
			story.WebHorizBar = webHorizBar;
			story.WebCrossTieBar = webCrossTieBar;
			story.BdTieHook = rebarHookTypeItem2;
			story.WebHorizHook = rebarHookTypeItem2;
			story.DiagonalMainBar = diagonalMainBar;
			story.DiagonalTieBar = diagonalTieBar;
			story.DiagonalTieHook = rebarHookTypeItem2;
			story.DiagonalTieSpacing = 100.0;
			story.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				UpdateCanvas();
			};
			WallMainRebarConfig item = new WallMainRebarConfig
			{
				StoryIndex = story.Index,
				StoryName = story.LevelName
			};
			((ShearWallDetailModel)W7DUsEwp8BL).MainRebarList.Add(item);
			WallStirrupConfig item2 = new WallStirrupConfig
			{
				StoryIndex = story.Index,
				StoryName = story.LevelName
			};
			((ShearWallDetailModel)W7DUsEwp8BL).StirrupList.Add(item2);
		}
		SelectedStory = ((ShearWallDetailModel)W7DUsEwp8BL).Stories.FirstOrDefault();
		SelectedStirrup = ((ShearWallDetailModel)W7DUsEwp8BL).StirrupList.FirstOrDefault();
	}

	public void UpdateCanvas(bool refreshGridData = false)
	{
		Dispatcher val = zVOUsod9yot ?? Dispatcher.CurrentDispatcher;
		Action action = () =>
		{
			try
			{
				try
				{
					File.WriteAllText("F:\\00_HtCode\\UpdateCanvas_log.txt", "UpdateCanvas runs. StoryCount: " + ((ShearWallDetailModel)W7DUsEwp8BL).Stories.Count + ", SelectedStory: " + ((SelectedStory != null) ? SelectedStory.LevelName : "null"));
				}
				catch
				{
				}
				try
				{
					File.WriteAllText("C:\\Users\\trait\\.gemini\\antigravity\\UpdateCanvas_log.txt", "UpdateCanvas runs. StoryCount: " + ((ShearWallDetailModel)W7DUsEwp8BL).Stories.Count + ", SelectedStory: " + ((SelectedStory != null) ? SelectedStory.LevelName : "null"));
				}
				catch
				{
				}
				try
				{
					File.AppendAllText("F:\\00_HtCode\\UpdateCanvas_log.txt", "\nCheckpoint 1: Clear collections");
				}
				catch
				{
				}
				SectionLines.Clear();
				SectionShapes.Clear();
				SectionTexts.Clear();
				if (((ShearWallDetailModel)W7DUsEwp8BL).Stories.Count != 0)
				{
					if (refreshGridData)
					{
						try
						{
							File.AppendAllText("F:\\00_HtCode\\UpdateCanvas_log.txt", "\nCheckpoint 2: Refreshing grid data");
						}
						catch
						{
						}
						bool tyIUH74Q8t = TyIUH74Q8t6;
						TyIUH74Q8t6 = true;
						try
						{
							vnuUsvKccuu();
							foreach (ShearWallStory story in ((ShearWallDetailModel)W7DUsEwp8BL).Stories)
							{
								foreach (ShearWallSegment segment in story.Segments)
								{
									segment.hWAnOR6dFyI();
								}
							}
						}
						finally
						{
							TyIUH74Q8t6 = tyIUH74Q8t;
						}
					}
					try
					{
						File.AppendAllText("F:\\00_HtCode\\UpdateCanvas_log.txt", "\nCheckpoint 3: Call DrawSection and DrawElevation");
					}
					catch
					{
					}
					DrawSection(SelectedStory?.Index ?? 0);
					bBNUs6XmBHt();
					la5UHHC5ZSX?.Invoke();
					try
					{
						File.AppendAllText("F:\\00_HtCode\\UpdateCanvas_log.txt", "\nDrawSection finished. Lines: " + SectionLines.Count + ", Shapes: " + SectionShapes.Count + ", Texts: " + SectionTexts.Count);
					}
					catch
					{
					}
					try
					{
						File.AppendAllText("C:\\Users\\trait\\.gemini\\antigravity\\UpdateCanvas_log.txt", "\nDrawSection finished. Lines: " + SectionLines.Count + ", Shapes: " + SectionShapes.Count + ", Texts: " + SectionTexts.Count);
						return;
					}
					catch
					{
						return;
					}
				}
			}
			catch (Exception ex)
			{
				try
				{
					File.AppendAllText("F:\\00_HtCode\\UpdateCanvas_log.txt", "\nException: " + ex.ToString());
				}
				catch
				{
				}
				try
				{
					File.AppendAllText("C:\\Users\\trait\\.gemini\\antigravity\\UpdateCanvas_log.txt", "\nException: " + ex.ToString());
				}
				catch
				{
				}
			}
		};
		val.BeginInvoke((Delegate)action, (DispatcherPriority)4, Array.Empty<object>());
	}

	private void DrawSection(int storyIndex)
	{
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_082c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_095e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			File.AppendAllText("F:\\00_HtCode\\UpdateCanvas_log.txt", "\nDrawSection: Check index");
		}
		catch
		{
		}
		if (storyIndex < 0 || storyIndex >= ((ShearWallDetailModel)W7DUsEwp8BL).Stories.Count)
		{
			return;
		}
		ShearWallStory shearWallStory2 = ((ShearWallDetailModel)W7DUsEwp8BL).Stories[storyIndex];
		try
		{
			File.AppendAllText("F:\\00_HtCode\\UpdateCanvas_log.txt", "\nDrawSection: Get outline");
		}
		catch
		{
		}
		ShearWallBoundingBox shearWallBoundingBox = shearWallStory2.rMMnOEl0pai();
		if (shearWallStory2.Segments.Count == 0 || shearWallBoundingBox == null)
		{
			return;
		}
		double num = ((TJ2UHiUwMrN <= 100.0) ? 900.0 : TJ2UHiUwMrN);
		double num2 = ((bqTUHeTEjY2 <= 100.0) ? 600.0 : bqTUHeTEjY2);
		double num3 = 75.0;
		double num4 = double.MaxValue;
		double num5 = double.MinValue;
		double num6 = double.MaxValue;
		double num7 = double.MinValue;
		foreach (ShearWallSegment segment in shearWallStory2.Segments)
		{
			double num8 = segment.Thickness / 2.0;
			num4 = Math.Min(num4, Math.Min(segment.StartPoint.X, segment.EndPoint.X) - num8);
			num5 = Math.Max(num5, Math.Max(segment.StartPoint.X, segment.EndPoint.X) + num8);
			num6 = Math.Min(num6, Math.Min(segment.StartPoint.Y, segment.EndPoint.Y) - num8);
			num7 = Math.Max(num7, Math.Max(segment.StartPoint.Y, segment.EndPoint.Y) + num8);
		}
		double num9 = num5 - num4;
		double num10 = num7 - num6;
		if (!(num9 >= 0.001))
		{
			num9 = 1.0;
		}
		if (!(num10 >= 0.001))
		{
			num10 = 1.0;
		}
		double num11 = Math.Max(100.0, num - 2.0 * num3);
		double num12 = Math.Max(100.0, num2 - 2.0 * num3);
		double num13 = num11 / num9;
		double num14 = num12 / num10;
		if (double.IsNaN(num13) || double.IsInfinity(num13) || num13 <= 0.0)
		{
			num13 = 1.0;
		}
		if (double.IsNaN(num14) || double.IsInfinity(num14) || num14 <= 0.0)
		{
			num14 = 1.0;
		}
		double aKGZyt33tB9 = Math.Min(num13, num14);
		if (double.IsNaN(aKGZyt33tB9) || double.IsInfinity(aKGZyt33tB9) || aKGZyt33tB9 <= 0.0)
		{
			aKGZyt33tB9 = 1.0;
		}
		double num15 = (num4 + num5) * 0.5;
		double num16 = (num6 + num7) * 0.5;
		double H3nZyz3ylU8 = num * 0.5 - num15 * aKGZyt33tB9;
		double d3MZSV6y1nE = num2 * 0.5 + num16 * aKGZyt33tB9;
		if (double.IsNaN(H3nZyz3ylU8) || double.IsInfinity(H3nZyz3ylU8))
		{
			H3nZyz3ylU8 = 0.0;
		}
		if (double.IsNaN(d3MZSV6y1nE) || double.IsInfinity(d3MZSV6y1nE))
		{
			d3MZSV6y1nE = 0.0;
		}
		AlEUHUA7D8G = aKGZyt33tB9;
		ukFUHLIIcUO = H3nZyz3ylU8;
		GMTUHCXbHuS = d3MZSV6y1nE;
		Func<XYZ, Point> func = (XYZ p) =>
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			return new Point(p.X * aKGZyt33tB9 + H3nZyz3ylU8, (0.0 - p.Y) * aKGZyt33tB9 + d3MZSV6y1nE);
		};
		try
		{
			File.AppendAllText("F:\\00_HtCode\\UpdateCanvas_log.txt", "\nDrawSection: Clear elements and update dynamic topology");
		}
		catch
		{
		}
		SectionShapes.Clear();
		SectionLines.Clear();
		List<ShearWallSegment> segments = shearWallStory2.Segments;
		if (segments.Count == 0)
		{
			return;
		}
		ShearWallTopologyHelper.n4hnOH759TM(shearWallStory2);
		List<ShearWallTopologySegment> cachedTopology = shearWallStory2.CachedTopology;
		try
		{
			File.AppendAllText("F:\\00_HtCode\\UpdateCanvas_log.txt", "\nDrawSection: Create path geometries");
		}
		catch
		{
		}
		List<PathGeometry> list = new List<PathGeometry>();
		foreach (ShearWallSegment HiZZSHan7i5 in segments)
		{
			double thickness = HiZZSHan7i5.Thickness;
			XYZ xYZ = HiZZSHan7i5.EndPoint - HiZZSHan7i5.StartPoint;
			if (!(xYZ.GetLength() < 0.001))
			{
				XYZ xYZ2 = xYZ.Normalize();
				XYZ xYZ3 = new XYZ(0.0 - xYZ2.Y, xYZ2.X, 0.0);
				double num17 = thickness / 2.0;
				ShearWallTopologySegment shearWallTopologySegment = cachedTopology.FirstOrDefault((ShearWallTopologySegment w) => w.Segment == HiZZSHan7i5);
				XYZ xYZ4 = ((shearWallTopologySegment != null) ? shearWallTopologySegment.PhysStart : HiZZSHan7i5.StartPoint);
				XYZ xYZ5 = ((shearWallTopologySegment == null) ? HiZZSHan7i5.EndPoint : shearWallTopologySegment.PhysEnd);
				XYZ arg = xYZ4 + xYZ3 * num17;
				XYZ arg2 = xYZ5 + xYZ3 * num17;
				XYZ arg3 = xYZ5 - xYZ3 * num17;
				XYZ arg4 = xYZ4 - xYZ3 * num17;
				PathGeometry pathGeometry = new PathGeometry();
				PathFigure pathFigure = new PathFigure
				{
					StartPoint = func(arg),
					IsClosed = true
				};
				pathFigure.Segments.Add(new System.Windows.Media.LineSegment(func(arg2), isStroked: true));
				pathFigure.Segments.Add(new System.Windows.Media.LineSegment(func(arg3), isStroked: true));
				pathFigure.Segments.Add(new System.Windows.Media.LineSegment(func(arg4), isStroked: true));
				pathGeometry.Figures.Add(pathFigure);
				list.Add(pathGeometry);
			}
		}
		Geometry geometry = null;
		foreach (PathGeometry item2 in list)
		{
			geometry = ((geometry == null) ? item2 : Geometry.Combine(geometry, item2, GeometryCombineMode.Union, null));
		}
		List<PathGeometry> list2 = new List<PathGeometry>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (ShearWallSegment HbMZSLyolTB in segments)
		{
			if (HbMZSLyolTB.Openings == null || HbMZSLyolTB.Openings.Count == 0)
			{
				continue;
			}
			int item = (HbMZSLyolTB.IsSubSegment ? HbMZSLyolTB.ParentWallId : HbMZSLyolTB.Id);
			if (hashSet.Contains(item))
			{
				continue;
			}
			hashSet.Add(item);
			XYZ startPoint;
			XYZ endPoint;
			if (!HbMZSLyolTB.IsSubSegment)
			{
				startPoint = HbMZSLyolTB.StartPoint;
				endPoint = HbMZSLyolTB.EndPoint;
			}
			else
			{
				List<ShearWallSegment> source = (from s in segments.Where((ShearWallSegment s) =>
					{
						if (s.ParentWallId != 0 && s.ParentWallId == HbMZSLyolTB.ParentWallId)
						{
							return true;
						}
						return !string.IsNullOrEmpty(s.ParentWallName) && s.ParentWallName == HbMZSLyolTB.ParentWallName;
					})
					orderby s.SubSegmentIndex
					select s).ToList();
				startPoint = source.First().StartPoint;
				endPoint = source.Last().EndPoint;
			}
			XYZ xYZ6 = endPoint - startPoint;
			if (xYZ6.GetLength() < 0.001)
			{
				continue;
			}
			XYZ xYZ7 = xYZ6.Normalize();
			XYZ xYZ8 = new XYZ(0.0 - xYZ7.Y, xYZ7.X, 0.0);
			double num18 = HbMZSLyolTB.Thickness / 2.0;
			double num19 = num18 + 0.08;
			foreach (ShearWallOpening opening in HbMZSLyolTB.Openings)
			{
				if (!(opening.OffsetZ > 1500.0))
				{
					double num20 = opening.OffsetX.UkxndTOb2wG();
					double num21 = (opening.OffsetX + opening.Width).UkxndTOb2wG();
					XYZ arg5 = startPoint + xYZ7 * num20 + xYZ8 * num19;
					XYZ arg6 = startPoint + xYZ7 * num21 + xYZ8 * num19;
					XYZ arg7 = startPoint + xYZ7 * num21 - xYZ8 * num19;
					XYZ arg8 = startPoint + xYZ7 * num20 - xYZ8 * num19;
					PathGeometry pathGeometry2 = new PathGeometry();
					PathFigure pathFigure2 = new PathFigure
					{
						StartPoint = func(arg5),
						IsClosed = true
					};
					pathFigure2.Segments.Add(new System.Windows.Media.LineSegment(func(arg6), isStroked: true));
					pathFigure2.Segments.Add(new System.Windows.Media.LineSegment(func(arg7), isStroked: true));
					pathFigure2.Segments.Add(new System.Windows.Media.LineSegment(func(arg8), isStroked: true));
					pathGeometry2.Figures.Add(pathFigure2);
					list2.Add(pathGeometry2);
					PathGeometry pathGeometry3 = new PathGeometry();
					PathFigure pathFigure3 = new PathFigure
					{
						StartPoint = func(startPoint + xYZ7 * num20 + xYZ8 * num18),
						IsClosed = true
					};
					pathFigure3.Segments.Add(new System.Windows.Media.LineSegment(func(startPoint + xYZ7 * num21 + xYZ8 * num18), isStroked: true));
					pathFigure3.Segments.Add(new System.Windows.Media.LineSegment(func(startPoint + xYZ7 * num21 - xYZ8 * num18), isStroked: true));
					pathFigure3.Segments.Add(new System.Windows.Media.LineSegment(func(startPoint + xYZ7 * num20 - xYZ8 * num18), isStroked: true));
					pathGeometry3.Figures.Add(pathFigure3);
					SectionShapes.Add(new PreviewShapeItem
					{
						Points = pathGeometry3.ToString(CultureInfo.InvariantCulture),
						Stroke = "#F59E0B",
						Thickness = 1.0,
						Fill = "#10F59E0B"
					});
				}
			}
		}
		if (geometry != null)
		{
			foreach (PathGeometry item3 in list2)
			{
				geometry = Geometry.Combine(geometry, item3, GeometryCombineMode.Exclude, null);
			}
			SectionShapes.Add(new PreviewShapeItem
			{
				Points = geometry.ToString(CultureInfo.InvariantCulture),
				Stroke = "#CFD8DC",
				Thickness = 0.8,
				Fill = "Transparent"
			});
		}
		if (SelectedSegment != null)
		{
			double thickness2 = SelectedSegment.Thickness;
			XYZ xYZ9 = SelectedSegment.EndPoint - SelectedSegment.StartPoint;
			if (xYZ9.GetLength() >= 0.001)
			{
				XYZ xYZ10 = xYZ9.Normalize();
				XYZ xYZ11 = new XYZ(0.0 - xYZ10.Y, xYZ10.X, 0.0);
				double num22 = thickness2 / 2.0;
				ShearWallTopologySegment shearWallTopologySegment2 = cachedTopology.FirstOrDefault((ShearWallTopologySegment w) => w.Segment == SelectedSegment);
				XYZ xYZ12 = ((shearWallTopologySegment2 != null) ? shearWallTopologySegment2.PhysStart : SelectedSegment.StartPoint);
				XYZ xYZ13 = ((shearWallTopologySegment2 != null) ? shearWallTopologySegment2.PhysEnd : SelectedSegment.EndPoint);
				XYZ arg9 = xYZ12 + xYZ11 * num22;
				XYZ arg10 = xYZ13 + xYZ11 * num22;
				XYZ arg11 = xYZ13 - xYZ11 * num22;
				XYZ arg12 = xYZ12 - xYZ11 * num22;
				PathGeometry pathGeometry4 = new PathGeometry();
				PathFigure pathFigure4 = new PathFigure
				{
					StartPoint = func(arg9),
					IsClosed = true
				};
				pathFigure4.Segments.Add(new System.Windows.Media.LineSegment(func(arg10), isStroked: true));
				pathFigure4.Segments.Add(new System.Windows.Media.LineSegment(func(arg11), isStroked: true));
				pathFigure4.Segments.Add(new System.Windows.Media.LineSegment(func(arg12), isStroked: true));
				pathGeometry4.Figures.Add(pathFigure4);
				SectionShapes.Add(new PreviewShapeItem
				{
					Points = pathGeometry4.ToString(CultureInfo.InvariantCulture),
					Stroke = "#FF5722",
					Thickness = 1.0,
					Fill = "Transparent"
				});
			}
		}
		foreach (ShearWallSegment xfnZSiyNuPw in segments)
		{
			ShearWallTopologySegment shearWallTopologySegment3 = cachedTopology.FirstOrDefault((ShearWallTopologySegment w) => w.Segment == xfnZSiyNuPw);
			XYZ xYZ14 = ((shearWallTopologySegment3 != null) ? shearWallTopologySegment3.PhysStart : xfnZSiyNuPw.StartPoint);
			XYZ xYZ15 = ((shearWallTopologySegment3 != null) ? shearWallTopologySegment3.PhysEnd : xfnZSiyNuPw.EndPoint);
			XYZ arg13 = (xYZ14 + xYZ15) / 2.0;
			Point val = func(arg13);
			Point val2 = func(xYZ14);
			Point val3 = func(xYZ15);
			Point val4 = new Point(val3.X - val2.X, val3.Y - val2.Y);
			double num23 = Math.Atan2(val4.Y, val4.X) * 180.0 / Math.PI;
			if (!(val4.X >= 0.0))
			{
				num23 += 180.0;
			}
			double num24 = num23 * Math.PI / 180.0;
			double num25 = (double)xfnZSiyNuPw.Name.Length * 6.5 / 2.0;
			double num26 = 5.5;
			double num27 = num25 * Math.Cos(num24) - num26 * Math.Sin(num24);
			double num28 = num25 * Math.Sin(num24) + num26 * Math.Cos(num24);
			SectionTexts.Add(new PreviewTextItem
			{
				Text = xfnZSiyNuPw.Name,
				X = val.X - num27,
				Y = val.Y - num28,
				Color = "#90CAF9",
				FontSize = 11.0,
				FontWeight = "Bold",
				Rotation = num23
			});
		}
		foreach (ShearWallSegment item4 in segments)
		{
			eTmUsM46dGu(item4, shearWallStory2, aKGZyt33tB9, H3nZyz3ylU8, d3MZSV6y1nE, shearWallBoundingBox, func);
		}
		qpvUHlrWFBf.Clear();
		foreach (ShearWallTopologySegment item5 in cachedTopology)
		{
			try
			{
				xrcUsmmrn8O(item5, shearWallStory2, func, aKGZyt33tB9);
			}
			catch (Exception)
			{
			}
		}
		foreach (var item6 in from d in qpvUHlrWFBf
			group d by new { d.Radius, d.Color })
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (GCwI3GZy4qmHHNy16nQV item7 in item6)
			{
				double radius = item7.Radius;
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "M {0:0.##},{1:0.##} a {2:0.##},{2:0.##} 0 1 0 {3:0.##},0 a {2:0.##},{2:0.##} 0 1 0 {4:0.##},0 ", item7.X - radius, item7.Y, radius, 2.0 * radius, -2.0 * radius);
			}
			SectionShapes.Add(new PreviewShapeItem
			{
				Points = stringBuilder.ToString(),
				Stroke = item6.Key.Color,
				Fill = item6.Key.Color,
				Thickness = 1.0,
				IsEllipse = false
			});
		}
	}

	private void eTmUsM46dGu(ShearWallSegment shearWallSegment_0, ShearWallStory shearWallStory_1, double double_7, double double_8, double double_9, ShearWallBoundingBox lhR5pHnOCid2g8get6s0_0, Func<XYZ, Point> func_0)
	{
		try
		{
			if (shearWallSegment_0 == null)
			{
				return;
			}
			ShearWallTopologyHelper.n4hnOH759TM(shearWallStory_1);
			ShearWallTopologySegment shearWallTopologySegment = shearWallStory_1.CachedTopology.FirstOrDefault((ShearWallTopologySegment x) => x.Segment == shearWallSegment_0);
			if (shearWallTopologySegment == null)
			{
				return;
			}
			XYZ FZgZSN4JtKl = shearWallSegment_0.StartPoint;
			XYZ eLtZS3bS2JN = shearWallSegment_0.EndPoint;
			XYZ xYZ = eLtZS3bS2JN - FZgZSN4JtKl;
			if (!(xYZ.GetLength() >= 0.001))
			{
				return;
			}
			XYZ PsQZSctbSwA = xYZ.Normalize();
			XYZ xYZ2 = new XYZ(0.0 - PsQZSctbSwA.Y, PsQZSctbSwA.X, 0.0);
			double khxZSjrOyv6 = shearWallSegment_0.Thickness / 2.0;
			double num = double.MaxValue;
			double num2 = double.MinValue;
			XYZ[] array = new XYZ[4]
			{
				shearWallSegment_0.StartPoint + xYZ2 * khxZSjrOyv6,
				shearWallSegment_0.EndPoint + xYZ2 * khxZSjrOyv6,
				shearWallSegment_0.EndPoint - xYZ2 * khxZSjrOyv6,
				shearWallSegment_0.StartPoint - xYZ2 * khxZSjrOyv6
			};
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				double num4 = (array[num3] - FZgZSN4JtKl).DotProduct(PsQZSctbSwA);
				if (!(num4 >= num))
				{
					num = num4;
				}
				if (!(num4 <= num2))
				{
					num2 = num4;
				}
			}
			List<double> list = new List<double>();
			foreach (ShearWallSegment segment in shearWallStory_1.Segments)
			{
				if (segment == shearWallSegment_0)
				{
					continue;
				}
				XYZ xYZ3 = segment.EndPoint - segment.StartPoint;
				if (!(xYZ3.GetLength() >= 0.001))
				{
					continue;
				}
				XYZ xYZ4 = xYZ3.Normalize();
				XYZ xYZ5 = new XYZ(0.0 - xYZ4.Y, xYZ4.X, 0.0);
				double num5 = segment.Thickness / 2.0;
				XYZ[] array2 = new XYZ[4]
				{
					segment.StartPoint - xYZ4 * num5 + xYZ5 * num5,
					segment.EndPoint + xYZ4 * num5 + xYZ5 * num5,
					segment.EndPoint + xYZ4 * num5 - xYZ5 * num5,
					segment.StartPoint - xYZ4 * num5 - xYZ5 * num5
				};
				double num6 = double.MaxValue;
				double num7 = double.MinValue;
				double num8 = double.MaxValue;
				double num9 = double.MinValue;
				array = array2;
				foreach (XYZ obj in array)
				{
					double num10 = (obj - FZgZSN4JtKl).DotProduct(PsQZSctbSwA);
					double num11 = (obj - FZgZSN4JtKl).DotProduct(xYZ2);
					if (!(num10 >= num6))
					{
						num6 = num10;
					}
					if (!(num10 <= num7))
					{
						num7 = num10;
					}
					if (!(num11 >= num8))
					{
						num8 = num11;
					}
					if (!(num11 <= num9))
					{
						num9 = num11;
					}
				}
				if (num8 <= khxZSjrOyv6 + 0.01 && num9 >= 0.0 - khxZSjrOyv6 - 0.01 && num7 > num + 0.01 && num6 < num2 - 0.01)
				{
					list.Add(num6);
					list.Add(num7);
					if (!(num6 >= num))
					{
						num = num6;
					}
					if (num7 > num2)
					{
						num2 = num7;
					}
				}
			}
			List<double> list2 = new List<double>();
			list2.Add(num);
			list2.Add(num2);
			list2.AddRange(list);
			(from u in list2.F9HUHgXoUjU(0.01)
				orderby u
				select u).ToList();
			XYZ tpFZSTJ9UPy = xYZ2;
			if (!((new XYZ((lhR5pHnOCid2g8get6s0_0.MinimumPoint.X + lhR5pHnOCid2g8get6s0_0.MaximumPoint.X) / 2.0, (lhR5pHnOCid2g8get6s0_0.MinimumPoint.Y + lhR5pHnOCid2g8get6s0_0.MaximumPoint.Y) / 2.0, 0.0) - FZgZSN4JtKl).DotProduct(tpFZSTJ9UPy) <= 0.0))
			{
				tpFZSTJ9UPy = -tpFZSTJ9UPy;
			}
			List<Tuple<double, double>> list3 = new List<Tuple<double, double>>();
			for (int num12 = 0; num12 < list.Count; num12 += 2)
			{
				list3.Add(new Tuple<double, double>(list[num12], list[num12 + 1]));
			}
			List<double> list4 = new List<double> { num, num2 };
			list4.AddRange(list);
			List<double> list5 = (from u in list4.F9HUHgXoUjU(0.01)
				orderby u
				select u).ToList();
			List<Tuple<double, double>> list6 = new List<Tuple<double, double>>();
			for (int num13 = 0; num13 < list5.Count - 1; num13++)
			{
				double num14 = list5[num13];
				double num15 = list5[num13 + 1];
				double num16 = (num14 + num15) / 2.0;
				bool flag = false;
				foreach (Tuple<double, double> item5 in list3)
				{
					if (num16 >= item5.Item1 - 0.01 && !(num16 > item5.Item2 + 0.01))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list6.Add(new Tuple<double, double>(num14, num15));
				}
			}
			double lcStart = shearWallTopologySegment.LcStart;
			double lcEnd = shearWallTopologySegment.LcEnd;
			double valueOrDefault = shearWallTopologySegment.LcMidLeft.GetValueOrDefault();
			double valueOrDefault2 = shearWallTopologySegment.LcMidRight.GetValueOrDefault();
			List<Tuple<double, double, string>> list7 = new List<Tuple<double, double, string>>();
			List<Tuple<double, double, string>> list8 = new List<Tuple<double, double, string>>();
			for (int num17 = 0; num17 < list6.Count; num17++)
			{
				Tuple<double, double> tuple = list6[num17];
				double item = tuple.Item1;
				double item2 = tuple.Item2;
				double num18 = item2 - item;
				if (!(num18 >= 0.01))
				{
					continue;
				}
				double num19 = ((num17 != 0) ? valueOrDefault2 : lcStart);
				double num20 = ((num17 != list6.Count - 1) ? valueOrDefault : lcEnd);
				string item3 = ((num17 != 0) ? $"Bd_Mid_{num17 - 1}_Right" : "Bd_Start");
				string item4 = ((num17 != list6.Count - 1) ? $"Bd_Mid_{num17}_Left" : "Bd_End");
				if (num19 + num20 <= num18)
				{
					double num21 = item + num19;
					double num22 = item2 - num20;
					if (!(num22 - num21 <= 0.01))
					{
						list4.Add(num21);
						list4.Add(num22);
						list8.Add(new Tuple<double, double, string>(num21, num22, $"Web_{num17 + 1}"));
					}
					if (!(num19 <= 0.01))
					{
						list4.Add(item + num19);
						list7.Add(new Tuple<double, double, string>(item, item + num19, item3));
					}
					if (num20 > 0.01)
					{
						list4.Add(item2 - num20);
						list7.Add(new Tuple<double, double, string>(item2 - num20, item2, item4));
					}
				}
				else
				{
					double num23 = 0.5;
					if (!(num19 + num20 <= 0.0))
					{
						num23 = num19 / (num19 + num20);
					}
					double num24 = item + num18 * num23;
					if (!(num19 <= 0.01))
					{
						list4.Add(num24);
						list7.Add(new Tuple<double, double, string>(item, num24, item3));
					}
					if (num20 > 0.01)
					{
						list4.Add(num24);
						list7.Add(new Tuple<double, double, string>(num24, item2, item4));
					}
				}
			}
			list4 = (from u in list4.F9HUHgXoUjU(0.01)
				orderby u
				select u).ToList();
			Action<double, double, double, string, bool, string, bool> action = (double u1, double u2, double offsetPx, string color, bool isHighlight, string zoneId, bool isWeb) =>
			{
				//IL_0098: Unknown result type (might be due to invalid IL or missing references)
				//IL_009d: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_0137: Unknown result type (might be due to invalid IL or missing references)
				//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
				//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0312: Unknown result type (might be due to invalid IL or missing references)
				//IL_0342: Unknown result type (might be due to invalid IL or missing references)
				//IL_0347: Unknown result type (might be due to invalid IL or missing references)
				//IL_037a: Unknown result type (might be due to invalid IL or missing references)
				//IL_037f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0389: Unknown result type (might be due to invalid IL or missing references)
				//IL_0530: Unknown result type (might be due to invalid IL or missing references)
				//IL_0535: Unknown result type (might be due to invalid IL or missing references)
				//IL_0559: Unknown result type (might be due to invalid IL or missing references)
				//IL_055e: Unknown result type (might be due to invalid IL or missing references)
				double num28 = Math.Round((u2 - u1) * 304.8);
				if (num28 >= 1.0)
				{
					double num29 = khxZSjrOyv6 + offsetPx / double_7;
					XYZ arg = FZgZSN4JtKl + PsQZSctbSwA * u1 + tpFZSTJ9UPy * num29;
					XYZ arg2 = FZgZSN4JtKl + PsQZSctbSwA * u2 + tpFZSTJ9UPy * num29;
					Point val = func_0(arg);
					Point val2 = func_0(arg2);
					SectionLines.Add(new PreviewLineItem
					{
						X1 = val.X,
						Y1 = val.Y,
						X2 = val2.X,
						Y2 = val2.Y,
						Stroke = color,
						Thickness = 0.5
					});
					double num30 = 2.5;
					Vector val3 = new Vector(0.707, -0.707);
					SectionLines.Add(new PreviewLineItem
					{
						X1 = val.X - val3.X * num30,
						Y1 = val.Y - val3.Y * num30,
						X2 = val.X + val3.X * num30,
						Y2 = val.Y + val3.Y * num30,
						Stroke = color,
						Thickness = 0.5
					});
					SectionLines.Add(new PreviewLineItem
					{
						X1 = val2.X - val3.X * num30,
						Y1 = val2.Y - val3.Y * num30,
						X2 = val2.X + val3.X * num30,
						Y2 = val2.Y + val3.Y * num30,
						Stroke = color,
						Thickness = 0.5
					});
					double num31 = (val.X + val2.X) / 2.0;
					double num32 = (val.Y + val2.Y) / 2.0;
					Point val4 = func_0(FZgZSN4JtKl);
					Point val5 = func_0(eLtZS3bS2JN);
					Vector val6 = new Vector(val5.X - val4.X, val5.Y - val4.Y);
					if (val6.Length <= 0.0)
					{
						val6 = new Vector(1.0, 0.0);
					}
					else
					{
						val6.Normalize();
					}
					double x = val.X;
					Point val7 = func_0(FZgZSN4JtKl + PsQZSctbSwA * u1);
					double num33 = x - val7.X;
					double y = val.Y;
					val7 = func_0(FZgZSN4JtKl + PsQZSctbSwA * u1);
					Vector val8 = new Vector(num33, y - val7.Y);
					if (!(val8.Length <= 0.0))
					{
						val8.Normalize();
					}
					double num34 = Math.Atan2(val6.Y, val6.X) * 180.0 / Math.PI;
					if (!(num34 <= 90.0) || num34 < -90.0)
					{
						num34 += 180.0;
					}
					double num35 = num34 * Math.PI / 180.0;
					double num36 = Math.Cos(num35);
					double num37 = Math.Sin(num35);
					string text = num28.ToString();
					double num38 = (double)text.Length * 5.5;
					num31 -= num36 * (num38 / 2.0);
					num32 -= num37 * (num38 / 2.0);
					double num39 = 0.0 - Math.Sin(num35);
					double num40 = Math.Cos(num35);
					num31 -= num39 * 4.75;
					num32 -= num40 * 4.75;
					num31 += val8.X * 8.0;
					num32 += val8.Y * 8.0;
					SectionTexts.Add(new PreviewTextItem
					{
						X = num31,
						Y = num32,
						Text = text,
						Color = ((!string.IsNullOrEmpty(zoneId) && HighlightedZoneId == zoneId) ? "#FF9800" : color),
						FontSize = 9.5,
						Rotation = num34,
						FontWeight = "Normal"
					});
					Point val9 = func_0(FZgZSN4JtKl + PsQZSctbSwA * u1);
					Point val10 = func_0(FZgZSN4JtKl + PsQZSctbSwA * u2);
					val9.X += val8.X * (khxZSjrOyv6 * double_7 + 2.0);
					val9.Y += val8.Y * (khxZSjrOyv6 * double_7 + 2.0);
					val10.X += val8.X * (khxZSjrOyv6 * double_7 + 2.0);
					val10.Y += val8.Y * (khxZSjrOyv6 * double_7 + 2.0);
					SectionLines.Add(new PreviewLineItem
					{
						X1 = val9.X,
						Y1 = val9.Y,
						X2 = val.X + val8.X * 3.0,
						Y2 = val.Y + val8.Y * 3.0,
						Stroke = "#546E7A",
						Thickness = 0.5,
						StrokeDashArray = "2 2"
					});
					SectionLines.Add(new PreviewLineItem
					{
						X1 = val10.X,
						Y1 = val10.Y,
						X2 = val2.X + val8.X * 3.0,
						Y2 = val2.Y + val8.Y * 3.0,
						Stroke = "#546E7A",
						Thickness = 0.5,
						StrokeDashArray = "2 2"
					});
				}
			};
			for (int num25 = 0; num25 < list8.Count; num25++)
			{
				Tuple<double, double, string> tuple2 = list8[num25];
				action(tuple2.Item1, tuple2.Item2, 28.0, "#78909C", arg5: false, tuple2.Item3, arg7: true);
			}
			for (int num26 = 0; num26 < list7.Count; num26++)
			{
				Tuple<double, double, string> tuple3 = list7[num26];
				action(tuple3.Item1, tuple3.Item2, 28.0, "#78909C", arg5: false, tuple3.Item3, arg7: false);
			}
			for (int num27 = 0; num27 < list4.Count - 1; num27++)
			{
				double tS9ZSJ70epQ = list4[num27];
				double n5pZSDlUuOJ = list4[num27 + 1];
				if (!list8.Any((Tuple<double, double, string> w) => !(Math.Abs(w.Item1 - tS9ZSJ70epQ) >= 0.01) && Math.Abs(w.Item2 - n5pZSDlUuOJ) < 0.01) && !list7.Any((Tuple<double, double, string> b) => !(Math.Abs(b.Item1 - tS9ZSJ70epQ) >= 0.01) && Math.Abs(b.Item2 - n5pZSDlUuOJ) < 0.01))
				{
					action(tS9ZSJ70epQ, n5pZSDlUuOJ, 28.0, "#78909C", arg5: false, null, arg7: false);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void SW5Us90vIIe(double double_7, double double_8, double double_9, double double_10, string string_1, bool bool_9, bool bool_10)
	{
		SectionLines.Add(new PreviewLineItem
		{
			X1 = double_7,
			Y1 = double_8,
			X2 = double_9,
			Y2 = double_10,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		double num = 4.0;
		SectionLines.Add(new PreviewLineItem
		{
			X1 = double_7 - num,
			Y1 = double_8 + num,
			X2 = double_7 + num,
			Y2 = double_8 - num,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		SectionLines.Add(new PreviewLineItem
		{
			X1 = double_9 - num,
			Y1 = double_10 + num,
			X2 = double_9 + num,
			Y2 = double_10 - num,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		double num2 = (double_7 + double_9) / 2.0;
		double num3 = (double_8 + double_10) / 2.0;
		double num4 = 12.0;
		double num5 = num2;
		double num6 = num3;
		if (!bool_9)
		{
			num5 += (bool_10 ? num4 : (0.0 - num4));
		}
		else
		{
			num6 += ((!bool_10) ? num4 : (0.0 - num4));
		}
		SectionTexts.Add(new PreviewTextItem
		{
			X = num5,
			Y = num6,
			Text = string_1,
			Color = "#B0BEC5",
			FontSize = 9.5,
			Rotation = ((!bool_9) ? (-90) : 0)
		});
	}

	private double JSNUsxQ6UaL(ShearWallTopologySegment shearWallTopologySegment_0, double double_7, double double_8, double double_9)
	{
		double num = 0.05;
		double lcStart = shearWallTopologySegment_0.LcStart;
		double lcEnd = shearWallTopologySegment_0.LcEnd;
		double num2 = ((shearWallTopologySegment_0.ConnStart == null) ? 0.0 : shearWallTopologySegment_0.ConnStart.Thickness);
		double num3 = ((shearWallTopologySegment_0.ConnEnd != null) ? shearWallTopologySegment_0.ConnEnd.Thickness : 0.0);
		double physLength = shearWallTopologySegment_0.PhysLength;
		double num4 = num2 + lcStart;
		if (Math.Abs(double_7 - num4) >= num)
		{
			double num5 = num3 + lcEnd;
			if (Math.Abs(double_7 - (physLength - num5)) >= num)
			{
				if (shearWallTopologySegment_0.MidConns != null)
				{
					foreach (ShearWallMidConnection midConn in shearWallTopologySegment_0.MidConns)
					{
						double num6 = midConn.DistFromStart + shearWallTopologySegment_0.ExtStart;
						double valueOrDefault = shearWallTopologySegment_0.LcMidLeft.GetValueOrDefault();
						double valueOrDefault2 = shearWallTopologySegment_0.LcMidRight.GetValueOrDefault();
						double num7 = Math.Max(val2: valueOrDefault + valueOrDefault2 + midConn.Thickness, val1: midConn.Thickness);
						double num8 = num6 - num7 / 2.0;
						double num9 = num6 + num7 / 2.0;
						if (Math.Abs(double_7 - num8) >= num)
						{
							if (!(Math.Abs(double_7 - num9) >= num))
							{
								return (valueOrDefault2 <= 0.01) ? double_9 : double_8;
							}
							continue;
						}
						return (!(valueOrDefault <= 0.01)) ? double_8 : double_9;
					}
				}
				return double_8;
			}
			if (!(lcEnd <= 0.01))
			{
				return double_8;
			}
			return double_9;
		}
		if (!(lcStart <= 0.01))
		{
			return double_8;
		}
		return double_9;
	}

	private void xrcUsmmrn8O(ShearWallTopologySegment shearWallTopologySegment_0, ShearWallStory shearWallStory_1, Func<XYZ, Point> func_0, double double_7)
	{
		//IL_0fb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff8: Unknown result type (might be due to invalid IL or missing references)
		if (shearWallTopologySegment_0.Segment == null)
		{
			return;
		}
		XYZ physStart = shearWallTopologySegment_0.PhysStart;
		_ = shearWallTopologySegment_0.PhysEnd;
		XYZ dir = shearWallTopologySegment_0.Dir;
		XYZ norm = shearWallTopologySegment_0.Norm;
		double thickness = shearWallTopologySegment_0.Thickness;
		double num = ((ShearWallDetailModel)W7DUsEwp8BL).Cover / 304.8;
		double num2 = ((shearWallStory_1.BdTieBar == null) ? (25.0 / 762.0) : shearWallStory_1.BdTieBar.BarModelDiameter);
		double num3 = ((shearWallStory_1.BdVertBar == null) ? (15.0 / 254.0) : shearWallStory_1.BdVertBar.BarModelDiameter);
		double num4 = num + num2 + num3 / 2.0;
		double num5 = num2 / 2.0 + num3 / 2.0;
		double num6 = ((((ShearWallDetailModel)W7DUsEwp8BL).BoundaryOffsetFromIntersection <= 0.0) ? num5 : (((ShearWallDetailModel)W7DUsEwp8BL).BoundaryOffsetFromIntersection / 304.8));
		double num7 = thickness / 2.0 - num4;
		if (!(num7 >= 0.0))
		{
			num7 = 0.0;
		}
		double num8 = ((shearWallStory_1.WebHorizBar == null) ? (25.0 / 762.0) : shearWallStory_1.WebHorizBar.BarModelDiameter);
		double num9 = ((shearWallStory_1.WebVertBar == null) ? (35.0 / 762.0) : shearWallStory_1.WebVertBar.BarModelDiameter);
		double num10 = num + num8 + num9 / 2.0;
		double num11 = thickness / 2.0 - num10;
		if (!(num11 >= 0.0))
		{
			num11 = 0.0;
		}
		double lcStart = shearWallTopologySegment_0.LcStart;
		double lcEnd = shearWallTopologySegment_0.LcEnd;
		double physLength = shearWallTopologySegment_0.PhysLength;
		double num12 = ((shearWallTopologySegment_0.ConnStart == null) ? 0.0 : shearWallTopologySegment_0.ConnStart.Thickness);
		double num13 = ((shearWallTopologySegment_0.ConnEnd == null) ? 0.0 : shearWallTopologySegment_0.ConnEnd.Thickness);
		double num14 = 3.0;
		num14 = ((shearWallStory_1.BdVertBar != null) ? (shearWallStory_1.BdVertBar.BarModelDiameter / 2.0 * double_7) : (15.0 / 508.0 * double_7));
		double num15 = 3.0;
		num15 = ((shearWallStory_1.WebVertBar != null) ? (shearWallStory_1.WebVertBar.BarModelDiameter / 2.0 * double_7) : (0.022965879265091863 * double_7));
		double double_8 = shearWallStory_1.BdTieSpacing / 304.8;
		if (!(lcStart <= 0.0))
		{
			double double_9 = ((num12 != 0.0) ? (num12 + num6) : num4);
			double double_10 = num12 + lcStart - num5;
			ltJUsNJtTIM(physStart, dir, norm, double_9, double_10, shearWallTopologySegment_0.Segment, "Bd_Start", func_0, num14, num7, double_8);
		}
		if (!(lcEnd <= 0.0))
		{
			double double_11 = physLength - (num13 + lcEnd - num5);
			double double_12 = physLength - ((num13 != 0.0) ? (num13 + num6) : num4);
			ltJUsNJtTIM(physStart, dir, norm, double_11, double_12, shearWallTopologySegment_0.Segment, "Bd_End", func_0, num14, num7, double_8);
		}
		if (!(num12 <= 0.0) && shearWallTopologySegment_0.ConnStart != null)
		{
			ShearWallTopologySegment connStart = shearWallTopologySegment_0.ConnStart;
			int id = connStart.Id;
			if (((connStart.ConnStart != null && connStart.ConnStart.Id == shearWallTopologySegment_0.Id) || (connStart.ConnEnd != null && connStart.ConnEnd.Id == shearWallTopologySegment_0.Id)) && shearWallTopologySegment_0.Id < id)
			{
				double num16 = num4;
				double num17 = num12 - num4;
				if (!(num16 <= num17))
				{
					double num18 = num16;
					num16 = num17;
					num17 = num18;
				}
				int num19 = ((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountY;
				if (num19 < 2)
				{
					num19 = 2;
				}
				double num20 = ((num19 <= 1) ? 0.0 : (2.0 * num7 / (double)(num19 - 1)));
				for (int i = 0; i < num19; i++)
				{
					double double_13 = num7 - (double)i * num20;
					if (i <= 0 || i >= num19 - 1)
					{
						ND0Usjh6kO9(physStart, dir, norm, num16, num17, ((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountX, func_0, num14, double_13, "#E91E63");
						continue;
					}
					ND0Usjh6kO9(physStart, dir, norm, num16, num16, 1, func_0, num14, double_13, "#E91E63");
					if (((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountX > 1)
					{
						ND0Usjh6kO9(physStart, dir, norm, num17, num17, 1, func_0, num14, double_13, "#E91E63");
					}
				}
			}
		}
		if (!(num13 <= 0.0) && shearWallTopologySegment_0.ConnEnd != null)
		{
			ShearWallTopologySegment connEnd = shearWallTopologySegment_0.ConnEnd;
			int id2 = connEnd.Id;
			if (((connEnd.ConnStart != null && connEnd.ConnStart.Id == shearWallTopologySegment_0.Id) || (connEnd.ConnEnd != null && connEnd.ConnEnd.Id == shearWallTopologySegment_0.Id)) && shearWallTopologySegment_0.Id < id2)
			{
				double num21 = physLength - (num13 - num4);
				double num22 = physLength - num4;
				if (!(num21 <= num22))
				{
					double num23 = num21;
					num21 = num22;
					num22 = num23;
				}
				int num24 = ((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountY;
				if (num24 < 2)
				{
					num24 = 2;
				}
				double num25 = ((num24 <= 1) ? 0.0 : (2.0 * num7 / (double)(num24 - 1)));
				for (int j = 0; j < num24; j++)
				{
					double double_14 = num7 - (double)j * num25;
					if (j <= 0 || j >= num24 - 1)
					{
						ND0Usjh6kO9(physStart, dir, norm, num21, num22, ((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountX, func_0, num14, double_14, "#E91E63");
						continue;
					}
					ND0Usjh6kO9(physStart, dir, norm, num21, num21, 1, func_0, num14, double_14, "#E91E63");
					if (((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountX > 1)
					{
						ND0Usjh6kO9(physStart, dir, norm, num22, num22, 1, func_0, num14, double_14, "#E91E63");
					}
				}
			}
		}
		List<Tuple<double, double>> list = new List<Tuple<double, double>>();
		double num26 = ((shearWallTopologySegment_0.ConnStart == null) ? 0.0 : num12) + lcStart;
		if (!(num26 <= 0.0))
		{
			list.Add(new Tuple<double, double>(0.0, num26));
		}
		double num27 = ((shearWallTopologySegment_0.ConnEnd == null) ? 0.0 : num13) + lcEnd;
		if (!(num27 <= 0.0))
		{
			list.Add(new Tuple<double, double>(physLength - num27, physLength));
		}
		if (shearWallTopologySegment_0.MidConns != null && shearWallTopologySegment_0.MidConns.Count > 0)
		{
			List<ShearWallMidConnection> list2 = shearWallTopologySegment_0.MidConns.OrderBy((ShearWallMidConnection m) => m.DistFromStart).ToList();
			for (int num28 = 0; num28 < list2.Count; num28++)
			{
				ShearWallMidConnection shearWallMidConnection2 = list2[num28];
				double num29 = shearWallMidConnection2.DistFromStart + shearWallTopologySegment_0.ExtStart;
				double thickness2 = shearWallMidConnection2.Thickness;
				double valueOrDefault = shearWallTopologySegment_0.LcMidLeft.GetValueOrDefault();
				double valueOrDefault2 = shearWallTopologySegment_0.LcMidRight.GetValueOrDefault();
				double val = valueOrDefault + valueOrDefault2 + thickness2;
				double num30 = thickness2;
				if (!(valueOrDefault <= 0.01) || valueOrDefault2 > 0.01)
				{
					num30 = Math.Max(thickness2, val);
				}
				if (!(num30 <= 0.0))
				{
					list.Add(new Tuple<double, double>(num29 - num30 / 2.0, num29 + num30 / 2.0));
				}
				if (!(valueOrDefault <= 0.01))
				{
					double double_15 = num29 - (valueOrDefault + thickness2 / 2.0 - num5);
					double double_16 = num29 - (thickness2 / 2.0 + num6);
					ltJUsNJtTIM(physStart, dir, norm, double_15, double_16, shearWallTopologySegment_0.Segment, $"Bd_Mid_{num28}_Left", func_0, num14, num7, double_8);
				}
				double num31 = num29 - (thickness2 / 2.0 - num4);
				double num32 = num29 + (thickness2 / 2.0 - num4);
				if (!(num31 <= num32))
				{
					double num33 = num31;
					num31 = num32;
					num32 = num33;
				}
				int num34 = ((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountY;
				if (num34 < 2)
				{
					num34 = 2;
				}
				double num35 = ((num34 <= 1) ? 0.0 : (2.0 * num7 / (double)(num34 - 1)));
				for (int num36 = 0; num36 < num34; num36++)
				{
					double double_17 = num7 - (double)num36 * num35;
					if (num36 <= 0 || num36 >= num34 - 1)
					{
						ND0Usjh6kO9(physStart, dir, norm, num31, num32, ((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountX, func_0, num14, double_17, "#E91E63");
						continue;
					}
					ND0Usjh6kO9(physStart, dir, norm, num31, num31, 1, func_0, num14, double_17, "#E91E63");
					if (((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountX > 1)
					{
						ND0Usjh6kO9(physStart, dir, norm, num32, num32, 1, func_0, num14, double_17, "#E91E63");
					}
				}
				if (!(valueOrDefault2 <= 0.01))
				{
					double double_18 = num29 + (thickness2 / 2.0 + num6);
					double double_19 = num29 + (valueOrDefault2 + thickness2 / 2.0 - num5);
					ltJUsNJtTIM(physStart, dir, norm, double_18, double_19, shearWallTopologySegment_0.Segment, $"Bd_Mid_{num28}_Right", func_0, num14, num7, double_8);
				}
			}
		}
		if (!shearWallTopologySegment_0.Segment.IsSubSegment && shearWallTopologySegment_0.Segment.Openings != null && shearWallTopologySegment_0.Segment.Openings.Count > 0)
		{
			foreach (ShearWallOpening opening in shearWallTopologySegment_0.Segment.Openings)
			{
				if (opening.OffsetZ > 1500.0)
				{
					continue;
				}
				double num37 = opening.OffsetX.UkxndTOb2wG() + shearWallTopologySegment_0.ExtStart;
				double num38 = (opening.OffsetX + opening.Width).UkxndTOb2wG() + shearWallTopologySegment_0.ExtStart;
				if (!(num37 >= 0.0))
				{
					num37 = 0.0;
				}
				if (!(num38 <= physLength))
				{
					num38 = physLength;
				}
				if (num38 > num37)
				{
					list.Add(new Tuple<double, double>(num37, num38));
					double num39 = 300.0.UkxndTOb2wG();
					double num40 = Math.Max(0.0, num37 - num39);
					double num41 = num37 - num4;
					if (!(num41 <= num40 + 0.1))
					{
						ND0Usjh6kO9(physStart, dir, norm, num40, num41, 2, func_0, num14, num7, "#EF4444");
						ND0Usjh6kO9(physStart, dir, norm, num40, num41, 2, func_0, num14, 0.0 - num7, "#EF4444");
					}
					double num42 = num38 + num4;
					double num43 = Math.Min(physLength, num38 + num39);
					if (num43 > num42 + 0.1)
					{
						ND0Usjh6kO9(physStart, dir, norm, num42, num43, 2, func_0, num14, num7, "#EF4444");
						ND0Usjh6kO9(physStart, dir, norm, num42, num43, 2, func_0, num14, 0.0 - num7, "#EF4444");
					}
				}
			}
		}
		list = list.OrderBy((Tuple<double, double> e) => e.Item1).ToList();
		List<Tuple<double, double>> list3 = new List<Tuple<double, double>>();
		if (list.Count > 0)
		{
			list3.Add(list[0]);
			for (int num44 = 1; num44 < list.Count; num44++)
			{
				Tuple<double, double> tuple = list3[list3.Count - 1];
				if (list[num44].Item1 > tuple.Item2)
				{
					list3.Add(list[num44]);
				}
				else
				{
					list3[list3.Count - 1] = new Tuple<double, double>(tuple.Item1, Math.Max(tuple.Item2, list[num44].Item2));
				}
			}
		}
		List<Tuple<double, double>> list4 = new List<Tuple<double, double>>();
		double num45 = 0.0;
		foreach (Tuple<double, double> item3 in list3)
		{
			if (!(item3.Item1 <= num45 + 0.01))
			{
				list4.Add(new Tuple<double, double>(num45, item3.Item1));
			}
			if (item3.Item2 > num45)
			{
				num45 = item3.Item2;
			}
		}
		if (!(num45 >= physLength - 0.01))
		{
			list4.Add(new Tuple<double, double>(num45, physLength));
		}
		double num46 = 250.0 / 381.0;
		for (int num47 = 0; num47 < list4.Count; num47++)
		{
			double item = list4[num47].Item1;
			double item2 = list4[num47].Item2;
			double num48 = JSNUsxQ6UaL(shearWallTopologySegment_0, item, ((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromBoundary / 304.8, ((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromIntersection / 304.8);
			double num49 = JSNUsxQ6UaL(shearWallTopologySegment_0, item2, ((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromBoundary / 304.8, ((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromIntersection / 304.8);
			double num50 = item + num48;
			double num51 = item2 - num49 - num50;
			if (!(num51 > 0.0))
			{
				continue;
			}
			string key = $"Web_{num47}";
			double num52 = 0.0;
			if (shearWallTopologySegment_0.Segment.ZoneQuantities.ContainsKey(key))
			{
				num52 = shearWallTopologySegment_0.Segment.ZoneQuantities[key];
			}
			else
			{
				num52 = (shearWallTopologySegment_0.Segment.DefaultZoneQuantities.ContainsKey(key) ? ((double)shearWallTopologySegment_0.Segment.DefaultZoneQuantities[key]) : ((double)((int)Math.Ceiling(num51 / num46) + 1)));
			}
			int num53 = (int)num52;
			if (num53 > 0)
			{
				double num54 = ((num53 <= 1) ? 0.0 : (num51 / (double)(num53 - 1)));
				for (int num55 = 0; num55 < num53; num55++)
				{
					double num56 = num50 + (double)num55 * num54;
					XYZ arg = physStart + dir * num56 + norm * num11;
					XYZ arg2 = physStart + dir * num56 - norm * num11;
					Point val2 = func_0(arg);
					double x = val2.X;
					val2 = func_0(arg);
					OxlUsc0sJv8(x, val2.Y, num15, "#81C784");
					val2 = func_0(arg2);
					double x2 = val2.X;
					val2 = func_0(arg2);
					OxlUsc0sJv8(x2, val2.Y, num15, "#81C784");
				}
			}
		}
	}

	private void ND0Usjh6kO9(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_7, double double_8, int int_2, Func<XYZ, Point> func_0, double double_9, double double_10, string string_1)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (int_2 > 0)
		{
			double num = double_8 - double_7;
			double num2 = ((int_2 <= 1) ? 0.0 : (num / (double)(int_2 - 1)));
			for (int i = 0; i < int_2; i++)
			{
				double num3 = double_7 + (double)i * num2;
				XYZ arg = xyz_0 + xyz_1 * num3 + xyz_2 * double_10;
				Point val = func_0(arg);
				double x = val.X;
				val = func_0(arg);
				OxlUsc0sJv8(x, val.Y, double_9, string_1);
			}
		}
	}

	private void ltJUsNJtTIM(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_7, double double_8, ShearWallSegment shearWallSegment_0, string string_1, Func<XYZ, Point> func_0, double double_9, double double_10, double double_11)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!(double_8 > double_7))
			{
				return;
			}
			if (!(double_11 > 0.001))
			{
				double_11 = 250.0 / 381.0;
			}
			int num = (shearWallSegment_0.ZoneQuantities.ContainsKey(string_1) ? shearWallSegment_0.ZoneQuantities[string_1] : 0);
			if (num <= 0)
			{
				num = (int)Math.Ceiling((double_8 - double_7) / double_11) + 1;
			}
			if (num > 500)
			{
				num = 500;
			}
			if (num < 2)
			{
				return;
			}
			int num2 = ((!shearWallSegment_0.ZoneTransverseCount.ContainsKey(string_1)) ? 2 : shearWallSegment_0.ZoneTransverseCount[string_1]);
			if (num2 < 2)
			{
				num2 = 2;
			}
			double num3 = (double_8 - double_7) / (double)(num - 1);
			string string_2 = "#E91E63";
			for (int i = 0; i < num; i++)
			{
				double num4 = double_7 + (double)i * num3;
				XYZ arg = xyz_0 + xyz_1 * num4 + xyz_2 * double_10;
				XYZ arg2 = xyz_0 + xyz_1 * num4 - xyz_2 * double_10;
				Point val = func_0(arg);
				double x = val.X;
				val = func_0(arg);
				OxlUsc0sJv8(x, val.Y, double_9, string_2);
				val = func_0(arg2);
				double x2 = val.X;
				val = func_0(arg2);
				OxlUsc0sJv8(x2, val.Y, double_9, string_2);
				if (num2 > 2 && (i == 0 || i == num - 1))
				{
					int num5 = num2 - 2;
					double num6 = 2.0 * double_10 / (double)(num2 - 1);
					for (int j = 1; j <= num5; j++)
					{
						double num7 = double_10 - (double)j * num6;
						XYZ arg3 = xyz_0 + xyz_1 * num4 + xyz_2 * num7;
						val = func_0(arg3);
						double x3 = val.X;
						val = func_0(arg3);
						OxlUsc0sJv8(x3, val.Y, double_9, string_2);
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void OxlUsc0sJv8(double double_7, double double_8, double double_9, string string_1)
	{
		qpvUHlrWFBf.Add(new GCwI3GZy4qmHHNy16nQV
		{
			X = double_7,
			Y = double_8,
			Radius = double_9,
			Color = string_1
		});
	}

	public void AnWUsTYtfay(double double_7, double double_8, double double_9 = 1.0)
	{
		try
		{
			if (((ShearWallDetailModel)W7DUsEwp8BL).Stories.Count == 0)
			{
				return;
			}
			ShearWallStory shearWallStory2 = SelectedStory ?? ((ShearWallDetailModel)W7DUsEwp8BL).Stories.FirstOrDefault();
			if (shearWallStory2 == null)
			{
				return;
			}
			double num = double.MaxValue;
			ShearWallSegment shearWallSegment2 = null;
			foreach (ShearWallSegment segment in shearWallStory2.Segments)
			{
				double double_10 = segment.StartPoint.X * AlEUHUA7D8G + ukFUHLIIcUO;
				double double_11 = (0.0 - segment.StartPoint.Y) * AlEUHUA7D8G + GMTUHCXbHuS;
				double double_12 = segment.EndPoint.X * AlEUHUA7D8G + ukFUHLIIcUO;
				double double_13 = (0.0 - segment.EndPoint.Y) * AlEUHUA7D8G + GMTUHCXbHuS;
				double num2 = H5RUs36tGtt(double_7, double_8, double_10, double_11, double_12, double_13);
				double num3 = segment.Thickness * AlEUHUA7D8G / 2.0;
				double num4 = Math.Max(15.0, num3 + 10.0);
				if (num2 < num4 && num2 < num)
				{
					num = num2;
					shearWallSegment2 = segment;
				}
			}
			if (shearWallSegment2 != null)
			{
				SelectedSegment = shearWallSegment2;
			}
		}
		catch (Exception)
		{
		}
	}

	private double H5RUs36tGtt(double double_7, double double_8, double double_9, double double_10, double double_11, double double_12)
	{
		double num = (double_9 - double_11) * (double_9 - double_11) + (double_10 - double_12) * (double_10 - double_12);
		if (num != 0.0)
		{
			double val = ((double_7 - double_9) * (double_11 - double_9) + (double_8 - double_10) * (double_12 - double_10)) / num;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double num2 = double_9 + val * (double_11 - double_9);
			double num3 = double_10 + val * (double_12 - double_10);
			return Math.Sqrt((double_7 - num2) * (double_7 - num2) + (double_8 - num3) * (double_8 - num3));
		}
		return Math.Sqrt((double_7 - double_9) * (double_7 - double_9) + (double_8 - double_10) * (double_8 - double_10));
	}

	private void ExecuteApply(Window window)
	{
		try
		{
			using (Transaction transaction = new Transaction(wVxUsKXUUdS, "Vẽ thép vách lõi"))
			{
				transaction.Start();
				new ShearWallRebarCreator(wVxUsKXUUdS, (ShearWallDetailModel)W7DUsEwp8BL).TrhCyDkkhGD();
				transaction.Commit();
			}
			MessageBox.Show("Hoàn tất bố trí thép cho vách lõi!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			window?.Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Có lỗi xảy ra trong quá trình vẽ thép:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void Y4pUsZcbK9K()
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (ShearWallStory story in ((ShearWallDetailModel)W7DUsEwp8BL).Stories)
		{
			foreach (ShearWallSegment segment in story.Segments)
			{
				if (!string.IsNullOrEmpty(segment.Name))
				{
					hashSet.Add(segment.Name);
				}
			}
		}
		QuickWallNames.Clear();
		foreach (string item in hashSet.OrderBy((string n) => n))
		{
			QuickWallNames.Add(new ShearWallSelectableItem
			{
				Name = item,
				IsSelected = true
			});
		}
	}

	private void WrhUsPXkKOa()
	{
		HashSet<string> hashSet = (from x in QuickWallNames
			where x.IsSelected
			select x.Name).ToHashSet();
		if (hashSet.Count == 0)
		{
			return;
		}
		TyIUH74Q8t6 = true;
		try
		{
			foreach (ShearWallStory item in QuickApplyToAllStories ? ((ShearWallDetailModel)W7DUsEwp8BL).Stories : new List<ShearWallStory> { cG9UHxAN1Py })
			{
				if (item == null)
				{
					continue;
				}
				ShearWallTopologyHelper.n4hnOH759TM(item);
				List<ShearWallTopologySegment> source = item.CachedTopology ?? ShearWallTopologyHelper.di6nOsiKRJ6(item);
				foreach (ShearWallSegment XAQZSvULvVd in item.Segments)
				{
					if (!hashSet.Contains(XAQZSvULvVd.Name))
					{
						continue;
					}
					ShearWallTopologySegment shearWallTopologySegment = source.FirstOrDefault((ShearWallTopologySegment w) => w.Segment == XAQZSvULvVd);
					if (!IsQuickLcRatioMode)
					{
						double value = ((QuickLcFixed <= 0.0) ? 600.0 : QuickLcFixed);
						XAQZSvULvVd.CustomLcStart = value;
						XAQZSvULvVd.CustomLcEnd = value;
						if (XAQZSvULvVd.HasMidConns)
						{
							XAQZSvULvVd.CustomLcMidLeft = value;
							XAQZSvULvVd.CustomLcMidRight = value;
						}
					}
					else
					{
						double num = ((QuickLcRatio <= 0.5) ? 4.0 : QuickLcRatio);
						if (shearWallTopologySegment == null || shearWallTopologySegment.MidConns == null || shearWallTopologySegment.MidConns.Count <= 0)
						{
							double num2 = ((shearWallTopologySegment != null) ? (shearWallTopologySegment.ClearLength * 304.8) : (XAQZSvULvVd.Length * 304.8));
							if (!(num2 >= 100.0))
							{
								num2 = XAQZSvULvVd.Length * 304.8;
							}
							double num3 = Math.Round(num2 / num / 50.0) * 50.0;
							if (!(num3 >= 200.0))
							{
								num3 = 200.0;
							}
							XAQZSvULvVd.CustomLcStart = num3;
							XAQZSvULvVd.CustomLcEnd = num3;
							XAQZSvULvVd.CustomLcMidLeft = null;
							XAQZSvULvVd.CustomLcMidRight = null;
						}
						else
						{
							List<ShearWallMidConnection> list = shearWallTopologySegment.MidConns.OrderBy((ShearWallMidConnection m) => m.DistFromStart).ToList();
							double num4 = ((shearWallTopologySegment.ConnStart == null) ? 0.0 : shearWallTopologySegment.ConnStart.Thickness);
							double num5 = ((shearWallTopologySegment.ConnEnd == null) ? 0.0 : shearWallTopologySegment.ConnEnd.Thickness);
							ShearWallMidConnection shearWallMidConnection2 = list[0];
							double num6 = shearWallMidConnection2.DistFromStart + shearWallTopologySegment.ExtStart;
							double thickness = shearWallMidConnection2.Thickness;
							double num7 = Math.Round(Math.Max(0.1, num6 - thickness / 2.0 - num4) * 304.8 / num / 50.0) * 50.0;
							if (!(num7 >= 200.0))
							{
								num7 = 200.0;
							}
							XAQZSvULvVd.CustomLcStart = num7;
							XAQZSvULvVd.CustomLcMidLeft = num7;
							ShearWallMidConnection shearWallMidConnection3 = list.Last();
							double num8 = shearWallMidConnection3.DistFromStart + shearWallTopologySegment.ExtStart;
							double thickness2 = shearWallMidConnection3.Thickness;
							double num9 = Math.Round(Math.Max(0.1, shearWallTopologySegment.PhysLength - num5 - (num8 + thickness2 / 2.0)) * 304.8 / num / 50.0) * 50.0;
							if (num9 < 200.0)
							{
								num9 = 200.0;
							}
							XAQZSvULvVd.CustomLcMidRight = num9;
							XAQZSvULvVd.CustomLcEnd = num9;
						}
					}
					if (QuickBdQty.HasValue && QuickBdQty.Value > 0)
					{
						XAQZSvULvVd.ZoneQuantities["Bd_Start"] = QuickBdQty.Value;
						XAQZSvULvVd.ZoneQuantities["Bd_End"] = QuickBdQty.Value;
						if (XAQZSvULvVd.HasMidConns)
						{
							for (int num10 = 0; num10 < 5; num10++)
							{
								XAQZSvULvVd.ZoneQuantities[$"Bd_Mid_{num10}_Left"] = QuickBdQty.Value;
								XAQZSvULvVd.ZoneQuantities[$"Bd_Mid_{num10}_Right"] = QuickBdQty.Value;
							}
						}
					}
					if (QuickWebQty.HasValue && QuickWebQty.Value > 0)
					{
						XAQZSvULvVd.ZoneQuantities["Web_0"] = QuickWebQty.Value;
						XAQZSvULvVd.ZoneQuantities["Web_1"] = QuickWebQty.Value;
						XAQZSvULvVd.ZoneQuantities["Web_2"] = QuickWebQty.Value;
					}
					XAQZSvULvVd.hWAnOR6dFyI();
				}
			}
		}
		finally
		{
			TyIUH74Q8t6 = false;
		}
		UpdateCanvas(refreshGridData: true);
		IsQuickLayoutOpen = false;
	}

	private void MmRUsRrDoy5()
	{
		try
		{
			string path = ShearWallConfigStorage.pu0CSlwXr5C(wVxUsKXUUdS, ((ShearWallDetailModel)W7DUsEwp8BL).HostMark);
			if (!File.Exists(path))
			{
				MessageBox.Show("Không tìm thấy file cấu hình.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			File.Delete(path);
			TyIUH74Q8t6 = true;
			try
			{
				foreach (ShearWallStory story in ((ShearWallDetailModel)W7DUsEwp8BL).Stories)
				{
					foreach (ShearWallSegment segment in story.Segments)
					{
						segment.ZoneQuantities.Clear();
						segment.CustomLcStart = null;
						segment.CustomLcEnd = null;
						segment.CustomLcMidLeft = null;
						segment.CustomLcMidRight = null;
						segment.hWAnOR6dFyI();
					}
				}
			}
			finally
			{
				TyIUH74Q8t6 = false;
			}
			UpdateCanvas(refreshGridData: true);
			MessageBox.Show("Đã xoá cấu hình hiện tại và xoá dữ liệu trên bảng nhập liệu.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi xoá cấu hình: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void YVgUsJRvnt1()
	{
		try
		{
			string text = ShearWallConfigStorage.tgJCSCRRRlO();
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			Process.Start("explorer.exe", text);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi mở thư mục: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void wwyUsDYjpDS()
	{
		try
		{
			ShearWallConfigData shearWallConfigData = new ShearWallConfigData
			{
				HostMark = ((ShearWallDetailModel)W7DUsEwp8BL).HostMark,
				Cover = ((ShearWallDetailModel)W7DUsEwp8BL).Cover,
				LapLengthMultiplier = ((ShearWallDetailModel)W7DUsEwp8BL).LapLengthMultiplier,
				FoundationHookLength = ((ShearWallDetailModel)W7DUsEwp8BL).FoundationHookLength,
				FoundationDowelLength = ((ShearWallDetailModel)W7DUsEwp8BL).FoundationDowelLength,
				SeparateFoundationDowel = ((ShearWallDetailModel)W7DUsEwp8BL).SeparateFoundationDowel,
				BottomTieOffset = ((ShearWallDetailModel)W7DUsEwp8BL).BottomTieOffset,
				ConnVertCountX = ((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountX,
				ConnVertCountY = ((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountY,
				HookLength = ((ShearWallDetailModel)W7DUsEwp8BL).HookLength,
				WaitLength = ((ShearWallDetailModel)W7DUsEwp8BL).WaitLength,
				BoundaryOffsetFromIntersection = ((ShearWallDetailModel)W7DUsEwp8BL).BoundaryOffsetFromIntersection,
				WebOffsetFromIntersection = ((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromIntersection,
				WebOffsetFromBoundary = ((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromBoundary,
				SelectedLevelParameter = ((ShearWallDetailModel)W7DUsEwp8BL).SelectedLevelParameter,
				SelectedQuantityParameter = ((ShearWallDetailModel)W7DUsEwp8BL).SelectedQuantityParameter,
				IsDiagonalAnchorRatioMode = ((ShearWallDetailModel)W7DUsEwp8BL).IsDiagonalAnchorRatioMode,
				DiagonalAnchorRatio = ((ShearWallDetailModel)W7DUsEwp8BL).DiagonalAnchorRatio,
				DiagonalAnchorFixed = ((ShearWallDetailModel)W7DUsEwp8BL).DiagonalAnchorFixed,
				IsHorizAnchorRatioMode = ((ShearWallDetailModel)W7DUsEwp8BL).IsHorizAnchorRatioMode,
				HorizAnchorRatio = ((ShearWallDetailModel)W7DUsEwp8BL).HorizAnchorRatio,
				HorizAnchorFixed = ((ShearWallDetailModel)W7DUsEwp8BL).HorizAnchorFixed,
				BdTieHookName = ((ShearWallDetailModel)W7DUsEwp8BL).BdTieHook?.Name,
				WebHorizHookName = ((ShearWallDetailModel)W7DUsEwp8BL).WebHorizHook?.Name,
				WebCrossTieBarName = ((ShearWallDetailModel)W7DUsEwp8BL).WebCrossTieBar?.Name,
				WebCrossTieSpacing = ((ShearWallDetailModel)W7DUsEwp8BL).WebCrossTieSpacing,
				CouplingBeamType = (int)((ShearWallDetailModel)W7DUsEwp8BL).CouplingBeamType,
				DiagonalMainBarName = ((ShearWallDetailModel)W7DUsEwp8BL).DiagonalMainBar?.Name,
				DiagonalTieBarName = ((ShearWallDetailModel)W7DUsEwp8BL).DiagonalTieBar?.Name,
				DiagonalTieSpacing = ((ShearWallDetailModel)W7DUsEwp8BL).DiagonalTieSpacing,
				DiagonalTieHookName = ((ShearWallDetailModel)W7DUsEwp8BL).DiagonalTieHook?.Name,
				HasBottomCornerRebar = ((ShearWallDetailModel)W7DUsEwp8BL).HasBottomCornerRebar
			};
			foreach (ShearWallStory story in ((ShearWallDetailModel)W7DUsEwp8BL).Stories)
			{
				shearWallConfigData.StoryConfigs.Add(new ShearWallStoryConfig
				{
					Index = story.Index,
					BdVertBarName = story.BdVertBar?.Name,
					BdTieBarName = story.BdTieBar?.Name,
					BdTieSpacing = story.BdTieSpacing,
					BdTieHookName = story.BdTieHook?.Name,
					WebVertBarName = story.WebVertBar?.Name,
					WebHorizBarName = story.WebHorizBar?.Name,
					WebHorizSpacing = story.WebHorizSpacing,
					WebHorizHookName = story.WebHorizHook?.Name,
					WebCrossTieBarName = story.WebCrossTieBar?.Name,
					WebCrossTieSpacing = story.WebCrossTieSpacing,
					HasBottomCornerRebar = story.HasBottomCornerRebar,
					CouplingBeamType = (int)story.CouplingBeamType,
					DiagonalMainBarName = story.DiagonalMainBar?.Name,
					DiagonalTieBarName = story.DiagonalTieBar?.Name,
					DiagonalTieSpacing = story.DiagonalTieSpacing,
					DiagonalTieHookName = story.DiagonalTieHook?.Name
				});
				foreach (ShearWallSegment segment in story.Segments)
				{
					shearWallConfigData.SegmentConfigs.Add(new ShearWallSegmentConfig
					{
						ElementId = segment.Id,
						Name = segment.Name,
						CustomLcStart = segment.CustomLcStart,
						CustomLcEnd = segment.CustomLcEnd,
						CustomLcMidLeft = segment.CustomLcMidLeft,
						CustomLcMidRight = segment.CustomLcMidRight,
						CustomBdVertCountStart = segment.CustomBdVertCountStart,
						CustomBdVertCountEnd = segment.CustomBdVertCountEnd,
						CustomBdVertCountMid = segment.CustomBdVertCountMid,
						ZoneQuantities = new Dictionary<string, int>(segment.ZoneQuantities)
					});
				}
			}
			ShearWallConfigStorage.vjACSMe4ugh(wVxUsKXUUdS, ((ShearWallDetailModel)W7DUsEwp8BL).HostMark, shearWallConfigData);
			MessageBox.Show("Đã lưu cấu hình thép cho vách này!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi lưu cấu hình:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void EoxUsbURl9B()
	{
		try
		{
			ShearWallConfigData X5LZSrCTRrm = ShearWallConfigStorage.T5ZCS9vk9rk(wVxUsKXUUdS, ((ShearWallDetailModel)W7DUsEwp8BL).HostMark);
			if (X5LZSrCTRrm == null)
			{
				return;
			}
			TyIUH74Q8t6 = true;
			((ShearWallDetailModel)W7DUsEwp8BL).Cover = X5LZSrCTRrm.Cover;
			((ShearWallDetailModel)W7DUsEwp8BL).LapLengthMultiplier = ((X5LZSrCTRrm.LapLengthMultiplier <= 0.0) ? 40.0 : X5LZSrCTRrm.LapLengthMultiplier);
			((ShearWallDetailModel)W7DUsEwp8BL).FoundationHookLength = ((X5LZSrCTRrm.FoundationHookLength <= 0.0) ? 300.0 : X5LZSrCTRrm.FoundationHookLength);
			((ShearWallDetailModel)W7DUsEwp8BL).FoundationDowelLength = ((X5LZSrCTRrm.FoundationDowelLength <= 0.0) ? 500.0 : X5LZSrCTRrm.FoundationDowelLength);
			((ShearWallDetailModel)W7DUsEwp8BL).SeparateFoundationDowel = X5LZSrCTRrm.SeparateFoundationDowel;
			((ShearWallDetailModel)W7DUsEwp8BL).BottomTieOffset = X5LZSrCTRrm.BottomTieOffset;
			((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountX = X5LZSrCTRrm.ConnVertCountX;
			((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountY = X5LZSrCTRrm.ConnVertCountY;
			((ShearWallDetailModel)W7DUsEwp8BL).HookLength = X5LZSrCTRrm.HookLength;
			((ShearWallDetailModel)W7DUsEwp8BL).WaitLength = X5LZSrCTRrm.WaitLength;
			((ShearWallDetailModel)W7DUsEwp8BL).BoundaryOffsetFromIntersection = X5LZSrCTRrm.BoundaryOffsetFromIntersection;
			((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromIntersection = ((X5LZSrCTRrm.WebOffsetFromIntersection <= 0.0) ? 50.0 : X5LZSrCTRrm.WebOffsetFromIntersection);
			((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromBoundary = ((X5LZSrCTRrm.WebOffsetFromBoundary <= 0.0) ? 50.0 : X5LZSrCTRrm.WebOffsetFromBoundary);
			((ShearWallDetailModel)W7DUsEwp8BL).SelectedLevelParameter = X5LZSrCTRrm.SelectedLevelParameter;
			((ShearWallDetailModel)W7DUsEwp8BL).SelectedQuantityParameter = X5LZSrCTRrm.SelectedQuantityParameter;
			((ShearWallDetailModel)W7DUsEwp8BL).IsDiagonalAnchorRatioMode = X5LZSrCTRrm.IsDiagonalAnchorRatioMode;
			((ShearWallDetailModel)W7DUsEwp8BL).DiagonalAnchorRatio = ((X5LZSrCTRrm.DiagonalAnchorRatio <= 0.0) ? 40.0 : X5LZSrCTRrm.DiagonalAnchorRatio);
			((ShearWallDetailModel)W7DUsEwp8BL).DiagonalAnchorFixed = ((X5LZSrCTRrm.DiagonalAnchorFixed <= 0.0) ? 650.0 : X5LZSrCTRrm.DiagonalAnchorFixed);
			((ShearWallDetailModel)W7DUsEwp8BL).IsHorizAnchorRatioMode = X5LZSrCTRrm.IsHorizAnchorRatioMode;
			((ShearWallDetailModel)W7DUsEwp8BL).HorizAnchorRatio = ((X5LZSrCTRrm.HorizAnchorRatio <= 0.0) ? 40.0 : X5LZSrCTRrm.HorizAnchorRatio);
			((ShearWallDetailModel)W7DUsEwp8BL).HorizAnchorFixed = ((X5LZSrCTRrm.HorizAnchorFixed <= 0.0) ? 500.0 : X5LZSrCTRrm.HorizAnchorFixed);
			if (!string.IsNullOrEmpty(X5LZSrCTRrm.BdTieHookName))
			{
				((ShearWallDetailModel)W7DUsEwp8BL).BdTieHook = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableHookTypes.FirstOrDefault((RebarHookTypeItem h) => h.Name == X5LZSrCTRrm.BdTieHookName) ?? ((ShearWallDetailModel)W7DUsEwp8BL).BdTieHook;
			}
			if (!string.IsNullOrEmpty(X5LZSrCTRrm.WebHorizHookName))
			{
				((ShearWallDetailModel)W7DUsEwp8BL).WebHorizHook = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableHookTypes.FirstOrDefault((RebarHookTypeItem h) => h.Name == X5LZSrCTRrm.WebHorizHookName) ?? ((ShearWallDetailModel)W7DUsEwp8BL).WebHorizHook;
			}
			if (!string.IsNullOrEmpty(X5LZSrCTRrm.WebCrossTieBarName))
			{
				((ShearWallDetailModel)W7DUsEwp8BL).WebCrossTieBar = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableBarTypes.FirstOrDefault((RebarBarTypeItem b) => b.Name == X5LZSrCTRrm.WebCrossTieBarName) ?? ((ShearWallDetailModel)W7DUsEwp8BL).WebCrossTieBar;
			}
			((ShearWallDetailModel)W7DUsEwp8BL).WebCrossTieSpacing = ((X5LZSrCTRrm.WebCrossTieSpacing <= 0.0) ? 400.0 : X5LZSrCTRrm.WebCrossTieSpacing);
			((ShearWallDetailModel)W7DUsEwp8BL).CouplingBeamType = (CouplingBeamDiagonalType)X5LZSrCTRrm.CouplingBeamType;
			if (!string.IsNullOrEmpty(X5LZSrCTRrm.DiagonalMainBarName))
			{
				((ShearWallDetailModel)W7DUsEwp8BL).DiagonalMainBar = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableBarTypes.FirstOrDefault((RebarBarTypeItem b) => b.Name == X5LZSrCTRrm.DiagonalMainBarName) ?? ((ShearWallDetailModel)W7DUsEwp8BL).DiagonalMainBar;
			}
			if (!string.IsNullOrEmpty(X5LZSrCTRrm.DiagonalTieBarName))
			{
				((ShearWallDetailModel)W7DUsEwp8BL).DiagonalTieBar = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableBarTypes.FirstOrDefault((RebarBarTypeItem b) => b.Name == X5LZSrCTRrm.DiagonalTieBarName) ?? ((ShearWallDetailModel)W7DUsEwp8BL).DiagonalTieBar;
			}
			((ShearWallDetailModel)W7DUsEwp8BL).DiagonalTieSpacing = ((X5LZSrCTRrm.DiagonalTieSpacing <= 0.0) ? 100.0 : X5LZSrCTRrm.DiagonalTieSpacing);
			if (!string.IsNullOrEmpty(X5LZSrCTRrm.DiagonalTieHookName))
			{
				((ShearWallDetailModel)W7DUsEwp8BL).DiagonalTieHook = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableHookTypes.FirstOrDefault((RebarHookTypeItem b) => b.Name == X5LZSrCTRrm.DiagonalTieHookName) ?? ((ShearWallDetailModel)W7DUsEwp8BL).DiagonalTieHook;
			}
			((ShearWallDetailModel)W7DUsEwp8BL).HasBottomCornerRebar = X5LZSrCTRrm.HasBottomCornerRebar;
			foreach (ShearWallStory VcIZS0cc9fB in ((ShearWallDetailModel)W7DUsEwp8BL).Stories)
			{
				ShearWallStoryConfig d26ZS7YZvk4 = X5LZSrCTRrm.StoryConfigs.FirstOrDefault((ShearWallStoryConfig s) => s.Index == VcIZS0cc9fB.Index);
				if (d26ZS7YZvk4 != null)
				{
					if (!string.IsNullOrEmpty(d26ZS7YZvk4.BdVertBarName))
					{
						VcIZS0cc9fB.BdVertBar = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableBarTypes.FirstOrDefault((RebarBarTypeItem b) => b.Name == d26ZS7YZvk4.BdVertBarName) ?? VcIZS0cc9fB.BdVertBar;
					}
					if (!string.IsNullOrEmpty(d26ZS7YZvk4.BdTieBarName))
					{
						VcIZS0cc9fB.BdTieBar = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableBarTypes.FirstOrDefault((RebarBarTypeItem b) => b.Name == d26ZS7YZvk4.BdTieBarName) ?? VcIZS0cc9fB.BdTieBar;
					}
					VcIZS0cc9fB.BdTieSpacing = d26ZS7YZvk4.BdTieSpacing;
					if (!string.IsNullOrEmpty(d26ZS7YZvk4.BdTieHookName))
					{
						VcIZS0cc9fB.BdTieHook = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableHookTypes.FirstOrDefault((RebarHookTypeItem b) => b.Name == d26ZS7YZvk4.BdTieHookName) ?? VcIZS0cc9fB.BdTieHook;
					}
					if (!string.IsNullOrEmpty(d26ZS7YZvk4.WebVertBarName))
					{
						VcIZS0cc9fB.WebVertBar = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableBarTypes.FirstOrDefault((RebarBarTypeItem b) => b.Name == d26ZS7YZvk4.WebVertBarName) ?? VcIZS0cc9fB.WebVertBar;
					}
					if (!string.IsNullOrEmpty(d26ZS7YZvk4.WebHorizBarName))
					{
						VcIZS0cc9fB.WebHorizBar = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableBarTypes.FirstOrDefault((RebarBarTypeItem b) => b.Name == d26ZS7YZvk4.WebHorizBarName) ?? VcIZS0cc9fB.WebHorizBar;
					}
					VcIZS0cc9fB.WebHorizSpacing = d26ZS7YZvk4.WebHorizSpacing;
					if (!string.IsNullOrEmpty(d26ZS7YZvk4.WebHorizHookName))
					{
						VcIZS0cc9fB.WebHorizHook = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableHookTypes.FirstOrDefault((RebarHookTypeItem b) => b.Name == d26ZS7YZvk4.WebHorizHookName) ?? VcIZS0cc9fB.WebHorizHook;
					}
					if (!string.IsNullOrEmpty(d26ZS7YZvk4.WebCrossTieBarName))
					{
						VcIZS0cc9fB.WebCrossTieBar = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableBarTypes.FirstOrDefault((RebarBarTypeItem b) => b.Name == d26ZS7YZvk4.WebCrossTieBarName) ?? VcIZS0cc9fB.WebCrossTieBar;
					}
					VcIZS0cc9fB.WebCrossTieSpacing = d26ZS7YZvk4.WebCrossTieSpacing;
					VcIZS0cc9fB.HasBottomCornerRebar = d26ZS7YZvk4.HasBottomCornerRebar;
					VcIZS0cc9fB.CouplingBeamType = (CouplingBeamDiagonalType)d26ZS7YZvk4.CouplingBeamType;
					if (!string.IsNullOrEmpty(d26ZS7YZvk4.DiagonalMainBarName))
					{
						VcIZS0cc9fB.DiagonalMainBar = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableBarTypes.FirstOrDefault((RebarBarTypeItem b) => b.Name == d26ZS7YZvk4.DiagonalMainBarName) ?? VcIZS0cc9fB.DiagonalMainBar;
					}
					if (!string.IsNullOrEmpty(d26ZS7YZvk4.DiagonalTieBarName))
					{
						VcIZS0cc9fB.DiagonalTieBar = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableBarTypes.FirstOrDefault((RebarBarTypeItem b) => b.Name == d26ZS7YZvk4.DiagonalTieBarName) ?? VcIZS0cc9fB.DiagonalTieBar;
					}
					VcIZS0cc9fB.DiagonalTieSpacing = ((d26ZS7YZvk4.DiagonalTieSpacing <= 0.0) ? 100.0 : d26ZS7YZvk4.DiagonalTieSpacing);
					if (!string.IsNullOrEmpty(d26ZS7YZvk4.DiagonalTieHookName))
					{
						VcIZS0cc9fB.DiagonalTieHook = ((ShearWallDetailModel)W7DUsEwp8BL).AvailableHookTypes.FirstOrDefault((RebarHookTypeItem b) => b.Name == d26ZS7YZvk4.DiagonalTieHookName) ?? VcIZS0cc9fB.DiagonalTieHook;
					}
				}
				foreach (ShearWallSegment c7FZSqKbpqO in VcIZS0cc9fB.Segments)
				{
					ShearWallSegmentConfig shearWallSegmentConfig = X5LZSrCTRrm.SegmentConfigs.FirstOrDefault((ShearWallSegmentConfig sc) => sc.ElementId == c7FZSqKbpqO.Id || sc.Name == c7FZSqKbpqO.Name);
					if (shearWallSegmentConfig != null)
					{
						c7FZSqKbpqO.CustomLcStart = shearWallSegmentConfig.CustomLcStart;
						c7FZSqKbpqO.CustomLcEnd = shearWallSegmentConfig.CustomLcEnd;
						c7FZSqKbpqO.CustomLcMidLeft = shearWallSegmentConfig.CustomLcMidLeft;
						c7FZSqKbpqO.CustomLcMidRight = shearWallSegmentConfig.CustomLcMidRight;
						c7FZSqKbpqO.CustomBdVertCountStart = shearWallSegmentConfig.CustomBdVertCountStart;
						c7FZSqKbpqO.CustomBdVertCountEnd = shearWallSegmentConfig.CustomBdVertCountEnd;
						c7FZSqKbpqO.CustomBdVertCountMid = shearWallSegmentConfig.CustomBdVertCountMid;
						if (shearWallSegmentConfig.ZoneQuantities != null)
						{
							c7FZSqKbpqO.ZoneQuantities = new Dictionary<string, int>(shearWallSegmentConfig.ZoneQuantities);
							c7FZSqKbpqO.hWAnOR6dFyI();
						}
					}
				}
			}
			TyIUH74Q8t6 = false;
		}
		catch (Exception)
		{
			TyIUH74Q8t6 = false;
		}
	}

	private void vnuUsvKccuu()
	{
		try
		{
			foreach (ShearWallStory story in ((ShearWallDetailModel)W7DUsEwp8BL).Stories)
			{
				ShearWallTopologyHelper.n4hnOH759TM(story);
				List<ShearWallTopologySegment> cachedTopology = story.CachedTopology;
				double num = ((ShearWallDetailModel)W7DUsEwp8BL).Cover / 304.8;
				double num2 = story.BdTieSpacing / 304.8;
				double num3 = 250.0 / 381.0;
				if (!(num2 > 0.001))
				{
					num2 = 250.0 / 381.0;
				}
				if (!(num3 > 0.001))
				{
					num3 = 250.0 / 381.0;
				}
				foreach (ShearWallTopologySegment item3 in cachedTopology)
				{
					if (item3.Segment == null)
					{
						continue;
					}
					ShearWallSegment segment = item3.Segment;
					segment.DefaultZoneQuantities.Clear();
					_ = item3.Thickness;
					double num4 = ((story.BdTieBar != null) ? story.BdTieBar.BarModelDiameter : (25.0 / 762.0));
					double num5 = ((story.BdVertBar == null) ? (15.0 / 254.0) : story.BdVertBar.BarModelDiameter);
					double num6 = num + num4 + num5 / 2.0;
					double num7 = num4 / 2.0 + num5 / 2.0;
					double num8 = ((((ShearWallDetailModel)W7DUsEwp8BL).BoundaryOffsetFromIntersection <= 0.0) ? num7 : (((ShearWallDetailModel)W7DUsEwp8BL).BoundaryOffsetFromIntersection / 304.8));
					double lcStart = item3.LcStart;
					double lcEnd = item3.LcEnd;
					double physLength = item3.PhysLength;
					double num9 = ((item3.ConnStart == null) ? 0.0 : item3.ConnStart.Thickness);
					double num10 = ((item3.ConnEnd == null) ? 0.0 : item3.ConnEnd.Thickness);
					if (!(lcStart <= 0.0))
					{
						double num11 = ((num9 != 0.0) ? (num9 + num8) : num6);
						double num12 = num9 + lcStart - num7;
						if (num12 > num11)
						{
							int num13 = (int)Math.Ceiling((num12 - num11) / num2) + 1;
							if (num13 >= 2)
							{
								segment.DefaultZoneQuantities["Bd_Start"] = num13;
							}
						}
					}
					if (!(lcEnd <= 0.0))
					{
						double num14 = physLength - (num10 + lcEnd - num7);
						double num15 = physLength - ((num10 != 0.0) ? (num10 + num8) : num6);
						if (num15 > num14)
						{
							int num16 = (int)Math.Ceiling((num15 - num14) / num2) + 1;
							if (num16 >= 2)
							{
								segment.DefaultZoneQuantities["Bd_End"] = num16;
							}
						}
					}
					if (item3.MidConns != null && item3.MidConns.Count > 0)
					{
						List<ShearWallMidConnection> list = item3.MidConns.OrderBy((ShearWallMidConnection m) => m.DistFromStart).ToList();
						for (int num17 = 0; num17 < list.Count; num17++)
						{
							ShearWallMidConnection shearWallMidConnection2 = list[num17];
							double num18 = shearWallMidConnection2.DistFromStart + item3.ExtStart;
							double thickness = shearWallMidConnection2.Thickness;
							double valueOrDefault = item3.LcMidLeft.GetValueOrDefault();
							double valueOrDefault2 = item3.LcMidRight.GetValueOrDefault();
							if (valueOrDefault > 0.01)
							{
								double num19 = num18 - (valueOrDefault + thickness / 2.0 - num7);
								double num20 = num18 - (thickness / 2.0 + num8);
								if (num20 > num19)
								{
									int num21 = (int)Math.Ceiling((num20 - num19) / num2) + 1;
									if (num21 >= 2)
									{
										segment.DefaultZoneQuantities[$"Bd_Mid_{num17}_Left"] = num21;
									}
								}
							}
							if (!(valueOrDefault2 > 0.01))
							{
								continue;
							}
							double num22 = num18 + (thickness / 2.0 + num8);
							double num23 = num18 + (valueOrDefault2 + thickness / 2.0 - num7);
							if (num23 > num22)
							{
								int num24 = (int)Math.Ceiling((num23 - num22) / num2) + 1;
								if (num24 >= 2)
								{
									segment.DefaultZoneQuantities[$"Bd_Mid_{num17}_Right"] = num24;
								}
							}
						}
					}
					List<Tuple<double, double>> list2 = new List<Tuple<double, double>>();
					double num25 = ((item3.ConnStart != null) ? num9 : 0.0) + lcStart;
					if (!(num25 <= 0.0))
					{
						list2.Add(new Tuple<double, double>(0.0, num25));
					}
					double num26 = ((item3.ConnEnd == null) ? 0.0 : num10) + lcEnd;
					if (!(num26 <= 0.0))
					{
						list2.Add(new Tuple<double, double>(physLength - num26, physLength));
					}
					if (item3.MidConns != null && item3.MidConns.Count > 0)
					{
						List<ShearWallMidConnection> list3 = item3.MidConns.OrderBy((ShearWallMidConnection m) => m.DistFromStart).ToList();
						for (int num27 = 0; num27 < list3.Count; num27++)
						{
							ShearWallMidConnection shearWallMidConnection3 = list3[num27];
							double num28 = shearWallMidConnection3.DistFromStart + item3.ExtStart;
							double thickness2 = shearWallMidConnection3.Thickness;
							double valueOrDefault3 = item3.LcMidLeft.GetValueOrDefault();
							double valueOrDefault4 = item3.LcMidRight.GetValueOrDefault();
							double val = valueOrDefault3 + valueOrDefault4 + thickness2;
							double num29 = thickness2;
							if (!(valueOrDefault3 <= 0.01) || valueOrDefault4 > 0.01)
							{
								num29 = Math.Max(thickness2, val);
							}
							if (num29 > 0.0)
							{
								list2.Add(new Tuple<double, double>(num28 - num29 / 2.0, num28 + num29 / 2.0));
							}
						}
					}
					list2 = list2.OrderBy((Tuple<double, double> e) => e.Item1).ToList();
					List<Tuple<double, double>> list4 = new List<Tuple<double, double>>();
					if (list2.Count > 0)
					{
						list4.Add(list2[0]);
						for (int num30 = 1; num30 < list2.Count; num30++)
						{
							Tuple<double, double> tuple = list4[list4.Count - 1];
							if (list2[num30].Item1 > tuple.Item2)
							{
								list4.Add(list2[num30]);
							}
							else
							{
								list4[list4.Count - 1] = new Tuple<double, double>(tuple.Item1, Math.Max(tuple.Item2, list2[num30].Item2));
							}
						}
					}
					List<Tuple<double, double>> list5 = new List<Tuple<double, double>>();
					double num31 = 0.0;
					foreach (Tuple<double, double> item4 in list4)
					{
						if (!(item4.Item1 <= num31 + 0.01))
						{
							list5.Add(new Tuple<double, double>(num31, item4.Item1));
						}
						if (item4.Item2 > num31)
						{
							num31 = item4.Item2;
						}
					}
					if (!(num31 >= physLength - 0.01))
					{
						list5.Add(new Tuple<double, double>(num31, physLength));
					}
					for (int num32 = 0; num32 < list5.Count; num32++)
					{
						double item = list5[num32].Item1;
						double item2 = list5[num32].Item2;
						double num33 = JSNUsxQ6UaL(item3, item, ((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromBoundary / 304.8, ((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromIntersection / 304.8);
						double num34 = JSNUsxQ6UaL(item3, item2, ((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromBoundary / 304.8, ((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromIntersection / 304.8);
						double num35 = item + num33;
						double num36 = item2 - num34 - num35;
						if (num36 > 0.0)
						{
							string key = $"Web_{num32}";
							int num37 = (int)Math.Ceiling(num36 / num3) + 1;
							if (num37 > 0)
							{
								segment.DefaultZoneQuantities[key] = num37;
							}
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void S0AUsBux1L9()
	{
		bool tyIUH74Q8t = TyIUH74Q8t6;
		TyIUH74Q8t6 = true;
		try
		{
			foreach (ShearWallStory story in ((ShearWallDetailModel)W7DUsEwp8BL).Stories)
			{
				foreach (ShearWallSegment segment in story.Segments)
				{
					segment.CustomLcStart = null;
					segment.CustomLcEnd = null;
					segment.CustomLcMidLeft = null;
					segment.CustomLcMidRight = null;
					segment.CustomBdVertCountStart = null;
					segment.CustomBdVertCountEnd = null;
					segment.CustomBdVertCountMid = null;
					segment.ZoneQuantities.Clear();
					segment.ZoneTransverseCount.Clear();
				}
			}
		}
		finally
		{
			TyIUH74Q8t6 = tyIUH74Q8t;
		}
		UpdateCanvas(refreshGridData: true);
		foreach (ShearWallSegment currentSegment in CurrentSegments)
		{
			currentSegment.hWAnOR6dFyI();
		}
	}

	private void qJkUsGum3yn(ShearWallSegment shearWallSegment_0)
	{
		if (shearWallSegment_0 != null)
		{
			LcwUs4Rove8 = new uV44X6Zy5YfdCDStPGOf
			{
				CustomLcStart = shearWallSegment_0.CustomLcStart,
				CustomLcEnd = shearWallSegment_0.CustomLcEnd,
				CustomLcMidLeft = shearWallSegment_0.CustomLcMidLeft,
				CustomLcMidRight = shearWallSegment_0.CustomLcMidRight,
				CustomBdVertCountStart = shearWallSegment_0.CustomBdVertCountStart,
				CustomBdVertCountEnd = shearWallSegment_0.CustomBdVertCountEnd,
				CustomBdVertCountMid = shearWallSegment_0.CustomBdVertCountMid,
				ZoneQuantities = new Dictionary<string, int>(shearWallSegment_0.ZoneQuantities),
				ZoneTransverseCount = new Dictionary<string, int>(shearWallSegment_0.ZoneTransverseCount)
			};
		}
	}

	private void XtVUshKWJJ4(ShearWallSegment shearWallSegment_0)
	{
		if (shearWallSegment_0 == null || LcwUs4Rove8 == null)
		{
			return;
		}
		bool tyIUH74Q8t = TyIUH74Q8t6;
		TyIUH74Q8t6 = true;
		try
		{
			shearWallSegment_0.CustomLcStart = LcwUs4Rove8.CustomLcStart;
			shearWallSegment_0.CustomLcEnd = LcwUs4Rove8.CustomLcEnd;
			shearWallSegment_0.CustomLcMidLeft = LcwUs4Rove8.CustomLcMidLeft;
			shearWallSegment_0.CustomLcMidRight = LcwUs4Rove8.CustomLcMidRight;
			shearWallSegment_0.CustomBdVertCountStart = LcwUs4Rove8.CustomBdVertCountStart;
			shearWallSegment_0.CustomBdVertCountEnd = LcwUs4Rove8.CustomBdVertCountEnd;
			shearWallSegment_0.CustomBdVertCountMid = LcwUs4Rove8.CustomBdVertCountMid;
			shearWallSegment_0.ZoneQuantities.Clear();
			foreach (KeyValuePair<string, int> zoneQuantity in LcwUs4Rove8.ZoneQuantities)
			{
				shearWallSegment_0.ZoneQuantities[zoneQuantity.Key] = zoneQuantity.Value;
			}
			shearWallSegment_0.ZoneTransverseCount.Clear();
			foreach (KeyValuePair<string, int> item in LcwUs4Rove8.ZoneTransverseCount)
			{
				shearWallSegment_0.ZoneTransverseCount[item.Key] = item.Value;
			}
		}
		finally
		{
			TyIUH74Q8t6 = tyIUH74Q8t;
		}
		lY4UsQBwky8(shearWallSegment_0);
		shearWallSegment_0.hWAnOR6dFyI();
		UpdateCanvas(refreshGridData: true);
	}

	private void c7kUswujrsn(ShearWallSegment shearWallSegment_0)
	{
		if (shearWallSegment_0 != null)
		{
			bool tyIUH74Q8t = TyIUH74Q8t6;
			TyIUH74Q8t6 = true;
			try
			{
				shearWallSegment_0.CustomLcStart = null;
				shearWallSegment_0.CustomLcEnd = null;
				shearWallSegment_0.CustomLcMidLeft = null;
				shearWallSegment_0.CustomLcMidRight = null;
				shearWallSegment_0.CustomBdVertCountStart = null;
				shearWallSegment_0.CustomBdVertCountEnd = null;
				shearWallSegment_0.CustomBdVertCountMid = null;
				shearWallSegment_0.ZoneQuantities.Clear();
				shearWallSegment_0.ZoneTransverseCount.Clear();
			}
			finally
			{
				TyIUH74Q8t6 = tyIUH74Q8t;
			}
			lY4UsQBwky8(shearWallSegment_0);
			shearWallSegment_0.hWAnOR6dFyI();
			UpdateCanvas(refreshGridData: true);
		}
	}

	private void lY4UsQBwky8(ShearWallSegment shearWallSegment_0)
	{
		if (shearWallSegment_0 == null)
		{
			return;
		}
		bool tyIUH74Q8t = TyIUH74Q8t6;
		TyIUH74Q8t6 = true;
		try
		{
			foreach (ShearWallStory story in ((ShearWallDetailModel)W7DUsEwp8BL).Stories)
			{
				foreach (ShearWallSegment segment in story.Segments)
				{
					if (segment == shearWallSegment_0 || !(segment.Name == shearWallSegment_0.Name))
					{
						continue;
					}
					segment.CustomLcStart = shearWallSegment_0.CustomLcStart;
					segment.CustomLcEnd = shearWallSegment_0.CustomLcEnd;
					segment.CustomLcMidLeft = shearWallSegment_0.CustomLcMidLeft;
					segment.CustomLcMidRight = shearWallSegment_0.CustomLcMidRight;
					segment.CustomBdVertCountStart = shearWallSegment_0.CustomBdVertCountStart;
					segment.CustomBdVertCountEnd = shearWallSegment_0.CustomBdVertCountEnd;
					segment.CustomBdVertCountMid = shearWallSegment_0.CustomBdVertCountMid;
					segment.ZoneQuantities.Clear();
					foreach (KeyValuePair<string, int> zoneQuantity in shearWallSegment_0.ZoneQuantities)
					{
						segment.ZoneQuantities[zoneQuantity.Key] = zoneQuantity.Value;
					}
					segment.ZoneTransverseCount.Clear();
					foreach (KeyValuePair<string, int> item in shearWallSegment_0.ZoneTransverseCount)
					{
						segment.ZoneTransverseCount[item.Key] = item.Value;
					}
					segment.hWAnOR6dFyI();
				}
			}
		}
		finally
		{
			TyIUH74Q8t6 = tyIUH74Q8t;
		}
	}

	public void bBNUs6XmBHt()
	{
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b81: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b86: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_144f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1454: Unknown result type (might be due to invalid IL or missing references)
		//IL_1467: Unknown result type (might be due to invalid IL or missing references)
		//IL_146c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1481: Unknown result type (might be due to invalid IL or missing references)
		//IL_1486: Unknown result type (might be due to invalid IL or missing references)
		//IL_149b: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1204: Unknown result type (might be due to invalid IL or missing references)
		//IL_1217: Unknown result type (might be due to invalid IL or missing references)
		//IL_121c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1231: Unknown result type (might be due to invalid IL or missing references)
		//IL_1236: Unknown result type (might be due to invalid IL or missing references)
		//IL_124b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1250: Unknown result type (might be due to invalid IL or missing references)
		//IL_1504: Unknown result type (might be due to invalid IL or missing references)
		//IL_1509: Unknown result type (might be due to invalid IL or missing references)
		//IL_151c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1521: Unknown result type (might be due to invalid IL or missing references)
		//IL_1536: Unknown result type (might be due to invalid IL or missing references)
		//IL_153b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1550: Unknown result type (might be due to invalid IL or missing references)
		//IL_1555: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_12de: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1001: Unknown result type (might be due to invalid IL or missing references)
		//IL_1006: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1062: Unknown result type (might be due to invalid IL or missing references)
		//IL_1067: Unknown result type (might be due to invalid IL or missing references)
		//IL_107a: Unknown result type (might be due to invalid IL or missing references)
		//IL_107f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1094: Unknown result type (might be due to invalid IL or missing references)
		//IL_1099: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b20: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ElevationLines.Clear();
			ElevationShapes.Clear();
			ElevationTexts.Clear();
			List<ShearWallStory> list = ((ShearWallDetailModel)W7DUsEwp8BL).Stories.OrderBy((ShearWallStory s) => s.Index).ToList();
			ShearWallStory shearWallStory2 = list[0];
			if (shearWallStory2.Segments == null || shearWallStory2.Segments.Count == 0)
			{
				return;
			}
			List<string> list2 = new List<string>();
			foreach (ShearWallSegment segment in shearWallStory2.Segments)
			{
				string item = (segment.IsSubSegment ? (segment.ParentWallName ?? "W2") : segment.Name);
				if (!list2.Contains(item))
				{
					list2.Add(item);
				}
			}
			foreach (string item6 in list2)
			{
				if (!AvailableElevationSegments.Contains(item6))
				{
					AvailableElevationSegments.Add(item6);
				}
			}
			for (int num = AvailableElevationSegments.Count - 1; num >= 0; num--)
			{
				if (!list2.Contains(AvailableElevationSegments[num]))
				{
					AvailableElevationSegments.RemoveAt(num);
				}
			}
			string rOlZSKyfOFR = null;
			if (SelectedSegment != null)
			{
				rOlZSKyfOFR = (SelectedSegment.IsSubSegment ? (SelectedSegment.ParentWallName ?? "W2") : SelectedSegment.Name);
			}
			if (string.IsNullOrEmpty(rOlZSKyfOFR) || !list2.Contains(rOlZSKyfOFR))
			{
				rOlZSKyfOFR = ((ShearWallDetailModel)W7DUsEwp8BL).SelectedElevationSegmentName;
			}
			if (string.IsNullOrEmpty(rOlZSKyfOFR) || !list2.Contains(rOlZSKyfOFR))
			{
				rOlZSKyfOFR = ((list2.Count <= 0) ? shearWallStory2.Segments[0].Name : list2[0]);
			}
			if (((ShearWallDetailModel)W7DUsEwp8BL).SelectedElevationSegmentName != rOlZSKyfOFR)
			{
				((ShearWallDetailModel)W7DUsEwp8BL).SelectedElevationSegmentName = rOlZSKyfOFR;
				OnPropertyChanged("SelectedElevationSegmentName");
			}
			List<ShearWallSegment> list3 = (from s in shearWallStory2.Segments
				where s.Name == rOlZSKyfOFR || (s.IsSubSegment && s.ParentWallName == rOlZSKyfOFR)
				orderby s.SubSegmentIndex
				select s).ToList();
			if (list3.Count == 0)
			{
				list3 = new List<ShearWallSegment> { shearWallStory2.Segments[0] };
			}
			ShearWallSegment shearWallSegment2 = list3[0];
			XYZ startPoint = list3.First().StartPoint;
			double num2 = (list3.Last().EndPoint - startPoint).GetLength().swCnd3aqcXu();
			if (!(num2 >= 100.0))
			{
				num2 = shearWallSegment2.Length.swCnd3aqcXu();
			}
			double value = shearWallSegment2.Thickness.swCnd3aqcXu();
			double num3 = list.Sum((ShearWallStory s) => ((s.Height <= 0.0) ? 10.0 : s.Height).swCnd3aqcXu());
			double num4 = ((((ShearWallDetailModel)W7DUsEwp8BL).FoundationDowelLength <= 0.0) ? 500.0 : ((ShearWallDetailModel)W7DUsEwp8BL).FoundationDowelLength);
			double num5 = ((((ShearWallDetailModel)W7DUsEwp8BL).HookLength <= 0.0) ? 300.0 : ((ShearWallDetailModel)W7DUsEwp8BL).HookLength);
			double val = num3 + num4 + num5 + 200.0;
			double num6 = ((TJ2UHiUwMrN <= 100.0) ? 950.0 : TJ2UHiUwMrN);
			double num7 = ((bqTUHeTEjY2 <= 100.0) ? 650.0 : bqTUHeTEjY2);
			double num8 = 90.0;
			double num9 = 70.0;
			double num10 = 75.0;
			double num11 = 85.0;
			double num12 = Math.Max(100.0, num6 - num8 - num9);
			double num13 = Math.Max(100.0, num7 - num10 - num11);
			double val2 = num12 / Math.Max(num2, 400.0);
			double val3 = num13 / Math.Max(val, 400.0);
			double num14 = Math.Min(val2, val3);
			if (double.IsNaN(num14) || double.IsInfinity(num14) || num14 <= 0.0)
			{
				num14 = 0.08;
			}
			double num15 = num2 * num14;
			double num16 = num8 + (num12 - num15) * 0.5;
			double num17 = num7 - num11 - num4 * num14;
			double num18 = num16 + num15;
			double num19 = num17;
			double num20 = 0.0;
			for (int num21 = 0; num21 < list.Count; num21++)
			{
				ShearWallStory shearWallStory3 = list[num21];
				double num22 = ((shearWallStory3.Height <= 0.0) ? 10.0 : shearWallStory3.Height).swCnd3aqcXu();
				double num23 = num19 - num22 * num14;
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num16 - 55.0,
					Y1 = num19,
					X2 = num18 + 45.0,
					Y2 = num19,
					Stroke = "#475569",
					Thickness = 1.0,
					StrokeDashArray = "4,2"
				});
				string text = ((num20 < 0.0) ? $"{num20 / 1000.0:F3}" : $"+{num20 / 1000.0:F3}");
				ElevationTexts.Add(new PreviewTextItem
				{
					X = num16 - 75.0,
					Y = num19 - 14.0,
					Text = (shearWallStory3.LevelName ?? $"T{num21 + 1}"),
					Color = "#38BDF8",
					FontSize = 10.5,
					FontWeight = "Bold"
				});
				ElevationTexts.Add(new PreviewTextItem
				{
					X = num16 - 75.0,
					Y = num19 + 1.0,
					Text = text,
					Color = "#94A3B8",
					FontSize = 8.5,
					FontWeight = "Normal"
				});
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num16 - 18.0,
					Y1 = num19,
					X2 = num16 - 18.0,
					Y2 = num23,
					Stroke = "#94A3B8",
					Thickness = 1.0
				});
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num16 - 21.0,
					Y1 = num19,
					X2 = num16 - 15.0,
					Y2 = num19,
					Stroke = "#94A3B8",
					Thickness = 1.0
				});
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num16 - 21.0,
					Y1 = num23,
					X2 = num16 - 15.0,
					Y2 = num23,
					Stroke = "#94A3B8",
					Thickness = 1.0
				});
				ElevationTexts.Add(new PreviewTextItem
				{
					X = num16 - 28.0,
					Y = (num19 + num23) / 2.0 + 15.0,
					Text = $"{num22:0}",
					Color = "#CBD5E1",
					FontSize = 8.5,
					Rotation = -90.0
				});
				double num24 = ((((ShearWallDetailModel)W7DUsEwp8BL).SlabDepth <= 0.0) ? 150.0 : ((ShearWallDetailModel)W7DUsEwp8BL).SlabDepth);
				ElevationShapes.Add(new PreviewShapeItem
				{
					PathData = $"M {num16 - 15.0},{num19} L {num18 + 15.0},{num19} L {num18 + 15.0},{num19 - num24 * num14} L {num16 - 15.0},{num19 - num24 * num14} Z",
					Fill = "#1538BDF8",
					Stroke = "#2538BDF8",
					Thickness = 1.0
				});
				num19 = num23;
				num20 += num22;
			}
			ElevationLines.Add(new PreviewLineItem
			{
				X1 = num16 - 55.0,
				Y1 = num19,
				X2 = num18 + 45.0,
				Y2 = num19,
				Stroke = "#475569",
				Thickness = 1.0,
				StrokeDashArray = "4,2"
			});
			string text2 = ((num20 < 0.0) ? $"{num20 / 1000.0:F3}" : $"+{num20 / 1000.0:F3}");
			ElevationTexts.Add(new PreviewTextItem
			{
				X = num16 - 75.0,
				Y = num19 - 14.0,
				Text = "MÁI",
				Color = "#38BDF8",
				FontSize = 10.5,
				FontWeight = "Bold"
			});
			ElevationTexts.Add(new PreviewTextItem
			{
				X = num16 - 75.0,
				Y = num19 + 1.0,
				Text = text2,
				Color = "#94A3B8",
				FontSize = 8.5,
				FontWeight = "Normal"
			});
			foreach (ShearWallSegment item7 in list3)
			{
				double num25 = (item7.StartPoint - startPoint).GetLength().swCnd3aqcXu();
				double num26 = item7.Length.swCnd3aqcXu();
				double num27 = num25 + num26;
				double value2 = num16 + num25 * num14;
				double value3 = num16 + num27 * num14;
				ElevationShapes.Add(new PreviewShapeItem
				{
					PathData = $"M {value2},{num17} L {value3},{num17} L {value3},{num19} L {value2},{num19} Z",
					Fill = "#1E293B",
					Stroke = "#64748B",
					Thickness = 1.5
				});
			}
			ElevationShapes.Add(new PreviewShapeItem
			{
				PathData = $"M {num16 - 25.0},{num17} L {num18 + 25.0},{num17} L {num18 + 25.0},{num17 + num4 * num14} L {num16 - 25.0},{num17 + num4 * num14} Z",
				Fill = "#0F172A",
				Stroke = "#475569",
				Thickness = 1.0,
				StrokeDashArray = "3,2"
			});
			ElevationTexts.Add(new PreviewTextItem
			{
				X = (num16 + num18) / 2.0 - 20.0,
				Y = num17 + num4 * num14 / 2.0 - 5.0,
				Text = "MÓNG",
				Color = "#64748B",
				FontSize = 8.5,
				FontWeight = "Bold"
			});
			string text3 = ((list3.Count <= 1) ? $"{shearWallSegment2.Name} - {num2:0}x{value:0} mm" : $"{rOlZSKyfOFR} ({string.Join("+", list3.Select((ShearWallSegment p) => p.Name))}) - {num2:0}x{value:0} mm");
			double num28 = (double)text3.Length * 6.5;
			ElevationTexts.Add(new PreviewTextItem
			{
				X = (num16 + num18) / 2.0 - num28 / 2.0,
				Y = num19 - 36.0,
				Text = text3,
				Color = "#F59E0B",
				FontSize = 11.5,
				FontWeight = "Bold"
			});
			ObservableCollection<ShearWallOpening> observableCollection = list3.First().Openings ?? new ObservableCollection<ShearWallOpening>();
			double num29 = num17;
			double num32;
			for (int num30 = 0; num30 < list.Count; num29 = num32, num30++)
			{
				ShearWallStory shearWallStory4 = list[num30];
				double num31 = ((shearWallStory4.Height <= 0.0) ? 10.0 : shearWallStory4.Height).swCnd3aqcXu();
				num32 = num29 - num31 * num14;
				double num33 = ((!(shearWallStory4.BdTieSpacing <= 0.0)) ? shearWallStory4.BdTieSpacing : 100.0);
				double num34 = ((!(shearWallStory4.WebHorizSpacing > 0.0)) ? 200.0 : shearWallStory4.WebHorizSpacing);
				double num35 = (shearWallStory4.BdVertBar?.BarModelDiameter ?? 0.016).swCnd3aqcXu();
				double num36 = ((ShearWallDetailModel)W7DUsEwp8BL).LapLengthMultiplier * num35;
				ShearWallSegment shearWallSegment3 = shearWallStory4.Segments.FirstOrDefault((ShearWallSegment s) => s.ParentWallName == rOlZSKyfOFR || s.Name.StartsWith(rOlZSKyfOFR)) ?? shearWallStory4.Segments.FirstOrDefault();
				foreach (ShearWallOpening item8 in (shearWallSegment3?.Openings == null || shearWallSegment3.Openings.Count <= 0) ? observableCollection : shearWallSegment3.Openings)
				{
					double num37 = num16 + item8.OffsetX * num14;
					double num38 = num37 + item8.Width * num14;
					double num39 = num29 - item8.OffsetZ * num14;
					double num40 = num39 - item8.Height * num14;
					ElevationShapes.Add(new PreviewShapeItem
					{
						PathData = $"M {num37},{num39} L {num38},{num39} L {num38},{num40} L {num37},{num40} Z",
						Fill = "#0B0F19",
						Stroke = "#F59E0B",
						Thickness = 1.0,
						StrokeDashArray = "4,2"
					});
					ElevationTexts.Add(new PreviewTextItem
					{
						X = (num37 + num38) / 2.0 - 20.0,
						Y = (num39 + num40) / 2.0 - 5.0,
						Text = $"{item8.Width:0}x{item8.Height:0}",
						Color = "#F59E0B",
						FontSize = 8.5,
						FontWeight = "Bold"
					});
					double num41 = num32;
					double num42 = num40;
					double double_ = shearWallStory4.BdVertBar?.BarModelDiameter.swCnd3aqcXu() ?? 16.0;
					double num43 = ((ShearWallDetailModel)W7DUsEwp8BL).Pp7nqP4rWE9(double_) * num14;
					double num44 = num40 - 25.0 * num14;
					double num45 = num32 + 25.0 * num14;
					if (!(num42 <= num41))
					{
						ElevationShapes.Add(new PreviewShapeItem
						{
							PathData = $"M {num37 - 10.0},{num42} L {num38 + 10.0},{num42} L {num38 + 10.0},{num41} L {num37 - 10.0},{num41} Z",
							Fill = "#1038BDF8",
							Stroke = "#38BDF8",
							Thickness = 0.8,
							StrokeDashArray = "2,2"
						});
					}
					if (!ShowElevationDiagBars)
					{
						goto IL_04cb;
					}
					ElevationLines.Add(new PreviewLineItem
					{
						X1 = num37 - num43,
						Y1 = num45,
						X2 = num38 + num43,
						Y2 = num45,
						Stroke = "#F59E0B",
						Thickness = 1.3
					});
					ElevationLines.Add(new PreviewLineItem
					{
						X1 = num37 - num43,
						Y1 = num44,
						X2 = num38 + num43,
						Y2 = num44,
						Stroke = "#F59E0B",
						Thickness = 1.3
					});
					ObservableCollection<PreviewTextItem> elevationTexts = ElevationTexts;
					PreviewTextItem previewTextItem = new PreviewTextItem
					{
						X = (num37 + num38) / 2.0 - 12.0,
						Y = num45 - 12.0
					};
					RebarBarTypeItem bdVertBar = shearWallStory4.BdVertBar;
					object obj;
					if (bdVertBar == null)
					{
						obj = null;
					}
					else
					{
						obj = bdVertBar.Name;
						if (obj != null)
						{
							goto IL_1a2a;
						}
					}
					obj = "D16";
					goto IL_1a2a;
					IL_04cb:
					if (ShowElevationTies)
					{
						double num46 = num38 - num37;
						int num47 = (int)Math.Max(2.0, num46 / (200.0 * num14));
						double num48 = num46 / (double)Math.Max(1, num47 - 1);
						for (int num49 = 0; num49 < num47; num49++)
						{
							double num50 = num37 + (double)num49 * num48;
							ElevationLines.Add(new PreviewLineItem
							{
								X1 = num50,
								Y1 = num44,
								X2 = num50,
								Y2 = num45,
								Stroke = "#F472B6",
								Thickness = 0.9
							});
						}
					}
					if (ShowElevationWebHoriz)
					{
						for (double num51 = num44 - num34 * num14; num51 > num45 + num34 * num14 * 0.4; num51 -= num34 * num14)
						{
							ElevationLines.Add(new PreviewLineItem
							{
								X1 = num37 - num43,
								Y1 = num51,
								X2 = num38 + num43,
								Y2 = num51,
								Stroke = "#10B981",
								Thickness = 0.9,
								StrokeDashArray = "4,2"
							});
						}
					}
					double double_2 = ((ShearWallDetailModel)W7DUsEwp8BL).DiagonalMainBar?.BarModelDiameter.swCnd3aqcXu() ?? ((((ShearWallDetailModel)W7DUsEwp8BL).CouplingBeamType != CouplingBeamDiagonalType.FullCrossCages) ? 16.0 : 20.0);
					double double_3 = ((ShearWallDetailModel)W7DUsEwp8BL).UMjnqZ0IHv3(double_2) * num14;
					double double_4 = num16 + 25.0 * num14;
					double double_5 = num16 + (num2 - 25.0) * num14;
					double double_6 = num32 + 25.0 * num14;
					double double_7;
					if (item8.OffsetZ <= 50.0)
					{
						if (num30 <= 0)
						{
							double_7 = num17 + num4 * num14 - 25.0 * num14;
						}
						else
						{
							double num52 = ((list[num30 - 1].Height <= 0.0) ? 10.0 : list[num30 - 1].Height).swCnd3aqcXu();
							double height = item8.Height;
							double num53 = Math.Max(200.0, num52 - height);
							double_7 = num29 + num53 * num14 - 25.0 * num14;
						}
					}
					else
					{
						double_7 = num29 - 25.0 * num14;
					}
					RebarBarTypeItem diagonalMainBar = ((ShearWallDetailModel)W7DUsEwp8BL).DiagonalMainBar;
					object obj2;
					if (diagonalMainBar == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = diagonalMainBar.Name;
						if (obj2 != null)
						{
							goto IL_0867;
						}
					}
					obj2 = ((((ShearWallDetailModel)W7DUsEwp8BL).CouplingBeamType != CouplingBeamDiagonalType.FullCrossCages) ? "D16" : "D20");
					goto IL_0867;
					IL_1a2a:
					previewTextItem.Text = "4" + (string?)obj;
					previewTextItem.Color = "#FCD34D";
					previewTextItem.FontSize = 8.5;
					previewTextItem.FontWeight = "Bold";
					elevationTexts.Add(previewTextItem);
					goto IL_04cb;
					IL_089b:
					object obj3;
					string text4 = (string)obj3;
					if (!text4.StartsWith("D") && !text4.StartsWith("d") && !text4.StartsWith("Ø"))
					{
						text4 = "D" + text4;
					}
					double num54 = ((((ShearWallDetailModel)W7DUsEwp8BL).DiagonalTieSpacing <= 0.0) ? 100.0 : ((ShearWallDetailModel)W7DUsEwp8BL).DiagonalTieSpacing);
					string text6;
					string text5 = $"4{text6}+Đai {text4}a{num54:0}";
					string text7 = "4" + text6;
					if (!ShowElevationDiagBars)
					{
						continue;
					}
					Point val4;
					if (((ShearWallDetailModel)W7DUsEwp8BL).CouplingBeamType != CouplingBeamDiagonalType.FullCrossCages)
					{
						double double_8 = 20.0 * num14;
						List<Point> list4 = ViXUsrZ2dHB(num37, num40, bool_9: true, bool_10: true, double_4, double_5, double_6, double_7, double_3, 0.0);
						List<Point> list5 = ViXUsrZ2dHB(num37, num40, bool_9: true, bool_10: true, double_4, double_5, double_6, double_7, double_3, double_8);
						for (int num55 = 0; num55 < list4.Count - 1; num55++)
						{
							ObservableCollection<PreviewLineItem> elevationLines = ElevationLines;
							PreviewLineItem uZJxMEHRKusRO5Oihq12 = new PreviewLineItem();
							val4 = list4[num55];
							uZJxMEHRKusRO5Oihq12.X1 = val4.X;
							val4 = list4[num55];
							uZJxMEHRKusRO5Oihq12.Y1 = val4.Y;
							val4 = list4[num55 + 1];
							uZJxMEHRKusRO5Oihq12.X2 = val4.X;
							val4 = list4[num55 + 1];
							uZJxMEHRKusRO5Oihq12.Y2 = val4.Y;
							uZJxMEHRKusRO5Oihq12.Stroke = "#A855F7";
							uZJxMEHRKusRO5Oihq12.Thickness = 1.1;
							elevationLines.Add(uZJxMEHRKusRO5Oihq12);
						}
						for (int num56 = 0; num56 < list5.Count - 1; num56++)
						{
							ObservableCollection<PreviewLineItem> elevationLines2 = ElevationLines;
							PreviewLineItem uZJxMEHRKusRO5Oihq13 = new PreviewLineItem();
							val4 = list5[num56];
							uZJxMEHRKusRO5Oihq13.X1 = val4.X;
							val4 = list5[num56];
							uZJxMEHRKusRO5Oihq13.Y1 = val4.Y;
							val4 = list5[num56 + 1];
							uZJxMEHRKusRO5Oihq13.X2 = val4.X;
							val4 = list5[num56 + 1];
							uZJxMEHRKusRO5Oihq13.Y2 = val4.Y;
							uZJxMEHRKusRO5Oihq13.Stroke = "#A855F7";
							uZJxMEHRKusRO5Oihq13.Thickness = 1.1;
							elevationLines2.Add(uZJxMEHRKusRO5Oihq13);
						}
						ElevationTexts.Add(new PreviewTextItem
						{
							X = num37 + 10.0 * num14,
							Y = num40 - 25.0 * num14,
							Text = text7,
							Color = "#C084FC",
							FontSize = 8.0,
							FontWeight = "Bold",
							Rotation = -45.0
						});
						List<Point> list6 = ViXUsrZ2dHB(num38, num40, bool_9: true, bool_10: false, double_4, double_5, double_6, double_7, double_3, 0.0);
						List<Point> list7 = ViXUsrZ2dHB(num38, num40, bool_9: true, bool_10: false, double_4, double_5, double_6, double_7, double_3, double_8);
						for (int num57 = 0; num57 < list6.Count - 1; num57++)
						{
							ObservableCollection<PreviewLineItem> elevationLines3 = ElevationLines;
							PreviewLineItem uZJxMEHRKusRO5Oihq14 = new PreviewLineItem();
							val4 = list6[num57];
							uZJxMEHRKusRO5Oihq14.X1 = val4.X;
							val4 = list6[num57];
							uZJxMEHRKusRO5Oihq14.Y1 = val4.Y;
							val4 = list6[num57 + 1];
							uZJxMEHRKusRO5Oihq14.X2 = val4.X;
							val4 = list6[num57 + 1];
							uZJxMEHRKusRO5Oihq14.Y2 = val4.Y;
							uZJxMEHRKusRO5Oihq14.Stroke = "#A855F7";
							uZJxMEHRKusRO5Oihq14.Thickness = 1.1;
							elevationLines3.Add(uZJxMEHRKusRO5Oihq14);
						}
						for (int num58 = 0; num58 < list7.Count - 1; num58++)
						{
							ObservableCollection<PreviewLineItem> elevationLines4 = ElevationLines;
							PreviewLineItem uZJxMEHRKusRO5Oihq15 = new PreviewLineItem();
							val4 = list7[num58];
							uZJxMEHRKusRO5Oihq15.X1 = val4.X;
							val4 = list7[num58];
							uZJxMEHRKusRO5Oihq15.Y1 = val4.Y;
							val4 = list7[num58 + 1];
							uZJxMEHRKusRO5Oihq15.X2 = val4.X;
							val4 = list7[num58 + 1];
							uZJxMEHRKusRO5Oihq15.Y2 = val4.Y;
							uZJxMEHRKusRO5Oihq15.Stroke = "#A855F7";
							uZJxMEHRKusRO5Oihq15.Thickness = 1.1;
							elevationLines4.Add(uZJxMEHRKusRO5Oihq15);
						}
						ElevationTexts.Add(new PreviewTextItem
						{
							X = num38 - 40.0 * num14,
							Y = num40 - 25.0 * num14,
							Text = text7,
							Color = "#C084FC",
							FontSize = 8.0,
							FontWeight = "Bold",
							Rotation = 45.0
						});
						if (shearWallStory4.HasBottomCornerRebar || item8.OffsetZ > 50.0)
						{
							List<Point> list8 = ViXUsrZ2dHB(num37, num39, bool_9: false, bool_10: true, double_4, double_5, double_6, double_7, double_3, 0.0);
							List<Point> list9 = ViXUsrZ2dHB(num37, num39, bool_9: false, bool_10: true, double_4, double_5, double_6, double_7, double_3, double_8);
							for (int num59 = 0; num59 < list8.Count - 1; num59++)
							{
								ObservableCollection<PreviewLineItem> elevationLines5 = ElevationLines;
								PreviewLineItem uZJxMEHRKusRO5Oihq16 = new PreviewLineItem();
								val4 = list8[num59];
								uZJxMEHRKusRO5Oihq16.X1 = val4.X;
								val4 = list8[num59];
								uZJxMEHRKusRO5Oihq16.Y1 = val4.Y;
								val4 = list8[num59 + 1];
								uZJxMEHRKusRO5Oihq16.X2 = val4.X;
								val4 = list8[num59 + 1];
								uZJxMEHRKusRO5Oihq16.Y2 = val4.Y;
								uZJxMEHRKusRO5Oihq16.Stroke = "#A855F7";
								uZJxMEHRKusRO5Oihq16.Thickness = 1.1;
								elevationLines5.Add(uZJxMEHRKusRO5Oihq16);
							}
							for (int num60 = 0; num60 < list9.Count - 1; num60++)
							{
								ObservableCollection<PreviewLineItem> elevationLines6 = ElevationLines;
								PreviewLineItem uZJxMEHRKusRO5Oihq17 = new PreviewLineItem();
								val4 = list9[num60];
								uZJxMEHRKusRO5Oihq17.X1 = val4.X;
								val4 = list9[num60];
								uZJxMEHRKusRO5Oihq17.Y1 = val4.Y;
								val4 = list9[num60 + 1];
								uZJxMEHRKusRO5Oihq17.X2 = val4.X;
								val4 = list9[num60 + 1];
								uZJxMEHRKusRO5Oihq17.Y2 = val4.Y;
								uZJxMEHRKusRO5Oihq17.Stroke = "#A855F7";
								uZJxMEHRKusRO5Oihq17.Thickness = 1.1;
								elevationLines6.Add(uZJxMEHRKusRO5Oihq17);
							}
							ElevationTexts.Add(new PreviewTextItem
							{
								X = num37 + 10.0 * num14,
								Y = num39 + 25.0 * num14,
								Text = text7,
								Color = "#C084FC",
								FontSize = 8.0,
								FontWeight = "Bold",
								Rotation = 45.0
							});
							List<Point> list10 = ViXUsrZ2dHB(num38, num39, bool_9: false, bool_10: false, double_4, double_5, double_6, double_7, double_3, 0.0);
							List<Point> list11 = ViXUsrZ2dHB(num38, num39, bool_9: false, bool_10: false, double_4, double_5, double_6, double_7, double_3, double_8);
							for (int num61 = 0; num61 < list10.Count - 1; num61++)
							{
								ObservableCollection<PreviewLineItem> elevationLines7 = ElevationLines;
								PreviewLineItem uZJxMEHRKusRO5Oihq18 = new PreviewLineItem();
								val4 = list10[num61];
								uZJxMEHRKusRO5Oihq18.X1 = val4.X;
								val4 = list10[num61];
								uZJxMEHRKusRO5Oihq18.Y1 = val4.Y;
								val4 = list10[num61 + 1];
								uZJxMEHRKusRO5Oihq18.X2 = val4.X;
								val4 = list10[num61 + 1];
								uZJxMEHRKusRO5Oihq18.Y2 = val4.Y;
								uZJxMEHRKusRO5Oihq18.Stroke = "#A855F7";
								uZJxMEHRKusRO5Oihq18.Thickness = 1.1;
								elevationLines7.Add(uZJxMEHRKusRO5Oihq18);
							}
							for (int num62 = 0; num62 < list11.Count - 1; num62++)
							{
								ObservableCollection<PreviewLineItem> elevationLines8 = ElevationLines;
								PreviewLineItem uZJxMEHRKusRO5Oihq19 = new PreviewLineItem();
								val4 = list11[num62];
								uZJxMEHRKusRO5Oihq19.X1 = val4.X;
								val4 = list11[num62];
								uZJxMEHRKusRO5Oihq19.Y1 = val4.Y;
								val4 = list11[num62 + 1];
								uZJxMEHRKusRO5Oihq19.X2 = val4.X;
								val4 = list11[num62 + 1];
								uZJxMEHRKusRO5Oihq19.Y2 = val4.Y;
								uZJxMEHRKusRO5Oihq19.Stroke = "#A855F7";
								uZJxMEHRKusRO5Oihq19.Thickness = 1.1;
								elevationLines8.Add(uZJxMEHRKusRO5Oihq19);
							}
							ElevationTexts.Add(new PreviewTextItem
							{
								X = num38 - 40.0 * num14,
								Y = num39 + 25.0 * num14,
								Text = text7,
								Color = "#C084FC",
								FontSize = 8.0,
								FontWeight = "Bold",
								Rotation = -45.0
							});
						}
						continue;
					}
					double double_9 = 20.0 * num14;
					double double_10 = 140.0 * num14;
					List<Point> list12 = ViXUsrZ2dHB(num37, num40, bool_9: true, bool_10: true, double_4, double_5, double_6, double_7, double_3, double_9);
					List<Point> list13 = ViXUsrZ2dHB(num37, num40, bool_9: true, bool_10: true, double_4, double_5, double_6, double_7, double_3, double_10);
					for (int num63 = 0; num63 < list12.Count - 1; num63++)
					{
						ObservableCollection<PreviewLineItem> elevationLines9 = ElevationLines;
						PreviewLineItem uZJxMEHRKusRO5Oihq20 = new PreviewLineItem();
						val4 = list12[num63];
						uZJxMEHRKusRO5Oihq20.X1 = val4.X;
						val4 = list12[num63];
						uZJxMEHRKusRO5Oihq20.Y1 = val4.Y;
						val4 = list12[num63 + 1];
						uZJxMEHRKusRO5Oihq20.X2 = val4.X;
						val4 = list12[num63 + 1];
						uZJxMEHRKusRO5Oihq20.Y2 = val4.Y;
						uZJxMEHRKusRO5Oihq20.Stroke = "#A855F7";
						uZJxMEHRKusRO5Oihq20.Thickness = 1.3;
						elevationLines9.Add(uZJxMEHRKusRO5Oihq20);
					}
					for (int num64 = 0; num64 < list13.Count - 1; num64++)
					{
						ObservableCollection<PreviewLineItem> elevationLines10 = ElevationLines;
						PreviewLineItem uZJxMEHRKusRO5Oihq21 = new PreviewLineItem();
						val4 = list13[num64];
						uZJxMEHRKusRO5Oihq21.X1 = val4.X;
						val4 = list13[num64];
						uZJxMEHRKusRO5Oihq21.Y1 = val4.Y;
						val4 = list13[num64 + 1];
						uZJxMEHRKusRO5Oihq21.X2 = val4.X;
						val4 = list13[num64 + 1];
						uZJxMEHRKusRO5Oihq21.Y2 = val4.Y;
						uZJxMEHRKusRO5Oihq21.Stroke = "#A855F7";
						uZJxMEHRKusRO5Oihq21.Thickness = 1.3;
						elevationLines10.Add(uZJxMEHRKusRO5Oihq21);
					}
					if (ShowElevationTies)
					{
						THqUsXxdQtb(list12, list13, num54 * num14);
					}
					ElevationTexts.Add(new PreviewTextItem
					{
						X = num37 + 10.0 * num14,
						Y = num40 - 25.0 * num14,
						Text = text5,
						Color = "#C084FC",
						FontSize = 8.0,
						FontWeight = "Bold",
						Rotation = -45.0
					});
					List<Point> list14 = ViXUsrZ2dHB(num38, num40, bool_9: true, bool_10: false, double_4, double_5, double_6, double_7, double_3, double_9);
					List<Point> list15 = ViXUsrZ2dHB(num38, num40, bool_9: true, bool_10: false, double_4, double_5, double_6, double_7, double_3, double_10);
					for (int num65 = 0; num65 < list14.Count - 1; num65++)
					{
						ObservableCollection<PreviewLineItem> elevationLines11 = ElevationLines;
						PreviewLineItem uZJxMEHRKusRO5Oihq22 = new PreviewLineItem();
						val4 = list14[num65];
						uZJxMEHRKusRO5Oihq22.X1 = val4.X;
						val4 = list14[num65];
						uZJxMEHRKusRO5Oihq22.Y1 = val4.Y;
						val4 = list14[num65 + 1];
						uZJxMEHRKusRO5Oihq22.X2 = val4.X;
						val4 = list14[num65 + 1];
						uZJxMEHRKusRO5Oihq22.Y2 = val4.Y;
						uZJxMEHRKusRO5Oihq22.Stroke = "#A855F7";
						uZJxMEHRKusRO5Oihq22.Thickness = 1.3;
						elevationLines11.Add(uZJxMEHRKusRO5Oihq22);
					}
					for (int num66 = 0; num66 < list15.Count - 1; num66++)
					{
						ObservableCollection<PreviewLineItem> elevationLines12 = ElevationLines;
						PreviewLineItem uZJxMEHRKusRO5Oihq23 = new PreviewLineItem();
						val4 = list15[num66];
						uZJxMEHRKusRO5Oihq23.X1 = val4.X;
						val4 = list15[num66];
						uZJxMEHRKusRO5Oihq23.Y1 = val4.Y;
						val4 = list15[num66 + 1];
						uZJxMEHRKusRO5Oihq23.X2 = val4.X;
						val4 = list15[num66 + 1];
						uZJxMEHRKusRO5Oihq23.Y2 = val4.Y;
						uZJxMEHRKusRO5Oihq23.Stroke = "#A855F7";
						uZJxMEHRKusRO5Oihq23.Thickness = 1.3;
						elevationLines12.Add(uZJxMEHRKusRO5Oihq23);
					}
					if (ShowElevationTies)
					{
						THqUsXxdQtb(list14, list15, num54 * num14);
					}
					ElevationTexts.Add(new PreviewTextItem
					{
						X = num38 - 40.0 * num14,
						Y = num40 - 25.0 * num14,
						Text = text5,
						Color = "#C084FC",
						FontSize = 8.0,
						FontWeight = "Bold",
						Rotation = 45.0
					});
					if (shearWallStory4.HasBottomCornerRebar || item8.OffsetZ > 50.0)
					{
						List<Point> list16 = ViXUsrZ2dHB(num37, num39, bool_9: false, bool_10: true, double_4, double_5, double_6, double_7, double_3, double_9);
						List<Point> list17 = ViXUsrZ2dHB(num37, num39, bool_9: false, bool_10: true, double_4, double_5, double_6, double_7, double_3, double_10);
						for (int num67 = 0; num67 < list16.Count - 1; num67++)
						{
							ObservableCollection<PreviewLineItem> elevationLines13 = ElevationLines;
							PreviewLineItem uZJxMEHRKusRO5Oihq24 = new PreviewLineItem();
							val4 = list16[num67];
							uZJxMEHRKusRO5Oihq24.X1 = val4.X;
							val4 = list16[num67];
							uZJxMEHRKusRO5Oihq24.Y1 = val4.Y;
							val4 = list16[num67 + 1];
							uZJxMEHRKusRO5Oihq24.X2 = val4.X;
							val4 = list16[num67 + 1];
							uZJxMEHRKusRO5Oihq24.Y2 = val4.Y;
							uZJxMEHRKusRO5Oihq24.Stroke = "#A855F7";
							uZJxMEHRKusRO5Oihq24.Thickness = 1.3;
							elevationLines13.Add(uZJxMEHRKusRO5Oihq24);
						}
						for (int num68 = 0; num68 < list17.Count - 1; num68++)
						{
							ObservableCollection<PreviewLineItem> elevationLines14 = ElevationLines;
							PreviewLineItem uZJxMEHRKusRO5Oihq25 = new PreviewLineItem();
							val4 = list17[num68];
							uZJxMEHRKusRO5Oihq25.X1 = val4.X;
							val4 = list17[num68];
							uZJxMEHRKusRO5Oihq25.Y1 = val4.Y;
							val4 = list17[num68 + 1];
							uZJxMEHRKusRO5Oihq25.X2 = val4.X;
							val4 = list17[num68 + 1];
							uZJxMEHRKusRO5Oihq25.Y2 = val4.Y;
							uZJxMEHRKusRO5Oihq25.Stroke = "#A855F7";
							uZJxMEHRKusRO5Oihq25.Thickness = 1.3;
							elevationLines14.Add(uZJxMEHRKusRO5Oihq25);
						}
						if (ShowElevationTies)
						{
							THqUsXxdQtb(list16, list17, num54 * num14);
						}
						ElevationTexts.Add(new PreviewTextItem
						{
							X = num37 + 10.0 * num14,
							Y = num39 + 25.0 * num14,
							Text = text5,
							Color = "#C084FC",
							FontSize = 8.0,
							FontWeight = "Bold",
							Rotation = 45.0
						});
						List<Point> list18 = ViXUsrZ2dHB(num38, num39, bool_9: false, bool_10: false, double_4, double_5, double_6, double_7, double_3, double_9);
						List<Point> list19 = ViXUsrZ2dHB(num38, num39, bool_9: false, bool_10: false, double_4, double_5, double_6, double_7, double_3, double_10);
						for (int num69 = 0; num69 < list18.Count - 1; num69++)
						{
							ObservableCollection<PreviewLineItem> elevationLines15 = ElevationLines;
							PreviewLineItem uZJxMEHRKusRO5Oihq26 = new PreviewLineItem();
							val4 = list18[num69];
							uZJxMEHRKusRO5Oihq26.X1 = val4.X;
							val4 = list18[num69];
							uZJxMEHRKusRO5Oihq26.Y1 = val4.Y;
							val4 = list18[num69 + 1];
							uZJxMEHRKusRO5Oihq26.X2 = val4.X;
							val4 = list18[num69 + 1];
							uZJxMEHRKusRO5Oihq26.Y2 = val4.Y;
							uZJxMEHRKusRO5Oihq26.Stroke = "#A855F7";
							uZJxMEHRKusRO5Oihq26.Thickness = 1.3;
							elevationLines15.Add(uZJxMEHRKusRO5Oihq26);
						}
						for (int num70 = 0; num70 < list19.Count - 1; num70++)
						{
							ObservableCollection<PreviewLineItem> elevationLines16 = ElevationLines;
							PreviewLineItem uZJxMEHRKusRO5Oihq27 = new PreviewLineItem();
							val4 = list19[num70];
							uZJxMEHRKusRO5Oihq27.X1 = val4.X;
							val4 = list19[num70];
							uZJxMEHRKusRO5Oihq27.Y1 = val4.Y;
							val4 = list19[num70 + 1];
							uZJxMEHRKusRO5Oihq27.X2 = val4.X;
							val4 = list19[num70 + 1];
							uZJxMEHRKusRO5Oihq27.Y2 = val4.Y;
							uZJxMEHRKusRO5Oihq27.Stroke = "#A855F7";
							uZJxMEHRKusRO5Oihq27.Thickness = 1.3;
							elevationLines16.Add(uZJxMEHRKusRO5Oihq27);
						}
						if (ShowElevationTies)
						{
							THqUsXxdQtb(list18, list19, num54 * num14);
						}
						ElevationTexts.Add(new PreviewTextItem
						{
							X = num38 - 40.0 * num14,
							Y = num39 + 25.0 * num14,
							Text = text5,
							Color = "#C084FC",
							FontSize = 8.0,
							FontWeight = "Bold",
							Rotation = -45.0
						});
					}
					continue;
					IL_0867:
					text6 = (string)obj2;
					if (!text6.StartsWith("D") && !text6.StartsWith("d") && !text6.StartsWith("Ø"))
					{
						text6 = "D" + text6;
					}
					RebarBarTypeItem diagonalTieBar = ((ShearWallDetailModel)W7DUsEwp8BL).DiagonalTieBar;
					if (diagonalTieBar != null)
					{
						obj3 = diagonalTieBar.Name;
						if (obj3 != null)
						{
							goto IL_089b;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = "D8";
					goto IL_089b;
				}
				ShearWallTopologyHelper.n4hnOH759TM(shearWallStory4);
				List<ShearWallTopologySegment> source = shearWallStory4.CachedTopology ?? ShearWallTopologyHelper.di6nOsiKRJ6(shearWallStory4);
				double num71 = ((((ShearWallDetailModel)W7DUsEwp8BL).Cover <= 0.0) ? 25.0 : ((ShearWallDetailModel)W7DUsEwp8BL).Cover).UkxndTOb2wG();
				double num72 = ((shearWallStory4.BdVertBar == null) ? 16.0.UkxndTOb2wG() : shearWallStory4.BdVertBar.BarModelDiameter);
				double num73 = ((shearWallStory4.BdTieBar != null) ? shearWallStory4.BdTieBar.BarModelDiameter : 10.0.UkxndTOb2wG());
				if (shearWallStory4.WebVertBar == null)
				{
					12.0.UkxndTOb2wG();
				}
				else
				{
					_ = shearWallStory4.WebVertBar.BarModelDiameter;
				}
				if (shearWallStory4.WebHorizBar == null)
				{
					10.0.UkxndTOb2wG();
				}
				else
				{
					_ = shearWallStory4.WebHorizBar.BarModelDiameter;
				}
				double num74 = num71 + num73 + num72 / 2.0;
				double num75 = num73 / 2.0 + num72 / 2.0;
				double num76 = ((((ShearWallDetailModel)W7DUsEwp8BL).BoundaryOffsetFromIntersection <= 0.0) ? num75 : ((ShearWallDetailModel)W7DUsEwp8BL).BoundaryOffsetFromIntersection.UkxndTOb2wG());
				double num77 = ((shearWallStory4.BdTieSpacing <= 0.0) ? 100.0 : shearWallStory4.BdTieSpacing).UkxndTOb2wG();
				double num78 = 200.0.UkxndTOb2wG();
				foreach (ShearWallSegment POHZSAYnMmU in list3)
				{
					ShearWallTopologySegment shearWallTopologySegment = source.FirstOrDefault((ShearWallTopologySegment wi) =>
					{
						if (wi.Segment == null)
						{
							return false;
						}
						return wi.Segment.Name == POHZSAYnMmU.Name || wi.Segment.Id == POHZSAYnMmU.Id;
					}) ?? source.FirstOrDefault((ShearWallTopologySegment wi) => wi.Id == POHZSAYnMmU.Id);
					object obj4;
					if (shearWallTopologySegment == null)
					{
						obj4 = null;
					}
					else
					{
						obj4 = shearWallTopologySegment.Segment;
						if (obj4 != null)
						{
							goto IL_1f3e;
						}
					}
					obj4 = shearWallStory4.Segments.FirstOrDefault((ShearWallSegment s) => s.Name == POHZSAYnMmU.Name) ?? POHZSAYnMmU;
					goto IL_1f3e;
					IL_1f3e:
					ShearWallSegment shearWallSegment4 = (ShearWallSegment)obj4;
					double num79 = (POHZSAYnMmU.StartPoint - startPoint).GetLength().swCnd3aqcXu();
					double num80 = POHZSAYnMmU.Length.swCnd3aqcXu();
					double x = num16 + num79 * num14;
					double x2 = num16 + (num79 + num80) * num14;
					double num81 = shearWallTopologySegment?.LcStart ?? (shearWallSegment4.CustomLcStart.HasValue ? shearWallSegment4.CustomLcStart.Value.UkxndTOb2wG() : 0.0);
					double num82 = shearWallTopologySegment?.LcEnd ?? ((!shearWallSegment4.CustomLcEnd.HasValue) ? 0.0 : shearWallSegment4.CustomLcEnd.Value.UkxndTOb2wG());
					double num83 = ((shearWallTopologySegment != null && shearWallTopologySegment.ConnStart != null) ? shearWallTopologySegment.ConnStart.Thickness : 0.0);
					double num84 = ((shearWallTopologySegment == null || shearWallTopologySegment.ConnEnd == null) ? 0.0 : shearWallTopologySegment.ConnEnd.Thickness);
					double num85 = shearWallTopologySegment?.PhysLength ?? POHZSAYnMmU.Length;
					double num86 = shearWallTopologySegment?.ExtStart ?? 0.0;
					List<(double, bool)> list20 = new List<(double, bool)>();
					List<(double, double)> list21 = new List<(double, double)>();
					if (!(num81 <= 0.01))
					{
						double num87 = ((num83 != 0.0) ? (num83 + num76) : num74);
						double num88 = num83 + num81 - num75;
						if (num88 > num87)
						{
							string key = "Bd_Start";
							int num89 = (shearWallSegment4.ZoneQuantities.ContainsKey(key) ? shearWallSegment4.ZoneQuantities[key] : 0);
							if (num89 <= 0)
							{
								num89 = (int)Math.Ceiling((num88 - num87) / num77) + 1;
							}
							int num90 = Math.Max(2, (int)Math.Ceiling((double)num89 / 2.0));
							double num91 = (num88 - num87) / (double)Math.Max(1, num90 - 1);
							for (int num92 = 0; num92 < num90; num92++)
							{
								double num93 = num87 + (double)num92 * num91;
								list20.Add(((num93 - num86).swCnd3aqcXu(), true));
							}
							list21.Add(((num87 - num86).swCnd3aqcXu(), (num88 - num86).swCnd3aqcXu()));
						}
					}
					if (!(num82 <= 0.01))
					{
						double num94 = num85 - (num84 + num82 - num75);
						double num95 = num85 - ((num84 != 0.0) ? (num84 + num76) : num74);
						if (num95 > num94)
						{
							string key2 = "Bd_End";
							int num96 = (shearWallSegment4.ZoneQuantities.ContainsKey(key2) ? shearWallSegment4.ZoneQuantities[key2] : 0);
							if (num96 <= 0)
							{
								num96 = (int)Math.Ceiling((num95 - num94) / num77) + 1;
							}
							int num97 = Math.Max(2, (int)Math.Ceiling((double)num96 / 2.0));
							double num98 = (num95 - num94) / (double)Math.Max(1, num97 - 1);
							for (int num99 = 0; num99 < num97; num99++)
							{
								double num100 = num94 + (double)num99 * num98;
								list20.Add(((num100 - num86).swCnd3aqcXu(), true));
							}
							list21.Add(((num94 - num86).swCnd3aqcXu(), (num95 - num86).swCnd3aqcXu()));
						}
					}
					if (!(num83 <= 0.01) && shearWallTopologySegment?.ConnStart != null && ((shearWallTopologySegment.ConnStart.ConnStart != null && shearWallTopologySegment.ConnStart.ConnStart.Id == shearWallTopologySegment.Id) || (shearWallTopologySegment.ConnStart.ConnEnd != null && shearWallTopologySegment.ConnStart.ConnEnd.Id == shearWallTopologySegment.Id)) && shearWallTopologySegment.Id < shearWallTopologySegment.ConnStart.Id)
					{
						double num101 = num74;
						double num102 = num83 - num74;
						if (num101 > num102)
						{
							double num103 = num101;
							num101 = num102;
							num102 = num103;
						}
						int num104 = Math.Max(2, ((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountX);
						double num105 = (num102 - num101) / (double)Math.Max(1, num104 - 1);
						for (int num106 = 0; num106 < num104; num106++)
						{
							double num107 = num101 + (double)num106 * num105;
							list20.Add(((num107 - num86).swCnd3aqcXu(), true));
						}
						list21.Add(((num101 - num86).swCnd3aqcXu(), (num102 - num86).swCnd3aqcXu()));
					}
					if (!(num84 <= 0.01) && shearWallTopologySegment?.ConnEnd != null && ((shearWallTopologySegment.ConnEnd.ConnStart != null && shearWallTopologySegment.ConnEnd.ConnStart.Id == shearWallTopologySegment.Id) || (shearWallTopologySegment.ConnEnd.ConnEnd != null && shearWallTopologySegment.ConnEnd.ConnEnd.Id == shearWallTopologySegment.Id)) && shearWallTopologySegment.Id < shearWallTopologySegment.ConnEnd.Id)
					{
						double num108 = num85 - (num84 - num74);
						double num109 = num85 - num74;
						if (num108 > num109)
						{
							double num110 = num108;
							num108 = num109;
							num109 = num110;
						}
						int num111 = Math.Max(2, ((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountX);
						double num112 = (num109 - num108) / (double)Math.Max(1, num111 - 1);
						for (int num113 = 0; num113 < num111; num113++)
						{
							double num114 = num108 + (double)num113 * num112;
							list20.Add(((num114 - num86).swCnd3aqcXu(), true));
						}
						list21.Add(((num108 - num86).swCnd3aqcXu(), (num109 - num86).swCnd3aqcXu()));
					}
					List<Tuple<double, double>> list22 = new List<Tuple<double, double>>();
					double num115 = ((shearWallTopologySegment?.ConnStart == null) ? 0.0 : num83) + num81;
					if (!(num115 <= 0.0))
					{
						list22.Add(new Tuple<double, double>(0.0, num115));
					}
					double num116 = ((shearWallTopologySegment?.ConnEnd == null) ? 0.0 : num84) + num82;
					if (!(num116 <= 0.0))
					{
						list22.Add(new Tuple<double, double>(num85 - num116, num85));
					}
					if (shearWallTopologySegment?.MidConns != null && shearWallTopologySegment.MidConns.Count > 0)
					{
						List<ShearWallMidConnection> list23 = shearWallTopologySegment.MidConns.OrderBy((ShearWallMidConnection m) => m.DistFromStart).ToList();
						for (int num117 = 0; num117 < list23.Count; num117++)
						{
							ShearWallMidConnection shearWallMidConnection2 = list23[num117];
							double num118 = shearWallMidConnection2.DistFromStart + shearWallTopologySegment.ExtStart;
							double thickness = shearWallMidConnection2.Thickness;
							double valueOrDefault = shearWallTopologySegment.LcMidLeft.GetValueOrDefault();
							double valueOrDefault2 = shearWallTopologySegment.LcMidRight.GetValueOrDefault();
							double val5 = valueOrDefault + valueOrDefault2 + thickness;
							double num119 = ((valueOrDefault <= 0.01 && !(valueOrDefault2 > 0.01)) ? thickness : Math.Max(thickness, val5));
							if (!(num119 <= 0.0))
							{
								list22.Add(new Tuple<double, double>(num118 - num119 / 2.0, num118 + num119 / 2.0));
							}
							if (!(valueOrDefault <= 0.01))
							{
								double num120 = num118 - (valueOrDefault + thickness / 2.0 - num75);
								double num121 = num118 - (thickness / 2.0 + num76);
								if (num121 > num120)
								{
									string key3 = $"Bd_Mid_{num117}_Left";
									int num122 = (shearWallSegment4.ZoneQuantities.ContainsKey(key3) ? shearWallSegment4.ZoneQuantities[key3] : 0);
									if (num122 <= 0)
									{
										num122 = (int)Math.Ceiling((num121 - num120) / num77) + 1;
									}
									int num123 = Math.Max(2, (int)Math.Ceiling((double)num122 / 2.0));
									double num124 = (num121 - num120) / (double)Math.Max(1, num123 - 1);
									for (int num125 = 0; num125 < num123; num125++)
									{
										double num126 = num120 + (double)num125 * num124;
										list20.Add(((num126 - num86).swCnd3aqcXu(), true));
									}
									list21.Add(((num120 - num86).swCnd3aqcXu(), (num121 - num86).swCnd3aqcXu()));
								}
							}
							double num127 = num118 - (thickness / 2.0 - num74);
							double num128 = num118 + (thickness / 2.0 - num74);
							if (!(num127 <= num128))
							{
								double num129 = num127;
								num127 = num128;
								num128 = num129;
							}
							int num130 = Math.Max(2, ((ShearWallDetailModel)W7DUsEwp8BL).ConnVertCountX);
							double num131 = (num128 - num127) / (double)Math.Max(1, num130 - 1);
							for (int num132 = 0; num132 < num130; num132++)
							{
								double num133 = num127 + (double)num132 * num131;
								list20.Add(((num133 - num86).swCnd3aqcXu(), true));
							}
							list21.Add(((num127 - num86).swCnd3aqcXu(), (num128 - num86).swCnd3aqcXu()));
							if (valueOrDefault2 <= 0.01)
							{
								continue;
							}
							double num134 = num118 + (thickness / 2.0 + num76);
							double num135 = num118 + (valueOrDefault2 + thickness / 2.0 - num75);
							if (num135 > num134)
							{
								string key4 = $"Bd_Mid_{num117}_Right";
								int num136 = (shearWallSegment4.ZoneQuantities.ContainsKey(key4) ? shearWallSegment4.ZoneQuantities[key4] : 0);
								if (num136 <= 0)
								{
									num136 = (int)Math.Ceiling((num135 - num134) / num77) + 1;
								}
								int num137 = Math.Max(2, (int)Math.Ceiling((double)num136 / 2.0));
								double num138 = (num135 - num134) / (double)Math.Max(1, num137 - 1);
								for (int num139 = 0; num139 < num137; num139++)
								{
									double num140 = num134 + (double)num139 * num138;
									list20.Add(((num140 - num86).swCnd3aqcXu(), true));
								}
								list21.Add(((num134 - num86).swCnd3aqcXu(), (num135 - num86).swCnd3aqcXu()));
							}
						}
					}
					list22 = list22.OrderBy((Tuple<double, double> e) => e.Item1).ToList();
					List<Tuple<double, double>> list24 = new List<Tuple<double, double>>();
					if (list22.Count > 0)
					{
						list24.Add(list22[0]);
						for (int num141 = 1; num141 < list22.Count; num141++)
						{
							Tuple<double, double> tuple = list24[list24.Count - 1];
							if (list22[num141].Item1 > tuple.Item2)
							{
								list24.Add(list22[num141]);
							}
							else
							{
								list24[list24.Count - 1] = new Tuple<double, double>(tuple.Item1, Math.Max(tuple.Item2, list22[num141].Item2));
							}
						}
					}
					List<Tuple<double, double>> list25 = new List<Tuple<double, double>>();
					double num142 = 0.0;
					foreach (Tuple<double, double> item9 in list24)
					{
						if (!(item9.Item1 <= num142 + 0.01))
						{
							list25.Add(new Tuple<double, double>(num142, item9.Item1));
						}
						if (item9.Item2 > num142)
						{
							num142 = item9.Item2;
						}
					}
					if (!(num142 >= num85 - 0.01))
					{
						list25.Add(new Tuple<double, double>(num142, num85));
					}
					for (int num143 = 0; num143 < list25.Count; num143++)
					{
						double item2 = list25[num143].Item1;
						double item3 = list25[num143].Item2;
						double num144 = JSNUsxQ6UaL(shearWallTopologySegment ?? new ShearWallTopologySegment
						{
							Thickness = POHZSAYnMmU.Thickness,
							Length = POHZSAYnMmU.Length
						}, item2, ((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromBoundary / 304.8, ((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromIntersection / 304.8);
						double num145 = JSNUsxQ6UaL(shearWallTopologySegment ?? new ShearWallTopologySegment
						{
							Thickness = POHZSAYnMmU.Thickness,
							Length = POHZSAYnMmU.Length
						}, item3, ((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromBoundary / 304.8, ((ShearWallDetailModel)W7DUsEwp8BL).WebOffsetFromIntersection / 304.8);
						double num146 = item2 + num144;
						double num147 = item3 - num145 - num146;
						if (!(num147 > 0.0))
						{
							continue;
						}
						string key5 = $"Web_{num143}";
						int num148 = 0;
						if (shearWallSegment4.ZoneQuantities.ContainsKey(key5))
						{
							num148 = shearWallSegment4.ZoneQuantities[key5];
						}
						else
						{
							num148 = (shearWallSegment4.DefaultZoneQuantities.ContainsKey(key5) ? shearWallSegment4.DefaultZoneQuantities[key5] : ((int)Math.Ceiling(num147 / num78) + 1));
						}
						if (num148 > 0)
						{
							double num149 = ((num148 <= 1) ? 0.0 : (num147 / (double)(num148 - 1)));
							for (int num150 = 0; num150 < num148; num150++)
							{
								double num151 = num146 + (double)num150 * num149;
								list20.Add(((num151 - num86).swCnd3aqcXu(), false));
							}
						}
					}
					list20 = list20.OrderBy(((double uMm, bool isBd) p) => p.uMm).ToList();
					List<(double, bool)> list26 = new List<(double, bool)>();
					foreach (var GyuZSYIpBL2 in list20)
					{
						if (!list26.Any(((double uMm, bool isBd) d) => Math.Abs(d.uMm - GyuZSYIpBL2.Item1) < 4.0))
						{
							list26.Add(GyuZSYIpBL2);
						}
					}
					if (ShowElevationTies)
					{
						foreach (var item10 in list21)
						{
							double num152 = num16 + (num79 + Math.Max(0.0, item10.Item1)) * num14;
							double num153 = num16 + (num79 + Math.Min(num80, item10.Item2)) * num14;
							if (!(num153 <= num152 + 2.0))
							{
								for (double num154 = num29 - num33 * num14; num154 > num32 + 30.0 * num14; num154 -= num33 * num14)
								{
									ElevationLines.Add(new PreviewLineItem
									{
										X1 = num152,
										Y1 = num154,
										X2 = num153,
										Y2 = num154,
										Stroke = "#40F472B6",
										Thickness = 1.0
									});
								}
							}
						}
					}
					if (ShowElevationWebHoriz)
					{
						for (double num155 = num29 - num34 * num14; num155 > num32 + 30.0 * num14; num155 -= num34 * num14)
						{
							ElevationLines.Add(new PreviewLineItem
							{
								X1 = x,
								Y1 = num155,
								X2 = x2,
								Y2 = num155,
								Stroke = "#40FBBF24",
								Thickness = 1.0
							});
						}
					}
					if (!ShowElevationVertBars)
					{
						continue;
					}
					foreach (var item11 in list26)
					{
						double item4 = item11.Item1;
						bool item5 = item11.Item2;
						double num156 = num16 + (num79 + item4) * num14;
						string stroke = ((!item5) ? "#10B981" : "#EF4444");
						double thickness2 = (item5 ? 1.2 : 0.9);
						ElevationLines.Add(new PreviewLineItem
						{
							X1 = num156,
							Y1 = num29,
							X2 = num156,
							Y2 = num32,
							Stroke = stroke,
							Thickness = thickness2
						});
						if (num30 == 0)
						{
							double num157 = num29 + num4 * num14;
							double x3 = num156 + ((((ShearWallDetailModel)W7DUsEwp8BL).FoundationHookLength <= 0.0) ? 300.0 : ((ShearWallDetailModel)W7DUsEwp8BL).FoundationHookLength) * num14 * 0.5;
							ElevationLines.Add(new PreviewLineItem
							{
								X1 = num156,
								Y1 = num157,
								X2 = num156,
								Y2 = num29,
								Stroke = "#EF4444",
								Thickness = 1.1
							});
							ElevationLines.Add(new PreviewLineItem
							{
								X1 = num156,
								Y1 = num157,
								X2 = x3,
								Y2 = num157,
								Stroke = "#EF4444",
								Thickness = 1.1
							});
						}
						if (num30 >= list.Count - 1)
						{
							double num158 = num32;
							double x4 = num156 + num5 * num14 * 0.4;
							ElevationLines.Add(new PreviewLineItem
							{
								X1 = num156,
								Y1 = num158,
								X2 = x4,
								Y2 = num158,
								Stroke = stroke,
								Thickness = thickness2
							});
						}
						else
						{
							double y = num32 - num36 * num14;
							ElevationLines.Add(new PreviewLineItem
							{
								X1 = num156 + 1.5,
								Y1 = num32,
								X2 = num156 + 1.5,
								Y2 = y,
								Stroke = stroke,
								Thickness = thickness2
							});
						}
					}
				}
				if (!ShowElevationTies && !ShowElevationWebHoriz)
				{
					continue;
				}
				ObservableCollection<PreviewTextItem> elevationTexts2 = ElevationTexts;
				PreviewTextItem previewTextItem2 = new PreviewTextItem
				{
					X = num18 + 10.0,
					Y = (num29 + num32) / 2.0 + 10.0
				};
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 4);
				RebarBarTypeItem bdTieBar = shearWallStory4.BdTieBar;
				object obj5;
				if (bdTieBar == null)
				{
					obj5 = null;
				}
				else
				{
					obj5 = bdTieBar.Name;
					if (obj5 != null)
					{
						goto IL_3403;
					}
				}
				obj5 = "D10";
				goto IL_3403;
				IL_3403:
				defaultInterpolatedStringHandler.AppendFormatted((string?)obj5);
				defaultInterpolatedStringHandler.AppendLiteral("a");
				defaultInterpolatedStringHandler.AppendFormatted(num33, "0");
				defaultInterpolatedStringHandler.AppendLiteral(" / ");
				RebarBarTypeItem webHorizBar = shearWallStory4.WebHorizBar;
				object obj6;
				if (webHorizBar != null)
				{
					obj6 = webHorizBar.Name;
					if (obj6 != null)
					{
						goto IL_3457;
					}
				}
				else
				{
					obj6 = null;
				}
				obj6 = "D10";
				goto IL_3457;
				IL_3457:
				defaultInterpolatedStringHandler.AppendFormatted((string?)obj6);
				defaultInterpolatedStringHandler.AppendLiteral("a");
				defaultInterpolatedStringHandler.AppendFormatted(num34, "0");
				previewTextItem2.Text = defaultInterpolatedStringHandler.ToStringAndClear();
				previewTextItem2.Color = "#F472B6";
				previewTextItem2.FontSize = 8.0;
				previewTextItem2.Rotation = -90.0;
				elevationTexts2.Add(previewTextItem2);
			}
			double num159 = num17 + num4 * num14;
			double num160 = num159 + 18.0;
			double num161 = num159 + 36.0;
			if (list3.Count <= 1)
			{
				double num162 = shearWallSegment2.CustomLcStart ?? 600.0;
				double num163 = shearWallSegment2.CustomLcEnd ?? 600.0;
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num16,
					Y1 = num160,
					X2 = num16 + num162 * num14,
					Y2 = num160,
					Stroke = "#94A3B8",
					Thickness = 1.0
				});
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num16,
					Y1 = num159 + 2.0,
					X2 = num16,
					Y2 = num160 + 3.0,
					Stroke = "#546E7A",
					Thickness = 0.5,
					StrokeDashArray = "2 2"
				});
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num16 + num162 * num14,
					Y1 = num159 + 2.0,
					X2 = num16 + num162 * num14,
					Y2 = num160 + 3.0,
					Stroke = "#546E7A",
					Thickness = 0.5,
					StrokeDashArray = "2 2"
				});
				ElevationTexts.Add(new PreviewTextItem
				{
					X = num16 + num162 * num14 / 2.0 - 12.0,
					Y = num160 + 3.0,
					Text = $"{num162:0}",
					Color = "#CBD5E1",
					FontSize = 8.5
				});
				double num164 = num2 - num162 - num163;
				if (!(num164 <= 0.0))
				{
					ElevationLines.Add(new PreviewLineItem
					{
						X1 = num16 + num162 * num14,
						Y1 = num160,
						X2 = num18 - num163 * num14,
						Y2 = num160,
						Stroke = "#94A3B8",
						Thickness = 1.0
					});
					ElevationLines.Add(new PreviewLineItem
					{
						X1 = num18 - num163 * num14,
						Y1 = num159 + 2.0,
						X2 = num18 - num163 * num14,
						Y2 = num160 + 3.0,
						Stroke = "#546E7A",
						Thickness = 0.5,
						StrokeDashArray = "2 2"
					});
					ElevationTexts.Add(new PreviewTextItem
					{
						X = (num16 + num162 * num14 + num18 - num163 * num14) / 2.0 - 12.0,
						Y = num160 + 3.0,
						Text = $"{num164:0}",
						Color = "#CBD5E1",
						FontSize = 8.5
					});
				}
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num18 - num163 * num14,
					Y1 = num160,
					X2 = num18,
					Y2 = num160,
					Stroke = "#94A3B8",
					Thickness = 1.0
				});
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num18,
					Y1 = num159 + 2.0,
					X2 = num18,
					Y2 = num160 + 3.0,
					Stroke = "#546E7A",
					Thickness = 0.5,
					StrokeDashArray = "2 2"
				});
				ElevationTexts.Add(new PreviewTextItem
				{
					X = num18 - num163 * num14 / 2.0 - 12.0,
					Y = num160 + 3.0,
					Text = $"{num163:0}",
					Color = "#CBD5E1",
					FontSize = 8.5
				});
			}
			else
			{
				foreach (ShearWallSegment item12 in list3)
				{
					double num165 = (item12.StartPoint - startPoint).GetLength().swCnd3aqcXu();
					double num166 = item12.Length.swCnd3aqcXu();
					double num167 = num165 + num166;
					double num168 = num16 + num165 * num14;
					double num169 = num16 + num167 * num14;
					ElevationLines.Add(new PreviewLineItem
					{
						X1 = num168,
						Y1 = num160,
						X2 = num169,
						Y2 = num160,
						Stroke = "#94A3B8",
						Thickness = 1.0
					});
					ElevationLines.Add(new PreviewLineItem
					{
						X1 = num168,
						Y1 = num159 + 2.0,
						X2 = num168,
						Y2 = num160 + 3.0,
						Stroke = "#546E7A",
						Thickness = 0.5,
						StrokeDashArray = "2 2"
					});
					ElevationLines.Add(new PreviewLineItem
					{
						X1 = num169,
						Y1 = num159 + 2.0,
						X2 = num169,
						Y2 = num160 + 3.0,
						Stroke = "#546E7A",
						Thickness = 0.5,
						StrokeDashArray = "2 2"
					});
					ElevationTexts.Add(new PreviewTextItem
					{
						X = (num168 + num169) / 2.0 - 12.0,
						Y = num160 + 3.0,
						Text = $"{num166:0}",
						Color = "#CBD5E1",
						FontSize = 8.5
					});
				}
				foreach (ShearWallOpening item13 in observableCollection)
				{
					double offsetX = item13.OffsetX;
					double num170 = item13.OffsetX + item13.Width;
					double num171 = num16 + offsetX * num14;
					double num172 = num16 + num170 * num14;
					ElevationLines.Add(new PreviewLineItem
					{
						X1 = num171,
						Y1 = num160,
						X2 = num172,
						Y2 = num160,
						Stroke = "#F59E0B",
						Thickness = 1.0
					});
					ElevationLines.Add(new PreviewLineItem
					{
						X1 = num171,
						Y1 = num159 + 2.0,
						X2 = num171,
						Y2 = num160 + 3.0,
						Stroke = "#F59E0B",
						Thickness = 0.5,
						StrokeDashArray = "2 2"
					});
					ElevationLines.Add(new PreviewLineItem
					{
						X1 = num172,
						Y1 = num159 + 2.0,
						X2 = num172,
						Y2 = num160 + 3.0,
						Stroke = "#F59E0B",
						Thickness = 0.5,
						StrokeDashArray = "2 2"
					});
					ElevationTexts.Add(new PreviewTextItem
					{
						X = (num171 + num172) / 2.0 - 15.0,
						Y = num160 + 3.0,
						Text = $"{item13.Width:0}",
						Color = "#FCD34D",
						FontSize = 8.5
					});
				}
			}
			ElevationLines.Add(new PreviewLineItem
			{
				X1 = num16,
				Y1 = num161,
				X2 = num18,
				Y2 = num161,
				Stroke = "#94A3B8",
				Thickness = 1.2
			});
			ElevationLines.Add(new PreviewLineItem
			{
				X1 = num16,
				Y1 = num159 + 2.0,
				X2 = num16,
				Y2 = num161 + 4.0,
				Stroke = "#546E7A",
				Thickness = 0.5,
				StrokeDashArray = "2 2"
			});
			ElevationLines.Add(new PreviewLineItem
			{
				X1 = num18,
				Y1 = num159 + 2.0,
				X2 = num18,
				Y2 = num161 + 4.0,
				Stroke = "#546E7A",
				Thickness = 0.5,
				StrokeDashArray = "2 2"
			});
			ElevationTexts.Add(new PreviewTextItem
			{
				X = (num16 + num18) / 2.0 - 20.0,
				Y = num161 + 3.0,
				Text = $"{num2:0}",
				Color = "#FCD34D",
				FontSize = 9.0,
				FontWeight = "Bold"
			});
		}
		catch (Exception)
		{
		}
	}

	private static List<Point> ViXUsrZ2dHB(double double_7, double double_8, bool bool_9, bool bool_10, double double_9, double double_10, double double_11, double double_12, double double_13, double double_14)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		double num = double_13 / Math.Sqrt(2.0);
		double num2 = ((!bool_10) ? (-1.0) : 1.0);
		double num3 = ((!bool_9) ? 1.0 : (-1.0));
		double num4 = double_7;
		double num5 = double_8;
		if (!(Math.Abs(double_14) <= 0.001))
		{
			if (!(bool_9 & bool_10))
			{
				if (!bool_9 || bool_10)
				{
					if (!(!bool_9 & bool_10))
					{
						if (!bool_9 && !bool_10)
						{
							num4 += double_14 * 0.7071;
							num5 += double_14 * 0.7071;
						}
					}
					else
					{
						num4 -= double_14 * 0.7071;
						num5 += double_14 * 0.7071;
					}
				}
				else
				{
					num4 += double_14 * 0.7071;
					num5 -= double_14 * 0.7071;
				}
			}
			else
			{
				num4 -= double_14 * 0.7071;
				num5 -= double_14 * 0.7071;
			}
		}
		double num6 = num4 + num2 * num;
		double num7 = num5 + num3 * num;
		double? num8 = null;
		double? num9 = null;
		if (!bool_9 || !(num7 < double_11))
		{
			if (!bool_9 && num7 > double_12)
			{
				double num10 = double_12 - num5;
				if (num10 <= 0.01)
				{
					num6 = num4 + num2 * double_13;
					num7 = double_12;
				}
				else
				{
					double num11 = Math.Max(0.0, double_13 - num10 * Math.Sqrt(2.0));
					num8 = num4 + num2 * num10;
					num9 = double_12;
					num6 = num8.Value + num2 * num11;
					num7 = double_12;
				}
			}
		}
		else
		{
			double num12 = num5 - double_11;
			if (num12 <= 0.01)
			{
				num6 = num4 + num2 * double_13;
				num7 = double_11;
			}
			else
			{
				double num13 = Math.Max(0.0, double_13 - num12 * Math.Sqrt(2.0));
				num8 = num4 + num2 * num12;
				num9 = double_11;
				num6 = num8.Value + num2 * num13;
				num7 = double_11;
			}
		}
		double num14 = num4 - num2 * num;
		double num15 = num5 - num3 * num;
		double? num16 = null;
		double? num17 = null;
		if (!bool_10 || !(num14 < double_9))
		{
			if (!bool_10 && num14 > double_10)
			{
				double num18 = double_10 - num4;
				if (num18 <= 0.01)
				{
					num14 = double_10;
					num15 = num5 - num3 * double_13;
				}
				else
				{
					double num19 = Math.Max(0.0, double_13 - num18 * Math.Sqrt(2.0));
					num16 = double_10;
					num17 = num5 - num3 * num18;
					num14 = double_10;
					num15 = num17.Value - num3 * num19;
				}
			}
		}
		else
		{
			double num20 = num4 - double_9;
			if (num20 <= 0.01)
			{
				num14 = double_9;
				num15 = num5 - num3 * double_13;
			}
			else
			{
				double num21 = Math.Max(0.0, double_13 - num20 * Math.Sqrt(2.0));
				num16 = double_9;
				num17 = num5 - num3 * num20;
				num14 = double_9;
				num15 = num17.Value - num3 * num21;
			}
		}
		List<Point> list = new List<Point>();
		list.Add(new Point(num14, num15));
		if (num16.HasValue && num17.HasValue)
		{
			list.Add(new Point(num16.Value, num17.Value));
		}
		if (num8.HasValue && num9.HasValue)
		{
			list.Add(new Point(num8.Value, num9.Value));
		}
		list.Add(new Point(num6, num7));
		return list;
	}

	private void THqUsXxdQtb(List<Point> list_1, List<Point> list_2, double double_7)
	{
		if (list_1 != null && list_2 != null && list_1.Count >= 2 && list_2.Count >= 2)
		{
			int int_ = (int)Math.Max(3.0, 300.0 / Math.Max(10.0, double_7));
			MXaUs0Y2X6W(list_1, list_2, int_);
		}
	}

	private void MXaUs0Y2X6W(List<Point> list_1, List<Point> list_2, int int_2 = 5)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (list_1 == null || list_2 == null || list_1.Count < 2 || list_2.Count < 2)
		{
			return;
		}
		double num = 0.0;
		Vector val;
		for (int i = 0; i < list_1.Count - 1; i++)
		{
			double num2 = num;
			val = list_1[i + 1] - list_1[i];
			num = num2 + val.Length;
		}
		double num3 = 0.0;
		for (int j = 0; j < list_2.Count - 1; j++)
		{
			double num4 = num3;
			val = list_2[j + 1] - list_2[j];
			num3 = num4 + val.Length;
		}
		if (num >= 1.0 && num3 >= 1.0)
		{
			for (int k = 1; k <= int_2; k++)
			{
				double double_ = (double)k / (double)(int_2 + 1);
				Point val2 = U9XUs2srIkv(list_1, num, double_);
				Point val3 = U9XUs2srIkv(list_2, num3, double_);
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = val2.X,
					Y1 = val2.Y,
					X2 = val3.X,
					Y2 = val3.Y,
					Stroke = "#F472B6",
					Thickness = 1.0
				});
			}
		}
	}

	private static Point U9XUs2srIkv(List<Point> list_1, double double_7, double double_8)
	{
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		double num = double_7 * double_8;
		double num2 = 0.0;
		for (int i = 0; i < list_1.Count - 1; i++)
		{
			Vector val = list_1[i + 1] - list_1[i];
			double length = val.Length;
			if (!(num2 + length < num) || i == list_1.Count - 2)
			{
				double val2 = ((length <= 0.0001) ? 0.0 : ((num - num2) / length));
				val2 = Math.Max(0.0, Math.Min(1.0, val2));
				Point val3 = list_1[i];
				double x = val3.X;
				double num3 = val2;
				val3 = list_1[i + 1];
				double x2 = val3.X;
				val3 = list_1[i];
				double num4 = x + num3 * (x2 - val3.X);
				val3 = list_1[i];
				double y = val3.Y;
				double num5 = val2;
				val3 = list_1[i + 1];
				double y2 = val3.Y;
				val3 = list_1[i];
				return new Point(num4, y + num5 * (y2 - val3.Y));
			}
			num2 += length;
		}
		return list_1.Last();
	}

	[CompilerGenerated]
	private void MwjUsf93sVC(object object_4)
	{
		ExecuteApply(object_4 as Window);
	}

	[CompilerGenerated]
	private void O0FUsIfHSCl(object object_4)
	{
		wwyUsDYjpDS();
	}

	[CompilerGenerated]
	private void WxnUsyngpte(object object_4)
	{
		MmRUsRrDoy5();
	}

	[CompilerGenerated]
	private void NxkUsSqygmh(object object_4)
	{
		YVgUsJRvnt1();
	}

	[CompilerGenerated]
	private void EtbUsWPhp6y(object object_4)
	{
		SelectedLeftTabIndex = ((SelectedLeftTabIndex == 0) ? 1 : 0);
	}

	[CompilerGenerated]
	private void vauUs8xh1QL(object object_4)
	{
		WrhUsPXkKOa();
	}

	[CompilerGenerated]
	private void KTPUs5evwvD(object object_4)
	{
		IsQuickLayoutOpen = false;
	}

	[CompilerGenerated]
	private void UW9UsuWHpwa(object object_4)
	{
		foreach (ShearWallSelectableItem quickWallName in QuickWallNames)
		{
			quickWallName.IsSelected = true;
		}
	}

	[CompilerGenerated]
	private void nP1Us1Kq4oK(object object_4)
	{
		foreach (ShearWallSelectableItem quickWallName in QuickWallNames)
		{
			quickWallName.IsSelected = false;
		}
	}

	[CompilerGenerated]
	private void fDtUs7hwTEg(object object_4)
	{
		S0AUsBux1L9();
	}

	[CompilerGenerated]
	private void GqSUsOOh7nX(object object_4)
	{
		qJkUsGum3yn(object_4 as ShearWallSegment);
	}

	[CompilerGenerated]
	private void cTDUsqoasGL(object object_4)
	{
		XtVUshKWJJ4(object_4 as ShearWallSegment);
	}

	[CompilerGenerated]
	private void QDKUsgPMOn1(object object_4)
	{
		c7kUswujrsn(object_4 as ShearWallSegment);
	}

	[CompilerGenerated]
	private void R7CUsa6jbTO(object? sender, PropertyChangedEventArgs e)
	{
		UpdateCanvas();
	}

	internal static bool ol7P28wcKIJFnvSfC5Na()
	{
		return Rlob01wcaKH87reioSRj == null;
	}
}
