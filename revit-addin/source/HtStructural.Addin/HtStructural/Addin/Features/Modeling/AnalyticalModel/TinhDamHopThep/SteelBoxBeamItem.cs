using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamHopThep;

public class SteelBoxBeamItem : INotifyPropertyChanged
{
	private SteelBoxBeamInput GutxakX731f;

	private SteelBoxBeamCheckResult vokxaAseMXY;

	private static object LbgJXW6T7d0j3x8rnyVQ;

	public SteelBoxBeamInput Input
	{
		get
		{
			return GutxakX731f;
		}
		set
		{
			GutxakX731f = value;
			JfexaoXEmQr("Input");
		}
	}

	public SteelBoxBeamCheckResult Result
	{
		get
		{
			return vokxaAseMXY;
		}
		set
		{
			vokxaAseMXY = value;
			JfexaoXEmQr("Result");
			JfexaoXEmQr("OverallStateText");
			JfexaoXEmQr("MaxRatioPercent");
			JfexaoXEmQr("ShearRatioText");
			JfexaoXEmQr("ElasticRatioText");
			JfexaoXEmQr("PlasticRatioText");
			JfexaoXEmQr("LtbRatioText");
			JfexaoXEmQr("WebRatioText");
			JfexaoXEmQr("FlangeRatioText");
		}
	}

	public string OverallStateText
	{
		get
		{
			SteelBoxBeamCheckResult result = Result;
			object obj;
			if (result != null)
			{
				obj = result.OverallText;
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			else
			{
				obj = null;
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

	public string ShearRatioText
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

	public string ElasticRatioText
	{
		get
		{
			if (Result?.Checks != null && Result.Checks.Count > 1 && Result.Checks[1].Ratio.HasValue)
			{
				return $"{Result.Checks[1].Ratio.Value * 100.0:F1}%";
			}
			return "—";
		}
	}

	public string PlasticRatioText
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 2 || !Result.Checks[2].Ratio.HasValue)
			{
				return "—";
			}
			return $"{Result.Checks[2].Ratio.Value * 100.0:F1}%";
		}
	}

	public string LtbRatioText
	{
		get
		{
			if (Result?.Checks == null || Result.Checks.Count <= 3 || !Result.Checks[3].Ratio.HasValue)
			{
				return "—";
			}
			return $"{Result.Checks[3].Ratio.Value * 100.0:F1}%";
		}
	}

	public string WebRatioText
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

	public string FlangeRatioText
	{
		get
		{
			if (Result?.Checks != null && Result.Checks.Count > 5 && Result.Checks[5].Ratio.HasValue)
			{
				return $"{Result.Checks[5].Ratio.Value * 100.0:F1}%";
			}
			return "—";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelBoxBeamItem(SteelBoxBeamInput steelBoxBeamInput_1)
	{
		GutxakX731f = steelBoxBeamInput_1 ?? throw new ArgumentNullException("input");
	}

	protected void JfexaoXEmQr([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool uVTxkX6TOWVB43BVFyxf()
	{
		return LbgJXW6T7d0j3x8rnyVQ == null;
	}
}
