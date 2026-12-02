using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public sealed class SteelBeamCheckResult
{
	[CompilerGenerated]
	private SteelBeamSectionProperties jThxYlyyaDY = new SteelBeamSectionProperties();

	[CompilerGenerated]
	private List<SteelBeamCheckItem> Q38xYMUGB3c = new List<SteelBeamCheckItem>();

	[CompilerGenerated]
	private List<SteelBeamCalcStep> PLGxY9TVcPA = new List<SteelBeamCalcStep>();

	[CompilerGenerated]
	private List<string> wYPxYx9UHhs = new List<string>();

	[CompilerGenerated]
	private string kk1xYmrMl0q = string.Empty;

	[CompilerGenerated]
	private double YhJxYjfCReb;

	[CompilerGenerated]
	private double orJxYNeRT33;

	[CompilerGenerated]
	private double? nFpxYcRWoZU;

	[CompilerGenerated]
	private double? uTqxYTiadll;

	[CompilerGenerated]
	private double? MVnxY3H4hRV;

	[CompilerGenerated]
	private bool oVlxYZSPMxV;

	[CompilerGenerated]
	private bool r3vxYPRntil;

	internal static object e7n5cd6Z8XWD9fNIUVEX;

	public SteelBeamSectionProperties Section
	{
		[CompilerGenerated]
		get
		{
			return jThxYlyyaDY;
		}
		[CompilerGenerated]
		set
		{
			jThxYlyyaDY = value;
		}
	}

	public List<SteelBeamCheckItem> Checks
	{
		[CompilerGenerated]
		get
		{
			return Q38xYMUGB3c;
		}
		[CompilerGenerated]
		set
		{
			Q38xYMUGB3c = value;
		}
	}

	public List<SteelBeamCalcStep> ExplanationSteps
	{
		[CompilerGenerated]
		get
		{
			return PLGxY9TVcPA;
		}
		[CompilerGenerated]
		set
		{
			PLGxY9TVcPA = value;
		}
	}

	public List<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return wYPxYx9UHhs;
		}
		[CompilerGenerated]
		set
		{
			wYPxYx9UHhs = value;
		}
	}

	public string FullExplanationText
	{
		[CompilerGenerated]
		get
		{
			return kk1xYmrMl0q;
		}
		[CompilerGenerated]
		set
		{
			kk1xYmrMl0q = value;
		}
	}

	public double FydMpa
	{
		[CompilerGenerated]
		get
		{
			return YhJxYjfCReb;
		}
		[CompilerGenerated]
		set
		{
			YhJxYjfCReb = value;
		}
	}

	public double FvMpa
	{
		[CompilerGenerated]
		get
		{
			return orJxYNeRT33;
		}
		[CompilerGenerated]
		set
		{
			orJxYNeRT33 = value;
		}
	}

	public double? PhiB
	{
		[CompilerGenerated]
		get
		{
			return nFpxYcRWoZU;
		}
		[CompilerGenerated]
		set
		{
			nFpxYcRWoZU = value;
		}
	}

	public double? LambdaB
	{
		[CompilerGenerated]
		get
		{
			return uTqxYTiadll;
		}
		[CompilerGenerated]
		set
		{
			uTqxYTiadll = value;
		}
	}

	public double? LambdaUb
	{
		[CompilerGenerated]
		get
		{
			return MVnxY3H4hRV;
		}
		[CompilerGenerated]
		set
		{
			MVnxY3H4hRV = value;
		}
	}

	public bool IsComplete
	{
		[CompilerGenerated]
		get
		{
			return oVlxYZSPMxV;
		}
		[CompilerGenerated]
		set
		{
			oVlxYZSPMxV = value;
		}
	}

	public bool IsPass
	{
		[CompilerGenerated]
		get
		{
			return r3vxYPRntil;
		}
		[CompilerGenerated]
		set
		{
			r3vxYPRntil = value;
		}
	}

	public string OverallText
	{
		get
		{
			if (Checks == null || Checks.Count == 0)
			{
				return "CHƯA TÍNH";
			}
			if (IsPass && !Checks.Any((SteelBeamCheckItem x) => x.State == SteelBeamCheckState.Fail))
			{
				if (IsComplete && !Checks.Any((SteelBeamCheckItem x) => x.State == SteelBeamCheckState.Review || x.State == SteelBeamCheckState.NotChecked))
				{
					return "ĐẠT";
				}
				return "CẦN XEM XÉT";
			}
			return "KHÔNG ĐẠT";
		}
	}

	public double MaxRatio
	{
		get
		{
			double num = 0.0;
			if (Checks != null)
			{
				foreach (SteelBeamCheckItem check in Checks)
				{
					if (check.Ratio.HasValue && check.Ratio.Value > num)
					{
						num = check.Ratio.Value;
					}
				}
				return num;
			}
			return 0.0;
		}
	}

	public string MaxRatioCheckName
	{
		get
		{
			if (Checks != null && Checks.Count != 0)
			{
				SteelBeamCheckItem steelBeamCheckItem = null;
				double num = -1.0;
				foreach (SteelBeamCheckItem check in Checks)
				{
					if (check.Ratio.HasValue && check.Ratio.Value > num)
					{
						num = check.Ratio.Value;
						steelBeamCheckItem = check;
					}
				}
				if (steelBeamCheckItem == null)
				{
					return string.Empty;
				}
				return $"{steelBeamCheckItem.Name} ({num:P1})";
			}
			return string.Empty;
		}
	}

	internal static bool WSaI736Z5M0bhKmRSpUa()
	{
		return e7n5cd6Z8XWD9fNIUVEX == null;
	}
}
