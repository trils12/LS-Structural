using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class NativeFamilyCheckResult
{
	[CompilerGenerated]
	private readonly IReadOnlyList<string> dSOMyWAyJ9g;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> VOwMy8VLN4r;

	private static object pRigSaQ7LmQtRejHTYGu;

	public IReadOnlyList<string> Errors
	{
		[CompilerGenerated]
		get
		{
			return dSOMyWAyJ9g;
		}
	}

	public IReadOnlyList<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return VOwMy8VLN4r;
		}
	}

	public bool CanUseNativeFamily => Errors.Count == 0;

	public NativeFamilyCheckResult(IEnumerable<string> ienumerable_0, IEnumerable<string> ienumerable_1)
	{
		dSOMyWAyJ9g = new ReadOnlyCollection<string>((ienumerable_0 ?? throw new ArgumentNullException("errors")).ToList());
		VOwMy8VLN4r = new ReadOnlyCollection<string>((ienumerable_1 ?? throw new ArgumentNullException("warnings")).ToList());
	}

	internal static bool ilIGGLQ7CJQBkA1sLB8Q()
	{
		return pRigSaQ7LmQtRejHTYGu == null;
	}
}
