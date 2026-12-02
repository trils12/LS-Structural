using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

public class DoubleAngleTrussInput : INotifyPropertyChanged
{
	private string deTMYBbZD3g = "1";

	private string yqSMYG3GtOf = "2L 120x80x8x10";

	private double Fu1MYhagb9v;

	private double VY3MYwtmSXn = 2.2;

	private double eJVMYQeLiCm = 120.0;

	private double aIcMY6dC2fb = 80.0;

	private double mlCMYr2tZF8 = 8.0;

	private double rvoMYX1tHwX = 10.0;

	private string RGvMY0rEyZv = "ULS01";

	private double rAnMY2b0g21 = -41.0;

	private double HHBMYfAXkhq = 1.0;

	private double UhYMYIBiZQx = 0.8636;

	private double gFDMYy1GCGl = 240.0;

	private double WhoMYS73Gkk = 380.0;

	private double ud9MYWSh21C = 1.05;

	private double AC8MY8SFJhG = 0.9;

	private double utwMY5aNI5x = 206000.0;

	private char tylMYuIr14x = 'b';

	private double Bt6MY18hHWv = 200.0;

	private double scdMY7oOAlG = 400.0;

	internal static object PGMgixQ4f5gE62FfmyDh;

	public string MemberLabel
	{
		get
		{
			return deTMYBbZD3g;
		}
		set
		{
			deTMYBbZD3g = value;
			zt2MYvnkUlB("MemberLabel");
		}
	}

	public string SectionName
	{
		get
		{
			return yqSMYG3GtOf;
		}
		set
		{
			yqSMYG3GtOf = value;
			zt2MYvnkUlB("SectionName");
		}
	}

	public double StationM
	{
		get
		{
			return Fu1MYhagb9v;
		}
		set
		{
			Fu1MYhagb9v = value;
			zt2MYvnkUlB("StationM");
		}
	}

	public double LengthM
	{
		get
		{
			return VY3MYwtmSXn;
		}
		set
		{
			VY3MYwtmSXn = value;
			zt2MYvnkUlB("LengthM");
		}
	}

	public double LegBMm
	{
		get
		{
			return eJVMYQeLiCm;
		}
		set
		{
			eJVMYQeLiCm = value;
			zt2MYvnkUlB("LegBMm");
		}
	}

	public double LegHMm
	{
		get
		{
			return aIcMY6dC2fb;
		}
		set
		{
			aIcMY6dC2fb = value;
			zt2MYvnkUlB("LegHMm");
		}
	}

	public double ThicknessTMm
	{
		get
		{
			return mlCMYr2tZF8;
		}
		set
		{
			mlCMYr2tZF8 = value;
			zt2MYvnkUlB("ThicknessTMm");
		}
	}

	public double GussetDeltaMm
	{
		get
		{
			return rvoMYX1tHwX;
		}
		set
		{
			rvoMYX1tHwX = value;
			zt2MYvnkUlB("GussetDeltaMm");
		}
	}

	public string ComboName
	{
		get
		{
			return RGvMY0rEyZv;
		}
		set
		{
			RGvMY0rEyZv = value;
			zt2MYvnkUlB("ComboName");
		}
	}

	public double AxialForceNKn
	{
		get
		{
			return rAnMY2b0g21;
		}
		set
		{
			rAnMY2b0g21 = value;
			zt2MYvnkUlB("AxialForceNKn");
		}
	}

	public double MuX
	{
		get
		{
			return HHBMYfAXkhq;
		}
		set
		{
			HHBMYfAXkhq = value;
			zt2MYvnkUlB("MuX");
		}
	}

	public double MuY
	{
		get
		{
			return UhYMYIBiZQx;
		}
		set
		{
			UhYMYIBiZQx = value;
			zt2MYvnkUlB("MuY");
		}
	}

	public double FyMpa
	{
		get
		{
			return gFDMYy1GCGl;
		}
		set
		{
			gFDMYy1GCGl = value;
			zt2MYvnkUlB("FyMpa");
			zt2MYvnkUlB("FydMpa");
		}
	}

	public double FuMpa
	{
		get
		{
			return WhoMYS73Gkk;
		}
		set
		{
			WhoMYS73Gkk = value;
			zt2MYvnkUlB("FuMpa");
		}
	}

	public double GammaM
	{
		get
		{
			return ud9MYWSh21C;
		}
		set
		{
			ud9MYWSh21C = value;
			zt2MYvnkUlB("GammaM");
			zt2MYvnkUlB("FydMpa");
		}
	}

	public double GammaC
	{
		get
		{
			return AC8MY8SFJhG;
		}
		set
		{
			AC8MY8SFJhG = value;
			zt2MYvnkUlB("GammaC");
		}
	}

	public double ElasticModulusMpa
	{
		get
		{
			return utwMY5aNI5x;
		}
		set
		{
			utwMY5aNI5x = value;
			zt2MYvnkUlB("ElasticModulusMpa");
		}
	}

	public double FydMpa
	{
		get
		{
			if (!(GammaM <= 0.0))
			{
				return FyMpa / GammaM;
			}
			return FyMpa;
		}
	}

	public char StabilityCurve
	{
		get
		{
			return tylMYuIr14x;
		}
		set
		{
			tylMYuIr14x = value;
			zt2MYvnkUlB("StabilityCurve");
		}
	}

	public double LamLimitComp
	{
		get
		{
			return Bt6MY18hHWv;
		}
		set
		{
			Bt6MY18hHWv = value;
			zt2MYvnkUlB("LamLimitComp");
		}
	}

	public double LamLimitTens
	{
		get
		{
			return scdMY7oOAlG;
		}
		set
		{
			scdMY7oOAlG = value;
			zt2MYvnkUlB("LamLimitTens");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void zt2MYvnkUlB([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool uMGe8mQ4I2kZlpb8ZQT3()
	{
		return PGMgixQ4f5gE62FfmyDh == null;
	}
}
