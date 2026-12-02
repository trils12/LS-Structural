using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal readonly struct FrameSegment2(FramePoint2 framePoint2_2, FramePoint2 framePoint2_3)
{
	[CompilerGenerated]
	private readonly FramePoint2 aBGMuxppG1X = framePoint2_2;

	[CompilerGenerated]
	private readonly FramePoint2 zg4MumsXJlv = framePoint2_3;

	private static object tfFe4jQqhoJuaiTS2HZg;

	public FramePoint2 Start
	{
		[CompilerGenerated]
		get
		{
			return aBGMuxppG1X;
		}
	}

	public FramePoint2 End
	{
		[CompilerGenerated]
		get
		{
			return zg4MumsXJlv;
		}
	}

	public FrameVector2 Direction => End - Start;

	public double Length => Start.RPVMusGe8xZ(End);

	internal static bool yR8Z5ZQqwaj9J542YJUI()
	{
		return tfFe4jQqhoJuaiTS2HZg == null;
	}
}
