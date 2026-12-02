#define TRACE
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Import;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Tools;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Canvas.Rendering;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Canvas.Snapping;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Elements;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Validation;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class StructuralCanvasHost : FrameworkElement
{
	public static readonly DependencyProperty krVlEQSldUI;

	public static readonly DependencyProperty DIylE6OcFIM;

	public static readonly DependencyProperty d3olErb709P;

	public static readonly DependencyProperty kjBlEXQKFRS;

	public static readonly DependencyProperty HxElE03u4LO;

	public static readonly DependencyProperty h80lE28Ehj0;

	public static readonly DependencyProperty j48lEfPjyFo;

	public static readonly DependencyProperty cqelEIxiPNA;

	public static readonly DependencyProperty G3alEy4w2rm;

	public static readonly DependencyProperty vbulESGW3bj;

	public static readonly DependencyProperty egxlEWSwEV0;

	public static readonly DependencyProperty NwflE8ikqWQ;

	public static readonly DependencyProperty LPdlE5WuLwQ;

	public static readonly DependencyProperty P95lEuPZoTT;

	public static readonly DependencyProperty PcSlE161ZPd;

	public static readonly DependencyProperty PZqlE7W3mwJ;

	public static readonly DependencyProperty SNtlEOJWpkG;

	public static readonly DependencyProperty LfHlEq3Eb3I;

	public static readonly DependencyProperty RLxlEgOPXtc;

	public static readonly DependencyProperty E6VlEaZ78HB;

	[CompilerGenerated]
	private EventHandler<CadEntity?>? E1elEKrqwGh;

	[CompilerGenerated]
	private EventHandler<CadEntity?>? WtplEEeEAab;

	public static readonly DependencyProperty UkdlE4BS6XE;

	public static readonly DependencyProperty H43lEoZUua6;

	public static readonly DependencyProperty ItblEkTQx6H;

	public static readonly DependencyProperty sIllEA4l5rf;

	public static readonly DependencyProperty WDBlEFWrkRU;

	public static readonly DependencyProperty z4glEYjxPuY;

	public static readonly DependencyProperty YvVlEd2GZ1X;

	public static readonly DependencyProperty bR7lEpmxAPc;

	private readonly DrawingVisual ODplEtxW0fR = new DrawingVisual();

	private readonly DrawingVisual eCBlEzgMxh1 = new DrawingVisual();

	private readonly DrawingVisual pgZl4V9wkVb = new DrawingVisual();

	private readonly DrawingVisual hOwl4nVl0aR = new DrawingVisual();

	private readonly VisualCollection eZ8l4soFVon;

	private readonly CanvasSpatialIndex YJLl4HtEW5r = new CanvasSpatialIndex();

	private CanvasHitTester? xe3l4USiYmb;

	private CanvasSnapEngine? SgHl4L3NUuN;

	private readonly List<DraftValidationMessage> gCvl4CXoK5X = new List<DraftValidationMessage>();

	private readonly HashSet<DraftEntityId> hjRl4iWx3rO = new HashSet<DraftEntityId>();

	private CanvasScene? gsXl4ehr6rY;

	private CanvasPrimitive? oX3l4lvfwdI;

	private SnapResult? F64l4MRhttV;

	private ScreenPoint? URIl49mLV2w;

	private System.Windows.Point? Fuil4xTEE9x;

	private System.Windows.Point? xpjl4mX7aHS;

	private CanvasPrimitive? TUAl4jvFIGK;

	private int xrvl4Ns4r9G = -1;

	private System.Windows.Point? alyl4cSxjj1;

	private double kaSl4TiQHUn = 35.0;

	private double Vk5l43lc85j = 28.0;

	private double Verl4ZkOGqg = 1.0;

	private double U7Dl4P1lSI8;

	private double wvtl4R3lZSU;

	private System.Windows.Point? U8tl4JvneaV;

	private double wB0l4DaVIii;

	[CompilerGenerated]
	private EventHandler<ElementClickedEventArgs>? lKhl4bgYhY2;

	[CompilerGenerated]
	private EventHandler<ElementsSelectedEventArgs>? ii7l4v0j02m;

	[CompilerGenerated]
	private readonly CanvasViewport b0Rl4BRr5BI;

	private readonly SnapOptions GbWl4Gj1fb8 = new SnapOptions();

	[CompilerGenerated]
	private EventHandler? fcYl4h3W9Nc;

	private bool PaQl4wfSGMS;

	private readonly Dictionary<uint, Pen> qrBl4QB16GZ = new Dictionary<uint, Pen>();

	private readonly Dictionary<uint, Brush> TARl46AUVv4 = new Dictionary<uint, Brush>();

	private static bool jGOl4rKHLGv;

	internal static object M17HqPQ07wPrOup6c1XR;

	public CadEntity? HoveredCadEntity
	{
		get
		{
			return (CadEntity)((DependencyObject)this).GetValue(SNtlEOJWpkG);
		}
		set
		{
			((DependencyObject)this).SetValue(SNtlEOJWpkG, (object)value);
		}
	}

	public CadEntity? SelectedCadEntity
	{
		get
		{
			return (CadEntity)((DependencyObject)this).GetValue(LfHlEq3Eb3I);
		}
		set
		{
			((DependencyObject)this).SetValue(LfHlEq3Eb3I, (object)value);
		}
	}

	public IReadOnlyList<CadEntity>? SelectedCadEntities
	{
		get
		{
			return (IReadOnlyList<CadEntity>)((DependencyObject)this).GetValue(RLxlEgOPXtc);
		}
		set
		{
			((DependencyObject)this).SetValue(RLxlEgOPXtc, (object)value);
		}
	}

	public DraftPoint? PushBasePoint
	{
		get
		{
			return (DraftPoint?)((DependencyObject)this).GetValue(E6VlEaZ78HB);
		}
		set
		{
			((DependencyObject)this).SetValue(E6VlEaZ78HB, (object)value);
		}
	}

	public CanvasViewport Viewport
	{
		[CompilerGenerated]
		get
		{
			return b0Rl4BRr5BI;
		}
	}

	public SnapOptions SnapOptions
	{
		get
		{
			return ((SnapOptions)((DependencyObject)this).GetValue(bR7lEpmxAPc)) ?? GbWl4Gj1fb8;
		}
		set
		{
			((DependencyObject)this).SetValue(bR7lEpmxAPc, (object)value);
		}
	}

	public CanvasScene? Scene
	{
		get
		{
			return (CanvasScene)((DependencyObject)this).GetValue(krVlEQSldUI);
		}
		set
		{
			((DependencyObject)this).SetValue(krVlEQSldUI, (object)value);
		}
	}

	public CanvasViewMode ViewMode
	{
		get
		{
			return (CanvasViewMode)((DependencyObject)this).GetValue(j48lEfPjyFo);
		}
		set
		{
			((DependencyObject)this).SetValue(j48lEfPjyFo, (object)value);
		}
	}

	public string SelectedElevationGrid
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(cqelEIxiPNA);
		}
		set
		{
			((DependencyObject)this).SetValue(cqelEIxiPNA, (object)value);
		}
	}

	public DraftDocument? Document
	{
		get
		{
			return (DraftDocument)((DependencyObject)this).GetValue(G3alEy4w2rm);
		}
		set
		{
			((DependencyObject)this).SetValue(G3alEy4w2rm, (object)value);
		}
	}

	public IEnumerable<DraftEntityId>? SelectionIds
	{
		get
		{
			return (IEnumerable<DraftEntityId>)((DependencyObject)this).GetValue(DIylE6OcFIM);
		}
		set
		{
			((DependencyObject)this).SetValue(DIylE6OcFIM, (object)value);
		}
	}

	public CanvasPrimitive? PreviewPrimitive
	{
		get
		{
			return (CanvasPrimitive)((DependencyObject)this).GetValue(d3olErb709P);
		}
		set
		{
			((DependencyObject)this).SetValue(d3olErb709P, (object)value);
		}
	}

	public IEnumerable<CanvasPrimitive>? PreviewPrimitives
	{
		get
		{
			return (IEnumerable<CanvasPrimitive>)((DependencyObject)this).GetValue(kjBlEXQKFRS);
		}
		set
		{
			((DependencyObject)this).SetValue(kjBlEXQKFRS, (object)value);
		}
	}

	public DraftPoint? CommandStartWorld
	{
		get
		{
			return (DraftPoint?)((DependencyObject)this).GetValue(HxElE03u4LO);
		}
		set
		{
			((DependencyObject)this).SetValue(HxElE03u4LO, (object)value);
		}
	}

	public bool IsSelectionTool
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(h80lE28Ehj0);
		}
		set
		{
			((DependencyObject)this).SetValue(h80lE28Ehj0, (object)value);
		}
	}

	public string ActiveToolName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(vbulESGW3bj);
		}
		set
		{
			((DependencyObject)this).SetValue(vbulESGW3bj, (object)value);
		}
	}

	public ElementAlignment ActiveAlignment
	{
		get
		{
			return (ElementAlignment)((DependencyObject)this).GetValue(egxlEWSwEV0);
		}
		set
		{
			((DependencyObject)this).SetValue(egxlEWSwEV0, (object)value);
		}
	}

	public string ActiveSectionName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(NwflE8ikqWQ);
		}
		set
		{
			((DependencyObject)this).SetValue(NwflE8ikqWQ, (object)value);
		}
	}

	public string ActiveSectionDimensions
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(LPdlE5WuLwQ);
		}
		set
		{
			((DependencyObject)this).SetValue(LPdlE5WuLwQ, (object)value);
		}
	}

	public ColumnPlacementAnchor ActiveColumnAnchor
	{
		get
		{
			return (ColumnPlacementAnchor)((DependencyObject)this).GetValue(P95lEuPZoTT);
		}
		set
		{
			((DependencyObject)this).SetValue(P95lEuPZoTT, (object)value);
		}
	}

	public double ActiveColumnRotation
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(PcSlE161ZPd);
		}
		set
		{
			((DependencyObject)this).SetValue(PcSlE161ZPd, (object)value);
		}
	}

	public BeamDrawMode ActiveBeamDrawMode
	{
		get
		{
			return (BeamDrawMode)((DependencyObject)this).GetValue(PZqlE7W3mwJ);
		}
		set
		{
			((DependencyObject)this).SetValue(PZqlE7W3mwJ, (object)value);
		}
	}

	public IReadOnlyList<DraftSegment>? ManualMeasureSegments
	{
		get
		{
			return (IReadOnlyList<DraftSegment>)((DependencyObject)this).GetValue(UkdlE4BS6XE);
		}
		set
		{
			((DependencyObject)this).SetValue(UkdlE4BS6XE, (object)value);
		}
	}

	public bool IsSnapEnabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(H43lEoZUua6);
		}
		set
		{
			((DependencyObject)this).SetValue(H43lEoZUua6, (object)value);
		}
	}

	public bool IsOrthoEnabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ItblEkTQx6H);
		}
		set
		{
			((DependencyObject)this).SetValue(ItblEkTQx6H, (object)value);
		}
	}

	public CanvasVisibilityOptions VisibilityOptions
	{
		get
		{
			return (CanvasVisibilityOptions)((DependencyObject)this).GetValue(sIllEA4l5rf);
		}
		set
		{
			((DependencyObject)this).SetValue(sIllEA4l5rf, (object)value);
		}
	}

	public double ActiveDrawOffsetX
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(WDBlEFWrkRU);
		}
		set
		{
			((DependencyObject)this).SetValue(WDBlEFWrkRU, (object)value);
		}
	}

	public double ActiveDrawOffsetY
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(z4glEYjxPuY);
		}
		set
		{
			((DependencyObject)this).SetValue(z4glEYjxPuY, (object)value);
		}
	}

	public bool IsWhiteBackground
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(YvVlEd2GZ1X);
		}
		set
		{
			((DependencyObject)this).SetValue(YvVlEd2GZ1X, (object)value);
		}
	}

	protected override int VisualChildrenCount => eZ8l4soFVon.Count;

	public event EventHandler<CadEntity?>? CadEntityHovered
	{
		[CompilerGenerated]
		add
		{
			EventHandler<CadEntity> eventHandler = E1elEKrqwGh;
			EventHandler<CadEntity> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CadEntity> value2 = (EventHandler<CadEntity>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref E1elEKrqwGh, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<CadEntity> eventHandler = E1elEKrqwGh;
			EventHandler<CadEntity> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CadEntity> value2 = (EventHandler<CadEntity>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref E1elEKrqwGh, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CadEntity?>? CadEntitySelected
	{
		[CompilerGenerated]
		add
		{
			EventHandler<CadEntity> eventHandler = WtplEEeEAab;
			EventHandler<CadEntity> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CadEntity> value2 = (EventHandler<CadEntity>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref WtplEEeEAab, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<CadEntity> eventHandler = WtplEEeEAab;
			EventHandler<CadEntity> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CadEntity> value2 = (EventHandler<CadEntity>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref WtplEEeEAab, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<ElementClickedEventArgs>? Element3DSelected
	{
		[CompilerGenerated]
		add
		{
			EventHandler<ElementClickedEventArgs> eventHandler = lKhl4bgYhY2;
			EventHandler<ElementClickedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ElementClickedEventArgs> value2 = (EventHandler<ElementClickedEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref lKhl4bgYhY2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<ElementClickedEventArgs> eventHandler = lKhl4bgYhY2;
			EventHandler<ElementClickedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ElementClickedEventArgs> value2 = (EventHandler<ElementClickedEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref lKhl4bgYhY2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<ElementsSelectedEventArgs>? Elements3DSelected
	{
		[CompilerGenerated]
		add
		{
			EventHandler<ElementsSelectedEventArgs> eventHandler = ii7l4v0j02m;
			EventHandler<ElementsSelectedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ElementsSelectedEventArgs> value2 = (EventHandler<ElementsSelectedEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref ii7l4v0j02m, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<ElementsSelectedEventArgs> eventHandler = ii7l4v0j02m;
			EventHandler<ElementsSelectedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ElementsSelectedEventArgs> value2 = (EventHandler<ElementsSelectedEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref ii7l4v0j02m, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler? ViewportChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = fcYl4h3W9Nc;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref fcYl4h3W9Nc, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = fcYl4h3W9Nc;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref fcYl4h3W9Nc, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CanvasPointerEventArgs>? CanvasPointerPressed;

	public event EventHandler<CanvasPointerEventArgs>? CanvasPointerMoved;

	public event EventHandler? CanvasOperationFinishRequested;

	public event EventHandler<SelectionRectangleEventArgs>? SelectionBoxCompleted;

	public event EventHandler<VertexDragEventArgs>? GripMoveCompleted;

	private static void vl6lKvDALrl(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is StructuralCanvasHost structuralCanvasHost)
		{
			if (e.OldValue is SnapOptions snapOptions)
			{
				snapOptions.PropertyChanged -= structuralCanvasHost.BZRlKByEbKG;
			}
			if (e.NewValue is SnapOptions snapOptions2)
			{
				snapOptions2.PropertyChanged += structuralCanvasHost.BZRlKByEbKG;
				snapOptions2.SnapEnabled = structuralCanvasHost.IsSnapEnabled;
				snapOptions2.Ortho = structuralCanvasHost.IsOrthoEnabled;
			}
			structuralCanvasHost.ViflKzkw5d2();
		}
	}

	private void BZRlKByEbKG(object? sender, PropertyChangedEventArgs e)
	{
		ViflKzkw5d2();
	}

	private static void ANNlKGFAgAb(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is StructuralCanvasHost structuralCanvasHost)
		{
			if (e.OldValue is CanvasVisibilityOptions h4DHKjloFdnZFBgyjbq4)
			{
				h4DHKjloFdnZFBgyjbq4.PropertyChanged -= structuralCanvasHost.kjPlKhDR04d;
			}
			if (e.NewValue is CanvasVisibilityOptions h4DHKjloFdnZFBgyjbq5)
			{
				h4DHKjloFdnZFBgyjbq5.PropertyChanged += structuralCanvasHost.kjPlKhDR04d;
			}
			structuralCanvasHost.G6ElK8Fsb0U();
		}
	}

	private void kjPlKhDR04d(object? sender, PropertyChangedEventArgs e)
	{
		G6ElK8Fsb0U();
	}

	private static void x8vlKwGGHon(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is StructuralCanvasHost { SnapOptions: not null } structuralCanvasHost)
		{
			structuralCanvasHost.SnapOptions.SnapEnabled = structuralCanvasHost.IsSnapEnabled;
			structuralCanvasHost.SnapOptions.Ortho = structuralCanvasHost.IsOrthoEnabled;
			structuralCanvasHost.ViflKzkw5d2();
		}
	}

	private static void UqWlKQ3ZqjW(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is StructuralCanvasHost structuralCanvasHost)
		{
			structuralCanvasHost.S2SlKdgcygY();
			structuralCanvasHost.ViflKzkw5d2();
		}
	}

	private static void EhGlK6rTBlm(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is StructuralCanvasHost structuralCanvasHost)
		{
			structuralCanvasHost.S2SlKdgcygY();
		}
	}

	private static void fLFlKrYAyJ1(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is StructuralCanvasHost structuralCanvasHost)
		{
			structuralCanvasHost.S2SlKdgcygY();
			structuralCanvasHost.ViflKzkw5d2();
		}
	}

	private static void cbAlKXiZnRb(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is StructuralCanvasHost structuralCanvasHost)
		{
			structuralCanvasHost.S2SlKdgcygY();
			structuralCanvasHost.ViflKzkw5d2();
		}
	}

	public StructuralCanvasHost()
	{
		Focusable = true;
		ClipToBounds = true;
		SnapsToDevicePixels = true;
		RenderOptions.SetEdgeMode((DependencyObject)(object)this, EdgeMode.Unspecified);
		b0Rl4BRr5BI = new CanvasViewport();
		eZ8l4soFVon = new VisualCollection(this) { ODplEtxW0fR, eCBlEzgMxh1, pgZl4V9wkVb, hOwl4nVl0aR };
		SnapOptions = new SnapOptions();
	}

	protected override Visual GetVisualChild(int index)
	{
		if (index < 0 || index >= eZ8l4soFVon.Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		return eZ8l4soFVon[index];
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo info)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		base.OnRenderSizeChanged(info);
		if (!PaQl4wfSGMS && gsXl4ehr6rY != null)
		{
			Size newSize = info.NewSize;
			if (newSize.Width > 50.0)
			{
				newSize = info.NewSize;
				if (newSize.Height > 50.0)
				{
					PaQl4wfSGMS = true;
					nZZlKWLRRGO();
					return;
				}
			}
		}
		G6ElK8Fsb0U();
	}

	public void jADlK0XqaRQ(CanvasScene? canvasScene_1, bool bool_2 = false)
	{
		gsXl4ehr6rY = canvasScene_1;
		YJLl4HtEW5r.oTUl4uAjnyG(canvasScene_1 ?? new CanvasScene(Array.Empty<CanvasPrimitive>(), new DraftBounds(-5000.0, -5000.0, 5000.0, 5000.0)));
		xe3l4USiYmb = ((canvasScene_1 != null) ? new CanvasHitTester(YJLl4HtEW5r) : null);
		SgHl4L3NUuN = ((canvasScene_1 != null) ? new CanvasSnapEngine(canvasScene_1, YJLl4HtEW5r) : null);
		hjRl4iWx3rO.RemoveWhere((DraftEntityId id) => canvasScene_1 == null || !canvasScene_1.Primitives.Any((CanvasPrimitive item) => item.Id == id));
		if (bool_2 && canvasScene_1 != null)
		{
			PaQl4wfSGMS = true;
			nZZlKWLRRGO();
		}
		else if (PaQl4wfSGMS || canvasScene_1 == null || !(ActualWidth > 50.0) || ActualHeight <= 50.0)
		{
			G6ElK8Fsb0U();
		}
		else
		{
			PaQl4wfSGMS = true;
			nZZlKWLRRGO();
		}
	}

	public void y8YlK2N6oua(IEnumerable<DraftEntityId>? ienumerable_0)
	{
		hjRl4iWx3rO.Clear();
		if (ienumerable_0 != null)
		{
			foreach (DraftEntityId item in ienumerable_0)
			{
				hjRl4iWx3rO.Add(item);
			}
		}
		S2SlKdgcygY();
	}

	public void VMelKfDUuHZ(CanvasPrimitive? canvasPrimitive_2)
	{
		oX3l4lvfwdI = canvasPrimitive_2;
		S2SlKdgcygY();
	}

	public void F3glKIohwqp(IEnumerable<DraftValidationMessage>? issues)
	{
		gCvl4CXoK5X.Clear();
		if (issues != null)
		{
			gCvl4CXoK5X.AddRange(issues);
		}
		S2SlKdgcygY();
	}

	public void QOmlKy3IpGv(SnapResult? snapResult_1)
	{
		F64l4MRhttV = snapResult_1;
		ViflKzkw5d2();
	}

	public SnapResult? L0rlKSpCOoF(ScreenPoint screenPoint_0, DraftPoint? nullable_5 = null, DraftEntityId? nullable_6 = null)
	{
		return SgHl4L3NUuN?.XbAlomhWlLB(screenPoint_0, Viewport, SnapOptions, nullable_5, VisibilityOptions, nullable_6);
	}

	public void nZZlKWLRRGO()
	{
		if (gsXl4ehr6rY != null)
		{
			Viewport.Fit(gsXl4ehr6rY.Bounds, new ViewportSize(ActualWidth, ActualHeight));
			G6ElK8Fsb0U();
			fcYl4h3W9Nc?.Invoke(this, EventArgs.Empty);
		}
	}

	public void ZoomIn()
	{
		Viewport.FR0lAqexHIw(new ScreenPoint(ActualWidth * 0.5, ActualHeight * 0.5), 1.25);
		G6ElK8Fsb0U();
		fcYl4h3W9Nc?.Invoke(this, EventArgs.Empty);
	}

	public void ZoomOut()
	{
		Viewport.FR0lAqexHIw(new ScreenPoint(ActualWidth * 0.5, ActualHeight * 0.5), 0.8);
		G6ElK8Fsb0U();
		fcYl4h3W9Nc?.Invoke(this, EventArgs.Empty);
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseWheel(e);
		if (ViewMode != CanvasViewMode.View3D)
		{
			Point position = e.GetPosition(this);
			Viewport.FR0lAqexHIw(ubPlEZPOQge(position), (e.Delta <= 0) ? 0.8695652173913044 : 1.15);
			G6ElK8Fsb0U();
			fcYl4h3W9Nc?.Invoke(this, EventArgs.Empty);
			e.Handled = true;
			return;
		}
		Point position2 = e.GetPosition(this);
		double num = ((e.Delta > 0) ? 1.15 : 0.8695652173913044);
		double verl4ZkOGqg = Verl4ZkOGqg;
		Verl4ZkOGqg = Math.Max(0.05, Math.Min(25.0, Verl4ZkOGqg * num));
		double num2 = Verl4ZkOGqg / verl4ZkOGqg;
		double num3 = position2.X - (ActualWidth * 0.5 + U7Dl4P1lSI8);
		double num4 = position2.Y - (ActualHeight * 0.5 + wvtl4R3lZSU);
		U7Dl4P1lSI8 -= num3 * (num2 - 1.0);
		wvtl4R3lZSU -= num4 * (num2 - 1.0);
		G6ElK8Fsb0U();
		e.Handled = true;
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		Focus();
		Point position = e.GetPosition(this);
		if (ViewMode == CanvasViewMode.View3D)
		{
			if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right)
			{
				U8tl4JvneaV = position;
				wB0l4DaVIii = 0.0;
				CaptureMouse();
				e.Handled = true;
				return;
			}
			if (e.ChangedButton == MouseButton.Left)
			{
				U8tl4JvneaV = position;
				wB0l4DaVIii = 0.0;
				Fuil4xTEE9x = position;
				xpjl4mX7aHS = position;
				CaptureMouse();
				e.Handled = true;
				return;
			}
		}
		if (e.ChangedButton != MouseButton.Middle)
		{
			if (e.ChangedButton == MouseButton.Left)
			{
				ScreenPoint screenPoint = ubPlEZPOQge(position);
				if (!IsSelectionTool || !w2jlE9Ra4r2(screenPoint))
				{
					CanvasHitResult canvasHitResult = xe3l4USiYmb?.OJWlAPOkCoP(screenPoint, Viewport, 8.0, VisibilityOptions);
					SnapResult snapResult2 = L0rlKSpCOoF(screenPoint, CommandStartWorld);
					DraftPoint loI0k5lg2Z3RJo5lEPGj_ = snapResult2?.Point ?? Viewport.a4PlA7NOSCO(screenPoint);
					CanvasScene? canvasScene2 = gsXl4ehr6rY;
					if (canvasScene2 != null && canvasScene2.CadUnderlayData?.HasContent == true)
					{
						CadEntity cadEntity = TvtlKKBNdWd(screenPoint);
						if (cadEntity != null)
						{
							SelectedCadEntity = cadEntity;
							WtplEEeEAab?.Invoke(this, cadEntity);
						}
					}
					CanvasPointerPressed?.Invoke(this, new CanvasPointerEventArgs(screenPoint, loI0k5lg2Z3RJo5lEPGj_, canvasHitResult, snapResult2));
					if (IsSelectionTool && canvasHitResult == null)
					{
						Fuil4xTEE9x = position;
						xpjl4mX7aHS = position;
						CaptureMouse();
					}
				}
				else
				{
					CaptureMouse();
					e.Handled = true;
				}
			}
			else if (e.ChangedButton == MouseButton.Right)
			{
				CanvasOperationFinishRequested?.Invoke(this, EventArgs.Empty);
				e.Handled = true;
			}
		}
		else
		{
			alyl4cSxjj1 = position;
			CaptureMouse();
			e.Handled = true;
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Invalid comparison between Unknown and I4
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		Point value;
		if (ViewMode != CanvasViewMode.View3D || !U8tl4JvneaV.HasValue)
		{
			if (TUAl4jvFIGK == null || e.LeftButton != MouseButtonState.Pressed)
			{
				if (!Fuil4xTEE9x.HasValue || e.LeftButton != MouseButtonState.Pressed)
				{
					if (!alyl4cSxjj1.HasValue || e.MiddleButton != MouseButtonState.Pressed)
					{
						ScreenPoint screenPoint = ubPlEZPOQge(e.GetPosition(this));
						URIl49mLV2w = screenPoint;
						SnapResult snapResult2 = L0rlKSpCOoF(screenPoint, CommandStartWorld);
						QOmlKy3IpGv(snapResult2);
						DraftPoint loI0k5lg2Z3RJo5lEPGj_ = snapResult2?.Point ?? Viewport.a4PlA7NOSCO(screenPoint);
						CanvasHitResult fdyLGnlAmGRjZnHeqT7U_ = xe3l4USiYmb?.OJWlAPOkCoP(screenPoint, Viewport, 8.0, VisibilityOptions);
						CanvasScene? canvasScene2 = gsXl4ehr6rY;
						if (canvasScene2 == null || canvasScene2.CadUnderlayData?.HasContent != true)
						{
							if (HoveredCadEntity != null)
							{
								HoveredCadEntity = null;
								E1elEKrqwGh?.Invoke(this, null);
							}
						}
						else
						{
							CadEntity cadEntity = TvtlKKBNdWd(screenPoint);
							if (cadEntity != HoveredCadEntity)
							{
								HoveredCadEntity = cadEntity;
								E1elEKrqwGh?.Invoke(this, cadEntity);
							}
						}
						CanvasPointerMoved?.Invoke(this, new CanvasPointerEventArgs(screenPoint, loI0k5lg2Z3RJo5lEPGj_, fdyLGnlAmGRjZnHeqT7U_, snapResult2));
					}
					else
					{
						Point position = e.GetPosition(this);
						CanvasViewport viewport = Viewport;
						double x = position.X;
						value = alyl4cSxjj1.Value;
						double double_ = x - value.X;
						double y = position.Y;
						value = alyl4cSxjj1.Value;
						viewport.Ei8lAOPvo8e(double_, y - value.Y);
						alyl4cSxjj1 = position;
						G6ElK8Fsb0U();
						fcYl4h3W9Nc?.Invoke(this, EventArgs.Empty);
						e.Handled = true;
					}
				}
				else
				{
					xpjl4mX7aHS = e.GetPosition(this);
					ViflKzkw5d2();
				}
			}
			else
			{
				ScreenPoint dvgbDvlAbS9M0uR7hXcT_ = ubPlEZPOQge(e.GetPosition(this));
				DraftPoint? nullable_ = ((TUAl4jvFIGK.Points.Count > 0) ? new DraftPoint?(TUAl4jvFIGK.Points[(xrvl4Ns4r9G == 0 && TUAl4jvFIGK.Points.Count > 1) ? (TUAl4jvFIGK.Points.Count - 1) : 0]) : ((DraftPoint?)null));
				SnapResult snapResult3 = L0rlKSpCOoF(dvgbDvlAbS9M0uR7hXcT_, nullable_, TUAl4jvFIGK.Id);
				QOmlKy3IpGv(snapResult3);
				DraftPoint draftPoint_2 = snapResult3?.Point ?? Viewport.a4PlA7NOSCO(dvgbDvlAbS9M0uR7hXcT_);
				VMelKfDUuHZ(GNHlExOAbpf(TUAl4jvFIGK, xrvl4Ns4r9G, draftPoint_2));
			}
			return;
		}
		Point position2 = e.GetPosition(this);
		double x2 = position2.X;
		value = U8tl4JvneaV.Value;
		double num = x2 - value.X;
		double y2 = position2.Y;
		value = U8tl4JvneaV.Value;
		double num2 = y2 - value.Y;
		U8tl4JvneaV = position2;
		wB0l4DaVIii += Math.Abs(num) + Math.Abs(num2);
		if (e.RightButton != MouseButtonState.Pressed && (e.MiddleButton != MouseButtonState.Pressed || (Keyboard.Modifiers & (ModifierKeys)4) != (ModifierKeys)4))
		{
			if (e.MiddleButton != MouseButtonState.Pressed)
			{
				if (e.LeftButton == MouseButtonState.Pressed && Fuil4xTEE9x.HasValue)
				{
					xpjl4mX7aHS = position2;
					ViflKzkw5d2();
				}
			}
			else
			{
				U7Dl4P1lSI8 += num;
				wvtl4R3lZSU += num2;
				G6ElK8Fsb0U();
			}
		}
		else
		{
			kaSl4TiQHUn = (kaSl4TiQHUn + num * 0.6) % 360.0;
			Vk5l43lc85j = Math.Max(-88.0, Math.Min(88.0, Vk5l43lc85j + num2 * 0.6));
			G6ElK8Fsb0U();
		}
		e.Handled = true;
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Invalid comparison between Unknown and I4
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Invalid comparison between Unknown and I4
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseUp(e);
		if (ViewMode != CanvasViewMode.View3D || !U8tl4JvneaV.HasValue)
		{
			if (e.ChangedButton != MouseButton.Left || TUAl4jvFIGK == null)
			{
				if (e.ChangedButton != MouseButton.Left || !Fuil4xTEE9x.HasValue)
				{
					if (e.ChangedButton == MouseButton.Middle)
					{
						alyl4cSxjj1 = null;
						ReleaseMouseCapture();
						e.Handled = true;
					}
					return;
				}
				Point position = e.GetPosition(this);
				Point value = Fuil4xTEE9x.Value;
				Fuil4xTEE9x = null;
				xpjl4mX7aHS = null;
				ViflKzkw5d2();
				ReleaseMouseCapture();
				if (!(Math.Abs(position.X - value.X) < 4.0) || Math.Abs(position.Y - value.Y) >= 4.0)
				{
					DraftPoint draftPoint2 = Viewport.a4PlA7NOSCO(ubPlEZPOQge(value));
					DraftPoint draftPoint3 = Viewport.a4PlA7NOSCO(ubPlEZPOQge(position));
					DraftBounds ttgwUOlArLKfEsVgoBqG_ = new DraftBounds(Math.Min(draftPoint2.X, draftPoint3.X), Math.Min(draftPoint2.Y, draftPoint3.Y), Math.Max(draftPoint2.X, draftPoint3.X), Math.Max(draftPoint2.Y, draftPoint3.Y));
					SelectionBoxCompleted?.Invoke(this, new SelectionRectangleEventArgs(ttgwUOlArLKfEsVgoBqG_, position.X < value.X, (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2));
				}
				e.Handled = true;
			}
			else
			{
				ScreenPoint dvgbDvlAbS9M0uR7hXcT_ = ubPlEZPOQge(e.GetPosition(this));
				DraftPoint? nullable_ = ((TUAl4jvFIGK.Points.Count <= 0) ? ((DraftPoint?)null) : new DraftPoint?(TUAl4jvFIGK.Points[(xrvl4Ns4r9G == 0 && TUAl4jvFIGK.Points.Count > 1) ? (TUAl4jvFIGK.Points.Count - 1) : 0]));
				DraftPoint loI0k5lg2Z3RJo5lEPGj_ = L0rlKSpCOoF(dvgbDvlAbS9M0uR7hXcT_, nullable_, TUAl4jvFIGK.Id)?.Point ?? Viewport.a4PlA7NOSCO(dvgbDvlAbS9M0uR7hXcT_);
				GripMoveCompleted?.Invoke(this, new VertexDragEventArgs(TUAl4jvFIGK.Id, xrvl4Ns4r9G, loI0k5lg2Z3RJo5lEPGj_));
				TUAl4jvFIGK = null;
				xrvl4Ns4r9G = -1;
				VMelKfDUuHZ(null);
				QOmlKy3IpGv(null);
				ReleaseMouseCapture();
				e.Handled = true;
			}
			return;
		}
		Point position2 = e.GetPosition(this);
		System.Windows.Point? fuil4xTEE9x = Fuil4xTEE9x;
		U8tl4JvneaV = null;
		Fuil4xTEE9x = null;
		xpjl4mX7aHS = null;
		ViflKzkw5d2();
		ReleaseMouseCapture();
		bool flag = (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2;
		if (e.ChangedButton == MouseButton.Left && Document != null)
		{
			if (!(wB0l4DaVIii < 6.0))
			{
				if (fuil4xTEE9x.HasValue)
				{
					Point value2 = fuil4xTEE9x.Value;
					double num = Math.Min(value2.X, position2.X);
					value2 = fuil4xTEE9x.Value;
					double num2 = Math.Min(value2.Y, position2.Y);
					double x = position2.X;
					value2 = fuil4xTEE9x.Value;
					double val = Math.Abs(x - value2.X);
					double y = position2.Y;
					value2 = fuil4xTEE9x.Value;
					double val2 = Math.Abs(y - value2.Y);
					HashSet<DraftEntityId> ireadOnlyCollection_ = Canvas3DRenderer.h9FlALRVxTV(new Rect(num, num2, Math.Max(1.0, val), Math.Max(1.0, val2)), Document, ActualWidth, ActualHeight, kaSl4TiQHUn, Vk5l43lc85j, Verl4ZkOGqg, U7Dl4P1lSI8, wvtl4R3lZSU, VisibilityOptions);
					ii7l4v0j02m?.Invoke(this, new ElementsSelectedEventArgs(ireadOnlyCollection_, flag));
				}
			}
			else
			{
				DraftEntityId? draftEntityId = Canvas3DRenderer.h8ClACuN931(position2, Document, ActualWidth, ActualHeight, kaSl4TiQHUn, Vk5l43lc85j, Verl4ZkOGqg, U7Dl4P1lSI8, wvtl4R3lZSU, VisibilityOptions);
				if (draftEntityId.HasValue)
				{
					lKhl4bgYhY2?.Invoke(this, new ElementClickedEventArgs(draftEntityId.Value, flag));
				}
				else if (!flag)
				{
					lKhl4bgYhY2?.Invoke(this, new ElementClickedEventArgs(DraftEntityId.JrTlqZKFeFQ, bool_1: false));
				}
			}
			G6ElK8Fsb0U();
		}
		e.Handled = true;
	}

	private void G6ElK8Fsb0U()
	{
		if (!(ActualWidth >= 1.0) || !(ActualHeight >= 1.0))
		{
			return;
		}
		try
		{
			if (ViewMode != CanvasViewMode.View3D)
			{
				if (ViewMode != CanvasViewMode.Elevation)
				{
					wMKlK5QBOb1();
					wXilKYGugyc();
					S2SlKdgcygY();
					ViflKzkw5d2();
				}
				else
				{
					TKalEPTOaBM();
				}
			}
			else
			{
				Yy6lER6BKPS();
			}
		}
		catch (Exception value)
		{
			Trace.WriteLine($"[StructuralCanvasHost] RenderAll error: {value}");
		}
	}

	private void wMKlK5QBOb1()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		using DrawingContext drawingContext = ODplEtxW0fR.RenderOpen();
		Brush brush = ((!IsWhiteBackground) ? rw3lEcnR7KF("CanvasBgBrush", SystemColors.WindowBrush) : new SolidColorBrush(Color.FromRgb(248, 250, 252)));
		drawingContext.DrawRectangle(brush, null, new Rect(0.0, 0.0, Math.Max(0.0, ActualWidth), Math.Max(0.0, ActualHeight)));
		if (gsXl4ehr6rY == null)
		{
			return;
		}
		NFllKuQiUyt(drawingContext);
		pARlKqOywuS(drawingContext);
		Pen pen;
		if (!IsWhiteBackground)
		{
			pen = u9xlE3yE19o(rw3lEcnR7KF("BorderBrush", SystemColors.ControlDarkBrush), 1.0, new DoubleCollection { 4.0, 4.0 });
		}
		else
		{
			Pen pen2 = new Pen(new SolidColorBrush(Color.FromArgb(180, 100, 116, 139)), 1.0);
			pen2.DashStyle = new DashStyle(new double[2] { 5.0, 4.0 }, 0.0);
			pen = pen2;
		}
		Pen pen3 = pen;
		((Freezable)pen3).Freeze();
		Pen pen4 = ((!IsWhiteBackground) ? u9xlE3yE19o(rw3lEcnR7KF("WarningBrush", SystemColors.HighlightBrush), 1.5) : new Pen(new SolidColorBrush(Color.FromRgb(220, 38, 38)), 1.6));
		((Freezable)pen4).Freeze();
		List<CanvasPrimitive> list = new List<CanvasPrimitive>();
		bool flag = VisibilityOptions?.ShowGrids ?? true;
		bool flag2 = VisibilityOptions?.ShowSiteBoundary ?? true;
		bool flag3 = VisibilityOptions?.ShowDimensions ?? true;
		foreach (CanvasPrimitive primitive in gsXl4ehr6rY.Primitives)
		{
			if ((primitive.Kind == CanvasPrimitiveKind.Grid) & flag)
			{
				CeOlEmEbeGe(drawingContext, primitive, pen3, null);
				list.Add(primitive);
			}
			else if ((primitive.Kind == CanvasPrimitiveKind.SiteBoundary) & flag2)
			{
				CeOlEmEbeGe(drawingContext, primitive, pen4, null);
			}
		}
		if (flag)
		{
			foreach (CanvasPrimitive item in list)
			{
				if (!string.IsNullOrWhiteSpace(item.Label) && item.Points.Count >= 2)
				{
					ScreenPoint screenPoint = Viewport.lULlAuy1jVU(item.Points[0]);
					ScreenPoint screenPoint2 = Viewport.lULlAuy1jVU(item.Points[1]);
					UUUlEji1KrA(drawingContext, item.Label, screenPoint.X, screenPoint.Y);
					UUUlEji1KrA(drawingContext, item.Label, screenPoint2.X, screenPoint2.Y);
				}
			}
		}
		if (flag3 & flag)
		{
			BdJlENagnd7(drawingContext, list);
		}
	}

	private void NFllKuQiUyt(DrawingContext drawingContext_0)
	{
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_085b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b79: Unknown result type (might be due to invalid IL or missing references)
		if (gsXl4ehr6rY?.UnderlayData == null)
		{
			return;
		}
		LinkUnderlayData underlayData = gsXl4ehr6rY.UnderlayData;
		UnderlayVisibilityOptions underlayOptions = gsXl4ehr6rY.UnderlayOptions;
		if (underlayOptions != null && !underlayOptions.ShowUnderlay)
		{
			return;
		}
		try
		{
			double num = underlayOptions?.Opacity ?? 0.35;
			byte a = (byte)(num * 30.0);
			byte a2 = (byte)(num * 130.0);
			bool flag;
			if (flag = underlayData.Outlines.Count > 0)
			{
				DSblK1OChY9(drawingContext_0, underlayData, underlayOptions, num);
			}
			if (!flag && (underlayOptions == null || underlayOptions.ShowWalls))
			{
				Brush brush = inLlKoBuOTx(new SolidColorBrush(Color.FromArgb(a, 71, 85, 105)));
				Pen pen = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb(a2, 100, 116, 139)), 0.7));
				foreach (UnderlayWall wall in underlayData.Walls)
				{
					IReadOnlyList<DraftPoint> polygon = wall.Polygon;
					if (polygon == null || polygon.Count < 3)
					{
						continue;
					}
					StreamGeometry streamGeometry = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
					{
						ScreenPoint screenPoint = Viewport.lULlAuy1jVU(polygon[0]);
						streamGeometryContext.BeginFigure(new Point(screenPoint.X, screenPoint.Y), isFilled: true, isClosed: true);
						for (int i = 1; i < polygon.Count; i++)
						{
							ScreenPoint screenPoint2 = Viewport.lULlAuy1jVU(polygon[i]);
							streamGeometryContext.LineTo(new Point(screenPoint2.X, screenPoint2.Y), isStroked: true, isSmoothJoin: false);
						}
					}
					((Freezable)streamGeometry).Freeze();
					drawingContext_0.DrawGeometry(brush, pen, streamGeometry);
				}
			}
			if (!flag && (underlayOptions == null || underlayOptions.ShowColumns))
			{
				Brush brush2 = inLlKoBuOTx(new SolidColorBrush(Color.FromArgb((byte)(num * 40.0), 71, 85, 105)));
				Pen pen2 = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb(a2, 148, 163, 184)), 0.8));
				foreach (UnderlayColumn column in underlayData.Columns)
				{
					if (column.Polygon.Count < 3)
					{
						continue;
					}
					StreamGeometry streamGeometry2 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
					{
						ScreenPoint screenPoint3 = Viewport.lULlAuy1jVU(column.Polygon[0]);
						streamGeometryContext2.BeginFigure(new Point(screenPoint3.X, screenPoint3.Y), isFilled: true, isClosed: true);
						for (int j = 1; j < column.Polygon.Count; j++)
						{
							ScreenPoint screenPoint4 = Viewport.lULlAuy1jVU(column.Polygon[j]);
							streamGeometryContext2.LineTo(new Point(screenPoint4.X, screenPoint4.Y), isStroked: true, isSmoothJoin: false);
						}
					}
					((Freezable)streamGeometry2).Freeze();
					drawingContext_0.DrawGeometry(brush2, pen2, streamGeometry2);
					ScreenPoint screenPoint5 = Viewport.lULlAuy1jVU(column.Polygon[0]);
					ScreenPoint screenPoint6 = Viewport.lULlAuy1jVU(column.Polygon[2 % column.Polygon.Count]);
					drawingContext_0.DrawLine(pen2, new Point(screenPoint5.X, screenPoint5.Y), new Point(screenPoint6.X, screenPoint6.Y));
				}
			}
			Pen pen4;
			if (underlayOptions == null || underlayOptions.ShowDoorsWindows)
			{
				Pen pen3 = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb(a2, 180, 83, 9)), 0.7));
				pen4 = new Pen(new SolidColorBrush(Color.FromArgb((byte)(num * 90.0), 180, 83, 9)), 0.6);
				pen4.DashStyle = new DashStyle(new double[2] { 3.0, 2.0 }, 0.0);
				Pen pen5 = inLlKoBuOTx(pen4);
				Pen pen6 = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb(a2, 14, 116, 144)), 0.7));
				foreach (UnderlayDoor door in underlayData.Doors)
				{
					ScreenPoint screenPoint7 = Viewport.lULlAuy1jVU(door.HingePoint);
					DraftVector2 draftVector2 = door.Direction.SV0lg1UGYiP();
					DraftPoint loI0k5lg2Z3RJo5lEPGj_ = door.HingePoint + draftVector2 * door.WidthMm;
					ScreenPoint screenPoint8 = Viewport.lULlAuy1jVU(loI0k5lg2Z3RJo5lEPGj_);
					drawingContext_0.DrawLine(pen3, new Point(screenPoint7.X, screenPoint7.Y), new Point(screenPoint8.X, screenPoint8.Y));
					DraftPoint draftPoint_2 = door.HingePoint + door.Direction * door.WidthMm;
					ScreenPoint screenPoint9 = Viewport.lULlAuy1jVU(draftPoint_2);
					double num2 = Viewport.hIFlA1DiIyH(door.WidthMm);
					if (num2 > 1.0 && !double.IsNaN(num2) && !double.IsInfinity(num2) && !double.IsNaN(screenPoint9.X) && !double.IsNaN(screenPoint9.Y) && !double.IsNaN(screenPoint8.X) && !double.IsNaN(screenPoint8.Y))
					{
						StreamGeometry streamGeometry3 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
						{
							streamGeometryContext3.BeginFigure(new Point(screenPoint9.X, screenPoint9.Y), isFilled: false, isClosed: false);
							streamGeometryContext3.ArcTo(new Point(screenPoint8.X, screenPoint8.Y), new Size(num2, num2), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
						}
						((Freezable)streamGeometry3).Freeze();
						drawingContext_0.DrawGeometry(null, pen5, streamGeometry3);
					}
				}
				foreach (UnderlayWindow window in underlayData.Windows)
				{
					DraftVector2 draftVector22 = window.Direction.SV0lg1UGYiP();
					DraftPoint draftPoint_3 = window.Location - draftVector22 * (window.WidthMm * 0.5);
					DraftPoint draftPoint_4 = window.Location + draftVector22 * (window.WidthMm * 0.5);
					ScreenPoint screenPoint10 = Viewport.lULlAuy1jVU(draftPoint_3);
					ScreenPoint screenPoint11 = Viewport.lULlAuy1jVU(draftPoint_4);
					drawingContext_0.DrawLine(pen6, new Point(screenPoint10.X, screenPoint10.Y), new Point(screenPoint11.X, screenPoint11.Y));
				}
			}
			if (!flag && (underlayOptions == null || underlayOptions.ShowStairs))
			{
				Pen pen7 = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb(a2, 107, 114, 128)), 0.6));
				foreach (UnderlayStair stair in underlayData.Stairs)
				{
					if (stair.Boundary.Count >= 3)
					{
						for (int k = 0; k < stair.Boundary.Count; k++)
						{
							ScreenPoint screenPoint12 = Viewport.lULlAuy1jVU(stair.Boundary[k]);
							ScreenPoint screenPoint13 = Viewport.lULlAuy1jVU(stair.Boundary[(k + 1) % stair.Boundary.Count]);
							drawingContext_0.DrawLine(pen7, new Point(screenPoint12.X, screenPoint12.Y), new Point(screenPoint13.X, screenPoint13.Y));
						}
					}
					foreach (DraftSegment riserLine in stair.RiserLines)
					{
						ScreenPoint screenPoint14 = Viewport.lULlAuy1jVU(riserLine.Start);
						ScreenPoint screenPoint15 = Viewport.lULlAuy1jVU(riserLine.End);
						drawingContext_0.DrawLine(pen7, new Point(screenPoint14.X, screenPoint14.Y), new Point(screenPoint15.X, screenPoint15.Y));
					}
				}
			}
			if (underlayOptions != null && !underlayOptions.ShowFloors)
			{
				return;
			}
			pen4 = new Pen(new SolidColorBrush(Color.FromArgb(a2, 180, 83, 9)), 0.8);
			pen4.DashStyle = new DashStyle(new double[2] { 6.0, 3.0 }, 0.0);
			Pen pen8 = inLlKoBuOTx(pen4);
			Brush brush3 = inLlKoBuOTx(new SolidColorBrush(Color.FromArgb((byte)(num * 15.0), 180, 83, 9)));
			pen4 = new Pen(new SolidColorBrush(Color.FromArgb(a2, 185, 28, 28)), 0.8);
			pen4.DashStyle = new DashStyle(new double[2] { 4.0, 2.0 }, 0.0);
			Pen pen9 = inLlKoBuOTx(pen4);
			Brush brush4 = inLlKoBuOTx(new SolidColorBrush(Color.FromArgb((byte)(num * 20.0), 185, 28, 28)));
			foreach (UnderlayFloor floor in underlayData.Floors)
			{
				if (floor.OuterBoundary.Count >= 3)
				{
					StreamGeometry streamGeometry4 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext4 = streamGeometry4.Open())
					{
						ScreenPoint screenPoint16 = Viewport.lULlAuy1jVU(floor.OuterBoundary[0]);
						streamGeometryContext4.BeginFigure(new Point(screenPoint16.X, screenPoint16.Y), isFilled: true, isClosed: true);
						for (int l = 1; l < floor.OuterBoundary.Count; l++)
						{
							ScreenPoint screenPoint17 = Viewport.lULlAuy1jVU(floor.OuterBoundary[l]);
							streamGeometryContext4.LineTo(new Point(screenPoint17.X, screenPoint17.Y), isStroked: true, isSmoothJoin: false);
						}
					}
					((Freezable)streamGeometry4).Freeze();
					drawingContext_0.DrawGeometry(brush3, pen8, streamGeometry4);
				}
				foreach (IReadOnlyList<DraftPoint> openingBoundary in floor.OpeningBoundaries)
				{
					if (openingBoundary.Count < 3)
					{
						continue;
					}
					StreamGeometry streamGeometry5 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext5 = streamGeometry5.Open())
					{
						ScreenPoint screenPoint18 = Viewport.lULlAuy1jVU(openingBoundary[0]);
						streamGeometryContext5.BeginFigure(new Point(screenPoint18.X, screenPoint18.Y), isFilled: true, isClosed: true);
						for (int m = 1; m < openingBoundary.Count; m++)
						{
							ScreenPoint screenPoint19 = Viewport.lULlAuy1jVU(openingBoundary[m]);
							streamGeometryContext5.LineTo(new Point(screenPoint19.X, screenPoint19.Y), isStroked: true, isSmoothJoin: false);
						}
					}
					((Freezable)streamGeometry5).Freeze();
					drawingContext_0.DrawGeometry(brush4, pen9, streamGeometry5);
					if (openingBoundary.Count == 4)
					{
						ScreenPoint screenPoint20 = Viewport.lULlAuy1jVU(openingBoundary[0]);
						ScreenPoint screenPoint21 = Viewport.lULlAuy1jVU(openingBoundary[1]);
						ScreenPoint screenPoint22 = Viewport.lULlAuy1jVU(openingBoundary[2]);
						ScreenPoint screenPoint23 = Viewport.lULlAuy1jVU(openingBoundary[3]);
						drawingContext_0.DrawLine(pen9, new Point(screenPoint20.X, screenPoint20.Y), new Point(screenPoint22.X, screenPoint22.Y));
						drawingContext_0.DrawLine(pen9, new Point(screenPoint21.X, screenPoint21.Y), new Point(screenPoint23.X, screenPoint23.Y));
					}
				}
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine($"[StructuralCanvasHost] DrawLinkUnderlay error: {ex}");
			UjglKFkYlyc(ex);
		}
	}

	private void DSblK1OChY9(DrawingContext drawingContext_0, LinkUnderlayData linkUnderlayData_0, UnderlayVisibilityOptions? opt, double double_6)
	{
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		byte a = (byte)(double_6 * (double)(IsWhiteBackground ? 45 : 35));
		byte a2 = (byte)(double_6 * (double)(IsWhiteBackground ? 175 : 135));
		Color color = ((!IsWhiteBackground) ? Color.FromRgb(100, 116, 139) : Color.FromRgb(51, 65, 85));
		Color color2 = (IsWhiteBackground ? Color.FromRgb(148, 163, 184) : Color.FromRgb(71, 85, 105));
		Brush brush = inLlKoBuOTx(new SolidColorBrush(Color.FromArgb(a, color2.R, color2.G, color2.B)));
		Pen pen = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb(a2, color.R, color.G, color.B)), IsWhiteBackground ? 0.85 : 0.7));
		Pen pen2 = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb((byte)(double_6 * 90.0), color.R, color.G, color.B)), 0.6));
		Brush brush2 = inLlKoBuOTx(new SolidColorBrush(Color.FromArgb((byte)(double_6 * 45.0), color2.R, color2.G, color2.B)));
		Pen pen3 = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb(a2, color.R, color.G, color.B)), 0.85));
		Brush brush3 = inLlKoBuOTx(new SolidColorBrush(Color.FromArgb((byte)(double_6 * 20.0), 107, 114, 128)));
		Pen pen4 = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb(a2, (byte)(IsWhiteBackground ? 71 : 107), (byte)(IsWhiteBackground ? 85 : 114), (byte)(IsWhiteBackground ? 105 : 128))), 0.6));
		Brush brush4 = inLlKoBuOTx(new SolidColorBrush(Color.FromArgb((byte)(double_6 * 20.0), 180, 83, 9)));
		Pen pen5 = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb(a2, 180, 83, 9)), 0.65));
		Brush brush5 = inLlKoBuOTx(new SolidColorBrush(Color.FromArgb((byte)(double_6 * 15.0), 100, 116, 139)));
		Pen pen6 = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb(a2, (byte)(IsWhiteBackground ? 71 : 100), (byte)((!IsWhiteBackground) ? 116 : 85), (byte)((!IsWhiteBackground) ? 139 : 105))), 0.5));
		Brush brush6 = inLlKoBuOTx(new SolidColorBrush(Color.FromArgb((byte)(double_6 * 20.0), 14, 116, 144)));
		Pen pen7 = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb(a2, 14, 116, 144)), 0.6));
		Brush brush7 = inLlKoBuOTx(new SolidColorBrush(Color.FromArgb((byte)(double_6 * 15.0), 75, 85, 99)));
		Pen pen8 = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb(a2, 75, 85, 99)), 0.5));
		foreach (UnderlayOutline outline in linkUnderlayData_0.Outlines)
		{
			if (outline.Points.Count < 2)
			{
				continue;
			}
			Brush brush8;
			Pen pen9;
			switch (outline.Kind)
			{
			default:
				if (opt == null || opt.ShowOther)
				{
					brush8 = brush7;
					pen9 = pen8;
					break;
				}
				continue;
			case UnderlayOutlineKind.Stair:
				if (opt != null && !opt.ShowStairs)
				{
					continue;
				}
				brush8 = brush3;
				pen9 = pen4;
				break;
			case UnderlayOutlineKind.Plumbing:
				if (opt != null && !opt.ShowPlumbing)
				{
					continue;
				}
				brush8 = brush6;
				pen9 = pen7;
				break;
			case UnderlayOutlineKind.Column:
				if (opt != null && !opt.ShowColumns)
				{
					continue;
				}
				brush8 = brush2;
				pen9 = pen3;
				break;
			case UnderlayOutlineKind.Furniture:
				if (opt != null && !opt.ShowFurniture)
				{
					continue;
				}
				brush8 = brush5;
				pen9 = pen6;
				break;
			case UnderlayOutlineKind.Wall:
				if (opt != null && !opt.ShowWalls)
				{
					continue;
				}
				brush8 = brush;
				pen9 = pen;
				break;
			case UnderlayOutlineKind.Floor:
			case UnderlayOutlineKind.Roof:
			case UnderlayOutlineKind.Ceiling:
				if (opt != null && !opt.ShowFloors)
				{
					continue;
				}
				brush8 = brush7;
				pen9 = pen8;
				break;
			case UnderlayOutlineKind.DoorWindow:
				if (opt == null || opt.ShowDoorsWindows)
				{
					brush8 = brush4;
					pen9 = pen5;
					break;
				}
				continue;
			}
			if (outline.Points.Count != 2)
			{
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					ScreenPoint screenPoint = Viewport.lULlAuy1jVU(outline.Points[0]);
					streamGeometryContext.BeginFigure(new Point(screenPoint.X, screenPoint.Y), isFilled: true, isClosed: true);
					for (int i = 1; i < outline.Points.Count; i++)
					{
						ScreenPoint screenPoint2 = Viewport.lULlAuy1jVU(outline.Points[i]);
						streamGeometryContext.LineTo(new Point(screenPoint2.X, screenPoint2.Y), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry).Freeze();
				drawingContext_0.DrawGeometry(brush8, pen9, streamGeometry);
				if (outline.Kind != UnderlayOutlineKind.Wall || outline.Points.Count < 3)
				{
					continue;
				}
				drawingContext_0.PushClip(streamGeometry);
				double num = double.MaxValue;
				double num2 = double.MinValue;
				double num3 = double.MaxValue;
				double num4 = double.MinValue;
				for (int j = 0; j < outline.Points.Count; j++)
				{
					DraftPoint draftPoint2 = outline.Points[j];
					if (!(draftPoint2.X >= num))
					{
						num = draftPoint2.X;
					}
					if (!(draftPoint2.X <= num2))
					{
						num2 = draftPoint2.X;
					}
					if (!(draftPoint2.Y >= num3))
					{
						num3 = draftPoint2.Y;
					}
					if (!(draftPoint2.Y <= num4))
					{
						num4 = draftPoint2.Y;
					}
				}
				double num5 = 200.0;
				for (double num6 = num - (num4 - num3); num6 <= num2 + num5; num6 += num5)
				{
					DraftPoint loI0k5lg2Z3RJo5lEPGj_ = new DraftPoint(num6, num3);
					DraftPoint draftPoint_2 = new DraftPoint(num6 + (num4 - num3), num4);
					ScreenPoint screenPoint3 = Viewport.lULlAuy1jVU(loI0k5lg2Z3RJo5lEPGj_);
					ScreenPoint screenPoint4 = Viewport.lULlAuy1jVU(draftPoint_2);
					drawingContext_0.DrawLine(pen2, new Point(screenPoint3.X, screenPoint3.Y), new Point(screenPoint4.X, screenPoint4.Y));
				}
				drawingContext_0.Pop();
			}
			else
			{
				ScreenPoint screenPoint5 = Viewport.lULlAuy1jVU(outline.Points[0]);
				ScreenPoint screenPoint6 = Viewport.lULlAuy1jVU(outline.Points[1]);
				drawingContext_0.DrawLine(pen9, new Point(screenPoint5.X, screenPoint5.Y), new Point(screenPoint6.X, screenPoint6.Y));
			}
		}
	}

	private Pen kYPlK7iLruV(Color color_0, double double_6 = 0.9)
	{
		uint key = (uint)((color_0.A << 24) | (color_0.R << 16) | (color_0.G << 8) | color_0.B);
		if (!qrBl4QB16GZ.TryGetValue(key, out Pen value))
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
			((Freezable)solidColorBrush).Freeze();
			value = new Pen(solidColorBrush, double_6);
			((Freezable)value).Freeze();
			qrBl4QB16GZ[key] = value;
		}
		return value;
	}

	private Brush jpNlKOyCVAQ(Color color_0)
	{
		uint key = (uint)((color_0.A << 24) | (color_0.R << 16) | (color_0.G << 8) | color_0.B);
		if (!TARl46AUVv4.TryGetValue(key, out Brush value))
		{
			value = new SolidColorBrush(color_0);
			((Freezable)value).Freeze();
			TARl46AUVv4[key] = value;
		}
		return value;
	}

	private void pARlKqOywuS(DrawingContext drawingContext_0)
	{
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		if (gsXl4ehr6rY?.CadUnderlayData == null || !gsXl4ehr6rY.CadUnderlayData.HasContent)
		{
			return;
		}
		CadUnderlayData cadUnderlayData = gsXl4ehr6rY.CadUnderlayData;
		CadUnderlayOptions cadUnderlayOptions = gsXl4ehr6rY.CadUnderlayOptions;
		if (cadUnderlayOptions != null && !cadUnderlayOptions.ShowCadUnderlay)
		{
			return;
		}
		try
		{
			double num = cadUnderlayOptions?.Opacity ?? 0.7;
			bool flag = cadUnderlayOptions?.ShowText ?? true;
			bool flag2 = cadUnderlayOptions?.UseCadColors ?? true;
			HashSet<string> hashSet = new HashSet<string>(from l in cadUnderlayData.Layers
				where !l.IsVisible
				select l.Name, StringComparer.OrdinalIgnoreCase);
			byte a = (byte)(num * 255.0);
			byte a2 = (byte)(num * 45.0);
			Color color = (IsWhiteBackground ? Color.FromRgb(51, 65, 85) : Color.FromRgb(148, 163, 184));
			ScreenPoint dvgbDvlAbS9M0uR7hXcT_ = new ScreenPoint(0.0, 0.0);
			ScreenPoint screenPoint_2 = new ScreenPoint(Math.Max(10.0, ActualWidth), Math.Max(10.0, ActualHeight));
			DraftPoint draftPoint2 = Viewport.a4PlA7NOSCO(dvgbDvlAbS9M0uR7hXcT_);
			DraftPoint draftPoint3 = Viewport.a4PlA7NOSCO(screenPoint_2);
			double num2 = Math.Min(draftPoint2.X, draftPoint3.X) - 200.0;
			double num3 = Math.Max(draftPoint2.X, draftPoint3.X) + 200.0;
			double num4 = Math.Min(draftPoint2.Y, draftPoint3.Y) - 200.0;
			double num5 = Math.Max(draftPoint2.Y, draftPoint3.Y) + 200.0;
			double scale = Viewport.Scale;
			IReadOnlyList<CadEntity> entities = cadUnderlayData.Entities;
			for (int num6 = 0; num6 < entities.Count; num6++)
			{
				CadEntity cadEntity = entities[num6];
				if (hashSet.Contains(cadEntity.LayerName) || !(cadEntity.MaxX >= num2) || cadEntity.MinX > num3 || cadEntity.MaxY < num4 || cadEntity.MinY > num5)
				{
					continue;
				}
				Color color2 = ((!flag2) ? color : cadEntity.Color);
				Color color_ = Color.FromArgb(a, color2.R, color2.G, color2.B);
				Pen pen = kYPlK7iLruV(color_);
				switch (cadEntity.EntityType)
				{
				case CadEntityType.Line:
					if (cadEntity.Points.Count >= 2)
					{
						ScreenPoint screenPoint2 = Viewport.lULlAuy1jVU(cadEntity.Points[0]);
						ScreenPoint screenPoint3 = Viewport.lULlAuy1jVU(cadEntity.Points[1]);
						drawingContext_0.DrawLine(pen, new Point(screenPoint2.X, screenPoint2.Y), new Point(screenPoint3.X, screenPoint3.Y));
					}
					break;
				case CadEntityType.Polyline:
				case CadEntityType.Circle:
				case CadEntityType.Arc:
				case CadEntityType.Hatch:
				case CadEntityType.Insert:
				case CadEntityType.Other:
				{
					if (cadEntity.Points.Count < 2)
					{
						break;
					}
					StreamGeometry streamGeometry = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
					{
						ScreenPoint screenPoint4 = Viewport.lULlAuy1jVU(cadEntity.Points[0]);
						streamGeometryContext.BeginFigure(new Point(screenPoint4.X, screenPoint4.Y), cadEntity.IsClosed, cadEntity.IsClosed);
						for (int num8 = 1; num8 < cadEntity.Points.Count; num8++)
						{
							ScreenPoint screenPoint5 = Viewport.lULlAuy1jVU(cadEntity.Points[num8]);
							streamGeometryContext.LineTo(new Point(screenPoint5.X, screenPoint5.Y), isStroked: true, isSmoothJoin: false);
						}
					}
					((Freezable)streamGeometry).Freeze();
					Brush brush = null;
					if ((cadEntity.IsRectangle || cadEntity.EntityType == CadEntityType.Hatch) && cadEntity.IsClosed)
					{
						Color color_2 = Color.FromArgb(a2, color2.R, color2.G, color2.B);
						brush = jpNlKOyCVAQ(color_2);
					}
					drawingContext_0.DrawGeometry(brush, pen, streamGeometry);
					break;
				}
				case CadEntityType.Text:
				case CadEntityType.MText:
					if (flag && !string.IsNullOrWhiteSpace(cadEntity.TextContent) && cadEntity.Points.Count > 0)
					{
						double num7 = cadEntity.TextHeight * scale;
						if (num7 >= 7.0 && num7 <= 40.0)
						{
							ScreenPoint screenPoint = Viewport.lULlAuy1jVU(cadEntity.Points[0]);
							FormattedText formattedText = new FormattedText(cadEntity.TextContent, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), Math.Min(28.0, num7), jpNlKOyCVAQ(color_), VisualTreeHelper.GetDpi(this).PixelsPerDip);
							drawingContext_0.DrawText(formattedText, new Point(screenPoint.X, screenPoint.Y - formattedText.Height));
						}
					}
					break;
				}
			}
			if (cadUnderlayData.WorldScopeMinX.HasValue && cadUnderlayData.WorldScopeMaxX.HasValue && cadUnderlayData.WorldScopeMinY.HasValue && cadUnderlayData.WorldScopeMaxY.HasValue)
			{
				ScreenPoint screenPoint6 = Viewport.lULlAuy1jVU(new DraftPoint(cadUnderlayData.WorldScopeMinX.Value, cadUnderlayData.WorldScopeMinY.Value));
				ScreenPoint screenPoint7 = Viewport.lULlAuy1jVU(new DraftPoint(cadUnderlayData.WorldScopeMaxX.Value, cadUnderlayData.WorldScopeMaxY.Value));
				Rect rectangle = new Rect(new Point(Math.Min(screenPoint6.X, screenPoint7.X), Math.Min(screenPoint6.Y, screenPoint7.Y)), new Point(Math.Max(screenPoint6.X, screenPoint7.X), Math.Max(screenPoint6.Y, screenPoint7.Y)));
				Pen pen2 = new Pen(jpNlKOyCVAQ(Color.FromArgb(180, 56, 189, 248)), 1.5)
				{
					DashStyle = DashStyles.Dash
				};
				((Freezable)pen2).Freeze();
				drawingContext_0.DrawRectangle(null, pen2, rectangle);
			}
		}
		catch (Exception value)
		{
			Trace.WriteLine($"[StructuralCanvasHost] DrawCadUnderlay error: {value}");
		}
	}

	private void PbglKgp2OWO(DrawingContext drawingContext_0)
	{
		Pen pen_ = inLlKoBuOTx(new Pen(inLlKoBuOTx(new SolidColorBrush(Color.FromArgb(245, 245, 158, 11))), 2.2));
		Brush brush_ = inLlKoBuOTx(new SolidColorBrush(Color.FromArgb(60, 245, 158, 11)));
		CanvasScene? canvasScene2 = gsXl4ehr6rY;
		object obj;
		if (canvasScene2 != null)
		{
			CadUnderlayData? cadUnderlayData = canvasScene2.CadUnderlayData;
			if (cadUnderlayData != null)
			{
				obj = from l in cadUnderlayData.Layers
					where !l.IsVisible
					select l.Name;
				if (obj != null)
				{
					goto IL_009b;
				}
			}
			else
			{
				obj = null;
			}
		}
		else
		{
			obj = null;
		}
		IEnumerable<string> enumerable = Enumerable.Empty<string>();
		obj = enumerable;
		goto IL_009b;
		IL_009b:
		HashSet<string> hashSet = new HashSet<string>((IEnumerable<string>)obj, StringComparer.OrdinalIgnoreCase);
		if (HoveredCadEntity != null && !hashSet.Contains(HoveredCadEntity.LayerName) && HoveredCadEntity.Points.Count >= 2)
		{
			COKlKaqA3Rv(drawingContext_0, HoveredCadEntity, pen_, brush_);
		}
		if (SelectedCadEntity != null && !hashSet.Contains(SelectedCadEntity.LayerName) && SelectedCadEntity.Points.Count >= 2 && SelectedCadEntity != HoveredCadEntity)
		{
			COKlKaqA3Rv(drawingContext_0, SelectedCadEntity, pen_, brush_);
		}
		if (SelectedCadEntities == null || SelectedCadEntities.Count <= 0)
		{
			return;
		}
		ScreenPoint dvgbDvlAbS9M0uR7hXcT_ = new ScreenPoint(0.0, 0.0);
		ScreenPoint screenPoint_2 = new ScreenPoint(Math.Max(10.0, ActualWidth), Math.Max(10.0, ActualHeight));
		DraftPoint draftPoint2 = Viewport.a4PlA7NOSCO(dvgbDvlAbS9M0uR7hXcT_);
		DraftPoint draftPoint3 = Viewport.a4PlA7NOSCO(screenPoint_2);
		double num = Math.Min(draftPoint2.X, draftPoint3.X) - 100.0;
		double num2 = Math.Max(draftPoint2.X, draftPoint3.X) + 100.0;
		double num3 = Math.Min(draftPoint2.Y, draftPoint3.Y) - 100.0;
		double num4 = Math.Max(draftPoint2.Y, draftPoint3.Y) + 100.0;
		IReadOnlyList<CadEntity> selectedCadEntities = SelectedCadEntities;
		for (int num5 = 0; num5 < selectedCadEntities.Count; num5++)
		{
			CadEntity cadEntity = selectedCadEntities[num5];
			if (!hashSet.Contains(cadEntity.LayerName) && !(cadEntity.MaxX < num) && !(cadEntity.MinX > num2) && cadEntity.MaxY >= num3 && !(cadEntity.MinY > num4))
			{
				COKlKaqA3Rv(drawingContext_0, cadEntity, pen_, brush_);
			}
		}
	}

	private void COKlKaqA3Rv(DrawingContext drawingContext_0, CadEntity cadEntity_0, Pen pen_0, Brush brush_0)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (cadEntity_0.EntityType != CadEntityType.Line || cadEntity_0.Points.Count < 2)
		{
			if (cadEntity_0.Points.Count < 2)
			{
				return;
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				ScreenPoint screenPoint = Viewport.lULlAuy1jVU(cadEntity_0.Points[0]);
				streamGeometryContext.BeginFigure(new Point(screenPoint.X, screenPoint.Y), cadEntity_0.IsClosed, cadEntity_0.IsClosed);
				for (int i = 1; i < cadEntity_0.Points.Count; i++)
				{
					ScreenPoint screenPoint2 = Viewport.lULlAuy1jVU(cadEntity_0.Points[i]);
					streamGeometryContext.LineTo(new Point(screenPoint2.X, screenPoint2.Y), isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry((!cadEntity_0.IsClosed) ? null : brush_0, pen_0, streamGeometry);
		}
		else
		{
			ScreenPoint screenPoint3 = Viewport.lULlAuy1jVU(cadEntity_0.Points[0]);
			ScreenPoint screenPoint4 = Viewport.lULlAuy1jVU(cadEntity_0.Points[1]);
			drawingContext_0.DrawLine(pen_0, new Point(screenPoint3.X, screenPoint3.Y), new Point(screenPoint4.X, screenPoint4.Y));
		}
	}

	public CadEntity? TvtlKKBNdWd(ScreenPoint screenPoint_0, double double_6 = 8.0)
	{
		if (gsXl4ehr6rY?.CadUnderlayData == null || !gsXl4ehr6rY.CadUnderlayData.HasContent)
		{
			return null;
		}
		if (gsXl4ehr6rY.CadUnderlayOptions != null && !gsXl4ehr6rY.CadUnderlayOptions.ShowCadUnderlay)
		{
			return null;
		}
		DraftPoint loI0k5lg2Z3RJo5lEPGj_ = Viewport.a4PlA7NOSCO(screenPoint_0);
		double num = double_6 / Viewport.Scale;
		HashSet<string> hashSet = new HashSet<string>(from l in gsXl4ehr6rY.CadUnderlayData.Layers
			where !l.IsVisible
			select l.Name, StringComparer.OrdinalIgnoreCase);
		CadEntity result = null;
		double num2 = double.MaxValue;
		IReadOnlyList<CadEntity> entities = gsXl4ehr6rY.CadUnderlayData.Entities;
		for (int num3 = 0; num3 < entities.Count; num3++)
		{
			CadEntity cadEntity = entities[num3];
			if (!hashSet.Contains(cadEntity.LayerName) && !(loI0k5lg2Z3RJo5lEPGj_.X < cadEntity.MinX - num) && !(loI0k5lg2Z3RJo5lEPGj_.X > cadEntity.MaxX + num) && !(loI0k5lg2Z3RJo5lEPGj_.Y < cadEntity.MinY - num) && !(loI0k5lg2Z3RJo5lEPGj_.Y > cadEntity.MaxY + num))
			{
				double num4 = mT6lKEV9lyK(loI0k5lg2Z3RJo5lEPGj_, cadEntity);
				if (!(num4 > num) && num4 < num2)
				{
					num2 = num4;
					result = cadEntity;
				}
			}
		}
		return result;
	}

	private static double mT6lKEV9lyK(DraftPoint draftPoint_0, CadEntity cadEntity_0)
	{
		if (cadEntity_0.Points.Count == 0)
		{
			return double.MaxValue;
		}
		if (cadEntity_0.Points.Count != 1)
		{
			double num = double.MaxValue;
			for (int i = 0; i < cadEntity_0.Points.Count - 1; i++)
			{
				double num2 = NxVlK4BvJ5A(draftPoint_0, cadEntity_0.Points[i], cadEntity_0.Points[i + 1]);
				if (!(num2 >= num))
				{
					num = num2;
				}
			}
			if (cadEntity_0.IsClosed && cadEntity_0.Points.Count > 2)
			{
				double num3 = NxVlK4BvJ5A(draftPoint_0, cadEntity_0.Points[cadEntity_0.Points.Count - 1], cadEntity_0.Points[0]);
				if (num3 < num)
				{
					num = num3;
				}
			}
			return num;
		}
		return draftPoint_0.ED3lgIV0hQa(cadEntity_0.Points[0]);
	}

	private static double NxVlK4BvJ5A(DraftPoint draftPoint_0, DraftPoint draftPoint_1, DraftPoint draftPoint_2)
	{
		double num = draftPoint_2.X - draftPoint_1.X;
		double num2 = draftPoint_2.Y - draftPoint_1.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double num4 = Math.Max(0.0, Math.Min(1.0, ((draftPoint_0.X - draftPoint_1.X) * num + (draftPoint_0.Y - draftPoint_1.Y) * num2) / num3));
			DraftPoint draftPoint_3 = new DraftPoint(draftPoint_1.X + num4 * num, draftPoint_1.Y + num4 * num2);
			return draftPoint_0.ED3lgIV0hQa(draftPoint_3);
		}
		return draftPoint_0.ED3lgIV0hQa(draftPoint_1);
	}

	private static T inLlKoBuOTx<T>(T gparam_0) where T : Freezable
	{
		if (gparam_0 != null && ((Freezable)gparam_0).CanFreeze && !((Freezable)gparam_0).IsFrozen)
		{
			((Freezable)gparam_0).Freeze();
		}
		return gparam_0;
	}

	private static void UjglKFkYlyc(object object_1)
	{
		if (jGOl4rKHLGv)
		{
			return;
		}
		jGOl4rKHLGv = true;
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs");
			Directory.CreateDirectory(text);
			File.AppendAllText(Path.Combine(text, "Townhouse_Link.log"), $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] DrawLinkUnderlay error: {(Exception)object_1}\r\n");
		}
		catch
		{
		}
	}

	private void wXilKYGugyc()
	{
		using DrawingContext drawingContext_ = eCBlEzgMxh1.RenderOpen();
		if (gsXl4ehr6rY != null)
		{
			CanvasUnderlayRenderer.rmhlkbciXtf(drawingContext_, gsXl4ehr6rY, Viewport, rw3lEcnR7KF, VisibilityOptions, IsWhiteBackground);
		}
	}

	private void S2SlKdgcygY()
	{
		using DrawingContext drawingContext_ = pgZl4V9wkVb.RenderOpen();
		Pen pen = u9xlE3yE19o(rw3lEcnR7KF("AccentBrush", SystemColors.HighlightBrush), 3.0);
		if (gsXl4ehr6rY != null)
		{
			foreach (DraftValidationMessage item in gCvl4CXoK5X)
			{
				if (item.EntityId.HasValue)
				{
					DraftEntityId c3YJrthkxh6 = item.EntityId.GetValueOrDefault();
					CanvasPrimitive fRVXxBlohO0Cdyh8Xaw9 = gsXl4ehr6rY.Primitives.FirstOrDefault((CanvasPrimitive item) => item.Id == c3YJrthkxh6);
					if (fRVXxBlohO0Cdyh8Xaw9 != null)
					{
						Brush brush_ = ((item.Severity != ValidationSeverity.Error) ? rw3lEcnR7KF("WarningBrush", SystemColors.ControlDarkBrush) : rw3lEcnR7KF("ErrorBrush", SystemColors.HighlightBrush));
						CeOlEmEbeGe(drawingContext_, fRVXxBlohO0Cdyh8Xaw9, u9xlE3yE19o(brush_, 2.5), null);
					}
				}
			}
			foreach (CanvasPrimitive item2 in gsXl4ehr6rY.Primitives.Where((CanvasPrimitive canvasPrimitive_2) => hjRl4iWx3rO.Contains(canvasPrimitive_2.Id)))
			{
				if (VisibilityOptions == null || VisibilityOptions.IsVisible(item2.Kind))
				{
					CeOlEmEbeGe(drawingContext_, item2, pen, null);
					xbLlKtQdalC(drawingContext_, item2, pen.Brush);
				}
			}
		}
		if (oX3l4lvfwdI != null)
		{
			Pen pen_ = u9xlE3yE19o(rw3lEcnR7KF("InfoBrush", SystemColors.HotTrackBrush), 2.0, new DoubleCollection { 6.0, 3.0 });
			CeOlEmEbeGe(drawingContext_, oX3l4lvfwdI, pen_, null);
		}
		if (PreviewPrimitives != null)
		{
			Pen pen_2 = u9xlE3yE19o(rw3lEcnR7KF("AccentBrush", SystemColors.HighlightBrush), 1.8, new DoubleCollection { 5.0, 3.0 });
			Brush fill = new SolidColorBrush(Color.FromArgb(45, 14, 165, 233));
			foreach (CanvasPrimitive previewPrimitive in PreviewPrimitives)
			{
				CeOlEmEbeGe(drawingContext_, previewPrimitive, pen_2, fill);
			}
		}
		PbglKgp2OWO(drawingContext_);
		O7UlKpiPOvm(drawingContext_);
	}

	private void O7UlKpiPOvm(DrawingContext drawingContext_0)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		if (PushBasePoint.HasValue)
		{
			DraftPoint value = PushBasePoint.Value;
			ScreenPoint screenPoint = Viewport.lULlAuy1jVU(value);
			Point center = new Point(screenPoint.X, screenPoint.Y);
			Pen pen = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb(235, 239, 68, 68)), 2.0));
			Brush brush = inLlKoBuOTx(new SolidColorBrush(Color.FromArgb(45, 239, 68, 68)));
			drawingContext_0.DrawEllipse(brush, pen, center, 14.0, 14.0);
			drawingContext_0.DrawEllipse(Brushes.White, null, center, 3.5, 3.5);
			drawingContext_0.DrawLine(pen, new Point(center.X - 22.0, center.Y), new Point(center.X + 22.0, center.Y));
			drawingContext_0.DrawLine(pen, new Point(center.X, center.Y - 22.0), new Point(center.X, center.Y + 22.0));
			FormattedText formattedText = new FormattedText($"\ud83d\udccd Mốc chuẩn: ({value.X:F0}, {value.Y:F0})", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal), 10.5, Brushes.White, 1.0);
			Point origin = new Point(center.X + 18.0, center.Y - 20.0);
			Rect rectangle = new Rect(origin.X - 4.0, origin.Y - 2.0, formattedText.Width + 8.0, formattedText.Height + 4.0);
			Brush brush2 = inLlKoBuOTx(new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)));
			Pen pen2 = inLlKoBuOTx(new Pen(new SolidColorBrush(Color.FromArgb(180, 239, 68, 68)), 1.0));
			drawingContext_0.DrawRoundedRectangle(brush2, pen2, rectangle, 4.0, 4.0);
			drawingContext_0.DrawText(formattedText, origin);
		}
	}

	private void xbLlKtQdalC(DrawingContext drawingContext_0, CanvasPrimitive canvasPrimitive_2, Brush brush_0)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Brush brush = ((!IsWhiteBackground) ? rw3lEcnR7KF("CanvasBgBrush", SystemColors.WindowBrush) : Brushes.White);
		foreach (DraftPoint point in canvasPrimitive_2.Points)
		{
			ScreenPoint screenPoint = Viewport.lULlAuy1jVU(point);
			drawingContext_0.DrawRectangle(brush, new Pen(brush_0, 1.5), new Rect(screenPoint.X - 3.5, screenPoint.Y - 3.5, 7.0, 7.0));
		}
	}

	private void ViflKzkw5d2()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		using DrawingContext drawingContext = hOwl4nVl0aR.RenderOpen();
		if (CommandStartWorld.HasValue && (URIl49mLV2w.HasValue || F64l4MRhttV != null))
		{
			ScreenPoint screenPoint = Viewport.lULlAuy1jVU(CommandStartWorld.Value);
			ScreenPoint dvgbDvlAbS9M0uR7hXcT_ = ((F64l4MRhttV == null) ? URIl49mLV2w.Value : Viewport.lULlAuy1jVU(F64l4MRhttV.Point));
			Point point = new Point(screenPoint.X, screenPoint.Y);
			Point point2 = new Point(dvgbDvlAbS9M0uR7hXcT_.X, dvgbDvlAbS9M0uR7hXcT_.Y);
			Pen pen = u9xlE3yE19o(rw3lEcnR7KF("InfoBrush", SystemColors.HotTrackBrush), 1.2, new DoubleCollection { 4.0, 3.0 });
			drawingContext.DrawLine(pen, point, point2);
			DraftPoint loI0k5lg2Z3RJo5lEPGj_ = ((F64l4MRhttV == null) ? Viewport.a4PlA7NOSCO(dvgbDvlAbS9M0uR7hXcT_) : F64l4MRhttV.Point);
			double num = Math.Round(new DraftSegment(CommandStartWorld.Value, loI0k5lg2Z3RJo5lEPGj_).Length);
			if (num > 50.0)
			{
				Point val = new Point((point.X + point2.X) * 0.5, (point.Y + point2.Y) * 0.5);
				iCulELoDuES(drawingContext, $"{num:0} mm", val.X, val.Y - 12.0);
			}
		}
		if (F64l4MRhttV != null)
		{
			ScreenPoint screenPoint_2 = Viewport.lULlAuy1jVU(F64l4MRhttV.Point);
			IejlEC5MsKa(drawingContext, F64l4MRhttV, screenPoint_2);
		}
		if (hjRl4iWx3rO.Count == 1 && Document != null)
		{
			CanvasVisibilityOptions visibilityOptions = VisibilityOptions;
			if ((visibilityOptions == null || visibilityOptions.ShowTemporaryDimensions) && (ViewMode == CanvasViewMode.Plan2D || ViewMode == CanvasViewMode.CadMaster))
			{
				DraftEntityId w2HOiolqcYGhlF7kiwDO_ = hjRl4iWx3rO.First();
				if (Document.boXlgCnG9Rl(w2HOiolqcYGhlF7kiwDO_, out var yt13eglalaLmuXREb6Na_) && yt13eglalaLmuXREb6Na_ is BeamElement beamElement_)
				{
					lOTlEnMcn7Z(drawingContext, beamElement_);
				}
			}
		}
		if (ManualMeasureSegments != null && ManualMeasureSegments.Count > 0)
		{
			CanvasVisibilityOptions visibilityOptions2 = VisibilityOptions;
			if ((visibilityOptions2 == null || visibilityOptions2.ShowTemporaryDimensions) && (ViewMode == CanvasViewMode.Plan2D || ViewMode == CanvasViewMode.CadMaster))
			{
				AGqlEVtu3nA(drawingContext, ManualMeasureSegments);
			}
		}
		if (URIl49mLV2w.HasValue && (ViewMode == CanvasViewMode.Plan2D || ViewMode == CanvasViewMode.CadMaster))
		{
			if (ActiveToolName == "Cột" || ActiveToolName == "Column")
			{
				cUGlEioQifd(drawingContext, URIl49mLV2w.Value);
			}
			else if (!(ActiveToolName == "Dầm") && !(ActiveToolName == "Vách") && !(ActiveToolName == "Beam") && !(ActiveToolName == "Wall"))
			{
				if (ActiveToolName == "Sàn" || ActiveToolName == "Lỗ mở" || ActiveToolName == "Móng" || ActiveToolName == "Slab" || ActiveToolName == "Opening" || ActiveToolName == "Foundation")
				{
					WdMlElCsrYU(drawingContext, URIl49mLV2w.Value);
				}
			}
			else
			{
				zV6lEeImIaW(drawingContext, URIl49mLV2w.Value);
			}
		}
		DUslEMfjQ8K(drawingContext);
	}

	private void AGqlEVtu3nA(DrawingContext drawingContext_0, IReadOnlyList<DraftSegment> ireadOnlyList_0)
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		Pen pen2;
		if (IsWhiteBackground)
		{
			Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(2, 132, 199)), 1.3);
			pen.DashStyle = new DashStyle(new double[2] { 4.0, 3.0 }, 0.0);
			pen2 = pen;
		}
		else
		{
			pen2 = u9xlE3yE19o(rw3lEcnR7KF("AccentBrush", SystemColors.HighlightBrush), 1.3, new DoubleCollection { 4.0, 3.0 });
		}
		Pen pen3 = pen2;
		((Freezable)pen3).Freeze();
		Brush brush_ = ((!IsWhiteBackground) ? rw3lEcnR7KF("TextPrimaryBrush", Brushes.White) : new SolidColorBrush(Color.FromRgb(15, 23, 42)));
		Brush brush_2 = ((!IsWhiteBackground) ? new SolidColorBrush(Color.FromArgb(235, 15, 23, 42)) : new SolidColorBrush(Color.FromArgb(245, byte.MaxValue, byte.MaxValue, byte.MaxValue)));
		Pen pen4 = new Pen((!IsWhiteBackground) ? rw3lEcnR7KF("AccentBrush", SystemColors.HighlightBrush) : new SolidColorBrush(Color.FromRgb(2, 132, 199)), 1.2);
		((Freezable)pen4).Freeze();
		Typeface typeface_ = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		foreach (DraftSegment item in ireadOnlyList_0)
		{
			ScreenPoint screenPoint = Viewport.lULlAuy1jVU(item.Start);
			ScreenPoint screenPoint2 = Viewport.lULlAuy1jVU(item.End);
			Point val = new Point(screenPoint.X, screenPoint.Y);
			Point val2 = new Point(screenPoint2.X, screenPoint2.Y);
			drawingContext_0.DrawLine(pen3, val, val2);
			DraftVector2 gn3RsClg81XuXEWYix6y_ = item.Direction.Mt9lgurumdG().SV0lg1UGYiP();
			io6lEHTBOsa(drawingContext_0, val, gn3RsClg81XuXEWYix6y_);
			io6lEHTBOsa(drawingContext_0, val2, gn3RsClg81XuXEWYix6y_);
			Point val3 = new Point((val.X + val2.X) * 0.5, (val.Y + val2.Y) * 0.5);
			double num = Math.Atan2(val2.Y - val.Y, val2.X - val.X) * 180.0 / Math.PI;
			if (num <= 90.0)
			{
				if (num < -90.0)
				{
					num += 180.0;
				}
			}
			else
			{
				num -= 180.0;
			}
			double length = item.Length;
			double value = Math.Abs(item.End.X - item.Start.X);
			double value2 = Math.Abs(item.End.Y - item.Start.Y);
			string string_ = ((Math.Abs(value) > 10.0 && !(Math.Abs(value2) <= 10.0)) ? $"{length:N0} (ΔX:{value:N0} ΔY:{value2:N0})" : $"{length:N0}");
			qU9lEsm6Jl3(drawingContext_0, string_, val3.X, val3.Y, num, typeface_, brush_, brush_2, pen4);
		}
	}

	private void lOTlEnMcn7Z(DrawingContext drawingContext_0, BeamElement beamElement_0)
	{
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		if (Document == null)
		{
			return;
		}
		BeamDimInfo beamDimInfo2 = BeamDimensionHelper.TYllKnv2qNe(Document, beamElement_0);
		if (beamDimInfo2 == null)
		{
			return;
		}
		Pen pen;
		if (!IsWhiteBackground)
		{
			pen = u9xlE3yE19o(rw3lEcnR7KF("AccentBrush", SystemColors.HighlightBrush), 1.2, new DoubleCollection { 4.0, 3.0 });
		}
		else
		{
			Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(2, 132, 199)), 1.2);
			pen2.DashStyle = new DashStyle(new double[2] { 4.0, 3.0 }, 0.0);
			pen = pen2;
		}
		Pen pen3 = pen;
		((Freezable)pen3).Freeze();
		Brush brush_ = ((!IsWhiteBackground) ? rw3lEcnR7KF("TextPrimaryBrush", Brushes.White) : new SolidColorBrush(Color.FromRgb(15, 23, 42)));
		Brush brush_2 = (IsWhiteBackground ? new SolidColorBrush(Color.FromArgb(245, byte.MaxValue, byte.MaxValue, byte.MaxValue)) : new SolidColorBrush(Color.FromArgb(235, 15, 23, 42)));
		Pen pen4 = new Pen(IsWhiteBackground ? new SolidColorBrush(Color.FromRgb(2, 132, 199)) : rw3lEcnR7KF("AccentBrush", SystemColors.HighlightBrush), 1.2);
		((Freezable)pen4).Freeze();
		Typeface typeface_ = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		if (beamDimInfo2.HasRef1)
		{
			ScreenPoint screenPoint = Viewport.lULlAuy1jVU(beamDimInfo2.Ref1Start);
			ScreenPoint screenPoint2 = Viewport.lULlAuy1jVU(beamDimInfo2.Ref1End);
			Point val = new Point(screenPoint.X, screenPoint.Y);
			Point val2 = new Point(screenPoint2.X, screenPoint2.Y);
			drawingContext_0.DrawLine(pen3, val, val2);
			io6lEHTBOsa(drawingContext_0, val, beamDimInfo2.Normal);
			io6lEHTBOsa(drawingContext_0, val2, beamDimInfo2.Normal);
			Point val3 = new Point((val.X + val2.X) * 0.5, (val.Y + val2.Y) * 0.5);
			double num = Math.Atan2(val2.Y - val.Y, val2.X - val.X) * 180.0 / Math.PI;
			if (!(num > 90.0))
			{
				if (num < -90.0)
				{
					num += 180.0;
				}
			}
			else
			{
				num -= 180.0;
			}
			qU9lEsm6Jl3(drawingContext_0, $"{beamDimInfo2.Ref1DistanceMm:N0}", val3.X, val3.Y, num, typeface_, brush_, brush_2, pen4);
		}
		if (beamDimInfo2.HasRef2)
		{
			ScreenPoint screenPoint3 = Viewport.lULlAuy1jVU(beamDimInfo2.Ref2Start);
			ScreenPoint screenPoint4 = Viewport.lULlAuy1jVU(beamDimInfo2.Ref2End);
			Point val4 = new Point(screenPoint3.X, screenPoint3.Y);
			Point val5 = new Point(screenPoint4.X, screenPoint4.Y);
			drawingContext_0.DrawLine(pen3, val4, val5);
			io6lEHTBOsa(drawingContext_0, val4, beamDimInfo2.Normal);
			io6lEHTBOsa(drawingContext_0, val5, beamDimInfo2.Normal);
			Point val6 = new Point((val4.X + val5.X) * 0.5, (val4.Y + val5.Y) * 0.5);
			double num2 = Math.Atan2(val5.Y - val4.Y, val5.X - val4.X) * 180.0 / Math.PI;
			if (num2 > 90.0)
			{
				num2 -= 180.0;
			}
			else if (num2 < -90.0)
			{
				num2 += 180.0;
			}
			qU9lEsm6Jl3(drawingContext_0, $"{beamDimInfo2.Ref2DistanceMm:N0}", val6.X, val6.Y, num2, typeface_, brush_, brush_2, pen4);
		}
	}

	private void qU9lEsm6Jl3(DrawingContext drawingContext_0, string string_0, double double_6, double double_7, double double_8, Typeface typeface_0, Brush brush_0, Brush brush_1, Pen pen_0)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		FormattedText formattedText = new FormattedText(string_0, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface_0, 10.0, brush_0, 1.0);
		double num = 8.0;
		double num2 = 3.0;
		double num3 = formattedText.Width + 16.0;
		double num4 = formattedText.Height + 6.0;
		drawingContext_0.PushTransform(new RotateTransform(double_8, double_6, double_7));
		Rect rectangle = new Rect(double_6 - num3 * 0.5, double_7 - num4 * 0.5, num3, num4);
		drawingContext_0.DrawRoundedRectangle(brush_1, pen_0, rectangle, 4.0, 4.0);
		drawingContext_0.DrawText(formattedText, new Point(rectangle.X + num, rectangle.Y + num2));
		drawingContext_0.Pop();
	}

	private void io6lEHTBOsa(DrawingContext drawingContext_0, Point point_0, DraftVector2 draftVector2_0)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Pen pen = u9xlE3yE19o(rw3lEcnR7KF("AccentBrush", SystemColors.HighlightBrush), 1.8);
		double num = 6.0;
		drawingContext_0.DrawLine(pen, new Point(point_0.X - num, point_0.Y + num), new Point(point_0.X + num, point_0.Y - num));
	}

	private void GEClEU8cuUW(DrawingContext drawingContext_0, string string_0, double double_6, double double_7, Typeface typeface_0, Brush brush_0, Brush brush_1, Pen pen_0)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		FormattedText formattedText = new FormattedText(string_0, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface_0, 10.0, brush_0, 1.0);
		double num = 8.0;
		double num2 = 3.0;
		double num3 = formattedText.Width + 16.0;
		double num4 = formattedText.Height + 6.0;
		Rect rectangle = new Rect(double_6 - num3 * 0.5, double_7 - num4 * 0.5, num3, num4);
		drawingContext_0.DrawRoundedRectangle(brush_1, pen_0, rectangle, 4.0, 4.0);
		drawingContext_0.DrawText(formattedText, new Point(rectangle.X + num, rectangle.Y + num2));
	}

	private void iCulELoDuES(DrawingContext drawingContext_0, string string_0, double double_6, double double_7)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		Typeface typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
		Brush foreground = rw3lEcnR7KF("TextPrimaryBrush", SystemColors.WindowTextBrush);
		Brush brush = new SolidColorBrush(Color.FromArgb(220, 15, 23, 42));
		Brush brush2 = rw3lEcnR7KF("BorderBrush", SystemColors.ActiveBorderBrush);
		FormattedText formattedText = new FormattedText(string_0, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.5, foreground, 1.0);
		double num = 6.0;
		double num2 = 2.0;
		double num3 = formattedText.Width + 12.0;
		double num4 = formattedText.Height + 4.0;
		Rect rectangle = new Rect(double_6 - num3 * 0.5, double_7 - num4 * 0.5, num3, num4);
		drawingContext_0.DrawRoundedRectangle(brush, new Pen(brush2, 1.0), rectangle, 3.0, 3.0);
		drawingContext_0.DrawText(formattedText, new Point(rectangle.X + num, rectangle.Y + num2));
	}

	private void IejlEC5MsKa(DrawingContext drawingContext_0, SnapResult snapResult_1, ScreenPoint screenPoint_0)
	{
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		Brush brush = rw3lEcnR7KF("WarningBrush", Brushes.Orange);
		Pen pen = new Pen(brush, 1.5);
		double num = 6.0;
		switch (snapResult_1.Kind)
		{
		case CanvasSnapKind.Perpendicular:
			drawingContext_0.DrawLine(pen, new Point(screenPoint_0.X - num, screenPoint_0.Y + num), new Point(screenPoint_0.X + num, screenPoint_0.Y + num));
			drawingContext_0.DrawLine(pen, new Point(screenPoint_0.X - num, screenPoint_0.Y + num), new Point(screenPoint_0.X - num, screenPoint_0.Y - num));
			drawingContext_0.DrawRectangle(null, pen, new Rect(screenPoint_0.X - num, screenPoint_0.Y, num * 0.5, num * 0.5));
			break;
		case CanvasSnapKind.Endpoint:
		case CanvasSnapKind.Corner:
			drawingContext_0.DrawRectangle(null, pen, new Rect(screenPoint_0.X - num * 0.5, screenPoint_0.Y - num * 0.5, num, num));
			break;
		case CanvasSnapKind.GridIntersection:
		case CanvasSnapKind.Intersection:
			drawingContext_0.DrawLine(pen, new Point(screenPoint_0.X - num, screenPoint_0.Y - num), new Point(screenPoint_0.X + num, screenPoint_0.Y + num));
			drawingContext_0.DrawLine(pen, new Point(screenPoint_0.X - num, screenPoint_0.Y + num), new Point(screenPoint_0.X + num, screenPoint_0.Y - num));
			break;
		case CanvasSnapKind.Midpoint:
		{
			StreamGeometry streamGeometry2 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				streamGeometryContext2.BeginFigure(new Point(screenPoint_0.X, screenPoint_0.Y - num), isFilled: false, isClosed: true);
				streamGeometryContext2.LineTo(new Point(screenPoint_0.X - num, screenPoint_0.Y + num * 0.7), isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(new Point(screenPoint_0.X + num, screenPoint_0.Y + num * 0.7), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry2).Freeze();
			drawingContext_0.DrawGeometry(null, pen, streamGeometry2);
			break;
		}
		case CanvasSnapKind.Center:
			drawingContext_0.DrawEllipse(null, pen, new Point(screenPoint_0.X, screenPoint_0.Y), num, num);
			drawingContext_0.DrawLine(pen, new Point(screenPoint_0.X - 2.0, screenPoint_0.Y), new Point(screenPoint_0.X + 2.0, screenPoint_0.Y));
			drawingContext_0.DrawLine(pen, new Point(screenPoint_0.X, screenPoint_0.Y - 2.0), new Point(screenPoint_0.X, screenPoint_0.Y + 2.0));
			break;
		case CanvasSnapKind.NearestOnBeam:
		case CanvasSnapKind.GridLine:
		case CanvasSnapKind.Edge:
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(new Point(screenPoint_0.X - num * 0.7, screenPoint_0.Y - num * 0.7), isFilled: false, isClosed: true);
				streamGeometryContext.LineTo(new Point(screenPoint_0.X + num * 0.7, screenPoint_0.Y - num * 0.7), isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(new Point(screenPoint_0.X - num * 0.7, screenPoint_0.Y + num * 0.7), isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(new Point(screenPoint_0.X + num * 0.7, screenPoint_0.Y + num * 0.7), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(null, pen, streamGeometry);
			break;
		}
		default:
			drawingContext_0.DrawEllipse(null, pen, new Point(screenPoint_0.X, screenPoint_0.Y), num, num);
			break;
		}
		if (!string.IsNullOrWhiteSpace(snapResult_1.Label))
		{
			Typeface typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
			FormattedText formattedText = new FormattedText(snapResult_1.Label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.0, brush, 1.0);
			drawingContext_0.DrawText(formattedText, new Point(screenPoint_0.X + num + 3.0, screenPoint_0.Y - formattedText.Height * 0.5));
		}
	}

	private void cUGlEioQifd(DrawingContext drawingContext_0, ScreenPoint screenPoint_0)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		double num = screenPoint_0.X + 18.0;
		double num2 = screenPoint_0.Y + 18.0;
		double num3 = 195.0;
		double num4 = 58.0;
		Rect rectangle = new Rect(num, num2, num3, num4);
		Brush brush = new SolidColorBrush(Color.FromArgb(240, 15, 23, 42));
		Brush brush2 = rw3lEcnR7KF("PrimaryBrush", SystemColors.HighlightBrush);
		rw3lEcnR7KF("AccentBrush", SystemColors.HighlightBrush);
		Pen pen = new Pen(brush2, 1.2);
		drawingContext_0.DrawRoundedRectangle(brush, pen, rectangle, 5.0, 5.0);
		Typeface typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		Typeface typeface2 = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		Typeface typeface3 = new Typeface(new FontFamily("Segoe UI"), FontStyles.Italic, FontWeights.Normal, FontStretches.Normal);
		string text = (string.IsNullOrWhiteSpace(ActiveSectionName) ? "Cột (Mặc định)" : ("Cột: " + ActiveSectionName));
		if (!string.IsNullOrWhiteSpace(ActiveSectionDimensions))
		{
			text = text + " (" + ActiveSectionDimensions + ")";
		}
		FormattedText formattedText = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.5, brush2, 1.0);
		drawingContext_0.DrawText(formattedText, new Point(num + 8.0, num2 + 4.0));
		(ColumnPlacementAnchor, string)[] array = new (ColumnPlacementAnchor, string)[5]
		{
			(ColumnPlacementAnchor.Center, "✛ Tâm"),
			(ColumnPlacementAnchor.TopLeft, "◸ TL"),
			(ColumnPlacementAnchor.TopRight, "◹ TR"),
			(ColumnPlacementAnchor.BottomLeft, "◺ BL"),
			(ColumnPlacementAnchor.BottomRight, "◿ BR")
		};
		double num5 = 32.0;
		double num6 = 16.0;
		double num7 = num2 + 20.0;
		double num8 = num + 6.0;
		for (int i = 0; i < array.Length; i++)
		{
			double num9 = num8 + (double)i * (num5 + 3.0);
			Rect rectangle2 = new Rect(num9, num7, num5, num6);
			bool flag;
			if (!(flag = ActiveColumnAnchor == array[i].Item1))
			{
				Brush brush3 = new SolidColorBrush(Color.FromArgb(60, 51, 65, 85));
				drawingContext_0.DrawRoundedRectangle(brush3, null, rectangle2, 3.0, 3.0);
			}
			else
			{
				drawingContext_0.DrawRoundedRectangle(brush2, null, rectangle2, 3.0, 3.0);
			}
			Brush foreground = ((!flag) ? new SolidColorBrush(Color.FromRgb(148, 163, 184)) : Brushes.White);
			FormattedText formattedText2 = new FormattedText(array[i].Item2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, flag ? typeface : typeface2, 8.5, foreground, 1.0);
			drawingContext_0.DrawText(formattedText2, new Point(num9 + (num5 - formattedText2.Width) * 0.5, num7 + (num6 - formattedText2.Height) * 0.5));
		}
		string obj = ((Math.Abs(ActiveColumnRotation) > 0.001) ? $"Xoay {ActiveColumnRotation:0}° · " : "");
		string text2 = ((Math.Abs(ActiveDrawOffsetX) <= 0.001 && !(Math.Abs(ActiveDrawOffsetY) > 0.001)) ? "" : $"Offset: ({ActiveDrawOffsetX:+0;-0;0}, {ActiveDrawOffsetY:+0;-0;0}) · ");
		FormattedText formattedText3 = new FormattedText(obj + text2 + "Space: Đổi neo  ·  Tab: Xoay", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface3, 8.0, new SolidColorBrush(Color.FromRgb(148, 163, 184)), 1.0);
		drawingContext_0.DrawText(formattedText3, new Point(num + 8.0, num2 + 41.0));
	}

	private void zV6lEeImIaW(DrawingContext drawingContext_0, ScreenPoint screenPoint_0)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		bool num = ActiveToolName == "Dầm" || ActiveToolName == "Beam";
		double num2 = screenPoint_0.X + 18.0;
		double num3 = screenPoint_0.Y + 18.0;
		double num4 = (num ? 248.0 : 172.0);
		double num5 = ((!num) ? 54.0 : 76.0);
		Rect rectangle = new Rect(num2, num3, num4, num5);
		Brush brush = new SolidColorBrush(Color.FromArgb(240, 15, 23, 42));
		Brush brush2 = rw3lEcnR7KF("PrimaryBrush", SystemColors.HighlightBrush);
		Pen pen = new Pen(brush2, 1.2);
		drawingContext_0.DrawRoundedRectangle(brush, pen, rectangle, 5.0, 5.0);
		Typeface typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		Typeface typeface2 = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		Typeface typeface3 = new Typeface(new FontFamily("Segoe UI"), FontStyles.Italic, FontWeights.Normal, FontStretches.Normal);
		string text = ((!num) ? "Vách" : "Dầm");
		string text2 = (string.IsNullOrWhiteSpace(ActiveSectionName) ? (text + " (Mặc định)") : (text + ": " + ActiveSectionName));
		if (!string.IsNullOrWhiteSpace(ActiveSectionDimensions))
		{
			text2 = text2 + " (" + ActiveSectionDimensions + ")";
		}
		FormattedText formattedText = new FormattedText(text2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.5, brush2, 1.0);
		drawingContext_0.DrawText(formattedText, new Point(num2 + 8.0, num3 + 4.0));
		if (num)
		{
			(BeamDrawMode, string)[] array = new (BeamDrawMode, string)[5]
			{
				(BeamDrawMode.TwoPoints, "╱ 2 Điểm"),
				(BeamDrawMode.Continuous, "⌇ L.Tục"),
				(BeamDrawMode.Arc, "⌒ Cung"),
				(BeamDrawMode.SweepColumns, "⇶ Quét"),
				(BeamDrawMode.PickLines, "⤹ Pick")
			};
			double num6 = 44.5;
			double num7 = 15.5;
			double num8 = num3 + 19.0;
			double num9 = num2 + 6.0;
			for (int i = 0; i < array.Length; i++)
			{
				double num10 = num9 + (double)i * (num6 + 3.0);
				Rect rectangle2 = new Rect(num10, num8, num6, num7);
				bool flag;
				if (flag = ActiveBeamDrawMode == array[i].Item1)
				{
					drawingContext_0.DrawRoundedRectangle(brush2, null, rectangle2, 3.0, 3.0);
				}
				else
				{
					Brush brush3 = new SolidColorBrush(Color.FromArgb(60, 51, 65, 85));
					drawingContext_0.DrawRoundedRectangle(brush3, null, rectangle2, 3.0, 3.0);
				}
				Brush foreground = ((!flag) ? new SolidColorBrush(Color.FromRgb(148, 163, 184)) : Brushes.White);
				FormattedText formattedText2 = new FormattedText(array[i].Item2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, (!flag) ? typeface2 : typeface, 8.5, foreground, 1.0);
				drawingContext_0.DrawText(formattedText2, new Point(num10 + (num6 - formattedText2.Width) * 0.5, num8 + (num7 - formattedText2.Height) * 0.5));
			}
			(ElementAlignment, string)[] array2 = new (ElementAlignment, string)[3]
			{
				(ElementAlignment.LeftFace, "⇥ Trái"),
				(ElementAlignment.Center, "⫴ Tim"),
				(ElementAlignment.RightFace, "⇤ Phải")
			};
			double num11 = 63.0;
			double num12 = 15.0;
			double num13 = num3 + 38.0;
			double num14 = num2 + 6.0;
			for (int j = 0; j < array2.Length; j++)
			{
				double num15 = num14 + (double)j * (num11 + 3.5);
				Rect rectangle3 = new Rect(num15, num13, num11, num12);
				bool flag2;
				if (flag2 = ActiveAlignment == array2[j].Item1)
				{
					Brush brush4 = new SolidColorBrush(Color.FromArgb(180, 59, 130, 246));
					drawingContext_0.DrawRoundedRectangle(brush4, null, rectangle3, 3.0, 3.0);
				}
				else
				{
					Brush brush5 = new SolidColorBrush(Color.FromArgb(40, 51, 65, 85));
					drawingContext_0.DrawRoundedRectangle(brush5, null, rectangle3, 3.0, 3.0);
				}
				Brush foreground2 = (flag2 ? Brushes.White : new SolidColorBrush(Color.FromRgb(148, 163, 184)));
				FormattedText formattedText3 = new FormattedText(array2[j].Item2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, (!flag2) ? typeface2 : typeface, 8.5, foreground2, 1.0);
				drawingContext_0.DrawText(formattedText3, new Point(num15 + (num11 - formattedText3.Width) * 0.5, num13 + (num12 - formattedText3.Height) * 0.5));
			}
			string text3 = ((!(Math.Abs(ActiveDrawOffsetX) > 0.001) && Math.Abs(ActiveDrawOffsetY) <= 0.001) ? "" : $" · Offset: ({ActiveDrawOffsetX:+0;-0;0}, {ActiveDrawOffsetY:+0;-0;0})");
			FormattedText formattedText4 = new FormattedText("Phím Q: Đổi chế độ  ·  Space: Căn lề" + text3, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface3, 8.0, new SolidColorBrush(Color.FromRgb(148, 163, 184)), 1.0);
			drawingContext_0.DrawText(formattedText4, new Point(num2 + 8.0, num3 + 57.0));
			return;
		}
		(ElementAlignment, string)[] array3 = new (ElementAlignment, string)[3]
		{
			(ElementAlignment.LeftFace, "⇥ Trái"),
			(ElementAlignment.Center, "⫴ Tim"),
			(ElementAlignment.RightFace, "⇤ Phải")
		};
		double num16 = 50.0;
		double num17 = 16.0;
		double num18 = num3 + 20.0;
		double num19 = num2 + 6.0;
		for (int k = 0; k < array3.Length; k++)
		{
			double num20 = num19 + (double)k * (num16 + 3.0);
			Rect rectangle4 = new Rect(num20, num18, num16, num17);
			bool flag3;
			if (!(flag3 = ActiveAlignment == array3[k].Item1))
			{
				Brush brush6 = new SolidColorBrush(Color.FromArgb(60, 51, 65, 85));
				drawingContext_0.DrawRoundedRectangle(brush6, null, rectangle4, 3.0, 3.0);
			}
			else
			{
				drawingContext_0.DrawRoundedRectangle(brush2, null, rectangle4, 3.0, 3.0);
			}
			Brush foreground3 = ((!flag3) ? new SolidColorBrush(Color.FromRgb(148, 163, 184)) : Brushes.White);
			FormattedText formattedText5 = new FormattedText(array3[k].Item2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, flag3 ? typeface : typeface2, 9.0, foreground3, 1.0);
			drawingContext_0.DrawText(formattedText5, new Point(num20 + (num16 - formattedText5.Width) * 0.5, num18 + (num17 - formattedText5.Height) * 0.5));
		}
		FormattedText formattedText6 = new FormattedText("Phím Space: Đổi căn lề", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface3, 8.0, new SolidColorBrush(Color.FromRgb(148, 163, 184)), 1.0);
		drawingContext_0.DrawText(formattedText6, new Point(num2 + 8.0, num3 + 38.0));
	}

	private void WdMlElCsrYU(DrawingContext drawingContext_0, ScreenPoint screenPoint_0)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		double num = screenPoint_0.X + 18.0;
		double num2 = screenPoint_0.Y + 18.0;
		bool num3 = ActiveToolName == "Lỗ mở" || ActiveToolName == "Opening";
		bool flag = ActiveToolName == "Sàn" || ActiveToolName == "Slab";
		double num4 = ((!(num3 | flag)) ? 165.0 : 220.0);
		double num5 = 42.0;
		Rect rectangle = new Rect(num, num2, num4, num5);
		Brush brush = new SolidColorBrush(Color.FromArgb(240, 15, 23, 42));
		Brush brush2 = ((!num3) ? rw3lEcnR7KF("PrimaryBrush", SystemColors.HighlightBrush) : rw3lEcnR7KF("WarningBrush", Brushes.Orange));
		Pen pen = new Pen(brush2, 1.2);
		drawingContext_0.DrawRoundedRectangle(brush, pen, rectangle, 5.0, 5.0);
		Typeface typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		Typeface typeface2 = new Typeface(new FontFamily("Segoe UI"), FontStyles.Italic, FontWeights.Normal, FontStretches.Normal);
		string text;
		if (num3)
		{
			text = "Lỗ mở sàn (Opening / Hộp gen)";
		}
		else
		{
			text = ((!string.IsNullOrWhiteSpace(ActiveSectionName)) ? (ActiveToolName + ": " + ActiveSectionName) : (ActiveToolName ?? ""));
		}
		if (!num3 && !string.IsNullOrWhiteSpace(ActiveSectionDimensions))
		{
			text = text + " (" + ActiveSectionDimensions + ")";
		}
		FormattedText formattedText = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.5, brush2, 1.0);
		drawingContext_0.DrawText(formattedText, new Point(num + 8.0, num2 + 4.0));
		FormattedText formattedText2 = new FormattedText((num3 | flag) ? "Click góc 1 ➔ Click góc 2 (Chữ nhật) / Enter" : "Chuột trái: Chọn điểm · Enter: Xong", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 8.0, new SolidColorBrush(Color.FromRgb(148, 163, 184)), 1.0);
		drawingContext_0.DrawText(formattedText2, new Point(num + 8.0, num2 + 23.0));
	}

	private void DUslEMfjQ8K(DrawingContext drawingContext_0)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (Fuil4xTEE9x.HasValue && xpjl4mX7aHS.HasValue)
		{
			Point value = Fuil4xTEE9x.Value;
			Point value2 = xpjl4mX7aHS.Value;
			Brush brush_ = ((value2.X < value.X) ? rw3lEcnR7KF("SuccessBrush", SystemColors.HighlightBrush) : rw3lEcnR7KF("InfoBrush", SystemColors.HotTrackBrush));
			Brush brush = f9NlET6kNi1(brush_, 0.12);
			drawingContext_0.DrawRectangle(brush, u9xlE3yE19o(brush_, 1.0, new DoubleCollection { 4.0, 3.0 }), new Rect(value, value2));
		}
	}

	private bool w2jlE9Ra4r2(ScreenPoint screenPoint_0)
	{
		if (gsXl4ehr6rY != null)
		{
			foreach (CanvasPrimitive item in gsXl4ehr6rY.Primitives.Where((CanvasPrimitive canvasPrimitive_2) => hjRl4iWx3rO.Contains(canvasPrimitive_2.Id)))
			{
				for (int num = 0; num < item.Points.Count; num++)
				{
					ScreenPoint screenPoint = Viewport.lULlAuy1jVU(item.Points[num]);
					double num2 = screenPoint.X - screenPoint_0.X;
					double num3 = screenPoint.Y - screenPoint_0.Y;
					if (!(num2 * num2 + num3 * num3 > 100.0))
					{
						TUAl4jvFIGK = item;
						xrvl4Ns4r9G = num;
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	private static CanvasPrimitive GNHlExOAbpf(CanvasPrimitive canvasPrimitive_2, int int_1, DraftPoint draftPoint_0)
	{
		List<DraftPoint> list = canvasPrimitive_2.Points.ToList();
		list[int_1] = draftPoint_0;
		DraftBounds ttgwUOlArLKfEsVgoBqG_ = DraftBounds.YdjlAfD0uBM(list).c1ulA0NWyau((list.Count != 1) ? 25 : 100);
		return new CanvasPrimitive(canvasPrimitive_2.Id, canvasPrimitive_2.Kind, list, ttgwUOlArLKfEsVgoBqG_);
	}

	private void CeOlEmEbeGe(DrawingContext drawingContext_0, CanvasPrimitive canvasPrimitive_2, Pen pen_0, Brush? fill)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DraftPoint> displayPoints = canvasPrimitive_2.DisplayPoints;
		if (displayPoints.Count != 1)
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				ScreenPoint screenPoint = Viewport.lULlAuy1jVU(displayPoints[0]);
				streamGeometryContext.BeginFigure(new Point(screenPoint.X, screenPoint.Y), fill != null, canvasPrimitive_2.IsDisplayClosed);
				List<Point> list = new List<Point>();
				for (int i = 1; i < displayPoints.Count; i++)
				{
					ScreenPoint screenPoint2 = Viewport.lULlAuy1jVU(displayPoints[i]);
					list.Add(new Point(screenPoint2.X, screenPoint2.Y));
				}
				streamGeometryContext.PolyLineTo(list, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(fill, pen_0, streamGeometry);
		}
		else
		{
			ScreenPoint screenPoint3 = Viewport.lULlAuy1jVU(new DraftPoint(canvasPrimitive_2.Bounds.MinX, canvasPrimitive_2.Bounds.MaxY));
			ScreenPoint screenPoint4 = Viewport.lULlAuy1jVU(new DraftPoint(canvasPrimitive_2.Bounds.MaxX, canvasPrimitive_2.Bounds.MinY));
			drawingContext_0.DrawRectangle(fill, pen_0, new Rect(new Point(screenPoint3.X, screenPoint3.Y), new Point(screenPoint4.X, screenPoint4.Y)));
		}
	}

	private void UUUlEji1KrA(DrawingContext drawingContext_0, string string_0, double double_6, double double_7)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Brush brush = (IsWhiteBackground ? Brushes.White : rw3lEcnR7KF("CardBgBrush", SystemColors.WindowBrush));
			Pen pen = ((!IsWhiteBackground) ? u9xlE3yE19o(rw3lEcnR7KF("PrimaryBrush", SystemColors.HighlightBrush), 1.5) : new Pen(new SolidColorBrush(Color.FromRgb(2, 132, 199)), 1.5));
			((Freezable)pen).Freeze();
			Brush foreground = (IsWhiteBackground ? new SolidColorBrush(Color.FromRgb(15, 23, 42)) : rw3lEcnR7KF("TextPrimaryBrush", SystemColors.WindowTextBrush));
			drawingContext_0.DrawEllipse(brush, pen, new Point(double_6, double_7), 12.5, 12.5);
			Typeface typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
			FormattedText formattedText = new FormattedText(string_0, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 10.5, foreground, 1.0);
			drawingContext_0.DrawText(formattedText, new Point(double_6 - formattedText.Width * 0.5, double_7 - formattedText.Height * 0.5));
		}
	}

	private void BdJlENagnd7(DrawingContext drawingContext_0, IEnumerable<CanvasPrimitive> ienumerable_0)
	{
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		List<(double, string, DraftPoint, DraftPoint)> list = new List<(double, string, DraftPoint, DraftPoint)>();
		List<(double, string, DraftPoint, DraftPoint)> list2 = new List<(double, string, DraftPoint, DraftPoint)>();
		foreach (CanvasPrimitive item7 in ienumerable_0)
		{
			if (item7.Points.Count < 2)
			{
				continue;
			}
			DraftPoint item = item7.Points[0];
			DraftPoint item2 = item7.Points[1];
			if (Math.Abs(item.X - item2.X) >= 1.0)
			{
				if (Math.Abs(item.Y - item2.Y) < 1.0)
				{
					list2.Add((item.Y, item7.Label ?? string.Empty, item, item2));
				}
			}
			else
			{
				list.Add((item.X, item7.Label ?? string.Empty, item, item2));
			}
		}
		list.Sort(((double Pos, string Name, DraftPoint Start, DraftPoint End) a, (double Pos, string Name, DraftPoint Start, DraftPoint End) b) => a.Pos.CompareTo(b.Pos));
		list2.Sort(((double Pos, string Name, DraftPoint Start, DraftPoint End) a, (double Pos, string Name, DraftPoint Start, DraftPoint End) b) => a.Pos.CompareTo(b.Pos));
		Pen pen = ((!IsWhiteBackground) ? u9xlE3yE19o(rw3lEcnR7KF("TextSecondaryBrush", SystemColors.ControlDarkBrush), 1.0) : new Pen(new SolidColorBrush(Color.FromRgb(71, 85, 105)), 1.0));
		((Freezable)pen).Freeze();
		Brush foreground = ((!IsWhiteBackground) ? rw3lEcnR7KF("TextSecondaryBrush", SystemColors.WindowTextBrush) : new SolidColorBrush(Color.FromRgb(15, 23, 42)));
		Typeface typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
		if (list.Count >= 2)
		{
			double double_ = list.Min(((double Pos, string Name, DraftPoint Start, DraftPoint End) g) => Math.Min(g.Start.Y, g.End.Y)) + 600.0;
			for (int num = 0; num < list.Count - 1; num++)
			{
				double item3 = list[num].Item1;
				double item4 = list[num + 1].Item1;
				double num2 = Math.Round(Math.Abs(item4 - item3));
				if (num2 >= 10.0)
				{
					ScreenPoint screenPoint = Viewport.lULlAuy1jVU(new DraftPoint(item3, double_));
					ScreenPoint screenPoint2 = Viewport.lULlAuy1jVU(new DraftPoint(item4, double_));
					drawingContext_0.DrawLine(pen, new Point(screenPoint.X, screenPoint.Y), new Point(screenPoint2.X, screenPoint2.Y));
					drawingContext_0.DrawLine(pen, new Point(screenPoint.X - 3.0, screenPoint.Y + 3.0), new Point(screenPoint.X + 3.0, screenPoint.Y - 3.0));
					drawingContext_0.DrawLine(pen, new Point(screenPoint2.X - 3.0, screenPoint2.Y + 3.0), new Point(screenPoint2.X + 3.0, screenPoint2.Y - 3.0));
					FormattedText formattedText = new FormattedText(num2.ToString("0", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.5, foreground, 1.0);
					double num3 = (screenPoint.X + screenPoint2.X) * 0.5;
					drawingContext_0.DrawText(formattedText, new Point(num3 - formattedText.Width * 0.5, screenPoint.Y - formattedText.Height - 1.0));
				}
			}
		}
		if (list2.Count < 2)
		{
			return;
		}
		double double_2 = list2.Min(((double Pos, string Name, DraftPoint Start, DraftPoint End) g) => Math.Min(g.Start.X, g.End.X)) + 600.0;
		for (int num4 = 0; num4 < list2.Count - 1; num4++)
		{
			double item5 = list2[num4].Item1;
			double item6 = list2[num4 + 1].Item1;
			double num5 = Math.Round(Math.Abs(item6 - item5));
			if (num5 >= 10.0)
			{
				ScreenPoint screenPoint3 = Viewport.lULlAuy1jVU(new DraftPoint(double_2, item5));
				ScreenPoint screenPoint4 = Viewport.lULlAuy1jVU(new DraftPoint(double_2, item6));
				drawingContext_0.DrawLine(pen, new Point(screenPoint3.X, screenPoint3.Y), new Point(screenPoint4.X, screenPoint4.Y));
				drawingContext_0.DrawLine(pen, new Point(screenPoint3.X - 3.0, screenPoint3.Y + 3.0), new Point(screenPoint3.X + 3.0, screenPoint3.Y - 3.0));
				drawingContext_0.DrawLine(pen, new Point(screenPoint4.X - 3.0, screenPoint4.Y + 3.0), new Point(screenPoint4.X + 3.0, screenPoint4.Y - 3.0));
				FormattedText formattedText2 = new FormattedText(num5.ToString("0", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.5, foreground, 1.0);
				double num6 = (screenPoint3.Y + screenPoint4.Y) * 0.5;
				double num7 = screenPoint3.X - 10.0;
				drawingContext_0.PushTransform(new RotateTransform(-90.0, num7, num6));
				drawingContext_0.DrawText(formattedText2, new Point(num7 - formattedText2.Width * 0.5, num6 - formattedText2.Height * 0.5));
				drawingContext_0.Pop();
			}
		}
	}

	private Brush rw3lEcnR7KF(string string_0, Brush brush_0)
	{
		return (TryFindResource(string_0) as Brush) ?? brush_0;
	}

	private static Brush f9NlET6kNi1(Brush brush_0, double double_6)
	{
		Brush brush = brush_0.Clone();
		brush.Opacity = double_6;
		((Freezable)brush).Freeze();
		return brush;
	}

	private static Pen u9xlE3yE19o(Brush brush_0, double double_6, DoubleCollection? dash = null)
	{
		Pen pen = new Pen(brush_0, double_6);
		if (dash != null)
		{
			pen.DashStyle = new DashStyle(dash, 0.0);
		}
		if (((Freezable)pen).CanFreeze)
		{
			((Freezable)pen).Freeze();
		}
		return pen;
	}

	private static ScreenPoint ubPlEZPOQge(Point point_0)
	{
		return new ScreenPoint(point_0.X, point_0.Y);
	}

	private void TKalEPTOaBM()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c37: Unknown result type (might be due to invalid IL or missing references)
		using (DrawingContext drawingContext = ODplEtxW0fR.RenderOpen())
		{
			Brush brush = (IsWhiteBackground ? Brushes.White : rw3lEcnR7KF("CanvasBgBrush", new SolidColorBrush(Color.FromRgb(30, 30, 36))));
			drawingContext.DrawRectangle(brush, null, new Rect(0.0, 0.0, Math.Max(100.0, ActualWidth), Math.Max(100.0, ActualHeight)));
			if (Document == null || Document.Levels.Count == 0)
			{
				Typeface typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
				FormattedText formattedText = new FormattedText("Chưa có dữ liệu cao trình để hiển thị mặt đứng", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 13.0, Brushes.Gray, 1.0);
				drawingContext.DrawText(formattedText, new Point(Math.Max(20.0, ActualWidth * 0.5 - formattedText.Width * 0.5), Math.Max(20.0, ActualHeight * 0.5)));
				return;
			}
			List<DraftLevel> list = Document.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList();
			double elevationMm = list.Last().ElevationMm;
			double elevationMm2 = list.First().ElevationMm;
			double num = Math.Max(3000.0, elevationMm - elevationMm2);
			string xtoJXLdxwIY = SelectedElevationGrid ?? string.Empty;
			DraftGrid ARlJXCd08q5 = Document.Grids.FirstOrDefault((DraftGrid g) => xtoJXLdxwIY.Contains(g.Name)) ?? Document.Grids.FirstOrDefault((DraftGrid g) => g.Axis == GridAxis.X) ?? Document.Grids.FirstOrDefault();
			if (ARlJXCd08q5 == null)
			{
				return;
			}
			bool xjJJXMRkZJP = ARlJXCd08q5.Axis == GridAxis.X;
			double h2EJX9xjtk4 = ARlJXCd08q5.PositionMm;
			List<DraftGrid> list2 = (from g in Document.Grids
				where g.Axis != ARlJXCd08q5.Axis
				orderby g.PositionMm
				select g).ToList();
			double num2 = ((list2.Count <= 0) ? 0.0 : list2.First().PositionMm);
			double num3 = ((list2.Count > 0) ? list2.Last().PositionMm : 10000.0);
			double num4 = Math.Max(4000.0, num3 - num2);
			double num5 = 140.0;
			double num6 = 90.0;
			double num7 = Math.Max(200.0, ActualWidth - 280.0);
			double num8 = Math.Max(200.0, ActualHeight - 180.0);
			double ar2JXeZYrp3 = Math.Min(num7 / num4, num8 / num);
			double z4kJXiCpU9P = num5 + (num7 - num4 * ar2JXeZYrp3) * 0.5 - num2 * ar2JXeZYrp3;
			double TqJJXlEHSVE = ActualHeight - num6 - (num8 - num * ar2JXeZYrp3) * 0.5 + elevationMm2 * ar2JXeZYrp3;
			Func<double, double, Point> func = (double h, double z) =>
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				return new Point(z4kJXiCpU9P + h * ar2JXeZYrp3, TqJJXlEHSVE - z * ar2JXeZYrp3);
			};
			Typeface typeface2 = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
			Brush brush2 = (IsWhiteBackground ? new SolidColorBrush(Color.FromRgb(15, 23, 42)) : rw3lEcnR7KF("TextPrimaryBrush", Brushes.White));
			Brush brush3 = rw3lEcnR7KF("PrimaryBrush", new SolidColorBrush(Color.FromRgb(74, 159, 229)));
			Brush brush4 = (IsWhiteBackground ? Brushes.White : rw3lEcnR7KF("CardBgBrush", new SolidColorBrush(Color.FromRgb(40, 40, 48))));
			SolidColorBrush brush5 = new SolidColorBrush(Color.FromRgb(58, 128, 186));
			SolidColorBrush brush6 = new SolidColorBrush(Color.FromRgb(229, 138, 74));
			SolidColorBrush brush7 = new SolidColorBrush(Color.FromRgb(110, 110, 120));
			Pen pen = u9xlE3yE19o(IsWhiteBackground ? new SolidColorBrush(Color.FromArgb(160, 100, 116, 139)) : new SolidColorBrush(Color.FromArgb(120, 120, 140, 160)), 1.0, new DoubleCollection { 4.0, 3.0 });
			Pen pen2 = u9xlE3yE19o(IsWhiteBackground ? new SolidColorBrush(Color.FromRgb(71, 85, 105)) : new SolidColorBrush(Color.FromRgb(150, 150, 160)), 1.0);
			foreach (DraftGrid item in list2)
			{
				Point val = func(item.PositionMm, elevationMm + 1200.0 / Math.Max(0.01, ar2JXeZYrp3));
				Point point = func(item.PositionMm, elevationMm2 - 600.0 / Math.Max(0.01, ar2JXeZYrp3));
				drawingContext.DrawLine(pen, val, point);
				drawingContext.DrawEllipse(brush4, new Pen(brush3, 1.5), val, 12.5, 12.5);
				FormattedText formattedText2 = new FormattedText(item.Name, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 11.0, brush2, 1.0);
				drawingContext.DrawText(formattedText2, new Point(val.X - formattedText2.Width * 0.5, val.Y - formattedText2.Height * 0.5));
			}
			for (int num9 = 0; num9 < list.Count; num9++)
			{
				DraftLevel draftLevel2 = list[num9];
				Point val2 = func(num2 - 600.0 / Math.Max(0.01, ar2JXeZYrp3), draftLevel2.ElevationMm);
				Point point2 = func(num3 + 600.0 / Math.Max(0.01, ar2JXeZYrp3), draftLevel2.ElevationMm);
				drawingContext.DrawLine(pen, val2, point2);
				drawingContext.DrawEllipse(brush4, new Pen(brush3, 1.2), val2, 6.0, 6.0);
				string text = ((draftLevel2.ElevationMm < 0.0) ? "" : "+") + (draftLevel2.ElevationMm / 1000.0).ToString("0.000", CultureInfo.InvariantCulture);
				FormattedText formattedText3 = new FormattedText(draftLevel2.Name + " (" + text + ")", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 10.0, brush3, 1.0);
				drawingContext.DrawText(formattedText3, new Point(val2.X - formattedText3.Width - 10.0, val2.Y - formattedText3.Height * 0.5));
			}
			foreach (double item2 in (from c in (from c in Document.Elements.OfType<ColumnElement>()
					where Math.Abs(((!xjJJXMRkZJP) ? c.Location.Y : c.Location.X) - h2EJX9xjtk4) < 300.0
					select c).ToList()
				select xjJJXMRkZJP ? c.Location.Y : c.Location.X).Distinct().ToList())
			{
				Point val3 = func(item2, elevationMm2);
				double num10 = Math.Max(20.0, 1000.0 * ar2JXeZYrp3);
				double num11 = Math.Max(12.0, 600.0 * ar2JXeZYrp3);
				drawingContext.DrawRectangle(brush7, new Pen(brush2, 1.0), new Rect(val3.X - num10 * 0.5, val3.Y, num10, num11));
				double num12 = Math.Max(8.0, 220.0 * ar2JXeZYrp3);
				Point val4 = func(item2, elevationMm);
				drawingContext.DrawRectangle(brush5, new Pen(brush3, 1.0), new Rect(val3.X - num12 * 0.5, val4.Y, num12, Math.Max(1.0, val3.Y - val4.Y)));
			}
			foreach (BeamElement item3 in Document.Elements.OfType<BeamElement>().Where((BeamElement b) =>
			{
				double num16 = ((!xjJJXMRkZJP) ? b.CenterLine.Start.Y : b.CenterLine.Start.X);
				double num17 = ((!xjJJXMRkZJP) ? b.CenterLine.End.Y : b.CenterLine.End.X);
				return !(Math.Abs(num16 - h2EJX9xjtk4) >= 300.0) && Math.Abs(num17 - h2EJX9xjtk4) < 300.0;
			}).ToList())
			{
				if (Document.CJqlgHN2OXp(item3.LevelId, out var a1pAeylq2gKgmJQGorCV_))
				{
					double val5 = ((!xjJJXMRkZJP) ? item3.CenterLine.Start.X : item3.CenterLine.Start.Y);
					double val6 = ((!xjJJXMRkZJP) ? item3.CenterLine.End.X : item3.CenterLine.End.Y);
					double arg = Math.Min(val5, val6);
					double arg2 = Math.Max(val5, val6);
					Point val7 = func(arg, a1pAeylq2gKgmJQGorCV_.ElevationMm);
					Point val8 = func(arg2, a1pAeylq2gKgmJQGorCV_.ElevationMm);
					double num13 = Math.Max(8.0, 350.0 * ar2JXeZYrp3);
					drawingContext.DrawRectangle(brush6, new Pen(brush2, 0.8), new Rect(val7.X, val7.Y, Math.Max(1.0, val8.X - val7.X), num13));
				}
			}
			if (list.Count > 1)
			{
				Point val9 = func(num3 + 800.0 / Math.Max(0.01, ar2JXeZYrp3), 0.0);
				double x = val9.X;
				for (int num14 = 1; num14 < list.Count; num14++)
				{
					Point val10 = func(0.0, list[num14 - 1].ElevationMm);
					Point val11 = func(0.0, list[num14].ElevationMm);
					double num15 = Math.Round(list[num14].ElevationMm - list[num14 - 1].ElevationMm);
					drawingContext.DrawLine(pen2, new Point(x, val10.Y), new Point(x, val11.Y));
					drawingContext.DrawLine(pen2, new Point(x - 4.0, val10.Y + 4.0), new Point(x + 4.0, val10.Y - 4.0));
					drawingContext.DrawLine(pen2, new Point(x - 4.0, val11.Y + 4.0), new Point(x + 4.0, val11.Y - 4.0));
					FormattedText formattedText4 = new FormattedText(num15.ToString("0", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 9.5, brush2, 1.0);
					drawingContext.DrawText(formattedText4, new Point(x + 6.0, (val10.Y + val11.Y) * 0.5 - formattedText4.Height * 0.5));
				}
			}
		}
		using (eCBlEzgMxh1.RenderOpen())
		{
		}
		using (pgZl4V9wkVb.RenderOpen())
		{
		}
		using (hOwl4nVl0aR.RenderOpen())
		{
		}
	}

	private void Yy6lER6BKPS()
	{
		using (DrawingContext drawingContext_ = ODplEtxW0fR.RenderOpen())
		{
			if (Document == null)
			{
				return;
			}
			Canvas3DRenderer.fpUlAUaqZkf(drawingContext_, Document, ActualWidth, ActualHeight, kaSl4TiQHUn, Vk5l43lc85j, Verl4ZkOGqg, U7Dl4P1lSI8, wvtl4R3lZSU, !IsWhiteBackground, VisibilityOptions, hjRl4iWx3rO);
		}
		using (eCBlEzgMxh1.RenderOpen())
		{
		}
		using (pgZl4V9wkVb.RenderOpen())
		{
		}
		using (hOwl4nVl0aR.RenderOpen())
		{
		}
	}

	private static void xwQlEJ5fGJ4(StructuralCanvasHost qya3j8lKDMC7lW4rIkt4_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		qya3j8lKDMC7lW4rIkt4_0.G6ElK8Fsb0U();
	}

	private static void MC7lEDJo5sJ(StructuralCanvasHost qya3j8lKDMC7lW4rIkt4_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		StructuralCanvasHost structuralCanvasHost = qya3j8lKDMC7lW4rIkt4_0;
		if (structuralCanvasHost.ViewMode == CanvasViewMode.Elevation)
		{
			structuralCanvasHost.G6ElK8Fsb0U();
		}
	}

	private static void qWYlEbflYvV(StructuralCanvasHost qya3j8lKDMC7lW4rIkt4_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		qya3j8lKDMC7lW4rIkt4_0.G6ElK8Fsb0U();
	}

	private static void LkclEvNAcZ8(StructuralCanvasHost qya3j8lKDMC7lW4rIkt4_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		qya3j8lKDMC7lW4rIkt4_0.jADlK0XqaRQ(dependencyPropertyChangedEventArgs_0.NewValue as CanvasScene);
	}

	private static void BY9lEBjf1eE(StructuralCanvasHost qya3j8lKDMC7lW4rIkt4_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		qya3j8lKDMC7lW4rIkt4_0.y8YlK2N6oua(dependencyPropertyChangedEventArgs_0.NewValue as IEnumerable<DraftEntityId>);
	}

	private static void D3NlEGsYcX5(StructuralCanvasHost qya3j8lKDMC7lW4rIkt4_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		qya3j8lKDMC7lW4rIkt4_0.VMelKfDUuHZ(dependencyPropertyChangedEventArgs_0.NewValue as CanvasPrimitive);
	}

	static StructuralCanvasHost()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected Obj, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected Obj, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected Obj, but got Unknown
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Expected Obj, but got Unknown
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Expected Obj, but got Unknown
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Expected Obj, but got Unknown
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Expected Obj, but got Unknown
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Expected Obj, but got Unknown
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Expected Obj, but got Unknown
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Expected Obj, but got Unknown
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Expected Obj, but got Unknown
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Expected Obj, but got Unknown
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Expected Obj, but got Unknown
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Expected Obj, but got Unknown
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Expected Obj, but got Unknown
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Expected Obj, but got Unknown
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Expected Obj, but got Unknown
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Expected Obj, but got Unknown
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Expected Obj, but got Unknown
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Expected Obj, but got Unknown
		krVlEQSldUI = DependencyProperty.Register("Scene", typeof(CanvasScene), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, (PropertyChangedCallback)((d, e) => LkclEvNAcZ8((StructuralCanvasHost)d, e))));
		DIylE6OcFIM = DependencyProperty.Register("SelectionIds", typeof(IEnumerable<DraftEntityId>), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, (PropertyChangedCallback)((d, e) => BY9lEBjf1eE((StructuralCanvasHost)d, e))));
		d3olErb709P = DependencyProperty.Register("PreviewPrimitive", typeof(CanvasPrimitive), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, (PropertyChangedCallback)((d, e) => D3NlEGsYcX5((StructuralCanvasHost)d, e))));
		kjBlEXQKFRS = DependencyProperty.Register("PreviewPrimitives", typeof(IEnumerable<CanvasPrimitive>), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, (PropertyChangedCallback)EhGlK6rTBlm));
		HxElE03u4LO = DependencyProperty.Register("CommandStartWorld", typeof(DraftPoint?), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null));
		h80lE28Ehj0 = DependencyProperty.Register("IsSelectionTool", typeof(bool), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)true));
		j48lEfPjyFo = DependencyProperty.Register("ViewMode", typeof(CanvasViewMode), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)CanvasViewMode.Plan2D, (PropertyChangedCallback)((d, e) => xwQlEJ5fGJ4((StructuralCanvasHost)d, e))));
		cqelEIxiPNA = DependencyProperty.Register("SelectedElevationGrid", typeof(string), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)string.Empty, (PropertyChangedCallback)((d, e) => MC7lEDJo5sJ((StructuralCanvasHost)d, e))));
		G3alEy4w2rm = DependencyProperty.Register("Document", typeof(DraftDocument), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, (PropertyChangedCallback)((d, e) => qWYlEbflYvV((StructuralCanvasHost)d, e))));
		vbulESGW3bj = DependencyProperty.Register("ActiveToolName", typeof(string), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)"Chọn", (PropertyChangedCallback)UqWlKQ3ZqjW));
		egxlEWSwEV0 = DependencyProperty.Register("ActiveAlignment", typeof(ElementAlignment), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)ElementAlignment.Center, (PropertyChangedCallback)fLFlKrYAyJ1));
		NwflE8ikqWQ = DependencyProperty.Register("ActiveSectionName", typeof(string), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)string.Empty, (PropertyChangedCallback)cbAlKXiZnRb));
		LPdlE5WuLwQ = DependencyProperty.Register("ActiveSectionDimensions", typeof(string), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)string.Empty, (PropertyChangedCallback)cbAlKXiZnRb));
		P95lEuPZoTT = DependencyProperty.Register("ActiveColumnAnchor", typeof(ColumnPlacementAnchor), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)ColumnPlacementAnchor.Center, (PropertyChangedCallback)cbAlKXiZnRb));
		PcSlE161ZPd = DependencyProperty.Register("ActiveColumnRotation", typeof(double), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)0.0, (PropertyChangedCallback)cbAlKXiZnRb));
		PZqlE7W3mwJ = DependencyProperty.Register("ActiveBeamDrawMode", typeof(BeamDrawMode), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)BeamDrawMode.TwoPoints, (PropertyChangedCallback)cbAlKXiZnRb));
		SNtlEOJWpkG = DependencyProperty.Register("HoveredCadEntity", typeof(CadEntity), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			(d as StructuralCanvasHost)?.S2SlKdgcygY();
		})));
		LfHlEq3Eb3I = DependencyProperty.Register("SelectedCadEntity", typeof(CadEntity), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			(d as StructuralCanvasHost)?.S2SlKdgcygY();
		})));
		RLxlEgOPXtc = DependencyProperty.Register("SelectedCadEntities", typeof(IReadOnlyList<CadEntity>), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			(d as StructuralCanvasHost)?.S2SlKdgcygY();
		})));
		E6VlEaZ78HB = DependencyProperty.Register("PushBasePoint", typeof(DraftPoint?), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			(d as StructuralCanvasHost)?.S2SlKdgcygY();
		})));
		UkdlE4BS6XE = DependencyProperty.Register("ManualMeasureSegments", typeof(IReadOnlyList<DraftSegment>), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, FrameworkPropertyMetadataOptions.AffectsRender));
		H43lEoZUua6 = DependencyProperty.Register("IsSnapEnabled", typeof(bool), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)true, (PropertyChangedCallback)x8vlKwGGHon));
		ItblEkTQx6H = DependencyProperty.Register("IsOrthoEnabled", typeof(bool), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)false, (PropertyChangedCallback)x8vlKwGGHon));
		sIllEA4l5rf = DependencyProperty.Register("VisibilityOptions", typeof(CanvasVisibilityOptions), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata(new CanvasVisibilityOptions(), FrameworkPropertyMetadataOptions.AffectsRender, ANNlKGFAgAb));
		WDBlEFWrkRU = DependencyProperty.Register("ActiveDrawOffsetX", typeof(double), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)0.0, (PropertyChangedCallback)cbAlKXiZnRb));
		z4glEYjxPuY = DependencyProperty.Register("ActiveDrawOffsetY", typeof(double), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)0.0, (PropertyChangedCallback)cbAlKXiZnRb));
		YvVlEd2GZ1X = DependencyProperty.Register("IsWhiteBackground", typeof(bool), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)false, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((StructuralCanvasHost)(object)d).G6ElK8Fsb0U();
		})));
		bR7lEpmxAPc = DependencyProperty.Register("SnapOptions", typeof(SnapOptions), typeof(StructuralCanvasHost), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, (PropertyChangedCallback)vl6lKvDALrl));
	}

	[CompilerGenerated]
	private bool vCnlEhK6Mtj(CanvasPrimitive canvasPrimitive_2)
	{
		return hjRl4iWx3rO.Contains(canvasPrimitive_2.Id);
	}

	[CompilerGenerated]
	private bool Lw0lEw0N2WV(CanvasPrimitive canvasPrimitive_2)
	{
		return hjRl4iWx3rO.Contains(canvasPrimitive_2.Id);
	}

	internal static bool YgUqDKQ0Ogt7WkZkEV2X()
	{
		return M17HqPQ07wPrOup6c1XR == null;
	}
}
