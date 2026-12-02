using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class ElementsSelectedEventArgs : EventArgs
{
	[CompilerGenerated]
	private readonly IReadOnlyCollection<DraftEntityId> Lwrl4S2edDm;

	[CompilerGenerated]
	private readonly bool xstl4W5WZFd;

	public IReadOnlyCollection<DraftEntityId> ElementIds
	{
		[CompilerGenerated]
		get
		{
			return Lwrl4S2edDm;
		}
	}

	public bool IsExtended
	{
		[CompilerGenerated]
		get
		{
			return xstl4W5WZFd;
		}
	}

	public ElementsSelectedEventArgs(IReadOnlyCollection<DraftEntityId> ireadOnlyCollection_1, bool bool_1)
	{
		Lwrl4S2edDm = ireadOnlyCollection_1;
		xstl4W5WZFd = bool_1;
	}
}
