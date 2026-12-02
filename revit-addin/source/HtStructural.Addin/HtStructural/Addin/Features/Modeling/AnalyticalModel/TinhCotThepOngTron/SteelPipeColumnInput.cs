using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;

public sealed class SteelPipeColumnInput : INotifyPropertyChanged
{
	private string gn69C2ka4H1 = "C1";

	private string cFn9CfLIb7s = "Story 1";

	private string ipr9CII1wTP = "ULS_MAX";

	private double Qky9CyjRFCR = 3.0;

	private double iKU9CSuTJO9 = 3.0;

	private double BGY9CWBTm5s = 1.0;

	private double PDg9C8VVrnO = 2.0;

	private double Ys69C5tNyAM = 3.0;

	private double GEI9Cuvn68C = 6.0;

	private string JTC9C1gy1d1 = "CHS Ø273x6.35";

	private double yp09C7Td1VB = 273.0;

	private double G8u9COSgNhu = 6.35;

	private double v1C9CqqiFTI = -88.97;

	private double o2U9CgrGigE = 10.03;

	private double QPA9CaoLWFr = 4.11;

	private double ov89CKGyM43 = -22.5;

	private double LGP9CETgbVM = -54.99;

	private double X609C4jq4m3 = 0.23;

	private string mNa9CodgpCy = "SS400";

	private double Wtv9CkO0Hn3 = 245.0;

	private double tgo9CAfAqqv = 206000.0;

	private double ngh9CFfEOBP = 79000.0;

	private double Iiu9CYZ49hY = 1.05;

	private double GlD9CdbUulD = 0.95;

	internal static object UBbALOQAbDlfQATsdgaK;

	public string ColumnName
	{
		get
		{
			return gn69C2ka4H1;
		}
		set
		{
			gn69C2ka4H1 = value;
			fBw9C0B7u3k("ColumnName");
		}
	}

	public string Story
	{
		get
		{
			return cFn9CfLIb7s;
		}
		set
		{
			cFn9CfLIb7s = value;
			fBw9C0B7u3k("Story");
		}
	}

	public string ComboName
	{
		get
		{
			return ipr9CII1wTP;
		}
		set
		{
			ipr9CII1wTP = value;
			fBw9C0B7u3k("ComboName");
		}
	}

	public double StationM
	{
		get
		{
			return Qky9CyjRFCR;
		}
		set
		{
			Qky9CyjRFCR = value;
			fBw9C0B7u3k("StationM");
		}
	}

	public double ColumnHeightM
	{
		get
		{
			return iKU9CSuTJO9;
		}
		set
		{
			iKU9CSuTJO9 = value;
			fBw9C0B7u3k("ColumnHeightM");
			qNd9CXGi5fn();
		}
	}

	public double MuX
	{
		get
		{
			return BGY9CWBTm5s;
		}
		set
		{
			BGY9CWBTm5s = value;
			fBw9C0B7u3k("MuX");
			qNd9CXGi5fn();
		}
	}

	public double MuY
	{
		get
		{
			return PDg9C8VVrnO;
		}
		set
		{
			PDg9C8VVrnO = value;
			fBw9C0B7u3k("MuY");
			qNd9CXGi5fn();
		}
	}

	public double EffectiveLengthX_M
	{
		get
		{
			return Ys69C5tNyAM;
		}
		set
		{
			Ys69C5tNyAM = value;
			fBw9C0B7u3k("EffectiveLengthX_M");
		}
	}

	public double EffectiveLengthY_M
	{
		get
		{
			return GEI9Cuvn68C;
		}
		set
		{
			GEI9Cuvn68C = value;
			fBw9C0B7u3k("EffectiveLengthY_M");
		}
	}

	public string SectionPresetName
	{
		get
		{
			return JTC9C1gy1d1;
		}
		set
		{
			JTC9C1gy1d1 = value;
			fBw9C0B7u3k("SectionPresetName");
		}
	}

	public double OuterDiameterMm
	{
		get
		{
			return yp09C7Td1VB;
		}
		set
		{
			yp09C7Td1VB = value;
			fBw9C0B7u3k("OuterDiameterMm");
		}
	}

	public double WallThicknessMm
	{
		get
		{
			return G8u9COSgNhu;
		}
		set
		{
			G8u9COSgNhu = value;
			fBw9C0B7u3k("WallThicknessMm");
		}
	}

	public double AxialForceKn
	{
		get
		{
			return v1C9CqqiFTI;
		}
		set
		{
			v1C9CqqiFTI = value;
			fBw9C0B7u3k("AxialForceKn");
		}
	}

	public double ShearForceXKn
	{
		get
		{
			return o2U9CgrGigE;
		}
		set
		{
			o2U9CgrGigE = value;
			fBw9C0B7u3k("ShearForceXKn");
		}
	}

	public double ShearForceYKn
	{
		get
		{
			return QPA9CaoLWFr;
		}
		set
		{
			QPA9CaoLWFr = value;
			fBw9C0B7u3k("ShearForceYKn");
		}
	}

	public double MajorMomentKnm
	{
		get
		{
			return ov89CKGyM43;
		}
		set
		{
			ov89CKGyM43 = value;
			fBw9C0B7u3k("MajorMomentKnm");
		}
	}

	public double MinorMomentKnm
	{
		get
		{
			return LGP9CETgbVM;
		}
		set
		{
			LGP9CETgbVM = value;
			fBw9C0B7u3k("MinorMomentKnm");
		}
	}

	public double TorsionKnm
	{
		get
		{
			return X609C4jq4m3;
		}
		set
		{
			X609C4jq4m3 = value;
			fBw9C0B7u3k("TorsionKnm");
		}
	}

	public string MaterialPresetName
	{
		get
		{
			return mNa9CodgpCy;
		}
		set
		{
			mNa9CodgpCy = value;
			fBw9C0B7u3k("MaterialPresetName");
		}
	}

	public double FyMpa
	{
		get
		{
			return Wtv9CkO0Hn3;
		}
		set
		{
			Wtv9CkO0Hn3 = value;
			fBw9C0B7u3k("FyMpa");
		}
	}

	public double ElasticModulusMpa
	{
		get
		{
			return tgo9CAfAqqv;
		}
		set
		{
			tgo9CAfAqqv = value;
			fBw9C0B7u3k("ElasticModulusMpa");
		}
	}

	public double ShearModulusMpa
	{
		get
		{
			return ngh9CFfEOBP;
		}
		set
		{
			ngh9CFfEOBP = value;
			fBw9C0B7u3k("ShearModulusMpa");
		}
	}

	public double GammaM
	{
		get
		{
			return Iiu9CYZ49hY;
		}
		set
		{
			Iiu9CYZ49hY = value;
			fBw9C0B7u3k("GammaM");
		}
	}

	public double GammaC
	{
		get
		{
			return GlD9CdbUulD;
		}
		set
		{
			GlD9CdbUulD = value;
			fBw9C0B7u3k("GammaC");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void qNd9CXGi5fn()
	{
		Ys69C5tNyAM = Math.Round(iKU9CSuTJO9 * BGY9CWBTm5s, 2);
		GEI9Cuvn68C = Math.Round(iKU9CSuTJO9 * PDg9C8VVrnO, 2);
		fBw9C0B7u3k("EffectiveLengthX_M");
		fBw9C0B7u3k("EffectiveLengthY_M");
	}

	private void fBw9C0B7u3k([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool T6IECAQAvLi1rV6nhJEb()
	{
		return UBbALOQAbDlfQATsdgaK == null;
	}
}
