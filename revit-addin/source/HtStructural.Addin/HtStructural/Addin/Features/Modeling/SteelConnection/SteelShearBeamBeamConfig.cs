using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public class SteelShearBeamBeamConfig
{
	internal static object y2Gh3jreLIIPFADTvZGb;

	public string PrimaryId { get; set; } = "";

	public string SecondaryId { get; set; } = "";

	public List<string> CreatedHandles { get; set; } = new List<string>();

	public BeamBeamShearConnectionType ConnectionType { get; set; }

	public bool IsBuiltUpSection { get; set; } = true;

	public double PlateThickness { get; set; } = 10.0;

	public double PlateWidth { get; set; } = 100.0;

	public double PlateWidthInside { get; set; }

	public double PlateLength { get; set; } = 200.0;

	public double ExtTop { get; set; } = 10.0;

	public double ExtBottom { get; set; } = 10.0;

	public double ClearanceTop { get; set; }

	public double ClearanceBottom { get; set; }

	public double PlateChamfer { get; set; } = 15.0;

	public bool IsPlateOnRightSide { get; set; } = true;

	public string BoltStandard { get; set; } = "ASTM A325";

	public string BoltGrade { get; set; } = "8.8";

	public string BoltDiameter { get; set; } = "M20";

	public double BoltGauge { get; set; } = 50.0;

	public int BoltRows { get; set; } = 3;

	public string BoltRowSpacingsText { get; set; } = "60";

	public double BoltEdgeTop { get; set; } = 40.0;

	public int BoltColumns { get; set; } = 1;

	public double BoltColumnSpacing { get; set; } = 50.0;

	public bool IsInverted { get; set; }

	public double NotchLength { get; set; } = 100.0;

	public double NotchDepth { get; set; } = 40.0;

	public double WeldThicknessWeb { get; set; } = 6.0;

	public double WeldThicknessFlange { get; set; } = 8.0;

	internal static bool BpghbcreChrqD3khNR9W()
	{
		return y2Gh3jreLIIPFADTvZGb == null;
	}
}
