using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

public class DoubleAngleTrussCheckResult
{
	[CompilerGenerated]
	private DoubleAngleSectionProperties Kg2MYg4JIdg = new DoubleAngleSectionProperties();

	[CompilerGenerated]
	private double e5AMYaLyXJp;

	[CompilerGenerated]
	private double kUCMYKNQ4K2;

	[CompilerGenerated]
	private double FNgMYEOQ3yW;

	[CompilerGenerated]
	private double Ua8MY4NFDBw;

	[CompilerGenerated]
	private double LYWMYoANc4Y;

	[CompilerGenerated]
	private double NDjMYkC3SGe;

	[CompilerGenerated]
	private double dfpMYAT2KST;

	[CompilerGenerated]
	private double nMMMYFc1isO;

	[CompilerGenerated]
	private double Vm3MYYU4N5t;

	[CompilerGenerated]
	private double CdTMYdv6Ehr;

	[CompilerGenerated]
	private double dk6MYpgieDg;

	[CompilerGenerated]
	private double RyTMYt5UyyL;

	[CompilerGenerated]
	private double laCMYzxBiJx;

	[CompilerGenerated]
	private bool XFMMdVEs2Un;

	[CompilerGenerated]
	private DoubleAngleTrussCheckState o9yMdnfePis;

	[CompilerGenerated]
	private double KseMdsk301Q;

	[CompilerGenerated]
	private string LQuMdHWugbn = string.Empty;

	[CompilerGenerated]
	private List<DoubleAngleCheckSummaryItem> tykMdUcfMGs = new List<DoubleAngleCheckSummaryItem>();

	[CompilerGenerated]
	private List<DoubleAngleCheckItem> mIlMdLFZKTI = new List<DoubleAngleCheckItem>();

	[CompilerGenerated]
	private List<DoubleAngleCalcStep> lsJMdCUaWt9 = new List<DoubleAngleCalcStep>();

	[CompilerGenerated]
	private string sA7Mdil2c7q = string.Empty;

	[CompilerGenerated]
	private string t8CMdex7wMZ = string.Empty;

	[CompilerGenerated]
	private string LebMdlZtvLT = string.Empty;

	private static object WfnmVvQ4SbtfYXp5DJp3;

	public DoubleAngleSectionProperties Props
	{
		[CompilerGenerated]
		get
		{
			return Kg2MYg4JIdg;
		}
		[CompilerGenerated]
		set
		{
			Kg2MYg4JIdg = value;
		}
	}

	public double LengthXM
	{
		[CompilerGenerated]
		get
		{
			return e5AMYaLyXJp;
		}
		[CompilerGenerated]
		set
		{
			e5AMYaLyXJp = value;
		}
	}

	public double LengthYM
	{
		[CompilerGenerated]
		get
		{
			return kUCMYKNQ4K2;
		}
		[CompilerGenerated]
		set
		{
			kUCMYKNQ4K2 = value;
		}
	}

	public double LamX
	{
		[CompilerGenerated]
		get
		{
			return FNgMYEOQ3yW;
		}
		[CompilerGenerated]
		set
		{
			FNgMYEOQ3yW = value;
		}
	}

	public double LamY
	{
		[CompilerGenerated]
		get
		{
			return Ua8MY4NFDBw;
		}
		[CompilerGenerated]
		set
		{
			Ua8MY4NFDBw = value;
		}
	}

	public double LamMax
	{
		[CompilerGenerated]
		get
		{
			return LYWMYoANc4Y;
		}
		[CompilerGenerated]
		set
		{
			LYWMYoANc4Y = value;
		}
	}

	public double LamBar
	{
		[CompilerGenerated]
		get
		{
			return NDjMYkC3SGe;
		}
		[CompilerGenerated]
		set
		{
			NDjMYkC3SGe = value;
		}
	}

	public double LamLimit
	{
		[CompilerGenerated]
		get
		{
			return dfpMYAT2KST;
		}
		[CompilerGenerated]
		set
		{
			dfpMYAT2KST = value;
		}
	}

