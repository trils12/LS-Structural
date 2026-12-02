using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreateAnalyticalModel;

internal static class SlabBoundaryAligner
{
	private static object HZn7Ry6XcgLgNd72X9Oj;

	internal static double[][] Align(double[][] polygon, IEnumerable<double[][]> beams, double tolerance, double zTolerance, double offset, int edgeIndex, out int changed)
	{
		changed = 0;
		if (polygon.Length < 3 || tolerance < 0.0 || !(zTolerance >= 0.0))
		{
			throw new InvalidOperationException("Invalid input");
		}
		if (polygon.Max((double[] p) => p[2]) - polygon.Min((double[] p) => p[2]) <= 0.001)
		{
			int n = polygon.Length;
			double[][] array = polygon.Select((double[] p) => (double[])p.Clone()).ToArray();
			double[][] array2 = polygon.Select((double[] p, int i) => (double[])polygon[(i + 1) % n].Clone()).ToArray();
			List<double[][]> list = beams.ToList();
			for (int num = 0; num < n; num++)
			{
				if (edgeIndex >= 0 && edgeIndex != num)
				{
					continue;
				}
				double[] array3 = polygon[num];
				double[] array4 = polygon[(num + 1) % n];
				double num2 = array4[0] - array3[0];
				double num3 = array4[1] - array3[1];
				double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
				if (num4 >= 0.001)
				{
					num2 /= num4;
					num3 /= num4;
					double num5 = double.PositiveInfinity;
					double[][] array5 = null;
					foreach (double[][] item in list)
					{
						double[] array6 = item[0];
						double[] array7 = item[1];
						if (Math.Max(Math.Abs(array6[2] - array3[2]), Math.Abs(array7[2] - array3[2])) > zTolerance + 1E-09)
						{
							continue;
						}
						double num6 = array7[0] - array6[0];
						double num7 = array7[1] - array6[1];
						double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
						if (num8 < 0.001)
						{
							continue;
						}
						num6 /= num8;
						num7 /= num8;
						if (Math.Abs(num2 * num6 + num3 * num7) < 0.9998)
						{
							continue;
						}
						double num9 = (array3[0] - array6[0]) * (0.0 - num7) + (array3[1] - array6[1]) * num6;
						double num10 = (array4[0] - array6[0]) * (0.0 - num7) + (array4[1] - array6[1]) * num6;
						double num11 = Math.Max(Math.Abs(num9), Math.Abs(num10));
						if (!(num11 > tolerance + 1E-09) && !(num11 >= num5))
						{
							double val = (array3[0] - array6[0]) * num6 + (array3[1] - array6[1]) * num7;
							double val2 = (array4[0] - array6[0]) * num6 + (array4[1] - array6[1]) * num7;
							if (!(Math.Min(Math.Max(val, val2), num8) - Math.Max(Math.Min(val, val2), 0.0) <= 0.001))
							{
								double num12 = ((!(num2 * num6 + num3 * num7 < 0.0)) ? 1 : (-1));
								array5 = new double[2][]
								{
									new double[3]
									{
										array3[0] + (0.0 - num7) * (offset * num12 - num9),
										array3[1] + num6 * (offset * num12 - num9),
										array3[2]
									},
									new double[3]
									{
										array4[0] + (0.0 - num7) * (offset * num12 - num10),
										array4[1] + num6 * (offset * num12 - num10),
										array4[2]
									}
								};
								num5 = num11;
							}
						}
					}
					if (array5 != null)
					{
						array[num] = array5[0];
						array2[num] = array5[1];
						if (!(Distance(array[num], array3) <= 1E-06) || Distance(array2[num], array4) > 1E-06)
						{
							changed++;
						}
					}
					continue;
				}
				throw new InvalidOperationException("Short edge");
			}
			double[][] array8 = new double[n][];
			for (int num13 = 0; num13 < n; num13++)
			{
				int num14 = (num13 + n - 1) % n;
				double[] array9 = array[num14];
				double[] array10 = array2[num14];
				double[] array11 = array[num13];
				double[] obj = array2[num13];
				double num15 = array10[0] - array9[0];
				double num16 = array10[1] - array9[1];
				double num17 = obj[0] - array11[0];
				double num18 = obj[1] - array11[1];
				double num19 = num15 * num18 - num16 * num17;
				if (Math.Abs(num19) >= 1E-10 * Math.Sqrt((num15 * num15 + num16 * num16) * (num17 * num17 + num18 * num18)))
				{
					double num20 = ((array11[0] - array9[0]) * num18 - (array11[1] - array9[1]) * num17) / num19;
					array8[num13] = new double[3]
					{
						array9[0] + num20 * num15,
						array9[1] + num20 * num16,
						polygon[num13][2]
					};
				}
				else
				{
					if (!(Distance(array10, array11) <= 0.001))
					{
						throw new InvalidOperationException("Adjacent parallel edges do not join");
					}
					array8[num13] = new double[3]
					{
						(array10[0] + array11[0]) / 2.0,
						(array10[1] + array11[1]) / 2.0,
						polygon[num13][2]
					};
				}
				if (!(Distance(array8[num13], polygon[num13]) <= 2.0 * (tolerance + Math.Abs(offset)) + 0.001))
				{
					throw new InvalidOperationException("Corner moves beyond tolerance");
				}
			}
			if (!FHPjlBdic3k(array8) || !(JP1jlvhTLMH(array8) * JP1jlvhTLMH(polygon) > 0.0))
			{
				throw new InvalidOperationException("Invalid or self-intersecting boundary");
			}
			return array8;
		}
		throw new InvalidOperationException("Sloped slab needs separate alignment");
	}

