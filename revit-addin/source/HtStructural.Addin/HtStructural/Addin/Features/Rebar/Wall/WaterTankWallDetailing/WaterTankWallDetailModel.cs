using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.WaterTankWallDetailing;

public class WaterTankWallDetailModel : ObservableObject
{
	private string _configName = "Default";

	private WaterTankWallItem _currentWall;

	private double _commonCover = 25.0;

	private double _coverTopBottom = 25.0;

	private double _coverLeftRight = 25.0;

	private double _coverStartEnd = 25.0;

	private bool _useNumberWithSpacing;

	private string _verticalDiameter = "D12";

	private double _verticalSpacing = 200.0;

	private bool _isDoubleLayerVertical = true;

	private string _horizontalDiameter = "D10";

	private double _horizontalSpacing = 200.0;

	private bool _isDoubleLayerHorizontal = true;

	private bool _hasTopHookInner = true;

	private double _topHookLengthInner = 150.0;

	private bool _flipTopHookInner;

	private bool _hasBottomHookInner = true;

	private double _bottomHookLengthInner = 150.0;

	private bool _flipBottomHookInner;

	private bool _hasTopHookOuter = true;

	private double _topHookLengthOuter = 150.0;

	private bool _flipTopHookOuter;

	private bool _hasBottomHookOuter = true;

	private double _bottomHookLengthOuter = 150.0;

	private bool _flipBottomHookOuter;

	private double _topOffset = -50.0;

	private double _bottomOffset;

	private bool _flipHorizontalLayer;

	private bool _hasHorizontalHookInner = true;

	private double _horizontalHookLengthInner = 250.0;

	private bool _flipHorizontalHookInner;

	private bool _hasHorizontalHookOuter = true;

	private double _horizontalHookLengthOuter = 250.0;

	private bool _flipHorizontalHookOuter;

	private bool _hasHorizontalHook = true;

	private string _horizontalHookType = "Standard - 90 deg.";

	private double _horizontalHookLength = 250.0;

	private bool _hasCLink = true;

	private string _clinkDiameter = "D8";

	private double _clinkVerticalSpacing = 400.0;

	private double _clinkHorizontalSpacing = 400.0;

	private bool _flipCLinkHook;

	private string _clinkHookType = "Stirrup/Tie - 135 deg.";

	private int _clinkStartRow = 2;

	private bool _clinkSkipTopRow = true;

	private bool _enableBottomHaunch = true;

	private double _bottomChamferX = 200.0;

	private double _bottomChamferY = 200.0;

	private string _bottomHaunchDiameter = "D12";

	private double _bottomHaunchSpacing = 200.0;

	private double _bottomHaunchL1 = 500.0;

	private double _bottomHaunchL3 = 500.0;

	private bool _enableCornerHaunch = true;

	private double _cornerChamferX = 200.0;

	private double _cornerChamferY = 200.0;

	private string _cornerHaunchDiameter = "D12";

	private double _cornerHaunchSpacing = 200.0;

	private double _cornerHaunchL1 = 500.0;

	private double _cornerHaunchL3 = 500.0;

	private bool _showConcrete3D = true;

	private bool _showWireframe3D = true;

	private bool _showVerticalRebar3D = true;

	private bool _showHorizontalRebar3D = true;

	private bool _showCLinks3D = true;

	private bool _showHaunch3D = true;

	private double _concreteOpacity3D = 0.25;

	private bool _enableBottomSlabRebar = true;

	private bool _enableBottomSlabTopMesh = true;

	private string _bottomSlabBottomDiaX = "D12";

	private double _bottomSlabBottomSpacingX = 150.0;

	private double _bottomSlabBottomHookX = 200.0;

	private string _bottomSlabBottomDiaY = "D12";

	private double _bottomSlabBottomSpacingY = 150.0;

	private double _bottomSlabBottomHookY = 200.0;

	private string _bottomSlabTopDiaX = "D12";

	private double _bottomSlabTopSpacingX = 150.0;

	private double _bottomSlabTopHookX = 200.0;

