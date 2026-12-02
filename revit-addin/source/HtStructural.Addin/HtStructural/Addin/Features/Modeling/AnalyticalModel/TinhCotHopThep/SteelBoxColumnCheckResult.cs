using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;

public sealed class SteelBoxColumnCheckResult
{
	[CompilerGenerated]
	private bool WD19lWjmifu;

	[CompilerGenerated]
	private double aLf9l8a1sMp;

	[CompilerGenerated]
	private string Jx69l57XS9U = string.Empty;

	[CompilerGenerated]
	private List<SteelBoxCheckItem> MSA9lu8AsRu = new List<SteelBoxCheckItem>();

	[CompilerGenerated]
	private List<SteelBoxCalcStep> udn9l11Z0p4 = new List<SteelBoxCalcStep>();

	[CompilerGenerated]
	private BoxSectionProperties wYO9l7KtesS = new BoxSectionProperties();

	[CompilerGenerated]
	private List<string> JaP9lOP1ZL3 = new List<string>();

	[CompilerGenerated]
	private string YrQ9lqdCdg8 = string.Empty;

	[CompilerGenerated]
	private double APb9lggXBx1 = 1.4;

	[CompilerGenerated]
	private double HwD9laQv8gw = 1.47;

	[CompilerGenerated]
	private double rtH9lKIeraZ;

	[CompilerGenerated]
	private double VVR9lECLNxW;

	[CompilerGenerated]
	private double Cfd9l4Qu8pj;

	[CompilerGenerated]
	private double vQa9logUrsV;

	[CompilerGenerated]
	private double hI89lk6Y9Vg;

	[CompilerGenerated]
	private double T999lAdlqRJ;

	[CompilerGenerated]
	private double QoO9lF6AIwV;

	[CompilerGenerated]
	private double k709lYZ584K;

	[CompilerGenerated]
	private double nDB9ldttEmk;

	[CompilerGenerated]
	private double MEP9lpydoe7;

	[CompilerGenerated]
	private double eXV9lt0xJ3K;

	[CompilerGenerated]
	private double prB9lzhMBQX;

	[CompilerGenerated]
	private double zqJ9MVgbCNV;

	[CompilerGenerated]
	private double ItT9MnwC3Hi;

	[CompilerGenerated]
	private double e5H9MsuTNLg;

	[CompilerGenerated]
	private double w089MH9eJ7O;

	[CompilerGenerated]
	private double i2o9MUgfFeS;

	private static object m4YESvQFclsvnieBSXRY;

	public bool IsPassed
	{
		[CompilerGenerated]
		get
		{
			return WD19lWjmifu;
		}
		[CompilerGenerated]
		set
		{
			WD19lWjmifu = value;
		}
	}

	public string OverallText
	{
		get
		{
			if (!IsPassed)
			{
				return "KHONG DAT";
			}
			return "DAT YEU CAU";
		}
	}

	public double MaxRatio
	{
		[CompilerGenerated]
		get
		{
			return aLf9l8a1sMp;
		}
		[CompilerGenerated]
		set
		{
			aLf9l8a1sMp = value;
		}
	}

	public string MaxRatioPercent => $"{MaxRatio * 100.0:F1}%";

	public string MaxRatioCheckName
	{
		[CompilerGenerated]
		get
		{
			return Jx69l57XS9U;
		}
		[CompilerGenerated]
		set
		{
			Jx69l57XS9U = value;
		}
	}

	public List<SteelBoxCheckItem> Checks
	{
		[CompilerGenerated]
		get
		{
			return MSA9lu8AsRu;
		}
		[CompilerGenerated]
		set
		{
			MSA9lu8AsRu = value;
		}
	}

	public List<SteelBoxCalcStep> Steps
	{
		[CompilerGenerated]
		get
		{
			return udn9l11Z0p4;
		}
		[CompilerGenerated]
		set
		{
			udn9l11Z0p4 = value;
		}
	}

	public BoxSectionProperties SectionProperties
	{
		[CompilerGenerated]
		get
		{
			return wYO9l7KtesS;
		}
		[CompilerGenerated]
		set
		{
			wYO9l7KtesS = value;
		}
	}

