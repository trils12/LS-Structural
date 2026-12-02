using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

public sealed class SteelChannelBeamInput : INotifyPropertyChanged
{
	private string AYTx7VXll6H = "Dầm thép C";

	private long O1Jx7nSYdne;

	private double YeVx7sZrIdb = 200.0;

	private double Uhqx7HWQTbl = 80.0;

	private double IN8x7UiNXZE = 7.5;

	private double rPrx7L8BiUn = 11.0;

	private double tcEx7CS13Zu = 4.0;

	private double m47x7iWi71r = 1.0;

	private double XINx7emtvwc = 240.0;

	private double Ckix7lGjolL = 206000.0;

	private double Nkvx7MhI5bO = 1.05;

	private double BZ0x790W2V0 = 0.9;

	private double yp4x7xgcPgR;

	private double jw1x7mFK3qv = 15.0;

	private double PPjx7jhLFKB = 20.0;

	private double vyux7NZlOue;

	private double QjZx7cKP1UP;

	private double h3Vx7TeqDrk = 5.0;

	private double JXSx73kGOGM = 250.0;

	private bool KT9x7Zb5Klq;

	private SteelChannelBeamSectionKind bifx7Pwy7Qd;

	private SteelChannelBeamLoadPosition TIcx7R7cnFJ;

	private string tJ7x7JxPt95 = "CCT38";

	private string SiSx7DhjUdu = "C200x80x7.5x11";

	private string dRix7bKjhAu = "Nhap tay";

	private string s0ix7vyfW34 = string.Empty;

	private double pIvx7Bkd26R;

	private string vhgx7GvwRiW = "ULS_1";

	[CompilerGenerated]
	private readonly ObservableCollection<string> PmLx7hyfrRe = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly Dictionary<string, SteelChannelBeamComboForce> gpKx7wSfOxG = new Dictionary<string, SteelChannelBeamComboForce>(StringComparer.OrdinalIgnoreCase);

	internal static object vkO95l6c2WIVkOoW69hA;

	public ObservableCollection<string> AvailableCombos
	{
		[CompilerGenerated]
		get
		{
			return PmLx7hyfrRe;
		}
	}

	public Dictionary<string, SteelChannelBeamComboForce> ComboForcesDict
	{
		[CompilerGenerated]
		get
		{
			return gpKx7wSfOxG;
		}
	}

	public string BeamName
	{
		get
		{
			return AYTx7VXll6H;
		}
		set
		{
			Set(ref AYTx7VXll6H, value, "BeamName");
		}
	}

	public string FrameLabel
	{
		get
		{
			return s0ix7vyfW34;
		}
		set
		{
			Set(ref s0ix7vyfW34, value, "FrameLabel");
		}
	}

	public double StationM
	{
		get
		{
			return pIvx7Bkd26R;
		}
		set
		{
			Set(ref pIvx7Bkd26R, value, "StationM");
		}
	}

	public string ComboName
	{
		get
		{
			return vhgx7GvwRiW;
		}
		set
		{
			if (Set(ref vhgx7GvwRiW, value, "ComboName") && !string.IsNullOrWhiteSpace(value) && ComboForcesDict.TryGetValue(value, out var value2))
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
			return O1Jx7nSYdne;
		}
		set
		{
			Set(ref O1Jx7nSYdne, value, "ElementId");
		}
	}

	public string MaterialPresetName
	{
		get
		{
			return tJ7x7JxPt95;
		}
		set
		{
			Set(ref tJ7x7JxPt95, value, "MaterialPresetName");
		}
	}

	public string SectionPresetName
	{
		get
		{
			return SiSx7DhjUdu;
		}
		set
		{
			Set(ref SiSx7DhjUdu, value, "SectionPresetName");
		}
	}

	public string SourceKind
	{
		get
		{
			return dRix7bKjhAu;
		}
		set
		{
			Set(ref dRix7bKjhAu, value, "SourceKind");
		}
	}

	public double HeightMm
	{
		get
		{
			return YeVx7sZrIdb;
		}
		set
		{
			Set(ref YeVx7sZrIdb, value, "HeightMm");
		}
	}

