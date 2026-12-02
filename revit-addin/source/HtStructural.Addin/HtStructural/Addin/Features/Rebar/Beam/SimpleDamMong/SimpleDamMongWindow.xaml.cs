using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Beam.SimpleDamMong;

public partial class SimpleDamMongWindow : BaseWindow, IComponentConnector
{
	private SimpleDamMongViewModel gMseTn8DHJY;

	private bool vU4eTsY7mCS;

	internal static object dcxWf5QxwNAJXNQCcANj;

	public SimpleDamMongWindow()
	{
		InitializeComponent();
		Loaded += aTOecAJer1b;
	}

	private void aTOecAJer1b(object sender, RoutedEventArgs e)
	{
		gMseTn8DHJY = DataContext as SimpleDamMongViewModel;
		if (gMseTn8DHJY != null)
		{
			gMseTn8DHJY.PropertyChanged += RyIecFneQP0;
			gMseTn8DHJY.CloseAction = () =>
			{
				DialogResult = true;
				Close();
			};
			gMseTn8DHJY.CancelAction = () =>
			{
				DialogResult = false;
				Close();
			};
			dUHecduZvv3();
		}
	}

	private void RyIecFneQP0(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "TopBarQty" || e.PropertyName == "BottomBarQty" || e.PropertyName == "SideBarLayers" || e.PropertyName == "UseSideBars" || e.PropertyName == "CoverMm")
		{
			dUHecduZvv3();
		}
	}

	private void lKUecYS1Mm7(object sender, SizeChangedEventArgs e)
	{
		dUHecduZvv3();
	}

	private void dUHecduZvv3()
	{
		if (gMseTn8DHJY == null || PreviewCanvas == null)
		{
			return;
		}
		((Panel)PreviewCanvas).Children.Clear();
		double actualWidth = ((FrameworkElement)PreviewCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)PreviewCanvas).ActualHeight;
		if (!(actualWidth > 0.0) || !(actualHeight > 0.0))
		{
			return;
		}
		double beamWidthMm = gMseTn8DHJY.BeamWidthMm;
		double beamHeightMm = gMseTn8DHJY.BeamHeightMm;
		double coverMm = gMseTn8DHJY.CoverMm;
		if (beamWidthMm <= 0.0 || beamHeightMm <= 0.0)
		{
			return;
		}
		double num = actualWidth - 80.0;
		double num2 = actualHeight - 80.0;
		double val = num / beamWidthMm;
		double val2 = num2 / beamHeightMm;
		double num3 = Math.Min(val, val2);
		double num4 = beamWidthMm * num3;
		double num5 = beamHeightMm * num3;
		double num6 = (actualWidth - num4) / 2.0;
		double num7 = (actualHeight - num5) / 2.0;
		Rectangle element = new Rectangle
		{
			Width = num4,
			Height = num5,
			Stroke = new SolidColorBrush(Color.FromRgb(120, 120, 120)),
			StrokeThickness = 2.0,
			Fill = new SolidColorBrush(Color.FromArgb(20, byte.MaxValue, byte.MaxValue, byte.MaxValue))
		};
		Canvas.SetLeft(element, num6);
		Canvas.SetTop(element, num7);
		((Panel)PreviewCanvas).Children.Add(element);
		double num8 = coverMm * num3;
		double num9 = num4 - 2.0 * num8;
		double num10 = num5 - 2.0 * num8;
		if (!(num9 <= 0.0) && num10 > 0.0)
		{
			Rectangle element2 = new Rectangle
			{
				Width = num9,
				Height = num10,
				Stroke = new SolidColorBrush(Color.FromRgb(74, 159, 229)),
				StrokeThickness = 1.5
			};
			Canvas.SetLeft(element2, num6 + num8);
			Canvas.SetTop(element2, num7 + num8);
			((Panel)PreviewCanvas).Children.Add(element2);
		}
		double num11 = 8.0;
		double num12 = 16.0;
		int topBarQty = gMseTn8DHJY.TopBarQty;
		if (topBarQty > 0 && num9 > 0.0)
		{
			double double_ = num7 + num8 + num11;
			if (topBarQty != 1)
			{
				double num13 = num6 + num8 + num11;
				double num14 = (num6 + num4 - num8 - num11 - num13) / (double)(topBarQty - 1);
				for (int i = 0; i < topBarQty; i++)
				{
					double double_2 = num13 + (double)i * num14;
					Axyecp8Y8py(double_2, double_, num11, Colors.Orange);
				}
			}
			else
			{
				Axyecp8Y8py(num6 + num4 / 2.0, double_, num11, Colors.Orange);
			}
		}
		int bottomBarQty = gMseTn8DHJY.BottomBarQty;
		if (bottomBarQty > 0 && num9 > 0.0)
		{
			double double_3 = num7 + num5 - num8 - num11;
			if (bottomBarQty != 1)
			{
				double num15 = num6 + num8 + num11;
				double num16 = (num6 + num4 - num8 - num11 - num15) / (double)(bottomBarQty - 1);
				for (int j = 0; j < bottomBarQty; j++)
				{
					double double_4 = num15 + (double)j * num16;
					Axyecp8Y8py(double_4, double_3, num11, Colors.Orange);
				}
			}
			else
			{
				Axyecp8Y8py(num6 + num4 / 2.0, double_3, num11, Colors.Orange);
			}
		}
		int num17 = (gMseTn8DHJY.UseSideBars ? gMseTn8DHJY.SideBarLayers : 0);
		if (num17 > 0 && num10 > 0.0)
		{
			double num18 = num8 + num12;
			double num19 = (num5 - num8 - num12 - num18) / (double)(num17 + 1);
			double num20 = num6 + num8 + num11;
			double num21 = num6 + num4 - num8 - num11;
			for (int k = 1; k <= num17; k++)
			{
				double num22 = num7 + num18 + (double)k * num19;
				Axyecp8Y8py(num20, num22, num11 - 1.0, Colors.LightGreen);
				Axyecp8Y8py(num21, num22, num11 - 1.0, Colors.LightGreen);
				Line element3 = new Line
				{
					X1 = num20 + num11 - 1.0,
					Y1 = num22,
					X2 = num21 - num11 + 1.0,
					Y2 = num22,
					Stroke = new SolidColorBrush(Color.FromRgb(220, 80, 80)),
					StrokeThickness = 1.2
				};
				((Panel)PreviewCanvas).Children.Add(element3);
				K8kectXqhpi(num20, num22, num11 - 1.0, bool_2: true);
				K8kectXqhpi(num21, num22, num11 - 1.0, bool_2: false);
			}
		}
	}

	private void Axyecp8Y8py(double double_0, double double_1, double double_2, Color color_0)
	{
		Ellipse element = new Ellipse
		{
			Width = double_2 * 2.0,
			Height = double_2 * 2.0,
			Fill = new SolidColorBrush(color_0),
			Stroke = new SolidColorBrush(Colors.White),
			StrokeThickness = 0.5
		};
		Canvas.SetLeft(element, double_0 - double_2);
		Canvas.SetTop(element, double_1 - double_2);
		((Panel)PreviewCanvas).Children.Add(element);
	}

	private void K8kectXqhpi(double double_0, double double_1, double double_2, bool bool_2)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Path path = new Path
		{
			Stroke = new SolidColorBrush(Color.FromRgb(220, 80, 80)),
			StrokeThickness = 1.2
		};
		PathGeometry pathGeometry = new PathGeometry();
		PathFigure pathFigure = new PathFigure();
		if (bool_2)
		{
			pathFigure.StartPoint = new Point(double_0 + double_2, double_1);
			pathFigure.Segments.Add(new ArcSegment(new Point(double_0 - double_2, double_1 - double_2 / 2.0), new Size(double_2, double_2), 0.0, isLargeArc: false, SweepDirection.Counterclockwise, isStroked: true));
		}
		else
		{
			pathFigure.StartPoint = new Point(double_0 - double_2, double_1);
			pathFigure.Segments.Add(new ArcSegment(new Point(double_0 + double_2, double_1 + double_2 / 2.0), new Size(double_2, double_2), 0.0, isLargeArc: false, SweepDirection.Counterclockwise, isStroked: true));
		}
		pathGeometry.Figures.Add(pathFigure);
		path.Data = pathGeometry;
		((Panel)PreviewCanvas).Children.Add(path);
	}


	[CompilerGenerated]
	private void YP1ecz34A1L()
	{
		DialogResult = true;
		Close();
	}

	[CompilerGenerated]
	private void VdDeTVvFIqW()
	{
		DialogResult = false;
		Close();
	}

	internal static bool vKg1tUQxQfQDarHYkPAN()
	{
		return dcxWf5QxwNAJXNQCcANj == null;
	}
}
