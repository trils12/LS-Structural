using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public sealed class BeamSpliceCheckItem
{
	[CompilerGenerated]
	private int WA8xZpknUtV;

	[CompilerGenerated]
	private string I7bxZtTdH42;

	[CompilerGenerated]
	private string sQBxZzwKUof;

	[CompilerGenerated]
	private string JbuxPVdUQ9B;

	[CompilerGenerated]
	private string QeYxPnMXkwj;

	[CompilerGenerated]
	private string RRbxPsl9lgX;

	[CompilerGenerated]
	private string eOFxPHcN1NP;

	[CompilerGenerated]
	private string KwfxPU9fExf;

	[CompilerGenerated]
	private double yQuxPLXj1Hs;

	[CompilerGenerated]
	private BeamSpliceCheckState PqtxPCfvVCm;

	[CompilerGenerated]
	private string y6AxPiF0R1W;

	internal static object bNKkuO6l6x54ZU1KW6hE;

	public int Stt
	{
		[CompilerGenerated]
		get
		{
			return WA8xZpknUtV;
		}
		[CompilerGenerated]
		set
		{
			WA8xZpknUtV = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return I7bxZtTdH42;
		}
		[CompilerGenerated]
		set
		{
			I7bxZtTdH42 = value;
		}
	}

	public string StandardClause
	{
		[CompilerGenerated]
		get
		{
			return sQBxZzwKUof;
		}
		[CompilerGenerated]
		set
		{
			sQBxZzwKUof = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return JbuxPVdUQ9B;
		}
		[CompilerGenerated]
		set
		{
			JbuxPVdUQ9B = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return QeYxPnMXkwj;
		}
		[CompilerGenerated]
		set
		{
			QeYxPnMXkwj = value;
		}
	}

	public string Demand
	{
		[CompilerGenerated]
		get
		{
			return RRbxPsl9lgX;
		}
		[CompilerGenerated]
		set
		{
			RRbxPsl9lgX = value;
		}
	}

	public string Capacity
	{
		[CompilerGenerated]
		get
		{
			return eOFxPHcN1NP;
		}
		[CompilerGenerated]
		set
		{
			eOFxPHcN1NP = value;
		}
	}

	public string ResultComparison
	{
		[CompilerGenerated]
		get
		{
			return KwfxPU9fExf;
		}
		[CompilerGenerated]
		set
		{
			KwfxPU9fExf = value;
		}
	}

	public double Ratio
	{
		[CompilerGenerated]
		get
		{
			return yQuxPLXj1Hs;
		}
		[CompilerGenerated]
		set
		{
			yQuxPLXj1Hs = value;
		}
	}

	public string RatioText
	{
		get
		{
			if (State != BeamSpliceCheckState.NotRequired)
			{
				return $"{Ratio * 100.0:F1}%";
			}
			return "—";
		}
	}

	public BeamSpliceCheckState State
	{
		[CompilerGenerated]
		get
		{
			return PqtxPCfvVCm;
		}
		[CompilerGenerated]
		set
		{
			PqtxPCfvVCm = value;
		}
	}

	public string StateText => State switch
	{
		BeamSpliceCheckState.Review => "REVIEW", 
		BeamSpliceCheckState.Pass => "PASS", 
		BeamSpliceCheckState.Fail => "FAIL", 
		_ => "INFO", 
	};

	public string GovCombo
	{
		[CompilerGenerated]
		get
		{
			return y6AxPiF0R1W;
		}
		[CompilerGenerated]
		set
		{
			y6AxPiF0R1W = value;
		}
	}

	internal static bool oad2ZD6lrnQrn4ilk8c7()
	{
		return bNKkuO6l6x54ZU1KW6hE == null;
	}
}
