namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public struct RegionFiberGrid(double[] double_0, double[] double_1, double[] double_2, double[] double_3, double[] double_4)
{
	public double[] X = double_0;

	public double[] Y = double_1;

	public double[] A = double_2;

	public double[] Ix = double_3;

	public double[] Iy = double_4;

	internal static object f9LBdn6O2tc83dvPGXr0;

	public static RegionFiberGrid Empty => new RegionFiberGrid(new double[0], new double[0], new double[0], new double[0], new double[0]);

	internal static bool zABb7g6OfTNXiFBPUQ76()
	{
		return f9LBdn6O2tc83dvPGXr0 == null;
	}
}
