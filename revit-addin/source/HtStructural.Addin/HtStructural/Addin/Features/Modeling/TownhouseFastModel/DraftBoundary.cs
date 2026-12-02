using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DraftBoundary
{
	[CompilerGenerated]
	private readonly DraftEntityId uWKlqgYLtYw;

	[CompilerGenerated]
	private readonly BoundaryKind qoolqasxXW9;

	[CompilerGenerated]
	private readonly DraftPolygon nPXlqKXjuAI;

	internal static object IwwCiPQXyXcrThaW1r0h;

	public DraftEntityId Id
	{
		[CompilerGenerated]
		get
		{
			return uWKlqgYLtYw;
		}
	}

	public BoundaryKind Kind
	{
		[CompilerGenerated]
		get
		{
			return qoolqasxXW9;
		}
	}

	public DraftPolygon Polygon
	{
		[CompilerGenerated]
		get
		{
			return nPXlqKXjuAI;
		}
	}

	public DraftBoundary(DraftEntityId draftEntityId_1, BoundaryKind boundaryKind_1, DraftPolygon draftPolygon_1)
	{
		if (!draftEntityId_1.IsEmpty)
		{
			uWKlqgYLtYw = draftEntityId_1;
			qoolqasxXW9 = boundaryKind_1;
			nPXlqKXjuAI = draftPolygon_1 ?? throw new ArgumentNullException("polygon");
			return;
		}
		throw new ArgumentException("Boundary ID khong duoc rong.", "id");
	}

	internal static bool YByDivQXSlVl27EXQ8e7()
	{
		return IwwCiPQXyXcrThaW1r0h == null;
	}
}
