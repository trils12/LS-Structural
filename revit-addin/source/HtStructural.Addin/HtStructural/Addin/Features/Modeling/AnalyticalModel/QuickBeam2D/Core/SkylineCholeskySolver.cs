using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D.Core;

public class SkylineCholeskySolver
{
	private static object QVNugC6uKK8qr2Ay1j0f;

	public bool dDcjocTuNCg(SkylineMatrix cgcavzjoCn8m31PaJDk8_0)
	{
		int neq = cgcavzjoCn8m31PaJDk8_0.Neq;
		int[] diag = cgcavzjoCn8m31PaJDk8_0.Diag;
		double[] a = cgcavzjoCn8m31PaJDk8_0.A;
		for (int i = 0; i < neq; i++)
		{
			int num = diag[i] - ((i == 0) ? (-1) : diag[i - 1]);
			int num2 = i - num + 1;
			for (int j = num2; j < i; j++)
			{
				int num3 = diag[j] - ((j != 0) ? diag[j - 1] : (-1));
				int num4 = Math.Max(num2, j - num3 + 1);
				double num5 = 0.0;
				for (int k = num4; k < j; k++)
				{
					int num6 = diag[j] - (j - k);
					int num7 = diag[i] - (i - k);
					num5 += a[num6] * a[num7] * a[diag[k]];
				}
				int num8 = diag[i] - (i - j);
				a[num8] = (a[num8] - num5) / a[diag[j]];
			}
			double num9 = 0.0;
			for (int l = num2; l < i; l++)
			{
				int num10 = diag[i] - (i - l);
				double num11 = a[num10];
				num9 += num11 * num11 * a[diag[l]];
			}
			a[diag[i]] -= num9;
			if (Math.Abs(a[diag[i]]) < 1E-12)
			{
				a[diag[i]] = ((a[diag[i]] >= 0.0) ? 1E-12 : (-1E-12));
			}
		}
		return true;
	}

	public double[] waJjoTIldVs(SkylineMatrix cgcavzjoCn8m31PaJDk8_0, double[] double_0)
	{
		int neq = cgcavzjoCn8m31PaJDk8_0.Neq;
		int[] diag = cgcavzjoCn8m31PaJDk8_0.Diag;
		double[] a = cgcavzjoCn8m31PaJDk8_0.A;
		double[] array = new double[neq];
		Array.Copy(double_0, array, neq);
		for (int i = 0; i < neq; i++)
		{
			int num = diag[i] - ((i == 0) ? (-1) : diag[i - 1]);
			int num2 = i - num + 1;
			double num3 = 0.0;
			for (int j = num2; j < i; j++)
			{
				num3 += a[diag[i] - (i - j)] * array[j];
			}
			array[i] -= num3;
		}
		for (int k = 0; k < neq; k++)
		{
			array[k] /= a[diag[k]];
		}
		for (int num4 = neq - 1; num4 >= 0; num4--)
		{
			int num5 = diag[num4] - ((num4 == 0) ? (-1) : diag[num4 - 1]);
			for (int l = num4 - num5 + 1; l < num4; l++)
			{
				array[l] -= a[diag[num4] - (num4 - l)] * array[num4];
			}
		}
		return array;
	}

	internal static bool z6rvED6uEnHlElbNF5Xb()
	{
		return QVNugC6uKK8qr2Ay1j0f == null;
	}
}
