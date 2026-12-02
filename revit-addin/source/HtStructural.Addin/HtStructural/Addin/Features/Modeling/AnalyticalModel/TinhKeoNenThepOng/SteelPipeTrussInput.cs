using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

public class SteelPipeTrussInput : INotifyPropertyChanged
{
	private string DjqMtodlqLY = "1";

	private string lvJMtkFio4r = "CHS 219x6.0";

	private double d8UMtAjLVh7;

	private double gQZMtFJfc9I = 1.0;

	private double Bo7MtYN8VnH = 219.0;

	private double qy9MtdLn1MQ = 6.0;

	private string NSMMtpUUCgK = "ULS01";

	private double lBKMttDnoiJ = -450.0;

	private double T4pMtzn07Sv = 1.0;

	private double e23MzVZ8bVg = 1.0;

	private double GCHMznWVwK9 = 245.0;

	private double W8BMzsrjmwY = 400.0;

	private double UJhMzHyvGwg = 1.05;

	private double EpGMzUSqRud = 0.95;

	private double Lt9MzL4p1oI = 1.0;

	private double I0TMzCBODkW = 206000.0;

	private char nIKMziZDAMR = 'b';

	private double USvMzeCKjQF = 200.0;

	private double kAfMzlOssUo = 400.0;

	internal static object BK3H82Qo6I8B6PT81JyU;

	public string MemberLabel
	{
		get
		{
			return DjqMtodlqLY;
		}
		set
		{
			DjqMtodlqLY = value;
			V1eMt4ppQ3k("MemberLabel");
		}
	}

	public string SectionName
	{
		get
		{
			return lvJMtkFio4r;
		}
		set
		{
			lvJMtkFio4r = value;
			V1eMt4ppQ3k("SectionName");
		}
	}

	public double StationM
	{
		get
		{
			return d8UMtAjLVh7;
		}
		set
		{
			d8UMtAjLVh7 = value;
			V1eMt4ppQ3k("StationM");
		}
	}

	public double LengthM
	{
		get
		{
			return gQZMtFJfc9I;
		}
		set
		{
			gQZMtFJfc9I = value;
			V1eMt4ppQ3k("LengthM");
		}
	}

	public double OuterDiameterDMm
	{
		get
		{
			return Bo7MtYN8VnH;
		}
		set
		{
			Bo7MtYN8VnH = value;
			V1eMt4ppQ3k("OuterDiameterDMm");
		}
	}

	public double ThicknessTMm
	{
		get
		{
			return qy9MtdLn1MQ;
		}
		set
		{
			qy9MtdLn1MQ = value;
			V1eMt4ppQ3k("ThicknessTMm");
		}
	}

	public string ComboName
	{
		get
		{
			return NSMMtpUUCgK;
		}
		set
		{
			NSMMtpUUCgK = value;
			V1eMt4ppQ3k("ComboName");
		}
	}

	public double AxialForceNKn
	{
		get
		{
			return lBKMttDnoiJ;
		}
		set
		{
			lBKMttDnoiJ = value;
			V1eMt4ppQ3k("AxialForceNKn");
		}
	}

	public double MuX
	{
		get
		{
			return T4pMtzn07Sv;
		}
		set
		{
			T4pMtzn07Sv = value;
			V1eMt4ppQ3k("MuX");
		}
	}

	public double MuY
	{
		get
		{
			return e23MzVZ8bVg;
		}
		set
		{
			e23MzVZ8bVg = value;
			V1eMt4ppQ3k("MuY");
		}
	}

	public double FyMpa
	{
		get
		{
			return GCHMznWVwK9;
		}
		set
		{
			GCHMznWVwK9 = value;
			V1eMt4ppQ3k("FyMpa");
			V1eMt4ppQ3k("FydMpa");
		}
	}

	public double FuMpa
	{
		get
		{
			return W8BMzsrjmwY;
		}
		set
		{
			W8BMzsrjmwY = value;
			V1eMt4ppQ3k("FuMpa");
		}
	}

	public double GammaM
	{
		get
		{
			return UJhMzHyvGwg;
		}
		set
		{
			UJhMzHyvGwg = value;
			V1eMt4ppQ3k("GammaM");
			V1eMt4ppQ3k("FydMpa");
		}
	}

	public double GammaC
	{
		get
		{
			return EpGMzUSqRud;
		}
		set
		{
			EpGMzUSqRud = value;
			V1eMt4ppQ3k("GammaC");
		}
	}

	public double GammaCt
	{
		get
		{
			return Lt9MzL4p1oI;
		}
		set
		{
			Lt9MzL4p1oI = value;
			V1eMt4ppQ3k("GammaCt");
		}
	}

	public double ElasticModulusMpa
	{
		get
		{
			return I0TMzCBODkW;
		}
		set
		{
			I0TMzCBODkW = value;
			V1eMt4ppQ3k("ElasticModulusMpa");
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
			return nIKMziZDAMR;
		}
		set
		{
			nIKMziZDAMR = value;
			V1eMt4ppQ3k("StabilityCurve");
		}
	}

	public double LamLimitComp
	{
		get
		{
			return USvMzeCKjQF;
		}
		set
		{
			USvMzeCKjQF = value;
			V1eMt4ppQ3k("LamLimitComp");
		}
	}

	public double LamLimitTens
	{
		get
		{
			return kAfMzlOssUo;
		}
		set
		{
			kAfMzlOssUo = value;
			V1eMt4ppQ3k("LamLimitTens");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void V1eMt4ppQ3k([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool XerZNiQorbxCZIOEeMSE()
	{
		return BK3H82Qo6I8B6PT81JyU == null;
	}
}
