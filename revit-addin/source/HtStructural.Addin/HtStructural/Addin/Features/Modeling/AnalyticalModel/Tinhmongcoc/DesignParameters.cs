using System.Collections.ObjectModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public class DesignParameters : MongCocBindableBase
{
	private ImportanceClass _impClass = ImportanceClass.C2;

	private double _gammaK = 1.4;

	private double _gammaCq = 1.0;

	private double _gammaCf = 1.0;

	private double _gammaConcrete = 25.0;

	private double _gammaSoil = 18.0;

	private double _depthFoundation = 1.5;

	private double _pileCapHeight = 0.8;

	private string _capConcreteGrade = "B25";

	private string _capRebarGrade = "CB400-V";

	private double _momentFactor = 1.2;

	private CapacityCalculationMethod _calcMethod;

	private double _spacingA = 1050.0;

	private double _edgeMarginC = 200.0;

	private double _gammaTb = 22.0;

	internal static object HNorkZ6Ujry5LsRtCI89;

	public ImportanceClass ImpClass
	{
		get
		{
			return _impClass;
		}
		set
		{
			LWC9A8iJWmY(ref _impClass, value, "ImpClass");
		}
	}

	public double GammaN
	{
		get
		{
			if (ImpClass == ImportanceClass.C3)
			{
				return 1.15;
			}
			if (ImpClass == ImportanceClass.C2)
			{
				return 1.0;
			}
			return 0.87;
		}
	}

	public double GammaK
	{
		get
		{
			return _gammaK;
		}
		set
		{
			LWC9A8iJWmY(ref _gammaK, value, "GammaK");
		}
	}

	public double GammaCq
	{
		get
		{
			return _gammaCq;
		}
		set
		{
			LWC9A8iJWmY(ref _gammaCq, value, "GammaCq");
		}
	}

	public double GammaCf
	{
		get
		{
			return _gammaCf;
		}
		set
		{
			LWC9A8iJWmY(ref _gammaCf, value, "GammaCf");
		}
	}

	public double GammaConcrete
	{
		get
		{
			return _gammaConcrete;
		}
		set
		{
			LWC9A8iJWmY(ref _gammaConcrete, value, "GammaConcrete");
		}
	}

	public double GammaSoil
	{
		get
		{
			return _gammaSoil;
		}
		set
		{
			LWC9A8iJWmY(ref _gammaSoil, value, "GammaSoil");
		}
	}

	public double DepthFoundation
	{
		get
		{
			return _depthFoundation;
		}
		set
		{
			LWC9A8iJWmY(ref _depthFoundation, value, "DepthFoundation");
		}
	}

	public double PileCapHeight
	{
		get
		{
			return _pileCapHeight;
		}
		set
		{
			LWC9A8iJWmY(ref _pileCapHeight, value, "PileCapHeight");
		}
	}

	public string CapConcreteGrade
	{
		get
		{
			return _capConcreteGrade;
		}
		set
		{
			LWC9A8iJWmY(ref _capConcreteGrade, value, "CapConcreteGrade");
		}
	}

	public string CapRebarGrade
	{
		get
		{
			return _capRebarGrade;
		}
		set
		{
			LWC9A8iJWmY(ref _capRebarGrade, value, "CapRebarGrade");
		}
	}

	public double MomentFactor
	{
		get
		{
			return _momentFactor;
		}
		set
		{
			LWC9A8iJWmY(ref _momentFactor, value, "MomentFactor");
		}
	}

	public CapacityCalculationMethod CalcMethod
	{
		get
		{
			return _calcMethod;
		}
		set
		{
			LWC9A8iJWmY(ref _calcMethod, value, "CalcMethod");
		}
	}

	public double SpacingA
	{
		get
		{
			return _spacingA;
		}
		set
		{
			LWC9A8iJWmY(ref _spacingA, value, "SpacingA");
		}
	}

	public double EdgeMarginC
	{
		get
		{
			return _edgeMarginC;
		}
		set
		{
			LWC9A8iJWmY(ref _edgeMarginC, value, "EdgeMarginC");
		}
	}

	public double GammaTb
	{
		get
		{
			return _gammaTb;
		}
		set
		{
			LWC9A8iJWmY(ref _gammaTb, value, "GammaTb");
		}
	}

	public ObservableCollection<FilterItem> AllowedRebarDiameters { get; set; } = new ObservableCollection<FilterItem>
	{
		new FilterItem
		{
			Name = "D10",
			IsChecked = false
		},
		new FilterItem
		{
			Name = "D12",
			IsChecked = false
		},
		new FilterItem
		{
			Name = "D14",
			IsChecked = true
		},
		new FilterItem
		{
			Name = "D16",
			IsChecked = true
		},
		new FilterItem
		{
			Name = "D18",
			IsChecked = true
		},
		new FilterItem
		{
			Name = "D20",
			IsChecked = true
		},
		new FilterItem
		{
			Name = "D22",
			IsChecked = true
		},
		new FilterItem
		{
			Name = "D25",
			IsChecked = true
		},
		new FilterItem
		{
			Name = "D28",
			IsChecked = true
		},
		new FilterItem
		{
			Name = "D32",
			IsChecked = true
		}
	};

	internal static bool DVrbcD6UNbX1B0O0g1Qc()
	{
		return HNorkZ6Ujry5LsRtCI89 == null;
	}
}
