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
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public partial class TinhMongDonRobotWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public TinhMongDonRobotWindow BMLDGuCq1Ml;

		public double LhKDG1LFdkr;

		public double zpADG7Kry1s;

		internal static _003C_003Ec__DisplayClass15_0 v58e5lf8WmQDSdtokcSF;

		internal double sFqDGSk9HZN(double x)
		{
			return BMLDGuCq1Ml.xgr92zxNnM5 + (LhKDG1LFdkr + (x - BMLDGuCq1Ml.AR39fs0FrJN) * zpADG7Kry1s) * BMLDGuCq1Ml.RTa92tWXVyu;
		}

		internal double z5CDGWtCCFb(double y)
		{
			return BMLDGuCq1Ml.Ilg9fVUDCFx + (LhKDG1LFdkr + (BMLDGuCq1Ml.Guh9fL4rCpU - y) * zpADG7Kry1s) * BMLDGuCq1Ml.RTa92tWXVyu;
		}

		internal double qVbDG8ofCfj(double x)
		{
			return BMLDGuCq1Ml.FFq9fCsm2Yh(x);
		}

		internal double PLVDG5iPoUH(double y)
		{
			return BMLDGuCq1Ml.roB9fiqyfbD(y);
		}

		internal static bool O2pY5wf88fBFxOEtF4sm()
		{
			return v58e5lf8WmQDSdtokcSF == null;
		}
	}

	private TinhMongDonRobotViewModel KUI92Yu5naL;

	private Point o7292dScDjt;

	private bool mJe92pUebYn;

	private double RTa92tWXVyu = 1.0;

	private double xgr92zxNnM5;

	private double Ilg9fVUDCFx;

	private bool bxi9fn1uTGt;

	private double AR39fs0FrJN;

	private double QJg9fHNBSQ8;

	private double wLE9fUkKhIY;

	private double Guh9fL4rCpU;

	private Func<double, double> FFq9fCsm2Yh;

	private Func<double, double> roB9fiqyfbD;

	private bool C0T9fePkEHf;

	private static object TxWuGoQzCtR7ibKaHpyX;

	public TinhMongDonRobotWindow(TinhMongDonRobotViewModel tinhMongDonRobotViewModel_1)
	{
		InitializeComponent();
		KUI92Yu5naL = tinhMongDonRobotViewModel_1;
		DataContext = KUI92Yu5naL;
		TinhMongDonRobotViewModel kUI92Yu5naL = KUI92Yu5naL;
		kUI92Yu5naL.OnDataLoaded = (Action)Delegate.Combine(kUI92Yu5naL.OnDataLoaded, new Action(tNC9217HO9P));
		TinhMongDonRobotViewModel kUI92Yu5naL2 = KUI92Yu5naL;
		kUI92Yu5naL2.OnDataLoaded = (Action)Delegate.Combine(kUI92Yu5naL2.OnDataLoaded, new Action(qoR92oELJpq));
		TinhMongDonRobotViewModel kUI92Yu5naL3 = KUI92Yu5naL;
		kUI92Yu5naL3.OnCalculationDone = (Action<string>)Delegate.Combine(kUI92Yu5naL3.OnCalculationDone, (Action<string>)((string string_0) =>
		{
			((Selector)MainTabControl).SelectedIndex = 1;
			qoR92oELJpq();
		}));
		TinhMongDonRobotViewModel kUI92Yu5naL4 = KUI92Yu5naL;
		kUI92Yu5naL4.OnCanvasSettingsChanged = (Action)Delegate.Combine(kUI92Yu5naL4.OnCanvasSettingsChanged, new Action(tNC9217HO9P));
		((FrameworkElement)FoundationCanvas).SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			tNC9217HO9P();
		};
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			tNC9217HO9P();
			qoR92oELJpq();
		};
	}

	private void k5r92un1x2J(object sender, RoutedEventArgs e)
	{
		if (KUI92Yu5naL != null)
		{
			KUI92Yu5naL.RWj90w23B8q();
		}
	}

	private void tNC9217HO9P()
	{
		_003C_003Ec__DisplayClass15_0 CS_0024_003C_003E8__locals27 = new _003C_003Ec__DisplayClass15_0();
		CS_0024_003C_003E8__locals27.BMLDGuCq1Ml = this;
		((Panel)FoundationCanvas).Children.Clear();
		double actualWidth = ((FrameworkElement)FoundationCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)FoundationCanvas).ActualHeight;
		if (!(actualWidth > 0.0) || actualHeight <= 0.0 || KUI92Yu5naL == null)
		{
			return;
		}
		List<double> gridXs = KUI92Yu5naL.GridXs;
		List<double> gridYs = KUI92Yu5naL.GridYs;
		double num = -5.0;
		double num2 = 5.0;
		double num3 = -5.0;
		double num4 = 5.0;
		if (gridXs.Count > 0 && gridYs.Count > 0)
		{
			num = gridXs.Min() - 2.0;
			num2 = gridXs.Max() + 2.0;
			num3 = gridYs.Min() - 2.0;
			num4 = gridYs.Max() + 2.0;
		}
		bool flag = KUI92Yu5naL.SelectedJointName != "Chưa chọn Point" && !string.IsNullOrEmpty(KUI92Yu5naL.SelectedJointName);
		if (!KUI92Yu5naL.ShowAllFootingsOnPlan || KUI92Yu5naL.BatchResults == null || KUI92Yu5naL.BatchResults.Count <= 0)
		{
			if (flag)
			{
				double selectedJointX = KUI92Yu5naL.SelectedJointX;
				double selectedJointY = KUI92Yu5naL.SelectedJointY;
				double num5 = KUI92Yu5naL.Config.Lx_mm / 1000.0 / 2.0;
				double num6 = KUI92Yu5naL.Config.Ly_mm / 1000.0 / 2.0;
				num = Math.Min(num, selectedJointX - num5 - 2.0);
				num2 = Math.Max(num2, selectedJointX + num5 + 2.0);
				num3 = Math.Min(num3, selectedJointY - num6 - 2.0);
				num4 = Math.Max(num4, selectedJointY + num6 + 2.0);
			}
		}
		else
		{
			foreach (RobotPadBatchFootingRow item5 in (from r in KUI92Yu5naL.BatchResults
				group r by r.Point into g
				select g.First()).ToList())
			{
				if (KUI92Yu5naL.NodeCoordinates != null && KUI92Yu5naL.NodeCoordinates.TryGetValue(item5.Point, out var value))
				{
					double item = value.Item1;
					double item2 = value.Item2;
					double num7 = item5.Bx_m / 2.0;
					double num8 = item5.By_m / 2.0;
					num = Math.Min(num, item - num7 - 2.0);
					num2 = Math.Max(num2, item + num7 + 2.0);
					num3 = Math.Min(num3, item2 - num8 - 2.0);
					num4 = Math.Max(num4, item2 + num8 + 2.0);
				}
			}
		}
		if (!bxi9fn1uTGt || num != AR39fs0FrJN || num2 != wLE9fUkKhIY || num3 != QJg9fHNBSQ8 || num4 != Guh9fL4rCpU)
		{
			AR39fs0FrJN = num;
			wLE9fUkKhIY = num2;
			QJg9fHNBSQ8 = num3;
			Guh9fL4rCpU = num4;
			xgr92zxNnM5 = 0.0;
			Ilg9fVUDCFx = 0.0;
			RTa92tWXVyu = 1.0;
			bxi9fn1uTGt = true;
		}
		double num9 = wLE9fUkKhIY - AR39fs0FrJN;
		double num10 = Guh9fL4rCpU - QJg9fHNBSQ8;
		if (!(num9 > 0.0))
		{
			num9 = 10.0;
		}
		if (!(num10 > 0.0))
		{
			num10 = 10.0;
		}
		CS_0024_003C_003E8__locals27.LhKDG1LFdkr = 50.0;
		double num11 = actualWidth - CS_0024_003C_003E8__locals27.LhKDG1LFdkr * 2.0;
		double num12 = actualHeight - CS_0024_003C_003E8__locals27.LhKDG1LFdkr * 2.0;
		if (!(num11 > 0.0) || num12 <= 0.0)
		{
			return;
		}
		CS_0024_003C_003E8__locals27.zpADG7Kry1s = Math.Min(num11 / num9, num12 / num10);
		FFq9fCsm2Yh = (double x) => CS_0024_003C_003E8__locals27.BMLDGuCq1Ml.xgr92zxNnM5 + (CS_0024_003C_003E8__locals27.LhKDG1LFdkr + (x - CS_0024_003C_003E8__locals27.BMLDGuCq1Ml.AR39fs0FrJN) * CS_0024_003C_003E8__locals27.zpADG7Kry1s) * CS_0024_003C_003E8__locals27.BMLDGuCq1Ml.RTa92tWXVyu;
		roB9fiqyfbD = (double y) => CS_0024_003C_003E8__locals27.BMLDGuCq1Ml.Ilg9fVUDCFx + (CS_0024_003C_003E8__locals27.LhKDG1LFdkr + (CS_0024_003C_003E8__locals27.BMLDGuCq1Ml.Guh9fL4rCpU - y) * CS_0024_003C_003E8__locals27.zpADG7Kry1s) * CS_0024_003C_003E8__locals27.BMLDGuCq1Ml.RTa92tWXVyu;
		Color color = Color.FromArgb(60, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		for (int num13 = 0; num13 < gridXs.Count; num13++)
		{
			double num14 = CS_0024_003C_003E8__locals27.qVbDG8ofCfj(gridXs[num13]);
			string text = ((KUI92Yu5naL.GridXNames == null || num13 >= KUI92Yu5naL.GridXNames.Count) ? "" : KUI92Yu5naL.GridXNames[num13]);
			Line element = new Line
			{
				X1 = num14,
				Y1 = CS_0024_003C_003E8__locals27.LhKDG1LFdkr / 2.0,
				X2 = num14,
				Y2 = actualHeight - CS_0024_003C_003E8__locals27.LhKDG1LFdkr / 2.0,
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
			Canvas.SetLeft(element2, num14 - 5.0);
			Canvas.SetTop(element2, actualHeight - CS_0024_003C_003E8__locals27.LhKDG1LFdkr / 2.0 + 5.0);
			((Panel)FoundationCanvas).Children.Add(element2);
		}
		for (int num15 = 0; num15 < gridYs.Count; num15++)
		{
			double num16 = CS_0024_003C_003E8__locals27.PLVDG5iPoUH(gridYs[num15]);
			string text2 = ((KUI92Yu5naL.GridYNames != null && num15 < KUI92Yu5naL.GridYNames.Count) ? KUI92Yu5naL.GridYNames[num15] : "");
			Line element3 = new Line
			{
				X1 = CS_0024_003C_003E8__locals27.LhKDG1LFdkr / 2.0,
				Y1 = num16,
				X2 = actualWidth - CS_0024_003C_003E8__locals27.LhKDG1LFdkr / 2.0,
				Y2 = num16,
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
			Canvas.SetLeft(element4, CS_0024_003C_003E8__locals27.LhKDG1LFdkr / 2.0 - 20.0);
			Canvas.SetTop(element4, num16 - 8.0);
			((Panel)FoundationCanvas).Children.Add(element4);
		}
		if (!KUI92Yu5naL.ShowAllFootingsOnPlan || KUI92Yu5naL.BatchResults == null || KUI92Yu5naL.BatchResults.Count <= 0)
		{
			if (flag)
			{
				double selectedJointX2 = KUI92Yu5naL.SelectedJointX;
				double selectedJointY2 = KUI92Yu5naL.SelectedJointY;
				double double_ = KUI92Yu5naL.Config.Lx_mm / 1000.0;
				double double_2 = KUI92Yu5naL.Config.Ly_mm / 1000.0;
				double double_3 = KUI92Yu5naL.Config.bc_mm / 1000.0;
				xiQ927aFxt7((Canvas)FoundationCanvas, selectedJointX2, selectedJointY2, double_, double_2, double_3, "Selected", bool_4: true, (double x) => CS_0024_003C_003E8__locals27.BMLDGuCq1Ml.FFq9fCsm2Yh(x), (double y) => CS_0024_003C_003E8__locals27.BMLDGuCq1Ml.roB9fiqyfbD(y), KUI92Yu5naL.ShowFootingNameOnPlan, KUI92Yu5naL.ShowFootingDimOnPlan, bool_7: false, bool_8: false, bool_9: false, null);
			}
			return;
		}
		foreach (RobotPadBatchFootingRow item6 in (from r in KUI92Yu5naL.BatchResults
			group r by r.Point).Select((IGrouping<string, RobotPadBatchFootingRow> g) =>
		{
			RobotPadBatchFootingRow robotPadBatchFootingRow2 = g.First();
			return new RobotPadBatchFootingRow
			{
				Point = g.Key,
				TenMong = robotPadBatchFootingRow2.TenMong,
				Bx_m = robotPadBatchFootingRow2.Bx_m,
				By_m = robotPadBatchFootingRow2.By_m,
				Cx_m = robotPadBatchFootingRow2.Cx_m,
				Cy_m = robotPadBatchFootingRow2.Cy_m,
				IsPass = g.All((RobotPadBatchFootingRow x) => x.IsPass),
				FullResult = new RobotPadFootingResult
				{
					pmin = g.Min((RobotPadBatchFootingRow x) => x.FullResult?.pmin ?? double.MaxValue),
					pmax = g.Max((RobotPadBatchFootingRow x) => x.FullResult?.pmax ?? double.MinValue),
					Chosen_x = g.FirstOrDefault((RobotPadBatchFootingRow x) => x.FullResult?.Chosen_x != null)?.FullResult?.Chosen_x,
					Chosen_y = g.FirstOrDefault((RobotPadBatchFootingRow x) => x.FullResult?.Chosen_y != null)?.FullResult?.Chosen_y
				}
			};
		}).ToList())
		{
			if (KUI92Yu5naL.NodeCoordinates != null && KUI92Yu5naL.NodeCoordinates.TryGetValue(item6.Point, out var value2))
			{
				double item3 = value2.Item1;
				double item4 = value2.Item2;
				double bx_m = item6.Bx_m;
				double by_m = item6.By_m;
				double cx_m = item6.Cx_m;
				xiQ927aFxt7((Canvas)FoundationCanvas, item3, item4, bx_m, by_m, cx_m, item6.TenMong, item6.IsPass, (double x) => CS_0024_003C_003E8__locals27.BMLDGuCq1Ml.FFq9fCsm2Yh(x), (double y) => CS_0024_003C_003E8__locals27.BMLDGuCq1Ml.roB9fiqyfbD(y), KUI92Yu5naL.ShowFootingNameOnPlan, KUI92Yu5naL.ShowFootingDimOnPlan, KUI92Yu5naL.ShowFootingStatusOnPlan, KUI92Yu5naL.ShowFootingPressureOnPlan, KUI92Yu5naL.ShowFootingRebarOnPlan, item6.FullResult);
			}
		}
	}

	private void xiQ927aFxt7(Canvas canvas_0, double double_7, double double_8, double double_9, double double_10, double double_11, string string_0, bool bool_4, Func<double, double> func_2, Func<double, double> func_3, bool bool_5, bool bool_6, bool bool_7, bool bool_8, bool bool_9, RobotPadFootingResult robotPadFootingResult_0)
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
		double num = func_2(double_7 - double_9 / 2.0);
		double num2 = func_2(double_7 + double_9 / 2.0);
		double num3 = func_3(double_8 + double_10 / 2.0);
		double num4 = func_3(double_8 - double_10 / 2.0);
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
		double num5 = func_2(double_7 - double_11 / 2.0);
		double num6 = func_2(double_7 + double_11 / 2.0);
		double num7 = func_3(double_8 + double_11 / 2.0);
		double num8 = func_3(double_8 - double_11 / 2.0);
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
		Canvas.SetLeft(element3, func_2(double_7) - 4.0);
		Canvas.SetTop(element3, func_3(double_8) - 4.0);
		canvas_0.Children.Add(element3);
		double num9 = func_3(double_8 - double_10 / 2.0) + 5.0;
		double num10 = func_2(double_7);
		Size desiredSize;
		if (bool_5)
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
		if (bool_6)
		{
			TextBlock textBlock2 = new TextBlock
			{
				Text = $"{double_9:0.##} x {double_10:0.##}",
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
		if (bool_7)
		{
			TextBlock textBlock3 = new TextBlock
			{
				Text = ((!bool_4) ? "KHÔNG ĐẠT" : "ĐẠT"),
				Foreground = ((!bool_4) ? Brushes.Red : Brushes.LimeGreen),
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
		if (bool_8 && robotPadFootingResult_0 != null)
		{
			TextBlock textBlock4 = new TextBlock
			{
				Text = $"Pmin: {robotPadFootingResult_0.pmin:F1}",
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
		if (!bool_9 || robotPadFootingResult_0 == null)
		{
			return;
		}
		TextBlock textBlock5 = new TextBlock();
		RobotPadSteelBar chosen_x = robotPadFootingResult_0.Chosen_x;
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
		RobotPadSteelBar chosen_y = robotPadFootingResult_0.Chosen_y;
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

	private void e6d92OpC2Vy(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: LoadComboSelectionItem dataContext, IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		if (((MultiSelector)LoadComboGrid).SelectedItems.Contains(dataContext))
		{
			{
				foreach (object selectedItem in ((MultiSelector)LoadComboGrid).SelectedItems)
				{
					if (selectedItem is LoadComboSelectionItem loadComboSelectionItem2 && loadComboSelectionItem2 != dataContext)
					{
						loadComboSelectionItem2.IsULS = valueOrDefault;
					}
				}
				return;
			}
		}
		((MultiSelector)LoadComboGrid).UnselectAll();
	}

	private void gd892qR4Ji4(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: LoadComboSelectionItem dataContext, IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		if (!((MultiSelector)LoadComboGrid).SelectedItems.Contains(dataContext))
		{
			((MultiSelector)LoadComboGrid).UnselectAll();
			return;
		}
		foreach (object selectedItem in ((MultiSelector)LoadComboGrid).SelectedItems)
		{
			if (selectedItem is LoadComboSelectionItem loadComboSelectionItem2 && loadComboSelectionItem2 != dataContext)
			{
				loadComboSelectionItem2.IsSLS = valueOrDefault;
			}
		}
	}

	private void rwo92gGyV6B(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)FoundationCanvas);
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		if (RTa92tWXVyu * num >= 0.1 && !(RTa92tWXVyu * num > 50.0))
		{
			double num2 = (position.X - xgr92zxNnM5) / RTa92tWXVyu;
			double num3 = (position.Y - Ilg9fVUDCFx) / RTa92tWXVyu;
			RTa92tWXVyu *= num;
			xgr92zxNnM5 = position.X - num2 * RTa92tWXVyu;
			Ilg9fVUDCFx = position.Y - num3 * RTa92tWXVyu;
			tNC9217HO9P();
		}
	}

	private void wMO92aiaXuh(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		mJe92pUebYn = true;
		o7292dScDjt = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
	}

	private void KiA92K31mU1(object sender, MouseButtonEventArgs e)
	{
		mJe92pUebYn = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void a2b92E0KPyR(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (mJe92pUebYn)
		{
			Point position = e.GetPosition((UIElement)sender);
			Vector val = position - o7292dScDjt;
			xgr92zxNnM5 += val.X;
			Ilg9fVUDCFx += val.Y;
			o7292dScDjt = position;
			tNC9217HO9P();
		}
	}

	private void qCR924vYytQ(object sender, SizeChangedEventArgs e)
	{
		qoR92oELJpq();
	}

	private void qoR92oELJpq()
	{
		Canvas notesRobotCanvas = (Canvas)NotesRobotCanvas;
		if (notesRobotCanvas == null)
		{
			return;
		}
		notesRobotCanvas.Children.Clear();
		if (KUI92Yu5naL == null || KUI92Yu5naL.Config == null)
		{
			return;
		}
		double actualWidth = notesRobotCanvas.ActualWidth;
		double actualHeight = notesRobotCanvas.ActualHeight;
		if (actualWidth >= 50.0 && !(actualHeight < 50.0))
		{
			double lx_mm = KUI92Yu5naL.Config.Lx_mm;
			double ly_mm = KUI92Yu5naL.Config.Ly_mm;
			double bc_mm = KUI92Yu5naL.Config.bc_mm;
			double hc_mm = KUI92Yu5naL.Config.hc_mm;
			if (!(lx_mm < 10.0) && ly_mm >= 10.0)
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
				notesRobotCanvas.Children.Add(new Line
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
				notesRobotCanvas.Children.Add(element);
				notesRobotCanvas.Children.Add(new Line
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
				notesRobotCanvas.Children.Add(element2);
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
				notesRobotCanvas.Children.Add(element3);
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
				notesRobotCanvas.Children.Add(element4);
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
				notesRobotCanvas.Children.Add(element5);
				TextBlock element6 = new TextBlock
				{
					Text = "B",
					FontSize = 11.0,
					Foreground = white,
					FontWeight = FontWeights.Bold
				};
				Canvas.SetLeft(element6, num13 + 5.0);
				Canvas.SetTop(element6, num10 - num14);
				notesRobotCanvas.Children.Add(element6);
				TextBlock element7 = new TextBlock
				{
					Text = "C",
					FontSize = 11.0,
					Foreground = white,
					FontWeight = FontWeights.Bold
				};
				Canvas.SetLeft(element7, num13 + 5.0);
				Canvas.SetTop(element7, num11 + 5.0);
				notesRobotCanvas.Children.Add(element7);
				TextBlock element8 = new TextBlock
				{
					Text = "D",
					FontSize = 11.0,
					Foreground = white,
					FontWeight = FontWeights.Bold
				};
				Canvas.SetLeft(element8, num12 - num14);
				Canvas.SetTop(element8, num11 + 5.0);
				notesRobotCanvas.Children.Add(element8);
			}
		}
	}


	[CompilerGenerated]
	private void LHs92kE9Elk(string string_0)
	{
		((Selector)MainTabControl).SelectedIndex = 1;
		qoR92oELJpq();
	}

	[CompilerGenerated]
	private void MVw92AleTTx(object sender, SizeChangedEventArgs e)
	{
		tNC9217HO9P();
	}

	[CompilerGenerated]
	private void Syy92FZ1KM3(object sender, RoutedEventArgs e)
	{
		tNC9217HO9P();
		qoR92oELJpq();
	}

	internal static bool HwYxBsQziTQ7yYUPTlnk()
	{
		return TxWuGoQzCtR7ibKaHpyX == null;
	}
}