	public double FlangeWidthMm
	{
		get
		{
			return Uhqx7HWQTbl;
		}
		set
		{
			Set(ref Uhqx7HWQTbl, value, "FlangeWidthMm");
		}
	}

	public double WebThicknessMm
	{
		get
		{
			return IN8x7UiNXZE;
		}
		set
		{
			Set(ref IN8x7UiNXZE, value, "WebThicknessMm");
		}
	}

	public double FlangeThicknessMm
	{
		get
		{
			return rPrx7L8BiUn;
		}
		set
		{
			Set(ref rPrx7L8BiUn, value, "FlangeThicknessMm");
		}
	}

	public double SpanM
	{
		get
		{
			return tcEx7CS13Zu;
		}
		set
		{
			Set(ref tcEx7CS13Zu, value, "SpanM");
		}
	}

	public double EffectiveLengthM
	{
		get
		{
			return m47x7iWi71r;
		}
		set
		{
			Set(ref m47x7iWi71r, value, "EffectiveLengthM");
		}
	}

	public double FyMpa
	{
		get
		{
			return XINx7emtvwc;
		}
		set
		{
			Set(ref XINx7emtvwc, value, "FyMpa");
		}
	}

	public double ElasticModulusMpa
	{
		get
		{
			return Ckix7lGjolL;
		}
		set
		{
			Set(ref Ckix7lGjolL, value, "ElasticModulusMpa");
		}
	}

	public double GammaM
	{
		get
		{
			return Nkvx7MhI5bO;
		}
		set
		{
			Set(ref Nkvx7MhI5bO, value, "GammaM");
		}
	}

	public double GammaC
	{
		get
		{
			return BZ0x790W2V0;
		}
		set
		{
			Set(ref BZ0x790W2V0, value, "GammaC");
		}
	}

	public double AxialForceKn
	{
		get
		{
			return yp4x7xgcPgR;
		}
		set
		{
			Set(ref yp4x7xgcPgR, value, "AxialForceKn");
		}
	}

	public double ShearForceKn
	{
		get
		{
			return jw1x7mFK3qv;
		}
		set
		{
			Set(ref jw1x7mFK3qv, value, "ShearForceKn");
		}
	}

	public double MajorMomentKnm
	{
		get
		{
			return PPjx7jhLFKB;
		}
		set
		{
			Set(ref PPjx7jhLFKB, value, "MajorMomentKnm");
		}
	}

	public double MinorMomentKnm
	{
		get
		{
			return vyux7NZlOue;
		}
		set
		{
			Set(ref vyux7NZlOue, value, "MinorMomentKnm");
		}
	}

	public double BimomentKnm2
	{
		get
		{
			return QjZx7cKP1UP;
		}
		set
		{
			Set(ref QjZx7cKP1UP, value, "BimomentKnm2");
		}
	}

	public double ServiceUniformLoadKnM
	{
		get
		{
			return h3Vx7TeqDrk;
		}
		set
		{
			Set(ref h3Vx7TeqDrk, value, "ServiceUniformLoadKnM");
		}
	}

	public double DeflectionLimitRatio
	{
		get
		{
			return JXSx73kGOGM;
		}
		set
		{
			Set(ref JXSx73kGOGM, value, "DeflectionLimitRatio");
		}
	}

	public bool ContinuousCompressionFlangeRestraint
	{
		get
		{
			return KT9x7Zb5Klq;
		}
		set
		{
			Set(ref KT9x7Zb5Klq, value, "ContinuousCompressionFlangeRestraint");
		}
	}

	public SteelChannelBeamSectionKind SectionKind
	{
		get
		{
			return bifx7Pwy7Qd;
		}
		set
		{
			Set(ref bifx7Pwy7Qd, value, "SectionKind");
		}
	}

	public SteelChannelBeamLoadPosition LoadPosition
	{
		get
		{
			return TIcx7R7cnFJ;
		}
		set
		{
			Set(ref TIcx7R7cnFJ, value, "LoadPosition");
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

	internal static bool hsthVP6cfykaaQKqUhcq()
	{
		return vkO95l6c2WIVkOoW69hA == null;
	}
}
