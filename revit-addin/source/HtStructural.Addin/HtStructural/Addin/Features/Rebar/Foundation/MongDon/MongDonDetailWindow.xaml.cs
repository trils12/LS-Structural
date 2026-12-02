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
using Autodesk.Revit.DB;
using HtStructural.Addin.UI.Core;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongDon;

public partial class MongDonDetailWindow : BaseWindow, IComponentConnector
{
	private class rGLtqFRjxbk7bwTDWDQc
	{
		public string Name;

		public double X1;

		public double Y1;

		public double X2;

		public double Y2;

		internal static object O5htUZ2n47XkyC5KZ2G9;

		internal static bool kdPpfV2noXZiKTagJ0Re()
		{
			return O5htUZ2n47XkyC5KZ2G9 == null;
		}
	}

	private MongDonDetailViewModel SmkCK5sFC8x;

	private double qrXCKujyBEM = 1.0;

	private Point dMOCK1NRSPH = new Point(0.0, 0.0);

	private Point xDqCK7RwdSZ;

	private bool JBOCKOqUKkN;

	private double nbsCKqK6OSt = 1.0;

	private Point ttaCKg0gbPa = new Point(0.0, 0.0);

	private Point xaXCKa6F3iY;

	private bool QonCKKVUVKg;

	private double CTTCKEDh39A = 1.0;

	private Point JaoCK41wyRp = new Point(0.0, 0.0);

	private Point VakCKoCLf2o;

	private bool ihnCKkjX618;

	private List<rGLtqFRjxbk7bwTDWDQc> v28CKAscfZA;

	private bool LYCCKYBwOsI;

	private static object Se2I9VwdAxeUiND2S0Kf;

