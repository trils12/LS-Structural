using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.ViewModels;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public partial class BeamDetailingWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private Point fiXsv1wkG7Y;

	private Point mZgsv73vXky;

	private bool YoWsvOOAeOb;

	private Point kllsvqcPxe6;

	private Point iiOsvgL3qcs;

	private Point JkWsvamLcxl;

	private bool B2dsvK8t8Mn;

	private bool qZHsvEveE85;

	private Point vDwsv49rNDJ;

	private Point FrrsvoITSxX;

	private Point ytEsvkXRYCI;

	private Point giCsvAg2byI;

	private bool cATsvF1ciYp;

	private Point iDcsvYXCvJ1;

	private GridLength zaCsvdD4x1h = new GridLength(600.0);

	private bool kQisvp98l6a;

	internal static object Cq3nkpwlbSbor9yj2pjf;

	protected override bool UseNonLayeredCustomChrome
	{
		get
		{
			try
			{
				return !File.Exists(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "beam_layered.flag"));
			}
			catch
			{
				return true;
			}
		}
	}

	public BeamDetailingWindow()
	{
		InitializeComponent();
		Loaded += gq6sbAb3IqA;
	}

	private void gq6sbAb3IqA(object sender, RoutedEventArgs e)
	{
		(DataContext as BeamDetailingViewModel)?.vVEsAU9YuSf("Window.Loaded (layout xong)");
		V3ssbFLZujV();
		uN3svsSBJar();
		if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			beamDetailingViewModel.FitViewRequested = V3ssbFLZujV;
			beamDetailingViewModel.FitFloorPlanViewRequested = qYOsv6ooIjy;
			beamDetailingViewModel.XqFsY5UqwnU();
			beamDetailingViewModel.UpdateFloorPlanCanvas(force: true);
			qYOsv6ooIjy();
			beamDetailingViewModel.FitShopViewRequested = uN3svsSBJar;
			beamDetailingViewModel.ZoomShopRectRequested = lorsvHxdWTS;
			PreviewKeyDown -= fGjsvNx7O8t;
			PreviewKeyDown += fGjsvNx7O8t;
		}
	}

	private void V3ssbFLZujV()
	{
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		MatrixTransform matrixTransform = ((UIElement)DrawingGrid).RenderTransform as MatrixTransform;
		if (matrixTransform == null)
		{
			matrixTransform = new MatrixTransform();
			((UIElement)DrawingGrid).RenderTransform = matrixTransform;
		}
		double num = ((FrameworkElement)ViewBorder).ActualWidth;
		double num2 = ((FrameworkElement)ViewBorder).ActualHeight;
		if (num == 0.0)
		{
			num = 800.0;
		}
		if (num2 == 0.0)
		{
			num2 = 400.0;
		}
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MaxValue;
		double num6 = double.MinValue;
		if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			if (beamDetailingViewModel.CanvasLines != null && beamDetailingViewModel.CanvasLines.Count > 0)
			{
				foreach (PreviewLineItem canvasLine in beamDetailingViewModel.CanvasLines)
				{
					num3 = Math.Min(num3, Math.Min(canvasLine.X1, canvasLine.X2));
					num4 = Math.Max(num4, Math.Max(canvasLine.X1, canvasLine.X2));
					num5 = Math.Min(num5, Math.Min(canvasLine.Y1, canvasLine.Y2));
					num6 = Math.Max(num6, Math.Max(canvasLine.Y1, canvasLine.Y2));
				}
			}
			if (beamDetailingViewModel.CanvasTexts != null && beamDetailingViewModel.CanvasTexts.Count > 0)
			{
				foreach (PreviewTextItem canvasText in beamDetailingViewModel.CanvasTexts)
				{
					num3 = Math.Min(num3, canvasText.X);
					num4 = Math.Max(num4, canvasText.X);
					num5 = Math.Min(num5, canvasText.Y);
					num6 = Math.Max(num6, canvasText.Y);
				}
			}
			if (beamDetailingViewModel.CanvasShapes != null && beamDetailingViewModel.CanvasShapes.Count > 0)
			{
				foreach (PreviewShapeItem canvasShape in beamDetailingViewModel.CanvasShapes)
				{
					if (canvasShape.IsEllipse)
					{
						num3 = Math.Min(num3, canvasShape.X - canvasShape.Radius);
						num4 = Math.Max(num4, canvasShape.X + canvasShape.Radius);
						num5 = Math.Min(num5, canvasShape.Y - canvasShape.Radius);
						num6 = Math.Max(num6, canvasShape.Y + canvasShape.Radius);
					}
					else
					{
						if (string.IsNullOrEmpty(canvasShape.Points))
						{
							continue;
						}
						string[] array = canvasShape.Points.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
						for (int i = 0; i < array.Length; i++)
						{
							string[] array2 = array[i].Split(',');
							if (array2.Length == 2 && double.TryParse(array2[0], NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && double.TryParse(array2[1], NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
							{
								num3 = Math.Min(num3, result);
								num4 = Math.Max(num4, result);
								num5 = Math.Min(num5, result2);
								num6 = Math.Max(num6, result2);
							}
						}
					}
				}
			}
		}
		if (num3 == double.MaxValue || num4 == double.MinValue || num5 == double.MaxValue || num6 == double.MinValue)
		{
			num3 = 100.0;
			num4 = 1900.0;
			num5 = 100.0;
			num6 = 500.0;
		}
		double num7 = num4 - num3;
		double num8 = num6 - num5;
		if (!(num7 >= 10.0))
		{
			num7 = 10.0;
		}
		if (!(num8 >= 10.0))
		{
			num8 = 10.0;
		}
		double num9 = 40.0;
		double num10 = num - 80.0;
		double num11 = num2 - 80.0;
		if (!(num10 >= 10.0))
		{
			num10 = 10.0;
		}
		if (!(num11 >= 10.0))
		{
			num11 = 10.0;
		}
		double val = num10 / ((!(num7 <= 2400.0) && !(num7 <= num8 * 4.5)) ? Math.Min(num7, 2200.0) : num7);
		double val2 = num11 / num8;
		double num12 = Math.Min(val, val2);
		if (!(num12 <= 2.0))
		{
			num12 = 2.0;
		}
		if (!(num12 >= 0.1))
		{
			num12 = 0.1;
		}
		Matrix identity = Matrix.Identity;
		identity.Scale(num12, num12);
		double num13 = num3 + num7 / 2.0;
		double num14 = num5 + num8 / 2.0;
		identity.OffsetX = ((!(num7 <= 2400.0) && num7 > num8 * 4.5 && !(num7 * num12 <= num10)) ? (num9 - num3 * num12) : (num / 2.0 - num13 * num12));
		identity.OffsetY = num2 / 2.0 - num14 * num12;
		matrixTransform.Matrix = identity;
	}

	private void vrqsbYgPNiy(object sender, MouseWheelEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		MatrixTransform obj = ((UIElement)DrawingGrid).RenderTransform as MatrixTransform;
		Matrix matrix = obj.Matrix;
		double num = ((e.Delta <= 0) ? (930.0 / 1023.0) : 1.1);
		Point position = e.GetPosition((IInputElement)ViewBorder);
		matrix.ScaleAt(num, num, position.X, position.Y);
		obj.Matrix = matrix;
		e.Handled = true;
	}

	private void BWisbdmf5Av(object sender, MouseButtonEventArgs e)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)ViewBorder).CaptureMouse())
		{
			if (YoWsvOOAeOb)
			{
				kllsvqcPxe6 = e.GetPosition((IInputElement)OverlayCanvas);
				Canvas.SetLeft((UIElement)ZoomRect, kllsvqcPxe6.X);
				Canvas.SetTop((UIElement)ZoomRect, kllsvqcPxe6.Y);
				((FrameworkElement)ZoomRect).Width = 0.0;
				((FrameworkElement)ZoomRect).Height = 0.0;
				((UIElement)ZoomRect).Visibility = Visibility.Visible;
			}
			else
			{
				fiXsv1wkG7Y = e.GetPosition((IInputElement)ViewBorder);
				MatrixTransform matrixTransform = ((UIElement)DrawingGrid).RenderTransform as MatrixTransform;
				Matrix matrix = matrixTransform.Matrix;
				double offsetX = matrix.OffsetX;
				matrix = matrixTransform.Matrix;
				mZgsv73vXky = new Point(offsetX, matrix.OffsetY);
			}
		}
	}

	private void gYWsbp2rgjM(object sender, MouseEventArgs e)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)ViewBorder).IsMouseCaptured)
		{
			if (!YoWsvOOAeOb)
			{
				Point position = e.GetPosition((IInputElement)ViewBorder);
				Vector val = fiXsv1wkG7Y - position;
				MatrixTransform obj = ((UIElement)DrawingGrid).RenderTransform as MatrixTransform;
				Matrix matrix = obj.Matrix;
				matrix.OffsetX = mZgsv73vXky.X - val.X;
				matrix.OffsetY = mZgsv73vXky.Y - val.Y;
				obj.Matrix = matrix;
			}
			else
			{
				Point position2 = e.GetPosition((IInputElement)OverlayCanvas);
				double length = Math.Min(position2.X, kllsvqcPxe6.X);
				double length2 = Math.Min(position2.Y, kllsvqcPxe6.Y);
				double width = Math.Abs(position2.X - kllsvqcPxe6.X);
				double height = Math.Abs(position2.Y - kllsvqcPxe6.Y);
				Canvas.SetLeft((UIElement)ZoomRect, length);
				Canvas.SetTop((UIElement)ZoomRect, length2);
				((FrameworkElement)ZoomRect).Width = width;
				((FrameworkElement)ZoomRect).Height = height;
			}
		}
	}

	private void VHMsbtAkxhU(object sender, MouseButtonEventArgs e)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)ViewBorder).ReleaseMouseCapture();
		if (YoWsvOOAeOb)
		{
			YoWsvOOAeOb = false;
			Cursor = Cursors.Arrow;
			((UIElement)ZoomRect).Visibility = Visibility.Collapsed;
			if (((FrameworkElement)ZoomRect).Width > 10.0 && !(((FrameworkElement)ZoomRect).Height <= 10.0))
			{
				double left = Canvas.GetLeft((UIElement)ZoomRect);
				double top = Canvas.GetTop((UIElement)ZoomRect);
				double width = ((FrameworkElement)ZoomRect).Width;
				double height = ((FrameworkElement)ZoomRect).Height;
				MatrixTransform matrixTransform = ((UIElement)DrawingGrid).RenderTransform as MatrixTransform;
				Matrix matrix = matrixTransform.Matrix;
				double val = ((FrameworkElement)ViewBorder).ActualWidth / width;
				double val2 = ((FrameworkElement)ViewBorder).ActualHeight / height;
				double num = Math.Min(val, val2);
				double num2 = left + width / 2.0;
				double num3 = top + height / 2.0;
				matrix.ScaleAt(num, num, num2, num3);
				matrix.Translate(((FrameworkElement)ViewBorder).ActualWidth / 2.0 - num2, ((FrameworkElement)ViewBorder).ActualHeight / 2.0 - num3);
				matrixTransform.Matrix = matrix;
			}
		}
	}

	private void wDVsbztnn8U(object sender, RoutedEventArgs e)
	{
		YoWsvOOAeOb = true;
		Cursor = Cursors.Cross;
	}

	private void RXlsvVAKHeM(object sender, RoutedEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		MatrixTransform obj = ((UIElement)DrawingGrid).RenderTransform as MatrixTransform;
		Matrix matrix = obj.Matrix;
		matrix.ScaleAt(0.5, 0.5, ((FrameworkElement)ViewBorder).ActualWidth / 2.0, ((FrameworkElement)ViewBorder).ActualHeight / 2.0);
		obj.Matrix = matrix;
	}

	private void kcnsvnCif3E(object sender, RoutedEventArgs e)
	{
		V3ssbFLZujV();
	}

	private void uN3svsSBJar()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (ShopDrawingGrid == null || ShopViewBorder == null)
		{
			return;
		}
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			if (beamDetailingViewModel.ShopCanvasLines != null)
			{
				foreach (PreviewLineItem shopCanvasLine in beamDetailingViewModel.ShopCanvasLines)
				{
					num = Math.Min(num, Math.Min(shopCanvasLine.X1, shopCanvasLine.X2));
					num2 = Math.Max(num2, Math.Max(shopCanvasLine.X1, shopCanvasLine.X2));
					num3 = Math.Min(num3, Math.Min(shopCanvasLine.Y1, shopCanvasLine.Y2));
					num4 = Math.Max(num4, Math.Max(shopCanvasLine.Y1, shopCanvasLine.Y2));
				}
			}
			if (beamDetailingViewModel.ShopCanvasTexts != null)
			{
				foreach (PreviewTextItem shopCanvasText in beamDetailingViewModel.ShopCanvasTexts)
				{
					num = Math.Min(num, shopCanvasText.X);
					num2 = Math.Max(num2, shopCanvasText.X + 60.0);
					num3 = Math.Min(num3, shopCanvasText.Y);
					num4 = Math.Max(num4, shopCanvasText.Y + 20.0);
				}
			}
		}
		if (num == double.MaxValue || num2 <= num || num3 == double.MaxValue || num4 <= num3)
		{
			num = 50.0;
			num2 = 1800.0;
			num3 = 50.0;
			num4 = 900.0;
		}
		lorsvHxdWTS(new Rect(new Point(num, num3), new Point(num2, num4)));
	}

	private void lorsvHxdWTS(Rect rect_0)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		if (ShopDrawingGrid == null || ShopViewBorder == null)
		{
			return;
		}
		MatrixTransform matrixTransform = ((UIElement)ShopDrawingGrid).RenderTransform as MatrixTransform;
		if (matrixTransform == null)
		{
			matrixTransform = new MatrixTransform();
			((UIElement)ShopDrawingGrid).RenderTransform = matrixTransform;
		}
		double num;
		if (FloorPlanViewBorder != null && !(((FrameworkElement)FloorPlanViewBorder).ActualWidth <= 20.0))
		{
			num = ((FrameworkElement)FloorPlanViewBorder).ActualWidth;
		}
		else
		{
			num = ((ViewBorder != null && !(((FrameworkElement)ViewBorder).ActualWidth <= 20.0)) ? ((FrameworkElement)ViewBorder).ActualWidth : 1050.0);
		}
		double num2;
		if (FloorPlanViewBorder != null && !(((FrameworkElement)FloorPlanViewBorder).ActualHeight <= 20.0))
		{
			num2 = ((FrameworkElement)FloorPlanViewBorder).ActualHeight;
		}
		else
		{
			num2 = ((ViewBorder != null && !(((FrameworkElement)ViewBorder).ActualHeight <= 20.0)) ? ((FrameworkElement)ViewBorder).ActualHeight : 550.0);
		}
		double num3 = ((((FrameworkElement)ShopViewBorder).ActualWidth <= 20.0) ? num : ((FrameworkElement)ShopViewBorder).ActualWidth);
		double num4 = ((((FrameworkElement)ShopViewBorder).ActualHeight <= 20.0) ? num2 : ((FrameworkElement)ShopViewBorder).ActualHeight);
		double num5 = Math.Max(20.0, rect_0.Width);
		double num6 = Math.Max(20.0, rect_0.Height);
		double num7 = Math.Max(20.0, num3 - 48.0);
		double num8 = Math.Min(val2: Math.Max(20.0, num4 - 48.0) / num6, val1: num7 / num5);
		if (!(num8 <= 2.8))
		{
			num8 = 2.8;
		}
		if (!(num8 >= 0.015))
		{
			num8 = 0.015;
		}
		Matrix identity = Matrix.Identity;
		identity.Scale(num8, num8);
		double num9 = rect_0.X + num5 * 0.5;
		double num10 = rect_0.Y + num6 * 0.5;
		identity.OffsetX = num3 * 0.5 - num9 * num8;
		identity.OffsetY = num4 * 0.5 - num10 * num8;
		matrixTransform.Matrix = identity;
		if (((FrameworkElement)ShopViewBorder).ActualWidth > 20.0)
		{
			return;
		}
		((DispatcherObject)this).Dispatcher.BeginInvoke((DispatcherPriority)6, (Delegate)(Action)(() =>
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (ShopViewBorder != null && !(((FrameworkElement)ShopViewBorder).ActualWidth <= 20.0))
			{
				lorsvHxdWTS(rect_0);
			}
		}));
	}

	private void Bi7svUEs0E0(object sender, RoutedEventArgs e)
	{
		uN3svsSBJar();
	}

	private void lFQsvLq3uha(object sender, RoutedEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			lorsvHxdWTS(beamDetailingViewModel.ShopMcdBounds);
		}
	}

	private void cTNsvCupSDV(object sender, RoutedEventArgs e)
	{
		if (sender is Button { ContextMenu: not null } button)
		{
			button.ContextMenu.PlacementTarget = button;
			button.ContextMenu.Placement = PlacementMode.Bottom;
			button.ContextMenu.DataContext = DataContext;
			button.ContextMenu.IsOpen = true;
		}
	}

	private void NXvsviYfZZN(object sender, RoutedEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (sender is Button { Tag: var tag } && tag is Rect rect_)
		{
			lorsvHxdWTS(rect_);
		}
	}

	private void My4sveC1efj(object sender, MouseWheelEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)ShopDrawingGrid).RenderTransform is MatrixTransform { Matrix: var matrix } matrixTransform)
		{
			double num = ((e.Delta <= 0) ? 0.8928571428571428 : 1.12);
			Point position = e.GetPosition((IInputElement)ShopViewBorder);
			matrix.ScaleAt(num, num, position.X, position.Y);
			matrixTransform.Matrix = matrix;
			e.Handled = true;
		}
	}

	private void QdNsvlFwbTL(object sender, MouseButtonEventArgs e)
	{
		Y4hsv3iPJvu(e);
	}

	private void zENsvMcPEPi(object sender, MouseButtonEventArgs e)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Middle)
		{
			B2dsvK8t8Mn = true;
			iiOsvgL3qcs = e.GetPosition((IInputElement)ShopViewBorder);
			if (((UIElement)ShopDrawingGrid).RenderTransform is MatrixTransform matrixTransform)
			{
				Matrix matrix = matrixTransform.Matrix;
				double offsetX = matrix.OffsetX;
				matrix = matrixTransform.Matrix;
				JkWsvamLcxl = new Point(offsetX, matrix.OffsetY);
			}
			((UIElement)ShopViewBorder).CaptureMouse();
			e.Handled = true;
		}
	}

	private void fpEsv9LnmBe(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Middle && B2dsvK8t8Mn)
		{
			B2dsvK8t8Mn = false;
			((UIElement)ShopViewBorder).ReleaseMouseCapture();
			e.Handled = true;
		}
	}

	private void vISsvxSbijG()
	{
	}

	private void lNhsvm7Gy3x(object sender, MouseEventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (!B2dsvK8t8Mn || e.MiddleButton != MouseButtonState.Pressed)
		{
			if (B2dsvK8t8Mn && e.MiddleButton != MouseButtonState.Pressed)
			{
				B2dsvK8t8Mn = false;
				((UIElement)ShopViewBorder).ReleaseMouseCapture();
			}
			bq7svZ4xQ0L(e);
			return;
		}
		Point position = e.GetPosition((IInputElement)ShopViewBorder);
		Vector val = iiOsvgL3qcs - position;
		if (((UIElement)ShopDrawingGrid).RenderTransform is MatrixTransform { Matrix: var matrix } matrixTransform)
		{
			matrix.OffsetX = JkWsvamLcxl.X - val.X;
			matrix.OffsetY = JkWsvamLcxl.Y - val.Y;
			matrixTransform.Matrix = matrix;
		}
		bq7svZ4xQ0L(e);
	}

	private void i09svjJWuvs(object sender, MouseButtonEventArgs e)
	{
		if (!eoSsvPEnmHL(e))
		{
			((UIElement)ShopViewBorder).ReleaseMouseCapture();
		}
	}

	private void fGjsvNx7O8t(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 13 && DataContext is BeamDetailingViewModel { IsPickingTitleBlockRegion: not false } beamDetailingViewModel)
		{
			beamDetailingViewModel.IsPickingTitleBlockRegion = false;
			W6XsvcBtqsa();
			beamDetailingViewModel.RefreshShopCanvasCommand?.Execute(null);
			e.Handled = true;
		}
	}

	private void W6XsvcBtqsa()
	{
		qZHsvEveE85 = false;
		if (ShopPickRubberBand != null)
		{
			((UIElement)ShopPickRubberBand).Visibility = Visibility.Collapsed;
		}
		if (ShopSnapMarker != null)
		{
			((UIElement)ShopSnapMarker).Visibility = Visibility.Collapsed;
		}
		if (ShopSnapCrosshairH != null)
		{
			((UIElement)ShopSnapCrosshairH).Visibility = Visibility.Collapsed;
		}
		if (ShopSnapCrosshairV != null)
		{
			((UIElement)ShopSnapCrosshairV).Visibility = Visibility.Collapsed;
		}
		if (ShopSnapTagBorder != null)
		{
			((UIElement)ShopSnapTagBorder).Visibility = Visibility.Collapsed;
		}
		if (ShopViewBorder != null && ((UIElement)ShopViewBorder).IsMouseCaptured)
		{
			((UIElement)ShopViewBorder).ReleaseMouseCapture();
		}
	}

	private Point X2dsvTaY62D(BeamDetailingViewModel beamDetailingViewModel_0, MouseEventArgs mouseEventArgs_0, out Point point_8, out bool bool_6, out string string_0)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Point position = mouseEventArgs_0.GetPosition((IInputElement)ShopDrawingGrid);
		double num = 1.0;
		if (((UIElement)ShopDrawingGrid).RenderTransform is MatrixTransform { Matrix: var matrix } matrixTransform && Math.Abs(matrix.M11) > 0.05)
		{
			matrix = matrixTransform.Matrix;
			num = Math.Abs(matrix.M11);
		}
		double double_ = 20.0 / num;
		bool_6 = beamDetailingViewModel_0.VRTsFzgspMs(position, double_, out var point_9, out string_0);
		point_8 = ((UIElement)ShopDrawingGrid).TranslatePoint(point_9, (UIElement)ShopOverlayCanvas);
		return point_9;
	}

	private bool Y4hsv3iPJvu(MouseButtonEventArgs mouseButtonEventArgs_0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (DataContext is BeamDetailingViewModel { IsPickingTitleBlockRegion: not false } beamDetailingViewModel)
		{
			object originalSource = mouseButtonEventArgs_0.OriginalSource;
			DependencyObject val = (DependencyObject)((originalSource is DependencyObject) ? originalSource : null);
			if (val != null)
			{
				DependencyObject val2 = val;
				while (val2 != null && val2 != ShopViewBorder)
				{
					if (!(val2 is Button))
					{
						val2 = VisualTreeHelper.GetParent(val2);
						continue;
					}
					return false;
				}
			}
			Point val3 = X2dsvTaY62D(beamDetailingViewModel, mouseButtonEventArgs_0, out var point_, out var _, out var _);
			if (qZHsvEveE85)
			{
				W6XsvcBtqsa();
				beamDetailingViewModel.k5UsYVLkJHo(FrrsvoITSxX, val3);
			}
			else
			{
				qZHsvEveE85 = true;
				vDwsv49rNDJ = point_;
				FrrsvoITSxX = val3;
				if (ShopPickRubberBand != null)
				{
					Canvas.SetLeft((UIElement)ShopPickRubberBand, point_.X);
					Canvas.SetTop((UIElement)ShopPickRubberBand, point_.Y);
					((FrameworkElement)ShopPickRubberBand).Width = 0.0;
					((FrameworkElement)ShopPickRubberBand).Height = 0.0;
					((UIElement)ShopPickRubberBand).Visibility = Visibility.Visible;
				}
			}
			mouseButtonEventArgs_0.Handled = true;
			return true;
		}
		W6XsvcBtqsa();
		return false;
	}

	private bool bq7svZ4xQ0L(MouseEventArgs mouseEventArgs_0)
	{
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (!(DataContext is BeamDetailingViewModel { IsPickingTitleBlockRegion: not false } beamDetailingViewModel))
		{
			if (qZHsvEveE85 || (ShopSnapCrosshairH != null && ((UIElement)ShopSnapCrosshairH).Visibility == Visibility.Visible))
			{
				W6XsvcBtqsa();
			}
			return false;
		}
		X2dsvTaY62D(beamDetailingViewModel, mouseEventArgs_0, out var point_, out var bool_, out var string_);
		double num = Math.Max(400.0, ((FrameworkElement)ShopViewBorder).ActualWidth);
		double y = Math.Max(300.0, ((FrameworkElement)ShopViewBorder).ActualHeight);
		if (ShopSnapCrosshairH != null)
		{
			((Line)ShopSnapCrosshairH).X1 = 0.0;
			((Line)ShopSnapCrosshairH).Y1 = point_.Y;
			((Line)ShopSnapCrosshairH).X2 = num;
			((Line)ShopSnapCrosshairH).Y2 = point_.Y;
			((UIElement)ShopSnapCrosshairH).Visibility = Visibility.Visible;
		}
		if (ShopSnapCrosshairV != null)
		{
			((Line)ShopSnapCrosshairV).X1 = point_.X;
			((Line)ShopSnapCrosshairV).Y1 = 0.0;
			((Line)ShopSnapCrosshairV).X2 = point_.X;
			((Line)ShopSnapCrosshairV).Y2 = y;
			((UIElement)ShopSnapCrosshairV).Visibility = Visibility.Visible;
		}
		if (ShopSnapMarker != null)
		{
			if (!bool_)
			{
				((UIElement)ShopSnapMarker).Visibility = Visibility.Collapsed;
			}
			else
			{
				Canvas.SetLeft((UIElement)ShopSnapMarker, point_.X - 5.0);
				Canvas.SetTop((UIElement)ShopSnapMarker, point_.Y - 5.0);
				((UIElement)ShopSnapMarker).Visibility = Visibility.Visible;
			}
		}
		if (ShopSnapTagBorder != null && ShopSnapTagText != null)
		{
			string text = (qZHsvEveE85 ? "Click góc 2 (đường chéo)" : "Click góc 1");
			ShopSnapTagText.Text = text + " — " + string_;
			Canvas.SetLeft((UIElement)ShopSnapTagBorder, Math.Min(num - 220.0, point_.X + 14.0));
			Canvas.SetTop((UIElement)ShopSnapTagBorder, Math.Max(8.0, point_.Y + 14.0));
			((UIElement)ShopSnapTagBorder).Visibility = Visibility.Visible;
		}
		if (qZHsvEveE85 && ShopPickRubberBand != null)
		{
			Point val = ((UIElement)ShopDrawingGrid).TranslatePoint(FrrsvoITSxX, (UIElement)ShopOverlayCanvas);
			double length = Math.Min(val.X, point_.X);
			double length2 = Math.Min(val.Y, point_.Y);
			double width = Math.Abs(point_.X - val.X);
			double height = Math.Abs(point_.Y - val.Y);
			Canvas.SetLeft((UIElement)ShopPickRubberBand, length);
			Canvas.SetTop((UIElement)ShopPickRubberBand, length2);
			((FrameworkElement)ShopPickRubberBand).Width = width;
			((FrameworkElement)ShopPickRubberBand).Height = height;
		}
		return true;
	}

	private bool eoSsvPEnmHL(MouseButtonEventArgs mouseButtonEventArgs_0)
	{
		if (!(DataContext is BeamDetailingViewModel { IsPickingTitleBlockRegion: not false }))
		{
			return false;
		}
		mouseButtonEventArgs_0.Handled = true;
		return true;
	}

	private void fJQsvREwsDC(object sender, ScrollChangedEventArgs e)
	{
		if (HeaderScrollViewer != null)
		{
			HeaderScrollViewer.ScrollToHorizontalOffset(e.HorizontalOffset);
		}
	}

	private void UldsvJ4BFv1(object sender, RoutedEventArgs e)
	{
		if (ColBeamList != null)
		{
			ColBeamList.Width = zaCsvdD4x1h;
			ColBeamList.MinWidth = 300.0;
		}
	}

	private void FpfsvDxTPqI(object sender, RoutedEventArgs e)
	{
		if (ColBeamList != null)
		{
			zaCsvdD4x1h = ColBeamList.Width;
			if (zaCsvdD4x1h.IsAuto || !(zaCsvdD4x1h.Value >= 10.0))
			{
				zaCsvdD4x1h = new GridLength(600.0);
			}
			ColBeamList.MinWidth = 0.0;
			ColBeamList.Width = new GridLength(0.0);
		}
	}

	private void EF0svbJq5At(object sender, RoutedEventArgs e)
	{
		if (sender is Button { ContextMenu: not null } button)
		{
			button.ContextMenu.PlacementTarget = button;
			button.ContextMenu.Placement = PlacementMode.Bottom;
			button.ContextMenu.IsOpen = true;
		}
	}

	private void oRQsvvFmb1u(object sender, MouseWheelEventArgs e)
	{
		double num = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
		if (((FrameworkElement)SectionCanvas).LayoutTransform is ScaleTransform scaleTransform)
		{
			double num2 = scaleTransform.ScaleX * num;
			if (!(num2 >= 1.0))
			{
				num2 = 1.0;
			}
			if (!(num2 <= 5.0))
			{
				num2 = 5.0;
			}
			scaleTransform.ScaleX = num2;
			scaleTransform.ScaleY = num2;
			e.Handled = true;
		}
	}

	private void BgCsvBrYyn6(object sender, MouseButtonEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			Point position = e.GetPosition((IInputElement)SectionCanvas);
			beamDetailingViewModel.Q3Sso8oc3F6(position.X, position.Y);
		}
	}

	private void ljgsvGacDle(object sender, RoutedEventArgs e)
	{
	}

	private void Xxmsvhwkkjc(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			List<RebarSetModel> list = ((ListBox)RebarListBox).SelectedItems.Cast<RebarSetModel>().ToList();
			if (list.Count != 0)
			{
				beamDetailingViewModel.DHLsoSFwWN0(list);
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_PleaseSelectItemToDelete, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
	}

	private void q8EsvwPHSAK(object sender, SelectionChangedEventArgs e)
	{
		if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			beamDetailingViewModel.SelectedRebarSets = ((ListBox)RebarListBox).SelectedItems;
		}
	}

	private void vPIsvQ62iPQ(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			object obj = (sender as TreeViewItem)?.DataContext;
			if (!(obj is BeamGroupTreeItem selectedBeamListItem))
			{
				if (obj is BeamSpanTreeItem nBwI7vnBXrrX1Citw5O4_)
				{
					beamDetailingViewModel.DoQsAmp4igm(nBwI7vnBXrrX1Citw5O4_);
				}
			}
			else
			{
				beamDetailingViewModel.SelectedBeamListItem = selectedBeamListItem;
			}
		}
		e.Handled = true;
	}

	private void qYOsv6ooIjy()
	{
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		if (FloorPlanDrawingGrid == null || FloorPlanViewBorder == null)
		{
			return;
		}
		MatrixTransform matrixTransform = ((UIElement)FloorPlanDrawingGrid).RenderTransform as MatrixTransform;
		if (matrixTransform == null)
		{
			matrixTransform = new MatrixTransform();
			((UIElement)FloorPlanDrawingGrid).RenderTransform = matrixTransform;
		}
		double num;
		if (((FrameworkElement)FloorPlanViewBorder).ActualWidth <= 40.0)
		{
			num = ((!(((FrameworkElement)ViewBorder).ActualWidth <= 40.0)) ? ((FrameworkElement)ViewBorder).ActualWidth : 1000.0);
		}
		else
		{
			num = ((FrameworkElement)FloorPlanViewBorder).ActualWidth;
		}
		double num2;
		if (((FrameworkElement)FloorPlanViewBorder).ActualHeight <= 40.0)
		{
			num2 = ((((FrameworkElement)ViewBorder).ActualHeight <= 40.0) ? 650.0 : ((FrameworkElement)ViewBorder).ActualHeight);
		}
		else
		{
			num2 = ((FrameworkElement)FloorPlanViewBorder).ActualHeight;
		}
		Rect val = new Rect(60.0, 40.0, 1750.0, 960.0);
		if (DataContext is BeamDetailingViewModel { FloorPlanBounds: var floorPlanBounds } beamDetailingViewModel && floorPlanBounds.Width > 20.0)
		{
			floorPlanBounds = beamDetailingViewModel.FloorPlanBounds;
			if (floorPlanBounds.Height > 20.0)
			{
				val = beamDetailingViewModel.FloorPlanBounds;
			}
		}
		double num3 = Math.Max(40.0, num - 56.0);
		double num4 = Math.Min(val2: Math.Max(40.0, num2 - 56.0) / Math.Max(20.0, val.Height), val1: num3 / Math.Max(20.0, val.Width));
		if (!(num4 <= 2.5))
		{
			num4 = 2.5;
		}
		if (!(num4 >= 0.12))
		{
			num4 = 0.12;
		}
		Matrix identity = Matrix.Identity;
		identity.Scale(num4, num4);
		double num5 = val.X + val.Width * 0.5;
		double num6 = val.Y + val.Height * 0.5;
		identity.OffsetX = num * 0.5 - num5 * num4;
		identity.OffsetY = num2 * 0.5 - num6 * num4;
		matrixTransform.Matrix = identity;
		if (DataContext is BeamDetailingViewModel beamDetailingViewModel2)
		{
			beamDetailingViewModel2.jKlsYQTa4mV(identity.M11);
		}
	}

	private void p5hsvrr4g8c(object sender, RoutedEventArgs e)
	{
		qYOsv6ooIjy();
	}

	private void W7BsvXCHtL2(object sender, MouseWheelEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)FloorPlanDrawingGrid)?.RenderTransform is MatrixTransform { Matrix: var matrix } matrixTransform)
		{
			double num = ((e.Delta <= 0) ? 0.8771929824561404 : 1.14);
			Point position = e.GetPosition((IInputElement)FloorPlanViewBorder);
			matrix.ScaleAt(num, num, position.X, position.Y);
			matrixTransform.Matrix = matrix;
			if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
			{
				beamDetailingViewModel.jKlsYQTa4mV(matrix.M11);
			}
			e.Handled = true;
		}
	}

	private void RiLsv01WtAN(object sender, MouseButtonEventArgs e)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Matrix matrix;
		if (e.ChangedButton != MouseButton.Middle)
		{
			if (e.ChangedButton == MouseButton.Left || e.ChangedButton == MouseButton.Right)
			{
				iDcsvYXCvJ1 = e.GetPosition((IInputElement)FloorPlanViewBorder);
				cATsvF1ciYp = false;
				ytEsvkXRYCI = iDcsvYXCvJ1;
				if (((UIElement)FloorPlanDrawingGrid)?.RenderTransform is MatrixTransform matrixTransform)
				{
					matrix = matrixTransform.Matrix;
					double offsetX = matrix.OffsetX;
					matrix = matrixTransform.Matrix;
					giCsvAg2byI = new Point(offsetX, matrix.OffsetY);
				}
				((UIElement)FloorPlanViewBorder).CaptureMouse();
			}
		}
		else
		{
			cATsvF1ciYp = true;
			ytEsvkXRYCI = e.GetPosition((IInputElement)FloorPlanViewBorder);
			if (((UIElement)FloorPlanDrawingGrid)?.RenderTransform is MatrixTransform matrixTransform2)
			{
				matrix = matrixTransform2.Matrix;
				double offsetX2 = matrix.OffsetX;
				matrix = matrixTransform2.Matrix;
				giCsvAg2byI = new Point(offsetX2, matrix.OffsetY);
			}
			((UIElement)FloorPlanViewBorder).CaptureMouse();
			e.Handled = true;
		}
	}

	private void Mqksv2jrRaB(object sender, MouseEventArgs e)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (!((UIElement)FloorPlanViewBorder).IsMouseCaptured)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)FloorPlanViewBorder);
		if (!cATsvF1ciYp && (e.LeftButton == MouseButtonState.Pressed || e.RightButton == MouseButtonState.Pressed))
		{
			Vector val = position - iDcsvYXCvJ1;
			if (!(val.Length <= 5.0))
			{
				cATsvF1ciYp = true;
			}
		}
		if (cATsvF1ciYp && (e.LeftButton == MouseButtonState.Pressed || e.MiddleButton == MouseButtonState.Pressed || e.RightButton == MouseButtonState.Pressed))
		{
			Vector val2 = ytEsvkXRYCI - position;
			if (((UIElement)FloorPlanDrawingGrid)?.RenderTransform is MatrixTransform { Matrix: var matrix } matrixTransform)
			{
				matrix.OffsetX = giCsvAg2byI.X - val2.X;
				matrix.OffsetY = giCsvAg2byI.Y - val2.Y;
				matrixTransform.Matrix = matrix;
			}
		}
	}

	private void H1lsvf24uJB(object sender, MouseButtonEventArgs e)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)FloorPlanViewBorder).IsMouseCaptured)
		{
			((UIElement)FloorPlanViewBorder).ReleaseMouseCapture();
		}
		if (e.ChangedButton == MouseButton.Left && !cATsvF1ciYp)
		{
			if (DataContext is BeamDetailingViewModel beamDetailingViewModel && FloorPlanDrawingGrid != null)
			{
				Point position = e.GetPosition((IInputElement)FloorPlanDrawingGrid);
				bool bool_ = (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2;
				beamDetailingViewModel.OWXsdH6XrMd(position, bool_89: false, bool_);
			}
		}
		else if (e.ChangedButton == MouseButton.Right && !cATsvF1ciYp && FloorPlanDrawingGrid != null)
		{
			Point position2 = e.GetPosition((IInputElement)FloorPlanDrawingGrid);
			VYcsvImv96g(position2);
			e.Handled = true;
		}
		cATsvF1ciYp = false;
	}

	private void VYcsvImv96g(Point point_8)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		object dataContext = DataContext;
		BeamDetailingViewModel CSS3wbM6Zlu = dataContext as BeamDetailingViewModel;
		if (CSS3wbM6Zlu == null)
		{
			return;
		}
		CSS3wbM6Zlu.nuFsY4hNdtO(point_8, out var WD63wvWJ6xJ, out var NIe3wBQWmEi);
		if (NIe3wBQWmEi != null && CSS3wbM6Zlu.SelectedGroup != NIe3wBQWmEi)
		{
			CSS3wbM6Zlu.SelectedGroup = NIe3wBQWmEi;
		}
		ContextMenu contextMenu = new ContextMenu();
		if (WD63wvWJ6xJ != null)
		{
			MenuItem newItem = new MenuItem
			{
				Header = "[Nút Đang Chọn] " + WD63wvWJ6xJ.Label + " — Dầm " + WD63wvWJ6xJ.Group?.Name,
				IsEnabled = false,
				FontWeight = FontWeights.Bold
			};
			contextMenu.Items.Add(newItem);
			contextMenu.Items.Add(new Separator());
			if (WD63wvWJ6xJ.Kind == FloorPlanNodeHitKind.Support)
			{
				MenuItem menuItem = new MenuItem
				{
					Header = $"Chuyển Gối G{WD63wvWJ6xJ.Index + 1} → Dầm phụ (Tạo Đai treo)"
				};
				menuItem.Click += (object sender, RoutedEventArgs e) =>
				{
					CSS3wbM6Zlu.pDcsYoOZUy0(WD63wvWJ6xJ);
				};
				contextMenu.Items.Add(menuItem);
				MenuItem menuItem2 = new MenuItem
				{
					Header = $"Chuyển Gối G{WD63wvWJ6xJ.Index + 1} → Gối Ảo (Đầu thừa / Giật cấp)"
				};
				menuItem2.Click += (object sender, RoutedEventArgs e) =>
				{
					CSS3wbM6Zlu.PqfsYkweG1e(WD63wvWJ6xJ);
				};
				contextMenu.Items.Add(menuItem2);
				MenuItem menuItem3 = new MenuItem
				{
					Header = $"Xóa Gối G{WD63wvWJ6xJ.Index + 1} (Gộp nhịp liên thông)"
				};
				menuItem3.Click += (object sender, RoutedEventArgs e) =>
				{
					CSS3wbM6Zlu.pV2sYA7GBlG(WD63wvWJ6xJ);
				};
				contextMenu.Items.Add(menuItem3);
				contextMenu.Items.Add(new Separator());
			}
			else if (WD63wvWJ6xJ.Kind != FloorPlanNodeHitKind.SecondaryBeam)
			{
				if (WD63wvWJ6xJ.Kind == FloorPlanNodeHitKind.Span && WD63wvWJ6xJ.Group?.Spans != null && WD63wvWJ6xJ.Group.Spans.Count > 1)
				{
					MenuItem menuItem4 = new MenuItem
					{
						Header = $"Tách Nhóm Dầm tại Nhịp N{WD63wvWJ6xJ.Index + 1}"
					};
					menuItem4.Click += (object sender, RoutedEventArgs e) =>
					{
						CSS3wbM6Zlu.Ii9sYdX7mdH(WD63wvWJ6xJ);
					};
					contextMenu.Items.Add(menuItem4);
					contextMenu.Items.Add(new Separator());
				}
			}
			else
			{
				MenuItem menuItem5 = new MenuItem
				{
					Header = $"Chuyển Dầm phụ DP{WD63wvWJ6xJ.Index + 1} → Gối đỡ chính (Chia nhịp)"
				};
				menuItem5.Click += (object sender, RoutedEventArgs e) =>
				{
					CSS3wbM6Zlu.xmrsYFJG3gA(WD63wvWJ6xJ);
				};
				contextMenu.Items.Add(menuItem5);
				MenuItem menuItem6 = new MenuItem
				{
					Header = $"Xóa Dầm phụ DP{WD63wvWJ6xJ.Index + 1} (Bỏ đai treo)"
				};
				menuItem6.Click += (object sender, RoutedEventArgs e) =>
				{
					CSS3wbM6Zlu.xZxsYYLbPG0(WD63wvWJ6xJ);
				};
				contextMenu.Items.Add(menuItem6);
				contextMenu.Items.Add(new Separator());
			}
		}
		else if (NIe3wBQWmEi != null)
		{
			MenuItem newItem2 = new MenuItem
			{
				Header = $"[Dầm Đang Chọn] {NIe3wBQWmEi.Name} ({NIe3wBQWmEi.SectionDisplayText})",
				IsEnabled = false,
				FontWeight = FontWeights.Bold
			};
			contextMenu.Items.Add(newItem2);
			contextMenu.Items.Add(new Separator());
		}
		if (NIe3wBQWmEi != null)
		{
			MenuItem menuItem7 = new MenuItem
			{
				Header = "Bố Trí Thép Nhanh cho Dầm đang chọn / đã tích...",
				FontWeight = FontWeights.SemiBold
			};
			menuItem7.Click += (object sender, RoutedEventArgs e) =>
			{
				CSS3wbM6Zlu.QuickRebarLayoutCommand?.Execute(null);
			};
			contextMenu.Items.Add(menuItem7);
			MenuItem menuItem8 = new MenuItem
			{
				Header = "Mở sang Tab 2: Chi Tiết Thép Dầm (3D & Mặt Đứng)"
			};
			menuItem8.Click += (object sender, RoutedEventArgs e) =>
			{
				CSS3wbM6Zlu.SelectedCanvasTabIndex = 1;
			};
			contextMenu.Items.Add(menuItem8);
			MenuItem menuItem9 = new MenuItem
			{
				Header = "Mở sang Tab 3: Bản Vẽ Triển Khai Dầm (Shop Drawing)"
			};
			menuItem9.Click += (object sender, RoutedEventArgs e) =>
			{
				CSS3wbM6Zlu.SelectedCanvasTabIndex = 2;
			};
			contextMenu.Items.Add(menuItem9);
			MenuItem menuItem10 = new MenuItem
			{
				Header = "Đảo chiều nhịp dầm (Trái ↔ Phải)"
			};
			menuItem10.Click += (object sender, RoutedEventArgs e) =>
			{
				CSS3wbM6Zlu.m59s4OkJYXj(NIe3wBQWmEi);
			};
			contextMenu.Items.Add(menuItem10);
			contextMenu.Items.Add(new Separator());
			MenuItem menuItem11 = new MenuItem
			{
				Header = "Chế độ Bản vẽ: MCD + MCN (Dầm chính)",
				IsCheckable = true,
				IsChecked = (NIe3wBQWmEi.ShopDetailMode == BeamShopDetailMode.McdAndMcn)
			};
			menuItem11.Click += (object sender, RoutedEventArgs e) =>
			{
				CSS3wbM6Zlu.vY2sYq56f42(NIe3wBQWmEi, BeamShopDetailMode.McdAndMcn);
			};
			contextMenu.Items.Add(menuItem11);
			MenuItem menuItem12 = new MenuItem
			{
				Header = "Chế độ Bản vẽ: Chỉ MCN (Dầm phụ)",
				IsCheckable = true,
				IsChecked = (NIe3wBQWmEi.ShopDetailMode == BeamShopDetailMode.McnOnly)
			};
			menuItem12.Click += (object sender, RoutedEventArgs e) =>
			{
				CSS3wbM6Zlu.vY2sYq56f42(NIe3wBQWmEi, BeamShopDetailMode.McnOnly);
			};
			contextMenu.Items.Add(menuItem12);
			MenuItem menuItem13 = new MenuItem
			{
				Header = "Chế độ Bản vẽ: Bỏ qua (Không vẽ)",
				IsCheckable = true,
				IsChecked = (NIe3wBQWmEi.ShopDetailMode == BeamShopDetailMode.None)
			};
			menuItem13.Click += (object sender, RoutedEventArgs e) =>
			{
				CSS3wbM6Zlu.vY2sYq56f42(NIe3wBQWmEi, BeamShopDetailMode.None);
			};
			contextMenu.Items.Add(menuItem13);
			contextMenu.Items.Add(new Separator());
			MenuItem menuItem14 = new MenuItem
			{
				Header = "Chuyển Tất Cả Gối Dầm → Dầm Phụ"
			};
			menuItem14.Click += (object sender, RoutedEventArgs e) =>
			{
				CSS3wbM6Zlu.ConvertAllBeamSupportsToSecondaryCommand?.Execute(null);
			};
			contextMenu.Items.Add(menuItem14);
			MenuItem menuItem15 = new MenuItem
			{
				Header = "Chuyển Tất Cả Dầm Phụ → Gối Đỡ Chính"
			};
			menuItem15.Click += (object sender, RoutedEventArgs e) =>
			{
				CSS3wbM6Zlu.ConvertAllSecondaryBeamsToSupportsCommand?.Execute(null);
			};
			contextMenu.Items.Add(menuItem15);
			contextMenu.Items.Add(new Separator());
		}
		MenuItem menuItem16 = new MenuItem
		{
			Header = "Zoom Toàn Bộ Mặt Bằng"
		};
		menuItem16.Click += p5hsvrr4g8c;
		contextMenu.Items.Add(menuItem16);
		contextMenu.PlacementTarget = (UIElement)FloorPlanViewBorder;
		contextMenu.IsOpen = true;
	}

	private void iXSsvyHxSGK(object sender, RoutedEventArgs e)
	{
		if (sender is CheckBox { DataContext: BeamGroupModel dataContext } checkBox && DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			beamDetailingViewModel.eyhsYg8Ocvl(dataContext, checkBox.IsChecked == true);
			beamDetailingViewModel.UpdateFloorPlanCanvas(force: true);
		}
	}

	private void skRsvSAY6oy(object sender, MouseButtonEventArgs e)
	{
		if (sender is FrameworkElement { Tag: BeamGroupModel tag } && DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			beamDetailingViewModel.T8JsY8usdNk(tag);
			e.Handled = true;
		}
	}

	private void oR2svW2lO2o(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox { DataContext: BeamGroupModel dataContext } textBox && DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
			beamDetailingViewModel.AOvsFRCqss5(dataContext);
		}
	}

	private void xMIsv8kJm0p(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 6 && sender is TextBox { DataContext: BeamGroupModel dataContext } textBox && DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
			beamDetailingViewModel.AOvsFRCqss5(dataContext);
			e.Handled = true;
		}
	}

	private void QA4sv5JMmAf(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void kjksvutaC6c(object sender, RoutedEventArgs e)
	{
		try
		{
			if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
			{
				beamDetailingViewModel.PendingAction = "CreateReinforcement";
				beamDetailingViewModel.ExEvent.Raise();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error);
		}
	}


	internal static bool SUXE7mwlv7uisd3p1I7Q()
	{
		return Cq3nkpwlbSbor9yj2pjf == null;
	}
}
