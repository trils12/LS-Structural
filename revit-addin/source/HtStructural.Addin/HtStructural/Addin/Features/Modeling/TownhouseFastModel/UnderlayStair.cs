using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class UnderlayStair
{
	[CompilerGenerated]
	private readonly IReadOnlyList<DraftPoint> DjglzINSuts;

	[CompilerGenerated]
	private readonly IReadOnlyList<DraftSegment> JkOlzyDMLsS;

	[CompilerGenerated]
	private readonly string bgmlzSUTimK;

	public IReadOnlyList<DraftPoint> Boundary
	{
		[CompilerGenerated]
		get
		{
			return DjglzINSuts;
		}
	}

	public IReadOnlyList<DraftSegment> RiserLines
	{
		[CompilerGenerated]
		get
		{
			return JkOlzyDMLsS;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return bgmlzSUTimK;
		}
	}

	public UnderlayStair(IReadOnlyList<DraftPoint> ireadOnlyList_2, IReadOnlyList<DraftSegment> ireadOnlyList_3, string string_1)
	{
		DjglzINSuts = ireadOnlyList_2;
		JkOlzyDMLsS = ireadOnlyList_3;
		bgmlzSUTimK = string_1;
	}
}
