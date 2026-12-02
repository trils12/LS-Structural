using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

using Geometry = System.Windows.Media.Geometry;

public sealed class HtSteelViewport3D : Grid
{
	private enum DragMode
	{
		None,
		Pan,
		Orbit,
		Box
	}

	private sealed class jNPWKPJ45I6KDs10cKQS
	{
		[CompilerGenerated]
		private readonly Geometry G09J4ubtnUu;

		[CompilerGenerated]
		private readonly string bHdJ41fWZLs;

		private static object WapOyvfJbwOPQTiHK9MW;

		public Geometry Shape
		{
			[CompilerGenerated]
			get
			{
				return G09J4ubtnUu;
			}
		}

		public string View
		{
			[CompilerGenerated]
			get
			{
				return bHdJ41fWZLs;
			}
		}

		public jNPWKPJ45I6KDs10cKQS(Geometry geometry_1, string string_1)
		{
			G09J4ubtnUu = geometry_1;
			bHdJ41fWZLs = string_1;
		}

		internal static bool NukdvZfJvkhNc5WIgoho()
		{
			return WapOyvfJbwOPQTiHK9MW == null;
		}
	}

	private readonly struct OXQNu7J47n7qMRI0UHTG(V3 v3_2, V3 v3_3, bool bool_1)
	{
		[CompilerGenerated]
		private readonly V3 QxfJ4OojWc4 = v3_2;

		[CompilerGenerated]
		private readonly V3 Rp1J4qpOIaU = v3_3;

		[CompilerGenerated]
		private readonly bool YXTJ4gYoaFV = bool_1;

		internal static object PAh3hMfJGtY5nbjce7Zk;

		public V3 A
		{
			[CompilerGenerated]
			get
			{
				return QxfJ4OojWc4;
			}
		}

		public V3 B
		{
			[CompilerGenerated]
			get
			{
				return Rp1J4qpOIaU;
			}
		}

		public bool IsConstruction
		{
			[CompilerGenerated]
			get
			{
				return YXTJ4gYoaFV;
			}
		}

		internal static bool WHJ2NMfJhtGHkRpOWRmK()
		{
			return PAh3hMfJGtY5nbjce7Zk == null;
		}
	}

	private enum SnapKind
	{
		End,
		Middle,
		Grid,
		Intersection,
		Perpendicular,
		OnMember,
		Center
	}

	private sealed class DRHxISJ4a7xkk0jTQhLt
	{
		[CompilerGenerated]
		private readonly V3 GWuJ4KPnrh2;

		[CompilerGenerated]
		private readonly SnapKind K1BJ4E8ZiSM;

		private static object DBmscGfJXZ8kYLvQtnCR;

		public V3 Point
		{
			[CompilerGenerated]
			get
			{
				return GWuJ4KPnrh2;
			}
		}

		public SnapKind Kind
		{
			[CompilerGenerated]
			get
			{
				return K1BJ4E8ZiSM;
			}
		}

		public DRHxISJ4a7xkk0jTQhLt(V3 v3_1, SnapKind snapKind_1)
		{
			GWuJ4KPnrh2 = v3_1;
			K1BJ4E8ZiSM = snapKind_1;
		}

		internal static bool Y0Mo2afJ0Eb2Rarkbj0T()
		{
			return DBmscGfJXZ8kYLvQtnCR == null;
		}
	}

	private sealed class oMHN8bJ44wmEZGq4jpdk
	{
		[CompilerGenerated]
		private readonly string jmlJ4oy8dVf;

		[CompilerGenerated]
		private readonly string oKCJ4kjoUjX;

		[CompilerGenerated]
		private readonly Action<V3, V3> RyUJ4AfYdOF;

		[CompilerGenerated]
		private readonly bool ro7J4F6TR4d;

		[CompilerGenerated]
		private Action<V3>? dkhJ4Y6oS0T;

		public string FirstPrompt
		{
			[CompilerGenerated]
			get
			{
				return jmlJ4oy8dVf;
			}
		}

		public string SecondPrompt
		{
			[CompilerGenerated]
			get
			{
				return oKCJ4kjoUjX;
			}
		}

		public Action<V3, V3> Done
		{
			[CompilerGenerated]
			get
			{
				return RyUJ4AfYdOF;
			}
		}

		public bool SinglePoint
		{
			[CompilerGenerated]
			get
			{
				return ro7J4F6TR4d;
			}
		}

		public Action<V3>? OnFirstPointAccepted
		{
			[CompilerGenerated]
			get
			{
				return dkhJ4Y6oS0T;
			}
			[CompilerGenerated]
			set
			{
				dkhJ4Y6oS0T = value;
			}
		}

		public oMHN8bJ44wmEZGq4jpdk(string string_2, string string_3, Action<V3, V3> action_2, bool bool_1)
		{
			jmlJ4oy8dVf = string_2;
			oKCJ4kjoUjX = string_3;
			RyUJ4AfYdOF = action_2;
			ro7J4F6TR4d = bool_1;
		}
	}

	private sealed class Bcx3WVJ4d2YmB8bif2ZK
	{
		[CompilerGenerated]
		private readonly string rXkJ4pLUNY7;

		[CompilerGenerated]
		private readonly string wPJJ4tYmRci;

		[CompilerGenerated]
		private readonly bool FhMJ4zGYchN;

		[CompilerGenerated]
		private string? xdSJoVemSR4;

		[CompilerGenerated]
		private readonly Action<string, string?> EdlJonF0yA9;

		private static object uGrHNnfJS3T81IPfF8Vu;

		public string FirstPrompt
		{
			[CompilerGenerated]
			get
			{
				return rXkJ4pLUNY7;
			}
		}

		public string SecondPrompt
		{
			[CompilerGenerated]
			get
			{
				return wPJJ4tYmRci;
			}
		}

		public bool SinglePartOnly
		{
			[CompilerGenerated]
			get
			{
				return FhMJ4zGYchN;
			}
		}

		public string? PrimaryPartId
		{
			[CompilerGenerated]
			get
			{
				return xdSJoVemSR4;
			}
			[CompilerGenerated]
			set
			{
				xdSJoVemSR4 = value;
			}
		}

		public Action<string, string?> Done
		{
			[CompilerGenerated]
			get
			{
				return EdlJonF0yA9;
			}
		}

		public Bcx3WVJ4d2YmB8bif2ZK(string string_3, string string_4, bool bool_1, Action<string, string?> done)
		{
			rXkJ4pLUNY7 = string_3;
			wPJJ4tYmRci = string_4;
			FhMJ4zGYchN = bool_1;
			EdlJonF0yA9 = done;
		}

		internal static bool GnFiPRfJWkG1Re5CysBP()
		{
			return uGrHNnfJS3T81IPfF8Vu == null;
		}
	}

	private sealed class vWdlfjJos0UqbAAYPNbo : FrameworkElement
	{
		private readonly HtSteelViewport3D r00JoHCjvwF;

		internal static object I0YVgifJ5gKiUH8YeXkY;

		public vWdlfjJos0UqbAAYPNbo(HtSteelViewport3D htSteelViewport3D_1)
		{
			r00JoHCjvwF = htSteelViewport3D_1;
		}

		protected override void OnRender(DrawingContext dc)
		{
			r00JoHCjvwF.tUSMbPifRBV(dc);
		}

		internal static bool zfafuNfJu1YattbHnByw()
		{
			return I0YVgifJ5gKiUH8YeXkY == null;
		}
	}

	private sealed class xvFgdBJoUFM5LOYxIeuu
	{
		[CompilerGenerated]
		private readonly HtPart L1rJoLNDF92;

		[CompilerGenerated]
		private readonly PartSolid gpgJoC3knpU;

		[CompilerGenerated]
		private readonly V3 q2tJoiY5nc6;

		[CompilerGenerated]
		private readonly V3 w6yJoebjf4v;

		[CompilerGenerated]
		private GeometryModel3D? aupJol66e1P;

		internal static object ghWTaofJ7CrXuYXaXCVv;

		public HtPart Part
		{
			[CompilerGenerated]
			get
			{
				return L1rJoLNDF92;
			}
		}

		public PartSolid Brep
		{
			[CompilerGenerated]
			get
			{
				return gpgJoC3knpU;
			}
		}

		public V3 Min
		{
			[CompilerGenerated]
			get
			{
				return q2tJoiY5nc6;
			}
		}

		public V3 Max
		{
			[CompilerGenerated]
			get
			{
				return w6yJoebjf4v;
			}
		}

		public GeometryModel3D? Geometry
		{
			[CompilerGenerated]
			get
			{
				return aupJol66e1P;
			}
			[CompilerGenerated]
			set
			{
				aupJol66e1P = value;
			}
		}

		public xvFgdBJoUFM5LOYxIeuu(HtPart htPart_1, PartSolid partSolid_1)
		{
			L1rJoLNDF92 = htPart_1;
			gpgJoC3knpU = partSolid_1;
			partSolid_1.viQTJIvH7Jj(out var v3_, out var v3_2);
			q2tJoiY5nc6 = v3_;
			w6yJoebjf4v = v3_2;
		}

		internal static bool PN1rJWfJOZPlx5Ye0SLX()
		{
			return ghWTaofJ7CrXuYXaXCVv == null;
		}
	}

	[CompilerGenerated]
	private Action<IReadOnlyCollection<string>>? ESJMvipyZUS;

	private readonly Viewport3D lN2Mve3Eu43 = new Viewport3D();

	private readonly OrthographicCamera PmGMvl4nisc = new OrthographicCamera();

	private readonly TranslateTransform3D bfEMvMrKGqH = new TranslateTransform3D();

	private readonly DirectionalLight KTgMv9gruBx = new DirectionalLight(Color.FromRgb(184, 184, 184), new Vector3D(0.0, 0.0, -1.0));

	private readonly ModelVisual3D yMrMvxSPG5M = new ModelVisual3D();

	private readonly vWdlfjJos0UqbAAYPNbo P9GMvmHScY2;

	private readonly DispatcherTimer Kq9MvjTKxtP;

	private readonly List<xvFgdBJoUFM5LOYxIeuu> lKXMvNZRMKa = new List<xvFgdBJoUFM5LOYxIeuu>();

	private readonly Dictionary<GeometryModel3D, xvFgdBJoUFM5LOYxIeuu> bUwMvcK75ms = new Dictionary<GeometryModel3D, xvFgdBJoUFM5LOYxIeuu>();

	private readonly HashSet<string> powMvTwXvyr = new HashSet<string>(StringComparer.Ordinal);

	private List<HtGridLine> LE2Mv3RO5JU = new List<HtGridLine>();

	private V3 OTuMvZZinR5 = V3.Zero;

	private double wEsMvP1E7FS = -55.0;

	private double Gn1MvRVQdct = 28.0;

	private double AC2MvJDiXIQ = 20000.0;

	private double z26MvD5WMhv = 10000.0;

	private V3 hmFMvb1BJdA = V3.Zero;

	private List<DrawingSegment>? WlvMvvEn1F6;

	private double HbhMvBTJpPt = double.NaN;

	private double ly1MvGtFyPe = double.NaN;

	private int v7oMvhCSEBd;

	private bool C7RMvwWcstI;

	private bool clfMvQ8aQUA;

	private DragMode bjEMv6rRbSI;

	private Point lF6Mvr23F7f;

	private Point cMmMvXvC10T;

	private V3 UNuMv0YND1L = V3.Zero;

	private double dCOMv2K6Zs0;

	private double yQAMvfgQxRg;

	private double GrBMvIksT7t;

	private double NcAMvygnRx1;

	private double lBXMvS6vePm;

	private bool QGvMvWWwV0k;

	private bool pVtMv8nS2m1;

	private bool c6HMv5ty8sN;

	private readonly HashSet<string> trnMvuiRfHm = new HashSet<string>(StringComparer.Ordinal);

	private V3 fFpMv1ATtrN = V3.Zero;

	private V3 rHdMv7YKOq1 = V3.Zero;

	private Point OGFMvOeg0ta;

	private Vector gRrMvqO9kXI = new Vector(0.025, 0.0);

	private Vector c0cMvgNjNj1 = new Vector(0.0, -0.025);

	private bool YQ5Mva3QsOt;

	private oMHN8bJ44wmEZGq4jpdk? v8EMvKQ7qIR;

	private V3? RMKMvE1aU73;

	private V3 hJ7Mv4o5hbh;

	private DRHxISJ4a7xkk0jTQhLt? hDiMvo1N0pE;

	private Bcx3WVJ4d2YmB8bif2ZK? p49MvkvHF0M;

	private Action<string>? KLZMvAVGPeb;

	private string? frOMvFnXsap;

	private double NXTMvYvlIR9;

	private Action<List<string>>? KlTMvdG9Rlk;

	private string DGoMvpUPxmu = string.Empty;

	private string UpDMvtTbIPw = "component";

	private string? PgPMvzLHvKc;

	private string? npaMBVaeGEc;

	private HashSet<string>? kUrMBntc02J;

	private DateTime N4fMBsBdEGd = DateTime.MinValue;

	private string VSvMBHlSQGK = "Phối cảnh 3D";

	private readonly List<jNPWKPJ45I6KDs10cKQS> CJTMBUrUZTX = new List<jNPWKPJ45I6KDs10cKQS>();

	private bool jsbMBLJUt76 = true;

	private bool cS1MBCk9Qr9 = true;

	[CompilerGenerated]
	private long K78MBiYGNtD;

	[CompilerGenerated]
	private Action? j0oMBeURrwG;

	[CompilerGenerated]
	private Action<string>? NjTMBl7f266;

	[CompilerGenerated]
	private Action<Point>? w1DMBM1dXQ2;

	[CompilerGenerated]
	private Action<string>? wclMB9wvEYQ;

	private HtSteelModel? nBZMBxCixs7;

	private ModelSliceFilter kBxMBmyuEZC = new ModelSliceFilter();

	private static readonly Dictionary<string, Material> jn9MBjAlhjM;

	private static readonly Brush YVMMBNEJTXE;

	private static readonly Brush gllMBcS8fyT;

	private static readonly Pen NaiMBTEwdm7;

	private string? YJqMB3WJEnp;

	private static readonly Typeface AuuMBZOYCY2;

	private static readonly Typeface YVfMBPNWZpw;

	private static readonly Pen q1ZMBRUCPsI;

	private static readonly Pen eeJMBJJE52n;

	private static readonly Pen VpaMBDoxxDl;

	private static readonly Brush H7CMBb4HDDC;

	private static readonly Brush CSNMBvLIEHJ;

	private static readonly Pen KbAMBByyE2e;

	private static readonly Pen afcMBG6FdNk;

	private static readonly Brush JcGMBhDPGfd;

	private static readonly Brush E5rMBwb0QJm;

	private static readonly Brush nTSMBQ8wkgX;

	private static readonly Brush VdXMB6cnbT1;

	private static readonly Brush cL4MBrrXJIn;

	private static readonly Pen B9FMBXqEEZQ;

	private static readonly Brush hr3MB0AMNpo;

	private static readonly Brush iiVMB2kFP0m;

	private static readonly Pen HunMBfIjVt6;

	private static readonly Pen bjpMBIl0Eam;

	private static readonly Brush yJOMByvWDOn;

	private static readonly Brush GxcMBS39KK2;

	private static readonly Pen w0xMBWp3Sf4;

	private static readonly Pen QcFMB8q4OXv;

	private static readonly Pen jgJMB585EOy;

	[CompilerGenerated]
	private bool MFbMBuHqYny = true;

	[CompilerGenerated]
	private bool mQyMB1Fewcs = true;

	[CompilerGenerated]
	private bool ekMMB7JHOVw = true;

	[CompilerGenerated]
	private bool aLlMBOSbAW2 = true;

	[CompilerGenerated]
	private bool misMBqhHVUa = true;

	[CompilerGenerated]
	private bool aqjMBgijxBm = true;

	[CompilerGenerated]
	private bool ocUMBawLdVg = true;

	[CompilerGenerated]
	private bool EDtMBKfTjiy;

	private static readonly Pen jqnMBEYsDEK;

	private static readonly Pen TE0MB45v0y9;

	private static readonly Pen j61MBoA4O9p;

	private static readonly Pen NRDMBkjiYIY;

	private static readonly Brush cLYMBAB8Xah;

	private static readonly Pen a9sMBF03Qe6;

	private static readonly Brush bHmMBY5wh3s;

	private static readonly Brush juVMBdxLwrD;

	private static readonly Pen VhoMBpIfof6;

	private static readonly Pen xntMBtFO2WP;

	private static readonly Pen wjxMBz6EZR5;

	private static readonly Pen y48MGV1qw3W;

	private static readonly Pen oufMGn3Rs35;

	private static readonly Brush AuUMGsPQBVT;

	private static readonly Pen qTdMGHcYJZJ;

	private static object OoXcPvQ866p19TMtUyIZ;

	public bool ShowEdges
	{
		get
		{
			return QGvMvWWwV0k;
		}
		set
		{
			if (QGvMvWWwV0k != value)
			{
				QGvMvWWwV0k = value;
				if (value)
				{
					ibeMbiOrvGs();
				}
				P9GMvmHScY2.InvalidateVisual();
			}
		}
	}

	public bool ShowGrids
	{
		get
		{
			return jsbMBLJUt76;
		}
		set
		{
			jsbMBLJUt76 = value;
			P9GMvmHScY2.InvalidateVisual();
		}
	}

	public bool ShowComponentCones
	{
		get
		{
			return cS1MBCk9Qr9;
		}
		set
		{
			if (cS1MBCk9Qr9 != value)
			{
				cS1MBCk9Qr9 = value;
				if (!value && npaMBVaeGEc != null)
				{
					npaMBVaeGEc = null;
					kUrMBntc02J = null;
					cvaMbHpdcYR();
				}
				P9GMvmHScY2.InvalidateVisual();
			}
		}
	}

	public IReadOnlyCollection<string> SelectedIds => powMvTwXvyr;

	public long LastEdgeMs
	{
		[CompilerGenerated]
		get
		{
			return K78MBiYGNtD;
		}
		[CompilerGenerated]
		private set
		{
			K78MBiYGNtD = value;
		}
	}

	public string ViewName => VSvMBHlSQGK;

	private double MmPerPixel => AC2MvJDiXIQ / Math.Max(ActualWidth, 1.0);

	public bool ShowMarks
	{
		get
		{
			return pVtMv8nS2m1;
		}
		set
		{
			pVtMv8nS2m1 = value;
			P9GMvmHScY2.InvalidateVisual();
		}
	}

	public int HiddenCount => trnMvuiRfHm.Count;

	public bool IsPicking
	{
		get
		{
			if (v8EMvKQ7qIR != null || p49MvkvHF0M != null || KlTMvdG9Rlk != null)
			{
				return true;
			}
			return KLZMvAVGPeb != null;
		}
	}

	public double WorkPlaneZ
	{
		get
		{
			return NXTMvYvlIR9;
		}
		set
		{
			if (Math.Abs(NXTMvYvlIR9 - value) >= 0.5)
			{
				NXTMvYvlIR9 = value;
				P9GMvmHScY2.InvalidateVisual();
			}
		}
	}

	public string SelectionMode
	{
		get
		{
			return UpDMvtTbIPw;
		}
		set
		{
			string text = (string.IsNullOrWhiteSpace(value) ? "component" : value.Trim().ToLowerInvariant());
			if (!(UpDMvtTbIPw == text))
			{
				UpDMvtTbIPw = text;
				PgPMvzLHvKc = null;
				npaMBVaeGEc = null;
				kUrMBntc02J = null;
				cvaMbHpdcYR();
				P9GMvmHScY2.InvalidateVisual();
			}
		}
	}

	public bool SnapEnd
	{
		[CompilerGenerated]
		get
		{
			return MFbMBuHqYny;
		}
		[CompilerGenerated]
		set
		{
			MFbMBuHqYny = value;
		}
	}

	public bool SnapMid
	{
		[CompilerGenerated]
		get
		{
			return mQyMB1Fewcs;
		}
		[CompilerGenerated]
		set
		{
			mQyMB1Fewcs = value;
		}
	}

