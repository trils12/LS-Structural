using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class GridImportResult
{
	[CompilerGenerated]
	private readonly IReadOnlyList<ImportedGridLine> kLulpDjPm9o;

	public IReadOnlyList<ImportedGridLine> Lines
	{
		[CompilerGenerated]
		get
		{
			return kLulpDjPm9o;
		}
	}

	public GridImportResult(IEnumerable<ImportedGridLine> ienumerable_0)
	{
		kLulpDjPm9o = new ReadOnlyCollection<ImportedGridLine>(ienumerable_0.ToList());
	}
}
