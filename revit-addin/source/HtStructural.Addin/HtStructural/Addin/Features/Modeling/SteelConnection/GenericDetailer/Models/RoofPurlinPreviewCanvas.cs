using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public sealed class RoofPurlinPreviewCanvas : FrameworkElement
{
	public static readonly DependencyProperty lhaMJ1yrqab;

	public static readonly DependencyProperty mScMJ7WaAfH;

	private Rect HruMJOhasmS;

	private double qQxMJqwR3Ig = 1.0;

	private static object sZMRBoQ8MmIMj5ulxpgT;

	public RoofPurlinPreviewData? Preview
	{
		get
		{
			return (RoofPurlinPreviewData)((DependencyObject)this).GetValue(lhaMJ1yrqab);
		}
		set
		{
			((DependencyObject)this).SetValue(lhaMJ1yrqab, (object)value);
		}
	}

	public int SelectedRow
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(mScMJ7WaAfH);
		}
		set
		{
			((DependencyObject)this).SetValue(mScMJ7WaAfH, (object)value);
		}
	}

	public RoofPurlinPreviewCanvas()
	{
		Cursor = Cursors.Hand;
		ToolTip = "Mặt mái trải phẳng (nách ở dưới, đỉnh ở trên). Click 1 hàng xà gồ để dịch riêng hàng đó.";
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_094d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09af: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = ActualWidth;
		double actualHeight = ActualHeight;
		dc.DrawRectangle(PreviewDrawingUtils.RsxMDP6urqJ(this, "InputBgBrush", Color.FromRgb(26, 30, 39)), null, new Rect(0.0, 0.0, actualWidth, actualHeight));
		Brush brush = PreviewDrawingUtils.RsxMDP6urqJ(this, "TextSecondaryBrush", Color.FromRgb(154, 163, 178));
		Brush brush2 = PreviewDrawingUtils.RsxMDP6urqJ(this, "TextPrimaryBrush", Color.FromRgb(230, 233, 240));
		Brush brush3 = new SolidColorBrush(Color.FromRgb(143, 184, 232));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 165, 58));
		RoofPurlinPreviewData preview = Preview;
		if (preview == null || preview.Bays.Count == 0)
		{
			dc.DrawText(PreviewDrawingUtils.Text(this, "Chưa có mặt mái để trải phẳng", 11.0, brush), new Point(8.0, 8.0));
			return;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "MÁI {0} · dốc {1:0.##}° · L = {2:0} mm", (!(preview.Side == "R")) ? "TRÁI" : "PHẢI", preview.SlopeDeg, preview.Bays.Max((PurlinBay b) => b.FullLength));
		dc.DrawText(PreviewDrawingUtils.Text(this, text, 10.0, brush2, bold: true), new Point(6.0, 3.0));
		HruMJOhasmS = new Rect(34.0, 20.0, Math.Max(20.0, actualWidth - 34.0 - 96.0), Math.Max(20.0, actualHeight - 20.0 - 26.0));
		double val = preview.RangeY0 - preview.OverhangStart;
		double val2 = preview.RangeY1 + preview.OverhangEnd;
		double SNCJ4IvtLuR = Math.Min(preview.FrameY.Min(), val);
		double num = Math.Max(preview.FrameY.Max(), val2);
		qQxMJqwR3Ig = Math.Max(1.0, preview.Bays.Max((PurlinBay b) => b.FullLength));
		double PbgJ4yrJo58 = HruMJOhasmS.Width / Math.Max(1.0, num - SNCJ4IvtLuR);
		Brush brush5 = new SolidColorBrush(Color.FromArgb(34, 94, 156, 214));
		Brush brush6 = new SolidColorBrush(Color.FromArgb(64, 94, 156, 214));
		dc.DrawRectangle(brush5, null, new Rect(IHGMJ5yXj3c(SNCJ4IvtLuR), HruMJOhasmS.Top, IHGMJ5yXj3c(num) - IHGMJ5yXj3c(SNCJ4IvtLuR), HruMJOhasmS.Height));
		dc.DrawRectangle(brush6, PreviewDrawingUtils.Pen(brush3, 0.8), new Rect(IHGMJ5yXj3c(preview.RangeY0), HruMJOhasmS.Top, IHGMJ5yXj3c(preview.RangeY1) - IHGMJ5yXj3c(preview.RangeY0), HruMJOhasmS.Height));
		dc.DrawText(PreviewDrawingUtils.Text(this, "đỉnh", 9.0, brush), new Point(4.0, HruMJOhasmS.Top - 2.0));
		dc.DrawText(PreviewDrawingUtils.Text(this, "nách", 9.0, brush), new Point(4.0, HruMJOhasmS.Bottom - 12.0));
		Pen pen = PreviewDrawingUtils.Pen(new SolidColorBrush(Color.FromRgb(200, 90, 90)), 0.9, new DashStyle(new double[4] { 8.0, 3.0, 2.0, 3.0 }, 0.0));
		for (int num2 = 0; num2 < preview.FrameY.Count; num2++)
		{
			double num3 = IHGMJ5yXj3c(preview.FrameY[num2]);
			dc.DrawLine(pen, new Point(num3, HruMJOhasmS.Top), new Point(num3, HruMJOhasmS.Bottom + 4.0));
			FormattedText formattedText = PreviewDrawingUtils.Text(this, preview.FrameNames[num2], 9.5, brush2, bold: true);
			dc.DrawEllipse(null, PreviewDrawingUtils.Pen(brush2, 0.8), new Point(num3, HruMJOhasmS.Bottom + 13.0), Math.Max(7.0, formattedText.Width / 2.0 + 3.0), 7.0);
			dc.DrawText(formattedText, new Point(num3 - formattedText.Width / 2.0, HruMJOhasmS.Bottom + 13.0 - formattedText.Height / 2.0));
		}
		Brush brush7 = new SolidColorBrush(Color.FromArgb(80, 180, 140, 216));
		foreach (PurlinBay item in preview.Bays.Where((PurlinBay b) => b.HasThroat))
		{
			Rect rectangle = new Rect(IHGMJ5yXj3c(item.Y0), sPCMJuxHD5F(item.FullLength), IHGMJ5yXj3c(item.Y1) - IHGMJ5yXj3c(item.Y0), sPCMJuxHD5F(item.Length) - sPCMJuxHD5F(item.FullLength));
			dc.DrawRectangle(brush7, null, rectangle);
			FormattedText formattedText2 = PreviewDrawingUtils.Text(this, "họng nóc gió", 8.5, brush2);
			if (rectangle.Width > formattedText2.Width + 4.0 && rectangle.Height > formattedText2.Height)
			{
				dc.DrawText(formattedText2, new Point(rectangle.X + (rectangle.Width - formattedText2.Width) / 2.0, rectangle.Y + (rectangle.Height - formattedText2.Height) / 2.0));
			}
		}
		Pen pen2 = PreviewDrawingUtils.Pen(new SolidColorBrush(Color.FromRgb(155, 196, 108)), 1.6);
		Pen pen3 = PreviewDrawingUtils.Pen(brush4, 2.6);
		Pen pen4 = PreviewDrawingUtils.Pen(new SolidColorBrush(Color.FromRgb(240, 208, 96)), 1.8, DashStyles.Dash);
		Pen pen5 = PreviewDrawingUtils.Pen(new SolidColorBrush(Color.FromRgb(77, 182, 172)), 0.8, DashStyles.Dot);
		for (int num4 = 0; num4 < preview.Bays.Count; num4++)
		{
			PurlinBay purlinBay = preview.Bays[num4];
			double num5 = IHGMJ5yXj3c((num4 != 0) ? purlinBay.Y0 : (purlinBay.Y0 - preview.OverhangStart));
			double num6 = IHGMJ5yXj3c((num4 != preview.Bays.Count - 1) ? purlinBay.Y1 : (purlinBay.Y1 + preview.OverhangEnd));
			for (int num7 = 0; num7 < purlinBay.Rows.Count; num7++)
			{
				double num8 = sPCMJuxHD5F(purlinBay.Rows[num7]);
				Pen pen6;
				if (num7 == SelectedRow)
				{
					pen6 = pen3;
				}
				else
				{
					pen6 = ((!preview.OverriddenRows.Contains(num7)) ? pen2 : pen4);
				}
				dc.DrawLine(pen6, new Point(num5 + 1.0, num8), new Point(num6 - 1.0, num8));
			}
			if (purlinBay.Rows.Count >= 2)
			{
				for (int num9 = 1; num9 <= purlinBay.SagLines; num9++)
				{
					double num10 = IHGMJ5yXj3c(purlinBay.Y0 + (purlinBay.Y1 - purlinBay.Y0) * (double)num9 / (double)(purlinBay.SagLines + 1));
					dc.DrawLine(pen5, new Point(num10, sPCMJuxHD5F(purlinBay.Rows[0])), new Point(num10, sPCMJuxHD5F(purlinBay.Rows[purlinBay.Rows.Count - 1])));
				}
			}
		}
		PurlinBay purlinBay2 = preview.Bays[0];
		double num11 = HruMJOhasmS.Right + 10.0;
		List<double> list = new List<double> { 0.0 };
		list.AddRange(purlinBay2.Rows);
		list.Add(purlinBay2.Length);
		for (int num12 = 0; num12 + 1 < list.Count; num12++)
		{
			string text2;
			if (num12 != 0)
			{
				text2 = ((num12 != list.Count - 2) ? string.Empty : "e2");
			}
			else
			{
				text2 = "e1";
			}
			bool flag = num12 - 1 == SelectedRow || num12 == SelectedRow;
			Dim(dc, num11, sPCMJuxHD5F(list[num12]), sPCMJuxHD5F(list[num12 + 1]), list[num12 + 1] - list[num12], (flag && text2.Length == 0) ? brush4 : brush3, text2);
		}
		Dim(dc, num11 + 50.0, sPCMJuxHD5F(0.0), sPCMJuxHD5F(purlinBay2.Length), purlinBay2.Length, brush3, "L", vertical: true);
		if (purlinBay2.HasThroat)
		{
			dc.DrawText(PreviewDrawingUtils.Text(this, "→ mép họng", 8.5, brush), new Point(num11 + 2.0, sPCMJuxHD5F(purlinBay2.Length) - 12.0));
		}
		double IHGMJ5yXj3c(double double_1)
		{
			return HruMJOhasmS.X + (double_1 - SNCJ4IvtLuR) * PbgJ4yrJo58;
		}
		double sPCMJuxHD5F(double double_1)
		{
			return HruMJOhasmS.Bottom - double_1 / qQxMJqwR3Ig * HruMJOhasmS.Height;
		}
	}

	private void Dim(DrawingContext dc, double x, double ya, double yb, double value, Brush b, string tag, bool vertical = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		Pen pen = PreviewDrawingUtils.Pen(b, 0.8);
		dc.DrawLine(pen, new Point(x, ya), new Point(x, yb));
		dc.DrawLine(pen, new Point(x - 3.0, ya), new Point(x + 3.0, ya));
		dc.DrawLine(pen, new Point(x - 3.0, yb), new Point(x + 3.0, yb));
		bool flag = tag.Length > 0;
		if (!(Math.Abs(ya - yb) >= 9.0) && !flag)
		{
			return;
		}
		FormattedText formattedText = PreviewDrawingUtils.Text(this, (flag ? (tag + "=") : string.Empty) + value.ToString("0", CultureInfo.InvariantCulture), 8.5, b, flag);
		if (vertical)
		{
			double num = (ya + yb) / 2.0;
			dc.PushTransform(new RotateTransform(-90.0, x + 3.0, num));
			dc.DrawText(formattedText, new Point(x + 3.0 - formattedText.Width / 2.0, num - formattedText.Height - 1.0));
			dc.Pop();
			return;
		}
		double num2 = (ya + yb) / 2.0 - formattedText.Height / 2.0;
		if ((Math.Abs(ya - yb) < formattedText.Height) & flag)
		{
			num2 = ((tag == "e1") ? (Math.Max(ya, yb) - 2.0) : (Math.Min(ya, yb) - formattedText.Height + 2.0));
		}
		dc.DrawText(formattedText, new Point(x + 4.0, num2));
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseLeftButtonDown(e);
		RoofPurlinPreviewData preview = Preview;
		if (preview != null && preview.Bays.Count != 0)
		{
			Point position = e.GetPosition(this);
			if (HruMJOhasmS.Contains(position))
			{
				jeBMJ80VGDp(preview, position);
				e.Handled = true;
			}
			else
			{
				SelectedRow = -1;
			}
		}
	}

	private void jeBMJ80VGDp(RoofPurlinPreviewData roofPurlinPreviewData_0, Point point_0)
	{
		List<double> rows = roofPurlinPreviewData_0.Bays[0].Rows;
		int selectedRow = -1;
		double num = 8.0;
		for (int i = 0; i < rows.Count; i++)
		{
			double num2 = Math.Abs(HruMJOhasmS.Bottom - rows[i] / qQxMJqwR3Ig * HruMJOhasmS.Height - point_0.Y);
			if (!(num2 >= num))
			{
				num = num2;
				selectedRow = i;
			}
		}
		SelectedRow = selectedRow;
	}

	static RoofPurlinPreviewCanvas()
	{
		lhaMJ1yrqab = DependencyProperty.Register("Preview", typeof(RoofPurlinPreviewData), typeof(RoofPurlinPreviewCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, FrameworkPropertyMetadataOptions.AffectsRender));
		mScMJ7WaAfH = DependencyProperty.Register("SelectedRow", typeof(int), typeof(RoofPurlinPreviewCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)(-1), FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
	}

	internal static bool XmXo9dQ893hPMacFGWbF()
	{
		return sZMRBoQ8MmIMj5ulxpgT == null;
	}
}
