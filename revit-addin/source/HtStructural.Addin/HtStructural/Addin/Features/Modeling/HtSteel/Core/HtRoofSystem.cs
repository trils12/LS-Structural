using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.HtSteel.Core;

public sealed class HtRoofSystem
{
	private static object FHKv7FQ5w9nSAnfyuHDh;

	public string Id { get; set; } = string.Empty;

	public string Kind { get; set; } = "RoofPurlin";

	public string Side { get; set; } = "L";

	public string GridFrom { get; set; } = string.Empty;

	public string GridTo { get; set; } = string.Empty;

	public double EdgeStartMm { get; set; }

	public double EdgeEndMm { get; set; } = 200.0;

	public double MaxSpacingMm { get; set; } = 1500.0;

	public string SpacingList { get; set; } = string.Empty;

	public List<HtRowOverride> RowOverrides { get; set; } = new List<HtRowOverride>();

	public HtISection? Section { get; set; }

	public bool FlipLip { get; set; }

	public bool Lapped { get; set; }

	public double LapPercent { get; set; } = 10.0;

	public double OverhangStartMm { get; set; }

	public double OverhangEndMm { get; set; }

	public bool Cleats { get; set; } = true;

	public int SagRodLines { get; set; } = -1;

	public double SagRodDiameterMm { get; set; } = 12.0;

	public double ThroatWidthMm { get; set; } = 2400.0;

	public double NeckHeightMm { get; set; } = 900.0;

	public double MonitorOverhangMm { get; set; } = 600.0;

	public double MonitorSlopePercent { get; set; } = -1.0;

	public HtISection? PostSection { get; set; }

	public HtISection? MonitorRafterSection { get; set; }

	public int MonitorPurlinRows { get; set; } = 2;

	public int NeckGirtRows { get; set; } = 1;

	public string Wall { get; set; } = string.Empty;

	public double BaseElevationMm { get; set; }

	public List<HtWallOpening> Openings { get; set; } = new List<HtWallOpening>();

	public double LeanWidthMm { get; set; } = 6000.0;

	public double LeanEaveHeightMm { get; set; } = 5000.0;

	public double LeanSlopePercent { get; set; } = 10.0;

	public double LeanOverhangMm { get; set; }

	public HtISection? LeanColumnSection { get; set; }

	public HtISection? LeanRafterSection { get; set; }

	public bool LeanConnections { get; set; } = true;

	public double CanopyProjectionMm { get; set; } = 1500.0;

	public double CanopyHeightMm { get; set; }

	public double CanopySlopePercent { get; set; } = 5.0;

	public HtISection? CanopyBracketSection { get; set; }

	public bool CanopyEdgeBeam { get; set; } = true;

	public bool CanopyTieRod { get; set; }

	public double CanopyTieHeightMm { get; set; } = 1500.0;

	public double CanopyTieDiameterMm { get; set; } = 20.0;

	public List<string> BraceBays { get; set; } = new List<string>();

	public string RoofBraceType { get; set; } = "X";

	public int RoofBracePanels { get; set; }

	public string WallBraceType { get; set; } = "X";

	public int WallBraceTiers { get; set; }

	public string WallBraceSides { get; set; } = "AB";

	public string StrutMode { get; set; } = "Nodes";

	public HtISection? RoofBraceSection { get; set; }

	public HtISection? WallBraceSection { get; set; }

	public HtISection? StrutSection { get; set; }

	public HtISection? EaveStrutSection { get; set; }

	public bool BraceConnections { get; set; } = true;

	public string GableBraceType { get; set; } = "None";

	public string GableBraceSides { get; set; } = "G1G2";

	public string GableBracePanels { get; set; } = "Ends";

	public List<string> PartIds { get; set; } = new List<string>();

	public List<string> ComponentIds { get; set; } = new List<string>();

	internal static bool VDm8sRQ5QCaHfr5SZX75()
	{
		return FHKv7FQ5w9nSAnfyuHDh == null;
	}
}
