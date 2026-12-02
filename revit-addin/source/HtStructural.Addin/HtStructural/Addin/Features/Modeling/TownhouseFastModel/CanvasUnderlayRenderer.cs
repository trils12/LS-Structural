using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Canvas.Rendering;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public static class CanvasUnderlayRenderer
{
	private static object mwqqWdQ2hVpQneqLhk05;

	public static void rmhlkbciXtf(DrawingContext drawingContext_0, CanvasScene canvasScene_0, CanvasViewport canvasViewport_0, Func<string, Brush, Brush> func_0, CanvasVisibilityOptions? visibility = null, bool bool_0 = false)
	{
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a16: Unknown result type (might be due to invalid IL or missing references)
		//IL_1142: Unknown result type (might be due to invalid IL or missing references)
		//IL_1155: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_11dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1246: Unknown result type (might be due to invalid IL or missing references)
		//IL_127f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1324: Unknown result type (might be due to invalid IL or missing references)
		//IL_1337: Unknown result type (might be due to invalid IL or missing references)
		//IL_1352: Unknown result type (might be due to invalid IL or missing references)
		//IL_1365: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_140c: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1525: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1615: Unknown result type (might be due to invalid IL or missing references)
		//IL_1628: Unknown result type (might be due to invalid IL or missing references)
		if (canvasScene_0 == null || canvasScene_0.Primitives.Count == 0)
		{
			return;
		}
		IReadOnlyList<CanvasPrimitive> primitives = canvasScene_0.Primitives;
		Brush brush_ = ((!bool_0) ? func_0("TextPrimaryBrush", Brushes.White) : new SolidColorBrush(Color.FromRgb(15, 23, 42)));
		func_0("PrimaryBrush", new SolidColorBrush(Color.FromRgb(74, 159, 229)));
		func_0("PrimaryLightBrush", new SolidColorBrush(Color.FromArgb(30, 74, 159, 229)));
		Brush brush = ((!bool_0) ? func_0("CardBgBrush", new SolidColorBrush(Color.FromRgb(30, 41, 59))) : new SolidColorBrush(Color.FromRgb(241, 245, 249)));
		if (bool_0)
		{
			new SolidColorBrush(Color.FromRgb(71, 85, 105));
		}
		else
		{
			func_0("TextSecondaryBrush", Brushes.Gray);
		}
		func_0("WarningBrush", Brushes.Orange);
		Brush brush2 = ((!bool_0) ? func_0("CanvasBgBrush", new SolidColorBrush(Color.FromRgb(24, 24, 30))) : Brushes.White);
		Pen pen = new Pen((!bool_0) ? new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue)) : new SolidColorBrush(Color.FromRgb(15, 23, 42)), 1.8);
		((Freezable)pen).Freeze();
		Pen pen2 = new Pen((!bool_0) ? new SolidColorBrush(Color.FromArgb(235, 226, 232, 240)) : new SolidColorBrush(Color.FromArgb(240, 71, 85, 105)), 1.3)
		{
			DashStyle = new DashStyle(new DoubleCollection { 5.0, 3.0 }, 0.0)
		};
		((Freezable)pen2).Freeze();
		Brush brush3 = ((!bool_0) ? new SolidColorBrush(Color.FromArgb(32, 59, 130, 246)) : new SolidColorBrush(Color.FromArgb(28, 59, 130, 246)));
		((Freezable)brush3).Freeze();
		Brush brush4 = ((!bool_0) ? new SolidColorBrush(Color.FromArgb(55, 245, 158, 11)) : new SolidColorBrush(Color.FromArgb(45, 217, 119, 6)));
		((Freezable)brush4).Freeze();
		Pen pen3 = new Pen((!bool_0) ? new SolidColorBrush(Color.FromRgb(245, 158, 11)) : new SolidColorBrush(Color.FromRgb(217, 119, 6)), 1.4)
		{
			DashStyle = new DashStyle(new DoubleCollection { 5.0, 3.0 }, 0.0)
		};
		((Freezable)pen3).Freeze();
		Pen pen4 = new Pen((!bool_0) ? new SolidColorBrush(Color.FromArgb(110, 245, 158, 11)) : new SolidColorBrush(Color.FromArgb(120, 217, 119, 6)), 1.0);
		((Freezable)pen4).Freeze();
		Brush brush5 = ((!bool_0) ? new SolidColorBrush(Color.FromArgb(38, 14, 165, 233)) : new SolidColorBrush(Color.FromArgb(32, 2, 132, 199)));
		((Freezable)brush5).Freeze();
		Pen pen5 = new Pen((!bool_0) ? new SolidColorBrush(Color.FromRgb(56, 189, 248)) : new SolidColorBrush(Color.FromRgb(2, 132, 199)), 2.0);
		((Freezable)pen5).Freeze();
		Brush brush6 = ((!bool_0) ? new SolidColorBrush(Color.FromArgb(135, 14, 165, 233)) : new SolidColorBrush(Color.FromArgb(160, 56, 189, 248)));
		((Freezable)brush6).Freeze();
		Pen pen6 = new Pen((!bool_0) ? new SolidColorBrush(Color.FromArgb(220, 56, 189, 248)) : new SolidColorBrush(Color.FromArgb(220, 2, 132, 199)), 1.6)
		{
			DashStyle = new DashStyle(new DoubleCollection { 4.0, 3.0 }, 0.0)
		};
		((Freezable)pen6).Freeze();
		Brush brush7 = ((!bool_0) ? new SolidColorBrush(Color.FromArgb(40, 56, 189, 248)) : new SolidColorBrush(Color.FromArgb(35, 2, 132, 199)));
		((Freezable)brush7).Freeze();
		Pen pen7 = new Pen((!bool_0) ? new SolidColorBrush(Color.FromRgb(192, 132, 252)) : new SolidColorBrush(Color.FromRgb(126, 34, 206)), 1.4)
		{
			DashStyle = new DashStyle(new DoubleCollection { 4.0, 3.0 }, 0.0)
		};
		((Freezable)pen7).Freeze();
		Brush brush8 = ((!bool_0) ? new SolidColorBrush(Color.FromArgb(35, 147, 51, 234)) : new SolidColorBrush(Color.FromArgb(40, 147, 51, 234)));
		((Freezable)brush8).Freeze();
		Pen pen8 = new Pen((!bool_0) ? new SolidColorBrush(Color.FromRgb(248, 113, 113)) : new SolidColorBrush(Color.FromRgb(220, 38, 38)), 1.6);
		((Freezable)pen8).Freeze();
		List<IReadOnlyList<DraftPoint>> list = new List<IReadOnlyList<DraftPoint>>();
		List<IReadOnlyList<DraftPoint>> list2 = new List<IReadOnlyList<DraftPoint>>();
		List<IReadOnlyList<DraftPoint>> list3 = new List<IReadOnlyList<DraftPoint>>();
		List<CanvasPrimitive> list4 = new List<CanvasPrimitive>();
		List<CanvasPrimitive> list5 = new List<CanvasPrimitive>();
		List<CanvasPrimitive> list6 = new List<CanvasPrimitive>();
		List<IReadOnlyList<DraftPoint>> list7 = new List<IReadOnlyList<DraftPoint>>();
		foreach (CanvasPrimitive item in primitives)
		{
			if (item.Kind != CanvasPrimitiveKind.Column)
			{
				if (item.Kind != CanvasPrimitiveKind.Foundation)
				{
					if (item.Kind != CanvasPrimitiveKind.Beam)
					{
						if (item.Kind != CanvasPrimitiveKind.Wall)
						{
							if (item.Kind == CanvasPrimitiveKind.Slab && (visibility == null || visibility.ShowSlabs) && item.Points.Count >= 3)
							{
								list6.Add(item);
								list7.Add(item.Points);
							}
						}
						else if (visibility == null || visibility.ShowWalls)
						{
							list5.Add(item);
							if (item.DisplayPoints.Count >= 3)
							{
								list7.Add(item.DisplayPoints);
							}
						}
					}
					else if (visibility == null || visibility.ShowBeams)
					{
						list4.Add(item);
						if (item.DisplayPoints.Count >= 3)
						{
							list7.Add(item.DisplayPoints);
						}
					}
				}
				else if (visibility == null || visibility.ShowFoundations)
				{
					IReadOnlyList<DraftPoint> displayPoints = item.DisplayPoints;
					if (displayPoints.Count >= 3)
					{
						list3.Add(displayPoints);
					}
				}
			}
			else
			{
				if (visibility != null && !visibility.ShowColumns)
				{
					continue;
				}
				bool flag = item.Label?.Contains("(dưới)") ?? false;
				IReadOnlyList<DraftPoint> displayPoints2 = item.DisplayPoints;
				if (displayPoints2.Count >= 3)
				{
					if (!flag)
					{
						list.Add(displayPoints2);
					}
					else
					{
						list2.Add(displayPoints2);
					}
					list7.Add(displayPoints2);
				}
			}
		}
		foreach (CanvasPrimitive item2 in list6)
		{
			IReadOnlyList<DraftPoint> points = item2.Points;
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				ScreenPoint screenPoint = canvasViewport_0.lULlAuy1jVU(points[0]);
				streamGeometryContext.BeginFigure(new Point(screenPoint.X, screenPoint.Y), isFilled: true, isClosed: true);
				List<Point> list8 = new List<Point>();
				for (int i = 1; i < points.Count; i++)
				{
					ScreenPoint screenPoint2 = canvasViewport_0.lULlAuy1jVU(points[i]);
					list8.Add(new Point(screenPoint2.X, screenPoint2.Y));
				}
				streamGeometryContext.PolyLineTo(list8, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			if (!(Math.Abs(item2.BaseOffsetMm) > 0.01))
			{
				drawingContext_0.DrawGeometry(brush3, null, streamGeometry);
				continue;
			}
			drawingContext_0.DrawGeometry(brush4, pen3, streamGeometry);
			drawingContext_0.PushClip(streamGeometry);
			double num = points.Min((DraftPoint pt) => pt.X);
			double num2 = points.Max((DraftPoint pt) => pt.X);
			double num3 = points.Min((DraftPoint pt) => pt.Y);
			double num4 = points.Max((DraftPoint pt) => pt.Y);
			double num5 = 350.0;
			for (double num6 = num - (num4 - num3); num6 <= num2 + num5; num6 += num5)
			{
				DraftPoint loI0k5lg2Z3RJo5lEPGj_ = new DraftPoint(num6, num3);
				DraftPoint draftPoint_2 = new DraftPoint(num6 + (num4 - num3), num4);
				ScreenPoint screenPoint3 = canvasViewport_0.lULlAuy1jVU(loI0k5lg2Z3RJo5lEPGj_);
				ScreenPoint screenPoint4 = canvasViewport_0.lULlAuy1jVU(draftPoint_2);
				drawingContext_0.DrawLine(pen4, new Point(screenPoint3.X, screenPoint3.Y), new Point(screenPoint4.X, screenPoint4.Y));
			}
			drawingContext_0.Pop();
		}
		foreach (IReadOnlyList<DraftPoint> item3 in list3)
		{
			StreamGeometry streamGeometry2 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				ScreenPoint screenPoint5 = canvasViewport_0.lULlAuy1jVU(item3[0]);
				streamGeometryContext2.BeginFigure(new Point(screenPoint5.X, screenPoint5.Y), isFilled: true, isClosed: true);
				List<Point> list9 = new List<Point>();
				for (int num7 = 1; num7 < item3.Count; num7++)
				{
					ScreenPoint screenPoint6 = canvasViewport_0.lULlAuy1jVU(item3[num7]);
					list9.Add(new Point(screenPoint6.X, screenPoint6.Y));
				}
				streamGeometryContext2.PolyLineTo(list9, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry2).Freeze();
			drawingContext_0.DrawGeometry(brush8, pen7, streamGeometry2);
		}
		foreach (CanvasPrimitive item4 in list4)
		{
			if (item4.DisplayPoints.Count < 3)
			{
				continue;
			}
			StreamGeometry streamGeometry3 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
			{
				ScreenPoint screenPoint7 = canvasViewport_0.lULlAuy1jVU(item4.DisplayPoints[0]);
				streamGeometryContext3.BeginFigure(new Point(screenPoint7.X, screenPoint7.Y), isFilled: true, isClosed: true);
				List<Point> list10 = new List<Point>();
				for (int num8 = 1; num8 < item4.DisplayPoints.Count; num8++)
				{
					ScreenPoint screenPoint8 = canvasViewport_0.lULlAuy1jVU(item4.DisplayPoints[num8]);
					list10.Add(new Point(screenPoint8.X, screenPoint8.Y));
				}
				streamGeometryContext3.PolyLineTo(list10, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry3).Freeze();
			drawingContext_0.DrawGeometry(brush5, null, streamGeometry3);
		}
		List<CanvasPrimitive> list11 = list4.Concat(list5).ToList();
		List<WallEdgeSegment> list12 = new List<WallEdgeSegment>();
		for (int num9 = 0; num9 < list11.Count; num9++)
		{
			IReadOnlyList<DraftPoint> displayPoints3 = list11[num9].DisplayPoints;
			if (displayPoints3.Count < 4)
			{
				continue;
			}
			if (displayPoints3.Count <= 4)
			{
				for (int num10 = 0; num10 < 4; num10++)
				{
					DraftPoint draftPoint2 = displayPoints3[num10];
					DraftPoint draftPoint3 = displayPoints3[(num10 + 1) % 4];
					bool bool_1;
					if (bool_1 = num10 == 1 || num10 == 3)
					{
						DraftPoint draftPoint_3 = new DraftPoint((draftPoint2.X + draftPoint3.X) * 0.5, (draftPoint2.Y + draftPoint3.Y) * 0.5);
						bool flag2 = false;
						foreach (IReadOnlyList<DraftPoint> item5 in list)
						{
							if (VFolkhUGpn9(draftPoint_3, item5, 30.0) || (VFolkhUGpn9(draftPoint2, item5, 20.0) && VFolkhUGpn9(draftPoint3, item5, 20.0)))
							{
								flag2 = true;
								break;
							}
						}
						if (!flag2)
						{
							for (int num11 = 0; num11 < list11.Count; num11++)
							{
								if (num11 != num9)
								{
									CanvasPrimitive fRVXxBlohO0Cdyh8Xaw9 = list11[num11];
									if (VFolkhUGpn9(draftPoint_3, fRVXxBlohO0Cdyh8Xaw9.DisplayPoints, 30.0) || VFolkhUGpn9(draftPoint2, fRVXxBlohO0Cdyh8Xaw9.DisplayPoints, 20.0) || VFolkhUGpn9(draftPoint3, fRVXxBlohO0Cdyh8Xaw9.DisplayPoints, 20.0))
									{
										flag2 = true;
										break;
									}
								}
							}
						}
						if (flag2)
						{
							continue;
						}
					}
					foreach (DraftSegment item6 in GuLlkwyGbCn(new DraftSegment(draftPoint2, draftPoint3), list11, num9, list))
					{
						if (!(item6.Length < 10.0))
						{
							bool bool_2 = xqblkBeO2Ta(item6, list7);
							list12.Add(new WallEdgeSegment(item6.Start, item6.End, bool_2, bool_1));
						}
					}
				}
				continue;
			}
			int num12 = displayPoints3.Count / 2;
			for (int num13 = 0; num13 < displayPoints3.Count; num13++)
			{
				DraftPoint draftPoint4 = displayPoints3[num13];
				DraftPoint draftPoint5 = displayPoints3[(num13 + 1) % displayPoints3.Count];
				bool bool_3;
				if (bool_3 = num13 == num12 - 1 || num13 == displayPoints3.Count - 1)
				{
					DraftPoint veZJXWPE4eU = new DraftPoint((draftPoint4.X + draftPoint5.X) * 0.5, (draftPoint4.Y + draftPoint5.Y) * 0.5);
					if (list.Any((IReadOnlyList<DraftPoint> col) => VFolkhUGpn9(veZJXWPE4eU, col, 30.0)))
					{
						continue;
					}
				}
				bool bool_4 = xqblkBeO2Ta(new DraftSegment(draftPoint4, draftPoint5), list7);
				list12.Add(new WallEdgeSegment(draftPoint4, draftPoint5, bool_4, bool_3));
			}
		}
		List<WallEdgeSegment> list13 = new List<WallEdgeSegment>();
		foreach (WallEdgeSegment item7 in list12)
		{
			bool flag3 = false;
			foreach (WallEdgeSegment item8 in list13)
			{
				if (item8.IsExterior == item7.IsExterior && ((item7.Start.hGHlgybdGhL(item8.Start, 10.0) && item7.End.hGHlgybdGhL(item8.End, 10.0)) || (item7.Start.hGHlgybdGhL(item8.End, 10.0) && item7.End.hGHlgybdGhL(item8.Start, 10.0))))
				{
					flag3 = true;
					break;
				}
			}
			if (!flag3)
			{
				list13.Add(item7);
			}
		}
		foreach (WallEdgeSegment item9 in list13.Where((WallEdgeSegment e) => !e.IsExterior))
		{
			ScreenPoint screenPoint9 = canvasViewport_0.lULlAuy1jVU(item9.Start);
			ScreenPoint screenPoint10 = canvasViewport_0.lULlAuy1jVU(item9.End);
			drawingContext_0.DrawLine(pen2, new Point(screenPoint9.X, screenPoint9.Y), new Point(screenPoint10.X, screenPoint10.Y));
		}
		foreach (WallEdgeSegment item10 in list13.Where((WallEdgeSegment e) => e.IsExterior))
		{
			ScreenPoint screenPoint11 = canvasViewport_0.lULlAuy1jVU(item10.Start);
			ScreenPoint screenPoint12 = canvasViewport_0.lULlAuy1jVU(item10.End);
			drawingContext_0.DrawLine(pen, new Point(screenPoint11.X, screenPoint11.Y), new Point(screenPoint12.X, screenPoint12.Y));
		}
		foreach (IReadOnlyList<DraftPoint> item11 in list2)
		{
			StreamGeometry streamGeometry4 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext4 = streamGeometry4.Open())
			{
				ScreenPoint screenPoint13 = canvasViewport_0.lULlAuy1jVU(item11[0]);
				streamGeometryContext4.BeginFigure(new Point(screenPoint13.X, screenPoint13.Y), isFilled: true, isClosed: true);
				List<Point> list14 = new List<Point>();
				for (int num14 = 1; num14 < item11.Count; num14++)
				{
					ScreenPoint screenPoint14 = canvasViewport_0.lULlAuy1jVU(item11[num14]);
					list14.Add(new Point(screenPoint14.X, screenPoint14.Y));
				}
				streamGeometryContext4.PolyLineTo(list14, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry4).Freeze();
			drawingContext_0.DrawGeometry(brush7, pen6, streamGeometry4);
			if (item11.Count >= 4)
			{
				ScreenPoint screenPoint15 = canvasViewport_0.lULlAuy1jVU(item11[0]);
				ScreenPoint screenPoint16 = canvasViewport_0.lULlAuy1jVU(item11[1]);
				ScreenPoint screenPoint17 = canvasViewport_0.lULlAuy1jVU(item11[2]);
				ScreenPoint screenPoint18 = canvasViewport_0.lULlAuy1jVU(item11[3]);
				drawingContext_0.DrawLine(pen6, new Point(screenPoint15.X, screenPoint15.Y), new Point(screenPoint17.X, screenPoint17.Y));
				drawingContext_0.DrawLine(pen6, new Point(screenPoint16.X, screenPoint16.Y), new Point(screenPoint18.X, screenPoint18.Y));
			}
		}
		foreach (IReadOnlyList<DraftPoint> item12 in list)
		{
			StreamGeometry streamGeometry5 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext5 = streamGeometry5.Open())
			{
				ScreenPoint screenPoint19 = canvasViewport_0.lULlAuy1jVU(item12[0]);
				streamGeometryContext5.BeginFigure(new Point(screenPoint19.X, screenPoint19.Y), isFilled: true, isClosed: true);
				List<Point> list15 = new List<Point>();
				for (int num15 = 1; num15 < item12.Count; num15++)
				{
					ScreenPoint screenPoint20 = canvasViewport_0.lULlAuy1jVU(item12[num15]);
					list15.Add(new Point(screenPoint20.X, screenPoint20.Y));
				}
				streamGeometryContext5.PolyLineTo(list15, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry5).Freeze();
			drawingContext_0.DrawGeometry(brush, null, streamGeometry5);
			drawingContext_0.DrawGeometry(brush6, pen5, streamGeometry5);
		}
		foreach (CanvasPrimitive item13 in primitives.Where((CanvasPrimitive item) => item.Kind == CanvasPrimitiveKind.Opening))
		{
			if (item13.Points.Count < 3)
			{
				continue;
			}
			StreamGeometry streamGeometry6 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext6 = streamGeometry6.Open())
			{
				ScreenPoint screenPoint21 = canvasViewport_0.lULlAuy1jVU(item13.Points[0]);
				streamGeometryContext6.BeginFigure(new Point(screenPoint21.X, screenPoint21.Y), isFilled: true, isClosed: true);
				List<Point> list16 = new List<Point>();
				for (int num16 = 1; num16 < item13.Points.Count; num16++)
				{
					ScreenPoint screenPoint22 = canvasViewport_0.lULlAuy1jVU(item13.Points[num16]);
					list16.Add(new Point(screenPoint22.X, screenPoint22.Y));
				}
				streamGeometryContext6.PolyLineTo(list16, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry6).Freeze();
			drawingContext_0.DrawGeometry(brush2, pen8, streamGeometry6);
			if (item13.Points.Count >= 4)
			{
				ScreenPoint screenPoint23 = canvasViewport_0.lULlAuy1jVU(item13.Points[0]);
				ScreenPoint screenPoint24 = canvasViewport_0.lULlAuy1jVU(item13.Points[1]);
				ScreenPoint screenPoint25 = canvasViewport_0.lULlAuy1jVU(item13.Points[2]);
				ScreenPoint screenPoint26 = canvasViewport_0.lULlAuy1jVU(item13.Points[3]);
				drawingContext_0.DrawLine(pen8, new Point(screenPoint23.X, screenPoint23.Y), new Point(screenPoint25.X, screenPoint25.Y));
				drawingContext_0.DrawLine(pen8, new Point(screenPoint24.X, screenPoint24.Y), new Point(screenPoint26.X, screenPoint26.Y));
			}
		}
		if (visibility != null && !visibility.ShowLabels)
		{
			return;
		}
		double double_ = visibility?.LabelFontSize ?? 9.5;
		Typeface typeface_ = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
		Brush brush9 = ((!bool_0) ? new SolidColorBrush(Color.FromArgb(215, 15, 23, 42)) : new SolidColorBrush(Color.FromArgb(240, byte.MaxValue, byte.MaxValue, byte.MaxValue)));
		((Freezable)brush9).Freeze();
		Pen pen9 = new Pen((!bool_0) ? new SolidColorBrush(Color.FromArgb(120, 148, 163, 184)) : new SolidColorBrush(Color.FromArgb(180, 148, 163, 184)), 0.8);
		((Freezable)pen9).Freeze();
		if ((visibility == null || visibility.ShowColumns) && (visibility == null || visibility.ShowColumnLabels))
		{
			foreach (CanvasPrimitive item14 in primitives.Where((CanvasPrimitive item) => item.Kind == CanvasPrimitiveKind.Column))
			{
				if (!string.IsNullOrWhiteSpace(item14.Label) && item14.Points.Count != 0)
				{
					ScreenPoint screenPoint27 = canvasViewport_0.lULlAuy1jVU(item14.Points[0]);
					D44lkvOdRQv(drawingContext_0, item14.Label, screenPoint27.X, screenPoint27.Y, double_, typeface_, brush_, brush9, pen9);
				}
			}
		}
		if ((visibility == null || visibility.ShowBeams) && (visibility == null || visibility.ShowBeamLabels))
		{
			foreach (CanvasPrimitive item15 in primitives.Where((CanvasPrimitive item) => item.Kind == CanvasPrimitiveKind.Beam))
			{
				if (string.IsNullOrWhiteSpace(item15.Label) || item15.Points.Count < 2)
				{
					continue;
				}
				DraftPoint draftPoint6 = item15.Points[0];
				DraftPoint draftPoint7 = item15.Points[item15.Points.Count - 1];
				if ((draftPoint7 - draftPoint6).Length < 400.0)
				{
					continue;
				}
				ScreenPoint screenPoint28 = canvasViewport_0.lULlAuy1jVU(draftPoint6);
				ScreenPoint screenPoint29 = canvasViewport_0.lULlAuy1jVU(draftPoint7);
				double x = screenPoint29.X - screenPoint28.X;
				double num17 = Math.Atan2(screenPoint29.Y - screenPoint28.Y, x) * 180.0 / Math.PI;
				if (num17 <= 90.0)
				{
					if (!(num17 >= -90.0))
					{
						num17 += 180.0;
					}
				}
				else
				{
					num17 -= 180.0;
				}
				DraftPoint draftPoint_4 = new DraftPoint((draftPoint6.X + draftPoint7.X) * 0.5, (draftPoint6.Y + draftPoint7.Y) * 0.5);
				ScreenPoint screenPoint30 = canvasViewport_0.lULlAuy1jVU(draftPoint_4);
				drawingContext_0.PushTransform(new RotateTransform(num17, screenPoint30.X, screenPoint30.Y));
				D44lkvOdRQv(drawingContext_0, item15.Label, screenPoint30.X, screenPoint30.Y, double_, typeface_, brush_, brush9, pen9);
				drawingContext_0.Pop();
			}
		}
		if ((visibility == null || visibility.ShowWalls) && (visibility == null || visibility.ShowWallLabels))
		{
			foreach (CanvasPrimitive item16 in primitives.Where((CanvasPrimitive item) => item.Kind == CanvasPrimitiveKind.Wall))
			{
				if (string.IsNullOrWhiteSpace(item16.Label) || item16.Points.Count < 2)
				{
					continue;
				}
				DraftPoint draftPoint8 = item16.Points[0];
				DraftPoint draftPoint9 = item16.Points[item16.Points.Count - 1];
				if ((draftPoint9 - draftPoint8).Length < 400.0)
				{
					continue;
				}
				ScreenPoint screenPoint31 = canvasViewport_0.lULlAuy1jVU(draftPoint8);
				ScreenPoint screenPoint32 = canvasViewport_0.lULlAuy1jVU(draftPoint9);
				double x2 = screenPoint32.X - screenPoint31.X;
				double num18 = Math.Atan2(screenPoint32.Y - screenPoint31.Y, x2) * 180.0 / Math.PI;
				if (num18 <= 90.0)
				{
					if (!(num18 >= -90.0))
					{
						num18 += 180.0;
					}
				}
				else
				{
					num18 -= 180.0;
				}
				DraftPoint draftPoint_5 = new DraftPoint((draftPoint8.X + draftPoint9.X) * 0.5, (draftPoint8.Y + draftPoint9.Y) * 0.5);
				ScreenPoint screenPoint33 = canvasViewport_0.lULlAuy1jVU(draftPoint_5);
				drawingContext_0.PushTransform(new RotateTransform(num18, screenPoint33.X, screenPoint33.Y));
				D44lkvOdRQv(drawingContext_0, item16.Label, screenPoint33.X, screenPoint33.Y, double_, typeface_, brush_, brush9, pen9);
				drawingContext_0.Pop();
			}
		}
		if ((visibility == null || visibility.ShowSlabs) && (visibility == null || visibility.ShowSlabLabels))
		{
			Brush brush10 = ((!bool_0) ? new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)) : new SolidColorBrush(Color.FromArgb(235, 241, 245, 249)));
			((Freezable)brush10).Freeze();
			Pen pen10 = new Pen((!bool_0) ? new SolidColorBrush(Color.FromArgb(180, 56, 189, 248)) : new SolidColorBrush(Color.FromArgb(200, 2, 132, 199)), 1.0);
			((Freezable)pen10).Freeze();
			Pen pen11 = new Pen((!bool_0) ? new SolidColorBrush(Color.FromArgb(230, 245, 158, 11)) : new SolidColorBrush(Color.FromArgb(230, 217, 119, 6)), 1.3);
			((Freezable)pen11).Freeze();
			foreach (CanvasPrimitive item17 in primitives.Where((CanvasPrimitive item) => item.Kind == CanvasPrimitiveKind.Slab))
			{
				if (item17.Points.Count >= 3)
				{
					string string_ = (string.IsNullOrWhiteSpace(item17.Label) ? "S100 (t=100)" : item17.Label);
					Pen pen_ = ((!(Math.Abs(item17.BaseOffsetMm) > 0.01)) ? pen10 : pen11);
					double num19 = 0.0;
					double num20 = 0.0;
					double num21 = 0.0;
					int count = item17.Points.Count;
					for (int num22 = 0; num22 < count; num22++)
					{
						DraftPoint draftPoint10 = item17.Points[num22];
						DraftPoint draftPoint11 = item17.Points[(num22 + 1) % count];
						double num23 = draftPoint10.X * draftPoint11.Y - draftPoint11.X * draftPoint10.Y;
						num21 += num23;
						num19 += (draftPoint10.X + draftPoint11.X) * num23;
						num20 += (draftPoint10.Y + draftPoint11.Y) * num23;
					}
					DraftPoint draftPoint_6 = ((!(Math.Abs(num21) <= 0.0001)) ? new DraftPoint(num19 / (num21 * 3.0), num20 / (num21 * 3.0)) : new DraftPoint(item17.Points.Average((DraftPoint pt) => pt.X), item17.Points.Average((DraftPoint pt) => pt.Y)));
					ScreenPoint screenPoint34 = canvasViewport_0.lULlAuy1jVU(draftPoint_6);
					D44lkvOdRQv(drawingContext_0, string_, screenPoint34.X, screenPoint34.Y, double_, typeface_, brush_, brush10, pen_);
				}
			}
		}
		if ((visibility != null && !visibility.ShowFoundations) || (visibility != null && !visibility.ShowFoundationLabels))
		{
			return;
		}
		foreach (CanvasPrimitive item18 in primitives.Where((CanvasPrimitive item) => item.Kind == CanvasPrimitiveKind.Foundation))
		{
			if (!string.IsNullOrWhiteSpace(item18.Label) && item18.Points.Count != 0)
			{
				ScreenPoint screenPoint35 = canvasViewport_0.lULlAuy1jVU(item18.Points[0]);
				D44lkvOdRQv(drawingContext_0, item18.Label, screenPoint35.X, screenPoint35.Y, double_, typeface_, brush_, brush9, pen9);
			}
		}
	}

	private static void D44lkvOdRQv(DrawingContext drawingContext_0, string string_0, double double_0, double double_1, double double_2, Typeface typeface_0, Brush brush_0, Brush brush_1, Pen pen_0)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		FormattedText formattedText = new FormattedText(string_0, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface_0, double_2, brush_0, 1.0);
		double num = Math.Max(3.0, double_2 * 0.35);
		double num2 = Math.Max(1.5, double_2 * 0.15);
		double num3 = formattedText.Width + num * 2.0;
		double num4 = formattedText.Height + num2 * 2.0;
		Rect rectangle = new Rect(double_0 - num3 * 0.5, double_1 - num4 * 0.5, num3, num4);
		drawingContext_0.DrawRoundedRectangle(brush_1, pen_0, rectangle, 3.0, 3.0);
		drawingContext_0.DrawText(formattedText, new Point(rectangle.X + num, rectangle.Y + num2));
	}

	private static bool xqblkBeO2Ta(DraftSegment draftSegment_0, List<IReadOnlyList<DraftPoint>> list_0)
	{
		DraftVector2 draftVector2 = draftSegment_0.Direction.Mt9lgurumdG();
		DraftVector2 draftVector22 = new DraftVector2(0.0 - draftVector2.Y, draftVector2.X);
		DraftPoint draftPoint2 = draftSegment_0.Midpoint();
		double num = 75.0;
		DraftPoint loI0k5lg2Z3RJo5lEPGj_ = draftPoint2 + new DraftVector2(draftVector22.X * num, draftVector22.Y * num);
		DraftPoint draftPoint_2 = draftPoint2 + new DraftVector2(draftVector22.X * -75.0, draftVector22.Y * -75.0);
		bool flag = UOmlkGQsHIe(loI0k5lg2Z3RJo5lEPGj_, list_0);
		bool flag2 = UOmlkGQsHIe(draftPoint_2, list_0);
		if (!flag)
		{
			return true;
		}
		return !flag2;
	}

	private static bool UOmlkGQsHIe(DraftPoint draftPoint_0, List<IReadOnlyList<DraftPoint>> list_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			if (VFolkhUGpn9(draftPoint_0, list_0[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static bool VFolkhUGpn9(DraftPoint draftPoint_0, IReadOnlyList<DraftPoint> ireadOnlyList_0, double double_0 = 5.0)
	{
		if (ireadOnlyList_0.Count >= 3)
		{
			for (int i = 0; i < ireadOnlyList_0.Count; i++)
			{
				DraftPoint draftPoint_1 = ireadOnlyList_0[i];
				DraftPoint draftPoint_2 = ireadOnlyList_0[(i + 1) % ireadOnlyList_0.Count];
				if (!(new DraftSegment(draftPoint_1, draftPoint_2).p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) > double_0))
				{
					return true;
				}
			}
			bool flag = false;
			int num = 0;
			int index = ireadOnlyList_0.Count - 1;
			while (num < ireadOnlyList_0.Count)
			{
				if (ireadOnlyList_0[num].Y > draftPoint_0.Y != ireadOnlyList_0[index].Y > draftPoint_0.Y && draftPoint_0.X < (ireadOnlyList_0[index].X - ireadOnlyList_0[num].X) * (draftPoint_0.Y - ireadOnlyList_0[num].Y) / (ireadOnlyList_0[index].Y - ireadOnlyList_0[num].Y) + ireadOnlyList_0[num].X)
				{
					flag = !flag;
				}
				index = num++;
			}
			return flag;
		}
		return false;
	}

	private static List<DraftSegment> GuLlkwyGbCn(DraftSegment draftSegment_0, List<CanvasPrimitive> list_0, int int_0, List<IReadOnlyList<DraftPoint>> list_1)
	{
		List<DraftSegment> list = new List<DraftSegment> { draftSegment_0 };
		foreach (IReadOnlyList<DraftPoint> item in list_1)
		{
			list = tE4lkQhLtUh(list, item);
			if (list.Count == 0)
			{
				break;
			}
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			if (i == int_0)
			{
				continue;
			}
			CanvasPrimitive fRVXxBlohO0Cdyh8Xaw9 = list_0[i];
			if (fRVXxBlohO0Cdyh8Xaw9.DisplayPoints.Count >= 3)
			{
				list = tE4lkQhLtUh(list, fRVXxBlohO0Cdyh8Xaw9.DisplayPoints);
				if (list.Count == 0)
				{
					break;
				}
			}
		}
		return list;
	}

	private static List<DraftSegment> tE4lkQhLtUh(List<DraftSegment> list_0, IReadOnlyList<DraftPoint> ireadOnlyList_0)
	{
		if (ireadOnlyList_0.Count >= 3)
		{
			List<DraftSegment> list = new List<DraftSegment>();
			{
				foreach (DraftSegment item in list_0)
				{
					if (!(item.Length >= 1.0))
					{
						continue;
					}
					List<double> list2 = new List<double> { 0.0, 1.0 };
					for (int i = 0; i < ireadOnlyList_0.Count; i++)
					{
						DraftPoint loI0k5lg2Z3RJo5lEPGj_ = ireadOnlyList_0[i];
						DraftPoint draftPoint_2 = ireadOnlyList_0[(i + 1) % ireadOnlyList_0.Count];
						if (amWlk6bQOEX(draftSegment_1: new DraftSegment(loI0k5lg2Z3RJo5lEPGj_, draftPoint_2), draftSegment_0: item, double_0: out var double_, double_1: out var _) && double_ > 0.001 && double_ < 0.999)
						{
							list2.Add(double_);
						}
					}
					list2.Sort();
					List<double> list3 = new List<double>();
					for (int j = 0; j < list2.Count; j++)
					{
						if (list3.Count == 0 || Math.Abs(list2[j] - list3[list3.Count - 1]) > 0.005)
						{
							list3.Add(list2[j]);
						}
					}
					for (int k = 0; k < list3.Count - 1; k++)
					{
						double num = list3[k];
						double num2 = list3[k + 1];
						if (!(num2 - num >= 0.005))
						{
							continue;
						}
						double num3 = (num + num2) * 0.5;
						if (!QYolkrW1VM8(new DraftPoint(item.Start.X + num3 * (item.End.X - item.Start.X), item.Start.Y + num3 * (item.End.Y - item.Start.Y)), ireadOnlyList_0, 2.0))
						{
							DraftPoint draftPoint2 = new DraftPoint(item.Start.X + num * (item.End.X - item.Start.X), item.Start.Y + num * (item.End.Y - item.Start.Y));
							DraftPoint draftPoint3 = new DraftPoint(item.Start.X + num2 * (item.End.X - item.Start.X), item.Start.Y + num2 * (item.End.Y - item.Start.Y));
							if ((draftPoint3 - draftPoint2).Length >= 5.0)
							{
								list.Add(new DraftSegment(draftPoint2, draftPoint3));
							}
						}
					}
				}
				return list;
			}
		}
		return list_0;
	}

	private static bool amWlk6bQOEX(DraftSegment draftSegment_0, DraftSegment draftSegment_1, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double x = draftSegment_0.Start.X;
		double y = draftSegment_0.Start.Y;
		double x2 = draftSegment_0.End.X;
		double y2 = draftSegment_0.End.Y;
		double x3 = draftSegment_1.Start.X;
		double y3 = draftSegment_1.Start.Y;
		double x4 = draftSegment_1.End.X;
		double y4 = draftSegment_1.End.Y;
		double num = (x - x2) * (y3 - y4) - (y - y2) * (x3 - x4);
		if (Math.Abs(num) >= 1E-06)
		{
			double_0 = ((x - x3) * (y3 - y4) - (y - y3) * (x3 - x4)) / num;
			double_1 = (0.0 - ((x - x2) * (y - y3) - (y - y2) * (x - x3))) / num;
			if (double_0 < 0.0 || !(double_0 <= 1.0) || !(double_1 >= 0.0))
			{
				return false;
			}
			return double_1 <= 1.0;
		}
		return false;
	}

	private static bool QYolkrW1VM8(DraftPoint draftPoint_0, IReadOnlyList<DraftPoint> ireadOnlyList_0, double double_0 = 1.0)
	{
		if (ireadOnlyList_0.Count >= 3)
		{
			bool flag = false;
			int num = 0;
			int index = ireadOnlyList_0.Count - 1;
			while (num < ireadOnlyList_0.Count)
			{
				if (ireadOnlyList_0[num].Y > draftPoint_0.Y != ireadOnlyList_0[index].Y > draftPoint_0.Y && draftPoint_0.X < (ireadOnlyList_0[index].X - ireadOnlyList_0[num].X) * (draftPoint_0.Y - ireadOnlyList_0[num].Y) / (ireadOnlyList_0[index].Y - ireadOnlyList_0[num].Y) + ireadOnlyList_0[num].X)
				{
					flag = !flag;
				}
				index = num++;
			}
			if (flag)
			{
				for (int i = 0; i < ireadOnlyList_0.Count; i++)
				{
					DraftPoint draftPoint_1 = ireadOnlyList_0[i];
					DraftPoint draftPoint_2 = ireadOnlyList_0[(i + 1) % ireadOnlyList_0.Count];
					if (!(new DraftSegment(draftPoint_1, draftPoint_2).p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) > double_0))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool eValkXjYb1j(DraftSegment draftSegment_0, DraftSegment draftSegment_1, out DraftPoint draftPoint_0)
	{
		draftPoint_0 = default;
		double x = draftSegment_0.Start.X;
		double y = draftSegment_0.Start.Y;
		double x2 = draftSegment_0.End.X;
		double y2 = draftSegment_0.End.Y;
		double x3 = draftSegment_1.Start.X;
		double y3 = draftSegment_1.Start.Y;
		double x4 = draftSegment_1.End.X;
		double y4 = draftSegment_1.End.Y;
		double num = (x - x2) * (y3 - y4) - (y - y2) * (x3 - x4);
		if (Math.Abs(num) >= 1E-06)
		{
			double num2 = ((x - x3) * (y3 - y4) - (y - y3) * (x3 - x4)) / num;
			double num3 = (0.0 - ((x - x2) * (y - y3) - (y - y2) * (x - x3))) / num;
			if (num2 < -0.01 || !(num2 <= 1.01) || !(num3 >= -0.01) || !(num3 <= 1.01))
			{
				return false;
			}
			double num4 = Math.Max(0.0, Math.Min(1.0, num2));
			draftPoint_0 = new DraftPoint(x + num4 * (x2 - x), y + num4 * (y2 - y));
			return true;
		}
		return false;
	}

	internal static bool tF59LBQ2wbGCfYSDcIj9()
	{
		return mwqqWdQ2hVpQneqLhk05 == null;
	}
}
