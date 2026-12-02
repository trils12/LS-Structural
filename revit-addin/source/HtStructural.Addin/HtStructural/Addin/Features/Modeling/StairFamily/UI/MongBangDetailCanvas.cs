using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public class MongBangDetailCanvas : FrameworkElement
{
	private enum CanvasDragMode
	{
		None,
		PanSheet,
		DragSectionCut,
		DragTag,
		DragViewBlock
	}

	public static readonly DependencyProperty OoiiMkNJ6sb;

	public static readonly DependencyProperty JNRiMAFbZv2;

	public static readonly DependencyProperty hWBiMFGkQbk;

	[CompilerGenerated]
	private Action<int, double> tH6iMYj7uj4;

	[CompilerGenerated]
	private Action<int, Point> NtdiMdcgvUP;

	[CompilerGenerated]
	private Action<string, double, double> gcxiMpAfs1e;

	[CompilerGenerated]
	private Action<int, int> vxSiMtVrLt8;

	[CompilerGenerated]
	private Action<Point, Point> W4yiMzeOv4X;

	[CompilerGenerated]
	private Action KFki9VPYNgq;

	private MongBangDetailSheet Jwai9nH0hgn;

	private double UGqi9sLYrHC = 0.08;

	private double xSGi9HPulmV = 20.0;

	private double JcHi9UOjbtr = 400.0;

	private bool oSHi9LKmM8A;

	private CanvasDragMode Txsi9CcuXpf;

	private CanvasDragMode elJi9ikVNf1;

	private Point fcYi9eJom5I;

	private Point o3Xi9lEIr6D;

	private double b0ti9McHTLy;

	private double dCui99XK0g3;

	private Point EXFi9xRPBY6;

	private int uDPi9mxJEdb = -1;

	private double b8Oi9jhWkwk;

	private double w9ei9N5iY6B;

	private bool ufDi9c4TflH;

	private int NEui9TiRZxb = -1;

	private string alZi93h84aO = string.Empty;

	private int utYi9ZHL827 = -1;

	private SectionBarDotHitTarget P8hi9PTAcWS;

	private System.Windows.Rect? vNxi9RwyWMM;

	private System.Windows.Point? lAai9Jc7s48;

	private Point swXi9DTqOQi;

	private bool i6Ii9buqURK;

	private string sLai9vWeFeE = string.Empty;

	private readonly List<Point> E1Ci9B9Plf4 = new List<Point>();

	private readonly List<Tuple<Point, Point>> Sd1i9GyBa0H = new List<Tuple<Point, Point>>();

	private int Ixfi9hjAFpl = -1;

	private int vtQi9wTVoWD = -1;

	private int va8i9QQ0KEL = -1;

	private int naui96ueu5m = -1;

	private string btBi9roEMAh;

	private Point NN2i9XDK4ve;

	private bool NIJi907GJKw;

	private System.Windows.Point? TMHi92YeF0l;

	private string u5si9f6l9h1 = string.Empty;

	private int edxi9I5mGEa = -1;

	private object Wr4i9yRGcaL;

	private double WwXi9SQmVGw = -1.0;

	private MongBangDetailSheet lsDi9WQbswT;

	private bool cE8i98miUqA;

	private double afKi95FTZyH = -1.0;

	private bool Sgui9umEfTT;

	private bool htCi91qOHoK;

	private bool hLFi976apph;

	private double knIi9OE5P2M = 1.0;

	private readonly Dictionary<string, Brush> DQii9qwZCxe = new Dictionary<string, Brush>(StringComparer.OrdinalIgnoreCase);

	private static readonly Typeface YWyi9gBvpWT;

	private static readonly Typeface OLSi9aTfoQg;

	private static readonly Typeface uvbi9KbrbCw;

	private static readonly Typeface uGUi9EP6Xbs;

	private static readonly Brush CanvasBgBrush;

	private static readonly Brush gAWi9408tMW;

	private static readonly Brush xOYi9o8dbhJ;

	private static readonly Brush uOyi9kXFB2e;

	private static readonly Brush uRxi9AtWFGc;

	private static readonly Brush DvQi9FWReDf;

	private static readonly Brush Oyui9YqXjtF;

	private static readonly Brush H8Si9dQE3Cc;

	private static readonly Brush I6xi9pLEI8h;

	private static readonly Brush JQsi9tZNKO5;

	private static readonly Brush fs7i9zStCNr;

	private static readonly Brush CCsixVbByN4;

	private static readonly Brush aAcixnj2hMu;

	private static readonly Brush PigixsrFwqy;

	private static readonly Brush hQgixH9a00Q;

	private static readonly Brush IWSixU40KlK;

	private static readonly Pen w6SixLWZxTP;

	private static readonly Pen kgeixCo1Hx2;

	private static readonly Pen GHbixiMZ0Eh;

	private static readonly Pen wbHixemVVhn;

	private static readonly Pen MOvixl1jT0P;

	private static readonly Pen eRkixMbtmpj;

	private static readonly Pen UG1ix9ZBId0;

	private static readonly Pen v9Oixxy3d8D;

	private static readonly Pen DKTixmBhRXk;

	private static readonly Pen VpNixjGYUhY;

	private static readonly Pen FmQixN5mhOd;

	private static readonly Brush QWHixccQu7x;

	private static readonly Pen ir6ixTlJvNs;

	private static readonly Pen JjAix3d0bb3;

	private static readonly Pen PTDixZeiByH;

	private static readonly Pen abGixP76UtP;

	private static readonly Pen U1rixRd24fX;

	private static readonly Pen IfLixJPPqMr;

	private static readonly Pen cBVixD2HaKx;

	private static readonly Pen pW7ixb1rx4x;

	private static readonly Pen oH4ixvwoxix;

	private static readonly Pen jN2ixBLloSi;

	private static readonly Pen TfEixGIrN2g;

	private static readonly Pen vUIixh3FyPs;

	private static readonly Pen nNnixwTIGP7;

	private static readonly Pen G0jixQxIYX9;

	private static readonly Pen xM0ix6CR4Vp;

	private static readonly Pen jndixrMGaFa;

	private static readonly Pen R2LixXRWXYh;

	private static readonly Pen tLeix0JeHwt;

	private static readonly Pen gaHix2BbKj9;

	private static readonly Pen m3gixfvLTtV;

	private static readonly Pen PO6ixIVGYro;

	private static readonly Pen YJvixySqPA4;

	private static readonly Pen bBBixSRnAxs;

	private static readonly Pen RAiixWjm3lA;

	private static readonly Brush d3lix8JQWoA;

	private static readonly Brush pPPix5Y7uRe;

	private static readonly Brush jTNixuIDTJ1;

	private static readonly Brush DOwix1t70ii;

	private static readonly Brush hIAix7IQ6T9;

	private static readonly Brush dt7ixOeWse4;

	private static readonly Brush uHDixq9R9Qq;

	private static readonly Brush UwWixgTvEa6;

	private static readonly Brush K3Aixa9E6BE;

	private static readonly Brush GfVixKcUCaj;

	private static readonly Brush caIixELbwrs;

	private static readonly Brush G98ix4pnev5;

	private static readonly Brush R9eixoGN6wD;

	internal static object dAAcEdwzMbX1GCGfA1lW;

	public bool IsPickStirrupMode
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(OoiiMkNJ6sb);
		}
		set
		{
			((DependencyObject)this).SetValue(OoiiMkNJ6sb, (object)value);
		}
	}

	public bool IsClosedStirrupPickType
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(JNRiMAFbZv2);
		}
		set
		{
			((DependencyObject)this).SetValue(JNRiMAFbZv2, (object)value);
		}
	}

	public bool IsPickTitleBlockRegionMode
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(hWBiMFGkQbk);
		}
		set
		{
			((DependencyObject)this).SetValue(hWBiMFGkQbk, (object)value);
		}
	}

	public event Action<int, double> SectionCutDragged
	{
		[CompilerGenerated]
		add
		{
			Action<int, double> action = tH6iMYj7uj4;
			Action<int, double> action2;
			do
			{
				action2 = action;
				Action<int, double> value2 = (Action<int, double>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref tH6iMYj7uj4, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, double> action = tH6iMYj7uj4;
			Action<int, double> action2;
			do
			{
				action2 = action;
				Action<int, double> value2 = (Action<int, double>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref tH6iMYj7uj4, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, Point> TagOffsetDragged
	{
		[CompilerGenerated]
		add
		{
			Action<int, Point> action = NtdiMdcgvUP;
			Action<int, Point> action2;
			do
			{
				action2 = action;
				Action<int, Point> value2 = (Action<int, Point>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref NtdiMdcgvUP, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, Point> action = NtdiMdcgvUP;
			Action<int, Point> action2;
			do
			{
				action2 = action;
				Action<int, Point> value2 = (Action<int, Point>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref NtdiMdcgvUP, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string, double, double> ViewBlockDragged
	{
		[CompilerGenerated]
		add
		{
			Action<string, double, double> action = gcxiMpAfs1e;
			Action<string, double, double> action2;
			do
			{
				action2 = action;
				Action<string, double, double> value2 = (Action<string, double, double>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref gcxiMpAfs1e, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, double, double> action = gcxiMpAfs1e;
			Action<string, double, double> action2;
			do
			{
				action2 = action;
				Action<string, double, double> value2 = (Action<string, double, double>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref gcxiMpAfs1e, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> StirrupPairPicked
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = vxSiMtVrLt8;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref vxSiMtVrLt8, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = vxSiMtVrLt8;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref vxSiMtVrLt8, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Point, Point> TitleBlockRegionPicked
	{
		[CompilerGenerated]
		add
		{
			Action<Point, Point> action = W4yiMzeOv4X;
			Action<Point, Point> action2;
			do
			{
				action2 = action;
				Action<Point, Point> value2 = (Action<Point, Point>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref W4yiMzeOv4X, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Point, Point> action = W4yiMzeOv4X;
			Action<Point, Point> action2;
			do
			{
				action2 = action;
				Action<Point, Point> value2 = (Action<Point, Point>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref W4yiMzeOv4X, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action PickTitleBlockRegionCancelled
	{
		[CompilerGenerated]
		add
		{
			Action action = KFki9VPYNgq;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref KFki9VPYNgq, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = KFki9VPYNgq;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref KFki9VPYNgq, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private static Pen Cl3iMHsU7yr(Color color_0, double double_10, double[] double_11 = null)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		Pen pen = new Pen(solidColorBrush, double_10)
		{
			StartLineCap = PenLineCap.Round,
			EndLineCap = PenLineCap.Round,
			LineJoin = PenLineJoin.Round
		};
		if (double_11 != null)
		{
			pen.DashStyle = new DashStyle(double_11, 0.0);
		}
		((Freezable)pen).Freeze();
		return pen;
	}

	private static Brush oPUiMUsNPei(Color color_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	private static Brush Op7iMLJD6xo()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		DrawingGroup drawingGroup = new DrawingGroup();
		using (DrawingContext drawingContext = drawingGroup.Open())
		{
			drawingContext.DrawRectangle(uOyi9kXFB2e, null, new Rect(0.0, 0.0, 28.0, 28.0));
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(new Point(5.0, 7.0), isFilled: false, isClosed: true);
				streamGeometryContext.LineTo(new Point(9.0, 5.0), isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(new Point(8.0, 10.0), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext.DrawGeometry(null, FmQixN5mhOd, streamGeometry);
			StreamGeometry streamGeometry2 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				streamGeometryContext2.BeginFigure(new Point(18.0, 18.0), isFilled: false, isClosed: true);
				streamGeometryContext2.LineTo(new Point(23.0, 16.0), isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(new Point(21.0, 22.0), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry2).Freeze();
			drawingContext.DrawGeometry(null, FmQixN5mhOd, streamGeometry2);
			drawingContext.DrawLine(FmQixN5mhOd, new Point(13.0, 6.0), new Point(15.0, 7.0));
			drawingContext.DrawLine(FmQixN5mhOd, new Point(4.0, 20.0), new Point(6.0, 19.0));
			drawingContext.DrawLine(FmQixN5mhOd, new Point(13.0, 15.0), new Point(14.0, 17.0));
			drawingContext.DrawLine(FmQixN5mhOd, new Point(23.0, 8.0), new Point(25.0, 9.0));
		}
		((Freezable)drawingGroup).Freeze();
		DrawingBrush drawingBrush = new DrawingBrush(drawingGroup)
		{
			TileMode = TileMode.Tile,
			Viewport = new Rect(0.0, 0.0, 28.0, 28.0),
			ViewportUnits = BrushMappingMode.Absolute,
			Stretch = Stretch.None
		};
		((Freezable)drawingBrush).Freeze();
		return drawingBrush;
	}

	public MongBangDetailCanvas()
	{
		ClipToBounds = true;
		Focusable = true;
		FocusVisualStyle = null;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			try
			{
				knIi9OE5P2M = VisualTreeHelper.GetDpi(this).PixelsPerDip;
			}
			catch
			{
				knIi9OE5P2M = 1.0;
			}
			if (oSHi9LKmM8A && Jwai9nH0hgn != null && !(ActualWidth < 20.0) && ActualHeight >= 20.0)
			{
				oSHi9LKmM8A = false;
				Ql7iMxKP1Aa();
			}
		};
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			if (Jwai9nH0hgn != null)
			{
				if (!oSHi9LKmM8A)
				{
					Size previousSize = e.PreviousSize;
					if (previousSize.Width >= 10.0)
					{
						previousSize = e.PreviousSize;
						if (previousSize.Height >= 10.0)
						{
							goto IL_0051;
						}
					}
				}
				oSHi9LKmM8A = false;
				Ql7iMxKP1Aa();
			}
			goto IL_0051;
			IL_0051:
			InvalidateVisual();
		};
	}

	private static void F54iMC55Upw(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is MongBangDetailCanvas mongBangDetailCanvas)
		{
			mongBangDetailCanvas.lAai9Jc7s48 = null;
			mongBangDetailCanvas.i6Ii9buqURK = false;
			mongBangDetailCanvas.sLai9vWeFeE = string.Empty;
			mongBangDetailCanvas.vNxi9RwyWMM = null;
			mongBangDetailCanvas.btBi9roEMAh = null;
			if (mongBangDetailCanvas.IsPickTitleBlockRegionMode)
			{
				mongBangDetailCanvas.pyiiMiIPjo6();
				mongBangDetailCanvas.Cursor = Cursors.Cross;
				mongBangDetailCanvas.Focus();
			}
			else
			{
				mongBangDetailCanvas.Cursor = Cursors.Arrow;
			}
			mongBangDetailCanvas.InvalidateVisual();
		}
	}

	private void pyiiMiIPjo6()
	{
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		E1Ci9B9Plf4.Clear();
		Sd1i9GyBa0H.Clear();
		if (Jwai9nH0hgn == null)
		{
			return;
		}
		double num = Math.Max(1.0, Jwai9nH0hgn.FrameScale);
		double BmWRDN0gTq4 = ((Jwai9nH0hgn.OuterWidthMm <= 10.0) ? 420.0 : Jwai9nH0hgn.OuterWidthMm) * num + 20.0;
		double J6XRDcZhHoD = ((Jwai9nH0hgn.OuterHeightMm <= 10.0) ? 297.0 : Jwai9nH0hgn.OuterHeightMm) * num + 20.0;
		if (Jwai9nH0hgn.TitleBlockPreviewLinesScene != null)
		{
			foreach (Tuple<double, double, double, double> item in Jwai9nH0hgn.TitleBlockPreviewLinesScene)
			{
				if (item != null && !(item.Item1 > BmWRDN0gTq4) && !(item.Item3 > BmWRDN0gTq4))
				{
					Point val = new Point(item.Item1, item.Item2);
					Point val2 = new Point(item.Item3, item.Item4);
					Vector val3 = val2 - val;
					if (!(val3.Length < 1.0))
					{
						Sd1i9GyBa0H.Add(Tuple.Create<Point, Point>(val, val2));
						M5SiMoqHlOQ(val);
						M5SiMoqHlOQ(val2);
					}
				}
			}
		}
		double num2 = ((Jwai9nH0hgn.OuterWidthMm <= 10.0) ? 420.0 : Jwai9nH0hgn.OuterWidthMm) * num;
		double num3 = ((Jwai9nH0hgn.OuterHeightMm <= 10.0) ? 297.0 : Jwai9nH0hgn.OuterHeightMm) * num;
		M5SiMoqHlOQ(new Point(0.0, 0.0));
		M5SiMoqHlOQ(new Point(num2, 0.0));
		M5SiMoqHlOQ(new Point(num2, num3));
		M5SiMoqHlOQ(new Point(0.0, num3));
		Rect innerRegionRectScene = Jwai9nH0hgn.InnerRegionRectScene;
		if (!innerRegionRectScene.IsEmpty)
		{
			Rect innerRegionRectScene2 = Jwai9nH0hgn.InnerRegionRectScene;
			M5SiMoqHlOQ(new Point(innerRegionRectScene2.Left, innerRegionRectScene2.Top));
			M5SiMoqHlOQ(new Point(innerRegionRectScene2.Right, innerRegionRectScene2.Top));
			M5SiMoqHlOQ(new Point(innerRegionRectScene2.Right, innerRegionRectScene2.Bottom));
			M5SiMoqHlOQ(new Point(innerRegionRectScene2.Left, innerRegionRectScene2.Bottom));
		}
		void M5SiMoqHlOQ(Point point_5)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			if (point_5.X >= -20.0 && !(point_5.X > BmWRDN0gTq4) && !(point_5.Y < -20.0) && !(point_5.Y > J6XRDcZhHoD))
			{
				int num4 = 0;
				while (true)
				{
					if (num4 >= E1Ci9B9Plf4.Count)
					{
						E1Ci9B9Plf4.Add(point_5);
						break;
					}
					Vector val4 = E1Ci9B9Plf4[num4] - point_5;
					if (!(val4.Length >= 2.0))
					{
						break;
					}
					num4++;
				}
			}
		}
	}

	private Point SQQiMe8m58w(Point point_5, Point point_6, out bool bool_8, out string string_4)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		bool_8 = false;
		string_4 = string.Empty;
		if (Jwai9nH0hgn == null)
		{
			return point_6;
		}
		if (E1Ci9B9Plf4.Count == 0 && Sd1i9GyBa0H.Count == 0)
		{
			pyiiMiIPjo6();
		}
		double num = 12.0;
		Point result = point_6;
		Vector val2;
		for (int i = 0; i < E1Ci9B9Plf4.Count; i++)
		{
			Point val = E1Ci9B9Plf4[i];
			val2 = S(val.X, val.Y) - point_5;
			double length = val2.Length;
			if (!(length >= num))
			{
				num = length;
				result = val;
				bool_8 = true;
				string_4 = "Góc khung";
			}
		}
		if (!bool_8)
		{
			double num2 = 8.0;
			Point result2 = point_6;
			for (int j = 0; j < Sd1i9GyBa0H.Count; j++)
			{
				Tuple<Point, Point> tuple = Sd1i9GyBa0H[j];
				Point val3 = tuple.Item1;
				double x = val3.X;
				val3 = tuple.Item1;
				Point val4 = S(x, val3.Y);
				val3 = tuple.Item2;
				double x2 = val3.X;
				val3 = tuple.Item2;
				Vector val5 = S(x2, val3.Y) - val4;
				double num3 = val5.X * val5.X + val5.Y * val5.Y;
				if (num3 >= 0.0001)
				{
					double val6 = ((point_5.X - val4.X) * val5.X + (point_5.Y - val4.Y) * val5.Y) / num3;
					val6 = Math.Max(0.0, Math.Min(1.0, val6));
					val2 = new Point(val4.X + val6 * val5.X, val4.Y + val6 * val5.Y) - point_5;
					double length2 = val2.Length;
					if (length2 < num2)
					{
						num2 = length2;
						val3 = tuple.Item1;
						double x3 = val3.X;
						double num4 = val6;
						val3 = tuple.Item2;
						double x4 = val3.X;
						val3 = tuple.Item1;
						double num5 = x3 + num4 * (x4 - val3.X);
						val3 = tuple.Item1;
						double y = val3.Y;
						double num6 = val6;
						val3 = tuple.Item2;
						double y2 = val3.Y;
						val3 = tuple.Item1;
						result2 = new Point(num5, y + num6 * (y2 - val3.Y));
						bool_8 = true;
						string_4 = "Cạnh khung";
					}
				}
			}
			if (!bool_8)
			{
				return point_6;
			}
			return result2;
		}
		return result;
	}

	private static void VG7iMlfcUOx(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is MongBangDetailCanvas mongBangDetailCanvas)
		{
			mongBangDetailCanvas.utYi9ZHL827 = -1;
			mongBangDetailCanvas.P8hi9PTAcWS = null;
			mongBangDetailCanvas.vNxi9RwyWMM = null;
			mongBangDetailCanvas.Ixfi9hjAFpl = -1;
			mongBangDetailCanvas.va8i9QQ0KEL = -1;
			mongBangDetailCanvas.btBi9roEMAh = null;
			mongBangDetailCanvas.Cursor = Cursors.Arrow;
			mongBangDetailCanvas.InvalidateVisual();
		}
	}

	protected override void OnDpiChanged(DpiScale oldDpi, DpiScale newDpi)
	{
		base.OnDpiChanged(oldDpi, newDpi);
		knIi9OE5P2M = newDpi.PixelsPerDip;
		Wr4i9yRGcaL = null;
		InvalidateVisual();
	}

	public void ptXiMM1LUc2(MongBangDetailSheet mongBangDetailSheet_2, bool bool_8)
	{
		bool flag = Jwai9nH0hgn == null;
		bool flag2 = Jwai9nH0hgn == null || mongBangDetailSheet_2 == null || Jwai9nH0hgn.SourceModel != mongBangDetailSheet_2.SourceModel;
		bool flag3 = mongBangDetailSheet_2 != null && mongBangDetailSheet_2.SourceModel != null && mongBangDetailSheet_2.SourceModel.ShowTitleBlock;
		bool flag4 = mongBangDetailSheet_2 != null && mongBangDetailSheet_2.SourceModel != null && mongBangDetailSheet_2.SourceModel.ShowSchedule;
		bool flag5 = mongBangDetailSheet_2 != null && mongBangDetailSheet_2.SourceModel != null && mongBangDetailSheet_2.SourceModel.ShowExplodedBars;
		bool flag6 = !flag2 && (Sgui9umEfTT != flag3 || htCi91qOHoK != flag4 || hLFi976apph != flag5);
		Jwai9nH0hgn = mongBangDetailSheet_2;
		Wr4i9yRGcaL = null;
		lsDi9WQbswT = null;
		P8hi9PTAcWS = null;
		Sgui9umEfTT = flag3;
		htCi91qOHoK = flag4;
		hLFi976apph = flag5;
		if (IsPickTitleBlockRegionMode)
		{
			pyiiMiIPjo6();
		}
		if (flag2)
		{
			vtQi9wTVoWD = -1;
			naui96ueu5m = -1;
			Ixfi9hjAFpl = -1;
			va8i9QQ0KEL = -1;
			btBi9roEMAh = null;
			TMHi92YeF0l = null;
			u5si9f6l9h1 = string.Empty;
			edxi9I5mGEa = -1;
			utYi9ZHL827 = -1;
		}
		else if (naui96ueu5m >= 0 && (Jwai9nH0hgn?.SpanBoxes == null || !UiNiM9pX7j3(Jwai9nH0hgn.SpanBoxes, naui96ueu5m)))
		{
			naui96ueu5m = -1;
		}
		if (Txsi9CcuXpf == CanvasDragMode.None)
		{
			vNxi9RwyWMM = null;
		}
		if (bool_8 | flag | flag2 | flag6)
		{
			if (ActualWidth < 20.0 || !(ActualHeight >= 20.0))
			{
				oSHi9LKmM8A = true;
			}
			else
			{
				oSHi9LKmM8A = false;
				Ql7iMxKP1Aa();
			}
		}
		InvalidateVisual();
	}

	private static bool UiNiM9pX7j3(IList<SpanLabelHitTarget> ilist_0, int int_8)
	{
		if (ilist_0 != null)
		{
			for (int i = 0; i < ilist_0.Count; i++)
			{
				if (ilist_0[i] != null && ilist_0[i].SpanIndex == int_8)
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	public void Ql7iMxKP1Aa()
	{
		if (Jwai9nH0hgn == null)
		{
			return;
		}
		if (!(ActualWidth >= 20.0) || ActualHeight < 20.0)
		{
			oSHi9LKmM8A = true;
			return;
		}
		double num = Math.Max(1.0, Jwai9nH0hgn.FrameScale);
		double num2 = Jwai9nH0hgn.OuterWidthMm * num;
		double num3 = Jwai9nH0hgn.OuterHeightMm * num;
		double double_ = 0.0;
		double double_2 = 0.0;
		double num4;
		if (Jwai9nH0hgn.SourceModel == null || !Jwai9nH0hgn.SourceModel.ShowTitleBlock || !(num2 > 1.0) || !(num3 > 1.0))
		{
			if (!axfiMNNdwDa(out double_, out double_2, out var double_3, out var double_4))
			{
				return;
			}
			num2 = Math.Max(100.0, double_3 - double_);
			num3 = Math.Max(100.0, double_4 - double_2);
			num4 = 32.0;
		}
		else
		{
			num4 = 18.0;
		}
		double num5 = Math.Max(40.0, ActualWidth - 2.0 * num4);
		double num6 = Math.Min(val2: Math.Max(40.0, ActualHeight - 2.0 * num4) / num3, val1: num5 / num2);
		if (!(num6 > 1E-06) || double.IsNaN(num6) || double.IsInfinity(num6))
		{
			num6 = 0.05;
		}
		UGqi9sLYrHC = Math.Max(0.002, Math.Min(20.0, num6));
		xSGi9HPulmV = 0.5 * (ActualWidth - num2 * UGqi9sLYrHC) - double_ * UGqi9sLYrHC;
		JcHi9UOjbtr = 0.5 * (ActualHeight + num3 * UGqi9sLYrHC) + double_2 * UGqi9sLYrHC;
		oSHi9LKmM8A = false;
		InvalidateVisual();
	}

	public void AG2iMm6KCNi(double double_10)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (Jwai9nH0hgn != null && !(double_10 <= 0.0) && !double.IsNaN(double_10) && !double.IsInfinity(double_10))
		{
			Point screen = new Point(0.5 * ActualWidth, 0.5 * ActualHeight);
			Point val = W(screen);
			UGqi9sLYrHC = Math.Max(0.002, Math.Min(20.0, UGqi9sLYrHC * double_10));
			xSGi9HPulmV = screen.X - val.X * UGqi9sLYrHC;
			JcHi9UOjbtr = screen.Y + val.Y * UGqi9sLYrHC;
			InvalidateVisual();
		}
	}

	public void maQiMj7yoM0()
	{
		Ql7iMxKP1Aa();
	}

	private bool axfiMNNdwDa(out double double_10, out double double_11, out double double_12, out double double_13)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		double_10 = double.MaxValue;
		double_11 = double.MaxValue;
		double_12 = double.MinValue;
		double_13 = double.MinValue;
		DrawingScene drawingScene = ((Jwai9nH0hgn != null) ? Jwai9nH0hgn.Scene : null);
		if (drawingScene != null)
		{
			double num = Math.Max(1.0, Jwai9nH0hgn.FrameScale);
			if (drawingScene.Lines != null)
			{
				foreach (SceneLine line in drawingScene.Lines)
				{
					if (line != null)
					{
						c3TiMctn5cJ(line.X1, line.Y1, ref double_10, ref double_11, ref double_12, ref double_13);
						c3TiMctn5cJ(line.X2, line.Y2, ref double_10, ref double_11, ref double_12, ref double_13);
					}
				}
			}
			if (drawingScene.Polys != null)
			{
				foreach (ScenePolyline poly in drawingScene.Polys)
				{
					if (poly == null || poly.gl8sm2foyLO == null)
					{
						continue;
					}
					foreach (Point item in poly.gl8sm2foyLO)
					{
						Point current3 = item;
						c3TiMctn5cJ(current3.X, current3.Y, ref double_10, ref double_11, ref double_12, ref double_13);
					}
				}
			}
			if (drawingScene.Circles != null)
			{
				foreach (SceneCircle circle in drawingScene.Circles)
				{
					if (circle != null)
					{
						double num2 = Math.Max(0.0, circle.R);
						c3TiMctn5cJ(circle.CX - num2, circle.CY - num2, ref double_10, ref double_11, ref double_12, ref double_13);
						c3TiMctn5cJ(circle.CX + num2, circle.CY + num2, ref double_10, ref double_11, ref double_12, ref double_13);
					}
				}
			}
			if (drawingScene.Leaders != null)
			{
				foreach (SceneLeader leader in drawingScene.Leaders)
				{
					if (leader == null || leader.gY6smd5Z7uL == null)
					{
						continue;
					}
					foreach (Point item2 in leader.gY6smd5Z7uL)
					{
						Point current6 = item2;
						c3TiMctn5cJ(current6.X, current6.Y, ref double_10, ref double_11, ref double_12, ref double_13);
					}
				}
			}
			if (drawingScene.Dims != null)
			{
				foreach (SceneDimension dim in drawingScene.Dims)
				{
					if (dim == null)
					{
						continue;
					}
					if (string.Equals(dim.Orientation, "A", StringComparison.OrdinalIgnoreCase))
					{
						double num3 = dim.X2 - dim.X1;
						double num4 = dim.Y2 - dim.Y1;
						double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
						if (num5 > 0.001)
						{
							double num6 = (0.0 - num4) / num5;
							double num7 = num3 / num5;
							double num8 = dim.X1 + num6 * dim.N0AsmoeEyRh;
							double num9 = dim.Y1 + num7 * dim.N0AsmoeEyRh;
							double num10 = dim.X2 + num6 * dim.N0AsmoeEyRh;
							double num11 = dim.Y2 + num7 * dim.N0AsmoeEyRh;
							c3TiMctn5cJ(num8, num9, ref double_10, ref double_11, ref double_12, ref double_13);
							c3TiMctn5cJ(num10, num11, ref double_10, ref double_11, ref double_12, ref double_13);
							c3TiMctn5cJ(0.5 * (num8 + num10) + num6 * 2.6 * num, 0.5 * (num9 + num11) + num7 * 2.6 * num, ref double_10, ref double_11, ref double_12, ref double_13);
						}
					}
					else if (string.Equals(dim.Orientation, "V", StringComparison.OrdinalIgnoreCase))
					{
						c3TiMctn5cJ(dim.N0AsmoeEyRh - 3.2 * num, Math.Min(dim.Y1, dim.Y2), ref double_10, ref double_11, ref double_12, ref double_13);
						c3TiMctn5cJ(dim.N0AsmoeEyRh + 2.6 * num, Math.Max(dim.Y1, dim.Y2), ref double_10, ref double_11, ref double_12, ref double_13);
					}
					else
					{
						c3TiMctn5cJ(Math.Min(dim.X1, dim.X2), dim.N0AsmoeEyRh - 2.6 * num, ref double_10, ref double_11, ref double_12, ref double_13);
						c3TiMctn5cJ(Math.Max(dim.X1, dim.X2), dim.N0AsmoeEyRh + 3.2 * num, ref double_10, ref double_11, ref double_12, ref double_13);
					}
				}
			}
			if (drawingScene.Texts != null)
			{
				foreach (SceneText text in drawingScene.Texts)
				{
					if (text != null && !string.IsNullOrEmpty(text.Text))
					{
						double num12 = ((text.Height <= 0.001) ? (2.0 * num) : text.Height);
						int length = text.Text.Length;
						double num13 = Math.Max(num12, (double)length * num12 * 0.58);
						double num14 = num12 * 1.25;
						double num15;
						if (string.Equals(text.Align, "LEFT", StringComparison.OrdinalIgnoreCase))
						{
							num15 = 0.0;
						}
						else
						{
							num15 = ((!string.Equals(text.Align, "RIGHT", StringComparison.OrdinalIgnoreCase)) ? (-0.5 * num13) : (0.0 - num13));
						}
						double num16 = num15 + num13;
						double num17 = -0.6 * num14;
						double num18 = 0.6 * num14;
						if (Math.Abs(text.omusmaMeFcL) <= 0.5)
						{
							c3TiMctn5cJ(text.X + num15, text.Y + num17, ref double_10, ref double_11, ref double_12, ref double_13);
							c3TiMctn5cJ(text.X + num16, text.Y + num18, ref double_10, ref double_11, ref double_12, ref double_13);
							continue;
						}
						double num19 = text.omusmaMeFcL * Math.PI / 180.0;
						double num20 = Math.Cos(num19);
						double num21 = Math.Sin(num19);
						c3TiMctn5cJ(text.X + num15 * num20 - num17 * num21, text.Y + num15 * num21 + num17 * num20, ref double_10, ref double_11, ref double_12, ref double_13);
						c3TiMctn5cJ(text.X + num16 * num20 - num17 * num21, text.Y + num16 * num21 + num17 * num20, ref double_10, ref double_11, ref double_12, ref double_13);
						c3TiMctn5cJ(text.X + num16 * num20 - num18 * num21, text.Y + num16 * num21 + num18 * num20, ref double_10, ref double_11, ref double_12, ref double_13);
						c3TiMctn5cJ(text.X + num15 * num20 - num18 * num21, text.Y + num15 * num21 + num18 * num20, ref double_10, ref double_11, ref double_12, ref double_13);
					}
				}
			}
			if (double_10 >= double_12)
			{
				return false;
			}
			return double_11 < double_13;
		}
		return false;
	}

	private static void c3TiMctn5cJ(double double_10, double double_11, ref double double_12, ref double double_13, ref double double_14, ref double double_15)
	{
		if (!double.IsNaN(double_10) && !double.IsNaN(double_11) && !double.IsInfinity(double_10) && !double.IsInfinity(double_11))
		{
			if (!(double_10 >= double_12))
			{
				double_12 = double_10;
			}
			if (double_10 > double_14)
			{
				double_14 = double_10;
			}
			if (!(double_11 >= double_13))
			{
				double_13 = double_11;
			}
			if (double_11 > double_15)
			{
				double_15 = double_11;
			}
		}
	}

	private Point ICCiMT4n7tQ(double double_10, double double_11)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return new Point(double_10 * UGqi9sLYrHC, (0.0 - double_11) * UGqi9sLYrHC);
	}

	private Point S(double x, double y)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		return new Point(x * UGqi9sLYrHC + xSGi9HPulmV, (0.0 - y) * UGqi9sLYrHC + JcHi9UOjbtr);
	}

	private Point W(Point screen)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		return new Point((screen.X - xSGi9HPulmV) / UGqi9sLYrHC, (0.0 - (screen.Y - JcHi9UOjbtr)) / UGqi9sLYrHC);
	}

	private Rect TtMiM3CCX8w(Rect rect_0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Point val = S(rect_0.Left, rect_0.Top);
		Point val2 = S(rect_0.Right, rect_0.Bottom);
		return new Rect(Math.Min(val.X, val2.X), Math.Min(val.Y, val2.Y), Math.Abs(val2.X - val.X), Math.Abs(val2.Y - val.Y));
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if ((int)e.Key != 13)
		{
			return;
		}
		if (IsPickTitleBlockRegionMode)
		{
			lAai9Jc7s48 = null;
			i6Ii9buqURK = false;
			KFki9VPYNgq?.Invoke();
			InvalidateVisual();
			e.Handled = true;
			return;
		}
		bool flag = false;
		if (vtQi9wTVoWD > 0 || naui96ueu5m >= 0 || TMHi92YeF0l.HasValue)
		{
			vtQi9wTVoWD = -1;
			naui96ueu5m = -1;
			TMHi92YeF0l = null;
			u5si9f6l9h1 = string.Empty;
			edxi9I5mGEa = -1;
			flag = true;
		}
		if (IsPickStirrupMode && utYi9ZHL827 >= 0)
		{
			utYi9ZHL827 = -1;
			flag = true;
		}
		if (flag)
		{
			InvalidateVisual();
			e.Handled = true;
		}
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseWheel(e);
		if (Jwai9nH0hgn != null)
		{
			Point position = e.GetPosition(this);
			Point val = W(position);
			double num = ((e.Delta > 0) ? 1.18 : 0.8474576271186441);
			UGqi9sLYrHC = Math.Max(0.002, Math.Min(20.0, UGqi9sLYrHC * num));
			xSGi9HPulmV = position.X - val.X * UGqi9sLYrHC;
			JcHi9UOjbtr = position.Y + val.Y * UGqi9sLYrHC;
			InvalidateVisual();
			e.Handled = true;
		}
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		Focus();
		if (Jwai9nH0hgn == null)
		{
			return;
		}
		Point position = e.GetPosition(this);
		Point val = W(position);
		if (e.ChangedButton == MouseButton.Left && e.ClickCount == 2)
		{
			elJi9ikVNf1 = CanvasDragMode.None;
			Txsi9CcuXpf = CanvasDragMode.None;
			if (IsMouseCaptured)
			{
				ReleaseMouseCapture();
			}
			Ql7iMxKP1Aa();
			e.Handled = true;
		}
		else if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right)
		{
			elJi9ikVNf1 = CanvasDragMode.None;
			soqiMZY40Wy(position);
			e.Handled = true;
		}
		else
		{
			if (e.ChangedButton != MouseButton.Left)
			{
				return;
			}
			if (IsPickTitleBlockRegionMode)
			{
				Point val2 = (swXi9DTqOQi = SQQiMe8m58w(position, val, out var bool_, out var string_));
				i6Ii9buqURK = bool_;
				sLai9vWeFeE = string_;
				if (lAai9Jc7s48.HasValue)
				{
					Point value = lAai9Jc7s48.Value;
					double num = Math.Max(1.0, Jwai9nH0hgn.FrameScale);
					double num2 = Math.Abs(val2.X - value.X) / num;
					double num3 = Math.Abs(val2.Y - value.Y) / num;
					if (!(num2 >= 30.0) || num3 < 30.0)
					{
						lAai9Jc7s48 = val2;
					}
					else
					{
						lAai9Jc7s48 = null;
						i6Ii9buqURK = false;
						W4yiMzeOv4X?.Invoke(value, val2);
					}
					InvalidateVisual();
				}
				else
				{
					lAai9Jc7s48 = val2;
					InvalidateVisual();
				}
				e.Handled = true;
				return;
			}
			if (!IsPickStirrupMode)
			{
				fcYi9eJom5I = position;
				o3Xi9lEIr6D = position;
				b0ti9McHTLy = xSGi9HPulmV;
				dCui99XK0g3 = JcHi9UOjbtr;
				EXFi9xRPBY6 = val;
				ufDi9c4TflH = false;
				SectionCutHitTarget n6vL8viUBGwceSiZN1O4 = EpfiMBRJYIV(val);
				if (n6vL8viUBGwceSiZN1O4 != null)
				{
					elJi9ikVNf1 = CanvasDragMode.DragSectionCut;
					uDPi9mxJEdb = n6vL8viUBGwceSiZN1O4.CutIndex;
					b8Oi9jhWkwk = n6vL8viUBGwceSiZN1O4.StationMm;
					w9ei9N5iY6B = n6vL8viUBGwceSiZN1O4.StationMm;
					CaptureMouse();
					e.Handled = true;
					return;
				}
				RebarMarkHitTarget rebarMarkHitTarget = pyGiMGZ1mSK(val);
				if (rebarMarkHitTarget == null)
				{
					ViewBlockHitTarget viewBlockHitTarget2 = x1fiMhc18n9(val);
					if (viewBlockHitTarget2 != null)
					{
						elJi9ikVNf1 = CanvasDragMode.DragViewBlock;
						alZi93h84aO = viewBlockHitTarget2.Kind ?? string.Empty;
						CaptureMouse();
						e.Handled = true;
					}
					else
					{
						elJi9ikVNf1 = CanvasDragMode.PanSheet;
						CaptureMouse();
						e.Handled = true;
					}
				}
				else
				{
					elJi9ikVNf1 = CanvasDragMode.DragTag;
					NEui9TiRZxb = rebarMarkHitTarget.BarMark;
					CaptureMouse();
					e.Handled = true;
				}
				return;
			}
			SectionBarDotHitTarget sectionBarDotHitTarget = dx7iMvVXk3S(val);
			if (sectionBarDotHitTarget != null)
			{
				int num4 = SNHiMwUAN3n(sectionBarDotHitTarget.ColumnIndex);
				if (IsClosedStirrupPickType)
				{
					if (utYi9ZHL827 >= 0)
					{
						if (num4 != utYi9ZHL827)
						{
							int arg = Math.Min(utYi9ZHL827, num4);
							int arg2 = Math.Max(utYi9ZHL827, num4);
							utYi9ZHL827 = -1;
							vxSiMtVrLt8?.Invoke(arg, arg2);
							InvalidateVisual();
						}
						else
						{
							utYi9ZHL827 = -1;
							InvalidateVisual();
						}
					}
					else
					{
						utYi9ZHL827 = num4;
						InvalidateVisual();
					}
				}
				else
				{
					utYi9ZHL827 = -1;
					vxSiMtVrLt8?.Invoke(num4, num4);
					InvalidateVisual();
				}
				e.Handled = true;
			}
			else
			{
				if (utYi9ZHL827 != -1)
				{
					utYi9ZHL827 = -1;
					InvalidateVisual();
				}
				soqiMZY40Wy(position);
				e.Handled = true;
			}
		}
	}

	private void soqiMZY40Wy(Point point_5)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Txsi9CcuXpf = CanvasDragMode.PanSheet;
		o3Xi9lEIr6D = point_5;
		b0ti9McHTLy = xSGi9HPulmV;
		dCui99XK0g3 = JcHi9UOjbtr;
		CaptureMouse();
		Cursor = Cursors.ScrollAll;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		NIJi907GJKw = true;
		if (Jwai9nH0hgn == null)
		{
			return;
		}
		Point position = e.GetPosition(this);
		Point val = W(position);
		NN2i9XDK4ve = position;
		if (Txsi9CcuXpf == CanvasDragMode.None && elJi9ikVNf1 != CanvasDragMode.None)
		{
			Vector val2 = position - fcYi9eJom5I;
			if (val2.Length >= 4.0)
			{
				Txsi9CcuXpf = elJi9ikVNf1;
				elJi9ikVNf1 = CanvasDragMode.None;
				if (Txsi9CcuXpf != CanvasDragMode.DragSectionCut)
				{
					if (Txsi9CcuXpf != CanvasDragMode.DragTag)
					{
						if (Txsi9CcuXpf != CanvasDragMode.DragViewBlock)
						{
							if (Txsi9CcuXpf == CanvasDragMode.PanSheet)
							{
								Cursor = Cursors.ScrollAll;
							}
						}
						else
						{
							Cursor = Cursors.SizeAll;
						}
					}
					else
					{
						Cursor = Cursors.Hand;
					}
				}
				else
				{
					Cursor = Cursors.SizeWE;
				}
			}
		}
		if (Txsi9CcuXpf != CanvasDragMode.PanSheet)
		{
			if (!IsPickTitleBlockRegionMode || Txsi9CcuXpf != CanvasDragMode.None)
			{
				if (Txsi9CcuXpf != CanvasDragMode.DragSectionCut)
				{
					if (Txsi9CcuXpf != CanvasDragMode.DragTag)
					{
						if (Txsi9CcuXpf != CanvasDragMode.DragViewBlock)
						{
							if (elJi9ikVNf1 == CanvasDragMode.None)
							{
								A7viMPRThIM(position, val);
							}
							return;
						}
						double num = val.X - EXFi9xRPBY6.X;
						double num2 = val.Y - EXFi9xRPBY6.Y;
						if (Math.Abs(num) > 0.001 || Math.Abs(num2) > 0.001)
						{
							EXFi9xRPBY6 = val;
							TMHi92YeF0l = null;
							u5si9f6l9h1 = string.Empty;
							edxi9I5mGEa = -1;
							gcxiMpAfs1e?.Invoke(alZi93h84aO, num, num2);
						}
					}
					else
					{
						double num3 = val.X - EXFi9xRPBY6.X;
						double num4 = val.Y - EXFi9xRPBY6.Y;
						if (Math.Abs(num3) > 0.001 || Math.Abs(num4) > 0.001)
						{
							EXFi9xRPBY6 = val;
							NtdiMdcgvUP?.Invoke(NEui9TiRZxb, new Point(num3, num4));
						}
					}
				}
				else if (Jwai9nH0hgn.McdLengthScale > 1E-06)
				{
					double val3 = (val.X - Jwai9nH0hgn.McdOriginXScene) / Jwai9nH0hgn.McdLengthScale;
					double num5 = ((Jwai9nH0hgn.SourceModel != null && !(Jwai9nH0hgn.SourceModel.Length <= 0.0)) ? Jwai9nH0hgn.SourceModel.Length : double.MaxValue);
					double num6 = ((!(num5 <= 0.0) && !(num5 >= 500.0)) ? 25.0 : 50.0);
					double val4 = Math.Round(Math.Max(0.0, Math.Min(num5, val3)) / num6) * num6;
					val4 = (w9ei9N5iY6B = Math.Max(0.0, Math.Min(num5, val4)));
					ufDi9c4TflH = true;
					if (Math.Abs(val4 - b8Oi9jhWkwk) >= 1.0)
					{
						b8Oi9jhWkwk = val4;
						tH6iMYj7uj4?.Invoke(uDPi9mxJEdb, val4);
					}
					InvalidateVisual();
				}
			}
			else
			{
				swXi9DTqOQi = SQQiMe8m58w(position, val, out i6Ii9buqURK, out sLai9vWeFeE);
				Cursor = Cursors.Cross;
				InvalidateVisual();
			}
		}
		else
		{
			xSGi9HPulmV = b0ti9McHTLy + (position.X - o3Xi9lEIr6D.X);
			JcHi9UOjbtr = dCui99XK0g3 + (position.Y - o3Xi9lEIr6D.Y);
			InvalidateVisual();
		}
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseUp(e);
		Point position = e.GetPosition(this);
		Point val = W(position);
		if (e.ChangedButton != MouseButton.Left || Txsi9CcuXpf != CanvasDragMode.None || elJi9ikVNf1 == CanvasDragMode.None)
		{
			elJi9ikVNf1 = CanvasDragMode.None;
			if (Txsi9CcuXpf == CanvasDragMode.None)
			{
				return;
			}
			if (Txsi9CcuXpf != CanvasDragMode.DragSectionCut || !ufDi9c4TflH)
			{
				if (Txsi9CcuXpf != CanvasDragMode.DragTag)
				{
					if (Txsi9CcuXpf == CanvasDragMode.DragViewBlock)
					{
						double num = val.X - EXFi9xRPBY6.X;
						double num2 = val.Y - EXFi9xRPBY6.Y;
						if (Math.Abs(num) > 0.001 || Math.Abs(num2) > 0.001)
						{
							TMHi92YeF0l = null;
							u5si9f6l9h1 = string.Empty;
							edxi9I5mGEa = -1;
							gcxiMpAfs1e?.Invoke(alZi93h84aO, num, num2);
						}
					}
				}
				else
				{
					double num3 = val.X - EXFi9xRPBY6.X;
					double num4 = val.Y - EXFi9xRPBY6.Y;
					if (!(Math.Abs(num3) <= 0.001) || Math.Abs(num4) > 0.001)
					{
						NtdiMdcgvUP?.Invoke(NEui9TiRZxb, new Point(num3, num4));
					}
				}
			}
			else if (Math.Abs(w9ei9N5iY6B - b8Oi9jhWkwk) >= 0.5)
			{
				b8Oi9jhWkwk = w9ei9N5iY6B;
				tH6iMYj7uj4?.Invoke(uDPi9mxJEdb, w9ei9N5iY6B);
			}
			Txsi9CcuXpf = CanvasDragMode.None;
			ufDi9c4TflH = false;
			if (IsMouseCaptured)
			{
				ReleaseMouseCapture();
			}
			if (Jwai9nH0hgn != null)
			{
				A7viMPRThIM(position, val);
			}
			else
			{
				Cursor = Cursors.Arrow;
			}
			InvalidateVisual();
			return;
		}
		elJi9ikVNf1 = CanvasDragMode.None;
		if (IsMouseCaptured)
		{
			ReleaseMouseCapture();
		}
		if (IsPickStirrupMode || Jwai9nH0hgn == null)
		{
			return;
		}
		Vector val2 = position - fcYi9eJom5I;
		if (!(val2.Length < 4.0))
		{
			return;
		}
		DetailRebarHitTarget detailRebarHitTarget = CXPiMJxiQhe(position);
		if (detailRebarHitTarget == null)
		{
			RebarMarkHitTarget rebarMarkHitTarget = pyGiMGZ1mSK(val);
			if (rebarMarkHitTarget != null)
			{
				int num5 = ((rebarMarkHitTarget.BarMark < 1000) ? rebarMarkHitTarget.BarMark : (rebarMarkHitTarget.BarMark % 1000));
				if (num5 <= 0 || vtQi9wTVoWD != num5)
				{
					if (num5 > 0)
					{
						vtQi9wTVoWD = num5;
						naui96ueu5m = -1;
						TMHi92YeF0l = val;
						u5si9f6l9h1 = string.Empty;
						edxi9I5mGEa = -1;
					}
				}
				else
				{
					vtQi9wTVoWD = -1;
					TMHi92YeF0l = null;
					u5si9f6l9h1 = string.Empty;
					edxi9I5mGEa = -1;
				}
			}
			else
			{
				SpanLabelHitTarget spanLabelHitTarget = IskiMDyo6uU(val);
				if (spanLabelHitTarget != null)
				{
					vtQi9wTVoWD = -1;
					TMHi92YeF0l = null;
					u5si9f6l9h1 = string.Empty;
					edxi9I5mGEa = -1;
					naui96ueu5m = spanLabelHitTarget.SpanIndex;
				}
				else
				{
					vtQi9wTVoWD = -1;
					naui96ueu5m = -1;
					TMHi92YeF0l = null;
					u5si9f6l9h1 = string.Empty;
					edxi9I5mGEa = -1;
				}
			}
		}
		else if (vtQi9wTVoWD != detailRebarHitTarget.BarMark)
		{
			vtQi9wTVoWD = detailRebarHitTarget.BarMark;
			naui96ueu5m = -1;
			TMHi92YeF0l = val;
			u5si9f6l9h1 = (detailRebarHitTarget.ViewKind ?? string.Empty).ToUpperInvariant();
			edxi9I5mGEa = detailRebarHitTarget.CutIndex;
		}
		else
		{
			vtQi9wTVoWD = -1;
			TMHi92YeF0l = null;
			u5si9f6l9h1 = string.Empty;
			edxi9I5mGEa = -1;
		}
		A7viMPRThIM(position, val);
		InvalidateVisual();
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		NIJi907GJKw = false;
		if (Txsi9CcuXpf == CanvasDragMode.None && elJi9ikVNf1 == CanvasDragMode.None)
		{
			bool num = vNxi9RwyWMM.HasValue || P8hi9PTAcWS != null || Ixfi9hjAFpl > 0 || va8i9QQ0KEL >= 0 || !string.IsNullOrEmpty(btBi9roEMAh);
			vNxi9RwyWMM = null;
			P8hi9PTAcWS = null;
			Ixfi9hjAFpl = -1;
			va8i9QQ0KEL = -1;
			btBi9roEMAh = null;
			Cursor = Cursors.Arrow;
			if (num)
			{
				InvalidateVisual();
			}
		}
	}

	private void A7viMPRThIM(Point point_5, Point point_6)
	{
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		System.Windows.Rect? val = null;
		SectionBarDotHitTarget sectionBarDotHitTarget = null;
		int num = -1;
		int num2 = -1;
		string text = null;
		if (!IsPickStirrupMode)
		{
			DetailRebarHitTarget detailRebarHitTarget = CXPiMJxiQhe(point_5);
			if (detailRebarHitTarget != null)
			{
				num = detailRebarHitTarget.BarMark;
				text = (string.IsNullOrWhiteSpace(detailRebarHitTarget.TooltipText) ? string.Format(CultureInfo.InvariantCulture, "Thanh thép [SH {0}]", detailRebarHitTarget.BarMark) : detailRebarHitTarget.TooltipText);
				Cursor = Cursors.Hand;
			}
			else
			{
				RebarMarkHitTarget rebarMarkHitTarget = pyGiMGZ1mSK(point_6);
				if (rebarMarkHitTarget != null)
				{
					Cursor = Cursors.Hand;
					val = rebarMarkHitTarget.HitBoundsScene;
					int num3 = ((rebarMarkHitTarget.BarMark < 1000) ? rebarMarkHitTarget.BarMark : (rebarMarkHitTarget.BarMark % 1000));
					num = num3;
					text = uetiMRBMJZj(num3);
				}
				else
				{
					SectionCutHitTarget n6vL8viUBGwceSiZN1O4 = EpfiMBRJYIV(point_6);
					if (n6vL8viUBGwceSiZN1O4 != null)
					{
						Cursor = Cursors.SizeWE;
						val = n6vL8viUBGwceSiZN1O4.HitBoundsScene;
					}
					else
					{
						SpanLabelHitTarget spanLabelHitTarget = IskiMDyo6uU(point_6);
						if (spanLabelHitTarget != null)
						{
							num2 = spanLabelHitTarget.SpanIndex;
							text = ((!string.IsNullOrWhiteSpace(spanLabelHitTarget.Label)) ? spanLabelHitTarget.Label : string.Format(CultureInfo.InvariantCulture, "Nhịp {0}", spanLabelHitTarget.SpanIndex + 1));
							Cursor = Cursors.Hand;
						}
						else
						{
							ViewBlockHitTarget viewBlockHitTarget2 = x1fiMhc18n9(point_6);
							if (viewBlockHitTarget2 == null)
							{
								Cursor = Cursors.Arrow;
							}
							else
							{
								Cursor = Cursors.SizeAll;
								val = viewBlockHitTarget2.BoundsScene;
							}
						}
					}
				}
			}
		}
		else
		{
			sectionBarDotHitTarget = dx7iMvVXk3S(point_6);
			if (sectionBarDotHitTarget != null)
			{
				Cursor = Cursors.Cross;
				int num4 = SNHiMwUAN3n(sectionBarDotHitTarget.ColumnIndex);
				text = string.Format(CultureInfo.InvariantCulture, "Chấm thép cột {0} — Click để chọn móc đai", num4 + 1);
			}
			else
			{
				Cursor = Cursors.Arrow;
			}
		}
		bool flag = !string.Equals(btBi9roEMAh, text, StringComparison.Ordinal);
		System.Windows.Rect? val2 = vNxi9RwyWMM;
		System.Windows.Rect? val3 = val;
		bool num5 = ((val2.HasValue != val3.HasValue || (val2.HasValue && val2.GetValueOrDefault() != val3.GetValueOrDefault()) || P8hi9PTAcWS != sectionBarDotHitTarget || Ixfi9hjAFpl != num || va8i9QQ0KEL != num2) | flag) || !string.IsNullOrEmpty(text);
		vNxi9RwyWMM = val;
		P8hi9PTAcWS = sectionBarDotHitTarget;
		Ixfi9hjAFpl = num;
		va8i9QQ0KEL = num2;
		btBi9roEMAh = text;
		if (num5)
		{
			InvalidateVisual();
		}
	}

	private string uetiMRBMJZj(int int_8)
	{
		if (int_8 <= 0 || Jwai9nH0hgn == null || Jwai9nH0hgn.RebarHits == null)
		{
			return null;
		}
		int num = 0;
		DetailRebarHitTarget detailRebarHitTarget;
		while (true)
		{
			if (num >= Jwai9nH0hgn.RebarHits.Count)
			{
				return null;
			}
			detailRebarHitTarget = Jwai9nH0hgn.RebarHits[num];
			if (detailRebarHitTarget != null && detailRebarHitTarget.BarMark == int_8 && !string.IsNullOrWhiteSpace(detailRebarHitTarget.TooltipText))
			{
				break;
			}
			num++;
		}
		return detailRebarHitTarget.TooltipText;
	}

	private DetailRebarHitTarget CXPiMJxiQhe(Point point_5)
	{
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		if (Jwai9nH0hgn == null || Jwai9nH0hgn.RebarHits == null || Jwai9nH0hgn.RebarHits.Count == 0)
		{
			return null;
		}
		DetailRebarHitTarget detailRebarHitTarget = null;
		double num = 7.0;
		DetailRebarHitTarget detailRebarHitTarget2 = null;
		double num2 = double.MaxValue;
		for (int i = 0; i < Jwai9nH0hgn.RebarHits.Count; i++)
		{
			DetailRebarHitTarget detailRebarHitTarget3 = Jwai9nH0hgn.RebarHits[i];
			if (detailRebarHitTarget3 == null || detailRebarHitTarget3.BarMark <= 0)
			{
				continue;
			}
			Point val;
			Vector val3;
			if (detailRebarHitTarget3.IsPointDot)
			{
				val = detailRebarHitTarget3.P1Scene;
				double x = val.X;
				val = detailRebarHitTarget3.P1Scene;
				Point val2 = S(x, val.Y);
				double num3 = Math.Max(2.2, detailRebarHitTarget3.RadiusScene * UGqi9sLYrHC);
				val3 = point_5 - val2;
				double num4 = Math.Max(0.0, val3.Length - num3);
				if (num4 <= 7.0 && !(num4 >= num))
				{
					num = num4;
					detailRebarHitTarget = detailRebarHitTarget3;
				}
				continue;
			}
			val3 = detailRebarHitTarget3.P2Scene - detailRebarHitTarget3.P1Scene;
			if (!(val3.Length <= 0.0001))
			{
				val = detailRebarHitTarget3.P1Scene;
				double x2 = val.X;
				val = detailRebarHitTarget3.P1Scene;
				Point point_6 = S(x2, val.Y);
				val = detailRebarHitTarget3.P2Scene;
				double x3 = val.X;
				val = detailRebarHitTarget3.P2Scene;
				Point point_7 = S(x3, val.Y);
				double num5 = tYXiMbRHDVm(point_5, point_6, point_7);
				if (num5 <= 7.0 && num5 < num)
				{
					num = num5;
					detailRebarHitTarget = detailRebarHitTarget3;
				}
				continue;
			}
			Rect boundsScene = detailRebarHitTarget3.BoundsScene;
			if (!boundsScene.IsEmpty)
			{
				boundsScene = detailRebarHitTarget3.BoundsScene;
				if (boundsScene.Width > 0.0001)
				{
					boundsScene = detailRebarHitTarget3.BoundsScene;
					if (boundsScene.Height > 0.0001)
					{
						Rect val4 = TtMiM3CCX8w(detailRebarHitTarget3.BoundsScene);
						val4.Inflate(2.5, 2.5);
						if (val4.Contains(point_5))
						{
							double num6 = val4.Width * val4.Height;
							if (num6 < num2)
							{
								num2 = num6;
								detailRebarHitTarget2 = detailRebarHitTarget3;
							}
						}
						continue;
					}
				}
			}
			val = detailRebarHitTarget3.P1Scene;
			double x4 = val.X;
			val = detailRebarHitTarget3.P1Scene;
			Point val5 = S(x4, val.Y);
			double num7 = Math.Max(4.5, detailRebarHitTarget3.RadiusScene * UGqi9sLYrHC);
			val3 = point_5 - val5;
			double num8 = Math.Max(0.0, val3.Length - num7);
			if (num8 <= 7.0 && num8 < num)
			{
				num = num8;
				detailRebarHitTarget = detailRebarHitTarget3;
			}
		}
		return detailRebarHitTarget ?? detailRebarHitTarget2;
	}

	private SpanLabelHitTarget IskiMDyo6uU(Point point_5)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (Jwai9nH0hgn == null || Jwai9nH0hgn.SpanBoxes == null || Jwai9nH0hgn.SpanBoxes.Count == 0)
		{
			return null;
		}
		SpanLabelHitTarget result = null;
		double num = double.MaxValue;
		for (int i = 0; i < Jwai9nH0hgn.SpanBoxes.Count; i++)
		{
			SpanLabelHitTarget spanLabelHitTarget = Jwai9nH0hgn.SpanBoxes[i];
			if (spanLabelHitTarget == null)
			{
				continue;
			}
			Rect boundsScene = spanLabelHitTarget.BoundsScene;
			if (boundsScene.IsEmpty)
			{
				continue;
			}
			boundsScene = spanLabelHitTarget.BoundsScene;
			if (boundsScene.Contains(point_5))
			{
				boundsScene = spanLabelHitTarget.BoundsScene;
				double width = boundsScene.Width;
				boundsScene = spanLabelHitTarget.BoundsScene;
				double num2 = width * boundsScene.Height;
				if (!(num2 >= num))
				{
					num = num2;
					result = spanLabelHitTarget;
				}
			}
		}
		return result;
	}

	private static double tYXiMbRHDVm(Point point_5, Point point_6, Point point_7)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Vector val = point_7 - point_6;
		double lengthSquared = val.LengthSquared;
		Vector val3;
		if (lengthSquared >= 1E-06)
		{
			double num = ((point_5.X - point_6.X) * val.X + (point_5.Y - point_6.Y) * val.Y) / lengthSquared;
			if (num >= 0.0)
			{
				if (!(num <= 1.0))
				{
					num = 1.0;
				}
			}
			else
			{
				num = 0.0;
			}
			Point val2 = new Point(point_6.X + num * val.X, point_6.Y + num * val.Y);
			val3 = point_5 - val2;
			return val3.Length;
		}
		val3 = point_5 - point_6;
		return val3.Length;
	}

	private SectionBarDotHitTarget dx7iMvVXk3S(Point point_5)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (Jwai9nH0hgn == null || Jwai9nH0hgn.BarDotHandles == null || Jwai9nH0hgn.BarDotHandles.Count == 0)
		{
			return null;
		}
		double val = 10.0 / Math.Max(1E-06, UGqi9sLYrHC);
		SectionBarDotHitTarget result = null;
		double num = double.MaxValue;
		foreach (SectionBarDotHitTarget barDotHandle in Jwai9nH0hgn.BarDotHandles)
		{
			if (barDotHandle == null)
			{
				continue;
			}
			double x = point_5.X;
			Point centerScene = barDotHandle.CenterScene;
			double num2 = x - centerScene.X;
			double y = point_5.Y;
			centerScene = barDotHandle.CenterScene;
			double num3 = y - centerScene.Y;
			double num4 = num2 * num2 + num3 * num3;
			double num5 = Math.Max(barDotHandle.RadiusScene * 1.8, val);
			Rect hitBoundsScene = barDotHandle.HitBoundsScene;
			if (!hitBoundsScene.IsEmpty)
			{
				hitBoundsScene = barDotHandle.HitBoundsScene;
				if (hitBoundsScene.Contains(point_5))
				{
					goto IL_00a6;
				}
			}
			if (!(num4 <= num5 * num5))
			{
				continue;
			}
			goto IL_00a6;
			IL_00a6:
			if (num4 < num)
			{
				num = num4;
				result = barDotHandle;
			}
		}
		return result;
	}

	private SectionCutHitTarget EpfiMBRJYIV(Point point_5)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (Jwai9nH0hgn == null || Jwai9nH0hgn.CutHandles == null || Jwai9nH0hgn.CutHandles.Count == 0)
		{
			return null;
		}
		double num = 4.0 / Math.Max(1E-06, UGqi9sLYrHC);
		SectionCutHitTarget result = null;
		double num2 = double.MaxValue;
		foreach (SectionCutHitTarget cutHandle in Jwai9nH0hgn.CutHandles)
		{
			if (cutHandle == null)
			{
				continue;
			}
			Rect hitBoundsScene = cutHandle.HitBoundsScene;
			if (hitBoundsScene.IsEmpty)
			{
				continue;
			}
			Rect hitBoundsScene2 = cutHandle.HitBoundsScene;
			hitBoundsScene2.Inflate(num, num);
			if (hitBoundsScene2.Contains(point_5))
			{
				hitBoundsScene = cutHandle.HitBoundsScene;
				double left = hitBoundsScene.Left;
				hitBoundsScene = cutHandle.HitBoundsScene;
				double num3 = 0.5 * (left + hitBoundsScene.Right);
				double num4 = Math.Abs(point_5.X - num3);
				if (num4 < num2)
				{
					num2 = num4;
					result = cutHandle;
				}
			}
		}
		return result;
	}

	private RebarMarkHitTarget pyGiMGZ1mSK(Point point_5)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		if (Jwai9nH0hgn != null && Jwai9nH0hgn.TagHandles != null && Jwai9nH0hgn.TagHandles.Count != 0)
		{
			double num = 2.5 / Math.Max(1E-06, UGqi9sLYrHC);
			RebarMarkHitTarget result = null;
			double num2 = double.MaxValue;
			{
				foreach (RebarMarkHitTarget tagHandle in Jwai9nH0hgn.TagHandles)
				{
					if (tagHandle == null)
					{
						continue;
					}
					Rect hitBoundsScene = tagHandle.HitBoundsScene;
					if (hitBoundsScene.IsEmpty)
					{
						continue;
					}
					Rect hitBoundsScene2 = tagHandle.HitBoundsScene;
					hitBoundsScene2.Inflate(num, num);
					if (hitBoundsScene2.Contains(point_5))
					{
						hitBoundsScene = tagHandle.HitBoundsScene;
						double left = hitBoundsScene.Left;
						hitBoundsScene = tagHandle.HitBoundsScene;
						double num3 = 0.5 * (left + hitBoundsScene.Right);
						hitBoundsScene = tagHandle.HitBoundsScene;
						double top = hitBoundsScene.Top;
						hitBoundsScene = tagHandle.HitBoundsScene;
						double num4 = 0.5 * (top + hitBoundsScene.Bottom);
						double num5 = point_5.X - num3;
						double num6 = point_5.Y - num4;
						double num7 = num5 * num5 + num6 * num6;
						if (num7 < num2)
						{
							num2 = num7;
							result = tagHandle;
						}
					}
				}
				return result;
			}
		}
		return null;
	}

	private ViewBlockHitTarget x1fiMhc18n9(Point point_5)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (Jwai9nH0hgn == null || Jwai9nH0hgn.BlockHandles == null || Jwai9nH0hgn.BlockHandles.Count == 0)
		{
			return null;
		}
		ViewBlockHitTarget result = null;
		double num = double.MaxValue;
		foreach (ViewBlockHitTarget blockHandle in Jwai9nH0hgn.BlockHandles)
		{
			if (blockHandle == null)
			{
				continue;
			}
			Rect boundsScene = blockHandle.BoundsScene;
			if (boundsScene.IsEmpty)
			{
				continue;
			}
			boundsScene = blockHandle.BoundsScene;
			if (boundsScene.Contains(point_5))
			{
				boundsScene = blockHandle.BoundsScene;
				double width = boundsScene.Width;
				boundsScene = blockHandle.BoundsScene;
				double num2 = width * boundsScene.Height;
				if (num2 < num)
				{
					num = num2;
					result = blockHandle;
				}
			}
		}
		return result;
	}

	private static int SNHiMwUAN3n(int int_8)
	{
		if (int_8 >= 1000)
		{
			return int_8 - 1000;
		}
		return int_8;
	}

	private static Pen MY7iMQ6mkSr(string string_4, string string_5, bool bool_8)
	{
		string text = (string_4 ?? string.Empty).ToLowerInvariant();
		string text2 = (string_5 ?? string.Empty).ToUpperInvariant();
		if (text.IndexOf("link", StringComparison.Ordinal) < 0)
		{
			switch (text2)
			{
			case "LINK":
			case "SIDE":
			case "TIE":
				break;
			default:
				if (text.IndexOf("thep chu", StringComparison.Ordinal) >= 0)
				{
					return abGixP76UtP;
				}
				if (text.IndexOf("thep dai", StringComparison.Ordinal) < 0)
				{
					if (text.IndexOf("dim", StringComparison.Ordinal) < 0)
					{
						if (text.IndexOf("grid", StringComparison.Ordinal) < 0)
						{
							if (text.IndexOf("name", StringComparison.Ordinal) >= 0)
							{
								return oH4ixvwoxix;
							}
							if (text.IndexOf("khuat", StringComparison.Ordinal) >= 0 || text2 == "DASHED")
							{
								return v9Oixxy3d8D;
							}
							if (text.IndexOf("manh", StringComparison.Ordinal) >= 0)
							{
								return DKTixmBhRXk;
							}
							if (text.IndexOf("khung", StringComparison.Ordinal) >= 0)
							{
								return eRkixMbtmpj;
							}
							return UG1ix9ZBId0;
						}
						if (bool_8)
						{
							return JjAix3d0bb3;
						}
						return ir6ixTlJvNs;
					}
					return cBVixD2HaKx;
				}
				return U1rixRd24fX;
			}
		}
		return IfLixJPPqMr;
	}

	private static bool WA1iM6OLlmU(string string_4)
	{
		if (!string.IsNullOrWhiteSpace(string_4))
		{
			string a = string_4.Trim();
			if (string.Equals(a, "#1C2128", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "LEAN", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "HATCH_CONCRETE", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return string.Equals(a, "HATCH_BRICK", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static bool CCciMryeDe2(string string_4)
	{
		if (string_4 == null || ((ScenePolyline)(object)string_4).uVismWraRWF || !((ScenePolyline)(object)string_4).kjdsmf7ri0R || ((ScenePolyline)(object)string_4).Symbol || ((ScenePolyline)(object)string_4).gl8sm2foyLO == null || ((ScenePolyline)(object)string_4).gl8sm2foyLO.Count < 3)
		{
			return false;
		}
		if (WA1iM6OLlmU(((ScenePolyline)(object)string_4).Fill))
		{
			return true;
		}
		string text = (((ScenePolyline)(object)string_4).Fill ?? string.Empty).Trim();
		if (string.Equals(text, "#242A30", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(text))
		{
			return false;
		}
		return (((ScenePolyline)(object)string_4).Layer ?? string.Empty).IndexOf("net thay", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private Brush w9HiMXanvfn(string string_4, string string_5, bool bool_8, bool bool_9, Brush brush_27)
	{
		if (!string.IsNullOrWhiteSpace(string_4))
		{
			string text = string_4.Trim();
			if (!string.Equals(text, "NONE", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "TRANSPARENT", StringComparison.OrdinalIgnoreCase))
			{
				if (!WA1iM6OLlmU(text))
				{
					if (!string.Equals(text, "#242A30", StringComparison.OrdinalIgnoreCase))
					{
						if (string.Equals(text, "#181B20", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "#14151B", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "#1A1D24", StringComparison.OrdinalIgnoreCase))
						{
							return brush_27;
						}
						if (string.Equals(text, "#F0625C", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "#FF453A", StringComparison.OrdinalIgnoreCase))
						{
							return d3lix8JQWoA;
						}
						if (string.Equals(text, "#4CC97A", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "#FBBF24", StringComparison.OrdinalIgnoreCase))
						{
							return pPPix5Y7uRe;
						}
						if (!string.Equals(text, "#5AA2FF", StringComparison.OrdinalIgnoreCase))
						{
							if (string.Equals(text, "#7CC4FA", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "#4ADE80", StringComparison.OrdinalIgnoreCase))
							{
								return dt7ixOeWse4;
							}
							if (!string.Equals(text, "#FACC15", StringComparison.OrdinalIgnoreCase))
							{
								if (text.StartsWith("#", StringComparison.Ordinal))
								{
									if (DQii9qwZCxe.TryGetValue(text, out var value))
									{
										return value;
									}
									try
									{
										if (ColorConverter.ConvertFromString(text) is Color color)
										{
											SolidColorBrush solidColorBrush = new SolidColorBrush(color);
											((Freezable)solidColorBrush).Freeze();
											DQii9qwZCxe[text] = solidColorBrush;
											return solidColorBrush;
										}
									}
									catch
									{
									}
								}
								string text2 = (string_5 ?? string.Empty).ToLowerInvariant();
								if (text2.IndexOf("link", StringComparison.Ordinal) < 0)
								{
									if (text2.IndexOf("thep chu", StringComparison.Ordinal) < 0)
									{
										if (text2.IndexOf("thep dai", StringComparison.Ordinal) >= 0)
										{
											return pPPix5Y7uRe;
										}
										if (text2.IndexOf("name", StringComparison.Ordinal) < 0)
										{
											if (text2.IndexOf("net thay", StringComparison.Ordinal) < 0)
											{
												return uOyi9kXFB2e;
											}
											return xOYi9o8dbhJ;
										}
										return dt7ixOeWse4;
									}
									return d3lix8JQWoA;
								}
								return jTNixuIDTJ1;
							}
							return GfVixKcUCaj;
						}
						return jTNixuIDTJ1;
					}
					return xOYi9o8dbhJ;
				}
				return QWHixccQu7x;
			}
			return null;
		}
		string text3 = string_5 ?? string.Empty;
		if (!bool_8 || text3.IndexOf("Name", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (!bool_9 || bool_8 || text3.IndexOf("net thay", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return null;
			}
			return xOYi9o8dbhJ;
		}
		return dt7ixOeWse4;
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		dc.DrawRectangle(CanvasBgBrush, null, new Rect(0.0, 0.0, ActualWidth, ActualHeight));
		bool flag;
		if (!(flag = Jwai9nH0hgn != null && Jwai9nH0hgn.SourceModel != null && Jwai9nH0hgn.SourceModel.ShowTitleBlock))
		{
			r14iM2nOe0x(dc, ActualWidth, ActualHeight);
		}
		if (Jwai9nH0hgn == null || Jwai9nH0hgn.Scene == null)
		{
			return;
		}
		if (Wr4i9yRGcaL == null || lsDi9WQbswT != Jwai9nH0hgn || Math.Abs(WwXi9SQmVGw - UGqi9sLYrHC) > 1E-09 || cE8i98miUqA != flag || Math.Abs(afKi95FTZyH - knIi9OE5P2M) > 1E-06)
		{
			Wr4i9yRGcaL = sNQiM1LkrJv(flag);
			lsDi9WQbswT = Jwai9nH0hgn;
			WwXi9SQmVGw = UGqi9sLYrHC;
			cE8i98miUqA = flag;
			afKi95FTZyH = knIi9OE5P2M;
		}
		if (Wr4i9yRGcaL != null)
		{
			dc.PushTransform(new TranslateTransform(xSGi9HPulmV, JcHi9UOjbtr));
			dc.DrawDrawing((Drawing)Wr4i9yRGcaL);
			dc.Pop();
		}
		aoFiMfmIxaV(dc);
		if (Txsi9CcuXpf == CanvasDragMode.DragSectionCut && Jwai9nH0hgn.McdLengthScale > 1E-06)
		{
			double num = (Jwai9nH0hgn.McdOriginXScene + w9ei9N5iY6B * Jwai9nH0hgn.McdLengthScale) * UGqi9sLYrHC + xSGi9HPulmV;
			dc.DrawLine(RAiixWjm3lA, new Point(num, 0.0), new Point(num, ActualHeight));
		}
		if (vNxi9RwyWMM.HasValue)
		{
			Rect value = vNxi9RwyWMM.Value;
			if (!value.IsEmpty && value.Width > 0.0 && value.Height > 0.0)
			{
				Rect rectangle = TtMiM3CCX8w(value);
				dc.DrawRectangle(null, jN2ixBLloSi, rectangle);
			}
		}
		w78iMIe2FKV(dc);
		R1qiMSe9ZaX(dc);
		if (IsPickTitleBlockRegionMode)
		{
			CGoiM0QOro5(dc);
		}
		if (IsPickStirrupMode)
		{
			j46iMKrbqY3(dc);
		}
		if (!IsPickTitleBlockRegionMode && NIJi907GJKw && Txsi9CcuXpf == CanvasDragMode.None && !string.IsNullOrEmpty(btBi9roEMAh))
		{
			gURiM5AT7HF(dc);
		}
	}

	private void CGoiM0QOro5(DrawingContext drawingContext_0)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		if (Jwai9nH0hgn == null)
		{
			return;
		}
		double num = Math.Max(1.0, Jwai9nH0hgn.FrameScale);
		Rect innerRegionRectScene = Jwai9nH0hgn.InnerRegionRectScene;
		if (!innerRegionRectScene.IsEmpty)
		{
			Rect innerRegionRectScene2 = Jwai9nH0hgn.InnerRegionRectScene;
			Rect rectangle = TtMiM3CCX8w(innerRegionRectScene2);
			drawingContext_0.DrawRectangle(PigixsrFwqy, kgeixCo1Hx2, rectangle);
			double num2 = 3.5;
			Point[] array = new Point[4]
			{
				new Point(rectangle.Left, rectangle.Top),
				new Point(rectangle.Right, rectangle.Top),
				new Point(rectangle.Right, rectangle.Bottom),
				new Point(rectangle.Left, rectangle.Bottom)
			};
			for (int i = 0; i < array.Length; i++)
			{
				Point val = array[i];
				drawingContext_0.DrawRectangle(null, kgeixCo1Hx2, new Rect(val.X - num2, val.Y - num2, num2 * 2.0, num2 * 2.0));
			}
		}
		if (NIJi907GJKw)
		{
			Point val2 = S(swXi9DTqOQi.X, swXi9DTqOQi.Y);
			drawingContext_0.DrawLine(wbHixemVVhn, new Point(0.0, val2.Y), new Point(ActualWidth, val2.Y));
			drawingContext_0.DrawLine(wbHixemVVhn, new Point(val2.X, 0.0), new Point(val2.X, ActualHeight));
			if (i6Ii9buqURK)
			{
				drawingContext_0.DrawRectangle(null, GHbixiMZ0Eh, new Rect(val2.X - 5.0, val2.Y - 5.0, 10.0, 10.0));
				if (!string.IsNullOrWhiteSpace(sLai9vWeFeE))
				{
					FormattedText formattedText = new FormattedText(sLai9vWeFeE, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, uvbi9KbrbCw, 10.0, hQgixH9a00Q, knIi9OE5P2M);
					Rect rectangle2 = new Rect(val2.X + 10.0, val2.Y - formattedText.Height - 10.0, formattedText.Width + 10.0, formattedText.Height + 4.0);
					drawingContext_0.DrawRoundedRectangle(uRxi9AtWFGc, GHbixiMZ0Eh, rectangle2, 3.0, 3.0);
					drawingContext_0.DrawText(formattedText, new Point(rectangle2.X + 5.0, rectangle2.Y + 2.0));
				}
			}
		}
		if (lAai9Jc7s48.HasValue)
		{
			Point value = lAai9Jc7s48.Value;
			Point val3 = swXi9DTqOQi;
			Point val4 = S(value.X, value.Y);
			Point val5 = S(val3.X, val3.Y);
			Rect rectangle3 = new Rect(Math.Min(val4.X, val5.X), Math.Min(val4.Y, val5.Y), Math.Abs(val5.X - val4.X), Math.Abs(val5.Y - val4.Y));
			drawingContext_0.DrawRectangle(aAcixnj2hMu, w6SixLWZxTP, rectangle3);
			double value2 = Math.Abs(val3.X - value.X) / num;
			double value3 = Math.Abs(val3.Y - value.Y) / num;
			FormattedText formattedText2 = new FormattedText($"Vùng chọn: {value2:0} × {value3:0} mm", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, uvbi9KbrbCw, 11.0, IWSixU40KlK, knIi9OE5P2M);
			double num3 = Math.Max(8.0, Math.Min(ActualWidth - formattedText2.Width - 18.0, rectangle3.X + 0.5 * (rectangle3.Width - formattedText2.Width) - 6.0));
			double num4 = Math.Max(42.0, rectangle3.Y - formattedText2.Height - 10.0);
			Rect rectangle4 = new Rect(num3, num4, formattedText2.Width + 12.0, formattedText2.Height + 6.0);
			drawingContext_0.DrawRoundedRectangle(uRxi9AtWFGc, w6SixLWZxTP, rectangle4, 4.0, 4.0);
			drawingContext_0.DrawText(formattedText2, new Point(rectangle4.X + 6.0, rectangle4.Y + 3.0));
		}
		FormattedText formattedText3 = new FormattedText((!lAai9Jc7s48.HasValue) ? "PICK VÙNG BỐ TRÍ (1/2): Click góc đầu tiên trên Khung tên (OSNAP tự bắt góc/cạnh)  |  ESC để hủy" : "PICK VÙNG BỐ TRÍ (2/2): Click góc đối diện trên Khung tên để chốt vùng vẽ  |  ESC để hủy", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, uvbi9KbrbCw, 11.5, hQgixH9a00Q, knIi9OE5P2M);
		double num5 = Math.Min(ActualWidth - 20.0, formattedText3.Width + 24.0);
		double num6 = formattedText3.Height + 10.0;
		double num7 = 0.5 * (ActualWidth - num5);
		double num8 = 10.0;
		drawingContext_0.DrawRoundedRectangle(uRxi9AtWFGc, GHbixiMZ0Eh, new Rect(num7, num8, num5, num6), 4.0, 4.0);
		drawingContext_0.DrawText(formattedText3, new Point(num7 + 12.0, 15.0));
	}

	private void r14iM2nOe0x(DrawingContext drawingContext_0, double double_10, double double_11)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!(double_10 >= 2.0) || double_11 < 2.0 || !(UGqi9sLYrHC > 1E-06))
		{
			return;
		}
		double num = 1000.0;
		int num2 = 0;
		while (!(num * UGqi9sLYrHC >= 42.0) && num2++ < 32)
		{
			num *= 2.0;
		}
		num2 = 0;
		while (!(num * UGqi9sLYrHC <= 140.0) && num > 100.0 && num2++ < 32)
		{
			num *= 0.5;
		}
		Point val = W(new Point(0.0, 0.0));
		Point val2 = W(new Point(double_10, double_11));
		double num3 = Math.Min(val.X, val2.X);
		double num4 = Math.Max(val.X, val2.X);
		double num5 = Math.Min(val.Y, val2.Y);
		double num6 = Math.Max(val.Y, val2.Y);
		for (double num7 = Math.Floor(num3 / num) * num; !(num7 > num4); num7 += num)
		{
			double num8 = num7 * UGqi9sLYrHC + xSGi9HPulmV;
			if (!(num8 < 0.0) && num8 <= double_10)
			{
				drawingContext_0.DrawLine(MOvixl1jT0P, new Point(num8, 0.0), new Point(num8, double_11));
			}
		}
		for (double num9 = Math.Floor(num5 / num) * num; num9 <= num6; num9 += num)
		{
			double num10 = (0.0 - num9) * UGqi9sLYrHC + JcHi9UOjbtr;
			if (num10 >= 0.0 && !(num10 > double_11))
			{
				drawingContext_0.DrawLine(MOvixl1jT0P, new Point(0.0, num10), new Point(double_10, num10));
			}
		}
	}

	private void aoFiMfmIxaV(DrawingContext drawingContext_0)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		if (Jwai9nH0hgn == null || Jwai9nH0hgn.SpanBoxes == null || Jwai9nH0hgn.SpanBoxes.Count == 0)
		{
			return;
		}
		for (int i = 0; i < Jwai9nH0hgn.SpanBoxes.Count; i++)
		{
			SpanLabelHitTarget spanLabelHitTarget = Jwai9nH0hgn.SpanBoxes[i];
			if (spanLabelHitTarget == null)
			{
				continue;
			}
			Rect boundsScene = spanLabelHitTarget.BoundsScene;
			if (boundsScene.IsEmpty)
			{
				continue;
			}
			bool flag = spanLabelHitTarget.SpanIndex == naui96ueu5m;
			bool flag2 = spanLabelHitTarget.SpanIndex == va8i9QQ0KEL;
			if (!flag && !flag2)
			{
				continue;
			}
			Rect rectangle = TtMiM3CCX8w(spanLabelHitTarget.BoundsScene);
			if (!(rectangle.Width < 2.0) && !(rectangle.Height < 2.0))
			{
				drawingContext_0.DrawRectangle((!flag) ? JQsi9tZNKO5 : I6xi9pLEI8h, flag ? TfEixGIrN2g : null, rectangle);
				if (flag && rectangle.Width > 44.0)
				{
					string string_ = string.Format(CultureInfo.InvariantCulture, "NHỊP {0}", spanLabelHitTarget.SpanIndex + 1);
					FormattedText formattedText = DZPiMuMBI2c(string_, 10.0, dt7ixOeWse4, bool_8: true);
					Rect rectangle2 = new Rect(rectangle.Left + 4.0, rectangle.Top + 3.0, formattedText.Width + 10.0, formattedText.Height + 4.0);
					drawingContext_0.DrawRoundedRectangle(H8Si9dQE3Cc, gaHix2BbKj9, rectangle2, 2.0, 2.0);
					drawingContext_0.DrawText(formattedText, new Point(rectangle2.Left + 5.0, rectangle2.Top + 2.0));
				}
			}
		}
	}

	private void w78iMIe2FKV(DrawingContext drawingContext_0)
	{
		if (Jwai9nH0hgn != null && Jwai9nH0hgn.RebarHits != null && Jwai9nH0hgn.RebarHits.Count != 0)
		{
			if (vtQi9wTVoWD > 0)
			{
				YaEiMy2ipA2(drawingContext_0, vtQi9wTVoWD, G0jixQxIYX9, xM0ix6CR4Vp, K3Aixa9E6BE, fs7i9zStCNr);
			}
			if (Ixfi9hjAFpl > 0)
			{
				YaEiMy2ipA2(drawingContext_0, Ixfi9hjAFpl, vUIixh3FyPs, nNnixwTIGP7, UwWixgTvEa6, CCsixVbByN4);
			}
		}
	}

	private void YaEiMy2ipA2(DrawingContext drawingContext_0, int int_8, Pen pen_34, Pen pen_35, Brush brush_27, Brush brush_28)
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Jwai9nH0hgn.RebarHits.Count; i++)
		{
			DetailRebarHitTarget detailRebarHitTarget = Jwai9nH0hgn.RebarHits[i];
			if (detailRebarHitTarget == null || detailRebarHitTarget.BarMark != int_8)
			{
				continue;
			}
			Point val2;
			if (!detailRebarHitTarget.IsPointDot)
			{
				Vector val = detailRebarHitTarget.P2Scene - detailRebarHitTarget.P1Scene;
				if (val.Length <= 0.0001)
				{
					Rect boundsScene = detailRebarHitTarget.BoundsScene;
					if (!boundsScene.IsEmpty)
					{
						boundsScene = detailRebarHitTarget.BoundsScene;
						if (boundsScene.Width > 0.0001)
						{
							boundsScene = detailRebarHitTarget.BoundsScene;
							if (!(boundsScene.Height <= 0.0001))
							{
								Rect rectangle = TtMiM3CCX8w(detailRebarHitTarget.BoundsScene);
								drawingContext_0.DrawRoundedRectangle(brush_28, pen_35, rectangle, 2.0, 2.0);
								continue;
							}
						}
					}
					val2 = detailRebarHitTarget.P1Scene;
					double x = val2.X;
					val2 = detailRebarHitTarget.P1Scene;
					Point center = S(x, val2.Y);
					double num = Math.Max(4.5, detailRebarHitTarget.RadiusScene * UGqi9sLYrHC);
					drawingContext_0.DrawEllipse(null, pen_35, center, num + 1.2, num + 1.2);
				}
				else
				{
					val2 = detailRebarHitTarget.P1Scene;
					double x2 = val2.X;
					val2 = detailRebarHitTarget.P1Scene;
					Point point = S(x2, val2.Y);
					val2 = detailRebarHitTarget.P2Scene;
					double x3 = val2.X;
					val2 = detailRebarHitTarget.P2Scene;
					Point point2 = S(x3, val2.Y);
					drawingContext_0.DrawLine(pen_34, point, point2);
				}
			}
			else
			{
				val2 = detailRebarHitTarget.P1Scene;
				double x4 = val2.X;
				val2 = detailRebarHitTarget.P1Scene;
				Point center2 = S(x4, val2.Y);
				double num2 = Math.Max(2.4, detailRebarHitTarget.RadiusScene * UGqi9sLYrHC);
				drawingContext_0.DrawEllipse(brush_27, null, center2, num2 + 0.6, num2 + 0.6);
				drawingContext_0.DrawEllipse(null, pen_35, center2, num2 + 2.8, num2 + 2.8);
			}
		}
	}

	private void R1qiMSe9ZaX(DrawingContext drawingContext_0)
	{
		//IL_0879: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0998: Unknown result type (might be due to invalid IL or missing references)
		//IL_099a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0833: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_083d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0807: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_078d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		if (vtQi9wTVoWD <= 0 || Jwai9nH0hgn == null || Jwai9nH0hgn.RebarHits == null || Jwai9nH0hgn.RebarHits.Count == 0 || Jwai9nH0hgn.SourceModel == null || !Jwai9nH0hgn.SourceModel.ShowLinkArrows)
		{
			return;
		}
		List<Point> list = new List<Point>();
		List<Point> list2 = new List<Point>();
		List<Point> list3 = new List<Point>();
		List<Point> list4 = new List<Point>();
		Point val = default;
		double num = -1.0;
		Point val2 = default;
		double num2 = -1.0;
		Dictionary<int, Point> dictionary = new Dictionary<int, Point>();
		for (int i = 0; i < Jwai9nH0hgn.RebarHits.Count; i++)
		{
			DetailRebarHitTarget detailRebarHitTarget = Jwai9nH0hgn.RebarHits[i];
			if (detailRebarHitTarget == null || detailRebarHitTarget.BarMark != vtQi9wTVoWD)
			{
				continue;
			}
			Point val3 = RTyiMWJmW1L(detailRebarHitTarget, out var double_);
			switch ((detailRebarHitTarget.ViewKind ?? string.Empty).ToUpperInvariant())
			{
			case "MCN":
				if (detailRebarHitTarget.CutIndex < 0)
				{
					US3iM8QfoJW(list3, val3, 24.0);
				}
				else if (!dictionary.ContainsKey(detailRebarHitTarget.CutIndex))
				{
					dictionary[detailRebarHitTarget.CutIndex] = val3;
				}
				break;
			case "MCD":
				if (double_ > num)
				{
					num = double_;
					val = val3;
				}
				US3iM8QfoJW(list, val3, 48.0);
				break;
			case "EXPLODED":
				if (double_ > num2)
				{
					num2 = double_;
					val2 = val3;
				}
				US3iM8QfoJW(list2, val3, 48.0);
				break;
			case "BBS":
				US3iM8QfoJW(list4, val3, 12.0);
				break;
			}
		}
		foreach (KeyValuePair<int, Point> item in dictionary)
		{
			US3iM8QfoJW(list3, item.Value, 12.0);
		}
		Point RIaRDZWSZLZ;
		if (TMHi92YeF0l.HasValue)
		{
			Point value = TMHi92YeF0l.Value;
			double x = value.X;
			value = TMHi92YeF0l.Value;
			RIaRDZWSZLZ = S(x, value.Y);
		}
		else if (num < 0.0)
		{
			if (list.Count <= 0)
			{
				if (list3.Count <= 0)
				{
					if (num2 < 0.0)
					{
						if (list4.Count <= 0)
						{
							return;
						}
						RIaRDZWSZLZ = list4[0];
					}
					else
					{
						RIaRDZWSZLZ = val2;
					}
				}
				else
				{
					RIaRDZWSZLZ = list3[0];
				}
			}
			else
			{
				RIaRDZWSZLZ = list[0];
			}
		}
		else
		{
			RIaRDZWSZLZ = val;
		}
		List<Point> list5 = new List<Point>();
		if (u5si9f6l9h1 != "MCD")
		{
			if (!(num < 0.0))
			{
				US3iM8QfoJW(list5, val, 12.0);
			}
			else
			{
				foreach (Point item2 in list)
				{
					US3iM8QfoJW(list5, item2, 24.0);
				}
			}
		}
		if (u5si9f6l9h1 != "EXPLODED")
		{
			if (num2 < 0.0)
			{
				foreach (Point item3 in list2)
				{
					US3iM8QfoJW(list5, item3, 24.0);
				}
			}
			else
			{
				US3iM8QfoJW(list5, val2, 12.0);
			}
		}
		if (u5si9f6l9h1 == "MCN")
		{
			foreach (KeyValuePair<int, Point> item4 in dictionary)
			{
				if (item4.Key != edxi9I5mGEa)
				{
					US3iM8QfoJW(list5, item4.Value, 12.0);
				}
			}
			if (dictionary.Count == 0)
			{
				foreach (Point item5 in list3)
				{
					US3iM8QfoJW(list5, item5, 36.0);
				}
			}
		}
		else
		{
			foreach (Point item6 in list3)
			{
				US3iM8QfoJW(list5, item6, 12.0);
			}
		}
		if (u5si9f6l9h1 != "BBS")
		{
			foreach (Point item7 in list4)
			{
				US3iM8QfoJW(list5, item7, 12.0);
			}
		}
		list5.RemoveAll((Point t) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			Vector val12 = t - RIaRDZWSZLZ;
			return val12.Length < 11.0;
		});
		if (list5.Count == 0)
		{
			return;
		}
		drawingContext_0.DrawEllipse(null, R2LixXRWXYh, RIaRDZWSZLZ, 6.5, 6.5);
		drawingContext_0.DrawEllipse(GfVixKcUCaj, null, RIaRDZWSZLZ, 2.5, 2.5);
		string string_ = string.Format(CultureInfo.InvariantCulture, "LK [SH {0}]", vtQi9wTVoWD);
		FormattedText formattedText = DZPiMuMBI2c(string_, 9.5, GfVixKcUCaj, bool_8: true);
		double num3 = Math.Max(6.0, Math.Min(Math.Max(6.0, ActualWidth - formattedText.Width - 14.0), RIaRDZWSZLZ.X + 8.0));
		double num4 = Math.Max(6.0, Math.Min(Math.Max(6.0, ActualHeight - formattedText.Height - 10.0), RIaRDZWSZLZ.Y - formattedText.Height - 4.0));
		Rect rectangle = new Rect(num3, num4, formattedText.Width + 8.0, formattedText.Height + 3.0);
		drawingContext_0.DrawRoundedRectangle(H8Si9dQE3Cc, gaHix2BbKj9, rectangle, 2.0, 2.0);
		drawingContext_0.DrawText(formattedText, new Point(rectangle.Left + 4.0, rectangle.Top + 1.5));
		for (int num5 = 0; num5 < list5.Count; num5++)
		{
			Point val4 = list5[num5];
			Vector val5 = val4 - RIaRDZWSZLZ;
			double length = val5.Length;
			if (length >= 10.0)
			{
				Vector val6 = val5 / length;
				Vector val7 = new Vector(0.0 - val6.Y, val6.X);
				double num6 = Math.Min(36.0, length * 0.12) * ((num5 % 2 == 0) ? 1.0 : (-1.0));
				Point val8 = new Point(RIaRDZWSZLZ.X + val5.X * 0.5 + val7.X * num6, RIaRDZWSZLZ.Y + val5.Y * 0.5 + val7.Y * num6);
				Vector val9 = val4 - val8;
				if (val9.Length >= 0.5)
				{
					val9.Normalize();
				}
				else
				{
					val9 = val6;
				}
				Vector val10 = new Vector(0.0 - val9.Y, val9.X);
				double num7 = Math.Min(10.5, Math.Max(6.5, length * 0.22));
				double num8 = num7 * 0.42;
				Point val11 = val4 - val9 * num7;
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(RIaRDZWSZLZ, isFilled: false, isClosed: false);
					streamGeometryContext.QuadraticBezierTo(val8, val11, isStroked: true, isSmoothJoin: true);
				}
				((Freezable)streamGeometry).Freeze();
				drawingContext_0.DrawGeometry(null, jndixrMGaFa, streamGeometry);
				StreamGeometry streamGeometry2 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
				{
					streamGeometryContext2.BeginFigure(val4, isFilled: true, isClosed: true);
					streamGeometryContext2.LineTo(val11 + val10 * num8, isStroked: true, isSmoothJoin: false);
					streamGeometryContext2.LineTo(val11 - val10 * num8, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry2).Freeze();
				drawingContext_0.DrawGeometry(GfVixKcUCaj, null, streamGeometry2);
			}
		}
	}

	private Point RTyiMWJmW1L(DetailRebarHitTarget detailRebarHitTarget_0, out double double_10)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		Point val;
		if (detailRebarHitTarget_0.IsPointDot)
		{
			double_10 = 0.0;
			val = detailRebarHitTarget_0.P1Scene;
			double x = val.X;
			val = detailRebarHitTarget_0.P1Scene;
			return S(x, val.Y);
		}
		Vector val2 = detailRebarHitTarget_0.P2Scene - detailRebarHitTarget_0.P1Scene;
		if (!(val2.Length > 0.0001))
		{
			Rect boundsScene = detailRebarHitTarget_0.BoundsScene;
			if (boundsScene.IsEmpty)
			{
				double_10 = 0.0;
				val = detailRebarHitTarget_0.P1Scene;
				double x2 = val.X;
				val = detailRebarHitTarget_0.P1Scene;
				return S(x2, val.Y);
			}
			Rect val3 = TtMiM3CCX8w(detailRebarHitTarget_0.BoundsScene);
			double_10 = Math.Max(val3.Width, val3.Height);
			return new Point(val3.Left + 0.5 * val3.Width, val3.Top + 0.5 * val3.Height);
		}
		val = detailRebarHitTarget_0.P1Scene;
		double x3 = val.X;
		val = detailRebarHitTarget_0.P1Scene;
		Point val4 = S(x3, val.Y);
		val = detailRebarHitTarget_0.P2Scene;
		double x4 = val.X;
		val = detailRebarHitTarget_0.P2Scene;
		Point val5 = S(x4, val.Y);
		val2 = val5 - val4;
		double_10 = val2.Length;
		return new Point(0.5 * (val4.X + val5.X), 0.5 * (val4.Y + val5.Y));
	}

	private static void US3iM8QfoJW(List<Point> list_2, Point point_5, double double_10)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < list_2.Count; i++)
		{
			Vector val = list_2[i] - point_5;
			if (!(val.Length > double_10))
			{
				return;
			}
		}
		list_2.Add(point_5);
	}

	private void gURiM5AT7HF(DrawingContext drawingContext_0)
	{
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = ActualWidth;
		double actualHeight = ActualHeight;
		if (actualWidth >= 20.0 && !(actualHeight < 20.0) && !string.IsNullOrEmpty(btBi9roEMAh))
		{
			FormattedText formattedText = DZPiMuMBI2c(btBi9roEMAh, 11.0, DOwix1t70ii, bool_8: false);
			double num = formattedText.Width + 16.0;
			double num2 = formattedText.Height + 8.0;
			double num3 = NN2i9XDK4ve.X + 14.0;
			double num4 = NN2i9XDK4ve.Y + 16.0;
			if (num3 + num > actualWidth - 8.0)
			{
				num3 = Math.Max(8.0, NN2i9XDK4ve.X - num - 10.0);
			}
			if (num4 + num2 > actualHeight - 8.0)
			{
				num4 = Math.Max(8.0, NN2i9XDK4ve.Y - num2 - 10.0);
			}
			num3 = Math.Max(8.0, Math.Min(Math.Max(8.0, actualWidth - num - 8.0), num3));
			num4 = Math.Max(8.0, Math.Min(Math.Max(8.0, actualHeight - num2 - 8.0), num4));
			drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(num3, num4, num, num2), brush: Oyui9YqXjtF, pen: tLeix0JeHwt, radiusX: 3.0, radiusY: 3.0);
			drawingContext_0.DrawText(formattedText, new Point(num3 + 8.0, num4 + 4.0));
		}
	}

	private FormattedText DZPiMuMBI2c(string string_4, double double_10, Brush brush_27, bool bool_8)
	{
		return new FormattedText(string_4 ?? string.Empty, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, (!bool_8) ? uGUi9EP6Xbs : uvbi9KbrbCw, Math.Max(1.0, double_10), brush_27, knIi9OE5P2M);
	}

	private DrawingGroup sNQiM1LkrJv(bool bool_8)
	{
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
		DrawingGroup drawingGroup = new DrawingGroup();
		using (DrawingContext drawingContext = drawingGroup.Open())
		{
			try
			{
				double num = Math.Max(1.0, Jwai9nH0hgn.FrameScale);
				double num2 = Jwai9nH0hgn.OuterWidthMm * num;
				double num3 = Jwai9nH0hgn.OuterHeightMm * num;
				Brush brush = ((!bool_8) ? CanvasBgBrush : gAWi9408tMW);
				if (bool_8 && num2 > 1.0 && num3 > 1.0)
				{
					drawingContext.DrawRectangle(gAWi9408tMW, eRkixMbtmpj, new Rect(ICCiMT4n7tQ(0.0, num3), ICCiMT4n7tQ(num2, 0.0)));
					if (Jwai9nH0hgn.TitleBlockPreviewLinesScene != null)
					{
						foreach (Tuple<double, double, double, double> item in Jwai9nH0hgn.TitleBlockPreviewLinesScene)
						{
							if (item != null)
							{
								drawingContext.DrawLine(eRkixMbtmpj, ICCiMT4n7tQ(item.Item1, item.Item2), ICCiMT4n7tQ(item.Item3, item.Item4));
							}
						}
					}
				}
				DrawingScene scene = Jwai9nH0hgn.Scene;
				if (scene.Polys != null)
				{
					foreach (ScenePolyline poly in scene.Polys)
					{
						if (CCciMryeDe2((string)(object)poly) && WA1iM6OLlmU(poly.Fill))
						{
							qaGiM7Zf396(drawingContext, poly, brush, VpNixjGYUhY);
						}
					}
				}
				if (scene.Polys != null)
				{
					foreach (ScenePolyline poly2 in scene.Polys)
					{
						if (CCciMryeDe2((string)(object)poly2) && !WA1iM6OLlmU(poly2.Fill))
						{
							qaGiM7Zf396(drawingContext, poly2, brush);
						}
					}
				}
				if (scene.Lines != null)
				{
					foreach (SceneLine line in scene.Lines)
					{
						if (line != null && !line.PLesm6YV1ye && !line.Symbol && !string.Equals(line.rQasmrv4r5n, "LEAN_TEX", StringComparison.OrdinalIgnoreCase))
						{
							drawingContext.DrawLine(MY7iMQ6mkSr(line.Layer, line.fswsmQdDQEI, line.Symbol), ICCiMT4n7tQ(line.X1, line.Y1), ICCiMT4n7tQ(line.X2, line.Y2));
						}
					}
				}
				if (scene.Polys != null)
				{
					foreach (ScenePolyline poly3 in scene.Polys)
					{
						if (poly3 != null && !poly3.uVismWraRWF && poly3.gl8sm2foyLO != null && poly3.gl8sm2foyLO.Count >= 2 && !CCciMryeDe2((string)(object)poly3) && !poly3.Symbol)
						{
							qaGiM7Zf396(drawingContext, poly3, brush);
						}
					}
				}
				if (scene.Lines != null)
				{
					foreach (SceneLine line2 in scene.Lines)
					{
						if (line2 != null && !line2.PLesm6YV1ye && line2.Symbol && !string.Equals(line2.rQasmrv4r5n, "LEAN_TEX", StringComparison.OrdinalIgnoreCase))
						{
							drawingContext.DrawLine(MY7iMQ6mkSr(line2.Layer, line2.fswsmQdDQEI, line2.Symbol), ICCiMT4n7tQ(line2.X1, line2.Y1), ICCiMT4n7tQ(line2.X2, line2.Y2));
						}
					}
				}
				if (scene.Polys != null)
				{
					foreach (ScenePolyline poly4 in scene.Polys)
					{
						if (poly4 != null && !poly4.uVismWraRWF && poly4.gl8sm2foyLO != null && poly4.gl8sm2foyLO.Count >= 2 && poly4.Symbol)
						{
							qaGiM7Zf396(drawingContext, poly4, brush);
						}
					}
				}
				if (scene.Circles != null)
				{
					foreach (SceneCircle circle in scene.Circles)
					{
						if (circle != null)
						{
							double num4 = Math.Max(1.8, circle.R * UGqi9sLYrHC);
							if (string.IsNullOrEmpty(circle.Fill))
							{
								string text = circle.Layer ?? string.Empty;
								Pen pen = ((!circle.Symbol || (text.IndexOf("dim", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("text", StringComparison.OrdinalIgnoreCase) < 0)) ? MY7iMQ6mkSr(circle.Layer, circle.FYQsm1I9AK3, circle.Symbol) : PTDixZeiByH);
								drawingContext.DrawEllipse(brush, pen, ICCiMT4n7tQ(circle.CX, circle.CY), num4, num4);
							}
							else
							{
								Brush brush2 = w9HiMXanvfn(circle.Fill, circle.Layer, circle.Symbol, bool_9: true, brush) ?? d3lix8JQWoA;
								drawingContext.DrawEllipse(brush2, null, ICCiMT4n7tQ(circle.CX, circle.CY), num4, num4);
							}
						}
					}
				}
				if (scene.Leaders != null)
				{
					foreach (SceneLeader leader in scene.Leaders)
					{
						if (leader != null && leader.gY6smd5Z7uL != null && leader.gY6smd5Z7uL.Count >= 2)
						{
							prpiMOf4AmX(drawingContext, leader);
						}
					}
				}
				if (scene.Dims != null)
				{
					foreach (SceneDimension dim in scene.Dims)
					{
						if (dim != null)
						{
							JX0iMq7u1vA(drawingContext, dim, num);
						}
					}
				}
				if (scene.Texts != null)
				{
					foreach (SceneText text3 in scene.Texts)
					{
						if (text3 == null)
						{
							continue;
						}
						Brush brush_ = DOwix1t70ii;
						bool bool_9 = false;
						string text2 = text3.Layer ?? string.Empty;
						if (text2.IndexOf("Name", StringComparison.OrdinalIgnoreCase) < 0)
						{
							if (text2.IndexOf("dim", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								brush_ = uHDixq9R9Qq;
							}
						}
						else
						{
							brush_ = ((text3.Text != null && text3.Text.Length <= 3 && !text3.Underline) ? hIAix7IQ6T9 : dt7ixOeWse4);
							bool_9 = true;
						}
						h6aiMaP0sQF(drawingContext, U8miMg4LpbJ(text3.Text), text3.X, text3.Y, text3.Height, text3.Align, brush_, 0.0 - text3.omusmaMeFcL, text3.Underline, bool_9);
					}
				}
			}
			catch
			{
			}
		}
		((Freezable)drawingGroup).Freeze();
		return drawingGroup;
	}

	private void qaGiM7Zf396(DrawingContext drawingContext_0, ScenePolyline scenePolyline_0, Brush brush_27, Pen pen_34 = null)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		Pen pen = pen_34 ?? MY7iMQ6mkSr(scenePolyline_0.Layer, scenePolyline_0.JSxsmINC5fp, scenePolyline_0.Symbol);
		Brush brush = (scenePolyline_0.kjdsmf7ri0R ? w9HiMXanvfn(scenePolyline_0.Fill, scenePolyline_0.Layer, scenePolyline_0.Symbol, bool_9: true, brush_27) : null);
		Dictionary<int, double> dictionary = null;
		if (scenePolyline_0.PeIsmy7IOYS != null && scenePolyline_0.PeIsmy7IOYS.Count > 0)
		{
			dictionary = new Dictionary<int, double>();
			foreach (KeyValuePair<int, double> peIsmy7IOY in scenePolyline_0.PeIsmy7IOYS)
			{
				dictionary[peIsmy7IOY.Key] = peIsmy7IOY.Value;
			}
		}
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			int count = scenePolyline_0.gl8sm2foyLO.Count;
			int num = ((!scenePolyline_0.kjdsmf7ri0R) ? (count - 1) : count);
			Point val = scenePolyline_0.gl8sm2foyLO[0];
			double x = val.X;
			val = scenePolyline_0.gl8sm2foyLO[0];
			streamGeometryContext.BeginFigure(ICCiMT4n7tQ(x, val.Y), brush != null, scenePolyline_0.kjdsmf7ri0R);
			for (int i = 0; i < num; i++)
			{
				Point val2 = scenePolyline_0.gl8sm2foyLO[i];
				Point val3 = scenePolyline_0.gl8sm2foyLO[(i + 1) % count];
				Point point = ICCiMT4n7tQ(val3.X, val3.Y);
				double num2 = 0.0;
				if (dictionary != null && dictionary.TryGetValue(i, out var value) && Math.Abs(value) > 0.0001)
				{
					num2 = value;
				}
				if (Math.Abs(num2) > 0.0001)
				{
					double num3 = val3.X - val2.X;
					double num4 = val3.Y - val2.Y;
					double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
					if (num5 > 1E-06)
					{
						double num6 = Math.Abs(num2);
						double num7 = num5 * (1.0 + num2 * num2) / (4.0 * num6) * UGqi9sLYrHC;
						if (num7 > 0.001 && !double.IsNaN(num7) && !double.IsInfinity(num7))
						{
							bool isLargeArc = num6 > 1.0;
							SweepDirection sweepDirection = ((num2 <= 0.0) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
							streamGeometryContext.ArcTo(point, new Size(num7, num7), 0.0, isLargeArc, sweepDirection, isStroked: true, isSmoothJoin: false);
							continue;
						}
					}
				}
				if (i < count - 1)
				{
					streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
				}
			}
		}
		((Freezable)streamGeometry).Freeze();
		drawingContext_0.DrawGeometry(brush, pen, streamGeometry);
	}

	private void prpiMOf4AmX(DrawingContext drawingContext_0, SceneLeader sceneLeader_0)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		Pen pen = MY7iMQ6mkSr(sceneLeader_0.Layer, "SOLID", bool_8: true);
		Point val;
		for (int i = 0; i < sceneLeader_0.gY6smd5Z7uL.Count - 1; i++)
		{
			val = sceneLeader_0.gY6smd5Z7uL[i];
			double x = val.X;
			val = sceneLeader_0.gY6smd5Z7uL[i];
			Point point = ICCiMT4n7tQ(x, val.Y);
			val = sceneLeader_0.gY6smd5Z7uL[i + 1];
			double x2 = val.X;
			val = sceneLeader_0.gY6smd5Z7uL[i + 1];
			drawingContext_0.DrawLine(pen, point, ICCiMT4n7tQ(x2, val.Y));
		}
		if (string.IsNullOrEmpty(sceneLeader_0.zvmsmpKLeg6))
		{
			return;
		}
		val = sceneLeader_0.gY6smd5Z7uL[0];
		double x3 = val.X;
		val = sceneLeader_0.gY6smd5Z7uL[0];
		Point val2 = ICCiMT4n7tQ(x3, val.Y);
		val = sceneLeader_0.gY6smd5Z7uL[1];
		double x4 = val.X;
		val = sceneLeader_0.gY6smd5Z7uL[1];
		Point val3 = ICCiMT4n7tQ(x4, val.Y);
		double num = val2.X - val3.X;
		double num2 = val2.Y - val3.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (sceneLeader_0.zvmsmpKLeg6.IndexOf("_MT", StringComparison.OrdinalIgnoreCase) < 0 || !(num3 > 0.5))
		{
			if (sceneLeader_0.zvmsmpKLeg6.IndexOf("_T", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (sceneLeader_0.zvmsmpKLeg6.IndexOf("_R", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					double num4 = 2.6;
					drawingContext_0.DrawLine(pen, new Point(val2.X - num4, val2.Y + num4), new Point(val2.X + num4, val2.Y - num4));
				}
			}
			else
			{
				drawingContext_0.DrawEllipse(CanvasBgBrush, pen, val2, 2.2, 2.2);
			}
			return;
		}
		double num5 = num / num3;
		double num6 = num2 / num3;
		double num7 = 0.0 - num6;
		double num8 = num5;
		double num9 = Math.Min(6.0, Math.Max(3.0, num3 * 0.55));
		double num10 = num9 * 0.38;
		Point point2 = new Point(val2.X - num9 * num5 + num10 * num7, val2.Y - num9 * num6 + num10 * num8);
		Point point3 = new Point(val2.X - num9 * num5 - num10 * num7, val2.Y - num9 * num6 - num10 * num8);
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(val2, isFilled: true, isClosed: true);
			streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(point3, isStroked: true, isSmoothJoin: false);
		}
		((Freezable)streamGeometry).Freeze();
		drawingContext_0.DrawGeometry(pen.Brush, null, streamGeometry);
	}

	private void JX0iMq7u1vA(DrawingContext drawingContext_0, SceneDimension sceneDimension_0, double double_10)
	{
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		double num = 2.0 * double_10;
		double num2 = ((sceneDimension_0.XYSsmklBOOc <= 1E-06) ? 1.0 : sceneDimension_0.XYSsmklBOOc);
		double val = 2.6 * double_10;
		double num3 = 0.4 * double_10;
		double num4 = 0.8 * double_10;
		double num5 = Math.Max(2.8, Math.Min(5.2, 0.9 * double_10 * UGqi9sLYrHC));
		double num9;
		double num10;
		double num11;
		double num12;
		double num13;
		double num14;
		string string_;
		double num19;
		int num20;
		double num21;
		if (string.Equals(sceneDimension_0.Orientation, "A", StringComparison.OrdinalIgnoreCase))
		{
			double num6 = sceneDimension_0.X2 - sceneDimension_0.X1;
			double num7 = sceneDimension_0.Y2 - sceneDimension_0.Y1;
			double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
			if (!(num8 >= 0.001))
			{
				return;
			}
			num9 = (0.0 - num7) / num8;
			num10 = num6 / num8;
			num11 = sceneDimension_0.X1 + num9 * sceneDimension_0.N0AsmoeEyRh;
			num12 = sceneDimension_0.Y1 + num10 * sceneDimension_0.N0AsmoeEyRh;
			num13 = sceneDimension_0.X2 + num9 * sceneDimension_0.N0AsmoeEyRh;
			num14 = sceneDimension_0.Y2 + num10 * sceneDimension_0.N0AsmoeEyRh;
			double num15 = Math.Abs(sceneDimension_0.N0AsmoeEyRh);
			double num16 = ((num15 <= num3) ? Math.Min(val, num15) : Math.Min(val, num15 - num3));
			double num17 = ((sceneDimension_0.N0AsmoeEyRh < 0.0) ? num9 : (0.0 - num9));
			double num18 = ((sceneDimension_0.N0AsmoeEyRh < 0.0) ? num10 : (0.0 - num10));
			Point point = ICCiMT4n7tQ(num11, num12);
			Point point2 = ICCiMT4n7tQ(num13, num14);
			Point point3 = ICCiMT4n7tQ(num11 + num17 * num16, num12 + num18 * num16);
			Point point4 = ICCiMT4n7tQ(num11 - num17 * num4, num12 - num18 * num4);
			Point point5 = ICCiMT4n7tQ(num13 + num17 * num16, num14 + num18 * num16);
			Point point6 = ICCiMT4n7tQ(num13 - num17 * num4, num14 - num18 * num4);
			drawingContext_0.DrawLine(cBVixD2HaKx, point3, point4);
			drawingContext_0.DrawLine(cBVixD2HaKx, point5, point6);
			drawingContext_0.DrawLine(cBVixD2HaKx, point, point2);
			drawingContext_0.DrawLine(pW7ixb1rx4x, new Point(point.X - num5, point.Y + num5), new Point(point.X + num5, point.Y - num5));
			drawingContext_0.DrawLine(pW7ixb1rx4x, new Point(point2.X - num5, point2.Y + num5), new Point(point2.X + num5, point2.Y - num5));
			string_ = ((!string.IsNullOrWhiteSpace(sceneDimension_0.Text)) ? U8miMg4LpbJ(sceneDimension_0.Text) : Math.Round(num8 * num2).ToString("0", CultureInfo.InvariantCulture));
			num19 = Math.Atan2(num7, num6) * 180.0 / Math.PI;
			if (!(num19 <= 90.0))
			{
				num19 -= 180.0;
			}
			if (!(num19 >= -90.0))
			{
				num19 += 180.0;
			}
			if (!(num10 >= -0.001))
			{
				num20 = 1;
				goto IL_0320;
			}
			if (Math.Abs(num10) <= 0.001)
			{
				num20 = ((num9 > 0.001) ? 1 : 0);
				if (num20 != 0)
				{
					goto IL_0320;
				}
			}
			else
			{
				num20 = 0;
			}
			num21 = num9;
			goto IL_0323;
		}
		bool flag;
		Point point7 = ((!(flag = string.Equals(sceneDimension_0.Orientation, "V", StringComparison.OrdinalIgnoreCase))) ? ICCiMT4n7tQ(sceneDimension_0.X1, sceneDimension_0.N0AsmoeEyRh) : ICCiMT4n7tQ(sceneDimension_0.N0AsmoeEyRh, sceneDimension_0.Y1));
		Point point8 = ((!flag) ? ICCiMT4n7tQ(sceneDimension_0.X2, sceneDimension_0.N0AsmoeEyRh) : ICCiMT4n7tQ(sceneDimension_0.N0AsmoeEyRh, sceneDimension_0.Y2));
		double num22 = ((!flag) ? Math.Abs(sceneDimension_0.X2 - sceneDimension_0.X1) : Math.Abs(sceneDimension_0.Y2 - sceneDimension_0.Y1));
		double num23 = ((!flag) ? (sceneDimension_0.Y1 - sceneDimension_0.N0AsmoeEyRh) : (sceneDimension_0.X1 - sceneDimension_0.N0AsmoeEyRh));
		double num24 = ((!flag) ? (sceneDimension_0.Y2 - sceneDimension_0.N0AsmoeEyRh) : (sceneDimension_0.X2 - sceneDimension_0.N0AsmoeEyRh));
		double num25;
		if (Math.Abs(num23) <= 0.0001)
		{
			if (Math.Abs(num24) > 0.0001)
			{
				num25 = ((!(num24 >= 0.0)) ? (-1.0) : 1.0);
			}
			else
			{
				num25 = 1.0;
			}
		}
		else
		{
			num25 = ((num23 < 0.0) ? (-1.0) : 1.0);
		}
		double num26;
		if (Math.Abs(num24) <= 0.0001)
		{
			num26 = num25;
		}
		else
		{
			num26 = ((num24 < 0.0) ? (-1.0) : 1.0);
		}
		double num27 = Math.Abs(num23);
		double num28 = Math.Abs(num24);
		double num29 = ((num27 <= num3) ? Math.Min(val, num27) : Math.Min(val, num27 - num3));
		double num30 = ((num28 <= num3) ? Math.Min(val, num28) : Math.Min(val, num28 - num3));
		Point point9 = (flag ? ICCiMT4n7tQ(sceneDimension_0.N0AsmoeEyRh + num25 * num29, sceneDimension_0.Y1) : ICCiMT4n7tQ(sceneDimension_0.X1, sceneDimension_0.N0AsmoeEyRh + num25 * num29));
		Point point10 = ((!flag) ? ICCiMT4n7tQ(sceneDimension_0.X1, sceneDimension_0.N0AsmoeEyRh - num25 * num4) : ICCiMT4n7tQ(sceneDimension_0.N0AsmoeEyRh - num25 * num4, sceneDimension_0.Y1));
		Point point11 = (flag ? ICCiMT4n7tQ(sceneDimension_0.N0AsmoeEyRh + num26 * num30, sceneDimension_0.Y2) : ICCiMT4n7tQ(sceneDimension_0.X2, sceneDimension_0.N0AsmoeEyRh + num26 * num30));
		Point point12 = (flag ? ICCiMT4n7tQ(sceneDimension_0.N0AsmoeEyRh - num26 * num4, sceneDimension_0.Y2) : ICCiMT4n7tQ(sceneDimension_0.X2, sceneDimension_0.N0AsmoeEyRh - num26 * num4));
		drawingContext_0.DrawLine(cBVixD2HaKx, point9, point10);
		drawingContext_0.DrawLine(cBVixD2HaKx, point11, point12);
		drawingContext_0.DrawLine(cBVixD2HaKx, point7, point8);
		drawingContext_0.DrawLine(pW7ixb1rx4x, new Point(point7.X - num5, point7.Y + num5), new Point(point7.X + num5, point7.Y - num5));
		drawingContext_0.DrawLine(pW7ixb1rx4x, new Point(point8.X - num5, point8.Y + num5), new Point(point8.X + num5, point8.Y - num5));
		string string_2 = (string.IsNullOrWhiteSpace(sceneDimension_0.Text) ? Math.Round(num22 * num2).ToString("0", CultureInfo.InvariantCulture) : U8miMg4LpbJ(sceneDimension_0.Text));
		double double_11 = ((!flag) ? (0.5 * (sceneDimension_0.X1 + sceneDimension_0.X2)) : (sceneDimension_0.N0AsmoeEyRh - num * 0.72));
		double double_12 = ((!flag) ? (sceneDimension_0.N0AsmoeEyRh + num * 0.72) : (0.5 * (sceneDimension_0.Y1 + sceneDimension_0.Y2)));
		h6aiMaP0sQF(drawingContext_0, string_2, double_11, double_12, num, "CENTER", uHDixq9R9Qq, (!flag) ? 0.0 : (-90.0), bool_8: false, bool_9: false);
		return;
		IL_0323:
		double num31 = num21;
		double num32 = ((num20 != 0) ? (0.0 - num10) : num10);
		double double_13 = 0.5 * (num11 + num13) + num31 * (1.25 * double_10);
		double double_14 = 0.5 * (num12 + num14) + num32 * (1.25 * double_10);
		h6aiMaP0sQF(drawingContext_0, string_, double_13, double_14, num, "CENTER", uHDixq9R9Qq, 0.0 - num19, bool_8: false, bool_9: false);
		return;
		IL_0320:
		num21 = 0.0 - num9;
		goto IL_0323;
	}

	private static string U8miMg4LpbJ(string string_4)
	{
		if (string.IsNullOrEmpty(string_4))
		{
			return string.Empty;
		}
		return string_4.Replace("%%c", "Ø").Replace("%%C", "Ø").Replace("%%d", "°")
			.Replace("%%D", "°")
			.Replace("%%p", "±")
			.Replace("%%P", "±")
			.Replace("\\P", "\n");
	}

	private void h6aiMaP0sQF(DrawingContext drawingContext_0, string string_4, double double_10, double double_11, double double_12, string string_5, Brush brush_27, double double_13, bool bool_8, bool bool_9)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(string_4))
		{
			return;
		}
		double num = double_12 * UGqi9sLYrHC;
		if (num >= 2.2)
		{
			FormattedText formattedText = new FormattedText(string_4, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, bool_9 ? OLSi9aTfoQg : YWyi9gBvpWT, num, brush_27, knIi9OE5P2M);
			if (bool_8)
			{
				formattedText.SetTextDecorations(TextDecorations.Underline);
			}
			Point val = ICCiMT4n7tQ(double_10, double_11);
			double num2;
			if (string.Equals(string_5, "LEFT", StringComparison.OrdinalIgnoreCase))
			{
				num2 = 0.0;
			}
			else
			{
				num2 = ((!string.Equals(string_5, "RIGHT", StringComparison.OrdinalIgnoreCase)) ? (-0.5 * formattedText.Width) : (0.0 - formattedText.Width));
			}
			if (Math.Abs(double_13) <= 0.1)
			{
				drawingContext_0.DrawText(formattedText, new Point(val.X + num2, val.Y - 0.5 * formattedText.Height));
				return;
			}
			drawingContext_0.PushTransform(new RotateTransform(double_13, val.X, val.Y));
			drawingContext_0.DrawText(formattedText, new Point(val.X + num2, val.Y - 0.5 * formattedText.Height));
			drawingContext_0.Pop();
		}
	}

	private void j46iMKrbqY3(DrawingContext drawingContext_0)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		List<int[]> list = ((Jwai9nH0hgn != null && Jwai9nH0hgn.SourceModel != null) ? Jwai9nH0hgn.SourceModel.SingleStirrupPairs : null);
		if (Jwai9nH0hgn != null && Jwai9nH0hgn.BarDotHandles != null)
		{
			foreach (SectionBarDotHitTarget barDotHandle in Jwai9nH0hgn.BarDotHandles)
			{
				if (barDotHandle == null)
				{
					continue;
				}
				int num = SNHiMwUAN3n(barDotHandle.ColumnIndex);
				Point centerScene = barDotHandle.CenterScene;
				double x = centerScene.X;
				centerScene = barDotHandle.CenterScene;
				Point center = S(x, centerScene.Y);
				double num2 = Math.Max(4.0, barDotHandle.RadiusScene * UGqi9sLYrHC);
				bool flag = false;
				bool flag2 = false;
				if (list != null)
				{
					foreach (int[] item in list)
					{
						if (item == null || item.Length < 2)
						{
							continue;
						}
						if (item[0] != item[1])
						{
							if (item[0] == num || item[1] == num)
							{
								flag = true;
							}
						}
						else if (item[0] == num)
						{
							flag2 = true;
						}
					}
				}
				bool flag3 = utYi9ZHL827 == num;
				bool flag4 = P8hi9PTAcWS != null && P8hi9PTAcWS == barDotHandle;
				if (!flag3)
				{
					if (flag4)
					{
						drawingContext_0.DrawEllipse(null, m3gixfvLTtV, center, num2 + 3.5, num2 + 3.5);
					}
					else if (flag)
					{
						drawingContext_0.DrawEllipse(null, bBBixSRnAxs, center, num2 + 2.5, num2 + 2.5);
					}
					else if (!flag2)
					{
						drawingContext_0.DrawEllipse(null, PO6ixIVGYro, center, num2 + 1.8, num2 + 1.8);
					}
					else
					{
						drawingContext_0.DrawEllipse(null, YJvixySqPA4, center, num2 + 2.5, num2 + 2.5);
					}
				}
				else
				{
					drawingContext_0.DrawEllipse(G98ix4pnev5, m3gixfvLTtV, center, num2 + 1.5, num2 + 1.5);
					drawingContext_0.DrawEllipse(null, YJvixySqPA4, center, num2 + 4.5, num2 + 4.5);
				}
				double emSize = Math.Max(9.0, Math.Min(12.5, num2 * 1.65));
				FormattedText formattedText = new FormattedText((num + 1).ToString(CultureInfo.InvariantCulture), foreground: flag3 ? G98ix4pnev5 : ((!flag) ? caIixELbwrs : R9eixoGN6wD), culture: CultureInfo.InvariantCulture, flowDirection: FlowDirection.LeftToRight, typeface: uvbi9KbrbCw, emSize: emSize, pixelsPerDip: knIi9OE5P2M);
				double num3 = (barDotHandle.IsTopRow ? (center.Y - num2 - 2.0 - 0.5 * formattedText.Height) : (center.Y + num2 + 2.0 + 0.5 * formattedText.Height));
				double num4 = center.X - 0.5 * formattedText.Width;
				double num5 = num3 - 0.5 * formattedText.Height;
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(num4 - 2.5, num5 - 0.5, formattedText.Width + 5.0, formattedText.Height + 1.0), brush: DvQi9FWReDf, pen: null, radiusX: 2.5, radiusY: 2.5);
				drawingContext_0.DrawText(formattedText, new Point(num4, num5));
			}
		}
		string textToFormat;
		if (IsClosedStirrupPickType)
		{
			textToFormat = ((utYi9ZHL827 >= 0) ? $"Đã chọn cột {utYi9ZHL827 + 1} - Click chấm thép cột thứ 2" : "Chế độ Pick Đai kín: Click chấm thép cột thứ 1");
		}
		else
		{
			textToFormat = "Chế độ Pick Đai C: Click chấm thép để bật/tắt đai C";
		}
		FormattedText formattedText2 = new FormattedText(textToFormat, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, uvbi9KbrbCw, 11.5, (utYi9ZHL827 < 0) ? caIixELbwrs : G98ix4pnev5, knIi9OE5P2M);
		Rect rectangle = new Rect(10.0, 10.0, formattedText2.Width + 16.0, formattedText2.Height + 8.0);
		Pen pen = ((utYi9ZHL827 < 0) ? m3gixfvLTtV : YJvixySqPA4);
		drawingContext_0.DrawRoundedRectangle(uRxi9AtWFGc, pen, rectangle, 4.0, 4.0);
		drawingContext_0.DrawText(formattedText2, new Point(18.0, 14.0));
	}

	static MongBangDetailCanvas()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		OoiiMkNJ6sb = DependencyProperty.Register("IsPickStirrupMode", typeof(bool), typeof(MongBangDetailCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender, VG7iMlfcUOx));
		JNRiMAFbZv2 = DependencyProperty.Register("IsClosedStirrupPickType", typeof(bool), typeof(MongBangDetailCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender, VG7iMlfcUOx));
		hWBiMFGkQbk = DependencyProperty.Register("IsPickTitleBlockRegionMode", typeof(bool), typeof(MongBangDetailCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender, F54iMC55Upw));
		YWyi9gBvpWT = new Typeface(new FontFamily("Segoe UI, Arial"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		OLSi9aTfoQg = new Typeface(new FontFamily("Segoe UI, Arial"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		uvbi9KbrbCw = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
		uGUi9EP6Xbs = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		CanvasBgBrush = oPUiMUsNPei(Color.FromRgb(24, 27, 32));
		gAWi9408tMW = oPUiMUsNPei(Color.FromRgb(26, 29, 36));
		xOYi9o8dbhJ = oPUiMUsNPei(Color.FromRgb(36, 42, 48));
		uOyi9kXFB2e = oPUiMUsNPei(Color.FromRgb(28, 33, 40));
		uRxi9AtWFGc = oPUiMUsNPei(Color.FromArgb(216, 20, 21, 27));
		DvQi9FWReDf = oPUiMUsNPei(Color.FromArgb(208, 20, 21, 27));
		Oyui9YqXjtF = oPUiMUsNPei(Color.FromArgb(230, 20, 23, 29));
		H8Si9dQE3Cc = oPUiMUsNPei(Color.FromArgb(215, 26, 31, 38));
		I6xi9pLEI8h = oPUiMUsNPei(Color.FromArgb(26, 56, 189, 248));
		JQsi9tZNKO5 = oPUiMUsNPei(Color.FromArgb(16, 56, 189, 248));
		fs7i9zStCNr = oPUiMUsNPei(Color.FromArgb(40, 56, 189, 248));
		CCsixVbByN4 = oPUiMUsNPei(Color.FromArgb(40, byte.MaxValue, 209, 102));
		aAcixnj2hMu = oPUiMUsNPei(Color.FromArgb(42, 34, 197, 94));
		PigixsrFwqy = oPUiMUsNPei(Color.FromArgb(18, 56, 189, 248));
		hQgixH9a00Q = oPUiMUsNPei(Color.FromRgb(byte.MaxValue, 209, 102));
		IWSixU40KlK = oPUiMUsNPei(Color.FromRgb(226, 232, 240));
		w6SixLWZxTP = Cl3iMHsU7yr(Color.FromRgb(34, 197, 94), 1.6, new double[2] { 6.0, 3.0 });
		kgeixCo1Hx2 = Cl3iMHsU7yr(Color.FromRgb(56, 189, 248), 1.25, new double[2] { 5.0, 3.0 });
		GHbixiMZ0Eh = Cl3iMHsU7yr(Color.FromRgb(byte.MaxValue, 209, 102), 1.8);
		wbHixemVVhn = Cl3iMHsU7yr(Color.FromArgb(102, byte.MaxValue, 209, 102), 0.85, new double[2] { 4.0, 4.0 });
		MOvixl1jT0P = Cl3iMHsU7yr(Color.FromArgb(70, 49, 57, 66), 0.7);
		eRkixMbtmpj = Cl3iMHsU7yr(Color.FromRgb(71, 85, 105), 1.1);
		UG1ix9ZBId0 = Cl3iMHsU7yr(Color.FromRgb(137, 148, 163), 1.35);
		v9Oixxy3d8D = Cl3iMHsU7yr(Color.FromRgb(117, 130, 146), 0.9, new double[2] { 4.0, 3.0 });
		DKTixmBhRXk = Cl3iMHsU7yr(Color.FromRgb(163, 177, 194), 0.9);
		VpNixjGYUhY = Cl3iMHsU7yr(Color.FromRgb(110, 123, 139), 0.9);
		FmQixN5mhOd = Cl3iMHsU7yr(Color.FromRgb(70, 80, 94), 0.75);
		QWHixccQu7x = Op7iMLJD6xo();
		ir6ixTlJvNs = Cl3iMHsU7yr(Color.FromArgb(200, 100, 116, 139), 0.8, new double[4] { 8.0, 3.0, 2.0, 3.0 });
		JjAix3d0bb3 = Cl3iMHsU7yr(Color.FromRgb(137, 148, 163), 1.25);
		PTDixZeiByH = Cl3iMHsU7yr(Color.FromRgb(147, 161, 178), 1.0);
		abGixP76UtP = Cl3iMHsU7yr(Color.FromRgb(240, 98, 92), 2.0);
		U1rixRd24fX = Cl3iMHsU7yr(Color.FromRgb(76, 201, 122), 1.15);
		IfLixJPPqMr = Cl3iMHsU7yr(Color.FromRgb(90, 162, byte.MaxValue), 1.45);
		cBVixD2HaKx = Cl3iMHsU7yr(Color.FromRgb(184, 197, 213), 0.85);
		pW7ixb1rx4x = Cl3iMHsU7yr(Color.FromRgb(184, 197, 213), 1.25);
		oH4ixvwoxix = Cl3iMHsU7yr(Color.FromRgb(124, 196, 250), 1.3);
		jN2ixBLloSi = Cl3iMHsU7yr(Color.FromRgb(56, 189, 248), 1.2, new double[2] { 4.0, 3.0 });
		TfEixGIrN2g = Cl3iMHsU7yr(Color.FromArgb(180, 56, 189, 248), 1.25, new double[2] { 5.0, 3.0 });
		vUIixh3FyPs = Cl3iMHsU7yr(Color.FromRgb(byte.MaxValue, 209, 102), 2.8);
		nNnixwTIGP7 = Cl3iMHsU7yr(Color.FromRgb(byte.MaxValue, 209, 102), 1.6);
		G0jixQxIYX9 = Cl3iMHsU7yr(Color.FromRgb(56, 189, 248), 3.0);
		xM0ix6CR4Vp = Cl3iMHsU7yr(Color.FromRgb(56, 189, 248), 1.75);
		jndixrMGaFa = Cl3iMHsU7yr(Color.FromRgb(250, 204, 21), 1.4, new double[2] { 5.0, 3.0 });
		R2LixXRWXYh = Cl3iMHsU7yr(Color.FromRgb(250, 204, 21), 2.0);
		tLeix0JeHwt = Cl3iMHsU7yr(Color.FromRgb(56, 189, 248), 1.15);
		gaHix2BbKj9 = Cl3iMHsU7yr(Color.FromRgb(65, 73, 82), 1.0);
		m3gixfvLTtV = Cl3iMHsU7yr(Color.FromRgb(56, 189, 248), 1.6);
		PO6ixIVGYro = Cl3iMHsU7yr(Color.FromArgb(136, 56, 189, 248), 1.0);
		YJvixySqPA4 = Cl3iMHsU7yr(Color.FromRgb(251, 146, 60), 2.1);
		bBBixSRnAxs = Cl3iMHsU7yr(Color.FromRgb(250, 204, 21), 1.45);
		RAiixWjm3lA = Cl3iMHsU7yr(Color.FromRgb(56, 189, 248), 1.35, new double[2] { 5.0, 3.0 });
		d3lix8JQWoA = oPUiMUsNPei(Color.FromRgb(240, 98, 92));
		pPPix5Y7uRe = oPUiMUsNPei(Color.FromRgb(76, 201, 122));
		jTNixuIDTJ1 = oPUiMUsNPei(Color.FromRgb(90, 162, byte.MaxValue));
		DOwix1t70ii = oPUiMUsNPei(Color.FromRgb(221, 227, 235));
		hIAix7IQ6T9 = oPUiMUsNPei(Color.FromRgb(221, 227, 235));
		dt7ixOeWse4 = oPUiMUsNPei(Color.FromRgb(124, 196, 250));
		uHDixq9R9Qq = oPUiMUsNPei(Color.FromRgb(184, 197, 213));
		UwWixgTvEa6 = oPUiMUsNPei(Color.FromRgb(byte.MaxValue, 209, 102));
		K3Aixa9E6BE = oPUiMUsNPei(Color.FromRgb(56, 189, 248));
		GfVixKcUCaj = oPUiMUsNPei(Color.FromRgb(250, 204, 21));
		caIixELbwrs = oPUiMUsNPei(Color.FromRgb(56, 189, 248));
		G98ix4pnev5 = oPUiMUsNPei(Color.FromRgb(251, 146, 60));
		R9eixoGN6wD = oPUiMUsNPei(Color.FromRgb(250, 204, 21));
	}

	[CompilerGenerated]
	private void YebiMEV89Rr(object sender, RoutedEventArgs e)
	{
		try
		{
			knIi9OE5P2M = VisualTreeHelper.GetDpi(this).PixelsPerDip;
		}
		catch
		{
			knIi9OE5P2M = 1.0;
		}
		if (oSHi9LKmM8A && Jwai9nH0hgn != null && !(ActualWidth < 20.0) && ActualHeight >= 20.0)
		{
			oSHi9LKmM8A = false;
			Ql7iMxKP1Aa();
		}
	}

	[CompilerGenerated]
	private void h4ViM4Xi0cs(object sender, SizeChangedEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (Jwai9nH0hgn != null)
		{
			if (!oSHi9LKmM8A)
			{
				Size previousSize = e.PreviousSize;
				if (previousSize.Width >= 10.0)
				{
					previousSize = e.PreviousSize;
					if (previousSize.Height >= 10.0)
					{
						goto IL_0051;
					}
				}
			}
			oSHi9LKmM8A = false;
			Ql7iMxKP1Aa();
		}
		goto IL_0051;
		IL_0051:
		InvalidateVisual();
	}

	internal static bool ocYtPOwz9JkiveuT1nwm()
	{
		return dAAcEdwzMbX1GCGfA1lW == null;
	}
}
