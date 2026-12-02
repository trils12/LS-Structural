using System;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Column.Circular.Services;

public class CircularColumnDrawingCanvas : FrameworkElement
{
	private readonly VisualCollection aUiCXudDgE8;

	private readonly DrawingVisual Uk9CX1QpHcM = new DrawingVisual();

	private readonly DrawingVisual cSJCX7Zc3pb = new DrawingVisual();

	private readonly DrawingVisual sMhCXOs3cgc = new DrawingVisual();

	private CircularColumnDrawingPage ghqCXq7aXvE;

	private double eX8CXgaAoF5 = 0.25;

	private double QiJCXagxQyL = 40.0;

	private double pxBCXKS57eF = 300.0;

	private bool LxqCXEwKkGy;

	private bool qgdCX4Ym9Pn;

	private bool cF0CXorx0CV;

	private bool tppCXk37cyD;

	private Point lg9CXAHQylA;

	private Point bd7CXFlv1gG;

	private CircularColumnBarTagHitInfo INBCXYGX1Rr;

	private CircularColumnBlockHitInfo AlGCXdi6e2G;

	private bool BjSCXptTEOD;

	private bool tUbCXtuoZBL;

	private CircularColumnBarDotHitInfo KAACXzBAECq;

	private CircularColumnBarDotHitInfo dUTC0VImmCv;

	private CircularColumnBarHitInfo fd7C0nfucKB;

	private CircularColumnBarTagHitInfo BB2C0scvxHQ;

	private Point glOC0HRBc18;

	private static readonly Brush BgBrush;

	private static readonly Brush ROMC0UIBJCX;

	private static readonly Brush qKCC0LiAgWT;

	private static readonly Brush yDBC0C1UoK1;

	private static readonly Pen YJjC0iJd2kc;

	private static readonly Pen NvCC0eTCgU3;

	private static readonly Pen M5aC0lyZnXD;

	private static readonly Pen Tb3C0Mmsnh1;

	private static readonly Pen XYUC09sSfMN;

	private static readonly Pen AwKC0xTp9Eq;

	private static readonly Pen Y33C0mrsDlA;

	private static readonly Pen RENC0jBfJXB;

	private static readonly Pen gBcC0Nuiq3p;

	private static readonly Pen xZWC0cD8sRD;

	private static readonly Pen qIeC0TjLBvR;

	private static readonly Pen v3oC03vYcaI;

	private static readonly Pen D8OC0ZBBJmQ;

	private static readonly Pen QhHC0PRREhq;

	private static readonly Pen goNC0RdhdbD;

	private static readonly Pen pEVC0JisduQ;

	private static readonly Brush cWpC0DbJPuo;

	private static readonly Brush UpZC0bX2y1S;

	private static readonly Brush qkoC0vh7aCy;

	private static readonly Brush VfdC0BpQDWM;

	private static readonly Brush S9VC0GjeMZy;

	private static readonly Brush kFGC0hn1svh;

	private static readonly Brush ikPC0wkVpIH;

	private static readonly Brush AuWC0QsAYfQ;

	[CompilerGenerated]
	private Action<int, int, int> Hy5C06P4cKj;

	[CompilerGenerated]
	private Action<string, double, double> FQ4C0rMZRI6;

	[CompilerGenerated]
	private Action<int, Point> WbHC0XQumNh;

	[CompilerGenerated]
	private Action<string> nFgC00fkgCl;

	[CompilerGenerated]
	private Action<CircularColumnBarHitInfo> gjSC029i8hk;

	private bool iFsC0fYSQJ9 = true;

	internal static object L7YD90wAnNnLjMRmLsu4;

	public bool IsPickStirrupMode
	{
		get
		{
			return BjSCXptTEOD;
		}
		set
		{
			if (BjSCXptTEOD != value)
			{
				BjSCXptTEOD = value;
				if (!value)
				{
					KAACXzBAECq = null;
				}
				Cursor = (value ? Cursors.Cross : Cursors.Arrow);
				uwMCXZbARH8();
			}
		}
	}

	public bool ShowLinkArrows
	{
		get
		{
			return iFsC0fYSQJ9;
		}
		set
		{
			if (iFsC0fYSQJ9 != value)
			{
				iFsC0fYSQJ9 = value;
				uwMCXZbARH8();
			}
		}
	}

	public bool PickIsClosedMode
	{
		get
		{
			return tUbCXtuoZBL;
		}
		set
		{
			if (tUbCXtuoZBL != value)
			{
				tUbCXtuoZBL = value;
				uwMCXZbARH8();
			}
		}
	}

	protected override int VisualChildrenCount => aUiCXudDgE8.Count;

