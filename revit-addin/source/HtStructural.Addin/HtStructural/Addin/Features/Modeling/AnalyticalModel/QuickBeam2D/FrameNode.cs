using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D;

public class FrameNode
{
	[CompilerGenerated]
	private int PnWjkbnka3f;

	[CompilerGenerated]
	private double KUFjkvQWtuf;

	[CompilerGenerated]
	private double HKFjkBdu3kV;

	[CompilerGenerated]
	private FrameSupportType dKtjkGCac1k;

	[CompilerGenerated]
	private int TaujkhMwAbi = -1;

	[CompilerGenerated]
	private int cFXjkwX0Zvh = -1;

	[CompilerGenerated]
	private int OuWjkQOhQ1s = -1;

	internal static object LB5Y4C61NoB3PfFMlacC;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return PnWjkbnka3f;
		}
		[CompilerGenerated]
		set
		{
			PnWjkbnka3f = value;
		}
	}

	public double X
	{
		[CompilerGenerated]
		get
		{
			return KUFjkvQWtuf;
		}
		[CompilerGenerated]
		set
		{
			KUFjkvQWtuf = value;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return HKFjkBdu3kV;
		}
		[CompilerGenerated]
		set
		{
			HKFjkBdu3kV = value;
		}
	}

	public FrameSupportType SupportType
	{
		[CompilerGenerated]
		get
		{
			return dKtjkGCac1k;
		}
		[CompilerGenerated]
		set
		{
			dKtjkGCac1k = value;
		}
	}

	public bool FixUx
	{
		get
		{
			if (SupportType == FrameSupportType.Fixed || SupportType == FrameSupportType.Pin)
			{
				return true;
			}
			return SupportType == FrameSupportType.RollerX;
		}
	}

	public bool FixUy
	{
		get
		{
			if (SupportType == FrameSupportType.Fixed || SupportType == FrameSupportType.Pin)
			{
				return true;
			}
			return SupportType == FrameSupportType.RollerY;
		}
	}

	public bool FixRz => SupportType == FrameSupportType.Fixed;

	public int DofUx
	{
		[CompilerGenerated]
		get
		{
			return TaujkhMwAbi;
		}
		[CompilerGenerated]
		set
		{
			TaujkhMwAbi = value;
		}
	}

	public int DofUy
	{
		[CompilerGenerated]
		get
		{
			return cFXjkwX0Zvh;
		}
		[CompilerGenerated]
		set
		{
			cFXjkwX0Zvh = value;
		}
	}

	public int DofRz
	{
		[CompilerGenerated]
		get
		{
			return OuWjkQOhQ1s;
		}
		[CompilerGenerated]
		set
		{
			OuWjkQOhQ1s = value;
		}
	}

	public FrameNode()
	{
	}

	public FrameNode(int int_3, double double_2, double double_3, FrameSupportType frameSupportType_1 = FrameSupportType.Free)
	{
		Id = int_3;
		X = double_2;
		Y = double_3;
		SupportType = frameSupportType_1;
	}

	public FrameNode oD2jkDbgYOH()
	{
		return new FrameNode
		{
			Id = Id,
			X = X,
			Y = Y,
			SupportType = SupportType
		};
	}

	internal static bool GZ1swZ61cwaWMD4F961r()
	{
		return LB5Y4C61NoB3PfFMlacC == null;
	}
}
