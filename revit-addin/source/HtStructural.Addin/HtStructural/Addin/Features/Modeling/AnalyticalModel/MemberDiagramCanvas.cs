using System;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class MemberDiagramCanvas : FrameworkElement
{
	public static readonly DependencyProperty kcPcbNsdqu3;

	[CompilerGenerated]
	private string XiRcbcm4Xxo = "Moment";

	[CompilerGenerated]
	private string UfKcbT6Jdnb = "Moment M3";

	[CompilerGenerated]
	private string bsicb3Bk4xS = "kNm";

	[CompilerGenerated]
	private bool Gt9cbZSsLVi;

	private readonly Typeface yS5cbPvwNnC = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

	private readonly Typeface PnGcbRaxJoC = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);

	private bool sodcbJXCoYZ;

	internal static object XPFdRP6tafr6d51IfYjF;

	public HtMemberDiagramViewModel? ViewModel
	{
		get
		{
			return (HtMemberDiagramViewModel)((DependencyObject)this).GetValue(kcPcbNsdqu3);
		}
		set
		{
			((DependencyObject)this).SetValue(kcPcbNsdqu3, (object)value);
		}
	}

	public string DiagramType
	{
		[CompilerGenerated]
		get
		{
			return XiRcbcm4Xxo;
		}
		[CompilerGenerated]
		set
		{
			XiRcbcm4Xxo = value;
		}
	}

	public string DiagramTitle
	{
		[CompilerGenerated]
		get
		{
			return UfKcbT6Jdnb;
		}
		[CompilerGenerated]
		set
		{
			UfKcbT6Jdnb = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return bsicb3Bk4xS;
		}
		[CompilerGenerated]
		set
		{
			bsicb3Bk4xS = value;
		}
	}

	public bool IsVerticalOrientation
	{
		[CompilerGenerated]
		get
		{
			return Gt9cbZSsLVi;
		}
		[CompilerGenerated]
		set
		{
			Gt9cbZSsLVi = value;
		}
	}

	private static void MNVcbCwouQ1(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is MemberDiagramCanvas memberDiagramCanvas2)
		{
			if (e.OldValue is HtMemberDiagramViewModel htMemberDiagramViewModel2)
			{
				htMemberDiagramViewModel2.RequestRedraw -= memberDiagramCanvas2.InvalidateVisual;
			}
			if (e.NewValue is HtMemberDiagramViewModel htMemberDiagramViewModel3)
			{
				htMemberDiagramViewModel3.RequestRedraw += memberDiagramCanvas2.InvalidateVisual;
			}
			memberDiagramCanvas2.InvalidateVisual();
		}
	}

	public MemberDiagramCanvas()
	{
		ClipToBounds = true;
		Focusable = true;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			InvalidateVisual();
		};
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			InvalidateVisual();
		};
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		if (e.ChangedButton == MouseButton.Left)
		{
			sodcbJXCoYZ = true;
			CaptureMouse();
			AHkcbij1kQa(e.GetPosition(this));
			e.Handled = true;
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		if (sodcbJXCoYZ || e.LeftButton == MouseButtonState.Pressed)
		{
			AHkcbij1kQa(e.GetPosition(this));
			e.Handled = true;
		}
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		base.OnMouseUp(e);
		if (sodcbJXCoYZ && e.ChangedButton == MouseButton.Left)
		{
			sodcbJXCoYZ = false;
			ReleaseMouseCapture();
			e.Handled = true;
		}
	}

	private void AHkcbij1kQa(Point point_0)
	{
		if (ViewModel == null || !(ViewModel.Length > 0.0001))
		{
			return;
		}
		if (!IsVerticalOrientation && !ViewModel.IsColumn)
		{
			double num = 60.0;
			double num2 = 40.0;
			double num3 = ActualWidth - num - num2;
			if (num3 > 1.0)
			{
				double currentX = (point_0.X - num) / num3 * ViewModel.Length;
				ViewModel.CurrentX = currentX;
			}
			return;
		}
		double num4 = 36.0;
		double num5 = 30.0;
		double num6 = ActualHeight - num4 - num5;
		if (!(num6 <= 1.0))
		{
			double val = (ActualHeight - num5 - point_0.Y) / num6;
			val = Math.Max(0.0, Math.Min(1.0, val));
			ViewModel.CurrentX = val * ViewModel.Length;
		}
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		base.OnRender(dc);
		double actualWidth = ActualWidth;
		double actualHeight = ActualHeight;
		if (!(actualWidth > 10.0) || !(actualHeight > 10.0))
		{
			return;
		}
		dc.DrawRoundedRectangle(rectangle: new Rect(0.0, 0.0, actualWidth, actualHeight), brush: new SolidColorBrush(Color.FromRgb(7, 11, 18)), pen: new Pen(new SolidColorBrush(Color.FromRgb(26, 38, 60)), 1.0), radiusX: 4.0, radiusY: 4.0);
		if (ViewModel != null)
		{
			if (IsVerticalOrientation || ViewModel.IsColumn)
			{
				H62cbedrobD(dc, actualWidth, actualHeight);
			}
			else
			{
				LOTcbl2KPJY(dc, actualWidth, actualHeight);
			}
		}
	}

	private void H62cbedrobD(DrawingContext drawingContext_0, double double_0, double double_1)
	{
		//IL_0d8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1012: Unknown result type (might be due to invalid IL or missing references)
		//IL_1050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0838: Unknown result type (might be due to invalid IL or missing references)
		//IL_083d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_087a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1327: Unknown result type (might be due to invalid IL or missing references)
		//IL_1352: Unknown result type (might be due to invalid IL or missing references)
		//IL_1372: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		double num = 38.0;
		double num2 = 38.0;
		double num3 = 36.0;
		double num4 = 30.0;
		double num5 = Math.Max(10.0, double_0 - num - num2);
		double QLfGEJdb3qo = Math.Max(10.0, double_1 - num3 - num4);
		double hMZGERAfD7m = Math.Max(0.1, ViewModel.Length);
		double topBeamH = ViewModel.TopBeamH;
		double clearHeight = ViewModel.ClearHeight;
		double SMOGEDrlx07 = num + num5 / 2.0;
		double zLBGEPN21Lb = double_1 - num4;
		double num6 = num3;
		double num7 = zLBGEPN21Lb - clearHeight / hMZGERAfD7m * QLfGEJdb3qo;
		if (!(topBeamH <= 0.01))
		{
			double num8 = Math.Max(10.0, num7 - num6);
			Rect rectangle = new Rect(SMOGEDrlx07 - num5 * 0.44, num6, num5 * 0.88, num8);
			Brush brush = new SolidColorBrush(Color.FromArgb(170, 22, 34, 53));
			Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(160, 56, 189, 248)), 1.0)
			{
				DashStyle = DashStyles.Dash
			};
			drawingContext_0.DrawRoundedRectangle(brush, pen, rectangle, 3.0, 3.0);
			FormattedText formattedText = new FormattedText($"DẦM SÀN (H={topBeamH * 1000.0:F0}mm)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, yS5cbPvwNnC, 8.5, new SolidColorBrush(Color.FromRgb(148, 163, 184)), 1.0);
			drawingContext_0.DrawText(formattedText, new Point(SMOGEDrlx07 - formattedText.Width / 2.0, num6 + (num8 - formattedText.Height) / 2.0));
			Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.2)
			{
				DashStyle = DashStyles.Dash
			};
			drawingContext_0.DrawLine(pen2, new Point(SMOGEDrlx07 - num5 * 0.48, num7), new Point(SMOGEDrlx07 + num5 * 0.48, num7));
			FormattedText formattedText2 = new FormattedText($"Mép dầm: {clearHeight:F2}m", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, PnGcbRaxJoC, 8.0, new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.0);
			Rect rectangle2 = new Rect(double_0 - num2 - formattedText2.Width - 4.0, num7 - formattedText2.Height / 2.0 - 1.0, formattedText2.Width + 6.0, formattedText2.Height + 2.0);
			drawingContext_0.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), null, rectangle2, 2.0, 2.0);
			drawingContext_0.DrawText(formattedText2, new Point(rectangle2.X + 3.0, rectangle2.Y + 1.0));
		}
		int num9 = 50;
		double[] array = new double[51];
		double[] array2 = new double[51];
		double num10 = 0.0;
		double num11 = 0.0;
		for (int i = 0; i <= num9; i++)
		{
			double double_2 = (array[i] = (double)i * clearHeight / (double)num9);
			double num12 = 0.0;
			ref double reference = ref array2[i];
			double num13;
			if (DiagramType == "Axial")
			{
				num13 = ViewModel.ipNc3UFaQAY(double_2);
			}
			else if (DiagramType == "Shear")
			{
				num13 = ViewModel.m0Jc3iSfvIn(double_2);
			}
			else if (DiagramType == "MomentMx")
			{
				num13 = ViewModel.Sf6c3Lk0KID(double_2);
			}
			else
			{
				num13 = ((DiagramType == "MomentMy") ? ViewModel.QaIc3CPRMc4(double_2) : ViewModel.APXc3e0fGuK(double_2));
			}
			num12 = (reference = num13);
			if (i == 0)
			{
				num10 = num12;
				num11 = num12;
				continue;
			}
			if (num12 > num10)
			{
				num10 = num12;
			}
			if (num12 < num11)
			{
				num11 = num12;
			}
		}
		double num14 = Math.Max(Math.Abs(num10), Math.Abs(num11));
		if (!(num14 >= 0.0001))
		{
			num14 = 1.0;
		}
		double VZEGEbmlv2e = num5 * 0.38 / num14;
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(160, 100, 116, 139)), 1.0)
		{
			DashStyle = DashStyles.Dash
		};
		drawingContext_0.DrawLine(pen3, new Point(SMOGEDrlx07, zLBGEPN21Lb), new Point(SMOGEDrlx07, num6));
		Brush brush2 = new SolidColorBrush(Color.FromArgb(85, 250, 204, 21));
		Brush brush3 = new SolidColorBrush(Color.FromArgb(90, 239, 68, 68));
		Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.5);
		Pen pen5 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.5);
		for (int j = 0; j < num9; j++)
		{
			double num15 = array[j];
			double num16 = array[j + 1];
			double num17 = array2[j];
			double num18 = array2[j + 1];
			Point startPoint = new Point(SMOGEDrlx07, zLBGEPN21Lb - num15 / hMZGERAfD7m * QLfGEJdb3qo);
			Point point = new Point(SMOGEDrlx07, zLBGEPN21Lb - num16 / hMZGERAfD7m * QLfGEJdb3qo);
			Point point2 = ExZcbxYM2XF(num15, num17);
			Point point3 = ExZcbxYM2XF(num16, num18);
			if (num17 < 0.0 || !(num18 >= 0.0))
			{
				if (num17 > 0.0 || !(num18 <= 0.0))
				{
					double num19 = num18 - num17;
					double val = ((!(Math.Abs(num19) <= 1E-09)) ? ((0.0 - num17) / num19) : 0.5);
					val = Math.Max(0.0, Math.Min(1.0, val));
					double num20 = num15 + val * (num16 - num15);
					Point val2 = new Point(SMOGEDrlx07, zLBGEPN21Lb - num20 / hMZGERAfD7m * QLfGEJdb3qo);
					StreamGeometry streamGeometry = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
					{
						streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
						streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
						streamGeometryContext.LineTo(val2, isStroked: true, isSmoothJoin: false);
					}
					((Freezable)streamGeometry).Freeze();
					drawingContext_0.DrawGeometry((num17 < 0.0) ? brush3 : brush2, (num17 < 0.0) ? pen5 : pen4, streamGeometry);
					StreamGeometry streamGeometry2 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
					{
						streamGeometryContext2.BeginFigure(val2, isFilled: true, isClosed: true);
						streamGeometryContext2.LineTo(point3, isStroked: true, isSmoothJoin: false);
						streamGeometryContext2.LineTo(point, isStroked: true, isSmoothJoin: false);
					}
					((Freezable)streamGeometry2).Freeze();
					drawingContext_0.DrawGeometry((num18 < 0.0) ? brush3 : brush2, (num18 < 0.0) ? pen5 : pen4, streamGeometry2);
				}
				else
				{
					StreamGeometry streamGeometry3 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
					{
						streamGeometryContext3.BeginFigure(startPoint, isFilled: true, isClosed: true);
						streamGeometryContext3.LineTo(point2, isStroked: true, isSmoothJoin: false);
						streamGeometryContext3.LineTo(point3, isStroked: true, isSmoothJoin: false);
						streamGeometryContext3.LineTo(point, isStroked: true, isSmoothJoin: false);
					}
					((Freezable)streamGeometry3).Freeze();
					drawingContext_0.DrawGeometry(brush3, pen5, streamGeometry3);
				}
			}
			else
			{
				StreamGeometry streamGeometry4 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext4 = streamGeometry4.Open())
				{
					streamGeometryContext4.BeginFigure(startPoint, isFilled: true, isClosed: true);
					streamGeometryContext4.LineTo(point2, isStroked: true, isSmoothJoin: false);
					streamGeometryContext4.LineTo(point3, isStroked: true, isSmoothJoin: false);
					streamGeometryContext4.LineTo(point, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry4).Freeze();
				drawingContext_0.DrawGeometry(brush2, pen4, streamGeometry4);
			}
		}
		if (topBeamH > 0.01)
		{
			double double_3 = array2.Last();
			double double_4 = ((!(DiagramType == "MomentMy")) ? ViewModel.APXc3e0fGuK(hMZGERAfD7m) : ViewModel.QaIc3CPRMc4(hMZGERAfD7m));
			if (DiagramType == "Axial")
			{
				double_4 = ViewModel.ipNc3UFaQAY(hMZGERAfD7m);
			}
			else if (DiagramType == "Shear")
			{
				double_4 = 0.0;
			}
			Point point4 = ExZcbxYM2XF(clearHeight, double_3);
			Point point5 = ExZcbxYM2XF(hMZGERAfD7m, double_4);
			Pen pen6 = new Pen(new SolidColorBrush(Color.FromArgb(120, 148, 163, 184)), 1.0)
			{
				DashStyle = DashStyles.Dash
			};
			drawingContext_0.DrawLine(pen6, point4, point5);
		}
		string textToFormat = DiagramType switch
		{
			"MomentMy" => "Moment My (Trục 2)", 
			"Axial" => "Lực dọc N (Axial)", 
			"MomentMx" => "Moment Mx (Trục 3)", 
			"Moment" => (!ViewModel.IsMajor) ? "Moment M2" : "Moment M3", 
			"Shear" => (!ViewModel.IsMajor) ? "Lực cắt V3" : "Lực cắt V2", 
			_ => DiagramTitle, 
		} + " (" + Unit + ")";
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		Typeface pnGcbRaxJoC = PnGcbRaxJoC;
		SolidColorBrush foreground;
		if (DiagramType == "Axial")
		{
			foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248));
		}
		else if (DiagramType == "Shear")
		{
			foreground = new SolidColorBrush(Color.FromRgb(245, 158, 11));
		}
		else
		{
			foreground = ((!(DiagramType == "MomentMy")) ? new SolidColorBrush(Color.FromRgb(239, 68, 68)) : new SolidColorBrush(Color.FromRgb(168, 85, 247)));
		}
		FormattedText formattedText3 = new FormattedText(textToFormat, invariantCulture, FlowDirection.LeftToRight, pnGcbRaxJoC, 11.0, foreground, 1.0);
		drawingContext_0.DrawText(formattedText3, new Point(num - 6.0, 6.0));
		FormattedText formattedText4 = new FormattedText(DiagramType switch
		{
			"MomentMy" => $"Đáy: {array2.First():F1} | Mép: {array2.Last():F1} kNm", 
			"Shear" => $"V = {array2.First():F1} kN", 
			"MomentMx" => $"Đáy: {array2.First():F1} | Mép: {array2.Last():F1} kNm", 
			"Axial" => $"{array2.First():F1} kN (Chân) / {array2.Last():F1} kN (Mép)", 
			_ => $"Đáy: {array2.First():F1} | Mép: {array2.Last():F1} kNm", 
		}, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, yS5cbPvwNnC, 9.5, new SolidColorBrush(Color.FromRgb(148, 163, 184)), 1.0);
		drawingContext_0.DrawText(formattedText4, new Point(double_0 - num2 - formattedText4.Width + 6.0, 6.0));
		FormattedText formattedText5 = new FormattedText("Chân: 0.00m", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, yS5cbPvwNnC, 8.5, new SolidColorBrush(Color.FromRgb(100, 116, 139)), 1.0);
		drawingContext_0.DrawText(formattedText5, new Point(num - 6.0, zLBGEPN21Lb + 4.0));
		FormattedText formattedText6 = new FormattedText($"Đỉnh: {hMZGERAfD7m:F2}m", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, yS5cbPvwNnC, 8.5, new SolidColorBrush(Color.FromRgb(100, 116, 139)), 1.0);
		drawingContext_0.DrawText(formattedText6, new Point(num - 6.0, num6 - 14.0));
		double num21 = Math.Max(0.0, Math.Min(hMZGERAfD7m, ViewModel.CurrentX));
		double num22 = DiagramType switch
		{
			"Axial" => ViewModel.ipNc3UFaQAY(num21), 
			"MomentMx" => ViewModel.Sf6c3Lk0KID(num21), 
			"Shear" => ViewModel.m0Jc3iSfvIn(num21), 
			"MomentMy" => ViewModel.QaIc3CPRMc4(num21), 
			_ => ViewModel.APXc3e0fGuK(num21), 
		};
		double num23 = zLBGEPN21Lb - num21 / hMZGERAfD7m * QLfGEJdb3qo;
		Point center = ExZcbxYM2XF(num21, num22);
		Pen pen7 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.2)
		{
			DashStyle = DashStyles.Dash
		};
		drawingContext_0.DrawLine(pen7, new Point(num - 10.0, num23), new Point(double_0 - num2 + 10.0, num23));
		Brush brush4 = ((num22 < 0.0) ? new SolidColorBrush(Color.FromRgb(239, 68, 68)) : new SolidColorBrush(Color.FromRgb(250, 204, 21)));
		drawingContext_0.DrawEllipse(brush4, new Pen(Brushes.White, 1.2), center, 3.5, 3.5);
		FormattedText formattedText7 = new FormattedText($"{num22:F1} {Unit} (z={num21:F2}m)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, PnGcbRaxJoC, 9.0, brush4, 1.0);
		double num24 = Math.Max(num, Math.Min(double_0 - num2 - formattedText7.Width - 6.0, center.X + 8.0));
		double num25 = Math.Max(num3 + 2.0, Math.Min(double_1 - num4 - formattedText7.Height - 4.0, num23 - formattedText7.Height / 2.0));
		drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(num24 - 4.0, num25 - 2.0, formattedText7.Width + 8.0, formattedText7.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(230, 15, 23, 42)), pen: new Pen(brush4, 0.8), radiusX: 3.0, radiusY: 3.0);
		drawingContext_0.DrawText(formattedText7, new Point(num24, num25));
		Point ExZcbxYM2XF(double num27, double num28)
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			double num26 = zLBGEPN21Lb - num27 / hMZGERAfD7m * QLfGEJdb3qo;
			return new Point(SMOGEDrlx07 + num28 * VZEGEbmlv2e, num26);
		}
	}

	private void LOTcbl2KPJY(DrawingContext drawingContext_0, double double_0, double double_1)
	{
		//IL_1299: Unknown result type (might be due to invalid IL or missing references)
		//IL_129e: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1100: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_111d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0996: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0778: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_0957: Unknown result type (might be due to invalid IL or missing references)
		//IL_097c: Unknown result type (might be due to invalid IL or missing references)
		double xI3GEviPInj = 60.0;
		double ss2GEf4eTHe = 40.0;
		double JIjGEre04GI = 24.0;
		double num = 22.0;
		double u9jGEGLdY6L = Math.Max(10.0, double_0 - xI3GEviPInj - ss2GEf4eTHe);
		double ORpGEXYSMEE = Math.Max(10.0, double_1 - JIjGEre04GI - num);
		double r7tGEBswTNr = Math.Max(0.1, ViewModel.Length);
		double num2 = 1.0;
		double num3 = -1.0;
		int num4 = 60;
		double[] array = new double[61];
		double[] array2 = new double[61];
		for (int i = 0; i <= num4; i++)
		{
			double double_2 = (array[i] = (double)i * r7tGEBswTNr / (double)num4);
			double num5 = 0.0;
			ref double reference = ref array2[i];
			double num6;
			if (DiagramType == "Shear")
			{
				num6 = (ViewModel.IsBeam ? ViewModel.Nvhc3VeRC1T(double_2) : ViewModel.m0Jc3iSfvIn(double_2));
			}
			else if (DiagramType == "Axial")
			{
				num6 = (ViewModel.IsBeam ? ViewModel.SlSc3saK5Bi(double_2) : ViewModel.ipNc3UFaQAY(double_2));
			}
			else if (DiagramType == "MomentMx")
			{
				num6 = (ViewModel.IsBeam ? ViewModel.PQ2c3nu9ycm(double_2) : ViewModel.Sf6c3Lk0KID(double_2));
			}
			else if (DiagramType == "MomentMy")
			{
				num6 = (ViewModel.IsBeam ? ViewModel.PQ2c3nu9ycm(double_2) : ViewModel.QaIc3CPRMc4(double_2));
			}
			else if (DiagramType == "Moment")
			{
				num6 = ((!ViewModel.IsBeam) ? ViewModel.APXc3e0fGuK(double_2) : ViewModel.PQ2c3nu9ycm(double_2));
			}
			else
			{
				num6 = (ViewModel.IsBeam ? ViewModel.fSgc3HxEbl6(double_2) : ViewModel.IkRc3lGP04L(double_2));
			}
			num5 = (reference = num6);
			if (i != 0)
			{
				if (!(num5 <= num2))
				{
					num2 = num5;
				}
				if (!(num5 >= num3))
				{
					num3 = num5;
				}
			}
			else
			{
				num2 = num5;
				num3 = num5;
			}
		}
		double num7 = Math.Max(Math.Abs(num2), Math.Abs(num3));
		if (!(num7 >= 0.0001))
		{
			num7 = 1.0;
		}
		double rIZGE68J1pM = Math.Max(num2, 0.0) + num7 * 0.15;
		double f9WGEwCQeNa = Math.Min(num3, 0.0) - num7 * 0.15;
		double mGUGEQWdUOH = rIZGE68J1pM - f9WGEwCQeNa;
		if (!(mGUGEQWdUOH >= 0.0001))
		{
			mGUGEQWdUOH = 2.0;
		}
		Point val = WqZcbmo3Ci8(0.0, 0.0);
		Point val2 = WqZcbmo3Ci8(r7tGEBswTNr, 0.0);
		Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(160, 100, 116, 139)), 1.0)
		{
			DashStyle = DashStyles.Dash
		};
		drawingContext_0.DrawLine(pen, val, val2);
		Brush brush = new SolidColorBrush(Color.FromArgb(85, 250, 204, 21));
		Brush brush2 = new SolidColorBrush(Color.FromArgb(90, 239, 68, 68));
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.5);
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.5);
		Brush brush3 = new SolidColorBrush(Color.FromArgb(60, 56, 189, 248));
		Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.5);
		if (DiagramType == "Deflection")
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(val, isFilled: true, isClosed: true);
				for (int j = 0; j <= num4; j++)
				{
					streamGeometryContext.LineTo(WqZcbmo3Ci8(array[j], array2[j]), isStroked: true, isSmoothJoin: false);
				}
				streamGeometryContext.LineTo(val2, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(brush3, pen4, streamGeometry);
		}
		else
		{
			for (int k = 0; k < num4; k++)
			{
				double num8 = array[k];
				double num9 = array[k + 1];
				double num10 = array2[k];
				double num11 = array2[k + 1];
				Point startPoint = WqZcbmo3Ci8(num8, 0.0);
				Point point = WqZcbmo3Ci8(num9, 0.0);
				Point point2 = WqZcbmo3Ci8(num8, num10);
				Point point3 = WqZcbmo3Ci8(num9, num11);
				if (num10 < 0.0 || !(num11 >= 0.0))
				{
					if (num10 > 0.0 || !(num11 <= 0.0))
					{
						double num12 = num11 - num10;
						double val3 = ((Math.Abs(num12) <= 1E-09) ? 0.5 : ((0.0 - num10) / num12));
						val3 = Math.Max(0.0, Math.Min(1.0, val3));
						double double_3 = num8 + val3 * (num9 - num8);
						Point val4 = WqZcbmo3Ci8(double_3, 0.0);
						StreamGeometry streamGeometry2 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
						{
							streamGeometryContext2.BeginFigure(startPoint, isFilled: true, isClosed: true);
							streamGeometryContext2.LineTo(point2, isStroked: true, isSmoothJoin: false);
							streamGeometryContext2.LineTo(val4, isStroked: true, isSmoothJoin: false);
						}
						((Freezable)streamGeometry2).Freeze();
						drawingContext_0.DrawGeometry((num10 < 0.0) ? brush2 : brush, (num10 < 0.0) ? pen3 : pen2, streamGeometry2);
						StreamGeometry streamGeometry3 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
						{
							streamGeometryContext3.BeginFigure(val4, isFilled: true, isClosed: true);
							streamGeometryContext3.LineTo(point3, isStroked: true, isSmoothJoin: false);
							streamGeometryContext3.LineTo(point, isStroked: true, isSmoothJoin: false);
						}
						((Freezable)streamGeometry3).Freeze();
						drawingContext_0.DrawGeometry((num11 < 0.0) ? brush2 : brush, (num11 < 0.0) ? pen3 : pen2, streamGeometry3);
					}
					else
					{
						StreamGeometry streamGeometry4 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext4 = streamGeometry4.Open())
						{
							streamGeometryContext4.BeginFigure(startPoint, isFilled: true, isClosed: true);
							streamGeometryContext4.LineTo(point2, isStroked: true, isSmoothJoin: false);
							streamGeometryContext4.LineTo(point3, isStroked: true, isSmoothJoin: false);
							streamGeometryContext4.LineTo(point, isStroked: true, isSmoothJoin: false);
						}
						((Freezable)streamGeometry4).Freeze();
						drawingContext_0.DrawGeometry(brush2, pen3, streamGeometry4);
					}
				}
				else
				{
					StreamGeometry streamGeometry5 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext5 = streamGeometry5.Open())
					{
						streamGeometryContext5.BeginFigure(startPoint, isFilled: true, isClosed: true);
						streamGeometryContext5.LineTo(point2, isStroked: true, isSmoothJoin: false);
						streamGeometryContext5.LineTo(point3, isStroked: true, isSmoothJoin: false);
						streamGeometryContext5.LineTo(point, isStroked: true, isSmoothJoin: false);
					}
					((Freezable)streamGeometry5).Freeze();
					drawingContext_0.DrawGeometry(brush, pen2, streamGeometry5);
				}
			}
		}
		string textToFormat = DiagramType switch
		{
			"MomentMx" => "Moment Mx (3-Axis)", 
			"MomentMy" => "Moment My (2-Axis)", 
			"Axial" => "Axial Force N", 
			"Moment" => (!ViewModel.IsMajor) ? "Moment M2" : "Moment M3", 
			"Shear" => ViewModel.IsMajor ? "Shear V2" : "Shear V3", 
			_ => "Deflection (Down +)", 
		} + " (" + Unit + ")";
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		Typeface pnGcbRaxJoC = PnGcbRaxJoC;
		SolidColorBrush foreground;
		if (DiagramType == "Deflection")
		{
			foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248));
		}
		else if (DiagramType == "Shear")
		{
			foreground = new SolidColorBrush(Color.FromRgb(245, 158, 11));
		}
		else if (DiagramType == "Axial")
		{
			foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248));
		}
		else
		{
			foreground = ((DiagramType == "MomentMy") ? new SolidColorBrush(Color.FromRgb(168, 85, 247)) : new SolidColorBrush(Color.FromRgb(239, 68, 68)));
		}
		FormattedText formattedText = new FormattedText(textToFormat, invariantCulture, FlowDirection.LeftToRight, pnGcbRaxJoC, 11.0, foreground, 1.0);
		drawingContext_0.DrawText(formattedText, new Point(xI3GEviPInj, 4.0));
		FormattedText formattedText2 = new FormattedText(DiagramType switch
		{
			"Shear" => (ViewModel.HasEndOffsets && !string.IsNullOrEmpty(ViewModel.FaceVText)) ? (ViewModel.MaxVText + "  |  " + ViewModel.FaceVText) : ViewModel.MaxVText, 
			"MomentMx" => ViewModel.MaxMxText, 
			"MomentMy" => ViewModel.MaxMyText, 
			"Moment" => (ViewModel.HasEndOffsets && !string.IsNullOrEmpty(ViewModel.FaceMText)) ? (ViewModel.MaxMText + "  |  " + ViewModel.FaceMText) : ViewModel.MaxMText, 
			"Axial" => ViewModel.MaxNText, 
			_ => ViewModel.MaxDeflText, 
		}, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, yS5cbPvwNnC, 10.0, new SolidColorBrush(Color.FromRgb(148, 163, 184)), 1.0);
		drawingContext_0.DrawText(formattedText2, new Point(double_0 - ss2GEf4eTHe - formattedText2.Width, 5.0));
		FormattedText formattedText3 = new FormattedText("0.00m", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, yS5cbPvwNnC, 9.0, new SolidColorBrush(Color.FromRgb(100, 116, 139)), 1.0);
		drawingContext_0.DrawText(formattedText3, new Point(xI3GEviPInj, double_1 - num + 3.0));
		FormattedText formattedText4 = new FormattedText($"{r7tGEBswTNr:F2}m", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, yS5cbPvwNnC, 9.0, new SolidColorBrush(Color.FromRgb(100, 116, 139)), 1.0);
		drawingContext_0.DrawText(formattedText4, new Point(double_0 - ss2GEf4eTHe - formattedText4.Width, double_1 - num + 3.0));
		if (ViewModel.HasEndOffsets && !(r7tGEBswTNr <= 0.1))
		{
			Pen pen5 = new Pen(new SolidColorBrush(Color.FromArgb(130, 56, 189, 248)), 1.0)
			{
				DashStyle = DashStyles.Dash
			};
			Brush foreground2 = new SolidColorBrush(Color.FromRgb(56, 189, 248));
			if (ViewModel.ClipStart > 0.01)
			{
				double num13 = xI3GEviPInj + ViewModel.ClipStart / r7tGEBswTNr * u9jGEGLdY6L;
				drawingContext_0.DrawLine(pen5, new Point(num13, JIjGEre04GI), new Point(num13, double_1 - num));
				FormattedText formattedText5 = new FormattedText($"Mép ({ViewModel.ClipStart:F2}m)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, yS5cbPvwNnC, 8.0, foreground2, 1.0);
				Rect rectangle = new Rect(Math.Max(xI3GEviPInj, num13 - formattedText5.Width / 2.0 - 2.0), JIjGEre04GI + 2.0, formattedText5.Width + 4.0, formattedText5.Height + 2.0);
				drawingContext_0.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(200, 15, 23, 42)), null, rectangle, 2.0, 2.0);
				drawingContext_0.DrawText(formattedText5, new Point(rectangle.X + 2.0, rectangle.Y + 1.0));
			}
			if (ViewModel.ClipEnd > 0.01)
			{
				double num14 = xI3GEviPInj + (r7tGEBswTNr - ViewModel.ClipEnd) / r7tGEBswTNr * u9jGEGLdY6L;
				drawingContext_0.DrawLine(pen5, new Point(num14, JIjGEre04GI), new Point(num14, double_1 - num));
				FormattedText formattedText6 = new FormattedText($"Mép ({r7tGEBswTNr - ViewModel.ClipEnd:F2}m)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, yS5cbPvwNnC, 8.0, foreground2, 1.0);
				Rect rectangle2 = new Rect(Math.Min(double_0 - ss2GEf4eTHe - formattedText6.Width - 4.0, num14 - formattedText6.Width / 2.0 - 2.0), JIjGEre04GI + 2.0, formattedText6.Width + 4.0, formattedText6.Height + 2.0);
				drawingContext_0.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(200, 15, 23, 42)), null, rectangle2, 2.0, 2.0);
				drawingContext_0.DrawText(formattedText6, new Point(rectangle2.X + 2.0, rectangle2.Y + 1.0));
			}
		}
		if (!ViewModel.ShowMax)
		{
			double num15 = Math.Max(0.0, Math.Min(r7tGEBswTNr, ViewModel.CurrentX));
			double num16 = DiagramType switch
			{
				"Moment" => ViewModel.CurM, 
				"MomentMy" => ViewModel.CurMy, 
				"MomentMx" => ViewModel.CurMx, 
				"Shear" => ViewModel.CurV, 
				"Axial" => ViewModel.CurN, 
				_ => ViewModel.CurDefl, 
			};
			Point center = WqZcbmo3Ci8(num15, num16);
			double num17 = xI3GEviPInj + num15 / r7tGEBswTNr * u9jGEGLdY6L;
			Pen pen6 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.2)
			{
				DashStyle = DashStyles.Dash
			};
			drawingContext_0.DrawLine(pen6, new Point(num17, JIjGEre04GI), new Point(num17, double_1 - num));
			Brush brush4;
			if (DiagramType == "Deflection")
			{
				brush4 = new SolidColorBrush(Color.FromRgb(56, 189, 248));
			}
			else
			{
				brush4 = ((num16 < 0.0) ? new SolidColorBrush(Color.FromRgb(239, 68, 68)) : new SolidColorBrush(Color.FromRgb(250, 204, 21)));
			}
			drawingContext_0.DrawEllipse(brush4, new Pen(new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue)), 1.2), center, 3.5, 3.5);
			FormattedText formattedText7 = new FormattedText($"{num16:F2} {Unit}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, PnGcbRaxJoC, 9.5, brush4, 1.0);
			double num18 = Math.Max(xI3GEviPInj, Math.Min(double_0 - ss2GEf4eTHe - formattedText7.Width - 6.0, num17 - formattedText7.Width / 2.0));
			double num19 = ((center.Y >= double_1 / 2.0) ? (center.Y - formattedText7.Height - 6.0) : (center.Y + 6.0));
			Rect rectangle3 = new Rect(num18 - 4.0, num19 - 2.0, formattedText7.Width + 8.0, formattedText7.Height + 4.0);
			drawingContext_0.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), new Pen(brush4, 0.8), rectangle3, 3.0, 3.0);
			drawingContext_0.DrawText(formattedText7, new Point(num18, num19));
			return;
		}
		int num20 = 0;
		int num21 = 0;
		for (int l = 1; l <= num4; l++)
		{
			if (array2[l] > array2[num20])
			{
				num20 = l;
			}
			if (array2[l] < array2[num21])
			{
				num21 = l;
			}
		}
		Sn8cbjnx6qQ(array[num20], array2[num20], bool_2: true);
		if (num21 != num20 && Math.Abs(array2[num21] - array2[num20]) > 0.05)
		{
			Sn8cbjnx6qQ(array[num21], array2[num21], bool_2: false);
		}
		void Sn8cbjnx6qQ(double num22, double num23, bool bool_2)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			Point center2 = WqZcbmo3Ci8(num22, num23);
			Brush brush5;
			if (DiagramType == "Deflection")
			{
				brush5 = new SolidColorBrush(Color.FromRgb(56, 189, 248));
			}
			else
			{
				brush5 = ((num23 < 0.0) ? new SolidColorBrush(Color.FromRgb(239, 68, 68)) : new SolidColorBrush(Color.FromRgb(250, 204, 21)));
			}
			drawingContext_0.DrawEllipse(brush5, new Pen(Brushes.White, 1.2), center2, 3.5, 3.5);
			FormattedText formattedText8 = new FormattedText($"{num23:F2} {Unit} (x={num22:F2}m)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, PnGcbRaxJoC, 9.0, brush5, 1.0);
			double num24 = Math.Max(xI3GEviPInj, Math.Min(double_0 - ss2GEf4eTHe - formattedText8.Width - 4.0, center2.X - formattedText8.Width / 2.0));
			double num25 = ((center2.Y >= double_1 / 2.0) ? (center2.Y - formattedText8.Height - 6.0) : (center2.Y + 6.0));
			Rect rectangle4 = new Rect(num24 - 4.0, num25 - 2.0, formattedText8.Width + 8.0, formattedText8.Height + 4.0);
			drawingContext_0.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(230, 15, 23, 42)), new Pen(brush5, 0.8), rectangle4, 3.0, 3.0);
			drawingContext_0.DrawText(formattedText8, new Point(num24, num25));
		}
		Point WqZcbmo3Ci8(double num23, double num25)
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			double num22 = xI3GEviPInj + num23 / r7tGEBswTNr * u9jGEGLdY6L;
			double num24 = ((!(DiagramType == "Moment") && !(DiagramType == "MomentMx") && !(DiagramType == "MomentMy") && !(DiagramType == "Deflection")) ? ((rIZGE68J1pM - num25) / mGUGEQWdUOH) : ((num25 - f9WGEwCQeNa) / mGUGEQWdUOH));
			double num26 = JIjGEre04GI + num24 * ORpGEXYSMEE;
			return new Point(num22, num26);
		}
	}

	static MemberDiagramCanvas()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		kcPcbNsdqu3 = DependencyProperty.Register("ViewModel", typeof(HtMemberDiagramViewModel), typeof(MemberDiagramCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, MNVcbCwouQ1));
	}

	[CompilerGenerated]
	private void D9CcbMLvadv(object sender, RoutedEventArgs e)
	{
		InvalidateVisual();
	}

	[CompilerGenerated]
	private void C0Icb9EgqMk(object sender, SizeChangedEventArgs e)
	{
		InvalidateVisual();
	}

	internal static bool hEQtbS6tKyXiRCNVEyat()
	{
		return XPFdRP6tafr6d51IfYjF == null;
	}
}
