using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public class FoundationLayout : MongCocBindableBase
{
	private static object DbgRIA6UDxnIy6yHE6SI;

	public int Nx { get; set; }

	public int Ny { get; set; }

	public double SpacingA { get; set; }

	public double EdgeMarginC { get; set; }

	public double LengthLd { get; set; }

	public double WidthBd { get; set; }

	public List<(double X, double Y)> PileCoordinates { get; set; } = new List<(double, double)>();

	public List<(double X, double Y)> SlabProfile { get; set; } = new List<(double, double)>();

	public double SlabArea { get; set; }

	internal static bool SbenmW6Ubtyv5cYPHU1I()
	{
		return DbgRIA6UDxnIy6yHE6SI == null;
	}
}
