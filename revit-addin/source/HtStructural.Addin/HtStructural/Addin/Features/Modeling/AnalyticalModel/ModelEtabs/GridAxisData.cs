using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public class GridAxisData : ObservableObject
{
	private string _name;

	private double _spacing;

	private double _position;

	private static object rlVxQP6h8rwgFG9RNbkD;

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

	public double Spacing
	{
		get
		{
			return Math.Round(_spacing, 3);
		}
		set
		{
			_spacing = Math.Round(value, 3);
			OnPropertyChanged("Spacing");
		}
	}

	public double Position
	{
		get
		{
			return Math.Round(_position, 3);
		}
		set
		{
			_position = Math.Round(value, 3);
			OnPropertyChanged("Position");
		}
	}

	public bool IsXAxis { get; set; }

	internal static bool UO2RLZ6h5dwPNQT1jp5T()
	{
		return rlVxQP6h8rwgFG9RNbkD == null;
	}
}
