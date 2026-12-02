using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public class ConnectionPlaneCanvas : FrameworkElement
{
	private struct D8pudAhjs9TbiTU2OaUT
	{
		public V2 A;

		public V2 B;

		public string C1OhjHKaRrE;

		public PartKind Kind;
	}

	private struct eKbt2rhjUAKPkchV7Phr
	{
		public V2 A;

		public V2 B;
	}

	[CompilerGenerated]
	private PartPlane OOPTe6nLSj3;

	[CompilerGenerated]
	private double DQGTerddso8 = 10.0;

	[CompilerGenerated]
	private bool y5aTeXPxLj8 = true;

	[CompilerGenerated]
	private double nPRTe0JkMc7;

	[CompilerGenerated]
	private string qh3Te2GRioW = string.Empty;

	[CompilerGenerated]
	private readonly HashSet<string> thbTef3p1yA = new HashSet<string>();

	[CompilerGenerated]
	private bool regTeITRPP9 = true;

	[CompilerGenerated]
	private bool HSkTeyClhDu = true;

	[CompilerGenerated]
	private bool RjpTeS6U905 = true;

	[CompilerGenerated]
	private bool R0fTeW5WBTs = true;

	[CompilerGenerated]
	private Action<ConnectionPlaneCanvas, List<V2>>? QlOTe8Lgqw0;

	[CompilerGenerated]
	private Action<ConnectionPlaneCanvas, V2>? GGtTe57kniH;

	[CompilerGenerated]
	private Action<ConnectionPlaneCanvas, V2, V2>? XGvTeudD1F6;

	[CompilerGenerated]
	private Action<ConnectionPlaneCanvas, V2, V2>? JZlTe168IOM;

	[CompilerGenerated]
	private Action<ConnectionPlaneCanvas, string>? KV5Te7FJRH2;

	[CompilerGenerated]
	private Action<ConnectionPlaneCanvas, string, bool>? SNATeO9R1j8;

	[CompilerGenerated]
	private Action<ConnectionPlaneCanvas, List<string>, bool>? t5VTeqOdWyU;

	[CompilerGenerated]
	private Action<ConnectionPlaneCanvas, V2>? d2GTegYUWq0;

	[CompilerGenerated]
	private Action<ConnectionPlaneCanvas>? IwVTeaVcYjL;

	[CompilerGenerated]
	private Action<PlatePart>? DwnTeKMNchm;

	[CompilerGenerated]
	private Action<PlatePart>? LTlTeEXWOJy;

	[CompilerGenerated]
	private Action<ConnectionPlaneCanvas, PlatePart, V2>? JrHTe40SKgH;

	[CompilerGenerated]
	private Action<ConnectionPlaneCanvas, PlatePart, int>? JA2TeovbRb7;

	private CanvasTool MfSTekF82vn;

	private List<PartSolid> qwpTeAx814n = new List<PartSolid>();

	private ConnectionModel? VSwTeFLTqSW;

	private readonly List<D8pudAhjs9TbiTU2OaUT> nT4TeYloJxO = new List<D8pudAhjs9TbiTU2OaUT>();

	private readonly List<eKbt2rhjUAKPkchV7Phr> e5LTedJomwX = new List<eKbt2rhjUAKPkchV7Phr>();

	private readonly List<V2> E4nTeps6aQ0 = new List<V2>();

	private readonly List<V2> Gr3TetsApJT = new List<V2>();

	private readonly List<V2> cEWTez2Q6k4 = new List<V2>();

	private readonly List<V2> zycTlVE5Jsd = new List<V2>();

	private double koyTln1bt1W = 0.5;

	private double i7MTlsOWqgj = 200.0;

	private double kOeTlHir9PD = 200.0;

	private bool hDZTlUIOvgG;

	private readonly List<V2> rBeTlLwU1EM = new List<V2>();

	private readonly List<V2> Jq6TlC4RrZN = new List<V2>();

	private string jSXTliBJ0kI = string.Empty;

	private V2 dA7TleaWjmq;

	private bool glSTll0VljP;

	private OsnapKind bw7TlMnIgnD;

	private bool zGNTl9TITSa;

	private Point maoTlx9dKaa;

	private double cpATlmVrc27;

	private double vtgTljHK8SX;

	private PlatePart? nSTTlNCMMH6;

	private int d0OTlcKxKNu = -1;

	private bool jTyTlTxIhoy;

	private PlatePart? IdqTl3M7wlO;

	private V2 Tp9TlZS7hJX;

	private List<V2> shTTlPZC9ra = new List<V2>();

	private bool k3STlRbZEAe;

	private bool SM8TlJKPO7Y;

	private Point q7QTlDU29Rv;

	private Point tCkTlbu6vSf;

	private static readonly Brush asyTlvotFhv;

	private static readonly Pen gXUTlBFt3lf;

	private static readonly Pen FMRTlGujmZE;

	private static readonly Pen C5HTlhtesUP;

	private static readonly Pen W0gTlwOoeAZ;

	private static readonly Pen elCTlQnuf7E;

	private static readonly Pen XIBTl61FQya;

	private static readonly Pen x4MTlrQh3VU;

	private static readonly Pen q4sTlXrwgD6;

	private static readonly Pen mudTl0c97XE;

	private static readonly Pen Ki1Tl2NO2OU;

	private static readonly Pen lFDTlfjnCo8;

	private static readonly Pen CNbTlIoYfZG;

	private static readonly Brush W2FTlydW6O8;

	private static readonly Brush WsCTlSXamFW;

	private static readonly Brush pNoTlW6NCqx;

	private static readonly Brush JyjTl8DYakx;

	private static readonly Pen dOcTl5Mhr9i;

	private static readonly Brush TextBrush;

	private static readonly Brush phITluGBKRH;

	private static readonly Brush sanTl1unT5w;

	private static readonly Brush Ey7Tl73vPUl;

	private static readonly Pen l2ETlOEKiWt;

	private static readonly Brush hKuTlqSde41;

	private static readonly Pen cQbTlgwvgp7;

	private static readonly Brush gNkTlajB80g;

	private static readonly Pen qY2TlKdm1w1;

	private static object miaFsGrlfnYDu9k5RQbv;

	public PartPlane Plane
	{
		[CompilerGenerated]
		get
		{
			return OOPTe6nLSj3;
		}
		[CompilerGenerated]
		set
		{
			OOPTe6nLSj3 = value;
		}
	}

	public CanvasTool Tool
	{
		get
		{
			return MfSTekF82vn;
		}
		set
		{
			MfSTekF82vn = value;
			EdFTipwPUow();
		}
	}

	public double GridStep
	{
		[CompilerGenerated]
		get
		{
			return DQGTerddso8;
		}
		[CompilerGenerated]
		set
		{
			DQGTerddso8 = value;
		}
	}

	public bool GridSnap
	{
		[CompilerGenerated]
		get
		{
			return y5aTeXPxLj8;
		}
		[CompilerGenerated]
		set
		{
			y5aTeXPxLj8 = value;
		}
	}

	public double CurrentDepth
	{
		[CompilerGenerated]
		get
		{
			return nPRTe0JkMc7;
		}
		[CompilerGenerated]
		set
		{
			nPRTe0JkMc7 = value;
		}
	}

	public string SelectedPartId
	{
		[CompilerGenerated]
		get
		{
			return qh3Te2GRioW;
		}
		[CompilerGenerated]
		set
		{
			qh3Te2GRioW = value;
		}
	}

	public HashSet<string> SelectedPartIds
	{
		[CompilerGenerated]
		get
		{
			return thbTef3p1yA;
		}
	}

	public bool FilterMember
	{
		[CompilerGenerated]
		get
		{
			return regTeITRPP9;
		}
		[CompilerGenerated]
		set
		{
			regTeITRPP9 = value;
		}
	}

	public bool FilterPlate
	{
		[CompilerGenerated]
		get
		{
			return HSkTeyClhDu;
		}
		[CompilerGenerated]
		set
		{
			HSkTeyClhDu = value;
		}
	}

	public bool FilterBolt
	{
		[CompilerGenerated]
		get
		{
			return RjpTeS6U905;
		}
		[CompilerGenerated]
		set
		{
			RjpTeS6U905 = value;
		}
	}

	public bool FilterWeld
	{
		[CompilerGenerated]
		get
		{
			return R0fTeW5WBTs;
		}
		[CompilerGenerated]
		set
		{
			R0fTeW5WBTs = value;
		}
	}

	public bool HasActiveDraft => rBeTlLwU1EM.Count > 0;

	public event Action<ConnectionPlaneCanvas, List<V2>>? PolygonCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<ConnectionPlaneCanvas, List<V2>> action = QlOTe8Lgqw0;
			Action<ConnectionPlaneCanvas, List<V2>> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, List<V2>> value2 = (Action<ConnectionPlaneCanvas, List<V2>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref QlOTe8Lgqw0, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ConnectionPlaneCanvas, List<V2>> action = QlOTe8Lgqw0;
			Action<ConnectionPlaneCanvas, List<V2>> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, List<V2>> value2 = (Action<ConnectionPlaneCanvas, List<V2>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref QlOTe8Lgqw0, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ConnectionPlaneCanvas, V2>? BoltPointPlaced
	{
		[CompilerGenerated]
		add
		{
			Action<ConnectionPlaneCanvas, V2> action = GGtTe57kniH;
			Action<ConnectionPlaneCanvas, V2> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, V2> value2 = (Action<ConnectionPlaneCanvas, V2>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref GGtTe57kniH, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ConnectionPlaneCanvas, V2> action = GGtTe57kniH;
			Action<ConnectionPlaneCanvas, V2> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, V2> value2 = (Action<ConnectionPlaneCanvas, V2>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref GGtTe57kniH, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ConnectionPlaneCanvas, V2, V2>? MemberCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<ConnectionPlaneCanvas, V2, V2> action = XGvTeudD1F6;
			Action<ConnectionPlaneCanvas, V2, V2> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, V2, V2> value2 = (Action<ConnectionPlaneCanvas, V2, V2>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref XGvTeudD1F6, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ConnectionPlaneCanvas, V2, V2> action = XGvTeudD1F6;
			Action<ConnectionPlaneCanvas, V2, V2> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, V2, V2> value2 = (Action<ConnectionPlaneCanvas, V2, V2>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref XGvTeudD1F6, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ConnectionPlaneCanvas, V2, V2>? WeldCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<ConnectionPlaneCanvas, V2, V2> action = JZlTe168IOM;
			Action<ConnectionPlaneCanvas, V2, V2> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, V2, V2> value2 = (Action<ConnectionPlaneCanvas, V2, V2>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref JZlTe168IOM, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ConnectionPlaneCanvas, V2, V2> action = JZlTe168IOM;
			Action<ConnectionPlaneCanvas, V2, V2> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, V2, V2> value2 = (Action<ConnectionPlaneCanvas, V2, V2>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref JZlTe168IOM, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ConnectionPlaneCanvas, string>? PartClicked
	{
		[CompilerGenerated]
		add
		{
			Action<ConnectionPlaneCanvas, string> action = KV5Te7FJRH2;
			Action<ConnectionPlaneCanvas, string> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, string> value2 = (Action<ConnectionPlaneCanvas, string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref KV5Te7FJRH2, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ConnectionPlaneCanvas, string> action = KV5Te7FJRH2;
			Action<ConnectionPlaneCanvas, string> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, string> value2 = (Action<ConnectionPlaneCanvas, string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref KV5Te7FJRH2, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ConnectionPlaneCanvas, string, bool>? PartSelected
	{
		[CompilerGenerated]
		add
		{
			Action<ConnectionPlaneCanvas, string, bool> action = SNATeO9R1j8;
			Action<ConnectionPlaneCanvas, string, bool> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, string, bool> value2 = (Action<ConnectionPlaneCanvas, string, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref SNATeO9R1j8, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ConnectionPlaneCanvas, string, bool> action = SNATeO9R1j8;
			Action<ConnectionPlaneCanvas, string, bool> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, string, bool> value2 = (Action<ConnectionPlaneCanvas, string, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref SNATeO9R1j8, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ConnectionPlaneCanvas, List<string>, bool>? BoxSelected
	{
		[CompilerGenerated]
		add
		{
			Action<ConnectionPlaneCanvas, List<string>, bool> action = t5VTeqOdWyU;
			Action<ConnectionPlaneCanvas, List<string>, bool> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, List<string>, bool> value2 = (Action<ConnectionPlaneCanvas, List<string>, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref t5VTeqOdWyU, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ConnectionPlaneCanvas, List<string>, bool> action = t5VTeqOdWyU;
			Action<ConnectionPlaneCanvas, List<string>, bool> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, List<string>, bool> value2 = (Action<ConnectionPlaneCanvas, List<string>, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref t5VTeqOdWyU, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ConnectionPlaneCanvas, V2>? CursorMoved
	{
		[CompilerGenerated]
		add
		{
			Action<ConnectionPlaneCanvas, V2> action = d2GTegYUWq0;
			Action<ConnectionPlaneCanvas, V2> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, V2> value2 = (Action<ConnectionPlaneCanvas, V2>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref d2GTegYUWq0, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ConnectionPlaneCanvas, V2> action = d2GTegYUWq0;
			Action<ConnectionPlaneCanvas, V2> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, V2> value2 = (Action<ConnectionPlaneCanvas, V2>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref d2GTegYUWq0, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ConnectionPlaneCanvas>? DeleteRequested
	{
		[CompilerGenerated]
		add
		{
			Action<ConnectionPlaneCanvas> action = IwVTeaVcYjL;
			Action<ConnectionPlaneCanvas> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas> value2 = (Action<ConnectionPlaneCanvas>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref IwVTeaVcYjL, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ConnectionPlaneCanvas> action = IwVTeaVcYjL;
			Action<ConnectionPlaneCanvas> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas> value2 = (Action<ConnectionPlaneCanvas>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref IwVTeaVcYjL, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<PlatePart>? PlateVertexDragStarted
	{
		[CompilerGenerated]
		add
		{
			Action<PlatePart> action = DwnTeKMNchm;
			Action<PlatePart> action2;
			do
			{
				action2 = action;
				Action<PlatePart> value2 = (Action<PlatePart>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref DwnTeKMNchm, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PlatePart> action = DwnTeKMNchm;
			Action<PlatePart> action2;
			do
			{
				action2 = action;
				Action<PlatePart> value2 = (Action<PlatePart>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref DwnTeKMNchm, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<PlatePart>? PlateVertexDragEnded
	{
		[CompilerGenerated]
		add
		{
			Action<PlatePart> action = LTlTeEXWOJy;
			Action<PlatePart> action2;
			do
			{
				action2 = action;
				Action<PlatePart> value2 = (Action<PlatePart>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref LTlTeEXWOJy, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PlatePart> action = LTlTeEXWOJy;
			Action<PlatePart> action2;
			do
			{
				action2 = action;
				Action<PlatePart> value2 = (Action<PlatePart>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref LTlTeEXWOJy, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ConnectionPlaneCanvas, PlatePart, V2>? PlateCloneRequested
	{
		[CompilerGenerated]
		add
		{
			Action<ConnectionPlaneCanvas, PlatePart, V2> action = JrHTe40SKgH;
			Action<ConnectionPlaneCanvas, PlatePart, V2> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, PlatePart, V2> value2 = (Action<ConnectionPlaneCanvas, PlatePart, V2>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref JrHTe40SKgH, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ConnectionPlaneCanvas, PlatePart, V2> action = JrHTe40SKgH;
			Action<ConnectionPlaneCanvas, PlatePart, V2> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, PlatePart, V2> value2 = (Action<ConnectionPlaneCanvas, PlatePart, V2>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref JrHTe40SKgH, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ConnectionPlaneCanvas, PlatePart, int>? EdgeLengthEditRequested
	{
		[CompilerGenerated]
		add
		{
			Action<ConnectionPlaneCanvas, PlatePart, int> action = JA2TeovbRb7;
			Action<ConnectionPlaneCanvas, PlatePart, int> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, PlatePart, int> value2 = (Action<ConnectionPlaneCanvas, PlatePart, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref JA2TeovbRb7, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ConnectionPlaneCanvas, PlatePart, int> action = JA2TeovbRb7;
			Action<ConnectionPlaneCanvas, PlatePart, int> action2;
			do
			{
				action2 = action;
				Action<ConnectionPlaneCanvas, PlatePart, int> value2 = (Action<ConnectionPlaneCanvas, PlatePart, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref JA2TeovbRb7, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public ConnectionPlaneCanvas()
	{
		Focusable = true;
		FocusVisualStyle = null;
		ClipToBounds = true;
		SnapsToDevicePixels = true;
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			if (!hDZTlUIOvgG && !(ActualWidth <= 10.0) && ActualHeight > 10.0)
			{
				WJJTidSoL19();
			}
			InvalidateVisual();
		};
	}

	public void TFNTiYKGTdj(ConnectionModel connectionModel_1, List<PartSolid> list_10)
	{
		VSwTeFLTqSW = connectionModel_1;
		qwpTeAx814n = list_10 ?? new List<PartSolid>();
		S4KTesTv1NX();
		if (!hDZTlUIOvgG && ActualWidth > 10.0)
		{
			WJJTidSoL19();
		}
		InvalidateVisual();
	}

	public void WJJTidSoL19()
	{
		if (!(ActualWidth >= 10.0) || ActualHeight < 10.0)
		{
			return;
		}
		double BJOhjL63tGY = double.MaxValue;
		double Q23hji5XcRp = double.MaxValue;
		double NILhjCVhgdb = double.MinValue;
		double kEchjeA3wNd = double.MinValue;
		foreach (D8pudAhjs9TbiTU2OaUT item in nT4TeYloJxO)
		{
			g8pTeB7wCEs(item.A);
			g8pTeB7wCEs(item.B);
		}
		if (!(BJOhjL63tGY <= NILhjCVhgdb))
		{
			BJOhjL63tGY = -500.0;
			NILhjCVhgdb = 500.0;
			Q23hji5XcRp = -500.0;
			kEchjeA3wNd = 500.0;
		}
		double num = Math.Max(NILhjCVhgdb - BJOhjL63tGY, 100.0);
		double num2 = Math.Max(kEchjeA3wNd - Q23hji5XcRp, 100.0);
		koyTln1bt1W = Math.Min((ActualWidth - 80.0) / num, (ActualHeight - 80.0) / num2);
		if (!(koyTln1bt1W > 0.0) || double.IsNaN(koyTln1bt1W))
		{
			koyTln1bt1W = 0.5;
		}
		double num3 = 0.5 * (BJOhjL63tGY + NILhjCVhgdb);
		double num4 = 0.5 * (Q23hji5XcRp + kEchjeA3wNd);
		i7MTlsOWqgj = ActualWidth / 2.0 - num3 * koyTln1bt1W;
		kOeTlHir9PD = ActualHeight / 2.0 + num4 * koyTln1bt1W;
		hDZTlUIOvgG = true;
		InvalidateVisual();
		void g8pTeB7wCEs(V2 v2_2)
		{
			if (!(v2_2.X >= BJOhjL63tGY))
			{
				BJOhjL63tGY = v2_2.X;
			}
			if (!(v2_2.X <= NILhjCVhgdb))
			{
				NILhjCVhgdb = v2_2.X;
			}
			if (!(v2_2.Y >= Q23hji5XcRp))
			{
				Q23hji5XcRp = v2_2.Y;
			}
			if (v2_2.Y > kEchjeA3wNd)
			{
				kEchjeA3wNd = v2_2.Y;
			}
		}
	}

	public void EdFTipwPUow()
	{
		rBeTlLwU1EM.Clear();
		Jq6TlC4RrZN.Clear();
		jSXTliBJ0kI = string.Empty;
		nSTTlNCMMH6 = null;
		d0OTlcKxKNu = -1;
		SM8TlJKPO7Y = false;
		InvalidateVisual();
	}

	public bool JuuTitKZQxP()
	{
		if (rBeTlLwU1EM.Count != 0)
		{
			V2 item = rBeTlLwU1EM[rBeTlLwU1EM.Count - 1];
			rBeTlLwU1EM.RemoveAt(rBeTlLwU1EM.Count - 1);
			Jq6TlC4RrZN.Add(item);
			jSXTliBJ0kI = string.Empty;
			InvalidateVisual();
			return true;
		}
		return false;
	}

	public bool X7BTizf0naO()
	{
		if (Jq6TlC4RrZN.Count != 0)
		{
			V2 item = Jq6TlC4RrZN[Jq6TlC4RrZN.Count - 1];
			Jq6TlC4RrZN.RemoveAt(Jq6TlC4RrZN.Count - 1);
			rBeTlLwU1EM.Add(item);
			jSXTliBJ0kI = string.Empty;
			InvalidateVisual();
			return true;
		}
		return false;
	}

	private Point pyRTeVtwT9Q(V2 v2_2)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		return new Point(v2_2.X * koyTln1bt1W + i7MTlsOWqgj, (0.0 - v2_2.Y) * koyTln1bt1W + kOeTlHir9PD);
	}

	private V2 e3iTennLkW6(Point point_3)
	{
		return new V2((point_3.X - i7MTlsOWqgj) / koyTln1bt1W, (0.0 - (point_3.Y - kOeTlHir9PD)) / koyTln1bt1W);
	}

	private void S4KTesTv1NX()
	{
		nT4TeYloJxO.Clear();
		e5LTedJomwX.Clear();
		E4nTeps6aQ0.Clear();
		Gr3TetsApJT.Clear();
		cEWTez2Q6k4.Clear();
		zycTlVE5Jsd.Clear();
		HashSet<string> hashSet_ = new HashSet<string>();
		HashSet<string> hashSet_2 = new HashSet<string>();
		HashSet<string> hashSet_3 = new HashSet<string>();
		HashSet<string> hashSet_4 = new HashSet<string>();
		HashSet<string> hashSet = new HashSet<string>();
		V3 b = PartPlaneHelper.bT8TZpUt0cK(Plane);
		foreach (PartSolid item3 in qwpTeAx814n)
		{
			foreach (SharedFaceEdge item4 in item3.MycTJSUZ9kr())
			{
				bool flag = false;
				if (item4.jTbTJ6yx2FT && item4.F0 >= 0 && item4.F0 < item3.Faces.Count && item4.F1 >= 0 && item4.F1 < item3.Faces.Count)
				{
					double num = V3.Dot(item3.Faces[item4.F0].Normal, b);
					double num2 = V3.Dot(item3.Faces[item4.F1].Normal, b);
					flag = !(num * num2 > 1E-06) && (Math.Abs(num) > 0.0001 || Math.Abs(num2) > 0.0001);
				}
				if (item4.jTbTJ6yx2FT && !flag)
				{
					continue;
				}
				V2 v = PartPlaneHelper.Project(Plane, item4.A);
				V2 v2 = PartPlaneHelper.Project(Plane, item4.B);
				double length = (v - v2).Length;
				if (length < 0.0001)
				{
					continue;
				}
				nT4TeYloJxO.Add(new D8pudAhjs9TbiTU2OaUT
				{
					A = v,
					B = v2,
					C1OhjHKaRrE = item3.PartId,
					Kind = item3.Kind
				});
				if (item3.Kind != PartKind.Bolt)
				{
					rDLTeGee9KF(v, hashSet_, E4nTeps6aQ0);
					rDLTeGee9KF(v2, hashSet_, E4nTeps6aQ0);
					if (!(length < 4.0))
					{
						rDLTeGee9KF((v + v2) * 0.5, hashSet_2, Gr3TetsApJT);
					}
					string item = d8ATehtSNGW(v, v2);
					if (hashSet.Add(item))
					{
						e5LTedJomwX.Add(new eKbt2rhjUAKPkchV7Phr
						{
							A = v,
							B = v2
						});
					}
				}
			}
		}
		if (VSwTeFLTqSW != null)
		{
			foreach (BoltGroup bolt in VSwTeFLTqSW.Bolts)
			{
				if (bolt.Plane != Plane)
				{
					foreach (V2 point in bolt.Points)
					{
						V3 p = PartPlaneHelper.CspTPVf2uGx(bolt.Plane, point, bolt.Depth);
						rDLTeGee9KF(PartPlaneHelper.Project(Plane, p), hashSet_3, cEWTez2Q6k4);
					}
					continue;
				}
				foreach (V2 point2 in bolt.Points)
				{
					rDLTeGee9KF(point2, hashSet_3, cEWTez2Q6k4);
				}
				if (bolt.Points.Count > 1)
				{
					rDLTeGee9KF(new V2(bolt.OriginU, bolt.OriginV), hashSet_3, cEWTez2Q6k4);
				}
			}
			foreach (PlatePart plate in VSwTeFLTqSW.Plates)
			{
				if (plate.Plane == Plane && plate.Outline.Count >= 3)
				{
					double x = plate.Outline.Average((V2 v7) => v7.X);
					double y = plate.Outline.Average((V2 v7) => v7.Y);
					rDLTeGee9KF(new V2(x, y), hashSet_3, cEWTez2Q6k4);
					for (int num3 = 0; num3 < plate.Outline.Count; num3++)
					{
						V2 v3 = plate.Outline[num3];
						V2 v4 = plate.Outline[(num3 + 1) % plate.Outline.Count];
						rDLTeGee9KF(v3, hashSet_, E4nTeps6aQ0);
						rDLTeGee9KF((v3 + v4) * 0.5, hashSet_2, Gr3TetsApJT);
					}
				}
			}
			foreach (MemberPart member in VSwTeFLTqSW.Members)
			{
				V2 v5 = PartPlaneHelper.Project(Plane, member.Start);
				V2 v6 = PartPlaneHelper.Project(Plane, member.End);
				rDLTeGee9KF(v5, hashSet_, E4nTeps6aQ0);
				rDLTeGee9KF(v6, hashSet_, E4nTeps6aQ0);
				if ((v5 - v6).Length > 1.0)
				{
					rDLTeGee9KF((v5 + v6) * 0.5, hashSet_2, Gr3TetsApJT);
					string item2 = d8ATehtSNGW(v5, v6);
					if (hashSet.Add(item2))
					{
						e5LTedJomwX.Add(new eKbt2rhjUAKPkchV7Phr
						{
							A = v5,
							B = v6
						});
					}
				}
			}
		}
		List<eKbt2rhjUAKPkchV7Phr> list = new List<eKbt2rhjUAKPkchV7Phr>(e5LTedJomwX)
		{
			new eKbt2rhjUAKPkchV7Phr
			{
				A = new V2(-50000.0, 0.0),
				B = new V2(50000.0, 0.0)
			},
			new eKbt2rhjUAKPkchV7Phr
			{
				A = new V2(0.0, -50000.0),
				B = new V2(0.0, 50000.0)
			}
		};
		rDLTeGee9KF(V2.Zero, hashSet_4, zycTlVE5Jsd);
		int num4 = Math.Min(list.Count, 260);
		for (int num5 = 0; num5 < num4; num5++)
		{
			eKbt2rhjUAKPkchV7Phr eKbt2rhjUAKPkchV7Phr2 = list[num5];
			for (int num6 = num5 + 1; num6 < num4; num6++)
			{
				eKbt2rhjUAKPkchV7Phr eKbt2rhjUAKPkchV7Phr3 = list[num6];
				if (Polygon2DUtils.DIRTJ34tn3f(eKbt2rhjUAKPkchV7Phr2.A, eKbt2rhjUAKPkchV7Phr2.B, eKbt2rhjUAKPkchV7Phr3.A, eKbt2rhjUAKPkchV7Phr3.B, out var v2_, 0.25))
				{
					rDLTeGee9KF(v2_, hashSet_4, zycTlVE5Jsd);
				}
			}
		}
	}

	private V2? mqqTeH5m2G1()
	{
		if (rBeTlLwU1EM.Count <= 0)
		{
			if (nSTTlNCMMH6 == null || d0OTlcKxKNu < 0 || nSTTlNCMMH6.Outline.Count < 3)
			{
				return null;
			}
			int index = (d0OTlcKxKNu + nSTTlNCMMH6.Outline.Count - 1) % nSTTlNCMMH6.Outline.Count;
			return nSTTlNCMMH6.Outline[index];
		}
		return rBeTlLwU1EM[rBeTlLwU1EM.Count - 1];
	}

	private V2 Snap(Point screen, out OsnapKind kind)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Invalid comparison between Unknown and I4
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		V2 v = e3iTennLkW6(screen);
		V2? v2 = mqqTeH5m2G1();
		bool flag = v2.HasValue && (Keyboard.Modifiers & (ModifierKeys)4) > 0;
		double JNRhj9BDYna = 11.0;
		V2 YmVhjxBOq8j = v;
		OsnapKind hcmhjmQi2oE = OsnapKind.None;
		foreach (V2 item in rBeTlLwU1EM)
		{
			T3sTewK2aoU(item, OsnapKind.Endpoint);
		}
		foreach (V2 item2 in E4nTeps6aQ0)
		{
			T3sTewK2aoU(item2, OsnapKind.Endpoint);
		}
		foreach (V2 item3 in zycTlVE5Jsd)
		{
			T3sTewK2aoU(item3, OsnapKind.Intersection);
		}
		foreach (V2 item4 in cEWTez2Q6k4)
		{
			T3sTewK2aoU(item4, OsnapKind.Center);
		}
		if (!(JNRhj9BDYna <= 5.0))
		{
			foreach (V2 item5 in Gr3TetsApJT)
			{
				T3sTewK2aoU(item5, OsnapKind.Midpoint);
			}
			if (v2.HasValue)
			{
				V2 value = v2.Value;
				foreach (eKbt2rhjUAKPkchV7Phr item6 in e5LTedJomwX)
				{
					if (Polygon2DUtils.DMrTJTVIElm(value, item6.A, item6.B, out var v2_))
					{
						T3sTewK2aoU(v2_, OsnapKind.Perpendicular);
					}
				}
			}
		}
		if (hcmhjmQi2oE == OsnapKind.None)
		{
			double num = 9.35;
			eKbt2rhjUAKPkchV7Phr eKbt2rhjUAKPkchV7Phr2 = default;
			V2 v3 = v;
			bool flag2 = false;
			foreach (eKbt2rhjUAKPkchV7Phr item7 in e5LTedJomwX)
			{
				V2 v4 = Polygon2DUtils.b6rTJcQW0Fl(v, item7.A, item7.B, out var _);
				Vector val = pyRTeVtwT9Q(v4) - screen;
				double length = val.Length;
				if (length < num)
				{
					num = length;
					eKbt2rhjUAKPkchV7Phr2 = item7;
					v3 = v4;
					flag2 = true;
				}
			}
			if (flag2)
			{
				if (GridSnap && GridStep > 0.0)
				{
					if (!(Math.Abs(eKbt2rhjUAKPkchV7Phr2.A.X - eKbt2rhjUAKPkchV7Phr2.B.X) < 0.001))
					{
						if (Math.Abs(eKbt2rhjUAKPkchV7Phr2.A.Y - eKbt2rhjUAKPkchV7Phr2.B.Y) >= 0.001)
						{
							V2 v5 = eKbt2rhjUAKPkchV7Phr2.B - eKbt2rhjUAKPkchV7Phr2.A;
							double length2 = v5.Length;
							if (!(length2 <= 0.001))
							{
								double num2 = Polygon2DUtils.LIQTJ9ofBZV(Math.Round((v3 - eKbt2rhjUAKPkchV7Phr2.A).Length / GridStep) * GridStep, 0.0, length2);
								v3 = eKbt2rhjUAKPkchV7Phr2.A + v5 * (num2 / length2);
							}
						}
						else
						{
							double double_2 = Math.Round(v3.X / GridStep) * GridStep;
							double double_3 = Math.Min(eKbt2rhjUAKPkchV7Phr2.A.X, eKbt2rhjUAKPkchV7Phr2.B.X);
							double double_4 = Math.Max(eKbt2rhjUAKPkchV7Phr2.A.X, eKbt2rhjUAKPkchV7Phr2.B.X);
							v3 = new V2(Polygon2DUtils.LIQTJ9ofBZV(double_2, double_3, double_4), eKbt2rhjUAKPkchV7Phr2.A.Y);
						}
					}
					else
					{
						double double_5 = Math.Round(v3.Y / GridStep) * GridStep;
						double double_6 = Math.Min(eKbt2rhjUAKPkchV7Phr2.A.Y, eKbt2rhjUAKPkchV7Phr2.B.Y);
						double double_7 = Math.Max(eKbt2rhjUAKPkchV7Phr2.A.Y, eKbt2rhjUAKPkchV7Phr2.B.Y);
						v3 = new V2(eKbt2rhjUAKPkchV7Phr2.A.X, Polygon2DUtils.LIQTJ9ofBZV(double_5, double_6, double_7));
					}
				}
				YmVhjxBOq8j = new V2(Math.Round(v3.X, 2), Math.Round(v3.Y, 2));
				hcmhjmQi2oE = OsnapKind.NearestEdge;
			}
		}
		if (hcmhjmQi2oE == OsnapKind.None && GridSnap && GridStep > 0.0)
		{
			YmVhjxBOq8j = new V2(Math.Round(v.X / GridStep) * GridStep, Math.Round(v.Y / GridStep) * GridStep);
			hcmhjmQi2oE = OsnapKind.Grid;
		}
		if (flag && v2.HasValue)
		{
			V2 value2 = v2.Value;
			if (Math.Abs(YmVhjxBOq8j.X - value2.X) <= Math.Abs(YmVhjxBOq8j.Y - value2.Y))
			{
				YmVhjxBOq8j = new V2(value2.X, YmVhjxBOq8j.Y);
			}
			else
			{
				YmVhjxBOq8j = new V2(YmVhjxBOq8j.X, value2.Y);
			}
		}
		kind = hcmhjmQi2oE;
		return YmVhjxBOq8j;
		void T3sTewK2aoU(V2 v6, OsnapKind osnapKind_1)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			Vector val2 = pyRTeVtwT9Q(v6) - screen;
			double length3 = val2.Length;
			if (length3 < JNRhj9BDYna)
			{
				JNRhj9BDYna = length3;
				YmVhjxBOq8j = v6;
				hcmhjmQi2oE = osnapKind_1;
			}
		}
	}

	private PlatePart? GCYTeU7GSbD()
	{
		if (VSwTeFLTqSW != null && !string.IsNullOrEmpty(SelectedPartId))
		{
			return VSwTeFLTqSW.Plates.FirstOrDefault((PlatePart platePart_2) => platePart_2.Id == SelectedPartId && platePart_2.Plane == Plane && platePart_2.Outline.Count >= 3);
		}
		return null;
	}

	private int sI9TeLGFHYF(Point point_3, PlatePart platePart_2)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		double num = 11.0;
		int result = -1;
		for (int i = 0; i < platePart_2.Outline.Count; i++)
		{
			Vector val = pyRTeVtwT9Q(platePart_2.Outline[i]) - point_3;
			double length = val.Length;
			if (!(length >= num))
			{
				num = length;
				result = i;
			}
		}
		return result;
	}

	private int at0TeC8gIiF(Point point_3, PlatePart platePart_2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		V2 v2_ = e3iTennLkW6(point_3);
		double num = 7.5 / koyTln1bt1W;
		int result = -1;
		int count = platePart_2.Outline.Count;
		for (int i = 0; i < count; i++)
		{
			double num2 = Polygon2DUtils.fGVTJNIAcap(v2_, platePart_2.Outline[i], platePart_2.Outline[(i + 1) % count]);
			if (!(num2 >= num))
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	private bool nM6TeigUeBW(Point point_3)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		object dataContext = DataContext;
		GenericConnectionViewModel DbFhjD4w3ob = dataContext as GenericConnectionViewModel;
		if (DbFhjD4w3ob != null)
		{
			PlatePart uIxhjbdLxOY = GCYTeU7GSbD();
			if (uIxhjbdLxOY == null && VSwTeFLTqSW != null)
			{
				string m5Ohjhr3rPk = vBmTe9s2tvn(point_3);
				PlatePart platePart = VSwTeFLTqSW.Plates.FirstOrDefault((PlatePart x) => x.Id == m5Ohjhr3rPk && x.Plane == Plane && x.Outline.Count >= 3);
				if (platePart != null)
				{
					SNATeO9R1j8?.Invoke(this, platePart.Id, arg3: false);
					uIxhjbdLxOY = platePart;
				}
			}
			if (uIxhjbdLxOY != null)
			{
				int Dx7hjv0sAcu = sI9TeLGFHYF(point_3, uIxhjbdLxOY);
				int Tk1hjB1NwNp = ((Dx7hjv0sAcu < 0) ? at0TeC8gIiF(point_3, uIxhjbdLxOY) : (-1));
				ContextMenu contextMenu = new ContextMenu();
				if (Dx7hjv0sAcu >= 0)
				{
					MenuItem menuItem = new MenuItem
					{
						Header = $"Vát góc đỉnh #{Dx7hjv0sAcu + 1} (15×15 mm)"
					};
					menuItem.Click += (object sender, RoutedEventArgs e) =>
					{
						DbFhjD4w3ob.QdlT9JNr7ox(uIxhjbdLxOY, Dx7hjv0sAcu);
					};
					contextMenu.Items.Add(menuItem);
					MenuItem menuItem2 = new MenuItem
					{
						Header = $"Vát góc đỉnh #{Dx7hjv0sAcu + 1} (25×25 mm)"
					};
					menuItem2.Click += (object sender, RoutedEventArgs e) =>
					{
						DbFhjD4w3ob.QdlT9JNr7ox(uIxhjbdLxOY, Dx7hjv0sAcu, 25.0, 25.0);
					};
					contextMenu.Items.Add(menuItem2);
					MenuItem menuItem3 = new MenuItem
					{
						Header = $"Xóa đỉnh #{Dx7hjv0sAcu + 1}",
						IsEnabled = (uIxhjbdLxOY.Outline.Count > 3)
					};
					menuItem3.Click += (object sender, RoutedEventArgs e) =>
					{
						DbFhjD4w3ob.kF8T9byQemD(uIxhjbdLxOY, Dx7hjv0sAcu);
					};
					contextMenu.Items.Add(menuItem3);
					contextMenu.Items.Add(new Separator());
				}
				else if (Tk1hjB1NwNp >= 0)
				{
					MenuItem menuItem4 = new MenuItem
					{
						Header = $"Chèn đỉnh vào giữa cạnh #{Tk1hjB1NwNp + 1}"
					};
					menuItem4.Click += (object sender, RoutedEventArgs e) =>
					{
						DbFhjD4w3ob.TtQT9DgZ2su(uIxhjbdLxOY, Tk1hjB1NwNp);
					};
					contextMenu.Items.Add(menuItem4);
					MenuItem menuItem5 = new MenuItem
					{
						Header = $"Nhập chiều dài cạnh #{Tk1hjB1NwNp + 1}..."
					};
					menuItem5.Click += (object sender, RoutedEventArgs e) =>
					{
						JA2TeovbRb7?.Invoke(this, uIxhjbdLxOY, Tk1hjB1NwNp);
					};
					contextMenu.Items.Add(menuItem5);
					contextMenu.Items.Add(new Separator());
				}
				MenuItem menuItem6 = new MenuItem
				{
					Header = "Áp mặt [" + uIxhjbdLxOY.Name + "] vào cấu kiện gần nhất"
				};
				menuItem6.Click += (object sender, RoutedEventArgs e) =>
				{
					DbFhjD4w3ob.VvQT9PTwfkI(uIxhjbdLxOY);
				};
				contextMenu.Items.Add(menuItem6);
				MenuItem menuItem7 = new MenuItem
				{
					Header = ((uIxhjbdLxOY.Outline.Count > 4) ? ("Khôi phục [" + uIxhjbdLxOY.Name + "] về chữ nhật 4 đỉnh") : ("Bật vát góc Cope 15×15 mm cho [" + uIxhjbdLxOY.Name + "]"))
				};
				menuItem7.Click += (object sender, RoutedEventArgs e) =>
				{
					DbFhjD4w3ob.k1kT9R7ZhVB(uIxhjbdLxOY);
				};
				contextMenu.Items.Add(menuItem7);
				MenuItem menuItem8 = new MenuItem
				{
					Header = "Xoay [" + uIxhjbdLxOY.Name + "] một góc 90°"
				};
				menuItem8.Click += (object sender, RoutedEventArgs e) =>
				{
					DbFhjD4w3ob.Eh0T9vnmsPR(uIxhjbdLxOY);
				};
				contextMenu.Items.Add(menuItem8);
				contextMenu.PlacementTarget = this;
				contextMenu.IsOpen = true;
				return true;
			}
			return false;
		}
		return false;
	}

	private bool Q7RTeesZawB(PartKind partKind_0)
	{
		return partKind_0 switch
		{
			PartKind.Weld => FilterWeld, 
			PartKind.Member => FilterMember, 
			PartKind.Plate => FilterPlate, 
			PartKind.Bolt => FilterBolt, 
			_ => true, 
		};
	}

	protected override void OnMouseEnter(MouseEventArgs e)
	{
		base.OnMouseEnter(e);
		glSTll0VljP = true;
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		glSTll0VljP = false;
		InvalidateVisual();
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseWheel(e);
		Point position = e.GetPosition(this);
		V2 v = e3iTennLkW6(position);
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		koyTln1bt1W = Polygon2DUtils.LIQTJ9ofBZV(koyTln1bt1W * num, 0.005, 200.0);
		i7MTlsOWqgj = position.X - v.X * koyTln1bt1W;
		kOeTlHir9PD = position.Y + v.Y * koyTln1bt1W;
		InvalidateVisual();
		e.Handled = true;
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		Focus();
		Point position = e.GetPosition(this);
		if (e.ChangedButton != MouseButton.Middle)
		{
			if (e.ChangedButton != MouseButton.Right)
			{
				if (e.ChangedButton != MouseButton.Left)
				{
					return;
				}
				V2 v = Snap(position, out bw7TlMnIgnD);
				if (Tool == CanvasTool.Select)
				{
					PlatePart platePart = GCYTeU7GSbD();
					if (platePart != null)
					{
						if (e.ClickCount == 2)
						{
							int num = at0TeC8gIiF(position, platePart);
							if (num >= 0)
							{
								JA2TeovbRb7?.Invoke(this, platePart, num);
								e.Handled = true;
								return;
							}
						}
						int num2 = sI9TeLGFHYF(position, platePart);
						if (num2 >= 0)
						{
							nSTTlNCMMH6 = platePart;
							d0OTlcKxKNu = num2;
							jTyTlTxIhoy = false;
							CaptureMouse();
							e.Handled = true;
							return;
						}
						if (platePart.Outline.Count >= 3 && Polygon2DUtils.RILTJjwnsS3(platePart.Outline, e3iTennLkW6(position)))
						{
							IdqTl3M7wlO = platePart;
							Tp9TlZS7hJX = v;
							shTTlPZC9ra = platePart.Outline.Select((V2 pt) => new V2(pt.X, pt.Y)).ToList();
							k3STlRbZEAe = false;
							jTyTlTxIhoy = false;
							q7QTlDU29Rv = position;
							CaptureMouse();
							e.Handled = true;
							return;
						}
					}
					SM8TlJKPO7Y = true;
					q7QTlDU29Rv = (tCkTlbu6vSf = position);
					CaptureMouse();
					e.Handled = true;
					return;
				}
				jSXTliBJ0kI = string.Empty;
				switch (Tool)
				{
				case CanvasTool.Rect:
				{
					if (rBeTlLwU1EM.Count == 0)
					{
						rBeTlLwU1EM.Add(v);
						Jq6TlC4RrZN.Clear();
						break;
					}
					V2 v3 = rBeTlLwU1EM[0];
					rBeTlLwU1EM.Clear();
					Jq6TlC4RrZN.Clear();
					if (Math.Abs(v.X - v3.X) > 0.001 && Math.Abs(v.Y - v3.Y) > 0.001)
					{
						List<V2> arg = new List<V2>
						{
							new V2(Math.Min(v3.X, v.X), Math.Min(v3.Y, v.Y)),
							new V2(Math.Max(v3.X, v.X), Math.Min(v3.Y, v.Y)),
							new V2(Math.Max(v3.X, v.X), Math.Max(v3.Y, v.Y)),
							new V2(Math.Min(v3.X, v.X), Math.Max(v3.Y, v.Y))
						};
						QlOTe8Lgqw0?.Invoke(this, arg);
					}
					break;
				}
				case CanvasTool.Member:
				case CanvasTool.Weld:
					if (rBeTlLwU1EM.Count != 0)
					{
						V2 v2 = rBeTlLwU1EM[0];
						rBeTlLwU1EM.Clear();
						Jq6TlC4RrZN.Clear();
						if ((v - v2).Length > 1.0)
						{
							if (Tool == CanvasTool.Weld)
							{
								JZlTe168IOM?.Invoke(this, v2, v);
							}
							else
							{
								XGvTeudD1F6?.Invoke(this, v2, v);
							}
						}
					}
					else
					{
						rBeTlLwU1EM.Add(v);
						Jq6TlC4RrZN.Clear();
					}
					break;
				case CanvasTool.Polygon:
					if (e.ClickCount != 2)
					{
						if (rBeTlLwU1EM.Count >= 3)
						{
							Vector val = pyRTeVtwT9Q(rBeTlLwU1EM[0]) - position;
							if (val.Length <= 11.0)
							{
								ueHTeMry4W3();
								break;
							}
						}
						if (rBeTlLwU1EM.Count == 0 || (v - rBeTlLwU1EM[rBeTlLwU1EM.Count - 1]).Length > 1E-06)
						{
							rBeTlLwU1EM.Add(v);
							Jq6TlC4RrZN.Clear();
						}
					}
					else
					{
						ueHTeMry4W3();
					}
					break;
				case CanvasTool.Bolt:
					GGtTe57kniH?.Invoke(this, v);
					break;
				}
				InvalidateVisual();
				e.Handled = true;
			}
			else if (rBeTlLwU1EM.Count <= 0)
			{
				if (Tool == CanvasTool.Select && nM6TeigUeBW(position))
				{
					e.Handled = true;
				}
			}
			else
			{
				ueHTeMry4W3();
				e.Handled = true;
			}
		}
		else if (e.ClickCount != 2)
		{
			zGNTl9TITSa = true;
			maoTlx9dKaa = position;
			cpATlmVrc27 = i7MTlsOWqgj;
			vtgTljHK8SX = kOeTlHir9PD;
			CaptureMouse();
			e.Handled = true;
		}
		else
		{
			WJJTidSoL19();
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		Point position = e.GetPosition(this);
		if (!zGNTl9TITSa)
		{
			if (nSTTlNCMMH6 == null || d0OTlcKxKNu < 0 || d0OTlcKxKNu >= nSTTlNCMMH6.Outline.Count)
			{
				if (IdqTl3M7wlO == null)
				{
					if (!SM8TlJKPO7Y)
					{
						dA7TleaWjmq = Snap(position, out bw7TlMnIgnD);
						glSTll0VljP = true;
						d2GTegYUWq0?.Invoke(this, dA7TleaWjmq);
						InvalidateVisual();
					}
					else
					{
						tCkTlbu6vSf = position;
						dA7TleaWjmq = e3iTennLkW6(position);
						glSTll0VljP = true;
						d2GTegYUWq0?.Invoke(this, dA7TleaWjmq);
						InvalidateVisual();
					}
					return;
				}
				dA7TleaWjmq = Snap(position, out bw7TlMnIgnD);
				if (!k3STlRbZEAe)
				{
					Vector val = position - q7QTlDU29Rv;
					if (!(val.Length < 4.0))
					{
						k3STlRbZEAe = true;
					}
				}
				if (k3STlRbZEAe)
				{
					if (!jTyTlTxIhoy)
					{
						jTyTlTxIhoy = true;
						DwnTeKMNchm?.Invoke(IdqTl3M7wlO);
					}
					V2 v = dA7TleaWjmq - Tp9TlZS7hJX;
					for (int i = 0; i < IdqTl3M7wlO.Outline.Count && i < shTTlPZC9ra.Count; i++)
					{
						IdqTl3M7wlO.Outline[i] = new V2(Math.Round(shTTlPZC9ra[i].X + v.X, 2), Math.Round(shTTlPZC9ra[i].Y + v.Y, 2));
					}
					IdqTl3M7wlO.NotifyGeometryChanged();
				}
				InvalidateVisual();
			}
			else
			{
				dA7TleaWjmq = Snap(position, out bw7TlMnIgnD);
				if (!jTyTlTxIhoy)
				{
					jTyTlTxIhoy = true;
					DwnTeKMNchm?.Invoke(nSTTlNCMMH6);
				}
				nSTTlNCMMH6.Outline[d0OTlcKxKNu] = new V2(Math.Round(dA7TleaWjmq.X, 2), Math.Round(dA7TleaWjmq.Y, 2));
				nSTTlNCMMH6.NotifyGeometryChanged();
				InvalidateVisual();
			}
		}
		else
		{
			i7MTlsOWqgj = cpATlmVrc27 + (position.X - maoTlx9dKaa.X);
			kOeTlHir9PD = vtgTljHK8SX + (position.Y - maoTlx9dKaa.Y);
			InvalidateVisual();
		}
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Invalid comparison between Unknown and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseUp(e);
		if (e.ChangedButton != MouseButton.Middle || !zGNTl9TITSa)
		{
			if (e.ChangedButton != MouseButton.Left || nSTTlNCMMH6 == null)
			{
				if (e.ChangedButton != MouseButton.Left || IdqTl3M7wlO == null)
				{
					if (e.ChangedButton != MouseButton.Left || !SM8TlJKPO7Y)
					{
						return;
					}
					SM8TlJKPO7Y = false;
					ReleaseMouseCapture();
					Point position = e.GetPosition(this);
					bool arg = (Keyboard.Modifiers & (ModifierKeys)2) > 0;
					Vector val = position - q7QTlDU29Rv;
					if (val.Length >= 5.0)
					{
						bool bool_ = position.X < q7QTlDU29Rv.X;
						List<string> arg2 = JhWTexN7F4d(q7QTlDU29Rv, position, bool_);
						t5VTeqOdWyU?.Invoke(this, arg2, arg);
					}
					else
					{
						string arg3 = vBmTe9s2tvn(position);
						if (SNATeO9R1j8 != null)
						{
							SNATeO9R1j8(this, arg3, arg);
						}
						else
						{
							KV5Te7FJRH2?.Invoke(this, arg3);
						}
					}
					InvalidateVisual();
					return;
				}
				PlatePart idqTl3M7wlO = IdqTl3M7wlO;
				bool flag = k3STlRbZEAe;
				V2 arg4 = dA7TleaWjmq - Tp9TlZS7hJX;
				List<V2> list = shTTlPZC9ra;
				IdqTl3M7wlO = null;
				k3STlRbZEAe = false;
				ReleaseMouseCapture();
				bool flag2 = (Keyboard.Modifiers & (ModifierKeys)2) > 0;
				if (!flag || arg4.Length <= 0.5)
				{
					Point position2 = e.GetPosition(this);
					string arg5 = vBmTe9s2tvn(position2);
					if (SNATeO9R1j8 == null)
					{
						KV5Te7FJRH2?.Invoke(this, arg5);
					}
					else
					{
						SNATeO9R1j8(this, arg5, flag2);
					}
				}
				else if (flag2)
				{
					for (int i = 0; i < idqTl3M7wlO.Outline.Count && i < list.Count; i++)
					{
						idqTl3M7wlO.Outline[i] = list[i];
					}
					idqTl3M7wlO.NotifyGeometryChanged();
					LTlTeEXWOJy?.Invoke(idqTl3M7wlO);
					JrHTe40SKgH?.Invoke(this, idqTl3M7wlO, arg4);
				}
				else
				{
					idqTl3M7wlO.NotifyGeometryChanged();
					LTlTeEXWOJy?.Invoke(idqTl3M7wlO);
				}
				InvalidateVisual();
			}
			else
			{
				PlatePart platePart = nSTTlNCMMH6;
				if (platePart.Outline.Count >= 3 && Math.Abs(Polygon2DUtils.n5STJxCdkEP(platePart.Outline)) > 1.0)
				{
					platePart.NotifyGeometryChanged();
				}
				nSTTlNCMMH6 = null;
				d0OTlcKxKNu = -1;
				ReleaseMouseCapture();
				LTlTeEXWOJy?.Invoke(platePart);
				InvalidateVisual();
			}
		}
		else
		{
			zGNTl9TITSa = false;
			ReleaseMouseCapture();
		}
	}

	protected override void OnTextInput(TextCompositionEventArgs e)
	{
		base.OnTextInput(e);
		if (rBeTlLwU1EM.Count == 0 || string.IsNullOrEmpty(e.Text))
		{
			return;
		}
		string text = e.Text;
		foreach (char c in text)
		{
			if (char.IsDigit(c) || c == '.' || c == ',' || c == '-')
			{
				jSXTliBJ0kI += c;
				InvalidateVisual();
				e.Handled = true;
			}
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Invalid comparison between Unknown and I4
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if ((Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)0)
		{
			if ((int)e.Key == 69 && JuuTitKZQxP())
			{
				e.Handled = true;
				return;
			}
			if ((int)e.Key == 68 && X7BTizf0naO())
			{
				e.Handled = true;
				return;
			}
		}
		Key key = e.Key;
		if ((int)key > 6)
		{
			if ((int)key == 13)
			{
				EdFTipwPUow();
				e.Handled = true;
			}
			else if ((int)key == 32)
			{
				IwVTeaVcYjL?.Invoke(this);
				e.Handled = true;
			}
		}
		else if ((int)key != 2)
		{
			if ((int)key == 6)
			{
				if (rBeTlLwU1EM.Count <= 0 || jSXTliBJ0kI.Length <= 0 || !gXyTelbGrlp())
				{
					ueHTeMry4W3();
					e.Handled = true;
				}
				else
				{
					e.Handled = true;
				}
			}
		}
		else
		{
			if (jSXTliBJ0kI.Length > 0)
			{
				jSXTliBJ0kI = jSXTliBJ0kI.Substring(0, jSXTliBJ0kI.Length - 1);
				InvalidateVisual();
			}
			else
			{
				JuuTitKZQxP();
			}
			e.Handled = true;
		}
	}

	private bool gXyTelbGrlp()
	{
		string text = jSXTliBJ0kI.Trim();
		jSXTliBJ0kI = string.Empty;
		if (rBeTlLwU1EM.Count != 0 && !string.IsNullOrEmpty(text))
		{
			if (Tool != CanvasTool.Rect)
			{
				if (double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && Math.Abs(result) > 0.1)
				{
					V2 v = rBeTlLwU1EM[rBeTlLwU1EM.Count - 1];
					V2 v2 = (dA7TleaWjmq - v).Normalize();
					if (!(v2.Length >= 0.001))
					{
						v2 = new V2(1.0, 0.0);
					}
					V2 v3 = new V2(Math.Round(v.X + v2.X * result, 2), Math.Round(v.Y + v2.Y * result, 2));
					if (Tool == CanvasTool.Member || Tool == CanvasTool.Weld)
					{
						rBeTlLwU1EM.Clear();
						Jq6TlC4RrZN.Clear();
						if (Tool != CanvasTool.Weld)
						{
							XGvTeudD1F6?.Invoke(this, v, v3);
						}
						else
						{
							JZlTe168IOM?.Invoke(this, v, v3);
						}
					}
					else if (Tool == CanvasTool.Polygon)
					{
						rBeTlLwU1EM.Add(v3);
						Jq6TlC4RrZN.Clear();
					}
					InvalidateVisual();
					return true;
				}
				InvalidateVisual();
				return false;
			}
			string[] array = text.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length >= 1 && double.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && Math.Abs(result2) > 1.0)
			{
				double result3 = result2;
				if (array.Length >= 2)
				{
					double.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out result3);
				}
				if (Math.Abs(result3) > 1.0)
				{
					V2 v4 = rBeTlLwU1EM[0];
					double num = ((dA7TleaWjmq.X < v4.X) ? (-1.0) : 1.0);
					double num2 = ((dA7TleaWjmq.Y < v4.Y) ? (-1.0) : 1.0);
					V2 v5 = new V2(v4.X + num * Math.Abs(result2), v4.Y + num2 * Math.Abs(result3));
					rBeTlLwU1EM.Clear();
					Jq6TlC4RrZN.Clear();
					List<V2> arg = new List<V2>
					{
						new V2(Math.Min(v4.X, v5.X), Math.Min(v4.Y, v5.Y)),
						new V2(Math.Max(v4.X, v5.X), Math.Min(v4.Y, v5.Y)),
						new V2(Math.Max(v4.X, v5.X), Math.Max(v4.Y, v5.Y)),
						new V2(Math.Min(v4.X, v5.X), Math.Max(v4.Y, v5.Y))
					};
					QlOTe8Lgqw0?.Invoke(this, arg);
					InvalidateVisual();
					return true;
				}
			}
			InvalidateVisual();
			return false;
		}
		return false;
	}

	private void ueHTeMry4W3()
	{
		jSXTliBJ0kI = string.Empty;
		if (Tool != CanvasTool.Polygon || rBeTlLwU1EM.Count < 3)
		{
			rBeTlLwU1EM.Clear();
			Jq6TlC4RrZN.Clear();
		}
		else
		{
			List<V2> list = new List<V2>(rBeTlLwU1EM);
			rBeTlLwU1EM.Clear();
			Jq6TlC4RrZN.Clear();
			if (Math.Abs(Polygon2DUtils.n5STJxCdkEP(list)) > 1.0)
			{
				QlOTe8Lgqw0?.Invoke(this, list);
			}
		}
		InvalidateVisual();
	}

	private string vBmTe9s2tvn(Point point_3)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		V2 v2_ = e3iTennLkW6(point_3);
		double num = 7.5 / koyTln1bt1W;
		string text = string.Empty;
		double num2 = num;
		for (int i = 0; i < 3; i++)
		{
			if (text.Length != 0)
			{
				break;
			}
			foreach (D8pudAhjs9TbiTU2OaUT item in nT4TeYloJxO)
			{
				if (Q7RTeesZawB(item.Kind) && ((item.Kind != PartKind.Bolt && item.Kind != PartKind.Weld) ? ((item.Kind != PartKind.Member) ? 1 : 2) : 0) == i)
				{
					double num3 = Polygon2DUtils.fGVTJNIAcap(v2_, item.A, item.B);
					if (num3 < num2)
					{
						num2 = num3;
						text = item.C1OhjHKaRrE;
					}
				}
			}
		}
		if (text.Length == 0 && FilterPlate && VSwTeFLTqSW != null)
		{
			foreach (PlatePart plate in VSwTeFLTqSW.Plates)
			{
				if (plate.Plane == Plane && Polygon2DUtils.RILTJjwnsS3(plate.Outline, v2_))
				{
					return plate.Id;
				}
			}
		}
		return text;
	}

	private List<string> JhWTexN7F4d(Point point_3, Point point_4, bool bool_10)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		V2 v = e3iTennLkW6(point_3);
		V2 v2 = e3iTennLkW6(point_4);
		double double_ = Math.Min(v.X, v2.X);
		double double_2 = Math.Max(v.X, v2.X);
		double double_3 = Math.Min(v.Y, v2.Y);
		double double_4 = Math.Max(v.Y, v2.Y);
		Dictionary<string, (PartKind, bool, bool)> dictionary = new Dictionary<string, (PartKind, bool, bool)>();
		foreach (D8pudAhjs9TbiTU2OaUT item in nT4TeYloJxO)
		{
			if (!string.IsNullOrEmpty(item.C1OhjHKaRrE) && Q7RTeesZawB(item.Kind))
			{
				bool flag = Polygon2DUtils.w7jTJPT4OUr(item.A, double_, double_3, double_2, double_4);
				bool flag2 = Polygon2DUtils.w7jTJPT4OUr(item.B, double_, double_3, double_2, double_4);
				bool flag3 = (flag | flag2) || (bool_10 && Polygon2DUtils.hBATJZqyHXv(item.A, item.B, double_, double_3, double_2, double_4));
				if (!dictionary.TryGetValue(item.C1OhjHKaRrE, out var value))
				{
					value = (item.Kind, true, false);
				}
				if (!flag || !flag2)
				{
					value.Item2 = false;
				}
				if (flag3)
				{
					value.Item3 = true;
				}
				dictionary[item.C1OhjHKaRrE] = value;
			}
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, (PartKind, bool, bool)> item2 in dictionary)
		{
			if ((!bool_10) ? item2.Value.Item2 : item2.Value.Item3)
			{
				list.Add(item2.Key);
			}
		}
		return list;
	}

	private static Brush dgxTemmsqTg(Freezable freezable_0)
	{
		freezable_0.Freeze();
		return (Brush)(object)freezable_0;
	}

	private static Pen lt2TejjbElh(Color color_0, double double_7, bool bool_10 = false)
	{
		Pen pen = new Pen(new SolidColorBrush(color_0), double_7);
		if (bool_10)
		{
			pen.DashStyle = new DashStyle(new double[2] { 4.0, 3.0 }, 0.0);
		}
		((Freezable)pen).Freeze();
		return pen;
	}

	private bool phcTeNbVQJJ(string string_2)
	{
		if (!string.IsNullOrEmpty(string_2))
		{
			if (!(string_2 == SelectedPartId))
			{
				return SelectedPartIds.Contains(string_2);
			}
			return true;
		}
		return false;
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = ActualWidth;
		double actualHeight = ActualHeight;
		Brush brush = (TryFindResource("InputBgBrush") as Brush) ?? asyTlvotFhv;
		dc.DrawRectangle(brush, null, new Rect(0.0, 0.0, actualWidth, actualHeight));
		JGkTeZe2Zt0(dc, actualWidth, actualHeight);
		Point val = pyRTeVtwT9Q(new V2(0.0, 0.0));
		dc.DrawLine(C5HTlhtesUP, new Point(0.0, val.Y), new Point(actualWidth, val.Y));
		dc.DrawLine(W0gTlwOoeAZ, new Point(val.X, 0.0), new Point(val.X, actualHeight));
		if (VSwTeFLTqSW != null)
		{
			foreach (PlatePart plate in VSwTeFLTqSW.Plates)
			{
				if (plate.Plane != Plane || plate.Outline.Count < 3)
				{
					continue;
				}
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(pyRTeVtwT9Q(plate.Outline[0]), isFilled: true, isClosed: true);
					for (int i = 1; i < plate.Outline.Count; i++)
					{
						streamGeometryContext.LineTo(pyRTeVtwT9Q(plate.Outline[i]), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry).Freeze();
				dc.DrawGeometry((!phcTeNbVQJJ(plate.Id)) ? W2FTlydW6O8 : WsCTlSXamFW, null, streamGeometry);
			}
		}
		foreach (D8pudAhjs9TbiTU2OaUT item in nT4TeYloJxO)
		{
			Pen pen;
			if (item.C1OhjHKaRrE == SelectedPartId && SelectedPartId.Length > 0)
			{
				pen = mudTl0c97XE;
			}
			else
			{
				pen = (SelectedPartIds.Contains(item.C1OhjHKaRrE) ? Ki1Tl2NO2OU : (item.Kind switch
				{
					PartKind.Bolt => x4MTlrQh3VU, 
					PartKind.Member => elCTlQnuf7E, 
					PartKind.Plate => XIBTl61FQya, 
					_ => q4sTlXrwgD6, 
				}));
			}
			dc.DrawLine(pen, pyRTeVtwT9Q(item.A), pyRTeVtwT9Q(item.B));
		}
		dpUTecYBTiy(dc);
		TKeTeTmtfC9(dc);
		vmuTe3EFhSE(dc);
		if (SM8TlJKPO7Y)
		{
			Vector val2 = tCkTlbu6vSf - q7QTlDU29Rv;
			if (val2.Length >= 5.0)
			{
				bool flag = tCkTlbu6vSf.X < q7QTlDU29Rv.X;
				dc.DrawRectangle((!flag) ? hKuTlqSde41 : gNkTlajB80g, (!flag) ? l2ETlOEKiWt : cQbTlgwvgp7, new Rect(q7QTlDU29Rv, tCkTlbu6vSf));
			}
		}
		PvkTePYHvcH(dc);
		pvETeDuuuRc(dc);
	}

	private void dpUTecYBTiy(DrawingContext drawingContext_0)
	{
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		if (VSwTeFLTqSW == null || VSwTeFLTqSW.Bolts.Count == 0)
		{
			return;
		}
		V3 b = PartPlaneHelper.bT8TZpUt0cK(Plane);
		foreach (BoltGroup bolt in VSwTeFLTqSW.Bolts)
		{
			if (bolt.Points.Count == 0)
			{
				continue;
			}
			Pen pen = (phcTeNbVQJJ(bolt.Id) ? mudTl0c97XE : x4MTlrQh3VU);
			V3 v = PartPlaneHelper.bT8TZpUt0cK(bolt.Plane);
			double num = Math.Abs(V3.Dot(v, b));
			double num2 = Math.Max(bolt.Diameter, 6.0);
			if (num <= 0.98)
			{
				V2 v2 = PartPlaneHelper.Project(Plane, v).Normalize();
				if (v2.Length < 0.2)
				{
					continue;
				}
				V2 v3 = new V2(0.0 - v2.Y, v2.X);
				double num3 = ((bolt.HeadSide != ThicknessSide.Positive) ? 1.0 : (-1.0));
				foreach (V2 point in bolt.Points)
				{
					V3 p = PartPlaneHelper.CspTPVf2uGx(bolt.Plane, point, bolt.Depth);
					V2 v4 = PartPlaneHelper.Project(Plane, p);
					if (bolt.IsRamsetBolt)
					{
						double num4 = Math.Max(3.5 * num2, bolt.AnchorEmbedLength);
						V2 v2_ = v4 + v2 * (num3 * (2.6 * num2));
						V2 v2_2 = v4 - v2 * (num3 * (num4 + 0.5 * num2));
						drawingContext_0.DrawLine(qY2TlKdm1w1, pyRTeVtwT9Q(v2_), pyRTeVtwT9Q(v2_2));
						int num5 = 4;
						for (int i = 1; i <= num5; i++)
						{
							double num6 = (double)i / (double)(num5 + 1);
							V2 v5 = v4 - v2 * (num3 * (num6 * num4));
							drawingContext_0.DrawLine(pen, pyRTeVtwT9Q(v5 - v3 * (0.72 * num2) - v2 * (0.28 * num2)), pyRTeVtwT9Q(v5 + v3 * (0.72 * num2) + v2 * (0.28 * num2)));
						}
					}
					else if (bolt.IsAnchorBolt)
					{
						double num7 = Math.Max(3.5 * num2, bolt.AnchorEmbedLength);
						V2 v2_3 = v4 + v2 * (3.2 * num2);
						V2 v2_4 = v4 - v2 * num7;
						drawingContext_0.DrawLine(qY2TlKdm1w1, pyRTeVtwT9Q(v2_3), pyRTeVtwT9Q(v2_4));
					}
					else
					{
						V2 v2_5 = v4 + v2 * (1.8 * num2);
						V2 v2_6 = v4 - v2 * (1.8 * num2);
						drawingContext_0.DrawLine(qY2TlKdm1w1, pyRTeVtwT9Q(v2_5), pyRTeVtwT9Q(v2_6));
					}
				}
				continue;
			}
			double num8 = 0.75 * num2;
			foreach (V2 point2 in bolt.Points)
			{
				V3 p2 = PartPlaneHelper.CspTPVf2uGx(bolt.Plane, point2, bolt.Depth);
				V2 v6 = PartPlaneHelper.Project(Plane, p2);
				drawingContext_0.DrawLine(pen, pyRTeVtwT9Q(v6 - new V2(num8, 0.0)), pyRTeVtwT9Q(v6 + new V2(num8, 0.0)));
				drawingContext_0.DrawLine(pen, pyRTeVtwT9Q(v6 - new V2(0.0, num8)), pyRTeVtwT9Q(v6 + new V2(0.0, num8)));
			}
		}
	}

	private void TKeTeTmtfC9(DrawingContext drawingContext_0)
	{
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		if (VSwTeFLTqSW == null || VSwTeFLTqSW.Welds.Count == 0)
		{
			return;
		}
		foreach (WeldPart weld in VSwTeFLTqSW.Welds)
		{
			bool flag;
			Pen pen = ((flag = phcTeNbVQJJ(weld.Id)) ? mudTl0c97XE : q4sTlXrwgD6);
			V2 v = PartPlaneHelper.Project(Plane, weld.Start);
			V2 v2 = PartPlaneHelper.Project(Plane, weld.End);
			double length = (v2 - v).Length;
			double num = Math.Max(weld.Size, 3.0);
			if (length >= 2.0)
			{
				V2 v3 = (v2 - v) * (1.0 / length);
				V2 v4 = PartPlaneHelper.Project(Plane, weld.Start + weld.Leg1Dir.Normalize() * num) - v;
				V2 v5 = PartPlaneHelper.Project(Plane, weld.Start + weld.Leg2Dir.Normalize() * num) - v;
				V2 v6 = v4 + v5;
				V2 v7 = v6 - v3 * V2.Dot(v6, v3);
				v7 = ((!(v7.Length >= 0.3)) ? new V2(0.0 - v3.Y, v3.X) : v7.Normalize());
				double num2 = Math.Max(3.5, num * 0.85);
				double num3 = Math.Max(8.0, num * 1.8);
				int num4 = Math.Min(60, Math.Max(2, (int)(length / num3)));
				for (int i = 0; i <= num4; i++)
				{
					double num5 = (double)i / (double)num4;
					V2 v8 = v + (v2 - v) * num5;
					V2 v2_ = v8 + v7 * num2 + v3 * (num2 * 0.25);
					drawingContext_0.DrawLine(pen, pyRTeVtwT9Q(v8), pyRTeVtwT9Q(v2_));
				}
				continue;
			}
			V2 v9 = PartPlaneHelper.Project(Plane, weld.Start + weld.Leg1Dir.Normalize() * (num * 1.4)) - v;
			V2 v10 = PartPlaneHelper.Project(Plane, weld.Start + weld.Leg2Dir.Normalize() * (num * 1.4)) - v;
			if (v9.Length > 0.5 && v10.Length > 0.5)
			{
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(pyRTeVtwT9Q(v), isFilled: true, isClosed: true);
					streamGeometryContext.LineTo(pyRTeVtwT9Q(v + v9), isStroked: true, isSmoothJoin: false);
					streamGeometryContext.LineTo(pyRTeVtwT9Q(v + v10), isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry).Freeze();
				drawingContext_0.DrawGeometry(flag ? WsCTlSXamFW : pNoTlW6NCqx, pen, streamGeometry);
			}
		}
	}

	private void vmuTe3EFhSE(DrawingContext drawingContext_0)
	{
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		PlatePart platePart = GCYTeU7GSbD();
		if (platePart == null || platePart.Outline.Count < 3)
		{
			return;
		}
		int count = platePart.Outline.Count;
		double x = platePart.Outline.Average((V2 p) => p.X);
		double y = platePart.Outline.Average((V2 p) => p.Y);
		V2 v = new V2(x, y);
		for (int num = 0; num < count; num++)
		{
			V2 v2 = platePart.Outline[num];
			V2 v3 = platePart.Outline[(num + 1) % count];
			double length = (v3 - v2).Length;
			if (length >= 1.0)
			{
				V2 v4 = (v2 + v3) * 0.5;
				Point val = pyRTeVtwT9Q(v4);
				V2 v5 = (v4 - v).Normalize();
				Point point_ = new Point(val.X + v5.X * 12.0 - 14.0, val.Y - v5.Y * 12.0 - 7.0);
				string text = length.ToString("0.#", CultureInfo.InvariantCulture);
				drawingContext_0.DrawRectangle(Ey7Tl73vPUl, null, new Rect(point_.X - 3.0, point_.Y - 1.0, (double)text.Length * 6.5 + 6.0, 15.0));
				IdNTebTpx6r(drawingContext_0, text, point_, 10.5, phITluGBKRH);
			}
		}
		foreach (V2 item in platePart.Outline)
		{
			Point val2 = pyRTeVtwT9Q(item);
			drawingContext_0.DrawRectangle(JyjTl8DYakx, dOcTl5Mhr9i, new Rect(val2.X - 4.5, val2.Y - 4.5, 9.0, 9.0));
		}
	}

	private void JGkTeZe2Zt0(DrawingContext drawingContext_0, double double_7, double double_8)
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (GridStep > 0.0)
		{
			double num = GridStep;
			while (num * koyTln1bt1W < 8.0)
			{
				num *= 5.0;
			}
			double y = num * 5.0;
			V2 v = e3iTennLkW6(new Point(0.0, 0.0));
			V2 v2 = e3iTennLkW6(new Point(double_7, double_8));
			double num2 = Math.Floor(v.X / num) * num;
			double x = v2.X;
			double num3 = Math.Floor(v2.Y / num) * num;
			double y2 = v.Y;
			int num4 = 0;
			double num5 = num2;
			while (!(num5 > x) && num4 < 2000)
			{
				double num6 = num5 * koyTln1bt1W + i7MTlsOWqgj;
				bool flag = Math.Abs(Math.IEEERemainder(num5, y)) < num * 0.01;
				drawingContext_0.DrawLine((!flag) ? gXUTlBFt3lf : FMRTlGujmZE, new Point(num6, 0.0), new Point(num6, double_8));
				num5 += num;
				num4++;
			}
			num4 = 0;
			double num7 = num3;
			while (!(num7 > y2) && num4 < 2000)
			{
				double num8 = (0.0 - num7) * koyTln1bt1W + kOeTlHir9PD;
				bool flag2 = Math.Abs(Math.IEEERemainder(num7, y)) < num * 0.01;
				drawingContext_0.DrawLine((!flag2) ? gXUTlBFt3lf : FMRTlGujmZE, new Point(0.0, num8), new Point(double_7, num8));
				num7 += num;
				num4++;
			}
		}
	}

	private void PvkTePYHvcH(DrawingContext drawingContext_0)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		if (!glSTll0VljP && rBeTlLwU1EM.Count == 0)
		{
			return;
		}
		Point val = pyRTeVtwT9Q(dA7TleaWjmq);
		if (rBeTlLwU1EM.Count > 0)
		{
			switch (Tool)
			{
			case CanvasTool.Polygon:
			{
				for (int i = 0; i + 1 < rBeTlLwU1EM.Count; i++)
				{
					drawingContext_0.DrawLine(lFDTlfjnCo8, pyRTeVtwT9Q(rBeTlLwU1EM[i]), pyRTeVtwT9Q(rBeTlLwU1EM[i + 1]));
					double length = (rBeTlLwU1EM[i + 1] - rBeTlLwU1EM[i]).Length;
					Point val3 = pyRTeVtwT9Q((rBeTlLwU1EM[i] + rBeTlLwU1EM[i + 1]) * 0.5);
					IdNTebTpx6r(drawingContext_0, length.ToString("0.#", CultureInfo.InvariantCulture), new Point(val3.X + 4.0, val3.Y - 14.0), 10.5, phITluGBKRH);
				}
				drawingContext_0.DrawLine(lFDTlfjnCo8, pyRTeVtwT9Q(rBeTlLwU1EM[rBeTlLwU1EM.Count - 1]), val);
				if (rBeTlLwU1EM.Count >= 2)
				{
					drawingContext_0.DrawLine(lFDTlfjnCo8, val, pyRTeVtwT9Q(rBeTlLwU1EM[0]));
				}
				foreach (V2 item in rBeTlLwU1EM)
				{
					Brush brush = pNoTlW6NCqx;
					Point val4 = pyRTeVtwT9Q(item);
					double num = val4.X - 3.0;
					val4 = pyRTeVtwT9Q(item);
					drawingContext_0.DrawRectangle(brush, null, new Rect(num, val4.Y - 3.0, 6.0, 6.0));
				}
				AwlTeJmM48D(drawingContext_0, rBeTlLwU1EM[rBeTlLwU1EM.Count - 1], dA7TleaWjmq);
				break;
			}
			case CanvasTool.Member:
			case CanvasTool.Weld:
				drawingContext_0.DrawLine(lFDTlfjnCo8, pyRTeVtwT9Q(rBeTlLwU1EM[0]), val);
				AwlTeJmM48D(drawingContext_0, rBeTlLwU1EM[0], dA7TleaWjmq);
				break;
			case CanvasTool.Rect:
			{
				Point val2 = pyRTeVtwT9Q(rBeTlLwU1EM[0]);
				drawingContext_0.DrawRectangle(null, lFDTlfjnCo8, new Rect(val2, val));
				V2 v = dA7TleaWjmq - rBeTlLwU1EM[0];
				string string_ = ((jSXTliBJ0kI.Length > 0) ? ("Nhập W,H: " + jSXTliBJ0kI + "_ (Enter)") : string.Format(CultureInfo.InvariantCulture, "{0:0.#} x {1:0.#}", Math.Abs(v.X), Math.Abs(v.Y)));
				IdNTebTpx6r(drawingContext_0, string_, new Point(val.X + 12.0, val.Y + 8.0), 11.0, phITluGBKRH);
				break;
			}
			}
		}
		if (glSTll0VljP && (Tool != CanvasTool.Select || nSTTlNCMMH6 != null || (bw7TlMnIgnD != OsnapKind.None && bw7TlMnIgnD != OsnapKind.Grid)))
		{
			if (Tool != CanvasTool.Select || nSTTlNCMMH6 != null)
			{
				Pen pen = mudTl0c97XE;
				drawingContext_0.DrawLine(pen, new Point(val.X - 8.0, val.Y), new Point(val.X + 8.0, val.Y));
				drawingContext_0.DrawLine(pen, new Point(val.X, val.Y - 8.0), new Point(val.X, val.Y + 8.0));
			}
			mfqTeR0yeQ4(drawingContext_0, val, bw7TlMnIgnD);
			if (Tool == CanvasTool.Bolt)
			{
				drawingContext_0.DrawEllipse(null, x4MTlrQh3VU, val, 6.0, 6.0);
			}
		}
	}

	private void mfqTeR0yeQ4(DrawingContext drawingContext_0, Point point_3, OsnapKind osnapKind_1)
	{
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		string string_;
		switch (osnapKind_1)
		{
		default:
			return;
		case OsnapKind.NearestEdge:
			drawingContext_0.DrawLine(CNbTlIoYfZG, new Point(point_3.X - 5.0, point_3.Y - 5.0), new Point(point_3.X + 5.0, point_3.Y - 5.0));
			drawingContext_0.DrawLine(CNbTlIoYfZG, new Point(point_3.X + 5.0, point_3.Y - 5.0), new Point(point_3.X - 5.0, point_3.Y + 5.0));
			drawingContext_0.DrawLine(CNbTlIoYfZG, new Point(point_3.X - 5.0, point_3.Y + 5.0), new Point(point_3.X + 5.0, point_3.Y + 5.0));
			drawingContext_0.DrawLine(CNbTlIoYfZG, new Point(point_3.X + 5.0, point_3.Y + 5.0), new Point(point_3.X - 5.0, point_3.Y - 5.0));
			string_ = "Trên cạnh";
			break;
		case OsnapKind.Center:
			drawingContext_0.DrawEllipse(null, CNbTlIoYfZG, point_3, 5.5, 5.5);
			string_ = "Tâm";
			break;
		case OsnapKind.Endpoint:
			drawingContext_0.DrawRectangle(null, CNbTlIoYfZG, new Rect(point_3.X - 5.0, point_3.Y - 5.0, 10.0, 10.0));
			string_ = "Đầu mút";
			break;
		case OsnapKind.Intersection:
			drawingContext_0.DrawLine(CNbTlIoYfZG, new Point(point_3.X - 5.5, point_3.Y - 5.5), new Point(point_3.X + 5.5, point_3.Y + 5.5));
			drawingContext_0.DrawLine(CNbTlIoYfZG, new Point(point_3.X - 5.5, point_3.Y + 5.5), new Point(point_3.X + 5.5, point_3.Y - 5.5));
			string_ = "Giao điểm";
			break;
		case OsnapKind.Midpoint:
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(new Point(point_3.X, point_3.Y - 6.0), isFilled: false, isClosed: true);
				streamGeometryContext.LineTo(new Point(point_3.X + 6.0, point_3.Y + 5.0), isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(new Point(point_3.X - 6.0, point_3.Y + 5.0), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(null, CNbTlIoYfZG, streamGeometry);
			string_ = "Trung điểm";
			break;
		}
		case OsnapKind.Perpendicular:
			drawingContext_0.DrawLine(CNbTlIoYfZG, new Point(point_3.X - 5.0, point_3.Y + 5.0), new Point(point_3.X - 5.0, point_3.Y - 5.0));
			drawingContext_0.DrawLine(CNbTlIoYfZG, new Point(point_3.X - 5.0, point_3.Y + 5.0), new Point(point_3.X + 5.0, point_3.Y + 5.0));
			drawingContext_0.DrawRectangle(null, CNbTlIoYfZG, new Rect(point_3.X - 5.0, point_3.Y, 5.0, 5.0));
			string_ = "Vuông góc";
			break;
		}
		IdNTebTpx6r(drawingContext_0, string_, new Point(point_3.X + 10.0, point_3.Y - 16.0), 10.5, sanTl1unT5w);
	}

	private void AwlTeJmM48D(DrawingContext drawingContext_0, V2 v2_2, V2 v2_3)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Point val = pyRTeVtwT9Q(v2_3);
		if (jSXTliBJ0kI.Length <= 0)
		{
			double length = (v2_3 - v2_2).Length;
			if (length >= 0.001)
			{
				IdNTebTpx6r(drawingContext_0, string.Format(CultureInfo.InvariantCulture, "L={0:0.#} (gõ số + Enter)", length), new Point(val.X + 10.0, val.Y + 8.0), 11.0, phITluGBKRH);
			}
		}
		else
		{
			string text = "Nhập L = " + jSXTliBJ0kI + "_ mm (Enter)";
			drawingContext_0.DrawRectangle(Ey7Tl73vPUl, CNbTlIoYfZG, new Rect(val.X + 10.0, val.Y + 6.0, (double)text.Length * 6.5 + 10.0, 18.0));
			IdNTebTpx6r(drawingContext_0, text, new Point(val.X + 14.0, val.Y + 8.0), 11.0, sanTl1unT5w);
		}
	}

	private void pvETeDuuuRc(DrawingContext drawingContext_0)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		PartPlane plane = Plane;
		string text;
		string text2;
		string arg;
		if (plane != PartPlane.XZ)
		{
			if (plane == PartPlane.YZ)
			{
				text = "Y";
				text2 = "Z";
				arg = "X";
			}
			else
			{
				text = "X";
				text2 = "Y";
				arg = "Z";
			}
		}
		else
		{
			text = "X";
			text2 = "Z";
			arg = "Y";
		}
		string text3 = PartPlaneHelper.Label(Plane) + string.Format(CultureInfo.InvariantCulture, "   |   {0} = {1:0.#} mm", arg, CurrentDepth);
		DrawText(drawingContext_0, text3, new Point(8.0, 6.0), 11.5);
		if (glSTll0VljP)
		{
			string text4 = string.Format(CultureInfo.InvariantCulture, "{0} = {1:0.#}   {2} = {3:0.#}", text, dA7TleaWjmq.X, text2, dA7TleaWjmq.Y);
			DrawText(drawingContext_0, text4, new Point(8.0, 22.0), 11.0);
		}
	}

	private void DrawText(DrawingContext dc, string text, Point at, double size)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		IdNTebTpx6r(dc, text, at, size, TextBrush);
	}

	private void IdNTebTpx6r(DrawingContext drawingContext_0, string string_2, Point point_3, double double_7, Brush brush_9)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		double num = 1.0;
		try
		{
			num = VisualTreeHelper.GetDpi(this).PixelsPerDip;
		}
		catch
		{
			num = 1.0;
		}
		FormattedText formattedText = new FormattedText(string_2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), double_7, brush_9, num);
		drawingContext_0.DrawText(formattedText, point_3);
	}

	static ConnectionPlaneCanvas()
	{
		asyTlvotFhv = dgxTemmsqTg((Freezable)(object)new SolidColorBrush(Color.FromRgb(20, 21, 27)));
		gXUTlBFt3lf = lt2TejjbElh(Color.FromArgb(48, 100, 110, 133), 0.5);
		FMRTlGujmZE = lt2TejjbElh(Color.FromArgb(85, 100, 110, 133), 0.8);
		C5HTlhtesUP = lt2TejjbElh(Color.FromArgb(144, 192, 96, 96), 1.0);
		W0gTlwOoeAZ = lt2TejjbElh(Color.FromArgb(144, 96, 176, 112), 1.0);
		elCTlQnuf7E = lt2TejjbElh(Color.FromRgb(154, 164, 188), 1.0);
		XIBTl61FQya = lt2TejjbElh(Color.FromRgb(208, 212, 228), 1.1);
		x4MTlrQh3VU = lt2TejjbElh(Color.FromRgb(224, 176, 96), 1.0);
		q4sTlXrwgD6 = lt2TejjbElh(Color.FromRgb(112, 184, 216), 1.0);
		mudTl0c97XE = lt2TejjbElh(Color.FromRgb(74, 159, 229), 2.0);
		Ki1Tl2NO2OU = lt2TejjbElh(Color.FromRgb(56, 189, 248), 1.7);
		lFDTlfjnCo8 = lt2TejjbElh(Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue), 1.2, bool_10: true);
		CNbTlIoYfZG = lt2TejjbElh(Color.FromRgb(245, 158, 11), 1.6);
		W2FTlydW6O8 = dgxTemmsqTg((Freezable)(object)new SolidColorBrush(Color.FromArgb(38, 203, 213, 225)));
		WsCTlSXamFW = dgxTemmsqTg((Freezable)(object)new SolidColorBrush(Color.FromArgb(56, 74, 159, 229)));
		pNoTlW6NCqx = dgxTemmsqTg((Freezable)(object)new SolidColorBrush(Color.FromRgb(74, 159, 229)));
		JyjTl8DYakx = dgxTemmsqTg((Freezable)(object)new SolidColorBrush(Color.FromRgb(24, 25, 32)));
		dOcTl5Mhr9i = lt2TejjbElh(Color.FromRgb(74, 159, 229), 1.6);
		TextBrush = dgxTemmsqTg((Freezable)(object)new SolidColorBrush(Color.FromRgb(160, 164, 184)));
		phITluGBKRH = dgxTemmsqTg((Freezable)(object)new SolidColorBrush(Color.FromRgb(103, 232, 249)));
		sanTl1unT5w = dgxTemmsqTg((Freezable)(object)new SolidColorBrush(Color.FromRgb(251, 191, 36)));
		Ey7Tl73vPUl = dgxTemmsqTg((Freezable)(object)new SolidColorBrush(Color.FromArgb(216, 28, 30, 38)));
		l2ETlOEKiWt = lt2TejjbElh(Color.FromRgb(59, 130, 246), 1.2);
		hKuTlqSde41 = dgxTemmsqTg((Freezable)(object)new SolidColorBrush(Color.FromArgb(36, 59, 130, 246)));
		cQbTlgwvgp7 = lt2TejjbElh(Color.FromRgb(16, 185, 129), 1.2, bool_10: true);
		gNkTlajB80g = dgxTemmsqTg((Freezable)(object)new SolidColorBrush(Color.FromArgb(36, 16, 185, 129)));
		qY2TlKdm1w1 = lt2TejjbElh(Color.FromArgb(176, 245, 158, 11), 0.9, bool_10: true);
	}

	[CompilerGenerated]
	private void B2gTevjs3Qx(object sender, SizeChangedEventArgs e)
	{
		if (!hDZTlUIOvgG && !(ActualWidth <= 10.0) && ActualHeight > 10.0)
		{
			WJJTidSoL19();
		}
		InvalidateVisual();
	}

	[CompilerGenerated]
	internal static void rDLTeGee9KF(V2 v2_2, HashSet<string> hashSet_1, List<V2> list_10)
	{
		string item = Math.Round(v2_2.X, 1).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(v2_2.Y, 1).ToString(CultureInfo.InvariantCulture);
		if (hashSet_1.Add(item))
		{
			list_10.Add(new V2(Math.Round(v2_2.X, 2), Math.Round(v2_2.Y, 2)));
		}
	}

	[CompilerGenerated]
	internal static string d8ATehtSNGW(V2 v2_2, V2 v2_3)
	{
		string text = Math.Round(v2_2.X, 1).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(v2_2.Y, 1).ToString(CultureInfo.InvariantCulture);
		string text2 = Math.Round(v2_3.X, 1).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(v2_3.Y, 1).ToString(CultureInfo.InvariantCulture);
		if (string.CompareOrdinal(text, text2) <= 0)
		{
			return text + "|" + text2;
		}
		return text2 + "|" + text;
	}

	[CompilerGenerated]
	private bool kkxTeQjktLd(PlatePart platePart_2)
	{
		if (!(platePart_2.Id == SelectedPartId) || platePart_2.Plane != Plane)
		{
			return false;
		}
		return platePart_2.Outline.Count >= 3;
	}

	internal static bool dHjA0LrlIaoioiEEL1Ye()
	{
		return miaFsGrlfnYDu9k5RQbv == null;
	}
}
