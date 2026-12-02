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

namespace HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

public partial class ArrangeColumnViewsWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private ExternalEvent H9WLVEqPwbj;

	private ArrangeColumnViewsHandler NXlLV4NbyFJ;

	private double nKLLVoFDfFU;

	private double qLBLVkC78Fc;

	private Point gjVLVAy6Li1;

	private object vLCLVFtLAYW;

	private Point NfPLVYliB5b;

	private bool wBiLVdo84gQ;

	private bool FleLVtbupU3;

	private static object BihJlJwr8TMWgPaoLYq0;

	public ArrangeColumnViewsWindow(UIApplication uiapplication_0, ExternalEvent externalEvent_1, ArrangeColumnViewsHandler arrangeColumnViewsHandler_1)
	{
		InitializeComponent();
		ArrangeColumnViewsViewModel l04I3GUtgmjETgCMiSM6 = (ArrangeColumnViewsViewModel)(DataContext = new ArrangeColumnViewsViewModel(uiapplication_0));
		H9WLVEqPwbj = externalEvent_1;
		NXlLV4NbyFJ = arrangeColumnViewsHandler_1;
		NXlLV4NbyFJ.ViewModel = l04I3GUtgmjETgCMiSM6;
		NXlLV4NbyFJ.Window = this;
		l04I3GUtgmjETgCMiSM6.LayoutUpdated += plTLVOGsufy;
		l04I3GUtgmjETgCMiSM6.PropertyChanged += QZBLVJPsLQZ;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			plTLVOGsufy();
			ZoomFit();
		};
	}

	public void BMZLVROKUER()
	{
		mxULVq89ZWu();
		ZoomFit();
	}

	private void QZBLVJPsLQZ(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedVirtualSheet")
		{
			plTLVOGsufy();
		}
	}

	private void w5fLVDPJSxs(object sender, RoutedEventArgs e)
	{
		NXlLV4NbyFJ.Action = ArrangeColumnViewsAction.PickRegion;
		H9WLVEqPwbj.Raise();
	}

	private void DyjLVbfeHvP(object sender, RoutedEventArgs e)
	{
		if (DataContext is ArrangeColumnViewsViewModel l04I3GUtgmjETgCMiSM6)
		{
			l04I3GUtgmjETgCMiSM6.QTNUtE0EqF9();
			BMZLVROKUER();
		}
	}

	private void mjNLVv9ZUfi(object sender, RoutedEventArgs e)
	{
		if (DataContext is ArrangeColumnViewsViewModel l04I3GUtgmjETgCMiSM6)
		{
			if (!l04I3GUtgmjETgCMiSM6.T3MUzn3KC3K().Any())
			{
				l04I3GUtgmjETgCMiSM6.PickStatus = "Vui lòng chọn ít nhất 1 Mặt cắt dọc Cột (MCD).";
				return;
			}
			if (!l04I3GUtgmjETgCMiSM6.w4YUzseXgUy().Any() && (!l04I3GUtgmjETgCMiSM6.IsOptionA || l04I3GUtgmjETgCMiSM6.SelectedTitleBlock == null))
			{
				l04I3GUtgmjETgCMiSM6.PickStatus = "Vui lòng chọn ít nhất 1 Sheet ở Tab 2, hoặc chọn Khung tên (TitleBlock) khi dùng Option A.";
				return;
			}
			NXlLV4NbyFJ.Action = ArrangeColumnViewsAction.Execute;
			H9WLVEqPwbj.Raise();
		}
	}

	private void KrILVBBSGQE(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: not null, DataContext: var dataContext, IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		if (!(dataContext is ColumnSheetItem) || !((MultiSelector)SheetDataGrid).SelectedItems.Contains(dataContext))
		{
			return;
		}
		foreach (object selectedItem in ((MultiSelector)SheetDataGrid).SelectedItems)
		{
			if (selectedItem is ColumnSheetItem columnSheetItem)
			{
				columnSheetItem.IsSelected = valueOrDefault;
			}
		}
	}

	private void ItmLVGp9lpR(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		if (!(DataContext is ArrangeColumnViewsViewModel l04I3GUtgmjETgCMiSM6))
		{
			return;
		}
		foreach (ColumnViewGroup columnGroup in l04I3GUtgmjETgCMiSM6.ColumnGroups)
		{
			columnGroup.IsSelected = valueOrDefault;
		}
	}

	private void MxjLVhLOd6f(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		foreach (object item in (IEnumerable)((ItemsControl)SheetDataGrid).Items)
		{
			if (item is ColumnSheetItem columnSheetItem)
			{
				columnSheetItem.IsSelected = valueOrDefault;
			}
		}
	}

	private void FjaLVwZtm5C(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key != 18 || !(sender is DataGrid dataGrid) || dataGrid.SelectedItems.Count <= 0)
		{
			return;
		}
		bool isSelected = true;
		object obj = dataGrid.SelectedItems[0];
		if (obj is ColumnViewItem kqOs6UpS9hA30Mx8u6l)
		{
			isSelected = !kqOs6UpS9hA30Mx8u6l.IsSelected;
		}
		else if (obj is ColumnSheetItem columnSheetItem)
		{
			isSelected = !columnSheetItem.IsSelected;
		}
		foreach (object selectedItem in dataGrid.SelectedItems)
		{
			if (selectedItem is ColumnViewItem kqOs6UpS9hA30Mx8u6l2)
			{
				kqOs6UpS9hA30Mx8u6l2.IsSelected = isSelected;
			}
			else if (selectedItem is ColumnSheetItem columnSheetItem2)
			{
				columnSheetItem2.IsSelected = isSelected;
			}
		}
		e.Handled = true;
	}

	private void Fp7LVQUG5nZ(object sender, MouseButtonEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		gjVLVAy6Li1 = e.GetPosition(null);
		object originalSource = e.OriginalSource;
		vLCLVFtLAYW = P2jLVyaO1RY((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
	}

	private void bnpLV67MbIl(object sender, MouseEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (e.LeftButton != MouseButtonState.Pressed || vLCLVFtLAYW == null)
		{
			return;
		}
		Point position = e.GetPosition(null);
		if (Math.Abs(position.X - gjVLVAy6Li1.X) >= SystemParameters.MinimumHorizontalDragDistance || !(Math.Abs(position.Y - gjVLVAy6Li1.Y) < SystemParameters.MinimumVerticalDragDistance))
		{
			if (vLCLVFtLAYW is ColumnViewGroup || vLCLVFtLAYW is ColumnMcnViewItem)
			{
				DragDrop.DoDragDrop((DependencyObject)((sender is DependencyObject) ? sender : null), vLCLVFtLAYW, DragDropEffects.Move);
			}
			vLCLVFtLAYW = null;
		}
	}

	private void E8oLVryChQ1(object sender, DragEventArgs e)
	{
		object obj = e.Data.GetData(typeof(ColumnViewGroup)) ?? e.Data.GetData(typeof(ColumnMcnViewItem));
		object originalSource = e.OriginalSource;
		object obj2 = P2jLVyaO1RY((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
		bool flag = (obj is ColumnViewGroup && obj2 is ColumnViewGroup) || (obj is ColumnMcnViewItem && (obj2 is ColumnViewGroup || obj2 is ColumnMcnViewItem));
		e.Effects = (flag ? DragDropEffects.Move : DragDropEffects.None);
		e.Handled = true;
	}

	private void SvCLVXlsNpo(object sender, DragEventArgs e)
	{
		if (!(DataContext is ArrangeColumnViewsViewModel l04I3GUtgmjETgCMiSM6))
		{
			return;
		}
		object originalSource = e.OriginalSource;
		object obj = P2jLVyaO1RY((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
		if (e.Data.GetData(typeof(ColumnViewGroup)) is ColumnViewGroup g8lKtUUpE2BvnxOAPNdY_ && obj is ColumnViewGroup columnViewGroup_2)
		{
			l04I3GUtgmjETgCMiSM6.x11UzeYyYmu(g8lKtUUpE2BvnxOAPNdY_, columnViewGroup_2);
			e.Handled = true;
		}
		else
		{
			if (!(e.Data.GetData(typeof(ColumnMcnViewItem)) is ColumnMcnViewItem do2qmEUp7ruN8PokBVQ7_))
			{
				return;
			}
			ColumnViewGroup columnViewGroup = obj as ColumnViewGroup;
			int int_ = -1;
			ColumnMcnViewItem Y4YPT6CtRfj = obj as ColumnMcnViewItem;
			if (Y4YPT6CtRfj != null)
			{
				columnViewGroup = l04I3GUtgmjETgCMiSM6.ColumnGroups.FirstOrDefault((ColumnViewGroup g) => g.McnViews.Contains(Y4YPT6CtRfj));
				if (columnViewGroup != null)
				{
					int_ = columnViewGroup.McnViews.IndexOf(Y4YPT6CtRfj);
				}
			}
			if (columnViewGroup != null)
			{
				l04I3GUtgmjETgCMiSM6.Cl9UzlDQdrU(do2qmEUp7ruN8PokBVQ7_, columnViewGroup, int_);
				e.Handled = true;
			}
		}
	}

	private void sJlLV06Nfjn(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 32)
		{
			ColumnMcnViewItem columnMcnViewItem = ((TreeView)ColumnGroupTree).SelectedItem as ColumnMcnViewItem;
			ArrangeColumnViewsViewModel l04I3GUtgmjETgCMiSM6 = DataContext as ArrangeColumnViewsViewModel;
			if (columnMcnViewItem != null && l04I3GUtgmjETgCMiSM6 != null)
			{
				l04I3GUtgmjETgCMiSM6.D0kUzMFD3s4(columnMcnViewItem);
				e.Handled = true;
			}
		}
	}

	private void mCjLV2h9UE7(object sender, RoutedEventArgs e)
	{
		if (DataContext is ArrangeColumnViewsViewModel l04I3GUtgmjETgCMiSM6 && ((TreeView)ColumnGroupTree).SelectedItem is ColumnMcnViewItem do2qmEUp7ruN8PokBVQ7_)
		{
			l04I3GUtgmjETgCMiSM6.D0kUzMFD3s4(do2qmEUp7ruN8PokBVQ7_);
		}
	}

	private void M8PLVfR4yB2(object sender, RoutedEventArgs e)
	{
		(DataContext as ArrangeColumnViewsViewModel)?.jwrUzCr0KCB();
	}

	private void bNTLVImON9B(object sender, RoutedEventArgs e)
	{
		NXlLV4NbyFJ.Action = ArrangeColumnViewsAction.RefreshPatterns;
		H9WLVEqPwbj.Raise();
	}

	private static object P2jLVyaO1RY(DependencyObject dependencyObject_0)
	{
		DependencyObject val = dependencyObject_0;
		while (val != null)
		{
			if (!(val is FrameworkElement { DataContext: not null, DataContext: var dataContext }) || (!(dataContext is ColumnViewGroup) && !(dataContext is ColumnMcnViewItem)))
			{
				val = VisualTreeHelper.GetParent(val);
				continue;
			}
			return dataContext;
		}
		return null;
	}

	private void oY6LVS0QrNP(object sender, MouseWheelEventArgs e)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		ScaleTransform canvasScaleTransform = CanvasScaleTransform;
		TranslateTransform rY7LVpAwAl = RY7LVpAwAl2;
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = canvasScaleTransform.ScaleX * num;
		if (num2 >= 0.05 && num2 <= 50.0)
		{
			Point position = e.GetPosition((UIElement)sender);
			double num3 = (position.X - rY7LVpAwAl.X) / canvasScaleTransform.ScaleX;
			double num4 = (position.Y - rY7LVpAwAl.Y) / canvasScaleTransform.ScaleY;
			canvasScaleTransform.ScaleX = num2;
			canvasScaleTransform.ScaleY = num2;
			rY7LVpAwAl.X = position.X - num3 * num2;
			rY7LVpAwAl.Y = position.Y - num4 * num2;
		}
	}

	private void dfdLVWZf3LL(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		wBiLVdo84gQ = true;
		NfPLVYliB5b = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
	}

	private void zW5LV8RlNg3(object sender, MouseButtonEventArgs e)
	{
		wBiLVdo84gQ = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void QU9LV5d0Lxt(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (wBiLVdo84gQ)
		{
			Point position = e.GetPosition((UIElement)sender);
			Vector val = position - NfPLVYliB5b;
			RY7LVpAwAl2.X += val.X;
			RY7LVpAwAl2.Y += val.Y;
			NfPLVYliB5b = position;
		}
	}

	private void ZoomFit()
	{
		if (!(DataContext is ArrangeColumnViewsViewModel { SelectedVirtualSheet: not null, SelectedVirtualSheet: var selectedVirtualSheet }) || !(((FrameworkElement)PreviewCanvas).Parent is FrameworkElement { ActualWidth: var num, ActualHeight: var num2 }))
		{
			return;
		}
		if (!(num > 0.0) || !(num2 > 0.0))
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
			RY7LVpAwAl2.X = (num - num3 * num5) / 2.0;
			RY7LVpAwAl2.Y = (num2 - num4 * num5) / 2.0;
		}
	}

	private void JEoLVuki5UR(object sender, RoutedEventArgs e)
	{
		ZoomFit();
	}

	private void iy0LV18ETZq(object sender, RoutedEventArgs e)
	{
		if (DataContext is ArrangeColumnViewsViewModel l04I3GUtgmjETgCMiSM6 && l04I3GUtgmjETgCMiSM6.VirtualSheets.Count > 1 && l04I3GUtgmjETgCMiSM6.SelectedVirtualSheet != null)
		{
			int num = l04I3GUtgmjETgCMiSM6.VirtualSheets.IndexOf(l04I3GUtgmjETgCMiSM6.SelectedVirtualSheet);
			if (num > 0)
			{
				l04I3GUtgmjETgCMiSM6.SelectedVirtualSheet = l04I3GUtgmjETgCMiSM6.VirtualSheets[num - 1];
			}
		}
	}

	private void BvqLV7qE86t(object sender, RoutedEventArgs e)
	{
		if (DataContext is ArrangeColumnViewsViewModel l04I3GUtgmjETgCMiSM6 && l04I3GUtgmjETgCMiSM6.VirtualSheets.Count > 1 && l04I3GUtgmjETgCMiSM6.SelectedVirtualSheet != null)
		{
			int num = l04I3GUtgmjETgCMiSM6.VirtualSheets.IndexOf(l04I3GUtgmjETgCMiSM6.SelectedVirtualSheet);
			if (num < l04I3GUtgmjETgCMiSM6.VirtualSheets.Count - 1)
			{
				l04I3GUtgmjETgCMiSM6.SelectedVirtualSheet = l04I3GUtgmjETgCMiSM6.VirtualSheets[num + 1];
			}
		}
	}

	private void plTLVOGsufy()
	{
		ArrangeColumnViewsViewModel l04I3GUtgmjETgCMiSM6 = DataContext as ArrangeColumnViewsViewModel;
		bool flag = false;
		if (l04I3GUtgmjETgCMiSM6?.SelectedVirtualSheet != null)
		{
			double width = l04I3GUtgmjETgCMiSM6.SelectedVirtualSheet.Width;
			double height = l04I3GUtgmjETgCMiSM6.SelectedVirtualSheet.Height;
			if (Math.Abs(width - nKLLVoFDfFU) > 0.0001 || Math.Abs(height - qLBLVkC78Fc) > 0.0001)
			{
				nKLLVoFDfFU = width;
				qLBLVkC78Fc = height;
				flag = true;
			}
		}
		mxULVq89ZWu();
		if (flag)
		{
			ZoomFit();
		}
	}

	private void mxULVq89ZWu()
	{
		((Panel)PreviewCanvas).Children.Clear();
		if (!(DataContext is ArrangeColumnViewsViewModel { SelectedVirtualSheet: not null, SelectedVirtualSheet: var selectedVirtualSheet } l04I3GUtgmjETgCMiSM6))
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
		if (l04I3GUtgmjETgCMiSM6.HasPickedRegion)
		{
			text = $"VÙNG BỐ TRÍ ĐÃ PICK: {value}x{value2} mm";
		}
		else
		{
			text = ((!l04I3GUtgmjETgCMiSM6.HasLayoutRegion) ? "VÙNG BỐ TRÍ GIẢ LẬP A1 (841x594 mm) - VUI LÒNG PICK VÙNG HOẶC CHỌN KHUNG TÊN" : $"VÙNG BỐ TRÍ KHUNG TÊN: {value}x{value2} mm");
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
		if (selectedVirtualSheet.Viewports.Count != 0)
		{
			foreach (ColumnViewportLayout viewport in selectedVirtualSheet.Viewports)
			{
				double length = viewport.X * 300.0;
				double length2 = (0.0 - viewport.Y) * 300.0;
				double width = viewport.Width * 300.0;
				double height = viewport.Height * 300.0;
				Border border = new Border
				{
					Width = width,
					Height = height,
					CornerRadius = new CornerRadius(2.0),
					BorderThickness = new Thickness(1.0),
					Padding = new Thickness(4.0)
				};
				if (viewport.IsMcn)
				{
					border.Background = new SolidColorBrush(Color.FromArgb(40, byte.MaxValue, 112, 67));
					border.BorderBrush = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 87, 34));
				}
				else
				{
					border.Background = new SolidColorBrush(Color.FromArgb(40, 33, 150, 243));
					border.BorderBrush = new SolidColorBrush(Color.FromRgb(33, 150, 243));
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
				border.Child = child;
				Canvas.SetLeft(border, length);
				Canvas.SetTop(border, length2);
				((Panel)PreviewCanvas).Children.Add(border);
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			List<ColumnViewportLayout> viewports = selectedVirtualSheet.Viewports;
			for (int i = 0; i < viewports.Count; i++)
			{
				ColumnViewportLayout dXA2C4UtBVFPva68f0R2 = viewports[i];
				for (int j = 0; j < viewports.Count; j++)
				{
					if (i == j)
					{
						continue;
					}
					ColumnViewportLayout dXA2C4UtBVFPva68f0R3 = viewports[j];
					if (!flag && !dXA2C4UtBVFPva68f0R2.IsMcn && !dXA2C4UtBVFPva68f0R3.IsMcn && Math.Abs(dXA2C4UtBVFPva68f0R2.Y - dXA2C4UtBVFPva68f0R3.Y) < 0.01 && dXA2C4UtBVFPva68f0R3.X > dXA2C4UtBVFPva68f0R2.X)
					{
						bool flag6 = false;
						foreach (ColumnViewportLayout item in viewports)
						{
							if (!item.IsMcn && item.X > dXA2C4UtBVFPva68f0R2.X && item.X < dXA2C4UtBVFPva68f0R3.X && !(Math.Abs(item.Y - dXA2C4UtBVFPva68f0R2.Y) >= 0.01))
							{
								flag6 = true;
								break;
							}
						}
						if (!flag6)
						{
							double double_ = (dXA2C4UtBVFPva68f0R2.X + dXA2C4UtBVFPva68f0R2.Width) * 300.0;
							double double_2 = dXA2C4UtBVFPva68f0R3.X * 300.0;
							double double_3 = (0.0 - dXA2C4UtBVFPva68f0R2.Y + dXA2C4UtBVFPva68f0R2.Height / 2.0) * 300.0;
							mwcLVgSfre3(double_, double_2, double_3, $"{l04I3GUtgmjETgCMiSM6.McdHorizontalSpacing}mm");
							flag = true;
						}
					}
					if (!flag2 && !dXA2C4UtBVFPva68f0R2.IsMcn && dXA2C4UtBVFPva68f0R3.IsMcn && dXA2C4UtBVFPva68f0R3.X > dXA2C4UtBVFPva68f0R2.X)
					{
						bool flag7 = false;
						foreach (ColumnViewportLayout item2 in viewports)
						{
							if (item2.X > dXA2C4UtBVFPva68f0R2.X && !(item2.X >= dXA2C4UtBVFPva68f0R3.X))
							{
								flag7 = true;
								break;
							}
						}
						if (!flag7)
						{
							double double_4 = (dXA2C4UtBVFPva68f0R2.X + dXA2C4UtBVFPva68f0R2.Width) * 300.0;
							double double_5 = dXA2C4UtBVFPva68f0R3.X * 300.0;
							double double_6 = (0.0 - dXA2C4UtBVFPva68f0R2.Y + dXA2C4UtBVFPva68f0R2.Height / 2.0) * 300.0;
							mwcLVgSfre3(double_4, double_5, double_6, $"{l04I3GUtgmjETgCMiSM6.McnToMcdHorizontalSpacing}mm");
							flag2 = true;
						}
					}
					if (!flag3 && (dXA2C4UtBVFPva68f0R2.IsMcn || dXA2C4UtBVFPva68f0R3.IsMcn) && Math.Abs(dXA2C4UtBVFPva68f0R2.X - dXA2C4UtBVFPva68f0R3.X) < 0.01 && dXA2C4UtBVFPva68f0R3.Y < dXA2C4UtBVFPva68f0R2.Y)
					{
						bool flag8 = false;
						foreach (ColumnViewportLayout item3 in viewports)
						{
							if (Math.Abs(item3.X - dXA2C4UtBVFPva68f0R2.X) < 0.01 && item3.Y < dXA2C4UtBVFPva68f0R2.Y && !(item3.Y <= dXA2C4UtBVFPva68f0R3.Y))
							{
								flag8 = true;
								break;
							}
						}
						if (!flag8)
						{
							double double_7 = (dXA2C4UtBVFPva68f0R2.X + Math.Min(dXA2C4UtBVFPva68f0R2.Width, dXA2C4UtBVFPva68f0R3.Width) / 2.0) * 300.0;
							double double_8 = (0.0 - dXA2C4UtBVFPva68f0R2.Y + dXA2C4UtBVFPva68f0R2.Height) * 300.0;
							double double_9 = (0.0 - dXA2C4UtBVFPva68f0R3.Y) * 300.0;
							wP0LVamvbVm(double_7, double_8, double_9, $"{l04I3GUtgmjETgCMiSM6.McnToMcdVerticalSpacing}mm");
							flag3 = true;
						}
					}
					if (!flag5 && dXA2C4UtBVFPva68f0R2.IsMcn && dXA2C4UtBVFPva68f0R3.IsMcn && dXA2C4UtBVFPva68f0R3.X > dXA2C4UtBVFPva68f0R2.X && Math.Abs(dXA2C4UtBVFPva68f0R2.Y - dXA2C4UtBVFPva68f0R3.Y) < 0.01)
					{
						bool flag9 = false;
						foreach (ColumnViewportLayout item4 in viewports)
						{
							if (item4.IsMcn && item4.X > dXA2C4UtBVFPva68f0R2.X && item4.X < dXA2C4UtBVFPva68f0R3.X && !(Math.Abs(item4.Y - dXA2C4UtBVFPva68f0R2.Y) >= 0.01))
							{
								flag9 = true;
								break;
							}
						}
						if (!flag9)
						{
							double double_10 = (dXA2C4UtBVFPva68f0R2.X + dXA2C4UtBVFPva68f0R2.Width) * 300.0;
							double double_11 = dXA2C4UtBVFPva68f0R3.X * 300.0;
							double double_12 = (0.0 - dXA2C4UtBVFPva68f0R2.Y + dXA2C4UtBVFPva68f0R2.Height / 2.0) * 300.0;
							mwcLVgSfre3(double_10, double_11, double_12, $"{l04I3GUtgmjETgCMiSM6.McnHorizontalSpacing}mm");
							flag5 = true;
						}
					}
					if (flag4 || !(dXA2C4UtBVFPva68f0R3.Y < dXA2C4UtBVFPva68f0R2.Y - dXA2C4UtBVFPva68f0R2.Height) || dXA2C4UtBVFPva68f0R3.X >= dXA2C4UtBVFPva68f0R2.X + dXA2C4UtBVFPva68f0R2.Width || !(dXA2C4UtBVFPva68f0R3.X + dXA2C4UtBVFPva68f0R3.Width > dXA2C4UtBVFPva68f0R2.X) || dXA2C4UtBVFPva68f0R2.IsMcn || dXA2C4UtBVFPva68f0R3.IsMcn)
					{
						continue;
					}
					bool flag10 = false;
					foreach (ColumnViewportLayout item5 in viewports)
					{
						if (item5.Y < dXA2C4UtBVFPva68f0R2.Y && item5.Y > dXA2C4UtBVFPva68f0R3.Y && item5.X < dXA2C4UtBVFPva68f0R2.X + dXA2C4UtBVFPva68f0R2.Width && !(item5.X + item5.Width <= dXA2C4UtBVFPva68f0R2.X))
						{
							flag10 = true;
							break;
						}
					}
					if (!flag10)
					{
						double double_13 = Math.Max(dXA2C4UtBVFPva68f0R2.X, dXA2C4UtBVFPva68f0R3.X) * 300.0 + 20.0;
						double double_14 = (0.0 - dXA2C4UtBVFPva68f0R2.Y + dXA2C4UtBVFPva68f0R2.Height) * 300.0;
						double double_15 = (0.0 - dXA2C4UtBVFPva68f0R3.Y) * 300.0;
						wP0LVamvbVm(double_13, double_14, double_15, $"{l04I3GUtgmjETgCMiSM6.McdVerticalSpacing}mm");
						flag4 = true;
					}
				}
			}
		}
		else
		{
			Border border2 = new Border
			{
				Width = Math.Max(180.0, num * 0.8),
				Padding = new Thickness(12.0, 8.0, 12.0, 8.0),
				CornerRadius = new CornerRadius(4.0),
				Background = new SolidColorBrush(Color.FromArgb(180, 28, 30, 38)),
				BorderBrush = new SolidColorBrush(Color.FromRgb(100, 110, 133)),
				BorderThickness = new Thickness(1.0),
				Child = new TextBlock
				{
					Text = $"Đã nhận vùng bố trí ({value}x{value2} mm)\nHãy tích chọn Cột ở Tab 1 để xem trước các View cột",
					Foreground = new SolidColorBrush(Color.FromRgb(220, 224, 232)),
					FontSize = 10.0,
					TextWrapping = TextWrapping.Wrap,
					TextAlignment = TextAlignment.Center
				}
			};
			Canvas.SetLeft(border2, Math.Max(10.0, (num - border2.Width) / 2.0));
			Canvas.SetTop(border2, Math.Max(10.0, num2 / 2.0 - 28.0));
			((Panel)PreviewCanvas).Children.Add(border2);
		}
	}

	private void mwcLVgSfre3(double double_2, double double_3, double double_4, string string_0)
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

	private void wP0LVamvbVm(double double_2, double double_3, double double_4, string string_0)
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
		if (DataContext is ArrangeColumnViewsViewModel l04I3GUtgmjETgCMiSM6)
		{
			l04I3GUtgmjETgCMiSM6.iPdUtAZpV63();
		}
		base.OnClosed(e);
	}


	[CompilerGenerated]
	private void CwoLVK65hBy(object sender, RoutedEventArgs e)
	{
		plTLVOGsufy();
		ZoomFit();
	}

	internal static bool T2gOHTwr5tcvsyXtyofp()
	{
		return BihJlJwr8TMWgPaoLYq0 == null;
	}
}
