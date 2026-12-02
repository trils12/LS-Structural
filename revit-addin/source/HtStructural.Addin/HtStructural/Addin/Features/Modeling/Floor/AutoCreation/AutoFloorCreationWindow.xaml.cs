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
using Autodesk.Revit.DB;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Slab;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.Floor.AutoCreation;

public partial class AutoFloorCreationWindow : BaseWindow, IComponentConnector
{
	private Document DLt0ENf64L;

	private List<Element> Eun04N1wjV;

	private List<FloorBoundaryCandidate> KX20ob504s = new List<FloorBoundaryCandidate>();

	private List<Curve> i1E0kG7YmS = new List<Curve>();

	private double imX0A2eIrB;

	private double Fhn0FEjlVc;

	private double SVR0Ye2Xns;

	private double zWJ0dQMFEf;

	private bool LPZ0pbGjTq = true;

	private double nIc0tEoUPp = 1.0;

	private double LKq0zOY39A;

	private double Fvk2VhhA0j;

	private Point tDs2nfj3tL;

	private bool hTv2sbGycv;

	private SolidColorBrush DYb2H5lWPl;

	private SolidColorBrush Fv32Udugqq;

	private SolidColorBrush lvp2L4OyC8;

	[CompilerGenerated]
	private FloorType uxB2CnTLKq;

	[CompilerGenerated]
	private Level t4i2idEAA2;

	[CompilerGenerated]
	private double XkF2ebvxhh;

	[CompilerGenerated]
	private bool rOw2l8Unwr;

	[CompilerGenerated]
	private bool wDF2MGycU3;

	private bool XnL29kPKvc;

	internal static object kEuUaVh1QsvQLhB4ZnwQ;

	public FloorType SelectedFloorType
	{
		[CompilerGenerated]
		get
		{
			return uxB2CnTLKq;
		}
		[CompilerGenerated]
		private set
		{
			uxB2CnTLKq = value;
		}
	}

	public Level SelectedLevel
	{
		[CompilerGenerated]
		get
		{
			return t4i2idEAA2;
		}
		[CompilerGenerated]
		private set
		{
			t4i2idEAA2 = value;
		}
	}

	public double OffsetValue
	{
		[CompilerGenerated]
		get
		{
			return XkF2ebvxhh;
		}
		[CompilerGenerated]
		private set
		{
			XkF2ebvxhh = value;
		}
	}

	public bool RemoveExterior
	{
		[CompilerGenerated]
		get
		{
			return rOw2l8Unwr;
		}
		[CompilerGenerated]
		private set
		{
			rOw2l8Unwr = value;
		}
	}

	public bool IsSelectRegion
	{
		[CompilerGenerated]
		get
		{
			return wDF2MGycU3;
		}
		[CompilerGenerated]
		private set
		{
			wDF2MGycU3 = value;
		}
	}

	public List<CurveLoop> FinalLoops => (from x in KX20ob504s
		where x.IsSelected
		select x.Loop).ToList();

	public AutoFloorCreationWindow(Document document_1, List<Element> list_3)
	{
		InitializeComponent();
		DLt0ENf64L = document_1;
		Eun04N1wjV = list_3;
		tex06BgIUe();
		zxI0rjZEMQ();
		qb20h2Muoj();
		Loaded += MTm0wBisdX;
		SizeChanged += nnA0QdUiMt;
	}

