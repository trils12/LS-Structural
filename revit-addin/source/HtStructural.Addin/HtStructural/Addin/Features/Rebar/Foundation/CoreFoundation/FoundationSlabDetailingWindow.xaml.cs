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
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Foundation.Main;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public partial class FoundationSlabDetailingWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.OrthographicCamera jYUsX5oMu1H;
	internal global::System.Windows.Media.Media3D.OrthographicCamera IPwsXWUU1x7;
	private enum Preview3DNavigationMode
	{
		None,
		Orbit,
		Pan
	}

	private Preview3DNavigationMode rJ2srppPnX5;

	private Point sEMsrt18Nic;

	private double pYIsrzh3gDq = -45.0;

	private double pPxsXV0aR66 = 32.0;

	private double RJfsXnpeE2N = 8000.0;

	private Point3D Fg9sXsV9Ody;

	private FoundationItemModel e7LsXHBxoqS;

	private bool zHGsXUaigSY;

	private bool dwOsXLh3O0u = true;

	private string zPxsXCSY1Kc;

	private bool PxUsXi175Gq;

	private Point W0asXeZa6lP;

	private readonly List<UIElement> du3sXll4ce2 = new List<UIElement>();

	private double zprsXMiogjJ = 280.0;

	private double yAqsX9fGChd = 350.0;

	private bool tqDsXxCQQ0Q;

	private string C2KsXm0JppF = "Plan";

	private bool S5fsXjir5Zk = true;

	private bool JMYsXNdtMTh = true;

	private bool EsLsXc5hVgE = true;

	private bool WOpsXTwKVad = true;

	private bool RwksX3EhBc8 = true;

	private bool NujsXZf0mI4 = true;

	private object TW7sXPfXgoo;

	private object HkWsXRYKuwC;

	private object H1hsXJuEA3B;

	private Point NfNsXDiD3Zy;

	private Point wM8sXbTdPCs;

	private bool XVusXvB7I0q;

	private FoundationViewBlockHit L51sXB7MDkZ;

	private Point v97sXGvycfp;

	private bool x3KsXhKnoTk;

	private Rectangle stwsXw3upiI;

	private Point kMTsXQfMEsM;

	private bool sqAsX6U1aoX;

	private Point rEvsXr0dnmR;

	private bool CG8sXXpRoDt;

	private bool Yg0sX1ynCQA;

	private static object gkjKjJwMJ6cCxeVVb1qO;

	public FoundationSlabDetailingWindow()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		InitializeComponent();
		DataContextChanged += UJks6tvTnJn;
		Loaded += Pfbs6g270AL;
		Closed += (object? sender, EventArgs e) =>
		{
			(DataContext as FoundationSlabDetailingViewModel)?.Ulks72b85BH();
		};
	}

	private void Pfbs6g270AL(object sender, RoutedEventArgs e)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		UyHsrHL8XUt();
		if (ElevationCanvas != null)
		{
			((UIElement)ElevationCanvas).MouseMove += gJVs6aqphrL;
			((UIElement)ElevationCanvas).MouseLeave += (object obj, MouseEventArgs e2) =>
			{
				if (Mouse.LeftButton != MouseButtonState.Pressed)
				{
					zPxsXCSY1Kc = null;
				}
				G4Vs6zktyHq();
			};
		}
		FrameworkElement[] array = new FrameworkElement[4]
		{
			(FrameworkElement)PlanCanvasHost,
			(FrameworkElement)SectionXCanvasHost,
			(FrameworkElement)SectionYCanvasHost,
			(FrameworkElement)Preview3DHost
		};
		foreach (FrameworkElement frameworkElement in array)
		{
			if (frameworkElement != null)
			{
				frameworkElement.IsVisibleChanged += Wm2srCWhiUt;
				if (frameworkElement != Preview3DHost)
				{
					frameworkElement.SizeChanged += j4wsriOWuuy;
				}
			}
		}
		UpdateViewModeVisibility();
		AmRsrMjmA74();
	}

	private void gJVs6aqphrL(object sender, MouseEventArgs e)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		if (!(DataContext is FoundationSlabDetailingViewModel foundationSlabDetailingViewModel))
		{
			return;
		}
		Canvas canvas = (Canvas)((sender as Canvas) ?? ElevationCanvas);
		if (foundationSlabDetailingViewModel.SelectedFoundation == null)
		{
			return;
		}
		if (e.LeftButton != MouseButtonState.Pressed && !string.IsNullOrEmpty(zPxsXCSY1Kc))
		{
			zPxsXCSY1Kc = null;
			((UIElement)PlanCanvasHost)?.ReleaseMouseCapture();
		}
		Point position = e.GetPosition(canvas);
		if (!foundationSlabDetailingViewModel.IsPickingTitleBlockRegion && !foundationSlabDetailingViewModel.IsShopPickRegionMode)
		{
			m1Cs6K56ZHV();
			if (!foundationSlabDetailingViewModel.IsShopDrawingMode || !foundationSlabDetailingViewModel.IsShopLayoutDragMode || foundationSlabDetailingViewModel.IsSectionCutPickModeActive || L51sXB7MDkZ != null)
			{
				List<(double, double)> boundaryVertices = foundationSlabDetailingViewModel.SelectedFoundation.BoundaryVertices;
				if (boundaryVertices == null || boundaryVertices.Count < 3)
				{
					canvas.Cursor = Cursors.Arrow;
				}
				else if (!foundationSlabDetailingViewModel.IsPickingSectionX)
				{
					if (!foundationSlabDetailingViewModel.IsPickingSectionY)
					{
						string text = NXps6dpMKky(foundationSlabDetailingViewModel, position.X, position.Y);
						if (string.IsNullOrEmpty(text))
						{
							if (foundationSlabDetailingViewModel.IsShopDrawingMode)
							{
								canvas.Cursor = Cursors.Arrow;
								return;
							}
							int num = eUVs6oeO26k(boundaryVertices, position.X, position.Y);
							canvas.Cursor = ((num < 0) ? Cursors.Arrow : Cursors.Cross);
							return;
						}
						switch (text)
						{
						default:
							canvas.Cursor = Cursors.Hand;
							break;
						case "CutY":
						case "FarY":
							canvas.Cursor = Cursors.SizeWE;
							break;
						case "CutX":
						case "FarX":
							canvas.Cursor = Cursors.SizeNS;
							break;
						}
					}
					else
					{
						canvas.Cursor = Cursors.SizeWE;
					}
				}
				else
				{
					canvas.Cursor = Cursors.SizeNS;
				}
			}
			else
			{
				FoundationViewBlockHit foundationViewBlockHit = foundationSlabDetailingViewModel.rSTs7DhsMdO(position.X, position.Y);
				canvas.Cursor = ((foundationViewBlockHit != null) ? Cursors.SizeAll : Cursors.Arrow);
			}
		}
		else
		{
			canvas.Cursor = Cursors.Cross;
			JUOs64DM0U6(foundationSlabDetailingViewModel, position);
		}
	}

	private void m1Cs6K56ZHV()
	{
		if (ElevationCanvas == null || du3sXll4ce2.Count == 0)
		{
			return;
		}
		foreach (UIElement item in du3sXll4ce2)
		{
			try
			{
				((Panel)ElevationCanvas).Children.Remove(item);
			}
			catch
			{
			}
		}
		du3sXll4ce2.Clear();
	}

	private Point dxns6E8Rb1a(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, Point point_7, out string string_2)
	{
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		string_2 = "";
		if (foundationSlabDetailingViewModel_0 != null && foundationSlabDetailingViewModel_0.SelectedRevitTitleBlock != null)
		{
			double titleBlockCanvasLeftPx = foundationSlabDetailingViewModel_0.TitleBlockCanvasLeftPx;
			double titleBlockCanvasTopPx = foundationSlabDetailingViewModel_0.TitleBlockCanvasTopPx;
			double titleBlockCanvasRightPx = foundationSlabDetailingViewModel_0.TitleBlockCanvasRightPx;
			double titleBlockCanvasBottomPx = foundationSlabDetailingViewModel_0.TitleBlockCanvasBottomPx;
			double num = Math.Max(10.0, titleBlockCanvasRightPx - titleBlockCanvasLeftPx);
			double num2 = Math.Max(10.0, titleBlockCanvasBottomPx - titleBlockCanvasTopPx);
			TitleBlockMetrics selectedRevitTitleBlock = foundationSlabDetailingViewModel_0.SelectedRevitTitleBlock;
			double num3 = Math.Max(1.0, selectedRevitTitleBlock.WidthMm);
			double num4 = Math.Max(1.0, selectedRevitTitleBlock.HeightMm);
			List<(double, double, double, double)> list = new List<(double, double, double, double)>
			{
				(titleBlockCanvasLeftPx, titleBlockCanvasTopPx, titleBlockCanvasRightPx, titleBlockCanvasTopPx),
				(titleBlockCanvasRightPx, titleBlockCanvasTopPx, titleBlockCanvasRightPx, titleBlockCanvasBottomPx),
				(titleBlockCanvasRightPx, titleBlockCanvasBottomPx, titleBlockCanvasLeftPx, titleBlockCanvasBottomPx),
				(titleBlockCanvasLeftPx, titleBlockCanvasBottomPx, titleBlockCanvasLeftPx, titleBlockCanvasTopPx)
			};
			if (selectedRevitTitleBlock.PreviewLinesMm == null || selectedRevitTitleBlock.PreviewLinesMm.Count <= 0)
			{
				if (num3 < num4)
				{
					double num5 = titleBlockCanvasBottomPx - num2 * 0.145;
					list.Add((titleBlockCanvasLeftPx, num5, titleBlockCanvasRightPx, num5));
				}
				else
				{
					double num6 = titleBlockCanvasLeftPx + num * 0.835;
					list.Add((num6, titleBlockCanvasTopPx, num6, titleBlockCanvasBottomPx));
				}
			}
			else
			{
				foreach (var item5 in selectedRevitTitleBlock.PreviewLinesMm)
				{
					double item = titleBlockCanvasLeftPx + item5.X1 / num3 * num;
					double item2 = titleBlockCanvasBottomPx - item5.Y1 / num4 * num2;
					double item3 = titleBlockCanvasLeftPx + item5.X2 / num3 * num;
					double item4 = titleBlockCanvasBottomPx - item5.Y2 / num4 * num2;
					list.Add((item, item2, item3, item4));
				}
			}
			double num7 = 14.0;
			Point result = point_7;
			string text = "";
			foreach (var item6 in list)
			{
				double num8 = Math.Sqrt((point_7.X - item6.Item1) * (point_7.X - item6.Item1) + (point_7.Y - item6.Item2) * (point_7.Y - item6.Item2));
				if (!(num8 >= num7))
				{
					num7 = num8;
					result = new Point(item6.Item1, item6.Item2);
					text = "END";
				}
				double num9 = Math.Sqrt((point_7.X - item6.Item3) * (point_7.X - item6.Item3) + (point_7.Y - item6.Item4) * (point_7.Y - item6.Item4));
				if (num9 < num7)
				{
					num7 = num9;
					result = new Point(item6.Item3, item6.Item4);
					text = "END";
				}
			}
			List<(double, double, double, double)> list2 = list.Where(((double X1, double Y1, double X2, double Y2) s) => !(Math.Abs(s.Y2 - s.Y1) > 2.5) && Math.Abs(s.X2 - s.X1) > 4.0).ToList();
			List<(double, double, double, double)> list3 = list.Where(((double X1, double Y1, double X2, double Y2) s) => !(Math.Abs(s.X2 - s.X1) > 2.5) && Math.Abs(s.Y2 - s.Y1) > 4.0).ToList();
			foreach (var item7 in list2)
			{
				double num10 = (item7.Item2 + item7.Item4) * 0.5;
				double num11 = Math.Min(item7.Item1, item7.Item3) - 2.0;
				double num12 = Math.Max(item7.Item1, item7.Item3) + 2.0;
				foreach (var item8 in list3)
				{
					double num13 = (item8.Item1 + item8.Item3) * 0.5;
					double num14 = Math.Min(item8.Item2, item8.Item4) - 2.0;
					double num15 = Math.Max(item8.Item2, item8.Item4) + 2.0;
					if (num13 >= num11 && num13 <= num12 && num10 >= num14 && num10 <= num15)
					{
						double num16 = Math.Sqrt((point_7.X - num13) * (point_7.X - num13) + (point_7.Y - num10) * (point_7.Y - num10));
						if (num16 < num7)
						{
							num7 = num16;
							result = new Point(num13, num10);
							text = "INT";
						}
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				double num17 = 11.0;
				foreach (var item9 in list)
				{
					double num18 = (item9.Item1 + item9.Item3) * 0.5;
					double num19 = (item9.Item2 + item9.Item4) * 0.5;
					double num20 = Math.Sqrt((point_7.X - num18) * (point_7.X - num18) + (point_7.Y - num19) * (point_7.Y - num19));
					if (num20 < num17)
					{
						num17 = num20;
						result = new Point(num18, num19);
						text = "MID";
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					string_2 = text;
					return result;
				}
				double num21 = 10.0;
				foreach (var item10 in list)
				{
					double num22 = item10.Item3 - item10.Item1;
					double num23 = item10.Item4 - item10.Item2;
					double num24 = num22 * num22 + num23 * num23;
					if (!(num24 < 0.001))
					{
						double num25 = Math.Max(0.0, Math.Min(1.0, ((point_7.X - item10.Item1) * num22 + (point_7.Y - item10.Item2) * num23) / num24));
						double num26 = item10.Item1 + num25 * num22;
						double num27 = item10.Item2 + num25 * num23;
						double num28 = Math.Sqrt((point_7.X - num26) * (point_7.X - num26) + (point_7.Y - num27) * (point_7.Y - num27));
						if (num28 < num21)
						{
							num21 = num28;
							result = new Point(num26, num27);
							text = "NEAR";
						}
					}
				}
				string_2 = text;
				return result;
			}
			string_2 = text;
			return result;
		}
		return point_7;
	}

	private void JUOs64DM0U6(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, Point point_7)
	{
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		if (ElevationCanvas == null || foundationSlabDetailingViewModel_0 == null || (!foundationSlabDetailingViewModel_0.IsPickingTitleBlockRegion && !foundationSlabDetailingViewModel_0.IsShopPickRegionMode))
		{
			m1Cs6K56ZHV();
			return;
		}
		m1Cs6K56ZHV();
		Point val = dxns6E8Rb1a(foundationSlabDetailingViewModel_0, point_7, out var string_);
		Brush stroke = nYisrEHTi8Q("#64FFDA", Brushes.Cyan);
		fKYsrdjS9Tj(new Line
		{
			X1 = 0.0,
			Y1 = val.Y,
			X2 = 1050.0,
			Y2 = val.Y,
			Stroke = stroke,
			StrokeThickness = 0.8,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
		});
		fKYsrdjS9Tj(new Line
		{
			X1 = val.X,
			Y1 = 0.0,
			X2 = val.X,
			Y2 = 620.0,
			Stroke = stroke,
			StrokeThickness = 0.8,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
		});
		if (PxUsXi175Gq)
		{
			double num = Math.Min(W0asXeZa6lP.X, val.X);
			double num2 = Math.Min(W0asXeZa6lP.Y, val.Y);
			double num3 = Math.Max(1.0, Math.Abs(val.X - W0asXeZa6lP.X));
			double num4 = Math.Max(1.0, Math.Abs(val.Y - W0asXeZa6lP.Y));
			Rectangle rectangle = new Rectangle
			{
				Width = num3,
				Height = num4,
				Stroke = nYisrEHTi8Q("#FBBF24", Brushes.Gold),
				StrokeThickness = 1.8,
				StrokeDashArray = new DoubleCollection { 5.0, 3.0 },
				Fill = new SolidColorBrush(Color.FromArgb(36, 251, 191, 36))
			};
			Canvas.SetLeft(rectangle, num);
			Canvas.SetTop(rectangle, num2);
			fKYsrdjS9Tj(rectangle);
			if (foundationSlabDetailingViewModel_0.SelectedRevitTitleBlock != null)
			{
				double num5 = Math.Max(10.0, foundationSlabDetailingViewModel_0.TitleBlockCanvasRightPx - foundationSlabDetailingViewModel_0.TitleBlockCanvasLeftPx);
				double num6 = Math.Max(10.0, foundationSlabDetailingViewModel_0.TitleBlockCanvasBottomPx - foundationSlabDetailingViewModel_0.TitleBlockCanvasTopPx);
				double value = Math.Round(num3 / num5 * foundationSlabDetailingViewModel_0.SelectedRevitTitleBlock.WidthMm, 0);
				double value2 = Math.Round(num4 / num6 * foundationSlabDetailingViewModel_0.SelectedRevitTitleBlock.HeightMm, 0);
				TextBlock textBlock = new TextBlock
				{
					Text = $"Vùng chọn: {value:F0} x {value2:F0} mm",
					Foreground = nYisrEHTi8Q("#FBBF24", Brushes.Gold),
					FontSize = 11.0,
					FontWeight = FontWeights.Bold
				};
				Canvas.SetLeft(textBlock, num + 6.0);
				Canvas.SetTop(textBlock, Math.Max(4.0, num2 - 18.0));
				fKYsrdjS9Tj(textBlock);
			}
		}
		if (string.IsNullOrEmpty(string_))
		{
			return;
		}
		Brush brush = nYisrEHTi8Q("#00E676", Brushes.Lime);
		double num7 = 5.5;
		switch (string_)
		{
		default:
		{
			Polygon uielement_ = new Polygon
			{
				Stroke = nYisrEHTi8Q("#FBBF24", Brushes.Gold),
				StrokeThickness = 1.6,
				Points = new PointCollection
				{
					new Point(val.X, val.Y - num7),
					new Point(val.X + num7, val.Y),
					new Point(val.X, val.Y + num7),
					new Point(val.X - num7, val.Y)
				}
			};
			fKYsrdjS9Tj(uielement_);
			break;
		}
		case "MID":
		{
			Polygon uielement_2 = new Polygon
			{
				Stroke = nYisrEHTi8Q("#38BDF8", Brushes.DeepSkyBlue),
				StrokeThickness = 1.8,
				Points = new PointCollection
				{
					new Point(val.X, val.Y - num7 - 1.0),
					new Point(val.X - num7 - 1.0, val.Y + num7),
					new Point(val.X + num7 + 1.0, val.Y + num7)
				}
			};
			fKYsrdjS9Tj(uielement_2);
			break;
		}
		case "END":
		case "INT":
		{
			Rectangle rectangle2 = new Rectangle
			{
				Width = num7 * 2.0,
				Height = num7 * 2.0,
				Stroke = brush,
				StrokeThickness = 1.8
			};
			Canvas.SetLeft(rectangle2, val.X - num7);
			Canvas.SetTop(rectangle2, val.Y - num7);
			fKYsrdjS9Tj(rectangle2);
			if (string_ == "INT")
			{
				fKYsrdjS9Tj(new Line
				{
					X1 = val.X - num7,
					Y1 = val.Y - num7,
					X2 = val.X + num7,
					Y2 = val.Y + num7,
					Stroke = brush,
					StrokeThickness = 1.5
				});
				fKYsrdjS9Tj(new Line
				{
					X1 = val.X - num7,
					Y1 = val.Y + num7,
					X2 = val.X + num7,
					Y2 = val.Y - num7,
					Stroke = brush,
					StrokeThickness = 1.5
				});
			}
			break;
		}
		}
		TextBlock textBlock2 = new TextBlock
		{
			Text = string_,
			Foreground = brush,
			FontSize = 9.5,
			FontWeight = FontWeights.Bold
		};
		Canvas.SetLeft(textBlock2, val.X + 8.0);
		Canvas.SetTop(textBlock2, val.Y + 6.0);
		fKYsrdjS9Tj(textBlock2);
	}

	private int eUVs6oeO26k(List<(double, double)> list_1, double double_5, double double_6)
	{
		if (DataContext is FoundationSlabDetailingViewModel foundationSlabDetailingViewModel)
		{
			if (foundationSlabDetailingViewModel.SelectedFoundation != null)
			{
				int result = -1;
				double num = 20.0;
				for (int i = 0; i < list_1.Count; i++)
				{
					(double, double) tuple = list_1[i];
					(double, double) tuple2 = list_1[(i + 1) % list_1.Count];
					(double, double) tuple3 = foundationSlabDetailingViewModel.H7Js5GfCwKg(tuple.Item1, tuple.Item2);
					(double, double) tuple4 = foundationSlabDetailingViewModel.H7Js5GfCwKg(tuple2.Item1, tuple2.Item2);
					double num2 = JrEs6psBicL(double_5, double_6, tuple3.Item1, tuple3.Item2, tuple4.Item1, tuple4.Item2);
					if (!(num2 >= num))
					{
						num = num2;
						result = i;
					}
				}
				return result;
			}
			return -1;
		}
		return -1;
	}

	private void HsRs6kCS8KI(object sender, MouseButtonEventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (DataContext is FoundationSlabDetailingViewModel { SelectedFoundation: not null })
		{
			Canvas relativeTo = (Canvas)((sender as Canvas) ?? ElevationCanvas);
			Point position = e.GetPosition(relativeTo);
			obtsr8fJUeL(position);
		}
	}

	private void Cg2s6AUCEbI(object sender, MouseButtonEventArgs e)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Canvas canvas = (Canvas)((sender as Canvas) ?? ElevationCanvas);
		if (!string.IsNullOrEmpty(zPxsXCSY1Kc))
		{
			string string_ = zPxsXCSY1Kc;
			zPxsXCSY1Kc = null;
			canvas?.ReleaseMouseCapture();
			((UIElement)PlanCanvasHost)?.ReleaseMouseCapture();
			if (DataContext is FoundationSlabDetailingViewModel foundationSlabDetailingViewModel && canvas != null)
			{
				Point position = e.GetPosition(canvas);
				foundationSlabDetailingViewModel.rpts7V9orFh(string_, position.X, position.Y, bool_41: true);
			}
		}
	}

	private bool XnWs6FTsuc7(MouseButtonEventArgs mouseButtonEventArgs_0)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (DataContext is FoundationSlabDetailingViewModel foundationSlabDetailingViewModel && ElevationCanvas != null)
		{
			Point position = mouseButtonEventArgs_0.GetPosition((IInputElement)ElevationCanvas);
			if (foundationSlabDetailingViewModel.IsPickingTitleBlockRegion || foundationSlabDetailingViewModel.IsShopPickRegionMode)
			{
				Point w0asXeZa6lP = dxns6E8Rb1a(foundationSlabDetailingViewModel, position, out var _);
				if (!PxUsXi175Gq)
				{
					W0asXeZa6lP = w0asXeZa6lP;
					PxUsXi175Gq = true;
					foundationSlabDetailingViewModel.ConfigStatusMessage = "Đã chọn điểm 1 — Di chuột và click điểm 2 đối diện bên trong khung tên...";
					JUOs64DM0U6(foundationSlabDetailingViewModel, position);
				}
				else
				{
					PxUsXi175Gq = false;
					m1Cs6K56ZHV();
					foundationSlabDetailingViewModel.HUes5fw5Hxk(W0asXeZa6lP.X, W0asXeZa6lP.Y, w0asXeZa6lP.X, w0asXeZa6lP.Y);
				}
				mouseButtonEventArgs_0.Handled = true;
				return true;
			}
			PxUsXi175Gq = false;
			m1Cs6K56ZHV();
			if (!foundationSlabDetailingViewModel.IsPickingSectionX)
			{
				if (foundationSlabDetailingViewModel.IsPickingSectionY)
				{
					foundationSlabDetailingViewModel.rpts7V9orFh("MC2", position.X, position.Y, bool_41: true);
					foundationSlabDetailingViewModel.ActiveSectionCutPickTarget = "None";
					mouseButtonEventArgs_0.Handled = true;
					return true;
				}
				string text = NXps6dpMKky(foundationSlabDetailingViewModel, position.X, position.Y);
				if (!(text == "FlipX"))
				{
					if (!(text == "FlipY"))
					{
						if (!string.IsNullOrEmpty(text))
						{
							zPxsXCSY1Kc = text;
							((UIElement)PlanCanvasHost).CaptureMouse();
							mouseButtonEventArgs_0.Handled = true;
							return true;
						}
						return false;
					}
					foundationSlabDetailingViewModel.FlipSectionYCommand?.Execute(null);
					mouseButtonEventArgs_0.Handled = true;
					return true;
				}
				foundationSlabDetailingViewModel.FlipSectionXCommand?.Execute(null);
				mouseButtonEventArgs_0.Handled = true;
				return true;
			}
			foundationSlabDetailingViewModel.rpts7V9orFh("MC1", position.X, position.Y, bool_41: true);
			foundationSlabDetailingViewModel.ActiveSectionCutPickTarget = "None";
			mouseButtonEventArgs_0.Handled = true;
			return true;
		}
		return false;
	}

	private bool qP4s6YG81gk(MouseEventArgs mouseEventArgs_0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(zPxsXCSY1Kc))
		{
			return false;
		}
		if (mouseEventArgs_0 is MouseButtonEventArgs || mouseEventArgs_0.LeftButton != MouseButtonState.Pressed)
		{
			string string_ = zPxsXCSY1Kc;
			zPxsXCSY1Kc = null;
			((UIElement)PlanCanvasHost).ReleaseMouseCapture();
			G4Vs6zktyHq();
			mouseEventArgs_0.Handled = true;
			if (DataContext is FoundationSlabDetailingViewModel foundationSlabDetailingViewModel && ElevationCanvas != null)
			{
				Point position = mouseEventArgs_0.GetPosition((IInputElement)ElevationCanvas);
				foundationSlabDetailingViewModel.rpts7V9orFh(string_, position.X, position.Y, bool_41: true);
			}
			mouseEventArgs_0.Handled = true;
			return true;
		}
		if (DataContext is FoundationSlabDetailingViewModel foundationSlabDetailingViewModel2 && ElevationCanvas != null)
		{
			Point position2 = mouseEventArgs_0.GetPosition((IInputElement)ElevationCanvas);
			foundationSlabDetailingViewModel2.rpts7V9orFh(zPxsXCSY1Kc, position2.X, position2.Y, bool_41: false);
		}
		mouseEventArgs_0.Handled = true;
		return true;
	}

	private string NXps6dpMKky(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0, double double_5, double double_6)
	{
		FoundationItemModel foundationItemModel = foundationSlabDetailingViewModel_0?.SelectedFoundation;
		if (foundationItemModel == null || !(foundationSlabDetailingViewModel_0.PlanInteractionScale > 1E-06))
		{
			return null;
		}
		bool flag;
		if ((flag = foundationSlabDetailingViewModel_0.IsSectionEditMode || foundationSlabDetailingViewModel_0.IsShopSectionEditMode) || !foundationSlabDetailingViewModel_0.IsShopDrawingMode)
		{
			(double, double) tuple = foundationSlabDetailingViewModel_0.H7Js5GfCwKg(0.0, 0.0);
			(double, double) tuple2 = foundationSlabDetailingViewModel_0.H7Js5GfCwKg(foundationItemModel.Length, foundationItemModel.Width);
			double num = Math.Min(tuple.Item1, tuple2.Item1);
			double num2 = Math.Max(tuple.Item1, tuple2.Item1);
			double num3 = Math.Min(tuple.Item2, tuple2.Item2);
			double num4 = Math.Max(tuple.Item2, tuple2.Item2);
			if (foundationItemModel.ShowSectionCutX)
			{
				double num5 = Math.Max(0.0, Math.Min(foundationItemModel.Width, foundationItemModel.SectionCutV));
				double item = foundationSlabDetailingViewModel_0.H7Js5GfCwKg(0.0, num5).Item2;
				double double_7 = num5 + (double)((foundationItemModel.SectionLookSignX >= 0) ? 1 : (-1)) * Math.Max(150.0, foundationItemModel.SectionFarClipX);
				double item2 = foundationSlabDetailingViewModel_0.H7Js5GfCwKg(0.0, double_7).Item2;
				if (flag && !(double_5 < num - 10.0) && double_5 <= num2 + 10.0 && Math.Abs(double_6 - item2) <= 9.0)
				{
					return "FarX";
				}
				double num6 = Math.Max(28.0, (num2 - num) * 0.35);
				if (double_5 >= num - num6 && double_5 <= num2 + num6 && !(Math.Abs(double_6 - item) > 8.0))
				{
					return "CutX";
				}
			}
			if (foundationItemModel.ShowSectionCutY)
			{
				double num7 = Math.Max(0.0, Math.Min(foundationItemModel.Length, foundationItemModel.SectionCutU));
				double item3 = foundationSlabDetailingViewModel_0.H7Js5GfCwKg(num7, 0.0).Item1;
				double double_8 = num7 + (double)((foundationItemModel.SectionLookSignY >= 0) ? 1 : (-1)) * Math.Max(150.0, foundationItemModel.SectionFarClipY);
				double item4 = foundationSlabDetailingViewModel_0.H7Js5GfCwKg(double_8, 0.0).Item1;
				if (flag && double_6 >= num3 - 10.0 && double_6 <= num4 + 10.0 && Math.Abs(double_5 - item4) <= 9.0)
				{
					return "FarY";
				}
				double num8 = Math.Max(28.0, (num4 - num3) * 0.6);
				if (!(double_6 < num3 - num8) && double_6 <= num4 + num8 && Math.Abs(double_5 - item3) <= 8.0)
				{
					return "CutY";
				}
			}
			return null;
		}
		return null;
	}

	private double JrEs6psBicL(double double_5, double double_6, double double_7, double double_8, double double_9, double double_10)
	{
		double num = double_9 - double_7;
		double num2 = double_10 - double_8;
		double num3 = num * num + num2 * num2;
		if (num3 >= 0.001)
		{
			double num4 = Math.Max(0.0, Math.Min(1.0, ((double_5 - double_7) * num + (double_6 - double_8) * num2) / num3));
			double num5 = double_7 + num4 * num;
			double num6 = double_8 + num4 * num2;
			return Math.Sqrt((double_5 - num5) * (double_5 - num5) + (double_6 - num6) * (double_6 - num6));
		}
		return Math.Sqrt((double_5 - double_7) * (double_5 - double_7) + (double_6 - double_8) * (double_6 - double_8));
	}

	private void UJks6tvTnJn(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue is FoundationSlabDetailingViewModel foundationSlabDetailingViewModel)
		{
			foundationSlabDetailingViewModel.Preview3DChanged -= IYMsrxh4kGf;
			foundationSlabDetailingViewModel.Canvas2DChanged -= mLAsr9Rijyt;
			foundationSlabDetailingViewModel.PropertyChanged -= J5qsrVAmg5F;
		}
		if (e.NewValue is FoundationSlabDetailingViewModel foundationSlabDetailingViewModel2)
		{
			foundationSlabDetailingViewModel2.Preview3DChanged += IYMsrxh4kGf;
			foundationSlabDetailingViewModel2.Canvas2DChanged += mLAsr9Rijyt;
			foundationSlabDetailingViewModel2.PropertyChanged += J5qsrVAmg5F;
			EsLsXc5hVgE = true;
			JMYsXNdtMTh = true;
			S5fsXjir5Zk = true;
			dwOsXLh3O0u = true;
			if (IsLoaded)
			{
				UpdateViewModeVisibility();
				t2IsrLwMe9t();
			}
		}
	}

	private void G4Vs6zktyHq()
	{
		if (ElevationCanvas == null || PlanCanvasHost == null)
		{
			return;
		}
		FoundationSlabDetailingViewModel foundationSlabDetailingViewModel = DataContext as FoundationSlabDetailingViewModel;
		Cursor cursor = Cursors.Arrow;
		if (foundationSlabDetailingViewModel != null)
		{
			if (foundationSlabDetailingViewModel.IsPickingTitleBlockRegion || foundationSlabDetailingViewModel.IsShopPickRegionMode)
			{
				cursor = Cursors.Cross;
			}
			else if (!foundationSlabDetailingViewModel.IsPickingSectionX)
			{
				if (foundationSlabDetailingViewModel.IsPickingSectionY)
				{
					cursor = Cursors.SizeWE;
				}
			}
			else
			{
				cursor = Cursors.SizeNS;
			}
		}
		((FrameworkElement)ElevationCanvas).Cursor = cursor;
		((FrameworkElement)PlanCanvasHost).Cursor = cursor;
	}

	private void J5qsrVAmg5F(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsPreviewLayoutMode" || e.PropertyName == "IsShopDrawingMode" || e.PropertyName == "IsScheduleManagerMode")
		{
			UpdateViewModeVisibility();
			G4Vs6zktyHq();
		}
		else if (e.PropertyName == "IsShopLayoutDragMode" || e.PropertyName == "IsShopSectionEditMode" || e.PropertyName == "IsShopPickRegionMode" || e.PropertyName == "IsPickingTitleBlockRegion" || e.PropertyName == "IsPickingSectionX" || e.PropertyName == "IsPickingSectionY")
		{
			if (DataContext is FoundationSlabDetailingViewModel { IsPickingTitleBlockRegion: false, IsShopPickRegionMode: false })
			{
				PxUsXi175Gq = false;
				m1Cs6K56ZHV();
			}
			G4Vs6zktyHq();
		}
	}

	private void NvKsrnZyJrA(object sender, RoutedEventArgs e)
	{
	}

	private void ufusrsLw52u(object sender, RoutedEventArgs e)
	{
	}

	private void UyHsrHL8XUt()
	{
	}

	private void rw5srUDjJ7G(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: string tag })
		{
			C2KsXm0JppF = tag;
			UpdateViewModeVisibility();
		}
	}

	private void UpdateViewModeVisibility()
	{
		if (PlanViewPanel == null)
		{
			return;
		}
		FoundationSlabDetailingViewModel foundationSlabDetailingViewModel = DataContext as FoundationSlabDetailingViewModel;
		bool num = foundationSlabDetailingViewModel?.IsScheduleManagerMode ?? false;
		bool flag = num;
		bool num2 = !num && (foundationSlabDetailingViewModel?.IsShopDrawingMode ?? false);
		bool flag2 = num2;
		string text = (num2 ? "Plan" : C2KsXm0JppF);
		if (flag)
		{
			if (!tqDsXxCQQ0Q)
			{
				if (LeftMasterColumn == null || !LeftMasterColumn.Width.IsAbsolute || LeftMasterColumn.Width.Value <= 20.0)
				{
					if (LeftMasterColumn != null && !(LeftMasterColumn.ActualWidth <= 20.0))
					{
						zprsXMiogjJ = LeftMasterColumn.ActualWidth;
					}
				}
				else
				{
					zprsXMiogjJ = LeftMasterColumn.Width.Value;
				}
				if (RightInspectorColumn == null || !RightInspectorColumn.Width.IsAbsolute || RightInspectorColumn.Width.Value <= 20.0)
				{
					if (RightInspectorColumn != null && RightInspectorColumn.ActualWidth > 20.0)
					{
						yAqsX9fGChd = RightInspectorColumn.ActualWidth;
					}
				}
				else
				{
					yAqsX9fGChd = RightInspectorColumn.Width.Value;
				}
				tqDsXxCQQ0Q = true;
			}
			if (LeftMasterColumn != null)
			{
				LeftMasterColumn.MinWidth = 0.0;
				LeftMasterColumn.Width = new GridLength(0.0);
			}
			if (RightInspectorColumn != null)
			{
				RightInspectorColumn.MinWidth = 0.0;
				RightInspectorColumn.Width = new GridLength(0.0);
			}
			if (LeftMasterPanel != null)
			{
				((UIElement)LeftMasterPanel).Visibility = Visibility.Collapsed;
			}
			if (LeftGridSplitter != null)
			{
				((UIElement)LeftGridSplitter).Visibility = Visibility.Collapsed;
			}
			if (CenterWorkspaceHost != null)
			{
				((UIElement)CenterWorkspaceHost).Visibility = Visibility.Collapsed;
			}
			if (RightGridSplitter != null)
			{
				((UIElement)RightGridSplitter).Visibility = Visibility.Collapsed;
			}
			if (RightInspectorPanel != null)
			{
				((UIElement)RightInspectorPanel).Visibility = Visibility.Collapsed;
			}
		}
		else
		{
			if (tqDsXxCQQ0Q || (LeftMasterColumn != null && !(LeftMasterColumn.Width.Value >= 1.0)))
			{
				if (LeftMasterColumn != null)
				{
					LeftMasterColumn.MinWidth = 220.0;
					LeftMasterColumn.Width = new GridLength((zprsXMiogjJ <= 100.0) ? 280.0 : zprsXMiogjJ);
				}
				if (RightInspectorColumn != null)
				{
					RightInspectorColumn.MinWidth = 300.0;
					RightInspectorColumn.Width = new GridLength((yAqsX9fGChd <= 150.0) ? 350.0 : yAqsX9fGChd);
				}
				tqDsXxCQQ0Q = false;
			}
			if (LeftMasterPanel != null)
			{
				((UIElement)LeftMasterPanel).Visibility = Visibility.Visible;
			}
			if (LeftGridSplitter != null)
			{
				((UIElement)LeftGridSplitter).Visibility = Visibility.Visible;
			}
			if (CenterWorkspaceHost != null)
			{
				((UIElement)CenterWorkspaceHost).Visibility = Visibility.Visible;
			}
			if (RightGridSplitter != null)
			{
				((UIElement)RightGridSplitter).Visibility = Visibility.Visible;
			}
			if (RightInspectorPanel != null)
			{
				((UIElement)RightInspectorPanel).Visibility = Visibility.Visible;
			}
			if (Step1InspectorPanel != null)
			{
				((UIElement)Step1InspectorPanel).Visibility = (flag2 ? Visibility.Collapsed : Visibility.Visible);
			}
			if (Step2InspectorPanel != null)
			{
				((UIElement)Step2InspectorPanel).Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
			}
		}
		if (ScheduleManagerViewPanel != null)
		{
			((UIElement)ScheduleManagerViewPanel).Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		}
		((UIElement)PlanViewPanel).Visibility = ((flag || !(text == "Plan")) ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)SectionXViewPanel).Visibility = ((flag || !(text == "SecX")) ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)SectionYViewPanel).Visibility = ((flag || !(text == "SecY")) ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)Preview3DViewPanel).Visibility = ((flag || !(text == "3D")) ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)PreviewViewTabs).Visibility = ((flag2 | flag) ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)PreviewSectionToolbar).Visibility = ((flag2 || flag || !(text != "3D")) ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)Preview3DToolbar).Visibility = ((flag2 || flag || !(text == "3D")) ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)DrawingToolbar).Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)PlanEdgeHint).Visibility = ((flag2 || flag || !(text == "Plan")) ? Visibility.Collapsed : Visibility.Visible);
		if (!flag)
		{
			t2IsrLwMe9t();
		}
	}

	private void t2IsrLwMe9t()
	{
		if (IsLoaded)
		{
			if (S5fsXjir5Zk && PlanCanvasHost != null && ((UIElement)PlanCanvasHost).IsVisible)
			{
				TOJsrmxSqZ7();
			}
			if (JMYsXNdtMTh && SectionXCanvasHost != null && ((UIElement)SectionXCanvasHost).IsVisible)
			{
				TG4srjwbvpE();
			}
			if (EsLsXc5hVgE && SectionYCanvasHost != null && ((UIElement)SectionYCanvasHost).IsVisible)
			{
				UklsrNPxky8();
			}
			if (dwOsXLh3O0u && Preview3DHost != null && ((UIElement)Preview3DHost).IsVisible)
			{
				dwOsXLh3O0u = false;
				KjIsrTAtQB5();
			}
		}
	}

	private void Wm2srCWhiUt(object sender, DependencyPropertyChangedEventArgs e)
	{
		object newValue = e.NewValue;
		int num;
		bool flag = default;
		if (!(newValue is bool))
		{
			num = 0;
		}
		else
		{
			flag = (bool)newValue;
			num = 1;
		}
		if (((uint)num & (flag ? 1u : 0u)) != 0)
		{
			t2IsrLwMe9t();
		}
	}

	private void j4wsriOWuuy(object sender, SizeChangedEventArgs e)
	{
		if (sender != PlanCanvasHost || !WOpsXTwKVad)
		{
			if (sender != SectionXCanvasHost || !RwksX3EhBc8)
			{
				if (sender == SectionYCanvasHost && NujsXZf0mI4)
				{
					VE5sreUk8iC((FrameworkElement)SectionYCanvasHost, SectionYCanvas, u4YsXy833Zn, dKZsXSUAFug);
				}
			}
			else
			{
				VE5sreUk8iC((FrameworkElement)SectionXCanvasHost, SectionXCanvas, RABsXfhigqg, lF9sXIQcENF);
			}
		}
		else
		{
			VE5sreUk8iC((FrameworkElement)PlanCanvasHost, (FrameworkElement)ElevationCanvas, WEcsX0HG5pw, WXksX27GIq2);
		}
	}

	private static void VE5sreUk8iC(FrameworkElement frameworkElement_0, FrameworkElement frameworkElement_1, ScaleTransform scaleTransform_3, TranslateTransform translateTransform_3)
	{
		if (frameworkElement_0 != null && frameworkElement_1 != null && scaleTransform_3 != null && translateTransform_3 != null)
		{
			double actualWidth = frameworkElement_0.ActualWidth;
			double actualHeight = frameworkElement_0.ActualHeight;
			double num = ((!(frameworkElement_1.Width <= 0.0)) ? frameworkElement_1.Width : 1050.0);
			double num2 = ((!(frameworkElement_1.Height <= 0.0)) ? frameworkElement_1.Height : 620.0);
			if (actualWidth >= 20.0 && actualHeight >= 20.0)
			{
				double num3 = (scaleTransform_3.ScaleY = (scaleTransform_3.ScaleX = Math.Max(0.05, Math.Min(actualWidth / num, actualHeight / num2))));
				translateTransform_3.X = (actualWidth - num * num3) / 2.0;
				translateTransform_3.Y = (actualHeight - num2 * num3) / 2.0;
			}
		}
	}

	private void aFJsrlEMUa2(object sender, RoutedEventArgs e)
	{
		NujsXZf0mI4 = true;
		RwksX3EhBc8 = true;
		WOpsXTwKVad = true;
		VE5sreUk8iC((FrameworkElement)PlanCanvasHost, (FrameworkElement)ElevationCanvas, WEcsX0HG5pw, WXksX27GIq2);
		VE5sreUk8iC((FrameworkElement)SectionXCanvasHost, SectionXCanvas, RABsXfhigqg, lF9sXIQcENF);
		VE5sreUk8iC((FrameworkElement)SectionYCanvasHost, SectionYCanvas, u4YsXy833Zn, dKZsXSUAFug);
	}

	private void AmRsrMjmA74()
	{
		EsLsXc5hVgE = true;
		JMYsXNdtMTh = true;
		S5fsXjir5Zk = true;
		dwOsXLh3O0u = true;
		using (FoundationPerfLogger.ScxsXYUd3JT("    Window.RedrawVisibleCanvases"))
		{
			t2IsrLwMe9t();
		}
	}

	private void mLAsr9Rijyt()
	{
		EsLsXc5hVgE = true;
		JMYsXNdtMTh = true;
		S5fsXjir5Zk = true;
		t2IsrLwMe9t();
	}

	private void IYMsrxh4kGf()
	{
		if (Preview3DHost == null || !((UIElement)Preview3DHost).IsVisible)
		{
			dwOsXLh3O0u = true;
			return;
		}
		dwOsXLh3O0u = false;
		KjIsrTAtQB5();
	}

	private void TOJsrmxSqZ7()
	{
		if (DataContext is FoundationSlabDetailingViewModel foundationSlabDetailingViewModel)
		{
			S5fsXjir5Zk = false;
			tgTsrcRiVVW((Canvas)ElevationCanvas, ref Unsafe.As<object, PreviewDrawingVisualHost>(ref TW7sXPfXgoo), foundationSlabDetailingViewModel.ElevationShapes, foundationSlabDetailingViewModel.ElevationLines, foundationSlabDetailingViewModel.ElevationTexts);
		}
	}

	private void TG4srjwbvpE()
	{
		if (DataContext is FoundationSlabDetailingViewModel foundationSlabDetailingViewModel)
		{
			JMYsXNdtMTh = false;
			tgTsrcRiVVW(SectionXCanvas, ref Unsafe.As<object, PreviewDrawingVisualHost>(ref HkWsXRYKuwC), foundationSlabDetailingViewModel.SectionXShapes, foundationSlabDetailingViewModel.SectionXLines, foundationSlabDetailingViewModel.SectionXTexts);
		}
	}

	private void UklsrNPxky8()
	{
		if (DataContext is FoundationSlabDetailingViewModel foundationSlabDetailingViewModel)
		{
			EsLsXc5hVgE = false;
			tgTsrcRiVVW(SectionYCanvas, ref Unsafe.As<object, PreviewDrawingVisualHost>(ref H1hsXJuEA3B), foundationSlabDetailingViewModel.SectionYShapes, foundationSlabDetailingViewModel.SectionYLines, foundationSlabDetailingViewModel.SectionYTexts);
		}
	}

	private void tgTsrcRiVVW(Canvas canvas_0, ref PreviewDrawingVisualHost previewDrawingVisualHost_0, IEnumerable<PreviewShapeItem> ienumerable_0, IEnumerable<PreviewLineItem> ienumerable_1, IEnumerable<PreviewTextItem> ienumerable_2)
	{
		if (canvas_0 != null)
		{
			canvas_0.Children.Clear();
			if (previewDrawingVisualHost_0 == null)
			{
				previewDrawingVisualHost_0 = new PreviewDrawingVisualHost();
			}
			previewDrawingVisualHost_0.Render(ienumerable_0, ienumerable_1, ienumerable_2, TextElement.GetFontFamily((DependencyObject)(object)canvas_0));
			canvas_0.Children.Add(previewDrawingVisualHost_0);
		}
	}

	private void KjIsrTAtQB5()
	{
		if (!(DataContext is FoundationSlabDetailingViewModel { SelectedFoundation: not null } foundationSlabDetailingViewModel))
		{
			dxUsX8WfAAv.Content = null;
			iUGsXuaxlPB.Content = null;
			return;
		}
		double double_ = ((RangeBase)ConcreteOpacitySlider)?.Value ?? 0.22;
		ModelVisual3D modelVisual3D = dxUsX8WfAAv;
		object preview3DConcreteCheckBox = Preview3DConcreteCheckBox;
		modelVisual3D.Content = ((preview3DConcreteCheckBox != null && ((ToggleButton)preview3DConcreteCheckBox).IsChecked == false) ? null : Foundation3DPreviewBuilder.hUSijhBrMab(foundationSlabDetailingViewModel.SelectedFoundation, foundationSlabDetailingViewModel.Model, foundationSlabDetailingViewModel.SelectedGroup, double_));
		iUGsXuaxlPB.Content = Foundation3DPreviewBuilder.EsMij0PThkL(foundationSlabDetailingViewModel.SelectedFoundation, foundationSlabDetailingViewModel.Model, foundationSlabDetailingViewModel.SelectedGroup, PoQsrR4A0Rc());
		q6SsrvTbhCg(foundationSlabDetailingViewModel);
		if (e7LsXHBxoqS != foundationSlabDetailingViewModel.SelectedFoundation)
		{
			Pcesr3HFfPC();
		}
		JrnsrZr0RaC();
	}

	private void Pcesr3HFfPC()
	{
		if (!(DataContext is FoundationSlabDetailingViewModel { SelectedFoundation: not null } foundationSlabDetailingViewModel))
		{
			return;
		}
		List<(double, double)> boundaryVertices = foundationSlabDetailingViewModel.SelectedFoundation.BoundaryVertices;
		if (boundaryVertices != null && boundaryVertices.Count != 0)
		{
			double num = boundaryVertices.Min(((double X, double Y) p) => p.X);
			double num2 = boundaryVertices.Max(((double X, double Y) p) => p.X);
			double num3 = boundaryVertices.Min(((double X, double Y) p) => p.Y);
			double num4 = boundaryVertices.Max(((double X, double Y) p) => p.Y);
			double num5 = (foundationSlabDetailingViewModel.SelectedFoundation.HasCoreUpstand ? foundationSlabDetailingViewModel.SelectedFoundation.CoreTopElevationMm : foundationSlabDetailingViewModel.SelectedFoundation.Thickness);
			Fg9sXsV9Ody = new Point3D((num + num2) / 2.0, (num3 + num4) / 2.0, num5 / 2.0);
			RJfsXnpeE2N = Math.Max(500.0, Math.Max(num2 - num, num4 - num3) * 1.35);
			e7LsXHBxoqS = foundationSlabDetailingViewModel.SelectedFoundation;
		}
	}

	private void JrnsrZr0RaC()
	{
		double num = pYIsrzh3gDq * Math.PI / 180.0;
		double num2 = pPxsXV0aR66 * Math.PI / 180.0;
		double num3 = Math.Max(1000.0, RJfsXnpeE2N * 1.5);
		Vector3D vector3D = new Vector3D(Math.Cos(num2) * Math.Cos(num) * num3, Math.Cos(num2) * Math.Sin(num) * num3, Math.Sin(num2) * num3);
		((ProjectionCamera)jYUsX5oMu1H).Position = Fg9sXsV9Ody + vector3D;
		((ProjectionCamera)jYUsX5oMu1H).LookDirection = -vector3D;
		((ProjectionCamera)jYUsX5oMu1H).UpDirection = new Vector3D(0.0, 0.0, 1.0);
		((OrthographicCamera)jYUsX5oMu1H).Width = RJfsXnpeE2N;
		((ProjectionCamera)IPwsXWUU1x7).Position = ((ProjectionCamera)jYUsX5oMu1H).Position;
		((ProjectionCamera)IPwsXWUU1x7).LookDirection = ((ProjectionCamera)jYUsX5oMu1H).LookDirection;
		((ProjectionCamera)IPwsXWUU1x7).UpDirection = ((ProjectionCamera)jYUsX5oMu1H).UpDirection;
		((OrthographicCamera)IPwsXWUU1x7).Width = ((OrthographicCamera)jYUsX5oMu1H).Width;
	}

	private void iIvsrParvFA(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (IsLoaded && DataContext is FoundationSlabDetailingViewModel { SelectedFoundation: not null } foundationSlabDetailingViewModel)
		{
			ModelVisual3D modelVisual3D = dxUsX8WfAAv;
			object preview3DConcreteCheckBox = Preview3DConcreteCheckBox;
			modelVisual3D.Content = ((preview3DConcreteCheckBox != null && ((ToggleButton)preview3DConcreteCheckBox).IsChecked == false) ? null : Foundation3DPreviewBuilder.hUSijhBrMab(foundationSlabDetailingViewModel.SelectedFoundation, foundationSlabDetailingViewModel.Model, foundationSlabDetailingViewModel.SelectedGroup, ((RangeBase)ConcreteOpacitySlider)?.Value ?? 0.22));
		}
	}

	private ISet<FoundationPreviewBarKind> PoQsrR4A0Rc()
	{
		HashSet<FoundationPreviewBarKind> hashSet = new HashSet<FoundationPreviewBarKind>();
		object preview3DBottomCheckBox = Preview3DBottomCheckBox;
		if (preview3DBottomCheckBox == null || ((ToggleButton)preview3DBottomCheckBox).IsChecked != false)
		{
			hashSet.Add(FoundationPreviewBarKind.BottomX);
			hashSet.Add(FoundationPreviewBarKind.BottomY);
		}
		object preview3DTopCheckBox = Preview3DTopCheckBox;
		if (preview3DTopCheckBox == null || ((ToggleButton)preview3DTopCheckBox).IsChecked != false)
		{
			hashSet.Add(FoundationPreviewBarKind.TopX);
			hashSet.Add(FoundationPreviewBarKind.TopY);
		}
		object preview3DReinforceCheckBox = Preview3DReinforceCheckBox;
		if (preview3DReinforceCheckBox == null || ((ToggleButton)preview3DReinforceCheckBox).IsChecked != false)
		{
			hashSet.Add(FoundationPreviewBarKind.ReinforceX);
			hashSet.Add(FoundationPreviewBarKind.ReinforceY);
		}
		object preview3DSideCheckBox = Preview3DSideCheckBox;
		if (preview3DSideCheckBox == null || ((ToggleButton)preview3DSideCheckBox).IsChecked != false)
		{
			hashSet.Add(FoundationPreviewBarKind.SideVertical);
			hashSet.Add(FoundationPreviewBarKind.SideHorizontal);
		}
		object preview3DConstructionCheckBox = Preview3DConstructionCheckBox;
		if (preview3DConstructionCheckBox == null || ((ToggleButton)preview3DConstructionCheckBox).IsChecked != false)
		{
			hashSet.Add(FoundationPreviewBarKind.Construction);
		}
		object preview3DMiddleCheckBox = Preview3DMiddleCheckBox;
		if (preview3DMiddleCheckBox == null || ((ToggleButton)preview3DMiddleCheckBox).IsChecked != false)
		{
			hashSet.Add(FoundationPreviewBarKind.OtherX);
			hashSet.Add(FoundationPreviewBarKind.OtherY);
		}
		object preview3DCoreCheckBox = Preview3DCoreCheckBox;
		if (preview3DCoreCheckBox == null || ((ToggleButton)preview3DCoreCheckBox).IsChecked != false)
		{
			hashSet.Add(FoundationPreviewBarKind.CoreVertical);
			hashSet.Add(FoundationPreviewBarKind.CoreHorizontal);
		}
		return hashSet;
	}

	private void QTdsrJKiEWP(object sender, RoutedEventArgs e)
	{
		if (!zHGsXUaigSY && IsLoaded)
		{
			zHGsXUaigSY = true;
			((ToggleButton)Preview3DAllCheckBox).IsChecked = ((ToggleButton)Preview3DBottomCheckBox).IsChecked == true && ((ToggleButton)Preview3DTopCheckBox).IsChecked == true && ((ToggleButton)Preview3DReinforceCheckBox).IsChecked == true && ((ToggleButton)Preview3DSideCheckBox).IsChecked == true && ((ToggleButton)Preview3DConstructionCheckBox).IsChecked == true && ((ToggleButton)Preview3DMiddleCheckBox).IsChecked == true && ((ToggleButton)Preview3DCoreCheckBox).IsChecked == true && ((ToggleButton)Preview3DConcreteCheckBox).IsChecked == true;
			zHGsXUaigSY = false;
			KjIsrTAtQB5();
		}
	}

	private void mqSsrDmHM4e(object sender, RoutedEventArgs e)
	{
		if (!zHGsXUaigSY && IsLoaded)
		{
			bool valueOrDefault = ((ToggleButton)Preview3DAllCheckBox).IsChecked == true;
			zHGsXUaigSY = true;
			((ToggleButton)Preview3DBottomCheckBox).IsChecked = valueOrDefault;
			((ToggleButton)Preview3DTopCheckBox).IsChecked = valueOrDefault;
			((ToggleButton)Preview3DReinforceCheckBox).IsChecked = valueOrDefault;
			((ToggleButton)Preview3DSideCheckBox).IsChecked = valueOrDefault;
			((ToggleButton)Preview3DConstructionCheckBox).IsChecked = valueOrDefault;
			((ToggleButton)Preview3DMiddleCheckBox).IsChecked = valueOrDefault;
			((ToggleButton)Preview3DCoreCheckBox).IsChecked = valueOrDefault;
			((ToggleButton)Preview3DConcreteCheckBox).IsChecked = valueOrDefault;
			zHGsXUaigSY = false;
			KjIsrTAtQB5();
		}
	}

	private void yaNsrbikMOZ(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void q6SsrvTbhCg(FoundationSlabDetailingViewModel foundationSlabDetailingViewModel_0)
	{
		if (Preview3DSummaryPanel == null || foundationSlabDetailingViewModel_0?.SelectedGroup == null)
		{
			return;
		}
		((Panel)Preview3DSummaryPanel).Children.Clear();
		FoundationGroupModel selectedGroup = foundationSlabDetailingViewModel_0.SelectedGroup;
		FoundationItemModel selectedFoundation = foundationSlabDetailingViewModel_0.SelectedFoundation;
		string text = PmJsrGLLoCV(selectedGroup.BottomRebarList);
		bool flag;
		if (flag = !string.IsNullOrEmpty(text))
		{
			ohksrBbHRrC((Panel)Preview3DSummaryPanel, "#42A5F5", "Đáy: ", text);
		}
		if (Preview3DBottomCheckBox != null)
		{
			((UIElement)Preview3DBottomCheckBox).Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		}
		string text2 = PmJsrGLLoCV(selectedGroup.TopRebarList);
		bool flag2;
		if (flag2 = !string.IsNullOrEmpty(text2))
		{
			ohksrBbHRrC((Panel)Preview3DSummaryPanel, "#EF5350", "Trên: ", text2);
		}
		if (Preview3DTopCheckBox != null)
		{
			((UIElement)Preview3DTopCheckBox).Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
		}
		if (selectedFoundation != null && selectedFoundation.HasCompositeCoreStep)
		{
			double value = selectedGroup.CoreRebarSettings?.StepTopDevelopmentMultiplier ?? 40.0;
			ohksrBbHRrC((Panel)Preview3DSummaryPanel, "#FFA726", "Hố pít: ", $"Neo sang đài {value:0.#}d");
		}
		FoundationReinforceZone foundationReinforceZone2 = selectedGroup.BottomReinforceList?.FirstOrDefault((FoundationReinforceZone x) =>
		{
			if (!x.IsEnabled)
			{
				return false;
			}
			return x.IsXEnabled || x.IsYEnabled;
		});
		bool flag3;
		if (flag3 = foundationReinforceZone2 != null)
		{
			List<string> list = new List<string>();
			if (foundationReinforceZone2.IsXEnabled)
			{
				list.Add($"PX {foundationReinforceZone2.DiameterX}a{foundationReinforceZone2.Spacing:0}");
			}
			if (foundationReinforceZone2.IsYEnabled)
			{
				list.Add($"PY {foundationReinforceZone2.DiameterY}a{foundationReinforceZone2.Spacing:0}");
			}
			string string_ = $"{string.Join(" | ", list)} ({foundationReinforceZone2.ZoneLength / 1000.0:0.#}x{foundationReinforceZone2.ZoneWidth / 1000.0:0.#}m)";
			ohksrBbHRrC((Panel)Preview3DSummaryPanel, "#AB47BC", "Gia cường: ", string_);
		}
		if (Preview3DReinforceCheckBox != null)
		{
			((UIElement)Preview3DReinforceCheckBox).Visibility = ((!flag3) ? Visibility.Collapsed : Visibility.Visible);
		}
		FoundationRebarSetting foundationRebarSetting2 = selectedGroup.SideVerticalRebarList?.FirstOrDefault((FoundationRebarSetting x) => x.IsEnabled);
		bool flag4;
		if (flag4 = foundationRebarSetting2 != null)
		{
			string value2 = ((foundationRebarSetting2.BendLength <= 0.0) ? "" : $" (k{foundationRebarSetting2.BendLength:0})");
			ohksrBbHRrC((Panel)Preview3DSummaryPanel, "#EC407A", "Hông đứng: ", $"{foundationRebarSetting2.Diameter}a{foundationRebarSetting2.Spacing:0}{value2}");
		}
		FoundationRebarSetting foundationRebarSetting3 = selectedGroup.SideHorizontalRebarList?.FirstOrDefault((FoundationRebarSetting x) => x.IsEnabled && (x.Quantity > 0 || x.WingQuantity > 0 || x.DeepQuantity > 0));
		bool flag5;
		if (flag5 = foundationRebarSetting3 != null)
		{
			string text3 = ((!(foundationRebarSetting3.BendLength > 0.0)) ? "" : $" (k{foundationRebarSetting3.BendLength:0})");
			string text4 = ((selectedFoundation != null && selectedFoundation.HasSlopedChamferBottom) ? $"{foundationRebarSetting3.WingQuantity}/{foundationRebarSetting3.DeepQuantity}" : $"{foundationRebarSetting3.WingQuantity}");
			ohksrBbHRrC((Panel)Preview3DSummaryPanel, "#26A69A", "Hông ngang: ", text4 + " " + foundationRebarSetting3.Diameter + text3);
		}
		if (Preview3DSideCheckBox != null)
		{
			((UIElement)Preview3DSideCheckBox).Visibility = ((!(flag4 | flag5)) ? Visibility.Collapsed : Visibility.Visible);
		}
		FoundationChairSetting foundationChairSetting2 = selectedGroup.ConstructionRebarList?.FirstOrDefault((FoundationChairSetting x) => x.IsEnabled);
		bool flag6;
		if (flag6 = foundationChairSetting2 != null)
		{
			string value3 = ((!string.IsNullOrWhiteSpace(foundationChairSetting2.Shape)) ? foundationChairSetting2.Shape : "Chair");
			ohksrBbHRrC((Panel)Preview3DSummaryPanel, "#FF7043", "Cấu tạo: ", $"{value3} {foundationChairSetting2.Diameter} @{foundationChairSetting2.SpacingX:0}");
		}
		if (Preview3DConstructionCheckBox != null)
		{
			((UIElement)Preview3DConstructionCheckBox).Visibility = ((!flag6) ? Visibility.Collapsed : Visibility.Visible);
		}
		FoundationMeshLayerSetting foundationMeshLayerSetting2 = selectedGroup.OtherConstructionRebarList?.FirstOrDefault((FoundationMeshLayerSetting x) =>
		{
			if (!x.IsEnabled)
			{
				return false;
			}
			return x.WingLayerQuantity > 0 || x.DeepLayerQuantity > 0 || x.LayerQuantity > 0;
		});
		bool flag7;
		if (flag7 = foundationMeshLayerSetting2 != null)
		{
			string value4 = ((selectedFoundation != null && selectedFoundation.HasSlopedChamferBottom) ? $"{foundationMeshLayerSetting2.WingLayerQuantity}/{foundationMeshLayerSetting2.DeepLayerQuantity} lớp" : $"{foundationMeshLayerSetting2.LayerQuantity} lớp");
			ohksrBbHRrC((Panel)Preview3DSummaryPanel, "#7E57C2", "Lớp giữa: ", $"{value4} {foundationMeshLayerSetting2.DiameterX}a{foundationMeshLayerSetting2.Spacing:0}");
		}
		if (Preview3DMiddleCheckBox != null)
		{
			((UIElement)Preview3DMiddleCheckBox).Visibility = ((!flag7) ? Visibility.Collapsed : Visibility.Visible);
		}
		FoundationStepAnchorSettings coreRebarSettings = selectedGroup.CoreRebarSettings;
		bool num = selectedFoundation != null && selectedFoundation.HasCoreStep && (coreRebarSettings?.IsEnabled ?? false);
		bool flag8 = num;
		if (num)
		{
			ohksrBbHRrC((Panel)Preview3DSummaryPanel, "#66BB6A", "Thép lõi: ", $"Đứng {coreRebarSettings.VerticalDiameter}a{coreRebarSettings.VerticalSpacing:0} | Đai {coreRebarSettings.HorizontalDiameter}a{coreRebarSettings.HorizontalSpacing:0}");
		}
		if (Preview3DCoreCheckBox != null)
		{
			((UIElement)Preview3DCoreCheckBox).Visibility = ((!flag8) ? Visibility.Collapsed : Visibility.Visible);
		}
		ohksrBbHRrC((Panel)Preview3DSummaryPanel, "#90A4AE", "Bảo vệ: ", $"T{foundationSlabDetailingViewModel_0.Model.CoverTop:0} | D{foundationSlabDetailingViewModel_0.Model.CoverBottom:0} | H{foundationSlabDetailingViewModel_0.Model.CoverSide:0} mm");
	}

	private static void ohksrBbHRrC(Panel panel_0, string string_2, string string_3, string string_4)
	{
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 1.0, 0.0, 1.0)
		};
		Color color;
		try
		{
			color = (Color)ColorConverter.ConvertFromString(string_2);
		}
		catch
		{
			color = Colors.White;
		}
		Border element = new Border
		{
			Width = 7.0,
			Height = 7.0,
			CornerRadius = new CornerRadius(3.5),
			Background = new SolidColorBrush(color),
			Margin = new Thickness(0.0, 4.0, 5.0, 0.0),
			VerticalAlignment = VerticalAlignment.Top
		};
		stackPanel.Children.Add(element);
		TextBlock textBlock = new TextBlock
		{
			FontSize = 10.5,
			TextWrapping = TextWrapping.Wrap,
			MaxWidth = 195.0
		};
		textBlock.Inlines.Add(new Run(string_3)
		{
			FontWeight = FontWeights.SemiBold,
			Foreground = new SolidColorBrush(color)
		});
		textBlock.Inlines.Add(new Run(string_4)
		{
			Foreground = new SolidColorBrush(Color.FromRgb(176, 190, 197))
		});
		stackPanel.Children.Add(textBlock);
		panel_0.Children.Add(stackPanel);
	}

	private static string PmJsrGLLoCV(IEnumerable<FoundationRebarSetting> ienumerable_0)
	{
		if (ienumerable_0 != null)
		{
			List<string> list = ienumerable_0.Where((FoundationRebarSetting x) => x.IsEnabled).Select((FoundationRebarSetting x) =>
			{
				string value = (string.IsNullOrWhiteSpace(x.Direction) ? "" : (x.Direction + ": "));
				string value2 = ((x.BendEnabled && !(x.BendLength <= 0.0)) ? $" k{x.BendLength:0}" : "");
				return $"{value}{x.Diameter}a{x.Spacing:0}{value2}";
			}).ToList();
			if (list.Count == 0)
			{
				return null;
			}
			return string.Join(" | ", list);
		}
		return null;
	}

	private void CjysrhrRc18(object sender, MouseButtonEventArgs e)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton != MouseButton.Middle || e.ClickCount < 2)
		{
			if (e.ChangedButton != MouseButton.Middle)
			{
				if (e.ChangedButton != MouseButton.Left)
				{
					return;
				}
				rJ2srppPnX5 = Preview3DNavigationMode.Orbit;
			}
			else
			{
				rJ2srppPnX5 = (((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)4) ? Preview3DNavigationMode.Orbit : Preview3DNavigationMode.Pan);
			}
			sEMsrt18Nic = e.GetPosition((IInputElement)Preview3DHost);
			((UIElement)Preview3DHost).CaptureMouse();
			e.Handled = true;
		}
		else
		{
			Pcesr3HFfPC();
			JrnsrZr0RaC();
			e.Handled = true;
		}
	}

	private void ErIsrwqKpMM(object sender, MouseButtonEventArgs e)
	{
		rJ2srppPnX5 = Preview3DNavigationMode.None;
		((UIElement)Preview3DHost).ReleaseMouseCapture();
		e.Handled = true;
	}

	private void fK8srQrd8NP(object sender, MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (rJ2srppPnX5 != Preview3DNavigationMode.None)
		{
			Point position = e.GetPosition((IInputElement)Preview3DHost);
			double num = position.X - sEMsrt18Nic.X;
			double num2 = position.Y - sEMsrt18Nic.Y;
			if (rJ2srppPnX5 != Preview3DNavigationMode.Orbit)
			{
				BJysrXNhnCx(out var vector3D_, out var vector3D_2);
				double num3 = Math.Max(1.0, ((FrameworkElement)Preview3DHost).ActualWidth);
				double num4 = Math.Max(1.0, ((FrameworkElement)Preview3DHost).ActualHeight);
				double num5 = RJfsXnpeE2N * num4 / num3;
				Fg9sXsV9Ody -= vector3D_ * (num * RJfsXnpeE2N / num3);
				Fg9sXsV9Ody += vector3D_2 * (num2 * num5 / num4);
			}
			else
			{
				pYIsrzh3gDq += num;
				pPxsXV0aR66 = Math.Max(8.0, Math.Min(82.0, pPxsXV0aR66 + num2));
			}
			sEMsrt18Nic = position;
			JrnsrZr0RaC();
			e.Handled = true;
		}
	}

	private void Ljpsr6sBqWU(object sender, MouseWheelEventArgs e)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		double rJfsXnpeE2N = RJfsXnpeE2N;
		double val = rJfsXnpeE2N * ((e.Delta <= 0) ? 1.22 : 0.82);
		val = Math.Max(200.0, Math.Min(100000.0, val));
		Point position = e.GetPosition((IInputElement)Preview3DHost);
		double num = Math.Max(1.0, ((FrameworkElement)Preview3DHost).ActualWidth);
		double num2 = Math.Max(1.0, ((FrameworkElement)Preview3DHost).ActualHeight);
		double num3 = position.X / num - 0.5;
		double num4 = 0.5 - position.Y / num2;
		double num5 = rJfsXnpeE2N * num2 / num;
		double num6 = val * num2 / num;
		BJysrXNhnCx(out var vector3D_, out var vector3D_2);
		Fg9sXsV9Ody += vector3D_ * (num3 * (rJfsXnpeE2N - val));
		Fg9sXsV9Ody += vector3D_2 * (num4 * (num5 - num6));
		RJfsXnpeE2N = val;
		JrnsrZr0RaC();
		e.Handled = true;
	}

	private void J1dsrrpbfGX(object sender, RoutedEventArgs e)
	{
		Pcesr3HFfPC();
		JrnsrZr0RaC();
	}

	private void BJysrXNhnCx(out Vector3D vector3D_0, out Vector3D vector3D_1)
	{
		Vector3D vector3D = ((ProjectionCamera)jYUsX5oMu1H).LookDirection;
		if (!(vector3D.Length >= 1E-06))
		{
			vector3D = new Vector3D(0.0, 1.0, -1.0);
		}
		vector3D.Normalize();
		Vector3D vector = ((ProjectionCamera)jYUsX5oMu1H).UpDirection;
		if (!(vector.Length >= 1E-06))
		{
			vector = new Vector3D(0.0, 0.0, 1.0);
		}
		vector.Normalize();
		vector3D_0 = Vector3D.CrossProduct(vector3D, vector);
		if (vector3D_0.Length < 1E-06)
		{
			vector3D_0 = new Vector3D(1.0, 0.0, 0.0);
		}
		vector3D_0.Normalize();
		vector3D_1 = Vector3D.CrossProduct(vector3D_0, vector3D);
		vector3D_1.Normalize();
	}

	private void bL0sr0dqG3Z(object sender, MouseWheelEventArgs e)
	{
		RVYsrK9Y7Zn((FrameworkElement)PlanCanvasHost, WEcsX0HG5pw, WXksX27GIq2, e);
	}

	private void v0Zsr2lAVw3(object sender, MouseButtonEventArgs e)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I4
		if (e.ClickCount != 2)
		{
			if ((e.MiddleButton == MouseButtonState.Pressed || e.LeftButton == MouseButtonState.Pressed) && (e.LeftButton != MouseButtonState.Pressed || !XnWs6FTsuc7(e)) && (e.LeftButton != MouseButtonState.Pressed || (int)Keyboard.Modifiers == 4 || !FV6srfTpdKI(e)))
			{
				XVusXvB7I0q = true;
				WOpsXTwKVad = false;
				NfNsXDiD3Zy = e.GetPosition((IInputElement)PlanCanvasHost);
				wM8sXbTdPCs = NfNsXDiD3Zy;
				((UIElement)PlanCanvasHost).CaptureMouse();
				e.Handled = true;
			}
		}
		else
		{
			WOpsXTwKVad = true;
			VE5sreUk8iC((FrameworkElement)PlanCanvasHost, (FrameworkElement)ElevationCanvas, WEcsX0HG5pw, WXksX27GIq2);
			e.Handled = true;
		}
	}

	private bool FV6srfTpdKI(MouseButtonEventArgs mouseButtonEventArgs_0)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (!(DataContext is FoundationSlabDetailingViewModel foundationSlabDetailingViewModel) || ElevationCanvas == null)
		{
			return false;
		}
		if (foundationSlabDetailingViewModel.IsShopDrawingMode && foundationSlabDetailingViewModel.IsShopLayoutDragMode && !foundationSlabDetailingViewModel.IsPickingTitleBlockRegion && !foundationSlabDetailingViewModel.IsSectionCutPickModeActive)
		{
			Point position = mouseButtonEventArgs_0.GetPosition((IInputElement)ElevationCanvas);
			FoundationViewBlockHit foundationViewBlockHit = foundationSlabDetailingViewModel.rSTs7DhsMdO(position.X, position.Y);
			if (foundationViewBlockHit != null)
			{
				L51sXB7MDkZ = foundationViewBlockHit;
				v97sXGvycfp = position;
				x3KsXhKnoTk = false;
				((UIElement)PlanCanvasHost).CaptureMouse();
				mouseButtonEventArgs_0.Handled = true;
				return true;
			}
			return false;
		}
		return false;
	}

	private bool crosrIIJuW7(MouseEventArgs mouseEventArgs_0)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		if (L51sXB7MDkZ == null)
		{
			return false;
		}
		Vector val = mouseEventArgs_0.GetPosition((IInputElement)ElevationCanvas) - v97sXGvycfp;
		double num = Math.Max(1E-06, WEcsX0HG5pw.ScaleX);
		Rect rect;
		if (!x3KsXhKnoTk && !(val.Length * num <= 3.0))
		{
			x3KsXhKnoTk = true;
			Rectangle rectangle = new Rectangle();
			rect = L51sXB7MDkZ.Rect;
			rectangle.Width = Math.Max(4.0, rect.Width);
			rect = L51sXB7MDkZ.Rect;
			rectangle.Height = Math.Max(4.0, rect.Height);
			rectangle.Stroke = new SolidColorBrush(Color.FromRgb(245, 158, 11));
			rectangle.StrokeThickness = 1.5 / num;
			rectangle.StrokeDashArray = new DoubleCollection { 4.0, 3.0 };
			rectangle.Fill = new SolidColorBrush(Color.FromArgb(34, 245, 158, 11));
			rectangle.IsHitTestVisible = false;
			stwsXw3upiI = rectangle;
			((Panel)ElevationCanvas).Children.Add(stwsXw3upiI);
		}
		if (stwsXw3upiI != null)
		{
			Rectangle element = stwsXw3upiI;
			rect = L51sXB7MDkZ.Rect;
			Canvas.SetLeft(element, rect.X + val.X);
			Rectangle element2 = stwsXw3upiI;
			rect = L51sXB7MDkZ.Rect;
			Canvas.SetTop(element2, rect.Y + val.Y);
		}
		((FrameworkElement)PlanCanvasHost).Cursor = Cursors.SizeAll;
		mouseEventArgs_0.Handled = true;
		return true;
	}

	private bool Cgjsry5rCW2(MouseButtonEventArgs mouseButtonEventArgs_0)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (L51sXB7MDkZ == null)
		{
			return false;
		}
		FoundationViewBlockHit l51sXB7MDkZ = L51sXB7MDkZ;
		Point position = mouseButtonEventArgs_0.GetPosition((IInputElement)ElevationCanvas);
		Vector val = position - v97sXGvycfp;
		bool flag = x3KsXhKnoTk;
		L51sXB7MDkZ = null;
		x3KsXhKnoTk = false;
		if (stwsXw3upiI != null)
		{
			try
			{
				((Panel)ElevationCanvas).Children.Remove(stwsXw3upiI);
			}
			catch
			{
			}
			stwsXw3upiI = null;
		}
		((UIElement)PlanCanvasHost).ReleaseMouseCapture();
		G4Vs6zktyHq();
		mouseButtonEventArgs_0.Handled = true;
		mouseButtonEventArgs_0.Handled = true;
		if (DataContext is FoundationSlabDetailingViewModel foundationSlabDetailingViewModel)
		{
			if (!flag)
			{
				obtsr8fJUeL(position);
			}
			else
			{
				foundationSlabDetailingViewModel.O3hs7bwLwR2(l51sXB7MDkZ, val.X, val.Y);
			}
			return true;
		}
		return true;
	}

	private void WKpsrSmLeyn(object sender, MouseEventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if (!crosrIIJuW7(e))
		{
			if (DataContext is FoundationSlabDetailingViewModel { IsPickingTitleBlockRegion: false, IsShopPickRegionMode: false } && PlanCanvasHost != null && ((FrameworkElement)PlanCanvasHost).Cursor == Cursors.Cross)
			{
				((FrameworkElement)PlanCanvasHost).Cursor = null;
			}
			if (DataContext is FoundationSlabDetailingViewModel foundationSlabDetailingViewModel2 && (foundationSlabDetailingViewModel2.IsPickingTitleBlockRegion || foundationSlabDetailingViewModel2.IsShopPickRegionMode) && ElevationCanvas != null)
			{
				((FrameworkElement)PlanCanvasHost).Cursor = Cursors.Cross;
				JUOs64DM0U6(foundationSlabDetailingViewModel2, e.GetPosition((IInputElement)ElevationCanvas));
			}
			if (!qP4s6YG81gk(e) && XVusXvB7I0q)
			{
				Point position = e.GetPosition((IInputElement)PlanCanvasHost);
				WXksX27GIq2.X += position.X - NfNsXDiD3Zy.X;
				WXksX27GIq2.Y += position.Y - NfNsXDiD3Zy.Y;
				NfNsXDiD3Zy = position;
				e.Handled = true;
			}
		}
	}

	private void WGWsrWLgUqp(object sender, MouseButtonEventArgs e)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (!Cgjsry5rCW2(e) && !qP4s6YG81gk(e) && XVusXvB7I0q)
		{
			XVusXvB7I0q = false;
			((UIElement)PlanCanvasHost).ReleaseMouseCapture();
			G4Vs6zktyHq();
			e.Handled = true;
			e.Handled = true;
			Vector val = e.GetPosition((IInputElement)PlanCanvasHost) - wM8sXbTdPCs;
			if (!(val.Length >= 4.0) && e.ChangedButton == MouseButton.Left)
			{
				obtsr8fJUeL(e.GetPosition((IInputElement)ElevationCanvas));
			}
		}
	}

	private void obtsr8fJUeL(Point point_7)
	{
		if (!(DataContext is FoundationSlabDetailingViewModel { SelectedFoundation: not null } foundationSlabDetailingViewModel))
		{
			return;
		}
		List<(double, double)> boundaryVertices = foundationSlabDetailingViewModel.SelectedFoundation.BoundaryVertices;
		if (boundaryVertices == null || boundaryVertices.Count < 3)
		{
			return;
		}
		string text = NXps6dpMKky(foundationSlabDetailingViewModel, point_7.X, point_7.Y);
		if (text == "FlipX")
		{
			foundationSlabDetailingViewModel.FlipSectionXCommand?.Execute(null);
		}
		else if (!(text == "FlipY"))
		{
			if (!foundationSlabDetailingViewModel.IsShopDrawingMode)
			{
				int num = eUVs6oeO26k(boundaryVertices, point_7.X, point_7.Y);
				if (num >= 0)
				{
					foundationSlabDetailingViewModel.SelectedFoundation.bTPn2xl2cEV(num);
					foundationSlabDetailingViewModel.k8JsOvnBgVM();
				}
			}
		}
		else
		{
			foundationSlabDetailingViewModel.FlipSectionYCommand?.Execute(null);
		}
	}

	private void rDNsr58nJUV(object sender, MouseWheelEventArgs e)
	{
		RVYsrK9Y7Zn((FrameworkElement)SectionXCanvasHost, RABsXfhigqg, lF9sXIQcENF, e);
	}

	private void O3NsrujH2Kk(object sender, MouseButtonEventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (e.ClickCount != 2)
		{
			if (e.MiddleButton == MouseButtonState.Pressed || e.LeftButton == MouseButtonState.Pressed)
			{
				sqAsX6U1aoX = true;
				RwksX3EhBc8 = false;
				kMTsXQfMEsM = e.GetPosition((IInputElement)SectionXCanvasHost);
				((UIElement)SectionXCanvasHost).CaptureMouse();
				e.Handled = true;
			}
		}
		else
		{
			RwksX3EhBc8 = true;
			VE5sreUk8iC((FrameworkElement)SectionXCanvasHost, SectionXCanvas, RABsXfhigqg, lF9sXIQcENF);
			e.Handled = true;
		}
	}

	private void bcasr1B6OeF(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (sqAsX6U1aoX)
		{
			Point position = e.GetPosition((IInputElement)SectionXCanvasHost);
			lF9sXIQcENF.X += position.X - kMTsXQfMEsM.X;
			lF9sXIQcENF.Y += position.Y - kMTsXQfMEsM.Y;
			kMTsXQfMEsM = position;
			e.Handled = true;
		}
	}

	private void RA1sr7Of5Bp(object sender, MouseButtonEventArgs e)
	{
		if (sqAsX6U1aoX)
		{
			sqAsX6U1aoX = false;
			((UIElement)SectionXCanvasHost).ReleaseMouseCapture();
			e.Handled = true;
		}
	}

	private void w6MsrOpqZsw(object sender, MouseWheelEventArgs e)
	{
		RVYsrK9Y7Zn((FrameworkElement)SectionYCanvasHost, u4YsXy833Zn, dKZsXSUAFug, e);
	}

	private void bJKsrqmeXBB(object sender, MouseButtonEventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (e.ClickCount != 2)
		{
			if (e.MiddleButton == MouseButtonState.Pressed || e.LeftButton == MouseButtonState.Pressed)
			{
				CG8sXXpRoDt = true;
				NujsXZf0mI4 = false;
				rEvsXr0dnmR = e.GetPosition((IInputElement)SectionYCanvasHost);
				((UIElement)SectionYCanvasHost).CaptureMouse();
				e.Handled = true;
			}
		}
		else
		{
			NujsXZf0mI4 = true;
			VE5sreUk8iC((FrameworkElement)SectionYCanvasHost, SectionYCanvas, u4YsXy833Zn, dKZsXSUAFug);
			e.Handled = true;
		}
	}

	private void FhIsrgUhCij(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (CG8sXXpRoDt)
		{
			Point position = e.GetPosition((IInputElement)SectionYCanvasHost);
			dKZsXSUAFug.X += position.X - rEvsXr0dnmR.X;
			dKZsXSUAFug.Y += position.Y - rEvsXr0dnmR.Y;
			rEvsXr0dnmR = position;
			e.Handled = true;
		}
	}

	private void VjYsraDtsZR(object sender, MouseButtonEventArgs e)
	{
		if (CG8sXXpRoDt)
		{
			CG8sXXpRoDt = false;
			((UIElement)SectionYCanvasHost).ReleaseMouseCapture();
			e.Handled = true;
		}
	}

	private void RVYsrK9Y7Zn(FrameworkElement frameworkElement_0, ScaleTransform scaleTransform_3, TranslateTransform translateTransform_3, MouseWheelEventArgs mouseWheelEventArgs_0)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		mouseWheelEventArgs_0.Handled = true;
		if (frameworkElement_0 != PlanCanvasHost)
		{
			if (frameworkElement_0 != SectionXCanvasHost)
			{
				if (frameworkElement_0 == SectionYCanvasHost)
				{
					NujsXZf0mI4 = false;
				}
			}
			else
			{
				RwksX3EhBc8 = false;
			}
		}
		else
		{
			WOpsXTwKVad = false;
		}
		double num = (double)mouseWheelEventArgs_0.Delta / 120.0;
		double num2;
		if (Math.Abs(num) < 1.0)
		{
			num2 = ((mouseWheelEventArgs_0.Delta <= 0) ? 0.8695652173913044 : 1.15);
		}
		else
		{
			num2 = ((mouseWheelEventArgs_0.Delta <= 0) ? Math.Pow(5.0 / 6.0, 0.0 - num) : Math.Pow(1.2, num));
		}
		double scaleX = scaleTransform_3.ScaleX;
		double num3 = Math.Max(0.05, Math.Min(30.0, scaleX * num2));
		if (Math.Abs(num3 - scaleX) >= 0.0001)
		{
			Point position = mouseWheelEventArgs_0.GetPosition(frameworkElement_0);
			double num4 = (position.X - translateTransform_3.X) / scaleX;
			double num5 = (position.Y - translateTransform_3.Y) / scaleX;
			scaleTransform_3.ScaleX = num3;
			scaleTransform_3.ScaleY = num3;
			translateTransform_3.X = position.X - num4 * num3;
			translateTransform_3.Y = position.Y - num5 * num3;
		}
	}

	private Brush nYisrEHTi8Q(string string_2, Brush brush_0)
	{
		if (string.IsNullOrWhiteSpace(string_2))
		{
			return brush_0;
		}
		try
		{
			if (ColorConverter.ConvertFromString(string_2) is Color color)
			{
				SolidColorBrush solidColorBrush = new SolidColorBrush(color);
				((Freezable)solidColorBrush).Freeze();
				return solidColorBrush;
			}
		}
		catch
		{
		}
		return brush_0;
	}

	private Polygon nbtsr4sPQyP(PreviewShapeItem previewShapeItem_0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (previewShapeItem_0 == null || string.IsNullOrEmpty(previewShapeItem_0.Points))
		{
			return null;
		}
		Polygon polygon = new Polygon
		{
			Stroke = nYisrEHTi8Q(previewShapeItem_0.Stroke, Brushes.Black),
			StrokeThickness = ((previewShapeItem_0.Thickness <= 0.0) ? 1.0 : previewShapeItem_0.Thickness),
			IsHitTestVisible = false
		};
		if (!string.IsNullOrEmpty(previewShapeItem_0.Fill))
		{
			polygon.Fill = nYisrEHTi8Q(previewShapeItem_0.Fill, Brushes.Transparent);
		}
		PointCollection pointCollection = new PointCollection();
		string[] array = previewShapeItem_0.Points.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(',');
			if (array2.Length == 2 && double.TryParse(array2[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && double.TryParse(array2[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && !double.IsNaN(result) && !double.IsInfinity(result) && !double.IsNaN(result2) && !double.IsInfinity(result2))
			{
				pointCollection.Add(new Point(result, result2));
			}
		}
		if (pointCollection.Count != 0)
		{
			polygon.Points = pointCollection;
			return polygon;
		}
		return null;
	}

	private Line B03sroOy79a(PreviewLineItem previewLineItem_0)
	{
		if (previewLineItem_0 == null)
		{
			return null;
		}
		if (double.IsNaN(previewLineItem_0.X1) || double.IsInfinity(previewLineItem_0.X1) || double.IsNaN(previewLineItem_0.Y1) || double.IsInfinity(previewLineItem_0.Y1) || double.IsNaN(previewLineItem_0.X2) || double.IsInfinity(previewLineItem_0.X2) || double.IsNaN(previewLineItem_0.Y2) || double.IsInfinity(previewLineItem_0.Y2))
		{
			return null;
		}
		Line line = new Line
		{
			X1 = previewLineItem_0.X1,
			Y1 = previewLineItem_0.Y1,
			X2 = previewLineItem_0.X2,
			Y2 = previewLineItem_0.Y2,
			Stroke = nYisrEHTi8Q(previewLineItem_0.Stroke, Brushes.Black),
			StrokeThickness = ((previewLineItem_0.Thickness <= 0.0) ? 1.0 : previewLineItem_0.Thickness),
			IsHitTestVisible = false
		};
		if (!string.IsNullOrEmpty(previewLineItem_0.StrokeDashArray))
		{
			string[] array = previewLineItem_0.StrokeDashArray.Split(new char[2] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
			DoubleCollection doubleCollection = new DoubleCollection();
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (double.TryParse(array2[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && !double.IsNaN(result) && !double.IsInfinity(result))
				{
					doubleCollection.Add(result);
				}
			}
			if (doubleCollection.Count > 0)
			{
				line.StrokeDashArray = doubleCollection;
			}
		}
		return line;
	}

	private void DrFsrkngZX2(object sender, RoutedEventArgs e)
	{
		if (sender is Button { ContextMenu: not null } button)
		{
			button.ContextMenu.PlacementTarget = button;
			button.ContextMenu.Placement = PlacementMode.Top;
			button.ContextMenu.DataContext = DataContext;
			button.ContextMenu.IsOpen = true;
		}
	}

	private TextBlock JvesrAI7bgE(PreviewTextItem previewTextItem_0)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (previewTextItem_0 == null || string.IsNullOrEmpty(previewTextItem_0.Text))
		{
			return null;
		}
		TextBlock textBlock = new TextBlock
		{
			Text = previewTextItem_0.Text,
			Foreground = nYisrEHTi8Q(previewTextItem_0.Color, Brushes.Black),
			FontSize = ((previewTextItem_0.FontSize <= 0.0) ? 11.0 : previewTextItem_0.FontSize),
			FontWeight = ((previewTextItem_0.FontWeight == "Bold") ? FontWeights.Bold : FontWeights.Normal),
			IsHitTestVisible = false
		};
		if (Math.Abs(previewTextItem_0.Rotation) > 0.001 && !double.IsNaN(previewTextItem_0.Rotation) && !double.IsInfinity(previewTextItem_0.Rotation))
		{
			textBlock.RenderTransformOrigin = new Point(0.5, 0.5);
			textBlock.RenderTransform = new RotateTransform(previewTextItem_0.Rotation);
		}
		return textBlock;
	}


	[CompilerGenerated]
	private void qOQsrFkZvxp(object? sender, EventArgs e)
	{
		(DataContext as FoundationSlabDetailingViewModel)?.Ulks72b85BH();
	}

	[CompilerGenerated]
	private void wwmsrY6SfZ3(object sender, MouseEventArgs e)
	{
		if (Mouse.LeftButton != MouseButtonState.Pressed)
		{
			zPxsXCSY1Kc = null;
		}
		G4Vs6zktyHq();
	}

	[CompilerGenerated]
	private void fKYsrdjS9Tj(UIElement uielement_0)
	{
		if (uielement_0 != null)
		{
			uielement_0.IsHitTestVisible = false;
			((Panel)ElevationCanvas).Children.Add(uielement_0);
			du3sXll4ce2.Add(uielement_0);
		}
	}

	internal static bool c6obKUwMDdum8EvPeg3k()
	{
		return gkjKjJwMJ6cCxeVVb1qO == null;
	}
}
