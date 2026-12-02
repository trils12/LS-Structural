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
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.StripModeling;

public partial class StripModelingWindow : BaseWindow, IComponentConnector
{
	private class nG5TUWvKyTiSIgxj2mxa
	{
		[CompilerGenerated]
		private double nhTvKSI7f5s;

		[CompilerGenerated]
		private double MttvKWe8E0d;

		[CompilerGenerated]
		private double kxvvK81c73h;

		[CompilerGenerated]
		private bool ng0vK5EoXUG;

		private static object GsYJDGIeHBFE3yb5LOO1;

		public double Coord
		{
			[CompilerGenerated]
			get
			{
				return nhTvKSI7f5s;
			}
			[CompilerGenerated]
			set
			{
				nhTvKSI7f5s = value;
			}
		}

		public double WLeft
		{
			[CompilerGenerated]
			get
			{
				return MttvKWe8E0d;
			}
			[CompilerGenerated]
			set
			{
				MttvKWe8E0d = value;
			}
		}

		public double WRight
		{
			[CompilerGenerated]
			get
			{
				return kxvvK81c73h;
			}
			[CompilerGenerated]
			set
			{
				kxvvK81c73h = value;
			}
		}

		public bool IsGrid
		{
			[CompilerGenerated]
			get
			{
				return ng0vK5EoXUG;
			}
			[CompilerGenerated]
			set
			{
				ng0vK5EoXUG = value;
			}
		}

		internal static bool YUH9Y9IeU8yFMg7bKd7m()
		{
			return GsYJDGIeHBFE3yb5LOO1 == null;
		}
	}

	private StripModelingViewModel HvDmSaLjcQI;

	private double NdEmSKQaIGc = 1.0;

	private double NpkmSEklg2m;

	private double s4RmS4FClxC;

	private bool CQEmSoB6GDU;

	private Point NdQmSkjJw8h;

	private bool eh3mSAtbyxl;

	private System.Windows.Point? fK8mSFH5rYD;

	private double kG0mSYQC4RH;

	private double TIcmSdj3ri7;

	private double bq5mSptNrpJ;

	private double oeWmStnHOaP;

	private bool Ht1mSz4jk83;

	private Func<double, double> yo5mWV56OHd;

	private Func<double, double> s1mmWnCN7vM;

	private Func<double, double> GD0mWsg6Dim;

	private Func<double, double> XjYmWHV2rjQ;

	private bool PIEmWUIJ0rZ;

	internal static object byXG316Gnrae3hmQxsck;

	public StripModelingWindow(StripModelingViewModel stripModelingViewModel_1)
	{
		InitializeComponent();
		HvDmSaLjcQI = stripModelingViewModel_1;
		DataContext = HvDmSaLjcQI;
		HvDmSaLjcQI.qa2myoAJjsg = acNmSDk7ewl;
		HvDmSaLjcQI.qnOmykZVB6w = (System.Windows.Point? nullable_1, System.Windows.Point? nullable_2) =>
		{
			zpAmS2OEKdQ(nullable_1, nullable_2);
		};
	}

