using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public class StructuralModel3D
{
	private static object AURHLL6wGstLDjAkdnkB;

	public List<GridAxisData> XGrids { get; set; } = new List<GridAxisData>();

	public List<GridAxisData> YGrids { get; set; } = new List<GridAxisData>();

	public List<StoryLevelData> Stories { get; set; } = new List<StoryLevelData>();

	public bool IsCustomBoundaryMode { get; set; }

	public List<Point3DData> CustomBoundaryPolygon { get; set; } = new List<Point3DData>();

	public string ConcreteMaterial { get; set; } = "B25";

	public List<ColumnMember3D> Columns { get; set; } = new List<ColumnMember3D>();

	public List<BeamMember3D> Beams { get; set; } = new List<BeamMember3D>();

	public List<WallPanel3D> Walls { get; set; } = new List<WallPanel3D>();

	public List<SlabPanel3D> Slabs { get; set; } = new List<SlabPanel3D>();

	public List<OpeningPanel3D> Openings { get; set; } = new List<OpeningPanel3D>();

	public List<FootingMember3D> Footings { get; set; } = new List<FootingMember3D>();

	public List<SectionItemData> DefinedSections { get; set; } = new List<SectionItemData>();

	public List<MaterialItemData> DefinedMaterials { get; set; } = new List<MaterialItemData>();

	public List<ReferenceLine3D> RefLines { get; set; } = new List<ReferenceLine3D>();

	public double DefaultWallLoad { get; set; } = 3.5;

	public string DefaultSlabOccupancy { get; set; } = "San Van phong";

	public WindLoadConfig WindConfig { get; set; } = new WindLoadConfig();

	public List<WindStoryLoad> WindStoryLoads { get; set; } = new List<WindStoryLoad>();

	internal static bool EDAuOK6why1ULpAKtQxK()
	{
		return AURHLL6wGstLDjAkdnkB == null;
	}
}
