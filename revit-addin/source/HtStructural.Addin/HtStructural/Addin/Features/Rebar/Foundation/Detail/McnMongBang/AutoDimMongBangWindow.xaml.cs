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

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongBang;

public partial class AutoDimMongBangWindow : BaseWindow, IComponentConnector
{
	private class WTT7T0RIpUWLpgr8N3dW
	{
		[CompilerGenerated]
		private Point MkiRItg3Z4a;

		[CompilerGenerated]
		private double A6DRIzvI2ti;

		[CompilerGenerated]
		private MongBangBarPointPreview oMCRyVd5wSy;

		internal static object q1mXWT2ZiR2pdUnKnpuY;

		public Point ScreenCenter
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return MkiRItg3Z4a;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				MkiRItg3Z4a = value;
			}
		}

		public double HitRadius
		{
			[CompilerGenerated]
			get
			{
				return A6DRIzvI2ti;
			}
			[CompilerGenerated]
			set
			{
				A6DRIzvI2ti = value;
			}
		}

		public MongBangBarPointPreview Dot
		{
			[CompilerGenerated]
			get
			{
				return oMCRyVd5wSy;
			}
			[CompilerGenerated]
			set
			{
				oMCRyVd5wSy = value;
			}
		}

		internal static bool zpvCk22Ze7F6q5GlA0Zg()
		{
			return q1mXWT2ZiR2pdUnKnpuY == null;
		}
	}

	private readonly AutoDimMongBangViewModel Gmei2sym9AH;

	private double a41i2HQauDF = 1.0;

	private double j8Ii2USPtAc;

	private double w0Qi2Lowhcu;

	private double PX8i2CiSxyo = 0.18;

	private double AaFi2irUwbZ;

	private double N2si2e9UURT;

	private bool AJUi2l3dPDW;

	private Point GxPi2M8HIvk;

	private MongBangPreviewSection b4wi29AFFxT;

	private readonly List<WTT7T0RIpUWLpgr8N3dW> boii2xwQlxJ = new List<WTT7T0RIpUWLpgr8N3dW>();

	private bool D7ni2mjmu7v;

	internal static object YIb85HQsu0ylEY45p1kj;

	public AutoDimMongBangWindow(AutoDimMongBangViewModel autoDimMongBangViewModel_1)
	{
		InitializeComponent();
		Gmei2sym9AH = autoDimMongBangViewModel_1;
		DataContext = autoDimMongBangViewModel_1;
		autoDimMongBangViewModel_1.CloseAction = () =>
		{
			Close();
		};
		autoDimMongBangViewModel_1.PreviewInvalidated += g3bi0uD8W3f;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			qOAi0E1J2WQ(bool_3: true);
		};
	}

	private void g3bi0uD8W3f()
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			bool bool_ = b4wi29AFFxT != Gmei2sym9AH?.SelectedPreviewSection;
			qOAi0E1J2WQ(bool_);
		}), Array.Empty<object>());
	}

	private void H73i01UMcn0(object sender, SizeChangedEventArgs e)
	{
		qOAi0E1J2WQ(bool_3: false);
	}

	private void S6si07MUKMO(object sender, RoutedEventArgs e)
	{
		a41i2HQauDF = 1.0;
		j8Ii2USPtAc = 0.0;
		w0Qi2Lowhcu = 0.0;
		qOAi0E1J2WQ(bool_3: true);
	}

	private void taCi0OZmDJX(object sender, MouseWheelEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas != null)
		{
			Point position = e.GetPosition((IInputElement)PreviewCanvas);
			double num = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
			double num2 = Math.Max(0.4, Math.Min(5.0, a41i2HQauDF * num));
			if (Math.Abs(num2 - a41i2HQauDF) >= 0.0001)
			{
				double actualWidth = ((FrameworkElement)PreviewCanvas).ActualWidth;
				double actualHeight = ((FrameworkElement)PreviewCanvas).ActualHeight;
				double num3 = actualWidth * 0.5 + j8Ii2USPtAc;
				double num4 = actualHeight * 0.5 + w0Qi2Lowhcu;
				j8Ii2USPtAc = position.X - actualWidth * 0.5 - (position.X - num3) * (num2 / a41i2HQauDF);
				w0Qi2Lowhcu = position.Y - actualHeight * 0.5 - (position.Y - num4) * (num2 / a41i2HQauDF);
				a41i2HQauDF = num2;
				qOAi0E1J2WQ(bool_3: false);
				e.Handled = true;
			}
		}
	}

	private void RXii0qvYTir(object sender, MouseButtonEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null || Gmei2sym9AH == null)
		{
			return;
		}
		Point IdRRyHLW1hZ = e.GetPosition((IInputElement)PreviewCanvas);
		if (e.ChangedButton == MouseButton.Left)
		{
			WTT7T0RIpUWLpgr8N3dW wTT7T0RIpUWLpgr8N3dW = boii2xwQlxJ.OrderBy((WTT7T0RIpUWLpgr8N3dW h) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				Vector val = h.ScreenCenter - IdRRyHLW1hZ;
				return val.Length;
			}).FirstOrDefault((WTT7T0RIpUWLpgr8N3dW h) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				Vector val = h.ScreenCenter - IdRRyHLW1hZ;
				return val.Length <= h.HitRadius;
			});
			if (wTT7T0RIpUWLpgr8N3dW != null && wTT7T0RIpUWLpgr8N3dW.Dot != null)
			{
				MongBangPreviewSection selectedPreviewSection = Gmei2sym9AH.SelectedPreviewSection;
				double num = Math.Round(Math.Abs(wTT7T0RIpUWLpgr8N3dW.Dot.OffsetFromOuterMM));
				if (selectedPreviewSection == null || selectedPreviewSection.IsLeftEccentric || selectedPreviewSection.IsRightEccentric)
				{
					Gmei2sym9AH.TagSlabOffsetXMM = num;
				}
				else if (wTT7T0RIpUWLpgr8N3dW.Dot.IsLeftWing)
				{
					Gmei2sym9AH.TagSlabOffsetXMM = ((num >= 1.0) ? (0.0 - num) : (-1.0));
				}
				else
				{
					Gmei2sym9AH.TagSlabOffsetXMM = num;
				}
				e.Handled = true;
				return;
			}
		}
		if (e.ChangedButton == MouseButton.Right || e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Left)
		{
			AJUi2l3dPDW = true;
			GxPi2M8HIvk = IdRRyHLW1hZ;
			((UIElement)PreviewCanvas).CaptureMouse();
		}
	}

	private void Dgui0gxexqM(object sender, MouseEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null)
		{
			return;
		}
		Point f2QRyLkl9Qw = e.GetPosition((IInputElement)PreviewCanvas);
		if (!AJUi2l3dPDW)
		{
			WTT7T0RIpUWLpgr8N3dW wTT7T0RIpUWLpgr8N3dW = boii2xwQlxJ.FirstOrDefault((WTT7T0RIpUWLpgr8N3dW h) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				Vector val2 = h.ScreenCenter - f2QRyLkl9Qw;
				return val2.Length <= h.HitRadius;
			});
			((FrameworkElement)PreviewCanvas).Cursor = ((wTT7T0RIpUWLpgr8N3dW == null) ? Cursors.Arrow : Cursors.Hand);
		}
		else
		{
			Vector val = f2QRyLkl9Qw - GxPi2M8HIvk;
			j8Ii2USPtAc += val.X;
			w0Qi2Lowhcu += val.Y;
			GxPi2M8HIvk = f2QRyLkl9Qw;
			qOAi0E1J2WQ(bool_3: false);
		}
	}

	private void xSfi0aeIB0I(object sender, MouseButtonEventArgs e)
	{
		if (AJUi2l3dPDW)
		{
			AJUi2l3dPDW = false;
			((UIElement)PreviewCanvas)?.ReleaseMouseCapture();
		}
	}

	private Point u6fi0KTyZXc(double double_6, double double_7, double double_8, double double_9)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		double num = PX8i2CiSxyo * a41i2HQauDF;
		double num2 = double_8 * 0.5 + j8Ii2USPtAc + (double_6 - AaFi2irUwbZ) * num;
		double num3 = double_9 * 0.5 + w0Qi2Lowhcu - (double_7 - N2si2e9UURT) * num;
		return new Point(num2, num3);
	}

	private void qOAi0E1J2WQ(bool bool_3)
	{
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_1688: Unknown result type (might be due to invalid IL or missing references)
		//IL_168d: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_13bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_141c: Unknown result type (might be due to invalid IL or missing references)
		//IL_143f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1253: Unknown result type (might be due to invalid IL or missing references)
		//IL_1258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9f: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null || Gmei2sym9AH == null)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)PreviewCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)PreviewCanvas).ActualHeight;
		if (!(actualWidth >= 40.0) || actualHeight < 40.0)
		{
			return;
		}
		((Panel)PreviewCanvas).Children.Clear();
		boii2xwQlxJ.Clear();
		MongBangPreviewSection mongBangPreviewSection = Gmei2sym9AH.SelectedPreviewSection ?? Gmei2sym9AH.PreviewSections.FirstOrDefault();
		if (mongBangPreviewSection == null)
		{
			return;
		}
		if (bool_3)
		{
			b4wi29AFFxT = mongBangPreviewSection;
			a41i2HQauDF = 1.0;
			j8Ii2USPtAc = 0.0;
			w0Qi2Lowhcu = 0.0;
		}
		double num = (mongBangPreviewSection.HasBlinding ? Math.Min(mongBangPreviewSection.FootingMinX, mongBangPreviewSection.BlindingMinX) : mongBangPreviewSection.FootingMinX);
		double num2 = (mongBangPreviewSection.HasBlinding ? Math.Max(mongBangPreviewSection.FootingMaxX, mongBangPreviewSection.BlindingMaxX) : mongBangPreviewSection.FootingMaxX);
		double num3 = ((!mongBangPreviewSection.HasBlinding) ? mongBangPreviewSection.FootingBotY : Math.Min(mongBangPreviewSection.FootingBotY, mongBangPreviewSection.BlindingBotY));
		double stemTopY = mongBangPreviewSection.StemTopY;
		double num4 = 420.0;
		double num5 = 460.0;
		double num6 = 260.0;
		double num7 = Math.Max(520.0, Math.Abs(Gmei2sym9AH.DimOffsetYMM) + 220.0);
		double num8 = Math.Max(600.0, num2 - num + num4 + num5);
		double num9 = Math.Max(600.0, stemTopY - num3 + num6 + num7);
		AaFi2irUwbZ = (num - 189.0 + num2 + 207.0) * 0.5;
		N2si2e9UURT = (num3 - num7 * 0.55 + stemTopY + 91.0) * 0.5;
		PX8i2CiSxyo = Math.Min((actualWidth - 24.0) / num8, (actualHeight - 24.0) / num9);
		if (!(PX8i2CiSxyo > 0.01))
		{
			PX8i2CiSxyo = 0.15;
		}
		ye3i04MHoHn(actualWidth, actualHeight);
		if (mongBangPreviewSection.HasBlinding && !(mongBangPreviewSection.BlindingBotY >= mongBangPreviewSection.FootingBotY - 5.0))
		{
			Point val = u6fi0KTyZXc(mongBangPreviewSection.BlindingMinX, mongBangPreviewSection.FootingBotY, actualWidth, actualHeight);
			Point val2 = u6fi0KTyZXc(mongBangPreviewSection.BlindingMaxX, mongBangPreviewSection.BlindingBotY, actualWidth, actualHeight);
			Rectangle element = new Rectangle
			{
				Width = Math.Max(2.0, Math.Abs(val2.X - val.X)),
				Height = Math.Max(2.0, Math.Abs(val2.Y - val.Y)),
				Fill = new SolidColorBrush(Color.FromArgb(45, 148, 163, 184)),
				Stroke = new SolidColorBrush(Color.FromRgb(148, 163, 184)),
				StrokeThickness = 1.1
			};
			Canvas.SetLeft(element, Math.Min(val.X, val2.X));
			Canvas.SetTop(element, Math.Min(val.Y, val2.Y));
			((Panel)PreviewCanvas).Children.Add(element);
			int num10 = 12;
			double num11 = (mongBangPreviewSection.BlindingMaxX - mongBangPreviewSection.BlindingMinX) / 13.0;
			double num12 = (mongBangPreviewSection.FootingBotY + mongBangPreviewSection.BlindingBotY) * 0.5;
			for (int i = 1; i <= num10; i++)
			{
				double double_ = mongBangPreviewSection.BlindingMinX + (double)i * num11;
				double double_2 = num12 + ((i % 2 != 0) ? (-14.0) : 14.0);
				Point val3 = u6fi0KTyZXc(double_, double_2, actualWidth, actualHeight);
				Polygon element2 = new Polygon
				{
					Points = new PointCollection
					{
						new Point(val3.X - 2.5, val3.Y + 2.0),
						new Point(val3.X + 2.5, val3.Y + 2.0),
						new Point(val3.X, val3.Y - 2.5)
					},
					Stroke = new SolidColorBrush(Color.FromArgb(140, 148, 163, 184)),
					StrokeThickness = 0.8
				};
				((Panel)PreviewCanvas).Children.Add(element2);
			}
		}
		if (mongBangPreviewSection.ProfilePolygon != null && mongBangPreviewSection.ProfilePolygon.Count >= 3)
		{
			Polygon polygon = new Polygon
			{
				Fill = new SolidColorBrush(Color.FromArgb(70, 56, 68, 92)),
				Stroke = new SolidColorBrush(Color.FromRgb(226, 232, 240)),
				StrokeThickness = 1.75,
				StrokeLineJoin = PenLineJoin.Round
			};
			foreach (MongBangPreviewPoint item in mongBangPreviewSection.ProfilePolygon)
			{
				polygon.Points.Add(u6fi0KTyZXc(item.X, item.Y, actualWidth, actualHeight));
			}
			((Panel)PreviewCanvas).Children.Add(polygon);
		}
		double double_3 = (mongBangPreviewSection.StemLeftX + mongBangPreviewSection.StemRightX) * 0.5;
		bWLi0pOjGl2(u6fi0KTyZXc(double_3, mongBangPreviewSection.StemTopY + 95.0, actualWidth, actualHeight), u6fi0KTyZXc(double_3, num3 - 95.0, actualWidth, actualHeight), new SolidColorBrush(Color.FromArgb(110, 148, 163, 184)), 0.9, new DoubleCollection { 6.0, 3.0, 1.5, 3.0 });
		foreach (MongBangStirrupPreview stirrup in mongBangPreviewSection.Stirrups)
		{
			Point val4 = u6fi0KTyZXc(stirrup.MinX, stirrup.MaxY, actualWidth, actualHeight);
			Point val5 = u6fi0KTyZXc(stirrup.MaxX, stirrup.MinY, actualWidth, actualHeight);
			Rectangle element3 = new Rectangle
			{
				Width = Math.Max(4.0, Math.Abs(val5.X - val4.X)),
				Height = Math.Max(4.0, Math.Abs(val5.Y - val4.Y)),
				Stroke = new SolidColorBrush(Color.FromRgb(96, 165, 250)),
				StrokeThickness = 1.4,
				RadiusX = 3.0,
				RadiusY = 3.0
			};
			Canvas.SetLeft(element3, Math.Min(val4.X, val5.X));
			Canvas.SetTop(element3, Math.Min(val4.Y, val5.Y));
			((Panel)PreviewCanvas).Children.Add(element3);
		}
		if (mongBangPreviewSection.SlabHorizontalBar != null)
		{
			MongBangHookedBarPreview slabHorizontalBar = mongBangPreviewSection.SlabHorizontalBar;
			SolidColorBrush stroke = new SolidColorBrush(Color.FromRgb(56, 189, 248));
			Point value = u6fi0KTyZXc(slabHorizontalBar.MinX, slabHorizontalBar.LeftHookTopY, actualWidth, actualHeight);
			Point value2 = u6fi0KTyZXc(slabHorizontalBar.MinX, slabHorizontalBar.Y, actualWidth, actualHeight);
			Point value3 = u6fi0KTyZXc(slabHorizontalBar.MaxX, slabHorizontalBar.Y, actualWidth, actualHeight);
			Point value4 = u6fi0KTyZXc(slabHorizontalBar.MaxX, slabHorizontalBar.RightHookTopY, actualWidth, actualHeight);
			Polyline element4 = new Polyline
			{
				Stroke = stroke,
				StrokeThickness = 1.8,
				StrokeLineJoin = PenLineJoin.Round,
				Points = new PointCollection { value, value2, value3, value4 }
			};
			((Panel)PreviewCanvas).Children.Add(element4);
		}
		bool Gn9RyiETsZ8;
		if (mongBangPreviewSection.IsRightEccentric)
		{
			Gn9RyiETsZ8 = false;
		}
		else if (mongBangPreviewSection.IsLeftEccentric)
		{
			Gn9RyiETsZ8 = true;
		}
		else if (!(Gmei2sym9AH.TagSlabOffsetXMM < -0.001))
		{
			if (Gmei2sym9AH.TagSlabOffsetXMM <= 0.001)
			{
				Gn9RyiETsZ8 = false;
			}
			else
			{
				Gn9RyiETsZ8 = false;
			}
		}
		else
		{
			Gn9RyiETsZ8 = true;
		}
		MongBangBarPointPreview mongBangBarPointPreview2 = null;
		if (mongBangPreviewSection.SlabDots != null && mongBangPreviewSection.SlabDots.Count > 0)
		{
			List<MongBangBarPointPreview> list = mongBangPreviewSection.SlabDots.Where((MongBangBarPointPreview d) => (!Gn9RyiETsZ8) ? d.IsRightWing : d.IsLeftWing).ToList();
			if (list.Count == 0)
			{
				list = mongBangPreviewSection.SlabDots.ToList();
			}
			List<MongBangBarPointPreview> list2 = (Gn9RyiETsZ8 ? list.OrderBy((MongBangBarPointPreview d) => d.X).ToList() : list.OrderByDescending((MongBangBarPointPreview d) => d.X).ToList());
			if (list2.Count > 0)
			{
				double x = list2[0].X;
				double num13 = ((!Gn9RyiETsZ8) ? (-1.0) : 1.0);
				double eakRylruaad = x + num13 * Math.Abs(Gmei2sym9AH.TagSlabOffsetXMM);
				mongBangBarPointPreview2 = list2.OrderBy((MongBangBarPointPreview d) => Math.Abs(d.X - eakRylruaad)).First();
			}
		}
		if (mongBangPreviewSection.SlabDots != null)
		{
			foreach (MongBangBarPointPreview slabDot in mongBangPreviewSection.SlabDots)
			{
				Point screenCenter = u6fi0KTyZXc(slabDot.X, slabDot.Y, actualWidth, actualHeight);
				bool flag;
				double num14 = ((!(flag = slabDot == mongBangBarPointPreview2)) ? 3.6 : 4.8);
				if (flag)
				{
					Ellipse element5 = new Ellipse
					{
						Width = 15.0,
						Height = 15.0,
						Stroke = new SolidColorBrush(Color.FromRgb(250, 204, 21)),
						StrokeThickness = 1.6,
						Fill = new SolidColorBrush(Color.FromArgb(45, 250, 204, 21))
					};
					Canvas.SetLeft(element5, screenCenter.X - 7.5);
					Canvas.SetTop(element5, screenCenter.Y - 7.5);
					((Panel)PreviewCanvas).Children.Add(element5);
				}
				Ellipse element6 = new Ellipse
				{
					Width = num14 * 2.0,
					Height = num14 * 2.0,
					Fill = (flag ? new SolidColorBrush(Color.FromRgb(250, 204, 21)) : new SolidColorBrush(Color.FromRgb(34, 211, 238))),
					Stroke = new SolidColorBrush(Color.FromRgb(15, 23, 42)),
					StrokeThickness = 0.8,
					ToolTip = $"Chấm #{slabDot.WingOrder} ({((!slabDot.IsLeftWing) ? "Cánh phải" : "Cánh trái")}) | Offset X = {((!slabDot.IsLeftWing) ? slabDot.OffsetFromOuterMM : (0.0 - slabDot.OffsetFromOuterMM)):0} mm"
				};
				Canvas.SetLeft(element6, screenCenter.X - num14);
				Canvas.SetTop(element6, screenCenter.Y - num14);
				((Panel)PreviewCanvas).Children.Add(element6);
				if (slabDot.WingOrder > 0)
				{
					lWmi0tdjVFM($"#{slabDot.WingOrder}", screenCenter.X, screenCenter.Y - 11.0, flag ? Color.FromRgb(250, 204, 21) : Color.FromRgb(148, 163, 184), flag ? 9.5 : 8.5, bool_3: true);
				}
				boii2xwQlxJ.Add(new WTT7T0RIpUWLpgr8N3dW
				{
					ScreenCenter = screenCenter,
					HitRadius = 12.0,
					Dot = slabDot
				});
			}
		}
		if (mongBangPreviewSection.MainGroups != null)
		{
			foreach (MongBangBarRowPreview mainGroup in mongBangPreviewSection.MainGroups)
			{
				Color color = ((!mainGroup.IsSide) ? Color.FromRgb(248, 113, 113) : Color.FromRgb(251, 191, 36));
				foreach (double barX in mainGroup.BarXs)
				{
					Point val6 = u6fi0KTyZXc(barX, mainGroup.Y, actualWidth, actualHeight);
					Ellipse element7 = new Ellipse
					{
						Width = 7.6,
						Height = 7.6,
						Fill = new SolidColorBrush(color),
						Stroke = new SolidColorBrush(Color.FromRgb(15, 23, 42)),
						StrokeThickness = 0.8
					};
					Canvas.SetLeft(element7, val6.X - 3.8);
					Canvas.SetTop(element7, val6.Y - 3.8);
					((Panel)PreviewCanvas).Children.Add(element7);
				}
			}
		}
		bool flag2 = false;
		flag2 = Gmei2sym9AH.MainSideTagPlacementOption == 2 || (Gmei2sym9AH.MainSideTagPlacementOption != 1 && mongBangPreviewSection.IsRightEccentric);
		double num15 = ((Math.Abs(Gmei2sym9AH.TagOffsetMM) <= 1.0) ? 250.0 : Math.Abs(Gmei2sym9AH.TagOffsetMM));
		double num16 = ((Gmei2sym9AH.OuterTagGapMM <= 1.0) ? 90.0 : Gmei2sym9AH.OuterTagGapMM);
		if (Gmei2sym9AH.IsCreateMainTag && mongBangPreviewSection.MainGroups != null)
		{
			foreach (MongBangBarRowPreview item2 in mongBangPreviewSection.MainGroups.Where((MongBangBarRowPreview mongBangBarRowPreview2) => !mongBangBarRowPreview2.IsSide))
			{
				if (item2.BarXs == null || item2.BarXs.Count == 0)
				{
					continue;
				}
				double double_4;
				if (!item2.IsTopOuter)
				{
					if (!item2.IsBotOuter)
					{
						double num17 = ((Math.Abs(Gmei2sym9AH.TagSideOffsetYMM) <= 1.0) ? 35.0 : Math.Abs(Gmei2sym9AH.TagSideOffsetYMM));
						double num18 = (mongBangPreviewSection.StemTopY + mongBangPreviewSection.FootingBotY) * 0.5;
						double_4 = ((item2.Y < num18) ? (item2.Y - num17) : (item2.Y + num17));
					}
					else
					{
						double_4 = num3 - num16;
					}
				}
				else
				{
					double_4 = mongBangPreviewSection.StemTopY + num16;
				}
				double double_5 = ((!flag2) ? (mongBangPreviewSection.StemRightX + num15) : (mongBangPreviewSection.StemLeftX - num15));
				nNmi0o6U1Zk(item2.BarXs, item2.Y, double_4, double_5, item2.Label, item2.RebarNumber, flag2, Color.FromRgb(226, 232, 240), actualWidth, actualHeight);
			}
		}
		if (Gmei2sym9AH.IsCreateSideTag && mongBangPreviewSection.MainGroups != null)
		{
			foreach (MongBangBarRowPreview item3 in mongBangPreviewSection.MainGroups.Where((MongBangBarRowPreview mongBangBarRowPreview2) => mongBangBarRowPreview2.IsSide))
			{
				if (item3.BarXs != null && item3.BarXs.Count != 0)
				{
					double num19 = ((Math.Abs(Gmei2sym9AH.TagSideOffsetYMM) <= 1.0) ? 35.0 : Math.Abs(Gmei2sym9AH.TagSideOffsetYMM));
					double double_6 = item3.Y + num19;
					double double_7 = (flag2 ? (mongBangPreviewSection.StemLeftX - num15) : (mongBangPreviewSection.StemRightX + num15));
					nNmi0o6U1Zk(item3.BarXs, item3.Y, double_6, double_7, item3.Label, item3.RebarNumber, flag2, Color.FromRgb(251, 191, 36), actualWidth, actualHeight);
				}
			}
		}
		if (Gmei2sym9AH.IsCreateStirrupTag && mongBangPreviewSection.Stirrups != null && mongBangPreviewSection.Stirrups.Count > 0)
		{
			bool flag3 = Gmei2sym9AH.StirrupTagPlacementOption switch
			{
				4 => false, 
				1 => mongBangPreviewSection.IsRightEccentric || (!mongBangPreviewSection.IsLeftEccentric && !flag2), 
				3 => true, 
				_ => !flag2, 
			};
			MongBangStirrupPreview mongBangStirrupPreview2 = mongBangPreviewSection.Stirrups[0];
			double num20 = ((!flag3) ? mongBangStirrupPreview2.MaxX : mongBangStirrupPreview2.MinX);
			double num21 = (mongBangStirrupPreview2.MinY + mongBangStirrupPreview2.MaxY) * 0.52;
			double double_8 = ((!flag3) ? (mongBangPreviewSection.StemRightX + num15 * 0.85) : (mongBangPreviewSection.StemLeftX - num15 * 0.85));
			nrui0k5C5cI(num20, num21, num20, num21, double_8, num21, mongBangStirrupPreview2.Label, mongBangStirrupPreview2.RebarNumber, flag3, Color.FromRgb(147, 197, 253), actualWidth, actualHeight);
		}
		if (Gmei2sym9AH.IsCreateSlabTag)
		{
			double num22 = ((mongBangPreviewSection.SlabHorizontalBar != null) ? mongBangPreviewSection.SlabHorizontalBar.Y : (mongBangPreviewSection.FootingBotY + 40.0));
			if (mongBangBarPointPreview2 != null && !(mongBangBarPointPreview2.Y >= num22))
			{
				num22 = mongBangBarPointPreview2.Y;
			}
			double num23 = Math.Max(120.0, Math.Abs(Gmei2sym9AH.TagSlabShoulderLengthMM));
			double num24 = Math.Abs(Gmei2sym9AH.TagSlabLeaderGapMM);
			double num25 = (Gn9RyiETsZ8 ? 1.0 : (-1.0));
			double num26 = num22 + Gmei2sym9AH.TagSlabDotOffsetYMM;
			double num27 = num22 + Gmei2sym9AH.TagSlabOffsetYMM;
			if (mongBangBarPointPreview2 != null)
			{
				double x2 = mongBangBarPointPreview2.X;
				double double_9 = x2 + (Gn9RyiETsZ8 ? (0.0 - num23) : num23);
				nrui0k5C5cI(mongBangBarPointPreview2.X, mongBangBarPointPreview2.Y, x2, num26, double_9, num26, mongBangBarPointPreview2.Label, string.IsNullOrEmpty(mongBangBarPointPreview2.RebarNumber) ? "2" : mongBangBarPointPreview2.RebarNumber, Gn9RyiETsZ8, Color.FromRgb(250, 204, 21), actualWidth, actualHeight);
			}
			if (mongBangPreviewSection.SlabHorizontalBar != null)
			{
				MongBangHookedBarPreview slabHorizontalBar2 = mongBangPreviewSection.SlabHorizontalBar;
				double num28 = (Gn9RyiETsZ8 ? (slabHorizontalBar2.MinX + 20.0) : Math.Max(slabHorizontalBar2.MinX + 20.0, mongBangPreviewSection.StemRightX - 25.0));
				double num29 = ((!Gn9RyiETsZ8) ? (slabHorizontalBar2.MaxX - 20.0) : Math.Min(slabHorizontalBar2.MaxX - 20.0, mongBangPreviewSection.StemLeftX + 25.0));
				if (!(num28 <= num29))
				{
					num28 = slabHorizontalBar2.MinX + 20.0;
					num29 = slabHorizontalBar2.MaxX - 20.0;
				}
				double num30 = (Gn9RyiETsZ8 ? num28 : num29);
				double val7 = ((mongBangBarPointPreview2 != null) ? (mongBangBarPointPreview2.X + num25 * num24) : (num30 + num25 * Math.Abs(Gmei2sym9AH.TagSlabOffsetXMM)));
				double num31 = Math.Max(num28, Math.Min(num29, val7));
				bool flag4 = !Gn9RyiETsZ8;
				double double_10 = num31 + ((!flag4) ? num23 : (0.0 - num23));
				nrui0k5C5cI(num31, slabHorizontalBar2.Y, num31, num27, double_10, num27, slabHorizontalBar2.Label, string.IsNullOrEmpty(slabHorizontalBar2.RebarNumber) ? "1" : slabHorizontalBar2.RebarNumber, flag4, Color.FromRgb(56, 189, 248), actualWidth, actualHeight);
			}
		}
		if (Gmei2sym9AH.IsCreateDim)
		{
			WJgi0F1PiTK(mongBangPreviewSection, num, num2, num3, stemTopY, actualWidth, actualHeight);
		}
		if (Gmei2sym9AH.IsCreateSpotElevation)
		{
			ooni0YSZaNO(mongBangPreviewSection, num, num2, actualWidth, actualHeight);
		}
		if (TxtSelectedDotInfo != null)
		{
			string text = ((!Gn9RyiETsZ8) ? "Cánh Phải" : "Cánh Trái");
			string text2;
			if (mongBangPreviewSection.IsLeftEccentric)
			{
				text2 = "Lệch tâm Trái";
			}
			else
			{
				text2 = (mongBangPreviewSection.IsRightEccentric ? "Lệch tâm Phải" : "Đúng tâm");
			}
			if (mongBangBarPointPreview2 != null)
			{
				TxtSelectedDotInfo.Text = $"Nhận diện: Móng {text2} | Neo Tag tại Chấm #{mongBangBarPointPreview2.WingOrder} ({text}, cách chấm ngoài {mongBangBarPointPreview2.OffsetFromOuterMM:0} mm)";
			}
			else
			{
				TxtSelectedDotInfo.Text = "Nhận diện: Móng " + text2 + " | Tag bản móng đặt bên " + text;
			}
		}
	}

	private void ye3i04MHoHn(double double_6, double double_7)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush brush_ = new SolidColorBrush(Color.FromArgb(18, 148, 163, 184));
		double num = 36.0;
		for (double num2 = 0.0; num2 < double_6; num2 += num)
		{
			bWLi0pOjGl2(new Point(num2, 0.0), new Point(num2, double_7), brush_, 0.7);
		}
		for (double num3 = 0.0; num3 < double_7; num3 += num)
		{
			bWLi0pOjGl2(new Point(0.0, num3), new Point(double_6, num3), brush_, 0.7);
		}
	}

	private void nNmi0o6U1Zk(List<double> list_1, double double_6, double double_7, double double_8, string string_0, string string_1, bool bool_3, Color color_0, double double_9, double double_10)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush brush_ = new SolidColorBrush(color_0);
		double num = list_1.Min();
		double num2 = list_1.Max();
		foreach (double item in list_1)
		{
			Point point_ = u6fi0KTyZXc(item, double_6, double_9, double_10);
			Point point_2 = u6fi0KTyZXc(item, double_7, double_9, double_10);
			bWLi0pOjGl2(point_, point_2, brush_, 1.0);
			bWLi0pOjGl2(new Point(point_2.X - 3.0, point_2.Y + 3.0), new Point(point_2.X + 3.0, point_2.Y - 3.0), brush_, 1.2);
		}
		double double_11 = ((!bool_3) ? num : num2);
		Point point_3 = u6fi0KTyZXc(double_11, double_7, double_9, double_10);
		Point val = u6fi0KTyZXc(double_8, double_7, double_9, double_10);
		bWLi0pOjGl2(point_3, val, brush_, 1.15);
		G05i0AvbdEg(val, string_0, string_1, bool_3, color_0);
	}

	private void nrui0k5C5cI(double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, string string_0, string string_1, bool bool_3, Color color_0, double double_12, double double_13)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush brush_ = new SolidColorBrush(color_0);
		Point point_ = u6fi0KTyZXc(double_6, double_7, double_12, double_13);
		Point val = u6fi0KTyZXc(double_8, double_9, double_12, double_13);
		Point val2 = u6fi0KTyZXc(double_10, double_11, double_12, double_13);
		bWLi0pOjGl2(new Point(point_.X - 3.0, point_.Y + 3.0), new Point(point_.X + 3.0, point_.Y - 3.0), brush_, 1.3);
		bWLi0pOjGl2(point_, val, brush_, 1.15);
		bWLi0pOjGl2(val, val2, brush_, 1.15);
		G05i0AvbdEg(val2, string_0, string_1, bool_3, color_0);
	}

	private void G05i0AvbdEg(Point point_1, string string_0, string string_1, bool bool_3, Color color_0)
	{
		SolidColorBrush stroke = new SolidColorBrush(color_0);
		double num = 8.5;
		double num2 = (bool_3 ? (point_1.X - num) : (point_1.X + num));
		double y = point_1.Y;
		Ellipse element = new Ellipse
		{
			Width = num * 2.0,
			Height = num * 2.0,
			Stroke = stroke,
			StrokeThickness = 1.2,
			Fill = new SolidColorBrush(Color.FromRgb(20, 21, 27))
		};
		Canvas.SetLeft(element, num2 - num);
		Canvas.SetTop(element, y - num);
		((Panel)PreviewCanvas).Children.Add(element);
		lWmi0tdjVFM(string.IsNullOrEmpty(string_1) ? "1" : string_1, num2, y, color_0, 9.5, bool_3: true);
		double double_ = ((!bool_3) ? (point_1.X - 26.0) : (point_1.X + 26.0));
		lWmi0tdjVFM(string_0 ?? "", double_, point_1.Y - 9.0, color_0, 9.5, bool_3: true);
	}

	private void WJgi0F1PiTK(MongBangPreviewSection mongBangPreviewSection_1, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11)
	{
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_085f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0864: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		Color color = Color.FromRgb(165, 180, 202);
		SolidColorBrush brush_ = new SolidColorBrush(color);
		SolidColorBrush brush_2 = new SolidColorBrush(Color.FromArgb(110, 165, 180, 202));
		if (mongBangPreviewSection_1.DimXs != null && mongBangPreviewSection_1.DimXs.Count >= 2)
		{
			double num = Math.Max(Math.Abs(Gmei2sym9AH.DimOffsetYMM), 340.0);
			double num2 = double_8 - num;
			double double_12 = num2 - 120.0;
			foreach (double dimX in mongBangPreviewSection_1.DimXs)
			{
				Point point_ = u6fi0KTyZXc(dimX, double_8 - 15.0, double_10, double_11);
				Point point_2 = u6fi0KTyZXc(dimX, num2 - 25.0, double_10, double_11);
				bWLi0pOjGl2(point_, point_2, brush_2, 0.8);
				Point val = u6fi0KTyZXc(dimX, num2, double_10, double_11);
				bWLi0pOjGl2(new Point(val.X - 3.5, val.Y + 3.5), new Point(val.X + 3.5, val.Y - 3.5), brush_, 1.2);
			}
			bWLi0pOjGl2(u6fi0KTyZXc(mongBangPreviewSection_1.DimXs.First(), num2, double_10, double_11), u6fi0KTyZXc(mongBangPreviewSection_1.DimXs.Last(), num2, double_10, double_11), brush_, 1.0);
			for (int i = 0; i < mongBangPreviewSection_1.DimXs.Count - 1; i++)
			{
				double num3 = Math.Round(mongBangPreviewSection_1.DimXs[i + 1] - mongBangPreviewSection_1.DimXs[i]);
				if (num3 >= 5.0)
				{
					Point val2 = u6fi0KTyZXc((mongBangPreviewSection_1.DimXs[i] + mongBangPreviewSection_1.DimXs[i + 1]) * 0.5, num2, double_10, double_11);
					lWmi0tdjVFM($"{num3:0}", val2.X, val2.Y - 8.0, color, 9.0, bool_3: false);
				}
			}
			if (mongBangPreviewSection_1.DimXs.Count > 2)
			{
				double footingMinX = mongBangPreviewSection_1.FootingMinX;
				double footingMaxX = mongBangPreviewSection_1.FootingMaxX;
				Point point_3 = u6fi0KTyZXc(footingMinX, double_12, double_10, double_11);
				Point point_4 = u6fi0KTyZXc(footingMaxX, double_12, double_10, double_11);
				bWLi0pOjGl2(u6fi0KTyZXc(footingMinX, num2, double_10, double_11), new Point(point_3.X, point_3.Y + 6.0), brush_2, 0.8);
				bWLi0pOjGl2(u6fi0KTyZXc(footingMaxX, num2, double_10, double_11), new Point(point_4.X, point_4.Y + 6.0), brush_2, 0.8);
				bWLi0pOjGl2(point_3, point_4, brush_, 1.0);
				bWLi0pOjGl2(new Point(point_3.X - 3.5, point_3.Y + 3.5), new Point(point_3.X + 3.5, point_3.Y - 3.5), brush_, 1.2);
				bWLi0pOjGl2(new Point(point_4.X - 3.5, point_4.Y + 3.5), new Point(point_4.X + 3.5, point_4.Y - 3.5), brush_, 1.2);
				lWmi0tdjVFM($"{Math.Round(footingMaxX - footingMinX):0}", (point_3.X + point_4.X) * 0.5, point_3.Y - 8.0, color, 9.5, bool_3: true);
			}
		}
		if (mongBangPreviewSection_1.DimYs == null || mongBangPreviewSection_1.DimYs.Count < 2)
		{
			return;
		}
		bool flag = !mongBangPreviewSection_1.IsLeftEccentric;
		double num4 = Math.Max(Math.Abs(Gmei2sym9AH.DimOffsetXMM), 120.0);
		double num5 = (flag ? (double_7 + num4) : (double_6 - num4));
		double double_13 = ((!flag) ? (num5 - 115.0) : (num5 + 115.0));
		foreach (double dimY in mongBangPreviewSection_1.DimYs)
		{
			double double_14 = ((!flag) ? double_6 : double_7);
			Point point_5 = u6fi0KTyZXc(double_14, dimY, double_10, double_11);
			Point point_6 = u6fi0KTyZXc(num5, dimY, double_10, double_11);
			bWLi0pOjGl2(point_5, point_6, brush_2, 0.8);
			bWLi0pOjGl2(new Point(point_6.X - 3.5, point_6.Y + 3.5), new Point(point_6.X + 3.5, point_6.Y - 3.5), brush_, 1.2);
		}
		bWLi0pOjGl2(u6fi0KTyZXc(num5, mongBangPreviewSection_1.DimYs.First(), double_10, double_11), u6fi0KTyZXc(num5, mongBangPreviewSection_1.DimYs.Last(), double_10, double_11), brush_, 1.0);
		for (int j = 0; j < mongBangPreviewSection_1.DimYs.Count - 1; j++)
		{
			double num6 = Math.Round(mongBangPreviewSection_1.DimYs[j + 1] - mongBangPreviewSection_1.DimYs[j]);
			if (!(num6 < 5.0))
			{
				Point val3 = u6fi0KTyZXc(num5, (mongBangPreviewSection_1.DimYs[j] + mongBangPreviewSection_1.DimYs[j + 1]) * 0.5, double_10, double_11);
				lWmi0tdjVFM($"{num6:0}", val3.X - 12.0, val3.Y, color, 9.0, bool_3: false);
			}
		}
		if (mongBangPreviewSection_1.DimYs.Count > 2)
		{
			double footingBotY = mongBangPreviewSection_1.FootingBotY;
			double stemTopY = mongBangPreviewSection_1.StemTopY;
			Point val4 = u6fi0KTyZXc(double_13, footingBotY, double_10, double_11);
			Point point_7 = u6fi0KTyZXc(double_13, stemTopY, double_10, double_11);
			bWLi0pOjGl2(u6fi0KTyZXc(num5, footingBotY, double_10, double_11), val4, brush_2, 0.8);
			bWLi0pOjGl2(u6fi0KTyZXc(num5, stemTopY, double_10, double_11), point_7, brush_2, 0.8);
			bWLi0pOjGl2(val4, point_7, brush_, 1.0);
			bWLi0pOjGl2(new Point(val4.X - 3.5, val4.Y + 3.5), new Point(val4.X + 3.5, val4.Y - 3.5), brush_, 1.2);
			bWLi0pOjGl2(new Point(point_7.X - 3.5, point_7.Y + 3.5), new Point(point_7.X + 3.5, point_7.Y - 3.5), brush_, 1.2);
			lWmi0tdjVFM($"{Math.Round(stemTopY - footingBotY):0}", val4.X + (double)((!flag) ? (-15) : 15), (val4.Y + point_7.Y) * 0.5, color, 9.5, bool_3: true);
		}
	}

	private void ooni0YSZaNO(MongBangPreviewSection mongBangPreviewSection_1, double double_6, double double_7, double double_8, double double_9)
	{
		bool flag = !mongBangPreviewSection_1.IsLeftEccentric;
		double num = ((Math.Abs(Gmei2sym9AH.SpotElevationOffsetXMM) <= 1.0) ? 150.0 : Math.Abs(Gmei2sym9AH.SpotElevationOffsetXMM));
		double double_10 = (flag ? (double_7 + num + 180.0) : (double_6 - num - 180.0));
		MXji0dMVsoV(double_10, mongBangPreviewSection_1.StemTopY, mongBangPreviewSection_1.TopElevationMeters, double_8, double_9);
		MXji0dMVsoV(double_10, mongBangPreviewSection_1.FootingBotY, mongBangPreviewSection_1.BotElevationMeters, double_8, double_9);
	}

	private void MXji0dMVsoV(double double_6, double double_7, double double_8, double double_9, double double_10)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		Color color = Color.FromRgb(196, 181, 253);
		SolidColorBrush solidColorBrush = new SolidColorBrush(color);
		Point val = u6fi0KTyZXc(double_6, double_7, double_9, double_10);
		bWLi0pOjGl2(new Point(val.X - 18.0, val.Y), new Point(val.X + 18.0, val.Y), solidColorBrush, 1.0);
		Polygon element = new Polygon
		{
			Points = new PointCollection
			{
				new Point(val.X, val.Y),
				new Point(val.X - 5.0, val.Y - 6.0),
				new Point(val.X + 5.0, val.Y - 6.0)
			},
			Stroke = solidColorBrush,
			Fill = solidColorBrush,
			StrokeThickness = 1.0
		};
		((Panel)PreviewCanvas).Children.Add(element);
		bWLi0pOjGl2(new Point(val.X, val.Y - 6.0), new Point(val.X + 24.0, val.Y - 6.0), solidColorBrush, 1.0);
		string string_ = ((double_8 < 0.0) ? $"{double_8:0.000}" : $"+{double_8:0.000}");
		lWmi0tdjVFM(string_, val.X + 8.0, val.Y - 15.0, color, 9.0, bool_3: true);
	}

	private void bWLi0pOjGl2(Point point_1, Point point_2, Brush brush_0, double double_6, DoubleCollection doubleCollection_0 = null)
	{
		Line line = new Line
		{
			X1 = point_1.X,
			Y1 = point_1.Y,
			X2 = point_2.X,
			Y2 = point_2.Y,
			Stroke = brush_0,
			StrokeThickness = double_6
		};
		if (doubleCollection_0 != null)
		{
			line.StrokeDashArray = doubleCollection_0;
		}
		((Panel)PreviewCanvas).Children.Add(line);
	}

	private void lWmi0tdjVFM(string string_0, double double_6, double double_7, Color color_0, double double_8, bool bool_3)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(string_0))
		{
			TextBlock textBlock = new TextBlock
			{
				Text = string_0,
				Foreground = new SolidColorBrush(color_0),
				FontSize = double_8,
				FontWeight = ((!bool_3) ? FontWeights.Normal : FontWeights.SemiBold),
				IsHitTestVisible = false
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			Size desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, double_6 - desiredSize.Width * 0.5);
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, double_7 - desiredSize.Height * 0.5);
			((Panel)PreviewCanvas).Children.Add(textBlock);
		}
	}


	[CompilerGenerated]
	private void WB0i0zLNafq()
	{
		Close();
	}

	[CompilerGenerated]
	private void FZIi2V5GQIH(object sender, RoutedEventArgs e)
	{
		qOAi0E1J2WQ(bool_3: true);
	}

	[CompilerGenerated]
	private void T1ei2neCs2K()
	{
		bool bool_ = b4wi29AFFxT != Gmei2sym9AH?.SelectedPreviewSection;
		qOAi0E1J2WQ(bool_);
	}

	internal static bool XuIWDdQs1JF7rir1Q9eK()
	{
		return YIb85HQsu0ylEY45p1kj == null;
	}
}
