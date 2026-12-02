using System;
using System.CodeDom.Compiler;
using System.Collections;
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

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

public partial class ArrangeFoundationViewsWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private ExternalEvent bMOUd7O9DQ6;

	private ArrangeFoundationViewsHandler DYyUdOSq3HK;

	private Point xJ8UdqpcbRJ;

	private object AglUdg4m6Zi;

	private Point Vu5UdavwK1s;

	private bool sXKUdKQY1SX;

	private bool yIhUd4hFmNj;

	internal static object hyY1dfw6Owmc5h0Ay5rg;

	public ArrangeFoundationViewsWindow(UIApplication uiapplication_0, ExternalEvent externalEvent_1, ArrangeFoundationViewsHandler arrangeFoundationViewsHandler_1)
	{
		InitializeComponent();
		ArrangeFoundationViewsViewModel arrangeFoundationViewsViewModel2 = (ArrangeFoundationViewsViewModel)(DataContext = new ArrangeFoundationViewsViewModel(uiapplication_0));
		bMOUd7O9DQ6 = externalEvent_1;
		DYyUdOSq3HK = arrangeFoundationViewsHandler_1;
		DYyUdOSq3HK.ViewModel = arrangeFoundationViewsViewModel2;
		DYyUdOSq3HK.Window = this;
		arrangeFoundationViewsViewModel2.LayoutUpdated += qJoUd5GnjEc;
		arrangeFoundationViewsViewModel2.PropertyChanged += gxIUdPOH9gp;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			qJoUd5GnjEc();
			ZoomFit();
		};
	}

	private void gxIUdPOH9gp(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedVirtualSheet")
		{
			qJoUd5GnjEc();
		}
	}

	private void LkyUdRCXJNZ(object sender, RoutedEventArgs e)
	{
		DYyUdOSq3HK.Action = ArrangeFoundationViewsAction.PickRegion;
		bMOUd7O9DQ6.Raise();
	}

	private void LnhUdJvmXD0(object sender, RoutedEventArgs e)
	{
		if (DataContext is ArrangeFoundationViewsViewModel arrangeFoundationViewsViewModel2)
		{
			if (!arrangeFoundationViewsViewModel2.E1dUYmZbBHB().Any())
			{
				arrangeFoundationViewsViewModel2.PickStatus = "⚠\ufe0f Vui lòng chọn ít nhất 1 View Móng.";
			}
			else if (arrangeFoundationViewsViewModel2.jrAUYjcDayI().Any())
			{
				DYyUdOSq3HK.Action = ArrangeFoundationViewsAction.Execute;
				bMOUd7O9DQ6.Raise();
			}
			else
			{
				arrangeFoundationViewsViewModel2.PickStatus = "⚠\ufe0f Vui lòng chọn ít nhất 1 Sheet mục tiêu.";
			}
		}
	}

	private void LZPUdD2eRIN(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: not null, DataContext: var dataContext, IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		if (!(dataContext is FoundationSheetItem) || !((MultiSelector)SheetDataGrid).SelectedItems.Contains(dataContext))
		{
			return;
		}
		foreach (object selectedItem in ((MultiSelector)SheetDataGrid).SelectedItems)
		{
			if (selectedItem is FoundationSheetItem foundationSheetItem2)
			{
				foundationSheetItem2.IsSelected = valueOrDefault;
			}
		}
	}

	private void PpkUdbLYiQv(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		if (!(DataContext is ArrangeFoundationViewsViewModel arrangeFoundationViewsViewModel2))
		{
			return;
		}
		foreach (FoundationViewGroup foundationGroup in arrangeFoundationViewsViewModel2.FoundationGroups)
		{
			foundationGroup.IsSelected = valueOrDefault;
		}
	}

	private void mJ3UdvfytJo(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		foreach (object item in (IEnumerable)((ItemsControl)SheetDataGrid).Items)
		{
			if (item is FoundationSheetItem foundationSheetItem2)
			{
				foundationSheetItem2.IsSelected = valueOrDefault;
			}
		}
	}

	private void Cf9UdBhWKGC(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key != 18 || !(sender is DataGrid dataGrid) || dataGrid.SelectedItems.Count <= 0)
		{
			return;
		}
		bool isSelected = true;
		object obj = dataGrid.SelectedItems[0];
		if (obj is FoundationViewItem foundationViewItem)
		{
			isSelected = !foundationViewItem.IsSelected;
		}
		else if (obj is FoundationSheetItem foundationSheetItem2)
		{
			isSelected = !foundationSheetItem2.IsSelected;
		}
		foreach (object selectedItem in dataGrid.SelectedItems)
		{
			if (selectedItem is FoundationViewItem foundationViewItem2)
			{
				foundationViewItem2.IsSelected = isSelected;
			}
			else if (selectedItem is FoundationSheetItem foundationSheetItem3)
			{
				foundationSheetItem3.IsSelected = isSelected;
			}
		}
		e.Handled = true;
	}

	private void uImUdGsiSW5(object sender, MouseButtonEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		xJ8UdqpcbRJ = e.GetPosition(null);
		object originalSource = e.OriginalSource;
		AglUdg4m6Zi = Le3Ud083pMt((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
	}

	private void i5uUdhXCBuM(object sender, MouseEventArgs e)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (e.LeftButton != MouseButtonState.Pressed || AglUdg4m6Zi == null)
		{
			return;
		}
		Point position = e.GetPosition(null);
		if (!(Math.Abs(position.X - xJ8UdqpcbRJ.X) < SystemParameters.MinimumHorizontalDragDistance) || Math.Abs(position.Y - xJ8UdqpcbRJ.Y) >= SystemParameters.MinimumVerticalDragDistance)
		{
			if (AglUdg4m6Zi is FoundationViewGroup || AglUdg4m6Zi is FoundationViewAssignment)
			{
				DragDrop.DoDragDrop((DependencyObject)((sender is DependencyObject) ? sender : null), AglUdg4m6Zi, DragDropEffects.Move);
			}
			AglUdg4m6Zi = null;
		}
	}

	private void ar5Udw5saQ3(object sender, DragEventArgs e)
	{
		object obj = e.Data.GetData(typeof(FoundationViewGroup)) ?? e.Data.GetData(typeof(FoundationViewAssignment));
		object originalSource = e.OriginalSource;
		object obj2 = Le3Ud083pMt((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
		bool flag = (obj is FoundationViewGroup && obj2 is FoundationViewGroup) || (obj is FoundationViewAssignment && (obj2 is FoundationViewGroup || obj2 is FoundationViewAssignment));
		e.Effects = (flag ? DragDropEffects.Move : DragDropEffects.None);
		e.Handled = true;
	}

	private void w03UdQwxtKX(object sender, DragEventArgs e)
	{
		if (!(DataContext is ArrangeFoundationViewsViewModel arrangeFoundationViewsViewModel2))
		{
			return;
		}
		object originalSource = e.OriginalSource;
		object obj = Le3Ud083pMt((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
		if (!(e.Data.GetData(typeof(FoundationViewGroup)) is FoundationViewGroup fgc9E9UFmqusvghbS3EY_) || !(obj is FoundationViewGroup foundationViewGroup_2))
		{
			if (!(e.Data.GetData(typeof(FoundationViewAssignment)) is FoundationViewAssignment lo2mmtUFiduNyvFHXCxm_))
			{
				return;
			}
			FoundationViewGroup foundationViewGroup2 = obj as FoundationViewGroup;
			int int_ = -1;
			FoundationViewAssignment TGrPcvkFIcR = obj as FoundationViewAssignment;
			if (TGrPcvkFIcR != null)
			{
				foundationViewGroup2 = arrangeFoundationViewsViewModel2.FoundationGroups.FirstOrDefault((FoundationViewGroup g) => g.Views.Contains(TGrPcvkFIcR));
				if (foundationViewGroup2 != null)
				{
					int_ = foundationViewGroup2.Views.IndexOf(TGrPcvkFIcR);
				}
			}
			if (foundationViewGroup2 != null)
			{
				arrangeFoundationViewsViewModel2.l2EUYROcM3H(lo2mmtUFiduNyvFHXCxm_, foundationViewGroup2, int_);
				e.Handled = true;
			}
		}
		else
		{
			arrangeFoundationViewsViewModel2.x3rUYP9Zeu4(fgc9E9UFmqusvghbS3EY_, foundationViewGroup_2);
			e.Handled = true;
		}
	}

	private void WEtUd64OtBd(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 32)
		{
			FoundationViewAssignment foundationViewAssignment = ((TreeView)FoundationGroupTree).SelectedItem as FoundationViewAssignment;
			ArrangeFoundationViewsViewModel arrangeFoundationViewsViewModel2 = DataContext as ArrangeFoundationViewsViewModel;
			if (foundationViewAssignment != null && arrangeFoundationViewsViewModel2 != null)
			{
				arrangeFoundationViewsViewModel2.csLUYJ1JttI(foundationViewAssignment);
				e.Handled = true;
			}
		}
	}

	private void btwUdrxQQqi(object sender, RoutedEventArgs e)
	{
		if (DataContext is ArrangeFoundationViewsViewModel arrangeFoundationViewsViewModel2 && ((TreeView)FoundationGroupTree).SelectedItem is FoundationViewAssignment lo2mmtUFiduNyvFHXCxm_)
		{
			arrangeFoundationViewsViewModel2.csLUYJ1JttI(lo2mmtUFiduNyvFHXCxm_);
		}
	}

	private void gTMUdXbTxQO(object sender, RoutedEventArgs e)
	{
		(DataContext as ArrangeFoundationViewsViewModel)?.JJ3UYDVaq2W();
	}

	private static object Le3Ud083pMt(DependencyObject dependencyObject_0)
	{
		for (DependencyObject val = dependencyObject_0; val != null; val = VisualTreeHelper.GetParent(val))
		{
			if (val is FrameworkElement { DataContext: not null, DataContext: var dataContext } && (dataContext is FoundationViewGroup || dataContext is FoundationViewAssignment))
			{
				return dataContext;
			}
		}
		return null;
	}

	private void MqgUd23CMoJ(object sender, MouseWheelEventArgs e)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		ScaleTransform canvasScaleTransform = CanvasScaleTransform;
		TranslateTransform translateTransform = qnnUdEmPjgO;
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

	private void quIUdfvGvPv(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		sXKUdKQY1SX = true;
		Vu5UdavwK1s = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
	}

	private void vkYUdIEOyb9(object sender, MouseButtonEventArgs e)
	{
		sXKUdKQY1SX = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void fArUdynIqDv(object sender, MouseEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (sXKUdKQY1SX)
		{
			Point position = e.GetPosition((UIElement)sender);
			Vector val = position - Vu5UdavwK1s;
			qnnUdEmPjgO.X += val.X;
			qnnUdEmPjgO.Y += val.Y;
			Vu5UdavwK1s = position;
		}
	}

	private void ZoomFit()
	{
		if (DataContext is ArrangeFoundationViewsViewModel { SelectedVirtualSheet: not null, SelectedVirtualSheet: var selectedVirtualSheet } && ((FrameworkElement)PreviewCanvas).Parent is FrameworkElement { ActualWidth: var num, ActualHeight: var num2 })
		{
			if (!(num > 0.0) || num2 <= 0.0)
			{
				num = 700.0;
				num2 = 650.0;
			}
			double num3 = selectedVirtualSheet.Width * 300.0;
			double num4 = selectedVirtualSheet.Height * 300.0;
			double val = num / num3;
			double val2 = num2 / num4;
			double num5 = Math.Min(val, val2) * 0.9;
			if (!(num5 > 0.0))
			{
				num5 = 1.0;
			}
			CanvasScaleTransform.ScaleX = num5;
			CanvasScaleTransform.ScaleY = num5;
			qnnUdEmPjgO.X = (num - num3 * num5) / 2.0;
			qnnUdEmPjgO.Y = (num2 - num4 * num5) / 2.0;
		}
	}

	private void xmbUdSWgGdI(object sender, RoutedEventArgs e)
	{
		ZoomFit();
	}

	private void zxpUdWCBDNa(object sender, RoutedEventArgs e)
	{
		if (DataContext is ArrangeFoundationViewsViewModel arrangeFoundationViewsViewModel2 && arrangeFoundationViewsViewModel2.VirtualSheets.Count > 1 && arrangeFoundationViewsViewModel2.SelectedVirtualSheet != null)
		{
			int num = arrangeFoundationViewsViewModel2.VirtualSheets.IndexOf(arrangeFoundationViewsViewModel2.SelectedVirtualSheet);
			if (num > 0)
			{
				arrangeFoundationViewsViewModel2.SelectedVirtualSheet = arrangeFoundationViewsViewModel2.VirtualSheets[num - 1];
			}
		}
	}

	private void oDSUd8ZB2bi(object sender, RoutedEventArgs e)
	{
		if (DataContext is ArrangeFoundationViewsViewModel arrangeFoundationViewsViewModel2 && arrangeFoundationViewsViewModel2.VirtualSheets.Count > 1 && arrangeFoundationViewsViewModel2.SelectedVirtualSheet != null)
		{
			int num = arrangeFoundationViewsViewModel2.VirtualSheets.IndexOf(arrangeFoundationViewsViewModel2.SelectedVirtualSheet);
			if (num < arrangeFoundationViewsViewModel2.VirtualSheets.Count - 1)
			{
				arrangeFoundationViewsViewModel2.SelectedVirtualSheet = arrangeFoundationViewsViewModel2.VirtualSheets[num + 1];
			}
		}
	}

	private void qJoUd5GnjEc()
	{
		iuSUduIhsF0();
	}

	private void iuSUduIhsF0()
	{
		((Panel)PreviewCanvas).Children.Clear();
		if (!(DataContext is ArrangeFoundationViewsViewModel { SelectedVirtualSheet: not null, SelectedVirtualSheet: var selectedVirtualSheet } arrangeFoundationViewsViewModel2))
		{
			return;
		}
		double width = selectedVirtualSheet.Width * 300.0;
		double num = selectedVirtualSheet.Height * 300.0;
		Rectangle rectangle = new Rectangle();
		rectangle.Width = width;
		rectangle.Height = num;
		rectangle.Stroke = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 152, 0));
		rectangle.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 3.0 });
		rectangle.StrokeThickness = 1.5;
		rectangle.Fill = new SolidColorBrush(Color.FromArgb(10, byte.MaxValue, 152, 0));
		Rectangle element = rectangle;
		Canvas.SetLeft(element, 0.0);
		Canvas.SetTop(element, 0.0);
		((Panel)PreviewCanvas).Children.Add(element);
		TextBlock element2 = new TextBlock
		{
			Text = ((!arrangeFoundationViewsViewModel2.HasPickedRegion) ? "VUNG BO TRI GIA LAP A1 (841x594 mm) - VUI LONG PICK VUNG" : $"VUNG BO TRI: {(int)(selectedVirtualSheet.Width * 304.8)}x{(int)(selectedVirtualSheet.Height * 304.8)} mm"),
			Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 152, 0)),
			FontSize = 10.0,
			FontWeight = FontWeights.Bold,
			Margin = new Thickness(0.0)
		};
		Canvas.SetLeft(element2, 0.0);
		Canvas.SetTop(element2, num + 5.0);
		((Panel)PreviewCanvas).Children.Add(element2);
		foreach (FoundationViewportLayout viewport in selectedVirtualSheet.Viewports)
		{
			double length = viewport.X * 300.0 - viewport.Width * 300.0 / 2.0;
			double length2 = (selectedVirtualSheet.Height - viewport.Y - viewport.Height / 2.0) * 300.0;
			double width2 = viewport.Width * 300.0;
			double height = viewport.Height * 300.0;
			Border border = new Border
			{
				Width = width2,
				Height = height,
				CornerRadius = new CornerRadius(2.0),
				BorderThickness = new Thickness(1.0),
				Padding = new Thickness(4.0)
			};
			FoundationViewKind foundationViewKind = arrangeFoundationViewsViewModel2.mvxUY36WyHm(viewport.ViewId);
			bool flag = foundationViewKind == FoundationViewKind.Section;
			bool flag2 = foundationViewKind == FoundationViewKind.TopRebar;
			bool flag3 = foundationViewKind == FoundationViewKind.BottomRebar;
			if (!flag)
			{
				if (flag2)
				{
					border.Background = new SolidColorBrush(Color.FromArgb(40, 33, 150, 243));
					border.BorderBrush = new SolidColorBrush(Color.FromRgb(33, 150, 243));
				}
				else if (!flag3)
				{
					border.Background = new SolidColorBrush(Color.FromArgb(40, 158, 158, 158));
					border.BorderBrush = new SolidColorBrush(Color.FromRgb(158, 158, 158));
				}
				else
				{
					border.Background = new SolidColorBrush(Color.FromArgb(40, 76, 175, 80));
					border.BorderBrush = new SolidColorBrush(Color.FromRgb(76, 175, 80));
				}
			}
			else
			{
				border.Background = new SolidColorBrush(Color.FromArgb(40, byte.MaxValue, 112, 67));
				border.BorderBrush = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 87, 34));
			}
			TextBlock child = new TextBlock
			{
				Text = $"{viewport.Name}\n({(int)(viewport.Width * 304.8)}x{(int)(viewport.Height * 304.8)} mm)",
				Foreground = Brushes.White,
				FontSize = 7.5,
				TextWrapping = TextWrapping.Wrap,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				TextAlignment = TextAlignment.Center
			};
			border.Child = child;
			Canvas.SetLeft(border, length);
			Canvas.SetTop(border, length2);
			((Panel)PreviewCanvas).Children.Add(border);
		}
	}

	protected override void OnClosed(EventArgs e)
	{
		if (DataContext is ArrangeFoundationViewsViewModel arrangeFoundationViewsViewModel2)
		{
			arrangeFoundationViewsViewModel2.Xm7UYedgBYp();
		}
		base.OnClosed(e);
	}


	[CompilerGenerated]
	private void aYiUd10UCHp(object sender, RoutedEventArgs e)
	{
		qJoUd5GnjEc();
		ZoomFit();
	}

	internal static bool mAqYPZw6qEZG3wLJeF4u()
	{
		return hyY1dfw6Owmc5h0Ay5rg == null;
	}
}