	public bool SnapGrid
	{
		[CompilerGenerated]
		get
		{
			return ekMMB7JHOVw;
		}
		[CompilerGenerated]
		set
		{
			ekMMB7JHOVw = value;
		}
	}

	public bool SnapIntersection
	{
		[CompilerGenerated]
		get
		{
			return aLlMBOSbAW2;
		}
		[CompilerGenerated]
		set
		{
			aLlMBOSbAW2 = value;
		}
	}

	public bool SnapPerpendicular
	{
		[CompilerGenerated]
		get
		{
			return misMBqhHVUa;
		}
		[CompilerGenerated]
		set
		{
			misMBqhHVUa = value;
		}
	}

	public bool SnapNearest
	{
		[CompilerGenerated]
		get
		{
			return aqjMBgijxBm;
		}
		[CompilerGenerated]
		set
		{
			aqjMBgijxBm = value;
		}
	}

	public bool SnapCenter
	{
		[CompilerGenerated]
		get
		{
			return ocUMBawLdVg;
		}
		[CompilerGenerated]
		set
		{
			ocUMBawLdVg = value;
		}
	}

	public bool OrthoMode
	{
		[CompilerGenerated]
		get
		{
			return EDtMBKfTjiy;
		}
		[CompilerGenerated]
		set
		{
			EDtMBKfTjiy = value;
		}
	}

