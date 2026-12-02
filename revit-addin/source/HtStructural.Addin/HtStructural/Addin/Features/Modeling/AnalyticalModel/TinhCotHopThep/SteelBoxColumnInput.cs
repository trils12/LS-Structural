using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;

public class SteelBoxColumnInput : INotifyPropertyChanged
{
	private string P0S9Meo9Vtu = "Cột C1 (Box 200x200x8x7)";

	private string vcG9MlndxPF = "Base to Level 1";

	private string S199MMmkH3P = "ULS_01";

	private double GTc9M9hguky = 1.0;

	private double tjh9MxM0TFv = 3.0;

	private double upv9MmuadlZ = 1.0;

	private double TO19Mj4BXwm = 2.0;

	private double tKS9MN1AxQq = 3.0;

	private double mwD9Mck4AeQ = 6.0;

	private string C9o9MT2FykP = "Box 200x200x8x7";

	private double Fq39M3bknfi = 200.0;

	private double pHd9MZ2c8FK = 200.0;

	private double b0c9MPu9t3P = 8.0;

	private double xUb9MRLy5Ie = 7.0;

	private double brQ9MJhqpCi = -219.0;

	private double QfT9MDx1iKR;

	private double OWP9MbnIF8M;

	private double H9o9MvfDiPH = 11.25;

	private double IQZ9MBhdg4y = 5.0;

	private string evH9MGMRZ5R = "CCT38";

	private double Q0r9MhKbuL8 = 240.0;

	private double m9L9MwhZydq = 206000.0;

	private double GkJ9MQnwkyt = 79000.0;

	private double Vph9M6HU3Ad = 1.05;

	private double fjs9MrJFk9m = 0.9;

	private static object KUD3CDQFZECvEMj7pODX;

	public string ColumnName
	{
		get
		{
			return P0S9Meo9Vtu;
		}
		set
		{
			P0S9Meo9Vtu = value;
			ku19MiYHNym("ColumnName");
		}
	}

	public string Story
	{
		get
		{
			return vcG9MlndxPF;
		}
		set
		{
			vcG9MlndxPF = value;
			ku19MiYHNym("Story");
		}
	}

	public string ComboName
	{
		get
		{
			return S199MMmkH3P;
		}
		set
		{
			S199MMmkH3P = value;
			ku19MiYHNym("ComboName");
		}
	}

	public double StationM
	{
		get
		{
			return GTc9M9hguky;
		}
		set
		{
			GTc9M9hguky = value;
			ku19MiYHNym("StationM");
		}
	}

	public double ColumnHeightM
	{
		get
		{
			return tjh9MxM0TFv;
		}
		set
		{
			tjh9MxM0TFv = value;
			tKS9MN1AxQq = Math.Round(tjh9MxM0TFv * upv9MmuadlZ, 2);
			mwD9Mck4AeQ = Math.Round(tjh9MxM0TFv * TO19Mj4BXwm, 2);
			ku19MiYHNym("ColumnHeightM");
			ku19MiYHNym("EffectiveLengthX_M");
			ku19MiYHNym("EffectiveLengthY_M");
		}
	}

	public double MuX
	{
		get
		{
			return upv9MmuadlZ;
		}
		set
		{
			upv9MmuadlZ = value;
			tKS9MN1AxQq = Math.Round(tjh9MxM0TFv * upv9MmuadlZ, 2);
			ku19MiYHNym("MuX");
			ku19MiYHNym("EffectiveLengthX_M");
		}
	}

	public double MuY
	{
		get
		{
			return TO19Mj4BXwm;
		}
		set
		{
			TO19Mj4BXwm = value;
			mwD9Mck4AeQ = Math.Round(tjh9MxM0TFv * TO19Mj4BXwm, 2);
			ku19MiYHNym("MuY");
			ku19MiYHNym("EffectiveLengthY_M");
		}
	}

	public double EffectiveLengthX_M
	{
		get
		{
			return tKS9MN1AxQq;
		}
		set
		{
			tKS9MN1AxQq = value;
			ku19MiYHNym("EffectiveLengthX_M");
		}
	}

