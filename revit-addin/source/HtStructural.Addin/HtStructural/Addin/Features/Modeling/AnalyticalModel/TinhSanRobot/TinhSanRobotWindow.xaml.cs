using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSanRobot;

public partial class TinhSanRobotWindow : BaseWindow, IComponentConnector
{
	private TinhSanRobotViewModel Myj9GYZjbP9;

	private double uos9Gdw7TZ3 = 1.0;

	private double mAk9GpCq0F1;

	private double tre9GtwUAUd;

	private bool VsG9GzcngKf;

	private Point ugl9hVEuuqY;

	private double fD89hnsmtH3;

	private double NdN9hsMXYeq;


	private bool EWH9hHNc1w7;

	internal static object MaRRDfQdtNsWue7uiP5F;

	public TinhSanRobotWindow(TinhSanRobotViewModel tinhSanRobotViewModel_1)
	{
		InitializeComponent();
		Myj9GYZjbP9 = tinhSanRobotViewModel_1;
		DataContext = Myj9GYZjbP9;
		Myj9GYZjbP9.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "ShowMoment" || e.PropertyName == "ShowTopRebarX" || e.PropertyName == "ShowTopRebarY" || e.PropertyName == "ShowBotRebarX" || e.PropertyName == "ShowBotRebarY" || e.PropertyName == "ShowColumns" || e.PropertyName == "ShowBeams" || e.PropertyName == "ShowSlabs" || e.PropertyName == "ShowGrid" || e.PropertyName == "ShowNodeDots" || e.PropertyName == "ShowAsReq" || e.PropertyName == "SelectedPlanStory" || e.PropertyName == "PlanFontSize" || e.PropertyName == "ShowRebarDiameter" || e.PropertyName == "ShowRebarSpacing" || e.PropertyName == "GridXs" || e.PropertyName == "GridYs")
			{
				WJG9GE3kTP1();
			}
		};
	}

	private void PbX9G7lwDqa(object sender, SizeChangedEventArgs e)
	{
		WJG9GE3kTP1();
	}

	private void xaT9GOp2cgC(object sender, MouseWheelEventArgs e)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		double num = uos9Gdw7TZ3;
		uos9Gdw7TZ3 *= ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
		uos9Gdw7TZ3 = Math.Max(0.1, Math.Min(20.0, uos9Gdw7TZ3));
		Point position = e.GetPosition((IInputElement)((FrameworkElement)RobotPlanCanvas).Parent);
		double num2 = uos9Gdw7TZ3 / num;
		mAk9GpCq0F1 = position.X - num2 * (position.X - mAk9GpCq0F1);
		tre9GtwUAUd = position.Y - num2 * (position.Y - tre9GtwUAUd);
		WJG9GE3kTP1();
	}

	private void qS19GqGyZbX(object sender, MouseButtonEventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		VsG9GzcngKf = true;
		ugl9hVEuuqY = e.GetPosition((IInputElement)((FrameworkElement)RobotPlanCanvas).Parent);
		fD89hnsmtH3 = mAk9GpCq0F1;
		NdN9hsMXYeq = tre9GtwUAUd;
		((UIElement)RobotPlanCanvas).CaptureMouse();
	}

	private void Ue99GgjESDM(object sender, MouseButtonEventArgs e)
	{
		VsG9GzcngKf = false;
		((UIElement)RobotPlanCanvas).ReleaseMouseCapture();
	}

	private void HmO9Ga9X767(object sender, MouseEventArgs e)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (VsG9GzcngKf)
		{
			Point position = e.GetPosition((IInputElement)((FrameworkElement)RobotPlanCanvas).Parent);
			mAk9GpCq0F1 = fD89hnsmtH3 + (position.X - ugl9hVEuuqY.X);
			tre9GtwUAUd = NdN9hsMXYeq + (position.Y - ugl9hVEuuqY.Y);
			if (((Panel)RobotPlanCanvas).Children.Count > 0 && ((Panel)RobotPlanCanvas).Children[0] is Canvas canvas)
			{
				canvas.RenderTransform = new TranslateTransform(mAk9GpCq0F1, tre9GtwUAUd);
			}
		}
	}

	private void HL89GKo3pSV(object sender, MouseButtonEventArgs e)
	{
		if (e.ClickCount == 2)
		{
			uos9Gdw7TZ3 = 1.0;
			mAk9GpCq0F1 = 0.0;
			tre9GtwUAUd = 0.0;
			if (((Panel)RobotPlanCanvas).Children.Count > 0 && ((Panel)RobotPlanCanvas).Children[0] is Canvas canvas)
			{
				canvas.RenderTransform = new TranslateTransform(mAk9GpCq0F1, tre9GtwUAUd);
			}
			WJG9GE3kTP1();
		}
	}

	private void WJG9GE3kTP1()
	{
		//IL_0bc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b42: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a12: Unknown result type (might be due to invalid IL or missing references)
		if (RobotPlanCanvas == null)
		{
			return;
		}
		((Panel)RobotPlanCanvas).Children.Clear();
		if (Myj9GYZjbP9 == null)
		{
			return;
		}
		IEnumerable<RobotSlabNodeResult> source = Myj9GYZjbP9.NodeResults.AsEnumerable();
		if (Myj9GYZjbP9.SelectedPlanStory != "Tất cả")
		{
			source = source.Where((RobotSlabNodeResult n) => n.StoryName == Myj9GYZjbP9.SelectedPlanStory);
		}
		List<RobotSlabNodeResult> list = source.ToList();
		if (list.Count == 0 && Myj9GYZjbP9.GridXs.Count == 0)
		{
			return;
		}
		Canvas canvas = new Canvas
		{
			RenderTransform = new TranslateTransform(mAk9GpCq0F1, tre9GtwUAUd)
		};
		((Panel)RobotPlanCanvas).Children.Add(canvas);
		double actualWidth = ((FrameworkElement)RobotPlanCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)RobotPlanCanvas).ActualHeight;
		if (!(actualWidth >= 50.0) || !(actualHeight >= 50.0))
		{
			return;
		}
		List<double> list2 = new List<double>();
		List<double> list3 = new List<double>();
		if (Myj9GYZjbP9.GridXs != null)
		{
			list2.AddRange(Myj9GYZjbP9.GridXs);
		}
		if (Myj9GYZjbP9.GridYs != null)
		{
			list3.AddRange(Myj9GYZjbP9.GridYs);
		}
		string nGgDcvbysxx = Myj9GYZjbP9.SelectedPlanStory;
		bool iTyDcb8AKQs = string.IsNullOrEmpty(nGgDcvbysxx) || nGgDcvbysxx == "Tất cả";
		if (Myj9GYZjbP9.BeamGeometries != null)
		{
			IEnumerable<RobotBeamGeometry> source2 = Myj9GYZjbP9.BeamGeometries.Where((RobotBeamGeometry b) => iTyDcb8AKQs || b.Story == nGgDcvbysxx);
			list2.AddRange(source2.Select((RobotBeamGeometry b) => b.StartX));
			list2.AddRange(source2.Select((RobotBeamGeometry b) => b.EndX));
			list3.AddRange(source2.Select((RobotBeamGeometry b) => b.StartY));
			list3.AddRange(source2.Select((RobotBeamGeometry b) => b.EndY));
		}
		if (Myj9GYZjbP9.ColumnGeometries != null)
		{
			IEnumerable<RobotColumnGeometry> source3 = Myj9GYZjbP9.ColumnGeometries.Where((RobotColumnGeometry anEnml9ByqVGNSBowR30) => iTyDcb8AKQs || anEnml9ByqVGNSBowR30.Story == nGgDcvbysxx);
			list2.AddRange(source3.Select((RobotColumnGeometry anEnml9ByqVGNSBowR30) => anEnml9ByqVGNSBowR30.CenterX));
			list3.AddRange(source3.Select((RobotColumnGeometry anEnml9ByqVGNSBowR30) => anEnml9ByqVGNSBowR30.CenterY));
		}
		if (Myj9GYZjbP9.Results != null)
		{
			foreach (RobotSlabPanelResult item in Myj9GYZjbP9.Results.Where((RobotSlabPanelResult p) => iTyDcb8AKQs || p.StoryName == nGgDcvbysxx))
			{
				list2.AddRange(item.BoundaryPoints.Select((Point bp) => bp.X));
				list3.AddRange(item.BoundaryPoints.Select((Point bp) => bp.Y));
			}
		}
		if (list.Count > 0)
		{
			list2.AddRange(list.Select((RobotSlabNodeResult n) => n.X));
			list3.AddRange(list.Select((RobotSlabNodeResult n) => n.Y));
		}
		if (list2.Count == 0)
		{
			return;
		}
		double b75DcGs4ukJ = list2.Min();
		double num = list2.Max();
		double num2 = list3.Min();
		double z6ZDcQ7LPKR = list3.Max();
		double num3 = num - b75DcGs4ukJ;
		double num4 = z6ZDcQ7LPKR - num2;
		if (!(num3 >= 0.001))
		{
			num3 = 1.0;
		}
		if (!(num4 >= 0.001))
		{
			num4 = 1.0;
		}
		double dNFDcBKATsk = 80.0;
		double num5 = 40.0;
		double UZwDcwIO6Dx = 60.0;
		double num6 = 40.0;
		double num7 = actualWidth - dNFDcBKATsk - num5;
		double num8 = actualHeight - UZwDcwIO6Dx - num6;
		double uZhDchEAAGF = Math.Min(num7 / num3, num8 / num4);
		Func<double, double> func = (double x) => (dNFDcBKATsk + (x - b75DcGs4ukJ) * uZhDchEAAGF) * uos9Gdw7TZ3;
		Func<double, double> func2 = (double y) => (UZwDcwIO6Dx + (z6ZDcQ7LPKR - y) * uZhDchEAAGF) * uos9Gdw7TZ3;
		Color color = Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		Color color2 = Color.FromArgb(180, 200, 200, 200);
		Pen pen = new Pen(new SolidColorBrush(color), 0.5);
		((Freezable)pen).Freeze();
		Pen pen2 = new Pen(new SolidColorBrush(color2), 1.0);
		((Freezable)pen2).Freeze();
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromArgb(40, 0, 151, 167));
		((Freezable)solidColorBrush).Freeze();
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(120, 0, 151, 167)), 1.0);
		((Freezable)pen3).Freeze();
		Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(byte.MaxValue, 183, 77)), 3.0);
		((Freezable)pen4).Freeze();
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromArgb(180, 120, 120, 120));
		((Freezable)solidColorBrush2).Freeze();
		Pen pen5 = new Pen(new SolidColorBrush(Color.FromArgb(220, 200, 200, 200)), 1.2);
		((Freezable)pen5).Freeze();
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(Colors.White);
		((Freezable)solidColorBrush3).Freeze();
		SolidColorBrush solidColorBrush4 = new SolidColorBrush(Colors.Orange);
		((Freezable)solidColorBrush4).Freeze();
		SolidColorBrush solidColorBrush5 = new SolidColorBrush(Colors.Red);
		((Freezable)solidColorBrush5).Freeze();
		SolidColorBrush solidColorBrush6 = new SolidColorBrush(Color.FromArgb(120, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		((Freezable)solidColorBrush6).Freeze();
		double num9 = 14.0;
		SolidColorBrush solidColorBrush7 = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00E5FF"));
		((Freezable)solidColorBrush7).Freeze();
		SolidColorBrush solidColorBrush8 = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF9800"));
		((Freezable)solidColorBrush8).Freeze();
		SolidColorBrush solidColorBrush9 = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8BC34A"));
		((Freezable)solidColorBrush9).Freeze();
		SolidColorBrush solidColorBrush10 = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF69B4"));
		((Freezable)solidColorBrush10).Freeze();
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			Typeface j0TDcrmtEnC = new Typeface("Segoe UI");
			double AJcDcX4UEWR = 1.0;
			try
			{
				AJcDcX4UEWR = VisualTreeHelper.GetDpi(this).PixelsPerDip;
			}
			catch
			{
			}
			Dictionary<string, FormattedText> zYlDc6k0bvH = new Dictionary<string, FormattedText>();
			Dictionary<string, string> CMNDc0IPlpc = new Dictionary<string, string>();
			int num10 = 1;
			if (Myj9GYZjbP9.GridXs != null)
			{
				foreach (double gridX in Myj9GYZjbP9.GridXs)
				{
					double num11 = func(gridX);
					double num12 = func2(z6ZDcQ7LPKR + num4 * 0.05);
					double num13 = func2(num2 - num4 * 0.05);
					double num14 = num12 - 25.0;
					drawingContext.DrawLine(pen, new Point(num11, num14 + num9), new Point(num11, num13));
					drawingContext.DrawEllipse(null, pen2, new Point(num11, num14), num9, num9);
					nnu9GFl4p8L(drawingContext, num11, num14, num10.ToString(), 10.0, solidColorBrush3, 0.0);
					num10++;
				}
			}
			char c = 'A';
			if (Myj9GYZjbP9.GridYs != null)
			{
				foreach (double item2 in Myj9GYZjbP9.GridYs.OrderByDescending((double v) => v))
				{
					double num15 = func2(item2);
					double num16 = func(b75DcGs4ukJ - num3 * 0.05);
					double num17 = func(num + num3 * 0.05);
					double num18 = num16 - 25.0;
					drawingContext.DrawLine(pen, new Point(num18 + num9, num15), new Point(num17, num15));
					drawingContext.DrawEllipse(null, pen2, new Point(num18, num15), num9, num9);
					nnu9GFl4p8L(drawingContext, num18, num15, c.ToString(), 10.0, solidColorBrush3, 0.0);
					if (c < 'Z')
					{
						c = (char)(c + 1);
					}
				}
			}
			if (Myj9GYZjbP9.ShowSlabs && Myj9GYZjbP9.Results != null)
			{
				foreach (RobotSlabPanelResult item3 in Myj9GYZjbP9.Results.Where((RobotSlabPanelResult p) => iTyDcb8AKQs || p.StoryName == nGgDcvbysxx))
				{
					List<Point> list4 = item3.BoundaryPoints;
					if ((list4 == null || list4.Count < 3) && item3.Nodes != null && item3.Nodes.Count >= 3)
					{
						list4 = m9y9G4UpwIm(item3.Nodes);
					}
					if (list4 == null || list4.Count < 3)
					{
						continue;
					}
					StreamGeometry streamGeometry = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
					{
						Point val = list4[0];
						double num19 = func(val.X);
						val = list4[0];
						streamGeometryContext.BeginFigure(new Point(num19, func2(val.Y)), isFilled: true, isClosed: true);
						for (int num20 = 1; num20 < list4.Count; num20++)
						{
							val = list4[num20];
							double num21 = func(val.X);
							val = list4[num20];
							streamGeometryContext.LineTo(new Point(num21, func2(val.Y)), isStroked: true, isSmoothJoin: false);
						}
					}
					((Freezable)streamGeometry).Freeze();
					drawingContext.DrawGeometry(solidColorBrush, pen3, streamGeometry);
				}
			}
			if (Myj9GYZjbP9.ShowBeams && Myj9GYZjbP9.BeamGeometries != null)
			{
				foreach (RobotBeamGeometry item4 in Myj9GYZjbP9.BeamGeometries.Where((RobotBeamGeometry b) => iTyDcb8AKQs || b.Story == nGgDcvbysxx))
				{
					drawingContext.DrawLine(pen4, new Point(func(item4.StartX), func2(item4.StartY)), new Point(func(item4.EndX), func2(item4.EndY)));
				}
			}
			if (Myj9GYZjbP9.ShowColumns && Myj9GYZjbP9.ColumnGeometries != null)
			{
				double num22 = Math.Max(14.0 * uos9Gdw7TZ3, 8.0);
				foreach (RobotColumnGeometry item5 in Myj9GYZjbP9.ColumnGeometries.Where((RobotColumnGeometry anEnml9ByqVGNSBowR30) => iTyDcb8AKQs || anEnml9ByqVGNSBowR30.Story == nGgDcvbysxx))
				{
					double num23 = func(item5.CenterX);
					double num24 = func2(item5.CenterY);
					double num25 = num22;
					double num26 = num22;
					if (!(item5.Width <= 0.0) && item5.Depth > 0.0)
					{
						num26 = Math.Max(num25 * (item5.Depth / item5.Width), 6.0);
					}
					drawingContext.DrawRectangle(solidColorBrush2, pen5, new Rect(num23 - num25 / 2.0, num24 - num26 / 2.0, num25, num26));
				}
			}
			double num27 = 8.0;
			if (!string.IsNullOrEmpty(Myj9GYZjbP9.PlanFontSize) && double.TryParse(Myj9GYZjbP9.PlanFontSize, out var result))
			{
				num27 = result;
			}
			foreach (RobotSlabNodeResult item6 in list)
			{
				double num28 = func(item6.X);
				double num29 = func2(item6.Y);
				if (Myj9GYZjbP9.ShowNodeDots)
				{
					drawingContext.DrawEllipse(solidColorBrush6, null, new Point(num28, num29), 1.5, 1.5);
				}
				string text = "";
				string text2 = "";
				string text3 = "";
				string text4 = "";
				if (Myj9GYZjbP9.ShowTopRebarX)
				{
					text = (Myj9GYZjbP9.ShowAsReq ? Math.Round(item6.AsX_Top, 0).ToString() : b69DcZ2M6uI(item6.LayoutX_Top?.Trim()));
				}
				if (Myj9GYZjbP9.ShowTopRebarY)
				{
					text2 = ((!Myj9GYZjbP9.ShowAsReq) ? b69DcZ2M6uI(item6.LayoutY_Top?.Trim()) : Math.Round(item6.AsY_Top, 0).ToString());
				}
				if (Myj9GYZjbP9.ShowBotRebarX)
				{
					text3 = (Myj9GYZjbP9.ShowAsReq ? Math.Round(item6.AsX_Bot, 0).ToString() : b69DcZ2M6uI(item6.LayoutX_Bot?.Trim()));
				}
				if (Myj9GYZjbP9.ShowBotRebarY)
				{
					text4 = (Myj9GYZjbP9.ShowAsReq ? Math.Round(item6.AsY_Bot, 0).ToString() : b69DcZ2M6uI(item6.LayoutY_Bot?.Trim()));
				}
				double num30 = num27 + 2.0;
				double double_ = num28;
				if (text.Length > 0)
				{
					nnu9GFl4p8L(drawingContext, double_, num29 - num30 / 2.0, text, num27, solidColorBrush7, 0.0);
				}
				if (text3.Length > 0)
				{
					nnu9GFl4p8L(drawingContext, double_, num29 + num30 / 2.0, text3, num27, solidColorBrush9, 0.0);
				}
				if (text2.Length > 0)
				{
					nnu9GFl4p8L(drawingContext, num28 + num30 / 2.0, num29, text2, num27, solidColorBrush8, -90.0);
				}
				if (text4.Length > 0)
				{
					nnu9GFl4p8L(drawingContext, num28 - num30 / 2.0, num29, text4, num27, solidColorBrush10, -90.0);
				}
			}
			if (Myj9GYZjbP9.ShowMoment)
			{
				if (list.Count < 5000 || uos9Gdw7TZ3 > 2.0)
				{
					foreach (RobotSlabNodeResult item7 in list)
					{
						double double_2 = func(item7.X);
						double num31 = func2(item7.Y);
						string string_ = $"M_TopX:{item7.MxTop_Design:F1} / M_BotX:{item7.MxBot_Design:F1}";
						nnu9GFl4p8L(drawingContext, double_2, num31 + 22.0, string_, 7.0, solidColorBrush4, 0.0);
					}
				}
				else
				{
					nnu9GFl4p8L(drawingContext, actualWidth / 2.0, 50.0, "Bản đồ lớn, xin hãy Zoom cận cảnh để xem text nội lực!", 14.0, solidColorBrush5, 0.0);
				}
			}
			FormattedText CtX9GkJDSCs(string text5, double num32, Brush brush_0)
			{
				string key = $"{text5}_{num32}_{((object)brush_0).ToString()}";
				if (!zYlDc6k0bvH.ContainsKey(key))
				{
					FormattedText value = new FormattedText(text5, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, j0TDcrmtEnC, num32, brush_0, AJcDcX4UEWR)
					{
						TextAlignment = TextAlignment.Center
					};
					zYlDc6k0bvH[key] = value;
				}
				return zYlDc6k0bvH[key];
			}
			string b69DcZ2M6uI(string rawLayout)
			{
				if (string.IsNullOrEmpty(rawLayout) || rawLayout == "0a0" || rawLayout == "0" || rawLayout.StartsWith("a"))
				{
					return "";
				}
				bool showRebarDiameter = Myj9GYZjbP9.ShowRebarDiameter;
				bool showRebarSpacing = Myj9GYZjbP9.ShowRebarSpacing;
				string key = $"{rawLayout}_{showRebarDiameter}_{showRebarSpacing}";
				if (!CMNDc0IPlpc.ContainsKey(key))
				{
					int num32 = rawLayout.IndexOf('a');
					string text5 = rawLayout;
					string text6 = "";
					if (num32 >= 0)
					{
						text5 = rawLayout.Substring(0, num32);
						text6 = rawLayout.Substring(num32);
					}
					string text7 = rawLayout;
					if (!showRebarDiameter || showRebarSpacing)
					{
						if (!showRebarDiameter & showRebarSpacing)
						{
							text7 = text6;
						}
						else if (!showRebarDiameter && !showRebarSpacing)
						{
							text7 = "";
						}
					}
					else
					{
						text7 = text5;
					}
					CMNDc0IPlpc[key] = text7;
					return text7;
				}
				return CMNDc0IPlpc[key];
			}
			void nnu9GFl4p8L(DrawingContext drawingContext_0, double num33, double num34, string string_2, double double_3, Brush brush_0, double num32)
			{
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				FormattedText formattedText = CtX9GkJDSCs(string_2, double_3, brush_0);
				if (num32 == 0.0)
				{
					drawingContext_0.DrawText(formattedText, new Point(num33, num34 - formattedText.Height / 2.0));
				}
				else
				{
					RotateTransform transform = new RotateTransform(num32, num33, num34);
					drawingContext_0.PushTransform(transform);
					drawingContext_0.DrawText(formattedText, new Point(num33, num34 - formattedText.Height / 2.0));
					drawingContext_0.Pop();
				}
			}
		}
		SlabPlanVisualHost element = new SlabPlanVisualHost(drawingVisual)
		{
			IsHitTestVisible = false
		};
		canvas.Children.Add(element);
	}

	private List<Point> m9y9G4UpwIm(IEnumerable<RobotSlabNodeResult> ienumerable_0)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = (from p in ienumerable_0.Select((Func<RobotSlabNodeResult, Point>)((RobotSlabNodeResult n) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				return new Point(n.X, n.Y);
			}))
			orderby p.X, p.Y
			select p).ToList();
		if (list.Count > 3)
		{
			List<Point> list2 = new List<Point>();
			foreach (Point item in list)
			{
				while (list2.Count >= 2 && Cross(list2[list2.Count - 2], list2[list2.Count - 1], item) <= 0.0)
				{
					list2.RemoveAt(list2.Count - 1);
				}
				list2.Add(item);
			}
			int num = list2.Count + 1;
			for (int num2 = list.Count - 2; num2 >= 0; num2--)
			{
				Point val = list[num2];
				while (list2.Count >= num && Cross(list2[list2.Count - 2], list2[list2.Count - 1], val) <= 0.0)
				{
					list2.RemoveAt(list2.Count - 1);
				}
				list2.Add(val);
			}
			list2.RemoveAt(list2.Count - 1);
			return list2;
		}
		return list;
	}

	private double Cross(Point o, Point a, Point b)
	{
		return (a.X - o.X) * (b.Y - o.Y) - (a.Y - o.Y) * (b.X - o.X);
	}


	[CompilerGenerated]
	private void t1q9GooMOb1(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ShowMoment" || e.PropertyName == "ShowTopRebarX" || e.PropertyName == "ShowTopRebarY" || e.PropertyName == "ShowBotRebarX" || e.PropertyName == "ShowBotRebarY" || e.PropertyName == "ShowColumns" || e.PropertyName == "ShowBeams" || e.PropertyName == "ShowSlabs" || e.PropertyName == "ShowGrid" || e.PropertyName == "ShowNodeDots" || e.PropertyName == "ShowAsReq" || e.PropertyName == "SelectedPlanStory" || e.PropertyName == "PlanFontSize" || e.PropertyName == "ShowRebarDiameter" || e.PropertyName == "ShowRebarSpacing" || e.PropertyName == "GridXs" || e.PropertyName == "GridYs")
		{
			WJG9GE3kTP1();
		}
	}

	internal static bool iwC1QiQdzIbBVB9uaFGG()
	{
		return MaRRDfQdtNsWue7uiP5F == null;
	}
}
