using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalCauThang;

public partial class AnalyticalCauThangWindow : BaseWindow, IComponentConnector
{
	private double iCYjRQl0BRt = 30.0;

	private double yrnjR6hBNNe = 45.0;

	private double wOljRrFvROl = 0.08;

	private double TDMjRXlBpTm;

	private double MkKjR06LgOH;

	private bool vewjR2jmHOD;

	private bool Ct4jRfXF2JM;

	private Point hOBjRINQd42;

	private bool DeHjRy1xXjH;

	private static object f966IV6fZqRo4sGrTyAf;

	public AnalyticalCauThangWindow()
	{
		InitializeComponent();
		Loaded += tIQjRxjynco;
	}

	private void tIQjRxjynco(object sender, RoutedEventArgs e)
	{
		if (DataContext is AnalyticalCauThangViewModel analyticalCauThangViewModel)
		{
			analyticalCauThangViewModel.OnPreviewUpdated += mcujRZkeRxs;
		}
		oiVjRjf4kZ7(null, null);
	}

	private void wdQjRmAK0Yv(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void oiVjRjf4kZ7(object sender, RoutedEventArgs e)
	{
		iCYjRQl0BRt = 30.0;
		yrnjR6hBNNe = 45.0;
		TDMjRXlBpTm = 0.0;
		MkKjR06LgOH = 0.0;
		zVZjRcDvWDK();
		mcujRZkeRxs();
	}

	private void xE6jRNpLGX3(object sender, SizeChangedEventArgs e)
	{
		mcujRZkeRxs();
	}

	private void zVZjRcDvWDK()
	{
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		if (!(DataContext is AnalyticalCauThangViewModel analyticalCauThangViewModel))
		{
			return;
		}
		StairAnalyticalLayout stairAnalyticalLayout = analyticalCauThangViewModel.KejjZNegJ2G();
		if (stairAnalyticalLayout == null || stairAnalyticalLayout.Panels.Count == 0)
		{
			return;
		}
		List<StairPoint3D> list = new List<StairPoint3D>();
		foreach (StairPanel panel in stairAnalyticalLayout.Panels)
		{
			list.AddRange(panel.Points);
		}
		foreach (StairLine line in stairAnalyticalLayout.Lines)
		{
			list.Add(line.P1);
			list.Add(line.P2);
		}
		if (list.Count == 0)
		{
			return;
		}
		double num = list.Min((StairPoint3D p) => p.X);
		double num2 = list.Max((StairPoint3D p) => p.X);
		double num3 = list.Min((StairPoint3D p) => p.Y);
		double num4 = list.Max((StairPoint3D p) => p.Y);
		double num5 = list.Min((StairPoint3D p) => p.Z);
		double num6 = list.Max((StairPoint3D p) => p.Z);
		double num7 = (num + num2) / 2.0;
		double num8 = (num3 + num4) / 2.0;
		double num9 = (num5 + num6) / 2.0;
		double num10 = double.MaxValue;
		double num11 = double.MinValue;
		double num12 = double.MaxValue;
		double num13 = double.MinValue;
		foreach (StairPoint3D item in list)
		{
			Point val = SRMjRT2hEpm(item.X - num7, item.Y - num8, item.Z - num9);
			if (!(val.X >= num10))
			{
				num10 = val.X;
			}
			if (!(val.X <= num11))
			{
				num11 = val.X;
			}
			if (!(val.Y >= num12))
			{
				num12 = val.Y;
			}
			if (val.Y > num13)
			{
				num13 = val.Y;
			}
		}
		double num14 = ((((FrameworkElement)Canvas3D).ActualWidth <= 50.0) ? 450.0 : ((FrameworkElement)Canvas3D).ActualWidth);
		double num15 = ((((FrameworkElement)Canvas3D).ActualHeight <= 50.0) ? 500.0 : ((FrameworkElement)Canvas3D).ActualHeight);
		double num16 = num11 - num10;
		double num17 = num13 - num12;
		if (!(num16 >= 1.0))
		{
			num16 = 1.0;
		}
		if (!(num17 >= 1.0))
		{
			num17 = 1.0;
		}
		wOljRrFvROl = Math.Min((num14 - 80.0) / num16, (num15 - 80.0) / num17);
		if (!(wOljRrFvROl >= 0.001))
		{
			wOljRrFvROl = 0.05;
		}
	}

	private Point SRMjRT2hEpm(double double_5, double double_6, double double_7)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		double num = iCYjRQl0BRt * Math.PI / 180.0;
		double num2 = yrnjR6hBNNe * Math.PI / 180.0;
		double num3 = double_5 * Math.Cos(num2) - double_6 * Math.Sin(num2);
		double num4 = double_5 * Math.Sin(num2) + double_6 * Math.Cos(num2);
		double num5 = num3;
		double num6 = num4 * Math.Sin(num) - double_7 * Math.Cos(num);
		return new Point(num5, num6);
	}