	public event Action<int, int, int> StirrupPairPicked
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, int> action = Hy5C06P4cKj;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref Hy5C06P4cKj, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = Hy5C06P4cKj;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref Hy5C06P4cKj, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string, double, double> ViewBlockDragged
	{
		[CompilerGenerated]
		add
		{
			Action<string, double, double> action = FQ4C0rMZRI6;
			Action<string, double, double> action2;
			do
			{
				action2 = action;
				Action<string, double, double> value2 = (Action<string, double, double>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref FQ4C0rMZRI6, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, double, double> action = FQ4C0rMZRI6;
			Action<string, double, double> action2;
			do
			{
				action2 = action;
				Action<string, double, double> value2 = (Action<string, double, double>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref FQ4C0rMZRI6, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, Point> TagOffsetDragged
	{
		[CompilerGenerated]
		add
		{
			Action<int, Point> action = WbHC0XQumNh;
			Action<int, Point> action2;
			do
			{
				action2 = action;
				Action<int, Point> value2 = (Action<int, Point>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref WbHC0XQumNh, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, Point> action = WbHC0XQumNh;
			Action<int, Point> action2;
			do
			{
				action2 = action;
				Action<int, Point> value2 = (Action<int, Point>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref WbHC0XQumNh, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string> HoverInfoChanged
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = nFgC00fkgCl;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref nFgC00fkgCl, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = nFgC00fkgCl;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref nFgC00fkgCl, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<CircularColumnBarHitInfo> RebarHovered
	{
		[CompilerGenerated]
		add
		{
			Action<CircularColumnBarHitInfo> action = gjSC029i8hk;
			Action<CircularColumnBarHitInfo> action2;
			do
			{
				action2 = action;
				Action<CircularColumnBarHitInfo> value2 = (Action<CircularColumnBarHitInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref gjSC029i8hk, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<CircularColumnBarHitInfo> action = gjSC029i8hk;
			Action<CircularColumnBarHitInfo> action2;
			do
			{
				action2 = action;
				Action<CircularColumnBarHitInfo> value2 = (Action<CircularColumnBarHitInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref gjSC029i8hk, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public CircularColumnDrawingCanvas()
	{
		aUiCXudDgE8 = new VisualCollection(this) { Uk9CX1QpHcM, cSJCX7Zc3pb, sMhCXOs3cgc };
		Focusable = true;
		ClipToBounds = true;
		SizeChanged += V9xCX9d8n36;
		MouseWheel += oB0CXbMNLYB;
		MouseDown += k1qCXvTUisI;
		MouseMove += s1bCXBsKOs5;
		MouseUp += aIdCXGxpTmP;
		MouseLeave += vvkCXhRGBPa;
		KeyDown += D51CXwaLfHw;
	}

	protected override Visual GetVisualChild(int index)
	{
		return aUiCXudDgE8[index];
	}

	public void hOJCXeYgehf(CircularColumnDrawingPage circularColumnDrawingPage_1, bool bool_7)
	{
		ghqCXq7aXvE = circularColumnDrawingPage_1;
		if (bool_7 || !LxqCXEwKkGy)
		{
			jF8CXxXPsZO(bool_7: false);
			LxqCXEwKkGy = true;
		}
		J8vCXc42EXY();
	}

	public void NwaCXlnWC4l()
	{
		jF8CXxXPsZO(bool_7: true);
	}

	public void PGrCXMAPH4u()
	{
		KAACXzBAECq = null;
		uwMCXZbARH8();
	}

	private void V9xCX9d8n36(object sender, SizeChangedEventArgs e)
	{
		h11CXTS91ZG();
		if (!LxqCXEwKkGy && ghqCXq7aXvE != null && ActualWidth > 20.0 && !(ActualHeight <= 20.0))
		{
			jF8CXxXPsZO(bool_7: false);
			LxqCXEwKkGy = true;
		}
		iTCCX32MUTx();
		uwMCXZbARH8();
	}

	private void jF8CXxXPsZO(bool bool_7)
	{
		double num = ((ActualWidth <= 10.0) ? 900.0 : ActualWidth);
		double num2 = ((ActualHeight <= 10.0) ? 500.0 : ActualHeight);
		if (!sblCXmeECKw(out var double_, out var double_2, out var double_3, out var double_4))
		{
			eX8CXgaAoF5 = 0.05;
			QiJCXagxQyL = 40.0;
			pxBCXKS57eF = num2 - 40.0;
			if (bool_7)
			{
				J8vCXc42EXY();
			}
			return;
		}
		double num3 = Math.Max(1.0, double_3 - double_);
		double num4 = Math.Max(1.0, double_4 - double_2);
		double val = Math.Max(10.0, num - 44.0) / num3;
		double val2 = Math.Max(10.0, num2 - 44.0) / num4;
		eX8CXgaAoF5 = Math.Min(val, val2);
		double num5 = 0.5 * (double_ + double_3);
		double num6 = 0.5 * (double_2 + double_4);
		QiJCXagxQyL = 0.5 * num - num5 * eX8CXgaAoF5;
		pxBCXKS57eF = 0.5 * num2 + num6 * eX8CXgaAoF5;
		if (bool_7)
		{
			J8vCXc42EXY();
		}
	}

	private bool sblCXmeECKw(out double double_3, out double double_4, out double double_5, out double double_6)
	{
		double_3 = double.MaxValue;
		double_4 = double.MaxValue;
		double_5 = double.MinValue;
		double_6 = double.MinValue;
		bool flag = false;
		if (ghqCXq7aXvE?.Scene != null && ghqCXq7aXvE.Scene.MYQsjHH8y7v(out var double_7, out var double_8, out var double_9, out var double_10))
		{
			double_3 = Math.Min(double_3, double_7);
			double_4 = Math.Min(double_4, double_8);
			double_5 = Math.Max(double_5, double_9);
			double_6 = Math.Max(double_6, double_10);
			flag = true;
		}
		if (ghqCXq7aXvE?.TitleBlockPreviewLinesScene != null)
		{
			foreach (Tuple<double, double, double, double> item in ghqCXq7aXvE.TitleBlockPreviewLinesScene)
			{
				if (item != null)
				{
					double_3 = Math.Min(double_3, Math.Min(item.Item1, item.Item3));
					double_4 = Math.Min(double_4, Math.Min(item.Item2, item.Item4));
					double_5 = Math.Max(double_5, Math.Max(item.Item1, item.Item3));
					double_6 = Math.Max(double_6, Math.Max(item.Item2, item.Item4));
					flag = true;
				}
			}
		}
		if (!flag)
		{
			double_3 = 0.0;
			double_4 = 0.0;
			double_5 = 1000.0;
			double_6 = 1000.0;
		}
		return flag;
	}

	private Point XMpCXjQaSlJ(double double_3, double double_4)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(QiJCXagxQyL + double_3 * eX8CXgaAoF5, pxBCXKS57eF - double_4 * eX8CXgaAoF5);
	}

	private Point z0PCXNGIbuO(Point point_3)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		double num = ((eX8CXgaAoF5 <= 1E-09) ? 1.0 : (1.0 / eX8CXgaAoF5));
		return new Point((point_3.X - QiJCXagxQyL) * num, (pxBCXKS57eF - point_3.Y) * num);
	}

	private void J8vCXc42EXY()
	{
		h11CXTS91ZG();
		iTCCX32MUTx();
		uwMCXZbARH8();
	}

	private void h11CXTS91ZG()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		double num = ((ActualWidth <= 1.0) ? 2000.0 : ActualWidth);
		double num2 = ((ActualHeight <= 1.0) ? 1200.0 : ActualHeight);
		using DrawingContext drawingContext = Uk9CX1QpHcM.RenderOpen();
		drawingContext.DrawRectangle(BgBrush, null, new Rect(0.0, 0.0, num, num2));
	}

	private void iTCCX32MUTx()
	{
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		using DrawingContext drawingContext = cSJCX7Zc3pb.RenderOpen();
		if (ghqCXq7aXvE == null)
		{
			return;
		}
		if (ghqCXq7aXvE.TitleBlockPreviewLinesScene != null && ghqCXq7aXvE.TitleBlockPreviewLinesScene.Count > 0)
		{
			foreach (Tuple<double, double, double, double> item in ghqCXq7aXvE.TitleBlockPreviewLinesScene)
			{
				if (item != null)
				{
					drawingContext.DrawLine(YJjC0iJd2kc, XMpCXjQaSlJ(item.Item1, item.Item2), XMpCXjQaSlJ(item.Item3, item.Item4));
				}
			}
		}
		DrawingScene scene = ghqCXq7aXvE.Scene;
		if (scene == null)
		{
			return;
		}
		if (scene.Polys != null)
		{
			foreach (ScenePolyline poly in scene.Polys)
			{
				if (poly?.gl8sm2foyLO != null && poly.gl8sm2foyLO.Count >= 2 && !string.IsNullOrEmpty(poly.Fill))
				{
					StreamGeometry geometry = c8gCXRW6IFh(poly);
					Brush brush = giMCXf20GE4(poly.Fill, poly.Layer);
					Pen pen = sD5CX2QH1Dp(poly.Layer, poly.JSxsmINC5fp, poly.Symbol);
					drawingContext.DrawGeometry(brush, pen, geometry);
				}
			}
		}
		if (scene.Circles != null)
		{
			foreach (SceneCircle circle in scene.Circles)
			{
				if (circle != null && !(circle.R <= 0.0) && string.Equals(circle.Fill, "#242A30", StringComparison.OrdinalIgnoreCase))
				{
					Point center = XMpCXjQaSlJ(circle.CX, circle.CY);
					double num = Math.Max(0.8, circle.R * eX8CXgaAoF5);
					Brush brush2 = sI4CXIQolm8(circle.Fill, circle.Layer);
					Pen pen2 = sD5CX2QH1Dp(circle.Layer, circle.FYQsm1I9AK3, circle.Symbol);
					drawingContext.DrawEllipse(brush2, pen2, center, num, num);
				}
			}
		}
		if (scene.Lines != null)
		{
			foreach (SceneLine line in scene.Lines)
			{
				if (line != null && !string.Equals(line.Layer, "HT_thep chu", StringComparison.OrdinalIgnoreCase) && !string.Equals(line.Layer, "HT_thep dai", StringComparison.OrdinalIgnoreCase))
				{
					Pen pen3 = sD5CX2QH1Dp(line.Layer, line.fswsmQdDQEI, line.Symbol);
					drawingContext.DrawLine(pen3, XMpCXjQaSlJ(line.X1, line.Y1), XMpCXjQaSlJ(line.X2, line.Y2));
				}
			}
		}
		if (scene.Polys != null)
		{
			foreach (ScenePolyline poly2 in scene.Polys)
			{
				if (poly2?.gl8sm2foyLO != null && poly2.gl8sm2foyLO.Count >= 2 && string.IsNullOrEmpty(poly2.Fill))
				{
					StreamGeometry geometry2 = c8gCXRW6IFh(poly2);
					Pen pen4 = sD5CX2QH1Dp(poly2.Layer, poly2.JSxsmINC5fp, poly2.Symbol);
					drawingContext.DrawGeometry(null, pen4, geometry2);
				}
			}
		}
		if (scene.Circles != null)
		{
			foreach (SceneCircle circle2 in scene.Circles)
			{
				if (circle2 != null && !(circle2.R <= 0.0) && !string.Equals(circle2.Fill, "#242A30", StringComparison.OrdinalIgnoreCase))
				{
					Point center2 = XMpCXjQaSlJ(circle2.CX, circle2.CY);
					double num2 = Math.Max(0.8, circle2.R * eX8CXgaAoF5);
					Brush brush3 = sI4CXIQolm8(circle2.Fill, circle2.Layer);
					Pen pen5 = ((circle2.Symbol && string.Equals(circle2.Layer, "HT_net manh", StringComparison.OrdinalIgnoreCase)) ? xZWC0cD8sRD : sD5CX2QH1Dp(circle2.Layer, circle2.FYQsm1I9AK3, circle2.Symbol));
					drawingContext.DrawEllipse(brush3, pen5, center2, num2, num2);
				}
			}
		}
		if (scene.Lines != null)
		{
			foreach (SceneLine line2 in scene.Lines)
			{
				if (line2 != null && (string.Equals(line2.Layer, "HT_thep chu", StringComparison.OrdinalIgnoreCase) || string.Equals(line2.Layer, "HT_thep dai", StringComparison.OrdinalIgnoreCase)))
				{
					Pen pen6 = sD5CX2QH1Dp(line2.Layer, line2.fswsmQdDQEI, line2.Symbol);
					drawingContext.DrawLine(pen6, XMpCXjQaSlJ(line2.X1, line2.Y1), XMpCXjQaSlJ(line2.X2, line2.Y2));
				}
			}
		}
		if (scene.Leaders != null)
		{
			foreach (SceneLeader leader in scene.Leaders)
			{
				if (leader?.gY6smd5Z7uL != null && leader.gY6smd5Z7uL.Count >= 2)
				{
					Pen pen7 = sD5CX2QH1Dp(leader.Layer, "SOLID", bool_7: true);
					Point val;
					for (int i = 0; i + 1 < leader.gY6smd5Z7uL.Count; i++)
					{
						val = leader.gY6smd5Z7uL[i];
						double x = val.X;
						val = leader.gY6smd5Z7uL[i];
						Point point = XMpCXjQaSlJ(x, val.Y);
						val = leader.gY6smd5Z7uL[i + 1];
						double x2 = val.X;
						val = leader.gY6smd5Z7uL[i + 1];
						drawingContext.DrawLine(pen7, point, XMpCXjQaSlJ(x2, val.Y));
					}
					val = leader.gY6smd5Z7uL[0];
					double x3 = val.X;
					val = leader.gY6smd5Z7uL[0];
					Point center3 = XMpCXjQaSlJ(x3, val.Y);
					Brush brush4 = ((!string.Equals(leader.Layer, "HT_Link", StringComparison.OrdinalIgnoreCase)) ? ikPC0wkVpIH : VfdC0BpQDWM);
					drawingContext.DrawEllipse(brush4, null, center3, 2.0, 2.0);
				}
			}
		}
		if (scene.Dims != null)
		{
			foreach (SceneDimension dim in scene.Dims)
			{
				jdhCXJggL09(drawingContext, dim);
			}
		}
		if (scene.Texts == null)
		{
			return;
		}
		foreach (SceneText text in scene.Texts)
		{
			q42CXDorfFI(drawingContext, text);
		}
	}

	private void uwMCXZbARH8()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		using DrawingContext drawingContext = sMhCXOs3cgc.RenderOpen();
		if (ghqCXq7aXvE == null)
		{
			return;
		}
		if (tppCXk37cyD && AlGCXdi6e2G != null)
		{
			Point val = new Point(bd7CXFlv1gG.X - lg9CXAHQylA.X, bd7CXFlv1gG.Y - lg9CXAHQylA.Y);
			Rect boundsScene = AlGCXdi6e2G.BoundsScene;
			Point val2 = XMpCXjQaSlJ(boundsScene.Left, boundsScene.Top + boundsScene.Height);
			Point val3 = XMpCXjQaSlJ(boundsScene.Right, boundsScene.Top);
			drawingContext.DrawRectangle(rectangle: new Rect(val2.X + val.X, val2.Y + val.Y, Math.Max(4.0, val3.X - val2.X), Math.Max(4.0, val3.Y - val2.Y)), brush: yDBC0C1UoK1, pen: goNC0RdhdbD);
		}
		Point val4;
		if (cF0CXorx0CV && INBCXYGX1Rr != null)
		{
			val4 = INBCXYGX1Rr.AnchorScene;
			double x = val4.X;
			val4 = INBCXYGX1Rr.AnchorScene;
			Point point = XMpCXjQaSlJ(x, val4.Y);
			drawingContext.DrawLine(pEVC0JisduQ, point, bd7CXFlv1gG);
			drawingContext.DrawEllipse(yDBC0C1UoK1, D8OC0ZBBJmQ, bd7CXFlv1gG, 8.0, 8.0);
		}
		if (BB2C0scvxHQ != null && !cF0CXorx0CV)
		{
			Rect hitBoxScene = BB2C0scvxHQ.HitBoxScene;
			Point val5 = XMpCXjQaSlJ(hitBoxScene.Left, hitBoxScene.Top + hitBoxScene.Height);
			Point val6 = XMpCXjQaSlJ(hitBoxScene.Right, hitBoxScene.Top);
			drawingContext.DrawRectangle(yDBC0C1UoK1, D8OC0ZBBJmQ, new Rect(val5, val6));
		}
		if (!BjSCXptTEOD && (BB2C0scvxHQ != null || fd7C0nfucKB != null))
		{
			int Q0NReH6Ne8r = ((BB2C0scvxHQ == null) ? fd7C0nfucKB.BarMark : BB2C0scvxHQ.BarMark);
			if (Q0NReH6Ne8r > 0 && ghqCXq7aXvE.RebarHits != null)
			{
				foreach (CircularColumnBarHitInfo rebarHit in ghqCXq7aXvE.RebarHits)
				{
					if (rebarHit != null && rebarHit.BarMark == Q0NReH6Ne8r)
					{
						Rect boundsScene2 = rebarHit.BoundsScene;
						if (!boundsScene2.IsEmpty && boundsScene2.Width > 0.0 && boundsScene2.Height > 0.0)
						{
							Point val7 = XMpCXjQaSlJ(boundsScene2.Left, boundsScene2.Top + boundsScene2.Height);
							Point val8 = XMpCXjQaSlJ(boundsScene2.Right, boundsScene2.Top);
							drawingContext.DrawRectangle(yDBC0C1UoK1, D8OC0ZBBJmQ, new Rect(val7, val8));
						}
					}
				}
			}
			if (iFsC0fYSQJ9 && Q0NReH6Ne8r > 0 && ghqCXq7aXvE.BbsItems != null)
			{
				CircularColumnBbsItem circularColumnBbsItem = ghqCXq7aXvE.BbsItems.FirstOrDefault((CircularColumnBbsItem circularColumnBbsItem2) => circularColumnBbsItem2 != null && circularColumnBbsItem2.BarMark == Q0NReH6Ne8r);
				if (circularColumnBbsItem != null)
				{
					if (circularColumnBbsItem.HasMcdAnchor && circularColumnBbsItem.HasMcnAnchor)
					{
						val4 = circularColumnBbsItem.AnchorScene;
						double x2 = val4.X;
						val4 = circularColumnBbsItem.AnchorScene;
						Point point_ = XMpCXjQaSlJ(x2, val4.Y);
						val4 = circularColumnBbsItem.McnAnchorScene;
						double x3 = val4.X;
						val4 = circularColumnBbsItem.McnAnchorScene;
						QH3CXPaigV3(drawingContext, point_, XMpCXjQaSlJ(x3, val4.Y));
					}
					if (circularColumnBbsItem.HasScheduleAnchor && (circularColumnBbsItem.HasMcnAnchor || circularColumnBbsItem.HasMcdAnchor))
					{
						Point val9 = ((!circularColumnBbsItem.HasMcnAnchor) ? circularColumnBbsItem.AnchorScene : circularColumnBbsItem.McnAnchorScene);
						Point point_2 = XMpCXjQaSlJ(val9.X, val9.Y);
						val4 = circularColumnBbsItem.ScheduleAnchorScene;
						double x4 = val4.X;
						val4 = circularColumnBbsItem.ScheduleAnchorScene;
						QH3CXPaigV3(drawingContext, point_2, XMpCXjQaSlJ(x4, val4.Y));
					}
				}
			}
		}
		if (!BjSCXptTEOD)
		{
			return;
		}
		if (ghqCXq7aXvE.BarDotHandles != null)
		{
			foreach (CircularColumnBarDotHitInfo barDotHandle in ghqCXq7aXvE.BarDotHandles)
			{
				val4 = barDotHandle.CenterScene;
				double x5 = val4.X;
				val4 = barDotHandle.CenterScene;
				Point center = XMpCXjQaSlJ(x5, val4.Y);
				bool flag = barDotHandle == KAACXzBAECq;
				bool flag2 = barDotHandle == dUTC0VImmCv;
				if (flag)
				{
					drawingContext.DrawEllipse(yDBC0C1UoK1, goNC0RdhdbD, center, 9.0, 9.0);
				}
				else if (flag2)
				{
					drawingContext.DrawEllipse(yDBC0C1UoK1, D8OC0ZBBJmQ, center, 8.0, 8.0);
				}
			}
		}
		if (KAACXzBAECq != null)
		{
			val4 = KAACXzBAECq.CenterScene;
			double x6 = val4.X;
			val4 = KAACXzBAECq.CenterScene;
			Point point2 = XMpCXjQaSlJ(x6, val4.Y);
			Point val10;
			if (dUTC0VImmCv == null || dUTC0VImmCv.StoryIndex != KAACXzBAECq.StoryIndex)
			{
				val10 = glOC0HRBc18;
			}
			else
			{
				val4 = dUTC0VImmCv.CenterScene;
				double x7 = val4.X;
				val4 = dUTC0VImmCv.CenterScene;
				val10 = XMpCXjQaSlJ(x7, val4.Y);
			}
			Point point3 = val10;
			drawingContext.DrawLine(pEVC0JisduQ, point2, point3);
		}
	}

	private void QH3CXPaigV3(DrawingContext drawingContext_0, Point point_3, Point point_4)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		double num = point_4.X - point_3.X;
		double num2 = point_4.Y - point_3.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 10.0)
		{
			double num4 = Math.Min(65.0, Math.Max(18.0, num3 * 0.16));
			Point point = new Point(0.5 * (point_3.X + point_4.X), Math.Min(point_3.Y, point_4.Y) - num4);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(point_3, isFilled: false, isClosed: false);
				streamGeometryContext.QuadraticBezierTo(point, point_4, isStroked: true, isSmoothJoin: true);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(null, QhHC0PRREhq, streamGeometry);
			double num5 = point_4.X - point.X;
			double num6 = point_4.Y - point.Y;
			double num7 = Math.Max(0.001, Math.Sqrt(num5 * num5 + num6 * num6));
			double num8 = num5 / num7;
			double num9 = num6 / num7;
			double num10 = 0.0 - num9;
			double num11 = num8;
			double num12 = 8.0;
			double num13 = 3.2;
			StreamGeometry streamGeometry2 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				streamGeometryContext2.BeginFigure(point_4, isFilled: true, isClosed: true);
				streamGeometryContext2.LineTo(new Point(point_4.X - num8 * num12 + num10 * num13, point_4.Y - num9 * num12 + num11 * num13), isStroked: true, isSmoothJoin: true);
				streamGeometryContext2.LineTo(new Point(point_4.X - num8 * num12 - num10 * num13, point_4.Y - num9 * num12 - num11 * num13), isStroked: true, isSmoothJoin: true);
			}
			((Freezable)streamGeometry2).Freeze();
			drawingContext_0.DrawGeometry(AuWC0QsAYfQ, null, streamGeometry2);
		}
	}

	private StreamGeometry c8gCXRW6IFh(ScenePolyline scenePolyline_0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			Point val = scenePolyline_0.gl8sm2foyLO[0];
			double x = val.X;
			val = scenePolyline_0.gl8sm2foyLO[0];
			streamGeometryContext.BeginFigure(XMpCXjQaSlJ(x, val.Y), !string.IsNullOrEmpty(scenePolyline_0.Fill), scenePolyline_0.kjdsmf7ri0R);
			for (int i = 1; i < scenePolyline_0.gl8sm2foyLO.Count; i++)
			{
				val = scenePolyline_0.gl8sm2foyLO[i];
				double x2 = val.X;
				val = scenePolyline_0.gl8sm2foyLO[i];
				streamGeometryContext.LineTo(XMpCXjQaSlJ(x2, val.Y), isStroked: true, isSmoothJoin: true);
			}
		}
		((Freezable)streamGeometry).Freeze();
		return streamGeometry;
	}

	private void jdhCXJggL09(DrawingContext drawingContext_0, SceneDimension sceneDimension_0)
	{
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		if (sceneDimension_0 == null)
		{
			return;
		}
		bool flag = string.Equals(sceneDimension_0.Orientation, "V", StringComparison.OrdinalIgnoreCase);
		double num = Math.Max(1.0, ghqCXq7aXvE?.FrameScale ?? 25.0);
		double num2 = 2.0 * num * eX8CXgaAoF5;
		if (!(num2 <= 48.0))
		{
			num2 = 48.0;
		}
		double num3 = Math.Max(2.0, Math.Min(5.0, 0.85 * num * eX8CXgaAoF5));
		double YygReLseaw3 = 0.45 * num * eX8CXgaAoF5;
		double WKAReURfvGk = 2.8 * num * eX8CXgaAoF5;
		double bkHReiDUFfN = 0.75 * num * eX8CXgaAoF5;
		if (flag)
		{
			Point point_ = XMpCXjQaSlJ(sceneDimension_0.X1, sceneDimension_0.Y1);
			Point point_2 = XMpCXjQaSlJ(sceneDimension_0.X2, sceneDimension_0.Y2);
			double num4 = QiJCXagxQyL + sceneDimension_0.N0AsmoeEyRh * eX8CXgaAoF5;
			Point val = new Point(num4, point_.Y);
			Point val2 = new Point(num4, point_2.Y);
			QrpCX8Q6fDS(point_, val);
			QrpCX8Q6fDS(point_2, val2);
			drawingContext_0.DrawLine(Y33C0mrsDlA, val, val2);
			drawingContext_0.DrawLine(Y33C0mrsDlA, new Point(val.X - num3, val.Y + num3), new Point(val.X + num3, val.Y - num3));
			drawingContext_0.DrawLine(Y33C0mrsDlA, new Point(val2.X - num3, val2.Y + num3), new Point(val2.X + num3, val2.Y - num3));
			if (!string.IsNullOrEmpty(sceneDimension_0.Text) && num2 >= 2.0 && Math.Abs(val2.Y - val.Y) > 4.5)
			{
				bool flag2 = sceneDimension_0.Text.IndexOf('a') >= 0 || sceneDimension_0.Text.IndexOf('Ø') >= 0;
				FormattedText formattedText = HdFCX09VTnu(sceneDimension_0.Text, num2, flag2 ? UpZC0bX2y1S : qkoC0vh7aCy);
				Point val3 = new Point(num4 - 2.0 - formattedText.Height * 0.5, 0.5 * (val.Y + val2.Y));
				drawingContext_0.PushTransform(new RotateTransform(-90.0, val3.X, val3.Y));
				drawingContext_0.DrawText(formattedText, new Point(val3.X - formattedText.Width * 0.5, val3.Y - formattedText.Height * 0.5));
				drawingContext_0.Pop();
			}
		}
		else
		{
			Point point_3 = XMpCXjQaSlJ(sceneDimension_0.X1, sceneDimension_0.Y1);
			Point point_4 = XMpCXjQaSlJ(sceneDimension_0.X2, sceneDimension_0.Y2);
			double num5 = pxBCXKS57eF - sceneDimension_0.N0AsmoeEyRh * eX8CXgaAoF5;
			Point val4 = new Point(point_3.X, num5);
			Point val5 = new Point(point_4.X, num5);
			osXCX5DSr6o(point_3, val4);
			osXCX5DSr6o(point_4, val5);
			drawingContext_0.DrawLine(Y33C0mrsDlA, val4, val5);
			drawingContext_0.DrawLine(Y33C0mrsDlA, new Point(val4.X - num3, val4.Y + num3), new Point(val4.X + num3, val4.Y - num3));
			drawingContext_0.DrawLine(Y33C0mrsDlA, new Point(val5.X - num3, val5.Y + num3), new Point(val5.X + num3, val5.Y - num3));
			if (!string.IsNullOrEmpty(sceneDimension_0.Text) && num2 >= 2.0 && Math.Abs(val5.X - val4.X) > 4.5)
			{
				FormattedText formattedText2 = HdFCX09VTnu(sceneDimension_0.Text, num2, qkoC0vh7aCy);
				drawingContext_0.DrawText(formattedText2, new Point(0.5 * (val4.X + val5.X) - formattedText2.Width * 0.5, num5 - formattedText2.Height - 1.5));
			}
		}
		void QrpCX8Q6fDS(Point val6, Point val7)
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			double num6 = val6.X - val7.X;
			double num7 = ((num6 < 0.0) ? (-1.0) : 1.0);
			double num8 = Math.Abs(num6);
			double num9 = Math.Max(0.0, Math.Min(WKAReURfvGk, num8 - YygReLseaw3));
			drawingContext_0.DrawLine(gBcC0Nuiq3p, new Point(val7.X - num7 * bkHReiDUFfN, val7.Y), new Point(val7.X + num7 * num9, val7.Y));
		}
		void osXCX5DSr6o(Point val6, Point val7)
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			double num6 = val6.Y - val7.Y;
			double num7 = ((num6 < 0.0) ? (-1.0) : 1.0);
			double num8 = Math.Abs(num6);
			double num9 = Math.Max(0.0, Math.Min(WKAReURfvGk, num8 - YygReLseaw3));
			drawingContext_0.DrawLine(gBcC0Nuiq3p, new Point(val7.X, val7.Y - num7 * bkHReiDUFfN), new Point(val7.X, val7.Y + num7 * num9));
		}
	}

	private void q42CXDorfFI(DrawingContext drawingContext_0, SceneText sceneText_0)
	{
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (sceneText_0 == null || string.IsNullOrEmpty(sceneText_0.Text))
		{
			return;
		}
		double num = sceneText_0.Height * eX8CXgaAoF5;
		if (!(num < 1.8))
		{
			if (!(num <= 96.0))
			{
				num = 96.0;
			}
			Point val = XMpCXjQaSlJ(sceneText_0.X, sceneText_0.Y);
			Brush brush_ = NBvCXyeIFSo(sceneText_0.Layer);
			bool bool_ = string.Equals(sceneText_0.Layer, "HT_Name", StringComparison.OrdinalIgnoreCase) || string.Equals(sceneText_0.Layer, "HT_Link", StringComparison.OrdinalIgnoreCase);
			FormattedText formattedText = HdFCX09VTnu(sceneText_0.Text, num, brush_, bool_);
			double num2 = 0.0;
			if (string.Equals(sceneText_0.Align, "CENTER", StringComparison.OrdinalIgnoreCase))
			{
				num2 = (0.0 - formattedText.Width) * 0.5;
			}
			else if (string.Equals(sceneText_0.Align, "RIGHT", StringComparison.OrdinalIgnoreCase))
			{
				num2 = 0.0 - formattedText.Width;
			}
			double num3 = (0.0 - formattedText.Height) * 0.5;
			if (Math.Abs(sceneText_0.omusmaMeFcL) <= 0.1)
			{
				drawingContext_0.DrawText(formattedText, new Point(val.X + num2, val.Y + num3));
			}
			else
			{
				drawingContext_0.PushTransform(new RotateTransform(0.0 - sceneText_0.omusmaMeFcL, val.X, val.Y));
				drawingContext_0.DrawText(formattedText, new Point(val.X + num2, val.Y + num3));
				drawingContext_0.Pop();
			}
			if (sceneText_0.Underline && Math.Abs(sceneText_0.omusmaMeFcL) <= 0.1)
			{
				double num4 = val.Y + formattedText.Height * 0.5 + 1.0;
				drawingContext_0.DrawLine(Y33C0mrsDlA, new Point(val.X + num2, num4), new Point(val.X + num2 + formattedText.Width, num4));
			}
		}
	}

	private void oB0CXbMNLYB(object sender, MouseWheelEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition(this);
		Point val = z0PCXNGIbuO(position);
		double num = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
		double num2 = Math.Max(0.002, Math.Min(12.0, eX8CXgaAoF5 * num));
		eX8CXgaAoF5 = num2;
		QiJCXagxQyL = position.X - val.X * eX8CXgaAoF5;
		pxBCXKS57eF = position.Y + val.Y * eX8CXgaAoF5;
		iTCCX32MUTx();
		uwMCXZbARH8();
		e.Handled = true;
	}

	private void k1qCXvTUisI(object sender, MouseButtonEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		Focus();
		Point point_ = (glOC0HRBc18 = e.GetPosition(this));
		Point point_2 = z0PCXNGIbuO(point_);
		if (e.ChangedButton != MouseButton.Right || !BjSCXptTEOD || KAACXzBAECq == null)
		{
			if (e.ClickCount != 2 || e.ChangedButton != MouseButton.Left || BjSCXptTEOD)
			{
				if (e.ChangedButton == MouseButton.Left && BjSCXptTEOD)
				{
					CircularColumnBarDotHitInfo circularColumnBarDotHitInfo2 = nIfCXQCLytR(point_, 14.0);
					if (circularColumnBarDotHitInfo2 != null)
					{
						if (KAACXzBAECq == null)
						{
							KAACXzBAECq = circularColumnBarDotHitInfo2;
							nFgC00fkgCl?.Invoke($"Tầng {circularColumnBarDotHitInfo2.StoryIndex + 1} - Đã chọn thanh #{circularColumnBarDotHitInfo2.BarIndex}. Bấm thanh thứ 2 trên cùng MCN để nối {((!tUbCXtuoZBL) ? "Đai C" : "Đai kín")} (Right-Click/Esc để hủy).");
							uwMCXZbARH8();
						}
						else if (KAACXzBAECq.StoryIndex == circularColumnBarDotHitInfo2.StoryIndex && KAACXzBAECq.BarIndex != circularColumnBarDotHitInfo2.BarIndex)
						{
							int storyIndex = circularColumnBarDotHitInfo2.StoryIndex;
							int barIndex = KAACXzBAECq.BarIndex;
							int barIndex2 = circularColumnBarDotHitInfo2.BarIndex;
							KAACXzBAECq = null;
							uwMCXZbARH8();
							Hy5C06P4cKj?.Invoke(storyIndex, barIndex, barIndex2);
						}
						else
						{
							nFgC00fkgCl?.Invoke("Hai chấm thép phải nằm trên CÙNG 1 mặt cắt ngang (MCN) và khác vị trí!");
						}
						e.Handled = true;
						return;
					}
				}
				if (e.ChangedButton == MouseButton.Left && !BjSCXptTEOD)
				{
					CircularColumnBarTagHitInfo circularColumnBarTagHitInfo2 = cVcCX6B2h18(point_2);
					if (circularColumnBarTagHitInfo2 != null)
					{
						cF0CXorx0CV = true;
						INBCXYGX1Rr = circularColumnBarTagHitInfo2;
						lg9CXAHQylA = point_;
						bd7CXFlv1gG = point_;
						CaptureMouse();
						e.Handled = true;
						return;
					}
					if ((Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)0)
					{
						CircularColumnBlockHitInfo circularColumnBlockHitInfo = GkfCXrg2sgm(point_2);
						if (circularColumnBlockHitInfo != null)
						{
							tppCXk37cyD = true;
							AlGCXdi6e2G = circularColumnBlockHitInfo;
							lg9CXAHQylA = point_;
							bd7CXFlv1gG = point_;
							CaptureMouse();
							e.Handled = true;
							return;
						}
					}
				}
				if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Left)
				{
					qgdCX4Ym9Pn = true;
					lg9CXAHQylA = point_;
					bd7CXFlv1gG = point_;
					CaptureMouse();
					Cursor = Cursors.ScrollAll;
					e.Handled = true;
				}
			}
			else
			{
				NwaCXlnWC4l();
				e.Handled = true;
			}
		}
		else
		{
			KAACXzBAECq = null;
			nFgC00fkgCl?.Invoke("Đã hủy chọn chấm đầu. Hãy bấm chấm thép MCN thứ 1.");
			uwMCXZbARH8();
			e.Handled = true;
		}
	}

	private void s1bCXBsKOs5(object sender, MouseEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		Point point_ = (glOC0HRBc18 = e.GetPosition(this));
		if (qgdCX4Ym9Pn)
		{
			double num = point_.X - lg9CXAHQylA.X;
			double num2 = point_.Y - lg9CXAHQylA.Y;
			QiJCXagxQyL += num;
			pxBCXKS57eF += num2;
			lg9CXAHQylA = point_;
			iTCCX32MUTx();
			uwMCXZbARH8();
		}
		else if (cF0CXorx0CV || tppCXk37cyD)
		{
			bd7CXFlv1gG = point_;
			uwMCXZbARH8();
		}
		else
		{
			if (ghqCXq7aXvE == null)
			{
				return;
			}
			Point point_2 = z0PCXNGIbuO(point_);
			if (!BjSCXptTEOD)
			{
				CircularColumnBarTagHitInfo circularColumnBarTagHitInfo2 = cVcCX6B2h18(point_2);
				CircularColumnBarHitInfo circularColumnBarHitInfo = ((circularColumnBarTagHitInfo2 == null) ? aJsCXXgrebF(point_2) : null);
				if (circularColumnBarTagHitInfo2 != BB2C0scvxHQ || circularColumnBarHitInfo != fd7C0nfucKB)
				{
					BB2C0scvxHQ = circularColumnBarTagHitInfo2;
					fd7C0nfucKB = circularColumnBarHitInfo;
					if (circularColumnBarTagHitInfo2 != null)
					{
						nFgC00fkgCl?.Invoke($"Nhãn thép ({circularColumnBarTagHitInfo2.BarMark}) - Kéo chuột trái để dời vị trí nhãn");
					}
					else if (circularColumnBarHitInfo == null)
					{
						nFgC00fkgCl?.Invoke("");
					}
					else
					{
						nFgC00fkgCl?.Invoke($"SH ({circularColumnBarHitInfo.BarMark}): {circularColumnBarHitInfo.Description}");
					}
					gjSC029i8hk?.Invoke(circularColumnBarHitInfo);
					uwMCXZbARH8();
				}
				return;
			}
			CircularColumnBarDotHitInfo circularColumnBarDotHitInfo2 = nIfCXQCLytR(point_, 14.0);
			if (circularColumnBarDotHitInfo2 == dUTC0VImmCv)
			{
				if (KAACXzBAECq != null)
				{
					uwMCXZbARH8();
				}
				return;
			}
			dUTC0VImmCv = circularColumnBarDotHitInfo2;
			if (circularColumnBarDotHitInfo2 != null)
			{
				nFgC00fkgCl?.Invoke($"Tầng {circularColumnBarDotHitInfo2.StoryIndex + 1} | Thanh #{circularColumnBarDotHitInfo2.BarIndex} ({circularColumnBarDotHitInfo2.DiameterText}) - Bấm để chọn {(tUbCXtuoZBL ? "Đai kín" : "Đai C")}");
			}
			uwMCXZbARH8();
		}
	}

	private void aIdCXGxpTmP(object sender, MouseButtonEventArgs e)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		if (!cF0CXorx0CV || INBCXYGX1Rr == null)
		{
			if (tppCXk37cyD && AlGCXdi6e2G != null)
			{
				Point val = z0PCXNGIbuO(lg9CXAHQylA);
				Point val2 = z0PCXNGIbuO(e.GetPosition(this));
				double num = val2.X - val.X;
				double num2 = val2.Y - val.Y;
				string blockKey = AlGCXdi6e2G.BlockKey;
				tppCXk37cyD = false;
				AlGCXdi6e2G = null;
				ReleaseMouseCapture();
				uwMCXZbARH8();
				if (!(Math.Sqrt(num * num + num2 * num2) <= 2.0))
				{
					FQ4C0rMZRI6?.Invoke(blockKey, num, num2);
				}
			}
			else if (qgdCX4Ym9Pn)
			{
				qgdCX4Ym9Pn = false;
				ReleaseMouseCapture();
				Cursor = (BjSCXptTEOD ? Cursors.Cross : Cursors.Arrow);
			}
		}
		else
		{
			Point val3 = z0PCXNGIbuO(lg9CXAHQylA);
			Point val4 = z0PCXNGIbuO(e.GetPosition(this));
			double num3 = val4.X - val3.X;
			double num4 = val4.Y - val3.Y;
			CircularColumnBarTagHitInfo iNBCXYGX1Rr = INBCXYGX1Rr;
			cF0CXorx0CV = false;
			INBCXYGX1Rr = null;
			ReleaseMouseCapture();
			uwMCXZbARH8();
			if (Math.Sqrt(num3 * num3 + num4 * num4) > 1.0)
			{
				WbHC0XQumNh?.Invoke(iNBCXYGX1Rr.BarMark, new Point(num3, num4));
			}
		}
	}

	private void vvkCXhRGBPa(object sender, MouseEventArgs e)
	{
		if (dUTC0VImmCv != null || BB2C0scvxHQ != null || fd7C0nfucKB != null)
		{
			dUTC0VImmCv = null;
			BB2C0scvxHQ = null;
			fd7C0nfucKB = null;
			uwMCXZbARH8();
		}
	}

	private void D51CXwaLfHw(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 13 && BjSCXptTEOD)
		{
			KAACXzBAECq = null;
			nFgC00fkgCl?.Invoke("Đã hủy chọn chấm đầu.");
			uwMCXZbARH8();
			e.Handled = true;
		}
	}

	private CircularColumnBarDotHitInfo nIfCXQCLytR(Point point_3, double double_3)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (ghqCXq7aXvE?.BarDotHandles == null)
		{
			return null;
		}
		CircularColumnBarDotHitInfo result = null;
		double num = double_3 * double_3;
		foreach (CircularColumnBarDotHitInfo barDotHandle in ghqCXq7aXvE.BarDotHandles)
		{
			if (barDotHandle != null)
			{
				Point centerScene = barDotHandle.CenterScene;
				double x = centerScene.X;
				centerScene = barDotHandle.CenterScene;
				Point val = XMpCXjQaSlJ(x, centerScene.Y);
				double num2 = (val.X - point_3.X) * (val.X - point_3.X) + (val.Y - point_3.Y) * (val.Y - point_3.Y);
				if (num2 <= num)
				{
					num = num2;
					result = barDotHandle;
				}
			}
		}
		return result;
	}

	private CircularColumnBarTagHitInfo cVcCX6B2h18(Point point_3)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (ghqCXq7aXvE?.TagHandles != null)
		{
			foreach (CircularColumnBarTagHitInfo tagHandle in ghqCXq7aXvE.TagHandles)
			{
				if (tagHandle != null)
				{
					Rect hitBoxScene = tagHandle.HitBoxScene;
					if (hitBoxScene.Contains(point_3))
					{
						return tagHandle;
					}
				}
			}
			return null;
		}
		return null;
	}

	private CircularColumnBlockHitInfo GkfCXrg2sgm(Point point_3)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (ghqCXq7aXvE?.BlockHandles == null)
		{
			return null;
		}
		for (int num = ghqCXq7aXvE.BlockHandles.Count - 1; num >= 0; num--)
		{
			CircularColumnBlockHitInfo circularColumnBlockHitInfo = ghqCXq7aXvE.BlockHandles[num];
			if (circularColumnBlockHitInfo != null)
			{
				Rect boundsScene = circularColumnBlockHitInfo.BoundsScene;
				if (boundsScene.Contains(point_3))
				{
					return circularColumnBlockHitInfo;
				}
			}
		}
		return null;
	}

	private CircularColumnBarHitInfo aJsCXXgrebF(Point point_3)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (ghqCXq7aXvE?.RebarHits != null)
		{
			foreach (CircularColumnBarHitInfo rebarHit in ghqCXq7aXvE.RebarHits)
			{
				if (rebarHit != null)
				{
					Rect boundsScene = rebarHit.BoundsScene;
					if (boundsScene.Contains(point_3))
					{
						return rebarHit;
					}
				}
			}
			return null;
		}
		return null;
	}

	private FormattedText HdFCX09VTnu(string string_0, double double_3, Brush brush_11, bool bool_7 = false)
	{
		Typeface typeface = new Typeface(new FontFamily("Segoe UI, Arial"), FontStyles.Normal, (!bool_7) ? FontWeights.Normal : FontWeights.SemiBold, FontStretches.Normal);
		double pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
		return new FormattedText(string_0 ?? "", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, double_3, brush_11 ?? UpZC0bX2y1S, pixelsPerDip);
	}

	private static Pen sD5CX2QH1Dp(string string_0, string string_1, bool bool_7)
	{
		if (string.Equals(string_0, "HT_thep chu", StringComparison.OrdinalIgnoreCase))
		{
			return XYUC09sSfMN;
		}
		if (!string.Equals(string_0, "HT_thep dai", StringComparison.OrdinalIgnoreCase))
		{
			if (!string.Equals(string_0, "HT_dim", StringComparison.OrdinalIgnoreCase))
			{
				if (!string.Equals(string_0, "HT_Link", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(string_0, "HT_net khuat", StringComparison.OrdinalIgnoreCase) || string.Equals(string_1, "HIDDEN", StringComparison.OrdinalIgnoreCase))
					{
						return Tb3C0Mmsnh1;
					}
					if (string.Equals(string_0, "HT_grid", StringComparison.OrdinalIgnoreCase))
					{
						if (!bool_7)
						{
							return qIeC0TjLBvR;
						}
						return v3oC03vYcaI;
					}
					if (string.Equals(string_0, "HT_net khung", StringComparison.OrdinalIgnoreCase))
					{
						return M5aC0lyZnXD;
					}
					if (string.Equals(string_0, "HT_net manh", StringComparison.OrdinalIgnoreCase))
					{
						return gBcC0Nuiq3p;
					}
					return NvCC0eTCgU3;
				}
				return RENC0jBfJXB;
			}
			return Y33C0mrsDlA;
		}
		return AwKC0xTp9Eq;
	}

	private static Brush giMCXf20GE4(string string_0, string string_1)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			if (!string.Equals(string_1, "HT_net thay", StringComparison.OrdinalIgnoreCase))
			{
				return wELCXSZZLwE(string_0);
			}
			return ROMC0UIBJCX;
		}
		return null;
	}

	private static Brush sI4CXIQolm8(string string_0, string string_1)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			if (!string.Equals(string_0, "#1A1D24", StringComparison.OrdinalIgnoreCase))
			{
				if (string.Equals(string_0, "#242A30", StringComparison.OrdinalIgnoreCase))
				{
					return ROMC0UIBJCX;
				}
				if (!string.Equals(string_1, "HT_thep chu", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(string_1, "HT_thep dai", StringComparison.OrdinalIgnoreCase))
					{
						return kFGC0hn1svh;
					}
					return wELCXSZZLwE(string_0);
				}
				return S9VC0GjeMZy;
			}
			return qKCC0LiAgWT;
		}
		return null;
	}

	private static Brush NBvCXyeIFSo(string string_0)
	{
		if (string.Equals(string_0, "HT_Name", StringComparison.OrdinalIgnoreCase))
		{
			return cWpC0DbJPuo;
		}
		if (string.Equals(string_0, "HT_dim", StringComparison.OrdinalIgnoreCase))
		{
			return qkoC0vh7aCy;
		}
		if (!string.Equals(string_0, "HT_Link", StringComparison.OrdinalIgnoreCase))
		{
			if (!string.Equals(string_0, "HT_thep chu", StringComparison.OrdinalIgnoreCase))
			{
				if (!string.Equals(string_0, "HT_thep dai", StringComparison.OrdinalIgnoreCase))
				{
					if (!string.Equals(string_0, "HT_grid", StringComparison.OrdinalIgnoreCase))
					{
						return UpZC0bX2y1S;
					}
					return ikPC0wkVpIH;
				}
				return kFGC0hn1svh;
			}
			return S9VC0GjeMZy;
		}
		return VfdC0BpQDWM;
	}

	private static Brush wELCXSZZLwE(string string_0)
	{
		try
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(string_0));
			((Freezable)solidColorBrush).Freeze();
			return solidColorBrush;
		}
		catch
		{
			return Brushes.White;
		}
	}

	private static Pen ynfCXWJphQn(string string_0, double double_3, bool bool_7)
	{
		Pen pen = new Pen(wELCXSZZLwE(string_0), double_3)
		{
			StartLineCap = PenLineCap.Round,
			EndLineCap = PenLineCap.Round,
			LineJoin = PenLineJoin.Round
		};
		if (bool_7)
		{
			pen.DashStyle = new DashStyle(new double[2] { 6.0, 4.0 }, 0.0);
		}
		((Freezable)pen).Freeze();
		return pen;
	}

	static CircularColumnDrawingCanvas()
	{
		BgBrush = wELCXSZZLwE("#171A20");
		ROMC0UIBJCX = wELCXSZZLwE("#222730");
		qKCC0LiAgWT = wELCXSZZLwE("#171A20");
		yDBC0C1UoK1 = wELCXSZZLwE("#26FACC15");
		YJjC0iJd2kc = ynfCXWJphQn("#475569", 1.1, bool_7: false);
		NvCC0eTCgU3 = ynfCXWJphQn("#B8C4D4", 1.15, bool_7: false);
		M5aC0lyZnXD = ynfCXWJphQn("#7A869A", 1.0, bool_7: false);
		Tb3C0Mmsnh1 = ynfCXWJphQn("#64748B", 0.85, bool_7: true);
		XYUC09sSfMN = ynfCXWJphQn("#DE6B65", 1.45, bool_7: false);
		AwKC0xTp9Eq = ynfCXWJphQn("#5C9E82", 1.0, bool_7: false);
		Y33C0mrsDlA = ynfCXWJphQn("#6E9BC4", 0.85, bool_7: false);
		RENC0jBfJXB = ynfCXWJphQn("#D4B475", 0.95, bool_7: false);
		gBcC0Nuiq3p = ynfCXWJphQn("#3B4354", 0.75, bool_7: false);
		xZWC0cD8sRD = ynfCXWJphQn("#93A1B2", 1.0, bool_7: false);
		qIeC0TjLBvR = ynfCXWJphQn("#475569", 0.75, bool_7: true);
		v3oC03vYcaI = ynfCXWJphQn("#475569", 0.85, bool_7: false);
		D8OC0ZBBJmQ = ynfCXWJphQn("#FACC15", 2.0, bool_7: false);
		QhHC0PRREhq = ynfCXWJphQn("#FACC15", 1.35, bool_7: true);
		goNC0RdhdbD = ynfCXWJphQn("#38BDF8", 2.0, bool_7: false);
		pEVC0JisduQ = ynfCXWJphQn("#38BDF8", 1.5, bool_7: true);
		cWpC0DbJPuo = wELCXSZZLwE("#7FA8CE");
		UpZC0bX2y1S = wELCXSZZLwE("#DCE3EC");
		qkoC0vh7aCy = wELCXSZZLwE("#7FA8CE");
		VfdC0BpQDWM = wELCXSZZLwE("#D4B475");
		S9VC0GjeMZy = wELCXSZZLwE("#DE6B65");
		kFGC0hn1svh = wELCXSZZLwE("#5C9E82");
		ikPC0wkVpIH = wELCXSZZLwE("#8E9BAE");
		AuWC0QsAYfQ = wELCXSZZLwE("#FACC15");
	}

	internal static bool jKPeftwAsI2xFPaF1DO9()
	{
		return L7YD90wAnNnLjMRmLsu4 == null;
	}
}