	private static double Distance(object a, object b)
	{
		return Math.Sqrt(Math.Pow(((double[])a)[0] - ((double[])b)[0], 2.0) + Math.Pow(((double[])a)[1] - ((double[])b)[1], 2.0));
	}

	private static double JP1jlvhTLMH(object object_1)
	{
		double num = 0.0;
		for (int i = 1; i + 1 < ((Array)object_1).Length; i++)
		{
			num += (((double[])((object[])object_1)[i])[0] - ((double[])((object[])object_1)[0])[0]) * (((double[])((object[])object_1)[i + 1])[1] - ((double[])((object[])object_1)[0])[1]) - (((double[])((object[])object_1)[i])[1] - ((double[])((object[])object_1)[0])[1]) * (((double[])((object[])object_1)[i + 1])[0] - ((double[])((object[])object_1)[0])[0]);
		}
		return num / 2.0;
	}

	internal static bool FHPjlBdic3k(object object_1)
	{
		if (((Array)object_1).Length < 3 || ((IEnumerable<double[]>)object_1).Any((double[] v) => v.Any((double x) => double.IsNaN(x) || double.IsInfinity(x))) || Math.Abs(JP1jlvhTLMH(object_1)) < 1E-06)
		{
			return false;
		}
		for (int num = 0; num < ((Array)object_1).Length; num++)
		{
			double[] array = (double[])((object[])object_1)[num];
			double[] array2 = (double[])((object[])object_1)[(num + 1) % ((Array)object_1).Length];
			if (!(Distance(array, array2) < 0.001))
			{
				for (int num2 = num + 1; num2 < ((Array)object_1).Length; num2++)
				{
					if (num2 != num + 1 && (num != 0 || num2 != ((Array)object_1).Length - 1))
					{
						double[] array3 = (double[])((object[])object_1)[num2];
						double[] array4 = (double[])((object[])object_1)[(num2 + 1) % ((Array)object_1).Length];
						if (GridSnapHelper.bQXjlJMTuJD(array[0], array[1], array2[0], array2[1], array3[0], array3[1], array4[0], array4[1], out var _, out var _))
						{
							return false;
						}
						if (n2ejlGkNkw8(array, array2, array3) || n2ejlGkNkw8(array, array2, array4) || n2ejlGkNkw8(array3, array4, array) || n2ejlGkNkw8(array3, array4, array2))
						{
							return false;
						}
					}
				}
				continue;
			}
			return false;
		}
		return true;
	}

