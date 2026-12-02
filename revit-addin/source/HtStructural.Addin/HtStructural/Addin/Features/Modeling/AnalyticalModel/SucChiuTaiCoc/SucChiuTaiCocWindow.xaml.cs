using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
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

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.SucChiuTaiCoc;

public partial class SucChiuTaiCocWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private bool FwG94BuArgJ;

	[CompilerGenerated]
	private readonly SucChiuTaiCocViewModel saG94GTivrZ;

	private bool SMX94hvKkJg;

	internal static object R5EUIB6sYLPEiBBLZ49I;

	public SucChiuTaiCocViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return saG94GTivrZ;
		}
	}

	public SucChiuTaiCocWindow(SucChiuTaiCocViewModel sucChiuTaiCocViewModel_1)
	{
		FwG94BuArgJ = false;
		saG94GTivrZ = sucChiuTaiCocViewModel_1 ?? new SucChiuTaiCocViewModel();
		DataContext = ViewModel;
		InitializeComponent();
		ViewModel.RequestRedraw += YJZ9EacNPM1;
		Loaded += l9W9EODlfLt;
		Closed += chI9EqBTFnO;
		KeyDown += jVK9EgReCCQ;
		FwG94BuArgJ = true;
	}

	private void l9W9EODlfLt(object sender, RoutedEventArgs e)
	{
		if (FwG94BuArgJ)
		{
			ax79EELXYub();
		}
	}

	private void chI9EqBTFnO(object sender, EventArgs e)
	{
		SucChiuTaiCocCommand.o5T9E5qdyHS();
	}

	private void jVK9EgReCCQ(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((int)e.Key != 94)
		{
			if ((int)e.Key == 45 && !(FocusManager.GetFocusedElement((DependencyObject)(object)this) is TextBox))
			{
				ViewModel.tCN9K1rC1sV();
				vjn94suBXaG();
				e.Handled = true;
			}
		}
		else
		{
			ViewModel.Ud89KGakG6B();
			e.Handled = true;
		}
	}

	private void YJZ9EacNPM1()
	{
		if (FwG94BuArgJ)
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)ax79EELXYub);
		}
	}

	private void DIQ9EKDGG7I(object sender, SizeChangedEventArgs e)
	{
		if (FwG94BuArgJ && IsLoaded)
		{
			ax79EELXYub();
		}
	}

	public void ax79EELXYub()
	{
		if (FwG94BuArgJ)
		{
			Aod9E4qGSqa();
			RYu9EoUfHJC();
			if (CompareModalOverlay != null && ((UIElement)CompareModalOverlay).Visibility == Visibility.Visible)
			{
				iie9Ekpfhaj();
			}
		}
	}

	private void Aod9E4qGSqa()
	{
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		if (!FwG94BuArgJ || BoreholeCanvas == null || ViewModel?.CurrentBorehole == null || ViewModel?.ActivePile == null)
		{
			return;
		}
		((Panel)BoreholeCanvas).Children.Clear();
		double actualWidth = ((FrameworkElement)BoreholeCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)BoreholeCanvas).ActualHeight;
		if (!(actualWidth > 10.0) || !(actualHeight > 10.0))
		{
			return;
		}
		double Oj8DkmKTTgU = 25.0;
		double T0tDkxdMA9I = 20.0;
		double num = 15.0;
		double JEZDkj2h4XJ = Math.Max(50.0, actualHeight - T0tDkxdMA9I - num);
		BoreholeData currentBorehole = ViewModel.CurrentBorehole;
		PileTypeDefinition activePile = ViewModel.ActivePile;
		double num2 = Math.Max(80.0, actualWidth - 55.0);
		double num3 = 0.0;
		foreach (PileSoilLayer layer in currentBorehole.Layers)
		{
			double num4 = GTq94DSVcUj(num3);
			double num5 = GTq94DSVcUj(Math.Min(Oj8DkmKTTgU, num3 + layer.Thickness));
			Color color = (Color)ColorConverter.ConvertFromString(layer.ColorHex ?? "#2D3748");
			Rectangle element = new Rectangle
			{
				Width = num2,
				Height = Math.Max(1.0, num5 - num4),
				Fill = new SolidColorBrush(Color.FromArgb(90, color.R, color.G, color.B)),
				Stroke = new SolidColorBrush(Color.FromArgb(140, 74, 85, 104)),
				StrokeThickness = 0.8
			};
			Canvas.SetLeft(element, 42.0);
			Canvas.SetTop(element, num4);
			((Panel)BoreholeCanvas).Children.Add(element);
			TextBlock element2 = new TextBlock
			{
				Text = layer.Name,
				FontSize = 8.5,
				FontWeight = FontWeights.Bold,
				Foreground = new SolidColorBrush(Color.FromRgb(247, 250, 252))
			};
			Canvas.SetLeft(element2, 46.0);
			Canvas.SetTop(element2, num4 + 2.0);
			((Panel)BoreholeCanvas).Children.Add(element2);
			TextBlock element3 = new TextBlock
			{
				Text = $"SPT: {layer.SPT} | IL: {layer.IL:F2}",
				FontSize = 8.0,
				Foreground = new SolidColorBrush(Color.FromRgb(160, 174, 192))
			};
			Canvas.SetLeft(element3, 46.0);
			Canvas.SetTop(element3, num4 + 14.0);
			((Panel)BoreholeCanvas).Children.Add(element3);
			num3 += layer.Thickness;
		}
		for (int i = 0; i <= 25; i += 5)
		{
			double num6 = GTq94DSVcUj(i);
			Line element4 = new Line
			{
				X1 = 38.0,
				Y1 = num6,
				X2 = 42.0,
				Y2 = num6,
				Stroke = new SolidColorBrush(Color.FromRgb(113, 128, 150)),
				StrokeThickness = 1.2
			};
			((Panel)BoreholeCanvas).Children.Add(element4);
			TextBlock element5 = new TextBlock
			{
				Text = $"{i}m",
				FontSize = 8.5,
				FontFamily = new FontFamily("Consolas, JetBrains Mono"),
				Foreground = new SolidColorBrush(Color.FromRgb(113, 128, 150))
			};
			Canvas.SetLeft(element5, 12.0);
			Canvas.SetTop(element5, num6 - 6.0);
			((Panel)BoreholeCanvas).Children.Add(element5);

		}
		double num7 = GTq94DSVcUj(currentBorehole.GWT);
		Line element6 = new Line
		{
			X1 = 12.0,
			Y1 = num7,
			X2 = actualWidth - 10.0,
			Y2 = num7,
			Stroke = new SolidColorBrush(Color.FromRgb(0, 180, 216)),
			StrokeThickness = 1.2,
			StrokeDashArray = new DoubleCollection { 4.0, 2.0 }
		};
		((Panel)BoreholeCanvas).Children.Add(element6);
		TextBlock element7 = new TextBlock
		{
			Text = $"GWT -{currentBorehole.GWT:F1}m",
			FontSize = 8.0,
			FontWeight = FontWeights.Bold,
			Foreground = new SolidColorBrush(Color.FromRgb(0, 180, 216))
		};
		Canvas.SetLeft(element7, actualWidth - 65.0);
		Canvas.SetTop(element7, num7 - 13.0);
		((Panel)BoreholeCanvas).Children.Add(element7);
		double num8 = activePile.D / 1000.0;
		double num9 = Math.Max(12.0, num8 * 36.0);
		double num10 = 42.0 + num2 / 2.0 - num9 / 2.0;
		double num11 = GTq94DSVcUj(0.0);
		double num12 = GTq94DSVcUj(ViewModel.SelectedL);
		Rectangle element8 = new Rectangle
		{
			Width = num9,
			Height = Math.Max(2.0, num12 - num11),
			Fill = new SolidColorBrush(Color.FromArgb(220, 226, 232, 240)),
			Stroke = new SolidColorBrush(Color.FromRgb(43, 108, 176)),
			StrokeThickness = 1.2
		};
		Canvas.SetLeft(element8, num10);
		Canvas.SetTop(element8, num11);
		((Panel)BoreholeCanvas).Children.Add(element8);
		Line element9 = new Line
		{
			X1 = num10 + 2.5,
			Y1 = num11,
			X2 = num10 + 2.5,
			Y2 = num12,
			Stroke = new SolidColorBrush(Color.FromRgb(229, 62, 62)),
			StrokeThickness = 1.0
		};
		Line element10 = new Line
		{
			X1 = num10 + num9 - 2.5,
			Y1 = num11,
			X2 = num10 + num9 - 2.5,
			Y2 = num12,
			Stroke = new SolidColorBrush(Color.FromRgb(229, 62, 62)),
			StrokeThickness = 1.0
		};
		((Panel)BoreholeCanvas).Children.Add(element9);
		((Panel)BoreholeCanvas).Children.Add(element10);
		Polygon element11 = new Polygon
		{
			Fill = new SolidColorBrush(Color.FromRgb(203, 213, 224)),
			Stroke = new SolidColorBrush(Color.FromRgb(43, 108, 176)),
			StrokeThickness = 1.2,
			Points = new PointCollection
			{
				new Point(num10, num12),
				new Point(num10 + num9, num12),
				new Point(num10 + num9 / 2.0, num12 + 8.0)
			}
		};
		((Panel)BoreholeCanvas).Children.Add(element11);
		TextBlock element12 = new TextBlock
		{
			Text = $"L={ViewModel.SelectedL:F1}m",
			FontSize = 8.5,
			FontWeight = FontWeights.Bold,
			Foreground = new SolidColorBrush(Color.FromRgb(15, 19, 28))
		};
		Canvas.SetLeft(element12, num10 + num9 / 2.0 - 15.0);
		Canvas.SetTop(element12, num12 - 14.0);
		((Panel)BoreholeCanvas).Children.Add(element12);
	
		double GTq94DSVcUj(double double_0)
			{
				return T0tDkxdMA9I + double_0 / Oj8DkmKTTgU * JEZDkj2h4XJ;
			}
	}

	private void RYu9EoUfHJC()
	{
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		if (!FwG94BuArgJ || SctChartCanvas == null || ViewModel?.DetailedMeterList == null || ViewModel.DetailedMeterList.Count == 0)
		{
			return;
		}
		((Panel)SctChartCanvas).Children.Clear();
		double actualWidth = ((FrameworkElement)SctChartCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)SctChartCanvas).ActualHeight;
		if (actualWidth <= 20.0 || actualHeight <= 20.0)
		{
			return;
		}
		double Nu6DkNvOJi9 = 50.0;
		double num = 25.0;
		double TRhDk3mmYcR = 20.0;
		double num2 = 25.0;
		double yFEDkTeffJP = Math.Max(50.0, actualWidth - Nu6DkNvOJi9 - num);
		double mbPDkPOKKf1 = Math.Max(50.0, actualHeight - TRhDk3mmYcR - num2);
		double eUCDkZgeIIT = 25.0;
		double xJbDkckZuOm = Math.Max(ViewModel.RcVatLieu, ViewModel.DetailedMeterList.Max((PileCapacityByDepthRow m) => m.Ru));
		xJbDkckZuOm = Math.Max(1000.0, xJbDkckZuOm * 1.15);
		for (int num3 = 0; num3 <= 25; num3 += 5)
		{
			double num4 = U2G94vf4McU(num3);
			Line element = new Line
			{
				X1 = Nu6DkNvOJi9,
				Y1 = num4,
				X2 = Nu6DkNvOJi9 + yFEDkTeffJP,
				Y2 = num4,
				Stroke = new SolidColorBrush(Color.FromArgb(60, 45, 55, 72)),
				StrokeThickness = 0.8
			};
			((Panel)SctChartCanvas).Children.Add(element);
			TextBlock element2 = new TextBlock
			{
				Text = $"{num3}m",
				FontSize = 8.5,
				FontFamily = new FontFamily("Consolas, JetBrains Mono"),
				Foreground = new SolidColorBrush(Color.FromRgb(113, 128, 150))
			};
			Canvas.SetLeft(element2, 15.0);
			Canvas.SetTop(element2, num4 - 6.0);
			((Panel)SctChartCanvas).Children.Add(element2);
		}
		double num5 = ((xJbDkckZuOm <= 3000.0) ? 500 : 1000);
		for (double num6 = num5; num6 < xJbDkckZuOm; num6 += num5)
		{
			double num7 = cl194b2eIvI(num6);
			Line element3 = new Line
			{
				X1 = num7,
				Y1 = TRhDk3mmYcR,
				X2 = num7,
				Y2 = TRhDk3mmYcR + mbPDkPOKKf1,
				Stroke = new SolidColorBrush(Color.FromArgb(45, 45, 55, 72)),
				StrokeThickness = 0.8
			};
			((Panel)SctChartCanvas).Children.Add(element3);
			TextBlock element4 = new TextBlock
			{
				Text = $"{num6:N0}",
				FontSize = 8.0,
				FontFamily = new FontFamily("Consolas, JetBrains Mono"),
				Foreground = new SolidColorBrush(Color.FromRgb(113, 128, 150))
			};
			Canvas.SetLeft(element4, num7 - 12.0);
			Canvas.SetTop(element4, TRhDk3mmYcR + mbPDkPOKKf1 + 4.0);
			((Panel)SctChartCanvas).Children.Add(element4);
		}
		double num8 = cl194b2eIvI(ViewModel.RcVatLieu);
		Line element5 = new Line
		{
			X1 = num8,
			Y1 = TRhDk3mmYcR,
			X2 = num8,
			Y2 = TRhDk3mmYcR + mbPDkPOKKf1,
			Stroke = new SolidColorBrush(Color.FromRgb(252, 129, 129)),
			StrokeThickness = 1.5,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
		};
		((Panel)SctChartCanvas).Children.Add(element5);
		TextBlock element6 = new TextBlock
		{
			Text = $"Rc = {ViewModel.RcVatLieu:N0} kN",
			FontSize = 9.0,
			FontWeight = FontWeights.Bold,
			FontFamily = new FontFamily("Consolas, JetBrains Mono"),
			Foreground = new SolidColorBrush(Color.FromRgb(252, 129, 129))
		};
		Canvas.SetLeft(element6, Math.Max(Nu6DkNvOJi9 + 10.0, num8 - 95.0));
		Canvas.SetTop(element6, TRhDk3mmYcR + 5.0);
		((Panel)SctChartCanvas).Children.Add(element6);
		Polyline polyline = new Polyline
		{
			Stroke = new SolidColorBrush(Color.FromRgb(99, 179, 237)),
			StrokeThickness = 1.5
		};
		Polyline polyline2 = new Polyline
		{
			Stroke = new SolidColorBrush(Color.FromRgb(104, 211, 145)),
			StrokeThickness = 2.0
		};
		foreach (PileCapacityByDepthRow detailedMeter in ViewModel.DetailedMeterList)
		{
			double num9 = cl194b2eIvI(detailedMeter.Ru);
			double num10 = cl194b2eIvI(detailedMeter.Rd);
			double num11 = U2G94vf4McU(detailedMeter.Z);
			polyline.Points.Add(new Point(num9, num11));
			polyline2.Points.Add(new Point(num10, num11));
		}
		((Panel)SctChartCanvas).Children.Add(polyline);
		((Panel)SctChartCanvas).Children.Add(polyline2);
		double num12 = U2G94vf4McU(ViewModel.SelectedL);
		double num13 = cl194b2eIvI(ViewModel.RdDat);
		Line element7 = new Line
		{
			X1 = Nu6DkNvOJi9,
			Y1 = num12,
			X2 = Nu6DkNvOJi9 + yFEDkTeffJP,
			Y2 = num12,
			Stroke = new SolidColorBrush(Color.FromRgb(0, 180, 216)),
			StrokeThickness = 1.2,
			StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
		};
		((Panel)SctChartCanvas).Children.Add(element7);
		Ellipse element8 = new Ellipse
		{
			Width = 9.0,
			Height = 9.0,
			Fill = new SolidColorBrush(Color.FromRgb(0, 180, 216)),
			Stroke = Brushes.White,
			StrokeThickness = 1.5
		};
		Canvas.SetLeft(element8, num13 - 4.5);
		Canvas.SetTop(element8, num12 - 4.5);
		((Panel)SctChartCanvas).Children.Add(element8);
		TextBlock element9 = new TextBlock
		{
			Text = $"Rd = {ViewModel.RdDat:N0} kN (L={ViewModel.SelectedL:F1}m)",
			FontSize = 9.0,
			FontWeight = FontWeights.Bold,
			FontFamily = new FontFamily("Consolas, JetBrains Mono"),
			Foreground = new SolidColorBrush(Color.FromRgb(0, 180, 216))
		};
		Canvas.SetLeft(element9, num13 + 8.0);
		Canvas.SetTop(element9, num12 - 14.0);
		((Panel)SctChartCanvas).Children.Add(element9);
		double U2G94vf4McU(double double_0)
		{
			return TRhDk3mmYcR + double_0 / eUCDkZgeIIT * mbPDkPOKKf1;
		}
		double cl194b2eIvI(double double_0)
		{
			return Nu6DkNvOJi9 + double_0 / xJbDkckZuOm * yFEDkTeffJP;
		}
	}

	private void iie9Ekpfhaj()
	{
		if (!FwG94BuArgJ || BarChartRtkCanvas == null || BarChartCostCanvas == null || ViewModel?.EconomicComparisonList == null)
		{
			return;
		}
		((Panel)BarChartRtkCanvas).Children.Clear();
		((Panel)BarChartCostCanvas).Children.Clear();
		List<PileEconomicComparisonItem> list = ViewModel.EconomicComparisonList.ToList();
		if (list.Count == 0)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)BarChartRtkCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)BarChartRtkCanvas).ActualHeight;
		if (!(actualWidth <= 20.0) && !(actualHeight <= 20.0))
		{
			double num = 45.0;
			double num2 = 25.0;
			double num3 = 12.0;
			double num4 = 15.0;
			double num5 = actualWidth - num - num4;
			double num6 = actualHeight - num3 - num2;
			double num7 = Math.Max(500.0, list.Max((PileEconomicComparisonItem x) => x.Rtk) * 1.15);
			double num8 = Math.Max(1000.0, list.Max((PileEconomicComparisonItem x) => x.CostPerKn) * 1.15);
			double width = Math.Min(32.0, num5 / (double)list.Count - 6.0);
			for (int num9 = 0; num9 < list.Count; num9++)
			{
				PileEconomicComparisonItem pileEconomicComparisonItem2 = list[num9];
				double length = num + (double)num9 * (num5 / (double)list.Count) + 4.0;
				double num10 = pileEconomicComparisonItem2.Rtk / num7 * num6;
				double num11 = num3 + num6 - num10;
				Rectangle element = new Rectangle
				{
					Width = width,
					Height = Math.Max(2.0, num10),
					Fill = new SolidColorBrush(Color.FromRgb(0, 180, 216)),
					RadiusX = 2.0,
					RadiusY = 2.0
				};
				Canvas.SetLeft(element, length);
				Canvas.SetTop(element, num11);
				((Panel)BarChartRtkCanvas).Children.Add(element);
				TextBlock element2 = new TextBlock
				{
					Text = $"{pileEconomicComparisonItem2.Rtk:N0}",
					FontSize = 8.5,
					FontWeight = FontWeights.Bold,
					FontFamily = new FontFamily("Consolas, JetBrains Mono"),
					Foreground = new SolidColorBrush(Color.FromRgb(0, 180, 216))
				};
				Canvas.SetLeft(element2, length);
				Canvas.SetTop(element2, num11 - 13.0);
				((Panel)BarChartRtkCanvas).Children.Add(element2);
				TextBlock element3 = new TextBlock
				{
					Text = pileEconomicComparisonItem2.PileName,
					FontSize = 8.0,
					Foreground = new SolidColorBrush(Color.FromRgb(160, 174, 192))
				};
				Canvas.SetLeft(element3, length);
				Canvas.SetTop(element3, num3 + num6 + 3.0);
				((Panel)BarChartRtkCanvas).Children.Add(element3);
				double num12 = pileEconomicComparisonItem2.CostPerKn / num8 * num6;
				double num13 = num3 + num6 - num12;
				bool flag = pileEconomicComparisonItem2.Rank == 1;
				Rectangle element4 = new Rectangle
				{
					Width = width,
					Height = Math.Max(2.0, num12),
					Fill = new SolidColorBrush(flag ? Color.FromRgb(72, 187, 120) : Color.FromRgb(221, 107, 32)),
					RadiusX = 2.0,
					RadiusY = 2.0
				};
				Canvas.SetLeft(element4, length);
				Canvas.SetTop(element4, num13);
				((Panel)BarChartCostCanvas).Children.Add(element4);
				TextBlock element5 = new TextBlock
				{
					Text = $"{pileEconomicComparisonItem2.CostPerKn / 1000.0:F0}k",
					FontSize = 8.5,
					FontWeight = FontWeights.Bold,
					FontFamily = new FontFamily("Consolas, JetBrains Mono"),
					Foreground = new SolidColorBrush((!flag) ? Color.FromRgb(246, 173, 85) : Color.FromRgb(72, 187, 120))
				};
				Canvas.SetLeft(element5, length);
				Canvas.SetTop(element5, num13 - 13.0);
				((Panel)BarChartCostCanvas).Children.Add(element5);
				TextBlock element6 = new TextBlock
				{
					Text = pileEconomicComparisonItem2.PileName,
					FontSize = 8.0,
					Foreground = new SolidColorBrush(Color.FromRgb(160, 174, 192))
				};
				Canvas.SetLeft(element6, length);
				Canvas.SetTop(element6, num3 + num6 + 3.0);
				((Panel)BarChartCostCanvas).Children.Add(element6);
			}
		}
	}

	private void EaS9EAp7xhc(object sender, RoutedEventArgs e)
	{
		ViewModel.Ud89KGakG6B();
	}

	private void BpK9EFlVUIn(object sender, RoutedEventArgs e)
	{
		ViewModel.IGb9KX5Asjr(-0.5);
	}

	private void zxZ9EYMOETZ(object sender, RoutedEventArgs e)
	{
		ViewModel.IGb9KX5Asjr(0.5);
	}

	private void Oxm9EdGrh3X(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: var tag } && double.TryParse(tag?.ToString(), out var result))
		{
			ViewModel.IgJ9K0c9kI3(result);
		}
	}

	private void YVB9EptDrSf(object sender, TextChangedEventArgs e)
	{
		if (FwG94BuArgJ)
		{
			ViewModel?.Ud89KGakG6B();
		}
	}

	private void kAg9EtydpZY(object sender, SelectionChangedEventArgs e)
	{
		if (FwG94BuArgJ)
		{
			ViewModel?.Ud89KGakG6B();
		}
	}

	private void N679EzmGLGD(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: var tag } && double.TryParse(tag?.ToString(), out var result))
		{
			ViewModel.IgJ9K0c9kI3(result);
		}
	}

	private void KvI94VOjYs9(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: var tag })
		{
			string text = tag?.ToString();
			if (ViewModel.IsBottomCollapsed)
			{
				ViewModel.IsBottomCollapsed = false;
				vjn94suBXaG();
			}
			((UIElement)GridMeter).Visibility = ((!(text == "tabMeter")) ? Visibility.Collapsed : Visibility.Visible);
			((UIElement)GridOpt).Visibility = ((!(text == "tabOpt")) ? Visibility.Collapsed : Visibility.Visible);
			((UIElement)GridBOM).Visibility = ((!(text == "tabBOM")) ? Visibility.Collapsed : Visibility.Visible);
			((UIElement)GridCompareMulti).Visibility = ((!(text == "tabCompareMulti")) ? Visibility.Collapsed : Visibility.Visible);
			((Control)BtnTab1).BorderBrush = ((text == "tabMeter") ? new SolidColorBrush(Color.FromRgb(0, 180, 216)) : new SolidColorBrush(Color.FromRgb(35, 45, 63)));
			((Control)BtnTab2).BorderBrush = ((!(text == "tabOpt")) ? new SolidColorBrush(Color.FromRgb(35, 45, 63)) : new SolidColorBrush(Color.FromRgb(0, 180, 216)));
			((Control)BtnTab3).BorderBrush = ((!(text == "tabBOM")) ? new SolidColorBrush(Color.FromRgb(35, 45, 63)) : new SolidColorBrush(Color.FromRgb(0, 180, 216)));
			((Control)BtnTab4).BorderBrush = ((!(text == "tabCompareMulti")) ? new SolidColorBrush(Color.FromRgb(35, 45, 63)) : new SolidColorBrush(Color.FromRgb(0, 180, 216)));
		}
	}

	private void JTb94nnfHZN(object sender, RoutedEventArgs e)
	{
		ViewModel.tCN9K1rC1sV();
		vjn94suBXaG();
	}

	private void vjn94suBXaG()
	{
		((UIElement)BottomContentGrid).Visibility = (ViewModel.IsBottomCollapsed ? Visibility.Collapsed : Visibility.Visible);
		ax79EELXYub();
	}

	private void eVp94HLHL0G(object sender, SelectionChangedEventArgs e)
	{
		if (FwG94BuArgJ)
		{
			ComboBox comboBox = (ComboBox)((sender as ComboBox) ?? CboExportReports);
			if (comboBox?.SelectedItem is ComboBoxItem { Tag: not null } comboBoxItem)
			{
				PileCapacityReportBuilder.YJW9EvT3FAN(comboBoxItem.Tag.ToString(), ViewModel);
				comboBox.SelectedIndex = 0;
			}
		}
	}

	private void RQL94UBUMdy(object sender, RoutedEventArgs e)
	{
		((UIElement)PileModalOverlay).Visibility = Visibility.Visible;
	}

	private void WX394LndFY0(object sender, RoutedEventArgs e)
	{
		((UIElement)PileModalOverlay).Visibility = Visibility.Collapsed;
		ViewModel.Ud89KGakG6B();
	}

	private void k4n94CgHABd(object sender, RoutedEventArgs e)
	{
		ViewModel.UVj9K2PtuAm();
	}

	private void e9T94i282Ix(object sender, RoutedEventArgs e)
	{
		ViewModel.PuP9KfYrXS8();
	}

	private void lpl94eimI3k(object sender, RoutedEventArgs e)
	{
		ViewModel.nFi9KISVo4M();
	}

	private void NcN94lZZoA3(object sender, RoutedEventArgs e)
	{
		ViewModel.jPw9Kyml96y(bool_6: true);
	}

	private void R1994MiZ0Id(object sender, RoutedEventArgs e)
	{
		ViewModel.jPw9Kyml96y(bool_6: false);
	}

	private void Rsq9497lfRM(object sender, RoutedEventArgs e)
	{
		if (!(sender is Button { Tag: var tag }))
		{
			return;
		}
		string E7QDkJIqQuL = tag as string;
		if (E7QDkJIqQuL != null)
		{
			PileTypeDefinition pileTypeDefinition = ViewModel.Piles.FirstOrDefault((PileTypeDefinition p) => p.Id == E7QDkJIqQuL);
			if (pileTypeDefinition != null)
			{
				ViewModel.ActivePile = pileTypeDefinition;
			}
			((UIElement)PileModalOverlay).Visibility = Visibility.Collapsed;
		}
	}

	private void hvJ94xIuLAc(object sender, RoutedEventArgs e)
	{
		((UIElement)GeoModalOverlay).Visibility = Visibility.Visible;
	}

	private void Dj894mQZhnZ(object sender, RoutedEventArgs e)
	{
		((UIElement)GeoModalOverlay).Visibility = Visibility.Collapsed;
		ViewModel.Ud89KGakG6B();
	}

	private void aTc94jRMgU7(object sender, RoutedEventArgs e)
	{
		ViewModel.LVw9KSGTbYD();
	}

	private void hjf94N8hq0d(object sender, RoutedEventArgs e)
	{
		ViewModel.lg69KWAuPKF();
	}

	private void TxA94cet1kK(object sender, RoutedEventArgs e)
	{
		ViewModel.OyZ9K8fNw35();
	}

	private void AqK94TCBfa1(object sender, RoutedEventArgs e)
	{
		if (sender is Button { DataContext: PileSoilLayer dataContext })
		{
			ViewModel.q1q9K5qN52E(dataContext);
		}
	}

	private void Ibx943P7Ncr(object sender, RoutedEventArgs e)
	{
		ViewModel.BG09Kri1v7R();
		((UIElement)CompareModalOverlay).Visibility = Visibility.Visible;
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(iie9Ekpfhaj), (DispatcherPriority)6, Array.Empty<object>());
	}

	private void eeV94ZbiANB(object sender, RoutedEventArgs e)
	{
		((UIElement)CompareModalOverlay).Visibility = Visibility.Collapsed;
	}

	private void fRE94PsvT7W(object sender, RoutedEventArgs e)
	{
		TxtExcelPaste.Clear();
		((UIElement)ExcelModalOverlay).Visibility = Visibility.Visible;
	}

	private void dlj94RYkPm3(object sender, RoutedEventArgs e)
	{
		((UIElement)ExcelModalOverlay).Visibility = Visibility.Collapsed;
	}

	private void oIO94JpNykR(object sender, RoutedEventArgs e)
	{
		string text = TxtExcelPaste.Text;
		ViewModel.xUc9Ku8m2nB(text);
		((UIElement)ExcelModalOverlay).Visibility = Visibility.Collapsed;
	}


	internal static bool DRwYWB6sdhTZ2ZwIjaO5()
	{
		return R5EUIB6sYLPEiBBLZ49I == null;
	}
}
