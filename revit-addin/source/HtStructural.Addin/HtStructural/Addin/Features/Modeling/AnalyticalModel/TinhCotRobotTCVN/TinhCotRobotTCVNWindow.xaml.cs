using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotRobotTCVN;

public partial class TinhCotRobotTCVNWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private readonly TinhCotRobotTCVNViewModel z8Hm69j9M3g;

	private double cUtm6xyI7gu = 1.0;

	private double QU0m6me1KxY;

	private double Vmhm6jT82Fv;

	private Point f5sm6NJhsfI;

	private bool wrym6cl9BIp;

	private bool N09m6TJ0yqe;

	private static object iKaSp36vsTEV4eoFGJSP;

	public static ConcreteGrade[] ConcreteGrades => (ConcreteGrade[])Enum.GetValues(typeof(ConcreteGrade));

	public static RebarGrade[] RebarGrades => (RebarGrade[])Enum.GetValues(typeof(RebarGrade));

	public TinhCotRobotTCVNWindow(TinhCotRobotTCVNViewModel tinhCotRobotTCVNViewModel_1)
	{
		z8Hm69j9M3g = tinhCotRobotTCVNViewModel_1;
		DataContext = tinhCotRobotTCVNViewModel_1;
		InitializeComponent();
		InputBindings.Add(new KeyBinding(tinhCotRobotTCVNViewModel_1.CalculateCommand, new KeyGesture((Key)94)));
		tinhCotRobotTCVNViewModel_1.RequestHideUI = () =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				Hide();
			}));
		};
		tinhCotRobotTCVNViewModel_1.RequestShowUI = () =>
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((DispatcherPriority)3, (Delegate)(Action)(() =>
			{
				Show();
				Topmost = true;
				Topmost = false;
				Activate();
				Focus();
				Keyboard.Focus(this);
			}));
		};
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			gvSmQ1iL7oe();
		};
		tinhCotRobotTCVNViewModel_1.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "Cx" || e.PropertyName == "Cy" || e.PropertyName == "Cover" || e.PropertyName == "BarDiameter" || e.PropertyName == "Nx" || e.PropertyName == "Ny")
			{
				gvSmQ1iL7oe();
			}
			if (e.PropertyName == "DiagramPoints" || e.PropertyName == "CheckResults" || e.PropertyName == "SelectedCheckResult")
			{
				ERwmQgkeUX9();
			}
			if (e.PropertyName == "PlanColumnItems")
			{
				ix7mQYbZdQh();
			}
		};
	}

	private void vsEmQuAheDD(object sender, SizeChangedEventArgs e)
	{
		gvSmQ1iL7oe();
	}

	private void gvSmQ1iL7oe()
	{
		if (SectionCanvas == null)
		{
			return;
		}
		((Panel)SectionCanvas).Children.Clear();
		double actualWidth = ((FrameworkElement)SectionCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)SectionCanvas).ActualHeight;
		if (!(actualWidth >= 50.0) || !(actualHeight >= 50.0))
		{
			return;
		}
		double cx = z8Hm69j9M3g.Cx;
		double cy = z8Hm69j9M3g.Cy;
		double cover = z8Hm69j9M3g.Cover;
		double barDiameter = z8Hm69j9M3g.BarDiameter;
		int nx = z8Hm69j9M3g.Nx;
		int ny = z8Hm69j9M3g.Ny;
		double num = actualWidth - 100.0;
		double num2 = actualHeight - 100.0;
		double val = num / cx;
		double val2 = num2 / cy;
		double num3 = Math.Min(val, val2) * 0.85;
		double num4 = cx * num3;
		double num5 = cy * num3;
		double num6 = (actualWidth - num4) / 2.0;
		double num7 = (actualHeight - num5) / 2.0;
		Rectangle element = new Rectangle
		{
			Width = num4,
			Height = num5,
			Stroke = new SolidColorBrush(Color.FromRgb(77, 208, 225)),
			StrokeThickness = 2.5,
			Fill = Brushes.Transparent
		};
		Canvas.SetLeft(element, num6);
		Canvas.SetTop(element, num7);
		((Panel)SectionCanvas).Children.Add(element);
		double num8 = (cover + barDiameter / 2.0) * num3;
		Rectangle rectangle = new Rectangle();
		rectangle.Width = num4 - 2.0 * num8;
		rectangle.Height = num5 - 2.0 * num8;
		rectangle.Stroke = new SolidColorBrush(Color.FromRgb(69, 90, 100));
		rectangle.StrokeThickness = 0.8;
		rectangle.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 2.0 });
		rectangle.Fill = Brushes.Transparent;
		Rectangle element2 = rectangle;
		Canvas.SetLeft(element2, num6 + num8);
		Canvas.SetTop(element2, num7 + num8);
		((Panel)SectionCanvas).Children.Add(element2);
		double double_ = Math.Max(barDiameter * num3 / 2.0, 4.0);
		SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(198, 40, 40));
		double num9 = num6 + num8;
		double num10 = num7 + num8;
		double num11 = num4 - 2.0 * num8;
		double num12 = num5 - 2.0 * num8;
		for (int i = 0; i < ny; i++)
		{
			double double_2 = ((ny > 1) ? (num10 + (double)i * num12 / (double)(ny - 1)) : (num10 + num12 / 2.0));
			if (i == 0 || i == ny - 1)
			{
				for (int j = 0; j < nx; j++)
				{
					double double_3 = ((nx > 1) ? (num9 + (double)j * num11 / (double)(nx - 1)) : (num9 + num11 / 2.0));
					mnvmQ76rxEr(double_3, double_2, double_, brush_);
				}
			}
			else
			{
				mnvmQ76rxEr(num9, double_2, double_, brush_);
				mnvmQ76rxEr(num9 + num11, double_2, double_, brush_);
			}
		}
		AddText(actualWidth / 2.0, actualHeight / 2.0 - 10.0, $"{cx:F0}×{cy:F0}", 11.0, Colors.Gray, bold: true);
		AddText(actualWidth / 2.0, actualHeight / 2.0 + 6.0, $"{z8Hm69j9M3g.TotalBars}Φ{barDiameter:F0}", 10.0, Colors.Gray);
		AddText(actualWidth / 2.0, actualHeight / 2.0 + 20.0, $"μ={z8Hm69j9M3g.SteelRatio:F2}%", 9.0, Colors.DimGray);
		pxImQOTE1KT(15.0, actualHeight - 20.0, actualWidth - 15.0, actualHeight - 20.0, Colors.Gray);
		AddText(actualWidth - 8.0, actualHeight - 16.0, "X", 11.0, Colors.Green, bold: true);
		pxImQOTE1KT(25.0, actualHeight - 15.0, 25.0, 10.0, Colors.Gray);
		AddText(18.0, 6.0, "Y", 11.0, Color.FromRgb(92, 107, 192), bold: true);
		AddText(actualWidth / 2.0, num7 - 12.0, $"Cx={cx:F0}", 9.0, Colors.LightCyan, bold: true);
		AddText(num6 + num4 + 18.0, actualHeight / 2.0, $"Cy={cy:F0}", 9.0, Colors.LightCyan, bold: true, 90.0);
	}

	private void mnvmQ76rxEr(double double_3, double double_4, double double_5, Brush brush_0)
	{
		Ellipse element = new Ellipse
		{
			Width = double_5 * 2.0,
			Height = double_5 * 2.0,
			Fill = brush_0,
			Opacity = 0.9
		};
		Canvas.SetLeft(element, double_3 - double_5);
		Canvas.SetTop(element, double_4 - double_5);
		((Panel)SectionCanvas).Children.Add(element);
	}

	private void pxImQOTE1KT(double double_3, double double_4, double double_5, double double_6, Color color_0)
	{
		Line element = new Line
		{
			X1 = double_3,
			Y1 = double_4,
			X2 = double_5,
			Y2 = double_6,
			Stroke = new SolidColorBrush(color_0),
			StrokeThickness = 1.2
		};
		((Panel)SectionCanvas).Children.Add(element);
	}

	private void AddText(double x, double y, string text, double fontSize, Color color, bool bold = false, double rotation = 0.0)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = text,
			FontSize = fontSize,
			Foreground = new SolidColorBrush(color),
			FontWeight = (bold ? FontWeights.SemiBold : FontWeights.Normal)
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double width = desiredSize.Width;
		desiredSize = textBlock.DesiredSize;
		double height = desiredSize.Height;
		if (rotation != 0.0)
		{
			textBlock.RenderTransform = new RotateTransform(rotation, width / 2.0, height / 2.0);
		}
		Canvas.SetLeft(textBlock, x - width / 2.0);
		Canvas.SetTop(textBlock, y - height / 2.0);
		((Panel)SectionCanvas).Children.Add(textBlock);
	}

	private void qOdmQqtI1dU(object sender, SizeChangedEventArgs e)
	{
		ERwmQgkeUX9();
	}

	private void ERwmQgkeUX9()
	{
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		if (DiagramCanvas == null)
		{
			return;
		}
		((Panel)DiagramCanvas).Children.Clear();
		double actualWidth = ((FrameworkElement)DiagramCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)DiagramCanvas).ActualHeight;
		if (!(actualWidth >= 100.0) || actualHeight < 100.0)
		{
			return;
		}
		List<InteractionCurvePoint> diagramPoints = z8Hm69j9M3g.DiagramPoints;
		ObservableCollection<ColumnCheckResult> checkResults = z8Hm69j9M3g.CheckResults;
		double num = 50.0;
		double num2 = 20.0;
		double num3 = 20.0;
		double num4 = 40.0;
		double num5 = actualWidth - num - num2;
		double num6 = actualHeight - num3 - num4;
		double num7 = 1.0;
		double num8 = 1.0;
		ColumnCheckResult selectedCheckResult = z8Hm69j9M3g.SelectedCheckResult;
		if (diagramPoints != null && diagramPoints.Count > 0)
		{
			num7 = diagramPoints.Max((InteractionCurvePoint p) => p.M_kNm) * 1.15;
			num8 = diagramPoints.Max((InteractionCurvePoint p) => p.N_kN) * 1.15;
		}
		if (checkResults != null && checkResults.Count > 0)
		{
			num7 = Math.Max(num7, checkResults.Max((ColumnCheckResult r) => r.Mxy_star) * 1.15);
			num8 = Math.Max(num8, checkResults.Max((ColumnCheckResult r) => r.Nz) * 1.15);
		}
		if (!(num7 >= 10.0))
		{
			num7 = 200.0;
		}
		if (!(num8 >= 10.0))
		{
			num8 = 2000.0;
		}
		SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(96, 125, 139));
		ebUmQaC9ivZ(num, num3, num, actualHeight - num4, brush_, 1.5);
		ebUmQaC9ivZ(num, actualHeight - num4, actualWidth - num2, actualHeight - num4, brush_, 1.5);
		SolidColorBrush brush_2 = new SolidColorBrush(Color.FromRgb(55, 71, 79));
		for (int num9 = 1; num9 <= 4; num9++)
		{
			double num10 = actualHeight - num4 - num6 * (double)num9 / 4.0;
			ebUmQaC9ivZ(num, num10, actualWidth - num2, num10, brush_2, 0.5, bool_3: true);
			double value = num8 * (double)num9 / 4.0;
			WstmQKRPfQn(num - 5.0, num10, $"{value:F0}", 8.0, Colors.Gray, HorizontalAlignment.Right);
			double num11 = num + num5 * (double)num9 / 4.0;
			ebUmQaC9ivZ(num11, num3, num11, actualHeight - num4, brush_2, 0.5, bool_3: true);
			double value2 = num7 * (double)num9 / 4.0;
			WstmQKRPfQn(num11, actualHeight - num4 + 5.0, $"{value2:F0}", 8.0, Colors.Gray, HorizontalAlignment.Center);
		}
		if (selectedCheckResult != null)
		{
			SolidColorBrush brush_3 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 152, 0));
			double num12 = actualHeight - num4 - selectedCheckResult.Nz / num8 * num6;
			double num13 = num + selectedCheckResult.Mxy_star / num7 * num5;
			if (!(num12 <= num3) && num12 < actualHeight - num4)
			{
				ebUmQaC9ivZ(num, num12, num13, num12, brush_3, 0.8, bool_3: true);
				WstmQKRPfQn(num - 5.0, num12, $"{selectedCheckResult.Nz:F0}", 8.0, Color.FromRgb(byte.MaxValue, 152, 0), HorizontalAlignment.Right);
			}
			if (num13 > num && num13 < actualWidth - num2)
			{
				ebUmQaC9ivZ(num13, num12, num13, actualHeight - num4, brush_3, 0.8, bool_3: true);
				WstmQKRPfQn(num13, actualHeight - num4 + 5.0, $"{selectedCheckResult.Mxy_star:F1}", 8.0, Color.FromRgb(byte.MaxValue, 152, 0), HorizontalAlignment.Center);
			}
		}
		WstmQKRPfQn(num + 5.0, num3 - 5.0, "Nz (kN)", 9.0, Colors.Gray, HorizontalAlignment.Left);
		WstmQKRPfQn(actualWidth - num2, actualHeight - num4 + 22.0, "Mxy (kNm)", 9.0, Colors.Gray, HorizontalAlignment.Right);
		if (diagramPoints != null && diagramPoints.Count > 1)
		{
			PointCollection pointCollection = new PointCollection();
			foreach (InteractionCurvePoint item in diagramPoints)
			{
				double num14 = num + item.M_kNm / num7 * num5;
				double num15 = actualHeight - num4 - item.N_kN / num8 * num6;
				pointCollection.Add(new Point(num14, num15));
			}
			Polygon element = new Polygon
			{
				Points = pointCollection,
				Fill = new SolidColorBrush(Color.FromArgb(25, 0, 151, 167)),
				Stroke = Brushes.Transparent
			};
			((Panel)DiagramCanvas).Children.Add(element);
			Polyline element2 = new Polyline
			{
				Points = pointCollection,
				Stroke = new SolidColorBrush(Color.FromRgb(0, 151, 167)),
				StrokeThickness = 2.5,
				StrokeLineJoin = PenLineJoin.Round
			};
			((Panel)DiagramCanvas).Children.Add(element2);
		}
		ColumnCheckResult selectedCheckResult2 = z8Hm69j9M3g.SelectedCheckResult;
		if (selectedCheckResult2 != null)
		{
			double num16 = num + selectedCheckResult2.Mxy_star / num7 * num5;
			double num17 = actualHeight - num4 - selectedCheckResult2.Nz / num8 * num6;
			Color color = (selectedCheckResult2.IsPass ? Color.FromRgb(46, 125, 50) : Color.FromRgb(198, 40, 40));
			double double_ = num;
			double double_2 = actualHeight - num4;
			double fS = selectedCheckResult2.FS;
			if (!(fS <= 0.0) && fS < 50.0)
			{
				double num18 = selectedCheckResult2.Mxy_star * fS;
				double num19 = selectedCheckResult2.Nz * fS;
				double num20 = num + num18 / num7 * num5;
				double num21 = actualHeight - num4 - num19 / num8 * num6;
				SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(55, 71, 79));
				ebUmQaC9ivZ(double_, double_2, num20, num21, solidColorBrush, 1.0, bool_3: true);
				Ellipse element3 = new Ellipse
				{
					Width = 8.0,
					Height = 8.0,
					Fill = Brushes.Transparent,
					Stroke = solidColorBrush,
					StrokeThickness = 1.5
				};
				Canvas.SetLeft(element3, num20 - 4.0);
				Canvas.SetTop(element3, num21 - 4.0);
				((Panel)DiagramCanvas).Children.Add(element3);
			}
			Ellipse element4 = new Ellipse
			{
				Width = 12.0,
				Height = 12.0,
				Fill = new SolidColorBrush(color),
				Stroke = Brushes.White,
				StrokeThickness = 2.0,
				Opacity = 0.9
			};
			Canvas.SetLeft(element4, num16 - 6.0);
			Canvas.SetTop(element4, num17 - 6.0);
			((Panel)DiagramCanvas).Children.Add(element4);
			WstmQKRPfQn(num16 + 8.0, num17 - 8.0, $"({selectedCheckResult2.Mxy_star:F1}, {selectedCheckResult2.Nz:F0})", 8.0, (!(color == Color.FromRgb(46, 125, 50))) ? Colors.Red : Colors.Green, HorizontalAlignment.Left);
		}
		else
		{
			if (checkResults == null || checkResults.Count <= 0)
			{
				return;
			}
			foreach (ColumnCheckResult item2 in checkResults)
			{
				double num22 = num + item2.Mxy_star / num7 * num5;
				double num23 = actualHeight - num4 - item2.Nz / num8 * num6;
				Color color2 = (item2.IsPass ? Color.FromRgb(46, 125, 50) : Color.FromRgb(198, 40, 40));
				Ellipse element5 = new Ellipse
				{
					Width = 6.0,
					Height = 6.0,
					Fill = new SolidColorBrush(color2),
					Opacity = 0.4
				};
				Canvas.SetLeft(element5, num22 - 3.0);
				Canvas.SetTop(element5, num23 - 3.0);
				((Panel)DiagramCanvas).Children.Add(element5);
			}
		}
	}

	private void ebUmQaC9ivZ(double double_3, double double_4, double double_5, double double_6, Brush brush_0, double double_7, bool bool_3 = false)
	{
		Line line = new Line
		{
			X1 = double_3,
			Y1 = double_4,
			X2 = double_5,
			Y2 = double_6,
			Stroke = brush_0,
			StrokeThickness = double_7
		};
		if (bool_3)
		{
			line.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 3.0 });
		}
		((Panel)DiagramCanvas).Children.Add(line);
	}

	private void WstmQKRPfQn(double double_3, double double_4, string string_0, double double_5, Color color_0, HorizontalAlignment horizontalAlignment_0, double double_6 = 0.0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = double_5,
			Foreground = new SolidColorBrush(color_0)
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double width = desiredSize.Width;
		desiredSize = textBlock.DesiredSize;
		double height = desiredSize.Height;
		double length = double_3;
		if (horizontalAlignment_0 != HorizontalAlignment.Right)
		{
			if (horizontalAlignment_0 == HorizontalAlignment.Center)
			{
				length = double_3 - width / 2.0;
			}
		}
		else
		{
			length = double_3 - width;
		}
		if (double_6 != 0.0)
		{
			textBlock.RenderTransform = new RotateTransform(double_6, width / 2.0, height / 2.0);
		}
		Canvas.SetLeft(textBlock, length);
		Canvas.SetTop(textBlock, double_4);
		((Panel)DiagramCanvas).Children.Add(textBlock);
	}

	private void XytmQEZdkmq(object sender, SizeChangedEventArgs e)
	{
		ix7mQYbZdQh();
	}

	private void yMZmQ4rZI9T(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)PlanCanvas);
		double num = cUtm6xyI7gu;
		double num2 = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
		cUtm6xyI7gu = Math.Max(0.2, Math.Min(10.0, cUtm6xyI7gu * num2));
		QU0m6me1KxY = position.X - (position.X - QU0m6me1KxY) * (cUtm6xyI7gu / num);
		Vmhm6jT82Fv = position.Y - (position.Y - Vmhm6jT82Fv) * (cUtm6xyI7gu / num);
		ix7mQYbZdQh();
		e.Handled = true;
	}

	private void wgwmQoTq9Zd(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		f5sm6NJhsfI = e.GetPosition((IInputElement)PlanCanvas);
		wrym6cl9BIp = true;
		((UIElement)PlanCanvas).CaptureMouse();
	}

	private void vyCmQkdCNDX(object sender, MouseButtonEventArgs e)
	{
		wrym6cl9BIp = false;
		((UIElement)PlanCanvas).ReleaseMouseCapture();
	}

	private void wXCmQAZDD5x(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (wrym6cl9BIp)
		{
			Point position = e.GetPosition((IInputElement)PlanCanvas);
			QU0m6me1KxY += position.X - f5sm6NJhsfI.X;
			Vmhm6jT82Fv += position.Y - f5sm6NJhsfI.Y;
			f5sm6NJhsfI = position;
			ix7mQYbZdQh();
		}
	}

	private void T6GmQF53Si9(object sender, MouseButtonEventArgs e)
	{
		if (e.ClickCount == 2)
		{
			cUtm6xyI7gu = 1.0;
			QU0m6me1KxY = 0.0;
			Vmhm6jT82Fv = 0.0;
			ix7mQYbZdQh();
		}
	}

	private void ix7mQYbZdQh()
	{
		if (PlanCanvas == null)
		{
			return;
		}
		((Panel)PlanCanvas).Children.Clear();
		List<ColumnPlanItem> planColumnItems = z8Hm69j9M3g.PlanColumnItems;
		if (planColumnItems == null || planColumnItems.Count == 0)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)PlanCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)PlanCanvas).ActualHeight;
		if (!(actualWidth >= 100.0) || !(actualHeight >= 100.0))
		{
			return;
		}
		double num = 80.0;
		double num2 = 40.0;
		double num3 = 60.0;
		double num4 = 40.0;
		double num5 = actualWidth - num - num2;
		double num6 = actualHeight - num3 - num4;
		double num7 = planColumnItems.Min((ColumnPlanItem c) => c.X);
		double num8 = planColumnItems.Max((ColumnPlanItem c) => c.X);
		double num9 = planColumnItems.Min((ColumnPlanItem c) => c.Y);
		double num10 = planColumnItems.Max((ColumnPlanItem c) => c.Y);
		double num11 = num8 - num7;
		double num12 = num10 - num9;
		if (!(num11 >= 0.1))
		{
			num11 = 1.0;
		}
		if (!(num12 >= 0.1))
		{
			num12 = 1.0;
		}
		double val = num5 / num11;
		double val2 = num6 / num12;
		double num13 = Math.Min(val, val2) * 0.85;
		double EmevaEgyAeC = num13 * cUtm6xyI7gu;
		double qT9vaapATsn = num + num5 / 2.0 + QU0m6me1KxY;
		double dGRva4g0CIe = num3 + num6 / 2.0 + Vmhm6jT82Fv;
		double q3tvaKrByQQ = (num7 + num8) / 2.0;
		double oy7vaoABSo3 = (num9 + num10) / 2.0;
		SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(55, 65, 75));
		Color color_ = Color.FromRgb(120, 140, 160);
		Color color = Color.FromRgb(180, 200, 220);
		double num14 = 12.0;
		List<double> list_ = (from v in planColumnItems.Select((ColumnPlanItem c) => c.X).Distinct()
			orderby v
			select v).ToList();
		List<double> list_2 = (from v in planColumnItems.Select((ColumnPlanItem c) => c.Y).Distinct()
			orderby v
			select v).ToList();
		List<double> list = ((z8Hm69j9M3g.GridXs != null && z8Hm69j9M3g.GridXs.Count > 0) ? z8Hm69j9M3g.GridXs : UvDmQdWAmmH(list_, 0.05));
		List<double> list2 = ((z8Hm69j9M3g.GridYs == null || z8Hm69j9M3g.GridYs.Count <= 0) ? UvDmQdWAmmH(list_2, 0.05) : z8Hm69j9M3g.GridYs);
		double num15 = num3 - 35.0;
		double num16 = num - 40.0;
		if (z8Hm69j9M3g.ShowPlanGrid)
		{
			for (int num17 = 0; num17 < list.Count; num17++)
			{
				double num18 = Xk6m6ltuMlb(list[num17]);
				string string_ = ((z8Hm69j9M3g.GridXNames == null || num17 >= z8Hm69j9M3g.GridXNames.Count) ? (num17 + 1).ToString() : z8Hm69j9M3g.GridXNames[num17]);
				hc8mQp7EquD(num18, num15, string_, color_);
				double double_ = num15 + num14;
				A8lmQzcWUtY((Canvas)PlanCanvas, num18, double_, num18, actualHeight - num4 + 10.0, brush_, 0.5, bool_3: true);


			}
			for (int num19 = 0; num19 < list2.Count; num19++)
			{
				double num20 = WH0m6M5RDCK(list2[num19]);
				string string_2 = ((z8Hm69j9M3g.GridYNames == null || num19 >= z8Hm69j9M3g.GridYNames.Count) ? ((char)(65 + num19)).ToString() : z8Hm69j9M3g.GridYNames[num19]);
				hc8mQp7EquD(num16, num20, string_2, color_);
				double double_2 = num16 + num14;
				A8lmQzcWUtY((Canvas)PlanCanvas, double_2, num20, actualWidth - num2 + 10.0, num20, brush_, 0.5, bool_3: true);
			}
		}
		if (z8Hm69j9M3g.ShowPlanDim && list.Count > 1)
		{
			double num21 = num15 + num14 + 10.0;
			for (int num22 = 1; num22 < list.Count; num22++)
			{
				double num23 = Xk6m6ltuMlb(list[num22 - 1]);
				double num24 = Xk6m6ltuMlb(list[num22]);
				double value = Math.Abs(list[num22] - list[num22 - 1]);
				if (Math.Abs(num24 - num23) >= 20.0)
				{
					A8lmQzcWUtY((Canvas)PlanCanvas, num23, num21, num24, num21, new SolidColorBrush(color), 0.8);
					A8lmQzcWUtY((Canvas)PlanCanvas, num23, num21 - 4.0, num23, num21 + 4.0, new SolidColorBrush(color), 0.8);
					A8lmQzcWUtY((Canvas)PlanCanvas, num24, num21 - 4.0, num24, num21 + 4.0, new SolidColorBrush(color), 0.8);
					FhXmQteOgXE((num23 + num24) / 2.0, num21 - 12.0, $"{value:F2}m", 9.0, color, bool_3: true);
				}
			}
		}
		if (z8Hm69j9M3g.ShowPlanDim && list2.Count > 1)
		{
			double num25 = num16 + num14 + 10.0;
			for (int num26 = 1; num26 < list2.Count; num26++)
			{
				double num27 = WH0m6M5RDCK(list2[num26 - 1]);
				double num28 = WH0m6M5RDCK(list2[num26]);
				double value2 = Math.Abs(list2[num26] - list2[num26 - 1]);
				if (Math.Abs(num27 - num28) >= 20.0)
				{
					A8lmQzcWUtY((Canvas)PlanCanvas, num25, num28, num25, num27, new SolidColorBrush(color), 0.8);
					A8lmQzcWUtY((Canvas)PlanCanvas, num25 - 4.0, num27, num25 + 4.0, num27, new SolidColorBrush(color), 0.8);
					A8lmQzcWUtY((Canvas)PlanCanvas, num25 - 4.0, num28, num25 + 4.0, num28, new SolidColorBrush(color), 0.8);
					FhXmQteOgXE(num25 - 8.0, (num27 + num28) / 2.0, $"{value2:F2}m", 9.0, color, bool_3: true, 90.0);
				}
			}
		}
		double num29 = EmevaEgyAeC / 1000.0;
		double val3 = 12.0;
		foreach (ColumnPlanItem item in planColumnItems)
		{
			double num30 = Xk6m6ltuMlb(item.X);
			double num31 = WH0m6M5RDCK(item.Y);
			double num32 = Math.Max(item.Cx * num29, val3);
			double num33 = Math.Max(item.Cy * num29, val3);
			Color color2;
			if (item.IsPass)
			{
				color2 = (item.IsOverSteelRatio ? Color.FromArgb(180, byte.MaxValue, 152, 0) : Color.FromArgb(180, 46, 125, 50));
			}
			else
			{
				color2 = Color.FromArgb(180, 198, 40, 40);
			}
			Rectangle element = new Rectangle
			{
				Width = num32,
				Height = num33,
				Fill = new SolidColorBrush(color2),
				Stroke = new SolidColorBrush(Color.FromRgb(180, 200, 220)),
				StrokeThickness = 1.2
			};
			Canvas.SetLeft(element, num30 - num32 / 2.0);
			Canvas.SetTop(element, num31 - num33 / 2.0);
			((Panel)PlanCanvas).Children.Add(element);
			double num34 = num31 + num33 / 2.0 + 3.0;
			List<string> list3 = new List<string>();
			if (z8Hm69j9M3g.ShowPlanLabel)
			{
				list3.Add(item.Label + " (" + item.OriginalName + ")");
			}
			if (z8Hm69j9M3g.ShowPlanSection)
			{
				list3.Add(item.SectionDisplay);
			}
			if (z8Hm69j9M3g.ShowPlanRebar)
			{
				list3.Add(item.RebarDisplay);
			}
			if (z8Hm69j9M3g.ShowPlanFS)
			{
				list3.Add($"FS={item.FS:F2}");
			}
			if (z8Hm69j9M3g.ShowPlanSteelRatio)
			{
				list3.Add($"μ={item.SteelRatio:F2}%");
			}
			Color color3 = (item.IsPass ? Color.FromRgb(160, 210, 160) : Color.FromRgb(byte.MaxValue, 130, 130));
			for (int num35 = 0; num35 < list3.Count; num35++)
			{
				FhXmQteOgXE(num30, num34 + (double)(num35 * 12), list3[num35], 8.5, (num35 == 0) ? Colors.White : color3, num35 == 0);
			}
		}
		FhXmQteOgXE(actualWidth - 50.0, actualHeight - 15.0, $"Zoom: {cUtm6xyI7gu:F0}%".Replace("Zoom: ", "×"), 8.0, Color.FromRgb(100, 120, 140));
	
		double WH0m6M5RDCK(double num36)
				{
					return dGRva4g0CIe - (num36 - oy7vaoABSo3) * EmevaEgyAeC;
				}
	
		double Xk6m6ltuMlb(double num36)
				{
					return qT9vaapATsn + (num36 - q3tvaKrByQQ) * EmevaEgyAeC;
				}
	}

	private List<double> UvDmQdWAmmH(List<double> list_0, double double_3)
	{
		List<double> list = new List<double>();
		foreach (double item in list_0)
		{
			if (list.Count == 0 || Math.Abs(item - list.Last()) > double_3)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void hc8mQp7EquD(double double_3, double double_4, string string_0, Color color_0)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		double num = 12.0;
		Ellipse element = new Ellipse
		{
			Width = 24.0,
			Height = 24.0,
			Stroke = new SolidColorBrush(color_0),
			StrokeThickness = 1.5,
			Fill = Brushes.Transparent
		};
		Canvas.SetLeft(element, double_3 - num);
		Canvas.SetTop(element, double_4 - num);
		((Panel)PlanCanvas).Children.Add(element);
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = 10.0,
			Foreground = new SolidColorBrush(color_0),
			FontWeight = FontWeights.Bold
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		Canvas.SetLeft(textBlock, double_3 - desiredSize.Width / 2.0);
		desiredSize = textBlock.DesiredSize;
		Canvas.SetTop(textBlock, double_4 - desiredSize.Height / 2.0);
		((Panel)PlanCanvas).Children.Add(textBlock);
	}

	private void FhXmQteOgXE(double double_3, double double_4, string string_0, double double_5, Color color_0, bool bool_3 = false, double double_6 = 0.0)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = double_5,
			Foreground = new SolidColorBrush(color_0),
			FontWeight = ((!bool_3) ? FontWeights.Normal : FontWeights.SemiBold)
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double width = desiredSize.Width;
		desiredSize = textBlock.DesiredSize;
		double height = desiredSize.Height;
		if (double_6 != 0.0)
		{
			textBlock.RenderTransform = new RotateTransform(double_6, width / 2.0, height / 2.0);
		}
		Canvas.SetLeft(textBlock, double_3 - width / 2.0);
		Canvas.SetTop(textBlock, double_4 - height / 2.0);
		((Panel)PlanCanvas).Children.Add(textBlock);
	}

	private void A8lmQzcWUtY(Canvas canvas_0, double double_3, double double_4, double double_5, double double_6, Brush brush_0, double double_7, bool bool_3 = false)
	{
		Line line = new Line
		{
			X1 = double_3,
			Y1 = double_4,
			X2 = double_5,
			Y2 = double_6,
			Stroke = brush_0,
			StrokeThickness = double_7
		};
		if (bool_3)
		{
			line.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 3.0 });
		}
		canvas_0.Children.Add(line);
	}

	private void Lvim6VF2IlG(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: FilterOptionItem dataContext } checkBox))
		{
			return;
		}
		DataGrid dataGrid = Ytim6n2glnq<DataGrid>((DependencyObject)(object)checkBox);
		if (dataGrid == null || !dataGrid.SelectedItems.Contains(dataContext))
		{
			return;
		}
		bool valueOrDefault = checkBox.IsChecked == true;
		foreach (FilterOptionItem selectedItem in dataGrid.SelectedItems)
		{
			selectedItem.IsSelected = valueOrDefault;
		}
	}

	private static T Ytim6n2glnq<T>(DependencyObject dependencyObject_0) where T : DependencyObject
	{
		DependencyObject parent = VisualTreeHelper.GetParent(dependencyObject_0);
		if (parent != null)
		{
			T val = (T)(object)((parent is T) ? parent : null);
			if (val == null)
			{
				return Ytim6n2glnq<T>(parent);
			}
			return val;
		}
		return default;
	}


	[CompilerGenerated]
	private void A7tm6H1vRio()
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			Hide();
		}));
	}

	[CompilerGenerated]
	private void eK3m6U7Xcnf()
	{
		Hide();
	}

	[CompilerGenerated]
	private void EiFm6LnF0QZ()
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((DispatcherPriority)3, (Delegate)(Action)(() =>
		{
			Show();
			Topmost = true;
			Topmost = false;
			Activate();
			Focus();
			Keyboard.Focus(this);
		}));
	}

	[CompilerGenerated]
	private void REJm6CeLtNy()
	{
		Show();
		Topmost = true;
		Topmost = false;
		Activate();
		Focus();
		Keyboard.Focus(this);
	}

	[CompilerGenerated]
	private void u0jm6i0vWtY(object sender, RoutedEventArgs e)
	{
		gvSmQ1iL7oe();
	}

	[CompilerGenerated]
	private void v48m6eEJlxa(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Cx" || e.PropertyName == "Cy" || e.PropertyName == "Cover" || e.PropertyName == "BarDiameter" || e.PropertyName == "Nx" || e.PropertyName == "Ny")
		{
			gvSmQ1iL7oe();
		}
		if (e.PropertyName == "DiagramPoints" || e.PropertyName == "CheckResults" || e.PropertyName == "SelectedCheckResult")
		{
			ERwmQgkeUX9();
		}
		if (e.PropertyName == "PlanColumnItems")
		{
			ix7mQYbZdQh();
		}
	}

	internal static bool L5dMJB6vHoiYoLN0UhmY()
	{
		return iKaSp36vsTEV4eoFGJSP == null;
	}
}
