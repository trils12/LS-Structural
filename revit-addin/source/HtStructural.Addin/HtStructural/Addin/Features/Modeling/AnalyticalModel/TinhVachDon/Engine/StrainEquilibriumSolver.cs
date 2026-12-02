using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public static class StrainEquilibriumSolver
{
	private static object LCdoxO6gheTZBi5PjVDr;

	public static double[] SVNNl7nV6go(DiscretizedSection discretizedSection_0, ConcreteMaterial concreteMaterial_0, WallSteelMaterial wallSteelMaterial_0, object object_1, bool bool_0 = true)
	{
		double[] array = new double[3];
		double uRef = discretizedSection_0.URef;
		for (int i = 0; i < discretizedSection_0.NCells; i++)
		{
			FxpNlgHBoDm(array, QViNlOjDBFp(concreteMaterial_0, lR2NlqRNQ6P(object_1, discretizedSection_0.Cx[i], discretizedSection_0.Cy[i], uRef)) * discretizedSection_0.Ca[i], discretizedSection_0.Cx[i], discretizedSection_0.Cy[i]);
		}
		for (int j = 0; j < discretizedSection_0.Sa.Length; j++)
		{
			double num = lR2NlqRNQ6P(object_1, discretizedSection_0.Sx[j], discretizedSection_0.Sy[j], uRef);
			double num2 = wallSteelMaterial_0.QclNUsF4Uxg(num) - ((!bool_0) ? 0.0 : QViNlOjDBFp(concreteMaterial_0, num));
			FxpNlgHBoDm(array, num2 * discretizedSection_0.Sa[j], discretizedSection_0.Sx[j], discretizedSection_0.Sy[j]);
		}
		return array;
	}

	private static double QViNlOjDBFp(ConcreteMaterial concreteMaterial_0, double double_0)
	{
		return concreteMaterial_0.FjtNH1AbYAD(Math.Max(double_0, 0.0 - concreteMaterial_0.Eps_b2));
	}

	private static double lR2NlqRNQ6P(object object_1, double double_0, double double_1, double double_2)
	{
		return ((double[])object_1)[0] + ((double[])object_1)[1] * double_1 / double_2 + ((double[])object_1)[2] * double_0 / double_2;
	}

	private static void FxpNlgHBoDm(object object_1, double double_0, double double_1, double double_2)
	{
		((double[])object_1)[0] += double_0;
		((double[])object_1)[1] += double_0 * double_2;
		((double[])object_1)[2] += double_0 * double_1;
	}

	public static StrainEquilibriumResult tBANlas8AUJ(DiscretizedSection discretizedSection_0, ConcreteMaterial concreteMaterial_0, WallSteelMaterial wallSteelMaterial_0, object object_1, bool bool_0 = true, bool bool_1 = true)
	{
		StrainEquilibriumResult strainEquilibriumResult = new StrainEquilibriumResult();
		if (object_1 == null || ((Array)object_1).Length != 3 || ((IEnumerable<double>)object_1).Any((double v) => double.IsNaN(v) || double.IsInfinity(v)))
		{
			strainEquilibriumResult.Note = "Nội lực không hữu hạn; không giải biến dạng.";
			return strainEquilibriumResult;
		}
		if (discretizedSection_0 == null || discretizedSection_0.NCells == 0 || discretizedSection_0.Sa == null || discretizedSection_0.Sa.Length == 0 || discretizedSection_0.Outlines == null)
		{
			strainEquilibriumResult.Note = "Thiếu phân tố bê tông, thép hoặc đường bao.";
			return strainEquilibriumResult;
		}
		double num = Math.Max(1.0, concreteMaterial_0.Rb * discretizedSection_0.Ag);
		double[] array = new double[3]
		{
			num,
			num * discretizedSection_0.URef,
			num * discretizedSection_0.URef
		};
		double[] q = new double[3];
		bool flag = true;
		int d0DB4JkEkPW;
		for (d0DB4JkEkPW = 1; d0DB4JkEkPW <= 5; d0DB4JkEkPW++)
		{
			double[] array2 = ((IEnumerable<double>)object_1).Select((double v) => v * (double)d0DB4JkEkPW / 5.0).ToArray();
			bool flag2 = false;
			for (int num2 = 0; num2 < 80; num2++)
			{
				strainEquilibriumResult.Iterations++;
				double[] array3 = SVNNl7nV6go(discretizedSection_0, concreteMaterial_0, wallSteelMaterial_0, q, bool_0);
				double[] array4 = new double[3];
				for (int num3 = 0; num3 < 3; num3++)
				{
					array4[num3] = (array3[num3] - array2[num3]) / array[num3];
				}
				double num4 = Ru1NlKeSBDa(array4);
				if (!(num4 < 1E-08))
				{
					double[,] array5 = new double[3, 3];
					for (int num5 = 0; num5 < 3; num5++)
					{
						double[] array6 = (double[])q.Clone();
						array6[num5] += 1E-07;
						double[] array7 = (double[])q.Clone();
						array7[num5] -= 1E-07;
						double[] array8 = SVNNl7nV6go(discretizedSection_0, concreteMaterial_0, wallSteelMaterial_0, array6, bool_0);
						double[] array9 = SVNNl7nV6go(discretizedSection_0, concreteMaterial_0, wallSteelMaterial_0, array7, bool_0);
						for (int num6 = 0; num6 < 3; num6++)
						{
							array5[num6, num5] = (array8[num6] - array9[num6]) / (2E-07 * array[num6]);
						}
					}
					double[] array10 = GdPNlEtmIRA(array5, array4.Select((double v) => 0.0 - v).ToArray());
					if (array10 == null)
					{
						break;
					}
					double num7 = array10.Max((double v) => Math.Abs(v));
					if (num7 > 0.003)
					{
						for (int num8 = 0; num8 < 3; num8++)
						{
							array10[num8] *= 0.003 / num7;
						}
					}
					bool flag3 = false;
					double num9 = 1.0;
					while (num9 >= 1.0 / 8192.0)
					{
						double[] array11 = new double[3]
						{
							q[0] + num9 * array10[0],
							q[1] + num9 * array10[1],
							q[2] + num9 * array10[2]
						};
						double[] array12 = SVNNl7nV6go(discretizedSection_0, concreteMaterial_0, wallSteelMaterial_0, array11, bool_0);
						if (Ru1NlKeSBDa(new double[3]
						{
							(array12[0] - array2[0]) / array[0],
							(array12[1] - array2[1]) / array[1],
							(array12[2] - array2[2]) / array[2]
						}) >= num4)
						{
							num9 *= 0.5;
							continue;
						}
						q = array11;
						flag3 = true;
						break;
					}
					if (!flag3)
					{
						break;
					}
					continue;
				}
				flag2 = true;
				break;
			}
			if (!flag2)
			{
				flag = false;
				break;
			}
		}
		strainEquilibriumResult.InternalForces = SVNNl7nV6go(discretizedSection_0, concreteMaterial_0, wallSteelMaterial_0, q, bool_0);
		strainEquilibriumResult.Residual = Ru1NlKeSBDa(new double[3]
		{
			(strainEquilibriumResult.InternalForces[0] - ((double[])object_1)[0]) / array[0],
			(strainEquilibriumResult.InternalForces[1] - ((double[])object_1)[1]) / array[1],
			(strainEquilibriumResult.InternalForces[2] - ((double[])object_1)[2]) / array[2]
		});
		strainEquilibriumResult.Converged = flag && strainEquilibriumResult.Residual < 1E-08;
		strainEquilibriumResult.Epsilon0 = q[0];
		strainEquilibriumResult.KappaX = q[1] / discretizedSection_0.URef;
		strainEquilibriumResult.KappaY = q[2] / discretizedSection_0.URef;
		double[] array13 = (from p in discretizedSection_0.Outlines.SelectMany((List<(double X, double Y)> o) => o)
			select lR2NlqRNQ6P(q, p.X, p.Y, discretizedSection_0.URef)).ToArray();
		if (array13.Length == 0)
		{
			strainEquilibriumResult.Converged = false;
			strainEquilibriumResult.Note = "Thiếu đường bao kiểm biến dạng mép.";
			return strainEquilibriumResult;
		}
		strainEquilibriumResult.ConcreteMax = Math.Max(0.0, 0.0 - array13.Min());
		strainEquilibriumResult.ConcreteLimit = ((!bool_1) ? concreteMaterial_0.Eps_b2 : concreteMaterial_0.PJtNHO5fESE(array13.Min(), array13.Max()));
		strainEquilibriumResult.SteelStrains = discretizedSection_0.Sa.Select((double a, int i) => lR2NlqRNQ6P(q, discretizedSection_0.Sx[i], discretizedSection_0.Sy[i], discretizedSection_0.URef)).ToArray();
		strainEquilibriumResult.SteelMax = strainEquilibriumResult.SteelStrains.Max((double e) => Math.Abs(e));
		strainEquilibriumResult.SteelLimit = wallSteelMaterial_0.Eps_su;
		strainEquilibriumResult.SteelStresses = strainEquilibriumResult.SteelStrains.Select(wallSteelMaterial_0.QclNUsF4Uxg).ToArray();
		strainEquilibriumResult.ConcreteStrains = discretizedSection_0.Ca.Select((double a, int i) => lR2NlqRNQ6P(q, discretizedSection_0.Cx[i], discretizedSection_0.Cy[i], discretizedSection_0.URef)).ToArray();
		strainEquilibriumResult.ConcreteStresses = strainEquilibriumResult.ConcreteStrains.Select((double e) => QViNlOjDBFp(concreteMaterial_0, e)).ToArray();
		StrainEquilibriumResult strainEquilibriumResult2 = strainEquilibriumResult;
		string note;
		if (strainEquilibriumResult.Converged)
		{
			note = (strainEquilibriumResult.Passed ? "Cân bằng hội tụ; biến dạng bê tông và thép đạt." : "Không đạt giới hạn biến dạng bê tông/thép.");
		}
		else
		{
			note = "CẦN KIỂM TRA — solver biến dạng chưa hội tụ; không kết luận đạt.";
		}
		strainEquilibriumResult2.Note = note;
		return strainEquilibriumResult;
	}

	private static double Ru1NlKeSBDa(object object_1)
	{
		return ((IEnumerable<double>)object_1).Max((double v) => Math.Abs(v));
	}

	private static double[] GdPNlEtmIRA(Array array_0, Array array_1)
	{
		double[,] array = (double[,])array_0.Clone();
		double[] array2 = (double[])array_1.Clone();
		int num = 0;
		while (true)
		{
			if (num < 3)
			{
				int num2 = num;
				for (int i = num + 1; i < 3; i++)
				{
					if (!(Math.Abs(array[i, num]) <= Math.Abs(array[num2, num])))
					{
						num2 = i;
					}
				}
				if (Math.Abs(array[num2, num]) < 1E-12)
				{
					break;
				}
				for (int j = num; j < 3; j++)
				{
					double num3 = array[num, j];
					array[num, j] = array[num2, j];
					array[num2, j] = num3;
				}
				double num4 = array2[num];
				array2[num] = array2[num2];
				array2[num2] = num4;
				for (int k = num + 1; k < 3; k++)
				{
					double num5 = array[k, num] / array[num, num];
					for (int l = num; l < 3; l++)
					{
						array[k, l] -= num5 * array[num, l];
					}
					array2[k] -= num5 * array2[num];
				}
				num++;
				continue;
			}
			double[] array3 = new double[3];
			for (int num6 = 2; num6 >= 0; num6--)
			{
				double num7 = array2[num6];
				for (int m = num6 + 1; m < 3; m++)
				{
					num7 -= array[num6, m] * array3[m];
				}
				array3[num6] = num7 / array[num6, num6];
			}
			return array3;
		}
		return null;
	}

	internal static bool o6wiTo6gwBXN0W6flJ4G()
	{
		return LCdoxO6gheTZBi5PjVDr == null;
	}
}
