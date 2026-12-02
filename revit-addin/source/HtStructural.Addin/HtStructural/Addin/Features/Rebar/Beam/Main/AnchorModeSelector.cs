using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using HtStructural.Addin.UI.Controls;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class AnchorModeSelector : ContentControl
{
	public static readonly DependencyProperty yWmjawU6GS;

	public static readonly DependencyProperty zNsjKbrSQN;

	public static readonly DependencyProperty McBjE5XDXF;

	public static readonly DependencyProperty gtWj4Kxhys;

	[CompilerGenerated]
	private int hNsjokjsxQ;

	[CompilerGenerated]
	private int AKmjkooNce;

	public static readonly RoutedEvent AKsjAAd5Ok;

	public static readonly RoutedEvent qCfjFtpjbZ;

	private readonly ComboBox P95jYsyHwt;

	private List<AnchorModeOption> sqkjd4pJxP;

	private bool FlOjpL8iVX;

	private bool niljtQai37;

	private static object LNXOSWhSvlMrypVOJUO0;

	public bool IsExtend
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(yWmjawU6GS);
		}
		set
		{
			((DependencyObject)this).SetValue(yWmjawU6GS, (object)value);
		}
	}

	public bool IsHook
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(zNsjKbrSQN);
		}
		set
		{
			((DependencyObject)this).SetValue(zNsjKbrSQN, (object)value);
		}
	}

	public bool IsStraight
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(McBjE5XDXF);
		}
		set
		{
			((DependencyObject)this).SetValue(McBjE5XDXF, (object)value);
		}
	}

	public string Position
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(gtWj4Kxhys);
		}
		set
		{
			((DependencyObject)this).SetValue(gtWj4Kxhys, (object)value);
		}
	}

	public int GroupIndex
	{
		[CompilerGenerated]
		get
		{
			return hNsjokjsxQ;
		}
		[CompilerGenerated]
		set
		{
			hNsjokjsxQ = value;
		}
	}

	public int SupportIndex
	{
		[CompilerGenerated]
		get
		{
			return AKmjkooNce;
		}
		[CompilerGenerated]
		set
		{
			AKmjkooNce = value;
		}
	}

	public event EventHandler Activated;

	public AnchorModeSelector()
	{
		P95jYsyHwt = new ComboBox
		{
			Height = 30.0,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalContentAlignment = VerticalAlignment.Center
		};
		Content = P95jYsyHwt;
		Focusable = false;
		P95jYsyHwt.SelectionChanged += OQNj1yB7eH;
		P95jYsyHwt.DropDownOpened += (object? sender, EventArgs e) =>
		{
			aIijWEOnJU();
		};
		P95jYsyHwt.GotKeyboardFocus += (object sender, KeyboardFocusChangedEventArgs e) =>
		{
			aIijWEOnJU();
		};
		Loaded += luujIuJyt7;
	}

	private void luujIuJyt7(object sender, RoutedEventArgs e)
	{
		if (!niljtQai37)
		{
			l0Oj8bIKd6();
			niljtQai37 = true;
		}
		LIuju1YR61();
	}

	private static void ur2jy99MS7(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is AnchorModeSelector { niljtQai37: not false, FlOjpL8iVX: false } anchorModeSelector)
		{
			anchorModeSelector.LIuju1YR61();
		}
	}

	private static void ymHjSVqfBD(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is AnchorModeSelector { niljtQai37: not false } anchorModeSelector)
		{
			anchorModeSelector.l0Oj8bIKd6();
			anchorModeSelector.LIuju1YR61();
		}
	}

	private void aIijWEOnJU()
	{
		Activated?.Invoke(this, EventArgs.Empty);
	}

	private void l0Oj8bIKd6()
	{
		FlOjpL8iVX = true;
		try
		{
			string string_ = Position ?? "Top";
			sqkjd4pJxP = new List<AnchorModeOption>
			{
				new AnchorModeOption
				{
					Mode = AnchorMode.Straight,
					Name = "Tự động theo La",
					Icon = dHgjOmbDO1(string_, AnchorMode.Straight)
				},
				new AnchorModeOption
				{
					Mode = AnchorMode.ExtendHook,
					Name = "Vươn + Bẻ ke",
					Icon = dHgjOmbDO1(string_, AnchorMode.ExtendHook)
				},
				new AnchorModeOption
				{
					Mode = AnchorMode.Extend,
					Name = "Thẳng (Không ke)",
					Icon = dHgjOmbDO1(string_, AnchorMode.Extend)
				}
			};
			FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(StackPanel));
			frameworkElementFactory.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
			FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(Image));
			frameworkElementFactory2.SetBinding(Image.SourceProperty, new Binding("Icon"));
			frameworkElementFactory2.SetValue(FrameworkElement.WidthProperty, 40.0);
			frameworkElementFactory2.SetValue(FrameworkElement.HeightProperty, 28.0);
			frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
			frameworkElementFactory.AppendChild(frameworkElementFactory2);
			FrameworkElementFactory frameworkElementFactory3 = new FrameworkElementFactory(typeof(TextBlock));
			frameworkElementFactory3.SetBinding(TextBlock.TextProperty, new Binding("Name"));
			frameworkElementFactory3.SetValue(FrameworkElement.MarginProperty, new Thickness(8.0, 0.0, 0.0, 0.0));
			frameworkElementFactory3.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
			frameworkElementFactory.AppendChild(frameworkElementFactory3);
			P95jYsyHwt.ItemTemplate = new DataTemplate
			{
				VisualTree = frameworkElementFactory
			};
			P95jYsyHwt.ItemsSource = sqkjd4pJxP;
		}
		finally
		{
			FlOjpL8iVX = false;
		}
	}

	private static AnchorMode? iOpj5nRcKS(bool bool_2, bool bool_3, bool bool_4)
	{
		if (!bool_4 || bool_3)
		{
			if (!bool_3)
			{
				return AnchorMode.Extend;
			}
			return AnchorMode.ExtendHook;
		}
		return AnchorMode.Straight;
	}

	private void LIuju1YR61()
	{
		if (sqkjd4pJxP == null)
		{
			return;
		}
		FlOjpL8iVX = true;
		try
		{
			AnchorMode? anchorMode = iOpj5nRcKS(IsExtend, IsHook, IsStraight);
			AnchorModeOption selectedItem = null;
			if (anchorMode.HasValue)
			{
				foreach (AnchorModeOption item in sqkjd4pJxP)
				{
					if (item.Mode == anchorMode.Value)
					{
						selectedItem = item;
						break;
					}
				}
			}
			P95jYsyHwt.SelectedItem = selectedItem;
		}
		finally
		{
			FlOjpL8iVX = false;
		}
	}

	private void OQNj1yB7eH(object sender, SelectionChangedEventArgs e)
	{
		if (FlOjpL8iVX || !(P95jYsyHwt.SelectedItem is AnchorModeOption qpPO9PjQW2AYjQHrCl9))
		{
			return;
		}
		bool flag = qpPO9PjQW2AYjQHrCl9.Mode == AnchorMode.Extend || qpPO9PjQW2AYjQHrCl9.Mode == AnchorMode.ExtendHook;
		bool flag2 = qpPO9PjQW2AYjQHrCl9.Mode == AnchorMode.ExtendHook;
		bool flag3 = qpPO9PjQW2AYjQHrCl9.Mode == AnchorMode.Straight;
		RaiseEvent(new RoutedEventArgs(AKsjAAd5Ok, this));
		FlOjpL8iVX = true;
		try
		{
			if (!flag)
			{
				((DependencyObject)this).SetCurrentValue(yWmjawU6GS, (object)false);
			}
			if (!flag2)
			{
				((DependencyObject)this).SetCurrentValue(zNsjKbrSQN, (object)false);
			}
			if (!flag3)
			{
				((DependencyObject)this).SetCurrentValue(McBjE5XDXF, (object)false);
			}
			if (flag)
			{
				((DependencyObject)this).SetCurrentValue(yWmjawU6GS, (object)true);
			}
			if (flag2)
			{
				((DependencyObject)this).SetCurrentValue(zNsjKbrSQN, (object)true);
			}
			if (flag3)
			{
				((DependencyObject)this).SetCurrentValue(McBjE5XDXF, (object)true);
			}
		}
		finally
		{
			FlOjpL8iVX = false;
			RaiseEvent(new RoutedEventArgs(qCfjFtpjbZ, this));
		}
		aIijWEOnJU();
	}

	private Brush aFZj7FuxbP(string string_0, Color color_0)
	{
		return (TryFindResource(string_0) as Brush) ?? new SolidColorBrush(color_0);
	}

	private ImageSource dHgjOmbDO1(string string_0, AnchorMode anchorMode_0)
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		bool flag = string_0 == "Bot";
		bool flag2 = string_0 == "Add";
		double num = ((!flag) ? 8 : 24);
		double num2 = ((!flag2) ? 3 : 12);
		double num3 = (flag ? (-12) : 12);
		double num4;
		if (anchorMode_0 != AnchorMode.Extend)
		{
			num4 = ((anchorMode_0 != AnchorMode.ExtendHook) ? 34.0 : 38.0);
		}
		else
		{
			num4 = 36.0;
		}
		bool flag3 = anchorMode_0 == AnchorMode.Hook || anchorMode_0 == AnchorMode.ExtendHook || anchorMode_0 == AnchorMode.StraightHook;
		bool flag4 = anchorMode_0 == AnchorMode.Straight;
		Brush brush = aFZj7FuxbP("TextPrimaryBrush", Color.FromRgb(224, 226, 236));
		Brush brush2 = aFZj7FuxbP("AccentBrush", Color.FromRgb(100, 110, 133));
		Brush brush3 = aFZj7FuxbP("RowAltBgBrush", Color.FromRgb(28, 30, 38));
		Brush brush4 = aFZj7FuxbP("SidebarBgBrush", Color.FromRgb(40, 42, 52));
		Brush brush5 = aFZj7FuxbP("PrimaryBrush", Color.FromRgb(74, 82, 104));
		DrawingGroup drawingGroup = new DrawingGroup
		{
			Children = { (Drawing)new GeometryDrawing(Brushes.Transparent, null, new RectangleGeometry(new Rect(0.0, 0.0, 44.0, 32.0))) }
		};
		Pen pen = new Pen(brush5, 1.0);
		pen.DashStyle = new DashStyle(new double[2] { 2.0, 2.0 }, 0.0);
		Pen pen2 = pen;
		drawingGroup.Children.Add(new GeometryDrawing(brush3, pen2, new RectangleGeometry(new Rect(1.0, 3.0, 26.0, 26.0))));
		Pen pen3 = new Pen(brush2, 1.5);
		drawingGroup.Children.Add(new GeometryDrawing(brush4, pen3, new RectangleGeometry(new Rect(26.0, 1.0, 16.0, 30.0))));
		PathFigure pathFigure = new PathFigure
		{
			StartPoint = new Point(num2, num),
			IsClosed = false
		};
		pathFigure.Segments.Add(new LineSegment(new Point(num4, num), isStroked: true));
		if (flag3)
		{
			pathFigure.Segments.Add(new LineSegment(new Point(num4, num + num3), isStroked: true));
		}
		PathGeometry pathGeometry = new PathGeometry();
		pathGeometry.Figures.Add(pathFigure);
		Pen pen4 = new Pen(brush, 2.2)
		{
			StartLineCap = PenLineCap.Round,
			EndLineCap = PenLineCap.Round,
			LineJoin = PenLineJoin.Round
		};
		drawingGroup.Children.Add(new GeometryDrawing(null, pen4, pathGeometry));
		if (flag4)
		{
			PathFigure pathFigure2 = new PathFigure
			{
				StartPoint = new Point(num4, num),
				IsClosed = false
			};
			pathFigure2.Segments.Add(new LineSegment(new Point(num4, num + num3), isStroked: true));
			PathGeometry pathGeometry2 = new PathGeometry();
			pathGeometry2.Figures.Add(pathFigure2);
			pen = new Pen(brush, 1.6);
			pen.DashStyle = new DashStyle(new double[2] { 1.5, 1.5 }, 0.0);
			pen.StartLineCap = PenLineCap.Round;
			pen.EndLineCap = PenLineCap.Round;
			Pen pen5 = pen;
			drawingGroup.Children.Add(new GeometryDrawing(null, pen5, pathGeometry2));
		}
		DrawingImage drawingImage = new DrawingImage(drawingGroup);
		if (((Freezable)drawingImage).CanFreeze)
		{
			((Freezable)drawingImage).Freeze();
		}
		return drawingImage;
	}

	static AnchorModeSelector()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		yWmjawU6GS = DependencyProperty.Register("IsExtend", typeof(bool), typeof(AnchorModeSelector), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, ur2jy99MS7));
		zNsjKbrSQN = DependencyProperty.Register("IsHook", typeof(bool), typeof(AnchorModeSelector), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, ur2jy99MS7));
		McBjE5XDXF = DependencyProperty.Register("IsStraight", typeof(bool), typeof(AnchorModeSelector), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, ur2jy99MS7));
		gtWj4Kxhys = DependencyProperty.Register("Position", typeof(string), typeof(AnchorModeSelector), new PropertyMetadata((object)"Top", (PropertyChangedCallback)ymHjSVqfBD));
		AKsjAAd5Ok = EventManager.RegisterRoutedEvent("ChangeStarting", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(AnchorModeSelector));
		qCfjFtpjbZ = EventManager.RegisterRoutedEvent("ChangeCompleted", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(AnchorModeSelector));
	}

	[CompilerGenerated]
	private void xU3jqWqiOI(object? sender, EventArgs e)
	{
		aIijWEOnJU();
	}

	[CompilerGenerated]
	private void zkVjgshOX1(object sender, KeyboardFocusChangedEventArgs e)
	{
		aIijWEOnJU();
	}

	internal static bool aJq5X0hSBxsAdhR97B8g()
	{
		return LNXOSWhSvlMrypVOJUO0 == null;
	}
}
