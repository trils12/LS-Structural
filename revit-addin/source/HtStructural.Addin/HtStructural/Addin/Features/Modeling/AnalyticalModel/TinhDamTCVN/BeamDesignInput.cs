using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class BeamDesignInput : INotifyPropertyChanged
{
	private double _width = 250.0;

	private double _height = 500.0;

	private double _cover = 45.0;

	private double _compressiveCover = 40.0;

	private ConcreteGrade _concreteGrade = ConcreteGrade.B25;

	private RebarGrade _longitudinalRebarGrade = RebarGrade.CB400V;

	private RebarGrade _stirrupRebarGrade;

	private double _momentM;

	private double _shearQ;

	private double _momentServiceS;

	private double _momentServiceL;

	private double _spanLength = 6000.0;

	private BeamBoundaryCondition _boundaryCondition;

	private BeamAnalysisMode _analysisMode;

	private double _crackLimitShort = 0.4;

	private double _crackLimitLong = 0.3;

	private bool _useAhLimit;

	private double _ahLimit = 0.4;

	private double _longitudinalBarDiameter;

	private double _asProvided;

	private double _stirrupDiameter = 8.0;

	private double _stirrupSpacing = 150.0;

	private int _stirrupLegs = 2;

	private string _location = "Mid";

	private static object TG88Y46SaTm4YnbtWKMI;

	public double Width
	{
		get
		{
			return _width;
		}
		set
		{
			_width = value;
			OnPropertyChanged("Width");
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

	public double CompressiveCover
	{
		get
		{
			return _compressiveCover;
		}
		set
		{
			_compressiveCover = value;
			OnPropertyChanged("CompressiveCover");
		}
	}

	public double Cover
	{
		get
		{
			return _cover;
		}
		set
		{
			_cover = value;
			OnPropertyChanged("Cover");
		}
	}

	public double Ho => Height - Cover;

	public ConcreteGrade ConcreteGrade
	{
		get
		{
			return _concreteGrade;
		}
		set
		{
			_concreteGrade = value;
			OnPropertyChanged("ConcreteGrade");
		}
	}

	public RebarGrade LongitudinalRebarGrade
	{
		get
		{
			return _longitudinalRebarGrade;
		}
		set
		{
			_longitudinalRebarGrade = value;
			OnPropertyChanged("LongitudinalRebarGrade");
		}
	}

	public RebarGrade StirrupRebarGrade
	{
		get
		{
			return _stirrupRebarGrade;
		}
		set
		{
			_stirrupRebarGrade = value;
			OnPropertyChanged("StirrupRebarGrade");
		}
	}

	public double MomentM
	{
		get
		{
			return _momentM;
		}
		set
		{
			_momentM = value;
			OnPropertyChanged("MomentM");
		}
	}

	public double ShearQ
	{
		get
		{
			return _shearQ;
		}
		set
		{
			_shearQ = value;
			OnPropertyChanged("ShearQ");
		}
	}

	public BeamAnalysisMode AnalysisMode
	{
		get
		{
			return _analysisMode;
		}
		set
		{
			_analysisMode = value;
			OnPropertyChanged("AnalysisMode");
		}
	}

	public double MomentServiceS
	{
		get
		{
			return _momentServiceS;
		}
		set
		{
			_momentServiceS = value;
			OnPropertyChanged("MomentServiceS");
		}
	}

	public double MomentServiceL
	{
		get
		{
			return _momentServiceL;
		}
		set
		{
			_momentServiceL = value;
			OnPropertyChanged("MomentServiceL");
		}
	}

	public double CrackLimitShort
	{
		get
		{
			return _crackLimitShort;
		}
		set
		{
			_crackLimitShort = value;
			OnPropertyChanged("CrackLimitShort");
		}
	}

	public double CrackLimitLong
	{
		get
		{
			return _crackLimitLong;
		}
		set
		{
			_crackLimitLong = value;
			OnPropertyChanged("CrackLimitLong");
		}
	}

	public bool UseAhLimit
	{
		get
		{
			return _useAhLimit;
		}
		set
		{
			_useAhLimit = value;
			OnPropertyChanged("UseAhLimit");
		}
	}

	public double AhLimit
	{
		get
		{
			return _ahLimit;
		}
		set
		{
			_ahLimit = value;
			OnPropertyChanged("AhLimit");
		}
	}

	public double SpanLength
	{
		get
		{
			return _spanLength;
		}
		set
		{
			_spanLength = value;
			OnPropertyChanged("SpanLength");
		}
	}

	public BeamBoundaryCondition BoundaryCondition
	{
		get
		{
			return _boundaryCondition;
		}
		set
		{
			_boundaryCondition = value;
			OnPropertyChanged("BoundaryCondition");
		}
	}

	public string Location
	{
		get
		{
			return _location;
		}
		set
		{
			_location = value;
			OnPropertyChanged("Location");
		}
	}

	public double LongitudinalBarDiameter
	{
		get
		{
			return _longitudinalBarDiameter;
		}
		set
		{
			_longitudinalBarDiameter = value;
			OnPropertyChanged("LongitudinalBarDiameter");
		}
	}

	public double AsProvided
	{
		get
		{
			return _asProvided;
		}
		set
		{
			_asProvided = value;
			OnPropertyChanged("AsProvided");
		}
	}

	public double StirrupDiameter
	{
		get
		{
			return _stirrupDiameter;
		}
		set
		{
			_stirrupDiameter = value;
			OnPropertyChanged("StirrupDiameter");
		}
	}

	public double StirrupSpacing
	{
		get
		{
			return _stirrupSpacing;
		}
		set
		{
			_stirrupSpacing = value;
			OnPropertyChanged("StirrupSpacing");
		}
	}

	public int StirrupLegs
	{
		get
		{
			return _stirrupLegs;
		}
		set
		{
			_stirrupLegs = value;
			OnPropertyChanged("StirrupLegs");
		}
	}

	public double SingleStirrupArea => Math.PI * StirrupDiameter * StirrupDiameter / 4.0;

	public double AswProvided => (double)StirrupLegs * SingleStirrupArea;

	public event PropertyChangedEventHandler PropertyChanged;

	public BeamDesignInput Clone()
	{
		return (BeamDesignInput)MemberwiseClone();
	}

	protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool iudO7k6SKfuc3oR1SkRW()
	{
		return TG88Y46SaTm4YnbtWKMI == null;
	}
}
