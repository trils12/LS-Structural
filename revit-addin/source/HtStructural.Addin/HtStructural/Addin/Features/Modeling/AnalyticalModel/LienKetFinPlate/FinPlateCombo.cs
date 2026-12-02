
namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public sealed class FinPlateCombo : FinPlateObservableBase
{
	private string _name = "ULS1";

	private double _n = 10.0;

	private double _v = -10.0;

	private double _m;

	private bool _selected = true;

	internal static object iHqrgT6M8yNL16tfOiWv;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			l8bxbmtgAMW("Name");
		}
	}

	public double N
	{
		get
		{
			return _n;
		}
		set
		{
			_n = value;
			l8bxbmtgAMW("N");
		}
	}

	public double V
	{
		get
		{
			return _v;
		}
		set
		{
			_v = value;
			l8bxbmtgAMW("V");
		}
	}

	public double M
	{
		get
		{
			return _m;
		}
		set
		{
			_m = value;
			l8bxbmtgAMW("M");
		}
	}

	public bool Selected
	{
		get
		{
			return _selected;
		}
		set
		{
			_selected = value;
			l8bxbmtgAMW("Selected");
		}
	}

	public string Source { get; set; } = "Nhập tay";

	public string UnsupportedReason { get; set; } = "";

	public FinPlateCombo Copy()
	{
		return new FinPlateCombo
		{
			Name = Name,
			N = N,
			V = V,
			M = M,
			Selected = Selected,
			Source = Source,
			UnsupportedReason = UnsupportedReason
		};
	}

	internal static bool vN6nxo6M5oTwoBWctiws()
	{
		return iHqrgT6M8yNL16tfOiWv == null;
	}
}
