namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongBang;

public class ConfigDataMongBang
{
	private static object sPN644QsI8wVdnNHTCF3;

	public bool IsCreateDim { get; set; }

	public bool IsCreateMainTag { get; set; }

	public bool IsCreateStirrupTag { get; set; }

	public bool IsCreateSideTag { get; set; } = true;

	public bool IsCreateSlabTag { get; set; } = true;

	public bool IsCreateMraTag { get; set; }

	public bool IsCreateSpotElevation { get; set; }

	public double DimOffsetXMM { get; set; }

	public double DimOffsetYMM { get; set; }

	public double TagOffsetMM { get; set; }

	public double TagHeightMM { get; set; } = 5.5;

	public double TagPaddingMM { get; set; } = 1.0;

	public double MaxDeviationMM { get; set; } = 12.0;

	public double RebarOffsetFactor { get; set; } = 1.5;

	public double DimTagOffsetMM { get; set; } = 5.0;

	public int ViewScale { get; set; } = 25;

	public double StirrupTagOffsetMM { get; set; }

	public double StirrupMainOffsetYMM { get; set; }

	public double StirrupVerticalOffsetYMM { get; set; }

	public double StirrupSideOffsetYMM { get; set; }

	public double StirrupHookOffsetYMM { get; set; }

	public double MraOffsetYMM { get; set; }

	public double TagTopParallelOffsetYMM { get; set; }

	public double TagBotParallelOffsetYMM { get; set; }

	public double TagSlabOffsetXMM { get; set; }

	public double TagSlabOffsetYMM { get; set; }

	public double TagSlabDotOffsetYMM { get; set; }

	public double TagSlabShoulderLengthMM { get; set; }

	public double TagSlabLeaderGapMM { get; set; }

	public double TagSideOffsetYMM { get; set; } = 25.0;

	public double TagTopExtraOffsetYMM { get; set; }

	public double TagBotExtraOffsetYMM { get; set; }

	public double SpotElevationOffsetXMM { get; set; }

	public double? OuterTagSpacingMM { get; set; }

	public double? OuterTagGapMM { get; set; }

	public string MainTagTypeName { get; set; }

	public string MainTagTypeNameLeft { get; set; }

	public int MainTagPlacementOption { get; set; }

	public int SideTagPlacementOption { get; set; }

	public string SingleRebarTagTypeName { get; set; }

	public string ViewportTypeName { get; set; }

	public int MainSideTagPlacementOption { get; set; }

	public int StirrupTagPlacementOption { get; set; }

	public string DimTypeName { get; set; }

	public string TagTypeName { get; set; }

	public string StirrupTagTypeName { get; set; }

	public string StirrupTagTypeNameLeft { get; set; }

	public string StirrupTagTypeNameRight { get; set; }

	public string SlabTagTypeNameLeft { get; set; }

	public string SlabTagTypeNameRight { get; set; }

	public string MraTagTypeName { get; set; }

	public string MraTagTypeNameRight { get; set; }

	public string MraTagTypeNameLeft { get; set; }

	public string SpotElevationTypeName { get; set; }

	internal static bool UFGO4jQsy22itYdtV9jB()
	{
		return sPN644QsI8wVdnNHTCF3 == null;
	}
}
