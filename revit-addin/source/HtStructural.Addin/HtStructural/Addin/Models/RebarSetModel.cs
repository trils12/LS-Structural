using System;
using System.Text.Json.Serialization;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Models;

public class RebarSetModel : ObservableObject
{
	private string _name;

	private BeamRebarType _type;

	private int _quantity = 2;

	private string _diameter = "D16";

	private int _layerIndex = 1;

	private LayerBarDistributionMode _layerDistributionMode;

	private string _customColumnIndices = "";

	private int _expansionMode;

	private int _startSupportIndex;

	private int _endSupportIndex;

	private RebarPlacementMode _placementMode;

	private bool _isAutoAnchor = true;

	private double _anchorLeft;

	private double _anchorRight;

	private double _anchorXLeft;

	private double _anchorXRight;

	private string _sectionIndex = "0,1,2";

	private StirrupDistributionType _stirrupDist = StirrupDistributionType.Files3Zone;

	private StirrupShapeType _shapeType;

	[JsonIgnore]
	private RebarShape _selectedShape;

	private string _selectedShapeName;

	[JsonIgnore]
	private RebarHookType _selectedHookStart;

	private string _selectedHookStartName;

	[JsonIgnore]
	private RebarHookType _selectedHookEnd;

	private string _selectedHookEndName;

	private double _spacingCenter = 200.0;

	private double _spacingSupport = 100.0;

	private double _stirrupWidthOffset;

	private RebarSplitSide _splitSide;

