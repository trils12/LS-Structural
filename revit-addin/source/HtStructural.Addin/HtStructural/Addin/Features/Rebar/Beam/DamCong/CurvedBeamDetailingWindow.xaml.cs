using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using HtStructural.Addin.UI.Core;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Beam.DamCong;

public partial class CurvedBeamDetailingWindow : BaseWindow, IComponentConnector
{
	private readonly CurvedBeamDetailingViewModel cmqexO4NBwo;

	private Point OAqexqpqlEi;

	private bool sqHexg4AIg6;

	private bool CMLexawkXtp;

	private bool S4kexE6YQ5E;

	private static object O1QirOQ9dMDtq29xBJFR;

	public CurvedBeamDetailingWindow(CurvedBeamDetailingViewModel curvedBeamDetailingViewModel_1)
	{
		InitializeComponent();
		cmqexO4NBwo = curvedBeamDetailingViewModel_1;
		DataContext = curvedBeamDetailingViewModel_1;
		curvedBeamDetailingViewModel_1.RequestClose += Dkfex2RIg7L;
		curvedBeamDetailingViewModel_1.PropertyChanged += qkHexfVYKi4;
		Loaded += CPKexIiTOQs;
		SizeChanged += pWaexyOgEsx;
	}

	private void Dkfex2RIg7L()
	{
		try
		{
			DialogResult = true;
			Close();
		}
		catch
		{
			Close();
		}
	}

	private void qkHexfVYKi4(object sender, PropertyChangedEventArgs e)
	{
		yZ6exukNdfI();
	}

	private void CPKexIiTOQs(object sender, RoutedEventArgs e)
	{
		CMLexawkXtp = false;
		yZ6exukNdfI();
	}

	private void pWaexyOgEsx(object sender, SizeChangedEventArgs e)
	{
		yZ6exukNdfI();
	}

