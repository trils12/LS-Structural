using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Drawing;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public static class ConnectionDrawingAnnotator
{
	private class sWMdP6hN8vMw2qanfWLd
	{
		public string yKuhN5LKmCM = string.Empty;

		public V3 P;

		public V3 D;

		private static object i98vmry0cnm2alJlHPUs;

		internal static bool qGkxgDy0TvVKgMsMlgd7()
		{
			return i98vmry0cnm2alJlHPUs == null;
		}
	}

	internal static object ul7IqnrMvHd64ClWlYq8;

	public static ProjectedDrawingView jfwTc0lu9vc(ConnectionModel connectionModel_0, IList<PartSolid> ilist_0, IList<BoltGripInfo> ilist_1, DrawingViewDef drawingViewDef_0, DrawingSheetSettings drawingSheetSettings_0, int int_0)
	{
		ProjectedDrawingView projectedDrawingView2 = new ProjectedDrawingView
		{
			Def = drawingViewDef_0,
			ViewIndex = int_0
		};
		ViewProjectionFrame XFChc9c4P7M = drawingViewDef_0.GetFrame();
		double num = Math.Max(1, drawingViewDef_0.Scale);
		bool flag = drawingViewDef_0.Kind != DrawingViewKind.Iso && drawingViewDef_0.Kind != DrawingViewKind.Custom;
		bool flag2;
		double num2 = ((!(flag2 = drawingViewDef_0.IsSection && drawingViewDef_0.CanSection)) ? double.MinValue : (drawingViewDef_0.SectionPos * V3.Dot(XFChc9c4P7M.HbqTD2L5dl6, drawingViewDef_0.SectionAxis())));
		Dictionary<string, MemberPart> dictionary = new Dictionary<string, MemberPart>();
		foreach (MemberPart member in connectionModel_0.Members)
		{
			dictionary[member.Id] = member;
		}
		bool flag3 = false;
		V3 a = new V3(double.MaxValue, double.MaxValue, double.MaxValue);
		V3 b = new V3(double.MinValue, double.MinValue, double.MinValue);
		foreach (PartSolid item in ilist_0)
		{
			if (item.Kind != PartKind.Member)
			{
				item.viQTJIvH7Jj(out var v3_, out var v3_2);
				a = new V3(Math.Min(a.X, v3_.X), Math.Min(a.Y, v3_.Y), Math.Min(a.Z, v3_.Z));
				b = new V3(Math.Max(b.X, v3_2.X), Math.Max(b.Y, v3_2.Y), Math.Max(b.Z, v3_2.Z));
				flag3 = true;
			}
		}
		List<PartSolid> list = new List<PartSolid>();
		List<sWMdP6hN8vMw2qanfWLd> list2 = new List<sWMdP6hN8vMw2qanfWLd>();
		Dictionary<string, double[]> dictionary2 = new Dictionary<string, double[]>();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (BoltGroup bolt in connectionModel_0.Bolts)
		{
			if (drawingSheetSettings_0.SimpleBolts && flag)
			{
				double num3 = Math.Abs(V3.Dot(bolt.EffectiveAxis3D(), XFChc9c4P7M.HbqTD2L5dl6));
				if (!(num3 <= 0.85) || num3 < 0.45)
				{
					hashSet.Add(bolt.Id);
				}
			}
		}
		foreach (PartSolid item2 in ilist_0)
		{
			if (item2.Kind == PartKind.Weld || (item2.Kind == PartKind.Bolt && hashSet.Contains(item2.PartId)))
			{
				continue;
			}
			PartSolid partSolid = item2;
			if (item2.Kind == PartKind.Member && dictionary.TryGetValue(item2.PartId, out var value))
			{
				V3 v = (value.End - value.Start).Normalize();
				double num4 = V3.Dot(value.Start, v);
				double num5 = V3.Dot(value.End, v);
				double num6 = num4;
				double num7 = num5;
				if (drawingSheetSettings_0.TrimMembers & flag3)
				{
					double num8 = double.MaxValue;
					double num9 = double.MinValue;
					foreach (V3 item3 in Corners(a, b))
					{
						double val = V3.Dot(item3, v);
						num8 = Math.Min(num8, val);
						num9 = Math.Max(num9, val);
					}
					double num10 = Math.Max(num4, num8 - drawingSheetSettings_0.TrimMargin);
					double num11 = Math.Min(num5, num9 + drawingSheetSettings_0.TrimMargin);
					if (num11 - num10 > 1.0)
					{
						if (!(num10 <= num4 + 1.0))
						{
							PartSolid partSolid2 = SolidPlaneCutter.zEyTD8wlV04(partSolid, v, num10, new List<List<V3>>());
							if (partSolid2 != null)
							{
								partSolid = partSolid2;
								num6 = num10;
								list2.Add(new sWMdP6hN8vMw2qanfWLd
								{
									yKuhN5LKmCM = value.Id,
									P = value.Start + v * (num10 - num4),
									D = v
								});
							}
						}
						if (num11 < num5 - 1.0)
						{
							PartSolid partSolid3 = SolidPlaneCutter.zEyTD8wlV04(partSolid, -v, 0.0 - num11, new List<List<V3>>());
							if (partSolid3 != null)
							{
								partSolid = partSolid3;
								num7 = num11;
								list2.Add(new sWMdP6hN8vMw2qanfWLd
								{
									yKuhN5LKmCM = value.Id,
									P = value.Start + v * (num11 - num4),
									D = v
								});
							}
						}
					}
				}
				dictionary2[value.Id] = new double[2]
				{
					num6 - num4,
					num7 - num4
				};
			}
			list.Add(partSolid);
		}
		List<List<List<V3>>> list3 = new List<List<List<V3>>>();
		bool flag4 = flag2 && drawingViewDef_0.SectionDepth > 1.0;
		double num12 = num2 + drawingViewDef_0.SectionDepth;
		if (flag2)
		{
			List<PartSolid> list4 = new List<PartSolid>();
			foreach (PartSolid item4 in list)
			{
				List<List<V3>> list5 = new List<List<V3>>();
				PartSolid partSolid4 = SolidPlaneCutter.zEyTD8wlV04(item4, XFChc9c4P7M.HbqTD2L5dl6, num2, list5);
				if (partSolid4 == null)
				{
					continue;
				}
				if (flag4)
				{
					List<List<V3>> list_ = new List<List<V3>>();
					partSolid4 = SolidPlaneCutter.zEyTD8wlV04(partSolid4, -XFChc9c4P7M.HbqTD2L5dl6, 0.0 - num12, list_);
					if (partSolid4 == null)
					{
						continue;
					}
				}
				list4.Add(partSolid4);
				if (list5.Count > 0)
				{
					list3.Add(list5);
				}
			}
			list = list4;
		}
		Func<PartKind, bool> hiddenFor = null;
		if (drawingViewDef_0.ShowHidden)
		{
			hiddenFor = (PartKind k) => k == PartKind.Member || k == PartKind.Plate;
		}
		projectedDrawingView2.Segments.AddRange(SolidEdgeProjector.NIOTDqZc1Xj(list, XFChc9c4P7M, hiddenFor));
		double num13 = num;
		foreach (sWMdP6hN8vMw2qanfWLd item5 in list2)
		{
			V2 v2 = XFChc9c4P7M.Project(item5.D);
			if (!(v2.Length >= 0.98))
			{
				continue;
			}
			V2 v3 = v2 * (1.0 / v2.Length);
			V2 v4 = new V2(0.0 - v3.Y, v3.X);
			V2 v5 = XFChc9c4P7M.Project(item5.P);
			double num14 = double.MaxValue;
			double num15 = double.MinValue;
			for (int num16 = projectedDrawingView2.Segments.Count - 1; num16 >= 0; num16--)
			{
				DrawingSegment drawingSegment = projectedDrawingView2.Segments[num16];
				if (!(drawingSegment.gcTTDyMJ6cp != item5.yKuhN5LKmCM) && !(Math.Abs(V2.Dot(drawingSegment.A - v5, v3)) > 0.05) && !(Math.Abs(V2.Dot(drawingSegment.B - v5, v3)) > 0.05))
				{
					double val2 = V2.Dot(drawingSegment.A - v5, v4);
					double val3 = V2.Dot(drawingSegment.B - v5, v4);
					num14 = Math.Min(num14, Math.Min(val2, val3));
					num15 = Math.Max(num15, Math.Max(val2, val3));
					projectedDrawingView2.Segments.RemoveAt(num16);
				}
			}
			if (!(num14 > num15))
			{
				projectedDrawingView2.BreakLines.Add(bfITcyJBAUT(v5, v3, v4, num14, num15, 2.0 * num13, 2.5 * num13));
			}
		}
		if (drawingSheetSettings_0.CenterLines)
		{
			foreach (MemberPart member2 in connectionModel_0.Members)
			{
				if (!dictionary2.TryGetValue(member2.Id, out var value2))
				{
					continue;
				}
				V3 v6 = (member2.End - member2.Start).Normalize();
				V3 p = member2.Start + v6 * value2[0];
				V3 p2 = member2.Start + v6 * value2[1];
				if ((!flag2 || !(Math.Max(XFChc9c4P7M.Depth(p), XFChc9c4P7M.Depth(p2)) < num2)) && (!flag4 || !(Math.Min(XFChc9c4P7M.Depth(p), XFChc9c4P7M.Depth(p2)) > num12)))
				{
					V2 v7 = XFChc9c4P7M.Project(p);
					V2 v8 = XFChc9c4P7M.Project(p2);
					if ((v8 - v7).Length <= 1.0)
					{
						double num17 = 0.6 * Math.Max(member2.H, member2.B) + 3.0 * num13;
						projectedDrawingView2.CenterLines.Add(new V2[2]
						{
							v7 - new V2(num17, 0.0),
							v7 + new V2(num17, 0.0)
						});
						projectedDrawingView2.CenterLines.Add(new V2[2]
						{
							v7 - new V2(0.0, num17),
							v7 + new V2(0.0, num17)
						});
					}
					else
					{
						V2 v9 = (v8 - v7) * (1.0 / (v8 - v7).Length);
						double num18 = 3.0 * num13;
						projectedDrawingView2.CenterLines.Add(new V2[2]
						{
							v7 - v9 * num18,
							v8 + v9 * num18
						});
					}
				}
			}
		}
		foreach (BoltGroup bolt2 in connectionModel_0.Bolts)
		{
			if (!hashSet.Contains(bolt2.Id))
			{
				continue;
			}
			bool flag5 = !bolt2.IsAnchorOrRamset && bolt2.CustomAxis3D.HasValue && bolt2.CustomCenters3D != null && bolt2.CustomCenters3D.Count == bolt2.Points.Count;
			V3 DyghcmEHoT5 = bolt2.EffectiveAxis3D();
			double num19 = Math.Abs(V3.Dot(DyghcmEHoT5, XFChc9c4P7M.HbqTD2L5dl6));
			double num20 = Math.Max(bolt2.Diameter, 4.0);
			SolidPrimitiveBuilder.Iy5TDxU5dOF(num20, out var double_, out var double_2, out var double_3);
			double num21 = 0.3 * num20 + 3.0;
			bool flag6 = bolt2.HeadSide != ThicknessSide.Positive;
			for (int num22 = 0; num22 < bolt2.Points.Count; num22++)
			{
				BoltGripInfo boltGripInfo2 = null;
				foreach (BoltGripInfo item6 in ilist_1)
				{
					if (item6.GroupId == bolt2.Id && item6.Index == num22)
					{
						boltGripInfo2 = item6;
						break;
					}
				}
				V3 v10;
				double num23;
				double num24;
				if (!flag5)
				{
					v10 = PartPlaneHelper.CspTPVf2uGx(bolt2.Plane, bolt2.Points[num22], 0.0);
					num23 = boltGripInfo2?.GripStart ?? (bolt2.Depth - 10.0);
					num24 = boltGripInfo2?.GripEnd ?? (bolt2.Depth + 10.0);
				}
				else
				{
					v10 = bolt2.CustomCenters3D[num22];
					double num25 = ((boltGripInfo2 == null) ? 40.0 : Math.Max(12.0, boltGripInfo2.GripEnd - boltGripInfo2.GripStart));
					num23 = -0.5 * num25;
					num24 = 0.5 * num25;
				}
				double num26;
				double t;
				double t2;
				double t3;
				double num27;
				if (!flag6)
				{
					num26 = num24 + double_2;
					t = num24;
					t2 = num23;
					t3 = num23 - double_3;
					num27 = num23 - double_3 - num21;
				}
				else
				{
					num26 = num23 - double_2;
					t = num23;
					t2 = num24;
					t3 = num24 + double_3;
					num27 = num24 + double_3 + num21;
				}
				if ((flag2 && Math.Max(XFChc9c4P7M.Depth(v10 + DyghcmEHoT5 * num26), XFChc9c4P7M.Depth(v10 + DyghcmEHoT5 * num27)) < num2) || (flag4 && Math.Min(XFChc9c4P7M.Depth(v10 + DyghcmEHoT5 * num26), XFChc9c4P7M.Depth(v10 + DyghcmEHoT5 * num27)) > num12))
				{
					continue;
				}
				V3 OC0hccJBQ9e;
				V3 V3OhcNxx8M4;
				V3 x7Chcj7upJg;
				if (num19 <= 0.85)
				{
					if (!bolt2.IsRamsetBolt)
					{
						if (!bolt2.IsAnchorBolt)
						{
							V2 v11 = XFChc9c4P7M.Project(v10 + DyghcmEHoT5 * num26);
							V2 v12 = XFChc9c4P7M.Project(v10 + DyghcmEHoT5 * num27);
							V2 v13 = (v12 - v11) * (1.0 / Math.Max((v12 - v11).Length, 1E-09));
							V2 v14 = new V2(0.0 - v13.Y, v13.X);
							OC0hccJBQ9e = v10;
							eiuTcIKe8Kc(projectedDrawingView2.SymbolLines, pDVhclcBIZo(num26), pDVhclcBIZo(t), v14, double_ / 2.0);
							eiuTcIKe8Kc(projectedDrawingView2.SymbolLines, pDVhclcBIZo(t2), pDVhclcBIZo(t3), v14, double_ / 2.0);
							V2 v15 = pDVhclcBIZo(t);
							V2 v16 = pDVhclcBIZo(num27);
							projectedDrawingView2.SymbolLines.Add(new V2[2]
							{
								v15 + v14 * (num20 / 2.0),
								v16 + v14 * (num20 / 2.0)
							});
							projectedDrawingView2.SymbolLines.Add(new V2[2]
							{
								v15 - v14 * (num20 / 2.0),
								v16 - v14 * (num20 / 2.0)
							});
							projectedDrawingView2.SymbolLines.Add(new V2[2]
							{
								v16 + v14 * (num20 / 2.0),
								v16 - v14 * (num20 / 2.0)
							});
							double num28 = 2.0 * num13;
							projectedDrawingView2.CenterLines.Add(new V2[2]
							{
								v11 - v13 * num28,
								v12 + v13 * num28
							});
							continue;
						}
						double num29 = Math.Max(num23, num24);
						double num30 = Math.Min(num23, num24);
						if (!(num29 - num30 >= 3.0) || num29 - num30 > 85.0)
						{
							num30 = bolt2.Depth;
							num29 = bolt2.Depth + 25.0;
						}
						double num31 = Math.Max(4.0, 0.2 * num20);
						double double_4 = 1.05 * num20;
						double num32 = num29 + num31;
						double num33 = num32 + double_3;
						double num34 = num33 + 0.65 * double_3;
						double num35 = num34 + 1.1 * num20;
						double num36 = Math.Max(3.5 * num20, bolt2.AnchorEmbedLength);
						double num37 = Math.Max(0.0, bolt2.AnchorHookLength);
						double num38 = 1.6 * num20;
						double num39 = num30 - num36 + num20 * 0.5;
						double num40 = ((num37 <= num20) ? (num39 - num20 * 0.5) : (num39 + num38));
						V2 v17 = XFChc9c4P7M.Project(v10 + DyghcmEHoT5 * (num39 - num20 * 0.5));
						V2 v18 = XFChc9c4P7M.Project(v10 + DyghcmEHoT5 * num35);
						if (!((v18 - v17).Length > 1E-06))
						{
							continue;
						}
						V2 v19 = (v18 - v17) * (1.0 / (v18 - v17).Length);
						V2 v20 = new V2(0.0 - v19.Y, v19.X);
						V3OhcNxx8M4 = v10;
						eiuTcIKe8Kc(projectedDrawingView2.SymbolLines, mtRhceUyax6(num29), mtRhceUyax6(num32), v20, double_4);
						eiuTcIKe8Kc(projectedDrawingView2.SymbolLines, mtRhceUyax6(num32), mtRhceUyax6(num33), v20, double_ / 2.0);
						eiuTcIKe8Kc(projectedDrawingView2.SymbolLines, mtRhceUyax6(num33), mtRhceUyax6(num34), v20, double_ / 2.0);
						double num41 = 0.25 * double_;
						projectedDrawingView2.SymbolThinLines.Add(new V2[2]
						{
							mtRhceUyax6(num32) + v20 * num41,
							mtRhceUyax6(num34) + v20 * num41
						});
						projectedDrawingView2.SymbolThinLines.Add(new V2[2]
						{
							mtRhceUyax6(num32) - v20 * num41,
							mtRhceUyax6(num34) - v20 * num41
						});
						eiuTcIKe8Kc(projectedDrawingView2.SymbolLines, mtRhceUyax6(num34), mtRhceUyax6(num35), v20, num20 / 2.0);
						double num42 = 0.36 * num20;
						projectedDrawingView2.SymbolThinLines.Add(new V2[2]
						{
							mtRhceUyax6(num34) + v20 * num42,
							mtRhceUyax6(num35) + v20 * num42
						});
						projectedDrawingView2.SymbolThinLines.Add(new V2[2]
						{
							mtRhceUyax6(num34) - v20 * num42,
							mtRhceUyax6(num35) - v20 * num42
						});
						projectedDrawingView2.SymbolThinLines.Add(new V2[2]
						{
							mtRhceUyax6(num30) + v20 * (num20 / 2.0),
							mtRhceUyax6(num29) + v20 * (num20 / 2.0)
						});
						projectedDrawingView2.SymbolThinLines.Add(new V2[2]
						{
							mtRhceUyax6(num30) - v20 * (num20 / 2.0),
							mtRhceUyax6(num29) - v20 * (num20 / 2.0)
						});
						V2 v21 = mtRhceUyax6(num30);
						V2 v22 = mtRhceUyax6(num40);
						projectedDrawingView2.SymbolLines.Add(new V2[2]
						{
							v22 + v20 * (num20 / 2.0),
							v21 + v20 * (num20 / 2.0)
						});
						projectedDrawingView2.SymbolLines.Add(new V2[2]
						{
							v22 - v20 * (num20 / 2.0),
							v21 - v20 * (num20 / 2.0)
						});
						if (num37 <= num20)
						{
							projectedDrawingView2.SymbolLines.Add(new V2[2]
							{
								v22 + v20 * (num20 / 2.0),
								v22 - v20 * (num20 / 2.0)
							});
						}
						else
						{
							V3 v23 = PartPlaneHelper.yRxTZtIs2jy(bolt2.Plane);
							double num43 = ((bolt2.Points[num22].X < 0.0) ? (-1.0) : 1.0);
							V3 v24 = v23 * num43;
							if (XFChc9c4P7M.Project(v24).Length <= 0.3)
							{
								V2 v25 = mtRhceUyax6(num39 - num20 * 0.5);
								projectedDrawingView2.SymbolLines.Add(new V2[2]
								{
									v25 + v20 * (num20 / 2.0),
									v22 + v20 * (num20 / 2.0)
								});
								projectedDrawingView2.SymbolLines.Add(new V2[2]
								{
									v25 - v20 * (num20 / 2.0),
									v22 - v20 * (num20 / 2.0)
								});
								projectedDrawingView2.SymbolLines.Add(new V2[2]
								{
									v25 + v20 * (num20 / 2.0),
									v25 - v20 * (num20 / 2.0)
								});
								projectedDrawingView2.SymbolCircles.Add(new DrawingCircle(mtRhceUyax6(num39), num20 / 2.0));
							}
							else
							{
								V3 v26 = V3OhcNxx8M4 + DyghcmEHoT5 * num40 + v24 * num38;
								double num44 = num38 + num20 * 0.5;
								double num45 = Math.Max(0.2 * num20, num38 - num20 * 0.5);
								V2 v27 = default;
								V2 v28 = default;
								V2 v29 = default;
								for (int num46 = 0; num46 <= 6; num46++)
								{
									double num47 = Math.PI / 2.0 * (double)num46 / 6.0;
									V3 v30 = -v24 * Math.Cos(num47) - DyghcmEHoT5 * Math.Sin(num47);
									V2 v31 = XFChc9c4P7M.Project(v26 + v30 * num44);
									V2 v32 = XFChc9c4P7M.Project(v26 + v30 * num45);
									V2 v33 = XFChc9c4P7M.Project(v26 + v30 * num38);
									if (num46 > 0)
									{
										projectedDrawingView2.SymbolLines.Add(new V2[2] { v27, v31 });
										projectedDrawingView2.SymbolLines.Add(new V2[2] { v28, v32 });
										projectedDrawingView2.CenterLines.Add(new V2[2] { v29, v33 });
									}
									v27 = v31;
									v28 = v32;
									v29 = v33;
								}
								double num48 = Math.Max(1.5 * num20, num37 - num38);
								V3 v34 = V3OhcNxx8M4 + DyghcmEHoT5 * num39 + v24 * num38;
								V3 v35 = V3OhcNxx8M4 + DyghcmEHoT5 * num39 + v24 * (num38 + num48);
								V2 v36 = XFChc9c4P7M.Project(v34 + DyghcmEHoT5 * (num20 * 0.5));
								V2 v37 = XFChc9c4P7M.Project(v35 + DyghcmEHoT5 * (num20 * 0.5));
								V2 v38 = XFChc9c4P7M.Project(v34 - DyghcmEHoT5 * (num20 * 0.5));
								V2 v39 = XFChc9c4P7M.Project(v35 - DyghcmEHoT5 * (num20 * 0.5));
								projectedDrawingView2.SymbolLines.Add(new V2[2] { v36, v37 });
								projectedDrawingView2.SymbolLines.Add(new V2[2] { v38, v39 });
								projectedDrawingView2.SymbolLines.Add(new V2[2] { v37, v39 });
								projectedDrawingView2.CenterLines.Add(new V2[2]
								{
									XFChc9c4P7M.Project(v34),
									XFChc9c4P7M.Project(v35)
								});
							}
						}
						double num49 = 1.8 * num13;
						projectedDrawingView2.CenterLines.Add(new V2[2]
						{
							mtRhceUyax6(num40) - v19 * (0.5 * num13),
							v18 + v19 * num49
						});
						continue;
					}
					double num50 = ((!flag6) ? (-1.0) : 1.0);
					double num51 = ((num50 <= 0.0) ? Math.Min(num23, num24) : Math.Max(num23, num24));
					double num52 = ((num50 <= 0.0) ? Math.Max(num23, num24) : Math.Min(num23, num24));
					if (!(Math.Abs(num51 - num52) >= 2.0) || Math.Abs(num51 - num52) > 85.0)
					{
						num52 = bolt2.Depth - num50 * 6.0;
						num51 = bolt2.Depth + num50 * 6.0;
					}
					double num53 = Math.Max(3.5, 0.18 * num20);
					double num54 = 1.05 * num20;
					double num55 = num51 + num50 * num53;
					double num56 = num55 + num50 * double_3;
					double num57 = num56 + num50 * (0.95 * num20);
					double num58 = Math.Max(3.5 * num20, bolt2.AnchorEmbedLength);
					double num59 = 0.35 * num20;
					double t4 = num52 - num50 * (num58 - num59);
					double num60 = num52 - num50 * num58;
					double num61 = num52 - num50 * (0.25 * num58);
					double num62 = num52 - num50 * (0.7 * num58);
					V2 v40 = XFChc9c4P7M.Project(v10 + DyghcmEHoT5 * num60);
					V2 v41 = XFChc9c4P7M.Project(v10 + DyghcmEHoT5 * num57);
					if ((v41 - v40).Length > 1E-06)
					{
						V2 v42 = (v41 - v40) * (1.0 / (v41 - v40).Length);
						V2 v43 = new V2(0.0 - v42.Y, v42.X);
						x7Chcj7upJg = v10;
						eiuTcIKe8Kc(projectedDrawingView2.SymbolLines, bvThciIY3Do(num51), bvThciIY3Do(num55), v43, num54);
						eiuTcIKe8Kc(projectedDrawingView2.SymbolLines, bvThciIY3Do(num55), bvThciIY3Do(num56), v43, double_ / 2.0);
						double num63 = 0.25 * double_;
						projectedDrawingView2.SymbolThinLines.Add(new V2[2]
						{
							bvThciIY3Do(num55) + v43 * num63,
							bvThciIY3Do(num56) + v43 * num63
						});
						projectedDrawingView2.SymbolThinLines.Add(new V2[2]
						{
							bvThciIY3Do(num55) - v43 * num63,
							bvThciIY3Do(num56) - v43 * num63
						});
						eiuTcIKe8Kc(projectedDrawingView2.SymbolLines, bvThciIY3Do(num56), bvThciIY3Do(num57), v43, num20 / 2.0);
						projectedDrawingView2.SymbolThinLines.Add(new V2[2]
						{
							bvThciIY3Do(num52) + v43 * (num20 / 2.0),
							bvThciIY3Do(num51) + v43 * (num20 / 2.0)
						});
						projectedDrawingView2.SymbolThinLines.Add(new V2[2]
						{
							bvThciIY3Do(num52) - v43 * (num20 / 2.0),
							bvThciIY3Do(num51) - v43 * (num20 / 2.0)
						});
						V2 v44 = bvThciIY3Do(num52);
						V2 v45 = bvThciIY3Do(t4);
						V2 v46 = bvThciIY3Do(num60);
						projectedDrawingView2.SymbolLines.Add(new V2[2]
						{
							v45 + v43 * (num20 / 2.0),
							v44 + v43 * (num20 / 2.0)
						});
						projectedDrawingView2.SymbolLines.Add(new V2[2]
						{
							v45 - v43 * (num20 / 2.0),
							v44 - v43 * (num20 / 2.0)
						});
						projectedDrawingView2.SymbolLines.Add(new V2[2]
						{
							v45 + v43 * (num20 / 2.0),
							v46 + v43 * (0.18 * num20)
						});
						projectedDrawingView2.SymbolLines.Add(new V2[2]
						{
							v45 - v43 * (num20 / 2.0),
							v46 - v43 * (0.18 * num20)
						});
						projectedDrawingView2.SymbolLines.Add(new V2[2]
						{
							v46 + v43 * (0.18 * num20),
							v46 - v43 * (0.18 * num20)
						});
						double num64 = 0.65 * num20;
						eiuTcIKe8Kc(projectedDrawingView2.SymbolThinLines, bvThciIY3Do(num61), bvThciIY3Do(num62), v43, num64);
						for (int num65 = 1; num65 <= 4; num65++)
						{
							double t5 = num61 + (num62 - num61) * (double)num65 / 5.0;
							V2 v47 = bvThciIY3Do(t5);
							projectedDrawingView2.SymbolThinLines.Add(new V2[2]
							{
								v47 - v43 * num64 - v42 * (0.22 * num20),
								v47 + v43 * num64 + v42 * (0.22 * num20)
							});
						}
						double num66 = 1.6 * num13;
						projectedDrawingView2.CenterLines.Add(new V2[2]
						{
							v40 - v42 * (0.5 * num13),
							v41 + v42 * num66
						});
						projectedDrawingView2.cVUTclWkmDy(v40 - v43 * num54);
						projectedDrawingView2.cVUTclWkmDy(v41 + v43 * num54);
					}
				}
				else
				{
					V2 v48 = XFChc9c4P7M.Project(v10);
					double num67 = 0.8 * num20;
					projectedDrawingView2.SymbolCircles.Add(new DrawingCircle(v48, num20 / 2.0));
					if (bolt2.IsRamsetBolt)
					{
						projectedDrawingView2.SymbolCircles.Add(new DrawingCircle(v48, 0.65 * num20));
					}
					projectedDrawingView2.SymbolThinLines.Add(new V2[2]
					{
						v48 - new V2(num67, 0.0),
						v48 + new V2(num67, 0.0)
					});
					projectedDrawingView2.SymbolThinLines.Add(new V2[2]
					{
						v48 - new V2(0.0, num67),
						v48 + new V2(0.0, num67)
					});
					projectedDrawingView2.cVUTclWkmDy(v48 - new V2(num67, num67));
					projectedDrawingView2.cVUTclWkmDy(v48 + new V2(num67, num67));
				}
				V2 bvThciIY3Do(double num79)
				{
					return XFChc9c4P7M.Project(x7Chcj7upJg + DyghcmEHoT5 * num79);
				}
				V2 mtRhceUyax6(double num79)
				{
					return XFChc9c4P7M.Project(V3OhcNxx8M4 + DyghcmEHoT5 * num79);
				}
				V2 pDVhclcBIZo(double num79)
				{
					return XFChc9c4P7M.Project(OC0hccJBQ9e + DyghcmEHoT5 * num79);
				}
			}
		}
		foreach (WeldPart weld in connectionModel_0.Welds)
		{
			double num68 = Math.Max(weld.Size, 1.0);
			if (weld.Length < 0.001)
			{
				continue;
			}
			V3 p3 = weld.Leg1Dir.Normalize() * num68;
			V3 p4 = weld.Leg2Dir.Normalize() * num68;
			if ((flag2 && Math.Max(XFChc9c4P7M.Depth(weld.Start), XFChc9c4P7M.Depth(weld.End)) < num2) || (flag4 && Math.Min(XFChc9c4P7M.Depth(weld.Start), XFChc9c4P7M.Depth(weld.End)) > num12))
			{
				continue;
			}
			V2 v49 = XFChc9c4P7M.Project(weld.Start);
			V2 v50 = XFChc9c4P7M.Project(weld.End);
			V2 v51 = XFChc9c4P7M.Project(p3);
			V2 v52 = XFChc9c4P7M.Project(p4);
			double num69 = 1.0 * num13;
			if ((v50 - v49).Length < 0.5)
			{
				double num70 = Math.Max(v51.Length, v52.Length);
				double num71 = ((num70 >= 1.5 * num13) ? 1.0 : (1.5 * num13 / Math.Max(num70, 1E-06)));
				List<V2> list6 = new List<V2>
				{
					v49,
					v49 + v51 * num71,
					v49 + v52 * num71
				};
				if (!(Math.Abs(V2.Cross(list6[1] - list6[0], list6[2] - list6[0])) <= 1E-06))
				{
					projectedDrawingView2.WeldFills.Add(list6);
				}
			}
			else
			{
				V2 v53 = (v50 - v49) * (1.0 / (v50 - v49).Length);
				V2 v54 = new V2(0.0 - v53.Y, v53.X);
				double num72 = V2.Dot(v51, v54);
				double num73 = V2.Dot(v52, v54);
				double num74 = ((Math.Abs(num72) < Math.Abs(num73)) ? num73 : num72);
				if (!(Math.Abs(num74) >= num69))
				{
					num74 = (double)((num74 >= 0.0) ? 1 : (-1)) * num69;
				}
				projectedDrawingView2.WeldLines.Add(new V2[2]
				{
					v49 + v54 * num74,
					v50 + v54 * num74
				});
				double num75 = 1.2 * num13;
				double length = (v50 - v49).Length;
				int num76 = Math.Max(2, (int)Math.Floor(length / num75));
				for (int num77 = 0; num77 <= num76; num77++)
				{
					V2 v55 = v49 + v53 * (length * (double)num77 / (double)num76);
					projectedDrawingView2.WeldLines.Add(new V2[2]
					{
						v55,
						v55 + v54 * num74
					});
				}
				projectedDrawingView2.cVUTclWkmDy(v49);
				projectedDrawingView2.cVUTclWkmDy(v50);
				projectedDrawingView2.cVUTclWkmDy(v49 + v54 * num74);
				projectedDrawingView2.cVUTclWkmDy(v50 + v54 * num74);
			}
			if (!drawingSheetSettings_0.ShowAutoWeldTags || !drawingViewDef_0.ShowTags)
			{
				continue;
			}
			double num78 = Math.Round((weld.End - weld.Start).Length / 5.0) * 5.0;
			string text = ((num78 < 20.0) ? string.Format(CultureInfo.InvariantCulture, "z{0:0.#}", weld.Size) : string.Format(CultureInfo.InvariantCulture, "z{0:0.#} - L{1:0}", weld.Size, num78));
			string qDlhc3dFWj3 = string.Format(CultureInfo.InvariantCulture, "z{0:0.#}", weld.Size);
			V2 anchor = v49 + (v50 - v49) * 0.45;
			V2 dFLTNzpxhQ = new V2((anchor.X < 0.0) ? (anchor.X - 45.0) : (anchor.X + 45.0), (anchor.Y < 0.0) ? (anchor.Y - 35.0) : (anchor.Y + 35.0));
			DrawingTag drawingTag = projectedDrawingView2.Tags.FirstOrDefault((DrawingTag drawingTag2) => drawingTag2.Kind == AnnKind.Weld && drawingTag2.Text.StartsWith(qDlhc3dFWj3, StringComparison.OrdinalIgnoreCase));
			if (drawingTag != null)
			{
				if ((v50 - v49).Length > 15.0 && Math.Abs(anchor.X) + Math.Abs(anchor.Y) > Math.Abs(drawingTag.Anchor.X) + Math.Abs(drawingTag.Anchor.Y))
				{
					drawingTag.Anchor = anchor;
					drawingTag.Text = text;
					drawingTag.Key = "W|" + weld.Id;
					drawingTag.dFLTNzpxhQ9 = dFLTNzpxhQ;
					drawingTag.MScTcVWdXJ8 = weld.Id;
				}
			}
			else
			{
				projectedDrawingView2.Tags.Add(new DrawingTag
				{
					Anchor = anchor,
					Text = text,
					Key = "W|" + weld.Id,
					Kind = AnnKind.Weld,
					Gi1TNtBlxQU = PartKind.Weld,
					dFLTNzpxhQ9 = dFLTNzpxhQ,
					MScTcVWdXJ8 = weld.Id
				});
			}
		}
		foreach (List<List<V3>> item7 in list3)
		{
			List<List<V2>> list7 = new List<List<V2>>();
			foreach (List<V3> item8 in item7)
			{
				List<V2> list8 = item8.Select((V3 p5) => XFChc9c4P7M.Project(p5)).ToList();
				if (list8.Count >= 3)
				{
					list7.Add(list8);
					projectedDrawingView2.CutLoops.Add(list8);
				}
			}
			projectedDrawingView2.HatchLines.AddRange(HatchLineGenerator.Generate(list7, 2.0 * num13, 45.0));
		}
		foreach (DrawingSegment segment in projectedDrawingView2.Segments)
		{
			projectedDrawingView2.cVUTclWkmDy(segment.A);
			projectedDrawingView2.cVUTclWkmDy(segment.B);
		}
		foreach (List<V2> breakLine in projectedDrawingView2.BreakLines)
		{
			foreach (V2 item9 in breakLine)
			{
				projectedDrawingView2.cVUTclWkmDy(item9);
			}
		}
		foreach (V2[] symbolLine in projectedDrawingView2.SymbolLines)
		{
			projectedDrawingView2.cVUTclWkmDy(symbolLine[0]);
			projectedDrawingView2.cVUTclWkmDy(symbolLine[1]);
		}
		foreach (List<V2> weldFill in projectedDrawingView2.WeldFills)
		{
			foreach (V2 item10 in weldFill)
			{
				projectedDrawingView2.cVUTclWkmDy(item10);
			}
		}
		if (!projectedDrawingView2.IsEmpty)
		{
			if (drawingViewDef_0.ShowDims & flag)
			{
				HVaTc1KuZos(connectionModel_0, projectedDrawingView2, XFChc9c4P7M);
			}
			kZeTc7AeXFT(projectedDrawingView2, drawingViewDef_0);
			if (!drawingViewDef_0.ShowTags)
			{
				projectedDrawingView2.Tags.Clear();
			}
			else
			{
				wEHTcO5CCYe(connectionModel_0, ilist_1, drawingSheetSettings_0, list, projectedDrawingView2, XFChc9c4P7M, hashSet);
			}
			if (drawingViewDef_0.ManualTags != null)
			{
				foreach (ManualTag manualTag in drawingViewDef_0.ManualTags)
				{
					projectedDrawingView2.Tags.Add(new DrawingTag
					{
						Anchor = new V2(manualTag.AnchorX, manualTag.AnchorY),
						Text = ((!string.IsNullOrWhiteSpace(manualTag.Text)) ? manualTag.Text : ((!manualTag.IsWeld) ? "PL" : "z6")),
						Key = "MT|" + manualTag.Id,
						Kind = (manualTag.IsWeld ? AnnKind.Weld : AnnKind.Part),
						Fv7TNpP9AmZ = true
					});
				}
			}
			return projectedDrawingView2;
		}
		return projectedDrawingView2;
	}

	public static void rVqTc2akBTD(IList<ProjectedDrawingView> ilist_0, DrawingSheetSettings drawingSheetSettings_0)
	{
		if (!drawingSheetSettings_0.ShowSectionCallouts || ilist_0 == null)
		{
			return;
		}
		int num = 0;
		foreach (ProjectedDrawingView item in ilist_0)
		{
			if (item.IsEmpty || !item.Def.IsSection || !item.Def.CanSection)
			{
				continue;
			}
			num++;
			string code = NQUTcfJ1Vnn(item.Def.Name, num);
			V3 v = item.Def.SectionAxis();
			V3 hbqTD2L5dl = item.Def.GetFrame().HbqTD2L5dl6;
			ProjectedDrawingView projectedDrawingView2 = null;
			int num2 = 999;
			foreach (ProjectedDrawingView item2 in ilist_0)
			{
				if (!item2.IsEmpty && !item2.Def.IsSection && item2.Def.CanSection && !(Math.Abs(V3.Dot(v, item2.Def.GetFrame().HbqTD2L5dl6)) > 0.01))
				{
					if (!string.IsNullOrWhiteSpace(item.Def.ParentViewName) && string.Equals(item2.Def.Name, item.Def.ParentViewName, StringComparison.OrdinalIgnoreCase))
					{
						projectedDrawingView2 = item2;
						break;
					}
					int num3 = ((item2.Def.Kind == DrawingViewKind.Front) ? 1 : ((item2.Def.Kind == DrawingViewKind.Right) ? 2 : ((item2.Def.Kind != DrawingViewKind.Top) ? 4 : 3)));
					if (num3 < num2)
					{
						num2 = num3;
						projectedDrawingView2 = item2;
					}
				}
			}
			if (projectedDrawingView2 == null)
			{
				continue;
			}
			ViewProjectionFrame frame = projectedDrawingView2.Def.GetFrame();
			V2 v2 = frame.Project(v * item.Def.SectionPos);
			V2 v3 = frame.Project(v).Normalize();
			V2 xboTcC0Q9CI = frame.Project(hbqTD2L5dl).Normalize();
			if (!(v3.Length >= 0.5))
			{
				continue;
			}
			if (!(xboTcC0Q9CI.Length >= 0.5))
			{
				xboTcC0Q9CI = -v3;
			}
			V2 v4 = new V2(0.0 - v3.Y, v3.X);
			V2[] array = new V2[4]
			{
				new V2(projectedDrawingView2.nZdTchQkt5i, projectedDrawingView2.c36TcwtgaPv),
				new V2(projectedDrawingView2.xSNTcQTaGqr, projectedDrawingView2.c36TcwtgaPv),
				new V2(projectedDrawingView2.xSNTcQTaGqr, projectedDrawingView2.F4HTc6yO3sm),
				new V2(projectedDrawingView2.nZdTchQkt5i, projectedDrawingView2.F4HTc6yO3sm)
			};
			double num4 = double.MaxValue;
			double num5 = double.MinValue;
			V2[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				double num6 = V2.Dot(array2[i] - v2, v4);
				if (!(num6 >= num4))
				{
					num4 = num6;
				}
				if (!(num6 <= num5))
				{
					num5 = num6;
				}
			}
			double num7 = 6.0 * (double)Math.Max(1, projectedDrawingView2.Def.Scale);
			V2 t7XTcLCUgcn = v2 + v4 * (num4 - num7);
			V2 p = v2 + v4 * (num5 + num7);
			projectedDrawingView2.SectionCallouts.Add(new SectionCallout
			{
				t7XTcLCUgcn = t7XTcLCUgcn,
				P1 = p,
				XboTcC0Q9CI = xboTcC0Q9CI,
				Code = code
			});
		}
	}

	private static string NQUTcfJ1Vnn(string? name, int int_0)
	{
		if (!string.IsNullOrWhiteSpace(name))
		{
			string text = name.Trim();
			int num = text.IndexOf('-');
			if (num > 0)
			{
				string text2 = text.Substring(0, num).Trim();
				int num2 = text2.LastIndexOf(' ');
				string text3 = ((num2 >= 0) ? text2.Substring(num2 + 1).Trim() : text2);
				if (text3.Length > 0 && text3.Length <= 4)
				{
					return text3;
				}
			}
		}
		return int_0.ToString(CultureInfo.InvariantCulture);
	}

	private static IEnumerable<V3> Corners(V3 a, V3 b)
	{
		yield return new V3(a.X, a.Y, a.Z);
		yield return new V3(b.X, a.Y, a.Z);
		yield return new V3(a.X, b.Y, a.Z);
		yield return new V3(b.X, b.Y, a.Z);
		yield return new V3(a.X, a.Y, b.Z);
		yield return new V3(b.X, a.Y, b.Z);
		yield return new V3(a.X, b.Y, b.Z);
		yield return new V3(b.X, b.Y, b.Z);
	}

	private static void eiuTcIKe8Kc(List<V2[]> list_0, V2 v2_0, V2 v2_1, V2 v2_2, double double_0)
	{
		V2 v = v2_0 + v2_2 * double_0;
		V2 v2 = v2_1 + v2_2 * double_0;
		V2 v3 = v2_1 - v2_2 * double_0;
		V2 v4 = v2_0 - v2_2 * double_0;
		list_0.Add(new V2[2] { v, v2 });
		list_0.Add(new V2[2] { v2, v3 });
		list_0.Add(new V2[2] { v3, v4 });
		list_0.Add(new V2[2] { v4, v });
	}

	private static List<V2> bfITcyJBAUT(V2 v2_0, V2 v2_1, V2 v2_2, double double_0, double double_1, double double_2, double double_3)
	{
		double num = 0.5 * (double_0 + double_1);
		V2 v = v2_0 + v2_2 * num;
		return new List<V2>
		{
			v2_0 + v2_2 * (double_0 - double_2),
			v - v2_2 * double_3,
			v - v2_2 * (0.35 * double_3) + v2_1 * double_3,
			v + v2_2 * (0.35 * double_3) - v2_1 * double_3,
			v + v2_2 * double_3,
			v2_0 + v2_2 * (double_1 + double_2)
		};
	}

	private static double R(double v)
	{
		return Math.Round(v * 2.0) / 2.0;
	}

	private static string gXETcSEWaCk(bool bool_0, V2 v2_0, V2 v2_1, int int_0 = 0)
	{
		double num = (bool_0 ? Math.Min(v2_0.X, v2_1.X) : Math.Min(v2_0.Y, v2_1.Y));
		double num2 = (bool_0 ? Math.Max(v2_0.X, v2_1.X) : Math.Max(v2_0.Y, v2_1.Y));
		return string.Format(CultureInfo.InvariantCulture, "D|{0}|L{1}|{2:0.#}|{3:0.#}", bool_0 ? "H" : "V", int_0, num, num2);
	}

	private static void N4hTcWJNdDk(ProjectedDrawingView projectedDrawingView_0, V2 v2_0, V2 v2_1, bool bool_0, int int_0, int int_1)
	{
		if ((!bool_0) ? (Math.Abs(v2_1.Y - v2_0.Y) < 1.0) : (Math.Abs(v2_1.X - v2_0.X) < 1.0))
		{
			return;
		}
		string text = gXETcSEWaCk(bool_0, v2_0, v2_1, int_1);
		foreach (DrawingDimension dim in projectedDrawingView_0.Dims)
		{
			if (dim.Key == text)
			{
				return;
			}
		}
		projectedDrawingView_0.Dims.Add(new DrawingDimension
		{
			A = v2_0,
			B = v2_1,
			Horizontal = bool_0,
			Side = int_0,
			Level = int_1,
			Key = text
		});
	}

	private static void HR8Tc89RFDP(ProjectedDrawingView projectedDrawingView_0, V2 v2_0, V2 v2_1, int int_0, int int_1, string string_0 = "A")
	{
		if (!((v2_1 - v2_0).Length >= 1.0))
		{
			return;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "D|{0}|L{1}|{2:0.#},{3:0.#}|{4:0.#},{5:0.#}", string_0, int_1, v2_0.X, v2_0.Y, v2_1.X, v2_1.Y);
		foreach (DrawingDimension dim in projectedDrawingView_0.Dims)
		{
			if (dim.Key == text)
			{
				return;
			}
		}
		projectedDrawingView_0.Dims.Add(new DrawingDimension
		{
			A = v2_0,
			B = v2_1,
			Horizontal = false,
			dFVTNkxrAsc = true,
			Side = int_0,
			Level = int_1,
			Key = text
		});
	}

	private static bool WYjTc5F7bQQ(PartBase partBase_0)
	{
		string text = (partBase_0.Name ?? string.Empty).Trim();
		if (text.StartsWith("ST-", StringComparison.OrdinalIgnoreCase) || text.StartsWith("ST_", StringComparison.OrdinalIgnoreCase) || text.IndexOf("SUON", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("RIB", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}

	private static List<double> u6UTcuulwJC(IEnumerable<double> ienumerable_0, double double_0 = 14.0)
	{
		List<double> list = (from v in ienumerable_0.Select(R).Distinct()
			orderby v
			select v).ToList();
		if (list.Count > 2)
		{
			double num = list[0];
			double num2 = list[list.Count - 1];
			if (num2 - num >= double_0)
			{
				List<double> list2 = new List<double> { num };
				for (int num3 = 1; num3 < list.Count - 1; num3++)
				{
					double num4 = list[num3];
					if (!(num4 - list2[list2.Count - 1] < double_0) && num2 - num4 >= double_0)
					{
						list2.Add(num4);
					}
				}
				list2.Add(num2);
				return list2;
			}
			return new List<double> { num, num2 };
		}
		return list;
	}

	private static void HVaTc1KuZos(ConnectionModel connectionModel_0, ProjectedDrawingView projectedDrawingView_0, ViewProjectionFrame viewProjectionFrame_0)
	{
		BoltGroup boltGroup = null;
		V2 v = new V2(1.0, 0.0);
		V2 v2 = new V2(0.0, 1.0);
		foreach (BoltGroup bolt in connectionModel_0.Bolts)
		{
			if (bolt.Points.Count < 2)
			{
				continue;
			}
			V3 v3 = bolt.EffectiveAxis3D();
			if (Math.Abs(V3.Dot(v3, viewProjectionFrame_0.HbqTD2L5dl6)) > 0.25)
			{
				continue;
			}
			V2 v4 = viewProjectionFrame_0.Project(v3);
			if (!(v4.Length < 0.85))
			{
				V2 v5 = v4.Normalize();
				if (!(v5.X >= 0.0) || (Math.Abs(v5.X) < 0.0001 && v5.Y < 0.0))
				{
					v5 = -v5;
				}
				if (Math.Abs(v5.X) >= 0.04 && Math.Abs(v5.Y) >= 0.04 && Math.Abs(v5.X) <= 0.999 && Math.Abs(v5.Y) <= 0.999)
				{
					boltGroup = bolt;
					v = v5;
					v2 = new V2(0.0 - v5.Y, v5.X);
					break;
				}
			}
		}
		if (boltGroup != null)
		{
			List<double> list = new List<double>();
			List<double> list2 = new List<double>();
			double num = double.MinValue;
			double num2 = double.MinValue;
			foreach (DrawingSegment segment in projectedDrawingView_0.Segments)
			{
				double num3 = V2.Dot(segment.A, v);
				double num4 = V2.Dot(segment.B, v);
				if (!(num3 <= num2))
				{
					num2 = num3;
				}
				if (num4 > num2)
				{
					num2 = num4;
				}
			}
			for (int i = 0; i < boltGroup.Points.Count; i++)
			{
				double num5 = V2.Dot(viewProjectionFrame_0.Project(boltGroup.EffectiveCenter3D(i)), v2);
				list.Add(num5);
				if (!(num5 <= num))
				{
					num = num5;
				}
			}
			bool flag = connectionModel_0.Plates.Any((PlatePart p) => p.Outline.Count >= 3 && !WYjTc5F7bQQ(p));
			foreach (PlatePart plate in connectionModel_0.Plates)
			{
				if (plate.Outline.Count < 3)
				{
					continue;
				}
				bool flag2 = WYjTc5F7bQQ(plate);
				PartPlaneHelper.Fn4TPsYjE4Z(plate.Depth, plate.Thickness, plate.Side, out var double_, out var double_2);
				double num6 = double.MaxValue;
				double num7 = double.MinValue;
				double num8 = double.MaxValue;
				double num9 = double.MinValue;
				foreach (V2 item in plate.Outline)
				{
					V2 a = viewProjectionFrame_0.Project(PartPlaneHelper.CspTPVf2uGx(plate.Plane, item, double_));
					V2 a2 = viewProjectionFrame_0.Project(PartPlaneHelper.CspTPVf2uGx(plate.Plane, item, double_2));
					double num10 = V2.Dot(a, v);
					double num11 = V2.Dot(a, v2);
					double num12 = V2.Dot(a2, v);
					double num13 = V2.Dot(a2, v2);
					if (!(num10 >= num6))
					{
						num6 = num10;
					}
					if (!(num10 <= num7))
					{
						num7 = num10;
					}
					if (!(num12 >= num6))
					{
						num6 = num12;
					}
					if (!(num12 <= num7))
					{
						num7 = num12;
					}
					if (!(num11 >= num8))
					{
						num8 = num11;
					}
					if (!(num11 <= num9))
					{
						num9 = num11;
					}
					if (!(num13 >= num8))
					{
						num8 = num13;
					}
					if (num13 > num9)
					{
						num9 = num13;
					}
				}
				if (num7 < num6 || num9 < num8)
				{
					continue;
				}
				if (!(num7 <= num2))
				{
					num2 = num7;
				}
				if (!(num7 - num6 < 15.0))
				{
					list2.Add(num6);
					list2.Add(num7);
				}
				if ((!flag2 || !flag) && num9 - num8 >= 25.0)
				{
					list.Add(num8);
					list.Add(num9);
					if (num9 > num)
					{
						num = num9;
					}
				}
			}
			List<double> list3 = u6UTcuulwJC(list2);
			if (list3.Count >= 2 && num > -8.988465674311579E+307)
			{
				for (int num14 = 0; num14 + 1 < list3.Count; num14++)
				{
					V2 v2_ = v * list3[num14] + v2 * num;
					V2 v2_2 = v * list3[num14 + 1] + v2 * num;
					HR8Tc89RFDP(projectedDrawingView_0, v2_, v2_2, 1, 0, "AU");
				}
				if (list3.Count > 2)
				{
					V2 v2_3 = v * list3[0] + v2 * num;
					V2 v2_4 = v * list3[list3.Count - 1] + v2 * num;
					HR8Tc89RFDP(projectedDrawingView_0, v2_3, v2_4, 1, 1, "AU");
				}
			}
			List<double> list4 = u6UTcuulwJC(list, 18.0);
			if (list4.Count >= 2 && num2 > -8.988465674311579E+307)
			{
				for (int num15 = 0; num15 + 1 < list4.Count; num15++)
				{
					V2 v2_5 = v * num2 + v2 * list4[num15];
					V2 v2_6 = v * num2 + v2 * list4[num15 + 1];
					HR8Tc89RFDP(projectedDrawingView_0, v2_5, v2_6, -1, 0, "AV");
				}
				if (list4.Count > 2)
				{
					V2 v2_7 = v * num2 + v2 * list4[0];
					V2 v2_8 = v * num2 + v2 * list4[list4.Count - 1];
					HR8Tc89RFDP(projectedDrawingView_0, v2_7, v2_8, -1, 1, "AV");
				}
			}
			return;
		}
		List<double> list5 = new List<double>();
		List<double> list6 = new List<double>();
		double y = projectedDrawingView_0.F4HTc6yO3sm;
		double x = projectedDrawingView_0.xSNTcQTaGqr;
		bool flag3 = false;
		double num16 = double.MaxValue;
		double num17 = double.MinValue;
		double num18 = double.MaxValue;
		double num19 = double.MinValue;
		bool flag4 = connectionModel_0.Plates.Any((PlatePart p) => p.Outline.Count >= 3 && !WYjTc5F7bQQ(p));
		bool flag5 = connectionModel_0.Bolts.Any((BoltGroup g) => g.Points.Count > 0);
		foreach (PlatePart plate2 in connectionModel_0.Plates)
		{
			if (plate2.Outline.Count < 3 || (WYjTc5F7bQQ(plate2) && (flag4 | flag5)))
			{
				continue;
			}
			PartPlaneHelper.Fn4TPsYjE4Z(plate2.Depth, plate2.Thickness, plate2.Side, out var double_3, out var double_4);
			double num20 = double.MaxValue;
			double num21 = double.MinValue;
			double num22 = double.MaxValue;
			double num23 = double.MinValue;
			foreach (V2 item2 in plate2.Outline)
			{
				V2 v6 = viewProjectionFrame_0.Project(PartPlaneHelper.CspTPVf2uGx(plate2.Plane, item2, double_3));
				V2 v7 = viewProjectionFrame_0.Project(PartPlaneHelper.CspTPVf2uGx(plate2.Plane, item2, double_4));
				if (!(v6.X >= num20))
				{
					num20 = v6.X;
				}
				if (!(v6.X <= num21))
				{
					num21 = v6.X;
				}
				if (!(v7.X >= num20))
				{
					num20 = v7.X;
				}
				if (!(v7.X <= num21))
				{
					num21 = v7.X;
				}
				if (!(v6.Y >= num22))
				{
					num22 = v6.Y;
				}
				if (!(v6.Y <= num23))
				{
					num23 = v6.Y;
				}
				if (!(v7.Y >= num22))
				{
					num22 = v7.Y;
				}
				if (v7.Y > num23)
				{
					num23 = v7.Y;
				}
			}
			if (!(num21 < num20) && !(num23 < num22))
			{
				flag3 = true;
				if (!(num20 >= num16))
				{
					num16 = num20;
				}
				if (!(num21 <= num17))
				{
					num17 = num21;
				}
				if (!(num22 >= num18))
				{
					num18 = num22;
				}
				if (!(num23 <= num19))
				{
					num19 = num23;
				}
				if (!(num21 - num20 < 25.0))
				{
					list5.Add(num20);
					list5.Add(num21);
				}
				if (num23 - num22 >= 25.0)
				{
					list6.Add(num22);
					list6.Add(num23);
				}
			}
		}
		foreach (BoltGroup bolt2 in connectionModel_0.Bolts)
		{
			if (bolt2.Points.Count == 0)
			{
				continue;
			}
			V3 a3 = bolt2.EffectiveAxis3D();
			bool flag6 = Math.Abs(V3.Dot(a3, viewProjectionFrame_0.Right)) < 0.25;
			bool flag7 = Math.Abs(V3.Dot(a3, viewProjectionFrame_0.Up)) < 0.25;
			for (int num24 = 0; num24 < bolt2.Points.Count; num24++)
			{
				V2 v8 = viewProjectionFrame_0.Project(bolt2.EffectiveCenter3D(num24));
				flag3 = true;
				if (!(v8.X >= num16))
				{
					num16 = v8.X;
				}
				if (!(v8.X <= num17))
				{
					num17 = v8.X;
				}
				if (!(v8.Y >= num18))
				{
					num18 = v8.Y;
				}
				if (!(v8.Y <= num19))
				{
					num19 = v8.Y;
				}
				if (flag6)
				{
					list5.Add(v8.X);
				}
				if (flag7)
				{
					list6.Add(v8.Y);
				}
			}
		}
		if (flag3)
		{
			if (!(num17 - num16 < 20.0))
			{
				list5.Add(num16);
				list5.Add(num17);
			}
			if (!(num19 - num18 < 20.0))
			{
				list6.Add(num18);
				list6.Add(num19);
			}
			y = num19;
			x = num17;
		}
		List<double> list7 = u6UTcuulwJC(list5, 18.0);
		if (list7.Count >= 2)
		{
			for (int num25 = 0; num25 + 1 < list7.Count; num25++)
			{
				N4hTcWJNdDk(projectedDrawingView_0, new V2(list7[num25], y), new V2(list7[num25 + 1], y), bool_0: true, 1, 0);
			}
			if (list7.Count > 2)
			{
				N4hTcWJNdDk(projectedDrawingView_0, new V2(list7[0], y), new V2(list7[list7.Count - 1], y), bool_0: true, 1, 1);
			}
		}
		List<double> list8 = u6UTcuulwJC(list6, 18.0);
		if (list8.Count >= 2)
		{
			for (int num26 = 0; num26 + 1 < list8.Count; num26++)
			{
				N4hTcWJNdDk(projectedDrawingView_0, new V2(x, list8[num26]), new V2(x, list8[num26 + 1]), bool_0: false, 1, 0);
			}
			if (list8.Count > 2)
			{
				N4hTcWJNdDk(projectedDrawingView_0, new V2(x, list8[0]), new V2(x, list8[list8.Count - 1]), bool_0: false, 1, 1);
			}
		}
	}

	private static void kZeTc7AeXFT(ProjectedDrawingView projectedDrawingView_0, DrawingViewDef drawingViewDef_0)
	{
		for (int num = projectedDrawingView_0.Dims.Count - 1; num >= 0; num--)
		{
			DrawingDimension drawingDimension = projectedDrawingView_0.Dims[num];
			DimOverride dimOverride = drawingViewDef_0.FindDim(drawingDimension.Key);
			if (dimOverride != null)
			{
				if (!dimOverride.Hidden)
				{
					if (dimOverride.Pos.HasValue)
					{
						drawingDimension.dBNTNFJ4PV8 = dimOverride.Pos;
					}
					if (!string.IsNullOrWhiteSpace(dimOverride.Text))
					{
						drawingDimension.Text = dimOverride.Text;
					}
				}
				else
				{
					projectedDrawingView_0.Dims.RemoveAt(num);
				}
			}
		}
		foreach (ManualDim manualDim in drawingViewDef_0.ManualDims)
		{
			projectedDrawingView_0.Dims.Add(new DrawingDimension
			{
				A = new V2(manualDim.X1, manualDim.Y1),
				B = new V2(manualDim.X2, manualDim.Y2),
				Horizontal = manualDim.Horizontal,
				dFVTNkxrAsc = manualDim.Aligned,
				Key = "M|" + manualDim.Id,
				G67TNAmbY69 = true,
				dBNTNFJ4PV8 = manualDim.Pos,
				Text = (manualDim.Text ?? string.Empty)
			});
		}
	}

	private static void wEHTcO5CCYe(ConnectionModel connectionModel_0, IList<BoltGripInfo> ilist_0, DrawingSheetSettings drawingSheetSettings_0, List<PartSolid> list_0, ProjectedDrawingView projectedDrawingView_0, ViewProjectionFrame viewProjectionFrame_0, HashSet<string> hashSet_0)
	{
		Dictionary<string, List<PartSolid>> r1hhN19VgOp = new Dictionary<string, List<PartSolid>>();
		foreach (PartSolid item4 in list_0)
		{
			if (!r1hhN19VgOp.TryGetValue(item4.PartId, out var value))
			{
				value = new List<PartSolid>();
				r1hhN19VgOp[item4.PartId] = value;
			}
			value.Add(item4);
		}
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MinValue;
		List<V2> UyMhNgnqDPH = new List<V2>();
		foreach (PlatePart plate in connectionModel_0.Plates)
		{
			if (YQVTcgky3h3(plate.Id, out var double_, out var double_2, out var double_3, out var double_4))
			{
				if (!(double_ >= num))
				{
					num = double_;
				}
				if (!(double_2 >= num2))
				{
					num2 = double_2;
				}
				if (!(double_3 <= num3))
				{
					num3 = double_3;
				}
				if (!(double_4 <= num4))
				{
					num4 = double_4;
				}
				projectedDrawingView_0.AssemblyObstacleBoxes.Add(new double[4] { double_, double_2, double_3, double_4 });
			}
		}
		foreach (BoltGroup bolt in connectionModel_0.Bolts)
		{
			if (bolt.Points.Count == 0 || (!hashSet_0.Contains(bolt.Id) && !r1hhN19VgOp.ContainsKey(bolt.Id)))
			{
				continue;
			}
			double num5 = double.MaxValue;
			double num6 = double.MaxValue;
			double num7 = double.MinValue;
			double num8 = double.MinValue;
			for (int i = 0; i < bolt.Points.Count; i++)
			{
				V2 item = viewProjectionFrame_0.Project(bolt.EffectiveCenter3D(i));
				UyMhNgnqDPH.Add(item);
				if (!(item.X >= num5))
				{
					num5 = item.X;
				}
				if (!(item.Y >= num6))
				{
					num6 = item.Y;
				}
				if (!(item.X <= num7))
				{
					num7 = item.X;
				}
				if (!(item.Y <= num8))
				{
					num8 = item.Y;
				}
			}
			if (num5 <= num7)
			{
				double num9 = Math.Max(10.0, bolt.Diameter * 0.85);
				if (!(num5 - num9 >= num))
				{
					num = num5 - num9;
				}
				if (!(num6 - num9 >= num2))
				{
					num2 = num6 - num9;
				}
				if (!(num7 + num9 <= num3))
				{
					num3 = num7 + num9;
				}
				if (!(num8 + num9 <= num4))
				{
					num4 = num8 + num9;
				}
				projectedDrawingView_0.AssemblyObstacleBoxes.Add(new double[4]
				{
					num5 - num9,
					num6 - num9,
					num7 + num9,
					num8 + num9
				});
			}
		}
		double num10 = 0.5 * (projectedDrawingView_0.nZdTchQkt5i + projectedDrawingView_0.xSNTcQTaGqr);
		double num11 = 0.5 * (projectedDrawingView_0.c36TcwtgaPv + projectedDrawingView_0.F4HTc6yO3sm);
		double num12 = ((num > num3) ? num10 : (0.5 * (num + num3)));
		double num13 = ((num2 > num4) ? num11 : (0.5 * (num2 + num4)));
		projectedDrawingView_0.JointCenter = new V2(num12, num13);
		projectedDrawingView_0.HasJointCenter = true;
		bool flag = projectedDrawingView_0.Dims.Any((DrawingDimension d) => d.Horizontal && d.Side > 0);
		List<V2> mEPhNqbnyjn = new List<V2>();
		bool showBomTable = drawingSheetSettings_0.ShowBomTable;
		int num14 = 0;
		foreach (MemberPart member in connectionModel_0.Members)
		{
			if (!YQVTcgky3h3(member.Id, out var double_5, out var double_6, out var double_7, out var double_8))
			{
				continue;
			}
			double num15 = 0.5 * (double_5 + double_7);
			double num16 = 0.5 * (double_6 + double_8);
			double num17 = double_7 - double_5;
			double num18 = double_8 - double_6;
			V2 dFLTNzpxhQ = new V2(num15, num16);
			V2 v;
			if (num17 < num18 * 1.15)
			{
				if (num18 < num17 * 1.15)
				{
					if (num2 > num4 || !(double_6 < num2 - 12.0))
					{
						num14++;
						bool flag2 = num14 % 2 == 1;
						v = new V2(double_5 + ((!flag2) ? 0.24 : 0.76) * num17, double_6 + 0.78 * num18);
						dFLTNzpxhQ = new V2(num12 + ((!flag2) ? (-25.0) : 25.0), num13 + 20.0);
					}
					else
					{
						v = new V2(num15 - 0.14 * num17, double_6 + 0.14 * num18);
						dFLTNzpxhQ = new V2(num12 - 18.0, num13 - 25.0);
					}
				}
				else if (num16 >= num13 - 15.0)
				{
					if (num16 <= num13 + 15.0 || flag)
					{
						double val = ((num2 > num4) ? (double_6 + 0.28 * num18) : Math.Min(double_6 + 0.38 * num18, num2 - 18.0));
						double y = Math.Max(double_6 + 0.18 * num18, val);
						v = new V2(double_5 + 0.28 * num17, y);
						dFLTNzpxhQ = new V2(num12 - 20.0, num13 - 25.0);
					}
					else
					{
						v = new V2(double_5 + 0.3 * num17, double_6 + 0.68 * num18);
						dFLTNzpxhQ = new V2(num12 - 20.0, num13 + 25.0);
					}
				}
				else
				{
					v = new V2(double_5 + 0.3 * num17, double_6 + 0.32 * num18);
					dFLTNzpxhQ = new V2(num12 - 20.0, num13 - 25.0);
				}
			}
			else if (num15 >= num12 - 15.0)
			{
				if (num15 <= num12 + 15.0)
				{
					double x = double_5 + 0.66 * num17;
					double y2 = double_6 + 0.28 * num18;
					v = new V2(x, y2);
					dFLTNzpxhQ = new V2(num12 + 25.0, num13 - 20.0);
				}
				else
				{
					double val2 = ((num > num3) ? (double_5 + 0.38 * num17) : Math.Max(double_5 + 0.32 * num17, num3 + 22.0));
					double x2 = Math.Min(double_5 + 0.65 * num17, Math.Max(double_5 + 0.36 * num17, val2));
					double y3 = double_6 + 0.66 * num18;
					v = new V2(x2, y3);
					dFLTNzpxhQ = new V2(Math.Max(num15, num12 + 25.0), Math.Max(num16, num13 + 15.0));
				}
			}
			else
			{
				double val3 = ((num > num3) ? (double_5 + 0.62 * num17) : Math.Min(double_5 + 0.68 * num17, num - 22.0));
				double x3 = Math.Max(double_5 + 0.26 * num17, Math.Min(double_5 + 0.62 * num17, val3));
				double y4 = double_6 + 0.66 * num18;
				v = new V2(x3, y4);
				dFLTNzpxhQ = new V2(Math.Min(num15, num12 - 25.0), Math.Max(num16, num13 + 15.0));
			}
			v = B1ATcKeZ0aU(member.Id, v, double_5, double_6, double_7, double_8, bool_0: false);
			string text = ((!showBomTable) ? (member.Name + " " + member.ProfileText) : member.Name);
			projectedDrawingView_0.Tags.Add(new DrawingTag
			{
				Anchor = v,
				Text = text,
				Key = "T|" + member.Id,
				Gi1TNtBlxQU = PartKind.Member,
				dFLTNzpxhQ9 = dFLTNzpxhQ,
				MScTcVWdXJ8 = member.Id
			});
		}
		ConnectionBomBuilder.vkmTTf5hi6r(connectionModel_0, ilist_0, drawingSheetSettings_0.GroupIdenticalPlates, out var dictionary_);
		HashSet<string> hashSet = new HashSet<string>();
		List<Tuple<string, V2>> list = new List<Tuple<string, V2>>();
		foreach (PlatePart plate2 in connectionModel_0.Plates)
		{
			if (!YQVTcgky3h3(plate2.Id, out var double_9, out var double_10, out var double_11, out var double_12))
			{
				continue;
			}
			V2 c = new V2(0.5 * (double_9 + double_11), 0.5 * (double_10 + double_12));
			string uO3hcVRJ4K4 = string.Format(CultureInfo.InvariantCulture, "{0:0.#}x{1:0.#}x{2:0.#}", plate2.Thickness, Math.Round(plate2.SpanU), Math.Round(plate2.SpanV));
			if (!list.Any((Tuple<string, V2> s) => s.Item1 == uO3hcVRJ4K4 && (s.Item2 - c).Length < 12.0))
			{
				list.Add(Tuple.Create(uO3hcVRJ4K4, c));
				double num19 = Math.Max(4.0, double_11 - double_9);
				double num20 = Math.Max(4.0, double_12 - double_10);
				bool flag3 = c.X > num12 + 5.0;
				bool flag4 = c.X < num12 - 5.0;
				bool flag5 = !(c.Y > num13 + 15.0) && (flag || c.Y < num13 - 5.0);
				double num21;
				if (flag3)
				{
					num21 = 0.78;
				}
				else
				{
					num21 = ((!flag4) ? 0.24 : 0.22);
				}
				double num22 = ((!flag5) ? 0.84 : 0.16);
				V2 v2_ = new V2(double_9 + num21 * num19, double_10 + num22 * num20);
				V2 anchor = B1ATcKeZ0aU(plate2.Id, v2_, double_9, double_10, double_11, double_12, bool_0: true);
				double x4;
				if (flag3)
				{
					x4 = Math.Max(c.X, num12 + 18.0);
				}
				else
				{
					x4 = ((!flag4) ? (num12 - 18.0) : Math.Min(c.X, num12 - 18.0));
				}
				V2 dFLTNzpxhQ2 = new V2(x4, (!flag5) ? Math.Max(c.Y, num13 + 18.0) : Math.Min(c.Y, num13 - 18.0));
				if (!drawingSheetSettings_0.GroupIdenticalPlates || !dictionary_.TryGetValue(plate2.Id, out var value2))
				{
					string text2 = ((!showBomTable) ? string.Format(CultureInfo.InvariantCulture, "{0} PL{1:0.#}", plate2.Name, plate2.Thickness) : plate2.Name);
					projectedDrawingView_0.Tags.Add(new DrawingTag
					{
						Anchor = anchor,
						Text = text2,
						Key = "T|" + plate2.Id,
						Gi1TNtBlxQU = PartKind.Plate,
						dFLTNzpxhQ9 = dFLTNzpxhQ2,
						MScTcVWdXJ8 = plate2.Id
					});
				}
				else if (hashSet.Add(value2.Mark))
				{
					string text3;
					if (showBomTable)
					{
						text3 = value2.Mark;
					}
					else
					{
						text3 = ((value2.Quantity <= 1) ? string.Format(CultureInfo.InvariantCulture, "{0} PL{1:0.#}", value2.Mark, plate2.Thickness) : string.Format(CultureInfo.InvariantCulture, "{0} ({1}xPL{2:0.#})", value2.Mark, value2.Quantity, plate2.Thickness));
					}
					projectedDrawingView_0.Tags.Add(new DrawingTag
					{
						Anchor = anchor,
						Text = text3,
						Key = "T|" + plate2.Id,
						Gi1TNtBlxQU = PartKind.Plate,
						dFLTNzpxhQ9 = dFLTNzpxhQ2,
						MScTcVWdXJ8 = plate2.Id
					});
				}
			}
		}
		List<Tuple<string, V2>> list2 = new List<Tuple<string, V2>>();
		foreach (BoltGroup bolt2 in connectionModel_0.Bolts)
		{
			if (bolt2.Points.Count == 0 || (!hashSet_0.Contains(bolt2.Id) && !r1hhN19VgOp.ContainsKey(bolt2.Id)))
			{
				continue;
			}
			string v7Chcsqo7Vh;
			if (!bolt2.IsRamsetBolt)
			{
				if (!bolt2.IsAnchorBolt)
				{
					v7Chcsqo7Vh = ((!showBomTable) ? string.Format(CultureInfo.InvariantCulture, "{0}M{1:0} ({2})", bolt2.Points.Count, bolt2.Diameter, bolt2.Grade) : string.Format(CultureInfo.InvariantCulture, "{0}M{1:0}", bolt2.Points.Count, bolt2.Diameter));
				}
				else
				{
					v7Chcsqo7Vh = ((!showBomTable) ? string.Format(CultureInfo.InvariantCulture, "{0}BL Neo M{1:0} L={2:0} ({3})", bolt2.Points.Count, bolt2.Diameter, bolt2.AnchorEmbedLength, bolt2.Grade) : string.Format(CultureInfo.InvariantCulture, "{0}BL Neo M{1:0} (L={2:0})", bolt2.Points.Count, bolt2.Diameter, bolt2.AnchorEmbedLength));
				}
			}
			else
			{
				v7Chcsqo7Vh = string.Format(CultureInfo.InvariantCulture, "{0}-Ramset M{1:0}x{2:0}", bolt2.Points.Count, bolt2.Diameter, bolt2.AnchorEmbedLength);
			}
			List<V2> list3 = new List<V2>(bolt2.Points.Count);
			double num23 = 0.0;
			double num24 = 0.0;
			for (int num25 = 0; num25 < bolt2.Points.Count; num25++)
			{
				V2 item2 = viewProjectionFrame_0.Project(bolt2.EffectiveCenter3D(num25));
				list3.Add(item2);
				num23 += item2.X;
				num24 += item2.Y;
			}
			V2 IX5hcHrUlBE = new V2(num23 / (double)list3.Count, num24 / (double)list3.Count);
			if (list2.Any((Tuple<string, V2> s) => s.Item1 == v7Chcsqo7Vh && (s.Item2 - IX5hcHrUlBE).Length < 12.0))
			{
				continue;
			}
			list2.Add(Tuple.Create(v7Chcsqo7Vh, IX5hcHrUlBE));
			bool flag6 = IX5hcHrUlBE.X > num12 + 6.0;
			bool flag7 = IX5hcHrUlBE.X < num12 - 6.0;
			bool flag8 = ((!(flag6 | flag7)) ? (IX5hcHrUlBE.Y < num13 - 12.0) : (!(IX5hcHrUlBE.Y > num13 + 20.0) && (flag || IX5hcHrUlBE.Y < num13 - 5.0)));
			double num26 = ((!flag6) ? (-1.0) : 1.0);
			double num27 = ((!flag8) ? 1.0 : (-1.0));
			V2 v2 = list3[0];
			double num28 = double.MinValue;
			foreach (V2 item5 in list3)
			{
				double num29 = (item5.X - IX5hcHrUlBE.X) * num26 * 0.8 + (item5.Y - IX5hcHrUlBE.Y) * num27 * 1.3;
				if (num29 > num28)
				{
					num28 = num29;
					v2 = item5;
				}
			}
			mEPhNqbnyjn.Add(v2);
			V2 dFLTNzpxhQ3 = new V2((!flag6) ? Math.Min(IX5hcHrUlBE.X, num12 - 20.0) : Math.Max(IX5hcHrUlBE.X, num12 + 20.0), (!flag8) ? Math.Max(IX5hcHrUlBE.Y, num13 + 20.0) : Math.Min(IX5hcHrUlBE.Y, num13 - 20.0));
			projectedDrawingView_0.Tags.Add(new DrawingTag
			{
				Anchor = v2,
				Text = v7Chcsqo7Vh,
				Key = "T|" + bolt2.Id,
				Gi1TNtBlxQU = PartKind.Bolt,
				dFLTNzpxhQ9 = dFLTNzpxhQ3,
				MScTcVWdXJ8 = bolt2.Id
			});
		}
		V2 B1ATcKeZ0aU(string string_0, V2 v3, double num33, double num35, double num32, double num34, bool bool_0, bool bool_1 = true)
		{
			List<V2> list4 = new List<V2>();
			bool AgChNAxMEn4 = false;
			if (r1hhN19VgOp.TryGetValue(string_0, out var value3))
			{
				foreach (PartSolid item6 in value3)
				{
					foreach (SolidFace face in item6.Faces)
					{
						if (face.Vertices.Count >= 3)
						{
							List<V2> list5 = new List<V2>(face.Vertices.Count);
							double num30 = 0.0;
							double num31 = 0.0;
							for (int j = 0; j < face.Vertices.Count; j++)
							{
								V2 item3 = viewProjectionFrame_0.Project(face.Vertices[j]);
								list5.Add(item3);
								num30 += item3.X;
								num31 += item3.Y;
							}
							if (Math.Abs(Polygon2DUtils.n5STJxCdkEP(list5)) > 6.0)
							{
								if (Polygon2DUtils.RILTJjwnsS3(list5, v3))
								{
									AgChNAxMEn4 = true;
								}
								list4.Add(new V2(num30 / (double)list5.Count, num31 / (double)list5.Count));
							}
						}
					}
				}
			}
			List<DrawingSegment> list6 = projectedDrawingView_0.Segments.Where((DrawingSegment sg) => sg.gcTTDyMJ6cp == string_0 && !sg.Hidden && (sg.B - sg.A).Length > 3.0).ToList();
			if (list6.Count == 0)
			{
				list6 = projectedDrawingView_0.Segments.Where((DrawingSegment sg) => sg.gcTTDyMJ6cp == string_0 && (sg.B - sg.A).Length > 3.0).ToList();
			}
			foreach (DrawingSegment item7 in list6)
			{
				list4.Add(LeuTcam8lrO(v3, item7.A, item7.B));
				list4.Add(item7.A + (item7.B - item7.A) * 0.5);
				list4.Add(item7.A + (item7.B - item7.A) * 0.32);
				list4.Add(item7.A + (item7.B - item7.A) * 0.68);
			}
			if (AgChNAxMEn4 && !bool_0)
			{
				list4.Insert(0, v3);
			}
			if (list4.Count <= 0)
			{
				Math.Max(6.0, num32 - num33);
				Math.Max(6.0, num34 - num35);
				V2 v4 = new V2(0.5 * (num33 + num32), 0.5 * (num35 + num34));
				mEPhNqbnyjn.Add(v4);
				return v4;
			}
			List<V2> list7 = list4.OrderBy((V2 v5) => (v5 - v3).Length + (bool_0 ? 0.0 : ((AgChNAxMEn4 && !((v5 - v3).Length >= 1.0)) ? (-15.0) : 0.0))).ToList();
			foreach (V2 RDVhNdFpeoR in list7)
			{
				if (!mEPhNqbnyjn.Any((V2 u) => (u - RDVhNdFpeoR).Length < 9.0) && (!bool_1 || !UyMhNgnqDPH.Any((V2 b) => (b - RDVhNdFpeoR).Length < 10.0)))
				{
					mEPhNqbnyjn.Add(RDVhNdFpeoR);
					return RDVhNdFpeoR;
				}
			}
			foreach (V2 B4FhNtJBSBt in list7)
			{
				if (mEPhNqbnyjn.All((V2 u) => (u - B4FhNtJBSBt).Length >= 7.0))
				{
					mEPhNqbnyjn.Add(B4FhNtJBSBt);
					return B4FhNtJBSBt;
				}
			}
			mEPhNqbnyjn.Add(list7[0]);
			return list7[0];
		}
		bool YQVTcgky3h3(object object_1, out double reference, out double reference2, out double reference3, out double reference4)
		{
			reference = double.MaxValue;
			reference2 = double.MaxValue;
			reference3 = double.MinValue;
			reference4 = double.MinValue;
			if (!r1hhN19VgOp.TryGetValue((string)object_1, out var value3))
			{
				return false;
			}
			foreach (PartSolid item8 in value3)
			{
				foreach (SolidFace face2 in item8.Faces)
				{
					foreach (V3 vertex in face2.Vertices)
					{
						V2 v3 = viewProjectionFrame_0.Project(vertex);
						if (!(v3.X >= reference))
						{
							reference = v3.X;
						}
						if (!(v3.X <= reference3))
						{
							reference3 = v3.X;
						}
						if (!(v3.Y >= reference2))
						{
							reference2 = v3.Y;
						}
						if (v3.Y > reference4)
						{
							reference4 = v3.Y;
						}
					}
				}
			}
			if (reference > reference3)
			{
				return false;
			}
			return reference2 <= reference4;
		}
	}

	public static string OHcTcqdEKsd(ConnectionModel connectionModel_0, IList<PartSolid> ilist_0, IList<BoltGripInfo> ilist_1, DrawingViewDef drawingViewDef_0, DrawingSheetSettings drawingSheetSettings_0, V2 v2_0, bool bool_0, double double_0)
	{
		ViewProjectionFrame frame = drawingViewDef_0.GetFrame();
		if (!bool_0)
		{
			ConnectionBomBuilder.vkmTTf5hi6r(connectionModel_0, ilist_1, drawingSheetSettings_0.GroupIdenticalPlates, out var dictionary_);
			bool showBomTable = drawingSheetSettings_0.ShowBomTable;
			string k1lhcCLypig = null;
			PartKind partKind = PartKind.Plate;
			double num = 60.0;
			foreach (PartSolid item in ilist_0)
			{
				if (item.Kind != PartKind.Plate && item.Kind != PartKind.Member)
				{
					continue;
				}
				foreach (SolidFace face in item.Faces)
				{
					int count = face.Vertices.Count;
					if (count < 3)
					{
						continue;
					}
					List<V2> list = new List<V2>(count);
					for (int i = 0; i < count; i++)
					{
						list.Add(frame.Project(face.Vertices[i]));
					}
					for (int j = 0; j < count; j++)
					{
						double num2 = Polygon2DUtils.fGVTJNIAcap(v2_0, list[j], list[(j + 1) % count]);
						double num3 = ((item.Kind != PartKind.Plate) ? (num2 + 6.0) : num2);
						if (!(num3 >= num))
						{
							num = num3;
							k1lhcCLypig = item.PartId;
							partKind = item.Kind;
						}
					}
					if (item.Kind == PartKind.Plate && Math.Abs(Polygon2DUtils.n5STJxCdkEP(list)) > 5.0 && Polygon2DUtils.RILTJjwnsS3(list, v2_0) && 12.0 < num)
					{
						num = 12.0;
						k1lhcCLypig = item.PartId;
						partKind = PartKind.Plate;
					}
				}
			}
			if (!string.IsNullOrEmpty(k1lhcCLypig))
			{
				if (partKind != PartKind.Plate)
				{
					if (partKind == PartKind.Member)
					{
						MemberPart memberPart = connectionModel_0.Members.FirstOrDefault((MemberPart x) => x.Id == k1lhcCLypig);
						if (memberPart != null)
						{
							if (showBomTable)
							{
								return memberPart.Name;
							}
							return memberPart.Name + " " + memberPart.ProfileText;
						}
					}
				}
				else
				{
					PlatePart platePart = connectionModel_0.Plates.FirstOrDefault((PlatePart x) => x.Id == k1lhcCLypig);
					if (platePart != null)
					{
						if (!drawingSheetSettings_0.GroupIdenticalPlates || !dictionary_.TryGetValue(platePart.Id, out var value))
						{
							if (showBomTable)
							{
								return platePart.Name;
							}
							return string.Format(CultureInfo.InvariantCulture, "{0} PL{1:0.#}", platePart.Name, platePart.Thickness);
						}
						if (showBomTable)
						{
							return value.Mark;
						}
						return string.Format(CultureInfo.InvariantCulture, "{0} PL{1:0.#}", value.Mark, platePart.Thickness);
					}
				}
			}
			PlatePart platePart2 = connectionModel_0.Plates.FirstOrDefault();
			if (platePart2 == null || !dictionary_.TryGetValue(platePart2.Id, out var value2))
			{
				return "PL1";
			}
			return value2.Mark;
		}
		double num4 = 80.0;
		WeldPart weldPart = null;
		foreach (WeldPart weld in connectionModel_0.Welds)
		{
			V2 v2_1 = frame.Project(weld.Start);
			V2 v2_2 = frame.Project(weld.End);
			double num5 = Polygon2DUtils.fGVTJNIAcap(v2_0, v2_1, v2_2);
			if (num5 < num4)
			{
				num4 = num5;
				weldPart = weld;
			}
		}
		double num6 = weldPart?.Size ?? Math.Max(1.0, double_0);
		if (weldPart != null)
		{
			double num7 = Math.Round((weldPart.End - weldPart.Start).Length / 5.0) * 5.0;
			if (num7 >= 20.0)
			{
				return string.Format(CultureInfo.InvariantCulture, "z{0:0.#} - L{1:0}", num6, num7);
			}
		}
		return string.Format(CultureInfo.InvariantCulture, "z{0:0.#}", num6);
	}

	[CompilerGenerated]
	internal static V2 LeuTcam8lrO(V2 v2_0, V2 v2_1, V2 v2_2)
	{
		V2 v = v2_2 - v2_1;
		double num = v.X * v.X + v.Y * v.Y;
		if (num >= 1E-06)
		{
			double num2 = Math.Max(0.18, Math.Min(0.82, ((v2_0.X - v2_1.X) * v.X + (v2_0.Y - v2_1.Y) * v.Y) / num));
			return v2_1 + v * num2;
		}
		return v2_1;
	}

	internal static bool n9ZTrhrMBahvQttPKEti()
	{
		return ul7IqnrMvHd64ClWlYq8 == null;
	}
}
