using System.Windows;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public struct TrussPoint2D(double double_0, double double_1)
{
	public double X = double_0;

	public double Y = double_1;

	private static object okfkEFQhl42XndKpGqqt;

	public static TrussPoint2D sOWlPTYVfXe(Point point_0)
	{
		return new TrussPoint2D(point_0.X, point_0.Y);
	}

	public static TrussPoint2D operator +(TrussPoint2D trussPoint2D_0, TrussPoint2D trussPoint2D_1)
	{
		return new TrussPoint2D(trussPoint2D_0.X + trussPoint2D_1.X, trussPoint2D_0.Y + trussPoint2D_1.Y);
	}

	public static TrussPoint2D operator -(TrussPoint2D trussPoint2D_0, TrussPoint2D trussPoint2D_1)
	{
		return new TrussPoint2D(trussPoint2D_0.X - trussPoint2D_1.X, trussPoint2D_0.Y - trussPoint2D_1.Y);
	}

	public override string ToString()
	{
		return $"({X:F1}, {Y:F1})";
	}

	internal static bool BqFhU8QhMyRnoQTqs1Or()
	{
		return okfkEFQhl42XndKpGqqt == null;
	}
}
