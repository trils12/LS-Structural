namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtPhysicalBeamDto
{
	private static object TBKlsq6ATSKjtdOIMfEJ;

	public int Id { get; set; }

	public string Mark { get; set; } = string.Empty;

	public string SectionName { get; set; } = string.Empty;

	public double X1 { get; set; }

	public double Y1 { get; set; }

	public double Z1 { get; set; }

	public double X2 { get; set; }

	public double Y2 { get; set; }

	public double Z2 { get; set; }

	public double Width { get; set; } = 0.22;

	public double Height { get; set; } = 0.4;

	public double YOffset { get; set; }

	public double LocX1 { get; set; }

	public double LocY1 { get; set; }

	public double LocX2 { get; set; }

	public double LocY2 { get; set; }

	public int Story { get; set; }

	public string LevelName { get; set; } = string.Empty;

	internal static bool NV4Bxg6A3kSZKRdsiE2F()
	{
		return TBKlsq6ATSKjtdOIMfEJ == null;
	}
}
