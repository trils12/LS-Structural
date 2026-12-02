using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models.V2;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public partial class BeamDetailingWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private Point YbVsyQiyGUL;

	private Point FtNsy6sGNb9;

	private bool zhqsyrcd1Xd;

	private Point kwWsyX1nrks;

	private GridLength tqwsy0y6bjD = new GridLength(600.0);

	private bool myCsy2ioI40;

	private static object qn5WwEw99oftZeIH7ujX;

	public BeamDetailingWindow()
	{
		InitializeComponent();
		Loaded += e5YsyMn67mH;
	}

	private void e5YsyMn67mH(object sender, RoutedEventArgs e)
	{
		mXnsy9mft60();
		if (DataContext is BeamDetailingViewModelV2 beamDetailingViewModelV2)
		{
			beamDetailingViewModelV2.FitViewRequested = mXnsy9mft60;
		}
	}

	private void mXnsy9mft60()
	{
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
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
		if (DataContext is BeamDetailingViewModelV2 beamDetailingViewModelV2)
		{
			if (beamDetailingViewModelV2.CanvasLines != null && beamDetailingViewModelV2.CanvasLines.Count > 0)
			{
				foreach (PreviewLineItemV2 canvasLine in beamDetailingViewModelV2.CanvasLines)
				{
					num3 = Math.Min(num3, Math.Min(canvasLine.X1, canvasLine.X2));
					num4 = Math.Max(num4, Math.Max(canvasLine.X1, canvasLine.X2));
					num5 = Math.Min(num5, Math.Min(canvasLine.Y1, canvasLine.Y2));
					num6 = Math.Max(num6, Math.Max(canvasLine.Y1, canvasLine.Y2));
				}
			}
			if (beamDetailingViewModelV2.CanvasTexts != null && beamDetailingViewModelV2.CanvasTexts.Count > 0)
			{
				foreach (PreviewTextItemV2 canvasText in beamDetailingViewModelV2.CanvasTexts)
				{
					num3 = Math.Min(num3, canvasText.X);
					num4 = Math.Max(num4, canvasText.X);
					num5 = Math.Min(num5, canvasText.Y);
					num6 = Math.Max(num6, canvasText.Y);
				}
			}
			if (beamDetailingViewModelV2.CanvasShapes != null && beamDetailingViewModelV2.CanvasShapes.Count > 0)
			{
				foreach (PreviewShapeItemV2 canvasShape in beamDetailingViewModelV2.CanvasShapes)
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
		double num9 = num - 80.0;
		double num10 = num2 - 80.0;
		if (!(num9 >= 10.0))
		{
			num9 = 10.0;
		}
		if (!(num10 >= 10.0))
		{
			num10 = 10.0;
		}
		double val = num9 / num7;
		double val2 = num10 / num8;
		double num11 = Math.Min(val, val2);
		if (!(num11 <= 2.0))
		{
			num11 = 2.0;
		}
		if (num11 < 0.1)
		{
			num11 = 0.1;
		}
		Matrix identity = Matrix.Identity;
		identity.Scale(num11, num11);
		double num12 = num3 + num7 / 2.0;
		double num13 = num5 + num8 / 2.0;
		identity.OffsetX = num / 2.0 - num12 * num11;
		identity.OffsetY = num2 / 2.0 - num13 * num11;
		matrixTransform.Matrix = identity;
	}

	private void Kd8syxxDq3a(object sender, MouseWheelEventArgs e)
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

	private void GomsymwX7qi(object sender, MouseButtonEventArgs e)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)ViewBorder).CaptureMouse())
		{
			if (!zhqsyrcd1Xd)
			{
				YbVsyQiyGUL = e.GetPosition((IInputElement)ViewBorder);
				MatrixTransform matrixTransform = ((UIElement)DrawingGrid).RenderTransform as MatrixTransform;
				Matrix matrix = matrixTransform.Matrix;
				double offsetX = matrix.OffsetX;
				matrix = matrixTransform.Matrix;
				FtNsy6sGNb9 = new Point(offsetX, matrix.OffsetY);
			}
			else
			{
				kwWsyX1nrks = e.GetPosition((IInputElement)OverlayCanvas);
				Canvas.SetLeft((UIElement)ZoomRect, kwWsyX1nrks.X);
				Canvas.SetTop((UIElement)ZoomRect, kwWsyX1nrks.Y);
				((FrameworkElement)ZoomRect).Width = 0.0;
				((FrameworkElement)ZoomRect).Height = 0.0;
				((UIElement)ZoomRect).Visibility = Visibility.Visible;
			}
		}
	}

	private void ii0syjatetZ(object sender, MouseEventArgs e)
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
			if (!zhqsyrcd1Xd)
			{
				Point position = e.GetPosition((IInputElement)ViewBorder);
				Vector val = YbVsyQiyGUL - position;
				MatrixTransform obj = ((UIElement)DrawingGrid).RenderTransform as MatrixTransform;
				Matrix matrix = obj.Matrix;
				matrix.OffsetX = FtNsy6sGNb9.X - val.X;
				matrix.OffsetY = FtNsy6sGNb9.Y - val.Y;
				obj.Matrix = matrix;
			}
			else
			{
				Point position2 = e.GetPosition((IInputElement)OverlayCanvas);
				double length = Math.Min(position2.X, kwWsyX1nrks.X);
				double length2 = Math.Min(position2.Y, kwWsyX1nrks.Y);
				double width = Math.Abs(position2.X - kwWsyX1nrks.X);
				double height = Math.Abs(position2.Y - kwWsyX1nrks.Y);
				Canvas.SetLeft((UIElement)ZoomRect, length);
				Canvas.SetTop((UIElement)ZoomRect, length2);
				((FrameworkElement)ZoomRect).Width = width;
				((FrameworkElement)ZoomRect).Height = height;
			}
		}
	}

	private void RVfsyN2HMOl(object sender, MouseButtonEventArgs e)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)ViewBorder).ReleaseMouseCapture();
		if (zhqsyrcd1Xd)
		{
			zhqsyrcd1Xd = false;
			Cursor = Cursors.Arrow;
			((UIElement)ZoomRect).Visibility = Visibility.Collapsed;
			if (((FrameworkElement)ZoomRect).Width > 10.0 && ((FrameworkElement)ZoomRect).Height > 10.0)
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

	private void uD8sycylAjV(object sender, RoutedEventArgs e)
	{
		zhqsyrcd1Xd = true;
		Cursor = Cursors.Cross;
	}

	private void MoksyT9mLtg(object sender, RoutedEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		MatrixTransform obj = ((UIElement)DrawingGrid).RenderTransform as MatrixTransform;
		Matrix matrix = obj.Matrix;
		matrix.ScaleAt(0.5, 0.5, ((FrameworkElement)ViewBorder).ActualWidth / 2.0, ((FrameworkElement)ViewBorder).ActualHeight / 2.0);
		obj.Matrix = matrix;
	}

	private void Pdqsy3rmWIb(object sender, RoutedEventArgs e)
	{
		mXnsy9mft60();
	}

	private void zFcsyZgSpot(object sender, ScrollChangedEventArgs e)
	{
		if (HeaderScrollViewer != null)
		{
			HeaderScrollViewer.ScrollToHorizontalOffset(e.HorizontalOffset);
		}
	}

	private void utQsyPwesMd(object sender, RoutedEventArgs e)
	{
		if (ColBeamList != null)
		{
			ColBeamList.Width = tqwsy0y6bjD;
			ColBeamList.MinWidth = 300.0;
		}
	}

	private void eCjsyRU6uOM(object sender, RoutedEventArgs e)
	{
		if (ColBeamList != null)
		{
			tqwsy0y6bjD = ColBeamList.Width;
			if (tqwsy0y6bjD.IsAuto || tqwsy0y6bjD.Value < 10.0)
			{
				tqwsy0y6bjD = new GridLength(600.0);
			}
			ColBeamList.MinWidth = 0.0;
			ColBeamList.Width = new GridLength(0.0);
		}
	}

	private void IRvsyJso1Db(object sender, RoutedEventArgs e)
	{
		if (sender is Button { ContextMenu: not null } button)
		{
			button.ContextMenu.PlacementTarget = button;
			button.ContextMenu.Placement = PlacementMode.Bottom;
			button.ContextMenu.IsOpen = true;
		}
	}

	private void LB9syDDOrhU(object sender, MouseWheelEventArgs e)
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

	private void O0ysybEpiOx(object sender, MouseButtonEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (DataContext is BeamDetailingViewModelV2 beamDetailingViewModelV2)
		{
			Point position = e.GetPosition((IInputElement)SectionCanvas);
			beamDetailingViewModelV2.lQaUln5nFsG(position.X, position.Y);
		}
	}

	private void a9QsyvoU1vx(object sender, RoutedEventArgs e)
	{
	}

	private void nfTsyBhC69a(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamDetailingViewModelV2 beamDetailingViewModelV2)
		{
			List<RebarSetModel> list = ((ListBox)RebarListBox).SelectedItems.Cast<RebarSetModel>().ToList();
			if (list.Count == 0)
			{
				MessageBox.Show(Strings.Common_Msg_PleaseSelectItemToDelete, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else
			{
				beamDetailingViewModelV2.IjSUlVumCN1(list);
			}
		}
	}

	private void XAOsyGQD6wn(object sender, SelectionChangedEventArgs e)
	{
		if (DataContext is BeamDetailingViewModelV2 beamDetailingViewModelV2)
		{
			beamDetailingViewModelV2.SelectedRebarSets = ((ListBox)RebarListBox).SelectedItems;
		}
	}

	private void VqrsyhX0VGw(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamDetailingViewModelV2 beamDetailingViewModelV2)
		{
			object obj = (sender as TreeViewItem)?.DataContext;
			if (!(obj is BeamGroupTreeItemV2 selectedBeamListItem))
			{
				if (obj is BeamSpanTreeItemV2 smutqCnk2VkAFtinCaYs_)
				{
					beamDetailingViewModelV2.TjAUMeqVrS0(smutqCnk2VkAFtinCaYs_);
				}
			}
			else
			{
				beamDetailingViewModelV2.SelectedBeamListItem = selectedBeamListItem;
			}
		}
		e.Handled = true;
	}

	private void Wcysyw72g7C(object sender, RoutedEventArgs e)
	{
		try
		{
			if (DataContext is BeamDetailingViewModelV2 beamDetailingViewModelV2)
			{
				beamDetailingViewModelV2.PendingAction = "CreateReinforcement";
				beamDetailingViewModelV2.ExEvent.Raise();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error);
		}
	}


	internal static bool mGi6RTw9x3hwFSjcghfx()
	{
		return qn5WwEw99oftZeIH7ujX == null;
	}
}