	private void qb20h2Muoj()
	{
		try
		{
			System.Windows.Media.Color color = (System.Windows.Media.Color)FindResource("PrimaryColor");
			DYb2H5lWPl = new SolidColorBrush(System.Windows.Media.Color.FromArgb(35, color.R, color.G, color.B));
			lvp2L4OyC8 = new SolidColorBrush(color);
			System.Windows.Media.Color color2 = (System.Windows.Media.Color)FindResource("TextDisabledColor");
			Fv32Udugqq = new SolidColorBrush(System.Windows.Media.Color.FromArgb(12, color2.R, color2.G, color2.B));
		}
		catch
		{
			DYb2H5lWPl = new SolidColorBrush(System.Windows.Media.Color.FromArgb(30, 0, 120, 215));
			Fv32Udugqq = new SolidColorBrush(System.Windows.Media.Color.FromArgb(10, 128, 128, 128));
			lvp2L4OyC8 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(30, 144, byte.MaxValue));
		}
	}

	private void MTm0wBisdX(object sender, RoutedEventArgs e)
	{
		cBi02uIGNl();
	}

	private void nnA0QdUiMt(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)WpfCanvas).ActualWidth > 0.0 && ((FrameworkElement)WpfCanvas).ActualHeight > 0.0 && LPZ0pbGjTq)
		{
			ZoomFit();
			LPZ0pbGjTq = false;
		}
	}

	private void tex06BgIUe()
	{
		List<FloorType> source = (from FloorType x in new FilteredElementCollector(DLt0ENf64L).OfClass(typeof(FloorType))
			orderby x.Name
			select x).ToList();
		List<FloorType> list = source.Where((FloorType x) => !x.IsFoundationSlab).ToList();
		List<FloorType> list2 = source.Where((FloorType x) => x.IsFoundationSlab).ToList();
		((ItemsControl)cmbFloorTypes).ItemsSource = list;
		if (list.Any())
		{
			((Selector)cmbFloorTypes).SelectedIndex = 0;
		}
		((ItemsControl)cmbFoundationTypes).ItemsSource = list2;
		if (list2.Any())
		{
			((Selector)cmbFoundationTypes).SelectedIndex = 0;
		}
		List<Level> list3 = (from Level x in new FilteredElementCollector(DLt0ENf64L).OfClass(typeof(Level))
			orderby x.Elevation
			select x).ToList();
		((ItemsControl)cmbLevels).ItemsSource = list3;
		View activeView = DLt0ENf64L.ActiveView;
		ViewPlan nKbT15ZMUD0 = activeView as ViewPlan;
		if (nKbT15ZMUD0 == null || nKbT15ZMUD0.GenLevel == null)
		{
			if (list3.Any())
			{
				((Selector)cmbLevels).SelectedIndex = 0;
			}
			return;
		}
		Level level = list3.FirstOrDefault((Level x) => x.Id == nKbT15ZMUD0.GenLevel.Id);
		if (level == null)
		{
			if (list3.Any())
			{
				((Selector)cmbLevels).SelectedIndex = 0;
			}
		}
		else
		{
			((Selector)cmbLevels).SelectedItem = level;
		}
	}

	private void zxI0rjZEMQ()
	{
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		bool flag = false;
		if (Eun04N1wjV != null && Eun04N1wjV.Count > 0)
		{
			foreach (Element item in Eun04N1wjV)
			{
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					num = Math.Min(num, boundingBoxXYZ.Min.X);
					num2 = Math.Max(num2, boundingBoxXYZ.Max.X);
					num3 = Math.Min(num3, boundingBoxXYZ.Min.Y);
					num4 = Math.Max(num4, boundingBoxXYZ.Max.Y);
					flag = true;
				}
			}
		}
		if (!flag)
		{
			imX0A2eIrB = -50.0;
			Fhn0FEjlVc = 50.0;
			SVR0Ye2Xns = -50.0;
			zWJ0dQMFEf = 50.0;
		}
		else
		{
			imX0A2eIrB = num - 10.0;
			Fhn0FEjlVc = num2 + 10.0;
			SVR0Ye2Xns = num3 - 10.0;
			zWJ0dQMFEf = num4 + 10.0;
		}
	}

	private Point Pf70XxNT7M(XYZ xyz_0)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		double num = (xyz_0.X - imX0A2eIrB) * 50.0 * nIc0tEoUPp + LKq0zOY39A;
		double num2 = (zWJ0dQMFEf - xyz_0.Y) * 50.0 * nIc0tEoUPp + Fvk2VhhA0j;
		return new Point(num, num2);
	}

	private double cfo00cEfOr()
	{
		if (txtTolerance == null || !double.TryParse(((TextBox)txtTolerance).Text, out var result) || !(result > 0.0))
		{
			return 300.0;
		}
		return result;
	}

	private void cBi02uIGNl()
	{
		if (DLt0ENf64L == null || Eun04N1wjV == null || !(((Selector)cmbLevels).SelectedItem is Level level_))
		{
			return;
		}
		double double_ = cfo00cEfOr();
		List<FloorBoundaryCandidate> source = KX20ob504s.ToList();
		List<CurveLoop> list = SlabGeometryHelper.Ty4nFlxFTFn(DLt0ENf64L, level_, Eun04N1wjV, double_, bool_0: false, out i1E0kG7YmS);
		KX20ob504s.Clear();
		foreach (CurveLoop item in list)
		{
			FloorBoundaryCandidate floorBoundaryCandidate2 = new FloorBoundaryCandidate
			{
				Loop = item,
				IsSelected = true
			};
			XYZ hU5T11NtUZB = zAW0fLJ0Zx(item);
			FloorBoundaryCandidate floorBoundaryCandidate3 = source.FirstOrDefault((FloorBoundaryCandidate x) => zAW0fLJ0Zx(x.Loop).DistanceTo(hU5T11NtUZB) < 1.5);
			if (floorBoundaryCandidate3 != null)
			{
				floorBoundaryCandidate2.IsSelected = floorBoundaryCandidate3.IsSelected;
			}
			KX20ob504s.Add(floorBoundaryCandidate2);
		}
	}

	private XYZ zAW0fLJ0Zx(CurveLoop curveLoop_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		int num4 = 0;
		foreach (Curve item in curveLoop_0)
		{
			XYZ endPoint = item.GetEndPoint(0);
			num += endPoint.X;
			num2 += endPoint.Y;
			num3 += endPoint.Z;
			num4++;
		}
		if (num4 != 0)
		{
			return new XYZ(num / (double)num4, num2 / (double)num4, num3 / (double)num4);
		}
		return XYZ.Zero;
	}

	private void p8j0IFUqkf()
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		((System.Windows.Controls.Panel)WpfCanvas).Children.Clear();
		Brush stroke = (FindResource("BorderBrush") as Brush) ?? new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 74, 106));
		Brush fill = (FindResource("BodyBgBrush") as Brush) ?? new SolidColorBrush(System.Windows.Media.Color.FromRgb(26, 26, 46));
		Brush foreground = (FindResource("TextPrimaryBrush") as Brush) ?? new SolidColorBrush(System.Windows.Media.Color.FromRgb(224, 224, 240));
		Brush stroke2 = (FindResource("GoldBrush") as Brush) ?? new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 202, 40));
		foreach (FloorBoundaryCandidate D7CT1qeAvfL in KX20ob504s)
		{
			PointCollection pointCollection = new PointCollection();
			foreach (Curve item in D7CT1qeAvfL.Loop)
			{
				IList<XYZ> list = item.Tessellate();
				for (int i = 0; i < list.Count - 1; i++)
				{
					pointCollection.Add(Pf70XxNT7M(list[i]));
				}
			}
			Polygon PSZT1gmgCq0 = new Polygon
			{
				Points = pointCollection,
				Fill = ((!D7CT1qeAvfL.IsSelected) ? Fv32Udugqq : DYb2H5lWPl),
				Stroke = lvp2L4OyC8,
				StrokeThickness = 1.0,
				Cursor = Cursors.Hand
			};
			PSZT1gmgCq0.MouseDown += (object sender, MouseButtonEventArgs e) =>
			{
				if (e.ChangedButton == MouseButton.Left)
				{
					D7CT1qeAvfL.IsSelected = !D7CT1qeAvfL.IsSelected;
					PSZT1gmgCq0.Fill = (D7CT1qeAvfL.IsSelected ? DYb2H5lWPl : Fv32Udugqq);
					e.Handled = true;
				}
			};
			double value = Omx0y8wh4a(D7CT1qeAvfL.Loop);
			PSZT1gmgCq0.ToolTip = $"Diện tích: ~{Math.Round(value, 1)} m2";
			D7CT1qeAvfL.PolygonElement = PSZT1gmgCq0;
			((System.Windows.Controls.Panel)WpfCanvas).Children.Add(PSZT1gmgCq0);
		}
		foreach (Element item2 in Eun04N1wjV.Where((Element e) => e.Category != null && e.Category.Id.bqynAg4Pog4() == -2001320).ToList())
		{
			Curve curve = SlabGeometryHelper.lGinFoDynPC(item2);
			if (curve == null)
			{
				continue;
			}
			double beamWidth = SlabGeometryHelper.GetBeamWidth(item2);
			XYZ xYZ = SlabGeometryHelper.G9nnFqJV9FH(item2, curve);
			IList<XYZ> list2 = curve.Tessellate();
			if (list2.Count >= 2)
			{
				double num = beamWidth * 50.0 * nIc0tEoUPp;
				if (!(num >= 2.0))
				{
					num = 2.0;
				}
				Path path = new Path
				{
					Stroke = stroke2,
					StrokeThickness = num,
					StrokeStartLineCap = PenLineCap.Flat,
					StrokeEndLineCap = PenLineCap.Flat,
					StrokeLineJoin = PenLineJoin.Round,
					Opacity = 0.85
				};
				PathGeometry pathGeometry = new PathGeometry();
				PathFigure pathFigure = new PathFigure();
				Point startPoint = Pf70XxNT7M(list2[0] + xYZ);
				pathFigure.StartPoint = startPoint;
				pathFigure.IsClosed = false;
				for (int num2 = 1; num2 < list2.Count; num2++)
				{
					Point point = Pf70XxNT7M(list2[num2] + xYZ);
					pathFigure.Segments.Add(new System.Windows.Media.LineSegment(point, isStroked: true));
				}
				pathGeometry.Figures.Add(pathFigure);
				path.Data = pathGeometry;
				((System.Windows.Controls.Panel)WpfCanvas).Children.Add(path);
			}
		}
		SolidColorBrush stroke3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54));
		foreach (Curve i1E0kG7Ym in i1E0kG7YmS)
		{
			Point val = Pf70XxNT7M(i1E0kG7Ym.GetEndPoint(0));
			Point val2 = Pf70XxNT7M(i1E0kG7Ym.GetEndPoint(1));
			System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
			line.X1 = val.X;
			line.Y1 = val.Y;
			line.X2 = val2.X;
			line.Y2 = val2.Y;
			line.Stroke = stroke3;
			line.StrokeThickness = 1.8;
			line.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 3.0 });
			line.Opacity = 0.9;
			System.Windows.Shapes.Line element = line;
			((System.Windows.Controls.Panel)WpfCanvas).Children.Add(element);
		}
		foreach (Autodesk.Revit.DB.Grid item3 in new FilteredElementCollector(DLt0ENf64L, DLt0ENf64L.ActiveView.Id).OfClass(typeof(Autodesk.Revit.DB.Grid)).Cast<Autodesk.Revit.DB.Grid>().ToList())
		{
			Curve curve2 = item3.Curve;
			if (!(curve2 == null))
			{
				Point val3 = Pf70XxNT7M(curve2.GetEndPoint(0));
				Point val4 = Pf70XxNT7M(curve2.GetEndPoint(1));
				System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
				line.X1 = val3.X;
				line.Y1 = val3.Y;
				line.X2 = val4.X;
				line.Y2 = val4.Y;
				line.Stroke = stroke;
				line.StrokeThickness = 0.8;
				line.StrokeDashArray = new DoubleCollection(new double[2] { 6.0, 4.0 });
				line.Opacity = 0.5;
				System.Windows.Shapes.Line element2 = line;
				((System.Windows.Controls.Panel)WpfCanvas).Children.Add(element2);
				Point[] array = new Point[2] { val3, val4 };
				for (int num3 = 0; num3 < array.Length; num3++)
				{
					Point val5 = array[num3];
					System.Windows.Shapes.Ellipse element3 = new System.Windows.Shapes.Ellipse
					{
						Width = 20.0,
						Height = 20.0,
						Fill = fill,
						Stroke = stroke,
						StrokeThickness = 1.0
					};
					Canvas.SetLeft(element3, val5.X - 10.0);
					Canvas.SetTop(element3, val5.Y - 10.0);
					((System.Windows.Controls.Panel)WpfCanvas).Children.Add(element3);
					TextBlock child = new TextBlock
					{
						Text = item3.Name,
						Foreground = foreground,
						FontSize = 9.5,
						FontWeight = FontWeights.Bold,
						HorizontalAlignment = HorizontalAlignment.Center,
						VerticalAlignment = VerticalAlignment.Center
					};
					Viewbox element4 = new Viewbox
					{
						Child = child,
						Width = 14.0,
						Height = 14.0
					};
					Canvas.SetLeft(element4, val5.X - 7.0);
					Canvas.SetTop(element4, val5.Y - 7.0);
					((System.Windows.Controls.Panel)WpfCanvas).Children.Add(element4);
				}
			}
		}
	}

	private double Omx0y8wh4a(CurveLoop curveLoop_0)
	{
		double num = 0.0;
		List<XYZ> list = new List<XYZ>();
		foreach (Curve item in curveLoop_0)
		{
			list.Add(item.GetEndPoint(0));
		}
		int index = list.Count - 1;
		for (int i = 0; i < list.Count; i++)
		{
			num += (list[index].X + list[i].X) * (list[index].Y - list[i].Y);
			index = i;
		}
		return Math.Abs(num / 2.0) * 0.092903;
	}

	private void ZoomFit()
	{
		if (!(((FrameworkElement)WpfCanvas).Parent is FrameworkElement { ActualWidth: var num, ActualHeight: var num2 }))
		{
			return;
		}
		if (!(num > 0.0) || num2 <= 0.0)
		{
			num = 700.0;
			num2 = 650.0;
		}
		double num3 = Fhn0FEjlVc - imX0A2eIrB;
		double num4 = zWJ0dQMFEf - SVR0Ye2Xns;
		if (num3 > 0.0 && num4 > 0.0)
		{
			double val = num / (num3 * 50.0);
			double val2 = num2 / (num4 * 50.0);
			nIc0tEoUPp = Math.Min(val, val2) * 0.95;
			if (!(nIc0tEoUPp > 0.0))
			{
				nIc0tEoUPp = 1.0;
			}
			LKq0zOY39A = (num - num3 * 50.0 * nIc0tEoUPp) / 2.0;
			Fvk2VhhA0j = (num2 - num4 * 50.0 * nIc0tEoUPp) / 2.0;
			p8j0IFUqkf();
		}
	}

	private void B720S7172e(object sender, MouseWheelEventArgs e)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = nIc0tEoUPp * num;
		if (num2 >= 0.01 && !(num2 > 200.0))
		{
			Point position = e.GetPosition((UIElement)sender);
			double num3 = (position.X - LKq0zOY39A) / (50.0 * nIc0tEoUPp);
			double num4 = (position.Y - Fvk2VhhA0j) / (50.0 * nIc0tEoUPp);
			nIc0tEoUPp = num2;
			LKq0zOY39A = position.X - num3 * 50.0 * nIc0tEoUPp;
			Fvk2VhhA0j = position.Y - num4 * 50.0 * nIc0tEoUPp;
			p8j0IFUqkf();
		}
	}

	private void Ief0WyvVeZ(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		hTv2sbGycv = true;
		tDs2nfj3tL = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
	}

	private void unb08oYRHm(object sender, MouseButtonEventArgs e)
	{
		hTv2sbGycv = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void aqv05R5dGH(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (hTv2sbGycv)
		{
			Point position = e.GetPosition((UIElement)sender);
			Vector val = position - tDs2nfj3tL;
			LKq0zOY39A += val.X;
			Fvk2VhhA0j += val.Y;
			tDs2nfj3tL = position;
			p8j0IFUqkf();
		}
	}

	private void xcT0uSEDlR(object sender, RoutedEventArgs e)
	{
		ZoomFit();
	}

	private void TdE01hj2rY(object sender, SelectionChangedEventArgs e)
	{
		if (!LPZ0pbGjTq)
		{
			cBi02uIGNl();
			p8j0IFUqkf();
		}
	}

	private void sBQ07hpDWj(object sender, RoutedEventArgs e)
	{
		if (!LPZ0pbGjTq)
		{
			cBi02uIGNl();
			p8j0IFUqkf();
		}
	}

	private void MMb0O128wc(object sender, TextChangedEventArgs e)
	{
		if (!LPZ0pbGjTq)
		{
			cBi02uIGNl();
			p8j0IFUqkf();
		}
	}

	private bool uOf0q6jGIF()
	{
		if (((Selector)tabControl).SelectedIndex != 0)
		{
			SelectedFloorType = ((Selector)cmbFoundationTypes).SelectedItem as FloorType;
		}
		else
		{
			SelectedFloorType = ((Selector)cmbFloorTypes).SelectedItem as FloorType;
		}
		SelectedLevel = ((Selector)cmbLevels).SelectedItem as Level;
		if (SelectedFloorType == null)
		{
			MessageBox.Show(Strings.Common_Msg_PleaseSelectFloorType, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return false;
		}
		if (SelectedLevel != null)
		{
			if (double.TryParse(txtOffset.Text, out var result))
			{
				OffsetValue = result / 304.8;
				RemoveExterior = false;
				return true;
			}
			MessageBox.Show(Strings.Common_Msg_InvalidOffset, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return false;
		}
		MessageBox.Show(Strings.Common_Msg_PleaseSelectLevel2, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		return false;
	}

	private void NR00gdBhH5(object sender, RoutedEventArgs e)
	{
		if (uOf0q6jGIF())
		{
			IsSelectRegion = false;
			DialogResult = true;
			Close();
		}
	}

	private void Yjv0aEaos7(object sender, RoutedEventArgs e)
	{
		if (uOf0q6jGIF())
		{
			IsSelectRegion = true;
			DialogResult = true;
			Close();
		}
	}

	private void dUi0KQlEb1(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool pfKquNh16RL2x5eqwlHL()
	{
		return kEuUaVh1QsvQLhB4ZnwQ == null;
	}
}
