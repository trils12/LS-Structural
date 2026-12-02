using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public sealed class ConnectionSideViewCanvas : FrameworkElement
{
	public static readonly DependencyProperty UVQMDx9h1RX;

	public static readonly DependencyProperty X7VMDmlqfpR;

	private object CarMDj6AxG2 = Brushes.Gray;

	private SolidColorBrush RBPMDNLgyXR = Brushes.Gray;

	private SolidColorBrush Tn8MDcmwt5C = Brushes.Orange;

	private object K6yMDTJnsv6 = Brushes.Black;

	internal static object w4dYghQ8ZmlUiKccYv8k;

	public ConnectionSideViewData? Data
	{
		get
		{
			return (ConnectionSideViewData)((DependencyObject)this).GetValue(UVQMDx9h1RX);
		}
		set
		{
			((DependencyObject)this).SetValue(UVQMDx9h1RX, (object)value);
		}
	}

	public string Highlight
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(X7VMDmlqfpR);
		}
		set
		{
			((DependencyObject)this).SetValue(X7VMDmlqfpR, (object)value);
		}
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = ActualWidth;
		double actualHeight = ActualHeight;
		K6yMDTJnsv6 = PreviewDrawingUtils.RsxMDP6urqJ(this, "InputBgBrush", Color.FromRgb(26, 30, 39));
		CarMDj6AxG2 = PreviewDrawingUtils.RsxMDP6urqJ(this, "TextSecondaryBrush", Color.FromRgb(154, 163, 178));
		RBPMDNLgyXR = new SolidColorBrush(Color.FromRgb(143, 184, 232));
		Tn8MDcmwt5C = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 165, 58));
		dc.DrawRectangle((Brush)K6yMDTJnsv6, null, new Rect(0.0, 0.0, actualWidth, actualHeight));
		ConnectionSideViewData data = Data;
		if (data != null)
		{
			double num = (data.HasPlate ? Math.Round(actualHeight * 0.44) : actualHeight);
			s3LMDl2xc4U(dc, data, new Rect(0.0, 0.0, actualWidth, num));
			if (data.HasPlate)
			{
				dc.DrawLine(PreviewDrawingUtils.Pen(PreviewDrawingUtils.RsxMDP6urqJ(this, "BorderBrush", Color.FromRgb(58, 64, 76)), 1.0), new Point(0.0, num), new Point(actualWidth, num));
				F0gMD99L9td(dc, data, new Rect(0.0, num, actualWidth, actualHeight - num));
			}
		}
		else
		{
			dc.DrawText(PreviewDrawingUtils.Text(this, "Chọn liên kết để xem hình", 11.0, (Brush)CarMDj6AxG2), new Point(8.0, 8.0));
		}
	}

	private void s3LMDl2xc4U(DrawingContext drawingContext_0, ConnectionSideViewData oh4S47MJoNMQLAL2OZw3_0, Rect rect_0)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		drawingContext_0.DrawText(PreviewDrawingUtils.Text(this, "MẶT BÊN (hình học thật)", 9.5, (Brush)CarMDj6AxG2, bold: true), new Point(rect_0.X + 6.0, rect_0.Y + 4.0));
		Point val = oh4S47MJoNMQLAL2OZw3_0.ViewMax;
		double x = val.X;
		val = oh4S47MJoNMQLAL2OZw3_0.ViewMin;
		double num = x - val.X;
		val = oh4S47MJoNMQLAL2OZw3_0.ViewMax;
		double y = val.Y;
		val = oh4S47MJoNMQLAL2OZw3_0.ViewMin;
		double num2 = y - val.Y;
		if (!(num > 0.0) || num2 <= 0.0)
		{
			return;
		}
		Rect rect = new Rect(rect_0.X + 4.0, rect_0.Y + 18.0, rect_0.Width - 8.0, rect_0.Height - 22.0);
		double num3 = Math.Min(rect.Width / num, rect.Height / num2);
		double num4 = rect.X + (rect.Width - num * num3) / 2.0;
		val = oh4S47MJoNMQLAL2OZw3_0.ViewMin;
		double num5 = num4 - val.X * num3;
		double num6 = rect.Y + (rect.Height + num2 * num3) / 2.0;
		val = oh4S47MJoNMQLAL2OZw3_0.ViewMin;
		double num7 = num6 + val.Y * num3;
		drawingContext_0.PushClip(new RectangleGeometry(rect));
		Pen pen = PreviewDrawingUtils.Pen(new SolidColorBrush(Color.FromArgb(144, 16, 18, 24)), 0.5);
		foreach (ProjectedFace face in oh4S47MJoNMQLAL2OZw3_0.Faces)
		{
			if (face.Points.Count < 3)
			{
				continue;
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				val = face.Points[0];
				double num8 = num5 + val.X * num3;
				val = face.Points[0];
				streamGeometryContext.BeginFigure(new Point(num8, num7 - val.Y * num3), isFilled: true, isClosed: true);
				for (int i = 1; i < face.Points.Count; i++)
				{
					val = face.Points[i];
					double num9 = num5 + val.X * num3;
					val = face.Points[i];
					streamGeometryContext.LineTo(new Point(num9, num7 - val.Y * num3), isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry).Freeze();
			SolidColorBrush solidColorBrush = new SolidColorBrush(face.Fill);
			((Freezable)solidColorBrush).Freeze();
			drawingContext_0.DrawGeometry(solidColorBrush, pen, streamGeometry);
		}
		drawingContext_0.Pop();
	}

	private Brush JQ3MDMrly7V(string string_0)
	{
		if (string.Equals(Highlight, string_0, StringComparison.OrdinalIgnoreCase))
		{
			return Tn8MDcmwt5C;
		}
		return RBPMDNLgyXR;
	}

	private void F0gMD99L9td(DrawingContext drawingContext_0, ConnectionSideViewData oh4S47MJoNMQLAL2OZw3_0, Rect rect_0)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Format(CultureInfo.InvariantCulture, "BẢN {0}  PL{1:0}×{2:0}×{3:0}", oh4S47MJoNMQLAL2OZw3_0.PlateMark, oh4S47MJoNMQLAL2OZw3_0.PlateThickness, oh4S47MJoNMQLAL2OZw3_0.PlateWidth, oh4S47MJoNMQLAL2OZw3_0.PlateLength);
		drawingContext_0.DrawText(PreviewDrawingUtils.Text(this, text, 9.5, (Brush)((!string.Equals(Highlight, "t", StringComparison.OrdinalIgnoreCase)) ? CarMDj6AxG2 : Tn8MDcmwt5C), bold: true), new Point(rect_0.X + 6.0, rect_0.Y + 4.0));
		drawingContext_0.DrawText(PreviewDrawingUtils.Text(this, oh4S47MJoNMQLAL2OZw3_0.BoltCaption, 9.5, (Brush)CarMDj6AxG2), new Point(rect_0.X + 6.0, rect_0.Y + 17.0));
		double num = Math.Max(1.0, oh4S47MJoNMQLAL2OZw3_0.PlateLength);
		double num2 = Math.Max(1.0, oh4S47MJoNMQLAL2OZw3_0.PlateWidth);
		Rect val = new Rect(rect_0.X + 62.0, rect_0.Y + 40.0, rect_0.Width - 62.0 - 96.0, rect_0.Height - 40.0 - 30.0);
		double num3 = Math.Min(val.Width / num2, val.Height / num);
		double num4 = val.X + val.Width / 2.0;
		double num5 = val.Y + (val.Height - num * num3) / 2.0;
		Rect rectangle = new Rect(num4 - num2 * num3 / 2.0, num5, num2 * num3, num * num3);
		Brush brush = new SolidColorBrush(Color.FromArgb(96, 230, 162, 60));
		((Freezable)brush).Freeze();
		drawingContext_0.DrawRectangle(brush, PreviewDrawingUtils.Pen(new SolidColorBrush(Color.FromRgb(230, 162, 60)), 1.1), rectangle);
		FormattedText formattedText = PreviewDrawingUtils.Text(this, oh4S47MJoNMQLAL2OZw3_0.StartLabel + " ▸", 9.0, (Brush)CarMDj6AxG2);
		drawingContext_0.DrawText(formattedText, new Point(rectangle.Left - formattedText.Width - 3.0, rectangle.Top - 1.0));
		double num6 = Math.Max(2.5, oh4S47MJoNMQLAL2OZw3_0.BoltDia * 0.5 * num3);
		Pen pen = PreviewDrawingUtils.Pen(new SolidColorBrush(Color.FromRgb(79, 195, 247)), 1.2);
		foreach (Point bolt in oh4S47MJoNMQLAL2OZw3_0.Bolts)
		{
			Point current = bolt;
			Point center = new Point(num4 + current.X * num3, num5 + current.Y * num3);
			drawingContext_0.DrawEllipse(null, pen, center, num6, num6);
			drawingContext_0.DrawLine(pen, new Point(center.X - num6 - 2.0, center.Y), new Point(center.X + num6 + 2.0, center.Y));
			drawingContext_0.DrawLine(pen, new Point(center.X, center.Y - num6 - 2.0), new Point(center.X, center.Y + num6 + 2.0));
		}
		List<double> collection = (from result in oh4S47MJoNMQLAL2OZw3_0.Bolts.Select((Point b) => Math.Round(b.Y, 1)).Distinct()
			orderby result
			select result).ToList();
		double num7 = rectangle.Right + 16.0;
		List<double> list = new List<double> { 0.0 };
		list.AddRange(collection);
		list.Add(num);
		for (int num8 = 0; num8 + 1 < list.Count; num8++)
		{
			string text2;
			if (num8 != 0)
			{
				text2 = ((num8 != list.Count - 2) ? "p" : "e2");
			}
			else
			{
				text2 = "e1";
			}
			DimV(drawingContext_0, num7, num5 + list[num8] * num3, num5 + list[num8 + 1] * num3, list[num8 + 1] - list[num8], JQ3MDMrly7V(text2), (text2 == "p") ? string.Empty : text2);
		}
		DimV(drawingContext_0, num7 + 50.0, num5, num5 + num * num3, num, JQ3MDMrly7V("L"), "L");
		List<double> collection2 = (from x in oh4S47MJoNMQLAL2OZw3_0.Bolts.Select((Point b) => Math.Round(b.X, 1)).Distinct()
			orderby x
			select x).ToList();
		double y = rectangle.Bottom + 12.0;
		List<double> list2 = new List<double> { (0.0 - num2) / 2.0 };
		list2.AddRange(collection2);
		list2.Add(num2 / 2.0);
		for (int num9 = 0; num9 + 1 < list2.Count; num9++)
		{
			bool flag = num9 > 0 && num9 < list2.Count - 2;
			DimH(drawingContext_0, y, num4 + list2[num9] * num3, num4 + list2[num9 + 1] * num3, list2[num9 + 1] - list2[num9], JQ3MDMrly7V((!flag) ? "W" : "g"));
		}
		FormattedText formattedText2 = PreviewDrawingUtils.Text(this, oh4S47MJoNMQLAL2OZw3_0.EndLabel + " ▸", 9.0, (Brush)CarMDj6AxG2);
		drawingContext_0.DrawText(formattedText2, new Point(rectangle.Left - formattedText2.Width - 3.0, rectangle.Bottom - formattedText2.Height + 1.0));
	}

	private void DimV(DrawingContext dc, double x, double y0, double y1, double value, Brush b, string tag)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		Pen pen = PreviewDrawingUtils.Pen(b, 0.8);
		dc.DrawLine(pen, new Point(x, y0), new Point(x, y1));
		dc.DrawLine(pen, new Point(x - 3.0, y0), new Point(x + 3.0, y0));
		dc.DrawLine(pen, new Point(x - 3.0, y1), new Point(x + 3.0, y1));
		bool flag = !string.IsNullOrEmpty(tag);
		if (Math.Abs(y1 - y0) >= 7.0 || flag)
		{
			string text = ((!flag) ? string.Empty : (tag + "=")) + value.ToString("0", CultureInfo.InvariantCulture);
			FormattedText formattedText = PreviewDrawingUtils.Text(this, text, 9.0, b, flag);
			double num = (y0 + y1) / 2.0 - formattedText.Height / 2.0;
			if ((Math.Abs(y1 - y0) < formattedText.Height + 2.0) & flag)
			{
				num = ((tag == "e1") ? (Math.Min(y0, y1) - formattedText.Height + 2.0) : (Math.Max(y0, y1) - 2.0));
			}
			dc.DrawText(formattedText, new Point(x + 4.0, num));
		}
	}

	private void DimH(DrawingContext dc, double y, double x0, double x1, double value, Brush b)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		Pen pen = PreviewDrawingUtils.Pen(b, 0.8);
		dc.DrawLine(pen, new Point(x0, y), new Point(x1, y));
		dc.DrawLine(pen, new Point(x0, y - 3.0), new Point(x0, y + 3.0));
		dc.DrawLine(pen, new Point(x1, y - 3.0), new Point(x1, y + 3.0));
		FormattedText formattedText = PreviewDrawingUtils.Text(this, value.ToString("0", CultureInfo.InvariantCulture), 9.0, b);
		if (Math.Abs(x1 - x0) > formattedText.Width + 2.0)
		{
			dc.DrawText(formattedText, new Point((x0 + x1) / 2.0 - formattedText.Width / 2.0, y + 2.0));
		}
	}

	static ConnectionSideViewCanvas()
	{
		UVQMDx9h1RX = DependencyProperty.Register("Data", typeof(ConnectionSideViewData), typeof(ConnectionSideViewCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, FrameworkPropertyMetadataOptions.AffectsRender));
		X7VMDmlqfpR = DependencyProperty.Register("Highlight", typeof(string), typeof(ConnectionSideViewCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)string.Empty, FrameworkPropertyMetadataOptions.AffectsRender));
	}

	internal static bool VpllSXQ8PAFBvX1PAvPS()
	{
		return w4dYghQ8ZmlUiKccYv8k == null;
	}
}