	private void GbFexSv5vgh(object sender, MouseWheelEventArgs e)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		ScaleTransform canvasScaleTransform = CanvasScaleTransform;
		TranslateTransform wyGexKtKRLR = WyGexKtKRLR;
		double num = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
		double num2 = canvasScaleTransform.ScaleX * num;
		if (num2 >= 0.05 && num2 <= 200.0)
		{
			Point position = e.GetPosition((UIElement)sender);
			double num3 = (position.X - wyGexKtKRLR.X) / canvasScaleTransform.ScaleX;
			double num4 = (position.Y - wyGexKtKRLR.Y) / canvasScaleTransform.ScaleY;
			canvasScaleTransform.ScaleX = num2;
			canvasScaleTransform.ScaleY = num2;
			wyGexKtKRLR.X = position.X - num3 * num2;
			wyGexKtKRLR.Y = position.Y - num4 * num2;
		}
	}

	private void jPAexWNJA4m(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		sqHexg4AIg6 = true;
		OAqexqpqlEi = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
	}

	private void JOXex83goQT(object sender, MouseButtonEventArgs e)
	{
		sqHexg4AIg6 = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void b0Wex5gF8y6(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (sqHexg4AIg6)
		{
			Point position = e.GetPosition((UIElement)sender);
			Vector val = position - OAqexqpqlEi;
			WyGexKtKRLR.X += val.X;
			WyGexKtKRLR.Y += val.Y;
			OAqexqpqlEi = position;
		}
	}

	private void yZ6exukNdfI()
	{
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Clear();
		CurvedBeamModel model = cmqexO4NBwo.Model;
		if (model == null)
		{
			return;
		}
		List<Curve> orientedCurves = model.OrientedCurves;
		if (orientedCurves == null || orientedCurves.Count == 0)
		{
			return;
		}
		List<XYZ> list = new List<XYZ>();
		foreach (Curve item in orientedCurves)
		{
			int num = 20;
			for (int i = 0; i <= num; i++)
			{
				double parameter = (double)i / (double)num;
				list.Add(item.Evaluate(parameter, normalized: true));
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		double num2 = list.Min((XYZ p) => p.X);
		double num3 = list.Max((XYZ p) => p.X);
		double num4 = list.Min((XYZ p) => p.Y);
		double num5 = list.Max((XYZ p) => p.Y);
		XYZ ouGRz22sw5D = new XYZ((num2 + num3) / 2.0, (num4 + num5) / 2.0, 0.0);
		double actualWidth = ((FrameworkElement)PreviewCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)PreviewCanvas).ActualHeight;
		if (!CMLexawkXtp && actualWidth > 10.0 && actualHeight > 10.0)
		{
			double num6 = num3 - num2;
			double num7 = num5 - num4;
			double num8 = Math.Min((actualWidth - 80.0) / ((num6 <= 0.0001) ? 1.0 : num6), (actualHeight - 80.0) / ((num7 <= 0.0001) ? 1.0 : num7));
			CanvasScaleTransform.ScaleX = num8;
			CanvasScaleTransform.ScaleY = num8;
			WyGexKtKRLR.X = actualWidth / 2.0;
			WyGexKtKRLR.Y = actualHeight / 2.0;
			CMLexawkXtp = true;
		}
		double num9 = model.Width / 304.8;
		double double_ = model.Height / 304.8;
		double double_2 = 0.0;
		try
		{
			new CurvedBeamRebarCreator(model.BeamElement.Document).HDuemCU7ora(model, num9, double_, out var _, out double_2);
		}
		catch
		{
		}
		List<XYZ> list2 = new List<XYZ>();
		List<XYZ> list3 = new List<XYZ>();
		foreach (Curve item2 in orientedCurves)
		{
			int num10 = 20;
			for (int num11 = 0; num11 <= num10; num11++)
			{
				double parameter2 = (double)num11 / (double)num10;
				XYZ xYZ = item2.Evaluate(parameter2, normalized: true);
				XYZ xYZ2 = item2.ComputeDerivatives(parameter2, normalized: true).BasisX.Normalize().CrossProduct(XYZ.BasisZ).Normalize();
				XYZ xYZ3 = xYZ + double_2 * xYZ2;
				list2.Add(xYZ3 + num9 / 2.0 * xYZ2);
				list3.Add(xYZ3 - num9 / 2.0 * xYZ2);
			}
		}
		if (list2.Count > 0 && list3.Count > 0)
		{
			Polygon polygon = new Polygon();
			polygon.Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, 150, 0, 150));
			polygon.Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(180, 80, 180));
			polygon.StrokeThickness = 1.5 / CanvasScaleTransform.ScaleX;
			foreach (XYZ item3 in list2)
			{
				polygon.Points.Add(AWyex71MLYR(item3));
			}
			for (int num12 = list3.Count - 1; num12 >= 0; num12--)
			{
				polygon.Points.Add(AWyex71MLYR(list3[num12]));
			}
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(polygon);
		}
		Polyline polyline = new Polyline();
		polyline.Stroke = Brushes.Gray;
		polyline.StrokeThickness = 1.0 / CanvasScaleTransform.ScaleX;
		polyline.StrokeDashArray = new DoubleCollection { 4.0, 4.0 };
		foreach (XYZ item4 in list)
		{
			polyline.Points.Add(AWyex71MLYR(item4));
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(polyline);
		double num13 = cmqexO4NBwo.Cover / 304.8;
		double num14 = 10.0 / 381.0;
		try
		{
			num14 = E2Qex1fOJfE(cmqexO4NBwo.StirrupDiameter) / 304.8;
		}
		catch
		{
		}
		double num15 = ((!cmqexO4NBwo.InvertVector) ? 1.0 : (-1.0));
		int topCount = cmqexO4NBwo.TopCount;
		if (topCount > 0)
		{
			double num16 = E2Qex1fOJfE(cmqexO4NBwo.TopDiameter) / 304.8;
			double num17 = num9 / 2.0 - num13 - num14 - num16 / 2.0;
			if (!(num17 >= 0.0))
			{
				num17 = 0.0;
			}
			for (int num18 = 0; num18 < topCount; num18++)
			{
				double num19 = ((topCount != 1) ? (0.0 - num17 + (double)num18 * (2.0 * num17) / (double)(topCount - 1)) : 0.0);
				double num20 = (double_2 + num19) * num15;
				Polyline polyline2 = new Polyline();
				polyline2.Stroke = Brushes.Cyan;
				polyline2.StrokeThickness = 2.0 / CanvasScaleTransform.ScaleX;
				foreach (Curve item5 in orientedCurves)
				{
					int num21 = 20;
					for (int num22 = 0; num22 <= num21; num22++)
					{
						double parameter3 = (double)num22 / (double)num21;
						XYZ xYZ4 = item5.Evaluate(parameter3, normalized: true);
						XYZ xYZ5 = item5.ComputeDerivatives(parameter3, normalized: true).BasisX.Normalize().CrossProduct(XYZ.BasisZ).Normalize();
						XYZ xyz_ = xYZ4 + num20 * xYZ5;
						polyline2.Points.Add(AWyex71MLYR(xyz_));
					}
				}
				((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(polyline2);
			}
		}
		int bottomCount = cmqexO4NBwo.BottomCount;
		if (bottomCount > 0)
		{
			double num23 = E2Qex1fOJfE(cmqexO4NBwo.BottomDiameter) / 304.8;
			double num24 = num9 / 2.0 - num13 - num14 - num23 / 2.0;
			if (!(num24 >= 0.0))
			{
				num24 = 0.0;
			}
			for (int num25 = 0; num25 < bottomCount; num25++)
			{
				double num26 = ((bottomCount != 1) ? (0.0 - num24 + (double)num25 * (2.0 * num24) / (double)(bottomCount - 1)) : 0.0);
				double num27 = (double_2 + num26) * num15;
				Polyline polyline3 = new Polyline();
				polyline3.Stroke = Brushes.Tomato;
				polyline3.StrokeThickness = 2.0 / CanvasScaleTransform.ScaleX;
				foreach (Curve item6 in orientedCurves)
				{
					int num28 = 20;
					for (int num29 = 0; num29 <= num28; num29++)
					{
						double parameter4 = (double)num29 / (double)num28;
						XYZ xYZ6 = item6.Evaluate(parameter4, normalized: true);
						XYZ xYZ7 = item6.ComputeDerivatives(parameter4, normalized: true).BasisX.Normalize().CrossProduct(XYZ.BasisZ).Normalize();
						XYZ xyz_2 = xYZ6 + num27 * xYZ7;
						polyline3.Points.Add(AWyex71MLYR(xyz_2));
					}
				}
				((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(polyline3);
			}
		}
		if (cmqexO4NBwo.CreateSideBars && cmqexO4NBwo.SideCount > 0)
		{
			double num30 = E2Qex1fOJfE(cmqexO4NBwo.SideDiameter) / 304.8;
			double num31 = num9 / 2.0 - num13 - num14 - num30 / 2.0;
			if (num31 < 0.0)
			{
				num31 = 0.0;
			}
			double[] array = new double[2]
			{
				0.0 - num31,
				num31
			};
			foreach (double num33 in array)
			{
				double num34 = (double_2 + num33) * num15;
				Polyline polyline4 = new Polyline();
				polyline4.Stroke = Brushes.ForestGreen;
				polyline4.StrokeThickness = 1.5 / CanvasScaleTransform.ScaleX;
				foreach (Curve item7 in orientedCurves)
				{
					int num35 = 20;
					for (int num36 = 0; num36 <= num35; num36++)
					{
						double parameter5 = (double)num36 / (double)num35;
						XYZ xYZ8 = item7.Evaluate(parameter5, normalized: true);
						XYZ xYZ9 = item7.ComputeDerivatives(parameter5, normalized: true).BasisX.Normalize().CrossProduct(XYZ.BasisZ).Normalize();
						XYZ xyz_3 = xYZ8 + num34 * xYZ9;
						polyline4.Points.Add(AWyex71MLYR(xyz_3));
					}
				}
				((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(polyline4);
			}
		}
		if (cmqexO4NBwo.CreateTopExtraBars && cmqexO4NBwo.TopExtraCount > 0)
		{
			double num37 = E2Qex1fOJfE(cmqexO4NBwo.TopExtraDiameter) / 304.8;
			double num38 = num9 / 2.0 - num13 - num14 - num37 / 2.0;
			if (!(num38 >= 0.0))
			{
				num38 = 0.0;
			}
			double num39 = cmqexO4NBwo.TopExtraLengthFactor / 100.0;
			if (cmqexO4NBwo.UseCustomTopExtraLength)
			{
				double length = cmqexO4NBwo.Length;
				num39 = ((length <= 0.0001) ? 0.0 : (cmqexO4NBwo.CustomTopExtraLength / length));
			}
			if (!(num39 <= 0.5))
			{
				num39 = 0.5;
			}
			int topExtraCount = cmqexO4NBwo.TopExtraCount;
			for (int num40 = 0; num40 < topExtraCount; num40++)
			{
				double num41 = ((topExtraCount != 1) ? (0.0 - num38 + (double)num40 * (2.0 * num38) / (double)(topExtraCount - 1)) : 0.0);
				double num42 = (double_2 + num41) * num15;
				Polyline polyline5 = new Polyline();
				polyline5.Stroke = Brushes.Orange;
				polyline5.StrokeThickness = 2.0 / CanvasScaleTransform.ScaleX;
				Polyline polyline6 = new Polyline();
				polyline6.Stroke = Brushes.Orange;
				polyline6.StrokeThickness = 2.0 / CanvasScaleTransform.ScaleX;
				foreach (Curve item8 in orientedCurves)
				{
					int num43 = 20;
					for (int num44 = 0; num44 <= num43; num44++)
					{
						double num45 = (double)num44 / (double)num43;
						XYZ xYZ10 = item8.Evaluate(num45, normalized: true);
						XYZ xYZ11 = item8.ComputeDerivatives(num45, normalized: true).BasisX.Normalize().CrossProduct(XYZ.BasisZ).Normalize();
						Point value = AWyex71MLYR(xYZ10 + num42 * xYZ11);
						if (!(num45 > num39))
						{
							polyline5.Points.Add(value);
						}
						if (!(num45 < 1.0 - num39))
						{
							polyline6.Points.Add(value);
						}

					}
				}
				if (polyline5.Points.Count > 1)
				{
					((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(polyline5);
				}
				if (polyline6.Points.Count > 1)
				{
					((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(polyline6);
				}
			}
		}
		int num46 = 15;
		double num47 = num9 / 2.0 - num13;
		for (int num48 = 0; num48 <= num46; num48++)
		{
			foreach (Curve item9 in orientedCurves)
			{
				double parameter6 = (double)num48 / (double)num46;
				XYZ xYZ12 = item9.Evaluate(parameter6, normalized: true);
				XYZ xYZ13 = item9.ComputeDerivatives(parameter6, normalized: true).BasisX.Normalize().CrossProduct(XYZ.BasisZ).Normalize();
				XYZ xYZ14 = xYZ12 + double_2 * num15 * xYZ13;
				XYZ xyz_4 = xYZ14 - num47 * xYZ13;
				XYZ xyz_5 = xYZ14 + num47 * xYZ13;
				System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
				Point val = AWyex71MLYR(xyz_4);
				line.X1 = val.X;
				val = AWyex71MLYR(xyz_4);
				line.Y1 = val.Y;
				val = AWyex71MLYR(xyz_5);
				line.X2 = val.X;
				val = AWyex71MLYR(xyz_5);
				line.Y2 = val.Y;
				line.Stroke = Brushes.Magenta;
				line.StrokeThickness = 1.0 / CanvasScaleTransform.ScaleX;
				((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(line);
			}
		}
	
		Point AWyex71MLYR(XYZ xYZ15)
						{
							//IL_0025: Unknown result type (might be due to invalid IL or missing references)
							return new Point(xYZ15.X - ouGRz22sw5D.X, 0.0 - (xYZ15.Y - ouGRz22sw5D.Y));
						}
	}

	private double E2Qex1fOJfE(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return 16.0;
		}
		if (double.TryParse(string_0.Replace("D", "").Replace("T", "").Replace("Φ", "")
			.Replace("d", "")
			.Trim(), out var result))
		{
			return result;
		}
		return 16.0;
	}


	internal static bool xNF8jGQ9pTX2w1u4wAwM()
	{
		return O1QirOQ9dMDtq29xBJFR == null;
	}
}