	private string _bottomSlabTopDiaY = "D12";

	private double _bottomSlabTopSpacingY = 150.0;

	private double _bottomSlabTopHookY = 200.0;

	private bool _enableBottomSlabChairs = true;

	private string _bottomSlabChairDia = "D10";

	private double _bottomSlabChairSpacing = 400.0;

	private double _bottomSlabCoverBottom = 25.0;

	private double _bottomSlabCoverTop = 25.0;

	private double _bottomSlabCoverSide = 25.0;

	private static object Uq36YuwYlKwcwB25WN3I;

	public string ConfigName
	{
		get
		{
			return _configName;
		}
		set
		{
			_configName = value;
			OnPropertyChanged("ConfigName");
		}
	}

	public string Name
	{
		get
		{
			return _configName;
		}
		set
		{
			_configName = value;
			OnPropertyChanged("Name");
			OnPropertyChanged("ConfigName");
		}
	}

	[JsonIgnore]
	public ObservableCollection<WaterTankWallItem> SelectedWalls { get; set; } = new ObservableCollection<WaterTankWallItem>();

	[JsonIgnore]
	public WaterTankWallItem CurrentWall
	{
		get
		{
			return _currentWall;
		}
		set
		{
			_currentWall = value;
			OnPropertyChanged("CurrentWall");
		}
	}

	[JsonIgnore]
	public Element WallElement => CurrentWall?.WallElement;

	public double WallHeight => CurrentWall?.Height ?? 0.0;

	public double WallLength => CurrentWall?.Length ?? 0.0;

	public double WallThickness => CurrentWall?.Thickness ?? 0.0;

	public double CommonCover
	{
		get
		{
			return _commonCover;
		}
		set
		{
			_commonCover = value;
			OnPropertyChanged("CommonCover");
			_coverTopBottom = value;
			_coverLeftRight = value;
			_coverStartEnd = value;
		}
	}

	public double ConcreteCover
	{
		get
		{
			return _commonCover;
		}
		set
		{
			_commonCover = value;
			CommonCover = value;
			OnPropertyChanged("ConcreteCover");
		}
	}

	public double CoverTopBottom
	{
		get
		{
			return _coverTopBottom;
		}
		set
		{
			_coverTopBottom = value;
			OnPropertyChanged("CoverTopBottom");
		}
	}

	public double CoverLeftRight
	{
		get
		{
			return _coverLeftRight;
		}
		set
		{
			_coverLeftRight = value;
			OnPropertyChanged("CoverLeftRight");
		}
	}

	public double CoverStartEnd
	{
		get
		{
			return _coverStartEnd;
		}
		set
		{
			_coverStartEnd = value;
			OnPropertyChanged("CoverStartEnd");
		}
	}

	public bool UseNumberWithSpacing
	{
		get
		{
			return _useNumberWithSpacing;
		}
		set
		{
			_useNumberWithSpacing = value;
			OnPropertyChanged("UseNumberWithSpacing");
		}
	}

	public string VerticalDiameter
	{
		get
		{
			return _verticalDiameter;
		}
		set
		{
			_verticalDiameter = value;
			OnPropertyChanged("VerticalDiameter");
		}
	}

	public double VerticalSpacing
	{
		get
		{
			return _verticalSpacing;
		}
		set
		{
			_verticalSpacing = value;
			OnPropertyChanged("VerticalSpacing");
		}
	}

	public bool IsDoubleLayerVertical
	{
		get
		{
			return _isDoubleLayerVertical;
		}
		set
		{
			_isDoubleLayerVertical = value;
			OnPropertyChanged("IsDoubleLayerVertical");
		}
	}

	public string HorizontalDiameter
	{
		get
		{
			return _horizontalDiameter;
		}
		set
		{
			_horizontalDiameter = value;
			OnPropertyChanged("HorizontalDiameter");
		}
	}

	public double HorizontalSpacing
	{
		get
		{
			return _horizontalSpacing;
		}
		set
		{
			_horizontalSpacing = value;
			OnPropertyChanged("HorizontalSpacing");
		}
	}

