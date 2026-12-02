using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;

public sealed class SteelPipeColumnItem : INotifyPropertyChanged
{
	private SteelPipeColumnInput RpU9intX1DM;

	private SteelPipeColumnCheckResult FJV9isCV6lF;

	private static object QQ17UUQAGE4eyNOCMvZk;

	public SteelPipeColumnInput Input
	{
		get
		{
			return RpU9intX1DM;
		}
		set
		{
			RpU9intX1DM = value;
			EVb9iV5P82E("Input");
		}
	}

	public SteelPipeColumnCheckResult Result
	{
		get
		{
			return FJV9isCV6lF;
		}
		set
		{
			FJV9isCV6lF = value;
			EVb9iV5P82E("Result");
			NhB9Cz0jVnn();
		}
	}

	public string ColumnName
	{
		get
		{
			SteelPipeColumnInput input = Input;
			object obj;
			if (input == null)
			{
				obj = null;
			}
			else
			{
				obj = input.ColumnName;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = string.Empty;
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public string StoryText
	{
		get
		{
			SteelPipeColumnInput input = Input;
			object obj;
			if (input != null)
			{
				obj = input.Story;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public string StationText
	{
		get
		{
			if (Input == null)
			{
				return "-";
			}
			return $"{Input.StationM:F2}";
		}
	}

	public string LengthText
	{
		get
		{
			if (Input != null)
			{
				return $"{Input.EffectiveLengthX_M:F1}/{Input.EffectiveLengthY_M:F1}";
			}
			return "-";
		}
	}

	public string SectionText
	{
		get
		{
			if (Input != null)
			{
				return $"Ø{Input.OuterDiameterMm:F0}x{Input.WallThicknessMm:F2}";
			}
			return "-";
		}
	}

	public string ComboText
	{
		get
		{
			SteelPipeColumnInput input = Input;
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
			obj = "-";
			goto IL_001c;
			IL_001c:
			return (string)obj;
		}
	}

	public string AxialText
	{
		get
		{
			if (Input == null)
			{
				return "-";
			}
			return $"{Input.AxialForceKn:F1}";
		}
	}

	public string MomentXText
	{
		get
		{
			if (Input != null)
			{
				return $"{Input.MajorMomentKnm:F1}";
			}
			return "-";
		}
	}

	public string MomentYText
	{
		get
		{
			if (Input == null)
			{
				return "-";
			}
			return $"{Input.MinorMomentKnm:F1}";
		}
	}

	public string StrengthRatioText
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 0)
			{
				return "-";
			}
			return Result.Checks[0].RatioPercent;
		}
	}

	public string BendingKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 0)
			{
				return "-";
			}
			return Result.Checks[0].StateBadgeText;
		}
	}

	public string StabXRatioText
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 2)
			{
				return "-";
			}
			return Result.Checks[2].RatioPercent;
		}
	}

	public string StabXKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 2)
			{
				return "-";
			}
			return Result.Checks[2].StateBadgeText;
		}
	}

	public string StabYRatioText
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 3)
			{
				return "-";
			}
			return Result.Checks[3].RatioPercent;
		}
	}

	public string StabYKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 3)
			{
				return "-";
			}
			return Result.Checks[3].StateBadgeText;
		}
	}

	public string SlendernessRatioText
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 4)
			{
				return "-";
			}
			return Result.Checks[4].RatioPercent;
		}
	}

	public string SlendernessKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 4)
			{
				return "-";
			}
			return Result.Checks[4].StateBadgeText;
		}
	}

	public string LocalRatioText
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 5)
			{
				return "-";
			}
			return Result.Checks[5].RatioPercent;
		}
	}

	public string LocalKL
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 5)
			{
				return "-";
			}
			return Result.Checks[5].StateBadgeText;
		}
	}

	public string OverallStateText
	{
		get
		{
			if (Result != null)
			{
				return Result.OverallText;
			}
			return "CHUA TINH";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void NhB9Cz0jVnn()
	{
		EVb9iV5P82E("ColumnName");
		EVb9iV5P82E("StoryText");
		EVb9iV5P82E("StationText");
		EVb9iV5P82E("LengthText");
		EVb9iV5P82E("SectionText");
		EVb9iV5P82E("ComboText");
		EVb9iV5P82E("AxialText");
		EVb9iV5P82E("MomentXText");
		EVb9iV5P82E("MomentYText");
		EVb9iV5P82E("StrengthRatioText");
		EVb9iV5P82E("BendingKL");
		EVb9iV5P82E("StabXRatioText");
		EVb9iV5P82E("StabXKL");
		EVb9iV5P82E("StabYRatioText");
		EVb9iV5P82E("StabYKL");
		EVb9iV5P82E("SlendernessRatioText");
		EVb9iV5P82E("SlendernessKL");
		EVb9iV5P82E("LocalRatioText");
		EVb9iV5P82E("LocalKL");
		EVb9iV5P82E("OverallStateText");
	}

	private void EVb9iV5P82E([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool CMNCuxQAhuQLC3HT8jls()
	{
		return QQ17UUQAGE4eyNOCMvZk == null;
	}
}
