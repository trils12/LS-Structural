using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using HtStructural.Addin.Features.Modeling.HtTank.Core;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public static class SceneDxfExporter
{
	private sealed class pCHlZLJiyP0AfhyFS9ta
	{
		private readonly StringBuilder kUqJiSorvXb = new StringBuilder();

		public int Count;

		internal static object S9AEye21egrQ1WaJjeYN;

		public void G(int code, string value)
		{
			kUqJiSorvXb.Append(code.ToString(CultureInfo.InvariantCulture)).Append("\r\n").Append(value)
				.Append("\r\n");
		}

		public void G(int code, double value)
		{
			G(code, value.ToString("0.####", CultureInfo.InvariantCulture));
		}

		public override string ToString()
		{
			return kUqJiSorvXb.ToString();
		}

		internal static bool a4goUb21ltLegfcbwgcp()
		{
			return S9AEye21egrQ1WaJjeYN == null;
		}
	}

	private static readonly string[] CaKeS9BDTo0;

	internal static object gYGJGrQTmNpD2SrflXoU;

	private static int cUyeSH8fsno(string string_1)
	{
		switch (string_1)
		{
		case "HT_net khuat":
		case "HT_net manh":
		case "HT_Hatch":
			return 8;
		case "HT_Link":
			return 4;
		case "HT_Name":
			return 2;
		default:
			return 7;
		case "HT_dim":
			return 3;
		}
	}

	private static string XYieSUqknF6(string string_1)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(string_1.Length);
		foreach (char c in string_1)
		{
			switch (c)
			{
			case 'Ø':
			case 'ø':
				stringBuilder.Append("%%c");
				continue;
			case ' ':
			case '!':
			case '"':
			case '#':
			case '$':
			case '%':
			case '&':
			case '\'':
			case '(':
			case ')':
			case '*':
			case '+':
			case ',':
			case '-':
			case '.':
			case '/':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			case ':':
			case ';':
			case '<':
			case '=':
			case '>':
			case '?':
			case '@':
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
			case 'G':
			case 'H':
			case 'I':
			case 'J':
			case 'K':
			case 'L':
			case 'M':
			case 'N':
			case 'O':
			case 'P':
			case 'Q':
			case 'R':
			case 'S':
			case 'T':
			case 'U':
			case 'V':
			case 'W':
			case 'X':
			case 'Y':
			case 'Z':
			case '[':
			case '\\':
			case ']':
			case '^':
			case '_':
			case '`':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
			case 'g':
			case 'h':
			case 'i':
			case 'j':
			case 'k':
			case 'l':
			case 'm':
			case 'n':
			case 'o':
			case 'p':
			case 'q':
			case 'r':
			case 's':
			case 't':
			case 'u':
			case 'v':
			case 'w':
			case 'x':
			case 'y':
			case 'z':
			case '{':
			case '|':
			case '}':
			case '~':
			case '\u007f':
				stringBuilder.Append(c);
				continue;
			case '±':
				stringBuilder.Append("%%p");
				continue;
			}
			if (c >= '\u0080')
			{
				StringBuilder stringBuilder2 = stringBuilder.Append("\\U+");
				int num = c;
				stringBuilder2.Append(num.ToString("X4", CultureInfo.InvariantCulture));
			}
		}
		return stringBuilder.ToString();
	}

	private static string LineType(string style)
	{
		if (!(style == "DASHED"))
		{
			if (style == "CENTER")
			{
				return "CENTER";
			}
			return "CONTINUOUS";
		}
		return "DASHED";
	}

	public static string Export(string filePath, string code, string name, IList<TankDrawingPage> pages)
	{
		if (pages == null || pages.Count == 0)
		{
			return "Chua co to ban ve de xuat DXF.";
		}
		double num = Math.Max(1, pages[0].FrameScale);
		pCHlZLJiyP0AfhyFS9ta pCHlZLJiyP0AfhyFS9ta2 = new pCHlZLJiyP0AfhyFS9ta();
		pCHlZLJiyP0AfhyFS9ta2.G(0, "SECTION");
		pCHlZLJiyP0AfhyFS9ta2.G(2, "HEADER");
		pCHlZLJiyP0AfhyFS9ta2.G(9, "$ACADVER");
		pCHlZLJiyP0AfhyFS9ta2.G(1, "AC1009");
		pCHlZLJiyP0AfhyFS9ta2.G(9, "$DWGCODEPAGE");
		pCHlZLJiyP0AfhyFS9ta2.G(3, "ANSI_1258");
		pCHlZLJiyP0AfhyFS9ta2.G(9, "$LTSCALE");
		pCHlZLJiyP0AfhyFS9ta2.G(40, num);
		pCHlZLJiyP0AfhyFS9ta2.G(0, "ENDSEC");
		pCHlZLJiyP0AfhyFS9ta2.G(0, "SECTION");
		pCHlZLJiyP0AfhyFS9ta2.G(2, "TABLES");
		SdEeSLgaBnY(pCHlZLJiyP0AfhyFS9ta2);
		YureSC3Qc19(pCHlZLJiyP0AfhyFS9ta2);
		IoDeSiMTw4b(pCHlZLJiyP0AfhyFS9ta2);
		pCHlZLJiyP0AfhyFS9ta2.G(0, "ENDSEC");
		pCHlZLJiyP0AfhyFS9ta2.G(0, "SECTION");
		pCHlZLJiyP0AfhyFS9ta2.G(2, "ENTITIES");
		double num2 = 30.0;
		foreach (TankDrawingPage page in pages)
		{
			double double_ = (double)(page.Index - 1) * (page.PaperWidthMm + num2) * num;
			kgOeSe80myd(pCHlZLJiyP0AfhyFS9ta2, page, double_, num, code, name);
		}
		pCHlZLJiyP0AfhyFS9ta2.G(0, "ENDSEC");
		pCHlZLJiyP0AfhyFS9ta2.G(0, "EOF");
		string directoryName = Path.GetDirectoryName(filePath);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		File.WriteAllText(filePath, pCHlZLJiyP0AfhyFS9ta2.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		return "Da xuat " + pCHlZLJiyP0AfhyFS9ta2.Count + " doi tuong (" + pages.Count + " to) ra file DXF: " + filePath;
	}

	private static void SdEeSLgaBnY(pCHlZLJiyP0AfhyFS9ta pCHlZLJiyP0AfhyFS9ta_0)
	{
		pCHlZLJiyP0AfhyFS9ta_0.G(0, "TABLE");
		pCHlZLJiyP0AfhyFS9ta_0.G(2, "LTYPE");
		pCHlZLJiyP0AfhyFS9ta_0.G(70, "3");
		pCHlZLJiyP0AfhyFS9ta_0.G(0, "LTYPE");
		pCHlZLJiyP0AfhyFS9ta_0.G(2, "CONTINUOUS");
		pCHlZLJiyP0AfhyFS9ta_0.G(70, "0");
		pCHlZLJiyP0AfhyFS9ta_0.G(3, "Solid line");
		pCHlZLJiyP0AfhyFS9ta_0.G(72, "65");
		pCHlZLJiyP0AfhyFS9ta_0.G(73, "0");
		pCHlZLJiyP0AfhyFS9ta_0.G(40, 0.0);
		pCHlZLJiyP0AfhyFS9ta_0.G(0, "LTYPE");
		pCHlZLJiyP0AfhyFS9ta_0.G(2, "DASHED");
		pCHlZLJiyP0AfhyFS9ta_0.G(70, "0");
		pCHlZLJiyP0AfhyFS9ta_0.G(3, "Dashed");
		pCHlZLJiyP0AfhyFS9ta_0.G(72, "65");
		pCHlZLJiyP0AfhyFS9ta_0.G(73, "2");
		pCHlZLJiyP0AfhyFS9ta_0.G(40, 15.0);
		pCHlZLJiyP0AfhyFS9ta_0.G(49, 10.0);
		pCHlZLJiyP0AfhyFS9ta_0.G(49, -5.0);
		pCHlZLJiyP0AfhyFS9ta_0.G(0, "LTYPE");
		pCHlZLJiyP0AfhyFS9ta_0.G(2, "CENTER");
		pCHlZLJiyP0AfhyFS9ta_0.G(70, "0");
		pCHlZLJiyP0AfhyFS9ta_0.G(3, "Center");
		pCHlZLJiyP0AfhyFS9ta_0.G(72, "65");
		pCHlZLJiyP0AfhyFS9ta_0.G(73, "4");
		pCHlZLJiyP0AfhyFS9ta_0.G(40, 43.0);
		pCHlZLJiyP0AfhyFS9ta_0.G(49, 25.0);
		pCHlZLJiyP0AfhyFS9ta_0.G(49, -6.0);
		pCHlZLJiyP0AfhyFS9ta_0.G(49, 6.0);
		pCHlZLJiyP0AfhyFS9ta_0.G(49, -6.0);
		pCHlZLJiyP0AfhyFS9ta_0.G(0, "ENDTAB");
	}

	private static void YureSC3Qc19(pCHlZLJiyP0AfhyFS9ta pCHlZLJiyP0AfhyFS9ta_0)
	{
		pCHlZLJiyP0AfhyFS9ta_0.G(0, "TABLE");
		pCHlZLJiyP0AfhyFS9ta_0.G(2, "LAYER");
		pCHlZLJiyP0AfhyFS9ta_0.G(70, CaKeS9BDTo0.Length.ToString(CultureInfo.InvariantCulture));
		string[] caKeS9BDTo = CaKeS9BDTo0;
		foreach (string text in caKeS9BDTo)
		{
			pCHlZLJiyP0AfhyFS9ta_0.G(0, "LAYER");
			pCHlZLJiyP0AfhyFS9ta_0.G(2, text);
			pCHlZLJiyP0AfhyFS9ta_0.G(70, "0");
			pCHlZLJiyP0AfhyFS9ta_0.G(62, cUyeSH8fsno(text).ToString(CultureInfo.InvariantCulture));
			pCHlZLJiyP0AfhyFS9ta_0.G(6, "CONTINUOUS");
		}
		pCHlZLJiyP0AfhyFS9ta_0.G(0, "ENDTAB");
	}

	private static void IoDeSiMTw4b(pCHlZLJiyP0AfhyFS9ta pCHlZLJiyP0AfhyFS9ta_0)
	{
		pCHlZLJiyP0AfhyFS9ta_0.G(0, "TABLE");
		pCHlZLJiyP0AfhyFS9ta_0.G(2, "STYLE");
		pCHlZLJiyP0AfhyFS9ta_0.G(70, "1");
		pCHlZLJiyP0AfhyFS9ta_0.G(0, "STYLE");
		pCHlZLJiyP0AfhyFS9ta_0.G(2, "STANDARD");
		pCHlZLJiyP0AfhyFS9ta_0.G(70, "0");
		pCHlZLJiyP0AfhyFS9ta_0.G(40, 0.0);
		pCHlZLJiyP0AfhyFS9ta_0.G(41, 0.8);
		pCHlZLJiyP0AfhyFS9ta_0.G(50, 0.0);
		pCHlZLJiyP0AfhyFS9ta_0.G(71, "0");
		pCHlZLJiyP0AfhyFS9ta_0.G(42, 2.5);
		pCHlZLJiyP0AfhyFS9ta_0.G(3, "txt");
		pCHlZLJiyP0AfhyFS9ta_0.G(4, "");
		pCHlZLJiyP0AfhyFS9ta_0.G(0, "ENDTAB");
	}

	private static void kgOeSe80myd(pCHlZLJiyP0AfhyFS9ta pCHlZLJiyP0AfhyFS9ta_0, TankDrawingPage tankDrawingPage_0, double double_0, double double_1, string string_1, string string_2)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = tankDrawingPage_0.Scene;
		foreach (SceneLine line in scene.Lines)
		{
			Line(pCHlZLJiyP0AfhyFS9ta_0, line.Layer, line.fswsmQdDQEI, line.X1 + double_0, line.Y1, line.X2 + double_0, line.Y2);
		}
		foreach (ScenePolyline poly in scene.Polys)
		{
			List<Point> list = new List<Point>();
			foreach (Point item in poly.gl8sm2foyLO)
			{
				Point current3 = item;
				list.Add(new Point(current3.X + double_0, current3.Y));
			}
			tJSeSMB2naH(pCHlZLJiyP0AfhyFS9ta_0, poly.Layer, poly.JSxsmINC5fp, list, poly.kjdsmf7ri0R);
		}
		foreach (SceneCircle circle in scene.Circles)
		{
			Circle(pCHlZLJiyP0AfhyFS9ta_0, circle.Layer, circle.CX + double_0, circle.CY, circle.R);
		}
		foreach (SceneText text in scene.Texts)
		{
			Text(pCHlZLJiyP0AfhyFS9ta_0, text.Layer, text.X + double_0, text.Y, text.Height, text.Text, text.Align, text.omusmaMeFcL);
		}
		foreach (SceneLeader leader in scene.Leaders)
		{
			List<Point> list2 = new List<Point>();
			foreach (Point item2 in leader.gY6smd5Z7uL)
			{
				Point current7 = item2;
				list2.Add(new Point(current7.X + double_0, current7.Y));
			}
			tJSeSMB2naH(pCHlZLJiyP0AfhyFS9ta_0, leader.Layer, "SOLID", list2, bool_0: false);
		}
		foreach (SceneDimension dim in scene.Dims)
		{
			Dim(pCHlZLJiyP0AfhyFS9ta_0, (string)(object)dim, double_0, double_1);
		}
		double paperWidthMm = tankDrawingPage_0.PaperWidthMm;
		double paperHeightMm = tankDrawingPage_0.PaperHeightMm;
		double num = 10.0;
		double num2 = double_0 + 25.0 * double_1;
		double num3 = double_0 + (paperWidthMm - num) * double_1;
		double num4 = num * double_1;
		double num5 = (paperHeightMm - 10.0) * double_1;
		tJSeSMB2naH(pCHlZLJiyP0AfhyFS9ta_0, "HT_net khung", "SOLID", new Point[4]
		{
			new Point(num2, num4),
			new Point(num3, num4),
			new Point(num3, num5),
			new Point(num2, num5)
		}, bool_0: true);
		double num6 = double_0 + (paperWidthMm - num - 180.0) * double_1;
		double num7 = 36.0 * double_1;
		tJSeSMB2naH(pCHlZLJiyP0AfhyFS9ta_0, "HT_net khung", "SOLID", new Point[4]
		{
			new Point(num6, num4),
			new Point(num3, num4),
			new Point(num3, num7),
			new Point(num6, num7)
		}, bool_0: true);
		double h = PaperSceneWriter.TitleMm * double_1;
		double h2 = PaperSceneWriter.TextMm * double_1;
		Text(pCHlZLJiyP0AfhyFS9ta_0, "HT_Name", num6 + 4.0 * double_1, num4 + 24.0 * double_1, h, "BE " + string_1 + " - " + string_2, "LEFT", 0.0);
		Text(pCHlZLJiyP0AfhyFS9ta_0, "HT_text", num6 + 4.0 * double_1, num4 + 14.0 * double_1, h2, "TO " + tankDrawingPage_0.Index + "/" + tankDrawingPage_0.Count + "   TL 1:" + tankDrawingPage_0.FrameScale, "LEFT", 0.0);
		Text(pCHlZLJiyP0AfhyFS9ta_0, "HT_text", num6 + 4.0 * double_1, num4 + 6.0 * double_1, h2, tankDrawingPage_0.Title, "LEFT", 0.0);
	}

	private static void FkUeSl1xWJH(pCHlZLJiyP0AfhyFS9ta pCHlZLJiyP0AfhyFS9ta_0, string string_1, string string_2, string string_3)
	{
		pCHlZLJiyP0AfhyFS9ta_0.G(0, string_1);
		pCHlZLJiyP0AfhyFS9ta_0.G(8, string_2);
		string text = LineType(string_3);
		if (text != "CONTINUOUS")
		{
			pCHlZLJiyP0AfhyFS9ta_0.G(6, text);
		}
		pCHlZLJiyP0AfhyFS9ta_0.Count++;
	}

	private static void Line(pCHlZLJiyP0AfhyFS9ta d, string layer, string style, double x1, double y1, double x2, double y2)
	{
		FkUeSl1xWJH(d, "LINE", layer, style);
		d.G(10, x1);
		d.G(20, y1);
		d.G(30, 0.0);
		d.G(11, x2);
		d.G(21, y2);
		d.G(31, 0.0);
	}

	private static void tJSeSMB2naH(pCHlZLJiyP0AfhyFS9ta pCHlZLJiyP0AfhyFS9ta_0, string string_1, string string_2, IList<Point> ilist_0, bool bool_0)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (ilist_0.Count < 2)
		{
			return;
		}
		FkUeSl1xWJH(pCHlZLJiyP0AfhyFS9ta_0, "POLYLINE", string_1, string_2);
		pCHlZLJiyP0AfhyFS9ta_0.G(66, "1");
		pCHlZLJiyP0AfhyFS9ta_0.G(70, (!bool_0) ? "0" : "1");
		foreach (Point item in ilist_0)
		{
			Point current = item;
			pCHlZLJiyP0AfhyFS9ta_0.G(0, "VERTEX");
			pCHlZLJiyP0AfhyFS9ta_0.G(8, string_1);
			pCHlZLJiyP0AfhyFS9ta_0.G(10, current.X);
			pCHlZLJiyP0AfhyFS9ta_0.G(20, current.Y);
			pCHlZLJiyP0AfhyFS9ta_0.G(30, 0.0);
		}
		pCHlZLJiyP0AfhyFS9ta_0.G(0, "SEQEND");
		pCHlZLJiyP0AfhyFS9ta_0.G(8, string_1);
	}

	private static void Circle(pCHlZLJiyP0AfhyFS9ta d, string layer, double cx, double cy, double r)
	{
		FkUeSl1xWJH(d, "CIRCLE", layer, "SOLID");
		d.G(10, cx);
		d.G(20, cy);
		d.G(30, 0.0);
		d.G(40, r);
	}

	private static void Text(pCHlZLJiyP0AfhyFS9ta d, string layer, double x, double y, double h, string text, string align, double angle)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			FkUeSl1xWJH(d, "TEXT", layer, "SOLID");
			d.G(10, x);
			d.G(20, y);
			d.G(30, 0.0);
			d.G(40, h);
			d.G(1, XYieSUqknF6(text));
			if (Math.Abs(angle) > 1E-06)
			{
				d.G(50, angle);
			}
			d.G(41, 0.8);
			int num = ((align == "CENTER") ? 1 : ((align == "RIGHT") ? 2 : 0));
			if (num != 0)
			{
				d.G(72, num.ToString(CultureInfo.InvariantCulture));
				d.G(11, x);
				d.G(21, y);
				d.G(31, 0.0);
			}
		}
	}

	private static void Dim(pCHlZLJiyP0AfhyFS9ta d, string dm, double ox, double s)
	{
		bool flag = ((SceneDimension)(object)dm).Orientation == "V";
		double num = 1.0 * s;
		double num2 = 0.9 * s;
		double num3 = Math.Max(1.8, RevitDraftingRenderer.DimTextMm) * s;
		double num4 = ((SceneDimension)(object)dm).X1 + ox;
		double num5 = ((SceneDimension)(object)dm).X2 + ox;
		double y = ((SceneDimension)(object)dm).Y1;
		double y2 = ((SceneDimension)(object)dm).Y2;
		double num6 = ((((SceneDimension)(object)dm).XYSsmklBOOc <= 1E-09) ? 1.0 : ((SceneDimension)(object)dm).XYSsmklBOOc);
		if (flag)
		{
			double num7 = ((SceneDimension)(object)dm).N0AsmoeEyRh + ox;
			double num8 = ((!(num7 < num4)) ? 1 : (-1));
			Line(d, "HT_dim", "SOLID", num4, y, num7 + num8 * num, y);
			Line(d, "HT_dim", "SOLID", num5, y2, num7 + num8 * num, y2);
			Line(d, "HT_dim", "SOLID", num7, y, num7, y2);
			Line(d, "HT_dim", "SOLID", num7 - num2, y - num2, num7 + num2, y + num2);
			Line(d, "HT_dim", "SOLID", num7 - num2, y2 - num2, num7 + num2, y2 + num2);
			double num9 = Math.Abs(y2 - y) * num6;
			string text = (string.IsNullOrWhiteSpace(((SceneDimension)(object)dm).Text) ? num9.ToString("0", CultureInfo.InvariantCulture) : ((SceneDimension)(object)dm).Text.Trim());
			Text(d, "HT_dim", num7 - num3 * 0.3, (y + y2) / 2.0, num3, text, "CENTER", 90.0);
		}
		else
		{
			double n0AsmoeEyRh = ((SceneDimension)(object)dm).N0AsmoeEyRh;
			double num10 = ((!(n0AsmoeEyRh < y)) ? 1 : (-1));
			Line(d, "HT_dim", "SOLID", num4, y, num4, n0AsmoeEyRh + num10 * num);
			Line(d, "HT_dim", "SOLID", num5, y2, num5, n0AsmoeEyRh + num10 * num);
			Line(d, "HT_dim", "SOLID", num4, n0AsmoeEyRh, num5, n0AsmoeEyRh);
			Line(d, "HT_dim", "SOLID", num4 - num2, n0AsmoeEyRh - num2, num4 + num2, n0AsmoeEyRh + num2);
			Line(d, "HT_dim", "SOLID", num5 - num2, n0AsmoeEyRh - num2, num5 + num2, n0AsmoeEyRh + num2);
			double num9 = Math.Abs(num5 - num4) * num6;
			string text2 = (string.IsNullOrWhiteSpace(((SceneDimension)(object)dm).Text) ? num9.ToString("0", CultureInfo.InvariantCulture) : ((SceneDimension)(object)dm).Text.Trim());
			Text(d, "HT_dim", (num4 + num5) / 2.0, n0AsmoeEyRh + num3 * 0.3, num3, text2, "CENTER", 0.0);
		}
	}

	static SceneDxfExporter()
	{
		CaKeS9BDTo0 = new string[9] { "HT_net thay", "HT_net khuat", "HT_net manh", "HT_Hatch", "HT_dim", "HT_text", "HT_Name", "HT_Link", "HT_net khung" };
	}

	internal static bool H71ir4QTjepXER6nhVaD()
	{
		return gYGJGrQTmNpD2SrflXoU == null;
	}
}
