using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.BoredPile;

public sealed class BoredPileMainBarLayer : ObservableObject
{
	private string _id = Guid.NewGuid().ToString("N");

	private string _name = "Lớp thép";

	private BoredPileLayerKind _kind;

	private int _quantity = 9;

	private double _diameterMm = 16.0;

	private double _startMm;

	private double _endMm = 10000.0;

	private double _angleOffsetDeg;

	private string _arrangement = "Chia đều";

	private static object Rpe1V1wdioJcrj92T686;

	public string Id
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value ?? "";
			OnPropertyChanged("Id");
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value ?? "";
			OnPropertyChanged("Name");
		}
	}

	public BoredPileLayerKind Kind
	{
		get
		{
			return _kind;
		}
		set
		{
			_kind = value;
			OnPropertyChanged("Kind");
			OnPropertyChanged("IsBase");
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
			_quantity = Math.Max(1, value);
			OnPropertyChanged("Quantity");
			OnPropertyChanged("Display");
		}
	}

	public double DiameterMm
	{
		get
		{
			return _diameterMm;
		}
		set
		{
			_diameterMm = Math.Max(6.0, value);
			OnPropertyChanged("DiameterMm");
			OnPropertyChanged("Display");
		}
	}

	public double StartMm
	{
		get
		{
			return _startMm;
		}
		set
		{
			_startMm = Math.Max(0.0, value);
			OnPropertyChanged("StartMm");
		}
	}

	public double EndMm
	{
		get
		{
			return _endMm;
		}
		set
		{
			_endMm = Math.Max(0.0, value);
			OnPropertyChanged("EndMm");
		}
	}

	public double AngleOffsetDeg
	{
		get
		{
			return _angleOffsetDeg;
		}
		set
		{
			_angleOffsetDeg = value;
			OnPropertyChanged("AngleOffsetDeg");
		}
	}

	public string Arrangement
	{
		get
		{
			return _arrangement;
		}
		set
		{
			_arrangement = value ?? "";
			OnPropertyChanged("Arrangement");
		}
	}

	public bool IsBase => Kind == BoredPileLayerKind.Base;

	public string Display => $"{Quantity}Ø{DiameterMm:0}";

	internal static bool PgeRcfwdewBNPCwCQ5bw()
	{
		return Rpe1V1wdioJcrj92T686 == null;
	}
}
