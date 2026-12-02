using System.Text.Json.Serialization;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.WaterTankWallDetailing;

public class WaterTankSlabIntersection : ObservableObject
{
	private double _slabThickness = 350.0;

	private double _chamferWidth = 300.0;

	private double _chamferHeight = 300.0;

	private bool _isDoubleSideHaunch;

	private string _rebarDiameter = "D12";

	private double _rebarSpacing = 200.0;

	private double _anchorL1 = 500.0;

	private double _anchorL3 = 500.0;

	private static object eppco2wYHWX7i2NDiNw3;

	[JsonIgnore]
	public Element SlabElement { get; set; }

	public double SlabThickness
	{
		get
		{
			return _slabThickness;
		}
		set
		{
			_slabThickness = value;
			OnPropertyChanged("SlabThickness");
		}
	}

	public double ChamferWidth
	{
		get
		{
			return _chamferWidth;
		}
		set
		{
			_chamferWidth = value;
			OnPropertyChanged("ChamferWidth");
		}
	}

	public double ChamferHeight
	{
		get
		{
			return _chamferHeight;
		}
		set
		{
			_chamferHeight = value;
			OnPropertyChanged("ChamferHeight");
		}
	}

	public bool IsDoubleSideHaunch
	{
		get
		{
			return _isDoubleSideHaunch;
		}
		set
		{
			_isDoubleSideHaunch = value;
			OnPropertyChanged("IsDoubleSideHaunch");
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

	internal static bool HCwLaDwYUl52a2lHnx1E()
	{
		return eppco2wYHWX7i2NDiNw3 == null;
	}
}
