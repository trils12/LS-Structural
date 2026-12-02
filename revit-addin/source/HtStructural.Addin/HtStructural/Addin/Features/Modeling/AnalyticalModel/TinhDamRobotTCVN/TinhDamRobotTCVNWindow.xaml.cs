using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamRobotTCVN;

public partial class TinhDamRobotTCVNWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private TinhDamRobotTCVNViewModel jXemUDFrBxJ;

	private double IlTmUbZPl8R = 1.0;

	private double QCrmUvvseYp;

	private double yymmUBC3mEB;

	private bool HUomUGF8dcF;

	private Point ULLmUhk7MFj;

	private double gsamUwyOrZy;

	private double Pc4mUQ87l4y;

	private bool WVrmU6TMEOq;

	private static object HgFGAO6RUOm1N0wVRXFg;

	public TinhDamRobotTCVNWindow(TinhDamRobotTCVNViewModel tinhDamRobotTCVNViewModel_1)
	{
		InitializeComponent();
		DataContext = tinhDamRobotTCVNViewModel_1;
		jXemUDFrBxJ = tinhDamRobotTCVNViewModel_1;
		jXemUDFrBxJ.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "ShowBeamName" || e.PropertyName == "ShowSection" || e.PropertyName == "ShowTopRebar" || e.PropertyName == "ShowBotRebar" || e.PropertyName == "ShowStirrup" || e.PropertyName == "ShowGroupName" || e.PropertyName == "ShowDetailName" || e.PropertyName == "ShowCrackCheck" || e.PropertyName == "ShowStirrupCheck" || e.PropertyName == "ShowSlab" || e.PropertyName == "ShowRebarArea" || e.PropertyName == "TextOffsetTop" || e.PropertyName == "TextOffsetBot" || e.PropertyName == "PlanFontSize")
			{
				hggmUMQmJLE();
			}
		};
	}

	private void Y4HmUs6kGqX(object sender, SizeChangedEventArgs e)
	{
		hggmUMQmJLE();
	}

	private void YOImUHg4SHG(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		if (UlsComboListBox.SelectedItems.Count <= 1)
		{
			return;
		}
		foreach (object selectedItem in UlsComboListBox.SelectedItems)
		{
			if (selectedItem is RobotFilterItem orlPyqmsJ9bI1qts3CY7)
			{
				orlPyqmsJ9bI1qts3CY7.IsSelected = valueOrDefault;
			}
		}
	}

	private void uLtmUUADfS6(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)RobotPlanCanvas);
		double ilTmUbZPl8R = IlTmUbZPl8R;
		IlTmUbZPl8R *= ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
		IlTmUbZPl8R = Math.Max(0.1, Math.Min(20.0, IlTmUbZPl8R));
		double num = IlTmUbZPl8R / ilTmUbZPl8R;
		QCrmUvvseYp = position.X - num * (position.X - QCrmUvvseYp);
		yymmUBC3mEB = position.Y - num * (position.Y - yymmUBC3mEB);
		hggmUMQmJLE();
	}

	private void S8MmULwBjgH(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		HUomUGF8dcF = true;
		ULLmUhk7MFj = e.GetPosition((IInputElement)RobotPlanCanvas);
		gsamUwyOrZy = QCrmUvvseYp;
		Pc4mUQ87l4y = yymmUBC3mEB;
		((UIElement)RobotPlanCanvas).CaptureMouse();
	}

	private void hE9mUCoXoTa(object sender, MouseButtonEventArgs e)
	{
		HUomUGF8dcF = false;
		((UIElement)RobotPlanCanvas).ReleaseMouseCapture();
	}

	private void RWEmUiKYnMs(object sender, MouseEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (HUomUGF8dcF)
		{
			Point position = e.GetPosition((IInputElement)RobotPlanCanvas);
			QCrmUvvseYp = gsamUwyOrZy + (position.X - ULLmUhk7MFj.X);
			yymmUBC3mEB = Pc4mUQ87l4y + (position.Y - ULLmUhk7MFj.Y);
			hggmUMQmJLE();
		}
	}

	private void RubmUeoYW8U(object sender, MouseButtonEventArgs e)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		if (e.ClickCount == 2 || (e.ClickCount == 1 && (int)Keyboard.Modifiers == 2))
		{
			IlTmUbZPl8R = 1.0;
			QCrmUvvseYp = 0.0;
			yymmUBC3mEB = 0.0;
			hggmUMQmJLE();
		}
	}

	private void WdymUltx3jC(object sender, SelectionChangedEventArgs e)
	{
		hggmUMQmJLE();
	}

	private void hggmUMQmJLE()
	{
		//IL_0dea: Unknown result type (might be due to invalid IL or missing references)
		if (RobotPlanCanvas == null)
		{
			return;
		}
		((Panel)RobotPlanCanvas).Children.Clear();
		if (jXemUDFrBxJ == null || jXemUDFrBxJ.BatchItems.Count == 0)
		{
			return;
		}
		string ir6b15npePJ = jXemUDFrBxJ.SelectedStory;
		bool juBb188JnJ5 = !string.IsNullOrEmpty(ir6b15npePJ) && ir6b15npePJ != "Tất cả" && ir6b15npePJ != "Cấu kiện đang chọn";
		List<IGrouping<string, BeamBatchItem>> list = (from b in jXemUDFrBxJ.BatchItems
			where !juBb188JnJ5 || b.StoryName == ir6b15npePJ
			group b by b.EtabsName into g
			where Math.Abs(g.First().X1) + Math.Abs(g.First().Y1) + Math.Abs(g.First().X2) + Math.Abs(g.First().Y2) > 0.001
			select g).ToList();
		List<PlanColumnItem> list2 = jXemUDFrBxJ.ColumnPlanItems.Where((PlanColumnItem planColumnItem) => !juBb188JnJ5 || planColumnItem.StoryName == ir6b15npePJ).ToList();
		List<PlanSlabItem> list3 = jXemUDFrBxJ.PlanSlabs.Where((PlanSlabItem s) => !juBb188JnJ5 || s.StoryName == ir6b15npePJ).ToList();
		if (list.Count == 0 && list2.Count == 0 && list3.Count == 0)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)RobotPlanCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)RobotPlanCanvas).ActualHeight;
		if (!(actualWidth >= 50.0) || actualHeight < 50.0)
		{
			return;
		}
		List<double> list4 = new List<double>();
		List<double> list5 = new List<double>();
		foreach (IGrouping<string, BeamBatchItem> item in list)
		{
			BeamBatchItem beamBatchItem = item.First();
			list4.Add(beamBatchItem.X1);
			list4.Add(beamBatchItem.X2);
			list5.Add(beamBatchItem.Y1);
			list5.Add(beamBatchItem.Y2);
		}
		foreach (PlanColumnItem item2 in list2)
		{
			list4.Add(item2.CenterX);
			list5.Add(item2.CenterY);
		}
		if (jXemUDFrBxJ.ShowSlab)
		{
			foreach (PlanSlabItem item3 in list3)
			{
				if (item3.XPoints != null)
				{
					list4.AddRange(item3.XPoints);
				}
				if (item3.YPoints != null)
				{
					list5.AddRange(item3.YPoints);
				}
			}
		}
		double AXFb17cQgZb = ((!list4.Any()) ? 0.0 : list4.Min());
		double num = (list4.Any() ? list4.Max() : 0.0);
		double num2 = (list5.Any() ? list5.Min() : 0.0);
		double sXBb1gU52q0 = (list5.Any() ? list5.Max() : 0.0);
		double num3 = num - AXFb17cQgZb;
		double num4 = sXBb1gU52q0 - num2;
		if (num3 < 0.001)
		{
			num3 = 1.0;
		}
		if (!(num4 >= 0.001))
		{
			num4 = 1.0;
		}
		double qWIb11PHRth = 80.0;
		double num5 = 40.0;
		double OABb1qAYEO9 = 60.0;
		double num6 = 40.0;
		double num7 = actualWidth - qWIb11PHRth - num5;
		double num8 = actualHeight - OABb1qAYEO9 - num6;
		if (!(num7 >= 50.0) || !(num8 >= 50.0))
		{
			return;
		}
		double tQ1b1Ohcs6k = Math.Min(num7 / num3, num8 / num4);
		Func<double, double> func = (double x) => QCrmUvvseYp + (qWIb11PHRth + (x - AXFb17cQgZb) * tQ1b1Ohcs6k) * IlTmUbZPl8R;
		Func<double, double> func2 = (double y) => yymmUBC3mEB + (OABb1qAYEO9 + (sXBb1gU52q0 - y) * tQ1b1Ohcs6k) * IlTmUbZPl8R;
		List<double> list6 = new List<double>();
		List<double> list7 = new List<double>();
		if (list2.Count <= 0)
		{
			list6 = list4;
			list7 = list5;
		}
		else
		{
			list6.AddRange(list2.Select((PlanColumnItem planColumnItem) => planColumnItem.CenterX));
			list7.AddRange(list2.Select((PlanColumnItem planColumnItem) => planColumnItem.CenterY));
		}
		double double_ = num3 * 0.01 + 0.01;
		List<double> list8 = ((jXemUDFrBxJ.GridXs == null || jXemUDFrBxJ.GridXs.Count <= 0) ? qnimU3VNEa0(list6, double_) : jXemUDFrBxJ.GridXs);
		List<double> list9 = ((jXemUDFrBxJ.GridYs != null && jXemUDFrBxJ.GridYs.Count > 0) ? jXemUDFrBxJ.GridYs : qnimU3VNEa0(list7, double_));
		if (jXemUDFrBxJ.ShowSlab)
		{
			SolidColorBrush fill = new SolidColorBrush(Color.FromArgb(40, 0, 150, byte.MaxValue));
			SolidColorBrush stroke = new SolidColorBrush(Color.FromArgb(100, 0, 150, byte.MaxValue));
			foreach (PlanSlabItem item4 in list3)
			{
				if (item4.XPoints != null && item4.XPoints.Count >= 3)
				{
					Polygon polygon = new Polygon
					{
						Fill = fill,
						Stroke = stroke,
						StrokeThickness = 1.0
					};
					for (int num9 = 0; num9 < item4.XPoints.Count; num9++)
					{
						polygon.Points.Add(new Point(func(item4.XPoints[num9]), func2(item4.YPoints[num9])));
					}
					((Panel)RobotPlanCanvas).Children.Add(polygon);
				}
			}
		}
		Color color = Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		Color color2 = Color.FromArgb(180, 200, 200, 200);
		double num10 = 14.0;
		int num11 = 1;
		double num12 = 70.0;
		for (int num13 = 0; num13 < list8.Count; num13++)
		{
			double arg = list8[num13];
			string string_ = ((jXemUDFrBxJ.GridXNames == null || num13 >= jXemUDFrBxJ.GridXNames.Count) ? num11.ToString() : jXemUDFrBxJ.GridXNames[num13]);
			double num14 = func(arg);
			double num15 = func2(sXBb1gU52q0) - 30.0;
			double double_2 = func2(num2) + 20.0;
			double num16 = num15 - num12;
			IENmUZiB1wD((Canvas)RobotPlanCanvas, num14, num16, num14, double_2, new SolidColorBrush(color), 0.5);
			Ellipse element = new Ellipse
			{
				Width = num10 * 2.0,
				Height = num10 * 2.0,
				Stroke = new SolidColorBrush(color2),
				StrokeThickness = 1.0
			};
			Canvas.SetLeft(element, num14 - num10);
			Canvas.SetTop(element, num16 - num10);
			((Panel)RobotPlanCanvas).Children.Add(element);
			lxVmUPIxi0Q(num14, num16, string_, 10.0, Colors.White, bool_3: true);
			num11++;
		}
		char c = 'A';
		double num17 = 70.0;
		List<double> list10 = list9.OrderByDescending((double v) => v).ToList();
		for (int num18 = 0; num18 < list10.Count; num18++)
		{
			double num19 = list10[num18];
			list9.IndexOf(num19);
			int num20 = list9.Count - 1 - num18;
			string string_2 = ((jXemUDFrBxJ.GridYNames != null && num20 >= 0 && num20 < jXemUDFrBxJ.GridYNames.Count) ? jXemUDFrBxJ.GridYNames[num20] : c.ToString());
			double num21 = func2(num19);
			double num22 = func(AXFb17cQgZb) - 30.0;
			double double_3 = func(num) + 20.0;
			double num23 = num22 - num17;
			IENmUZiB1wD((Canvas)RobotPlanCanvas, num23, num21, double_3, num21, new SolidColorBrush(color), 0.5);
			Ellipse element2 = new Ellipse
			{
				Width = num10 * 2.0,
				Height = num10 * 2.0,
				Stroke = new SolidColorBrush(color2),
				StrokeThickness = 1.0
			};
			Canvas.SetLeft(element2, num23 - num10);
			Canvas.SetTop(element2, num21 - num10);
			((Panel)RobotPlanCanvas).Children.Add(element2);
			lxVmUPIxi0Q(num23, num21, string_2, 10.0, Colors.White, bool_3: true);
			if (c < 'Z')
			{
				c = (char)(c + 1);
			}
		}
		if (list8.Count > 1)
		{
			double num24 = func2(sXBb1gU52q0) - 50.0;
			for (int num25 = 1; num25 < list8.Count; num25++)
			{
				double num26 = func(list8[num25 - 1]);
				double num27 = func(list8[num25]);
				double value = Math.Abs(list8[num25] - list8[num25 - 1]);
				if (Math.Abs(num27 - num26) >= 20.0)
				{
					IENmUZiB1wD((Canvas)RobotPlanCanvas, num26, num24, num27, num24, new SolidColorBrush(color2), 0.8);
					IENmUZiB1wD((Canvas)RobotPlanCanvas, num26, num24 - 4.0, num26, num24 + 4.0, new SolidColorBrush(color2), 0.8);
					IENmUZiB1wD((Canvas)RobotPlanCanvas, num27, num24 - 4.0, num27, num24 + 4.0, new SolidColorBrush(color2), 0.8);
					lxVmUPIxi0Q((num26 + num27) / 2.0, num24 - 12.0, $"{value:F2}m", 9.0, color2, bool_3: true);
				}
			}
		}
		if (list9.Count > 1)
		{
			double num28 = func(AXFb17cQgZb) - 50.0;
			for (int num29 = 1; num29 < list9.Count; num29++)
			{
				double num30 = func2(list9[num29 - 1]);
				double num31 = func2(list9[num29]);
				double value2 = Math.Abs(list9[num29] - list9[num29 - 1]);
				if (Math.Abs(num30 - num31) >= 20.0)
				{
					IENmUZiB1wD((Canvas)RobotPlanCanvas, num28, num31, num28, num30, new SolidColorBrush(color2), 0.8);
					IENmUZiB1wD((Canvas)RobotPlanCanvas, num28 - 4.0, num30, num28 + 4.0, num30, new SolidColorBrush(color2), 0.8);
					IENmUZiB1wD((Canvas)RobotPlanCanvas, num28 - 4.0, num31, num28 + 4.0, num31, new SolidColorBrush(color2), 0.8);
					lxVmUPIxi0Q(num28 - 8.0, (num30 + num31) / 2.0, $"{value2:F2}m", 9.0, color2, bool_3: true, 90.0);
				}
			}
		}
		SolidColorBrush fill2 = new SolidColorBrush(Color.FromArgb(120, 180, 180, 180));
		SolidColorBrush stroke2 = new SolidColorBrush(Color.FromArgb(200, 220, 220, 220));
		foreach (PlanColumnItem item5 in list2)
		{
			double num32 = func(item5.CenterX);
			double num33 = func2(item5.CenterY);
			double val = item5.Width / 1000.0 * tQ1b1Ohcs6k * IlTmUbZPl8R;
			double val2 = item5.Depth / 1000.0 * tQ1b1Ohcs6k * IlTmUbZPl8R;
			val = Math.Max(val, 6.0);
			val2 = Math.Max(val2, 6.0);
			Rectangle element3 = new Rectangle
			{
				Width = val,
				Height = val2,
				Fill = fill2,
				Stroke = stroke2,
				StrokeThickness = 1.0
			};
			Canvas.SetLeft(element3, num32 - val / 2.0);
			Canvas.SetTop(element3, num33 - val2 / 2.0);
			((Panel)RobotPlanCanvas).Children.Add(element3);
		}
		double result = 2.0;
		double.TryParse(jXemUDFrBxJ.MinBeamLength, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
		foreach (IGrouping<string, BeamBatchItem> item6 in list)
		{
			BeamBatchItem beamBatchItem2 = item6.First();
			double num34 = func(beamBatchItem2.X1);
			double num35 = func2(beamBatchItem2.Y1);
			double num36 = func(beamBatchItem2.X2);
			double num37 = func2(beamBatchItem2.Y2);
			BeamBatchItem beamBatchItem3 = item6.FirstOrDefault((BeamBatchItem r) => r.Location == "Start");
			BeamBatchItem beamBatchItem4 = item6.FirstOrDefault((BeamBatchItem r) => r.Location == "Mid");
			BeamBatchItem beamBatchItem5 = item6.FirstOrDefault((BeamBatchItem r) => r.Location == "End");
			BeamBatchItem beamBatchItem_ = beamBatchItem2;
			item6.All((BeamBatchItem r) => r.IsPassTop && r.IsPassBot && r.IsPassShear);
			Color color3 = Color.FromRgb(76, 175, 80);
			Color color_ = Color.FromRgb(0, 229, byte.MaxValue);
			Color color_2 = Color.FromRgb(byte.MaxValue, 107, 107);
			double double_4 = 2.0;
			IENmUZiB1wD((Canvas)RobotPlanCanvas, num34, num35, num36, num37, new SolidColorBrush(color3), double_4);
			double num38 = Math.Sqrt(Math.Pow(beamBatchItem2.X2 - beamBatchItem2.X1, 2.0) + Math.Pow(beamBatchItem2.Y2 - beamBatchItem2.Y1, 2.0));
			double value3 = Math.Atan2(num37 - num35, num36 - num34) * 180.0 / Math.PI;
			int num39;
			int num40;
			if (Math.Abs(value3) <= 45.0)
			{
				num39 = 0;
			}
			else
			{
				num39 = ((Math.Abs(value3) < 135.0) ? 1 : 0);
				if (num39 != 0)
				{
					num40 = -90;
					goto IL_0a0c;
				}
			}
			num40 = 0;
			goto IL_0a0c;
			IL_0a0c:
			double double_5 = num40;
			double num41;
			double num42;
			if (num39 != 0)
			{
				num41 = -1.0;
				num42 = 0.0;
			}
			else
			{
				num41 = 0.0;
				num42 = -1.0;
			}
			double result2 = 14.0;
			double result3 = 14.0;
			double.TryParse(jXemUDFrBxJ.TextOffsetTop, NumberStyles.Float, CultureInfo.InvariantCulture, out result2);
			double.TryParse(jXemUDFrBxJ.TextOffsetBot, NumberStyles.Float, CultureInfo.InvariantCulture, out result3);
			double result4 = 8.0;
			double.TryParse(jXemUDFrBxJ.PlanFontSize, NumberStyles.Float, CultureInfo.InvariantCulture, out result4);
			if (!(result4 >= 4.0))
			{
				result4 = 4.0;
			}
			if (!(result4 <= 24.0))
			{
				result4 = 24.0;
			}
			bool flag;
			double[] array = ((!(flag = num38 <= result)) ? new double[3]
			{
				1.0 / 6.0,
				0.5,
				5.0 / 6.0
			} : new double[1] { 0.5 });
			BeamBatchItem[] array2 = (flag ? new BeamBatchItem[1] { beamBatchItem4 } : new BeamBatchItem[3] { beamBatchItem3, beamBatchItem4, beamBatchItem5 });
			string[] array3 = ((!flag) ? new string[3] { "Start", "Mid", "End" } : new string[1] { "Mid" });
			for (int num43 = 0; num43 < array.Length; num43++)
			{
				double num44 = array[num43];
				double num45 = num34 + (num36 - num34) * num44;
				double num46 = num35 + (num37 - num35) * num44;
				BeamBatchItem beamBatchItem6 = array2[num43];
				string string_3 = array3[num43];
				double num47 = result2;
				double num48 = result3;
				if (beamBatchItem6 != null && beamBatchItem6.IsPassTop && beamBatchItem6.IsPassBot)
				{
					_ = beamBatchItem6.IsPassShear;
				}
				else
					_ = 0;
				List<(string, Color)> list11 = xFnmU9JPFqL(beamBatchItem_, beamBatchItem6, string_3, color_, color_2);
				if (list11.Count > 0)
				{
					double double_6 = num45 + num41 * num47;
					double double_7 = num46 + num42 * num47;
					E5AmUcrmuQK(double_6, double_7, list11, result4, double_5, bool_3: true, num41, num42);
				}
				List<(string, Color)> list12 = tQpmUxXqhCu(beamBatchItem6, string_3, color_, color_2);
				if (list12.Count > 0)
				{
					double double_8 = num45 - num41 * num48;
					double double_9 = num46 - num42 * num48;
					E5AmUcrmuQK(double_8, double_9, list12, result4, double_5, bool_3: false, 0.0 - num41, 0.0 - num42);
				}
			}
		}
	}

	private List<(string, Color)> xFnmU9JPFqL(BeamBatchItem beamBatchItem_0, BeamBatchItem beamBatchItem_1, string string_0, Color color_0, Color color_1)
	{
		List<(string, Color)> list = new List<(string, Color)>();
		if (string_0 == "Mid")
		{
			if (jXemUDFrBxJ.ShowGroupName && !string.IsNullOrEmpty(beamBatchItem_0.GroupName))
			{
				list.Add(("[" + beamBatchItem_0.GroupName + "]", color_0));
			}
			if (jXemUDFrBxJ.ShowDetailName && !string.IsNullOrEmpty(beamBatchItem_0.GroupDetailName) && beamBatchItem_0.GroupDetailName != beamBatchItem_0.GroupName)
			{
				list.Add(("[" + beamBatchItem_0.GroupDetailName + "]", color_0));
			}
		}
		if (jXemUDFrBxJ.ShowBeamName && string_0 == "Mid")
		{
			list.Add((beamBatchItem_0.EtabsName, color_0));
		}
		if (jXemUDFrBxJ.ShowSection && string_0 == "Mid")
		{
			list.Add(($"{beamBatchItem_0.b}x{beamBatchItem_0.h}", color_0));
		}
		if (jXemUDFrBxJ.ShowTopRebar && beamBatchItem_1 != null && !string.IsNullOrEmpty(beamBatchItem_1.RebarProvidedTop))
		{
			Color item = ((!beamBatchItem_1.IsPassTop) ? color_1 : mjdmUmGWn5w(beamBatchItem_1.RebarProvidedTop));
			list.Add((beamBatchItem_1.RebarProvidedTop, item));
			if (jXemUDFrBxJ.ShowRebarArea)
			{
				list.Add(($"As={beamBatchItem_1.AsRequiredTop:F2}/{beamBatchItem_1.AsProvidedTopArea:F2}", item));
			}
		}
		if (jXemUDFrBxJ.ShowStirrup && beamBatchItem_1 != null && !string.IsNullOrEmpty(beamBatchItem_1.StirrupProvided))
		{
			string text = h9pmUTZ6l1n(beamBatchItem_1.StirrupProvided);
			list.Add((text, (!beamBatchItem_1.IsPassShear) ? color_1 : yj6mUjj4EXG(text)));
		}
		if (jXemUDFrBxJ.ShowCrackCheck && beamBatchItem_1 != null)
		{
			double crackWidthTop = beamBatchItem_1.CrackWidthTop;
			double crackWidthBot = beamBatchItem_1.CrackWidthBot;
			list.Add((crackWidthTop <= 0.0001) ? ("—", Color.FromRgb(90, 105, 90)) : ($"{crackWidthTop:F3}" + ((!beamBatchItem_1.IsPassCrackTop) ? "✗" : ""), P4ImUN7AUh2(crackWidthTop, beamBatchItem_1.IsPassCrackTop)));
			list.Add((crackWidthBot <= 0.0001) ? ("—", Color.FromRgb(90, 105, 90)) : ($"{crackWidthBot:F3}" + ((!beamBatchItem_1.IsPassCrackBot) ? "✗" : ""), P4ImUN7AUh2(crackWidthBot, beamBatchItem_1.IsPassCrackBot)));
		}
		if (jXemUDFrBxJ.ShowStirrupCheck && beamBatchItem_1 != null)
		{
			list.Add(((!beamBatchItem_1.IsPassShear) ? "Đai: ✗" : "Đai: ✓", (!beamBatchItem_1.IsPassShear) ? color_1 : color_0));
		}
		return list;
	}

	private List<(string, Color)> tQpmUxXqhCu(BeamBatchItem beamBatchItem_0, string string_0, Color color_0, Color color_1)
	{
		List<(string, Color)> list = new List<(string, Color)>();
		if (jXemUDFrBxJ.ShowBotRebar && beamBatchItem_0 != null && !string.IsNullOrEmpty(beamBatchItem_0.RebarProvidedBot))
		{
			Color item = ((!beamBatchItem_0.IsPassBot) ? color_1 : mjdmUmGWn5w(beamBatchItem_0.RebarProvidedBot));
			list.Add((beamBatchItem_0.RebarProvidedBot, item));
			if (jXemUDFrBxJ.ShowRebarArea)
			{
				list.Add(($"As={beamBatchItem_0.AsRequiredBot:F2}/{beamBatchItem_0.AsProvidedBotArea:F2}", item));
			}
		}
		return list;
	}

	private static Color mjdmUmGWn5w(object object_2)
	{
		Match match = Regex.Match((string)(object_2 ?? ""), "d(\\d+)");
		if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
		{
			return Color.FromRgb(0, 229, byte.MaxValue);
		}
		if (result > 12)
		{
			if (result <= 14)
			{
				return Color.FromRgb(0, 220, 220);
			}
			if (result <= 16)
			{
				return Color.FromRgb(byte.MaxValue, byte.MaxValue, 130);
			}
			if (result <= 18)
			{
				return Color.FromRgb(byte.MaxValue, 195, 60);
			}
			if (result <= 20)
			{
				return Color.FromRgb(byte.MaxValue, 145, 30);
			}
			if (result > 22)
			{
				if (result > 25)
				{
					if (result > 28)
					{
						return Color.FromRgb(200, 20, 20);
					}
					return Color.FromRgb(240, 40, 40);
				}
				return Color.FromRgb(byte.MaxValue, 60, 20);
			}
			return Color.FromRgb(byte.MaxValue, 95, 10);
		}
		return Color.FromRgb(100, 180, byte.MaxValue);
	}

	private static Color yj6mUjj4EXG(object object_2)
	{
		Match match = Regex.Match((string)(object_2 ?? ""), "[aA](\\d+)");
		if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
		{
			return Color.FromRgb(0, 229, byte.MaxValue);
		}
		if (result > 60)
		{
			if (result <= 80)
			{
				return Color.FromRgb(byte.MaxValue, 95, 10);
			}
			if (result > 100)
			{
				if (result <= 130)
				{
					return Color.FromRgb(byte.MaxValue, 195, 60);
				}
				if (result <= 160)
				{
					return Color.FromRgb(byte.MaxValue, byte.MaxValue, 130);
				}
				if (result > 200)
				{
					return Color.FromRgb(100, 180, byte.MaxValue);
				}
				return Color.FromRgb(0, 220, 220);
			}
			return Color.FromRgb(byte.MaxValue, 145, 30);
		}
		return Color.FromRgb(240, 40, 40);
	}

	private static Color P4ImUN7AUh2(double double_4, bool bool_3)
	{
		if (!bool_3)
		{
			return Color.FromRgb(byte.MaxValue, 80, 80);
		}
		if (!(double_4 >= 0.15))
		{
			return Color.FromRgb(80, 200, 80);
		}
		if (!(double_4 < 0.25))
		{
			if (!(double_4 < 0.3))
			{
				return Color.FromRgb(byte.MaxValue, 130, 0);
			}
			return Color.FromRgb(byte.MaxValue, 200, 0);
		}
		return Color.FromRgb(160, 215, 50);
	}

	private void E5AmUcrmuQK(double double_4, double double_5, List<(string, Color)> list_0, double double_6, double double_7, bool bool_3, double double_8, double double_9)
	{
		if (list_0.Count != 0)
		{
			double num = double_6 * 1.3;
			for (int i = 0; i < list_0.Count; i++)
			{
				double num2 = (double)i * num;
				double double_10 = double_4 + double_8 * num2;
				double double_11 = double_5 + double_9 * num2;
				lxVmUPIxi0Q(double_10, double_11, list_0[i].Item1, double_6, list_0[i].Item2, bool_3: false, double_7, bool_3);
			}
		}
	}

	private string h9pmUTZ6l1n(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			Match match = Regex.Match(string_0, "[đd]?[aá]?i?\\s*d(\\d+)[aA](\\d+)\\s*\\((\\d+)\\s*(?:nh[aá]nh|legs?)\\)", RegexOptions.IgnoreCase);
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				string value2 = match.Groups[2].Value;
				string value3 = match.Groups[3].Value;
				return $"{value3}d{value}a{value2}";
			}
			return string_0;
		}
		return string_0;
	}

	private List<double> qnimU3VNEa0(List<double> list_0, double double_4)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return new List<double>();
		}
		List<double> list = list_0.OrderBy((double v) => v).ToList();
		List<double> list2 = new List<double>();
		double? num = null;
		List<double> list3 = new List<double>();
		foreach (double item in list)
		{
			if (!num.HasValue || !(Math.Abs(item - num.Value) > double_4))
			{
				list3.Add(item);
				num = item;
				continue;
			}
			list2.Add(list3.Average());
			list3 = new List<double> { item };
			num = item;
		}
		if (list3.Count > 0)
		{
			list2.Add(list3.Average());
		}
		return list2;
	}

	private void IENmUZiB1wD(Canvas canvas_0, double double_4, double double_5, double double_6, double double_7, Brush brush_0, double double_8)
	{
		canvas_0.Children.Add(new Line
		{
			X1 = double_4,
			Y1 = double_5,
			X2 = double_6,
			Y2 = double_7,
			Stroke = brush_0,
			StrokeThickness = double_8
		});
	}

	private void lxVmUPIxi0Q(double double_4, double double_5, string string_0, double double_6, Color color_0, bool bool_3, double double_7 = 0.0, bool bool_4 = false)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = double_6,
			Foreground = new SolidColorBrush(color_0)
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double width = desiredSize.Width;
		desiredSize = textBlock.DesiredSize;
		double height = desiredSize.Height;
		double num3;
		double num4;
		if (Math.Abs(double_7) > 0.1)
		{
			double num = height;
			double num2 = width;
			if (bool_3)
			{
				num3 = double_4 - num / 2.0;
				num4 = double_5 - num2 / 2.0;
			}
			else if (bool_4)
			{
				num3 = double_4 - num;
				num4 = double_5 - num2 / 2.0;
			}
			else
			{
				num3 = double_4;
				num4 = double_5 - num2 / 2.0;
			}
			textBlock.RenderTransform = new RotateTransform(double_7, width / 2.0, height / 2.0);
			num3 += (num - width) / 2.0;
			num4 += (num2 - height) / 2.0;
		}
		else if (bool_3)
		{
			num3 = double_4 - width / 2.0;
			num4 = double_5 - height / 2.0;
		}
		else if (bool_4)
		{
			num3 = double_4 - width / 2.0;
			num4 = double_5 - height;
		}
		else
		{
			num3 = double_4 - width / 2.0;
			num4 = double_5;
		}
		Canvas.SetLeft(textBlock, num3);
		Canvas.SetTop(textBlock, num4);
		JYamURRQDaY(textBlock);
	}

	private void JYamURRQDaY(UIElement uielement_0)
	{
		((Panel)RobotPlanCanvas).Children.Add(uielement_0);
	}


	[CompilerGenerated]
	private void VnqmUJ6JAMY(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ShowBeamName" || e.PropertyName == "ShowSection" || e.PropertyName == "ShowTopRebar" || e.PropertyName == "ShowBotRebar" || e.PropertyName == "ShowStirrup" || e.PropertyName == "ShowGroupName" || e.PropertyName == "ShowDetailName" || e.PropertyName == "ShowCrackCheck" || e.PropertyName == "ShowStirrupCheck" || e.PropertyName == "ShowSlab" || e.PropertyName == "ShowRebarArea" || e.PropertyName == "TextOffsetTop" || e.PropertyName == "TextOffsetBot" || e.PropertyName == "PlanFontSize")
		{
			hggmUMQmJLE();
		}
	}

	internal static bool wV0Sy96RLENXLLBAC4Zf()
	{
		return HgFGAO6RUOm1N0wVRXFg == null;
	}
}
