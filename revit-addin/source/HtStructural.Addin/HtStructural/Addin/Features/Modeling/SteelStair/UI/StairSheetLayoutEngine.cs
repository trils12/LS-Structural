using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairSheetLayoutEngine
{
	internal static object aiaiKuQ3oR7J6JgeVSp3;

	private static System.Windows.Point? yaBeuGq9gss(List<Rect> list_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		List<double> list = new List<double> { double_2 };
		List<double> list2 = new List<double> { double_4 };
		foreach (Rect item in list_0)
		{
			Rect current = item;
			list.Add(current.Right + 12.0);
			list.Add(current.Left);
			list2.Add(current.Y + current.Height);
			list2.Add(current.Y - 12.0);
		}
		System.Windows.Point? result = null;
		foreach (double item2 in from v in list2.Distinct()
			orderby v descending
			select v)
		{
			if (item2 > double_4 + 1E-06 || item2 - double_1 < double_5 - 1E-06)
			{
				continue;
			}
			foreach (double item3 in from v in list.Distinct()
				orderby v
				select v)
			{
				if (item3 < double_2 - 1E-06 || item3 + double_0 > double_3 + 1E-06)
				{
					continue;
				}
				Rect val = new Rect(item3, item2 - double_1, double_0, double_1);
				bool flag = false;
				foreach (Rect item4 in list_0)
				{
					Rect current4 = item4;
					Rect val2 = new Rect(current4.X - 12.0 + 0.01, current4.Y - 12.0 + 0.01, current4.Width + 24.0 - 0.02, current4.Height + 24.0 - 0.02);
					if (val2.IntersectsWith(val))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					result = new Point(item3, item2);
					break;
				}
			}
			if (result.HasValue)
			{
				break;
			}
		}
		return result;
	}

	public static List<StairSheetPage> A5jeuhwivXS(StairDrawingSet stairDrawingSet_0, SteelStairDesign steelStairDesign_0)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		List<StairSheetPage> list = new List<StairSheetPage>();
		if (stairDrawingSet_0 == null || stairDrawingSet_0.Views.Count == 0)
		{
			return list;
		}
		object obj;
		if (steelStairDesign_0 != null)
		{
			obj = steelStairDesign_0.Drawing;
			if (obj != null)
			{
				goto IL_002a;
			}
		}
		else
		{
			obj = null;
		}
		obj = new SteelStairDrawingSettings();
		goto IL_002a;
		IL_002a:
		SteelStairDrawingSettings steelStairDrawingSettings = (SteelStairDrawingSettings)obj;
		steelStairDrawingSettings.GetPaperSize(out var width, out var height);
		int num = Math.Max(1, steelStairDrawingSettings.PlanScale);
		double num2 = 29.0;
		double double_ = width - 10.0 - 4.0;
		double num3 = height - 10.0 - 4.0;
		double double_2 = 44.0;
		StairSheetPage stairSheetPage = BKFeuwZ8Qhs(list, width, height, num);
		List<Rect> list2 = new List<Rect>();
		foreach (StairDrawingView view in stairDrawingSet_0.Views)
		{
			Rect sourceBounds = view.bZge8yv7fnc();
			if (!sourceBounds.IsEmpty)
			{
				double num4 = Math.Max(1, view.Scale);
				double num5 = sourceBounds.Width / num4;
				double num6 = sourceBounds.Height / num4;
				System.Windows.Point? val = yaBeuGq9gss(list2, num5, num6, num2, double_, num3, double_2);
				if (!val.HasValue && list2.Count > 0)
				{
					stairSheetPage = BKFeuwZ8Qhs(list, width, height, num);
					list2.Clear();
					val = yaBeuGq9gss(list2, num5, num6, num2, double_, num3, double_2);
				}
				Point val2 = val ?? new Point(num2, num3);
				double x = val2.X;
				double y = val2.Y;
				list2.Add(new Rect(x, y - num6, num5, num6));
				StairViewEdit stairViewEdit = steelStairDesign_0?.pbYetkjicJl(view.Key);
				double num7 = x + (stairViewEdit?.BlockDx ?? 0.0);
				double num8 = y - num6 + (stairViewEdit?.BlockDy ?? 0.0);
				double k = (double)num / num4;
				StairViewPlacement stairViewPlacement = new StairViewPlacement
				{
					ViewKey = view.Key,
					ViewName = view.DisplayName,
					ViewScale = view.Scale,
					K = k,
					OffsetX = num7 * (double)num,
					OffsetY = num8 * (double)num,
					SourceBounds = sourceBounds,
					PaperRect = new Rect(num7, num8, num5, num6)
				};
				stairSheetPage.Placements.Add(stairViewPlacement);
				KoQeuQjscto(view.Scene, stairSheetPage.Scene, stairViewPlacement);
			}
		}
		list.RemoveAll((StairSheetPage item) => item.Placements.Count == 0);
		for (int num9 = 0; num9 < list.Count; num9++)
		{
			list[num9].Index = num9 + 1;
			list[num9].Count = list.Count;
			list[num9].Title = string.Join(", ", list[num9].Placements.Select((StairViewPlacement item) => item.ViewName));
		}
		return list;
	}

	private static StairSheetPage BKFeuwZ8Qhs(List<StairSheetPage> list_0, double double_0, double double_1, int int_0)
	{
		StairSheetPage stairSheetPage = new StairSheetPage
		{
			PaperWidthMm = double_0,
			PaperHeightMm = double_1,
			FrameScale = int_0
		};
		list_0.Add(stairSheetPage);
		return stairSheetPage;
	}

	public static void KoQeuQjscto(DrawingScene drawingScene_0, DrawingScene drawingScene_1, StairViewPlacement stairViewPlacement_0)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		double k = stairViewPlacement_0.K;
		foreach (SceneLine line in drawingScene_0.Lines)
		{
			Point val = Y69eu6tpCYD(line.X1, line.Y1);
			Point val2 = Y69eu6tpCYD(line.X2, line.Y2);
			drawingScene_1.Lines.Add(new SceneLine
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Layer = line.Layer,
				fswsmQdDQEI = line.fswsmQdDQEI,
				Symbol = line.Symbol,
				PLesm6YV1ye = line.PLesm6YV1ye
			});
		}
		foreach (ScenePolyline poly in drawingScene_0.Polys)
		{
			ScenePolyline scenePolyline = new ScenePolyline
			{
				kjdsmf7ri0R = poly.kjdsmf7ri0R,
				Fill = poly.Fill,
				Layer = poly.Layer,
				JSxsmINC5fp = poly.JSxsmINC5fp,
				Symbol = poly.Symbol,
				uVismWraRWF = poly.uVismWraRWF
			};
			foreach (Point item in poly.gl8sm2foyLO)
			{
				Point current3 = item;
				scenePolyline.gl8sm2foyLO.Add(Y69eu6tpCYD(current3.X, current3.Y));
			}
			scenePolyline.PeIsmy7IOYS.AddRange(poly.PeIsmy7IOYS);
			drawingScene_1.Polys.Add(scenePolyline);
		}
		foreach (SceneCircle circle in drawingScene_0.Circles)
		{
			Point val3 = Y69eu6tpCYD(circle.CX, circle.CY);
			drawingScene_1.Circles.Add(new SceneCircle
			{
				CX = val3.X,
				CY = val3.Y,
				R = circle.R * k,
				Fill = circle.Fill,
				Layer = circle.Layer,
				FYQsm1I9AK3 = circle.FYQsm1I9AK3,
				Symbol = circle.Symbol,
				DcPsm7lB4LY = circle.DcPsm7lB4LY
			});
		}
		foreach (SceneText text in drawingScene_0.Texts)
		{
			Point val4 = Y69eu6tpCYD(text.X, text.Y);
			drawingScene_1.Texts.Add(new SceneText
			{
				X = val4.X,
				Y = val4.Y,
				Text = text.Text,
				Height = text.Height * k,
				Layer = text.Layer,
				Align = text.Align,
				omusmaMeFcL = text.omusmaMeFcL,
				Underline = text.Underline,
				IbssmKhcXGS = text.IbssmKhcXGS
			});
		}
		foreach (SceneDimension dim in drawingScene_0.Dims)
		{
			Point val5 = Y69eu6tpCYD(dim.X1, dim.Y1);
			Point val6 = Y69eu6tpCYD(dim.X2, dim.Y2);
			Point val7;
			double n0AsmoeEyRh;
			if (!(dim.Orientation == "H"))
			{
				if (dim.Orientation == "V")
				{
					val7 = Y69eu6tpCYD(dim.N0AsmoeEyRh, 0.0);
					n0AsmoeEyRh = val7.X;
				}
				else
				{
					n0AsmoeEyRh = dim.N0AsmoeEyRh * k;
				}
			}
			else
			{
				val7 = Y69eu6tpCYD(0.0, dim.N0AsmoeEyRh);
				n0AsmoeEyRh = val7.Y;
			}
			drawingScene_1.Dims.Add(new SceneDimension
			{
				X1 = val5.X,
				Y1 = val5.Y,
				X2 = val6.X,
				Y2 = val6.Y,
				N0AsmoeEyRh = n0AsmoeEyRh,
				Text = dim.Text,
				Orientation = dim.Orientation,
				Layer = dim.Layer,
				XYSsmklBOOc = ((dim.XYSsmklBOOc <= 1E-09) ? 1.0 : dim.XYSsmklBOOc) / k
			});
		}
		foreach (SceneLeader leader in drawingScene_0.Leaders)
		{
			SceneLeader sceneLeader = new SceneLeader
			{
				Layer = leader.Layer,
				zvmsmpKLeg6 = leader.zvmsmpKLeg6
			};
			foreach (Point item2 in leader.gY6smd5Z7uL)
			{
				Point current8 = item2;
				sceneLeader.gY6smd5Z7uL.Add(Y69eu6tpCYD(current8.X, current8.Y));
			}
			drawingScene_1.Leaders.Add(sceneLeader);
		}
		Point Y69eu6tpCYD(double double_0, double double_1)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return stairViewPlacement_0.zJreuL0t6oH(double_0, double_1);
		}
	}

	internal static bool SuNOWlQ3klrbZ0hX0SXk()
	{
		return aiaiKuQ3oR7J6JgeVSp3 == null;
	}
}
