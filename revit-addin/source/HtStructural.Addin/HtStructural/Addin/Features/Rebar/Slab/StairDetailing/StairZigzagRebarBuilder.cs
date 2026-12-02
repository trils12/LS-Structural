using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

internal static class StairZigzagRebarBuilder
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public Transform dkORomY2GMe;

		public Func<Curve, Curve> W6VRojauZBB;

		internal static _003C_003Ec__DisplayClass0_0 nFSkbk2QQKF7yIWAnpqY;

		internal List<Curve> ERRRoMaet8U(IEnumerable<Curve> local)
		{
			return local.Select((Curve c) => c.CreateTransformed(dkORomY2GMe)).ToList();
		}

		internal Curve arkRo93rorQ(Curve c)
		{
			return c.CreateTransformed(dkORomY2GMe);
		}

		internal static bool Ns7dVV2Q6D1ZZvBSWf0I()
		{
			return nFSkbk2QQKF7yIWAnpqY == null;
		}
	}

	internal static object MdBxAQQiHn7eG4ejrloB;

	public static List<StairZigzagRebarSet> q02iYMGXfdI(StairInfo stairInfo_0, StairFamilyContext stairFamilyContext_0, double double_0, double double_1, double double_2, double double_3, Func<int, int, IList<Curve>> func_0 = null, int int_0 = 0, double double_4 = 0.0)
	{
		_003C_003Ec__DisplayClass0_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass0_0();
		List<StairZigzagRebarSet> list = new List<StairZigzagRebarSet>();
		StairLayout stairLayout2 = stairFamilyContext_0?.Layout;
		object obj;
		if (stairFamilyContext_0 != null)
		{
			obj = stairFamilyContext_0.ToProject;
			if (obj != null)
			{
				goto IL_002c;
			}
		}
		else
		{
			obj = null;
		}
		obj = Transform.Identity;
		goto IL_002c;
		IL_002c:
		CS_0024_003C_003E8__locals6.dkORomY2GMe = (Transform)obj;
		double num = stairLayout2?.ActualRiserMm ?? 160.0;
		double num2 = stairLayout2?.TreadMm ?? 300.0;
		double num3 = ((stairLayout2 != null && !(stairLayout2.ZigzagThicknessMm <= 0.0)) ? stairLayout2.ZigzagThicknessMm : 100.0);
		double num4 = ((stairLayout2 != null && !(stairLayout2.StairWidthMm <= 0.0)) ? stairLayout2.StairWidthMm : stairInfo_0.Width);
		double num5 = ((stairInfo_0.MainBarSpacing <= 0.0) ? 150.0 : stairInfo_0.MainBarSpacing);
		double num6 = ((stairInfo_0.DistBarSpacing <= 0.0) ? 150.0 : stairInfo_0.DistBarSpacing);
		double num7 = ((stairInfo_0.AnchorLength <= 0.0) ? 250.0 : stairInfo_0.AnchorLength);
		double num8 = num / 304.8;
		double num9 = num2 / 304.8;
		double num10 = num3 / 304.8;
		double num11 = num4 / 304.8;
		double num12 = double_0 / 304.8;
		double num13 = double_1 / 304.8;
		double spacing = num5 / 304.8;
		double spacing2 = num6 / 304.8;
		double val = num7 / 304.8;
		List<StairFamilyBuilder.hRrNpwheo5JIujDZ56OR> list2 = peuiYNVcq4q(stairLayout2, stairFamilyContext_0?.Plan, num, num8, num9, num11);
		int luNRoNCeiEo;
		for (luNRoNCeiEo = 0; luNRoNCeiEo < list2.Count; luNRoNCeiEo++)
		{
			StairFamilyBuilder.hRrNpwheo5JIujDZ56OR frame = list2[luNRoNCeiEo];
			XYZ origin = frame.Origin;
			XYZ xYZ = frame.Direction.Normalize();
			XYZ xYZ2 = ((frame.WidthVector != null && !(frame.WidthVector.GetLength() <= 0.1)) ? frame.WidthVector.Normalize() : xYZ.CrossProduct(XYZ.BasisZ).Normalize());
			double num14 = ((frame.WidthInternal <= 0.01) ? num11 : frame.WidthInternal);
			double span = Math.Max(0.1, num14 - 2.0 * num12);
			double num15 = ((double)frame.FirstInterval * num - (stairLayout2?.TreadFinishMm ?? 0.0)) / 304.8;
			int stepCount = frame.StepCount;
			XYZ normal = CS_0024_003C_003E8__locals6.dkORomY2GMe.OfVector(xYZ2).Normalize();
			XYZ normal2 = CS_0024_003C_003E8__locals6.dkORomY2GMe.OfVector(xYZ).Normalize();
			bool flag = luNRoNCeiEo == list2.Count - 1;
			IList<Curve> ilist_ = null;
			try
			{
				ilist_ = func_0?.Invoke(luNRoNCeiEo, frame.FirstInterval);
			}
			catch
			{
			}
			double num16 = (double)stepCount * num9;
			if (flag)
			{
				double num17 = XXfiYx2ghKI(ilist_, CS_0024_003C_003E8__locals6.dkORomY2GMe, origin, xYZ);
				if (num17 > num16 + 0.03)
				{
					num16 = num17;
				}
			}
			for (int i = 0; i < stepCount; i++)
			{
				bool flag2 = flag && i == stepCount - 1;
				double num18 = (double)i * num9 + num13;
				double num19 = ((!flag2) ? ((double)(i + 1) * num9 + num10 - num13) : (num16 - num13));
				double num20 = num15 + (double)(i + 1) * num8 - num10 + num13;
				double num21 = num15 + (double)(i + 1) * num8 - num13;
				if (!(num19 - num18 <= 0.05) && num21 - num20 > 0.05)
				{
					XYZ xYZ3 = origin + xYZ2 * num12;
					XYZ xYZ4 = xYZ3 + xYZ * num18 + XYZ.BasisZ * num21;
					XYZ xYZ5 = xYZ3 + xYZ * num19 + XYZ.BasisZ * num21;
					XYZ xYZ6 = xYZ3 + xYZ * num19 + XYZ.BasisZ * num20;
					XYZ xYZ7 = xYZ3 + xYZ * num18 + XYZ.BasisZ * num20;
					list.Add(NDiRoxLScyl(ZigzagSetKind.TreadStirrup, i, new List<Curve>
					{
						Line.CreateBound(xYZ4, xYZ5),
						Line.CreateBound(xYZ5, xYZ6),
						Line.CreateBound(xYZ6, xYZ7),
						Line.CreateBound(xYZ7, xYZ4)
					}, normal, spacing, span, distType: false, $"HT_Zigzag_TreadStirrup_F{luNRoNCeiEo + 1}_S{i + 1}"));
				}
				double num22 = (double)i * num9 + num13;
				double num23 = (double)i * num9 + num10 - num13;
				double num24 = num15 + (double)i * num8 - num10 + num13;
				double num25 = num15 + (double)(i + 1) * num8 - num13;
				if (!(num23 - num22 <= 0.05) && num25 - num24 > 0.05)
				{
					XYZ xYZ8 = origin + xYZ2 * num12;
					XYZ xYZ9 = xYZ8 + xYZ * num22 + XYZ.BasisZ * num24;
					XYZ xYZ10 = xYZ8 + xYZ * num22 + XYZ.BasisZ * num25;
					XYZ xYZ11 = xYZ8 + xYZ * num23 + XYZ.BasisZ * num25;
					XYZ xYZ12 = xYZ8 + xYZ * num23 + XYZ.BasisZ * num24;
					list.Add(NDiRoxLScyl(ZigzagSetKind.RiserStirrup, i, new List<Curve>
					{
						Line.CreateBound(xYZ9, xYZ10),
						Line.CreateBound(xYZ10, xYZ11),
						Line.CreateBound(xYZ11, xYZ12),
						Line.CreateBound(xYZ12, xYZ9)
					}, normal, spacing, span, distType: false, $"HT_Zigzag_RiserStirrup_F{luNRoNCeiEo + 1}_S{i + 1}"));
				}
				double num26 = num13 + double_2 + double_3 / 2.0;
				double[,] array = new double[8, 2]
				{
					{
						(double)i * num9 + num26,
						num15 + (double)(i + 1) * num8 - num26
					},
					{
						(double)i * num9 + num10 - num26,
						num15 + (double)(i + 1) * num8 - num26
					},
					{
						(double)i * num9 + num26,
						num15 + (double)(i + 1) * num8 - num10 + num26
					},
					{
						(double)i * num9 + num10 - num26,
						num15 + (double)(i + 1) * num8 - num10 + num26
					},
					{
						(double)(i + 1) * num9 + num26,
						num15 + (double)(i + 1) * num8 - num26
					},
					{
						(double)(i + 1) * num9 + num10 - num26,
						num15 + (double)(i + 1) * num8 - num26
					},
					{
						(double)(i + 1) * num9 + num26,
						num15 + (double)(i + 1) * num8 - num10 + num26
					},
					{
						(double)(i + 1) * num9 + num10 - num26,
						num15 + (double)(i + 1) * num8 - num10 + num26
					}
				};
				XYZ xYZ13 = origin + xYZ2 * num12;
				XYZ xYZ14 = origin + xYZ2 * (num14 - num12);
				for (int j = 0; j < 8; j++)
				{
					if (!flag2 || j < 4)
					{
						XYZ xYZ15 = xYZ13 + xYZ * array[j, 0] + XYZ.BasisZ * array[j, 1];
						XYZ xYZ16 = xYZ14 + xYZ * array[j, 0] + XYZ.BasisZ * array[j, 1];
						if (xYZ15.DistanceTo(xYZ16) > 0.1)
						{
							list.Add(NDiRoxLScyl(ZigzagSetKind.CornerBar, i, new List<Curve> { Line.CreateBound(xYZ15, xYZ16) }, normal2, 0.0, 0.0, distType: true, $"HT_Zigzag_CornerBar_F{luNRoNCeiEo + 1}_S{i + 1}_C{j + 1}"));
						}
					}
				}
				if (int_0 <= 0 || !(double_4 > 1E-06))
				{
					continue;
				}
				double num27 = num13 + double_2 + double_4 / 2.0;
				double num28 = (double)i * num9 + num10 - num26;
				double num29 = ((!flag2) ? ((double)(i + 1) * num9 + num26) : (num16 - num27));
				double num30 = num15 + (double)(i + 1) * num8 - num27;
				double num31 = num15 + (double)(i + 1) * num8 - num10 + num27;
				if (!(num29 - num28 > 0.05) || !(num30 - num31 > 0.01))
				{
					continue;
				}
				for (int k = 1; k <= int_0; k++)
				{
					double num32 = num28 + (num29 - num28) * (double)k / (double)(int_0 + 1);
					(double, string)[] array2 = new (double, string)[2]
					{
						(num30, "T"),
						(num31, "B")
					};
					for (int l = 0; l < array2.Length; l++)
					{
						(double, string) tuple = array2[l];
						double item = tuple.Item1;
						string item2 = tuple.Item2;
						XYZ xYZ17 = xYZ13 + xYZ * num32 + XYZ.BasisZ * item;
						XYZ xYZ18 = xYZ14 + xYZ * num32 + XYZ.BasisZ * item;
						if (xYZ17.DistanceTo(xYZ18) > 0.1)
						{
							StairZigzagRebarSet stairZigzagRebarSet = NDiRoxLScyl(ZigzagSetKind.TreadBar, i, new List<Curve> { Line.CreateBound(xYZ17, xYZ18) }, normal2, 0.0, 0.0, distType: true, $"HT_Zigzag_TreadBar_F{luNRoNCeiEo + 1}_S{i + 1}_{item2}{k}");
							stairZigzagRebarSet.DiameterFt = double_4;
							list.Add(stairZigzagRebarSet);
						}
					}
				}
			}
			if (flag)
			{
				continue;
			}
			double num33 = ((stairLayout2 != null && !(stairLayout2.WaistThicknessMm <= 0.0)) ? stairLayout2.WaistThicknessMm : ((stairLayout2 != null && !(stairLayout2.ZigzagThicknessMm <= 0.0)) ? stairLayout2.ZigzagThicknessMm : 100.0)) / 304.8;
			double num34 = num15 + (double)(stepCount + 1) * num8 - num13;
			double num35 = num15 + (double)(stepCount + 1) * num8 - num33 + num13;
			if (UAciYm8TKDk(ilist_, CS_0024_003C_003E8__locals6.dkORomY2GMe, origin, xYZ, (double)stepCount * num9 + num10 + 0.03, out var double_5, out var double_6))
			{
				num34 = double_5 - num13;
				num35 = double_6 + num13;
				if (double_5 - double_6 > 0.05)
				{
					num33 = double_5 - double_6;
				}
			}
			bool flag3 = luNRoNCeiEo == list2.Count - 1;
			double num36 = (stairLayout2?.LandingDepthMm ?? 1200.0) / 304.8;
			double num37 = ((!flag3) ? num36 : Math.Min(val, 1.3123359580052494));
			if (num37 <= 0.3)
			{
				continue;
			}
			double num38 = num15 + (double)stepCount * num8;
			double num39 = (double)stepCount * num9 + num13;
			double num40 = (double)stepCount * num9 + num10 - num13;
			double num41 = num38 - num10 + num13;
			double num42 = num34;
			if (!(num40 - num39 <= 0.05) && num42 - num41 > 0.05)
			{
				XYZ xYZ19 = origin + xYZ2 * num12;
				XYZ xYZ20 = xYZ19 + xYZ * num39 + XYZ.BasisZ * num41;
				XYZ xYZ21 = xYZ19 + xYZ * num39 + XYZ.BasisZ * num42;
				XYZ xYZ22 = xYZ19 + xYZ * num40 + XYZ.BasisZ * num42;
				XYZ xYZ23 = xYZ19 + xYZ * num40 + XYZ.BasisZ * num41;
				list.Add(NDiRoxLScyl(ZigzagSetKind.RiserStirrup, stepCount, new List<Curve>
				{
					Line.CreateBound(xYZ20, xYZ21),
					Line.CreateBound(xYZ21, xYZ22),
					Line.CreateBound(xYZ22, xYZ23),
					Line.CreateBound(xYZ23, xYZ20)
				}, normal, spacing, span, distType: false, $"HT_Zigzag_RiserStirrup_F{luNRoNCeiEo + 1}_S{stepCount + 1}"));
			}
			double num43 = 0.0;
			double num44 = ((!flag3 && list2.Count > 1) ? (2.0 * num14 + (stairLayout2?.FlightGapMm ?? 100.0) / 304.8) : num14);
			double num45 = (double)stepCount * num9 + num37;
			if (!flag3 && DPyiYjQ78m0(stairFamilyContext_0?.Plan, frame, num, origin, xYZ, xYZ2, out var double_7, out var double_8, out var double_9))
			{
				num43 = double_7;
				num44 = double_8;
				if (double_9 > (double)stepCount * num9 + 0.3)
				{
					num45 = double_9;
				}
			}
			double span2 = Math.Max(0.1, num44 - num43 - 2.0 * num12);
			double num46 = (double)stepCount * num9 + num13;
			aWliY9Q1nro(stairLayout2, origin, xYZ, xYZ2, (double)stepCount * num9, num45, num43, num44, num34 + num13, out var double_10, out var double_11, out var double_12, out var double_13);
			double num47 = ((double_10 <= 0.0) ? num45 : (num45 + double_10)) - num13;
			double num48 = Math.Max(0.0, Math.Min(val, num33 - 2.0 * num13));
			double num49 = ((double_10 <= 0.0) ? num48 : Math.Max(num48, Math.Min(val, double_11 - 2.0 * num13)));
			XYZ xYZ24 = origin + xYZ2 * (num43 + num12);
			XYZ endpoint = xYZ24 + xYZ * num46 + XYZ.BasisZ * num34;
			XYZ xYZ25 = xYZ24 + xYZ * num47 + XYZ.BasisZ * num34;
			XYZ endpoint2 = xYZ25 - XYZ.BasisZ * num49;
			List<Curve> list3 = new List<Curve> { Line.CreateBound(endpoint, xYZ25) };
			if (!(num49 <= 0.05))
			{
				list3.Add(Line.CreateBound(xYZ25, endpoint2));
			}
			list.Add(NDiRoxLScyl(ZigzagSetKind.LandingTop, stepCount, list3, normal, spacing, span2, distType: false, (!flag3) ? $"HT_Zigzag_LandingTop_F{luNRoNCeiEo + 1}" : $"HT_Zigzag_TopSupport_Top_F{luNRoNCeiEo + 1}"));
			XYZ endpoint3 = xYZ24 + xYZ * num46 + XYZ.BasisZ * num35;
			XYZ xYZ26 = xYZ24 + xYZ * num47 + XYZ.BasisZ * num35;
			XYZ endpoint4 = xYZ26 + XYZ.BasisZ * num48;
			List<Curve> list4 = new List<Curve> { Line.CreateBound(endpoint3, xYZ26) };
			if (!(num48 <= 0.05))
			{
				list4.Add(Line.CreateBound(xYZ26, endpoint4));
			}
			list.Add(NDiRoxLScyl(ZigzagSetKind.LandingBot, stepCount, list4, normal, spacing, span2, distType: false, (!flag3) ? $"HT_Zigzag_LandingBot_F{luNRoNCeiEo + 1}" : $"HT_Zigzag_TopSupport_Bot_F{luNRoNCeiEo + 1}"));
			double span3 = Math.Max(0.5, num45 - (double)stepCount * num9 - 2.0 * num13);
			XYZ xYZ27 = origin + xYZ * ((double)stepCount * num9 + num13);
			double num50 = num43 - double_12 + num12;
			double num51 = num44 + double_13 - num12;
			XYZ endpoint5 = xYZ27 + xYZ2 * num50 + XYZ.BasisZ * (num34 - double_2);
			XYZ endpoint6 = xYZ27 + xYZ2 * num51 + XYZ.BasisZ * (num34 - double_2);
			list.Add(NDiRoxLScyl(ZigzagSetKind.LandingDistTop, stepCount, new List<Curve> { Line.CreateBound(endpoint5, endpoint6) }, normal2, spacing2, span3, distType: true, $"HT_Zigzag_LandingDist_Top_F{luNRoNCeiEo + 1}"));
			XYZ endpoint7 = xYZ27 + xYZ2 * num50 + XYZ.BasisZ * (num35 + double_2);
			XYZ endpoint8 = xYZ27 + xYZ2 * num51 + XYZ.BasisZ * (num35 + double_2);
			list.Add(NDiRoxLScyl(ZigzagSetKind.LandingDistBot, stepCount, new List<Curve> { Line.CreateBound(endpoint7, endpoint8) }, normal2, spacing2, span3, distType: true, $"HT_Zigzag_LandingDist_Bot_F{luNRoNCeiEo + 1}"));
			StairZigzagRebarSet NDiRoxLScyl(ZigzagSetKind kind, int step, List<Curve> local, XYZ normal3, double spacingFt, double spanFt, bool distType, string comment)
			{
				return new StairZigzagRebarSet
				{
					Kind = kind,
					FrameIndex = luNRoNCeiEo,
					FirstInterval = frame.FirstInterval,
					Step = step,
					Curves = CS_0024_003C_003E8__locals6.ERRRoMaet8U(local),
					Normal = normal3,
					SpacingFt = spacingFt,
					SpanFt = spanFt,
					UsesDistType = distType,
					Comment = comment
				};
			}
		}
		return list;
	}

	private static void aWliY9Q1nro(StairLayout stairLayout_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1, double double_2, double double_3, double double_4, out double double_5, out double double_6, out double double_7, out double double_8)
	{
		double num = 0.0;
		double_8 = 0.0;
		double num2 = num;
		num = 0.0;
		double_7 = num2;
		double num3 = num;
		num = 0.0;
		double_6 = num3;
		double_5 = num;
		if (stairLayout_0?.LandingBeams == null)
		{
			return;
		}
		double num4 = (double_0 + double_1) / 2.0;
		double num5 = (double_2 + double_3) / 2.0;
		XYZ xYZ = xyz_0 + xyz_1 * num4 + xyz_2 * num5;
		foreach (StairLandingBeam landingBeam in stairLayout_0.LandingBeams)
		{
			try
			{
				if (landingBeam == null || landingBeam.Start == null || landingBeam.End == null || !(landingBeam.WidthMm > 1.0))
				{
					continue;
				}
				double num6 = Math.Sqrt(Math.Pow(landingBeam.End.X - landingBeam.Start.X, 2.0) + Math.Pow(landingBeam.End.Y - landingBeam.Start.Y, 2.0));
				if (!(num6 >= 10.0))
				{
					continue;
				}
				XYZ xYZ2 = new XYZ(landingBeam.Start.X / 304.8, landingBeam.Start.Y / 304.8, 0.0) - new XYZ(xyz_0.X, xyz_0.Y, 0.0);
				XYZ xYZ3 = new XYZ(landingBeam.End.X / 304.8, landingBeam.End.Y / 304.8, 0.0) - new XYZ(xyz_0.X, xyz_0.Y, 0.0);
				double num7 = xYZ2.DotProduct(xyz_1);
				double num8 = xYZ2.DotProduct(xyz_2);
				double num9 = xYZ3.DotProduct(xyz_1);
				double num10 = xYZ3.DotProduct(xyz_2);
				double num11 = (landingBeam.End.X - landingBeam.Start.X) / num6;
				double num12 = (landingBeam.End.Y - landingBeam.Start.Y) / num6;
				double val = (xYZ.X * 304.8 - landingBeam.Start.X) * num11 + (xYZ.Y * 304.8 - landingBeam.Start.Y) * num12;
				val = Math.Max(0.0, Math.Min(num6, val));
				if (!(Math.Abs(((landingBeam.TopProfile == null || landingBeam.TopProfile.Count <= 0) ? landingBeam.StructureTopMm : StairLandingBeam.EvaluateProfile(landingBeam.BuildTopPolyline(), val)) / 304.8 - double_4) <= 0.5))
				{
					continue;
				}
				double num13 = landingBeam.WidthMm / 304.8;
				double num14 = Math.Max(landingBeam.HeightMm, 0.0) / 304.8;
				if (Math.Abs(num7 - num9) >= 0.1)
				{
					if (!(Math.Abs(num8 - num10) < 0.1) || !(Math.Max(num7, num9) >= double_0 + 0.1) || Math.Min(num7, num9) > double_1 - 0.1)
					{
						continue;
					}
					if (Math.Abs(num8 - double_3) > 0.35)
					{
						if (!(Math.Abs(num8 - double_2) > 0.35))
						{
							double_7 = Math.Max(double_7, num13);
						}
					}
					else
					{
						double_8 = Math.Max(double_8, num13);
					}
					continue;
				}
				if (!(Math.Abs(num7 - double_1) > 0.35) && !(Math.Max(num8, num10) < double_2 + 0.1) && !(Math.Min(num8, num10) > double_3 - 0.1) && num13 > double_5)
				{
					double_5 = num13;
					double_6 = num14;
				}
			}
			catch
			{
			}
		}
	}

	private static double XXfiYx2ghKI(IList<Curve> ilist_0, Transform transform_0, XYZ xyz_0, XYZ xyz_1)
	{
		double num = double.MinValue;
		if (ilist_0 != null)
		{
			Transform inverse = transform_0.Inverse;
			{
				foreach (Curve item in ilist_0)
				{
					for (int i = 0; i < 2; i++)
					{
						num = Math.Max(num, (inverse.OfPoint(item.GetEndPoint(i)) - xyz_0).DotProduct(xyz_1));
					}
				}
				return num;
			}
		}
		return num;
	}

	private static bool UAciYm8TKDk(IList<Curve> ilist_0, Transform transform_0, XYZ xyz_0, XYZ xyz_1, double double_0, out double double_1, out double double_2)
	{
		double num = 0.0;
		double_2 = 0.0;
		double_1 = num;
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return false;
		}
		Transform inverse = transform_0.Inverse;
		bool flag = false;
		foreach (Curve item in ilist_0)
		{
			XYZ xYZ = inverse.OfPoint(item.GetEndPoint(0));
			XYZ xYZ2 = inverse.OfPoint(item.GetEndPoint(1));
			if (Math.Abs(xYZ.Z - xYZ2.Z) > 0.003)
			{
				continue;
			}
			double num2 = (xYZ - xyz_0).DotProduct(xyz_1);
			double num3 = (xYZ2 - xyz_0).DotProduct(xyz_1);
			if (!(Math.Max(num2, num3) < double_0) && !(Math.Abs(num3 - num2) < 0.1))
			{
				if (!flag)
				{
					double_1 = (double_2 = xYZ.Z);
					flag = true;
				}
				double_1 = Math.Max(double_1, xYZ.Z);
				double_2 = Math.Min(double_2, xYZ.Z);
			}
		}
		if (!flag)
		{
			return false;
		}
		return double_1 - double_2 > 0.05;
	}

	private static bool DPyiYjQ78m0(StairImportedPlan stairImportedPlan_0, StairFamilyBuilder.hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR_0, double double_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, out double double_1, out double double_2, out double double_3)
	{
		double num = 0.0;
		double_3 = 0.0;
		double num2 = num;
		num = 0.0;
		double_2 = num2;
		double_1 = num;
		if (stairImportedPlan_0 != null)
		{
			int num3 = hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount;
			if (num3 < 0 || num3 >= stairImportedPlan_0.IntervalCount || !stairImportedPlan_0.IsFlatInterval(num3))
			{
				return false;
			}
			double flatIntervalStructureTopMm = stairImportedPlan_0.GetFlatIntervalStructureTopMm(num3, double_0);
			int i;
			for (i = num3; i + 1 < stairImportedPlan_0.IntervalCount && stairImportedPlan_0.IsFlatInterval(i + 1) && !(Math.Abs(stairImportedPlan_0.GetFlatIntervalStructureTopMm(i + 1, double_0) - flatIntervalStructureTopMm) > 2.0); i++)
			{
			}
			double num4 = xyz_0.X * 304.8;
			double num5 = xyz_0.Y * 304.8;
			bool flag = false;
			for (int j = num3; j <= i; j++)
			{
				IReadOnlyList<StairPlanPoint> intervalPolygon = stairImportedPlan_0.GetIntervalPolygon(j);
				if (intervalPolygon == null)
				{
					continue;
				}
				foreach (StairPlanPoint item in intervalPolygon)
				{
					double num6 = item.X - num4;
					double num7 = item.Y - num5;
					double num8 = (num6 * xyz_2.X + num7 * xyz_2.Y) / 304.8;
					double num9 = (num6 * xyz_1.X + num7 * xyz_1.Y) / 304.8;
					if (!flag)
					{
						double_1 = (double_2 = num8);
						double_3 = num9;
						flag = true;
					}
					double_1 = Math.Min(double_1, num8);
					double_2 = Math.Max(double_2, num8);
					double_3 = Math.Max(double_3, num9);
				}
			}
			if (!flag)
			{
				return false;
			}
			return double_2 - double_1 > 0.3;
		}
		return false;
	}

	private static List<StairFamilyBuilder.hRrNpwheo5JIujDZ56OR> peuiYNVcq4q(StairLayout stairLayout_0, StairImportedPlan stairImportedPlan_0, double double_0, double double_1, double double_2, double double_3)
	{
		List<StairFamilyBuilder.hRrNpwheo5JIujDZ56OR> list = null;
		if (stairImportedPlan_0 != null)
		{
			list = StairFlightProfileFacade.hlTcFFqXJiF(stairImportedPlan_0, double_0, stairLayout_0?.TreadFinishMm ?? 0.0, out var _, out var _, out var _);
		}
		if (list == null || list.Count <= 0)
		{
			list = new List<StairFamilyBuilder.hRrNpwheo5JIujDZ56OR>();
			int num = stairLayout_0?.TotalRisers ?? 21;
			int num2 = ((stairLayout_0 != null && stairLayout_0.CustomRisersFlight1 > 0) ? stairLayout_0.CustomRisersFlight1 : (num / 2));
			int num3 = num - num2;
			StairFamilyBuilder.hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR = new StairFamilyBuilder.hRrNpwheo5JIujDZ56OR
			{
				FirstInterval = 0,
				Origin = XYZ.Zero,
				Direction = XYZ.BasisX,
				WidthVector = XYZ.BasisY,
				WidthInternal = double_3
			};
			for (int i = 0; i <= num2; i++)
			{
				hRrNpwheo5JIujDZ56OR.Stations.Add((double)i * double_2);
				hRrNpwheo5JIujDZ56OR.WalkingTops.Add((double)i * double_1);
				hRrNpwheo5JIujDZ56OR.IsLanding.Add(item: false);
			}
			list.Add(hRrNpwheo5JIujDZ56OR);
			if (num3 > 0)
			{
				double num4 = (stairLayout_0?.FlightGapMm ?? 100.0) / 304.8;
				double num5 = (stairLayout_0?.LandingDepthMm ?? 1200.0) / 304.8;
				XYZ origin = new XYZ((double)Math.Max(1, num2 - 1) * double_2 + num5, 0.0 - (num4 + double_3), (double)num2 * double_1);
				StairFamilyBuilder.hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR2 = new StairFamilyBuilder.hRrNpwheo5JIujDZ56OR
				{
					FirstInterval = num2,
					Origin = origin,
					Direction = -XYZ.BasisX,
					WidthVector = -XYZ.BasisY,
					WidthInternal = double_3
				};
				for (int j = 0; j <= num3; j++)
				{
					hRrNpwheo5JIujDZ56OR2.Stations.Add((double)j * double_2);
					hRrNpwheo5JIujDZ56OR2.WalkingTops.Add((double)(num2 + j) * double_1);
					hRrNpwheo5JIujDZ56OR2.IsLanding.Add(item: false);
				}
				list.Add(hRrNpwheo5JIujDZ56OR2);
			}
			return list;
		}
		return list;
	}

	internal static bool C7y4PTQiUD90vPlmgZpj()
	{
		return MdBxAQQiHn7eG4ejrloB == null;
	}
}
