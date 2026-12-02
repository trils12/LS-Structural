using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.ViewSheet.ViewArranger;

public partial class ArrangeBeamViewsWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private ExternalEvent n6sLUgqCrtW;

	private ArrangeBeamViewsHandler CmTLUaZQm7c;

	private double c8pLUKEAy79;

	private double a8CLUEnohaP;

	private Point RrCLU4gnhB9;

	private bool qgILUoFxG9x;

	private bool crYLUAncbFx;

	internal static object giVOgFwXQjXo1pyAnVBK;

	public ArrangeBeamViewsWindow(UIApplication uiapplication_0, ExternalEvent externalEvent_1, ArrangeBeamViewsHandler ejxh8VLnn7xAnnB7k8i6_1)
	{
		InitializeComponent();
		ArrangeBeamViewsViewModel arrangeBeamViewsViewModel = (ArrangeBeamViewsViewModel)(DataContext = new ArrangeBeamViewsViewModel(uiapplication_0));
		n6sLUgqCrtW = externalEvent_1;
		CmTLUaZQm7c = ejxh8VLnn7xAnnB7k8i6_1;
		CmTLUaZQm7c.ViewModel = arrangeBeamViewsViewModel;
		CmTLUaZQm7c.Window = this;
		arrangeBeamViewsViewModel.LayoutUpdated += KeHLUuXOBc9;
		arrangeBeamViewsViewModel.PropertyChanged += d4jLUGTP39H;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			KeHLUuXOBc9();
			ZoomFit();
		};
	}

	public void SIYLUBTUDPT()
	{
		wCdLU1qmUCY();
		ZoomFit();
	}

	private void d4jLUGTP39H(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedVirtualSheet")
		{
			KeHLUuXOBc9();
		}
	}

	private void Jq5LUhygRko(object sender, RoutedEventArgs e)
	{
		CmTLUaZQm7c.Action = ArrangeBeamViewsAction.PickRegion;
		n6sLUgqCrtW.Raise();
	}

	private void AFILUw3bse5(object sender, RoutedEventArgs e)
	{
		if (DataContext is ArrangeBeamViewsViewModel arrangeBeamViewsViewModel)
		{
			arrangeBeamViewsViewModel.g4TLskkCMon();
			SIYLUBTUDPT();
		}
	}

	private void gQ1LUQWBAk5(object sender, RoutedEventArgs e)
	{
		if (!(DataContext is ArrangeBeamViewsViewModel arrangeBeamViewsViewModel))
		{
			return;
		}
		if (arrangeBeamViewsViewModel.iuMLHsCwtv1().Any())
		{
			if (arrangeBeamViewsViewModel.PC2LHHtx1Y4().Any() || (arrangeBeamViewsViewModel.IsOptionA && arrangeBeamViewsViewModel.SelectedTitleBlock != null))
			{
				CmTLUaZQm7c.Action = ArrangeBeamViewsAction.Execute;
				n6sLUgqCrtW.Raise();
			}
			else
			{
				TaskDialog.Show("Thông báo", "Vui lòng chọn ít nhất 1 Sheet ở Tab 2, hoặc chọn Khung tên (TitleBlock) khi dùng Option A (Tạo thêm Sheet mới).");
			}
		}
		else
		{
			TaskDialog.Show("Thông báo", "Vui lòng tích chọn ít nhất 1 View ở cột 'Bố trí sheet' (Tab 1) để dàn trang.");
		}
	}

	private void qEQLU6bPyo0(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: not null, DataContext: var dataContext, IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		if (!(dataContext is BeamSheetItem) || !((MultiSelector)SheetDataGrid).SelectedItems.Contains(dataContext))
		{
			return;
		}
		foreach (object selectedItem in ((MultiSelector)SheetDataGrid).SelectedItems)
		{
			if (selectedItem is BeamSheetItem beamSheetItem2)
			{
				beamSheetItem2.IsSelected = valueOrDefault;
			}
		}
	}

	private void ynuLUrwFkgI(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: BeamViewItem dataContext } checkBox) || !((MultiSelector)ViewDataGrid).SelectedItems.Contains(dataContext))
		{
			return;
		}
		bool valueOrDefault = checkBox.IsChecked == true;
		string text = checkBox.Tag as string;
		ArrangeBeamViewsViewModel arrangeBeamViewsViewModel = DataContext as ArrangeBeamViewsViewModel;
		if (text == "Arrange" && arrangeBeamViewsViewModel != null)
		{
			arrangeBeamViewsViewModel.e5BLsA7axio(((MultiSelector)ViewDataGrid).SelectedItems.OfType<BeamViewItem>(), valueOrDefault);
			return;
		}
		foreach (object selectedItem in ((MultiSelector)ViewDataGrid).SelectedItems)
		{
			if (selectedItem is BeamViewItem beamViewItem)
			{
				switch (text)
				{
				case "Arrange":
					beamViewItem.IsArrangeOnSheet = valueOrDefault;
					break;
				case "McnNamedBeamDetail":
					beamViewItem.IsMcnNamedBeamDetail = valueOrDefault;
					break;
				case "Mcd":
					beamViewItem.IsMcd = valueOrDefault;
					break;
				case "Mcn":
					beamViewItem.IsMcn = valueOrDefault;
					break;
				}
			}
		}
	}

	private void WDqLUXiEAiD(object sender, RoutedEventArgs e)
	{
		if (sender is CheckBox checkBox && DataContext is ArrangeBeamViewsViewModel arrangeBeamViewsViewModel)
		{
			bool valueOrDefault = checkBox.IsChecked == true;
			arrangeBeamViewsViewModel.e5BLsA7axio(((ItemsControl)ViewDataGrid).Items.OfType<BeamViewItem>(), valueOrDefault);
		}
	}

	private void voTLU0K8rM3(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		foreach (object item in (IEnumerable)((ItemsControl)SheetDataGrid).Items)
		{
			if (item is BeamSheetItem beamSheetItem2)
			{
				beamSheetItem2.IsSelected = valueOrDefault;
			}
		}
	}

	private void F35LU21IPhs(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key != 18)
		{
			return;
		}
		DataGrid dataGrid = sender as DataGrid;
		if (dataGrid != ViewDataGrid)
		{
			if (dataGrid == null || dataGrid.SelectedItems.Count <= 0)
			{
				return;
			}
			bool isSelected = true;
			if (dataGrid.SelectedItems[0] is BeamSheetItem beamSheetItem2)
			{
				isSelected = !beamSheetItem2.IsSelected;
			}
			foreach (object selectedItem in dataGrid.SelectedItems)
			{
				if (selectedItem is BeamSheetItem beamSheetItem3)
				{
					beamSheetItem3.IsSelected = isSelected;
				}
			}
			e.Handled = true;
		}
		else if (((MultiSelector)ViewDataGrid).SelectedItems.Count > 0 && DataContext is ArrangeBeamViewsViewModel arrangeBeamViewsViewModel)
		{
			List<BeamViewItem> list = ((MultiSelector)ViewDataGrid).SelectedItems.OfType<BeamViewItem>().ToList();
			if (list.Count > 0)
			{
				bool bool_ = !list[0].IsArrangeOnSheet;
				arrangeBeamViewsViewModel.e5BLsA7axio(list, bool_);
				e.Handled = true;
			}
		}
	}

	private void AQ7LUfwRcIU(object sender, MouseWheelEventArgs e)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		ScaleTransform canvasScaleTransform = CanvasScaleTransform;
		TranslateTransform translateTransform = au2LUkUmvZa;
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = canvasScaleTransform.ScaleX * num;
		if (num2 >= 0.05 && num2 <= 50.0)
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

	private void elyLUIZjcvE(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		qgILUoFxG9x = true;
		RrCLU4gnhB9 = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
	}

	private void DsRLUyeoMDd(object sender, MouseButtonEventArgs e)
	{
		qgILUoFxG9x = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void kQoLUSbiGxV(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (qgILUoFxG9x)
		{
			Point position = e.GetPosition((UIElement)sender);
			Vector val = position - RrCLU4gnhB9;
			au2LUkUmvZa.X += val.X;
			au2LUkUmvZa.Y += val.Y;
			RrCLU4gnhB9 = position;
		}
	}

	private void ZoomFit()
	{
		if (!(DataContext is ArrangeBeamViewsViewModel { SelectedVirtualSheet: not null, SelectedVirtualSheet: var selectedVirtualSheet }) || !(((FrameworkElement)PreviewCanvas).Parent is FrameworkElement { ActualWidth: var num, ActualHeight: var num2 }))
		{
			return;
		}
		if (!(num > 0.0) || num2 <= 0.0)
		{
			num = 700.0;
			num2 = 650.0;
		}
		double num3 = selectedVirtualSheet.Width * 300.0;
		double num4 = selectedVirtualSheet.Height * 300.0;
		if (num3 > 0.0 && !(num4 <= 0.0))
		{
			double val = num / num3;
			double val2 = num2 / num4;
			double num5 = Math.Min(val, val2) * 0.9;
			if (num5 <= 0.0)
			{
				num5 = 1.0;
			}
			CanvasScaleTransform.ScaleX = num5;
			CanvasScaleTransform.ScaleY = num5;
			au2LUkUmvZa.X = (num - num3 * num5) / 2.0;
			au2LUkUmvZa.Y = (num2 - num4 * num5) / 2.0;
		}
	}

	private void wOZLUWd7Hv5(object sender, RoutedEventArgs e)
	{
		ZoomFit();
	}

	private void OocLU8XYgSa(object sender, RoutedEventArgs e)
	{
		if (DataContext is ArrangeBeamViewsViewModel arrangeBeamViewsViewModel && arrangeBeamViewsViewModel.VirtualSheets.Count > 1 && arrangeBeamViewsViewModel.SelectedVirtualSheet != null)
		{
			int num = arrangeBeamViewsViewModel.VirtualSheets.IndexOf(arrangeBeamViewsViewModel.SelectedVirtualSheet);
			if (num > 0)
			{
				arrangeBeamViewsViewModel.SelectedVirtualSheet = arrangeBeamViewsViewModel.VirtualSheets[num - 1];
			}
		}
	}

	private void nOjLU5IKGWR(object sender, RoutedEventArgs e)
	{
		if (DataContext is ArrangeBeamViewsViewModel arrangeBeamViewsViewModel && arrangeBeamViewsViewModel.VirtualSheets.Count > 1 && arrangeBeamViewsViewModel.SelectedVirtualSheet != null)
		{
			int num = arrangeBeamViewsViewModel.VirtualSheets.IndexOf(arrangeBeamViewsViewModel.SelectedVirtualSheet);
			if (num < arrangeBeamViewsViewModel.VirtualSheets.Count - 1)
			{
				arrangeBeamViewsViewModel.SelectedVirtualSheet = arrangeBeamViewsViewModel.VirtualSheets[num + 1];
			}
		}
	}

	private void KeHLUuXOBc9()
	{
		ArrangeBeamViewsViewModel arrangeBeamViewsViewModel = DataContext as ArrangeBeamViewsViewModel;
		bool flag = false;
		if (arrangeBeamViewsViewModel?.SelectedVirtualSheet != null)
		{
			double width = arrangeBeamViewsViewModel.SelectedVirtualSheet.Width;
			double height = arrangeBeamViewsViewModel.SelectedVirtualSheet.Height;
			if (!(Math.Abs(width - c8pLUKEAy79) <= 0.0001) || Math.Abs(height - a8CLUEnohaP) > 0.0001)
			{
				c8pLUKEAy79 = width;
				a8CLUEnohaP = height;
				flag = true;
			}
		}
		wCdLU1qmUCY();
		if (flag)
		{
			ZoomFit();
		}
	}

	private void wCdLU1qmUCY()
	{
		((Panel)PreviewCanvas).Children.Clear();
		if (!(DataContext is ArrangeBeamViewsViewModel { SelectedVirtualSheet: not null, SelectedVirtualSheet: var selectedVirtualSheet } arrangeBeamViewsViewModel))
		{
			return;
		}
		double num = selectedVirtualSheet.Width * 300.0;
		double num2 = selectedVirtualSheet.Height * 300.0;
		Rectangle rectangle = new Rectangle();
		rectangle.Width = num;
		rectangle.Height = num2;
		rectangle.Stroke = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 152, 0));
		rectangle.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 3.0 });
		rectangle.StrokeThickness = 1.5;
		rectangle.Fill = new SolidColorBrush(Color.FromArgb(14, byte.MaxValue, 152, 0));
		Rectangle element = rectangle;
		Canvas.SetLeft(element, 0.0);
		Canvas.SetTop(element, 0.0);
		((Panel)PreviewCanvas).Children.Add(element);
		int value = (int)Math.Round(selectedVirtualSheet.Width * 304.8);
		int value2 = (int)Math.Round(selectedVirtualSheet.Height * 304.8);
		string text;
		if (arrangeBeamViewsViewModel.HasPickedRegion)
		{
			text = $"VÙNG BỐ TRÍ ĐÃ PICK: {value}x{value2} mm";
		}
		else
		{
			text = (arrangeBeamViewsViewModel.HasLayoutRegion ? $"VÙNG BỐ TRÍ KHUNG TÊN: {value}x{value2} mm" : "VÙNG BỐ TRÍ GIẢ LẬP A1 (841x594 mm) - VUI LÒNG PICK VÙNG HOẶC CHỌN KHUNG TÊN");
		}
		TextBlock element2 = new TextBlock
		{
			Text = text,
			Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 152, 0)),
			FontSize = 10.0,
			FontWeight = FontWeights.Bold,
			Margin = new Thickness(0.0)
		};
		Canvas.SetLeft(element2, 0.0);
		Canvas.SetTop(element2, num2 + 5.0);
		((Panel)PreviewCanvas).Children.Add(element2);
		if (selectedVirtualSheet.Viewports.Count == 0)
		{
			Border border = new Border
			{
				Width = Math.Max(180.0, num * 0.8),
				Padding = new Thickness(12.0, 8.0, 12.0, 8.0),
				CornerRadius = new CornerRadius(4.0),
				Background = new SolidColorBrush(Color.FromArgb(180, 28, 30, 38)),
				BorderBrush = new SolidColorBrush(Color.FromRgb(100, 110, 133)),
				BorderThickness = new Thickness(1.0),
				Child = new TextBlock
				{
					Text = $"Đã nhận vùng bố trí ({value}x{value2} mm)\nHãy tích chọn cột 'Bố trí sheet' ở Tab 1 để xem trước các View dầm",
					Foreground = new SolidColorBrush(Color.FromRgb(220, 224, 232)),
					FontSize = 10.0,
					TextWrapping = TextWrapping.Wrap,
					TextAlignment = TextAlignment.Center
				}
			};
			Canvas.SetLeft(border, Math.Max(10.0, (num - border.Width) / 2.0));
			Canvas.SetTop(border, Math.Max(10.0, num2 / 2.0 - 28.0));
			((Panel)PreviewCanvas).Children.Add(border);
			return;
		}
		foreach (VirtualViewportPlacement viewport in selectedVirtualSheet.Viewports)
		{
			double length = viewport.X * 300.0;
			double length2 = (0.0 - viewport.Y) * 300.0;
			double width = viewport.Width * 300.0;
			double height = viewport.Height * 300.0;
			Border border2 = new Border
			{
				Width = width,
				Height = height,
				CornerRadius = new CornerRadius(2.0),
				BorderThickness = new Thickness(1.0),
				Padding = new Thickness(4.0)
			};
			if (!viewport.IsMcn)
			{
				border2.Background = new SolidColorBrush(Color.FromArgb(40, 33, 150, 243));
				border2.BorderBrush = new SolidColorBrush(Color.FromRgb(33, 150, 243));
			}
			else
			{
				border2.Background = new SolidColorBrush(Color.FromArgb(40, byte.MaxValue, 112, 67));
				border2.BorderBrush = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 87, 34));
			}
			TextBlock child = new TextBlock
			{
				Text = viewport.Name,
				Foreground = Brushes.White,
				FontSize = 7.5,
				TextWrapping = TextWrapping.Wrap,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				TextAlignment = TextAlignment.Center
			};
			border2.Child = child;
			Canvas.SetLeft(border2, length);
			Canvas.SetTop(border2, length2);
			((Panel)PreviewCanvas).Children.Add(border2);
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		List<VirtualViewportPlacement> viewports = selectedVirtualSheet.Viewports;
		for (int i = 0; i < viewports.Count; i++)
		{
			VirtualViewportPlacement virtualViewportPlacement2 = viewports[i];
			for (int j = 0; j < viewports.Count; j++)
			{
				if (i == j)
				{
					continue;
				}
				VirtualViewportPlacement virtualViewportPlacement3 = viewports[j];
				if (!flag && !virtualViewportPlacement2.IsMcn && !virtualViewportPlacement3.IsMcn && Math.Abs(virtualViewportPlacement2.Y - virtualViewportPlacement3.Y) < 0.01 && virtualViewportPlacement3.X > virtualViewportPlacement2.X)
				{
					bool flag6 = false;
					foreach (VirtualViewportPlacement item in viewports)
					{
						if (!item.IsMcn && item.X > virtualViewportPlacement2.X && item.X < virtualViewportPlacement3.X && !(Math.Abs(item.Y - virtualViewportPlacement2.Y) >= 0.01))
						{
							flag6 = true;
							break;
						}
					}
					if (!flag6)
					{
						double double_ = (virtualViewportPlacement2.X + virtualViewportPlacement2.Width) * 300.0;
						double double_2 = virtualViewportPlacement3.X * 300.0;
						double double_3 = (0.0 - virtualViewportPlacement2.Y) * 300.0;
						PCsLU7dAxtJ(double_, double_2, double_3, $"{arrangeBeamViewsViewModel.McdHorizontalSpacing}mm");
						flag = true;
					}
				}
				if (!flag2 && !virtualViewportPlacement2.IsMcn && virtualViewportPlacement3.IsMcn && virtualViewportPlacement3.X > virtualViewportPlacement2.X)
				{
					bool flag7 = false;
					foreach (VirtualViewportPlacement item2 in viewports)
					{
						if (item2.X > virtualViewportPlacement2.X && !(item2.X >= virtualViewportPlacement3.X))
						{
							flag7 = true;
							break;
						}
					}
					if (!flag7)
					{
						double double_4 = (virtualViewportPlacement2.X + virtualViewportPlacement2.Width) * 300.0;
						double double_5 = virtualViewportPlacement3.X * 300.0;
						double double_6 = (0.0 - virtualViewportPlacement2.Y) * 300.0;
						PCsLU7dAxtJ(double_4, double_5, double_6, $"{arrangeBeamViewsViewModel.McnToMcdHorizontalSpacing}mm");
						flag2 = true;
					}
				}
				if (!flag3 && (virtualViewportPlacement2.IsMcn || virtualViewportPlacement3.IsMcn) && !(Math.Abs(virtualViewportPlacement2.X - virtualViewportPlacement3.X) >= 0.01) && virtualViewportPlacement3.Y < virtualViewportPlacement2.Y)
				{
					bool flag8 = false;
					foreach (VirtualViewportPlacement item3 in viewports)
					{
						if (Math.Abs(item3.X - virtualViewportPlacement2.X) < 0.01 && item3.Y < virtualViewportPlacement2.Y && !(item3.Y <= virtualViewportPlacement3.Y))
						{
							flag8 = true;
							break;
						}
					}
					if (!flag8)
					{
						double double_7 = (virtualViewportPlacement2.X + Math.Min(virtualViewportPlacement2.Width, virtualViewportPlacement3.Width) / 2.0) * 300.0;
						double double_8 = (0.0 - virtualViewportPlacement2.Y + virtualViewportPlacement2.Height) * 300.0;
						double double_9 = (0.0 - virtualViewportPlacement3.Y) * 300.0;
						iDiLUON3WKa(double_7, double_8, double_9, $"{arrangeBeamViewsViewModel.McnToMcdVerticalSpacing}mm");
						flag3 = true;
					}
				}
				if (!flag5 && virtualViewportPlacement2.IsMcn && virtualViewportPlacement3.IsMcn && !(virtualViewportPlacement3.X <= virtualViewportPlacement2.X) && Math.Abs(virtualViewportPlacement2.Y - virtualViewportPlacement3.Y) < 0.01)
				{
					bool flag9 = false;
					foreach (VirtualViewportPlacement item4 in viewports)
					{
						if (item4.IsMcn && item4.X > virtualViewportPlacement2.X && item4.X < virtualViewportPlacement3.X && !(Math.Abs(item4.Y - virtualViewportPlacement2.Y) >= 0.01))
						{
							flag9 = true;
							break;
						}
					}
					if (!flag9)
					{
						double double_10 = (virtualViewportPlacement2.X + virtualViewportPlacement2.Width) * 300.0;
						double double_11 = virtualViewportPlacement3.X * 300.0;
						double double_12 = (0.0 - virtualViewportPlacement2.Y) * 300.0;
						PCsLU7dAxtJ(double_10, double_11, double_12, $"{arrangeBeamViewsViewModel.McnHorizontalSpacing}mm");
						flag5 = true;
					}
				}
				if (flag4 || !(virtualViewportPlacement3.Y < virtualViewportPlacement2.Y - virtualViewportPlacement2.Height) || virtualViewportPlacement3.X >= virtualViewportPlacement2.X + virtualViewportPlacement2.Width || !(virtualViewportPlacement3.X + virtualViewportPlacement3.Width > virtualViewportPlacement2.X) || virtualViewportPlacement2.IsMcn || virtualViewportPlacement3.IsMcn)
				{
					continue;
				}
				bool flag10 = false;
				foreach (VirtualViewportPlacement item5 in viewports)
				{
					if (item5.Y < virtualViewportPlacement2.Y && item5.Y > virtualViewportPlacement3.Y && item5.X < virtualViewportPlacement2.X + virtualViewportPlacement2.Width && !(item5.X + item5.Width <= virtualViewportPlacement2.X))
					{
						flag10 = true;
						break;
					}
				}
				if (!flag10)
				{
					double double_13 = Math.Max(virtualViewportPlacement2.X, virtualViewportPlacement3.X) * 300.0 + 20.0;
					double double_14 = (0.0 - virtualViewportPlacement2.Y + virtualViewportPlacement2.Height) * 300.0;
					double double_15 = (0.0 - virtualViewportPlacement3.Y) * 300.0;
					iDiLUON3WKa(double_13, double_14, double_15, $"{arrangeBeamViewsViewModel.McdVerticalSpacing}mm");
					flag4 = true;
				}
			}
		}
	}

	private void PCsLU7dAxtJ(double double_2, double double_3, double double_4, string string_0)
	{
		if (Math.Abs(double_2 - double_3) >= 2.0)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(217, 136, 128));
			Line line = new Line();
			line.X1 = double_2;
			line.Y1 = double_4;
			line.X2 = double_3;
			line.Y2 = double_4;
			line.Stroke = solidColorBrush;
			line.StrokeThickness = 1.0;
			line.StrokeDashArray = new DoubleCollection(new double[2] { 2.0, 2.0 });
			Line element = line;
			((Panel)PreviewCanvas).Children.Add(element);
			Line element2 = new Line
			{
				X1 = double_2,
				Y1 = double_4 - 2.0,
				X2 = double_2,
				Y2 = double_4 + 2.0,
				Stroke = solidColorBrush,
				StrokeThickness = 1.0
			};
			Line element3 = new Line
			{
				X1 = double_3,
				Y1 = double_4 - 2.0,
				X2 = double_3,
				Y2 = double_4 + 2.0,
				Stroke = solidColorBrush,
				StrokeThickness = 1.0
			};
			((Panel)PreviewCanvas).Children.Add(element2);
			((Panel)PreviewCanvas).Children.Add(element3);
			TextBlock element4 = new TextBlock
			{
				Text = string_0,
				Foreground = solidColorBrush,
				FontSize = 7.5,
				FontWeight = FontWeights.Normal,
				Background = new SolidColorBrush(Color.FromArgb(200, 30, 30, 30)),
				Padding = new Thickness(2.0, 0.0, 2.0, 0.0),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			Canvas.SetLeft(element4, (double_2 + double_3) / 2.0 - 10.0);
			Canvas.SetTop(element4, double_4 - 5.0);
			((Panel)PreviewCanvas).Children.Add(element4);
		}
	}

	private void iDiLUON3WKa(double double_2, double double_3, double double_4, string string_0)
	{
		if (Math.Abs(double_3 - double_4) >= 2.0)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(217, 136, 128));
			Line line = new Line();
			line.X1 = double_2;
			line.Y1 = double_3;
			line.X2 = double_2;
			line.Y2 = double_4;
			line.Stroke = solidColorBrush;
			line.StrokeThickness = 1.0;
			line.StrokeDashArray = new DoubleCollection(new double[2] { 2.0, 2.0 });
			Line element = line;
			((Panel)PreviewCanvas).Children.Add(element);
			Line element2 = new Line
			{
				X1 = double_2 - 2.0,
				Y1 = double_3,
				X2 = double_2 + 2.0,
				Y2 = double_3,
				Stroke = solidColorBrush,
				StrokeThickness = 1.0
			};
			Line element3 = new Line
			{
				X1 = double_2 - 2.0,
				Y1 = double_4,
				X2 = double_2 + 2.0,
				Y2 = double_4,
				Stroke = solidColorBrush,
				StrokeThickness = 1.0
			};
			((Panel)PreviewCanvas).Children.Add(element2);
			((Panel)PreviewCanvas).Children.Add(element3);
			TextBlock element4 = new TextBlock
			{
				Text = string_0,
				Foreground = solidColorBrush,
				FontSize = 7.5,
				FontWeight = FontWeights.Normal,
				Background = new SolidColorBrush(Color.FromArgb(200, 30, 30, 30)),
				Padding = new Thickness(0.0, 1.0, 0.0, 1.0),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			Canvas.SetLeft(element4, double_2 - 10.0);
			Canvas.SetTop(element4, (double_3 + double_4) / 2.0 - 5.0);
			((Panel)PreviewCanvas).Children.Add(element4);
		}
	}

	protected override void OnClosed(EventArgs e)
	{
		if (DataContext is ArrangeBeamViewsViewModel arrangeBeamViewsViewModel)
		{
			arrangeBeamViewsViewModel.HIoLstxYCCv();
		}
		base.OnClosed(e);
	}


	[CompilerGenerated]
	private void MJdLUqsgYsq(object sender, RoutedEventArgs e)
	{
		KeHLUuXOBc9();
		ZoomFit();
	}

	internal static bool RTlNxDwX6j7ZAKxinKsS()
	{
		return giVOgFwXQjXo1pyAnVBK == null;
	}
}