	private void vbumSZ1r54t(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void YV5mSPgEBU8(object sender, RoutedEventArgs e)
	{
		HvDmSaLjcQI.KtBmyHA23Qh();
	}

	private void Gi9mSRpfDAj(object sender, RoutedEventArgs e)
	{
		eh3mSAtbyxl = true;
		fK8mSFH5rYD = null;
		((FrameworkElement)StripCanvas).Cursor = Cursors.Cross;
	}

	private void epCmSJXol68(object sender, RoutedEventArgs e)
	{
		eh3mSAtbyxl = false;
		fK8mSFH5rYD = null;
		((FrameworkElement)StripCanvas).Cursor = Cursors.Arrow;
		acNmSDk7ewl();
	}

	public void acNmSDk7ewl()
	{
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		if (StripCanvas == null)
		{
			return;
		}
		((Panel)StripCanvas).Children.Clear();
		if (HvDmSaLjcQI.BeamGeometries.Count <= 0 && HvDmSaLjcQI.ColumnGeometries.Count <= 0 && HvDmSaLjcQI.SlabGeometries.Count <= 0 && HvDmSaLjcQI.DrawnStrips.Count <= 0)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)StripCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)StripCanvas).ActualHeight;
		if (actualWidth < 50.0 || actualHeight < 50.0)
		{
			return;
		}
		List<double> list = new List<double>();
		List<double> list2 = new List<double>();
		foreach (EtabsBeamGeometry beamGeometry in HvDmSaLjcQI.BeamGeometries)
		{
			list.Add(beamGeometry.StartX);
			list.Add(beamGeometry.EndX);
			list2.Add(beamGeometry.StartY);
			list2.Add(beamGeometry.EndY);
		}
		foreach (EtabsColumnGeometry columnGeometry in HvDmSaLjcQI.ColumnGeometries)
		{
			list.Add(columnGeometry.CenterX);
			list2.Add(columnGeometry.CenterY);
		}
		foreach (EtabsSlabGeometry slabGeometry in HvDmSaLjcQI.SlabGeometries)
		{
			foreach (var boundaryPoint in slabGeometry.BoundaryPoints)
			{
				list.Add(boundaryPoint.X);
				list2.Add(boundaryPoint.Y);
			}
		}
		foreach (StripModelingData drawnStrip in HvDmSaLjcQI.DrawnStrips)
		{
			list.Add(drawnStrip.StartX);
			list.Add(drawnStrip.EndX);
			list2.Add(drawnStrip.StartY);
			list2.Add(drawnStrip.EndY);
		}
		if (!list.Any())
		{
			return;
		}
		double UvEvKaoNCn7 = list.Min();
		double num = list.Max();
		double num2 = list2.Min();
		double r56vK4qVctF = list2.Max();
		double num3 = num - UvEvKaoNCn7;
		double num4 = r56vK4qVctF - num2;
		if (num3 < 0.001)
		{
			num3 = 1.0;
		}
		if (!(num4 >= 0.001))
		{
			num4 = 1.0;
		}
		if (!Ht1mSz4jk83)
		{
			kG0mSYQC4RH = UvEvKaoNCn7;
			bq5mSptNrpJ = num;
			TIcmSdj3ri7 = num2;
			oeWmStnHOaP = r56vK4qVctF;
			NpkmSEklg2m = 0.0;
			s4RmS4FClxC = 0.0;
			NdEmSKQaIGc = 1.0;
			Ht1mSz4jk83 = true;
		}
		double wgOvKgm5QGq = 80.0;
		double num5 = 40.0;
		double VHXvKEApuHr = 60.0;
		double num6 = 40.0;
		double num7 = actualWidth - wgOvKgm5QGq - num5;
		double num8 = actualHeight - VHXvKEApuHr - num6;
		if (!(num7 >= 50.0) || !(num8 >= 50.0))
		{
			return;
		}
		double d4dvKKn8eSC = Math.Min(num7 / num3, num8 / num4);
		yo5mWV56OHd = (double x) => NpkmSEklg2m + (wgOvKgm5QGq + (x - UvEvKaoNCn7) * d4dvKKn8eSC) * NdEmSKQaIGc;
		s1mmWnCN7vM = (double y) => s4RmS4FClxC + (VHXvKEApuHr + (r56vK4qVctF - y) * d4dvKKn8eSC) * NdEmSKQaIGc;
		GD0mWsg6Dim = (double sx) => (sx / NdEmSKQaIGc - NpkmSEklg2m / NdEmSKQaIGc - wgOvKgm5QGq) / d4dvKKn8eSC + UvEvKaoNCn7;
		XjYmWHV2rjQ = (double sy) => r56vK4qVctF - (sy / NdEmSKQaIGc - s4RmS4FClxC / NdEmSKQaIGc - VHXvKEApuHr) / d4dvKKn8eSC;
		double double_ = Math.Max(num3, num4) * 0.01 + 0.01;
		List<double> list3 = ((HvDmSaLjcQI.GridXs != null && HvDmSaLjcQI.GridXs.Count > 0) ? HvDmSaLjcQI.GridXs : UGOmSvUSbBP(list, double_));
		List<double> list4 = ((HvDmSaLjcQI.GridYs != null && HvDmSaLjcQI.GridYs.Count > 0) ? HvDmSaLjcQI.GridYs : UGOmSvUSbBP(list2, double_));
		Color color = Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		Color color2 = Color.FromArgb(180, 200, 200, 200);
		double num9 = 14.0;
		if (HvDmSaLjcQI.ShowGrids)
		{
			for (int num10 = 0; num10 < list3.Count; num10++)
			{
				double arg = list3[num10];
				string text = ((HvDmSaLjcQI.GridXNames != null && num10 < HvDmSaLjcQI.GridXNames.Count) ? HvDmSaLjcQI.GridXNames[num10] : (num10 + 1).ToString());
				double num11 = yo5mWV56OHd(arg);
				double num12 = s1mmWnCN7vM(r56vK4qVctF) - 30.0;
				double double_2 = s1mmWnCN7vM(num2) + 20.0;
				double num13 = num12 - 55.0;
				vYbmS8KvI7G(num11, num13, num11, double_2, new SolidColorBrush(color), 0.5);
				Ellipse element = new Ellipse
				{
					Width = num9 * 2.0,
					Height = num9 * 2.0,
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element, num11 - num9);
				Canvas.SetTop(element, num13 - num9);
				((Panel)StripCanvas).Children.Add(element);
				AddText(num11, num13, text, 10.0, Colors.White, centerAlign: true);
			}
			var list5 = (from item in list4.Select((double val2, int idx2) => new
				{
					val = val2,
					idx = idx2
				})
				orderby item.val descending
				select item).ToList();
			int num14 = 0;
			foreach (var item in list5)
			{
				double val = item.val;
				int idx = item.idx;
				string text2 = ((HvDmSaLjcQI.GridYNames != null && idx < HvDmSaLjcQI.GridYNames.Count) ? HvDmSaLjcQI.GridYNames[idx] : ((char)(65 + num14)).ToString());
				num14++;
				double num15 = s1mmWnCN7vM(val);
				double num16 = yo5mWV56OHd(UvEvKaoNCn7) - 30.0;
				double double_3 = yo5mWV56OHd(num) + 20.0;
				double num17 = num16 - 50.0;
				vYbmS8KvI7G(num17, num15, double_3, num15, new SolidColorBrush(color), 0.5);
				Ellipse element2 = new Ellipse
				{
					Width = num9 * 2.0,
					Height = num9 * 2.0,
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element2, num17 - num9);
				Canvas.SetTop(element2, num15 - num9);
				((Panel)StripCanvas).Children.Add(element2);
				AddText(num17, num15, text2, 10.0, Colors.White, centerAlign: true);
			}
			if (list3.Count > 1)
			{
				double num18 = s1mmWnCN7vM(r56vK4qVctF) - 50.0;
				for (int num19 = 1; num19 < list3.Count; num19++)
				{
					double num20 = yo5mWV56OHd(list3[num19 - 1]);
					double num21 = yo5mWV56OHd(list3[num19]);
					double value = Math.Abs(list3[num19] - list3[num19 - 1]);
					if (Math.Abs(num21 - num20) >= 20.0)
					{
						vYbmS8KvI7G(num20, num18, num21, num18, new SolidColorBrush(color2), 0.8);
						vYbmS8KvI7G(num20, num18 - 4.0, num20, num18 + 4.0, new SolidColorBrush(color2), 0.8);
						vYbmS8KvI7G(num21, num18 - 4.0, num21, num18 + 4.0, new SolidColorBrush(color2), 0.8);
						AddText((num20 + num21) / 2.0, num18 - 12.0, $"{value:F2}m", 9.0, color2, centerAlign: true);
					}
				}
			}
			if (list4.Count > 1)
			{
				double num22 = yo5mWV56OHd(UvEvKaoNCn7) - 50.0;
				for (int num23 = 1; num23 < list4.Count; num23++)
				{
					double num24 = s1mmWnCN7vM(list4[num23 - 1]);
					double num25 = s1mmWnCN7vM(list4[num23]);
					double value2 = Math.Abs(list4[num23] - list4[num23 - 1]);
					if (Math.Abs(num24 - num25) >= 20.0)
					{
						vYbmS8KvI7G(num22, num25, num22, num24, new SolidColorBrush(color2), 0.8);
						vYbmS8KvI7G(num22 - 4.0, num24, num22 + 4.0, num24, new SolidColorBrush(color2), 0.8);
						vYbmS8KvI7G(num22 - 4.0, num25, num22 + 4.0, num25, new SolidColorBrush(color2), 0.8);
						AddText(num22 - 8.0, (num24 + num25) / 2.0, $"{value2:F2}m", 9.0, color2, centerAlign: true, 90.0);
					}
				}
			}
		}
		if (HvDmSaLjcQI.ShowSlabs)
		{
			SolidColorBrush fill = new SolidColorBrush(Color.FromArgb(25, 100, 200, byte.MaxValue));
			SolidColorBrush stroke = new SolidColorBrush(Color.FromArgb(80, 100, 200, byte.MaxValue));
			foreach (EtabsSlabGeometry slabGeometry2 in HvDmSaLjcQI.SlabGeometries)
			{
				if (slabGeometry2.BoundaryPoints.Count < 3)
				{
					continue;
				}
				Polygon polygon = new Polygon
				{
					Fill = fill,
					Stroke = stroke,
					StrokeThickness = 0.8
				};
				foreach (var boundaryPoint2 in slabGeometry2.BoundaryPoints)
				{
					polygon.Points.Add(new Point(yo5mWV56OHd(boundaryPoint2.X), s1mmWnCN7vM(boundaryPoint2.Y)));
				}
				((Panel)StripCanvas).Children.Add(polygon);
			}
		}
		if (HvDmSaLjcQI.ShowBeams)
		{
			SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 140, 0));
			foreach (EtabsBeamGeometry beamGeometry2 in HvDmSaLjcQI.BeamGeometries)
			{
				vYbmS8KvI7G(yo5mWV56OHd(beamGeometry2.StartX), s1mmWnCN7vM(beamGeometry2.StartY), yo5mWV56OHd(beamGeometry2.EndX), s1mmWnCN7vM(beamGeometry2.EndY), brush_, 4.0);
			}
		}
		if (HvDmSaLjcQI.ShowColumns)
		{
			SolidColorBrush fill2 = new SolidColorBrush(Color.FromArgb(180, 120, 120, 120));
			SolidColorBrush stroke2 = new SolidColorBrush(Color.FromArgb(220, 200, 200, 200));
			double num26 = Math.Min(Math.Max(14.0 * NdEmSKQaIGc, 8.0), 30.0);
			foreach (EtabsColumnGeometry columnGeometry2 in HvDmSaLjcQI.ColumnGeometries)
			{
				double num27 = yo5mWV56OHd(columnGeometry2.CenterX);
				double num28 = s1mmWnCN7vM(columnGeometry2.CenterY);
				double num29 = num26;
				double num30 = num26;
				if (!(columnGeometry2.Width <= 0.0) && columnGeometry2.Depth > 0.0)
				{
					num30 = Math.Max(num29 * (columnGeometry2.Depth / columnGeometry2.Width), 6.0);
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
				((Panel)StripCanvas).Children.Add(element3);
			}
		}
		foreach (StripModelingData drawnStrip2 in HvDmSaLjcQI.DrawnStrips)
		{
			if ((HvDmSaLjcQI.ShowStripA || !(drawnStrip2.Layer == "A")) && (HvDmSaLjcQI.ShowStripB || !(drawnStrip2.Layer == "B")))
			{
				RBdmSb7YEJS(drawnStrip2);
			}
		}
	}

	private void RBdmSb7YEJS(StripModelingData stripModelingData_0)
	{
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		double arg = stripModelingData_0.CoverLeft / 1000.0;
		double arg2 = stripModelingData_0.CoverRight / 1000.0;
		double num = yo5mWV56OHd(stripModelingData_0.StartX);
		double num2 = s1mmWnCN7vM(stripModelingData_0.StartY);
		double num3 = yo5mWV56OHd(stripModelingData_0.EndX);
		double num4 = s1mmWnCN7vM(stripModelingData_0.EndY);
		double num5 = stripModelingData_0.EndX - stripModelingData_0.StartX;
		double num6 = stripModelingData_0.EndY - stripModelingData_0.StartY;
		double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
		if (!(num7 >= 0.001))
		{
			return;
		}
		double num8 = (0.0 - num6) / num7;
		double num9 = num5 / num7;
		double num10 = Math.Abs(yo5mWV56OHd(arg) - yo5mWV56OHd(0.0));
		double num11 = Math.Abs(yo5mWV56OHd(arg2) - yo5mWV56OHd(0.0));
		double num12 = num8 * num10;
		double num13 = (0.0 - num9) * num10;
		double num14 = (0.0 - num8) * num11;
		double num15 = num9 * num11;
		Color color;
		if (stripModelingData_0.Layer == "A")
		{
			color = ((!stripModelingData_0.IsMiddleStrip) ? Color.FromArgb(90, byte.MaxValue, 60, 60) : Color.FromArgb(40, byte.MaxValue, 80, 80));
		}
		else
		{
			color = (stripModelingData_0.IsMiddleStrip ? Color.FromArgb(40, 80, 80, byte.MaxValue) : Color.FromArgb(90, 60, 60, byte.MaxValue));
		}
		Polygon element = new Polygon
		{
			Fill = new SolidColorBrush(color),
			Stroke = Brushes.White,
			StrokeThickness = 0.8,
			Points = new PointCollection
			{
				new Point(num + num12, num2 + num13),
				new Point(num3 + num12, num4 + num13),
				new Point(num3 + num14, num4 + num15),
				new Point(num + num14, num2 + num15)
			}
		};
		((Panel)StripCanvas).Children.Add(element);
		Line element2 = new Line
		{
			X1 = num,
			Y1 = num2,
			X2 = num3,
			Y2 = num4,
			Stroke = Brushes.Cyan,
			StrokeThickness = 1.2,
			StrokeDashArray = new DoubleCollection { 4.0, 2.0 }
		};
		((Panel)StripCanvas).Children.Add(element2);
		string text = (string.IsNullOrEmpty(stripModelingData_0.StripName) ? (stripModelingData_0.Layer + " " + (stripModelingData_0.IsMiddleStrip ? "MID" : "COL")) : stripModelingData_0.StripName);
		double num16 = Math.Atan2(num4 - num2, num3 - num) * 180.0 / Math.PI;
		if (num16 <= 90.0)
		{
			if (!(num16 >= -90.0))
			{
				num16 += 180.0;
			}
		}
		else
		{
			num16 -= 180.0;
		}
		AddText((num + num3) / 2.0, (num2 + num4) / 2.0 - 10.0, text, 9.0, Colors.Cyan, centerAlign: true, num16);
	}

	private List<double> UGOmSvUSbBP(IEnumerable<double> ienumerable_0, double double_7)
	{
		List<double> list = ienumerable_0.OrderBy((double v) => v).ToList();
		List<double> list2 = new List<double>();
		if (list.Any())
		{
			List<double> list3 = new List<double> { list[0] };
			for (int num = 1; num < list.Count; num++)
			{
				if (list[num] - list[num - 1] > double_7)
				{
					list2.Add(list3.Average());
					list3 = new List<double> { list[num] };
				}
				else
				{
					list3.Add(list[num]);
				}
			}
			list2.Add(list3.Average());
			return list2;
		}
		return list2;
	}

	private void i3omSBFKawB(object sender, SizeChangedEventArgs e)
	{
		acNmSDk7ewl();
	}

	private void VammSGN5bFA(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)StripCanvas);
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = (position.X - NpkmSEklg2m) / NdEmSKQaIGc;
		double num3 = (position.Y - s4RmS4FClxC) / NdEmSKQaIGc;
		NdEmSKQaIGc *= num;
		NpkmSEklg2m = position.X - num2 * NdEmSKQaIGc;
		s4RmS4FClxC = position.Y - num3 * NdEmSKQaIGc;
		acNmSDk7ewl();
	}

	private void iH5mShs1Y3N(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CQEmSoB6GDU = true;
		NdQmSkjJw8h = e.GetPosition((IInputElement)StripCanvas);
		((UIElement)StripCanvas).CaptureMouse();
	}

	private void YedmSwD1KEi(object sender, MouseButtonEventArgs e)
	{
		CQEmSoB6GDU = false;
		((UIElement)StripCanvas).ReleaseMouseCapture();
	}

	private void E7hmSQpp2B6(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		if (CQEmSoB6GDU)
		{
			Point position = e.GetPosition((IInputElement)StripCanvas);
			NpkmSEklg2m += position.X - NdQmSkjJw8h.X;
			s4RmS4FClxC += position.Y - NdQmSkjJw8h.Y;
			NdQmSkjJw8h = position;
			acNmSDk7ewl();
		}
		else
		{
			if (!eh3mSAtbyxl || yo5mWV56OHd == null)
			{
				return;
			}
			Point position2 = e.GetPosition((IInputElement)StripCanvas);
			acNmSDk7ewl();
			Point val = OZ1mS6I2pRY(position2, out var bool_);
			double num = yo5mWV56OHd(val.X);
			double num2 = s1mmWnCN7vM(val.Y);
			if (bool_)
			{
				Rectangle element = new Rectangle
				{
					Width = 10.0,
					Height = 10.0,
					Stroke = Brushes.LimeGreen,
					StrokeThickness = 1.5,
					Fill = new SolidColorBrush(Color.FromArgb(50, 50, 205, 50)),
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element, num - 5.0);
				Canvas.SetTop(element, num2 - 5.0);
				((Panel)StripCanvas).Children.Add(element);
			}
			if (!fK8mSFH5rYD.HasValue)
			{
				return;
			}
			Func<double, double> func = yo5mWV56OHd;
			Point value = fK8mSFH5rYD.Value;
			double num3 = func(value.X);
			Func<double, double> func2 = s1mmWnCN7vM;
			value = fK8mSFH5rYD.Value;
			double num4 = func2(value.Y);
			double x = num;
			double y = num2;
			if (!Keyboard.IsKeyDown((Key)116) && !Keyboard.IsKeyDown((Key)117))
			{
				double x2 = val.X;
				value = fK8mSFH5rYD.Value;
				double num5 = Math.Abs(x2 - value.X);
				double y2 = val.Y;
				value = fK8mSFH5rYD.Value;
				if (!(num5 > Math.Abs(y2 - value.Y)))
				{
					x = num3;
				}
				else
				{
					y = num4;
				}
			}
			Line line = new Line();
			line.X1 = num3;
			line.Y1 = num4;
			line.X2 = x;
			line.Y2 = y;
			line.Stroke = Brushes.LimeGreen;
			line.StrokeThickness = 2.0;
			line.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 2.0 });
			Line element2 = line;
			((Panel)StripCanvas).Children.Add(element2);
		}
	}

	private Point OZ1mS6I2pRY(Point point_1, out bool bool_5)
	{
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		bool_5 = false;
		if (yo5mWV56OHd == null || s1mmWnCN7vM == null || GD0mWsg6Dim == null || XjYmWHV2rjQ == null)
		{
			return new Point(GD0mWsg6Dim?.Invoke(point_1.X) ?? 0.0, XjYmWHV2rjQ?.Invoke(point_1.Y) ?? 0.0);
		}
		double x = point_1.X;
		double y = point_1.Y;
		double num = double.MaxValue;
		Point result = new Point(0.0, 0.0);
		double num2 = 15.0;
		if (HvDmSaLjcQI.ColumnGeometries != null)
		{
			foreach (EtabsColumnGeometry columnGeometry in HvDmSaLjcQI.ColumnGeometries)
			{
				double num3 = yo5mWV56OHd(columnGeometry.CenterX);
				double num4 = s1mmWnCN7vM(columnGeometry.CenterY);
				double num5 = Math.Sqrt((num3 - x) * (num3 - x) + (num4 - y) * (num4 - y));
				if (num5 < num2 && num5 < num)
				{
					num = num5;
					result = new Point(columnGeometry.CenterX, columnGeometry.CenterY);
					bool_5 = true;
				}
			}
		}
		if (HvDmSaLjcQI.BeamGeometries != null)
		{
			foreach (EtabsBeamGeometry beamGeometry in HvDmSaLjcQI.BeamGeometries)
			{
				double num6 = yo5mWV56OHd(beamGeometry.StartX);
				double num7 = s1mmWnCN7vM(beamGeometry.StartY);
				double num8 = Math.Sqrt((num6 - x) * (num6 - x) + (num7 - y) * (num7 - y));
				if (num8 < num2 && num8 < num)
				{
					num = num8;
					result = new Point(beamGeometry.StartX, beamGeometry.StartY);
					bool_5 = true;
				}
				double num9 = yo5mWV56OHd(beamGeometry.EndX);
				double num10 = s1mmWnCN7vM(beamGeometry.EndY);
				double num11 = Math.Sqrt((num9 - x) * (num9 - x) + (num10 - y) * (num10 - y));
				if (num11 < num2 && num11 < num)
				{
					num = num11;
					result = new Point(beamGeometry.EndX, beamGeometry.EndY);
					bool_5 = true;
				}
			}
		}
		if (HvDmSaLjcQI.SlabGeometries != null)
		{
			foreach (EtabsSlabGeometry slabGeometry in HvDmSaLjcQI.SlabGeometries)
			{
				if (slabGeometry.BoundaryPoints == null)
				{
					continue;
				}
				foreach (var boundaryPoint in slabGeometry.BoundaryPoints)
				{
					double num12 = yo5mWV56OHd(boundaryPoint.X);
					double num13 = s1mmWnCN7vM(boundaryPoint.Y);
					double num14 = Math.Sqrt((num12 - x) * (num12 - x) + (num13 - y) * (num13 - y));
					if (num14 < num2 && num14 < num)
					{
						num = num14;
						result = new Point(boundaryPoint.X, boundaryPoint.Y);
						bool_5 = true;
					}
				}
			}
		}
		if (HvDmSaLjcQI.GridXs != null && HvDmSaLjcQI.GridYs != null)
		{
			foreach (double gridX in HvDmSaLjcQI.GridXs)
			{
				foreach (double gridY in HvDmSaLjcQI.GridYs)
				{
					double num15 = yo5mWV56OHd(gridX);
					double num16 = s1mmWnCN7vM(gridY);
					double num17 = Math.Sqrt((num15 - x) * (num15 - x) + (num16 - y) * (num16 - y));
					if (num17 < num2 && num17 < num)
					{
						num = num17;
						result = new Point(gridX, gridY);
						bool_5 = true;
					}
				}
			}
		}
		if (!bool_5)
		{
			double num18 = GD0mWsg6Dim(x);
			double num19 = XjYmWHV2rjQ(y);
			double num20 = num18;
			double num21 = num19;
			bool flag = false;
			bool flag2 = false;
			if (HvDmSaLjcQI.GridXs != null)
			{
				foreach (double gridX2 in HvDmSaLjcQI.GridXs)
				{
					double num22 = yo5mWV56OHd(gridX2);
					if (!(Math.Abs(x - num22) >= 10.0))
					{
						num20 = gridX2;
						flag = true;
						break;
					}
				}
			}
			if (HvDmSaLjcQI.GridYs != null)
			{
				foreach (double gridY2 in HvDmSaLjcQI.GridYs)
				{
					double num23 = s1mmWnCN7vM(gridY2);
					if (!(Math.Abs(y - num23) >= 10.0))
					{
						num21 = gridY2;
						flag2 = true;
						break;
					}
				}
			}
			if (!(flag | flag2))
			{
				return new Point(num18, num19);
			}
			bool_5 = true;
			return new Point(num20, num21);
		}
		return result;
	}

	private Point ICTmSrykajG(double double_7, double double_8, double double_9 = 0.5)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		double num = double_7;
		double num2 = double_8;
		if (HvDmSaLjcQI.GridXs != null)
		{
			foreach (double gridX in HvDmSaLjcQI.GridXs)
			{
				if (!(Math.Abs(double_7 - gridX) >= double_9))
				{
					num = gridX;
					break;
				}
			}
		}
		if (HvDmSaLjcQI.GridYs != null)
		{
			foreach (double gridY in HvDmSaLjcQI.GridYs)
			{
				if (!(Math.Abs(double_8 - gridY) >= double_9))
				{
					num2 = gridY;
					break;
				}
			}
		}
		return new Point(num, num2);
	}

	private void Md1mSXrteRr(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (GD0mWsg6Dim == null)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)StripCanvas);
		GD0mWsg6Dim(position.X);
		XjYmWHV2rjQ(position.Y);
		Point val = OZ1mS6I2pRY(position, out var _);
		double x = val.X;
		double y = val.Y;
		if (eh3mSAtbyxl)
		{
			if (!fK8mSFH5rYD.HasValue)
			{
				fK8mSFH5rYD = new Point(x, y);
				return;
			}
			Point value = fK8mSFH5rYD.Value;
			double x2 = value.X;
			value = fK8mSFH5rYD.Value;
			Sd3mS0lQhal(x2, value.Y, x, y);
			fK8mSFH5rYD = null;
			acNmSDk7ewl();
		}
	}

	private void Sd3mS0lQhal(double double_7, double double_8, double double_9, double double_10)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		if (!Keyboard.IsKeyDown((Key)116) && !Keyboard.IsKeyDown((Key)117))
		{
			if (Math.Abs(double_9 - double_7) > Math.Abs(double_10 - double_8))
			{
				double_10 = double_8;
			}
			else
			{
				double_9 = double_7;
			}
		}
		double coverRight;
		double coverLeft = (coverRight = HvDmSaLjcQI.ManualWidth / 2.0);
		bool isMiddleStrip = HvDmSaLjcQI.IsMiddleStrip;
		Point val = new Point(double_7, double_8);
		Point val2 = new Point(double_9, double_10);
		if (!(Math.Sqrt((double_9 - double_7) * (double_9 - double_7) + (double_10 - double_8) * (double_10 - double_8)) >= 0.01))
		{
			return;
		}
		List<double> list = new List<double> { 0.0, 1.0 };
		Point val4;
		if (HvDmSaLjcQI.SlabGeometries != null && HvDmSaLjcQI.SlabGeometries.Count > 0)
		{
			foreach (EtabsSlabGeometry slabGeometry in HvDmSaLjcQI.SlabGeometries)
			{
				if (slabGeometry.BoundaryPoints == null || slabGeometry.BoundaryPoints.Count < 3)
				{
					continue;
				}
				int count = slabGeometry.BoundaryPoints.Count;
				for (int i = 0; i < count; i++)
				{
					System.Windows.Point? val3 = c4XmS5rfMR6(point_3: new Point(slabGeometry.BoundaryPoints[i].X, slabGeometry.BoundaryPoints[i].Y), point_4: new Point(slabGeometry.BoundaryPoints[(i + 1) % count].X, slabGeometry.BoundaryPoints[(i + 1) % count].Y), point_1: val, point_2: val2);
					if (val3.HasValue)
					{
						double num = val2.X - val.X;
						double num2 = val2.Y - val.Y;
						val4 = val3.Value;
						double num3 = (val4.X - val.X) * num;
						val4 = val3.Value;
						double num4 = (num3 + (val4.Y - val.Y) * num2) / (num * num + num2 * num2);
						if (!(num4 <= 0.0001) && num4 < 0.9999)
						{
							list.Add(num4);
						}
					}
				}
			}
		}
		list = list.OrderBy((double u) => u).ToList();
		List<double> list2 = new List<double> { list[0] };
		for (int num5 = 1; num5 < list.Count; num5++)
		{
			if (!(list[num5] - list2.Last() <= 0.001))
			{
				list2.Add(list[num5]);
			}
		}
		List<(Point, Point)> list3 = new List<(Point, Point)>();
		for (int num6 = 0; num6 < list2.Count - 1; num6++)
		{
			double num7 = list2[num6];
			double num8 = list2[num6 + 1];
			Point item = new Point(val.X + num7 * (val2.X - val.X), val.Y + num7 * (val2.Y - val.Y));
			Point item2 = new Point(val.X + num8 * (val2.X - val.X), val.Y + num8 * (val2.Y - val.Y));
			Point point_ = new Point((item.X + item2.X) / 2.0, (item.Y + item2.Y) / 2.0);
			if (BvamSOC5TJi(point_))
			{
				list3.Add((item, item2));
			}
		}
		if (list3.Count == 0 && (HvDmSaLjcQI.SlabGeometries == null || !HvDmSaLjcQI.SlabGeometries.Any((EtabsSlabGeometry s) => s.BoundaryPoints != null && s.BoundaryPoints.Count >= 3)))
		{
			list3.Add((val, val2));
		}
		foreach (var item3 in list3)
		{
			val4 = item3.Item2;
			double x = val4.X;
			val4 = item3.Item1;
			double num9 = x - val4.X;
			val4 = item3.Item2;
			double x2 = val4.X;
			val4 = item3.Item1;
			double num10 = num9 * (x2 - val4.X);
			val4 = item3.Item2;
			double y = val4.Y;
			val4 = item3.Item1;
			double num11 = y - val4.Y;
			val4 = item3.Item2;
			double y2 = val4.Y;
			(val4, _) = item3;
			if (Math.Sqrt(num10 + num11 * (y2 - val4.Y)) < 0.05)
			{
				continue;
			}
			StripModelingData stripModelingData = new StripModelingData();
			val4 = item3.Item1;
			stripModelingData.StartX = val4.X;
			val4 = item3.Item1;
			stripModelingData.StartY = val4.Y;
			val4 = item3.Item2;
			stripModelingData.EndX = val4.X;
			val4 = item3.Item2;
			stripModelingData.EndY = val4.Y;
			stripModelingData.Z = 0.0;
			stripModelingData.StoryName = HvDmSaLjcQI.SelectedStory ?? "";
			stripModelingData.CoverLeft = coverLeft;
			stripModelingData.CoverRight = coverRight;
			val4 = item3.Item2;
			double x3 = val4.X;
			val4 = item3.Item1;
			double num12 = Math.Abs(x3 - val4.X);
			val4 = item3.Item2;
			double y3 = val4.Y;
			val4 = item3.Item1;
			stripModelingData.Layer = ((num12 <= Math.Abs(y3 - val4.Y)) ? "A" : "B");
			stripModelingData.IsMiddleStrip = isMiddleStrip;
			StripModelingData fpRY1ImyAHhfQ9PkOZnW_ = stripModelingData;
			foreach (StripModelingData item4 in ejemSqQ9stD(fpRY1ImyAHhfQ9PkOZnW_, HvDmSaLjcQI.BeamGeometries))
			{
				HvDmSaLjcQI.DrawnStrips.Add(item4);
			}
		}
		HvDmSaLjcQI.KtBmyHA23Qh();
	}

	private void zpAmS2OEKdQ(System.Windows.Point? nullable_1 = null, System.Windows.Point? nullable_2 = null)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (HvDmSaLjcQI.SlabGeometries.Count > 0 || HvDmSaLjcQI.BeamGeometries.Count > 0 || HvDmSaLjcQI.ColumnGeometries.Count > 0)
		{
			List<double> list = new List<double>();
			List<double> list2 = new List<double>();
			if (HvDmSaLjcQI.SlabGeometries.Count > 0)
			{
				foreach (EtabsSlabGeometry slabGeometry in HvDmSaLjcQI.SlabGeometries)
				{
					foreach (var boundaryPoint in slabGeometry.BoundaryPoints)
					{
						list.Add(boundaryPoint.X);
						list2.Add(boundaryPoint.Y);
					}
				}
			}
			if (list.Count == 0)
			{
				foreach (EtabsBeamGeometry beamGeometry in HvDmSaLjcQI.BeamGeometries)
				{
					list.Add(beamGeometry.StartX);
					list.Add(beamGeometry.EndX);
					list2.Add(beamGeometry.StartY);
					list2.Add(beamGeometry.EndY);
				}
				foreach (EtabsColumnGeometry columnGeometry in HvDmSaLjcQI.ColumnGeometries)
				{
					list.Add(columnGeometry.CenterX);
					list2.Add(columnGeometry.CenterY);
				}
			}
			if (!list.Any())
			{
				return;
			}
			Point value;
			double num;
			if (nullable_1.HasValue)
			{
				value = nullable_1.Value;
				num = value.X;
			}
			else
			{
				num = list.Min();
			}
			double num2 = num;
			double num3;
			if (nullable_2.HasValue)
			{
				value = nullable_2.Value;
				num3 = value.X;
			}
			else
			{
				num3 = list.Max();
			}
			double num4 = num3;
			double num5;
			if (nullable_1.HasValue)
			{
				value = nullable_1.Value;
				num5 = value.Y;
			}
			else
			{
				num5 = list2.Min();
			}
			double num6 = num5;
			double num7;
			if (nullable_2.HasValue)
			{
				value = nullable_2.Value;
				num7 = value.Y;
			}
			else
			{
				num7 = list2.Max();
			}
			double num8 = num7;
			double num9 = ((HvDmSaLjcQI.AutoStripStep <= 0.0) ? 1.0 : HvDmSaLjcQI.AutoStripStep);
			bool flag = HvDmSaLjcQI.SlabGeometries.Count > 0;
			string selectedAlgorithm = HvDmSaLjcQI.SelectedAlgorithm;
			int num10 = 0;
			if (!(selectedAlgorithm == "Đài Móng Cọc (Pile Cap)"))
			{
				double double_ = Math.Max(num4 - num2, num8 - num6) * 0.01 + 0.01;
				List<double> list_ = ((HvDmSaLjcQI.GridXs != null && HvDmSaLjcQI.GridXs.Count > 0) ? HvDmSaLjcQI.GridXs : UGOmSvUSbBP(list, double_));
				List<double> list_2 = ((HvDmSaLjcQI.GridYs != null && HvDmSaLjcQI.GridYs.Count > 0) ? HvDmSaLjcQI.GridYs : UGOmSvUSbBP(list2, double_));
				List<double> list_3 = new List<double>();
				List<nG5TUWvKyTiSIgxj2mxa> list3;
				if (selectedAlgorithm == "Design ACI 318 (L/4)")
				{
					list3 = LuBmSWM3aQB(num6, num8, list_2, num9);
				}
				else
				{
					list3 = ((!(selectedAlgorithm == "Manual (Nhập tay)")) ? JJNmSS3EQIe(num6, num8, list_2, num9) : JJNmSS3EQIe(num6, num8, list_3, num9));
				}
				List<nG5TUWvKyTiSIgxj2mxa> list4;
				if (selectedAlgorithm == "Design ACI 318 (L/4)")
				{
					list4 = LuBmSWM3aQB(num2, num4, list_, num9);
				}
				else
				{
					list4 = ((!(selectedAlgorithm == "Manual (Nhập tay)")) ? JJNmSS3EQIe(num2, num4, list_, num9) : JJNmSS3EQIe(num2, num4, list_3, num9));
				}
				if (HvDmSaLjcQI.AutoStripDirectionX)
				{
					foreach (nG5TUWvKyTiSIgxj2mxa item13 in list3)
					{
						double num11 = Math.Min(Math.Max(item13.Coord, num6), num8);
						List<(double, double)> list5 = new List<(double, double)>();
						if (!flag)
						{
							list5.Add((num2, num4));
						}
						else
						{
							List<(double, double)> list_4 = iePmSf775vU(num11 - 0.01, bool_5: true, num2, num4);
							List<(double, double)> list_5 = iePmSf775vU(num11 + 0.01, bool_5: true, num2, num4);
							list5 = OarmSIgFU4e(list_4, list_5);
						}
						foreach (var item14 in list5)
						{
							double item = item14.Item1;
							double item2 = item14.Item2;
							double num12 = item;
							double num13 = item2;
							if (num13 - num12 < num9 * 0.1)
							{
								continue;
							}
							bool isMiddleStrip = !item13.IsGrid;
							if (!(selectedAlgorithm == "Manual (Nhập tay)"))
							{
								double num14 = item13.WRight * 1000.0;
								double num15 = item13.WLeft * 1000.0;
								bool flag2 = false;
								if (HvDmSaLjcQI.AvoidBeams && selectedAlgorithm != "Đài Móng Cọc (Pile Cap)")
								{
									foreach (EtabsBeamGeometry beamGeometry2 in HvDmSaLjcQI.BeamGeometries)
									{
										double num16 = beamGeometry2.EndX - beamGeometry2.StartX;
										double num17 = beamGeometry2.EndY - beamGeometry2.StartY;
										double num18 = Math.Sqrt(num16 * num16 + num17 * num17);
										if (num18 < 0.1 || !(Math.Abs(num16) / num18 > 0.866))
										{
											continue;
										}
										double num19 = Math.Min(beamGeometry2.StartX, beamGeometry2.EndX);
										if (!(Math.Max(beamGeometry2.StartX, beamGeometry2.EndX) > num12 + 0.1) || !(num19 < num13 - 0.1))
										{
											continue;
										}
										double num20 = (beamGeometry2.StartY + beamGeometry2.EndY) / 2.0 - num11;
										double num21 = Math.Abs(num20);
										double num22 = HvDmSaLjcQI.AvoidBeamClearance / 1000.0;
										if (!(num21 < 0.02))
										{
											if (!(num21 >= beamGeometry2.Width / 2.0 + num22))
											{
												flag2 = true;
												break;
											}
											double num23 = (num21 - beamGeometry2.Width / 2.0 - num22) * 1000.0;
											if (!(num23 >= 0.0))
											{
												num23 = 0.0;
											}
											if (num20 <= 0.0)
											{
												num15 = Math.Min(num15, num23);
											}
											else
											{
												num14 = Math.Min(num14, num23);
											}
										}
									}
								}
								if (flag2)
								{
									continue;
								}
								if (!(num14 <= (num8 - num11) * 1000.0))
								{
									num14 = Math.Max(0.0, (num8 - num11) * 1000.0);
								}
								if (!(num15 <= (num11 - num6) * 1000.0))
								{
									num15 = Math.Max(0.0, (num11 - num6) * 1000.0);
								}
								StripModelingData fpRY1ImyAHhfQ9PkOZnW_ = new StripModelingData
								{
									StartX = num12,
									StartY = num11,
									EndX = num13,
									EndY = num11,
									Z = 0.0,
									StoryName = (HvDmSaLjcQI.SelectedStory ?? ""),
									CoverLeft = num14,
									CoverRight = num15,
									Layer = "B",
									IsMiddleStrip = isMiddleStrip
								};
								foreach (StripModelingData item15 in ejemSqQ9stD(fpRY1ImyAHhfQ9PkOZnW_, HvDmSaLjcQI.BeamGeometries))
								{
									HvDmSaLjcQI.DrawnStrips.Add(item15);
									num10++;
								}
								continue;
							}
							double double_2 = HvDmSaLjcQI.AvoidBeamClearance / 1000.0;
							foreach (var item16 in (HvDmSaLjcQI.AvoidBeams && selectedAlgorithm != "Đài Móng Cọc (Pile Cap)") ? uoHmSyfitSh(num12, num13, num11, HvDmSaLjcQI.BeamGeometries, bool_5: true, HvDmSaLjcQI.ManualWidth, double_2) : new List<(double, double, double, double)> { (num12, num13, HvDmSaLjcQI.ManualWidth / 2.0, HvDmSaLjcQI.ManualWidth / 2.0) })
							{
								double item3 = item16.Item1;
								double item4 = item16.Item2;
								double item5 = item16.Item3;
								double item6 = item16.Item4;
								double num24 = item5;
								double num25 = item6;
								if (!(num24 <= (num8 - num11) * 1000.0))
								{
									num24 = Math.Max(0.0, (num8 - num11) * 1000.0);
								}
								if (!(num25 <= (num11 - num6) * 1000.0))
								{
									num25 = Math.Max(0.0, (num11 - num6) * 1000.0);
								}
								StripModelingData stripModelingData_2 = new StripModelingData
								{
									StartX = item3,
									StartY = num11,
									EndX = item4,
									EndY = num11,
									Z = 0.0,
									StoryName = (HvDmSaLjcQI.SelectedStory ?? ""),
									CoverLeft = num24,
									CoverRight = num25,
									Layer = "B",
									IsMiddleStrip = isMiddleStrip
								};
								foreach (StripModelingData item17 in ejemSqQ9stD(stripModelingData_2, HvDmSaLjcQI.BeamGeometries))
								{
									HvDmSaLjcQI.DrawnStrips.Add(item17);
									num10++;
								}
							}
						}
					}
				}
				if (HvDmSaLjcQI.AutoStripDirectionY)
				{
					foreach (nG5TUWvKyTiSIgxj2mxa item18 in list4)
					{
						double num26 = Math.Min(Math.Max(item18.Coord, num2), num4);
						List<(double, double)> list6 = new List<(double, double)>();
						if (!flag)
						{
							list6.Add((num6, num8));
						}
						else
						{
							List<(double, double)> list_6 = iePmSf775vU(num26 - 0.01, bool_5: false, num6, num8);
							List<(double, double)> list_7 = iePmSf775vU(num26 + 0.01, bool_5: false, num6, num8);
							list6 = OarmSIgFU4e(list_6, list_7);
						}
						foreach (var item19 in list6)
						{
							double item7 = item19.Item1;
							double item8 = item19.Item2;
							double num27 = item7;
							double num28 = item8;
							if (num28 - num27 < num9 * 0.1)
							{
								continue;
							}
							bool isMiddleStrip2 = !item18.IsGrid;
							if (!(selectedAlgorithm == "Manual (Nhập tay)"))
							{
								double num29 = item18.WLeft * 1000.0;
								double num30 = item18.WRight * 1000.0;
								bool flag3 = false;
								if (HvDmSaLjcQI.AvoidBeams && selectedAlgorithm != "Đài Móng Cọc (Pile Cap)")
								{
									foreach (EtabsBeamGeometry beamGeometry3 in HvDmSaLjcQI.BeamGeometries)
									{
										double num31 = beamGeometry3.EndX - beamGeometry3.StartX;
										double num32 = beamGeometry3.EndY - beamGeometry3.StartY;
										double num33 = Math.Sqrt(num31 * num31 + num32 * num32);
										if (num33 < 0.1 || !(Math.Abs(num32) / num33 > 0.866))
										{
											continue;
										}
										double num34 = Math.Min(beamGeometry3.StartY, beamGeometry3.EndY);
										if (!(Math.Max(beamGeometry3.StartY, beamGeometry3.EndY) > num27 + 0.1) || !(num34 < num28 - 0.1))
										{
											continue;
										}
										double num35 = (beamGeometry3.StartX + beamGeometry3.EndX) / 2.0 - num26;
										double num36 = Math.Abs(num35);
										double num37 = HvDmSaLjcQI.AvoidBeamClearance / 1000.0;
										if (!(num36 < 0.02))
										{
											if (!(num36 >= beamGeometry3.Width / 2.0 + num37))
											{
												flag3 = true;
												break;
											}
											double num38 = (num36 - beamGeometry3.Width / 2.0 - num37) * 1000.0;
											if (!(num38 >= 0.0))
											{
												num38 = 0.0;
											}
											if (num35 >= 0.0)
											{
												num30 = Math.Min(num30, num38);
											}
											else
											{
												num29 = Math.Min(num29, num38);
											}
										}
									}
								}
								if (flag3)
								{
									continue;
								}
								if (!(num29 <= (num26 - num2) * 1000.0))
								{
									num29 = Math.Max(0.0, (num26 - num2) * 1000.0);
								}
								if (!(num30 <= (num4 - num26) * 1000.0))
								{
									num30 = Math.Max(0.0, (num4 - num26) * 1000.0);
								}
								StripModelingData stripModelingData_3 = new StripModelingData
								{
									StartX = num26,
									StartY = num27,
									EndX = num26,
									EndY = num28,
									Z = 0.0,
									StoryName = (HvDmSaLjcQI.SelectedStory ?? ""),
									CoverLeft = num29,
									CoverRight = num30,
									Layer = "A",
									IsMiddleStrip = isMiddleStrip2
								};
								foreach (StripModelingData item20 in ejemSqQ9stD(stripModelingData_3, HvDmSaLjcQI.BeamGeometries))
								{
									HvDmSaLjcQI.DrawnStrips.Add(item20);
									num10++;
								}
								continue;
							}
							double double_3 = HvDmSaLjcQI.AvoidBeamClearance / 1000.0;
							foreach (var item21 in (HvDmSaLjcQI.AvoidBeams && selectedAlgorithm != "Đài Móng Cọc (Pile Cap)") ? uoHmSyfitSh(num27, num28, num26, HvDmSaLjcQI.BeamGeometries, bool_5: false, HvDmSaLjcQI.ManualWidth, double_3) : new List<(double, double, double, double)> { (num27, num28, HvDmSaLjcQI.ManualWidth / 2.0, HvDmSaLjcQI.ManualWidth / 2.0) })
							{
								double item9 = item21.Item1;
								double item10 = item21.Item2;
								double item11 = item21.Item3;
								double item12 = item21.Item4;
								double num39 = item11;
								double num40 = item12;
								if (!(num39 <= (num26 - num2) * 1000.0))
								{
									num39 = Math.Max(0.0, (num26 - num2) * 1000.0);
								}
								if (!(num40 <= (num4 - num26) * 1000.0))
								{
									num40 = Math.Max(0.0, (num4 - num26) * 1000.0);
								}
								StripModelingData stripModelingData_4 = new StripModelingData
								{
									StartX = num26,
									StartY = item9,
									EndX = num26,
									EndY = item10,
									Z = 0.0,
									StoryName = (HvDmSaLjcQI.SelectedStory ?? ""),
									CoverLeft = num39,
									CoverRight = num40,
									Layer = "A",
									IsMiddleStrip = isMiddleStrip2
								};
								foreach (StripModelingData item22 in ejemSqQ9stD(stripModelingData_4, HvDmSaLjcQI.BeamGeometries))
								{
									HvDmSaLjcQI.DrawnStrips.Add(item22);
									num10++;
								}
							}
						}
					}
				}
				HvDmSaLjcQI.KtBmyHA23Qh();
				if (num10 <= 0)
				{
					MessageBox.Show($"Lý do không thể sinh Strip (Chẩn đoán lỗi):\n\nKích thước quét trục X: {num2:F3} m -> {num4:F3} m\nKích thước quét trục Y: {num6:F3} m -> {num8:F3} m\nSố lưới phương X tìm trúng được: {list4.Count}\nSố lưới phương Y tìm trúng được: {list3.Count}\nTổng số sàn bê tông đang load: {HvDmSaLjcQI.SlabGeometries.Count}\n\nNguyên nhân: Không có giao cắt (Intersection) nào được ghi nhận. Vui lòng gửi tấm ảnh chụp thông báo này lại cho tôi để chẩn đoán thêm. Lưới của bạn có thể đang xếp cách xa mép bê tông.", "Không thể sinh Strip", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				else
				{
					MessageBox.Show($"Đã sinh {num10} dải Strip tự động.\nHệ tọa độ trục đã căn chỉnh và khỏa lấp Gapless.\nStrip tại trục: Column Strip (COL)\nStrip tại nhịp: Middle Strip (MID)", "Hoàn thành", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				return;
			}
			foreach (EtabsSlabGeometry slabGeometry2 in HvDmSaLjcQI.SlabGeometries)
			{
				if (slabGeometry2.BoundaryPoints.Count < 3)
				{
					continue;
				}
				double mxpvKoZk9k7 = slabGeometry2.BoundaryPoints.Min(((double X, double Y) p) => p.X);
				double nhlvKkZRqiO = slabGeometry2.BoundaryPoints.Max(((double X, double Y) p) => p.X);
				double dKXvKAs0I2G = slabGeometry2.BoundaryPoints.Min(((double X, double Y) p) => p.Y);
				double S5fvKFigGqw = slabGeometry2.BoundaryPoints.Max(((double X, double Y) p) => p.Y);
				if (nhlvKkZRqiO < num2 - 0.1 || mxpvKoZk9k7 > num4 + 0.1 || S5fvKFigGqw < num6 - 0.1 || dKXvKAs0I2G > num8 + 0.1)
				{
					continue;
				}
				if (HvDmSaLjcQI.AutoStripDirectionX)
				{
					double c6YvKdHkgvU = (dKXvKAs0I2G + S5fvKFigGqw) / 2.0;
					if (HvDmSaLjcQI.ColumnGeometries.Any((EtabsColumnGeometry c) => !(c.CenterX < mxpvKoZk9k7 - 0.1) && c.CenterX <= nhlvKkZRqiO + 0.1 && c.CenterY >= dKXvKAs0I2G - 0.1 && c.CenterY <= S5fvKFigGqw + 0.1 && Math.Abs(c.CenterY - c6YvKdHkgvU) < 0.005))
					{
						c6YvKdHkgvU += 0.002;
					}
					double num41 = S5fvKFigGqw - c6YvKdHkgvU;
					double num42 = c6YvKdHkgvU - dKXvKAs0I2G;
					HvDmSaLjcQI.DrawnStrips.Add(new StripModelingData
					{
						StartX = mxpvKoZk9k7,
						StartY = c6YvKdHkgvU,
						EndX = nhlvKkZRqiO,
						EndY = c6YvKdHkgvU,
						Z = 0.0,
						StoryName = (HvDmSaLjcQI.SelectedStory ?? ""),
						CoverLeft = num41 * 1000.0,
						CoverRight = num42 * 1000.0,
						Layer = "B",
						IsMiddleStrip = false
					});
					num10++;
				}
				if (HvDmSaLjcQI.AutoStripDirectionY)
				{
					double wpEvKzWCtXK = (mxpvKoZk9k7 + nhlvKkZRqiO) / 2.0;
					if (HvDmSaLjcQI.ColumnGeometries.Any((EtabsColumnGeometry c) => !(c.CenterX < mxpvKoZk9k7 - 0.1) && c.CenterX <= nhlvKkZRqiO + 0.1 && c.CenterY >= dKXvKAs0I2G - 0.1 && c.CenterY <= S5fvKFigGqw + 0.1 && Math.Abs(c.CenterX - wpEvKzWCtXK) < 0.005))
					{
						wpEvKzWCtXK += 0.002;
					}
					double num43 = wpEvKzWCtXK - mxpvKoZk9k7;
					double num44 = nhlvKkZRqiO - wpEvKzWCtXK;
					HvDmSaLjcQI.DrawnStrips.Add(new StripModelingData
					{
						StartX = wpEvKzWCtXK,
						StartY = dKXvKAs0I2G,
						EndX = wpEvKzWCtXK,
						EndY = S5fvKFigGqw,
						Z = 0.0,
						StoryName = (HvDmSaLjcQI.SelectedStory ?? ""),
						CoverLeft = num43 * 1000.0,
						CoverRight = num44 * 1000.0,
						Layer = "A",
						IsMiddleStrip = false
					});
					num10++;
				}
			}
			HvDmSaLjcQI.KtBmyHA23Qh();
			if (num10 <= 0)
			{
				MessageBox.Show("Không có đài móng (Slab) nào thỏa mãn trong vùng chọn.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			MessageBox.Show($"Đã sinh {num10} dải Strip Đài Móng tự động.\nStrip bao phủ kích thước đài, né tim cọc 2mm.", "Hoàn thành", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			MessageBox.Show("Chua co du lieu hinh hoc. Hay tai Hinh Hoc truoc.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private List<(double, double)> iePmSf775vU(double double_7, bool bool_5, double double_8, double double_9)
	{
		List<double> list = new List<double>();
		foreach (EtabsSlabGeometry slabGeometry in HvDmSaLjcQI.SlabGeometries)
		{
			List<(double, double)> boundaryPoints = slabGeometry.BoundaryPoints;
			int count = boundaryPoints.Count;
			if (count < 3)
			{
				continue;
			}
			for (int i = 0; i < count; i++)
			{
				(double, double) tuple = boundaryPoints[i];
				(double, double) tuple2 = boundaryPoints[(i + 1) % count];
				double num;
				if (!bool_5)
				{
					(num, _) = tuple;
				}
				else
				{
					num = tuple.Item2;
				}
				double num2 = num;
				double num3;
				if (!bool_5)
				{
					(num3, _) = tuple2;
				}
				else
				{
					num3 = tuple2.Item2;
				}
				double num4 = num3;
				double num5;
				if (bool_5)
				{
					(num5, _) = tuple;
				}
				else
				{
					num5 = tuple.Item2;
				}
				double num6 = num5;
				double num7;
				if (bool_5)
				{
					(num7, _) = tuple2;
				}
				else
				{
					num7 = tuple2.Item2;
				}
				double num8 = num7;
				if ((!(num2 > double_7) && !(num4 <= double_7)) || (!(num4 > double_7) && num2 > double_7))
				{
					double num9 = (double_7 - num2) / (num4 - num2);
					double item = num6 + num9 * (num8 - num6);
					list.Add(item);
				}
			}
		}
		list.Sort();
		List<(double, double)> list2 = new List<(double, double)>();
		for (int j = 0; j + 1 < list.Count; j += 2)
		{
			double num10 = Math.Max(list[j], double_8);
			double num11 = Math.Min(list[j + 1], double_9);
			if (!(num11 <= num10 + 1E-06))
			{
				list2.Add((num10, num11));
			}
		}
		return list2;
	}

	private List<(double, double)> OarmSIgFU4e(List<(double, double)> list_0, List<(double, double)> list_1)
	{
		List<(double, double)> list = new List<(double, double)>(list_0);
		list.AddRange(list_1);
		if (list.Count != 0)
		{
			list.Sort(((double Start, double End) a, (double Start, double End) b) => a.Start.CompareTo(b.Start));
			List<(double, double)> list2 = new List<(double, double)>();
			(double, double) item = list[0];
			for (int num = 1; num < list.Count; num++)
			{
				(double, double) tuple = list[num];
				if (tuple.Item1 > item.Item2 + 0.01)
				{
					list2.Add(item);
					item = tuple;
				}
				else
				{
					item = (item.Item1, Math.Max(item.Item2, tuple.Item2));
				}
			}
			list2.Add(item);
			return list2;
		}
		return list;
	}

	private List<(double, double, double, double)> uoHmSyfitSh(double double_7, double double_8, double double_9, List<EtabsBeamGeometry> list_0, bool bool_5, double double_10, double double_11)
	{
		double num = double_10 / 2.0;
		List<(double, double, double)> list = new List<(double, double, double)>();
		List<(double, double, double)> list2 = new List<(double, double, double)>();
		List<double> list3 = new List<double> { double_7, double_8 };
		foreach (EtabsBeamGeometry item in list_0)
		{
			double num2 = item.EndX - item.StartX;
			double num3 = item.EndY - item.StartY;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
			if (num4 < 0.1)
			{
				continue;
			}
			double val;
			double val2;
			double num6;
			bool flag;
			if (!bool_5)
			{
				if (Math.Abs(num3) / num4 <= 0.866)
				{
					continue;
				}
				val = Math.Min(item.StartY, item.EndY);
				val2 = Math.Max(item.StartY, item.EndY);
				double num5 = (item.StartX + item.EndX) / 2.0 - double_9;
				num6 = Math.Abs(num5);
				flag = num5 < 0.0;
			}
			else
			{
				if (Math.Abs(num2) / num4 <= 0.866)
				{
					continue;
				}
				val = Math.Min(item.StartX, item.EndX);
				val2 = Math.Max(item.StartX, item.EndX);
				double num7 = (item.StartY + item.EndY) / 2.0 - double_9;
				num6 = Math.Abs(num7);
				flag = num7 > 0.0;
			}
			if (num6 < 0.02)
			{
				continue;
			}
			double num8 = (num6 - item.Width / 2.0 - double_11) * 1000.0;
			if (!(num8 >= 0.0))
			{
				num8 = 0.0;
			}
			if (!(num8 >= num))
			{
				double num9 = Math.Max(val, double_7);
				double num10 = Math.Min(val2, double_8);
				if (!(num10 <= num9 + 0.01))
				{
					((!flag) ? list2 : list).Add((num9, num10, num8));
					list3.Add(num9);
					list3.Add(num10);
				}
			}
		}
		List<(double, double, double, double)> list4 = new List<(double, double, double, double)>();
		if (list.Count != 0 || list2.Count != 0)
		{
			List<double> list5 = (from b in list3.Where((double b) => !(b < double_7 - 1E-09) && b <= double_8 + 1E-09).Distinct()
				orderby b
				select b).ToList();
			for (int num11 = 0; num11 < list5.Count - 1; num11++)
			{
				double num12 = list5[num11];
				double num13 = list5[num11 + 1];
				if (!(num13 - num12 >= 1E-06))
				{
					continue;
				}
				double num14 = (num12 + num13) / 2.0;
				double num15 = num;
				foreach (var item2 in list)
				{
					if (num14 >= item2.Item1 && num14 <= item2.Item2)
					{
						num15 = Math.Min(num15, item2.Item3);
					}
				}
				double num16 = num;
				foreach (var item3 in list2)
				{
					if (num14 >= item3.Item1 && num14 <= item3.Item2)
					{
						num16 = Math.Min(num16, item3.Item3);
					}
				}
				if (num15 + num16 < 150.0 || num13 - num12 < 0.05)
				{
					continue;
				}
				if (list4.Count > 0)
				{
					(double, double, double, double) tuple = list4[list4.Count - 1];
					if (Math.Abs(tuple.Item2 - num12) < 1E-06 && Math.Abs(tuple.Item3 - num15) < 0.5 && Math.Abs(tuple.Item4 - num16) < 0.5)
					{
						list4[list4.Count - 1] = (tuple.Item1, num13, tuple.Item3, tuple.Item4);
						continue;
					}
				}
				list4.Add((num12, num13, num15, num16));
			}
			return list4;
		}
		list4.Add((double_7, double_8, num, num));
		return list4;
	}

	private List<nG5TUWvKyTiSIgxj2mxa> JJNmSS3EQIe(double double_7, double double_8, List<double> list_0, double double_9)
	{
		List<nG5TUWvKyTiSIgxj2mxa> list = new List<nG5TUWvKyTiSIgxj2mxa>();
		List<double> list2 = (from g in list_0 ?? new List<double>()
			where !(g < double_7 - 0.1) && g <= double_8 + 0.1
			orderby g
			select g).ToList();
		if (list2.Count != 0)
		{
			List<(double, bool)> list3 = new List<(double, bool)>();
			for (double num = list2.First() - double_9; num >= double_7 - double_9 * 0.1; num -= double_9)
			{
				list3.Insert(0, (num, false));
			}
			for (int num2 = 0; num2 < list2.Count - 1; num2++)
			{
				double num3 = list2[num2];
				double num4 = list2[num2 + 1];
				list3.Add((num3, true));
				double num5 = num4 - num3;
				if (!(num5 <= 0.01))
				{
					int num6 = (int)Math.Max(1.0, Math.Round(num5 / double_9));
					double num7 = num5 / (double)num6;
					for (int num8 = 1; num8 < num6; num8++)
					{
						list3.Add((num3 + (double)num8 * num7, false));
					}
				}
			}
			list3.Add((list2.Last(), true));
			for (double num9 = list2.Last() + double_9; num9 <= double_8 + double_9 * 0.1; num9 += double_9)
			{
				list3.Add((num9, false));
			}
			for (int num10 = 0; num10 < list3.Count; num10++)
			{
				double item = list3[num10].Item1;
				double wLeft = double_9 / 2.0;
				double wRight = double_9 / 2.0;
				if (num10 > 0)
				{
					wLeft = (item - list3[num10 - 1].Item1) / 2.0;
				}
				if (num10 < list3.Count - 1)
				{
					wRight = (list3[num10 + 1].Item1 - item) / 2.0;
				}
				if (!(item < double_7 - double_9) && item <= double_8 + double_9)
				{
					list.Add(new nG5TUWvKyTiSIgxj2mxa
					{
						Coord = Math.Round(item, 4),
						WLeft = wLeft,
						WRight = wRight,
						IsGrid = list3[num10].Item2
					});
				}
			}
			return list;
		}
		for (double num11 = double_7 + double_9 / 2.0; num11 < double_8 + double_9 * 0.1; num11 += double_9)
		{
			list.Add(new nG5TUWvKyTiSIgxj2mxa
			{
				Coord = Math.Round(num11, 4),
				WLeft = double_9 / 2.0,
				WRight = double_9 / 2.0,
				IsGrid = false
			});
		}
		return list;
	}

	private List<nG5TUWvKyTiSIgxj2mxa> LuBmSWM3aQB(double double_7, double double_8, List<double> list_0, double double_9)
	{
		List<nG5TUWvKyTiSIgxj2mxa> list = new List<nG5TUWvKyTiSIgxj2mxa>();
		List<double> list2 = (from g in list_0 ?? new List<double>()
			where !(g < double_7 - 0.1) && g <= double_8 + 0.1
			orderby g
			select g).ToList();
		if (list2.Count != 0)
		{
			for (int num = 0; num < list2.Count; num++)
			{
				double num2 = list2[num];
				double num3 = 0.0;
				double num4 = 0.0;
				num3 = ((num > 0) ? (num2 - list2[num - 1]) : ((num2 - double_7) * 2.0));
				num4 = ((num < list2.Count - 1) ? (list2[num + 1] - num2) : ((double_8 - num2) * 2.0));
				double wLeft = num3 / 4.0;
				double wRight = num4 / 4.0;
				list.Add(new nG5TUWvKyTiSIgxj2mxa
				{
					Coord = Math.Round(num2, 4),
					WLeft = wLeft,
					WRight = wRight,
					IsGrid = true
				});
			}
			for (int num5 = 0; num5 < list2.Count - 1; num5++)
			{
				double num6 = list2[num5];
				double num7 = list2[num5 + 1];
				double num8 = num7 - num6;
				if (!(num8 <= 0.01))
				{
					double value = (num6 + num7) / 2.0;
					double wLeft2 = num8 / 4.0;
					double wRight2 = num8 / 4.0;
					list.Add(new nG5TUWvKyTiSIgxj2mxa
					{
						Coord = Math.Round(value, 4),
						WLeft = wLeft2,
						WRight = wRight2,
						IsGrid = false
					});
				}
			}
			return list.OrderBy((nG5TUWvKyTiSIgxj2mxa r) => r.Coord).ToList();
		}
		return JJNmSS3EQIe(double_7, double_8, list_0, double_9);
	}

	private void vYbmS8KvI7G(double double_7, double double_8, double double_9, double double_10, Brush brush_0, double double_11)
	{
		((Panel)StripCanvas).Children.Add(new Line
		{
			X1 = double_7,
			Y1 = double_8,
			X2 = double_9,
			Y2 = double_10,
			Stroke = brush_0,
			StrokeThickness = double_11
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
		((Panel)StripCanvas).Children.Add(textBlock);
	}

	private static System.Windows.Point? c4XmS5rfMR6(Point point_1, Point point_2, Point point_3, Point point_4)
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		double num = (point_2.X - point_1.X) * (point_4.Y - point_3.Y) - (point_2.Y - point_1.Y) * (point_4.X - point_3.X);
		if (Math.Abs(num) >= 1E-09)
		{
			double num2 = ((point_3.X - point_1.X) * (point_4.Y - point_3.Y) - (point_3.Y - point_1.Y) * (point_4.X - point_3.X)) / num;
			double num3 = ((point_3.X - point_1.X) * (point_2.Y - point_1.Y) - (point_3.Y - point_1.Y) * (point_2.X - point_1.X)) / num;
			if (num2 < 0.0 || !(num2 <= 1.0) || !(num3 >= 0.0) || !(num3 <= 1.0))
			{
				return null;
			}
			return new Point(point_1.X + num2 * (point_2.X - point_1.X), point_1.Y + num2 * (point_2.Y - point_1.Y));
		}
		return null;
	}

	private static bool AcemSuDef9V(Point point_1, List<Point> list_0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		int count = list_0.Count;
		int num = 0;
		int index = count - 1;
		while (num < count)
		{
			Point val = list_0[num];
			bool flag2 = val.Y > point_1.Y;
			val = list_0[index];
			if (flag2 != val.Y > point_1.Y)
			{
				double x = point_1.X;
				val = list_0[index];
				double x2 = val.X;
				val = list_0[num];
				double num2 = x2 - val.X;
				double y = point_1.Y;
				val = list_0[num];
				double num3 = num2 * (y - val.Y);
				val = list_0[index];
				double y2 = val.Y;
				val = list_0[num];
				double num4 = num3 / (y2 - val.Y);
				val = list_0[num];
				if (x < num4 + val.X)
				{
					flag = !flag;
				}
			}
			index = num++;
		}
		return flag;
	}

	private static double ouZmS1c2sUr(Point point_1, Point point_2, Point point_3)
	{
		double num = point_3.X - point_2.X;
		double num2 = point_3.Y - point_2.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-09)
		{
			double val = ((point_1.X - point_2.X) * num + (point_1.Y - point_2.Y) * num2) / num3;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double num4 = point_2.X + val * num;
			double num5 = point_2.Y + val * num2;
			return Math.Sqrt((point_1.X - num4) * (point_1.X - num4) + (point_1.Y - num5) * (point_1.Y - num5));
		}
		return Math.Sqrt((point_1.X - point_2.X) * (point_1.X - point_2.X) + (point_1.Y - point_2.Y) * (point_1.Y - point_2.Y));
	}

	private static bool oSrmS7aoK3m(Point point_1, List<Point> list_0, double double_7 = 0.05)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!AcemSuDef9V(point_1, list_0))
		{
			int count = list_0.Count;
			for (int i = 0; i < count; i++)
			{
				Point point_2 = list_0[i];
				Point point_3 = list_0[(i + 1) % count];
				if (!(ouZmS1c2sUr(point_1, point_2, point_3) > double_7))
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private bool BvamSOC5TJi(Point point_1)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (HvDmSaLjcQI.SlabGeometries == null || HvDmSaLjcQI.SlabGeometries.Count == 0)
		{
			return true;
		}
		foreach (EtabsSlabGeometry slabGeometry in HvDmSaLjcQI.SlabGeometries)
		{
			if (slabGeometry.BoundaryPoints != null && slabGeometry.BoundaryPoints.Count >= 3)
			{
				List<Point> list_ = ((IEnumerable<(double, double)>)slabGeometry.BoundaryPoints).Select((Func<(double, double), Point>)(((double X, double Y) p) =>
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					return new Point(p.X, p.Y);
				})).ToList();
				if (oSrmS7aoK3m(point_1, list_))
				{
					return true;
				}
			}
		}
		return false;
	}

	private List<StripModelingData> ejemSqQ9stD(StripModelingData stripModelingData_0, List<EtabsBeamGeometry> list_0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		List<StripModelingData> list = new List<StripModelingData>();
		if (list_0 == null || list_0.Count == 0 || !HvDmSaLjcQI.SplitAtBeams)
		{
			list.Add(stripModelingData_0);
			return list;
		}
		Point point_ = new Point(stripModelingData_0.StartX, stripModelingData_0.StartY);
		Point point_2 = new Point(stripModelingData_0.EndX, stripModelingData_0.EndY);
		List<double> list2 = new List<double> { 0.0, 1.0 };
		double num = stripModelingData_0.EndX - stripModelingData_0.StartX;
		double num2 = stripModelingData_0.EndY - stripModelingData_0.StartY;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 0.01)
		{
			foreach (EtabsBeamGeometry item in list_0)
			{
				System.Windows.Point? val = c4XmS5rfMR6(point_3: new Point(item.StartX, item.StartY), point_4: new Point(item.EndX, item.EndY), point_1: point_, point_2: point_2);
				if (val.HasValue)
				{
					Point value = val.Value;
					double num4 = (value.X - point_.X) * num;
					value = val.Value;
					double num5 = (num4 + (value.Y - point_.Y) * num2) / (num * num + num2 * num2);
					if (num5 > 0.001 && num5 < 0.999)
					{
						list2.Add(num5);
					}
				}
			}
			list2 = list2.OrderBy((double u) => u).ToList();
			List<double> list3 = new List<double> { list2[0] };
			for (int num6 = 1; num6 < list2.Count; num6++)
			{
				double num7 = list3.Last();
				double num8 = list2[num6];
				if ((num8 - num7) * num3 <= 0.05)
				{
					if (num6 == list2.Count - 1 && Math.Abs(list3.Last() - 1.0) > 1E-06)
					{
						if (list3.Count <= 1)
						{
							list3.Add(1.0);
						}
						else
						{
							list3[list3.Count - 1] = 1.0;
						}
					}
				}
				else
				{
					list3.Add(num8);
				}
			}
			if (!(Math.Abs(list3.Last() - 1.0) <= 1E-06))
			{
				list3.Add(1.0);
			}
			for (int num9 = 0; num9 < list3.Count - 1; num9++)
			{
				double num10 = list3[num9];
				double num11 = list3[num9 + 1];
				double num12 = stripModelingData_0.StartX + num10 * num;
				double num13 = stripModelingData_0.StartY + num10 * num2;
				double num14 = stripModelingData_0.StartX + num11 * num;
				double num15 = stripModelingData_0.StartY + num11 * num2;
				if (Math.Sqrt((num14 - num12) * (num14 - num12) + (num15 - num13) * (num15 - num13)) >= 0.05)
				{
					list.Add(new StripModelingData
					{
						StoryName = stripModelingData_0.StoryName,
						StripName = stripModelingData_0.StripName,
						Direction = stripModelingData_0.Direction,
						StartX = num12,
						StartY = num13,
						EndX = num14,
						EndY = num15,
						Z = stripModelingData_0.Z,
						CoverLeft = stripModelingData_0.CoverLeft,
						CoverRight = stripModelingData_0.CoverRight,
						Layer = stripModelingData_0.Layer,
						IsMiddleStrip = stripModelingData_0.IsMiddleStrip
					});
				}
			}
			if (list.Count == 0)
			{
				list.Add(stripModelingData_0);
			}
			return list;
		}
		list.Add(stripModelingData_0);
		return list;
	}


	[CompilerGenerated]
	private void lmumSgudfCj(System.Windows.Point? nullable_1, System.Windows.Point? nullable_2)
	{
		zpAmS2OEKdQ(nullable_1, nullable_2);
	}

	internal static bool jt5JPo6GsGMgdZjd1WJT()
	{
		return byXG316Gnrae3hmQxsck == null;
	}
}
