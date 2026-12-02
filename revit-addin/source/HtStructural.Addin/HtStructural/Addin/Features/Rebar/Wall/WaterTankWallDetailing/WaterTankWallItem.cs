using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.WaterTankWallDetailing;

public class WaterTankWallItem : ObservableObject
{
	private string _mark = "W1";

	private string _configName = "Default";

	private double _thickness = 250.0;

	private double _height = 3000.0;

	private double _length = 5000.0;

	private bool _hasHaunchSide1 = true;

	private bool _hasHaunchSide2;

	private string _verticalDiameter = "D12";

	private double _verticalSpacing = 200.0;

	private string _horizontalDiameter = "D10";

	private double _horizontalSpacing = 200.0;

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

	private double _horizontalHookLength = 100.0;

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

	private bool _useNumberWithSpacing;

	private bool _hasCLink = true;

	private string _clinkDiameter = "D8";

	private double _clinkVerticalSpacing = 400.0;

	private double _clinkHorizontalSpacing = 400.0;

	private bool _flipCLinkHook;

	private string _clinkHookType = "Stirrup/Tie - 135 deg.";

	private int _clinkStartRow = 2;

	private bool _clinkSkipTopRow = true;

	private static object XjZFw4wYCXe7vO9bDGWk;

	[JsonIgnore]
	public Element WallElement { get; set; }

	public string Mark
	{
		get
		{
			return _mark;
		}
		set
		{
			_mark = value;
			OnPropertyChanged("Mark");
		}
	}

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

	public double Thickness
	{
		get
		{
			return _thickness;
		}
		set
		{
			_thickness = value;
			OnPropertyChanged("Thickness");
		}
	}

	public double Height
	{
		get
		{
			return _height;
		}
		set
		{
			_height = value;
			OnPropertyChanged("Height");
		}
	}

	public double Length
	{
		get
		{
			return _length;
		}
		set
		{
			_length = value;
			OnPropertyChanged("Length");
		}
	}

	[JsonIgnore]
	public XYZ StartPoint { get; set; }

	[JsonIgnore]
	public XYZ EndPoint { get; set; }

	[JsonIgnore]
	public XYZ Normal { get; set; }

	[JsonIgnore]
	public double BaseZ { get; set; }

	[JsonIgnore]
	public double TopZ { get; set; }

	public ObservableCollection<WaterTankColumnIntersection> IntersectingColumns { get; set; } = new ObservableCollection<WaterTankColumnIntersection>();

	public ObservableCollection<WaterTankIntersectionNode> CornerNodes { get; set; } = new ObservableCollection<WaterTankIntersectionNode>();

	public WaterTankSlabIntersection BottomSlabIntersection { get; set; } = new WaterTankSlabIntersection();

	public bool HasHaunchSide1
	{
		get
		{
			return _hasHaunchSide1;
		}
		set
		{
			if (_hasHaunchSide1 != value)
			{
				_hasHaunchSide1 = value;
				BottomSlabIntersection.IsDoubleSideHaunch = _hasHaunchSide1 && _hasHaunchSide2;
				OnPropertyChanged("HasHaunchSide1");
				OnPropertyChanged("IsDoubleSideHaunch");
				OnPropertyChanged("CornerSummary");
			}
		}
	}

	public bool HasHaunchSide2
	{
		get
		{
			return _hasHaunchSide2;
		}
		set
		{
			if (_hasHaunchSide2 != value)
			{
				_hasHaunchSide2 = value;
				BottomSlabIntersection.IsDoubleSideHaunch = _hasHaunchSide1 && _hasHaunchSide2;
				OnPropertyChanged("HasHaunchSide2");
				OnPropertyChanged("IsDoubleSideHaunch");
				OnPropertyChanged("CornerSummary");
			}
		}
	}

	public bool IsDoubleSideHaunch
	{
		get
		{
			if (!_hasHaunchSide1)
			{
				return false;
			}
			return _hasHaunchSide2;
		}
		set
		{
			_hasHaunchSide1 = value;
			_hasHaunchSide2 = value;
			BottomSlabIntersection.IsDoubleSideHaunch = value;
			OnPropertyChanged("IsDoubleSideHaunch");
			OnPropertyChanged("HasHaunchSide1");
			OnPropertyChanged("HasHaunchSide2");
			OnPropertyChanged("CornerSummary");
		}
	}

