using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

public sealed class SteelBeamClass2Input : INotifyPropertyChanged
{
	private string ExWxEoH3yEA = "Dầm thép cấp 2";

	private long fSFxEkYGUhX;

	private double XiaxEAiYQdp = 450.0;

	private double JXNxEFr814a = 185.0;

	private double y7CxEYFFvbx = 6.0;

	private double CbVxEd9BdD8 = 10.0;

	private double cTdxEp4DK8s;

	private double EpTxEtjJ0k2;

	private double tIGxEz2rZ6L = 5.67;

	private double JAUx4VCxJBH = 5.67;

	private double XOHx4nLceik = 240.0;

	private double YAPx4sN4iio = 206000.0;

	private double Uf0x4HVGcst = 1.05;

	private double HIMx4U359JM = 0.95;

	private double jlux4LLfTwd = -11.56;

	private double LZqx4C9qxYk = 12.78;

	private double ADSx4iPj1mV = 11.56;

	private double DrMx4eGO2R3;

	private double L1ix4lRcxpT;

	private double pWNx4Mhi7HF;

	private double bPJx49TR2cn;

	private bool H69x4xAwKE6;

	private bool WPux4m4JPJ8;

	private bool myGx4jKFp8f;

	private bool TMwx4Ng3MPH;

	private double v6kx4chX5Vn;

	private double m7rx4T3PK4a = 200.0;

	private double LWwx43rrtmr = 1.0;

	private bool HP9x4Z009PJ;

	private bool wMox4PPf0UH = true;

	private SteelBeamSectionKind jJOx4RF7eaI;

	private SteelBeamLoadPosition RBdx4JHaTFu;

	private string fSox4DJiOvD = "CCT38";

	private string qJ9x4b0nGPN = "-- Tuy chinh (nhap tay) --";

	private string edjx4v2hR6D = "Nhap tay";

	private string CGAx4BAvOo9 = string.Empty;

	private double DWPx4GjLdM6;

	private string QFpx4hZ1mF1 = "ULS";

	[CompilerGenerated]
	private readonly ObservableCollection<string> yQ8x4wFqCit = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly Dictionary<string, SteelBeamClass2ComboForce> VnUx4Q9Fci9 = new Dictionary<string, SteelBeamClass2ComboForce>(StringComparer.OrdinalIgnoreCase);

	internal static object n3bxil63hpX3Y3xOc45g;

	public ObservableCollection<string> AvailableCombos
	{
		[CompilerGenerated]
		get
		{
			return yQ8x4wFqCit;
		}
	}

	public Dictionary<string, SteelBeamClass2ComboForce> ComboForcesDict
	{
		[CompilerGenerated]
		get
		{
			return VnUx4Q9Fci9;
		}
	}

	public string BeamName
	{
		get
		{
			return ExWxEoH3yEA;
		}
		set
		{
			Set(ref ExWxEoH3yEA, value, "BeamName");
		}
	}

	public string FrameLabel
	{
		get
		{
			return CGAx4BAvOo9;
		}
		set
		{
			Set(ref CGAx4BAvOo9, value, "FrameLabel");
		}
	}

	public double StationM
	{
		get
		{
			return DWPx4GjLdM6;
		}
		set
		{
			Set(ref DWPx4GjLdM6, value, "StationM");
		}
	}

	public string ComboName
	{
		get
		{
			return QFpx4hZ1mF1;
		}
		set
		{
			if (Set(ref QFpx4hZ1mF1, value, "ComboName") && !string.IsNullOrWhiteSpace(value) && ComboForcesDict.TryGetValue(value, out var value2))
			{
				AxialForceKn = value2.AxialForceKn;
				ShearForceKn = value2.ShearForceKn;
				MajorMomentKnm = value2.MajorMomentKnm;
				MinorMomentKnm = value2.MinorMomentKnm;
				BimomentKnm2 = value2.BimomentKnm2;
				MinorShearForceKn = value2.MinorShearForceKn;
				TorsionKnm = value2.TorsionKnm;
				StationM = value2.StationM;
			}
		}
	}

	public long ElementId
	{
		get
		{
			return fSFxEkYGUhX;
		}
		set
		{
			Set(ref fSFxEkYGUhX, value, "ElementId");
		}
	}

	public string MaterialPresetName
	{
		get
		{
			return fSox4DJiOvD;
		}
		set
		{
			Set(ref fSox4DJiOvD, value, "MaterialPresetName");
		}
	}

	public string SectionPresetName
	{
		get
		{
			return qJ9x4b0nGPN;
		}
		set
		{
			Set(ref qJ9x4b0nGPN, value, "SectionPresetName");
		}
	}

	public string SourceKind
	{
		get
		{
			return edjx4v2hR6D;
		}
		set
		{
			Set(ref edjx4v2hR6D, value, "SourceKind");
		}
	}

	public double HeightMm
	{
		get
		{
			return XiaxEAiYQdp;
		}
		set
		{
			Set(ref XiaxEAiYQdp, value, "HeightMm");
		}
	}

	public double HeightMmStart
	{
		get
		{
			if (cTdxEp4DK8s == 0.0)
			{
				return XiaxEAiYQdp;
			}
			return cTdxEp4DK8s;
		}
		set
		{
			Set(ref cTdxEp4DK8s, value, "HeightMmStart");
		}
	}

	public double HeightMmEnd
	{
		get
		{
			if (EpTxEtjJ0k2 == 0.0)
			{
				return XiaxEAiYQdp;
			}
			return EpTxEtjJ0k2;
		}
		set
		{
			Set(ref EpTxEtjJ0k2, value, "HeightMmEnd");
		}
	}

