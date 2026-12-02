using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

public sealed class SteelBeamClass2CheckResult
{
	[CompilerGenerated]
	private SteelBeamClass2SectionProperties L2dxoRrEBnQ = new SteelBeamClass2SectionProperties();

	[CompilerGenerated]
	private List<SteelBeamClass2CheckItem> zDBxoJ5TZSQ = new List<SteelBeamClass2CheckItem>();

	[CompilerGenerated]
	private List<SteelBeamClass2CalcStep> taIxoDc1XSI = new List<SteelBeamClass2CalcStep>();

	[CompilerGenerated]
	private List<string> S33xobYh8OV = new List<string>();

	[CompilerGenerated]
	private string FS4xovXs4eG = string.Empty;

	[CompilerGenerated]
	private double ELZxoBvqfOx;

	[CompilerGenerated]
	private double lMbxoGyDECq;

	[CompilerGenerated]
	private double DfQxoh2Mtlb;

	[CompilerGenerated]
	private double b0MxowNnEUU;

	[CompilerGenerated]
	private double l3qxoQECLV5;

	[CompilerGenerated]
	private double Efyxo6i1MBZ;

	[CompilerGenerated]
	private double ITuxorklQcZ;

	[CompilerGenerated]
	private double? Gk2xoXSR4OF;

	[CompilerGenerated]
	private double? Rlgxo0HrENX;

	[CompilerGenerated]
	private double jtOxo2rrH2W;

	[CompilerGenerated]
	private double? PZ5xofBIfwL;

	[CompilerGenerated]
	private double s02xoIkHpI8;

	[CompilerGenerated]
	private double INexoyecKbf;

	[CompilerGenerated]
	private double NFLxoSXHoxG;

	[CompilerGenerated]
	private double hJbxoWWeC9t;

	[CompilerGenerated]
	private double gcRxo8gQIY3;

	[CompilerGenerated]
	private double gpoxo5wCjk5;

	[CompilerGenerated]
	private double yEoxouMSXwX;

	[CompilerGenerated]
	private bool ixFxo1ibtq0;

	[CompilerGenerated]
	private bool Mxnxo7A5MQu;

	private static object bq1mDd63uIFjfVhc64Ij;

	public SteelBeamClass2SectionProperties Section
	{
		[CompilerGenerated]
		get
		{
			return L2dxoRrEBnQ;
		}
		[CompilerGenerated]
		set
		{
			L2dxoRrEBnQ = value;
		}
	}

	public List<SteelBeamClass2CheckItem> Checks
	{
		[CompilerGenerated]
		get
		{
			return zDBxoJ5TZSQ;
		}
		[CompilerGenerated]
		set
		{
			zDBxoJ5TZSQ = value;
		}
	}

	public List<SteelBeamClass2CalcStep> ExplanationSteps
	{
		[CompilerGenerated]
		get
		{
			return taIxoDc1XSI;
		}
		[CompilerGenerated]
		set
		{
			taIxoDc1XSI = value;
		}
	}

