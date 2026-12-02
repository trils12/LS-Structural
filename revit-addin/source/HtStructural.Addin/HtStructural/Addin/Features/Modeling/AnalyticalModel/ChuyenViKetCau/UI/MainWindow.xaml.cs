using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ChuyenViKetCau.UI;

public partial class MainWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private ChuyenViKetCauViewModel HEDjMTLkfY5;

	private bool F5BjM3idnUd;

	private static object s9lV0Z6XWUlLWojhp6eQ;

	public MainWindow(ChuyenViKetCauViewModel chuyenViKetCauViewModel_1)
	{
		InitializeComponent();
		HEDjMTLkfY5 = chuyenViKetCauViewModel_1;
		DataContext = chuyenViKetCauViewModel_1;
		HEDjMTLkfY5.OnCheckCompleted += () =>
		{
			xe5jMlkEKHV();
			zw8jMMscjg0();
		};
		Closed += (object? sender, EventArgs e) =>
		{
			HEDjMTLkfY5?.Dispose();
		};
	}

	private void KQujMUKjTYA(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key != 18 || !(sender is DataGrid { CurrentCell: { Column: not null } currentCell } dataGrid))
		{
			return;
		}
		string text = "";
		if (!(currentCell.Column.Header.ToString() == "Dùng cho Gió"))
		{
			if (currentCell.Column.Header.ToString() == "Dùng cho ĐĐ")
			{
				text = "IsSeismic";
			}
		}
		else
		{
			text = "IsWind";
		}
		if (!(text != ""))
		{
			return;
		}
		bool? flag = null;
		if (currentCell.Item is ChuyenViKetCauLoadComboItem chuyenViKetCauLoadComboItem2)
		{
			flag = ((!(text == "IsWind")) ? (!chuyenViKetCauLoadComboItem2.IsSeismic) : (!chuyenViKetCauLoadComboItem2.IsWind));
		}
		if (!flag.HasValue)
		{
			return;
		}
		foreach (object selectedItem in dataGrid.SelectedItems)
		{
			if (selectedItem is ChuyenViKetCauLoadComboItem chuyenViKetCauLoadComboItem3)
			{
				if (!(text == "IsWind"))
				{
					chuyenViKetCauLoadComboItem3.IsSeismic = flag.Value;
				}
				else
				{
					chuyenViKetCauLoadComboItem3.IsWind = flag.Value;
				}
			}
		}
		e.Handled = true;
	}

	private void VxyjMLOSLjr(object sender, MouseButtonEventArgs e)
	{
		if (!(sender is CheckBox { Tag: not null, DataContext: ChuyenViKetCauLoadComboItem dataContext } checkBox) || !((MultiSelector)CombosGrid).SelectedItems.Contains(dataContext) || ((MultiSelector)CombosGrid).SelectedItems.Count <= 1)
		{
			return;
		}
		e.Handled = true;
		string text = checkBox.Tag.ToString();
		bool flag = checkBox.IsChecked != true;
		foreach (object selectedItem in ((MultiSelector)CombosGrid).SelectedItems)
		{
			if (selectedItem is ChuyenViKetCauLoadComboItem chuyenViKetCauLoadComboItem2)
			{
				if (text == "IsWind")
				{
					chuyenViKetCauLoadComboItem2.IsWind = flag;
				}
				else
				{
					chuyenViKetCauLoadComboItem2.IsSeismic = flag;
				}
			}
		}
	}

	private void rnNjMC4uObN(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { Tag: not null, DataContext: ChuyenViKetCauLoadComboItem dataContext } checkBox))
		{
			return;
		}
		string text = checkBox.Tag.ToString();
		bool valueOrDefault = checkBox.IsChecked == true;
		if (!((MultiSelector)CombosGrid).SelectedItems.Contains(dataContext))
		{
			return;
		}
		foreach (object selectedItem in ((MultiSelector)CombosGrid).SelectedItems)
		{
			if (selectedItem is ChuyenViKetCauLoadComboItem chuyenViKetCauLoadComboItem2 && chuyenViKetCauLoadComboItem2 != dataContext)
			{
				if (text == "IsWind")
				{
					chuyenViKetCauLoadComboItem2.IsWind = valueOrDefault;
				}
				else
				{
					chuyenViKetCauLoadComboItem2.IsSeismic = valueOrDefault;
				}
			}
		}
	}

	private void WEojMi03Hov(object sender, SizeChangedEventArgs e)
	{
		xe5jMlkEKHV();
	}

	private void q3KjMeW4J74(object sender, SizeChangedEventArgs e)
	{
		zw8jMMscjg0();
	}

	private void xe5jMlkEKHV()
	{
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		if (DispChartCanvas == null)
		{
			return;
		}
		((Panel)DispChartCanvas).Children.Clear();
		double actualWidth = ((FrameworkElement)DispChartCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)DispChartCanvas).ActualHeight;
		if (actualWidth < 50.0 || !(actualHeight >= 50.0))
		{
			return;
		}
		ObservableCollection<TopDisplacementResult> topDispResults = HEDjMTLkfY5.TopDispResults;
		if (topDispResults == null || topDispResults.Count == 0)
		{
			return;
		}
		double num = 60.0;
		double num2 = 35.0;
		double num3 = 60.0;
		double num4 = 40.0;
		double num5 = actualWidth - num - num2;
		double num6 = actualHeight - num3 - num4;
		double num7 = topDispResults.Max((TopDisplacementResult r) => r.H);
		double val = Math.Max(topDispResults.Max((TopDisplacementResult r) => r.UX), topDispResults.Max((TopDisplacementResult r) => r.UY));
		double topDispLimitRatio = HEDjMTLkfY5.Config.TopDispLimitRatio;
		double num8 = Math.Max(val, num7 * 1000.0 * topDispLimitRatio) * 1.2;
		if (num8 <= 0.0)
		{
			num8 = 1.0;
		}
		SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(55, 71, 79));
		SolidColorBrush brush_2 = new SolidColorBrush(Color.FromRgb(96, 125, 139));
		LD0jM9o5hTE((Canvas)DispChartCanvas, num, actualHeight - num4, actualWidth - num2, actualHeight - num4, brush_2, 1.5);
		LD0jM9o5hTE((Canvas)DispChartCanvas, num, num3, num, actualHeight - num4, brush_2, 1.5);
		int num9 = 4;
		for (int num10 = 1; num10 <= num9; num10++)
		{
			double num11 = num + (double)num10 * num5 / (double)num9;
			double value = (double)num10 * num8 / (double)num9;
			LD0jM9o5hTE((Canvas)DispChartCanvas, num11, num3, num11, actualHeight - num4, brush_, 0.5, bool_2: true);
			H6cjMxcDWTL((Canvas)DispChartCanvas, num11, actualHeight - num4 + 5.0, $"{value:F1}", 10.0, Colors.Gray, HorizontalAlignment.Center);
		}
		H6cjMxcDWTL((Canvas)DispChartCanvas, actualWidth - num2 + 12.0, actualHeight - num4 + 5.0, "mm", 10.0, Colors.Gray, HorizontalAlignment.Left);
		List<StoryInfo> list = HEDjMTLkfY5.Stories.OrderBy((StoryInfo x) => x.Elevation).ToList();
		if (num7 > 0.0 && list.Count > 0)
		{
			foreach (StoryInfo item in list)
			{
				double num12 = actualHeight - num4 - item.Elevation / num7 * num6;
				LD0jM9o5hTE((Canvas)DispChartCanvas, num, num12, actualWidth - num2, num12, brush_, 0.5, bool_2: true);
				H6cjMxcDWTL((Canvas)DispChartCanvas, num - 5.0, num12 - 6.0, item.Name, 10.0, Colors.LightGray, HorizontalAlignment.Right);
			}
		}
		PointCollection pointCollection = new PointCollection();
		pointCollection.Add(new Point(num, actualHeight - num4));
		double num13 = num + num7 * 1000.0 * topDispLimitRatio / num8 * num5;
		pointCollection.Add(new Point(num13, num3));
		Polyline polyline = new Polyline();
		polyline.Points = pointCollection;
		polyline.Stroke = Brushes.White;
		polyline.StrokeThickness = 1.5;
		polyline.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 4.0 });
		Polyline element = polyline;
		((Panel)DispChartCanvas).Children.Add(element);
		PointCollection pointCollection2 = new PointCollection();
		PointCollection pointCollection3 = new PointCollection();
		foreach (StoryInfo g in list)
		{
			double num14 = actualHeight - num4 - g.Elevation / num7 * num6;
			double num15 = (from r in topDispResults
				where r.Story == g.Name
				select r.UX).DefaultIfEmpty(0.0).Max();
			double num16 = (from r in topDispResults
				where r.Story == g.Name
				select r.UY).DefaultIfEmpty(0.0).Max();
			pointCollection2.Add(new Point(num + num15 / num8 * num5, num14));
			pointCollection3.Add(new Point(num + num16 / num8 * num5, num14));
			((Panel)DispChartCanvas).Children.Add(new Ellipse
			{
				Width = 4.0,
				Height = 4.0,
				Fill = Brushes.Cyan,
				Margin = new Thickness(num + num15 / num8 * num5 - 2.0, num14 - 2.0, 0.0, 0.0)
			});
			((Panel)DispChartCanvas).Children.Add(new Ellipse
			{
				Width = 4.0,
				Height = 4.0,
				Fill = Brushes.Orange,
				Margin = new Thickness(num + num16 / num8 * num5 - 2.0, num14 - 2.0, 0.0, 0.0)
			});
		}
		((Panel)DispChartCanvas).Children.Add(new Polyline
		{
			Points = pointCollection2,
			Stroke = Brushes.Cyan,
			StrokeThickness = 2.0
		});
		((Panel)DispChartCanvas).Children.Add(new Polyline
		{
			Points = pointCollection3,
			Stroke = Brushes.Orange,
			StrokeThickness = 2.0
		});
		H6cjMxcDWTL((Canvas)DispChartCanvas, num + 10.0, num3 - 35.0, "─ Ux", 11.0, Colors.Cyan, HorizontalAlignment.Left, bool_2: true);
		H6cjMxcDWTL((Canvas)DispChartCanvas, num + 50.0, num3 - 35.0, "─ Uy", 11.0, Colors.Orange, HorizontalAlignment.Left, bool_2: true);
		H6cjMxcDWTL((Canvas)DispChartCanvas, num + 90.0, num3 - 35.0, "--- Limit", 11.0, Colors.White, HorizontalAlignment.Left, bool_2: true);
	}

	private void zw8jMMscjg0()
	{
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		if (DriftChartCanvas == null)
		{
			return;
		}
		((Panel)DriftChartCanvas).Children.Clear();
		double actualWidth = ((FrameworkElement)DriftChartCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)DriftChartCanvas).ActualHeight;
		if (!(actualWidth >= 50.0) || actualHeight < 50.0)
		{
			return;
		}
		ObservableCollection<DriftCheckResult> driftResults = HEDjMTLkfY5.DriftResults;
		if (driftResults == null || driftResults.Count == 0 || HEDjMTLkfY5.Stories.Count == 0)
		{
			return;
		}
		double num = 60.0;
		double num2 = 35.0;
		double num3 = 60.0;
		double num4 = 40.0;
		double num5 = actualWidth - num - num2;
		double num6 = actualHeight - num3 - num4;
		double num7 = HEDjMTLkfY5.Stories.Max((StoryInfo r) => r.Elevation);
		double num8 = Math.Max(driftResults.Max((DriftCheckResult r) => r.Actual), Math.Max(HEDjMTLkfY5.Config.DriftWindLimitRatio, HEDjMTLkfY5.Config.SeismicDriftLimit)) * 1.2;
		if (!(num8 > 0.0))
		{
			num8 = 0.001;
		}
		SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(55, 71, 79));
		SolidColorBrush brush_2 = new SolidColorBrush(Color.FromRgb(96, 125, 139));
		LD0jM9o5hTE((Canvas)DriftChartCanvas, num, actualHeight - num4, actualWidth - num2, actualHeight - num4, brush_2, 1.5);
		LD0jM9o5hTE((Canvas)DriftChartCanvas, num, num3, num, actualHeight - num4, brush_2, 1.5);
		int num9 = 4;
		for (int num10 = 1; num10 <= num9; num10++)
		{
			double num11 = num + (double)num10 * num5 / (double)num9;
			double value = (double)num10 * num8 / (double)num9;
			LD0jM9o5hTE((Canvas)DriftChartCanvas, num11, num3, num11, actualHeight - num4, brush_, 0.5, bool_2: true);
			H6cjMxcDWTL((Canvas)DriftChartCanvas, num11, actualHeight - num4 + 5.0, $"{value:F4}", 10.0, Colors.Gray, HorizontalAlignment.Center);
		}
		List<StoryInfo> list = HEDjMTLkfY5.Stories.OrderBy((StoryInfo x) => x.Elevation).ToList();
		if (!(num7 <= 0.0))
		{
			foreach (StoryInfo item in list)
			{
				double num12 = actualHeight - num4 - item.Elevation / num7 * num6;
				LD0jM9o5hTE((Canvas)DriftChartCanvas, num, num12, actualWidth - num2, num12, brush_, 0.5, bool_2: true);
				H6cjMxcDWTL((Canvas)DriftChartCanvas, num - 5.0, num12 - 6.0, item.Name, 10.0, Colors.LightGray, HorizontalAlignment.Right);
			}
		}
		double num13 = num + HEDjMTLkfY5.Config.DriftWindLimitRatio / num8 * num5;
		LD0jM9o5hTE((Canvas)DriftChartCanvas, num13, num3, num13, actualHeight - num4, Brushes.White, 1.5, bool_2: true);
		double num14 = num + HEDjMTLkfY5.Config.SeismicDriftLimit / num8 * num5;
		LD0jM9o5hTE((Canvas)DriftChartCanvas, num14, num3, num14, actualHeight - num4, Brushes.Yellow, 1.5, bool_2: true);
		PointCollection pointCollection = new PointCollection();
		PointCollection pointCollection2 = new PointCollection();
		foreach (StoryInfo g in list)
		{
			double num15 = actualHeight - num4 - g.Elevation / num7 * num6;
			double num16 = (from r in driftResults
				where r.Story == g.Name && r.Direction == "X"
				select r.Actual).DefaultIfEmpty(0.0).Max();
			double num17 = (from r in driftResults
				where r.Story == g.Name && r.Direction == "Y"
				select r.Actual).DefaultIfEmpty(0.0).Max();
			pointCollection.Add(new Point(num + num16 / num8 * num5, num15));
			pointCollection2.Add(new Point(num + num17 / num8 * num5, num15));
			((Panel)DriftChartCanvas).Children.Add(new Ellipse
			{
				Width = 4.0,
				Height = 4.0,
				Fill = Brushes.Cyan,
				Margin = new Thickness(num + num16 / num8 * num5 - 2.0, num15 - 2.0, 0.0, 0.0)
			});
			((Panel)DriftChartCanvas).Children.Add(new Ellipse
			{
				Width = 4.0,
				Height = 4.0,
				Fill = Brushes.Orange,
				Margin = new Thickness(num + num17 / num8 * num5 - 2.0, num15 - 2.0, 0.0, 0.0)
			});
		}
		((Panel)DriftChartCanvas).Children.Add(new Polyline
		{
			Points = pointCollection,
			Stroke = Brushes.Cyan,
			StrokeThickness = 2.0
		});
		((Panel)DriftChartCanvas).Children.Add(new Polyline
		{
			Points = pointCollection2,
			Stroke = Brushes.Orange,
			StrokeThickness = 2.0
		});
		H6cjMxcDWTL((Canvas)DriftChartCanvas, num + 10.0, num3 - 35.0, "─ Dr X", 11.0, Colors.Cyan, HorizontalAlignment.Left, bool_2: true);
		H6cjMxcDWTL((Canvas)DriftChartCanvas, num + 55.0, num3 - 35.0, "─ Dr Y", 11.0, Colors.Orange, HorizontalAlignment.Left, bool_2: true);
		H6cjMxcDWTL((Canvas)DriftChartCanvas, num + 105.0, num3 - 35.0, "--- WindLim", 10.0, Colors.White, HorizontalAlignment.Left);
		H6cjMxcDWTL((Canvas)DriftChartCanvas, num + 175.0, num3 - 35.0, "--- EqLim", 10.0, Colors.Yellow, HorizontalAlignment.Left);
	}

	private void LD0jM9o5hTE(Canvas canvas_0, double double_0, double double_1, double double_2, double double_3, Brush brush_0, double double_4, bool bool_2 = false)
	{
		Line line = new Line
		{
			X1 = double_0,
			Y1 = double_1,
			X2 = double_2,
			Y2 = double_3,
			Stroke = brush_0,
			StrokeThickness = double_4
		};
		if (bool_2)
		{
			line.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 3.0 });
		}
		canvas_0.Children.Add(line);
	}

	private void H6cjMxcDWTL(Canvas canvas_0, double double_0, double double_1, string string_0, double double_2, Color color_0, HorizontalAlignment horizontalAlignment_0, bool bool_2 = false)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = double_2,
			Foreground = new SolidColorBrush(color_0),
			FontWeight = ((!bool_2) ? FontWeights.Normal : FontWeights.SemiBold)
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double width = desiredSize.Width;
		desiredSize = textBlock.DesiredSize;
		_ = desiredSize.Height;
		double length = double_0;
		switch (horizontalAlignment_0)
		{
		case HorizontalAlignment.Right:
			length = double_0 - width;
			break;
		case HorizontalAlignment.Center:
			length = double_0 - width / 2.0;
			break;
		}
		Canvas.SetLeft(textBlock, length);
		Canvas.SetTop(textBlock, double_1);
		canvas_0.Children.Add(textBlock);
	}

	private string zaMjMmjQ7YZ(Canvas canvas_0)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		if (canvas_0.ActualWidth == 0.0 || canvas_0.ActualHeight == 0.0)
		{
			return null;
		}
		int num = (int)Math.Ceiling(canvas_0.ActualWidth);
		int num2 = (int)Math.Ceiling(canvas_0.ActualHeight);
		canvas_0.Measure(new Size((double)num, (double)num2));
		canvas_0.Arrange(new Rect(new Size((double)num, (double)num2)));
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(num, num2, 96.0, 96.0, PixelFormats.Pbgra32);
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			drawingContext.DrawRectangle(new SolidColorBrush(Color.FromRgb(39, 45, 60)), null, new Rect(0.0, 0.0, (double)num, (double)num2));
			drawingContext.DrawRectangle(new VisualBrush(canvas_0), null, new Rect(0.0, 0.0, (double)num, (double)num2));
		}
		renderTargetBitmap.Render(drawingVisual);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		string text = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString() + ".png");
		using FileStream stream = new FileStream(text, FileMode.Create);
		pngBitmapEncoder.Save(stream);
		return text;
	}

	private void cOsjMjEhtOO(object sender, RoutedEventArgs e)
	{
		if (HEDjMTLkfY5.IsConnected)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Excel Files (*.xlsx)|*.xlsx|Excel 97-2003 Files (*.xls)|*.xls",
				FileName = "BaoCaoChuyenVi_" + DateTime.Now.ToString("yyyyMMdd_HHmmss")
			};
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			try
			{
				Cursor = Cursors.Wait;
				DisplacementExcelExporter.Export(saveFileDialog.FileName, HEDjMTLkfY5);
				MessageBox.Show("Xuất file báo cáo thành công!", "Xuất Excel", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				if (MessageBox.Show("Bạn có muốn mở file báo cáo vừa thiết lập không?", "Mở file", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
				{
					Process.Start(new ProcessStartInfo
					{
						FileName = saveFileDialog.FileName,
						UseShellExecute = true
					});
				}
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi xuất Excel:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			finally
			{
				Cursor = Cursors.Arrow;
			}
		}
		MessageBox.Show("Vui lòng kết nối và lấy dữ liệu bằng nút Kiểm tra Kết quả trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}


	[CompilerGenerated]
	private void dBNjMN5BE06()
	{
		xe5jMlkEKHV();
		zw8jMMscjg0();
	}

	[CompilerGenerated]
	private void PqGjMcnxWmx(object? sender, EventArgs e)
	{
		HEDjMTLkfY5?.Dispose();
	}

	internal static bool SGH89o6X8jrMLDIdWyKr()
	{
		return s9lV0Z6XWUlLWojhp6eQ == null;
	}
}
