using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongbang;

public partial class TinhmongbangWindow : BaseWindow, IComponentConnector
{
	private object jINxCTUmngu;

	private double JSqxC3a3ZsM = 1.0;

	private double WAVxCZpKaxB;

	private double ulExCPjA9Ag;

	private bool SpxxCRRMoaD;

	private Point Ev9xCJnkylZ;

	private bool iVpxCDuNmxN;

	private double a6gxCbcgGkj;

	private double ipPxCvp6Uny;

	private double uDNxCB8BuBj;

	private double ShnxCGeVg6O;

	private Func<double, double> ok0xCh12N7j;

	private Func<double, double> N6gxCwAc0wK;

	private Func<double, double> vOSxCQfkNHS;

	private Func<double, double> j4NxC6UGBcw;

	private int zx7xCrEVe6B = -1;

	private bool euuxCXU1UET;

	private bool TiqxC0oJ2a2;

	private Point MWQxC2nnfuo;

	private bool n6QxCf7o6G9;

	private double f9wxCI52a9P;

	private double hasxCyiwxyI;

	private bool UfhxCSZcPtc;

	private double lTTxCW4BhKA;

	private double DcOxC8BFlhD;

	private bool RphxC5MaOlH;

	private double d4axCuqX8Me;

	private double rqBxC11sc7H;

	private bool FLCxC7XnLqw;

	private static object AqOCeH6CiWf7HREjfyHc;

