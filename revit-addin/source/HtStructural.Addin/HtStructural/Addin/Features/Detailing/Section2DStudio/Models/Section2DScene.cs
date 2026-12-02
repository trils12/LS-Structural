using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public class Section2DScene
{
	[CompilerGenerated]
	private string YZuCBwaAZfW = "Arial";

	[CompilerGenerated]
	private double iskCBQfPsnF = 40.0;

	[CompilerGenerated]
	private double Na1CB6gLYu7 = 50.0;

	[CompilerGenerated]
	private readonly List<Section2DLineSegment> LtbCBrKZSmr = new List<Section2DLineSegment>();

	[CompilerGenerated]
	private readonly List<Section2DPolyline> XkgCBXwRoTS = new List<Section2DPolyline>();

	[CompilerGenerated]
	private readonly List<Section2DCircle> XWlCB0KiTHt = new List<Section2DCircle>();

	[CompilerGenerated]
	private readonly List<Section2DText> ujjCB2hYjPp = new List<Section2DText>();

	[CompilerGenerated]
	private readonly List<Section2DDimension> J7YCBfqbRTY = new List<Section2DDimension>();

	[CompilerGenerated]
	private readonly List<Section2DBarPoint> CRSCBI3jTDJ = new List<Section2DBarPoint>();

	[CompilerGenerated]
	private readonly List<Section2DStirrupShape> dadCByW19rp = new List<Section2DStirrupShape>();

	private static object M33xT2wo2AbUFns46JVX;

	public string FontFamilyName
	{
		[CompilerGenerated]
		get
		{
			return YZuCBwaAZfW;
		}
		[CompilerGenerated]
		set
		{
			YZuCBwaAZfW = value;
		}
	}

	public double TextHeightModelMm
	{
		[CompilerGenerated]
		get
		{
			return iskCBQfPsnF;
		}
		[CompilerGenerated]
		set
		{
			iskCBQfPsnF = value;
		}
	}

	public double TitleHeightModelMm
	{
		[CompilerGenerated]
		get
		{
			return Na1CB6gLYu7;
		}
		[CompilerGenerated]
		set
		{
			Na1CB6gLYu7 = value;
		}
	}

	public List<Section2DLineSegment> Lines
	{
		[CompilerGenerated]
		get
		{
			return LtbCBrKZSmr;
		}
	}

	public List<Section2DPolyline> Polys
	{
		[CompilerGenerated]
		get
		{
			return XkgCBXwRoTS;
		}
	}

	public List<Section2DCircle> Circles
	{
		[CompilerGenerated]
		get
		{
			return XWlCB0KiTHt;
		}
	}

	public List<Section2DText> Texts
	{
		[CompilerGenerated]
		get
		{
			return ujjCB2hYjPp;
		}
	}

	public List<Section2DDimension> Dims
	{
		[CompilerGenerated]
		get
		{
			return J7YCBfqbRTY;
		}
	}

	public List<Section2DBarPoint> BarNodes
	{
		[CompilerGenerated]
		get
		{
			return CRSCBI3jTDJ;
		}
	}

	public List<Section2DStirrupShape> TieRecords
	{
		[CompilerGenerated]
		get
		{
			return dadCByW19rp;
		}
	}

	public void XBjCBbPVWve(Section2DScene section2DScene_0, double double_2, double double_3)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		if (section2DScene_0 == null)
		{
			return;
		}
		Vector val = new Vector(double_2, double_3);
		foreach (Section2DLineSegment line in section2DScene_0.Lines)
		{
			Lines.Add(new Section2DLineSegment
			{
				A = line.A + val,
				B = line.B + val,
				Layer = line.Layer,
				Dashed = line.Dashed,
				IsSymbol = line.IsSymbol
			});
		}
		foreach (Section2DPolyline poly in section2DScene_0.Polys)
		{
			Section2DPolyline section2DPolyline = new Section2DPolyline
			{
				Layer = poly.Layer
			};
			foreach (Point point in poly.Points)
			{
				section2DPolyline.Points.Add(point + val);
			}
			Polys.Add(section2DPolyline);
		}
		foreach (Section2DCircle circle in section2DScene_0.Circles)
		{
			Circles.Add(new Section2DCircle
			{
				Center = circle.Center + val,
				Radius = circle.Radius,
				Layer = circle.Layer,
				Filled = circle.Filled
			});
		}
		foreach (Section2DText text in section2DScene_0.Texts)
		{
			Texts.Add(new Section2DText
			{
				Pos = text.Pos + val,
				Text = text.Text,
				Height = text.Height,
				Layer = text.Layer,
				Align = text.Align,
				Bold = text.Bold,
				AngleDeg = text.AngleDeg
			});
		}
		foreach (Section2DDimension dim in section2DScene_0.Dims)
		{
			Dims.Add(new Section2DDimension
			{
				P1 = dim.P1 + val,
				P2 = dim.P2 + val,
				LinePos = dim.LinePos + val,
				Vertical = dim.Vertical,
				TextOverride = dim.TextOverride
			});
		}
		foreach (Section2DBarPoint barNode in section2DScene_0.BarNodes)
		{
			BarNodes.Add(new Section2DBarPoint
			{
				Index = BarNodes.Count,
				Center = barNode.Center + val,
				LocalCenter = barNode.LocalCenter,
				Radius = barNode.Radius,
				GroupKey = barNode.GroupKey
			});
		}
	}

	public bool MjACBvYn88h(out Rect rect_0)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		double FbWRCRkFOGM = double.MaxValue;
		double PUKRCJ1nXpa = double.MaxValue;
		double Ts4RCDFwmQT = double.MinValue;
		double XMJRCbHmopK = double.MinValue;
		foreach (Section2DLineSegment line in Lines)
		{
			G6CCBh4vf5b(line.A);
			G6CCBh4vf5b(line.B);
		}
		foreach (Section2DPolyline poly in Polys)
		{
			foreach (Point point in poly.Points)
			{
				G6CCBh4vf5b(point);
			}
		}
		Point val;
		foreach (Section2DCircle circle in Circles)
		{
			val = circle.Center;
			double num = val.X - circle.Radius;
			val = circle.Center;
			G6CCBh4vf5b(new Point(num, val.Y - circle.Radius));
			val = circle.Center;
			double num2 = val.X + circle.Radius;
			val = circle.Center;
			G6CCBh4vf5b(new Point(num2, val.Y + circle.Radius));
		}
		foreach (Section2DDimension dim in Dims)
		{
			G6CCBh4vf5b(dim.P1);
			G6CCBh4vf5b(dim.P2);
			G6CCBh4vf5b(dim.LinePos);
		}
		foreach (Section2DText text in Texts)
		{
			double num3 = (double)(text.Text?.Length ?? 0) * text.Height * 0.6;
			double num4;
			if (text.Align == TextAlign.Center)
			{
				val = text.Pos;
				num4 = val.X - num3 * 0.5;
			}
			else if (text.Align == TextAlign.Right)
			{
				val = text.Pos;
				num4 = val.X - num3;
			}
			else
			{
				val = text.Pos;
				num4 = val.X;
			}
			double num5 = num4;
			val = text.Pos;
			G6CCBh4vf5b(new Point(num5, val.Y - text.Height * 0.6));
			double num6 = num4 + num3;
			val = text.Pos;
			G6CCBh4vf5b(new Point(num6, val.Y + text.Height * 0.6));
		}
		if (FbWRCRkFOGM <= Ts4RCDFwmQT)
		{
			rect_0 = new Rect(FbWRCRkFOGM, PUKRCJ1nXpa, Ts4RCDFwmQT - FbWRCRkFOGM, XMJRCbHmopK - PUKRCJ1nXpa);
			return true;
		}
		rect_0 = Rect.Empty;
		return false;
		void G6CCBh4vf5b(Point point_0)
		{
			if (!(point_0.X >= FbWRCRkFOGM))
			{
				FbWRCRkFOGM = point_0.X;
			}
			if (!(point_0.Y >= PUKRCJ1nXpa))
			{
				PUKRCJ1nXpa = point_0.Y;
			}
			if (!(point_0.X <= Ts4RCDFwmQT))
			{
				Ts4RCDFwmQT = point_0.X;
			}
			if (point_0.Y > XMJRCbHmopK)
			{
				XMJRCbHmopK = point_0.Y;
			}
		}
	}

	public DrawingScene i9rCBBgLhAf(double double_2 = 210.0, double double_3 = 148.0)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene drawingScene = new DrawingScene();
		Point val;
		foreach (Section2DLineSegment line in Lines)
		{
			List<SceneLine> lines = drawingScene.Lines;
			SceneLine sceneLine = new SceneLine();
			val = line.A;
			sceneLine.X1 = val.X + double_2;
			val = line.A;
			sceneLine.Y1 = val.Y + double_3;
			val = line.B;
			sceneLine.X2 = val.X + double_2;
			val = line.B;
			sceneLine.Y2 = val.Y + double_3;
			sceneLine.Layer = ffBCBG4HJFq(line.Layer);
			sceneLine.fswsmQdDQEI = (line.Dashed ? "DASHED" : "SOLID");
			sceneLine.Symbol = line.IsSymbol || line.Dashed;
			lines.Add(sceneLine);
		}
		foreach (Section2DPolyline poly in Polys)
		{
			if (poly.Points == null || poly.Points.Count < 2)
			{
				continue;
			}
			ScenePolyline scenePolyline = new ScenePolyline
			{
				Layer = ffBCBG4HJFq(poly.Layer),
				JSxsmINC5fp = "SOLID",
				kjdsmf7ri0R = false
			};
			foreach (Point point in poly.Points)
			{
				Point current3 = point;
				scenePolyline.gl8sm2foyLO.Add(new Point(current3.X + double_2, current3.Y + double_3));
			}
			drawingScene.Polys.Add(scenePolyline);
		}
		foreach (Section2DCircle circle in Circles)
		{
			List<SceneCircle> circles = drawingScene.Circles;
			SceneCircle sceneCircle = new SceneCircle();
			val = circle.Center;
			sceneCircle.CX = val.X + double_2;
			val = circle.Center;
			sceneCircle.CY = val.Y + double_3;
			sceneCircle.R = circle.Radius;
			sceneCircle.Layer = ffBCBG4HJFq(circle.Layer);
			sceneCircle.Fill = (circle.Filled ? "#FF3B30" : "");
			sceneCircle.Symbol = !circle.Filled;
			circles.Add(sceneCircle);
		}
		foreach (Section2DText text2 in Texts)
		{
			List<SceneText> texts = drawingScene.Texts;
			SceneText sceneText = new SceneText();
			val = text2.Pos;
			sceneText.X = val.X + double_2;
			val = text2.Pos;
			sceneText.Y = val.Y + double_3;
			sceneText.Text = text2.Text;
			sceneText.Height = text2.Height;
			sceneText.Layer = ffBCBG4HJFq(text2.Layer);
			ref string align = ref sceneText.Align;
			string text;
			if (text2.Align == TextAlign.Center)
			{
				text = "CENTER";
			}
			else
			{
				text = ((text2.Align != TextAlign.Right) ? "LEFT" : "RIGHT");
			}
			align = text;
			sceneText.omusmaMeFcL = text2.AngleDeg;
			texts.Add(sceneText);
		}
		foreach (Section2DDimension dim in Dims)
		{
			List<SceneDimension> dims = drawingScene.Dims;
			SceneDimension iwGfUosmEKvn1UoNYvB9 = new SceneDimension();
			val = dim.P1;
			iwGfUosmEKvn1UoNYvB9.X1 = val.X + double_2;
			val = dim.P1;
			iwGfUosmEKvn1UoNYvB9.Y1 = val.Y + double_3;
			val = dim.P2;
			iwGfUosmEKvn1UoNYvB9.X2 = val.X + double_2;
			val = dim.P2;
			iwGfUosmEKvn1UoNYvB9.Y2 = val.Y + double_3;
			double n0AsmoeEyRh;
			if (!dim.Vertical)
			{
				val = dim.LinePos;
				n0AsmoeEyRh = val.Y + double_3;
			}
			else
			{
				val = dim.LinePos;
				n0AsmoeEyRh = val.X + double_2;
			}
			iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh = n0AsmoeEyRh;
			iwGfUosmEKvn1UoNYvB9.Orientation = (dim.Vertical ? "V" : "H");
			iwGfUosmEKvn1UoNYvB9.Text = dim.TextOverride;
			iwGfUosmEKvn1UoNYvB9.Layer = "HT_dim";
			dims.Add(iwGfUosmEKvn1UoNYvB9);
		}
		return drawingScene;
	}

	private static string ffBCBG4HJFq(string string_1)
	{
		if (!string.IsNullOrEmpty(string_1))
		{
			string text = string_1.ToUpperInvariant();
			if (!text.Contains("THEP_CHINH"))
			{
				if (text.Contains("THEP_DAI"))
				{
					return "HT_thep dai";
				}
				if (text.Contains("MANH"))
				{
					return "HT_net manh";
				}
				if (!text.Contains("TRUC"))
				{
					if (text.Contains("DIM"))
					{
						return "HT_dim";
					}
					if (!text.Contains("TITLE"))
					{
						if (text.Contains("TEXT"))
						{
							return "HT_text";
						}
						return "HT_net thay";
					}
					return "HT_name";
				}
				return "HT_grid";
			}
			return "HT_thep chu";
		}
		return "HT_net thay";
	}

	internal static bool FUsr0Ywof0We7EacLcqt()
	{
		return M33xT2wo2AbUFns46JVX == null;
	}
}
