using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamHopThep;

public class SteelBoxBeamInput : INotifyPropertyChanged
{
	private string xTexg2GDmUG = "Dầm thép hộp (Box 100x100x6)";

	private string HuQxgfaLcfA = "---";

	private string KPxxgIUG0EV = "ULS_01";

	private double gi0xgyJeekZ;

	private double IgqxgSNsqIn = 3.0;

	private double KAFxgWMnl3Q = 1.2;

	private double d8bxg8v1nSq = 100.0;

	private double ydhxg5QTX3R = 100.0;

	private double YNkxgu9AEtM = 6.0;

	private double sfIxg1CGJ6m = 6.0;

	private double RqYxg7iGX73 = 5.0;

	private double u5oxgOgjjVc = 7.0;

	private double XLBxgqnJUL2 = 20.0;

	private double U2AxggrOT1E = 3.0;

	private string HQfxgaWIVcQ = "CCT38";

	private double yqIxgKJ6RsS = 240.0;

	private double HjXxgEQGYxg = 206000.0;

	private double oSbxg4WEjP6 = 1.05;

	private double FAbxgoL8TYO = 0.95;

	private double oRmxgklxE1t = 250.0;

	internal static object JjfvnD6TXht7HOAnhYq0;

	public string BeamName
	{
		get
		{
			return xTexg2GDmUG;
		}
		set
		{
			xTexg2GDmUG = value;
			zD2xg0yIOZ1("BeamName");
		}
	}

	public string Story
	{
		get
		{
			return HuQxgfaLcfA;
		}
		set
		{
			HuQxgfaLcfA = value;
			zD2xg0yIOZ1("Story");
		}
	}

	public string ComboName
	{
		get
		{
			return KPxxgIUG0EV;
		}
		set
		{
			KPxxgIUG0EV = value;
			zD2xg0yIOZ1("ComboName");
		}
	}

	public double StationM
	{
		get
		{
			return gi0xgyJeekZ;
		}
		set
		{
			gi0xgyJeekZ = value;
			zD2xg0yIOZ1("StationM");
		}
	}

	public double SpanM
	{
		get
		{
			return IgqxgSNsqIn;
		}
		set
		{
			IgqxgSNsqIn = value;
			zD2xg0yIOZ1("SpanM");
		}
	}

	public double EffectiveLengthM
	{
		get
		{
			return KAFxgWMnl3Q;
		}
		set
		{
			KAFxgWMnl3Q = value;
			zD2xg0yIOZ1("EffectiveLengthM");
		}
	}

	public double HeightMm
	{
		get
		{
			return d8bxg8v1nSq;
		}
		set
		{
			d8bxg8v1nSq = value;
			zD2xg0yIOZ1("HeightMm");
		}
	}

	public double WidthMm
	{
		get
		{
			return ydhxg5QTX3R;
		}
		set
		{
			ydhxg5QTX3R = value;
			zD2xg0yIOZ1("WidthMm");
		}
	}

	public double WebThicknessMm
	{
		get
		{
			return YNkxgu9AEtM;
		}
		set
		{
			YNkxgu9AEtM = value;
			zD2xg0yIOZ1("WebThicknessMm");
		}
	}

	public double FlangeThicknessMm
	{
		get
		{
			return sfIxg1CGJ6m;
		}
		set
		{
			sfIxg1CGJ6m = value;
			zD2xg0yIOZ1("FlangeThicknessMm");
		}
	}

	public double AxialForceKn
	{
		get
		{
			return RqYxg7iGX73;
		}
		set
		{
			RqYxg7iGX73 = value;
			zD2xg0yIOZ1("AxialForceKn");
		}
	}

	public double ShearForceKn
	{
		get
		{
			return u5oxgOgjjVc;
		}
		set
		{
			u5oxgOgjjVc = value;
			zD2xg0yIOZ1("ShearForceKn");
		}
	}

	public double MajorMomentKnm
	{
		get
		{
			return XLBxgqnJUL2;
		}
		set
		{
			XLBxgqnJUL2 = value;
			zD2xg0yIOZ1("MajorMomentKnm");
		}
	}

	public double MinorMomentKnm
	{
		get
		{
			return U2AxggrOT1E;
		}
		set
		{
			U2AxggrOT1E = value;
			zD2xg0yIOZ1("MinorMomentKnm");
		}
	}

	public string MaterialPresetName
	{
		get
		{
			return HQfxgaWIVcQ;
		}
		set
		{
			HQfxgaWIVcQ = value;
			zD2xg0yIOZ1("MaterialPresetName");
		}
	}

	public double FyMpa
	{
		get
		{
			return yqIxgKJ6RsS;
		}
		set
		{
			yqIxgKJ6RsS = value;
			zD2xg0yIOZ1("FyMpa");
		}
	}

	public double ElasticModulusMpa
	{
		get
		{
			return HjXxgEQGYxg;
		}
		set
		{
			HjXxgEQGYxg = value;
			zD2xg0yIOZ1("ElasticModulusMpa");
		}
	}

	public double GammaM
	{
		get
		{
			return oSbxg4WEjP6;
		}
		set
		{
			oSbxg4WEjP6 = value;
			zD2xg0yIOZ1("GammaM");
		}
	}

	public double GammaC
	{
		get
		{
			return FAbxgoL8TYO;
		}
		set
		{
			FAbxgoL8TYO = value;
			zD2xg0yIOZ1("GammaC");
		}
	}

	public double DeflectionLimitRatio
	{
		get
		{
			return oRmxgklxE1t;
		}
		set
		{
			oRmxgklxE1t = value;
			zD2xg0yIOZ1("DeflectionLimitRatio");
		}
	}

	public string SectionName => $"Box {HeightMm:0}x{WidthMm:0}x{WebThicknessMm:0.##}x{FlangeThicknessMm:0.##}";

	public event PropertyChangedEventHandler PropertyChanged;

	protected void zD2xg0yIOZ1([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool fGpL106T0B9nN5oLo6SN()
	{
		return JjfvnD6TXht7HOAnhYq0 == null;
	}
}
