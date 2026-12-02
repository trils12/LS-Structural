using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct WallEdgeSegment(DraftPoint draftPoint_2, DraftPoint draftPoint_3, bool bool_2, bool bool_3 = false)
{
	[CompilerGenerated]
	private readonly DraftPoint hdvlk3xxvX9 = draftPoint_2;

	[CompilerGenerated]
	private readonly DraftPoint l47lkZ570Yu = draftPoint_3;

	[CompilerGenerated]
	private readonly bool LtalkPj2axH = bool_2;

	[CompilerGenerated]
	private readonly bool HN5lkRsbAc4 = bool_3;

	internal static object jHNxKKQ2vtdlFNMippja;

	public DraftPoint Start
	{
		[CompilerGenerated]
		get
		{
			return hdvlk3xxvX9;
		}
	}

	public DraftPoint End
	{
		[CompilerGenerated]
		get
		{
			return l47lkZ570Yu;
		}
	}

	public bool IsExterior
	{
		[CompilerGenerated]
		get
		{
			return LtalkPj2axH;
		}
	}

	public bool IsEndCap
	{
		[CompilerGenerated]
		get
		{
			return HN5lkRsbAc4;
		}
	}

	public double Length => Math.Sqrt((End.X - Start.X) * (End.X - Start.X) + (End.Y - Start.Y) * (End.Y - Start.Y));

	internal static bool AkUupKQ2B7qXTDM6BFET()
	{
		return jHNxKKQ2vtdlFNMippja == null;
	}
}
