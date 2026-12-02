using System.Text.Json.Serialization;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.WaterTankWallDetailing;

public class WaterTankColumnIntersection : ObservableObject
{
	private double _positionAlongWall;

	private double _columnWidth;

	internal static object vKaSENwFFJUtoeCm6EY4;

	[JsonIgnore]
	public Element ColumnElement { get; set; }

	public double PositionAlongWall
	{
		get
		{
			return _positionAlongWall;
		}
		set
		{
			_positionAlongWall = value;
			OnPropertyChanged("PositionAlongWall");
		}
	}

	public double ColumnWidth
	{
		get
		{
			return _columnWidth;
		}
		set
		{
			_columnWidth = value;
			OnPropertyChanged("ColumnWidth");
		}
	}

	public double ExclusionStart => PositionAlongWall - ColumnWidth / 2.0;

	public double ExclusionEnd => PositionAlongWall + ColumnWidth / 2.0;

	internal static bool xgc4SdwFYsnjEqm2jpSW()
	{
		return vKaSENwFFJUtoeCm6EY4 == null;
	}
}
