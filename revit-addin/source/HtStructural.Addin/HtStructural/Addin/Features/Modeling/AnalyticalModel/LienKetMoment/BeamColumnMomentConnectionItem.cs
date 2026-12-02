using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

public sealed class BeamColumnMomentConnectionItem : INotifyPropertyChanged
{
	private BeamColumnMomentDesignInput qobx6jnlTTP;

	private BeamColumnMomentDesignResult UURx6Nf6Yer;

	internal static object AhmE3Q6x0RQfvaCv61P7;

	public BeamColumnMomentDesignInput Input
	{
		get
		{
			return qobx6jnlTTP;
		}
		set
		{
			if (qobx6jnlTTP != value)
			{
				qobx6jnlTTP = value;
				rlTx6mqMig3("Input");
			}
		}
	}

	public BeamColumnMomentDesignResult Result
	{
		get
		{
			return UURx6Nf6Yer;
		}
		set
		{
			if (UURx6Nf6Yer != value)
			{
				UURx6Nf6Yer = value;
				rlTx6mqMig3("Result");
				rlTx6mqMig3("StatusText");
				rlTx6mqMig3("MaxRatioText");
				rlTx6mqMig3("State");
			}
		}
	}

	public string ConnectionId
	{
		get
		{
			BeamColumnMomentDesignInput input = Input;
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
					goto IL_001b;
				}
			}
			obj = "";
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public string BeamName
	{
		get
		{
			BeamColumnMomentDesignInput input = Input;
			object obj;
			if (input != null)
			{
				obj = input.BeamName;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public string ColumnName
	{
		get
		{
			BeamColumnMomentDesignInput input = Input;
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
			obj = "";
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public string Story
	{
		get
		{
			BeamColumnMomentDesignInput input = Input;
			object obj;
			if (input == null)
			{
				obj = null;
			}
			else
			{
				obj = input.Story;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = "";
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public MomentCheckState State => Result?.OverallState ?? MomentCheckState.NotRequired;

	public string StatusText
	{
		get
		{
			if (Result == null)
			{
				return "Chưa tính";
			}
			if (Result.OverallState != MomentCheckState.Pass)
			{
				return "KHÔNG ĐẠT";
			}
			return "ĐẠT";
		}
	}

	public string OverallStatusText => StatusText;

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

	public void rlTx6mqMig3([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool gW3mMc6x2Mi0bhMq9Hn0()
	{
		return AhmE3Q6x0RQfvaCv61P7 == null;
	}
}
