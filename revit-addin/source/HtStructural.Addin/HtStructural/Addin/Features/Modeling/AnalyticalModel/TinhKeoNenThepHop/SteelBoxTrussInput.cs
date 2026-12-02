using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;

public class SteelBoxTrussInput : INotifyPropertyChanged
{
	private string Wki9sBempc8 = "1";

	private string vfq9sGReZyl = "SHS 50x1.8";

	private double IAB9shyHqB4;

	private double Xdh9swRAxIx = 1.0;

	private double aLy9sQagF2B = 40.0;

	private double khK9s62yNnY = 40.0;

	private double noa9srg1pCr = 1.8;

	private string Our9sXU773C = "ULS02";

	private double Fys9s078h9q = -0.6;

	private double R2K9s2OoopE = 0.8;

	private double WrE9sfXyO0H = 0.9;

	private double GUl9sIpYsaT = 240.0;

	private double jlG9syKmq8t = 380.0;

	private double cPU9sSxPdec = 1.05;

	private double Y199sWeHj2h = 0.9;

	private double Nik9s8GKBg9 = 206000.0;

	private char Cy99s5P0euh = 'b';

	private double DH59su569NT = 200.0;

	private double MFn9s1YMAwm = 400.0;

	private static object VOxgPvQkBlKBNe09bONj;

	public string MemberLabel
	{
		get
		{
			return Wki9sBempc8;
		}
		set
		{
			Wki9sBempc8 = value;
			Byk9svYn6CE("MemberLabel");
		}
	}

	public string SectionName
	{
		get
		{
			return vfq9sGReZyl;
		}
		set
		{
			vfq9sGReZyl = value;
			Byk9svYn6CE("SectionName");
		}
	}

	public double StationM
	{
		get
		{
			return IAB9shyHqB4;
		}
		set
		{
			IAB9shyHqB4 = value;
			Byk9svYn6CE("StationM");
		}
	}

	public double LengthM
	{
		get
		{
			return Xdh9swRAxIx;
		}
		set
		{
			Xdh9swRAxIx = value;
			Byk9svYn6CE("LengthM");
		}
	}

	public double WidthBMm
	{
		get
		{
			return aLy9sQagF2B;
		}
		set
		{
			aLy9sQagF2B = value;
			Byk9svYn6CE("WidthBMm");
		}
	}

	public double HeightHMm
	{
		get
		{
			return khK9s62yNnY;
		}
		set
		{
			khK9s62yNnY = value;
			Byk9svYn6CE("HeightHMm");
		}
	}

	public double ThicknessTMm
	{
		get
		{
			return noa9srg1pCr;
		}
		set
		{
			noa9srg1pCr = value;
			Byk9svYn6CE("ThicknessTMm");
		}
	}

	public string ComboName
	{
		get
		{
			return Our9sXU773C;
		}
		set
		{
			Our9sXU773C = value;
			Byk9svYn6CE("ComboName");
		}
	}

	public double AxialForceNKn
	{
		get
		{
			return Fys9s078h9q;
		}
		set
		{
			Fys9s078h9q = value;
			Byk9svYn6CE("AxialForceNKn");
		}
	}

	public double MuX
	{
		get
		{
			return R2K9s2OoopE;
		}
		set
		{
			R2K9s2OoopE = value;
			Byk9svYn6CE("MuX");
		}
	}

	public double MuY
	{
		get
		{
			return WrE9sfXyO0H;
		}
		set
		{
			WrE9sfXyO0H = value;
			Byk9svYn6CE("MuY");
		}
	}

	public double FyMpa
	{
		get
		{
			return GUl9sIpYsaT;
		}
		set
		{
			GUl9sIpYsaT = value;
			Byk9svYn6CE("FyMpa");
			Byk9svYn6CE("FydMpa");
		}
	}

	public double FuMpa
	{
		get
		{
			return jlG9syKmq8t;
		}
		set
		{
			jlG9syKmq8t = value;
			Byk9svYn6CE("FuMpa");
		}
	}

	public double GammaM
	{
		get
		{
			return cPU9sSxPdec;
		}
		set
		{
			cPU9sSxPdec = value;
			Byk9svYn6CE("GammaM");
			Byk9svYn6CE("FydMpa");
		}
	}

	public double GammaC
	{
		get
		{
			return Y199sWeHj2h;
		}
		set
		{
			Y199sWeHj2h = value;
			Byk9svYn6CE("GammaC");
		}
	}

	public double ElasticModulusMpa
	{
		get
		{
			return Nik9s8GKBg9;
		}
		set
		{
			Nik9s8GKBg9 = value;
			Byk9svYn6CE("ElasticModulusMpa");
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
			return Cy99s5P0euh;
		}
		set
		{
			Cy99s5P0euh = value;
			Byk9svYn6CE("StabilityCurve");
		}
	}

	public double LamLimitComp
	{
		get
		{
			return DH59su569NT;
		}
		set
		{
			DH59su569NT = value;
			Byk9svYn6CE("LamLimitComp");
		}
	}

	public double LamLimitTens
	{
		get
		{
			return MFn9s1YMAwm;
		}
		set
		{
			MFn9s1YMAwm = value;
			Byk9svYn6CE("LamLimitTens");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void Byk9svYn6CE([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool RQWpqDQkGVTtP5lKSOfo()
	{
		return VOxgPvQkBlKBNe09bONj == null;
	}
}
