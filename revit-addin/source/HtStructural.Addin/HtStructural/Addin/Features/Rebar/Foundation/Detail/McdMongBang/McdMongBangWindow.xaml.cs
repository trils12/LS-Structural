using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang;

public partial class McdMongBangWindow : BaseWindow, IComponentConnector
{
	private readonly object FDsiyzkVmY8;

	private double mTbiSVxc4CS = 1.0;

	private Point d1diSn1gvts = new Point(0.0, 0.0);

	private bool FwMiSsi8N8c;

	private Point CNAiSHx03IW;

	private static readonly SolidColorBrush cFDiSUpjnUd;

	private static readonly SolidColorBrush RJUiSLXDDrV;

	private readonly DispatcherTimer HI8iSCvmg1b;

	private bool LCUiSi6dVRa;

	internal static object m43u9fQHLA9BOpHA9ZoJ;

	public McdMongBangWindow(McdMongBangViewModel mcdMongBangViewModel_0)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		InitializeComponent();
		FDsiyzkVmY8 = mcdMongBangViewModel_0;
		DataContext = mcdMongBangViewModel_0;
		mcdMongBangViewModel_0.CloseAction = () =>
		{
			Close();
		};
		HI8iSCvmg1b = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(40.0)
		};
		HI8iSCvmg1b.Tick += (object? sender, EventArgs e) =>
		{
			HI8iSCvmg1b.Stop();
			A4YiyuVKp8I();
		};
		if (((McdMongBangViewModel)FDsiyzkVmY8).ManualItems != null)
		{
			((McdMongBangViewModel)FDsiyzkVmY8).ManualItems.CollectionChanged += MbxiyW9hQTl;
			foreach (McdMongBangViewModel.kubtUXRSipcY7DW2HyYo manualItem in ((McdMongBangViewModel)FDsiyzkVmY8).ManualItems)
			{
				manualItem.PropertyChanged += Yhniy86yoLq;
			}
		}
		((ObservableObject)FDsiyzkVmY8).PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "IsUseManualGeometry")
			{
				ODWiy5ovvcy();
			}
		};
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			ODWiy5ovvcy();
		};
	}

	private void MbxiyW9hQTl(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (McdMongBangViewModel.kubtUXRSipcY7DW2HyYo newItem in e.NewItems)
			{
				newItem.PropertyChanged += Yhniy86yoLq;
			}
		}
		if (e.OldItems != null)
		{
			foreach (McdMongBangViewModel.kubtUXRSipcY7DW2HyYo oldItem in e.OldItems)
			{
				oldItem.PropertyChanged -= Yhniy86yoLq;
			}
		}
		ODWiy5ovvcy();
	}

	private void Yhniy86yoLq(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsOnlyTagMid" || e.PropertyName == "IsNoTag" || e.PropertyName == "IsSecLeft" || e.PropertyName == "IsSecMid" || e.PropertyName == "IsSecRight" || e.PropertyName == "ValueMM")
		{
			ODWiy5ovvcy();
		}
	}

	private void ODWiy5ovvcy()
	{
		if (!HI8iSCvmg1b.IsEnabled)
		{
			HI8iSCvmg1b.Start();
		}
	}

	private void A4YiyuVKp8I()
	{
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
		if (BeamElevationCanvas == null)
		{
			return;
		}
		((Panel)BeamElevationCanvas).Children.Clear();
		ObservableCollection<McdMongBangViewModel.kubtUXRSipcY7DW2HyYo> observableCollection = ((McdMongBangViewModel)FDsiyzkVmY8)?.ManualItems;
		Size desiredSize;
		if (observableCollection != null && observableCollection.Count != 0)
		{
			double num = observableCollection.Sum((McdMongBangViewModel.kubtUXRSipcY7DW2HyYo x) => x.ValueMM);
			if (!(num > 0.0))
			{
				num = 10000.0;
			}
			double num2 = 700.0;
			int value = Enumerable.Count(observableCollection, (McdMongBangViewModel.kubtUXRSipcY7DW2HyYo x) => x.Type == McdMongBangViewModel.ManualGeometryType.Support);
			int value2 = Enumerable.Count(observableCollection, (McdMongBangViewModel.kubtUXRSipcY7DW2HyYo x) => x.Type == McdMongBangViewModel.ManualGeometryType.Span);
			int value3 = observableCollection.Where((McdMongBangViewModel.kubtUXRSipcY7DW2HyYo x) => x.Type == McdMongBangViewModel.ManualGeometryType.Span).Sum((McdMongBangViewModel.kubtUXRSipcY7DW2HyYo x) => x.ActiveSectionCount);
			if (TxtTotalCount != null)
			{
				TxtTotalCount.Text = $"Tổng: {value} Gối, {value2} Nhịp | Tạo {value3} Mặt cắt";
			}
			double num3 = ((((FrameworkElement)BeamElevationCanvas).ActualWidth <= 0.0) ? 700.0 : ((FrameworkElement)BeamElevationCanvas).ActualWidth);
			double num4 = ((((FrameworkElement)BeamElevationCanvas).ActualHeight <= 0.0) ? 240.0 : ((FrameworkElement)BeamElevationCanvas).ActualHeight);
			double num5 = Math.Max(num3 - 70.0, 80.0);
			double num6 = Math.Max(num4 - 120.0, 50.0);
			double val = num5 / num;
			double val2 = num6 / (num2 + 300.0);
			double num7 = Math.Min(val, val2) * mTbiSVxc4CS;
			double num8 = num * num7;
			double num9 = num2 * num7;
			double num10 = (num3 - num8) / 2.0 + d1diSn1gvts.X;
			double num11 = (num4 + num9) / 2.0 + d1diSn1gvts.Y - 15.0;
			double num12 = num11 + 22.0;
			Rectangle element = new Rectangle
			{
				Width = num8,
				Height = num9,
				Fill = new SolidColorBrush(Color.FromRgb(22, 32, 50)),
				Stroke = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
				StrokeThickness = 1.5
			};
			Canvas.SetLeft(element, num10);
			Canvas.SetTop(element, num11 - num9);
			((Panel)BeamElevationCanvas).Children.Add(element);
			double num13 = num10;
			int num14 = 1;
			int num15 = 1;
			int int_ = 1;
			foreach (McdMongBangViewModel.kubtUXRSipcY7DW2HyYo item in observableCollection)
			{
				double num16 = item.ValueMM * num7;
				double num17 = num13 + num16 / 2.0;
				if (item.Type == McdMongBangViewModel.ManualGeometryType.Support)
				{
					double num18 = Math.Max(35.0, 360.0 * num7);
					double num19 = num11 - num9 - num18;
					Rectangle element2 = new Rectangle
					{
						Width = num16,
						Height = num18,
						Fill = new SolidColorBrush(Color.FromRgb(30, 41, 59)),
						Stroke = new SolidColorBrush(Color.FromRgb(2, 132, 199)),
						StrokeThickness = 1.5
					};
					Canvas.SetLeft(element2, num13);
					Canvas.SetTop(element2, num19);
					((Panel)BeamElevationCanvas).Children.Add(element2);
					Line element3 = new Line
					{
						X1 = num17,
						Y1 = num19 - 18.0,
						X2 = num17,
						Y2 = num11,
						Stroke = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
						StrokeThickness = 1.0,
						StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
					};
					((Panel)BeamElevationCanvas).Children.Add(element3);
					double num20 = 9.0;
					Ellipse element4 = new Ellipse
					{
						Width = 18.0,
						Height = 18.0,
						Fill = new SolidColorBrush(Color.FromRgb(2, 132, 199))
					};
					Canvas.SetLeft(element4, num17 - num20);
					Canvas.SetTop(element4, num19 - 20.0 - num20);
					((Panel)BeamElevationCanvas).Children.Add(element4);
					TextBlock textBlock = new TextBlock
					{
						Text = $"G{num14}",
						FontSize = 9.5,
						FontWeight = FontWeights.Bold,
						Foreground = Brushes.White,
						TextAlignment = TextAlignment.Center
					};
					textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
					desiredSize = textBlock.DesiredSize;
					Canvas.SetLeft(textBlock, num17 - desiredSize.Width / 2.0);
					double num21 = num19 - 20.0;
					desiredSize = textBlock.DesiredSize;
					Canvas.SetTop(textBlock, num21 - desiredSize.Height / 2.0);
					((Panel)BeamElevationCanvas).Children.Add(textBlock);
					d2oiyOc6WLg(num13 + num16 - 8.0, num19 + 2.0, item);
					GLtiy1HYLm5(num13, num13 + num16, num12, item.ValueMM.ToString("F0"));
					num14++;
				}
				else
				{
					double num22 = num11 - num9;
					TextBlock textBlock2 = new TextBlock
					{
						Text = $"N{num15}",
						FontSize = 10.0,
						FontWeight = FontWeights.Bold,
						Foreground = ((!item.IsNoTag) ? new SolidColorBrush(Color.FromRgb(56, 189, 248)) : new SolidColorBrush(Color.FromRgb(148, 163, 184)))
					};
					textBlock2.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
					desiredSize = textBlock2.DesiredSize;
					Canvas.SetLeft(textBlock2, num17 - desiredSize.Width / 2.0);
					double num23 = num22 - 35.0;
					desiredSize = textBlock2.DesiredSize;
					Canvas.SetTop(textBlock2, num23 - desiredSize.Height / 2.0);
					((Panel)BeamElevationCanvas).Children.Add(textBlock2);
					if (!item.IsNoTag)
					{
						if (item.IsOnlyTagMid)
						{
							Rectangle element5 = new Rectangle
							{
								Width = num16,
								Height = num9,
								Fill = new SolidColorBrush(Color.FromArgb(38, 245, 158, 11))
							};
							Canvas.SetLeft(element5, num13);
							Canvas.SetTop(element5, num22);
							((Panel)BeamElevationCanvas).Children.Add(element5);
						}
					}
					else
					{
						Rectangle element6 = new Rectangle
						{
							Width = num16,
							Height = num9,
							Fill = new SolidColorBrush(Color.FromArgb(38, 239, 68, 68))
						};
						Canvas.SetLeft(element6, num13);
						Canvas.SetTop(element6, num22);
						((Panel)BeamElevationCanvas).Children.Add(element6);
						Line element7 = new Line
						{
							X1 = num13,
							Y1 = num22,
							X2 = num13 + num16,
							Y2 = num11,
							Stroke = new SolidColorBrush(Color.FromArgb(90, 239, 68, 68)),
							StrokeThickness = 1.0
						};
						((Panel)BeamElevationCanvas).Children.Add(element7);
					}
					d2oiyOc6WLg(num13 + 6.0, num11 - 16.0, item);
					wSoiyqZTddy(num13 + num16 * 0.25, num22, item.IsSecLeft, ref int_, item, "Left");
					wSoiyqZTddy(num13 + num16 * 0.5, num22, item.IsSecMid, ref int_, item, "Mid");
					wSoiyqZTddy(num13 + num16 * 0.75, num22, item.IsSecRight, ref int_, item, "Right");
					woBiyalwl58(num13, num11 - num9 / 2.0, num16, item);
					GLtiy1HYLm5(num13, num13 + num16, num12, item.ValueMM.ToString("F0"));
					num15++;
				}
				num13 += num16;
			}
			iPjiy7og5y7(num10, num12);
			iPjiy7og5y7(num10 + num8, num12);
		}
		else
		{
			TextBlock textBlock3 = new TextBlock
			{
				Text = "Chua co du lieu goi - nhip. Vui long bam 'Pick Tuan tu' hoac loc goi.",
				Foreground = cFDiSUpjnUd,
				FontSize = 11.0,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			textBlock3.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			double actualWidth = ((FrameworkElement)BeamElevationCanvas).ActualWidth;
			desiredSize = textBlock3.DesiredSize;
			Canvas.SetLeft(textBlock3, Math.Max(10.0, (actualWidth - desiredSize.Width) / 2.0));
			double actualHeight = ((FrameworkElement)BeamElevationCanvas).ActualHeight;
			desiredSize = textBlock3.DesiredSize;
			Canvas.SetTop(textBlock3, Math.Max(10.0, (actualHeight - desiredSize.Height) / 2.0));
			((Panel)BeamElevationCanvas).Children.Add(textBlock3);
		}
	}

	private void GLtiy1HYLm5(double double_1, double double_2, double double_3, string string_0)
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		if (Math.Abs(double_2 - double_1) >= 2.0)
		{
			Line element = new Line
			{
				X1 = double_1,
				Y1 = double_3,
				X2 = double_2,
				Y2 = double_3,
				Stroke = cFDiSUpjnUd,
				StrokeThickness = 1.0
			};
			((Panel)BeamElevationCanvas).Children.Add(element);
			iPjiy7og5y7(double_1, double_3);
			iPjiy7og5y7(double_2, double_3);
			Line element2 = new Line
			{
				X1 = double_1,
				Y1 = double_3 - 18.0,
				X2 = double_1,
				Y2 = double_3 + 3.0,
				Stroke = RJUiSLXDDrV,
				StrokeThickness = 0.75
			};
			((Panel)BeamElevationCanvas).Children.Add(element2);
			TextBlock textBlock = new TextBlock
			{
				Text = string_0,
				FontSize = 9.5,
				Foreground = cFDiSUpjnUd,
				TextAlignment = TextAlignment.Center
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			double num = (double_1 + double_2) / 2.0;
			Size desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, num - desiredSize.Width / 2.0);
			double num2 = double_3 - 2.0;
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, num2 - desiredSize.Height);
			((Panel)BeamElevationCanvas).Children.Add(textBlock);
		}
	}

	private void iPjiy7og5y7(double double_1, double double_2)
	{
		double num = 2.0;
		Line element = new Line
		{
			X1 = double_1 - num,
			Y1 = double_2 + num,
			X2 = double_1 + num,
			Y2 = double_2 - num,
			Stroke = cFDiSUpjnUd,
			StrokeThickness = 1.0
		};
		((Panel)BeamElevationCanvas).Children.Add(element);
	}

	private void d2oiyOc6WLg(double double_1, double double_2, McdMongBangViewModel.kubtUXRSipcY7DW2HyYo kubtUXRSipcY7DW2HyYo_0)
	{
		Border border = new Border
		{
			Width = 14.0,
			Height = 14.0,
			CornerRadius = new CornerRadius(7.0),
			Background = new SolidColorBrush(Color.FromRgb(225, 29, 72)),
			Cursor = Cursors.Hand,
			ToolTip = "Xoa muc nay"
		};
		TextBlock child = new TextBlock
		{
			Text = "×",
			FontSize = 9.0,
			FontWeight = FontWeights.Bold,
			Foreground = Brushes.White,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, -1.0, 0.0, 0.0)
		};
		border.Child = child;
		border.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
		{
			e.Handled = true;
			((McdMongBangViewModel)FDsiyzkVmY8).ManualItems?.Remove(kubtUXRSipcY7DW2HyYo_0);
			ODWiy5ovvcy();
		};
		Canvas.SetLeft(border, double_1);
		Canvas.SetTop(border, double_2);
		((Panel)BeamElevationCanvas).Children.Add(border);
	}

	private void wSoiyqZTddy(double double_1, double double_2, bool bool_3, ref int int_0, McdMongBangViewModel.kubtUXRSipcY7DW2HyYo kubtUXRSipcY7DW2HyYo_0, string string_0)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		int int_1 = int_0;
		Line element = new Line
		{
			X1 = double_1,
			Y1 = double_2 - 6.0,
			X2 = double_1,
			Y2 = double_2,
			Stroke = (bool_3 ? new SolidColorBrush(Color.FromRgb(245, 158, 11)) : new SolidColorBrush(Color.FromArgb(80, 100, 116, 139))),
			StrokeThickness = (bool_3 ? 1.5 : 1.0)
		};
		((Panel)BeamElevationCanvas).Children.Add(element);
		if (bool_3)
		{
			Polygon element2 = new Polygon
			{
				Points = new PointCollection
				{
					new Point(double_1, double_2 - 6.0),
					new Point(double_1 + 4.5, double_2 - 3.0),
					new Point(double_1, double_2)
				},
				Fill = new SolidColorBrush(Color.FromRgb(245, 158, 11))
			};
			((Panel)BeamElevationCanvas).Children.Add(element2);
		}
		ajxiygLwRN0(double_1, double_2 - 21.0, int_1, bool_3, kubtUXRSipcY7DW2HyYo_0, string_0);
		if (bool_3)
		{
			int_0++;
		}
	}

	private void ajxiygLwRN0(double double_1, double double_2, int int_0, bool bool_3, McdMongBangViewModel.kubtUXRSipcY7DW2HyYo kubtUXRSipcY7DW2HyYo_0, string string_0)
	{
		Border border = new Border
		{
			Width = 17.0,
			Height = 17.0,
			CornerRadius = new CornerRadius(8.5),
			Cursor = Cursors.Hand,
			BorderThickness = new Thickness(1.0)
		};
		if (!bool_3)
		{
			border.Background = new SolidColorBrush(Color.FromArgb(230, 30, 41, 59));
			border.BorderBrush = new SolidColorBrush(Color.FromRgb(51, 65, 85));
			border.ToolTip = "Vết cắt (Đang TẮT - Bấm để BẬT LẠI)";
			TextBlock child = new TextBlock
			{
				Text = "×",
				FontSize = 8.5,
				FontWeight = FontWeights.Bold,
				Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139)),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(0.0, -1.0, 0.0, 0.0)
			};
			border.Child = child;
		}
		else
		{
			border.Background = new SolidColorBrush(Color.FromRgb(245, 158, 11));
			border.BorderBrush = new SolidColorBrush(Color.FromRgb(252, 211, 77));
			border.ToolTip = $"Mặt cắt {int_0}-{int_0} (Đang BẬT - Bấm để BỎ MẶT CẮT NÀY)";
			TextBlock child2 = new TextBlock
			{
				Text = int_0.ToString(),
				FontSize = 8.5,
				FontWeight = FontWeights.Bold,
				Foreground = new SolidColorBrush(Color.FromRgb(15, 23, 42)),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(0.0, -1.0, 0.0, 0.0)
			};
			border.Child = child2;
		}
		border.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
		{
			e.Handled = true;
			if (string_0 == "Left")
			{
				kubtUXRSipcY7DW2HyYo_0.IsSecLeft = !kubtUXRSipcY7DW2HyYo_0.IsSecLeft;
			}
			else if (string_0 == "Mid")
			{
				kubtUXRSipcY7DW2HyYo_0.IsSecMid = !kubtUXRSipcY7DW2HyYo_0.IsSecMid;
			}
			else if (string_0 == "Right")
			{
				kubtUXRSipcY7DW2HyYo_0.IsSecRight = !kubtUXRSipcY7DW2HyYo_0.IsSecRight;
			}
			ODWiy5ovvcy();
		};
		Canvas.SetLeft(border, double_1 - 8.5);
		Canvas.SetTop(border, double_2);
		((Panel)BeamElevationCanvas).Children.Add(border);
	}

	private void woBiyalwl58(double double_1, double double_2, double double_3, McdMongBangViewModel.kubtUXRSipcY7DW2HyYo kubtUXRSipcY7DW2HyYo_0)
	{
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		if (!(double_3 >= 24.0))
		{
			return;
		}
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Vertical,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 0.0, 2.0)
		};
		CheckBox qq1RSkoJ6dq = new CheckBox
		{
			IsChecked = kubtUXRSipcY7DW2HyYo_0.IsOnlyTagMid,
			Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
			ToolTip = "Chi dat 1 hang tag o giua nhip (tranh de goi)"
		};
		TextBlock content = new TextBlock
		{
			Text = "Chỉ Mid",
			FontSize = 8.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = ((!kubtUXRSipcY7DW2HyYo_0.IsOnlyTagMid) ? new SolidColorBrush(Color.FromRgb(203, 213, 225)) : new SolidColorBrush(Color.FromRgb(253, 230, 138)))
		};
		qq1RSkoJ6dq.Content = content;
		qq1RSkoJ6dq.Click += (object sender, RoutedEventArgs e) =>
		{
			kubtUXRSipcY7DW2HyYo_0.IsOnlyTagMid = qq1RSkoJ6dq.IsChecked == true;
			if (kubtUXRSipcY7DW2HyYo_0.IsOnlyTagMid && kubtUXRSipcY7DW2HyYo_0.IsNoTag)
			{
				kubtUXRSipcY7DW2HyYo_0.IsNoTag = false;
			}
			ODWiy5ovvcy();
		};
		stackPanel2.Children.Add(qq1RSkoJ6dq);
		CheckBox ERkRSFTJGtY = new CheckBox
		{
			IsChecked = kubtUXRSipcY7DW2HyYo_0.IsNoTag,
			Margin = new Thickness(0.0, 0.0, 0.0, 0.0),
			ToolTip = "Bo qua khong tag thep nhip nay (nhip qua ngan)"
		};
		TextBlock content2 = new TextBlock
		{
			Text = "Bỏ Tag",
			FontSize = 8.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = ((!kubtUXRSipcY7DW2HyYo_0.IsNoTag) ? new SolidColorBrush(Color.FromRgb(148, 163, 184)) : new SolidColorBrush(Color.FromRgb(252, 165, 165)))
		};
		ERkRSFTJGtY.Content = content2;
		ERkRSFTJGtY.Click += (object sender, RoutedEventArgs e) =>
		{
			kubtUXRSipcY7DW2HyYo_0.IsNoTag = ERkRSFTJGtY.IsChecked == true;
			if (kubtUXRSipcY7DW2HyYo_0.IsNoTag && kubtUXRSipcY7DW2HyYo_0.IsOnlyTagMid)
			{
				kubtUXRSipcY7DW2HyYo_0.IsOnlyTagMid = false;
			}
			ODWiy5ovvcy();
		};
		stackPanel2.Children.Add(ERkRSFTJGtY);
		stackPanel.Children.Add(stackPanel2);
		Border element = new Border
		{
			Height = 1.0,
			Background = new SolidColorBrush(Color.FromRgb(30, 41, 59)),
			Margin = new Thickness(-2.0, 1.0, -2.0, 2.0)
		};
		stackPanel.Children.Add(element);
		StackPanel stackPanel3 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		TextBlock element2 = new TextBlock
		{
			Text = "MCN:",
			FontSize = 8.0,
			FontWeight = FontWeights.Bold,
			Foreground = new SolidColorBrush(Color.FromRgb(251, 191, 36)),
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 3.0, 0.0)
		};
		stackPanel3.Children.Add(element2);
		int num = (kubtUXRSipcY7DW2HyYo_0.IsSecLeft ? 1 : 0) + (kubtUXRSipcY7DW2HyYo_0.IsSecMid ? 1 : 0) + (kubtUXRSipcY7DW2HyYo_0.IsSecRight ? 1 : 0);
		bool bool_ = num == 3;
		bool bool_2 = num == 1 && kubtUXRSipcY7DW2HyYo_0.IsSecMid;
		bool bool_3 = num == 0;
		stackPanel3.Children.Add(QfDiyKJ5aqW("3", "Tạo đủ 3 mặt cắt (Trái, Giữa, Phải)", bool_, () =>
		{
			kubtUXRSipcY7DW2HyYo_0.dktRSeAl6Eq(3);
			ODWiy5ovvcy();
		}));
		stackPanel3.Children.Add(QfDiyKJ5aqW("Mid", "Chỉ tạo 1 mặt cắt ở giữa nhịp", bool_2, () =>
		{
			kubtUXRSipcY7DW2HyYo_0.dktRSeAl6Eq(1);
			ODWiy5ovvcy();
		}));
		stackPanel3.Children.Add(QfDiyKJ5aqW("Bỏ", "Bỏ qua toàn bộ mặt cắt ở nhịp này", bool_3, () =>
		{
			kubtUXRSipcY7DW2HyYo_0.dktRSeAl6Eq(0);
			ODWiy5ovvcy();
		}));
		stackPanel.Children.Add(stackPanel3);
		Border border = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(235, 10, 14, 26)),
			BorderBrush = new SolidColorBrush(Color.FromRgb(51, 65, 85)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(3.0),
			Padding = new Thickness(4.0, 2.0, 4.0, 2.0),
			Child = stackPanel
		};
		border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		double num2 = double_1 + double_3 / 2.0;
		Size desiredSize = border.DesiredSize;
		Canvas.SetLeft(border, num2 - desiredSize.Width / 2.0);
		desiredSize = border.DesiredSize;
		Canvas.SetTop(border, double_2 - desiredSize.Height / 2.0);
		((Panel)BeamElevationCanvas).Children.Add(border);
	}

	private Border QfDiyKJ5aqW(string string_0, string string_1, bool bool_3, Action action_1)
	{
		Border border = new Border
		{
			Height = 14.0,
			CornerRadius = new CornerRadius(2.0),
			Margin = new Thickness(1.0, 0.0, 1.0, 0.0),
			Padding = new Thickness(3.0, 0.0, 3.0, 0.0),
			Cursor = Cursors.Hand,
			ToolTip = string_1
		};
		if (bool_3)
		{
			border.Background = new SolidColorBrush(Color.FromRgb(245, 158, 11));
			border.BorderBrush = new SolidColorBrush(Color.FromRgb(252, 211, 77));
			border.BorderThickness = new Thickness(0.5);
		}
		else
		{
			border.Background = new SolidColorBrush(Color.FromRgb(30, 41, 59));
			border.BorderBrush = new SolidColorBrush(Color.FromRgb(51, 65, 85));
			border.BorderThickness = new Thickness(0.5);
		}
		TextBlock child = new TextBlock
		{
			Text = string_0,
			FontSize = 7.5,
			FontWeight = ((!bool_3) ? FontWeights.Normal : FontWeights.Bold),
			Foreground = ((!bool_3) ? new SolidColorBrush(Color.FromRgb(148, 163, 184)) : new SolidColorBrush(Color.FromRgb(15, 23, 42))),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, -1.0, 0.0, 0.0)
		};
		border.Child = child;
		border.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
		{
			e.Handled = true;
			action_1?.Invoke();
		};
		return border;
	}

	private void pn3iyE0SR2A(object sender, RoutedEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		mTbiSVxc4CS = 1.0;
		d1diSn1gvts = new Point(0.0, 0.0);
		A4YiyuVKp8I();
	}

	private void GaViy4MtM4C(object sender, SizeChangedEventArgs e)
	{
		ODWiy5ovvcy();
	}

	private void HqeiyojZAck(object sender, MouseWheelEventArgs e)
	{
		double num = ((e.Delta <= 0) ? 0.89 : 1.12);
		mTbiSVxc4CS = Math.Max(0.4, Math.Min(mTbiSVxc4CS * num, 5.0));
		A4YiyuVKp8I();
	}

	private void w28iykVtG1R(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		FwMiSsi8N8c = true;
		CNAiSHx03IW = e.GetPosition((IInputElement)BeamElevationCanvas);
		((UIElement)BeamElevationCanvas).CaptureMouse();
	}

	private void MLMiyARfDEu(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (FwMiSsi8N8c)
		{
			Point position = e.GetPosition((IInputElement)BeamElevationCanvas);
			ref Point reference = ref d1diSn1gvts;
			reference.X += position.X - CNAiSHx03IW.X;
			ref Point reference2 = ref d1diSn1gvts;
			reference2.Y += position.Y - CNAiSHx03IW.Y;
			CNAiSHx03IW = position;
			A4YiyuVKp8I();
		}
	}

	private void Wt9iyFOxRi2(object sender, MouseButtonEventArgs e)
	{
		if (FwMiSsi8N8c)
		{
			FwMiSsi8N8c = false;
			((UIElement)BeamElevationCanvas).ReleaseMouseCapture();
		}
	}


	static McdMongBangWindow()
	{
		cFDiSUpjnUd = new SolidColorBrush(Color.FromRgb(148, 163, 184));
		RJUiSLXDDrV = new SolidColorBrush(Color.FromArgb(75, 148, 163, 184));
	}

	[CompilerGenerated]
	private void enriyYfDkAn()
	{
		Close();
	}

	[CompilerGenerated]
	private void jZ1iydTN27S(object? sender, EventArgs e)
	{
		HI8iSCvmg1b.Stop();
		A4YiyuVKp8I();
	}

	[CompilerGenerated]
	private void E3yiypcE0KE(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsUseManualGeometry")
		{
			ODWiy5ovvcy();
		}
	}

	[CompilerGenerated]
	private void bYIiytKX6qh(object sender, RoutedEventArgs e)
	{
		ODWiy5ovvcy();
	}

	internal static bool e3eWNVQHCLsVc316MER6()
	{
		return m43u9fQHLA9BOpHA9ZoJ == null;
	}
}
