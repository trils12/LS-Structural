using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public sealed class SectionOutlinePreview : FrameworkElement
{
	public static readonly DependencyProperty YGvMDbnrByU;

	public static readonly DependencyProperty cwOMDvTQsR4;

	public static readonly DependencyProperty SQdMDB0NAss;

	internal static object grKKdBQ8visme7knxtbd;

	public PointCollection? Points
	{
		get
		{
			return (PointCollection)((DependencyObject)this).GetValue(YGvMDbnrByU);
		}
		set
		{
			((DependencyObject)this).SetValue(YGvMDbnrByU, (object)value);
		}
	}

	public double SectionH
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(cwOMDvTQsR4);
		}
		set
		{
			((DependencyObject)this).SetValue(cwOMDvTQsR4, (object)value);
		}
	}

	public double SectionB
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(SQdMDB0NAss);
		}
		set
		{
			((DependencyObject)this).SetValue(SQdMDB0NAss, (object)value);
		}
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		dc.DrawRectangle(rectangle: new Rect(0.0, 0.0, ActualWidth, ActualHeight), brush: PreviewDrawingUtils.RsxMDP6urqJ(this, "InputBgBrush", Color.FromRgb(26, 30, 39)), pen: null);
		PointCollection points = Points;
		Brush brush = PreviewDrawingUtils.RsxMDP6urqJ(this, "TextSecondaryBrush", Color.FromRgb(154, 163, 178));
		double k;
		double cJMJ4SCae7R;
		double yHhJ4Wje49k;
		if (points != null && points.Count >= 3)
		{
			double num = double.MaxValue;
			double num2 = double.MinValue;
			double num3 = double.MaxValue;
			double num4 = double.MinValue;
			foreach (Point item in points)
			{
				Point current = item;
				num = Math.Min(num, current.X);
				num2 = Math.Max(num2, current.X);
				num3 = Math.Min(num3, current.Y);
				num4 = Math.Max(num4, current.Y);
			}
			double num5 = Math.Max(num2 - num, 1.0);
			double num6 = Math.Max(num4 - num3, 1.0);
			double num7 = 34.0;
			double num8 = 24.0;
			double num9 = 10.0;
			double num10 = 12.0;
			k = Math.Min((ActualWidth - num7 - num10) / num5, (ActualHeight - num9 - num8) / num6);
			if (!(k > 0.0))
			{
				return;
			}
			cJMJ4SCae7R = num7 + (ActualWidth - num7 - num10) / 2.0 - (num + num2) / 2.0 * k;
			yHhJ4Wje49k = num9 + (ActualHeight - num9 - num8) / 2.0 + (num3 + num4) / 2.0 * k;
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(FNKMDDbN2er(points[0]), isFilled: true, isClosed: true);
				for (int i = 1; i < points.Count; i++)
				{
					streamGeometryContext.LineTo(FNKMDDbN2er(points[i]), isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry).Freeze();
			Brush brush2 = new SolidColorBrush(Color.FromArgb(112, 94, 156, 214));
			((Freezable)brush2).Freeze();
			dc.DrawGeometry(brush2, PreviewDrawingUtils.Pen(PreviewDrawingUtils.RsxMDP6urqJ(this, "AccentBrush", Color.FromRgb(94, 156, 214)), 1.2), streamGeometry);
			Pen pen = PreviewDrawingUtils.Pen(brush, 0.6, new DashStyle(new double[4] { 8.0, 3.0, 2.0, 3.0 }, 0.0));
			dc.DrawLine(pen, FNKMDDbN2er(new Point(0.0, num3 - num6 * 0.08)), FNKMDDbN2er(new Point(0.0, num4 + num6 * 0.08)));
			dc.DrawLine(pen, FNKMDDbN2er(new Point(num - num5 * 0.08, 0.0)), FNKMDDbN2er(new Point(num2 + num5 * 0.08, 0.0)));
			Pen pen2 = PreviewDrawingUtils.Pen(brush, 0.8);
			Point val = FNKMDDbN2er(new Point(num, num4));
			Point val2 = FNKMDDbN2er(new Point(num, num3));
			double num11 = val.X - 14.0;
			dc.DrawLine(pen2, new Point(num11, val.Y), new Point(num11, val2.Y));
			dc.DrawLine(pen2, new Point(num11 - 3.0, val.Y), new Point(num11 + 3.0, val.Y));
			dc.DrawLine(pen2, new Point(num11 - 3.0, val2.Y), new Point(num11 + 3.0, val2.Y));
			FormattedText formattedText = PreviewDrawingUtils.Text(this, "H " + ((SectionH <= 0.0) ? num6 : SectionH).ToString("0.#", CultureInfo.InvariantCulture), 10.0, brush);
			dc.PushTransform(new RotateTransform(-90.0, num11 - 4.0, (val.Y + val2.Y) / 2.0));
			dc.DrawText(formattedText, new Point(num11 - 4.0 - formattedText.Width / 2.0, (val.Y + val2.Y) / 2.0 - formattedText.Height));
			dc.Pop();
			Point val3 = FNKMDDbN2er(new Point(num, num3));
			Point val4 = FNKMDDbN2er(new Point(num2, num3));
			double num12 = val3.Y + 12.0;
			dc.DrawLine(pen2, new Point(val3.X, num12), new Point(val4.X, num12));
			dc.DrawLine(pen2, new Point(val3.X, num12 - 3.0), new Point(val3.X, num12 + 3.0));
			dc.DrawLine(pen2, new Point(val4.X, num12 - 3.0), new Point(val4.X, num12 + 3.0));
			FormattedText formattedText2 = PreviewDrawingUtils.Text(this, "B " + ((SectionB <= 0.0) ? num5 : SectionB).ToString("0.#", CultureInfo.InvariantCulture), 10.0, brush);
			dc.DrawText(formattedText2, new Point((val3.X + val4.X) / 2.0 - formattedText2.Width / 2.0, num12 + 1.0));
		}
		else
		{
			dc.DrawText(PreviewDrawingUtils.Text(this, "Kích thước chưa hợp lệ", 11.0, brush), new Point(8.0, 8.0));
		}
		Point FNKMDDbN2er(Point point_0)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			return new Point(cJMJ4SCae7R + point_0.X * k, yHhJ4Wje49k - point_0.Y * k);
		}
	}

	static SectionOutlinePreview()
	{
		YGvMDbnrByU = DependencyProperty.Register("Points", typeof(PointCollection), typeof(SectionOutlinePreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, FrameworkPropertyMetadataOptions.AffectsRender));
		cwOMDvTQsR4 = DependencyProperty.Register("SectionH", typeof(double), typeof(SectionOutlinePreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)0.0, FrameworkPropertyMetadataOptions.AffectsRender));
		SQdMDB0NAss = DependencyProperty.Register("SectionB", typeof(double), typeof(SectionOutlinePreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)0.0, FrameworkPropertyMetadataOptions.AffectsRender));
	}

	internal static bool fCFSiVQ8B43u4LjvwM6m()
	{
		return grKKdBQ8visme7knxtbd == null;
	}
}
