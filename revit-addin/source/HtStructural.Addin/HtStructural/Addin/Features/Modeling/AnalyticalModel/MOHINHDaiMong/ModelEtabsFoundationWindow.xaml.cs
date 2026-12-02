using System;
using System.CodeDom.Compiler;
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
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.MOHINHDaiMong;

public partial class ModelEtabsFoundationWindow : BaseWindow, IComponentConnector
{
	private object fAWmAbxBShY;

	private double qaHmAvWqOy4 = 1.0;

	private double G7YmABhAIlu;

	private double bQMmAGbyxoB;

	private bool FrumAh46j7E;

	private Point RGvmAwS9kLF;

	private bool lWQmAQjt9fn;

	private double oO7mA6iwPMu;

	private double CZ8mArmfXHV;

	private double xIKmAXWu3sf;

	private double infmA0hQlaa;

	private Func<double, double> ws0mA2KQ6u3;

	private Func<double, double> qTtmAfHDwC7;

	private Func<double, double> O6VmAI5SgVo;

	private Func<double, double> HVimAyIASCl;

	private bool h34mAS7BNnw;

	private Point cu7mAWEWsvw;

	private bool AFRmA8oajcC;

	private static object dt4sUM6QhptiiTlfPInV;

	public ModelEtabsFoundationWindow(ModelEtabsFoundationViewModel modelEtabsFoundationViewModel_0)
	{
		InitializeComponent();
		fAWmAbxBShY = modelEtabsFoundationViewModel_0;
		DataContext = fAWmAbxBShY;
		((ModelEtabsFoundationViewModel)fAWmAbxBShY).OnEtabsDataLoaded += XngmAsmu49V;
		((ObservableObject)fAWmAbxBShY).PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			OGkmAPKZ3WO();
			if (e.PropertyName == "ShowGrid" || e.PropertyName == "ShowColumns" || e.PropertyName == "ShowBeams" || e.PropertyName == "ShowSlabs" || e.PropertyName == "IsPlacingMode")
			{
				ASJmALmt2uV();
			}
		};
		((ModelEtabsFoundationViewModel)fAWmAbxBShY).CloseCommand = new RelayCommand((object object_3) =>
		{
			Close();
		});
		((UIElement)PlanCanvas).MouseDown += pn8mAMhpCEO;
		((UIElement)PlanCanvas).MouseUp += FWhmA9AbAYB;
	}

	private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)e.Key != 69 || (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)0)
		{
			if ((int)e.Key == 32)
			{
				if (((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.Count > 0)
				{
					((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.Clear();
					ASJmALmt2uV();
				}
				e.Handled = true;
			}
		}
		else
		{
			if (((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.Count > 0)
			{
				((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.RemoveAt(((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.Count - 1);
				ASJmALmt2uV();
			}
			e.Handled = true;
		}
	}

	private void KLFmkpEfQ3g(object sender, RoutedEventArgs e)
	{
		((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.Clear();
		ASJmALmt2uV();
	}

	private void mwumktIgsrL()
	{
		((Selector)lbFoundations).SelectionChanged -= KMBmkzbepku;
		((ItemsControl)lbFoundations).Items.Clear();
		for (int i = 0; i < ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.Count; i++)
		{
			PileCapFootprint pileCapFootprint2 = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations[i];
			string value = pileCapFootprint2.Piles.Count.ToString();
			string value2 = (string.IsNullOrEmpty(pileCapFootprint2.ColumnName) ? "???" : pileCapFootprint2.ColumnName);
			((ItemsControl)lbFoundations).Items.Add($"[{i + 1}] Cột {value2}: Đài {value} cọc | ({pileCapFootprint2.CenterX:F2}, {pileCapFootprint2.CenterY:F2})");
		}
		if (((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedFoundationIndex >= 0 && ((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedFoundationIndex < ((ItemsControl)lbFoundations).Items.Count)
		{
			((Selector)lbFoundations).SelectedIndex = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedFoundationIndex;
		}
		((Selector)lbFoundations).SelectionChanged += KMBmkzbepku;
	}

	private void KMBmkzbepku(object sender, SelectionChangedEventArgs e)
	{
		((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedFoundationIndex = ((Selector)lbFoundations).SelectedIndex;
		ASJmALmt2uV();
	}

	private void xR9mAVc2jJK(object sender, RoutedEventArgs e)
	{
		int selectedFoundationIndex = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedFoundationIndex;
		if (selectedFoundationIndex >= 0 && selectedFoundationIndex < ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.Count)
		{
			((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.RemoveAt(selectedFoundationIndex);
			((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedFoundationIndex = -1;
			ASJmALmt2uV();
		}
	}

	private void ST7mAnAEPpF(object sender, RoutedEventArgs e)
	{
		int selectedFoundationIndex = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedFoundationIndex;
		if (selectedFoundationIndex >= 0 && selectedFoundationIndex < ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.Count)
		{
			PileCapFootprint pileCapFootprint2 = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations[selectedFoundationIndex];
			double columnX = pileCapFootprint2.ColumnX;
			double columnY = pileCapFootprint2.ColumnY;
			((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.RemoveAt(selectedFoundationIndex);
			HgemAmBsbOS(columnX, columnY, pileCapFootprint2.ColumnName);
			((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedFoundationIndex = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.Count - 1;
			ASJmALmt2uV();
		}
	}

	private void XngmAsmu49V(object sender, EventArgs e)
	{
		lWQmAQjt9fn = false;
		ASJmALmt2uV();
		OGkmAPKZ3WO();
	}

	private void PtNmAHKmLXS(object sender, SizeChangedEventArgs e)
	{
		ASJmALmt2uV();
	}

	private void uEumAU0ISFK(object sender, SizeChangedEventArgs e)
	{
		OGkmAPKZ3WO();
	}

	private void ASJmALmt2uV()
	{
		//IL_22eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1330: Unknown result type (might be due to invalid IL or missing references)
		if (PlanCanvas == null)
		{
			return;
		}
		((Panel)PlanCanvas).Children.Clear();
		if (((ModelEtabsFoundationViewModel)fAWmAbxBShY).GridLinesX.Count <= 0 && ((ModelEtabsFoundationViewModel)fAWmAbxBShY).GridLinesY.Count <= 0 && ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Columns.Count <= 0 && ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Beams.Count <= 0 && ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Slabs.Count <= 0 && ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.Count <= 0)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)PlanCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)PlanCanvas).ActualHeight;
		if (actualWidth < 50.0 || !(actualHeight >= 50.0))
		{
			return;
		}
		List<double> list = new List<double>();
		List<double> list2 = new List<double>();
		foreach (dynamic item in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).GridLinesX)
		{
			list.Add((double)item.Value);
		}
		foreach (dynamic item2 in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).GridLinesY)
		{
			list2.Add((double)item2.Value);
		}
		foreach (dynamic column in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Columns)
		{
			list.Add((double)column.X);
			list2.Add((double)column.Y);
		}
		foreach (dynamic beam in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Beams)
		{
			list.Add((double)beam.StartX);
			list.Add((double)beam.EndX);
			list2.Add((double)beam.StartY);
			list2.Add((double)beam.EndY);
		}
		foreach (dynamic slab in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Slabs)
		{
			foreach (dynamic item3 in slab.BoundaryPoints)
			{
				list.Add(item3.Item1);
				list2.Add(item3.Item2);
			}
		}
		foreach (PileCapFootprint tempFoundation in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations)
		{
			foreach (FoundationProfilePoint item4 in tempFoundation.Profile)
			{
				list.Add(item4.X);
				list2.Add(item4.Y);
			}
		}
		if (!list.Any() || !list2.Any())
		{
			return;
		}
		double dRXvkn8Ml2J = list.Min();
		double num = list.Max();
		double num2 = list2.Min();
		double YnkvkUuiOM1 = list2.Max();
		double num3 = num - dRXvkn8Ml2J;
		double num4 = YnkvkUuiOM1 - num2;
		if (!(num3 >= 0.001))
		{
			num3 = 1.0;
		}
		if (!(num4 >= 0.001))
		{
			num4 = 1.0;
		}
		if (!lWQmAQjt9fn)
		{
			oO7mA6iwPMu = dRXvkn8Ml2J;
			xIKmAXWu3sf = num;
			CZ8mArmfXHV = num2;
			infmA0hQlaa = YnkvkUuiOM1;
			G7YmABhAIlu = 0.0;
			bQMmAGbyxoB = 0.0;
			qaHmAvWqOy4 = 1.0;
			lWQmAQjt9fn = true;
		}
		double zykvkVBfnsf = 80.0;
		double num5 = 40.0;
		double yxMvkHjPWNm = 60.0;
		double num6 = 40.0;
		double num7 = actualWidth - zykvkVBfnsf - num5;
		double num8 = actualHeight - yxMvkHjPWNm - num6;
		if (!(num7 >= 50.0) || !(num8 >= 50.0))
		{
			return;
		}
		double qAbvksUhSBh = Math.Min(num7 / num3, num8 / num4);
		ws0mA2KQ6u3 = (double x) => G7YmABhAIlu + (zykvkVBfnsf + (x - dRXvkn8Ml2J) * qAbvksUhSBh) * qaHmAvWqOy4;
		qTtmAfHDwC7 = (double y) => bQMmAGbyxoB + (yxMvkHjPWNm + (YnkvkUuiOM1 - y) * qAbvksUhSBh) * qaHmAvWqOy4;
		O6VmAI5SgVo = (double sx) => (sx / qaHmAvWqOy4 - G7YmABhAIlu / qaHmAvWqOy4 - zykvkVBfnsf) / qAbvksUhSBh + dRXvkn8Ml2J;
		HVimAyIASCl = (double sy) => YnkvkUuiOM1 - (sy / qaHmAvWqOy4 - bQMmAGbyxoB / qaHmAvWqOy4 - yxMvkHjPWNm) / qAbvksUhSBh;
		List<double> list3 = new List<double>();
		List<string> list4 = new List<string>();
		foreach (dynamic item5 in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).GridLinesX)
		{
			list3.Add((double)item5.Value);
			list4.Add((string)item5.Name);
		}
		List<double> list5 = new List<double>();
		List<string> list6 = new List<string>();
		foreach (dynamic item6 in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).GridLinesY)
		{
			list5.Add((double)item6.Value);
			list6.Add((string)item6.Name);
		}
		Color color = Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		Color color2 = Color.FromArgb(180, 200, 200, 200);
		double num9 = 14.0;
		if (((ModelEtabsFoundationViewModel)fAWmAbxBShY).ShowGrid)
		{
			for (int num10 = 0; num10 < list3.Count; num10++)
			{
				double arg = list3[num10];
				string text = ((num10 >= list4.Count) ? (num10 + 1).ToString() : list4[num10]);
				double num11 = ws0mA2KQ6u3(arg);
				double num12 = qTtmAfHDwC7(YnkvkUuiOM1) - 30.0;
				double double_ = qTtmAfHDwC7(num2) + 20.0;
				double num13 = num12 - 55.0;
				vM4mAjfurLS(num11, num13, num11, double_, new SolidColorBrush(color), 0.5);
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
				AddText(num11, num13, text, 10.0, Colors.White, centerAlign: true);
			}
			var list7 = (from item in list5.Select((double val3, int idx2) => new
				{
					val = val3,
					idx = idx2
				})
				orderby item.val descending
				select item).ToList();
			int num14 = 0;
			foreach (var item7 in list7)
			{
				double val = item7.val;
				int idx = item7.idx;
				string text2 = ((idx >= list6.Count) ? ((char)(65 + num14)).ToString() : list6[idx]);
				num14++;
				double num15 = qTtmAfHDwC7(val);
				double num16 = ws0mA2KQ6u3(dRXvkn8Ml2J) - 30.0;
				double double_2 = ws0mA2KQ6u3(num) + 20.0;
				double num17 = num16 - 50.0;
				vM4mAjfurLS(num17, num15, double_2, num15, new SolidColorBrush(color), 0.5);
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
				AddText(num17, num15, text2, 10.0, Colors.White, centerAlign: true);
			}
			if (list3.Count > 1)
			{
				double num18 = qTtmAfHDwC7(YnkvkUuiOM1) - 50.0;
				for (int num19 = 1; num19 < list3.Count; num19++)
				{
					double num20 = ws0mA2KQ6u3(list3[num19 - 1]);
					double num21 = ws0mA2KQ6u3(list3[num19]);
					double value = Math.Abs(list3[num19] - list3[num19 - 1]);
					if (!(Math.Abs(num21 - num20) < 20.0))
					{
						vM4mAjfurLS(num20, num18, num21, num18, new SolidColorBrush(color2), 0.8);
						vM4mAjfurLS(num20, num18 - 4.0, num20, num18 + 4.0, new SolidColorBrush(color2), 0.8);
						vM4mAjfurLS(num21, num18 - 4.0, num21, num18 + 4.0, new SolidColorBrush(color2), 0.8);
						AddText((num20 + num21) / 2.0, num18 - 12.0, $"{value:F2}m", 9.0, color2, centerAlign: true);
					}
				}
			}
			if (list5.Count > 1)
			{
				double num22 = ws0mA2KQ6u3(dRXvkn8Ml2J) - 50.0;
				for (int num23 = 1; num23 < list5.Count; num23++)
				{
					double num24 = qTtmAfHDwC7(list5[num23 - 1]);
					double num25 = qTtmAfHDwC7(list5[num23]);
					double value2 = Math.Abs(list5[num23] - list5[num23 - 1]);
					if (Math.Abs(num24 - num25) >= 20.0)
					{
						vM4mAjfurLS(num22, num25, num22, num24, new SolidColorBrush(color2), 0.8);
						vM4mAjfurLS(num22 - 4.0, num24, num22 + 4.0, num24, new SolidColorBrush(color2), 0.8);
						vM4mAjfurLS(num22 - 4.0, num25, num22 + 4.0, num25, new SolidColorBrush(color2), 0.8);
						AddText(num22 - 8.0, (num24 + num25) / 2.0, $"{value2:F2}m", 9.0, color2, centerAlign: true, 90.0);
					}
				}
			}
		}
		if (((ModelEtabsFoundationViewModel)fAWmAbxBShY).ShowSlabs)
		{
			SolidColorBrush fill = new SolidColorBrush(Color.FromArgb(25, 100, 200, byte.MaxValue));
			SolidColorBrush stroke = new SolidColorBrush(Color.FromArgb(80, 100, 200, byte.MaxValue));
			foreach (dynamic slab2 in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Slabs)
			{
				dynamic val2 = slab2.BoundaryPoints;
				if (val2.Count < 3)
				{
					continue;
				}
				Polygon polygon = new Polygon
				{
					Fill = fill,
					Stroke = stroke,
					StrokeThickness = 0.8
				};
				foreach (dynamic item8 in val2)
				{
					polygon.Points.Add(new Point(ws0mA2KQ6u3(item8.Item1), qTtmAfHDwC7(item8.Item2)));
				}
				((Panel)PlanCanvas).Children.Add(polygon);
			}
		}
		if (((ModelEtabsFoundationViewModel)fAWmAbxBShY).ShowBeams)
		{
			SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 183, 77));
			foreach (dynamic beam2 in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Beams)
			{
				vM4mAjfurLS(ws0mA2KQ6u3((double)beam2.StartX), qTtmAfHDwC7((double)beam2.StartY), ws0mA2KQ6u3((double)beam2.EndX), qTtmAfHDwC7((double)beam2.EndY), brush_, 3.0);
			}
		}
		if (((ModelEtabsFoundationViewModel)fAWmAbxBShY).ShowColumns)
		{
			SolidColorBrush fill2 = new SolidColorBrush(Color.FromArgb(180, 120, 120, 120));
			SolidColorBrush stroke2 = new SolidColorBrush(Color.FromArgb(220, 200, 200, 200));
			double num26 = Math.Min(Math.Max(14.0 * qaHmAvWqOy4, 8.0), 30.0);
			foreach (dynamic column2 in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Columns)
			{
				double num27 = ws0mA2KQ6u3((double)column2.X);
				double num28 = qTtmAfHDwC7((double)column2.Y);
				double num29 = num26;
				double num30 = num26;
				double num31 = (double)column2.Width;
				double num32 = (double)column2.Height;
				if (num31 > 0.0 && num32 > 0.0)
				{
					num30 = Math.Max(num29 * (num32 / num31), 6.0);
				}
				Rectangle element3 = new Rectangle
				{
					Width = num29,
					Height = num30,
					Fill = fill2,
					Stroke = stroke2,
					StrokeThickness = 1.2
				};
				Canvas.SetLeft(element3, num27 - num29 / 2.0);
				Canvas.SetTop(element3, num28 - num30 / 2.0);
				((Panel)PlanCanvas).Children.Add(element3);
				string text3 = (string)column2.Name;
				if (!string.IsNullOrEmpty(text3))
				{
					AddText(num27 + num29 / 2.0 + 4.0, num28 - 8.0, text3, 10.0, Color.FromRgb(200, 200, 200));
				}
			}
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromArgb(100, 0, 150, byte.MaxValue));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromRgb(0, 150, byte.MaxValue));
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, 0));
		SolidColorBrush fill3 = new SolidColorBrush(Colors.Red);
		for (int num33 = 0; num33 < ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.Count; num33++)
		{
			PileCapFootprint pileCapFootprint2 = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations[num33];
			bool flag = num33 == ((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedFoundationIndex;
			if (pileCapFootprint2.Profile.Count >= 3)
			{
				Polygon polygon2 = new Polygon
				{
					Fill = ((!flag) ? solidColorBrush : new SolidColorBrush(Color.FromArgb(60, byte.MaxValue, byte.MaxValue, 0))),
					Stroke = (flag ? solidColorBrush3 : solidColorBrush2),
					StrokeThickness = (flag ? 3 : 2)
				};
				foreach (FoundationProfilePoint item9 in pileCapFootprint2.Profile)
				{
					polygon2.Points.Add(new Point(ws0mA2KQ6u3(item9.X), qTtmAfHDwC7(item9.Y)));
				}
				((Panel)PlanCanvas).Children.Add(polygon2);
			}
			foreach (FoundationPileItem pile in pileCapFootprint2.Piles)
			{
				double num34 = Math.Max(pile.Diameter * qAbvksUhSBh * qaHmAvWqOy4, 6.0);
				double num35 = ws0mA2KQ6u3(pile.X);
				double num36 = qTtmAfHDwC7(pile.Y);
				Ellipse element4 = new Ellipse
				{
					Width = num34,
					Height = num34,
					Fill = fill3,
					Stroke = Brushes.DarkRed,
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element4, num35 - num34 / 2.0);
				Canvas.SetTop(element4, num36 - num34 / 2.0);
				((Panel)PlanCanvas).Children.Add(element4);
			}
		}
		mwumktIgsrL();
	}

	private void P6mmACkDnx8(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)PlanCanvas);
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = (position.X - G7YmABhAIlu) / qaHmAvWqOy4;
		double num3 = (position.Y - bQMmAGbyxoB) / qaHmAvWqOy4;
		qaHmAvWqOy4 *= num;
		G7YmABhAIlu = position.X - num2 * qaHmAvWqOy4;
		bQMmAGbyxoB = position.Y - num3 * qaHmAvWqOy4;
		ASJmALmt2uV();
	}

	private void zRymAiTQLtF(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		FrumAh46j7E = true;
		RGvmAwS9kLF = e.GetPosition((IInputElement)PlanCanvas);
		((UIElement)PlanCanvas).CaptureMouse();
	}

	private void mM3mAeTnj6N(object sender, MouseButtonEventArgs e)
	{
		FrumAh46j7E = false;
		((UIElement)PlanCanvas).ReleaseMouseCapture();
	}

	private void QV1mAlE4Wlb(object sender, MouseEventArgs e)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (!FrumAh46j7E)
		{
			if (h34mAS7BNnw && ws0mA2KQ6u3 != null)
			{
				ASJmALmt2uV();
				Point position = e.GetPosition((IInputElement)PlanCanvas);
				WSbmATIH1Nx(cu7mAWEWsvw, position);
				MXimA3tjD2F(cu7mAWEWsvw, position);
			}
		}
		else
		{
			Point position2 = e.GetPosition((IInputElement)PlanCanvas);
			G7YmABhAIlu += position2.X - RGvmAwS9kLF.X;
			bQMmAGbyxoB += position2.Y - RGvmAwS9kLF.Y;
			RGvmAwS9kLF = position2;
			ASJmALmt2uV();
		}
	}

	private void pn8mAMhpCEO(object sender, MouseButtonEventArgs e)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Left && !FrumAh46j7E && O6VmAI5SgVo != null && HVimAyIASCl != null)
		{
			h34mAS7BNnw = true;
			cu7mAWEWsvw = e.GetPosition((IInputElement)PlanCanvas);
		}
	}

	private void FWhmA9AbAYB(object sender, MouseButtonEventArgs e)
	{
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton != MouseButton.Left || O6VmAI5SgVo == null || HVimAyIASCl == null)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)PlanCanvas);
		double num = 0.0;
		double num2 = 0.0;
		if (h34mAS7BNnw)
		{
			num = Math.Abs(position.X - cu7mAWEWsvw.X);
			num2 = Math.Abs(position.Y - cu7mAWEWsvw.Y);
		}
		bool num3 = !h34mAS7BNnw || (num < 10.0 && num2 < 10.0);
		h34mAS7BNnw = false;
		if (num3)
		{
			O6VmAI5SgVo(position.X);
			HVimAyIASCl(position.Y);
			int num4 = -1;
			double num5 = double.MaxValue;
			for (int i = 0; i < ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.Count; i++)
			{
				PileCapFootprint pileCapFootprint2 = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations[i];
				double num6 = ws0mA2KQ6u3(pileCapFootprint2.CenterX);
				double num7 = qTtmAfHDwC7(pileCapFootprint2.CenterY);
				double num8 = Math.Sqrt(Math.Pow(num6 - position.X, 2.0) + Math.Pow(num7 - position.Y, 2.0));
				if (!(num8 >= num5))
				{
					num5 = num8;
					num4 = i;
				}
			}
			double double_ = 0.0;
			double double_2 = 0.0;
			string string_ = "";
			double num9 = double.MaxValue;
			bool flag = false;
			if (((ModelEtabsFoundationViewModel)fAWmAbxBShY).Columns != null)
			{
				foreach (dynamic column in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Columns)
				{
					double num10 = (double)column.X;
					double num11 = (double)column.Y;
					double num12 = ws0mA2KQ6u3(num10);
					double num13 = qTtmAfHDwC7(num11);
					double num14 = Math.Sqrt(Math.Pow(num12 - position.X, 2.0) + Math.Pow(num13 - position.Y, 2.0));
					if (!(num14 < num9))
					{
						continue;
					}
					bool flag2 = false;
					foreach (PileCapFootprint tempFoundation in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations)
					{
						if (Math.Abs(tempFoundation.CenterX - num10) < 0.01 && !(Math.Abs(tempFoundation.CenterY - num11) >= 0.01))
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						num9 = num14;
						double_ = num10;
						double_2 = num11;
						string_ = (string)column.Name;
						flag = true;
					}
				}
			}
			double num15 = 25.0;
			if (num4 < 0 || !(num5 <= num9) || !(num5 < num15))
			{
				if (!flag || !(num9 < num15))
				{
					((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedFoundationIndex = -1;
				}
				else
				{
					HgemAmBsbOS(double_, double_2, string_);
					((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedFoundationIndex = -1;
				}
			}
			else
			{
				((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedFoundationIndex = num4;
			}
			ASJmALmt2uV();
			return;
		}
		double num16 = Math.Min(O6VmAI5SgVo(cu7mAWEWsvw.X), O6VmAI5SgVo(position.X));
		double num17 = Math.Max(O6VmAI5SgVo(cu7mAWEWsvw.X), O6VmAI5SgVo(position.X));
		double num18 = Math.Min(HVimAyIASCl(cu7mAWEWsvw.Y), HVimAyIASCl(position.Y));
		double num19 = Math.Max(HVimAyIASCl(cu7mAWEWsvw.Y), HVimAyIASCl(position.Y));
		if (!((ModelEtabsFoundationViewModel)fAWmAbxBShY).IsPlacingMode)
		{
			int num20 = -1;
			for (int j = 0; j < ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.Count; j++)
			{
				PileCapFootprint pileCapFootprint3 = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations[j];
				if (!(pileCapFootprint3.CenterX < num16) && pileCapFootprint3.CenterX <= num17 && pileCapFootprint3.CenterY >= num18 && pileCapFootprint3.CenterY <= num19)
				{
					num20 = j;
					break;
				}
			}
			if (num20 >= 0)
			{
				((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedFoundationIndex = num20;
			}
		}
		else
		{
			if (((ModelEtabsFoundationViewModel)fAWmAbxBShY).Columns == null || ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Columns.Count == 0)
			{
				return;
			}
			int num21 = 0;
			foreach (dynamic column2 in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Columns)
			{
				double num22 = (double)column2.X;
				double num23 = (double)column2.Y;
				if (!(num22 >= num16) || !(num22 <= num17) || !(num23 >= num18) || !(num23 <= num19))
				{
					continue;
				}
				bool flag3 = false;
				foreach (PileCapFootprint tempFoundation2 in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations)
				{
					if (Math.Abs(tempFoundation2.CenterX - num22) < 0.01 && !(Math.Abs(tempFoundation2.CenterY - num23) >= 0.01))
					{
						flag3 = true;
						break;
					}
				}
				if (!flag3)
				{
					HgemAmBsbOS(num22, num23, (string)column2.Name);
					num21++;
				}
			}
			if (num21 > 0)
			{
				((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedFoundationIndex = -1;
			}
		}
		ASJmALmt2uV();
	}

	private dynamic nLSmAxkYMRG(Point point_2)
	{
		if (((ModelEtabsFoundationViewModel)fAWmAbxBShY).Columns == null || ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Columns.Count == 0)
		{
			return null;
		}
		double num = double.MaxValue;
		object result = null;
		foreach (dynamic column in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Columns)
		{
			double num2 = ws0mA2KQ6u3((double)column.X);
			double num3 = qTtmAfHDwC7((double)column.Y);
			double num4 = Math.Sqrt(Math.Pow(point_2.X - num2, 2.0) + Math.Pow(point_2.Y - num3, 2.0));
			if (num4 < num)
			{
				num = num4;
				result = column;
			}
		}
		return result;
	}

	private void HgemAmBsbOS(double double_6, double double_7, string string_0)
	{
		try
		{
			int int_ = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedLayoutId + 1;
			double double_8 = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).DistanceAStr) / 1000.0;
			double double_9 = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).MarginBStr) / 1000.0;
			double num = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).PileDiameterStr) / 1000.0;
			int int_2 = int.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).PileCountX);
			int int_3 = int.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).PileCountY);
			double num2 = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).RotationAngleStr);
			(List<(double, double)>, List<(double, double)>) tuple = PileGroupGeometryHelper.KbmmogWgwym(int_, double_8, double_9, num, int_2, int_3);
			double num3 = 0.0;
			double num4 = 0.0;
			if (((ModelEtabsFoundationViewModel)fAWmAbxBShY).IsOffsetMode)
			{
				(num3, num4) = PileGroupGeometryHelper.pJMmoosj4AV(((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedEdgeIndex switch
				{
					0 => "Bottom", 
					3 => "Right", 
					2 => "Left", 
					1 => "Top", 
					_ => "Bottom", 
				}, ((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedPositionIndex switch
				{
					1 => "Middle", 
					2 => "Right", 
					0 => "Left", 
					_ => "Middle", 
				}, tuple.Item1);
			}
			double num5 = num2 * Math.PI / 180.0;
			double num6 = num3 * Math.Cos(num5) - num4 * Math.Sin(num5);
			double num7 = num3 * Math.Sin(num5) + num4 * Math.Cos(num5);
			PileCapFootprint pileCapFootprint2 = new PileCapFootprint
			{
				CenterX = double_6 + num6,
				CenterY = double_7 + num7,
				ColumnX = double_6,
				ColumnY = double_7,
				Width = 2.0,
				Height = 2.0,
				Angle = num2,
				ColumnName = string_0
			};
			foreach (var item in tuple.Item1)
			{
				double num8 = item.Item1 * Math.Cos(num5) - item.Item2 * Math.Sin(num5);
				double num9 = item.Item1 * Math.Sin(num5) + item.Item2 * Math.Cos(num5);
				pileCapFootprint2.Profile.Add(new FoundationProfilePoint(double_6 + num8 + num6, double_7 + num9 + num7));
			}
			foreach (var item2 in tuple.Item2)
			{
				double num10 = item2.Item1 * Math.Cos(num5) - item2.Item2 * Math.Sin(num5);
				double num11 = item2.Item1 * Math.Sin(num5) + item2.Item2 * Math.Cos(num5);
				pileCapFootprint2.Piles.Add(new FoundationPileItem
				{
					X = double_6 + num10 + num6,
					Y = double_7 + num11 + num7,
					Diameter = num
				});
			}
			((ModelEtabsFoundationViewModel)fAWmAbxBShY).TempFoundations.Add(pileCapFootprint2);
		}
		catch (Exception ex)
		{
			MessageBox.Show("PlaceFoundation error: " + ex.Message + "\n" + ex.StackTrace, "DEBUG", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void vM4mAjfurLS(double double_6, double double_7, double double_8, double double_9, Brush brush_0, double double_10)
	{
		((Panel)PlanCanvas).Children.Add(new Line
		{
			X1 = double_6,
			Y1 = double_7,
			X2 = double_8,
			Y2 = double_9,
			Stroke = brush_0,
			StrokeThickness = double_10
		});
	}

	private void AddText(double x, double y, string text, double fontSize, Color color, bool centerAlign = false, double rotation = 0.0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = text,
			FontSize = fontSize,
			Foreground = new SolidColorBrush(color)
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double width = desiredSize.Width;
		desiredSize = textBlock.DesiredSize;
		double height = desiredSize.Height;
		double num;
		double num2;
		if (centerAlign)
		{
			num = x - width / 2.0;
			num2 = y - height / 2.0;
		}
		else
		{
			num = x;
			num2 = y;
		}
		if (Math.Abs(rotation) > 0.1)
		{
			textBlock.RenderTransform = new RotateTransform(rotation, width / 2.0, height / 2.0);
			num += (height - width) / 2.0;
			num2 += (width - height) / 2.0;
		}
		Canvas.SetLeft(textBlock, num);
		Canvas.SetTop(textBlock, num2);
		((Panel)PlanCanvas).Children.Add(textBlock);
	}

	private (List<(double, double)>, List<(double, double)>, double, double)? YDRmANUuOIE()
	{
		try
		{
			int int_ = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedLayoutId + 1;
			double double_ = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).DistanceAStr) / 1000.0;
			double double_2 = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).MarginBStr) / 1000.0;
			double num = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).PileDiameterStr) / 1000.0;
			int int_2 = int.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).PileCountX);
			int int_3 = int.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).PileCountY);
			double num2 = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).RotationAngleStr);
			(List<(double, double)>, List<(double, double)>) tuple = PileGroupGeometryHelper.KbmmogWgwym(int_, double_, double_2, num, int_2, int_3);
			double num3 = num2 * Math.PI / 180.0;
			List<(double, double)> list = new List<(double, double)>();
			foreach (var item5 in tuple.Item1)
			{
				double item = item5.Item1 * Math.Cos(num3) - item5.Item2 * Math.Sin(num3);
				double item2 = item5.Item1 * Math.Sin(num3) + item5.Item2 * Math.Cos(num3);
				list.Add((item, item2));
			}
			List<(double, double)> list2 = new List<(double, double)>();
			foreach (var item6 in tuple.Item2)
			{
				double item3 = item6.Item1 * Math.Cos(num3) - item6.Item2 * Math.Sin(num3);
				double item4 = item6.Item1 * Math.Sin(num3) + item6.Item2 * Math.Cos(num3);
				list2.Add((item3, item4));
			}
			return (list, list2, num, num2);
		}
		catch
		{
			return null;
		}
	}

	private void YHgmAcagvTA(Point point_2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		dynamic val = nLSmAxkYMRG(point_2);
		if (!((val == null) ? true : false))
		{
			double num = (double)val.X;
			double num2 = (double)val.Y;
			aAOmAZOcbBY(num, num2);
			double num3 = ws0mA2KQ6u3(num);
			double num4 = qTtmAfHDwC7(num2);
			Ellipse element = new Ellipse
			{
				Width = 14.0,
				Height = 14.0,
				Fill = Brushes.Transparent,
				Stroke = Brushes.Lime,
				StrokeThickness = 2.5
			};
			Canvas.SetLeft(element, num3 - 7.0);
			Canvas.SetTop(element, num4 - 7.0);
			((Panel)PlanCanvas).Children.Add(element);
		}
	}

	private void WSbmATIH1Nx(Point point_2, Point point_3)
	{
		double length = Math.Min(point_2.X, point_3.X);
		double length2 = Math.Min(point_2.Y, point_3.Y);
		double width = Math.Abs(point_3.X - point_2.X);
		double height = Math.Abs(point_3.Y - point_2.Y);
		Rectangle rectangle = new Rectangle();
		rectangle.Width = width;
		rectangle.Height = height;
		rectangle.Stroke = Brushes.Yellow;
		rectangle.StrokeThickness = 1.5;
		rectangle.StrokeDashArray = new DoubleCollection(new double[2] { 6.0, 3.0 });
		rectangle.Fill = new SolidColorBrush(Color.FromArgb(20, byte.MaxValue, byte.MaxValue, 0));
		Rectangle element = rectangle;
		Canvas.SetLeft(element, length);
		Canvas.SetTop(element, length2);
		((Panel)PlanCanvas).Children.Add(element);
	}

	private void MXimA3tjD2F(Point point_2, Point point_3)
	{
		if (O6VmAI5SgVo == null)
		{
			return;
		}
		double num = Math.Min(O6VmAI5SgVo(point_2.X), O6VmAI5SgVo(point_3.X));
		double num2 = Math.Max(O6VmAI5SgVo(point_2.X), O6VmAI5SgVo(point_3.X));
		double num3 = Math.Min(HVimAyIASCl(point_2.Y), HVimAyIASCl(point_3.Y));
		double num4 = Math.Max(HVimAyIASCl(point_2.Y), HVimAyIASCl(point_3.Y));
		foreach (dynamic column in ((ModelEtabsFoundationViewModel)fAWmAbxBShY).Columns)
		{
			double num5 = (double)column.X;
			double num6 = (double)column.Y;
			if (num5 >= num && num5 <= num2 && num6 >= num3 && num6 <= num4)
			{
				aAOmAZOcbBY(num5, num6);
			}
		}
	}

	private void aAOmAZOcbBY(double double_6, double double_7)
	{
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		(List<(double, double)>, List<(double, double)>, double, double)? tuple = YDRmANUuOIE();
		if (!tuple.HasValue || ws0mA2KQ6u3 == null)
		{
			return;
		}
		(List<(double, double)>, List<(double, double)>, double, double) value = tuple.Value;
		List<(double, double)> item = value.Item1;
		List<(double, double)> item2 = value.Item2;
		double item3 = value.Item3;
		double num = 0.0;
		double num2 = 0.0;
		if (((ModelEtabsFoundationViewModel)fAWmAbxBShY).IsOffsetMode)
		{
			try
			{
				string string_ = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedEdgeIndex switch
				{
					3 => "Right", 
					0 => "Bottom", 
					1 => "Top", 
					2 => "Left", 
					_ => "Bottom", 
				};
				string string_2 = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedPositionIndex switch
				{
					2 => "Right", 
					0 => "Left", 
					1 => "Middle", 
					_ => "Middle", 
				};
				int int_ = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedLayoutId + 1;
				double double_8 = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).DistanceAStr) / 1000.0;
				double double_9 = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).MarginBStr) / 1000.0;
				(num, num2) = PileGroupGeometryHelper.pJMmoosj4AV(string_, string_2, PileGroupGeometryHelper.KbmmogWgwym(int_, double_8, double_9, item3, int.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).PileCountX), int.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).PileCountY)).Item1);
			}
			catch
			{
			}
		}
		SolidColorBrush fill = new SolidColorBrush(Color.FromArgb(50, 0, 200, byte.MaxValue));
		SolidColorBrush stroke = new SolidColorBrush(Color.FromArgb(150, 0, 200, byte.MaxValue));
		if (item.Count >= 3)
		{
			Polygon polygon = new Polygon();
			polygon.Fill = fill;
			polygon.Stroke = stroke;
			polygon.StrokeThickness = 1.5;
			polygon.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 2.0 });
			Polygon polygon2 = polygon;
			foreach (var item4 in item)
			{
				polygon2.Points.Add(new Point(ws0mA2KQ6u3(double_6 + item4.Item1 + num), qTtmAfHDwC7(double_7 + item4.Item2 + num2)));
			}
			((Panel)PlanCanvas).Children.Add(polygon2);
		}
		SolidColorBrush fill2 = new SolidColorBrush(Color.FromArgb(80, byte.MaxValue, 100, 100));
		double num3 = Math.Max(xIKmAXWu3sf - oO7mA6iwPMu, 1.0);
		double num4 = (((FrameworkElement)PlanCanvas).ActualWidth - 120.0) / num3;
		foreach (var item5 in item2)
		{
			double num5 = Math.Max(item3 * num4 * qaHmAvWqOy4, 6.0);
			double num6 = ws0mA2KQ6u3(double_6 + item5.Item1 + num);
			double num7 = qTtmAfHDwC7(double_7 + item5.Item2 + num2);
			Ellipse element = new Ellipse
			{
				Width = num5,
				Height = num5,
				Fill = fill2,
				Stroke = stroke,
				StrokeThickness = 1.0
			};
			Canvas.SetLeft(element, num6 - num5 / 2.0);
			Canvas.SetTop(element, num7 - num5 / 2.0);
			((Panel)PlanCanvas).Children.Add(element);
		}
		double num8 = 8.0;
		vM4mAjfurLS(ws0mA2KQ6u3(double_6) - num8, qTtmAfHDwC7(double_7), ws0mA2KQ6u3(double_6) + num8, qTtmAfHDwC7(double_7), Brushes.Lime, 2.0);
		vM4mAjfurLS(ws0mA2KQ6u3(double_6), qTtmAfHDwC7(double_7) - num8, ws0mA2KQ6u3(double_6), qTtmAfHDwC7(double_7) + num8, Brushes.Lime, 2.0);
	}

	private void OGkmAPKZ3WO()
	{
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		if (ReviewCanvas == null)
		{
			return;
		}
		((Panel)ReviewCanvas).Children.Clear();
		(List<(double, double)>, List<(double, double)>, double, double)? tuple = YDRmANUuOIE();
		if (!tuple.HasValue)
		{
			return;
		}
		var (list, list2, num, num2) = tuple.Value;
		if (list.Count < 3)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)ReviewCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)ReviewCanvas).ActualHeight;
		if (actualWidth < 30.0 || !(actualHeight >= 30.0))
		{
			return;
		}
		double W9svked71Tl = list.Min(((double X, double Y) p) => p.X);
		double num3 = list.Max(((double X, double Y) p) => p.X);
		double num4 = list.Min(((double X, double Y) p) => p.Y);
		double TFQvkMXB4Jc = list.Max(((double X, double Y) p) => p.Y);
		double num5 = num3 - W9svked71Tl;
		double num6 = TFQvkMXB4Jc - num4;
		if (!(num5 >= 0.001))
		{
			num5 = 1.0;
		}
		if (!(num6 >= 0.001))
		{
			num6 = 1.0;
		}
		double rVGvkiGawSE = 35.0;
		double num7 = actualWidth - rVGvkiGawSE * 2.0;
		double num8 = actualHeight - rVGvkiGawSE * 2.0;
		double BsZvklOWBLG = Math.Min(num7 / num5, num8 / num6);
		Func<double, double> func = (double x) => rVGvkiGawSE + (x - W9svked71Tl) * BsZvklOWBLG;
		Func<double, double> func2 = (double y) => rVGvkiGawSE + (TFQvkMXB4Jc - y) * BsZvklOWBLG;
		SolidColorBrush fill = new SolidColorBrush(Color.FromArgb(60, 0, 150, byte.MaxValue));
		SolidColorBrush stroke = new SolidColorBrush(Color.FromRgb(0, 180, byte.MaxValue));
		Polygon polygon = new Polygon
		{
			Fill = fill,
			Stroke = stroke,
			StrokeThickness = 2.0
		};
		foreach (var item3 in list)
		{
			polygon.Points.Add(new Point(func(item3.Item1), func2(item3.Item2)));
		}
		((Panel)ReviewCanvas).Children.Add(polygon);
		SolidColorBrush fill2 = new SolidColorBrush(Color.FromArgb(200, byte.MaxValue, 80, 80));
		SolidColorBrush stroke2 = new SolidColorBrush(Colors.DarkRed);
		foreach (var item4 in list2)
		{
			double num9 = Math.Max(num * BsZvklOWBLG, 8.0);
			double num10 = func(item4.Item1);
			double num11 = func2(item4.Item2);
			Ellipse element = new Ellipse
			{
				Width = num9,
				Height = num9,
				Fill = fill2,
				Stroke = stroke2,
				StrokeThickness = 1.5
			};
			Canvas.SetLeft(element, num10 - num9 / 2.0);
			Canvas.SetTop(element, num11 - num9 / 2.0);
			((Panel)ReviewCanvas).Children.Add(element);
		}
		double num12 = func(0.0);
		double num13 = func2(0.0);
		double num14 = 10.0;
		((Panel)ReviewCanvas).Children.Add(new Line
		{
			X1 = num12 - num14,
			Y1 = num13,
			X2 = num12 + num14,
			Y2 = num13,
			Stroke = Brushes.Lime,
			StrokeThickness = 2.0
		});
		((Panel)ReviewCanvas).Children.Add(new Line
		{
			X1 = num12,
			Y1 = num13 - num14,
			X2 = num12,
			Y2 = num13 + num14,
			Stroke = Brushes.Lime,
			StrokeThickness = 2.0
		});
		if (((ModelEtabsFoundationViewModel)fAWmAbxBShY).IsOffsetMode)
		{
			try
			{
				string text = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedEdgeIndex switch
				{
					3 => "Right", 
					2 => "Left", 
					0 => "Bottom", 
					1 => "Top", 
					_ => "Bottom", 
				};
				int selectedPositionIndex = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedPositionIndex;
				int int_ = ((ModelEtabsFoundationViewModel)fAWmAbxBShY).SelectedLayoutId + 1;
				double double_ = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).DistanceAStr) / 1000.0;
				double double_2 = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).MarginBStr) / 1000.0;
				((double, double), (double, double), (double, double)) tuple3 = PileGroupGeometryHelper.Pk3mo4oMk5E(text, PileGroupGeometryHelper.KbmmogWgwym(int_, double_, double_2, num, int.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).PileCountX), int.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).PileCountY)).Item1);
				double num15 = num2 * Math.PI / 180.0;
				(double, double)[] array = new (double, double)[3] { tuple3.Item1, tuple3.Item2, tuple3.Item3 };
				string[] array2 = ((!(text == "Left") && !(text == "Right")) ? new string[3] { "Trai", "Giua", "Phai" } : new string[3] { "Duoi", "Giua", "Tren" });
				double num16 = 5.0;
				for (int num17 = 0; num17 < 3; num17++)
				{
					(double, double) tuple4 = array[num17];
					double item = tuple4.Item1;
					double item2 = tuple4.Item2;
					double arg = item * Math.Cos(num15) - item2 * Math.Sin(num15);
					double arg2 = item * Math.Sin(num15) + item2 * Math.Cos(num15);
					double num18 = func(arg);
					double num19 = func2(arg2);
					bool flag;
					SolidColorBrush fill3 = ((!(flag = num17 == selectedPositionIndex)) ? new SolidColorBrush(Color.FromRgb(100, 180, byte.MaxValue)) : Brushes.Yellow);
					double num20 = (flag ? (num16 * 2.4) : (num16 * 2.0));
					double strokeThickness = (flag ? 2.5 : 1.5);
					Ellipse element2 = new Ellipse
					{
						Width = num20,
						Height = num20,
						Fill = fill3,
						Stroke = Brushes.White,
						StrokeThickness = strokeThickness
					};
					Canvas.SetLeft(element2, num18 - num20 / 2.0);
					Canvas.SetTop(element2, num19 - num20 / 2.0);
					((Panel)ReviewCanvas).Children.Add(element2);
					double num21 = 0.0;
					double num22 = 0.0;
					switch (text)
					{
					case "Bottom":
						num22 = 10.0;
						break;
					case "Right":
						num21 = 8.0;
						break;
					case "Top":
						num22 = -14.0;
						break;
					case "Left":
						num21 = -8.0;
						break;
					}
					Color color_ = (flag ? Colors.Yellow : Color.FromRgb(150, 200, byte.MaxValue));
					NJtmARcjmbQ((Canvas)ReviewCanvas, num18 + num21, num19 + num22, array2[num17], 8.0, color_, bool_5: true);
				}
			}
			catch
			{
			}
		}
		SolidColorBrush stroke3 = new SolidColorBrush(Color.FromArgb(180, 200, 200, 200));
		double double_3 = 9.0;
		double num23 = func2(num4) + 18.0;
		double num24 = func(W9svked71Tl);
		double num25 = func(num3);
		((Panel)ReviewCanvas).Children.Add(new Line
		{
			X1 = num24,
			Y1 = num23,
			X2 = num25,
			Y2 = num23,
			Stroke = stroke3,
			StrokeThickness = 0.8
		});
		((Panel)ReviewCanvas).Children.Add(new Line
		{
			X1 = num24,
			Y1 = num23 - 4.0,
			X2 = num24,
			Y2 = num23 + 4.0,
			Stroke = stroke3,
			StrokeThickness = 0.8
		});
		((Panel)ReviewCanvas).Children.Add(new Line
		{
			X1 = num25,
			Y1 = num23 - 4.0,
			X2 = num25,
			Y2 = num23 + 4.0,
			Stroke = stroke3,
			StrokeThickness = 0.8
		});
		NJtmARcjmbQ((Canvas)ReviewCanvas, (num24 + num25) / 2.0, num23 + 2.0, $"{num5 * 1000.0:F0}mm", double_3, Colors.White, bool_5: true);
		double num26 = func(num3) + 18.0;
		double num27 = func2(TFQvkMXB4Jc);
		double num28 = func2(num4);
		((Panel)ReviewCanvas).Children.Add(new Line
		{
			X1 = num26,
			Y1 = num27,
			X2 = num26,
			Y2 = num28,
			Stroke = stroke3,
			StrokeThickness = 0.8
		});
		((Panel)ReviewCanvas).Children.Add(new Line
		{
			X1 = num26 - 4.0,
			Y1 = num27,
			X2 = num26 + 4.0,
			Y2 = num27,
			Stroke = stroke3,
			StrokeThickness = 0.8
		});
		((Panel)ReviewCanvas).Children.Add(new Line
		{
			X1 = num26 - 4.0,
			Y1 = num28,
			X2 = num26 + 4.0,
			Y2 = num28,
			Stroke = stroke3,
			StrokeThickness = 0.8
		});
		NJtmARcjmbQ((Canvas)ReviewCanvas, num26 + 4.0, (num27 + num28) / 2.0, $"{num6 * 1000.0:F0}mm", double_3, Colors.White, bool_5: true, 90.0);
		double num29 = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).DistanceAStr) / 1000.0;
		double num30 = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).MarginBStr) / 1000.0;
		double num31 = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).PileDiameterStr) / 1000.0;
		double value = double.Parse(((ModelEtabsFoundationViewModel)fAWmAbxBShY).FoundationThicknessStr);
		string value2 = (((ModelEtabsFoundationViewModel)fAWmAbxBShY).IsOffsetMode ? " | Lech tam" : " | Dung tam");
		tbReviewInfo.Text = $"Dai: {num5 * 1000.0:F0} x {num6 * 1000.0:F0} mm  |  Day: {value:F0} mm{value2}\nCoc: D{num31 * 1000.0:F0}  |  A = {num29 * 1000.0:F0} mm  |  B = {num30 * 1000.0:F0} mm  |  SL: {list2.Count}";
	}

	private void NJtmARcjmbQ(Canvas canvas_0, double double_6, double double_7, string string_0, double double_8, Color color_0, bool bool_5 = false, double double_9 = 0.0)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = double_8,
			Foreground = new SolidColorBrush(color_0)
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double width = desiredSize.Width;
		desiredSize = textBlock.DesiredSize;
		double height = desiredSize.Height;
		double num;
		double num2;
		if (!bool_5)
		{
			num = double_6;
			num2 = double_7;
		}
		else
		{
			num = double_6 - width / 2.0;
			num2 = double_7 - height / 2.0;
		}
		if (Math.Abs(double_9) > 0.1)
		{
			textBlock.RenderTransform = new RotateTransform(double_9, width / 2.0, height / 2.0);
			num += (height - width) / 2.0;
			num2 += (width - height) / 2.0;
		}
		Canvas.SetLeft(textBlock, num);
		Canvas.SetTop(textBlock, num2);
		canvas_0.Children.Add(textBlock);
	}


	[CompilerGenerated]
	private void hLPmAJsyFP7(object? sender, PropertyChangedEventArgs e)
	{
		OGkmAPKZ3WO();
		if (e.PropertyName == "ShowGrid" || e.PropertyName == "ShowColumns" || e.PropertyName == "ShowBeams" || e.PropertyName == "ShowSlabs" || e.PropertyName == "IsPlacingMode")
		{
			ASJmALmt2uV();
		}
	}

	[CompilerGenerated]
	private void LppmADjspyu(object object_3)
	{
		Close();
	}

	internal static bool SnULYo6Qw7Ru1931rnjv()
	{
		return dt4sUM6QhptiiTlfPInV == null;
	}
}
