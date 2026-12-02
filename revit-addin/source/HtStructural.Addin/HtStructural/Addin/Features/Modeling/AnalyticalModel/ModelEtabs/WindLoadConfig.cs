namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public class WindLoadConfig
{
	internal static object cTiRWb6w3IHxb4Jx4JqN;

	public string WindZone { get; set; } = "II-B";

	public double Q0 { get; set; } = 0.95;

	public string TerrainType { get; set; } = "B";

	public double GammaP { get; set; } = 2.1;

	public string ConsequenceClass { get; set; } = "C2";

	public double ImportanceK { get; set; } = 1.0;

	public double CPush { get; set; } = 0.8;

	public double CPull { get; set; } = 0.5;

	public double TotalC => CPush + CPull;

	internal static bool xqTUZl6wZ2K0P8B7u7f0()
	{
		return cTiRWb6w3IHxb4Jx4JqN == null;
	}
}
