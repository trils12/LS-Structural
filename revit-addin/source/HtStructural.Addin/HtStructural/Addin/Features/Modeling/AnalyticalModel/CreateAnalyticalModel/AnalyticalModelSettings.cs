namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreateAnalyticalModel;

public class AnalyticalModelSettings
{
	private static object kEa7w66rS2PGmUx0l8ZP;

	public bool IncludeColumns { get; set; } = true;

	public bool IncludeWalls { get; set; } = true;

	public bool IncludeBeams { get; set; } = true;

	public bool IncludeFloors { get; set; } = true;

	public bool IncludeFoundations { get; set; } = true;

	public bool IncludePiles { get; set; }

	public ScopeMode ScopeMode { get; set; }

	public bool DeleteExisting { get; set; } = true;

	public bool AssociatePhysical { get; set; } = true;

	public bool PreserveElevation { get; set; } = true;

	public bool OnlyMissing { get; set; }

	public double ColumnGridTolerance { get; set; } = 200.0;

	public double BeamColumnTolerance { get; set; } = 300.0;

	public double FloorBeamTolerance { get; set; } = 200.0;

	public double FloorLevelTolerance { get; set; } = 50.0;

	public double ColumnLevelTolerance { get; set; } = 50.0;

	public double BeamLevelTolerance { get; set; } = 500.0;

	public double BeamGridTolerance { get; set; } = 300.0;

	public double BeamBeamTolerance { get; set; } = 300.0;

	public double FloorGridTolerance { get; set; } = 200.0;

	public double FloorFloorTolerance { get; set; } = 200.0;

	public double FoundationGridTolerance { get; set; } = 200.0;

	public double FoundationLevelTolerance { get; set; } = 500.0;

	public double WallGridTolerance { get; set; } = 200.0;

	public double WallLevelTolerance { get; set; } = 500.0;

	public bool ProcessBeamIntersections { get; set; } = true;

	public double BeamExtendTolerance { get; set; } = 1500.0;

	public double BeamTrimTolerance { get; set; } = 3000.0;

	public int CurvedBeamSegments { get; set; } = 8;

	internal static bool Sj5IT36rWDXWvpR5pY7o()
	{
		return kEa7w66rS2PGmUx0l8ZP == null;
	}
}
