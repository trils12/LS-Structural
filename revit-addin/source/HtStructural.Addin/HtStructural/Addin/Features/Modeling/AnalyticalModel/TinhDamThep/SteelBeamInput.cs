using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public sealed class SteelBeamInput : INotifyPropertyChanged
{
	private string eSPxAOYLxEG = "Dầm thép";

	private long zQyxAqYt4Kc;

	private double rpSxAgm3lCH = 500.0;

	private double m3RxAal71bo = 200.0;

	private double PhLxAK0AsvT = 8.0;

	private double f2TxAEqZ5kw = 12.0;

	private double OBNxA4q3Ojl = 6.0;

	private double J9hxAorc7S1 = 6.0;

	private double QY8xAkc20Ax = 235.0;

	private double iPxxAAXjJq8 = 206000.0;

	private double q7xxAFFMZE4 = 1.05;

	private double kAlxAY6GYsh = 1.0;

	private double JPXxAdaMfjp;

	private double vbuxAplKxQq = 90.0;

	private double E7OxAt5RaDN = 135.0;

	private double Cf6xAzQ9njQ;

	private double XFuxFVSRFnt;

	private double LXgxFnJe0qL;

	private double jJyxFssxaDH;

	private double SIBxFHmnuCC = 250.0;

	private double AgkxFUEkuho = 1.0;

	private bool pxfxFLhFk7R;

	private bool nTaxFCgxot6;

	private bool sfbxFiv0IN0 = true;

	private bool BhwxFeoJl11;

	private SteelBeamSectionKind F2mxFlI4BKp;

	private SteelBeamLoadPosition nSNxFM5mrUI;

	private string KPIxF9xiLWE = "SS400";

	private string hkxxFxSVs04 = "-- Tuy chinh (nhap tay) --";

	private string JCfxFmo4IQq = "Nhap tay";

	private string F3CxFjyU1CL = string.Empty;

	private double BCPxFN5fBEn;

	private string zxBxFcEDo7u = "ULS_1";

	[CompilerGenerated]
	private readonly ObservableCollection<string> kIQxFTYaM5N = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly Dictionary<string, SteelBeamComboForce> Re0xF3IV8BY = new Dictionary<string, SteelBeamComboForce>(StringComparer.OrdinalIgnoreCase);

	private double nsgxFZEE7CI;

	private double qNhxFPl48e4;

	private static object tbbyfE6ZBil5e1HtjPfW;

	public ObservableCollection<string> AvailableCombos
	{
		[CompilerGenerated]
		get
		{
			return kIQxFTYaM5N;
		}
	}

	public Dictionary<string, SteelBeamComboForce> ComboForcesDict
	{
		[CompilerGenerated]
		get
		{
			return Re0xF3IV8BY;
		}
	}

	public string BeamName
	{
		get
		{
			return eSPxAOYLxEG;
		}
		set
		{
			Set(ref eSPxAOYLxEG, value, "BeamName");
		}
	}

	public string FrameLabel
	{
		get
		{
			return F3CxFjyU1CL;
		}
		set
		{
			Set(ref F3CxFjyU1CL, value, "FrameLabel");
		}
	}

	public double StationM
	{
		get
		{
			return BCPxFN5fBEn;
		}
		set
		{
			Set(ref BCPxFN5fBEn, value, "StationM");
		}
	}

	public string ComboName
	{
		get
		{
			return zxBxFcEDo7u;
		}
		set
		{
			if (Set(ref zxBxFcEDo7u, value, "ComboName") && !string.IsNullOrWhiteSpace(value) && ComboForcesDict.TryGetValue(value, out var value2))
			{
				AxialForceKn = value2.AxialForceKn;
				ShearForceKn = value2.ShearForceKn;
				MajorMomentKnm = value2.MajorMomentKnm;
				MinorMomentKnm = value2.MinorMomentKnm;
				BimomentKnm2 = value2.BimomentKnm2;
				StationM = value2.StationM;
			}
		}
	}

	public long ElementId
	{
		get
		{
			return zQyxAqYt4Kc;
		}
		set
		{
			Set(ref zQyxAqYt4Kc, value, "ElementId");
		}
	}

	public string MaterialPresetName
	{
		get
		{
			return KPIxF9xiLWE;
		}
		set
		{
			Set(ref KPIxF9xiLWE, value, "MaterialPresetName");
		}
	}

	public string SectionPresetName
	{
		get
		{
			return hkxxFxSVs04;
		}
		set
		{
			Set(ref hkxxFxSVs04, value, "SectionPresetName");
		}
	}

	public string SourceKind
	{
		get
		{
			return JCfxFmo4IQq;
		}
		set
		{
			Set(ref JCfxFmo4IQq, value, "SourceKind");
		}
	}

	public double HeightMm
	{
		get
		{
			return rpSxAgm3lCH;
		}
		set
		{
			Set(ref rpSxAgm3lCH, value, "HeightMm");
		}
	}

	public double HeightMmStart
	{
		get
		{
			if (!(nsgxFZEE7CI <= 0.0))
			{
				return nsgxFZEE7CI;
			}
			return rpSxAgm3lCH;
		}
		set
		{
			Set(ref nsgxFZEE7CI, value, "HeightMmStart");
		}
	}

	public double HeightMmEnd
	{
		get
		{
			if (!(qNhxFPl48e4 <= 0.0))
			{
				return qNhxFPl48e4;
			}
			return rpSxAgm3lCH;
		}
		set
		{
			Set(ref qNhxFPl48e4, value, "HeightMmEnd");
		}
	}

	public double FlangeWidthMm
	{
		get
		{
			return m3RxAal71bo;
		}
		set
		{
			Set(ref m3RxAal71bo, value, "FlangeWidthMm");
		}
	}

	public double WebThicknessMm
	{
		get
		{
			return PhLxAK0AsvT;
		}
		set
		{
			Set(ref PhLxAK0AsvT, value, "WebThicknessMm");
		}
	}

	public double FlangeThicknessMm
	{
		get
		{
			return f2TxAEqZ5kw;
		}
		set
		{
			Set(ref f2TxAEqZ5kw, value, "FlangeThicknessMm");
		}
	}

	public double SpanM
	{
		get
		{
			return OBNxA4q3Ojl;
		}
		set
		{
			Set(ref OBNxA4q3Ojl, value, "SpanM");
		}
	}

	public double EffectiveLengthM
	{
		get
		{
			return J9hxAorc7S1;
		}
		set
		{
			Set(ref J9hxAorc7S1, value, "EffectiveLengthM");
		}
	}

	public double FyMpa
	{
		get
		{
			return QY8xAkc20Ax;
		}
		set
		{
			Set(ref QY8xAkc20Ax, value, "FyMpa");
		}
	}

	public double ElasticModulusMpa
	{
		get
		{
			return iPxxAAXjJq8;
		}
		set
		{
			Set(ref iPxxAAXjJq8, value, "ElasticModulusMpa");
		}
	}

	public double GammaM
	{
		get
		{
			return q7xxAFFMZE4;
		}
		set
		{
			Set(ref q7xxAFFMZE4, value, "GammaM");
		}
	}

	public double GammaC
	{
		get
		{
			return kAlxAY6GYsh;
		}
		set
		{
			Set(ref kAlxAY6GYsh, value, "GammaC");
		}
	}

	public double AxialForceKn
	{
		get
		{
			return JPXxAdaMfjp;
		}
		set
		{
			Set(ref JPXxAdaMfjp, value, "AxialForceKn");
		}
	}

	public double ShearForceKn
	{
		get
		{
			return vbuxAplKxQq;
		}
		set
		{
			Set(ref vbuxAplKxQq, value, "ShearForceKn");
		}
	}

	public double MajorMomentKnm
	{
		get
		{
			return E7OxAt5RaDN;
		}
		set
		{
			Set(ref E7OxAt5RaDN, value, "MajorMomentKnm");
		}
	}

	public double MinorMomentKnm
	{
		get
		{
			return Cf6xAzQ9njQ;
		}
		set
		{
			Set(ref Cf6xAzQ9njQ, value, "MinorMomentKnm");
		}
	}

	public double BimomentKnm2
	{
		get
		{
			return XFuxFVSRFnt;
		}
		set
		{
			Set(ref XFuxFVSRFnt, value, "BimomentKnm2");
		}
	}

	public double LocalStressMpa
	{
		get
		{
			return LXgxFnJe0qL;
		}
		set
		{
			Set(ref LXgxFnJe0qL, value, "LocalStressMpa");
		}
	}

	public double ServiceUniformLoadKnM
	{
		get
		{
			return jJyxFssxaDH;
		}
		set
		{
			Set(ref jJyxFssxaDH, value, "ServiceUniformLoadKnM");
		}
	}

	public double DeflectionLimitRatio
	{
		get
		{
			return SIBxFHmnuCC;
		}
		set
		{
			Set(ref SIBxFHmnuCC, value, "DeflectionLimitRatio");
		}
	}

	public double Psi
	{
		get
		{
			return AgkxFUEkuho;
		}
		set
		{
			Set(ref AgkxFUEkuho, value, "Psi");
		}
	}

	public bool ContinuousCompressionFlangeRestraint
	{
		get
		{
			return pxfxFLhFk7R;
		}
		set
		{
			Set(ref pxfxFLhFk7R, value, "ContinuousCompressionFlangeRestraint");
		}
	}

	public bool HasConcentratedLocalStress
	{
		get
		{
			return nTaxFCgxot6;
		}
		set
		{
			Set(ref nTaxFCgxot6, value, "HasConcentratedLocalStress");
		}
	}

	public bool DoubleSidedFlangeWeld
	{
		get
		{
			return sfbxFiv0IN0;
		}
		set
		{
			Set(ref sfbxFiv0IN0, value, "DoubleSidedFlangeWeld");
		}
	}

	public bool WebStiffenerRequirementsVerified
	{
		get
		{
			return BhwxFeoJl11;
		}
		set
		{
			Set(ref BhwxFeoJl11, value, "WebStiffenerRequirementsVerified");
		}
	}

	public SteelBeamSectionKind SectionKind
	{
		get
		{
			return F2mxFlI4BKp;
		}
		set
		{
			Set(ref F2mxFlI4BKp, value, "SectionKind");
		}
	}

	public SteelBeamLoadPosition LoadPosition
	{
		get
		{
			return nSNxFM5mrUI;
		}
		set
		{
			Set(ref nSNxFM5mrUI, value, "LoadPosition");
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

	internal static bool P8JIvT6ZGclkPdYWJ5Ft()
	{
		return tbbyfE6ZBil5e1HtjPfW == null;
	}
}
