using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

public sealed class SteelBeamClass2Item : INotifyPropertyChanged
{
	private SteelBeamClass2CheckResult LHoxogrvMMn;

	[CompilerGenerated]
	private readonly SteelBeamClass2Input cZQxoa2HQWV;

	internal static object Ba3QpS63OoFmuucspWds;

	public SteelBeamClass2Input Input
	{
		[CompilerGenerated]
		get
		{
			return cZQxoa2HQWV;
		}
	}

	public SteelBeamClass2CheckResult Result
	{
		get
		{
			return LHoxogrvMMn;
		}
		set
		{
			if (LHoxogrvMMn != value)
			{
				LHoxogrvMMn = value;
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
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("WebLongitudinalLimit"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("WebTransverseKL"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("WebLongitudinalKL"));
			}
		}
	}

	public string OverallText
	{
		get
		{
			SteelBeamClass2CheckResult result = Result;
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
			if (Result?.Checks != null && Result.Checks.Count > 0 && Result.Checks[0].Ratio.HasValue)
			{
				return $"{Result.Checks[0].Ratio.Value:F2}";
			}
			return "—";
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
			return Result.Checks[0].StatusText;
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
			if (Result?.Checks != null && Result.Checks.Count > 3)
			{
				return Result.Checks[3].StatusText;
			}
			return "—";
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
			return Result.Checks[4].StatusText;
		}
	}

	public string WebLambdaW
	{
		get
		{
			if (Result?.Checks != null && Result.Checks.Count > 5)
			{
				return Result.LambdaW.ToString("F4");
			}
			return "—";
		}
	}

	public string WebTransverseLimit
	{
		get
		{
			if (Result != null)
			{
				if (!(Result.LambdaW < 3.2))
				{
					return "2hef";
				}
				return "2.5hef";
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
			if (Input.WebStiffenerRequirementsVerified)
			{
				return "Đã xác nhận";
			}
			return "CẦN XEM XÉT";
		}
	}

	public string WebLongitudinalLimit
	{
		get
		{
			if (Result != null)
			{
				return Result.LambdaUw.ToString("F4");
			}
			return "—";
		}
	}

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

	public SteelBeamClass2Item(SteelBeamClass2Input steelBeamClass2Input_1)
	{
		cZQxoa2HQWV = steelBeamClass2Input_1 ?? throw new ArgumentNullException("input");
	}

	internal static bool AUGSpY63qaCUaunNZGCc()
	{
		return Ba3QpS63OoFmuucspWds == null;
	}
}
