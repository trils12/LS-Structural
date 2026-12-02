using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public partial class ColumnDetailingWindow : BaseWindow, IComponentConnector
{
	private Point dXgsQ5mr1ls;

	private Point ugrsQu8HiwX;

	private bool BMYsQ1cjrvG;

	private bool jA8sQ75VSC2;

	private Point aEOsQOK2LZZ;

	private int XmbsQqYD6HH;

	private Point ToAsQgykGL3;

	private Point SY7sQaAIqLr;

	private bool nuCsQKLBt5V;

	private bool SRSsQkGtYmN;

	internal static object A85f5HwMUmDkO8croDxP;

	public ColumnDetailingWindow()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		Eu5sQlhkiFR("Window ctor: bat dau InitializeComponent...");
		InitializeComponent();
		Eu5sQlhkiFR("Window ctor: InitializeComponent xong.");
		Loaded += Window_Loaded;
		ContentRendered += (object? sender, EventArgs e) =>
		{
			Eu5sQlhkiFR("Window ContentRendered OK (render thanh cong).");
		};
		SourceInitialized += (object? sender, EventArgs e) =>
		{
			Eu5sQlhkiFR("Window SourceInitialized (HWND da tao xong).");
		};
		bool jaq36RoVSRR = false;
		LayoutUpdated += (object? sender, EventArgs e) =>
		{
			if (!jaq36RoVSRR)
			{
				jaq36RoVSRR = true;
				Eu5sQlhkiFR("Window LayoutUpdated lan dau (Measure/Arrange xong).");
			}
		};
		DataContextChanged += vfCsQZS7Zgx;
		PreviewKeyDown += F1JsQ2DFtc2;
		((DispatcherObject)this).Dispatcher.UnhandledException += qTjsQelJcv6;
		Closed += zG5sQisuQ0W;
	}

	private void zG5sQisuQ0W(object sender, EventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		((DispatcherObject)this).Dispatcher.UnhandledException -= qTjsQelJcv6;
		ColumnDetailingViewModel FfM36DUHDMt = DataContext as ColumnDetailingViewModel;
		if (FfM36DUHDMt != null)
		{
			FfM36DUHDMt.PropertyChanged -= Vm6sQPaPiaP;
			FfM36DUHDMt.RequestShopDrawingFitView -= e7usQDBVkFY;
		}
		DataContext = null;
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			try
			{
				FfM36DUHDMt?.ExEvent?.Dispose();
				Eu5sQlhkiFR("Window Closed: da dispose ExternalEvent + go DataContext.");
			}
			catch (Exception ex)
			{
				Eu5sQlhkiFR("Window Closed: dispose ExternalEvent loi: " + ex.Message);
			}
		}), (DispatcherPriority)4, Array.Empty<object>());
	}

	private void qTjsQelJcv6(object sender, DispatcherUnhandledExceptionEventArgs e)
	{
		try
		{
			Eu5sQlhkiFR("UNHANDLED DISPATCHER EXCEPTION: " + e.Exception);
			if (e.Exception.ToString().Contains("HtStructural"))
			{
				e.Handled = true;
				MessageBox.Show(this, "Đã xảy ra lỗi trong giao diện Vẽ Thép Cột (đã ghi log, Revit không bị thoát):\n\n" + e.Exception.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch
		{
		}
	}

	private static void Eu5sQlhkiFR(string string_0)
	{
		try
		{
			string text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.AppendAllText(System.IO.Path.Combine(text, "HtStructural_Log.txt"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ": [ColumnWindow] " + string_0 + "\n");
		}
		catch
		{
		}
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		Eu5sQlhkiFR($"Window_Loaded: RenderTier={RenderCapability.Tier >> 16}");
		if (CanvasScaleTransform != null && SJOsQE30q3c != null)
		{
			SJOsQE30q3c.X = 100.0;
			SJOsQE30q3c.Y = 100.0;
		}
		HrIsQRsmBdF();
		object dataContext = DataContext;
		ColumnDetailingViewModel ksD36ex9clA = dataContext as ColumnDetailingViewModel;
		if (ksD36ex9clA == null)
		{
			return;
		}
		ksD36ex9clA.ShopDrawingCanvas = (Canvas)ShopDrawingCanvas;
		object rightTabControl = RightTabControl;
		if (rightTabControl != null && ((Selector)rightTabControl).SelectedIndex == 1)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				ksD36ex9clA.UpdateShopDrawingCanvas(forceFit: true);
				e7usQDBVkFY();
			}), (DispatcherPriority)6, Array.Empty<object>());
		}
	}

	private void hePsQM2RS1J(object sender, MouseWheelEventArgs e)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		ScaleTransform canvasScaleTransform = CanvasScaleTransform;
		TranslateTransform sJOsQE30q3c = SJOsQE30q3c;
		if (canvasScaleTransform != null && sJOsQE30q3c != null)
		{
			double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
			double num2 = canvasScaleTransform.ScaleX * num;
			if (num2 >= 0.05 && num2 <= 50.0)
			{
				Point position = e.GetPosition((IInputElement)ViewBorder);
				double num3 = (position.X - sJOsQE30q3c.X) / canvasScaleTransform.ScaleX;
				double num4 = (position.Y - sJOsQE30q3c.Y) / canvasScaleTransform.ScaleY;
				canvasScaleTransform.ScaleX = num2;
				canvasScaleTransform.ScaleY = num2;
				sJOsQE30q3c.X = position.X - num3 * num2;
				sJOsQE30q3c.Y = position.Y - num4 * num2;
				HrIsQRsmBdF();
				e.Handled = true;
			}
		}
	}

	private void ytisQ9EVkHT(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		BMYsQ1cjrvG = true;
		ugrsQu8HiwX = e.GetPosition((IInputElement)ViewBorder);
		dXgsQ5mr1ls = ugrsQu8HiwX;
		((UIElement)ViewBorder).CaptureMouse();
	}

	private void GvVsQx4HiYe(object sender, MouseEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (BMYsQ1cjrvG && SJOsQE30q3c != null)
		{
			Point position = e.GetPosition((IInputElement)ViewBorder);
			Vector val = position - dXgsQ5mr1ls;
			SJOsQE30q3c.X += val.X;
			SJOsQE30q3c.Y += val.Y;
			dXgsQ5mr1ls = position;
			HrIsQRsmBdF();
		}
	}

	private void RnAsQmenx7x(object sender, MouseButtonEventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		BMYsQ1cjrvG = false;
		((UIElement)ViewBorder).ReleaseMouseCapture();
		Vector val = e.GetPosition((IInputElement)ViewBorder) - ugrsQu8HiwX;
		if (!(val.Length >= 3.0) && DataContext is ColumnDetailingViewModel columnDetailingViewModel)
		{
			Point position = e.GetPosition((IInputElement)DrawingGrid);
			columnDetailingViewModel.SelectElevationCanvasCommand?.Execute(position);
		}
	}

	private void zPusQj7T79a(object sender, MouseButtonEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (DataContext is ColumnDetailingViewModel columnDetailingViewModel)
		{
			Point position = e.GetPosition((IInputElement)LargeSectionGrid);
			columnDetailingViewModel.SelectSectionBarCommand?.Execute(position);
		}
	}

	private void XISsQNbPtBU(object sender, DragDeltaEventArgs e)
	{
		double num = ((FrameworkElement)TreeViewBorder).Width + e.HorizontalChange;
		if (num >= 150.0 && !(num > 500.0))
		{
			((FrameworkElement)TreeViewBorder).Width = num;
		}
	}

	private void atTsQcohqDm(object sender, DataGridCellEditEndingEventArgs e)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			if (DataContext is ColumnDetailingViewModel columnDetailingViewModel)
			{
				columnDetailingViewModel.EkIH0k20I3M();
			}
		}), (DispatcherPriority)4, Array.Empty<object>());
	}

	private void PMKsQThPjMb(object sender, DataGridCellEditEndingEventArgs e)
	{
		bool wHO36xwPah1 = e.EditAction == DataGridEditAction.Commit && e.Column is DataGridBoundColumn { Binding: Binding { Path: var path } } && string.Equals(path?.Path, "SpacingSupport", StringComparison.Ordinal);
		ColumnStructuralStirrupItem sb936m8knui = e.Row?.Item as ColumnStructuralStirrupItem;
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			if (DataContext is ColumnDetailingViewModel columnDetailingViewModel)
			{
				if (wHO36xwPah1 && sb936m8knui != null)
				{
					columnDetailingViewModel.bTbH2Nfc1RG(sb936m8knui);
				}
				columnDetailingViewModel.EkIH0k20I3M();
			}
		}), (DispatcherPriority)4, Array.Empty<object>());
	}

	private void pfTsQ3kq7WE(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 6 && sender is TextBox textBox)
		{
			textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
			Keyboard.ClearFocus();
			e.Handled = true;
		}
	}

	private void vfCsQZS7Zgx(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue is ColumnDetailingViewModel columnDetailingViewModel)
		{
			columnDetailingViewModel.PropertyChanged -= Vm6sQPaPiaP;
			columnDetailingViewModel.RequestShopDrawingFitView -= e7usQDBVkFY;
		}
		object newValue = e.NewValue;
		ColumnDetailingViewModel zBN36cj9hlC = newValue as ColumnDetailingViewModel;
		if (zBN36cj9hlC == null)
		{
			return;
		}
		zBN36cj9hlC.ShopDrawingCanvas = (Canvas)ShopDrawingCanvas;
		zBN36cj9hlC.PropertyChanged += Vm6sQPaPiaP;
		zBN36cj9hlC.RequestShopDrawingFitView += e7usQDBVkFY;
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(HrIsQRsmBdF), (DispatcherPriority)6, Array.Empty<object>());
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			object rightTabControl = RightTabControl;
			if (rightTabControl != null && ((Selector)rightTabControl).SelectedIndex == 1)
			{
				zBN36cj9hlC.UpdateShopDrawingCanvas(forceFit: true);
				e7usQDBVkFY();
			}
		}), (DispatcherPriority)6, Array.Empty<object>());
	}

	private void Vm6sQPaPiaP(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "TopAnchorTextBoxX" || e.PropertyName == "TopAnchorTextBoxY" || e.PropertyName == "DowelBendTextBoxX" || e.PropertyName == "DowelBendTextBoxY" || e.PropertyName == "FoundationHeightTextBoxX" || e.PropertyName == "FoundationHeightTextBoxY" || e.PropertyName == "IsTopAnchorTextBoxVisible" || e.PropertyName == "IsDowelBendTextBoxVisible" || e.PropertyName == "IsFoundationHeightTextBoxVisible" || e.PropertyName == "OverlayControlsVersion")
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(HrIsQRsmBdF), (DispatcherPriority)7, Array.Empty<object>());
		}
		else if (e.PropertyName == "IsPickingTitleBlockRegionOnCanvas")
		{
			if (DataContext is ColumnDetailingViewModel { IsPickingTitleBlockRegionOnCanvas: false })
			{
				eXAsQfkIj4H();
			}
		}
		else
		{
			if ((!(e.PropertyName == "Model") && !(e.PropertyName == "SelectedColumnModel")) || nuCsQKLBt5V)
			{
				return;
			}
			nuCsQKLBt5V = true;
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				nuCsQKLBt5V = false;
				HrIsQRsmBdF();
				object rightTabControl = RightTabControl;
				if (rightTabControl != null && ((Selector)rightTabControl).SelectedIndex == 1 && DataContext is ColumnDetailingViewModel columnDetailingViewModel2)
				{
					columnDetailingViewModel2.UpdateShopDrawingCanvas(forceFit: true);
				}
			}), (DispatcherPriority)6, Array.Empty<object>());
		}
	}

	private void HrIsQRsmBdF()
	{
		if (!(DataContext is ColumnDetailingViewModel columnDetailingViewModel) || CanvasScaleTransform == null || SJOsQE30q3c == null)
		{
			return;
		}
		double scaleX = CanvasScaleTransform.ScaleX;
		double x = SJOsQE30q3c.X;
		double y = SJOsQE30q3c.Y;
		if (columnDetailingViewModel.IsTopAnchorTextBoxVisible && TopAnchorTextBox != null)
		{
			Canvas.SetLeft((UIElement)TopAnchorTextBox, columnDetailingViewModel.TopAnchorTextBoxX * scaleX + x - 25.0);
			Canvas.SetTop((UIElement)TopAnchorTextBox, columnDetailingViewModel.TopAnchorTextBoxY * scaleX + y - 22.0);
		}
		if (columnDetailingViewModel.IsDowelBendTextBoxVisible && DowelBendTextBox != null)
		{
			Canvas.SetLeft((UIElement)DowelBendTextBox, columnDetailingViewModel.DowelBendTextBoxX * scaleX + x - 25.0);
			Canvas.SetTop((UIElement)DowelBendTextBox, columnDetailingViewModel.DowelBendTextBoxY * scaleX + y + 2.0);
		}
		if (columnDetailingViewModel.IsFoundationHeightTextBoxVisible && FoundationHeightTextBox != null)
		{
			Canvas.SetLeft((UIElement)FoundationHeightTextBox, columnDetailingViewModel.FoundationHeightTextBoxX * scaleX + x - 40.0);
			Canvas.SetTop((UIElement)FoundationHeightTextBox, columnDetailingViewModel.FoundationHeightTextBoxY * scaleX + y - 10.0);
		}
		if (columnDetailingViewModel.Model?.LevelBoundaries != null)
		{
			foreach (ColumnLevelBoundary levelBoundary in columnDetailingViewModel.Model.LevelBoundaries)
			{
				levelBoundary.ScreenX = levelBoundary.CanvasX * scaleX + x;
				levelBoundary.ScreenY = levelBoundary.CanvasY * scaleX + y - 13.0;
			}
		}
		if (columnDetailingViewModel.Model?.Stories == null)
		{
			return;
		}
		foreach (ColumnStoryModel story in columnDetailingViewModel.Model.Stories)
		{
			story.CheckScreenX = story.CheckCanvasX * scaleX + x;
			story.CheckScreenY = story.CheckCanvasY * scaleX + y;
		}
	}

	private void CBnsQJp6Rkl(object sender, SelectionChangedEventArgs e)
	{
		if (e.OriginalSource != RightTabControl)
		{
			return;
		}
		object rightTabControl = RightTabControl;
		if (rightTabControl == null || ((Selector)rightTabControl).SelectedIndex != 1)
		{
			return;
		}
		object dataContext = DataContext;
		ColumnDetailingViewModel OXs3633atnZ = dataContext as ColumnDetailingViewModel;
		if (OXs3633atnZ != null)
		{
			OXs3633atnZ.ShopDrawingCanvas = (Canvas)ShopDrawingCanvas;
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				OXs3633atnZ.UpdateShopDrawingCanvas(forceFit: true);
				e7usQDBVkFY();
			}), (DispatcherPriority)6, Array.Empty<object>());
		}
	}

	private void e7usQDBVkFY()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (DataContext is ColumnDetailingViewModel { ShopTotalBoundsDip: var shopTotalBoundsDip } columnDetailingViewModel && !shopTotalBoundsDip.IsEmpty)
		{
			nZvsQbGDEB6(columnDetailingViewModel.ShopTotalBoundsDip);
		}
		else if (ShopViewBorder != null && ShopDrawingCanvas != null && LHqsQ4QJygJ != null && te8sQoC3wJw != null)
		{
			double actualWidth = ((FrameworkElement)ShopViewBorder).ActualWidth;
			double actualHeight = ((FrameworkElement)ShopViewBorder).ActualHeight;
			if (actualWidth > 10.0 && !(actualHeight <= 10.0))
			{
				double num = Math.Max(400.0, ((FrameworkElement)ShopDrawingCanvas).Width);
				double num2 = Math.Max(300.0, ((FrameworkElement)ShopDrawingCanvas).Height);
				double val = Math.Min((actualWidth - 40.0) / num, (actualHeight - 40.0) / num2);
				val = Math.Max(0.08, Math.Min(4.0, val));
				LHqsQ4QJygJ.ScaleX = val;
				LHqsQ4QJygJ.ScaleY = val;
				te8sQoC3wJw.X = (actualWidth - num * val) * 0.5;
				te8sQoC3wJw.Y = (actualHeight - num2 * val) * 0.5;
			}
		}
	}

	private void nZvsQbGDEB6(Rect rect_0)
	{
		if (!rect_0.IsEmpty && ShopViewBorder != null && LHqsQ4QJygJ != null && te8sQoC3wJw != null)
		{
			double actualWidth = ((FrameworkElement)ShopViewBorder).ActualWidth;
			double actualHeight = ((FrameworkElement)ShopViewBorder).ActualHeight;
			if (actualWidth > 10.0 && actualHeight > 10.0)
			{
				double val = (actualWidth - 72.0) / Math.Max(50.0, rect_0.Width);
				double val2 = (actualHeight - 72.0) / Math.Max(50.0, rect_0.Height);
				double num = Math.Max(0.06, Math.Min(10.0, Math.Min(val, val2)));
				LHqsQ4QJygJ.ScaleX = num;
				LHqsQ4QJygJ.ScaleY = num;
				double num2 = rect_0.Left + rect_0.Width * 0.5;
				double num3 = rect_0.Top + rect_0.Height * 0.5;
				te8sQoC3wJw.X = actualWidth * 0.5 - num2 * num;
				te8sQoC3wJw.Y = actualHeight * 0.5 - num3 * num;
			}
		}
	}

	private void EeOsQvWjPqC(object sender, RoutedEventArgs e)
	{
		e7usQDBVkFY();
	}

	private void G99sQBBGTSL(object sender, RoutedEventArgs e)
	{
		if (sender is Button { ContextMenu: not null } button)
		{
			button.ContextMenu.PlacementTarget = button;
			button.ContextMenu.Placement = PlacementMode.Bottom;
			button.ContextMenu.DataContext = DataContext;
			button.ContextMenu.IsOpen = true;
		}
	}

	private void GtusQGhL6ai(object sender, RoutedEventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (DataContext is ColumnDetailingViewModel { ShopMcdBoundsDip: var shopMcdBoundsDip } columnDetailingViewModel && !shopMcdBoundsDip.IsEmpty)
		{
			nZvsQbGDEB6(columnDetailingViewModel.ShopMcdBoundsDip);
		}
	}

	private void xJOsQh6wxuM(object sender, RoutedEventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (sender is Button { Tag: PreviewBlockBounds { Bounds: var bounds } tag } && !bounds.IsEmpty)
		{
			nZvsQbGDEB6(tag.Bounds);
		}
	}

	private void BeWsQwfr0pr(object sender, MouseWheelEventArgs e)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (LHqsQ4QJygJ != null && te8sQoC3wJw != null && ShopViewBorder != null)
		{
			double num = ((e.Delta <= 0) ? 0.8474576271186441 : 1.18);
			double num2 = LHqsQ4QJygJ.ScaleX * num;
			if (num2 >= 0.04 && num2 <= 35.0)
			{
				Point position = e.GetPosition((IInputElement)ShopViewBorder);
				double num3 = (position.X - te8sQoC3wJw.X) / LHqsQ4QJygJ.ScaleX;
				double num4 = (position.Y - te8sQoC3wJw.Y) / LHqsQ4QJygJ.ScaleY;
				LHqsQ4QJygJ.ScaleX = num2;
				LHqsQ4QJygJ.ScaleY = num2;
				te8sQoC3wJw.X = position.X - num3 * num2;
				te8sQoC3wJw.Y = position.Y - num4 * num2;
				e.Handled = true;
			}
		}
	}

	private void DAdsQQkppEM(object sender, MouseButtonEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (e.MiddleButton == MouseButtonState.Pressed || e.RightButton == MouseButtonState.Pressed)
		{
			jA8sQ75VSC2 = true;
			aEOsQOK2LZZ = e.GetPosition((IInputElement)ShopViewBorder);
			((UIElement)ShopViewBorder).CaptureMouse();
			e.Handled = true;
		}
	}

	private void OnYsQ6eJjkG(object sender, MouseButtonEventArgs e)
	{
		if (e.MiddleButton == MouseButtonState.Released && e.RightButton == MouseButtonState.Released && jA8sQ75VSC2)
		{
			jA8sQ75VSC2 = false;
			((UIElement)ShopViewBorder).ReleaseMouseCapture();
		}
	}

	private void PEusQrTJFo2(object sender, MouseButtonEventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!(DataContext is ColumnDetailingViewModel { IsPickingTitleBlockRegionOnCanvas: not false } columnDetailingViewModel))
		{
			jA8sQ75VSC2 = true;
			aEOsQOK2LZZ = e.GetPosition((IInputElement)ShopViewBorder);
			((UIElement)ShopViewBorder).CaptureMouse();
		}
		else
		{
			bSZsQyfHJ6D(columnDetailingViewModel, e);
		}
	}

	private void eqVsQX0ZVM2(object sender, MouseButtonEventArgs e)
	{
		if (!(DataContext is ColumnDetailingViewModel { IsPickingTitleBlockRegionOnCanvas: not false }))
		{
			jA8sQ75VSC2 = false;
			((UIElement)ShopViewBorder).ReleaseMouseCapture();
		}
	}

	private void UmFsQ0KtiJB(object sender, MouseEventArgs e)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (!(DataContext is ColumnDetailingViewModel { IsPickingTitleBlockRegionOnCanvas: not false } columnDetailingViewModel) || jA8sQ75VSC2)
		{
			if (jA8sQ75VSC2 && te8sQoC3wJw != null && ShopViewBorder != null)
			{
				Point position = e.GetPosition((IInputElement)ShopViewBorder);
				Vector val = position - aEOsQOK2LZZ;
				te8sQoC3wJw.X += val.X;
				te8sQoC3wJw.Y += val.Y;
				aEOsQOK2LZZ = position;
			}
		}
		else
		{
			dSCsQSNsa09(columnDetailingViewModel, e);
		}
	}

	private void F1JsQ2DFtc2(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 13 && DataContext is ColumnDetailingViewModel { IsPickingTitleBlockRegionOnCanvas: not false } columnDetailingViewModel)
		{
			columnDetailingViewModel.IsPickingTitleBlockRegionOnCanvas = false;
			eXAsQfkIj4H();
			e.Handled = true;
		}
	}

	private void eXAsQfkIj4H()
	{
		XmbsQqYD6HH = 0;
		if (ShopPickSelectionRect != null)
		{
			((UIElement)ShopPickSelectionRect).Visibility = Visibility.Collapsed;
		}
		if (ShopSnapMarkerRect != null)
		{
			((UIElement)ShopSnapMarkerRect).Visibility = Visibility.Collapsed;
		}
		if (ShopCrosshairH != null)
		{
			((UIElement)ShopCrosshairH).Visibility = Visibility.Collapsed;
		}
		if (ShopCrosshairV != null)
		{
			((UIElement)ShopCrosshairV).Visibility = Visibility.Collapsed;
		}
	}

	private void z6UsQIQWUfi(ColumnDetailingViewModel columnDetailingViewModel_0, Point point_5, out Point point_6, out Point point_7)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		double num = LHqsQ4QJygJ?.ScaleX ?? 1.0;
		double num2 = LHqsQ4QJygJ?.ScaleY ?? 1.0;
		double num3 = te8sQoC3wJw?.X ?? 0.0;
		double num4 = te8sQoC3wJw?.Y ?? 0.0;
		Point val = new Point((point_5.X - num3) / num, (point_5.Y - num4) / num2);
		double double_ = 12.0 / Math.Max(0.1, num);
		if (!columnDetailingViewModel_0.wt2HfcScH8k(val, double_, out point_6, out var _))
		{
			point_6 = val;
			point_7 = point_5;
			if (ShopSnapMarkerRect != null)
			{
				((UIElement)ShopSnapMarkerRect).Visibility = Visibility.Collapsed;
			}
			return;
		}
		point_7 = new Point(point_6.X * num + num3, point_6.Y * num2 + num4);
		if (ShopSnapMarkerRect != null)
		{
			Canvas.SetLeft((UIElement)ShopSnapMarkerRect, point_7.X - 5.0);
			Canvas.SetTop((UIElement)ShopSnapMarkerRect, point_7.Y - 5.0);
			((UIElement)ShopSnapMarkerRect).Visibility = Visibility.Visible;
		}
	}

	private void bSZsQyfHJ6D(ColumnDetailingViewModel columnDetailingViewModel_0, MouseButtonEventArgs mouseButtonEventArgs_0)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Point position = mouseButtonEventArgs_0.GetPosition((IInputElement)ShopOverlayCanvas);
		z6UsQIQWUfi(columnDetailingViewModel_0, position, out var point_, out var point_2);
		if (XmbsQqYD6HH == 0)
		{
			XmbsQqYD6HH = 1;
			ToAsQgykGL3 = point_;
			SY7sQaAIqLr = point_2;
			if (ShopPickSelectionRect != null)
			{
				Canvas.SetLeft((UIElement)ShopPickSelectionRect, point_2.X);
				Canvas.SetTop((UIElement)ShopPickSelectionRect, point_2.Y);
				((FrameworkElement)ShopPickSelectionRect).Width = 0.0;
				((FrameworkElement)ShopPickSelectionRect).Height = 0.0;
				((UIElement)ShopPickSelectionRect).Visibility = Visibility.Visible;
			}
		}
		else
		{
			Point point_3 = point_;
			eXAsQfkIj4H();
			columnDetailingViewModel_0.LuRHfZUTAy4(ToAsQgykGL3, point_3);
		}
		mouseButtonEventArgs_0.Handled = true;
	}

	private void dSCsQSNsa09(ColumnDetailingViewModel columnDetailingViewModel_0, MouseEventArgs mouseEventArgs_0)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Point position = mouseEventArgs_0.GetPosition((IInputElement)ShopOverlayCanvas);
		z6UsQIQWUfi(columnDetailingViewModel_0, position, out var _, out var point_2);
		if (ShopCrosshairH != null && ShopCrosshairV != null && ShopViewBorder != null)
		{
			((Line)ShopCrosshairH).X1 = 0.0;
			((Line)ShopCrosshairH).X2 = ((FrameworkElement)ShopViewBorder).ActualWidth;
			((Line)ShopCrosshairH).Y1 = point_2.Y;
			((Line)ShopCrosshairH).Y2 = point_2.Y;
			((UIElement)ShopCrosshairH).Visibility = Visibility.Visible;
			((Line)ShopCrosshairV).X1 = point_2.X;
			((Line)ShopCrosshairV).X2 = point_2.X;
			((Line)ShopCrosshairV).Y1 = 0.0;
			((Line)ShopCrosshairV).Y2 = ((FrameworkElement)ShopViewBorder).ActualHeight;
			((UIElement)ShopCrosshairV).Visibility = Visibility.Visible;
		}
		if (XmbsQqYD6HH == 1 && ShopPickSelectionRect != null)
		{
			double length = Math.Min(SY7sQaAIqLr.X, point_2.X);
			double length2 = Math.Min(SY7sQaAIqLr.Y, point_2.Y);
			double width = Math.Abs(point_2.X - SY7sQaAIqLr.X);
			double height = Math.Abs(point_2.Y - SY7sQaAIqLr.Y);
			Canvas.SetLeft((UIElement)ShopPickSelectionRect, length);
			Canvas.SetTop((UIElement)ShopPickSelectionRect, length2);
			((FrameworkElement)ShopPickSelectionRect).Width = width;
			((FrameworkElement)ShopPickSelectionRect).Height = height;
		}
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		if (DataContext is ColumnDetailingViewModel columnDetailingViewModel)
		{
			columnDetailingViewModel.BLZH0Q5uVt9();
		}
		base.OnClosing(e);
	}


	[CompilerGenerated]
	private void plisQWIWqau()
	{
		if (DataContext is ColumnDetailingViewModel columnDetailingViewModel)
		{
			columnDetailingViewModel.EkIH0k20I3M();
		}
	}

	[CompilerGenerated]
	private void QZKsQ89Fe1b()
	{
		nuCsQKLBt5V = false;
		HrIsQRsmBdF();
		object rightTabControl = RightTabControl;
		if (rightTabControl != null && ((Selector)rightTabControl).SelectedIndex == 1 && DataContext is ColumnDetailingViewModel columnDetailingViewModel)
		{
			columnDetailingViewModel.UpdateShopDrawingCanvas(forceFit: true);
		}
	}

	internal static bool cNlW1CwMLW87hWu2YeS1()
	{
		return A85f5HwMUmDkO8croDxP == null;
	}
}