	public bool IsDoubleLayerHorizontal
	{
		get
		{
			return _isDoubleLayerHorizontal;
		}
		set
		{
			_isDoubleLayerHorizontal = value;
			OnPropertyChanged("IsDoubleLayerHorizontal");
		}
	}

	public bool HasTopHookInner
	{
		get
		{
			return _hasTopHookInner;
		}
		set
		{
			_hasTopHookInner = value;
			OnPropertyChanged("HasTopHookInner");
		}
	}

	public double TopHookLengthInner
	{
		get
		{
			return _topHookLengthInner;
		}
		set
		{
			_topHookLengthInner = value;
			OnPropertyChanged("TopHookLengthInner");
		}
	}

	public bool FlipTopHookInner
	{
		get
		{
			return _flipTopHookInner;
		}
		set
		{
			_flipTopHookInner = value;
			OnPropertyChanged("FlipTopHookInner");
		}
	}

	public bool HasBottomHookInner
	{
		get
		{
			return _hasBottomHookInner;
		}
		set
		{
			_hasBottomHookInner = value;
			OnPropertyChanged("HasBottomHookInner");
		}
	}

	public double BottomHookLengthInner
	{
		get
		{
			return _bottomHookLengthInner;
		}
		set
		{
			_bottomHookLengthInner = value;
			OnPropertyChanged("BottomHookLengthInner");
		}
	}

	public bool FlipBottomHookInner
	{
		get
		{
			return _flipBottomHookInner;
		}
		set
		{
			_flipBottomHookInner = value;
			OnPropertyChanged("FlipBottomHookInner");
		}
	}

	public bool HasTopHookOuter
	{
		get
		{
			return _hasTopHookOuter;
		}
		set
		{
			_hasTopHookOuter = value;
			OnPropertyChanged("HasTopHookOuter");
		}
	}

	public double TopHookLengthOuter
	{
		get
		{
			return _topHookLengthOuter;
		}
		set
		{
			_topHookLengthOuter = value;
			OnPropertyChanged("TopHookLengthOuter");
		}
	}

	public bool FlipTopHookOuter
	{
		get
		{
			return _flipTopHookOuter;
		}
		set
		{
			_flipTopHookOuter = value;
			OnPropertyChanged("FlipTopHookOuter");
		}
	}

	public bool HasBottomHookOuter
	{
		get
		{
			return _hasBottomHookOuter;
		}
		set
		{
			_hasBottomHookOuter = value;
			OnPropertyChanged("HasBottomHookOuter");
		}
	}

	public double BottomHookLengthOuter
	{
		get
		{
			return _bottomHookLengthOuter;
		}
		set
		{
			_bottomHookLengthOuter = value;
			OnPropertyChanged("BottomHookLengthOuter");
		}
	}

	public bool FlipBottomHookOuter
	{
		get
		{
			return _flipBottomHookOuter;
		}
		set
		{
			_flipBottomHookOuter = value;
			OnPropertyChanged("FlipBottomHookOuter");
		}
	}

	public double TopHookLength
	{
		get
		{
			return _topHookLengthInner;
		}
		set
		{
			_topHookLengthInner = value;
			_topHookLengthOuter = value;
			OnPropertyChanged("TopHookLength");
			OnPropertyChanged("TopHookLengthInner");
			OnPropertyChanged("TopHookLengthOuter");
		}
	}

	public double BottomHookLength
	{
		get
		{
			return _bottomHookLengthInner;
		}
		set
		{
			_bottomHookLengthInner = value;
			_bottomHookLengthOuter = value;
			OnPropertyChanged("BottomHookLength");
			OnPropertyChanged("BottomHookLengthInner");
			OnPropertyChanged("BottomHookLengthOuter");
		}
	}

	public bool HasFoundationDowel
	{
		get
		{
			if (!_hasBottomHookInner)
			{
				return _hasBottomHookOuter;
			}
			return true;
		}
		set
		{
			_hasBottomHookInner = value;
			_hasBottomHookOuter = value;
			OnPropertyChanged("HasFoundationDowel");
			OnPropertyChanged("HasBottomHookInner");
			OnPropertyChanged("HasBottomHookOuter");
		}
	}

