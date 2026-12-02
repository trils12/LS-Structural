using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal readonly struct FrameSegment3(FramePoint3 framePoint3_2, FramePoint3 framePoint3_3)
{
	[CompilerGenerated]
	private readonly FramePoint3 OOsMuhatY8G = framePoint3_2;

	[CompilerGenerated]
	private readonly FramePoint3 LGhMuwRS4xf = framePoint3_3;

	private static object pXED3vQqIdfpeHdBM84S;

	public FramePoint3 Start
	{
		[CompilerGenerated]
		get
		{
			return OOsMuhatY8G;
		}
	}

	public FramePoint3 End
	{
		[CompilerGenerated]
		get
		{
			return LGhMuwRS4xf;
		}
	}

	public FrameVector3 Direction => End - Start;

	public double Length => Start.NFBMucYA1gb(End);

	internal static bool KRuW12QqyFlVtfZ32H3H()
	{
		return pXED3vQqIdfpeHdBM84S == null;
	}
}
