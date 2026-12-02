using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Import;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class UnderlayOutline
{
	[CompilerGenerated]
	private readonly IReadOnlyList<DraftPoint> X2NlzzALg3n;

	[CompilerGenerated]
	private readonly UnderlayOutlineKind ODuMVV16OpZ;

	[CompilerGenerated]
	private readonly string fvnMVnynZeL;

	public IReadOnlyList<DraftPoint> Points
	{
		[CompilerGenerated]
		get
		{
			return X2NlzzALg3n;
		}
	}

	public UnderlayOutlineKind Kind
	{
		[CompilerGenerated]
		get
		{
			return ODuMVV16OpZ;
		}
	}

	public string CategoryName
	{
		[CompilerGenerated]
		get
		{
			return fvnMVnynZeL;
		}
	}

	public UnderlayOutline(IReadOnlyList<DraftPoint> ireadOnlyList_1, UnderlayOutlineKind underlayOutlineKind_1, string string_1)
	{
		X2NlzzALg3n = ireadOnlyList_1;
		ODuMVV16OpZ = underlayOutlineKind_1;
		fvnMVnynZeL = string_1;
	}
}
