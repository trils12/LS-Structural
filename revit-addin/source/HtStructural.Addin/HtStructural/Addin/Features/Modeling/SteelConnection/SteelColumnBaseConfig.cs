using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public class SteelColumnBaseConfig
{
	internal static object Et7yn6riWQCPqxyeYsbn;

	public string ColumnId { get; set; } = "";

	public List<string> CreatedHandles { get; set; } = new List<string>();

	public double PlateThickness { get; set; }

	public double PlateWidth { get; set; }

	public double PlateLength { get; set; }

	public bool IsCutGeometry { get; set; } = true;

	public string BoltStandard { get; set; } = "";

	public string BoltGrade { get; set; } = "";

	public string BoltDiameter { get; set; } = "";

	public double BoltLength { get; set; }

	public string BoltSpacingXText { get; set; } = "";

	public string BoltSpacingYText { get; set; } = "";

	public string BoltOutsideSpacingYText { get; set; } = "";

	public double WeldSize { get; set; }

	public bool HasWebStiffener { get; set; }

	public double WebStiffenerThickness { get; set; }

	public double WebStiffenerWidth { get; set; }

	public double WebStiffenerHeight { get; set; }

	public string WebStiffenerSpacingText { get; set; } = "";

	public double WebStiffenerChamfer { get; set; }

	public double WebStiffenerOuterChamferX { get; set; }

	public double WebStiffenerOuterChamferY { get; set; }

	public bool HasFlangeStiffener { get; set; }

	public double FlangeStiffenerThickness { get; set; }

	public double FlangeStiffenerWidth { get; set; }

	public double FlangeStiffenerHeight { get; set; }

	public string FlangeStiffenerSpacingText { get; set; } = "";

	public double FlangeStiffenerChamfer { get; set; }

	public double FlangeStiffenerOuterChamferX { get; set; }

	public double FlangeStiffenerOuterChamferY { get; set; }

	internal static bool TAxhoVri8xGhM6uCPitb()
	{
		return Et7yn6riWQCPqxyeYsbn == null;
	}
}