	internal static object aH6x7Khk6IlHebA3ihDx;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			OnPropertyChanged("Name");
		}
	}

	public BeamRebarType Type
	{
		get
		{
			return _type;
		}
		set
		{
			if (_type == value)
			{
				return;
			}
			_type = value;
			if (_type != BeamRebarType.BottomAdd)
			{
				if (_type == BeamRebarType.TopAdd)
				{
					_placementMode = RebarPlacementMode.BySupport;
				}
			}
			else
			{
				_placementMode = RebarPlacementMode.BySpan;
			}
			OnPropertyChanged("Type");
			OnPropertyChanged("PlacementMode");
			OnPropertyChanged("IsPlacementBySupport");
			OnPropertyChanged("IsPlacementBySpan");
			UpdateName();
		}
	}

	public int Quantity
	{
		get
		{
			return _quantity;
		}
		set
		{
			if (_quantity != value)
			{
				_quantity = value;
				OnPropertyChanged("Quantity");
				UpdateName();
			}
		}
	}

	public string Diameter
	{
		get
		{
			return _diameter;
		}
		set
		{
			if (!(_diameter == value))
			{
				_diameter = value;
				OnPropertyChanged("Diameter");
				UpdateName();
			}
		}
	}

	public int LayerIndex
	{
		get
		{
			return _layerIndex;
		}
		set
		{
			if (_layerIndex != value)
			{
				_layerIndex = value;
				OnPropertyChanged("IsSubLayer");
				OnPropertyChanged("LayerIndex");
			}
		}
	}

	public LayerBarDistributionMode LayerDistributionMode
	{
		get
		{
			return _layerDistributionMode;
		}
		set
		{
			if (_layerDistributionMode != value)
			{
				_layerDistributionMode = value;
				OnPropertyChanged("LayerDistributionMode");
				OnPropertyChanged("LayerDistributionBadgeText");
				OnPropertyChanged("LayerDistributionToolTip");
			}
		}
	}

	public string CustomColumnIndices
	{
		get
		{
			return _customColumnIndices;
		}
		set
		{
			if (!(_customColumnIndices == value))
			{
				_customColumnIndices = value ?? "";
				OnPropertyChanged("CustomColumnIndices");
				OnPropertyChanged("LayerDistributionToolTip");
			}
		}
	}

	[JsonIgnore]
	public bool IsSubLayer => _layerIndex >= 2;

	[JsonIgnore]
	public string LayerDistributionBadgeText
	{
		get
		{
			if (_layerDistributionMode == LayerBarDistributionMode.EvenColumns)
			{
				return "Đều";
			}
			if (_layerDistributionMode != LayerBarDistributionMode.CustomPick)
			{
				return "2 Bên";
			}
			return "Pick";
		}
	}

	[JsonIgnore]
	public string LayerDistributionToolTip => "Kiểu rải thanh theo cột L1: " + LayerBarDistributionHelper.EHUnDu51s2o(_layerDistributionMode) + ((!string.IsNullOrWhiteSpace(_customColumnIndices)) ? (" (Cột: " + _customColumnIndices + ")") : "") + " — Bấm để đổi (2 Bên → Chia Đều → Chọn trên MCN)";

	public int ExpansionMode
	{
		get
		{
			return _expansionMode;
		}
		set
		{
			if (_expansionMode != value)
			{
				_expansionMode = value;
				OnPropertyChanged("ExpansionMode");
			}
		}
	}

	public int StartSupportIndex
	{
		get
		{
			return _startSupportIndex;
		}
		set
		{
			if (value >= 0 && _startSupportIndex != value)
			{
				_startSupportIndex = value;
				OnPropertyChanged("StartSupportIndex");
				UpdateName();
			}
		}
	}

	public int EndSupportIndex
	{
		get
		{
			return _endSupportIndex;
		}
		set
		{
			if (value >= 0 && _endSupportIndex != value)
			{
				_endSupportIndex = value;
				OnPropertyChanged("EndSupportIndex");
				OnPropertyChanged("EndSpanIndex");
				UpdateName();
			}
		}
	}

	[JsonIgnore]
	public int EndSpanIndex
	{
		get
		{
			return Math.Max(0, _endSupportIndex - 1);
		}
		set
		{
			if (value >= 0 && PlacementMode == RebarPlacementMode.BySpan)
			{
				EndSupportIndex = value + 1;
				OnPropertyChanged("EndSpanIndex");
			}
		}
	}

	public RebarPlacementMode PlacementMode
	{
		get
		{
			return _placementMode;
		}
		set
		{
			if (_placementMode != value)
			{
				_placementMode = value;
				OnPropertyChanged("PlacementMode");
				OnPropertyChanged("IsPlacementBySupport");
				OnPropertyChanged("IsPlacementBySpan");
				UpdateName();
			}
		}
	}

	[JsonIgnore]
	public bool IsPlacementBySupport
	{
		get
		{
			return _placementMode == RebarPlacementMode.BySupport;
		}
		set
		{
			if (value)
			{
				PlacementMode = RebarPlacementMode.BySupport;
			}
		}
	}

	[JsonIgnore]
	public bool IsPlacementBySpan
	{
		get
		{
			return _placementMode == RebarPlacementMode.BySpan;
		}
		set
		{
			if (value)
			{
				PlacementMode = RebarPlacementMode.BySpan;
			}
		}
	}

	public bool IsAutoAnchor
	{
		get
		{
			return _isAutoAnchor;
		}
		set
		{
			_isAutoAnchor = value;
			OnPropertyChanged("IsAutoAnchor");
		}
	}

	public double AnchorLeft
	{
		get
		{
			return _anchorLeft;
		}
		set
		{
			_anchorLeft = value;
			OnPropertyChanged("AnchorLeft");
		}
	}

	public double AnchorRight
	{
		get
		{
			return _anchorRight;
		}
		set
		{
			_anchorRight = value;
			OnPropertyChanged("AnchorRight");
		}
	}

	public double AnchorXLeft
	{
		get
		{
			return _anchorXLeft;
		}
		set
		{
			_anchorXLeft = value;
			OnPropertyChanged("AnchorXLeft");
		}
	}

	public double AnchorXRight
	{
		get
		{
			return _anchorXRight;
		}
		set
		{
			_anchorXRight = value;
			OnPropertyChanged("AnchorXRight");
		}
	}

	public string SectionIndex
	{
		get
		{
			return _sectionIndex;
		}
		set
		{
			_sectionIndex = value;
			OnPropertyChanged("SectionIndex");
		}
	}

	public StirrupDistributionType StirrupDist
	{
		get
		{
			return _stirrupDist;
		}
		set
		{
			_stirrupDist = value;
			OnPropertyChanged("StirrupDist");
			UpdateName();
		}
	}

	public StirrupShapeType ShapeType
	{
		get
		{
			return _shapeType;
		}
		set
		{
			_shapeType = value;
			OnPropertyChanged("ShapeType");
		}
	}

	[JsonIgnore]
	public RebarShape SelectedShape
	{
		get
		{
			return _selectedShape;
		}
		set
		{
			_selectedShape = value;
			if (value != null)
			{
				_selectedShapeName = value.Name;
			}
			OnPropertyChanged("SelectedShape");
			OnPropertyChanged("SelectedShapeName");
		}
	}

	public string SelectedShapeName
	{
		get
		{
			if (_selectedShape != null)
			{
				return _selectedShape.Name;
			}
			return _selectedShapeName;
		}
		set
		{
			_selectedShapeName = value;
			OnPropertyChanged("SelectedShapeName");
		}
	}

	[JsonIgnore]
	public RebarHookType SelectedHookStart
	{
		get
		{
			return _selectedHookStart;
		}
		set
		{
			_selectedHookStart = value;
			if (value != null)
			{
				_selectedHookStartName = value.Name;
			}
			OnPropertyChanged("SelectedHook");
			OnPropertyChanged("SelectedHookStart");
			OnPropertyChanged("SelectedHookStartName");
		}
	}

	public string SelectedHookStartName
	{
		get
		{
			if (_selectedHookStart != null)
			{
				return _selectedHookStart.Name;
			}
			return _selectedHookStartName;
		}
		set
		{
			_selectedHookStartName = value;
			OnPropertyChanged("SelectedHookStartName");
		}
	}

	[JsonIgnore]
	public RebarHookType SelectedHookEnd
	{
		get
		{
			return _selectedHookEnd;
		}
		set
		{
			_selectedHookEnd = value;
			if (value != null)
			{
				_selectedHookEndName = value.Name;
			}
			OnPropertyChanged("SelectedHookEnd");
			OnPropertyChanged("SelectedHookEndName");
		}
	}

	public string SelectedHookEndName
	{
		get
		{
			if (_selectedHookEnd != null)
			{
				return _selectedHookEnd.Name;
			}
			return _selectedHookEndName;
		}
		set
		{
			_selectedHookEndName = value;
			OnPropertyChanged("SelectedHookEndName");
		}
	}

	[JsonIgnore]
	public RebarHookType SelectedHook
	{
		get
		{
			return _selectedHookStart;
		}
		set
		{
			_selectedHookStart = value;
			_selectedHookEnd = value;
			if (value != null)
			{
				_selectedHookStartName = value.Name;
				_selectedHookEndName = value.Name;
			}
			OnPropertyChanged("SelectedHook");
			OnPropertyChanged("SelectedHookStart");
			OnPropertyChanged("SelectedHookEnd");
			OnPropertyChanged("SelectedHookStartName");
			OnPropertyChanged("SelectedHookEndName");
		}
	}

	public double SpacingCenter
	{
		get
		{
			return _spacingCenter;
		}
		set
		{
			_spacingCenter = value;
			OnPropertyChanged("SpacingCenter");
			UpdateName();
		}
	}

	public double SpacingSupport
	{
		get
		{
			return _spacingSupport;
		}
		set
		{
			_spacingSupport = value;
			OnPropertyChanged("SpacingSupport");
			UpdateName();
		}
	}

	public double StirrupWidthOffset
	{
		get
		{
			return _stirrupWidthOffset;
		}
		set
		{
			_stirrupWidthOffset = value;
			OnPropertyChanged("StirrupWidthOffset");
		}
	}

	public RebarSplitSide SplitSide
	{
		get
		{
			return _splitSide;
		}
		set
		{
			_splitSide = value;
			OnPropertyChanged("SplitSide");
			UpdateName();
		}
	}

	public bool IsSelected { get; set; }

	public void NotifyLayerDistributionChanged()
	{
		OnPropertyChanged("IsSubLayer");
		OnPropertyChanged("LayerDistributionMode");
		OnPropertyChanged("CustomColumnIndices");
		OnPropertyChanged("LayerDistributionBadgeText");
		OnPropertyChanged("LayerDistributionToolTip");
	}

	public void NotifyStirrupUpdate()
	{
		OnPropertyChanged("StirrupDist");
		OnPropertyChanged("ShapeType");
		OnPropertyChanged("SpacingCenter");
		OnPropertyChanged("SpacingSupport");
	}

	public RebarSetModel()
	{
		UpdateName();
	}

	public void UpdateName()
	{
		string value = "Rebar";
		string text = Type.ToString();
		if (text.Contains("Top"))
		{
			value = "T";
		}
		else if (!text.Contains("Bottom"))
		{
			if (text.Contains("Stirrup"))
			{
				value = "S";
			}
		}
		else
		{
			value = "B";
		}
		string value2 = $"{value}{LayerIndex}";
		string text2 = "";
		if (Type == BeamRebarType.BottomAdd || Type == BeamRebarType.TopAdd)
		{
			if (PlacementMode != RebarPlacementMode.BySpan)
			{
				text2 = ((StartSupportIndex == EndSupportIndex) ? $"Gối {StartSupportIndex + 1}" : $"Gối {StartSupportIndex + 1}-{EndSupportIndex + 1}");
			}
			else
			{
				int num = StartSupportIndex + 1;
				int num2 = EndSpanIndex + 1;
				text2 = ((num == num2) ? $"Span {num}" : $"Span {num}-{num2}");
			}
		}
		else if (StartSupportIndex != EndSupportIndex)
		{
			int num3 = StartSupportIndex + 1;
			int endSupportIndex = EndSupportIndex;
			text2 = ((num3 == endSupportIndex) ? $"Span {num3}" : $"Span {num3}-{endSupportIndex}");
		}
		else
		{
			text2 = $"Gối {StartSupportIndex + 1}";
		}
		if (SplitSide != RebarSplitSide.Left)
		{
			if (SplitSide == RebarSplitSide.Right)
			{
				text2 += " (Right)";
			}
		}
		else
		{
			text2 += " (Left)";
		}
		if (Type != BeamRebarType.Stirrup)
		{
			string text3 = Diameter ?? "";
			if (text3.StartsWith("D") || text3.StartsWith("T") || text3.StartsWith("F") || text3.StartsWith("d") || text3.StartsWith("ø") || text3.StartsWith("Ø"))
			{
				Name = $"{value2}: {Quantity}{text3} ({text2})";
			}
			else
			{
				Name = $"{value2}: {Quantity}D{text3} ({text2})";
			}
		}
		else
		{
			string text4 = "";
			text4 = ((StirrupDist == StirrupDistributionType.Uniform) ? $"a{SpacingSupport}" : $"a{SpacingSupport}/{SpacingCenter}");
			Name = $"Stirrup: {Diameter}{text4} ({text2})";
		}
	}

	internal static bool G074IwhkrxX0ywRJCxnR()
	{
		return aH6x7Khk6IlHebA3ihDx == null;
	}
}
