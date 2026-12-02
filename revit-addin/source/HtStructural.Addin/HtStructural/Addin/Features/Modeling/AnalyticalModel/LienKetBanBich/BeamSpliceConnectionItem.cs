using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public sealed class BeamSpliceConnectionItem : INotifyPropertyChanged
{
	private BeamSplicePlateDesignInput xgmxRrRgRUr;

	private BeamSpliceDesignResult J0rxRXZeaao;

	private static object Yscb196l4HJGbkJe6U4j;

	public BeamSplicePlateDesignInput Input
	{
		get
		{
			return xgmxRrRgRUr;
		}
		set
		{
			if (xgmxRrRgRUr != value)
			{
				xgmxRrRgRUr = value;
				GhRxR68vlhI("Input");
			}
		}
	}

	public BeamSpliceDesignResult Result
	{
		get
		{
			return J0rxRXZeaao;
		}
		set
		{
			if (J0rxRXZeaao != value)
			{
				J0rxRXZeaao = value;
				GhRxR68vlhI("Result");
				GhRxR68vlhI("StatusText");
				GhRxR68vlhI("MaxRatioText");
				GhRxR68vlhI("State");
			}
		}
	}

	public string ConnectionId
	{
		get
		{
			BeamSplicePlateDesignInput input = Input;
			object obj;
			if (input == null)
			{
				obj = null;
			}
			else
			{
				obj = input.ConnectionId;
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

	public string BeamName
	{
		get
		{
			BeamSplicePlateDesignInput input = Input;
			object obj;
			if (input == null)
			{
				obj = null;
			}
			else
			{
				obj = input.BeamName;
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

	public string Story
	{
		get
		{
			BeamSplicePlateDesignInput input = Input;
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
			obj = "-";
			goto IL_001e;
			IL_001e:
			return (string)obj;
		}
	}

	public BeamSpliceCheckState State => Result?.OverallState ?? BeamSpliceCheckState.NotRequired;

	public string StatusText
	{
		get
		{
			if (Result == null)
			{
				return "CHUA TINH";
			}
			if (Result.OverallState != BeamSpliceCheckState.Pass)
			{
				return "KHONG DAT";
			}
			return "DAT";
		}
	}

	public string MaxRatioText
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

	public event PropertyChangedEventHandler PropertyChanged;

	public void GhRxR68vlhI([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool bQ0w5v6loO2lHSbkWclF()
	{
		return Yscb196l4HJGbkJe6U4j == null;
	}
}
