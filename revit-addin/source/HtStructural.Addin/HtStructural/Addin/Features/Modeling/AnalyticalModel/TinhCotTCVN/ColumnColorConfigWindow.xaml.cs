using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public partial class ColumnColorConfigWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private readonly ColumnColorConfigViewModel lR4mmvFnIV0;

	[CompilerGenerated]
	private ColumnDisplayThemeSettings eXPmmB23tvS;

	private bool ryhmmGoAGJE;

	private static object LA9Gvw6JDSXImywQDpsO;

	public ColumnDisplayThemeSettings ResultSettings
	{
		[CompilerGenerated]
		get
		{
			return eXPmmB23tvS;
		}
		[CompilerGenerated]
		private set
		{
			eXPmmB23tvS = value;
		}
	}

	public ColumnColorConfigWindow(ColumnDisplayThemeSettings columnDisplayThemeSettings_1)
	{
		InitializeComponent();
		lR4mmvFnIV0 = new ColumnColorConfigViewModel(columnDisplayThemeSettings_1);
		lR4mmvFnIV0.HCmmmLqDDsc = ESfmmRb55Uo;
		DataContext = lR4mmvFnIV0;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			ESfmmRb55Uo();
		};
	}

	private void fDymmjBK4t5(object sender, MouseButtonEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: ThemeColorItem dataContext } frameworkElement)
		{
			lR4mmvFnIV0.SelectedColorItem = dataContext;
			ColorPickerPopup.PlacementTarget = frameworkElement;
			ColorPickerPopup.IsOpen = true;
		}
	}

	private void HoWmmNyZen6(object sender, MouseButtonEventArgs e)
	{
		if (sender is FrameworkElement { Tag: string tag })
		{
			lR4mmvFnIV0.nj7mxAcFfKe(tag);
		}
	}

	private void waCmmcmFI7T(object sender, RoutedEventArgs e)
	{
		ColorPickerPopup.IsOpen = false;
	}

	private void tWvmmT38p5L(object sender, SizeChangedEventArgs e)
	{
		ESfmmRb55Uo();
	}

	private void qh5mm3EZGnG(object sender, RoutedEventArgs e)
	{
		lR4mmvFnIV0.qrVmxFJxWE0();
	}

	private void lZFmmZYwe9F(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void HdNmmPtivVR(object sender, RoutedEventArgs e)
	{
		ResultSettings = lR4mmvFnIV0.WorkingSettings.Clone();
		DialogResult = true;
		Close();
	}

	private void ESfmmRb55Uo()
	{
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_0939: Unknown result type (might be due to invalid IL or missing references)
		if (LivePreviewCanvas == null)
		{
			return;
		}
		double num = ((FrameworkElement)LivePreviewCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)LivePreviewCanvas).ActualHeight;
		if (!(num >= 40.0) || actualHeight < 40.0)
		{
			num = 230.0;
			actualHeight = 340.0;
		}
		((Panel)LivePreviewCanvas).Children.Clear();
		ColumnThemePalette columnThemePalette = ColumnThemePalette.YMXmm2YcRFS(lR4mmvFnIV0.WorkingSettings);
		((Panel)LivePreviewCanvas).Background = columnThemePalette.CanvasBackground;
		Line element = new Line
		{
			X1 = 44.0,
			Y1 = 26.0,
			X2 = 44.0,
			Y2 = 155.0,
			Stroke = columnThemePalette.GridLine,
			StrokeThickness = 1.0,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
		};
		((Panel)LivePreviewCanvas).Children.Add(element);
		Line element2 = new Line
		{
			X1 = num * 0.62,
			Y1 = 26.0,
			X2 = num * 0.62,
			Y2 = 155.0,
			Stroke = columnThemePalette.GridLine,
			StrokeThickness = 1.0,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
		};
		((Panel)LivePreviewCanvas).Children.Add(element2);
		Line element3 = new Line
		{
			X1 = 12.0,
			Y1 = 70.0,
			X2 = num - 12.0,
			Y2 = 70.0,
			Stroke = columnThemePalette.BeamLevelStroke,
			StrokeThickness = 2.0
		};
		((Panel)LivePreviewCanvas).Children.Add(element3);
		xxImmJIt7lH((Panel)LivePreviewCanvas, 44.0, 15.0, "1", columnThemePalette);
		xxImmJIt7lH((Panel)LivePreviewCanvas, num * 0.62, 15.0, "2", columnThemePalette);
		rpEmmDMS1tZ((Panel)LivePreviewCanvas, 36.0, 70.0, 16.0, 75.0, bool_2: true, columnThemePalette);
		rpEmmDMS1tZ((Panel)LivePreviewCanvas, num * 0.62 - 8.0, 70.0, 16.0, 75.0, bool_2: false, columnThemePalette);
		Border border = new Border
		{
			Background = columnThemePalette.LabelBoxBackground,
			BorderBrush = columnThemePalette.LabelBoxBorder,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(2.0),
			Padding = new Thickness(5.0, 3.0, 5.0, 3.0)
		};
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(new TextBlock
		{
			Text = "GC1",
			FontSize = 9.5,
			FontWeight = FontWeights.Bold,
			Foreground = columnThemePalette.LabelPrimaryText
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = "300x500 | FS=1.24",
			FontSize = 8.5,
			Foreground = columnThemePalette.LabelDimensionText
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = "6d20 (0.94%)",
			FontSize = 8.5,
			Foreground = columnThemePalette.LabelRebarText
		});
		border.Child = stackPanel;
		Canvas.SetLeft(border, 58.0);
		Canvas.SetTop(border, 80.0);
		((Panel)LivePreviewCanvas).Children.Add(border);
		double num2 = 175.0;
		double num3 = 74.0;
		double num4 = 104.0;
		double num5 = 20.0;
		Rectangle element4 = new Rectangle
		{
			Width = num3,
			Height = num4,
			Fill = columnThemePalette.SectionConcreteFill,
			Stroke = columnThemePalette.SectionConcreteStroke,
			StrokeThickness = 1.8
		};
		Canvas.SetLeft(element4, num5);
		Canvas.SetTop(element4, num2);
		((Panel)LivePreviewCanvas).Children.Add(element4);
		Rectangle element5 = new Rectangle
		{
			Width = 60.0,
			Height = 90.0,
			RadiusX = 3.0,
			RadiusY = 3.0,
			Stroke = columnThemePalette.StirrupStroke,
			StrokeThickness = 1.5
		};
		Canvas.SetLeft(element5, 27.0);
		Canvas.SetTop(element5, 182.0);
		((Panel)LivePreviewCanvas).Children.Add(element5);
		double[] array = new double[3] { 32.0, 57.0, 82.0 };
		double[] array2 = new double[3] { 187.0, 227.0, 267.0 };
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				if (i != 1 || j != 1)
				{
					bool flag = i != 1 && j != 1;
					Ellipse element6 = new Ellipse
					{
						Width = 7.0,
						Height = 7.0,
						Fill = ((!flag) ? columnThemePalette.MainRebarFill : columnThemePalette.CornerRebarFill)
					};
					Canvas.SetLeft(element6, array[i] - 3.5);
					Canvas.SetTop(element6, array2[j] - 3.5);
					((Panel)LivePreviewCanvas).Children.Add(element6);
				}
			}
		}
		Line element7 = new Line
		{
			X1 = num5,
			Y1 = num2 + num4 + 12.0,
			X2 = num5 + num3,
			Y2 = num2 + num4 + 12.0,
			Stroke = columnThemePalette.DimensionLine,
			StrokeThickness = 1.0
		};
		((Panel)LivePreviewCanvas).Children.Add(element7);
		TextBlock element8 = new TextBlock
		{
			Text = "300",
			FontSize = 9.0,
			Foreground = columnThemePalette.DimensionLine
		};
		Canvas.SetLeft(element8, num5 + num3 / 2.0 - 10.0);
		Canvas.SetTop(element8, num2 + num4 + 14.0);
		((Panel)LivePreviewCanvas).Children.Add(element8);
		double num6 = num5 + num3 + 30.0;
		double num7 = num2 + num4 * 0.55;
		double num8 = Math.Max(60.0, num - num6 - 14.0);
		((Panel)LivePreviewCanvas).Children.Add(new Line
		{
			X1 = num6,
			Y1 = num2 + 4.0,
			X2 = num6,
			Y2 = num2 + num4 + 6.0,
			Stroke = columnThemePalette.ChartAxes,
			StrokeThickness = 1.0
		});
		((Panel)LivePreviewCanvas).Children.Add(new Line
		{
			X1 = num6 - 4.0,
			Y1 = num7,
			X2 = num6 + num8,
			Y2 = num7,
			Stroke = columnThemePalette.ChartAxes,
			StrokeThickness = 1.0
		});
		Polyline element9 = new Polyline
		{
			Stroke = columnThemePalette.ChartCurveDesign,
			StrokeThickness = 1.6,
			Points = new PointCollection
			{
				new Point(num6, num2 + 10.0),
				new Point(num6 + num8 * 0.55, num2 + 26.0),
				new Point(num6 + num8 * 0.85, num7),
				new Point(num6 + num8 * 0.45, num2 + num4 - 8.0),
				new Point(num6, num2 + num4)
			}
		};
		((Panel)LivePreviewCanvas).Children.Add(element9);
		Ellipse element10 = new Ellipse
		{
			Width = 6.0,
			Height = 6.0,
			Fill = columnThemePalette.ChartDemandPass
		};
		Canvas.SetLeft(element10, num6 + num8 * 0.35 - 3.0);
		Canvas.SetTop(element10, num7 - 18.0 - 3.0);
		((Panel)LivePreviewCanvas).Children.Add(element10);
		Ellipse element11 = new Ellipse
		{
			Width = 6.0,
			Height = 6.0,
			Fill = columnThemePalette.ChartDemandFail
		};
		Canvas.SetLeft(element11, num6 + num8 * 0.92 - 3.0);
		Canvas.SetTop(element11, num7 - 10.0 - 3.0);
		((Panel)LivePreviewCanvas).Children.Add(element11);
	}

	private static void xxImmJIt7lH(Panel panel_0, double double_0, double double_1, string string_0, ColumnThemePalette columnThemePalette_0)
	{
		Ellipse element = new Ellipse
		{
			Width = 18.0,
			Height = 18.0,
			Fill = columnThemePalette_0.GridBubbleFill,
			Stroke = columnThemePalette_0.GridBubbleBorder,
			StrokeThickness = 1.2
		};
		Canvas.SetLeft(element, double_0 - 9.0);
		Canvas.SetTop(element, double_1 - 9.0);
		panel_0.Children.Add(element);
		TextBlock element2 = new TextBlock
		{
			Text = string_0,
			FontSize = 9.0,
			FontWeight = FontWeights.Bold,
			Foreground = columnThemePalette_0.GridBubbleText,
			TextAlignment = TextAlignment.Center,
			Width = 18.0
		};
		Canvas.SetLeft(element2, double_0 - 9.0);
		Canvas.SetTop(element2, double_1 - 6.0);
		panel_0.Children.Add(element2);
	}

	private static void rpEmmDMS1tZ(Panel panel_0, double double_0, double double_1, double double_2, double double_3, bool bool_2, ColumnThemePalette columnThemePalette_0)
	{
		Rectangle element = new Rectangle
		{
			Width = double_2,
			Height = double_3,
			Fill = ((!bool_2) ? columnThemePalette_0.ColumnFailFill : columnThemePalette_0.ColumnPassFill),
			Stroke = ((!bool_2) ? columnThemePalette_0.ColumnFailStroke : columnThemePalette_0.ColumnPassStroke),
			StrokeThickness = 1.5
		};
		Canvas.SetLeft(element, double_0);
		Canvas.SetTop(element, double_1);
		panel_0.Children.Add(element);
	}


	[CompilerGenerated]
	private void LQ6mmbcoSkI(object sender, RoutedEventArgs e)
	{
		ESfmmRb55Uo();
	}

	internal static bool LKYY0L6JbcsepSu0erHT()
	{
		return LA9Gvw6JDSXImywQDpsO == null;
	}
}
