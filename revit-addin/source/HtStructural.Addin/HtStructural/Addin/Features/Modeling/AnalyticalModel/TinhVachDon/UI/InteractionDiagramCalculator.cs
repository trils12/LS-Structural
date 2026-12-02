using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class InteractionDiagramCalculator
{
	private readonly MeshedSectionData dagNjeIyn6F;

	private readonly ConcreteGradeInfo sjGNjlN5xVu;

	private readonly SteelGradeInfo geCNjM5f40G;

	private static object miyOXD6aFAxI8A9kjSVx;

	public InteractionDiagramCalculator(MeshedSectionData meshedSectionData_1, ConcreteGradeInfo e0ZIJmNxrudvLlZGFiu2_1, SteelGradeInfo steelGradeInfo_1)
	{
		dagNjeIyn6F = meshedSectionData_1;
		sjGNjlN5xVu = e0ZIJmNxrudvLlZGFiu2_1;
		geCNjM5f40G = steelGradeInfo_1;
	}

	public List<InteractionPoint> krVNmpboH1O(int int_0 = 72, int int_1 = 30)
	{
		List<InteractionPoint> list = new List<InteractionPoint>(int_0 * int_1);
		double num = 360.0 / (double)int_0;
		for (int i = 0; i < int_0; i++)
		{
			double double_ = (double)i * num;
			List<InteractionPoint> collection = t2yNmtSRK92(double_, int_1);
			list.AddRange(collection);
		}
		return list;
	}

	public List<InteractionPoint> t2yNmtSRK92(double double_0, int int_0 = 30)
	{
		List<InteractionPoint> list = new List<InteractionPoint>(int_0 + 2);
		double num = double_0 * Math.PI / 180.0;
		double num2 = Math.Cos(num);
		double num3 = Math.Sin(num);
		double num4 = double.MinValue;
		double num5 = double.MaxValue;
		foreach (SectionTriangle triangle in dagNjeIyn6F.Triangles)
		{
			double num6 = triangle.P1.X * num2 + triangle.P1.Y * num3;
			double num7 = triangle.P2.X * num2 + triangle.P2.Y * num3;
			double num8 = triangle.P3.X * num2 + triangle.P3.Y * num3;
			if (!(num6 <= num4))
			{
				num4 = num6;
			}
			if (!(num7 <= num4))
			{
				num4 = num7;
			}
			if (!(num8 <= num4))
			{
				num4 = num8;
			}
			if (!(num6 >= num5))
			{
				num5 = num6;
			}
			if (!(num7 >= num5))
			{
				num5 = num7;
			}
			if (num8 < num5)
			{
				num5 = num8;
			}
		}
		double num9 = Math.Max(100.0, num4 - num5);
		double num10 = 0.0;
		foreach (SectionRebarPoint rebar in dagNjeIyn6F.Rebars)
		{
			num10 -= geCNjM5f40G.Rs * rebar.Area / 1000.0;
		}
		list.Add(new InteractionPoint
		{
			N = num10,
			Mx = 0.0,
			My = 0.0,
			ThetaDeg = double_0,
			NeutralAxisDepth = 0.0
		});
		for (int i = 1; i <= int_0; i++)
		{
			double double_1 = num9 * (double)i / (double)int_0;
			InteractionPoint item = BQiNmztpAnc(num2, num3, num4, double_1, double_0);
			list.Add(item);
		}
		double num11 = sjGNjlN5xVu.Rb * dagNjeIyn6F.TotalArea / 1000.0;
		double num12 = 0.0;
		foreach (SectionRebarPoint rebar2 in dagNjeIyn6F.Rebars)
		{
			num12 += geCNjM5f40G.Rsc * rebar2.Area / 1000.0;
		}
		list.Add(new InteractionPoint
		{
			N = num11 + num12,
			Mx = 0.0,
			My = 0.0,
			ThetaDeg = double_0,
			NeutralAxisDepth = num9
		});
		return list;
	}

	private InteractionPoint BQiNmztpAnc(double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		double double_5 = 0.0 - (double_2 - double_3);
		List<SectionTriangle> list = TriangleClipper.PPGNmJH5LXO(dagNjeIyn6F.Triangles, double_0, double_1, double_5);
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		foreach (SectionTriangle item in list)
		{
			double area = item.Area;
			SectionPoint2D centroid = item.Centroid;
			num += area;
			num2 += area * centroid.X;
			num3 += area * centroid.Y;
		}
		double num4 = sjGNjlN5xVu.Rb * num / 1000.0;
		double num5 = sjGNjlN5xVu.Rb * num2 / 1000000.0;
		double num6 = sjGNjlN5xVu.Rb * num3 / 1000000.0;
		double num7 = 0.0;
		double num8 = 0.0;
		double num9 = 0.0;
		double num10 = 0.0035;
		double es = geCNjM5f40G.Es;
		foreach (SectionRebarPoint rebar in dagNjeIyn6F.Rebars)
		{
			double num11 = double_0 * rebar.Coordinate.X + double_1 * rebar.Coordinate.Y;
			double num12 = double_2 - num11;
			double num13 = ((double_3 <= 0.0001) ? 1.0 : Math.Max(0.01, num12 / double_3));
			double num14 = es * num10 * (0.8 / num13 - 1.0);
			if (!(num14 <= geCNjM5f40G.Rsc))
			{
				num14 = geCNjM5f40G.Rsc;
			}
			if (!(num14 >= 0.0 - geCNjM5f40G.Rs))
			{
				num14 = 0.0 - geCNjM5f40G.Rs;
			}
			double num15 = num14 * rebar.Area / 1000.0;
			num7 += num15;
			num8 += num15 * rebar.Coordinate.X / 1000.0;
			num9 += num15 * rebar.Coordinate.Y / 1000.0;
		}
		return new InteractionPoint
		{
			N = num4 + num7,
			Mx = num5 + num8,
			My = num6 + num9,
			ThetaDeg = double_4,
			NeutralAxisDepth = double_3
		};
	}

	public List<InteractionPoint> bfRNjVvFixi(double double_0, int int_0 = 72)
	{
		List<InteractionPoint> list = new List<InteractionPoint>(int_0);
		double num = 360.0 / (double)int_0;
		for (int i = 0; i < int_0; i++)
		{
			double num2 = (double)i * num;
			List<InteractionPoint> list2 = t2yNmtSRK92(num2);
			double mx = 0.0;
			double my = 0.0;
			double neutralAxisDepth = 0.0;
			bool flag = false;
			for (int j = 0; j < list2.Count - 1; j++)
			{
				InteractionPoint interactionPoint2 = list2[j];
				InteractionPoint interactionPoint3 = list2[j + 1];
				double num3 = Math.Min(interactionPoint2.N, interactionPoint3.N);
				double num4 = Math.Max(interactionPoint2.N, interactionPoint3.N);
				if (!(double_0 < num3) && double_0 <= num4 && Math.Abs(interactionPoint3.N - interactionPoint2.N) > 0.0001)
				{
					double num5 = (double_0 - interactionPoint2.N) / (interactionPoint3.N - interactionPoint2.N);
					mx = interactionPoint2.Mx + num5 * (interactionPoint3.Mx - interactionPoint2.Mx);
					my = interactionPoint2.My + num5 * (interactionPoint3.My - interactionPoint2.My);
					neutralAxisDepth = interactionPoint2.NeutralAxisDepth + num5 * (interactionPoint3.NeutralAxisDepth - interactionPoint2.NeutralAxisDepth);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				InteractionPoint interactionPoint4 = list2[0];
				double num6 = Math.Abs(interactionPoint4.N - double_0);
				foreach (InteractionPoint item in list2)
				{
					double num7 = Math.Abs(item.N - double_0);
					if (num7 < num6)
					{
						num6 = num7;
						interactionPoint4 = item;
					}
				}
				mx = interactionPoint4.Mx;
				my = interactionPoint4.My;
				neutralAxisDepth = interactionPoint4.NeutralAxisDepth;
			}
			list.Add(new InteractionPoint
			{
				N = double_0,
				Mx = mx,
				My = my,
				ThetaDeg = num2,
				NeutralAxisDepth = neutralAxisDepth
			});
		}
		list.Sort((InteractionPoint a, InteractionPoint b) =>
		{
			double num8 = Math.Atan2(a.My, a.Mx);
			double value = Math.Atan2(b.My, b.Mx);
			return num8.CompareTo(value);
		});
		List<InteractionPoint> list3 = new List<InteractionPoint>(list.Count + 1);
		list3.AddRange(list);
		if (list.Count > 0)
		{
			list3.Add(new InteractionPoint
			{
				N = list[0].N,
				Mx = list[0].Mx,
				My = list[0].My,
				ThetaDeg = list[0].ThetaDeg,
				NeutralAxisDepth = list[0].NeutralAxisDepth
			});
		}
		return list3;
	}

	public void y23Njnmu3oZ(double double_0, double double_1, double double_2, out double double_3, out double double_4)
	{
		HmWNjsdSJF8(double_0, double_1, double_2, out double_3, out double_4, out var _, out var _, out var _);
	}

	public void HmWNjsdSJF8(double double_0, double double_1, double double_2, out double double_3, out double double_4, out bool bool_0, out int int_0, out double double_5)
	{
		double_3 = 0.0;
		double_4 = 0.35 * Math.Max(dagNjeIyn6F.BoundingWidth, dagNjeIyn6F.BoundingHeight);
		bool_0 = true;
		int_0 = 0;
		double_5 = 0.0;
		double num = Math.Atan2(double_2, double_1);
		List<InteractionPoint> list = bfRNjVvFixi(double_0, 36);
		if (list == null || list.Count == 0)
		{
			return;
		}
		double num2 = double.MaxValue;
		InteractionPoint interactionPoint2 = list[0];
		foreach (InteractionPoint item in list)
		{
			double num3 = Math.Abs(Math.Atan2(item.My, item.Mx) - num);
			if (!(num3 <= Math.PI))
			{
				num3 = Math.PI * 2.0 - num3;
			}
			if (num3 < num2)
			{
				num2 = num3;
				interactionPoint2 = item;
			}
		}
		double double_6 = interactionPoint2.ThetaDeg;
		double double_7 = interactionPoint2.NeutralAxisDepth;
		QN4NjHh5fBq(double_0, double_1, double_2, ref double_6, ref double_7, out bool_0, out int_0, out double_5);
		double_3 = double_6;
		double_4 = double_7;
	}

	public void QN4NjHh5fBq(double double_0, double double_1, double double_2, ref double double_3, ref double double_4, out bool bool_0, out int int_0, out double double_5, int int_1 = 2, int int_2 = 20, double double_6 = 0.05)
	{
		bool_0 = false;
		int_0 = 0;
		double_5 = 0.0;
		double num = Math.Atan2(double_2, double_1);
		double num2 = Math.Sqrt(double_1 * double_1 + double_2 * double_2);
		for (int i = 0; i < int_1; i++)
		{
			double num3 = double_3 * Math.PI / 180.0;
			double num4 = Math.Cos(num3);
			double num5 = Math.Sin(num3);
			double num6 = double.MinValue;
			double num7 = double.MaxValue;
			foreach (SectionTriangle triangle in dagNjeIyn6F.Triangles)
			{
				double num8 = triangle.P1.X * num4 + triangle.P1.Y * num5;
				double num9 = triangle.P2.X * num4 + triangle.P2.Y * num5;
				double num10 = triangle.P3.X * num4 + triangle.P3.Y * num5;
				if (!(num8 <= num6))
				{
					num6 = num8;
				}
				if (!(num9 <= num6))
				{
					num6 = num9;
				}
				if (!(num10 <= num6))
				{
					num6 = num10;
				}
				if (!(num8 >= num7))
				{
					num7 = num8;
				}
				if (!(num9 >= num7))
				{
					num7 = num9;
				}
				if (num10 < num7)
				{
					num7 = num10;
				}
			}
			double num11 = Math.Max(100.0, num6 - num7);
			double num12 = 0.0;
			double num13 = num11;
			double_4 = Math.Max(0.0, Math.Min(num11, double_4));
			for (int j = 0; j < int_2; j++)
			{
				int_0++;
				InteractionPoint interactionPoint2 = BQiNmztpAnc(num4, num5, num6, double_4, double_3);
				double num14 = (double_5 = interactionPoint2.N - double_0);
				if (!(Math.Abs(num14) > double_6) || !(num13 - num12 >= 0.05))
				{
					bool_0 = true;
					break;
				}
				if (!(num14 < 0.0))
				{
					if (!(double_4 >= num13))
					{
						num13 = double_4;
					}
				}
				else if (double_4 > num12)
				{
					num12 = double_4;
				}
				double num15 = Math.Max(0.5, 0.005 * num11);
				double num16 = Math.Min(num11, double_4 + num15);
				double num17 = (BQiNmztpAnc(num4, num5, num6, num16, double_3).N - interactionPoint2.N) / (num16 - double_4);
				bool flag = false;
				if (!(num17 <= 0.0001))
				{
					double num18 = (0.0 - num14) / num17;
					double[] array = new double[3] { 1.0, 0.5, 0.25 };
					foreach (double num19 in array)
					{
						double num20 = double_4 + num19 * num18;
						if (num20 > num12 && num20 < num13 && Math.Abs(BQiNmztpAnc(num4, num5, num6, num20, double_3).N - double_0) < Math.Abs(num14))
						{
							double_4 = num20;
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					double_4 = 0.5 * (num12 + num13);
				}
			}
			if (num2 > 0.01)
			{
				InteractionPoint interactionPoint3 = BQiNmztpAnc(num4, num5, num6, double_4, double_3);
				double num21 = Math.Atan2(interactionPoint3.My, interactionPoint3.Mx);
				double num22;
				for (num22 = num - num21; num22 > Math.PI; num22 -= Math.PI * 2.0)
				{
				}
				for (; num22 < -Math.PI; num22 += Math.PI * 2.0)
				{
				}
				if (Math.Abs(num22) > 0.02)
				{
					double_3 += num22 * 180.0 / Math.PI * 0.4;
					if (!(double_3 >= 0.0))
					{
						double_3 += 360.0;
					}
					if (!(double_3 < 360.0))
					{
						double_3 -= 360.0;
					}
					continue;
				}
				break;
			}
			break;
		}
	}

	public List<SectionTriangle> SkXNjURIKs9(double double_0, double double_1)
	{
		double num = double_0 * Math.PI / 180.0;
		double num2 = Math.Cos(num);
		double num3 = Math.Sin(num);
		double num4 = double.MinValue;
		foreach (SectionTriangle triangle in dagNjeIyn6F.Triangles)
		{
			double num5 = triangle.P1.X * num2 + triangle.P1.Y * num3;
			double num6 = triangle.P2.X * num2 + triangle.P2.Y * num3;
			double num7 = triangle.P3.X * num2 + triangle.P3.Y * num3;
			if (!(num5 <= num4))
			{
				num4 = num5;
			}
			if (!(num6 <= num4))
			{
				num4 = num6;
			}
			if (num7 > num4)
			{
				num4 = num7;
			}
		}
		double double_2 = 0.0 - (num4 - double_1);
		return TriangleClipper.PPGNmJH5LXO(dagNjeIyn6F.Triangles, num2, num3, double_2);
	}

	public InteractionSurfaceMesh hGgNjLFTDuX(int int_0 = 24, int int_1 = 20)
	{
		InteractionSurfaceMesh interactionSurfaceMesh2 = new InteractionSurfaceMesh();
		double num = 360.0 / (double)int_0;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = 0.0;
		for (int i = 0; i < int_0; i++)
		{
			double double_ = (double)i * num;
			List<InteractionPoint> list = t2yNmtSRK92(double_, int_1);
			interactionSurfaceMesh2.Meridians.Add(list);
			foreach (InteractionPoint item in list)
			{
				if (!(item.N <= num2))
				{
					num2 = item.N;
				}
				if (!(item.N >= num3))
				{
					num3 = item.N;
				}
				if (item.Mt > num4)
				{
					num4 = item.Mt;
				}
			}
		}
		interactionSurfaceMesh2.MaxN = num2;
		interactionSurfaceMesh2.MinN = num3;
		interactionSurfaceMesh2.MaxM = num4;
		int num5 = 10;
		double num6 = num2 - num3;
		for (int j = 1; j < num5; j++)
		{
			double double_2 = num3 + (double)j / (double)num5 * num6;
			List<InteractionPoint> list2 = bfRNjVvFixi(double_2, int_0);
			if (list2 != null && list2.Count > 0)
			{
				interactionSurfaceMesh2.Rings.Add(list2);
			}
		}
		return interactionSurfaceMesh2;
	}

	public (List<InteractionPoint>, List<InteractionPoint>, List<InteractionPoint>) ofCNjCiFdiA(double double_0, int int_0 = 30)
	{
		List<InteractionPoint> list = t2yNmtSRK92(double_0, int_0);
		double num = (double_0 + 180.0) % 360.0;
		List<InteractionPoint> list2 = t2yNmtSRK92(num, int_0);
		List<InteractionPoint> list3 = new List<InteractionPoint>(list2.Count);
		foreach (InteractionPoint item in list2)
		{
			list3.Add(new InteractionPoint
			{
				N = item.N,
				Mx = 0.0 - item.Mx,
				My = 0.0 - item.My,
				ThetaDeg = num,
				NeutralAxisDepth = item.NeutralAxisDepth
			});
		}
		List<InteractionPoint> list4 = new List<InteractionPoint>(list.Count + list3.Count);
		list4.AddRange(list);
		for (int num2 = list3.Count - 1; num2 >= 0; num2--)
		{
			list4.Add(list3[num2]);
		}
		return (list, list3, list4);
	}

	public SectionStrainAnalysisResult XQgNji2SALg(double double_0, double double_1, double double_2)
	{
		HmWNjsdSJF8(double_0, double_1, double_2, out var double_3, out var double_4, out var bool_, out var int_, out var double_5);
		SectionStrainAnalysisResult sectionStrainAnalysisResult2 = new SectionStrainAnalysisResult
		{
			ThetaDeg = double_3,
			DepthC = double_4,
			EpsBu = 0.0035,
			EpsSu = 0.025,
			IsEquilibriumConverged = bool_,
			EquilibriumIterations = int_,
			EquilibriumForceResidual = Math.Round(double_5, 3)
		};
		double num = double_3 * Math.PI / 180.0;
		double num2 = Math.Cos(num);
		double num3 = Math.Sin(num);
		double num4 = double.MinValue;
		foreach (SectionTriangle triangle in dagNjeIyn6F.Triangles)
		{
			double num5 = triangle.P1.X * num2 + triangle.P1.Y * num3;
			double num6 = triangle.P2.X * num2 + triangle.P2.Y * num3;
			double num7 = triangle.P3.X * num2 + triangle.P3.Y * num3;
			if (!(num5 <= num4))
			{
				num4 = num5;
			}
			if (!(num6 <= num4))
			{
				num4 = num6;
			}
			if (num7 > num4)
			{
				num4 = num7;
			}
		}
		double num8 = Math.Max(1.0, double_4);
		double num9 = 0.0035;
		double num10 = 0.0;
		double num11 = 0.0;
		double num12 = 0.0;
		foreach (SectionTriangle triangle2 in dagNjeIyn6F.Triangles)
		{
			SectionPoint2D centroid = triangle2.Centroid;
			double num13 = centroid.X * num2 + centroid.Y * num3;
			double num14 = num4 - num13;
			double num15 = num9 * (1.0 - num14 / num8);
			if (!(num15 <= num10))
			{
				num10 = num15;
			}
			if (!(num15 >= num11))
			{
				num11 = num15;
			}
			double num16 = 0.0;
			if (!(num15 <= 0.0))
			{
				double num17 = Math.Min(1.0, num15 / 0.002);
				num16 = sjGNjlN5xVu.Rb * (1.0 - Math.Pow(1.0 - num17, 2.0));
				num16 = Math.Min(sjGNjlN5xVu.Rb, Math.Max(0.0, num16));
				if (num16 > num12)
				{
					num12 = num16;
				}
			}
			sectionStrainAnalysisResult2.ConcreteCells.Add((triangle2, num15, num16));
		}
		sectionStrainAnalysisResult2.MaxConcreteStrain = num10;
		sectionStrainAnalysisResult2.MinConcreteStrain = num11;
		sectionStrainAnalysisResult2.MaxConcreteStress = num12;
		double num18 = 0.0;
		double num19 = 0.0;
		double num20 = 0.0;
		foreach (SectionRebarPoint rebar in dagNjeIyn6F.Rebars)
		{
			double num21 = rebar.Coordinate.X * num2 + rebar.Coordinate.Y * num3;
			double num22 = num4 - num21;
			double num23 = num9 * (1.0 - num22 / num8);
			if (!(Math.Abs(num23) <= num20))
			{
				num20 = Math.Abs(num23);
			}
			double num24 = geCNjM5f40G.Es * num23;
			if (!(num24 <= geCNjM5f40G.Rsc))
			{
				num24 = geCNjM5f40G.Rsc;
			}
			if (!(num24 >= 0.0 - geCNjM5f40G.Rs))
			{
				num24 = 0.0 - geCNjM5f40G.Rs;
			}
			if (num24 > 0.0 && num24 > num19)
			{
				num19 = num24;
			}
			if (num24 < 0.0 && Math.Abs(num24) > num18)
			{
				num18 = Math.Abs(num24);
			}
			sectionStrainAnalysisResult2.SteelPoints.Add((rebar.Coordinate, rebar.Diameter, num23, num24, rebar.Group));
		}
		sectionStrainAnalysisResult2.MaxSteelTensionStress = num18;
		sectionStrainAnalysisResult2.MaxSteelCompressionStress = num19;
		sectionStrainAnalysisResult2.MaxSteelStrain = num20;
		sectionStrainAnalysisResult2.IsStrainPassed = !(num10 > sectionStrainAnalysisResult2.EpsBu * 1.05) && num20 <= sectionStrainAnalysisResult2.EpsSu;
		return sectionStrainAnalysisResult2;
	}

	internal static bool fis8mq6aYwIFKYC70L0d()
	{
		return miyOXD6aFAxI8A9kjSVx == null;
	}
}
