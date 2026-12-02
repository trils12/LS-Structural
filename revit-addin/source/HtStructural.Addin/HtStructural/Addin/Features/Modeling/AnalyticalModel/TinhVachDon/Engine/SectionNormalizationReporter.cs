using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public static class SectionNormalizationReporter
{
	private static object a76dQ66qCIwhrNQSnxZM;

	private static (double, double) H2oNLbLwFwq(DiscretizedSection discretizedSection_0, double double_0, double double_1)
	{
		if (discretizedSection_0 == null || discretizedSection_0.URef <= 0.0 || double.IsNaN(discretizedSection_0.URef) || double.IsInfinity(discretizedSection_0.URef))
		{
			throw new ArgumentException("Tiết diện hoặc kích thước chuẩn hóa không hợp lệ.");
		}
		List<(double, double)> list = discretizedSection_0.Outlines?.SelectMany((List<(double X, double Y)> o) => o).ToList();
		if (list == null || list.Count == 0)
		{
			throw new InvalidOperationException("Thiếu đường bao bê tông để xác định biến dạng tại mép tiết diện.");
		}
		List<double> source = list.Select(((double X, double Y) p) => (p.X * double_0 + p.Y * double_1) / discretizedSection_0.URef).ToList();
		if (source.Any((double v) => double.IsNaN(v) || double.IsInfinity(v)))
		{
			throw new InvalidOperationException("Đường bao bê tông chứa tọa độ không hợp lệ.");
		}
		return (source.Min(), source.Max());
	}

	private static string yZ2NLvVLhaR(DiscretizedSection discretizedSection_0)
	{
		if (discretizedSection_0.Sa != null && discretizedSection_0.Sa.Length != 0)
		{
			return "Không xác định được hệ số tỉ lệ - tiết diện không hợp lệ.";
		}
		return "Tiết diện chưa có thanh cốt thép dọc nào nên không dựng được mặt tương tác. Kiểm tra lại số cây thép vùng biên và thép phân bố (cả hai đang bằng 0?).";
	}

	private static double[] UTgNLBgMCbp(DiscretizedSection discretizedSection_0, ConcreteMaterial concreteMaterial_0, WallSteelMaterial wallSteelMaterial_0, object object_1, object object_2, bool bool_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		for (int i = 0; i < discretizedSection_0.NCells; i++)
		{
			double num4 = concreteMaterial_0.FjtNH1AbYAD(((double[])object_1)[i]) * discretizedSection_0.Ca[i];
			num += num4;
			num2 += num4 * discretizedSection_0.Cy[i];
			num3 += num4 * discretizedSection_0.Cx[i];
		}
		if (discretizedSection_0.Sa.Length != 0)
		{
			for (int j = 0; j < discretizedSection_0.Sa.Length; j++)
			{
				double num5 = wallSteelMaterial_0.QclNUsF4Uxg(((double[])object_2)[j]);
				if (bool_0)
				{
					num5 -= concreteMaterial_0.QM5NH7hIw6b(((double[])object_2)[j]);
				}
				double num6 = num5 * discretizedSection_0.Sa[j];
				num += num6;
				num2 += num6 * discretizedSection_0.Sy[j];
				num3 += num6 * discretizedSection_0.Sx[j];
			}
		}
		return new double[3] { num, num2, num3 };
	}

	public static (double[][], Dictionary<string, object>) DmeNLGSZKvI(DiscretizedSection discretizedSection_0, ConcreteMaterial concreteMaterial_0, WallSteelMaterial wallSteelMaterial_0, double double_0, object object_1, bool bool_0 = true, bool bool_1 = true)
	{
		int num = ((Array)object_1).Length;
		double num2 = Math.Cos(double_0);
		double num3 = Math.Sin(double_0);
		(double, double) tuple = H2oNLbLwFwq(discretizedSection_0, num2, num3);
		double[] array = new double[discretizedSection_0.NCells];
		for (int i = 0; i < discretizedSection_0.NCells; i++)
		{
			array[i] = (discretizedSection_0.Cx[i] * num2 + discretizedSection_0.Cy[i] * num3) / discretizedSection_0.URef;
		}
		double[] array2 = new double[discretizedSection_0.Sa.Length];
		for (int j = 0; j < discretizedSection_0.Sa.Length; j++)
		{
			array2[j] = (discretizedSection_0.Sx[j] * num2 + discretizedSection_0.Sy[j] * num3) / discretizedSection_0.URef;
		}
		double[][] array3 = new double[num][];
		double[] array4 = new double[num];
		double[] array5 = new double[num];
		string[] array6 = new string[num];
		for (int k = 0; k < num; k++)
		{
			double num4 = Math.Cos(((double[])object_1)[k]);
			double num5 = Math.Sin(((double[])object_1)[k]);
			double val = num4 + num5 * tuple.Item1;
			double val2 = num4 + num5 * tuple.Item2;
			double num6 = Math.Min(val, val2);
			double double_1 = Math.Max(val, val2);
			double[] array7 = new double[discretizedSection_0.NCells];
			for (int l = 0; l < discretizedSection_0.NCells; l++)
			{
				double num7 = num4 + num5 * array[l];
				array7[l] = num7;
			}
			double[] array8 = new double[discretizedSection_0.Sa.Length];
			double num8 = 0.0;
			for (int m = 0; m < discretizedSection_0.Sa.Length; m++)
			{
				double num9 = Math.Abs(array8[m] = num4 + num5 * array2[m]);
				if (!(num9 <= num8))
				{
					num8 = num9;
				}
			}
			double num10 = (array4[k] = ((!bool_1) ? concreteMaterial_0.Eps_b2 : concreteMaterial_0.PJtNHO5fESE(num6, double_1)));
			double num11 = ((num6 >= 0.0) ? double.PositiveInfinity : (num10 / Math.Abs(num6)));
			double num12 = ((num8 <= 0.0) ? double.PositiveInfinity : (wallSteelMaterial_0.Eps_su / num8));
			double num13 = Math.Min(num11, num12);
			if (double.IsInfinity(num13) || double.IsNaN(num13))
			{
				throw new Exception(yZ2NLvVLhaR(discretizedSection_0));
			}
			array5[k] = num13;
			array6[k] = ((num11 > num12) ? "steel" : "concrete");
			double[] array9 = new double[discretizedSection_0.NCells];
			for (int n = 0; n < discretizedSection_0.NCells; n++)
			{
				array9[n] = num13 * array7[n];
			}
			double[] array10 = new double[discretizedSection_0.Sa.Length];
			for (int num14 = 0; num14 < discretizedSection_0.Sa.Length; num14++)
			{
				array10[num14] = num13 * array8[num14];
			}
			array3[k] = UTgNLBgMCbp(discretizedSection_0, concreteMaterial_0, wallSteelMaterial_0, array9, array10, bool_0);
		}
		Dictionary<string, object> item = new Dictionary<string, object>
		{
			{ "eps_bu", array4 },
			{ "scale", array5 },
			{ "governed_by", array6 }
		};
		return (array3, item);
	}

	public static InteractionSurface UgqNLh1g0U6(DiscretizedSection discretizedSection_0, ConcreteMaterial concreteMaterial_0, WallSteelMaterial wallSteelMaterial_0, int int_0 = 36, int int_1 = 61, bool bool_0 = true, bool bool_1 = true)
	{
		if (int_0 < 4 || int_1 < 3)
		{
			throw new ArgumentOutOfRangeException("Số bước mặt tương tác phải có ít nhất 4 góc và 3 trạng thái biến dạng.");
		}
		double[] array = new double[int_0];
		for (int i = 0; i < int_0; i++)
		{
			array[i] = Math.PI * 2.0 * (double)i / (double)int_0;
		}
		double[] array2 = new double[int_1];
		for (int j = 0; j < int_1; j++)
		{
			array2[j] = Math.PI * (double)j / (double)(int_1 - 1);
		}
		double[,,] array3 = new double[int_0, int_1, 3];
		for (int k = 0; k < int_0; k++)
		{
			double[][] item = DmeNLGSZKvI(discretizedSection_0, concreteMaterial_0, wallSteelMaterial_0, array[k], array2, bool_0, bool_1).Item1;
			for (int l = 0; l < int_1; l++)
			{
				array3[k, l, 0] = item[l][0];
				array3[k, l, 1] = item[l][1];
				array3[k, l, 2] = item[l][2];
			}
		}
		return new InteractionSurface
		{
			Pts = array3,
			Beta = array,
			Phi = array2,
			Ag = discretizedSection_0.Ag,
			Rb = concreteMaterial_0.Rb,
			URef = discretizedSection_0.URef
		};
	}

	public static (double, double) tgZNLwdRXpB(InteractionSurface interactionSurface_0, object object_1)
	{
		(double, double) tuple = interactionSurface_0.ie6NLm9oqKM();
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		double num = double.MaxValue;
		double item3 = 0.0;
		double item4 = 0.0;
		for (int i = 0; i < interactionSurface_0.Pts.GetLength(0); i++)
		{
			for (int j = 0; j < interactionSurface_0.Pts.GetLength(1); j++)
			{
				double num2 = (interactionSurface_0.Pts[i, j, 0] - ((double[])object_1)[0]) / item;
				double num3 = (interactionSurface_0.Pts[i, j, 1] - ((double[])object_1)[1]) / item2;
				double num4 = (interactionSurface_0.Pts[i, j, 2] - ((double[])object_1)[2]) / item2;
				double num5 = num2 * num2 + num3 * num3 + num4 * num4;
				if (!(num5 >= num))
				{
					num = num5;
					item3 = interactionSurface_0.Beta[i];
					item4 = interactionSurface_0.Phi[j];
				}
			}
		}
		return (item3, item4);
	}

	public static Dictionary<string, object> gsjNLQpjxwd(DiscretizedSection discretizedSection_0, ConcreteMaterial concreteMaterial_0, WallSteelMaterial wallSteelMaterial_0, double double_0, double double_1, bool bool_0 = true, bool bool_1 = true)
	{
		double num = Math.Cos(double_0);
		double num2 = Math.Sin(double_0);
		double num3 = Math.Cos(double_1);
		double num4 = Math.Sin(double_1);
		(double, double) tuple = H2oNLbLwFwq(discretizedSection_0, num, num2);
		double val = num3 + num4 * tuple.Item1;
		double val2 = num3 + num4 * tuple.Item2;
		double[] array = new double[discretizedSection_0.NCells];
		double num5 = Math.Min(val, val2);
		double num6 = Math.Max(val, val2);
		for (int i = 0; i < discretizedSection_0.NCells; i++)
		{
			array[i] = (discretizedSection_0.Cx[i] * num + discretizedSection_0.Cy[i] * num2) / discretizedSection_0.URef;
		}
		double[] array2 = new double[discretizedSection_0.Sa.Length];
		double num7 = 0.0;
		for (int j = 0; j < discretizedSection_0.Sa.Length; j++)
		{
			array2[j] = (discretizedSection_0.Sx[j] * num + discretizedSection_0.Sy[j] * num2) / discretizedSection_0.URef;
			double num8 = Math.Abs(num3 + num4 * array2[j]);
			if (!(num8 <= num7))
			{
				num7 = num8;
			}
		}
		double num9 = ((!bool_1) ? concreteMaterial_0.Eps_b2 : concreteMaterial_0.PJtNHO5fESE(num5, num6));
		double num10 = ((num5 >= 0.0) ? double.PositiveInfinity : (num9 / Math.Abs(num5)));
		double num11 = ((num7 <= 0.0) ? double.PositiveInfinity : (wallSteelMaterial_0.Eps_su / num7));
		double num12 = Math.Min(num10, num11);
		if (double.IsInfinity(num12) || double.IsNaN(num12))
		{
			throw new Exception(yZ2NLvVLhaR(discretizedSection_0));
		}
		double[] array3 = new double[discretizedSection_0.NCells];
		double num13 = num12 * num5;
		double num14 = num12 * num6;
		int num15 = 0;
		for (int k = 0; k < discretizedSection_0.NCells; k++)
		{
			array3[k] = num12 * (num3 + num4 * array[k]);
			if (!(array3[k] >= 0.0))
			{
				num15++;
			}
		}
		double[] array4 = new double[discretizedSection_0.Sa.Length];
		double num16 = 0.0;
		double num17 = 0.0;
		if (discretizedSection_0.Sa.Length != 0)
		{
			num16 = double.PositiveInfinity;
			num17 = double.NegativeInfinity;
			for (int l = 0; l < discretizedSection_0.Sa.Length; l++)
			{
				array4[l] = num12 * (num3 + num4 * array2[l]);
				if (!(array4[l] >= num16))
				{
					num16 = array4[l];
				}
				if (!(array4[l] <= num17))
				{
					num17 = array4[l];
				}
			}
		}
		double num18 = 0.0;
		double num19 = 0.0;
		double num20 = 0.0;
		for (int m = 0; m < discretizedSection_0.NCells; m++)
		{
			double num21 = concreteMaterial_0.FjtNH1AbYAD(array3[m]) * discretizedSection_0.Ca[m];
			num18 += num21;
			num19 += num21 * discretizedSection_0.Cy[m];
			num20 += num21 * discretizedSection_0.Cx[m];
		}
		double num22 = 0.0;
		double num23 = 0.0;
		double num24 = 0.0;
		for (int n = 0; n < discretizedSection_0.Sa.Length; n++)
		{
			double num25 = wallSteelMaterial_0.QclNUsF4Uxg(array4[n]);
			if (bool_0)
			{
				num25 -= concreteMaterial_0.QM5NH7hIw6b(array4[n]);
			}
			double num26 = num25 * discretizedSection_0.Sa[n];
			num22 += num26;
			num23 += num26 * discretizedSection_0.Sy[n];
			num24 += num26 * discretizedSection_0.Sx[n];
		}
		return new Dictionary<string, object>
		{
			["N"] = num18 + num22,
			["Mx"] = num19 + num23,
			["My"] = num20 + num24,
			["Nb"] = num18,
			["Mxb"] = num19,
			["Myb"] = num20,
			["Ns"] = num22,
			["Mxs"] = num23,
			["Mys"] = num24,
			["eps_bu"] = num9,
			["eps_b2"] = concreteMaterial_0.Eps_b2,
			["eps_b0"] = concreteMaterial_0.Eps_b0,
			["scale"] = num12,
			["governed_by"] = ((num10 > num11) ? "steel" : "concrete"),
			["eps_c_min"] = num13,
			["eps_c_max"] = num14,
			["eps_s_min"] = num16,
			["eps_s_max"] = num17,
			["n_comp_cells"] = num15,
			["n_cells"] = discretizedSection_0.NCells
		};
	}

	internal static bool IEr1mj6qiHrQMwRw6e80()
	{
		return a76dQ66qCIwhrNQSnxZM == null;
	}
}