	public bool HasTopAnchorage
	{
		get
		{
			if (_hasTopHookInner)
			{
				return true;
			}
			return _hasTopHookOuter;
		}
		set
		{
			_hasTopHookInner = value;
			_hasTopHookOuter = value;
			OnPropertyChanged("HasTopAnchorage");
			OnPropertyChanged("HasTopHookInner");
			OnPropertyChanged("HasTopHookOuter");
		}
	}

	public double TopOffset
	{
		get
		{
			return _topOffset;
		}
		set
		{
			_topOffset = value;
			OnPropertyChanged("TopOffset");
		}
	}

	public double BottomOffset
	{
		get
		{
			return _bottomOffset;
		}
		set
		{
			_bottomOffset = value;
			OnPropertyChanged("BottomOffset");
		}
	}

	public bool FlipHorizontalLayer
	{
		get
		{
			return _flipHorizontalLayer;
		}
		set
		{
			_flipHorizontalLayer = value;
			OnPropertyChanged("FlipHorizontalLayer");
		}
	}

	public bool HasHorizontalHookInner
	{
		get
		{
			return _hasHorizontalHookInner;
		}
		set
		{
			_hasHorizontalHookInner = value;
			OnPropertyChanged("HasHorizontalHookInner");
		}
	}

	public double HorizontalHookLengthInner
	{
		get
		{
			return _horizontalHookLengthInner;
		}
		set
		{
			_horizontalHookLengthInner = value;
			OnPropertyChanged("HorizontalHookLengthInner");
		}
	}

	public bool FlipHorizontalHookInner
	{
		get
		{
			return _flipHorizontalHookInner;
		}
		set
		{
			_flipHorizontalHookInner = value;
			OnPropertyChanged("FlipHorizontalHookInner");
		}
	}

	public bool HasHorizontalHookOuter
	{
		get
		{
			return _hasHorizontalHookOuter;
		}
		set
		{
			_hasHorizontalHookOuter = value;
			OnPropertyChanged("HasHorizontalHookOuter");
		}
	}

	public double HorizontalHookLengthOuter
	{
		get
		{
			return _horizontalHookLengthOuter;
		}
		set
		{
			_horizontalHookLengthOuter = value;
			OnPropertyChanged("HorizontalHookLengthOuter");
		}
	}

	public bool FlipHorizontalHookOuter
	{
		get
		{
			return _flipHorizontalHookOuter;
		}
		set
		{
			_flipHorizontalHookOuter = value;
			OnPropertyChanged("FlipHorizontalHookOuter");
		}
	}

	public bool HasHorizontalHook
	{
		get
		{
			if (_hasHorizontalHookInner)
			{
				return true;
			}
			return _hasHorizontalHookOuter;
		}
		set
		{
			_hasHorizontalHook = value;
			_hasHorizontalHookInner = value;
			_hasHorizontalHookOuter = value;
			OnPropertyChanged("HasHorizontalHook");
			OnPropertyChanged("HasHorizontalHookInner");
			OnPropertyChanged("HasHorizontalHookOuter");
		}
	}

	public string HorizontalHookType
	{
		get
		{
			return _horizontalHookType;
		}
		set
		{
			_horizontalHookType = value;
			OnPropertyChanged("HorizontalHookType");
		}
	}

	public double HorizontalHookLength
	{
		get
		{
			return _horizontalHookLength;
		}
		set
		{
			_horizontalHookLength = value;
			OnPropertyChanged("HorizontalHookLength");
		}
	}

	public bool HasCLink
	{
		get
		{
			return _hasCLink;
		}
		set
		{
			_hasCLink = value;
			OnPropertyChanged("HasCLink");
		}
	}

	public bool EnableCLinks
	{
		get
		{
			return _hasCLink;
		}
		set
		{
			_hasCLink = value;
			HasCLink = value;
			OnPropertyChanged("EnableCLinks");
		}
	}

