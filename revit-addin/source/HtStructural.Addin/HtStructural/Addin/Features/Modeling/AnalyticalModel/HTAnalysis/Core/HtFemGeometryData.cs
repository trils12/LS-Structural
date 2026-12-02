using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtFemGeometryData
{
	internal static object zrAwg76oH3gReirvsKrP;

	public double MeshSize { get; set; } = 0.5;

	public int SlabDistributionMode { get; set; }

	public List<HtLevel> Levels { get; set; } = new List<HtLevel>();

	public List<HtGridLine> Grids { get; set; } = new List<HtGridLine>();

	public List<HtSectionCatalogItem> CatalogSections { get; set; } = new List<HtSectionCatalogItem>();

	public List<HtNode> Nodes { get; set; } = new List<HtNode>();

	public List<HtColumn> Columns { get; set; } = new List<HtColumn>();

	public List<HtBeam> Beams { get; set; } = new List<HtBeam>();

	public List<HtSlab> Slabs { get; set; } = new List<HtSlab>();

	public List<HtRevitLoadCase> RevitLoadCases { get; set; } = new List<HtRevitLoadCase>();

	public List<HtRevitLoadCombination> RevitCombinations { get; set; } = new List<HtRevitLoadCombination>();

	public List<HtStoryMass> StoryMasses { get; set; } = new List<HtStoryMass>();

	public List<HtPhysicalBeamDto> PhysicalBeams { get; set; } = new List<HtPhysicalBeamDto>();

	public List<HtPhysicalColumnDto> PhysicalColumns { get; set; } = new List<HtPhysicalColumnDto>();

	internal static bool PwPII76oU0tiqVvPwRXm()
	{
		return zrAwg76oH3gReirvsKrP == null;
	}
}
