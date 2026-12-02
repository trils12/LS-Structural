using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public class SteelFrontPlateSpliceConfig
{
	private static object p3K7Dtri4eybvG0c8XaB;

	public string Beam1Id { get; set; } = "";

	public string Beam2Id { get; set; } = "";

	public List<string> CreatedHandles { get; set; } = new List<string>();

	public double Clearance { get; set; }

	public string Orientation { get; set; } = "bisector";

	public double CorrectionAngle { get; set; }

	public string AlignmentMode { get; set; } = "TopFlange";

	public bool IsCutGeometry { get; set; } = true;

	public double PlateThickness { get; set; } = 15.0;

	public string PlateDimensionsType { get; set; } = "Projection";

	public double PlateWidth { get; set; } = 490.0;

	public double PlateHeight { get; set; } = 495.0;

	public double ProjectionTop { get; set; } = 8.0;

	public double ProjectionBottom { get; set; } = 8.0;

	public double ProjectionLeft { get; set; } = 15.0;

	public double ProjectionRight { get; set; } = 15.0;

	public string BoltDiameter { get; set; } = "M20";

	public string BoltType { get; set; } = "ASTM A325";

	public string BoltGrade { get; set; } = "10.9";

	public string BoltAssembly { get; set; } = "Mu2S";

	public bool IsInverted { get; set; }

	public int BoltNumPerSide { get; set; } = 1;

	public double BoltGauge { get; set; } = 120.0;

	public double BoltIntermediate { get; set; } = 50.0;

	public string BoltDistanceFrom { get; set; } = "Top";

	public bool BoltDistToPrevious { get; set; } = true;

	public int BoltGroup1Lines { get; set; } = 2;

	public double BoltGroup1Start { get; set; } = 60.0;

	public double BoltGroup1Interm { get; set; } = 345.0;

	public int BoltGroup2Lines { get; set; }

	public double BoltGroup2Start { get; set; } = 60.0;

	public double BoltGroup2Interm { get; set; } = 345.0;

	public int BoltGroup3Lines { get; set; }

	public double BoltGroup3Start { get; set; } = 60.0;

	public double BoltGroup3Interm { get; set; } = 345.0;

	public string BoltSpacingsTop { get; set; } = "60";

	public string BoltSpacingsBottom { get; set; } = "60";

	public string BoltSpacingsInside { get; set; } = "100 150 100";

	public bool StiffenerTopEnabled { get; set; }

	public double StiffenerTopHeight { get; set; } = 150.0;

	public double StiffenerTopLength { get; set; } = 150.0;

	public double StiffenerTopThickness { get; set; } = 10.0;

	public double StiffenerTopInnerChamfer { get; set; } = 15.0;

	public bool StiffenerBottomEnabled { get; set; }

	public double StiffenerBottomHeight { get; set; } = 150.0;

	public double StiffenerBottomLength { get; set; } = 150.0;

	public double StiffenerBottomThickness { get; set; } = 10.0;

	public double StiffenerBottomInnerChamfer { get; set; } = 15.0;

	public bool StiffenerWebEnabled { get; set; }

	public double StiffenerWebLength { get; set; } = 150.0;

	public double StiffenerWebWidth { get; set; } = 100.0;

	public double StiffenerWebThickness { get; set; } = 10.0;

	public double StiffenerWebInnerChamfer { get; set; } = 15.0;

	public double StiffenerWebOuterChamfer { get; set; } = 15.0;

	public double WeldThicknessFlange { get; set; } = 8.0;

	public double WeldThicknessWeb { get; set; } = 6.0;

	internal static bool JW2k3HrioRb9PObjjoWI()
	{
		return p3K7Dtri4eybvG0c8XaB == null;
	}
}
