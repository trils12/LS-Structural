using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CanvasPointerEventArgs : EventArgs
{
	[CompilerGenerated]
	private readonly ScreenPoint O9elKl58kqI;

	[CompilerGenerated]
	private readonly DraftPoint pAplKMFXyw2;

	[CompilerGenerated]
	private readonly CanvasHitResult? gdTlK9owRZO;

	[CompilerGenerated]
	private readonly SnapResult? t5mlKxlpTbh;

	internal static object? QKdAJiQ0fNptv8HHV3x1;

	public ScreenPoint ScreenPoint
	{
		[CompilerGenerated]
		get
		{
			return O9elKl58kqI;
		}
	}

	public DraftPoint WorldPoint
	{
		[CompilerGenerated]
		get
		{
			return pAplKMFXyw2;
		}
	}

	public CanvasHitResult? Hit
	{
		[CompilerGenerated]
		get
		{
			return gdTlK9owRZO;
		}
	}

	public SnapResult? Snap
	{
		[CompilerGenerated]
		get
		{
			return t5mlKxlpTbh;
		}
	}

	public CanvasPointerEventArgs(ScreenPoint screenPoint_1, DraftPoint draftPoint_1, CanvasHitResult? canvasHitResult_1, SnapResult? snapResult_1)
	{
		O9elKl58kqI = screenPoint_1;
		pAplKMFXyw2 = draftPoint_1;
		gdTlK9owRZO = canvasHitResult_1;
		t5mlKxlpTbh = snapResult_1;
	}

	internal static bool FUGPwhQ0Id2xifRB12f2()
	{
		return QKdAJiQ0fNptv8HHV3x1 == null;
	}
}
