using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThep;

public sealed class SteelColumnItem : INotifyPropertyChanged
{
	private SteelColumnInput VsJxTfJy97x;

	private SteelColumnCheckResult IbexTIQRHXl;

	private static object OwCZt36eSoyRaGJNleLP;

	public SteelColumnInput Input
	{
		get
		{
			return VsJxTfJy97x;
		}
		set
		{
			VsJxTfJy97x = value;
			N72xT2Sf07W("Input");
		}
	}

	public SteelColumnCheckResult Result
	{
		get
		{
			return IbexTIQRHXl;
		}
		set
		{
			IbexTIQRHXl = value;
			N72xT2Sf07W("Result");
			N72xT2Sf07W("BendingFS");
			N72xT2Sf07W("BendingKL");
			N72xT2Sf07W("StabilityInPlaneFS");
			N72xT2Sf07W("StabilityInPlaneKL");
			N72xT2Sf07W("StabilityOutPlaneFS");
			N72xT2Sf07W("StabilityOutPlaneKL");
			N72xT2Sf07W("FlangeRatio");
			N72xT2Sf07W("FlangeLimit");
			N72xT2Sf07W("FlangeKL");
			N72xT2Sf07W("WebLambdaW");
			N72xT2Sf07W("WebLimit");
			N72xT2Sf07W("WebKL");
			N72xT2Sf07W("SlendernessFS");
			N72xT2Sf07W("SlendernessRatioText");
			N72xT2Sf07W("SlendernessKL");
			N72xT2Sf07W("SectionText");
			N72xT2Sf07W("OverallStatusText");
		}
	}

	public string FrameLabel => Input.ColumnName;

	public string StoryText => Input.Story;

	public string StationText => $"{Input.StationM:F2}";

	public string LengthText => $"{Input.EffectiveLengthInPlaneM:F2}/{Input.EffectiveLengthOutOfPlaneM:F2}";

	public string ComboText => Input.ComboName;

	public string AxialText => $"{Input.AxialForceKn:F1}";

	public string ShearText => $"{Input.ShearForceKn:F1}";

	public string MomentText => $"{Input.MajorMomentKnm:F1}";

	public string ShapeText => Input.ShapeDisplayName;

	public string SectionText
	{
		get
		{
			SteelColumnInput input = Input;
			object obj;
			if (input != null)
			{
				obj = input.SectionText;
				if (obj != null)
				{
					goto IL_001d;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_001d;
			IL_001d:
			return (string)obj;
		}
	}

	public string BendingFS
	{
		get
		{
			if (Result == null)
			{
				return "—";
			}
			return $"{Result.RatioStrengthPlastic:F2}";
		}
	}

	public string BendingKL
	{
		get
		{
			if (Result != null)
			{
				if (!(Result.RatioStrengthPlastic > 1.0))
				{
					return "ĐẠT";
				}
				return "FAIL";
			}
			return "—";
		}
	}

	public string StabilityInPlaneFS
	{
		get
		{
			if (Result == null)
			{
				return "—";
			}
			if (!Result.IsBeamCheck)
			{
				return $"{Result.RatioStabilityInPlane:F2}";
			}
			return "LTB";
		}
	}

	public string StabilityInPlaneKL
	{
		get
		{
			if (Result == null)
			{
				return "—";
			}
			if (!Result.IsBeamCheck)
			{
				if (!(Result.RatioStabilityInPlane > 1.0))
				{
					return "ĐẠT";
				}
				return "FAIL";
			}
			return "LTB";
		}
	}

	public string StabilityOutPlaneFS
	{
		get
		{
			if (Result == null)
			{
				return "—";
			}
			return $"{Result.RatioStabilityOutOfPlane:F2}";
		}
	}

	public string StabilityOutPlaneKL
	{
		get
		{
			if (Result != null)
			{
				if (!(Result.RatioStabilityOutOfPlane > 1.0))
				{
					return "ĐẠT";
				}
				return "FAIL";
			}
			return "—";
		}
	}

	public string FlangeRatio
	{
		get
		{
			if (Result != null)
			{
				return $"{Result.LambdaBarF:F2}";
			}
			return "—";
		}
	}

	public string FlangeLimit
	{
		get
		{
			if (Result == null)
			{
				return "—";
			}
			return $"{Result.LambdaBarUf:F2}";
		}
	}

	public string FlangeKL
	{
		get
		{
			if (Result != null)
			{
				if (!(Result.RatioFlange > 1.0))
				{
					return "ĐẠT";
				}
				return "FAIL";
			}
			return "—";
		}
	}

	public string WebLambdaW
	{
		get
		{
			if (Result == null)
			{
				return "—";
			}
			return $"{Result.LambdaBarW:F2}";
		}
	}

	public string WebLimit
	{
		get
		{
			if (Result != null)
			{
				return $"{Result.LambdaBarUw:F2}";
			}
			return "—";
		}
	}

	public string WebKL
	{
		get
		{
			if (Result != null)
			{
				if (!(Result.RatioWeb > 1.0))
				{
					return "ĐẠT";
				}
				return "FAIL";
			}
			return "—";
		}
	}

	public string SlendernessFS
	{
		get
		{
			if (Result != null)
			{
				return $"{Result.RatioSlenderness:F2}";
			}
			return "—";
		}
	}

	public string SlendernessRatioText
	{
		get
		{
			if (Result != null)
			{
				return $"{Result.LamMax:F1}/{Result.LamLimit:F0}";
			}
			return "—";
		}
	}

	public string SlendernessKL
	{
		get
		{
			if (Result != null)
			{
				if (!(Result.RatioSlenderness > 1.0))
				{
					return "ĐẠT";
				}
				return "FAIL";
			}
			return "—";
		}
	}

	public string OverallStatusText
	{
		get
		{
			SteelColumnCheckResult result = Result;
			object obj;
			if (result != null)
			{
				obj = result.OverallText;
				if (obj != null)
				{
					goto IL_001e;
				}
			}
			else
			{
				obj = null;
			}
			obj = "CHƯA TÍNH";
			goto IL_001e;
			IL_001e:
			return (string)obj;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelColumnItem(SteelColumnInput steelColumnInput_1)
	{
		VsJxTfJy97x = steelColumnInput_1 ?? throw new ArgumentNullException("input");
	}

	private void N72xT2Sf07W([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool rR6RoW6eW8lm9yGPQeQe()
	{
		return OwCZt36eSoyRaGJNleLP == null;
	}
}