	public MongDonDetailWindow(MongDonDetailViewModel mongDonDetailViewModel_1)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		SmkCK5sFC8x = mongDonDetailViewModel_1;
		DataContext = SmkCK5sFC8x;
		SmkCK5sFC8x.RequestClose += Close;
		SmkCK5sFC8x.RequestRefresh += () =>
		{
			Ui7CKcn6gGY();
			PoNCKTAFBUs();
			PPxCKfsOWqg();
		};
		Ui7CKcn6gGY();
		PoNCKTAFBUs();
		PPxCKfsOWqg();
	}

	private void g9TCKjP9pK7(object sender, SizeChangedEventArgs e)
	{
		Ui7CKcn6gGY();
		PoNCKTAFBUs();
	}

	private void aEuCKNyvjvX(object sender, SelectionChangedEventArgs e)
	{
		if (SmkCK5sFC8x.Model.SelectedFoundation != null)
		{
			MongDonFoundationItem selectedFoundation = SmkCK5sFC8x.Model.SelectedFoundation;
			SmkCK5sFC8x.Model.Width = selectedFoundation.Width;
			SmkCK5sFC8x.Model.Length = selectedFoundation.Length;
			SmkCK5sFC8x.Model.Height = selectedFoundation.Height;
			SmkCK5sFC8x.Model.ElementName = selectedFoundation.Name;
			SmkCK5sFC8x.Model.H1 = selectedFoundation.H1;
			SmkCK5sFC8x.Model.H2 = selectedFoundation.H2;
			SmkCK5sFC8x.Model.H3 = selectedFoundation.H3;
			Ui7CKcn6gGY();
			PoNCKTAFBUs();
		}
	}

	private void Ui7CKcn6gGY()
	{
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0813: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_0820: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0958: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0970: Unknown result type (might be due to invalid IL or missing references)
		//IL_0985: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_0671: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Clear();
		double num = SmkCK5sFC8x.Model.Width;
		double h = SmkCK5sFC8x.Model.H1;
		double h2 = SmkCK5sFC8x.Model.H2;
		double h3 = SmkCK5sFC8x.Model.H3;
		double num2 = h + h2 + h3;
		if (!(num2 > 0.0))
		{
			num2 = 500.0;
		}
		if (!(num > 0.0))
		{
			num = 1000.0;
		}
		double num3 = ((((FrameworkElement)PreviewCanvas).ActualWidth <= 0.0) ? 300.0 : ((FrameworkElement)PreviewCanvas).ActualWidth);
		double num4 = ((((FrameworkElement)PreviewCanvas).ActualHeight <= 0.0) ? 200.0 : ((FrameworkElement)PreviewCanvas).ActualHeight);
		double num5 = Math.Max(10.0, num3 - 140.0);
		double num6 = Math.Max(10.0, num4 - 140.0);
		double val = num5 / num;
		double val2 = num6 / num2;
		double HdXRjN1ijiZ = Math.Min(val, val2) * qrXCKujyBEM;
		double fehRjj11pVn = num3 / 2.0 + dMOCK1NRSPH.X;
		double u6ARjcIa3bh = num4 / 2.0 + dMOCK1NRSPH.Y + num2 * HdXRjN1ijiZ / 2.0;
		Func<double, double, Point> func = (double x, double y) =>
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			return new Point(fehRjj11pVn + x * HdXRjN1ijiZ, u6ARjcIa3bh - y * HdXRjN1ijiZ);
		};
		double num7 = num / 2.0;
		Polygon polygon = new Polygon
		{
			Stroke = (Brush)FindResource("TextPrimaryBrush"),
			StrokeThickness = 2.0,
			Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue))
		};
		Point val3 = func(0.0 - num7, 0.0);
		Point val4 = func(num7, 0.0);
		Point value = func(num7, h);
		Point value2 = func(0.0 - num7, h);
		polygon.Points.Add(val3);
		polygon.Points.Add(val4);
		polygon.Points.Add(value);
		double num8 = ((h2 <= 0.0 && !(h3 > 0.0)) ? num7 : (num7 * 0.4));
		if (h2 <= 0.0)
		{
			if (h3 <= 0.0)
			{
				polygon.Points.Add(func(num7, num2));
				polygon.Points.Add(func(0.0 - num7, num2));
			}
			else
			{
				func(num8, h);
				if (num8 >= num7)
				{
					polygon.Points.Add(func(num7, num2));
					polygon.Points.Add(func(0.0 - num7, num2));
				}
				else
				{
					polygon.Points.Add(func(num8, h));
					polygon.Points.Add(func(num8, num2));
					polygon.Points.Add(func(0.0 - num8, num2));
					polygon.Points.Add(func(0.0 - num8, h));
				}
			}
		}
		else
		{
			Point value3 = func(num8, h + h2);
			polygon.Points.Add(value3);
			if (h3 > 0.0)
			{
				Point value4 = func(num8, num2);
				Point value5 = func(0.0 - num8, num2);
				polygon.Points.Add(value4);
				polygon.Points.Add(value5);
			}
			Point value6 = func(0.0 - num8, h + h2);
			polygon.Points.Add(value6);
		}
		polygon.Points.Add(value2);
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(polygon);
		double num9 = SmkCK5sFC8x.Model.SelectedFoundation?.Cover ?? 30;
		double num10 = q5bCKZn9hvp(SmkCK5sFC8x.Model.SelectedFoundation?.BottomX?.Diameter);
		double num11 = q5bCKZn9hvp(SmkCK5sFC8x.Model.SelectedFoundation?.BottomY?.Diameter);
		double num12;
		double arg;
		if (SmkCK5sFC8x.Model.SelectedFoundation == null || !SmkCK5sFC8x.Model.SelectedFoundation.IsLayerSwapped)
		{
			num12 = num9 + num10 / 2.0;
			arg = num9 + num10 + num11 / 2.0;
		}
		else
		{
			arg = num9 + num11 / 2.0;
			num12 = num9 + num11 + num10 / 2.0;
		}
		double strokeThickness = Math.Max(2.0, num10 * HdXRjN1ijiZ);
		System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
		Point val5 = func(0.0 - num7 + num9, num12);
		line.X1 = val5.X;
		val5 = func(0.0 - num7 + num9, num12);
		line.Y1 = val5.Y;
		val5 = func(num7 - num9, num12);
		line.X2 = val5.X;
		val5 = func(num7 - num9, num12);
		line.Y2 = val5.Y;
		line.Stroke = Brushes.Red;
		line.StrokeThickness = strokeThickness;
		System.Windows.Shapes.Line line2 = line;
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(line2);
		MongDonFoundationItem selectedFoundation = SmkCK5sFC8x.Model.SelectedFoundation;
		if (selectedFoundation != null && selectedFoundation.BottomX?.HasLeftHook == true)
		{
			double num13 = SmkCK5sFC8x.Model.SelectedFoundation?.BottomX?.LeftHookLength ?? 200.0;
			System.Windows.Shapes.Line line3 = new System.Windows.Shapes.Line
			{
				X1 = line2.X1,
				Y1 = line2.Y1,
				X2 = line2.X1
			};
			val5 = func(0.0 - num7 + num9, num12 + num13);
			line3.Y2 = val5.Y;
			line3.Stroke = Brushes.Red;
			line3.StrokeThickness = strokeThickness;
			System.Windows.Shapes.Line element = line3;
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(element);
		}
		MongDonFoundationItem selectedFoundation2 = SmkCK5sFC8x.Model.SelectedFoundation;
		if (selectedFoundation2 != null && selectedFoundation2.BottomX?.HasRightHook == true)
		{
			double num14 = SmkCK5sFC8x.Model.SelectedFoundation?.BottomX?.RightHookLength ?? 200.0;
			System.Windows.Shapes.Line line4 = new System.Windows.Shapes.Line
			{
				X1 = line2.X2,
				Y1 = line2.Y2,
				X2 = line2.X2
			};
			val5 = func(num7 - num9, num12 + num14);
			line4.Y2 = val5.Y;
			line4.Stroke = Brushes.Red;
			line4.StrokeThickness = strokeThickness;
			System.Windows.Shapes.Line element2 = line4;
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(element2);
		}
		double num15 = SmkCK5sFC8x.Model.SelectedFoundation?.BottomY?.Spacing ?? 150.0;
		if (!(num15 <= 0.0))
		{
			double num16 = Math.Max(2.0, num11 * HdXRjN1ijiZ / 2.0);
			double num17 = 0.0 - num7 + num9 + num10;
			double num18 = num7 - num9 - num10;
			for (double num19 = num17; num19 <= num18; num19 += num15)
			{
				System.Windows.Shapes.Ellipse element3 = new System.Windows.Shapes.Ellipse
				{
					Width = num16 * 2.0,
					Height = num16 * 2.0,
					Fill = Brushes.Blue,
					Stroke = (Brush)FindResource("TextPrimaryBrush"),
					StrokeThickness = 0.5
				};
				Point val6 = func(num19, arg);
				Canvas.SetLeft(element3, val6.X - num16);
				Canvas.SetTop(element3, val6.Y - num16);
				((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(element3);
			}
		}
		g7hCK3ylRND((Canvas)PreviewCanvas, val3, val4, 60.0, $"W={num:F0}", bool_5: false, bool_6: true);
		g7hCK3ylRND((Canvas)PreviewCanvas, func(num7, 0.0), func(num7, num2), 60.0, $"H={num2:F0}", bool_5: true, bool_6: true);
		double double_ = 30.0;
		g7hCK3ylRND((Canvas)PreviewCanvas, func(num7, 0.0), func(num7, h), double_, $"{h:F0}", bool_5: true, bool_6: true);
		if (!(h2 <= 0.0))
		{
			g7hCK3ylRND((Canvas)PreviewCanvas, func(num7, h), func(num7, h + h2), double_, $"{h2:F0}", bool_5: true, bool_6: true);
		}
		if (!(h3 <= 0.0))
		{
			g7hCK3ylRND((Canvas)PreviewCanvas, func(num7, num2 - h3), func(num7, num2), double_, $"{h3:F0}", bool_5: true, bool_6: true);
		}
	}

	private void PoNCKTAFBUs()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		if (PlanCanvas == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)PlanCanvas).Children.Clear();
		double width = SmkCK5sFC8x.Model.Width;
		double length = SmkCK5sFC8x.Model.Length;
		if (!(width > 0.0) || length <= 0.0)
		{
			return;
		}
		double num = ((((FrameworkElement)PlanCanvas).ActualWidth <= 0.0) ? 300.0 : ((FrameworkElement)PlanCanvas).ActualWidth);
		double num2 = ((!(((FrameworkElement)PlanCanvas).ActualHeight <= 0.0)) ? ((FrameworkElement)PlanCanvas).ActualHeight : 200.0);
		double num3 = Math.Max(10.0, num - 200.0);
		double num4 = Math.Max(10.0, num2 - 200.0);
		double val = num3 / width;
		double val2 = num4 / length;
		double EpjRjRay8ka = Math.Min(val, val2) * nbsCKqK6OSt;
		double WnlRjP9O6Xp = num / 2.0 + ttaCKg0gbPa.X;
		double DfFRjJXbLnZ = num2 / 2.0 + ttaCKg0gbPa.Y;
		Func<double, double, Point> sNYRjw60Hq1 = (double x, double y) =>
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			return new Point(WnlRjP9O6Xp + x * EpjRjRay8ka, DfFRjJXbLnZ - y * EpjRjRay8ka);
		};
		double TcdRjhRusL7 = width / 2.0;
		double KH0RjbIA0Uh = length / 2.0;
		System.Windows.Shapes.Rectangle element = new System.Windows.Shapes.Rectangle
		{
			Width = width * EpjRjRay8ka,
			Height = length * EpjRjRay8ka,
			Stroke = (Brush)FindResource("TextPrimaryBrush"),
			StrokeThickness = 2.0,
			Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue))
		};
		Canvas.SetLeft(element, WnlRjP9O6Xp - TcdRjhRusL7 * EpjRjRay8ka);
		Canvas.SetTop(element, DfFRjJXbLnZ - KH0RjbIA0Uh * EpjRjRay8ka);
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		bool opeRjBHJ1sG = SmkCK5sFC8x.Model.SelectedFoundation != null && SmkCK5sFC8x.Model.SelectedFoundation.IsEccentricLeft;
		bool JQURjGydMuX = SmkCK5sFC8x.Model.SelectedFoundation != null && SmkCK5sFC8x.Model.SelectedFoundation.IsEccentricRight;
		bool VqbRj6OO3Cf = SmkCK5sFC8x.Model.SelectedFoundation != null && SmkCK5sFC8x.Model.SelectedFoundation.IsEccentricTop;
		bool TgpRjQvu1Nx = SmkCK5sFC8x.Model.SelectedFoundation != null && SmkCK5sFC8x.Model.SelectedFoundation.IsEccentricBottom;
		SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 100, 100));
		double strokeThickness = 6.0;
		if (opeRjBHJ1sG)
		{
			System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
			{
				X1 = WnlRjP9O6Xp - TcdRjhRusL7 * EpjRjRay8ka,
				Y1 = DfFRjJXbLnZ - KH0RjbIA0Uh * EpjRjRay8ka,
				X2 = WnlRjP9O6Xp - TcdRjhRusL7 * EpjRjRay8ka,
				Y2 = DfFRjJXbLnZ + KH0RjbIA0Uh * EpjRjRay8ka,
				Stroke = stroke,
				StrokeThickness = strokeThickness
			};
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
		}
		if (JQURjGydMuX)
		{
			System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
			{
				X1 = WnlRjP9O6Xp + TcdRjhRusL7 * EpjRjRay8ka,
				Y1 = DfFRjJXbLnZ - KH0RjbIA0Uh * EpjRjRay8ka,
				X2 = WnlRjP9O6Xp + TcdRjhRusL7 * EpjRjRay8ka,
				Y2 = DfFRjJXbLnZ + KH0RjbIA0Uh * EpjRjRay8ka,
				Stroke = stroke,
				StrokeThickness = strokeThickness
			};
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element3);
		}
		if (VqbRj6OO3Cf)
		{
			System.Windows.Shapes.Line element4 = new System.Windows.Shapes.Line
			{
				X1 = WnlRjP9O6Xp - TcdRjhRusL7 * EpjRjRay8ka,
				Y1 = DfFRjJXbLnZ - KH0RjbIA0Uh * EpjRjRay8ka,
				X2 = WnlRjP9O6Xp + TcdRjhRusL7 * EpjRjRay8ka,
				Y2 = DfFRjJXbLnZ - KH0RjbIA0Uh * EpjRjRay8ka,
				Stroke = stroke,
				StrokeThickness = strokeThickness
			};
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element4);
		}
		if (TgpRjQvu1Nx)
		{
			System.Windows.Shapes.Line element5 = new System.Windows.Shapes.Line
			{
				X1 = WnlRjP9O6Xp - TcdRjhRusL7 * EpjRjRay8ka,
				Y1 = DfFRjJXbLnZ + KH0RjbIA0Uh * EpjRjRay8ka,
				X2 = WnlRjP9O6Xp + TcdRjhRusL7 * EpjRjRay8ka,
				Y2 = DfFRjJXbLnZ + KH0RjbIA0Uh * EpjRjRay8ka,
				Stroke = stroke,
				StrokeThickness = strokeThickness
			};
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element5);
		}
		double LsIRjvxbpNm = SmkCK5sFC8x.Model.SelectedFoundation?.Cover ?? 30;
		q5bCKZn9hvp(SmkCK5sFC8x.Model.SelectedFoundation?.BottomX?.Diameter);
		q5bCKZn9hvp(SmkCK5sFC8x.Model.SelectedFoundation?.BottomY?.Diameter);
		Action action = () =>
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			double num11 = SmkCK5sFC8x.Model.SelectedFoundation?.BottomX?.Spacing ?? 150.0;
			if (num11 > 0.0)
			{
				double num12 = 0.0 - KH0RjbIA0Uh + LsIRjvxbpNm;
				double num13 = KH0RjbIA0Uh - LsIRjvxbpNm;
				double num14 = num12;
				MongDonFoundationItem selectedFoundation2 = SmkCK5sFC8x.Model.SelectedFoundation;
				bool flag2 = (selectedFoundation2 != null && selectedFoundation2.BottomX?.HasLeftHook == true) | opeRjBHJ1sG;
				MongDonFoundationItem selectedFoundation3 = SmkCK5sFC8x.Model.SelectedFoundation;
				bool flag3 = (selectedFoundation3 != null && selectedFoundation3.BottomX?.HasRightHook == true) | JQURjGydMuX;
				for (; num14 <= num13; num14 += num11)
				{
					double arg = 0.0 - TcdRjhRusL7 + LsIRjvxbpNm;
					double arg2 = TcdRjhRusL7 - LsIRjvxbpNm;
					System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
					Point val3 = sNYRjw60Hq1(arg, num14);
					line.X1 = val3.X;
					val3 = sNYRjw60Hq1(arg, num14);
					line.Y1 = val3.Y;
					val3 = sNYRjw60Hq1(arg2, num14);
					line.X2 = val3.X;
					val3 = sNYRjw60Hq1(arg2, num14);
					line.Y2 = val3.Y;
					line.Stroke = Brushes.Red;
					line.StrokeThickness = 1.0;
					System.Windows.Shapes.Line element6 = line;
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element6);
					double num15 = 20.0 * EpjRjRay8ka;
					double num16 = 20.0 * EpjRjRay8ka;
					if (flag2)
					{
						System.Windows.Shapes.Line line2 = new System.Windows.Shapes.Line();
						val3 = sNYRjw60Hq1(arg, num14);
						line2.X1 = val3.X;
						val3 = sNYRjw60Hq1(arg, num14);
						line2.Y1 = val3.Y;
						val3 = sNYRjw60Hq1(arg, num14);
						line2.X2 = val3.X + num15;
						val3 = sNYRjw60Hq1(arg, num14);
						line2.Y2 = val3.Y - num16;
						line2.Stroke = Brushes.Red;
						line2.StrokeThickness = 2.0;
						System.Windows.Shapes.Line element7 = line2;
						((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element7);
					}
					if (flag3)
					{
						System.Windows.Shapes.Line line3 = new System.Windows.Shapes.Line();
						val3 = sNYRjw60Hq1(arg2, num14);
						line3.X1 = val3.X;
						val3 = sNYRjw60Hq1(arg2, num14);
						line3.Y1 = val3.Y;
						val3 = sNYRjw60Hq1(arg2, num14);
						line3.X2 = val3.X - num15;
						val3 = sNYRjw60Hq1(arg2, num14);
						line3.Y2 = val3.Y - num16;
						line3.Stroke = Brushes.Red;
						line3.StrokeThickness = 2.0;
						System.Windows.Shapes.Line element8 = line3;
						((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element8);
					}
				}
			}
		};
		Action action2 = () =>
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			double num11 = SmkCK5sFC8x.Model.SelectedFoundation?.BottomY?.Spacing ?? 150.0;
			if (num11 > 0.0)
			{
				double num12 = 0.0 - TcdRjhRusL7 + LsIRjvxbpNm;
				double num13 = TcdRjhRusL7 - LsIRjvxbpNm;
				double num14 = num12;
				MongDonFoundationItem selectedFoundation2 = SmkCK5sFC8x.Model.SelectedFoundation;
				bool flag2 = (selectedFoundation2 != null && selectedFoundation2.BottomY?.HasLeftHook == true) | TgpRjQvu1Nx;
				MongDonFoundationItem selectedFoundation3 = SmkCK5sFC8x.Model.SelectedFoundation;
				bool flag3 = (selectedFoundation3 != null && selectedFoundation3.BottomY?.HasRightHook == true) | VqbRj6OO3Cf;
				for (; num14 <= num13; num14 += num11)
				{
					double arg = 0.0 - KH0RjbIA0Uh + LsIRjvxbpNm;
					double arg2 = KH0RjbIA0Uh - LsIRjvxbpNm;
					System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
					Point val3 = sNYRjw60Hq1(num14, arg);
					line.X1 = val3.X;
					val3 = sNYRjw60Hq1(num14, arg);
					line.Y1 = val3.Y;
					val3 = sNYRjw60Hq1(num14, arg2);
					line.X2 = val3.X;
					val3 = sNYRjw60Hq1(num14, arg2);
					line.Y2 = val3.Y;
					line.Stroke = Brushes.Blue;
					line.StrokeThickness = 1.0;
					System.Windows.Shapes.Line element6 = line;
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element6);
					double num15 = 20.0 * EpjRjRay8ka;
					double num16 = 20.0 * EpjRjRay8ka;
					if (flag2)
					{
						System.Windows.Shapes.Line line2 = new System.Windows.Shapes.Line();
						val3 = sNYRjw60Hq1(num14, arg);
						line2.X1 = val3.X;
						val3 = sNYRjw60Hq1(num14, arg);
						line2.Y1 = val3.Y;
						val3 = sNYRjw60Hq1(num14, arg);
						line2.X2 = val3.X + num15;
						val3 = sNYRjw60Hq1(num14, arg);
						line2.Y2 = val3.Y - num16;
						line2.Stroke = Brushes.Blue;
						line2.StrokeThickness = 2.0;
						System.Windows.Shapes.Line element7 = line2;
						((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element7);
					}
					if (flag3)
					{
						System.Windows.Shapes.Line line3 = new System.Windows.Shapes.Line();
						val3 = sNYRjw60Hq1(num14, arg2);
						line3.X1 = val3.X;
						val3 = sNYRjw60Hq1(num14, arg2);
						line3.Y1 = val3.Y;
						val3 = sNYRjw60Hq1(num14, arg2);
						line3.X2 = val3.X + num15;
						val3 = sNYRjw60Hq1(num14, arg2);
						line3.Y2 = val3.Y + num16;
						line3.Stroke = Brushes.Blue;
						line3.StrokeThickness = 2.0;
						System.Windows.Shapes.Line element8 = line3;
						((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element8);
					}
				}
			}
		};
		MongDonFoundationItem selectedFoundation = SmkCK5sFC8x.Model.SelectedFoundation;
		if (selectedFoundation != null && selectedFoundation.IsLayerSwapped)
		{
			action2();
			action();
		}
		else
		{
			action();
			action2();
		}
		Point point_ = sNYRjw60Hq1(0.0 - TcdRjhRusL7, KH0RjbIA0Uh);
		Point point_2 = sNYRjw60Hq1(TcdRjhRusL7, KH0RjbIA0Uh);
		Point point_3 = sNYRjw60Hq1(0.0 - TcdRjhRusL7, 0.0 - KH0RjbIA0Uh);
		g7hCK3ylRND((Canvas)PlanCanvas, point_, point_2, 75.0, $"Width={width:F0}", bool_5: false, bool_6: false);
		g7hCK3ylRND((Canvas)PlanCanvas, point_, point_3, 90.0, $"Length={length:F0}", bool_5: true, bool_6: false);
		if (HookLeftPanel != null)
		{
			bool flag = SmkCK5sFC8x.Model.SelectedFoundation != null;
			((UIElement)HookLeftPanel).Visibility = ((!flag) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			((UIElement)HookRightPanel).Visibility = ((!flag) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			((UIElement)HookTopPanel).Visibility = ((!flag) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			((UIElement)HookBottomPanel).Visibility = ((!flag) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			if (flag)
			{
				((UIElement)HookLeftPanel).Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				((UIElement)HookRightPanel).Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				((UIElement)HookTopPanel).Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				((UIElement)HookBottomPanel).Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				object hookLeftPanel = HookLeftPanel;
				double num5 = WnlRjP9O6Xp - TcdRjhRusL7 * EpjRjRay8ka;
				Size desiredSize = ((UIElement)HookLeftPanel).DesiredSize;
				Canvas.SetLeft((UIElement)hookLeftPanel, num5 - desiredSize.Width - 10.0);
				object hookLeftPanel2 = HookLeftPanel;
				double num6 = DfFRjJXbLnZ;
				desiredSize = ((UIElement)HookLeftPanel).DesiredSize;
				Canvas.SetTop((UIElement)hookLeftPanel2, num6 - desiredSize.Height / 2.0);
				Canvas.SetLeft((UIElement)HookRightPanel, WnlRjP9O6Xp + TcdRjhRusL7 * EpjRjRay8ka + 10.0);
				object hookRightPanel = HookRightPanel;
				double num7 = DfFRjJXbLnZ;
				desiredSize = ((UIElement)HookRightPanel).DesiredSize;
				Canvas.SetTop((UIElement)hookRightPanel, num7 - desiredSize.Height / 2.0);
				object hookTopPanel = HookTopPanel;
				double num8 = WnlRjP9O6Xp;
				desiredSize = ((UIElement)HookTopPanel).DesiredSize;
				Canvas.SetLeft((UIElement)hookTopPanel, num8 - desiredSize.Width / 2.0);
				object hookTopPanel2 = HookTopPanel;
				double num9 = DfFRjJXbLnZ - KH0RjbIA0Uh * EpjRjRay8ka;
				desiredSize = ((UIElement)HookTopPanel).DesiredSize;
				Canvas.SetTop((UIElement)hookTopPanel2, num9 - desiredSize.Height - 10.0);
				object hookBottomPanel = HookBottomPanel;
				double num10 = WnlRjP9O6Xp;
				desiredSize = ((UIElement)HookBottomPanel).DesiredSize;
				Canvas.SetLeft((UIElement)hookBottomPanel, num10 - desiredSize.Width / 2.0);
				Canvas.SetTop((UIElement)HookBottomPanel, DfFRjJXbLnZ + KH0RjbIA0Uh * EpjRjRay8ka + 10.0);
			}
		}
	}

	private void g7hCK3ylRND(Canvas canvas_0, Point point_6, Point point_7, double double_3, string string_0, bool bool_5, bool bool_6)
	{
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		double num = 5.0;
		double num2 = 3.0;
		Point point_8;
		Point point_9;
		if (!bool_5)
		{
			double num3 = ((!bool_6) ? (0.0 - Math.Abs(double_3)) : Math.Abs(double_3));
			double num4 = point_6.Y + num3;
			point_8 = new Point(point_6.X, num4);
			point_9 = new Point(point_7.X, num4);
			double num5 = (bool_6 ? (num4 + num) : (num4 - num));
			F3OCKPkl1aZ(canvas_0, point_6, new Point(point_6.X, num5), Brushes.Gray, 0.5);
			F3OCKPkl1aZ(canvas_0, point_7, new Point(point_7.X, num5), Brushes.Gray, 0.5);
		}
		else
		{
			double num6 = (bool_6 ? Math.Abs(double_3) : (0.0 - Math.Abs(double_3)));
			double num7 = point_6.X + num6;
			point_8 = new Point(num7, point_6.Y);
			point_9 = new Point(num7, point_7.Y);
			double num8 = ((!bool_6) ? (num7 - num) : (num7 + num));
			F3OCKPkl1aZ(canvas_0, point_6, new Point(num8, point_6.Y), Brushes.Gray, 0.5);
			F3OCKPkl1aZ(canvas_0, point_7, new Point(num8, point_7.Y), Brushes.Gray, 0.5);
		}
		F3OCKPkl1aZ(canvas_0, point_8, point_9, Brushes.Gray, 0.5);
		F3OCKPkl1aZ(canvas_0, new Point(point_8.X - num2, point_8.Y + num2), new Point(point_8.X + num2, point_8.Y - num2), (Brush)FindResource("TextPrimaryBrush"), 1.0);
		F3OCKPkl1aZ(canvas_0, new Point(point_9.X - num2, point_9.Y + num2), new Point(point_9.X + num2, point_9.Y - num2), (Brush)FindResource("TextPrimaryBrush"), 1.0);
		TextBlock textBlock = new TextBlock();
		textBlock.Text = string_0;
		textBlock.Foreground = (Brush)FindResource("TextPrimaryBrush");
		textBlock.FontSize = 10.0;
		textBlock.Background = Brushes.Transparent;
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double width = desiredSize.Width;
		desiredSize = textBlock.DesiredSize;
		double height = desiredSize.Height;
		Point val = new Point((point_8.X + point_9.X) / 2.0, (point_8.Y + point_9.Y) / 2.0);
		if (!bool_5)
		{
			Canvas.SetLeft(textBlock, val.X - width / 2.0);
			Canvas.SetTop(textBlock, val.Y - height / 2.0 - 2.0);
		}
		else
		{
			RotateTransform layoutTransform = new RotateTransform(-90.0);
			textBlock.LayoutTransform = layoutTransform;
			Canvas.SetLeft(textBlock, val.X - height / 2.0 - 2.0);
			Canvas.SetTop(textBlock, val.Y - width / 2.0);
		}
		canvas_0.Children.Add(textBlock);
	}

	private double q5bCKZn9hvp(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return 0.0;
		}
		if (!double.TryParse(string_0.Replace("D", "").Replace("d", ""), out var result))
		{
			return 0.0;
		}
		return result;
	}

	private void F3OCKPkl1aZ(Canvas canvas_0, Point point_6, Point point_7, Brush brush_0, double double_3)
	{
		System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
		{
			X1 = point_6.X,
			Y1 = point_6.Y,
			X2 = point_7.X,
			Y2 = point_7.Y,
			Stroke = brush_0,
			StrokeThickness = double_3
		};
		canvas_0.Children.Add(element);
	}

	private void i40CKREyWMW(object sender, MouseWheelEventArgs e)
	{
		double num = 1.1;
		if (e.Delta < 0)
		{
			num = 1.0 / num;
		}
		qrXCKujyBEM *= num;
		if (!(qrXCKujyBEM >= 0.1))
		{
			qrXCKujyBEM = 0.1;
		}
		if (qrXCKujyBEM > 10.0)
		{
			qrXCKujyBEM = 10.0;
		}
		Ui7CKcn6gGY();
	}

	private void P2JCKJ4HfEE(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		JBOCKOqUKkN = true;
		xDqCK7RwdSZ = e.GetPosition((IInputElement)PreviewCanvas);
		((UIElement)PreviewCanvas).CaptureMouse();
	}

	private void fQpCKDutUAc(object sender, MouseButtonEventArgs e)
	{
		JBOCKOqUKkN = false;
		((UIElement)PreviewCanvas).ReleaseMouseCapture();
	}

	private void vI2CKbutTac(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (JBOCKOqUKkN)
		{
			Point position = e.GetPosition((IInputElement)PreviewCanvas);
			ref Point reference = ref dMOCK1NRSPH;
			reference.X += position.X - xDqCK7RwdSZ.X;
			ref Point reference2 = ref dMOCK1NRSPH;
			reference2.Y += position.Y - xDqCK7RwdSZ.Y;
			xDqCK7RwdSZ = position;
			Ui7CKcn6gGY();
		}
	}

	private void SGMCKvxxra6(object sender, MouseWheelEventArgs e)
	{
		double num = 1.1;
		if (e.Delta < 0)
		{
			num = 1.0 / num;
		}
		nbsCKqK6OSt *= num;
		if (!(nbsCKqK6OSt >= 0.1))
		{
			nbsCKqK6OSt = 0.1;
		}
		if (nbsCKqK6OSt > 10.0)
		{
			nbsCKqK6OSt = 10.0;
		}
		PoNCKTAFBUs();
	}

	private void VDJCKBmWxfT(object sender, MouseButtonEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (sender is UIElement uIElement)
		{
			QonCKKVUVKg = true;
			xaXCKa6F3iY = e.GetPosition(uIElement);
			uIElement.CaptureMouse();
		}
	}

	private void umtCKGvBVGv(object sender, MouseButtonEventArgs e)
	{
		if (sender is UIElement uIElement)
		{
			QonCKKVUVKg = false;
			uIElement.ReleaseMouseCapture();
		}
	}

	private void uKoCKhI0lcD(object sender, MouseEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (QonCKKVUVKg && sender is UIElement relativeTo)
		{
			Point position = e.GetPosition(relativeTo);
			ref Point reference = ref ttaCKg0gbPa;
			reference.X += position.X - xaXCKa6F3iY.X;
			ref Point reference2 = ref ttaCKg0gbPa;
			reference2.Y += position.Y - xaXCKa6F3iY.Y;
			xaXCKa6F3iY = position;
			PoNCKTAFBUs();
		}
	}

	private void pNpCKwipS3Q(object sender, RoutedEventArgs e)
	{
		Ui7CKcn6gGY();
		PoNCKTAFBUs();
	}

	private void ieZCKQlLxcK(object sender, TextChangedEventArgs e)
	{
		Ui7CKcn6gGY();
		PoNCKTAFBUs();
	}

	private void AaCCK6wrAjV(object sender, SizeChangedEventArgs e)
	{
		PPxCKfsOWqg();
	}

	private void Rc1CKrg3ZOI(object sender, MouseWheelEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (InteractivePlanCanvas != null)
		{
			UIElement relativeTo = sender as UIElement;
			Point position = e.GetPosition(relativeTo);
			double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
			CanvasScaleTransform.ScaleX *= num;
			CanvasScaleTransform.ScaleY *= num;
			okECKFRWZML.X = (okECKFRWZML.X - position.X) * num + position.X;
			okECKFRWZML.Y = (okECKFRWZML.Y - position.Y) * num + position.Y;
			PPxCKfsOWqg();
		}
	}

	private void IFECKXG4xL7(object sender, MouseButtonEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		ihnCKkjX618 = true;
		VakCKoCLf2o = e.GetPosition(this);
		(sender as Border)?.CaptureMouse();
		Cursor = Cursors.Hand;
		Point position = e.GetPosition((IInputElement)InteractivePlanCanvas);
		asRCKSUVQZf(position);
	}

	private void UtkCK0g5K5N(object sender, MouseButtonEventArgs e)
	{
		if (ihnCKkjX618)
		{
			ihnCKkjX618 = false;
			(sender as Border)?.ReleaseMouseCapture();
			Cursor = Cursors.Arrow;
		}
	}

	private void fFYCK2XXpb4(object sender, MouseEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (ihnCKkjX618)
		{
			Point position = e.GetPosition(this);
			double num = position.X - VakCKoCLf2o.X;
			double num2 = position.Y - VakCKoCLf2o.Y;
			okECKFRWZML.X += num;
			okECKFRWZML.Y += num2;
			VakCKoCLf2o = position;
		}
	}

	private void PPxCKfsOWqg()
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		if (InteractivePlanCanvas == null || SmkCK5sFC8x.Model == null || SmkCK5sFC8x.Model.Foundations == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)InteractivePlanCanvas).Children.Clear();
		if (SmkCK5sFC8x.Model.Foundations.Count == 0)
		{
			return;
		}
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MinValue;
		foreach (MongDonFoundationItem foundation in SmkCK5sFC8x.Model.Foundations)
		{
			num = Math.Min(num, foundation.CenterX - foundation.Width / 2.0);
			num3 = Math.Max(num3, foundation.CenterX + foundation.Width / 2.0);
			num2 = Math.Min(num2, foundation.CenterY - foundation.Length / 2.0);
			num4 = Math.Max(num4, foundation.CenterY + foundation.Length / 2.0);
		}
		double num5 = num3 - num;
		double num6 = num4 - num2;
		if (!(num5 > 0.0))
		{
			num5 = 1000.0;
		}
		if (!(num6 > 0.0))
		{
			num6 = 1000.0;
		}
		Border border = ((FrameworkElement)InteractivePlanCanvas).Parent as Border;
		double num7 = ((border != null && !(border.ActualWidth <= 0.0)) ? border.ActualWidth : 800.0);
		double num8 = ((border == null || border.ActualHeight <= 0.0) ? 600.0 : border.ActualHeight);
		if (CanvasScaleTransform.ScaleX == 1.0 && okECKFRWZML.X == 0.0)
		{
			double val = (num7 - 100.0) / num5;
			double val2 = (num8 - 100.0) / num6;
			double num9 = Math.Min(val, val2);
			CanvasScaleTransform.ScaleX = num9;
			CanvasScaleTransform.ScaleY = num9;
			okECKFRWZML.X = num7 / 2.0 - (num + num3) / 2.0 * num9;
			okECKFRWZML.Y = num8 / 2.0 + (num2 + num4) / 2.0 * num9;
		}
		Brush brush = (Brush)FindResource("TextPrimaryBrush");
		Brush orangeRed = Brushes.OrangeRed;
		Brush fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		BxeCKITFwIn();
		foreach (MongDonFoundationItem foundation2 in SmkCK5sFC8x.Model.Foundations)
		{
			double width = foundation2.Width;
			double length = foundation2.Length;
			double num10 = width / 2.0;
			double num11 = length / 2.0;
			Point val3 = new Point(0.0 - num10, num11);
			Point val4 = new Point(num10, num11);
			Point val5 = new Point(0.0 - num10, 0.0 - num11);
			Point val6 = new Point(num10, 0.0 - num11);
			Polygon polygon = new Polygon();
			polygon.Points.Add(new Point(foundation2.CenterX + val3.X, 0.0 - (foundation2.CenterY + val3.Y)));
			polygon.Points.Add(new Point(foundation2.CenterX + val4.X, 0.0 - (foundation2.CenterY + val4.Y)));
			polygon.Points.Add(new Point(foundation2.CenterX + val6.X, 0.0 - (foundation2.CenterY + val6.Y)));
			polygon.Points.Add(new Point(foundation2.CenterX + val5.X, 0.0 - (foundation2.CenterY + val5.Y)));
			polygon.Stroke = brush;
			polygon.StrokeThickness = 2.0 / CanvasScaleTransform.ScaleX;
			polygon.Fill = fill;
			polygon.Tag = foundation2;
			if (foundation2.Rotation != 0.0)
			{
				RotateTransform renderTransform = new RotateTransform((0.0 - foundation2.Rotation) * 180.0 / Math.PI, foundation2.CenterX, 0.0 - foundation2.CenterY);
				polygon.RenderTransform = renderTransform;
			}
			((System.Windows.Controls.Panel)InteractivePlanCanvas).Children.Add(polygon);
			if (foundation2.IsEccentricLeft)
			{
				CoPCKyRxJFf(polygon, 3, 0, orangeRed);
			}
			if (foundation2.IsEccentricRight)
			{
				CoPCKyRxJFf(polygon, 1, 2, orangeRed);
			}
			if (foundation2.IsEccentricTop)
			{
				CoPCKyRxJFf(polygon, 0, 1, orangeRed);
			}
			if (foundation2.IsEccentricBottom)
			{
				CoPCKyRxJFf(polygon, 2, 3, orangeRed);
			}
			TextBlock textBlock = new TextBlock
			{
				Text = foundation2.Name,
				Foreground = brush,
				FontSize = 14.0 / CanvasScaleTransform.ScaleX,
				FontWeight = FontWeights.Bold
			};
			Canvas.SetLeft(textBlock, foundation2.CenterX - 15.0 / CanvasScaleTransform.ScaleX);
			Canvas.SetTop(textBlock, 0.0 - foundation2.CenterY - 10.0 / CanvasScaleTransform.ScaleY);
			if (foundation2.Rotation != 0.0)
			{
				textBlock.RenderTransform = new RotateTransform((0.0 - foundation2.Rotation) * 180.0 / Math.PI, 15.0 / CanvasScaleTransform.ScaleX, 10.0 / CanvasScaleTransform.ScaleY);
			}
			((System.Windows.Controls.Panel)InteractivePlanCanvas).Children.Add(textBlock);
		}
	}

	private void BxeCKITFwIn()
	{
		if (v28CKAscfZA == null)
		{
			v28CKAscfZA = new List<rGLtqFRjxbk7bwTDWDQc>();
			if (SmkCK5sFC8x.Doc != null)
			{
				foreach (Autodesk.Revit.DB.Grid item in new FilteredElementCollector(SmkCK5sFC8x.Doc).OfClass(typeof(Autodesk.Revit.DB.Grid)).Cast<Autodesk.Revit.DB.Grid>().ToList())
				{
					Autodesk.Revit.DB.Line line = item.Curve as Autodesk.Revit.DB.Line;
					if (line != null)
					{
						v28CKAscfZA.Add(new rGLtqFRjxbk7bwTDWDQc
						{
							Name = item.Name,
							X1 = UnitUtils.ConvertFromInternalUnits(line.GetEndPoint(0).X, UnitTypeId.Millimeters),
							Y1 = UnitUtils.ConvertFromInternalUnits(line.GetEndPoint(0).Y, UnitTypeId.Millimeters),
							X2 = UnitUtils.ConvertFromInternalUnits(line.GetEndPoint(1).X, UnitTypeId.Millimeters),
							Y2 = UnitUtils.ConvertFromInternalUnits(line.GetEndPoint(1).Y, UnitTypeId.Millimeters)
						});
					}
				}
			}
		}
		foreach (rGLtqFRjxbk7bwTDWDQc item2 in v28CKAscfZA)
		{
			System.Windows.Shapes.Line line2 = new System.Windows.Shapes.Line();
			line2.X1 = item2.X1;
			line2.Y1 = 0.0 - item2.Y1;
			line2.X2 = item2.X2;
			line2.Y2 = 0.0 - item2.Y2;
			line2.Stroke = Brushes.Gray;
			line2.StrokeThickness = 1.0 / CanvasScaleTransform.ScaleX;
			line2.StrokeDashArray = new DoubleCollection(new double[4] { 10.0, 5.0, 2.0, 5.0 });
			System.Windows.Shapes.Line element = line2;
			((System.Windows.Controls.Panel)InteractivePlanCanvas).Children.Add(element);
			TextBlock element2 = new TextBlock
			{
				Text = item2.Name,
				Foreground = Brushes.Gray,
				FontSize = 14.0 / CanvasScaleTransform.ScaleX,
				Background = Brushes.Transparent
			};
			Canvas.SetLeft(element2, item2.X1);
			Canvas.SetTop(element2, 0.0 - item2.Y1);
			((System.Windows.Controls.Panel)InteractivePlanCanvas).Children.Add(element2);
			TextBlock element3 = new TextBlock
			{
				Text = item2.Name,
				Foreground = Brushes.Gray,
				FontSize = 14.0 / CanvasScaleTransform.ScaleX,
				Background = Brushes.Transparent
			};
			Canvas.SetLeft(element3, item2.X2);
			Canvas.SetTop(element3, 0.0 - item2.Y2);
			((System.Windows.Controls.Panel)InteractivePlanCanvas).Children.Add(element3);
		}
	}

	private void CoPCKyRxJFf(Polygon polygon_0, int int_0, int int_1, Brush brush_0)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
		Point val = polygon_0.Points[int_0];
		line.X1 = val.X;
		val = polygon_0.Points[int_0];
		line.Y1 = val.Y;
		val = polygon_0.Points[int_1];
		line.X2 = val.X;
		val = polygon_0.Points[int_1];
		line.Y2 = val.Y;
		line.Stroke = brush_0;
		line.StrokeThickness = 6.0 / CanvasScaleTransform.ScaleX;
		line.RenderTransform = polygon_0.RenderTransform;
		System.Windows.Shapes.Line element = line;
		((System.Windows.Controls.Panel)InteractivePlanCanvas).Children.Add(element);
	}

	private void asRCKSUVQZf(Point point_6)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		double num = 20.0 / CanvasScaleTransform.ScaleX;
		foreach (object child in ((System.Windows.Controls.Panel)InteractivePlanCanvas).Children)
		{
			if (child is Polygon { Tag: MongDonFoundationItem tag } polygon)
			{
				Point point_7 = point_6;
				if (polygon.RenderTransform is RotateTransform { Inverse: { } inverse })
				{
					point_7 = inverse.Transform(point_6);
				}
				Point point_8 = polygon.Points[0];
				Point val = polygon.Points[1];
				Point point_9 = polygon.Points[2];
				Point val2 = polygon.Points[3];
				if (!(pVXCKW8eiTg(point_7, point_8, val2) >= num))
				{
					tag.IsEccentricLeft = !tag.IsEccentricLeft;
					PPxCKfsOWqg();
					break;
				}
				if (!(pVXCKW8eiTg(point_7, val, point_9) >= num))
				{
					tag.IsEccentricRight = !tag.IsEccentricRight;
					PPxCKfsOWqg();
					break;
				}
				if (!(pVXCKW8eiTg(point_7, point_8, val) >= num))
				{
					tag.IsEccentricTop = !tag.IsEccentricTop;
					PPxCKfsOWqg();
					break;
				}
				if (!(pVXCKW8eiTg(point_7, val2, point_9) >= num))
				{
					tag.IsEccentricBottom = !tag.IsEccentricBottom;
					PPxCKfsOWqg();
					break;
				}
			}
		}
	}

	private double pVXCKW8eiTg(Point point_6, Point point_7, Point point_8)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Pow(point_7.X - point_8.X, 2.0) + Math.Pow(point_7.Y - point_8.Y, 2.0);
		if (num != 0.0)
		{
			double num2 = Math.Max(0.0, Math.Min(1.0, ((point_6.X - point_7.X) * (point_8.X - point_7.X) + (point_6.Y - point_7.Y) * (point_8.Y - point_7.Y)) / num));
			Point val = new Point(point_7.X + num2 * (point_8.X - point_7.X), point_7.Y + num2 * (point_8.Y - point_7.Y));
			return Math.Sqrt(Math.Pow(point_6.X - val.X, 2.0) + Math.Pow(point_6.Y - val.Y, 2.0));
		}
		return Math.Sqrt(Math.Pow(point_6.X - point_7.X, 2.0) + Math.Pow(point_6.Y - point_7.Y, 2.0));
	}


	[CompilerGenerated]
	private void QiNCK8pOHpe()
	{
		Ui7CKcn6gGY();
		PoNCKTAFBUs();
		PPxCKfsOWqg();
	}

	internal static bool dPVggPwdFNQV2njeFN7F()
	{
		return Se2I9VwdAxeUiND2S0Kf == null;
	}
}