	public event Action<IReadOnlyCollection<string>>? SelectionChanged
	{
		[CompilerGenerated]
		add
		{
			Action<IReadOnlyCollection<string>> action = ESJMvipyZUS;
			Action<IReadOnlyCollection<string>> action2;
			do
			{
				action2 = action;
				Action<IReadOnlyCollection<string>> value2 = (Action<IReadOnlyCollection<string>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref ESJMvipyZUS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IReadOnlyCollection<string>> action = ESJMvipyZUS;
			Action<IReadOnlyCollection<string>> action2;
			do
			{
				action2 = action;
				Action<IReadOnlyCollection<string>> value2 = (Action<IReadOnlyCollection<string>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref ESJMvipyZUS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? EdgesUpdated
	{
		[CompilerGenerated]
		add
		{
			Action action = j0oMBeURrwG;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref j0oMBeURrwG, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = j0oMBeURrwG;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref j0oMBeURrwG, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? ViewChanged
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = NjTMBl7f266;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref NjTMBl7f266, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = NjTMBl7f266;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref NjTMBl7f266, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Point>? ContextRequested
	{
		[CompilerGenerated]
		add
		{
			Action<Point> action = w1DMBM1dXQ2;
			Action<Point> action2;
			do
			{
				action2 = action;
				Action<Point> value2 = (Action<Point>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref w1DMBM1dXQ2, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Point> action = w1DMBM1dXQ2;
			Action<Point> action2;
			do
			{
				action2 = action;
				Action<Point> value2 = (Action<Point>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref w1DMBM1dXQ2, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? ToolPromptChanged
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = wclMB9wvEYQ;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref wclMB9wvEYQ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = wclMB9wvEYQ;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref wclMB9wvEYQ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public HtSteelViewport3D()
	{
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Expected Obj, but got Unknown
		ClipToBounds = true;
		Focusable = true;
		LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Color.FromRgb(52, 59, 76), Color.FromRgb(20, 22, 29), 90.0);
		((Freezable)linearGradientBrush).Freeze();
		Background = linearGradientBrush;
		PmGMvl4nisc.UpDirection = new Vector3D(0.0, 0.0, 1.0);
		PmGMvl4nisc.NearPlaneDistance = 1.0;
		PmGMvl4nisc.FarPlaneDistance = 1000000000.0;
		lN2Mve3Eu43.Camera = PmGMvl4nisc;
		Model3DGroup content = new Model3DGroup
		{
			Children = 
			{
				(Model3D)new AmbientLight(Color.FromRgb(90, 94, 102)),
				(Model3D)KTgMv9gruBx,
				(Model3D)new DirectionalLight(Color.FromRgb(82, 86, 98), new Vector3D(0.45, 0.55, -0.7)),
				(Model3D)new DirectionalLight(Color.FromRgb(48, 54, 66), new Vector3D(-0.6, -0.35, 0.55))
			}
		};
		lN2Mve3Eu43.Children.Add(new ModelVisual3D
		{
			Content = content
		});
		yMrMvxSPG5M.Transform = bfEMvMrKGqH;
		lN2Mve3Eu43.Children.Add(yMrMvxSPG5M);
		P9GMvmHScY2 = new vWdlfjJos0UqbAAYPNbo(this)
		{
			IsHitTestVisible = false
		};
		Children.Add(lN2Mve3Eu43);
		Children.Add(P9GMvmHScY2);
		Kq9MvjTKxtP = new DispatcherTimer((DispatcherPriority)4)
		{
			Interval = TimeSpan.FromMilliseconds(180.0)
		};
		Kq9MvjTKxtP.Tick += (object? sender, EventArgs e) =>
		{
			Kq9MvjTKxtP.Stop();
			SCAMbltfWNs();
		};
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			if (!c6HMv5ty8sN || !(ActualWidth > 10.0) || !(ActualHeight > 10.0))
			{
				qLxMDp7no8V(bool_16: false);
			}
			else
			{
				c6HMv5ty8sN = false;
				Fit(selectedOnly: false);
			}
		};
	}

	public string IMhMDqr358T()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		GeneralTransform3DTo2D generalTransform3DTo2D = yMrMvxSPG5M.TransformToAncestor(lN2Mve3Eu43);
		V3[] array = new V3[4]
		{
			OTuMvZZinR5,
			OTuMvZZinR5 + V3.UnitX * 10000.0,
			OTuMvZZinR5 + new V3(0.0, 10000.0, 0.0),
			OTuMvZZinR5 + V3.UnitZ * 10000.0
		};
		for (int i = 0; i < array.Length; i++)
		{
			V3 v3_ = array[i];
			Point val = Bv5MbVlo32e(v3_);
			Point result = new Point(double.NaN, double.NaN);
			generalTransform3DTo2D?.TryTransform(new Point3D(v3_.X, v3_.Y, v3_.Z), out result);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "[{0:0},{1:0}|{2:0},{3:0}] ", val.X, val.Y, result.X, result.Y);
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "W={0:0} vp={1:0}x{2:0} grid={3:0}x{4:0}", AC2MvJDiXIQ, lN2Mve3Eu43.ActualWidth, lN2Mve3Eu43.ActualHeight, ActualWidth, ActualHeight);
		return stringBuilder.ToString();
	}

	private void PxgMDgRLAD6(string string_7)
	{
		if (!(VSvMBHlSQGK == string_7))
		{
			VSvMBHlSQGK = string_7;
			NjTMBl7f266?.Invoke(string_7);
		}
	}

	public void Qe5MDaub39K(ModelSliceFilter modelSliceFilter_1, bool bool_16 = false)
	{
		kBxMBmyuEZC = modelSliceFilter_1 ?? new ModelSliceFilter();
		if (nBZMBxCixs7 != null)
		{
			WWsMDKZoviY(nBZMBxCixs7, bool_16);
		}
	}

	public void WWsMDKZoviY(HtSteelModel? htSteelModel_1, bool bool_16)
	{
		nBZMBxCixs7 = htSteelModel_1;
		lKXMvNZRMKa.Clear();
		bUwMvcK75ms.Clear();
		WlvMvvEn1F6 = null;
		v7oMvhCSEBd++;
		Model3DGroup model3DGroup = new Model3DGroup();
		if (htSteelModel_1 != null)
		{
			SteelModelConnectionGenerator.EyJMQRKpmo6(htSteelModel_1);
			trnMvuiRfHm.RemoveWhere((string id) => htSteelModel_1.Parts.All((HtPart p) => p.Id != id));
			foreach (HtPart part in htSteelModel_1.Parts)
			{
				if (!trnMvuiRfHm.Contains(part.Id) && (kBxMBmyuEZC == null || kBxMBmyuEZC.w0OMGboZfe4(part)))
				{
					PartSolid partSolid;
					try
					{
						partSolid = HtPartSolidBuilder.RUOMwCVryiR(part);
					}
					catch (Exception)
					{
						continue;
					}
					partSolid.byVTJyQILRL();
					xvFgdBJoUFM5LOYxIeuu xvFgdBJoUFM5LOYxIeuu2 = new xvFgdBJoUFM5LOYxIeuu(part, partSolid);
					GeometryModel3D geometryModel3D = new GeometryModel3D(YO5Mbs9Lq3X(partSolid), EG3MbCNfOck(part, bool_16: false));
					geometryModel3D.BackMaterial = geometryModel3D.Material;
					xvFgdBJoUFM5LOYxIeuu2.Geometry = geometryModel3D;
					lKXMvNZRMKa.Add(xvFgdBJoUFM5LOYxIeuu2);
					bUwMvcK75ms[geometryModel3D] = xvFgdBJoUFM5LOYxIeuu2;
					model3DGroup.Children.Add(geometryModel3D);
				}
			}
			LE2Mv3RO5JU = htSteelModel_1.Grids.ToList();
		}
		else
		{
			LE2Mv3RO5JU = new List<HtGridLine>();
		}
		yMrMvxSPG5M.Content = model3DGroup;
		if (R9mMbZPNpv7(bool_16: false, out var v3_, out var v3_2))
		{
			z26MvD5WMhv = Math.Max((v3_2 - v3_).Length * 0.5, 1000.0);
			hmFMvb1BJdA = (v3_ + v3_2) * 0.5;
			fFpMv1ATtrN = v3_;
			rHdMv7YKOq1 = v3_2;
		}
		powMvTwXvyr.RemoveWhere((string id) => lKXMvNZRMKa.All((xvFgdBJoUFM5LOYxIeuu s) => s.Part.Id != id));
		cvaMbHpdcYR();
		if (bool_16)
		{
			if (!(ActualWidth > 10.0) || ActualHeight <= 10.0)
			{
				c6HMv5ty8sN = true;
			}
			LcGMD4eD3U9();
		}
		else
		{
			qLxMDp7no8V(bool_16: true);
		}
	}

	public void k4dMDEoFeLs(IEnumerable<string> ienumerable_0)
	{
		powMvTwXvyr.Clear();
		foreach (string item in ienumerable_0)
		{
			powMvTwXvyr.Add(item);
		}
		cvaMbHpdcYR();
		P9GMvmHScY2.InvalidateVisual();
		ESJMvipyZUS?.Invoke(powMvTwXvyr.ToList());
	}

	public void LcGMD4eD3U9()
	{
		Fit(selectedOnly: false);
	}

	public void PFHMDop5b8F()
	{
		Fit(powMvTwXvyr.Count > 0);
	}

	public void JrMMDkvthRE(V3 v3_6, double double_12, double? nullable_1 = null, double? nullable_2 = null)
	{
		OTuMvZZinR5 = v3_6;
		AC2MvJDiXIQ = Polygon2DUtils.LIQTJ9ofBZV(double_12, 400.0, 5000000.0);
		bool flag = false;
		if (nullable_1.HasValue && Math.Abs(wEsMvP1E7FS - nullable_1.Value) > 0.001)
		{
			wEsMvP1E7FS = nullable_1.Value;
			flag = true;
		}
		if (nullable_2.HasValue && Math.Abs(Gn1MvRVQdct - nullable_2.Value) > 0.001)
		{
			Gn1MvRVQdct = nullable_2.Value;
			flag = true;
		}
		if (flag)
		{
			PxgMDgRLAD6("Phối cảnh 3D");
		}
		qLxMDp7no8V(flag);
	}

	private void Fit(bool selectedOnly)
	{
		if (!R9mMbZPNpv7(selectedOnly, out var v3_, out var v3_2))
		{
			qLxMDp7no8V(bool_16: false);
			return;
		}
		OTuMvZZinR5 = (v3_ + v3_2) * 0.5;
		aIAMDd3XOdt(out var v3_3, out var v3_4);
		double val = 0.0;
		double num = 0.0;
		foreach (V3 item in Corners(v3_, v3_2))
		{
			V3 a = item - OTuMvZZinR5;
			val = Math.Max(val, Math.Abs(V3.Dot(a, v3_3)) * 2.0);
			num = Math.Max(num, Math.Abs(V3.Dot(a, v3_4)) * 2.0);
		}
		double num2 = ((ActualHeight <= 1.0) ? 1.6 : (ActualWidth / ActualHeight));
		AC2MvJDiXIQ = Math.Max(Math.Max(val, num * num2) * 1.12, 500.0);
		qLxMDp7no8V(bool_16: false);
	}

	public void IUqMDABeYUo(string string_7)
	{
		switch (string_7)
		{
		case "top":
			wEsMvP1E7FS = -90.0;
			Gn1MvRVQdct = 89.9;
			PxgMDgRLAD6("Mặt bằng");
			break;
		case "side":
			wEsMvP1E7FS = 0.0;
			Gn1MvRVQdct = 0.0;
			PxgMDgRLAD6("Mặt bên phải");
			break;
		case "left":
			wEsMvP1E7FS = 180.0;
			Gn1MvRVQdct = 0.0;
			PxgMDgRLAD6("Mặt bên trái");
			break;
		case "front":
			wEsMvP1E7FS = -90.0;
			Gn1MvRVQdct = 0.0;
			PxgMDgRLAD6("Mặt đứng trước");
			break;
		case "bottom":
			wEsMvP1E7FS = -90.0;
			Gn1MvRVQdct = -89.9;
			PxgMDgRLAD6("Nhìn từ dưới");
			break;
		default:
			wEsMvP1E7FS = -55.0;
			Gn1MvRVQdct = 28.0;
			PxgMDgRLAD6("Phối cảnh 3D");
			break;
		case "back":
			wEsMvP1E7FS = 90.0;
			Gn1MvRVQdct = 0.0;
			PxgMDgRLAD6("Mặt đứng sau");
			break;
		}
		LcGMD4eD3U9();
	}

	public void xKQMDFGj4Af(double double_12, double double_13, string string_7 = "Mặt cắt 2 điểm")
	{
		wEsMvP1E7FS = double_12;
		Gn1MvRVQdct = double_13;
		PxgMDgRLAD6(string_7);
		LcGMD4eD3U9();
	}

	private V3 CBDMDYYLubu()
	{
		double num = wEsMvP1E7FS * Math.PI / 180.0;
		double num2 = Gn1MvRVQdct * Math.PI / 180.0;
		return new V3(Math.Cos(num2) * Math.Cos(num), Math.Cos(num2) * Math.Sin(num), Math.Sin(num2));
	}

	private void aIAMDd3XOdt(out V3 v3_6, out V3 v3_7)
	{
		V3 v = -CBDMDYYLubu();
		v3_6 = V3.Cross(v, V3.UnitZ).Normalize();
		if (v3_6.Length < 0.5)
		{
			v3_6 = V3.UnitX;
		}
		v3_7 = V3.Cross(v3_6, v).Normalize();
	}

	private void qLxMDp7no8V(bool bool_16)
	{
		V3 v = CBDMDYYLubu();
		aIAMDd3XOdt(out var v3_, out var v3_2);
		bfEMvMrKGqH.OffsetX = 0.0 - OTuMvZZinR5.X;
		bfEMvMrKGqH.OffsetY = 0.0 - OTuMvZZinR5.Y;
		bfEMvMrKGqH.OffsetZ = 0.0 - OTuMvZZinR5.Z;
		double num = Math.Abs(V3.Dot(hmFMvb1BJdA - OTuMvZZinR5, v)) + z26MvD5WMhv + 1000.0;
		double num2 = Math.Max(AC2MvJDiXIQ, 1000.0);
		PmGMvl4nisc.Position = new Point3D(v.X * num2, v.Y * num2, v.Z * num2);
		PmGMvl4nisc.NearPlaneDistance = num2 - num;
		PmGMvl4nisc.FarPlaneDistance = num2 + num;
		PmGMvl4nisc.LookDirection = new Vector3D(0.0 - v.X, 0.0 - v.Y, 0.0 - v.Z);
		PmGMvl4nisc.UpDirection = new Vector3D(v3_2.X, v3_2.Y, v3_2.Z);
		PmGMvl4nisc.Width = AC2MvJDiXIQ;
		V3 v2 = -v + v3_ * 0.25 - v3_2 * 0.35;
		KTgMv9gruBx.Direction = new Vector3D(v2.X, v2.Y, v2.Z);
		YQ5Mva3QsOt = false;
		if (bjEMv6rRbSI != DragMode.Orbit)
		{
			if (bool_16 || !RxZMDtfyeIv())
			{
				ibeMbiOrvGs();
			}
		}
		else
		{
			Kq9MvjTKxtP.Stop();
		}
		P9GMvmHScY2.InvalidateVisual();
	}

	private bool RxZMDtfyeIv()
	{
		if (WlvMvvEn1F6 == null || !(Math.Abs(HbhMvBTJpPt - wEsMvP1E7FS) < 1E-09))
		{
			return false;
		}
		return Math.Abs(ly1MvGtFyPe - Gn1MvRVQdct) < 1E-09;
	}

	private void FA7MDzVY2IK()
	{
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		if (YQ5Mva3QsOt)
		{
			return;
		}
		double num = ((lN2Mve3Eu43.ActualWidth <= 1.0) ? ActualWidth : lN2Mve3Eu43.ActualWidth);
		double num2 = ((lN2Mve3Eu43.ActualHeight <= 1.0) ? ActualHeight : lN2Mve3Eu43.ActualHeight);
		if (bjEMv6rRbSI == DragMode.Orbit || bjEMv6rRbSI == DragMode.Pan)
		{
			double num3 = Math.Max(1.0, num) / Math.Max(1.0, AC2MvJDiXIQ);
			OGFMvOeg0ta = new Point(num * 0.5, num2 * 0.5);
			gRrMvqO9kXI = new Vector(num3, 0.0);
			c0cMvgNjNj1 = new Vector(0.0, 0.0 - num3);
			YQ5Mva3QsOt = true;
			return;
		}
		aIAMDd3XOdt(out var v3_, out var v3_2);
		try
		{
			GeneralTransform3DTo2D generalTransform3DTo2D = yMrMvxSPG5M.TransformToAncestor(this);
			if (generalTransform3DTo2D != null)
			{
				V3 v = OTuMvZZinR5 + v3_ * 1000.0;
				V3 v2 = OTuMvZZinR5 + v3_2 * 1000.0;
				if (generalTransform3DTo2D.TryTransform(new Point3D(OTuMvZZinR5.X, OTuMvZZinR5.Y, OTuMvZZinR5.Z), out var result) && generalTransform3DTo2D.TryTransform(new Point3D(v.X, v.Y, v.Z), out var result2) && generalTransform3DTo2D.TryTransform(new Point3D(v2.X, v2.Y, v2.Z), out var result3) && !double.IsNaN(result.X) && !double.IsInfinity(result.X))
				{
					OGFMvOeg0ta = result;
					gRrMvqO9kXI = (result2 - result) / 1000.0;
					c0cMvgNjNj1 = (result3 - result) / 1000.0;
					YQ5Mva3QsOt = true;
					return;
				}
			}
		}
		catch
		{
		}
		double mmPerPixel = MmPerPixel;
		OGFMvOeg0ta = new Point(num * 0.5, num2 * 0.5);
		gRrMvqO9kXI = new Vector(1.0 / mmPerPixel, 0.0);
		c0cMvgNjNj1 = new Vector(0.0, -1.0 / mmPerPixel);
		YQ5Mva3QsOt = true;
	}

	internal Point Bv5MbVlo32e(V3 v3_6)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		FA7MDzVY2IK();
		aIAMDd3XOdt(out var v3_7, out var v3_8);
		V3 a = v3_6 - OTuMvZZinR5;
		double num = V3.Dot(a, v3_7);
		double num2 = V3.Dot(a, v3_8);
		return OGFMvOeg0ta + gRrMvqO9kXI * num + c0cMvgNjNj1 * num2;
	}

	private Point VLYMbn3mXTa(V2 v2_0, V2 v2_1)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		FA7MDzVY2IK();
		double num = v2_0.X - v2_1.X;
		double num2 = v2_0.Y - v2_1.Y;
		return OGFMvOeg0ta + gRrMvqO9kXI * num + c0cMvgNjNj1 * num2;
	}

	private static MeshGeometry3D YO5Mbs9Lq3X(PartSolid partSolid_0)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3DCollection point3DCollection = new Point3DCollection();
		Vector3DCollection vector3DCollection = new Vector3DCollection();
		Int32Collection int32Collection = new Int32Collection();
		foreach (SolidFace face in partSolid_0.Faces)
		{
			List<int> list = PolygonTriangulator.t5TTJK2G8mA(face);
			int count = point3DCollection.Count;
			Vector3D value = new Vector3D(face.Normal.X, face.Normal.Y, face.Normal.Z);
			foreach (V3 vertex in face.Vertices)
			{
				point3DCollection.Add(new Point3D(vertex.X, vertex.Y, vertex.Z));
				vector3DCollection.Add(value);
			}
			foreach (int item in list)
			{
				int32Collection.Add(count + item);
			}
		}
		meshGeometry3D.Positions = point3DCollection;
		meshGeometry3D.Normals = vector3DCollection;
		meshGeometry3D.TriangleIndices = int32Collection;
		((Freezable)meshGeometry3D).Freeze();
		return meshGeometry3D;
	}

	private void cvaMbHpdcYR()
	{
		HashSet<string> hashSet = kUrMBntc02J;
		if (hashSet == null && npaMBVaeGEc != null && nBZMBxCixs7 != null)
		{
			HtConnectionComponent htConnectionComponent = nBZMBxCixs7.Components.FirstOrDefault((HtConnectionComponent htConnectionComponent_0) => string.Equals(htConnectionComponent_0.Id, npaMBVaeGEc, StringComparison.Ordinal));
			if (htConnectionComponent != null && htConnectionComponent.PartIds.Count > 0)
			{
				hashSet = new HashSet<string>(htConnectionComponent.PartIds, StringComparer.Ordinal);
			}
		}
		foreach (xvFgdBJoUFM5LOYxIeuu item in lKXMvNZRMKa)
		{
			if (item.Geometry != null)
			{
				bool bool_ = item.Part.Id == PgPMvzLHvKc || (hashSet?.Contains(item.Part.Id) ?? false);
				Material material = EG3MbCNfOck(item.Part, powMvTwXvyr.Contains(item.Part.Id), bool_);
				if (item.Geometry.Material != material)
				{
					item.Geometry.Material = material;
					item.Geometry.BackMaterial = material;
				}
			}
		}
	}

	internal static Color f66MbUKDRqN(object object_1)
	{
		string text = (string)(object_1 ?? string.Empty);
		if (text.IndexOf("Weld", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (text.IndexOf("Plate", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Stiffener", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return Color.FromRgb(230, 162, 60);
			}
			if (text.IndexOf("Bolt", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Anchor", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return Color.FromRgb(79, 195, 247);
			}
			if (text.IndexOf("GableColumn", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return Color.FromRgb(224, 138, 94);
			}
			if (text.IndexOf("Column", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return Color.FromRgb(216, 110, 78);
			}
			if (text.IndexOf("Rafter", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Chord", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (text.IndexOf("TieStrut", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (text.IndexOf("Web", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Tie", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return Color.FromRgb(127, 178, 224);
					}
					if (text.IndexOf("Purlin", StringComparison.OrdinalIgnoreCase) < 0)
					{
						if (text.IndexOf("Girt", StringComparison.OrdinalIgnoreCase) < 0)
						{
							if (text.IndexOf("Brac", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("SagRod", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								return Color.FromRgb(77, 182, 172);
							}
							if (text.IndexOf("Crane", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								return Color.FromRgb(180, 140, 216);
							}
							if (text.IndexOf("Mezzanine", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								return Color.FromRgb(199, 155, 201);
							}
							return Color.FromRgb(154, 163, 178);
						}
						return Color.FromRgb(111, 176, 142);
					}
					return Color.FromRgb(155, 196, 108);
				}
				return Color.FromRgb(120, 184, 216);
			}
			return Color.FromRgb(94, 156, 214);
		}
		return Color.FromRgb(byte.MaxValue, 82, 82);
	}

	private static Color cVrMbLsF2ai(Color color_0, Color color_1, double double_12)
	{
		return Color.FromRgb((byte)((double)(int)color_0.R + (double)(color_1.R - color_0.R) * double_12), (byte)((double)(int)color_0.G + (double)(color_1.G - color_0.G) * double_12), (byte)((double)(int)color_0.B + (double)(color_1.B - color_0.B) * double_12));
	}

	private static Material EG3MbCNfOck(HtPart htPart_0, bool bool_16, bool bool_17 = false)
	{
		string text = htPart_0.Role ?? string.Empty;
		bool flag = text.IndexOf("Bolt", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Anchor", StringComparison.OrdinalIgnoreCase) >= 0;
		bool flag2 = text.IndexOf("Weld", StringComparison.OrdinalIgnoreCase) >= 0;
		string key;
		if (bool_16)
		{
			if (flag)
			{
				key = (bool_17 ? "__selected_bolt_hover" : "__selected_bolt");
			}
			else
			{
				key = ((!bool_17) ? "__selected" : "__selected_hover");
			}
		}
		else
		{
			key = text + ((!bool_17) ? string.Empty : "__hover");
		}
		if (jn9MBjAlhjM.TryGetValue(key, out var value))
		{
			return value;
		}
		Color color;
		if (bool_16)
		{
			color = ((!flag) ? Color.FromRgb(byte.MaxValue, 213, 79) : Color.FromRgb(56, 232, byte.MaxValue));
		}
		else
		{
			color = f66MbUKDRqN(text);
		}
		if (bool_17)
		{
			color = cVrMbLsF2ai(color, Colors.White, 0.38);
		}
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color)));
		if (bool_16)
		{
			Color color2 = ((!flag) ? Color.FromRgb(80, 60, 0) : Color.FromRgb(0, 60, 85));
			materialGroup.Children.Add(new EmissiveMaterial(new SolidColorBrush(color2)));
		}
		else
		{
			if (flag2)
			{
				materialGroup.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromRgb(66, 14, 14))));
			}
			materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
		}
		((Freezable)materialGroup).Freeze();
		jn9MBjAlhjM[key] = materialGroup;
		return materialGroup;
	}

	private void ibeMbiOrvGs()
	{
		if (QGvMvWWwV0k)
		{
			Kq9MvjTKxtP.Stop();
			Kq9MvjTKxtP.Start();
		}
	}

	private static bool MOSMbeMD1JC(HtPart htPart_0)
	{
		if (htPart_0 == null)
		{
			return false;
		}
		string a = htPart_0.Role ?? string.Empty;
		if (string.Equals(a, "SagRod", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "Bracing", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "TieStrut", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "Purlin", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "Girt", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "Weld", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return true;
	}

	private void SCAMbltfWNs()
	{
		if (!QGvMvWWwV0k || lKXMvNZRMKa.Count == 0 || RxZMDtfyeIv())
		{
			return;
		}
		if (C7RMvwWcstI)
		{
			clfMvQ8aQUA = true;
			return;
		}
		C7RMvwWcstI = true;
		double U5rJoDUJpmI = wEsMvP1E7FS;
		double Bx3JobJwqbZ = Gn1MvRVQdct;
		int eVlJoJsfoou = v7oMvhCSEBd;
		List<PartSolid> jfHJoZnATHm = (from s in lKXMvNZRMKa
			where MOSMbeMD1JC(s.Part)
			select s.Brep).ToList();
		ViewProjectionFrame frame = ViewProjectionFrame.RI3TD0Xx5id(U5rJoDUJpmI, Bx3JobJwqbZ);
		Stopwatch ow2JoRsYZVr = Stopwatch.StartNew();
		Task.Run(() => SolidEdgeProjector.NIOTDqZc1Xj(jfHJoZnATHm, frame, null)).ContinueWith((Task<List<DrawingSegment>> task) => ((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			qDfMbMZTliP(task, ow2JoRsYZVr, eVlJoJsfoou, U5rJoDUJpmI, Bx3JobJwqbZ);
		}), Array.Empty<object>()));
	}

	private void qDfMbMZTliP(Task<List<DrawingSegment>> task_0, Stopwatch stopwatch_0, int int_1, double double_12, double double_13)
	{
		C7RMvwWcstI = false;
		stopwatch_0.Stop();
		if (task_0.Status == TaskStatus.RanToCompletion && int_1 == v7oMvhCSEBd)
		{
			WlvMvvEn1F6 = task_0.Result;
			HbhMvBTJpPt = double_12;
			ly1MvGtFyPe = double_13;
			LastEdgeMs = stopwatch_0.ElapsedMilliseconds;
			P9GMvmHScY2.InvalidateVisual();
			j0oMBeURrwG?.Invoke();
		}
		if (clfMvQ8aQUA || !RxZMDtfyeIv())
		{
			clfMvQ8aQUA = false;
			ibeMbiOrvGs();
		}
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		Focus();
		lF6Mvr23F7f = (cMmMvXvC10T = e.GetPosition(this));
		bool flag = (Keyboard.Modifiers & (ModifierKeys)6) > 0;
		if (e.ChangedButton != MouseButton.Middle)
		{
			if (e.ChangedButton != MouseButton.Left)
			{
				return;
			}
			bjEMv6rRbSI = DragMode.Box;
		}
		else
		{
			if (e.ClickCount == 2)
			{
				LcGMD4eD3U9();
				e.Handled = true;
				return;
			}
			if (!flag)
			{
				bjEMv6rRbSI = DragMode.Pan;
			}
			else
			{
				bjEMv6rRbSI = DragMode.Orbit;
				UNuMv0YND1L = IeAMbcJeerS(lF6Mvr23F7f);
				dCOMv2K6Zs0 = wEsMvP1E7FS;
				yQAMvfgQxRg = Gn1MvRVQdct;
				aIAMDd3XOdt(out var v3_, out var v3_2);
				V3 b = CBDMDYYLubu();
				V3 a = OTuMvZZinR5 - UNuMv0YND1L;
				GrBMvIksT7t = V3.Dot(a, v3_);
				NcAMvygnRx1 = V3.Dot(a, v3_2);
				lBXMvS6vePm = V3.Dot(a, b);
			}
		}
		CaptureMouse();
		e.Handled = true;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		Point position = e.GetPosition(this);
		Vector val = position - cMmMvXvC10T;
		cMmMvXvC10T = position;
		if (bjEMv6rRbSI != DragMode.None && ((v8EMvKQ7qIR == null && KLZMvAVGPeb == null) || bjEMv6rRbSI != DragMode.Box))
		{
			switch (bjEMv6rRbSI)
			{
			case DragMode.Box:
				P9GMvmHScY2.InvalidateVisual();
				break;
			case DragMode.Orbit:
			{
				Vector val2 = position - lF6Mvr23F7f;
				if (!(val2.Length < 1.5))
				{
					PxgMDgRLAD6("Phối cảnh tự do");
					wEsMvP1E7FS = dCOMv2K6Zs0 - val2.X * 0.35;
					Gn1MvRVQdct = Polygon2DUtils.LIQTJ9ofBZV(yQAMvfgQxRg + val2.Y * 0.35, -89.5, 89.5);
					aIAMDd3XOdt(out var v3_3, out var v3_4);
					V3 v = CBDMDYYLubu();
					OTuMvZZinR5 = UNuMv0YND1L + v3_3 * GrBMvIksT7t + v3_4 * NcAMvygnRx1 + v * lBXMvS6vePm;
					qLxMDp7no8V(bool_16: true);
				}
				break;
			}
			case DragMode.Pan:
			{
				aIAMDd3XOdt(out var v3_, out var v3_2);
				double mmPerPixel = MmPerPixel;
				OTuMvZZinR5 = OTuMvZZinR5 - v3_ * (val.X * mmPerPixel) + v3_2 * (val.Y * mmPerPixel);
				qLxMDp7no8V(bool_16: false);
				break;
			}
			}
		}
		else if (v8EMvKQ7qIR != null)
		{
			T4mMbkieRe2(position);
		}
		else if (KLZMvAVGPeb == null)
		{
			s9qMbxUThbr(position);
		}
		else
		{
			hXxMbai8iV6(position);
		}
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Invalid comparison between Unknown and I4
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Invalid comparison between Unknown and I4
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Invalid comparison between Unknown and I4
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseUp(e);
		DragMode dragMode = bjEMv6rRbSI;
		bjEMv6rRbSI = DragMode.None;
		if (IsMouseCaptured)
		{
			ReleaseMouseCapture();
		}
		if (dragMode == DragMode.Orbit)
		{
			YQ5Mva3QsOt = false;
			ibeMbiOrvGs();
			P9GMvmHScY2.InvalidateVisual();
		}
		Point position = e.GetPosition(this);
		Vector val;
		if (e.ChangedButton == MouseButton.Right)
		{
			val = position - lF6Mvr23F7f;
			if (val.Length < 6.0)
			{
				if (p49MvkvHF0M == null || string.IsNullOrEmpty(p49MvkvHF0M.PrimaryPartId))
				{
					if (v8EMvKQ7qIR != null || p49MvkvHF0M != null || KlTMvdG9Rlk != null || KLZMvAVGPeb != null)
					{
						P3TMbg66AFm();
					}
					else
					{
						w1DMBM1dXQ2?.Invoke(position);
					}
				}
				else
				{
					Bcx3WVJ4d2YmB8bif2ZK? bcx3WVJ4d2YmB8bif2ZK = p49MvkvHF0M;
					string primaryPartId = bcx3WVJ4d2YmB8bif2ZK.PrimaryPartId;
					P3TMbg66AFm();
					bcx3WVJ4d2YmB8bif2ZK.Done(primaryPartId, null);
				}
				return;
			}
		}
		if (dragMode != DragMode.Box || e.ChangedButton != MouseButton.Left)
		{
			return;
		}
		if (v8EMvKQ7qIR != null)
		{
			T4mMbkieRe2(position);
			Ik6MboTraJM();
		}
		else if (KLZMvAVGPeb == null)
		{
			if (p49MvkvHF0M != null)
			{
				string text = i3fMbE0K6A5(position);
				if (!string.IsNullOrEmpty(text))
				{
					rJRMb42xp66(text);
				}
				return;
			}
			Point val2 = position;
			bool flag = (Keyboard.Modifiers & (ModifierKeys)2) > 0;
			bool flag2 = (Keyboard.Modifiers & (ModifierKeys)4) > 0;
			bool bool_ = (Keyboard.Modifiers & (ModifierKeys)1) > 0;
			val = val2 - lF6Mvr23F7f;
			bool flag3;
			if (flag3 = val.Length < 4.0)
			{
				string text2 = ksGMbbl7rMn(val2);
				if (text2 != null)
				{
					IUqMDABeYUo(text2);
					P9GMvmHScY2.InvalidateVisual();
					return;
				}
			}
			if (KlTMvdG9Rlk != null && nBZMBxCixs7 != null)
			{
				List<string> list = new List<string>();
				if (flag3)
				{
					HtConnectionComponent htConnectionComponent = uPhMbm9awB3(val2);
					if (htConnectionComponent != null)
					{
						list.Add(htConnectionComponent.Id);
					}
					else
					{
						string kxSJowJy1OP = glSMbjrrrrs(val2);
						if (kxSJowJy1OP != null)
						{
							HtConnectionComponent htConnectionComponent2 = nBZMBxCixs7.Components.FirstOrDefault((HtConnectionComponent c) => c.PartIds.Contains(kxSJowJy1OP));
							if (htConnectionComponent2 != null)
							{
								list.Add(htConnectionComponent2.Id);
							}
						}
					}
				}
				else
				{
					Rect val3 = new Rect(lF6Mvr23F7f, val2);
					HashSet<string> EMhJo6U0lVx = new HashSet<string>(Gm3MbT3Kd7D(lF6Mvr23F7f, val2, val2.X < lF6Mvr23F7f.X), StringComparer.Ordinal);
					foreach (HtConnectionComponent component in nBZMBxCixs7.Components)
					{
						Point val4 = Bv5MbVlo32e(new V3(component.Origin.X, component.Origin.Y, component.Origin.Z));
						if (val3.Contains(val4) || component.PartIds.Any((string pid) => EMhJo6U0lVx.Contains(pid)))
						{
							list.Add(component.Id);
						}
					}
				}
				if (list.Count > 0)
				{
					KlTMvdG9Rlk(list);
				}
				P9GMvmHScY2.InvalidateVisual();
				return;
			}
			List<string> list2;
			if (!flag3)
			{
				list2 = Gm3MbT3Kd7D(lF6Mvr23F7f, val2, val2.X < lF6Mvr23F7f.X);
			}
			else
			{
				HtConnectionComponent htConnectionComponent3 = uPhMbm9awB3(val2);
				if (htConnectionComponent3 == null)
				{
					string text3 = glSMbjrrrrs(val2);
					list2 = ((text3 != null) ? F2LMb9Ea3nG(text3, bool_) : new List<string>());
				}
				else
				{
					list2 = htConnectionComponent3.PartIds.Where((string string_7) => !trnMvuiRfHm.Contains(string_7)).ToList();
				}
			}
			if (!flag)
			{
				if (!flag2)
				{
					powMvTwXvyr.Clear();
					foreach (string item in list2)
					{
						powMvTwXvyr.Add(item);
					}
				}
				else
				{
					foreach (string item2 in list2)
					{
						powMvTwXvyr.Add(item2);
					}
				}
			}
			else
			{
				foreach (string item3 in list2)
				{
					if (!powMvTwXvyr.Remove(item3))
					{
						powMvTwXvyr.Add(item3);
					}
				}
			}
			cvaMbHpdcYR();
			P9GMvmHScY2.InvalidateVisual();
			ESJMvipyZUS?.Invoke(powMvTwXvyr.ToList());
		}
		else
		{
			HtConstructionLine htConstructionLine = TlUMbKQq6Cc(position);
			if (htConstructionLine != null)
			{
				KLZMvAVGPeb(htConstructionLine.Id);
				P9GMvmHScY2.InvalidateVisual();
			}
		}
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseWheel(e);
		Point position = e.GetPosition(this);
		double num = ((e.Delta <= 0) ? 1.2 : (5.0 / 6.0));
		aIAMDd3XOdt(out var v3_, out var v3_2);
		V3 v = CBDMDYYLubu();
		double mmPerPixel = MmPerPixel;
		V3 v2 = OTuMvZZinR5 + v3_ * ((position.X - ActualWidth * 0.5) * mmPerPixel) - v3_2 * ((position.Y - ActualHeight * 0.5) * mmPerPixel);
		AC2MvJDiXIQ = Polygon2DUtils.LIQTJ9ofBZV(AC2MvJDiXIQ * num, 50.0, 5000000.0);
		OTuMvZZinR5 = v2 + (OTuMvZZinR5 - v2) * num;
		if (lrwMbN3D1N3(position, out var v3_3))
		{
			double num2 = V3.Dot(v3_3 - OTuMvZZinR5, v);
			OTuMvZZinR5 += v * num2;
		}
		qLxMDp7no8V(bool_16: false);
		e.Handled = true;
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		if (PgPMvzLHvKc != null || npaMBVaeGEc != null || kUrMBntc02J != null)
		{
			PgPMvzLHvKc = null;
			npaMBVaeGEc = null;
			kUrMBntc02J = null;
			cvaMbHpdcYR();
			P9GMvmHScY2.InvalidateVisual();
		}
	}

	private List<string> F2LMb9Ea3nG(string string_7, bool bool_16)
	{
		if (bool_16 || nBZMBxCixs7 == null || string.Equals(UpDMvtTbIPw, "single", StringComparison.OrdinalIgnoreCase))
		{
			return new List<string> { string_7 };
		}
		if (!string.Equals(UpDMvtTbIPw, "assembly", StringComparison.OrdinalIgnoreCase))
		{
			if (!string.Equals(UpDMvtTbIPw, "frame", StringComparison.OrdinalIgnoreCase))
			{
				HtConnectionComponent htConnectionComponent = nBZMBxCixs7.Components.FirstOrDefault((HtConnectionComponent c) => c.PartIds.Contains(string_7));
				if (htConnectionComponent == null || htConnectionComponent.PartIds.Count < 1)
				{
					return new List<string> { string_7 };
				}
				return htConnectionComponent.PartIds.Where((string pid) => !trnMvuiRfHm.Contains(pid)).ToList();
			}
			HtPart htPart = nBZMBxCixs7.FindPart(string_7);
			if (htPart == null)
			{
				return new List<string> { string_7 };
			}
			double pacJo5qVrJn;
			double num = (pacJo5qVrJn = 0.5 * (htPart.Start.Y + htPart.End.Y));
			double num2 = 1500.0;
			foreach (HtGridLine item in LE2Mv3RO5JU)
			{
				if (Math.Abs(item.Start.Y - item.End.Y) < 10.0)
				{
					double num3 = Math.Abs(item.Start.Y - num);
					if (num3 < num2)
					{
						num2 = num3;
						pacJo5qVrJn = item.Start.Y;
					}
				}
			}
			List<string> list = (from s in lKXMvNZRMKa
				where !trnMvuiRfHm.Contains(s.Part.Id) && !(Math.Abs(s.Part.Start.Y - pacJo5qVrJn) > 520.0) && Math.Abs(s.Part.End.Y - pacJo5qVrJn) <= 520.0
				select s.Part.Id).ToList();
			if (list.Count <= 0)
			{
				return new List<string> { string_7 };
			}
			return list;
		}
		HtPart htPart2 = nBZMBxCixs7.FindPart(string_7);
		object obj;
		if (htPart2 != null)
		{
			obj = htPart2.AssemblyId;
			if (obj != null)
			{
				goto IL_00d6;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_00d6;
		IL_00d6:
		string BqvJoSKAI8e = (string)obj;
		object obj2;
		if (string.IsNullOrEmpty(BqvJoSKAI8e) || string.Equals(BqvJoSKAI8e, "SITE:BOLTS", StringComparison.OrdinalIgnoreCase))
		{
			HtConnectionComponent htConnectionComponent2 = nBZMBxCixs7.Components.FirstOrDefault((HtConnectionComponent c) => c.PartIds.Contains(string_7));
			if (htConnectionComponent2 != null && !string.IsNullOrEmpty(htConnectionComponent2.PrimaryPartId))
			{
				HtPart? htPart3 = nBZMBxCixs7.FindPart(htConnectionComponent2.PrimaryPartId);
				if (htPart3 != null)
				{
					obj2 = htPart3.AssemblyId;
					if (obj2 != null)
					{
						goto IL_017e;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = string.Empty;
				goto IL_017e;
			}
		}
		goto IL_010f;
		IL_010f:
		if (!string.IsNullOrEmpty(BqvJoSKAI8e) && !string.Equals(BqvJoSKAI8e, "SITE:BOLTS", StringComparison.OrdinalIgnoreCase))
		{
			List<string> list2 = (from s in lKXMvNZRMKa
				where !trnMvuiRfHm.Contains(s.Part.Id) && string.Equals(s.Part.AssemblyId, BqvJoSKAI8e, StringComparison.Ordinal)
				select s.Part.Id).ToList();
			if (list2.Count > 0)
			{
				return list2;
			}
		}
		return new List<string> { string_7 };
		IL_017e:
		BqvJoSKAI8e = (string)obj2;
		goto IL_010f;
	}

	private void s9qMbxUThbr(Point point_3)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Invalid comparison between Unknown and I4
		DateTime utcNow = DateTime.UtcNow;
		if (!((utcNow - N4fMBsBdEGd).TotalMilliseconds >= 33.0))
		{
			return;
		}
		N4fMBsBdEGd = utcNow;
		if (ksGMbbl7rMn(point_3) != null)
		{
			Cursor = Cursors.Hand;
			if (PgPMvzLHvKc != null || npaMBVaeGEc != null || kUrMBntc02J != null)
			{
				PgPMvzLHvKc = null;
				npaMBVaeGEc = null;
				kUrMBntc02J = null;
				cvaMbHpdcYR();
				P9GMvmHScY2.InvalidateVisual();
			}
			return;
		}
		HtConnectionComponent htConnectionComponent = uPhMbm9awB3(point_3);
		if (htConnectionComponent != null)
		{
			Cursor = Cursors.Hand;
			if (npaMBVaeGEc != htConnectionComponent.Id)
			{
				npaMBVaeGEc = htConnectionComponent.Id;
				PgPMvzLHvKc = htConnectionComponent.PartIds.FirstOrDefault();
				kUrMBntc02J = new HashSet<string>(htConnectionComponent.PartIds, StringComparer.Ordinal);
				cvaMbHpdcYR();
				P9GMvmHScY2.InvalidateVisual();
			}
			return;
		}
		Cursor = ((KlTMvdG9Rlk == null) ? null : Cursors.Hand);
		string CQDJoOkihkf = glSMbjrrrrs(point_3);
		string srWJoqrpQqt = null;
		bool flag = (Keyboard.Modifiers & (ModifierKeys)1) > 0;
		if (CQDJoOkihkf != null && nBZMBxCixs7 != null && !flag)
		{
			HtConnectionComponent htConnectionComponent2 = nBZMBxCixs7.Components.FirstOrDefault((HtConnectionComponent c) => c.PartIds.Contains(CQDJoOkihkf));
			if (htConnectionComponent2 != null)
			{
				srWJoqrpQqt = htConnectionComponent2.Id;
			}
		}
		if (CQDJoOkihkf == PgPMvzLHvKc && srWJoqrpQqt == npaMBVaeGEc)
		{
			return;
		}
		PgPMvzLHvKc = CQDJoOkihkf;
		npaMBVaeGEc = srWJoqrpQqt;
		if (CQDJoOkihkf == null || flag)
		{
			kUrMBntc02J = null;
			goto IL_007e;
		}
		object obj;
		if (KlTMvdG9Rlk == null || srWJoqrpQqt == null || nBZMBxCixs7 == null)
		{
			obj = F2LMb9Ea3nG(CQDJoOkihkf, bool_16: false);
		}
		else
		{
			HtConnectionComponent? htConnectionComponent3 = nBZMBxCixs7.Components.FirstOrDefault((HtConnectionComponent c) => c.Id == srWJoqrpQqt);
			if (htConnectionComponent3 != null)
			{
				obj = htConnectionComponent3.PartIds;
				if (obj != null)
				{
					goto IL_0182;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<string> { CQDJoOkihkf };
		}
		goto IL_0182;
		IL_0182:
		List<string> collection = (List<string>)obj;
		kUrMBntc02J = new HashSet<string>(collection, StringComparer.Ordinal);
		goto IL_007e;
		IL_007e:
		cvaMbHpdcYR();
		P9GMvmHScY2.InvalidateVisual();
	}

	private HtConnectionComponent? uPhMbm9awB3(Point point_3)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (!cS1MBCk9Qr9 || nBZMBxCixs7 == null || nBZMBxCixs7.Components.Count == 0)
		{
			return null;
		}
		HtConnectionComponent result = null;
		double num = 11.0;
		HashSet<string> J7EJoa6DWNh = new HashSet<string>(lKXMvNZRMKa.Select((xvFgdBJoUFM5LOYxIeuu s) => s.Part.Id), StringComparer.Ordinal);
		foreach (HtConnectionComponent component in nBZMBxCixs7.Components)
		{
			if (component.PartIds.Count != 0 && component.PartIds.Any((string id) => J7EJoa6DWNh.Contains(id)))
			{
				Vector val = Bv5MbVlo32e(new V3(component.Origin.X, component.Origin.Y, component.Origin.Z)) - point_3;
				double length = val.Length;
				if (length < num)
				{
					num = length;
					result = component;
				}
			}
		}
		return result;
	}

	private string? glSMbjrrrrs(Point point_3)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Point point = TranslatePoint(point_3, lN2Mve3Eu43);
		string voHJokqCP3h = null;
		double vcOJooTAHq4 = double.MaxValue;
		VisualTreeHelper.HitTest(lN2Mve3Eu43, null, (HitTestResult result) =>
		{
			if (result is RayMeshGeometry3DHitTestResult { ModelHit: GeometryModel3D modelHit } rayMeshGeometry3DHitTestResult && bUwMvcK75ms.TryGetValue(modelHit, out var value) && rayMeshGeometry3DHitTestResult.DistanceToRayOrigin < vcOJooTAHq4)
			{
				vcOJooTAHq4 = rayMeshGeometry3DHitTestResult.DistanceToRayOrigin;
				voHJokqCP3h = value.Part.Id;
			}
			return HitTestResultBehavior.Continue;
		}, new PointHitTestParameters(point));
		return voHJokqCP3h;
	}

	private bool lrwMbN3D1N3(Point point_3, out V3 v3_6)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		Point point = TranslatePoint(point_3, lN2Mve3Eu43);
		Point3D? vKsJodrsVAO = null;
		double yGTJoYSBud0 = double.MaxValue;
		VisualTreeHelper.HitTest(lN2Mve3Eu43, null, (HitTestResult hitTestResult) =>
		{
			if (hitTestResult is RayMeshGeometry3DHitTestResult { ModelHit: GeometryModel3D modelHit } rayMeshGeometry3DHitTestResult && bUwMvcK75ms.ContainsKey(modelHit) && rayMeshGeometry3DHitTestResult.DistanceToRayOrigin < yGTJoYSBud0)
			{
				yGTJoYSBud0 = rayMeshGeometry3DHitTestResult.DistanceToRayOrigin;
				vKsJodrsVAO = rayMeshGeometry3DHitTestResult.PointHit;
			}
			return HitTestResultBehavior.Continue;
		}, new PointHitTestParameters(point));
		if (vKsJodrsVAO.HasValue)
		{
			Point3D value = vKsJodrsVAO.Value;
			v3_6 = new V3(value.X, value.Y, value.Z);
			return true;
		}
		double num = double.MaxValue;
		V3 v = OTuMvZZinR5;
		bool result = false;
		foreach (xvFgdBJoUFM5LOYxIeuu item in lKXMvNZRMKa)
		{
			V3 v2 = (item.Min + item.Max) * 0.5;
			Vector val = Bv5MbVlo32e(v2) - point_3;
			double length = val.Length;
			if (length < num)
			{
				num = length;
				v = v2;
				result = true;
			}
		}
		v3_6 = v;
		return result;
	}

	private V3 IeAMbcJeerS(Point point_3)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		Point point = TranslatePoint(point_3, lN2Mve3Eu43);
		Point3D? s0KJkVoIEdM = null;
		double fVHJozJufxw = double.MaxValue;
		VisualTreeHelper.HitTest(lN2Mve3Eu43, null, (HitTestResult result) =>
		{
			if (result is RayMeshGeometry3DHitTestResult { ModelHit: GeometryModel3D modelHit } rayMeshGeometry3DHitTestResult && bUwMvcK75ms.ContainsKey(modelHit) && rayMeshGeometry3DHitTestResult.DistanceToRayOrigin < fVHJozJufxw)
			{
				fVHJozJufxw = rayMeshGeometry3DHitTestResult.DistanceToRayOrigin;
				s0KJkVoIEdM = rayMeshGeometry3DHitTestResult.PointHit;
			}
			return HitTestResultBehavior.Continue;
		}, new PointHitTestParameters(point));
		if (!s0KJkVoIEdM.HasValue)
		{
			DRHxISJ4a7xkk0jTQhLt dRHxISJ4a7xkk0jTQhLt = Dy4MbtgUWOw(point_3);
			if (dRHxISJ4a7xkk0jTQhLt != null)
			{
				return dRHxISJ4a7xkk0jTQhLt.Point;
			}
			aIAMDd3XOdt(out var v3_, out var v3_2);
			V3 v = CBDMDYYLubu();
			double mmPerPixel = MmPerPixel;
			V3 v2 = OTuMvZZinR5 + v3_ * ((point_3.X - ActualWidth * 0.5) * mmPerPixel) - v3_2 * ((point_3.Y - ActualHeight * 0.5) * mmPerPixel);
			if (lrwMbN3D1N3(point_3, out var v3_3))
			{
				v2 += v * V3.Dot(v3_3 - v2, v);
			}
			return v2;
		}
		Point3D value = s0KJkVoIEdM.Value;
		return new V3(value.X, value.Y, value.Z);
	}

	private List<string> Gm3MbT3Kd7D(Point point_3, Point point_4, bool bool_16)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		Rect rect_ = new Rect(point_3, point_4);
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		if (nBZMBxCixs7?.Components != null)
		{
			foreach (HtConnectionComponent component in nBZMBxCixs7.Components)
			{
				foreach (string partId in component.PartIds)
				{
					hashSet.Add(partId);
				}
			}
		}
		foreach (xvFgdBJoUFM5LOYxIeuu item in lKXMvNZRMKa)
		{
			Rect empty = Rect.Empty;
			foreach (V3 item2 in Corners(item.Min, item.Max))
			{
				empty.Union(Bv5MbVlo32e(item2));
			}
			bool num;
			if (bool_16)
			{
				if (!rect_.IntersectsWith(empty))
				{
					continue;
				}
				num = YQ3Mb3wlfZN(item, rect_);
			}
			else
			{
				num = rect_.Contains(empty);
			}
			if (num)
			{
				list.Add(item.Part.Id);
				if (!hashSet.Contains(item.Part.Id) && (item.Part.Kind == HtPartKind.Column || item.Part.Kind == HtPartKind.Beam || item.Part.Kind == HtPartKind.Plate))
				{
					list2.Add(item.Part.Id);
				}
			}
		}
		if (KlTMvdG9Rlk != null || list2.Count <= 0 || string.Equals(UpDMvtTbIPw, "assembly", StringComparison.OrdinalIgnoreCase) || string.Equals(UpDMvtTbIPw, "frame", StringComparison.OrdinalIgnoreCase))
		{
			return list;
		}
		return list2;
	}

	private bool YQ3Mb3wlfZN(xvFgdBJoUFM5LOYxIeuu xvFgdBJoUFM5LOYxIeuu_0, Rect rect_0)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		Point val = Bv5MbVlo32e(new V3(xvFgdBJoUFM5LOYxIeuu_0.Part.Start.X, xvFgdBJoUFM5LOYxIeuu_0.Part.Start.Y, xvFgdBJoUFM5LOYxIeuu_0.Part.Start.Z));
		Point val2 = Bv5MbVlo32e(new V3(xvFgdBJoUFM5LOYxIeuu_0.Part.End.X, xvFgdBJoUFM5LOYxIeuu_0.Part.End.Y, xvFgdBJoUFM5LOYxIeuu_0.Part.End.Z));
		if (rect_0.Contains(val) || rect_0.Contains(val2))
		{
			return true;
		}
		Rect val3 = rect_0;
		val3.Inflate(4.0, 4.0);
		int num = 1;
		while (true)
		{
			if (num < 32)
			{
				double num2 = (double)num / 32.0;
				if (val3.Contains(new Point(val.X + (val2.X - val.X) * num2, val.Y + (val2.Y - val.Y) * num2)))
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	private bool R9mMbZPNpv7(bool bool_16, out V3 v3_6, out V3 v3_7)
	{
		v3_6 = new V3(double.MaxValue, double.MaxValue, double.MaxValue);
		v3_7 = new V3(double.MinValue, double.MinValue, double.MinValue);
		bool flag = false;
		foreach (xvFgdBJoUFM5LOYxIeuu item in lKXMvNZRMKa)
		{
			if (!bool_16 || powMvTwXvyr.Contains(item.Part.Id))
			{
				v3_6 = new V3(Math.Min(v3_6.X, item.Min.X), Math.Min(v3_6.Y, item.Min.Y), Math.Min(v3_6.Z, item.Min.Z));
				v3_7 = new V3(Math.Max(v3_7.X, item.Max.X), Math.Max(v3_7.Y, item.Max.Y), Math.Max(v3_7.Z, item.Max.Z));
				flag = true;
			}
		}
		if (!flag && !bool_16 && LE2Mv3RO5JU.Count > 0)
		{
			foreach (HtGridLine item2 in LE2Mv3RO5JU)
			{
				v3_6 = new V3(Math.Min(v3_6.X, Math.Min(item2.Start.X, item2.End.X)), Math.Min(v3_6.Y, Math.Min(item2.Start.Y, item2.End.Y)), Math.Min(v3_6.Z, 0.0));
				v3_7 = new V3(Math.Max(v3_7.X, Math.Max(item2.Start.X, item2.End.X)), Math.Max(v3_7.Y, Math.Max(item2.Start.Y, item2.End.Y)), Math.Max(v3_7.Z, 8000.0));
				flag = true;
			}
			if (nBZMBxCixs7?.Levels != null && nBZMBxCixs7.Levels.Count > 0)
			{
				foreach (HtLevel level in nBZMBxCixs7.Levels)
				{
					v3_6 = new V3(v3_6.X, v3_6.Y, Math.Min(v3_6.Z, level.ElevationMm));
					v3_7 = new V3(v3_7.X, v3_7.Y, Math.Max(v3_7.Z, level.ElevationMm + 500.0));
				}
			}
		}
		return flag;
	}

	private static IEnumerable<V3> Corners(V3 min, V3 max)
	{
		yield return new V3(min.X, min.Y, min.Z);
		yield return new V3(max.X, min.Y, min.Z);
		yield return new V3(min.X, max.Y, min.Z);
		yield return new V3(max.X, max.Y, min.Z);
		yield return new V3(min.X, min.Y, max.Z);
		yield return new V3(max.X, min.Y, max.Z);
		yield return new V3(min.X, max.Y, max.Z);
		yield return new V3(max.X, max.Y, max.Z);
	}

	private void tUSMbPifRBV(DrawingContext drawingContext_0)
	{
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		YQ5Mva3QsOt = false;
		FA7MDzVY2IK();
		if (jsbMBLJUt76)
		{
			gOcMbGJtMpd(drawingContext_0);
		}
		UtdMbhfo6SY(drawingContext_0);
		if (QGvMvWWwV0k && WlvMvvEn1F6 != null && RxZMDtfyeIv() && bjEMv6rRbSI != DragMode.Orbit)
		{
			V2 v2_ = ViewProjectionFrame.RI3TD0Xx5id(HbhMvBTJpPt, ly1MvGtFyPe).Project(OTuMvZZinR5);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				foreach (DrawingSegment item in WlvMvvEn1F6)
				{
					if (!item.Hidden)
					{
						streamGeometryContext.BeginFigure(VLYMbn3mXTa(item.A, v2_), isFilled: false, isClosed: false);
						streamGeometryContext.LineTo(VLYMbn3mXTa(item.B, v2_), isStroked: true, isSmoothJoin: false);
					}
				}
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(null, q1ZMBRUCPsI, streamGeometry);
		}
		if (cS1MBCk9Qr9)
		{
			Jm3MbReWEia(drawingContext_0);
		}
		if (bjEMv6rRbSI != DragMode.Orbit)
		{
			if (bjEMv6rRbSI == DragMode.Box)
			{
				Vector val = cMmMvXvC10T - lF6Mvr23F7f;
				if (val.Length >= 4.0)
				{
					bool flag;
					Pen pen = ((flag = cMmMvXvC10T.X < lF6Mvr23F7f.X) ? afcMBG6FdNk : KbAMBByyE2e);
					drawingContext_0.DrawRectangle((!flag) ? JcGMBhDPGfd : E5rMBwb0QJm, pen, new Rect(lF6Mvr23F7f, cMmMvXvC10T));
				}
			}
		}
		else
		{
			Point center = Bv5MbVlo32e(UNuMv0YND1L);
			drawingContext_0.DrawEllipse(null, HunMBfIjVt6, center, 6.0, 6.0);
			drawingContext_0.DrawLine(HunMBfIjVt6, new Point(center.X - 9.0, center.Y), new Point(center.X + 9.0, center.Y));
			drawingContext_0.DrawLine(HunMBfIjVt6, new Point(center.X, center.Y - 9.0), new Point(center.X, center.Y + 9.0));
		}
		if (pVtMv8nS2m1)
		{
			S0HMbyxf0gS(drawingContext_0);
		}
		if (v8EMvKQ7qIR == null)
		{
			if (p49MvkvHF0M != null)
			{
				FormattedText formattedText = Text(((!string.IsNullOrEmpty(p49MvkvHF0M.PrimaryPartId)) ? p49MvkvHF0M.SecondPrompt : p49MvkvHF0M.FirstPrompt) + "   ·   Esc / Chuột phải: Hoàn tất hoặc huỷ", 11.0, nTSMBQ8wkgX, bold: true);
				Rect rectangle = new Rect((ActualWidth - formattedText.Width) / 2.0 - 14.0, ActualHeight - formattedText.Height - 30.0, formattedText.Width + 28.0, formattedText.Height + 14.0);
				drawingContext_0.DrawRoundedRectangle(AuUMGsPQBVT, qTdMGHcYJZJ, rectangle, 7.0, 7.0);
				drawingContext_0.DrawText(formattedText, new Point(rectangle.X + 14.0, rectangle.Y + 7.0));
			}
			else if (KlTMvdG9Rlk == null)
			{
				if (KLZMvAVGPeb != null)
				{
					FormattedText formattedText2 = Text("XOÁ ĐƯỜNG THAM CHIẾU VẼ TẠM   ·   Click trực tiếp vào đường / vòng tròn tham chiếu nét đứt Cyan để xoá   ·   Esc / Chuột phải: Hoàn tất", 11.0, nTSMBQ8wkgX, bold: true);
					Rect rectangle2 = new Rect((ActualWidth - formattedText2.Width) / 2.0 - 14.0, ActualHeight - formattedText2.Height - 30.0, formattedText2.Width + 28.0, formattedText2.Height + 14.0);
					drawingContext_0.DrawRoundedRectangle(AuUMGsPQBVT, qTdMGHcYJZJ, rectangle2, 7.0, 7.0);
					drawingContext_0.DrawText(formattedText2, new Point(rectangle2.X + 14.0, rectangle2.Y + 7.0));
				}
			}
			else
			{
				FormattedText formattedText3 = Text("MA SAO CHÉP [" + DGoMvpUPxmu + "]   ·   Click hoặc quét khung chọn các liên kết đích trên 3D   ·   Esc / Chuột phải: Hoàn tất", 11.0, nTSMBQ8wkgX, bold: true);
				Rect rectangle3 = new Rect((ActualWidth - formattedText3.Width) / 2.0 - 14.0, ActualHeight - formattedText3.Height - 30.0, formattedText3.Width + 28.0, formattedText3.Height + 14.0);
				drawingContext_0.DrawRoundedRectangle(AuUMGsPQBVT, qTdMGHcYJZJ, rectangle3, 7.0, 7.0);
				drawingContext_0.DrawText(formattedText3, new Point(rectangle3.X + 14.0, rectangle3.Y + 7.0));
			}
		}
		else
		{
			NUZMvnB6CRf(drawingContext_0);
		}
		jqmMb66flnf(drawingContext_0);
		Yl6MbJ7dhSc(drawingContext_0);
		QjcMbDOKyKq(drawingContext_0);
	}

	private void Jm3MbReWEia(DrawingContext drawingContext_0)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		if (nBZMBxCixs7 == null || nBZMBxCixs7.Components.Count == 0)
		{
			return;
		}
		HashSet<string> UddJkHUaxcy = new HashSet<string>(lKXMvNZRMKa.Select((xvFgdBJoUFM5LOYxIeuu s) => s.Part.Id), StringComparer.Ordinal);
		foreach (HtConnectionComponent component in nBZMBxCixs7.Components)
		{
			if (component.PartIds.Count == 0 || !component.PartIds.Any((string id) => UddJkHUaxcy.Contains(id)))
			{
				continue;
			}
			Point center = Bv5MbVlo32e(new V3(component.Origin.X, component.Origin.Y, component.Origin.Z));
			if (!(center.X < 10.0) && !(center.Y < 10.0) && !(center.X > ActualWidth - 10.0) && !(center.Y > ActualHeight - 10.0))
			{
				bool flag = component.PartIds.Any((string id) => powMvTwXvyr.Contains(id));
				bool flag2 = npaMBVaeGEc == component.Id;
				double num = ((!(flag | flag2)) ? 5.5 : 7.5);
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(new Point(center.X, center.Y - num * 1.25), isFilled: true, isClosed: true);
					streamGeometryContext.LineTo(new Point(center.X + num * 0.95, center.Y + num * 0.75), isStroked: true, isSmoothJoin: false);
					streamGeometryContext.LineTo(new Point(center.X - num * 0.95, center.Y + num * 0.75), isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry).Freeze();
				Brush brush;
				if (flag)
				{
					brush = iiVMB2kFP0m;
				}
				else
				{
					brush = (flag2 ? juVMBdxLwrD : YVMMBNEJTXE);
				}
				Pen pen = (flag ? HunMBfIjVt6 : NaiMBTEwdm7);
				drawingContext_0.DrawEllipse(gllMBcS8fyT, pen, center, num + 2.0, num + 2.0);
				drawingContext_0.DrawGeometry(brush, pen, streamGeometry);
			}
		}
	}

	private void Yl6MbJ7dhSc(DrawingContext drawingContext_0)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		FormattedText formattedText = Text(VSvMBHlSQGK.ToUpperInvariant(), 11.0, nTSMBQ8wkgX, bold: true);
		FormattedText formattedText2 = Text(string.Format(CultureInfo.InvariantCulture, "Khung nhìn rộng {0:0.0} m · {1} cấu kiện", AC2MvJDiXIQ / 1000.0, lKXMvNZRMKa.Count), 10.0, VdXMB6cnbT1);
		Rect rectangle = new Rect(12.0, 10.0, Math.Max(formattedText.Width, formattedText2.Width) + 20.0, formattedText.Height + formattedText2.Height + 12.0);
		drawingContext_0.DrawRoundedRectangle(cL4MBrrXJIn, B9FMBXqEEZQ, rectangle, 6.0, 6.0);
		drawingContext_0.DrawText(formattedText, new Point(22.0, 15.0));
		drawingContext_0.DrawText(formattedText2, new Point(22.0, 16.0 + formattedText.Height));
		if (powMvTwXvyr.Count > 0)
		{
			FormattedText formattedText3 = Text("Đang chọn " + powMvTwXvyr.Count, 10.5, hr3MB0AMNpo, bold: true);
			Rect rectangle2 = new Rect(rectangle.Right + 8.0, 10.0, formattedText3.Width + 18.0, rectangle.Height);
			drawingContext_0.DrawRoundedRectangle(iiVMB2kFP0m, HunMBfIjVt6, rectangle2, 6.0, 6.0);
			drawingContext_0.DrawText(formattedText3, new Point(rectangle2.X + 9.0, rectangle2.Y + (rectangle2.Height - formattedText3.Height) / 2.0));
		}
	}

	private void QjcMbDOKyKq(DrawingContext drawingContext_0)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		CJTMBUrUZTX.Clear();
		Point c = new Point(ActualWidth - 64.0, 62.0);
		aIAMDd3XOdt(out var right, out var sQRJklCHA3m);
		V3 BjGJkM9BL23 = CBDMDYYLubu();
		Func<V3, Point> func = (V3 v) =>
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			return new Point(c.X + V3.Dot(v, right) * 26.0, c.Y - V3.Dot(v, sQRJklCHA3m) * 26.0);
		};
		foreach (var item2 in new (V3, V3, V3, string, string)[6]
		{
			(V3.UnitZ, V3.UnitX, new V3(0.0, 1.0, 0.0), "TRÊN", "top"),
			(-V3.UnitZ, V3.UnitX, new V3(0.0, -1.0, 0.0), "DƯỚI", "bottom"),
			(new V3(0.0, -1.0, 0.0), V3.UnitX, V3.UnitZ, "TRƯỚC", "front"),
			(new V3(0.0, 1.0, 0.0), -V3.UnitX, V3.UnitZ, "SAU", "back"),
			(V3.UnitX, new V3(0.0, 1.0, 0.0), V3.UnitZ, "PHẢI", "side"),
			(-V3.UnitX, new V3(0.0, -1.0, 0.0), V3.UnitZ, "TRÁI", "left")
		}.OrderBy(((V3 n, V3 a, V3 b, string label, string view) f) => V3.Dot(f.n, BjGJkM9BL23)))
		{
			double num = V3.Dot(item2.Item1, BjGJkM9BL23);
			if (!(num <= 0.02))
			{
				V3 item = item2.Item1;
				Point[] array = new Point[4]
				{
					func(item - item2.Item2 - item2.Item3),
					func(item + item2.Item2 - item2.Item3),
					func(item + item2.Item2 + item2.Item3),
					func(item - item2.Item2 + item2.Item3)
				};
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(array[0], isFilled: true, isClosed: true);
					streamGeometryContext.PolyLineTo(new Point[3]
					{
						array[1],
						array[2],
						array[3]
					}, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry).Freeze();
				bool flag = YJqMB3WJEnp == item2.Item5;
				byte b = (byte)(58.0 + 64.0 * num);
				SolidColorBrush solidColorBrush = new SolidColorBrush(flag ? Color.FromArgb(240, 79, 143, 216) : Color.FromArgb(230, b, (byte)(b + 4), (byte)(b + 14)));
				((Freezable)solidColorBrush).Freeze();
				drawingContext_0.DrawGeometry(solidColorBrush, bjpMBIl0Eam, streamGeometry);
				CJTMBUrUZTX.Add(new jNPWKPJ45I6KDs10cKQS(streamGeometry, item2.Item5));
				if (num > 0.35)
				{
					FormattedText formattedText = Text(item2.Item4, 8.5, yJOMByvWDOn, bold: true);
					Point val = func(item);
					drawingContext_0.PushOpacity(Math.Min(1.0, (num - 0.35) * 2.5));
					drawingContext_0.DrawText(formattedText, new Point(val.X - formattedText.Width / 2.0, val.Y - formattedText.Height / 2.0));
					drawingContext_0.Pop();
				}
			}
		}
		FormattedText formattedText2 = Text("ISO", 9.0, yJOMByvWDOn, bold: true);
		Rect val2 = new Rect(c.X - 18.0, c.Y + 45.5 + 8.0, 36.0, 17.0);
		drawingContext_0.DrawRoundedRectangle((!(YJqMB3WJEnp == "iso")) ? cL4MBrrXJIn : GxcMBS39KK2, bjpMBIl0Eam, val2, 4.0, 4.0);
		drawingContext_0.DrawText(formattedText2, new Point(val2.X + (val2.Width - formattedText2.Width) / 2.0, val2.Y + (val2.Height - formattedText2.Height) / 2.0));
		CJTMBUrUZTX.Add(new jNPWKPJ45I6KDs10cKQS(new RectangleGeometry(val2), "iso"));
	}

	private string? ksGMbbl7rMn(Point point_3)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int num = CJTMBUrUZTX.Count - 1;
		while (num >= 0)
		{
			if (!CJTMBUrUZTX[num].Shape.FillContains(point_3))
			{
				num--;
				continue;
			}
			if (YJqMB3WJEnp != CJTMBUrUZTX[num].View)
			{
				YJqMB3WJEnp = CJTMBUrUZTX[num].View;
				P9GMvmHScY2.InvalidateVisual();
			}
			return CJTMBUrUZTX[num].View;
		}
		if (YJqMB3WJEnp != null)
		{
			YJqMB3WJEnp = null;
			P9GMvmHScY2.InvalidateVisual();
		}
		return null;
	}

	private double nIcMbvM8YUZ()
	{
		if (kBxMBmyuEZC == null || !string.Equals(kBxMBmyuEZC.SliceMode, "GridY", StringComparison.OrdinalIgnoreCase))
		{
			double num = double.MaxValue;
			foreach (HtGridLine item in LE2Mv3RO5JU)
			{
				if (Math.Abs(item.Start.Y - item.End.Y) < 10.0)
				{
					num = Math.Min(num, item.Start.Y);
				}
			}
			if (!(num >= 8.988465674311579E+307))
			{
				return num;
			}
			return 0.0;
		}
		return kBxMBmyuEZC.SliceCoordMm;
	}

	private double oHNMbBZAhbY()
	{
		if (kBxMBmyuEZC == null || !string.Equals(kBxMBmyuEZC.SliceMode, "GridX", StringComparison.OrdinalIgnoreCase))
		{
			double num = double.MaxValue;
			foreach (HtGridLine item in LE2Mv3RO5JU)
			{
				if (Math.Abs(item.Start.X - item.End.X) < 10.0)
				{
					num = Math.Min(num, item.Start.X);
				}
			}
			if (!(num >= 8.988465674311579E+307))
			{
				return num;
			}
			return 0.0;
		}
		return kBxMBmyuEZC.SliceCoordMm;
	}

	private void gOcMbGJtMpd(DrawingContext drawingContext_0)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0943: Unknown result type (might be due to invalid IL or missing references)
		//IL_0948: Unknown result type (might be due to invalid IL or missing references)
		//IL_0956: Unknown result type (might be due to invalid IL or missing references)
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0963: Unknown result type (might be due to invalid IL or missing references)
		//IL_0965: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0970: Unknown result type (might be due to invalid IL or missing references)
		//IL_0975: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09db: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_070a: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_0868: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
		double num = ((kBxMBmyuEZC != null && string.Equals(kBxMBmyuEZC.SliceMode, "PlanLevel", StringComparison.OrdinalIgnoreCase)) ? kBxMBmyuEZC.SliceCoordMm : 0.0);
		if (!(Math.Abs(Gn1MvRVQdct) < 15.0))
		{
			foreach (HtGridLine item in LE2Mv3RO5JU)
			{
				V3 v3_ = new V3(item.Start.X, item.Start.Y, num);
				V3 v3_2 = new V3(item.End.X, item.End.Y, num);
				Point val = Bv5MbVlo32e(v3_);
				Point val2 = Bv5MbVlo32e(v3_2);
				drawingContext_0.DrawLine(eeJMBJJE52n, val, val2);
				Vector val3 = val2 - val;
				if (val3.Length >= 1.0)
				{
					val3.Normalize();
					WakMbQiGq2Q(drawingContext_0, val - val3 * 14.0, item.Name);
					WakMbQiGq2Q(drawingContext_0, val2 + val3 * 14.0, item.Name);
				}
				else
				{
					WakMbQiGq2Q(drawingContext_0, new Point(val.X, val.Y + 14.0), item.Name);
				}
			}
			if (!(Math.Abs(NXTMvYvlIR9 - num) <= 5.0))
			{
				foreach (HtGridLine item2 in LE2Mv3RO5JU)
				{
					Point point = Bv5MbVlo32e(new V3(item2.Start.X, item2.Start.Y, NXTMvYvlIR9));
					Point point2 = Bv5MbVlo32e(new V3(item2.End.X, item2.End.Y, NXTMvYvlIR9));
					drawingContext_0.DrawLine(jqnMBEYsDEK, point, point2);
				}
			}
		}
		if (!(Math.Abs(Gn1MvRVQdct) < 42.0))
		{
			return;
		}
		V3 v = -CBDMDYYLubu();
		bool flag = Math.Abs(v.Y) >= Math.Abs(v.X);
		double num2 = 0.0;
		double num3 = 8500.0;
		if (nBZMBxCixs7?.Levels != null && nBZMBxCixs7.Levels.Count > 0)
		{
			num2 = Math.Min(0.0, nBZMBxCixs7.Levels.Min((HtLevel l) => l.ElevationMm));
			num3 = Math.Max(8000.0, nBZMBxCixs7.Levels.Max((HtLevel l) => l.ElevationMm));
		}
		double z = num2 - 1200.0;
		double z2 = num3 + 1400.0;
		if (!flag)
		{
			double x = oHNMbBZAhbY();
			List<HtGridLine> list = (from g in LE2Mv3RO5JU
				where Math.Abs(g.Start.Y - g.End.Y) < 10.0
				group g by Math.Round(g.Start.Y, 0) into grp
				select grp.First() into g
				orderby g.Start.Y
				select g).ToList();
			double num4 = ((list.Count <= 0) ? 0.0 : list[0].Start.Y);
			double num5 = ((list.Count <= 0) ? 34000.0 : list[list.Count - 1].Start.Y);
			foreach (HtGridLine item3 in list)
			{
				double y = item3.Start.Y;
				Point val4 = Bv5MbVlo32e(new V3(x, y, z));
				Point val5 = Bv5MbVlo32e(new V3(x, y, z2));
				drawingContext_0.DrawLine(eeJMBJJE52n, val4, val5);
				Vector val6 = val5 - val4;
				if (val6.Length <= 2.0)
				{
					WakMbQiGq2Q(drawingContext_0, new Point(val4.X, val4.Y + 14.0), item3.Name);
					continue;
				}
				val6.Normalize();
				WakMbQiGq2Q(drawingContext_0, val4 - val6 * 14.0, item3.Name);
				WakMbQiGq2Q(drawingContext_0, val5 + val6 * 14.0, item3.Name);
			}
			if (nBZMBxCixs7?.Levels == null || nBZMBxCixs7.Levels.Count <= 0)
			{
				return;
			}
			{
				foreach (HtLevel level in nBZMBxCixs7.Levels)
				{
					Point val7 = Bv5MbVlo32e(new V3(x, num4 - 1800.0, level.ElevationMm));
					Point val8 = Bv5MbVlo32e(new V3(x, num5 + 1800.0, level.ElevationMm));
					bool flag2 = Math.Abs(level.ElevationMm - NXTMvYvlIR9) < 5.0;
					drawingContext_0.DrawLine((!flag2) ? eeJMBJJE52n : jqnMBEYsDEK, val7, val8);
					Point val9 = ((val8.X < val7.X) ? val7 : val8);
					FormattedText formattedText = Text(level.Name + " (" + level.Title + ")", 9.5, CSNMBvLIEHJ, flag2);
					drawingContext_0.DrawText(formattedText, new Point(val9.X + 6.0, val9.Y - formattedText.Height - 1.0));
					foreach (HtGridLine item4 in list)
					{
						Point val10 = Bv5MbVlo32e(new V3(x, item4.Start.Y, level.ElevationMm));
						drawingContext_0.DrawLine(TE0MB45v0y9, new Point(val10.X - 3.5, val10.Y), new Point(val10.X + 3.5, val10.Y));
						drawingContext_0.DrawLine(TE0MB45v0y9, new Point(val10.X, val10.Y - 3.5), new Point(val10.X, val10.Y + 3.5));
					}
				}
				return;
			}
		}
		double y2 = nIcMbvM8YUZ();
		List<HtGridLine> list2 = (from g in LE2Mv3RO5JU
			where Math.Abs(g.Start.X - g.End.X) < 10.0
			group g by Math.Round(g.Start.X, 0) into grp
			select grp.First() into g
			orderby g.Start.X
			select g).ToList();
		double num6 = ((list2.Count > 0) ? list2[0].Start.X : 0.0);
		double num7 = ((list2.Count <= 0) ? 33000.0 : list2[list2.Count - 1].Start.X);
		foreach (HtGridLine item5 in list2)
		{
			double x2 = item5.Start.X;
			Point val11 = Bv5MbVlo32e(new V3(x2, y2, z));
			Point val12 = Bv5MbVlo32e(new V3(x2, y2, z2));
			drawingContext_0.DrawLine(eeJMBJJE52n, val11, val12);
			Vector val13 = val12 - val11;
			if (val13.Length <= 2.0)
			{
				WakMbQiGq2Q(drawingContext_0, new Point(val11.X, val11.Y + 14.0), item5.Name);
				continue;
			}
			val13.Normalize();
			WakMbQiGq2Q(drawingContext_0, val11 - val13 * 14.0, item5.Name);
			WakMbQiGq2Q(drawingContext_0, val12 + val13 * 14.0, item5.Name);
		}
		if (nBZMBxCixs7?.Levels == null || nBZMBxCixs7.Levels.Count <= 0)
		{
			return;
		}
		foreach (HtLevel level2 in nBZMBxCixs7.Levels)
		{
			Point val14 = Bv5MbVlo32e(new V3(num6 - 1800.0, y2, level2.ElevationMm));
			Point val15 = Bv5MbVlo32e(new V3(num7 + 1800.0, y2, level2.ElevationMm));
			bool flag3 = Math.Abs(level2.ElevationMm - NXTMvYvlIR9) < 5.0;
			drawingContext_0.DrawLine(flag3 ? jqnMBEYsDEK : eeJMBJJE52n, val14, val15);
			Point val16 = ((val15.X < val14.X) ? val14 : val15);
			FormattedText formattedText2 = Text(level2.Name + " (" + level2.Title + ")", 9.5, CSNMBvLIEHJ, flag3);
			drawingContext_0.DrawText(formattedText2, new Point(val16.X + 6.0, val16.Y - formattedText2.Height - 1.0));
			foreach (HtGridLine item6 in list2)
			{
				Point val17 = Bv5MbVlo32e(new V3(item6.Start.X, y2, level2.ElevationMm));
				drawingContext_0.DrawLine(TE0MB45v0y9, new Point(val17.X - 3.5, val17.Y), new Point(val17.X + 3.5, val17.Y));
				drawingContext_0.DrawLine(TE0MB45v0y9, new Point(val17.X, val17.Y - 3.5), new Point(val17.X, val17.Y + 3.5));
			}
		}
	}

	private void UtdMbhfo6SY(DrawingContext drawingContext_0)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		if (nBZMBxCixs7?.ConstructionLines == null || nBZMBxCixs7.ConstructionLines.Count == 0)
		{
			return;
		}
		foreach (HtConstructionLine constructionLine in nBZMBxCixs7.ConstructionLines)
		{
			Pen pen = ((!string.Equals(frOMvFnXsap, constructionLine.Id, StringComparison.Ordinal)) ? j61MBoA4O9p : NRDMBkjiYIY);
			if (!string.Equals(constructionLine.Kind, "Circle", StringComparison.OrdinalIgnoreCase) || constructionLine.RadiusMm <= 1.0)
			{
				V3 v3_ = new V3(constructionLine.Start.X, constructionLine.Start.Y, constructionLine.Start.Z);
				V3 v3_2 = new V3(constructionLine.End.X, constructionLine.End.Y, constructionLine.End.Z);
				Point val = Bv5MbVlo32e(v3_);
				Point val2 = Bv5MbVlo32e(v3_2);
				drawingContext_0.DrawLine(pen, val, val2);
				drawingContext_0.DrawEllipse(null, pen, val, 3.0, 3.0);
				drawingContext_0.DrawEllipse(null, pen, val2, 3.0, 3.0);
				if (!string.IsNullOrWhiteSpace(constructionLine.Label))
				{
					Point val3 = new Point((val.X + val2.X) * 0.5, (val.Y + val2.Y) * 0.5);
					FormattedText formattedText = Text(constructionLine.Label, 9.0, cLYMBAB8Xah, bold: true);
					drawingContext_0.DrawText(formattedText, new Point(val3.X + 5.0, val3.Y - formattedText.Height - 2.0));
				}
				continue;
			}
			V3 v = new V3(constructionLine.Start.X, constructionLine.Start.Y, constructionLine.Start.Z);
			l8HMbwNmudD(constructionLine.Normal, out var v3_3, out var v3_4);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				for (int i = 0; i <= 64; i++)
				{
					double num = Math.PI * 2.0 * (double)i / 64.0;
					V3 v3_5 = v + v3_3 * (constructionLine.RadiusMm * Math.Cos(num)) + v3_4 * (constructionLine.RadiusMm * Math.Sin(num));
					Point val4 = Bv5MbVlo32e(v3_5);
					if (i != 0)
					{
						streamGeometryContext.LineTo(val4, isStroked: true, isSmoothJoin: false);
					}
					else
					{
						streamGeometryContext.BeginFigure(val4, isFilled: false, isClosed: true);
					}
				}
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(null, pen, streamGeometry);
			Point val5 = Bv5MbVlo32e(v);
			drawingContext_0.DrawLine(pen, new Point(val5.X - 5.0, val5.Y), new Point(val5.X + 5.0, val5.Y));
			drawingContext_0.DrawLine(pen, new Point(val5.X, val5.Y - 5.0), new Point(val5.X, val5.Y + 5.0));
			if (!string.IsNullOrWhiteSpace(constructionLine.Label))
			{
				Point val6 = Bv5MbVlo32e(v + v3_3 * constructionLine.RadiusMm);
				FormattedText formattedText2 = Text(constructionLine.Label, 9.0, cLYMBAB8Xah, bold: true);
				drawingContext_0.DrawText(formattedText2, new Point(val6.X + 4.0, val6.Y - formattedText2.Height - 2.0));
			}
		}
	}

	private void l8HMbwNmudD(HtPoint3 htPoint3_0, out V3 v3_6, out V3 v3_7)
	{
		V3 v = new V3(htPoint3_0.X, htPoint3_0.Y, htPoint3_0.Z);
		if (v.Length >= 0.0001)
		{
			v = v.Normalize();
		}
		else
		{
			V3 v2 = -CBDMDYYLubu();
			if (Math.Abs(v2.Z) <= 0.4)
			{
				v = ((!(Math.Abs(v2.Y) < Math.Abs(v2.X))) ? new V3(0.0, 1.0, 0.0) : V3.UnitX);
			}
			else
			{
				v = V3.UnitZ;
			}
		}
		V3 a = ((Math.Abs(v.Z) >= 0.9) ? V3.UnitX : V3.UnitZ);
		v3_6 = V3.Cross(a, v).Normalize();
		if (v3_6.Length < 0.5)
		{
			v3_6 = V3.UnitX;
		}
		v3_7 = V3.Cross(v, v3_6).Normalize();
	}

	private static void WakMbQiGq2Q(DrawingContext drawingContext_0, Point point_3, object object_1)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		drawingContext_0.DrawEllipse(H7CMBb4HDDC, VpaMBDoxxDl, point_3, 11.0, 11.0);
		FormattedText formattedText = Text(object_1, 10.5, CSNMBvLIEHJ);
		drawingContext_0.DrawText(formattedText, new Point(point_3.X - formattedText.Width / 2.0, point_3.Y - formattedText.Height / 2.0));
	}

	private void jqmMb66flnf(DrawingContext drawingContext_0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		aIAMDd3XOdt(out var v3_, out var v3_2);
		Point point_ = new Point(36.0, ActualHeight - 36.0);
		GMIMbrmTG9G(drawingContext_0, point_, v3_, v3_2, V3.UnitX, "X", w0xMBWp3Sf4);
		GMIMbrmTG9G(drawingContext_0, point_, v3_, v3_2, new V3(0.0, 1.0, 0.0), "Y", QcFMB8q4OXv);
		GMIMbrmTG9G(drawingContext_0, point_, v3_, v3_2, V3.UnitZ, "Z", jgJMB585EOy);
	}

	private static void GMIMbrmTG9G(DrawingContext drawingContext_0, Point point_3, V3 v3_6, V3 v3_7, V3 v3_8, object object_1, Pen pen_23)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		Point point = new Point(point_3.X + V3.Dot(v3_8, v3_6) * 24.0, point_3.Y - V3.Dot(v3_8, v3_7) * 24.0);
		drawingContext_0.DrawLine(pen_23, point_3, point);
		FormattedText formattedText = Text(object_1, 10.0, pen_23.Brush);
		drawingContext_0.DrawText(formattedText, new Point(point.X - formattedText.Width / 2.0 + (point.X - point_3.X) * 0.25, point.Y - formattedText.Height / 2.0 + (point.Y - point_3.Y) * 0.25));
	}

	private static FormattedText Text(object value, double size, Brush brush, bool bold = false)
	{
		return new FormattedText((string)(value ?? string.Empty), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, bold ? YVfMBPNWZpw : AuuMBZOYCY2, size, brush);
	}

	private static Pen xSNMbXSdR9H(Freezable freezable_0)
	{
		freezable_0.Freeze();
		return (Pen)(object)freezable_0;
	}

	private static Brush VBPMb0RoLvR(Color color_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	public void x3OMb2AnrTU(IEnumerable<string> ienumerable_0)
	{
		foreach (string item in ienumerable_0)
		{
			trnMvuiRfHm.Add(item);
		}
		powMvTwXvyr.ExceptWith(trnMvuiRfHm);
		WWsMDKZoviY(nBZMBxCixs7, bool_16: false);
		ESJMvipyZUS?.Invoke(powMvTwXvyr.ToList());
	}

	public void DuTMbfgCk95(IEnumerable<string> ienumerable_0)
	{
		HashSet<string> hashSet = new HashSet<string>(ienumerable_0, StringComparer.Ordinal);
		if (nBZMBxCixs7 == null || hashSet.Count == 0)
		{
			return;
		}
		trnMvuiRfHm.Clear();
		foreach (HtPart part in nBZMBxCixs7.Parts)
		{
			if (!hashSet.Contains(part.Id))
			{
				trnMvuiRfHm.Add(part.Id);
			}
		}
		WWsMDKZoviY(nBZMBxCixs7, bool_16: false);
		LcGMD4eD3U9();
	}

	public void zpjMbIjXmCD()
	{
		if (trnMvuiRfHm.Count != 0)
		{
			trnMvuiRfHm.Clear();
			WWsMDKZoviY(nBZMBxCixs7, bool_16: false);
		}
	}

	private void S0HMbyxf0gS(DrawingContext drawingContext_0)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (xvFgdBJoUFM5LOYxIeuu item in lKXMvNZRMKa)
		{
			if (num++ <= 900)
			{
				HtPart part = item.Part;
				V3 v3_ = new V3((part.Start.X + part.End.X) * 0.5, (part.Start.Y + part.End.Y) * 0.5, (part.Start.Z + part.End.Z) * 0.5);
				Point val = Bv5MbVlo32e(v3_);
				if (!(val.X < 0.0) && !(val.Y < 0.0) && !(val.X > ActualWidth) && !(val.Y > ActualHeight))
				{
					bool flag = powMvTwXvyr.Contains(part.Id);
					FormattedText formattedText = Text(part.Mark, 9.5, flag ? hr3MB0AMNpo : nTSMBQ8wkgX, flag);
					Rect rectangle = new Rect(val.X - formattedText.Width / 2.0 - 3.0, val.Y - formattedText.Height / 2.0 - 1.0, formattedText.Width + 6.0, formattedText.Height + 2.0);
					drawingContext_0.DrawRoundedRectangle(bHmMBY5wh3s, null, rectangle, 3.0, 3.0);
					drawingContext_0.DrawText(formattedText, new Point(rectangle.X + 3.0, rectangle.Y + 1.0));
				}
				continue;
			}
			break;
		}
	}

	public HtPoint3 HCnMbSovo6h()
	{
		V3 v = -CBDMDYYLubu();
		if (Math.Abs(v.Z) <= 0.35)
		{
			if (Math.Abs(v.Y) < Math.Abs(v.X))
			{
				return new HtPoint3(1.0, 0.0, 0.0);
			}
			return new HtPoint3(0.0, 1.0, 0.0);
		}
		return new HtPoint3(0.0, 0.0, 1.0);
	}

	public void z5XMbWTh0Th(Action<string> action_7)
	{
		v8EMvKQ7qIR = null;
		RMKMvE1aU73 = null;
		hDiMvo1N0pE = null;
		p49MvkvHF0M = null;
		KlTMvdG9Rlk = null;
		KLZMvAVGPeb = action_7;
		Cursor = Cursors.Hand;
		wclMB9wvEYQ?.Invoke("Xoá Đường tham chiếu vẽ tạm: Click trực tiếp vào đường / vòng tròn nét đứt Cyan để xoá · Esc / Chuột phải: Hoàn tất");
		Focus();
		P9GMvmHScY2.InvalidateVisual();
	}

	public void By0Mb8uWkHv(double double_12, Action<HtPoint3, HtPoint3, HtPoint3> action_7)
	{
		string text = ((double_12 <= 0.5) ? "Đường TC Song song (Qua điểm): Bước 1 — Click vào Đường chuẩn (Trục lưới, Cao trình, Thanh thép hoặc Đường TC)" : string.Format(CultureInfo.InvariantCulture, "Đường TC Song song (Offset {0:0} mm): Bước 1 — Click vào Đường chuẩn (Trục lưới, Cao trình, Thanh thép hoặc Đường TC)", double_12));
		string string_ = ((double_12 <= 0.5) ? "Đường TC Song song (Qua điểm): Bước 2 — Click điểm đích mà đường song song đi qua" : string.Format(CultureInfo.InvariantCulture, "Đường TC Song song (Offset {0:0} mm): Bước 2 — Click chọn phía cần tạo đường song song", double_12));
		KlTMvdG9Rlk = null;
		p49MvkvHF0M = null;
		KLZMvAVGPeb = null;
		HtPoint3 fyMJkjafLTi = new HtPoint3(0.0, 0.0, 0.0);
		HtPoint3 narJkNHiXfY = new HtPoint3(0.0, 0.0, 0.0);
		v8EMvKQ7qIR = new oMHN8bJ44wmEZGq4jpdk(text, string_, (V3 p1, V3 p2) =>
		{
			if (fyMJkjafLTi.DistanceTo(narJkNHiXfY) > 1.0)
			{
				action_7(fyMJkjafLTi, narJkNHiXfY, new HtPoint3(p2.X, p2.Y, p2.Z));
			}
		}, bool_1: false)
		{
			OnFirstPointAccepted = (V3 pt1) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				Point point_ = Bv5MbVlo32e(pt1);
				if (!Ra3MbdxbMEx(point_, 28.0, out var v3_, out var v3_2))
				{
					v3_ = pt1;
					v3_2 = pt1 + new V3(1000.0, 0.0, 0.0);
				}
				fyMJkjafLTi = new HtPoint3(v3_.X, v3_.Y, v3_.Z);
				narJkNHiXfY = new HtPoint3(v3_2.X, v3_2.Y, v3_2.Z);
			}
		};
		RMKMvE1aU73 = null;
		hDiMvo1N0pE = null;
		Cursor = Cursors.Cross;
		wclMB9wvEYQ?.Invoke(text);
		Focus();
		P9GMvmHScY2.InvalidateVisual();
	}

	public void zMlMb55XUkB(string string_7, Action<List<string>> action_7)
	{
		v8EMvKQ7qIR = null;
		RMKMvE1aU73 = null;
		hDiMvo1N0pE = null;
		p49MvkvHF0M = null;
		KLZMvAVGPeb = null;
		DGoMvpUPxmu = string_7 ?? "Liên kết";
		KlTMvdG9Rlk = action_7;
		Cursor = Cursors.Hand;
		wclMB9wvEYQ?.Invoke("MA Sao chép [" + DGoMvpUPxmu + "]: Click hoặc quét chọn các liên kết đích trên 3D · Esc / Chuột phải để hoàn tất");
		Focus();
		P9GMvmHScY2.InvalidateVisual();
	}

	public void j6CMbux9rRu(string string_7, string string_8, bool bool_16, Action<string, string?> done)
	{
		v8EMvKQ7qIR = null;
		RMKMvE1aU73 = null;
		hDiMvo1N0pE = null;
		KlTMvdG9Rlk = null;
		KLZMvAVGPeb = null;
		p49MvkvHF0M = new Bcx3WVJ4d2YmB8bif2ZK(string_7, string_8, bool_16, done);
		Cursor = Cursors.Hand;
		wclMB9wvEYQ?.Invoke(string_7);
		Focus();
		P9GMvmHScY2.InvalidateVisual();
	}

	public void dvoMb1VOdTH(string string_7, Action<V3> action_7)
	{
		KlTMvdG9Rlk = null;
		p49MvkvHF0M = null;
		KLZMvAVGPeb = null;
		v8EMvKQ7qIR = new oMHN8bJ44wmEZGq4jpdk(string_7, string.Empty, (V3 a, V3 _) =>
		{
			action_7(a);
		}, bool_1: true);
		RMKMvE1aU73 = null;
		hDiMvo1N0pE = null;
		Cursor = Cursors.Cross;
		wclMB9wvEYQ?.Invoke(string_7);
		Focus();
		P9GMvmHScY2.InvalidateVisual();
	}

	public void QYeMb7WvRTT(string string_7, string string_8, Action<V3, V3> action_7)
	{
		KlTMvdG9Rlk = null;
		p49MvkvHF0M = null;
		KLZMvAVGPeb = null;
		v8EMvKQ7qIR = new oMHN8bJ44wmEZGq4jpdk(string_7, string_8, action_7, bool_1: false);
		RMKMvE1aU73 = null;
		hDiMvo1N0pE = null;
		Cursor = Cursors.Cross;
		wclMB9wvEYQ?.Invoke(string_7);
		Focus();
		P9GMvmHScY2.InvalidateVisual();
	}

	public bool BPDMbOF4ofh(V3 v3_6, bool bool_16)
	{
		if (v8EMvKQ7qIR == null)
		{
			return false;
		}
		if (!bool_16 || !RMKMvE1aU73.HasValue)
		{
			hJ7Mv4o5hbh = v3_6;
		}
		else
		{
			hJ7Mv4o5hbh = RMKMvE1aU73.Value + v3_6;
		}
		Ik6MboTraJM();
		return true;
	}

	public bool RaUMbqhM2Tp(double double_12)
	{
		if (v8EMvKQ7qIR == null || !RMKMvE1aU73.HasValue || !(Math.Abs(double_12) >= 0.001))
		{
			return false;
		}
		V3 value = RMKMvE1aU73.Value;
		V3 v = hJ7Mv4o5hbh - value;
		v = ((v.Length < 0.001) ? V3.UnitX : v.Normalize());
		hJ7Mv4o5hbh = value + v * double_12;
		Ik6MboTraJM();
		return true;
	}

	public void P3TMbg66AFm()
	{
		if (v8EMvKQ7qIR != null || p49MvkvHF0M != null || KlTMvdG9Rlk != null || KLZMvAVGPeb != null)
		{
			v8EMvKQ7qIR = null;
			RMKMvE1aU73 = null;
			hDiMvo1N0pE = null;
			p49MvkvHF0M = null;
			KlTMvdG9Rlk = null;
			KLZMvAVGPeb = null;
			frOMvFnXsap = null;
			DGoMvpUPxmu = string.Empty;
			Cursor = null;
			wclMB9wvEYQ?.Invoke(string.Empty);
			P9GMvmHScY2.InvalidateVisual();
		}
	}

	private void hXxMbai8iV6(Point point_3)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		string text = TlUMbKQq6Cc(point_3)?.Id;
		if (!(text == frOMvFnXsap))
		{
			frOMvFnXsap = text;
			Cursor = ((text == null) ? Cursors.Arrow : Cursors.Hand);
			P9GMvmHScY2.InvalidateVisual();
		}
	}

	private HtConstructionLine? TlUMbKQq6Cc(Point point_3)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		if (nBZMBxCixs7?.ConstructionLines == null || nBZMBxCixs7.ConstructionLines.Count == 0)
		{
			return null;
		}
		HtConstructionLine result = null;
		double num = 14.0;
		foreach (HtConstructionLine constructionLine in nBZMBxCixs7.ConstructionLines)
		{
			double double_;
			if (!string.Equals(constructionLine.Kind, "Circle", StringComparison.OrdinalIgnoreCase) || constructionLine.RadiusMm <= 1.0)
			{
				Point point_4 = Bv5MbVlo32e(new V3(constructionLine.Start.X, constructionLine.Start.Y, constructionLine.Start.Z));
				Point point_5 = Bv5MbVlo32e(new V3(constructionLine.End.X, constructionLine.End.Y, constructionLine.End.Z));
				double num2 = zV5MbpsbJUo(point_3, point_4, point_5, out double_);
				if (num2 < num)
				{
					num = num2;
					result = constructionLine;
				}
				continue;
			}
			V3 v = new V3(constructionLine.Start.X, constructionLine.Start.Y, constructionLine.Start.Z);
			Point val = Bv5MbVlo32e(v);
			Vector val2 = val - point_3;
			if (val2.Length >= num)
			{
				l8HMbwNmudD(constructionLine.Normal, out var v3_, out var v3_2);
				for (int i = 0; i < 48; i++)
				{
					double num3 = Math.PI * 2.0 * (double)i / 48.0;
					double num4 = Math.PI * 2.0 * (double)(i + 1) / 48.0;
					Point point_6 = Bv5MbVlo32e(v + v3_ * (constructionLine.RadiusMm * Math.Cos(num3)) + v3_2 * (constructionLine.RadiusMm * Math.Sin(num3)));
					Point point_7 = Bv5MbVlo32e(v + v3_ * (constructionLine.RadiusMm * Math.Cos(num4)) + v3_2 * (constructionLine.RadiusMm * Math.Sin(num4)));
					double num5 = zV5MbpsbJUo(point_3, point_6, point_7, out double_);
					if (num5 < num)
					{
						num = num5;
						result = constructionLine;
					}
				}
			}
			else
			{
				val2 = val - point_3;
				num = val2.Length;
				result = constructionLine;
			}
		}
		return result;
	}

	private string? i3fMbE0K6A5(Point point_3)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		string text = glSMbjrrrrs(point_3);
		if (string.IsNullOrEmpty(text) || nBZMBxCixs7 == null)
		{
			return null;
		}
		HtPart p = nBZMBxCixs7.FindPart(text);
		if (p != null)
		{
			if (p.Kind != HtPartKind.Column && p.Kind != HtPartKind.Beam)
			{
				HtConnectionComponent htConnectionComponent = nBZMBxCixs7.Components.FirstOrDefault((HtConnectionComponent c) => c.PartIds.Contains(p.Id));
				if (htConnectionComponent == null || string.IsNullOrEmpty(htConnectionComponent.PrimaryPartId))
				{
					return p.Id;
				}
				return htConnectionComponent.PrimaryPartId;
			}
			return p.Id;
		}
		return null;
	}