	public string CLinkDiameter
	{
		get
		{
			return _clinkDiameter;
		}
		set
		{
			_clinkDiameter = value;
			OnPropertyChanged("CLinkDiameter");
		}
	}

	public double CLinkVerticalSpacing
	{
		get
		{
			return _clinkVerticalSpacing;
		}
		set
		{
			_clinkVerticalSpacing = value;
			OnPropertyChanged("CLinkVerticalSpacing");
		}
	}

	public double CLinkSpacingY
	{
		get
		{
			return _clinkVerticalSpacing;
		}
		set
		{
			_clinkVerticalSpacing = value;
			CLinkVerticalSpacing = value;
			OnPropertyChanged("CLinkSpacingY");
		}
	}

	public double CLinkHorizontalSpacing
	{
		get
		{
			return _clinkHorizontalSpacing;
		}
		set
		{
			_clinkHorizontalSpacing = value;
			OnPropertyChanged("CLinkHorizontalSpacing");
		}
	}

	public double CLinkSpacingX
	{
		get
		{
			return _clinkHorizontalSpacing;
		}
		set
		{
			_clinkHorizontalSpacing = value;
			CLinkHorizontalSpacing = value;
			OnPropertyChanged("CLinkSpacingX");
		}
	}

	public bool FlipCLinkHook
	{
		get
		{
			return _flipCLinkHook;
		}
		set
		{
			_flipCLinkHook = value;
			OnPropertyChanged("FlipCLinkHook");
		}
	}

	public string CLinkHookType
	{
		get
		{
			return _clinkHookType;
		}
		set
		{
			_clinkHookType = value;
			OnPropertyChanged("CLinkHookType");
		}
	}

	public int CLinkStartRow
	{
		get
		{
			return _clinkStartRow;
		}
		set
		{
			_clinkStartRow = value;
			OnPropertyChanged("CLinkStartRow");
		}
	}

	public bool CLinkSkipTopRow
	{
		get
		{
			return _clinkSkipTopRow;
		}
		set
		{
			_clinkSkipTopRow = value;
			OnPropertyChanged("CLinkSkipTopRow");
		}
	}

	public bool EnableBottomHaunch
	{
		get
		{
			return _enableBottomHaunch;
		}
		set
		{
			_enableBottomHaunch = value;
			OnPropertyChanged("EnableBottomHaunch");
		}
	}

	public double BottomChamferX
	{
		get
		{
			return _bottomChamferX;
		}
		set
		{
			_bottomChamferX = value;
			_bottomChamferY = value;
			OnPropertyChanged("BottomChamferX");
			OnPropertyChanged("BottomChamferY");
		}
	}

	public double BottomChamferY
	{
		get
		{
			return _bottomChamferY;
		}
		set
		{
			_bottomChamferY = value;
			OnPropertyChanged("BottomChamferY");
		}
	}

	public string BottomHaunchDiameter
	{
		get
		{
			return _bottomHaunchDiameter;
		}
		set
		{
			_bottomHaunchDiameter = value;
			OnPropertyChanged("BottomHaunchDiameter");
		}
	}

	public double BottomHaunchSpacing
	{
		get
		{
			return _bottomHaunchSpacing;
		}
		set
		{
			_bottomHaunchSpacing = value;
			OnPropertyChanged("BottomHaunchSpacing");
		}
	}

	public double BottomHaunchL1
	{
		get
		{
			return _bottomHaunchL1;
		}
		set
		{
			_bottomHaunchL1 = value;
			OnPropertyChanged("BottomHaunchL1");
		}
	}

	public double BottomHaunchL3
	{
		get
		{
			return _bottomHaunchL3;
		}
		set
		{
			_bottomHaunchL3 = value;
			OnPropertyChanged("BottomHaunchL3");
		}
	}

	public bool EnableCornerHaunch
	{
		get
		{
			return _enableCornerHaunch;
		}
		set
		{
			_enableCornerHaunch = value;
			OnPropertyChanged("EnableCornerHaunch");
		}
	}

