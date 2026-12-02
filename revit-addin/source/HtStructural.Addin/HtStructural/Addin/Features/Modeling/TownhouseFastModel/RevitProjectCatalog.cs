using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class RevitProjectCatalog
{
	[CompilerGenerated]
	private readonly IReadOnlyList<string> gg0MnCXxvJl;

	[CompilerGenerated]
	private readonly IReadOnlyList<RevitTypeInfo> bJnMniV9Z8I;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> VuGMneZLPAs;

	[CompilerGenerated]
	private readonly IReadOnlyList<RevitLinkInfo> KE1Mnl0eBoG;

	public IReadOnlyList<string> LevelNames
	{
		[CompilerGenerated]
		get
		{
			return gg0MnCXxvJl;
		}
	}

	public IReadOnlyList<RevitTypeInfo> Types
	{
		[CompilerGenerated]
		get
		{
			return bJnMniV9Z8I;
		}
	}

	public IReadOnlyList<string> ExistingSourceIds
	{
		[CompilerGenerated]
		get
		{
			return VuGMneZLPAs;
		}
	}

	public IReadOnlyList<RevitLinkInfo> Links
	{
		[CompilerGenerated]
		get
		{
			return KE1Mnl0eBoG;
		}
	}

	public RevitProjectCatalog(IEnumerable<string> ienumerable_0, IEnumerable<RevitTypeInfo> ienumerable_1, IEnumerable<string>? sourceIds = null, IEnumerable<RevitLinkInfo>? links = null)
	{
		gg0MnCXxvJl = Copy(ienumerable_0);
		bJnMniV9Z8I = Copy(ienumerable_1);
		VuGMneZLPAs = Copy(sourceIds ?? Array.Empty<string>());
		KE1Mnl0eBoG = Copy(links ?? Array.Empty<RevitLinkInfo>());
	}

	private static IReadOnlyList<T> Copy<T>(IEnumerable<T> source)
	{
		return new ReadOnlyCollection<T>(source.ToList());
	}
}
