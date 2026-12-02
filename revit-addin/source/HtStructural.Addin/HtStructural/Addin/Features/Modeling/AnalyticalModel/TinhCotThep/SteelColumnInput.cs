using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThep;

public sealed class SteelColumnInput : INotifyPropertyChanged
{
	private string EMBxNQIOdyK = "C1";

	private string WcSxN6IFIt9 = "Base to Level 1";

	private string HnOxNrJ5r7t = "ULS_MAX";

	private double xPlxNXZQ6MX = 8.66;

	private double uXkxN0xatFM = 8.66;

	private string mWWxN2QYv2F = "Vát PEB 528~1528x300x10x14";

	private SteelColumnShapeType XvVxNfyPPpm;

	private bool dEOxNIIulVT = true;

	private double NgvxNy7o97M = 528.0;

	private double jLMxNSEDEeF = 1528.0;

	private double yyaxNWmsipv = 1369.0;

	private double xjsxN82CKqw = 300.0;

	private double kEvxN5MeprR = 10.0;

	private double nEixNuPFMVa = 14.0;

	private double MpnxN1jMHxY = 19.47;

	private double xXDxN7fAi3r = 2.0;

	private double BKcxNOo5uxk = 285.6;

	private double QEGxNqHF1WI = 297.9;

	private double nsWxNgYoXM5 = 2186.6;

	private double hDsxNaB6ThU;

	private double WWAxNKGTixA;

	private double S2LxNEnvUYC;

	private double FcOxN4oL03G;

	private bool FY7xNoHGnAw;

	[CompilerGenerated]
	private string tTDxNkJKg4l = string.Empty;

	private string MqgxNAmC2y8 = "CCT38";

	private double l3QxNFDlTTE = 240.0;

	private double eptxNYZ42X8 = 206000.0;

	private double m5uxNd4URuc = 1.05;

	private double wDjxNpGV18G = 0.95;

	private static object QHitFG6eb8BZshuKUYJQ;

	public bool BracingConditionsVerified
	{
		get
		{
			return FY7xNoHGnAw;
		}
		set
		{
			FY7xNoHGnAw = value;
			sWCxNwDG2kv("BracingConditionsVerified");
		}
	}

	public double MinorShearForceKn
	{
		get
		{
			return S2LxNEnvUYC;
		}
		set
		{
			S2LxNEnvUYC = value;
			sWCxNwDG2kv("MinorShearForceKn");
		}
	}

	public double TorsionKnm
	{
		get
		{
			return FcOxN4oL03G;
		}
		set
		{
			FcOxN4oL03G = value;
			sWCxNwDG2kv("TorsionKnm");
		}
	}

	public string ResultStep
	{
		[CompilerGenerated]
		get
		{
			return tTDxNkJKg4l;
		}
		[CompilerGenerated]
		set
		{
			tTDxNkJKg4l = value;
		}
	}

	public string ColumnName
	{
		get
		{
			return EMBxNQIOdyK;
		}
		set
		{
			EMBxNQIOdyK = value;
			sWCxNwDG2kv("ColumnName");
		}
	}

	public string Story
	{
		get
		{
			return WcSxN6IFIt9;
		}
		set
		{
			WcSxN6IFIt9 = value;
			sWCxNwDG2kv("Story");
		}
	}

	public string ComboName
	{
		get
		{
			return HnOxNrJ5r7t;
		}
		set
		{
			HnOxNrJ5r7t = value;
			sWCxNwDG2kv("ComboName");
		}
	}

	public double StationM
	{
		get
		{
			return xPlxNXZQ6MX;
		}
		set
		{
			xPlxNXZQ6MX = value;
			sWCxNwDG2kv("StationM");
		}
	}

	public double ColumnHeightM
	{
		get
		{
			return uXkxN0xatFM;
		}
		set
		{
			uXkxN0xatFM = value;
			sWCxNwDG2kv("ColumnHeightM");
		}
	}

	public string SectionPresetName
	{
		get
		{
			return mWWxN2QYv2F;
		}
		set
		{
			mWWxN2QYv2F = value;
			sWCxNwDG2kv("SectionPresetName");
		}
	}

