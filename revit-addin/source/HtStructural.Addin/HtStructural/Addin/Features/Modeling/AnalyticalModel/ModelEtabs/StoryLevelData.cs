using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public class StoryLevelData : ObservableObject
{
	private string _name;

	private double _height;

	private double _elevation;

	private int _index;

	internal static object CIn5mi6h1om50YvV7Y17;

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

	public double Height
	{
		get
		{
			return Math.Round(_height, 3);
		}
		set
		{
			_height = Math.Round(value, 3);
			OnPropertyChanged("Height");
		}
	}

	public double Elevation
	{
		get
		{
			return Math.Round(_elevation, 3);
		}
		set
		{
			_elevation = Math.Round(value, 3);
			OnPropertyChanged("Elevation");
		}
	}

	public int Index
	{
		get
		{
			return _index;
		}
		set
		{
			_index = value;
			OnPropertyChanged("Index");
		}
	}

	internal static bool RcYCqC6h7bkM6NQyCsuw()
	{
		return CIn5mi6h1om50YvV7Y17 == null;
	}
}
