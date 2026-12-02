using System;
using System.Collections.ObjectModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CocVuong;

public sealed class SquarePileDetailModel : ObservableObject
{
	private string _hostMark = "CV-01";

	private long _hostElementId;

	private SquarePileSegmentKind _segmentKind = SquarePileSegmentKind.TipP2;

	private double _widthMm = 250.0;

	private double _heightMm = 250.0;

	private double _lengthMm = 7000.0;

	private double _coverMm = 25.0;

	private int _mainCornerBarCount = 4;

	private int _mainSideBarCount;

	private double _mainBarDiameterMm = 16.0;

	private bool _hasTopHook90 = true;

	private double _topHookLengthMm = 150.0;

	private double _tipTaperLengthMm = 420.0;

	private bool _hasTopEndMesh = true;

	private bool _hasBottomEndMesh;

	private int _endMeshLayerCount = 4;

	private double _endMeshSpacingMm = 50.0;

	private double _endMeshBarDiameterMm = 6.0;

	private double _endMeshGridSpacingMm = 50.0;

	private double _tipLengthMm = 420.0;

	private bool _hasCenterTipBar = true;

	private double _centerTipBarDiameterMm = 22.0;

	private double _centerTipBarLengthMm = 750.0;

	private bool _hasTipSpiral = true;

	private double _tipSpiralDiameterMm = 6.0;

	private double _tipSpiralSpacingMm = 50.0;

	private bool _hasLiftingLugs = true;

	private double _liftingLugLocationRatio = 0.207;

	private double _liftingLugDiameterMm = 10.0;

	private double _liftingLugProtrusionHeightMm = 70.0;

	private double _liftingLugLegExtensionMm = 250.0;

	private bool _hasSteelPlates = true;

	private double _plateLengthMm = 154.0;

	private double _plateWidthMm = 100.0;

	private double _plateThicknessMm = 6.0;

	private bool _hasSpacers = true;

	private double _spacerSpacingMm = 1500.0;

	internal static object uD3jn2QU71YY4Q2DE8px;

	public string HostMark
	{
		get
		{
			return _hostMark;
		}
		set
		{
			_hostMark = (string.IsNullOrWhiteSpace(value) ? "Cọc vuông" : value.Trim());
			OnPropertyChanged("HostMark");
		}
	}

	public long HostElementId
	{
		get
		{
			return _hostElementId;
		}
		set
		{
			_hostElementId = value;
			OnPropertyChanged("HostElementId");
		}
	}

	public SquarePileSegmentKind SegmentKind
	{
		get
		{
			return _segmentKind;
		}
		set
		{
			_segmentKind = value;
			OnPropertyChanged("SegmentKind");
			OnPropertyChanged("IsTipSegment");
			OnPropertyChanged("IsBodySegment");
			OnPropertyChanged("SegmentKindText");
		}
	}

	public bool IsTipSegment => SegmentKind == SquarePileSegmentKind.TipP2;

	public bool IsBodySegment => SegmentKind == SquarePileSegmentKind.BodyP1;

	public string SegmentKindText
	{
		get
		{
			if (!IsTipSegment)
			{
				return "Đoạn thân P-1";
			}
			return "Đoạn mũi P-2";
		}
	}

	public double WidthMm
	{
		get
		{
			return _widthMm;
		}
		set
		{
			_widthMm = Math.Max(150.0, value);
			OnPropertyChanged("WidthMm");
			OnPropertyChanged("DimensionDisplay");
		}
	}

	public double HeightMm
	{
		get
		{
			return _heightMm;
		}
		set
		{
			_heightMm = Math.Max(150.0, value);
			OnPropertyChanged("HeightMm");
			OnPropertyChanged("DimensionDisplay");
		}
	}

	public double LengthMm
	{
		get
		{
			return _lengthMm;
		}
		set
		{
			_lengthMm = Math.Max(1000.0, value);
			OnPropertyChanged("LengthMm");
			OnPropertyChanged("DimensionDisplay");
		}
	}

	public double CoverMm
	{
		get
		{
			return _coverMm;
		}
		set
		{
			_coverMm = Math.Max(10.0, value);
			OnPropertyChanged("CoverMm");
		}
	}

	public string DimensionDisplay => $"{WidthMm:0}x{HeightMm:0} L={LengthMm:0}mm";

	public int MainCornerBarCount
	{
		get
		{
			return _mainCornerBarCount;
		}
		set
		{
			_mainCornerBarCount = Math.Max(4, value);
			OnPropertyChanged("MainCornerBarCount");
			OnPropertyChanged("TotalMainBarCount");
		}
	}

