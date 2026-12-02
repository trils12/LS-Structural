using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Models;

public class BasementWallItem : ObservableObject
{
	private string _mark = "BW1";

	private string _configName;

	private double _thickness = 200.0;

	private double _height = 3000.0;

	private double _length = 5000.0;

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

	private bool _hasHorizontalHook = true;

	private bool _hasCLink = true;

	private string _clinkDiameter = "D8";

	private double _clinkVerticalSpacing = 400.0;

	private double _clinkHorizontalSpacing = 400.0;

	private bool _flipCLinkHook;

	private string _clinkHookType = "Stirrup/Tie - 135 deg.";

	private int _clinkStartRow = 2;

	private bool _clinkSkipTopRow = true;

	private string _horizontalHookType = "Standard - 90 deg.";

	private static object B5Erw5hdqBGkhRgSYK3K;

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

	public ObservableCollection<ColumnIntersection> IntersectingColumns { get; set; } = new ObservableCollection<ColumnIntersection>();

	public string ColumnSummary
	{
		get
		{
			if (!IntersectingColumns.Any())
			{
				return "None";
			}
			return string.Join(", ", IntersectingColumns.Select((ColumnIntersection c) => c.ColumnWidth.ToString("F0")));
		}
	}

	[JsonIgnore]
	public WallElevationGeometry ElevationGeometry { get; set; }

	public bool IsProfileEdited
	{
		get
		{
			if (ElevationGeometry != null)
			{
				return ElevationGeometry.IsProfileEdited;
			}
			return false;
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

	public bool FlipVerticalHook
	{
		get
		{
			return _flipTopHookInner;
		}
		set
		{
			_flipTopHookInner = value;
			_flipTopHookOuter = value;
			_flipBottomHookInner = value;
			_flipBottomHookOuter = value;
			OnPropertyChanged("FlipVerticalHook");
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

	public string VerticalInfo
	{
		get
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler.AppendLiteral("Ø");
			string verticalDiameter = VerticalDiameter;
			object obj;
			if (verticalDiameter != null)
			{
				obj = verticalDiameter.Replace("D", "");
				if (obj != null)
				{
					goto IL_003f;
				}
			}
			else
			{
				obj = null;
			}
			obj = "?";
			goto IL_003f;
			IL_003f:
			defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
			defaultInterpolatedStringHandler.AppendLiteral("a");
			defaultInterpolatedStringHandler.AppendFormatted(VerticalSpacing);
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
			if (horizontalDiameter != null)
			{
				obj = horizontalDiameter.Replace("D", "");
				if (obj != null)
				{
					goto IL_0041;
				}
			}
			else
			{
				obj = null;
			}
			obj = "?";
			goto IL_0041;
			IL_0041:
			defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
			defaultInterpolatedStringHandler.AppendLiteral("a");
			defaultInterpolatedStringHandler.AppendFormatted(HorizontalSpacing);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	public string CLinkInfo
	{
		get
		{
			if (!HasCLink)
			{
				return "-";
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler.AppendLiteral("Ø");
			string cLinkDiameter = CLinkDiameter;
			object obj;
			if (cLinkDiameter != null)
			{
				obj = cLinkDiameter.Replace("D", "");
				if (obj != null)
				{
					goto IL_004e;
				}
			}
			else
			{
				obj = null;
			}
			obj = "?";
			goto IL_004e;
			IL_004e:
			defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
			defaultInterpolatedStringHandler.AppendLiteral("a");
			defaultInterpolatedStringHandler.AppendFormatted(CLinkVerticalSpacing);
			defaultInterpolatedStringHandler.AppendLiteral("x");
			defaultInterpolatedStringHandler.AppendFormatted(CLinkHorizontalSpacing);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	public string VerticalOffsetInfo => $"{TopOffset} / {BottomOffset}";

	public string HookInfo
	{
		get
		{
			string value = ((!HasTopAnchorage || TopHookLength <= 0.0) ? "0" : $"{TopHookLength}");
			string value2 = ((!HasFoundationDowel || BottomHookLength <= 0.0) ? "0" : $"{BottomHookLength}");
			string value3 = ((!HasHorizontalHook) ? "0" : "Hook");
			return $"V:{value}/{value2} | H:{value3}";
		}
	}

	public void CopySettingsFrom(BasementWallDetailModel model)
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

	internal static bool vINZKbhdgqHLxrs8c5of()
	{
		return B5Erw5hdqBGkhRgSYK3K == null;
	}
}
