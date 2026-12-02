using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public sealed class FinPlateConnectionItem : FinPlateObservableBase
{
	[CompilerGenerated]
	private FinPlateInput qALxv6HDGYL = new FinPlateInput();

	[CompilerGenerated]
	private ObservableCollection<FinPlateCombo> fy1xvrSYcUu = new ObservableCollection<FinPlateCombo>();

	[CompilerGenerated]
	private FinPlateDesignResult qFHxvX9gQnL;

	[CompilerGenerated]
	private bool K8Exv0E0cd7 = true;

	private static object YVnNH46MFXv5ceUTRoQJ;

	public FinPlateInput Input
	{
		[CompilerGenerated]
		get
		{
			return qALxv6HDGYL;
		}
		[CompilerGenerated]
		set
		{
			qALxv6HDGYL = value;
		}
	}

	public ObservableCollection<FinPlateCombo> Combos
	{
		[CompilerGenerated]
		get
		{
			return fy1xvrSYcUu;
		}
		[CompilerGenerated]
		set
		{
			fy1xvrSYcUu = value;
		}
	}

	public FinPlateDesignResult Result
	{
		[CompilerGenerated]
		get
		{
			return qFHxvX9gQnL;
		}
		[CompilerGenerated]
		set
		{
			qFHxvX9gQnL = value;
		}
	}

	public bool Dirty
	{
		[CompilerGenerated]
		get
		{
			return K8Exv0E0cd7;
		}
		[CompilerGenerated]
		set
		{
			K8Exv0E0cd7 = value;
		}
	}

	public string Id => Input.ConnectionId;

	public string Beam => Input.SecondaryName;

	public string ConnectionId => Id;

	public string BeamName => Beam;

	public string State
	{
		get
		{
			object obj;
			if (Dirty)
			{
				obj = "Cần tính lại";
				goto IL_000e;
			}
			FinPlateDesignResult result = Result;
			if (result == null)
			{
				obj = null;
			}
			else
			{
				obj = result.State;
				if (obj != null)
				{
					goto IL_000e;
				}
			}
			return "Chưa tính";
			IL_000e:
			return (string)obj;
		}
	}

	public string OverallStatusText => State;

	public string Ratio
	{
		get
		{
			if (Dirty || Result == null)
			{
				return "—";
			}
			return Result.MaxRatio.ToString("0.000");
		}
	}

	public string RatioPercent
	{
		get
		{
			if (!Dirty && Result != null)
			{
				return $"{Result.MaxRatio:P1}";
			}
			return "—";
		}
	}

	public string MaxRatioText => RatioPercent;

	public void Refresh()
	{
		l8bxbmtgAMW("Id");
		l8bxbmtgAMW("ConnectionId");
		l8bxbmtgAMW("Beam");
		l8bxbmtgAMW("BeamName");
		l8bxbmtgAMW("State");
		l8bxbmtgAMW("OverallStatusText");
		l8bxbmtgAMW("Ratio");
		l8bxbmtgAMW("RatioPercent");
		l8bxbmtgAMW("MaxRatioText");
		l8bxbmtgAMW("Result");
	}

	internal static bool psDhpE6MYNWEQYu0qvZk()
	{
		return YVnNH46MFXv5ceUTRoQJ == null;
	}
}
