using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public sealed class FinPlateComboResult
{
	[CompilerGenerated]
	private string AwGxvUKWHwN;

	[CompilerGenerated]
	private double jW5xvLEqwk9;

	[CompilerGenerated]
	private double aPnxvCQpsZK;

	[CompilerGenerated]
	private double H5lxviumRSJ;

	[CompilerGenerated]
	private double QjZxvewOfVV;

	[CompilerGenerated]
	private double lYixvl7fij6;

	[CompilerGenerated]
	private List<FinPlateBoltResult> cbjxvMQHboS = new List<FinPlateBoltResult>();

	[CompilerGenerated]
	private List<FinPlateCheckItem> QVOxv9kxN2s = new List<FinPlateCheckItem>();

	[CompilerGenerated]
	private double B9qxvxA88Xu;

	[CompilerGenerated]
	private double nA4xvmUgI7X;

	[CompilerGenerated]
	private double VAsxvj1VFsP;

	[CompilerGenerated]
	private double DaNxvNH7Ani;

	[CompilerGenerated]
	private double? KwUxvcKyWTI;

	[CompilerGenerated]
	private double oOxxvTeSZlK;

	private static object JInx336MKxcb4sXWalIK;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return AwGxvUKWHwN;
		}
		[CompilerGenerated]
		set
		{
			AwGxvUKWHwN = value;
		}
	}

	public double N
	{
		[CompilerGenerated]
		get
		{
			return jW5xvLEqwk9;
		}
		[CompilerGenerated]
		set
		{
			jW5xvLEqwk9 = value;
		}
	}

	public double V
	{
		[CompilerGenerated]
		get
		{
			return aPnxvCQpsZK;
		}
		[CompilerGenerated]
		set
		{
			aPnxvCQpsZK = value;
		}
	}

	public double M
	{
		[CompilerGenerated]
		get
		{
			return H5lxviumRSJ;
		}
		[CompilerGenerated]
		set
		{
			H5lxviumRSJ = value;
		}
	}

	public double BoltMoment
	{
		[CompilerGenerated]
		get
		{
			return QjZxvewOfVV;
		}
		[CompilerGenerated]
		set
		{
			QjZxvewOfVV = value;
		}
	}

	public double WeldMoment
	{
		[CompilerGenerated]
		get
		{
			return lYixvl7fij6;
		}
		[CompilerGenerated]
		set
		{
			lYixvl7fij6 = value;
		}
	}

	public List<FinPlateBoltResult> Bolts
	{
		[CompilerGenerated]
		get
		{
			return cbjxvMQHboS;
		}
		[CompilerGenerated]
		set
		{
			cbjxvMQHboS = value;
		}
	}

	public List<FinPlateCheckItem> Checks
	{
		[CompilerGenerated]
		get
		{
			return QVOxv9kxN2s;
		}
		[CompilerGenerated]
		set
		{
			QVOxv9kxN2s = value;
		}
	}

	public double MaxRatio => (from x in Checks
		where x.Ratio.HasValue
		select x.Ratio.Value).DefaultIfEmpty(0.0).Max();

	public string State => FinPlateDesignResult.GcUxvPu7pqB(Checks);

	public double BoltShearRatio
	{
		[CompilerGenerated]
		get
		{
			return B9qxvxA88Xu;
		}
		[CompilerGenerated]
		set
		{
			B9qxvxA88Xu = value;
		}
	}

	public string BoltShearRatioText => $"{BoltShearRatio:P1}";

	public string BoltShearStateText
	{
		get
		{
			if (!(BoltShearRatio > 1.0))
			{
				return "ĐẠT";
			}
			return "KHÔNG ĐẠT";
		}
	}

	public double BoltBearingRatio
	{
		[CompilerGenerated]
		get
		{
			return nA4xvmUgI7X;
		}
		[CompilerGenerated]
		set
		{
			nA4xvmUgI7X = value;
		}
	}

	public string BoltBearingRatioText => $"{BoltBearingRatio:P1}";

	public string BoltBearingStateText
	{
		get
		{
			if (!(BoltBearingRatio > 1.0))
			{
				return "ĐẠT";
			}
			return "KHÔNG ĐẠT";
		}
	}

	public double PlateRatio
	{
		[CompilerGenerated]
		get
		{
			return VAsxvj1VFsP;
		}
		[CompilerGenerated]
		set
		{
			VAsxvj1VFsP = value;
		}
	}

	public string PlateRatioText => $"{PlateRatio:P1}";

	public string PlateStateText
	{
		get
		{
			if (!(PlateRatio > 1.0))
			{
				return "ĐẠT";
			}
			return "KHÔNG ĐẠT";
		}
	}

	public double WeldRatio
	{
		[CompilerGenerated]
		get
		{
			return DaNxvNH7Ani;
		}
		[CompilerGenerated]
		set
		{
			DaNxvNH7Ani = value;
		}
	}

	public string WeldRatioText => $"{WeldRatio:P1}";

	public string WeldStateText
	{
		get
		{
			if (!(WeldRatio > 1.0))
			{
				return "ĐẠT";
			}
			return "KHÔNG ĐẠT";
		}
	}

	public double? BlockShearRatio
	{
		[CompilerGenerated]
		get
		{
			return KwUxvcKyWTI;
		}
		[CompilerGenerated]
		set
		{
			KwUxvcKyWTI = value;
		}
	}

	public string BlockShearRatioText
	{
		get
		{
			if (!BlockShearRatio.HasValue)
			{
				return "—";
			}
			return $"{BlockShearRatio.Value:P1}";
		}
	}

	public string BlockShearStateText
	{
		get
		{
			if (BlockShearRatio.HasValue)
			{
				if (!(BlockShearRatio.Value > 1.0))
				{
					return "ĐẠT";
				}
				return "KHÔNG ĐẠT";
			}
			return "—";
		}
	}

	public double PrimaryWebRatio
	{
		[CompilerGenerated]
		get
		{
			return oOxxvTeSZlK;
		}
		[CompilerGenerated]
		set
		{
			oOxxvTeSZlK = value;
		}
	}

	public string PrimaryWebRatioText => $"{PrimaryWebRatio:P1}";

	public string PrimaryWebStateText
	{
		get
		{
			if (!(PrimaryWebRatio > 1.0))
			{
				return "ĐẠT";
			}
			return "KHÔNG ĐẠT";
		}
	}

	public string MaxRatioText => $"{MaxRatio:P1}";

	public string StateText
	{
		get
		{
			if (!(State == "Đạt"))
			{
				if (!(State == "Không đạt"))
				{
					return State.ToUpper();
				}
				return "KHÔNG ĐẠT";
			}
			return "ĐẠT";
		}
	}

	public IEnumerable<FinPlateCheckItem> PlateAndBlockChecks => Checks.Where((FinPlateCheckItem c) => c.Code.StartsWith("P") || c.Code.StartsWith("W") || c.Code.StartsWith("BLOCK") || c.Code == "STAB" || c.Code == "PRIMARY");

	internal static bool GLYLBU6MEG8VBCnhpZtw()
	{
		return JInx336MKxcb4sXWalIK == null;
	}
}