	public double EffectiveLengthY_M
	{
		get
		{
			return mwD9Mck4AeQ;
		}
		set
		{
			mwD9Mck4AeQ = value;
			ku19MiYHNym("EffectiveLengthY_M");
		}
	}

	public string SectionPresetName
	{
		get
		{
			return C9o9MT2FykP;
		}
		set
		{
			C9o9MT2FykP = value;
			ku19MiYHNym("SectionPresetName");
		}
	}

	public double HeightMm
	{
		get
		{
			return Fq39M3bknfi;
		}
		set
		{
			Fq39M3bknfi = value;
			ku19MiYHNym("HeightMm");
		}
	}

	public double WidthMm
	{
		get
		{
			return pHd9MZ2c8FK;
		}
		set
		{
			pHd9MZ2c8FK = value;
			ku19MiYHNym("WidthMm");
		}
	}

	public double WebThicknessMm
	{
		get
		{
			return b0c9MPu9t3P;
		}
		set
		{
			b0c9MPu9t3P = value;
			ku19MiYHNym("WebThicknessMm");
		}
	}

	public double FlangeThicknessMm
	{
		get
		{
			return xUb9MRLy5Ie;
		}
		set
		{
			xUb9MRLy5Ie = value;
			ku19MiYHNym("FlangeThicknessMm");
		}
	}

	public double AxialForceKn
	{
		get
		{
			return brQ9MJhqpCi;
		}
		set
		{
			brQ9MJhqpCi = value;
			ku19MiYHNym("AxialForceKn");
		}
	}

	public double ShearForceXKn
	{
		get
		{
			return QfT9MDx1iKR;
		}
		set
		{
			QfT9MDx1iKR = value;
			ku19MiYHNym("ShearForceXKn");
		}
	}

	public double ShearForceYKn
	{
		get
		{
			return OWP9MbnIF8M;
		}
		set
		{
			OWP9MbnIF8M = value;
			ku19MiYHNym("ShearForceYKn");
		}
	}

	public double MajorMomentKnm
	{
		get
		{
			return H9o9MvfDiPH;
		}
		set
		{
			H9o9MvfDiPH = value;
			ku19MiYHNym("MajorMomentKnm");
		}
	}

	public double MinorMomentKnm
	{
		get
		{
			return IQZ9MBhdg4y;
		}
		set
		{
			IQZ9MBhdg4y = value;
			ku19MiYHNym("MinorMomentKnm");
		}
	}

	public string MaterialPresetName
	{
		get
		{
			return evH9MGMRZ5R;
		}
		set
		{
			evH9MGMRZ5R = value;
			ku19MiYHNym("MaterialPresetName");
		}
	}

	public double FyMpa
	{
		get
		{
			return Q0r9MhKbuL8;
		}
		set
		{
			Q0r9MhKbuL8 = value;
			ku19MiYHNym("FyMpa");
		}
	}

	public double ElasticModulusMpa
	{
		get
		{
			return m9L9MwhZydq;
		}
		set
		{
			m9L9MwhZydq = value;
			ku19MiYHNym("ElasticModulusMpa");
		}
	}

	public double ShearModulusMpa
	{
		get
		{
			return GkJ9MQnwkyt;
		}
		set
		{
			GkJ9MQnwkyt = value;
			ku19MiYHNym("ShearModulusMpa");
		}
	}

	public double GammaM
	{
		get
		{
			return Vph9M6HU3Ad;
		}
		set
		{
			Vph9M6HU3Ad = value;
			ku19MiYHNym("GammaM");
		}
	}

	public double GammaC
	{
		get
		{
			return fjs9MrJFk9m;
		}
		set
		{
			fjs9MrJFk9m = value;
			ku19MiYHNym("GammaC");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void ku19MiYHNym([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool M095pGQFPOm6jHU9KIqx()
	{
		return KUD3CDQFZECvEMj7pODX == null;
	}
}
