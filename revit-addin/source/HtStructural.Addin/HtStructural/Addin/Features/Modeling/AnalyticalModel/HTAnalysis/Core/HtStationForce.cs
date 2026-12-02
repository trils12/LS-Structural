namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtStationForce
{
	internal static object nyHoPj6oXAjwFqCicw8E;

	public double X { get; set; }

	public double M { get; set; }

	public double V { get; set; }

	public double N { get; set; }

	public double M2 { get; set; }

	public double V3 { get; set; }

	public double T { get; set; }

	public double M3
	{
		get
		{
			return M;
		}
		set
		{
			M = value;
		}
	}

	public double V2
	{
		get
		{
			return V;
		}
		set
		{
			V = value;
		}
	}

	public bool IsMeshNode { get; set; }

	public HtStationForce()
	{
	}

	public HtStationForce(double x, double m, double v = 0.0, double n = 0.0)
	{
		X = x;
		M = m;
		V = v;
		N = n;
	}

	internal static bool xumwio6o0Tq5cWw85nkt()
	{
		return nyHoPj6oXAjwFqCicw8E == null;
	}
}
