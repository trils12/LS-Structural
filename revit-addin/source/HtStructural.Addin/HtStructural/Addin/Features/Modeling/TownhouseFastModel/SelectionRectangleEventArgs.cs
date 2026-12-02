using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class SelectionRectangleEventArgs : EventArgs
{
	[CompilerGenerated]
	private readonly DraftBounds UxFlKNiabcQ;

	[CompilerGenerated]
	private readonly bool D2HlKcYVwC3;

	[CompilerGenerated]
	private readonly bool wZYlKTeLLT7;

	internal static object iABILrQ0SDBTSStHKCKg;

	public DraftBounds Bounds
	{
		[CompilerGenerated]
		get
		{
			return UxFlKNiabcQ;
		}
	}

	public bool Crossing
	{
		[CompilerGenerated]
		get
		{
			return D2HlKcYVwC3;
		}
	}

	public bool ExtendSelection
	{
		[CompilerGenerated]
		get
		{
			return wZYlKTeLLT7;
		}
	}

	public SelectionRectangleEventArgs(DraftBounds draftBounds_1, bool bool_2, bool bool_3)
	{
		UxFlKNiabcQ = draftBounds_1;
		D2HlKcYVwC3 = bool_2;
		wZYlKTeLLT7 = bool_3;
	}

	internal static bool hNjMSkQ0WJXh1pBmrlhK()
	{
		return iABILrQ0SDBTSStHKCKg == null;
	}
}
