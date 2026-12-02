using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Persistence;

internal sealed class DraftDocumentDto
{
	internal static object o5uAk8QfoorNGMMPQ4J8;

	public int SchemaVersion { get; set; } = 1;

	public Guid ProjectId { get; set; }

	public string Name { get; set; } = string.Empty;

	public DateTime SavedAtUtc { get; set; }

	public List<DraftLevelDto> Levels { get; set; } = new List<DraftLevelDto>();

	public List<DraftGridDto> Grids { get; set; } = new List<DraftGridDto>();

	public List<DraftSectionDto> Sections { get; set; } = new List<DraftSectionDto>();

	public DraftBoundaryDto? SiteBoundary { get; set; }

	public List<DraftElementDto> Elements { get; set; } = new List<DraftElementDto>();

	public List<DraftTypicalFloorGroupDto> TypicalFloorGroups { get; set; } = new List<DraftTypicalFloorGroupDto>();

	internal static bool X1hUcxQfkfY1Bwt4etdP()
	{
		return o5uAk8QfoorNGMMPQ4J8 == null;
	}
}