	public TinhmongbangWindow(TinhmongbangViewModel tinhmongbangViewModel_0)
	{
		InitializeComponent();
		jINxCTUmngu = tinhmongbangViewModel_0;
		DataContext = jINxCTUmngu;
		((TinhmongbangViewModel)jINxCTUmngu).OnEtabsDataLoaded += J5cxLY9VAKO;
		((ObservableObject)jINxCTUmngu).PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "ShowGrid" || e.PropertyName == "ShowColumns" || e.PropertyName == "ShowBeams" || e.PropertyName == "ShowSlabs" || e.PropertyName == "ShowRefColumns" || e.PropertyName == "IsPlacingMode" || e.PropertyName == "ShowFootingSlab" || e.PropertyName == "ShowFootingBeam" || e.PropertyName == "ShowColumnForceP" || e.PropertyName == "ShowRequiredArea" || e.PropertyName == "SoilBearingCapacity" || e.PropertyName == "ShowBeamRebarLong" || e.PropertyName == "ShowBeamRebarStir" || e.PropertyName == "ShowCapRebarTop" || e.PropertyName == "ShowCapRebarBot" || e.PropertyName == "GradeBeamDesignResults" || e.PropertyName == "CapStripDesignResults" || e.PropertyName == "ShowBeamLabels" || e.PropertyName == "ShowBeamSections")
			{
				zSsxLp3Hh4k();
			}
		};
		((TinhmongbangViewModel)jINxCTUmngu).CloseCommand = new RelayCommand((object object_3) =>
		{
			Close();
		});
	}

	private void deXxLOsF2h2(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source is TabControl)
		{
			zSsxLp3Hh4k();
		}
	}

	private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)e.Key != 69 || (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)0)
		{
			if ((int)e.Key != 32)
			{
				if ((int)e.Key == 13)
				{
					n6QxCf7o6G9 = false;
					UfhxCSZcPtc = false;
					RphxC5MaOlH = false;
					zSsxLp3Hh4k();
					e.Handled = true;
				}
			}
			else
			{
				if (((TinhmongbangViewModel)jINxCTUmngu).TempFootings.Count > 0)
				{
					((TinhmongbangViewModel)jINxCTUmngu).TempFootings.Clear();
					((TinhmongbangViewModel)jINxCTUmngu).JointPads.Clear();
					zSsxLp3Hh4k();
				}
				e.Handled = true;
			}
		}
		else
		{
			if (((TinhmongbangViewModel)jINxCTUmngu).TempFootings.Count > 0)
			{
				((TinhmongbangViewModel)jINxCTUmngu).TempFootings.RemoveAt(((TinhmongbangViewModel)jINxCTUmngu).TempFootings.Count - 1);
				zSsxLp3Hh4k();
			}
			e.Handled = true;
		}
	}

	private void YIrxLqQipOI(object sender, RoutedEventArgs e)
	{
		((TinhmongbangViewModel)jINxCTUmngu).fpDxHjbYlDH();
		zSsxLp3Hh4k();
	}

	private void bA5xLgheEba(object sender, RoutedEventArgs e)
	{
		((TinhmongbangViewModel)jINxCTUmngu).TempFootings.Clear();
		((TinhmongbangViewModel)jINxCTUmngu).JointPads.Clear();
		zSsxLp3Hh4k();
	}

	private void yX4xLaf0puo(object sender, RoutedEventArgs e)
	{
		if (((TinhmongbangViewModel)jINxCTUmngu).Beams != null && ((TinhmongbangViewModel)jINxCTUmngu).Beams.Count != 0)
		{
			((TinhmongbangViewModel)jINxCTUmngu).CMvxHiRjyp9();
			zSsxLp3Hh4k();
		}
		else
		{
			MessageBox.Show("Chua co du lieu dam tu ETABS/Robot. Vui long bam 'Tai Mat Bang' truoc.", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private List<int> HZRxLKjUsCc()
	{
		if (lbSlabs != null)
		{
			return (from i in (from object object_3 in ((ListBox)lbSlabs).SelectedItems
					select ((ItemsControl)lbSlabs).Items.IndexOf(object_3) into int_1
					where int_1 >= 0 && int_1 < ((TinhmongbangViewModel)jINxCTUmngu).TempFootings.Count
					select int_1).Distinct()
				orderby i descending
				select i).ToList();
		}
		return new List<int>();
	}

	private void AYSxLEJcuWp()
	{
		List<int> list = HZRxLKjUsCc();
		((Selector)lbSlabs).SelectionChanged -= iiixL4K926n;
		((Selector)lbBeams).SelectionChanged -= iiixL4K926n;
		((ItemsControl)lbSlabs).Items.Clear();
		((ItemsControl)lbBeams).Items.Clear();
		for (int i = 0; i < ((TinhmongbangViewModel)jINxCTUmngu).TempFootings.Count; i++)
		{
			StripFootingOnCanvas stripFootingOnCanvas = ((TinhmongbangViewModel)jINxCTUmngu).TempFootings[i];
			double bd = stripFootingOnCanvas.Profile.Bd;
			double hd = stripFootingOnCanvas.Profile.Hd;
			double b = stripFootingOnCanvas.Profile.B;
			double h = stripFootingOnCanvas.Profile.H;
			string value = ((!string.IsNullOrEmpty(stripFootingOnCanvas.GridName)) ? (" " + stripFootingOnCanvas.GridName) : "");
			((ItemsControl)lbSlabs).Items.Add($"[{i + 1}]{value}: MB_{h:F0}  B={b:F0}mm");
			((ItemsControl)lbBeams).Items.Add($"[{i + 1}]{value}: GM_{bd:F0}x{hd:F0}");
		}
		foreach (int item in list)
		{
			if (item >= 0 && item < ((ItemsControl)lbSlabs).Items.Count)
			{
				((ListBox)lbSlabs).SelectedItems.Add(((ItemsControl)lbSlabs).Items[item]);
				((ListBox)lbBeams).SelectedItems.Add(((ItemsControl)lbBeams).Items[item]);
			}
		}
		((Selector)lbSlabs).SelectionChanged += iiixL4K926n;
		((Selector)lbBeams).SelectionChanged += iiixL4K926n;
	}

	private void iiixL4K926n(object sender, SelectionChangedEventArgs e)
	{
		if (euuxCXU1UET)
		{
			return;
		}
		ListBox MYwbsBN3VuV = sender as ListBox;
		if (MYwbsBN3VuV == null)
		{
			return;
		}
		euuxCXU1UET = true;
		try
		{
			ListBox listBox = (ListBox)((MYwbsBN3VuV != lbSlabs) ? lbSlabs : lbBeams);
			List<int> list = (from object item in MYwbsBN3VuV.SelectedItems
				select MYwbsBN3VuV.Items.IndexOf(item)).ToList();
			listBox.SelectedItems.Clear();
			foreach (int item in list)
			{
				if (item >= 0 && item < listBox.Items.Count)
				{
					listBox.SelectedItems.Add(listBox.Items[item]);
				}
			}
			((TinhmongbangViewModel)jINxCTUmngu).SelectedFootingIndex = ((MYwbsBN3VuV.Items.Count > 0 && MYwbsBN3VuV.SelectedIndex >= 0) ? MYwbsBN3VuV.SelectedIndex : (-1));
		}
		finally
		{
			euuxCXU1UET = false;
		}
		zSsxLp3Hh4k();
	}

	private void gxdxLoA0Mpx(object sender, RoutedEventArgs e)
	{
		List<int> list = HZRxLKjUsCc();
		if (list.Count == 0)
		{
			return;
		}
		foreach (int item in list)
		{
			((TinhmongbangViewModel)jINxCTUmngu).TempFootings.RemoveAt(item);
		}
		((TinhmongbangViewModel)jINxCTUmngu).SelectedFootingIndex = -1;
		zSsxLp3Hh4k();
	}

	private void RD1xLkwdweL(object sender, RoutedEventArgs e)
	{
		SoilReferenceWindow D1wbsw9lRv7 = new SoilReferenceWindow();
		D1wbsw9lRv7.Owner = this;
		IsEnabled = false;
		D1wbsw9lRv7.Closed += (object? obj, EventArgs e2) =>
		{
			IsEnabled = true;
			if (D1wbsw9lRv7.IsApplied)
			{
				((TinhmongbangViewModel)jINxCTUmngu).BearingCapacityRtc = D1wbsw9lRv7.SelectedRtc;
			}
		};
		D1wbsw9lRv7.Show();
	}

	private void cXnxLA1A1Zf(object sender, RoutedEventArgs e)
	{
		vx2xLFvGZJm(sender, e);
	}

	private void vx2xLFvGZJm(object sender, RoutedEventArgs e)
	{
		List<int> list = HZRxLKjUsCc();
		if (list.Count > 0)
		{
			((TinhmongbangViewModel)jINxCTUmngu).YQNxHHaKCh1((IEnumerable<int>)list);
			zSsxLp3Hh4k();
		}
	}

	private void J5cxLY9VAKO(object sender, EventArgs e)
	{
		iVpxCDuNmxN = false;
		zSsxLp3Hh4k();
	}

	private void PmMxLdPGZDi(object sender, SizeChangedEventArgs e)
	{
		zSsxLp3Hh4k();
	}

	private void zSsxLp3Hh4k()
	{
		if (DesignCanvas != null && ((UIElement)DesignCanvas).IsVisible)
		{
			((Panel)DesignCanvas).Children.Clear();
			NqexLtsa0Sy((Canvas)DesignCanvas, bool_9: true);
		}
		if (ModelCanvas != null && ((UIElement)ModelCanvas).IsVisible)
		{
			((Panel)ModelCanvas).Children.Clear();
			NqexLtsa0Sy((Canvas)ModelCanvas, bool_9: false);
		}
		AYSxLEJcuWp();
	}

	private void NqexLtsa0Sy(Canvas canvas_0, bool bool_9)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_269d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4104: Unknown result type (might be due to invalid IL or missing references)
		if (((TinhmongbangViewModel)jINxCTUmngu).GridLinesX.Count <= 0 && ((TinhmongbangViewModel)jINxCTUmngu).GridLinesY.Count <= 0 && ((TinhmongbangViewModel)jINxCTUmngu).Columns.Count <= 0 && ((TinhmongbangViewModel)jINxCTUmngu).Beams.Count <= 0 && ((TinhmongbangViewModel)jINxCTUmngu).Slabs.Count <= 0 && ((TinhmongbangViewModel)jINxCTUmngu).TempFootings.Count <= 0)
		{
			return;
		}
		double actualWidth = canvas_0.ActualWidth;
		double actualHeight = canvas_0.ActualHeight;
		if (actualWidth < 50.0 || !(actualHeight >= 50.0))
		{
			return;
		}
		List<double> list = new List<double>();
		List<double> list2 = new List<double>();
		foreach (dynamic item in ((TinhmongbangViewModel)jINxCTUmngu).GridLinesX)
		{
			list.Add((double)item.Value);
		}
		foreach (dynamic item2 in ((TinhmongbangViewModel)jINxCTUmngu).GridLinesY)
		{
			list2.Add((double)item2.Value);
		}
		foreach (dynamic column in ((TinhmongbangViewModel)jINxCTUmngu).Columns)
		{
			list.Add((double)column.X);
			list2.Add((double)column.Y);
		}
		foreach (dynamic refColumn in ((TinhmongbangViewModel)jINxCTUmngu).RefColumns)
		{
			list.Add((double)refColumn.X);
			list2.Add((double)refColumn.Y);
		}
		foreach (dynamic beam in ((TinhmongbangViewModel)jINxCTUmngu).Beams)
		{
			list.Add((double)beam.StartX);
			list.Add((double)beam.EndX);
			list2.Add((double)beam.StartY);
			list2.Add((double)beam.EndY);
		}
		foreach (dynamic slab in ((TinhmongbangViewModel)jINxCTUmngu).Slabs)
		{
			foreach (dynamic item3 in slab.BoundaryPoints)
			{
				list.Add(item3.Item1);
				list2.Add(item3.Item2);
			}
		}
		foreach (StripFootingOnCanvas tempFooting in ((TinhmongbangViewModel)jINxCTUmngu).TempFootings)
		{
			foreach (List<StripCoordinate> slabProfile in tempFooting.SlabProfiles)
			{
				foreach (StripCoordinate item4 in slabProfile)
				{
					list.Add(item4.X);
					list2.Add(item4.Y);
				}
			}
		}
		if (!list.Any() || !list2.Any())
		{
			return;
		}
		double arg = list.Min();
		double arg2 = list.Max();
		double num = list2.Min();
		double num2 = list2.Max();
		double num3 = num2 - num;
		if (!(num3 >= 0.001))
		{
			num3 = 1.0;
		}
		if (!iVpxCDuNmxN)
		{
			a6gxCbcgGkj = arg;
			uDNxCB8BuBj = arg2;
			ipPxCvp6Uny = num;
			ShnxCGeVg6O = num2;
			WAVxCZpKaxB = 0.0;
			ulExCPjA9Ag = 0.0;
			JSqxC3a3ZsM = 1.0;
			iVpxCDuNmxN = true;
		}
		double noHbs2awBAT = 80.0;
		double num4 = 40.0;
		double d4gbsIyF3X1 = 60.0;
		double num5 = 40.0;
		double num6 = actualWidth - noHbs2awBAT - num4;
		double num7 = actualHeight - d4gbsIyF3X1 - num5;
		if (!(num6 >= 50.0) || !(num7 >= 50.0))
		{
			return;
		}
		double num8 = uDNxCB8BuBj - a6gxCbcgGkj;
		double num9 = ShnxCGeVg6O - ipPxCvp6Uny;
		if (!(num8 >= 0.001))
		{
			num8 = 1.0;
		}
		if (!(num9 >= 0.001))
		{
			num9 = 1.0;
		}
		double eHcbsf0bYHo = Math.Min(num6 / num8, num7 / num9);
		ok0xCh12N7j = (double num93) => WAVxCZpKaxB + (noHbs2awBAT + (num93 - a6gxCbcgGkj) * eHcbsf0bYHo) * JSqxC3a3ZsM;
		N6gxCwAc0wK = (double num93) => ulExCPjA9Ag + (d4gbsIyF3X1 + (ShnxCGeVg6O - num93) * eHcbsf0bYHo) * JSqxC3a3ZsM;
		vOSxCQfkNHS = (double sx) => (sx / JSqxC3a3ZsM - WAVxCZpKaxB / JSqxC3a3ZsM - noHbs2awBAT) / eHcbsf0bYHo + a6gxCbcgGkj;
		j4NxC6UGBcw = (double sy) => ShnxCGeVg6O - (sy / JSqxC3a3ZsM - ulExCPjA9Ag / JSqxC3a3ZsM - d4gbsIyF3X1) / eHcbsf0bYHo;
		List<double> list3 = new List<double>();
		List<string> list4 = new List<string>();
		foreach (dynamic item5 in ((TinhmongbangViewModel)jINxCTUmngu).GridLinesX)
		{
			list3.Add((double)item5.Value);
			list4.Add((string)item5.Name);
		}
		List<double> list5 = new List<double>();
		List<string> list6 = new List<string>();
		foreach (dynamic item6 in ((TinhmongbangViewModel)jINxCTUmngu).GridLinesY)
		{
			list5.Add((double)item6.Value);
			list6.Add((string)item6.Name);
		}
		Color color = Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		Color color2 = Color.FromArgb(180, 200, 200, 200);
		double num10 = 14.0;
		if (((TinhmongbangViewModel)jINxCTUmngu).ShowGrid)
		{
			for (int num11 = 0; num11 < list3.Count; num11++)
			{
				double arg3 = list3[num11];
				string text = ((num11 >= list4.Count) ? (num11 + 1).ToString() : list4[num11]);
				double num12 = ok0xCh12N7j(arg3);
				double num13 = N6gxCwAc0wK(num2) - 30.0;
				double double_ = N6gxCwAc0wK(num) + 20.0;
				double num14 = num13 - 55.0;
				DcFxCenSU6g(canvas_0, num12, num14, num12, double_, new SolidColorBrush(color), 0.5);
				Ellipse element = new Ellipse
				{
					Width = num10 * 2.0,
					Height = num10 * 2.0,
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element, num12 - num10);
				Canvas.SetTop(element, num14 - num10);
				canvas_0.Children.Add(element);
				AddText(canvas_0, num12, num14, text, 10.0, Colors.White, centerAlign: true);
			}
			var list7 = (from item in list5.Select((double val3, int idx2) => new
				{
					val = val3,
					idx = idx2
				})
				orderby item.val descending
				select item).ToList();
			int num15 = 0;
			foreach (var item7 in list7)
			{
				double val = item7.val;
				int idx = item7.idx;
				string text2 = ((idx >= list6.Count) ? ((char)(65 + num15)).ToString() : list6[idx]);
				num15++;
				double num16 = N6gxCwAc0wK(val);
				double num17 = ok0xCh12N7j(arg) - 30.0;
				double double_2 = ok0xCh12N7j(arg2) + 20.0;
				double num18 = num17 - 50.0;
				DcFxCenSU6g(canvas_0, num18, num16, double_2, num16, new SolidColorBrush(color), 0.5);
				Ellipse element2 = new Ellipse
				{
					Width = num10 * 2.0,
					Height = num10 * 2.0,
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element2, num18 - num10);
				Canvas.SetTop(element2, num16 - num10);
				canvas_0.Children.Add(element2);
				AddText(canvas_0, num18, num16, text2, 10.0, Colors.White, centerAlign: true);
			}
			if (list3.Count > 1)
			{
				double num19 = N6gxCwAc0wK(num2) - 50.0;
				for (int num20 = 1; num20 < list3.Count; num20++)
				{
					double num21 = ok0xCh12N7j(list3[num20 - 1]);
					double num22 = ok0xCh12N7j(list3[num20]);
					double value = Math.Abs(list3[num20] - list3[num20 - 1]);
					if (!(Math.Abs(num22 - num21) < 20.0))
					{
						DcFxCenSU6g(canvas_0, num21, num19, num22, num19, new SolidColorBrush(color2), 0.8);
						DcFxCenSU6g(canvas_0, num21, num19 - 4.0, num21, num19 + 4.0, new SolidColorBrush(color2), 0.8);
						DcFxCenSU6g(canvas_0, num22, num19 - 4.0, num22, num19 + 4.0, new SolidColorBrush(color2), 0.8);
						AddText(canvas_0, (num21 + num22) / 2.0, num19 - 12.0, $"{value:F2}m", 9.0, color2, centerAlign: true);
					}
				}
			}
			if (list5.Count > 1)
			{
				double num23 = ok0xCh12N7j(arg) - 50.0;
				for (int num24 = 1; num24 < list5.Count; num24++)
				{
					double num25 = N6gxCwAc0wK(list5[num24 - 1]);
					double num26 = N6gxCwAc0wK(list5[num24]);
					double value2 = Math.Abs(list5[num24] - list5[num24 - 1]);
					if (!(Math.Abs(num25 - num26) < 20.0))
					{
						DcFxCenSU6g(canvas_0, num23, num26, num23, num25, new SolidColorBrush(color2), 0.8);
						DcFxCenSU6g(canvas_0, num23 - 4.0, num25, num23 + 4.0, num25, new SolidColorBrush(color2), 0.8);
						DcFxCenSU6g(canvas_0, num23 - 4.0, num26, num23 + 4.0, num26, new SolidColorBrush(color2), 0.8);
						AddText(canvas_0, num23 - 8.0, (num25 + num26) / 2.0, $"{value2:F2}m", 9.0, color2, centerAlign: true, 90.0);
					}
				}
			}
		}
		if (bool_9 && ((TinhmongbangViewModel)jINxCTUmngu).ShowSlabs)
		{
			SolidColorBrush fill = new SolidColorBrush(Color.FromArgb(25, 100, 200, byte.MaxValue));
			SolidColorBrush stroke = new SolidColorBrush(Color.FromArgb(80, 100, 200, byte.MaxValue));
			foreach (dynamic slab2 in ((TinhmongbangViewModel)jINxCTUmngu).Slabs)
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
					polygon.Points.Add(new Point(ok0xCh12N7j(item8.Item1), N6gxCwAc0wK(item8.Item2)));
				}
				canvas_0.Children.Add(polygon);
			}
		}
		if (bool_9 && ((TinhmongbangViewModel)jINxCTUmngu).ShowBeams)
		{
			SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 183, 77));
			foreach (dynamic beam2 in ((TinhmongbangViewModel)jINxCTUmngu).Beams)
			{
				double num27 = ok0xCh12N7j((double)beam2.StartX);
				double num28 = N6gxCwAc0wK((double)beam2.StartY);
				double num29 = ok0xCh12N7j((double)beam2.EndX);
				double num30 = N6gxCwAc0wK((double)beam2.EndY);
				DcFxCenSU6g(canvas_0, num27, num28, num29, num30, brush_, 3.0);
				string text3 = "";
				if (((TinhmongbangViewModel)jINxCTUmngu).ShowBeamLabels)
				{
					try
					{
						text3 = (string)beam2.Name;
					}
					catch
					{
					}
				}
				string text4 = "";
				if (((TinhmongbangViewModel)jINxCTUmngu).ShowBeamSections)
				{
					try
					{
						text4 = (string)beam2.SectionName;
					}
					catch
					{
					}
					double num31 = 0.0;
					double num32 = 0.0;
					try
					{
						num31 = (double)beam2.Width * 1000.0;
					}
					catch
					{
					}
					try
					{
						num32 = (double)beam2.Depth * 1000.0;
					}
					catch
					{
					}
					if (num31 <= 0.0 || !(num32 > 0.0))
					{
						if (!string.IsNullOrEmpty(text4) && !text4.StartsWith("("))
						{
							text4 = "(" + text4 + ")";
						}
					}
					else
					{
						text4 = $"({num31:F0}x{num32:F0})";
					}
				}
				string text5 = "";
				if (string.IsNullOrEmpty(text3) || string.IsNullOrEmpty(text4))
				{
					if (string.IsNullOrEmpty(text3))
					{
						if (!string.IsNullOrEmpty(text4))
						{
							text5 = text4;
						}
					}
					else
					{
						text5 = text3;
					}
				}
				else
				{
					text5 = text3 + " " + text4;
				}
				if (string.IsNullOrEmpty(text5))
				{
					continue;
				}
				double num33 = (num27 + num29) / 2.0;
				double num34 = (num28 + num30) / 2.0;
				double x = num29 - num27;
				double num35 = Math.Atan2(num30 - num28, x) * 180.0 / Math.PI;
				if (!(num35 <= 90.0) || num35 < -90.0)
				{
					num35 += 180.0;
					if (!(num35 <= 180.0))
					{
						num35 -= 360.0;
					}
				}
				double num36 = num35 * Math.PI / 180.0;
				double num37 = 0.0 - Math.Sin(num36);
				double num38 = Math.Cos(num36);
				double num39 = 8.0;
				double x2 = num33 + num37 * num39;
				double y = num34 + num38 * num39;
				AddText(canvas_0, x2, y, text5, 8.5, Color.FromRgb(byte.MaxValue, 183, 77), centerAlign: true, num35);
			}
		}
		if (((TinhmongbangViewModel)jINxCTUmngu).ShowColumns)
		{
			SolidColorBrush fill2 = new SolidColorBrush(Color.FromArgb(180, 120, 120, 120));
			SolidColorBrush stroke2 = new SolidColorBrush(Color.FromArgb(220, 200, 200, 200));
			double num40 = Math.Min(Math.Max(14.0 * JSqxC3a3ZsM, 8.0), 30.0);
			foreach (dynamic column2 in ((TinhmongbangViewModel)jINxCTUmngu).Columns)
			{
				double num41 = ok0xCh12N7j((double)column2.X);
				double num42 = N6gxCwAc0wK((double)column2.Y);
				double num43 = num40;
				double num44 = num40;
				double num45 = (double)column2.Width;
				double num46 = (double)column2.Height;
				if (!(num45 <= 0.0) && num46 > 0.0)
				{
					num44 = Math.Max(num43 * (num46 / num45), 6.0);
				}
				Rectangle element3 = new Rectangle
				{
					Width = num43,
					Height = num44,
					Fill = fill2,
					Stroke = stroke2,
					StrokeThickness = 1.2
				};
				Canvas.SetLeft(element3, num41 - num43 / 2.0);
				Canvas.SetTop(element3, num42 - num44 / 2.0);
				canvas_0.Children.Add(element3);
				string text6 = (string)column2.Name;
				if (!string.IsNullOrEmpty(text6))
				{
					AddText(canvas_0, num41 + num43 / 2.0 + 4.0, num42 - 10.0, text6, 10.0, Color.FromRgb(200, 200, 200));
				}
				double value3 = 0.0;
				try
				{
					value3 = (double)column2.P;
				}
				catch
				{
				}
				if (bool_9 && ((TinhmongbangViewModel)jINxCTUmngu).ShowColumnForceP && Math.Abs(value3) > 0.01)
				{
					AddText(canvas_0, num41 + num43 / 2.0 + 4.0, num42 + 2.0, $"P={Math.Abs(value3):F1}kN", 9.0, Colors.Orange);
				}
				if (bool_9 && ((TinhmongbangViewModel)jINxCTUmngu).ShowRequiredArea && Math.Abs(value3) > 0.01 && ((TinhmongbangViewModel)jINxCTUmngu).SoilBearingCapacity > 0.0)
				{
					double value4 = Math.Abs(value3) / ((TinhmongbangViewModel)jINxCTUmngu).SoilBearingCapacity;
					AddText(canvas_0, num41 + num43 / 2.0 + 4.0, num42 + 14.0, $"A={value4:F2}m²", 9.0, Colors.Yellow);
				}
			}
		}
		if (((TinhmongbangViewModel)jINxCTUmngu).ShowRefColumns && ((TinhmongbangViewModel)jINxCTUmngu).RefColumns.Count > 0)
		{
			SolidColorBrush fill3 = new SolidColorBrush(Color.FromArgb(60, 0, 200, byte.MaxValue));
			SolidColorBrush stroke3 = new SolidColorBrush(Color.FromArgb(180, 0, 200, byte.MaxValue));
			double num47 = Math.Min(Math.Max(14.0 * JSqxC3a3ZsM, 8.0), 30.0);
			foreach (dynamic refColumn2 in ((TinhmongbangViewModel)jINxCTUmngu).RefColumns)
			{
				double num48 = ok0xCh12N7j((double)refColumn2.X);
				double num49 = N6gxCwAc0wK((double)refColumn2.Y);
				double num50 = num47;
				double num51 = num47;
				double num52 = (double)refColumn2.Width;
				double num53 = (double)refColumn2.Height;
				if (num52 > 0.0 && num53 > 0.0)
				{
					num51 = Math.Max(num50 * (num53 / num52), 6.0);
				}
				Rectangle rectangle = new Rectangle();
				rectangle.Width = num50;
				rectangle.Height = num51;
				rectangle.Fill = fill3;
				rectangle.Stroke = stroke3;
				rectangle.StrokeThickness = 1.5;
				rectangle.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 2.0 });
				Rectangle element4 = rectangle;
				Canvas.SetLeft(element4, num48 - num50 / 2.0);
				Canvas.SetTop(element4, num49 - num51 / 2.0);
				canvas_0.Children.Add(element4);
				string text7 = (string)refColumn2.Name;
				if (!string.IsNullOrEmpty(text7))
				{
					AddText(canvas_0, num48 + num50 / 2.0 + 4.0, num49 - 8.0, text7, 9.0, Color.FromArgb(180, 0, 200, byte.MaxValue));
				}
				double value5 = 0.0;
				try
				{
					value5 = (double)refColumn2.P;
				}
				catch
				{
				}
				if (bool_9 && ((TinhmongbangViewModel)jINxCTUmngu).ShowColumnForceP && Math.Abs(value5) > 0.01)
				{
					AddText(canvas_0, num48 + num50 / 2.0 + 4.0, num49 + 6.0, $"P={Math.Abs(value5):F1}kN", 9.0, Colors.Orange);
				}
				if (bool_9 && ((TinhmongbangViewModel)jINxCTUmngu).ShowRequiredArea && Math.Abs(value5) > 0.01 && ((TinhmongbangViewModel)jINxCTUmngu).SoilBearingCapacity > 0.0)
				{
					double value6 = Math.Abs(value5) / ((TinhmongbangViewModel)jINxCTUmngu).SoilBearingCapacity;
					AddText(canvas_0, num48 + num50 / 2.0 + 4.0, num49 + 18.0, $"A={value6:F2}m²", 9.0, Colors.Yellow);
				}
			}
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromArgb(60, 0, 200, 100));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromRgb(0, 200, 100));
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, 0));
		SolidColorBrush brush_2 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 100, 100));
		HashSet<int> hashSet = new HashSet<int>(HZRxLKjUsCc());
		int RZDbsSbi3DC;
		for (RZDbsSbi3DC = 0; RZDbsSbi3DC < ((TinhmongbangViewModel)jINxCTUmngu).TempFootings.Count; RZDbsSbi3DC++)
		{
			StripFootingOnCanvas stripFootingOnCanvas = ((TinhmongbangViewModel)jINxCTUmngu).TempFootings[RZDbsSbi3DC];
			bool flag = hashSet.Contains(RZDbsSbi3DC);
			if (!bool_9 && ((TinhmongbangViewModel)jINxCTUmngu).ShowFootingSlab)
			{
				foreach (List<StripCoordinate> slabProfile2 in stripFootingOnCanvas.SlabProfiles)
				{
					if (slabProfile2.Count < 3)
					{
						continue;
					}
					Polygon polygon2 = new Polygon
					{
						Fill = ((!flag) ? solidColorBrush : new SolidColorBrush(Color.FromArgb(80, byte.MaxValue, byte.MaxValue, 0))),
						Stroke = (flag ? solidColorBrush3 : solidColorBrush2),
						StrokeThickness = ((!flag) ? 2 : 3)
					};
					foreach (StripCoordinate item9 in slabProfile2)
					{
						polygon2.Points.Add(new Point(ok0xCh12N7j(item9.X), N6gxCwAc0wK(item9.Y)));
					}
					canvas_0.Children.Add(polygon2);
				}
			}
			if (!bool_9 && ((TinhmongbangViewModel)jINxCTUmngu).ShowFootingBeam && stripFootingOnCanvas.FrameLine != null && stripFootingOnCanvas.FrameLine.Count >= 2)
			{
				DcFxCenSU6g(canvas_0, ok0xCh12N7j(stripFootingOnCanvas.FrameLine[0].X), N6gxCwAc0wK(stripFootingOnCanvas.FrameLine[0].Y), ok0xCh12N7j(stripFootingOnCanvas.FrameLine[1].X), N6gxCwAc0wK(stripFootingOnCanvas.FrameLine[1].Y), brush_2, flag ? 2.5 : 1.5);
				double num54 = stripFootingOnCanvas.Profile.Bd / 1000.0 / 2.0;
				double x3 = stripFootingOnCanvas.FrameLine[0].X;
				double y2 = stripFootingOnCanvas.FrameLine[0].Y;
				double x4 = stripFootingOnCanvas.FrameLine[1].X;
				double y3 = stripFootingOnCanvas.FrameLine[1].Y;
				double num55 = x4 - x3;
				double num56 = y3 - y2;
				double num57 = Math.Sqrt(num55 * num55 + num56 * num56);
				if (num57 > 0.001)
				{
					double num58 = (0.0 - num56) / num57;
					double num59 = num55 / num57;
					Polygon polygon3 = new Polygon();
					polygon3.Stroke = new SolidColorBrush(Color.FromArgb(180, byte.MaxValue, 80, 80));
					polygon3.StrokeThickness = 1.5;
					polygon3.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 2.0 });
					polygon3.Fill = new SolidColorBrush(Color.FromArgb(30, byte.MaxValue, 100, 100));
					Polygon polygon4 = polygon3;
					polygon4.Points.Add(new Point(ok0xCh12N7j(x3 + num58 * num54), N6gxCwAc0wK(y2 + num59 * num54)));
					polygon4.Points.Add(new Point(ok0xCh12N7j(x3 - num58 * num54), N6gxCwAc0wK(y2 - num59 * num54)));
					polygon4.Points.Add(new Point(ok0xCh12N7j(x4 - num58 * num54), N6gxCwAc0wK(y3 - num59 * num54)));
					polygon4.Points.Add(new Point(ok0xCh12N7j(x4 + num58 * num54), N6gxCwAc0wK(y3 + num59 * num54)));
					canvas_0.Children.Add(polygon4);
				}
			}
			double x5 = ok0xCh12N7j(stripFootingOnCanvas.CenterX);
			double num60 = N6gxCwAc0wK(stripFootingOnCanvas.CenterY);
			if (!bool_9 && ((TinhmongbangViewModel)jINxCTUmngu).ShowFootingSlab)
			{
				string text8 = $"M{RZDbsSbi3DC + 1}";
				AddText(canvas_0, x5, num60 - 8.0, text8, 10.0, Colors.White, centerAlign: true);
			}
			if (!bool_9 && ((TinhmongbangViewModel)jINxCTUmngu).ShowFootingBeam)
			{
				string text9 = $"GM{RZDbsSbi3DC + 1}_{stripFootingOnCanvas.Profile.Bd}x{stripFootingOnCanvas.Profile.Hd}";
				AddText(canvas_0, x5, num60 + 8.0, text9, 9.0, Color.FromRgb(byte.MaxValue, 200, 100), centerAlign: true);
			}
			if (!bool_9 || (!((TinhmongbangViewModel)jINxCTUmngu).ShowBeamRebarLong && !((TinhmongbangViewModel)jINxCTUmngu).ShowBeamRebarStir))
			{
				continue;
			}
			List<GradeBeamBatchItem> source = ((TinhmongbangViewModel)jINxCTUmngu).GradeBeamDesignResults.Where((GradeBeamBatchItem r) => r.Id == $"GM{RZDbsSbi3DC + 1}").ToList();
			if (!source.Any())
			{
				continue;
			}
			foreach (IGrouping<string, GradeBeamBatchItem> item10 in (from r in source
				group r by r.GroupDetailName).OrderBy((IGrouping<string, GradeBeamBatchItem> g) =>
			{
				int num93 = g.Key.LastIndexOf('.');
				int result;
				return (num93 >= 0 && int.TryParse(g.Key.Substring(num93 + 1), out result)) ? result : 0;
			}).ToList())
			{
				GradeBeamBatchItem gradeBeamBatchItem = item10.FirstOrDefault((GradeBeamBatchItem r) => r.Location == "Start") ?? item10.First();
				GradeBeamBatchItem? obj7 = item10.FirstOrDefault((GradeBeamBatchItem r) => r.Location == "Mid") ?? item10.First();
				GradeBeamBatchItem gradeBeamBatchItem2 = item10.FirstOrDefault((GradeBeamBatchItem r) => r.Location == "End") ?? item10.First();
				double num61 = ok0xCh12N7j(gradeBeamBatchItem.X1);
				double num62 = N6gxCwAc0wK(gradeBeamBatchItem.Y1);
				double num63 = ok0xCh12N7j(gradeBeamBatchItem.X2);
				double num64 = N6gxCwAc0wK(gradeBeamBatchItem.Y2);
				double x6 = num63 - num61;
				double num65 = Math.Atan2(num64 - num62, x6) * 180.0 / Math.PI;
				if (!(num65 <= 90.0) || num65 < -90.0)
				{
					num65 += 180.0;
					if (!(num65 <= 180.0))
					{
						num65 -= 360.0;
					}
				}
				double num66;
				double num67;
				if (Math.Abs(num65) <= 45.0 || !(Math.Abs(num65) < 135.0))
				{
					num66 = 0.0;
					num67 = -1.0;
				}
				else
				{
					num66 = -1.0;
					num67 = 0.0;
				}
				double num68 = 10.0;
				double num69 = 10.0;
				double num70 = 0.2;
				double num71 = num61 + (num63 - num61) * num70;
				double num72 = num62 + (num64 - num62) * num70;
				string rebarProvidedTop = gradeBeamBatchItem.RebarProvidedTop;
				if (((TinhmongbangViewModel)jINxCTUmngu).ShowBeamRebarLong && !string.IsNullOrEmpty(rebarProvidedTop))
				{
					double x7 = num71 + num66 * num68;
					double y4 = num72 + num67 * num68;
					AddText(canvas_0, x7, y4, rebarProvidedTop, 8.5, CRlxCMj9vXK(rebarProvidedTop), centerAlign: true, num65);
				}
				string rebarProvidedBot = gradeBeamBatchItem.RebarProvidedBot;
				if (((TinhmongbangViewModel)jINxCTUmngu).ShowBeamRebarLong && !string.IsNullOrEmpty(rebarProvidedBot))
				{
					double x8 = num71 - num66 * num69;
					double y5 = num72 - num67 * num69;
					AddText(canvas_0, x8, y5, rebarProvidedBot, 8.5, CRlxCMj9vXK(rebarProvidedBot), centerAlign: true, num65);
				}
				string stirrupProvided = gradeBeamBatchItem.StirrupProvided;
				if (((TinhmongbangViewModel)jINxCTUmngu).ShowBeamRebarStir && !string.IsNullOrEmpty(stirrupProvided))
				{
					double x9 = num71 + num66 * (num68 + 12.0);
					double y6 = num72 + num67 * (num68 + 12.0);
					AddText(canvas_0, x9, y6, stirrupProvided, 8.0, SSixC9VuaWn(stirrupProvided), centerAlign: true, num65);
				}
				double num73 = 0.5;
				double num74 = num61 + (num63 - num61) * num73;
				double num75 = num62 + (num64 - num62) * num73;
				string rebarProvidedTop2 = obj7.RebarProvidedTop;
				if (((TinhmongbangViewModel)jINxCTUmngu).ShowBeamRebarLong && !string.IsNullOrEmpty(rebarProvidedTop2))
				{
					double x10 = num74 + num66 * num68;
					double y7 = num75 + num67 * num68;
					AddText(canvas_0, x10, y7, rebarProvidedTop2, 8.5, CRlxCMj9vXK(rebarProvidedTop2), centerAlign: true, num65);
				}
				string rebarProvidedBot2 = obj7.RebarProvidedBot;
				if (((TinhmongbangViewModel)jINxCTUmngu).ShowBeamRebarLong && !string.IsNullOrEmpty(rebarProvidedBot2))
				{
					double x11 = num74 - num66 * num69;
					double y8 = num75 - num67 * num69;
					AddText(canvas_0, x11, y8, rebarProvidedBot2, 8.5, CRlxCMj9vXK(rebarProvidedBot2), centerAlign: true, num65);
				}
				string stirrupProvided2 = obj7.StirrupProvided;
				if (((TinhmongbangViewModel)jINxCTUmngu).ShowBeamRebarStir && !string.IsNullOrEmpty(stirrupProvided2))
				{
					double x12 = num74 - num66 * (num69 + 12.0);
					double y9 = num75 - num67 * (num69 + 12.0);
					AddText(canvas_0, x12, y9, stirrupProvided2, 8.0, SSixC9VuaWn(stirrupProvided2), centerAlign: true, num65);
				}
				double num76 = 0.8;
				double num77 = num61 + (num63 - num61) * num76;
				double num78 = num62 + (num64 - num62) * num76;
				string rebarProvidedTop3 = gradeBeamBatchItem2.RebarProvidedTop;
				if (((TinhmongbangViewModel)jINxCTUmngu).ShowBeamRebarLong && !string.IsNullOrEmpty(rebarProvidedTop3))
				{
					double x13 = num77 + num66 * num68;
					double y10 = num78 + num67 * num68;
					AddText(canvas_0, x13, y10, rebarProvidedTop3, 8.5, CRlxCMj9vXK(rebarProvidedTop3), centerAlign: true, num65);
				}
				string rebarProvidedBot3 = gradeBeamBatchItem2.RebarProvidedBot;
				if (((TinhmongbangViewModel)jINxCTUmngu).ShowBeamRebarLong && !string.IsNullOrEmpty(rebarProvidedBot3))
				{
					double x14 = num77 - num66 * num69;
					double y11 = num78 - num67 * num69;
					AddText(canvas_0, x14, y11, rebarProvidedBot3, 8.5, CRlxCMj9vXK(rebarProvidedBot3), centerAlign: true, num65);
				}
				string stirrupProvided3 = gradeBeamBatchItem2.StirrupProvided;
				if (((TinhmongbangViewModel)jINxCTUmngu).ShowBeamRebarStir && !string.IsNullOrEmpty(stirrupProvided3))
				{
					double x15 = num77 + num66 * (num68 + 12.0);
					double y12 = num78 + num67 * (num68 + 12.0);
					AddText(canvas_0, x15, y12, stirrupProvided3, 8.0, SSixC9VuaWn(stirrupProvided3), centerAlign: true, num65);
				}
			}
		}
		if (!bool_9 || (!((TinhmongbangViewModel)jINxCTUmngu).ShowCapRebarTop && !((TinhmongbangViewModel)jINxCTUmngu).ShowCapRebarBot) || ((TinhmongbangViewModel)jINxCTUmngu).CapStripDesignResults == null || ((TinhmongbangViewModel)jINxCTUmngu).CapStripDesignResults.Count <= 0)
		{
			return;
		}
		string Cjkbs8aj0t2 = ((TinhmongbangViewModel)jINxCTUmngu).SelectedStory;
		List<SlabDesignResult> list8 = ((TinhmongbangViewModel)jINxCTUmngu).CapStripDesignResults.Where((SlabDesignResult r) => r.StripData != null && (string.IsNullOrEmpty(Cjkbs8aj0t2) || r.StripData.Story == Cjkbs8aj0t2) && Math.Abs(r.StripData.StartX) + Math.Abs(r.StripData.StartY) + Math.Abs(r.StripData.EndX) + Math.Abs(r.StripData.EndY) > 0.001).ToList();
		if (list8.Count <= 0)
		{
			return;
		}
		List<IGrouping<string, SlabDesignResult>> list9 = (from r in list8
			group r by r.StripData.StripName).ToList();
		Color color3 = Color.FromArgb(120, 76, 175, 80);
		DoubleCollection strokeDashArray = new DoubleCollection { 4.0, 3.0 };
		foreach (IGrouping<string, SlabDesignResult> item11 in list9)
		{
			EtabsForceResult stripData = item11.First().StripData;
			double num79 = ok0xCh12N7j(stripData.StartX);
			double num80 = N6gxCwAc0wK(stripData.StartY);
			double num81 = ok0xCh12N7j(stripData.EndX);
			double num82 = N6gxCwAc0wK(stripData.EndY);
			Line element5 = new Line
			{
				X1 = num79,
				Y1 = num80,
				X2 = num81,
				Y2 = num82,
				Stroke = new SolidColorBrush(color3),
				StrokeThickness = 1.5,
				StrokeDashArray = strokeDashArray
			};
			canvas_0.Children.Add(element5);
			double x16 = num81 - num79;
			double num83 = Math.Atan2(num82 - num80, x16) * 180.0 / Math.PI;
			if (!(num83 <= 90.0) || num83 < -90.0)
			{
				num83 += 180.0;
				if (!(num83 <= 180.0))
				{
					num83 -= 360.0;
				}
			}
			int num84;
			double num85;
			if (Math.Abs(num83) <= 45.0)
			{
				num84 = 0;
			}
			else
			{
				num84 = ((Math.Abs(num83) < 135.0) ? 1 : 0);
				if (num84 != 0)
				{
					num85 = num83;
					goto IL_28af;
				}
			}
			num85 = num83;
			goto IL_28af;
			IL_28af:
			double rotation = num85;
			double num86 = num83 * Math.PI / 180.0;
			double num87 = 0.0 - Math.Sin(num86);
			double num88 = Math.Cos(num86);
			double num89 = (num79 + num81) / 2.0;
			double num90 = (num80 + num82) / 2.0;
			if (num84 == 0)
			{
				num89 -= 28.0;
			}
			else
			{
				num90 -= 22.0;
			}
			SlabDesignResult slabDesignResult = (from r in item11
				where r.Location.Contains("Trên") || r.Location.Contains("Top")
				orderby r.As_req descending
				select r).FirstOrDefault();
			SlabDesignResult slabDesignResult2 = (from r in item11
				where r.Location.Contains("Dưới") || r.Location.Contains("Bot")
				orderby r.As_req descending
				select r).FirstOrDefault();
			double num91 = 10.0;
			double num92 = 10.0;
			string text10 = ((num84 == 0) ? "T.X" : "T.Y");
			string text11 = ((num84 == 0) ? "B.X" : "B.Y");
			if (((TinhmongbangViewModel)jINxCTUmngu).ShowCapRebarTop && slabDesignResult != null && !string.IsNullOrEmpty(slabDesignResult.RebarLayout) && slabDesignResult.RebarLayout != "-")
			{
				double x17 = num89 + num87 * num91;
				double y13 = num90 + num88 * num91;
				string text12 = text10 + ": " + slabDesignResult.RebarLayout;
				AddText(canvas_0, x17, y13, text12, 8.5, CRlxCMj9vXK(slabDesignResult.RebarLayout), centerAlign: true, rotation);
			}
			if (((TinhmongbangViewModel)jINxCTUmngu).ShowCapRebarBot && slabDesignResult2 != null && !string.IsNullOrEmpty(slabDesignResult2.RebarLayout) && slabDesignResult2.RebarLayout != "-")
			{
				double x18 = num89 - num87 * num92;
				double y14 = num90 - num88 * num92;
				string text13 = text11 + ": " + slabDesignResult2.RebarLayout;
				AddText(canvas_0, x18, y14, text13, 8.5, CRlxCMj9vXK(slabDesignResult2.RebarLayout), centerAlign: true, rotation);
			}
		}
	}

	private void oLQxLzkNSSy(object sender, MouseWheelEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (sender is Canvas relativeTo)
		{
			Point position = e.GetPosition(relativeTo);
			double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
			double num2 = (position.X - WAVxCZpKaxB) / JSqxC3a3ZsM;
			double num3 = (position.Y - ulExCPjA9Ag) / JSqxC3a3ZsM;
			JSqxC3a3ZsM *= num;
			WAVxCZpKaxB = position.X - num2 * JSqxC3a3ZsM;
			ulExCPjA9Ag = position.Y - num3 * JSqxC3a3ZsM;
			zSsxLp3Hh4k();
		}
	}

	private void pi6xCVlVtSc(object sender, MouseButtonEventArgs e)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (sender is Canvas canvas)
		{
			if (((TinhmongbangViewModel)jINxCTUmngu).IsColumnSweepMode && UfhxCSZcPtc)
			{
				UfhxCSZcPtc = false;
				zSsxLp3Hh4k();
			}
			else
			{
				SpxxCRRMoaD = true;
				Ev9xCJnkylZ = e.GetPosition(canvas);
				canvas.CaptureMouse();
			}
		}
	}

	private void Se3xCnOMljq(object sender, MouseButtonEventArgs e)
	{
		if (sender is Canvas canvas)
		{
			SpxxCRRMoaD = false;
			canvas.ReleaseMouseCapture();
		}
	}

	private void kknxCsxaJnE(object sender, MouseEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_0795: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		if (!(sender is Canvas canvas))
		{
			return;
		}
		if (SpxxCRRMoaD)
		{
			Point position = e.GetPosition(canvas);
			WAVxCZpKaxB += position.X - Ev9xCJnkylZ.X;
			ulExCPjA9Ag += position.Y - Ev9xCJnkylZ.Y;
			Ev9xCJnkylZ = position;
			zSsxLp3Hh4k();
		}
		else
		{
			if (canvas != ModelCanvas)
			{
				return;
			}
			if (!TiqxC0oJ2a2 || ok0xCh12N7j == null)
			{
				if (!((TinhmongbangViewModel)jINxCTUmngu).IsTwoPointMode || !n6QxCf7o6G9 || ok0xCh12N7j == null)
				{
					if (!((TinhmongbangViewModel)jINxCTUmngu).IsColumnSweepMode || !UfhxCSZcPtc || ok0xCh12N7j == null)
					{
						if (!((TinhmongbangViewModel)jINxCTUmngu).IsColumnToFootingMode || !RphxC5MaOlH || ok0xCh12N7j == null)
						{
							return;
						}
						zSsxLp3Hh4k();
						Point position2 = e.GetPosition(canvas);
						double num = vOSxCQfkNHS(position2.X);
						double num2 = j4NxC6UGBcw(position2.Y);
						double arg = num;
						double arg2 = num2;
						(double, double, bool) tuple = MBixCCV7vlK(num, num2);
						var (num3, num4, _) = tuple;
						if (!tuple.Item3)
						{
							(double, double, int) tuple3 = olkxCiqhTRH(num, num2);
							var (num5, num6, _) = tuple3;
							if (tuple3.Item3 >= 0)
							{
								arg = num5;
								arg2 = num6;
							}
						}
						else
						{
							arg = num3;
							arg2 = num4;
						}
						double num7 = ok0xCh12N7j(d4axCuqX8Me);
						double num8 = N6gxCwAc0wK(rqBxC11sc7H);
						Ellipse element = new Ellipse
						{
							Width = 10.0,
							Height = 10.0,
							Fill = Brushes.LimeGreen
						};
						Canvas.SetLeft(element, num7 - 5.0);
						Canvas.SetTop(element, num8 - 5.0);
						canvas.Children.Add(element);
						double num9 = ok0xCh12N7j(arg);
						double num10 = N6gxCwAc0wK(arg2);
						Line line = new Line();
						line.X1 = num7;
						line.Y1 = num8;
						line.X2 = num9;
						line.Y2 = num10;
						line.Stroke = Brushes.LimeGreen;
						line.StrokeThickness = 2.0;
						line.StrokeDashArray = new DoubleCollection(new double[2] { 6.0, 3.0 });
						Line element2 = line;
						canvas.Children.Add(element2);
						Ellipse element3 = new Ellipse
						{
							Width = 10.0,
							Height = 10.0,
							Stroke = Brushes.LimeGreen,
							StrokeThickness = 2.0,
							Fill = new SolidColorBrush(Color.FromArgb(100, 0, byte.MaxValue, 0))
						};
						Canvas.SetLeft(element3, num9 - 5.0);
						Canvas.SetTop(element3, num10 - 5.0);
						canvas.Children.Add(element3);
					}
					else
					{
						zSsxLp3Hh4k();
						Point position3 = e.GetPosition(canvas);
						double double_ = vOSxCQfkNHS(position3.X);
						double double_2 = j4NxC6UGBcw(position3.Y);
						(double, double, int) tuple5 = olkxCiqhTRH(double_, double_2);
						double item = tuple5.Item1;
						double item2 = tuple5.Item2;
						int item3 = tuple5.Item3;
						double num11 = ok0xCh12N7j(lTTxCW4BhKA);
						double num12 = N6gxCwAc0wK(DcOxC8BFlhD);
						Ellipse element4 = new Ellipse
						{
							Width = 12.0,
							Height = 12.0,
							Fill = Brushes.Orange
						};
						Canvas.SetLeft(element4, num11 - 6.0);
						Canvas.SetTop(element4, num12 - 6.0);
						canvas.Children.Add(element4);
						double num13 = ((item3 < 0) ? position3.X : ok0xCh12N7j(item));
						double num14 = ((item3 < 0) ? position3.Y : N6gxCwAc0wK(item2));
						Line line = new Line();
						line.X1 = num11;
						line.Y1 = num12;
						line.X2 = num13;
						line.Y2 = num14;
						line.Stroke = Brushes.Orange;
						line.StrokeThickness = 2.5;
						line.StrokeDashArray = new DoubleCollection(new double[2] { 6.0, 3.0 });
						Line element5 = line;
						canvas.Children.Add(element5);
						if (item3 >= 0)
						{
							Ellipse element6 = new Ellipse
							{
								Width = 12.0,
								Height = 12.0,
								Stroke = Brushes.Orange,
								StrokeThickness = 2.0,
								Fill = new SolidColorBrush(Color.FromArgb(120, byte.MaxValue, 165, 0))
							};
							Canvas.SetLeft(element6, num13 - 6.0);
							Canvas.SetTop(element6, num14 - 6.0);
							canvas.Children.Add(element6);
						}
					}
				}
				else
				{
					zSsxLp3Hh4k();
					Point position4 = e.GetPosition(canvas);
					double num15 = vOSxCQfkNHS(position4.X);
					double num16 = j4NxC6UGBcw(position4.Y);
					(double, double, bool) tuple6 = MBixCCV7vlK(num15, num16);
					var (arg3, arg4, _) = tuple6;
					bool item4;
					if (!(item4 = tuple6.Item3))
					{
						arg3 = num15;
						arg4 = num16;
					}
					double num17 = ok0xCh12N7j(f9wxCI52a9P);
					double num18 = N6gxCwAc0wK(hasxCyiwxyI);
					Ellipse element7 = new Ellipse
					{
						Width = 10.0,
						Height = 10.0,
						Fill = Brushes.Yellow
					};
					Canvas.SetLeft(element7, num17 - 5.0);
					Canvas.SetTop(element7, num18 - 5.0);
					canvas.Children.Add(element7);
					double num19 = ok0xCh12N7j(arg3);
					double num20 = N6gxCwAc0wK(arg4);
					Line line = new Line();
					line.X1 = num17;
					line.Y1 = num18;
					line.X2 = num19;
					line.Y2 = num20;
					line.Stroke = Brushes.Yellow;
					line.StrokeThickness = 2.0;
					line.StrokeDashArray = new DoubleCollection(new double[2] { 6.0, 3.0 });
					Line element8 = line;
					canvas.Children.Add(element8);
					if (item4)
					{
						Ellipse element9 = new Ellipse
						{
							Width = 10.0,
							Height = 10.0,
							Stroke = Brushes.Yellow,
							StrokeThickness = 2.0,
							Fill = new SolidColorBrush(Color.FromArgb(100, byte.MaxValue, byte.MaxValue, 0))
						};
						Canvas.SetLeft(element9, num19 - 5.0);
						Canvas.SetTop(element9, num20 - 5.0);
						canvas.Children.Add(element9);
					}
				}
			}
			else
			{
				zSsxLp3Hh4k();
				Point position5 = e.GetPosition(canvas);
				iYTxCL3SIUM(canvas, MWQxC2nnfuo, position5);
			}
		}
	}

	private void l1FxCHcqXsU(object sender, MouseButtonEventArgs e)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (sender is Canvas canvas && e.ChangedButton == MouseButton.Left && !SpxxCRRMoaD && vOSxCQfkNHS != null && j4NxC6UGBcw != null && canvas == ModelCanvas)
		{
			TiqxC0oJ2a2 = true;
			MWQxC2nnfuo = e.GetPosition(canvas);
		}
	}

	private void oEZxCUwo72i(object sender, MouseButtonEventArgs e)
	{
		//IL_0df7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfc: Unknown result type (might be due to invalid IL or missing references)
		if (!(sender is Canvas canvas) || e.ChangedButton != MouseButton.Left || vOSxCQfkNHS == null || j4NxC6UGBcw == null || canvas != ModelCanvas)
		{
			return;
		}
		Point position = e.GetPosition(canvas);
		double num = 0.0;
		double num2 = 0.0;
		if (TiqxC0oJ2a2)
		{
			num = Math.Abs(position.X - MWQxC2nnfuo.X);
			num2 = Math.Abs(position.Y - MWQxC2nnfuo.Y);
		}
		bool flag = !TiqxC0oJ2a2 || (!(num >= 10.0) && num2 < 10.0);
		TiqxC0oJ2a2 = false;
		if (!((TinhmongbangViewModel)jINxCTUmngu).IsColumnSweepMode || flag)
		{
			if (flag)
			{
				if (((TinhmongbangViewModel)jINxCTUmngu).IsJoinMode)
				{
					double num3 = vOSxCQfkNHS(position.X);
					double num4 = j4NxC6UGBcw(position.Y);
					int num5 = -1;
					double num6 = double.MaxValue;
					for (int i = 0; i < ((TinhmongbangViewModel)jINxCTUmngu).TempFootings.Count; i++)
					{
						StripFootingOnCanvas stripFootingOnCanvas = ((TinhmongbangViewModel)jINxCTUmngu).TempFootings[i];
						if (stripFootingOnCanvas.BeamLine != null && stripFootingOnCanvas.BeamLine.Count >= 2)
						{
							double x = stripFootingOnCanvas.BeamLine[0].X;
							double y = stripFootingOnCanvas.BeamLine[0].Y;
							double x2 = stripFootingOnCanvas.BeamLine[1].X;
							double y2 = stripFootingOnCanvas.BeamLine[1].Y;
							double num7 = x2 - x;
							double num8 = y2 - y;
							double num9 = num7 * num7 + num8 * num8;
							double num10 = 0.0;
							if (num9 > 0.0001)
							{
								num10 = ((num3 - x) * num7 + (num4 - y) * num8) / num9;
								num10 = Math.Max(0.0, Math.Min(1.0, num10));
							}
							double num11 = x + num10 * num7;
							double num12 = y + num10 * num8;
							double num13 = Math.Sqrt((num3 - num11) * (num3 - num11) + (num4 - num12) * (num4 - num12));
							if (num13 < num6)
							{
								num6 = num13;
								num5 = i;
							}
						}
					}
					double num14 = ((TinhmongbangViewModel)jINxCTUmngu).Profile.B / 1000.0 / 2.0 + 0.3;
					if (num5 >= 0 && num6 < num14)
					{
						if (zx7xCrEVe6B >= 0)
						{
							((TinhmongbangViewModel)jINxCTUmngu).unmxHNG8Zpb(zx7xCrEVe6B, num5);
							zx7xCrEVe6B = -1;
						}
						else
						{
							zx7xCrEVe6B = num5;
							((TinhmongbangViewModel)jINxCTUmngu).SelectedFootingIndex = num5;
						}
					}
					zSsxLp3Hh4k();
					return;
				}
				if (!((TinhmongbangViewModel)jINxCTUmngu).IsColumnToFootingMode)
				{
					if (!((TinhmongbangViewModel)jINxCTUmngu).IsTwoPointMode)
					{
						vOSxCQfkNHS(position.X);
						j4NxC6UGBcw(position.Y);
						int num15 = -1;
						double num16 = double.MaxValue;
						for (int j = 0; j < ((TinhmongbangViewModel)jINxCTUmngu).TempFootings.Count; j++)
						{
							StripFootingOnCanvas stripFootingOnCanvas2 = ((TinhmongbangViewModel)jINxCTUmngu).TempFootings[j];
							double num17 = ok0xCh12N7j(stripFootingOnCanvas2.CenterX);
							double num18 = N6gxCwAc0wK(stripFootingOnCanvas2.CenterY);
							double num19 = Math.Sqrt(Math.Pow(num17 - position.X, 2.0) + Math.Pow(num18 - position.Y, 2.0));
							if (!(num19 >= num16))
							{
								num16 = num19;
								num15 = j;
							}
						}
						string text = null;
						double double_ = 0.0;
						bool bool_ = false;
						double num20 = double.MaxValue;
						foreach (dynamic item in ((TinhmongbangViewModel)jINxCTUmngu).GridLinesX)
						{
							double num21 = (double)item.Value;
							double num22 = Math.Abs(ok0xCh12N7j(num21) - position.X);
							if (num22 < num20)
							{
								string WjRbsujvOOY = (string)item.Name;
								if (!((TinhmongbangViewModel)jINxCTUmngu).TempFootings.Any((StripFootingOnCanvas f) => f.GridName == WjRbsujvOOY))
								{
									num20 = num22;
									text = WjRbsujvOOY;
									double_ = num21;
									bool_ = true;
								}
							}
						}
						foreach (dynamic item2 in ((TinhmongbangViewModel)jINxCTUmngu).GridLinesY)
						{
							double num23 = (double)item2.Value;
							double num24 = Math.Abs(N6gxCwAc0wK(num23) - position.Y);
							if (num24 < num20)
							{
								string VrCbs7QcH1H = (string)item2.Name;
								if (!((TinhmongbangViewModel)jINxCTUmngu).TempFootings.Any((StripFootingOnCanvas f) => f.GridName == VrCbs7QcH1H))
								{
									num20 = num24;
									text = VrCbs7QcH1H;
									double_ = num23;
									bool_ = false;
								}
							}
						}
						double num25 = 25.0;
						if (num15 < 0 || !(num16 <= num20) || !(num16 < num25))
						{
							if (text != null && num20 < num25 && ((TinhmongbangViewModel)jINxCTUmngu).IsPlacingMode)
							{
								((TinhmongbangViewModel)jINxCTUmngu).gvKxHCSFYXm(text, double_, bool_);
								((TinhmongbangViewModel)jINxCTUmngu).SelectedFootingIndex = -1;
							}
							else
							{
								((TinhmongbangViewModel)jINxCTUmngu).SelectedFootingIndex = -1;
							}
						}
						else
						{
							((TinhmongbangViewModel)jINxCTUmngu).SelectedFootingIndex = num15;
						}
						zSsxLp3Hh4k();
						return;
					}
					double double_2 = vOSxCQfkNHS(position.X);
					double double_3 = j4NxC6UGBcw(position.Y);
					(double, double, bool) tuple = MBixCCV7vlK(double_2, double_3);
					var (double_4, double_5, _) = tuple;
					if (tuple.Item3)
					{
						if (!n6QxCf7o6G9)
						{
							f9wxCI52a9P = double_4;
							hasxCyiwxyI = double_5;
							n6QxCf7o6G9 = true;
						}
						else
						{
							((TinhmongbangViewModel)jINxCTUmngu).XlxxHecnkRR(f9wxCI52a9P, hasxCyiwxyI, double_4, double_5);
							n6QxCf7o6G9 = false;
						}
					}
					zSsxLp3Hh4k();
					return;
				}
				double num26 = vOSxCQfkNHS(position.X);
				double num27 = j4NxC6UGBcw(position.Y);
				if (RphxC5MaOlH)
				{
					double double_6 = num26;
					double double_7 = num27;
					(double, double, bool) tuple3 = MBixCCV7vlK(num26, num27);
					var (num28, num29, _) = tuple3;
					if (!tuple3.Item3)
					{
						(double, double, int) tuple5 = olkxCiqhTRH(num26, num27);
						var (num30, num31, _) = tuple5;
						if (tuple5.Item3 >= 0)
						{
							double_6 = num30;
							double_7 = num31;
						}
					}
					else
					{
						double_6 = num28;
						double_7 = num29;
					}
					((TinhmongbangViewModel)jINxCTUmngu).V82xH9BZ9sh(d4axCuqX8Me, rqBxC11sc7H, double_6, double_7, "Col→Móng", true, true);
					RphxC5MaOlH = false;
				}
				else
				{
					(double, double, int) tuple7 = olkxCiqhTRH(num26, num27);
					var (num32, num33, _) = tuple7;
					if (tuple7.Item3 >= 0)
					{
						d4axCuqX8Me = num32;
						rqBxC11sc7H = num33;
						RphxC5MaOlH = true;
					}
				}
				zSsxLp3Hh4k();
				return;
			}
			if (((TinhmongbangViewModel)jINxCTUmngu).IsPlacingMode)
			{
				double num34 = Math.Min(vOSxCQfkNHS(MWQxC2nnfuo.X), vOSxCQfkNHS(position.X));
				double num35 = Math.Max(vOSxCQfkNHS(MWQxC2nnfuo.X), vOSxCQfkNHS(position.X));
				double num36 = Math.Min(j4NxC6UGBcw(MWQxC2nnfuo.Y), j4NxC6UGBcw(position.Y));
				double num37 = Math.Max(j4NxC6UGBcw(MWQxC2nnfuo.Y), j4NxC6UGBcw(position.Y));
				foreach (dynamic item3 in ((TinhmongbangViewModel)jINxCTUmngu).GridLinesX)
				{
					double num38 = (double)item3.Value;
					if (num38 >= num34 && num38 <= num35)
					{
						((TinhmongbangViewModel)jINxCTUmngu).gvKxHCSFYXm((string)item3.Name, num38, true);
					}
				}
				foreach (dynamic item4 in ((TinhmongbangViewModel)jINxCTUmngu).GridLinesY)
				{
					double num39 = (double)item4.Value;
					if (num39 >= num36 && num39 <= num37)
					{
						((TinhmongbangViewModel)jINxCTUmngu).gvKxHCSFYXm((string)item4.Name, num39, false);
					}
				}
				((TinhmongbangViewModel)jINxCTUmngu).SelectedFootingIndex = -1;
			}
			zSsxLp3Hh4k();
			return;
		}
		double val = vOSxCQfkNHS(Math.Min(MWQxC2nnfuo.X, position.X));
		double val2 = vOSxCQfkNHS(Math.Max(MWQxC2nnfuo.X, position.X));
		double val3 = j4NxC6UGBcw(Math.Max(MWQxC2nnfuo.Y, position.Y));
		double val4 = j4NxC6UGBcw(Math.Min(MWQxC2nnfuo.Y, position.Y));
		double num40 = Math.Min(val, val2);
		double num41 = Math.Max(val, val2);
		double num42 = Math.Min(val3, val4);
		double num43 = Math.Max(val3, val4);
		List<(double, double)> list = new List<(double, double)>();
		foreach (dynamic column in ((TinhmongbangViewModel)jINxCTUmngu).Columns)
		{
			double num44 = (double)column.X;
			double num45 = (double)column.Y;
			if (num44 >= num40 && num44 <= num41 && num45 >= num42 && num45 <= num43)
			{
				list.Add((num44, num45));
			}
		}
		foreach (dynamic refColumn in ((TinhmongbangViewModel)jINxCTUmngu).RefColumns)
		{
			double num46 = (double)refColumn.X;
			double num47 = (double)refColumn.Y;
			if (num46 >= num40 && num46 <= num41 && num47 >= num42 && num47 <= num43)
			{
				list.Add((num46, num47));
			}
		}
		if (list.Count >= 2)
		{
			double num48 = num41 - num40;
			double num49 = num43 - num42;
			if (num48 < num49)
			{
				list = list.OrderBy(((double X, double Y) c) => c.Y).ToList();
				double num50 = list.Average(((double X, double Y) c) => c.X);
				for (int num51 = 0; num51 < list.Count - 1; num51++)
				{
					((TinhmongbangViewModel)jINxCTUmngu).V82xH9BZ9sh(num50, list[num51].Item2, num50, list[num51 + 1].Item2, "Sweep", num51 == 0, num51 == list.Count - 2);
				}
			}
			else
			{
				list = list.OrderBy(((double X, double Y) c) => c.X).ToList();
				double num52 = list.Average(((double X, double Y) c) => c.Y);
				for (int num53 = 0; num53 < list.Count - 1; num53++)
				{
					((TinhmongbangViewModel)jINxCTUmngu).V82xH9BZ9sh(list[num53].Item1, num52, list[num53 + 1].Item1, num52, "Sweep", num53 == 0, num53 == list.Count - 2);
				}
			}
		}
		zSsxLp3Hh4k();
	}

	private void iYTxCL3SIUM(Canvas canvas_0, Point point_2, Point point_3)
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
		canvas_0.Children.Add(element);
	}

	private (double, double, bool) MBixCCV7vlK(double double_12, double double_13)
	{
		if (((TinhmongbangViewModel)jINxCTUmngu).GridLinesX.Count == 0 || ((TinhmongbangViewModel)jINxCTUmngu).GridLinesY.Count == 0)
		{
			return (0.0, 0.0, false);
		}
		double num = double.MaxValue;
		double item = 0.0;
		double item2 = 0.0;
		foreach (dynamic item3 in ((TinhmongbangViewModel)jINxCTUmngu).GridLinesX)
		{
			double num2 = (double)item3.Value;
			foreach (dynamic item4 in ((TinhmongbangViewModel)jINxCTUmngu).GridLinesY)
			{
				double num3 = (double)item4.Value;
				double num4 = Math.Sqrt(Math.Pow(double_12 - num2, 2.0) + Math.Pow(double_13 - num3, 2.0));
				if (num4 < num)
				{
					num = num4;
					item = num2;
					item2 = num3;
				}
			}
		}
		if (num >= 2.0)
		{
			return (0.0, 0.0, false);
		}
		return (item, item2, true);
	}

	private (double, double, int) olkxCiqhTRH(double double_12, double double_13)
	{
		double num = double.MaxValue;
		double item = 0.0;
		double item2 = 0.0;
		int item3 = -1;
		int num2 = 0;
		foreach (dynamic refColumn in ((TinhmongbangViewModel)jINxCTUmngu).RefColumns)
		{
			double num3 = (double)refColumn.X;
			double num4 = (double)refColumn.Y;
			double num5 = Math.Sqrt(Math.Pow(double_12 - num3, 2.0) + Math.Pow(double_13 - num4, 2.0));
			if (!(num5 >= num))
			{
				num = num5;
				item = num3;
				item2 = num4;
				item3 = num2;
			}
			num2++;
		}
		foreach (dynamic column in ((TinhmongbangViewModel)jINxCTUmngu).Columns)
		{
			double num6 = (double)column.X;
			double num7 = (double)column.Y;
			double num8 = Math.Sqrt(Math.Pow(double_12 - num6, 2.0) + Math.Pow(double_13 - num7, 2.0));
			if (!(num8 >= num))
			{
				num = num8;
				item = num6;
				item2 = num7;
				item3 = num2;
			}
			num2++;
		}
		if (num >= 1.5)
		{
			return (0.0, 0.0, -1);
		}
		return (item, item2, item3);
	}

	private void DcFxCenSU6g(Canvas canvas_0, double double_12, double double_13, double double_14, double double_15, Brush brush_0, double double_16)
	{
		canvas_0.Children.Add(new Line
		{
			X1 = double_12,
			Y1 = double_13,
			X2 = double_14,
			Y2 = double_15,
			Stroke = brush_0,
			StrokeThickness = double_16
		});
	}

	private void AddText(Canvas canvas, double x, double y, string text, double fontSize, Color color, bool centerAlign = false, double rotation = 0.0)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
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
		canvas.Children.Add(textBlock);
	}

	private string qhqxClNN65v(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			int num = string_0.IndexOf('(');
			if (num > 0)
			{
				return string_0.Substring(0, num).Trim();
			}
			return string_0;
		}
		return "";
	}

	private Color CRlxCMj9vXK(string string_0)
	{
		Match match = Regex.Match(string_0 ?? "", "d(\\d+)");
		if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
		{
			if (result > 12)
			{
				if (result > 16)
				{
					if (result > 20)
					{
						return Color.FromRgb(244, 143, 177);
					}
					return Color.FromRgb(byte.MaxValue, 204, 128);
				}
				return Color.FromRgb(129, 212, 250);
			}
			return Color.FromRgb(165, 214, 167);
		}
		return Colors.White;
	}

	private Color SSixC9VuaWn(string string_0)
	{
		Match match = Regex.Match(string_0 ?? "", "a(\\d+)");
		if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
		{
			return Colors.LightGray;
		}
		if (result <= 100)
		{
			return Color.FromRgb(239, 154, 154);
		}
		if (result <= 150)
		{
			return Color.FromRgb(byte.MaxValue, 245, 157);
		}
		return Color.FromRgb(224, 224, 224);
	}

	private void sdRxCxP23ar(object sender, RoutedEventArgs e)
	{
		RebarConfigWindow rebarConfigWindow2 = new RebarConfigWindow();
		rebarConfigWindow2.Owner = this;
		rebarConfigWindow2.ShowDialog();
	}


	[CompilerGenerated]
	private void uJ8xCmuNWUo(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ShowGrid" || e.PropertyName == "ShowColumns" || e.PropertyName == "ShowBeams" || e.PropertyName == "ShowSlabs" || e.PropertyName == "ShowRefColumns" || e.PropertyName == "IsPlacingMode" || e.PropertyName == "ShowFootingSlab" || e.PropertyName == "ShowFootingBeam" || e.PropertyName == "ShowColumnForceP" || e.PropertyName == "ShowRequiredArea" || e.PropertyName == "SoilBearingCapacity" || e.PropertyName == "ShowBeamRebarLong" || e.PropertyName == "ShowBeamRebarStir" || e.PropertyName == "ShowCapRebarTop" || e.PropertyName == "ShowCapRebarBot" || e.PropertyName == "GradeBeamDesignResults" || e.PropertyName == "CapStripDesignResults" || e.PropertyName == "ShowBeamLabels" || e.PropertyName == "ShowBeamSections")
		{
			zSsxLp3Hh4k();
		}
	}

	[CompilerGenerated]
	private void MDGxCjj1WJy(object object_3)
	{
		Close();
	}

	[CompilerGenerated]
	private int uQFxCN7GVMT(object object_3)
	{
		return ((ItemsControl)lbSlabs).Items.IndexOf(object_3);
	}

	[CompilerGenerated]
	private bool lerxCcikty7(int int_1)
	{
		if (int_1 < 0)
		{
			return false;
		}
		return int_1 < ((TinhmongbangViewModel)jINxCTUmngu).TempFootings.Count;
	}

	internal static bool f3yFH56CeqUb5H23LlKv()
	{
		return AqOCeH6CiWf7HREjfyHc == null;
	}
}
