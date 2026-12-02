using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToEtabs;

public partial class CadToEtabsWindow : BaseWindow, IComponentConnector
{
	private CadToEtabsViewModel DAdcrzA9u3o;

	private Point ASkcXVVV6Se;

	private bool yN7cXnR4be5;

	private bool abmcXHi5Bb8;

	internal static object lju2PcrnMCulad8xgOYc;

	public CadToEtabsWindow(CadToEtabsViewModel cadToEtabsViewModel_1)
	{
		InitializeComponent();
		DAdcrzA9u3o = cadToEtabsViewModel_1;
		DataContext = cadToEtabsViewModel_1;
		DAdcrzA9u3o.ScannedElements.CollectionChanged += cevcr4KWYeL;
		DAdcrzA9u3o.FloorChanged += (object? s, string string_0) =>
		{
			fDccrgdv3JT(string_0);
		};
		DAdcrzA9u3o.GridsScanned += (object? sender, EventArgs e) =>
		{
			tugcraePk2r();
		};
	}

	private void fDccrgdv3JT(string string_0)
	{
		((Panel)DrawingCanvas).Children.Clear();
		tugcraePk2r();
		foreach (CadElementItem scannedElement in DAdcrzA9u3o.ScannedElements)
		{
			if (scannedElement.FloorStory == string_0)
			{
				WPRcroiBJLr(scannedElement);
			}
		}
		CGUcrEoSOpj();
	}

