using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

public class SteelPipeTrussCheckResult
{
	[CompilerGenerated]
	private SteelPipeTrussSectionProperties AXPMzxdgBpD = new SteelPipeTrussSectionProperties();

	[CompilerGenerated]
	private double gpiMzmsXFbx;

	[CompilerGenerated]
	private double AL3MzjApCiW;

	[CompilerGenerated]
	private double X1nMzNUPWuG;

	[CompilerGenerated]
	private double vrNMzcgdaOS;

	[CompilerGenerated]
	private double lnsMzToZ0bl;

	[CompilerGenerated]
	private double QaJMz3QGoNY;

	[CompilerGenerated]
	private double wAkMzZI0Dli;

	[CompilerGenerated]
	private double FSKMzPvy6UN;

	[CompilerGenerated]
	private double E8kMzRbvZle;

	[CompilerGenerated]
	private double jgaMzJctmV6;

	[CompilerGenerated]
	private double CCHMzD26eXr;

	[CompilerGenerated]
	private double LINMzbSdMJ9;

	[CompilerGenerated]
	private double eqoMzv969hq;

	[CompilerGenerated]
	private bool W7jMzBTp4mJ;

	[CompilerGenerated]
	private SteelPipeTrussCheckState akSMzGl0RqG;

	[CompilerGenerated]
	private double PIIMzhXMsuX;

	[CompilerGenerated]
	private string PThMzwMrylO = string.Empty;

	[CompilerGenerated]
	private List<SteelPipeTrussCheckSummaryItem> ztVMzQKENd6 = new List<SteelPipeTrussCheckSummaryItem>();

	[CompilerGenerated]
	private List<SteelPipeTrussCheckItem> luRMz6r2Byl = new List<SteelPipeTrussCheckItem>();

	[CompilerGenerated]
	private List<SteelPipeTrussCalcStep> Nm3MzrVsWnP = new List<SteelPipeTrussCalcStep>();

	[CompilerGenerated]
	private string hKwMzXy0qrG = string.Empty;

	[CompilerGenerated]
	private string hJyMz0cX7EG = string.Empty;

	[CompilerGenerated]
	private string gdbMz2Ipv49 = string.Empty;

	private static object zLuc0fQo0HMCRdkTlFpE;

	public SteelPipeTrussSectionProperties Props
	{
		[CompilerGenerated]
		get
		{
			return AXPMzxdgBpD;
		}
		[CompilerGenerated]
		set
		{
			AXPMzxdgBpD = value;
		}
	}

	public double LengthXM
	{
		[CompilerGenerated]
		get
		{
			return gpiMzmsXFbx;
		}
		[CompilerGenerated]
		set
		{
			gpiMzmsXFbx = value;
		}
	}

	public double LengthYM
	{
		[CompilerGenerated]
		get
		{
			return AL3MzjApCiW;
		}
		[CompilerGenerated]
		set
		{
			AL3MzjApCiW = value;
		}
	}

	public double LamX
	{
		[CompilerGenerated]
		get
		{
			return X1nMzNUPWuG;
		}
		[CompilerGenerated]
		set
		{
			X1nMzNUPWuG = value;
		}
	}

	public double LamY
	{
		[CompilerGenerated]
		get
		{
			return vrNMzcgdaOS;
		}
		[CompilerGenerated]
		set
		{
			vrNMzcgdaOS = value;
		}
	}

	public double LamMax
	{
		[CompilerGenerated]
		get
		{
			return lnsMzToZ0bl;
		}
		[CompilerGenerated]
		set
		{
			lnsMzToZ0bl = value;
		}
	}

	public double LamBar
	{
		[CompilerGenerated]
		get
		{
			return QaJMz3QGoNY;
		}
		[CompilerGenerated]
		set
		{
			QaJMz3QGoNY = value;
		}
	}

	public double LamLimit
	{
		[CompilerGenerated]
		get
		{
			return wAkMzZI0Dli;
		}
		[CompilerGenerated]
		set
		{
			wAkMzZI0Dli = value;
		}
	}