	public int MainSideBarCount
	{
		get
		{
			return _mainSideBarCount;
		}
		set
		{
			_mainSideBarCount = Math.Max(0, value);
			OnPropertyChanged("MainSideBarCount");
			OnPropertyChanged("TotalMainBarCount");
		}
	}

	public int TotalMainBarCount => MainCornerBarCount + MainSideBarCount;

	public double MainBarDiameterMm
	{
		get
		{
			return _mainBarDiameterMm;
		}
		set
		{
			_mainBarDiameterMm = Math.Max(10.0, value);
			OnPropertyChanged("MainBarDiameterMm");
			OnPropertyChanged("MainBarDisplay");
		}
	}

	public bool HasTopHook90
	{
		get
		{
			return _hasTopHook90;
		}
		set
		{
			_hasTopHook90 = value;
			OnPropertyChanged("HasTopHook90");
		}
	}

	public double TopHookLengthMm
	{
		get
		{
			return _topHookLengthMm;
		}
		set
		{
			_topHookLengthMm = Math.Max(50.0, value);
			OnPropertyChanged("TopHookLengthMm");
		}
	}

	public double TipTaperLengthMm
	{
		get
		{
			return _tipTaperLengthMm;
		}
		set
		{
			_tipTaperLengthMm = Math.Max(100.0, value);
			OnPropertyChanged("TipTaperLengthMm");
		}
	}

	public string MainBarDisplay => $"{TotalMainBarCount}Ø{MainBarDiameterMm:0}";

	public bool HasTopEndMesh
	{
		get
		{
			return _hasTopEndMesh;
		}
		set
		{
			_hasTopEndMesh = value;
			OnPropertyChanged("HasTopEndMesh");
		}
	}

	public bool HasBottomEndMesh
	{
		get
		{
			return _hasBottomEndMesh;
		}
		set
		{
			_hasBottomEndMesh = value;
			OnPropertyChanged("HasBottomEndMesh");
		}
	}

	public int EndMeshLayerCount
	{
		get
		{
			return _endMeshLayerCount;
		}
		set
		{
			_endMeshLayerCount = Math.Max(1, Math.Min(10, value));
			OnPropertyChanged("EndMeshLayerCount");
		}
	}

	public double EndMeshSpacingMm
	{
		get
		{
			return _endMeshSpacingMm;
		}
		set
		{
			_endMeshSpacingMm = Math.Max(20.0, value);
			OnPropertyChanged("EndMeshSpacingMm");
		}
	}

	public double EndMeshBarDiameterMm
	{
		get
		{
			return _endMeshBarDiameterMm;
		}
		set
		{
			_endMeshBarDiameterMm = Math.Max(6.0, value);
			OnPropertyChanged("EndMeshBarDiameterMm");
		}
	}

	public double EndMeshGridSpacingMm
	{
		get
		{
			return _endMeshGridSpacingMm;
		}
		set
		{
			_endMeshGridSpacingMm = Math.Max(20.0, value);
			OnPropertyChanged("EndMeshGridSpacingMm");
		}
	}

	public double TipLengthMm
	{
		get
		{
			return _tipLengthMm;
		}
		set
		{
			_tipLengthMm = Math.Max(100.0, value);
			OnPropertyChanged("TipLengthMm");
		}
	}

	public bool HasCenterTipBar
	{
		get
		{
			return _hasCenterTipBar;
		}
		set
		{
			_hasCenterTipBar = value;
			OnPropertyChanged("HasCenterTipBar");
		}
	}

	public double CenterTipBarDiameterMm
	{
		get
		{
			return _centerTipBarDiameterMm;
		}
		set
		{
			_centerTipBarDiameterMm = Math.Max(12.0, value);
			OnPropertyChanged("CenterTipBarDiameterMm");
		}
	}

	public double CenterTipBarLengthMm
	{
		get
		{
			return _centerTipBarLengthMm;
		}
		set
		{
			_centerTipBarLengthMm = Math.Max(200.0, value);
			OnPropertyChanged("CenterTipBarLengthMm");
		}
	}

	public bool HasTipSpiral
	{
		get
		{
			return _hasTipSpiral;
		}
		set
		{
			_hasTipSpiral = value;
			OnPropertyChanged("HasTipSpiral");
		}
	}

