using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Persistence;

internal sealed class DraftBoundaryDto
{
	internal static object nvYrnSQIlDMG6jGeKEAC;

	public Guid Id { get; set; }

	public BoundaryKind Kind { get; set; }

	public List<DraftPointDto> Vertices { get; set; } = new List<DraftPointDto>();

	internal static bool R5b40TQIMFSKrMWMdZIt()
	{
		return nvYrnSQIlDMG6jGeKEAC == null;
	}
}