	public double Phi
	{
		[CompilerGenerated]
		get
		{
			return nMMMYFc1isO;
		}
		[CompilerGenerated]
		set
		{
			nMMMYFc1isO = value;
		}
	}

	public double StressMpa
	{
		[CompilerGenerated]
		get
		{
			return Vm3MYYU4N5t;
		}
		[CompilerGenerated]
		set
		{
			Vm3MYYU4N5t = value;
		}
	}

	public double StressLimitMpa
	{
		[CompilerGenerated]
		get
		{
			return CdTMYdv6Ehr;
		}
		[CompilerGenerated]
		set
		{
			CdTMYdv6Ehr = value;
		}
	}

	public double FsRatio
	{
		[CompilerGenerated]
		get
		{
			return dk6MYpgieDg;
		}
		[CompilerGenerated]
		set
		{
			dk6MYpgieDg = value;
		}
	}

	public double LamBarF
	{
		[CompilerGenerated]
		get
		{
			return RyTMYt5UyyL;
		}
		[CompilerGenerated]
		set
		{
			RyTMYt5UyyL = value;
		}
	}

	public double LamBarUf
	{
		[CompilerGenerated]
		get
		{
			return laCMYzxBiJx;
		}
		[CompilerGenerated]
		set
		{
			laCMYzxBiJx = value;
		}
	}

	public bool IsLocalStable
	{
		[CompilerGenerated]
		get
		{
			return XFMMdVEs2Un;
		}
		[CompilerGenerated]
		set
		{
			XFMMdVEs2Un = value;
		}
	}

	public DoubleAngleTrussCheckState OverallState
	{
		[CompilerGenerated]
		get
		{
			return o9yMdnfePis;
		}
		[CompilerGenerated]
		set
		{
			o9yMdnfePis = value;
		}
	}

	public string OverallText
	{
		get
		{
			if (OverallState == DoubleAngleTrussCheckState.Pass)
			{
				return "ĐẠT";
			}
			return "KHÔNG ĐẠT";
		}
	}

	public double MaxRatio
	{
		[CompilerGenerated]
		get
		{
			return KseMdsk301Q;
		}
		[CompilerGenerated]
		set
		{
			KseMdsk301Q = value;
		}
	}

	public string MaxRatioCheckName
	{
		[CompilerGenerated]
		get
		{
			return LQuMdHWugbn;
		}
		[CompilerGenerated]
		set
		{
			LQuMdHWugbn = value;
		}
	}

	public List<DoubleAngleCheckSummaryItem> CheckItems
	{
		[CompilerGenerated]
		get
		{
			return tykMdUcfMGs;
		}
		[CompilerGenerated]
		set
		{
			tykMdUcfMGs = value;
		}
	}

	public List<DoubleAngleCheckItem> Checks
	{
		[CompilerGenerated]
		get
		{
			return mIlMdLFZKTI;
		}
		[CompilerGenerated]
		set
		{
			mIlMdLFZKTI = value;
		}
	}

	public List<DoubleAngleCalcStep> ExplanationSteps
	{
		[CompilerGenerated]
		get
		{
			return lsJMdCUaWt9;
		}
		[CompilerGenerated]
		set
		{
			lsJMdCUaWt9 = value;
		}
	}

	public string FullExplanationText
	{
		[CompilerGenerated]
		get
		{
			return sA7Mdil2c7q;
		}
		[CompilerGenerated]
		set
		{
			sA7Mdil2c7q = value;
		}
	}

	public string DetailReport
	{
		[CompilerGenerated]
		get
		{
			return t8CMdex7wMZ;
		}
		[CompilerGenerated]
		set
		{
			t8CMdex7wMZ = value;
		}
	}

	public string HtmlReport
	{
		[CompilerGenerated]
		get
		{
			return LebMdlZtvLT;
		}
		[CompilerGenerated]
		set
		{
			LebMdlZtvLT = value;
		}
	}

	internal static bool cF1sykQ4WlWXtcQkyIk7()
	{
		return WfnmVvQ4SbtfYXp5DJp3 == null;
	}
}
