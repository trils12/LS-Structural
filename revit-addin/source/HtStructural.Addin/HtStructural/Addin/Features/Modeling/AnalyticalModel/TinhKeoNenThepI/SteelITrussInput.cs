using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

public class SteelITrussInput : INotifyPropertyChanged
{
	private string uCoMKRG5wN2 = "1";

	private string ODNMKJRy4FU = "Welded I 268x212x5x10";

	private double QXVMKD4vK7C;

	private double qiTMKbPLtCF = 5.72;

	private double GmcMKvdrRe0 = 268.0;

	private double l65MKBABCej = 212.0;

	private double SLoMKGHumf1 = 5.0;

	private double YPTMKhGg0JI = 10.0;

	private string rT1MKwVNywZ = "ULS01";

	private double JMVMKQTalnV = -114.0;

	private double HHxMK6F0uCu = 0.9;

	private double NQjMKrL5b6w = 0.9;

	private double sH2MKXlmgKf = 245.0;

	private double maHMK0d9N2t = 400.0;

	private double MO3MK2OVED5 = 1.05;

	private double rpnMKfvclw0 = 0.9;

	private double seaMKI20L0X = 206000.0;

	private char tmZMKylQlvU = 'b';

	private char y09MKSrlFHi = 'c';

	private double O3IMKWJWcyG = 200.0;

	private double lcCMK8txfKw = 400.0;

	private static object QfZGKFQKOZO8UisdnTNJ;

	public string MemberLabel
	{
		get
		{
			return uCoMKRG5wN2;
		}
		set
		{
			uCoMKRG5wN2 = value;
			X2HMKPkj0NQ("MemberLabel");
		}
	}

	public string SectionName
	{
		get
		{
			return ODNMKJRy4FU;
		}
		set
		{
			ODNMKJRy4FU = value;
			X2HMKPkj0NQ("SectionName");
		}
	}

	public double StationM
	{
		get
		{
			return QXVMKD4vK7C;
		}
		set
		{
			QXVMKD4vK7C = value;
			X2HMKPkj0NQ("StationM");
		}
	}

	public double LengthM
	{
		get
		{
			return qiTMKbPLtCF;
		}
		set
		{
			qiTMKbPLtCF = value;
			X2HMKPkj0NQ("LengthM");
		}
	}

	public double HeightHMm
	{
		get
		{
			return GmcMKvdrRe0;
		}
		set
		{
			GmcMKvdrRe0 = value;
			X2HMKPkj0NQ("HeightHMm");
		}
	}

	public double FlangeWidthBMm
	{
		get
		{
			return l65MKBABCej;
		}
		set
		{
			l65MKBABCej = value;
			X2HMKPkj0NQ("FlangeWidthBMm");
		}
	}

	public double WebThicknessTwMm
	{
		get
		{
			return SLoMKGHumf1;
		}
		set
		{
			SLoMKGHumf1 = value;
			X2HMKPkj0NQ("WebThicknessTwMm");
		}
	}

	public double FlangeThicknessTfMm
	{
		get
		{
			return YPTMKhGg0JI;
		}
		set
		{
			YPTMKhGg0JI = value;
			X2HMKPkj0NQ("FlangeThicknessTfMm");
		}
	}

	public string ComboName
	{
		get
		{
			return rT1MKwVNywZ;
		}
		set
		{
			rT1MKwVNywZ = value;
			X2HMKPkj0NQ("ComboName");
		}
	}

	public double AxialForceNKn
	{
		get
		{
			return JMVMKQTalnV;
		}
		set
		{
			JMVMKQTalnV = value;
			X2HMKPkj0NQ("AxialForceNKn");
		}
	}

	public double MuX
	{
		get
		{
			return HHxMK6F0uCu;
		}
		set
		{
			HHxMK6F0uCu = value;
			X2HMKPkj0NQ("MuX");
		}
	}

	public double MuY
	{
		get
		{
			return NQjMKrL5b6w;
		}
		set
		{
			NQjMKrL5b6w = value;
			X2HMKPkj0NQ("MuY");
		}
	}

	public double FyMpa
	{
		get
		{
			return sH2MKXlmgKf;
		}
		set
		{
			sH2MKXlmgKf = value;
			X2HMKPkj0NQ("FyMpa");
			X2HMKPkj0NQ("FydMpa");
		}
	}

	public double FuMpa
	{
		get
		{
			return maHMK0d9N2t;
		}
		set
		{
			maHMK0d9N2t = value;
			X2HMKPkj0NQ("FuMpa");
		}
	}

	public double GammaM
	{
		get
		{
			return MO3MK2OVED5;
		}
		set
		{
			MO3MK2OVED5 = value;
			X2HMKPkj0NQ("GammaM");
			X2HMKPkj0NQ("FydMpa");
		}
	}

	public double GammaC
	{
		get
		{
			return rpnMKfvclw0;
		}
		set
		{
			rpnMKfvclw0 = value;
			X2HMKPkj0NQ("GammaC");
		}
	}

	public double ElasticModulusMpa
	{
		get
		{
			return seaMKI20L0X;
		}
		set
		{
			seaMKI20L0X = value;
			X2HMKPkj0NQ("ElasticModulusMpa");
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

	public char StabilityCurveX
	{
		get
		{
			return tmZMKylQlvU;
		}
		set
		{
			tmZMKylQlvU = value;
			X2HMKPkj0NQ("StabilityCurveX");
		}
	}

	public char StabilityCurveY
	{
		get
		{
			return y09MKSrlFHi;
		}
		set
		{
			y09MKSrlFHi = value;
			X2HMKPkj0NQ("StabilityCurveY");
		}
	}

	public double LamLimitComp
	{
		get
		{
			return O3IMKWJWcyG;
		}
		set
		{
			O3IMKWJWcyG = value;
			X2HMKPkj0NQ("LamLimitComp");
		}
	}

	public double LamLimitTens
	{
		get
		{
			return lcCMK8txfKw;
		}
		set
		{
			lcCMK8txfKw = value;
			X2HMKPkj0NQ("LamLimitTens");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void X2HMKPkj0NQ([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool CPlskaQKqspOwr6qYSet()
	{
		return QfZGKFQKOZO8UisdnTNJ == null;
	}
}
