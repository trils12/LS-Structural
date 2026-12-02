using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public sealed class WallElevationPreviewCanvas : FrameworkElement
{
	public static readonly DependencyProperty Xs2MJrDY9n7;

	public static readonly DependencyProperty p4yMJX4tucx;

	public static readonly DependencyProperty ShVMJ06Vxbh;

	private double uyJMJ2JD9RX = 1.0;

	private double UPGMJfbX6NF;

	private double Gb6MJIviQgQ;

	private bool cPOMJyS8ebR;

	private static object eBRofLQ8iO1Mslbne8Mt;

	public WallGirtPreviewData? Preview
	{
		get
		{
			return (WallGirtPreviewData)((DependencyObject)this).GetValue(Xs2MJrDY9n7);
		}
		set
		{
			((DependencyObject)this).SetValue(Xs2MJrDY9n7, (object)value);
		}
	}

	public int SelectedRow
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(p4yMJX4tucx);
		}
		set
		{
			((DependencyObject)this).SetValue(p4yMJX4tucx, (object)value);
		}
	}

	public int SelectedOpening
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(ShVMJ06Vxbh);
		}
		set
		{
			((DependencyObject)this).SetValue(ShVMJ06Vxbh, (object)value);
		}
	}

	public WallElevationPreviewCanvas()
	{
		Cursor = Cursors.Hand;
		ToolTip = "Mặt đứng tường nhìn từ ngoài vào. Click trong ô cửa để chọn cửa, click gần 1 hàng xà gồ để chọn hàng.";
	}

	private Point S(double u, double z)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return new Point(UPGMJfbX6NF + ((!cPOMJyS8ebR) ? u : (0.0 - u)) * uyJMJ2JD9RX, Gb6MJIviQgQ - z * uyJMJ2JD9RX);
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Unknown result type (might be due to invalid IL or missing references)
		//IL_095f: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Unknown result type (might be due to invalid IL or missing references)
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b51: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c63: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = ActualWidth;
		double actualHeight = ActualHeight;
		dc.DrawRectangle(PreviewDrawingUtils.RsxMDP6urqJ(this, "InputBgBrush", Color.FromRgb(26, 30, 39)), null, new Rect(0.0, 0.0, actualWidth, actualHeight));
		Brush brush = PreviewDrawingUtils.RsxMDP6urqJ(this, "TextSecondaryBrush", Color.FromRgb(154, 163, 178));
		Brush brush2 = PreviewDrawingUtils.RsxMDP6urqJ(this, "TextPrimaryBrush", Color.FromRgb(230, 233, 240));
		Brush brush3 = new SolidColorBrush(Color.FromRgb(143, 184, 232));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 165, 58));
		WallGirtPreviewData preview = Preview;
		if (preview != null && preview.StationU.Count >= 2)
		{
			dc.DrawText(PreviewDrawingUtils.Text(this, preview.Title.ToUpperInvariant() + " · nhìn từ ngoài", 10.0, brush2, bold: true), new Point(6.0, 3.0));
			double num = preview.StationU.Min();
			double num2 = preview.StationU.Max();
			double num3 = Math.Min(preview.FloorZ, preview.BaseZ);
			double num4 = ((preview.TopProfile.Count <= 0) ? 8000.0 : preview.TopProfile.Max((UzPoint p) => p.Z));
			Rect val = new Rect(56.0, 22.0, Math.Max(20.0, actualWidth - 56.0 - 12.0), Math.Max(20.0, actualHeight - 22.0 - 26.0));
			uyJMJ2JD9RX = Math.Min(val.Width / Math.Max(1.0, num2 - num), val.Height / Math.Max(1.0, num4 - num3));
			cPOMJyS8ebR = preview.Title.StartsWith("Tường dọc trái", StringComparison.Ordinal) || preview.Title.StartsWith("Đầu hồi cuối", StringComparison.Ordinal);
			double num5 = (num2 - num) * uyJMJ2JD9RX;
			UPGMJfbX6NF = ((!cPOMJyS8ebR) ? (val.X + (val.Width - num5) / 2.0 - num * uyJMJ2JD9RX) : (val.X + (val.Width - num5) / 2.0 + num2 * uyJMJ2JD9RX));
			Gb6MJIviQgQ = val.Bottom - (val.Height - (num4 - num3) * uyJMJ2JD9RX) / 2.0 + num3 * uyJMJ2JD9RX;
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(S(num, preview.FloorZ), isFilled: true, isClosed: true);
				foreach (UzPoint item2 in preview.TopProfile)
				{
					streamGeometryContext.LineTo(S(item2.U, item2.Z), isStroked: true, isSmoothJoin: false);
				}
				streamGeometryContext.LineTo(S(num2, preview.FloorZ), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			Brush brush5 = new SolidColorBrush(Color.FromArgb(34, 154, 163, 178));
			dc.DrawGeometry(brush5, PreviewDrawingUtils.Pen(brush, 0.8), streamGeometry);
			if (!(Math.Abs(preview.BaseZ - preview.FloorZ) <= 1.0))
			{
				dc.DrawLine(PreviewDrawingUtils.Pen(brush, 0.6, DashStyles.Dash), S(num, preview.BaseZ), S(num2, preview.BaseZ));
			}
			Brush b = new SolidColorBrush(Color.FromRgb(216, 110, 78));
			for (int num6 = 0; num6 < preview.StationU.Count; num6++)
			{
				double dlAJ42Kr1lS = preview.StationU[num6];
				double z = preview.TopProfile.OrderBy((UzPoint p) => Math.Abs(p.U - dlAJ42Kr1lS)).First().Z;
				dc.DrawLine(PreviewDrawingUtils.Pen(b, 3.0), S(dlAJ42Kr1lS, preview.FloorZ), S(dlAJ42Kr1lS, z));
				if (!string.IsNullOrEmpty(preview.StationNames[num6]))
				{
					FormattedText formattedText = PreviewDrawingUtils.Text(this, preview.StationNames[num6], 9.5, brush2, bold: true);
					Point val2 = S(dlAJ42Kr1lS, preview.FloorZ);
					dc.DrawEllipse(null, PreviewDrawingUtils.Pen(brush2, 0.8), new Point(val2.X, val2.Y + 13.0), Math.Max(7.0, formattedText.Width / 2.0 + 3.0), 7.0);
					dc.DrawText(formattedText, new Point(val2.X - formattedText.Width / 2.0, val2.Y + 13.0 - formattedText.Height / 2.0));
				}
			}
			foreach (WallOpening opening in preview.Openings)
			{
				bool flag = opening.Index == SelectedOpening;
				Rect rectangle = new Rect(S(opening.U0, opening.Z1), S(opening.U1, opening.Z0));
				Brush brush6 = new SolidColorBrush(flag ? Color.FromArgb(96, byte.MaxValue, 165, 58) : Color.FromArgb(64, 79, 195, 247));
				dc.DrawRectangle(brush6, PreviewDrawingUtils.Pen(flag ? brush4 : brush3, (!flag) ? 0.8 : 1.6), rectangle);
				if (opening.Kind == "RollerShutter" || opening.Kind == "Sliding")
				{
					dc.DrawRectangle(rectangle: new Rect(S(opening.U0, opening.HeaderZ0), S(opening.U1, opening.Z1)), brush: new SolidColorBrush(Color.FromArgb(48, 230, 162, 60)), pen: null);
				}
				Brush brush7 = new SolidColorBrush(Color.FromRgb(240, 80, 80));
				dc.DrawRectangle(brush7, null, new Rect(S(opening.U0 - opening.JambWidth, opening.JambTop), S(opening.U0, opening.JambBottom)));
				dc.DrawRectangle(brush7, null, new Rect(S(opening.U1, opening.JambTop), S(opening.U1 + opening.JambWidth, opening.JambBottom)));
				Brush brush8 = new SolidColorBrush(Color.FromRgb(224, 90, 200));
				dc.DrawRectangle(brush8, null, new Rect(S(opening.U0, opening.HeaderZ1), S(opening.U1, opening.HeaderZ0)));
				if (!double.IsNaN(opening.SillZ0))
				{
					dc.DrawRectangle(brush8, null, new Rect(S(opening.U0, opening.SillZ1), S(opening.U1, opening.SillZ0)));
				}
				string text = string.Format(CultureInfo.InvariantCulture, "C{0} {1:0}×{2:0}", opening.Index + 1, opening.U1 - opening.U0, opening.Z1 - opening.Z0);
				FormattedText formattedText2 = PreviewDrawingUtils.Text(this, text, 9.0, (!flag) ? brush2 : brush4, bold: true);
				if (rectangle.Width > formattedText2.Width + 2.0)
				{
					dc.DrawText(formattedText2, new Point(rectangle.X + (rectangle.Width - formattedText2.Width) / 2.0, rectangle.Y + (rectangle.Height - formattedText2.Height) / 2.0));
				}
			}
			double num7 = Math.Max(2.0, preview.GirtWidth * uyJMJ2JD9RX);
			Brush brush9 = new SolidColorBrush(Color.FromRgb(111, 176, 142));
			Brush brush10 = new SolidColorBrush(Color.FromRgb(240, 208, 96));
			foreach (WallGirtPiece piece in preview.Pieces)
			{
				Brush brush11;
				if (piece.Row == SelectedRow)
				{
					brush11 = brush4;
				}
				else
				{
					brush11 = (preview.OverriddenRows.Contains(piece.Row) ? brush10 : brush9);
				}
				Point val3 = S(piece.U0, piece.Z);
				Point val4 = S(piece.U1, piece.Z);
				dc.DrawRectangle(brush11, null, new Rect(Math.Min(val3.X, val4.X), val3.Y - num7 / 2.0, Math.Abs(val4.X - val3.X), num7));
			}
			Pen pen = PreviewDrawingUtils.Pen(new SolidColorBrush(Color.FromRgb(77, 182, 172)), 0.8, DashStyles.Dot);
			for (int num8 = 0; num8 + 1 < preview.SagRods.Count; num8 += 2)
			{
				dc.DrawLine(pen, S(preview.SagRods[num8].U, preview.SagRods[num8].Z), S(preview.SagRods[num8 + 1].U, preview.SagRods[num8 + 1].Z));
			}
			double x = val.X - 10.0;
			List<double> list = new List<double> { preview.BaseZ };
			list.AddRange(preview.RowZ);
			double item = ((!preview.IsGable) ? preview.TopProfile.Min((UzPoint p) => p.Z) : preview.TopProfile.Min((UzPoint p) => p.Z));
			if (!preview.IsGable)
			{
				list.Add(item);
			}
			for (int num9 = 0; num9 + 1 < list.Count; num9++)
			{
				string text2;
				if (num9 != 0)
				{
					text2 = ((!preview.IsGable && num9 == list.Count - 2) ? "e2" : string.Empty);
				}
				else
				{
					text2 = "e1";
				}
				bool flag2 = num9 - 1 == SelectedRow || num9 == SelectedRow;
				DimV(dc, x, Gb6MJIviQgQ - list[num9] * uyJMJ2JD9RX, Gb6MJIviQgQ - list[num9 + 1] * uyJMJ2JD9RX, list[num9 + 1] - list[num9], (flag2 && text2.Length == 0) ? brush4 : brush3, text2);
			}
		}
		else
		{
			dc.DrawText(PreviewDrawingUtils.Text(this, "Chưa có mặt tường để vẽ", 11.0, brush), new Point(8.0, 8.0));
		}
	}

	private void DimV(DrawingContext dc, double x, double ya, double yb, double value, Brush b, string tag)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		Pen pen = PreviewDrawingUtils.Pen(b, 0.8);
		dc.DrawLine(pen, new Point(x, ya), new Point(x, yb));
		dc.DrawLine(pen, new Point(x - 3.0, ya), new Point(x + 3.0, ya));
		dc.DrawLine(pen, new Point(x - 3.0, yb), new Point(x + 3.0, yb));
		bool flag = tag.Length > 0;
		if (Math.Abs(ya - yb) >= 9.0 || flag)
		{
			FormattedText formattedText = PreviewDrawingUtils.Text(this, ((!flag) ? string.Empty : (tag + "=")) + value.ToString("0", CultureInfo.InvariantCulture), 8.5, b, flag);
			double num = (ya + yb) / 2.0 - formattedText.Height / 2.0;
			if ((Math.Abs(ya - yb) < formattedText.Height) & flag)
			{
				num = ((tag == "e1") ? (Math.Max(ya, yb) - 2.0) : (Math.Min(ya, yb) - formattedText.Height + 2.0));
			}
			dc.DrawText(formattedText, new Point(x - formattedText.Width - 4.0, num));
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseLeftButtonDown(e);
		WallGirtPreviewData preview = Preview;
		if (preview == null)
		{
			return;
		}
		Point position = e.GetPosition(this);
		foreach (WallOpening opening in preview.Openings)
		{
			Rect val = new Rect(S(opening.U0 - opening.JambWidth, opening.HeaderZ1), S(opening.U1 + opening.JambWidth, opening.Z0));
			if (val.Contains(position))
			{
				SelectedOpening = opening.Index;
				e.Handled = true;
				return;
			}
		}
		int selectedRow = -1;
		double num = 7.0;
		for (int i = 0; i < preview.RowZ.Count; i++)
		{
			double num2 = Math.Abs(Gb6MJIviQgQ - preview.RowZ[i] * uyJMJ2JD9RX - position.Y);
			if (!(num2 >= num))
			{
				num = num2;
				selectedRow = i;
			}
		}
		SelectedRow = selectedRow;
		e.Handled = true;
	}

	static WallElevationPreviewCanvas()
	{
		Xs2MJrDY9n7 = DependencyProperty.Register("Preview", typeof(WallGirtPreviewData), typeof(WallElevationPreviewCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, FrameworkPropertyMetadataOptions.AffectsRender));
		p4yMJX4tucx = DependencyProperty.Register("SelectedRow", typeof(int), typeof(WallElevationPreviewCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)(-1), FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
		ShVMJ06Vxbh = DependencyProperty.Register("SelectedOpening", typeof(int), typeof(WallElevationPreviewCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)(-1), FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
	}

	internal static bool f2OrvPQ8eFqfdophr3Iy()
	{
		return eBRofLQ8iO1Mslbne8Mt == null;
	}
}