	private void rJRMb42xp66(string string_7)
	{
		if (p49MvkvHF0M == null)
		{
			return;
		}
		if (!p49MvkvHF0M.SinglePartOnly)
		{
			if (string.IsNullOrEmpty(p49MvkvHF0M.PrimaryPartId))
			{
				p49MvkvHF0M.PrimaryPartId = string_7;
				k4dMDEoFeLs(new string[1] { string_7 });
				wclMB9wvEYQ?.Invoke(p49MvkvHF0M.SecondPrompt);
				P9GMvmHScY2.InvalidateVisual();
			}
			else
			{
				Bcx3WVJ4d2YmB8bif2ZK? bcx3WVJ4d2YmB8bif2ZK = p49MvkvHF0M;
				string primaryPartId = bcx3WVJ4d2YmB8bif2ZK.PrimaryPartId;
				string arg = ((!string.Equals(primaryPartId, string_7, StringComparison.Ordinal)) ? string_7 : null);
				P3TMbg66AFm();
				bcx3WVJ4d2YmB8bif2ZK.Done(primaryPartId, arg);
			}
		}
		else
		{
			Bcx3WVJ4d2YmB8bif2ZK? bcx3WVJ4d2YmB8bif2ZK2 = p49MvkvHF0M;
			P3TMbg66AFm();
			bcx3WVJ4d2YmB8bif2ZK2.Done(string_7, null);
		}
	}

