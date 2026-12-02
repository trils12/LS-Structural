using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public sealed class BracingPreviewCanvas : FrameworkElement
{
	public static readonly DependencyProperty kdEMJmr3DBC;

	public static readonly DependencyProperty mU7MJjroxG4;

	private double B4RMJN7CYlH = 1.0;

	private double CwMMJcLIobA;

	private Rect hyeMJTvlJK9;

	private Rect CWJMJ3oPeJS;

	private Rect SvcMJZiP9Uu;

	internal static object? BugvuAQ8n5va1C0VwIyr;

	public BracingPreviewData? Preview
	{
		get
		{
			return (BracingPreviewData)((DependencyObject)this).GetValue(kdEMJmr3DBC);
		}
		set
		{
			((DependencyObject)this).SetValue(kdEMJmr3DBC, (object)value);
		}
	}

	public ICommand? BayToggleCommand
	{
		get
		{
			return (ICommand)((DependencyObject)this).GetValue(mU7MJjroxG4);
		}
		set
		{
			((DependencyObject)this).SetValue(mU7MJjroxG4, (object)value);
		}
	}

	public BracingPreviewCanvas()
	{
		Cursor = Cursors.Hand;
		ToolTip = "Mặt bằng mái (giữa), tường dọc phải (trên), tường dọc trái (dưới). Click vào 1 khoảng để bật / tắt giằng khoảng đó.";
	}

	private double wTwMJMvCr5U(double double_2)
	{
		return CwMMJcLIobA + double_2 * B4RMJN7CYlH;
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0655: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0959: Unknown result type (might be due to invalid IL or missing references)
		//IL_096f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = ActualWidth;
		double actualHeight = ActualHeight;
		dc.DrawRectangle(PreviewDrawingUtils.RsxMDP6urqJ(this, "InputBgBrush", Color.FromRgb(26, 30, 39)), null, new Rect(0.0, 0.0, actualWidth, actualHeight));
		Brush brush = PreviewDrawingUtils.RsxMDP6urqJ(this, "TextSecondaryBrush", Color.FromRgb(154, 163, 178));
		Brush brush2 = PreviewDrawingUtils.RsxMDP6urqJ(this, "TextPrimaryBrush", Color.FromRgb(230, 233, 240));
		BracingPreviewData DE9J4BM3neQ = Preview;
		double pSUJ4Gfb2Mb;
		double SW5J4hMICDK;
		if (DE9J4BM3neQ != null && DE9J4BM3neQ.FrameY.Count >= 2)
		{
			dc.DrawText(PreviewDrawingUtils.Text(this, "HỆ GIẰNG · " + DE9J4BM3neQ.Summary, 10.0, brush2, bold: true), new Point(6.0, 3.0));
			double num = DE9J4BM3neQ.FrameY.First();
			double num2 = DE9J4BM3neQ.FrameY.Last();
			double num3 = 30.0;
			double num4 = 12.0;
			double num5 = 22.0;
			double num6 = 22.0;
			double num7 = actualHeight - num5 - num6;
			SvcMJZiP9Uu = new Rect(num3, num5, actualWidth - num3 - num4, num7 * 0.22);
			hyeMJTvlJK9 = new Rect(num3, SvcMJZiP9Uu.Bottom + 8.0, actualWidth - num3 - num4, num7 * 0.56 - 16.0);
			CWJMJ3oPeJS = new Rect(num3, hyeMJTvlJK9.Bottom + 8.0, actualWidth - num3 - num4, num7 * 0.22);
			B4RMJN7CYlH = hyeMJTvlJK9.Width / Math.Max(1.0, num2 - num);
			CwMMJcLIobA = hyeMJTvlJK9.X - num * B4RMJN7CYlH;
			pSUJ4Gfb2Mb = hyeMJTvlJK9.Height / Math.Max(1.0, DE9J4BM3neQ.XMax - DE9J4BM3neQ.XMin);
			SW5J4hMICDK = Math.Max(1000.0, DE9J4BM3neQ.WallTopZ);
			Brush brush3 = new SolidColorBrush(Color.FromArgb(56, byte.MaxValue, 165, 58));
			Brush b = new SolidColorBrush(Color.FromRgb(216, 110, 78));
			Brush b2 = new SolidColorBrush(Color.FromRgb(90, 155, 216));
			Brush b3 = new SolidColorBrush(Color.FromRgb(230, 162, 60));
			Rect[] array;
			foreach (int bracedBay in DE9J4BM3neQ.BracedBays)
			{
				if (bracedBay + 1 < DE9J4BM3neQ.FrameY.Count)
				{
					double num8 = wTwMJMvCr5U(DE9J4BM3neQ.FrameY[bracedBay]);
					double num9 = wTwMJMvCr5U(DE9J4BM3neQ.FrameY[bracedBay + 1]);
					array = new Rect[3] { SvcMJZiP9Uu, hyeMJTvlJK9, CWJMJ3oPeJS };
					for (int i = 0; i < array.Length; i++)
					{
						Rect val = array[i];
						dc.DrawRectangle(brush3, null, new Rect(num8, val.Y, num9 - num8, val.Height));
					}
				}
			}
			Pen pen = PreviewDrawingUtils.Pen(brush, 0.8);
			dc.DrawRectangle(null, pen, hyeMJTvlJK9);
			dc.DrawLine(PreviewDrawingUtils.Pen(brush, 0.6, DashStyles.Dash), N1QMJ9Z02KI(num, DE9J4BM3neQ.XRidge), N1QMJ9Z02KI(num2, DE9J4BM3neQ.XRidge));
			foreach (double item in DE9J4BM3neQ.PurlinX)
			{
				dc.DrawLine(PreviewDrawingUtils.Pen(new SolidColorBrush(Color.FromArgb(80, 111, 176, 142)), 0.6), N1QMJ9Z02KI(num, item), N1QMJ9Z02KI(num2, item));
			}
			array = new Rect[2] { CWJMJ3oPeJS, SvcMJZiP9Uu };
			for (int i = 0; i < array.Length; i++)
			{
				Rect val2 = array[i];
				dc.DrawLine(pen, new Point(val2.X, val2.Bottom), new Point(val2.Right, val2.Bottom));
			}
			for (int j = 0; j < DE9J4BM3neQ.FrameY.Count; j++)
			{
				double num10 = wTwMJMvCr5U(DE9J4BM3neQ.FrameY[j]);
				dc.DrawLine(PreviewDrawingUtils.Pen(b, 1.4), new Point(num10, hyeMJTvlJK9.Y), new Point(num10, hyeMJTvlJK9.Bottom));
				array = new Rect[2] { CWJMJ3oPeJS, SvcMJZiP9Uu };
				for (int i = 0; i < array.Length; i++)
				{
					Rect rect_ = array[i];
					dc.DrawLine(PreviewDrawingUtils.Pen(b, 2.0), new Point(num10, rect_.Bottom), yEjMJxaqqis(rect_, DE9J4BM3neQ.FrameY[j], SW5J4hMICDK));
				}
				FormattedText formattedText = PreviewDrawingUtils.Text(this, DE9J4BM3neQ.FrameNames[j], 9.0, brush2, bold: true);
				dc.DrawEllipse(null, PreviewDrawingUtils.Pen(brush2, 0.8), new Point(num10, actualHeight - 10.0), Math.Max(7.0, formattedText.Width / 2.0 + 3.0), 7.0);
				dc.DrawText(formattedText, new Point(num10 - formattedText.Width / 2.0, actualHeight - 10.0 - formattedText.Height / 2.0));
			}
			FormattedText formattedText2 = PreviewDrawingUtils.Text(this, "Tường phải", 8.5, brush);
			FormattedText formattedText3 = PreviewDrawingUtils.Text(this, "Tường trái", 8.5, brush);
			FormattedText formattedText4 = PreviewDrawingUtils.Text(this, "Mái", 8.5, brush);
			dc.PushTransform(new RotateTransform(-90.0));
			dc.DrawText(formattedText2, new Point(0.0 - SvcMJZiP9Uu.Bottom, 4.0));
			dc.DrawText(formattedText4, new Point(0.0 - (hyeMJTvlJK9.Y + hyeMJTvlJK9.Height / 2.0 + formattedText4.Width / 2.0), 4.0));
			dc.DrawText(formattedText3, new Point(0.0 - CWJMJ3oPeJS.Bottom, 4.0));
			dc.Pop();
			foreach (BracingLine roofLine in DE9J4BM3neQ.RoofLines)
			{
				Pen pen2 = ((roofLine.Kind == "strut") ? PreviewDrawingUtils.Pen(b3, 1.6) : PreviewDrawingUtils.Pen(b2, 1.1));
				dc.DrawLine(pen2, N1QMJ9Z02KI(roofLine.X0, roofLine.Y0), N1QMJ9Z02KI(roofLine.X1, roofLine.Y1));
			}
			(Rect, List<BracingLine>)[] array2 = new (Rect, List<BracingLine>)[2]
			{
				(CWJMJ3oPeJS, DE9J4BM3neQ.WallALines),
				(SvcMJZiP9Uu, DE9J4BM3neQ.WallBLines)
			};
			for (int i = 0; i < array2.Length; i++)
			{
				(Rect, List<BracingLine>) tuple = array2[i];
				var (rect_2, _) = tuple;
				foreach (BracingLine item2 in tuple.Item2)
				{
					Pen pen3 = ((!(item2.Kind == "strut")) ? PreviewDrawingUtils.Pen(b2, 1.1) : PreviewDrawingUtils.Pen(b3, 1.6));
					dc.DrawLine(pen3, yEjMJxaqqis(rect_2, item2.X0, item2.Y0), yEjMJxaqqis(rect_2, item2.X1, item2.Y1));
				}
			}
		}
		else
		{
			dc.DrawText(PreviewDrawingUtils.Text(this, "Chưa có khung để bố trí giằng", 11.0, brush), new Point(8.0, 8.0));
		}
		Point N1QMJ9Z02KI(double double_2, double double_3)
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			return new Point(wTwMJMvCr5U(double_2), hyeMJTvlJK9.Bottom - (double_3 - DE9J4BM3neQ.XMin) * pSUJ4Gfb2Mb);
		}
		Point yEjMJxaqqis(Rect val3, double double_2, double double_3)
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			return new Point(wTwMJMvCr5U(double_2), val3.Bottom - Math.Max(0.0, double_3) / SW5J4hMICDK * val3.Height);
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseLeftButtonDown(e);
		BracingPreviewData preview = Preview;
		if (preview == null)
		{
			return;
		}
		Point position = e.GetPosition(this);
		if (!(position.Y >= SvcMJZiP9Uu.Y) || !(position.Y <= CWJMJ3oPeJS.Bottom))
		{
			return;
		}
		int num = 0;
		while (true)
		{
			if (num + 1 < preview.FrameY.Count)
			{
				if (!(position.X < wTwMJMvCr5U(preview.FrameY[num])) && !(position.X > wTwMJMvCr5U(preview.FrameY[num + 1])))
				{
					break;
				}
				num++;
				continue;
			}
			return;
		}
		ICommand? bayToggleCommand = BayToggleCommand;
		if (bayToggleCommand != null && bayToggleCommand.CanExecute(num))
		{
			BayToggleCommand.Execute(num);
		}
		e.Handled = true;
	}

	static BracingPreviewCanvas()
	{
		kdEMJmr3DBC = DependencyProperty.Register("Preview", typeof(BracingPreviewData), typeof(BracingPreviewCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, FrameworkPropertyMetadataOptions.AffectsRender));
		mU7MJjroxG4 = DependencyProperty.Register("BayToggleCommand", typeof(ICommand), typeof(BracingPreviewCanvas));
	}

	internal static bool LPBZnWQ8sY3FLAE2TdDy()
	{
		return BugvuAQ8n5va1C0VwIyr == null;
	}
}
