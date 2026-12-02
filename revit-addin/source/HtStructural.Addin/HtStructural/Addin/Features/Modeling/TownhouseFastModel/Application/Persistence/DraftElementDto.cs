using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Persistence;

internal sealed class DraftElementDto
{
	internal static object? BJJlGrQIxFlSMnhiU9TX;

	public Guid Id { get; set; }

	public Guid LevelId { get; set; }

	public StructuralElementCategory Category { get; set; }

	public Guid? SectionProfileId { get; set; }

	public double BaseOffsetMm { get; set; }

	public DraftPointDto? Location { get; set; }

	public DraftPointDto? Start { get; set; }

	public DraftPointDto? End { get; set; }

	public DraftPointDto? Mid { get; set; }

	public bool IsArc { get; set; }

	public List<DraftPointDto>? Boundary { get; set; }

	public Guid? HostSlabId { get; set; }

	public double RotationDegrees { get; set; }

	public ElementAlignment Alignment { get; set; }

	public double UnconnectedHeightMm { get; set; }

	public Guid? TopLevelId { get; set; }

	public double TopOffsetMm { get; set; }

	internal static bool pD8sdNQImPnf5RTPYo05()
	{
		return BJJlGrQIxFlSMnhiU9TX == null;
	}
}
