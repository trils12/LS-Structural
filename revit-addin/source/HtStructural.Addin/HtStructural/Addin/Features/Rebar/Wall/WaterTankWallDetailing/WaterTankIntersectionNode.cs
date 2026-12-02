using System.Text.Json.Serialization;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.WaterTankWallDetailing;

public class WaterTankIntersectionNode : ObservableObject
{
	private string _nodeId;

	private WaterTankCornerType _cornerType = WaterTankCornerType.VG1_CornerL;

	private double _chamferX = 200.0;

	private double _chamferY = 200.0;

	private string _rebarDiameter = "D12";

	private double _rebarSpacing = 200.0;

	private double _anchorL1 = 500.0;

	private double _anchorL3 = 500.0;

	private bool _isEnabled = true;

	private bool _hasCorner1 = true;

	private bool _hasCorner2 = true;

	private bool _hasCorner3 = true;

	private bool _hasCorner4 = true;

	internal static object pnyHHkwYVbUubF5Wb7Ph;

	public string NodeId
	{
		get
		{
			return _nodeId;
		}
		set
		{
			_nodeId = value;
			OnPropertyChanged("NodeId");
		}
	}

	public WaterTankCornerType CornerType
	{
		get
		{
			return _cornerType;
		}
		set
		{
			_cornerType = value;
			OnPropertyChanged("CornerType");
		}
	}

	[JsonIgnore]
	public XYZ IntersectionPoint { get; set; }

	[JsonIgnore]
	public WaterTankWallItem Wall1 { get; set; }

	[JsonIgnore]
	public WaterTankWallItem Wall2 { get; set; }

	public double ChamferX
	{
		get
		{
			return _chamferX;
		}
		set
		{
			_chamferX = value;
			OnPropertyChanged("ChamferX");
		}
	}

	public double ChamferY
	{
		get
		{
			return _chamferY;
		}
		set
		{
			_chamferY = value;
			OnPropertyChanged("ChamferY");
		}
	}

	public string RebarDiameter
	{
		get
		{
			return _rebarDiameter;
		}
		set
		{
			_rebarDiameter = value;
			OnPropertyChanged("RebarDiameter");
		}
	}

	public double RebarSpacing
	{
		get
		{
			return _rebarSpacing;
		}
		set
		{
			_rebarSpacing = value;
			OnPropertyChanged("RebarSpacing");
		}
	}

	public double AnchorL1
	{
		get
		{
			return _anchorL1;
		}
		set
		{
			_anchorL1 = value;
			OnPropertyChanged("AnchorL1");
		}
	}

	public double AnchorL3
	{
		get
		{
			return _anchorL3;
		}
		set
		{
			_anchorL3 = value;
			OnPropertyChanged("AnchorL3");
		}
	}

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			_isEnabled = value;
			OnPropertyChanged("IsEnabled");
		}
	}

	public bool HasCorner1
	{
		get
		{
			return _hasCorner1;
		}
		set
		{
			_hasCorner1 = value;
			OnPropertyChanged("HasCorner1");
		}
	}

	public bool HasCorner2
	{
		get
		{
			return _hasCorner2;
		}
		set
		{
			_hasCorner2 = value;
			OnPropertyChanged("HasCorner2");
		}
	}

	public bool HasCorner3
	{
		get
		{
			return _hasCorner3;
		}
		set
		{
			_hasCorner3 = value;
			OnPropertyChanged("HasCorner3");
		}
	}

	public bool HasCorner4
	{
		get
		{
			return _hasCorner4;
		}
		set
		{
			_hasCorner4 = value;
			OnPropertyChanged("HasCorner4");
		}
	}

	internal static bool PDqXTNwYnijvHuIDUgNs()
	{
		return pnyHHkwYVbUubF5Wb7Ph == null;
	}
}