	public List<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return S33xobYh8OV;
		}
		[CompilerGenerated]
		set
		{
			S33xobYh8OV = value;
		}
	}

	public string FullExplanationText
	{
		[CompilerGenerated]
		get
		{
			return FS4xovXs4eG;
		}
		[CompilerGenerated]
		set
		{
			FS4xovXs4eG = value;
		}
	}

	public double FydMpa
	{
		[CompilerGenerated]
		get
		{
			return ELZxoBvqfOx;
		}
		[CompilerGenerated]
		set
		{
			ELZxoBvqfOx = value;
		}
	}

	public double FvdMpa
	{
		[CompilerGenerated]
		get
		{
			return lMbxoGyDECq;
		}
		[CompilerGenerated]
		set
		{
			lMbxoGyDECq = value;
		}
	}

	public double AlphaF
	{
		[CompilerGenerated]
		get
		{
			return DfQxoh2Mtlb;
		}
		[CompilerGenerated]
		set
		{
			DfQxoh2Mtlb = value;
		}
	}

	public double Cx
	{
		[CompilerGenerated]
		get
		{
			return b0MxowNnEUU;
		}
		[CompilerGenerated]
		set
		{
			b0MxowNnEUU = value;
		}
	}

	public double Beta
	{
		[CompilerGenerated]
		get
		{
			return l3qxoQECLV5;
		}
		[CompilerGenerated]
		set
		{
			l3qxoQECLV5 = value;
		}
	}

	public double CxTau
	{
		[CompilerGenerated]
		get
		{
			return Efyxo6i1MBZ;
		}
		[CompilerGenerated]
		set
		{
			Efyxo6i1MBZ = value;
		}
	}

	public double AlphaLTB
	{
		[CompilerGenerated]
		get
		{
			return ITuxorklQcZ;
		}
		[CompilerGenerated]
		set
		{
			ITuxorklQcZ = value;
		}
	}

	public double? Phi1
	{
		[CompilerGenerated]
		get
		{
			return Gk2xoXSR4OF;
		}
		[CompilerGenerated]
		set
		{
			Gk2xoXSR4OF = value;
		}
	}

	public double? PhiBElastic
	{
		[CompilerGenerated]
		get
		{
			return Rlgxo0HrENX;
		}
		[CompilerGenerated]
		set
		{
			Rlgxo0HrENX = value;
		}
	}

	public double C1x
	{
		[CompilerGenerated]
		get
		{
			return jtOxo2rrH2W;
		}
		[CompilerGenerated]
		set
		{
			jtOxo2rrH2W = value;
		}
	}

	public double? PhiBPlastic
	{
		[CompilerGenerated]
		get
		{
			return PZ5xofBIfwL;
		}
		[CompilerGenerated]
		set
		{
			PZ5xofBIfwL = value;
		}
	}

	public double LambdaW
	{
		[CompilerGenerated]
		get
		{
			return s02xoIkHpI8;
		}
		[CompilerGenerated]
		set
		{
			s02xoIkHpI8 = value;
		}
	}

	public double LambdaF
	{
		[CompilerGenerated]
		get
		{
			return INexoyecKbf;
		}
		[CompilerGenerated]
		set
		{
			INexoyecKbf = value;
		}
	}

	public double LambdaUfPlastic
	{
		[CompilerGenerated]
		get
		{
			return NFLxoSXHoxG;
		}
		[CompilerGenerated]
		set
		{
			NFLxoSXHoxG = value;
		}
	}

	public double LambdaUw
	{
		[CompilerGenerated]
		get
		{
			return hJbxoWWeC9t;
		}
		[CompilerGenerated]
		set
		{
			hJbxoWWeC9t = value;
		}
	}

	public double Delta
	{
		[CompilerGenerated]
		get
		{
			return gcRxo8gQIY3;
		}
		[CompilerGenerated]
		set
		{
			gcRxo8gQIY3 = value;
		}
	}

	public double LambdaB
	{
		[CompilerGenerated]
		get
		{
			return gpoxo5wCjk5;
		}
		[CompilerGenerated]
		set
		{
			gpoxo5wCjk5 = value;
		}
	}

	public double LambdaUb
	{
		[CompilerGenerated]
		get
		{
			return yEoxouMSXwX;
		}
		[CompilerGenerated]
		set
		{
			yEoxouMSXwX = value;
		}
	}

	public string ScopeText => string.Join("\n", Warnings);

	public bool IsComplete
	{
		[CompilerGenerated]
		get
		{
			return ixFxo1ibtq0;
		}
		[CompilerGenerated]
		set
		{
			ixFxo1ibtq0 = value;
		}
	}

	public bool IsPass
	{
		[CompilerGenerated]
		get
		{
			return Mxnxo7A5MQu;
		}
		[CompilerGenerated]
		set
		{
			Mxnxo7A5MQu = value;
		}
	}

	public string OverallText
	{
		get
		{
			if (Checks == null || Checks.Count == 0)
			{
				return "CHƯA TÍNH";
			}
			if (!IsPass || Checks.Any((SteelBeamClass2CheckItem x) => x.State == SteelBeamCheckState.Fail))
			{
				return "KHÔNG ĐẠT";
			}
			if (IsComplete && !Checks.Any((SteelBeamClass2CheckItem x) => x.State == SteelBeamCheckState.Review || x.State == SteelBeamCheckState.NotChecked))
			{
				return "ĐẠT";
			}
			return "CẦN XEM XÉT";
		}
	}

	public double MaxRatio
	{
		get
		{
			double num = 0.0;
			if (Checks != null)
			{
				foreach (SteelBeamClass2CheckItem check in Checks)
				{
					if (check.Ratio.HasValue && check.Ratio.Value > num)
					{
						num = check.Ratio.Value;
					}
				}
				return num;
			}
			return 0.0;
		}
	}

	public string MaxRatioCheckName
	{
		get
		{
			if (Checks != null && Checks.Count != 0)
			{
				SteelBeamClass2CheckItem steelBeamClass2CheckItem = null;
				double num = -1.0;
				foreach (SteelBeamClass2CheckItem check in Checks)
				{
					if (check.Ratio.HasValue && check.Ratio.Value > num)
					{
						num = check.Ratio.Value;
						steelBeamClass2CheckItem = check;
					}
				}
				if (steelBeamClass2CheckItem != null)
				{
					return $"{steelBeamClass2CheckItem.Name} ({num:P1})";
				}
				return string.Empty;
			}
			return string.Empty;
		}
	}

	internal static bool D7UieG6317PFvNiObiO1()
	{
		return bq1mDd63uIFjfVhc64Ij == null;
	}
}
