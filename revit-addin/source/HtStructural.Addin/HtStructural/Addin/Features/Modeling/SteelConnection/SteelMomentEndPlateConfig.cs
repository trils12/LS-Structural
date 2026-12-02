using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public class SteelMomentEndPlateConfig
{
	internal static object JcPmkNriOtIu2leALrZM;

	public string ColumnId { get; set; } = "";

	public string BeamId { get; set; } = "";

	public List<string> CreatedHandles { get; set; } = new List<string>();

	public double PlateThickness { get; set; }

	public double PlateWidth { get; set; }

	public double ExtTop { get; set; }

	public double ExtBottom { get; set; }

	public string BoltStandard { get; set; } = "";

	public string BoltGrade { get; set; } = "";

	public string BoltDiameter { get; set; } = "";

	public double BoltGauge { get; set; }

	public string SpacingsYTopOutText { get; set; } = "";

	public string SpacingsYTopInText { get; set; } = "";

	public string SpacingsYBottomInText { get; set; } = "";

	public string SpacingsYBottomOutText { get; set; } = "";

	public double WeldThicknessFlange { get; set; }

	public double WeldThicknessWeb { get; set; }

	public bool HasStiffener { get; set; }

	public double StiffenerThickness { get; set; }

	public double StiffenerLength { get; set; }

	public double StiffenerHeight { get; set; }

	public string StiffenerSpacingsX { get; set; } = "";

	public bool HasContinuityPlates { get; set; }

	public double ContinuityThickness { get; set; }

	public double ContinuityChamfer { get; set; }

	public bool HasBeamWebStiffener { get; set; }

	public double BeamWebStiffenerThk { get; set; }

	public double BeamWebStiffenerChamfer { get; set; }

	public double BeamWebStiffenerOuterChamferX { get; set; } = 15.0;

	public double BeamWebStiffenerOuterChamferY { get; set; } = 15.0;

	public double BeamWebStiffenerLength { get; set; }

	public double BeamWebStiffenerWidth { get; set; }

	public string BeamWebStiffenerSpacingsZ { get; set; } = "";

	public bool IsInverted { get; set; }

	public bool IsBuiltUpSection { get; set; } = true;

	internal static bool B500n0riqLD3Q2RpD6vD()
	{
		return JcPmkNriOtIu2leALrZM == null;
	}
}
