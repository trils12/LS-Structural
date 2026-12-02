using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public class Section2DCanvas : FrameworkElement
{
	private readonly VisualCollection byMCZ36CpKX;

	private readonly DrawingVisual UIKCZZYM2oo;

	private Section2DScene ic3CZPxCGHK;

	private double sucCZRBXkhU = 0.25;

	private double qZrCZJb1vYG = 100.0;

	private double YAkCZDEtZum = 100.0;

	private bool u1gCZblgK4x;

	private bool jklCZv4bgsL;

	private Point SXKCZBxIJ6o;

	private double tQ9CZGRo3UI;

	private double iwOCZhyvEix;

	private StirrupPickToolMode mexCZwXjCKJ;

	private Section2DBarPoint bJWCZQrxZio;

	private Section2DBarPoint jgMCZ6glXMU;

	private Point a2rCZrk7XPf;

	[CompilerGenerated]
	private Action<Section2DBarPoint, Section2DBarPoint, StirrupPickToolMode> MS4CZXqbTXO;

	[CompilerGenerated]
	private Action<Point> uSACZ0OcvYp;

	private static readonly Brush BgBrush;

	private static readonly Pen i8iCZ22GeNe;

	private static readonly Pen JIeCZf8Mjpm;

	private static readonly Pen DvbCZIcb963;

	private static readonly Pen nRPCZyme2Mn;

	private static readonly Pen WooCZSd7t9S;

	private static readonly Brush q7ICZWW68oy;

	private static readonly Pen IcRCZ8XlJJT;

	private static readonly Pen LfACZ5bPCor;

	private static readonly Pen OjoCZuvrQVW;

	private static readonly Pen ouqCZ1td3FC;

	private static readonly Pen qSWCZ7RZLCp;

	private static readonly Pen BVdCZOV01aF;

	private static readonly Brush XJECZqPriAC;

	private static readonly object rv7CZgGMGZ4;

	private static readonly object vVtCZadSkVc;

	private static readonly Pen dWfCZKWQNea;

	private static readonly Pen G2CCZEMyvVc;

	private static readonly Pen EIiCZ4lcyWn;

	private string oVECZoGSNs7 = "Arial";

	private Typeface VqaCZkiEO92 = new Typeface(new FontFamily("Arial"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

	private Typeface pGeCZAOd0xm = new Typeface(new FontFamily("Arial"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);

	internal static object Ths0mcwEf7r5HyZRE6Dv;

	public StirrupPickToolMode PickToolMode
	{
		get
		{
			return mexCZwXjCKJ;
		}
		set
		{
			mexCZwXjCKJ = value;
			jgMCZ6glXMU = null;
			bJWCZQrxZio = null;
			Cursor = ((mexCZwXjCKJ == StirrupPickToolMode.None) ? Cursors.Arrow : Cursors.Cross);
			Render();
		}
	}

	protected override int VisualChildrenCount => byMCZ36CpKX.Count;

	public Section2DScene Scene
	{
		get
		{
			return ic3CZPxCGHK;
		}
		set
		{
			bool num = ic3CZPxCGHK != null && u1gCZblgK4x;
			ic3CZPxCGHK = value;
			jgMCZ6glXMU = null;
			bJWCZQrxZio = null;
			if (num || !(ActualWidth > 60.0) || !(ActualHeight > 60.0))
			{
				Render();
				return;
			}
			u1gCZblgK4x = true;
			rDDCZLDrnhM();
		}
	}

	public event Action<Section2DBarPoint, Section2DBarPoint, StirrupPickToolMode> StirrupBarsPicked
	{
		[CompilerGenerated]
		add
		{
			Action<Section2DBarPoint, Section2DBarPoint, StirrupPickToolMode> action = MS4CZXqbTXO;
			Action<Section2DBarPoint, Section2DBarPoint, StirrupPickToolMode> action2;
			do
			{
				action2 = action;
				Action<Section2DBarPoint, Section2DBarPoint, StirrupPickToolMode> value2 = (Action<Section2DBarPoint, Section2DBarPoint, StirrupPickToolMode>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref MS4CZXqbTXO, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Section2DBarPoint, Section2DBarPoint, StirrupPickToolMode> action = MS4CZXqbTXO;
			Action<Section2DBarPoint, Section2DBarPoint, StirrupPickToolMode> action2;
			do
			{
				action2 = action;
				Action<Section2DBarPoint, Section2DBarPoint, StirrupPickToolMode> value2 = (Action<Section2DBarPoint, Section2DBarPoint, StirrupPickToolMode>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref MS4CZXqbTXO, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Point> RightClickRemoveStirrupAtWorld
	{
		[CompilerGenerated]
		add
		{
			Action<Point> action = uSACZ0OcvYp;
			Action<Point> action2;
			do
			{
				action2 = action;
				Action<Point> value2 = (Action<Point>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref uSACZ0OcvYp, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Point> action = uSACZ0OcvYp;
			Action<Point> action2;
			do
			{
				action2 = action;
				Action<Point> value2 = (Action<Point>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref uSACZ0OcvYp, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private Typeface q1WC3d601Hk(bool bool_2)
	{
		string text = ((!string.IsNullOrWhiteSpace(ic3CZPxCGHK?.FontFamilyName)) ? ic3CZPxCGHK.FontFamilyName : "Arial");
		if (!string.Equals(oVECZoGSNs7, text, StringComparison.OrdinalIgnoreCase))
		{
			oVECZoGSNs7 = text;
			FontFamily fontFamily = new FontFamily(text);
			VqaCZkiEO92 = new Typeface(fontFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
			pGeCZAOd0xm = new Typeface(fontFamily, FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		}
		if (!bool_2)
		{
			return VqaCZkiEO92;
		}
		return pGeCZAOd0xm;
	}

	private double YM4C3pZTUxI(double double_5)
	{
		double num;
		if (double_5 <= 1.0)
		{
			num = ((ic3CZPxCGHK == null || ic3CZPxCGHK.TextHeightModelMm <= 1.0) ? 40.0 : ic3CZPxCGHK.TextHeightModelMm);
		}
		else
		{
			num = double_5;
		}
		return Math.Max(8.2, Math.Min(22.0, num * sucCZRBXkhU));
	}

	private static T jfEC3tyGI7G<T>(T gparam_0) where T : Freezable
	{
		if (((Freezable)gparam_0).CanFreeze)
		{
			((Freezable)gparam_0).Freeze();
		}
		return gparam_0;
	}

	private static Pen ojaCZnoNHyk(Color color_0, double double_5)
	{
		return jfEC3tyGI7G(new Pen(jfEC3tyGI7G(new SolidColorBrush(color_0)), double_5)
		{
			StartLineCap = PenLineCap.Round,
			EndLineCap = PenLineCap.Round,
			LineJoin = PenLineJoin.Round
		});
	}

	private static Pen eDGCZshxJWb(Color color_0, double double_5, IEnumerable<double> ienumerable_0)
	{
		return jfEC3tyGI7G(new Pen(jfEC3tyGI7G(new SolidColorBrush(color_0)), double_5)
		{
			DashStyle = new DashStyle(ienumerable_0, 0.0),
			StartLineCap = PenLineCap.Flat,
			EndLineCap = PenLineCap.Flat
		});
	}

	public Section2DCanvas()
	{
		byMCZ36CpKX = new VisualCollection(this);
		UIKCZZYM2oo = new DrawingVisual();
		byMCZ36CpKX.Add(UIKCZZYM2oo);
		ClipToBounds = true;
		Focusable = true;
		SizeChanged += AbmCZiJaiIn;
		MouseWheel += nFxCZeW2gbU;
		MouseDown += qQhCZMG6WuL;
		MouseMove += oVQCZ9pvQmm;
		MouseUp += g37CZxIl05u;
	}

	protected override Visual GetVisualChild(int index)
	{
		return byMCZ36CpKX[index];
	}

	private Point P6iCZHXLxZt(double double_5, double double_6)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(qZrCZJb1vYG + double_5 * sucCZRBXkhU, YAkCZDEtZum - double_6 * sucCZRBXkhU);
	}

	private (double, double) KKlCZUQMoqm(Point point_2)
	{
		double num = Math.Max(1E-06, sucCZRBXkhU);
		return ((point_2.X - qZrCZJb1vYG) / num, (YAkCZDEtZum - point_2.Y) / num);
	}

	public void rDDCZLDrnhM()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = ActualWidth;
		double actualHeight = ActualHeight;
		if (actualWidth >= 40.0 && actualHeight >= 40.0)
		{
			if (ic3CZPxCGHK != null)
			{
				Rect val = RaCCZCbFuTR(ic3CZPxCGHK);
				double num = Math.Max(250.0, val.Width);
				double num2 = Math.Max(250.0, val.Height);
				double val2 = (actualWidth - 68.0) / num;
				double val3 = (actualHeight - 68.0) / num2;
				sucCZRBXkhU = Math.Max(0.03, Math.Min(3.2, Math.Min(val2, val3)));
				double num3 = val.Left + val.Width * 0.5;
				double num4 = val.Top + val.Height * 0.5;
				qZrCZJb1vYG = actualWidth * 0.5 - num3 * sucCZRBXkhU;
				YAkCZDEtZum = actualHeight * 0.5 + num4 * sucCZRBXkhU;
				Render();
			}
			else
			{
				Render();
			}
		}
	}

	private static Rect RaCCZCbFuTR(Section2DScene section2DScene_1)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		double eMLRUU2jfnh = double.MaxValue;
		double JiTRULR7lNM = double.MaxValue;
		double AcZRUC8kGy5 = double.MinValue;
		double HtdRUib15sx = double.MinValue;
		Action<double, double> action = (double num2, double y) =>
		{
			if (!(num2 >= eMLRUU2jfnh))
			{
				eMLRUU2jfnh = num2;
			}
			if (!(y >= JiTRULR7lNM))
			{
				JiTRULR7lNM = y;
			}
			if (!(num2 <= AcZRUC8kGy5))
			{
				AcZRUC8kGy5 = num2;
			}
			if (y > HtdRUib15sx)
			{
				HtdRUib15sx = y;
			}
		};
		Point val;
		foreach (Section2DLineSegment line in section2DScene_1.Lines)
		{
			val = line.A;
			double x = val.X;
			val = line.A;
			action(x, val.Y);
			val = line.B;
			double x2 = val.X;
			val = line.B;
			action(x2, val.Y);
		}
		foreach (Section2DPolyline poly in section2DScene_1.Polys)
		{
			if (poly.Points == null)
			{
				continue;
			}
			foreach (Point point in poly.Points)
			{
				Point current3 = point;
				action(current3.X, current3.Y);
			}
		}
		foreach (Section2DCircle circle in section2DScene_1.Circles)
		{
			val = circle.Center;
			double arg = val.X - circle.Radius;
			val = circle.Center;
			action(arg, val.Y - circle.Radius);
			val = circle.Center;
			double arg2 = val.X + circle.Radius;
			val = circle.Center;
			action(arg2, val.Y + circle.Radius);
		}
		foreach (Section2DDimension dim in section2DScene_1.Dims)
		{
			val = dim.P1;
			double x3 = val.X;
			val = dim.P1;
			action(x3, val.Y);
			val = dim.P2;
			double x4 = val.X;
			val = dim.P2;
			action(x4, val.Y);
			val = dim.LinePos;
			double x5 = val.X;
			val = dim.LinePos;
			action(x5, val.Y);
		}
		foreach (Section2DText text in section2DScene_1.Texts)
		{
			double num = Math.Max(60.0, (double)(text.Text?.Length ?? 4) * text.Height * 0.55);
			if (text.Align != TextAlign.Center)
			{
				val = text.Pos;
				double x6 = val.X;
				val = text.Pos;
				action(x6, val.Y - text.Height);
				val = text.Pos;
				double arg3 = val.X + num;
				val = text.Pos;
				action(arg3, val.Y + text.Height);
			}
			else
			{
				val = text.Pos;
				double arg4 = val.X - num * 0.5;
				val = text.Pos;
				action(arg4, val.Y - text.Height);
				val = text.Pos;
				double arg5 = val.X + num * 0.5;
				val = text.Pos;
				action(arg5, val.Y + text.Height);
			}
		}
		if (!(eMLRUU2jfnh <= AcZRUC8kGy5) || !(JiTRULR7lNM <= HtdRUib15sx))
		{
			return new Rect(-400.0, -400.0, 800.0, 800.0);
		}
		return new Rect(eMLRUU2jfnh - 55.0, JiTRULR7lNM - 65.0, AcZRUC8kGy5 - eMLRUU2jfnh + 110.0, HtdRUib15sx - JiTRULR7lNM + 130.0);
	}

	private void AbmCZiJaiIn(object sender, SizeChangedEventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!u1gCZblgK4x)
		{
			Size newSize = e.NewSize;
			if (newSize.Width > 60.0)
			{
				newSize = e.NewSize;
				if (newSize.Height > 60.0 && ic3CZPxCGHK != null)
				{
					u1gCZblgK4x = true;
					rDDCZLDrnhM();
					return;
				}
			}
		}
		Render();
	}

	private void nFxCZeW2gbU(object sender, MouseWheelEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition(this);
		(double, double) tuple = KKlCZUQMoqm(position);
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		double num = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
		sucCZRBXkhU = Math.Max(0.02, Math.Min(5.0, sucCZRBXkhU * num));
		qZrCZJb1vYG = position.X - item * sucCZRBXkhU;
		YAkCZDEtZum = position.Y + item2 * sucCZRBXkhU;
		Render();
		e.Handled = true;
	}

	private Section2DBarPoint u0dCZlTPPJe(double double_5, double double_6)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (ic3CZPxCGHK?.BarNodes == null || ic3CZPxCGHK.BarNodes.Count == 0)
		{
			return null;
		}
		double num = Math.Max(22.0, 14.0 / Math.Max(0.05, sucCZRBXkhU));
		Section2DBarPoint result = null;
		double num2 = num;
		foreach (Section2DBarPoint barNode in ic3CZPxCGHK.BarNodes)
		{
			Point center = barNode.Center;
			double num3 = center.X - double_5;
			center = barNode.Center;
			double num4 = center.Y - double_6;
			double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
			if (num5 <= num2)
			{
				num2 = num5;
				result = barNode;
			}
		}
		return result;
	}

	private void qQhCZMG6WuL(object sender, MouseButtonEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition(this);
		var (double_, double_2) = KKlCZUQMoqm(position);
		if (e.ChangedButton == MouseButton.Left)
		{
			Section2DBarPoint section2DBarPoint = u0dCZlTPPJe(double_, double_2);
			StirrupPickToolMode stirrupPickToolMode = ((mexCZwXjCKJ != StirrupPickToolMode.None) ? mexCZwXjCKJ : ((section2DBarPoint != null) ? StirrupPickToolMode.AddBoxTie : StirrupPickToolMode.None));
			if (stirrupPickToolMode != StirrupPickToolMode.None && section2DBarPoint != null)
			{
				if (jgMCZ6glXMU != null)
				{
					Section2DBarPoint arg = jgMCZ6glXMU;
					Section2DBarPoint arg2 = section2DBarPoint;
					jgMCZ6glXMU = null;
					MS4CZXqbTXO?.Invoke(arg, arg2, stirrupPickToolMode);
					Render();
				}
				else
				{
					jgMCZ6glXMU = section2DBarPoint;
					a2rCZrk7XPf = section2DBarPoint.Center;
					Render();
				}
				e.Handled = true;
				return;
			}
		}
		if (e.ClickCount != 2 || e.ChangedButton != MouseButton.Left)
		{
			if (e.ChangedButton == MouseButton.Left || e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right)
			{
				jklCZv4bgsL = true;
				SXKCZBxIJ6o = position;
				tQ9CZGRo3UI = qZrCZJb1vYG;
				iwOCZhyvEix = YAkCZDEtZum;
				CaptureMouse();
				Cursor = Cursors.ScrollAll;
				e.Handled = true;
			}
		}
		else
		{
			rDDCZLDrnhM();
			e.Handled = true;
		}
	}

	private void oVQCZ9pvQmm(object sender, MouseEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition(this);
		(double, double) tuple = KKlCZUQMoqm(position);
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		a2rCZrk7XPf = new Point(item, item2);
		if (!jklCZv4bgsL)
		{
			Section2DBarPoint section2DBarPoint = u0dCZlTPPJe(item, item2);
			if (section2DBarPoint != bJWCZQrxZio || jgMCZ6glXMU != null)
			{
				bJWCZQrxZio = section2DBarPoint;
				Cursor = ((bJWCZQrxZio == null && mexCZwXjCKJ == StirrupPickToolMode.None) ? Cursors.Arrow : Cursors.Hand);
				Render();
			}
		}
		else
		{
			qZrCZJb1vYG = tQ9CZGRo3UI + (position.X - SXKCZBxIJ6o.X);
			YAkCZDEtZum = iwOCZhyvEix + (position.Y - SXKCZBxIJ6o.Y);
			Render();
		}
	}

	private void g37CZxIl05u(object sender, MouseButtonEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition(this);
		double num = Math.Sqrt(Math.Pow(position.X - SXKCZBxIJ6o.X, 2.0) + Math.Pow(position.Y - SXKCZBxIJ6o.Y, 2.0));
		if (!jklCZv4bgsL)
		{
			return;
		}
		jklCZv4bgsL = false;
		ReleaseMouseCapture();
		Cursor = ((mexCZwXjCKJ == StirrupPickToolMode.None) ? Cursors.Arrow : Cursors.Cross);
		if (e.ChangedButton == MouseButton.Right && num < 6.0)
		{
			if (jgMCZ6glXMU == null)
			{
				var (num2, num3) = KKlCZUQMoqm(position);
				uSACZ0OcvYp?.Invoke(new Point(num2, num3));
			}
			else
			{
				jgMCZ6glXMU = null;
				Render();
			}
		}
	}

	public void Render()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = ActualWidth;
		double actualHeight = ActualHeight;
		using DrawingContext drawingContext = UIKCZZYM2oo.RenderOpen();
		if (!(actualWidth >= 10.0) || !(actualHeight >= 10.0))
		{
			return;
		}
		drawingContext.DrawRectangle(BgBrush, null, new Rect(0.0, 0.0, actualWidth, actualHeight));
		UmFCZmJrO8V(drawingContext, actualWidth, actualHeight);
		if (ic3CZPxCGHK == null)
		{
			return;
		}
		Point val;
		foreach (Section2DLineSegment line in ic3CZPxCGHK.Lines)
		{
			val = line.A;
			double x = val.X;
			val = line.A;
			Point point = P6iCZHXLxZt(x, val.Y);
			val = line.B;
			double x2 = val.X;
			val = line.B;
			Point point2 = P6iCZHXLxZt(x2, val.Y);
			drawingContext.DrawLine(gx6CZj2p4cQ(line.Layer, line.Dashed), point, point2);
		}
		foreach (Section2DPolyline poly in ic3CZPxCGHK.Polys)
		{
			if (poly.Points != null && poly.Points.Count >= 2)
			{
				Pen pen = gx6CZj2p4cQ(poly.Layer, bool_2: false);
				for (int i = 0; i < poly.Points.Count - 1; i++)
				{
					val = poly.Points[i];
					double x3 = val.X;
					val = poly.Points[i];
					Point point3 = P6iCZHXLxZt(x3, val.Y);
					val = poly.Points[i + 1];
					double x4 = val.X;
					val = poly.Points[i + 1];
					Point point4 = P6iCZHXLxZt(x4, val.Y);
					drawingContext.DrawLine(pen, point3, point4);
				}
			}
		}
		foreach (Section2DCircle circle in ic3CZPxCGHK.Circles)
		{
			val = circle.Center;
			double x5 = val.X;
			val = circle.Center;
			Point center = P6iCZHXLxZt(x5, val.Y);
			double num = Math.Max(2.2, circle.Radius * sucCZRBXkhU);
			if (!circle.Filled)
			{
				if (string.Equals(circle.Layer, "THEP_TRUC", StringComparison.OrdinalIgnoreCase))
				{
					drawingContext.DrawEllipse(BgBrush, BVdCZOV01aF, center, num, num);
				}
				else
				{
					drawingContext.DrawEllipse(BgBrush, OjoCZuvrQVW, center, num, num);
				}
			}
			else
			{
				drawingContext.DrawEllipse(q7ICZWW68oy, null, center, num, num);
			}
		}
		foreach (Section2DDimension dim in ic3CZPxCGHK.Dims)
		{
			OdlCZcIZox3(drawingContext, dim);
		}
		double pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
		foreach (Section2DText text in ic3CZPxCGHK.Texts)
		{
			fAtCZTGRfEt(drawingContext, text, pixelsPerDip);
		}
		if (bJWCZQrxZio != null)
		{
			val = bJWCZQrxZio.Center;
			double x6 = val.X;
			val = bJWCZQrxZio.Center;
			Point center2 = P6iCZHXLxZt(x6, val.Y);
			double num2 = Math.Max(7.0, bJWCZQrxZio.Radius * sucCZRBXkhU + 4.5);
			drawingContext.DrawEllipse(null, dWfCZKWQNea, center2, num2, num2);
		}
		if (jgMCZ6glXMU != null)
		{
			val = jgMCZ6glXMU.Center;
			double x7 = val.X;
			val = jgMCZ6glXMU.Center;
			Point val2 = P6iCZHXLxZt(x7, val.Y);
			double num3 = Math.Max(8.0, jgMCZ6glXMU.Radius * sucCZRBXkhU + 5.5);
			drawingContext.DrawEllipse(null, G2CCZEMyvVc, val2, num3, num3);
			Point val3 = ((bJWCZQrxZio == null) ? a2rCZrk7XPf : bJWCZQrxZio.Center);
			Point point5 = P6iCZHXLxZt(val3.X, val3.Y);
			if (mexCZwXjCKJ != StirrupPickToolMode.AddCTie)
			{
				double num4 = Math.Min(val2.X, point5.X) - 5.0;
				double num5 = Math.Max(val2.X, point5.X) + 5.0;
				double num6 = Math.Min(val2.Y, point5.Y) - 18.0;
				double num7 = Math.Max(val2.Y, point5.Y) + 18.0;
				drawingContext.DrawRectangle(null, EIiCZ4lcyWn, new Rect(new Point(num4, num6), new Point(num5, num7)));
			}
			else
			{
				drawingContext.DrawLine(EIiCZ4lcyWn, val2, point5);
			}
		}
	}

	private void UmFCZmJrO8V(DrawingContext drawingContext_0, double double_5, double double_6)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		double num = 48.0;
		for (double num2 = (qZrCZJb1vYG % num + num) % num; num2 < double_5; num2 += num)
		{
			drawingContext_0.DrawLine(i8iCZ22GeNe, new Point(num2, 0.0), new Point(num2, double_6));
		}
		for (double num3 = (YAkCZDEtZum % num + num) % num; num3 < double_6; num3 += num)
		{
			drawingContext_0.DrawLine(i8iCZ22GeNe, new Point(0.0, num3), new Point(double_5, num3));
		}
	}

	private static Pen gx6CZj2p4cQ(string string_1, bool bool_2)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			if (!bool_2)
			{
				return JIeCZf8Mjpm;
			}
			return nRPCZyme2Mn;
		}
		string text = string_1.ToUpperInvariant();
		if (text.Contains("THEP_CHINH"))
		{
			return WooCZSd7t9S;
		}
		if (!text.Contains("THEP_DAI"))
		{
			if (!text.Contains("TRUC"))
			{
				if (!text.Contains("DIM"))
				{
					if (text.Contains("MANH") || text.Contains("BE_TONG_PHU"))
					{
						if (!bool_2)
						{
							return DvbCZIcb963;
						}
						return nRPCZyme2Mn;
					}
					if (!bool_2)
					{
						return JIeCZf8Mjpm;
					}
					return nRPCZyme2Mn;
				}
				return OjoCZuvrQVW;
			}
			return qSWCZ7RZLCp;
		}
		if (!bool_2)
		{
			return IcRCZ8XlJJT;
		}
		return LfACZ5bPCor;
	}

	public static void kxiCZN7n3Gm(Section2DScene section2DScene_1, string string_1, int int_0 = 1150, int int_1 = 780)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (section2DScene_1 != null && !string.IsNullOrWhiteSpace(string_1))
		{
			Section2DCanvas section2DCanvas2 = new Section2DCanvas
			{
				Width = int_0,
				Height = int_1
			};
			section2DCanvas2.Measure(new Size((double)int_0, (double)int_1));
			section2DCanvas2.Arrange(new Rect(0.0, 0.0, (double)int_0, (double)int_1));
			section2DCanvas2.UpdateLayout();
			section2DCanvas2.Scene = section2DScene_1;
			section2DCanvas2.rDDCZLDrnhM();
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(int_0, int_1, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(section2DCanvas2.UIKCZZYM2oo);
			string directoryName = Path.GetDirectoryName(string_1);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
			pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
			using FileStream stream = new FileStream(string_1, FileMode.Create, FileAccess.Write);
			pngBitmapEncoder.Save(stream);
		}
	}

	private void OdlCZcIZox3(DrawingContext drawingContext_0, Section2DDimension section2DDimension_0)
	{
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0741: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0836: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		double pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
		double num = Math.Max(3.5, Math.Min(6.5, 22.0 * sucCZRBXkhU));
		double num2 = Math.Max(3.5, Math.Min(7.0, 18.0 * sucCZRBXkhU));
		double num3 = Math.Max(4.0, Math.Min(7.5, 20.0 * sucCZRBXkhU));
		double num4 = Math.Max(3.5, Math.Min(6.5, 18.0 * sucCZRBXkhU));
		double double_ = ((ic3CZPxCGHK == null || ic3CZPxCGHK.TextHeightModelMm <= 1.0) ? 40.0 : ic3CZPxCGHK.TextHeightModelMm);
		double emSize = YM4C3pZTUxI(double_);
		Typeface typeface = q1WC3d601Hk(bool_2: false);
		Point val;
		if (section2DDimension_0.Vertical)
		{
			val = section2DDimension_0.LinePos;
			double x = val.X;
			val = section2DDimension_0.P1;
			double x2 = val.X;
			val = section2DDimension_0.P1;
			Point val2 = P6iCZHXLxZt(x2, val.Y);
			val = section2DDimension_0.P2;
			double x3 = val.X;
			val = section2DDimension_0.P2;
			Point val3 = P6iCZHXLxZt(x3, val.Y);
			val = section2DDimension_0.P1;
			Point val4 = P6iCZHXLxZt(x, val.Y);
			val = section2DDimension_0.P2;
			Point val5 = P6iCZHXLxZt(x, val.Y);
			double num5 = Math.Sign(val4.X - val2.X);
			if (num5 == 0.0)
			{
				num5 = -1.0;
			}
			double num6 = Math.Sign(val5.X - val3.X);
			if (num6 == 0.0)
			{
				num6 = -1.0;
			}
			Point point = (Point)((Math.Abs(val4.X - val2.X) <= num2 * 1.5) ? val2 : new Point(val2.X + num5 * num2, val2.Y));
			Point point2 = new Point(val4.X + num5 * num3, val4.Y);
			Point point3 = (Point)((Math.Abs(val5.X - val3.X) <= num2 * 1.5) ? val3 : new Point(val3.X + num6 * num2, val3.Y));
			Point point4 = new Point(val5.X + num6 * num3, val5.Y);
			double num7 = Math.Min(val4.Y, val5.Y) - num4;
			double num8 = Math.Max(val4.Y, val5.Y) + num4;
			drawingContext_0.DrawLine(OjoCZuvrQVW, point, point2);
			drawingContext_0.DrawLine(OjoCZuvrQVW, point3, point4);
			drawingContext_0.DrawLine(OjoCZuvrQVW, new Point(val4.X, num7), new Point(val5.X, num8));
			drawingContext_0.DrawLine(ouqCZ1td3FC, new Point(val4.X - num, val4.Y + num), new Point(val4.X + num, val4.Y - num));
			drawingContext_0.DrawLine(ouqCZ1td3FC, new Point(val5.X - num, val5.Y + num), new Point(val5.X + num, val5.Y - num));
			string textToFormat;
			if (string.IsNullOrWhiteSpace(section2DDimension_0.TextOverride))
			{
				val = section2DDimension_0.P2;
				double y = val.Y;
				val = section2DDimension_0.P1;
				textToFormat = Math.Round(Math.Abs(y - val.Y)).ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				textToFormat = section2DDimension_0.TextOverride;
			}
			FormattedText formattedText = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, emSize, XJECZqPriAC, pixelsPerDip);
			Point val6 = new Point(val4.X - formattedText.Height * 0.5 - 4.0, 0.5 * (val4.Y + val5.Y));
			drawingContext_0.PushTransform(new RotateTransform(-90.0, val6.X, val6.Y));
			drawingContext_0.DrawText(formattedText, new Point(val6.X - formattedText.Width * 0.5, val6.Y - formattedText.Height * 0.5));
			drawingContext_0.Pop();
		}
		else
		{
			val = section2DDimension_0.LinePos;
			double y2 = val.Y;
			val = section2DDimension_0.P1;
			double x4 = val.X;
			val = section2DDimension_0.P1;
			Point val7 = P6iCZHXLxZt(x4, val.Y);
			val = section2DDimension_0.P2;
			double x5 = val.X;
			val = section2DDimension_0.P2;
			Point val8 = P6iCZHXLxZt(x5, val.Y);
			val = section2DDimension_0.P1;
			Point val9 = P6iCZHXLxZt(val.X, y2);
			val = section2DDimension_0.P2;
			Point val10 = P6iCZHXLxZt(val.X, y2);
			double num9 = Math.Sign(val9.Y - val7.Y);
			if (num9 == 0.0)
			{
				num9 = 1.0;
			}
			double num10 = Math.Sign(val10.Y - val8.Y);
			if (num10 == 0.0)
			{
				num10 = 1.0;
			}
			Point point5 = (Point)((Math.Abs(val9.Y - val7.Y) <= num2 * 1.5) ? val7 : new Point(val7.X, val7.Y + num9 * num2));
			Point point6 = new Point(val9.X, val9.Y + num9 * num3);
			Point point7 = (Point)((Math.Abs(val10.Y - val8.Y) <= num2 * 1.5) ? val8 : new Point(val8.X, val8.Y + num10 * num2));
			Point point8 = new Point(val10.X, val10.Y + num10 * num3);
			double num11 = Math.Min(val9.X, val10.X) - num4;
			double num12 = Math.Max(val9.X, val10.X) + num4;
			drawingContext_0.DrawLine(OjoCZuvrQVW, point5, point6);
			drawingContext_0.DrawLine(OjoCZuvrQVW, point7, point8);
			drawingContext_0.DrawLine(OjoCZuvrQVW, new Point(num11, val9.Y), new Point(num12, val10.Y));
			drawingContext_0.DrawLine(ouqCZ1td3FC, new Point(val9.X - num, val9.Y + num), new Point(val9.X + num, val9.Y - num));
			drawingContext_0.DrawLine(ouqCZ1td3FC, new Point(val10.X - num, val10.Y + num), new Point(val10.X + num, val10.Y - num));
			string textToFormat2;
			if (!string.IsNullOrWhiteSpace(section2DDimension_0.TextOverride))
			{
				textToFormat2 = section2DDimension_0.TextOverride;
			}
			else
			{
				val = section2DDimension_0.P2;
				double x6 = val.X;
				val = section2DDimension_0.P1;
				textToFormat2 = Math.Round(Math.Abs(x6 - val.X)).ToString(CultureInfo.InvariantCulture);
			}
			FormattedText formattedText2 = new FormattedText(textToFormat2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, emSize, XJECZqPriAC, pixelsPerDip);
			drawingContext_0.DrawText(formattedText2, new Point(0.5 * (val9.X + val10.X) - formattedText2.Width * 0.5, val9.Y - formattedText2.Height - 3.5));
		}
	}

	private void fAtCZTGRfEt(DrawingContext drawingContext_0, Section2DText section2DText_0, double double_5)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrWhiteSpace(section2DText_0.Text))
		{
			Point pos = section2DText_0.Pos;
			double x = pos.X;
			pos = section2DText_0.Pos;
			Point val = P6iCZHXLxZt(x, pos.Y);
			double emSize = YM4C3pZTUxI(section2DText_0.Height);
			bool flag = string.Equals(section2DText_0.Layer, "THEP_NAME", StringComparison.OrdinalIgnoreCase);
			bool flag2 = string.Equals(section2DText_0.Layer, "THEP_TRUC", StringComparison.OrdinalIgnoreCase);
			Brush foreground;
			if (flag)
			{
				foreground = (Brush)rv7CZgGMGZ4;
			}
			else
			{
				foreground = (Brush)(flag2 ? vVtCZadSkVc : XJECZqPriAC);
			}
			Typeface typeface = q1WC3d601Hk(section2DText_0.Bold | flag);
			FormattedText formattedText = new FormattedText(section2DText_0.Text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, emSize, foreground, double_5);
			double num = val.X;
			if (section2DText_0.Align == TextAlign.Center)
			{
				num = val.X - formattedText.Width * 0.5;
			}
			else if (section2DText_0.Align == TextAlign.Right)
			{
				num = val.X - formattedText.Width;
			}
			double num2 = val.Y - formattedText.Height * 0.5;
			if (Math.Abs(section2DText_0.AngleDeg) <= 0.5)
			{
				drawingContext_0.DrawText(formattedText, new Point(num, num2));
				return;
			}
			drawingContext_0.PushTransform(new RotateTransform(0.0 - section2DText_0.AngleDeg, val.X, val.Y));
			drawingContext_0.DrawText(formattedText, new Point(num, num2));
			drawingContext_0.Pop();
		}
	}

	static Section2DCanvas()
	{
		BgBrush = jfEC3tyGI7G(new SolidColorBrush(Color.FromRgb(20, 21, 27)));
		i8iCZ22GeNe = ojaCZnoNHyk(Color.FromArgb(22, 148, 163, 184), 0.75);
		JIeCZf8Mjpm = ojaCZnoNHyk(Color.FromRgb(226, 232, 240), 1.65);
		DvbCZIcb963 = ojaCZnoNHyk(Color.FromRgb(148, 163, 184), 1.0);
		nRPCZyme2Mn = eDGCZshxJWb(Color.FromRgb(148, 163, 184), 1.0, new double[2] { 4.0, 3.0 });
		WooCZSd7t9S = ojaCZnoNHyk(Color.FromRgb(byte.MaxValue, 59, 48), 1.8);
		q7ICZWW68oy = jfEC3tyGI7G(new SolidColorBrush(Color.FromRgb(byte.MaxValue, 59, 48)));
		IcRCZ8XlJJT = ojaCZnoNHyk(Color.FromRgb(251, 191, 36), 1.45);
		LfACZ5bPCor = eDGCZshxJWb(Color.FromRgb(251, 191, 36), 1.25, new double[2] { 4.0, 3.0 });
		OjoCZuvrQVW = ojaCZnoNHyk(Color.FromRgb(203, 213, 225), 0.95);
		ouqCZ1td3FC = ojaCZnoNHyk(Color.FromRgb(226, 232, 240), 1.65);
		qSWCZ7RZLCp = eDGCZshxJWb(Color.FromRgb(100, 116, 139), 1.0, new double[4] { 8.0, 3.0, 2.0, 3.0 });
		BVdCZOV01aF = ojaCZnoNHyk(Color.FromRgb(250, 204, 21), 1.35);
		XJECZqPriAC = jfEC3tyGI7G(new SolidColorBrush(Color.FromRgb(226, 232, 240)));
		rv7CZgGMGZ4 = jfEC3tyGI7G(new SolidColorBrush(Color.FromRgb(74, 222, 128)));
		vVtCZadSkVc = jfEC3tyGI7G(new SolidColorBrush(Color.FromRgb(250, 204, 21)));
		dWfCZKWQNea = ojaCZnoNHyk(Color.FromRgb(56, 189, 248), 2.2);
		G2CCZEMyvVc = ojaCZnoNHyk(Color.FromRgb(74, 222, 128), 2.5);
		EIiCZ4lcyWn = eDGCZshxJWb(Color.FromRgb(250, 204, 21), 1.8, new double[2] { 4.0, 2.0 });
	}

	internal static bool PBcstvwEIWpX75bJZeM3()
	{
		return Ths0mcwEf7r5HyZRE6Dv == null;
	}
}