	public double CornerChamferX
	{
		get
		{
			return _cornerChamferX;
		}
		set
		{
			_cornerChamferX = value;
			OnPropertyChanged("CornerChamferX");
		}
	}

	public double CornerChamferY
	{
		get
		{
			return _cornerChamferY;
		}
		set
		{
			_cornerChamferY = value;
			OnPropertyChanged("CornerChamferY");
		}
	}

	public string CornerHaunchDiameter
	{
		get
		{
			return _cornerHaunchDiameter;
		}
		set
		{
			_cornerHaunchDiameter = value;
			OnPropertyChanged("CornerHaunchDiameter");
		}
	}

	public double CornerHaunchSpacing
	{
		get
		{
			return _cornerHaunchSpacing;
		}
		set
		{
			_cornerHaunchSpacing = value;
			OnPropertyChanged("CornerHaunchSpacing");
		}
	}

	public double CornerHaunchL1
	{
		get
		{
			return _cornerHaunchL1;
		}
		set
		{
			_cornerHaunchL1 = value;
			OnPropertyChanged("CornerHaunchL1");
		}
	}

	public double CornerHaunchL3
	{
		get
		{
			return _cornerHaunchL3;
		}
		set
		{
			_cornerHaunchL3 = value;
			OnPropertyChanged("CornerHaunchL3");
		}
	}

	public bool ShowConcrete3D
	{
		get
		{
			return _showConcrete3D;
		}
		set
		{
			_showConcrete3D = value;
			OnPropertyChanged("ShowConcrete3D");
		}
	}

	public bool ShowWireframe3D
	{
		get
		{
			return _showWireframe3D;
		}
		set
		{
			_showWireframe3D = value;
			OnPropertyChanged("ShowWireframe3D");
		}
	}

	public bool ShowVerticalRebar3D
	{
		get
		{
			return _showVerticalRebar3D;
		}
		set
		{
			_showVerticalRebar3D = value;
			OnPropertyChanged("ShowVerticalRebar3D");
		}
	}

	public bool ShowHorizontalRebar3D
	{
		get
		{
			return _showHorizontalRebar3D;
		}
		set
		{
			_showHorizontalRebar3D = value;
			OnPropertyChanged("ShowHorizontalRebar3D");
		}
	}

	public bool ShowCLinks3D
	{
		get
		{
			return _showCLinks3D;
		}
		set
		{
			_showCLinks3D = value;
			OnPropertyChanged("ShowCLinks3D");
		}
	}

	public bool ShowHaunch3D
	{
		get
		{
			return _showHaunch3D;
		}
		set
		{
			_showHaunch3D = value;
			OnPropertyChanged("ShowHaunch3D");
		}
	}

	public double ConcreteOpacity3D
	{
		get
		{
			return _concreteOpacity3D;
		}
		set
		{
			_concreteOpacity3D = value;
			OnPropertyChanged("ConcreteOpacity3D");
		}
	}

	public bool EnableBottomSlabRebar
	{
		get
		{
			return _enableBottomSlabRebar;
		}
		set
		{
			_enableBottomSlabRebar = value;
			OnPropertyChanged("EnableBottomSlabRebar");
		}
	}

	public bool EnableBottomSlabTopMesh
	{
		get
		{
			return _enableBottomSlabTopMesh;
		}
		set
		{
			_enableBottomSlabTopMesh = value;
			OnPropertyChanged("EnableBottomSlabTopMesh");
		}
	}

	public string BottomSlabBottomDiaX
	{
		get
		{
			return _bottomSlabBottomDiaX;
		}
		set
		{
			_bottomSlabBottomDiaX = value;
			OnPropertyChanged("BottomSlabBottomDiaX");
		}
	}

	public double BottomSlabBottomSpacingX
	{
		get
		{
			return _bottomSlabBottomSpacingX;
		}
		set
		{
			_bottomSlabBottomSpacingX = value;
			OnPropertyChanged("BottomSlabBottomSpacingX");
		}
	}

