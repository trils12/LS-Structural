using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public sealed class PinnedBasePlatePanelResult
{
	[CompilerGenerated]
	private string FlYxWrAA9K2;

	[CompilerGenerated]
	private string gW1xWXy6cAu = "A";

	[CompilerGenerated]
	private string hLcxW0RbcLy = "Ke 3 canh";

	[CompilerGenerated]
	private PinnedBasePanelType Bq2xW2YxmXD;

	[CompilerGenerated]
	private double AWgxWfnrWvK;

	[CompilerGenerated]
	private double rRgxWIgQX8B;

	[CompilerGenerated]
	private double nwexWy9KbuM;

	[CompilerGenerated]
	private double VPKxWSDisAA;

	[CompilerGenerated]
	private double tKjxWWj7Dch;

	[CompilerGenerated]
	private double W3ExW8NDSCY;

	[CompilerGenerated]
	private string VbuxW5BAns5;

	[CompilerGenerated]
	private bool yO7xWu9JGlT;

	[CompilerGenerated]
	private string fppxW1rATnX;

	[CompilerGenerated]
	private double jhOxW7CHRlQ;

	[CompilerGenerated]
	private double Gc1xWO11lwR;

	[CompilerGenerated]
	private double PNjxWqvS7ia;

	[CompilerGenerated]
	private double yYWxWgEXagv;

	internal static object q51Wgc6N6PS557fEbVsP;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return FlYxWrAA9K2;
		}
		[CompilerGenerated]
		set
		{
			FlYxWrAA9K2 = value;
		}
	}

	public string ShortCode
	{
		[CompilerGenerated]
		get
		{
			return gW1xWXy6cAu;
		}
		[CompilerGenerated]
		set
		{
			gW1xWXy6cAu = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return hLcxW0RbcLy;
		}
		[CompilerGenerated]
		set
		{
			hLcxW0RbcLy = value;
		}
	}

	public PinnedBasePanelType Type
	{
		[CompilerGenerated]
		get
		{
			return Bq2xW2YxmXD;
		}
		[CompilerGenerated]
		set
		{
			Bq2xW2YxmXD = value;
		}
	}

	public double Dim1Mm
	{
		[CompilerGenerated]
		get
		{
			return AWgxWfnrWvK;
		}
		[CompilerGenerated]
		set
		{
			AWgxWfnrWvK = value;
		}
	}

	public double Dim2Mm
	{
		[CompilerGenerated]
		get
		{
			return rRgxWIgQX8B;
		}
		[CompilerGenerated]
		set
		{
			rRgxWIgQX8B = value;
		}
	}

	public double Ratio
	{
		[CompilerGenerated]
		get
		{
			return nwexWy9KbuM;
		}
		[CompilerGenerated]
		set
		{
			nwexWy9KbuM = value;
		}
	}

	public double Alpha
	{
		[CompilerGenerated]
		get
		{
			return VPKxWSDisAA;
		}
		[CompilerGenerated]
		set
		{
			VPKxWSDisAA = value;
		}
	}

	public double MomentNmmPerMm
	{
		[CompilerGenerated]
		get
		{
			return tKjxWWj7Dch;
		}
		[CompilerGenerated]
		set
		{
			tKjxWWj7Dch = value;
		}
	}

	public double RequiredThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return W3ExW8NDSCY;
		}
		[CompilerGenerated]
		set
		{
			W3ExW8NDSCY = value;
		}
	}

	public string FormulaText
	{
		[CompilerGenerated]
		get
		{
			return VbuxW5BAns5;
		}
		[CompilerGenerated]
		set
		{
			VbuxW5BAns5 = value;
		}
	}

	public bool IsGoverning
	{
		[CompilerGenerated]
		get
		{
			return yO7xWu9JGlT;
		}
		[CompilerGenerated]
		set
		{
			yO7xWu9JGlT = value;
		}
	}

	public string DimensionsText
	{
		[CompilerGenerated]
		get
		{
			return fppxW1rATnX;
		}
		[CompilerGenerated]
		set
		{
			fppxW1rATnX = value;
		}
	}

	public string RatioText
	{
		get
		{
			if (!(Ratio <= 0.0) && !(Ratio >= 90.0))
			{
				return $"{Ratio:F3}";
			}
			return "—";
		}
	}

	public string AlphaText
	{
		get
		{
			if (!(Alpha <= 0.0))
			{
				return $"{Alpha:F4}";
			}
			return "—";
		}
	}

	public string MomentText => $"{MomentNmmPerMm:F1}";

	public string RequiredThicknessText
	{
		get
		{
			if (!(RequiredThicknessMm <= 0.0))
			{
				return $"{RequiredThicknessMm:F2} mm";
			}
			return "—";
		}
	}

	public string RoleBadgeText
	{
		get
		{
			if (IsGoverning)
			{
				return "QUYET DINH";
			}
			return "Phu";
		}
	}

	public double XMin
	{
		[CompilerGenerated]
		get
		{
			return jhOxW7CHRlQ;
		}
		[CompilerGenerated]
		set
		{
			jhOxW7CHRlQ = value;
		}
	}

	public double XMax
	{
		[CompilerGenerated]
		get
		{
			return Gc1xWO11lwR;
		}
		[CompilerGenerated]
		set
		{
			Gc1xWO11lwR = value;
		}
	}

	public double YMin
	{
		[CompilerGenerated]
		get
		{
			return PNjxWqvS7ia;
		}
		[CompilerGenerated]
		set
		{
			PNjxWqvS7ia = value;
		}
	}

	public double YMax
	{
		[CompilerGenerated]
		get
		{
			return yYWxWgEXagv;
		}
		[CompilerGenerated]
		set
		{
			yYWxWgEXagv = value;
		}
	}

	internal static bool u4sYwX6Nrt3ixLmiOUM0()
	{
		return q51Wgc6N6PS557fEbVsP == null;
	}
}