	private Point hiMjR3A4mwx(StairPoint3D stairPoint3D_0, double double_5, double double_6, double double_7, double double_8, double double_9)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Point val = SRMjRT2hEpm(stairPoint3D_0.X - double_5, stairPoint3D_0.Y - double_6, stairPoint3D_0.Z - double_7);
		double num = double_8 / 2.0 + val.X * wOljRrFvROl + TDMjRXlBpTm;
		double num2 = double_9 / 2.0 + val.Y * wOljRrFvROl + MkKjR06LgOH;
		return new Point(num, num2);
	}

	private void mcujRZkeRxs()
	{
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Unknown result type (might be due to invalid IL or missing references)
		if (Canvas3D == null)
		{
			return;
		}
		((Panel)Canvas3D).Children.Clear();
		if (!(DataContext is AnalyticalCauThangViewModel analyticalCauThangViewModel))
		{
			return;
		}
		StairAnalyticalLayout stairAnalyticalLayout = analyticalCauThangViewModel.KejjZNegJ2G();
		if (stairAnalyticalLayout == null)
		{
			return;
		}
		double double_ = ((!(((FrameworkElement)Canvas3D).ActualWidth <= 10.0)) ? ((FrameworkElement)Canvas3D).ActualWidth : 450.0);
		double double_2 = ((((FrameworkElement)Canvas3D).ActualHeight <= 10.0) ? 500.0 : ((FrameworkElement)Canvas3D).ActualHeight);
		List<StairPoint3D> list = new List<StairPoint3D>();
		foreach (StairPanel panel in stairAnalyticalLayout.Panels)
		{
			list.AddRange(panel.Points);
		}
		foreach (StairLine line in stairAnalyticalLayout.Lines)
		{
			list.Add(line.P1);
			list.Add(line.P2);
		}
		double double_3 = ((list.Count <= 0) ? 0.0 : ((list.Min((StairPoint3D p) => p.X) + list.Max((StairPoint3D p) => p.X)) / 2.0));
		double double_4 = ((list.Count > 0) ? ((list.Min((StairPoint3D p) => p.Y) + list.Max((StairPoint3D p) => p.Y)) / 2.0) : 0.0);
		double double_5 = ((list.Count <= 0) ? 0.0 : ((list.Min((StairPoint3D p) => p.Z) + list.Max((StairPoint3D p) => p.Z)) / 2.0));
		Brush brush = new SolidColorBrush(Color.FromArgb(80, 74, 159, 229));
		Brush brush2 = new SolidColorBrush(Color.FromRgb(74, 159, 229));
		Brush brush3 = new SolidColorBrush(Color.FromArgb(80, 39, 174, 96));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(39, 174, 96));
		foreach (StairPanel panel2 in stairAnalyticalLayout.Panels)
		{
			if (panel2.Points.Count < 3)
			{
				continue;
			}
			Polygon polygon = new Polygon
			{
				Fill = ((panel2.Type != StairPanelType.Flight) ? brush3 : brush),
				Stroke = ((panel2.Type == StairPanelType.Flight) ? brush2 : brush4),
				StrokeThickness = 1.5,
				StrokeLineJoin = PenLineJoin.Round
			};
			foreach (StairPoint3D point in panel2.Points)
			{
				Point value = hiMjR3A4mwx(point, double_3, double_4, double_5, double_, double_2);
				polygon.Points.Add(value);
			}
			((Panel)Canvas3D).Children.Add(polygon);
		}
		Brush brush5 = new SolidColorBrush(Color.FromRgb(243, 156, 18));
		Brush brush6 = new SolidColorBrush(Color.FromRgb(41, 128, 185));
		Brush brush7 = new SolidColorBrush(Color.FromRgb(142, 68, 173));
		foreach (StairLine line2 in stairAnalyticalLayout.Lines)
		{
			Point val = hiMjR3A4mwx(line2.P1, double_3, double_4, double_5, double_, double_2);
			Point val2 = hiMjR3A4mwx(line2.P2, double_3, double_4, double_5, double_, double_2);
			Brush stroke = brush5;
			if (line2.Type != StairLineType.Column)
			{
				if (line2.Type == StairLineType.FlightBeam)
				{
					stroke = brush7;
				}
			}
			else
			{
				stroke = brush6;
			}
			Line element = new Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Stroke = stroke,
				StrokeThickness = 2.5,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round
			};
			((Panel)Canvas3D).Children.Add(element);
		}
		Point point_ = hiMjR3A4mwx(stairAnalyticalLayout.MarkPoint, double_3, double_4, double_5, double_, double_2);
		double num = 5.0;
		Ellipse element2 = new Ellipse
		{
			Width = 10.0,
			Height = 10.0,
			Fill = new SolidColorBrush(Color.FromRgb(231, 76, 60)),
			Stroke = Brushes.White,
			StrokeThickness = 1.5
		};
		Canvas.SetLeft(element2, point_.X - num);
		Canvas.SetTop(element2, point_.Y - num);
		((Panel)Canvas3D).Children.Add(element2);
		double num2 = 300.0;
		Point point_2 = hiMjR3A4mwx(new StairPoint3D(num2, 0.0, 0.0), double_3, double_4, double_5, double_, double_2);
		Point point_3 = hiMjR3A4mwx(new StairPoint3D(0.0, num2, 0.0), double_3, double_4, double_5, double_, double_2);
		Point point_4 = hiMjR3A4mwx(new StairPoint3D(0.0, 0.0, num2), double_3, double_4, double_5, double_, double_2);
		mqOjRbb14Ev(point_, point_2, Color.FromRgb(231, 76, 60), "X");
		mqOjRbb14Ev(point_, point_3, Color.FromRgb(46, 204, 113), "Y");
		mqOjRbb14Ev(point_, point_4, Color.FromRgb(52, 152, 219), "Z");
		if (stairAnalyticalLayout.BoundaryMarkers != null && stairAnalyticalLayout.BoundaryMarkers.Count > 0)
		{
			foreach (var boundaryMarker in stairAnalyticalLayout.BoundaryMarkers)
			{
				Point val3 = hiMjR3A4mwx(boundaryMarker.Point, double_3, double_4, double_5, double_, double_2);
				Border element3 = new Border
				{
					Width = 18.0,
					Height = 18.0,
					CornerRadius = new CornerRadius(9.0),
					Background = new SolidColorBrush(Color.FromArgb(230, 230, 126, 34)),
					BorderBrush = Brushes.White,
					BorderThickness = new Thickness(1.2),
					Child = new TextBlock
					{
						Text = boundaryMarker.Label,
						Foreground = Brushes.White,
						FontSize = 10.0,
						FontWeight = FontWeights.Bold,
						HorizontalAlignment = HorizontalAlignment.Center,
						VerticalAlignment = VerticalAlignment.Center
					}
				};
				Canvas.SetLeft(element3, val3.X - 9.0);
				Canvas.SetTop(element3, val3.Y - 9.0);
				((Panel)Canvas3D).Children.Add(element3);
			}
		}
		Wo9jRRA2rDG(stairAnalyticalLayout, double_3, double_4, double_5, double_, double_2);
		string value2;
		if (analyticalCauThangViewModel.IsTwoFlightMode)
		{
			value2 = $"bw1={Math.Round(stairAnalyticalLayout.Flight1Width)}mm, bw2={Math.Round(stairAnalyticalLayout.Flight2Width)}mm";
		}
		else
		{
			value2 = (analyticalCauThangViewModel.IsFourFlightMode ? $"Lv1={Math.Round(stairAnalyticalLayout.Flight1Length)}mm, Lv4={Math.Round(stairAnalyticalLayout.Flight4Length)}mm | bw1..4={Math.Round(stairAnalyticalLayout.Flight1Width)}/{Math.Round(stairAnalyticalLayout.Flight2Width)}/{Math.Round(stairAnalyticalLayout.Flight3Width)}/{Math.Round(stairAnalyticalLayout.Flight4Width)}mm" : $"bw1={Math.Round(stairAnalyticalLayout.Flight1Width)}mm, bw2={Math.Round(stairAnalyticalLayout.Flight2Width)}mm, bw3={Math.Round(stairAnalyticalLayout.Flight3Width)}mm");
		}
		TextBlock element4 = new TextBlock
		{
			Text = $"Cas {stairAnalyticalLayout.ActiveCase} | L={stairAnalyticalLayout.Length}mm, W={stairAnalyticalLayout.Width}mm, H={stairAnalyticalLayout.Height}mm | {value2}\nTải trọng: Vế (DL={stairAnalyticalLayout.EffectiveDeadLoadFlight:F2}, LL={stairAnalyticalLayout.EffectiveLiveLoad:F2} kN/m²) | CN (DL={stairAnalyticalLayout.EffectiveDeadLoadLanding:F2}, LL={stairAnalyticalLayout.EffectiveLiveLoad:F2} kN/m²)",
			Foreground = new SolidColorBrush(Color.FromRgb(170, 170, 170)),
			FontSize = 11.0,
			FontWeight = FontWeights.Medium
		};
		Canvas.SetLeft(element4, 10.0);
		Canvas.SetTop(element4, 10.0);
		((Panel)Canvas3D).Children.Add(element4);
	}

	private void HayjRP6lOk9(object sender, RoutedEventArgs e)
	{
		mcujRZkeRxs();
	}

	private void Wo9jRRA2rDG(StairAnalyticalLayout stairAnalyticalLayout_0, double double_5, double double_6, double double_7, double double_8, double double_9)
	{
		//IL_0d61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7d: Unknown result type (might be due to invalid IL or missing references)
		if ((ChkShowDimBox != null && ((ToggleButton)ChkShowDimBox).IsChecked == false) || stairAnalyticalLayout_0 == null)
		{
			return;
		}
		object dataContext = DataContext;
		AnalyticalCauThangViewModel oHrBN5FQCEl = dataContext as AnalyticalCauThangViewModel;
		if (oHrBN5FQCEl == null)
		{
			return;
		}
		List<StairPoint3D> list = new List<StairPoint3D>();
		foreach (StairPanel panel in stairAnalyticalLayout_0.Panels)
		{
			list.AddRange(panel.Points);
		}
		foreach (StairLine line in stairAnalyticalLayout_0.Lines)
		{
			list.Add(line.P1);
			list.Add(line.P2);
		}
		if (list.Count == 0)
		{
			return;
		}
		double double_10 = list.Min((StairPoint3D p) => p.X);
		double double_11 = list.Max((StairPoint3D p) => p.X);
		double double_12 = list.Min((StairPoint3D p) => p.Y);
		double double_13 = list.Max((StairPoint3D p) => p.Y);
		double double_14 = list.Min((StairPoint3D p) => p.Z);
		double double_15 = list.Max((StairPoint3D p) => p.Z);
		StairPoint3D bBsKMWj3VEBtMJS8gHa6 = new StairPoint3D(double_10, double_12, double_14);
		StairPoint3D bBsKMWj3VEBtMJS8gHa7 = new StairPoint3D(double_11, double_12, double_14);
		StairPoint3D bBsKMWj3VEBtMJS8gHa8 = new StairPoint3D(double_11, double_13, double_14);
		StairPoint3D bBsKMWj3VEBtMJS8gHa9 = new StairPoint3D(double_10, double_13, double_14);
		StairPoint3D bBsKMWj3VEBtMJS8gHa10 = new StairPoint3D(double_10, double_12, double_15);
		StairPoint3D bBsKMWj3VEBtMJS8gHa11 = new StairPoint3D(double_11, double_12, double_15);
		StairPoint3D bBsKMWj3VEBtMJS8gHa12 = new StairPoint3D(double_11, double_13, double_15);
		StairPoint3D bBsKMWj3VEBtMJS8gHa13 = new StairPoint3D(double_10, double_13, double_15);
		List<(StairPoint3D, StairPoint3D)> list2 = new List<(StairPoint3D, StairPoint3D)>
		{
			(bBsKMWj3VEBtMJS8gHa6, bBsKMWj3VEBtMJS8gHa7),
			(bBsKMWj3VEBtMJS8gHa7, bBsKMWj3VEBtMJS8gHa8),
			(bBsKMWj3VEBtMJS8gHa8, bBsKMWj3VEBtMJS8gHa9),
			(bBsKMWj3VEBtMJS8gHa9, bBsKMWj3VEBtMJS8gHa6),
			(bBsKMWj3VEBtMJS8gHa10, bBsKMWj3VEBtMJS8gHa11),
			(bBsKMWj3VEBtMJS8gHa11, bBsKMWj3VEBtMJS8gHa12),
			(bBsKMWj3VEBtMJS8gHa12, bBsKMWj3VEBtMJS8gHa13),
			(bBsKMWj3VEBtMJS8gHa13, bBsKMWj3VEBtMJS8gHa10),
			(bBsKMWj3VEBtMJS8gHa6, bBsKMWj3VEBtMJS8gHa10),
			(bBsKMWj3VEBtMJS8gHa7, bBsKMWj3VEBtMJS8gHa11),
			(bBsKMWj3VEBtMJS8gHa8, bBsKMWj3VEBtMJS8gHa12),
			(bBsKMWj3VEBtMJS8gHa9, bBsKMWj3VEBtMJS8gHa13)
		};
		Brush stroke = new SolidColorBrush(Color.FromArgb(64, 74, 159, 229));
		DoubleCollection strokeDashArray = new DoubleCollection { 3.0, 3.0 };
		foreach (var item in list2)
		{
			Point val = hiMjR3A4mwx(item.Item1, double_5, double_6, double_7, double_8, double_9);
			Point val2 = hiMjR3A4mwx(item.Item2, double_5, double_6, double_7, double_8, double_9);
			Line element = new Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Stroke = stroke,
				StrokeThickness = 0.8,
				StrokeDashArray = strokeDashArray
			};
			((Panel)Canvas3D).Children.Add(element);
		}
		int CjNBNuweyJP = stairAnalyticalLayout_0.ActiveCase;
		double L = oHrBN5FQCEl.Length;
		double W = oHrBN5FQCEl.Width;
		double height = oHrBN5FQCEl.Height;
		double landingWidth = oHrBN5FQCEl.LandingWidth;
		double landing1Height = oHrBN5FQCEl.Landing1Height;
		double landing2Height = oHrBN5FQCEl.Landing2Height;
		double num = ((oHrBN5FQCEl.Landing3Height <= 0.0) ? oHrBN5FQCEl.Landing2Height : oHrBN5FQCEl.Landing3Height);
		double distanceA = oHrBN5FQCEl.DistanceA1;
		double distanceA2 = oHrBN5FQCEl.DistanceA2;
		double num2 = (W - distanceA) / 2.0;
		if (num2 <= 0.0)
		{
			num2 = W / 2.0;
		}
		double num3 = ((stairAnalyticalLayout_0.Flight1Width <= 0.0) ? num2 : stairAnalyticalLayout_0.Flight1Width);
		double num4;
		if (stairAnalyticalLayout_0.Flight2Width <= 0.0)
		{
			num4 = (oHrBN5FQCEl.IsTwoFlightMode ? num2 : Math.Max(100.0, landingWidth - distanceA2));
		}
		else
		{
			num4 = stairAnalyticalLayout_0.Flight2Width;
		}
		double num5;
		if (stairAnalyticalLayout_0.Flight3Width <= 0.0)
		{
			num5 = (oHrBN5FQCEl.IsFourFlightMode ? Math.Max(100.0, landingWidth - distanceA2) : num2);
		}
		else
		{
			num5 = stairAnalyticalLayout_0.Flight3Width;
		}
		double num6;
		if (stairAnalyticalLayout_0.Flight4Width <= 0.0)
		{
			num6 = ((!oHrBN5FQCEl.IsFourFlightMode) ? num2 : Math.Max(100.0, landingWidth - distanceA2));
		}
		else
		{
			num6 = stairAnalyticalLayout_0.Flight4Width;
		}
		double num7 = ((stairAnalyticalLayout_0.Flight1Length <= 0.0) ? Math.Max(100.0, L * 0.4) : stairAnalyticalLayout_0.Flight1Length);
		double num8 = ((stairAnalyticalLayout_0.Flight4Length <= 0.0) ? Math.Max(100.0, (W - num3 - num5) * 0.6) : stairAnalyticalLayout_0.Flight4Length);
		Color color_ = Color.FromRgb(192, 196, 212);
		Color color_2 = Color.FromRgb(74, 159, 229);
		if (oHrBN5FQCEl.IsFourFlightMode)
		{
			double num9 = num7 + landingWidth;
			double num10 = Math.Max(num3 + 100.0, W - num5);
			double num11 = num10 + num5;
			double num12 = Math.Max(L, landingWidth + num6 + 100.0);
			double num13 = num9 - num12;
			double double_16 = num10 - num8;
			aaGjRJcv3Py(Vi7jRwDJ7KG(0.0, 0.0, 0.0), Vi7jRwDJ7KG(num7, 0.0, landing1Height), $"Lv1 = {Math.Round(num7)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_2);
			aaGjRJcv3Py(Vi7jRwDJ7KG(num7, 0.0, landing1Height), Vi7jRwDJ7KG(num9, 0.0, landing1Height), $"Lw = {Math.Round(landingWidth)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
			aaGjRJcv3Py(Vi7jRwDJ7KG(num9, 0.0, 0.0), Vi7jRwDJ7KG(num9, num11, 0.0), $"W = {Math.Round(num11)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
			aaGjRJcv3Py(Vi7jRwDJ7KG(num9, num11, landing2Height), Vi7jRwDJ7KG(num13, num11, num), $"L = {Math.Round(num12)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
			aaGjRJcv3Py(Vi7jRwDJ7KG(num13, num10, num), Vi7jRwDJ7KG(num13, double_16, height), $"Lv4 = {Math.Round(num8)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_2);
			aaGjRJcv3Py(Vi7jRwDJ7KG(num13, double_16, 0.0), Vi7jRwDJ7KG(num13, double_16, height), $"H = {Math.Round(height)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
			aaGjRJcv3Py(Vi7jRwDJ7KG(num9, 0.0, 0.0), Vi7jRwDJ7KG(num9, 0.0, landing1Height), $"Z1 = {Math.Round(landing1Height)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
			aaGjRJcv3Py(Vi7jRwDJ7KG(num9, num11, 0.0), Vi7jRwDJ7KG(num9, num11, landing2Height), $"Z2 = {Math.Round(landing2Height)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
			aaGjRJcv3Py(Vi7jRwDJ7KG(num13, num11, 0.0), Vi7jRwDJ7KG(num13, num11, num), $"Z3 = {Math.Round(num)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
			aaGjRJcv3Py(Vi7jRwDJ7KG(0.0, 0.0, 0.0), Vi7jRwDJ7KG(0.0, num3, 0.0), $"bw1 = {Math.Round(num3)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_2);
			aaGjRJcv3Py(Vi7jRwDJ7KG(num9 - num4, num3, landing1Height), Vi7jRwDJ7KG(num9, num3, landing1Height), $"bw2 = {Math.Round(num4)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_2);
			aaGjRJcv3Py(Vi7jRwDJ7KG(num9 - landingWidth, num10, landing2Height), Vi7jRwDJ7KG(num9 - landingWidth, num11, landing2Height), $"bw3 = {Math.Round(num5)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_2);
			aaGjRJcv3Py(Vi7jRwDJ7KG(num13, double_16, height), Vi7jRwDJ7KG(num13 + num6, double_16, height), $"bw4 = {Math.Round(num6)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_2);
			return;
		}
		StairPoint3D bBsKMWj3VEBtMJS8gHa5_ = Vi7jRwDJ7KG(0.0, 0.0, 0.0);
		StairPoint3D stairPoint3D_2 = Vi7jRwDJ7KG(L, 0.0, 0.0);
		aaGjRJcv3Py(bBsKMWj3VEBtMJS8gHa5_, stairPoint3D_2, $"L = {Math.Round(L)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
		StairPoint3D stairPoint3D_3 = Vi7jRwDJ7KG(L, 0.0, 0.0);
		StairPoint3D stairPoint3D_4 = Vi7jRwDJ7KG(L, W, 0.0);
		aaGjRJcv3Py(stairPoint3D_3, stairPoint3D_4, $"W = {Math.Round(W)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
		StairPoint3D stairPoint3D_5 = Vi7jRwDJ7KG(L, W, 0.0);
		StairPoint3D stairPoint3D_6 = Vi7jRwDJ7KG(L, W, height);
		aaGjRJcv3Py(stairPoint3D_5, stairPoint3D_6, $"H = {Math.Round(height)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
		StairPoint3D stairPoint3D_7 = Vi7jRwDJ7KG(0.0, 0.0, 0.0);
		StairPoint3D stairPoint3D_8 = Vi7jRwDJ7KG(0.0, num3, 0.0);
		aaGjRJcv3Py(stairPoint3D_7, stairPoint3D_8, $"bw1 = {Math.Round(num3)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_2);
		if (oHrBN5FQCEl.IsTwoFlightMode)
		{
			StairPoint3D stairPoint3D_9 = Vi7jRwDJ7KG(L - landingWidth, 0.0, landing1Height);
			StairPoint3D stairPoint3D_10 = Vi7jRwDJ7KG(L, 0.0, landing1Height);
			aaGjRJcv3Py(stairPoint3D_9, stairPoint3D_10, $"Lw = {Math.Round(landingWidth)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
			StairPoint3D stairPoint3D_11 = Vi7jRwDJ7KG(L - landingWidth, 0.0, 0.0);
			StairPoint3D stairPoint3D_12 = Vi7jRwDJ7KG(L - landingWidth, 0.0, landing1Height);
			aaGjRJcv3Py(stairPoint3D_11, stairPoint3D_12, $"Z1 = {Math.Round(landing1Height)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
			StairPoint3D stairPoint3D_13 = Vi7jRwDJ7KG(0.0, W - num4, height);
			StairPoint3D stairPoint3D_14 = Vi7jRwDJ7KG(0.0, W, height);
			aaGjRJcv3Py(stairPoint3D_13, stairPoint3D_14, $"bw2 = {Math.Round(num4)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_2);
			StairPoint3D stairPoint3D_15 = Vi7jRwDJ7KG(L - landingWidth, num3, landing1Height);
			StairPoint3D stairPoint3D_16 = Vi7jRwDJ7KG(L - landingWidth, W - num4, landing1Height);
			aaGjRJcv3Py(stairPoint3D_15, stairPoint3D_16, $"a1 = {Math.Round(distanceA)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
		}
		else
		{
			StairPoint3D stairPoint3D_17 = Vi7jRwDJ7KG(L - landingWidth, 0.0, landing1Height);
			StairPoint3D stairPoint3D_18 = Vi7jRwDJ7KG(L, 0.0, landing1Height);
			aaGjRJcv3Py(stairPoint3D_17, stairPoint3D_18, $"Lw = {Math.Round(landingWidth)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
			StairPoint3D stairPoint3D_19 = Vi7jRwDJ7KG(L - landingWidth, 0.0, 0.0);
			StairPoint3D stairPoint3D_20 = Vi7jRwDJ7KG(L - landingWidth, 0.0, landing1Height);
			aaGjRJcv3Py(stairPoint3D_19, stairPoint3D_20, $"Z1 = {Math.Round(landing1Height)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
			StairPoint3D stairPoint3D_21 = Vi7jRwDJ7KG(L - landingWidth, W, 0.0);
			StairPoint3D stairPoint3D_22 = Vi7jRwDJ7KG(L - landingWidth, W, landing2Height);
			aaGjRJcv3Py(stairPoint3D_21, stairPoint3D_22, $"Z2 = {Math.Round(landing2Height)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
			StairPoint3D stairPoint3D_23 = Vi7jRwDJ7KG(L - num4, num3, landing1Height);
			StairPoint3D stairPoint3D_24 = Vi7jRwDJ7KG(L, num3, landing1Height);
			aaGjRJcv3Py(stairPoint3D_23, stairPoint3D_24, $"bw2 = {Math.Round(num4)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_2);
			StairPoint3D stairPoint3D_25 = Vi7jRwDJ7KG(0.0, W - num5, height);
			StairPoint3D stairPoint3D_26 = Vi7jRwDJ7KG(0.0, W, height);
			aaGjRJcv3Py(stairPoint3D_25, stairPoint3D_26, $"bw3 = {Math.Round(num5)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_2);
			StairPoint3D stairPoint3D_27 = Vi7jRwDJ7KG(L - landingWidth, num3, landing1Height);
			StairPoint3D stairPoint3D_28 = Vi7jRwDJ7KG(L - landingWidth, W - num5, landing1Height);
			aaGjRJcv3Py(stairPoint3D_27, stairPoint3D_28, $"a1 = {Math.Round(distanceA)}mm", 0.0, double_5, double_6, double_7, double_8, double_9, color_);
		}
		StairPoint3D Vi7jRwDJ7KG(double double_17, double double_18, double double_19)
		{
			return oHrBN5FQCEl.TNejZc4jWrF(new StairPoint3D(double_17, double_18, double_19), CjNBNuweyJP, L, W);
		}
	}

	private void aaGjRJcv3Py(StairPoint3D stairPoint3D_0, StairPoint3D stairPoint3D_1, string string_0, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, Color color_0)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		Point val = hiMjR3A4mwx(stairPoint3D_0, double_6, double_7, double_8, double_9, double_10);
		Point val2 = hiMjR3A4mwx(stairPoint3D_1, double_6, double_7, double_8, double_9, double_10);
		double num = val2.X - val.X;
		double num2 = val2.Y - val.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (!(num3 >= 3.0))
		{
			return;
		}
		Point val3 = val;
		Point val4 = val2;
		if (!(Math.Abs(double_5) <= 0.1))
		{
			double num4 = (0.0 - num2) / num3 * double_5;
			double num5 = num / num3 * double_5;
			val3 = new Point(val.X + num4, val.Y + num5);
			val4 = new Point(val2.X + num4, val2.Y + num5);
			Brush stroke = new SolidColorBrush(Color.FromArgb(64, 192, 196, 212));
			Line element = new Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val3.X,
				Y2 = val3.Y,
				Stroke = stroke,
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 2.0, 2.0 }
			};
			Line element2 = new Line
			{
				X1 = val2.X,
				Y1 = val2.Y,
				X2 = val4.X,
				Y2 = val4.Y,
				Stroke = stroke,
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 2.0, 2.0 }
			};
			((Panel)Canvas3D).Children.Add(element);
			((Panel)Canvas3D).Children.Add(element2);
		}
		Brush brush = new SolidColorBrush(color_0);
		Line element3 = new Line
		{
			X1 = val3.X,
			Y1 = val3.Y,
			X2 = val4.X,
			Y2 = val4.Y,
			Stroke = brush,
			StrokeThickness = 1.25
		};
		((Panel)Canvas3D).Children.Add(element3);
		maUjRDi79Vq(val3, val4, brush);
		maUjRDi79Vq(val4, val3, brush);
		double num6 = Math.Atan2(val4.Y - val3.Y, val4.X - val3.X) * 180.0 / Math.PI;
		if (num6 <= 90.0)
		{
			if (!(num6 >= -90.0))
			{
				num6 += 180.0;
			}
		}
		else
		{
			num6 -= 180.0;
		}
		Point val5 = new Point((val3.X + val4.X) / 2.0, (val3.Y + val4.Y) / 2.0);
		Border border = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(238, 20, 21, 27)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(128, 160, 164, 184)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(3.0),
			Padding = new Thickness(4.0, 1.0, 4.0, 1.0),
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new RotateTransform(num6)
		};
		TextBlock child = new TextBlock
		{
			Text = string_0,
			Foreground = new SolidColorBrush(Color.FromRgb(224, 226, 236)),
			FontSize = 9.5,
			FontWeight = FontWeights.SemiBold
		};
		border.Child = child;
		border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		double x = val5.X;
		Size desiredSize = border.DesiredSize;
		Canvas.SetLeft(border, x - desiredSize.Width / 2.0);
		double y = val5.Y;
		desiredSize = border.DesiredSize;
		Canvas.SetTop(border, y - desiredSize.Height / 2.0);
		((Panel)Canvas3D).Children.Add(border);
	}

	private void maUjRDi79Vq(Point point_1, Point point_2, Brush brush_0)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Atan2(point_2.Y - point_1.Y, point_2.X - point_1.X);
		double num2 = 5.0;
		double num3 = num + Math.PI / 4.0;
		Point val = new Point(point_1.X - num2 * Math.Cos(num3), point_1.Y - num2 * Math.Sin(num3));
		Point val2 = new Point(point_1.X + num2 * Math.Cos(num3), point_1.Y + num2 * Math.Sin(num3));
		Line element = new Line
		{
			X1 = val.X,
			Y1 = val.Y,
			X2 = val2.X,
			Y2 = val2.Y,
			Stroke = brush_0,
			StrokeThickness = 1.5
		};
		((Panel)Canvas3D).Children.Add(element);
	}

	private void mqOjRbb14Ev(Point point_1, Point point_2, Color color_0, string string_0)
	{
		Line element = new Line
		{
			X1 = point_1.X,
			Y1 = point_1.Y,
			X2 = point_2.X,
			Y2 = point_2.Y,
			Stroke = new SolidColorBrush(color_0),
			StrokeThickness = 1.75,
			StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
		};
		((Panel)Canvas3D).Children.Add(element);
		TextBlock element2 = new TextBlock
		{
			Text = string_0,
			Foreground = new SolidColorBrush(color_0),
			FontSize = 10.0,
			FontWeight = FontWeights.Bold
		};
		Canvas.SetLeft(element2, point_2.X + 2.0);
		Canvas.SetTop(element2, point_2.Y - 6.0);
		((Panel)Canvas3D).Children.Add(element2);
	}

	private void lSSjRvvHXGD(object sender, MouseButtonEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)Canvas3D).Focus();
		hOBjRINQd42 = e.GetPosition((IInputElement)Canvas3D);
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			if (e.RightButton == MouseButtonState.Pressed || e.MiddleButton == MouseButtonState.Pressed)
			{
				Ct4jRfXF2JM = true;
				((UIElement)Canvas3D).CaptureMouse();
			}
		}
		else
		{
			vewjR2jmHOD = true;
			((UIElement)Canvas3D).CaptureMouse();
		}
	}

	private void GZDjRBTrhrC(object sender, MouseEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)Canvas3D);
		Point val = new Point(position.X - hOBjRINQd42.X, position.Y - hOBjRINQd42.Y);
		if (vewjR2jmHOD)
		{
			yrnjR6hBNNe += val.X * 0.5;
			iCYjRQl0BRt += val.Y * 0.5;
			if (!(iCYjRQl0BRt <= 85.0))
			{
				iCYjRQl0BRt = 85.0;
			}
			if (!(iCYjRQl0BRt >= -85.0))
			{
				iCYjRQl0BRt = -85.0;
			}
			hOBjRINQd42 = position;
			mcujRZkeRxs();
		}
		else if (Ct4jRfXF2JM)
		{
			TDMjRXlBpTm += val.X;
			MkKjR06LgOH += val.Y;
			hOBjRINQd42 = position;
			mcujRZkeRxs();
		}
	}

	private void LlrjRGmQjoK(object sender, MouseButtonEventArgs e)
	{
		if (vewjR2jmHOD || Ct4jRfXF2JM)
		{
			vewjR2jmHOD = false;
			Ct4jRfXF2JM = false;
			((UIElement)Canvas3D).ReleaseMouseCapture();
		}
	}

	private void IpRjRhTg8dV(object sender, MouseWheelEventArgs e)
	{
		if (e.Delta <= 0)
		{
			wOljRrFvROl /= 1.15;
		}
		else
		{
			wOljRrFvROl *= 1.15;
		}
		mcujRZkeRxs();
	}


	internal static bool nsrXjS6fPmyQv0hJNiiw()
	{
		return f966IV6fZqRo4sGrTyAf == null;
	}
}
