using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.mbCtMongCoc;

public partial class MbCtMongCocWindow : BaseWindow, IComponentConnector
{
	private MbCtPreviewModel xRDiOIY0A1T;

	private double AoiiOy6qGUY = 0.15;

	private Point jVqiOSNKAEh = new Point(0.0, 0.0);

	private bool u4viOWl8cZV;

	private Point EA6iO8v6u0G;

	private double H64iO5dAhgU;

	private bool yuQiOuP749f;

	private bool gXNiO1JsgEm;

	internal static object KTaaeCQUXETjQjb5362E;

	public MbCtMongCocWindow(MbCtMongCocViewModel mbCtMongCocViewModel_0)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		MbCtMongCocWindow Q5lR7p8gw8C = this;
		InitializeComponent();
		DataContext = mbCtMongCocViewModel_0;
		mbCtMongCocViewModel_0.CloseAction = () =>
		{
			Q5lR7p8gw8C.Close();
		};
		mbCtMongCocViewModel_0.OnPreviewDataUpdated = (MbCtPreviewModel data) =>
		{
			Q5lR7p8gw8C.xRDiOIY0A1T = data;
			Q5lR7p8gw8C.H64iO5dAhgU = data.RotationAngleDeg;
			if (Q5lR7p8gw8C.BtnRot20 != null)
			{
				((ContentControl)Q5lR7p8gw8C.BtnRot20).Content = ((Math.Abs(data.RotationAngleDeg) <= 0.01) ? "Xoay" : $"{Math.Round(data.RotationAngleDeg, 1)}°");
			}
			if (Q5lR7p8gw8C.TxtPreviewTitle != null)
			{
				Q5lR7p8gw8C.TxtPreviewTitle.Text = data.Title;
			}
			Q5lR7p8gw8C.DnLiOTVhHnE();
			Q5lR7p8gw8C.gK9iOb8uSEo();
		};
		xRDiOIY0A1T = MbCtPreviewModel.fogiuZ1x3wv(H64iO5dAhgU, yuQiOuP749f);
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			Q5lR7p8gw8C.DnLiOTVhHnE();
			Q5lR7p8gw8C.gK9iOb8uSEo();
			mbCtMongCocViewModel_0.R66i14dxr7y();
		};
	}

	private void aEOiO9svrOm(object sender, RoutedEventArgs e)
	{
		yuQiOuP749f = RbTopLayer != null && ((ToggleButton)RbTopLayer).IsChecked == true;
		if (!(DataContext is MbCtMongCocViewModel mbCtMongCocViewModel2))
		{
			xRDiOIY0A1T = MbCtPreviewModel.fogiuZ1x3wv(H64iO5dAhgU, yuQiOuP749f);
			if (TxtPreviewTitle != null)
			{
				TxtPreviewTitle.Text = xRDiOIY0A1T.Title;
			}
			gK9iOb8uSEo();
		}
		else
		{
			mbCtMongCocViewModel2.IsTopLayerPreview = yuQiOuP749f;
		}
	}

	private void BPdiOx8Hr2Q(object sender, RoutedEventArgs e)
	{
		if (DataContext is MbCtMongCocViewModel mbCtMongCocViewModel2)
		{
			mbCtMongCocViewModel2.R66i14dxr7y();
		}
	}

	private void reLiOmc3lJA(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source is TabControl { SelectedIndex: 1 } && DataContext is MbCtMongCocViewModel mbCtMongCocViewModel2)
		{
			mbCtMongCocViewModel2.R66i14dxr7y();
		}
	}

	private void UDuiOjrtafl(object sender, RoutedEventArgs e)
	{
		H64iO5dAhgU = 0.0;
		gK9iOb8uSEo();
	}

	private void LtaiONXs9ra(object sender, RoutedEventArgs e)
	{
		H64iO5dAhgU = ((xRDiOIY0A1T != null && !(Math.Abs(xRDiOIY0A1T.RotationAngleDeg) <= 0.01)) ? xRDiOIY0A1T.RotationAngleDeg : 20.0);
		gK9iOb8uSEo();
	}

	private void VBRiOc4sd0P(object sender, RoutedEventArgs e)
	{
		DnLiOTVhHnE();
		gK9iOb8uSEo();
	}

	private void DnLiOTVhHnE()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas != null && !(((FrameworkElement)PreviewCanvas).ActualWidth <= 0.0) && !(((FrameworkElement)PreviewCanvas).ActualHeight <= 0.0))
		{
			jVqiOSNKAEh = new Point(((FrameworkElement)PreviewCanvas).ActualWidth / 2.0, ((FrameworkElement)PreviewCanvas).ActualHeight / 2.0);
			double num = 3800.0;
			AoiiOy6qGUY = Math.Min(((FrameworkElement)PreviewCanvas).ActualWidth / num, ((FrameworkElement)PreviewCanvas).ActualHeight / num);
			if (AoiiOy6qGUY <= 0.0)
			{
				AoiiOy6qGUY = 0.15;
			}
		}
	}

	private void AihiO3PxQDp(object sender, MouseWheelEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas != null)
		{
			Point position = e.GetPosition((IInputElement)PreviewCanvas);
			double num = ((e.Delta <= 0) ? 0.87 : 1.15);
			jVqiOSNKAEh.X = position.X - (position.X - jVqiOSNKAEh.X) * num;
			jVqiOSNKAEh.Y = position.Y - (position.Y - jVqiOSNKAEh.Y) * num;
			AoiiOy6qGUY *= num;
			gK9iOb8uSEo();
		}
	}

	private void GS3iOZ437Wn(object sender, MouseButtonEventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null)
		{
			return;
		}
		if (e.ClickCount != 2)
		{
			if (e.LeftButton == MouseButtonState.Pressed || e.MiddleButton == MouseButtonState.Pressed)
			{
				u4viOWl8cZV = true;
				EA6iO8v6u0G = e.GetPosition((IInputElement)PreviewCanvas);
				((UIElement)PreviewCanvas).CaptureMouse();
			}
		}
		else
		{
			DnLiOTVhHnE();
			gK9iOb8uSEo();
		}
	}

	private void g7HiOPyj9WM(object sender, MouseEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (u4viOWl8cZV && PreviewCanvas != null)
		{
			Point position = e.GetPosition((IInputElement)PreviewCanvas);
			ref Point reference = ref jVqiOSNKAEh;
			reference.X += position.X - EA6iO8v6u0G.X;
			ref Point reference2 = ref jVqiOSNKAEh;
			reference2.Y += position.Y - EA6iO8v6u0G.Y;
			EA6iO8v6u0G = position;
			gK9iOb8uSEo();
		}
	}

	private void klPiORIQcRP(object sender, MouseButtonEventArgs e)
	{
		if (u4viOWl8cZV)
		{
			u4viOWl8cZV = false;
			((UIElement)PreviewCanvas).ReleaseMouseCapture();
		}
	}

	private void HfEiOJHLabo(object sender, SizeChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Size val = e.PreviousSize;
		if (val.Width == 0.0)
		{
			val = e.NewSize;
			if (val.Width > 0.0)
			{
				DnLiOTVhHnE();
				gK9iOb8uSEo();
			}
		}
	}

	private Point HcciODV715b(double double_2, double double_3)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		double num = (0.0 - H64iO5dAhgU) * Math.PI / 180.0;
		double num2 = double_2 * Math.Cos(num) - double_3 * Math.Sin(num);
		double num3 = double_2 * Math.Sin(num) + double_3 * Math.Cos(num);
		return new Point(jVqiOSNKAEh.X + num2 * AoiiOy6qGUY, jVqiOSNKAEh.Y + num3 * AoiiOy6qGUY);
	}

	private void gK9iOb8uSEo()
	{
		if (PreviewCanvas != null && xRDiOIY0A1T != null)
		{
			((Panel)PreviewCanvas).Children.Clear();
			double double_ = xRDiOIY0A1T.FoundationWidth / 2.0;
			double double_2 = xRDiOIY0A1T.FoundationLength / 2.0;
			double leanConcreteOffset = xRDiOIY0A1T.LeanConcreteOffset;
			RO7iOv964FX();
			MsviOGHNA5W(double_, double_2, leanConcreteOffset);
			zJHiOhOHYVh(double_, double_2);
			kqqiOw9Uhip();
			JwsiO6e1Lre();
			M4xiOr8jede();
			LwqiO2rf9OR();
		}
	}

	private void RO7iOv964FX()
	{
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		double num = 2300.0;
		SolidColorBrush stroke = new SolidColorBrush(Color.FromArgb(120, 148, 163, 184));
		DoubleCollection strokeDashArray = new DoubleCollection { 10.0, 4.0, 2.0, 4.0 };
		foreach (MbCtGridPreview grid in xRDiOIY0A1T.Grids)
		{
			if (!grid.IsVertical)
			{
				Point val = HcciODV715b(0.0 - num, grid.Position);
				Point val2 = HcciODV715b(num, grid.Position);
				((Panel)PreviewCanvas).Children.Add(new Line
				{
					X1 = val.X,
					Y1 = val.Y,
					X2 = val2.X,
					Y2 = val2.Y,
					Stroke = stroke,
					StrokeThickness = 1.0,
					StrokeDashArray = strokeDashArray
				});
				apDiOBEMwTa(0.0 - num - 120.0, grid.Position, grid.Name);
				apDiOBEMwTa(num + 120.0, grid.Position, grid.Name);
			}
			else
			{
				Point val3 = HcciODV715b(grid.Position, 0.0 - num);
				Point val4 = HcciODV715b(grid.Position, num);
				((Panel)PreviewCanvas).Children.Add(new Line
				{
					X1 = val3.X,
					Y1 = val3.Y,
					X2 = val4.X,
					Y2 = val4.Y,
					Stroke = stroke,
					StrokeThickness = 1.0,
					StrokeDashArray = strokeDashArray
				});
				apDiOBEMwTa(grid.Position, 0.0 - num - 120.0, grid.Name);
				apDiOBEMwTa(grid.Position, num + 120.0, grid.Name);
			}
		}
	}

	private void apDiOBEMwTa(double double_2, double double_3, string string_0)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		Point val = HcciODV715b(double_2, double_3);
		double num = 14.0;
		Ellipse element = new Ellipse
		{
			Width = 28.0,
			Height = 28.0,
			Fill = new SolidColorBrush(Color.FromRgb(15, 23, 34)),
			Stroke = new SolidColorBrush(Color.FromRgb(203, 213, 225)),
			StrokeThickness = 1.5
		};
		Canvas.SetLeft(element, val.X - num);
		Canvas.SetTop(element, val.Y - num);
		((Panel)PreviewCanvas).Children.Add(element);
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			Foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
			FontSize = 11.0,
			FontWeight = FontWeights.Bold,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		double x = val.X;
		Size desiredSize = textBlock.DesiredSize;
		Canvas.SetLeft(textBlock, x - desiredSize.Width / 2.0);
		double y = val.Y;
		desiredSize = textBlock.DesiredSize;
		Canvas.SetTop(textBlock, y - desiredSize.Height / 2.0);
		((Panel)PreviewCanvas).Children.Add(textBlock);
	}

	private void MsviOGHNA5W(double double_2, double double_3, double double_4)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Polygon polygon = new Polygon
		{
			Stroke = new SolidColorBrush(Color.FromRgb(71, 85, 105)),
			StrokeThickness = 1.5,
			Fill = new SolidColorBrush(Color.FromArgb(40, 71, 85, 105))
		};
		polygon.Points.Add(HcciODV715b(0.0 - double_2 - double_4, 0.0 - double_3 - double_4));
		polygon.Points.Add(HcciODV715b(double_2 + double_4, 0.0 - double_3 - double_4));
		polygon.Points.Add(HcciODV715b(double_2 + double_4, double_3 + double_4));
		polygon.Points.Add(HcciODV715b(0.0 - double_2 - double_4, double_3 + double_4));
		((Panel)PreviewCanvas).Children.Add(polygon);
	}

	private void zJHiOhOHYVh(double double_2, double double_3)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		Polygon polygon = new Polygon
		{
			Stroke = new SolidColorBrush(Color.FromRgb(13, 148, 136)),
			StrokeThickness = 2.5,
			Fill = new SolidColorBrush(Color.FromArgb(180, 15, 23, 42))
		};
		polygon.Points.Add(HcciODV715b(0.0 - double_2, 0.0 - double_3));
		polygon.Points.Add(HcciODV715b(double_2, 0.0 - double_3));
		polygon.Points.Add(HcciODV715b(double_2, double_3));
		polygon.Points.Add(HcciODV715b(0.0 - double_2, double_3));
		((Panel)PreviewCanvas).Children.Add(polygon);
	}

	private void kqqiOw9Uhip()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush stroke = new SolidColorBrush(Color.FromRgb(148, 163, 184));
		foreach (MbCtBeamPreview intersectingBeam in xRDiOIY0A1T.IntersectingBeams)
		{
			Polygon polygon = new Polygon
			{
				Stroke = stroke,
				StrokeThickness = 1.4,
				Fill = new SolidColorBrush(Color.FromArgb(50, 30, 41, 59))
			};
			polygon.Points.Add(HcciODV715b(intersectingBeam.X, intersectingBeam.Y));
			polygon.Points.Add(HcciODV715b(intersectingBeam.X + intersectingBeam.Width, intersectingBeam.Y));
			polygon.Points.Add(HcciODV715b(intersectingBeam.X + intersectingBeam.Width, intersectingBeam.Y + intersectingBeam.Height));
			polygon.Points.Add(HcciODV715b(intersectingBeam.X, intersectingBeam.Y + intersectingBeam.Height));
			((Panel)PreviewCanvas).Children.Add(polygon);
			if (intersectingBeam.Direction == "Top" || intersectingBeam.Direction == "Bottom")
			{
				double num = ((!(intersectingBeam.Direction == "Top")) ? (intersectingBeam.Y + intersectingBeam.Height - 80.0) : (intersectingBeam.Y + 80.0));
				wWQiOQWc7Yf(intersectingBeam.X, num, intersectingBeam.X + intersectingBeam.Width, num);
			}
			else
			{
				double num2 = ((!(intersectingBeam.Direction == "Left")) ? (intersectingBeam.X + intersectingBeam.Width - 80.0) : (intersectingBeam.X + 80.0));
				wWQiOQWc7Yf(num2, intersectingBeam.Y, num2, intersectingBeam.Y + intersectingBeam.Height);
			}
		}
	}

	private void wWQiOQWc7Yf(double double_2, double double_3, double double_4, double double_5)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		Point value = HcciODV715b(double_2, double_3);
		Point value2 = HcciODV715b(double_4, double_5);
		Point val = new Point((value.X + value2.X) / 2.0, (value.Y + value2.Y) / 2.0);
		double num = value2.X - value.X;
		double num2 = value2.Y - value.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 0.0001)
		{
			double num4 = num / num3;
			double num5 = num2 / num3;
			double num6 = 0.0 - num5;
			double num7 = num4;
			Polyline polyline = new Polyline
			{
				Stroke = new SolidColorBrush(Color.FromRgb(203, 213, 225)),
				StrokeThickness = 1.4
			};
			polyline.Points.Add(value);
			polyline.Points.Add(new Point(val.X - 3.0 * num4 - 5.0 * num6, val.Y - 3.0 * num5 - 5.0 * num7));
			polyline.Points.Add(new Point(val.X + 3.0 * num4 + 5.0 * num6, val.Y + 3.0 * num5 + 5.0 * num7));
			polyline.Points.Add(value2);
			((Panel)PreviewCanvas).Children.Add(polyline);
		}
	}

	private void JwsiO6e1Lre()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush stroke = new SolidColorBrush(Color.FromRgb(56, 189, 248));
		DoubleCollection strokeDashArray = new DoubleCollection { 5.0, 3.0 };
		foreach (MbCtPilePreview pile in xRDiOIY0A1T.Piles)
		{
			Point val = HcciODV715b(pile.X, pile.Y);
			double num = pile.Radius * AoiiOy6qGUY;
			Ellipse element = new Ellipse
			{
				Width = num * 2.0,
				Height = num * 2.0,
				Stroke = stroke,
				StrokeThickness = 1.6,
				StrokeDashArray = strokeDashArray,
				Fill = new SolidColorBrush(Color.FromArgb(25, 56, 189, 248))
			};
			Canvas.SetLeft(element, val.X - num);
			Canvas.SetTop(element, val.Y - num);
			((Panel)PreviewCanvas).Children.Add(element);
			double num2 = num * 1.3;
			((Panel)PreviewCanvas).Children.Add(new Line
			{
				X1 = val.X - num2,
				Y1 = val.Y,
				X2 = val.X + num2,
				Y2 = val.Y,
				Stroke = stroke,
				StrokeThickness = 0.8
			});
			((Panel)PreviewCanvas).Children.Add(new Line
			{
				X1 = val.X,
				Y1 = val.Y - num2,
				X2 = val.X,
				Y2 = val.Y + num2,
				Stroke = stroke,
				StrokeThickness = 0.8
			});
		}
		Rect columnRect = xRDiOIY0A1T.ColumnRect;
		Polygon polygon = new Polygon
		{
			Stroke = new SolidColorBrush(Color.FromRgb(226, 232, 240)),
			StrokeThickness = 1.8,
			Fill = new SolidColorBrush(Color.FromArgb(160, 30, 41, 59))
		};
		polygon.Points.Add(HcciODV715b(columnRect.X, columnRect.Y));
		polygon.Points.Add(HcciODV715b(columnRect.X + columnRect.Width, columnRect.Y));
		polygon.Points.Add(HcciODV715b(columnRect.X + columnRect.Width, columnRect.Y + columnRect.Height));
		polygon.Points.Add(HcciODV715b(columnRect.X, columnRect.Y + columnRect.Height));
		((Panel)PreviewCanvas).Children.Add(polygon);
	}

	private void M4xiOr8jede()
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(217, 70, 239));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromRgb(225, 29, 72));
		SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(239, 68, 68));
		foreach (MbCtRebarPreview rebar in xRDiOIY0A1T.Rebars)
		{
			SolidColorBrush stroke = (rebar.IsTopLayer ? solidColorBrush2 : solidColorBrush);
			Polyline polyline = new Polyline
			{
				Stroke = stroke,
				StrokeThickness = 2.2,
				StrokeLineJoin = PenLineJoin.Round
			};
			if (!rebar.IsTopLayer && !rebar.IsXDirection)
			{
				polyline.StrokeDashArray = new DoubleCollection { 6.0, 3.0 };
			}
			foreach (Point point in rebar.Points)
			{
				Point current2 = point;
				polyline.Points.Add(HcciODV715b(current2.X, current2.Y));
			}
			((Panel)PreviewCanvas).Children.Add(polyline);
			Point val;
			if (rebar.Points.Count >= 4)
			{
				val = rebar.Points[0];
				double x = val.X;
				val = rebar.Points[0];
				Point val2 = HcciODV715b(x, val.Y);
				val = rebar.Points[1];
				double x2 = val.X;
				val = rebar.Points[1];
				Point val3 = HcciODV715b(x2, val.Y);
				val = rebar.Points[2];
				double x3 = val.X;
				val = rebar.Points[2];
				Point val4 = HcciODV715b(x3, val.Y);
				double double_ = Math.Atan2(val3.Y - val2.Y, val3.X - val2.X) * 180.0 / Math.PI;
				double double_2 = Math.Atan2(val4.Y - val3.Y, val4.X - val3.X) * 180.0 / Math.PI;
				us0iOX7oxaB(point_2: new Point((val2.X + val3.X) / 2.0, (val2.Y + val3.Y) / 2.0), string_0: rebar.HookText, brush_0: brush_, double_2: double_);
				us0iOX7oxaB(point_2: new Point((val3.X + val4.X) / 2.0, (val3.Y + val4.Y) / 2.0), string_0: rebar.LengthText, brush_0: brush_, double_2: double_2);
			}
			val = rebar.TagPoint;
			double x4 = val.X;
			val = rebar.TagPoint;
			mxmiO0ZkFmt(x4, val.Y, rebar.TagNumber, rebar.Specification);
		}
	}

	private void us0iOX7oxaB(string string_0, Point point_2, Brush brush_0, double double_2 = 0.0)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			Foreground = brush_0,
			FontSize = 9.5,
			FontWeight = FontWeights.Bold
		};
		if (Math.Abs(double_2) > 0.01)
		{
			double num;
			for (num = double_2; num > 90.0; num -= 180.0)
			{
			}
			for (; num < -90.0; num += 180.0)
			{
			}
			textBlock.LayoutTransform = new RotateTransform(num);
		}
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		double x = point_2.X;
		Size desiredSize = textBlock.DesiredSize;
		Canvas.SetLeft(textBlock, x - desiredSize.Width / 2.0);
		double y = point_2.Y;
		desiredSize = textBlock.DesiredSize;
		Canvas.SetTop(textBlock, y - desiredSize.Height / 2.0);
		((Panel)PreviewCanvas).Children.Add(textBlock);
	}

	private void mxmiO0ZkFmt(double double_2, double double_3, string string_0, string string_1)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		Point val = HcciODV715b(double_2, double_3);
		double num = 10.0;
		Ellipse element = new Ellipse
		{
			Width = 20.0,
			Height = 20.0,
			Fill = new SolidColorBrush(Color.FromRgb(15, 23, 42)),
			Stroke = new SolidColorBrush(Color.FromRgb(203, 213, 225)),
			StrokeThickness = 1.2
		};
		Canvas.SetLeft(element, val.X - num);
		Canvas.SetTop(element, val.Y - num);
		((Panel)PreviewCanvas).Children.Add(element);
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			Foreground = Brushes.White,
			FontSize = 9.0,
			FontWeight = FontWeights.Bold
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		double x = val.X;
		Size desiredSize = textBlock.DesiredSize;
		Canvas.SetLeft(textBlock, x - desiredSize.Width / 2.0);
		double y = val.Y;
		desiredSize = textBlock.DesiredSize;
		Canvas.SetTop(textBlock, y - desiredSize.Height / 2.0);
		((Panel)PreviewCanvas).Children.Add(textBlock);
		TextBlock element2 = new TextBlock
		{
			Text = string_1,
			Foreground = Brushes.White,
			FontSize = 9.5
		};
		Canvas.SetLeft(element2, val.X + num + 4.0);
		Canvas.SetTop(element2, val.Y - 7.0);
		((Panel)PreviewCanvas).Children.Add(element2);
	}

	private void LwqiO2rf9OR()
	{
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush stroke = new SolidColorBrush(Color.FromRgb(148, 163, 184));
		SolidColorBrush stroke2 = new SolidColorBrush(Color.FromRgb(100, 116, 139));
		SolidColorBrush background = new SolidColorBrush(Color.FromArgb(210, 16, 21, 29));
		foreach (MbCtDimensionChain dimensionChain in xRDiOIY0A1T.DimensionChains)
		{
			bool flag = dimensionChain.Side == "Bottom" || dimensionChain.Side == "Top";
			foreach (MbCtDimensionSegment segment in dimensionChain.Segments)
			{
				Point point_;
				Point point_2;
				Point val;
				Point val2;
				if (flag)
				{
					point_ = HcciODV715b(segment.StartCoord, dimensionChain.LineOffset);
					point_2 = HcciODV715b(segment.EndCoord, dimensionChain.LineOffset);
					double double_ = ((dimensionChain.Side == "Bottom") ? (xRDiOIY0A1T.FoundationLength / 2.0) : ((0.0 - xRDiOIY0A1T.FoundationLength) / 2.0));
					val = HcciODV715b(segment.StartCoord, double_);
					val2 = HcciODV715b(segment.EndCoord, double_);
				}
				else
				{
					point_ = HcciODV715b(dimensionChain.LineOffset, segment.StartCoord);
					point_2 = HcciODV715b(dimensionChain.LineOffset, segment.EndCoord);
					double double_2 = ((!(dimensionChain.Side == "Right")) ? ((0.0 - xRDiOIY0A1T.FoundationWidth) / 2.0) : (xRDiOIY0A1T.FoundationWidth / 2.0));
					val = HcciODV715b(double_2, segment.StartCoord);
					val2 = HcciODV715b(double_2, segment.EndCoord);
				}
				((Panel)PreviewCanvas).Children.Add(new Line
				{
					X1 = val.X,
					Y1 = val.Y,
					X2 = point_.X,
					Y2 = point_.Y,
					Stroke = stroke2,
					StrokeThickness = 0.8
				});
				((Panel)PreviewCanvas).Children.Add(new Line
				{
					X1 = val2.X,
					Y1 = val2.Y,
					X2 = point_2.X,
					Y2 = point_2.Y,
					Stroke = stroke2,
					StrokeThickness = 0.8
				});
				((Panel)PreviewCanvas).Children.Add(new Line
				{
					X1 = point_.X,
					Y1 = point_.Y,
					X2 = point_2.X,
					Y2 = point_2.Y,
					Stroke = stroke,
					StrokeThickness = 1.1
				});
				double num = point_2.X - point_.X;
				double num2 = point_2.Y - point_.Y;
				double num3 = Math.Atan2(num2, num);
				double num4 = num3 * 180.0 / Math.PI;
				I79iOf0XHcg(point_, num3);
				I79iOf0XHcg(point_2, num3);
				Point val3 = new Point((point_.X + point_2.X) / 2.0, (point_.Y + point_2.Y) / 2.0);
				double num5 = Math.Sqrt(num * num + num2 * num2);
				if (segment.IsShort && !(num5 <= 0.0001))
				{
					double num6 = num / num5;
					double num7 = num2 / num5;
					double num8 = ((point_.X >= jVqiOSNKAEh.X) ? 14 : (-14));
					val3.X += num6 * num8;
					val3.Y += num7 * num8;
				}
				TextBlock textBlock = new TextBlock
				{
					Text = segment.Text,
					Foreground = Brushes.White,
					FontSize = 9.5,
					FontWeight = FontWeights.Bold,
					Background = background,
					Padding = new Thickness(2.0, 0.0, 2.0, 0.0)
				};
				double num9;
				for (num9 = num4; num9 > 90.0; num9 -= 180.0)
				{
				}
				for (; num9 < -90.0; num9 += 180.0)
				{
				}
				textBlock.LayoutTransform = new RotateTransform(num9);
				textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				double x = val3.X;
				Size desiredSize = textBlock.DesiredSize;
				Canvas.SetLeft(textBlock, x - desiredSize.Width / 2.0);
				double y = val3.Y;
				desiredSize = textBlock.DesiredSize;
				Canvas.SetTop(textBlock, y - desiredSize.Height / 2.0);
				((Panel)PreviewCanvas).Children.Add(textBlock);
			}
		}
	}

	private void I79iOf0XHcg(Point point_2, double double_2)
	{
		SolidColorBrush stroke = new SolidColorBrush(Color.FromRgb(148, 163, 184));
		double num = double_2 + Math.PI / 4.0;
		double num2 = 4.0;
		((Panel)PreviewCanvas).Children.Add(new Line
		{
			X1 = point_2.X - num2 * Math.Cos(num),
			Y1 = point_2.Y - num2 * Math.Sin(num),
			X2 = point_2.X + num2 * Math.Cos(num),
			Y2 = point_2.Y + num2 * Math.Sin(num),
			Stroke = stroke,
			StrokeThickness = 1.3
		});
	}


	internal static bool APNAhHQU0XmUrWT3ntIK()
	{
		return KTaaeCQUXETjQjb5362E == null;
	}
}
