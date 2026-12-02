namespace HtStructural.Addin.Features.Modeling.SteelStair.Models;

public sealed class SteelStairConstructionSettings
{
	internal static object Poo4PSQDI5RjqcbQEf73;

	public double FitGapMm { get; set; } = 10.0;

	public double EndPlateThicknessMm { get; set; } = 12.0;

	public double BoltDiameterMm { get; set; } = 16.0;

	public double BoltEdgeMm { get; set; } = 35.0;

	public double BoltGaugeMm { get; set; } = 60.0;

	public double FinPlateThicknessMm { get; set; } = 10.0;

	public double FinOverlapMm { get; set; } = 140.0;

	public double BasePlateThicknessMm { get; set; } = 20.0;

	public double BasePlateMarginMm { get; set; } = 60.0;

	public double AnchorDiameterMm { get; set; } = 20.0;

	public double AnchorEmbedMm { get; set; } = 300.0;

	public double CapPlateThicknessMm { get; set; } = 10.0;

	public double StringerBasePlateThicknessMm { get; set; } = 12.0;

	public double CleatLegMm { get; set; } = 50.0;

	public double CleatThicknessMm { get; set; } = 5.0;

	public double PostBasePlateSizeMm { get; set; } = 120.0;

	public double PostBasePlateThicknessMm { get; set; } = 8.0;

	public StairSupportBeamKind SupportBeamKind { get; set; }

	public StairFrameBeamKind FrameBeamKind { get; set; }

	public StairFrameEndKind FrameEndKind { get; set; }

	public StairStringerTopKind StringerTopKind { get; set; }

	public StairStringerSeatKind StringerSeatKind { get; set; }

	public StairStringerLandingKind StringerLandingKind { get; set; }

	public StairLandingSupportKind LandingSupportKind { get; set; }

	public StairTreadKind TreadKind { get; set; }

	public double TreadNosingMm { get; set; } = 40.0;

	public double GratingBarHeightMm { get; set; } = 30.0;

	public double GratingEndPlateThicknessMm { get; set; } = 6.0;

	public double GratingBoltDiameterMm { get; set; } = 12.0;

	public double PanDepthMm { get; set; } = 40.0;

	public double PanThicknessMm { get; set; } = 3.0;

	public double WallPlateThicknessMm { get; set; } = 12.0;

	public double ChemAnchorDiameterMm { get; set; } = 16.0;

	public double ChemAnchorEmbedMm { get; set; } = 160.0;

	public double WallClearanceMm { get; set; } = 25.0;

	public double WallThicknessMm { get; set; } = 200.0;

	public double BentThicknessMm { get; set; } = 6.0;

	public double BentInnerRadiusMm { get; set; }

	public double SupportBentHeightMm { get; set; }

	public double SupportBentWidthMm { get; set; } = 100.0;

	public double FrameBentHeightMm { get; set; }

	public double FrameBentWidthMm { get; set; }

	public double BentCleatThicknessMm { get; set; } = 8.0;

	public double BentCleatLegMm { get; set; } = 80.0;

	public double BentSeatThicknessMm { get; set; } = 10.0;

	public double BentSeatLegMm { get; set; } = 120.0;

	public double BentSeatHeightMm { get; set; } = 120.0;

	public int ColumnSpliceEveryStories { get; set; } = 2;

	public double ColumnSpliceAboveFloorMm { get; set; } = 1000.0;

	public double SplicePlateThicknessMm { get; set; } = 20.0;

	public double SpliceBoltDiameterMm { get; set; } = 20.0;

	public StairBracingKind BracingKind { get; set; } = StairBracingKind.LongSides;

	public double BraceFlatWidthMm { get; set; } = 60.0;

	public double BraceFlatThicknessMm { get; set; } = 8.0;

	public double BraceGussetThicknessMm { get; set; } = 10.0;

	public StairFootKind FootKind { get; set; }

	public StairFloorLandingTieKind FloorLandingTieKind { get; set; }

	public double SlabSeatAngleLegMm { get; set; } = 100.0;

	public double SlabSeatAngleThicknessMm { get; set; } = 10.0;

	public StairTreadPosition TreadPosition { get; set; }

	public double TreadBracketThicknessMm { get; set; } = 8.0;

	public StairKinkJointKind KinkJointKind { get; set; } = StairKinkJointKind.VerticalStep;

	public double KinkBendRadiusMm { get; set; } = 1000.0;

	public StairRailingPostMount RailingPostMount { get; set; } = StairRailingPostMount.SideMounted;

	public StairInnerRailingKind InnerRailingKind { get; set; } = StairInnerRailingKind.CenterPosts;

	public double PostFinThicknessMm { get; set; } = 10.0;

	public bool HandrailRoundTube { get; set; } = true;

	public double HandrailTubeDiameterMm { get; set; } = 42.2;

	public double HandrailTubeThicknessMm { get; set; } = 2.0;

	public StairRailingInfillKind RailingInfillKind { get; set; } = StairRailingInfillKind.Rails;

	public int RailingRailCount { get; set; } = 2;

	public double RailingInfillBarMm { get; set; } = 20.0;

	public double BalusterClearGapMm { get; set; } = 100.0;

	public bool ToePlate { get; set; } = true;

	public double ToePlateHeightMm { get; set; } = 100.0;

	public double ToePlateThicknessMm { get; set; } = 5.0;

	public int CodeWidthCase { get; set; }

	public double BentRadius(double t)
	{
		if (!(BentInnerRadiusMm <= 0.0))
		{
			return BentInnerRadiusMm;
		}
		return 1.5 * t;
	}

	public SteelStairConstructionSettings Clone()
	{
		return (SteelStairConstructionSettings)MemberwiseClone();
	}

	internal static bool oijW7UQDy3xhjpduMjCN()
	{
		return Poo4PSQDI5RjqcbQEf73 == null;
	}
}