	public double Phi
	{
		[CompilerGenerated]
		get
		{
			return FSKMzPvy6UN;
		}
		[CompilerGenerated]
		set
		{
			FSKMzPvy6UN = value;
		}
	}

	public double StressMpa
	{
		[CompilerGenerated]
		get
		{
			return E8kMzRbvZle;
		}
		[CompilerGenerated]
		set
		{
			E8kMzRbvZle = value;
		}
	}

	public double StressLimitMpa
	{
		[CompilerGenerated]
		get
		{
			return jgaMzJctmV6;
		}
		[CompilerGenerated]
		set
		{
			jgaMzJctmV6 = value;
		}
	}

	public double FsRatio
	{
		[CompilerGenerated]
		get
		{
			return CCHMzD26eXr;
		}
		[CompilerGenerated]
		set
		{
			CCHMzD26eXr = value;
		}
	}

	public double DtRatio
	{
		[CompilerGenerated]
		get
		{
			return LINMzbSdMJ9;
		}
		[CompilerGenerated]
		set
		{
			LINMzbSdMJ9 = value;
		}
	}

	public double DtLimit
	{
		[CompilerGenerated]
		get
		{
			return eqoMzv969hq;
		}
		[CompilerGenerated]
		set
		{
			eqoMzv969hq = value;
		}
	}

	public bool IsLocalStable
	{
		[CompilerGenerated]
		get
		{
			return W7jMzBTp4mJ;
		}
		[CompilerGenerated]
		set
		{
			W7jMzBTp4mJ = value;
		}
	}

	public SteelPipeTrussCheckState OverallState
	{
		[CompilerGenerated]
		get
		{
			return akSMzGl0RqG;
		}
		[CompilerGenerated]
		set
		{
			akSMzGl0RqG = value;
		}
	}

	public string OverallText
	{
		get
		{
			if (OverallState != SteelPipeTrussCheckState.Pass)
			{
				return "KHÔNG ĐẠT";
			}
			return "ĐẠT";
		}
	}

	public double MaxRatio
	{
		[CompilerGenerated]
		get
		{
			return PIIMzhXMsuX;
		}
		[CompilerGenerated]
		set
		{
			PIIMzhXMsuX = value;
		}
	}

	public string MaxRatioCheckName
	{
		[CompilerGenerated]
		get
		{
			return PThMzwMrylO;
		}
		[CompilerGenerated]
		set
		{
			PThMzwMrylO = value;
		}
	}

	public List<SteelPipeTrussCheckSummaryItem> CheckItems
	{
		[CompilerGenerated]
		get
		{
			return ztVMzQKENd6;
		}
		[CompilerGenerated]
		set
		{
			ztVMzQKENd6 = value;
		}
	}

	public List<SteelPipeTrussCheckItem> Checks
	{
		[CompilerGenerated]
		get
		{
			return luRMz6r2Byl;
		}
		[CompilerGenerated]
		set
		{
			luRMz6r2Byl = value;
		}
	}

	public List<SteelPipeTrussCalcStep> ExplanationSteps
	{
		[CompilerGenerated]
		get
		{
			return Nm3MzrVsWnP;
		}
		[CompilerGenerated]
		set
		{
			Nm3MzrVsWnP = value;
		}
	}

	public string FullExplanationText
	{
		[CompilerGenerated]
		get
		{
			return hKwMzXy0qrG;
		}
		[CompilerGenerated]
		set
		{
			hKwMzXy0qrG = value;
		}
	}

	public string DetailReport
	{
		[CompilerGenerated]
		get
		{
			return hJyMz0cX7EG;
		}
		[CompilerGenerated]
		set
		{
			hJyMz0cX7EG = value;
		}
	}

	public string HtmlReport
	{
		[CompilerGenerated]
		get
		{
			return gdbMz2Ipv49;
		}
		[CompilerGenerated]
		set
		{
			gdbMz2Ipv49 = value;
		}
	}

	internal static bool ARxev6Qo2jSLNZoAEHnq()
	{
		return zLuc0fQo0HMCRdkTlFpE == null;
	}
}
