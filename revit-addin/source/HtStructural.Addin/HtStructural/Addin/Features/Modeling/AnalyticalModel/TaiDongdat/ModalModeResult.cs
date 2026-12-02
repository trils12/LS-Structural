using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

public class ModalModeResult
{
	[CompilerGenerated]
	private int IJKxl2dI97b;

	[CompilerGenerated]
	private int XiexlfLALJd;

	[CompilerGenerated]
	private string B4bxlIspMbW = "X";

	[CompilerGenerated]
	private double KI6xlyHxefN;

	[CompilerGenerated]
	private double iedxlSPb3B4;

	[CompilerGenerated]
	private double b4oxlWPyxNp;

	[CompilerGenerated]
	private double gydxl83JLZh;

	[CompilerGenerated]
	private double wvexl5UPh6X;

	[CompilerGenerated]
	private List<ModalStoryForce> gunxluVLvkZ = new List<ModalStoryForce>();

	internal static object JFTqkv6CaqLIT32HQ9fY;

	public int ModeIndex
	{
		[CompilerGenerated]
		get
		{
			return IJKxl2dI97b;
		}
		[CompilerGenerated]
		set
		{
			IJKxl2dI97b = value;
		}
	}

	public int ModeId
	{
		[CompilerGenerated]
		get
		{
			return XiexlfLALJd;
		}
		[CompilerGenerated]
		set
		{
			XiexlfLALJd = value;
		}
	}

	public string Direction
	{
		[CompilerGenerated]
		get
		{
			return B4bxlIspMbW;
		}
		[CompilerGenerated]
		set
		{
			B4bxlIspMbW = value;
		}
	}

	public double Period
	{
		[CompilerGenerated]
		get
		{
			return KI6xlyHxefN;
		}
		[CompilerGenerated]
		set
		{
			KI6xlyHxefN = value;
		}
	}

	public double Sd
	{
		[CompilerGenerated]
		get
		{
			return iedxlSPb3B4;
		}
		[CompilerGenerated]
		set
		{
			iedxlSPb3B4 = value;
		}
	}

	public double MassRatio
	{
		[CompilerGenerated]
		get
		{
			return b4oxlWPyxNp;
		}
		[CompilerGenerated]
		set
		{
			b4oxlWPyxNp = value;
		}
	}

	public double CumulativeMassRatio
	{
		[CompilerGenerated]
		get
		{
			return gydxl83JLZh;
		}
		[CompilerGenerated]
		set
		{
			gydxl83JLZh = value;
		}
	}

	public double Gamma
	{
		[CompilerGenerated]
		get
		{
			return wvexl5UPh6X;
		}
		[CompilerGenerated]
		set
		{
			wvexl5UPh6X = value;
		}
	}

	public List<ModalStoryForce> Stories
	{
		[CompilerGenerated]
		get
		{
			return gunxluVLvkZ;
		}
		[CompilerGenerated]
		set
		{
			gunxluVLvkZ = value;
		}
	}

	public double TotalMass => Stories.Sum((ModalStoryForce s) => s.Mass);

	public double SumMPhi => Stories.Sum((ModalStoryForce s) => s.Mass * s.Phi);

	public double SumMPhi2 => Stories.Sum((ModalStoryForce s) => s.Mass * s.Phi * s.Phi);

	public double TotalForce => Stories.Sum((ModalStoryForce s) => s.Force);

	internal static bool bOER1r6CKcfUqDdShPRE()
	{
		return JFTqkv6CaqLIT32HQ9fY == null;
	}
}
