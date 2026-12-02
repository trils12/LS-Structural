using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public sealed class SteelBeamItem : INotifyPropertyChanged
{
	private SteelBeamCheckResult oQexYD7LyeJ;

	[CompilerGenerated]
	private readonly SteelBeamInput pwqxYbbhkj1;

	private static object hNQ7PV6Z1oUkksEE0gBk;

	public SteelBeamInput Input
	{
		[CompilerGenerated]
		get
		{
			return pwqxYbbhkj1;
		}
	}

	public SteelBeamCheckResult Result
	{
		get
		{
			return oQexYD7LyeJ;
		}
		set
		{
			if (oQexYD7LyeJ != value)
			{
				oQexYD7LyeJ = value;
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
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("WebTransverseLimit"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("WebTransverseKL"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("WebLongitudinalKL"));
			}
		}
	}

	public string OverallText
	{
		get
		{
			SteelBeamCheckResult result = Result;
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

	public string SectionText
	{
		get
		{
			if (!(Input.HeightMmStart <= 0.0) && Input.HeightMmEnd > 0.0 && Math.Abs(Input.HeightMmStart - Input.HeightMmEnd) > 1.0)
			{
				return $"({Input.HeightMmStart:0}-{Input.HeightMmEnd:0})x{Input.FlangeWidthMm:0}x{Input.WebThicknessMm:0.#}x{Input.FlangeThicknessMm:0.#}";
			}
			return $"{Input.HeightMm:0}x{Input.FlangeWidthMm:0}x{Input.WebThicknessMm:0.#}x{Input.FlangeThicknessMm:0.#}";
		}
	}

	public string ComboText
	{
		get
		{
			if (string.IsNullOrWhiteSpace(Input.ComboName))
			{
				return "ULS";
			}
			return Input.ComboName;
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
			if (Result.Checks[0].State == SteelBeamCheckState.Pass)
			{
				return "OK";
			}
			return "FAIL";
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
			if (Result.Checks[3].State != SteelBeamCheckState.Pass && Result.Checks[3].State != SteelBeamCheckState.NotRequired)
			{
				if (Result.Checks[3].State == SteelBeamCheckState.Fail)
				{
					return "FAIL";
				}
				return "XEM XÉT";
			}
			return "OK";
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
			if (Result?.Checks != null && Result.Checks.Count > 4)
			{
				return Result.Checks[4].Capacity;
			}
			return "—";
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
			if (Result.Checks[4].State != SteelBeamCheckState.Pass)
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

	public string WebTransverseLimit
	{
		get
		{
			if (Result?.Checks != null && Result.Checks.Count > 5)
			{
				return Result.Checks[5].Capacity;
			}
			return "—";
		}
	}

	public string WebTransverseKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 5)
			{
				return "—";
			}
			return Result.Checks[5].StatusText;
		}
	}

	public string WebLongitudinalLimit => "Theo ô bản";

	public string WebLongitudinalKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 5)
			{
				return "—";
			}
			return Result.Checks[5].StatusText;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelBeamItem(SteelBeamInput steelBeamInput_0)
	{
		pwqxYbbhkj1 = steelBeamInput_0 ?? throw new ArgumentNullException("input");
	}

	internal static bool wdHbnA6Z7Qt5pnI0VSCY()
	{
		return hNQ7PV6Z1oUkksEE0gBk == null;
	}
}
