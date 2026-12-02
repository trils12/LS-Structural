using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Drawing;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.UI;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public class DrawingSheetCanvas : FrameworkElement
{
	[CompilerGenerated]
	private Action<List<TagMoveOffset>>? ib5TCcu1U41;

	[CompilerGenerated]
	private Action<TagAnchorMove>? xKrTCTHYh0Q;

	[CompilerGenerated]
	private Action<List<DimMoveOffset>>? k8CTC34RPlg;

	[CompilerGenerated]
	private Action<BlockMoveInfo>? l0CTCZsJ6kw;

	[CompilerGenerated]
	private Action<string>? lOATCPj7gf9;

	[CompilerGenerated]
	private Action<List<SheetAnnotationLayer>>? apbTCR1cmc6;

	[CompilerGenerated]
	private Action<SheetAnnotationLayer>? WMZTCJ79Z7C;

	[CompilerGenerated]
	private Action<SheetAnnotationLayer>? lifTCDSuglv;

	[CompilerGenerated]
	private Action<int, List<V2[]>, bool, double>? TBBTCbES80c;

	[CompilerGenerated]
	private Action<int, bool, double, int, double>? EcOTCvRqSNZ;

	[CompilerGenerated]
	private Action<int, Point, Point, Vector, double>? IWrTCBO1cwW;

	[CompilerGenerated]
	private Action<int, bool, V2, double, double>? YGGTCGkMJyN;

	[CompilerGenerated]
	private Action<Point, double>? MY4TCh1HlYn;

	[CompilerGenerated]
	private Action<Point>? DnvTCw9wFkM;

	[CompilerGenerated]
	private Action<Point>? wwVTCQChCic;

	[CompilerGenerated]
	private Action<int>? ENTTC6OCN2A;

	[CompilerGenerated]
	private Action<Point>? GFmTCrKyW5F;

	[CompilerGenerated]
	private Action<PartHitRegion?>? RjWTCXXrnwd;

	private bool K3lTC0BPKAe = true;

	private bool eKkTC2l4Dyb = true;

	private bool oAqTCfxrvf8 = true;

	private bool jhLTCIKjmbo = true;

	private bool MSFTCyyZikj = true;

	private bool epoTCSEaWso = true;

	private bool mBPTCW4HAqk = true;

	private bool mO3TC86OlHf;

	private bool lXBTC5Po1oY;

	private string gJiTCu3eeK2 = "CrossCircle";

	private double w3YTC1i8sF1 = 1.4;

	private string eOcTC7ckQcC = "Slash";

	private string YIuTCOppQw0 = "Underline";

	private double GOCTCqqnBwi = 1.0;

	private bool daQTCgl520m = true;

	private bool boLTCakNolV = true;

	private bool GSnTCKABdT9 = true;

	private bool EkpTCEncA04 = true;

	private System.Windows.Point? N6ITC4Xx2FL;

	private DrawingSheetPage? CtiTCoqgs3i;

	private double TvBTCkumVeK = 0.1;

	private double qbZTCAGdjbq;

	private double BcgTCFmZHdc;

	private DrawEditMode rSFTCYSoR3x;

	[CompilerGenerated]
	private PartHitRegion? E91TCdtILLK;

	private readonly HashSet<string> J1VTCpCYnLn = new HashSet<string>();

	private readonly List<SheetAnnotationLayer> fUqTCtoa0Op = new List<SheetAnnotationLayer>();

	private string wicTCzg0stp = string.Empty;

	private SheetViewPlacement? f65TiVjO6hv;

	private SheetAnnotationLayer? F8pTin89jTE;

	private bool xMHTislkobZ;

	private bool JTRTiHH5F6o;

	private bool drYTiUklZIO;

	private bool MMyTiL9CFsE;

	private bool fJkTiCAuj2Z;

	private bool AS9TiiFTiMA;

	private Point JCuTieLO687;

	private Point tS3TilDriwh;

	private Point CZnTiMiofy8;

	private Point rm3Ti9PDOqG;

	private double dVDTixWpOaX;

	private double gyaTimpIhla;

	private int M6CTija2qHE = -1;

	private readonly List<V2> iB8TiNUMmWD = new List<V2>();

	private double? uqYTicYxlB3;

	private int K8ZTiTjZ8er = -1;

	private double? mgoTi3lTHIA;

	private System.Windows.Point? XwjTiZ7Q9Dk;

	private System.Windows.Point? nkaTiPd96Ef;

	private int FjbTiRfVpJF = -1;

	private System.Windows.Point? FKmTiJDY90u;

	private V2? kfRTiDWVC0c;

	private readonly List<Point> mEDTibB4TdY = new List<Point>();

	private System.Windows.Point? ELATivh4Q6U;

	private static readonly Pen mZpTiB8hNR7;

	private static readonly Pen cBsTiG0y0kN;

	private static readonly Pen QETTihdE003;

	private static readonly Pen ILyTiwAsoWO;

	private static readonly Pen eXhTiQiReOh;

	private static readonly Pen jqPTi6lhYT2;

	private static readonly Pen TQKTirLJMjF;

	private static readonly Pen u5ZTiX2Ncow;

	private static readonly Pen X7nTi0ZBDK1;

	private static readonly Pen dRCTi2mRfQB;

	private static readonly Pen tNdTif7K6dd;

	private static readonly Pen m5cTiIpBQ04;

	private static readonly Pen teHTiyjCjLH;

	private static readonly Pen U67TiSZRcU9;

	private static readonly Pen AZHTiWBXqEu;

	private static readonly Brush TextBrush;

	private static readonly Brush y0sTi8HmbgN;

	private static readonly Brush LEFTi5Vtkxm;

	private static readonly Brush NDVTiucZZEy;

	private static readonly Brush MmwTi1uLtbd;

	private static readonly Brush X9nTi73AmUp;

	private static readonly Brush PLhTiOUwB34;

	private static readonly Brush whwTiq5KUex;

	private static readonly Brush garTigLpWsd;

	internal static object IhHnW2rlbDOfeciKiQso;

	public bool ShowLayerVisible
	{
		get
		{
			return K3lTC0BPKAe;
		}
		set
		{
			K3lTC0BPKAe = value;
			InvalidateVisual();
		}
	}

	public bool ShowLayerHidden
	{
		get
		{
			return eKkTC2l4Dyb;
		}
		set
		{
			eKkTC2l4Dyb = value;
			InvalidateVisual();
		}
	}

	public bool ShowLayerCenter
	{
		get
		{
			return oAqTCfxrvf8;
		}
		set
		{
			oAqTCfxrvf8 = value;
			InvalidateVisual();
		}
	}

	public bool ShowLayerHatch
	{
		get
		{
			return jhLTCIKjmbo;
		}
		set
		{
			jhLTCIKjmbo = value;
			InvalidateVisual();
		}
	}

	public bool ShowLayerDims
	{
		get
		{
			return MSFTCyyZikj;
		}
		set
		{
			MSFTCyyZikj = value;
			InvalidateVisual();
		}
	}

	public bool ShowLayerTags
	{
		get
		{
			return epoTCSEaWso;
		}
		set
		{
			epoTCSEaWso = value;
			InvalidateVisual();
		}
	}

	public bool ShowLayerHoles
	{
		get
		{
			return mBPTCW4HAqk;
		}
		set
		{
			mBPTCW4HAqk = value;
			InvalidateVisual();
		}
	}

	public bool ShowViewFrames
	{
		get
		{
			return mO3TC86OlHf;
		}
		set
		{
			mO3TC86OlHf = value;
			InvalidateVisual();
		}
	}

	public bool ShowSolidFill2D
	{
		get
		{
			return lXBTC5Po1oY;
		}
		set
		{
			lXBTC5Po1oY = value;
			InvalidateVisual();
		}
	}

	public string BoltSymbolStyle
	{
		get
		{
			return gJiTCu3eeK2;
		}
		set
		{
			gJiTCu3eeK2 = value ?? "CrossCircle";
			InvalidateVisual();
		}
	}

	public double HoleCrossOvershoot
	{
		get
		{
			return w3YTC1i8sF1;
		}
		set
		{
			w3YTC1i8sF1 = Math.Max(0.6, Math.Min(3.0, value));
			InvalidateVisual();
		}
	}

	public string DimTickStyle
	{
		get
		{
			return eOcTC7ckQcC;
		}
		set
		{
			eOcTC7ckQcC = value ?? "Slash";
			InvalidateVisual();
		}
	}

	public string TagFrameStyle
	{
		get
		{
			return YIuTCOppQw0;
		}
		set
		{
			YIuTCOppQw0 = value ?? "Underline";
			InvalidateVisual();
		}
	}

	public double TextScaleFactor
	{
		get
		{
			return GOCTCqqnBwi;
		}
		set
		{
			GOCTCqqnBwi = Math.Max(0.65, Math.Min(1.8, value));
			InvalidateVisual();
		}
	}

	public bool Snap2DEnd
	{
		get
		{
			return daQTCgl520m;
		}
		set
		{
			daQTCgl520m = value;
			btHTL1Hfo4E();
		}
	}

	public bool Snap2DMid
	{
		get
		{
			return boLTCakNolV;
		}
		set
		{
			boLTCakNolV = value;
			btHTL1Hfo4E();
		}
	}

	public bool Snap2DCenter
	{
		get
		{
			return GSnTCKABdT9;
		}
		set
		{
			GSnTCKABdT9 = value;
			btHTL1Hfo4E();
		}
	}

	public bool Snap2DGrid
	{
		get
		{
			return EkpTCEncA04;
		}
		set
		{
			EkpTCEncA04 = value;
			btHTL1Hfo4E();
		}
	}

	public DrawEditMode Mode
	{
		get
		{
			return rSFTCYSoR3x;
		}
		set
		{
			rSFTCYSoR3x = value;
			vpMTLYbBNNv();
			Cursor = ((value == DrawEditMode.Select) ? Cursors.Arrow : Cursors.Cross);
			InvalidateVisual();
		}
	}

	public bool IsAlignedDimMode => rSFTCYSoR3x == DrawEditMode.DimAligned;

	public PartHitRegion? LastTaggedPart
	{
		[CompilerGenerated]
		get
		{
			return E91TCdtILLK;
		}
		[CompilerGenerated]
		private set
		{
			E91TCdtILLK = value;
		}
	}

	public Point LastTagAnchorWorld
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			return FKmTiJDY90u ?? CZnTiMiofy8;
		}
	}

	public IReadOnlyList<SheetAnnotationLayer> SelectedAnnotations => fUqTCtoa0Op;

	public int SelectedCount => fUqTCtoa0Op.Count;

	public IReadOnlyList<SheetAnnotationLayer> Selected => fUqTCtoa0Op;

	private double F => CtiTCoqgs3i?.FrameScale ?? 10.0;

	public event Action<List<TagMoveOffset>>? TagsMoved
	{
		[CompilerGenerated]
		add
		{
			Action<List<TagMoveOffset>> action = ib5TCcu1U41;
			Action<List<TagMoveOffset>> action2;
			do
			{
				action2 = action;
				Action<List<TagMoveOffset>> value2 = (Action<List<TagMoveOffset>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref ib5TCcu1U41, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<TagMoveOffset>> action = ib5TCcu1U41;
			Action<List<TagMoveOffset>> action2;
			do
			{
				action2 = action;
				Action<List<TagMoveOffset>> value2 = (Action<List<TagMoveOffset>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref ib5TCcu1U41, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<TagAnchorMove>? TagAnchorMoved
	{
		[CompilerGenerated]
		add
		{
			Action<TagAnchorMove> action = xKrTCTHYh0Q;
			Action<TagAnchorMove> action2;
			do
			{
				action2 = action;
				Action<TagAnchorMove> value2 = (Action<TagAnchorMove>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref xKrTCTHYh0Q, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<TagAnchorMove> action = xKrTCTHYh0Q;
			Action<TagAnchorMove> action2;
			do
			{
				action2 = action;
				Action<TagAnchorMove> value2 = (Action<TagAnchorMove>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref xKrTCTHYh0Q, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<List<DimMoveOffset>>? DimsMoved
	{
		[CompilerGenerated]
		add
		{
			Action<List<DimMoveOffset>> action = k8CTC34RPlg;
			Action<List<DimMoveOffset>> action2;
			do
			{
				action2 = action;
				Action<List<DimMoveOffset>> value2 = (Action<List<DimMoveOffset>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref k8CTC34RPlg, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<DimMoveOffset>> action = k8CTC34RPlg;
			Action<List<DimMoveOffset>> action2;
			do
			{
				action2 = action;
				Action<List<DimMoveOffset>> value2 = (Action<List<DimMoveOffset>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref k8CTC34RPlg, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BlockMoveInfo>? BlockMoved
	{
		[CompilerGenerated]
		add
		{
			Action<BlockMoveInfo> action = l0CTCZsJ6kw;
			Action<BlockMoveInfo> action2;
			do
			{
				action2 = action;
				Action<BlockMoveInfo> value2 = (Action<BlockMoveInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref l0CTCZsJ6kw, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BlockMoveInfo> action = l0CTCZsJ6kw;
			Action<BlockMoveInfo> action2;
			do
			{
				action2 = action;
				Action<BlockMoveInfo> value2 = (Action<BlockMoveInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref l0CTCZsJ6kw, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? BlockSelected
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = lOATCPj7gf9;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref lOATCPj7gf9, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = lOATCPj7gf9;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref lOATCPj7gf9, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<List<SheetAnnotationLayer>>? DeleteRequested
	{
		[CompilerGenerated]
		add
		{
			Action<List<SheetAnnotationLayer>> action = apbTCR1cmc6;
			Action<List<SheetAnnotationLayer>> action2;
			do
			{
				action2 = action;
				Action<List<SheetAnnotationLayer>> value2 = (Action<List<SheetAnnotationLayer>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref apbTCR1cmc6, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<SheetAnnotationLayer>> action = apbTCR1cmc6;
			Action<List<SheetAnnotationLayer>> action2;
			do
			{
				action2 = action;
				Action<List<SheetAnnotationLayer>> value2 = (Action<List<SheetAnnotationLayer>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref apbTCR1cmc6, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<SheetAnnotationLayer>? DimTextEditRequested
	{
		[CompilerGenerated]
		add
		{
			Action<SheetAnnotationLayer> action = WMZTCJ79Z7C;
			Action<SheetAnnotationLayer> action2;
			do
			{
				action2 = action;
				Action<SheetAnnotationLayer> value2 = (Action<SheetAnnotationLayer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref WMZTCJ79Z7C, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<SheetAnnotationLayer> action = WMZTCJ79Z7C;
			Action<SheetAnnotationLayer> action2;
			do
			{
				action2 = action;
				Action<SheetAnnotationLayer> value2 = (Action<SheetAnnotationLayer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref WMZTCJ79Z7C, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<SheetAnnotationLayer>? TagTextEditRequested
	{
		[CompilerGenerated]
		add
		{
			Action<SheetAnnotationLayer> action = lifTCDSuglv;
			Action<SheetAnnotationLayer> action2;
			do
			{
				action2 = action;
				Action<SheetAnnotationLayer> value2 = (Action<SheetAnnotationLayer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref lifTCDSuglv, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<SheetAnnotationLayer> action = lifTCDSuglv;
			Action<SheetAnnotationLayer> action2;
			do
			{
				action2 = action;
				Action<SheetAnnotationLayer> value2 = (Action<SheetAnnotationLayer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref lifTCDSuglv, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, List<V2[]>, bool, double>? ManualDimsAdded
	{
		[CompilerGenerated]
		add
		{
			Action<int, List<V2[]>, bool, double> action = TBBTCbES80c;
			Action<int, List<V2[]>, bool, double> action2;
			do
			{
				action2 = action;
				Action<int, List<V2[]>, bool, double> value2 = (Action<int, List<V2[]>, bool, double>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref TBBTCbES80c, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, List<V2[]>, bool, double> action = TBBTCbES80c;
			Action<int, List<V2[]>, bool, double> action2;
			do
			{
				action2 = action;
				Action<int, List<V2[]>, bool, double> value2 = (Action<int, List<V2[]>, bool, double>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref TBBTCbES80c, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, bool, double, int, double>? SectionCutAdded
	{
		[CompilerGenerated]
		add
		{
			Action<int, bool, double, int, double> action = EcOTCvRqSNZ;
			Action<int, bool, double, int, double> action2;
			do
			{
				action2 = action;
				Action<int, bool, double, int, double> value2 = (Action<int, bool, double, int, double>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref EcOTCvRqSNZ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, bool, double, int, double> action = EcOTCvRqSNZ;
			Action<int, bool, double, int, double> action2;
			do
			{
				action2 = action;
				Action<int, bool, double, int, double> value2 = (Action<int, bool, double, int, double>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref EcOTCvRqSNZ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, Point, Point, Vector, double>? SectionLine2PtAdded
	{
		[CompilerGenerated]
		add
		{
			Action<int, Point, Point, Vector, double> action = IWrTCBO1cwW;
			Action<int, Point, Point, Vector, double> action2;
			do
			{
				action2 = action;
				Action<int, Point, Point, Vector, double> value2 = (Action<int, Point, Point, Vector, double>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref IWrTCBO1cwW, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, Point, Point, Vector, double> action = IWrTCBO1cwW;
			Action<int, Point, Point, Vector, double> action2;
			do
			{
				action2 = action;
				Action<int, Point, Point, Vector, double> value2 = (Action<int, Point, Point, Vector, double>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref IWrTCBO1cwW, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, bool, V2, double, double>? ManualTagAdded
	{
		[CompilerGenerated]
		add
		{
			Action<int, bool, V2, double, double> action = YGGTCGkMJyN;
			Action<int, bool, V2, double, double> action2;
			do
			{
				action2 = action;
				Action<int, bool, V2, double, double> value2 = (Action<int, bool, V2, double, double>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref YGGTCGkMJyN, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, bool, V2, double, double> action = YGGTCGkMJyN;
			Action<int, bool, V2, double, double> action2;
			do
			{
				action2 = action;
				Action<int, bool, V2, double, double> value2 = (Action<int, bool, V2, double, double>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref YGGTCGkMJyN, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Point, double>? DetailCalloutAdded
	{
		[CompilerGenerated]
		add
		{
			Action<Point, double> action = MY4TCh1HlYn;
			Action<Point, double> action2;
			do
			{
				action2 = action;
				Action<Point, double> value2 = (Action<Point, double>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref MY4TCh1HlYn, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Point, double> action = MY4TCh1HlYn;
			Action<Point, double> action2;
			do
			{
				action2 = action;
				Action<Point, double> value2 = (Action<Point, double>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref MY4TCh1HlYn, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Point>? LevelMarkAdded
	{
		[CompilerGenerated]
		add
		{
			Action<Point> action = DnvTCw9wFkM;
			Action<Point> action2;
			do
			{
				action2 = action;
				Action<Point> value2 = (Action<Point>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref DnvTCw9wFkM, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Point> action = DnvTCw9wFkM;
			Action<Point> action2;
			do
			{
				action2 = action;
				Action<Point> value2 = (Action<Point>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref DnvTCw9wFkM, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Point>? TextNoteAdded
	{
		[CompilerGenerated]
		add
		{
			Action<Point> action = wwVTCQChCic;
			Action<Point> action2;
			do
			{
				action2 = action;
				Action<Point> value2 = (Action<Point>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref wwVTCQChCic, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Point> action = wwVTCQChCic;
			Action<Point> action2;
			do
			{
				action2 = action;
				Action<Point> value2 = (Action<Point>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref wwVTCQChCic, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int>? SelectionChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = ENTTC6OCN2A;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref ENTTC6OCN2A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = ENTTC6OCN2A;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref ENTTC6OCN2A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Point>? ContextRequested
	{
		[CompilerGenerated]
		add
		{
			Action<Point> action = GFmTCrKyW5F;
			Action<Point> action2;
			do
			{
				action2 = action;
				Action<Point> value2 = (Action<Point>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref GFmTCrKyW5F, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Point> action = GFmTCrKyW5F;
			Action<Point> action2;
			do
			{
				action2 = action;
				Action<Point> value2 = (Action<Point>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref GFmTCrKyW5F, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<PartHitRegion?>? HostPartHighlighted
	{
		[CompilerGenerated]
		add
		{
			Action<PartHitRegion> action = RjWTCXXrnwd;
			Action<PartHitRegion> action2;
			do
			{
				action2 = action;
				Action<PartHitRegion> value2 = (Action<PartHitRegion>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref RjWTCXXrnwd, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PartHitRegion> action = RjWTCXXrnwd;
			Action<PartHitRegion> action2;
			do
			{
				action2 = action;
				Action<PartHitRegion> value2 = (Action<PartHitRegion>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref RjWTCXXrnwd, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public DrawingSheetCanvas()
	{
		ClipToBounds = true;
		Focusable = true;
		FocusVisualStyle = null;
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (CtiTCoqgs3i != null)
			{
				Size previousSize = e.PreviousSize;
				if (!(previousSize.Width >= 1.0))
				{
					UHPTLW4mpda();
				}
			}
			InvalidateVisual();
		};
	}

	public void jC5TLyVUq44(DrawingSheetPage? x5AtIPT3SQekUNVf6eF3_1, bool bool_19)
	{
		CtiTCoqgs3i = x5AtIPT3SQekUNVf6eF3_1;
		fUqTCtoa0Op.Clear();
		f65TiVjO6hv = null;
		if (CtiTCoqgs3i != null)
		{
			foreach (SheetAnnotationLayer annotation in CtiTCoqgs3i.Annotations)
			{
				if (J1VTCpCYnLn.Contains(mgETL8cwmNW((string)(object)annotation)))
				{
					fUqTCtoa0Op.Add(annotation);
				}
			}
			if (!string.IsNullOrEmpty(wicTCzg0stp))
			{
				f65TiVjO6hv = CtiTCoqgs3i.Placements.FirstOrDefault((SheetViewPlacement sheetViewPlacement_1) => sheetViewPlacement_1.lfqT36P49bV == wicTCzg0stp);
			}
		}
		J1VTCpCYnLn.Clear();
		foreach (SheetAnnotationLayer item in fUqTCtoa0Op)
		{
			J1VTCpCYnLn.Add(mgETL8cwmNW((string)(object)item));
		}
		btHTL1Hfo4E();
		if (bool_19)
		{
			UHPTLW4mpda();
		}
		InvalidateVisual();
		ENTTC6OCN2A?.Invoke(fUqTCtoa0Op.Count);
	}

	public void swxTLS5MjBf()
	{
		fUqTCtoa0Op.Clear();
		J1VTCpCYnLn.Clear();
		f65TiVjO6hv = null;
		wicTCzg0stp = string.Empty;
		InvalidateVisual();
		ENTTC6OCN2A?.Invoke(0);
	}

	public void UHPTLW4mpda()
	{
		if (CtiTCoqgs3i != null && !(ActualWidth < 10.0) && ActualHeight >= 10.0)
		{
			TvBTCkumVeK = Math.Min((ActualWidth - 40.0) / CtiTCoqgs3i.FrameWidth, (ActualHeight - 40.0) / CtiTCoqgs3i.FrameHeight);
			if (TvBTCkumVeK <= 0.0)
			{
				TvBTCkumVeK = 0.1;
			}
			qbZTCAGdjbq = (ActualWidth - CtiTCoqgs3i.FrameWidth * TvBTCkumVeK) / 2.0;
			BcgTCFmZHdc = (ActualHeight + CtiTCoqgs3i.FrameHeight * TvBTCkumVeK) / 2.0;
			InvalidateVisual();
		}
	}

	private static string mgETL8cwmNW(string string_4)
	{
		return ((SheetAnnotationLayer)(object)string_4).hwDT3L0Xrdm + "|" + ((SheetAnnotationLayer)(object)string_4).Key;
	}

	private Point S(double x, double y)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		return new Point(x * TvBTCkumVeK + qbZTCAGdjbq, (0.0 - y) * TvBTCkumVeK + BcgTCFmZHdc);
	}

	private Point W(Point s)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		return new Point((s.X - qbZTCAGdjbq) / TvBTCkumVeK, (0.0 - (s.Y - BcgTCFmZHdc)) / TvBTCkumVeK);
	}

	private SheetViewPlacement? vMqTL5cyME5(int int_3)
	{
		return CtiTCoqgs3i?.Placements.FirstOrDefault((SheetViewPlacement p) => p.JiVT3QQGQI8 == int_3);
	}

	private SheetViewPlacement? a2eTLu80lTm(Point point_4)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (CtiTCoqgs3i != null)
		{
			SheetViewPlacement result = null;
			double num = double.MaxValue;
			{
				foreach (SheetViewPlacement placement in CtiTCoqgs3i.Placements)
				{
					Rect x5IT3yhYw7K = placement.x5IT3yhYw7K;
					double num2 = Math.Max(0.0, Math.Max(x5IT3yhYw7K.Left - point_4.X, point_4.X - x5IT3yhYw7K.Right));
					double num3 = Math.Max(0.0, Math.Max(x5IT3yhYw7K.Top - point_4.Y, point_4.Y - x5IT3yhYw7K.Bottom));
					double num4 = num2 + num3;
					if (num4 < num)
					{
						num = num4;
						result = placement;
					}
				}
				return result;
			}
		}
		return null;
	}

	private void btHTL1Hfo4E()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		mEDTibB4TdY.Clear();
		if (CtiTCoqgs3i == null)
		{
			return;
		}
		HashSet<string> YdIhmd7hnGV = new HashSet<string>();
		foreach (SceneLine line in CtiTCoqgs3i.Scene.Lines)
		{
			bool flag;
			if (!(line.Layer == "HT_Hatch") && !(line.Layer == "HT_Link") && (!(flag = line.Layer == "HT_grid") || EkpTCEncA04) && (flag || daQTCgl520m || boLTCakNolV))
			{
				if (daQTCgl520m | flag)
				{
					uEmTCjYjPGA(line.X1, line.Y1);
					uEmTCjYjPGA(line.X2, line.Y2);
				}
				if (boLTCakNolV)
				{
					uEmTCjYjPGA(0.5 * (line.X1 + line.X2), 0.5 * (line.Y1 + line.Y2));
				}
			}
		}
		if (daQTCgl520m || boLTCakNolV)
		{
			foreach (ScenePolyline poly in CtiTCoqgs3i.Scene.Polys)
			{
				for (int i = 0; i < poly.gl8sm2foyLO.Count; i++)
				{
					Point val = poly.gl8sm2foyLO[i];
					if (daQTCgl520m)
					{
						uEmTCjYjPGA(val.X, val.Y);
					}
					if (boLTCakNolV && i + 1 < poly.gl8sm2foyLO.Count)
					{
						Point val2 = poly.gl8sm2foyLO[i + 1];
						uEmTCjYjPGA(0.5 * (val.X + val2.X), 0.5 * (val.Y + val2.Y));
					}
				}
			}
		}
		if (!GSnTCKABdT9)
		{
			return;
		}
		foreach (SceneCircle circle in CtiTCoqgs3i.Scene.Circles)
		{
			if (!(circle.Layer == "HT_Link"))
			{
				uEmTCjYjPGA(circle.CX, circle.CY);
			}
		}
		void uEmTCjYjPGA(double double_6, double double_7)
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			string item = Math.Round(double_6, 1).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(double_7, 1).ToString(CultureInfo.InvariantCulture);
			if (YdIhmd7hnGV.Add(item))
			{
				mEDTibB4TdY.Add(new Point(double_6, double_7));
			}
		}
	}

	private Point Fe9TL7RXVOj(Point point_4, out bool bool_19)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Point val = W(point_4);
		double num = 10.0;
		Point result = val;
		bool_19 = false;
		foreach (Point item in mEDTibB4TdY)
		{
			Point current = item;
			Vector val2 = S(current.X, current.Y) - point_4;
			double length = val2.Length;
			if (length < num)
			{
				num = length;
				result = current;
				bool_19 = true;
			}
		}
		return result;
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseWheel(e);
		Point position = e.GetPosition(this);
		Point val = W(position);
		TvBTCkumVeK *= ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		qbZTCAGdjbq = position.X - val.X * TvBTCkumVeK;
		BcgTCFmZHdc = position.Y + val.Y * TvBTCkumVeK;
		InvalidateVisual();
		e.Handled = true;
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Invalid comparison between Unknown and I4
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Invalid comparison between Unknown and I4
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Invalid comparison between Unknown and I4
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Invalid comparison between Unknown and I4
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		Focus();
		Point position = e.GetPosition(this);
		if (CtiTCoqgs3i == null)
		{
			return;
		}
		if (e.ChangedButton != MouseButton.Middle)
		{
			if (e.ChangedButton != MouseButton.Right)
			{
				if (e.ChangedButton != MouseButton.Left)
				{
					return;
				}
				if (rSFTCYSoR3x == DrawEditMode.DeleteAnn)
				{
					Point point_ = W(position);
					SheetAnnotationLayer sheetAnnotationLayer2 = JovTLKb2ggp(point_) ?? LrlTLaHH9bM(position);
					if (sheetAnnotationLayer2 != null)
					{
						bool flag = (Keyboard.Modifiers & (ModifierKeys)1) > 0;
						List<SheetAnnotationLayer> obj = (((sheetAnnotationLayer2.Kind == AnnItemKind.Dim) & flag) ? WJUTLoZfLOI(sheetAnnotationLayer2) : new List<SheetAnnotationLayer> { sheetAnnotationLayer2 });
						apbTCR1cmc6?.Invoke(obj);
						swxTLS5MjBf();
					}
				}
				else if (rSFTCYSoR3x != DrawEditMode.Section2Pt)
				{
					if (rSFTCYSoR3x == DrawEditMode.SectionH || rSFTCYSoR3x == DrawEditMode.SectionV)
					{
						rqiTLzS4VrI(position);
					}
					else if (rSFTCYSoR3x == DrawEditMode.TagWeld || rSFTCYSoR3x == DrawEditMode.TagPlate)
					{
						zgtTLtXgDdS(position);
					}
					else if (rSFTCYSoR3x != DrawEditMode.DetailCircle)
					{
						bool bool_;
						if (rSFTCYSoR3x != DrawEditMode.LevelMark)
						{
							if (rSFTCYSoR3x == DrawEditMode.TextNote)
							{
								Point obj2 = Fe9TL7RXVOj(position, out bool_);
								vpMTLYbBNNv();
								wwVTCQChCic?.Invoke(obj2);
								InvalidateVisual();
								return;
							}
							if (rSFTCYSoR3x != DrawEditMode.Select)
							{
								yTfTCVyc73J(position);
								return;
							}
							Point val = W(position);
							SheetAnnotationLayer sheetAnnotationLayer3 = LrlTLaHH9bM(position);
							if (sheetAnnotationLayer3 != null)
							{
								f65TiVjO6hv = null;
								wicTCzg0stp = string.Empty;
								string item = mgETL8cwmNW((string)(object)sheetAnnotationLayer3);
								if (!J1VTCpCYnLn.Contains(item))
								{
									fUqTCtoa0Op.Clear();
									J1VTCpCYnLn.Clear();
									fUqTCtoa0Op.Add(sheetAnnotationLayer3);
									J1VTCpCYnLn.Add(item);
								}
								F8pTin89jTE = sheetAnnotationLayer3;
								JTRTiHH5F6o = true;
								JCuTieLO687 = position;
								tS3TilDriwh = val;
								CZnTiMiofy8 = val;
								AS9TiiFTiMA = false;
								CaptureMouse();
								ENTTC6OCN2A?.Invoke(fUqTCtoa0Op.Count);
								kp3TLgYXH2X();
								InvalidateVisual();
								return;
							}
							SheetAnnotationLayer sheetAnnotationLayer4 = JovTLKb2ggp(val);
							bool flag2 = (Keyboard.Modifiers & (ModifierKeys)2) > 0;
							bool flag3 = (Keyboard.Modifiers & (ModifierKeys)4) > 0;
							if (e.ClickCount != 2 || sheetAnnotationLayer4 == null)
							{
								if (e.ClickCount != 2 || sheetAnnotationLayer4 != null)
								{
									if (sheetAnnotationLayer4 == null)
									{
										SheetViewPlacement sheetViewPlacement = ((!flag2 && !flag3) ? gXITLkT00dk(val) : null);
										if (sheetViewPlacement == null)
										{
											if (!flag2 && !flag3)
											{
												fUqTCtoa0Op.Clear();
												J1VTCpCYnLn.Clear();
												f65TiVjO6hv = null;
												wicTCzg0stp = string.Empty;
												RjWTCXXrnwd?.Invoke(null);
											}
											MMyTiL9CFsE = true;
										}
										else
										{
											fUqTCtoa0Op.Clear();
											J1VTCpCYnLn.Clear();
											f65TiVjO6hv = sheetViewPlacement;
											wicTCzg0stp = sheetViewPlacement.lfqT36P49bV;
											drYTiUklZIO = true;
											lOATCPj7gf9?.Invoke(sheetViewPlacement.uJWT3XIls78.Name);
											RjWTCXXrnwd?.Invoke(null);
										}
									}
									else
									{
										f65TiVjO6hv = null;
										wicTCzg0stp = string.Empty;
										bool flag4 = (Keyboard.Modifiers & (ModifierKeys)1) > 0;
										List<SheetAnnotationLayer> list = (((sheetAnnotationLayer4.Kind == AnnItemKind.Dim) & flag4) ? WJUTLoZfLOI(sheetAnnotationLayer4) : new List<SheetAnnotationLayer> { sheetAnnotationLayer4 });
										string item2 = mgETL8cwmNW((string)(object)sheetAnnotationLayer4);
										if (!(flag2 | flag3))
										{
											if (!J1VTCpCYnLn.Contains(item2))
											{
												fUqTCtoa0Op.Clear();
												J1VTCpCYnLn.Clear();
												foreach (SheetAnnotationLayer item5 in list)
												{
													string item3 = mgETL8cwmNW((string)(object)item5);
													if (J1VTCpCYnLn.Add(item3))
													{
														fUqTCtoa0Op.Add(item5);
													}
												}
											}
										}
										else
										{
											bool flag5 = J1VTCpCYnLn.Contains(item2);
											foreach (SheetAnnotationLayer item6 in list)
											{
												string item4 = mgETL8cwmNW((string)(object)item6);
												if (!flag5)
												{
													if (J1VTCpCYnLn.Add(item4))
													{
														fUqTCtoa0Op.Add(item6);
													}
												}
												else
												{
													J1VTCpCYnLn.Remove(item4);
													fUqTCtoa0Op.Remove(item6);
												}
											}
										}
										xMHTislkobZ = J1VTCpCYnLn.Contains(item2);
										kp3TLgYXH2X();
									}
									JCuTieLO687 = position;
									tS3TilDriwh = val;
									CZnTiMiofy8 = val;
									AS9TiiFTiMA = false;
									CaptureMouse();
									if (f65TiVjO6hv == null)
									{
										ENTTC6OCN2A?.Invoke(fUqTCtoa0Op.Count);
									}
									InvalidateVisual();
								}
								else
								{
									UHPTLW4mpda();
								}
							}
							else if (sheetAnnotationLayer4.Kind == AnnItemKind.Dim)
							{
								WMZTCJ79Z7C?.Invoke(sheetAnnotationLayer4);
							}
							else
							{
								lifTCDSuglv?.Invoke(sheetAnnotationLayer4);
							}
						}
						else
						{
							Point obj3 = Fe9TL7RXVOj(position, out bool_);
							vpMTLYbBNNv();
							DnvTCw9wFkM?.Invoke(obj3);
							InvalidateVisual();
						}
					}
					else
					{
						HSYTLpLYiCx(position);
					}
				}
				else
				{
					EAsTLdZxc4w(position);
				}
			}
			else if (rSFTCYSoR3x == DrawEditMode.Select)
			{
				Point point_2 = W(position);
				SheetAnnotationLayer sheetAnnotationLayer5 = JovTLKb2ggp(point_2);
				if (sheetAnnotationLayer5 != null && !J1VTCpCYnLn.Contains(mgETL8cwmNW((string)(object)sheetAnnotationLayer5)))
				{
					fUqTCtoa0Op.Clear();
					J1VTCpCYnLn.Clear();
					fUqTCtoa0Op.Add(sheetAnnotationLayer5);
					J1VTCpCYnLn.Add(mgETL8cwmNW((string)(object)sheetAnnotationLayer5));
					ENTTC6OCN2A?.Invoke(fUqTCtoa0Op.Count);
					kp3TLgYXH2X();
					InvalidateVisual();
				}
				GFmTCrKyW5F?.Invoke(position);
			}
			else
			{
				rSFTCYSoR3x = DrawEditMode.Select;
				vpMTLYbBNNv();
				Cursor = Cursors.Arrow;
				InvalidateVisual();
			}
		}
		else if (e.ClickCount != 2)
		{
			fJkTiCAuj2Z = true;
			rm3Ti9PDOqG = position;
			dVDTixWpOaX = qbZTCAGdjbq;
			gyaTimpIhla = BcgTCFmZHdc;
			CaptureMouse();
		}
		else
		{
			UHPTLW4mpda();
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		Point position = e.GetPosition(this);
		if (!fJkTiCAuj2Z)
		{
			if (rSFTCYSoR3x == DrawEditMode.Select)
			{
				Vector val;
				if (!JTRTiHH5F6o)
				{
					if (xMHTislkobZ || drYTiUklZIO || MMyTiL9CFsE)
					{
						CZnTiMiofy8 = W(position);
						val = position - JCuTieLO687;
						if (!(val.Length <= 3.0))
						{
							AS9TiiFTiMA = true;
						}
						InvalidateVisual();
					}
				}
				else
				{
					CZnTiMiofy8 = Fe9TL7RXVOj(position, out var bool_);
					ELATivh4Q6U = (bool_ ? new System.Windows.Point?(CZnTiMiofy8) : ((System.Windows.Point?)null));
					val = position - JCuTieLO687;
					if (val.Length > 2.0)
					{
						AS9TiiFTiMA = true;
					}
					InvalidateVisual();
				}
			}
			else
			{
				CZnTiMiofy8 = Fe9TL7RXVOj(position, out var bool_2);
				ELATivh4Q6U = (bool_2 ? new System.Windows.Point?(CZnTiMiofy8) : ((System.Windows.Point?)null));
				InvalidateVisual();
			}
		}
		else
		{
			qbZTCAGdjbq = dVDTixWpOaX + position.X - rm3Ti9PDOqG.X;
			BcgTCFmZHdc = gyaTimpIhla + position.Y - rm3Ti9PDOqG.Y;
			InvalidateVisual();
		}
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseUp(e);
		Rect val;
		object obj;
		if (!fJkTiCAuj2Z || e.ChangedButton != MouseButton.Middle)
		{
			if (e.ChangedButton != MouseButton.Left)
			{
				return;
			}
			ReleaseMouseCapture();
			if (!JTRTiHH5F6o || !AS9TiiFTiMA || F8pTin89jTE == null)
			{
				if (xMHTislkobZ && AS9TiiFTiMA)
				{
					double dx = CZnTiMiofy8.X - tS3TilDriwh.X;
					double dy = CZnTiMiofy8.Y - tS3TilDriwh.Y;
					List<SheetAnnotationLayer> list = new List<SheetAnnotationLayer>(fUqTCtoa0Op);
					if (list.Count == 1 && list[0].Kind == AnnItemKind.Dim && (Keyboard.Modifiers & (ModifierKeys)1) == (ModifierKeys)0)
					{
						list = WJUTLoZfLOI(list[0]);
					}
					z3hTLA2dxOQ(((IEnumerable<SheetAnnotationLayer>)list).ToDictionary((Func<SheetAnnotationLayer, SheetAnnotationLayer>)((SheetAnnotationLayer a) => a), (Func<SheetAnnotationLayer, Vector>)((SheetAnnotationLayer a) =>
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						return new Vector(dx, dy);
					})));
				}
				else if (!drYTiUklZIO || !AS9TiiFTiMA || f65TiVjO6hv == null)
				{
					if (MMyTiL9CFsE && AS9TiiFTiMA)
					{
						val = new Rect(tS3TilDriwh, CZnTiMiofy8);
						DrawingSheetPage? ctiTCoqgs3i = CtiTCoqgs3i;
						if (ctiTCoqgs3i == null)
						{
							obj = null;
						}
						else
						{
							obj = ctiTCoqgs3i.Annotations;
							if (obj != null)
							{
								goto IL_00e5;
							}
						}
						obj = new List<SheetAnnotationLayer>();
						goto IL_00e5;
					}
				}
				else
				{
					double num = CZnTiMiofy8.X - tS3TilDriwh.X;
					double num2 = CZnTiMiofy8.Y - tS3TilDriwh.Y;
					double num3 = Math.Max(1.0, F);
					l0CTCZsJ6kw?.Invoke(new BlockMoveInfo
					{
						nlPTLrSGHvD = f65TiVjO6hv.lfqT36P49bV,
						lBXTLXhf6cA = f65TiVjO6hv.uJWT3XIls78.Name,
						dt1TL0eOrTP = num / num3,
						P9BTL25vV9d = num2 / num3
					});
				}
			}
			else
			{
				double num4 = Math.Max(1.0, F);
				xKrTCTHYh0Q?.Invoke(new TagAnchorMove
				{
					m9MTLPyAsPi = F8pTin89jTE.hwDT3L0Xrdm,
					Key = F8pTin89jTE.Key,
					erATLRAhP5j = (CZnTiMiofy8.X - F8pTin89jTE.wwwT3eEkH4L) / num4,
					uAETLJQ9YoG = (CZnTiMiofy8.Y - F8pTin89jTE.i9pT3lnsOQE) / num4,
					tb8TLDfiFJy = (F8pTin89jTE.Box.Left - F8pTin89jTE.wwwT3eEkH4L) / num4,
					IUSTLbZI8vh = (F8pTin89jTE.Box.Top - F8pTin89jTE.i9pT3lnsOQE) / num4
				});
			}
			goto IL_0031;
		}
		fJkTiCAuj2Z = false;
		ReleaseMouseCapture();
		return;
		IL_0031:
		MMyTiL9CFsE = false;
		drYTiUklZIO = false;
		JTRTiHH5F6o = false;
		xMHTislkobZ = false;
		F8pTin89jTE = null;
		ELATivh4Q6U = null;
		InvalidateVisual();
		return;
		IL_00e5:
		foreach (SheetAnnotationLayer item in (List<SheetAnnotationLayer>)obj)
		{
			if (val.IntersectsWith(item.Box) && J1VTCpCYnLn.Add(mgETL8cwmNW((string)(object)item)))
			{
				fUqTCtoa0Op.Add(item);
			}
		}
		ENTTC6OCN2A?.Invoke(fUqTCtoa0Op.Count);
		kp3TLgYXH2X();
		goto IL_0031;
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if ((int)e.Key != 13)
		{
			if (((int)e.Key != 32 && (int)e.Key != 2) || fUqTCtoa0Op.Count <= 0)
			{
				if ((int)e.Key == 6 && rSFTCYSoR3x != DrawEditMode.Select)
				{
					vpMTLYbBNNv();
					InvalidateVisual();
					e.Handled = true;
				}
			}
			else
			{
				List<SheetAnnotationLayer> obj = new List<SheetAnnotationLayer>(fUqTCtoa0Op);
				swxTLS5MjBf();
				apbTCR1cmc6?.Invoke(obj);
				e.Handled = true;
			}
		}
		else
		{
			if (rSFTCYSoR3x != DrawEditMode.Select && (iB8TiNUMmWD.Count > 0 || mgoTi3lTHIA.HasValue || XwjTiZ7Q9Dk.HasValue))
			{
				vpMTLYbBNNv();
			}
			else if (rSFTCYSoR3x != DrawEditMode.DeleteAnn)
			{
				swxTLS5MjBf();
			}
			else
			{
				Mode = DrawEditMode.Select;
			}
			InvalidateVisual();
			e.Handled = true;
		}
	}

	public List<SheetAnnotationLayer> YTtTLOF712b()
	{
		List<SheetAnnotationLayer> list = new List<SheetAnnotationLayer>();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (SheetAnnotationLayer item in fUqTCtoa0Op)
		{
			foreach (SheetAnnotationLayer item2 in WJUTLoZfLOI(item))
			{
				if (hashSet.Add(mgETL8cwmNW((string)(object)item2)))
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public PartHitRegion? TNdTLqMN0lZ(SheetAnnotationLayer? sheetAnnotationLayer_1)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (CtiTCoqgs3i == null || sheetAnnotationLayer_1 == null || sheetAnnotationLayer_1.Kind == AnnItemKind.Dim)
		{
			return null;
		}
		if (!string.IsNullOrWhiteSpace(sheetAnnotationLayer_1.EydT3CBATNP))
		{
			PartHitRegion partHitRegion2 = CtiTCoqgs3i.PartHits.FirstOrDefault((PartHitRegion ph) => string.Equals(ph.mKbT3Jxyt5U, sheetAnnotationLayer_1.EydT3CBATNP, StringComparison.OrdinalIgnoreCase));
			if (partHitRegion2 != null)
			{
				return partHitRegion2;
			}
		}
		PartHitRegion partHitRegion3 = au5TLEHTk4l(new Point(sheetAnnotationLayer_1.funT3Mrd7wt, sheetAnnotationLayer_1.jSgT39QiJI4), 24.0) ?? au5TLEHTk4l(new Point(sheetAnnotationLayer_1.wwwT3eEkH4L, sheetAnnotationLayer_1.i9pT3lnsOQE), 24.0);
		if (partHitRegion3 != null && string.IsNullOrWhiteSpace(sheetAnnotationLayer_1.EydT3CBATNP))
		{
			sheetAnnotationLayer_1.EydT3CBATNP = partHitRegion3.mKbT3Jxyt5U;
		}
		return partHitRegion3;
	}

	private void kp3TLgYXH2X()
	{
		SheetAnnotationLayer xeKx1QT3sUQZt8sRsePg_ = fUqTCtoa0Op.FirstOrDefault((SheetAnnotationLayer a) => a.Kind != AnnItemKind.Dim);
		RjWTCXXrnwd?.Invoke(TNdTLqMN0lZ(xeKx1QT3sUQZt8sRsePg_));
	}

	private SheetAnnotationLayer? LrlTLaHH9bM(Point point_4)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		if (CtiTCoqgs3i == null)
		{
			return null;
		}
		SheetAnnotationLayer sheetAnnotationLayer2 = null;
		double num = 8.5;
		Vector val;
		foreach (SheetAnnotationLayer item in fUqTCtoa0Op)
		{
			if (item.Kind != AnnItemKind.Dim)
			{
				val = S(item.funT3Mrd7wt, item.jSgT39QiJI4) - point_4;
				double length = val.Length;
				if (length < num)
				{
					num = length;
					sheetAnnotationLayer2 = item;
				}
			}
		}
		if (sheetAnnotationLayer2 == null)
		{
			for (int num2 = CtiTCoqgs3i.Annotations.Count - 1; num2 >= 0; num2--)
			{
				SheetAnnotationLayer sheetAnnotationLayer3 = CtiTCoqgs3i.Annotations[num2];
				if (sheetAnnotationLayer3.Kind != AnnItemKind.Dim)
				{
					val = S(sheetAnnotationLayer3.funT3Mrd7wt, sheetAnnotationLayer3.jSgT39QiJI4) - point_4;
					double length2 = val.Length;
					if (length2 < 7.0)
					{
						num = length2;
						sheetAnnotationLayer2 = sheetAnnotationLayer3;
						break;
					}
				}
			}
			return sheetAnnotationLayer2;
		}
		return sheetAnnotationLayer2;
	}

	private SheetAnnotationLayer? JovTLKb2ggp(Point point_4)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (CtiTCoqgs3i != null)
		{
			double num = 4.0 / TvBTCkumVeK;
			int num2 = CtiTCoqgs3i.Annotations.Count - 1;
			SheetAnnotationLayer sheetAnnotationLayer2;
			while (true)
			{
				if (num2 >= 0)
				{
					sheetAnnotationLayer2 = CtiTCoqgs3i.Annotations[num2];
					Rect box = sheetAnnotationLayer2.Box;
					box.Inflate(num, num);
					if (box.Contains(point_4))
					{
						break;
					}
					num2--;
					continue;
				}
				return null;
			}
			return sheetAnnotationLayer2;
		}
		return null;
	}

	public PartHitRegion? au5TLEHTk4l(Point point_4, double double_6 = 10.0)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (CtiTCoqgs3i == null || CtiTCoqgs3i.PartHits.Count == 0)
		{
			return null;
		}
		double num = double_6 / Math.Max(TvBTCkumVeK, 0.0001);
		PartHitRegion result = null;
		foreach (PartHitRegion partHit in CtiTCoqgs3i.PartHits)
		{
			double num2 = WgQTL4mub5e(point_4, new Point(partHit.X1, partHit.Y1), new Point(partHit.X2, partHit.Y2));
			if (num2 <= num)
			{
				num = num2;
				result = partHit;
			}
		}
		return result;
	}

	private static double WgQTL4mub5e(Point point_4, Point point_5, Point point_6)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		double num = point_6.X - point_5.X;
		double num2 = point_6.Y - point_5.Y;
		double num3 = num * num + num2 * num2;
		Vector val2;
		if (num3 >= 1E-09)
		{
			double num4 = ((point_4.X - point_5.X) * num + (point_4.Y - point_5.Y) * num2) / num3;
			if (num4 >= 0.0)
			{
				if (!(num4 <= 1.0))
				{
					num4 = 1.0;
				}
			}
			else
			{
				num4 = 0.0;
			}
			Point val = new Point(point_5.X + num4 * num, point_5.Y + num4 * num2);
			val2 = point_4 - val;
			return val2.Length;
		}
		val2 = point_4 - point_5;
		return val2.Length;
	}

	private List<SheetAnnotationLayer> WJUTLoZfLOI(SheetAnnotationLayer sheetAnnotationLayer_1)
	{
		List<SheetAnnotationLayer> list = new List<SheetAnnotationLayer>();
		if (CtiTCoqgs3i == null || sheetAnnotationLayer_1.Kind != AnnItemKind.Dim || sheetAnnotationLayer_1.Dim == null)
		{
			list.Add(sheetAnnotationLayer_1);
			return list;
		}
		double num = 1.5 * F;
		foreach (SheetAnnotationLayer annotation in CtiTCoqgs3i.Annotations)
		{
			if (annotation.Kind == AnnItemKind.Dim && annotation.Dim != null && annotation.hwDT3L0Xrdm == sheetAnnotationLayer_1.hwDT3L0Xrdm && annotation.Horizontal == sheetAnnotationLayer_1.Horizontal && annotation.mI5T3xeVVPP == sheetAnnotationLayer_1.mI5T3xeVVPP && Math.Abs(annotation.Dim.N0AsmoeEyRh - sheetAnnotationLayer_1.Dim.N0AsmoeEyRh) <= num)
			{
				list.Add(annotation);
			}
		}
		if (list.Count == 0)
		{
			list.Add(sheetAnnotationLayer_1);
		}
		return list;
	}

	private SheetViewPlacement? gXITLkT00dk(Point point_4)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (CtiTCoqgs3i != null)
		{
			SheetViewPlacement result = null;
			double num = double.MaxValue;
			{
				foreach (SheetViewPlacement placement in CtiTCoqgs3i.Placements)
				{
					if (!string.IsNullOrEmpty(placement.lfqT36P49bV) && !placement.x5IT3yhYw7K.IsEmpty && placement.x5IT3yhYw7K.Contains(point_4))
					{
						double num2 = placement.x5IT3yhYw7K.Width * placement.x5IT3yhYw7K.Height;
						if (num2 < num)
						{
							num = num2;
							result = placement;
						}
					}
				}
				return result;
			}
		}
		return null;
	}

	private void z3hTLA2dxOQ(Dictionary<SheetAnnotationLayer, Vector> dictionary_0)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		double f = F;
		List<TagMoveOffset> list = new List<TagMoveOffset>();
		List<DimMoveOffset> list2 = new List<DimMoveOffset>();
		foreach (KeyValuePair<SheetAnnotationLayer, Vector> item in dictionary_0)
		{
			SheetAnnotationLayer key = item.Key;
			Vector value = item.Value;
			if (key.Kind != AnnItemKind.Dim)
			{
				list.Add(new TagMoveOffset
				{
					GBpTLTyVRYy = key.hwDT3L0Xrdm,
					Key = key.Key,
					Dx = (key.Box.Left + value.X - key.wwwT3eEkH4L) / f,
					Dy = (key.Box.Top + value.Y - key.i9pT3lnsOQE) / f
				});
				continue;
			}
			SheetViewPlacement sheetViewPlacement = vMqTL5cyME5(key.hwDT3L0Xrdm);
			if (sheetViewPlacement != null && key.Dim != null)
			{
				double pQLTLwBpk8n;
				if (key.mI5T3xeVVPP || key.Dim.Orientation == "A")
				{
					double num = key.Dim.X2 - key.Dim.X1;
					double num2 = key.Dim.Y2 - key.Dim.Y1;
					double num3 = Math.Sqrt(num * num + num2 * num2);
					double num4 = ((num3 <= 1E-06) ? 0.0 : ((0.0 - num2) / num3));
					double num5 = ((num3 <= 1E-06) ? 1.0 : (num / num3));
					pQLTLwBpk8n = (key.Dim.N0AsmoeEyRh + value.X * num4 + value.Y * num5) / Math.Max(sheetViewPlacement.K, 1E-06);
				}
				else
				{
					pQLTLwBpk8n = ((!key.Horizontal) ? sheetViewPlacement.w1iT3Gwhghr(key.Dim.N0AsmoeEyRh + value.X, 0.0).X : sheetViewPlacement.w1iT3Gwhghr(0.0, key.Dim.N0AsmoeEyRh + value.Y).Y);
				}
				list2.Add(new DimMoveOffset
				{
					WjYTLGbgY1n = key.hwDT3L0Xrdm,
					Key = key.Key,
					tObTLhMaDQI = key.jHJT3ifqYgH,
					pQLTLwBpk8n = pQLTLwBpk8n
				});
			}
		}
		if (list.Count > 0)
		{
			ib5TCcu1U41?.Invoke(list);
		}
		if (list2.Count > 0)
		{
			k8CTC34RPlg?.Invoke(list2);
		}
	}

	public void YFsTLFUR06R(string string_4)
	{
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		if (fUqTCtoa0Op.Count < 2)
		{
			return;
		}
		Dictionary<SheetAnnotationLayer, Vector> dictionary = new Dictionary<SheetAnnotationLayer, Vector>();
		List<SheetAnnotationLayer> list = fUqTCtoa0Op.Where((SheetAnnotationLayer a) => a.Kind != AnnItemKind.Dim).ToList();
		List<SheetAnnotationLayer> list2 = fUqTCtoa0Op.Where((SheetAnnotationLayer a) => a.Kind == AnnItemKind.Dim && a.Horizontal && a.Dim != null).ToList();
		List<SheetAnnotationLayer> list3 = fUqTCtoa0Op.Where((SheetAnnotationLayer a) => a.Kind == AnnItemKind.Dim && !a.Horizontal && a.Dim != null).ToList();
		if (list.Count >= 2)
		{
			Rect box = list[0].Box;
			switch (string_4)
			{
			case "left":
				foreach (SheetAnnotationLayer item in list)
				{
					dictionary[item] = new Vector(list.Min((SheetAnnotationLayer x) => x.Box.Left) - item.Box.Left, 0.0);
				}
				break;
			case "row":
				foreach (SheetAnnotationLayer item2 in list)
				{
					dictionary[item2] = new Vector(0.0, box.Top - item2.Box.Top);
				}
				break;
			case "right":
				foreach (SheetAnnotationLayer item3 in list)
				{
					dictionary[item3] = new Vector(list.Max((SheetAnnotationLayer x) => x.Box.Right) - item3.Box.Right, 0.0);
				}
				break;
			case "distribute":
			{
				double num = list.Max((SheetAnnotationLayer x) => x.Box.Left) - list.Min((SheetAnnotationLayer x) => x.Box.Left);
				bool flag;
				List<SheetAnnotationLayer> list4 = ((!(flag = list.Max((SheetAnnotationLayer x) => x.Box.Top) - list.Min((SheetAnnotationLayer x) => x.Box.Top) >= num)) ? list.OrderBy((SheetAnnotationLayer x) => x.Box.Left).ToList() : list.OrderBy((SheetAnnotationLayer x) => x.Box.Top).ToList());
				double num2 = ((!flag) ? list4[0].Box.Left : list4[0].Box.Top);
				double num3 = (flag ? list4[list4.Count - 1].Box.Top : list4[list4.Count - 1].Box.Left);
				for (int num4 = 0; num4 < list4.Count; num4++)
				{
					double num5 = num2 + (num3 - num2) * (double)num4 / (double)(list4.Count - 1);
					dictionary[list4[num4]] = ((!flag) ? new Vector(num5 - list4[num4].Box.Left, 0.0) : new Vector(0.0, num5 - list4[num4].Box.Top));
				}
				break;
			}
			case "column":
				foreach (SheetAnnotationLayer item4 in list)
				{
					dictionary[item4] = new Vector(box.Left - item4.Box.Left, 0.0);
				}
				break;
			}
		}
		switch (string_4)
		{
		case "row":
		case "left":
		case "right":
		{
			if (list2.Count < 2)
			{
				break;
			}
			double n0AsmoeEyRh = list2[0].Dim.N0AsmoeEyRh;
			foreach (SheetAnnotationLayer item5 in list2)
			{
				dictionary[item5] = new Vector(0.0, n0AsmoeEyRh - item5.Dim.N0AsmoeEyRh);
			}
			break;
		}
		}
		switch (string_4)
		{
		case "column":
		case "left":
		case "right":
		{
			if (list3.Count < 2)
			{
				break;
			}
			double n0AsmoeEyRh2 = list3[0].Dim.N0AsmoeEyRh;
			foreach (SheetAnnotationLayer item6 in list3)
			{
				dictionary[item6] = new Vector(n0AsmoeEyRh2 - item6.Dim.N0AsmoeEyRh, 0.0);
			}
			break;
		}
		}
		if (dictionary.Count > 0)
		{
			z3hTLA2dxOQ(dictionary);
		}
	}

	private void vpMTLYbBNNv()
	{
		iB8TiNUMmWD.Clear();
		uqYTicYxlB3 = null;
		M6CTija2qHE = -1;
		K8ZTiTjZ8er = -1;
		mgoTi3lTHIA = null;
		XwjTiZ7Q9Dk = null;
		nkaTiPd96Ef = null;
		FjbTiRfVpJF = -1;
		FKmTiJDY90u = null;
		kfRTiDWVC0c = null;
		N6ITC4Xx2FL = null;
	}

	private void EAsTLdZxc4w(Point point_4)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		Point val = Fe9TL7RXVOj(point_4, out var _);
		if (XwjTiZ7Q9Dk.HasValue)
		{
			if (!nkaTiPd96Ef.HasValue)
			{
				Point value = XwjTiZ7Q9Dk.Value;
				Vector val2 = val - value;
				if (!(val2.Length >= 2.0 * F))
				{
					return;
				}
				if ((Keyboard.Modifiers & (ModifierKeys)4) <= 0)
				{
					double num = Math.Abs(Math.Atan2(val2.Y, val2.X) * 180.0 / Math.PI);
					if (!(num >= 8.0) || !(num <= 172.0))
					{
						val = new Point(val.X, value.Y);
					}
					else if (Math.Abs(num - 90.0) < 8.0)
					{
						val = new Point(value.X, val.Y);
					}
				}
				nkaTiPd96Ef = val;
				InvalidateVisual();
				return;
			}
			Point value2 = XwjTiZ7Q9Dk.Value;
			Point value3 = nkaTiPd96Ef.Value;
			Vector val3 = value3 - value2;
			double length = val3.Length;
			Vector val4 = (Vector)((!(length <= 1E-06)) ? (val3 / length) : new Vector(1.0, 0.0));
			Vector val5 = new Vector(0.0 - val4.Y, val4.X);
			double num2 = Vector.Multiply(val - value2, val5);
			Vector arg = ((num2 < 0.0) ? (-val5) : val5);
			SheetViewPlacement sheetViewPlacement = vMqTL5cyME5(K8ZTiTjZ8er) ?? CtiTCoqgs3i?.Placements.FirstOrDefault((SheetViewPlacement p) => !p.lBET3rWG4Ne);
			double num3 = ((sheetViewPlacement == null || sheetViewPlacement.K <= 1E-06) ? 1.0 : sheetViewPlacement.K);
			double num4 = Math.Round(Math.Abs(num2) / num3);
			if (num4 < 5.0)
			{
				num4 = 0.0;
			}
			int arg2 = ((K8ZTiTjZ8er >= 0) ? K8ZTiTjZ8er : 0);
			vpMTLYbBNNv();
			IWrTCBO1cwW?.Invoke(arg2, value2, value3, arg, num4);
			InvalidateVisual();
		}
		else
		{
			K8ZTiTjZ8er = (a2eTLu80lTm(val) ?? CtiTCoqgs3i?.Placements.FirstOrDefault((SheetViewPlacement p) => !p.lBET3rWG4Ne))?.JiVT3QQGQI8 ?? 0;
			XwjTiZ7Q9Dk = val;
			InvalidateVisual();
		}
	}

	private void HSYTLpLYiCx(Point point_4)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Point val = Fe9TL7RXVOj(point_4, out var _);
		if (!N6ITC4Xx2FL.HasValue)
		{
			N6ITC4Xx2FL = val;
			InvalidateVisual();
			return;
		}
		double val2 = 4.0 * F;
		Vector val3 = val - N6ITC4Xx2FL.Value;
		double arg = Math.Max(val2, val3.Length);
		Point value = N6ITC4Xx2FL.Value;
		vpMTLYbBNNv();
		MY4TCh1HlYn?.Invoke(value, arg);
		InvalidateVisual();
	}

	private void zgtTLtXgDdS(Point point_4)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		Point val = Fe9TL7RXVOj(point_4, out var _);
		bool arg = rSFTCYSoR3x == DrawEditMode.TagWeld;
		if (!FKmTiJDY90u.HasValue || !kfRTiDWVC0c.HasValue)
		{
			SheetViewPlacement sheetViewPlacement = a2eTLu80lTm(val) ?? CtiTCoqgs3i?.Placements.FirstOrDefault((SheetViewPlacement p) => !p.lBET3rWG4Ne);
			if (sheetViewPlacement != null && !sheetViewPlacement.lBET3rWG4Ne)
			{
				LastTaggedPart = au5TLEHTk4l(val, 14.0);
				FjbTiRfVpJF = sheetViewPlacement.JiVT3QQGQI8;
				FKmTiJDY90u = val;
				kfRTiDWVC0c = sheetViewPlacement.w1iT3Gwhghr(val.X, val.Y);
				InvalidateVisual();
			}
			return;
		}
		SheetViewPlacement sheetViewPlacement2 = vMqTL5cyME5(FjbTiRfVpJF) ?? CtiTCoqgs3i?.Placements.FirstOrDefault((SheetViewPlacement p) => !p.lBET3rWG4Ne);
		if (sheetViewPlacement2 == null)
		{
			vpMTLYbBNNv();
			return;
		}
		double x = CZnTiMiofy8.X;
		Point value = FKmTiJDY90u.Value;
		double num = (x - value.X) / F;
		double y = CZnTiMiofy8.Y;
		value = FKmTiJDY90u.Value;
		double num2 = (y - value.Y) / F;
		if (Math.Abs(num) < 1.5 && !(Math.Abs(num2) >= 1.5))
		{
			num = 10.0;
			num2 = 8.0;
		}
		V2 value2 = kfRTiDWVC0c.Value;
		int jiVT3QQGQI = sheetViewPlacement2.JiVT3QQGQI8;
		vpMTLYbBNNv();
		YGGTCGkMJyN?.Invoke(jiVT3QQGQI, arg, value2, num, num2);
		InvalidateVisual();
	}

	private void rqiTLzS4VrI(Point point_4)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		Point point_5 = Fe9TL7RXVOj(point_4, out var _);
		bool flag = rSFTCYSoR3x == DrawEditMode.SectionH;
		if (mgoTi3lTHIA.HasValue)
		{
			SheetViewPlacement sheetViewPlacement = vMqTL5cyME5(K8ZTiTjZ8er);
			if (sheetViewPlacement == null)
			{
				vpMTLYbBNNv();
				return;
			}
			V2 v = sheetViewPlacement.w1iT3Gwhghr(point_5.X, point_5.Y);
			double num = (flag ? v.Y : v.X) - mgoTi3lTHIA.Value;
			int arg = ((!(num < 0.0)) ? 1 : (-1));
			double num2 = Math.Round(Math.Abs(num));
			if (num2 < 5.0)
			{
				num2 = 0.0;
			}
			double arg2 = Math.Round(mgoTi3lTHIA.Value, 1);
			vpMTLYbBNNv();
			EcOTCvRqSNZ?.Invoke(sheetViewPlacement.JiVT3QQGQI8, flag, arg2, arg, num2);
			InvalidateVisual();
		}
		else
		{
			SheetViewPlacement sheetViewPlacement2 = a2eTLu80lTm(point_5);
			if (sheetViewPlacement2 != null && !sheetViewPlacement2.lBET3rWG4Ne && sheetViewPlacement2.uJWT3XIls78.CanSection)
			{
				K8ZTiTjZ8er = sheetViewPlacement2.JiVT3QQGQI8;
				V2 v2 = sheetViewPlacement2.w1iT3Gwhghr(point_5.X, point_5.Y);
				mgoTi3lTHIA = (flag ? v2.Y : v2.X);
				InvalidateVisual();
			}
		}
	}

	private void yTfTCVyc73J(Point point_4)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Point point_5 = Fe9TL7RXVOj(point_4, out var _);
		bool flag = rSFTCYSoR3x == DrawEditMode.DimH;
		bool flag2 = rSFTCYSoR3x == DrawEditMode.DimAligned;
		if (iB8TiNUMmWD.Count == 0)
		{
			SheetViewPlacement sheetViewPlacement = a2eTLu80lTm(point_5) ?? CtiTCoqgs3i?.Placements.FirstOrDefault((SheetViewPlacement p) => !p.lBET3rWG4Ne);
			if (sheetViewPlacement != null)
			{
				M6CTija2qHE = sheetViewPlacement.JiVT3QQGQI8;
				iB8TiNUMmWD.Add(sheetViewPlacement.w1iT3Gwhghr(point_5.X, point_5.Y));
				InvalidateVisual();
			}
			return;
		}
		SheetViewPlacement sheetViewPlacement2 = vMqTL5cyME5(M6CTija2qHE) ?? CtiTCoqgs3i?.Placements.FirstOrDefault((SheetViewPlacement p) => !p.lBET3rWG4Ne);
		if (sheetViewPlacement2 == null)
		{
			vpMTLYbBNNv();
			return;
		}
		V2 v = sheetViewPlacement2.w1iT3Gwhghr(point_5.X, point_5.Y);
		if (iB8TiNUMmWD.Count != 1 || uqYTicYxlB3.HasValue)
		{
			if (!uqYTicYxlB3.HasValue)
			{
				if (flag2)
				{
					V2 v2 = iB8TiNUMmWD[1] - iB8TiNUMmWD[0];
					double length = v2.Length;
					V2 b = ((length <= 1E-06) ? new V2(0.0, 1.0) : new V2((0.0 - v2.Y) / length, v2.X / length));
					uqYTicYxlB3 = V2.Dot(v - iB8TiNUMmWD[0], b);
				}
				else
				{
					uqYTicYxlB3 = ((!flag) ? v.X : v.Y);
				}
				List<V2[]> list = new List<V2[]>();
				list.Add(new V2[2]
				{
					iB8TiNUMmWD[0],
					iB8TiNUMmWD[1]
				});
				List<V2[]> arg = list;
				TBBTCbES80c?.Invoke(M6CTija2qHE, arg, flag, uqYTicYxlB3.Value);
			}
			else
			{
				V2 v3 = iB8TiNUMmWD[iB8TiNUMmWD.Count - 1];
				iB8TiNUMmWD.Add(v);
				TBBTCbES80c?.Invoke(M6CTija2qHE, new List<V2[]> { new V2[2] { v3, v } }, flag, uqYTicYxlB3.Value);
			}
		}
		else
		{
			iB8TiNUMmWD.Add(v);
			InvalidateVisual();
		}
	}

	private static Pen DWQTCn01F69(Color color_0, double double_6, bool bool_19 = false, bool bool_20 = false)
	{
		Pen pen = new Pen(new SolidColorBrush(color_0), double_6);
		if (bool_19)
		{
			pen.DashStyle = new DashStyle(new double[2] { 5.0, 3.0 }, 0.0);
		}
		if (bool_20)
		{
			pen.DashStyle = new DashStyle(new double[4] { 10.0, 3.0, 2.0, 3.0 }, 0.0);
		}
		((Freezable)pen).Freeze();
		return pen;
	}

	private static Brush zA8TCs3DAv4(Color color_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	private static Pen clNTCHSGngi(string string_4)
	{
		string text = (string_4 ?? string.Empty).ToLowerInvariant();
		if (text.Contains("khuat"))
		{
			return cBsTiG0y0kN;
		}
		if (!text.Contains("hatch"))
		{
			if (!text.Contains("grid"))
			{
				if (text.Contains("manh"))
				{
					return QETTihdE003;
				}
				if (text.Contains("dim"))
				{
					return jqPTi6lhYT2;
				}
				if (text.Contains("link"))
				{
					return TQKTirLJMjF;
				}
				return mZpTiB8hNR7;
			}
			return eXhTiQiReOh;
		}
		return ILyTiwAsoWO;
	}

	private bool HN2TCUGMaII(string? string_4)
	{
		string text = (string_4 ?? string.Empty).ToLowerInvariant();
		if (text.Contains("khuat"))
		{
			return eKkTC2l4Dyb;
		}
		if (!text.Contains("hatch"))
		{
			if (!text.Contains("grid"))
			{
				if (text.Contains("dim"))
				{
					return MSFTCyyZikj;
				}
				if (!text.Contains("link"))
				{
					return K3lTC0BPKAe;
				}
				return epoTCSEaWso;
			}
			return oAqTCfxrvf8;
		}
		return jhLTCIKjmbo;
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0981: Unknown result type (might be due to invalid IL or missing references)
		//IL_0986: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a89: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e64: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cad: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d16: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_090c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		Brush brush = (TryFindResource("InputBgBrush") as Brush) ?? Brushes.Black;
		dc.DrawRectangle(brush, null, new Rect(0.0, 0.0, ActualWidth, ActualHeight));
		if (CtiTCoqgs3i == null)
		{
			return;
		}
		dc.DrawRectangle(LEFTi5Vtkxm, u5ZTiX2Ncow, new Rect(S(0.0, CtiTCoqgs3i.FrameHeight), S(CtiTCoqgs3i.FrameWidth, 0.0)));
		if (mO3TC86OlHf)
		{
			foreach (SheetViewPlacement placement in CtiTCoqgs3i.Placements)
			{
				if (!placement.x5IT3yhYw7K.IsEmpty)
				{
					dc.DrawRectangle(null, dRCTi2mRfQB, new Rect(S(placement.x5IT3yhYw7K.Left, placement.x5IT3yhYw7K.Bottom), S(placement.x5IT3yhYw7K.Right, placement.x5IT3yhYw7K.Top)));
				}
			}
		}
		DrawingScene scene = CtiTCoqgs3i.Scene;
		Point val;
		foreach (ScenePolyline poly in scene.Polys)
		{
			if (poly.gl8sm2foyLO.Count < 2 || !HN2TCUGMaII(poly.Layer))
			{
				continue;
			}
			Pen pen = clNTCHSGngi(poly.Layer);
			bool flag = lXBTC5Po1oY && poly.kjdsmf7ri0R && !string.IsNullOrEmpty(poly.Fill);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				val = poly.gl8sm2foyLO[0];
				double x = val.X;
				val = poly.gl8sm2foyLO[0];
				streamGeometryContext.BeginFigure(S(x, val.Y), flag, poly.kjdsmf7ri0R);
				for (int i = 1; i < poly.gl8sm2foyLO.Count; i++)
				{
					val = poly.gl8sm2foyLO[i];
					double x2 = val.X;
					val = poly.gl8sm2foyLO[i];
					streamGeometryContext.LineTo(S(x2, val.Y), isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry).Freeze();
			dc.DrawGeometry((!flag) ? null : NDVTiucZZEy, pen, streamGeometry);
		}
		if (mBPTCW4HAqk)
		{
			foreach (SceneCircle circle in scene.Circles)
			{
				if (!HN2TCUGMaII(circle.Layer))
				{
					continue;
				}
				Point center = S(circle.CX, circle.CY);
				double num = circle.R * TvBTCkumVeK;
				if (!circle.Symbol && circle.R < 3.2 * F)
				{
					if (!string.Equals(gJiTCu3eeK2, "CrossOnly", StringComparison.OrdinalIgnoreCase))
					{
						dc.DrawEllipse(null, clNTCHSGngi(circle.Layer), center, num, num);
						if (string.Equals(gJiTCu3eeK2, "DoubleCircle", StringComparison.OrdinalIgnoreCase))
						{
							dc.DrawEllipse(null, QETTihdE003, center, num * 1.55, num * 1.55);
						}
					}
					if (oAqTCfxrvf8)
					{
						double num2 = Math.Max(4.0, num * w3YTC1i8sF1);
						dc.DrawLine(eXhTiQiReOh, new Point(center.X - num2, center.Y), new Point(center.X + num2, center.Y));
						dc.DrawLine(eXhTiQiReOh, new Point(center.X, center.Y - num2), new Point(center.X, center.Y + num2));
					}
				}
				else
				{
					dc.DrawEllipse(null, clNTCHSGngi(circle.Layer), center, num, num);
				}
			}
		}
		foreach (SceneLine line in scene.Lines)
		{
			if (HN2TCUGMaII(line.Layer))
			{
				dc.DrawLine(clNTCHSGngi(line.Layer), S(line.X1, line.Y1), S(line.X2, line.Y2));
			}
		}
		if (epoTCSEaWso)
		{
			foreach (SceneLeader leader in scene.Leaders)
			{
				for (int j = 0; j + 1 < leader.gY6smd5Z7uL.Count; j++)
				{
					Pen tQKTirLJMjF = TQKTirLJMjF;
					val = leader.gY6smd5Z7uL[j];
					double x3 = val.X;
					val = leader.gY6smd5Z7uL[j];
					Point point = S(x3, val.Y);
					val = leader.gY6smd5Z7uL[j + 1];
					double x4 = val.X;
					val = leader.gY6smd5Z7uL[j + 1];
					dc.DrawLine(tQKTirLJMjF, point, S(x4, val.Y));
				}
			}
			if (!string.Equals(YIuTCOppQw0, "Underline", StringComparison.OrdinalIgnoreCase))
			{
				foreach (SheetAnnotationLayer annotation in CtiTCoqgs3i.Annotations)
				{
					if (annotation.Kind != AnnItemKind.Dim && !annotation.Box.IsEmpty)
					{
						Rect rectangle = new Rect(S(annotation.Box.Left, annotation.Box.Bottom), S(annotation.Box.Right, annotation.Box.Top));
						if (string.Equals(YIuTCOppQw0, "Capsule", StringComparison.OrdinalIgnoreCase))
						{
							dc.DrawRoundedRectangle(null, QETTihdE003, rectangle, 4.0, 4.0);
						}
						else
						{
							dc.DrawRectangle(null, QETTihdE003, rectangle);
						}
					}
				}
			}
		}
		if (MSFTCyyZikj)
		{
			foreach (SceneDimension dim in scene.Dims)
			{
				JXtTCMYnaIu(dc, dim);
			}
		}
		if (epoTCSEaWso)
		{
			foreach (SceneText text in scene.Texts)
			{
				DrawText(dc, text.Text ?? string.Empty, text.X, text.Y, text.Height, text.Align, TextBrush, 0.0 - text.omusmaMeFcL, text.Underline);
			}
		}
		Vector val2 = (((xMHTislkobZ || drYTiUklZIO) && AS9TiiFTiMA) ? new Vector(CZnTiMiofy8.X - tS3TilDriwh.X, CZnTiMiofy8.Y - tS3TilDriwh.Y) : default(Vector));
		if (f65TiVjO6hv != null && !f65TiVjO6hv.x5IT3yhYw7K.IsEmpty)
		{
			Rect x5IT3yhYw7K = f65TiVjO6hv.x5IT3yhYw7K;
			dc.DrawRectangle(null, X7nTi0ZBDK1, new Rect(S(x5IT3yhYw7K.Left, x5IT3yhYw7K.Bottom), S(x5IT3yhYw7K.Right, x5IT3yhYw7K.Top)));
			if (drYTiUklZIO && val2.Length > 0.0)
			{
				Rect val3 = x5IT3yhYw7K;
				val3.Offset(val2);
				dc.DrawRectangle(MmwTi1uLtbd, dRCTi2mRfQB, new Rect(S(val3.Left, val3.Bottom), S(val3.Right, val3.Top)));
			}
		}
		foreach (SheetAnnotationLayer item in fUqTCtoa0Op)
		{
			Rect box = item.Box;
			dc.DrawRectangle(null, X7nTi0ZBDK1, new Rect(S(box.Left, box.Bottom), S(box.Right, box.Top)));
			if (item.Kind != AnnItemKind.Dim)
			{
				PartHitRegion partHitRegion2 = TNdTLqMN0lZ(item);
				if (partHitRegion2 != null && !string.IsNullOrWhiteSpace(partHitRegion2.mKbT3Jxyt5U))
				{
					double num3 = 0.0;
					double num4 = 0.0;
					int num5 = 0;
					foreach (PartHitRegion partHit in CtiTCoqgs3i.PartHits)
					{
						if (string.Equals(partHit.mKbT3Jxyt5U, partHitRegion2.mKbT3Jxyt5U, StringComparison.OrdinalIgnoreCase) && (partHit.ntmT3RguCcw == 0 || item.hwDT3L0Xrdm == 0 || partHit.ntmT3RguCcw == item.hwDT3L0Xrdm))
						{
							Point point2 = S(partHit.X1, partHit.Y1);
							Point point3 = S(partHit.X2, partHit.Y2);
							dc.DrawLine(m5cTiIpBQ04, point2, point3);
							dc.DrawLine(teHTiyjCjLH, point2, point3);
							num3 += 0.5 * (partHit.X1 + partHit.X2);
							num4 += 0.5 * (partHit.Y1 + partHit.Y2);
							num5++;
						}
					}
					if (num5 > 0)
					{
						Point point4 = S(num3 / (double)num5, num4 / (double)num5);
						Point val4 = S(box.Left, box.Bottom);
						dc.DrawLine(U67TiSZRcU9, S(item.funT3Mrd7wt, item.jSgT39QiJI4), point4);
						FormattedText formattedText = new FormattedText("HOST: " + (string.IsNullOrWhiteSpace(partHitRegion2.Mark) ? partHitRegion2.mKbT3Jxyt5U : partHitRegion2.Mark) + ((!string.IsNullOrWhiteSpace(partHitRegion2.Section)) ? (" (" + partHitRegion2.Section + ")") : ""), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 11.0, PLhTiOUwB34, RoiTClB1WS0());
						dc.DrawText(formattedText, new Point(val4.X, val4.Y - 15.0));
					}
				}
				Point center2 = S(item.funT3Mrd7wt, item.jSgT39QiJI4);
				dc.DrawEllipse(PLhTiOUwB34, teHTiyjCjLH, center2, 5.5, 5.5);
				dc.DrawEllipse(X9nTi73AmUp, tNdTif7K6dd, center2, 3.8, 3.8);
			}
			if (val2.Length > 0.0 && !JTRTiHH5F6o)
			{
				Rect rect_ = box;
				rect_.Offset(val2);
				dc.DrawRectangle(null, dRCTi2mRfQB, new Rect(S(rect_.Left, rect_.Bottom), S(rect_.Right, rect_.Top)));
				if (item.Kind != AnnItemKind.Dim)
				{
					DrawingSheetLayoutEngine.vh5TZxxcl7y(new Point(item.funT3Mrd7wt, item.jSgT39QiJI4), rect_, F, out var point_, out var point_2);
					dc.DrawLine(dRCTi2mRfQB, S(item.funT3Mrd7wt, item.jSgT39QiJI4), S(point_.X, point_.Y));
					dc.DrawLine(dRCTi2mRfQB, S(point_.X, point_.Y), S(point_2.X, point_2.Y));
				}
			}
		}
		if (JTRTiHH5F6o && AS9TiiFTiMA && F8pTin89jTE != null)
		{
			Rect box2 = F8pTin89jTE.Box;
			Point val5 = S(CZnTiMiofy8.X, CZnTiMiofy8.Y);
			DrawingSheetLayoutEngine.vh5TZxxcl7y(CZnTiMiofy8, box2, F, out var point_3, out var point_4);
			dc.DrawLine(dRCTi2mRfQB, val5, S(point_3.X, point_3.Y));
			dc.DrawLine(dRCTi2mRfQB, S(point_3.X, point_3.Y), S(point_4.X, point_4.Y));
			dc.DrawEllipse(X9nTi73AmUp, X7nTi0ZBDK1, val5, 5.5, 5.5);
			if (ELATivh4Q6U.HasValue)
			{
				val = ELATivh4Q6U.Value;
				double x5 = val.X;
				val = ELATivh4Q6U.Value;
				Point val6 = S(x5, val.Y);
				dc.DrawRectangle(null, X7nTi0ZBDK1, new Rect(val6.X - 5.0, val6.Y - 5.0, 10.0, 10.0));
			}
		}
		if (MMyTiL9CFsE && AS9TiiFTiMA)
		{
			dc.DrawRectangle(MmwTi1uLtbd, X7nTi0ZBDK1, new Rect(S(tS3TilDriwh.X, tS3TilDriwh.Y), S(CZnTiMiofy8.X, CZnTiMiofy8.Y)));
		}
		JjpTCL3FMvl(dc);
	}

	private void JjpTCL3FMvl(DrawingContext drawingContext_0)
	{
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_098d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_0798: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_080d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (rSFTCYSoR3x == DrawEditMode.Select)
		{
			return;
		}
		Point val;
		object obj;
		string textToFormat;
		if (rSFTCYSoR3x == DrawEditMode.DeleteAnn)
		{
			val = S(CZnTiMiofy8.X, CZnTiMiofy8.Y);
			SheetAnnotationLayer sheetAnnotationLayer2 = JovTLKb2ggp(CZnTiMiofy8);
			if (sheetAnnotationLayer2 != null)
			{
				Rect box = sheetAnnotationLayer2.Box;
				drawingContext_0.DrawRectangle(whwTiq5KUex, AZHTiWBXqEu, new Rect(S(box.Left, box.Bottom), S(box.Right, box.Top)));
			}
			if (sheetAnnotationLayer2 != null)
			{
				if (sheetAnnotationLayer2.Kind == AnnItemKind.Dim)
				{
					SceneDimension? dim = sheetAnnotationLayer2.Dim;
					if (dim == null)
					{
						obj = null;
					}
					else
					{
						obj = dim.Text;
						if (obj != null)
						{
							goto IL_067a;
						}
					}
					obj = "Dim";
				}
				else
				{
					obj = sheetAnnotationLayer2.Text;
				}
				goto IL_067a;
			}
			textToFormat = "Chế độ Xoá thủ công: Click trực tiếp vào Dim / Nhãn để xoá (Esc hoặc Chuột phải để thoát)";
			goto IL_093c;
		}
		Point value;
		if (ELATivh4Q6U.HasValue)
		{
			value = ELATivh4Q6U.Value;
			double x = value.X;
			value = ELATivh4Q6U.Value;
			Point val2 = S(x, value.Y);
			drawingContext_0.DrawRectangle(null, X7nTi0ZBDK1, new Rect(val2.X - 5.0, val2.Y - 5.0, 10.0, 10.0));
		}
		SheetViewPlacement fOMhjnZLNvZ;
		if (rSFTCYSoR3x != DrawEditMode.Section2Pt)
		{
			if (rSFTCYSoR3x == DrawEditMode.SectionH || rSFTCYSoR3x == DrawEditMode.SectionV)
			{
				rPHTCiLPgfQ(drawingContext_0);
			}
			else if (rSFTCYSoR3x == DrawEditMode.TagWeld || rSFTCYSoR3x == DrawEditMode.TagPlate)
			{
				w0MTCeTFA3u(drawingContext_0);
			}
			else if (rSFTCYSoR3x != DrawEditMode.DetailCircle)
			{
				if (rSFTCYSoR3x == DrawEditMode.LevelMark || rSFTCYSoR3x == DrawEditMode.TextNote)
				{
					Point center = S(CZnTiMiofy8.X, CZnTiMiofy8.Y);
					drawingContext_0.DrawEllipse(X9nTi73AmUp, X7nTi0ZBDK1, center, 4.5, 4.5);
					FormattedText formattedText = new FormattedText((rSFTCYSoR3x != DrawEditMode.LevelMark) ? "Click: Đặt ghi chú văn bản 2D (Text Note)" : "Click: Đặt ký hiệu cao độ (▽ EL ±0.000)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 11.5, X9nTi73AmUp, RoiTClB1WS0());
					drawingContext_0.DrawText(formattedText, new Point(center.X + 8.0, center.Y - 18.0));
					return;
				}
				fOMhjnZLNvZ = vMqTL5cyME5(M6CTija2qHE) ?? CtiTCoqgs3i?.Placements.FirstOrDefault((SheetViewPlacement p) => !p.lBET3rWG4Ne);
				if (fOMhjnZLNvZ != null && iB8TiNUMmWD.Count != 0)
				{
					bool flag = rSFTCYSoR3x == DrawEditMode.DimH;
					bool flag2 = rSFTCYSoR3x == DrawEditMode.DimAligned;
					Point val3 = C9WTCNPBs60(iB8TiNUMmWD[iB8TiNUMmWD.Count - 1]);
					Point val4 = ((iB8TiNUMmWD.Count >= 2 && !uqYTicYxlB3.HasValue) ? C9WTCNPBs60(iB8TiNUMmWD[1]) : CZnTiMiofy8);
					if (iB8TiNUMmWD.Count >= 2 && !uqYTicYxlB3.HasValue)
					{
						val3 = C9WTCNPBs60(iB8TiNUMmWD[0]);
					}
					Point val5;
					Point val6;
					double num2;
					if (!flag2)
					{
						double num;
						if (uqYTicYxlB3.HasValue)
						{
							num = (flag ? fOMhjnZLNvZ.DOjT3wRFIQj(uqYTicYxlB3.Value) : fOMhjnZLNvZ.OasT3heArv3(uqYTicYxlB3.Value));
						}
						else if (iB8TiNUMmWD.Count < 2)
						{
							num = ((!flag) ? Math.Max(val3.X, val4.X) : Math.Max(val3.Y, val4.Y));
						}
						else
						{
							num = ((!flag) ? CZnTiMiofy8.X : CZnTiMiofy8.Y);
						}
						val5 = (flag ? new Point(val3.X, num) : new Point(num, val3.Y));
						val6 = (flag ? new Point(val4.X, num) : new Point(num, val4.Y));
						num2 = ((!flag) ? Math.Abs(val4.Y - val3.Y) : Math.Abs(val4.X - val3.X));
					}
					else
					{
						double num3 = val4.X - val3.X;
						double num4 = val4.Y - val3.Y;
						num2 = Math.Sqrt(num3 * num3 + num4 * num4);
						double num5 = ((!(num2 <= 1E-06)) ? ((0.0 - num4) / num2) : 0.0);
						double num6 = ((!(num2 <= 1E-06)) ? (num3 / num2) : 1.0);
						double num7;
						if (uqYTicYxlB3.HasValue)
						{
							num7 = uqYTicYxlB3.Value * fOMhjnZLNvZ.K;
						}
						else
						{
							num7 = ((iB8TiNUMmWD.Count < 2) ? 0.0 : ((CZnTiMiofy8.X - val3.X) * num5 + (CZnTiMiofy8.Y - val3.Y) * num6));
						}
						val5 = new Point(val3.X + num5 * num7, val3.Y + num6 * num7);
						val6 = new Point(val4.X + num5 * num7, val4.Y + num6 * num7);
					}
					drawingContext_0.DrawLine(tNdTif7K6dd, S(val3.X, val3.Y), S(val5.X, val5.Y));
					drawingContext_0.DrawLine(tNdTif7K6dd, S(val4.X, val4.Y), S(val6.X, val6.Y));
					drawingContext_0.DrawLine(tNdTif7K6dd, S(val5.X, val5.Y), S(val6.X, val6.Y));
					string textToFormat2 = Math.Round(num2 / fOMhjnZLNvZ.K).ToString("0", CultureInfo.InvariantCulture);
					Point val7 = S((val5.X + val6.X) / 2.0, (val5.Y + val6.Y) / 2.0);
					FormattedText formattedText2 = new FormattedText(textToFormat2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 12.0, X9nTi73AmUp, RoiTClB1WS0());
					drawingContext_0.DrawText(formattedText2, new Point(val7.X + 4.0, val7.Y - 16.0));
				}
			}
			else
			{
				Point val8 = S(CZnTiMiofy8.X, CZnTiMiofy8.Y);
				if (!N6ITC4Xx2FL.HasValue)
				{
					drawingContext_0.DrawEllipse(X9nTi73AmUp, X7nTi0ZBDK1, val8, 4.5, 4.5);
					FormattedText formattedText3 = new FormattedText("Click 1: Tâm vòng trích chi tiết", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 11.5, X9nTi73AmUp, RoiTClB1WS0());
					drawingContext_0.DrawText(formattedText3, new Point(val8.X + 8.0, val8.Y - 18.0));
					return;
				}
				value = N6ITC4Xx2FL.Value;
				double x2 = value.X;
				value = N6ITC4Xx2FL.Value;
				Point val9 = S(x2, value.Y);
				Vector val10 = val8 - val9;
				double num8 = Math.Max(14.0, val10.Length);
				drawingContext_0.DrawEllipse(MmwTi1uLtbd, dRCTi2mRfQB, val9, num8, num8);
				FormattedText formattedText4 = new FormattedText("Click 2: Đặt bán kính vòng trích chi tiết D...", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 11.5, X9nTi73AmUp, RoiTClB1WS0());
				drawingContext_0.DrawText(formattedText4, new Point(val8.X + 8.0, val8.Y - 18.0));
			}
		}
		else
		{
			JaQTCCAP8ai(drawingContext_0);
		}
		return;
		IL_093c:
		FormattedText formattedText5 = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 11.5, garTigLpWsd, RoiTClB1WS0());
		drawingContext_0.DrawText(formattedText5, new Point(val.X + 10.0, val.Y - 18.0));
		return;
		IL_067a:
		textToFormat = "Click để XOÁ [" + (string?)obj + "] (Giữ Alt+Click để xoá cả chuỗi Dim)";
		goto IL_093c;
		Point C9WTCNPBs60(V2 v2_0)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			return new Point(fOMhjnZLNvZ.OasT3heArv3(v2_0.X), fOMhjnZLNvZ.DOjT3wRFIQj(v2_0.Y));
		}
	}

	private void JaQTCCAP8ai(DrawingContext drawingContext_0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Invalid comparison between Unknown and I4
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_0665: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		Point center = S(CZnTiMiofy8.X, CZnTiMiofy8.Y);
		if (!XwjTiZ7Q9Dk.HasValue)
		{
			drawingContext_0.DrawEllipse(X9nTi73AmUp, X7nTi0ZBDK1, center, 4.5, 4.5);
			FormattedText formattedText = new FormattedText("Mặt cắt 2 điểm — Click 1: Chọn điểm đầu đường cắt (P1)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 11.5, X9nTi73AmUp, RoiTClB1WS0());
			drawingContext_0.DrawText(formattedText, new Point(center.X + 8.0, center.Y - 18.0));
			return;
		}
		Point value = XwjTiZ7Q9Dk.Value;
		if (nkaTiPd96Ef.HasValue)
		{
			Point value2 = XwjTiZ7Q9Dk.Value;
			Point value3 = nkaTiPd96Ef.Value;
			Vector val = value3 - value2;
			double length = val.Length;
			Vector val2 = (Vector)((length <= 1E-06) ? new Vector(1.0, 0.0) : (val / length));
			Vector val3 = new Vector(0.0 - val2.Y, val2.X);
			double num = Vector.Multiply(CZnTiMiofy8 - value2, val3);
			Vector val4 = ((num < 0.0) ? (-val3) : val3);
			double num2 = Math.Abs(num);
			double num3 = Math.Max(4.2 * F, Math.Min(12.0 * F, (num2 <= 1.0) ? (5.0 * F) : num2));
			Point val5 = S(value2.X, value2.Y);
			Point val6 = S(value3.X, value3.Y);
			Point point = S(value2.X + val4.X * num3, value2.Y + val4.Y * num3);
			Point point2 = S(value3.X + val4.X * num3, value3.Y + val4.Y * num3);
			drawingContext_0.DrawLine(X7nTi0ZBDK1, val5, val6);
			drawingContext_0.DrawLine(X7nTi0ZBDK1, val5, point);
			drawingContext_0.DrawLine(X7nTi0ZBDK1, val6, point2);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(val5, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(val6, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(S(value3.X + val4.X * num2, value3.Y + val4.Y * num2), isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(S(value2.X + val4.X * num2, value2.Y + val4.Y * num2), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(MmwTi1uLtbd, dRCTi2mRfQB, streamGeometry);
			SheetViewPlacement sheetViewPlacement = vMqTL5cyME5(K8ZTiTjZ8er) ?? CtiTCoqgs3i?.Placements.FirstOrDefault((SheetViewPlacement p) => !p.lBET3rWG4Ne);
			double num4 = ((sheetViewPlacement != null && !(sheetViewPlacement.K <= 1E-06)) ? sheetViewPlacement.K : 1.0);
			double num5 = Math.Round(num2 / num4);
			string arg;
			if (Math.Abs(val4.X) > Math.Abs(val4.Y))
			{
				arg = ((val4.X <= 0.0) ? "Nhìn sang TRÁI (-X)" : "Nhìn sang PHẢI (+X)");
			}
			else
			{
				arg = ((val4.Y <= 0.0) ? "Nhìn xuống DƯỚI (-Y)" : "Nhìn lên TRÊN (+Y)");
			}
			FormattedText formattedText2 = new FormattedText(string.Format(CultureInfo.InvariantCulture, "Click 3: Chọn hướng nhìn [{0}] | Sâu: {1:0} mm", arg, num5), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 11.5, PLhTiOUwB34, RoiTClB1WS0());
			drawingContext_0.DrawText(formattedText2, new Point(center.X + 10.0, center.Y - 18.0));
			return;
		}
		Point val7 = CZnTiMiofy8;
		bool flag = (Keyboard.Modifiers & (ModifierKeys)4) > 0;
		Vector val8 = val7 - value;
		if (!flag && val8.Length > 1.0)
		{
			double num6 = Math.Abs(Math.Atan2(val8.Y, val8.X) * 180.0 / Math.PI);
			if (!(num6 >= 8.0) || !(num6 <= 172.0))
			{
				val7 = new Point(val7.X, value.Y);
			}
			else if (Math.Abs(num6 - 90.0) < 8.0)
			{
				val7 = new Point(value.X, val7.Y);
			}
		}
		Point val9 = S(value.X, value.Y);
		Point val10 = S(val7.X, val7.Y);
		drawingContext_0.DrawEllipse(X9nTi73AmUp, X7nTi0ZBDK1, val9, 4.5, 4.5);
		drawingContext_0.DrawEllipse(X9nTi73AmUp, X7nTi0ZBDK1, val10, 4.5, 4.5);
		drawingContext_0.DrawLine(X7nTi0ZBDK1, val9, val10);
		FormattedText formattedText3 = new FormattedText("Click 2: Chọn điểm cuối phương cắt P2 (Giữ Shift để cắt xiên tự do)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 11.5, X9nTi73AmUp, RoiTClB1WS0());
		drawingContext_0.DrawText(formattedText3, new Point(val10.X + 8.0, val10.Y - 18.0));
	}

	private void rPHTCiLPgfQ(DrawingContext drawingContext_0)
	{
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = rSFTCYSoR3x == DrawEditMode.SectionH;
		SheetViewPlacement sheetViewPlacement = ((!mgoTi3lTHIA.HasValue) ? a2eTLu80lTm(CZnTiMiofy8) : vMqTL5cyME5(K8ZTiTjZ8er));
		if (sheetViewPlacement == null || sheetViewPlacement.lBET3rWG4Ne || !sheetViewPlacement.uJWT3XIls78.CanSection)
		{
			return;
		}
		Rect geoRect = sheetViewPlacement.GeoRect;
		double num = 5.0 * F;
		if (!mgoTi3lTHIA.HasValue)
		{
			if (flag)
			{
				Point point = S(geoRect.Left - num, CZnTiMiofy8.Y);
				Point point2 = S(geoRect.Right + num, CZnTiMiofy8.Y);
				drawingContext_0.DrawLine(X7nTi0ZBDK1, point, point2);
			}
			else
			{
				Point point3 = S(CZnTiMiofy8.X, geoRect.Top - num);
				Point point4 = S(CZnTiMiofy8.X, geoRect.Bottom + num);
				drawingContext_0.DrawLine(X7nTi0ZBDK1, point3, point4);
			}
			return;
		}
		V2 v = sheetViewPlacement.w1iT3Gwhghr(CZnTiMiofy8.X, CZnTiMiofy8.Y);
		double num2 = (flag ? sheetViewPlacement.DOjT3wRFIQj(mgoTi3lTHIA.Value) : sheetViewPlacement.OasT3heArv3(mgoTi3lTHIA.Value));
		double num3 = (flag ? CZnTiMiofy8.Y : CZnTiMiofy8.X);
		double num4 = Math.Round(Math.Abs((flag ? v.Y : v.X) - mgoTi3lTHIA.Value));
		if (flag)
		{
			Point point5 = S(geoRect.Left - num, num2);
			Point val = S(geoRect.Right + num, num2);
			drawingContext_0.DrawLine(X7nTi0ZBDK1, point5, val);
			drawingContext_0.DrawRectangle(MmwTi1uLtbd, dRCTi2mRfQB, new Rect(S(geoRect.Left - num * 0.5, num2), S(geoRect.Right + num * 0.5, num3)));
			double num5 = ((num3 < num2) ? 18 : (-18));
			drawingContext_0.DrawLine(X7nTi0ZBDK1, point5, new Point(point5.X, point5.Y + num5));
			drawingContext_0.DrawLine(X7nTi0ZBDK1, val, new Point(val.X, val.Y + num5));
			FormattedText formattedText = new FormattedText((num4 >= 5.0) ? string.Format(CultureInfo.InvariantCulture, "MẶT CẮT  |  Sâu: {0:0} mm", num4) : "MẶT CẮT (Không giới hạn độ sâu)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 12.0, X9nTi73AmUp, RoiTClB1WS0());
			drawingContext_0.DrawText(formattedText, new Point(0.5 * (point5.X + val.X) - formattedText.Width * 0.5, point5.Y + num5 - 8.0));
		}
		else
		{
			Point point6 = S(num2, geoRect.Top - num);
			Point val2 = S(num2, geoRect.Bottom + num);
			drawingContext_0.DrawLine(X7nTi0ZBDK1, point6, val2);
			drawingContext_0.DrawRectangle(MmwTi1uLtbd, dRCTi2mRfQB, new Rect(S(num2, geoRect.Top - num * 0.5), S(num3, geoRect.Bottom + num * 0.5)));
			double num6 = ((num3 < num2) ? (-18) : 18);
			drawingContext_0.DrawLine(X7nTi0ZBDK1, point6, new Point(point6.X + num6, point6.Y));
			drawingContext_0.DrawLine(X7nTi0ZBDK1, val2, new Point(val2.X + num6, val2.Y));
			FormattedText formattedText2 = new FormattedText((num4 >= 5.0) ? string.Format(CultureInfo.InvariantCulture, "MẶT CẮT  |  Sâu: {0:0} mm", num4) : "MẶT CẮT (Không giới hạn độ sâu)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 12.0, X9nTi73AmUp, RoiTClB1WS0());
			drawingContext_0.DrawText(formattedText2, new Point(point6.X + num6 + 4.0, 0.5 * (point6.Y + val2.Y) - 8.0));
		}
	}

	private void w0MTCeTFA3u(DrawingContext drawingContext_0)
	{
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		bool flag = rSFTCYSoR3x == DrawEditMode.TagWeld;
		if (FKmTiJDY90u.HasValue)
		{
			Point value = FKmTiJDY90u.Value;
			double x = value.X;
			value = FKmTiJDY90u.Value;
			Point val = S(x, value.Y);
			Point point = S(CZnTiMiofy8.X, CZnTiMiofy8.Y);
			drawingContext_0.DrawEllipse(X9nTi73AmUp, X7nTi0ZBDK1, val, 4.5, 4.5);
			drawingContext_0.DrawLine(dRCTi2mRfQB, val, point);
			double val2 = (flag ? (16.0 * F * TvBTCkumVeK) : (18.0 * F * TvBTCkumVeK));
			double num = ((!flag) ? (5.0 * F * TvBTCkumVeK) : (6.0 * F * TvBTCkumVeK));
			drawingContext_0.DrawRectangle(MmwTi1uLtbd, X7nTi0ZBDK1, new Rect(point.X, point.Y - num, Math.Max(28.0, val2), Math.Max(16.0, num)));
			string textToFormat;
			if (flag)
			{
				textToFormat = "△ z... (Click 2 đặt nhãn hàn)";
			}
			else
			{
				textToFormat = ((LastTaggedPart != null) ? (LastTaggedPart.V6BT3P4PPjd() + " (Click 2 đặt nhãn)") : "Nhãn cấu kiện (Click 2 đặt vị trí)");
			}
			FormattedText formattedText = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 11.5, X9nTi73AmUp, RoiTClB1WS0());
			drawingContext_0.DrawText(formattedText, new Point(point.X + 4.0, point.Y - num - 16.0));
		}
		else
		{
			Point center = S(CZnTiMiofy8.X, CZnTiMiofy8.Y);
			drawingContext_0.DrawEllipse(X9nTi73AmUp, X7nTi0ZBDK1, center, 4.5, 4.5);
			PartHitRegion partHitRegion2 = (flag ? null : au5TLEHTk4l(CZnTiMiofy8, 14.0));
			string textToFormat2;
			if (flag)
			{
				textToFormat2 = "Click 1: Điểm mũi tên đường hàn";
			}
			else
			{
				textToFormat2 = ((partHitRegion2 != null) ? ("Click 1: Gắn Tag [" + partHitRegion2.V6BT3P4PPjd() + "]") : "Click 1: Điểm mũi tên vào cấu kiện / bản mã");
			}
			FormattedText formattedText2 = new FormattedText(textToFormat2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 11.5, X9nTi73AmUp, RoiTClB1WS0());
			drawingContext_0.DrawText(formattedText2, new Point(center.X + 8.0, center.Y - 18.0));
		}
	}

	private double RoiTClB1WS0()
	{
		try
		{
			return VisualTreeHelper.GetDpi(this).PixelsPerDip;
		}
		catch
		{
			return 1.0;
		}
	}

	private void JXtTCMYnaIu(DrawingContext drawingContext_0, SceneDimension sceneDimension_0)
	{
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		double num = 2.0 * F;
		if (sceneDimension_0.Orientation == "A")
		{
			double num2 = sceneDimension_0.X2 - sceneDimension_0.X1;
			double num3 = sceneDimension_0.Y2 - sceneDimension_0.Y1;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
			if (!(num4 >= 1E-06))
			{
				return;
			}
			double num5 = num2 / num4;
			double num6 = num3 / num4;
			double num7 = 0.0 - num6;
			double num8 = num5;
			double num9 = sceneDimension_0.X1 + num7 * sceneDimension_0.N0AsmoeEyRh;
			double num10 = sceneDimension_0.Y1 + num8 * sceneDimension_0.N0AsmoeEyRh;
			double num11 = sceneDimension_0.X2 + num7 * sceneDimension_0.N0AsmoeEyRh;
			double num12 = sceneDimension_0.Y2 + num8 * sceneDimension_0.N0AsmoeEyRh;
			Point val = S(num9, num10);
			Point point = S(num11, num12);
			Point point2 = S(sceneDimension_0.X1, sceneDimension_0.Y1);
			Point point3 = S(sceneDimension_0.X2, sceneDimension_0.Y2);
			drawingContext_0.DrawLine(jqPTi6lhYT2, val, point);
			drawingContext_0.DrawLine(jqPTi6lhYT2, point2, val);
			drawingContext_0.DrawLine(jqPTi6lhYT2, point3, point);
			double num13 = point.X - val.X;
			double num14 = point.Y - val.Y;
			double num15 = Math.Sqrt(num13 * num13 + num14 * num14);
			if (!(num15 <= 0.001))
			{
				double num16 = num13 / num15;
				double num17 = num14 / num15;
				double num18 = (num16 - num17) * 3.0;
				double num19 = (num17 + num16) * 3.0;
				drawingContext_0.DrawLine(jqPTi6lhYT2, new Point(val.X - num18, val.Y - num19), new Point(val.X + num18, val.Y + num19));
				drawingContext_0.DrawLine(jqPTi6lhYT2, new Point(point.X - num18, point.Y - num19), new Point(point.X + num18, point.Y + num19));
			}
			string text = (string.IsNullOrWhiteSpace(sceneDimension_0.Text) ? Math.Round(num4 * sceneDimension_0.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture) : sceneDimension_0.Text);
			double num20 = Math.Atan2(num6, num5) * 180.0 / Math.PI;
			if (num20 > -90.0)
			{
				if (!(num20 <= 90.0))
				{
					num20 -= 180.0;
				}
			}
			else
			{
				num20 += 180.0;
			}
			double num21 = num20 * Math.PI / 180.0;
			double num22 = 0.0 - Math.Sin(num21);
			double num23 = Math.Cos(num21);
			double x = 0.5 * (num9 + num11) + num22 * num * 0.85;
			double y = 0.5 * (num10 + num12) + num23 * num * 0.85;
			DrawText(drawingContext_0, text, x, y, num, "CENTER", y0sTi8HmbgN, 0.0 - num20, underline: false);
		}
		else
		{
			bool flag = sceneDimension_0.Orientation == "V";
			Point val2;
			Point val3;
			Point point4;
			Point point5;
			double num24;
			if (flag)
			{
				val2 = S(sceneDimension_0.N0AsmoeEyRh, sceneDimension_0.Y1);
				val3 = S(sceneDimension_0.N0AsmoeEyRh, sceneDimension_0.Y2);
				point4 = S(sceneDimension_0.X1, sceneDimension_0.Y1);
				point5 = S(sceneDimension_0.X2, sceneDimension_0.Y2);
				num24 = Math.Abs(sceneDimension_0.Y2 - sceneDimension_0.Y1);
			}
			else
			{
				val2 = S(sceneDimension_0.X1, sceneDimension_0.N0AsmoeEyRh);
				val3 = S(sceneDimension_0.X2, sceneDimension_0.N0AsmoeEyRh);
				point4 = S(sceneDimension_0.X1, sceneDimension_0.Y1);
				point5 = S(sceneDimension_0.X2, sceneDimension_0.Y2);
				num24 = Math.Abs(sceneDimension_0.X2 - sceneDimension_0.X1);
			}
			drawingContext_0.DrawLine(jqPTi6lhYT2, val2, val3);
			drawingContext_0.DrawLine(jqPTi6lhYT2, point4, val2);
			drawingContext_0.DrawLine(jqPTi6lhYT2, point5, val3);
			j7XTC94CbkX(drawingContext_0, val2, val3, bool_19: true);
			j7XTC94CbkX(drawingContext_0, val3, val2, bool_19: false);
			string text2 = ((!string.IsNullOrWhiteSpace(sceneDimension_0.Text)) ? sceneDimension_0.Text : Math.Round(num24 * sceneDimension_0.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture));
			double num25 = ((!flag) ? (0.5 * (sceneDimension_0.X1 + sceneDimension_0.X2)) : sceneDimension_0.N0AsmoeEyRh);
			double num26 = (flag ? (0.5 * (sceneDimension_0.Y1 + sceneDimension_0.Y2)) : sceneDimension_0.N0AsmoeEyRh);
			if (flag)
			{
				DrawText(drawingContext_0, text2, num25 - num * 0.8, num26, num, "CENTER", y0sTi8HmbgN, -90.0, underline: false);
			}
			else
			{
				DrawText(drawingContext_0, text2, num25, num26 + num * 0.8, num, "CENTER", y0sTi8HmbgN, 0.0, underline: false);
			}
		}
	}

	private void j7XTC94CbkX(DrawingContext drawingContext_0, Point point_4, Point point_5, bool bool_19)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (string.Equals(eOcTC7ckQcC, "Dot", StringComparison.OrdinalIgnoreCase))
		{
			drawingContext_0.DrawEllipse(y0sTi8HmbgN, jqPTi6lhYT2, point_4, 2.4, 2.4);
		}
		else if (string.Equals(eOcTC7ckQcC, "Arrow", StringComparison.OrdinalIgnoreCase))
		{
			Vector val = point_5 - point_4;
			if (val.Length > 0.001)
			{
				val.Normalize();
				Vector val2 = new Vector(0.0 - val.Y, val.X);
				Point point = point_4 + val * 6.5 + val2 * 2.4;
				Point point2 = point_4 + val * 6.5 - val2 * 2.4;
				drawingContext_0.DrawLine(jqPTi6lhYT2, point_4, point);
				drawingContext_0.DrawLine(jqPTi6lhYT2, point_4, point2);
			}
		}
		else
		{
			double num = 3.0;
			drawingContext_0.DrawLine(jqPTi6lhYT2, new Point(point_4.X - num, point_4.Y + num), new Point(point_4.X + num, point_4.Y - num));
		}
	}

	private void DrawText(DrawingContext dc, string text, double x, double y, double height, string align, Brush brush, double angle, bool underline)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		double num = height * TvBTCkumVeK * 1.25 * GOCTCqqnBwi;
		if (num >= 3.0 && !string.IsNullOrEmpty(text))
		{
			FormattedText formattedText = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), num, brush, RoiTClB1WS0());
			if (underline)
			{
				formattedText.SetTextDecorations(TextDecorations.Underline);
			}
			Point val = S(x, y);
			double num2;
			if (align == "LEFT")
			{
				num2 = 0.0;
			}
			else
			{
				num2 = ((align == "RIGHT") ? (0.0 - formattedText.Width) : ((0.0 - formattedText.Width) / 2.0));
			}
			dc.PushTransform(new RotateTransform(angle, val.X, val.Y));
			dc.DrawText(formattedText, new Point(val.X + num2, val.Y - formattedText.Height / 2.0));
			dc.Pop();
		}
	}

	static DrawingSheetCanvas()
	{
		mZpTiB8hNR7 = DWQTCn01F69(Color.FromRgb(127, 224, 240), 1.0);
		cBsTiG0y0kN = DWQTCn01F69(Color.FromRgb(154, 160, 176), 0.8, bool_19: true);
		QETTihdE003 = DWQTCn01F69(Color.FromRgb(176, 182, 198), 0.6);
		ILyTiwAsoWO = DWQTCn01F69(Color.FromRgb(112, 118, 134), 0.6);
		eXhTiQiReOh = DWQTCn01F69(Color.FromRgb(192, 112, 112), 0.6, bool_19: false, bool_20: true);
		jqPTi6lhYT2 = DWQTCn01F69(Color.FromRgb(140, 200, 140), 0.7);
		TQKTirLJMjF = DWQTCn01F69(Color.FromRgb(208, 160, 96), 0.7);
		u5ZTiX2Ncow = DWQTCn01F69(Color.FromRgb(100, 110, 133), 1.0);
		X7nTi0ZBDK1 = DWQTCn01F69(Color.FromRgb(74, 159, 229), 1.4);
		dRCTi2mRfQB = DWQTCn01F69(Color.FromRgb(74, 159, 229), 1.0, bool_19: true);
		tNdTif7K6dd = DWQTCn01F69(Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue), 1.0, bool_19: true);
		m5cTiIpBQ04 = DWQTCn01F69(Color.FromArgb(120, byte.MaxValue, 213, 79), 5.2);
		teHTiyjCjLH = DWQTCn01F69(Color.FromRgb(byte.MaxValue, 213, 79), 2.3);
		U67TiSZRcU9 = DWQTCn01F69(Color.FromRgb(byte.MaxValue, 213, 79), 1.1, bool_19: true);
		AZHTiWBXqEu = DWQTCn01F69(Color.FromRgb(byte.MaxValue, 107, 107), 2.0);
		TextBrush = zA8TCs3DAv4(Color.FromRgb(224, 226, 236));
		y0sTi8HmbgN = zA8TCs3DAv4(Color.FromRgb(184, 224, 184));
		LEFTi5Vtkxm = zA8TCs3DAv4(Color.FromRgb(28, 30, 38));
		NDVTiucZZEy = zA8TCs3DAv4(Color.FromRgb(154, 160, 176));
		MmwTi1uLtbd = zA8TCs3DAv4(Color.FromArgb(48, 74, 159, 229));
		X9nTi73AmUp = zA8TCs3DAv4(Color.FromRgb(74, 159, 229));
		PLhTiOUwB34 = zA8TCs3DAv4(Color.FromRgb(byte.MaxValue, 213, 79));
		whwTiq5KUex = zA8TCs3DAv4(Color.FromArgb(56, byte.MaxValue, 107, 107));
		garTigLpWsd = zA8TCs3DAv4(Color.FromRgb(byte.MaxValue, 133, 133));
	}

	[CompilerGenerated]
	private void eecTCxraOKv(object sender, SizeChangedEventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (CtiTCoqgs3i != null)
		{
			Size previousSize = e.PreviousSize;
			if (!(previousSize.Width >= 1.0))
			{
				UHPTLW4mpda();
			}
		}
		InvalidateVisual();
	}

	[CompilerGenerated]
	private bool TfPTCmOnGRE(SheetViewPlacement sheetViewPlacement_1)
	{
		return sheetViewPlacement_1.lfqT36P49bV == wicTCzg0stp;
	}

	internal static bool SBDRQtrlvkSVGlPEMjM2()
	{
		return IhHnW2rlbDOfeciKiQso == null;
	}
}
