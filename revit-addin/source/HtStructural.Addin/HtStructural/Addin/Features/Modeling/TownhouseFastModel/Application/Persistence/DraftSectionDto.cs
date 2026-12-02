using System;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Persistence;

internal sealed class DraftSectionDto
{
	private static object? OMTrJBQICysOIYKRPI78;

	public Guid Id { get; set; }

	public string Name { get; set; } = string.Empty;

	public SectionShape Shape { get; set; }

	public SectionProfileUsage Usage { get; set; }

	public double WidthMm { get; set; }

	public double DepthMm { get; set; }

	public double ThicknessMm { get; set; }

	public string? MaterialKey { get; set; }

	public string? FamilyName { get; set; }

	internal static bool SywuBjQIi9KMJUJUQY8B()
	{
		return OMTrJBQICysOIYKRPI78 == null;
	}
}