	public double BottomSlabBottomHookX
	{
		get
		{
			return _bottomSlabBottomHookX;
		}
		set
		{
			_bottomSlabBottomHookX = value;
			OnPropertyChanged("BottomSlabBottomHookX");
		}
	}

	public string BottomSlabBottomDiaY
	{
		get
		{
			return _bottomSlabBottomDiaY;
		}
		set
		{
			_bottomSlabBottomDiaY = value;
			OnPropertyChanged("BottomSlabBottomDiaY");
		}
	}

	public double BottomSlabBottomSpacingY
	{
		get
		{
			return _bottomSlabBottomSpacingY;
		}
		set
		{
			_bottomSlabBottomSpacingY = value;
			OnPropertyChanged("BottomSlabBottomSpacingY");
		}
	}

	public double BottomSlabBottomHookY
	{
		get
		{
			return _bottomSlabBottomHookY;
		}
		set
		{
			_bottomSlabBottomHookY = value;
			OnPropertyChanged("BottomSlabBottomHookY");
		}
	}

	public string BottomSlabTopDiaX
	{
		get
		{
			return _bottomSlabTopDiaX;
		}
		set
		{
			_bottomSlabTopDiaX = value;
			OnPropertyChanged("BottomSlabTopDiaX");
		}
	}

	public double BottomSlabTopSpacingX
	{
		get
		{
			return _bottomSlabTopSpacingX;
		}
		set
		{
			_bottomSlabTopSpacingX = value;
			OnPropertyChanged("BottomSlabTopSpacingX");
		}
	}

	public double BottomSlabTopHookX
	{
		get
		{
			return _bottomSlabTopHookX;
		}
		set
		{
			_bottomSlabTopHookX = value;
			OnPropertyChanged("BottomSlabTopHookX");
		}
	}

	public string BottomSlabTopDiaY
	{
		get
		{
			return _bottomSlabTopDiaY;
		}
		set
		{
			_bottomSlabTopDiaY = value;
			OnPropertyChanged("BottomSlabTopDiaY");
		}
	}

	public double BottomSlabTopSpacingY
	{
		get
		{
			return _bottomSlabTopSpacingY;
		}
		set
		{
			_bottomSlabTopSpacingY = value;
			OnPropertyChanged("BottomSlabTopSpacingY");
		}
	}

	public double BottomSlabTopHookY
	{
		get
		{
			return _bottomSlabTopHookY;
		}
		set
		{
			_bottomSlabTopHookY = value;
			OnPropertyChanged("BottomSlabTopHookY");
		}
	}

	public bool EnableBottomSlabChairs
	{
		get
		{
			return _enableBottomSlabChairs;
		}
		set
		{
			_enableBottomSlabChairs = value;
			OnPropertyChanged("EnableBottomSlabChairs");
		}
	}

	public string BottomSlabChairDia
	{
		get
		{
			return _bottomSlabChairDia;
		}
		set
		{
			_bottomSlabChairDia = value;
			OnPropertyChanged("BottomSlabChairDia");
		}
	}

	public double BottomSlabChairSpacing
	{
		get
		{
			return _bottomSlabChairSpacing;
		}
		set
		{
			_bottomSlabChairSpacing = value;
			OnPropertyChanged("BottomSlabChairSpacing");
		}
	}

	public double BottomSlabCoverBottom
	{
		get
		{
			return _bottomSlabCoverBottom;
		}
		set
		{
			_bottomSlabCoverBottom = value;
			OnPropertyChanged("BottomSlabCoverBottom");
		}
	}

	public double BottomSlabCoverTop
	{
		get
		{
			return _bottomSlabCoverTop;
		}
		set
		{
			_bottomSlabCoverTop = value;
			OnPropertyChanged("BottomSlabCoverTop");
		}
	}

	public double BottomSlabCoverSide
	{
		get
		{
			return _bottomSlabCoverSide;
		}
		set
		{
			_bottomSlabCoverSide = value;
			OnPropertyChanged("BottomSlabCoverSide");
		}
	}

	internal static bool htjePuwYM5BJtKwGLgOA()
	{
		return Uq36YuwYlKwcwB25WN3I == null;
	}
}
