using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Import;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Canvas.Rendering;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Canvas.Snapping;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CanvasSnapEngine
{
	private readonly struct GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind canvasSnapKind_1, DraftPoint draftPoint_1, string string_1 = "")
	{
		[CompilerGenerated]
		private readonly CanvasSnapKind vPlJXcLZGaF = canvasSnapKind_1;

		[CompilerGenerated]
		private readonly DraftPoint dxaJXTapn91 = draftPoint_1;

		[CompilerGenerated]
		private readonly string JySJX3LTpa0 = string_1;

		private static object PUHWO9flBGFabg0wxF07;

		public CanvasSnapKind Kind
		{
			[CompilerGenerated]
			get
			{
				return vPlJXcLZGaF;
			}
		}

		public DraftPoint Point
		{
			[CompilerGenerated]
			get
			{
				return dxaJXTapn91;
			}
		}

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return JySJX3LTpa0;
			}
		}

		internal static bool VSgxq9flG0B7X8Cl9nre()
		{
			return PUHWO9flBGFabg0wxF07 == null;
		}
	}

	private readonly CanvasScene z1Slova3mEV;

	private readonly CanvasSpatialIndex cZhloBs9Lao;

	private readonly List<(double, double, double, double, UnderlayOutline)> R71loGcZE0f = new List<(double, double, double, double, UnderlayOutline)>();

	internal static object T6E7b9Q2U5JWr2TpcFtG;

	public CanvasSnapEngine(CanvasScene canvasScene_1, CanvasSpatialIndex canvasSpatialIndex_1)
	{
		z1Slova3mEV = canvasScene_1 ?? throw new ArgumentNullException("snapshot");
		cZhloBs9Lao = canvasSpatialIndex_1 ?? throw new ArgumentNullException("index");
		tpJloxtdpNe();
	}

	private void tpJloxtdpNe()
	{
		LinkUnderlayData underlayData = z1Slova3mEV.UnderlayData;
		if (underlayData == null)
		{
			return;
		}
		foreach (UnderlayOutline outline in underlayData.Outlines)
		{
			if (outline.Points.Count < 2)
			{
				continue;
			}
			double num = double.MaxValue;
			double num2 = double.MaxValue;
			double num3 = double.MinValue;
			double num4 = double.MinValue;
			foreach (DraftPoint point in outline.Points)
			{
				num = Math.Min(num, point.X);
				num2 = Math.Min(num2, point.Y);
				num3 = Math.Max(num3, point.X);
				num4 = Math.Max(num4, point.Y);
			}
			R71loGcZE0f.Add((num, num2, num3, num4, outline));
		}
	}

	public SnapResult? XbAlomhWlLB(ScreenPoint screenPoint_0, CanvasViewport transform, SnapOptions? snapOptions_0 = null, DraftPoint? nullable_0 = null, CanvasVisibilityOptions? canvasVisibilityOptions_0 = null, DraftEntityId? nullable_1 = null)
	{
		if (transform != null)
		{
			snapOptions_0 = snapOptions_0 ?? new SnapOptions();
			if (snapOptions_0.SnapEnabled || snapOptions_0.Ortho)
			{
				if (snapOptions_0.TolerancePixels > 0.0)
				{
					DraftPoint draftPoint2 = transform.a4PlA7NOSCO(screenPoint_0);
					double num = snapOptions_0.TolerancePixels / transform.Scale;
					DraftBounds ttgwUOlArLKfEsVgoBqG_ = new DraftBounds(draftPoint2.X, draftPoint2.Y, draftPoint2.X, draftPoint2.Y).c1ulA0NWyau(num);
					List<GxhxTqJXNrJOjSOprZ6C> list = new List<GxhxTqJXNrJOjSOprZ6C>();
					if (snapOptions_0.SnapEnabled)
					{
						IReadOnlyList<CanvasPrimitive> readOnlyList = cZhloBs9Lao.D2Jl41LfoLR(ttgwUOlArLKfEsVgoBqG_);
						List<CanvasPrimitive> list2 = new List<CanvasPrimitive>();
						foreach (CanvasPrimitive item in readOnlyList)
						{
							if (item.Kind == CanvasPrimitiveKind.Grid || (nullable_1.HasValue && item.Id == nullable_1.Value) || (canvasVisibilityOptions_0 != null && !canvasVisibilityOptions_0.IsVisible(item.Kind)))
							{
								continue;
							}
							if (item.Kind == CanvasPrimitiveKind.Column || item.Kind == CanvasPrimitiveKind.Foundation)
							{
								string text = ((item.Kind != CanvasPrimitiveKind.Column) ? "móng" : "cột");
								if (item.Points.Count > 0 && snapOptions_0.Centers)
								{
									list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Center, item.Points[0], "Tâm " + text));
								}
								IReadOnlyList<DraftPoint> readOnlyList2 = item.Footprint ?? ((item.Points.Count < 4) ? null : item.Points);
								if (readOnlyList2 == null || readOnlyList2.Count < 3)
								{
									continue;
								}
								for (int i = 0; i < readOnlyList2.Count; i++)
								{
									DraftPoint loI0k5lg2Z3RJo5lEPGj_ = readOnlyList2[i];
									DraftPoint draftPoint_2 = readOnlyList2[(i + 1) % readOnlyList2.Count];
									if (snapOptions_0.Corners || snapOptions_0.Endpoints)
									{
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Corner, loI0k5lg2Z3RJo5lEPGj_, "Góc " + text));
									}
									if (snapOptions_0.Midpoints)
									{
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Midpoint, new DraftSegment(loI0k5lg2Z3RJo5lEPGj_, draftPoint_2).Midpoint(), "Mép " + text + " (giữa)"));
									}
									if (snapOptions_0.Edges)
									{
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Edge, new DraftSegment(loI0k5lg2Z3RJo5lEPGj_, draftPoint_2).p46lgaOtppR(draftPoint2), "Trên mép " + text));
									}
									if (snapOptions_0.Perpendicular && nullable_0.HasValue)
									{
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Perpendicular, new DraftSegment(loI0k5lg2Z3RJo5lEPGj_, draftPoint_2).p46lgaOtppR(nullable_0.Value), "Vuông góc mép " + text));
									}
								}
							}
							else if (item.Kind == CanvasPrimitiveKind.Beam || item.Kind == CanvasPrimitiveKind.Wall)
							{
								if (item.Kind == CanvasPrimitiveKind.Beam)
								{
									list2.Add(item);
								}
								string text2 = ((item.Kind != CanvasPrimitiveKind.Beam) ? "vách" : "dầm");
								if (item.Points.Count >= 2)
								{
									DraftPoint draftPoint_3 = item.Points[0];
									DraftPoint draftPoint3 = item.Points[item.Points.Count - 1];
									if (snapOptions_0.Endpoints)
									{
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Endpoint, draftPoint_3, "Đầu " + text2));
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Endpoint, draftPoint3, "Cuối " + text2));
									}
									if (snapOptions_0.Midpoints)
									{
										DraftPoint draftPoint_4 = ((item.Points.Count <= 2) ? new DraftSegment(draftPoint_3, draftPoint3).Midpoint() : item.Points[item.Points.Count / 2]);
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Midpoint, draftPoint_4, "Trung điểm tim " + text2));
									}
									if (snapOptions_0.NearestOnBeam || snapOptions_0.Edges)
									{
										if (item.Points.Count <= 2)
										{
											list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.NearestOnBeam, new DraftSegment(draftPoint_3, draftPoint3).p46lgaOtppR(draftPoint2), "Trên tim " + text2));
										}
										else
										{
											for (int j = 0; j < item.Points.Count - 1; j++)
											{
												DraftPoint draftPoint_5 = new DraftSegment(item.Points[j], item.Points[j + 1]).p46lgaOtppR(draftPoint2);
												list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.NearestOnBeam, draftPoint_5, "Trên tim " + text2));
											}
										}
									}
									if (snapOptions_0.Perpendicular && nullable_0.HasValue)
									{
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Perpendicular, new DraftSegment(draftPoint_3, draftPoint3).p46lgaOtppR(nullable_0.Value), "Vuông góc tim " + text2));
									}
								}
								if (item.Footprint == null || item.Footprint.Count < 4)
								{
									continue;
								}
								for (int k = 0; k < item.Footprint.Count; k++)
								{
									DraftPoint draftPoint_6 = item.Footprint[k];
									DraftPoint draftPoint_7 = item.Footprint[(k + 1) % item.Footprint.Count];
									if (snapOptions_0.Corners || snapOptions_0.Endpoints)
									{
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Corner, draftPoint_6, "Góc mép " + text2));
									}
									if (snapOptions_0.Midpoints)
									{
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Midpoint, new DraftSegment(draftPoint_6, draftPoint_7).Midpoint(), "Mép " + text2 + " (giữa)"));
									}
									if (snapOptions_0.Edges)
									{
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Edge, new DraftSegment(draftPoint_6, draftPoint_7).p46lgaOtppR(draftPoint2), "Trên mép " + text2));
									}
									if (snapOptions_0.Perpendicular && nullable_0.HasValue)
									{
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Perpendicular, new DraftSegment(draftPoint_6, draftPoint_7).p46lgaOtppR(nullable_0.Value), "Vuông góc mép " + text2));
									}
								}
							}
							else
							{
								if (item.Points.Count < 3)
								{
									continue;
								}
								for (int l = 0; l < item.Points.Count; l++)
								{
									DraftPoint draftPoint_8 = item.Points[l];
									DraftPoint draftPoint_9 = item.Points[(l + 1) % item.Points.Count];
									if (snapOptions_0.Endpoints || snapOptions_0.Corners)
									{
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Corner, draftPoint_8, "Đỉnh biên"));
									}
									if (snapOptions_0.Midpoints)
									{
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Midpoint, new DraftSegment(draftPoint_8, draftPoint_9).Midpoint(), "Giữa cạnh"));
									}
									if (snapOptions_0.Edges)
									{
										list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Edge, new DraftSegment(draftPoint_8, draftPoint_9).p46lgaOtppR(draftPoint2), "Trên cạnh biên"));
									}
								}
							}
						}
						if (snapOptions_0.Intersections)
						{
							I1QlojwDYJ9(list, list2, ttgwUOlArLKfEsVgoBqG_);
							AfKloNVAeWE(list, list2, ttgwUOlArLKfEsVgoBqG_);
						}
						if (snapOptions_0.GridIntersections)
						{
							mvXloTrDL8l(list, ttgwUOlArLKfEsVgoBqG_);
						}
						if (snapOptions_0.GridLines)
						{
							Ve6lo3mIKq6(list, draftPoint2, num, nullable_0, snapOptions_0.Perpendicular);
						}
						K9NloZscLiP(list, draftPoint2, num, snapOptions_0, nullable_0);
						PBWloJPgw6Y(list, draftPoint2, num, snapOptions_0, nullable_0);
					}
					if (snapOptions_0.Ortho && nullable_0.HasValue)
					{
						double num2 = Math.Abs(draftPoint2.X - nullable_0.Value.X);
						double num3 = Math.Abs(draftPoint2.Y - nullable_0.Value.Y);
						if (num2 < num3)
						{
							list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Ortho, new DraftPoint(nullable_0.Value.X, draftPoint2.Y), "Trực giao Y (F8)"));
						}
						else
						{
							list.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Ortho, new DraftPoint(draftPoint2.X, nullable_0.Value.Y), "Trực giao X (F8)"));
						}
					}
					return (from candidate in list
						select new SnapResult(candidate.Kind, candidate.Point, ke6loDCA0rY(screenPoint_0, transform.lULlAuy1jVU(candidate.Point)), candidate.Label) into result
						where result.Kind == CanvasSnapKind.Ortho || result.DistancePixels <= snapOptions_0.TolerancePixels
						orderby IsZlobsNrG2(result.Kind), result.DistancePixels
						select result).FirstOrDefault();
				}
				throw new ArgumentOutOfRangeException("TolerancePixels");
			}
			return null;
		}
		throw new ArgumentNullException("transform");
	}

	private void I1QlojwDYJ9(ICollection<GxhxTqJXNrJOjSOprZ6C> icollection_0, IReadOnlyList<CanvasPrimitive> ireadOnlyList_0, DraftBounds draftBounds_0)
	{
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			for (int j = i + 1; j < ireadOnlyList_0.Count; j++)
			{
				CanvasPrimitive fRVXxBlohO0Cdyh8Xaw9 = ireadOnlyList_0[i];
				CanvasPrimitive fRVXxBlohO0Cdyh8Xaw10 = ireadOnlyList_0[j];
				if (fRVXxBlohO0Cdyh8Xaw9.Points.Count >= 2 && fRVXxBlohO0Cdyh8Xaw10.Points.Count >= 2)
				{
					DraftPoint loI0k5lg2Z3RJo5lEPGj_ = fRVXxBlohO0Cdyh8Xaw9.Points[0];
					DraftPoint draftPoint_2 = fRVXxBlohO0Cdyh8Xaw9.Points[fRVXxBlohO0Cdyh8Xaw9.Points.Count - 1];
					DraftPoint draftPoint_3 = fRVXxBlohO0Cdyh8Xaw10.Points[0];
					DraftPoint draftPoint_4 = fRVXxBlohO0Cdyh8Xaw10.Points[fRVXxBlohO0Cdyh8Xaw10.Points.Count - 1];
					DraftPoint? draftPoint2 = epGlocjNy51(loI0k5lg2Z3RJo5lEPGj_, draftPoint_2, draftPoint_3, draftPoint_4);
					if (draftPoint2.HasValue && draftBounds_0.Contains(draftPoint2.Value))
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Intersection, draftPoint2.Value, "Giao dầm - dầm"));
					}
				}
			}
		}
	}

	private void AfKloNVAeWE(ICollection<GxhxTqJXNrJOjSOprZ6C> icollection_0, IReadOnlyList<CanvasPrimitive> ireadOnlyList_0, DraftBounds draftBounds_0)
	{
		List<CanvasPrimitive> list = z1Slova3mEV.Primitives.Where((CanvasPrimitive item) => item.Kind == CanvasPrimitiveKind.Grid && item.Points.Count >= 2).ToList();
		foreach (CanvasPrimitive item in ireadOnlyList_0)
		{
			if (item.Points.Count < 2)
			{
				continue;
			}
			DraftPoint loI0k5lg2Z3RJo5lEPGj_ = item.Points[0];
			DraftPoint draftPoint_2 = item.Points[item.Points.Count - 1];
			foreach (CanvasPrimitive item2 in list)
			{
				DraftPoint draftPoint_3 = item2.Points[0];
				DraftPoint draftPoint_4 = item2.Points[1];
				DraftPoint? draftPoint2 = epGlocjNy51(loI0k5lg2Z3RJo5lEPGj_, draftPoint_2, draftPoint_3, draftPoint_4);
				if (draftPoint2.HasValue && draftBounds_0.Contains(draftPoint2.Value))
				{
					string text = ((!string.IsNullOrEmpty(item2.Label)) ? ("trục " + item2.Label) : "trục");
					icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Intersection, draftPoint2.Value, "Giao dầm - " + text));
				}
			}
		}
	}

	private static DraftPoint? epGlocjNy51(DraftPoint draftPoint_0, DraftPoint draftPoint_1, DraftPoint draftPoint_2, DraftPoint draftPoint_3)
	{
		double num = draftPoint_1.X - draftPoint_0.X;
		double num2 = draftPoint_1.Y - draftPoint_0.Y;
		double num3 = draftPoint_3.X - draftPoint_2.X;
		double num4 = draftPoint_3.Y - draftPoint_2.Y;
		double num5 = num * num4 - num2 * num3;
		if (Math.Abs(num5) >= 1E-06)
		{
			double num6 = ((draftPoint_2.X - draftPoint_0.X) * num4 - (draftPoint_2.Y - draftPoint_0.Y) * num3) / num5;
			double num7 = ((draftPoint_2.X - draftPoint_0.X) * num2 - (draftPoint_2.Y - draftPoint_0.Y) * num) / num5;
			if (num6 < -0.01 || !(num6 <= 1.01) || !(num7 >= -0.01) || !(num7 <= 1.01))
			{
				return null;
			}
			return new DraftPoint(draftPoint_0.X + num6 * num, draftPoint_0.Y + num6 * num2);
		}
		return null;
	}

	private void mvXloTrDL8l(ICollection<GxhxTqJXNrJOjSOprZ6C> icollection_0, DraftBounds draftBounds_0)
	{
		List<CanvasPrimitive> source = z1Slova3mEV.Primitives.Where((CanvasPrimitive item) => item.Kind == CanvasPrimitiveKind.Grid && Math.Abs(item.Points[0].X - item.Points[1].X) <= 0.1).ToList();
		List<CanvasPrimitive> source2 = z1Slova3mEV.Primitives.Where((CanvasPrimitive item) => item.Kind == CanvasPrimitiveKind.Grid && Math.Abs(item.Points[0].Y - item.Points[1].Y) <= 0.1).ToList();
		foreach (CanvasPrimitive item in source.Where((CanvasPrimitive item) => !(item.Points[0].X < draftBounds_0.MinX) && item.Points[0].X <= draftBounds_0.MaxX))
		{
			foreach (CanvasPrimitive item2 in source2.Where((CanvasPrimitive item) => !(item.Points[0].Y < draftBounds_0.MinY) && item.Points[0].Y <= draftBounds_0.MaxY))
			{
				string value = item.Label ?? "";
				string value2 = item2.Label ?? "";
				string string_ = ((!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2)) ? $"Giao trục ({value}, {value2})" : "Giao trục");
				icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.GridIntersection, new DraftPoint(item.Points[0].X, item2.Points[0].Y), string_));
			}
		}
	}

	private void Ve6lo3mIKq6(ICollection<GxhxTqJXNrJOjSOprZ6C> icollection_0, DraftPoint draftPoint_0, double double_0, DraftPoint? nullable_0, bool bool_0)
	{
		foreach (CanvasPrimitive item in z1Slova3mEV.Primitives.Where((CanvasPrimitive item) => item.Kind == CanvasPrimitiveKind.Grid && item.Points.Count >= 2))
		{
			DraftSegment draftSegment = new DraftSegment(item.Points[0], item.Points[1]);
			DraftPoint draftPoint_1 = draftSegment.p46lgaOtppR(draftPoint_0);
			if (!(draftPoint_1.ED3lgIV0hQa(draftPoint_0) > double_0))
			{
				string string_ = ((!string.IsNullOrEmpty(item.Label)) ? ("Trên trục " + item.Label) : "Trên trục");
				icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.GridLine, draftPoint_1, string_));
			}
			if (bool_0 && nullable_0.HasValue)
			{
				DraftPoint draftPoint_2 = draftSegment.p46lgaOtppR(nullable_0.Value);
				string string_2 = ((!string.IsNullOrEmpty(item.Label)) ? ("Vuông góc trục " + item.Label) : "Vuông góc trục");
				icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Perpendicular, draftPoint_2, string_2));
			}
		}
	}

	private void K9NloZscLiP(ICollection<GxhxTqJXNrJOjSOprZ6C> icollection_0, DraftPoint draftPoint_0, double double_0, SnapOptions snapOptions_0, DraftPoint? nullable_0)
	{
		if (z1Slova3mEV.UnderlayData == null)
		{
			return;
		}
		LinkUnderlayData underlayData = z1Slova3mEV.UnderlayData;
		UnderlayVisibilityOptions underlayOptions = z1Slova3mEV.UnderlayOptions;
		if ((underlayOptions != null && !underlayOptions.ShowUnderlay) || (underlayOptions != null && !underlayOptions.SnapToUnderlay))
		{
			return;
		}
		dKnloPjxDnA(icollection_0, draftPoint_0, double_0, snapOptions_0, underlayOptions, nullable_0);
		if (underlayOptions == null || underlayOptions.ShowWalls)
		{
			List<DraftSegment> list = new List<DraftSegment>();
			foreach (UnderlayWall wall in underlayData.Walls)
			{
				DraftSegment rawCenterLine = wall.RawCenterLine;
				list.Add(rawCenterLine);
				if (snapOptions_0.NearestOnBeam || snapOptions_0.Edges)
				{
					DraftPoint draftPoint_1 = rawCenterLine.p46lgaOtppR(draftPoint_0);
					if (!(draftPoint_1.ED3lgIV0hQa(draftPoint_0) > double_0))
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.NearestOnBeam, draftPoint_1, "Tim tường thô"));
					}
				}
				if (snapOptions_0.Endpoints)
				{
					if (!(rawCenterLine.Start.ED3lgIV0hQa(draftPoint_0) > double_0))
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Endpoint, rawCenterLine.Start, "Đầu tim tường thô"));
					}
					if (rawCenterLine.End.ED3lgIV0hQa(draftPoint_0) <= double_0)
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Endpoint, rawCenterLine.End, "Cuối tim tường thô"));
					}
				}
				if (snapOptions_0.Midpoints)
				{
					DraftPoint draftPoint_2 = rawCenterLine.Midpoint();
					if (draftPoint_2.ED3lgIV0hQa(draftPoint_0) <= double_0)
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Midpoint, draftPoint_2, "Trung điểm tim tường thô"));
					}
				}
				if (snapOptions_0.Perpendicular && nullable_0.HasValue)
				{
					DraftPoint draftPoint_3 = rawCenterLine.p46lgaOtppR(nullable_0.Value);
					if (draftPoint_3.ED3lgIV0hQa(draftPoint_0) <= double_0)
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Perpendicular, draftPoint_3, "Vuông góc tim tường thô"));
					}
				}
				if (wall.RawExteriorFace.HasValue)
				{
					DraftSegment value = wall.RawExteriorFace.Value;
					list.Add(value);
					if (snapOptions_0.Endpoints || snapOptions_0.Corners)
					{
						if (!(value.Start.ED3lgIV0hQa(draftPoint_0) > double_0))
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Corner, value.Start, "Góc mép ngoài tường thô"));
						}
						if (!(value.End.ED3lgIV0hQa(draftPoint_0) > double_0))
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Corner, value.End, "Góc mép ngoài tường thô"));
						}
					}
					if (snapOptions_0.Midpoints)
					{
						DraftPoint draftPoint_4 = value.Midpoint();
						if (draftPoint_4.ED3lgIV0hQa(draftPoint_0) <= double_0)
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Midpoint, draftPoint_4, "Trung điểm mép ngoài tường thô"));
						}
					}
					if (snapOptions_0.Edges)
					{
						DraftPoint draftPoint_5 = value.p46lgaOtppR(draftPoint_0);
						if (draftPoint_5.ED3lgIV0hQa(draftPoint_0) <= double_0)
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Edge, draftPoint_5, "Mép ngoài tường thô"));
						}
					}
					if (snapOptions_0.Perpendicular && nullable_0.HasValue)
					{
						DraftPoint draftPoint_6 = value.p46lgaOtppR(nullable_0.Value);
						if (draftPoint_6.ED3lgIV0hQa(draftPoint_0) <= double_0)
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Perpendicular, draftPoint_6, "Vuông góc mép ngoài tường thô"));
						}
					}
				}
				if (wall.RawInteriorFace.HasValue)
				{
					DraftSegment value2 = wall.RawInteriorFace.Value;
					list.Add(value2);
					if (snapOptions_0.Endpoints || snapOptions_0.Corners)
					{
						if (!(value2.Start.ED3lgIV0hQa(draftPoint_0) > double_0))
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Corner, value2.Start, "Góc mép trong tường thô"));
						}
						if (!(value2.End.ED3lgIV0hQa(draftPoint_0) > double_0))
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Corner, value2.End, "Góc mép trong tường thô"));
						}
					}
					if (snapOptions_0.Midpoints)
					{
						DraftPoint draftPoint_7 = value2.Midpoint();
						if (draftPoint_7.ED3lgIV0hQa(draftPoint_0) <= double_0)
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Midpoint, draftPoint_7, "Trung điểm mép trong tường thô"));
						}
					}
					if (snapOptions_0.Edges)
					{
						DraftPoint draftPoint_8 = value2.p46lgaOtppR(draftPoint_0);
						if (draftPoint_8.ED3lgIV0hQa(draftPoint_0) <= double_0)
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Edge, draftPoint_8, "Mép trong tường thô"));
						}
					}
					if (snapOptions_0.Perpendicular && nullable_0.HasValue)
					{
						DraftPoint draftPoint_9 = value2.p46lgaOtppR(nullable_0.Value);
						if (draftPoint_9.ED3lgIV0hQa(draftPoint_0) <= double_0)
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Perpendicular, draftPoint_9, "Vuông góc mép trong tường thô"));
						}
					}
				}
				if (snapOptions_0.NearestOnBeam || snapOptions_0.Edges)
				{
					DraftPoint draftPoint_10 = wall.CenterLine.p46lgaOtppR(draftPoint_0);
					if (!(draftPoint_10.ED3lgIV0hQa(draftPoint_0) > double_0))
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.NearestOnBeam, draftPoint_10, "Tim tường link"));
					}
				}
				if (snapOptions_0.Endpoints)
				{
					if (!(wall.CenterLine.Start.ED3lgIV0hQa(draftPoint_0) > double_0))
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Endpoint, wall.CenterLine.Start, "Đầu tim tường link"));
					}
					if (wall.CenterLine.End.ED3lgIV0hQa(draftPoint_0) <= double_0)
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Endpoint, wall.CenterLine.End, "Cuối tim tường link"));
					}
				}
				if (snapOptions_0.Midpoints)
				{
					DraftPoint draftPoint_11 = wall.CenterLine.Midpoint();
					if (draftPoint_11.ED3lgIV0hQa(draftPoint_0) <= double_0)
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Midpoint, draftPoint_11, "Trung điểm tim tường link"));
					}
				}
				if (wall.Polygon.Count < 3)
				{
					continue;
				}
				for (int i = 0; i < wall.Polygon.Count; i++)
				{
					DraftPoint draftPoint_12 = wall.Polygon[i];
					DraftPoint draftPoint_13 = wall.Polygon[(i + 1) % wall.Polygon.Count];
					if ((snapOptions_0.Corners || snapOptions_0.Endpoints) && !(draftPoint_12.ED3lgIV0hQa(draftPoint_0) > double_0))
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Corner, draftPoint_12, "Góc tường link"));
					}
					if (snapOptions_0.Edges)
					{
						DraftPoint draftPoint_14 = new DraftSegment(draftPoint_12, draftPoint_13).p46lgaOtppR(draftPoint_0);
						if (draftPoint_14.ED3lgIV0hQa(draftPoint_0) <= double_0)
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Edge, draftPoint_14, "Mép tường link"));
						}
					}
					if (snapOptions_0.Perpendicular && nullable_0.HasValue)
					{
						DraftPoint draftPoint_15 = new DraftSegment(draftPoint_12, draftPoint_13).p46lgaOtppR(nullable_0.Value);
						if (draftPoint_15.ED3lgIV0hQa(draftPoint_0) <= double_0)
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Perpendicular, draftPoint_15, "Vuông góc mép tường link"));
						}
					}
				}
			}
			if (snapOptions_0.Intersections && list.Count > 1)
			{
				DraftBounds draftBounds = new DraftBounds(draftPoint_0.X, draftPoint_0.Y, draftPoint_0.X, draftPoint_0.Y).c1ulA0NWyau(double_0);
				for (int j = 0; j < list.Count; j++)
				{
					for (int k = j + 1; k < list.Count; k++)
					{
						DraftPoint? draftPoint2 = epGlocjNy51(list[j].Start, list[j].End, list[k].Start, list[k].End);
						if (draftPoint2.HasValue && draftBounds.Contains(draftPoint2.Value))
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Intersection, draftPoint2.Value, "Giao nét tường thô"));
						}
					}
				}
			}
		}
		if (underlayOptions == null || underlayOptions.ShowColumns)
		{
			foreach (UnderlayColumn column in underlayData.Columns)
			{
				if (snapOptions_0.Centers && column.Location.ED3lgIV0hQa(draftPoint_0) <= double_0)
				{
					icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Center, column.Location, "Tâm cột kiến trúc"));
				}
				if (column.Polygon.Count < 3)
				{
					continue;
				}
				for (int l = 0; l < column.Polygon.Count; l++)
				{
					DraftPoint draftPoint_16 = column.Polygon[l];
					if (snapOptions_0.Corners && draftPoint_16.ED3lgIV0hQa(draftPoint_0) <= double_0)
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Corner, draftPoint_16, "Góc cột kiến trúc"));
					}
				}
			}
		}
		if (underlayOptions == null || underlayOptions.ShowFloors)
		{
			foreach (UnderlayFloor floor in underlayData.Floors)
			{
				if (floor.OuterBoundary.Count >= 3)
				{
					UH2loRL6sZD(icollection_0, floor.OuterBoundary, draftPoint_0, double_0, snapOptions_0, "biên sàn link");
				}
				foreach (IReadOnlyList<DraftPoint> openingBoundary in floor.OpeningBoundaries)
				{
					if (openingBoundary.Count >= 3)
					{
						UH2loRL6sZD(icollection_0, openingBoundary, draftPoint_0, double_0, snapOptions_0, "lỗ mở sàn link");
					}
				}
			}
		}
		if (underlayOptions == null || underlayOptions.ShowStairs)
		{
			foreach (UnderlayStair stair in underlayData.Stairs)
			{
				if (stair.Boundary.Count >= 3)
				{
					UH2loRL6sZD(icollection_0, stair.Boundary, draftPoint_0, double_0, snapOptions_0, "buồng thang link");
				}
				foreach (DraftSegment riserLine in stair.RiserLines)
				{
					if (snapOptions_0.Endpoints)
					{
						if (!(riserLine.Start.ED3lgIV0hQa(draftPoint_0) > double_0))
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Endpoint, riserLine.Start, "Bậc thang link"));
						}
						if (riserLine.End.ED3lgIV0hQa(draftPoint_0) <= double_0)
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Endpoint, riserLine.End, "Bậc thang link"));
						}
					}
					if (snapOptions_0.Edges)
					{
						DraftPoint draftPoint_17 = riserLine.p46lgaOtppR(draftPoint_0);
						if (draftPoint_17.ED3lgIV0hQa(draftPoint_0) <= double_0)
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Edge, draftPoint_17, "Bậc thang link"));
						}
					}
				}
			}
		}
		if (underlayOptions != null && !underlayOptions.ShowDoorsWindows)
		{
			return;
		}
		foreach (UnderlayDoor door in underlayData.Doors)
		{
			if (snapOptions_0.Centers && door.Location.ED3lgIV0hQa(draftPoint_0) <= double_0)
			{
				icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Center, door.Location, "Tâm cửa đi link"));
			}
			if (snapOptions_0.Endpoints && door.HingePoint.ED3lgIV0hQa(draftPoint_0) <= double_0)
			{
				icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Endpoint, door.HingePoint, "Bản lề cửa link"));
			}
		}
		foreach (UnderlayWindow window in underlayData.Windows)
		{
			if (snapOptions_0.Centers && window.Location.ED3lgIV0hQa(draftPoint_0) <= double_0)
			{
				icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Center, window.Location, "Tâm cửa sổ link"));
			}
		}
	}

	private void dKnloPjxDnA(ICollection<GxhxTqJXNrJOjSOprZ6C> icollection_0, DraftPoint draftPoint_0, double double_0, SnapOptions snapOptions_0, UnderlayVisibilityOptions? opt, DraftPoint? nullable_0)
	{
		if (R71loGcZE0f.Count == 0)
		{
			return;
		}
		foreach (var item2 in R71loGcZE0f)
		{
			if (draftPoint_0.X < item2.Item1 - double_0 || draftPoint_0.X > item2.Item3 + double_0 || draftPoint_0.Y < item2.Item2 - double_0 || draftPoint_0.Y > item2.Item4 + double_0)
			{
				continue;
			}
			UnderlayOutline item = item2.Item5;
			string string_;
			switch (item.Kind)
			{
			case UnderlayOutlineKind.Floor:
			case UnderlayOutlineKind.Roof:
			case UnderlayOutlineKind.Ceiling:
				if (opt != null && !opt.ShowFloors)
				{
					continue;
				}
				string_ = "sàn link";
				break;
			default:
				if (opt != null && !opt.ShowOther)
				{
					continue;
				}
				string_ = ((!string.IsNullOrWhiteSpace(item.CategoryName)) ? item.CategoryName.ToLower() : "đối tượng link");
				break;
			case UnderlayOutlineKind.Wall:
				if (opt != null && !opt.ShowWalls)
				{
					continue;
				}
				string_ = "tường link";
				break;
			case UnderlayOutlineKind.Column:
				if (opt != null && !opt.ShowColumns)
				{
					continue;
				}
				string_ = "cột link";
				break;
			case UnderlayOutlineKind.Stair:
				if (opt != null && !opt.ShowStairs)
				{
					continue;
				}
				string_ = "thang link";
				break;
			case UnderlayOutlineKind.DoorWindow:
				if (opt != null && !opt.ShowDoorsWindows)
				{
					continue;
				}
				string_ = "cửa link";
				break;
			case UnderlayOutlineKind.Furniture:
				if (opt != null && !opt.ShowFurniture)
				{
					continue;
				}
				string_ = "nội thất link";
				break;
			case UnderlayOutlineKind.Plumbing:
				if (opt != null && !opt.ShowPlumbing)
				{
					continue;
				}
				string_ = "thiết bị WC link";
				break;
			case UnderlayOutlineKind.Framing:
				if (opt != null && !opt.ShowOther)
				{
					continue;
				}
				string_ = "dầm link";
				break;
			case UnderlayOutlineKind.Foundation:
				if (opt != null && !opt.ShowOther)
				{
					continue;
				}
				string_ = "móng link";
				break;
			}
			UH2loRL6sZD(icollection_0, item.Points, draftPoint_0, double_0, snapOptions_0, string_, nullable_0);
		}
	}

	private static void UH2loRL6sZD(ICollection<GxhxTqJXNrJOjSOprZ6C> icollection_0, IReadOnlyList<DraftPoint> ireadOnlyList_0, DraftPoint draftPoint_0, double double_0, SnapOptions snapOptions_0, string string_0, DraftPoint? nullable_0 = null)
	{
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count < 2)
		{
			return;
		}
		if (snapOptions_0.Centers && ireadOnlyList_0.Count >= 3)
		{
			double num = 0.0;
			double num2 = 0.0;
			for (int i = 0; i < ireadOnlyList_0.Count; i++)
			{
				num += ireadOnlyList_0[i].X;
				num2 += ireadOnlyList_0[i].Y;
			}
			num /= (double)ireadOnlyList_0.Count;
			num2 /= (double)ireadOnlyList_0.Count;
			DraftPoint draftPoint_1 = new DraftPoint(num, num2);
			if (draftPoint_1.ED3lgIV0hQa(draftPoint_0) <= double_0)
			{
				icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Center, draftPoint_1, "Tâm " + string_0));
			}
		}
		for (int j = 0; j < ireadOnlyList_0.Count; j++)
		{
			DraftPoint draftPoint_2 = ireadOnlyList_0[j];
			DraftPoint draftPoint_3 = ireadOnlyList_0[(j + 1) % ireadOnlyList_0.Count];
			if ((snapOptions_0.Corners || snapOptions_0.Endpoints) && !(draftPoint_2.ED3lgIV0hQa(draftPoint_0) > double_0))
			{
				icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Corner, draftPoint_2, "Góc " + string_0));
			}
			DraftSegment draftSegment = new DraftSegment(draftPoint_2, draftPoint_3);
			if (snapOptions_0.Midpoints)
			{
				DraftPoint draftPoint_4 = draftSegment.Midpoint();
				if (draftPoint_4.ED3lgIV0hQa(draftPoint_0) <= double_0)
				{
					icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Midpoint, draftPoint_4, "Trung điểm mép " + string_0));
				}
			}
			if (snapOptions_0.Perpendicular && nullable_0.HasValue)
			{
				DraftPoint draftPoint_5 = draftSegment.p46lgaOtppR(nullable_0.Value);
				if (draftPoint_5.ED3lgIV0hQa(draftPoint_0) <= double_0)
				{
					icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Perpendicular, draftPoint_5, "Vuông góc mép " + string_0));
				}
			}
			if (snapOptions_0.Edges)
			{
				DraftPoint draftPoint_6 = draftSegment.p46lgaOtppR(draftPoint_0);
				if (draftPoint_6.ED3lgIV0hQa(draftPoint_0) <= double_0)
				{
					icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Edge, draftPoint_6, "Mép " + string_0));
				}
			}
		}
	}

	private void PBWloJPgw6Y(ICollection<GxhxTqJXNrJOjSOprZ6C> icollection_0, DraftPoint draftPoint_0, double double_0, SnapOptions snapOptions_0, DraftPoint? nullable_0)
	{
		CadUnderlayData cadUnderlayData = z1Slova3mEV.CadUnderlayData;
		if (cadUnderlayData == null || !cadUnderlayData.HasContent)
		{
			return;
		}
		CadUnderlayOptions cadUnderlayOptions = z1Slova3mEV.CadUnderlayOptions;
		if ((cadUnderlayOptions != null && !cadUnderlayOptions.ShowCadUnderlay) || (cadUnderlayOptions != null && !cadUnderlayOptions.SnapToCad))
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>(from l in cadUnderlayData.Layers
			where !l.IsVisible
			select l.Name, StringComparer.OrdinalIgnoreCase);
		List<(DraftSegment, string)> list = new List<(DraftSegment, string)>();
		IReadOnlyList<CadEntity> entities = cadUnderlayData.Entities;
		for (int num = 0; num < entities.Count; num++)
		{
			CadEntity cadEntity = entities[num];
			if (hashSet.Contains(cadEntity.LayerName) || draftPoint_0.X < cadEntity.MinX - double_0 || draftPoint_0.X > cadEntity.MaxX + double_0 || draftPoint_0.Y < cadEntity.MinY - double_0 || draftPoint_0.Y > cadEntity.MaxY + double_0)
			{
				continue;
			}
			if (cadEntity.EntityType != CadEntityType.Line || cadEntity.Points.Count < 2)
			{
				if (cadEntity.EntityType != CadEntityType.Polyline || cadEntity.Points.Count < 2)
				{
					if (cadEntity.EntityType != CadEntityType.Circle && cadEntity.EntityType != CadEntityType.Arc)
					{
						continue;
					}
					if (snapOptions_0.Centers && cadEntity.Center.ED3lgIV0hQa(draftPoint_0) <= double_0)
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Center, cadEntity.Center, "Tâm tròn CAD [" + cadEntity.LayerName + "]"));
					}
					if (cadEntity.Points.Count > 0 && snapOptions_0.Endpoints)
					{
						if (!(cadEntity.Points[0].ED3lgIV0hQa(draftPoint_0) > double_0))
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Endpoint, cadEntity.Points[0], "Đầu cung CAD [" + cadEntity.LayerName + "]"));
						}
						if (cadEntity.Points.Count > 1 && cadEntity.Points[cadEntity.Points.Count - 1].ED3lgIV0hQa(draftPoint_0) <= double_0)
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Endpoint, cadEntity.Points[cadEntity.Points.Count - 1], "Cuối cung CAD [" + cadEntity.LayerName + "]"));
						}
					}
					continue;
				}
				if (snapOptions_0.Centers && cadEntity.IsRectangle && cadEntity.Center.ED3lgIV0hQa(draftPoint_0) <= double_0)
				{
					icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Center, cadEntity.Center, "Tâm chữ nhật CAD [" + cadEntity.LayerName + "]"));
				}
				for (int num2 = 0; num2 < cadEntity.Points.Count; num2++)
				{
					DraftPoint draftPoint_1 = cadEntity.Points[num2];
					if ((snapOptions_0.Corners || snapOptions_0.Endpoints) && !(draftPoint_1.ED3lgIV0hQa(draftPoint_0) > double_0))
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Corner, draftPoint_1, "Đỉnh CAD [" + cadEntity.LayerName + "]"));
					}
					if (num2 >= cadEntity.Points.Count - 1 && !cadEntity.IsClosed)
					{
						continue;
					}
					DraftPoint draftPoint_2 = cadEntity.Points[(num2 + 1) % cadEntity.Points.Count];
					DraftSegment item = new DraftSegment(draftPoint_1, draftPoint_2);
					list.Add((item, cadEntity.LayerName));
					if (snapOptions_0.Midpoints)
					{
						DraftPoint draftPoint_3 = item.Midpoint();
						if (draftPoint_3.ED3lgIV0hQa(draftPoint_0) <= double_0)
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Midpoint, draftPoint_3, "Trung điểm CAD [" + cadEntity.LayerName + "]"));
						}
					}
					if (snapOptions_0.Edges)
					{
						DraftPoint draftPoint_4 = item.p46lgaOtppR(draftPoint_0);
						if (draftPoint_4.ED3lgIV0hQa(draftPoint_0) <= double_0)
						{
							icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Edge, draftPoint_4, "Cạnh CAD [" + cadEntity.LayerName + "]"));
						}
					}
				}
				continue;
			}
			DraftPoint draftPoint_5 = cadEntity.Points[0];
			DraftPoint draftPoint2 = cadEntity.Points[1];
			DraftSegment item2 = new DraftSegment(draftPoint_5, draftPoint2);
			list.Add((item2, cadEntity.LayerName));
			if (snapOptions_0.Endpoints)
			{
				if (!(draftPoint_5.ED3lgIV0hQa(draftPoint_0) > double_0))
				{
					icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Endpoint, draftPoint_5, "Đầu mút CAD [" + cadEntity.LayerName + "]"));
				}
				if (draftPoint2.ED3lgIV0hQa(draftPoint_0) <= double_0)
				{
					icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Endpoint, draftPoint2, "Đầu mút CAD [" + cadEntity.LayerName + "]"));
				}
			}
			if (snapOptions_0.Midpoints)
			{
				DraftPoint draftPoint_6 = item2.Midpoint();
				if (draftPoint_6.ED3lgIV0hQa(draftPoint_0) <= double_0)
				{
					icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Midpoint, draftPoint_6, "Trung điểm CAD [" + cadEntity.LayerName + "]"));
				}
			}
			if (snapOptions_0.Edges || snapOptions_0.NearestOnBeam)
			{
				DraftPoint draftPoint_7 = item2.p46lgaOtppR(draftPoint_0);
				if (!(draftPoint_7.ED3lgIV0hQa(draftPoint_0) > double_0))
				{
					icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Edge, draftPoint_7, "Nét CAD [" + cadEntity.LayerName + "]"));
				}
			}
			if (snapOptions_0.Perpendicular && nullable_0.HasValue)
			{
				DraftPoint draftPoint_8 = item2.p46lgaOtppR(nullable_0.Value);
				if (draftPoint_8.ED3lgIV0hQa(draftPoint_0) <= double_0)
				{
					icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Perpendicular, draftPoint_8, "Vuông góc CAD [" + cadEntity.LayerName + "]"));
				}
			}
		}
		if (snapOptions_0.Intersections && list.Count >= 2)
		{
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				for (int num4 = num3 + 1; num4 < list.Count; num4++)
				{
					(DraftSegment, string) tuple = list[num3];
					(DraftSegment, string) tuple2 = list[num4];
					DraftPoint? draftPoint3 = epGlocjNy51(tuple.Item1.Start, tuple.Item1.End, tuple2.Item1.Start, tuple2.Item1.End);
					if (draftPoint3.HasValue && draftPoint3.Value.ED3lgIV0hQa(draftPoint_0) <= double_0)
					{
						icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Intersection, draftPoint3.Value, $"Giao điểm CAD [{tuple.Item2} × {tuple2.Item2}]"));
					}
				}
			}
		}
		if (!snapOptions_0.Intersections || list.Count < 1)
		{
			return;
		}
		List<CanvasPrimitive> list2 = z1Slova3mEV.Primitives.Where((CanvasPrimitive p) => p.Kind == CanvasPrimitiveKind.Grid && p.Points.Count >= 2).ToList();
		foreach (var item3 in list)
		{
			foreach (CanvasPrimitive item4 in list2)
			{
				DraftPoint? draftPoint4 = epGlocjNy51(item3.Item1.Start, item3.Item1.End, item4.Points[0], item4.Points[1]);
				if (draftPoint4.HasValue && draftPoint4.Value.ED3lgIV0hQa(draftPoint_0) <= double_0)
				{
					string text = ((!string.IsNullOrEmpty(item4.Label)) ? ("Trục " + item4.Label) : "Trục");
					icollection_0.Add(new GxhxTqJXNrJOjSOprZ6C(CanvasSnapKind.Intersection, draftPoint4.Value, "Giao CAD - " + text));
				}
			}
		}
	}

	private static double ke6loDCA0rY(ScreenPoint screenPoint_0, ScreenPoint screenPoint_1)
	{
		double num = screenPoint_0.X - screenPoint_1.X;
		double num2 = screenPoint_0.Y - screenPoint_1.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	private static int IsZlobsNrG2(CanvasSnapKind canvasSnapKind_0)
	{
		return canvasSnapKind_0 switch
		{
			CanvasSnapKind.Ortho => 3, 
			CanvasSnapKind.Midpoint => 0, 
			CanvasSnapKind.GridLine => 1, 
			CanvasSnapKind.Edge => 2, 
			CanvasSnapKind.Corner => 0, 
			CanvasSnapKind.Intersection => 0, 
			CanvasSnapKind.Perpendicular => 0, 
			CanvasSnapKind.Center => 0, 
			CanvasSnapKind.NearestOnBeam => 1, 
			CanvasSnapKind.GridIntersection => 0, 
			CanvasSnapKind.Endpoint => 0, 
			_ => 4, 
		};
	}

	internal static bool Q3TEevQ2LFAs0vdTPXLm()
	{
		return T6E7b9Q2U5JWr2TpcFtG == null;
	}
}
