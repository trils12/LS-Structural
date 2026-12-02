using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.SteelStair.Drawing;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairViewDrawer
{
	private sealed class aArwLDJiuuDSxKnZMLDf
	{
		public string Key;

		public double nkbJi1qAm1s;

		public double amcJi7yxIjJ;

		public string Text;

		public double Width;

		public int IC8JiOuoUwe;

		internal static object vIW2Py21TI4aUNEaNViV;

		internal static bool YNWLnh2136VuFikv400k()
		{
			return vIW2Py21TI4aUNEaNViV == null;
		}
	}

	private readonly StairDrawingView EvXe5P0WFjh;

	private readonly StairViewEdit LPie5RDibEJ;

	private readonly List<aArwLDJiuuDSxKnZMLDf> jvKe5JyG622 = new List<aArwLDJiuuDSxKnZMLDf>();

	internal static object kpWCEeQ3wOfO7rHGAYUX;

	public StairDrawingView View => EvXe5P0WFjh;

	public DrawingScene Scene => EvXe5P0WFjh.Scene;

	public double Scale => Math.Max(1, EvXe5P0WFjh.Scale);

	public static double TextMm => Math.Max(1.8, RevitDraftingRenderer.BaseTextMm);

	public static double TitleMm => Math.Max(RevitDraftingRenderer.TitleTextMm, TextMm * 1.5);

	public static double SmallMm => Math.Max(1.5, TextMm * 0.8);

	public StairViewEdit Edit => LPie5RDibEJ;

	public StairViewDrawer(StairDrawingView gofOiBe8fRvqOlKSW217_1, StairViewEdit stairViewEdit_1)
	{
		EvXe5P0WFjh = gofOiBe8fRvqOlKSW217_1 ?? throw new ArgumentNullException("view");
		LPie5RDibEJ = stairViewEdit_1;
	}

	public double P(double paperMm)
	{
		return paperMm * Scale;
	}

	public bool m1we5n3dhX8(string string_0)
	{
		return LPie5RDibEJ?.IsCategoryHidden(string_0) ?? false;
	}

	public bool Ma1e5s9gFxf(StairPart stairPart_0)
	{
		if (stairPart_0 == null)
		{
			return false;
		}
		return !m1we5n3dhX8(StairLayerKeys.mTXe7JidQxv(stairPart_0.Role));
	}

	private bool vRve5Htkw4w(string string_0)
	{
		string text = StairLayerKeys.mXWe7DJABo8(string_0);
		if (text == null)
		{
			return false;
		}
		return m1we5n3dhX8(text);
	}

	private StairAnnotationOverride D0be5UxBEqo(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			return LPie5RDibEJ?.Find(string_0);
		}
		return null;
	}

	private static string Pick(object original, StairAnnotationOverride ov)
	{
		if (ov == null || string.IsNullOrWhiteSpace(ov.Text))
		{
			return (string)original;
		}
		return ov.Text;
	}

	public void Line(double x1, double y1, double x2, double y2, string layer = "HT_net thay", string style = "SOLID", bool symbol = false, bool cadSkip = false)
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
				fswsmQdDQEI = style,
				Symbol = symbol,
				PLesm6YV1ye = cadSkip
			});
		}
	}

	public void Line(Point a, Point b, string layer = "HT_net thay", string style = "SOLID")
	{
		Line(a.X, a.Y, b.X, b.Y, layer, style);
	}

	public void E3Se5LpAWRK(IEnumerable<Point> ienumerable_0, bool bool_0, string string_0 = "HT_net thay", string string_1 = "", string string_2 = "SOLID", bool bool_1 = false, bool bool_2 = false)
	{
		object obj;
		if (ienumerable_0 != null)
		{
			obj = ienumerable_0.ToList();
			if (obj != null)
			{
				goto IL_000c;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<Point>();
		goto IL_000c;
		IL_000c:
		List<Point> list = (List<Point>)obj;
		if (list.Count >= 2)
		{
			ScenePolyline scenePolyline = new ScenePolyline
			{
				kjdsmf7ri0R = bool_0,
				Fill = (string_1 ?? string.Empty),
				Layer = string_0,
				JSxsmINC5fp = string_2,
				Symbol = bool_1,
				uVismWraRWF = bool_2
			};
			scenePolyline.gl8sm2foyLO.AddRange(list);
			Scene.Polys.Add(scenePolyline);
		}
	}

	public void Rect(double minX, double minY, double maxX, double maxY, string layer = "HT_net thay", string fill = "", string style = "SOLID")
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
			E3Se5LpAWRK(new Point[4]
			{
				new Point(minX, minY),
				new Point(maxX, minY),
				new Point(maxX, maxY),
				new Point(minX, maxY)
			}, bool_0: true, layer, fill, style);
		}
	}

	public void Circle(double cx, double cy, double r, string layer = "HT_net thay", string fill = "", bool symbol = false, bool cadSkip = false)
	{
		if (r > 1E-06)
		{
			Scene.Circles.Add(new SceneCircle
			{
				CX = cx,
				CY = cy,
				R = r,
				Layer = layer,
				Fill = (fill ?? string.Empty),
				Symbol = symbol,
				DcPsm7lB4LY = cadSkip
			});
		}
	}

	public void K4qe5CkR88H(double double_0, double double_1, double double_2, double double_3, double double_4, string string_0, string string_1 = "SOLID", bool bool_0 = true)
	{
		double num = double_2 - double_0;
		double num2 = double_3 - double_1;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1E-06)
		{
			double num4 = (0.0 - num2) / num3 * double_4 / 2.0;
			double num5 = num / num3 * double_4 / 2.0;
			Line(double_0 + num4, double_1 + num5, double_2 + num4, double_3 + num5, string_0, string_1);
			Line(double_0 - num4, double_1 - num5, double_2 - num4, double_3 - num5, string_0, string_1);
			if (bool_0)
			{
				Line(double_0 + num4, double_1 + num5, double_0 - num4, double_1 - num5, string_0, string_1);
				Line(double_2 + num4, double_3 + num5, double_2 - num4, double_3 - num5, string_0, string_1);
			}
		}
	}

	public void Section(SteelStairProfileReference profile, double cx, double cy, double rotDeg = 0.0, double openSign = 1.0, bool cut = true, string layer = "HT_net thay", double heightOverride = 0.0, string style = "SOLID")
	{
		ProfileOutline2D profileOutline2D2 = StairProfileSectionReader.Outline(profile, openSign, heightOverride);
		double num = rotDeg * Math.PI / 180.0;
		double wV5JiaeJSW2 = Math.Cos(num);
		double VDqJiK51cJt = Math.Sin(num);
		if (profileOutline2D2.IsCircular)
		{
			Circle(cx, cy, profileOutline2D2.OuterRadius, layer, string.Empty);
			if (!(profileOutline2D2.InnerRadius <= 1E-06))
			{
				Circle(cx, cy, profileOutline2D2.InnerRadius, layer, string.Empty);
			}
			return;
		}
		bool flag = cut && profileOutline2D2.Loops.Count == 1;
		foreach (List<Point> loop in profileOutline2D2.Loops)
		{
			E3Se5LpAWRK(((IEnumerable<Point>)loop).Select((Func<Point, Point>)((Point p) =>
			{
				//IL_0048: Unknown result type (might be due to invalid IL or missing references)
				return new Point(cx + p.X * wV5JiaeJSW2 - p.Y * VDqJiK51cJt, cy + p.X * VDqJiK51cJt + p.Y * wV5JiaeJSW2);
			})), bool_0: true, layer, flag ? "#8C93A8" : string.Empty, style);
		}
	}

	public void BreakLine(double x1, double y1, double x2, double y2, string layer = "HT_net manh")
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		double num = x2 - x1;
		double num2 = y2 - y1;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1E-06)
		{
			double num4 = num / num3;
			double num5 = num2 / num3;
			double num6 = 0.0 - num5;
			double num7 = num4;
			double num8 = (x1 + x2) / 2.0;
			double num9 = (y1 + y2) / 2.0;
			double num10 = P(1.2);
			double num11 = P(2.0);
			List<Point> ienumerable_ = new List<Point>
			{
				new Point(x1 - num4 * P(1.5), y1 - num5 * P(1.5)),
				new Point(num8 - num4 * num10, num9 - num5 * num10),
				new Point(num8 - num4 * num10 * 0.4 + num6 * num11, num9 - num5 * num10 * 0.4 + num7 * num11),
				new Point(num8 + num4 * num10 * 0.4 - num6 * num11, num9 + num5 * num10 * 0.4 - num7 * num11),
				new Point(num8 + num4 * num10, num9 + num5 * num10),
				new Point(x2 + num4 * P(1.5), y2 + num5 * P(1.5))
			};
			E3Se5LpAWRK(ienumerable_, bool_0: false, layer);
		}
	}

	public void pEie5ipP1t8(IList<Point> ilist_0, string string_0, string string_1 = "HT_net manh")
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		if (ilist_0 != null && ilist_0.Count >= 2 && !m1we5n3dhX8("A:Arrow"))
		{
			E3Se5LpAWRK(ilist_0, bool_0: false, string_1);
			Point val = ilist_0[0];
			double x = val.X;
			val = ilist_0[0];
			Circle(x, val.Y, P(0.9), string_1, string.Empty, symbol: true);
			Point val2 = ilist_0[ilist_0.Count - 2];
			Point val3 = ilist_0[ilist_0.Count - 1];
			double num = val3.X - val2.X;
			double num2 = val3.Y - val2.Y;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (!(num3 <= 1E-06))
			{
				double num4 = num / num3;
				double num5 = num2 / num3;
				double num6 = 0.0 - num5;
				double num7 = num4;
				double num8 = P(3.0);
				double num9 = P(1.0);
				E3Se5LpAWRK(new Point[3]
				{
					val3,
					new Point(val3.X - num4 * num8 + num6 * num9, val3.Y - num5 * num8 + num7 * num9),
					new Point(val3.X - num4 * num8 - num6 * num9, val3.Y - num5 * num8 - num7 * num9)
				}, bool_0: true, string_1, "#C8CCD8", "SOLID", bool_1: true);
			}
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				Point val4 = ilist_0[0];
				Point val5 = ilist_0[1];
				double num10 = val5.X - val4.X;
				double num11 = val5.Y - val4.Y;
				double num12 = Math.Max(1E-06, Math.Sqrt(num10 * num10 + num11 * num11));
				double num13 = (0.0 - num10) / num12 * P(3.5);
				double num14 = (0.0 - num11) / num12 * P(3.5);
				AddText(val4.X + num13, val4.Y + num14, string_0, TextMm, "CENTER", 0.0, "HT_Name");
			}
		}
	}

	private SceneText AddText(double x, double y, string text, double paperMm, string align, double angle, string layer, bool underline = false)
	{
		SceneText sceneText = new SceneText
		{
			X = x,
			Y = y,
			Text = (text ?? string.Empty),
			Height = P(paperMm),
			Align = (align ?? "CENTER"),
			omusmaMeFcL = angle,
			Layer = (layer ?? "HT_text"),
			Underline = underline
		};
		Scene.Texts.Add(sceneText);
		return sceneText;
	}

	public void Text(string key, double x, double y, string text, double paperMm = 0.0, string align = "CENTER", double angle = 0.0, string layer = "HT_text", bool underline = false, StairAnnotationKind kind = StairAnnotationKind.Text, bool isManual = false, string manualId = "")
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		StairAnnotationOverride stairAnnotationOverride = D0be5UxBEqo(key);
		if ((stairAnnotationOverride == null || !stairAnnotationOverride.Hidden) && !vRve5Htkw4w(key))
		{
			if (!(paperMm > 0.0))
			{
				paperMm = TextMm;
			}
			x += stairAnnotationOverride?.Dx ?? 0.0;
			y += stairAnnotationOverride?.Dy ?? 0.0;
			string text2 = Pick(text, stairAnnotationOverride);
			if (!string.IsNullOrWhiteSpace(text2))
			{
				SceneText string_ = AddText(x, y, text2, paperMm, align, angle, layer, underline);
				fvje53klM7A(new StairAnnotation
				{
					Key = key,
					Kind = kind,
					Text = text2,
					Bounds = bOQe5ZMZgEy(SceneBoundsHelper.mYSe849Owv7((string)(object)string_), P(0.5)),
					AnchorX = x,
					AnchorY = y,
					IsManual = isManual,
					ManualId = (manualId ?? string.Empty)
				});
			}
		}
	}

	public void Title(double cx, double y, string title, string subtitle = "")
	{
		Text("TITLE", cx, y, title, TitleMm, "CENTER", 0.0, "HT_Name", underline: true, StairAnnotationKind.Title);
		string text = "TL 1:" + Scale.ToString(CultureInfo.InvariantCulture);
		if (!string.IsNullOrWhiteSpace(subtitle))
		{
			text = subtitle + "   " + text;
		}
		Text("TITLE.SCALE", cx, y - P(TitleMm * 0.5 + TextMm + 1.2), text, TextMm, "CENTER", 0.0, "HT_text", underline: false, StairAnnotationKind.Title);
	}

	private static string Iqse5eLanIu(double double_0)
	{
		return Math.Round(Math.Abs(double_0)).ToString("0", CultureInfo.InvariantCulture);
	}

	public void DimH(string key, double x1, double y1, double x2, double y2, double posY, string text = "", string groupKey = "", bool isManual = false, string manualId = "")
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		StairAnnotationOverride stairAnnotationOverride = D0be5UxBEqo(key);
		if ((stairAnnotationOverride == null || !stairAnnotationOverride.Hidden) && !vRve5Htkw4w(key))
		{
			posY += (string.IsNullOrEmpty(groupKey) ? stairAnnotationOverride : D0be5UxBEqo(groupKey))?.Dy ?? 0.0;
			if (Math.Abs(x2 - x1) >= 0.5)
			{
				string text2 = Pick(text, stairAnnotationOverride);
				Scene.Dims.Add(new SceneDimension
				{
					X1 = x1,
					Y1 = y1,
					X2 = x2,
					Y2 = y2,
					N0AsmoeEyRh = posY,
					Orientation = "H",
					Text = (text2 ?? string.Empty),
					Layer = "HT_dim"
				});
				double num = P(TextMm);
				fvje53klM7A(new StairAnnotation
				{
					Key = key,
					GroupKey = (groupKey ?? string.Empty),
					Kind = StairAnnotationKind.Dimension,
					Orientation = "H",
					X1 = x1,
					Y1 = y1,
					X2 = x2,
					Y2 = y2,
					Position = posY,
					Text = ((!string.IsNullOrWhiteSpace(text2)) ? text2 : Iqse5eLanIu(x2 - x1)),
					Bounds = new Rect(Math.Min(x1, x2), posY - num * 0.6, Math.Abs(x2 - x1), num * 2.0),
					IsManual = isManual,
					ManualId = (manualId ?? string.Empty)
				});
			}
		}
	}

	public void DimV(string key, double x1, double y1, double x2, double y2, double posX, string text = "", string groupKey = "", bool isManual = false, string manualId = "")
	{
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		StairAnnotationOverride stairAnnotationOverride = D0be5UxBEqo(key);
		if ((stairAnnotationOverride == null || !stairAnnotationOverride.Hidden) && !vRve5Htkw4w(key))
		{
			posX += (string.IsNullOrEmpty(groupKey) ? stairAnnotationOverride : D0be5UxBEqo(groupKey))?.Dx ?? 0.0;
			if (Math.Abs(y2 - y1) >= 0.5)
			{
				string text2 = Pick(text, stairAnnotationOverride);
				Scene.Dims.Add(new SceneDimension
				{
					X1 = x1,
					Y1 = y1,
					X2 = x2,
					Y2 = y2,
					N0AsmoeEyRh = posX,
					Orientation = "V",
					Text = (text2 ?? string.Empty),
					Layer = "HT_dim"
				});
				double num = P(TextMm);
				fvje53klM7A(new StairAnnotation
				{
					Key = key,
					GroupKey = (groupKey ?? string.Empty),
					Kind = StairAnnotationKind.Dimension,
					Orientation = "V",
					X1 = x1,
					Y1 = y1,
					X2 = x2,
					Y2 = y2,
					Position = posX,
					Text = ((!string.IsNullOrWhiteSpace(text2)) ? text2 : Iqse5eLanIu(y2 - y1)),
					Bounds = new Rect(posX - num * 1.4, Math.Min(y1, y2), num * 2.0, Math.Abs(y2 - y1)),
					IsManual = isManual,
					ManualId = (manualId ?? string.Empty)
				});
			}
		}
	}

	public void DimA(string key, double x1, double y1, double x2, double y2, double offset, string text = "", bool isManual = false, string manualId = "")
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		StairAnnotationOverride stairAnnotationOverride = D0be5UxBEqo(key);
		if ((stairAnnotationOverride == null || !stairAnnotationOverride.Hidden) && !vRve5Htkw4w(key))
		{
			offset += stairAnnotationOverride?.Dy ?? 0.0;
			double num = x2 - x1;
			double num2 = y2 - y1;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (num3 >= 0.5)
			{
				string text2 = Pick(text, stairAnnotationOverride);
				Scene.Dims.Add(new SceneDimension
				{
					X1 = x1,
					Y1 = y1,
					X2 = x2,
					Y2 = y2,
					N0AsmoeEyRh = offset,
					Orientation = "A",
					Text = (text2 ?? string.Empty),
					Layer = "HT_dim"
				});
				double num4 = (0.0 - num2) / num3 * offset;
				double num5 = num / num3 * offset;
				Rect rect_ = new Rect(new Point(x1 + num4, y1 + num5), new Point(x2 + num4, y2 + num5));
				fvje53klM7A(new StairAnnotation
				{
					Key = key,
					Kind = StairAnnotationKind.Dimension,
					Orientation = "A",
					X1 = x1,
					Y1 = y1,
					X2 = x2,
					Y2 = y2,
					Position = offset,
					Text = ((!string.IsNullOrWhiteSpace(text2)) ? text2 : Iqse5eLanIu(num3)),
					Bounds = bOQe5ZMZgEy(rect_, P(TextMm)),
					IsManual = isManual,
					ManualId = (manualId ?? string.Empty)
				});
			}
		}
	}

	public void J6Ce5lUYal0(string string_0, IList<double> ilist_0, double double_0, double double_1, IList<string> ilist_1 = null)
	{
		if (ilist_0 != null && ilist_0.Count >= 2)
		{
			List<double> list = (from v in ilist_0.Distinct()
				orderby v
				select v).ToList();
			for (int num = 0; num + 1 < list.Count; num++)
			{
				string text = ((ilist_1 != null && num < ilist_1.Count) ? ilist_1[num] : string.Empty);
				DimH(string_0 + "#" + num.ToString(CultureInfo.InvariantCulture), list[num], double_0, list[num + 1], double_0, double_1, text, string_0);
			}
		}
	}

	public void iiAe5M2E9Se(string string_0, IList<double> ilist_0, double double_0, double double_1, IList<string> ilist_1 = null)
	{
		if (ilist_0 != null && ilist_0.Count >= 2)
		{
			List<double> list = (from v in ilist_0.Distinct()
				orderby v
				select v).ToList();
			for (int num = 0; num + 1 < list.Count; num++)
			{
				string text = ((ilist_1 != null && num < ilist_1.Count) ? ilist_1[num] : string.Empty);
				DimV(string_0 + "#" + num.ToString(CultureInfo.InvariantCulture), double_0, list[num], double_0, list[num + 1], double_1, text, string_0);
			}
		}
	}

	public void Tag(string key, double ax, double ay, string text, double dxPaper, double dyPaper, bool isManual = false, string manualId = "", double? elbowX = null, double? elbowY = null)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		StairAnnotationOverride stairAnnotationOverride = D0be5UxBEqo(key);
		if ((stairAnnotationOverride == null || !stairAnnotationOverride.Hidden) && !vRve5Htkw4w(key))
		{
			string text2 = Pick(text, stairAnnotationOverride);
			if (!string.IsNullOrWhiteSpace(text2))
			{
				double num = (elbowX ?? (ax + P(dxPaper))) + (stairAnnotationOverride?.Dx ?? 0.0);
				double num2 = (elbowY ?? (ay + P(dyPaper))) + (stairAnnotationOverride?.Dy ?? 0.0);
				double num3 = P(TextMm);
				double num4 = SceneBoundsHelper.Qioe8E5gwh7(text2, num3);
				double num5 = ((num < ax) ? (-1.0) : 1.0);
				double num6 = num + num5 * (num4 + P(1.2));
				SceneLeader sceneLeader = new SceneLeader
				{
					Layer = "HT_Link",
					zvmsmpKLeg6 = "_T"
				};
				sceneLeader.gY6smd5Z7uL.Add(new Point(ax, ay));
				sceneLeader.gY6smd5Z7uL.Add(new Point(num, num2));
				sceneLeader.gY6smd5Z7uL.Add(new Point(num6, num2));
				Scene.Leaders.Add(sceneLeader);
				Circle(ax, ay, P(0.45), "HT_Link", "#C8CCD8", symbol: true, cadSkip: true);
				double x = num + num5 * P(0.6);
				double y = num2 + num3 * 0.5 + P(0.7);
				AddText(x, y, text2, TextMm, (num5 <= 0.0) ? "RIGHT" : "LEFT", 0.0, "HT_text");
				Rect bounds = new Rect(new Point(Math.Min(num, num6), num2 - P(0.5)), new Point(Math.Max(num, num6), num2 + num3 + P(1.2)));
				fvje53klM7A(new StairAnnotation
				{
					Key = key,
					Kind = StairAnnotationKind.Tag,
					Text = text2,
					Bounds = bounds,
					AnchorX = ax,
					AnchorY = ay,
					X2 = num,
					Y2 = num2,
					IsManual = isManual,
					ManualId = (manualId ?? string.Empty)
				});
			}
		}
	}

	public void MUse59RYEHx(string string_0, double double_0, double double_1, string string_1)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			jvKe5JyG622.Add(new aArwLDJiuuDSxKnZMLDf
			{
				Key = string_0,
				nkbJi1qAm1s = double_0,
				amcJi7yxIjJ = double_1,
				Text = string_1
			});
		}
	}

	public void bPXe5xkyYDW(double double_0, double double_1)
	{
		double double_2 = P(TextMm);
		double TpeJi494G5m = P(2.0);
		List<aArwLDJiuuDSxKnZMLDf> list = new List<aArwLDJiuuDSxKnZMLDf>();
		foreach (aArwLDJiuuDSxKnZMLDf poRJiomJdxr in jvKe5JyG622.OrderByDescending((aArwLDJiuuDSxKnZMLDf item) => item.nkbJi1qAm1s))
		{
			string object_ = Pick(poRJiomJdxr.Text, D0be5UxBEqo(poRJiomJdxr.Key));
			poRJiomJdxr.Width = SceneBoundsHelper.Qioe8E5gwh7(object_, double_2) + P(1.8);
			int num;
			for (num = 0; num < 50; num++)
			{
				bool flag = false;
				foreach (aArwLDJiuuDSxKnZMLDf item in list)
				{
					double num2 = item.nkbJi1qAm1s - TpeJi494G5m;
					double num3 = item.nkbJi1qAm1s + item.Width + TpeJi494G5m;
					double num4 = poRJiomJdxr.nkbJi1qAm1s - TpeJi494G5m;
					double num5 = poRJiomJdxr.nkbJi1qAm1s + poRJiomJdxr.Width + TpeJi494G5m;
					if (item.IC8JiOuoUwe != num || !(num4 < num3) || !(num2 < num5))
					{
						if (item.IC8JiOuoUwe >= num || !(poRJiomJdxr.nkbJi1qAm1s >= num2) || !(poRJiomJdxr.nkbJi1qAm1s <= num3))
						{
							if (item.IC8JiOuoUwe > num && item.nkbJi1qAm1s >= num4 && item.nkbJi1qAm1s <= num5)
							{
								flag = true;
								break;
							}
							continue;
						}
						flag = true;
						break;
					}
					flag = true;
					break;
				}
				if (!flag)
				{
					break;
				}
			}
			if (num >= 50)
			{
				for (num = 0; num < 50; num++)
				{
					int qOgJiFRGI1v = num;
					if (!list.Any((aArwLDJiuuDSxKnZMLDf other) => other.IC8JiOuoUwe == qOgJiFRGI1v && poRJiomJdxr.nkbJi1qAm1s - TpeJi494G5m < other.nkbJi1qAm1s + other.Width + TpeJi494G5m && other.nkbJi1qAm1s - TpeJi494G5m < poRJiomJdxr.nkbJi1qAm1s + poRJiomJdxr.Width + TpeJi494G5m))
					{
						break;
					}
				}
			}
			poRJiomJdxr.IC8JiOuoUwe = num;
			list.Add(poRJiomJdxr);
		}
		foreach (aArwLDJiuuDSxKnZMLDf item2 in list)
		{
			Tag(item2.Key, item2.nkbJi1qAm1s, item2.amcJi7yxIjJ, item2.Text, 0.0, 0.0, isManual: false, string.Empty, item2.nkbJi1qAm1s + P(0.01), double_0 + double_1 * (double)item2.IC8JiOuoUwe);
		}
		jvKe5JyG622.Clear();
	}

	public void X2Ie5mMWNOS(string string_0, double double_0, double double_1, string string_1, double double_2, double double_3)
	{
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		StairAnnotationOverride stairAnnotationOverride = D0be5UxBEqo(string_0);
		if ((stairAnnotationOverride == null || !stairAnnotationOverride.Hidden) && !vRve5Htkw4w(string_0))
		{
			string text = Pick(string_1, stairAnnotationOverride);
			double num = P(3.2);
			double num2 = double_0 + P(double_2) + (stairAnnotationOverride?.Dx ?? 0.0);
			double num3 = double_1 + P(double_3) + (stairAnnotationOverride?.Dy ?? 0.0);
			double num4 = num2 - double_0;
			double num5 = num3 - double_1;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			Circle(double_0, double_1, P(2.2), "HT_Link", string.Empty, symbol: true);
			if (!(num6 <= num + P(2.2)))
			{
				Line(double_0 + num4 / num6 * P(2.2), double_1 + num5 / num6 * P(2.2), num2 - num4 / num6 * num, num3 - num5 / num6 * num, "HT_Link", "SOLID", symbol: true);
			}
			Circle(num2, num3, num, "HT_Name", string.Empty, symbol: true);
			AddText(num2, num3, text, SmallMm, "CENTER", 0.0, "HT_Name");
			fvje53klM7A(new StairAnnotation
			{
				Key = string_0,
				Kind = StairAnnotationKind.Tag,
				Text = text,
				AnchorX = double_0,
				AnchorY = double_1,
				X2 = num2,
				Y2 = num3,
				Bounds = new Rect(num2 - num, num3 - num, 2.0 * num, 2.0 * num)
			});
		}
	}

	public void NEPe5jW5pOl(string string_0, double double_0, double double_1, string string_1, double double_2 = 1.0, bool bool_0 = false, string string_2 = "")
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		StairAnnotationOverride stairAnnotationOverride = D0be5UxBEqo(string_0);
		if ((stairAnnotationOverride == null || !stairAnnotationOverride.Hidden) && !vRve5Htkw4w(string_0))
		{
			double_0 += stairAnnotationOverride?.Dx ?? 0.0;
			string text = Pick(string_1, stairAnnotationOverride);
			double_2 = ((double_2 < 0.0) ? (-1.0) : 1.0);
			double num = P(1.4);
			double num2 = P(2.2);
			double num3 = P(TextMm);
			double num4 = SceneBoundsHelper.Qioe8E5gwh7(text, num3);
			E3Se5LpAWRK(new Point[3]
			{
				new Point(double_0, double_1),
				new Point(double_0 - num, double_1 + num2),
				new Point(double_0 + num, double_1 + num2)
			}, bool_0: true, "HT_net manh", "#C8CCD8", "SOLID", bool_1: true);
			double num5 = double_0 - double_2 * num;
			double num6 = double_0 + double_2 * (num + num4 + P(1.0));
			Line(num5, double_1 + num2, num6, double_1 + num2, "HT_net manh", "SOLID", symbol: true);
			double x = double_0 + double_2 * (num + P(0.4));
			AddText(x, double_1 + num2 + num3 * 0.5 + P(0.6), text, TextMm, (double_2 <= 0.0) ? "RIGHT" : "LEFT", 0.0, "HT_text");
			fvje53klM7A(new StairAnnotation
			{
				Key = string_0,
				Kind = StairAnnotationKind.Level,
				Text = text,
				AnchorX = double_0,
				AnchorY = double_1,
				Bounds = new Rect(new Point(Math.Min(num5, num6), double_1), new Point(Math.Max(num5, num6), double_1 + num2 + num3 + P(1.2))),
				IsManual = bool_0,
				ManualId = (string_2 ?? string.Empty)
			});
		}
	}

	public void Axis(string key, double x1, double y1, double cx, double cy, string label)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		StairAnnotationOverride stairAnnotationOverride = D0be5UxBEqo(key);
		if ((stairAnnotationOverride == null || !stairAnnotationOverride.Hidden) && !vRve5Htkw4w(key))
		{
			double num = P(3.5);
			double num2 = cx - x1;
			double num3 = cy - y1;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
			if (!(num4 <= num))
			{
				Line(x1, y1, cx - num2 / num4 * num, cy - num3 / num4 * num, "HT_grid", "CENTER");
			}
			Circle(cx, cy, num, "HT_grid", string.Empty, symbol: true);
			string text = Pick(label, stairAnnotationOverride);
			AddText(cx, cy, text, TextMm * 1.2, "CENTER", 0.0, "HT_Name");
			fvje53klM7A(new StairAnnotation
			{
				Key = key,
				Kind = StairAnnotationKind.Axis,
				Text = text,
				AnchorX = cx,
				AnchorY = cy,
				Bounds = new Rect(cx - num, cy - num, 2.0 * num, 2.0 * num)
			});
		}
	}

	public void NvJe5NFIlB7(string string_0, double double_0, double double_1, double double_2, double double_3, string string_1, double double_4, double double_5)
	{
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		StairAnnotationOverride stairAnnotationOverride = D0be5UxBEqo(string_0);
		if ((stairAnnotationOverride != null && stairAnnotationOverride.Hidden) || vRve5Htkw4w(string_0))
		{
			return;
		}
		double num = double_2 - double_0;
		double num2 = double_3 - double_1;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1E-06)
		{
			double num4 = num / num3;
			double num5 = num2 / num3;
			double num6 = Math.Max(1E-09, Math.Sqrt(double_4 * double_4 + double_5 * double_5));
			double num7 = double_4 / num6;
			double num8 = double_5 / num6;
			double num9 = P(6.0);
			string text = Pick(string_1, stairAnnotationOverride);
			int[] array = new int[2] { 0, 1 };
			foreach (int num10 in array)
			{
				double num11 = ((num10 != 0) ? double_2 : double_0);
				double num12 = ((num10 != 0) ? double_3 : double_1);
				double num13 = ((num10 == 0) ? num4 : (0.0 - num4));
				double num14 = ((num10 != 0) ? (0.0 - num5) : num5);
				Line(num11, num12, num11 + num13 * num9, num12 + num14 * num9, "HT_net khung", "SOLID", symbol: true);
				Line(num11, num12, num11 + num7 * P(4.0), num12 + num8 * P(4.0), "HT_net khung", "SOLID", symbol: true);
				E3Se5LpAWRK(new Point[3]
				{
					new Point(num11 + num7 * P(4.0), num12 + num8 * P(4.0)),
					new Point(num11 + num7 * P(2.2) + num4 * P(0.8), num12 + num8 * P(2.2) + num5 * P(0.8)),
					new Point(num11 + num7 * P(2.2) - num4 * P(0.8), num12 + num8 * P(2.2) - num5 * P(0.8))
				}, bool_0: true, "HT_net khung", "#C8CCD8", "SOLID", bool_1: true);
				AddText(num11 - num13 * P(2.5) + num7 * P(2.5), num12 - num14 * P(2.5) + num8 * P(2.5), text, TitleMm, "CENTER", 0.0, "HT_Name");
			}
			fvje53klM7A(new StairAnnotation
			{
				Key = string_0,
				Kind = StairAnnotationKind.SectionMark,
				Text = text,
				X1 = double_0,
				Y1 = double_1,
				X2 = double_2,
				Y2 = double_3,
				Bounds = bOQe5ZMZgEy(new Rect(new Point(double_0, double_1), new Point(double_2, double_3)), P(4.0))
			});
		}
	}

	public void F1Ne5cmS9vn(StairSolidModel stairSolidModel_0 = null)
	{
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		if (LPie5RDibEJ?.Manual == null)
		{
			return;
		}
		foreach (StairManualAnnotation item in LPie5RDibEJ.Manual)
		{
			string text = "M|" + item.Id;
			switch (item.Kind)
			{
			case StairManualKind.PartTag:
			{
				StairPartHitRegion stairPartHitRegion = ieVe5Ti30y8(item);
				double num = item.X1;
				double num2 = item.Y1;
				if (stairPartHitRegion != null && !stairPartHitRegion.Contains(new Point(num, num2), P(1.0)))
				{
					Point center = stairPartHitRegion.Center;
					num = center.X;
					center = stairPartHitRegion.Center;
					num2 = center.Y;
				}
				string text2;
				if (stairPartHitRegion != null)
				{
					text2 = StairTagFormatter.Format(item.Text, stairPartHitRegion.Part, stairSolidModel_0);
				}
				else
				{
					text2 = ((!string.IsNullOrEmpty(item.RefMark)) ? (item.RefMark + " ?") : "?");
				}
				Tag(text, num, num2, text2, 0.0, 0.0, isManual: true, item.Id, item.X2, item.Y2);
				break;
			}
			case StairManualKind.Note:
				Text(text, item.X1, item.Y1, item.Text, TextMm, "LEFT", 0.0, "HT_text", underline: false, StairAnnotationKind.Text, isManual: true, item.Id);
				break;
			case StairManualKind.DimAligned:
				DimA(text, item.X1, item.Y1, item.X2, item.Y2, item.Position, item.Text, isManual: true, item.Id);
				break;
			case StairManualKind.Tag:
				Tag(text, item.X1, item.Y1, item.Text, 0.0, 0.0, isManual: true, item.Id, item.X2, item.Y2);
				break;
			case StairManualKind.DimVertical:
				DimV(text, item.X1, item.Y1, item.X2, item.Y2, item.Position, item.Text, string.Empty, isManual: true, item.Id);
				break;
			case StairManualKind.DimHorizontal:
				DimH(text, item.X1, item.Y1, item.X2, item.Y2, item.Position, item.Text, string.Empty, isManual: true, item.Id);
				break;
			case StairManualKind.Level:
				NEPe5jW5pOl(text, item.X1, item.Y1, item.Text, (item.X2 < item.X1) ? (-1.0) : 1.0, bool_0: true, item.Id);
				break;
			}
		}
	}

	private StairPartHitRegion ieVe5Ti30y8(StairManualAnnotation stairManualAnnotation_0)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		List<StairPartHitRegion> partHits = EvXe5P0WFjh.PartHits;
		if (partHits.Count == 0)
		{
			return null;
		}
		StairPartHitRegion stairPartHitRegion = (string.IsNullOrEmpty(stairManualAnnotation_0.RefPartId) ? null : partHits.FirstOrDefault((StairPartHitRegion h) =>
		{
			if (!(h.PartId == stairManualAnnotation_0.RefPartId))
			{
				return false;
			}
			return string.IsNullOrEmpty(stairManualAnnotation_0.RefMark) || h.Mark == stairManualAnnotation_0.RefMark;
		}));
		if (stairPartHitRegion == null)
		{
			if (!string.IsNullOrEmpty(stairManualAnnotation_0.RefMark))
			{
				Point ts7JenhjrQ2 = new Point(stairManualAnnotation_0.X1, stairManualAnnotation_0.Y1);
				return partHits.Where((StairPartHitRegion h) => h.Mark == stairManualAnnotation_0.RefMark).OrderBy((StairPartHitRegion h) =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					return (!h.Contains(ts7JenhjrQ2, P(1.0))) ? 1 : 0;
				}).ThenBy((StairPartHitRegion h) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0011: Unknown result type (might be due to invalid IL or missing references)
					Vector val = h.Center - ts7JenhjrQ2;
					return val.LengthSquared;
				})
					.FirstOrDefault();
			}
			return null;
		}
		return stairPartHitRegion;
	}

	private void fvje53klM7A(StairAnnotation stairAnnotation_0)
	{
		EvXe5P0WFjh.Annotations.Add(stairAnnotation_0);
	}

	private static Rect bOQe5ZMZgEy(Rect rect_0, double double_0)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (rect_0.IsEmpty)
		{
			return rect_0;
		}
		rect_0.Inflate(double_0, double_0);
		return rect_0;
	}

	internal static bool w3MknEQ3QPk30kFbVcag()
	{
		return kpWCEeQ3wOfO7rHGAYUX == null;
	}
}