	private static bool n2ejlGkNkw8(object object_1, object object_2, object object_3)
	{
		double num = Distance(object_1, object_2);
		if (Math.Abs((((double[])object_2)[0] - ((double[])object_1)[0]) * (((double[])object_3)[1] - ((double[])object_1)[1]) - (((double[])object_2)[1] - ((double[])object_1)[1]) * (((double[])object_3)[0] - ((double[])object_1)[0])) > 1E-08 * num || !(((double[])object_3)[0] >= Math.Min(((double[])object_1)[0], ((double[])object_2)[0]) - 1E-08) || !(((double[])object_3)[0] <= Math.Max(((double[])object_1)[0], ((double[])object_2)[0]) + 1E-08) || !(((double[])object_3)[1] >= Math.Min(((double[])object_1)[1], ((double[])object_2)[1]) - 1E-08))
		{
			return false;
		}
		return ((double[])object_3)[1] <= Math.Max(((double[])object_1)[1], ((double[])object_2)[1]) + 1E-08;
	}

	internal static double[][] ecxjlhyEA34(object object_1, IEnumerable<double[][]> ienumerable_0, IEnumerable<double[]> ienumerable_1, double double_0, double double_1, double double_2, out int int_0)
	{
		int_0 = 0;
		if (object_1 == null || ((Array)object_1).Length < 3 || double_0 < 0.0 || !(double_1 >= 0.0))
		{
			throw new InvalidOperationException("Invalid input");
		}
		double lqjvt8FU53t = ((double[])((object[])object_1)[0])[2];
		if (((IEnumerable<double[]>)object_1).Max((double[] p) => p[2]) - ((IEnumerable<double[]>)object_1).Min((double[] p) => p[2]) <= 0.001)
		{
			List<double[][]> list = ienumerable_0.Where((double[][] b) => Math.Max(Math.Abs(b[0][2] - lqjvt8FU53t), Math.Abs(b[1][2] - lqjvt8FU53t)) <= double_1 + 1E-09).ToList();
			List<double[]> list2 = new List<double[]>();
			foreach (double[][] item in list)
			{
				list2.Add(new double[3]
				{
					item[0][0],
					item[0][1],
					lqjvt8FU53t
				});
				list2.Add(new double[3]
				{
					item[1][0],
					item[1][1],
					lqjvt8FU53t
				});
			}
			for (int num = 0; num < list.Count; num++)
			{
				double[][] array = list[num];
				for (int num2 = num + 1; num2 < list.Count; num2++)
				{
					double[][] array2 = list[num2];
					if (sDsjlQlQJKX(array[0][0], array[0][1], array[1][0], array[1][1], array2[0][0], array2[0][1], array2[1][0], array2[1][1], out var double_3, out var double_4) && GSdjl67yGkJ(double_3, double_4, array[0][0], array[0][1], array[1][0], array[1][1]) <= double_0 + 0.1 && GSdjl67yGkJ(double_3, double_4, array2[0][0], array2[0][1], array2[1][0], array2[1][1]) <= double_0 + 0.1)
					{
						list2.Add(new double[3] { double_3, double_4, lqjvt8FU53t });
					}
				}
			}
			if (ienumerable_1 != null)
			{
				foreach (double[] item2 in ienumerable_1)
				{
					if (Math.Abs(item2[2] - lqjvt8FU53t) <= double_1 + 1E-09)
					{
						list2.Add(new double[3]
						{
							item2[0],
							item2[1],
							lqjvt8FU53t
						});
					}
				}
			}
			List<double[]> list3 = new List<double[]>();
			foreach (double[] sgXvt19svdi in list2)
			{
				if (!list3.Any((double[] u) => Distance(u, sgXvt19svdi) < 0.015))
				{
					list3.Add(sgXvt19svdi);
				}
			}
			int num3 = ((Array)object_1).Length;
			double[][] array3 = new double[num3][];
			for (int num4 = 0; num4 < num3; num4++)
			{
				double[] array4 = (double[])((object[])object_1)[num4];
				double num5 = double.PositiveInfinity;
				double[] array5 = null;
				foreach (double[] item3 in list3)
				{
					double num6 = Distance(array4, item3);
					if (num6 <= double_0 + 1E-09 && num6 < num5)
					{
						num5 = num6;
						array5 = new double[3]
						{
							item3[0],
							item3[1],
							lqjvt8FU53t
						};
					}
				}
				if (array5 == null)
				{
					double num7 = double.PositiveInfinity;
					foreach (double[][] item4 in list)
					{
						double num8 = item4[1][0] - item4[0][0];
						double num9 = item4[1][1] - item4[0][1];
						double num10 = num8 * num8 + num9 * num9;
						if (num10 < 1E-06)
						{
							continue;
						}
						double num11 = ((array4[0] - item4[0][0]) * num8 + (array4[1] - item4[0][1]) * num9) / num10;
						if (num11 >= -0.05 && num11 <= 1.05)
						{
							double num12 = Math.Max(0.0, Math.Min(1.0, num11));
							double num13 = item4[0][0] + num12 * num8;
							double num14 = item4[0][1] + num12 * num9;
							double num15 = Math.Sqrt((array4[0] - num13) * (array4[0] - num13) + (array4[1] - num14) * (array4[1] - num14));
							if (num15 <= double_0 + 1E-09 && num15 < num7)
							{
								num7 = num15;
								array5 = new double[3] { num13, num14, lqjvt8FU53t };
							}
						}
					}
				}
				if (array5 == null)
				{
					array3[num4] = (double[])array4.Clone();
					continue;
				}
				array3[num4] = array5;
				if (Distance(array3[num4], array4) > 1E-06)
				{
					int_0++;
				}
			}
			List<double[]> list4 = new List<double[]>();
			for (int num16 = 0; num16 < array3.Length; num16++)
			{
				if (list4.Count == 0 || Distance(list4.Last(), array3[num16]) > 0.005)
				{
					list4.Add(array3[num16]);
				}
			}
			if (list4.Count > 1 && Distance(list4[0], list4.Last()) <= 0.005)
			{
				list4.RemoveAt(list4.Count - 1);
			}
			bool flag = true;
			while (flag && list4.Count >= 3)
			{
				flag = false;
				for (int num17 = 0; num17 < list4.Count; num17++)
				{
					int index = (num17 + list4.Count - 1) % list4.Count;
					int index2 = (num17 + 1) % list4.Count;
					double[] array6 = list4[index];
					double[] array7 = list4[num17];
					double[] array8 = list4[index2];
					double num18 = Math.Abs((array7[0] - array6[0]) * (array8[1] - array6[1]) - (array7[1] - array6[1]) * (array8[0] - array6[0]));
					double num19 = Distance(array6, array8);
					if (!(num19 <= 0.01) && num18 / num19 < 0.005)
					{
						list4.RemoveAt(num17);
						flag = true;
						break;
					}
				}
			}
			if (list4.Count >= 3)
			{
				double[][] array9 = list4.ToArray();
				if (!(Math.Abs(double_2) <= 0.0001))
				{
					try
					{
						array9 = U8Jjlrx4agG(array9, double_2);
					}
					catch
					{
					}
				}
				if (!FHPjlBdic3k(array9) || !(JP1jlvhTLMH(array9) * JP1jlvhTLMH(object_1) > 0.0))
				{
					throw new InvalidOperationException("Invalid or self-intersecting boundary");
				}
				return array9;
			}
			throw new InvalidOperationException("Polygon collapsed into line or point");
		}
		throw new InvalidOperationException("Sloped slab needs separate alignment");
	}

