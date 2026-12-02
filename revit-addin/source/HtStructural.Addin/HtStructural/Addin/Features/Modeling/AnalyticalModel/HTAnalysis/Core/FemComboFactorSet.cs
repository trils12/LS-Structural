using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class FemComboFactorSet
{
	[CompilerGenerated]
	private string IM2NGdcHWAY = "UCOMBO1";

	[CompilerGenerated]
	private double iEaNGpu6nh3 = 1.2;

	[CompilerGenerated]
	private double ixMNGt6f80n = 1.2;

	[CompilerGenerated]
	private double BdaNGzjLukn = 1.2;

	[CompilerGenerated]
	private double sttNhVHuRaR = 1.2;

	[CompilerGenerated]
	private double JsUNhnfOcBp;

	[CompilerGenerated]
	private double FRCNhsiSXR3;

	internal static object sBimFI6otKNuaaUkmevB;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return IM2NGdcHWAY;
		}
		[CompilerGenerated]
		set
		{
			IM2NGdcHWAY = value;
		}
	}

	public double FactorSW
	{
		[CompilerGenerated]
		get
		{
			return iEaNGpu6nh3;
		}
		[CompilerGenerated]
		set
		{
			iEaNGpu6nh3 = value;
		}
	}

	public double FactorWall
	{
		[CompilerGenerated]
		get
		{
			return ixMNGt6f80n;
		}
		[CompilerGenerated]
		set
		{
			ixMNGt6f80n = value;
		}
	}

	public double FactorSDL
	{
		[CompilerGenerated]
		get
		{
			return BdaNGzjLukn;
		}
		[CompilerGenerated]
		set
		{
			BdaNGzjLukn = value;
		}
	}

	public double FactorLL
	{
		[CompilerGenerated]
		get
		{
			return sttNhVHuRaR;
		}
		[CompilerGenerated]
		set
		{
			sttNhVHuRaR = value;
		}
	}

	public double FactorWx
	{
		[CompilerGenerated]
		get
		{
			return JsUNhnfOcBp;
		}
		[CompilerGenerated]
		set
		{
			JsUNhnfOcBp = value;
		}
	}

	public double FactorWy
	{
		[CompilerGenerated]
		get
		{
			return FRCNhsiSXR3;
		}
		[CompilerGenerated]
		set
		{
			FRCNhsiSXR3 = value;
		}
	}

	public static FemComboFactorSet QwNNGocFDGH()
	{
		return new FemComboFactorSet
		{
			Name = "UCOMBO1",
			FactorSW = 1.2,
			FactorWall = 1.2,
			FactorSDL = 1.2,
			FactorLL = 1.2,
			FactorWx = 0.0,
			FactorWy = 0.0
		};
	}

	public static FemComboFactorSet V2MNGkMxdWV()
	{
		return new FemComboFactorSet
		{
			Name = "Dead",
			FactorSW = 1.0,
			FactorWall = 0.0,
			FactorSDL = 0.0,
			FactorLL = 0.0,
			FactorWx = 0.0,
			FactorWy = 0.0
		};
	}

	public static FemComboFactorSet RkSNGAN0gae()
	{
		return new FemComboFactorSet
		{
			Name = "WALL",
			FactorSW = 0.0,
			FactorWall = 1.0,
			FactorSDL = 0.0,
			FactorLL = 0.0,
			FactorWx = 0.0,
			FactorWy = 0.0
		};
	}

	public static FemComboFactorSet pEGNGFaFc07()
	{
		return new FemComboFactorSet
		{
			Name = "SDL",
			FactorSW = 0.0,
			FactorWall = 0.0,
			FactorSDL = 1.0,
			FactorLL = 0.0,
			FactorWx = 0.0,
			FactorWy = 0.0
		};
	}

	public static FemComboFactorSet KGXNGYXFYII()
	{
		return new FemComboFactorSet
		{
			Name = "LL",
			FactorSW = 0.0,
			FactorWall = 0.0,
			FactorSDL = 0.0,
			FactorLL = 1.0,
			FactorWx = 0.0,
			FactorWy = 0.0
		};
	}

	internal static bool q1cbyP6ozaQInQa3J0I8()
	{
		return sBimFI6otKNuaaUkmevB == null;
	}
}
