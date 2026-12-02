using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Models;

public class BasementWallDetailModel : ObservableObject
{
	private string _configName = "Default";

	private BasementWallItem _currentWall;

	private double _commonCover = 25.0;

	private double _coverTopBottom = 25.0;

	private double _coverLeftRight = 25.0;

	private double _coverStartEnd = 25.0;

	private bool _useNumberWithSpacing;

	private double _anchorageMultiplier = 30.0;

	private string _topHookType = "Stirrup/Tie - 135 deg.";

	private string _horizontalHookType = "Standard - 90 deg.";

	private double _hookLength = 100.0;

	private double _horizontalHookLength = 100.0;

	private double _foundationDowelLength = 500.0;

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

	private string _verticalDiameter = "D12";

	private double _verticalSpacing = 200.0;

	private string _horizontalDiameter = "D10";

	private double _horizontalSpacing = 200.0;

	private double _topOffset = -25.0;

	private double _bottomOffset = 700.0;

	private bool _flipHorizontalLayer;

	private bool _hasHorizontalHook = true;

	private double _startHorizontalOffset;

	private double _endHorizontalOffset;

	private bool _excludeColumnsFromRebar = true;

	private bool _createReinforcementBars;

	private bool _hasCLink = true;

	private string _clinkDiameter = "D8";

	private double _clinkVerticalSpacing = 400.0;

	private double _clinkHorizontalSpacing = 400.0;

	private bool _flipCLinkHook;

	private string _clinkHookType = "Stirrup/Tie - 135 deg.";

	private int _clinkStartRow = 2;

	private bool _clinkSkipTopRow = true;

	private bool _showConcrete3D = true;

	private bool _showWireframe3D = true;

	private bool _showVerticalRebar3D = true;

	private bool _showHorizontalRebar3D = true;

	private bool _showCLinks3D = true;

	private bool _showColumns3D = true;

	private double _concreteOpacity3D = 0.25;

	internal static object pQpoA3hdKANhvbEUP9nX;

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

	[JsonIgnore]
	public ObservableCollection<BasementWallItem> SelectedWalls { get; set; } = new ObservableCollection<BasementWallItem>();

	[JsonIgnore]
	public BasementWallItem CurrentWall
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

	public double AnchorageMultiplier
	{
		get
		{
			return _anchorageMultiplier;
		}
		set
		{
			_anchorageMultiplier = value;
			OnPropertyChanged("AnchorageMultiplier");
		}
	}

	public string TopHookType
	{
		get
		{
			return _topHookType;
		}
		set
		{
			_topHookType = value;
			OnPropertyChanged("TopHookType");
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

	public double HookLength
	{
		get
		{
			return _hookLength;
		}
		set
		{
			_hookLength = value;
			OnPropertyChanged("HookLength");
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

	public double FoundationDowelLength
	{
		get
		{
			return _foundationDowelLength;
		}
		set
		{
			_foundationDowelLength = value;
			OnPropertyChanged("FoundationDowelLength");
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
			if (_hasBottomHookInner)
			{
				return true;
			}
			return _hasBottomHookOuter;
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

	public bool HasHorizontalHook
	{
		get
		{
			return _hasHorizontalHook;
		}
		set
		{
			_hasHorizontalHook = value;
			OnPropertyChanged("HasHorizontalHook");
		}
	}

	public double StartHorizontalOffset
	{
		get
		{
			return _startHorizontalOffset;
		}
		set
		{
			_startHorizontalOffset = value;
			OnPropertyChanged("StartHorizontalOffset");
		}
	}

	public double EndHorizontalOffset
	{
		get
		{
			return _endHorizontalOffset;
		}
		set
		{
			_endHorizontalOffset = value;
			OnPropertyChanged("EndHorizontalOffset");
		}
	}

	public bool ExcludeColumnsFromRebar
	{
		get
		{
			return _excludeColumnsFromRebar;
		}
		set
		{
			_excludeColumnsFromRebar = value;
			OnPropertyChanged("ExcludeColumnsFromRebar");
		}
	}

	public bool CreateReinforcementBars
	{
		get
		{
			return _createReinforcementBars;
		}
		set
		{
			_createReinforcementBars = value;
			OnPropertyChanged("CreateReinforcementBars");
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

	public bool ShowColumns3D
	{
		get
		{
			return _showColumns3D;
		}
		set
		{
			_showColumns3D = value;
			OnPropertyChanged("ShowColumns3D");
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

	public double CalculateAnchorageLength(string diameter)
	{
		if (!string.IsNullOrEmpty(diameter))
		{
			if (!double.TryParse(diameter.Replace("D", "").Replace("d", "").Replace("Φ", "")
				.Replace("φ", ""), out var result))
			{
				return 0.0;
			}
			return AnchorageMultiplier * result;
		}
		return 0.0;
	}

	internal static bool g2gyJLhdEX0hiMbFdJ6M()
	{
		return pQpoA3hdKANhvbEUP9nX == null;
	}
}
