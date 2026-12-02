using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class SectionPreviewCanvas : FrameworkElement
{
	public static readonly DependencyProperty QgEcbXSgrLA;

	private readonly Typeface oCHcb0XCT8O = new Typeface(new FontFamily("Consolas, Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);

	private readonly Typeface gN1cb24yuAN = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);

	internal static object fw09cP6t4TJheTXfDttJ;

	public HTAnalysisViewModel? ViewModel
	{
		get
		{
			return (HTAnalysisViewModel)((DependencyObject)this).GetValue(QgEcbXSgrLA);
		}
		set
		{
			((DependencyObject)this).SetValue(QgEcbXSgrLA, (object)value);
		}
	}

	private static void R4HcbvLZI4q(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is SectionPreviewCanvas uJHQb5cbDjOu5BOFfSx7)
		{
			if (e.OldValue is HTAnalysisViewModel hTAnalysisViewModel)
			{
				hTAnalysisViewModel.RequestSectionPreviewRedraw -= uJHQb5cbDjOu5BOFfSx7.InvalidateVisual;
			}
			if (e.NewValue is HTAnalysisViewModel hTAnalysisViewModel2)
			{
				hTAnalysisViewModel2.RequestSectionPreviewRedraw += uJHQb5cbDjOu5BOFfSx7.InvalidateVisual;
			}
			uJHQb5cbDjOu5BOFfSx7.InvalidateVisual();
		}
	}

	public SectionPreviewCanvas()
	{
		ClipToBounds = true;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			InvalidateVisual();
		};
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			InvalidateVisual();
		};
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		base.OnRender(dc);
		double actualWidth = ActualWidth;
		double actualHeight = ActualHeight;
		if (!(actualWidth > 10.0) || actualHeight <= 10.0)
		{
			return;
		}
		SolidColorBrush brush = new SolidColorBrush(Color.FromRgb(7, 11, 18));
		dc.DrawRectangle(brush, null, new Rect(0.0, 0.0, actualWidth, actualHeight));
		Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(30, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 1.0);
		((Freezable)pen).Freeze();
		for (double num = 20.0; num < actualWidth; num += 20.0)
		{
			dc.DrawLine(pen, new Point(num, 0.0), new Point(num, actualHeight));
		}
		for (double num2 = 20.0; num2 < actualHeight; num2 += 20.0)
		{
			dc.DrawLine(pen, new Point(0.0, num2), new Point(actualWidth, num2));
		}
		if (ViewModel != null)
		{
			HtSectionShapeType selectedModalShapeType = ViewModel.SelectedModalShapeType;
			bool flag = ViewModel.SelectedModalMaterialKind == HtMaterialKind.Steel;
			double num3 = ((ViewModel.ModalSectionB <= 0.0) ? 200.0 : ViewModel.ModalSectionB);
			double num4 = ((ViewModel.ModalSectionH <= 0.0) ? 400.0 : ViewModel.ModalSectionH);
			double double_ = ((ViewModel.ModalSectionTf <= 0.0) ? 9.0 : ViewModel.ModalSectionTf);
			double double_2 = ((ViewModel.ModalSectionTw <= 0.0) ? 6.0 : ViewModel.ModalSectionTw);
			double num5;
			if (ViewModel.ModalSectionD <= 0.0)
			{
				num5 = ((num3 <= 0.0) ? 200.0 : num3);
			}
			else
			{
				num5 = ViewModel.ModalSectionD;
			}
			double double_3 = ((ViewModel.ModalSectionT <= 0.0) ? 4.5 : ViewModel.ModalSectionT);
			double num6 = ((ViewModel.ModalSectionS <= 0.0) ? 10.0 : ViewModel.ModalSectionS);
			double num7 = Math.Max(num3, num4);
			if (selectedModalShapeType == HtSectionShapeType.ConcreteCircle || selectedModalShapeType == HtSectionShapeType.SteelPipe)
			{
				num7 = num5;
			}
			else if (selectedModalShapeType == HtSectionShapeType.SteelDoubleAngle || selectedModalShapeType == HtSectionShapeType.SteelDoubleChannel)
			{
				num7 = Math.Max(num4, 2.0 * num3 + num6);
			}
			if (!(num7 > 0.0))
			{
				num7 = 300.0;
			}
			double num8 = Math.Min(actualWidth, actualHeight) - 60.0;
			if (!(num8 >= 60.0))
			{
				num8 = 60.0;
			}
			double double_4 = num8 / num7;
			Point point_ = new Point(actualWidth / 2.0, actualHeight / 2.0);
			Brush brush2 = (flag ? new SolidColorBrush(Color.FromArgb(65, 56, 189, 248)) : new SolidColorBrush(Color.FromArgb(65, 148, 163, 184)));
			Pen pen2 = (flag ? new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.5) : new Pen(new SolidColorBrush(Color.FromRgb(203, 213, 225)), 1.5));
			((Freezable)brush2).Freeze();
			((Freezable)pen2).Freeze();
			q5JcbBwTtfj(dc, selectedModalShapeType, point_, double_4, num3, num4, double_, double_2, num5, double_3, num6, brush2, pen2);
			TF3cbhjG8xZ(dc, point_, num8 / 2.0 + 18.0);
			cSjcbQabQcX(dc, selectedModalShapeType, point_, double_4, num3, num4, double_, double_2, num5, double_3, num6, actualWidth, actualHeight);
		}
	}

	private void q5JcbBwTtfj(DrawingContext drawingContext_0, HtSectionShapeType htSectionShapeType_0, Point point_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, Brush brush_0, Pen pen_0)
	{
		//IL_09ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fce: Unknown result type (might be due to invalid IL or missing references)
		//IL_100d: Unknown result type (might be due to invalid IL or missing references)
		//IL_104f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1091: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0925: Unknown result type (might be due to invalid IL or missing references)
		//IL_0967: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_110d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1156: Unknown result type (might be due to invalid IL or missing references)
		//IL_1198: Unknown result type (might be due to invalid IL or missing references)
		//IL_11dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1222: Unknown result type (might be due to invalid IL or missing references)
		//IL_1264: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1357: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_142a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1469: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1512: Unknown result type (might be due to invalid IL or missing references)
		switch (htSectionShapeType_0)
		{
		case HtSectionShapeType.SteelDoubleChannel:
		{
			double num31 = double_1 * double_0;
			double num32 = double_2 * double_0;
			double num33 = double_3 * double_0;
			double num34 = double_4 * double_0;
			double num35 = double_7 * double_0;
			PathGeometry pathGeometry9 = new PathGeometry();
			PathFigure pathFigure9 = new PathFigure
			{
				StartPoint = new Point(point_0.X - num35 / 2.0, point_0.Y - num32 / 2.0),
				IsClosed = true,
				IsFilled = true
			};
			pathFigure9.Segments.Add(new LineSegment(new Point(point_0.X - num35 / 2.0 - num31, point_0.Y - num32 / 2.0), isStroked: true));
			pathFigure9.Segments.Add(new LineSegment(new Point(point_0.X - num35 / 2.0 - num31, point_0.Y - num32 / 2.0 + num33), isStroked: true));
			pathFigure9.Segments.Add(new LineSegment(new Point(point_0.X - num35 / 2.0 - num34, point_0.Y - num32 / 2.0 + num33), isStroked: true));
			pathFigure9.Segments.Add(new LineSegment(new Point(point_0.X - num35 / 2.0 - num34, point_0.Y + num32 / 2.0 - num33), isStroked: true));
			pathFigure9.Segments.Add(new LineSegment(new Point(point_0.X - num35 / 2.0 - num31, point_0.Y + num32 / 2.0 - num33), isStroked: true));
			pathFigure9.Segments.Add(new LineSegment(new Point(point_0.X - num35 / 2.0 - num31, point_0.Y + num32 / 2.0), isStroked: true));
			pathFigure9.Segments.Add(new LineSegment(new Point(point_0.X - num35 / 2.0, point_0.Y + num32 / 2.0), isStroked: true));
			pathGeometry9.Figures.Add(pathFigure9);
			drawingContext_0.DrawGeometry(brush_0, pen_0, pathGeometry9);
			PathGeometry pathGeometry10 = new PathGeometry();
			PathFigure pathFigure10 = new PathFigure
			{
				StartPoint = new Point(point_0.X + num35 / 2.0, point_0.Y - num32 / 2.0),
				IsClosed = true,
				IsFilled = true
			};
			pathFigure10.Segments.Add(new LineSegment(new Point(point_0.X + num35 / 2.0 + num31, point_0.Y - num32 / 2.0), isStroked: true));
			pathFigure10.Segments.Add(new LineSegment(new Point(point_0.X + num35 / 2.0 + num31, point_0.Y - num32 / 2.0 + num33), isStroked: true));
			pathFigure10.Segments.Add(new LineSegment(new Point(point_0.X + num35 / 2.0 + num34, point_0.Y - num32 / 2.0 + num33), isStroked: true));
			pathFigure10.Segments.Add(new LineSegment(new Point(point_0.X + num35 / 2.0 + num34, point_0.Y + num32 / 2.0 - num33), isStroked: true));
			pathFigure10.Segments.Add(new LineSegment(new Point(point_0.X + num35 / 2.0 + num31, point_0.Y + num32 / 2.0 - num33), isStroked: true));
			pathFigure10.Segments.Add(new LineSegment(new Point(point_0.X + num35 / 2.0 + num31, point_0.Y + num32 / 2.0), isStroked: true));
			pathFigure10.Segments.Add(new LineSegment(new Point(point_0.X + num35 / 2.0, point_0.Y + num32 / 2.0), isStroked: true));
			pathGeometry10.Figures.Add(pathFigure10);
			drawingContext_0.DrawGeometry(brush_0, pen_0, pathGeometry10);
			break;
		}
		case HtSectionShapeType.SteelPipe:
		{
			double num29 = double_5 / 2.0 * double_0;
			double num30 = Math.Max(2.0, (double_5 / 2.0 - double_6) * double_0);
			PathGeometry pathGeometry8 = new PathGeometry();
			pathGeometry8.FillRule = FillRule.EvenOdd;
			PathFigure pathFigure7 = new PathFigure
			{
				StartPoint = new Point(point_0.X + num29, point_0.Y),
				IsClosed = true,
				IsFilled = true
			};
			pathFigure7.Segments.Add(new ArcSegment(new Point(point_0.X - num29, point_0.Y), new Size(num29, num29), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true));
			pathFigure7.Segments.Add(new ArcSegment(new Point(point_0.X + num29, point_0.Y), new Size(num29, num29), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true));
			PathFigure pathFigure8 = new PathFigure
			{
				StartPoint = new Point(point_0.X + num30, point_0.Y),
				IsClosed = true,
				IsFilled = true
			};
			pathFigure8.Segments.Add(new ArcSegment(new Point(point_0.X - num30, point_0.Y), new Size(num30, num30), 0.0, isLargeArc: false, SweepDirection.Counterclockwise, isStroked: true));
			pathFigure8.Segments.Add(new ArcSegment(new Point(point_0.X + num30, point_0.Y), new Size(num30, num30), 0.0, isLargeArc: false, SweepDirection.Counterclockwise, isStroked: true));
			pathGeometry8.Figures.Add(pathFigure7);
			pathGeometry8.Figures.Add(pathFigure8);
			drawingContext_0.DrawGeometry(brush_0, pen_0, pathGeometry8);
			break;
		}
		case HtSectionShapeType.ConcreteI:
		case HtSectionShapeType.SteelI:
		{
			double num25 = double_1 * double_0;
			double num26 = double_2 * double_0;
			double num27 = double_3 * double_0;
			double num28 = double_4 * double_0;
			PathGeometry pathGeometry7 = new PathGeometry();
			PathFigure pathFigure6 = new PathFigure
			{
				StartPoint = new Point(point_0.X - num25 / 2.0, point_0.Y - num26 / 2.0),
				IsClosed = true,
				IsFilled = true
			};
			pathFigure6.Segments.Add(new LineSegment(new Point(point_0.X + num25 / 2.0, point_0.Y - num26 / 2.0), isStroked: true));
			pathFigure6.Segments.Add(new LineSegment(new Point(point_0.X + num25 / 2.0, point_0.Y - num26 / 2.0 + num27), isStroked: true));
			pathFigure6.Segments.Add(new LineSegment(new Point(point_0.X + num28 / 2.0, point_0.Y - num26 / 2.0 + num27), isStroked: true));
			pathFigure6.Segments.Add(new LineSegment(new Point(point_0.X + num28 / 2.0, point_0.Y + num26 / 2.0 - num27), isStroked: true));
			pathFigure6.Segments.Add(new LineSegment(new Point(point_0.X + num25 / 2.0, point_0.Y + num26 / 2.0 - num27), isStroked: true));
			pathFigure6.Segments.Add(new LineSegment(new Point(point_0.X + num25 / 2.0, point_0.Y + num26 / 2.0), isStroked: true));
			pathFigure6.Segments.Add(new LineSegment(new Point(point_0.X - num25 / 2.0, point_0.Y + num26 / 2.0), isStroked: true));
			pathFigure6.Segments.Add(new LineSegment(new Point(point_0.X - num25 / 2.0, point_0.Y + num26 / 2.0 - num27), isStroked: true));
			pathFigure6.Segments.Add(new LineSegment(new Point(point_0.X - num28 / 2.0, point_0.Y + num26 / 2.0 - num27), isStroked: true));
			pathFigure6.Segments.Add(new LineSegment(new Point(point_0.X - num28 / 2.0, point_0.Y - num26 / 2.0 + num27), isStroked: true));
			pathFigure6.Segments.Add(new LineSegment(new Point(point_0.X - num25 / 2.0, point_0.Y - num26 / 2.0 + num27), isStroked: true));
			pathGeometry7.Figures.Add(pathFigure6);
			drawingContext_0.DrawGeometry(brush_0, pen_0, pathGeometry7);
			break;
		}
		case HtSectionShapeType.ConcreteCircle:
		{
			double num24 = double_5 / 2.0 * double_0;
			drawingContext_0.DrawEllipse(brush_0, pen_0, point_0, num24, num24);
			break;
		}
		case HtSectionShapeType.SteelDoubleAngle:
		{
			double num20 = double_1 * double_0;
			double num21 = double_2 * double_0;
			double num22 = double_6 * double_0;
			double num23 = double_7 * double_0;
			PathGeometry pathGeometry5 = new PathGeometry();
			PathFigure pathFigure4 = new PathFigure
			{
				StartPoint = new Point(point_0.X - num23 / 2.0, point_0.Y - num21 / 2.0),
				IsClosed = true,
				IsFilled = true
			};
			pathFigure4.Segments.Add(new LineSegment(new Point(point_0.X - num23 / 2.0 - num22, point_0.Y - num21 / 2.0), isStroked: true));
			pathFigure4.Segments.Add(new LineSegment(new Point(point_0.X - num23 / 2.0 - num22, point_0.Y + num21 / 2.0 - num22), isStroked: true));
			pathFigure4.Segments.Add(new LineSegment(new Point(point_0.X - num23 / 2.0 - num20, point_0.Y + num21 / 2.0 - num22), isStroked: true));
			pathFigure4.Segments.Add(new LineSegment(new Point(point_0.X - num23 / 2.0 - num20, point_0.Y + num21 / 2.0), isStroked: true));
			pathFigure4.Segments.Add(new LineSegment(new Point(point_0.X - num23 / 2.0, point_0.Y + num21 / 2.0), isStroked: true));
			pathGeometry5.Figures.Add(pathFigure4);
			drawingContext_0.DrawGeometry(brush_0, pen_0, pathGeometry5);
			PathGeometry pathGeometry6 = new PathGeometry();
			PathFigure pathFigure5 = new PathFigure
			{
				StartPoint = new Point(point_0.X + num23 / 2.0, point_0.Y - num21 / 2.0),
				IsClosed = true,
				IsFilled = true
			};
			pathFigure5.Segments.Add(new LineSegment(new Point(point_0.X + num23 / 2.0 + num22, point_0.Y - num21 / 2.0), isStroked: true));
			pathFigure5.Segments.Add(new LineSegment(new Point(point_0.X + num23 / 2.0 + num22, point_0.Y + num21 / 2.0 - num22), isStroked: true));
			pathFigure5.Segments.Add(new LineSegment(new Point(point_0.X + num23 / 2.0 + num20, point_0.Y + num21 / 2.0 - num22), isStroked: true));
			pathFigure5.Segments.Add(new LineSegment(new Point(point_0.X + num23 / 2.0 + num20, point_0.Y + num21 / 2.0), isStroked: true));
			pathFigure5.Segments.Add(new LineSegment(new Point(point_0.X + num23 / 2.0, point_0.Y + num21 / 2.0), isStroked: true));
			pathGeometry6.Figures.Add(pathFigure5);
			drawingContext_0.DrawGeometry(brush_0, pen_0, pathGeometry6);
			break;
		}
		case HtSectionShapeType.SteelBox:
		{
			double num14 = double_1 * double_0;
			double num15 = double_2 * double_0;
			double num16 = double_3 * double_0;
			double num17 = double_4 * double_0;
			PathGeometry pathGeometry4 = new PathGeometry
			{
				FillRule = FillRule.EvenOdd
			};
			pathGeometry4.Figures.Add(KMrcbG0ejcr(point_0.X - num14 / 2.0, point_0.Y - num15 / 2.0, num14, num15, bool_0: true));
			double num18 = Math.Max(2.0, num14 - 2.0 * num17);
			double num19 = Math.Max(2.0, num15 - 2.0 * num16);
			pathGeometry4.Figures.Add(KMrcbG0ejcr(point_0.X - num18 / 2.0, point_0.Y - num19 / 2.0, num18, num19, bool_0: false));
			drawingContext_0.DrawGeometry(brush_0, pen_0, pathGeometry4);
			break;
		}
		case HtSectionShapeType.ConcreteTee:
		case HtSectionShapeType.SteelTee:
		{
			double num10 = double_1 * double_0;
			double num11 = double_2 * double_0;
			double num12 = double_3 * double_0;
			double num13 = double_4 * double_0;
			PathGeometry pathGeometry3 = new PathGeometry();
			PathFigure pathFigure3 = new PathFigure
			{
				StartPoint = new Point(point_0.X - num10 / 2.0, point_0.Y - num11 / 2.0),
				IsClosed = true,
				IsFilled = true
			};
			pathFigure3.Segments.Add(new LineSegment(new Point(point_0.X + num10 / 2.0, point_0.Y - num11 / 2.0), isStroked: true));
			pathFigure3.Segments.Add(new LineSegment(new Point(point_0.X + num10 / 2.0, point_0.Y - num11 / 2.0 + num12), isStroked: true));
			pathFigure3.Segments.Add(new LineSegment(new Point(point_0.X + num13 / 2.0, point_0.Y - num11 / 2.0 + num12), isStroked: true));
			pathFigure3.Segments.Add(new LineSegment(new Point(point_0.X + num13 / 2.0, point_0.Y + num11 / 2.0), isStroked: true));
			pathFigure3.Segments.Add(new LineSegment(new Point(point_0.X - num13 / 2.0, point_0.Y + num11 / 2.0), isStroked: true));
			pathFigure3.Segments.Add(new LineSegment(new Point(point_0.X - num13 / 2.0, point_0.Y - num11 / 2.0 + num12), isStroked: true));
			pathFigure3.Segments.Add(new LineSegment(new Point(point_0.X - num10 / 2.0, point_0.Y - num11 / 2.0 + num12), isStroked: true));
			pathGeometry3.Figures.Add(pathFigure3);
			drawingContext_0.DrawGeometry(brush_0, pen_0, pathGeometry3);
			break;
		}
		case HtSectionShapeType.SteelChannel:
		{
			double num6 = double_1 * double_0;
			double num7 = double_2 * double_0;
			double num8 = double_3 * double_0;
			double num9 = double_4 * double_0;
			PathGeometry pathGeometry2 = new PathGeometry();
			PathFigure pathFigure2 = new PathFigure
			{
				StartPoint = new Point(point_0.X - num6 / 2.0, point_0.Y - num7 / 2.0),
				IsClosed = true,
				IsFilled = true
			};
			pathFigure2.Segments.Add(new LineSegment(new Point(point_0.X + num6 / 2.0, point_0.Y - num7 / 2.0), isStroked: true));
			pathFigure2.Segments.Add(new LineSegment(new Point(point_0.X + num6 / 2.0, point_0.Y - num7 / 2.0 + num8), isStroked: true));
			pathFigure2.Segments.Add(new LineSegment(new Point(point_0.X - num6 / 2.0 + num9, point_0.Y - num7 / 2.0 + num8), isStroked: true));
			pathFigure2.Segments.Add(new LineSegment(new Point(point_0.X - num6 / 2.0 + num9, point_0.Y + num7 / 2.0 - num8), isStroked: true));
			pathFigure2.Segments.Add(new LineSegment(new Point(point_0.X + num6 / 2.0, point_0.Y + num7 / 2.0 - num8), isStroked: true));
			pathFigure2.Segments.Add(new LineSegment(new Point(point_0.X + num6 / 2.0, point_0.Y + num7 / 2.0), isStroked: true));
			pathFigure2.Segments.Add(new LineSegment(new Point(point_0.X - num6 / 2.0, point_0.Y + num7 / 2.0), isStroked: true));
			pathGeometry2.Figures.Add(pathFigure2);
			drawingContext_0.DrawGeometry(brush_0, pen_0, pathGeometry2);
			break;
		}
		case HtSectionShapeType.SteelAngle:
		{
			double num3 = double_1 * double_0;
			double num4 = double_2 * double_0;
			double num5 = double_6 * double_0;
			PathGeometry pathGeometry = new PathGeometry();
			PathFigure pathFigure = new PathFigure
			{
				StartPoint = new Point(point_0.X - num3 / 2.0, point_0.Y - num4 / 2.0),
				IsClosed = true,
				IsFilled = true
			};
			pathFigure.Segments.Add(new LineSegment(new Point(point_0.X - num3 / 2.0 + num5, point_0.Y - num4 / 2.0), isStroked: true));
			pathFigure.Segments.Add(new LineSegment(new Point(point_0.X - num3 / 2.0 + num5, point_0.Y + num4 / 2.0 - num5), isStroked: true));
			pathFigure.Segments.Add(new LineSegment(new Point(point_0.X + num3 / 2.0, point_0.Y + num4 / 2.0 - num5), isStroked: true));
			pathFigure.Segments.Add(new LineSegment(new Point(point_0.X + num3 / 2.0, point_0.Y + num4 / 2.0), isStroked: true));
			pathFigure.Segments.Add(new LineSegment(new Point(point_0.X - num3 / 2.0, point_0.Y + num4 / 2.0), isStroked: true));
			pathGeometry.Figures.Add(pathFigure);
			drawingContext_0.DrawGeometry(brush_0, pen_0, pathGeometry);
			break;
		}
		default:
		{
			double num = double_1 * double_0;
			double num2 = double_2 * double_0;
			drawingContext_0.DrawRectangle(brush_0, pen_0, new Rect(point_0.X - num / 2.0, point_0.Y - num2 / 2.0, num, num2));
			break;
		}
		}
	}

	private PathFigure KMrcbG0ejcr(double double_0, double double_1, double double_2, double double_3, bool bool_0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		PathFigure pathFigure = new PathFigure
		{
			StartPoint = new Point(double_0, double_1),
			IsClosed = true,
			IsFilled = true
		};
		if (!bool_0)
		{
			pathFigure.Segments.Add(new LineSegment(new Point(double_0, double_1 + double_3), isStroked: true));
			pathFigure.Segments.Add(new LineSegment(new Point(double_0 + double_2, double_1 + double_3), isStroked: true));
			pathFigure.Segments.Add(new LineSegment(new Point(double_0 + double_2, double_1), isStroked: true));
		}
		else
		{
			pathFigure.Segments.Add(new LineSegment(new Point(double_0 + double_2, double_1), isStroked: true));
			pathFigure.Segments.Add(new LineSegment(new Point(double_0 + double_2, double_1 + double_3), isStroked: true));
			pathFigure.Segments.Add(new LineSegment(new Point(double_0, double_1 + double_3), isStroked: true));
		}
		return pathFigure;
	}

	private void TF3cbhjG8xZ(DrawingContext drawingContext_0, Point point_0, double double_0)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(239, 68, 68)), 1.75);
		((Freezable)pen).Freeze();
		Point val = new Point(point_0.X + double_0, point_0.Y);
		drawingContext_0.DrawLine(pen, point_0, val);
		huccbwQqoVl(drawingContext_0, val, 0.0, Color.FromRgb(239, 68, 68));
		FormattedText formattedText = new FormattedText("2", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, gN1cb24yuAN, 11.0, new SolidColorBrush(Color.FromRgb(239, 68, 68)), 1.25);
		drawingContext_0.DrawText(formattedText, new Point(val.X + 6.0, val.Y - 7.0));
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.75);
		((Freezable)pen2).Freeze();
		Point val2 = new Point(point_0.X, point_0.Y - double_0);
		drawingContext_0.DrawLine(pen2, point_0, val2);
		huccbwQqoVl(drawingContext_0, val2, -Math.PI / 2.0, Color.FromRgb(56, 189, 248));
		FormattedText formattedText2 = new FormattedText("3", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, gN1cb24yuAN, 11.0, new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.25);
		drawingContext_0.DrawText(formattedText2, new Point(val2.X - 4.0, val2.Y - 18.0));
		drawingContext_0.DrawEllipse(new SolidColorBrush(Colors.White), null, point_0, 2.5, 2.5);
	}

	private void huccbwQqoVl(DrawingContext drawingContext_0, Point point_0, double double_0, Color color_0)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		double num = 7.0;
		double num2 = Math.PI / 6.0;
		Point point = new Point(point_0.X - num * Math.Cos(double_0 - num2), point_0.Y - num * Math.Sin(double_0 - num2));
		Point point2 = new Point(point_0.X - num * Math.Cos(double_0 + num2), point_0.Y - num * Math.Sin(double_0 + num2));
		PathGeometry pathGeometry = new PathGeometry();
		PathFigure pathFigure = new PathFigure
		{
			StartPoint = point_0,
			IsClosed = true,
			IsFilled = true
		};
		pathFigure.Segments.Add(new LineSegment(point, isStroked: true));
		pathFigure.Segments.Add(new LineSegment(point2, isStroked: true));
		pathGeometry.Figures.Add(pathFigure);
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		drawingContext_0.DrawGeometry(solidColorBrush, null, pathGeometry);
	}

	private void cSjcbQabQcX(DrawingContext drawingContext_0, HtSectionShapeType htSectionShapeType_0, Point point_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9)
	{
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(140, 148, 163, 184)), 1.0);
		pen.DashStyle = DashStyles.Dash;
		((Freezable)pen).Freeze();
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(226, 232, 240));
		((Freezable)solidColorBrush).Freeze();
		double num = point_0.Y - double_2 / 2.0 * double_0;
		double num2 = point_0.Y + double_2 / 2.0 * double_0;
		double num3 = point_0.X - double_1 / 2.0 * double_0;
		double num4 = point_0.X + double_1 / 2.0 * double_0;
		if (htSectionShapeType_0 == HtSectionShapeType.ConcreteCircle || htSectionShapeType_0 == HtSectionShapeType.SteelPipe)
		{
			num = point_0.Y - double_5 / 2.0 * double_0;
			num2 = point_0.Y + double_5 / 2.0 * double_0;
			num3 = point_0.X - double_5 / 2.0 * double_0;
			num4 = point_0.X + double_5 / 2.0 * double_0;
			FormattedText formattedText = new FormattedText((htSectionShapeType_0 != HtSectionShapeType.SteelPipe) ? $"D = {double_5:0.#}" : $"D = {double_5:0.#} (t = {double_6:0.#})", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, oCHcb0XCT8O, 10.0, solidColorBrush, 1.25);
			drawingContext_0.DrawText(formattedText, new Point(point_0.X - formattedText.Width / 2.0, num - 18.0));
			return;
		}
		double num5 = num3 - 16.0;
		drawingContext_0.DrawLine(pen, new Point(num3, num), new Point(num5 - 4.0, num));
		drawingContext_0.DrawLine(pen, new Point(num3, num2), new Point(num5 - 4.0, num2));
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromArgb(180, 148, 163, 184)), 1.0);
		((Freezable)pen2).Freeze();
		drawingContext_0.DrawLine(pen2, new Point(num5, num), new Point(num5, num2));
		FormattedText formattedText2 = new FormattedText($"h={double_2:0.#}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, oCHcb0XCT8O, 9.5, solidColorBrush, 1.25);
		drawingContext_0.PushTransform(new RotateTransform(-90.0, num5 - 6.0, point_0.Y));
		drawingContext_0.DrawText(formattedText2, new Point(num5 - 6.0 - formattedText2.Width / 2.0, point_0.Y - formattedText2.Height / 2.0));
		drawingContext_0.Pop();
		double num6 = num - 14.0;
		drawingContext_0.DrawLine(pen, new Point(num3, num), new Point(num3, num6 - 4.0));
		drawingContext_0.DrawLine(pen, new Point(num4, num), new Point(num4, num6 - 4.0));
		drawingContext_0.DrawLine(pen2, new Point(num3, num6), new Point(num4, num6));
		string textToFormat = $"b={double_1:0.#}";
		if (htSectionShapeType_0 == HtSectionShapeType.SteelI && !(double_3 <= 0.0) && double_4 > 0.0)
		{
			textToFormat = $"b={double_1:0.#} (tf={double_3:0.#}, tw={double_4:0.#})";
		}
		else if (htSectionShapeType_0 == HtSectionShapeType.SteelBox && double_3 > 0.0)
		{
			textToFormat = $"b={double_1:0.#} (t={double_3:0.#})";
		}
		FormattedText formattedText3 = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, oCHcb0XCT8O, 9.5, solidColorBrush, 1.25);
		drawingContext_0.DrawText(formattedText3, new Point(point_0.X - formattedText3.Width / 2.0, num6 - 14.0));
	}

	static SectionPreviewCanvas()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		QgEcbXSgrLA = DependencyProperty.Register("ViewModel", typeof(HTAnalysisViewModel), typeof(SectionPreviewCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, R4HcbvLZI4q));
	}

	[CompilerGenerated]
	private void oCFcb6frEZU(object sender, RoutedEventArgs e)
	{
		InvalidateVisual();
	}

	[CompilerGenerated]
	private void Osxcbrb8DC1(object sender, SizeChangedEventArgs e)
	{
		InvalidateVisual();
	}

	internal static bool IYOelR6to3KIwob8Gewq()
	{
		return fw09cP6t4TJheTXfDttJ == null;
	}
}
