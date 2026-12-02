using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public sealed class RectRebarZone
{
	[CompilerGenerated]
	private string cOWNirlqwDa = "Vùng chữ nhật";

	[CompilerGenerated]
	private double fGONiXgL5ql;

	[CompilerGenerated]
	private double xjkNi0Wcb1I;

	[CompilerGenerated]
	private double DtENi2Q6O3a;

	[CompilerGenerated]
	private double JMUNifmUteG;

	[CompilerGenerated]
	private int oyUNiICpdnl;

	[CompilerGenerated]
	private bool wJvNiyJuZ51;

	[CompilerGenerated]
	private double rtoNiSR0drB = 16.0;

	[CompilerGenerated]
	private double NloNiW8SiIS = 150.0;

	[CompilerGenerated]
	private int R4dNi8hRx0t = 8;

	[CompilerGenerated]
	private int zNqNi54ip3b = 2;

	[CompilerGenerated]
	private int alpNiui2Cs2 = 3;

	[CompilerGenerated]
	private double hF1Ni131Ath = 300.0;

	[CompilerGenerated]
	private double AeFNi71WDnV = 300.0;

	[CompilerGenerated]
	private double jXXNiOPEqDK = 20.0;

	[CompilerGenerated]
	private double rKaNiqPtNJw = 20.0;

	[CompilerGenerated]
	private double hyANigxuqY0 = 100.0;

	[CompilerGenerated]
	private double YIANiasx2AT = 100.0;

	[CompilerGenerated]
	private double CRsNiK5MYqY = 12.0;

	[CompilerGenerated]
	private double EsbNiElZojZ = 200.0;

	private static object T89OLg6qEjxPhXqfSKi1;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return cOWNirlqwDa;
		}
		[CompilerGenerated]
		set
		{
			cOWNirlqwDa = value;
		}
	}

	public double MinX
	{
		[CompilerGenerated]
		get
		{
			return fGONiXgL5ql;
		}
		[CompilerGenerated]
		set
		{
			fGONiXgL5ql = value;
		}
	}

	public double MinY
	{
		[CompilerGenerated]
		get
		{
			return xjkNi0Wcb1I;
		}
		[CompilerGenerated]
		set
		{
			xjkNi0Wcb1I = value;
		}
	}

	public double MaxX
	{
		[CompilerGenerated]
		get
		{
			return DtENi2Q6O3a;
		}
		[CompilerGenerated]
		set
		{
			DtENi2Q6O3a = value;
		}
	}

	public double MaxY
	{
		[CompilerGenerated]
		get
		{
			return JMUNifmUteG;
		}
		[CompilerGenerated]
		set
		{
			JMUNifmUteG = value;
		}
	}

	public int Mode
	{
		[CompilerGenerated]
		get
		{
			return oyUNiICpdnl;
		}
		[CompilerGenerated]
		set
		{
			oyUNiICpdnl = value;
		}
	}

	public bool AlongY
	{
		[CompilerGenerated]
		get
		{
			return wJvNiyJuZ51;
		}
		[CompilerGenerated]
		set
		{
			wJvNiyJuZ51 = value;
		}
	}

	public double Diameter
	{
		[CompilerGenerated]
		get
		{
			return rtoNiSR0drB;
		}
		[CompilerGenerated]
		set
		{
			rtoNiSR0drB = value;
		}
	}

	public double Spacing
	{
		[CompilerGenerated]
		get
		{
			return NloNiW8SiIS;
		}
		[CompilerGenerated]
		set
		{
			NloNiW8SiIS = value;
		}
	}

	public int AlongCount
	{
		[CompilerGenerated]
		get
		{
			return R4dNi8hRx0t;
		}
		[CompilerGenerated]
		set
		{
			R4dNi8hRx0t = value;
		}
	}

	public int AcrossCount
	{
		[CompilerGenerated]
		get
		{
			return zNqNi54ip3b;
		}
		[CompilerGenerated]
		set
		{
			zNqNi54ip3b = value;
		}
	}

	public int Sides
	{
		[CompilerGenerated]
		get
		{
			return alpNiui2Cs2;
		}
		[CompilerGenerated]
		set
		{
			alpNiui2Cs2 = value;
		}
	}

	public double LeftLength
	{
		[CompilerGenerated]
		get
		{
			return hF1Ni131Ath;
		}
		[CompilerGenerated]
		set
		{
			hF1Ni131Ath = value;
		}
	}

	public double RightLength
	{
		[CompilerGenerated]
		get
		{
			return AeFNi71WDnV;
		}
		[CompilerGenerated]
		set
		{
			AeFNi71WDnV = value;
		}
	}

	public double LeftDiameter
	{
		[CompilerGenerated]
		get
		{
			return jXXNiOPEqDK;
		}
		[CompilerGenerated]
		set
		{
			jXXNiOPEqDK = value;
		}
	}

	public double RightDiameter
	{
		[CompilerGenerated]
		get
		{
			return rKaNiqPtNJw;
		}
		[CompilerGenerated]
		set
		{
			rKaNiqPtNJw = value;
		}
	}

	public double LeftSpacing
	{
		[CompilerGenerated]
		get
		{
			return hyANigxuqY0;
		}
		[CompilerGenerated]
		set
		{
			hyANigxuqY0 = value;
		}
	}

	public double RightSpacing
	{
		[CompilerGenerated]
		get
		{
			return YIANiasx2AT;
		}
		[CompilerGenerated]
		set
		{
			YIANiasx2AT = value;
		}
	}

	public double MidDiameter
	{
		[CompilerGenerated]
		get
		{
			return CRsNiK5MYqY;
		}
		[CompilerGenerated]
		set
		{
			CRsNiK5MYqY = value;
		}
	}

	public double MidSpacing
	{
		[CompilerGenerated]
		get
		{
			return EsbNiElZojZ;
		}
		[CompilerGenerated]
		set
		{
			EsbNiElZojZ = value;
		}
	}

	public string CacheKey => string.Join(",", new double[19]
	{
		MinX,
		MinY,
		MaxX,
		MaxY,
		Mode,
		AlongY ? 1 : 0,
		Diameter,
		Spacing,
		AlongCount,
		AcrossCount,
		Sides,
		LeftLength,
		RightLength,
		LeftDiameter,
		RightDiameter,
		LeftSpacing,
		RightSpacing,
		MidDiameter,
		MidSpacing
	}.Select(CanvasRebarLayout.F));

	public RectRebarZone UcVNi63ZdaZ()
	{
		return (RectRebarZone)MemberwiseClone();
	}

	public override string ToString()
	{
		string text = $"{Name} ({MaxX - MinX:0.#} × {MaxY - MinY:0.#}) — ";
		string text2;
		if (Mode != 0)
		{
			text2 = ((Mode != 1) ? "Biên + mid" : "Rải đều");
		}
		else
		{
			text2 = "Số cây theo cạnh";
		}
		return text + text2;
	}

	internal static bool oD4K0X6q4KUvK5MKu9mp()
	{
		return T89OLg6qEjxPhXqfSKi1 == null;
	}
}
