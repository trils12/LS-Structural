using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.WebStiffener;

[Serializable]
public class SteelWebStiffenerConfig
{
	internal static SteelWebStiffenerConfig MaW4I7reKZGsacPmV1V9;

	public StiffenerDistributionMode DistributionMode { get; set; }

	public StiffenerSidePlacement SidePlacement { get; set; }

	public StiffenerOriginReference OriginReference { get; set; }

	public StiffenerAlignmentMode AlignmentMode { get; set; }

	public string SpacingListText { get; set; } = "150 2*200 150";

	public double StepSpacing { get; set; } = 300.0;

	public int NumberOfStiffeners { get; set; } = 4;

	public double StartOffset { get; set; } = 150.0;

	public double EndOffset { get; set; } = 150.0;

	public string CustomOffsetsText { get; set; } = "500, 1000, 1500";

	public double Thickness { get; set; } = 10.0;

	public bool AutoFitDepth { get; set; } = true;

	public double CustomLength { get; set; } = 250.0;

	public bool AutoFitWidth { get; set; } = true;

	public double CustomWidth { get; set; } = 120.0;

	public double FlangeEdgeSetback { get; set; }

	public double InnerChamferX { get; set; } = 25.0;

	public double InnerChamferY { get; set; } = 25.0;

	public double OuterChamferX { get; set; }

	public double OuterChamferY { get; set; }

	public double WeldThicknessWeb { get; set; } = 6.0;

	public double WeldThicknessFlange { get; set; } = 6.0;

	public List<string> CreatedHandles { get; set; } = new List<string>();

	public SteelWebStiffenerConfig Clone()
	{
		return new SteelWebStiffenerConfig
		{
			DistributionMode = DistributionMode,
			SidePlacement = SidePlacement,
			OriginReference = OriginReference,
			AlignmentMode = AlignmentMode,
			SpacingListText = SpacingListText,
			StepSpacing = StepSpacing,
			NumberOfStiffeners = NumberOfStiffeners,
			StartOffset = StartOffset,
			EndOffset = EndOffset,
			CustomOffsetsText = CustomOffsetsText,
			Thickness = Thickness,
			AutoFitDepth = AutoFitDepth,
			CustomLength = CustomLength,
			AutoFitWidth = AutoFitWidth,
			CustomWidth = CustomWidth,
			FlangeEdgeSetback = FlangeEdgeSetback,
			InnerChamferX = InnerChamferX,
			InnerChamferY = InnerChamferY,
			OuterChamferX = OuterChamferX,
			OuterChamferY = OuterChamferY,
			WeldThicknessWeb = WeldThicknessWeb,
			WeldThicknessFlange = WeldThicknessFlange,
			CreatedHandles = new List<string>(CreatedHandles)
		};
	}

	internal static bool H5MwOTreEo6wb944sJw9()
	{
		return MaW4I7reKZGsacPmV1V9 == null;
	}
}
