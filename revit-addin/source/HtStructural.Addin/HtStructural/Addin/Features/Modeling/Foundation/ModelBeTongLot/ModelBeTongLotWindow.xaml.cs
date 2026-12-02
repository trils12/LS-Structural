using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace HtStructural.Addin.Features.Modeling.Foundation.ModelBeTongLot;

public partial class ModelBeTongLotWindow : BaseWindow, IComponentConnector
{
	private ModelBeTongLotViewModel QXpe01RAlQ4;

	private Point V86e07qMZZG;

	private bool CKEe0OYjW9R;

	private double eGpe0qkAoR9 = 1.0;

	private double wuVe0gJQeXn;

	private double iFVe0aP8aFH;

	private double GZhe0K5265f = 80.0;

	private double z4Ve0E1vo8d = 80.0;

	private double Jlie04jB52N;

	private double CCne0onqE4A;

	private Dictionary<System.Windows.Shapes.Line, FootprintEdge> BkIe0kR9Bjw = new Dictionary<System.Windows.Shapes.Line, FootprintEdge>();

	private bool en1e0FrdRja;

	private static object ikSBTgQN1orNnbNPneMV;

	public ModelBeTongLotWindow(ModelBeTongLotViewModel modelBeTongLotViewModel_1)
	{
		InitializeComponent();
		QXpe01RAlQ4 = modelBeTongLotViewModel_1;
		DataContext = QXpe01RAlQ4;
		QXpe01RAlQ4.RequestClose += Close;
		QXpe01RAlQ4.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "OffsetValue" || e.PropertyName == "AutoTrimThreshold" || e.PropertyName == "TriggerCanvasRedraw")
			{
				kMje00v1Q4v();
			}
		};
		Loaded += luQe0h1l4Tg;
	}

	private void luQe0h1l4Tg(object sender, RoutedEventArgs e)
	{
		Fyqe0wXoymp();
		kMje00v1Q4v();
	}

	private void Fyqe0wXoymp()
	{
		if (QXpe01RAlQ4.Footprints == null || QXpe01RAlQ4.Footprints.Count == 0)
		{
			return;
		}
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		foreach (LeanConcreteFootprint footprint in QXpe01RAlQ4.Footprints)
		{
			if (!footprint.IsActive)
			{
				continue;
			}
			foreach (FootprintEdge edge in footprint.Edges)
			{
				num = Math.Min(num, Math.Min(edge.StartX, edge.EndX));
				num2 = Math.Max(num2, Math.Max(edge.StartX, edge.EndX));
				num3 = Math.Min(num3, Math.Min(edge.StartY, edge.EndY));
				num4 = Math.Max(num4, Math.Max(edge.StartY, edge.EndY));
			}
		}
		double num5 = num2 - num;
		double num6 = num4 - num3;
		if (num5 == 0.0)
		{
			num5 = 1.0;
		}
		if (num6 == 0.0)
		{
			num6 = 1.0;
		}
		double num7 = ((FrameworkElement)DrawingCanvas).ActualWidth - 2.0 * GZhe0K5265f;
		double num8 = ((FrameworkElement)DrawingCanvas).ActualHeight - 2.0 * z4Ve0E1vo8d;
		if (num7 <= 0.0)
		{
			num7 = 500.0;
		}
		if (num8 <= 0.0)
		{
			num8 = 500.0;
		}
		double val = num7 / num5;
		double val2 = num8 / num6;
		eGpe0qkAoR9 = Math.Min(val, val2);
		wuVe0gJQeXn = num;
		iFVe0aP8aFH = num4;
		Jlie04jB52N = (num7 - num5 * eGpe0qkAoR9) / 2.0;
		CCne0onqE4A = (num8 - num6 * eGpe0qkAoR9) / 2.0;
		CanvasScaleTransform.ScaleX = 1.0;
		CanvasScaleTransform.ScaleY = 1.0;
		KvXe0Asfj5p.X = 0.0;
		KvXe0Asfj5p.Y = 0.0;
	}

	private double FO2e0QSf8Go(double double_7)
	{
		return (double_7 - wuVe0gJQeXn) * eGpe0qkAoR9 + GZhe0K5265f + Jlie04jB52N;
	}

	private double TMYe06dA0Jm(double double_7)
	{
		return (iFVe0aP8aFH - double_7) * eGpe0qkAoR9 + z4Ve0E1vo8d + CCne0onqE4A;
	}

	private void GoWe0rnKo8Q()
	{
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<Autodesk.Revit.DB.Grid> enumerable = new FilteredElementCollector(QXpe01RAlQ4.Doc).OfClass(typeof(Autodesk.Revit.DB.Grid)).Cast<Autodesk.Revit.DB.Grid>();
		double num = 14.0;
		foreach (Autodesk.Revit.DB.Grid item in enumerable)
		{
			if (item.Curve is Autodesk.Revit.DB.Line line)
			{
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				System.Windows.Shapes.Line line2 = new System.Windows.Shapes.Line
				{
					X1 = FO2e0QSf8Go(endPoint.X),
					Y1 = TMYe06dA0Jm(endPoint.Y),
					X2 = FO2e0QSf8Go(endPoint2.X),
					Y2 = TMYe06dA0Jm(endPoint2.Y),
					Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(50, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
					StrokeThickness = 1.0,
					Cursor = Cursors.Hand,
					Tag = item
				};
				line2.MouseLeftButtonDown += gtQe0fNXL3V;
				((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(line2);
				System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
				{
					Width = num * 2.0,
					Height = num * 2.0,
					Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
					StrokeThickness = 1.0,
					Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(byte.MaxValue, 26, 29, 36)),
					RenderTransformOrigin = new Point(0.5, 0.5)
				};
				Canvas.SetLeft(element, FO2e0QSf8Go(endPoint.X) - num);
				Canvas.SetTop(element, TMYe06dA0Jm(endPoint.Y) - num);
				((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(element);
				TextBlock element2 = new TextBlock
				{
					Text = item.Name,
					Foreground = new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
					FontSize = 10.0,
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center,
					TextAlignment = TextAlignment.Center,
					Width = num * 2.0,
					Height = num * 2.0,
					Padding = new Thickness(0.0, 5.0, 0.0, 0.0),
					RenderTransformOrigin = new Point(0.5, 0.5)
				};
				Canvas.SetLeft(element2, FO2e0QSf8Go(endPoint.X) - num);
				Canvas.SetTop(element2, TMYe06dA0Jm(endPoint.Y) - num);
				((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(element2);
			}
		}
	}

	private double IDIe0X3wMi8(CurveLoop curveLoop_0)
	{
		double num = 0.0;
		foreach (Curve item in curveLoop_0)
		{
			num += item.Length;
		}
		return num;
	}

	private void kMje00v1Q4v()
	{
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		((System.Windows.Controls.Panel)DrawingCanvas).Children.Clear();
		BkIe0kR9Bjw.Clear();
		GoWe0rnKo8Q();
		double num = UnitUtils.ConvertToInternalUnits(QXpe01RAlQ4.OffsetValue, UnitTypeId.Millimeters);
		foreach (LeanConcreteFootprint footprint in QXpe01RAlQ4.Footprints)
		{
			if (!footprint.IsActive)
			{
				continue;
			}
			CurveLoop curveLoop = new CurveLoop();
			List<double> list = new List<double>();
			bool flag = true;
			foreach (FootprintEdge edge in footprint.Edges)
			{
				if (!(edge.RevitCurve == null))
				{
					curveLoop.Append(edge.RevitCurve);
					list.Add(edge.IsOffsetAllowed ? (0.0 - num) : 0.0);
					continue;
				}
				flag = false;
				break;
			}
			CurveLoop curveLoop2 = null;
			if (flag)
			{
				if (num <= 0.0)
				{
					curveLoop2 = curveLoop;
				}
				else
				{
					CurveLoop curveLoop3 = null;
					CurveLoop curveLoop4 = null;
					try
					{
						curveLoop3 = CurveLoop.CreateViaOffset(curveLoop, list, new XYZ(0.0, 0.0, 1.0));
					}
					catch
					{
					}
					try
					{
						curveLoop4 = CurveLoop.CreateViaOffset(curveLoop, list, new XYZ(0.0, 0.0, -1.0));
					}
					catch
					{
					}
					double num2 = IDIe0X3wMi8(curveLoop);
					double num3 = ((curveLoop3 != null) ? IDIe0X3wMi8(curveLoop3) : (-1.0));
					double num4 = ((curveLoop4 != null) ? IDIe0X3wMi8(curveLoop4) : (-1.0));
					if (!(num3 < num4) && num3 >= num2)
					{
						curveLoop2 = curveLoop3;
					}
					else
					{
						curveLoop2 = ((!(num4 <= num3) && num4 >= num2) ? curveLoop4 : curveLoop);
					}
				}
			}
			if (curveLoop2 != null)
			{
				Path path = new Path
				{
					Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(60, 0, 151, 167)),
					Stroke = Brushes.Transparent,
					StrokeThickness = 0.0
				};
				GeometryGroup geometryGroup = new GeometryGroup
				{
					FillRule = FillRule.EvenOdd
				};
				PathGeometry pathGeometry = new PathGeometry();
				PathFigure pathFigure = new PathFigure
				{
					IsClosed = true
				};
				bool flag2 = true;
				foreach (Curve item in curveLoop2)
				{
					Point val = new Point(FO2e0QSf8Go(item.GetEndPoint(0).X), TMYe06dA0Jm(item.GetEndPoint(0).Y));
					if (flag2)
					{
						pathFigure.StartPoint = val;
						flag2 = false;
					}
					else
					{
						pathFigure.Segments.Add(new System.Windows.Media.LineSegment(val, isStroked: true));
					}
				}
				pathGeometry.Figures.Add(pathFigure);
				geometryGroup.Children.Add(pathGeometry);
				if (!(num <= 0.0))
				{
					PathGeometry pathGeometry2 = new PathGeometry();
					PathFigure pathFigure2 = new PathFigure
					{
						IsClosed = true
					};
					flag2 = true;
					foreach (FootprintEdge edge2 in footprint.Edges)
					{
						Point val2 = new Point(FO2e0QSf8Go(edge2.StartX), TMYe06dA0Jm(edge2.StartY));
						if (!flag2)
						{
							pathFigure2.Segments.Add(new System.Windows.Media.LineSegment(val2, isStroked: true));
							continue;
						}
						pathFigure2.StartPoint = val2;
						flag2 = false;
					}
					pathGeometry2.Figures.Add(pathFigure2);
					geometryGroup.Children.Add(pathGeometry2);
				}
				path.Data = geometryGroup;
				((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(path);
			}
			foreach (FootprintEdge edge3 in footprint.Edges)
			{
				System.Windows.Shapes.Line line = new System.Windows.Shapes.Line
				{
					X1 = FO2e0QSf8Go(edge3.StartX),
					Y1 = TMYe06dA0Jm(edge3.StartY),
					X2 = FO2e0QSf8Go(edge3.EndX),
					Y2 = TMYe06dA0Jm(edge3.EndY),
					StrokeThickness = 3.0,
					Stroke = ((!edge3.IsOffsetAllowed) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(198, 40, 40)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 183, 77))),
					Cursor = Cursors.Hand
				};
				line.MouseLeftButtonDown += VFQe02d6kb1;
				BkIe0kR9Bjw[line] = edge3;
				((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(line);
			}
		}
		Cqee0Sq7KRW();
	}

	private void VFQe02d6kb1(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
		if (!(sender is System.Windows.Shapes.Line key) || !BkIe0kR9Bjw.ContainsKey(key))
		{
			return;
		}
		FootprintEdge kEnJiLLXkQB = BkIe0kR9Bjw[key];
		LeanConcreteFootprint leanConcreteFootprint = QXpe01RAlQ4.Footprints.FirstOrDefault((LeanConcreteFootprint f) => f.Edges.Contains(kEnJiLLXkQB));
		if (leanConcreteFootprint != null)
		{
			Element element = QXpe01RAlQ4.Doc.GetElement(leanConcreteFootprint.ElementId);
			bool flag;
			if (element != null && element.Category != null && (((flag = element.Category.Id.Value == -2001320L) && !QXpe01RAlQ4.IsPickBeamAllowed) || (!flag && !QXpe01RAlQ4.IsPickFoundationAllowed)))
			{
				return;
			}
		}
		kEnJiLLXkQB.IsOffsetAllowed = !kEnJiLLXkQB.IsOffsetAllowed;
		kMje00v1Q4v();
	}

	private void gtQe0fNXL3V(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
		if (!QXpe01RAlQ4.IsPickGridAllowed || !(sender is System.Windows.Shapes.Line { Tag: Autodesk.Revit.DB.Grid { Curve: Autodesk.Revit.DB.Line curve } }))
		{
			return;
		}
		bool flag = false;
		foreach (LeanConcreteFootprint footprint in QXpe01RAlQ4.Footprints)
		{
			foreach (FootprintEdge edge in footprint.Edges)
			{
				if (edge.IsOffsetAllowed && xVGe0ITLX5g(edge, curve))
				{
					edge.IsOffsetAllowed = false;
					flag = true;
				}
			}
		}
		if (flag)
		{
			kMje00v1Q4v();
		}
	}

	private bool xVGe0ITLX5g(FootprintEdge footprintEdge_0, Autodesk.Revit.DB.Line line_0)
	{
		XYZ point = new XYZ(footprintEdge_0.StartX, footprintEdge_0.StartY, 0.0);
		XYZ point2 = new XYZ(footprintEdge_0.EndX, footprintEdge_0.EndY, 0.0);
		XYZ endPoint = line_0.GetEndPoint(0);
		XYZ endPoint2 = line_0.GetEndPoint(1);
		Autodesk.Revit.DB.Line line = Autodesk.Revit.DB.Line.CreateUnbound(new XYZ(endPoint.X, endPoint.Y, 0.0), new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0));
		double num = line.Distance(point);
		double num2 = line.Distance(point2);
		double num3 = 0.49212598425196846;
		if (num >= num3 || !(num2 < num3))
		{
			return false;
		}
		return true;
	}

	private void PHSe0ytcxpe(object sender, MouseWheelEventArgs e)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		ScaleTransform canvasScaleTransform = CanvasScaleTransform;
		TranslateTransform kvXe0Asfj5p = KvXe0Asfj5p;
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = canvasScaleTransform.ScaleX * num;
		if (num2 >= 0.1 && num2 <= 50.0)
		{
			Point position = e.GetPosition((UIElement)sender);
			double num3 = (position.X - kvXe0Asfj5p.X) / canvasScaleTransform.ScaleX;
			double num4 = (position.Y - kvXe0Asfj5p.Y) / canvasScaleTransform.ScaleY;
			canvasScaleTransform.ScaleX = num2;
			canvasScaleTransform.ScaleY = num2;
			kvXe0Asfj5p.X = position.X - num3 * num2;
			kvXe0Asfj5p.Y = position.Y - num4 * num2;
			Cqee0Sq7KRW();
		}
	}

	private void Cqee0Sq7KRW()
	{
		double scaleX = CanvasScaleTransform.ScaleX;
		if (!(scaleX > 0.0))
		{
			return;
		}
		foreach (UIElement child in ((System.Windows.Controls.Panel)DrawingCanvas).Children)
		{
			if (child is Shape shape)
			{
				if (shape is Polygon || shape is Path)
				{
					shape.StrokeThickness = 0.0;
				}
				else if (shape is System.Windows.Shapes.Ellipse)
				{
					shape.StrokeThickness = 1.0 / scaleX;
					shape.RenderTransform = new ScaleTransform(1.0 / scaleX, 1.0 / scaleX);
				}
				else if (shape is System.Windows.Shapes.Line line)
				{
					if (line.Tag is Autodesk.Revit.DB.Grid)
					{
						line.StrokeThickness = 1.0 / scaleX;
					}
					else
					{
						line.StrokeThickness = 3.0 / scaleX;
					}
				}
			}
			else if (child is TextBlock textBlock)
			{
				textBlock.RenderTransform = new ScaleTransform(1.0 / scaleX, 1.0 / scaleX);
			}
		}
	}

	private void Fmoe0WglEGr(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CKEe0OYjW9R = true;
		V86e07qMZZG = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
	}

	private void zHwe08LTegT(object sender, MouseButtonEventArgs e)
	{
		CKEe0OYjW9R = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void qxne05kx9bi(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (CKEe0OYjW9R)
		{
			Point position = e.GetPosition((UIElement)sender);
			Vector val = position - V86e07qMZZG;
			KvXe0Asfj5p.X += val.X;
			KvXe0Asfj5p.Y += val.Y;
			V86e07qMZZG = position;
		}
	}


	[CompilerGenerated]
	private void QObe0urYHba(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "OffsetValue" || e.PropertyName == "AutoTrimThreshold" || e.PropertyName == "TriggerCanvasRedraw")
		{
			kMje00v1Q4v();
		}
	}

	internal static bool HdiBlvQN7VOK2E8p7Jf4()
	{
		return ikSBTgQN1orNnbNPneMV == null;
	}
}
