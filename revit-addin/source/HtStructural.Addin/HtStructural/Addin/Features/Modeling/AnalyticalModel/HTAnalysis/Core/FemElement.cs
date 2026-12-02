using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class FemElement
{
	public int[] Nodes = Array.Empty<int>();

	public HtVec[] gJ0NWSTWacu = Array.Empty<HtVec>();

	public double[,] K = new double[0, 0];

	public double[] F = Array.Empty<double>();

	public double[,]? O9FNWWDuOEh;

	public double[]? bjnNW8rWlr6;

	public FemMember? Member;

	public FemPanel? Panel;

	public HtVec[] Points = Array.Empty<HtVec>();

	public double Offset;

	public double Length;

	public double CrjNW5DRGde;

	public double II1NWurcfvl;

	public double[] zpyNW1g9ier = Array.Empty<double>();

	public bool[] BbENW7Ymb8s = new bool[12];

	public List<(int, double, double[], double)> c18NWOVH07d = new List<(int, double, double[], double)>();

	public List<(HtVec, HtVec, HtVec, HtVec)> FFcNWqnc9b4 = new List<(HtVec, HtVec, HtVec, HtVec)>();

	private static object rl0Gup6F7PAHLxF4sEMt;

	public HtVec T1eNWf7k3HS(HtVec htVec_1)
	{
		return new HtVec(gJ0NWSTWacu[0].Dot(htVec_1), gJ0NWSTWacu[1].Dot(htVec_1), gJ0NWSTWacu[2].Dot(htVec_1));
	}

	public void cmFNWIejKE7()
	{
		if (Member == null)
		{
			return;
		}
		O9FNWWDuOEh = (double[,])K.Clone();
		bjnNW8rWlr6 = (double[])F.Clone();
		for (int i = 0; i < 12; i++)
		{
			if (!BbENW7Ymb8s[i])
			{
				continue;
			}
			double num = K[i, i];
			if (num >= 1E-12)
			{
				double[] array = new double[12];
				for (int j = 0; j < 12; j++)
				{
					array[j] = K[i, j];
				}
				c18NWOVH07d.Add((i, num, array, F[i]));
				for (int k = 0; k < 12; k++)
				{
					if (k == i)
					{
						continue;
					}
					F[k] -= array[k] * F[i] / num;
					for (int l = 0; l < 12; l++)
					{
						if (l != i)
						{
							K[k, l] -= array[k] * array[l] / num;
						}
					}
				}
				for (int m = 0; m < 12; m++)
				{
					double[,] k2 = K;
					int num2 = i;
					int num3 = m;
					double[,] k3 = K;
					int num4 = m;
					int num5 = i;
					double num6 = 0.0;
					k3[num4, num5] = 0.0;
					k2[num2, num3] = num6;
				}
				F[i] = 0.0;
			}
			else if (Math.Abs(F[i]) > 1E-09)
			{
				throw new InvalidOperationException("Tải tác dụng lên bậc tự do đã giải phóng: " + Member.Name + ".");
			}
		}
	}

	public void VruNWyb9iu2()
	{
		for (int num = c18NWOVH07d.Count - 1; num >= 0; num--)
		{
			(int, double, double[], double) tuple = c18NWOVH07d[num];
			double num2 = tuple.Item4;
			for (int i = 0; i < zpyNW1g9ier.Length; i++)
			{
				if (i != tuple.Item1)
				{
					num2 -= tuple.Item3[i] * zpyNW1g9ier[i];
				}
			}
			zpyNW1g9ier[tuple.Item1] = num2 / tuple.Item2;
		}
	}

	internal static bool xhkgnD6FO0kHf8UOI8b9()
	{
		return rl0Gup6F7PAHLxF4sEMt == null;
	}
}
