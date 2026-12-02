using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.SteelStair.Drawing;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

using Drawing = System.Windows.Media.Drawing;

public sealed class StairDrawingCanvas : FrameworkElement
{
	private sealed class uReX9lJm0OHl8nZ88ym2 : IEquatable<uReX9lJm0OHl8nZ88ym2>
	{
		public string Layer;

		public string IwIJm2VBvfq;

		internal static object cXA7LI2azdt5nWO57sbZ;

		public bool Equals(uReX9lJm0OHl8nZ88ym2 other)
		{
			if (other == null || !(Layer == other.Layer))
			{
				return false;
			}
			return IwIJm2VBvfq == other.IwIJm2VBvfq;
		}

		public override bool Equals(object obj)
		{
			return Equals(obj as uReX9lJm0OHl8nZ88ym2);
		}

		public override int GetHashCode()
		{
			return ((Layer ?? string.Empty) + "|" + (IwIJm2VBvfq ?? string.Empty)).GetHashCode();
		}

		internal static bool Pnr2mv2KVjw7d7NAfdV9()
		{
			return cXA7LI2azdt5nWO57sbZ == null;
		}
	}

	private sealed class SnapGrid
	{
		private readonly Dictionary<long, List<Point>> RSKJmyOHH6b = new Dictionary<long, List<Point>>();

		private double IG5JmSpY9w8 = 1.0;

		internal static object XrbOqo2KsNai6Kx5WpSf;

		public static SnapGrid dLmJmfFAxp2(DrawingScene drawingScene_0, Rect rect_0)
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			SnapGrid snapGrid = new SnapGrid();
			if (drawingScene_0 != null && !rect_0.IsEmpty)
			{
				snapGrid.IG5JmSpY9w8 = Math.Max(1.0, Math.Max(rect_0.Width, rect_0.Height) / 300.0);
				foreach (SceneLine line in drawingScene_0.Lines)
				{
					if (!uEEJmIk5Xhb(line.Layer))
					{
						snapGrid.Add(new Point(line.X1, line.Y1));
						snapGrid.Add(new Point(line.X2, line.Y2));
						snapGrid.Add(new Point((line.X1 + line.X2) / 2.0, (line.Y1 + line.Y2) / 2.0));
					}
				}
				foreach (ScenePolyline poly in drawingScene_0.Polys)
				{
					if (uEEJmIk5Xhb(poly.Layer) || poly.Symbol)
					{
						continue;
					}
					foreach (Point item in poly.gl8sm2foyLO)
					{
						snapGrid.Add(item);
					}
				}
				{
					foreach (SceneCircle circle in drawingScene_0.Circles)
					{
						if (!circle.Symbol)
						{
							snapGrid.Add(new Point(circle.CX, circle.CY));
						}
					}
					return snapGrid;
				}
			}
			return snapGrid;
		}

		private static bool uEEJmIk5Xhb(object object_1)
		{
			return ((string)(object_1 ?? string.Empty)).IndexOf("hatch", StringComparison.OrdinalIgnoreCase) >= 0;
		}

		private static long Key(long ix, long iy)
		{
			return (ix << 32) ^ (iy & 0xFFFFFFFFL);
		}

