using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;

public sealed class SteelBoxColumnItem : INotifyPropertyChanged
{
	private SteelBoxColumnInput dld9MfqKvD4;

	private SteelBoxColumnCheckResult CTH9MIRhTtn;

	private static object ms62ReQFJ65yhFbdkT63;

	public SteelBoxColumnInput Input
	{
		get
		{
			return dld9MfqKvD4;
		}
		set
		{
			dld9MfqKvD4 = value;
			Vk79M2iv3S6("Input");
		}
	}

	public SteelBoxColumnCheckResult Result
	{
		get
		{
			return CTH9MIRhTtn;
		}
		set
		{
			CTH9MIRhTtn = value;
			Vk79M2iv3S6("Result");
			Vk79M2iv3S6("OverallStateText");
			Vk79M2iv3S6("MaxRatioPercent");
			Vk79M2iv3S6("StrengthRatioText");
			Vk79M2iv3S6("StabXRatioText");
			Vk79M2iv3S6("StabYRatioText");
			Vk79M2iv3S6("WebRatioText");
			Vk79M2iv3S6("FlangeRatioText");
		}
	}

	public string OverallStateText
	{
		get
		{
			SteelBoxColumnCheckResult result = Result;
			object obj;
			if (result == null)
			{
				obj = null;
			}
			else
			{
				obj = result.OverallText;
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			obj = "—";
			goto IL_001c;
			IL_001c:
			return (string)obj;
		}
	}

	public string MaxRatioPercent
	{
		get
		{
			if (Result == null)
			{
				return "—";
			}
			return $"{Result.MaxRatio * 100.0:F1}%";
		}
	}

	public string StrengthRatioText
	{
		get
		{
			if (Result?.Checks != null && Result.Checks.Count > 0 && Result.Checks[0].Ratio.HasValue)
			{
				return $"{Result.Checks[0].Ratio.Value * 100.0:F1}%";
			}
			return "—";
		}
	}

	public string StabXRatioText
	{
		get
		{
			if (Result?.Checks != null && Result.Checks.Count > 3 && Result.Checks[3].Ratio.HasValue)
			{
				return $"{Result.Checks[3].Ratio.Value * 100.0:F1}%";
			}
			return "—";
		}
	}

	public string StabYRatioText
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 4 || !Result.Checks[4].Ratio.HasValue)
			{
				return "—";
			}
			return $"{Result.Checks[4].Ratio.Value * 100.0:F1}%";
		}
	}

	public string WebRatioText
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 5 || !Result.Checks[5].Ratio.HasValue)
			{
				return "—";
			}
			return $"{Result.Checks[5].Ratio.Value * 100.0:F1}%";
		}
	}

	public string FlangeRatioText
	{
		get
		{
			if (Result?.Checks != null && Result.Checks.Count > 6 && Result.Checks[6].Ratio.HasValue)
			{
				return $"{Result.Checks[6].Ratio.Value * 100.0:F1}%";
			}
			return "—";
		}
	}

	public string StoryText
	{
		get
		{
			SteelBoxColumnInput input = Input;
			object obj;
			if (input != null)
			{
				obj = input.Story;
				if (obj != null)
				{
					goto IL_001e;
				}
			}
			else
			{
				obj = null;
			}
			obj = "—";
			goto IL_001e;
			IL_001e:
			return (string)obj;
		}
	}

	public string StationText => $"{Input?.StationM:F2}";

	public string LengthText => $"{Input?.EffectiveLengthX_M:F2}/{Input?.EffectiveLengthY_M:F2}";

	public string SectionText => $"Box {Input?.HeightMm:F0}x{Input?.WidthMm:F0}x{Input?.WebThicknessMm:F1}x{Input?.FlangeThicknessMm:F1}";

	public string ComboText
	{
		get
		{
			SteelBoxColumnInput input = Input;
			object obj;
			if (input == null)
			{
				obj = null;
			}
			else
			{
				obj = input.ComboName;
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			obj = "—";
			goto IL_001c;
			IL_001c:
			return (string)obj;
		}
	}

	public string AxialText => $"{Input?.AxialForceKn:F1}";

	public string MomentXText => $"{Input?.MajorMomentKnm:F2}";

	public string MomentYText => $"{Input?.MinorMomentKnm:F2}";

	public string BendingKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 0)
			{
				return "—";
			}
			return Result.Checks[0].StateBadgeText;
		}
	}

	public string StabXKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 3)
			{
				return "—";
			}
			return Result.Checks[3].StateBadgeText;
		}
	}

	public string StabYKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 4)
			{
				return "—";
			}
			return Result.Checks[4].StateBadgeText;
		}
	}

	public string WebKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 5)
			{
				return "—";
			}
			return Result.Checks[5].StateBadgeText;
		}
	}

	public string FlangeKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 6)
			{
				return "—";
			}
			return Result.Checks[6].StateBadgeText;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelBoxColumnItem(SteelBoxColumnInput steelBoxColumnInput_1)
	{
		dld9MfqKvD4 = steelBoxColumnInput_1 ?? throw new ArgumentNullException("input");
	}

	private void Vk79M2iv3S6([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool dV6LE5QFDUNgJPMCHgfS()
	{
		return ms62ReQFJ65yhFbdkT63 == null;
	}
}
