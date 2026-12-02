using System;
using System.Collections.Generic;
using System.Windows;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public static class SceneComposer
{
	private static object sL7SS3QcfnOqCKlJFZZ2;

	public static Rect HWWeIPXpxwo(DrawingScene drawingScene_0)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		double hmCJi9SIsD1 = double.MaxValue;
		double ouPJimIehr0 = double.MaxValue;
		double nF7JixhxFHE = double.MinValue;
		double Vf4Jij8iuRS = double.MinValue;
		Action<double, double> action = (double x, double y) =>
		{
			if (!(x >= hmCJi9SIsD1))
			{
				hmCJi9SIsD1 = x;
			}
			if (!(x <= nF7JixhxFHE))
			{
				nF7JixhxFHE = x;
			}
			if (!(y >= ouPJimIehr0))
			{
				ouPJimIehr0 = y;
			}
			if (y > Vf4Jij8iuRS)
			{
				Vf4Jij8iuRS = y;
			}
		};
		foreach (SceneLine line in drawingScene_0.Lines)
		{
			action(line.X1, line.Y1);
			action(line.X2, line.Y2);
		}
		foreach (ScenePolyline poly in drawingScene_0.Polys)
		{
			foreach (Point item in poly.gl8sm2foyLO)
			{
				Point current2 = item;
				action(current2.X, current2.Y);
			}
		}
		foreach (SceneCircle circle in drawingScene_0.Circles)
		{
			action(circle.CX - circle.R, circle.CY - circle.R);
			action(circle.CX + circle.R, circle.CY + circle.R);
		}
		foreach (SceneLeader leader in drawingScene_0.Leaders)
		{
			foreach (Point item2 in leader.gY6smd5Z7uL)
			{
				Point current4 = item2;
				action(current4.X, current4.Y);
			}
		}
		foreach (SceneDimension dim in drawingScene_0.Dims)
		{
			action(dim.X1, dim.Y1);
			action(dim.X2, dim.Y2);
			double n0AsmoeEyRh = dim.N0AsmoeEyRh;
			if (!(dim.Orientation == "V"))
			{
				action(dim.X1, n0AsmoeEyRh);
				action(dim.X2, n0AsmoeEyRh);
			}
			else
			{
				action(n0AsmoeEyRh, dim.Y1);
				action(n0AsmoeEyRh, dim.Y2);
			}
		}
		foreach (SceneText text in drawingScene_0.Texts)
		{
			double num = (double)(text.Text ?? "").Length * text.Height * 0.55;
			double height = text.Height;
			double arg = text.X;
			double arg2 = text.X;
			if (!(text.Align == "CENTER"))
			{
				if (text.Align == "RIGHT")
				{
					arg = text.X - num;
				}
				else
				{
					arg2 = text.X + num;
				}
			}
			else
			{
				arg = text.X - num / 2.0;
				arg2 = text.X + num / 2.0;
			}
			if (Math.Abs(text.omusmaMeFcL) <= 45.0)
			{
				action(arg, text.Y - height * 0.2);
				action(arg2, text.Y + height * 1.2);
			}
			else
			{
				action(text.X - height, text.Y - num / 2.0);
				action(text.X + height, text.Y + num / 2.0);
			}
		}
		if (hmCJi9SIsD1 <= nF7JixhxFHE)
		{
			return new Rect(hmCJi9SIsD1, ouPJimIehr0, nF7JixhxFHE - hmCJi9SIsD1, Vf4Jij8iuRS - ouPJimIehr0);
		}
		return Rect.Empty;
	}

	public static void Ue1eIRE5S7j(DrawingScene drawingScene_0, DrawingScene drawingScene_1, double double_0, double double_1)
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		foreach (SceneLine line in drawingScene_0.Lines)
		{
			drawingScene_1.Lines.Add(new SceneLine
			{
				X1 = line.X1 + double_0,
				Y1 = line.Y1 + double_1,
				X2 = line.X2 + double_0,
				Y2 = line.Y2 + double_1,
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
				scenePolyline.gl8sm2foyLO.Add(new Point(current3.X + double_0, current3.Y + double_1));
			}
			scenePolyline.PeIsmy7IOYS.AddRange(poly.PeIsmy7IOYS);
			drawingScene_1.Polys.Add(scenePolyline);
		}
		foreach (SceneCircle circle in drawingScene_0.Circles)
		{
			drawingScene_1.Circles.Add(new SceneCircle
			{
				CX = circle.CX + double_0,
				CY = circle.CY + double_1,
				R = circle.R,
				Fill = circle.Fill,
				Layer = circle.Layer,
				FYQsm1I9AK3 = circle.FYQsm1I9AK3,
				Symbol = circle.Symbol,
				DcPsm7lB4LY = circle.DcPsm7lB4LY
			});
		}
		foreach (SceneText text in drawingScene_0.Texts)
		{
			drawingScene_1.Texts.Add(new SceneText
			{
				X = text.X + double_0,
				Y = text.Y + double_1,
				Text = text.Text,
				Height = text.Height,
				Layer = text.Layer,
				Align = text.Align,
				omusmaMeFcL = text.omusmaMeFcL,
				Underline = text.Underline,
				IbssmKhcXGS = text.IbssmKhcXGS
			});
		}
		foreach (SceneDimension dim in drawingScene_0.Dims)
		{
			double n0AsmoeEyRh = ((dim.Orientation == "V") ? (dim.N0AsmoeEyRh + double_0) : (dim.N0AsmoeEyRh + double_1));
			drawingScene_1.Dims.Add(new SceneDimension
			{
				X1 = dim.X1 + double_0,
				Y1 = dim.Y1 + double_1,
				X2 = dim.X2 + double_0,
				Y2 = dim.Y2 + double_1,
				N0AsmoeEyRh = n0AsmoeEyRh,
				Text = dim.Text,
				Orientation = dim.Orientation,
				Layer = dim.Layer,
				XYSsmklBOOc = dim.XYSsmklBOOc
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
				sceneLeader.gY6smd5Z7uL.Add(new Point(current8.X + double_0, current8.Y + double_1));
			}
			drawingScene_1.Leaders.Add(sceneLeader);
		}
	}

	public static bool IsEmpty(DrawingScene s)
	{
		return s.Lines.Count + s.Polys.Count + s.Circles.Count + s.Texts.Count + s.Dims.Count + s.Leaders.Count == 0;
	}

	public static void VGMeIJXtlca(DrawingScene drawingScene_0, DrawingScene drawingScene_1, double double_0, double double_1, double double_2)
	{
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		Func<Point, Point> func = (Point p) =>
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			return new Point(p.X * double_0 + double_1, p.Y * double_0 + double_2);
		};
		foreach (SceneLine line in drawingScene_0.Lines)
		{
			drawingScene_1.Lines.Add(new SceneLine
			{
				X1 = line.X1 * double_0 + double_1,
				Y1 = line.Y1 * double_0 + double_2,
				X2 = line.X2 * double_0 + double_1,
				Y2 = line.Y2 * double_0 + double_2,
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
				scenePolyline.gl8sm2foyLO.Add(func(item));
			}
			scenePolyline.PeIsmy7IOYS.AddRange(poly.PeIsmy7IOYS);
			drawingScene_1.Polys.Add(scenePolyline);
		}
		foreach (SceneCircle circle in drawingScene_0.Circles)
		{
			drawingScene_1.Circles.Add(new SceneCircle
			{
				CX = circle.CX * double_0 + double_1,
				CY = circle.CY * double_0 + double_2,
				R = circle.R * double_0,
				Fill = circle.Fill,
				Layer = circle.Layer,
				FYQsm1I9AK3 = circle.FYQsm1I9AK3,
				Symbol = circle.Symbol,
				DcPsm7lB4LY = circle.DcPsm7lB4LY
			});
		}
		foreach (SceneText text in drawingScene_0.Texts)
		{
			drawingScene_1.Texts.Add(new SceneText
			{
				X = text.X * double_0 + double_1,
				Y = text.Y * double_0 + double_2,
				Text = text.Text,
				Height = text.Height * double_0,
				Layer = text.Layer,
				Align = text.Align,
				omusmaMeFcL = text.omusmaMeFcL,
				Underline = text.Underline,
				IbssmKhcXGS = text.IbssmKhcXGS
			});
		}
		foreach (SceneDimension dim in drawingScene_0.Dims)
		{
			double n0AsmoeEyRh = ((dim.Orientation == "V") ? (dim.N0AsmoeEyRh * double_0 + double_1) : (dim.N0AsmoeEyRh * double_0 + double_2));
			double xYSsmklBOOc = ((dim.XYSsmklBOOc <= 1E-09) ? 1.0 : dim.XYSsmklBOOc) / double_0;
			drawingScene_1.Dims.Add(new SceneDimension
			{
				X1 = dim.X1 * double_0 + double_1,
				Y1 = dim.Y1 * double_0 + double_2,
				X2 = dim.X2 * double_0 + double_1,
				Y2 = dim.Y2 * double_0 + double_2,
				N0AsmoeEyRh = n0AsmoeEyRh,
				Text = dim.Text,
				Orientation = dim.Orientation,
				Layer = dim.Layer,
				XYSsmklBOOc = xYSsmklBOOc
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
				sceneLeader.gY6smd5Z7uL.Add(func(item2));
			}
			drawingScene_1.Leaders.Add(sceneLeader);
		}
	}

	public static DrawingScene itOeIDt3vK0(IList<KeyValuePair<DrawingScene, double>> ilist_0, double double_0, double double_1)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene drawingScene = new DrawingScene();
		double num = 0.0;
		foreach (KeyValuePair<DrawingScene, double> item in ilist_0)
		{
			if (item.Key != null && !IsEmpty(item.Key))
			{
				Rect val = HWWeIPXpxwo(item.Key);
				if (!val.IsEmpty)
				{
					double num2 = double_0 / Math.Max(1.0, item.Value);
					VGMeIJXtlca(item.Key, drawingScene, num2, num - val.X * num2, (0.0 - val.Y) * num2);
					num += val.Width * num2 + double_1 * double_0;
				}
			}
		}
		return drawingScene;
	}

	internal static bool QSC3RlQcIK8xWcgvnshK()
	{
		return sL7SS3QcfnOqCKlJFZZ2 == null;
	}
}
