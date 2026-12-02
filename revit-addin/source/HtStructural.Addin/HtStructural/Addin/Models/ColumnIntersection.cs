using System.Text.Json.Serialization;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Models;

public class ColumnIntersection : ObservableObject
{
	private double _positionAlongWall;

	private double _columnWidth;

	internal static object w8Qac4hd1ANgRNuVnQ93;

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

	internal static bool U5HOUkhd7ZVgMhJ2FdVM()
	{
		return w8Qac4hd1ANgRNuVnQ93 == null;
	}
}
