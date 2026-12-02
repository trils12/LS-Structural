using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public class MongBangPlanCanvas : FrameworkElement
{
	private sealed class cXxpGeRJG8b1yOEbuMuL
	{
		public MongBangStripModel dKHRJhmjUcy;

		public double StartX;

		public double StartY;

		public double EndX;

		public double EndY;

		public double Ux;

		public double Uy;

		public double Lx;

		public double Ly;

		public double Length;

		public double B1;

		public double B2;

		public double BeamWidth;

		public List<Point> dvDRJwbmnT1;

		internal static object Qyn9q42iANqwwDmIGVVA;

		internal static bool FxOh5M2iFvNZltvxG7xM()
		{
			return Qyn9q42iANqwwDmIGVVA == null;
		}
	}

	private sealed class mc6HTeRJQsXH886ALRhZ
	{
		public MongBangPlanColumn Column;

		public double HoiRJ61DHpb;

		public double XyvRJrUDXvd;

		public double Pc7RJX0RTeY;

		public double SPdRJ0NTWqU;

		public bool smRRJ25yG2v;

		private static object PNwLZ02idFQNKP7DYlvh;

		internal static bool mAvBax2ipvwoFinmJM8c()
		{
			return PNwLZ02idFQNKP7DYlvh == null;
		}
	}

	private sealed class IoS1bbRJf5rSBYBJBXLZ
	{
		public Point P1;

		public Point qSARJIKPN9y;

		public double M0xRJyV0bOm;

		public double SYcRJSI5xUJ;

		public double CQWRJWMC5fr;

		public double kZFRJ8cyA0y;

		internal static object bq65mL2izW6m6MgXSNQ3;

		internal static bool YXggmO2eVmGII7Y3T1yC()
		{
			return bq65mL2izW6m6MgXSNQ3 == null;
		}
	}

	private sealed class G8XeUxRJ5EK1yTeHRWVV
	{
		public Point vnFRJuc7doF;

		public MongBangOsnapModes Mode;

		public string Label;

		public double lw0RJ1ZDoNw;

		internal static object srVhTF2escRVSK6QXwAU;

		internal static bool JB0KBt2eHw00RPuOyTgp()
		{
			return srVhTF2escRVSK6QXwAU == null;
		}
	}

	private sealed class VD8ORVRJ7CZQYTrs51bb
	{
		public Point xvjRJORIP1c;

		public Point e5eRJqfTXXP;

		private static object e1sjQL2eL8NTJ6eMCq2l;

		internal static bool h9wPsv2eCEr8KrXB0XGy()
		{
			return e1sjQL2eL8NTJ6eMCq2l == null;
		}
	}

	private sealed class kGroCFRJgIG5omhsOfmY
	{
		public Point P1;

		public Point qGZRJasHHwP;

		public string Name;

		internal static object Ds5bAm2eeBSpbNB7xibO;

		internal static bool KIXBvp2elP3FwuaEf3Sb()
		{
			return Ds5bAm2eeBSpbNB7xibO == null;
		}
	}

	private sealed class vtqmjaRJKGdEqPx7UL13
	{
		public cXxpGeRJG8b1yOEbuMuL Sa9RJEPHf0n;

		public bool BJ3RJ4r8Kvd;

		public Point jpQRJonnm3R;

		public Point kZZRJkvMlpw;

		public Point S2eRJAZhXjh;

		public Point CSXRJFp2CjR;

		public Point aQ6RJY6f5Ym;

		public double lwkRJdFPA8W;

		public double qfQRJpSL5Qb;

		internal static object MMyf7k2e9tiBenXX0HXV;

		internal static bool CtCn0P2exyXO7oirHHvi()
		{
			return MMyf7k2e9tiBenXX0HXV == null;
		}
	}

	public static readonly DependencyProperty FnPieCLei1l;

	public static readonly DependencyProperty AEFiei4KRKk;

	public static readonly DependencyProperty OwqieeoLev2;

	public static readonly DependencyProperty Cs2ielyiW3Z;

	private MongBangPlanData MrRieMI5ITC;

	private MongBangStripModel IFvie9hkw9x;

	private readonly HashSet<MongBangStripModel> cIPiex50AQ6 = new HashSet<MongBangStripModel>();

	private readonly List<cXxpGeRJG8b1yOEbuMuL> R5Uiemu6sCN = new List<cXxpGeRJG8b1yOEbuMuL>();

	private readonly List<mc6HTeRJQsXH886ALRhZ> mg9iejGUrxR = new List<mc6HTeRJQsXH886ALRhZ>();

	private readonly List<Point> dqHieNYAokv = new List<Point>();

	private readonly List<Point> cGHiecbG572 = new List<Point>();

	private readonly List<Point> B3bieTus50F = new List<Point>();

	private readonly List<Point> CFHie3Bhrrq = new List<Point>();

	private readonly List<IoS1bbRJf5rSBYBJBXLZ> eBlieZC7p4F = new List<IoS1bbRJf5rSBYBJBXLZ>();

	private double CrvieP6wuUE = 0.05;

	private double p7SieR5nvoR = 80.0;

	private double GBmieJ4U1vA = 420.0;

	private double vSqieDL7xBY = 1.0;

	private bool g15iebUwIln;

	private bool JjZieviONSc;

	private bool zZ0ieBTPhfI;

	private Point L0iieGDBwwk;

	private Point c23iehGRFTF;

	private double xixiewZCaxs;

	private double KSZieQvMWCq;

	private bool HWmie6ZTqI3;

	private Point i1nierehaxt;

	private cXxpGeRJG8b1yOEbuMuL XqEieXjpjAL;

	private mc6HTeRJQsXH886ALRhZ F6Eie01sr9W;

	private int hSUie2yJh6s = -1;

	private bool qOTiefK4OdG;

	private Point xShieIWkV2G;

	private Point bAQiey5HuRV;

	private string m3VieSSGxpw = string.Empty;

	private int ak3ieW36tFV = -1;

	private Point pa7ie89yGh2;

	private Point WZRie5mI85M;

	private G8XeUxRJ5EK1yTeHRWVV QybieuWn07J;

	private readonly List<VD8ORVRJ7CZQYTrs51bb> DAmie1cElbw = new List<VD8ORVRJ7CZQYTrs51bb>();

	private bool rA5ie7jrvXx;

	private Point uqHieOXXsrM;

	private Point iVxieqXb14m;

	private bool UZxiegj1IFF;

	private Point fTbieakOpHP;

	private Point i9YieKRmjr5;

	private string buUieErNGpl = string.Empty;

	private readonly List<kGroCFRJgIG5omhsOfmY> e5Pie4goBt4 = new List<kGroCFRJgIG5omhsOfmY>();

	private kGroCFRJgIG5omhsOfmY mfiieouMSEc;

	private vtqmjaRJKGdEqPx7UL13 d9Ziek5OrF8;

	private object rxbieA9TMQI;

	private double CaRieFY0c2a = -1.0;

	[CompilerGenerated]
	private Action<MongBangStripModel, bool> l7fieY0rPdQ;

	[CompilerGenerated]
	private Action<MongBangStripModel> kSNiedtfAWg;

	[CompilerGenerated]
	private Action<MongBangPlanColumn> boNieplKWDY;

	[CompilerGenerated]
	private Action<Point, Point> DYpietm99DV;

	[CompilerGenerated]
	private Action<Point, Point> mrliez4pMt0;

	[CompilerGenerated]
	private Action<MongBangStripModel, Point, Point> SoRilVJuTY6;

	[CompilerGenerated]
	private Action<MongBangPlanColumn, bool> TaailnHJHDb;

	[CompilerGenerated]
	private Action<string> ntNilsiqR7d;

	private static readonly Typeface DJ8ilHmmwLm;

	private static readonly Typeface JfkilUeEt7t;

	private static readonly Brush CanvasBgBrush;

	private static readonly Brush Td3ilLWedVT;

	private static readonly Brush XfEilCaC5kH;

	private static readonly Brush ggYilibC9w8;

	private static readonly Brush CExilexSTQ3;

	private static readonly Brush W7pilld5CSA;

	private static readonly Brush u0XilMq6CFM;

	private static readonly Brush H90il9XL44c;

	private static readonly Brush ydDilxpEbKd;

	private static readonly Brush yuTilmANBLQ;

	private static readonly Brush Ij5ilj7VvXc;

	private static readonly Brush TextPrimaryBrush;

	private static readonly Brush TextMutedBrush;

	private static readonly Brush F97ilNnrexG;

	private static readonly Brush RKmilcoh4mC;

	private static readonly Brush CVkilTn4FXc;

	private static readonly Brush MKqil3WZ3OO;

	private static readonly Brush icJilZTJT2j;

	private static readonly Brush uyVilPQjBcE;

	private static readonly Brush JeVilR8cBaE;

	private static readonly Brush XC4ilJUv1Tk;

	private static readonly Brush w5NilDsoe4K;

	private static readonly Brush olNilbjs1Mn;

	private static readonly Brush Cr4ilvpjwBs;

	private static readonly Brush Wd2ilB9fupF;

	private static readonly Brush CWBilG0VVdT;

	private static readonly Pen n8xilhCBko7;

	private static readonly Pen cPvilwLf9r9;

	private static readonly Pen dEAilQvdA8T;

	private static readonly Pen YOiil6N1p2x;

	private static readonly Pen hJmilr7G78v;

	private static readonly Pen VjmilXtncdX;

	private static readonly Pen kS7il0KSvWK;

	private static readonly Pen wLUil2g75aQ;

	private static readonly Pen cH4ilfXVarO;

	private static readonly Pen Q71ilIrdZ9U;

	private static readonly Pen mJtilyr7aLv;

	private static readonly Pen Yt7ilSeJRPu;

	private static readonly Pen p1RilWiB2YW;

	private static readonly Pen x2mil8yNXbY;

	private static readonly Pen Nsyil5fn0bH;

	private static readonly Pen ffpiluYRl0F;

	private static readonly Pen fuPil1v9vyv;

	private static readonly Pen sJJil7UNO5i;

	private static readonly Pen fq7ilOuxbJE;

	private static readonly Pen wtKilq4kOMQ;

	private static readonly Pen FJVilgS9C4Q;

	private static readonly Brush bqKilahmUoo;

	private static readonly Brush tmnilKojkEu;

	private static readonly Brush dwRilEhtMVG;

	private static readonly Brush MCail4YCIqX;

	private static readonly Brush oKmilo4wda3;

	private static readonly Pen VVsilk327ph;

	private static readonly Pen brEilA83X4S;

	private static readonly Pen DeoilFZ2YpY;

	private static readonly Pen zk4ilYNasfo;

	private static readonly Pen VnQildPD1pM;

	private static readonly Pen L5TilpotsLi;

	private static readonly Pen mwBilttIWU3;

	private static readonly Pen SXdilzijrii;

	private static readonly Pen qWfiMV5gjhK;

	internal static object Ck80jmwziFoOIENklKW6;

	public MongBangPlanToolMode ToolMode
	{
		get
		{
			return (MongBangPlanToolMode)((DependencyObject)this).GetValue(FnPieCLei1l);
		}
		set
		{
			((DependencyObject)this).SetValue(FnPieCLei1l, (object)value);
		}
	}

	public bool IsOsnapEnabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(AEFiei4KRKk);
		}
		set
		{
			((DependencyObject)this).SetValue(AEFiei4KRKk, (object)value);
		}
	}

	public MongBangOsnapModes OsnapModes
	{
		get
		{
			return (MongBangOsnapModes)((DependencyObject)this).GetValue(OwqieeoLev2);
		}
		set
		{
			((DependencyObject)this).SetValue(OwqieeoLev2, (object)value);
		}
	}

	public bool IsOrthoEnabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(Cs2ielyiW3Z);
		}
		set
		{
			((DependencyObject)this).SetValue(Cs2ielyiW3Z, (object)value);
		}
	}

	public event Action<MongBangStripModel, bool> StripClicked
	{
		[CompilerGenerated]
		add
		{
			Action<MongBangStripModel, bool> action = l7fieY0rPdQ;
			Action<MongBangStripModel, bool> action2;
			do
			{
				action2 = action;
				Action<MongBangStripModel, bool> value2 = (Action<MongBangStripModel, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref l7fieY0rPdQ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<MongBangStripModel, bool> action = l7fieY0rPdQ;
			Action<MongBangStripModel, bool> action2;
			do
			{
				action2 = action;
				Action<MongBangStripModel, bool> value2 = (Action<MongBangStripModel, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref l7fieY0rPdQ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<MongBangStripModel> StripDoubleClicked
	{
		[CompilerGenerated]
		add
		{
			Action<MongBangStripModel> action = kSNiedtfAWg;
			Action<MongBangStripModel> action2;
			do
			{
				action2 = action;
				Action<MongBangStripModel> value2 = (Action<MongBangStripModel>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref kSNiedtfAWg, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<MongBangStripModel> action = kSNiedtfAWg;
			Action<MongBangStripModel> action2;
			do
			{
				action2 = action;
				Action<MongBangStripModel> value2 = (Action<MongBangStripModel>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref kSNiedtfAWg, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<MongBangPlanColumn> ColumnSupportClicked
	{
		[CompilerGenerated]
		add
		{
			Action<MongBangPlanColumn> action = boNieplKWDY;
			Action<MongBangPlanColumn> action2;
			do
			{
				action2 = action;
				Action<MongBangPlanColumn> value2 = (Action<MongBangPlanColumn>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref boNieplKWDY, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<MongBangPlanColumn> action = boNieplKWDY;
			Action<MongBangPlanColumn> action2;
			do
			{
				action2 = action;
				Action<MongBangPlanColumn> value2 = (Action<MongBangPlanColumn>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref boNieplKWDY, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Point, Point> StripLengthPicked
	{
		[CompilerGenerated]
		add
		{
			Action<Point, Point> action = DYpietm99DV;
			Action<Point, Point> action2;
			do
			{
				action2 = action;
				Action<Point, Point> value2 = (Action<Point, Point>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref DYpietm99DV, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Point, Point> action = DYpietm99DV;
			Action<Point, Point> action2;
			do
			{
				action2 = action;
				Action<Point, Point> value2 = (Action<Point, Point>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref DYpietm99DV, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Point, Point> NewStripDrawn
	{
		[CompilerGenerated]
		add
		{
			Action<Point, Point> action = mrliez4pMt0;
			Action<Point, Point> action2;
			do
			{
				action2 = action;
				Action<Point, Point> value2 = (Action<Point, Point>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref mrliez4pMt0, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Point, Point> action = mrliez4pMt0;
			Action<Point, Point> action2;
			do
			{
				action2 = action;
				Action<Point, Point> value2 = (Action<Point, Point>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref mrliez4pMt0, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<MongBangStripModel, Point, Point> StripExtendedOrTrimmed
	{
		[CompilerGenerated]
		add
		{
			Action<MongBangStripModel, Point, Point> action = SoRilVJuTY6;
			Action<MongBangStripModel, Point, Point> action2;
			do
			{
				action2 = action;
				Action<MongBangStripModel, Point, Point> value2 = (Action<MongBangStripModel, Point, Point>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref SoRilVJuTY6, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<MongBangStripModel, Point, Point> action = SoRilVJuTY6;
			Action<MongBangStripModel, Point, Point> action2;
			do
			{
				action2 = action;
				Action<MongBangStripModel, Point, Point> value2 = (Action<MongBangStripModel, Point, Point>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref SoRilVJuTY6, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<MongBangPlanColumn, bool> ColumnRemoveRequested
	{
		[CompilerGenerated]
		add
		{
			Action<MongBangPlanColumn, bool> action = TaailnHJHDb;
			Action<MongBangPlanColumn, bool> action2;
			do
			{
				action2 = action;
				Action<MongBangPlanColumn, bool> value2 = (Action<MongBangPlanColumn, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref TaailnHJHDb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<MongBangPlanColumn, bool> action = TaailnHJHDb;
			Action<MongBangPlanColumn, bool> action2;
			do
			{
				action2 = action;
				Action<MongBangPlanColumn, bool> value2 = (Action<MongBangPlanColumn, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref TaailnHJHDb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string> CanvasHintChanged
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = ntNilsiqR7d;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref ntNilsiqR7d, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = ntNilsiqR7d;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref ntNilsiqR7d, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private static Pen paKiCA6frGF(Color color_0, double double_7, double[] double_8 = null)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		Pen pen = new Pen(solidColorBrush, double_7)
		{
			StartLineCap = PenLineCap.Round,
			EndLineCap = PenLineCap.Round,
			LineJoin = PenLineJoin.Round
		};
		if (double_8 != null)
		{
			pen.DashStyle = new DashStyle(double_8, 0.0);
		}
		((Freezable)pen).Freeze();
		return pen;
	}

	private static Brush FfCiCF0l8C5(Color color_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	public MongBangPlanCanvas()
	{
		ClipToBounds = true;
		Focusable = true;
		FocusVisualStyle = null;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			try
			{
				vSqieDL7xBY = VisualTreeHelper.GetDpi(this).PixelsPerDip;
			}
			catch
			{
				vSqieDL7xBY = 1.0;
			}
			if (vSqieDL7xBY <= 0.0)
			{
				vSqieDL7xBY = 1.0;
			}
		};
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			Size previousSize = e.PreviousSize;
			if (previousSize.Width >= 10.0)
			{
				previousSize = e.PreviousSize;
				if (previousSize.Height >= 10.0)
				{
					goto IL_003a;
				}
			}
			p7EiiejVls0();
			goto IL_003a;
			IL_003a:
			InvalidateVisual();
		};
	}

	private static void B1wiCYc4WlM(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is MongBangPlanCanvas mongBangPlanCanvas2)
		{
			mongBangPlanCanvas2.DPliCp7iCna((MongBangPlanToolMode)e.NewValue);
		}
	}

	private static void mEBiCddbbun(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is MongBangPlanCanvas mongBangPlanCanvas2)
		{
			mongBangPlanCanvas2.cNWiCtdvAih();
		}
	}

	private void DPliCp7iCna(MongBangPlanToolMode mongBangPlanToolMode_0)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		qOTiefK4OdG = false;
		m3VieSSGxpw = string.Empty;
		ak3ieW36tFV = -1;
		QybieuWn07J = null;
		DAmie1cElbw.Clear();
		rA5ie7jrvXx = false;
		UZxiegj1IFF = false;
		buUieErNGpl = string.Empty;
		mfiieouMSEc = null;
		d9Ziek5OrF8 = null;
		if (IsMouseCaptured)
		{
			ReleaseMouseCapture();
		}
		if (mongBangPlanToolMode_0 != MongBangPlanToolMode.Select)
		{
			F6Eie01sr9W = null;
			XqEieXjpjAL = null;
			hSUie2yJh6s = -1;
			if (mongBangPlanToolMode_0 == MongBangPlanToolMode.PickStripLength && IFvie9hkw9x == null)
			{
				Cursor = Cursors.Arrow;
				Uc7iiVjxHmA("Chưa chọn tuyến móng nào để Pick chiều dài. Hãy chọn 1 tuyến trước.");
				((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					if (ToolMode == MongBangPlanToolMode.PickStripLength && IFvie9hkw9x == null)
					{
						OBviiLojjwj();
					}
				}), Array.Empty<object>());
				InvalidateVisual();
				return;
			}
			Cursor = Cursors.Cross;
			Focus();
			if (mongBangPlanToolMode_0 != MongBangPlanToolMode.PickStripLength)
			{
				if (mongBangPlanToolMode_0 != MongBangPlanToolMode.DrawNewStrip)
				{
					if (mongBangPlanToolMode_0 != MongBangPlanToolMode.ExtendTrim)
					{
						if (mongBangPlanToolMode_0 == MongBangPlanToolMode.RemoveSupport)
						{
							Uc7iiVjxHmA("BỎ GỐI CỘT — Click cột để bỏ khỏi tuyến | Shift+Click: Xóa khỏi Mặt bằng (Chuột phải / ESC: Thoát)");
						}
					}
					else
					{
						Uc7iiVjxHmA("EXTEND/TRIM — Bước 1: Click chọn cạnh biên chuẩn (Mép móng giao, Cạnh cột, Lưới trục)");
					}
				}
				else
				{
					Uc7iiVjxHmA("Pick điểm đầu để kẻ tuyến móng mới (F3: OSNAP | F8: Ortho | ESC/Chuột phải: Hủy)");
				}
			}
			else
			{
				Uc7iiVjxHmA("Pick điểm đầu khóa trên tim tuyến móng (F3: OSNAP | ESC/Chuột phải: Hủy)");
			}
			if (HWmie6ZTqI3)
			{
				dSkiiZhN3uR(i1nierehaxt);
			}
		}
		else
		{
			Cursor = Cursors.Arrow;
			Uc7iiVjxHmA(fxaiCz3yYPi());
		}
		InvalidateVisual();
	}

	private void cNWiCtdvAih()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (HWmie6ZTqI3 && (ToolMode != MongBangPlanToolMode.Select || ak3ieW36tFV >= 0))
		{
			dSkiiZhN3uR(i1nierehaxt);
		}
		InvalidateVisual();
	}

	private string fxaiCz3yYPi()
	{
		string value = (IsOsnapEnabled ? "OSNAP: Bật" : "OSNAP: Tắt");
		string value2 = (IsOrthoEnabled ? "Ortho: Bật" : "Ortho: Tắt");
		return $"Chọn tuyến / Kéo 2 đầu mút cyan để chỉnh dài | Click cột bật/tắt gối | {value} (F3) | {value2} (F8)";
	}

	private void Uc7iiVjxHmA(string string_2)
	{
		ntNilsiqR7d?.Invoke(string_2 ?? string.Empty);
	}

	public void K9IiinGstU3()
	{
		if (ToolMode != MongBangPlanToolMode.PickStripLength)
		{
			ToolMode = MongBangPlanToolMode.PickStripLength;
		}
		else
		{
			DPliCp7iCna(MongBangPlanToolMode.PickStripLength);
		}
		Focus();
	}

	public void XokiisDb7Lf()
	{
		if (ToolMode != MongBangPlanToolMode.DrawNewStrip)
		{
			ToolMode = MongBangPlanToolMode.DrawNewStrip;
		}
		else
		{
			DPliCp7iCna(MongBangPlanToolMode.DrawNewStrip);
		}
		Focus();
	}

	public void mUviiHlLeoj()
	{
		if (ToolMode != MongBangPlanToolMode.ExtendTrim)
		{
			ToolMode = MongBangPlanToolMode.ExtendTrim;
		}
		else
		{
			DPliCp7iCna(MongBangPlanToolMode.ExtendTrim);
		}
		Focus();
	}

	public void Y8QiiU2Wb59()
	{
		if (ToolMode != MongBangPlanToolMode.RemoveSupport)
		{
			ToolMode = MongBangPlanToolMode.RemoveSupport;
		}
		else
		{
			DPliCp7iCna(MongBangPlanToolMode.RemoveSupport);
		}
		Focus();
	}

	public void OBviiLojjwj()
	{
		qOTiefK4OdG = false;
		m3VieSSGxpw = string.Empty;
		ak3ieW36tFV = -1;
		QybieuWn07J = null;
		DAmie1cElbw.Clear();
		rA5ie7jrvXx = false;
		UZxiegj1IFF = false;
		buUieErNGpl = string.Empty;
		mfiieouMSEc = null;
		d9Ziek5OrF8 = null;
		F6Eie01sr9W = null;
		if (IsMouseCaptured)
		{
			ReleaseMouseCapture();
		}
		if (ToolMode != MongBangPlanToolMode.Select)
		{
			ToolMode = MongBangPlanToolMode.Select;
			return;
		}
		Cursor = Cursors.Arrow;
		Uc7iiVjxHmA(fxaiCz3yYPi());
		InvalidateVisual();
	}

	public void p58iiCDlXHZ(MongBangPlanData mongBangPlanData_1, MongBangStripModel akwrFHC4PUYRcdoe76H6_1, IList<MongBangStripModel> ilist_0, bool bool_7)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !e0WiiiqP52m(MrRieMI5ITC);
		bool flag2 = e0WiiiqP52m(mongBangPlanData_1);
		MrRieMI5ITC = mongBangPlanData_1;
		IFvie9hkw9x = akwrFHC4PUYRcdoe76H6_1;
		ak3ieW36tFV = -1;
		hSUie2yJh6s = -1;
		cIPiex50AQ6.Clear();
		if (ilist_0 != null)
		{
			foreach (MongBangStripModel item in ilist_0)
			{
				if (item != null)
				{
					cIPiex50AQ6.Add(item);
				}
			}
		}
		qOAii0tLALt();
		LHrii28w19m();
		rxbieA9TMQI = null;
		if (bool_7 || (flag & flag2))
		{
			p7EiiejVls0();
		}
		mfiieouMSEc = null;
		d9Ziek5OrF8 = null;
		if (HWmie6ZTqI3 && (ToolMode != MongBangPlanToolMode.Select || ak3ieW36tFV >= 0))
		{
			dSkiiZhN3uR(i1nierehaxt);
		}
		InvalidateVisual();
	}

	private static bool e0WiiiqP52m(MongBangPlanData mongBangPlanData_1)
	{
		if (mongBangPlanData_1 == null)
		{
			return false;
		}
		if ((mongBangPlanData_1.Strips == null || mongBangPlanData_1.Strips.Count <= 0) && (mongBangPlanData_1.Columns == null || mongBangPlanData_1.Columns.Count <= 0))
		{
			if (mongBangPlanData_1.Grids == null)
			{
				return false;
			}
			return mongBangPlanData_1.Grids.Count > 0;
		}
		return true;
	}

	public void p7EiiejVls0()
	{
		if (ActualWidth >= 20.0 && !(ActualHeight < 20.0))
		{
			if (!e0WiiiqP52m(MrRieMI5ITC))
			{
				double num = Math.Max(40.0, ActualWidth - 84.0);
				double num2 = Math.Max(40.0, ActualHeight - 84.0);
				CrvieP6wuUE = Math.Max(0.01, Math.Min(0.15, Math.Min(num / 12000.0, num2 / 9000.0)));
				p7SieR5nvoR = 0.5 * ActualWidth - 5000.0 * CrvieP6wuUE;
				GBmieJ4U1vA = 0.5 * ActualHeight + 4000.0 * CrvieP6wuUE;
				rxbieA9TMQI = null;
				InvalidateVisual();
			}
			else
			{
				qP7iiYVBw82(out var double_, out var double_2, out var double_3, out var double_4);
				double num3 = Math.Max(2000.0, double_3 - double_);
				double num4 = Math.Max(2000.0, double_4 - double_2);
				double num5 = Math.Max(40.0, ActualWidth - 92.0);
				double val = Math.Min(val2: Math.Max(40.0, ActualHeight - 92.0) / num4, val1: num5 / num3);
				val = Math.Max(0.001, Math.Min(2.5, val));
				double num6 = 0.5 * (double_ + double_3);
				double num7 = 0.5 * (double_2 + double_4);
				CrvieP6wuUE = val;
				p7SieR5nvoR = 0.5 * ActualWidth - num6 * CrvieP6wuUE;
				GBmieJ4U1vA = 0.5 * ActualHeight + num7 * CrvieP6wuUE;
				rxbieA9TMQI = null;
				InvalidateVisual();
			}
		}
	}

	private Point v0tiil2vnRG(double double_7, double double_8)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return new Point(double_7 * CrvieP6wuUE, (0.0 - double_8) * CrvieP6wuUE);
	}

	private Point S(double xMm, double yMm)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		return new Point(xMm * CrvieP6wuUE + p7SieR5nvoR, (0.0 - yMm) * CrvieP6wuUE + GBmieJ4U1vA);
	}

	private Point W(Point screenPt)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		return new Point((screenPt.X - p7SieR5nvoR) / CrvieP6wuUE, (0.0 - (screenPt.Y - GBmieJ4U1vA)) / CrvieP6wuUE);
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseWheel(e);
		Point position = e.GetPosition(this);
		Point val = W(position);
		double num = ((e.Delta <= 0) ? 0.8474576271186441 : 1.18);
		double crvieP6wuUE = Math.Max(0.001, Math.Min(4.0, CrvieP6wuUE * num));
		CrvieP6wuUE = crvieP6wuUE;
		p7SieR5nvoR = position.X - val.X * CrvieP6wuUE;
		GBmieJ4U1vA = position.Y + val.Y * CrvieP6wuUE;
		if (HWmie6ZTqI3 && (ToolMode != MongBangPlanToolMode.Select || ak3ieW36tFV >= 0))
		{
			dSkiiZhN3uR(position);
		}
		InvalidateVisual();
		e.Handled = true;
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		Focus();
		Point position = e.GetPosition(this);
		HWmie6ZTqI3 = true;
		i1nierehaxt = position;
		if (e.ChangedButton != MouseButton.Middle)
		{
			if (ToolMode != MongBangPlanToolMode.Select)
			{
				if (e.ChangedButton != MouseButton.Right)
				{
					if (e.ChangedButton == MouseButton.Left)
					{
						YaAii9k76Q4(position);
						e.Handled = true;
					}
				}
				else
				{
					zZ0ieBTPhfI = true;
					L0iieGDBwwk = position;
					c23iehGRFTF = position;
					xixiewZCaxs = p7SieR5nvoR;
					KSZieQvMWCq = GBmieJ4U1vA;
					CaptureMouse();
					e.Handled = true;
				}
				return;
			}
			Point point_ = W(position);
			if (e.ClickCount == 2 && e.ChangedButton == MouseButton.Left)
			{
				JjZieviONSc = false;
				cXxpGeRJG8b1yOEbuMuL cXxpGeRJG8b1yOEbuMuL2 = WXOiiXXGc9W(point_);
				if (cXxpGeRJG8b1yOEbuMuL2 != null)
				{
					kSNiedtfAWg?.Invoke(cXxpGeRJG8b1yOEbuMuL2.dKHRJhmjUcy);
				}
				else
				{
					p7EiiejVls0();
				}
				e.Handled = true;
			}
			else if (e.ChangedButton != MouseButton.Right)
			{
				if (e.ChangedButton == MouseButton.Left)
				{
					int num = uKBii6vPYVb(position, out var point_2, out var point_3);
					if (num < 0)
					{
						L0iieGDBwwk = position;
						c23iehGRFTF = position;
						xixiewZCaxs = p7SieR5nvoR;
						KSZieQvMWCq = GBmieJ4U1vA;
						JjZieviONSc = true;
						CaptureMouse();
						e.Handled = true;
					}
					else
					{
						ak3ieW36tFV = num;
						pa7ie89yGh2 = point_2;
						WZRie5mI85M = point_3;
						F6Eie01sr9W = null;
						XqEieXjpjAL = null;
						Cursor = Cursors.SizeAll;
						CaptureMouse();
						Uc7iiVjxHmA("Đang kéo giãn đầu tuyến (OSNAP / Ortho / ESC hoặc Chuột phải để hủy)");
						dSkiiZhN3uR(position);
						InvalidateVisual();
						e.Handled = true;
					}
				}
			}
			else if (ak3ieW36tFV >= 0)
			{
				jOeiicigBCE();
				e.Handled = true;
			}
			else
			{
				vqDiiTQvc1x(position);
				e.Handled = true;
			}
		}
		else
		{
			vqDiiTQvc1x(position);
			e.Handled = true;
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		Point position = e.GetPosition(this);
		HWmie6ZTqI3 = true;
		i1nierehaxt = position;
		Vector val;
		if (zZ0ieBTPhfI && !g15iebUwIln)
		{
			val = position - L0iieGDBwwk;
			if (val.Length >= 5.0)
			{
				zZ0ieBTPhfI = false;
				g15iebUwIln = true;
				Cursor = Cursors.ScrollAll;
			}
		}
		if (JjZieviONSc && !g15iebUwIln)
		{
			val = position - L0iieGDBwwk;
			if (!(val.Length < 4.0))
			{
				JjZieviONSc = false;
				g15iebUwIln = true;
				Cursor = Cursors.ScrollAll;
			}
		}
		if (!g15iebUwIln)
		{
			if (ak3ieW36tFV >= 0 || ToolMode != MongBangPlanToolMode.Select)
			{
				dSkiiZhN3uR(position);
				InvalidateVisual();
			}
			else
			{
				fkRii37kC8Y(position, W(position));
			}
		}
		else
		{
			p7SieR5nvoR = xixiewZCaxs + (position.X - c23iehGRFTF.X);
			GBmieJ4U1vA = KSZieQvMWCq + (position.Y - c23iehGRFTF.Y);
			InvalidateVisual();
		}
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Invalid comparison between Unknown and I4
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseUp(e);
		if (!zZ0ieBTPhfI || e.ChangedButton != MouseButton.Right)
		{
			if (ak3ieW36tFV < 0 || e.ChangedButton != MouseButton.Left)
			{
				if (JjZieviONSc && e.ChangedButton == MouseButton.Left)
				{
					JjZieviONSc = false;
					if (IsMouseCaptured)
					{
						ReleaseMouseCapture();
					}
					Point position = e.GetPosition(this);
					Point point_ = W(position);
					mc6HTeRJQsXH886ALRhZ mc6HTeRJQsXH886ALRhZ2 = Cp8iirYXm6r(point_);
					if (mc6HTeRJQsXH886ALRhZ2 != null)
					{
						boNieplKWDY?.Invoke(mc6HTeRJQsXH886ALRhZ2.Column);
						e.Handled = true;
						return;
					}
					cXxpGeRJG8b1yOEbuMuL cXxpGeRJG8b1yOEbuMuL2 = WXOiiXXGc9W(point_);
					if (cXxpGeRJG8b1yOEbuMuL2 != null)
					{
						bool arg = (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2;
						l7fieY0rPdQ?.Invoke(cXxpGeRJG8b1yOEbuMuL2.dKHRJhmjUcy, arg);
						e.Handled = true;
						return;
					}
				}
				if (!g15iebUwIln)
				{
					if (IsMouseCaptured)
					{
						ReleaseMouseCapture();
					}
					return;
				}
				g15iebUwIln = false;
				if (IsMouseCaptured)
				{
					ReleaseMouseCapture();
				}
				Cursor = ((ToolMode != MongBangPlanToolMode.Select) ? Cursors.Cross : Cursors.Arrow);
				InvalidateVisual();
			}
			else
			{
				Point position2 = e.GetPosition(this);
				dSkiiZhN3uR(position2);
				int num = ak3ieW36tFV;
				Point val = pa7ie89yGh2;
				Point wZRie5mI85M = WZRie5mI85M;
				ak3ieW36tFV = -1;
				QybieuWn07J = null;
				DAmie1cElbw.Clear();
				rA5ie7jrvXx = false;
				if (IsMouseCaptured)
				{
					ReleaseMouseCapture();
				}
				Cursor = Cursors.Arrow;
				Uc7iiVjxHmA(fxaiCz3yYPi());
				InvalidateVisual();
				Point val2 = ((num != 0) ? val : wZRie5mI85M);
				Point val3 = ((num == 0) ? val : wZRie5mI85M);
				Vector val4 = val3 - val2;
				if (!(val4.Length < 100.0))
				{
					DYpietm99DV?.Invoke(val2, val3);
				}
				e.Handled = true;
			}
		}
		else
		{
			zZ0ieBTPhfI = false;
			if (IsMouseCaptured)
			{
				ReleaseMouseCapture();
			}
			if (ToolMode != MongBangPlanToolMode.ExtendTrim || !UZxiegj1IFF)
			{
				OBviiLojjwj();
			}
			else
			{
				UZxiegj1IFF = false;
				buUieErNGpl = string.Empty;
				mfiieouMSEc = null;
				d9Ziek5OrF8 = null;
				Uc7iiVjxHmA("EXTEND/TRIM — Bước 1: Click chọn cạnh biên chuẩn (Mép móng giao, Cạnh cột, Lưới trục)");
				dSkiiZhN3uR(e.GetPosition(this));
				InvalidateVisual();
			}
			e.Handled = true;
		}
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		if (F6Eie01sr9W != null || XqEieXjpjAL != null || hSUie2yJh6s >= 0 || mfiieouMSEc != null || d9Ziek5OrF8 != null)
		{
			F6Eie01sr9W = null;
			XqEieXjpjAL = null;
			hSUie2yJh6s = -1;
			mfiieouMSEc = null;
			d9Ziek5OrF8 = null;
			if (ToolMode == MongBangPlanToolMode.Select && ak3ieW36tFV < 0 && !g15iebUwIln)
			{
				Cursor = Cursors.Arrow;
			}
			InvalidateVisual();
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Invalid comparison between Unknown and I4
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Invalid comparison between Unknown and I4
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		base.OnKeyDown(e);
		if ((int)e.Key != 92)
		{
			if ((int)e.Key != 97)
			{
				if ((int)e.Key == 13)
				{
					if (ak3ieW36tFV >= 0)
					{
						jOeiicigBCE();
						e.Handled = true;
						return;
					}
					if (ToolMode != MongBangPlanToolMode.Select)
					{
						OBviiLojjwj();
						e.Handled = true;
						return;
					}
				}
				if (ToolMode == MongBangPlanToolMode.Select || !qOTiefK4OdG)
				{
					return;
				}
				if ((Keyboard.Modifiers & (ModifierKeys)3) <= 0)
				{
					char c = FCGiiMomQTl(e.Key);
					if (c != '\0')
					{
						if (c != '.' || m3VieSSGxpw.IndexOf('.') < 0)
						{
							if (m3VieSSGxpw.Length < 9)
							{
								m3VieSSGxpw += c;
								if (HWmie6ZTqI3)
								{
									dSkiiZhN3uR(i1nierehaxt);
								}
								InvalidateVisual();
							}
							e.Handled = true;
						}
						else
						{
							e.Handled = true;
						}
						return;
					}
				}
				if ((int)e.Key == 2)
				{
					if (m3VieSSGxpw.Length > 0)
					{
						m3VieSSGxpw = m3VieSSGxpw.Substring(0, m3VieSSGxpw.Length - 1);
						if (HWmie6ZTqI3)
						{
							dSkiiZhN3uR(i1nierehaxt);
						}
						InvalidateVisual();
					}
					e.Handled = true;
					return;
				}
				if ((int)e.Key != 6 && (int)e.Key != 6)
				{
					return;
				}
				if (!wuviij8xAP4(out var point_))
				{
					if (string.IsNullOrEmpty(m3VieSSGxpw))
					{
						Vector val = bAQiey5HuRV - xShieIWkV2G;
						if (val.Length >= 50.0)
						{
							E3IiiNDnma2(xShieIWkV2G, bAQiey5HuRV);
							goto IL_0109;
						}
					}
					Uc7iiVjxHmA("Giá trị chiều dài không hợp lệ (tối thiểu 50 mm).");
				}
				else
				{
					E3IiiNDnma2(xShieIWkV2G, point_);
				}
				goto IL_0109;
			}
			IsOrthoEnabled = !IsOrthoEnabled;
			MongBangPlanCanvas mongBangPlanCanvas2 = this;
			string string_;
			if (ToolMode != MongBangPlanToolMode.Select)
			{
				string_ = (IsOrthoEnabled ? "Đã bật Ortho khóa phương (F8)" : "Đã tắt Ortho (F8)");
			}
			else
			{
				string_ = fxaiCz3yYPi();
			}
			mongBangPlanCanvas2.Uc7iiVjxHmA(string_);
			e.Handled = true;
			return;
		}
		IsOsnapEnabled = !IsOsnapEnabled;
		MongBangPlanCanvas mongBangPlanCanvas3 = this;
		string string_2;
		if (ToolMode != MongBangPlanToolMode.Select)
		{
			string_2 = (IsOsnapEnabled ? "Đã bật OSNAP (F3)" : "Đã tắt OSNAP (F3)");
		}
		else
		{
			string_2 = fxaiCz3yYPi();
		}
		mongBangPlanCanvas3.Uc7iiVjxHmA(string_2);
		e.Handled = true;
		return;
		IL_0109:
		e.Handled = true;
	}

	private static char FCGiiMomQTl(Key key_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		if ((int)key_0 < 34 || (int)key_0 > 43)
		{
			if ((int)key_0 < 74 || (int)key_0 > 83)
			{
				if ((int)key_0 == 144 || (int)key_0 == 88)
				{
					return '.';
				}
				return '\0';
			}
			return (char)(48 + (key_0 - 74));
		}
		return (char)(48 + (key_0 - 34));
	}

	private void YaAii9k76Q4(Point point_10)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (ToolMode != MongBangPlanToolMode.ExtendTrim)
		{
			if (ToolMode != MongBangPlanToolMode.RemoveSupport)
			{
				if (ToolMode != MongBangPlanToolMode.PickStripLength || IFvie9hkw9x != null)
				{
					dSkiiZhN3uR(point_10);
					if (qOTiefK4OdG)
					{
						Point val = (wuviij8xAP4(out var point_11) ? point_11 : bAQiey5HuRV);
						Vector val2 = val - xShieIWkV2G;
						if (val2.Length >= 50.0)
						{
							E3IiiNDnma2(xShieIWkV2G, val);
						}
						else
						{
							Uc7iiVjxHmA("Hai điểm quá gần nhau (< 50 mm). Hãy pick điểm cuối xa hơn.");
						}
					}
					else
					{
						xShieIWkV2G = bAQiey5HuRV;
						qOTiefK4OdG = true;
						m3VieSSGxpw = string.Empty;
						Uc7iiVjxHmA((ToolMode != MongBangPlanToolMode.PickStripLength) ? "Pick điểm cuối hoặc gõ chiều dài (mm) rồi nhấn Enter (F3: OSNAP | F8: Ortho | ESC: Hủy)" : "Pick điểm cuối hoặc gõ chiều dài (mm) rồi nhấn Enter (F3: OSNAP | ESC: Hủy)");
						InvalidateVisual();
					}
				}
				else
				{
					Uc7iiVjxHmA("Chưa chọn tuyến móng nào để Pick chiều dài.");
					OBviiLojjwj();
				}
			}
			else
			{
				aBuiimtKNI9(point_10);
			}
		}
		else
		{
			jOIiixII3Pb(point_10);
		}
	}

	private void jOIiixII3Pb(Point point_10)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		dSkiiZhN3uR(point_10);
		if (!UZxiegj1IFF)
		{
			if (mfiieouMSEc == null)
			{
				Uc7iiVjxHmA("EXTEND/TRIM — Bước 1: Click chọn cạnh biên chuẩn (Mép móng giao, Cạnh cột, Lưới trục)");
				return;
			}
			UZxiegj1IFF = true;
			fTbieakOpHP = mfiieouMSEc.P1;
			i9YieKRmjr5 = mfiieouMSEc.qGZRJasHHwP;
			buUieErNGpl = mfiieouMSEc.Name ?? string.Empty;
			mfiieouMSEc = null;
			d9Ziek5OrF8 = null;
			Uc7iiVjxHmA("EXTEND/TRIM — Bước 2: Click tuyến móng cần kéo dài hoặc cắt gọn (Chuột phải: Đổi biên | ESC: Thoát)");
			dSkiiZhN3uR(point_10);
			InvalidateVisual();
		}
		else if (d9Ziek5OrF8 != null && d9Ziek5OrF8.Sa9RJEPHf0n != null)
		{
			vtqmjaRJKGdEqPx7UL13 vtqmjaRJKGdEqPx7UL14 = d9Ziek5OrF8;
			SoRilVJuTY6?.Invoke(vtqmjaRJKGdEqPx7UL14.Sa9RJEPHf0n.dKHRJhmjUcy, vtqmjaRJKGdEqPx7UL14.jpQRJonnm3R, vtqmjaRJKGdEqPx7UL14.kZZRJkvMlpw);
			InvalidateVisual();
		}
	}

	private void aBuiimtKNI9(Point point_10)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		mc6HTeRJQsXH886ALRhZ mc6HTeRJQsXH886ALRhZ2 = Cp8iirYXm6r(W(point_10));
		if (mc6HTeRJQsXH886ALRhZ2 != null)
		{
			bool arg = (Keyboard.Modifiers & (ModifierKeys)4) == (ModifierKeys)4;
			TaailnHJHDb?.Invoke(mc6HTeRJQsXH886ALRhZ2.Column, arg);
			InvalidateVisual();
		}
	}

	private bool wuviij8xAP4(out Point point_10)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		point_10 = bAQiey5HuRV;
		if (string.IsNullOrWhiteSpace(m3VieSSGxpw))
		{
			return false;
		}
		if (!double.TryParse(m3VieSSGxpw, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		if (!(result < 50.0))
		{
			if (ToolMode != MongBangPlanToolMode.PickStripLength || !VGsiiPStYdG(out var point_11, out var vector_, out var _))
			{
				Vector val = bAQiey5HuRV - xShieIWkV2G;
				if (!(val.Length < 0.001))
				{
					val.Normalize();
				}
				else
				{
					val = new Vector(1.0, 0.0);
				}
				point_10 = new Point(xShieIWkV2G.X + val.X * result, xShieIWkV2G.Y + val.Y * result);
				return true;
			}
			double num = (xShieIWkV2G.X - point_11.X) * vector_.X + (xShieIWkV2G.Y - point_11.Y) * vector_.Y;
			double num2 = (((bAQiey5HuRV.X - point_11.X) * vector_.X + (bAQiey5HuRV.Y - point_11.Y) * vector_.Y < num) ? (-1.0) : 1.0);
			double num3 = num + num2 * result;
			point_10 = new Point(point_11.X + num3 * vector_.X, point_11.Y + num3 * vector_.Y);
			return true;
		}
		return false;
	}

	private void E3IiiNDnma2(Point point_10, Point point_11)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		MongBangPlanToolMode toolMode = ToolMode;
		Point arg = point_10;
		Point arg2 = point_11;
		if (toolMode == MongBangPlanToolMode.PickStripLength)
		{
			if (IFvie9hkw9x == null || !VGsiiPStYdG(out var point_12, out var vector_, out var _))
			{
				Uc7iiVjxHmA("Chưa chọn tuyến móng nào để Pick chiều dài.");
				OBviiLojjwj();
				return;
			}
			double val = (point_10.X - point_12.X) * vector_.X + (point_10.Y - point_12.Y) * vector_.Y;
			double val2 = (point_11.X - point_12.X) * vector_.X + (point_11.Y - point_12.Y) * vector_.Y;
			double num = Math.Min(val, val2);
			double num2 = Math.Max(val, val2);
			if (!(num2 - num >= 50.0))
			{
				Uc7iiVjxHmA("Hai điểm quá gần nhau (< 50 mm). Hãy pick điểm cuối xa hơn.");
				return;
			}
			arg = new Point(point_12.X + num * vector_.X, point_12.Y + num * vector_.Y);
			arg2 = new Point(point_12.X + num2 * vector_.X, point_12.Y + num2 * vector_.Y);
		}
		qOTiefK4OdG = false;
		m3VieSSGxpw = string.Empty;
		QybieuWn07J = null;
		DAmie1cElbw.Clear();
		rA5ie7jrvXx = false;
		ToolMode = MongBangPlanToolMode.Select;
		switch (toolMode)
		{
		case MongBangPlanToolMode.PickStripLength:
			DYpietm99DV?.Invoke(arg, arg2);
			break;
		case MongBangPlanToolMode.DrawNewStrip:
			mrliez4pMt0?.Invoke(arg, arg2);
			break;
		}
	}

	private void jOeiicigBCE()
	{
		ak3ieW36tFV = -1;
		QybieuWn07J = null;
		DAmie1cElbw.Clear();
		rA5ie7jrvXx = false;
		if (IsMouseCaptured)
		{
			ReleaseMouseCapture();
		}
		Cursor = Cursors.Arrow;
		Uc7iiVjxHmA(fxaiCz3yYPi());
		InvalidateVisual();
	}

	private void vqDiiTQvc1x(Point point_10)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		g15iebUwIln = true;
		c23iehGRFTF = point_10;
		xixiewZCaxs = p7SieR5nvoR;
		KSZieQvMWCq = GBmieJ4U1vA;
		CaptureMouse();
		Cursor = Cursors.ScrollAll;
	}

	private void fkRii37kC8Y(Point point_10, Point point_11)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		int num = uKBii6vPYVb(point_10, out var _, out var _);
		mc6HTeRJQsXH886ALRhZ mc6HTeRJQsXH886ALRhZ2 = ((num < 0) ? Cp8iirYXm6r(point_11) : null);
		cXxpGeRJG8b1yOEbuMuL cXxpGeRJG8b1yOEbuMuL2 = ((num < 0 && mc6HTeRJQsXH886ALRhZ2 == null) ? WXOiiXXGc9W(point_11) : null);
		bool num2 = num != hSUie2yJh6s || mc6HTeRJQsXH886ALRhZ2 != F6Eie01sr9W || cXxpGeRJG8b1yOEbuMuL2 != XqEieXjpjAL;
		hSUie2yJh6s = num;
		F6Eie01sr9W = mc6HTeRJQsXH886ALRhZ2;
		XqEieXjpjAL = cXxpGeRJG8b1yOEbuMuL2;
		if (hSUie2yJh6s < 0)
		{
			if (F6Eie01sr9W != null || XqEieXjpjAL != null)
			{
				Cursor = Cursors.Hand;
			}
			else
			{
				Cursor = Cursors.Arrow;
			}
		}
		else
		{
			Cursor = Cursors.SizeAll;
		}
		if (num2)
		{
			InvalidateVisual();
		}
	}

	private void dSkiiZhN3uR(Point point_10)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		Point point_11 = W(point_10);
		if (ak3ieW36tFV >= 0 || ToolMode != MongBangPlanToolMode.ExtendTrim)
		{
			if (ak3ieW36tFV >= 0 || ToolMode != MongBangPlanToolMode.RemoveSupport)
			{
				System.Windows.Point? nullable_ = null;
				if (ak3ieW36tFV < 0)
				{
					if (ToolMode != MongBangPlanToolMode.Select && qOTiefK4OdG)
					{
						nullable_ = xShieIWkV2G;
					}
				}
				else
				{
					nullable_ = pa7ie89yGh2;
				}
				Point point_12 = default;
				Vector vector_ = new Vector(1.0, 0.0);
				double double_ = 0.0;
				bool flag = (ak3ieW36tFV >= 0 || ToolMode == MongBangPlanToolMode.PickStripLength) && VGsiiPStYdG(out point_12, out vector_, out double_);
				Point val = uqViibQVG7G(point_11, nullable_, out var g8XeUxRJ5EK1yTeHRWVV_, flag);
				QybieuWn07J = g8XeUxRJ5EK1yTeHRWVV_;
				if (flag)
				{
					double num = (val.X - point_12.X) * vector_.X + (val.Y - point_12.Y) * vector_.Y;
					if (ak3ieW36tFV == 0)
					{
						num = Math.Min(num, double_ - 300.0);
					}
					else if (ak3ieW36tFV == 1)
					{
						num = Math.Max(num, 300.0);
					}
					Point val2 = new Point(point_12.X + num * vector_.X, point_12.Y + num * vector_.Y);
					uqHieOXXsrM = val;
					iVxieqXb14m = val2;
					Vector val3 = val - val2;
					rA5ie7jrvXx = val3.Length > 4.0;
					if (ak3ieW36tFV < 0)
					{
						bAQiey5HuRV = val2;
					}
					else
					{
						WZRie5mI85M = val2;
					}
				}
				else
				{
					rA5ie7jrvXx = false;
					if (ak3ieW36tFV < 0)
					{
						bAQiey5HuRV = val;
					}
					else
					{
						WZRie5mI85M = val;
					}
				}
			}
			else
			{
				rA5ie7jrvXx = false;
				QybieuWn07J = null;
				DAmie1cElbw.Clear();
				F6Eie01sr9W = Cp8iirYXm6r(point_11);
			}
		}
		else
		{
			rA5ie7jrvXx = false;
			QybieuWn07J = null;
			DAmie1cElbw.Clear();
			if (UZxiegj1IFF)
			{
				mfiieouMSEc = null;
				cXxpGeRJG8b1yOEbuMuL cXxpGeRJG8b1yOEbuMuL_ = WXOiiXXGc9W(point_11, 14.0);
				d9Ziek5OrF8 = CwIiiJpa3QT(cXxpGeRJG8b1yOEbuMuL_, point_11);
			}
			else
			{
				d9Ziek5OrF8 = null;
				mfiieouMSEc = GfGiiR5lmkG(point_10, 14.0);
			}
		}
	}

	private bool VGsiiPStYdG(out Point point_10, out Vector vector_0, out double double_7)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		point_10 = default;
		vector_0 = new Vector(1.0, 0.0);
		double_7 = 0.0;
		if (IFvie9hkw9x == null)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num >= R5Uiemu6sCN.Count)
			{
				double startWorldXMm = IFvie9hkw9x.StartWorldXMm;
				double startWorldYMm = IFvie9hkw9x.StartWorldYMm;
				double num2 = IFvie9hkw9x.EndWorldXMm - startWorldXMm;
				double num3 = IFvie9hkw9x.EndWorldYMm - startWorldYMm;
				double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
				if (!(num4 < 1.0))
				{
					point_10 = new Point(startWorldXMm, startWorldYMm);
					vector_0 = new Vector(num2 / num4, num3 / num4);
					double_7 = num4;
					return true;
				}
				num4 = ((IFvie9hkw9x.Length <= 1.0) ? 1000.0 : IFvie9hkw9x.Length);
				point_10 = new Point(startWorldXMm, startWorldYMm);
				vector_0 = new Vector(1.0, 0.0);
				double_7 = num4;
				return true;
			}
			if (R5Uiemu6sCN[num].dKHRJhmjUcy == IFvie9hkw9x)
			{
				break;
			}
			num++;
		}
		cXxpGeRJG8b1yOEbuMuL cXxpGeRJG8b1yOEbuMuL2 = R5Uiemu6sCN[num];
		point_10 = new Point(cXxpGeRJG8b1yOEbuMuL2.StartX, cXxpGeRJG8b1yOEbuMuL2.StartY);
		vector_0 = new Vector(cXxpGeRJG8b1yOEbuMuL2.Ux, cXxpGeRJG8b1yOEbuMuL2.Uy);
		double_7 = cXxpGeRJG8b1yOEbuMuL2.Length;
		return double_7 >= 1.0;
	}

	private kGroCFRJgIG5omhsOfmY GfGiiR5lmkG(Point point_10, double double_7)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		kGroCFRJgIG5omhsOfmY result = null;
		double num = double_7;
		for (int i = 0; i < e5Pie4goBt4.Count; i++)
		{
			kGroCFRJgIG5omhsOfmY kGroCFRJgIG5omhsOfmY2 = e5Pie4goBt4[i];
			Point point_11 = S(kGroCFRJgIG5omhsOfmY2.P1.X, kGroCFRJgIG5omhsOfmY2.P1.Y);
			Point point_12 = S(kGroCFRJgIG5omhsOfmY2.qGZRJasHHwP.X, kGroCFRJgIG5omhsOfmY2.qGZRJasHHwP.Y);
			double num2 = aSkiiDxSOgN(point_10, point_11, point_12);
			if (!(num2 > num))
			{
				num = num2;
				result = kGroCFRJgIG5omhsOfmY2;
			}
		}
		return result;
	}

	private vtqmjaRJKGdEqPx7UL13 CwIiiJpa3QT(cXxpGeRJG8b1yOEbuMuL cXxpGeRJG8b1yOEbuMuL_1, Point point_10)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		if (cXxpGeRJG8b1yOEbuMuL_1 != null && UZxiegj1IFF)
		{
			double num = i9YieKRmjr5.X - fTbieakOpHP.X;
			double num2 = i9YieKRmjr5.Y - fTbieakOpHP.Y;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (num3 >= 0.001)
			{
				double num4 = num / num3;
				double num5 = num2 / num3;
				double num6 = cXxpGeRJG8b1yOEbuMuL_1.Ux * num5 - cXxpGeRJG8b1yOEbuMuL_1.Uy * num4;
				if (Math.Abs(num6) >= 0.015)
				{
					double num7 = fTbieakOpHP.X - cXxpGeRJG8b1yOEbuMuL_1.StartX;
					double num8 = fTbieakOpHP.Y - cXxpGeRJG8b1yOEbuMuL_1.StartY;
					double num9 = (num7 * num5 - num8 * num4) / num6;
					Point val = new Point(cXxpGeRJG8b1yOEbuMuL_1.StartX, cXxpGeRJG8b1yOEbuMuL_1.StartY);
					Point val2 = new Point(cXxpGeRJG8b1yOEbuMuL_1.EndX, cXxpGeRJG8b1yOEbuMuL_1.EndY);
					Point val3 = new Point(cXxpGeRJG8b1yOEbuMuL_1.StartX + num9 * cXxpGeRJG8b1yOEbuMuL_1.Ux, cXxpGeRJG8b1yOEbuMuL_1.StartY + num9 * cXxpGeRJG8b1yOEbuMuL_1.Uy);
					if (num9 >= -1.0)
					{
						if (num9 <= cXxpGeRJG8b1yOEbuMuL_1.Length + 1.0)
						{
							if (!(num9 < 1.0) && num9 <= cXxpGeRJG8b1yOEbuMuL_1.Length - 1.0)
							{
								if ((point_10.X - cXxpGeRJG8b1yOEbuMuL_1.StartX) * cXxpGeRJG8b1yOEbuMuL_1.Ux + (point_10.Y - cXxpGeRJG8b1yOEbuMuL_1.StartY) * cXxpGeRJG8b1yOEbuMuL_1.Uy < num9 && !(cXxpGeRJG8b1yOEbuMuL_1.Length - num9 < 300.0))
								{
									return new vtqmjaRJKGdEqPx7UL13
									{
										Sa9RJEPHf0n = cXxpGeRJG8b1yOEbuMuL_1,
										BJ3RJ4r8Kvd = false,
										jpQRJonnm3R = val3,
										kZZRJkvMlpw = val2,
										S2eRJAZhXjh = val,
										CSXRJFp2CjR = val3,
										aQ6RJY6f5Ym = val3,
										lwkRJdFPA8W = num9,
										qfQRJpSL5Qb = cXxpGeRJG8b1yOEbuMuL_1.Length - num9
									};
								}
								if (num9 >= 300.0)
								{
									return new vtqmjaRJKGdEqPx7UL13
									{
										Sa9RJEPHf0n = cXxpGeRJG8b1yOEbuMuL_1,
										BJ3RJ4r8Kvd = false,
										jpQRJonnm3R = val,
										kZZRJkvMlpw = val3,
										S2eRJAZhXjh = val3,
										CSXRJFp2CjR = val2,
										aQ6RJY6f5Ym = val3,
										lwkRJdFPA8W = cXxpGeRJG8b1yOEbuMuL_1.Length - num9,
										qfQRJpSL5Qb = num9
									};
								}
							}
							return null;
						}
						return new vtqmjaRJKGdEqPx7UL13
						{
							Sa9RJEPHf0n = cXxpGeRJG8b1yOEbuMuL_1,
							BJ3RJ4r8Kvd = true,
							jpQRJonnm3R = val,
							kZZRJkvMlpw = val3,
							aQ6RJY6f5Ym = val3,
							lwkRJdFPA8W = num9 - cXxpGeRJG8b1yOEbuMuL_1.Length,
							qfQRJpSL5Qb = num9
						};
					}
					return new vtqmjaRJKGdEqPx7UL13
					{
						Sa9RJEPHf0n = cXxpGeRJG8b1yOEbuMuL_1,
						BJ3RJ4r8Kvd = true,
						jpQRJonnm3R = val3,
						kZZRJkvMlpw = val2,
						aQ6RJY6f5Ym = val3,
						lwkRJdFPA8W = 0.0 - num9,
						qfQRJpSL5Qb = cXxpGeRJG8b1yOEbuMuL_1.Length - num9
					};
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private static double aSkiiDxSOgN(Point point_10, Point point_11, Point point_12)
	{
		double num = point_12.X - point_11.X;
		double num2 = point_12.Y - point_11.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double val = ((point_10.X - point_11.X) * num + (point_10.Y - point_11.Y) * num2) / num3;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double num4 = point_11.X + val * num;
			double num5 = point_11.Y + val * num2;
			double num6 = point_10.X - num4;
			double num7 = point_10.Y - num5;
			return Math.Sqrt(num6 * num6 + num7 * num7);
		}
		double num8 = point_10.X - point_11.X;
		double num9 = point_10.Y - point_11.Y;
		return Math.Sqrt(num8 * num8 + num9 * num9);
	}

	private Point uqViibQVG7G(Point point_10, System.Windows.Point? nullable_0, out G8XeUxRJ5EK1yTeHRWVV g8XeUxRJ5EK1yTeHRWVV_1, bool bool_7 = false)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Invalid comparison between Unknown and I4
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		g8XeUxRJ5EK1yTeHRWVV_1 = null;
		DAmie1cElbw.Clear();
		bool flag = IsOsnapEnabled && OsnapModes != MongBangOsnapModes.None;
		bool flag2 = !bool_7 && (IsOrthoEnabled || (Keyboard.Modifiers & (ModifierKeys)4) == (ModifierKeys)4);
		G8XeUxRJ5EK1yTeHRWVV g8XeUxRJ5EK1yTeHRWVV = null;
		G8XeUxRJ5EK1yTeHRWVV g8XeUxRJ5EK1yTeHRWVV2 = null;
		G8XeUxRJ5EK1yTeHRWVV g8XeUxRJ5EK1yTeHRWVV3 = null;
		G8XeUxRJ5EK1yTeHRWVV g8XeUxRJ5EK1yTeHRWVV4 = null;
		G8XeUxRJ5EK1yTeHRWVV g8XeUxRJ5EK1yTeHRWVV5 = null;
		G8XeUxRJ5EK1yTeHRWVV g8XeUxRJ5EK1yTeHRWVV6 = null;
		double num = 1.0 / Math.Max(0.0005, CrvieP6wuUE);
		double double_ = 14.0 * num;
		if (flag)
		{
			if ((OsnapModes & MongBangOsnapModes.Endpoint) != MongBangOsnapModes.None)
			{
				g8XeUxRJ5EK1yTeHRWVV = E3ZiivJCUXx(dqHieNYAokv, point_10, double_, MongBangOsnapModes.Endpoint, "End");
			}
			if ((OsnapModes & MongBangOsnapModes.Intersection) != MongBangOsnapModes.None)
			{
				g8XeUxRJ5EK1yTeHRWVV2 = E3ZiivJCUXx(CFHie3Bhrrq, point_10, double_, MongBangOsnapModes.Intersection, "Int");
			}
			if ((OsnapModes & MongBangOsnapModes.Midpoint) != MongBangOsnapModes.None)
			{
				g8XeUxRJ5EK1yTeHRWVV3 = E3ZiivJCUXx(cGHiecbG572, point_10, double_, MongBangOsnapModes.Midpoint, "Mid");
			}
			if ((OsnapModes & MongBangOsnapModes.Center) != MongBangOsnapModes.None)
			{
				g8XeUxRJ5EK1yTeHRWVV4 = E3ZiivJCUXx(B3bieTus50F, point_10, double_, MongBangOsnapModes.Center, "Cen");
			}
			if ((OsnapModes & MongBangOsnapModes.Perpendicular) != MongBangOsnapModes.None && nullable_0.HasValue)
			{
				g8XeUxRJ5EK1yTeHRWVV5 = jZpiiBQPDvg(nullable_0.Value, point_10, double_);
			}
			if ((OsnapModes & MongBangOsnapModes.Nearest) != 0)
			{
				g8XeUxRJ5EK1yTeHRWVV6 = Sh2iiGceWlu(point_10, double_);
			}
		}
		G8XeUxRJ5EK1yTeHRWVV g8XeUxRJ5EK1yTeHRWVV7 = g8XeUxRJ5EK1yTeHRWVV ?? g8XeUxRJ5EK1yTeHRWVV2 ?? g8XeUxRJ5EK1yTeHRWVV3 ?? g8XeUxRJ5EK1yTeHRWVV4 ?? g8XeUxRJ5EK1yTeHRWVV5;
		if (g8XeUxRJ5EK1yTeHRWVV7 == null)
		{
			if (!flag2 || !nullable_0.HasValue)
			{
				if (g8XeUxRJ5EK1yTeHRWVV6 == null)
				{
					Point val = point_10;
					if (!bool_7 && nullable_0.HasValue)
					{
						Point value = nullable_0.Value;
						double num2 = 6.0 * num;
						if (Math.Abs(point_10.Y - value.Y) > num2 || !(Math.Abs(point_10.X - value.X) > num2))
						{
							if (Math.Abs(point_10.X - value.X) <= num2 && Math.Abs(point_10.Y - value.Y) > num2)
							{
								val = new Point(value.X, point_10.Y);
								DAmie1cElbw.Add(new VD8ORVRJ7CZQYTrs51bb
								{
									xvjRJORIP1c = value,
									e5eRJqfTXXP = val
								});
							}
						}
						else
						{
							val = new Point(point_10.X, value.Y);
							DAmie1cElbw.Add(new VD8ORVRJ7CZQYTrs51bb
							{
								xvjRJORIP1c = value,
								e5eRJqfTXXP = val
							});
						}
					}
					if (flag && b0OiiQ1S9uV(val, 7.0 * num, out var point_11, out var point_12))
					{
						DAmie1cElbw.Add(new VD8ORVRJ7CZQYTrs51bb
						{
							xvjRJORIP1c = point_12,
							e5eRJqfTXXP = point_11
						});
						val = point_11;
					}
					return val;
				}
				g8XeUxRJ5EK1yTeHRWVV_1 = g8XeUxRJ5EK1yTeHRWVV6;
				return g8XeUxRJ5EK1yTeHRWVV6.vnFRJuc7doF;
			}
			Point value2 = nullable_0.Value;
			double value3 = point_10.X - value2.X;
			double value4 = point_10.Y - value2.Y;
			bool bool_8;
			Point val2 = ((!(bool_8 = Math.Abs(value3) >= Math.Abs(value4))) ? new Point(value2.X, point_10.Y) : new Point(point_10.X, value2.Y));
			DAmie1cElbw.Add(new VD8ORVRJ7CZQYTrs51bb
			{
				xvjRJORIP1c = value2,
				e5eRJqfTXXP = val2
			});
			Vector val3;
			if (!flag || !XZ5iihTKECh(value2, val2, bool_8, 12.0 * num, out var point_13, out var point_14))
			{
				if (g8XeUxRJ5EK1yTeHRWVV6 == null || !M71iiwpy1wS(value2, val2, bool_8, 14.0 * num, out var point_15))
				{
					return val2;
				}
				G8XeUxRJ5EK1yTeHRWVV g8XeUxRJ5EK1yTeHRWVV8 = new G8XeUxRJ5EK1yTeHRWVV
				{
					vnFRJuc7doF = point_15,
					Mode = MongBangOsnapModes.Nearest,
					Label = "Nea"
				};
				val3 = point_15 - point_10;
				g8XeUxRJ5EK1yTeHRWVV8.lw0RJ1ZDoNw = val3.Length * CrvieP6wuUE;
				g8XeUxRJ5EK1yTeHRWVV_1 = g8XeUxRJ5EK1yTeHRWVV8;
				return point_15;
			}
			DAmie1cElbw.Add(new VD8ORVRJ7CZQYTrs51bb
			{
				xvjRJORIP1c = point_14,
				e5eRJqfTXXP = point_13
			});
			G8XeUxRJ5EK1yTeHRWVV g8XeUxRJ5EK1yTeHRWVV9 = new G8XeUxRJ5EK1yTeHRWVV
			{
				vnFRJuc7doF = point_13,
				Mode = MongBangOsnapModes.Intersection,
				Label = "Int"
			};
			val3 = point_13 - point_10;
			g8XeUxRJ5EK1yTeHRWVV9.lw0RJ1ZDoNw = val3.Length * CrvieP6wuUE;
			g8XeUxRJ5EK1yTeHRWVV_1 = g8XeUxRJ5EK1yTeHRWVV9;
			return point_13;
		}
		g8XeUxRJ5EK1yTeHRWVV_1 = g8XeUxRJ5EK1yTeHRWVV7;
		return g8XeUxRJ5EK1yTeHRWVV7.vnFRJuc7doF;
	}

	private G8XeUxRJ5EK1yTeHRWVV E3ZiivJCUXx(List<Point> list_9, Point point_10, double double_7, MongBangOsnapModes mongBangOsnapModes_0, string string_2)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (list_9 == null || list_9.Count == 0)
		{
			return null;
		}
		double num = double_7 * double_7;
		Point vnFRJuc7doF = default;
		bool flag = false;
		for (int i = 0; i < list_9.Count; i++)
		{
			Point val = list_9[i];
			double num2 = val.X - point_10.X;
			double num3 = val.Y - point_10.Y;
			double num4 = num2 * num2 + num3 * num3;
			if (!(num4 > num))
			{
				num = num4;
				vnFRJuc7doF = val;
				flag = true;
			}
		}
		if (flag)
		{
			return new G8XeUxRJ5EK1yTeHRWVV
			{
				vnFRJuc7doF = vnFRJuc7doF,
				Mode = mongBangOsnapModes_0,
				Label = string_2,
				lw0RJ1ZDoNw = Math.Sqrt(num) * CrvieP6wuUE
			};
		}
		return null;
	}

	private G8XeUxRJ5EK1yTeHRWVV jZpiiBQPDvg(Point point_10, Point point_11, double double_7)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		if (eBlieZC7p4F.Count != 0)
		{
			double num = double_7 * double_7;
			Point vnFRJuc7doF = default;
			bool flag = false;
			for (int i = 0; i < eBlieZC7p4F.Count; i++)
			{
				IoS1bbRJf5rSBYBJBXLZ ioS1bbRJf5rSBYBJBXLZ = eBlieZC7p4F[i];
				double num2 = ioS1bbRJf5rSBYBJBXLZ.qSARJIKPN9y.X - ioS1bbRJf5rSBYBJBXLZ.P1.X;
				double num3 = ioS1bbRJf5rSBYBJBXLZ.qSARJIKPN9y.Y - ioS1bbRJf5rSBYBJBXLZ.P1.Y;
				double num4 = num2 * num2 + num3 * num3;
				if (!(num4 >= 0.0001))
				{
					continue;
				}
				double num5 = ((point_10.X - ioS1bbRJf5rSBYBJBXLZ.P1.X) * num2 + (point_10.Y - ioS1bbRJf5rSBYBJBXLZ.P1.Y) * num3) / num4;
				if (num5 < -0.02 || num5 > 1.02)
				{
					continue;
				}
				double num6 = Math.Max(0.0, Math.Min(1.0, num5));
				Point val = new Point(ioS1bbRJf5rSBYBJBXLZ.P1.X + num6 * num2, ioS1bbRJf5rSBYBJBXLZ.P1.Y + num6 * num3);
				if (!((val.X - point_10.X) * (val.X - point_10.X) + (val.Y - point_10.Y) * (val.Y - point_10.Y) < 25.0))
				{
					double num7 = val.X - point_11.X;
					double num8 = val.Y - point_11.Y;
					double num9 = num7 * num7 + num8 * num8;
					if (num9 <= num)
					{
						num = num9;
						vnFRJuc7doF = val;
						flag = true;
					}
				}
			}
			if (!flag)
			{
				return null;
			}
			return new G8XeUxRJ5EK1yTeHRWVV
			{
				vnFRJuc7doF = vnFRJuc7doF,
				Mode = MongBangOsnapModes.Perpendicular,
				Label = "Per",
				lw0RJ1ZDoNw = Math.Sqrt(num) * CrvieP6wuUE
			};
		}
		return null;
	}

	private G8XeUxRJ5EK1yTeHRWVV Sh2iiGceWlu(Point point_10, double double_7)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		if (eBlieZC7p4F.Count != 0)
		{
			double num = double_7 * double_7;
			Point vnFRJuc7doF = default;
			bool flag = false;
			for (int i = 0; i < eBlieZC7p4F.Count; i++)
			{
				IoS1bbRJf5rSBYBJBXLZ ioS1bbRJf5rSBYBJBXLZ = eBlieZC7p4F[i];
				if (!(point_10.X >= ioS1bbRJf5rSBYBJBXLZ.M0xRJyV0bOm - double_7) || point_10.X > ioS1bbRJf5rSBYBJBXLZ.SYcRJSI5xUJ + double_7 || point_10.Y < ioS1bbRJf5rSBYBJBXLZ.CQWRJWMC5fr - double_7 || point_10.Y > ioS1bbRJf5rSBYBJBXLZ.kZFRJ8cyA0y + double_7)
				{
					continue;
				}
				double num2 = ioS1bbRJf5rSBYBJBXLZ.qSARJIKPN9y.X - ioS1bbRJf5rSBYBJBXLZ.P1.X;
				double num3 = ioS1bbRJf5rSBYBJBXLZ.qSARJIKPN9y.Y - ioS1bbRJf5rSBYBJBXLZ.P1.Y;
				double num4 = num2 * num2 + num3 * num3;
				if (!(num4 < 0.0001))
				{
					double val = ((point_10.X - ioS1bbRJf5rSBYBJBXLZ.P1.X) * num2 + (point_10.Y - ioS1bbRJf5rSBYBJBXLZ.P1.Y) * num3) / num4;
					double num5 = Math.Max(0.0, Math.Min(1.0, val));
					Point val2 = new Point(ioS1bbRJf5rSBYBJBXLZ.P1.X + num5 * num2, ioS1bbRJf5rSBYBJBXLZ.P1.Y + num5 * num3);
					double num6 = val2.X - point_10.X;
					double num7 = val2.Y - point_10.Y;
					double num8 = num6 * num6 + num7 * num7;
					if (num8 <= num)
					{
						num = num8;
						vnFRJuc7doF = val2;
						flag = true;
					}
				}
			}
			if (flag)
			{
				return new G8XeUxRJ5EK1yTeHRWVV
				{
					vnFRJuc7doF = vnFRJuc7doF,
					Mode = MongBangOsnapModes.Nearest,
					Label = "Nea",
					lw0RJ1ZDoNw = Math.Sqrt(num) * CrvieP6wuUE
				};
			}
			return null;
		}
		return null;
	}

	private bool XZ5iihTKECh(Point point_10, Point point_11, bool bool_7, double double_7, out Point point_12, out Point point_13)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Point ekkRDHFq1bI = point_11;
		Point KcnRDs9LZi1 = point_11;
		bool EpKRDU7tBI7 = false;
		byfien1b05e(dqHieNYAokv);
		byfien1b05e(B3bieTus50F);
		byfien1b05e(CFHie3Bhrrq);
		point_12 = ekkRDHFq1bI;
		point_13 = KcnRDs9LZi1;
		return EpKRDU7tBI7;
		void byfien1b05e(List<Point> list_9)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			for (int i = 0; i < list_9.Count; i++)
			{
				Point val = list_9[i];
				Vector val2 = val - point_10;
				if (val2.Length >= 20.0)
				{
					double num = ((!bool_7) ? Math.Abs(val.Y - point_11.Y) : Math.Abs(val.X - point_11.X));
					if (num <= double_7)
					{
						double_7 = num;
						KcnRDs9LZi1 = val;
						ekkRDHFq1bI = ((!bool_7) ? new Point(point_10.X, val.Y) : new Point(val.X, point_10.Y));
						EpKRDU7tBI7 = true;
					}
				}
			}
		}
	}

	private bool M71iiwpy1wS(Point point_10, Point point_11, bool bool_7, double double_7, out Point point_12)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		point_12 = point_11;
		double num = double_7;
		bool result = false;
		for (int i = 0; i < eBlieZC7p4F.Count; i++)
		{
			IoS1bbRJf5rSBYBJBXLZ ioS1bbRJf5rSBYBJBXLZ = eBlieZC7p4F[i];
			if (bool_7)
			{
				double y = point_10.Y;
				if (!(y >= ioS1bbRJf5rSBYBJBXLZ.CQWRJWMC5fr - 1.0) || y > ioS1bbRJf5rSBYBJBXLZ.kZFRJ8cyA0y + 1.0)
				{
					continue;
				}
				double num2 = ioS1bbRJf5rSBYBJBXLZ.qSARJIKPN9y.Y - ioS1bbRJf5rSBYBJBXLZ.P1.Y;
				if (Math.Abs(num2) < 0.0001)
				{
					continue;
				}
				double num3 = (y - ioS1bbRJf5rSBYBJBXLZ.P1.Y) / num2;
				if (!(num3 < -0.001) && !(num3 > 1.001))
				{
					double num4 = ioS1bbRJf5rSBYBJBXLZ.P1.X + Math.Max(0.0, Math.Min(1.0, num3)) * (ioS1bbRJf5rSBYBJBXLZ.qSARJIKPN9y.X - ioS1bbRJf5rSBYBJBXLZ.P1.X);
					double num5 = Math.Abs(num4 - point_11.X);
					if (num5 <= num)
					{
						num = num5;
						point_12 = new Point(num4, y);
						result = true;
					}
				}
				continue;
			}
			double x = point_10.X;
			if (x < ioS1bbRJf5rSBYBJBXLZ.M0xRJyV0bOm - 1.0 || x > ioS1bbRJf5rSBYBJBXLZ.SYcRJSI5xUJ + 1.0)
			{
				continue;
			}
			double num6 = ioS1bbRJf5rSBYBJBXLZ.qSARJIKPN9y.X - ioS1bbRJf5rSBYBJBXLZ.P1.X;
			if (Math.Abs(num6) < 0.0001)
			{
				continue;
			}
			double num7 = (x - ioS1bbRJf5rSBYBJBXLZ.P1.X) / num6;
			if (!(num7 < -0.001) && !(num7 > 1.001))
			{
				double num8 = ioS1bbRJf5rSBYBJBXLZ.P1.Y + Math.Max(0.0, Math.Min(1.0, num7)) * (ioS1bbRJf5rSBYBJBXLZ.qSARJIKPN9y.Y - ioS1bbRJf5rSBYBJBXLZ.P1.Y);
				double num9 = Math.Abs(num8 - point_11.Y);
				if (num9 <= num)
				{
					num = num9;
					point_12 = new Point(x, num8);
					result = true;
				}
			}
		}
		return result;
	}

	private bool b0OiiQ1S9uV(Point point_10, double double_7, out Point point_11, out Point point_12)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Point xrrRDeufRdG = point_10;
		Point LoQRDisSoR3 = point_10;
		bool viaRDl5wHbW = false;
		MhWiesp3oM2(dqHieNYAokv);
		MhWiesp3oM2(B3bieTus50F);
		point_11 = xrrRDeufRdG;
		point_12 = LoQRDisSoR3;
		return viaRDl5wHbW;
		void MhWiesp3oM2(List<Point> list_9)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			for (int i = 0; i < list_9.Count; i++)
			{
				Point val = list_9[i];
				double num = Math.Abs(val.X - point_10.X);
				double num2 = Math.Abs(val.Y - point_10.Y);
				if (num > double_7 || !(num2 > 20.0))
				{
					if (!(num2 > double_7) && num > 20.0)
					{
						double_7 = num2;
						LoQRDisSoR3 = val;
						xrrRDeufRdG = new Point(point_10.X, val.Y);
						viaRDl5wHbW = true;
					}
				}
				else
				{
					double_7 = num;
					LoQRDisSoR3 = val;
					xrrRDeufRdG = new Point(val.X, point_10.Y);
					viaRDl5wHbW = true;
				}
			}
		}
	}

	private int uKBii6vPYVb(Point point_10, out Point point_11, out Point point_12)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		point_11 = default;
		point_12 = default;
		if (IFvie9hkw9x == null || ToolMode != MongBangPlanToolMode.Select)
		{
			return -1;
		}
		cXxpGeRJG8b1yOEbuMuL cXxpGeRJG8b1yOEbuMuL2 = null;
		for (int i = 0; i < R5Uiemu6sCN.Count; i++)
		{
			if (R5Uiemu6sCN[i].dKHRJhmjUcy == IFvie9hkw9x)
			{
				cXxpGeRJG8b1yOEbuMuL2 = R5Uiemu6sCN[i];
				break;
			}
		}
		if (cXxpGeRJG8b1yOEbuMuL2 != null)
		{
			Point val = new Point(cXxpGeRJG8b1yOEbuMuL2.StartX, cXxpGeRJG8b1yOEbuMuL2.StartY);
			Point val2 = new Point(cXxpGeRJG8b1yOEbuMuL2.EndX, cXxpGeRJG8b1yOEbuMuL2.EndY);
			Point val3 = S(val.X, val.Y);
			Point val4 = S(val2.X, val2.Y);
			bool flag = !(Math.Abs(point_10.X - val3.X) > 7.0) && Math.Abs(point_10.Y - val3.Y) <= 7.0;
			bool flag2 = !(Math.Abs(point_10.X - val4.X) > 7.0) && Math.Abs(point_10.Y - val4.Y) <= 7.0;
			if (flag & flag2)
			{
				Vector val5 = point_10 - val3;
				double length = val5.Length;
				val5 = point_10 - val4;
				double length2 = val5.Length;
				if (!(length > length2))
				{
					flag2 = false;
				}
				else
				{
					flag = false;
				}
			}
			if (flag)
			{
				point_11 = val2;
				point_12 = val;
				return 0;
			}
			if (!flag2)
			{
				return -1;
			}
			point_11 = val;
			point_12 = val2;
			return 1;
		}
		return -1;
	}

	private mc6HTeRJQsXH886ALRhZ Cp8iirYXm6r(Point point_10)
	{
		double num = 6.0 / Math.Max(0.001, CrvieP6wuUE);
		mc6HTeRJQsXH886ALRhZ result = null;
		double num2 = double.MaxValue;
		foreach (mc6HTeRJQsXH886ALRhZ item in mg9iejGUrxR)
		{
			double num3 = point_10.X - item.Column.CenterXMm;
			double num4 = point_10.Y - item.Column.CenterYMm;
			double value = num3 * item.HoiRJ61DHpb + num4 * item.XyvRJrUDXvd;
			double value2 = (0.0 - num3) * item.XyvRJrUDXvd + num4 * item.HoiRJ61DHpb;
			if (Math.Abs(value) <= item.Pc7RJX0RTeY + num && Math.Abs(value2) <= item.SPdRJ0NTWqU + num)
			{
				double num5 = item.Pc7RJX0RTeY * item.SPdRJ0NTWqU;
				if (num5 < num2)
				{
					num2 = num5;
					result = item;
				}
			}
		}
		return result;
	}

	private cXxpGeRJG8b1yOEbuMuL WXOiiXXGc9W(Point point_10, double double_7 = 6.0)
	{
		double num = double_7 / Math.Max(0.001, CrvieP6wuUE);
		cXxpGeRJG8b1yOEbuMuL result = null;
		double num2 = double.MaxValue;
		foreach (cXxpGeRJG8b1yOEbuMuL item in R5Uiemu6sCN)
		{
			double num3 = point_10.X - item.StartX;
			double num4 = point_10.Y - item.StartY;
			double num5 = num3 * item.Ux + num4 * item.Uy;
			double num6 = num3 * item.Lx + num4 * item.Ly;
			if (num5 >= 0.0 - num && num5 <= item.Length + num && num6 >= 0.0 - (item.B2 + num) && num6 <= item.B1 + num)
			{
				double num7 = Math.Abs(num6);
				if (num7 < num2)
				{
					num2 = num7;
					result = item;
				}
			}
		}
		return result;
	}

	private void qOAii0tLALt()
	{
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		R5Uiemu6sCN.Clear();
		mg9iejGUrxR.Clear();
		XqEieXjpjAL = null;
		F6Eie01sr9W = null;
		if (MrRieMI5ITC == null)
		{
			return;
		}
		HashSet<long> hashSet = new HashSet<long>();
		List<Point> list = new List<Point>();
		if (IFvie9hkw9x?.Supports != null)
		{
			foreach (MongBangSupport support in IFvie9hkw9x.Supports)
			{
				if (support != null && support.IsActive)
				{
					if (support.ElementIdValue > 0L)
					{
						hashSet.Add(support.ElementIdValue);
					}
					list.Add(new Point(support.WorldX, support.WorldY));
				}
			}
		}
		if (MrRieMI5ITC.Strips != null)
		{
			foreach (MongBangStripModel strip in MrRieMI5ITC.Strips)
			{
				if (strip == null)
				{
					continue;
				}
				List<MongBangStripInstance> list2 = strip.EabC4JSU4Nf();
				for (int i = 0; i < list2.Count; i++)
				{
					MongBangStripInstance mongBangStripInstance2 = list2[i];
					if (mongBangStripInstance2 != null)
					{
						double startWorldXMm = mongBangStripInstance2.StartWorldXMm;
						double startWorldYMm = mongBangStripInstance2.StartWorldYMm;
						double num = mongBangStripInstance2.EndWorldXMm;
						double num2 = mongBangStripInstance2.EndWorldYMm;
						double num3 = num - startWorldXMm;
						double num4 = num2 - startWorldYMm;
						double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
						if (!(num5 >= 1.0))
						{
							if (mongBangStripInstance2.Length <= 0.0)
							{
								num5 = ((!(strip.Length > 0.0)) ? 1000.0 : strip.Length);
							}
							else
							{
								num5 = mongBangStripInstance2.Length;
							}
							num = startWorldXMm + num5;
							num2 = startWorldYMm;
							num3 = num5;
							num4 = 0.0;
						}
						double num6 = num3 / num5;
						double num7 = num4 / num5;
						double num8 = 0.0 - num7;
						double num9 = num6;
						double num10 = ((mongBangStripInstance2.Width <= 0.0) ? strip.Width : mongBangStripInstance2.Width);
						double num11;
						if (mongBangStripInstance2.B1 <= 0.0)
						{
							num11 = ((num10 > 0.0) ? (num10 * 0.5) : 600.0);
						}
						else
						{
							num11 = mongBangStripInstance2.B1;
						}
						double num12;
						if (mongBangStripInstance2.B2 <= 0.0)
						{
							num12 = ((num10 <= 0.0) ? 600.0 : (num10 * 0.5));
						}
						else
						{
							num12 = mongBangStripInstance2.B2;
						}
						double beamWidth;
						if (mongBangStripInstance2.BeamWidth <= 0.0)
						{
							beamWidth = ((strip.BeamWidth <= 0.0) ? 400.0 : strip.BeamWidth);
						}
						else
						{
							beamWidth = mongBangStripInstance2.BeamWidth;
						}
						List<Point> dvDRJwbmnT = new List<Point>(4)
						{
							new Point(startWorldXMm + num8 * num11, startWorldYMm + num9 * num11),
							new Point(num + num8 * num11, num2 + num9 * num11),
							new Point(num - num8 * num12, num2 - num9 * num12),
							new Point(startWorldXMm - num8 * num12, startWorldYMm - num9 * num12)
						};
						R5Uiemu6sCN.Add(new cXxpGeRJG8b1yOEbuMuL
						{
							dKHRJhmjUcy = strip,
							StartX = startWorldXMm,
							StartY = startWorldYMm,
							EndX = num,
							EndY = num2,
							Ux = num6,
							Uy = num7,
							Lx = num8,
							Ly = num9,
							Length = num5,
							B1 = num11,
							B2 = num12,
							BeamWidth = beamWidth,
							dvDRJwbmnT1 = dvDRJwbmnT
						});
					}
				}
			}
		}
		if (MrRieMI5ITC.Columns == null)
		{
			return;
		}
		foreach (MongBangPlanColumn column in MrRieMI5ITC.Columns)
		{
			if (column == null)
			{
				continue;
			}
			bool smRRJ25yG2v = false;
			if (column.ElementIdValue <= 0L || !hashSet.Contains(column.ElementIdValue))
			{
				foreach (Point item in list)
				{
					Point current4 = item;
					double num13 = column.CenterXMm - current4.X;
					double num14 = column.CenterYMm - current4.Y;
					if (!(num13 * num13 + num14 * num14 > 22500.0))
					{
						smRRJ25yG2v = true;
						break;
					}
				}
			}
			else
			{
				smRRJ25yG2v = true;
			}
			mg9iejGUrxR.Add(new mc6HTeRJQsXH886ALRhZ
			{
				Column = column,
				HoiRJ61DHpb = Math.Cos(column.RotationRad),
				XyvRJrUDXvd = Math.Sin(column.RotationRad),
				Pc7RJX0RTeY = Math.Max(40.0, column.WidthXMm * 0.5),
				SPdRJ0NTWqU = Math.Max(40.0, column.DepthYMm * 0.5),
				smRRJ25yG2v = smRRJ25yG2v
			});
		}
	}

	private void LHrii28w19m()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		dqHieNYAokv.Clear();
		cGHiecbG572.Clear();
		B3bieTus50F.Clear();
		CFHie3Bhrrq.Clear();
		eBlieZC7p4F.Clear();
		e5Pie4goBt4.Clear();
		if (MrRieMI5ITC?.Grids != null)
		{
			foreach (MongBangPlanGrid grid in MrRieMI5ITC.Grids)
			{
				if (grid != null)
				{
					Point point_ = new Point(grid.X1Mm, grid.Y1Mm);
					Point point_2 = new Point(grid.X2Mm, grid.Y2Mm);
					rtGieHxv6Sw(point_, point_2, bool_7: true, bool_8: true);
					string string_ = ((!string.IsNullOrWhiteSpace(grid.Name)) ? ("Trục " + grid.Name.Trim()) : "Lưới trục");
					whLieUwKNZF(point_, point_2, string_);
				}
			}
		}
		foreach (cXxpGeRJG8b1yOEbuMuL item2 in R5Uiemu6sCN)
		{
			string text = ((!string.IsNullOrWhiteSpace(item2.dKHRJhmjUcy?.StripMark)) ? item2.dKHRJhmjUcy.StripMark : "Móng");
			Point point_3 = new Point(item2.StartX, item2.StartY);
			Point point_4 = new Point(item2.EndX, item2.EndY);
			rtGieHxv6Sw(point_3, point_4, bool_7: true, bool_8: true);
			whLieUwKNZF(point_3, point_4, text + " (Tim tuyến)");
			List<Point> dvDRJwbmnT = item2.dvDRJwbmnT1;
			for (int i = 0; i < 4; i++)
			{
				dqHieNYAokv.Add(dvDRJwbmnT[i]);
				rtGieHxv6Sw(dvDRJwbmnT[i], dvDRJwbmnT[(i + 1) % 4], bool_7: false, bool_8: true);
			}
			whLieUwKNZF(dvDRJwbmnT[0], dvDRJwbmnT[1], text + " (Mép bản)");
			whLieUwKNZF(dvDRJwbmnT[3], dvDRJwbmnT[2], text + " (Mép bản)");
			double num = Math.Max(40.0, item2.BeamWidth * 0.5);
			Point val = new Point(item2.StartX + item2.Lx * num, item2.StartY + item2.Ly * num);
			Point val2 = new Point(item2.EndX + item2.Lx * num, item2.EndY + item2.Ly * num);
			Point val3 = new Point(item2.EndX - item2.Lx * num, item2.EndY - item2.Ly * num);
			Point val4 = new Point(item2.StartX - item2.Lx * num, item2.StartY - item2.Ly * num);
			dqHieNYAokv.Add(val);
			dqHieNYAokv.Add(val2);
			dqHieNYAokv.Add(val3);
			dqHieNYAokv.Add(val4);
			rtGieHxv6Sw(val, val2, bool_7: false, bool_8: true);
			rtGieHxv6Sw(val2, val3, bool_7: false, bool_8: false);
			rtGieHxv6Sw(val3, val4, bool_7: false, bool_8: true);
			rtGieHxv6Sw(val4, val, bool_7: false, bool_8: false);
			whLieUwKNZF(val, val2, text + " (Mép dầm)");
			whLieUwKNZF(val4, val3, text + " (Mép dầm)");
		}
		foreach (mc6HTeRJQsXH886ALRhZ item3 in mg9iejGUrxR)
		{
			MongBangPlanColumn column = item3.Column;
			string text2;
			if (string.IsNullOrWhiteSpace(column.Name))
			{
				text2 = ((!column.IsWall) ? "Cột" : "Vách");
			}
			else
			{
				text2 = column.Name;
			}
			Point item = new Point(column.CenterXMm, column.CenterYMm);
			B3bieTus50F.Add(item);
			double hoiRJ61DHpb = item3.HoiRJ61DHpb;
			double xyvRJrUDXvd = item3.XyvRJrUDXvd;
			double num2 = 0.0 - item3.XyvRJrUDXvd;
			double hoiRJ61DHpb2 = item3.HoiRJ61DHpb;
			Point val5 = new Point(item.X - hoiRJ61DHpb * item3.Pc7RJX0RTeY - num2 * item3.SPdRJ0NTWqU, item.Y - xyvRJrUDXvd * item3.Pc7RJX0RTeY - hoiRJ61DHpb2 * item3.SPdRJ0NTWqU);
			Point val6 = new Point(item.X + hoiRJ61DHpb * item3.Pc7RJX0RTeY - num2 * item3.SPdRJ0NTWqU, item.Y + xyvRJrUDXvd * item3.Pc7RJX0RTeY - hoiRJ61DHpb2 * item3.SPdRJ0NTWqU);
			Point val7 = new Point(item.X + hoiRJ61DHpb * item3.Pc7RJX0RTeY + num2 * item3.SPdRJ0NTWqU, item.Y + xyvRJrUDXvd * item3.Pc7RJX0RTeY + hoiRJ61DHpb2 * item3.SPdRJ0NTWqU);
			Point val8 = new Point(item.X - hoiRJ61DHpb * item3.Pc7RJX0RTeY + num2 * item3.SPdRJ0NTWqU, item.Y - xyvRJrUDXvd * item3.Pc7RJX0RTeY + hoiRJ61DHpb2 * item3.SPdRJ0NTWqU);
			dqHieNYAokv.Add(val5);
			dqHieNYAokv.Add(val6);
			dqHieNYAokv.Add(val7);
			dqHieNYAokv.Add(val8);
			rtGieHxv6Sw(val5, val6, bool_7: false, bool_8: true);
			rtGieHxv6Sw(val6, val7, bool_7: false, bool_8: true);
			rtGieHxv6Sw(val7, val8, bool_7: false, bool_8: true);
			rtGieHxv6Sw(val8, val5, bool_7: false, bool_8: true);
			whLieUwKNZF(val5, val6, text2 + " (Cạnh cột)");
			whLieUwKNZF(val6, val7, text2 + " (Cạnh cột)");
			whLieUwKNZF(val7, val8, text2 + " (Cạnh cột)");
			whLieUwKNZF(val8, val5, text2 + " (Cạnh cột)");
		}
		int count = eBlieZC7p4F.Count;
		for (int j = 0; j < count; j++)
		{
			IoS1bbRJf5rSBYBJBXLZ ioS1bbRJf5rSBYBJBXLZ = eBlieZC7p4F[j];
			for (int k = j + 1; k < count; k++)
			{
				IoS1bbRJf5rSBYBJBXLZ ioS1bbRJf5rSBYBJBXLZ2 = eBlieZC7p4F[k];
				if (!(ioS1bbRJf5rSBYBJBXLZ.SYcRJSI5xUJ >= ioS1bbRJf5rSBYBJBXLZ2.M0xRJyV0bOm - 1.0) || ioS1bbRJf5rSBYBJBXLZ.M0xRJyV0bOm > ioS1bbRJf5rSBYBJBXLZ2.SYcRJSI5xUJ + 1.0 || ioS1bbRJf5rSBYBJBXLZ.kZFRJ8cyA0y < ioS1bbRJf5rSBYBJBXLZ2.CQWRJWMC5fr - 1.0 || ioS1bbRJf5rSBYBJBXLZ.CQWRJWMC5fr > ioS1bbRJf5rSBYBJBXLZ2.kZFRJ8cyA0y + 1.0 || !lowiifbuORj(ioS1bbRJf5rSBYBJBXLZ.P1, ioS1bbRJf5rSBYBJBXLZ.qSARJIKPN9y, ioS1bbRJf5rSBYBJBXLZ2.P1, ioS1bbRJf5rSBYBJBXLZ2.qSARJIKPN9y, out var point_5))
				{
					continue;
				}
				bool flag = false;
				for (int l = 0; l < CFHie3Bhrrq.Count; l++)
				{
					Point val9 = CFHie3Bhrrq[l];
					if (!(Math.Abs(val9.X - point_5.X) >= 1.0) && Math.Abs(val9.Y - point_5.Y) < 1.0)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					CFHie3Bhrrq.Add(point_5);
				}
			}
		}
	}

	private static bool lowiifbuORj(Point point_10, Point point_11, Point point_12, Point point_13, out Point point_14)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		point_14 = default;
		double num = point_11.X - point_10.X;
		double num2 = point_11.Y - point_10.Y;
		double num3 = point_13.X - point_12.X;
		double num4 = point_13.Y - point_12.Y;
		double num5 = num * num4 - num2 * num3;
		if (Math.Abs(num5) >= 1E-06)
		{
			double num6 = point_12.X - point_10.X;
			double num7 = point_12.Y - point_10.Y;
			double num8 = (num6 * num4 - num7 * num3) / num5;
			double num9 = (num6 * num2 - num7 * num) / num5;
			if (!(num8 >= -1E-05) || num8 > 1.00001 || num9 < -1E-05 || !(num9 <= 1.00001))
			{
				return false;
			}
			num8 = Math.Max(0.0, Math.Min(1.0, num8));
			point_14 = new Point(point_10.X + num8 * num, point_10.Y + num8 * num2);
			return true;
		}
		return false;
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		dc.DrawRectangle(CanvasBgBrush, null, new Rect(0.0, 0.0, ActualWidth, ActualHeight));
		WimiiI4puEM(dc);
		if (!e0WiiiqP52m(MrRieMI5ITC))
		{
			if (ToolMode == MongBangPlanToolMode.Select && ak3ieW36tFV < 0)
			{
				D6niiy5CZLk(dc);
			}
		}
		else
		{
			if (rxbieA9TMQI == null || !(Math.Abs(CaRieFY0c2a - CrvieP6wuUE) <= 1E-09))
			{
				rxbieA9TMQI = KgWiiaRGqUt();
				CaRieFY0c2a = CrvieP6wuUE;
			}
			if (rxbieA9TMQI != null)
			{
				dc.PushTransform(new TranslateTransform(p7SieR5nvoR, GBmieJ4U1vA));
				dc.DrawDrawing((Drawing)rxbieA9TMQI);
				dc.Pop();
			}
			if (ToolMode == MongBangPlanToolMode.Select && ak3ieW36tFV < 0)
			{
				cU1iiSqlExc(dc);
				RBZiiWRqvSb(dc);
			}
		}
		if (ToolMode != MongBangPlanToolMode.Select || ak3ieW36tFV >= 0)
		{
			RFHii8S1xTr(dc);
		}
	}

	private void WimiiI4puEM(DrawingContext drawingContext_0)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		if (ActualWidth >= 20.0 && !(ActualHeight < 20.0) && CrvieP6wuUE > 0.0)
		{
			double num = 1000.0;
			int num2 = 0;
			while (!(num * CrvieP6wuUE >= 42.0) && num2 < 30)
			{
				num *= 2.0;
				num2++;
			}
			num2 = 0;
			while (!(num * CrvieP6wuUE <= 140.0) && num2 < 30)
			{
				num *= 0.5;
				num2++;
			}
			double num3 = (0.0 - p7SieR5nvoR) / CrvieP6wuUE;
			double num4 = (ActualWidth - p7SieR5nvoR) / CrvieP6wuUE;
			double num5 = (0.0 - (0.0 - GBmieJ4U1vA)) / CrvieP6wuUE;
			double num6 = (0.0 - (ActualHeight - GBmieJ4U1vA)) / CrvieP6wuUE;
			for (double num7 = Math.Floor(num3 / num) * num; num7 <= num4 + 0.001; num7 += num)
			{
				double num8 = num7 * CrvieP6wuUE + p7SieR5nvoR;
				drawingContext_0.DrawLine(n8xilhCBko7, new Point(num8, 0.0), new Point(num8, ActualHeight));
			}
			for (double num9 = Math.Floor(num6 / num) * num; num9 <= num5 + 0.001; num9 += num)
			{
				double num10 = (0.0 - num9) * CrvieP6wuUE + GBmieJ4U1vA;
				drawingContext_0.DrawLine(n8xilhCBko7, new Point(0.0, num10), new Point(ActualWidth, num10));
			}
			Point val = S(0.0, 0.0);
			if (val.X >= -20.0 && val.X <= ActualWidth + 20.0 && val.Y >= -20.0 && val.Y <= ActualHeight + 20.0)
			{
				drawingContext_0.DrawLine(cPvilwLf9r9, new Point(val.X - 10.0, val.Y), new Point(val.X + 10.0, val.Y));
				drawingContext_0.DrawLine(cPvilwLf9r9, new Point(val.X, val.Y - 10.0), new Point(val.X, val.Y + 10.0));
			}
		}
	}

	private void D6niiy5CZLk(DrawingContext drawingContext_0)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		if (ActualWidth >= 60.0 && ActualHeight >= 40.0)
		{
			FormattedText formattedText = new FormattedText("Chưa có tuyến móng. Nhấn \"Quét Mặt Bằng Revit\" để chọn cấu kiện hoặc \"+ Kẻ Tuyến\" để vẽ trực tiếp.", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, DJ8ilHmmwLm, 12.5, TextPrimaryBrush, vSqieDL7xBY);
			double num = Math.Min(ActualWidth - 32.0, formattedText.Width + 28.0);
			double num2 = formattedText.Height + 18.0;
			double num3 = 0.5 * (ActualWidth - num);
			double num4 = 0.5 * (ActualHeight - num2);
			drawingContext_0.DrawRoundedRectangle(XfEilCaC5kH, YOiil6N1p2x, new Rect(num3, num4, num, num2), 5.0, 5.0);
			drawingContext_0.DrawText(formattedText, new Point(0.5 * (ActualWidth - formattedText.Width), num4 + 9.0));
		}
	}

	private void cU1iiSqlExc(DrawingContext drawingContext_0)
	{
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		if (hSUie2yJh6s < 0 || IFvie9hkw9x == null)
		{
			if (F6Eie01sr9W == null)
			{
				if (XqEieXjpjAL == null)
				{
					return;
				}
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					List<Point> dvDRJwbmnT = XqEieXjpjAL.dvDRJwbmnT1;
					Point val = dvDRJwbmnT[0];
					double x = val.X;
					val = dvDRJwbmnT[0];
					streamGeometryContext.BeginFigure(S(x, val.Y), isFilled: false, isClosed: true);
					for (int i = 1; i < dvDRJwbmnT.Count; i++)
					{
						val = dvDRJwbmnT[i];
						double x2 = val.X;
						val = dvDRJwbmnT[i];
						streamGeometryContext.LineTo(S(x2, val.Y), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry).Freeze();
				drawingContext_0.DrawGeometry(null, Nsyil5fn0bH, streamGeometry);
			}
			else
			{
				MongBangPlanColumn column = F6Eie01sr9W.Column;
				Point val2 = S(column.CenterXMm, column.CenterYMm);
				double num = Math.Max(3.0, F6Eie01sr9W.Pc7RJX0RTeY * CrvieP6wuUE + 2.0);
				double num2 = Math.Max(3.0, F6Eie01sr9W.SPdRJ0NTWqU * CrvieP6wuUE + 2.0);
				double angle = (0.0 - column.RotationRad) * 180.0 / Math.PI;
				drawingContext_0.PushTransform(new RotateTransform(angle, val2.X, val2.Y));
				drawingContext_0.DrawRectangle(Ij5ilj7VvXc, Nsyil5fn0bH, new Rect(val2.X - num, val2.Y - num2, num * 2.0, num2 * 2.0));
				drawingContext_0.Pop();
				string string_ = (F6Eie01sr9W.smRRJ25yG2v ? (column.Name + ": Đang là gối (Click để bỏ)") : (column.Name + ": Click để gắn làm gối"));
				kNaiiFleT1Q(drawingContext_0, string_, new Point(val2.X + 12.0, val2.Y - 26.0), RKmilcoh4mC);
			}
			return;
		}
		cXxpGeRJG8b1yOEbuMuL cXxpGeRJG8b1yOEbuMuL2 = null;
		for (int j = 0; j < R5Uiemu6sCN.Count; j++)
		{
			if (R5Uiemu6sCN[j].dKHRJhmjUcy == IFvie9hkw9x)
			{
				cXxpGeRJG8b1yOEbuMuL2 = R5Uiemu6sCN[j];
				break;
			}
		}
		if (cXxpGeRJG8b1yOEbuMuL2 != null)
		{
			Point val3 = ((hSUie2yJh6s != 0) ? S(cXxpGeRJG8b1yOEbuMuL2.EndX, cXxpGeRJG8b1yOEbuMuL2.EndY) : S(cXxpGeRJG8b1yOEbuMuL2.StartX, cXxpGeRJG8b1yOEbuMuL2.StartY));
			string string_2 = ((hSUie2yJh6s != 0) ? "Kéo chỉnh điểm cuối (End) - OSNAP/Ortho" : "Kéo chỉnh điểm đầu (Start) - OSNAP/Ortho");
			kNaiiFleT1Q(drawingContext_0, string_2, new Point(val3.X + 12.0, val3.Y - 26.0), RKmilcoh4mC);
		}
	}

	private void RBZiiWRqvSb(DrawingContext drawingContext_0)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		if (IFvie9hkw9x == null)
		{
			return;
		}
		cXxpGeRJG8b1yOEbuMuL cXxpGeRJG8b1yOEbuMuL2 = null;
		for (int i = 0; i < R5Uiemu6sCN.Count; i++)
		{
			if (R5Uiemu6sCN[i].dKHRJhmjUcy == IFvie9hkw9x)
			{
				cXxpGeRJG8b1yOEbuMuL2 = R5Uiemu6sCN[i];
				break;
			}
		}
		if (cXxpGeRJG8b1yOEbuMuL2 != null)
		{
			Point val = S(cXxpGeRJG8b1yOEbuMuL2.StartX, cXxpGeRJG8b1yOEbuMuL2.StartY);
			Point val2 = S(cXxpGeRJG8b1yOEbuMuL2.EndX, cXxpGeRJG8b1yOEbuMuL2.EndY);
			drawingContext_0.DrawRectangle((hSUie2yJh6s != 0) ? MKqil3WZ3OO : icJilZTJT2j, ffpiluYRl0F, new Rect(val.X - 3.5, val.Y - 3.5, 7.0, 7.0));
			drawingContext_0.DrawRectangle((hSUie2yJh6s != 1) ? MKqil3WZ3OO : icJilZTJT2j, ffpiluYRl0F, new Rect(val2.X - 3.5, val2.Y - 3.5, 7.0, 7.0));
		}
	}

	private void RFHii8S1xTr(DrawingContext drawingContext_0)
	{
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		if (ToolMode != MongBangPlanToolMode.ExtendTrim || ak3ieW36tFV >= 0)
		{
			if (ToolMode != MongBangPlanToolMode.RemoveSupport || ak3ieW36tFV >= 0)
			{
				if ((ak3ieW36tFV >= 0 || ToolMode == MongBangPlanToolMode.PickStripLength) && VGsiiPStYdG(out var point_, out var vector_, out var double_))
				{
					Point point_2 = S(point_.X, point_.Y);
					Point point_3 = S(point_.X + vector_.X * 1000.0, point_.Y + vector_.Y * 1000.0);
					Rect rect_ = new Rect(-20.0, -20.0, ActualWidth + 40.0, ActualHeight + 40.0);
					if (xXJii7oEM50(point_2, point_3, rect_, out var point_4, out var point_5))
					{
						drawingContext_0.DrawLine(qWfiMV5gjhK, point_4, point_5);
					}
				}
				foreach (VD8ORVRJ7CZQYTrs51bb item in DAmie1cElbw)
				{
					drawingContext_0.DrawLine(fq7ilOuxbJE, S(item.xvjRJORIP1c.X, item.xvjRJORIP1c.Y), S(item.e5eRJqfTXXP.X, item.e5eRJqfTXXP.Y));
				}
				Point val = default;
				Point val2 = default;
				bool flag = false;
				if (ak3ieW36tFV < 0)
				{
					if (ToolMode != MongBangPlanToolMode.Select && qOTiefK4OdG)
					{
						val = xShieIWkV2G;
						val2 = (wuviij8xAP4(out var point_6) ? point_6 : bAQiey5HuRV);
						if (ToolMode == MongBangPlanToolMode.PickStripLength && VGsiiPStYdG(out var point_7, out var vector_2, out double_))
						{
							double num = (val.X - point_7.X) * vector_2.X + (val.Y - point_7.Y) * vector_2.Y;
							if ((val2.X - point_7.X) * vector_2.X + (val2.Y - point_7.Y) * vector_2.Y < num)
							{
								Point val3 = val;
								val = val2;
								val2 = val3;
							}
						}
						flag = true;
					}
				}
				else
				{
					val = ((ak3ieW36tFV == 0) ? WZRie5mI85M : pa7ie89yGh2);
					val2 = ((ak3ieW36tFV == 0) ? pa7ie89yGh2 : WZRie5mI85M);
					flag = true;
				}
				if (!flag)
				{
					if (ToolMode == MongBangPlanToolMode.PickStripLength && IFvie9hkw9x != null)
					{
						Point center = S(bAQiey5HuRV.X, bAQiey5HuRV.Y);
						drawingContext_0.DrawEllipse(MKqil3WZ3OO, ffpiluYRl0F, center, 3.5, 3.5);
					}
				}
				else
				{
					SLRiiqM9rZ5(drawingContext_0, val, val2);
				}
				if (rA5ie7jrvXx)
				{
					Point point = S(uqHieOXXsrM.X, uqHieOXXsrM.Y);
					Point point2 = S(iVxieqXb14m.X, iVxieqXb14m.Y);
					drawingContext_0.DrawLine(SXdilzijrii, point, point2);
					drawingContext_0.DrawRectangle(oKmilo4wda3, ffpiluYRl0F, new Rect(point2.X - 3.5, point2.Y - 3.5, 7.0, 7.0));
				}
				if (QybieuWn07J != null)
				{
					HnXiigqkpLA(drawingContext_0, QybieuWn07J);
				}
			}
			else
			{
				GxfiiuysRmP(drawingContext_0);
			}
		}
		else
		{
			kfFii5cCUab(drawingContext_0);
		}
	}

	private void kfFii5cCUab(DrawingContext drawingContext_0)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		if (UZxiegj1IFF)
		{
			Point val = S(fTbieakOpHP.X, fTbieakOpHP.Y);
			Point val2 = S(i9YieKRmjr5.X, i9YieKRmjr5.Y);
			Rect rect_ = new Rect(-20.0, -20.0, ActualWidth + 40.0, ActualHeight + 40.0);
			if (xXJii7oEM50(val, val2, rect_, out var point_, out var point_2))
			{
				drawingContext_0.DrawLine(brEilA83X4S, point_, point_2);
			}
			drawingContext_0.DrawLine(VVsilk327ph, val, val2);
			if (d9Ziek5OrF8 != null && d9Ziek5OrF8.Sa9RJEPHf0n != null)
			{
				vtqmjaRJKGdEqPx7UL13 vtqmjaRJKGdEqPx7UL14 = d9Ziek5OrF8;
				cXxpGeRJG8b1yOEbuMuL sa9RJEPHf0n = vtqmjaRJKGdEqPx7UL14.Sa9RJEPHf0n;
				Point val3 = new Point(sa9RJEPHf0n.StartX, sa9RJEPHf0n.StartY);
				Point val4 = new Point(sa9RJEPHf0n.EndX, sa9RJEPHf0n.EndY);
				if (vtqmjaRJKGdEqPx7UL14.BJ3RJ4r8Kvd)
				{
					Vector val5 = vtqmjaRJKGdEqPx7UL14.jpQRJonnm3R - val3;
					double length = val5.Length;
					val5 = vtqmjaRJKGdEqPx7UL14.kZZRJkvMlpw - val4;
					bool flag = length > val5.Length;
					Point point_3 = (flag ? vtqmjaRJKGdEqPx7UL14.jpQRJonnm3R : val4);
					Point point_4 = (flag ? val3 : vtqmjaRJKGdEqPx7UL14.kZZRJkvMlpw);
					StreamGeometry geometry = biFii1YQAsb(point_3, point_4, sa9RJEPHf0n.Lx, sa9RJEPHf0n.Ly, sa9RJEPHf0n.B1, sa9RJEPHf0n.B2);
					drawingContext_0.DrawGeometry(bqKilahmUoo, DeoilFZ2YpY, geometry);
					double num = Math.Max(40.0, sa9RJEPHf0n.BeamWidth * 0.5);
					drawingContext_0.DrawLine(zk4ilYNasfo, S(point_3.X + sa9RJEPHf0n.Lx * num, point_3.Y + sa9RJEPHf0n.Ly * num), S(point_4.X + sa9RJEPHf0n.Lx * num, point_4.Y + sa9RJEPHf0n.Ly * num));
					drawingContext_0.DrawLine(zk4ilYNasfo, S(point_3.X - sa9RJEPHf0n.Lx * num, point_3.Y - sa9RJEPHf0n.Ly * num), S(point_4.X - sa9RJEPHf0n.Lx * num, point_4.Y - sa9RJEPHf0n.Ly * num));
					drawingContext_0.DrawLine(zk4ilYNasfo, S(point_3.X, point_3.Y), S(point_4.X, point_4.Y));
					Point val6 = S(vtqmjaRJKGdEqPx7UL14.aQ6RJY6f5Ym.X, vtqmjaRJKGdEqPx7UL14.aQ6RJY6f5Ym.Y);
					drawingContext_0.DrawEllipse(CWBilG0VVdT, ffpiluYRl0F, val6, 4.0, 4.0);
					string string_ = $"EXTEND (+{vtqmjaRJKGdEqPx7UL14.lwkRJdFPA8W:0} mm) -> L = {vtqmjaRJKGdEqPx7UL14.qfQRJpSL5Qb:0} mm";
					Point val7 = ((!HWmie6ZTqI3) ? val6 : i1nierehaxt);
					kNaiiFleT1Q(drawingContext_0, string_, new Point(val7.X + 12.0, val7.Y - 28.0), CWBilG0VVdT);
				}
				else
				{
					StreamGeometry geometry2 = biFii1YQAsb(vtqmjaRJKGdEqPx7UL14.S2eRJAZhXjh, vtqmjaRJKGdEqPx7UL14.CSXRJFp2CjR, sa9RJEPHf0n.Lx, sa9RJEPHf0n.Ly, sa9RJEPHf0n.B1, sa9RJEPHf0n.B2);
					drawingContext_0.DrawGeometry(tmnilKojkEu, VnQildPD1pM, geometry2);
					Point point = S(vtqmjaRJKGdEqPx7UL14.aQ6RJY6f5Ym.X + sa9RJEPHf0n.Lx * sa9RJEPHf0n.B1, vtqmjaRJKGdEqPx7UL14.aQ6RJY6f5Ym.Y + sa9RJEPHf0n.Ly * sa9RJEPHf0n.B1);
					Point point2 = S(vtqmjaRJKGdEqPx7UL14.aQ6RJY6f5Ym.X - sa9RJEPHf0n.Lx * sa9RJEPHf0n.B2, vtqmjaRJKGdEqPx7UL14.aQ6RJY6f5Ym.Y - sa9RJEPHf0n.Ly * sa9RJEPHf0n.B2);
					drawingContext_0.DrawLine(L5TilpotsLi, point, point2);
					Point val8 = S(vtqmjaRJKGdEqPx7UL14.aQ6RJY6f5Ym.X, vtqmjaRJKGdEqPx7UL14.aQ6RJY6f5Ym.Y);
					string string_2 = $"TRIM (-{vtqmjaRJKGdEqPx7UL14.lwkRJdFPA8W:0} mm) -> L = {vtqmjaRJKGdEqPx7UL14.qfQRJpSL5Qb:0} mm";
					Point val9 = ((!HWmie6ZTqI3) ? val8 : i1nierehaxt);
					kNaiiFleT1Q(drawingContext_0, string_2, new Point(val9.X + 12.0, val9.Y - 28.0), MCail4YCIqX);
				}
			}
		}
		else if (mfiieouMSEc != null)
		{
			Point point3 = S(mfiieouMSEc.P1.X, mfiieouMSEc.P1.Y);
			Point point4 = S(mfiieouMSEc.qGZRJasHHwP.X, mfiieouMSEc.qGZRJasHHwP.Y);
			drawingContext_0.DrawLine(VVsilk327ph, point3, point4);
			Point val10 = (Point)(HWmie6ZTqI3 ? i1nierehaxt : new Point(0.5 * (point3.X + point4.X), 0.5 * (point3.Y + point4.Y)));
			string string_3 = (string.IsNullOrWhiteSpace(mfiieouMSEc.Name) ? "Biên chuẩn (Click để chọn)" : ("Biên chuẩn: " + mfiieouMSEc.Name));
			kNaiiFleT1Q(drawingContext_0, string_3, new Point(val10.X + 12.0, val10.Y - 26.0), F97ilNnrexG);
		}
	}

	private void GxfiiuysRmP(DrawingContext drawingContext_0)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		if (F6Eie01sr9W != null)
		{
			MongBangPlanColumn column = F6Eie01sr9W.Column;
			Point val = S(column.CenterXMm, column.CenterYMm);
			double num = Math.Max(3.0, F6Eie01sr9W.Pc7RJX0RTeY * CrvieP6wuUE + 2.5);
			double num2 = Math.Max(3.0, F6Eie01sr9W.SPdRJ0NTWqU * CrvieP6wuUE + 2.5);
			double angle = (0.0 - column.RotationRad) * 180.0 / Math.PI;
			drawingContext_0.PushTransform(new RotateTransform(angle, val.X, val.Y));
			drawingContext_0.DrawRectangle(dwRilEhtMVG, mwBilttIWU3, new Rect(val.X - num, val.Y - num2, num * 2.0, num2 * 2.0));
			drawingContext_0.Pop();
			string string_ = "Click: Bỏ gối '" + column.Name + "' khỏi tuyến | Shift+Click: Xóa khỏi Mặt bằng";
			kNaiiFleT1Q(drawingContext_0, string_, new Point(val.X + 12.0, val.Y - 26.0), MCail4YCIqX);
		}
	}

	private StreamGeometry biFii1YQAsb(Point point_10, Point point_11, double double_7, double double_8, double double_9, double double_10)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(S(point_10.X + double_7 * double_9, point_10.Y + double_8 * double_9), isFilled: true, isClosed: true);
			streamGeometryContext.LineTo(S(point_11.X + double_7 * double_9, point_11.Y + double_8 * double_9), isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(S(point_11.X - double_7 * double_10, point_11.Y - double_8 * double_10), isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(S(point_10.X - double_7 * double_10, point_10.Y - double_8 * double_10), isStroked: true, isSmoothJoin: false);
		}
		((Freezable)streamGeometry).Freeze();
		return streamGeometry;
	}

	private static bool xXJii7oEM50(Point point_10, Point point_11, Rect rect_0, out Point point_12, out Point point_13)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		point_12 = point_10;
		point_13 = point_11;
		double num = point_11.X - point_10.X;
		double num2 = point_11.Y - point_10.Y;
		if (num * num + num2 * num2 >= 1E-06)
		{
			double double_ = -1000000.0;
			double double_2 = 1000000.0;
			if (!DbsiiOhTcAp(0.0 - num, point_10.X - rect_0.Left, ref double_, ref double_2))
			{
				return false;
			}
			if (DbsiiOhTcAp(num, rect_0.Right - point_10.X, ref double_, ref double_2))
			{
				if (!DbsiiOhTcAp(0.0 - num2, point_10.Y - rect_0.Top, ref double_, ref double_2))
				{
					return false;
				}
				if (DbsiiOhTcAp(num2, rect_0.Bottom - point_10.Y, ref double_, ref double_2))
				{
					if (double_ <= double_2)
					{
						point_12 = new Point(point_10.X + double_ * num, point_10.Y + double_ * num2);
						point_13 = new Point(point_10.X + double_2 * num, point_10.Y + double_2 * num2);
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static bool DbsiiOhTcAp(double double_7, double double_8, ref double double_9, ref double double_10)
	{
		if (Math.Abs(double_7) >= 1E-09)
		{
			double num = double_8 / double_7;
			if (double_7 >= 0.0)
			{
				if (!(num >= double_9))
				{
					return false;
				}
				if (!(num >= double_10))
				{
					double_10 = num;
				}
			}
			else
			{
				if (!(num <= double_10))
				{
					return false;
				}
				if (num > double_9)
				{
					double_9 = num;
				}
			}
			return true;
		}
		return double_8 >= 0.0;
	}

	private void SLRiiqM9rZ5(DrawingContext drawingContext_0, Point point_10, Point point_11)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		double num = point_11.X - point_10.X;
		double num2 = point_11.Y - point_10.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		Point val = S(point_10.X, point_10.Y);
		Point val2 = S(point_11.X, point_11.Y);
		if (!(num3 < 10.0))
		{
			double num4 = num / num3;
			double num5 = 0.0 - num2 / num3;
			double num6 = num4;
			double num7 = ((IFvie9hkw9x == null || IFvie9hkw9x.B1 <= 0.0) ? 600.0 : IFvie9hkw9x.B1);
			double num8 = ((IFvie9hkw9x != null && !(IFvie9hkw9x.B2 <= 0.0)) ? IFvie9hkw9x.B2 : 600.0);
			double num9 = ((IFvie9hkw9x == null || IFvie9hkw9x.BeamWidth <= 0.0) ? 400.0 : IFvie9hkw9x.BeamWidth);
			double num10 = Math.Max(40.0, num9 * 0.5);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(S(point_10.X + num5 * num7, point_10.Y + num6 * num7), isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(S(point_11.X + num5 * num7, point_11.Y + num6 * num7), isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(S(point_11.X - num5 * num8, point_11.Y - num6 * num8), isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(S(point_10.X - num5 * num8, point_10.Y - num6 * num8), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(ggYilibC9w8, fuPil1v9vyv, streamGeometry);
			drawingContext_0.DrawLine(fuPil1v9vyv, S(point_10.X + num5 * num10, point_10.Y + num6 * num10), S(point_11.X + num5 * num10, point_11.Y + num6 * num10));
			drawingContext_0.DrawLine(fuPil1v9vyv, S(point_10.X - num5 * num10, point_10.Y - num6 * num10), S(point_11.X - num5 * num10, point_11.Y - num6 * num10));
		}
		drawingContext_0.DrawLine(sJJil7UNO5i, val, val2);
		drawingContext_0.DrawEllipse(MKqil3WZ3OO, ffpiluYRl0F, val, 3.5, 3.5);
		drawingContext_0.DrawEllipse(icJilZTJT2j, ffpiluYRl0F, val2, 3.5, 3.5);
		double value = Math.Atan2(num2, num) * 180.0 / Math.PI;
		string string_ = ((m3VieSSGxpw.Length <= 0) ? $"L = {num3:0} mm | {value:0.0}°" : $"L = {m3VieSSGxpw}_ mm | {value:0.0}°");
		Point point_12 = new Point(0.5 * (val.X + val2.X) + 12.0, 0.5 * (val.Y + val2.Y) - 26.0);
		kNaiiFleT1Q(drawingContext_0, string_, point_12, RKmilcoh4mC);
	}

	private void HnXiigqkpLA(DrawingContext drawingContext_0, G8XeUxRJ5EK1yTeHRWVV g8XeUxRJ5EK1yTeHRWVV_1)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		Point center = S(g8XeUxRJ5EK1yTeHRWVV_1.vnFRJuc7doF.X, g8XeUxRJ5EK1yTeHRWVV_1.vnFRJuc7doF.Y);
		int num;
		Pen fJVilgS9C4Q;
		if (g8XeUxRJ5EK1yTeHRWVV_1.Mode == MongBangOsnapModes.Center || g8XeUxRJ5EK1yTeHRWVV_1.Mode == MongBangOsnapModes.Perpendicular)
		{
			num = 1;
		}
		else
		{
			num = ((g8XeUxRJ5EK1yTeHRWVV_1.Mode == MongBangOsnapModes.Nearest) ? 1 : 0);
			if (num == 0)
			{
				fJVilgS9C4Q = wtKilq4kOMQ;
				goto IL_0031;
			}
		}
		fJVilgS9C4Q = FJVilgS9C4Q;
		goto IL_0031;
		IL_0031:
		Pen pen = fJVilgS9C4Q;
		Brush brush_ = ((num == 0) ? F97ilNnrexG : CWBilG0VVdT);
		switch (g8XeUxRJ5EK1yTeHRWVV_1.Mode)
		{
		case MongBangOsnapModes.Perpendicular:
			drawingContext_0.DrawLine(pen, new Point(center.X - 5.5, center.Y - 5.5), new Point(center.X - 5.5, center.Y + 5.5));
			drawingContext_0.DrawLine(pen, new Point(center.X - 5.5, center.Y + 5.5), new Point(center.X + 5.5, center.Y + 5.5));
			drawingContext_0.DrawLine(pen, new Point(center.X - 5.5, center.Y), new Point(center.X, center.Y));
			drawingContext_0.DrawLine(pen, new Point(center.X, center.Y), new Point(center.X, center.Y + 5.5));
			break;
		case MongBangOsnapModes.Intersection:
			drawingContext_0.DrawLine(pen, new Point(center.X - 5.5, center.Y - 5.5), new Point(center.X + 5.5, center.Y + 5.5));
			drawingContext_0.DrawLine(pen, new Point(center.X - 5.5, center.Y + 5.5), new Point(center.X + 5.5, center.Y - 5.5));
			break;
		case MongBangOsnapModes.Nearest:
			drawingContext_0.DrawLine(pen, new Point(center.X - 5.5, center.Y - 5.5), new Point(center.X + 5.5, center.Y - 5.5));
			drawingContext_0.DrawLine(pen, new Point(center.X - 5.5, center.Y + 5.5), new Point(center.X + 5.5, center.Y + 5.5));
			drawingContext_0.DrawLine(pen, new Point(center.X - 5.5, center.Y - 5.5), new Point(center.X + 5.5, center.Y + 5.5));
			drawingContext_0.DrawLine(pen, new Point(center.X - 5.5, center.Y + 5.5), new Point(center.X + 5.5, center.Y - 5.5));
			break;
		case MongBangOsnapModes.Center:
			drawingContext_0.DrawEllipse(null, pen, center, 5.5, 5.5);
			drawingContext_0.DrawLine(pen, new Point(center.X - 3.0, center.Y), new Point(center.X + 3.0, center.Y));
			drawingContext_0.DrawLine(pen, new Point(center.X, center.Y - 3.0), new Point(center.X, center.Y + 3.0));
			break;
		case MongBangOsnapModes.Midpoint:
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(new Point(center.X, center.Y - 5.5 - 1.0), isFilled: false, isClosed: true);
				streamGeometryContext.LineTo(new Point(center.X + 5.5 + 0.5, center.Y + 5.5), isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(new Point(center.X - 5.5 - 0.5, center.Y + 5.5), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(null, pen, streamGeometry);
			break;
		}
		case MongBangOsnapModes.Endpoint:
			drawingContext_0.DrawRectangle(null, pen, new Rect(center.X - 5.5, center.Y - 5.5, 11.0, 11.0));
			break;
		}
		kNaiiFleT1Q(drawingContext_0, g8XeUxRJ5EK1yTeHRWVV_1.Label, new Point(center.X + 10.0, center.Y - 24.0), brush_);
	}

	private DrawingGroup KgWiiaRGqUt()
	{
		DrawingGroup drawingGroup = new DrawingGroup();
		using (DrawingContext drawingContext_ = drawingGroup.Open())
		{
			try
			{
				nrBiiKaLsSl(drawingContext_);
				foreach (cXxpGeRJG8b1yOEbuMuL item in R5Uiemu6sCN)
				{
					if (item.dKHRJhmjUcy != IFvie9hkw9x && !cIPiex50AQ6.Contains(item.dKHRJhmjUcy))
					{
						QoBii4SPs6m(drawingContext_, item, bool_7: false, bool_8: false);
					}
				}
				foreach (cXxpGeRJG8b1yOEbuMuL item2 in R5Uiemu6sCN)
				{
					if (item2.dKHRJhmjUcy != IFvie9hkw9x && cIPiex50AQ6.Contains(item2.dKHRJhmjUcy))
					{
						QoBii4SPs6m(drawingContext_, item2, bool_7: false, bool_8: true);
					}
				}
				foreach (cXxpGeRJG8b1yOEbuMuL item3 in R5Uiemu6sCN)
				{
					if (item3.dKHRJhmjUcy == IFvie9hkw9x)
					{
						QoBii4SPs6m(drawingContext_, item3, bool_7: true, bool_8: false);
					}
				}
				zdfiiAYhBJu(drawingContext_);
				List<Rect> list_ = new List<Rect>();
				foreach (cXxpGeRJG8b1yOEbuMuL item4 in R5Uiemu6sCN)
				{
					if (item4.dKHRJhmjUcy == IFvie9hkw9x)
					{
						a8ZiiokYvSu(drawingContext_, item4, bool_7: true, bool_8: false, list_);
					}
				}
				foreach (cXxpGeRJG8b1yOEbuMuL item5 in R5Uiemu6sCN)
				{
					if (item5.dKHRJhmjUcy != IFvie9hkw9x && cIPiex50AQ6.Contains(item5.dKHRJhmjUcy))
					{
						a8ZiiokYvSu(drawingContext_, item5, bool_7: false, bool_8: true, list_);
					}
				}
				foreach (cXxpGeRJG8b1yOEbuMuL item6 in R5Uiemu6sCN)
				{
					if (item6.dKHRJhmjUcy != IFvie9hkw9x && !cIPiex50AQ6.Contains(item6.dKHRJhmjUcy))
					{
						a8ZiiokYvSu(drawingContext_, item6, bool_7: false, bool_8: false, list_);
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

	private void nrBiiKaLsSl(DrawingContext drawingContext_0)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (MrRieMI5ITC?.Grids == null)
		{
			return;
		}
		foreach (MongBangPlanGrid grid in MrRieMI5ITC.Grids)
		{
			if (grid == null)
			{
				continue;
			}
			Point val = v0tiil2vnRG(grid.X1Mm, grid.Y1Mm);
			Point val2 = v0tiil2vnRG(grid.X2Mm, grid.Y2Mm);
			Vector val3 = val2 - val;
			double length = val3.Length;
			if (length < 2.0)
			{
				continue;
			}
			val3 /= length;
			Point val4 = val - val3 * 18.0;
			Point val5 = val2 + val3 * 18.0;
			drawingContext_0.DrawLine(dEAilQvdA8T, val4, val5);
			if (!string.IsNullOrWhiteSpace(grid.Name))
			{
				sDriiEB2Ofj(drawingContext_0, grid.Name.Trim(), val4 - val3 * 10.5, 10.5);
				if (length > 80.0)
				{
					sDriiEB2Ofj(drawingContext_0, grid.Name.Trim(), val5 + val3 * 10.5, 10.5);
				}
			}
		}
	}

	private void sDriiEB2Ofj(DrawingContext drawingContext_0, string string_2, Point point_10, double double_7)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		drawingContext_0.DrawEllipse(Td3ilLWedVT, YOiil6N1p2x, point_10, double_7, double_7);
		double emSize = ((string_2.Length > 2) ? 9.0 : 10.5);
		FormattedText formattedText = new FormattedText(string_2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, JfkilUeEt7t, emSize, F97ilNnrexG, vSqieDL7xBY);
		drawingContext_0.DrawText(formattedText, new Point(point_10.X - 0.5 * formattedText.Width, point_10.Y - 0.5 * formattedText.Height));
	}

	private void QoBii4SPs6m(DrawingContext drawingContext_0, cXxpGeRJG8b1yOEbuMuL cXxpGeRJG8b1yOEbuMuL_1, bool bool_7, bool bool_8)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		MongBangStripModel dKHRJhmjUcy = cXxpGeRJG8b1yOEbuMuL_1.dKHRJhmjUcy;
		Brush brush;
		if (bool_7)
		{
			brush = u0XilMq6CFM;
		}
		else
		{
			brush = ((!bool_8) ? CExilexSTQ3 : W7pilld5CSA);
		}
		Pen pen;
		if (bool_7)
		{
			pen = kS7il0KSvWK;
		}
		else
		{
			pen = ((!bool_8) ? hJmilr7G78v : VjmilXtncdX);
		}
		Pen pen2;
		if (bool_7)
		{
			pen2 = Q71ilIrdZ9U;
		}
		else
		{
			pen2 = (bool_8 ? cH4ilfXVarO : wLUil2g75aQ);
		}
		Pen pen3 = (bool_7 ? Yt7ilSeJRPu : mJtilyr7aLv);
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			Point val = cXxpGeRJG8b1yOEbuMuL_1.dvDRJwbmnT1[0];
			double x = val.X;
			val = cXxpGeRJG8b1yOEbuMuL_1.dvDRJwbmnT1[0];
			streamGeometryContext.BeginFigure(v0tiil2vnRG(x, val.Y), isFilled: true, isClosed: true);
			for (int i = 1; i < cXxpGeRJG8b1yOEbuMuL_1.dvDRJwbmnT1.Count; i++)
			{
				val = cXxpGeRJG8b1yOEbuMuL_1.dvDRJwbmnT1[i];
				double x2 = val.X;
				val = cXxpGeRJG8b1yOEbuMuL_1.dvDRJwbmnT1[i];
				streamGeometryContext.LineTo(v0tiil2vnRG(x2, val.Y), isStroked: true, isSmoothJoin: false);
			}
		}
		((Freezable)streamGeometry).Freeze();
		drawingContext_0.DrawGeometry(brush, pen, streamGeometry);
		double num = Math.Max(50.0, dKHRJhmjUcy.BeamWidth * 0.5);
		double endX = cXxpGeRJG8b1yOEbuMuL_1.EndX;
		double endY = cXxpGeRJG8b1yOEbuMuL_1.EndY;
		Point val2 = v0tiil2vnRG(cXxpGeRJG8b1yOEbuMuL_1.StartX + cXxpGeRJG8b1yOEbuMuL_1.Lx * num, cXxpGeRJG8b1yOEbuMuL_1.StartY + cXxpGeRJG8b1yOEbuMuL_1.Ly * num);
		Point val3 = v0tiil2vnRG(endX + cXxpGeRJG8b1yOEbuMuL_1.Lx * num, endY + cXxpGeRJG8b1yOEbuMuL_1.Ly * num);
		Point val4 = v0tiil2vnRG(cXxpGeRJG8b1yOEbuMuL_1.StartX - cXxpGeRJG8b1yOEbuMuL_1.Lx * num, cXxpGeRJG8b1yOEbuMuL_1.StartY - cXxpGeRJG8b1yOEbuMuL_1.Ly * num);
		Point val5 = v0tiil2vnRG(endX - cXxpGeRJG8b1yOEbuMuL_1.Lx * num, endY - cXxpGeRJG8b1yOEbuMuL_1.Ly * num);
		if (!bool_7)
		{
			drawingContext_0.DrawLine(pen2, val2, val3);
			drawingContext_0.DrawLine(pen2, val4, val5);
		}
		else
		{
			StreamGeometry streamGeometry2 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				streamGeometryContext2.BeginFigure(val2, isFilled: true, isClosed: true);
				streamGeometryContext2.LineTo(val3, isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(val5, isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(val4, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry2).Freeze();
			drawingContext_0.DrawGeometry(H90il9XL44c, pen2, streamGeometry2);
		}
		Point val6 = v0tiil2vnRG(cXxpGeRJG8b1yOEbuMuL_1.StartX, cXxpGeRJG8b1yOEbuMuL_1.StartY);
		Point val7 = v0tiil2vnRG(endX, endY);
		drawingContext_0.DrawLine(pen3, val6, val7);
		Vector val8 = val7 - val6;
		double length = val8.Length;
		if (length > 14.0)
		{
			val8 /= length;
			Vector val9 = new Vector(0.0 - val8.Y, val8.X);
			drawingContext_0.DrawEllipse(bool_7 ? RKmilcoh4mC : TextMutedBrush, null, val6, 2.8, 2.8);
			double num2 = Math.Min(12.0, length * 0.25);
			double num3 = 4.2;
			Point val10 = val7;
			Point point = val10 - val8 * num2 + val9 * num3;
			Point point2 = val10 - val8 * num2 - val9 * num3;
			Pen pen4;
			if (bool_7)
			{
				pen4 = kS7il0KSvWK;
			}
			else
			{
				pen4 = (bool_8 ? VjmilXtncdX : hJmilr7G78v);
			}
			drawingContext_0.DrawLine(pen4, val10, point);
			drawingContext_0.DrawLine(pen4, val10, point2);
		}
	}

	private void a8ZiiokYvSu(DrawingContext drawingContext_0, cXxpGeRJG8b1yOEbuMuL cXxpGeRJG8b1yOEbuMuL_1, bool bool_7, bool bool_8, List<Rect> list_9)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		Point val = v0tiil2vnRG(cXxpGeRJG8b1yOEbuMuL_1.StartX, cXxpGeRJG8b1yOEbuMuL_1.StartY);
		Point val2 = v0tiil2vnRG(cXxpGeRJG8b1yOEbuMuL_1.EndX, cXxpGeRJG8b1yOEbuMuL_1.EndY);
		Vector val3 = val2 - val;
		double length = val3.Length;
		if (!(length >= 24.0))
		{
			return;
		}
		MongBangStripModel dKHRJhmjUcy = cXxpGeRJG8b1yOEbuMuL_1.dKHRJhmjUcy;
		double num = dKHRJhmjUcy.Width * CrvieP6wuUE;
		bool flag = !(length < 150.0) && num >= 18.0;
		bool flag2 = length >= 85.0;
		string textToFormat = ((!flag) ? dKHRJhmjUcy.StripMark : $"{dKHRJhmjUcy.StripMark} ({dKHRJhmjUcy.Width:0}x{dKHRJhmjUcy.BeamWidth:0})");
		Brush foreground;
		if (bool_7)
		{
			foreground = RKmilcoh4mC;
		}
		else
		{
			foreground = ((!bool_8) ? TextPrimaryBrush : CVkilTn4FXc);
		}
		FormattedText formattedText = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, (!bool_7) ? DJ8ilHmmwLm : JfkilUeEt7t, (!bool_7) ? 10.5 : 11.5, foreground, vSqieDL7xBY);
		FormattedText formattedText2 = null;
		double num2 = 4.5;
		double num3 = 0.0;
		double num4 = 0.0;
		Brush brush_ = null;
		Brush brush_2 = null;
		if (flag2)
		{
			string textToFormat2 = Ovsiidlibwf(dKHRJhmjUcy);
			gADiipYXljS(dKHRJhmjUcy.Status, out brush_, out brush_2);
			formattedText2 = new FormattedText(textToFormat2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, JfkilUeEt7t, 9.0, brush_2, vSqieDL7xBY);
			num3 = formattedText2.Width + 2.0 * num2;
			num4 = formattedText2.Height + 2.0;
		}
		double num5 = formattedText.Width + ((!flag2) ? 0.0 : (5.0 + num3));
		double double_ = Math.Max(formattedText.Height, num4);
		Vector val4 = val3 / length;
		Vector val5 = new Vector(0.0 - val4.Y, val4.X);
		Point val6 = new Point(0.5 * (val.X + val2.X), 0.5 * (val.Y + val2.Y));
		double num6 = Math.Max(16.0, 0.5 * num + 12.0);
		double num7 = Math.Min(65.0, length * 0.22);
		Point[] array = new Point[7]
		{
			val6,
			val6 + val5 * num6,
			val6 - val5 * num6,
			val6 + val4 * num7,
			val6 - val4 * num7,
			val6 + val4 * num7 + val5 * num6,
			val6 - val4 * num7 - val5 * num6
		};
		Point val7 = val6;
		Rect val8 = ArHiikqJugR(val6, num5, double_);
		bool flag3 = false;
		for (int i = 0; i < array.Length; i++)
		{
			Rect val9 = ArHiikqJugR(array[i], num5, double_);
			Rect val10 = new Rect(val9.X - 3.0, val9.Y - 3.0, val9.Width + 6.0, val9.Height + 6.0);
			bool flag4 = false;
			for (int j = 0; j < list_9.Count; j++)
			{
				if (val10.IntersectsWith(list_9[j]))
				{
					flag4 = true;
					break;
				}
			}
			if (!flag4)
			{
				val7 = array[i];
				val8 = val9;
				flag3 = true;
				break;
			}
		}
		if ((!flag3 && !bool_7) & flag)
		{
			formattedText = new FormattedText(dKHRJhmjUcy.StripMark, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, DJ8ilHmmwLm, 10.0, foreground, vSqieDL7xBY);
			flag2 = false;
			num5 = formattedText.Width;
			double_ = formattedText.Height;
			val7 = val6;
			val8 = ArHiikqJugR(val6, num5, double_);
			for (int k = 0; k < array.Length; k++)
			{
				Rect val11 = ArHiikqJugR(array[k], num5, double_);
				Rect val12 = new Rect(val11.X - 3.0, val11.Y - 3.0, val11.Width + 6.0, val11.Height + 6.0);
				bool flag5 = false;
				for (int l = 0; l < list_9.Count; l++)
				{
					if (val12.IntersectsWith(list_9[l]))
					{
						flag5 = true;
						break;
					}
				}
				if (!flag5)
				{
					val7 = array[k];
					val8 = val11;
					break;
				}
			}
		}
		list_9.Add(val8);
		drawingContext_0.DrawRoundedRectangle(XfEilCaC5kH, null, val8, 3.0, 3.0);
		drawingContext_0.DrawText(formattedText, new Point(val7.X - 0.5 * num5, val7.Y - 0.5 * formattedText.Height));
		if (flag2 && formattedText2 != null)
		{
			Rect rectangle = new Rect(val7.X - 0.5 * num5 + formattedText.Width + 5.0, val7.Y - 0.5 * num4, num3, num4);
			drawingContext_0.DrawRoundedRectangle(brush_, new Pen(brush_2, 0.8), rectangle, 3.0, 3.0);
			drawingContext_0.DrawText(formattedText2, new Point(rectangle.X + num2, rectangle.Y + 1.0));
		}
	}

	private static Rect ArHiikqJugR(Point point_10, double double_7, double double_8)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		return new Rect(point_10.X - 0.5 * double_7 - 4.0, point_10.Y - 0.5 * double_8 - 2.0, double_7 + 8.0, double_8 + 4.0);
	}

	private void zdfiiAYhBJu(DrawingContext drawingContext_0)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		foreach (mc6HTeRJQsXH886ALRhZ item in mg9iejGUrxR)
		{
			MongBangPlanColumn column = item.Column;
			Point val = v0tiil2vnRG(column.CenterXMm, column.CenterYMm);
			double num = Math.Max(2.5, item.Pc7RJX0RTeY * CrvieP6wuUE);
			double num2 = Math.Max(2.5, item.SPdRJ0NTWqU * CrvieP6wuUE);
			double angle = (0.0 - column.RotationRad) * 180.0 / Math.PI;
			Brush brush = ((!item.smRRJ25yG2v) ? ydDilxpEbKd : yuTilmANBLQ);
			Pen pen = (item.smRRJ25yG2v ? x2mil8yNXbY : p1RilWiB2YW);
			drawingContext_0.PushTransform(new RotateTransform(angle, val.X, val.Y));
			drawingContext_0.DrawRectangle(brush, pen, new Rect(val.X - num, val.Y - num2, num * 2.0, num2 * 2.0));
			drawingContext_0.Pop();
			if ((item.smRRJ25yG2v || num > 14.0) && !string.IsNullOrWhiteSpace(column.Name))
			{
				FormattedText formattedText = new FormattedText(column.Name, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, item.smRRJ25yG2v ? JfkilUeEt7t : DJ8ilHmmwLm, 9.5, (!item.smRRJ25yG2v) ? TextMutedBrush : CWBilG0VVdT, vSqieDL7xBY);
				drawingContext_0.DrawText(formattedText, new Point(val.X - 0.5 * formattedText.Width, val.Y - num2 - formattedText.Height - 2.0));
			}
		}
	}

	private void kNaiiFleT1Q(DrawingContext drawingContext_0, string string_2, Point point_10, Brush brush_25)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		FormattedText formattedText = new FormattedText(string_2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, DJ8ilHmmwLm, 11.0, TextPrimaryBrush, vSqieDL7xBY);
		double num = Math.Max(6.0, Math.Min(ActualWidth - formattedText.Width - 16.0, point_10.X));
		double num2 = Math.Max(6.0, Math.Min(ActualHeight - formattedText.Height - 10.0, point_10.Y));
		drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(num, num2, formattedText.Width + 12.0, formattedText.Height + 6.0), brush: Td3ilLWedVT, pen: new Pen(brush_25, 1.0), radiusX: 3.0, radiusY: 3.0);
		drawingContext_0.DrawText(formattedText, new Point(num + 6.0, num2 + 3.0));
	}

	private void qP7iiYVBw82(out double double_7, out double double_8, out double double_9, out double double_10)
	{
		double_7 = MrRieMI5ITC.MinXMm;
		double_8 = MrRieMI5ITC.MinYMm;
		double_9 = MrRieMI5ITC.MaxXMm;
		double_10 = MrRieMI5ITC.MaxYMm;
		if (!(double_9 - double_7 <= 100.0) && double_10 - double_8 > 100.0)
		{
			return;
		}
		double bC4RDM0m2nx = double.MaxValue;
		double vbQRDxtcVVD = double.MaxValue;
		double OIjRD9s6Ycc = double.MinValue;
		double apgRDmr0oqg = double.MinValue;
		bool EEvRDjp9E21 = false;
		if (MrRieMI5ITC.Grids != null)
		{
			foreach (MongBangPlanGrid grid in MrRieMI5ITC.Grids)
			{
				qNdieLLBbEW(grid.X1Mm, grid.Y1Mm);
				qNdieLLBbEW(grid.X2Mm, grid.Y2Mm);
			}
		}
		if (MrRieMI5ITC.Columns != null)
		{
			foreach (MongBangPlanColumn column in MrRieMI5ITC.Columns)
			{
				qNdieLLBbEW(column.CenterXMm - column.WidthXMm, column.CenterYMm - column.DepthYMm);
				qNdieLLBbEW(column.CenterXMm + column.WidthXMm, column.CenterYMm + column.DepthYMm);
			}
		}
		if (MrRieMI5ITC.Strips != null)
		{
			foreach (MongBangStripModel strip in MrRieMI5ITC.Strips)
			{
				double num = Math.Max(500.0, strip.Width);
				qNdieLLBbEW(strip.StartWorldXMm - num, strip.StartWorldYMm - num);
				qNdieLLBbEW(strip.EndWorldXMm + num, strip.EndWorldYMm + num);
			}
		}
		if (EEvRDjp9E21)
		{
			double_7 = bC4RDM0m2nx;
			double_8 = vbQRDxtcVVD;
			double_9 = OIjRD9s6Ycc;
			double_10 = apgRDmr0oqg;
		}
		else
		{
			double_7 = 0.0;
			double_8 = 0.0;
			double_9 = 10000.0;
			double_10 = 10000.0;
		}
		void qNdieLLBbEW(double num2, double num3)
		{
			if (!(num2 >= bC4RDM0m2nx))
			{
				bC4RDM0m2nx = num2;
			}
			if (!(num2 <= OIjRD9s6Ycc))
			{
				OIjRD9s6Ycc = num2;
			}
			if (!(num3 >= vbQRDxtcVVD))
			{
				vbQRDxtcVVD = num3;
			}
			if (num3 > apgRDmr0oqg)
			{
				apgRDmr0oqg = num3;
			}
			EEvRDjp9E21 = true;
		}
	}

	private static string Ovsiidlibwf(MongBangStripModel akwrFHC4PUYRcdoe76H6_1)
	{
		if (string.IsNullOrWhiteSpace(akwrFHC4PUYRcdoe76H6_1.StatusLabel))
		{
			return akwrFHC4PUYRcdoe76H6_1.Status switch
			{
				MongBangStripStatus.Exported2D => "2D OK", 
				MongBangStripStatus.Rebar3DCreated => "3D OK", 
				MongBangStripStatus.Configured2D => "Đã sửa", 
				_ => "Mới", 
			};
		}
		return akwrFHC4PUYRcdoe76H6_1.StatusLabel;
	}

	private static void gADiipYXljS(MongBangStripStatus mongBangStripStatus_0, out Brush brush_25, out Brush brush_26)
	{
		switch (mongBangStripStatus_0)
		{
		case MongBangStripStatus.Exported2D:
			brush_25 = XC4ilJUv1Tk;
			brush_26 = Wd2ilB9fupF;
			break;
		case MongBangStripStatus.Rebar3DCreated:
			brush_25 = w5NilDsoe4K;
			brush_26 = CWBilG0VVdT;
			break;
		case MongBangStripStatus.Configured2D:
			brush_25 = JeVilR8cBaE;
			brush_26 = Cr4ilvpjwBs;
			break;
		default:
			brush_25 = uyVilPQjBcE;
			brush_26 = olNilbjs1Mn;
			break;
		}
	}

	static MongBangPlanCanvas()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		FnPieCLei1l = DependencyProperty.Register("ToolMode", typeof(MongBangPlanToolMode), typeof(MongBangPlanCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(MongBangPlanToolMode.Select, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, B1wiCYc4WlM));
		AEFiei4KRKk = DependencyProperty.Register("IsOsnapEnabled", typeof(bool), typeof(MongBangPlanCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, mEBiCddbbun));
		OwqieeoLev2 = DependencyProperty.Register("OsnapModes", typeof(MongBangOsnapModes), typeof(MongBangPlanCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(MongBangOsnapModes.All, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, mEBiCddbbun));
		Cs2ielyiW3Z = DependencyProperty.Register("IsOrthoEnabled", typeof(bool), typeof(MongBangPlanCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, mEBiCddbbun));
		DJ8ilHmmwLm = new Typeface(new FontFamily("Arial"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		JfkilUeEt7t = new Typeface(new FontFamily("Arial"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		CanvasBgBrush = FfCiCF0l8C5(Color.FromRgb(24, 27, 32));
		Td3ilLWedVT = FfCiCF0l8C5(Color.FromRgb(28, 30, 38));
		XfEilCaC5kH = FfCiCF0l8C5(Color.FromArgb(216, 20, 23, 29));
		ggYilibC9w8 = FfCiCF0l8C5(Color.FromArgb(42, 56, 189, 248));
		CExilexSTQ3 = FfCiCF0l8C5(Color.FromArgb(46, 71, 85, 105));
		W7pilld5CSA = FfCiCF0l8C5(Color.FromArgb(56, 251, 191, 36));
		u0XilMq6CFM = FfCiCF0l8C5(Color.FromArgb(66, 56, 189, 248));
		H90il9XL44c = FfCiCF0l8C5(Color.FromArgb(40, 56, 189, 248));
		ydDilxpEbKd = FfCiCF0l8C5(Color.FromRgb(51, 65, 85));
		yuTilmANBLQ = FfCiCF0l8C5(Color.FromRgb(16, 185, 129));
		Ij5ilj7VvXc = FfCiCF0l8C5(Color.FromArgb(102, 56, 189, 248));
		TextPrimaryBrush = FfCiCF0l8C5(Color.FromRgb(226, 232, 240));
		TextMutedBrush = FfCiCF0l8C5(Color.FromRgb(148, 163, 184));
		F97ilNnrexG = FfCiCF0l8C5(Color.FromRgb(250, 204, 21));
		RKmilcoh4mC = FfCiCF0l8C5(Color.FromRgb(56, 189, 248));
		CVkilTn4FXc = FfCiCF0l8C5(Color.FromRgb(251, 191, 36));
		MKqil3WZ3OO = FfCiCF0l8C5(Color.FromRgb(34, 211, 238));
		icJilZTJT2j = FfCiCF0l8C5(Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue));
		uyVilPQjBcE = FfCiCF0l8C5(Color.FromRgb(30, 33, 43));
		JeVilR8cBaE = FfCiCF0l8C5(Color.FromRgb(43, 34, 14));
		XC4ilJUv1Tk = FfCiCF0l8C5(Color.FromRgb(15, 38, 54));
		w5NilDsoe4K = FfCiCF0l8C5(Color.FromRgb(20, 43, 30));
		olNilbjs1Mn = FfCiCF0l8C5(Color.FromRgb(148, 163, 184));
		Cr4ilvpjwBs = FfCiCF0l8C5(Color.FromRgb(251, 191, 36));
		Wd2ilB9fupF = FfCiCF0l8C5(Color.FromRgb(56, 189, 248));
		CWBilG0VVdT = FfCiCF0l8C5(Color.FromRgb(74, 222, 128));
		n8xilhCBko7 = paKiCA6frGF(Color.FromArgb(70, 49, 57, 66), 0.7);
		cPvilwLf9r9 = paKiCA6frGF(Color.FromArgb(85, 71, 85, 105), 0.9);
		dEAilQvdA8T = paKiCA6frGF(Color.FromRgb(71, 85, 105), 0.9, new double[4] { 10.0, 4.0, 2.0, 4.0 });
		YOiil6N1p2x = paKiCA6frGF(Color.FromRgb(100, 116, 139), 1.05);
		hJmilr7G78v = paKiCA6frGF(Color.FromRgb(148, 163, 184), 1.25);
		VjmilXtncdX = paKiCA6frGF(Color.FromRgb(251, 191, 36), 1.85);
		kS7il0KSvWK = paKiCA6frGF(Color.FromRgb(56, 189, 248), 2.25);
		wLUil2g75aQ = paKiCA6frGF(Color.FromRgb(148, 163, 184), 1.0, new double[2] { 5.0, 3.0 });
		cH4ilfXVarO = paKiCA6frGF(Color.FromRgb(251, 191, 36), 1.25);
		Q71ilIrdZ9U = paKiCA6frGF(Color.FromRgb(226, 232, 240), 1.45);
		mJtilyr7aLv = paKiCA6frGF(Color.FromRgb(71, 85, 105), 0.85, new double[4] { 8.0, 3.0, 2.0, 3.0 });
		Yt7ilSeJRPu = paKiCA6frGF(Color.FromRgb(56, 189, 248), 1.15, new double[4] { 8.0, 3.0, 2.0, 3.0 });
		p1RilWiB2YW = paKiCA6frGF(Color.FromRgb(100, 116, 139), 1.1);
		x2mil8yNXbY = paKiCA6frGF(Color.FromRgb(187, 247, 208), 1.75);
		Nsyil5fn0bH = paKiCA6frGF(Color.FromRgb(56, 189, 248), 1.65, new double[2] { 4.0, 3.0 });
		ffpiluYRl0F = paKiCA6frGF(Color.FromRgb(15, 23, 42), 1.1);
		fuPil1v9vyv = paKiCA6frGF(Color.FromRgb(56, 189, 248), 1.35, new double[2] { 5.0, 3.0 });
		sJJil7UNO5i = paKiCA6frGF(Color.FromRgb(34, 211, 238), 1.85);
		fq7ilOuxbJE = paKiCA6frGF(Color.FromArgb(176, 74, 222, 128), 1.0, new double[2] { 4.0, 4.0 });
		wtKilq4kOMQ = paKiCA6frGF(Color.FromRgb(250, 204, 21), 1.85);
		FJVilgS9C4Q = paKiCA6frGF(Color.FromRgb(74, 222, 128), 1.85);
		bqKilahmUoo = FfCiCF0l8C5(Color.FromArgb(56, 74, 222, 128));
		tmnilKojkEu = FfCiCF0l8C5(Color.FromArgb(56, 240, 98, 92));
		dwRilEhtMVG = FfCiCF0l8C5(Color.FromArgb(85, 240, 98, 92));
		MCail4YCIqX = FfCiCF0l8C5(Color.FromRgb(240, 98, 92));
		oKmilo4wda3 = FfCiCF0l8C5(Color.FromRgb(34, 211, 238));
		VVsilk327ph = paKiCA6frGF(Color.FromRgb(250, 204, 21), 2.4);
		brEilA83X4S = paKiCA6frGF(Color.FromArgb(136, 250, 204, 21), 1.15, new double[2] { 7.0, 4.0 });
		DeoilFZ2YpY = paKiCA6frGF(Color.FromRgb(74, 222, 128), 1.85);
		zk4ilYNasfo = paKiCA6frGF(Color.FromRgb(74, 222, 128), 1.25, new double[2] { 5.0, 3.0 });
		VnQildPD1pM = paKiCA6frGF(Color.FromRgb(240, 98, 92), 1.85, new double[2] { 5.0, 3.0 });
		L5TilpotsLi = paKiCA6frGF(Color.FromRgb(240, 98, 92), 2.2);
		mwBilttIWU3 = paKiCA6frGF(Color.FromRgb(240, 98, 92), 2.0);
		SXdilzijrii = paKiCA6frGF(Color.FromRgb(34, 211, 238), 1.25, new double[2] { 4.0, 3.0 });
		qWfiMV5gjhK = paKiCA6frGF(Color.FromArgb(112, 56, 189, 248), 1.0, new double[4] { 8.0, 4.0, 2.0, 4.0 });
	}

	[CompilerGenerated]
	private void e49iit5h2CX(object sender, RoutedEventArgs e)
	{
		try
		{
			vSqieDL7xBY = VisualTreeHelper.GetDpi(this).PixelsPerDip;
		}
		catch
		{
			vSqieDL7xBY = 1.0;
		}
		if (vSqieDL7xBY <= 0.0)
		{
			vSqieDL7xBY = 1.0;
		}
	}

	[CompilerGenerated]
	private void vwAiiz7KbPq(object sender, SizeChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Size previousSize = e.PreviousSize;
		if (previousSize.Width >= 10.0)
		{
			previousSize = e.PreviousSize;
			if (previousSize.Height >= 10.0)
			{
				goto IL_003a;
			}
		}
		p7EiiejVls0();
		goto IL_003a;
		IL_003a:
		InvalidateVisual();
	}

	[CompilerGenerated]
	private void ByAieVOnNjJ()
	{
		if (ToolMode == MongBangPlanToolMode.PickStripLength && IFvie9hkw9x == null)
		{
			OBviiLojjwj();
		}
	}

	[CompilerGenerated]
	private void rtGieHxv6Sw(Point point_10, Point point_11, bool bool_7, bool bool_8)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		Vector val = point_11 - point_10;
		if (val.Length >= 1.0)
		{
			eBlieZC7p4F.Add(new IoS1bbRJf5rSBYBJBXLZ
			{
				P1 = point_10,
				qSARJIKPN9y = point_11,
				M0xRJyV0bOm = Math.Min(point_10.X, point_11.X),
				SYcRJSI5xUJ = Math.Max(point_10.X, point_11.X),
				CQWRJWMC5fr = Math.Min(point_10.Y, point_11.Y),
				kZFRJ8cyA0y = Math.Max(point_10.Y, point_11.Y)
			});
			if (bool_7)
			{
				dqHieNYAokv.Add(point_10);
				dqHieNYAokv.Add(point_11);
			}
			if (bool_8)
			{
				cGHiecbG572.Add(new Point(0.5 * (point_10.X + point_11.X), 0.5 * (point_10.Y + point_11.Y)));
			}
		}
	}

	[CompilerGenerated]
	private void whLieUwKNZF(Point point_10, Point point_11, string string_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Vector val = point_11 - point_10;
		if (val.Length >= 1.0)
		{
			e5Pie4goBt4.Add(new kGroCFRJgIG5omhsOfmY
			{
				P1 = point_10,
				qGZRJasHHwP = point_11,
				Name = (string_2 ?? string.Empty)
			});
		}
	}

	internal static bool Gta5LOwzeSjF5uOpxgPZ()
	{
		return Ck80jmwziFoOIENklKW6 == null;
	}
}