	public double TipSpiralDiameterMm
	{
		get
		{
			return _tipSpiralDiameterMm;
		}
		set
		{
			_tipSpiralDiameterMm = Math.Max(6.0, value);
			OnPropertyChanged("TipSpiralDiameterMm");
		}
	}

	public double TipSpiralSpacingMm
	{
		get
		{
			return _tipSpiralSpacingMm;
		}
		set
		{
			_tipSpiralSpacingMm = Math.Max(25.0, value);
			OnPropertyChanged("TipSpiralSpacingMm");
		}
	}

	public bool HasLiftingLugs
	{
		get
		{
			return _hasLiftingLugs;
		}
		set
		{
			_hasLiftingLugs = value;
			OnPropertyChanged("HasLiftingLugs");
		}
	}

	public double LiftingLugLocationRatio
	{
		get
		{
			return _liftingLugLocationRatio;
		}
		set
		{
			_liftingLugLocationRatio = Math.Max(0.1, Math.Min(0.4, value));
			OnPropertyChanged("LiftingLugLocationRatio");
			OnPropertyChanged("LiftingLugDistanceMm");
		}
	}

	public double LiftingLugDistanceMm => Math.Round(LengthMm * LiftingLugLocationRatio);

	public double LiftingLugDiameterMm
	{
		get
		{
			return _liftingLugDiameterMm;
		}
		set
		{
			_liftingLugDiameterMm = Math.Max(8.0, value);
			OnPropertyChanged("LiftingLugDiameterMm");
		}
	}

	public double LiftingLugProtrusionHeightMm
	{
		get
		{
			return _liftingLugProtrusionHeightMm;
		}
		set
		{
			_liftingLugProtrusionHeightMm = Math.Max(30.0, value);
			OnPropertyChanged("LiftingLugProtrusionHeightMm");
		}
	}

	public double LiftingLugLegExtensionMm
	{
		get
		{
			return _liftingLugLegExtensionMm;
		}
		set
		{
			_liftingLugLegExtensionMm = Math.Max(100.0, value);
			OnPropertyChanged("LiftingLugLegExtensionMm");
		}
	}

	public bool HasSteelPlates
	{
		get
		{
			return _hasSteelPlates;
		}
		set
		{
			_hasSteelPlates = value;
			OnPropertyChanged("HasSteelPlates");
		}
	}

	public double PlateLengthMm
	{
		get
		{
			return _plateLengthMm;
		}
		set
		{
			_plateLengthMm = Math.Max(50.0, value);
			OnPropertyChanged("PlateLengthMm");
		}
	}

	public double PlateWidthMm
	{
		get
		{
			return _plateWidthMm;
		}
		set
		{
			_plateWidthMm = Math.Max(50.0, value);
			OnPropertyChanged("PlateWidthMm");
		}
	}

	public double PlateThicknessMm
	{
		get
		{
			return _plateThicknessMm;
		}
		set
		{
			_plateThicknessMm = Math.Max(2.0, value);
			OnPropertyChanged("PlateThicknessMm");
		}
	}

	public bool HasSpacers
	{
		get
		{
			return _hasSpacers;
		}
		set
		{
			_hasSpacers = value;
			OnPropertyChanged("HasSpacers");
		}
	}

	public double SpacerSpacingMm
	{
		get
		{
			return _spacerSpacingMm;
		}
		set
		{
			_spacerSpacingMm = Math.Max(500.0, value);
			OnPropertyChanged("SpacerSpacingMm");
		}
	}

	public ObservableCollection<SquarePileStirrupZone> StirrupZones { get; set; } = new ObservableCollection<SquarePileStirrupZone>();

	public static SquarePileDetailModel CreateDefault(string hostMark = "CV-01", SquarePileSegmentKind segmentKind = SquarePileSegmentKind.TipP2)
	{
		SquarePileDetailModel squarePileDetailModel = new SquarePileDetailModel
		{
			HostMark = hostMark,
			SegmentKind = segmentKind,
			WidthMm = 250.0,
			HeightMm = 250.0,
			LengthMm = ((segmentKind != SquarePileSegmentKind.TipP2) ? 6000 : 7000),
			CoverMm = 25.0,
			MainBarDiameterMm = 16.0,
			MainCornerBarCount = 4,
			HasBottomEndMesh = (segmentKind == SquarePileSegmentKind.BodyP1)
		};
		SquarePileValidator.nP0iOEroWtH(squarePileDetailModel);
		return squarePileDetailModel;
	}

	internal static bool vvyVgLQUOnK8CLE9CE1R()
	{
		return uD3jn2QU71YY4Q2DE8px == null;
	}
}
