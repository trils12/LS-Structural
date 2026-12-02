using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public sealed class LeanToSectionPreview : FrameworkElement
{
	public static readonly DependencyProperty cwqMJvOHZ9g;

	public static readonly DependencyProperty nNgMJBxqUHl;

	private double UZfMJGE2ngJ = 1.0;

	private double iq4MJhKnQ3n;

	private double BJ3MJwKGKK6;

	internal static object hxJbYYQ8UxuXVXFHoPK9;

	public LeanToPreviewData? Preview
	{
		get
		{
			return (LeanToPreviewData)((DependencyObject)this).GetValue(cwqMJvOHZ9g);
		}
		set
		{
			((DependencyObject)this).SetValue(cwqMJvOHZ9g, (object)value);
		}
	}

	public int SelectedRow
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(nNgMJBxqUHl);
		}
		set
		{
			((DependencyObject)this).SetValue(nNgMJBxqUHl, (object)value);
		}
	}

	public LeanToSectionPreview()
	{
		Cursor = Cursors.Hand;
		ToolTip = "Mặt cắt ngang (nhà bên trái, phía ngoài bên phải). Click gần 1 xà gồ để chọn hàng.";
	}

	private Point S(double h, double z)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(iq4MJhKnQ3n + h * UZfMJGE2ngJ, BJ3MJwKGKK6 - z * UZfMJGE2ngJ);
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_105e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_070a: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_0925: Unknown result type (might be due to invalid IL or missing references)
		//IL_094d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0873: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ace: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ead: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e14: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = ActualWidth;
		double actualHeight = ActualHeight;
		dc.DrawRectangle(PreviewDrawingUtils.RsxMDP6urqJ(this, "InputBgBrush", Color.FromRgb(26, 30, 39)), null, new Rect(0.0, 0.0, actualWidth, actualHeight));
		Brush brush = PreviewDrawingUtils.RsxMDP6urqJ(this, "TextSecondaryBrush", Color.FromRgb(154, 163, 178));
		Brush brush2 = PreviewDrawingUtils.RsxMDP6urqJ(this, "TextPrimaryBrush", Color.FromRgb(230, 233, 240));
		Brush i3tJ4XrZjZS = new SolidColorBrush(Color.FromRgb(143, 184, 232));
		Brush brush3 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 165, 58));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(240, 80, 80));
		LeanToPreviewData orEJ4wH597S = Preview;
		double oVLJ4QSo6Xd;
		if (orEJ4wH597S != null)
		{
			bool flag = orEJ4wH597S.Kind == "LeanTo";
			dc.DrawText(PreviewDrawingUtils.Text(this, orEJ4wH597S.Title.ToUpperInvariant() + " · mặt cắt", 10.0, brush2, bold: true), new Point(6.0, 3.0));
			double num = 400.0;
			double num2 = 0.0 - Math.Max(1500.0, orEJ4wH597S.Tip * 0.25);
			double num3 = orEJ4wH597S.Tip + ((!orEJ4wH597S.EdgeBeam) ? 0.0 : orEJ4wH597S.EdgeWidth) + 300.0;
			double num4 = orEJ4wH597S.FloorZ;
			double num5 = Math.Max(orEJ4wH597S.MainTopZ, (!double.IsNaN(orEJ4wH597S.TieFromZ)) ? orEJ4wH597S.TieFromZ : orEJ4wH597S.ZHigh) + 300.0;
			if (!flag)
			{
				num4 = Math.Max(orEJ4wH597S.FloorZ, Math.Min(orEJ4wH597S.ZLow - orEJ4wH597S.TipDepth, orEJ4wH597S.ZHigh - orEJ4wH597S.RootDepth) - 900.0);
				num5 = Math.Min(num5, ((!double.IsNaN(orEJ4wH597S.TieFromZ)) ? orEJ4wH597S.TieFromZ : orEJ4wH597S.ZHigh) + 600.0);
				num2 = 0.0 - Math.Max(500.0, orEJ4wH597S.Tip * 0.2);
			}
			Rect val = new Rect(40.0, 22.0, Math.Max(20.0, actualWidth - 40.0 - 14.0), Math.Max(20.0, actualHeight - 22.0 - 30.0));
			UZfMJGE2ngJ = Math.Min(val.Width / (num3 - num2), val.Height / Math.Max(1.0, num5 - num4));
			iq4MJhKnQ3n = val.X + (val.Width - (num3 - num2) * UZfMJGE2ngJ) / 2.0 - num2 * UZfMJGE2ngJ;
			BJ3MJwKGKK6 = val.Bottom - (val.Height - (num5 - num4) * UZfMJGE2ngJ) / 2.0 + num4 * UZfMJGE2ngJ;
			if (!(orEJ4wH597S.FloorZ < num4 - 1.0))
			{
				dc.DrawLine(PreviewDrawingUtils.Pen(brush, 1.0), S(num2, orEJ4wH597S.FloorZ), S(num3, orEJ4wH597S.FloorZ));
			}
			Brush b = new SolidColorBrush(Color.FromRgb(216, 110, 78));
			dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(144, 216, 110, 78)), PreviewDrawingUtils.Pen(b, 1.0), new Rect(S(0.0 - num, Math.Min(num5, orEJ4wH597S.MainTopZ)), S(0.0, Math.Max(num4, orEJ4wH597S.FloorZ))));
			FormattedText formattedText = PreviewDrawingUtils.Text(this, "cột chính", 8.5, brush);
			DrawingContext drawingContext = dc;
			Point val2 = S(0.0 - num, num4);
			double num6;
			if (!(val2.X - formattedText.Width - 2.0 >= 2.0))
			{
				num6 = 2.0;
			}
			else
			{
				val2 = S(0.0 - num, num4);
				num6 = val2.X - formattedText.Width - 2.0;
			}
			val2 = S(0.0, Math.Min(num5, orEJ4wH597S.MainTopZ));
			drawingContext.DrawText(formattedText, new Point(num6, val2.Y));
			FormattedText formattedText2 = PreviewDrawingUtils.Text(this, "← trong nhà", 8.5, brush);
			DrawingContext drawingContext2 = dc;
			val2 = S(num2, 0.0);
			drawingContext2.DrawText(formattedText2, new Point(val2.X + 2.0, val.Bottom - 2.0));
			Brush brush5 = new SolidColorBrush(Color.FromRgb(111, 176, 142));
			foreach (double item in orEJ4wH597S.WallGirtZ)
			{
				if (!(item < num4) && !(item > num5))
				{
					bool flag2 = !(item + 35.0 <= orEJ4wH597S.ZHigh - orEJ4wH597S.RootDepth - 20.0) && item - 35.0 < orEJ4wH597S.ZHigh + 20.0;
					dc.DrawRectangle((!flag2) ? brush5 : brush4, null, new Rect(S(0.0, item + 32.0), S(200.0, item - 32.0)));
				}
			}
			oVLJ4QSo6Xd = orEJ4wH597S.SlopePercent / 100.0;
			double num7 = 1.0 / Math.Sqrt(1.0 + oVLJ4QSo6Xd * oVLJ4QSo6Xd);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(S(0.0, DQ4MJJ0EvQv(0.0)), isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(S(orEJ4wH597S.Tip, DQ4MJJ0EvQv(orEJ4wH597S.Tip)), isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(S(orEJ4wH597S.Tip, DQ4MJJ0EvQv(orEJ4wH597S.Tip) - x79MJDYpXVQ(orEJ4wH597S.Tip) / num7), isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(S(0.0, DQ4MJJ0EvQv(0.0) - x79MJDYpXVQ(0.0) / num7), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			Brush b2 = new SolidColorBrush(Color.FromRgb(90, 155, 216));
			dc.DrawGeometry(new SolidColorBrush(Color.FromArgb(112, 90, 155, 216)), PreviewDrawingUtils.Pen(b2, 1.0), streamGeometry);
			if (flag && !double.IsNaN(orEJ4wH597S.ColumnH))
			{
				dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(144, 216, 110, 78)), PreviewDrawingUtils.Pen(b, 1.0), new Rect(S(orEJ4wH597S.ColumnH - orEJ4wH597S.ColumnDepth / 2.0, orEJ4wH597S.ColumnTopZ), S(orEJ4wH597S.ColumnH + orEJ4wH597S.ColumnDepth / 2.0, orEJ4wH597S.FloorZ)));
			}
			if (!double.IsNaN(orEJ4wH597S.TieFromZ))
			{
				dc.DrawLine(PreviewDrawingUtils.Pen(new SolidColorBrush(Color.FromRgb(77, 182, 172)), 1.4), S(0.0, orEJ4wH597S.TieFromZ), S(orEJ4wH597S.TieToH, orEJ4wH597S.TieToZ));
				dc.DrawEllipse(brush2, null, S(0.0, orEJ4wH597S.TieFromZ), 2.2, 2.2);
			}
			if (orEJ4wH597S.EdgeBeam)
			{
				double num8 = orEJ4wH597S.ZLow + orEJ4wH597S.PurlinDepth;
				dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(224, 90, 200)), null, new Rect(S(orEJ4wH597S.Tip, num8), S(orEJ4wH597S.Tip + orEJ4wH597S.EdgeWidth, num8 - orEJ4wH597S.EdgeDepth)));
			}
			Brush brush6 = new SolidColorBrush(Color.FromRgb(111, 176, 142));
			Brush brush7 = new SolidColorBrush(Color.FromRgb(240, 208, 96));
			double num9 = oVLJ4QSo6Xd * num7;
			for (int i = 0; i < orEJ4wH597S.RowH.Count; i++)
			{
				double num10 = orEJ4wH597S.RowH[i];
				double num11 = orEJ4wH597S.RowZ[i];
				double num12 = orEJ4wH597S.PurlinWidth / 2.0;
				double purlinDepth = orEJ4wH597S.PurlinDepth;
				StreamGeometry streamGeometry2 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
				{
					Point startPoint = S(num10 - num12 * num7, num11 + num12 * num9);
					Point point = S(num10 + num12 * num7, num11 - num12 * num9);
					Point point2 = S(num10 + num12 * num7 + purlinDepth * num9, num11 - num12 * num9 + purlinDepth * num7);
					Point point3 = S(num10 - num12 * num7 + purlinDepth * num9, num11 + num12 * num9 + purlinDepth * num7);
					streamGeometryContext2.BeginFigure(startPoint, isFilled: true, isClosed: true);
					streamGeometryContext2.LineTo(point, isStroked: true, isSmoothJoin: false);
					streamGeometryContext2.LineTo(point2, isStroked: true, isSmoothJoin: false);
					streamGeometryContext2.LineTo(point3, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry2).Freeze();
				Brush brush8;
				if (i == SelectedRow)
				{
					brush8 = brush3;
				}
				else
				{
					brush8 = (orEJ4wH597S.OverriddenRows.Contains(i) ? brush7 : brush6);
				}
				dc.DrawGeometry(brush8, null, streamGeometry2);
			}
			double val3 = val.Bottom - 4.0;
			val2 = S(0.0, (!flag) ? Math.Min(orEJ4wH597S.ZLow - orEJ4wH597S.TipDepth, orEJ4wH597S.ZHigh - orEJ4wH597S.RootDepth) : orEJ4wH597S.FloorZ);
			double y = Math.Min(val3, val2.Y + 16.0);
			DrawingContext dc2 = dc;
			val2 = S(0.0, 0.0);
			double x = val2.X;
			val2 = S(orEJ4wH597S.Reach, 0.0);
			DimH(dc2, x, val2.X, y, (flag ? "rộng " : "vươn ") + orEJ4wH597S.Reach.ToString("0", CultureInfo.InvariantCulture), i3tJ4XrZjZS);
			if (orEJ4wH597S.Tip > orEJ4wH597S.Reach + 1.0)
			{
				DrawingContext dc3 = dc;
				val2 = S(orEJ4wH597S.Reach, 0.0);
				double x2 = val2.X;
				val2 = S(orEJ4wH597S.Tip, 0.0);
				DimH(dc3, x2, val2.X, y, (orEJ4wH597S.Tip - orEJ4wH597S.Reach).ToString("0", CultureInfo.InvariantCulture), i3tJ4XrZjZS);
			}
			RwoMJbriuyi(0.0, orEJ4wH597S.ZHigh, "+" + orEJ4wH597S.ZHigh.ToString("0", CultureInfo.InvariantCulture), bool_0: false);
			RwoMJbriuyi(orEJ4wH597S.Reach, orEJ4wH597S.ZLow, "+" + orEJ4wH597S.ZLow.ToString("0", CultureInfo.InvariantCulture), bool_0: true);
			FormattedText formattedText3 = PreviewDrawingUtils.Text(this, "i = " + orEJ4wH597S.SlopePercent.ToString("0.#", CultureInfo.InvariantCulture) + "%", 9.0, brush2, bold: true);
			Point val4 = S(orEJ4wH597S.Reach * 0.5, DQ4MJJ0EvQv(orEJ4wH597S.Reach * 0.5));
			dc.DrawText(formattedText3, new Point(val4.X - formattedText3.Width / 2.0, val4.Y - formattedText3.Height - 12.0));
			string text = string.Format(CultureInfo.InvariantCulture, "{0} hàng · {1} khoảng ({2})", orEJ4wH597S.RowH.Count, orEJ4wH597S.BayCount, (orEJ4wH597S.StationNames.Count <= 0) ? "-" : (orEJ4wH597S.StationNames.First() + "→" + orEJ4wH597S.StationNames.Last()));
			FormattedText formattedText4 = PreviewDrawingUtils.Text(this, text, 9.0, brush);
			dc.DrawText(formattedText4, new Point(actualWidth - formattedText4.Width - 6.0, 4.0));
		}
		else
		{
			dc.DrawText(PreviewDrawingUtils.Text(this, "Chưa có mặt để vẽ", 11.0, brush), new Point(8.0, 8.0));
		}
		double DQ4MJJ0EvQv(double double_3)
		{
			return orEJ4wH597S.ZHigh - double_3 * oVLJ4QSo6Xd;
		}
		void RwoMJbriuyi(double double_3, double double_4, string string_0, bool bool_0)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			Point val5 = S(double_3, double_4);
			dc.DrawLine(PreviewDrawingUtils.Pen(i3tJ4XrZjZS, 0.7, DashStyles.Dash), new Point(val5.X - 6.0, val5.Y), new Point(val5.X + 6.0, val5.Y));
			FormattedText formattedText5 = PreviewDrawingUtils.Text(this, string_0, 8.5, i3tJ4XrZjZS, bold: true);
			dc.DrawText(formattedText5, new Point(bool_0 ? (val5.X + 6.0) : (val5.X - formattedText5.Width - 6.0), val5.Y - formattedText5.Height - 1.0));
		}
		double x79MJDYpXVQ(double double_3)
		{
			if (!(orEJ4wH597S.Tip > 1.0))
			{
				return orEJ4wH597S.RootDepth;
			}
			return orEJ4wH597S.RootDepth + (orEJ4wH597S.TipDepth - orEJ4wH597S.RootDepth) * Math.Max(0.0, Math.Min(1.0, double_3 / orEJ4wH597S.Tip));
		}
	}

	private void DimH(DrawingContext dc, double xa, double xb, double y, string label, Brush b)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		Pen pen = PreviewDrawingUtils.Pen(b, 0.8);
		dc.DrawLine(pen, new Point(xa, y), new Point(xb, y));
		dc.DrawLine(pen, new Point(xa, y - 3.0), new Point(xa, y + 3.0));
		dc.DrawLine(pen, new Point(xb, y - 3.0), new Point(xb, y + 3.0));
		FormattedText formattedText = PreviewDrawingUtils.Text(this, label, 8.5, b);
		dc.DrawText(formattedText, new Point((xa + xb) / 2.0 - formattedText.Width / 2.0, y - formattedText.Height));
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseLeftButtonDown(e);
		LeanToPreviewData preview = Preview;
		if (preview == null)
		{
			return;
		}
		Point position = e.GetPosition(this);
		int selectedRow = -1;
		double num = 10.0;
		for (int i = 0; i < preview.RowH.Count; i++)
		{
			Point val = S(preview.RowH[i], preview.RowZ[i] + preview.PurlinDepth * 0.5);
			double num2 = Math.Sqrt((val.X - position.X) * (val.X - position.X) + (val.Y - position.Y) * (val.Y - position.Y));
			if (num2 < num)
			{
				num = num2;
				selectedRow = i;
			}
		}
		SelectedRow = selectedRow;
		e.Handled = true;
	}

	static LeanToSectionPreview()
	{
		cwqMJvOHZ9g = DependencyProperty.Register("Preview", typeof(LeanToPreviewData), typeof(LeanToSectionPreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, FrameworkPropertyMetadataOptions.AffectsRender));
		nNgMJBxqUHl = DependencyProperty.Register("SelectedRow", typeof(int), typeof(LeanToSectionPreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)(-1), FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
	}

	internal static bool m7GessQ8LT5DceyxOHxK()
	{
		return hxJbYYQ8UxuXVXFHoPK9 == null;
	}
}