	private void Ik6MboTraJM()
	{
		if (v8EMvKQ7qIR == null)
		{
			return;
		}
		if (!v8EMvKQ7qIR.SinglePoint)
		{
			if (RMKMvE1aU73.HasValue)
			{
				oMHN8bJ44wmEZGq4jpdk? oMHN8bJ44wmEZGq4jpdk2 = v8EMvKQ7qIR;
				V3 value = RMKMvE1aU73.Value;
				V3 arg = hJ7Mv4o5hbh;
				P3TMbg66AFm();
				oMHN8bJ44wmEZGq4jpdk2.Done(value, arg);
			}
			else
			{
				RMKMvE1aU73 = hJ7Mv4o5hbh;
				v8EMvKQ7qIR.OnFirstPointAccepted?.Invoke(hJ7Mv4o5hbh);
				wclMB9wvEYQ?.Invoke(v8EMvKQ7qIR.SecondPrompt);
				P9GMvmHScY2.InvalidateVisual();
			}
		}
		else
		{
			oMHN8bJ44wmEZGq4jpdk? oMHN8bJ44wmEZGq4jpdk3 = v8EMvKQ7qIR;
			V3 v = hJ7Mv4o5hbh;
			P3TMbg66AFm();
			oMHN8bJ44wmEZGq4jpdk3.Done(v, v);
		}
	}

