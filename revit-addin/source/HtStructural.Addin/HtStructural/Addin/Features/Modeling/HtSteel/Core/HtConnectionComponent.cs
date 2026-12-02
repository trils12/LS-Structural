using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.HtSteel.Core;

public sealed class HtConnectionComponent
{
	internal static object POh5bWQ5PbPUTNRLRot5;

	public string Id { get; set; } = string.Empty;

	public string Kind { get; set; } = string.Empty;

	public string ComponentCode { get; set; } = string.Empty;

	public string Name { get; set; } = string.Empty;

	public string Variant { get; set; } = string.Empty;

	public string PrimaryPartId { get; set; } = string.Empty;

	public string SecondaryPartId { get; set; } = string.Empty;

	public HtPoint3 Origin { get; set; } = new HtPoint3();

	public double EndPlateThicknessMm { get; set; } = 24.0;

	public double EndPlateWidthMm { get; set; }

	public double ExtensionMm { get; set; } = 100.0;

	public double TopExtensionMm { get; set; } = 20.0;

	public bool IncludeCapPlate { get; set; } = true;

	public bool IncludeHaunch { get; set; } = true;

	public double StiffenerThicknessMm { get; set; } = 12.0;

	public double StiffenerWidthMm { get; set; }

	public double ChamferOuterMm { get; set; } = 35.0;

	public double ChamferInnerMm { get; set; } = 15.0;

	public bool IncludeTransverseStiffener { get; set; } = true;

	public bool IncludeDiagonalStiffener { get; set; } = true;

	public bool IncludeWebStiffener { get; set; } = true;

	public int ExtraStiffenerPairs { get; set; }

	public int ExtraPlateCount { get; set; }

	public double BoltDiameterMm { get; set; } = 24.0;

	public int BoltRows { get; set; } = 5;

	public int BoltCols { get; set; } = 2;

	public double BoltPitchMm { get; set; } = 110.0;

	public double BoltGaugeMm { get; set; } = 140.0;

	public string BoltGrade { get; set; } = "10.9";

	public bool IncludeWelds { get; set; } = true;

	public double WeldSizeMm { get; set; } = 6.0;

	public double BoltEdgeStartMm { get; set; }

	public double BoltEdgeEndMm { get; set; }

	public string BoltRowSpacing { get; set; } = string.Empty;

	public double BoltHoleToleranceMm { get; set; }

	public double CapPlateThicknessMm { get; set; }

	public double HaunchLengthMm { get; set; }

	public double HaunchDepthMm { get; set; }

	public double WeldPlateMm { get; set; }

	public double WeldStiffenerMm { get; set; }

	public double? BaseElevationMm { get; set; }

	public double? LastColumnBottomMm { get; set; }

	public List<string> PartIds { get; set; } = new List<string>();

	internal static bool FOC1ctQ5RGgRT8LN7uHk()
	{
		return POh5bWQ5PbPUTNRLRot5 == null;
	}
}