	internal static double[][] Bq5jlwnFi8G(object object_1, IEnumerable<double[][]> ienumerable_0, IEnumerable<double[]> ienumerable_1, double double_0, double double_1, double double_2, out int int_0)
	{
		return ecxjlhyEA34(object_1, ienumerable_0, ienumerable_1, double_0, double_1, double_2, out int_0);
	}

	private static bool sDsjlQlQJKX(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, out double double_8, out double double_9)
	{
		double num = 0.0;
		double_9 = 0.0;
		double_8 = num;
		double num2 = double_2 - double_0;
		double num3 = double_3 - double_1;
		double num4 = double_6 - double_4;
		double num5 = double_7 - double_5;
		double num6 = num2 * num5 - num3 * num4;
		double num7 = Math.Sqrt((num2 * num2 + num3 * num3) * (num4 * num4 + num5 * num5));
		if (!(num7 >= 1E-12) || !(Math.Abs(num6) > 1E-10 * num7))
		{
			return false;
		}
		double num8 = ((double_4 - double_0) * num5 - (double_5 - double_1) * num4) / num6;
		double_8 = double_0 + num8 * num2;
		double_9 = double_1 + num8 * num3;
		return true;
	}

	private static double GSdjl67yGkJ(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		double num = double_4 - double_2;
		double num2 = double_5 - double_3;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-12)
		{
			double num4 = Math.Max(0.0, Math.Min(1.0, ((double_0 - double_2) * num + (double_1 - double_3) * num2) / num3));
			double num5 = double_2 + num4 * num;
			double num6 = double_3 + num4 * num2;
			return Math.Sqrt((double_0 - num5) * (double_0 - num5) + (double_1 - num6) * (double_1 - num6));
		}
		return Math.Sqrt((double_0 - double_2) * (double_0 - double_2) + (double_1 - double_3) * (double_1 - double_3));
	}

	private static double[][] U8Jjlrx4agG(object object_1, double double_0)
	{
		int num = ((Array)object_1).Length;
		double num2 = ((JP1jlvhTLMH(object_1) < 0.0) ? (-1.0) : 1.0);
		double[][] array = new double[num][];
		double[][] array2 = new double[num][];
		for (int i = 0; i < num; i++)
		{
			double[] array3 = (double[])((object[])object_1)[i];
			double[] array4 = (double[])((object[])object_1)[(i + 1) % num];
			double num3 = array4[0] - array3[0];
			double num4 = array4[1] - array3[1];
			double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
			if (num5 >= 1E-06)
			{
				double num6 = (0.0 - num4) / num5 * num2 * double_0;
				double num7 = num3 / num5 * num2 * double_0;
				array[i] = new double[3]
				{
					array3[0] + num6,
					array3[1] + num7,
					array3[2]
				};
				array2[i] = new double[3]
				{
					array4[0] + num6,
					array4[1] + num7,
					array4[2]
				};
			}
		}
		double[][] array5 = new double[num][];
		for (int j = 0; j < num; j++)
		{
			int num8 = (j + num - 1) % num;
			if (sDsjlQlQJKX(array[num8][0], array[num8][1], array2[num8][0], array2[num8][1], array[j][0], array[j][1], array2[j][0], array2[j][1], out var double_1, out var double_2))
			{
				array5[j] = new double[3]
				{
					double_1,
					double_2,
					((double[])((object[])object_1)[j])[2]
				};
			}
			else
			{
				array5[j] = new double[3]
				{
					(array2[num8][0] + array[j][0]) / 2.0,
					(array2[num8][1] + array[j][1]) / 2.0,
					((double[])((object[])object_1)[j])[2]
				};
			}
		}
		return array5;
	}

	internal static bool L9RwKV6XTsZ9ChU8ntVm()
	{
		return HZn7Ry6XcgLgNd72X9Oj == null;
	}
}
