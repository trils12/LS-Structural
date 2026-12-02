using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

public sealed class SteelChannelBeamItem : INotifyPropertyChanged
{
	private SteelChannelBeamCheckResult CYTxOya6DIX;

	[CompilerGenerated]
	private readonly SteelChannelBeamInput VA0xOSdJtJ9;

	internal static object cHSIMg6co3bHRgd7CFFN;

	public SteelChannelBeamInput Input
	{
		[CompilerGenerated]
		get
		{
			return VA0xOSdJtJ9;
		}
	}

	public SteelChannelBeamCheckResult Result
	{
		get
		{
			return CYTxOya6DIX;
		}
		set
		{
			if (CYTxOya6DIX != value)
			{
				CYTxOya6DIX = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Result"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("OverallText"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("BendingFS"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("BendingKL"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("StabilityFS"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("StabilityKL"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("FlangeRatio"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("FlangeLimit"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("FlangeKL"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("WebLambdaW"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("WebTransverseKL"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("WebLongitudinalKL"));
			}
		}
	}

	public string OverallText
	{
		get
		{
			SteelChannelBeamCheckResult result = Result;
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
			obj = "CHƯA TÍNH";
			goto IL_001c;
			IL_001c:
			return (string)obj;
		}
	}

	public string FrameLabel
	{
		get
		{
			if (string.IsNullOrWhiteSpace(Input.FrameLabel))
			{
				return "—";
			}
			return Input.FrameLabel;
		}
	}

	public string StationText => $"{Input.StationM:F2}";

	public string SpanText => $"{Input.SpanM:F2}";

	public string SectionText => $"{Input.HeightMm:0}x{Input.FlangeWidthMm:0}x{Input.WebThicknessMm:0.#}x{Input.FlangeThicknessMm:0.#}";

	public string ComboText
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Input.ComboName))
			{
				return Input.ComboName;
			}
			return "ULS";
		}
	}

	public string AxialText => $"{Input.AxialForceKn:F1}";

	public string ShearText => $"{Input.ShearForceKn:F1}";

	public string MomentText => $"{Input.MajorMomentKnm:F1}";

	public string BendingFS
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 0 || !Result.Checks[0].Ratio.HasValue)
			{
				return "—";
			}
			return $"{Result.Checks[0].Ratio.Value:F2}";
		}
	}

	public string BendingKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 0)
			{
				return "—";
			}
			if (Result.Checks[0].State != SteelChannelBeamCheckState.Pass)
			{
				return "FAIL";
			}
			return "OK";
		}
	}

	public string StabilityFS
	{
		get
		{
			if (Result?.Checks != null && Result.Checks.Count > 3 && Result.Checks[3].Ratio.HasValue)
			{
				return $"{Result.Checks[3].Ratio.Value:F2}";
			}
			return "—";
		}
	}

	public string StabilityKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 3)
			{
				return "—";
			}
			if (Result.Checks[3].State == SteelChannelBeamCheckState.Pass || Result.Checks[3].State == SteelChannelBeamCheckState.NotRequired)
			{
				return "OK";
			}
			return "FAIL";
		}
	}

	public string FlangeRatio
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 4)
			{
				return "—";
			}
			return Result.Checks[4].Demand;
		}
	}

	public string FlangeLimit
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 4)
			{
				return "—";
			}
			return Result.Checks[4].Capacity;
		}
	}

	public string FlangeKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 4)
			{
				return "—";
			}
			if (Result.Checks[4].State != SteelChannelBeamCheckState.Pass)
			{
				return "FAIL";
			}
			return "OK";
		}
	}

	public string WebLambdaW
	{
		get
		{
			if (Result?.Checks != null && Result.Checks.Count > 5)
			{
				return Result.Checks[5].Demand;
			}
			return "—";
		}
	}

	public string WebTransverseLimit => "3.2";

	public string WebTransverseKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 5)
			{
				return "—";
			}
			if (!Result.Checks[5].Demand.Contains("=") || !double.TryParse(Result.Checks[5].Demand.Split('=')[1], out var result) || !(result > 3.2))
			{
				return "OK";
			}
			return "Gia cường";
		}
	}

	public string WebLongitudinalLimit => "3.2";

	public string WebLongitudinalKL
	{
		get
		{
			if (Result?.Checks != null && Result.Checks.Count > 5)
			{
				if (Result.Checks[5].State == SteelChannelBeamCheckState.Pass)
				{
					return "OK";
				}
				return "FAIL";
			}
			return "—";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelChannelBeamItem(SteelChannelBeamInput steelChannelBeamInput_1)
	{
		VA0xOSdJtJ9 = steelChannelBeamInput_1 ?? throw new ArgumentNullException("input");
	}

	internal static bool NdMRke6ck79yMe2Co4Qy()
	{
		return cHSIMg6co3bHRgd7CFFN == null;
	}
}
