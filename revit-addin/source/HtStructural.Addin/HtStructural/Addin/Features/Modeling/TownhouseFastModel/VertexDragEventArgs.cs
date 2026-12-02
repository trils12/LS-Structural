using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class VertexDragEventArgs : EventArgs
{
	[CompilerGenerated]
	private readonly DraftEntityId DwplKPtwE37;

	[CompilerGenerated]
	private readonly int nEElKRegmKR;

	[CompilerGenerated]
	private readonly DraftPoint hbflKJwWNI5;

	private static object fJNvLjQ05C1A1aeA7dhI;

	public DraftEntityId EntityId
	{
		[CompilerGenerated]
		get
		{
			return DwplKPtwE37;
		}
	}

	public int VertexIndex
	{
		[CompilerGenerated]
		get
		{
			return nEElKRegmKR;
		}
	}

	public DraftPoint TargetPoint
	{
		[CompilerGenerated]
		get
		{
			return hbflKJwWNI5;
		}
	}

	public VertexDragEventArgs(DraftEntityId draftEntityId_1, int int_1, DraftPoint draftPoint_1)
	{
		DwplKPtwE37 = draftEntityId_1;
		nEElKRegmKR = int_1;
		hbflKJwWNI5 = draftPoint_1;
	}

	internal static bool KStaQrQ0umLjKIlhQUbR()
	{
		return fJNvLjQ05C1A1aeA7dhI == null;
	}
}
