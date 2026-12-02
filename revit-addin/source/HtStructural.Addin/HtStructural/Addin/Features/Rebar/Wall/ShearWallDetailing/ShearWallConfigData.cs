using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

public class ShearWallConfigData
{
	private static object xWegUEwAavupg6oj202F;

	public string HostMark { get; set; }

	public DateTime LastSaved { get; set; }

	public double Cover { get; set; }

	public double LapLengthMultiplier { get; set; }

	public double FoundationHookLength { get; set; }

	public double FoundationDowelLength { get; set; }

	public bool SeparateFoundationDowel { get; set; }

	public double BottomTieOffset { get; set; }

	public int ConnVertCountX { get; set; }

	public int ConnVertCountY { get; set; }

	public double HookLength { get; set; }

	public double WaitLength { get; set; }

	public double BoundaryOffsetFromIntersection { get; set; }

	public double WebOffsetFromIntersection { get; set; }

	public double WebOffsetFromBoundary { get; set; }

	public string SelectedLevelParameter { get; set; }

	public string SelectedQuantityParameter { get; set; }

	public bool IsDiagonalAnchorRatioMode { get; set; } = true;

	public double DiagonalAnchorRatio { get; set; } = 40.0;

	public double DiagonalAnchorFixed { get; set; } = 650.0;

	public bool IsHorizAnchorRatioMode { get; set; } = true;

	public double HorizAnchorRatio { get; set; } = 40.0;

	public double HorizAnchorFixed { get; set; } = 500.0;

	public string BdTieHookName { get; set; }

	public string WebHorizHookName { get; set; }

	public string WebCrossTieBarName { get; set; }

	public double WebCrossTieSpacing { get; set; } = 400.0;

	public int CouplingBeamType { get; set; } = 1;

	public string DiagonalMainBarName { get; set; }

	public string DiagonalTieBarName { get; set; }

	public double DiagonalTieSpacing { get; set; } = 100.0;

	public string DiagonalTieHookName { get; set; }

	public bool HasBottomCornerRebar { get; set; } = true;

	public List<ShearWallStoryConfig> StoryConfigs { get; set; } = new List<ShearWallStoryConfig>();

	public List<ShearWallSegmentConfig> SegmentConfigs { get; set; } = new List<ShearWallSegmentConfig>();

	internal static bool Dax2B4wAKRZPcb9gpTKu()
	{
		return xWegUEwAavupg6oj202F == null;
	}
}
