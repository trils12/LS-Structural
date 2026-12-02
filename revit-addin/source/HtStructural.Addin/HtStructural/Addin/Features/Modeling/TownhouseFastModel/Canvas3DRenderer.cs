using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Elements;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public static class Canvas3DRenderer
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public double b2CJ0ylJKfg;

		public double GBTJ0S8SU02;

		public double zipJ0WYI52B;

		public double mgQJ08u1lak;

		public double yLdJ05rwy6f;

		public double QTYJ0uwaCis;

		public double L2nJ01Or4CW;

		public double XvXJ07MYD2m;

		public double PnuJ0O9wD6Y;

		public double apoJ0qpHFHb;

		public double GiCJ0gN6m8X;

		public double JsvJ0aZG8YV;

		internal static _003C_003Ec__DisplayClass8_0 MCIpdHfMXrOEbVCnpWgl;

		internal RenderPoint3 Q4UJ0fNZJc9(RenderPoint3 p)
		{
			double num = p.X - b2CJ0ylJKfg;
			double num2 = p.Y - GBTJ0S8SU02;
			double num3 = p.Z - zipJ0WYI52B;
			double num4 = num * mgQJ08u1lak - num2 * yLdJ05rwy6f;
			double num5 = num * yLdJ05rwy6f + num2 * mgQJ08u1lak;
			double num6 = num3;
			double double_ = num4;
			double double_2 = num5 * QTYJ0uwaCis - num6 * L2nJ01Or4CW;
			double double_3 = num5 * L2nJ01Or4CW + num6 * QTYJ0uwaCis;
			return new RenderPoint3(double_, double_2, double_3);
		}

		internal Point PmXJ0IPwXZ8(RenderPoint3 p)
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			return new Point(XvXJ07MYD2m * 0.5 + PnuJ0O9wD6Y + p.X * apoJ0qpHFHb, GiCJ0gN6m8X * 0.5 + JsvJ0aZG8YV - p.Z * apoJ0qpHFHb);
		}

		internal static bool D7oZB8fM0Iu4LSkiv4JZ()
		{
			return MCIpdHfMXrOEbVCnpWgl == null;
		}
	}

	internal static object RQPyb3Q2WufCRYvqgfcw;

	private static RenderVector3 xLslkdjaSyZ(RenderVector3 renderVector3_0, RenderVector3 renderVector3_1)
	{
		return new RenderVector3(renderVector3_0.Y * renderVector3_1.Z - renderVector3_0.Z * renderVector3_1.Y, renderVector3_0.Z * renderVector3_1.X - renderVector3_0.X * renderVector3_1.Z, renderVector3_0.X * renderVector3_1.Y - renderVector3_0.Y * renderVector3_1.X);
	}

	private static double Akrlkp66K6c(RenderVector3 renderVector3_0, RenderVector3 renderVector3_1)
	{
		return renderVector3_0.X * renderVector3_1.X + renderVector3_0.Y * renderVector3_1.Y + renderVector3_0.Z * renderVector3_1.Z;
	}

	private static RenderVector3 K8wlkt4kG4W(RenderVector3 renderVector3_0)
	{
		double length = renderVector3_0.Length;
		if (length >= 1E-06)
		{
			return new RenderVector3(renderVector3_0.X / length, renderVector3_0.Y / length, renderVector3_0.Z / length);
		}
		return new RenderVector3(0.0, 0.0, 1.0);
	}

	public static List<RenderFace> UGKlkzGq2Z0(DraftDocument draftDocument_0, CanvasVisibilityOptions? visibility = null)
	{
		List<RenderFace> list = new List<RenderFace>();
		if (draftDocument_0 != null)
		{
			Dictionary<DraftSectionId, SectionProfile> dictionary = draftDocument_0.Sections.ToDictionary((SectionProfile s) => s.Id);
			List<DraftLevel> list2 = draftDocument_0.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList();
			if (visibility == null || visibility.ShowFoundations)
			{
				Color color_ = Color.FromRgb(100, 116, 139);
				Color color_2 = Color.FromRgb(51, 65, 85);
				foreach (FoundationElement item13 in draftDocument_0.Elements.OfType<FoundationElement>().ToList())
				{
					double double_ = 800.0;
					double double_2 = 800.0;
					double num = 400.0;
					if (item13.SectionProfileId.HasValue && dictionary.TryGetValue(item13.SectionProfileId.Value, out var value))
					{
						double_ = ((value.WidthMm <= 0.0) ? 800.0 : value.WidthMm);
						double_2 = ((value.DepthMm <= 0.0) ? 800.0 : value.DepthMm);
						num = ((value.ThicknessMm <= 0.0) ? 400.0 : value.ThicknessMm);
					}
					if (!draftDocument_0.CJqlgHN2OXp(item13.LevelId, out var a1pAeylq2gKgmJQGorCV_))
					{
						a1pAeylq2gKgmJQGorCV_ = list2.FirstOrDefault();
					}
					double num2 = (a1pAeylq2gKgmJQGorCV_?.ElevationMm ?? 0.0) + item13.BaseOffsetMm;
					double double_3 = num2 - num;
					OytlAVTyAuO(list, item13.Location, double_, double_2, item13.RotationDegrees, double_3, num2, color_, color_2, 0, item13.Id);
				}
			}
			if (visibility == null || visibility.ShowColumns)
			{
				Color color_3 = Color.FromRgb(59, 130, 246);
				Color color_4 = Color.FromRgb(29, 78, 216);
				foreach (ColumnElement fyqJ0HgKpuv in draftDocument_0.Elements.OfType<ColumnElement>().ToList())
				{
					if (!draftDocument_0.CJqlgHN2OXp(fyqJ0HgKpuv.LevelId, out var draftLevel_2))
					{
						continue;
					}
					double num3 = draftLevel_2.ElevationMm + fyqJ0HgKpuv.BaseOffsetMm;
					double num5;
					if (!fyqJ0HgKpuv.TopLevelId.HasValue || !draftDocument_0.CJqlgHN2OXp(fyqJ0HgKpuv.TopLevelId.Value, out var draftLevel_3) || !(draftLevel_3.ElevationMm > draftLevel_2.ElevationMm))
					{
						int num4 = list2.FindIndex((DraftLevel l) => l.Id == fyqJ0HgKpuv.LevelId);
						num5 = ((num4 >= 0 && num4 + 1 < list2.Count) ? list2[num4 + 1].ElevationMm : (num3 + 3600.0)) + fyqJ0HgKpuv.TopOffsetMm;
					}
					else
					{
						num5 = draftLevel_3.ElevationMm + fyqJ0HgKpuv.TopOffsetMm;
					}
					if (!(num5 > num3 + 50.0))
					{
						num5 = num3 + 3600.0;
					}
					double double_4 = 200.0;
					double double_5 = 200.0;
					if (fyqJ0HgKpuv.SectionProfileId.HasValue && dictionary.TryGetValue(fyqJ0HgKpuv.SectionProfileId.Value, out var value2))
					{
						double_4 = ((value2.WidthMm <= 0.0) ? 200.0 : value2.WidthMm);
						double_5 = ((value2.DepthMm <= 0.0) ? 200.0 : value2.DepthMm);
					}
					OytlAVTyAuO(list, fyqJ0HgKpuv.Location, double_4, double_5, fyqJ0HgKpuv.RotationDegrees, num3, num5, color_3, color_4, 1, fyqJ0HgKpuv.Id);
				}
			}
			if (visibility == null || visibility.ShowWalls)
			{
				Color color_5 = Color.FromRgb(168, 85, 247);
				Color color_6 = Color.FromRgb(126, 34, 206);
				foreach (WallElement item14 in draftDocument_0.Elements.OfType<WallElement>().ToList())
				{
					if (draftDocument_0.CJqlgHN2OXp(item14.LevelId, out var draftLevel_4))
					{
						double double_6 = 200.0;
						if (item14.SectionProfileId.HasValue && dictionary.TryGetValue(item14.SectionProfileId.Value, out var value3))
						{
							double_6 = ((value3.WidthMm <= 0.0) ? 200.0 : value3.WidthMm);
						}
						double num6 = draftLevel_4.ElevationMm + item14.BaseOffsetMm;
						double double_7 = num6 + ((item14.UnconnectedHeightMm <= 0.0) ? 3600.0 : item14.UnconnectedHeightMm);
						EXMlAnpKn63(list, item14.CenterLine, double_6, item14.Alignment, num6, double_7, color_5, color_6, 2, item14.Id);
					}
				}
			}
			if (visibility == null || visibility.ShowBeams)
			{
				Color color_7 = Color.FromRgb(249, 115, 22);
				Color color_8 = Color.FromRgb(194, 65, 12);
				foreach (BeamElement item15 in draftDocument_0.Elements.OfType<BeamElement>().ToList())
				{
					if (draftDocument_0.CJqlgHN2OXp(item15.LevelId, out var draftLevel_5))
					{
						double double_8 = 200.0;
						double num7 = 350.0;
						if (item15.SectionProfileId.HasValue && dictionary.TryGetValue(item15.SectionProfileId.Value, out var value4))
						{
							double_8 = ((value4.WidthMm <= 0.0) ? 200.0 : value4.WidthMm);
							num7 = ((value4.DepthMm <= 0.0) ? 350.0 : value4.DepthMm);
						}
						double num8 = draftLevel_5.ElevationMm + item15.BaseOffsetMm;
						double num9 = num8 - num7;
						if (!item15.IsArc || !item15.Arc.HasValue)
						{
							EXMlAnpKn63(list, item15.CenterLine, double_8, item15.Alignment, num9, num8, color_7, color_8, 3, item15.Id);
							continue;
						}
						IReadOnlyList<DraftPoint> ireadOnlyList_ = item15.Arc.Value.dHslgpLvOwG(double_8, item15.Alignment);
						rX7lAHFuhyF(list, ireadOnlyList_, num9, num8, color_7, color_8, 3, item15.Id);
					}
				}
			}
			if (visibility == null || visibility.ShowSlabs)
			{
				Color color_9 = Color.FromArgb(140, 6, 182, 212);
				Color color_10 = Color.FromArgb(170, 14, 116, 144);
				List<SlabElement> list3 = draftDocument_0.Elements.OfType<SlabElement>().ToList();
				List<SlabOpeningElement> source = draftDocument_0.Elements.OfType<SlabOpeningElement>().ToList();
				foreach (SlabElement slab in list3)
				{
					if (!draftDocument_0.CJqlgHN2OXp(slab.LevelId, out var draftLevel_6) || slab.Boundary.Vertices.Count < 3)
					{
						continue;
					}
					double num10 = 100.0;
					if (slab.SectionProfileId.HasValue && dictionary.TryGetValue(slab.SectionProfileId.Value, out var value5))
					{
						num10 = ((value5.ThicknessMm <= 0.0) ? 100.0 : value5.ThicknessMm);
					}
					double cOkJ0M91XKu = draftLevel_6.ElevationMm + slab.BaseOffsetMm;
					double TvHJ09Id5Cy = cOkJ0M91XKu - num10;
					List<SlabOpeningElement> source2 = source.Where((SlabOpeningElement op) =>
					{
						if (!draftDocument_0.CJqlgHN2OXp(op.LevelId, out var draftLevel_9))
						{
							return false;
						}
						double num20 = draftLevel_9.ElevationMm + op.BaseOffsetMm;
						double num22;
						if (!op.TopLevelId.HasValue || !draftDocument_0.CJqlgHN2OXp(op.TopLevelId.Value, out var draftLevel_10) || draftLevel_10.ElevationMm <= draftLevel_9.ElevationMm)
						{
							List<DraftLevel> list10 = draftDocument_0.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList();
							int num21 = list10.FindIndex((DraftLevel l) => l.Id == op.LevelId);
							num22 = ((num21 >= 0 && num21 + 1 < list10.Count) ? list10[num21 + 1].ElevationMm : (num20 + 3600.0)) + op.TopOffsetMm;
						}
						else
						{
							num22 = draftLevel_10.ElevationMm + op.TopOffsetMm;
						}
						if (!(num22 > num20 + 50.0))
						{
							num22 = num20 + 3600.0;
						}
						if (!(cOkJ0M91XKu >= num20 - 200.0) || !(TvHJ09Id5Cy <= num22 + 200.0))
						{
							return false;
						}
						if (op.HostSlabId == slab.Id)
						{
							return true;
						}
						DraftPoint point = new DraftPoint(op.Boundary.Vertices.Average((DraftPoint v) => v.X), op.Boundary.Vertices.Average((DraftPoint v) => v.Y));
						if (slab.Boundary.Contains(point))
						{
							return true;
						}
						if (!op.Boundary.Vertices.Any((DraftPoint v) => slab.Boundary.Contains(v)))
						{
							if (!slab.Boundary.Vertices.Any((DraftPoint v) => op.Boundary.Contains(v)))
							{
								double num23 = op.Boundary.Vertices.Min((DraftPoint v) => v.X);
								double num24 = op.Boundary.Vertices.Max((DraftPoint v) => v.X);
								double num25 = op.Boundary.Vertices.Min((DraftPoint v) => v.Y);
								double num26 = op.Boundary.Vertices.Max((DraftPoint v) => v.Y);
								double num27 = slab.Boundary.Vertices.Min((DraftPoint v) => v.X);
								double num28 = slab.Boundary.Vertices.Max((DraftPoint v) => v.X);
								double num29 = slab.Boundary.Vertices.Min((DraftPoint v) => v.Y);
								double num30 = slab.Boundary.Vertices.Max((DraftPoint v) => v.Y);
								if (num24 < num27 || num23 > num28 || num26 < num29)
								{
									return false;
								}
								return !(num25 > num30);
							}
							return true;
						}
						return true;
					}).ToList();
					double x35J0xaljjR = slab.Boundary.AreaSquareMm;
					if (source2.Any((SlabOpeningElement op) => op.Boundary.AreaSquareMm >= x35J0xaljjR * 0.75))
					{
						continue;
					}
					double XcCJ0mm3fRa = slab.Boundary.Vertices.Min((DraftPoint v) => v.X);
					double dwaJ0j4qyqi = slab.Boundary.Vertices.Max((DraftPoint v) => v.X);
					double n8IJ0NuYCfi = slab.Boundary.Vertices.Min((DraftPoint v) => v.Y);
					double UTrJ0cNPYrh = slab.Boundary.Vertices.Max((DraftPoint v) => v.Y);
					List<SlabOpeningElement> list4 = source2.Where((SlabOpeningElement op) =>
					{
						double num20 = op.Boundary.Vertices.Min((DraftPoint v) => v.X);
						double num21 = op.Boundary.Vertices.Max((DraftPoint v) => v.X);
						double num22 = op.Boundary.Vertices.Min((DraftPoint v) => v.Y);
						double num23 = op.Boundary.Vertices.Max((DraftPoint v) => v.Y);
						return num21 > XcCJ0mm3fRa + 5.0 && !(num20 >= dwaJ0j4qyqi - 5.0) && !(num23 <= n8IJ0NuYCfi + 5.0) && !(num22 >= UTrJ0cNPYrh - 5.0);
					}).ToList();
					if (list4.Count != 0)
					{
						List<double> list5 = new List<double> { XcCJ0mm3fRa, dwaJ0j4qyqi };
						List<double> list6 = new List<double> { n8IJ0NuYCfi, UTrJ0cNPYrh };
						foreach (SlabOpeningElement item16 in list4)
						{
							double item = Math.Max(XcCJ0mm3fRa, Math.Min(dwaJ0j4qyqi, item16.Boundary.Vertices.Min((DraftPoint v) => v.X)));
							double item2 = Math.Max(XcCJ0mm3fRa, Math.Min(dwaJ0j4qyqi, item16.Boundary.Vertices.Max((DraftPoint v) => v.X)));
							double item3 = Math.Max(n8IJ0NuYCfi, Math.Min(UTrJ0cNPYrh, item16.Boundary.Vertices.Min((DraftPoint v) => v.Y)));
							double item4 = Math.Max(n8IJ0NuYCfi, Math.Min(UTrJ0cNPYrh, item16.Boundary.Vertices.Max((DraftPoint v) => v.Y)));
							list5.Add(item);
							list5.Add(item2);
							list6.Add(item3);
							list6.Add(item4);
						}
						List<double> list7 = (from x in list5.Distinct()
							orderby x
							select x).ToList();
						List<double> list8 = (from y in list6.Distinct()
							orderby y
							select y).ToList();
						for (int num11 = 0; num11 < list7.Count - 1; num11++)
						{
							double num12 = list7[num11];
							double num13 = list7[num11 + 1];
							if (!(num13 - num12 >= 10.0))
							{
								continue;
							}
							for (int num14 = 0; num14 < list8.Count - 1; num14++)
							{
								double num15 = list8[num14];
								double num16 = list8[num14 + 1];
								if (num16 - num15 >= 10.0)
								{
									DraftPoint yBdJ0JyMqo4 = new DraftPoint((num12 + num13) * 0.5, (num15 + num16) * 0.5);
									if (slab.Boundary.Contains(yBdJ0JyMqo4) && !list4.Any((SlabOpeningElement op) => op.Boundary.Contains(yBdJ0JyMqo4)))
									{
										DraftPoint[] ireadOnlyList_2 = new DraftPoint[4]
										{
											new DraftPoint(num12, num15),
											new DraftPoint(num13, num15),
											new DraftPoint(num13, num16),
											new DraftPoint(num12, num16)
										};
										rX7lAHFuhyF(list, ireadOnlyList_2, TvHJ09Id5Cy, cOkJ0M91XKu, color_9, color_10, 4, slab.Id);
									}
								}
							}
						}
					}
					else
					{
						rX7lAHFuhyF(list, slab.Boundary.Vertices, TvHJ09Id5Cy, cOkJ0M91XKu, color_9, color_10, 4, slab.Id);
					}
				}
			}
			if (visibility == null || visibility.ShowOpenings)
			{
				Color color_11 = Color.FromArgb(45, 245, 158, 11);
				Color color = Color.FromArgb(220, 217, 119, 6);
				foreach (SlabOpeningElement i7TJ0b91UEI in draftDocument_0.Elements.OfType<SlabOpeningElement>().ToList())
				{
					if (!draftDocument_0.CJqlgHN2OXp(i7TJ0b91UEI.LevelId, out var draftLevel_7) || i7TJ0b91UEI.Boundary.Vertices.Count < 3)
					{
						continue;
					}
					double num17 = draftLevel_7.ElevationMm + i7TJ0b91UEI.BaseOffsetMm;
					double num19;
					if (!i7TJ0b91UEI.TopLevelId.HasValue || !draftDocument_0.CJqlgHN2OXp(i7TJ0b91UEI.TopLevelId.Value, out var draftLevel_8) || !(draftLevel_8.ElevationMm > draftLevel_7.ElevationMm))
					{
						List<DraftLevel> list9 = draftDocument_0.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList();
						int num18 = list9.FindIndex((DraftLevel l) => l.Id == i7TJ0b91UEI.LevelId);
						num19 = ((num18 >= 0 && num18 + 1 < list9.Count) ? list9[num18 + 1].ElevationMm : (num17 + 3600.0)) + i7TJ0b91UEI.TopOffsetMm;
					}
					else
					{
						num19 = draftLevel_8.ElevationMm + i7TJ0b91UEI.TopOffsetMm;
					}
					if (!(num19 > num17 + 50.0))
					{
						num19 = num17 + 3600.0;
					}
					rX7lAHFuhyF(list, i7TJ0b91UEI.Boundary.Vertices, num17, num19, color_11, color, 5, i7TJ0b91UEI.Id);
					if (i7TJ0b91UEI.Boundary.Vertices.Count == 4)
					{
						IReadOnlyList<DraftPoint> vertices = i7TJ0b91UEI.Boundary.Vertices;
						RenderPoint3 item5 = new RenderPoint3(vertices[0].X, vertices[0].Y, num19);
						RenderPoint3 item6 = new RenderPoint3(vertices[1].X, vertices[1].Y, num19);
						RenderPoint3 item7 = new RenderPoint3(vertices[2].X, vertices[2].Y, num19);
						RenderPoint3 item8 = new RenderPoint3(vertices[3].X, vertices[3].Y, num19);
						RenderPoint3 item9 = new RenderPoint3(vertices[0].X, vertices[0].Y, num17);
						RenderPoint3 item10 = new RenderPoint3(vertices[1].X, vertices[1].Y, num17);
						RenderPoint3 item11 = new RenderPoint3(vertices[2].X, vertices[2].Y, num17);
						RenderPoint3 item12 = new RenderPoint3(vertices[3].X, vertices[3].Y, num17);
						Color baseColor = Color.FromArgb(25, 245, 158, 11);
						list.Add(new RenderFace
						{
							ElementId = i7TJ0b91UEI.Id,
							Vertices = new List<RenderPoint3> { item9, item11, item7, item5 },
							BaseColor = baseColor,
							StrokeColor = color,
							RenderLayer = 5
						});
						list.Add(new RenderFace
						{
							ElementId = i7TJ0b91UEI.Id,
							Vertices = new List<RenderPoint3> { item10, item12, item8, item6 },
							BaseColor = baseColor,
							StrokeColor = color,
							RenderLayer = 5
						});
					}
				}
			}
			return list;
		}
		return list;
	}

	private static void OytlAVTyAuO(List<RenderFace> list_0, DraftPoint draftPoint_0, double double_0, double double_1, double double_2, double double_3, double double_4, Color color_0, Color color_1, int int_0, DraftEntityId? nullable_0 = null)
	{
		double num = double_2 * Math.PI / 180.0;
		double NpFJ0hVwjId = Math.Cos(num);
		double nb6J0wBZaWh = Math.Sin(num);
		double num2 = double_0 * 0.5;
		double num3 = double_1 * 0.5;
		DraftPoint[] source = new DraftPoint[4]
		{
			new DraftPoint(0.0 - num2, 0.0 - num3),
			new DraftPoint(num2, 0.0 - num3),
			new DraftPoint(num2, num3),
			new DraftPoint(0.0 - num2, num3)
		};
		List<RenderPoint3> list = source.Select((DraftPoint p) => new RenderPoint3(draftPoint_0.X + p.X * NpFJ0hVwjId - p.Y * nb6J0wBZaWh, draftPoint_0.Y + p.X * nb6J0wBZaWh + p.Y * NpFJ0hVwjId, double_3)).ToList();
		List<RenderPoint3> list2 = source.Select((DraftPoint p) => new RenderPoint3(draftPoint_0.X + p.X * NpFJ0hVwjId - p.Y * nb6J0wBZaWh, draftPoint_0.Y + p.X * nb6J0wBZaWh + p.Y * NpFJ0hVwjId, double_4)).ToList();
		list_0.Add(new RenderFace
		{
			ElementId = nullable_0,
			Vertices = new List<RenderPoint3>
			{
				list2[0],
				list2[1],
				list2[2],
				list2[3]
			},
			BaseColor = color_0,
			StrokeColor = color_1,
			RenderLayer = int_0
		});
		list_0.Add(new RenderFace
		{
			ElementId = nullable_0,
			Vertices = new List<RenderPoint3>
			{
				list[3],
				list[2],
				list[1],
				list[0]
			},
			BaseColor = color_0,
			StrokeColor = color_1,
			RenderLayer = int_0
		});
		for (int num4 = 0; num4 < 4; num4++)
		{
			int index = (num4 + 1) % 4;
			list_0.Add(new RenderFace
			{
				ElementId = nullable_0,
				Vertices = new List<RenderPoint3>
				{
					list[num4],
					list[index],
					list2[index],
					list2[num4]
				},
				BaseColor = color_0,
				StrokeColor = color_1,
				RenderLayer = int_0
			});
		}
	}

	private static void EXMlAnpKn63(List<RenderFace> list_0, DraftSegment draftSegment_0, double double_0, ElementAlignment elementAlignment_0, double double_1, double double_2, Color color_0, Color color_1, int int_0, DraftEntityId? nullable_0 = null)
	{
		DraftVector2 draftVector2 = draftSegment_0.Direction.Mt9lgurumdG();
		DraftVector2 draftVector22 = new DraftVector2(0.0 - draftVector2.Y, draftVector2.X);
		double num = (0.0 - double_0) * 0.5;
		double num2 = double_0 * 0.5;
		if (elementAlignment_0 == ElementAlignment.LeftFace || elementAlignment_0 == ElementAlignment.TopFace)
		{
			num = 0.0;
			num2 = double_0;
		}
		else if (elementAlignment_0 == ElementAlignment.RightFace || elementAlignment_0 == ElementAlignment.BottomFace)
		{
			num = 0.0 - double_0;
			num2 = 0.0;
		}
		DraftPoint draftPoint2 = draftSegment_0.Start + new DraftVector2(draftVector22.X * num, draftVector22.Y * num);
		DraftPoint draftPoint3 = draftSegment_0.End + new DraftVector2(draftVector22.X * num, draftVector22.Y * num);
		DraftPoint draftPoint4 = draftSegment_0.End + new DraftVector2(draftVector22.X * num2, draftVector22.Y * num2);
		DraftPoint draftPoint5 = draftSegment_0.Start + new DraftVector2(draftVector22.X * num2, draftVector22.Y * num2);
		List<RenderPoint3> list = new List<RenderPoint3>
		{
			new RenderPoint3(draftPoint2.X, draftPoint2.Y, double_2),
			new RenderPoint3(draftPoint3.X, draftPoint3.Y, double_2),
			new RenderPoint3(draftPoint4.X, draftPoint4.Y, double_2),
			new RenderPoint3(draftPoint5.X, draftPoint5.Y, double_2)
		};
		List<RenderPoint3> list2 = new List<RenderPoint3>
		{
			new RenderPoint3(draftPoint2.X, draftPoint2.Y, double_1),
			new RenderPoint3(draftPoint3.X, draftPoint3.Y, double_1),
			new RenderPoint3(draftPoint4.X, draftPoint4.Y, double_1),
			new RenderPoint3(draftPoint5.X, draftPoint5.Y, double_1)
		};
		list_0.Add(new RenderFace
		{
			ElementId = nullable_0,
			Vertices = new List<RenderPoint3>
			{
				list[0],
				list[1],
				list[2],
				list[3]
			},
			BaseColor = color_0,
			StrokeColor = color_1,
			RenderLayer = int_0
		});
		list_0.Add(new RenderFace
		{
			ElementId = nullable_0,
			Vertices = new List<RenderPoint3>
			{
				list2[3],
				list2[2],
				list2[1],
				list2[0]
			},
			BaseColor = color_0,
			StrokeColor = color_1,
			RenderLayer = int_0
		});
		for (int i = 0; i < 4; i++)
		{
			int index = (i + 1) % 4;
			list_0.Add(new RenderFace
			{
				ElementId = nullable_0,
				Vertices = new List<RenderPoint3>
				{
					list2[i],
					list2[index],
					list[index],
					list[i]
				},
				BaseColor = color_0,
				StrokeColor = color_1,
				RenderLayer = int_0
			});
		}
	}

	private static bool FjWlAsqNQrX(IReadOnlyList<DraftPoint> ireadOnlyList_0)
	{
		double num = 0.0;
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			DraftPoint draftPoint2 = ireadOnlyList_0[i];
			DraftPoint draftPoint3 = ireadOnlyList_0[(i + 1) % ireadOnlyList_0.Count];
			num += (draftPoint3.X - draftPoint2.X) * (draftPoint3.Y + draftPoint2.Y);
		}
		return num > 0.0;
	}

	private static void rX7lAHFuhyF(List<RenderFace> list_0, IReadOnlyList<DraftPoint> ireadOnlyList_0, double double_0, double double_1, Color color_0, Color color_1, int int_0, DraftEntityId? nullable_0 = null)
	{
		int count = ireadOnlyList_0.Count;
		if (count >= 3)
		{
			List<DraftPoint> source = ((!FjWlAsqNQrX(ireadOnlyList_0)) ? ireadOnlyList_0.ToList() : ireadOnlyList_0.Reverse().ToList());
			List<RenderPoint3> list = source.Select((DraftPoint p) => new RenderPoint3(p.X, p.Y, double_1)).ToList();
			List<RenderPoint3> list2 = source.Select((DraftPoint p) => new RenderPoint3(p.X, p.Y, double_0)).ToList();
			list_0.Add(new RenderFace
			{
				ElementId = nullable_0,
				Vertices = new List<RenderPoint3>(list),
				BaseColor = color_0,
				StrokeColor = color_1,
				RenderLayer = int_0
			});
			List<RenderPoint3> list3 = new List<RenderPoint3>(list2);
			list3.Reverse();
			list_0.Add(new RenderFace
			{
				ElementId = nullable_0,
				Vertices = list3,
				BaseColor = color_0,
				StrokeColor = color_1,
				RenderLayer = int_0
			});
			for (int num = 0; num < count; num++)
			{
				int index = (num + 1) % count;
				list_0.Add(new RenderFace
				{
					ElementId = nullable_0,
					Vertices = new List<RenderPoint3>
					{
						list2[num],
						list2[index],
						list[index],
						list[num]
					},
					BaseColor = color_0,
					StrokeColor = color_1,
					RenderLayer = int_0
				});
			}
		}
	}

	public static void fpUlAUaqZkf(DrawingContext drawingContext_0, DraftDocument draftDocument_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, bool bool_0, CanvasVisibilityOptions? visibility = null, IReadOnlyCollection<DraftEntityId>? selectedIds = null)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0786: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0907: Unknown result type (might be due to invalid IL or missing references)
		//IL_090c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0911: Unknown result type (might be due to invalid IL or missing references)
		//IL_0913: Unknown result type (might be due to invalid IL or missing references)
		//IL_091f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0997: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ace: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1102: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals54 = new _003C_003Ec__DisplayClass8_0();
		CS_0024_003C_003E8__locals54.XvXJ07MYD2m = double_0;
		CS_0024_003C_003E8__locals54.PnuJ0O9wD6Y = double_5;
		CS_0024_003C_003E8__locals54.GiCJ0gN6m8X = double_1;
		CS_0024_003C_003E8__locals54.JsvJ0aZG8YV = double_6;
		Brush brush = new SolidColorBrush((!bool_0) ? Colors.White : Color.FromRgb(24, 24, 30));
		drawingContext_0.DrawRectangle(brush, null, new Rect(0.0, 0.0, Math.Max(100.0, CS_0024_003C_003E8__locals54.XvXJ07MYD2m), Math.Max(100.0, CS_0024_003C_003E8__locals54.GiCJ0gN6m8X)));
		if (draftDocument_0 == null)
		{
			return;
		}
		List<RenderFace> list = UGKlkzGq2Z0(draftDocument_0, visibility);
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MinValue;
		double num6 = double.MinValue;
		if (list.Count <= 0)
		{
			num = -3000.0;
			num4 = 3000.0;
			num2 = -3000.0;
			num5 = 3000.0;
			num3 = 0.0;
			num6 = 7000.0;
		}
		else
		{
			foreach (RenderFace item in list)
			{
				foreach (RenderPoint3 vertex in item.Vertices)
				{
					num = Math.Min(num, vertex.X);
					num2 = Math.Min(num2, vertex.Y);
					num3 = Math.Min(num3, vertex.Z);
					num4 = Math.Max(num4, vertex.X);
					num5 = Math.Max(num5, vertex.Y);
					num6 = Math.Max(num6, vertex.Z);
				}
			}
		}
		CS_0024_003C_003E8__locals54.b2CJ0ylJKfg = (num + num4) * 0.5;
		CS_0024_003C_003E8__locals54.GBTJ0S8SU02 = (num2 + num5) * 0.5;
		CS_0024_003C_003E8__locals54.zipJ0WYI52B = (num3 + num6) * 0.5;
		double val = Math.Max(1000.0, num4 - num);
		double val2 = Math.Max(1000.0, num5 - num2);
		double val3 = Math.Max(1000.0, num6 - num3);
		double num7 = Math.Max(val, Math.Max(val2, val3));
		double num8 = Math.Min(CS_0024_003C_003E8__locals54.XvXJ07MYD2m, CS_0024_003C_003E8__locals54.GiCJ0gN6m8X) * 0.65 / num7;
		CS_0024_003C_003E8__locals54.apoJ0qpHFHb = num8 * double_4;
		double num9 = double_2 * Math.PI / 180.0;
		double num10 = double_3 * Math.PI / 180.0;
		CS_0024_003C_003E8__locals54.mgQJ08u1lak = Math.Cos(num9);
		CS_0024_003C_003E8__locals54.yLdJ05rwy6f = Math.Sin(num9);
		CS_0024_003C_003E8__locals54.QTYJ0uwaCis = Math.Cos(num10);
		CS_0024_003C_003E8__locals54.L2nJ01Or4CW = Math.Sin(num10);
		RenderVector3 kKIKExlkS5FsoI0i5pKh_ = K8wlkt4kG4W(new RenderVector3(0.4, -0.6, 0.7));
		foreach (RenderFace item2 in list)
		{
			item2.TransformedVertices = item2.Vertices.Select((RenderPoint3 p) =>
			{
				double num20 = p.X - CS_0024_003C_003E8__locals54.b2CJ0ylJKfg;
				double num21 = p.Y - CS_0024_003C_003E8__locals54.GBTJ0S8SU02;
				double num22 = p.Z - CS_0024_003C_003E8__locals54.zipJ0WYI52B;
				double num23 = num20 * CS_0024_003C_003E8__locals54.mgQJ08u1lak - num21 * CS_0024_003C_003E8__locals54.yLdJ05rwy6f;
				double num24 = num20 * CS_0024_003C_003E8__locals54.yLdJ05rwy6f + num21 * CS_0024_003C_003E8__locals54.mgQJ08u1lak;
				double num25 = num22;
				double double_7 = num23;
				double double_8 = num24 * CS_0024_003C_003E8__locals54.QTYJ0uwaCis - num25 * CS_0024_003C_003E8__locals54.L2nJ01Or4CW;
				double double_9 = num24 * CS_0024_003C_003E8__locals54.L2nJ01Or4CW + num25 * CS_0024_003C_003E8__locals54.QTYJ0uwaCis;
				return new RenderPoint3(double_7, double_8, double_9);
			}).ToList();
			item2.AvgZ = item2.TransformedVertices.Average((RenderPoint3 v) => v.Y);
			if (item2.Vertices.Count < 3)
			{
				item2.ShadedColor = item2.BaseColor;
				item2.IsVisible = true;
				continue;
			}
			RenderPoint3 renderPoint3 = item2.Vertices[0];
			RenderPoint3 renderPoint32 = item2.Vertices[1];
			RenderPoint3 renderPoint33 = item2.Vertices[2];
			RenderVector3 renderVector3_2 = new RenderVector3(renderPoint32.X - renderPoint3.X, renderPoint32.Y - renderPoint3.Y, renderPoint32.Z - renderPoint3.Z);
			RenderVector3 renderVector3_3 = new RenderVector3(renderPoint33.X - renderPoint3.X, renderPoint33.Y - renderPoint3.Y, renderPoint33.Z - renderPoint3.Z);
			double val4 = Akrlkp66K6c(K8wlkt4kG4W(xLslkdjaSyZ(renderVector3_2, renderVector3_3)), kKIKExlkS5FsoI0i5pKh_);
			double num11 = 0.58 + 0.42 * Math.Max(0.0, val4);
			double val5 = (double)(int)item2.BaseColor.R * num11;
			double val6 = (double)(int)item2.BaseColor.G * num11;
			double val7 = (double)(int)item2.BaseColor.B * num11;
			item2.ShadedColor = Color.FromArgb(item2.BaseColor.A, (byte)Math.Min(255.0, val5), (byte)Math.Min(255.0, val6), (byte)Math.Min(255.0, val7));
			RenderPoint3 renderPoint34 = item2.TransformedVertices[0];
			RenderPoint3 renderPoint35 = item2.TransformedVertices[1];
			RenderPoint3 renderPoint36 = item2.TransformedVertices[2];
			RenderVector3 renderVector3_4 = new RenderVector3(renderPoint35.X - renderPoint34.X, renderPoint35.Y - renderPoint34.Y, renderPoint35.Z - renderPoint34.Z);
			RenderVector3 renderVector3_5 = new RenderVector3(renderPoint36.X - renderPoint34.X, renderPoint36.Y - renderPoint34.Y, renderPoint36.Z - renderPoint34.Z);
			item2.IsVisible = xLslkdjaSyZ(renderVector3_4, renderVector3_5).Y <= 0.001;
		}
		Pen pen = new Pen(new SolidColorBrush((!bool_0) ? Color.FromArgb(40, 0, 0, 0) : Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 1.0);
		((Freezable)pen).Freeze();
		double num12 = Math.Floor(num / 1000.0) * 1000.0 - 2000.0;
		double num13 = Math.Ceiling(num4 / 1000.0) * 1000.0 + 2000.0;
		double num14 = Math.Floor(num2 / 1000.0) * 1000.0 - 2000.0;
		double num15 = Math.Ceiling(num5 / 1000.0) * 1000.0 + 2000.0;
		for (double num16 = num12; num16 <= num13; num16 += 1000.0)
		{
			Point point = CS_0024_003C_003E8__locals54.PmXJ0IPwXZ8(CS_0024_003C_003E8__locals54.Q4UJ0fNZJc9(new RenderPoint3(num16, num14, 0.0)));
			Point point2 = CS_0024_003C_003E8__locals54.PmXJ0IPwXZ8(CS_0024_003C_003E8__locals54.Q4UJ0fNZJc9(new RenderPoint3(num16, num15, 0.0)));
			drawingContext_0.DrawLine(pen, point, point2);
		}
		for (double num17 = num14; num17 <= num15; num17 += 1000.0)
		{
			Point point3 = CS_0024_003C_003E8__locals54.PmXJ0IPwXZ8(CS_0024_003C_003E8__locals54.Q4UJ0fNZJc9(new RenderPoint3(num12, num17, 0.0)));
			Point point4 = CS_0024_003C_003E8__locals54.PmXJ0IPwXZ8(CS_0024_003C_003E8__locals54.Q4UJ0fNZJc9(new RenderPoint3(num13, num17, 0.0)));
			drawingContext_0.DrawLine(pen, point3, point4);
		}
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(59, 130, 246)), 1.2)
		{
			DashStyle = new DashStyle(new DoubleCollection { 4.0, 3.0 }, 0.0)
		};
		((Freezable)pen2).Freeze();
		Brush brush2 = new SolidColorBrush((!bool_0) ? Colors.White : Color.FromRgb(30, 41, 59));
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(59, 130, 246)), 1.5);
		Brush foreground = new SolidColorBrush((!bool_0) ? Color.FromRgb(15, 23, 42) : Colors.White);
		Typeface typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		foreach (DraftGrid item3 in draftDocument_0.Grids.Where((DraftGrid g) => g.Axis == GridAxis.X))
		{
			Point val8 = CS_0024_003C_003E8__locals54.PmXJ0IPwXZ8(CS_0024_003C_003E8__locals54.Q4UJ0fNZJc9(new RenderPoint3(item3.PositionMm, num14 - 800.0, 0.0)));
			Point point5 = CS_0024_003C_003E8__locals54.PmXJ0IPwXZ8(CS_0024_003C_003E8__locals54.Q4UJ0fNZJc9(new RenderPoint3(item3.PositionMm, num15 + 800.0, 0.0)));
			drawingContext_0.DrawLine(pen2, val8, point5);
			drawingContext_0.DrawEllipse(brush2, pen3, val8, 10.0, 10.0);
			FormattedText formattedText = new FormattedText(item3.Name, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.0, foreground, 1.0);
			drawingContext_0.DrawText(formattedText, new Point(val8.X - formattedText.Width * 0.5, val8.Y - formattedText.Height * 0.5));
		}
		foreach (DraftGrid item4 in draftDocument_0.Grids.Where((DraftGrid g) => g.Axis == GridAxis.Y))
		{
			Point val9 = CS_0024_003C_003E8__locals54.PmXJ0IPwXZ8(CS_0024_003C_003E8__locals54.Q4UJ0fNZJc9(new RenderPoint3(num12 - 800.0, item4.PositionMm, 0.0)));
			Point point6 = CS_0024_003C_003E8__locals54.PmXJ0IPwXZ8(CS_0024_003C_003E8__locals54.Q4UJ0fNZJc9(new RenderPoint3(num13 + 800.0, item4.PositionMm, 0.0)));
			drawingContext_0.DrawLine(pen2, val9, point6);
			drawingContext_0.DrawEllipse(brush2, pen3, val9, 10.0, 10.0);
			FormattedText formattedText2 = new FormattedText(item4.Name, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.0, foreground, 1.0);
			drawingContext_0.DrawText(formattedText2, new Point(val9.X - formattedText2.Width * 0.5, val9.Y - formattedText2.Height * 0.5));
		}
		List<RenderFace> list2 = (from f in list
			where f.IsVisible
			orderby (f.BaseColor.A >= 250) ? 1 : 0 descending, f.AvgZ descending, f.RenderLayer
			select f).ToList();
		Brush brush3 = new SolidColorBrush(Color.FromArgb(200, 14, 165, 233));
		Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 2.0)
		{
			LineJoin = PenLineJoin.Round,
			StartLineCap = PenLineCap.Round,
			EndLineCap = PenLineCap.Round
		};
		((Freezable)pen4).Freeze();
		foreach (RenderFace item5 in list2)
		{
			if (item5.TransformedVertices.Count < 3)
			{
				continue;
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				Point startPoint = CS_0024_003C_003E8__locals54.PmXJ0IPwXZ8(item5.TransformedVertices[0]);
				streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
				List<Point> list3 = new List<Point>();
				for (int num18 = 1; num18 < item5.TransformedVertices.Count; num18++)
				{
					list3.Add(CS_0024_003C_003E8__locals54.PmXJ0IPwXZ8(item5.TransformedVertices[num18]));
				}
				streamGeometryContext.PolyLineTo(list3, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			int num19;
			object obj;
			if (!item5.ElementId.HasValue || selectedIds == null)
			{
				num19 = 0;
			}
			else
			{
				num19 = (selectedIds.Contains(item5.ElementId.Value) ? 1 : 0);
				if (num19 != 0)
				{
					obj = brush3;
					goto IL_0c6b;
				}
			}
			obj = new SolidColorBrush(item5.ShadedColor);
			goto IL_0c6b;
			IL_0c6b:
			Brush brush4 = (Brush)obj;
			Pen pen5 = ((num19 == 0) ? new Pen(new SolidColorBrush(item5.StrokeColor), 0.8)
			{
				LineJoin = PenLineJoin.Round,
				StartLineCap = PenLineCap.Round,
				EndLineCap = PenLineCap.Round
			} : pen4);
			drawingContext_0.DrawGeometry(brush4, pen5, streamGeometry);
		}
		List<DraftLevel> list4 = draftDocument_0.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList();
		Pen pen6 = new Pen(new SolidColorBrush(Color.FromArgb(80, 59, 130, 246)), 1.0)
		{
			DashStyle = new DashStyle(new DoubleCollection { 3.0, 3.0 }, 0.0)
		};
		((Freezable)pen6).Freeze();
		foreach (DraftLevel item6 in list4)
		{
			Point val10 = CS_0024_003C_003E8__locals54.PmXJ0IPwXZ8(CS_0024_003C_003E8__locals54.Q4UJ0fNZJc9(new RenderPoint3(num - 400.0, num2 - 400.0, item6.ElevationMm)));
			Point val11 = CS_0024_003C_003E8__locals54.PmXJ0IPwXZ8(CS_0024_003C_003E8__locals54.Q4UJ0fNZJc9(new RenderPoint3(num4 + 400.0, num2 - 400.0, item6.ElevationMm)));
			Point val12 = CS_0024_003C_003E8__locals54.PmXJ0IPwXZ8(CS_0024_003C_003E8__locals54.Q4UJ0fNZJc9(new RenderPoint3(num4 + 400.0, num5 + 400.0, item6.ElevationMm)));
			Point val13 = CS_0024_003C_003E8__locals54.PmXJ0IPwXZ8(CS_0024_003C_003E8__locals54.Q4UJ0fNZJc9(new RenderPoint3(num - 400.0, num5 + 400.0, item6.ElevationMm)));
			drawingContext_0.DrawLine(pen6, val10, val11);
			drawingContext_0.DrawLine(pen6, val11, val12);
			drawingContext_0.DrawLine(pen6, val12, val13);
			drawingContext_0.DrawLine(pen6, val13, val10);
			string text = ((item6.ElevationMm < 0.0) ? "" : "+") + (item6.ElevationMm / 1000.0).ToString("0.000", CultureInfo.InvariantCulture);
			FormattedText formattedText3 = new FormattedText(item6.Name + " (" + text + ")", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.0, new SolidColorBrush(Color.FromRgb(59, 130, 246)), 1.0);
			drawingContext_0.DrawText(formattedText3, new Point(val10.X + 4.0, val10.Y - formattedText3.Height));
		}
		LPvlAepBMox(drawingContext_0, new Point(36.0, CS_0024_003C_003E8__locals54.GiCJ0gN6m8X - 48.0), double_2, double_3, bool_0);
		Typeface typeface2 = new Typeface(new FontFamily("Segoe UI"), FontStyles.Italic, FontWeights.Normal, FontStretches.Normal);
		FormattedText formattedText4 = new FormattedText("Shift + Chuột giữa (hoặc Chuột phải): Xoay 3D | Chuột giữa: Di chuyển | Chuột trái: Chọn / Quét chọn | Lăn chuột: Phóng to/nhỏ", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 10.0, new SolidColorBrush((!bool_0) ? Color.FromRgb(100, 116, 139) : Color.FromRgb(148, 163, 184)), 1.0);
		drawingContext_0.DrawText(formattedText4, new Point(14.0, 38.0));
	}

	public static HashSet<DraftEntityId> h9FlALRVxTV(Rect rect_0, DraftDocument draftDocument_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, CanvasVisibilityOptions? visibility = null)
	{
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		HashSet<DraftEntityId> hashSet = new HashSet<DraftEntityId>();
		double YtSJ0KMQ7G8;
		double zanJ0EdS2ng;
		double VaPJ04Rnhs2;
		double aqDJ0pyjclh;
		double RWFJ0osG8ZE;
		double rXaJ0kLSma2;
		double LWjJ0Ak0A10;
		double N3TJ0F54tbx;
		if (draftDocument_0 != null)
		{
			List<RenderFace> list = UGKlkzGq2Z0(draftDocument_0, visibility);
			if (list.Count != 0)
			{
				double num = double.MaxValue;
				double num2 = double.MaxValue;
				double num3 = double.MaxValue;
				double num4 = double.MinValue;
				double num5 = double.MinValue;
				double num6 = double.MinValue;
				foreach (RenderFace item in list)
				{
					foreach (RenderPoint3 vertex in item.Vertices)
					{
						num = Math.Min(num, vertex.X);
						num2 = Math.Min(num2, vertex.Y);
						num3 = Math.Min(num3, vertex.Z);
						num4 = Math.Max(num4, vertex.X);
						num5 = Math.Max(num5, vertex.Y);
						num6 = Math.Max(num6, vertex.Z);
					}
				}
				YtSJ0KMQ7G8 = (num + num4) * 0.5;
				zanJ0EdS2ng = (num2 + num5) * 0.5;
				VaPJ04Rnhs2 = (num3 + num6) * 0.5;
				double val = Math.Max(1000.0, num4 - num);
				double val2 = Math.Max(1000.0, num5 - num2);
				double val3 = Math.Max(1000.0, num6 - num3);
				double num7 = Math.Max(val, Math.Max(val2, val3));
				double num8 = Math.Min(double_0, double_1) * 0.65 / num7;
				aqDJ0pyjclh = num8 * double_4;
				double num9 = double_2 * Math.PI / 180.0;
				double num10 = double_3 * Math.PI / 180.0;
				RWFJ0osG8ZE = Math.Cos(num9);
				rXaJ0kLSma2 = Math.Sin(num9);
				LWjJ0Ak0A10 = Math.Cos(num10);
				N3TJ0F54tbx = Math.Sin(num10);
				{
					foreach (RenderFace item2 in list)
					{
						if (!item2.ElementId.HasValue || item2.Vertices.Count == 0)
						{
							continue;
						}
						bool flag = false;
						foreach (RenderPoint3 vertex2 in item2.Vertices)
						{
							Point val4 = SLplAMXnnEZ(BaxlAlMHYFw(vertex2));
							if (rect_0.Contains(val4))
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							hashSet.Add(item2.ElementId.Value);
						}
					}
					return hashSet;
				}
			}
			return hashSet;
		}
		return hashSet;
		RenderPoint3 BaxlAlMHYFw(RenderPoint3 renderPoint3_0)
		{
			double num11 = renderPoint3_0.X - YtSJ0KMQ7G8;
			double num12 = renderPoint3_0.Y - zanJ0EdS2ng;
			double num13 = renderPoint3_0.Z - VaPJ04Rnhs2;
			double num14 = num11 * RWFJ0osG8ZE - num12 * rXaJ0kLSma2;
			double num15 = num11 * rXaJ0kLSma2 + num12 * RWFJ0osG8ZE;
			double num16 = num13;
			double double_7 = num14;
			double double_8 = num15 * LWjJ0Ak0A10 - num16 * N3TJ0F54tbx;
			double double_9 = num15 * N3TJ0F54tbx + num16 * LWjJ0Ak0A10;
			return new RenderPoint3(double_7, double_8, double_9);
		}
		Point SLplAMXnnEZ(RenderPoint3 renderPoint3_0)
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			return new Point(double_0 * 0.5 + double_5 + renderPoint3_0.X * aqDJ0pyjclh, double_1 * 0.5 + double_6 - renderPoint3_0.Z * aqDJ0pyjclh);
		}
	}

	public static DraftEntityId? h8ClACuN931(Point point_0, DraftDocument draftDocument_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, CanvasVisibilityOptions? visibility = null)
	{
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		if (draftDocument_0 != null)
		{
			List<RenderFace> list = UGKlkzGq2Z0(draftDocument_0, visibility);
			if (list.Count != 0)
			{
				double num = double.MaxValue;
				double num2 = double.MaxValue;
				double num3 = double.MaxValue;
				double num4 = double.MinValue;
				double num5 = double.MinValue;
				double num6 = double.MinValue;
				foreach (RenderFace item in list)
				{
					foreach (RenderPoint3 vertex in item.Vertices)
					{
						num = Math.Min(num, vertex.X);
						num2 = Math.Min(num2, vertex.Y);
						num3 = Math.Min(num3, vertex.Z);
						num4 = Math.Max(num4, vertex.X);
						num5 = Math.Max(num5, vertex.Y);
						num6 = Math.Max(num6, vertex.Z);
					}
				}
				double wwnJXuD0iu9 = (num + num4) * 0.5;
				double rmOJX1eAtKD = (num2 + num5) * 0.5;
				double GUyJX72hQQM = (num3 + num6) * 0.5;
				double val = Math.Max(1000.0, num4 - num);
				double val2 = Math.Max(1000.0, num5 - num2);
				double val3 = Math.Max(1000.0, num6 - num3);
				double num7 = Math.Max(val, Math.Max(val2, val3));
				double num8 = Math.Min(double_0, double_1) * 0.65 / num7;
				double taUJX4lv9Gw = num8 * double_4;
				double num9 = double_2 * Math.PI / 180.0;
				double num10 = double_3 * Math.PI / 180.0;
				double C0cJXOtQO3l = Math.Cos(num9);
				double uotJXqDdiFS = Math.Sin(num9);
				double UV3JXg4eehr = Math.Cos(num10);
				double biKJXa6imOI = Math.Sin(num10);
				foreach (RenderFace item2 in list)
				{
					item2.TransformedVertices = item2.Vertices.Select((RenderPoint3 p) =>
					{
						double num11 = p.X - wwnJXuD0iu9;
						double num12 = p.Y - rmOJX1eAtKD;
						double num13 = p.Z - GUyJX72hQQM;
						double num14 = num11 * C0cJXOtQO3l - num12 * uotJXqDdiFS;
						double num15 = num11 * uotJXqDdiFS + num12 * C0cJXOtQO3l;
						double num16 = num13;
						double double_7 = num14;
						double double_8 = num15 * UV3JXg4eehr - num16 * biKJXa6imOI;
						double double_9 = num15 * biKJXa6imOI + num16 * UV3JXg4eehr;
						return new RenderPoint3(double_7, double_8, double_9);
					}).ToList();
					item2.AvgZ = item2.TransformedVertices.Average((RenderPoint3 v) => v.Y);
					if (item2.TransformedVertices.Count < 3)
					{
						item2.IsVisible = true;
						continue;
					}
					RenderPoint3 renderPoint3 = item2.TransformedVertices[0];
					RenderPoint3 renderPoint32 = item2.TransformedVertices[1];
					RenderPoint3 renderPoint33 = item2.TransformedVertices[2];
					RenderVector3 kKIKExlkS5FsoI0i5pKh_ = new RenderVector3(renderPoint32.X - renderPoint3.X, renderPoint32.Y - renderPoint3.Y, renderPoint32.Z - renderPoint3.Z);
					RenderVector3 renderVector3_2 = new RenderVector3(renderPoint33.X - renderPoint3.X, renderPoint33.Y - renderPoint3.Y, renderPoint33.Z - renderPoint3.Z);
					item2.IsVisible = xLslkdjaSyZ(kKIKExlkS5FsoI0i5pKh_, renderVector3_2).Y <= 0.001;
				}
				foreach (RenderFace item3 in (from f in list
					where f.IsVisible && f.ElementId.HasValue && f.TransformedVertices.Count >= 3
					orderby f.AvgZ
					select f).ToList())
				{
					List<Point> ireadOnlyList_ = ((IEnumerable<RenderPoint3>)item3.TransformedVertices).Select((Func<RenderPoint3, Point>)((RenderPoint3 p) =>
					{
						//IL_004c: Unknown result type (might be due to invalid IL or missing references)
						return new Point(double_0 * 0.5 + double_5 + p.X * taUJX4lv9Gw, double_1 * 0.5 + double_6 - p.Z * taUJX4lv9Gw);
					})).ToList();
					if (GGTlAiE54kx(point_0, ireadOnlyList_))
					{
						return item3.ElementId;
					}
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private static bool GGTlAiE54kx(Point point_0, IReadOnlyList<Point> ireadOnlyList_0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		int count = ireadOnlyList_0.Count;
		int num = 0;
		int index = count - 1;
		while (num < count)
		{
			Point val = ireadOnlyList_0[num];
			bool flag2 = val.Y > point_0.Y;
			val = ireadOnlyList_0[index];
			if (flag2 != val.Y > point_0.Y)
			{
				double x = point_0.X;
				val = ireadOnlyList_0[index];
				double x2 = val.X;
				val = ireadOnlyList_0[num];
				double num2 = x2 - val.X;
				double y = point_0.Y;
				val = ireadOnlyList_0[num];
				double num3 = num2 * (y - val.Y);
				val = ireadOnlyList_0[index];
				double y2 = val.Y;
				val = ireadOnlyList_0[num];
				double num4 = num3 / (y2 - val.Y);
				val = ireadOnlyList_0[num];
				if (x < num4 + val.X)
				{
					flag = !flag;
				}
			}
			index = num++;
		}
		return flag;
	}

	private static void LPvlAepBMox(DrawingContext drawingContext_0, Point point_0, double double_0, double double_1, bool bool_0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		double baPJXtT3381 = 28.0;
		double num = double_0 * Math.PI / 180.0;
		double num2 = double_1 * Math.PI / 180.0;
		double r1lJXAKs8Jg = Math.Cos(num);
		double Tj4JXF33iYC = Math.Sin(num);
		double mwnJXdEALwQ = Math.Cos(num2);
		double kDKJXYVZf4f = Math.Sin(num2);
		Point val = aP7lA9pLtM2(1.0, 0.0, 0.0);
		Point val2 = aP7lA9pLtM2(0.0, 1.0, 0.0);
		Point val3 = aP7lA9pLtM2(0.0, 0.0, 1.0);
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(239, 68, 68)), 2.0);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(16, 185, 129)), 2.0);
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(59, 130, 246)), 2.0);
		drawingContext_0.DrawLine(pen, point_0, val);
		drawingContext_0.DrawLine(pen2, point_0, val2);
		drawingContext_0.DrawLine(pen3, point_0, val3);
		Typeface YeQJXzyhx4H = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		AhtlAxt2UV7(val, "X", pen.Brush);
		AhtlAxt2UV7(val2, "Y", pen2.Brush);
		AhtlAxt2UV7(val3, "Z", pen3.Brush);
		void AhtlAxt2UV7(Point val4, string string_0, Brush brush_0)
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			FormattedText formattedText = new FormattedText(string_0, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, YeQJXzyhx4H, 9.5, brush_0, 1.0);
			drawingContext_0.DrawText(formattedText, new Point(val4.X - formattedText.Width * 0.5, val4.Y - formattedText.Height * 0.5));
		}
		Point aP7lA9pLtM2(double num4, double num5, double num7)
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			double num3 = num4 * r1lJXAKs8Jg - num5 * Tj4JXF33iYC;
			double num6 = (num4 * Tj4JXF33iYC + num5 * r1lJXAKs8Jg) * kDKJXYVZf4f + num7 * mwnJXdEALwQ;
			return new Point(point_0.X + num3 * baPJXtT3381, point_0.Y - num6 * baPJXtT3381);
		}
	}

	internal static bool kJ8pvqQ2851p2eFQ4qes()
	{
		return RQPyb3Q2WufCRYvqgfcw == null;
	}
}
