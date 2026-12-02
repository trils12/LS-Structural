using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public class InteractionSurfaceSolver
{
	private InteractionSurface uo1NLkNyDy5;

	private double T0cNLA7rNp4;

	private double bkWNLFcGPcm;

	private double[] SVeNLYTPxSy;

	private List<double[][]> baFNLd8A5Qy;

	private List<(double, double, double, double, bool)> yHbNLpR9kWo;

	private readonly List<InteractionSurfaceTriangle> zNVNLtKIAu5;

	internal static object CHs20f6qxUxK06g7iFIj;

	public InteractionSurfaceSolver(InteractionSurface interactionSurface_1)
	{
		uo1NLkNyDy5 = interactionSurface_1;
		(double, double) tuple = interactionSurface_1.ie6NLm9oqKM();
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		T0cNLA7rNp4 = item;
		bkWNLFcGPcm = item2;
		SVeNLYTPxSy = new double[3] { item, item2, item2 };
		List<InteractionSurfaceTriangle> list = (zNVNLtKIAu5 = interactionSurface_1.enkNLNsy3RU());
		baFNLd8A5Qy = new List<double[][]>();
		yHbNLpR9kWo = new List<(double, double, double, double, bool)>();
		for (int i = 0; i < list.Count; i++)
		{
			InteractionSurfaceTriangle interactionSurfaceTriangle2 = list[i];
			double[][] points = interactionSurfaceTriangle2.Points;
			double[] array = new double[3]
			{
				points[0][0] / SVeNLYTPxSy[0],
				points[0][1] / SVeNLYTPxSy[1],
				points[0][2] / SVeNLYTPxSy[2]
			};
			double[] array2 = new double[3]
			{
				points[1][0] / SVeNLYTPxSy[0],
				points[1][1] / SVeNLYTPxSy[1],
				points[1][2] / SVeNLYTPxSy[2]
			};
			double[] array3 = new double[3]
			{
				points[2][0] / SVeNLYTPxSy[0],
				points[2][1] / SVeNLYTPxSy[1],
				points[2][2] / SVeNLYTPxSy[2]
			};
			if (!(Math.Abs(array[0] * (array2[1] * array3[2] - array2[2] * array3[1]) - array2[0] * (array[1] * array3[2] - array[2] * array3[1]) + array3[0] * (array[1] * array2[2] - array[2] * array2[1])) <= 1E-12))
			{
				baFNLd8A5Qy.Add(new double[3][] { array, array2, array3 });
				int betaIndex = interactionSurfaceTriangle2.BetaIndex;
				int phiIndex = interactionSurfaceTriangle2.PhiIndex;
				double num = interactionSurface_1.Beta[betaIndex];
				double num2 = interactionSurface_1.Beta[(betaIndex + 1) % interactionSurface_1.Beta.Length];
				if (!(num2 >= num))
				{
					num2 += Math.PI * 2.0;
				}
				yHbNLpR9kWo.Add((num, num2, interactionSurface_1.Phi[phiIndex], interactionSurface_1.Phi[phiIndex + 1], interactionSurfaceTriangle2.First));
			}
		}
		if (baFNLd8A5Qy.Count == 0)
		{
			throw new Exception("Lưới tam giác rỗng - mặt tương tác không hợp lệ");
		}
		if (!JZuNLgYr4Gj())
		{
			throw new Exception("Gốc toạ độ (N=0, Mx=0, My=0) không nằm trong mặt tương tác nên tỉ số D/C theo giao tia không có nghĩa: tia có thể chọc thủng phía xa của mặt và trả về hệ số khuếch đại lớn hơn thực tế. Kiểm tra lại tiết diện và cốt thép đã khai báo.");
		}
	}

	public bool JZuNLgYr4Gj()
	{
		double[][] array = new double[6][]
		{
			new double[3] { 1.0, 0.0, 0.0 },
			new double[3] { 0.0, 1.0, 0.0 },
			new double[3] { 0.0, 0.0, 1.0 },
			new double[3] { -1.0, 0.0, 0.0 },
			new double[3] { 0.0, -1.0, 0.0 },
			new double[3] { 0.0, 0.0, -1.0 }
		};
		foreach (double[] double_ in array)
		{
			double item = l43NLaE7LqX(double_).Item1;
			if (double.IsInfinity(item) || double.IsNaN(item))
			{
				return false;
			}
		}
		return true;
	}

	private (double, int, int, double, double, double) l43NLaE7LqX(double[] double_3)
	{
		double num = Math.Sqrt(double_3[0] * double_3[0] + double_3[1] * double_3[1] + double_3[2] * double_3[2]);
		if (num != 0.0)
		{
			double[] array = new double[3]
			{
				double_3[0] / num,
				double_3[1] / num,
				double_3[2] / num
			};
			double num2 = double.PositiveInfinity;
			int num3 = 0;
			int item = -1;
			double item2 = 0.0;
			double item3 = 0.0;
			double item4 = 0.0;
			for (int i = 0; i < baFNLd8A5Qy.Count; i++)
			{
				double[][] array2 = baFNLd8A5Qy[i];
				double[] array3 = array2[0];
				double[] array4 = array2[1];
				double[] array5 = array2[2];
				double num4 = array3[0] * (array4[1] * array5[2] - array4[2] * array5[1]) - array4[0] * (array3[1] * array5[2] - array3[2] * array5[1]) + array5[0] * (array3[1] * array4[2] - array3[2] * array4[1]);
				if (!(Math.Abs(num4) >= 1E-300))
				{
					continue;
				}
				double num5 = (array[0] * (array4[1] * array5[2] - array4[2] * array5[1]) - array4[0] * (array[1] * array5[2] - array[2] * array5[1]) + array5[0] * (array[1] * array4[2] - array[2] * array4[1])) / num4;
				double num6 = (array3[0] * (array[1] * array5[2] - array[2] * array5[1]) - array[0] * (array3[1] * array5[2] - array3[2] * array5[1]) + array5[0] * (array3[1] * array[2] - array3[2] * array[1])) / num4;
				double num7 = (array3[0] * (array4[1] * array[2] - array4[2] * array[1]) - array4[0] * (array3[1] * array[2] - array3[2] * array[1]) + array[0] * (array3[1] * array4[2] - array3[2] * array4[1])) / num4;
				double num8 = num5 + num6 + num7;
				if (Math.Abs(num8) < 1E-300)
				{
					continue;
				}
				double num9 = 1.0 / num8;
				if (num9 <= 0.0)
				{
					continue;
				}
				double num10 = num5 / num8;
				double num11 = num6 / num8;
				double num12 = num7 / num8;
				double num13 = -1E-09;
				if (num10 >= num13 && num11 >= num13 && num12 >= num13)
				{
					num3++;
					if (num9 < num2)
					{
						num2 = num9;
						item = i;
						item2 = num10;
						item3 = num11;
						item4 = num12;
					}
				}
			}
			if (num3 != 0)
			{
				return (num2 / num, num3, item, item2, item3, item4);
			}
			return (double.PositiveInfinity, 0, -1, 0.0, 0.0, 0.0);
		}
		return (double.PositiveInfinity, 0, -1, 0.0, 0.0, 0.0);
	}

	public InteractionCheckResult G8fNLKLIKJ1(double[] double_3)
	{
		if (double_3.Length == 3)
		{
			if (Math.Abs(double_3[0]) >= 1E-12 || !(Math.Abs(double_3[1]) < 1E-12) || !(Math.Abs(double_3[2]) < 1E-12))
			{
				double[] double_4 = new double[3]
				{
					double_3[0] / SVeNLYTPxSy[0],
					double_3[1] / SVeNLYTPxSy[1],
					double_3[2] / SVeNLYTPxSy[2]
				};
				(double, int, int, double, double, double) tuple = l43NLaE7LqX(double_4);
				var (num, nHits, _, _, _, _) = tuple;
				InteractionCheckResult interactionCheckResult;
				if (double.IsInfinity(num) || double.IsNaN(num))
				{
					interactionCheckResult = new InteractionCheckResult();
					interactionCheckResult.DCR = double.PositiveInfinity;
					interactionCheckResult.T = 0.0;
					interactionCheckResult.Capacity = new double[3]
					{
						double.NaN,
						double.NaN,
						double.NaN
					};
					interactionCheckResult.Demand = double_3;
					interactionCheckResult.NHits = 0;
					interactionCheckResult.Beta = double.NaN;
					interactionCheckResult.Phi = double.NaN;
					return interactionCheckResult;
				}
				double[] capacity = new double[3]
				{
					num * double_3[0],
					num * double_3[1],
					num * double_3[2]
				};
				(double, double, double, double, bool) tuple3 = yHbNLpR9kWo[tuple.Item3];
				double beta;
				double phi;
				if (!tuple3.Item5)
				{
					beta = tuple.Item4 * tuple3.Item2 + tuple.Item5 * tuple3.Item2 + tuple.Item6 * tuple3.Item1;
					phi = tuple.Item4 * tuple3.Item3 + tuple.Item5 * tuple3.Item4 + tuple.Item6 * tuple3.Item4;
				}
				else
				{
					beta = tuple.Item4 * tuple3.Item1 + tuple.Item5 * tuple3.Item2 + tuple.Item6 * tuple3.Item1;
					phi = tuple.Item4 * tuple3.Item3 + tuple.Item5 * tuple3.Item3 + tuple.Item6 * tuple3.Item4;
				}
				double[] vertexBetas;
				double[] vertexPhis;
				if (!tuple3.Item5)
				{
					vertexBetas = new double[3] { tuple3.Item2, tuple3.Item2, tuple3.Item1 };
					vertexPhis = new double[3] { tuple3.Item3, tuple3.Item4, tuple3.Item4 };
				}
				else
				{
					vertexBetas = new double[3] { tuple3.Item1, tuple3.Item2, tuple3.Item1 };
					vertexPhis = new double[3] { tuple3.Item3, tuple3.Item3, tuple3.Item4 };
				}
				interactionCheckResult = new InteractionCheckResult();
				interactionCheckResult.DCR = 1.0 / num;
				interactionCheckResult.T = num;
				interactionCheckResult.Capacity = capacity;
				interactionCheckResult.Demand = double_3;
				interactionCheckResult.NHits = nHits;
				interactionCheckResult.Beta = beta;
				interactionCheckResult.Phi = phi;
				interactionCheckResult.VertexBetas = vertexBetas;
				interactionCheckResult.VertexPhis = vertexPhis;
				interactionCheckResult.BarycentricWeights = new double[3] { tuple.Item4, tuple.Item5, tuple.Item6 };
				return interactionCheckResult;
			}
			return new InteractionCheckResult
			{
				DCR = 0.0,
				T = double.PositiveInfinity,
				Capacity = new double[3],
				Demand = double_3,
				NHits = 0,
				Beta = 0.0,
				Phi = 0.0
			};
		}
		throw new ArgumentException("demand phải là bộ 3 giá trị (N, Mx, My)");
	}

	public InteractionCheckResult D2PNLE55ACw(double[] double_3)
	{
		if (double_3 != null && double_3.Length == 3)
		{
			InteractionCheckResult interactionCheckResult = new InteractionCheckResult();
			interactionCheckResult.DCR = double.PositiveInfinity;
			interactionCheckResult.Capacity = new double[3]
			{
				double.NaN,
				double.NaN,
				double.NaN
			};
			interactionCheckResult.Demand = (double[])double_3.Clone();
			interactionCheckResult.FixedAxialForce = true;
			interactionCheckResult.Note = "Không xác định được sức kháng tại NEd.";
			InteractionCheckResult interactionCheckResult2 = interactionCheckResult;
			foreach (double d in double_3)
			{
				if (double.IsNaN(d) || double.IsInfinity(d))
				{
					interactionCheckResult2.Note = "Nội lực không hữu hạn / mất ổn định.";
					return interactionCheckResult2;
				}
			}
			if (!(G8fNLKLIKJ1(new double[3]
			{
				double_3[0],
				0.0,
				0.0
			}).DCR > 1.00000001))
			{
				double num = Math.Sqrt(double_3[1] * double_3[1] + double_3[2] * double_3[2]);
				if (num >= bkWNLFcGPcm * 1E-12)
				{
					double num2 = double_3[1] / num;
					double num3 = double_3[2] / num;
					double num4 = double.PositiveInfinity;
					InteractionCheckResult interactionCheckResult3 = null;
					int num5 = 0;
					foreach (InteractionSurfaceTriangle item in zNVNLtKIAu5)
					{
						double[][] points = item.Points;
						double[] array = new double[3]
						{
							points[0][0] / T0cNLA7rNp4,
							points[0][1] / bkWNLFcGPcm,
							points[0][2] / bkWNLFcGPcm
						};
						double[] array2 = new double[3]
						{
							(points[1][0] - points[0][0]) / T0cNLA7rNp4,
							(points[1][1] - points[0][1]) / bkWNLFcGPcm,
							(points[1][2] - points[0][2]) / bkWNLFcGPcm
						};
						double[] array3 = new double[3]
						{
							(points[2][0] - points[0][0]) / T0cNLA7rNp4,
							(points[2][1] - points[0][1]) / bkWNLFcGPcm,
							(points[2][2] - points[0][2]) / bkWNLFcGPcm
						};
						double[] a = new double[3] { 0.0, num2, num3 };
						double[] b = Cross(a, array3);
						double num6 = Dot(array2, b);
						if (Math.Abs(num6) < 1E-14)
						{
							continue;
						}
						double[] a2 = new double[3]
						{
							double_3[0] / T0cNLA7rNp4 - array[0],
							0.0 - array[1],
							0.0 - array[2]
						};
						double num7 = Dot(a2, b) / num6;
						double[] b2 = Cross(a2, array2);
						double num8 = Dot(a, b2) / num6;
						double num9 = Dot(array3, b2) / num6;
						if (num7 < -1E-08 || num8 < -1E-08 || num7 + num8 > 1.00000001 || num9 <= 1E-12)
						{
							continue;
						}
						num5++;
						if (!(num9 >= num4))
						{
							num4 = num9;
							int betaIndex = item.BetaIndex;
							int phiIndex = item.PhiIndex;
							double num10 = uo1NLkNyDy5.Beta[betaIndex];
							double num11 = uo1NLkNyDy5.Beta[(betaIndex + 1) % uo1NLkNyDy5.Beta.Length];
							if (!(num11 >= num10))
							{
								num11 += Math.PI * 2.0;
							}
							double num12 = uo1NLkNyDy5.Phi[phiIndex];
							double num13 = uo1NLkNyDy5.Phi[phiIndex + 1];
							double[] array4 = ((!item.First) ? new double[3] { num11, num11, num10 } : new double[3] { num10, num11, num10 });
							double[] array5 = (item.First ? new double[3] { num12, num12, num13 } : new double[3] { num12, num13, num13 });
							double num14 = num9 * bkWNLFcGPcm;
							interactionCheckResult = new InteractionCheckResult();
							interactionCheckResult.DCR = num / num14;
							interactionCheckResult.T = num14 / num;
							interactionCheckResult.Demand = (double[])double_3.Clone();
							interactionCheckResult.Capacity = new double[3]
							{
								double_3[0],
								num14 * num2,
								num14 * num3
							};
							interactionCheckResult.FixedAxialForce = true;
							interactionCheckResult.VertexBetas = array4;
							interactionCheckResult.VertexPhis = array5;
							interactionCheckResult.BarycentricWeights = new double[3]
							{
								1.0 - num7 - num8,
								num7,
								num8
							};
							interactionCheckResult.Beta = (1.0 - num7 - num8) * array4[0] + num7 * array4[1] + num8 * array4[2];
							interactionCheckResult.Phi = (1.0 - num7 - num8) * array5[0] + num7 * array5[1] + num8 * array5[2];
							interactionCheckResult.Note = "UR = MEd/MRd tại N = NEd.";
							interactionCheckResult3 = interactionCheckResult;
						}
					}
					if (interactionCheckResult3 == null)
					{
						return interactionCheckResult2;
					}
					interactionCheckResult3.NHits = num5;
					return interactionCheckResult3;
				}
				return new InteractionCheckResult
				{
					DCR = 0.0,
					T = double.PositiveInfinity,
					Capacity = (double[])double_3.Clone(),
					Demand = (double[])double_3.Clone(),
					FixedAxialForce = true,
					Note = "MEd = 0; kiểm miền lực dọc và cân bằng biến dạng riêng."
				};
			}
			interactionCheckResult2.Note = "NEd ngoài miền nén/kéo đúng tâm; lát cắt không chứa gốc mô men.";
			return interactionCheckResult2;
		}
		throw new ArgumentException("Nội lực phải gồm N, Mx, My.");
	}

	private static double Dot(object a, object b)
	{
		return ((double[])a)[0] * ((double[])b)[0] + ((double[])a)[1] * ((double[])b)[1] + ((double[])a)[2] * ((double[])b)[2];
	}

	private static double[] Cross(object a, object b)
	{
		return new double[3]
		{
			((double[])a)[1] * ((double[])b)[2] - ((double[])a)[2] * ((double[])b)[1],
			((double[])a)[2] * ((double[])b)[0] - ((double[])a)[0] * ((double[])b)[2],
			((double[])a)[0] * ((double[])b)[1] - ((double[])a)[1] * ((double[])b)[0]
		};
	}

	public List<double[][]> TujNL4y9WXk(double double_3)
	{
		List<double[][]> list = new List<double[][]>();
		foreach (InteractionSurfaceTriangle item in zNVNLtKIAu5)
		{
			List<double[]> list2 = new List<double[]>();
			for (int i = 0; i < 3; i++)
			{
				double[] array = item.Points[i];
				double[] array2 = item.Points[(i + 1) % 3];
				double num = array[0] - double_3;
				double num2 = array2[0] - double_3;
				if (!(Math.Abs(num) >= T0cNLA7rNp4 * 1E-10))
				{
					list2.Add(new double[2]
					{
						array[1],
						array[2]
					});
				}
				if (!(num * num2 >= 0.0))
				{
					double num3 = num / (num - num2);
					list2.Add(new double[2]
					{
						array[1] + num3 * (array2[1] - array[1]),
						array[2] + num3 * (array2[2] - array[2])
					});
				}
			}
			if (list2.Count >= 2)
			{
				list.Add(new double[2][]
				{
					list2[0],
					list2[1]
				});
			}
		}
		return list;
	}

	public double[][] hUmNLo4VVhc(double double_3, int int_0 = 240)
	{
		double num = double_3 * Math.PI / 180.0;
		double num2 = Math.Cos(num);
		double num3 = Math.Sin(num);
		List<double[]> list = new List<double[]>();
		for (int i = 0; i < int_0; i++)
		{
			double num4 = Math.PI * 2.0 * (double)i / (double)int_0;
			double[] array = new double[3]
			{
				Math.Cos(num4),
				Math.Sin(num4) * num2,
				Math.Sin(num4) * num3
			};
			double item = l43NLaE7LqX(array).Item1;
			if (!double.IsInfinity(item) && !double.IsNaN(item))
			{
				double num5 = item * array[0] * SVeNLYTPxSy[0];
				double num6 = item * array[1] * SVeNLYTPxSy[1];
				double num7 = item * array[2] * SVeNLYTPxSy[2];
				double num8 = num6 * num2 + num7 * num3;
				list.Add(new double[2] { num8, num5 });
			}
		}
		return list.ToArray();
	}

	internal static bool NMbRHn6qmQhoaMy30BLs()
	{
		return CHs20f6qxUxK06g7iFIj == null;
	}
}
