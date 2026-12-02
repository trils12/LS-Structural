using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.Exceptions;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Beam.DamMong;

public partial class DamMongDetailingWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private Point T80sbwEFIGA;

	private Point qCXsbQ3iQrr;

	[CompilerGenerated]
	private bool wU4sb6d1NXe;

	private GridLength JZMsbr9cCDC = new GridLength(600.0);

	private bool qbhsb06yo0V;

	private static object NWh0hWwl3uHTSY0kHRnR;

	public bool ShouldCreateRebar
	{
		[CompilerGenerated]
		get
		{
			return wU4sb6d1NXe;
		}
		[CompilerGenerated]
		set
		{
			wU4sb6d1NXe = value;
		}
	}

	public DamMongDetailingWindow()
	{
		InitializeComponent();
		Loaded += eiDsbxCTeRd;
	}

	private void eiDsbxCTeRd(object sender, RoutedEventArgs e)
	{
		VqisbmMJE2Q();
		if (DataContext is BeamSettingViewModel beamSettingViewModel)
		{
			beamSettingViewModel.FitViewRequested = VqisbmMJE2Q;
		}
	}

	private void VqisbmMJE2Q()
	{
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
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
		if (DataContext is BeamSettingViewModel beamSettingViewModel)
		{
			if (beamSettingViewModel.CanvasLines != null && beamSettingViewModel.CanvasLines.Count > 0)
			{
				foreach (PreviewLineItem canvasLine in beamSettingViewModel.CanvasLines)
				{
					num3 = Math.Min(num3, Math.Min(canvasLine.X1, canvasLine.X2));
					num4 = Math.Max(num4, Math.Max(canvasLine.X1, canvasLine.X2));
					num5 = Math.Min(num5, Math.Min(canvasLine.Y1, canvasLine.Y2));
					num6 = Math.Max(num6, Math.Max(canvasLine.Y1, canvasLine.Y2));
				}
			}
			if (beamSettingViewModel.CanvasTexts != null && beamSettingViewModel.CanvasTexts.Count > 0)
			{
				foreach (PreviewTextItem canvasText in beamSettingViewModel.CanvasTexts)
				{
					num3 = Math.Min(num3, canvasText.X);
					num4 = Math.Max(num4, canvasText.X);
					num5 = Math.Min(num5, canvasText.Y);
					num6 = Math.Max(num6, canvasText.Y);
				}
			}
			if (beamSettingViewModel.CanvasShapes != null && beamSettingViewModel.CanvasShapes.Count > 0)
			{
				foreach (PreviewShapeItem canvasShape in beamSettingViewModel.CanvasShapes)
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

	private void RlIsbjfW47q(object sender, MouseWheelEventArgs e)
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

	private void vktsbNKhOIN(object sender, MouseButtonEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)ViewBorder).CaptureMouse())
		{
			T80sbwEFIGA = e.GetPosition((IInputElement)ViewBorder);
			MatrixTransform matrixTransform = ((UIElement)DrawingGrid).RenderTransform as MatrixTransform;
			Matrix matrix = matrixTransform.Matrix;
			double offsetX = matrix.OffsetX;
			matrix = matrixTransform.Matrix;
			qCXsbQ3iQrr = new Point(offsetX, matrix.OffsetY);
		}
	}

	private void C2UsbcwKFRH(object sender, MouseEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)ViewBorder).IsMouseCaptured)
		{
			Point position = e.GetPosition((IInputElement)ViewBorder);
			Vector val = T80sbwEFIGA - position;
			MatrixTransform obj = ((UIElement)DrawingGrid).RenderTransform as MatrixTransform;
			Matrix matrix = obj.Matrix;
			matrix.OffsetX = qCXsbQ3iQrr.X - val.X;
			matrix.OffsetY = qCXsbQ3iQrr.Y - val.Y;
			obj.Matrix = matrix;
		}
	}

	private void dQrsbTnXGNk(object sender, MouseButtonEventArgs e)
	{
		((UIElement)ViewBorder).ReleaseMouseCapture();
	}

	private void Cqksb34QCX1(object sender, RoutedEventArgs e)
	{
		if (sender is Button { ContextMenu: not null } button)
		{
			button.ContextMenu.PlacementTarget = button;
			button.ContextMenu.Placement = PlacementMode.Bottom;
			button.ContextMenu.IsOpen = true;
		}
	}

	private void SrYsbZVc332(object sender, MouseWheelEventArgs e)
	{
		double num = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
		double num2 = v5isbXW9YUr.ScaleX * num;
		double num3 = v5isbXW9YUr.ScaleY * num;
		if (!(num2 >= 1.0))
		{
			num2 = 1.0;
		}
		if (!(num2 <= 5.0))
		{
			num2 = 5.0;
		}
		if (!(num3 >= 1.0))
		{
			num3 = 1.0;
		}
		if (num3 > 5.0)
		{
			num3 = 5.0;
		}
		v5isbXW9YUr.ScaleX = num2;
		v5isbXW9YUr.ScaleY = num3;
		e.Handled = true;
	}

	private void S7HsbPU62rq(object sender, MouseButtonEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (DataContext is BeamSettingViewModel beamSettingViewModel)
		{
			Point position = e.GetPosition((IInputElement)SectionCanvas);
			beamSettingViewModel.vadHmWudvea(position.X, position.Y);
		}
	}

	private void sNjsbR6QLdR(object sender, RoutedEventArgs e)
	{
	}

	private void jyWsbJkL7kR(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamSettingViewModel beamSettingViewModel)
		{
			List<RebarSetModel> list = ((ListBox)RebarListBox).SelectedItems.Cast<RebarSetModel>().ToList();
			if (list.Count == 0)
			{
				MessageBox.Show(Strings.Common_Msg_PleaseSelectItemToDelete, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else
			{
				beamSettingViewModel.J4mHjy2TeSM(list);
			}
		}
	}

	private void FQNsbDM4L0V(object sender, SelectionChangedEventArgs e)
	{
		if (DataContext is BeamSettingViewModel beamSettingViewModel)
		{
			beamSettingViewModel.SelectedRebarSets = ((ListBox)RebarListBox).SelectedItems;
		}
	}

	private void P2msbbLS3xU(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamSettingViewModel beamSettingViewModel)
		{
			object obj = (sender as TreeViewItem)?.DataContext;
			if (!(obj is BeamGroupTreeItem selectedBeamListItem))
			{
				if (obj is BeamSpanTreeItem nBwI7vnBXrrX1Citw5O4_)
				{
					beamSettingViewModel.VtyHjHuj8h3(nBwI7vnBXrrX1Citw5O4_);
				}
			}
			else
			{
				beamSettingViewModel.SelectedBeamListItem = selectedBeamListItem;
			}
		}
		e.Handled = true;
	}

	private void u0Bsbvcucmg(object sender, ScrollChangedEventArgs e)
	{
		if (HeaderScrollViewer != null)
		{
			HeaderScrollViewer.ScrollToHorizontalOffset(e.HorizontalOffset);
		}
	}

	private void EejsbB4kiy7(object sender, RoutedEventArgs e)
	{
		if (ColBeamList != null)
		{
			ColBeamList.Width = JZMsbr9cCDC;
			ColBeamList.MinWidth = 300.0;
		}
	}

	private void XKSsbG2wLWa(object sender, RoutedEventArgs e)
	{
		if (ColBeamList != null)
		{
			JZMsbr9cCDC = ColBeamList.Width;
			if (JZMsbr9cCDC.IsAuto || JZMsbr9cCDC.Value < 10.0)
			{
				JZMsbr9cCDC = new GridLength(600.0);
			}
			ColBeamList.MinWidth = 0.0;
			ColBeamList.Width = new GridLength(0.0);
		}
	}

	private void XVxsbhmtSIu(object sender, RoutedEventArgs e)
	{
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "HtStructural_Beam_Command_Debug.txt");
		try
		{
			File.AppendAllText(path, $"{DateTime.Now}: OkButton_Click CALLED\n");
			if (!(DataContext is BeamSettingViewModel beamSettingViewModel))
			{
				ShouldCreateRebar = true;
			}
			else
			{
				try
				{
					File.AppendAllText(path, $"{DateTime.Now}: Attempting CreateReinforcement from Window...\n");
					beamSettingViewModel.CreateReinforcement();
					File.AppendAllText(path, $"{DateTime.Now}: CreateReinforcement from Window SUCCESS\n");
					ShouldCreateRebar = false;
				}
				catch (Autodesk.Revit.Exceptions.InvalidOperationException ex)
				{
					File.AppendAllText(path, $"{DateTime.Now}: API context invalid, using fallback: {ex.Message}\n");
					ShouldCreateRebar = true;
				}
				catch (Exception ex2)
				{
					File.AppendAllText(path, $"{DateTime.Now}: CreateReinforcement failed: {ex2.Message}\n{ex2.StackTrace}\n");
					MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message), Strings.Common_Dialog_Error);
					ShouldCreateRebar = false;
				}
			}
			Close();
			File.AppendAllText(path, $"{DateTime.Now}: Close() called, ShouldCreateRebar={ShouldCreateRebar}\n");
		}
		catch (Exception ex3)
		{
			File.AppendAllText(path, $"{DateTime.Now}: OkButton_Click EXCEPTION: {ex3.Message}\n{ex3.StackTrace}\n");
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message), Strings.Common_Dialog_Error);
		}
	}


	internal static bool NLI6WSwlZqyF0SpOWlW5()
	{
		return NWh0hWwl3uHTSY0kHRnR == null;
	}
}