	private void tugcraePk2r()
	{
		foreach (UIElement item in (from e in ((Panel)DrawingCanvas).Children.OfType<UIElement>()
			where (e is Shape { Tag: string tag } && tag == "Grid") || (e is TextBlock { Tag: string tag2 } && tag2 == "GridLabel")
			select e).ToList())
		{
			((Panel)DrawingCanvas).Children.Remove(item);
		}
		List<double> scannedGridX = DAdcrzA9u3o.ScannedGridX;
		List<double> scannedGridY = DAdcrzA9u3o.ScannedGridY;
		if (scannedGridX.Count != 0 || scannedGridY.Count != 0)
		{
			double num = ((scannedGridX.Count <= 0) ? 0.0 : scannedGridX.Min());
			double num2 = ((scannedGridX.Count <= 0) ? 0.0 : scannedGridX.Max());
			double num3 = ((scannedGridY.Count <= 0) ? 0.0 : scannedGridY.Min());
			double num4 = ((scannedGridY.Count <= 0) ? 0.0 : scannedGridY.Max());
			double val = ((scannedGridX.Count <= 1) ? 10000.0 : (num2 - num));
			double val2 = ((scannedGridY.Count <= 1) ? 10000.0 : (num4 - num3));
			double num5 = Math.Max(500.0, Math.Min(val, val2) * 0.035);
			double num6 = num5 * 0.65;
			double num7 = num6 * 1.5;
			SolidColorBrush stroke = new SolidColorBrush(Color.FromRgb(55, 65, 75));
			SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(120, 140, 160));
			double strokeThickness = num5 * 0.012;
			DoubleCollection strokeDashArray = new DoubleCollection { 15.0, 8.0 };
			List<ScannedGridItem> list = DAdcrzA9u3o.ScannedGrids.Where((ScannedGridItem g) => g.Direction == "X").ToList();
			for (int num8 = 0; num8 < scannedGridX.Count; num8++)
			{
				double num9 = scannedGridX[num8];
				string string_ = ((num8 >= list.Count) ? ((char)(65 + num8 % 26)).ToString() : list[num8].Name);
				mWvcrKcFeoA(num9, 0.0 - (num4 + num7), string_, num6, num5, brush_);
				Line element = new Line
				{
					X1 = num9,
					Y1 = 0.0 - (num3 - num7),
					X2 = num9,
					Y2 = 0.0 - (num4 + num7 - num6),
					Stroke = stroke,
					StrokeThickness = strokeThickness,
					StrokeDashArray = strokeDashArray,
					IsHitTestVisible = false,
					Tag = "Grid"
				};
				((Panel)DrawingCanvas).Children.Insert(0, element);
				mWvcrKcFeoA(num9, 0.0 - (num3 - num7), string_, num6, num5, brush_);
			}
			List<ScannedGridItem> list2 = DAdcrzA9u3o.ScannedGrids.Where((ScannedGridItem g) => g.Direction == "Y").ToList();
			for (int num10 = 0; num10 < scannedGridY.Count; num10++)
			{
				double num11 = scannedGridY[num10];
				string string_2 = ((num10 >= list2.Count) ? (num10 + 1).ToString() : list2[num10].Name);
				mWvcrKcFeoA(num - num7, 0.0 - num11, string_2, num6, num5, brush_);
				Line element2 = new Line
				{
					X1 = num - num7 + num6,
					Y1 = 0.0 - num11,
					X2 = num2 + num7,
					Y2 = 0.0 - num11,
					Stroke = stroke,
					StrokeThickness = strokeThickness,
					StrokeDashArray = strokeDashArray,
					IsHitTestVisible = false,
					Tag = "Grid"
				};
				((Panel)DrawingCanvas).Children.Insert(0, element2);
				mWvcrKcFeoA(num2 + num7, 0.0 - num11, string_2, num6, num5, brush_);
			}
			CGUcrEoSOpj();
		}
	}

	private void mWvcrKcFeoA(double double_0, double double_1, string string_0, double double_2, double double_3, Brush brush_0)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		Ellipse element = new Ellipse
		{
			Width = double_2 * 2.0,
			Height = double_2 * 2.0,
			Stroke = brush_0,
			StrokeThickness = double_3 * 0.02,
			Fill = Brushes.Transparent,
			IsHitTestVisible = false,
			Tag = "Grid"
		};
		Canvas.SetLeft(element, double_0 - double_2);
		Canvas.SetTop(element, double_1 - double_2);
		((Panel)DrawingCanvas).Children.Add(element);
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = double_3,
			Foreground = brush_0,
			FontWeight = FontWeights.Bold,
			IsHitTestVisible = false,
			Tag = "GridLabel"
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		Canvas.SetLeft(textBlock, double_0 - desiredSize.Width / 2.0);
		desiredSize = textBlock.DesiredSize;
		Canvas.SetTop(textBlock, double_1 - desiredSize.Height / 2.0);
		((Panel)DrawingCanvas).Children.Add(textBlock);
	}

	private void CGUcrEoSOpj()
	{
		List<double> list = new List<double>();
		List<double> list2 = new List<double>();
		foreach (double item in DAdcrzA9u3o.ScannedGridX)
		{
			list.Add(item);
		}
		foreach (double item2 in DAdcrzA9u3o.ScannedGridY)
		{
			list2.Add(0.0 - item2);
		}
		foreach (CadElementItem item3 in DAdcrzA9u3o.ScannedElements.Where((CadElementItem cadElementItem_0) => cadElementItem_0.FloorStory == DAdcrzA9u3o.SelectedFloor))
		{
			list.Add(item3.X1);
			list.Add(item3.X2);
			list2.Add(0.0 - item3.Y1);
			list2.Add(0.0 - item3.Y2);
		}
		if (list.Count != 0)
		{
			double num = list.Min();
			double num2 = list.Max();
			double num3 = list2.Min();
			double num4 = list2.Max();
			double num5 = num2 - num;
			double num6 = num4 - num3;
			FrameworkElement frameworkElement = ((FrameworkElement)DrawingCanvas).Parent as FrameworkElement;
			double num7 = ((frameworkElement == null || frameworkElement.ActualWidth <= 10.0) ? 650.0 : frameworkElement.ActualWidth);
			double num8 = ((frameworkElement != null && !(frameworkElement.ActualHeight <= 10.0)) ? frameworkElement.ActualHeight : 550.0);
			double num9 = 1.0;
			if (!(num5 <= 0.0) || num6 > 0.0)
			{
				double val = ((num5 <= 0.0) ? double.MaxValue : (num7 * 0.85 / num5));
				double val2 = ((num6 <= 0.0) ? double.MaxValue : (num8 * 0.85 / num6));
				num9 = Math.Min(val, val2);
				num9 = Math.Max(1E-05, Math.Min(num9, 100.0));
			}
			double num10 = (num + num2) / 2.0;
			double num11 = (num3 + num4) / 2.0;
			CanvasScaleTransform.ScaleX = num9;
			CanvasScaleTransform.ScaleY = num9;
			cQBcXsfMvpr.X = num7 / 2.0 - num10 * num9;
			cQBcXsfMvpr.Y = num8 / 2.0 - num11 * num9;
		}
	}

	private void cevcr4KWYeL(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action != NotifyCollectionChangedAction.Reset)
		{
			if (e.Action != NotifyCollectionChangedAction.Add)
			{
				if (e.Action == NotifyCollectionChangedAction.Remove)
				{
					fDccrgdv3JT(DAdcrzA9u3o.SelectedFloor);
				}
				return;
			}
			bool flag = false;
			foreach (CadElementItem newItem in e.NewItems)
			{
				if (newItem.FloorStory == DAdcrzA9u3o.SelectedFloor)
				{
					WPRcroiBJLr(newItem);
					flag = true;
				}
			}
			if (flag)
			{
				CGUcrEoSOpj();
			}
		}
		else
		{
			((Panel)DrawingCanvas).Children.Clear();
			tugcraePk2r();
		}
	}

	private void WPRcroiBJLr(CadElementItem cadElementItem_0)
	{
		double num = 1.0;
		Shape shape = null;
		if (cadElementItem_0.Type != CadElementType.Column)
		{
			if (cadElementItem_0.Type != CadElementType.Beam)
			{
				if (cadElementItem_0.Type == CadElementType.Wall)
				{
					shape = new Line
					{
						X1 = cadElementItem_0.X1 * num,
						Y1 = 0.0 - cadElementItem_0.Y1 * num,
						X2 = cadElementItem_0.X2 * num,
						Y2 = 0.0 - cadElementItem_0.Y2 * num,
						Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#66BB6A")),
						StrokeThickness = 200.0 * num,
						Opacity = 0.8,
						IsHitTestVisible = false
					};
				}
			}
			else
			{
				shape = new Line
				{
					X1 = cadElementItem_0.X1 * num,
					Y1 = 0.0 - cadElementItem_0.Y1 * num,
					X2 = cadElementItem_0.X2 * num,
					Y2 = 0.0 - cadElementItem_0.Y2 * num,
					Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#42A5F5")),
					StrokeThickness = 60.0 * num,
					Opacity = 0.8,
					IsHitTestVisible = false
				};
			}
		}
		else
		{
			double num2 = ((cadElementItem_0.SectionWidth <= 0.0) ? 500.0 : cadElementItem_0.SectionWidth) * num;
			double num3 = ((!(cadElementItem_0.SectionHeight <= 0.0)) ? cadElementItem_0.SectionHeight : 500.0) * num;
			shape = new Rectangle
			{
				Width = num2,
				Height = num3,
				Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF5350")),
				Opacity = 0.85,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(shape, cadElementItem_0.X1 * num - num2 / 2.0);
			Canvas.SetTop(shape, 0.0 - cadElementItem_0.Y1 * num - num3 / 2.0);
		}
		if (shape != null)
		{
			((Panel)DrawingCanvas).Children.Add(shape);
		}
	}

	private void pZfcrkrNJcX(object sender, MouseWheelEventArgs e)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		ScaleTransform canvasScaleTransform = CanvasScaleTransform;
		TranslateTransform translateTransform = cQBcXsfMvpr;
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = canvasScaleTransform.ScaleX * num;
		if (num2 >= 0.0001 && num2 <= 100.0)
		{
			Point position = e.GetPosition((UIElement)sender);
			double num3 = (position.X - translateTransform.X) / canvasScaleTransform.ScaleX;
			double num4 = (position.Y - translateTransform.Y) / canvasScaleTransform.ScaleY;
			canvasScaleTransform.ScaleX = num2;
			canvasScaleTransform.ScaleY = num2;
			translateTransform.X = position.X - num3 * num2;
			translateTransform.Y = position.Y - num4 * num2;
		}
	}

	private void R2ccrAndhWY(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		yN7cXnR4be5 = true;
		ASkcXVVV6Se = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
	}

	private void OOfcrFf2yBf(object sender, MouseButtonEventArgs e)
	{
		yN7cXnR4be5 = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void sTZcrYDuPtd(object sender, MouseEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (yN7cXnR4be5)
		{
			Point position = e.GetPosition((UIElement)sender);
			Vector val = position - ASkcXVVV6Se;
			cQBcXsfMvpr.X += val.X;
			cQBcXsfMvpr.Y += val.Y;
			ASkcXVVV6Se = position;
		}
	}


	[CompilerGenerated]
	private void puucrdwK9n8(object? s, string string_0)
	{
		fDccrgdv3JT(string_0);
	}

	[CompilerGenerated]
	private void kXccrpI0ktv(object? sender, EventArgs e)
	{
		tugcraePk2r();
	}

	[CompilerGenerated]
	private bool qg1crtLpga6(CadElementItem cadElementItem_0)
	{
		return cadElementItem_0.FloorStory == DAdcrzA9u3o.SelectedFloor;
	}

	internal static bool qT4pJxrn9UA8DnnoLd3f()
	{
		return lju2PcrnMCulad8xgOYc == null;
	}
}