	public double FlangeWidthMm
	{
		get
		{
			return JXNxEFr814a;
		}
		set
		{
			Set(ref JXNxEFr814a, value, "FlangeWidthMm");
		}
	}

	public double WebThicknessMm
	{
		get
		{
			return y7CxEYFFvbx;
		}
		set
		{
			Set(ref y7CxEYFFvbx, value, "WebThicknessMm");
		}
	}

	public double FlangeThicknessMm
	{
		get
		{
			return CbVxEd9BdD8;
		}
		set
		{
			Set(ref CbVxEd9BdD8, value, "FlangeThicknessMm");
		}
	}

	public double SpanM
	{
		get
		{
			return tIGxEz2rZ6L;
		}
		set
		{
			Set(ref tIGxEz2rZ6L, value, "SpanM");
		}
	}

	public double EffectiveLengthM
	{
		get
		{
			return JAUx4VCxJBH;
		}
		set
		{
			Set(ref JAUx4VCxJBH, value, "EffectiveLengthM");
		}
	}

	public double FyMpa
	{
		get
		{
			return XOHx4nLceik;
		}
		set
		{
			Set(ref XOHx4nLceik, value, "FyMpa");
		}
	}

	public double ElasticModulusMpa
	{
		get
		{
			return YAPx4sN4iio;
		}
		set
		{
			Set(ref YAPx4sN4iio, value, "ElasticModulusMpa");
		}
	}

	public double GammaM
	{
		get
		{
			return Uf0x4HVGcst;
		}
		set
		{
			Set(ref Uf0x4HVGcst, value, "GammaM");
		}
	}

	public double GammaC
	{
		get
		{
			return HIMx4U359JM;
		}
		set
		{
			Set(ref HIMx4U359JM, value, "GammaC");
		}
	}

	public double AxialForceKn
	{
		get
		{
			return jlux4LLfTwd;
		}
		set
		{
			Set(ref jlux4LLfTwd, value, "AxialForceKn");
		}
	}

	public double ShearForceKn
	{
		get
		{
			return LZqx4C9qxYk;
		}
		set
		{
			Set(ref LZqx4C9qxYk, value, "ShearForceKn");
		}
	}

	public double MajorMomentKnm
	{
		get
		{
			return ADSx4iPj1mV;
		}
		set
		{
			Set(ref ADSx4iPj1mV, value, "MajorMomentKnm");
		}
	}

	public double MinorMomentKnm
	{
		get
		{
			return DrMx4eGO2R3;
		}
		set
		{
			Set(ref DrMx4eGO2R3, value, "MinorMomentKnm");
		}
	}

	public double BimomentKnm2
	{
		get
		{
			return L1ix4lRcxpT;
		}
		set
		{
			Set(ref L1ix4lRcxpT, value, "BimomentKnm2");
		}
	}

	public double MinorShearForceKn
	{
		get
		{
			return pWNx4Mhi7HF;
		}
		set
		{
			Set(ref pWNx4Mhi7HF, value, "MinorShearForceKn");
		}
	}

	public double TorsionKnm
	{
		get
		{
			return bPJx49TR2cn;
		}
		set
		{
			Set(ref bPJx49TR2cn, value, "TorsionKnm");
		}
	}

	public bool SingleSpanConditionsVerified
	{
		get
		{
			return H69x4xAwKE6;
		}
		set
		{
			Set(ref H69x4xAwKE6, value, "SingleSpanConditionsVerified");
		}
	}

	public bool WebStiffenerRequirementsVerified
	{
		get
		{
			return WPux4m4JPJ8;
		}
		set
		{
			Set(ref WPux4m4JPJ8, value, "WebStiffenerRequirementsVerified");
		}
	}

	public bool HasLocalStress
	{
		get
		{
			return myGx4jKFp8f;
		}
		set
		{
			Set(ref myGx4jKFp8f, value, "HasLocalStress");
		}
	}

	public bool IsPureBending
	{
		get
		{
			return TMwx4Ng3MPH;
		}
		set
		{
			Set(ref TMwx4Ng3MPH, value, "IsPureBending");
		}
	}

	public double ServiceUniformLoadKnM
	{
		get
		{
			return v6kx4chX5Vn;
		}
		set
		{
			Set(ref v6kx4chX5Vn, value, "ServiceUniformLoadKnM");
		}
	}

	public double DeflectionLimitRatio
	{
		get
		{
			return m7rx4T3PK4a;
		}
		set
		{
			Set(ref m7rx4T3PK4a, value, "DeflectionLimitRatio");
		}
	}

	public double Psi
	{
		get
		{
			return LWwx43rrtmr;
		}
		set
		{
			Set(ref LWwx43rrtmr, value, "Psi");
		}
	}

	public bool ContinuousCompressionFlangeRestraint
	{
		get
		{
			return HP9x4Z009PJ;
		}
		set
		{
			Set(ref HP9x4Z009PJ, value, "ContinuousCompressionFlangeRestraint");
		}
	}

	public bool DoubleSidedFlangeWeld
	{
		get
		{
			return wMox4PPf0UH;
		}
		set
		{
			Set(ref wMox4PPf0UH, value, "DoubleSidedFlangeWeld");
		}
	}

	public SteelBeamSectionKind SectionKind
	{
		get
		{
			return jJOx4RF7eaI;
		}
		set
		{
			Set(ref jJOx4RF7eaI, value, "SectionKind");
		}
	}

	public SteelBeamLoadPosition LoadPosition
	{
		get
		{
			return RBdx4JHaTFu;
		}
		set
		{
			Set(ref RBdx4JHaTFu, value, "LoadPosition");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private bool Set<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			return true;
		}
		return false;
	}

	internal static bool S01p0A63wx9q9GdKJVsP()
	{
		return n3bxil63hpX3Y3xOc45g == null;
	}
}