	public SteelColumnShapeType ShapeType
	{
		get
		{
			return XvVxNfyPPpm;
		}
		set
		{
			if (XvVxNfyPPpm == value)
			{
				return;
			}
			XvVxNfyPPpm = value;
			if (XvVxNfyPPpm != SteelColumnShapeType.IShape)
			{
				dEOxNIIulVT = false;
				jLMxNSEDEeF = NgvxNy7o97M;
				yyaxNWmsipv = NgvxNy7o97M;
				if (XvVxNfyPPpm == SteelColumnShapeType.PipeShape)
				{
					xjsxN82CKqw = NgvxNy7o97M;
					nEixNuPFMVa = kEvxN5MeprR;
				}
				sWCxNwDG2kv("IsTapered");
				sWCxNwDG2kv("HeightTopMm");
				sWCxNwDG2kv("HeightCheckMm");
				sWCxNwDG2kv("FlangeWidthMm");
				sWCxNwDG2kv("FlangeThicknessMm");
			}
			sWCxNwDG2kv("ShapeType");
			sWCxNwDG2kv("IsIShape");
			sWCxNwDG2kv("IsBoxShape");
			sWCxNwDG2kv("IsPipeShape");
			sWCxNwDG2kv("ShapeDisplayName");
			sWCxNwDG2kv("BoxHeightMm");
			sWCxNwDG2kv("BoxWidthMm");
			sWCxNwDG2kv("PipeDiameterMm");
			sWCxNwDG2kv("PipeThicknessMm");
		}
	}

	public bool IsIShape => XvVxNfyPPpm == SteelColumnShapeType.IShape;

	public bool IsBoxShape => XvVxNfyPPpm == SteelColumnShapeType.BoxShape;

	public bool IsPipeShape => XvVxNfyPPpm == SteelColumnShapeType.PipeShape;

	public string ShapeDisplayName => XvVxNfyPPpm switch
	{
		SteelColumnShapeType.BoxShape => "Thép Hộp (RHS/SHS)", 
		SteelColumnShapeType.PipeShape => "Thép Ống (CHS)", 
		_ => "Chữ I / H", 
	};

	public double BoxHeightMm
	{
		get
		{
			return NgvxNy7o97M;
		}
		set
		{
			NgvxNy7o97M = value;
			jLMxNSEDEeF = value;
			yyaxNWmsipv = value;
			sWCxNwDG2kv("BoxHeightMm");
			sWCxNwDG2kv("HeightBaseMm");
			sWCxNwDG2kv("HeightTopMm");
			sWCxNwDG2kv("HeightCheckMm");
		}
	}

	public double BoxWidthMm
	{
		get
		{
			return xjsxN82CKqw;
		}
		set
		{
			xjsxN82CKqw = value;
			sWCxNwDG2kv("BoxWidthMm");
			sWCxNwDG2kv("FlangeWidthMm");
		}
	}

	public double PipeDiameterMm
	{
		get
		{
			return NgvxNy7o97M;
		}
		set
		{
			NgvxNy7o97M = value;
			jLMxNSEDEeF = value;
			yyaxNWmsipv = value;
			xjsxN82CKqw = value;
			sWCxNwDG2kv("PipeDiameterMm");
			sWCxNwDG2kv("HeightBaseMm");
			sWCxNwDG2kv("HeightTopMm");
			sWCxNwDG2kv("HeightCheckMm");
			sWCxNwDG2kv("FlangeWidthMm");
		}
	}

	public double PipeThicknessMm
	{
		get
		{
			return kEvxN5MeprR;
		}
		set
		{
			kEvxN5MeprR = value;
			nEixNuPFMVa = value;
			sWCxNwDG2kv("PipeThicknessMm");
			sWCxNwDG2kv("WebThicknessMm");
			sWCxNwDG2kv("FlangeThicknessMm");
		}
	}

	public bool IsTapered
	{
		get
		{
			return dEOxNIIulVT;
		}
		set
		{
			dEOxNIIulVT = value;
			sWCxNwDG2kv("IsTapered");
		}
	}

	public double HeightBaseMm
	{
		get
		{
			return NgvxNy7o97M;
		}
		set
		{
			NgvxNy7o97M = value;
			if (!dEOxNIIulVT)
			{
				jLMxNSEDEeF = value;
				yyaxNWmsipv = value;
				sWCxNwDG2kv("HeightTopMm");
				sWCxNwDG2kv("HeightCheckMm");
			}
			sWCxNwDG2kv("HeightBaseMm");
		}
	}

	public double HeightTopMm
	{
		get
		{
			return jLMxNSEDEeF;
		}
		set
		{
			jLMxNSEDEeF = value;
			if (!dEOxNIIulVT)
			{
				NgvxNy7o97M = value;
				yyaxNWmsipv = value;
				sWCxNwDG2kv("HeightBaseMm");
				sWCxNwDG2kv("HeightCheckMm");
			}
			sWCxNwDG2kv("HeightTopMm");
		}
	}

	public double HeightCheckMm
	{
		get
		{
			return yyaxNWmsipv;
		}
		set
		{
			yyaxNWmsipv = value;
			sWCxNwDG2kv("HeightCheckMm");
		}
	}

	public double FlangeWidthMm
	{
		get
		{
			return xjsxN82CKqw;
		}
		set
		{
			xjsxN82CKqw = value;
			sWCxNwDG2kv("FlangeWidthMm");
		}
	}

