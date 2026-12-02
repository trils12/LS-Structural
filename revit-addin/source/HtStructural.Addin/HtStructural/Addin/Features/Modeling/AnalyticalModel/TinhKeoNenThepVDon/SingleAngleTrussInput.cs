using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

public class SingleAngleTrussInput : INotifyPropertyChanged
{
	private string iSEMopvSxv1 = "1";

	private string e4CMotsWTjR = "L 100x100x8";

	private double uUlMoz12bDU;

	private double uAYMkVENwf3 = 3.0;

	private double I1lMknWiCmi = 100.0;

	private double wV7MksINjM8 = 8.0;

	private string WWkMkHYX1KJ = "ULS01";

	private double OXMMkURcwTV = -45.0;

	private double qKsMkLuq7IY = 1.0;

	private double tDUMkCBlUSR = 240.0;

	private double cUbMkiLp4tj = 380.0;

	private double gnBMkecnQqq = 1.05;

	private double JKeMklOWkj4 = 0.75;

	private double eKYMkM1FYH5 = 206000.0;

	private char hcbMk9HZ60a = 'c';

	private double FAdMkxNcH2p = 150.0;

	private double xyuMkmCZsEk = 400.0;

	private static object LBDIMnQE8fswhhYTdeKJ;

	public string MemberLabel
	{
		get
		{
			return iSEMopvSxv1;
		}
		set
		{
			iSEMopvSxv1 = value;
			euTModSvt0R("MemberLabel");
		}
	}

	public string SectionName
	{
		get
		{
			return e4CMotsWTjR;
		}
		set
		{
			e4CMotsWTjR = value;
			euTModSvt0R("SectionName");
		}
	}

	public double StationM
	{
		get
		{
			return uUlMoz12bDU;
		}
		set
		{
			uUlMoz12bDU = value;
			euTModSvt0R("StationM");
		}
	}

	public double LengthM
	{
		get
		{
			return uAYMkVENwf3;
		}
		set
		{
			uAYMkVENwf3 = value;
			euTModSvt0R("LengthM");
		}
	}

	public double LegBMm
	{
		get
		{
			return I1lMknWiCmi;
		}
		set
		{
			I1lMknWiCmi = value;
			euTModSvt0R("LegBMm");
		}
	}

	public double ThicknessTMm
	{
		get
		{
			return wV7MksINjM8;
		}
		set
		{
			wV7MksINjM8 = value;
			euTModSvt0R("ThicknessTMm");
		}
	}

	public string ComboName
	{
		get
		{
			return WWkMkHYX1KJ;
		}
		set
		{
			WWkMkHYX1KJ = value;
			euTModSvt0R("ComboName");
		}
	}

	public double AxialForceNKn
	{
		get
		{
			return OXMMkURcwTV;
		}
		set
		{
			OXMMkURcwTV = value;
			euTModSvt0R("AxialForceNKn");
		}
	}

	public double Mu
	{
		get
		{
			return qKsMkLuq7IY;
		}
		set
		{
			qKsMkLuq7IY = value;
			euTModSvt0R("Mu");
		}
	}

	public double FyMpa
	{
		get
		{
			return tDUMkCBlUSR;
		}
		set
		{
			tDUMkCBlUSR = value;
			euTModSvt0R("FyMpa");
			euTModSvt0R("FydMpa");
		}
	}

	public double FuMpa
	{
		get
		{
			return cUbMkiLp4tj;
		}
		set
		{
			cUbMkiLp4tj = value;
			euTModSvt0R("FuMpa");
		}
	}

	public double GammaM
	{
		get
		{
			return gnBMkecnQqq;
		}
		set
		{
			gnBMkecnQqq = value;
			euTModSvt0R("GammaM");
			euTModSvt0R("FydMpa");
		}
	}

	public double GammaC
	{
		get
		{
			return JKeMklOWkj4;
		}
		set
		{
			JKeMklOWkj4 = value;
			euTModSvt0R("GammaC");
		}
	}

	public double ElasticModulusMpa
	{
		get
		{
			return eKYMkM1FYH5;
		}
		set
		{
			eKYMkM1FYH5 = value;
			euTModSvt0R("ElasticModulusMpa");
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
			return hcbMk9HZ60a;
		}
		set
		{
			hcbMk9HZ60a = value;
			euTModSvt0R("StabilityCurve");
		}
	}

	public double LamLimitComp
	{
		get
		{
			return FAdMkxNcH2p;
		}
		set
		{
			FAdMkxNcH2p = value;
			euTModSvt0R("LamLimitComp");
		}
	}

	public double LamLimitTens
	{
		get
		{
			return xyuMkmCZsEk;
		}
		set
		{
			xyuMkmCZsEk = value;
			euTModSvt0R("LamLimitTens");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void euTModSvt0R([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool da4sU6QE5xeL9saiNhrT()
	{
		return LBDIMnQE8fswhhYTdeKJ == null;
	}
}
