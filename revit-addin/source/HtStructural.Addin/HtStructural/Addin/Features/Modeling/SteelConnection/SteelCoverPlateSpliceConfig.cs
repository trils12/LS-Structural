using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public class SteelCoverPlateSpliceConfig
{
	private static object tPLQZbrid2UxycITW8cy;

	public string Beam1Id { get; set; } = "";

	public string Beam2Id { get; set; } = "";

	public List<string> CreatedHandles { get; set; } = new List<string>();

	public double Clearance { get; set; } = 10.0;

	public string AlignmentMode { get; set; } = "TopFlange";

	public bool IsCutGeometry { get; set; } = true;

	public bool TopFlangePlateEnabled { get; set; } = true;

	public double TopFlangePlateThickness { get; set; } = 12.0;

	public double TopFlangePlateWidth { get; set; } = 150.0;

	public double TopFlangePlateLength { get; set; } = 420.0;

	public bool BottomFlangePlateEnabled { get; set; } = true;

	public double BottomFlangePlateThickness { get; set; } = 12.0;

	public double BottomFlangePlateWidth { get; set; } = 150.0;

	public double BottomFlangePlateLength { get; set; } = 420.0;

	public bool SyncBottomFlangeWithTop { get; set; } = true;

	public bool WebPlatesEnabled { get; set; } = true;

	public double WebPlateThickness { get; set; } = 10.0;

	public double WebPlateHeight { get; set; } = 220.0;

	public double WebPlateLength { get; set; } = 420.0;

	public string WebPlateSide { get; set; } = "Both";

	public double WebPlateOffsetY { get; set; }

	public bool InnerFlangePlatesEnabled { get; set; }

	public double InnerFlangePlateThickness { get; set; } = 10.0;

	public double InnerFlangePlateWidth { get; set; } = 60.0;

	public double InnerFlangePlateLength { get; set; } = 420.0;

	public string FlangeBoltDiameter { get; set; } = "M20";

	public string FlangeBoltType { get; set; } = "ASTM A325";

	public string FlangeBoltGrade { get; set; } = "10.9";

	public string FlangeBoltAssembly { get; set; } = "Mu2S";

	public bool FlangeBoltInverted { get; set; }

	public int FlangeBoltColsPerSide { get; set; } = 2;

	public double FlangeBoltSpacingX { get; set; } = 113.0;

	public double FlangeBoltEdgeX { get; set; } = 40.0;

	public double FlangeBoltCenterGap { get; set; } = 114.0;

	public double FlangeBoltGauge { get; set; } = 75.0;

	public int FlangeBoltNumRows { get; set; } = 2;

	public string WebBoltDiameter { get; set; } = "M20";

	public string WebBoltType { get; set; } = "ASTM A325";

	public string WebBoltGrade { get; set; } = "10.9";

	public string WebBoltAssembly { get; set; } = "Mu2S";

	public bool WebBoltInverted { get; set; }

	public bool SyncWebBoltsWithFlange { get; set; } = true;

	public int WebBoltColsPerSide { get; set; } = 1;

	public double WebBoltSpacingX { get; set; } = 170.0;

	public double WebBoltEdgeX { get; set; } = 40.0;

	public double WebBoltCenterGap { get; set; } = 170.0;

	public int WebBoltNumRows { get; set; } = 4;

	public double WebBoltSpacingY { get; set; } = 46.67;

	public double WebBoltEdgeY { get; set; } = 40.0;

	public string FlangeConnectionType { get; set; } = "Bolted";

	public double FlangeWeldSize { get; set; } = 6.0;

	public string WebConnectionType { get; set; } = "Bolted";

	public double WebWeldSize { get; set; } = 6.0;

	internal static bool wYPdXTrip4ZbkhTy9kKV()
	{
		return tPLQZbrid2UxycITW8cy == null;
	}
}