	public double WebThicknessMm
	{
		get
		{
			return kEvxN5MeprR;
		}
		set
		{
			kEvxN5MeprR = value;
			sWCxNwDG2kv("WebThicknessMm");
		}
	}

	public double FlangeThicknessMm
	{
		get
		{
			return nEixNuPFMVa;
		}
		set
		{
			nEixNuPFMVa = value;
			sWCxNwDG2kv("FlangeThicknessMm");
		}
	}

	public double EffectiveLengthInPlaneM
	{
		get
		{
			return MpnxN1jMHxY;
		}
		set
		{
			MpnxN1jMHxY = value;
			sWCxNwDG2kv("EffectiveLengthInPlaneM");
		}
	}

	public double EffectiveLengthOutOfPlaneM
	{
		get
		{
			return xXDxN7fAi3r;
		}
		set
		{
			xXDxN7fAi3r = value;
			sWCxNwDG2kv("EffectiveLengthOutOfPlaneM");
		}
	}

	public double AxialForceKn
	{
		get
		{
			return BKcxNOo5uxk;
		}
		set
		{
			BKcxNOo5uxk = value;
			sWCxNwDG2kv("AxialForceKn");
		}
	}

	public double ShearForceKn
	{
		get
		{
			return QEGxNqHF1WI;
		}
		set
		{
			QEGxNqHF1WI = value;
			sWCxNwDG2kv("ShearForceKn");
		}
	}

	public double MajorMomentKnm
	{
		get
		{
			return nsWxNgYoXM5;
		}
		set
		{
			nsWxNgYoXM5 = value;
			sWCxNwDG2kv("MajorMomentKnm");
		}
	}

	public double MinorMomentKnm
	{
		get
		{
			return hDsxNaB6ThU;
		}
		set
		{
			hDsxNaB6ThU = value;
			sWCxNwDG2kv("MinorMomentKnm");
		}
	}

	public double BimomentKnm2
	{
		get
		{
			return WWAxNKGTixA;
		}
		set
		{
			WWAxNKGTixA = value;
			sWCxNwDG2kv("BimomentKnm2");
		}
	}

	public string MaterialPresetName
	{
		get
		{
			return MqgxNAmC2y8;
		}
		set
		{
			MqgxNAmC2y8 = value;
			sWCxNwDG2kv("MaterialPresetName");
		}
	}

	public double FyMpa
	{
		get
		{
			return l3QxNFDlTTE;
		}
		set
		{
			l3QxNFDlTTE = value;
			sWCxNwDG2kv("FyMpa");
		}
	}

	public double ElasticModulusMpa
	{
		get
		{
			return eptxNYZ42X8;
		}
		set
		{
			eptxNYZ42X8 = value;
			sWCxNwDG2kv("ElasticModulusMpa");
		}
	}

	public double GammaM
	{
		get
		{
			return m5uxNd4URuc;
		}
		set
		{
			m5uxNd4URuc = value;
			sWCxNwDG2kv("GammaM");
		}
	}

	public double GammaC
	{
		get
		{
			return wDjxNpGV18G;
		}
		set
		{
			wDjxNpGV18G = value;
			sWCxNwDG2kv("GammaC");
		}
	}

	public string SectionText
	{
		get
		{
			if (ShapeType != SteelColumnShapeType.PipeShape)
			{
				if (ShapeType != SteelColumnShapeType.BoxShape)
				{
					if (IsTapered)
					{
						return $"H{HeightBaseMm:0}~{HeightTopMm:0}x{FlangeWidthMm:0}x{WebThicknessMm:0.##}x{FlangeThicknessMm:0.##}";
					}
					return $"H{HeightCheckMm:0}x{FlangeWidthMm:0}x{WebThicknessMm:0.##}x{FlangeThicknessMm:0.##}";
				}
				double value = ((!(HeightCheckMm <= 0.0)) ? HeightCheckMm : HeightBaseMm);
				double flangeWidthMm = FlangeWidthMm;
				double webThicknessMm = WebThicknessMm;
				double flangeThicknessMm = FlangeThicknessMm;
				if (!(Math.Abs(webThicknessMm - flangeThicknessMm) >= 0.01))
				{
					return $"BOX {value:0}x{flangeWidthMm:0}x{webThicknessMm:0.##}";
				}
				return $"BOX {value:0}x{flangeWidthMm:0}x{webThicknessMm:0.##}x{flangeThicknessMm:0.##}";
			}
			double value2 = ((HeightCheckMm <= 0.0) ? HeightBaseMm : HeightCheckMm);
			double value3 = ((!(WebThicknessMm <= 0.0)) ? WebThicknessMm : FlangeThicknessMm);
			return $"Ø{value2:0.#}x{value3:0.##}";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void sWCxNwDG2kv([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool KID81f6evZPfQneKIrWh()
	{
		return QHitFG6eb8BZshuKUYJQ == null;
	}
}
