namespace HtStructural.Addin.Windows;

public class SelectElement2DConfig
{
	internal static object UOwm06h74Q93CDua8fsu;

	public bool Dims { get; set; } = true;

	public bool TextNotes { get; set; } = true;

	public bool Keynotes { get; set; } = true;

	public bool Tags { get; set; } = true;

	public bool Symbols { get; set; } = true;

	public bool DetailItems { get; set; } = true;

	public bool MultiRebar { get; set; } = true;

	public bool RebarDetails { get; set; } = true;

	public bool DetailLines { get; set; } = true;

	public bool FilledRegions { get; set; } = true;

	public bool MaskingRegions { get; set; } = true;

	public bool SpotDimensions { get; set; } = true;

	public bool InsulationLines { get; set; } = true;

	public bool BreakLines { get; set; } = true;

	public static SelectElement2DConfig CreateDefault()
	{
		return new SelectElement2DConfig();
	}

	public static SelectElement2DConfig CreateMbThepMu()
	{
		return new SelectElement2DConfig
		{
			Dims = false,
			TextNotes = false,
			Keynotes = false,
			Tags = true,
			Symbols = false,
			DetailItems = false,
			MultiRebar = false,
			RebarDetails = true,
			DetailLines = false,
			FilledRegions = false,
			MaskingRegions = false,
			SpotDimensions = false,
			InsulationLines = false,
			BreakLines = false
		};
	}

	internal static bool zDXWqgh7oycoIMSWKtmd()
	{
		return UOwm06h74Q93CDua8fsu == null;
	}
}
