using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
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
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon;

public partial class TinhMongDonWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public double sw6DSgqhpw4;

		public double AKJDSa8P4hd;

		public double hy6DSKtMA3j;

		public double j5XDSE87XxP;

		public double KwpDS431ArC;

		private static _003C_003Ec__DisplayClass5_0 R67XwWf5jY0ARKOFN6QY;

		internal double tS2DSO5pYrV(double x)
		{
			return (x - sw6DSgqhpw4) * AKJDSa8P4hd + hy6DSKtMA3j;
		}

		internal double QfUDSqkWMU5(double y)
		{
			return (j5XDSE87XxP - y) * AKJDSa8P4hd + KwpDS431ArC;
		}

		internal static bool qWUlPOf5NKUFRSJekd8l()
		{
			return R67XwWf5jY0ARKOFN6QY == null;
		}
	}

	private TinhMongDonViewModel uuD95XsApae;

	private Point TnC9504SySl;

	private bool jGF952kujSY;

	private bool GJO95I6A83b;

	private static object gEgYih6VWPQjsn23Q5UZ;

	public TinhMongDonWindow(TinhMongDonViewModel tinhMongDonViewModel_1)
	{
		InitializeComponent();
		uuD95XsApae = tinhMongDonViewModel_1;
		DataContext = uuD95XsApae;
		TinhMongDonViewModel tinhMongDonViewModel2 = uuD95XsApae;
		tinhMongDonViewModel2.OnDataLoaded = (Action)Delegate.Combine(tinhMongDonViewModel2.OnDataLoaded, new Action(IbM95PA7KgL));
		TinhMongDonViewModel tinhMongDonViewModel3 = uuD95XsApae;
		tinhMongDonViewModel3.OnDataLoaded = (Action)Delegate.Combine(tinhMongDonViewModel3.OnDataLoaded, new Action(BuE95weXV0j));
		TinhMongDonViewModel tinhMongDonViewModel4 = uuD95XsApae;
		tinhMongDonViewModel4.OnCalculationDone = (Action<string>)Delegate.Combine(tinhMongDonViewModel4.OnCalculationDone, (Action<string>)((string string_0) =>
		{
			((Selector)MainTabControl).SelectedIndex = 1;
			BuE95weXV0j();
		}));
		TinhMongDonViewModel tinhMongDonViewModel5 = uuD95XsApae;
		tinhMongDonViewModel5.OnCanvasSettingsChanged = (Action)Delegate.Combine(tinhMongDonViewModel5.OnCanvasSettingsChanged, new Action(IbM95PA7KgL));
		((FrameworkElement)FoundationCanvas).SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			IbM95PA7KgL();
		};
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			IbM95PA7KgL();
			BuE95weXV0j();
		};
	}

	private void sVJ95Zj5JW8(object sender, RoutedEventArgs e)
	{
		if (uuD95XsApae != null)
		{
			uuD95XsApae.O3D98Ue75Em();
		}
	}

	private void IbM95PA7KgL()
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals33 = new _003C_003Ec__DisplayClass5_0();
		((Panel)FoundationCanvas).Children.Clear();
		double actualWidth = ((FrameworkElement)FoundationCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)FoundationCanvas).ActualHeight;
		if (!(actualWidth > 0.0) || actualHeight <= 0.0 || uuD95XsApae == null)
		{
			return;
		}
		List<double> gridXs = uuD95XsApae.GridXs;
		List<double> gridYs = uuD95XsApae.GridYs;
		CS_0024_003C_003E8__locals33.sw6DSgqhpw4 = -5.0;
		double num = 5.0;
		double num2 = -5.0;
		CS_0024_003C_003E8__locals33.j5XDSE87XxP = 5.0;
		if (gridXs.Count > 0 && gridYs.Count > 0)
		{
			CS_0024_003C_003E8__locals33.sw6DSgqhpw4 = gridXs.Min() - 2.0;
			num = gridXs.Max() + 2.0;
			num2 = gridYs.Min() - 2.0;
			CS_0024_003C_003E8__locals33.j5XDSE87XxP = gridYs.Max() + 2.0;
		}
		bool flag = uuD95XsApae.SelectedJointName != "Chưa chọn Point" && !string.IsNullOrEmpty(uuD95XsApae.SelectedJointName);
		if (!uuD95XsApae.ShowAllFootingsOnPlan || uuD95XsApae.BatchResults == null || uuD95XsApae.BatchResults.Count <= 0)
		{
			if (flag)
			{
				double selectedJointX = uuD95XsApae.SelectedJointX;
				double selectedJointY = uuD95XsApae.SelectedJointY;
				double num3 = uuD95XsApae.Config.Lx_mm / 1000.0 / 2.0;
				double num4 = uuD95XsApae.Config.Ly_mm / 1000.0 / 2.0;
				CS_0024_003C_003E8__locals33.sw6DSgqhpw4 = Math.Min(CS_0024_003C_003E8__locals33.sw6DSgqhpw4, selectedJointX - num3 - 2.0);
				num = Math.Max(num, selectedJointX + num3 + 2.0);
				num2 = Math.Min(num2, selectedJointY - num4 - 2.0);
				CS_0024_003C_003E8__locals33.j5XDSE87XxP = Math.Max(CS_0024_003C_003E8__locals33.j5XDSE87XxP, selectedJointY + num4 + 2.0);
			}
		}
		else
		{
			foreach (BatchFootingRow item5 in (from r in uuD95XsApae.BatchResults
				group r by r.Point into g
				select g.First()).ToList())
			{
				if (uuD95XsApae.NodeCoordinates != null && uuD95XsApae.NodeCoordinates.TryGetValue(item5.Point, out var value))
				{
					double item = value.Item1;
					double item2 = value.Item2;
					double num5 = item5.Bx_m / 2.0;
					double num6 = item5.By_m / 2.0;
					CS_0024_003C_003E8__locals33.sw6DSgqhpw4 = Math.Min(CS_0024_003C_003E8__locals33.sw6DSgqhpw4, item - num5 - 2.0);
					num = Math.Max(num, item + num5 + 2.0);
					num2 = Math.Min(num2, item2 - num6 - 2.0);
					CS_0024_003C_003E8__locals33.j5XDSE87XxP = Math.Max(CS_0024_003C_003E8__locals33.j5XDSE87XxP, item2 + num6 + 2.0);
				}
			}
		}
		double num7 = num - CS_0024_003C_003E8__locals33.sw6DSgqhpw4;
		double num8 = CS_0024_003C_003E8__locals33.j5XDSE87XxP - num2;
		if (!(num7 > 0.0))
		{
			num7 = 10.0;
		}
		if (!(num8 > 0.0))
		{
			num8 = 10.0;
		}
		double num9 = 50.0;
		double num10 = actualWidth - 100.0;
		double num11 = actualHeight - 100.0;
		if (num10 <= 0.0 || num11 <= 0.0)
		{
			return;
		}
		CS_0024_003C_003E8__locals33.AKJDSa8P4hd = Math.Min(num10 / num7, num11 / num8);
		CS_0024_003C_003E8__locals33.hy6DSKtMA3j = (num10 - num7 * CS_0024_003C_003E8__locals33.AKJDSa8P4hd) / 2.0 + num9;
		CS_0024_003C_003E8__locals33.KwpDS431ArC = (num11 - num8 * CS_0024_003C_003E8__locals33.AKJDSa8P4hd) / 2.0 + num9;
		Color color = Color.FromArgb(60, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		for (int num12 = 0; num12 < gridXs.Count; num12++)
		{
			double num13 = CS_0024_003C_003E8__locals33.tS2DSO5pYrV(gridXs[num12]);
			string text = ((uuD95XsApae.GridXNames == null || num12 >= uuD95XsApae.GridXNames.Count) ? "" : uuD95XsApae.GridXNames[num12]);
			Line element = new Line
			{
				X1 = num13,
				Y1 = num9 / 2.0,
				X2 = num13,
				Y2 = actualHeight - num9 / 2.0,
				Stroke = new SolidColorBrush(color),
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 10.0, 5.0 }
			};
			((Panel)FoundationCanvas).Children.Add(element);
			TextBlock element2 = new TextBlock
			{
				Text = text,
				Foreground = Brushes.White,
				FontSize = 12.0
			};
			Canvas.SetLeft(element2, num13 - 5.0);
			Canvas.SetTop(element2, actualHeight - num9 / 2.0 + 5.0);
			((Panel)FoundationCanvas).Children.Add(element2);
		}
		for (int num14 = 0; num14 < gridYs.Count; num14++)
		{
			double num15 = CS_0024_003C_003E8__locals33.QfUDSqkWMU5(gridYs[num14]);
			string text2 = ((uuD95XsApae.GridYNames != null && num14 < uuD95XsApae.GridYNames.Count) ? uuD95XsApae.GridYNames[num14] : "");
			Line element3 = new Line
			{
				X1 = num9 / 2.0,
				Y1 = num15,
				X2 = actualWidth - num9 / 2.0,
				Y2 = num15,
				Stroke = new SolidColorBrush(color),
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 10.0, 5.0 }
			};
			((Panel)FoundationCanvas).Children.Add(element3);
			TextBlock element4 = new TextBlock
			{
				Text = text2,
				Foreground = Brushes.White,
				FontSize = 12.0
			};
			Canvas.SetLeft(element4, num9 / 2.0 - 20.0);
			Canvas.SetTop(element4, num15 - 8.0);
			((Panel)FoundationCanvas).Children.Add(element4);
		}
		if (!uuD95XsApae.ShowAllFootingsOnPlan || uuD95XsApae.BatchResults == null || uuD95XsApae.BatchResults.Count <= 0)
		{
			if (flag)
			{
				double selectedJointX2 = uuD95XsApae.SelectedJointX;
				double selectedJointY2 = uuD95XsApae.SelectedJointY;
				double double_ = uuD95XsApae.Config.Lx_mm / 1000.0;
				double double_2 = uuD95XsApae.Config.Ly_mm / 1000.0;
				double double_3 = uuD95XsApae.Config.bc_mm / 1000.0;
				S5w95RtKrvd((Canvas)FoundationCanvas, selectedJointX2, selectedJointY2, double_, double_2, double_3, "Selected", bool_3: true, (double x) => (x - CS_0024_003C_003E8__locals33.sw6DSgqhpw4) * CS_0024_003C_003E8__locals33.AKJDSa8P4hd + CS_0024_003C_003E8__locals33.hy6DSKtMA3j, (double y) => (CS_0024_003C_003E8__locals33.j5XDSE87XxP - y) * CS_0024_003C_003E8__locals33.AKJDSa8P4hd + CS_0024_003C_003E8__locals33.KwpDS431ArC, uuD95XsApae.ShowFootingNameOnPlan, uuD95XsApae.ShowFootingDimOnPlan, bool_6: false, bool_7: false, bool_8: false, null);
			}
			return;
		}
		foreach (BatchFootingRow item6 in (from r in uuD95XsApae.BatchResults
			group r by r.Point).Select((IGrouping<string, BatchFootingRow> g) =>
		{
			BatchFootingRow batchFootingRow = g.First();
			return new BatchFootingRow
			{
				Point = g.Key,
				TenMong = batchFootingRow.TenMong,
				Bx_m = batchFootingRow.Bx_m,
				By_m = batchFootingRow.By_m,
				Cx_m = batchFootingRow.Cx_m,
				Cy_m = batchFootingRow.Cy_m,
				IsPass = g.All((BatchFootingRow x) => x.IsPass),
				FullResult = new FootingResult
				{
					pmin = g.Min((BatchFootingRow x) => x.FullResult?.pmin ?? double.MaxValue),
					pmax = g.Max((BatchFootingRow x) => x.FullResult?.pmax ?? double.MinValue),
					Chosen_x = g.FirstOrDefault((BatchFootingRow x) => x.FullResult?.Chosen_x != null)?.FullResult?.Chosen_x,
					Chosen_y = g.FirstOrDefault((BatchFootingRow x) => x.FullResult?.Chosen_y != null)?.FullResult?.Chosen_y
				}
			};
		}).ToList())
		{
			if (uuD95XsApae.NodeCoordinates != null && uuD95XsApae.NodeCoordinates.TryGetValue(item6.Point, out var value2))
			{
				double item3 = value2.Item1;
				double item4 = value2.Item2;
				double bx_m = item6.Bx_m;
				double by_m = item6.By_m;
				double cx_m = item6.Cx_m;
				S5w95RtKrvd((Canvas)FoundationCanvas, item3, item4, bx_m, by_m, cx_m, item6.TenMong, item6.IsPass, (double x) => (x - CS_0024_003C_003E8__locals33.sw6DSgqhpw4) * CS_0024_003C_003E8__locals33.AKJDSa8P4hd + CS_0024_003C_003E8__locals33.hy6DSKtMA3j, (double y) => (CS_0024_003C_003E8__locals33.j5XDSE87XxP - y) * CS_0024_003C_003E8__locals33.AKJDSa8P4hd + CS_0024_003C_003E8__locals33.KwpDS431ArC, uuD95XsApae.ShowFootingNameOnPlan, uuD95XsApae.ShowFootingDimOnPlan, uuD95XsApae.ShowFootingStatusOnPlan, uuD95XsApae.ShowFootingPressureOnPlan, uuD95XsApae.ShowFootingRebarOnPlan, item6.FullResult);
			}
		}
	}

	private void S5w95RtKrvd(Canvas canvas_0, double double_0, double double_1, double double_2, double double_3, double double_4, string string_0, bool bool_3, Func<double, double> func_0, Func<double, double> func_1, bool bool_4, bool bool_5, bool bool_6, bool bool_7, bool bool_8, FootingResult footingResult_0)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		double num = func_0(double_0 - double_2 / 2.0);
		double num2 = func_0(double_0 + double_2 / 2.0);
		double num3 = func_1(double_1 + double_3 / 2.0);
		double num4 = func_1(double_1 - double_3 / 2.0);
		Polygon element = new Polygon
		{
			Points = new PointCollection
			{
				new Point(num, num3),
				new Point(num2, num3),
				new Point(num2, num4),
				new Point(num, num4)
			},
			Fill = new SolidColorBrush(Color.FromArgb(80, 0, 150, 136)),
			Stroke = Brushes.Cyan,
			StrokeThickness = 2.0
		};
		canvas_0.Children.Add(element);
		double num5 = func_0(double_0 - double_4 / 2.0);
		double num6 = func_0(double_0 + double_4 / 2.0);
		double num7 = func_1(double_1 + double_4 / 2.0);
		double num8 = func_1(double_1 - double_4 / 2.0);
		Polygon element2 = new Polygon
		{
			Points = new PointCollection
			{
				new Point(num5, num7),
				new Point(num6, num7),
				new Point(num6, num8),
				new Point(num5, num8)
			},
			Fill = Brushes.IndianRed
		};
		canvas_0.Children.Add(element2);
		Ellipse element3 = new Ellipse
		{
			Width = 8.0,
			Height = 8.0,
			Fill = Brushes.Yellow,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		Canvas.SetLeft(element3, func_0(double_0) - 4.0);
		Canvas.SetTop(element3, func_1(double_1) - 4.0);
		canvas_0.Children.Add(element3);
		double num9 = func_1(double_1 - double_3 / 2.0) + 5.0;
		double num10 = func_0(double_0);
		Size desiredSize;
		if (bool_4)
		{
			TextBlock textBlock = new TextBlock
			{
				Text = string_0,
				Foreground = Brushes.White,
				FontSize = 12.0,
				FontWeight = FontWeights.Bold,
				FontFamily = FontFamily
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, num10 - desiredSize.Width / 2.0);
			Canvas.SetTop(textBlock, num9);
			canvas_0.Children.Add(textBlock);
			num9 += 15.0;
		}
		if (bool_5)
		{
			TextBlock textBlock2 = new TextBlock
			{
				Text = $"{double_2:0.##} x {double_3:0.##}",
				Foreground = Brushes.LightGray,
				FontSize = 11.0,
				FontFamily = FontFamily
			};
			textBlock2.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			desiredSize = textBlock2.DesiredSize;
			Canvas.SetLeft(textBlock2, num10 - desiredSize.Width / 2.0);
			Canvas.SetTop(textBlock2, num9);
			canvas_0.Children.Add(textBlock2);
			num9 += 15.0;
		}
		if (bool_6)
		{
			TextBlock textBlock3 = new TextBlock
			{
				Text = ((!bool_3) ? "KHÔNG ĐẠT" : "ĐẠT"),
				Foreground = ((!bool_3) ? Brushes.Red : Brushes.LimeGreen),
				FontSize = 11.0,
				FontWeight = FontWeights.Bold,
				FontFamily = FontFamily
			};
			textBlock3.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			desiredSize = textBlock3.DesiredSize;
			Canvas.SetLeft(textBlock3, num10 - desiredSize.Width / 2.0);
			Canvas.SetTop(textBlock3, num9);
			canvas_0.Children.Add(textBlock3);
			num9 += 15.0;
		}
		if (bool_7 && footingResult_0 != null)
		{
			TextBlock textBlock4 = new TextBlock
			{
				Text = $"Pmin: {footingResult_0.pmin:F1}",
				Foreground = Brushes.Yellow,
				FontSize = 11.0,
				FontFamily = FontFamily
			};
			textBlock4.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			desiredSize = textBlock4.DesiredSize;
			Canvas.SetLeft(textBlock4, num10 - desiredSize.Width / 2.0);
			Canvas.SetTop(textBlock4, num9);
			canvas_0.Children.Add(textBlock4);
			num9 += 15.0;
		}
		if (!bool_8 || footingResult_0 == null)
		{
			return;
		}
		TextBlock textBlock5 = new TextBlock();
		SteelBar chosen_x = footingResult_0.Chosen_x;
		object obj;
		if (chosen_x != null)
		{
			obj = chosen_x.Name;
			if (obj != null)
			{
				goto IL_05cf;
			}
		}
		else
		{
			obj = null;
		}
		obj = "---";
		goto IL_05cf;
		IL_05cf:
		SteelBar chosen_y = footingResult_0.Chosen_y;
		object obj2;
		if (chosen_y != null)
		{
			obj2 = chosen_y.Name;
			if (obj2 != null)
			{
				goto IL_05ed;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "---";
		goto IL_05ed;
		IL_05ed:
		textBlock5.Text = "Px: " + (string?)obj + " | Py: " + (string?)obj2;
		textBlock5.Foreground = Brushes.Cyan;
		textBlock5.FontSize = 11.0;
		textBlock5.FontFamily = FontFamily;
		TextBlock textBlock6 = textBlock5;
		textBlock6.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		desiredSize = textBlock6.DesiredSize;
		Canvas.SetLeft(textBlock6, num10 - desiredSize.Width / 2.0);
		Canvas.SetTop(textBlock6, num9);
		canvas_0.Children.Add(textBlock6);
		num9 += 15.0;
	}

	private void hVc95JtNq3j(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: FootingLoadComboItem dataContext, IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		if (!((MultiSelector)LoadComboGrid).SelectedItems.Contains(dataContext))
		{
			return;
		}
		foreach (object selectedItem in ((MultiSelector)LoadComboGrid).SelectedItems)
		{
			if (selectedItem is FootingLoadComboItem footingLoadComboItem2 && footingLoadComboItem2 != dataContext)
			{
				footingLoadComboItem2.IsULS = valueOrDefault;
			}
		}
	}

	private void ClD95DiSxJU(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: FootingLoadComboItem dataContext, IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		if (!((MultiSelector)LoadComboGrid).SelectedItems.Contains(dataContext))
		{
			return;
		}
		foreach (object selectedItem in ((MultiSelector)LoadComboGrid).SelectedItems)
		{
			if (selectedItem is FootingLoadComboItem footingLoadComboItem2 && footingLoadComboItem2 != dataContext)
			{
				footingLoadComboItem2.IsSLS = valueOrDefault;
			}
		}
	}

	private void tRY95bvOG4Q(object sender, MouseWheelEventArgs e)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (CanvasScaleTransform != null && I9g95f4oGt0 != null)
		{
			ScaleTransform canvasScaleTransform = CanvasScaleTransform;
			TranslateTransform i9g95f4oGt = I9g95f4oGt0;
			double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
			double num2 = canvasScaleTransform.ScaleX * num;
			if (num2 >= 0.1 && !(num2 > 50.0))
			{
				Point position = e.GetPosition((UIElement)sender);
				double num3 = (position.X - i9g95f4oGt.X) / canvasScaleTransform.ScaleX;
				double num4 = (position.Y - i9g95f4oGt.Y) / canvasScaleTransform.ScaleY;
				canvasScaleTransform.ScaleX = num2;
				canvasScaleTransform.ScaleY = num2;
				i9g95f4oGt.X = position.X - num3 * num2;
				i9g95f4oGt.Y = position.Y - num4 * num2;
			}
		}
	}

	private void jtE95vg8fE6(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		jGF952kujSY = true;
		TnC9504SySl = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
	}

	private void JLc95BqiWNF(object sender, MouseButtonEventArgs e)
	{
		jGF952kujSY = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void IIw95GHDZlj(object sender, MouseEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (jGF952kujSY && I9g95f4oGt0 != null)
		{
			Point position = e.GetPosition((UIElement)sender);
			Vector val = position - TnC9504SySl;
			I9g95f4oGt0.X += val.X;
			I9g95f4oGt0.Y += val.Y;
			TnC9504SySl = position;
		}
	}

	private void nIv95hkttfV(object sender, SizeChangedEventArgs e)
	{
		BuE95weXV0j();
	}

	private void BuE95weXV0j()
	{
		Canvas notesEtabsCanvas = (Canvas)NotesEtabsCanvas;
		if (notesEtabsCanvas == null)
		{
			return;
		}
		notesEtabsCanvas.Children.Clear();
		if (uuD95XsApae == null || uuD95XsApae.Config == null)
		{
			return;
		}
		double actualWidth = notesEtabsCanvas.ActualWidth;
		double actualHeight = notesEtabsCanvas.ActualHeight;
		if (actualWidth >= 50.0 && actualHeight >= 50.0)
		{
			double lx_mm = uuD95XsApae.Config.Lx_mm;
			double ly_mm = uuD95XsApae.Config.Ly_mm;
			double bc_mm = uuD95XsApae.Config.bc_mm;
			double hc_mm = uuD95XsApae.Config.hc_mm;
			if (lx_mm >= 10.0 && ly_mm >= 10.0)
			{
				double num = 30.0;
				double num2 = Math.Max(lx_mm, ly_mm);
				double val = actualWidth - 60.0;
				double val2 = actualHeight - 60.0;
				double num3 = Math.Min(val, val2) / num2;
				double num4 = actualWidth / 2.0;
				double num5 = actualHeight / 2.0;
				double num6 = lx_mm * num3;
				double num7 = ly_mm * num3;
				double num8 = hc_mm * num3;
				double num9 = bc_mm * num3;
				SolidColorBrush stroke = new SolidColorBrush(Color.FromArgb(100, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				SolidColorBrush stroke2 = new SolidColorBrush(Color.FromRgb(0, 151, 167));
				SolidColorBrush stroke3 = new SolidColorBrush(Color.FromRgb(198, 40, 40));
				SolidColorBrush white = Brushes.White;
				notesEtabsCanvas.Children.Add(new Line
				{
					X1 = 15.0,
					Y1 = num5,
					X2 = actualWidth - 15.0,
					Y2 = num5,
					Stroke = stroke,
					StrokeThickness = 1.0
				});
				TextBlock element = new TextBlock
				{
					Text = "X",
					FontSize = 11.0,
					Foreground = white
				};
				Canvas.SetLeft(element, actualWidth - num + 5.0);
				Canvas.SetTop(element, num5 - 15.0);
				notesEtabsCanvas.Children.Add(element);
				notesEtabsCanvas.Children.Add(new Line
				{
					X1 = num4,
					Y1 = 15.0,
					X2 = num4,
					Y2 = actualHeight - 15.0,
					Stroke = stroke,
					StrokeThickness = 1.0
				});
				TextBlock element2 = new TextBlock
				{
					Text = "Y",
					FontSize = 11.0,
					Foreground = white
				};
				Canvas.SetLeft(element2, num4 + 5.0);
				Canvas.SetTop(element2, 5.0);
				notesEtabsCanvas.Children.Add(element2);
				Rectangle element3 = new Rectangle
				{
					Width = num6,
					Height = num7,
					Stroke = stroke2,
					StrokeThickness = 2.0,
					Fill = Brushes.Transparent
				};
				Canvas.SetLeft(element3, num4 - num6 / 2.0);
				Canvas.SetTop(element3, num5 - num7 / 2.0);
				notesEtabsCanvas.Children.Add(element3);
				Rectangle element4 = new Rectangle
				{
					Width = num8,
					Height = num9,
					Stroke = stroke3,
					StrokeThickness = 3.0,
					Fill = Brushes.Transparent
				};
				Canvas.SetLeft(element4, num4 - num8 / 2.0);
				Canvas.SetTop(element4, num5 - num9 / 2.0);
				notesEtabsCanvas.Children.Add(element4);
				double num10 = num5 - num7 / 2.0;
				double num11 = num5 + num7 / 2.0;
				double num12 = num4 - num6 / 2.0;
				double num13 = num4 + num6 / 2.0;
				double num14 = 18.0;
				TextBlock element5 = new TextBlock
				{
					Text = "A",
					FontSize = 11.0,
					Foreground = white,
					FontWeight = FontWeights.Bold
				};
				Canvas.SetLeft(element5, num12 - num14);
				Canvas.SetTop(element5, num10 - num14);
				notesEtabsCanvas.Children.Add(element5);
				TextBlock element6 = new TextBlock
				{
					Text = "B",
					FontSize = 11.0,
					Foreground = white,
					FontWeight = FontWeights.Bold
				};
				Canvas.SetLeft(element6, num13 + 5.0);
				Canvas.SetTop(element6, num10 - num14);
				notesEtabsCanvas.Children.Add(element6);
				TextBlock element7 = new TextBlock
				{
					Text = "C",
					FontSize = 11.0,
					Foreground = white,
					FontWeight = FontWeights.Bold
				};
				Canvas.SetLeft(element7, num13 + 5.0);
				Canvas.SetTop(element7, num11 + 5.0);
				notesEtabsCanvas.Children.Add(element7);
				TextBlock element8 = new TextBlock
				{
					Text = "D",
					FontSize = 11.0,
					Foreground = white,
					FontWeight = FontWeights.Bold
				};
				Canvas.SetLeft(element8, num12 - num14);
				Canvas.SetTop(element8, num11 + 5.0);
				notesEtabsCanvas.Children.Add(element8);
			}
		}
	}


	[CompilerGenerated]
	private void urR95QPL458(string string_0)
	{
		((Selector)MainTabControl).SelectedIndex = 1;
		BuE95weXV0j();
	}

	[CompilerGenerated]
	private void YfI956bEFKP(object sender, SizeChangedEventArgs e)
	{
		IbM95PA7KgL();
	}

	[CompilerGenerated]
	private void ARj95r62P3u(object sender, RoutedEventArgs e)
	{
		IbM95PA7KgL();
		BuE95weXV0j();
	}

	internal static bool Xw222K6V8kbZNRyGwR6q()
	{
		return gEgYih6VWPQjsn23Q5UZ == null;
	}
}
