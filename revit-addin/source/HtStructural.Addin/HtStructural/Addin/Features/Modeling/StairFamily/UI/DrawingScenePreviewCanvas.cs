using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public sealed class DrawingScenePreviewCanvas : FrameworkElement
{
	private DrawingScene MSZefDQQRZB;

	private Rect BaCefbxBZMd = Rect.Empty;

	private double s7UefvEWb3n = 1.0;

	private double PjkefBvFfhd;

	private double EycefGoNZQl;

	private bool itrefhIJ9Zn;

	private Point suAefwxRHPT;

	private bool Mn2efQPaKKt = true;

	private static readonly Brush nmtef6GM21B;

	private static readonly Typeface hLqefrfUAbb;

	private double yeiefXX02J5;

	private static readonly Brush E5Ief0wrDgi;

	private static readonly Brush Mjgef2D09FV;

	private static readonly Brush Qkleff4Vy29;

	private static readonly Brush EyfefIXx8yd;

	private static readonly Brush jYpefyTEP14;

	internal static object P21FZqQcCJs0V6ECHHa8;

	public DrawingScene Scene
	{
		get
		{
			return MSZefDQQRZB;
		}
		set
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			MSZefDQQRZB = value;
			yeiefXX02J5 = 0.0;
			BaCefbxBZMd = ((value == null) ? Rect.Empty : SceneComposer.HWWeIPXpxwo(value));
			Mn2efQPaKKt = true;
			X3CefcZ7cUc();
		}
	}

	public DrawingScenePreviewCanvas()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ClipToBounds = true;
		Focusable = true;
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			if (Mn2efQPaKKt)
			{
				X3CefcZ7cUc();
			}
		};
	}

	private static Brush rOlefNR7V0y(Freezable freezable_0)
	{
		freezable_0.Freeze();
		return (Brush)(object)freezable_0;
	}

	public void X3CefcZ7cUc()
	{
		if (BaCefbxBZMd.IsEmpty || ActualWidth < 10.0 || ActualHeight < 10.0)
		{
			InvalidateVisual();
			return;
		}
		double num = 30.0;
		double val = (ActualWidth - 60.0) / Math.Max(1.0, BaCefbxBZMd.Width);
		double val2 = (ActualHeight - 60.0) / Math.Max(1.0, BaCefbxBZMd.Height);
		s7UefvEWb3n = Math.Max(1E-06, Math.Min(val, val2));
		PjkefBvFfhd = num + (ActualWidth - 60.0 - BaCefbxBZMd.Width * s7UefvEWb3n) / 2.0 - BaCefbxBZMd.X * s7UefvEWb3n;
		EycefGoNZQl = ActualHeight - num - (ActualHeight - 60.0 - BaCefbxBZMd.Height * s7UefvEWb3n) / 2.0 + BaCefbxBZMd.Y * s7UefvEWb3n;
		Mn2efQPaKKt = false;
		InvalidateVisual();
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseWheel(e);
		Point position = e.GetPosition(this);
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = (position.X - PjkefBvFfhd) / s7UefvEWb3n;
		double num3 = (EycefGoNZQl - position.Y) / s7UefvEWb3n;
		s7UefvEWb3n *= num;
		PjkefBvFfhd = position.X - num2 * s7UefvEWb3n;
		EycefGoNZQl = position.Y + num3 * s7UefvEWb3n;
		InvalidateVisual();
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		Focus();
		if (e.ClickCount != 2)
		{
			itrefhIJ9Zn = true;
			suAefwxRHPT = e.GetPosition(this);
			CaptureMouse();
		}
		else
		{
			X3CefcZ7cUc();
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		if (itrefhIJ9Zn)
		{
			Point position = e.GetPosition(this);
			PjkefBvFfhd += position.X - suAefwxRHPT.X;
			EycefGoNZQl += position.Y - suAefwxRHPT.Y;
			suAefwxRHPT = position;
			InvalidateVisual();
		}
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		base.OnMouseUp(e);
		itrefhIJ9Zn = false;
		ReleaseMouseCapture();
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		dc.DrawRectangle(nmtef6GM21B, null, new Rect(0.0, 0.0, ActualWidth, ActualHeight));
		if (MSZefDQQRZB == null)
		{
			return;
		}
		double num = s7UefvEWb3n;
		double double_ = 1.0 / num;
		dc.PushTransform(new MatrixTransform(num, 0.0, 0.0, 0.0 - num, PjkefBvFfhd, EycefGoNZQl));
		foreach (ScenePolyline poly in MSZefDQQRZB.Polys)
		{
			if (poly.gl8sm2foyLO.Count < 2)
			{
				continue;
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(poly.gl8sm2foyLO[0], isFilled: false, poly.kjdsmf7ri0R);
				for (int i = 1; i < poly.gl8sm2foyLO.Count; i++)
				{
					streamGeometryContext.LineTo(poly.gl8sm2foyLO[i], isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry).Freeze();
			dc.DrawGeometry(rRDefZe41Cp(poly.Fill, poly.Layer), gGgefRCo4OJ(poly.Layer, poly.JSxsmINC5fp, double_), streamGeometry);
		}
		foreach (SceneLine line in MSZefDQQRZB.Lines)
		{
			dc.DrawLine(gGgefRCo4OJ(line.Layer, line.fswsmQdDQEI, double_), new Point(line.X1, line.Y1), new Point(line.X2, line.Y2));
		}
		foreach (SceneCircle circle in MSZefDQQRZB.Circles)
		{
			dc.DrawEllipse(rRDefZe41Cp(circle.Fill, circle.Layer), gGgefRCo4OJ(circle.Layer, circle.FYQsm1I9AK3, double_), new Point(circle.CX, circle.CY), circle.R, circle.R);
		}
		foreach (SceneLeader leader in MSZefDQQRZB.Leaders)
		{
			Pen pen = gGgefRCo4OJ(leader.Layer, "SOLID", double_);
			for (int j = 0; j + 1 < leader.gY6smd5Z7uL.Count; j++)
			{
				dc.DrawLine(pen, leader.gY6smd5Z7uL[j], leader.gY6smd5Z7uL[j + 1]);
			}
		}
		foreach (SceneDimension dim in MSZefDQQRZB.Dims)
		{
			qTmefT9kYS4(dc, dim, double_);
		}
		foreach (SceneText text in MSZefDQQRZB.Texts)
		{
			DrawText(dc, text.Text, text.X, text.Y, text.Height, text.Align, text.omusmaMeFcL, Q29efPcqoFn(text.Layer));
		}
		dc.Pop();
	}

	private void qTmefT9kYS4(DrawingContext drawingContext_0, SceneDimension sceneDimension_0, double double_3)
	{
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		Pen pen = gGgefRCo4OJ(sceneDimension_0.Layer, "SOLID", double_3);
		double num = xRfef3j8PUK();
		double num2 = TextHeight();
		if (!(sceneDimension_0.Orientation == "V"))
		{
			double n0AsmoeEyRh = sceneDimension_0.N0AsmoeEyRh;
			double num3 = ((!(n0AsmoeEyRh < sceneDimension_0.Y1)) ? 1 : (-1));
			drawingContext_0.DrawLine(pen, new Point(sceneDimension_0.X1, sceneDimension_0.Y1), new Point(sceneDimension_0.X1, n0AsmoeEyRh + num3 * num));
			drawingContext_0.DrawLine(pen, new Point(sceneDimension_0.X2, sceneDimension_0.Y2), new Point(sceneDimension_0.X2, n0AsmoeEyRh + num3 * num));
			drawingContext_0.DrawLine(pen, new Point(sceneDimension_0.X1, n0AsmoeEyRh), new Point(sceneDimension_0.X2, n0AsmoeEyRh));
			drawingContext_0.DrawLine(pen, new Point(sceneDimension_0.X1 - num, n0AsmoeEyRh - num), new Point(sceneDimension_0.X1 + num, n0AsmoeEyRh + num));
			drawingContext_0.DrawLine(pen, new Point(sceneDimension_0.X2 - num, n0AsmoeEyRh - num), new Point(sceneDimension_0.X2 + num, n0AsmoeEyRh + num));
			string text = ((!string.IsNullOrWhiteSpace(sceneDimension_0.Text)) ? sceneDimension_0.Text : Math.Abs(sceneDimension_0.X2 - sceneDimension_0.X1).ToString("0", CultureInfo.InvariantCulture));
			DrawText(drawingContext_0, text, (sceneDimension_0.X1 + sceneDimension_0.X2) / 2.0, n0AsmoeEyRh + num2 * 0.3, num2, "CENTER", 0.0, Q29efPcqoFn(sceneDimension_0.Layer));
		}
		else
		{
			double n0AsmoeEyRh2 = sceneDimension_0.N0AsmoeEyRh;
			double num4 = ((!(n0AsmoeEyRh2 < sceneDimension_0.X1)) ? 1 : (-1));
			double num5 = num;
			drawingContext_0.DrawLine(pen, new Point(sceneDimension_0.X1, sceneDimension_0.Y1), new Point(n0AsmoeEyRh2 + num4 * num5, sceneDimension_0.Y1));
			drawingContext_0.DrawLine(pen, new Point(sceneDimension_0.X2, sceneDimension_0.Y2), new Point(n0AsmoeEyRh2 + num4 * num5, sceneDimension_0.Y2));
			drawingContext_0.DrawLine(pen, new Point(n0AsmoeEyRh2, sceneDimension_0.Y1), new Point(n0AsmoeEyRh2, sceneDimension_0.Y2));
			drawingContext_0.DrawLine(pen, new Point(n0AsmoeEyRh2 - num, sceneDimension_0.Y1 - num), new Point(n0AsmoeEyRh2 + num, sceneDimension_0.Y1 + num));
			drawingContext_0.DrawLine(pen, new Point(n0AsmoeEyRh2 - num, sceneDimension_0.Y2 - num), new Point(n0AsmoeEyRh2 + num, sceneDimension_0.Y2 + num));
			string text2 = ((!string.IsNullOrWhiteSpace(sceneDimension_0.Text)) ? sceneDimension_0.Text : Math.Abs(sceneDimension_0.Y2 - sceneDimension_0.Y1).ToString("0", CultureInfo.InvariantCulture));
			DrawText(drawingContext_0, text2, n0AsmoeEyRh2 - num2 * 0.3, (sceneDimension_0.Y1 + sceneDimension_0.Y2) / 2.0, num2, "CENTER", 90.0, Q29efPcqoFn(sceneDimension_0.Layer));
		}
	}

	private double TextHeight()
	{
		if (yeiefXX02J5 <= 0.0)
		{
			foreach (SceneText text in MSZefDQQRZB.Texts)
			{
				if (text.Height > 0.0 && (!(yeiefXX02J5 > 0.0) || text.Height < yeiefXX02J5))
				{
					yeiefXX02J5 = text.Height;
				}
			}
			if (yeiefXX02J5 <= 0.0)
			{
				yeiefXX02J5 = 50.0;
			}
		}
		return yeiefXX02J5;
	}

	private double xRfef3j8PUK()
	{
		return TextHeight() * 0.4;
	}

	private void DrawText(DrawingContext dc, string text, double x, double y, double height, string align, double angle, Brush brush)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(text) || !(height > 0.0) || !(height * s7UefvEWb3n >= 2.5))
		{
			return;
		}
		double pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
		FormattedText formattedText = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, hLqefrfUAbb, height, brush, pixelsPerDip);
		double num = 0.0;
		if (!(align == "CENTER"))
		{
			if (align == "RIGHT")
			{
				num = 0.0 - formattedText.Width;
			}
		}
		else
		{
			num = (0.0 - formattedText.Width) / 2.0;
		}
		dc.PushTransform(new TranslateTransform(x, y));
		dc.PushTransform(new RotateTransform(angle));
		dc.PushTransform(new ScaleTransform(1.0, -1.0));
		dc.DrawText(formattedText, new Point(num, 0.0 - formattedText.Height));
		dc.Pop();
		dc.Pop();
		dc.Pop();
	}

	private static Brush rRDefZe41Cp(string string_0, string string_1)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			return Q29efPcqoFn(string_1);
		}
		return null;
	}

	private static Brush Q29efPcqoFn(string string_0)
	{
		switch (string_0)
		{
		case "HT_dim":
			return Qkleff4Vy29;
		case "HT_Name":
			return EyfefIXx8yd;
		case "HT_net khuat":
		case "HT_net manh":
		case "HT_Hatch":
			return Mjgef2D09FV;
		case "HT_Link":
			return jYpefyTEP14;
		default:
			return E5Ief0wrDgi;
		}
	}

	private static Pen gGgefRCo4OJ(string string_0, string string_1, double double_3)
	{
		Brush brush = Q29efPcqoFn(string_0);
		double thickness = ((!(string_0 == "HT_net thay")) ? (1.0 * double_3) : (1.6 * double_3));
		Pen pen = new Pen(brush, thickness);
		if (string_1 == "DASHED")
		{
			pen.DashStyle = new DashStyle(new double[2] { 6.0, 3.0 }, 0.0);
		}
		else if (string_1 == "CENTER")
		{
			pen.DashStyle = new DashStyle(new double[4] { 10.0, 3.0, 2.0, 3.0 }, 0.0);
		}
		return pen;
	}

	static DrawingScenePreviewCanvas()
	{
		nmtef6GM21B = rOlefNR7V0y((Freezable)(object)new SolidColorBrush(Color.FromRgb(20, 21, 27)));
		hLqefrfUAbb = new Typeface("Arial");
		E5Ief0wrDgi = rOlefNR7V0y((Freezable)(object)new SolidColorBrush(Color.FromRgb(230, 232, 238)));
		Mjgef2D09FV = rOlefNR7V0y((Freezable)(object)new SolidColorBrush(Color.FromRgb(140, 147, 168)));
		Qkleff4Vy29 = rOlefNR7V0y((Freezable)(object)new SolidColorBrush(Color.FromRgb(74, 198, 155)));
		EyfefIXx8yd = rOlefNR7V0y((Freezable)(object)new SolidColorBrush(Color.FromRgb(229, 192, 90)));
		jYpefyTEP14 = rOlefNR7V0y((Freezable)(object)new SolidColorBrush(Color.FromRgb(74, 159, 229)));
	}

	[CompilerGenerated]
	private void eUmefJHBPZR(object sender, SizeChangedEventArgs e)
	{
		if (Mn2efQPaKKt)
		{
			X3CefcZ7cUc();
		}
	}

	internal static bool mTcl1fQciYZr2p5MhM7Y()
	{
		return P21FZqQcCJs0V6ECHHa8 == null;
	}
}