	public string ColumnSummary
	{
		get
		{
			if (!IntersectingColumns.Any())
			{
				return "Khong";
			}
			return string.Join(", ", IntersectingColumns.Select((WaterTankColumnIntersection c) => c.ColumnWidth.ToString("F0")));
		}
	}

	public string CornerSummary
	{
		get
		{
			if (_hasHaunchSide1 && _hasHaunchSide2)
			{
				return "Nách 2 bên (X)";
			}
			if (_hasHaunchSide1)
			{
				return "Nách Cạnh 1";
			}
			if (_hasHaunchSide2)
			{
				return "Nách Cạnh 2";
			}
			return "Không nách";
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
			if (!_hasHorizontalHookInner)
			{
				return _hasHorizontalHookOuter;
			}
			return true;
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

	public string VerticalInfo
	{
		get
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler.AppendLiteral("Ø");
			string verticalDiameter = VerticalDiameter;
			object obj;
			if (verticalDiameter == null)
			{
				obj = null;
			}
			else
			{
				obj = verticalDiameter.Replace("D", "");
				if (obj != null)
				{
					goto IL_003f;
				}
			}
			obj = "?";
			goto IL_003f;
			IL_003f:
			defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
			defaultInterpolatedStringHandler.AppendLiteral("a");
			defaultInterpolatedStringHandler.AppendFormatted(VerticalSpacing, "0");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	public string HorizontalInfo
	{
		get
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler.AppendLiteral("Ø");
			string horizontalDiameter = HorizontalDiameter;
			object obj;
			if (horizontalDiameter == null)
			{
				obj = null;
			}
			else
			{
				obj = horizontalDiameter.Replace("D", "");
				if (obj != null)
				{
					goto IL_003f;
				}
			}
			obj = "?";
			goto IL_003f;
			IL_003f:
			defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
			defaultInterpolatedStringHandler.AppendLiteral("a");
			defaultInterpolatedStringHandler.AppendFormatted(HorizontalSpacing, "0");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	public string CLinkInfo
	{
		get
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			object obj;
			if (HasCLink)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
				defaultInterpolatedStringHandler.AppendLiteral("Ø");
				string cLinkDiameter = CLinkDiameter;
				if (cLinkDiameter == null)
				{
					obj = null;
				}
				else
				{
					obj = cLinkDiameter.Replace("D", "");
					if (obj != null)
					{
						goto IL_0035;
					}
				}
				obj = "?";
				goto IL_0035;
			}
			return "-";
			IL_0035:
			defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
			defaultInterpolatedStringHandler.AppendLiteral("a");
			defaultInterpolatedStringHandler.AppendFormatted(CLinkVerticalSpacing, "0");
			defaultInterpolatedStringHandler.AppendLiteral("x");
			defaultInterpolatedStringHandler.AppendFormatted(CLinkHorizontalSpacing, "0");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	public string VerticalOffsetInfo => $"{TopOffset:0} / {BottomOffset:0}";

	public string HookInfo
	{
		get
		{
			string value = ((!HasTopAnchorage || TopHookLength <= 0.0) ? "0" : $"{TopHookLength:0}");
			string value2 = ((!HasFoundationDowel || BottomHookLength <= 0.0) ? "0" : $"{BottomHookLength:0}");
			string value3 = ((!HasHorizontalHook) ? "0" : "Hook");
			return $"V:{value}/{value2} | H:{value3}";
		}
	}

	public void CopySettingsFrom(WaterTankWallDetailModel model)
	{
		if (model != null)
		{
			VerticalDiameter = model.VerticalDiameter;
			VerticalSpacing = model.VerticalSpacing;
			HorizontalDiameter = model.HorizontalDiameter;
			HorizontalSpacing = model.HorizontalSpacing;
			HasTopHookInner = model.HasTopHookInner;
			TopHookLengthInner = model.TopHookLengthInner;
			FlipTopHookInner = model.FlipTopHookInner;
			HasTopHookOuter = model.HasTopHookOuter;
			TopHookLengthOuter = model.TopHookLengthOuter;
			FlipTopHookOuter = model.FlipTopHookOuter;
			HasBottomHookInner = model.HasBottomHookInner;
			BottomHookLengthInner = model.BottomHookLengthInner;
			FlipBottomHookInner = model.FlipBottomHookInner;
			HasBottomHookOuter = model.HasBottomHookOuter;
			BottomHookLengthOuter = model.BottomHookLengthOuter;
			FlipBottomHookOuter = model.FlipBottomHookOuter;
			HorizontalHookLength = model.HorizontalHookLength;
			HorizontalHookType = model.HorizontalHookType;
			TopOffset = model.TopOffset;
			BottomOffset = model.BottomOffset;
			FlipHorizontalLayer = model.FlipHorizontalLayer;
			HasHorizontalHook = model.HasHorizontalHook;
			HasCLink = model.HasCLink;
			CLinkDiameter = model.CLinkDiameter;
			CLinkVerticalSpacing = model.CLinkVerticalSpacing;
			CLinkHorizontalSpacing = model.CLinkHorizontalSpacing;
			FlipCLinkHook = model.FlipCLinkHook;
			CLinkHookType = model.CLinkHookType;
			CLinkStartRow = model.CLinkStartRow;
			CLinkSkipTopRow = model.CLinkSkipTopRow;
		}
	}

	public void CopySettingsFrom(WaterTankWallItem other)
	{
		if (other != null)
		{
			VerticalDiameter = other.VerticalDiameter;
			VerticalSpacing = other.VerticalSpacing;
			HorizontalDiameter = other.HorizontalDiameter;
			HorizontalSpacing = other.HorizontalSpacing;
			HasTopHookInner = other.HasTopHookInner;
			TopHookLengthInner = other.TopHookLengthInner;
			FlipTopHookInner = other.FlipTopHookInner;
			HasTopHookOuter = other.HasTopHookOuter;
			TopHookLengthOuter = other.TopHookLengthOuter;
			FlipTopHookOuter = other.FlipTopHookOuter;
			HasBottomHookInner = other.HasBottomHookInner;
			BottomHookLengthInner = other.BottomHookLengthInner;
			FlipBottomHookInner = other.FlipBottomHookInner;
			HasBottomHookOuter = other.HasBottomHookOuter;
			BottomHookLengthOuter = other.BottomHookLengthOuter;
			FlipBottomHookOuter = other.FlipBottomHookOuter;
			HorizontalHookLength = other.HorizontalHookLength;
			HorizontalHookType = other.HorizontalHookType;
			TopOffset = other.TopOffset;
			BottomOffset = other.BottomOffset;
			FlipHorizontalLayer = other.FlipHorizontalLayer;
			HasHorizontalHook = other.HasHorizontalHook;
			HasCLink = other.HasCLink;
			CLinkDiameter = other.CLinkDiameter;
			CLinkVerticalSpacing = other.CLinkVerticalSpacing;
			CLinkHorizontalSpacing = other.CLinkHorizontalSpacing;
			FlipCLinkHook = other.FlipCLinkHook;
			CLinkHookType = other.CLinkHookType;
			CLinkStartRow = other.CLinkStartRow;
			CLinkSkipTopRow = other.CLinkSkipTopRow;
		}
	}

	protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		base.OnPropertyChanged(propertyName);
		if (propertyName == "VerticalDiameter" || propertyName == "VerticalSpacing")
		{
			OnPropertyChanged("VerticalInfo");
		}
		if (propertyName == "HorizontalDiameter" || propertyName == "HorizontalSpacing")
		{
			OnPropertyChanged("HorizontalInfo");
		}
		switch (propertyName)
		{
		case "HasCLink":
		case "CLinkDiameter":
		case "CLinkVerticalSpacing":
		case "CLinkHorizontalSpacing":
			OnPropertyChanged("CLinkInfo");
			break;
		}
		if (propertyName == "TopOffset" || propertyName == "BottomOffset")
		{
			OnPropertyChanged("VerticalOffsetInfo");
		}
		switch (propertyName)
		{
		case "HasTopAnchorage":
		case "HasFoundationDowel":
		case "HasHorizontalHook":
		case "TopHookLength":
		case "BottomHookLength":
		case "HorizontalHookLength":
			OnPropertyChanged("HookInfo");
			break;
		}
	}

	internal static bool W1CA3LwYiiyVeOVNtIgk()
	{
		return XjZFw4wYCXe7vO9bDGWk == null;
	}
}