	private void T4mMbkieRe2(Point point_3)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = OrthoMode || (Keyboard.Modifiers & (ModifierKeys)4) > 0;
		hDiMvo1N0pE = Dy4MbtgUWOw(point_3);
		if (hDiMvo1N0pE != null)
		{
			hJ7Mv4o5hbh = hDiMvo1N0pE.Point;
			if (flag && RMKMvE1aU73.HasValue && hDiMvo1N0pE.Kind == SnapKind.OnMember)
			{
				hJ7Mv4o5hbh = yPAMbAF0IWc(RMKMvE1aU73.Value, hJ7Mv4o5hbh);
			}
		}
		else
		{
			V3 v = nuxMbFA26hR(point_3);
			hJ7Mv4o5hbh = ((flag && RMKMvE1aU73.HasValue) ? yPAMbAF0IWc(RMKMvE1aU73.Value, v) : v);
		}
		P9GMvmHScY2.InvalidateVisual();
	}

	private V3 yPAMbAF0IWc(V3 v3_6, V3 v3_7)
	{
		V3 v = v3_7 - v3_6;
		double num = Math.Abs(v.X);
		double num2 = Math.Abs(v.Y);
		double num3 = Math.Abs(v.Z);
		if (num < num2 || !(num >= num3))
		{
			if (num2 < num || !(num2 >= num3))
			{
				return new V3(v3_6.X, v3_6.Y, Math.Round(v3_7.Z / 10.0) * 10.0);
			}
			return new V3(v3_6.X, Math.Round(v3_7.Y / 10.0) * 10.0, v3_6.Z);
		}
		return new V3(Math.Round(v3_7.X / 10.0) * 10.0, v3_6.Y, v3_6.Z);
	}

	private V3 nuxMbFA26hR(Point point_3)
	{
		aIAMDd3XOdt(out var v3_, out var v3_2);
		double mmPerPixel = MmPerPixel;
		V3 v = OTuMvZZinR5 + v3_ * ((point_3.X - ActualWidth * 0.5) * mmPerPixel) - v3_2 * ((point_3.Y - ActualHeight * 0.5) * mmPerPixel);
		V3 v2 = -CBDMDYYLubu();
		if (RMKMvE1aU73.HasValue)
		{
			double num = V3.Dot(RMKMvE1aU73.Value - v, v2);
			return v + v2 * num;
		}
		if (!(Math.Abs(v2.Z) > 0.25))
		{
			if (!(Math.Abs(v2.Y) < Math.Abs(v2.X)) && Math.Abs(v2.Y) > 0.2)
			{
				double num2 = (nIcMbvM8YUZ() - v.Y) / v2.Y;
				return v + v2 * num2;
			}
			if (!(Math.Abs(v2.X) > 0.2))
			{
				return v;
			}
			double num3 = (oHNMbBZAhbY() - v.X) / v2.X;
			return v + v2 * num3;
		}
		double num4 = (NXTMvYvlIR9 - v.Z) / v2.Z;
		return v + v2 * num4;
	}

	private List<OXQNu7J47n7qMRI0UHTG> HEwMbYwomfv()
	{
		List<OXQNu7J47n7qMRI0UHTG> list = new List<OXQNu7J47n7qMRI0UHTG>(128);
		if (nBZMBxCixs7?.ConstructionLines != null)
		{
			foreach (HtConstructionLine constructionLine in nBZMBxCixs7.ConstructionLines)
			{
				if (string.Equals(constructionLine.Kind, "Line", StringComparison.OrdinalIgnoreCase))
				{
					list.Add(new OXQNu7J47n7qMRI0UHTG(new V3(constructionLine.Start.X, constructionLine.Start.Y, constructionLine.Start.Z), new V3(constructionLine.End.X, constructionLine.End.Y, constructionLine.End.Z), bool_1: true));
				}
			}
		}
		foreach (xvFgdBJoUFM5LOYxIeuu item in lKXMvNZRMKa)
		{
			if (item.Part.Kind != HtPartKind.BoltGroup && !string.Equals(item.Part.Role, "Weld", StringComparison.OrdinalIgnoreCase))
			{
				list.Add(new OXQNu7J47n7qMRI0UHTG(new V3(item.Part.Start.X, item.Part.Start.Y, item.Part.Start.Z), new V3(item.Part.End.X, item.Part.End.Y, item.Part.End.Z), bool_1: false));
			}
		}
		if (!(Math.Abs(Gn1MvRVQdct) < 15.0))
		{
			double num = ((kBxMBmyuEZC != null && string.Equals(kBxMBmyuEZC.SliceMode, "PlanLevel", StringComparison.OrdinalIgnoreCase)) ? kBxMBmyuEZC.SliceCoordMm : 0.0);
			foreach (HtGridLine item2 in LE2Mv3RO5JU)
			{
				list.Add(new OXQNu7J47n7qMRI0UHTG(new V3(item2.Start.X, item2.Start.Y, num), new V3(item2.End.X, item2.End.Y, num), bool_1: false));
				if (Math.Abs(NXTMvYvlIR9 - num) > 5.0)
				{
					list.Add(new OXQNu7J47n7qMRI0UHTG(new V3(item2.Start.X, item2.Start.Y, NXTMvYvlIR9), new V3(item2.End.X, item2.End.Y, NXTMvYvlIR9), bool_1: false));
				}
			}
		}
		if (Math.Abs(Gn1MvRVQdct) < 42.0)
		{
			V3 v = -CBDMDYYLubu();
			bool flag = Math.Abs(v.Y) >= Math.Abs(v.X);
			double num2 = 0.0;
			double num3 = 8500.0;
			if (nBZMBxCixs7?.Levels != null && nBZMBxCixs7.Levels.Count > 0)
			{
				num2 = Math.Min(0.0, nBZMBxCixs7.Levels.Min((HtLevel l) => l.ElevationMm));
				num3 = Math.Max(8000.0, nBZMBxCixs7.Levels.Max((HtLevel l) => l.ElevationMm));
			}
			double z = num2 - 1200.0;
			double z2 = num3 + 1400.0;
			if (!flag)
			{
				double x = oHNMbBZAhbY();
				List<HtGridLine> list2 = (from g in LE2Mv3RO5JU
					where Math.Abs(g.Start.Y - g.End.Y) < 10.0
					group g by Math.Round(g.Start.Y, 0) into grp
					select grp.First() into g
					orderby g.Start.Y
					select g).ToList();
				double num4 = ((list2.Count <= 0) ? 0.0 : list2[0].Start.Y);
				double num5 = ((list2.Count <= 0) ? 34000.0 : list2[list2.Count - 1].Start.Y);
				foreach (HtGridLine item3 in list2)
				{
					list.Add(new OXQNu7J47n7qMRI0UHTG(new V3(x, item3.Start.Y, z), new V3(x, item3.Start.Y, z2), bool_1: false));
				}
				if (nBZMBxCixs7?.Levels != null)
				{
					foreach (HtLevel level in nBZMBxCixs7.Levels)
					{
						list.Add(new OXQNu7J47n7qMRI0UHTG(new V3(x, num4 - 1800.0, level.ElevationMm), new V3(x, num5 + 1800.0, level.ElevationMm), bool_1: false));
					}
				}
			}
			else
			{
				double y = nIcMbvM8YUZ();
				List<HtGridLine> list3 = (from g in LE2Mv3RO5JU
					where Math.Abs(g.Start.X - g.End.X) < 10.0
					group g by Math.Round(g.Start.X, 0) into grp
					select grp.First() into g
					orderby g.Start.X
					select g).ToList();
				double num6 = ((list3.Count <= 0) ? 0.0 : list3[0].Start.X);
				double num7 = ((list3.Count <= 0) ? 33000.0 : list3[list3.Count - 1].Start.X);
				foreach (HtGridLine item4 in list3)
				{
					list.Add(new OXQNu7J47n7qMRI0UHTG(new V3(item4.Start.X, y, z), new V3(item4.Start.X, y, z2), bool_1: false));
				}
				if (nBZMBxCixs7?.Levels != null)
				{
					foreach (HtLevel level2 in nBZMBxCixs7.Levels)
					{
						list.Add(new OXQNu7J47n7qMRI0UHTG(new V3(num6 - 1800.0, y, level2.ElevationMm), new V3(num7 + 1800.0, y, level2.ElevationMm), bool_1: false));
					}
				}
			}
		}
		return list;
	}

	private bool Ra3MbdxbMEx(Point point_3, double double_12, out V3 v3_6, out V3 v3_7)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		v3_6 = V3.Zero;
		v3_7 = V3.Zero;
		double num = double_12;
		bool result = false;
		foreach (OXQNu7J47n7qMRI0UHTG item in HEwMbYwomfv())
		{
			Point point_4 = Bv5MbVlo32e(item.A);
			Point point_5 = Bv5MbVlo32e(item.B);
			double num2 = zV5MbpsbJUo(point_3, point_4, point_5, out var _);
			if (item.IsConstruction)
			{
				num2 -= 1.5;
			}
			if (num2 < num)
			{
				num = num2;
				v3_6 = item.A;
				v3_7 = item.B;
				result = true;
			}
		}
		return result;
	}

	private static double zV5MbpsbJUo(Point point_3, Point point_4, Point point_5, out double double_12)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		Vector val = point_5 - point_4;
		double lengthSquared = val.LengthSquared;
		Vector val3;
		if (lengthSquared >= 1E-06)
		{
			double_12 = Math.Max(0.0, Math.Min(1.0, ((point_3.X - point_4.X) * val.X + (point_3.Y - point_4.Y) * val.Y) / lengthSquared));
			Point val2 = new Point(point_4.X + val.X * double_12, point_4.Y + val.Y * double_12);
			val3 = point_3 - val2;
			return val3.Length;
		}
		double_12 = 0.0;
		val3 = point_3 - point_4;
		return val3.Length;
	}

	private DRHxISJ4a7xkk0jTQhLt? Dy4MbtgUWOw(Point point_3)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_0868: Unknown result type (might be due to invalid IL or missing references)
		//IL_0872: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_087a: Unknown result type (might be due to invalid IL or missing references)
		//IL_087f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09da: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		DRHxISJ4a7xkk0jTQhLt FyFJkDDtJ0w = null;
		double l0CJkJeZ4u0 = 16.0;
		foreach (xvFgdBJoUFM5LOYxIeuu item in lKXMvNZRMKa)
		{
			if (item.Part.Kind != HtPartKind.BoltGroup)
			{
				if (string.Equals(item.Part.Role, "Weld", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				V3 v = new V3(item.Part.Start.X, item.Part.Start.Y, item.Part.Start.Z);
				V3 v2 = new V3(item.Part.End.X, item.Part.End.Y, item.Part.End.Z);
				if (SnapEnd)
				{
					BhrMvC7apym(v, SnapKind.End);
					BhrMvC7apym(v2, SnapKind.End);
					if (item.Part.Kind == HtPartKind.Plate && AC2MvJDiXIQ < 12000.0)
					{
						foreach (SolidFace face in item.Brep.Faces)
						{
							foreach (V3 vertex in face.Vertices)
							{
								BhrMvC7apym(vertex, SnapKind.End, 0.8);
							}
						}
					}
				}
				if (SnapMid)
				{
					BhrMvC7apym((v + v2) * 0.5, SnapKind.Middle);
				}
			}
			else if (SnapCenter)
			{
				V3 v3_ = (item.Min + item.Max) * 0.5;
				BhrMvC7apym(v3_, SnapKind.Center, 0.2);
			}
		}
		if (nBZMBxCixs7?.ConstructionLines != null)
		{
			foreach (HtConstructionLine constructionLine in nBZMBxCixs7.ConstructionLines)
			{
				V3 v3 = new V3(constructionLine.Start.X, constructionLine.Start.Y, constructionLine.Start.Z);
				V3 v4 = new V3(constructionLine.End.X, constructionLine.End.Y, constructionLine.End.Z);
				if (!string.Equals(constructionLine.Kind, "Circle", StringComparison.OrdinalIgnoreCase))
				{
					if (SnapEnd)
					{
						BhrMvC7apym(v3, SnapKind.End, -0.3);
						BhrMvC7apym(v4, SnapKind.End, -0.3);
					}
					if (SnapMid)
					{
						BhrMvC7apym((v3 + v4) * 0.5, SnapKind.Middle, -0.3);
					}
					continue;
				}
				if (SnapCenter)
				{
					BhrMvC7apym(v3, SnapKind.Center, -0.5);
				}
				if (SnapEnd && constructionLine.RadiusMm > 1.0)
				{
					l8HMbwNmudD(constructionLine.Normal, out var v3_2, out var v3_3);
					BhrMvC7apym(v3 + v3_2 * constructionLine.RadiusMm, SnapKind.End, 0.4);
					BhrMvC7apym(v3 - v3_2 * constructionLine.RadiusMm, SnapKind.End, 0.4);
					BhrMvC7apym(v3 + v3_3 * constructionLine.RadiusMm, SnapKind.End, 0.4);
					BhrMvC7apym(v3 - v3_3 * constructionLine.RadiusMm, SnapKind.End, 0.4);
				}
			}
		}
		if (SnapCenter && nBZMBxCixs7?.Components != null)
		{
			foreach (HtConnectionComponent component in nBZMBxCixs7.Components)
			{
				BhrMvC7apym(new V3(component.Origin.X, component.Origin.Y, component.Origin.Z), SnapKind.Center, 0.5);
			}
		}
		if (SnapGrid)
		{
			V3 v5 = -CBDMDYYLubu();
			bool flag = Math.Abs(Gn1MvRVQdct) < 25.0;
			bool flag2 = Math.Abs(v5.Y) >= Math.Abs(v5.X);
			double num = nIcMbvM8YUZ();
			double num2 = oHNMbBZAhbY();
			for (int i = 0; i < LE2Mv3RO5JU.Count; i++)
			{
				for (int j = i + 1; j < LE2Mv3RO5JU.Count; j++)
				{
					if (!jKjMvVIo4Qr(LE2Mv3RO5JU[i], LE2Mv3RO5JU[j], out var v3_4))
					{
						continue;
					}
					double num3 = 0.0;
					if (flag)
					{
						num3 = (((flag2 ? Math.Abs(v3_4.Y - num) : Math.Abs(v3_4.X - num2)) >= 50.0) ? 3.5 : (-0.8));
					}
					BhrMvC7apym(new V3(v3_4.X, v3_4.Y, NXTMvYvlIR9), SnapKind.Grid, num3);
					if (!(Math.Abs(NXTMvYvlIR9) <= 1.0))
					{
						BhrMvC7apym(new V3(v3_4.X, v3_4.Y, 0.0), SnapKind.Grid, num3 + 0.4);
					}
					if (nBZMBxCixs7?.Levels == null)
					{
						continue;
					}
					foreach (HtLevel level in nBZMBxCixs7.Levels)
					{
						if (!(Math.Abs(level.ElevationMm - NXTMvYvlIR9) <= 1.0) && !(Math.Abs(level.ElevationMm) <= 1.0))
						{
							BhrMvC7apym(new V3(v3_4.X, v3_4.Y, level.ElevationMm), SnapKind.Grid, num3 + 0.5);
						}
					}
				}
			}
		}
		if (SnapIntersection || SnapPerpendicular || SnapNearest || (v8EMvKQ7qIR != null && v8EMvKQ7qIR.SinglePoint))
		{
			List<OXQNu7J47n7qMRI0UHTG> list = HEwMbYwomfv();
			List<(OXQNu7J47n7qMRI0UHTG, Point, Point)> list2 = new List<(OXQNu7J47n7qMRI0UHTG, Point, Point)>(24);
			foreach (OXQNu7J47n7qMRI0UHTG item2 in list)
			{
				Point val = Bv5MbVlo32e(item2.A);
				Point val2 = Bv5MbVlo32e(item2.B);
				if (zV5MbpsbJUo(point_3, val, val2, out var double_) <= 20.0)
				{
					list2.Add((item2, val, val2));
					if (SnapNearest)
					{
						V3 v3_5 = item2.A + (item2.B - item2.A) * double_;
						BhrMvC7apym(v3_5, SnapKind.OnMember, (!item2.IsConstruction) ? 0.0 : (-0.5));
					}
				}
				if (!SnapPerpendicular || !RMKMvE1aU73.HasValue)
				{
					continue;
				}
				V3 value = RMKMvE1aU73.Value;
				V3 v6 = item2.B - item2.A;
				double num4 = V3.Dot(v6, v6);
				if (!(num4 > 100.0))
				{
					continue;
				}
				double num5 = V3.Dot(value - item2.A, v6) / num4;
				if (num5 >= -0.15 && num5 <= 1.15)
				{
					V3 v7 = item2.A + v6 * num5;
					if ((v7 - value).Length > 10.0)
					{
						BhrMvC7apym(v7, SnapKind.Perpendicular, (!item2.IsConstruction) ? 0.0 : (-0.4));
					}
				}
			}
			if (SnapIntersection && list2.Count >= 2)
			{
				for (int k = 0; k < list2.Count; k++)
				{
					for (int l = k + 1; l < list2.Count; l++)
					{
						if (pXcMbzPDOPL(list2[k].Item2, list2[k].Item3, list2[l].Item2, list2[l].Item3, out var double_2, out var double_3))
						{
							V3 v8 = list2[k].Item1.A + (list2[k].Item1.B - list2[k].Item1.A) * double_2;
							V3 v9 = list2[l].Item1.A + (list2[l].Item1.B - list2[l].Item1.A) * double_3;
							V3 v3_6;
							if (list2[k].Item1.IsConstruction)
							{
								v3_6 = v8;
							}
							else
							{
								v3_6 = ((!list2[l].Item1.IsConstruction) ? ((v8 + v9) * 0.5) : v9);
							}
							double double_4 = ((list2[k].Item1.IsConstruction || list2[l].Item1.IsConstruction) ? (-0.8) : 0.0);
							BhrMvC7apym(v3_6, SnapKind.Intersection, double_4);
						}
					}
				}
			}
		}
		return FyFJkDDtJ0w;
		void BhrMvC7apym(V3 v10, SnapKind snapKind_0, double num7 = 0.0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			Vector val3 = Bv5MbVlo32e(v10) - point_3;
			double num6 = val3.Length + num7;
			if (snapKind_0 != SnapKind.Middle)
			{
				if (snapKind_0 != SnapKind.Grid)
				{
					if (snapKind_0 != SnapKind.Intersection)
					{
						if (snapKind_0 != SnapKind.Perpendicular)
						{
							if (snapKind_0 != SnapKind.Center)
							{
								if (snapKind_0 == SnapKind.OnMember)
								{
									num6 += 3.8;
								}
							}
							else
							{
								num6 += 1.4;
							}
						}
						else
						{
							num6 += 2.0;
						}
					}
					else
					{
						num6 += 1.2;
					}
				}
				else
				{
					num6 += 1.8;
				}
			}
			else
			{
				num6 += 1.6;
			}
			if (num6 < l0CJkJeZ4u0)
			{
				l0CJkJeZ4u0 = num6;
				FyFJkDDtJ0w = new DRHxISJ4a7xkk0jTQhLt(v10, snapKind_0);
			}
		}
	}

	private static bool pXcMbzPDOPL(Point point_3, Point point_4, Point point_5, Point point_6, out double double_12, out double double_13)
	{
		double_12 = 0.0;
		double_13 = 0.0;
		double num = point_4.X - point_3.X;
		double num2 = point_4.Y - point_3.Y;
		double num3 = point_6.X - point_5.X;
		double num4 = point_6.Y - point_5.Y;
		double num5 = num * num4 - num2 * num3;
		if (Math.Abs(num5) >= 1E-05)
		{
			double num6 = point_5.X - point_3.X;
			double num7 = point_5.Y - point_3.Y;
			double_12 = (num6 * num4 - num7 * num3) / num5;
			double_13 = (num6 * num2 - num7 * num) / num5;
			if (double_12 < -0.05 || !(double_12 <= 1.05) || !(double_13 >= -0.05))
			{
				return false;
			}
			return double_13 <= 1.05;
		}
		return false;
	}

	private static bool jKjMvVIo4Qr(HtGridLine htGridLine_0, HtGridLine htGridLine_1, out V3 v3_6)
	{
		v3_6 = V3.Zero;
		double x = htGridLine_0.Start.X;
		double y = htGridLine_0.Start.Y;
		double x2 = htGridLine_0.End.X;
		double y2 = htGridLine_0.End.Y;
		double x3 = htGridLine_1.Start.X;
		double y3 = htGridLine_1.Start.Y;
		double x4 = htGridLine_1.End.X;
		double y4 = htGridLine_1.End.Y;
		double num = (x - x2) * (y3 - y4) - (y - y2) * (x3 - x4);
		if (Math.Abs(num) >= 1E-09)
		{
			double num2 = ((x - x3) * (y3 - y4) - (y - y3) * (x3 - x4)) / num;
			v3_6 = new V3(x + num2 * (x2 - x), y + num2 * (y2 - y), 0.0);
			return true;
		}
		return false;
	}

	private void NUZMvnB6CRf(DrawingContext drawingContext_0)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0900: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_094f: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0876: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		Point val = Bv5MbVlo32e(hJ7Mv4o5hbh);
		bool flag = OrthoMode || (Keyboard.Modifiers & (ModifierKeys)4) > 0;
		if (!RMKMvE1aU73.HasValue)
		{
			FormattedText formattedText = Text(string.Format(CultureInfo.InvariantCulture, "X {0:0}   Y {1:0}   Z {2:0} mm", hJ7Mv4o5hbh.X, hJ7Mv4o5hbh.Y, hJ7Mv4o5hbh.Z), 10.0, nTSMBQ8wkgX, bold: true);
			Rect rectangle = new Rect(val.X + 16.0, val.Y + 14.0, formattedText.Width + 14.0, formattedText.Height + 6.0);
			drawingContext_0.DrawRoundedRectangle(cL4MBrrXJIn, B9FMBXqEEZQ, rectangle, 4.0, 4.0);
			drawingContext_0.DrawText(formattedText, new Point(rectangle.X + 7.0, rectangle.Y + 3.0));
		}
		else
		{
			V3 value = RMKMvE1aU73.Value;
			V3 v = hJ7Mv4o5hbh - value;
			foreach (xvFgdBJoUFM5LOYxIeuu item in lKXMvNZRMKa)
			{
				if (powMvTwXvyr.Contains(item.Part.Id))
				{
					V3 v3_ = new V3(item.Part.Start.X, item.Part.Start.Y, item.Part.Start.Z) + v;
					V3 v3_2 = new V3(item.Part.End.X, item.Part.End.Y, item.Part.End.Z) + v;
					drawingContext_0.DrawLine(oufMGn3Rs35, Bv5MbVlo32e(v3_), Bv5MbVlo32e(v3_2));
				}
			}
			Point val2 = Bv5MbVlo32e(value);
			drawingContext_0.DrawLine(flag ? y48MGV1qw3W : wjxMBz6EZR5, val2, val);
			drawingContext_0.DrawEllipse(null, VhoMBpIfof6, val2, 4.0, 4.0);
			string text = (flag ? " [ORTHO]" : string.Empty);
			FormattedText formattedText2 = Text(string.Format(CultureInfo.InvariantCulture, "dX {0:0}  dY {1:0}  dZ {2:0}  ·  L {3:0} mm  (Z={4:0}){5}", v.X, v.Y, v.Z, v.Length, hJ7Mv4o5hbh.Z, text), 10.5, nTSMBQ8wkgX, bold: true);
			Rect rectangle2 = new Rect(val.X + 16.0, val.Y + 14.0, formattedText2.Width + 14.0, formattedText2.Height + 8.0);
			drawingContext_0.DrawRoundedRectangle(cL4MBrrXJIn, B9FMBXqEEZQ, rectangle2, 4.0, 4.0);
			drawingContext_0.DrawText(formattedText2, new Point(rectangle2.X + 7.0, rectangle2.Y + 4.0));
		}
		if (hDiMvo1N0pE != null)
		{
			switch (hDiMvo1N0pE.Kind)
			{
			case SnapKind.Center:
				drawingContext_0.DrawEllipse(null, VhoMBpIfof6, val, 6.5, 6.5);
				drawingContext_0.DrawLine(VhoMBpIfof6, new Point(val.X - 4.0, val.Y), new Point(val.X + 4.0, val.Y));
				drawingContext_0.DrawLine(VhoMBpIfof6, new Point(val.X, val.Y - 4.0), new Point(val.X, val.Y + 4.0));
				break;
			case SnapKind.End:
				drawingContext_0.DrawRectangle(null, VhoMBpIfof6, new Rect(val.X - 6.0, val.Y - 6.0, 12.0, 12.0));
				break;
			case SnapKind.Middle:
			{
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(new Point(val.X, val.Y - 7.0), isFilled: false, isClosed: true);
					streamGeometryContext.PolyLineTo(new Point[2]
					{
						new Point(val.X + 7.0, val.Y + 5.0),
						new Point(val.X - 7.0, val.Y + 5.0)
					}, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry).Freeze();
				drawingContext_0.DrawGeometry(null, VhoMBpIfof6, streamGeometry);
				break;
			}
			case SnapKind.Intersection:
				drawingContext_0.DrawLine(VhoMBpIfof6, new Point(val.X - 7.0, val.Y - 7.0), new Point(val.X + 7.0, val.Y + 7.0));
				drawingContext_0.DrawLine(VhoMBpIfof6, new Point(val.X - 7.0, val.Y + 7.0), new Point(val.X + 7.0, val.Y - 7.0));
				break;
			default:
				drawingContext_0.DrawLine(VhoMBpIfof6, new Point(val.X - 6.0, val.Y - 6.0), new Point(val.X + 6.0, val.Y + 6.0));
				drawingContext_0.DrawLine(VhoMBpIfof6, new Point(val.X - 6.0, val.Y + 6.0), new Point(val.X + 6.0, val.Y - 6.0));
				drawingContext_0.DrawEllipse(null, VhoMBpIfof6, val, 8.0, 8.0);
				break;
			case SnapKind.OnMember:
				drawingContext_0.DrawEllipse(null, VhoMBpIfof6, val, 5.0, 5.0);
				drawingContext_0.DrawLine(VhoMBpIfof6, new Point(val.X - 7.0, val.Y), new Point(val.X + 7.0, val.Y));
				break;
			case SnapKind.Perpendicular:
				drawingContext_0.DrawLine(VhoMBpIfof6, new Point(val.X - 7.0, val.Y + 5.0), new Point(val.X + 7.0, val.Y + 5.0));
				drawingContext_0.DrawLine(VhoMBpIfof6, new Point(val.X, val.Y + 5.0), new Point(val.X, val.Y - 7.0));
				drawingContext_0.DrawRectangle(null, VhoMBpIfof6, new Rect(val.X, val.Y, 5.0, 5.0));
				break;
			}
			FormattedText formattedText3 = Text(hDiMvo1N0pE.Kind switch
			{
				SnapKind.Center => (object)"Tâm [⊙]", 
				SnapKind.Middle => "Giữa [△]", 
				SnapKind.OnMember => "Trên cạnh [⋈]", 
				SnapKind.Intersection => "Giao điểm [✕]", 
				SnapKind.End => "Đầu [□]", 
				SnapKind.Perpendicular => "Vuông góc [⊥]", 
				_ => "Giao trục [⊗] (Z=" + Math.Round(hDiMvo1N0pE.Point.Z, 0).ToString("0", CultureInfo.InvariantCulture) + ")", 
			}, 9.5, juVMBdxLwrD, bold: true);
			drawingContext_0.DrawText(formattedText3, new Point(val.X + 10.0, val.Y - 20.0));
		}
		else
		{
			drawingContext_0.DrawLine(xntMBtFO2WP, new Point(val.X - 8.0, val.Y), new Point(val.X + 8.0, val.Y));
			drawingContext_0.DrawLine(xntMBtFO2WP, new Point(val.X, val.Y - 8.0), new Point(val.X, val.Y + 8.0));
		}
		FormattedText formattedText4 = Text((RMKMvE1aU73.HasValue ? v8EMvKQ7qIR.SecondPrompt : v8EMvKQ7qIR.FirstPrompt) + "   ·   F8/Shift: Trực giao   ·   Esc / Chuột phải: Huỷ", 11.0, nTSMBQ8wkgX, bold: true);
		Rect rectangle3 = new Rect((ActualWidth - formattedText4.Width) / 2.0 - 14.0, ActualHeight - formattedText4.Height - 30.0, formattedText4.Width + 28.0, formattedText4.Height + 14.0);
		drawingContext_0.DrawRoundedRectangle(AuUMGsPQBVT, qTdMGHcYJZJ, rectangle3, 7.0, 7.0);
		drawingContext_0.DrawText(formattedText4, new Point(rectangle3.X + 14.0, rectangle3.Y + 7.0));
	}

	static HtSteelViewport3D()
	{
		jn9MBjAlhjM = new Dictionary<string, Material>(StringComparer.Ordinal);
		YVMMBNEJTXE = VBPMb0RoLvR(Color.FromArgb(216, 34, 197, 94));
		gllMBcS8fyT = VBPMb0RoLvR(Color.FromArgb(96, 16, 40, 24));
		NaiMBTEwdm7 = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromArgb(238, 110, 231, 153)), 1.2));
		AuuMBZOYCY2 = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		YVfMBPNWZpw = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
		q1ZMBRUCPsI = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromArgb(120, 24, 29, 38)), 0.72));
		eeJMBJJE52n = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromArgb(144, 138, 147, 163)), 1.0)
		{
			DashStyle = new DashStyle(new double[4] { 12.0, 3.0, 2.0, 3.0 }, 0.0)
		});
		VpaMBDoxxDl = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromRgb(138, 147, 163)), 1.0));
		H7CMBb4HDDC = VBPMb0RoLvR(Color.FromArgb(230, 30, 33, 40));
		CSNMBvLIEHJ = VBPMb0RoLvR(Color.FromRgb(213, 218, 227));
		KbAMBByyE2e = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromRgb(79, 163, 247)), 1.0));
		afcMBG6FdNk = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromRgb(108, 203, 95)), 1.0)
		{
			DashStyle = DashStyles.Dash
		});
		JcGMBhDPGfd = VBPMb0RoLvR(Color.FromArgb(36, 79, 163, 247));
		E5rMBwb0QJm = VBPMb0RoLvR(Color.FromArgb(32, 108, 203, 95));
		nTSMBQ8wkgX = VBPMb0RoLvR(Color.FromRgb(230, 233, 240));
		VdXMB6cnbT1 = VBPMb0RoLvR(Color.FromRgb(154, 162, 180));
		cL4MBrrXJIn = VBPMb0RoLvR(Color.FromArgb(200, 22, 24, 32));
		B9FMBXqEEZQ = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromArgb(128, 74, 82, 104)), 1.0));
		hr3MB0AMNpo = VBPMb0RoLvR(Color.FromRgb(byte.MaxValue, 213, 79));
		iiVMB2kFP0m = VBPMb0RoLvR(Color.FromArgb(200, 42, 36, 16));
		HunMBfIjVt6 = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromArgb(160, byte.MaxValue, 213, 79)), 1.0));
		bjpMBIl0Eam = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromArgb(208, 138, 147, 168)), 1.0));
		yJOMByvWDOn = VBPMb0RoLvR(Color.FromRgb(238, 241, 246));
		GxcMBS39KK2 = VBPMb0RoLvR(Color.FromArgb(240, 79, 143, 216));
		w0xMBWp3Sf4 = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromRgb(229, 91, 91)), 2.0));
		QcFMB8q4OXv = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromRgb(108, 203, 95)), 2.0));
		jgJMB585EOy = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromRgb(79, 163, 247)), 2.0));
		jqnMBEYsDEK = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromArgb(184, 56, 189, 248)), 1.1)
		{
			DashStyle = new DashStyle(new double[2] { 8.0, 3.0 }, 0.0)
		});
		TE0MB45v0y9 = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromArgb(176, 124, 224, 106)), 1.0));
		j61MBoA4O9p = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromArgb(224, 0, 229, byte.MaxValue)), 1.35)
		{
			DashStyle = new DashStyle(new double[2] { 6.0, 3.0 }, 0.0)
		});
		NRDMBkjiYIY = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromRgb(byte.MaxValue, 82, 82)), 2.2)
		{
			DashStyle = new DashStyle(new double[2] { 6.0, 3.0 }, 0.0)
		});
		cLYMBAB8Xah = VBPMb0RoLvR(Color.FromRgb(64, 240, byte.MaxValue));
		a9sMBF03Qe6 = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromArgb(85, 138, 147, 163)), 1.0)
		{
			DashStyle = new DashStyle(new double[4] { 12.0, 3.0, 2.0, 3.0 }, 0.0)
		});
		bHmMBY5wh3s = VBPMb0RoLvR(Color.FromArgb(176, 18, 20, 26));
		juVMBdxLwrD = VBPMb0RoLvR(Color.FromRgb(124, 224, 106));
		VhoMBpIfof6 = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromRgb(124, 224, 106)), 2.0));
		xntMBtFO2WP = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromRgb(230, 233, 240)), 1.0));
		wjxMBz6EZR5 = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromRgb(byte.MaxValue, 213, 79)), 1.2)
		{
			DashStyle = DashStyles.Dash
		});
		y48MGV1qw3W = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromRgb(56, 232, byte.MaxValue)), 1.5)
		{
			DashStyle = DashStyles.Dash
		});
		oufMGn3Rs35 = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromArgb(208, byte.MaxValue, 213, 79)), 2.0));
		AuUMGsPQBVT = VBPMb0RoLvR(Color.FromArgb(232, 28, 42, 62));
		qTdMGHcYJZJ = xSNMbXSdR9H((Freezable)(object)new Pen(VBPMb0RoLvR(Color.FromRgb(79, 143, 216)), 1.0));
	}

	[CompilerGenerated]
	private void qYYMvsebqAC(object? sender, EventArgs e)
	{
		Kq9MvjTKxtP.Stop();
		SCAMbltfWNs();
	}

	[CompilerGenerated]
	private void G7RMvHHvQBU(object sender, SizeChangedEventArgs e)
	{
		if (!c6HMv5ty8sN || !(ActualWidth > 10.0) || !(ActualHeight > 10.0))
		{
			qLxMDp7no8V(bool_16: false);
			return;
		}
		c6HMv5ty8sN = false;
		Fit(selectedOnly: false);
	}

	[CompilerGenerated]
	private bool oufMvU8nExr(HtConnectionComponent htConnectionComponent_0)
	{
		return string.Equals(htConnectionComponent_0.Id, npaMBVaeGEc, StringComparison.Ordinal);
	}

	[CompilerGenerated]
	private bool EjBMvLJDCwy(string string_7)
	{
		return !trnMvuiRfHm.Contains(string_7);
	}

	internal static bool tU5kWPQ8rDqoGeutrr9B()
	{
		return OoXcPvQ866p19TMtUyIZ == null;
	}
}
