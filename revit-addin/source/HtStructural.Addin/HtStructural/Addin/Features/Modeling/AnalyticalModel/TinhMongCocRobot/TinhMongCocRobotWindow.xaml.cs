using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongCocRobot;

public partial class TinhMongCocRobotWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private struct DTuP2xD4dYp00kZwHHCa
	{
		public double Depth;

		public double Rk;

		public double mCHD4pO5DcP;

		public double HiVD4tkHQuW;
	}

	private class GAPNdDD4z3QQTOFA9E1K
	{
		[CompilerGenerated]
		private double ymRDoVbCEIk;

		[CompilerGenerated]
		private double kB7DonYeNTp;

		[CompilerGenerated]
		private int U4uDosHdKPi;

		[CompilerGenerated]
		private int TfaDoHrKaLJ;

		private static object t0mNrTfuXBAxmBVXKgFQ;

		public double ScreenX
		{
			[CompilerGenerated]
			get
			{
				return ymRDoVbCEIk;
			}
			[CompilerGenerated]
			set
			{
				ymRDoVbCEIk = value;
			}
		}

		public double ScreenY
		{
			[CompilerGenerated]
			get
			{
				return kB7DonYeNTp;
			}
			[CompilerGenerated]
			set
			{
				kB7DonYeNTp = value;
			}
		}

		public int EdgeIndex
		{
			[CompilerGenerated]
			get
			{
				return U4uDosHdKPi;
			}
			[CompilerGenerated]
			set
			{
				U4uDosHdKPi = value;
			}
		}

		public int PositionIndex
		{
			[CompilerGenerated]
			get
			{
				return TfaDoHrKaLJ;
			}
			[CompilerGenerated]
			set
			{
				TfaDoHrKaLJ = value;
			}
		}

		internal static bool MZLspEfu00KKVhLSa3ZE()
		{
			return t0mNrTfuXBAxmBVXKgFQ == null;
		}
	}

	private object Dfe9gZ3XZvi;

	private bool pNK9gPryPw6;

	private double vhO9gRDZTuL;

	private double zao9gJHKA9v;

	private double pjk9gDgSagl;

	private double XqE9gbwOR7C;

	private double AAT9gvaPymc;

	private double Fkh9gBOQIss;

	private double Gds9gG3S62Q = 1.0;

	private Func<double, double> i8V9ghatBtG;

	private Func<double, double> m6n9gw6sysg;

	private Func<double, double> IA29gQFJ0Ww;

	private Func<double, double> pFg9g6fSnUm;

	private bool gbq9grPTXLe;

	private Point IDu9gXcM12F;

	private List<GAPNdDD4z3QQTOFA9E1K> jTN9g0FhHGG = new List<GAPNdDD4z3QQTOFA9E1K>();

	private FoundationCheckResult H5B9g23fRGy;

	private bool TW79gfM6ZrB;

	private double yDg9gI1mKAc;

	private double YLo9gyeSpfW;

	private double LjK9gSjttHp;

	private double W3U9gWLPHNX;

	private double k5O9g8YjQAN;

	private double tLG9g5c1ctN;

	private double bQP9guAA2LM = 1.0;

	private Func<double, double> w9H9g1mB2HM;

	private Func<double, double> qvZ9g7W6Nwm;

	private bool Las9gOwOG8M;

	private Point aux9gqvnMDv;

	private bool wwl9gg76ofj;

	internal static object mJr41i6sNeU9oEOjhPgo;

	public TinhMongCocRobotWindow(TinhMongCocRobotViewModel tinhMongCocRobotViewModel_0)
	{
		InitializeComponent();
		Dfe9gZ3XZvi = tinhMongCocRobotViewModel_0;
		DataContext = Dfe9gZ3XZvi;
		((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).SegmentResults.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			TPI9qkheAfA();
		};
		((MongCocBindableBase)Dfe9gZ3XZvi).PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "SelectedCheckResult")
			{
				dDU9qzwpJcI();
				gDg9gCQmQeK();
			}
			if (e.PropertyName == "ShowGrid" || e.PropertyName == "ShowBeams" || e.PropertyName == "ShowBeamMark" || e.PropertyName == "ShowBeamSize" || e.PropertyName == "GradeBeamsUpdated" || e.PropertyName == "ShowColumns" || e.PropertyName == "ShowSlabs" || e.PropertyName == "ShowRobotSlabs" || e.PropertyName == "ShowFoundationMark" || e.PropertyName == "ShowCheckText")
			{
				gDg9gCQmQeK();
				TwY9gjUqYH7();
			}
			if (e.PropertyName == "PileCheckResults")
			{
				TW79gfM6ZrB = false;
				TwY9gjUqYH7();
			}
			if (e.PropertyName == "RefreshEtabsCanvas")
			{
				TW79gfM6ZrB = false;
				TwY9gjUqYH7();
			}
		};
		Closed += (object? sender, EventArgs e) =>
		{
			TinhmongcocCommand.qWn9Yj5kBDC();
		};
	}

	private void y8L9qKpsH4w(object sender, SelectionChangedEventArgs e)
	{
		object source = e.Source;
		TabControl cgyDoLDbZUd = source as TabControl;
		if (cgyDoLDbZUd == null)
		{
			return;
		}
		((DispatcherObject)this).Dispatcher.BeginInvoke((DispatcherPriority)6, (Delegate)(Action)(() =>
		{
			int selectedIndex = cgyDoLDbZUd.SelectedIndex;
			if (selectedIndex == 5)
			{
				gDg9gCQmQeK();
			}
			if (selectedIndex == 6)
			{
				TwY9gjUqYH7();
			}
		}));
	}

	private void pqk9qE80VHW(object sender, RoutedEventArgs e)
	{
		if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).SelectedCheckResult != null)
		{
			double userRotation = ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).SelectedCheckResult.UserRotation;
			List<FoundationCheckResult> list = ((MultiSelector)FoundationsDataGrid).SelectedItems.Cast<FoundationCheckResult>().ToList();
			if (list.Count == 0)
			{
				MessageBox.Show("Vui lòng chọn ít nhất 1 móng trên danh sách để áp dụng góc xoay.\n(Ctrl+Click để chọn nhiều)", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).xBS97VOE2Ww((IEnumerable<FoundationCheckResult>)list, userRotation);
			gDg9gCQmQeK();
		}
	}

	private void UyB9q4oas33(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void VCS9qoxHFb2(object sender, SizeChangedEventArgs e)
	{
		TPI9qkheAfA();
	}

	private void TPI9qkheAfA()
	{
		Canvas sctChartCanvas = (Canvas)SctChartCanvas;
		if (sctChartCanvas == null)
		{
			return;
		}
		sctChartCanvas.Children.Clear();
		if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi)?.Pile == null || ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi)?.SptDataPoints == null || ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).SptDataPoints.Count < 2)
		{
			return;
		}
		double actualWidth = sctChartCanvas.ActualWidth;
		double actualHeight = sctChartCanvas.ActualHeight;
		if (!(actualWidth >= 80.0) || !(actualHeight >= 80.0))
		{
			return;
		}
		List<DTuP2xD4dYp00kZwHHCa> list = MD59qA9eBZs();
		if (list.Count < 2)
		{
			return;
		}
		double TMBDorZcXXd = 50.0;
		double num = 50.0;
		double m47Do2WKwkp = 20.0;
		double num2 = 25.0;
		double l3HDo0NLFrt = actualWidth - TMBDorZcXXd - num;
		double CXGDoIy9RCm = actualHeight - m47Do2WKwkp - num2;
		double H9xDoXordi2 = list.Max((DTuP2xD4dYp00kZwHHCa p) => p.Rk);
		double ToMDofXMNWd = list.Max((DTuP2xD4dYp00kZwHHCa p) => p.Depth);
		if (H9xDoXordi2 >= 1.0)
		{
			H9xDoXordi2 = Math.Ceiling(H9xDoXordi2 / 1000.0) * 1000.0;
			Func<double, double> func = (double val) => TMBDorZcXXd + val / H9xDoXordi2 * l3HDo0NLFrt;
			Func<double, double> func2 = (double depth) => m47Do2WKwkp + depth / ToMDofXMNWd * CXGDoIy9RCm;
			for (int num3 = 0; num3 <= (int)ToMDofXMNWd; num3 += 5)
			{
				double num4 = func2(num3);
				sctChartCanvas.Children.Add(new Line
				{
					X1 = TMBDorZcXXd,
					Y1 = num4,
					X2 = TMBDorZcXXd + l3HDo0NLFrt,
					Y2 = num4,
					Stroke = new SolidColorBrush(Color.FromArgb(30, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
					StrokeThickness = 0.5
				});
				TextBlock element = new TextBlock
				{
					Text = $"{num3:F1}",
					FontSize = 8.0,
					Foreground = new SolidColorBrush(Color.FromRgb(160, 160, 160))
				};
				Canvas.SetLeft(element, 2.0);
				Canvas.SetTop(element, num4 - 6.0);
				sctChartCanvas.Children.Add(element);
			}
			int num5 = 5;
			for (int num6 = 0; num6 <= num5; num6++)
			{
				double num7 = H9xDoXordi2 / (double)num5 * (double)num6;
				double num8 = func(num7);
				sctChartCanvas.Children.Add(new Line
				{
					X1 = num8,
					Y1 = m47Do2WKwkp,
					X2 = num8,
					Y2 = m47Do2WKwkp + CXGDoIy9RCm,
					Stroke = new SolidColorBrush(Color.FromArgb(20, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
					StrokeThickness = 0.5
				});
				TextBlock element2 = new TextBlock
				{
					Text = $"{num7:F0}",
					FontSize = 7.0,
					Foreground = new SolidColorBrush(Color.FromRgb(140, 140, 140))
				};
				Canvas.SetLeft(element2, num8 - 10.0);
				Canvas.SetTop(element2, m47Do2WKwkp - 14.0);
				sctChartCanvas.Children.Add(element2);
			}
			Color color_ = Color.FromRgb(220, 60, 60);
			Color color_2 = Color.FromRgb(80, 140, 220);
			Color color_3 = Color.FromRgb(80, 180, 80);
			V4H9qFhDmgH(sctChartCanvas, list, (DTuP2xD4dYp00kZwHHCa p) => p.HiVD4tkHQuW, func, func2, color_3, 1.5, bool_6: true);
			V4H9qFhDmgH(sctChartCanvas, list, (DTuP2xD4dYp00kZwHHCa p) => p.mCHD4pO5DcP, func, func2, color_2, 1.5, bool_6: true);
			V4H9qFhDmgH(sctChartCanvas, list, (DTuP2xD4dYp00kZwHHCa p) => p.Rk, func, func2, color_, 2.0, bool_6: true);
			double double_ = TMBDorZcXXd + 4.0;
			double num9 = m47Do2WKwkp + 2.0;
			TsW9qY8sANa(sctChartCanvas, double_, num9, color_, "Sức chịu tải giới hạn");
			TsW9qY8sANa(sctChartCanvas, double_, num9 + 14.0, color_2, "Sức kháng mũi");
			TsW9qY8sANa(sctChartCanvas, double_, num9 + 28.0, color_3, "Sức kháng thân cọc");
			int num10 = (int)Math.Round(((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).Pile.TopElevation);
			double num11 = func2(num10);
			sctChartCanvas.Children.Add(new Line
			{
				X1 = TMBDorZcXXd,
				Y1 = num11,
				X2 = TMBDorZcXXd + l3HDo0NLFrt,
				Y2 = num11,
				Stroke = new SolidColorBrush(Color.FromArgb(60, byte.MaxValue, 200, 0)),
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
			});
			TextBlock element3 = new TextBlock
			{
				Text = $"▼ Đỉnh cọc ({num10}m)",
				FontSize = 8.0,
				Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 200, 0))
			};
			Canvas.SetLeft(element3, TMBDorZcXXd + l3HDo0NLFrt - 85.0);
			Canvas.SetTop(element3, num11 - 12.0);
			sctChartCanvas.Children.Add(element3);
			int num12 = (int)Math.Round(((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).Pile.TipElevation);
			double num13 = func2(num12);
			sctChartCanvas.Children.Add(new Line
			{
				X1 = TMBDorZcXXd,
				Y1 = num13,
				X2 = TMBDorZcXXd + l3HDo0NLFrt,
				Y2 = num13,
				Stroke = new SolidColorBrush(Color.FromArgb(80, byte.MaxValue, 100, 50)),
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
			});
			TextBlock element4 = new TextBlock
			{
				Text = $"▲ Mũi cọc ({num12}m)",
				FontSize = 8.0,
				Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 120, 50))
			};
			Canvas.SetLeft(element4, TMBDorZcXXd + l3HDo0NLFrt - 82.0);
			Canvas.SetTop(element4, num13 + 2.0);
			sctChartCanvas.Children.Add(element4);
		}
	}

	private List<DTuP2xD4dYp00kZwHHCa> MD59qA9eBZs()
	{
		PileInfo pile = ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).Pile;
		List<SoilLayer> list = ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).SoilLayers.ToList();
		List<SptDataPoint> list2 = ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).SptDataPoints.ToList();
		int num = (int)Math.Round(pile.TopElevation);
		int num2 = (int)Math.Max(list2.Max((SptDataPoint s) => s.Depth), (double)num + pile.Length + 5.0);
		double area = pile.Area;
		double perimeter = pile.Perimeter;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int num3 = 0; num3 <= num2; num3++)
		{
			dictionary[num3] = (int)Math.Round(PileDesignCalculator.cGZ9AvTVn8Q(list2, num3));
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		for (int num4 = 0; num4 <= num2; num4++)
		{
			int num5 = ((!dictionary.ContainsKey(num4 - 1)) ? dictionary[num4] : dictionary[num4 - 1]);
			int num6 = ((!dictionary.ContainsKey(num4 + 1)) ? dictionary[num4] : dictionary[num4 + 1]);
			dictionary2[num4] = (int)Math.Round((double)(num5 + dictionary[num4] + num6) / 3.0);
		}
		List<DTuP2xD4dYp00kZwHHCa> list3 = new List<DTuP2xD4dYp00kZwHHCa>();
		double num7 = 0.0;
		for (int num8 = 0; num8 <= num2; num8++)
		{
			if (num8 >= num)
			{
				double num9 = 0.0;
				bool flag = false;
				double num10 = 0.0;
				foreach (SoilLayer item in list)
				{
					double num11 = num9 + item.Thickness;
					if ((double)num8 < num9 || !((double)num8 < num11 + 0.01))
					{
						num9 += item.Thickness;
						continue;
					}
					flag = item.IsCohesive;
					num10 = item.Cu;
					break;
				}
				int num12 = (dictionary.ContainsKey(num8) ? dictionary[num8] : 0);
				int num13 = ((!dictionary2.ContainsKey(num8)) ? num12 : dictionary2[num8]);
				double num14 = ((!flag) ? Math.Round(Math.Min(3.3 * (double)num12, 165.0)) : Math.Round(Math.Min((num10 <= 0.0) ? ((double)num12 * 6.25) : num10, 100.0)));
				if (num8 > num)
				{
					num7 += num14 * 1.0 * perimeter;
				}
				double num15 = Math.Min((!flag) ? (120.0 * (double)num13) : (6.0 * ((num10 <= 0.0) ? ((double)num13 * 6.25) : num10)), 7500.0) * area;
				list3.Add(new DTuP2xD4dYp00kZwHHCa
				{
					Depth = num8,
					Rk = num15 + num7,
					mCHD4pO5DcP = num15,
					HiVD4tkHQuW = num7
				});
			}
			else
			{
				list3.Add(new DTuP2xD4dYp00kZwHHCa
				{
					Depth = num8,
					Rk = 0.0,
					mCHD4pO5DcP = 0.0,
					HiVD4tkHQuW = 0.0
				});
			}
		}
		return list3;
	}

	private void V4H9qFhDmgH(Canvas canvas_0, List<DTuP2xD4dYp00kZwHHCa> list_1, Func<DTuP2xD4dYp00kZwHHCa, double> func_6, Func<double, double> func_7, Func<double, double> func_8, Color color_0, double double_14, bool bool_6)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		Polyline polyline = new Polyline
		{
			Stroke = solidColorBrush,
			StrokeThickness = double_14,
			StrokeLineJoin = PenLineJoin.Round
		};
		int num = (int)Math.Round(((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).Pile.TopElevation);
		for (int i = 0; i < list_1.Count; i++)
		{
			double num2 = func_6(list_1[i]);
			double num3 = func_7(num2);
			double num4 = func_8(list_1[i].Depth);
			polyline.Points.Add(new Point(num3, num4));
			if (!(list_1[i].Depth < (double)num) && num2 > 0.0)
			{
				Ellipse element = new Ellipse
				{
					Width = 5.0,
					Height = 5.0,
					Fill = solidColorBrush
				};
				Canvas.SetLeft(element, num3 - 2.5);
				Canvas.SetTop(element, num4 - 2.5);
				canvas_0.Children.Add(element);
				if (bool_6 && (int)list_1[i].Depth % 2 == 0)
				{
					TextBlock element2 = new TextBlock
					{
						Text = $"{num2:F0}",
						FontSize = 7.0,
						Foreground = solidColorBrush
					};
					Canvas.SetLeft(element2, num3 + 4.0);
					Canvas.SetTop(element2, num4 - 5.0);
					canvas_0.Children.Add(element2);
				}
			}
		}
		canvas_0.Children.Add(polyline);
	}

	private void TsW9qY8sANa(Canvas canvas_0, double double_14, double double_15, Color color_0, string string_0)
	{
		canvas_0.Children.Add(new Line
		{
			X1 = double_14,
			Y1 = double_15 + 5.0,
			X2 = double_14 + 16.0,
			Y2 = double_15 + 5.0,
			Stroke = new SolidColorBrush(color_0),
			StrokeThickness = 2.0
		});
		canvas_0.Children.Add(new Ellipse
		{
			Width = 5.0,
			Height = 5.0,
			Fill = new SolidColorBrush(color_0)
		});
		Canvas.SetLeft(canvas_0.Children[canvas_0.Children.Count - 1], double_14 + 5.5);
		Canvas.SetTop(canvas_0.Children[canvas_0.Children.Count - 1], double_15 + 2.5);
		TextBlock element = new TextBlock
		{
			Text = string_0,
			FontSize = 8.0,
			Foreground = new SolidColorBrush(Color.FromRgb(200, 200, 200))
		};
		Canvas.SetLeft(element, double_14 + 20.0);
		Canvas.SetTop(element, double_15);
		canvas_0.Children.Add(element);
	}

	private void sWf9qdWveFa(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { IsChecked: var isChecked } checkBox))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		ListBox listBox = aiA9qpn0yco((DependencyObject)(object)checkBox);
		if (listBox == null || listBox.SelectedItems.Count <= 1)
		{
			return;
		}
		if (!listBox.SelectedItems.Contains(checkBox.DataContext))
		{
			listBox.UnselectAll();
			return;
		}
		foreach (object selectedItem in listBox.SelectedItems)
		{
			if (!(selectedItem is FilterItem filterItem) || filterItem == checkBox.DataContext)
			{
				PropertyInfo property = selectedItem.GetType().GetProperty("IsChecked");
				if (property != null && selectedItem != checkBox.DataContext)
				{
					property.SetValue(selectedItem, valueOrDefault);
				}
			}
			else
			{
				filterItem.IsChecked = valueOrDefault;
			}
		}
	}

	private static ListBox aiA9qpn0yco(DependencyObject dependencyObject_0)
	{
		for (DependencyObject parent = VisualTreeHelper.GetParent(dependencyObject_0); parent != null; parent = VisualTreeHelper.GetParent(parent))
		{
			if (parent is ListBox result)
			{
				return result;
			}
		}
		return null;
	}

	private void CT29qtLs0xh(object sender, SizeChangedEventArgs e)
	{
		dDU9qzwpJcI();
	}

	private void dDU9qzwpJcI()
	{
		//IL_0dae: Unknown result type (might be due to invalid IL or missing references)
		Canvas pileLayoutCanvas = (Canvas)PileLayoutCanvas;
		if (pileLayoutCanvas == null)
		{
			return;
		}
		pileLayoutCanvas.Children.Clear();
		FoundationCheckResult foundationCheckResult = ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi)?.SelectedCheckResult;
		if (foundationCheckResult?.FoundationLayout?.PileCoordinates != null && foundationCheckResult.FoundationLayout.PileCoordinates.Count != 0)
		{
			FoundationLayout foundationLayout = foundationCheckResult.FoundationLayout;
			List<(double, double)> pileCoordinates = foundationLayout.PileCoordinates;
			double actualWidth = pileLayoutCanvas.ActualWidth;
			double actualHeight = pileLayoutCanvas.ActualHeight;
			if (!(actualWidth >= 100.0) || actualHeight < 100.0)
			{
				return;
			}
			double ld = foundationCheckResult.Ld;
			double bd = foundationCheckResult.Bd;
			if (ld < 0.01 || bd < 0.01)
			{
				return;
			}
			double num = actualWidth - 90.0;
			double num2 = actualHeight - 90.0;
			double num3 = Math.Min(num / ld, num2 / bd);
			double num4 = ld * num3;
			double num5 = bd * num3;
			double num6 = actualWidth / 2.0;
			double num7 = actualHeight / 2.0;
			SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(0, 151, 167));
			SolidColorBrush fill = new SolidColorBrush(Color.FromArgb(20, 0, 151, 167));
			SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromRgb(198, 40, 40));
			SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromArgb(35, 198, 40, 40));
			SolidColorBrush solidColorBrush4 = new SolidColorBrush(Color.FromRgb(245, 127, 23));
			SolidColorBrush solidColorBrush5 = new SolidColorBrush(Color.FromRgb(136, 136, 136));
			SolidColorBrush solidColorBrush6 = new SolidColorBrush(Color.FromRgb(170, 170, 170));
			if (foundationLayout.SlabProfile == null || foundationLayout.SlabProfile.Count < 3)
			{
				Rectangle element = new Rectangle
				{
					Width = num4,
					Height = num5,
					Stroke = solidColorBrush,
					StrokeThickness = 2.0,
					Fill = fill,
					RadiusX = 2.0,
					RadiusY = 2.0
				};
				Canvas.SetLeft(element, num6 - num4 / 2.0);
				Canvas.SetTop(element, num7 - num5 / 2.0);
				pileLayoutCanvas.Children.Add(element);
			}
			else
			{
				Polygon polygon = new Polygon
				{
					Stroke = solidColorBrush,
					StrokeThickness = 2.0,
					Fill = fill
				};
				PointCollection pointCollection = new PointCollection();
				foreach (var item in foundationLayout.SlabProfile)
				{
					pointCollection.Add(new Point(num6 + item.X * num3, num7 + item.Y * num3));
				}
				polygon.Points = pointCollection;
				pileLayoutCanvas.Children.Add(polygon);
			}
			TextBlock element2 = new TextBlock
			{
				Text = $"Đài {ld * 1000.0:F0}×{bd * 1000.0:F0}",
				FontSize = 9.0,
				Foreground = solidColorBrush
			};
			Canvas.SetLeft(element2, num6 - 35.0);
			double num8 = num7 - num5 / 2.0;
			if (foundationLayout.SlabProfile != null && foundationLayout.SlabProfile.Count >= 3)
			{
				double num9 = foundationLayout.SlabProfile.Min(((double X, double Y) p) => p.Y);
				num8 = num7 + num9 * num3;
			}
			Canvas.SetTop(element2, num8 + 2.0);
			pileLayoutCanvas.Children.Add(element2);
			double num10 = foundationCheckResult.ColWidth / 1000.0;
			double num11 = foundationCheckResult.ColHeight / 1000.0;
			double num12 = Math.Max(10.0, num10 * num3);
			double num13 = Math.Max(10.0, num11 * num3);
			Rectangle element3 = new Rectangle
			{
				Width = num12,
				Height = num13,
				Stroke = solidColorBrush4,
				StrokeThickness = 1.5,
				StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
			};
			double num14 = num6 - foundationCheckResult.UserOffsetX * num3;
			double num15 = num7 - foundationCheckResult.UserOffsetY * num3;
			Canvas.SetLeft(element3, num14 - num12 / 2.0);
			Canvas.SetTop(element3, num15 - num13 / 2.0);
			pileLayoutCanvas.Children.Add(element3);
			TextBlock element4 = new TextBlock
			{
				Text = $"Cột {foundationCheckResult.ColHeight:F0}x{foundationCheckResult.ColWidth:F0}",
				FontSize = 8.0,
				Foreground = solidColorBrush4
			};
			Canvas.SetLeft(element4, num14 - 15.0);
			Canvas.SetTop(element4, num15 + num13 / 2.0 + 1.0);
			pileLayoutCanvas.Children.Add(element4);
			double num16 = ((((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).Pile != null && !(((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).Pile.Diameter <= 0.0)) ? (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).Pile.Diameter / 1000.0) : 0.3);
			double num17 = Math.Max(3.0, num16 * num3 / 2.0);
			for (int num18 = 0; num18 < pileCoordinates.Count; num18++)
			{
				(double, double) tuple = pileCoordinates[num18];
				double num19 = num6 + tuple.Item1 * num3;
				double num20 = num7 + tuple.Item2 * num3;
				bool flag;
				SolidColorBrush stroke = ((!(flag = !(Math.Abs(tuple.Item1) >= 0.001) && Math.Abs(tuple.Item2) < 0.001 && pileCoordinates.Count > foundationLayout.Nx * foundationLayout.Ny)) ? solidColorBrush2 : solidColorBrush4);
				SolidColorBrush fill2 = (flag ? new SolidColorBrush(Color.FromArgb(35, 245, 127, 23)) : solidColorBrush3);
				Ellipse element5 = new Ellipse
				{
					Width = num17 * 2.0,
					Height = num17 * 2.0,
					Stroke = stroke,
					StrokeThickness = 1.5,
					Fill = fill2
				};
				Canvas.SetLeft(element5, num19 - num17);
				Canvas.SetTop(element5, num20 - num17);
				pileLayoutCanvas.Children.Add(element5);
				string text = (flag ? $"C{num18 + 1}(TM)" : $"C{num18 + 1}");
				TextBlock element6 = new TextBlock
				{
					Text = text,
					FontSize = 8.0,
					Foreground = ((!flag) ? solidColorBrush6 : solidColorBrush4)
				};
				Canvas.SetLeft(element6, num19 - (double)text.Length * 2.5);
				Canvas.SetTop(element6, num20 + num17 + 1.0);
				pileLayoutCanvas.Children.Add(element6);
			}
			double num21 = num7 + num5 / 2.0 + 18.0;
			if (pileCoordinates.Count >= 2)
			{
				double num22 = pileCoordinates.Min(((double X, double Y) p) => p.X) * num3;
				double num23 = pileCoordinates.Max(((double X, double Y) p) => p.X) * num3;
				if (num23 - num22 > 1.0)
				{
					pileLayoutCanvas.Children.Add(new Line
					{
						X1 = num6 + num22,
						Y1 = num21,
						X2 = num6 + num23,
						Y2 = num21,
						Stroke = solidColorBrush5,
						StrokeThickness = 0.8
					});
					TextBlock element7 = new TextBlock
					{
						Text = $"← {foundationLayout.SpacingA:F0} →",
						FontSize = 8.0,
						Foreground = solidColorBrush5
					};
					Canvas.SetLeft(element7, num6 + (num22 + num23) / 2.0 - 18.0);
					Canvas.SetTop(element7, num21 - 11.0);
					pileLayoutCanvas.Children.Add(element7);
				}
			}
			double num24 = num6 + num4 / 2.0 + 12.0;
			if (pileCoordinates.Count >= 2)
			{
				double num25 = pileCoordinates.Min(((double X, double Y) p) => p.Y) * num3;
				double num26 = pileCoordinates.Max(((double X, double Y) p) => p.Y) * num3;
				if (num26 - num25 > 1.0)
				{
					pileLayoutCanvas.Children.Add(new Line
					{
						X1 = num24,
						Y1 = num7 + num25,
						X2 = num24,
						Y2 = num7 + num26,
						Stroke = solidColorBrush5,
						StrokeThickness = 0.8
					});
					TextBlock element8 = new TextBlock
					{
						Text = $"{foundationLayout.SpacingA:F0}",
						FontSize = 8.0,
						Foreground = solidColorBrush5,
						LayoutTransform = new RotateTransform(90.0)
					};
					Canvas.SetLeft(element8, num24 + 2.0);
					Canvas.SetTop(element8, num7 + (num25 + num26) / 2.0 - 8.0);
					pileLayoutCanvas.Children.Add(element8);
				}
			}
			if (PileLayoutSummary != null)
			{
				double num27 = ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).Pile?.Diameter ?? 350.0;
				double spacingA = foundationLayout.SpacingA;
				double value = ((num27 <= 0.0) ? 0.0 : (spacingA / num27));
				double edgeMarginC = foundationLayout.EdgeMarginC;
				double value2 = (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).DesignParams?.PileCapHeight ?? 0.8) * 1000.0;
				PileLayoutSummary.Text = $"{pileCoordinates.Count} cọc {num27:F0}×{num27:F0} | a={spacingA:F0}mm ({value:F2}d) | c={edgeMarginC:F0}mm | Đài {ld * 1000.0:F0}×{bd * 1000.0:F0}×{value2:F0}";
			}
			SolidColorBrush solidColorBrush7 = new SolidColorBrush(Color.FromRgb(0, 151, 167));
			double num28 = 30.0;
			double num29 = actualHeight - 30.0;
			pileLayoutCanvas.Children.Add(new Line
			{
				X1 = num28,
				Y1 = num29,
				X2 = 60.0,
				Y2 = num29,
				Stroke = solidColorBrush7,
				StrokeThickness = 1.5
			});
			pileLayoutCanvas.Children.Add(new Line
			{
				X1 = 55.0,
				Y1 = num29 - 3.0,
				X2 = 60.0,
				Y2 = num29,
				Stroke = solidColorBrush7,
				StrokeThickness = 1.5
			});
			pileLayoutCanvas.Children.Add(new Line
			{
				X1 = 55.0,
				Y1 = num29 + 3.0,
				X2 = 60.0,
				Y2 = num29,
				Stroke = solidColorBrush7,
				StrokeThickness = 1.5
			});
			TextBlock element9 = new TextBlock
			{
				Text = "Thép X",
				FontSize = 9.0,
				Foreground = solidColorBrush7
			};
			Canvas.SetLeft(element9, 65.0);
			Canvas.SetTop(element9, num29 - 6.0);
			pileLayoutCanvas.Children.Add(element9);
			pileLayoutCanvas.Children.Add(new Line
			{
				X1 = num28,
				Y1 = num29,
				X2 = num28,
				Y2 = num29 - 30.0,
				Stroke = solidColorBrush7,
				StrokeThickness = 1.5
			});
			pileLayoutCanvas.Children.Add(new Line
			{
				X1 = 27.0,
				Y1 = num29 - 25.0,
				X2 = num28,
				Y2 = num29 - 30.0,
				Stroke = solidColorBrush7,
				StrokeThickness = 1.5
			});
			pileLayoutCanvas.Children.Add(new Line
			{
				X1 = 33.0,
				Y1 = num29 - 25.0,
				X2 = num28,
				Y2 = num29 - 30.0,
				Stroke = solidColorBrush7,
				StrokeThickness = 1.5
			});
			TextBlock element10 = new TextBlock
			{
				Text = "Thép Y",
				FontSize = 9.0,
				Foreground = solidColorBrush7
			};
			Canvas.SetLeft(element10, 18.0);
			Canvas.SetTop(element10, num29 - 45.0);
			pileLayoutCanvas.Children.Add(element10);
		}
		else if (PileLayoutSummary != null)
		{
			PileLayoutSummary.Text = "Chọn 1 dòng trong bảng kết quả để xem sơ đồ";
		}
	}

	private void NiE9gVYGYkd(object sender, SizeChangedEventArgs e)
	{
		gDg9gCQmQeK();
	}

	private void vyB9gnl4Bpi(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)PlanCanvas);
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = (position.X - AAT9gvaPymc) / Gds9gG3S62Q;
		double num3 = (position.Y - Fkh9gBOQIss) / Gds9gG3S62Q;
		Gds9gG3S62Q *= num;
		AAT9gvaPymc = position.X - num2 * Gds9gG3S62Q;
		Fkh9gBOQIss = position.Y - num3 * Gds9gG3S62Q;
		gDg9gCQmQeK();
	}

	private void kTI9gs8huxj(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		gbq9grPTXLe = true;
		IDu9gXcM12F = e.GetPosition((IInputElement)PlanCanvas);
		((UIElement)PlanCanvas).CaptureMouse();
	}

	private void dUo9gHNg5gu(object sender, MouseButtonEventArgs e)
	{
		gbq9grPTXLe = false;
		((UIElement)PlanCanvas).ReleaseMouseCapture();
	}

	private void gPq9gURrIWx(object sender, MouseEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)PlanCanvas);
		if (gbq9grPTXLe)
		{
			AAT9gvaPymc += position.X - IDu9gXcM12F.X;
			Fkh9gBOQIss += position.Y - IDu9gXcM12F.Y;
			IDu9gXcM12F = position;
			gDg9gCQmQeK();
		}
	}

	private void egb9gLBjMDU(object sender, MouseButtonEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)PlanCanvas);
		if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).SelectedCheckResult != null && ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).SelectedCheckResult.IsOffsetMode)
		{
			foreach (GAPNdDD4z3QQTOFA9E1K item2 in jTN9g0FhHGG)
			{
				if (Math.Abs(position.X - item2.ScreenX) <= 6.0 && !(Math.Abs(position.Y - item2.ScreenY) > 6.0))
				{
					FoundationCheckResult selectedCheckResult = ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).SelectedCheckResult;
					selectedCheckResult.SelectedEdgeIndex = item2.EdgeIndex;
					selectedCheckResult.SelectedPositionIndex = item2.PositionIndex;
					return;
				}
			}
		}
		if (IA29gQFJ0Ww == null || pFg9g6fSnUm == null)
		{
			return;
		}
		double G9BDoev49xB = IA29gQFJ0Ww(position.X);
		double qSkDolCKp4E = pFg9g6fSnUm(position.Y);
		FoundationCheckResult foundationCheckResult = ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ModelFoundations.OrderBy((FoundationCheckResult f) => Math.Sqrt(Math.Pow(f.X - G9BDoev49xB, 2.0) + Math.Pow(f.Y - qSkDolCKp4E, 2.0))).FirstOrDefault();
		if (foundationCheckResult == null || !(Math.Sqrt(Math.Pow(foundationCheckResult.X - G9BDoev49xB, 2.0) + Math.Pow(foundationCheckResult.Y - qSkDolCKp4E, 2.0)) < 2.0 / Gds9gG3S62Q))
		{
			H5B9g23fRGy = null;
		}
		else if (tglDrawBeam.IsChecked == true)
		{
			if (H5B9g23fRGy != null)
			{
				if (H5B9g23fRGy != foundationCheckResult)
				{
					int value = ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).GradeBeams.Count + 1;
					FoundationBeamItem item = new FoundationBeamItem
					{
						Id = $"DM{value}",
						StartNodeLabel = H5B9g23fRGy.Label,
						EndNodeLabel = foundationCheckResult.Label,
						StartX = H5B9g23fRGy.X,
						StartY = H5B9g23fRGy.Y,
						EndX = foundationCheckResult.X,
						EndY = foundationCheckResult.Y,
						SectionName = ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).BeamSectionDisplay
					};
					((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).GradeBeams.Add(item);
				}
				H5B9g23fRGy = null;
				((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).StatusMessage = "Ve dam hoan tat.";
				gDg9gCQmQeK();
			}
			else
			{
				H5B9g23fRGy = foundationCheckResult;
				((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).StatusMessage = "Da chon cot " + H5B9g23fRGy.Label + "... Keo dam toi cot tiep theo.";
			}
		}
		else
		{
			((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).SelectedCheckResult = foundationCheckResult;
			H5B9g23fRGy = null;
		}
	}

	private void gDg9gCQmQeK()
	{
		//IL_13d0: Unknown result type (might be due to invalid IL or missing references)
		if (PlanCanvas == null)
		{
			return;
		}
		((Panel)PlanCanvas).Children.Clear();
		jTN9g0FhHGG.Clear();
		if (Dfe9gZ3XZvi == null || ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ModelFoundations == null)
		{
			return;
		}
		List<FoundationCheckResult> list = ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ModelFoundations.ToList();
		if (list.Count == 0)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)PlanCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)PlanCanvas).ActualHeight;
		List<double> list2 = new List<double>();
		List<double> list3 = new List<double>();
		foreach (FoundationCheckResult item in list)
		{
			list2.Add(item.X);
			list3.Add(item.Y);
			List<(double, double)> list4 = item.FoundationLayout?.SlabProfile;
			if (list4 == null)
			{
				continue;
			}
			foreach (var item2 in list4)
			{
				list2.Add(item.X + item2.Item1);
				list3.Add(item.Y + item2.Item2);
			}
		}
		if (!list2.Any() || !list3.Any())
		{
			return;
		}
		double xjsDocO8nJ0 = list2.Min();
		double num = list2.Max();
		double num2 = list3.Min();
		double FN1DoZQHUhL = list3.Max();
		double num3 = num - xjsDocO8nJ0;
		double num4 = FN1DoZQHUhL - num2;
		if (num3 < 0.001)
		{
			num3 = 1.0;
		}
		if (!(num4 >= 0.001))
		{
			num4 = 1.0;
		}
		if (!pNK9gPryPw6)
		{
			vhO9gRDZTuL = xjsDocO8nJ0;
			zao9gJHKA9v = num;
			pjk9gDgSagl = num2;
			XqE9gbwOR7C = FN1DoZQHUhL;
			AAT9gvaPymc = 0.0;
			Fkh9gBOQIss = 0.0;
			Gds9gG3S62Q = 1.0;
			pNK9gPryPw6 = true;
		}
		double TQSDoNGKEDd = 80.0;
		double num5 = 40.0;
		double FdTDo36lqlf = 60.0;
		double num6 = 40.0;
		double num7 = actualWidth - TQSDoNGKEDd - num5;
		double num8 = actualHeight - FdTDo36lqlf - num6;
		if (!(num7 >= 50.0) || !(num8 >= 50.0))
		{
			return;
		}
		double i41DoT0YFEq = Math.Min(num7 / num3, num8 / num4);
		i8V9ghatBtG = (double num47) => AAT9gvaPymc + (TQSDoNGKEDd + (num47 - xjsDocO8nJ0) * i41DoT0YFEq) * Gds9gG3S62Q;
		m6n9gw6sysg = (double y) => Fkh9gBOQIss + (FdTDo36lqlf + (FN1DoZQHUhL - y) * i41DoT0YFEq) * Gds9gG3S62Q;
		IA29gQFJ0Ww = (double sx) => (sx / Gds9gG3S62Q - AAT9gvaPymc / Gds9gG3S62Q - TQSDoNGKEDd) / i41DoT0YFEq + xjsDocO8nJ0;
		pFg9g6fSnUm = (double sy) => FN1DoZQHUhL - (sy / Gds9gG3S62Q - Fkh9gBOQIss / Gds9gG3S62Q - FdTDo36lqlf) / i41DoT0YFEq;
		List<double> list5 = (from v in list.Select((FoundationCheckResult f) => f.X).Distinct()
			orderby v
			select v).ToList();
		List<double> list6 = (from v in list.Select((FoundationCheckResult f) => f.Y).Distinct()
			orderby v descending
			select v).ToList();
		Color color = Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		Color color2 = Color.FromArgb(180, 200, 200, 200);
		double num9 = 14.0;
		if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowGrid)
		{
			for (int num10 = 0; num10 < list5.Count; num10++)
			{
				double arg = list5[num10];
				string string_ = (num10 + 1).ToString();
				double num11 = i8V9ghatBtG(arg);
				double num12 = m6n9gw6sysg(FN1DoZQHUhL) - 30.0;
				double double_ = m6n9gw6sysg(num2) + 20.0;
				double num13 = num12 - 55.0;
				Bln9gid2FmS(num11, num13, num11, double_, new SolidColorBrush(color), 0.5);
				Ellipse element = new Ellipse
				{
					Width = num9 * 2.0,
					Height = num9 * 2.0,
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element, num11 - num9);
				Canvas.SetTop(element, num13 - num9);
				((Panel)PlanCanvas).Children.Add(element);
				SVX9getjnRV(num11, num13, string_, 10.0, Colors.White, bool_6: true);
			}
			for (int num14 = 0; num14 < list6.Count; num14++)
			{
				double arg2 = list6[num14];
				string string_2 = ((char)(65 + num14)).ToString();
				double num15 = m6n9gw6sysg(arg2);
				double num16 = i8V9ghatBtG(xjsDocO8nJ0) - 30.0;
				double double_2 = i8V9ghatBtG(num) + 20.0;
				double num17 = num16 - 50.0;
				Bln9gid2FmS(num17, num15, double_2, num15, new SolidColorBrush(color), 0.5);
				Ellipse element2 = new Ellipse
				{
					Width = num9 * 2.0,
					Height = num9 * 2.0,
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element2, num17 - num9);
				Canvas.SetTop(element2, num15 - num9);
				((Panel)PlanCanvas).Children.Add(element2);
				SVX9getjnRV(num17, num15, string_2, 10.0, Colors.White, bool_6: true);
			}
			if (list5.Count > 1)
			{
				double num18 = m6n9gw6sysg(FN1DoZQHUhL) - 50.0;
				for (int num19 = 1; num19 < list5.Count; num19++)
				{
					double num20 = i8V9ghatBtG(list5[num19 - 1]);
					double num21 = i8V9ghatBtG(list5[num19]);
					double value = Math.Abs(list5[num19] - list5[num19 - 1]);
					if (Math.Abs(num21 - num20) >= 20.0)
					{
						Bln9gid2FmS(num20, num18, num21, num18, new SolidColorBrush(color2), 0.8);
						Bln9gid2FmS(num20, num18 - 4.0, num20, num18 + 4.0, new SolidColorBrush(color2), 0.8);
						Bln9gid2FmS(num21, num18 - 4.0, num21, num18 + 4.0, new SolidColorBrush(color2), 0.8);
						SVX9getjnRV((num20 + num21) / 2.0, num18 - 12.0, $"{value:F2}m", 9.0, color2, bool_6: true);
					}
				}
			}
			List<double> list7 = list6.OrderBy((double v) => v).ToList();
			if (list7.Count > 1)
			{
				double num22 = i8V9ghatBtG(xjsDocO8nJ0) - 50.0;
				for (int num23 = 1; num23 < list7.Count; num23++)
				{
					double num24 = m6n9gw6sysg(list7[num23 - 1]);
					double num25 = m6n9gw6sysg(list7[num23]);
					double value2 = Math.Abs(list7[num23] - list7[num23 - 1]);
					if (!(Math.Abs(num24 - num25) < 20.0))
					{
						Bln9gid2FmS(num22, num25, num22, num24, new SolidColorBrush(color2), 0.8);
						Bln9gid2FmS(num22 - 4.0, num24, num22 + 4.0, num24, new SolidColorBrush(color2), 0.8);
						Bln9gid2FmS(num22 - 4.0, num25, num22 + 4.0, num25, new SolidColorBrush(color2), 0.8);
						SVX9getjnRV(num22 - 8.0, (num24 + num25) / 2.0, $"{value2:F2}m", 9.0, color2, bool_6: true, 90.0);
					}
				}
			}
		}
		if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowBeams)
		{
			SolidColorBrush stroke = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 183, 77));
			foreach (FoundationBeamItem gradeBeam in ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).GradeBeams)
			{
				Line line = new Line
				{
					X1 = i8V9ghatBtG(gradeBeam.StartX),
					Y1 = m6n9gw6sysg(gradeBeam.StartY),
					X2 = i8V9ghatBtG(gradeBeam.EndX),
					Y2 = m6n9gw6sysg(gradeBeam.EndY),
					Stroke = stroke,
					StrokeThickness = 3.0
				};
				((Panel)PlanCanvas).Children.Add(line);
				if (!((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowBeamMark && !((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowBeamSize)
				{
					continue;
				}
				double num26 = (line.X1 + line.X2) / 2.0;
				double num27 = (line.Y1 + line.Y2) / 2.0;
				double x = line.X2 - line.X1;
				double num28 = Math.Atan2(line.Y2 - line.Y1, x) * 180.0 / Math.PI;
				if (!(num28 <= 90.0) || num28 < -90.0)
				{
					num28 += 180.0;
					if (num28 > 180.0)
					{
						num28 -= 360.0;
					}
				}
				double num29 = num28 * Math.PI / 180.0;
				num26 += 6.0 * Math.Sin(num29);
				num27 -= 6.0 * Math.Cos(num29);
				string text = "";
				if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowBeamMark && !string.IsNullOrEmpty(gradeBeam.Id))
				{
					text = text + gradeBeam.Id + " ";
				}
				if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowBeamSize && !string.IsNullOrEmpty(gradeBeam.SectionName))
				{
					text = text + "(" + gradeBeam.SectionName + ")";
				}
				text = text.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					SVX9getjnRV(num26, num27, text, 9.0, Colors.White, bool_6: true, num28, (Canvas)PlanCanvas);
				}
			}
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(0, 151, 167));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromArgb(20, 0, 151, 167));
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromArgb(50, byte.MaxValue, byte.MaxValue, 0));
		SolidColorBrush solidColorBrush4 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, 0));
		SolidColorBrush stroke2 = new SolidColorBrush(Color.FromRgb(198, 40, 40));
		SolidColorBrush fill = new SolidColorBrush(Color.FromArgb(35, 198, 40, 40));
		SolidColorBrush solidColorBrush5 = new SolidColorBrush(Color.FromRgb(245, 127, 23));
		new SolidColorBrush(Color.FromRgb(170, 170, 170));
		for (int num30 = 0; num30 < list.Count; num30++)
		{
			FoundationCheckResult foundationCheckResult = list[num30];
			bool flag = ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).SelectedCheckResult == foundationCheckResult;
			double num31 = i8V9ghatBtG(foundationCheckResult.X);
			double num32 = m6n9gw6sysg(foundationCheckResult.Y);
			if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowSlabs)
			{
				List<(double, double)> list8 = foundationCheckResult.FoundationLayout?.SlabProfile;
				if (list8 != null && list8.Count >= 3)
				{
					Polygon polygon = new Polygon
					{
						Stroke = ((!flag) ? solidColorBrush : solidColorBrush4),
						StrokeThickness = (flag ? 2.5 : 1.5),
						Fill = ((!flag) ? solidColorBrush2 : solidColorBrush3)
					};
					foreach (var item3 in list8)
					{
						double arg3 = foundationCheckResult.X + foundationCheckResult.UserOffsetX + item3.Item1;
						double arg4 = foundationCheckResult.Y + foundationCheckResult.UserOffsetY + item3.Item2;
						polygon.Points.Add(new Point(i8V9ghatBtG(arg3), m6n9gw6sysg(arg4)));
					}
					((Panel)PlanCanvas).Children.Add(polygon);
				}
			}
			if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowSlabs)
			{
				List<(double, double)> list9 = foundationCheckResult.FoundationLayout?.PileCoordinates;
				if (list9 != null)
				{
					double num33 = Math.Max((((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).Pile?.Diameter ?? 300.0) / 1000.0 * i41DoT0YFEq * Gds9gG3S62Q / 2.0, 4.0);
					foreach (var item4 in list9)
					{
						double num34 = i8V9ghatBtG(foundationCheckResult.X + foundationCheckResult.UserOffsetX + item4.Item1);
						double num35 = m6n9gw6sysg(foundationCheckResult.Y + foundationCheckResult.UserOffsetY + item4.Item2);
						Ellipse element3 = new Ellipse
						{
							Width = num33 * 2.0,
							Height = num33 * 2.0,
							Stroke = stroke2,
							StrokeThickness = 1.2,
							Fill = fill
						};
						Canvas.SetLeft(element3, num34 - num33);
						Canvas.SetTop(element3, num35 - num33);
						((Panel)PlanCanvas).Children.Add(element3);
					}
				}
			}
			if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowColumns)
			{
				double num36 = ((!(foundationCheckResult.ColWidth <= 0.0)) ? foundationCheckResult.ColWidth : 300.0);
				double num37 = ((!(foundationCheckResult.ColHeight <= 0.0)) ? foundationCheckResult.ColHeight : 300.0);
				double num38 = num36 / 1000.0;
				double num39 = num37 / 1000.0;
				double num40 = Math.Max(num38 * i41DoT0YFEq * Gds9gG3S62Q, 6.0);
				double num41 = Math.Max(num39 * i41DoT0YFEq * Gds9gG3S62Q, 6.0);
				Rectangle element4 = new Rectangle
				{
					Width = num40,
					Height = num41,
					Stroke = solidColorBrush5,
					StrokeThickness = 1.2,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				Canvas.SetLeft(element4, num31 - num40 / 2.0);
				Canvas.SetTop(element4, num32 - num41 / 2.0);
				((Panel)PlanCanvas).Children.Add(element4);
				if (!string.IsNullOrEmpty(foundationCheckResult.Label))
				{
					SVX9getjnRV(num31 + num40 / 2.0 + 3.0, num32 - 6.0, $"{foundationCheckResult.Label} ({num36:F0}x{num37:F0})", 9.0, Color.FromRgb(170, 170, 170));
				}
				if (H5B9g23fRGy == foundationCheckResult)
				{
					Ellipse element5 = new Ellipse
					{
						Width = num40 * 2.5,
						Height = num40 * 2.5,
						Stroke = Brushes.Yellow,
						StrokeThickness = 2.0
					};
					Canvas.SetLeft(element5, num31 - num40 * 1.25);
					Canvas.SetTop(element5, num32 - num40 * 1.25);
					((Panel)PlanCanvas).Children.Add(element5);
				}
			}
			double num42 = m6n9gw6sysg(foundationCheckResult.Y + foundationCheckResult.UserOffsetY) + 15.0;
			double double_3 = i8V9ghatBtG(foundationCheckResult.X + foundationCheckResult.UserOffsetX) + 15.0;
			if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowFoundationMark && !string.IsNullOrEmpty(foundationCheckResult.Label))
			{
				SVX9getjnRV(double_3, num42, foundationCheckResult.Label, 10.0, Colors.Cyan, bool_6: true);
				num42 += 12.0;
			}
			if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowFoundationSize && !(foundationCheckResult.Ld <= 0.0))
			{
				SVX9getjnRV(double_3, num42, $"{foundationCheckResult.Ld * 1000.0:F0}x{foundationCheckResult.Bd * 1000.0:F0}", 9.0, Colors.LightGray);
				num42 += 12.0;
			}
			if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowPunchingStatus && !string.IsNullOrEmpty(foundationCheckResult.PunchingStatus))
			{
				Color color_ = ((!(foundationCheckResult.PunchingStatus == "ĐẠT")) ? Colors.Red : Colors.LimeGreen);
				SVX9getjnRV(double_3, num42, "CT: " + foundationCheckResult.PunchingStatus, 9.0, color_);
				num42 += 12.0;
			}
			if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowFs && foundationCheckResult.Fs > 0.0)
			{
				SVX9getjnRV(double_3, num42, $"Fs: {foundationCheckResult.Fs:F2}", 9.0, Colors.Gold);
			}
			if (!flag || !foundationCheckResult.IsOffsetMode || foundationCheckResult.FoundationLayout?.SlabProfile == null || foundationCheckResult.FoundationLayout.SlabProfile.Count < 3)
			{
				continue;
			}
			string[] array = new string[4] { "Bottom", "Top", "Left", "Right" };
			for (int num43 = 0; num43 < 4; num43++)
			{
				((double, double), (double, double), (double, double)) tuple = PileGroupGeometryHelper.Pk3mo4oMk5E(array[num43], foundationCheckResult.FoundationLayout.SlabProfile);
				(double, double)[] array2 = new (double, double)[3] { tuple.Item1, tuple.Item2, tuple.Item3 };
				for (int num44 = 0; num44 < 3; num44++)
				{
					double num45 = i8V9ghatBtG(foundationCheckResult.X + foundationCheckResult.UserOffsetX + array2[num44].Item1);
					double num46 = m6n9gw6sysg(foundationCheckResult.Y + foundationCheckResult.UserOffsetY + array2[num44].Item2);
					bool flag2 = foundationCheckResult.SelectedEdgeIndex == num43 && foundationCheckResult.SelectedPositionIndex == num44;
					Rectangle element6 = new Rectangle
					{
						Width = 10.0,
						Height = 10.0,
						Fill = (flag2 ? solidColorBrush5 : Brushes.White),
						Stroke = Brushes.Black,
						StrokeThickness = 1.0,
						Cursor = Cursors.Hand
					};
					Canvas.SetLeft(element6, num45 - 5.0);
					Canvas.SetTop(element6, num46 - 5.0);
					((Panel)PlanCanvas).Children.Add(element6);
					jTN9g0FhHGG.Add(new GAPNdDD4z3QQTOFA9E1K
					{
						ScreenX = num45,
						ScreenY = num46,
						EdgeIndex = num43,
						PositionIndex = num44
					});
				}
			}
		}
	}

	private void Bln9gid2FmS(double double_14, double double_15, double double_16, double double_17, Brush brush_0, double double_18, Canvas canvas_0 = null)
	{
		((Panel)(canvas_0 ?? PlanCanvas)).Children.Add(new Line
		{
			X1 = double_14,
			Y1 = double_15,
			X2 = double_16,
			Y2 = double_17,
			Stroke = brush_0,
			StrokeThickness = double_18
		});
	}

	private void SVX9getjnRV(double double_14, double double_15, string string_0, double double_16, Color color_0, bool bool_6 = false, double double_17 = 0.0, Canvas canvas_0 = null)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		object obj = canvas_0 ?? PlanCanvas;
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = double_16,
			Foreground = new SolidColorBrush(color_0)
		};
		if (double_17 != 0.0)
		{
			textBlock.LayoutTransform = new RotateTransform(double_17);
		}
		if (!bool_6)
		{
			Canvas.SetLeft(textBlock, double_14);
			Canvas.SetTop(textBlock, double_15);
		}
		else
		{
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			Size desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, double_14 - desiredSize.Width / 2.0);
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, double_15 - desiredSize.Height / 2.0);
		}
		((Panel)obj).Children.Add(textBlock);
	}

	private void gKF9glqs5nW(object sender, SizeChangedEventArgs e)
	{
		TwY9gjUqYH7();
	}

	private void HkF9gMnNVT6(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)CheckPlanCanvas);
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = (position.X - k5O9g8YjQAN) / bQP9guAA2LM;
		double num3 = (position.Y - tLG9g5c1ctN) / bQP9guAA2LM;
		bQP9guAA2LM *= num;
		if (!(bQP9guAA2LM >= 0.1))
		{
			bQP9guAA2LM = 0.1;
		}
		if (bQP9guAA2LM > 50.0)
		{
			bQP9guAA2LM = 50.0;
		}
		k5O9g8YjQAN = position.X - num2 * bQP9guAA2LM;
		tLG9g5c1ctN = position.Y - num3 * bQP9guAA2LM;
		TwY9gjUqYH7();
		e.Handled = true;
	}

	private void AnU9g9eZHIf(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Las9gOwOG8M = true;
		aux9gqvnMDv = e.GetPosition((IInputElement)CheckPlanCanvas);
		((UIElement)CheckPlanCanvas).CaptureMouse();
		e.Handled = true;
	}

	private void OQi9gx4hkKB(object sender, MouseButtonEventArgs e)
	{
		Las9gOwOG8M = false;
		((UIElement)CheckPlanCanvas).ReleaseMouseCapture();
		e.Handled = true;
	}

	private void MTf9gmJpcvI(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (Las9gOwOG8M)
		{
			Point position = e.GetPosition((IInputElement)CheckPlanCanvas);
			k5O9g8YjQAN += position.X - aux9gqvnMDv.X;
			tLG9g5c1ctN += position.Y - aux9gqvnMDv.Y;
			aux9gqvnMDv = position;
			TwY9gjUqYH7();
		}
	}

	private void TwY9gjUqYH7()
	{
		//IL_2256: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b47: Unknown result type (might be due to invalid IL or missing references)
		Canvas checkPlanCanvas = (Canvas)CheckPlanCanvas;
		if (checkPlanCanvas == null)
		{
			return;
		}
		checkPlanCanvas.Children.Clear();
		if (Dfe9gZ3XZvi == null)
		{
			return;
		}
		ObservableCollection<PileFootingPointResult> pileCheckResults = ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).PileCheckResults;
		object obj;
		if (pileCheckResults != null)
		{
			obj = pileCheckResults.ToList();
			if (obj != null)
			{
				goto IL_2439;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<PileFootingPointResult>();
		goto IL_2439;
		IL_2454:
		object obj2;
		List<FoundationCheckResult> list = (List<FoundationCheckResult>)obj2;
		List<double> list2 = new List<double>();
		List<double> list3 = new List<double>();
		foreach (dynamic item5 in ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).GridLinesX)
		{
			list2.Add((double)item5.Value);
		}
		foreach (dynamic item6 in ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).GridLinesY)
		{
			list3.Add((double)item6.Value);
		}
		foreach (FoundationCheckResult item7 in list)
		{
			list2.Add(item7.X);
			list3.Add(item7.Y);
			List<(double, double)> list4 = item7.FoundationLayout?.SlabProfile;
			if (list4 == null)
			{
				continue;
			}
			foreach (var item8 in list4)
			{
				list2.Add(item7.X + item7.UserOffsetX + item8.Item1);
				list3.Add(item7.Y + item7.UserOffsetY + item8.Item2);
			}
		}
		List<PileFootingPointResult> list5;
		foreach (PileFootingPointResult item9 in list5)
		{
			list2.Add(item9.X);
			list3.Add(item9.Y);
		}
		foreach (dynamic etabsColumn in ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).EtabsColumns)
		{
			list2.Add((double)etabsColumn.X);
			list3.Add((double)etabsColumn.Y);
		}
		if (!list2.Any() || !list3.Any())
		{
			return;
		}
		double actualWidth = checkPlanCanvas.ActualWidth;
		double actualHeight = checkPlanCanvas.ActualHeight;
		double iYrDob4HV3t = 100.0;
		double num = 40.0;
		double QagDoGheuKe = 80.0;
		double num2 = 40.0;
		double num3 = actualWidth - iYrDob4HV3t - num;
		double num4 = actualHeight - QagDoGheuKe - num2;
		if (!(num3 >= 50.0) || !(num4 >= 50.0))
		{
			return;
		}
		double GD6Dovqna5S = list2.Min();
		double num5 = list2.Max();
		double num6 = list3.Min();
		double nV9DohNhnQk = list3.Max();
		double num7 = num5 - GD6Dovqna5S;
		double num8 = nV9DohNhnQk - num6;
		if (!(num7 >= 0.001))
		{
			num7 = 1.0;
		}
		if (!(num8 >= 0.001))
		{
			num8 = 1.0;
		}
		if (!TW79gfM6ZrB)
		{
			yDg9gI1mKAc = GD6Dovqna5S;
			YLo9gyeSpfW = num5;
			LjK9gSjttHp = num6;
			W3U9gWLPHNX = nV9DohNhnQk;
			k5O9g8YjQAN = 0.0;
			tLG9g5c1ctN = 0.0;
			bQP9guAA2LM = 1.0;
			TW79gfM6ZrB = true;
		}
		double c3ZDoB2mckH = Math.Min(num3 / num7, num4 / num8);
		w9H9g1mB2HM = (double num61) => k5O9g8YjQAN + (iYrDob4HV3t + (num61 - GD6Dovqna5S) * c3ZDoB2mckH) * bQP9guAA2LM;
		qvZ9g7W6Nwm = (double y) => tLG9g5c1ctN + (QagDoGheuKe + (nV9DohNhnQk - y) * c3ZDoB2mckH) * bQP9guAA2LM;
		Color color = Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		Color color2 = Color.FromArgb(180, 200, 200, 200);
		double num9 = 14.0;
		List<double> list6 = new List<double>();
		List<string> list7 = new List<string>();
		foreach (dynamic item10 in ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).GridLinesX)
		{
			list6.Add((double)item10.Value);
			list7.Add((string)item10.Name);
		}
		List<double> list8 = new List<double>();
		List<string> WqbDowYBxLH = new List<string>();
		foreach (dynamic item11 in ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).GridLinesY)
		{
			list8.Add((double)item11.Value);
			WqbDowYBxLH.Add((string)item11.Name);
		}
		if (list6.Count == 0)
		{
			List<double> list9 = (from v in ((list.Count <= 0) ? list5.Select((PileFootingPointResult p) => p.X) : list.Select((FoundationCheckResult f) => f.X)).Distinct()
				orderby v
				select v).ToList();
			for (int num10 = 0; num10 < list9.Count; num10++)
			{
				list6.Add(list9[num10]);
				list7.Add((num10 + 1).ToString());
			}
		}
		if (list8.Count == 0)
		{
			List<double> list10 = (from v in ((list.Count > 0) ? list.Select((FoundationCheckResult f) => f.Y) : list5.Select((PileFootingPointResult p) => p.Y)).Distinct()
				orderby v
				select v).ToList();
			for (int num11 = 0; num11 < list10.Count; num11++)
			{
				list8.Add(list10[num11]);
				WqbDowYBxLH.Add(((char)(65 + num11)).ToString());
			}
		}
		if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowGrid && list6.Count > 0 && list8.Count > 0)
		{
			double arg = list6.Min();
			double arg2 = list6.Max();
			double arg3 = list8.Min();
			double arg4 = list8.Max();
			for (int num12 = 0; num12 < list6.Count; num12++)
			{
				double num13 = w9H9g1mB2HM(list6[num12]);
				double num14 = qvZ9g7W6Nwm(arg4) - 30.0;
				double double_ = qvZ9g7W6Nwm(arg3) + 20.0;
				double num15 = num14 - 55.0;
				Bln9gid2FmS(num13, num15, num13, double_, new SolidColorBrush(color), 0.5, checkPlanCanvas);
				Ellipse element = new Ellipse
				{
					Width = num9 * 2.0,
					Height = num9 * 2.0,
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element, num13 - num9);
				Canvas.SetTop(element, num15 - num9);
				checkPlanCanvas.Children.Add(element);
				SVX9getjnRV(num13, num15, list7[num12], 10.0, Colors.White, bool_6: true, 0.0, checkPlanCanvas);
			}
			for (int num16 = 0; num16 < list8.Count; num16++)
			{
				double num17 = qvZ9g7W6Nwm(list8[num16]);
				double num18 = w9H9g1mB2HM(arg) - 30.0;
				double double_2 = w9H9g1mB2HM(arg2) + 20.0;
				double num19 = num18 - 50.0;
				Bln9gid2FmS(num19, num17, double_2, num17, new SolidColorBrush(color), 0.5, checkPlanCanvas);
				Ellipse element2 = new Ellipse
				{
					Width = num9 * 2.0,
					Height = num9 * 2.0,
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element2, num19 - num9);
				Canvas.SetTop(element2, num17 - num9);
				checkPlanCanvas.Children.Add(element2);
				SVX9getjnRV(num19, num17, WqbDowYBxLH[num16], 10.0, Colors.White, bool_6: true, 0.0, checkPlanCanvas);
			}
			if (list6.Count > 1)
			{
				double num20 = qvZ9g7W6Nwm(arg4) - 50.0;
				for (int num21 = 1; num21 < list6.Count; num21++)
				{
					double num22 = w9H9g1mB2HM(list6[num21 - 1]);
					double num23 = w9H9g1mB2HM(list6[num21]);
					double value = Math.Abs(list6[num21] - list6[num21 - 1]);
					if (Math.Abs(num23 - num22) >= 20.0)
					{
						Bln9gid2FmS(num22, num20, num23, num20, new SolidColorBrush(color2), 0.8, checkPlanCanvas);
						Bln9gid2FmS(num22, num20 - 4.0, num22, num20 + 4.0, new SolidColorBrush(color2), 0.8, checkPlanCanvas);
						Bln9gid2FmS(num23, num20 - 4.0, num23, num20 + 4.0, new SolidColorBrush(color2), 0.8, checkPlanCanvas);
						SVX9getjnRV((num22 + num23) / 2.0, num20 - 12.0, $"{value:F2}m", 9.0, color2, bool_6: true, 0.0, checkPlanCanvas);
					}
				}
			}
			var list11 = (from a in list8.Select((double v, int idx) => new
				{
					V = v,
					N = WqbDowYBxLH[idx]
				})
				orderby a.V
				select a).ToList();
			if (list11.Count > 1)
			{
				double num24 = w9H9g1mB2HM(arg) - 50.0;
				for (int num25 = 1; num25 < list11.Count; num25++)
				{
					double num26 = qvZ9g7W6Nwm(list11[num25 - 1].V);
					double num27 = qvZ9g7W6Nwm(list11[num25].V);
					double value2 = Math.Abs(list11[num25].V - list11[num25 - 1].V);
					if (Math.Abs(num27 - num26) >= 20.0)
					{
						Bln9gid2FmS(num24, num26, num24, num27, new SolidColorBrush(color2), 0.8, checkPlanCanvas);
						Bln9gid2FmS(num24 - 4.0, num26, num24 + 4.0, num26, new SolidColorBrush(color2), 0.8, checkPlanCanvas);
						Bln9gid2FmS(num24 - 4.0, num27, num24 + 4.0, num27, new SolidColorBrush(color2), 0.8, checkPlanCanvas);
						SVX9getjnRV(num24 - 15.0, (num26 + num27) / 2.0, $"{value2:F2}m", 9.0, color2, bool_6: true, -90.0, checkPlanCanvas);
					}
				}
			}
		}
		if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowRobotSlabs && ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).EtabsSlabs != null)
		{
			SolidColorBrush stroke = new SolidColorBrush(Color.FromRgb(171, 130, byte.MaxValue));
			SolidColorBrush fill = new SolidColorBrush(Color.FromArgb(20, 171, 130, byte.MaxValue));
			foreach (dynamic etabsSlab in ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).EtabsSlabs)
			{
				try
				{
					List<(double, double)> list12 = (List<(double, double)>)etabsSlab.Points;
					if (list12 == null || list12.Count < 3)
					{
						continue;
					}
					Polygon polygon = new Polygon
					{
						Stroke = stroke,
						StrokeThickness = 1.5,
						StrokeDashArray = new DoubleCollection { 4.0, 2.0 },
						Fill = fill
					};
					foreach (var item12 in list12)
					{
						polygon.Points.Add(new Point(w9H9g1mB2HM(item12.Item1), qvZ9g7W6Nwm(item12.Item2)));
					}
					checkPlanCanvas.Children.Add(polygon);
				}
				catch
				{
				}
			}
		}
		if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowBeams && ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).EtabsBeams != null)
		{
			SolidColorBrush stroke2 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 183, 77));
			foreach (dynamic etabsBeam in ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).EtabsBeams)
			{
				try
				{
					double arg5 = (double)etabsBeam.StartX;
					double arg6 = (double)etabsBeam.StartY;
					double arg7 = (double)etabsBeam.EndX;
					double arg8 = (double)etabsBeam.EndY;
					Line element3 = new Line
					{
						X1 = w9H9g1mB2HM(arg5),
						Y1 = qvZ9g7W6Nwm(arg6),
						X2 = w9H9g1mB2HM(arg7),
						Y2 = qvZ9g7W6Nwm(arg8),
						Stroke = stroke2,
						StrokeThickness = 3.0
					};
					checkPlanCanvas.Children.Add(element3);
				}
				catch
				{
				}
			}
		}
		if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowBeams && ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).GradeBeams != null)
		{
			SolidColorBrush stroke3 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 152, 0));
			foreach (FoundationBeamItem gradeBeam in ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).GradeBeams)
			{
				double num28 = w9H9g1mB2HM(gradeBeam.StartX);
				double num29 = qvZ9g7W6Nwm(gradeBeam.StartY);
				double num30 = w9H9g1mB2HM(gradeBeam.EndX);
				double num31 = qvZ9g7W6Nwm(gradeBeam.EndY);
				Line element4 = new Line
				{
					X1 = num28,
					Y1 = num29,
					X2 = num30,
					Y2 = num31,
					Stroke = stroke3,
					StrokeThickness = 2.0,
					StrokeDashArray = new DoubleCollection { 4.0, 2.0 }
				};
				checkPlanCanvas.Children.Add(element4);
				if (!((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowBeamMark && !((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowBeamSize)
				{
					continue;
				}
				double x = num30 - num28;
				double num32 = Math.Atan2(num31 - num29, x) * 180.0 / Math.PI;
				if (!(num32 <= 90.0) || num32 < -90.0)
				{
					num32 += 180.0;
					if (num32 > 180.0)
					{
						num32 -= 360.0;
					}
				}
				double num33 = num32 * Math.PI / 180.0;
				double double_3 = (num28 + num30) / 2.0 + 6.0 * Math.Sin(num33);
				double double_4 = (num29 + num31) / 2.0 - 6.0 * Math.Cos(num33);
				string text = "";
				if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowBeamMark && !string.IsNullOrEmpty(gradeBeam.Id))
				{
					text = text + gradeBeam.Id + " ";
				}
				if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowBeamSize && !string.IsNullOrEmpty(gradeBeam.SectionName))
				{
					text = text + "(" + gradeBeam.SectionName + ")";
				}
				text = text.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					SVX9getjnRV(double_3, double_4, text, 9.0, Colors.White, bool_6: true, num32, (Canvas)CheckPlanCanvas);
				}
			}
		}
		if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowColumns && ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).EtabsColumns != null)
		{
			SolidColorBrush stroke4 = new SolidColorBrush(Color.FromRgb(245, 127, 23));
			SolidColorBrush fill2 = new SolidColorBrush(Color.FromArgb(40, 245, 127, 23));
			foreach (dynamic etabsColumn2 in ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).EtabsColumns)
			{
				try
				{
					double num34 = w9H9g1mB2HM((double)etabsColumn2.X);
					double num35 = qvZ9g7W6Nwm((double)etabsColumn2.Y);
					double num36 = Math.Max((double)etabsColumn2.Width * c3ZDoB2mckH * bQP9guAA2LM, 6.0);
					double num37 = Math.Max((double)etabsColumn2.Height * c3ZDoB2mckH * bQP9guAA2LM, 6.0);
					double num38 = (double)etabsColumn2.Angle;
					Rectangle rectangle = new Rectangle
					{
						Width = num36,
						Height = num37,
						Stroke = stroke4,
						StrokeThickness = 1.2,
						Fill = fill2
					};
					Canvas.SetLeft(rectangle, num34 - num36 / 2.0);
					Canvas.SetTop(rectangle, num35 - num37 / 2.0);
					if (Math.Abs(num38) > 0.01)
					{
						rectangle.RenderTransform = new RotateTransform(num38, num36 / 2.0, num37 / 2.0);
					}
					checkPlanCanvas.Children.Add(rectangle);
				}
				catch
				{
				}
			}
		}
		SolidColorBrush stroke5 = new SolidColorBrush(Color.FromRgb(0, 151, 167));
		SolidColorBrush fill3 = new SolidColorBrush(Color.FromArgb(20, 0, 151, 167));
		SolidColorBrush stroke6 = new SolidColorBrush(Color.FromRgb(245, 127, 23));
		foreach (FoundationCheckResult item13 in list)
		{
			double num39 = w9H9g1mB2HM(item13.X);
			double num40 = qvZ9g7W6Nwm(item13.Y);
			if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowColumns && item13.ColWidth > 0.0 && item13.ColHeight > 0.0)
			{
				double num41 = item13.ColWidth / 1000.0;
				double num42 = item13.ColHeight / 1000.0;
				double num43 = Math.Max(num41 * c3ZDoB2mckH * bQP9guAA2LM, 6.0);
				double num44 = Math.Max(num42 * c3ZDoB2mckH * bQP9guAA2LM, 6.0);
				Rectangle rectangle2 = new Rectangle
				{
					Width = num43,
					Height = num44,
					Stroke = stroke6,
					StrokeThickness = 1.0,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				Canvas.SetLeft(rectangle2, num39 - num43 / 2.0);
				Canvas.SetTop(rectangle2, num40 - num44 / 2.0);
				if (!(Math.Abs(item13.FoundationRotation) <= 0.01))
				{
					rectangle2.RenderTransform = new RotateTransform(item13.FoundationRotation * 180.0 / Math.PI, num43 / 2.0, num44 / 2.0);
				}
				checkPlanCanvas.Children.Add(rectangle2);
			}
			if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowSlabs && item13.FoundationLayout?.SlabProfile != null && item13.FoundationLayout.SlabProfile.Count >= 3)
			{
				Polygon polygon2 = new Polygon
				{
					Stroke = stroke5,
					StrokeThickness = 1.5,
					Fill = fill3
				};
				foreach (var item14 in item13.FoundationLayout.SlabProfile)
				{
					polygon2.Points.Add(new Point(w9H9g1mB2HM(item13.X + item13.UserOffsetX + item14.X), qvZ9g7W6Nwm(item13.Y + item13.UserOffsetY + item14.Y)));
				}
				checkPlanCanvas.Children.Add(polygon2);
			}
			if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowFoundationMark)
			{
				SVX9getjnRV(num39, num40 + 5.0, item13.Label, 10.0, Colors.Cyan, bool_6: true, 0.0, checkPlanCanvas);
			}
			if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowFoundationSize && item13.FoundationLayout != null && item13.FoundationLayout.LengthLd > 0.0 && item13.FoundationLayout.WidthBd > 0.0)
			{
				SVX9getjnRV(num39, num40 + 18.0, $"{item13.FoundationLayout.LengthLd:F0}x{item13.FoundationLayout.WidthBd:F0}", 9.0, Colors.LightGray, bool_6: false, 0.0, checkPlanCanvas);
			}
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(231, 76, 60));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromRgb(243, 156, 18));
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromRgb(39, 174, 96));
		SolidColorBrush solidColorBrush4 = new SolidColorBrush(Color.FromRgb(52, 152, 219));
		SolidColorBrush solidColorBrush5 = new SolidColorBrush(Color.FromRgb(149, 165, 166));
		SolidColorBrush solidColorBrush6 = new SolidColorBrush(Color.FromRgb(192, 57, 43));
		double num45 = ((((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).Pile == null || ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).Pile.Diameter <= 0.0) ? 0.3 : (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).Pile.Diameter / 1000.0));
		double num46 = Math.Max(4.0, num45 * c3ZDoB2mckH * bQP9guAA2LM / 2.0);
		if (((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ShowCheckText)
		{
			foreach (PileFootingPointResult item15 in list5)
			{
				double num47 = w9H9g1mB2HM(item15.X);
				double num48 = qvZ9g7W6Nwm(item15.Y);
				bool flag = item15.StatusNho == "BỊ NHỔ";
				bool flag2 = item15.StatusCat == "KHÔNG ĐẠT";
				SolidColorBrush solidColorBrush7;
				SolidColorBrush fill4;
				if (!flag)
				{
					if (item15.RatioNen <= 1.0)
					{
						if (item15.RatioNen < 0.85)
						{
							if (item15.RatioNen < 0.7)
							{
								if (item15.RatioNen < 0.5)
								{
									solidColorBrush7 = solidColorBrush5;
									fill4 = new SolidColorBrush(Color.FromArgb(40, 149, 165, 166));
								}
								else
								{
									solidColorBrush7 = solidColorBrush4;
									fill4 = new SolidColorBrush(Color.FromArgb(60, 52, 152, 219));
								}
							}
							else
							{
								solidColorBrush7 = solidColorBrush3;
								fill4 = new SolidColorBrush(Color.FromArgb(80, 39, 174, 96));
							}
						}
						else
						{
							solidColorBrush7 = solidColorBrush2;
							fill4 = new SolidColorBrush(Color.FromArgb(100, 243, 156, 18));
						}
					}
					else
					{
						solidColorBrush7 = solidColorBrush;
						fill4 = new SolidColorBrush(Color.FromArgb(140, 231, 76, 60));
					}
				}
				else
				{
					solidColorBrush7 = solidColorBrush6;
					fill4 = new SolidColorBrush(Color.FromArgb(120, 192, 57, 43));
				}
				Ellipse element5 = new Ellipse
				{
					Width = num46 * 2.0,
					Height = num46 * 2.0,
					Stroke = solidColorBrush7,
					StrokeThickness = 1.5,
					Fill = fill4,
					ToolTip = (item15.Details ?? item15.DrawingText)
				};
				Canvas.SetLeft(element5, num47 - num46);
				Canvas.SetTop(element5, num48 - num46);
				checkPlanCanvas.Children.Add(element5);
				if (flag2 && !flag)
				{
					Ellipse element6 = new Ellipse
					{
						Width = num46 * 2.0 + 6.0,
						Height = num46 * 2.0 + 6.0,
						Stroke = solidColorBrush,
						StrokeThickness = 1.5,
						StrokeDashArray = new DoubleCollection { 3.0, 2.0 },
						Fill = Brushes.Transparent
					};
					Canvas.SetLeft(element6, num47 - num46 - 3.0);
					Canvas.SetTop(element6, num48 - num46 - 3.0);
					checkPlanCanvas.Children.Add(element6);
					SVX9getjnRV(num47 + num46, num48 + num46 - 4.0, "Q!", 8.0, Color.FromRgb(231, 76, 60), bool_6: false, 0.0, checkPlanCanvas);
				}
				string value3 = $"{item15.RatioNen * 100.0:F0}%";
				string text2 = $"{item15.PointName}\n{item15.NdMax + ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).CheckWPile:F0}kN\n{value3}";
				TextBlock element7 = new TextBlock
				{
					Text = text2,
					FontSize = 9.0,
					Foreground = solidColorBrush7,
					TextAlignment = TextAlignment.Center,
					LineHeight = 12.0
				};
				Canvas.SetLeft(element7, num47 + num46 + 2.0);
				Canvas.SetTop(element7, num48 - num46);
				checkPlanCanvas.Children.Add(element7);
			}
		}
		int num49 = 0;
		int num50 = 0;
		int num51 = 0;
		int num52 = 0;
		int num53 = 0;
		int num54 = 0;
		int num55 = 0;
		foreach (PileFootingPointResult item16 in list5)
		{
			if (!(item16.StatusNho == "BỊ NHỔ"))
			{
				if (item16.RatioNen <= 1.0)
				{
					if (item16.RatioNen < 0.85)
					{
						if (item16.RatioNen < 0.7)
						{
							if (item16.RatioNen < 0.5)
							{
								num53++;
							}
							else
							{
								num52++;
							}
						}
						else
						{
							num51++;
						}
					}
					else
					{
						num50++;
					}
				}
				else
				{
					num49++;
				}
				if (item16.StatusCat == "KHÔNG ĐẠT")
				{
					num55++;
				}
			}
			else
			{
				num54++;
			}
		}
		int count = list5.Count;
		double num56 = actualWidth - 220.0;
		double num57 = 10.0;
		double num58 = 210.0;
		double height = 220.0;
		Rectangle element8 = new Rectangle
		{
			Width = num58,
			Height = height,
			Fill = new SolidColorBrush(Color.FromArgb(210, 30, 39, 50)),
			Stroke = new SolidColorBrush(Color.FromArgb(150, 100, 100, 100)),
			StrokeThickness = 1.0,
			RadiusX = 6.0,
			RadiusY = 6.0
		};
		Canvas.SetLeft(element8, num56);
		Canvas.SetTop(element8, num57);
		checkPlanCanvas.Children.Add(element8);
		TextBlock element9 = new TextBlock
		{
			Text = $"Hiệu suất ({count} cọc)",
			FontSize = 11.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = new SolidColorBrush(Colors.White)
		};
		Canvas.SetLeft(element9, num56 + 10.0);
		Canvas.SetTop(element9, 18.0);
		checkPlanCanvas.Children.Add(element9);
		(SolidColorBrush, string, string, int)[] array = new (SolidColorBrush, string, string, int)[7]
		{
			(solidColorBrush, "> 100%", "Vượt tải", num49),
			(solidColorBrush2, "85-100%", "Gần giới hạn", num50),
			(solidColorBrush3, "70-85%", "Tối ưu", num51),
			(solidColorBrush4, "50-70%", "Dư nhiều", num52),
			(solidColorBrush5, "< 50%", "Lãng phí", num53),
			(solidColorBrush6, "—", "Bị nhổ", num54),
			(solidColorBrush, "Q!", "Lỗi cắt", num55)
		};
		for (int num59 = 0; num59 < array.Length; num59++)
		{
			double num60 = num57 + 30.0 + (double)(num59 * 25);
			(SolidColorBrush, string, string, int) tuple = array[num59];
			SolidColorBrush item = tuple.Item1;
			string item2 = tuple.Item2;
			string item3 = tuple.Item3;
			int item4 = tuple.Item4;
			Ellipse element10 = new Ellipse
			{
				Width = 10.0,
				Height = 10.0,
				Fill = item
			};
			Canvas.SetLeft(element10, num56 + 10.0);
			Canvas.SetTop(element10, num60 + 2.0);
			checkPlanCanvas.Children.Add(element10);
			TextBlock element11 = new TextBlock
			{
				Text = item2,
				FontSize = 10.0,
				Foreground = item,
				FontWeight = FontWeights.SemiBold
			};
			Canvas.SetLeft(element11, num56 + 26.0);
			Canvas.SetTop(element11, num60);
			checkPlanCanvas.Children.Add(element11);
			TextBlock element12 = new TextBlock
			{
				Text = item3,
				FontSize = 10.0,
				Foreground = new SolidColorBrush(Color.FromRgb(180, 180, 180))
			};
			Canvas.SetLeft(element12, num56 + 86.0);
			Canvas.SetTop(element12, num60);
			checkPlanCanvas.Children.Add(element12);
			SolidColorBrush foreground = ((item4 > 0) ? item : new SolidColorBrush(Color.FromRgb(80, 80, 80)));
			TextBlock element13 = new TextBlock
			{
				Text = item4.ToString(),
				FontSize = 10.0,
				Foreground = foreground,
				FontWeight = FontWeights.Bold,
				TextAlignment = TextAlignment.Right,
				Width = 24.0
			};
			Canvas.SetLeft(element13, num56 + num58 - 36.0);
			Canvas.SetTop(element13, num60);
			checkPlanCanvas.Children.Add(element13);
		}
		return;
		IL_2439:
		list5 = (List<PileFootingPointResult>)obj;
		ObservableCollection<FoundationCheckResult> modelFoundations = ((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).ModelFoundations;
		if (modelFoundations == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = modelFoundations.ToList();
			if (obj2 != null)
			{
				goto IL_2454;
			}
		}
		obj2 = new List<FoundationCheckResult>();
		goto IL_2454;
	}

	private void lQW9gNnJqBY(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: FilterItem dataContext } checkBox))
		{
			return;
		}
		ListBox tab6ComboListBox = Tab6ComboListBox;
		if (tab6ComboListBox == null || !tab6ComboListBox.SelectedItems.Contains(dataContext))
		{
			return;
		}
		bool valueOrDefault = checkBox.IsChecked == true;
		foreach (FilterItem item in tab6ComboListBox.SelectedItems.OfType<FilterItem>())
		{
			item.IsChecked = valueOrDefault;
		}
	}

	private void eLe9gcPAtyV(object sender, SelectionChangedEventArgs e)
	{
		if (Dfe9gZ3XZvi != null && (sender as ComboBox)?.SelectedItem is string text && !string.IsNullOrEmpty(text))
		{
			((TinhMongCocRobotViewModel)Dfe9gZ3XZvi).NqC97PNKc0D(text);
			TwY9gjUqYH7();
		}
	}


	[CompilerGenerated]
	private void dT79gT7skIY(object? sender, NotifyCollectionChangedEventArgs e)
	{
		TPI9qkheAfA();
	}

	[CompilerGenerated]
	private void LoB9g389D6l(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedCheckResult")
		{
			dDU9qzwpJcI();
			gDg9gCQmQeK();
		}
		if (e.PropertyName == "ShowGrid" || e.PropertyName == "ShowBeams" || e.PropertyName == "ShowBeamMark" || e.PropertyName == "ShowBeamSize" || e.PropertyName == "GradeBeamsUpdated" || e.PropertyName == "ShowColumns" || e.PropertyName == "ShowSlabs" || e.PropertyName == "ShowRobotSlabs" || e.PropertyName == "ShowFoundationMark" || e.PropertyName == "ShowCheckText")
		{
			gDg9gCQmQeK();
			TwY9gjUqYH7();
		}
		if (e.PropertyName == "PileCheckResults")
		{
			TW79gfM6ZrB = false;
			TwY9gjUqYH7();
		}
		if (e.PropertyName == "RefreshEtabsCanvas")
		{
			TW79gfM6ZrB = false;
			TwY9gjUqYH7();
		}
	}

	internal static bool cBMeWW6sctUW7NfvJp6j()
	{
		return mJr41i6sNeU9oEOjhPgo == null;
	}
}