		private void Add(Point p)
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			long key = Key((long)Math.Floor(p.X / IG5JmSpY9w8), (long)Math.Floor(p.Y / IG5JmSpY9w8));
			if (!RSKJmyOHH6b.TryGetValue(key, out var value))
			{
				value = new List<Point>();
				RSKJmyOHH6b[key] = value;
			}
			value.Add(p);
		}

		public System.Windows.Point? Nearest(Point s, double radius)
		{
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			long num = (long)Math.Floor((s.X - radius) / IG5JmSpY9w8);
			long num2 = (long)Math.Floor((s.X + radius) / IG5JmSpY9w8);
			long num3 = (long)Math.Floor((s.Y - radius) / IG5JmSpY9w8);
			long num4 = (long)Math.Floor((s.Y + radius) / IG5JmSpY9w8);
			if ((num2 - num + 1L) * (num4 - num3 + 1L) <= 4000L)
			{
				System.Windows.Point? result = null;
				double num5 = radius * radius;
				for (long num6 = num; num6 <= num2; num6++)
				{
					for (long num7 = num3; num7 <= num4; num7++)
					{
						if (!RSKJmyOHH6b.TryGetValue(Key(num6, num7), out var value))
						{
							continue;
						}
						foreach (Point item in value)
						{
							Point current = item;
							double num8 = (current.X - s.X) * (current.X - s.X) + (current.Y - s.Y) * (current.Y - s.Y);
							if (num8 <= num5)
							{
								num5 = num8;
								result = current;
							}
						}
					}
				}
				return result;
			}
			return null;
		}

		internal static bool sTwctS2KHQCKlEjp9ORc()
		{
			return XrbOqo2KsNai6Kx5WpSf == null;
		}
	}

	private object deDeKg8kDvd;

	private Rect QWPeKaxpv0e = Rect.Empty;

	private double TFBeKKjLI6E = 1.0;

	private Point gKieKEEaLcY;

	private bool SuoeK4R56iq;

	private bool jdXeKowLMA7;

	private Point jW1eKkDMyYx;

	private string pwMeKAYB460 = "Chưa có bản vẽ";

	private static readonly Typeface Font;

	private StairDrawingView RiheKFNrId2;

	private StairCanvasTool WXmeKYDiXRl;

	private StairAnnotation B3meKdJ65sK;

	private StairAnnotation EuSeKpL1dU1;

	private string xUkeKttHMje;

	private StairAnnotation XnheKzXCtU7;

	private bool pKgeEVHNcsC;

	private Point LwIeEnr0A26;

	private Vector XxReEsbBgu4;

	private Point GsDeEHyAJyt;

	private MouseButton ohJeEUp1dqv;

	private bool h1feELYVreO;

	private readonly List<Point> I6FeECAbsQR = new List<Point>();

	private System.Windows.Point? XQeeEiHBoLl;

	private Point mMseEerZRmF;

	private System.Windows.Rect? qFyeElbJdV6;

	private SnapGrid BHceEMmpL17;

	private StairPartHitRegion Q9KeE9EhZGU;

	private StairPartHitRegion XQAeExwnBKe;

	private static string viMeEmMtoNR;

	[CompilerGenerated]
	private bool zuDeEjcPf7S;

	[CompilerGenerated]
	private bool Be4eENrfCAg = true;

	[CompilerGenerated]
	private Func<string, StairViewEdit> Vu2eEcvudti;

	[CompilerGenerated]
	private Func<StairDrawingView, double, string> Ru8eETpv6kv;

	[CompilerGenerated]
	private EventHandler<StairViewEditRequestedEventArgs> VIAeE3DOMw6;

	[CompilerGenerated]
	private EventHandler N2BeEZOXiNN;

	[CompilerGenerated]
	private EventHandler uhueEPfwoIy;

	[CompilerGenerated]
	private EventHandler Sh9eERo1omi;

	[CompilerGenerated]
	private EventHandler f9xeEJBKQqt;

	[CompilerGenerated]
	private Func<StairViewKind, IEnumerable<string>> OdweED1TwMh;

	private static readonly Pen NseeEbeWklM;

	private static readonly Pen moSeEvhYZmV;

	private static readonly Pen bRoeEBq29Bo;

	private static readonly Pen E8jeEGimQod;

	private static readonly Pen cxDeEhEYxZ0;

	private static readonly Pen yO6eEwKuRcg;

	private static readonly Brush F8eeEQyGu3t;

	private static readonly Brush ixPeE65QwJH;

	private static readonly Brush pcAeErJB9nv;

	private static object RxxxTrQZkOJyRnt5gDkJ;

	public string EmptyText
	{
		get
		{
			return pwMeKAYB460;
		}
		set
		{
			pwMeKAYB460 = value ?? string.Empty;
			InvalidateVisual();
		}
	}

	public bool EditingEnabled
	{
		[CompilerGenerated]
		get
		{
			return zuDeEjcPf7S;
		}
		[CompilerGenerated]
		set
		{
			zuDeEjcPf7S = value;
		}
	}

	public bool SnapEnabled
	{
		[CompilerGenerated]
		get
		{
			return Be4eENrfCAg;
		}
		[CompilerGenerated]
		set
		{
			Be4eENrfCAg = value;
		}
	}

	public StairDrawingView View => RiheKFNrId2;

	public Func<string, StairViewEdit> EditProvider
	{
		[CompilerGenerated]
		get
		{
			return Vu2eEcvudti;
		}
		[CompilerGenerated]
		set
		{
			Vu2eEcvudti = value;
		}
	}

	public Func<StairDrawingView, double, string> LevelTextProvider
	{
		[CompilerGenerated]
		get
		{
			return Ru8eETpv6kv;
		}
		[CompilerGenerated]
		set
		{
			Ru8eETpv6kv = value;
		}
	}

	public Func<StairViewKind, IEnumerable<string>> KeysOfKind
	{
		[CompilerGenerated]
		get
		{
			return OdweED1TwMh;
		}
		[CompilerGenerated]
		set
		{
			OdweED1TwMh = value;
		}
	}

	public bool IsSectionView
	{
		get
		{
			if (RiheKFNrId2 == null)
			{
				return false;
			}
			if (RiheKFNrId2.Kind != StairViewKind.FlightSection)
			{
				return RiheKFNrId2.Kind == StairViewKind.CrossSection;
			}
			return true;
		}
	}

	public StairCanvasTool Tool
	{
		get
		{
			return WXmeKYDiXRl;
		}
		set
		{
			if (WXmeKYDiXRl != value)
			{
				WXmeKYDiXRl = value;
				I6FeECAbsQR.Clear();
				XQeeEiHBoLl = null;
				B3meKdJ65sK = null;
				Q9KeE9EhZGU = null;
				XQAeExwnBKe = null;
				Cursor = ((value != StairCanvasTool.Select) ? Cursors.Cross : Cursors.Hand);
				Sh9eERo1omi?.Invoke(this, EventArgs.Empty);
				InvalidateVisual();
			}
		}
	}

	public event EventHandler<StairViewEditRequestedEventArgs> EditRequested
	{
		[CompilerGenerated]
		add
		{
			EventHandler<StairViewEditRequestedEventArgs> eventHandler = VIAeE3DOMw6;
			EventHandler<StairViewEditRequestedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<StairViewEditRequestedEventArgs> value2 = (EventHandler<StairViewEditRequestedEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref VIAeE3DOMw6, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<StairViewEditRequestedEventArgs> eventHandler = VIAeE3DOMw6;
			EventHandler<StairViewEditRequestedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<StairViewEditRequestedEventArgs> value2 = (EventHandler<StairViewEditRequestedEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref VIAeE3DOMw6, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler UndoRequested
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = N2BeEZOXiNN;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref N2BeEZOXiNN, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = N2BeEZOXiNN;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref N2BeEZOXiNN, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler RedoRequested
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = uhueEPfwoIy;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref uhueEPfwoIy, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = uhueEPfwoIy;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref uhueEPfwoIy, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler ToolChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = Sh9eERo1omi;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Sh9eERo1omi, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = Sh9eERo1omi;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Sh9eERo1omi, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler ViewChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = f9xeEJBKQqt;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref f9xeEJBKQqt, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = f9xeEJBKQqt;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref f9xeEJBKQqt, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public StairDrawingCanvas()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Focusable = true;
		ClipToBounds = true;
		Cursor = Cursors.Hand;
	}

	public void VveeaaFmMIr(DrawingScene drawingScene_0, Rect rect_1, double double_1, System.Windows.Rect? nullable_2 = null, string string_2 = null, double double_2 = 1.0, bool bool_6 = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (drawingScene_0 == null || rect_1.IsEmpty)
		{
			deDeKg8kDvd = null;
			QWPeKaxpv0e = Rect.Empty;
			InvalidateVisual();
			return;
		}
		Rect qWPeKaxpv0e = QWPeKaxpv0e;
		Rect val = nullable_2 ?? LACeaFoHakI(rect_1, 12.0 * Math.Max(1E-06, double_1));
		deDeKg8kDvd = AQqeaYkZT3d(drawingScene_0, double_1, nullable_2, string_2, double_2, val);
		QWPeKaxpv0e = val;
		bool flag = !qWPeKaxpv0e.IsEmpty && Math.Abs(qWPeKaxpv0e.Width - QWPeKaxpv0e.Width) <= 0.001 && Math.Abs(qWPeKaxpv0e.Height - QWPeKaxpv0e.Height) <= 0.001;
		bool flag2 = jdXeKowLMA7 && !qWPeKaxpv0e.IsEmpty;
		jdXeKowLMA7 = false;
		if (!bool_6 || !(flag | flag2))
		{
			VXweaKru3JH();
		}
		else
		{
			InvalidateVisual();
		}
	}

	public void VXweaKru3JH()
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		if (QWPeKaxpv0e.IsEmpty || !(ActualWidth >= 2.0) || ActualHeight < 2.0)
		{
			InvalidateVisual();
			return;
		}
		TFBeKKjLI6E = Math.Min(ActualWidth / (QWPeKaxpv0e.Width * 1.08), ActualHeight / (QWPeKaxpv0e.Height * 1.08));
		if (double.IsInfinity(TFBeKKjLI6E) || double.IsNaN(TFBeKKjLI6E) || TFBeKKjLI6E <= 0.0)
		{
			TFBeKKjLI6E = 1.0;
		}
		gKieKEEaLcY = new Point(QWPeKaxpv0e.Left + QWPeKaxpv0e.Width / 2.0, QWPeKaxpv0e.Top + QWPeKaxpv0e.Height / 2.0);
		InvalidateVisual();
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo info)
	{
		base.OnRenderSizeChanged(info);
		VXweaKru3JH();
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(43, 46, 54)), null, new Rect(0.0, 0.0, ActualWidth, ActualHeight));
		if (deDeKg8kDvd == null)
		{
			FormattedText formattedText = new FormattedText(pwMeKAYB460, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, Font, 13.0, Brushes.Gainsboro, 1.0);
			dc.DrawText(formattedText, new Point((ActualWidth - formattedText.Width) / 2.0, (ActualHeight - formattedText.Height) / 2.0));
			return;
		}
		Matrix matrix = default;
		matrix.Translate(0.0 - gKieKEEaLcY.X, 0.0 - gKieKEEaLcY.Y);
		matrix.Scale(TFBeKKjLI6E, 0.0 - TFBeKKjLI6E);
		matrix.Translate(ActualWidth / 2.0, ActualHeight / 2.0);
		dc.PushTransform(new MatrixTransform(matrix));
		dc.DrawDrawing((Drawing)deDeKg8kDvd);
		dc.Pop();
		uA0eKG2pC4O(dc);
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseWheel(e);
		if (deDeKg8kDvd != null)
		{
			Point position = e.GetPosition(this);
			Point val = PH3eaEcIHCl(position);
			TFBeKKjLI6E *= ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
			Point val2 = PH3eaEcIHCl(position);
			gKieKEEaLcY = new Point(gKieKEEaLcY.X + val.X - val2.X, gKieKEEaLcY.Y + val.Y - val2.Y);
			InvalidateVisual();
			e.Handled = true;
		}
	}

	private Point PH3eaEcIHCl(Point point_5)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		return new Point(gKieKEEaLcY.X + (point_5.X - ActualWidth / 2.0) / TFBeKKjLI6E, gKieKEEaLcY.Y - (point_5.Y - ActualHeight / 2.0) / TFBeKKjLI6E);
	}

	private Point tiCea4okhdv(Point point_5)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		return new Point((point_5.X - gKieKEEaLcY.X) * TFBeKKjLI6E + ActualWidth / 2.0, (0.0 - (point_5.Y - gKieKEEaLcY.Y)) * TFBeKKjLI6E + ActualHeight / 2.0);
	}

	private static Color fmEeaoaFg2L(object object_2)
	{
		string text = ((string)(object_2 ?? string.Empty)).ToLowerInvariant();
		if (!text.Contains("khuat"))
		{
			if (!text.Contains("grid"))
			{
				if (!text.Contains("dim"))
				{
					if (!text.Contains("link"))
					{
						if (text.Contains("manh") || text.Contains("hatch"))
						{
							return Color.FromRgb(112, 112, 112);
						}
						if (!text.Contains("khung"))
						{
							if (text.Contains("name") || text.Contains("text"))
							{
								return Colors.Black;
							}
							return Color.FromRgb(11, 58, 110);
						}
						return Colors.Black;
					}
					return Color.FromRgb(160, 80, 168);
				}
				return Color.FromRgb(31, 154, 106);
			}
			return Color.FromRgb(200, 48, 48);
		}
		return Color.FromRgb(128, 128, 128);
	}

	private static double MHneakUjiFo(object object_2)
	{
		string text = ((string)(object_2 ?? string.Empty)).ToLowerInvariant();
		if (text.Contains("khung"))
		{
			return 0.5;
		}
		if (!text.Contains("thay"))
		{
			return 0.15;
		}
		return 0.3;
	}

	private static Pen zd5eaAelwRb(object object_2, string string_2, double double_1)
	{
		Pen pen = new Pen(new SolidColorBrush(fmEeaoaFg2L(object_2)), Math.Max(0.05, MHneakUjiFo(object_2)) * double_1)
		{
			StartLineCap = PenLineCap.Flat,
			EndLineCap = PenLineCap.Flat,
			LineJoin = PenLineJoin.Miter
		};
		bool num = ((string)(object_2 ?? string.Empty)).ToLowerInvariant().Contains("khuat") || string_2 == "DASHED" || string_2 == "HIDDEN";
		bool flag = string_2 == "CENTER" || ((string)(object_2 ?? string.Empty)).ToLowerInvariant().Contains("grid");
		double thickness = pen.Thickness;
		if (!num)
		{
			if (flag)
			{
				pen.DashStyle = new DashStyle(new double[4]
				{
					6.0 * double_1 / thickness,
					1.0 * double_1 / thickness,
					1.0 * double_1 / thickness,
					1.0 * double_1 / thickness
				}, 0.0);
			}
		}
		else
		{
			pen.DashStyle = new DashStyle(new double[2]
			{
				2.0 * double_1 / thickness,
				1.0 * double_1 / thickness
			}, 0.0);
		}
		((Freezable)pen).Freeze();
		return pen;
	}

	private static Rect LACeaFoHakI(Rect rect_1, double double_1)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		rect_1.Inflate(double_1, double_1);
		return rect_1;
	}

	private static DrawingGroup AQqeaYkZT3d(DrawingScene drawingScene_0, double double_1, System.Windows.Rect? nullable_2, string string_2, double double_2, Rect rect_1)
	{
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		double double_3 = Math.Max(1E-06, double_1);
		DrawingGroup drawingGroup = new DrawingGroup();
		using (DrawingContext drawingContext = drawingGroup.Open())
		{
			if (!nullable_2.HasValue)
			{
				drawingContext.DrawRectangle(Brushes.White, null, rect_1);
			}
			else
			{
				G7Geapj4D5o(drawingContext, nullable_2.Value, string_2, double_2);
			}
			Dictionary<uReX9lJm0OHl8nZ88ym2, StreamGeometry> eOIJjuTH5kK = new Dictionary<uReX9lJm0OHl8nZ88ym2, StreamGeometry>();
			Dictionary<uReX9lJm0OHl8nZ88ym2, StreamGeometryContext> deyJj5YWDfi = new Dictionary<uReX9lJm0OHl8nZ88ym2, StreamGeometryContext>();
			foreach (ScenePolyline item in drawingScene_0.Polys.Where((ScenePolyline p) => p.kjdsmf7ri0R && !string.IsNullOrEmpty(p.Fill) && p.gl8sm2foyLO.Count >= 3))
			{
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(item.gl8sm2foyLO[0], isFilled: true, isClosed: true);
					streamGeometryContext.PolyLineTo(item.gl8sm2foyLO.Skip(1).ToList(), isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry).Freeze();
				Brush brush = RUpeadmK3ek(item.Fill);
				drawingContext.DrawGeometry(brush, null, streamGeometry);
			}
			foreach (ScenePolyline poly in drawingScene_0.Polys)
			{
				if (poly.gl8sm2foyLO.Count >= 2)
				{
					StreamGeometryContext streamGeometryContext2 = VLqeK0bgcQa(poly.Layer, poly.JSxsmINC5fp);
					streamGeometryContext2.BeginFigure(poly.gl8sm2foyLO[0], isFilled: false, poly.kjdsmf7ri0R);
					streamGeometryContext2.PolyLineTo(poly.gl8sm2foyLO.Skip(1).ToList(), isStroked: true, isSmoothJoin: false);
				}
			}
			foreach (SceneLine line in drawingScene_0.Lines)
			{
				StreamGeometryContext streamGeometryContext3 = VLqeK0bgcQa(line.Layer, line.fswsmQdDQEI);
				streamGeometryContext3.BeginFigure(new Point(line.X1, line.Y1), isFilled: false, isClosed: false);
				streamGeometryContext3.LineTo(new Point(line.X2, line.Y2), isStroked: true, isSmoothJoin: false);
			}
			foreach (SceneLeader leader in drawingScene_0.Leaders)
			{
				if (leader.gY6smd5Z7uL.Count >= 2)
				{
					StreamGeometryContext streamGeometryContext4 = VLqeK0bgcQa(leader.Layer, "SOLID");
					streamGeometryContext4.BeginFigure(leader.gY6smd5Z7uL[0], isFilled: false, isClosed: false);
					streamGeometryContext4.PolyLineTo(leader.gY6smd5Z7uL.Skip(1).ToList(), isStroked: true, isSmoothJoin: false);
				}
			}
			foreach (KeyValuePair<uReX9lJm0OHl8nZ88ym2, StreamGeometryContext> item2 in deyJj5YWDfi)
			{
				item2.Value.Close();
			}
			foreach (KeyValuePair<uReX9lJm0OHl8nZ88ym2, StreamGeometry> item3 in eOIJjuTH5kK)
			{
				((Freezable)item3.Value).Freeze();
				drawingContext.DrawGeometry(null, zd5eaAelwRb(item3.Key.Layer, item3.Key.IwIJm2VBvfq, double_3), item3.Value);
			}
			foreach (SceneCircle circle in drawingScene_0.Circles)
			{
				Brush brush2 = ((!string.IsNullOrEmpty(circle.Fill)) ? RUpeadmK3ek(circle.Fill) : null);
				drawingContext.DrawEllipse(brush2, zd5eaAelwRb(circle.Layer, circle.FYQsm1I9AK3, double_3), new Point(circle.CX, circle.CY), circle.R, circle.R);
			}
			foreach (SceneDimension dim in drawingScene_0.Dims)
			{
				aEbeat3RBnS(drawingContext, (string)(object)dim, double_3);
			}
			foreach (SceneText text in drawingScene_0.Texts)
			{
				DrawText(drawingContext, text.Text, text.X, text.Y, text.Height, text.Align, text.omusmaMeFcL, fmEeaoaFg2L(text.Layer), text.Underline);
			}
			StreamGeometryContext VLqeK0bgcQa(string layer, object object_2)
			{
				uReX9lJm0OHl8nZ88ym2 key = new uReX9lJm0OHl8nZ88ym2
				{
					Layer = layer,
					IwIJm2VBvfq = (string)(object_2 ?? "SOLID")
				};
				if (!deyJj5YWDfi.TryGetValue(key, out var value))
				{
					StreamGeometry streamGeometry2 = new StreamGeometry();
					eOIJjuTH5kK[key] = streamGeometry2;
					value = streamGeometry2.Open();
					deyJj5YWDfi[key] = value;
				}
				return value;
			}
		}
		((Freezable)drawingGroup).Freeze();
		return drawingGroup;
	}

	private static Brush RUpeadmK3ek(string string_2)
	{
		try
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(string_2));
			((Freezable)solidColorBrush).Freeze();
			return solidColorBrush;
		}
		catch
		{
			return Brushes.LightGray;
		}
	}

	private static void G7Geapj4D5o(DrawingContext drawingContext_0, Rect rect_1, string string_2, double double_1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		drawingContext_0.DrawRectangle(Brushes.White, null, rect_1);
		Pen pen = new Pen(Brushes.Black, 0.25 * double_1);
		Pen pen2 = new Pen(Brushes.Black, 0.6 * double_1);
		((Freezable)pen).Freeze();
		((Freezable)pen2).Freeze();
		drawingContext_0.DrawRectangle(null, pen, rect_1);
		Rect rectangle = new Rect(rect_1.Left + 25.0 * double_1, rect_1.Top + 10.0 * double_1, rect_1.Width - 35.0 * double_1, rect_1.Height - 20.0 * double_1);
		drawingContext_0.DrawRectangle(null, pen2, rectangle);
		double num = rectangle.Top + 30.0 * double_1;
		drawingContext_0.DrawLine(pen2, new Point(rectangle.Left, num), new Point(rectangle.Right, num));
		if (!string.IsNullOrWhiteSpace(string_2))
		{
			DrawText(drawingContext_0, string_2, rectangle.Left + 6.0 * double_1, rectangle.Top + 15.0 * double_1, 3.5 * double_1, "LEFT", 0.0, Colors.Black, underline: false);
		}
	}

	private static void aEbeat3RBnS(DrawingContext drawingContext_0, string string_2, double double_1)
	{
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		Pen pen = new Pen(new SolidColorBrush(fmEeaoaFg2L(((SceneDimension)(object)string_2).Layer)), 0.15 * double_1);
		((Freezable)pen).Freeze();
		double num = 2.0 * double_1;
		double num2 = 1.0 * double_1;
		double num3 = 1.0 * double_1;
		Point val;
		Point val2;
		double num4;
		double num5;
		if (!(((SceneDimension)(object)string_2).Orientation == "A"))
		{
			if (((SceneDimension)(object)string_2).Orientation == "V")
			{
				val = new Point(((SceneDimension)(object)string_2).N0AsmoeEyRh, ((SceneDimension)(object)string_2).Y1);
				val2 = new Point(((SceneDimension)(object)string_2).N0AsmoeEyRh, ((SceneDimension)(object)string_2).Y2);
			}
			else
			{
				val = new Point(((SceneDimension)(object)string_2).X1, ((SceneDimension)(object)string_2).N0AsmoeEyRh);
				val2 = new Point(((SceneDimension)(object)string_2).X2, ((SceneDimension)(object)string_2).N0AsmoeEyRh);
			}
		}
		else
		{
			num4 = ((SceneDimension)(object)string_2).X2 - ((SceneDimension)(object)string_2).X1;
			num5 = ((SceneDimension)(object)string_2).Y2 - ((SceneDimension)(object)string_2).Y1;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			if (num6 < 1E-09)
			{
				return;
			}
			double num7 = (0.0 - num5) / num6 * ((SceneDimension)(object)string_2).N0AsmoeEyRh;
			double num8 = num4 / num6 * ((SceneDimension)(object)string_2).N0AsmoeEyRh;
			val = new Point(((SceneDimension)(object)string_2).X1 + num7, ((SceneDimension)(object)string_2).Y1 + num8);
			val2 = new Point(((SceneDimension)(object)string_2).X2 + num7, ((SceneDimension)(object)string_2).Y2 + num8);
		}
		drawingContext_0.DrawLine(pen, new Point(((SceneDimension)(object)string_2).X1, ((SceneDimension)(object)string_2).Y1), val);
		drawingContext_0.DrawLine(pen, new Point(((SceneDimension)(object)string_2).X2, ((SceneDimension)(object)string_2).Y2), val2);
		num4 = val2.X - val.X;
		num5 = val2.Y - val.Y;
		double num9 = Math.Sqrt(num4 * num4 + num5 * num5);
		if (num9 >= 1E-09)
		{
			double num10 = num4 / num9;
			double num11 = num5 / num9;
			drawingContext_0.DrawLine(pen, new Point(val.X - num10 * num2, val.Y - num11 * num2), new Point(val2.X + num10 * num2, val2.Y + num11 * num2));
			double num12 = (num10 - num11) * 0.7071 * num3;
			double num13 = (num11 + num10) * 0.7071 * num3;
			Pen pen2 = new Pen(pen.Brush, 0.35 * double_1);
			((Freezable)pen2).Freeze();
			Point[] array = new Point[2] { val, val2 };
			for (int i = 0; i < array.Length; i++)
			{
				Point val3 = array[i];
				drawingContext_0.DrawLine(pen2, new Point(val3.X - num12, val3.Y - num13), new Point(val3.X + num12, val3.Y + num13));
			}
			double num14;
			if (((SceneDimension)(object)string_2).Orientation == "V")
			{
				num14 = Math.Abs(((SceneDimension)(object)string_2).Y2 - ((SceneDimension)(object)string_2).Y1);
			}
			else
			{
				num14 = ((!(((SceneDimension)(object)string_2).Orientation == "A")) ? Math.Abs(((SceneDimension)(object)string_2).X2 - ((SceneDimension)(object)string_2).X1) : num9);
			}
			string text = ((!string.IsNullOrWhiteSpace(((SceneDimension)(object)string_2).Text)) ? ((SceneDimension)(object)string_2).Text : Math.Round(num14 * ((SceneDimension)(object)string_2).XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture));
			double num15 = Math.Atan2(num11, num10) * 180.0 / Math.PI;
			if (num15 > 90.0)
			{
				num15 -= 180.0;
			}
			if (!(num15 > -90.0))
			{
				num15 += 180.0;
			}
			double num16 = num15 * Math.PI / 180.0;
			double num17 = (0.0 - Math.Sin(num16)) * num * 0.75;
			double num18 = Math.Cos(num16) * num * 0.75;
			DrawText(drawingContext_0, text, (val.X + val2.X) / 2.0 + num17, (val.Y + val2.Y) / 2.0 + num18, num, "CENTER", num15, fmEeaoaFg2L(((SceneDimension)(object)string_2).Layer), underline: false);
		}
	}

	private static void DrawText(DrawingContext dc, string text, double x, double y, double height, string align, double angleDeg, Color color, bool underline)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(text) && height > 0.0)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(color);
			((Freezable)solidColorBrush).Freeze();
			double emSize = height / 0.72;
			FormattedText formattedText = new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, Font, emSize, solidColorBrush, 1.0);
			if (underline)
			{
				formattedText.SetTextDecorations(TextDecorations.Underline);
			}
			double num;
			if (align == "LEFT")
			{
				num = 0.0;
			}
			else
			{
				num = ((align == "RIGHT") ? (0.0 - formattedText.Width) : ((0.0 - formattedText.Width) / 2.0));
			}
			double num2 = 0.0 - formattedText.Baseline + height / 2.0;
			dc.PushTransform(new MatrixTransform(nJ2eazdSahC(x, y, angleDeg)));
			dc.DrawText(formattedText, new Point(num, num2));
			dc.Pop();
		}
	}

	private static Matrix nJ2eazdSahC(double double_1, double double_2, double double_3)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		double num = double_3 * Math.PI / 180.0;
		double num2 = Math.Cos(num);
		double num3 = Math.Sin(num);
		return new Matrix(num2, num3, num3, 0.0 - num2, double_1, double_2);
	}

	public void g5feKV4tcnh()
	{
		jdXeKowLMA7 = true;
	}

	public void ejreKnVl72B()
	{
		N2BeEZOXiNN?.Invoke(this, EventArgs.Empty);
	}

	public void DqgeKsLLvIn()
	{
		uhueEPfwoIy?.Invoke(this, EventArgs.Empty);
	}

	public void hsOeKHm4aVc(StairDrawingView gofOiBe8fRvqOlKSW217_1, bool bool_6)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		bool flag = gofOiBe8fRvqOlKSW217_1 != null && RiheKFNrId2 != null && string.Equals(gofOiBe8fRvqOlKSW217_1.Key, RiheKFNrId2.Key, StringComparison.Ordinal);
		RiheKFNrId2 = gofOiBe8fRvqOlKSW217_1;
		qFyeElbJdV6 = null;
		B3meKdJ65sK = null;
		XnheKzXCtU7 = null;
		if (!flag)
		{
			I6FeECAbsQR.Clear();
			xUkeKttHMje = null;
		}
		if (gofOiBe8fRvqOlKSW217_1 == null)
		{
			EuSeKpL1dU1 = null;
			BHceEMmpL17 = null;
			VveeaaFmMIr(null, Rect.Empty, 1.0);
			f9xeEJBKQqt?.Invoke(this, EventArgs.Empty);
			return;
		}
		VveeaaFmMIr(gofOiBe8fRvqOlKSW217_1.Scene, gofOiBe8fRvqOlKSW217_1.bZge8yv7fnc(), Math.Max(1, gofOiBe8fRvqOlKSW217_1.Scale), null, null, 1.0, bool_6 & flag);
		BHceEMmpL17 = SnapGrid.dLmJmfFAxp2(gofOiBe8fRvqOlKSW217_1.Scene, QWPeKaxpv0e);
		EuSeKpL1dU1 = ((xUkeKttHMje == null) ? null : gofOiBe8fRvqOlKSW217_1.Annotations.FirstOrDefault((StairAnnotation stairAnnotation_3) => stairAnnotation_3.Key == xUkeKttHMje));
		if (!flag && WXmeKYDiXRl == StairCanvasTool.CropRegion && !IsSectionView)
		{
			Tool = StairCanvasTool.Select;
		}
		InvalidateVisual();
		if (!flag)
		{
			f9xeEJBKQqt?.Invoke(this, EventArgs.Empty);
		}
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		Focus();
		Point point_ = (GsDeEHyAJyt = e.GetPosition(this));
		if (deDeKg8kDvd == null)
		{
			return;
		}
		if (e.ChangedButton == MouseButton.Left)
		{
			if (EditingEnabled && RiheKFNrId2 != null && WXmeKYDiXRl != StairCanvasTool.Select)
			{
				aYeeKNfHckx(point_);
				e.Handled = true;
				return;
			}
			StairAnnotation stairAnnotation = (EditingEnabled ? uSLeKln9nk1(point_) : null);
			if (e.ClickCount >= 2)
			{
				if (stairAnnotation == null || !StairAnnotationEditHelper.SZLe1diHRXb(stairAnnotation))
				{
					VXweaKru3JH();
				}
				else
				{
					PromptText(stairAnnotation);
				}
				e.Handled = true;
				return;
			}
			if (stairAnnotation != null)
			{
				EuSeKpL1dU1 = stairAnnotation;
				xUkeKttHMje = stairAnnotation.Key;
				XnheKzXCtU7 = stairAnnotation;
				pKgeEVHNcsC = false;
				XxReEsbBgu4 = default;
				LwIeEnr0A26 = PH3eaEcIHCl(point_);
				CaptureMouse();
				InvalidateVisual();
				e.Handled = true;
				return;
			}
			if (EuSeKpL1dU1 != null)
			{
				EuSeKpL1dU1 = null;
				xUkeKttHMje = null;
				InvalidateVisual();
			}
		}
		SuoeK4R56iq = true;
		ohJeEUp1dqv = e.ChangedButton;
		h1feELYVreO = false;
		jW1eKkDMyYx = point_;
		CaptureMouse();
		e.Handled = true;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		Point position = e.GetPosition(this);
		Vector val;
		if (XnheKzXCtU7 != null)
		{
			if (!pKgeEVHNcsC)
			{
				val = position - GsDeEHyAJyt;
				if (val.Length < 3.0)
				{
					return;
				}
			}
			pKgeEVHNcsC = true;
			Point val2 = PH3eaEcIHCl(position);
			double double_ = val2.X - LwIeEnr0A26.X;
			double double_2 = val2.Y - LwIeEnr0A26.Y;
			if (!StairAnnotationEditHelper.N8se1Yhrkr9(XnheKzXCtU7))
			{
				double_ = 0.0;
				double_2 = 0.0;
			}
			StairAnnotationEditHelper.CvTe1pkv5JD(XnheKzXCtU7, ref double_, ref double_2);
			XxReEsbBgu4 = new Vector(double_, double_2);
			InvalidateVisual();
		}
		else if (SuoeK4R56iq)
		{
			val = position - GsDeEHyAJyt;
			if (!(val.Length <= 3.0))
			{
				h1feELYVreO = true;
			}
			gKieKEEaLcY = new Point(gKieKEEaLcY.X - (position.X - jW1eKkDMyYx.X) / TFBeKKjLI6E, gKieKEEaLcY.Y + (position.Y - jW1eKkDMyYx.Y) / TFBeKKjLI6E);
			jW1eKkDMyYx = position;
			InvalidateVisual();
		}
		else
		{
			if (!EditingEnabled || RiheKFNrId2 == null)
			{
				return;
			}
			mMseEerZRmF = PH3eaEcIHCl(position);
			if (WXmeKYDiXRl == StairCanvasTool.PartTag)
			{
				StairPartHitRegion q9KeE9EhZGU = ((I6FeECAbsQR.Count == 0) ? iDOeKrl0Mog(position) : XQAeExwnBKe);
				Q9KeE9EhZGU = q9KeE9EhZGU;
				InvalidateVisual();
				return;
			}
			if (WXmeKYDiXRl != StairCanvasTool.Select)
			{
				XQeeEiHBoLl = (aeveKUmCuGk() ? l0ieKX4taAt(position) : ((System.Windows.Point?)null));
				InvalidateVisual();
				return;
			}
			StairAnnotation stairAnnotation = uSLeKln9nk1(position);
			if (stairAnnotation != B3meKdJ65sK)
			{
				B3meKdJ65sK = stairAnnotation;
				StairDrawingCanvas stairDrawingCanvas2 = this;
				Cursor cursor;
				if (stairAnnotation == null)
				{
					cursor = Cursors.Hand;
				}
				else
				{
					cursor = ((!StairAnnotationEditHelper.N8se1Yhrkr9(stairAnnotation)) ? Cursors.Arrow : Cursors.SizeAll);
				}
				stairDrawingCanvas2.Cursor = cursor;
				InvalidateVisual();
			}
		}
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseUp(e);
		if (XnheKzXCtU7 != null && e.ChangedButton == MouseButton.Left)
		{
			StairAnnotation H16Jj7YAfTQ = XnheKzXCtU7;
			Vector ibPJjO2AX7X = XxReEsbBgu4;
			bool flag = pKgeEVHNcsC;
			XnheKzXCtU7 = null;
			XxReEsbBgu4 = default;
			ReleaseMouseCapture();
			if (flag && StairAnnotationEditHelper.N8se1Yhrkr9(H16Jj7YAfTQ) && !(ibPJjO2AX7X.Length <= 1E-06))
			{
				Rect bounds = H16Jj7YAfTQ.Bounds;
				bounds.Offset(ibPJjO2AX7X);
				qFyeElbJdV6 = bounds;
				if (H16Jj7YAfTQ.Kind != StairAnnotationKind.SectionMark)
				{
					Q0KeKLryWvM("Di chuyển " + BjEeK9X8x7P(H16Jj7YAfTQ), (StairViewEdit edit) =>
					{
						StairAnnotationEditHelper.Move(edit, H16Jj7YAfTQ, ibPJjO2AX7X.X, ibPJjO2AX7X.Y);
					});
				}
				else
				{
					WmEeKitW3JR(H16Jj7YAfTQ, StairAnnotationEditHelper.FGMe1zKOi7u(H16Jj7YAfTQ, ibPJjO2AX7X.X, ibPJjO2AX7X.Y));
				}
			}
			InvalidateVisual();
		}
		else if (SuoeK4R56iq && e.ChangedButton == ohJeEUp1dqv)
		{
			SuoeK4R56iq = false;
			ReleaseMouseCapture();
			if (e.ChangedButton == MouseButton.Right && !h1feELYVreO && EditingEnabled && RiheKFNrId2 != null)
			{
				MdHeKD6VQFG(e.GetPosition(this));
			}
		}
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		if (B3meKdJ65sK != null || XQeeEiHBoLl.HasValue)
		{
			B3meKdJ65sK = null;
			XQeeEiHBoLl = null;
			InvalidateVisual();
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Invalid comparison between Unknown and I4
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Invalid comparison between Unknown and I4
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		bool flag = (Keyboard.Modifiers & (ModifierKeys)2) > 0;
		bool flag2 = (Keyboard.Modifiers & (ModifierKeys)4) > 0;
		if (!flag || (int)e.Key != 69 || flag2)
		{
			if (flag && ((int)e.Key == 68 || (((int)e.Key == 69) & flag2)))
			{
				DqgeKsLLvIn();
				e.Handled = true;
			}
			else
			{
				if (!EditingEnabled || RiheKFNrId2 == null)
				{
					return;
				}
				Key key = e.Key;
				if ((int)key == 13)
				{
					if (I6FeECAbsQR.Count <= 0)
					{
						if (WXmeKYDiXRl == StairCanvasTool.Select)
						{
							EuSeKpL1dU1 = null;
							xUkeKttHMje = null;
						}
						else
						{
							Tool = StairCanvasTool.Select;
						}
					}
					else
					{
						I6FeECAbsQR.Clear();
					}
					InvalidateVisual();
					e.Handled = true;
				}
				else if ((int)key != 32)
				{
					if ((int)key == 91 && EuSeKpL1dU1 != null && StairAnnotationEditHelper.SZLe1diHRXb(EuSeKpL1dU1))
					{
						PromptText(EuSeKpL1dU1);
						e.Handled = true;
					}
				}
				else if (EuSeKpL1dU1 != null)
				{
					StairAnnotation aoVJmOlas2i = EuSeKpL1dU1;
					EuSeKpL1dU1 = null;
					xUkeKttHMje = null;
					Q0KeKLryWvM((aoVJmOlas2i.IsManual ? "Xóa " : "Ẩn ") + BjEeK9X8x7P(aoVJmOlas2i), (StairViewEdit edit) =>
					{
						StairAnnotationEditHelper.p9Ye7Ci57Wm(edit, aoVJmOlas2i);
					});
					e.Handled = true;
				}
			}
		}
		else
		{
			ejreKnVl72B();
			e.Handled = true;
		}
	}

	private bool aeveKUmCuGk()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		if (!SnapEnabled)
		{
			return false;
		}
		return (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)0;
	}

	private void Q0KeKLryWvM(string string_2, Action<StairViewEdit> action_0)
	{
		if (RiheKFNrId2 != null && action_0 != null)
		{
			jdXeKowLMA7 = true;
			VIAeE3DOMw6?.Invoke(this, new StairViewEditRequestedEventArgs
			{
				ViewKey = RiheKFNrId2.Key,
				Description = string_2,
				Apply = action_0
			});
		}
	}

	private void ppFeKCiTnI0(string string_2, string string_3, Action<StairViewEdit> action_0, IEnumerable<string> ienumerable_0, IEnumerable<string> ienumerable_1)
	{
		if (string.IsNullOrEmpty(string_2) || action_0 == null)
		{
			return;
		}
		jdXeKowLMA7 = true;
		StairViewEditRequestedEventArgs w4KBoteEXiaZXrC3jHq10 = new StairViewEditRequestedEventArgs
		{
			ViewKey = string_2,
			Description = string_3,
			Apply = action_0
		};
		if (ienumerable_0 != null)
		{
			w4KBoteEXiaZXrC3jHq10.ExtraEditKeys.AddRange(ienumerable_0.Where((string k) => !string.IsNullOrEmpty(k) && k != string_2).Distinct());
		}
		if (ienumerable_1 != null)
		{
			w4KBoteEXiaZXrC3jHq10.ExtraRebuildKeys.AddRange(ienumerable_1.Where((string k) => !string.IsNullOrEmpty(k) && k != string_2).Distinct());
		}
		VIAeE3DOMw6?.Invoke(this, w4KBoteEXiaZXrC3jHq10);
	}

	private void WmEeKitW3JR(StairAnnotation stairAnnotation_3, double double_1)
	{
		string text = StairAnnotationEditHelper.CHne1tdZlRv(stairAnnotation_3);
		if (text != null && !(Math.Abs(double_1) < 1E-06))
		{
			List<string> list = new List<string> { RiheKFNrId2.Key };
			if (KeysOfKind != null)
			{
				list.AddRange(KeysOfKind(StairViewKind.Plan));
			}
			ppFeKCiTnI0(text, "Dời mặt cắt " + stairAnnotation_3.Text + " " + Math.Round(double_1).ToString("+0;-0", CultureInfo.InvariantCulture) + " mm", (StairViewEdit edit) =>
			{
				edit.SectionCutOffsetMm += double_1;
			}, null, list);
		}
	}

	private IEnumerable<string> sJPeKeGNM94()
	{
		Func<StairViewKind, IEnumerable<string>> keysOfKind = KeysOfKind;
		object obj;
		if (keysOfKind != null)
		{
			obj = keysOfKind(StairViewKind.Plan);
			if (obj != null)
			{
				goto IL_001c;
			}
		}
		else
		{
			obj = null;
		}
		obj = Enumerable.Empty<string>();
		goto IL_001c;
		IL_001c:
		return (IEnumerable<string>)obj;
	}

	private StairAnnotation uSLeKln9nk1(Point point_5)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (RiheKFNrId2 == null || !(TFBeKKjLI6E > 0.0))
		{
			return null;
		}
		Point val = PH3eaEcIHCl(point_5);
		double num = 4.0 / TFBeKKjLI6E;
		StairAnnotation result = null;
		double num2 = double.MaxValue;
		foreach (StairAnnotation annotation in RiheKFNrId2.Annotations)
		{
			Rect bounds = annotation.Bounds;
			if (bounds.IsEmpty)
			{
				continue;
			}
			Rect bounds2 = annotation.Bounds;
			bounds2.Inflate(num, num);
			if (bounds2.Contains(val))
			{
				bounds = annotation.Bounds;
				double num3 = Math.Max(1E-06, bounds.Width);
				bounds = annotation.Bounds;
				double num4 = num3 * Math.Max(1E-06, bounds.Height);
				if (annotation.Kind == StairAnnotationKind.SectionMark || annotation.Kind == StairAnnotationKind.Axis)
				{
					num4 *= 50.0;
				}
				if (num4 < num2)
				{
					num2 = num4;
					result = annotation;
				}
			}
		}
		return result;
	}

	private IEnumerable<StairAnnotation> QcIeKMFL7n9(StairAnnotation stairAnnotation_3)
	{
		if (stairAnnotation_3 == null || RiheKFNrId2 == null)
		{
			yield break;
		}
		if (string.IsNullOrEmpty(stairAnnotation_3.GroupKey))
		{
			yield return stairAnnotation_3;
			yield break;
		}
		foreach (StairAnnotation annotation in RiheKFNrId2.Annotations)
		{
			if (string.Equals(annotation.GroupKey, stairAnnotation_3.GroupKey, StringComparison.Ordinal))
			{
				yield return annotation;
			}
		}
	}

	private static string BjEeK9X8x7P(StairAnnotation stairAnnotation_3)
	{
		string text = stairAnnotation_3.Kind switch
		{
			StairAnnotationKind.SectionMark => "ký hiệu mặt cắt", 
			StairAnnotationKind.Title => "tiêu đề", 
			StairAnnotationKind.Level => "cao độ", 
			StairAnnotationKind.Dimension => "kích thước", 
			StairAnnotationKind.Tag => stairAnnotation_3.Key.StartsWith("LK|", StringComparison.Ordinal) ? "ký hiệu liên kết" : "tag", 
			StairAnnotationKind.Axis => "trục", 
			_ => "chữ", 
		};
		string text2 = stairAnnotation_3.Text ?? string.Empty;
		if (text2.Length > 30)
		{
			text2 = text2.Substring(0, 29) + "…";
		}
		return text + ((!string.IsNullOrWhiteSpace(text2)) ? (" \"" + text2 + "\"") : string.Empty);
	}

	private void PromptText(StairAnnotation item)
	{
		StairManualAnnotation stairManualAnnotation = StairAnnotationEditHelper.gVLe7LAdKNP(EditProvider?.Invoke(RiheKFNrId2.Key), item);
		string template;
		if (stairManualAnnotation == null || stairManualAnnotation.Kind != StairManualKind.PartTag)
		{
			string text = ((!item.IsManual || item.Kind == StairAnnotationKind.Dimension) ? "Để trống = trả về chữ tự động." : "Nhập nội dung mới.");
			if (StairInputPrompt.W18eE58lutT((DependencyObject)(object)this, "Sửa chữ", "Sửa " + BjEeK9X8x7P(item) + ". " + text, item.Text, out var GxMJmkCNdnc))
			{
				Q0KeKLryWvM("Sửa chữ " + BjEeK9X8x7P(item), (StairViewEdit edit) =>
				{
					StairAnnotationEditHelper.SetText(edit, item, GxMJmkCNdnc);
				});
			}
		}
		else if (StairInputPrompt.W18eE58lutT((DependencyObject)(object)this, "Mẫu nhãn tag cấu kiện", "Mẫu nhãn lấy từ mô hình:\n{Mark} số hiệu · {Spec} quy cách · {Name} tên · {Length} dài · {Width} rộng · {Thick} dày · {Mass} kg/chi tiết · {Count} số lượng · {Total} tổng kg", stairManualAnnotation.Text, out template))
		{
			if (string.IsNullOrWhiteSpace(template))
			{
				template = "{Mark} - {Spec}";
			}
			Q0KeKLryWvM("Sửa mẫu nhãn tag " + stairManualAnnotation.RefMark, (StairViewEdit edit) =>
			{
				StairAnnotationEditHelper.SetText(edit, item, template.Trim());
			});
		}
	}

	private static bool DfkeKxw8oFT(StairCanvasTool stairCanvasTool_1)
	{
		if (stairCanvasTool_1 == StairCanvasTool.DimHorizontal || stairCanvasTool_1 == StairCanvasTool.DimVertical)
		{
			return true;
		}
		return stairCanvasTool_1 == StairCanvasTool.DimAligned;
	}

	private int n8JeKml3g9O()
	{
		if (!DfkeKxw8oFT(WXmeKYDiXRl))
		{
			if (WXmeKYDiXRl == StairCanvasTool.Note || WXmeKYDiXRl == StairCanvasTool.CropRegion || WXmeKYDiXRl == StairCanvasTool.PartTag)
			{
				return 2;
			}
			return 1;
		}
		return 3;
	}

	private bool gsMeKjpwGeo(int int_0)
	{
		if (DfkeKxw8oFT(WXmeKYDiXRl))
		{
			return int_0 < 2;
		}
		if (WXmeKYDiXRl != StairCanvasTool.Note)
		{
			return WXmeKYDiXRl == StairCanvasTool.Level;
		}
		return int_0 == 0;
	}

	private void aYeeKNfHckx(Point point_5)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		if (WXmeKYDiXRl == StairCanvasTool.PartTag && I6FeECAbsQR.Count == 0)
		{
			XQAeExwnBKe = iDOeKrl0Mog(point_5);
			if (XQAeExwnBKe == null)
			{
				return;
			}
		}
		Point val = PH3eaEcIHCl(point_5);
		Point val2 = val;
		if (gsMeKjpwGeo(I6FeECAbsQR.Count) && aeveKUmCuGk())
		{
			val2 = l0ieKX4taAt(point_5) ?? val;
		}
		if (I6FeECAbsQR.Count == 1 && DfkeKxw8oFT(WXmeKYDiXRl))
		{
			Vector val3 = val2 - I6FeECAbsQR[0];
			if (val3.Length < 0.001)
			{
				return;
			}
		}
		I6FeECAbsQR.Add(val2);
		if (I6FeECAbsQR.Count >= n8JeKml3g9O())
		{
			List<Point> list_ = I6FeECAbsQR.ToList();
			I6FeECAbsQR.Clear();
			B3seKciTK9F(list_);
			InvalidateVisual();
		}
		else
		{
			InvalidateVisual();
		}
	}

	private void B3seKciTK9F(List<Point> list_1)
	{
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		StairManualAnnotation ba5JmdZ9C1U = null;
		string text = string.Empty;
		Point val;
		object obj;
		string object_;
		string string_2;
		StairManualAnnotation stairManualAnnotation3;
		switch (WXmeKYDiXRl)
		{
		case StairCanvasTool.PartTag:
		{
			StairPartHitRegion xQAeExwnBKe = XQAeExwnBKe;
			XQAeExwnBKe = null;
			if (xQAeExwnBKe != null)
			{
				string text2 = StairTagFormatter.Format(viMeEmMtoNR, xQAeExwnBKe.Part, null);
				if (StairInputPrompt.W18eE58lutT((DependencyObject)(object)this, "Tag cấu kiện " + xQAeExwnBKe.Mark, "Mẫu nhãn - lấy thông tin từ mô hình (ví dụ: " + text2 + ")\n{Mark} số hiệu · {Spec} quy cách · {Name} tên · {Length} dài · {Width} rộng · {Thick} dày · {Mass} kg/chi tiết · {Count} số lượng · {Total} tổng kg", viMeEmMtoNR, out var string_4))
				{
					if (string.IsNullOrWhiteSpace(string_4))
					{
						string_4 = "{Mark} - {Spec}";
					}
					viMeEmMtoNR = string_4.Trim();
					StairManualAnnotation stairManualAnnotation5 = new StairManualAnnotation
					{
						Kind = StairManualKind.PartTag
					};
					val = list_1[0];
					stairManualAnnotation5.X1 = val.X;
					val = list_1[0];
					stairManualAnnotation5.Y1 = val.Y;
					val = list_1[1];
					stairManualAnnotation5.X2 = val.X;
					val = list_1[1];
					stairManualAnnotation5.Y2 = val.Y;
					stairManualAnnotation5.Text = viMeEmMtoNR;
					stairManualAnnotation5.RefPartId = xQAeExwnBKe.PartId;
					stairManualAnnotation5.RefMark = xQAeExwnBKe.Mark;
					ba5JmdZ9C1U = stairManualAnnotation5;
					text = "tag cấu kiện " + xQAeExwnBKe.Mark;
					goto default;
				}
				break;
			}
			break;
		}
		default:
			if (ba5JmdZ9C1U != null)
			{
				xUkeKttHMje = "M|" + ba5JmdZ9C1U.Id;
				Q0KeKLryWvM("Thêm " + text, (StairViewEdit edit) =>
				{
					StairAnnotationEditHelper.Add(edit, ba5JmdZ9C1U);
				});
			}
			break;
		case StairCanvasTool.DimHorizontal:
		{
			val = list_1[1];
			double x2 = val.X;
			val = list_1[0];
			if (Math.Abs(x2 - val.X) >= 0.5)
			{
				StairManualAnnotation stairManualAnnotation6 = new StairManualAnnotation
				{
					Kind = StairManualKind.DimHorizontal
				};
				val = list_1[0];
				stairManualAnnotation6.X1 = val.X;
				val = list_1[0];
				stairManualAnnotation6.Y1 = val.Y;
				val = list_1[1];
				stairManualAnnotation6.X2 = val.X;
				val = list_1[1];
				stairManualAnnotation6.Y2 = val.Y;
				val = list_1[2];
				stairManualAnnotation6.Position = val.Y;
				ba5JmdZ9C1U = stairManualAnnotation6;
				text = "dim ngang";
				goto default;
			}
			break;
		}
		case StairCanvasTool.DimVertical:
		{
			val = list_1[1];
			double y = val.Y;
			val = list_1[0];
			if (Math.Abs(y - val.Y) >= 0.5)
			{
				StairManualAnnotation stairManualAnnotation = new StairManualAnnotation
				{
					Kind = StairManualKind.DimVertical
				};
				val = list_1[0];
				stairManualAnnotation.X1 = val.X;
				val = list_1[0];
				stairManualAnnotation.Y1 = val.Y;
				val = list_1[1];
				stairManualAnnotation.X2 = val.X;
				val = list_1[1];
				stairManualAnnotation.Y2 = val.Y;
				val = list_1[2];
				stairManualAnnotation.Position = val.X;
				ba5JmdZ9C1U = stairManualAnnotation;
				text = "dim dọc";
				goto default;
			}
			break;
		}
		case StairCanvasTool.DimAligned:
		{
			val = list_1[1];
			double x3 = val.X;
			val = list_1[0];
			double num = x3 - val.X;
			val = list_1[1];
			double y3 = val.Y;
			val = list_1[0];
			double num2 = y3 - val.Y;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (num3 >= 0.5)
			{
				val = list_1[2];
				double x4 = val.X;
				val = list_1[0];
				double num4 = (x4 - val.X) * (0.0 - num2);
				val = list_1[2];
				double y4 = val.Y;
				val = list_1[0];
				double position = (num4 + (y4 - val.Y) * num) / num3;
				StairManualAnnotation stairManualAnnotation7 = new StairManualAnnotation
				{
					Kind = StairManualKind.DimAligned
				};
				val = list_1[0];
				stairManualAnnotation7.X1 = val.X;
				val = list_1[0];
				stairManualAnnotation7.Y1 = val.Y;
				val = list_1[1];
				stairManualAnnotation7.X2 = val.X;
				val = list_1[1];
				stairManualAnnotation7.Y2 = val.Y;
				stairManualAnnotation7.Position = position;
				ba5JmdZ9C1U = stairManualAnnotation7;
				text = "dim xiên";
				goto default;
			}
			break;
		}
		case StairCanvasTool.Note:
		{
			if (!StairInputPrompt.W18eE58lutT((DependencyObject)(object)this, "Ghi chú", "Nội dung ghi chú (mũi tên chỉ vào điểm đã chọn):", string.Empty, out var string_3) || string.IsNullOrWhiteSpace(string_3))
			{
				break;
			}
			StairManualAnnotation stairManualAnnotation4 = new StairManualAnnotation
			{
				Kind = StairManualKind.Tag
			};
			val = list_1[0];
			stairManualAnnotation4.X1 = val.X;
			val = list_1[0];
			stairManualAnnotation4.Y1 = val.Y;
			val = list_1[1];
			stairManualAnnotation4.X2 = val.X;
			val = list_1[1];
			stairManualAnnotation4.Y2 = val.Y;
			stairManualAnnotation4.Text = string_3.Trim();
			ba5JmdZ9C1U = stairManualAnnotation4;
			text = "ghi chú";
			goto default;
		}
		case StairCanvasTool.Text:
		{
			if (!StairInputPrompt.W18eE58lutT((DependencyObject)(object)this, "Chữ", "Nội dung chữ:", string.Empty, out var string_) || string.IsNullOrWhiteSpace(string_))
			{
				break;
			}
			StairManualAnnotation stairManualAnnotation2 = new StairManualAnnotation
			{
				Kind = StairManualKind.Note
			};
			val = list_1[0];
			stairManualAnnotation2.X1 = val.X;
			val = list_1[0];
			stairManualAnnotation2.Y1 = val.Y;
			val = list_1[0];
			stairManualAnnotation2.X2 = val.X;
			val = list_1[0];
			stairManualAnnotation2.Y2 = val.Y;
			stairManualAnnotation2.Text = string_.Trim();
			ba5JmdZ9C1U = stairManualAnnotation2;
			text = "chữ";
			goto default;
		}
		case StairCanvasTool.CropRegion:
		{
			val = list_1[1];
			double x = val.X;
			val = list_1[0];
			if (!(Math.Abs(x - val.X) >= 1.0))
			{
				break;
			}
			val = list_1[1];
			double y2 = val.Y;
			val = list_1[0];
			if (Math.Abs(y2 - val.Y) >= 1.0)
			{
				Point a = list_1[0];
				Point b = list_1[1];
				Tool = StairCanvasTool.Select;
				ppFeKCiTnI0(RiheKFNrId2.Key, "Đặt khung cắt vùng nhìn", (StairViewEdit edit) =>
				{
					StairAnnotationEditHelper.nyZe7HkIajU(edit, a.X, a.Y, b.X, b.Y);
				}, null, null);
			}
			break;
		}
		case StairCanvasTool.Level:
			{
				Func<StairDrawingView, double, string> levelTextProvider = LevelTextProvider;
				if (levelTextProvider != null)
				{
					StairDrawingView riheKFNrId = RiheKFNrId2;
					val = list_1[0];
					obj = levelTextProvider(riheKFNrId, val.Y);
					if (obj != null)
					{
						goto IL_066f;
					}
				}
				else
				{
					obj = null;
				}
				obj = string.Empty;
				goto IL_066f;
			}
			IL_066f:
			object_ = (string)obj;
			if (!StairInputPrompt.W18eE58lutT((DependencyObject)(object)this, "Cao độ", "Chữ cao độ:", object_, out string_2) || string.IsNullOrWhiteSpace(string_2))
			{
				break;
			}
			stairManualAnnotation3 = new StairManualAnnotation
			{
				Kind = StairManualKind.Level
			};
			val = list_1[0];
			stairManualAnnotation3.X1 = val.X;
			val = list_1[0];
			stairManualAnnotation3.Y1 = val.Y;
			val = list_1[0];
			stairManualAnnotation3.X2 = val.X + 1.0;
			val = list_1[0];
			stairManualAnnotation3.Y2 = val.Y;
			stairManualAnnotation3.Text = string_2.Trim();
			ba5JmdZ9C1U = stairManualAnnotation3;
			text = "cao độ";
			goto default;
		}
	}

	public void trseKTPLqvG(UIElement uielement_0)
	{
		if (RiheKFNrId2 != null)
		{
			ContextMenu contextMenu = new ContextMenu();
			d5AeKPBuRvC(contextMenu);
			oSneKZRNhm1(contextMenu, uielement_0);
		}
	}

	public void C2xeK3R7Ctm(UIElement uielement_0)
	{
		if (RiheKFNrId2 != null && IsSectionView)
		{
			ContextMenu contextMenu = new ContextMenu();
			hD4eKRIKehL(contextMenu);
			oSneKZRNhm1(contextMenu, uielement_0);
		}
	}

	private void oSneKZRNhm1(ContextMenu contextMenu_0, UIElement uielement_0)
	{
		contextMenu_0.PlacementTarget = uielement_0 ?? this;
		contextMenu_0.Placement = ((uielement_0 == null) ? PlacementMode.MousePoint : PlacementMode.Bottom);
		contextMenu_0.IsOpen = true;
	}

	private void d5AeKPBuRvC(ItemsControl itemsControl_0)
	{
		StairViewEdit stairViewEdit = EditProvider?.Invoke(RiheKFNrId2.Key);
		bool flag = true;
		bool[] array = new bool[2] { true, false };
		foreach (bool TdnJjUtGqc2 in array)
		{
			if (!flag)
			{
				itemsControl_0.Items.Add(new Separator());
			}
			flag = false;
			itemsControl_0.Items.Add(new MenuItem
			{
				Header = (TdnJjUtGqc2 ? "CẤU KIỆN" : "CHÚ THÍCH"),
				IsEnabled = false
			});
			foreach (var item2 in StairLayerKeys.All.Where(((string id, string label, bool part) c) => c.part == TdnJjUtGqc2))
			{
				string item = item2.id;
				string sXxJjeCSDG5 = item2.label;
				string RF5JjMC2NDb = item;
				bool isChecked = stairViewEdit == null || !stairViewEdit.IsCategoryHidden(RF5JjMC2NDb);
				MenuItem naQJjlnD32R = new MenuItem
				{
					Header = sXxJjeCSDG5,
					IsCheckable = true,
					IsChecked = isChecked,
					StaysOpenOnClick = true
				};
				naQJjlnD32R.Click += (object sender, RoutedEventArgs e) =>
				{
					bool show = naQJjlnD32R.IsChecked;
					Q0KeKLryWvM(((!show) ? "Ẩn " : "Hiện ") + sXxJjeCSDG5.ToLowerInvariant(), (StairViewEdit ed) =>
					{
						StairAnnotationEditHelper.ycpe7VqsSsQ(ed, RF5JjMC2NDb, !show);
					});
				};
				itemsControl_0.Items.Add(naQJjlnD32R);
			}
		}
		itemsControl_0.Items.Add(new Separator());
		MenuItem menuItem = new MenuItem
		{
			Header = "Hiện tất cả nhóm"
		};
		menuItem.Click += (object sender, RoutedEventArgs e) =>
		{
			Q0KeKLryWvM("Hiện tất cả nhóm đối tượng", (StairViewEdit ed) =>
			{
				ed.HiddenCategories?.Clear();
			});
		};
		itemsControl_0.Items.Add(menuItem);
		Func<StairViewKind, IEnumerable<string>> keysOfKind = KeysOfKind;
		object obj;
		if (keysOfKind == null)
		{
			obj = null;
		}
		else
		{
			obj = keysOfKind(RiheKFNrId2.Kind);
			if (obj != null)
			{
				goto IL_023b;
			}
		}
		obj = Enumerable.Empty<string>();
		goto IL_023b;
		IL_023b:
		List<string> GZaJjsprdnX = ((IEnumerable<string>)obj).Where((string k) => k != RiheKFNrId2.Key).ToList();
		MenuItem menuItem2 = new MenuItem
		{
			Header = "Áp dụng bộ lọc này cho mọi hình cùng loại (" + GZaJjsprdnX.Count + ")",
			IsEnabled = (GZaJjsprdnX.Count > 0)
		};
		menuItem2.Click += (object sender, RoutedEventArgs e) =>
		{
			Func<string, StairViewEdit> editProvider = EditProvider;
			object obj2;
			if (editProvider == null)
			{
				obj2 = null;
			}
			else
			{
				StairViewEdit stairViewEdit2 = editProvider(RiheKFNrId2.Key);
				if (stairViewEdit2 != null)
				{
					List<string> hiddenCategories = stairViewEdit2.HiddenCategories;
					if (hiddenCategories == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = hiddenCategories.ToList();
						if (obj2 != null)
						{
							goto IL_004f;
						}
					}
				}
				else
				{
					obj2 = null;
				}
			}
			obj2 = new List<string>();
			goto IL_004f;
			IL_004f:
			List<string> DqdJjNnGZaj = (List<string>)obj2;
			ppFeKCiTnI0(RiheKFNrId2.Key, "Áp bộ lọc hiển thị cho " + (GZaJjsprdnX.Count + 1) + " hình chiếu", (StairViewEdit ed) =>
			{
				if (ed.HiddenCategories == null)
				{
					ed.HiddenCategories = new List<string>();
				}
				ed.HiddenCategories.Clear();
				ed.HiddenCategories.AddRange(DqdJjNnGZaj);
			}, GZaJjsprdnX, null);
		};
		itemsControl_0.Items.Add(menuItem2);
	}

	private void hD4eKRIKehL(ItemsControl itemsControl_0)
	{
		StairViewEdit stairViewEdit = EditProvider?.Invoke(RiheKFNrId2.Key);
		double a9jJjJxRDvp = stairViewEdit?.SectionCutOffsetMm ?? 0.0;
		double vlMJjDW83bg = stairViewEdit?.SectionDepthMm ?? 0.0;
		bool flag = RiheKFNrId2.Kind == StairViewKind.CrossSection;
		MenuItem menuItem = new MenuItem
		{
			Header = "Dời mặt cắt... (hiện " + AwAeKfNvyHr(a9jJjJxRDvp) + ")"
		};
		menuItem.ToolTip = (flag ? "Dương = dời về phía hướng nhìn (-X)" : "Dương = dời về phía hướng nhìn (+Y). Có thể kéo ký hiệu mặt cắt trên mặt bằng.");
		menuItem.Click += (object sender, RoutedEventArgs e) =>
		{
			if (viieKJpDsPM("Dời mặt cắt", "Khoảng dời mặt phẳng cắt theo hướng nhìn (mm, có thể âm):", a9jJjJxRDvp, out var SXgJjvkM0Gy))
			{
				ppFeKCiTnI0(RiheKFNrId2.Key, "Dời mặt cắt " + AwAeKfNvyHr(SXgJjvkM0Gy), (StairViewEdit ed) =>
				{
					ed.SectionCutOffsetMm = SXgJjvkM0Gy;
				}, null, sJPeKeGNM94());
			}
		};
		itemsControl_0.Items.Add(menuItem);
		MenuItem menuItem2 = new MenuItem
		{
			Header = "Chiều sâu nhìn... (hiện " + ((vlMJjDW83bg <= 1.0) ? "mặc định" : (Math.Round(vlMJjDW83bg) + " mm")) + ")"
		};
		menuItem2.ToolTip = "Chỉ thấy cấu kiện nằm trong khoảng này phía sau mặt cắt. 0 = mặc định.";
		menuItem2.Click += (object sender, RoutedEventArgs e) =>
		{
			if (viieKJpDsPM("Chiều sâu nhìn", "Chiều sâu nhìn phía sau mặt cắt (mm). 0 = mặc định:", vlMJjDW83bg, out var hZ2JjGi7FCX))
			{
				hZ2JjGi7FCX = Math.Max(0.0, hZ2JjGi7FCX);
				ppFeKCiTnI0(RiheKFNrId2.Key, "Chiều sâu nhìn " + ((hZ2JjGi7FCX <= 1.0) ? "mặc định" : (Math.Round(hZ2JjGi7FCX) + " mm")), (StairViewEdit ed) =>
				{
					ed.SectionDepthMm = hZ2JjGi7FCX;
				}, null, null);
			}
		};
		itemsControl_0.Items.Add(menuItem2);
		MenuItem menuItem3 = new MenuItem
		{
			Header = "Khung cắt vùng nhìn: chọn 2 góc"
		};
		menuItem3.Click += (object sender, RoutedEventArgs e) =>
		{
			Tool = StairCanvasTool.CropRegion;
		};
		itemsControl_0.Items.Add(menuItem3);
		MenuItem menuItem4 = new MenuItem
		{
			Header = "Bỏ khung cắt",
			IsEnabled = (stairViewEdit?.HasCrop ?? false)
		};
		menuItem4.Click += (object sender, RoutedEventArgs e) =>
		{
			ppFeKCiTnI0(RiheKFNrId2.Key, "Bỏ khung cắt vùng nhìn", StairAnnotationEditHelper.AmUe7ssUgDX, null, null);
		};
		itemsControl_0.Items.Add(menuItem4);
		itemsControl_0.Items.Add(new Separator());
		MenuItem menuItem5 = new MenuItem
		{
			Header = "Khôi phục vị trí và vùng nhìn mặc định"
		};
		menuItem5.Click += (object sender, RoutedEventArgs e) =>
		{
			ppFeKCiTnI0(RiheKFNrId2.Key, "Khôi phục vùng nhìn mặt cắt", StairAnnotationEditHelper.U7se7njcA4Z, null, sJPeKeGNM94());
		};
		itemsControl_0.Items.Add(menuItem5);
	}

	private bool viieKJpDsPM(string string_2, string string_3, double double_1, out double double_2)
	{
		double_2 = double_1;
		if (!StairInputPrompt.W18eE58lutT((DependencyObject)(object)this, string_2, string_3, Math.Round(double_1, 1).ToString(CultureInfo.InvariantCulture), out var string_4))
		{
			return false;
		}
		if (!double.TryParse((string_4 ?? string.Empty).Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double_2))
		{
			MessageBox.Show("Giá trị không hợp lệ: " + string_4, string_2, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return false;
		}
		return true;
	}

	private void MdHeKD6VQFG(Point point_5)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		StairAnnotation stairAnnotation = uSLeKln9nk1(point_5);
		if (stairAnnotation != null)
		{
			EuSeKpL1dU1 = stairAnnotation;
			xUkeKttHMje = stairAnnotation.Key;
			InvalidateVisual();
		}
		StairViewEdit stairViewEdit = EditProvider?.Invoke(RiheKFNrId2.Key);
		int num = StairAnnotationEditHelper.dJSe79TUtfM(stairViewEdit);
		int valueOrDefault = (stairViewEdit?.Manual?.Count).GetValueOrDefault();
		int valueOrDefault2 = (stairViewEdit?.Overrides?.Count).GetValueOrDefault();
		ContextMenu contextMenu = new ContextMenu();
		if (stairAnnotation != null)
		{
			StairAnnotation eGtJjIG1OJ6 = stairAnnotation;
			HKXeKI2t9vl(contextMenu, BjEeK9X8x7P(eGtJjIG1OJ6).ToUpperInvariant(), null, bool_6: false);
			if (StairAnnotationEditHelper.SZLe1diHRXb(eGtJjIG1OJ6))
			{
				HKXeKI2t9vl(contextMenu, "Sửa chữ...   (F2 / nhấp đúp)", () =>
				{
					PromptText(eGtJjIG1OJ6);
				});
			}
			if (eGtJjIG1OJ6.IsManual)
			{
				HKXeKI2t9vl(contextMenu, "Xóa chú thích thêm tay   (Delete)", () =>
				{
					Q0KeKLryWvM("Xóa " + BjEeK9X8x7P(eGtJjIG1OJ6), (StairViewEdit ed) =>
					{
						StairAnnotationEditHelper.p9Ye7Ci57Wm(ed, eGtJjIG1OJ6);
					});
				});
			}
			else
			{
				HKXeKI2t9vl(contextMenu, "Ẩn chú thích   (Delete)", () =>
				{
					Q0KeKLryWvM("Ẩn " + BjEeK9X8x7P(eGtJjIG1OJ6), (StairViewEdit ed) =>
					{
						StairAnnotationEditHelper.p9Ye7Ci57Wm(ed, eGtJjIG1OJ6);
					});
				});
				HKXeKI2t9vl(contextMenu, "Khôi phục vị trí và chữ gốc", () =>
				{
					Q0KeKLryWvM("Khôi phục " + BjEeK9X8x7P(eGtJjIG1OJ6), (StairViewEdit ed) =>
					{
						StairAnnotationEditHelper.Reset(ed, eGtJjIG1OJ6);
					});
				});
			}
			contextMenu.Items.Add(new Separator());
		}
		MenuItem itemsControl_ = HKXeKI2t9vl(contextMenu, "Thêm chú thích", null);
		HKXeKI2t9vl(itemsControl_, "Dim ngang", () =>
		{
			Tool = StairCanvasTool.DimHorizontal;
		});
		HKXeKI2t9vl(itemsControl_, "Dim dọc", () =>
		{
			Tool = StairCanvasTool.DimVertical;
		});
		HKXeKI2t9vl(itemsControl_, "Dim xiên (theo 2 điểm)", () =>
		{
			Tool = StairCanvasTool.DimAligned;
		});
		HKXeKI2t9vl(itemsControl_, "Ghi chú có mũi tên", () =>
		{
			Tool = StairCanvasTool.Note;
		});
		HKXeKI2t9vl(itemsControl_, "Chữ", () =>
		{
			Tool = StairCanvasTool.Text;
		});
		HKXeKI2t9vl(itemsControl_, "Cao độ", () =>
		{
			Tool = StairCanvasTool.Level;
		});
		HKXeKI2t9vl(itemsControl_, "Tag cấu kiện (lấy từ mô hình)", () =>
		{
			Tool = StairCanvasTool.PartTag;
		});
		MenuItem menuItem = new MenuItem
		{
			Header = "Hiển thị (bật / tắt nhóm đối tượng)"
		};
		d5AeKPBuRvC(menuItem);
		contextMenu.Items.Add(menuItem);
		if (IsSectionView)
		{
			MenuItem menuItem2 = new MenuItem
			{
				Header = "Vị trí / vùng nhìn mặt cắt"
			};
			hD4eKRIKehL(menuItem2);
			contextMenu.Items.Add(menuItem2);
		}
		HKXeKI2t9vl(contextMenu, "Hiện lại chú thích đã ẩn (" + num + ")", () =>
		{
			Q0KeKLryWvM("Hiện lại chú thích đã ẩn", StairAnnotationEditHelper.GyPe7ebrv92);
		}, num > 0);
		HKXeKI2t9vl(contextMenu, "Khôi phục toàn bộ chú thích tự động của hình này", () =>
		{
			Q0KeKLryWvM("Khôi phục chú thích tự động", StairAnnotationEditHelper.JgGe7lT8pPi);
		}, valueOrDefault2 > 0);
		HKXeKI2t9vl(contextMenu, "Xóa toàn bộ chú thích thêm tay (" + valueOrDefault + ")", () =>
		{
			Q0KeKLryWvM("Xóa chú thích thêm tay", StairAnnotationEditHelper.spEe7MajB9u);
		}, valueOrDefault > 0);
		contextMenu.Items.Add(new Separator());
		HKXeKI2t9vl(contextMenu, "Hoàn tác   (Ctrl+Z)", ejreKnVl72B);
		HKXeKI2t9vl(contextMenu, "Làm lại   (Ctrl+Y)", DqgeKsLLvIn);
		HKXeKI2t9vl(contextMenu, "Xem toàn bộ   (nhấp đúp vùng trống)", VXweaKru3JH);
		contextMenu.PlacementTarget = this;
		contextMenu.Placement = PlacementMode.MousePoint;
		contextMenu.IsOpen = true;
	}

	private static Pen u4veKbMK72r(Color color_0, double double_1, bool bool_6)
	{
		Pen pen = new Pen(new SolidColorBrush(color_0), double_1);
		if (bool_6)
		{
			pen.DashStyle = new DashStyle(new double[2] { 4.0, 3.0 }, 0.0);
		}
		((Freezable)pen).Freeze();
		return pen;
	}

	private static Brush mGgeKvMGQoN(Color color_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	private Rect kVreKBBl1OM(Rect rect_1)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new Rect(tiCea4okhdv(rect_1.TopLeft), tiCea4okhdv(rect_1.BottomRight));
	}

	private void uA0eKG2pC4O(DrawingContext drawingContext_0)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		if (!EditingEnabled || RiheKFNrId2 == null)
		{
			return;
		}
		if (B3meKdJ65sK != null && B3meKdJ65sK != EuSeKpL1dU1 && XnheKzXCtU7 == null)
		{
			foreach (StairAnnotation item in QcIeKMFL7n9(B3meKdJ65sK))
			{
				drawingContext_0.DrawRectangle(F8eeEQyGu3t, NseeEbeWklM, FBweKhF2q9h(kVreKBBl1OM(item.Bounds), 2.0));
			}
		}
		if (EuSeKpL1dU1 != null)
		{
			foreach (StairAnnotation item2 in QcIeKMFL7n9(EuSeKpL1dU1))
			{
				drawingContext_0.DrawRectangle(ixPeE65QwJH, moSeEvhYZmV, FBweKhF2q9h(kVreKBBl1OM(item2.Bounds), 2.0));
			}
		}
		if (XnheKzXCtU7 != null && pKgeEVHNcsC)
		{
			foreach (StairAnnotation item3 in QcIeKMFL7n9(XnheKzXCtU7))
			{
				Rect bounds = item3.Bounds;
				bounds.Offset(XxReEsbBgu4);
				drawingContext_0.DrawRectangle(ixPeE65QwJH, bRoeEBq29Bo, FBweKhF2q9h(kVreKBBl1OM(bounds), 2.0));
			}
			Rect bounds2 = XnheKzXCtU7.Bounds;
			Point val = tiCea4okhdv(new Point(bounds2.Left + bounds2.Width / 2.0, bounds2.Top + bounds2.Height / 2.0));
			drawingContext_0.DrawLine(bRoeEBq29Bo, val, val + new Vector(XxReEsbBgu4.X * TFBeKKjLI6E, (0.0 - XxReEsbBgu4.Y) * TFBeKKjLI6E));
			JnJeK6KUARa(drawingContext_0, "Thả chuột để đặt vị trí mới · Ctrl+Z: hoàn tác");
		}
		if (qFyeElbJdV6.HasValue)
		{
			drawingContext_0.DrawRectangle(null, bRoeEBq29Bo, FBweKhF2q9h(kVreKBBl1OM(qFyeElbJdV6.Value), 2.0));
		}
		StairViewEdit stairViewEdit = EditProvider?.Invoke(RiheKFNrId2.Key);
		if (stairViewEdit != null && stairViewEdit.HasCrop)
		{
			drawingContext_0.DrawRectangle(null, yO6eEwKuRcg, kVreKBBl1OM(new Rect(new Point(stairViewEdit.CropMinX.Value, stairViewEdit.CropMinY.Value), new Point(stairViewEdit.CropMaxX.Value, stairViewEdit.CropMaxY.Value))));
		}
		if (WXmeKYDiXRl != StairCanvasTool.Select)
		{
			PdceKwDFDw8(drawingContext_0);
		}
	}

	private static Rect FBweKhF2q9h(Rect rect_1, double double_1)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		rect_1.Inflate(double_1, double_1);
		return rect_1;
	}

	private void PdceKwDFDw8(DrawingContext drawingContext_0)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		if (WXmeKYDiXRl != StairCanvasTool.PartTag)
		{
			bool flag = gsMeKjpwGeo(I6FeECAbsQR.Count);
			Point point_ = ((flag && XQeeEiHBoLl.HasValue) ? XQeeEiHBoLl.Value : mMseEerZRmF);
			if (flag && XQeeEiHBoLl.HasValue)
			{
				Point val = tiCea4okhdv(XQeeEiHBoLl.Value);
				drawingContext_0.DrawRectangle(null, cxDeEhEYxZ0, new Rect(val.X - 5.0, val.Y - 5.0, 10.0, 10.0));
			}
			Point val2 = tiCea4okhdv(point_);
			if (!DfkeKxw8oFT(WXmeKYDiXRl))
			{
				if (WXmeKYDiXRl != StairCanvasTool.CropRegion || I6FeECAbsQR.Count != 1)
				{
					if (WXmeKYDiXRl == StairCanvasTool.Note && I6FeECAbsQR.Count == 1)
					{
						Point val3 = tiCea4okhdv(I6FeECAbsQR[0]);
						drawingContext_0.DrawLine(E8jeEGimQod, val3, val2);
						drawingContext_0.DrawLine(E8jeEGimQod, val2, new Point(val2.X + (double)((val2.X < val3.X) ? (-40) : 40), val2.Y));
						drawingContext_0.DrawEllipse(E8jeEGimQod.Brush, null, val3, 2.5, 2.5);
					}
				}
				else
				{
					drawingContext_0.DrawRectangle(ixPeE65QwJH, moSeEvhYZmV, new Rect(tiCea4okhdv(I6FeECAbsQR[0]), val2));
				}
			}
			else
			{
				if (I6FeECAbsQR.Count == 1)
				{
					drawingContext_0.DrawLine(E8jeEGimQod, tiCea4okhdv(I6FeECAbsQR[0]), val2);
				}
				if (I6FeECAbsQR.Count == 2)
				{
					LYheKQj4kCv(drawingContext_0, I6FeECAbsQR[0], I6FeECAbsQR[1], mMseEerZRmF);
				}
			}
			JnJeK6KUARa(drawingContext_0, ToolHint());
			return;
		}
		StairPartHitRegion stairPartHitRegion = ((I6FeECAbsQR.Count == 0) ? Q9KeE9EhZGU : XQAeExwnBKe);
		if (stairPartHitRegion != null && stairPartHitRegion.Hull.Count >= 2)
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(tiCea4okhdv(stairPartHitRegion.Hull[0]), isFilled: true, isClosed: true);
				streamGeometryContext.PolyLineTo(stairPartHitRegion.Hull.Skip(1).Select(tiCea4okhdv).ToList(), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(F8eeEQyGu3t, NseeEbeWklM, streamGeometry);
			FormattedText formattedText = new FormattedText(StairTagFormatter.Format(viMeEmMtoNR, stairPartHitRegion.Part, null), CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, Font, 11.5, NseeEbeWklM.Brush, 1.0);
			Point val4 = tiCea4okhdv((I6FeECAbsQR.Count != 0) ? I6FeECAbsQR[0] : mMseEerZRmF);
			drawingContext_0.DrawText(formattedText, new Point(val4.X + 12.0, val4.Y - formattedText.Height - 6.0));
		}
		if (I6FeECAbsQR.Count == 1)
		{
			Point val5 = tiCea4okhdv(I6FeECAbsQR[0]);
			Point val6 = tiCea4okhdv(mMseEerZRmF);
			drawingContext_0.DrawLine(E8jeEGimQod, val5, val6);
			drawingContext_0.DrawLine(E8jeEGimQod, val6, new Point(val6.X + (double)((val6.X < val5.X) ? (-40) : 40), val6.Y));
			drawingContext_0.DrawEllipse(E8jeEGimQod.Brush, null, val5, 2.5, 2.5);
		}
		JnJeK6KUARa(drawingContext_0, ToolHint());
	}

	private void LYheKQj4kCv(DrawingContext drawingContext_0, Point point_5, Point point_6, Point point_7)
	{
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		Point point_8;
		Point point_9;
		double a;
		if (WXmeKYDiXRl != StairCanvasTool.DimHorizontal)
		{
			if (WXmeKYDiXRl != StairCanvasTool.DimVertical)
			{
				double num = point_6.X - point_5.X;
				double num2 = point_6.Y - point_5.Y;
				double num3 = Math.Sqrt(num * num + num2 * num2);
				if (!(num3 >= 1E-06))
				{
					return;
				}
				double num4 = (0.0 - num2) / num3;
				double num5 = num / num3;
				double num6 = (point_7.X - point_5.X) * num4 + (point_7.Y - point_5.Y) * num5;
				point_8 = new Point(point_5.X + num4 * num6, point_5.Y + num5 * num6);
				point_9 = new Point(point_6.X + num4 * num6, point_6.Y + num5 * num6);
				a = num3;
			}
			else
			{
				point_8 = new Point(point_7.X, point_5.Y);
				point_9 = new Point(point_7.X, point_6.Y);
				a = Math.Abs(point_6.Y - point_5.Y);
			}
		}
		else
		{
			point_8 = new Point(point_5.X, point_7.Y);
			point_9 = new Point(point_6.X, point_7.Y);
			a = Math.Abs(point_6.X - point_5.X);
		}
		drawingContext_0.DrawLine(E8jeEGimQod, tiCea4okhdv(point_5), tiCea4okhdv(point_8));
		drawingContext_0.DrawLine(E8jeEGimQod, tiCea4okhdv(point_6), tiCea4okhdv(point_9));
		drawingContext_0.DrawLine(moSeEvhYZmV, tiCea4okhdv(point_8), tiCea4okhdv(point_9));
		Point val = tiCea4okhdv(new Point((point_8.X + point_9.X) / 2.0, (point_8.Y + point_9.Y) / 2.0));
		FormattedText formattedText = new FormattedText(Math.Round(a).ToString("0", CultureInfo.InvariantCulture), CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, Font, 12.0, moSeEvhYZmV.Brush, 1.0);
		drawingContext_0.DrawText(formattedText, new Point(val.X - formattedText.Width / 2.0, val.Y - formattedText.Height - 2.0));
	}

	private string ToolHint()
	{
		string text = ((!SnapEnabled) ? string.Empty : " (bắt điểm - giữ Ctrl để tắt)");
		switch (WXmeKYDiXRl)
		{
		case StairCanvasTool.PartTag:
			return "TAG CẤU KIỆN: " + ((I6FeECAbsQR.Count == 0) ? "rê chuột chọn cấu kiện (tô cam) rồi bấm" : "chọn vị trí chữ") + " · nội dung lấy từ mô hình · Esc: thoát";
		default:
			return string.Empty;
		case StairCanvasTool.DimHorizontal:
		case StairCanvasTool.DimVertical:
		case StairCanvasTool.DimAligned:
		{
			string text2;
			if (WXmeKYDiXRl == StairCanvasTool.DimHorizontal)
			{
				text2 = "DIM NGANG";
			}
			else
			{
				text2 = ((WXmeKYDiXRl != StairCanvasTool.DimVertical) ? "DIM XIÊN" : "DIM DỌC");
			}
			string text3 = text2;
			string? text4;
			if (I6FeECAbsQR.Count != 0)
			{
				text4 = ((I6FeECAbsQR.Count != 1) ? "chọn vị trí đường dim" : ("chọn điểm thứ hai" + text));
			}
			else
			{
				text4 = "chọn điểm thứ nhất" + text;
			}
			return text3 + ": " + text4 + " · Esc: thoát";
		}
		case StairCanvasTool.Note:
			return "GHI CHÚ: " + ((I6FeECAbsQR.Count == 0) ? ("chọn điểm mũi tên chỉ vào" + text) : "chọn vị trí chữ") + " · Esc: thoát";
		case StairCanvasTool.Text:
			return "CHỮ: chọn vị trí đặt chữ (căn trái) · Esc: thoát";
		case StairCanvasTool.Level:
			return "CAO ĐỘ: chọn điểm đỉnh tam giác" + text + " · Esc: thoát";
		case StairCanvasTool.CropRegion:
			return "KHUNG CẮT VÙNG NHÌN: " + ((I6FeECAbsQR.Count != 0) ? "chọn góc đối diện" : "chọn góc thứ nhất") + " - chỉ giữ cấu kiện trong khung · Esc: thoát";
		}
	}

	private void JnJeK6KUARa(DrawingContext drawingContext_0, string string_2)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(string_2))
		{
			FormattedText formattedText = new FormattedText(string_2, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, Font, 11.5, Brushes.White, 1.0);
			Rect rectangle = new Rect(8.0, ActualHeight - formattedText.Height - 14.0, formattedText.Width + 12.0, formattedText.Height + 6.0);
			drawingContext_0.DrawRoundedRectangle(pcAeErJB9nv, null, rectangle, 3.0, 3.0);
			drawingContext_0.DrawText(formattedText, new Point(rectangle.Left + 6.0, rectangle.Top + 3.0));
		}
	}

	private StairPartHitRegion iDOeKrl0Mog(Point point_5)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (RiheKFNrId2 != null && TFBeKKjLI6E > 0.0)
		{
			Point p = PH3eaEcIHCl(point_5);
			double tol = 3.0 / TFBeKKjLI6E;
			StairPartHitRegion stairPartHitRegion = null;
			{
				foreach (StairPartHitRegion partHit in RiheKFNrId2.PartHits)
				{
					if (!string.IsNullOrEmpty(partHit.Mark) && partHit.Contains(p, tol) && (stairPartHitRegion == null || partHit.Area < stairPartHitRegion.Area))
					{
						stairPartHitRegion = partHit;
					}
				}
				return stairPartHitRegion;
			}
		}
		return null;
	}

	private System.Windows.Point? l0ieKX4taAt(Point point_5)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (BHceEMmpL17 == null || !(TFBeKKjLI6E > 0.0))
		{
			return null;
		}
		return BHceEMmpL17.Nearest(PH3eaEcIHCl(point_5), 12.0 / TFBeKKjLI6E);
	}

	static StairDrawingCanvas()
	{
		Font = new Typeface(new FontFamily("Arial"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		viMeEmMtoNR = "{Mark} - {Spec}";
		NseeEbeWklM = u4veKbMK72r(Color.FromRgb(byte.MaxValue, 140, 0), 1.2, bool_6: false);
		moSeEvhYZmV = u4veKbMK72r(Color.FromRgb(30, 111, byte.MaxValue), 1.5, bool_6: true);
		bRoeEBq29Bo = u4veKbMK72r(Color.FromRgb(30, 111, byte.MaxValue), 1.2, bool_6: true);
		E8jeEGimQod = u4veKbMK72r(Color.FromRgb(208, 32, 144), 1.0, bool_6: true);
		cxDeEhEYxZ0 = u4veKbMK72r(Color.FromRgb(0, 168, 64), 1.6, bool_6: false);
		yO6eEwKuRcg = u4veKbMK72r(Color.FromRgb(224, 106, 0), 1.2, bool_6: true);
		F8eeEQyGu3t = mGgeKvMGQoN(Color.FromArgb(34, byte.MaxValue, 140, 0));
		ixPeE65QwJH = mGgeKvMGQoN(Color.FromArgb(30, 30, 111, byte.MaxValue));
		pcAeErJB9nv = mGgeKvMGQoN(Color.FromArgb(224, 32, 34, 40));
	}

	[CompilerGenerated]
	private bool dmbeK2aFH64(StairAnnotation stairAnnotation_3)
	{
		return stairAnnotation_3.Key == xUkeKttHMje;
	}

	[CompilerGenerated]
	internal static string AwAeKfNvyHr(double double_1)
	{
		return Math.Round(double_1).ToString("+0;-0;0", CultureInfo.InvariantCulture) + " mm";
	}

	[CompilerGenerated]
	internal static MenuItem HKXeKI2t9vl(ItemsControl itemsControl_0, object object_2, Action action_0, bool bool_6 = true)
	{
		MenuItem menuItem = new MenuItem
		{
			Header = object_2,
			IsEnabled = bool_6
		};
		if (action_0 != null)
		{
			menuItem.Click += (object sender, RoutedEventArgs e) =>
			{
				action_0();
			};
		}
		itemsControl_0.Items.Add(menuItem);
		return menuItem;
	}

	[CompilerGenerated]
	private void UJdeKyAy5ti()
	{
		Tool = StairCanvasTool.DimHorizontal;
	}

	[CompilerGenerated]
	private void jxleKSSPb8f()
	{
		Tool = StairCanvasTool.DimVertical;
	}

	[CompilerGenerated]
	private void dnLeKWlVW0q()
	{
		Tool = StairCanvasTool.DimAligned;
	}

	[CompilerGenerated]
	private void TKjeK827mIC()
	{
		Tool = StairCanvasTool.Note;
	}

	[CompilerGenerated]
	private void NsReK55WNF9()
	{
		Tool = StairCanvasTool.Text;
	}

	[CompilerGenerated]
	private void DlDeKu7Bj3W()
	{
		Tool = StairCanvasTool.Level;
	}

	[CompilerGenerated]
	private void QhfeK1LiL1H()
	{
		Tool = StairCanvasTool.PartTag;
	}

	[CompilerGenerated]
	private void myleK7xw0bi()
	{
		Q0KeKLryWvM("Hiện lại chú thích đã ẩn", StairAnnotationEditHelper.GyPe7ebrv92);
	}

	[CompilerGenerated]
	private void GXFeKOJsuN3()
	{
		Q0KeKLryWvM("Khôi phục chú thích tự động", StairAnnotationEditHelper.JgGe7lT8pPi);
	}

	[CompilerGenerated]
	private void EVreKqrTken()
	{
		Q0KeKLryWvM("Xóa chú thích thêm tay", StairAnnotationEditHelper.spEe7MajB9u);
	}

	internal static bool PmtjY9QZAYj59pPi6ytt()
	{
		return RxxxTrQZkOJyRnt5gDkJ == null;
	}
}