	public List<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return JaP9lOP1ZL3;
		}
		[CompilerGenerated]
		set
		{
			JaP9lOP1ZL3 = value;
		}
	}

	public string FullExplanationText
	{
		[CompilerGenerated]
		get
		{
			return YrQ9lqdCdg8;
		}
		[CompilerGenerated]
		set
		{
			YrQ9lqdCdg8 = value;
		}
	}

	public double Cx
	{
		[CompilerGenerated]
		get
		{
			return APb9lggXBx1;
		}
		[CompilerGenerated]
		set
		{
			APb9lggXBx1 = value;
		}
	}

	public double Cy
	{
		[CompilerGenerated]
		get
		{
			return HwD9laQv8gw;
		}
		[CompilerGenerated]
		set
		{
			HwD9laQv8gw = value;
		}
	}

	public double NRatio
	{
		[CompilerGenerated]
		get
		{
			return rtH9lKIeraZ;
		}
		[CompilerGenerated]
		set
		{
			rtH9lKIeraZ = value;
		}
	}

	public double LamX
	{
		[CompilerGenerated]
		get
		{
			return VVR9lECLNxW;
		}
		[CompilerGenerated]
		set
		{
			VVR9lECLNxW = value;
		}
	}

	public double LamBarX
	{
		[CompilerGenerated]
		get
		{
			return Cfd9l4Qu8pj;
		}
		[CompilerGenerated]
		set
		{
			Cfd9l4Qu8pj = value;
		}
	}

	public double LamY
	{
		[CompilerGenerated]
		get
		{
			return vQa9logUrsV;
		}
		[CompilerGenerated]
		set
		{
			vQa9logUrsV = value;
		}
	}

	public double LamBarY
	{
		[CompilerGenerated]
		get
		{
			return hI89lk6Y9Vg;
		}
		[CompilerGenerated]
		set
		{
			hI89lk6Y9Vg = value;
		}
	}

	public double MxRelative
	{
		[CompilerGenerated]
		get
		{
			return T999lAdlqRJ;
		}
		[CompilerGenerated]
		set
		{
			T999lAdlqRJ = value;
		}
	}

	public double MyRelative
	{
		[CompilerGenerated]
		get
		{
			return QoO9lF6AIwV;
		}
		[CompilerGenerated]
		set
		{
			QoO9lF6AIwV = value;
		}
	}

	public double EtaX
	{
		[CompilerGenerated]
		get
		{
			return k709lYZ584K;
		}
		[CompilerGenerated]
		set
		{
			k709lYZ584K = value;
		}
	}

	public double EtaY
	{
		[CompilerGenerated]
		get
		{
			return nDB9ldttEmk;
		}
		[CompilerGenerated]
		set
		{
			nDB9ldttEmk = value;
		}
	}

	public double MefX
	{
		[CompilerGenerated]
		get
		{
			return MEP9lpydoe7;
		}
		[CompilerGenerated]
		set
		{
			MEP9lpydoe7 = value;
		}
	}

	public double MefY
	{
		[CompilerGenerated]
		get
		{
			return eXV9lt0xJ3K;
		}
		[CompilerGenerated]
		set
		{
			eXV9lt0xJ3K = value;
		}
	}

	public double PhiEx
	{
		[CompilerGenerated]
		get
		{
			return prB9lzhMBQX;
		}
		[CompilerGenerated]
		set
		{
			prB9lzhMBQX = value;
		}
	}

	public double PhiEy
	{
		[CompilerGenerated]
		get
		{
			return zqJ9MVgbCNV;
		}
		[CompilerGenerated]
		set
		{
			zqJ9MVgbCNV = value;
		}
	}

	public double LamBarW
	{
		[CompilerGenerated]
		get
		{
			return ItT9MnwC3Hi;
		}
		[CompilerGenerated]
		set
		{
			ItT9MnwC3Hi = value;
		}
	}

	public double LamBarUw
	{
		[CompilerGenerated]
		get
		{
			return e5H9MsuTNLg;
		}
		[CompilerGenerated]
		set
		{
			e5H9MsuTNLg = value;
		}
	}

	public double LamBarF
	{
		[CompilerGenerated]
		get
		{
			return w089MH9eJ7O;
		}
		[CompilerGenerated]
		set
		{
			w089MH9eJ7O = value;
		}
	}

	public double LamBarUf
	{
		[CompilerGenerated]
		get
		{
			return i2o9MUgfFeS;
		}
		[CompilerGenerated]
		set
		{
			i2o9MUgfFeS = value;
		}
	}

	internal static bool UZbriqQFTZGLbiRE9Gt9()
	{
		return m4YESvQFclsvnieBSXRY == null;
	}
}
