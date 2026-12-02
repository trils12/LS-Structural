using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public sealed class PaperSceneWriter
{
	[CompilerGenerated]
	private readonly DrawingScene rVQeIcebjPC = new DrawingScene();

	[CompilerGenerated]
	private readonly double ue3eITjY4Fi;

	internal static object v7ytKsQcXUUmdbPwmpwC;

	public DrawingScene Scene
	{
		[CompilerGenerated]
		get
		{
			return rVQeIcebjPC;
		}
	}

	public double Scale
	{
		[CompilerGenerated]
		get
		{
			return ue3eITjY4Fi;
		}
	}

	public static double TextMm => Math.Max(1.8, RevitDraftingRenderer.BaseTextMm);

	public static double TitleMm => Math.Max(RevitDraftingRenderer.TitleTextMm, TextMm * 1.5);

	public static double SmallMm => Math.Max(1.5, TextMm * 0.8);

	public PaperSceneWriter(double double_1)
	{
		ue3eITjY4Fi = Math.Max(1.0, double_1);
	}

	public double P(double paperMm)
	{
		return paperMm * Scale;
	}

	public void Line(double x1, double y1, double x2, double y2, string layer = "HT_net thay", string style = "SOLID")
	{
		if (Math.Abs(x1 - x2) >= 1E-06 || !(Math.Abs(y1 - y2) < 1E-06))
		{
			Scene.Lines.Add(new SceneLine
			{
				X1 = x1,
				Y1 = y1,
				X2 = x2,
				Y2 = y2,
				Layer = layer,
				fswsmQdDQEI = style
			});
		}
	}

	public void UaUeIUksIMB(IEnumerable<Point> ienumerable_0, bool bool_0, string string_0 = "HT_net thay", string string_1 = "SOLID", string string_2 = "")
	{
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = bool_0,
			Layer = string_0,
			JSxsmINC5fp = string_1,
			Fill = (string_2 ?? "")
		};
		scenePolyline.gl8sm2foyLO.AddRange(ienumerable_0);
		if (scenePolyline.gl8sm2foyLO.Count >= 2)
		{
			Scene.Polys.Add(scenePolyline);
		}
	}

	public void Rect(double minX, double minY, double maxX, double maxY, string layer = "HT_net thay", string style = "SOLID")
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (maxX - minX >= 1E-06 && maxY - minY >= 1E-06)
		{
			UaUeIUksIMB(new Point[4]
			{
				new Point(minX, minY),
				new Point(maxX, minY),
				new Point(maxX, maxY),
				new Point(minX, maxY)
			}, bool_0: true, layer, style);
		}
	}

	public void Circle(double cx, double cy, double r, string layer = "HT_net thay", string fill = "")
	{
		if (r > 1E-06)
		{
			Scene.Circles.Add(new SceneCircle
			{
				CX = cx,
				CY = cy,
				R = r,
				Layer = layer,
				Fill = (fill ?? "")
			});
		}
	}

	public void Text(double x, double y, string text, double paperMm = 0.0, string align = "CENTER", double angle = 0.0, string layer = "HT_text", bool underline = false)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (!(paperMm > 0.0))
			{
				paperMm = TextMm;
			}
			Scene.Texts.Add(new SceneText
			{
				X = x,
				Y = y,
				Text = text,
				Height = P(paperMm),
				Align = align,
				omusmaMeFcL = angle,
				Layer = layer,
				Underline = underline
			});
		}
	}

	public void Title(double cx, double y, string title, string subtitle = "")
	{
		Text(cx, y, title, TitleMm, "CENTER", 0.0, "HT_Name", underline: true);
		string text = "TL 1:" + Scale.ToString("0.##", CultureInfo.InvariantCulture);
		if (!string.IsNullOrWhiteSpace(subtitle))
		{
			text = subtitle + "   " + text;
		}
		Text(cx, y - P(TitleMm * 0.5 + TextMm + 1.2), text, TextMm);
	}

	public void DimH(double x1, double y1, double x2, double y2, double posY, string text = "")
	{
		if (Math.Abs(x2 - x1) >= 0.5)
		{
			Scene.Dims.Add(new SceneDimension
			{
				X1 = x1,
				Y1 = y1,
				X2 = x2,
				Y2 = y2,
				N0AsmoeEyRh = posY,
				Orientation = "H",
				Text = (text ?? ""),
				Layer = "HT_dim"
			});
		}
	}

	public void DimV(double x1, double y1, double x2, double y2, double posX, string text = "")
	{
		if (Math.Abs(y2 - y1) >= 0.5)
		{
			Scene.Dims.Add(new SceneDimension
			{
				X1 = x1,
				Y1 = y1,
				X2 = x2,
				Y2 = y2,
				N0AsmoeEyRh = posX,
				Orientation = "V",
				Text = (text ?? ""),
				Layer = "HT_dim"
			});
		}
	}

	public void BtueILcaoiO(IEnumerable<Point> ienumerable_0, string string_0 = "HT_Link")
	{
		SceneLeader sceneLeader = new SceneLeader
		{
			Layer = string_0
		};
		sceneLeader.gY6smd5Z7uL.AddRange(ienumerable_0);
		if (sceneLeader.gY6smd5Z7uL.Count >= 2)
		{
			Scene.Leaders.Add(sceneLeader);
		}
	}

	public static string EMmeICo69Vg(double double_1)
	{
		return Math.Round(double_1).ToString("0", CultureInfo.InvariantCulture);
	}

	public void mt4eIiFM3lu(double double_1, double double_2, double double_3, double double_4)
	{
		if (!(double_3 - double_1 >= 1.0) || !(double_4 - double_2 >= 1.0))
		{
			return;
		}
		double num = P(1.6);
		double num2 = double_4 - double_2;
		for (double num3 = double_1 - num2; num3 < double_3; num3 += num)
		{
			double num4 = Math.Max(0.0, double_1 - num3);
			double num5 = Math.Min(num2, double_3 - num3);
			if (!(num5 - num4 < 1E-06))
			{
				Line(num3 + num4, double_2 + num4, num3 + num5, double_2 + num5, "HT_Hatch");
			}
		}
	}

	public void T0DeIeBuif7(double double_1, double double_2, double double_3, double double_4)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (!(double_3 - double_1 >= 1.0) || double_4 - double_2 < 1.0)
		{
			return;
		}
		double num = P(3.0);
		int num2 = Math.Max(1, (int)Math.Floor((double_4 - double_2) / num));
		double num3 = (double_4 - double_2) / (double)num2;
		double num4 = Math.Min(P(0.9), num3 * 0.3);
		for (int i = 0; i < num2; i++)
		{
			double num5 = double_2 + num3 * ((double)i + 0.5);
			double num6 = (double)(i % 2) * num / 2.0;
			for (double num7 = double_1 + num / 2.0 + num6; num7 < double_3 - num / 2.0; num7 += num)
			{
				UaUeIUksIMB(new Point[3]
				{
					new Point(num7 - num4, num5 - num4 * 0.6),
					new Point(num7 + num4, num5 - num4 * 0.6),
					new Point(num7, num5 + num4 * 0.8)
				}, bool_0: true, "HT_Hatch");
				Circle(num7 + num / 2.0, num5 + num4 * 0.2, Math.Max(num4 * 0.18, P(0.12)), "HT_Hatch");
			}
		}
	}

	public void F56eIlijSfe(double double_1, double double_2, double double_3)
	{
		if (double_2 - double_1 >= 1.0)
		{
			Line(double_1, double_3, double_2, double_3);
			double num = P(2.0);
			double num2 = P(1.4);
			for (double num3 = double_1 + num / 2.0; num3 < double_2; num3 += num)
			{
				Line(num3, double_3, num3 - num2 * 0.7, double_3 - num2 * 0.7, "HT_Hatch");
			}
		}
	}

	public void btdeIMRG2fy(double double_1, double double_2, string string_0, bool bool_0 = true)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		double num = P(1.6);
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_text",
			Fill = "#C8CCD8",
			Symbol = true
		};
		scenePolyline.gl8sm2foyLO.Add(new Point(double_1 - num * 0.6, double_2 + num));
		scenePolyline.gl8sm2foyLO.Add(new Point(double_1 + num * 0.6, double_2 + num));
		scenePolyline.gl8sm2foyLO.Add(new Point(double_1, double_2));
		Scene.Polys.Add(scenePolyline);
		double num2 = P(Math.Max(10.0, 1.2 * (double)(string_0 ?? "").Length * SmallMm * 0.6 + 2.0));
		double x = (bool_0 ? (double_1 + num2) : (double_1 - num2));
		Line(double_1, double_2 + num, x, double_2 + num, "HT_net manh");
		Text(bool_0 ? (double_1 + P(1.0)) : (double_1 - P(1.0)), double_2 + num + P(0.6), string_0, SmallMm, (!bool_0) ? "RIGHT" : "LEFT");
	}

	public void dgVeI9sQwfQ(double double_1, double double_2)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		double num = P(1.6);
		UaUeIUksIMB(new Point[3]
		{
			new Point(double_1 - num * 0.6, double_2 + num),
			new Point(double_1 + num * 0.6, double_2 + num),
			new Point(double_1, double_2)
		}, bool_0: true, "HT_net manh");
		Line(double_1 - num * 0.45, double_2 - P(0.6), double_1 + num * 0.45, double_2 - P(0.6), "HT_net manh");
		Line(double_1 - num * 0.25, double_2 - P(1.2), double_1 + num * 0.25, double_2 - P(1.2), "HT_net manh");
	}

	public void SectionCut(double xa, double ya, double xb, double yb, string label, double nx, double ny)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		double num = xb - xa;
		double num2 = yb - ya;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1E-06)
		{
			double num4 = num / num3;
			double num5 = num2 / num3;
			double num6 = P(6.0);
			double num7 = P(4.0);
			double num8 = P(1.2);
			Line(xa, ya, xb, yb, "HT_net manh", "CENTER");
			int[] array = new int[2] { 0, 1 };
			foreach (int num9 in array)
			{
				double num10 = ((num9 == 0) ? xa : xb);
				double num11 = ((num9 != 0) ? yb : ya);
				double num12 = ((num9 != 0) ? (0.0 - num4) : num4);
				double num13 = ((num9 != 0) ? (0.0 - num5) : num5);
				double x = num10 + num12 * num6;
				double y = num11 + num13 * num6;
				Line(num10, num11, x, y, "HT_Name");
				Line(num10 + nx * 0.0, num11 + ny * 0.0, num10 + nx * num7, num11 + ny * num7, "HT_Name");
				double num14 = num10 + nx * num7;
				double num15 = num11 + ny * num7;
				ScenePolyline scenePolyline = new ScenePolyline
				{
					kjdsmf7ri0R = true,
					Layer = "HT_Name",
					Fill = "#C8CCD8",
					Symbol = true
				};
				scenePolyline.gl8sm2foyLO.Add(new Point(num14, num15));
				scenePolyline.gl8sm2foyLO.Add(new Point(num14 - nx * num8 * 1.6 + num12 * num8 * 0.6, num15 - ny * num8 * 1.6 + num13 * num8 * 0.6));
				scenePolyline.gl8sm2foyLO.Add(new Point(num14 - nx * num8 * 1.6 - num12 * num8 * 0.6, num15 - ny * num8 * 1.6 - num13 * num8 * 0.6));
				Scene.Polys.Add(scenePolyline);
				Text(num10 - num12 * P(2.5) + nx * num7 * 0.5, num11 - num13 * P(2.5) + ny * num7 * 0.5 - P(TitleMm * 0.4), label, TitleMm, "CENTER", 0.0, "HT_Name");
			}
		}
	}

	public void RebarTag(double ax, double ay, double tx, double ty, string mark, string label, bool toRight = true)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		double num = P(2.0);
		double num2 = (toRight ? 1.0 : (-1.0));
		double num3 = P(3.0);
		double num4 = tx - num2 * num3;
		Circle(ax, ay, P(0.45), "HT_Link", "#C8CCD8");
		if ((!toRight || num4 <= ax + P(1.0)) && (toRight || !(num4 < ax - P(1.0))))
		{
			BtueILcaoiO(new Point[2]
			{
				new Point(ax, ay),
				new Point(tx, ty)
			});
		}
		else
		{
			BtueILcaoiO(new Point[3]
			{
				new Point(ax, ay),
				new Point(num4, ty),
				new Point(tx, ty)
			});
		}
		double num5 = tx + num2 * num;
		Circle(num5, ty, num, "HT_Link");
		Text(num5, ty - P(SmallMm * 0.45), mark, SmallMm, "CENTER", 0.0, "HT_Link");
		if (!string.IsNullOrEmpty(label))
		{
			Text(num5 + num2 * (num + P(0.8)), ty - P(SmallMm * 0.45), label, SmallMm, (!toRight) ? "RIGHT" : "LEFT");
		}
	}

	public void lumeIx0ZMS1(double double_1, double double_2, double double_3, double double_4)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>();
		if (!(Math.Abs(double_4) <= 1E-06))
		{
			list.Add(new Point(double_1, double_3 + double_4));
		}
		list.Add(new Point(double_1, double_3));
		list.Add(new Point(double_2, double_3));
		if (Math.Abs(double_4) > 1E-06)
		{
			list.Add(new Point(double_2, double_3 + double_4));
		}
		UaUeIUksIMB(list, bool_0: false);
	}

	public void J3OeImt5ZwO(double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>();
		if (!(Math.Abs(double_4) <= 1E-06))
		{
			list.Add(new Point(double_1 + double_4, double_2));
		}
		list.Add(new Point(double_1, double_2));
		list.Add(new Point(double_1, double_3));
		if (Math.Abs(double_5) > 1E-06)
		{
			list.Add(new Point(double_1 + double_5, double_3));
		}
		UaUeIUksIMB(list, bool_0: false);
	}

	public void Dot(double x, double y, double dia)
	{
		Circle(x, y, Math.Max(dia / 2.0, P(0.35)), "HT_net thay", "#C8CCD8");
	}

	public void qPpeIj2yV8x(double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		if (double_4 > 0.0)
		{
			int num = (int)Math.Floor((double_2 - double_1) / double_4 + 1E-09);
			double num2 = double_1 + (double_2 - double_1 - (double)num * double_4) / 2.0;
			for (int i = 0; i <= num; i++)
			{
				Dot(num2 + (double)i * double_4, double_3, double_5);
			}
		}
	}

	public void gISeINrWilK(double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		if (double_4 > 0.0)
		{
			int num = (int)Math.Floor((double_3 - double_2) / double_4 + 1E-09);
			double num2 = double_2 + (double_3 - double_2 - (double)num * double_4) / 2.0;
			for (int i = 0; i <= num; i++)
			{
				Dot(double_1, num2 + (double)i * double_4, double_5);
			}
		}
	}

	public static string Level(double mm)
	{
		double num = Math.Round(mm) / 1000.0;
		if (Math.Abs(num) >= 0.0005)
		{
			return ((num <= 0.0) ? "" : "+") + num.ToString("0.000", CultureInfo.InvariantCulture);
		}
		return "±0.000";
	}

	internal static bool GLOVLaQc0XWyPCeRmc45()
	{
		return v7ytKsQcXUUmdbPwmpwC == null;
	}
}
