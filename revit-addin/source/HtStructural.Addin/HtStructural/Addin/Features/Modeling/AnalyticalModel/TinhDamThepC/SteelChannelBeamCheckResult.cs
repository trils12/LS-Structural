using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

public sealed class SteelChannelBeamCheckResult
{
	[CompilerGenerated]
	private ChannelSectionProperties vSXxObcA41L = new ChannelSectionProperties();

	[CompilerGenerated]
	private List<SteelChannelBeamCheckItem> z1mxOvCk3AP = new List<SteelChannelBeamCheckItem>();

	[CompilerGenerated]
	private List<SteelChannelBeamCalcStep> N1lxOB84hWD = new List<SteelChannelBeamCalcStep>();

	[CompilerGenerated]
	private List<string> BgqxOGjBvsU = new List<string>();

	[CompilerGenerated]
	private string fmWxOhFEthO = string.Empty;

	[CompilerGenerated]
	private double wZqxOw5KwXo;

	[CompilerGenerated]
	private double bKoxOQIw3Wy;

	[CompilerGenerated]
	private double? cZXxO6un20L;

	[CompilerGenerated]
	private double? YyExOrI7uSV;

	[CompilerGenerated]
	private double? CjRxOXRsUqM;

	[CompilerGenerated]
	private bool SOZxO0BAAxa;

	[CompilerGenerated]
	private bool mvdxO2LOnyu;

	internal static object nMPbcJ6cKiF8YoZ7iKl8;

	public ChannelSectionProperties Section
	{
		[CompilerGenerated]
		get
		{
			return vSXxObcA41L;
		}
		[CompilerGenerated]
		set
		{
			vSXxObcA41L = value;
		}
	}

	public List<SteelChannelBeamCheckItem> Checks
	{
		[CompilerGenerated]
		get
		{
			return z1mxOvCk3AP;
		}
		[CompilerGenerated]
		set
		{
			z1mxOvCk3AP = value;
		}
	}

	public List<SteelChannelBeamCalcStep> ExplanationSteps
	{
		[CompilerGenerated]
		get
		{
			return N1lxOB84hWD;
		}
		[CompilerGenerated]
		set
		{
			N1lxOB84hWD = value;
		}
	}

	public List<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return BgqxOGjBvsU;
		}
		[CompilerGenerated]
		set
		{
			BgqxOGjBvsU = value;
		}
	}

	public string FullExplanationText
	{
		[CompilerGenerated]
		get
		{
			return fmWxOhFEthO;
		}
		[CompilerGenerated]
		set
		{
			fmWxOhFEthO = value;
		}
	}

	public double FydMpa
	{
		[CompilerGenerated]
		get
		{
			return wZqxOw5KwXo;
		}
		[CompilerGenerated]
		set
		{
			wZqxOw5KwXo = value;
		}
	}

	public double FvdMpa
	{
		[CompilerGenerated]
		get
		{
			return bKoxOQIw3Wy;
		}
		[CompilerGenerated]
		set
		{
			bKoxOQIw3Wy = value;
		}
	}

	public double? PhiB
	{
		[CompilerGenerated]
		get
		{
			return cZXxO6un20L;
		}
		[CompilerGenerated]
		set
		{
			cZXxO6un20L = value;
		}
	}

	public double? Cx
	{
		[CompilerGenerated]
		get
		{
			return YyExOrI7uSV;
		}
		[CompilerGenerated]
		set
		{
			YyExOrI7uSV = value;
		}
	}

	public double? Cy
	{
		[CompilerGenerated]
		get
		{
			return CjRxOXRsUqM;
		}
		[CompilerGenerated]
		set
		{
			CjRxOXRsUqM = value;
		}
	}

	public bool IsComplete
	{
		[CompilerGenerated]
		get
		{
			return SOZxO0BAAxa;
		}
		[CompilerGenerated]
		set
		{
			SOZxO0BAAxa = value;
		}
	}

	public bool IsPass
	{
		[CompilerGenerated]
		get
		{
			return mvdxO2LOnyu;
		}
		[CompilerGenerated]
		set
		{
			mvdxO2LOnyu = value;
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
			if (!IsPass || Checks.Any((SteelChannelBeamCheckItem x) => x.State == SteelChannelBeamCheckState.Fail))
			{
				return "KHÔNG ĐẠT";
			}
			if (!IsComplete || Checks.Any((SteelChannelBeamCheckItem x) => x.State == SteelChannelBeamCheckState.Review))
			{
				return "CẦN XEM XÉT";
			}
			return "ĐẠT";
		}
	}

	public double MaxRatio
	{
		get
		{
			double num = 0.0;
			if (Checks != null)
			{
				foreach (SteelChannelBeamCheckItem check in Checks)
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
				SteelChannelBeamCheckItem steelChannelBeamCheckItem2 = null;
				double num = -1.0;
				foreach (SteelChannelBeamCheckItem check in Checks)
				{
					if (check.Ratio.HasValue && check.Ratio.Value > num)
					{
						num = check.Ratio.Value;
						steelChannelBeamCheckItem2 = check;
					}
				}
				if (steelChannelBeamCheckItem2 == null)
				{
					return string.Empty;
				}
				return $"{steelChannelBeamCheckItem2.Name} ({num:P1})";
			}
			return string.Empty;
		}
	}

	internal static bool zGqCUs6cEB5dOr7H6QDC()
	{
		return nMPbcJ6cKiF8YoZ7iKl8 == null;
	}
}
