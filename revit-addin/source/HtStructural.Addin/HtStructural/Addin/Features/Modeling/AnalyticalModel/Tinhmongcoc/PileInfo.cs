using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public class PileInfo : MongCocBindableBase
{
	private PileType _type = PileType.CocNhoi;

	private PileShape _shape;

	private double _diameter = 1000.0;

	private double _length = 15.0;

	private double _topElevation = 15.0;

	private double _assumedSettlement = 2.0;

	private double _etaFactor = 1.0;

	private string _concreteGrade = "B30";

	private string _rebarGrade = "CB400-V";

	private int _rebarCount = 4;

	private double _rebarDiameter = 16.0;

	internal static object T9jWHQ6Uew7jttuWqo86;

	public PileType Type
	{
		get
		{
			return _type;
		}
		set
		{
			LWC9A8iJWmY(ref _type, value, "Type");
		}
	}

	public PileShape Shape
	{
		get
		{
			return _shape;
		}
		set
		{
			LWC9A8iJWmY(ref _shape, value, "Shape");
		}
	}

	public double Diameter
	{
		get
		{
			return _diameter;
		}
		set
		{
			LWC9A8iJWmY(ref _diameter, value, "Diameter");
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
			if (LWC9A8iJWmY(ref _length, value, "Length"))
			{
				OnPropertyChanged("TipElevation");
			}
		}
	}

	public double TopElevation
	{
		get
		{
			return _topElevation;
		}
		set
		{
			if (LWC9A8iJWmY(ref _topElevation, value, "TopElevation"))
			{
				OnPropertyChanged("TipElevation");
			}
		}
	}

	public double AssumedSettlement
	{
		get
		{
			return _assumedSettlement;
		}
		set
		{
			LWC9A8iJWmY(ref _assumedSettlement, value, "AssumedSettlement");
		}
	}

	public double TipElevation
	{
		get
		{
			return _topElevation + _length;
		}
		set
		{
			double num = value - _topElevation;
			if (num > 0.0)
			{
				Length = num;
			}
		}
	}

	public double EtaFactor
	{
		get
		{
			return _etaFactor;
		}
		set
		{
			LWC9A8iJWmY(ref _etaFactor, value, "EtaFactor");
		}
	}

	public string ConcreteGrade
	{
		get
		{
			return _concreteGrade;
		}
		set
		{
			LWC9A8iJWmY(ref _concreteGrade, value, "ConcreteGrade");
		}
	}

	public string RebarGrade
	{
		get
		{
			return _rebarGrade;
		}
		set
		{
			LWC9A8iJWmY(ref _rebarGrade, value, "RebarGrade");
		}
	}

	public int RebarCount
	{
		get
		{
			return _rebarCount;
		}
		set
		{
			LWC9A8iJWmY(ref _rebarCount, value, "RebarCount");
		}
	}

	public double RebarDiameter
	{
		get
		{
			return _rebarDiameter;
		}
		set
		{
			LWC9A8iJWmY(ref _rebarDiameter, value, "RebarDiameter");
		}
	}

	public double Area
	{
		get
		{
			if (Shape == PileShape.Vuong)
			{
				return Diameter / 1000.0 * (Diameter / 1000.0);
			}
			return Math.PI * Math.Pow(Diameter / 2000.0, 2.0);
		}
	}

	public double Perimeter
	{
		get
		{
			if (Shape == PileShape.Vuong)
			{
				return 4.0 * (Diameter / 1000.0);
			}
			return Math.PI * (Diameter / 1000.0);
		}
	}

	public double RebarArea => (double)RebarCount * Math.PI * Math.Pow(RebarDiameter / 2000.0, 2.0);

	internal static bool LQK3VC6UlPS4JtAnOSIo()
	{
		return T9jWHQ6Uew7jttuWqo86 == null;
	}
}
