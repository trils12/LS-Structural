using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.StairFamily.Handlers;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;
using HtStructural.Addin.Services.DraftingExport;
using HtStructural.Addin.UI.Controls;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public partial class StairFamilyDesignerWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.OrthographicCamera dK9cOgw5uEj;
	private class y4WFt8hVSl38KSfX1kV6
	{
		[CompilerGenerated]
		private List<fncZTohVg8O99guJsG9K> CpmhVW9Jn1t = new List<fncZTohVg8O99guJsG9K>();

		[CompilerGenerated]
		private List<fncZTohVg8O99guJsG9K> AZOhV80sKks = new List<fncZTohVg8O99guJsG9K>();

		[CompilerGenerated]
		private System.Windows.Media.Color Jg7hV5qbGDM;

		[CompilerGenerated]
		private System.Windows.Media.Color xV4hVuanxw1;

		[CompilerGenerated]
		private System.Windows.Media.Color adLhV1J4FLJ;

		[CompilerGenerated]
		private double kfqhV7mKGM0;

		[CompilerGenerated]
		private int Ur9hVOk71Rx;

		[CompilerGenerated]
		private bool slchVqHNE7F;

		internal static object siTdaZyPBX1PPY7VAshi;

		public List<fncZTohVg8O99guJsG9K> Vertices
		{
			[CompilerGenerated]
			get
			{
				return CpmhVW9Jn1t;
			}
			[CompilerGenerated]
			set
			{
				CpmhVW9Jn1t = value;
			}
		}

		public List<fncZTohVg8O99guJsG9K> TransformedVertices
		{
			[CompilerGenerated]
			get
			{
				return AZOhV80sKks;
			}
			[CompilerGenerated]
			set
			{
				AZOhV80sKks = value;
			}
		}

		public System.Windows.Media.Color BaseColor
		{
			[CompilerGenerated]
			get
			{
				return Jg7hV5qbGDM;
			}
			[CompilerGenerated]
			set
			{
				Jg7hV5qbGDM = value;
			}
		}

		public System.Windows.Media.Color ShadedColor
		{
			[CompilerGenerated]
			get
			{
				return xV4hVuanxw1;
			}
			[CompilerGenerated]
			set
			{
				xV4hVuanxw1 = value;
			}
		}

		public System.Windows.Media.Color StrokeColor
		{
			[CompilerGenerated]
			get
			{
				return adLhV1J4FLJ;
			}
			[CompilerGenerated]
			set
			{
				adLhV1J4FLJ = value;
			}
		}

		public double AvgZ
		{
			[CompilerGenerated]
			get
			{
				return kfqhV7mKGM0;
			}
			[CompilerGenerated]
			set
			{
				kfqhV7mKGM0 = value;
			}
		}

		public int RenderLayer
		{
			[CompilerGenerated]
			get
			{
				return Ur9hVOk71Rx;
			}
			[CompilerGenerated]
			set
			{
				Ur9hVOk71Rx = value;
			}
		}

		public bool IsStructuralSide
		{
			[CompilerGenerated]
			get
			{
				return slchVqHNE7F;
			}
			[CompilerGenerated]
			set
			{
				slchVqHNE7F = value;
			}
		}

		internal static bool gp6MabyPGPv6hwUEsaUo()
		{
			return siTdaZyPBX1PPY7VAshi == null;
		}
	}

	private struct fncZTohVg8O99guJsG9K(double double_0, double double_1, double double_2)
	{
		public double X = double_0;

		public double Y = double_1;

		public double Z = double_2;

		private static object z6GNJbyPwswv4uqbxfnR;

		internal static bool Ew7umMyPQlWRyhNmU4n2()
		{
			return z6GNJbyPwswv4uqbxfnR == null;
		}
	}

	private struct tyNG70hVaHffpAZYTD2M(double double_0, double double_1, double double_2)
	{
		public double X = double_0;

		public double Y = double_1;

		public double Z = double_2;

		private static object AEm9ZxyPrvZDPlxRpA6J;

		public static tyNG70hVaHffpAZYTD2M operator -(tyNG70hVaHffpAZYTD2M tyNG70hVaHffpAZYTD2M_0, tyNG70hVaHffpAZYTD2M tyNG70hVaHffpAZYTD2M_1)
		{
			return new tyNG70hVaHffpAZYTD2M(tyNG70hVaHffpAZYTD2M_0.X - tyNG70hVaHffpAZYTD2M_1.X, tyNG70hVaHffpAZYTD2M_0.Y - tyNG70hVaHffpAZYTD2M_1.Y, tyNG70hVaHffpAZYTD2M_0.Z - tyNG70hVaHffpAZYTD2M_1.Z);
		}

		internal static bool Ou8LmWyPXWLHxIRIKXXc()
		{
			return AEm9ZxyPrvZDPlxRpA6J == null;
		}
	}

	public sealed class ysFomchVKQRJyGcbh42t
	{
		[CompilerGenerated]
		private ElementId TBghVET4xf6 = ElementId.InvalidElementId;

		[CompilerGenerated]
		private string cRkhV4LSRCg = string.Empty;

		internal static object QxwYGFyP29Bb9HpWcjEw;

		public ElementId ViewId
		{
			[CompilerGenerated]
			get
			{
				return TBghVET4xf6;
			}
			[CompilerGenerated]
			set
			{
				TBghVET4xf6 = value;
			}
		}

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return cRkhV4LSRCg;
			}
			[CompilerGenerated]
			set
			{
				cRkhV4LSRCg = value;
			}
		}

		public override string ToString()
		{
			return DisplayName;
		}

		internal static bool lr6573yPfZfiJ9YFqquT()
		{
			return QxwYGFyP29Bb9HpWcjEw == null;
		}
	}

	private sealed class GJy7FAhVo0u48JecurNi
	{
		[CompilerGenerated]
		private Point jfqhVk5X94O;

		[CompilerGenerated]
		private string KfohVA9N3YN;

		[CompilerGenerated]
		private double JRwhVFFnBTd;

		[CompilerGenerated]
		private List<KeyValuePair<Point, Point>> vTohVYcB10X = new List<KeyValuePair<Point, Point>>();

		internal static object USws7EyPyEW78XvJVw8v;

		public Point Pt
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return jfqhVk5X94O;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				jfqhVk5X94O = value;
			}
		}

		public string Kind
		{
			[CompilerGenerated]
			get
			{
				return KfohVA9N3YN;
			}
			[CompilerGenerated]
			set
			{
				KfohVA9N3YN = value;
			}
		}

		public double Score
		{
			[CompilerGenerated]
			get
			{
				return JRwhVFFnBTd;
			}
			[CompilerGenerated]
			set
			{
				JRwhVFFnBTd = value;
			}
		}

		public List<KeyValuePair<Point, Point>> TrackLines
		{
			[CompilerGenerated]
			get
			{
				return vTohVYcB10X;
			}
			[CompilerGenerated]
			set
			{
				vTohVYcB10X = value;
			}
		}

		internal static bool fm4X6jyPSvcypWCShark()
		{
			return USws7EyPyEW78XvJVw8v == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass420_0
	{
		public string n0RhHILrMgb;

		public System.Windows.Rect? UZ7hHyZUyw7;

		public List<KeyValuePair<Point, Point>> yephHS8vy0k;

		public List<KeyValuePair<Point, Point>> yoVhHWl6Sbe;

		public List<Vector> p9nhH8M3cjI;

		public List<KeyValuePair<Point, Point>> JFOhH5tZMEO;

		public List<GJy7FAhVo0u48JecurNi> FOhhHuOYdTJ;

		private static _003C_003Ec__DisplayClass420_0 hEkOmJyJvjRCWD2F2mhk;

		internal bool zrdhH0RCcs0(PlanElementHandle h)
		{
			if (h == null)
			{
				return false;
			}
			return string.Equals(h.ElementKey, n0RhHILrMgb, StringComparison.OrdinalIgnoreCase);
		}

		internal void tYyhH2m2QTe(Point a, Point b, int segCategory)
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			if (segCategory != 2 && UZ7hHyZUyw7.HasValue)
			{
				Rect value = UZ7hHyZUyw7.Value;
				if (value.Contains(a))
				{
					value = UZ7hHyZUyw7.Value;
					if (value.Contains(b))
					{
						return;
					}
				}
			}
			double num = b.X - a.X;
			double num2 = b.Y - a.Y;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (!(num3 >= 6.0))
			{
				return;
			}
			KeyValuePair<Point, Point> item = new KeyValuePair<Point, Point>(a, b);
			switch (segCategory)
			{
			default:
				JFOhH5tZMEO.Add(item);
				break;
			case 2:
				yephHS8vy0k.Add(item);
				break;
			case 0:
			{
				yoVhHWl6Sbe.Add(item);
				if (!(num3 >= 200.0) || !(Math.Abs(num) > 40.0) || !(Math.Abs(num2) > 40.0))
				{
					break;
				}
				double num4 = Math.Abs(Math.Atan2(num2, num) * 180.0 / Math.PI);
				if ((num4 < 12.0 || num4 > 62.0) && (!(num4 >= 118.0) || !(num4 <= 168.0)))
				{
					break;
				}
				Vector val = new Vector(num / num3, num2 / num3);
				if (!(val.X >= 0.0))
				{
					val = -val;
				}
				bool flag = false;
				for (int i = 0; i < p9nhH8M3cjI.Count; i++)
				{
					Vector val2 = p9nhH8M3cjI[i];
					double num5 = val2.X * val.Y;
					val2 = p9nhH8M3cjI[i];
					if (!(Math.Abs(num5 - val2.Y * val.X) >= 0.02))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					p9nhH8M3cjI.Add(val);
				}
				break;
			}
			}
		}

		internal void YnAhHfPsUlw(Point pt, string kind, double score, KeyValuePair<Point, Point>? trk1 = null, KeyValuePair<Point, Point>? trk2 = null)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			for (int i = 0; i < FOhhHuOYdTJ.Count; i++)
			{
				Vector val = FOhhHuOYdTJ[i].Pt - pt;
				if (!(val.Length >= 1.5) && string.Equals(FOhhHuOYdTJ[i].Kind, kind, StringComparison.OrdinalIgnoreCase))
				{
					return;
				}
			}
			GJy7FAhVo0u48JecurNi gJy7FAhVo0u48JecurNi = new GJy7FAhVo0u48JecurNi
			{
				Pt = pt,
				Kind = kind,
				Score = score
			};
			if (trk1.HasValue)
			{
				gJy7FAhVo0u48JecurNi.TrackLines.Add(trk1.Value);
			}
			if (trk2.HasValue)
			{
				gJy7FAhVo0u48JecurNi.TrackLines.Add(trk2.Value);
			}
			FOhhHuOYdTJ.Add(gJy7FAhVo0u48JecurNi);
		}

		internal static bool qGFO1uyJBPD4OLb1vmvH()
		{
			return hEkOmJyJvjRCWD2F2mhk == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass505_0
	{
		public double GknhUerqbNS;

		public double PtNhUlcseAq;

		public double ORKhUMK3peQ;

		public double fwAhU9KqciZ;

		public Dictionary<string, List<KeyValuePair<Point, Point>>> SjrhUxlu746;

		internal static _003C_003Ec__DisplayClass505_0 nqFbDlyJaaVDQPrYQDQd;

		internal Point y7NhUCFHKpG(double sx, double sy)
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			return new Point(GknhUerqbNS + sx * PtNhUlcseAq, ORKhUMK3peQ + (fwAhU9KqciZ - sy) * PtNhUlcseAq);
		}

		internal void paChUiM4wy9(string lyr, Point a, Point b)
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			string key = ((!string.IsNullOrEmpty(lyr)) ? lyr : "HT_manh");
			if (!SjrhUxlu746.TryGetValue(key, out var value))
			{
				value = new List<KeyValuePair<Point, Point>>(128);
				SjrhUxlu746[key] = value;
			}
			value.Add(new KeyValuePair<Point, Point>(a, b));
		}

		internal static bool x9bs8VyJKSbeBJZvx88t()
		{
			return nqFbDlyJaaVDQPrYQDQd == null;
		}
	}

	private readonly StairFamilyHandler EPjcuwwScGQ = new StairFamilyHandler();

	private readonly ExternalEvent q2VcuQ6yZjC;

	private NativeStairRevitOptions VRTcu6Amg9u;

	private bool bPKcurZcWU6;

	private bool MJFcuXB0Pul;

	private bool Nwccu0vppkK;

	private bool shocu2K3aem;

	private StairRevitContext X65cufQw8AB;

	private string tkOcuIDHj9u = "3600";

	private string wy2cuyILoX2 = string.Empty;

	private string SLEcuSifGNB = string.Empty;

	private string JMOcuWmwjVp = string.Empty;

	private string l1Pcu8ajQCU = string.Empty;

	private StairImportedPlan qplcu5B7ySW;

	private bool POIcuuwQNlB;

	private bool dsvcu1APRAE;

	private bool Xsbcu7t6c6c;

	private string LAscuO4lBDE = string.Empty;

	private readonly List<string> LaucuqeVwbH = new List<string>();

	private bool LFncugq5Hkp;

	private Point pp3cuaBwU1Y;

	private System.Windows.Shapes.Rectangle hqScuKFZIxM;

	private bool RJycuEtqPnr;

	private readonly List<StairPlanPoint> sVRcu4kwSe0 = new List<StairPlanPoint>();

	private StairPlanPoint YpocuoLDuUC;

	private Func<StairPlanPoint, Point> hRIcukskYlo;

	private Func<Point, StairPlanPoint> xD1cuAPrYma;

	private List<StairPlanPoint> G4CcuFTVN6O = new List<StairPlanPoint>();

	private object cx8cuYfwVs0;

	private StairRawProfileKind? LYMcudn2sBh;

	private StairImportedPlan.StairIntervalRole? iMacup9CDem;

	private int dUHcutdFgvX = -1;

	private readonly List<int> uZOcuzqc3QO = new List<int>();

	private double ga4c1Vs5WI7 = 35.0;

	private double XoTc1nZd68Z = 30.0;

	private double xKbc1sKNawt = 1.0;

	private Point3D wMFc1HZpfFX;

	private double q3Gc1UhXxUI = 1000.0;

	private Point xTXc1LfSETl;

	private bool VDec1CmVuX0;

	private double Xk5c1iDOU4i = 1.0;

	private double m4Qc1ev38dR = 1.0;

	private Vector xAKc1lHFoym;

	private Vector YmFc1MZvuWF;

	private Point Sqyc192yFff;

	private bool o7kc1xbhNWL;

	private bool Jgcc1mwNR45;

	private bool TVpc1jhkFm0;

	private Stair2DDrawingResult wWPc1NyUQ3j;

	private double S48c1crPZFm = 1.0;

	private Vector My1c1Tkl3om;

	private bool H24c13EhmtG;

	private Point p4vc1Ztyisx;

	private string aO7c1PTBeQu;

	private Point e6Dc1RGYsGO;

	private double pEVc1JVy82k;

	private double MJBc1DGfFKy;

	private string K1ec1bI1xMG;

	private string B3Yc1vVoBBy;

	private string ck1c1B04vuP;

	private double bvcc1GKaRSi = 50.0;

	private Point EStc1huFqSY;

	private StairPlanPoint jgtc1w8AGVL = new StairPlanPoint(0.0, 0.0);

	private bool otKc1QiPuSt;

	private System.Windows.Point? PDmc16MrfxF;

	private string loic1rM9Xo8;

	private string gGHc1XpfhrB;

	private bool nRvc10W42DH;

	private int W1Bc12waw6D;

	private Point Ntoc1fwodwt;

	private System.Windows.Point? C01c1I4aBhg;

	private string dp2c1yUx3M1;

	private string FGKc1SFxyjr = string.Empty;

	private string q1sc1W7eWq6;

	private Point PPgc18j2Ixn;

	private StairPlanPoint baHc15qA4Uh = new StairPlanPoint(0.0, 0.0);

	private bool r3Hc1uYw5MB;

	private StairRebarTagAnchor iWHc11tapiB;

	private Point qKGc172xK2d;

	private Point XE8c1OOWYZT;

	private StairRebarTagAnchor rDmc1qqef8o;

	private Point SQkc1gGaxOH;

	private bool qsKc1a8RrQI;

	private bool g97c1KMoleq;

	private Point LXPc1Edue0n;

	private System.Windows.Point? oM5c14cS0XH;

	private string R0Wc1o2j0T1;

	private double VbCc1kEXNNJ = 1.0;

	private readonly Dictionary<string, double> sfNc1AoYkEO = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, double> sUwc1FH9aWi = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, StairPlanPoint> FCuc1YkuiP8 = new Dictionary<string, StairPlanPoint>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, StairPlanPoint> SrUc1djuSxj = new Dictionary<string, StairPlanPoint>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, StairPlanPoint> VVNc1pEMt1K = new Dictionary<string, StairPlanPoint>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> QjZc1tEEVF3 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly List<Stair2DCustomTagItem> bhgc1zvopYC = new List<Stair2DCustomTagItem>();

	private readonly List<Stair2DCustomDimItem> pmZc7VME1EC = new List<Stair2DCustomDimItem>();

	private readonly Dictionary<string, double> L6Kc7nNV0SK = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> sOic7sADlct = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private string zBBc7HBAUp6;

	private int YeHc7U6Jejm = -1;

	private Point DKLc7LkTD4Z;

	private int SNxc7CBGNxO;

	private string LGLc7i4iOSB;

	private bool MT1c7eT81yy;

	private string JgJc7lX0Mc8;

	private string R3uc7MmHtgi;

	private Point G6Ic79ovAPU;

	private Point gnIc7xoBl7G;

	private Point ELnc7mLW4N8;

	private double f9wc7jXl8mw;

	private bool qdic7N425Zq;

	private int tnuc7cHafJ2;

	private Point oRYc7TSh3PN;

	private Point Ud2c73IqvRf;

	private System.Windows.Point? tKYc7Zg7dwJ;

	private string JUbc7Pt6eOk;

	private string i7fc7RqhANa;

	private Point reCc7JZkJWm;

	private double VVpc7DqOjb2 = 1.0;

	private readonly List<Stair2DDcnSegment> c4Ac7bO9RJV = new List<Stair2DDcnSegment>();

	private string m3pc7vWda1f = string.Empty;

	private readonly List<StairPlanPoint> KhHc7BZ8DET = new List<StairPlanPoint>();

	private bool yjKc7G6t7oW;

	private RebarTagPlacement pv7c7hnpAyB;

	private DimensionHandle bfOc7wgHD5u;

	private readonly Stack<Stair2DRebarConfig> s89c7Qx71l7 = new Stack<Stair2DRebarConfig>();

	private readonly Stack<Stair2DRebarConfig> Smhc76d0R9o = new Stack<Stair2DRebarConfig>();

	private Stair2DRebarConfig bx6c7r3Hs83;

	private bool iBUc7XKljYa;

	private readonly List<Point> oZyc70VP3cW = new List<Point>();

	private System.Windows.Point? yHTc726xWyr;

	private System.Windows.Point? PiXc7fuBIBR;

	private string tJqc7I030Za;

	private int X8Oc7ygZu86;

	private string VwGc7S9o2HU = string.Empty;

	private readonly List<KeyValuePair<Point, Point>> NhWc7WK3nM9 = new List<KeyValuePair<Point, Point>>();

	private readonly List<Point> Wbxc78u5gNs = new List<Point>();

	private KeyValuePair<Point, Point>? DnGc75WRGXg;

	private string ONgc7uLyGI7;

	private string Iwbc716DwMr;

	private int H3bc77tXclu;

	private Point yuEc7OqmnNw;

	private int zLXc7qDf5L9;

	private bool dhFc7gS8rDE;

	private readonly Dictionary<string, Stair2DRebarItemOverride> JDTc7aNGj4d = new Dictionary<string, Stair2DRebarItemOverride>(StringComparer.OrdinalIgnoreCase);

	private string IESc7KtbofH;

	private int BFkc7EpLoDX = -1;

	private int M1vc74CJGRu = -1;

	private Point FH2c7oRG9SG;

	private List<Point> m6rc7k4TZUQ;

	private List<double> rEGc7AqDefs;

	private bool vmjc7FRCEF2;

	private bool CX8c7Y9RaiB;

	private readonly Dictionary<long, TitleBlockOption> J0dc7d9TLWG = new Dictionary<long, TitleBlockOption>();

	private DispatcherTimer O29c7pG7rFS;

	private DispatcherTimer VK8c7tl1Cr1;

	private bool rrpc7zTR3wq;

	private readonly UIApplication iktcOVEuLeN;

	private bool oT9cOn6tqVj;

	private bool n8fcOs9CLGN;

	private bool mHUcOHARkTw;

	private bool NslcOUpyHi3;

	private bool dWxcOLVgTJa;

	private StackPanel hrRcOCcGJKg;

	private System.Windows.Controls.ComboBox WuocOi9dLDf;

	private RebarScheduleViewModel IyAcOe5KuPB;

	private readonly List<StairLandingBeam> AcNcOlVH2fe = new List<StairLandingBeam>();

	private bool mC1cOMREp7d;

	private List<StairImportedEdge> z2ScO9FHfE1 = new List<StairImportedEdge>();

	private static double KoPcOxi2fPa;

	private static double VJtcOmFnnKt;

	private static double VIDcOj0eLR8;

	private static readonly System.Windows.Media.Color kh9cONPlJon;

	private static readonly System.Windows.Media.Color S6scOcigN1E;

	private static readonly System.Windows.Media.Color tFncOTPTUUU;

	private static readonly System.Windows.Media.Color NyMcO3b3kdw;

	private string m7gcOZZojKH = "SHEET";

	private static readonly System.Windows.Media.Color[] pmNcOPtqU1j;

	private string CkXcOR6xqC6;

	private Vector y4kcOJ8iWh4;

	private int qEgcODHav8Y;

	private double idVcObsY12Q;

	private double T2dcOv8ouuU;

	private double t3gcOBnLH6H;

	private static readonly Brush IUbcOGXd9hf;

	private static readonly Brush V4UcOhd1QFe;

	private static readonly Brush T0BcOwZJLay;

	private static readonly Brush TVEcOQjkjFg;

	private static readonly Brush oxZcO6iSIAw;

	private static readonly Brush j5BcOrn9IdQ;

	private static readonly Brush z1NcOXPmmMx;

	private static readonly Brush hwucO0hsa5P;

	private static readonly Brush if4cO2J21xV;

	private static readonly Brush PS8cOfUIWVu;

	private static readonly Brush MGocOI59dNP;

	private static readonly Brush aI6cOyPfPyi;

	private static readonly Brush bfEcOSsRrcN;

	private static readonly Brush FtwcOWYSnvH;

	private static readonly Brush sZKcO8AIv2y;

	private static readonly Brush D8ucO5WCiZy;

	private static readonly Brush NETcOubHNY0;

	private static readonly DoubleCollection SY9cO1P1jnn;

	private static readonly DoubleCollection GnQcO7GMb7y;

	private static readonly DoubleCollection Tb7cOO8P9Hi;

	private static readonly DoubleCollection fkocOqA8u4F;

	private bool cBocOaTVFlS;

	private static object qjtOdNrHQCbhnEuo32Wd;

	private bool IsNativeStairMode
	{
		get
		{
			object outputModeCombo = OutputModeCombo;
			if (outputModeCombo == null)
			{
				return false;
			}
			return ((Selector)outputModeCombo).SelectedIndex == 1;
		}
	}

	private void tqGcyCqahFo(Button button_0)
	{
		if (cx8cuYfwVs0 != null && cx8cuYfwVs0 != button_0)
		{
			((FrameworkElement)cx8cuYfwVs0).Style = TryFindResource("DefaultButtonStyle") as Style;
		}
		cx8cuYfwVs0 = button_0;
		if (button_0 != null)
		{
			button_0.Style = TryFindResource("PrimaryButtonStyle") as Style;
		}
	}

	private void G4gcyiWGXTh()
	{
		if (cx8cuYfwVs0 != null)
		{
			((FrameworkElement)cx8cuYfwVs0).Style = TryFindResource("DefaultButtonStyle") as Style;
		}
		cx8cuYfwVs0 = null;
		LYMcudn2sBh = null;
		iMacup9CDem = null;
		RJycuEtqPnr = false;
		sVRcu4kwSe0.Clear();
		YpocuoLDuUC = null;
	}

	private void StairDesignerWindow_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0cf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfe: Invalid comparison between Unknown and I4
		//IL_0b4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b55: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0b5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b61: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Invalid comparison between Unknown and I4
		//IL_0900: Unknown result type (might be due to invalid IL or missing references)
		//IL_0907: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I4
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_0917: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c64: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a81: Invalid comparison between Unknown and I4
		//IL_0b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd6: Invalid comparison between Unknown and I4
		//IL_0ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ced: Invalid comparison between Unknown and I4
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Invalid comparison between Unknown and I4
		//IL_0bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be3: Invalid comparison between Unknown and I4
		//IL_0a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1a: Invalid comparison between Unknown and I4
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a99: Invalid comparison between Unknown and I4
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Invalid comparison between Unknown and I4
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Invalid comparison between Unknown and I4
		//IL_0cb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cba: Invalid comparison between Unknown and I4
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Invalid comparison between Unknown and I4
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Invalid comparison between Unknown and I4
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Invalid comparison between Unknown and I4
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Invalid comparison between Unknown and I4
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc7: Invalid comparison between Unknown and I4
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0add: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae3: Invalid comparison between Unknown and I4
		//IL_0ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd4: Invalid comparison between Unknown and I4
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Invalid comparison between Unknown and I4
		//IL_0bbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc5: Invalid comparison between Unknown and I4
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aef: Invalid comparison between Unknown and I4
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0c: Invalid comparison between Unknown and I4
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fd: Invalid comparison between Unknown and I4
		//IL_0741: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0b: Invalid comparison between Unknown and I4
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		if (RJycuEtqPnr)
		{
			if ((int)e.Key == 6)
			{
				agOcS8l31jq();
				e.Handled = true;
				return;
			}
			if ((int)e.Key == 2)
			{
				if (sVRcu4kwSe0.Count > 0)
				{
					sVRcu4kwSe0.RemoveAt(sVRcu4kwSe0.Count - 1);
				}
				StatusFooter.StatusText = ((sVRcu4kwSe0.Count != 0) ? $"Đã chọn {sVRcu4kwSe0.Count} điểm. Enter để khép kín, Backspace bỏ điểm cuối." : "Đang vẽ chiếu nghỉ: chọn điểm đầu tiên.");
				e.Handled = true;
				qoscS2wnAsS(hO1cSnhc9D7());
				return;
			}
			if ((int)e.Key == 13)
			{
				G4gcyiWGXTh();
				StatusFooter.StatusText = "Đã hủy vẽ polygon chiếu nghỉ.";
				e.Handled = true;
				qoscS2wnAsS(hO1cSnhc9D7());
				return;
			}
		}
		if (iBUc7XKljYa)
		{
			if ((int)e.Key == 3)
			{
				X8Oc7ygZu86++;
				if (yHTc726xWyr.HasValue)
				{
					PiXc7fuBIBR = H0Yc8OiCUyg(yHTc726xWyr.Value, out tJqc7I030Za);
				}
				OOgc58Gw3W2();
				e.Handled = true;
				return;
			}
			if ((int)e.Key >= 34 && (int)e.Key <= 43)
			{
				char c = (char)(48 + (e.Key - 34));
				VwGc7S9o2HU += c;
				OOgc58Gw3W2();
				e.Handled = true;
				return;
			}
			if ((int)e.Key >= 74 && (int)e.Key <= 83)
			{
				char c2 = (char)(48 + (e.Key - 74));
				VwGc7S9o2HU += c2;
				OOgc58Gw3W2();
				e.Handled = true;
				return;
			}
			if (((int)e.Key == 144 || (int)e.Key == 88) && !VwGc7S9o2HU.Contains("."))
			{
				VwGc7S9o2HU += ".";
				OOgc58Gw3W2();
				e.Handled = true;
				return;
			}
			if ((int)e.Key == 6 || (int)e.Key == 18)
			{
				if (string.IsNullOrWhiteSpace(VwGc7S9o2HU) || oZyc70VP3cW.Count <= 0 || !PiXc7fuBIBR.HasValue || !double.TryParse(VwGc7S9o2HU, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !(result >= 50.0))
				{
					tH8c8uDvnag();
				}
				else
				{
					Point val = oZyc70VP3cW[oZyc70VP3cW.Count - 1];
					Vector val2 = PiXc7fuBIBR.Value - val;
					if (val2.Length >= 0.001)
					{
						val2.Normalize();
					}
					else
					{
						val2 = new Vector(1.0, 0.0);
					}
					Point val3 = new Point(val.X + val2.X * result, val.Y + val2.Y * result);
					oZyc70VP3cW.Add(val3);
					PiXc7fuBIBR = val3;
					VwGc7S9o2HU = string.Empty;
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = $"Đã chốt điểm P{oZyc70VP3cW.Count} (L = {result:0} mm) — Click tiếp hoặc Enter để hoàn tất.";
					}
					OOgc58Gw3W2();
				}
				e.Handled = true;
				return;
			}
			if ((int)e.Key == 2)
			{
				if (!string.IsNullOrEmpty(VwGc7S9o2HU))
				{
					VwGc7S9o2HU = VwGc7S9o2HU.Substring(0, VwGc7S9o2HU.Length - 1);
					OOgc58Gw3W2();
				}
				else if (oZyc70VP3cW.Count > 0)
				{
					oZyc70VP3cW.RemoveAt(oZyc70VP3cW.Count - 1);
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = ((oZyc70VP3cW.Count <= 0) ? "Đã xóa hết các điểm. Click chọn điểm bắt đầu P1 trên Mặt cắt." : $"Đã xóa điểm vừa chọn (còn {oZyc70VP3cW.Count} điểm). Click chọn lại điểm P{oZyc70VP3cW.Count + 1}.");
					}
					OOgc58Gw3W2();
				}
				e.Handled = true;
				return;
			}
			if ((int)e.Key == 13)
			{
				Fqwc87xdaE6();
				if (StatusFooter != null)
				{
					StatusFooter.StatusText = "Đã hủy vẽ biên dạng dầm chiếu nghỉ trên mặt cắt.";
				}
				e.Handled = true;
				return;
			}
		}
		if (qdic7N425Zq)
		{
			if ((int)e.Key == 3 && tnuc7cHafJ2 < 2)
			{
				X8Oc7ygZu86++;
				if (yHTc726xWyr.HasValue)
				{
					tKYc7Zg7dwJ = H0Yc8OiCUyg(yHTc726xWyr.Value, out JUbc7Pt6eOk);
				}
				OOgc58Gw3W2();
				e.Handled = true;
				return;
			}
			if ((int)e.Key == 2)
			{
				if (tnuc7cHafJ2 > 0)
				{
					tnuc7cHafJ2--;
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = ((tnuc7cHafJ2 == 0) ? "Chế độ Thêm Dim: Click chọn điểm gốc thứ 1 (P1) trên Mặt bằng hoặc Mặt cắt." : "Đã quay lại chọn điểm thứ 2 (P2) của đường Dim.");
					}
					OOgc58Gw3W2();
				}
				e.Handled = true;
				return;
			}
			if ((int)e.Key == 13)
			{
				eCcc8tRPV1w();
				e.Handled = true;
				return;
			}
		}
		if (nRvc10W42DH && !string.IsNullOrEmpty(gGHc1XpfhrB) && !(Keyboard.FocusedElement is System.Windows.Controls.TextBox))
		{
			if ((int)e.Key == 3)
			{
				X8Oc7ygZu86++;
				if (yHTc726xWyr.HasValue)
				{
					C01c1I4aBhg = H0Yc8OiCUyg(yHTc726xWyr.Value, out dp2c1yUx3M1, (W1Bc12waw6D != 1) ? null : gGHc1XpfhrB, (W1Bc12waw6D != 1) ? ((System.Windows.Point?)null) : new System.Windows.Point?(Ntoc1fwodwt));
				}
				OOgc58Gw3W2();
				e.Handled = true;
				return;
			}
			if (W1Bc12waw6D == 1)
			{
				if ((int)e.Key >= 34 && (int)e.Key <= 43)
				{
					char c3 = (char)(48 + (e.Key - 34));
					FGKc1SFxyjr += c3;
					OOgc58Gw3W2();
					e.Handled = true;
					return;
				}
				if ((int)e.Key >= 74 && (int)e.Key <= 83)
				{
					char c4 = (char)(48 + (e.Key - 74));
					FGKc1SFxyjr += c4;
					OOgc58Gw3W2();
					e.Handled = true;
					return;
				}
				if (((int)e.Key == 144 || (int)e.Key == 88) && !FGKc1SFxyjr.Contains("."))
				{
					FGKc1SFxyjr += ".";
					OOgc58Gw3W2();
					e.Handled = true;
					return;
				}
				if ((int)e.Key == 6 || (int)e.Key == 18)
				{
					if (!string.IsNullOrWhiteSpace(FGKc1SFxyjr) && C01c1I4aBhg.HasValue && double.TryParse(FGKc1SFxyjr, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && !(Math.Abs(result2) < 1.0))
					{
						PlanElementHandle planElementHandle2 = jHNc5coqhJR();
						double num = ((planElementHandle2 == null || planElementHandle2.PlanScaleRatio <= 0.0001) ? 2.0 : planElementHandle2.PlanScaleRatio);
						Vector val4 = C01c1I4aBhg.Value - Ntoc1fwodwt;
						if (val4.Length >= 0.001)
						{
							val4.Normalize();
						}
						else
						{
							val4 = new Vector(1.0, 0.0);
						}
						double num2 = result2 / num;
						v5ec5Zl3KUr(point_22: new Point(Ntoc1fwodwt.X + val4.X * num2, Ntoc1fwodwt.Y + val4.Y * num2), point_21: Ntoc1fwodwt);
					}
					e.Handled = true;
					return;
				}
				if ((int)e.Key == 2)
				{
					if (string.IsNullOrEmpty(FGKc1SFxyjr))
					{
						W1Bc12waw6D = 0;
						FGKc1SFxyjr = string.Empty;
						if (StatusFooter != null)
						{
							StatusFooter.StatusText = "Đã hủy điểm gốc P1. Click chọn lại điểm gốc P1 trên Dầm/Cột hoặc Mặt bằng.";
						}
						OOgc58Gw3W2();
					}
					else
					{
						FGKc1SFxyjr = FGKc1SFxyjr.Substring(0, FGKc1SFxyjr.Length - 1);
						OOgc58Gw3W2();
					}
					e.Handled = true;
					return;
				}
			}
			if ((int)e.Key == 13)
			{
				if (W1Bc12waw6D > 0)
				{
					W1Bc12waw6D = 0;
					FGKc1SFxyjr = string.Empty;
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã hủy điểm gốc P1. Click chọn lại điểm gốc P1 hoặc bấm ESC lần nữa để bỏ chọn Dầm/Cột.";
					}
					OOgc58Gw3W2();
				}
				else
				{
					OY6c5T3qP98();
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã thoát chế độ Move Dầm/Cột trên Mặt bằng.";
					}
				}
				e.Handled = true;
				return;
			}
		}
		object mainTabControl = MainTabControl;
		if (mainTabControl != null && ((Selector)mainTabControl).SelectedIndex == 1 && !(Keyboard.FocusedElement is System.Windows.Controls.TextBox))
		{
			if ((int)e.Key == 56 && !string.IsNullOrEmpty(gGHc1XpfhrB))
			{
				nRvc10W42DH = true;
				W1Bc12waw6D = 0;
				FGKc1SFxyjr = string.Empty;
				OOgc58Gw3W2();
				if (StatusFooter != null)
				{
					StatusFooter.StatusText = "Chế độ Move (MV): Click chọn Điểm gốc (P1) → Điểm đích (P2) có truy bắt điểm OSNAP.";
				}
				e.Handled = true;
				return;
			}
			if ((int)Keyboard.Modifiers == 2 && (int)e.Key == 69)
			{
				i8ec5HTHDR9(this, new RoutedEventArgs());
				e.Handled = true;
				return;
			}
			if ((int)Keyboard.Modifiers == 2 && (int)e.Key == 68)
			{
				jLac5UDsKus(this, new RoutedEventArgs());
				e.Handled = true;
				return;
			}
			if ((int)e.Key == 32)
			{
				if (!f6Wc5LALc0h())
				{
					wh2c8zpYSQD(this, new RoutedEventArgs());
				}
				e.Handled = true;
				return;
			}
		}
		if ((int)e.Key != 13)
		{
			return;
		}
		if (!yjKc7G6t7oW)
		{
			if (qsKc1a8RrQI)
			{
				ibPc8oQKVYf();
				e.Handled = true;
			}
			else if (!r3Hc1uYw5MB)
			{
				if (!string.IsNullOrEmpty(gGHc1XpfhrB))
				{
					OY6c5T3qP98();
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã bỏ chọn Dầm/Cột trên Mặt bằng.";
					}
					e.Handled = true;
					return;
				}
				if (!string.IsNullOrEmpty(ONgc7uLyGI7))
				{
					Rapc5DsBgTM();
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã bỏ chọn thanh thép trên mặt cắt.";
					}
					e.Handled = true;
					return;
				}
				bool flag = cx8cuYfwVs0 != null;
				bool flag2 = LaucuqeVwbH.Count > 0 || uZOcuzqc3QO.Count > 0;
				if (flag || flag2)
				{
					G4gcyiWGXTh();
					LaucuqeVwbH.Clear();
					LAscuO4lBDE = string.Empty;
					uZOcuzqc3QO.Clear();
					dUHcutdFgvX = -1;
					StatusFooter.StatusText = "Đã thoát lệnh gán.";
					jfGcykH1TVO();
					e.Handled = true;
					try
					{
						qoscS2wnAsS(hO1cSnhc9D7());
					}
					catch
					{
					}
				}
			}
			else
			{
				R5uc8dqMQ7A();
				e.Handled = true;
			}
		}
		else
		{
			EUjc5VRLWEf();
			e.Handled = true;
		}
	}

	public StairFamilyDesignerWindow(UIApplication uiapplication_1)
	{
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Expected Obj, but got Unknown
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Expected Obj, but got Unknown
		iktcOVEuLeN = uiapplication_1;
		oT9cOn6tqVj = true;
		try
		{
			InitializeComponent();
			CDjcyllcSWp();
			IyAcOe5KuPB = new RebarScheduleViewModel("BẢNG THỐNG KÊ CỐT THÉP CẦU THANG", "TỔNG CỘNG KHỐI LƯỢNG THÉP CẦU THANG", "ThongKeThepCauThang_2D.xlsx");
			IyAcOe5KuPB.RefreshFromDrawingRequested = () =>
			{
				SBgcuVsuYrc(hO1cSnhc9D7());
			};
			IyAcOe5KuPB.OverridesChanged = (IReadOnlyList<RebarScheduleRowItem> ireadOnlyList_0) =>
			{
				Document document = iktcOVEuLeN?.ActiveUIDocument?.Document;
				if (document != null)
				{
					ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(string.Empty, document, "STAIR");
					object obj;
					if (ireadOnlyList_0 != null)
					{
						obj = (ireadOnlyList_0 as IList<RebarScheduleRowItem>) ?? ireadOnlyList_0.ToList();
					}
					else
					{
						IList<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
						obj = list;
					}
					IList<RebarScheduleRowItem> ilist_ = (IList<RebarScheduleRowItem>)obj;
					shopDomainSyncState.ScheduleOverrides = ShopDomainSyncService.PcesN29V71f(ilist_, shopDomainSyncState.ScheduleOverrides);
					ShopDomainSyncService.txQsNhpcOuh(string.Empty, document, shopDomainSyncState);
				}
			};
			IyAcOe5KuPB.ResetOverridesRequested = () =>
			{
				Document document = iktcOVEuLeN?.ActiveUIDocument?.Document;
				if (document != null)
				{
					ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(string.Empty, document, "STAIR");
					shopDomainSyncState.ScheduleOverrides?.Clear();
					ShopDomainSyncService.txQsNhpcOuh(string.Empty, document, shopDomainSyncState);
				}
				SBgcuVsuYrc(hO1cSnhc9D7());
			};
			IyAcOe5KuPB.ExportRevitScheduleRequested = (Window window_0, ScheduleExportRequest scheduleExportRequest_0) =>
			{
				zGvc5tfvfOx(scheduleExportRequest_0);
			};
			IyAcOe5KuPB.UpdateRevitScheduleSheetsRequested = (Window window_0) =>
			{
				IyAcOe5KuPB.ExportRevitScheduleDraftingCommand?.Execute(window_0);
			};
			if (StairScheduleManagerView != null)
			{
				((FrameworkElement)StairScheduleManagerView).DataContext = IyAcOe5KuPB;
			}
			O29c7pG7rFS = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds(110.0)
			};
			O29c7pG7rFS.Tick += (object? sender, EventArgs e) =>
			{
				O29c7pG7rFS.Stop();
				Calculate();
			};
			VK8c7tl1Cr1 = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds(90.0)
			};
			VK8c7tl1Cr1.Tick += (object? sender, EventArgs e) =>
			{
				VK8c7tl1Cr1.Stop();
				object mainTabControl = MainTabControl;
				if (mainTabControl != null && ((Selector)mainTabControl).SelectedIndex == 1)
				{
					ThFc5I38UGs(hO1cSnhc9D7());
				}
				else
				{
					object mainTabControl2 = MainTabControl;
					if (mainTabControl2 != null && ((Selector)mainTabControl2).SelectedIndex == 2)
					{
						SBgcuVsuYrc(hO1cSnhc9D7());
					}
				}
			};
			q2VcuQ6yZjC = ExternalEvent.Create(EPjcuwwScGQ);
			EPjcuwwScGQ.Completed = (bool bool_35, string string_30) =>
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					oeWcSxV0Lnp(bool_35, string_30);
				}));
			};
			EPjcuwwScGQ.Rebar3DCompleted = (bool bool_35, string string_30) =>
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					WindowState = WindowState.Normal;
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = string_30;
					}
				}));
			};
			EPjcuwwScGQ.ReadCompleted = (StairLayout stairLayout_0, string string_30) =>
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					d2ncSiNqrdE(stairLayout_0, string_30);
				}));
			};
			EPjcuwwScGQ.DetailPlanReadCompleted = (StairImportedPlan stairImportedPlan_1, string string_30) =>
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					MrqcSCUZG2E(stairImportedPlan_1, string_30);
				}));
			};
			EPjcuwwScGQ.DcnProfilePicked = (List<Stair2DDcnSegment> list_14, string string_30) =>
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					JpRc882goD9(list_14, string_30);
				}));
			};
			APYcyESJrc5();
			B6Bcyt77ChZ();
			mWZcSl46s4N();
			BmwcyB1cerF();
			jU2cyTDY7BC();
		}
		finally
		{
			oT9cOn6tqVj = false;
		}
		Calculate();
		aXIcyegIXg3();
	}

	private void aXIcyegIXg3()
	{
		try
		{
			UIDocument uIDocument = iktcOVEuLeN?.ActiveUIDocument;
			Document document = uIDocument?.Document;
			if (document == null)
			{
				return;
			}
			foreach (ElementId elementId in uIDocument.Selection.GetElementIds())
			{
				if (document.GetElement(elementId) is FamilyInstance { Symbol: not null } familyInstance && StairDesignDataSerializer.jQEc40UXqlH(familyInstance.Symbol, out var vhuFOwTVNoCaN7jEGYxK_, out var string_) && vhuFOwTVNoCaN7jEGYxK_ != null)
				{
					EPjcuwwScGQ.LastCreatedStairId = familyInstance.Id;
					d2ncSiNqrdE(vhuFOwTVNoCaN7jEGYxK_, string_);
					return;
				}
			}
			FamilyInstance familyInstance2 = null;
			StairLayout stairLayout2 = null;
			string string_2 = null;
			long num = -1L;
			foreach (Element item in new FilteredElementCollector(document).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_GenericModel))
			{
				if (item is FamilyInstance { Symbol: not null } familyInstance3 && StairDesignDataSerializer.jQEc40UXqlH(familyInstance3.Symbol, out var stairLayout_2, out var string_3) && stairLayout_2 != null)
				{
					long num2 = familyInstance3.Id.bqynAg4Pog4() + ((stairLayout_2.FloorToFloorMm < 3500.0) ? 0L : 100000000L);
					if (num2 > num)
					{
						num = num2;
						familyInstance2 = familyInstance3;
						stairLayout2 = stairLayout_2;
						string_2 = string_3;
					}
				}
			}
			if (familyInstance2 != null && stairLayout2 != null)
			{
				EPjcuwwScGQ.LastCreatedStairId = familyInstance2.Id;
				d2ncSiNqrdE(stairLayout2, string_2);
			}
		}
		catch
		{
		}
	}

	private void CDjcyllcSWp()
	{
		if (hrRcOCcGJKg == null && TreadBox != null && ((FrameworkElement)TreadBox).Parent is StackPanel stackPanel)
		{
			TextBlock textBlock = new TextBlock
			{
				Text = "Bậc cuối đỉnh thang",
				Margin = new Thickness(0.0, 0.0, 0.0, 2.0)
			};
			if (TryFindResource("CaptionTextStyle") is Style style)
			{
				textBlock.Style = style;
			}
			WuocOi9dLDf = new System.Windows.Controls.ComboBox
			{
				Name = "TopStepModeCombo",
				Height = 26.0,
				VerticalContentAlignment = VerticalAlignment.Center,
				Padding = new Thickness(6.0, 2.0, 6.0, 2.0)
			};
			WuocOi9dLDf.Items.Add(new ComboBoxItem
			{
				Content = "Dầm/sàn đỉnh là 1 bậc (Trừ 1 mặt bậc cuối)"
			});
			WuocOi9dLDf.Items.Add(new ComboBoxItem
			{
				Content = "Bậc cuối cùng mặt sàn (Không trừ bậc)"
			});
			WuocOi9dLDf.SelectedIndex = 0;
			WuocOi9dLDf.SelectionChanged += HgCcy4nvw8V;
			hrRcOCcGJKg = new StackPanel
			{
				Name = "TopStepModePanel",
				Margin = new Thickness(0.0, 0.0, 0.0, 5.0)
			};
			hrRcOCcGJKg.Children.Add(textBlock);
			hrRcOCcGJKg.Children.Add(WuocOi9dLDf);
			int num = stackPanel.Children.IndexOf((UIElement)TreadBox);
			if (num < 0 || num + 1 > stackPanel.Children.Count)
			{
				stackPanel.Children.Add(hrRcOCcGJKg);
			}
			else
			{
				stackPanel.Children.Insert(num + 1, hrRcOCcGJKg);
			}
		}
	}

	private void tFKcyMcUSbj()
	{
		if (!n8fcOs9CLGN)
		{
			n8fcOs9CLGN = true;
			RkIcyZiIaYO(iktcOVEuLeN);
		}
	}

	private void bPecy9vTc1r()
	{
		if (!mHUcOHARkTw)
		{
			mHUcOHARkTw = true;
			ODYcyhiHmV1(iktcOVEuLeN);
		}
	}

	private void DP1cyxuoUOQ()
	{
		if (!NslcOUpyHi3)
		{
			NslcOUpyHi3 = true;
			zqIc8jj5S8u(iktcOVEuLeN);
		}
		MZhcym4SOGJ();
	}

	private void MZhcym4SOGJ()
	{
		if (!dWxcOLVgTJa)
		{
			dWxcOLVgTJa = true;
			Pn1c8ynMSgh(iktcOVEuLeN);
		}
	}

	private void faAcyj9liyg(object sender, RoutedEventArgs e)
	{
		DispatcherTimer o29c7pG7rFS = O29c7pG7rFS;
		if (o29c7pG7rFS != null)
		{
			o29c7pG7rFS.Stop();
		}
		Calculate();
	}

	private void Input_TextChanged(object sender, RoutedEventArgs e)
	{
		if (!oT9cOn6tqVj && !POIcuuwQNlB)
		{
			if (O29c7pG7rFS != null)
			{
				O29c7pG7rFS.Stop();
				O29c7pG7rFS.Start();
			}
			else
			{
				Calculate();
			}
		}
	}

	private void SD3cyNWNExu(object sender, RoutedEventArgs e)
	{
		if (ZigzagThicknessBox != null)
		{
			object zigzagThicknessBox = ZigzagThicknessBox;
			object isZigzagCheckBox = IsZigzagCheckBox;
			((UIElement)zigzagThicknessBox).Visibility = ((isZigzagCheckBox == null || ((System.Windows.Controls.Primitives.ToggleButton)isZigzagCheckBox).IsChecked != true) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
		jU2cyTDY7BC();
		Calculate();
	}

	private void gFecyccZ1vu(object sender, SelectionChangedEventArgs e)
	{
		if (FlightCountBox != null)
		{
			int num = ((Selector)PresetCombo)?.SelectedIndex ?? 0;
			if (num != 6 || qplcu5B7ySW == null)
			{
				LabeledTextBox flightCountBox = FlightCountBox;
				string text;
				if (num != 0)
				{
					text = ((num != 4 && num != 5) ? "2" : "3");
				}
				else
				{
					text = "1";
				}
				flightCountBox.Text = text;
			}
			else
			{
				int val = Math.Max(StairSectionBuilder.UX7cqOR1NtI(qplcu5B7ySW, 165.0, qplcu5B7ySW.SourceTreadFinishMm).Count, Math.Max(qplcu5B7ySW.SourceFlightCount, qplcu5B7ySW.EstimateFlightCount()));
				FlightCountBox.Text = Math.Max(1, val).ToString(CultureInfo.InvariantCulture);
			}
			if (!POIcuuwQNlB && num != 6)
			{
				qplcu5B7ySW = null;
			}
			CuEcyo5trpC();
			mWZcSl46s4N();
			APYcyESJrc5();
			B6Bcyt77ChZ();
			BmwcyB1cerF();
			jU2cyTDY7BC();
			Calculate();
		}
	}

	private void jU2cyTDY7BC()
	{
		if (TypeNameBox == null || POIcuuwQNlB)
		{
			return;
		}
		string text = ((LabeledTextBox)TypeNameBox).Text;
		object obj;
		if (text == null)
		{
			obj = null;
		}
		else
		{
			obj = text.Trim();
			if (obj != null)
			{
				goto IL_0059;
			}
		}
		obj = string.Empty;
		goto IL_0059;
		IL_0059:
		string text2 = (string)obj;
		if (string.IsNullOrWhiteSpace(text2) || string.Equals(text2, wy2cuyILoX2, StringComparison.Ordinal))
		{
			StairLayout stairLayout2 = hO1cSnhc9D7();
			stairLayout2.TypeNameOverride = string.Empty;
			string text3 = StairFamilyBuilder.u51cK8Q4SKK(stairLayout2);
			((LabeledTextBox)TypeNameBox).Text = text3;
			wy2cuyILoX2 = text3;
		}
	}

	private void cnqcy37b0Vr(object sender, SelectionChangedEventArgs e)
	{
		APYcyESJrc5();
		Calculate();
	}

	private void RkIcyZiIaYO(UIApplication uiapplication_1)
	{
		bPKcurZcWU6 = true;
		try
		{
			VRTcu6Amg9u = NativeStairOptionsLoader.K9GcYlQMRoV(uiapplication_1);
			((ItemsControl)NativeBaseLevelCombo).ItemsSource = VRTcu6Amg9u.Levels;
			((ItemsControl)NativeTopLevelCombo).ItemsSource = VRTcu6Amg9u.Levels;
			((ItemsControl)NativeStairTypeCombo).ItemsSource = VRTcu6Amg9u.StairTypes;
			((ItemsControl)NativeRunTypeCombo).ItemsSource = VRTcu6Amg9u.RunTypes;
			((ItemsControl)NativeLandingTypeCombo).ItemsSource = VRTcu6Amg9u.LandingTypes;
			((ItemsControl)NativeRailingCombo).ItemsSource = VRTcu6Amg9u.RailingChoices;
			lwDcyPpINcL(NativeBaseLevelCombo, VRTcu6Amg9u.SuggestedBaseLevelId);
			lwDcyPpINcL(NativeTopLevelCombo, VRTcu6Amg9u.SuggestedTopLevelId);
			if (((ItemsControl)NativeStairTypeCombo).Items.Count > 0)
			{
				((Selector)NativeStairTypeCombo).SelectedIndex = 0;
			}
			if (((ItemsControl)NativeRunTypeCombo).Items.Count > 0)
			{
				((Selector)NativeRunTypeCombo).SelectedIndex = 0;
			}
			if (((ItemsControl)NativeLandingTypeCombo).Items.Count > 0)
			{
				((Selector)NativeLandingTypeCombo).SelectedIndex = 0;
			}
			if (((ItemsControl)NativeRailingCombo).Items.Count > 0)
			{
				((Selector)NativeRailingCombo).SelectedIndex = 0;
			}
			l2mcybKfJl8();
		}
		catch (Exception ex)
		{
			VRTcu6Amg9u = new NativeStairRevitOptions();
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Không đọc được danh mục thang Revit: " + ex.Message;
			}
		}
		finally
		{
			bPKcurZcWU6 = false;
		}
	}

	private static void lwDcyPpINcL(object object_16, ElementId elementId_0)
	{
		if (object_16 == null || elementId_0 == null)
		{
			return;
		}
		int num = elementId_0.bqynAg4Pog4();
		for (int i = 0; i < ((ItemsControl)object_16).Items.Count; i++)
		{
			if (((ItemsControl)object_16).Items[i] is NativeStairElementOption nativeStairElementOption2 && nativeStairElementOption2.Id != null && nativeStairElementOption2.Id.bqynAg4Pog4() == num)
			{
				((Selector)object_16).SelectedIndex = i;
				break;
			}
		}
	}

	private void QnHcyREAl3D(object sender, SelectionChangedEventArgs e)
	{
		if (oT9cOn6tqVj)
		{
			return;
		}
		bool isNativeStairMode;
		if (isNativeStairMode = IsNativeStairMode)
		{
			tFKcyMcUSbj();
		}
		if (isNativeStairMode && !shocu2K3aem)
		{
			if (FloorToFloorBox != null)
			{
				tkOcuIDHj9u = ((LabeledTextBox)FloorToFloorBox).Text;
			}
			Je8cyvXsd8r();
		}
		else if (!isNativeStairMode && shocu2K3aem && FloorToFloorBox != null)
		{
			((LabeledTextBox)FloorToFloorBox).Text = tkOcuIDHj9u;
		}
		shocu2K3aem = isNativeStairMode;
		BmwcyB1cerF();
		Calculate();
	}

	private void OlicyJgLEsa(object sender, SelectionChangedEventArgs e)
	{
		if (!bPKcurZcWU6)
		{
			Je8cyvXsd8r();
			Calculate();
		}
	}

	private void LjccyDs1MCY(object sender, SelectionChangedEventArgs e)
	{
		if (!bPKcurZcWU6)
		{
			l2mcybKfJl8();
			Calculate();
		}
	}

	private void l2mcybKfJl8()
	{
		if (((Selector)NativeStairTypeCombo)?.SelectedItem is NativeStairElementOption nativeStairElementOption2)
		{
			lwDcyPpINcL(NativeRunTypeCombo, nativeStairElementOption2.RelatedRunTypeId);
			lwDcyPpINcL(NativeLandingTypeCombo, nativeStairElementOption2.RelatedLandingTypeId);
		}
	}

	private void Je8cyvXsd8r()
	{
		if (((Selector)NativeBaseLevelCombo)?.SelectedItem is NativeStairElementOption nativeStairElementOption2 && ((Selector)NativeTopLevelCombo)?.SelectedItem is NativeStairElementOption nativeStairElementOption3 && FloorToFloorBox != null)
		{
			double num = nativeStairElementOption3.ElevationInternal - nativeStairElementOption2.ElevationInternal;
			if (num > 1E-09)
			{
				double double_ = UnitUtils.ConvertFromInternalUnits(num, UnitTypeId.Millimeters);
				((LabeledTextBox)FloorToFloorBox).Text = bgmcSeotpJd(double_);
			}
		}
	}

	private void BmwcyB1cerF()
	{
		if (NativeStairOptionsPanel != null && FloorToFloorBox != null)
		{
			bool isNativeStairMode = IsNativeStairMode;
			((UIElement)NativeStairOptionsPanel).Visibility = ((!isNativeStairMode) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			((UIElement)FloorToFloorBox).IsEnabled = !isNativeStairMode;
			if (WaistBox != null)
			{
				((UIElement)WaistBox).IsEnabled = !isNativeStairMode;
			}
			if (IsZigzagCheckBox != null)
			{
				((UIElement)IsZigzagCheckBox).IsEnabled = !isNativeStairMode;
			}
			if (ZigzagThicknessBox != null)
			{
				((UIElement)ZigzagThicknessBox).IsEnabled = !isNativeStairMode;
			}
			if (MortarBox != null)
			{
				((UIElement)MortarBox).IsEnabled = !isNativeStairMode;
			}
			if (TreadFinishBox != null)
			{
				((UIElement)TreadFinishBox).IsEnabled = !isNativeStairMode;
			}
			if (RiserFinishBox != null)
			{
				((UIElement)RiserFinishBox).IsEnabled = !isNativeStairMode;
			}
			if (NosingBox != null)
			{
				((UIElement)NosingBox).IsEnabled = !isNativeStairMode;
			}
			if (LandingBeamWidthBox != null)
			{
				((UIElement)LandingBeamWidthBox).IsEnabled = !isNativeStairMode;
			}
			if (LandingBeamHeightBox != null)
			{
				((UIElement)LandingBeamHeightBox).IsEnabled = !isNativeStairMode;
			}
			if (PickLandingBeamButton != null)
			{
				((UIElement)PickLandingBeamButton).IsEnabled = !isNativeStairMode;
			}
			if (ClearLandingBeamButton != null)
			{
				((UIElement)ClearLandingBeamButton).IsEnabled = !isNativeStairMode;
			}
			if (GenerateRfaButton != null)
			{
				((UIElement)GenerateRfaButton).Visibility = (isNativeStairMode ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			}
			if (TypeNameBox != null)
			{
				((UIElement)TypeNameBox).Visibility = (isNativeStairMode ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			}
			if (GeneratePrimaryText != null)
			{
				GeneratePrimaryText.Text = ((!isNativeStairMode) ? "Tạo & đặt trong Dự án" : "Tạo thang Revit");
			}
			if (GenerateAndLoadButton != null)
			{
				bool flag = !isNativeStairMode || NativeStairGeometryBuilder.mKDcYjS5ghf((StairPreset)Math.Max(0, ((Selector)PresetCombo)?.SelectedIndex ?? 0));
				bool flag2 = !isNativeStairMode || (VRTcu6Amg9u != null && VRTcu6Amg9u.Levels.Count >= 2 && VRTcu6Amg9u.StairTypes.Count > 0 && VRTcu6Amg9u.RunTypes.Count > 0 && VRTcu6Amg9u.LandingTypes.Count > 0);
				((UIElement)GenerateAndLoadButton).IsEnabled = flag & flag2;
				object generateAndLoadButton = GenerateAndLoadButton;
				string toolTip;
				if (isNativeStairMode)
				{
					toolTip = ((!flag) ? "Mẫu này chưa được hỗ trợ trong đợt tạo native Stair hiện tại" : "Chọn điểm đặt và tạo đối tượng Stairs native trong Project");
				}
				else
				{
					toolTip = "Tạo Family và nạp trực tiếp vào dự án Revit";
				}
				((FrameworkElement)generateAndLoadButton).ToolTip = toolTip;
			}
			Title = ((!isNativeStairMode) ? "HT Stair Family Designer" : "HT Architectural Stair Designer");
			mWZcSl46s4N();
		}
	}

	private NativeStairOptions kticyGFPGZ3()
	{
		tFKcyMcUSbj();
		NativeStairElementOption nativeStairElementOption2 = ((Selector)NativeBaseLevelCombo)?.SelectedItem as NativeStairElementOption;
		NativeStairElementOption nativeStairElementOption3 = ((Selector)NativeTopLevelCombo)?.SelectedItem as NativeStairElementOption;
		NativeStairElementOption nativeStairElementOption4 = ((Selector)NativeStairTypeCombo)?.SelectedItem as NativeStairElementOption;
		NativeStairElementOption nativeStairElementOption5 = ((Selector)NativeRunTypeCombo)?.SelectedItem as NativeStairElementOption;
		NativeStairElementOption nativeStairElementOption6 = ((Selector)NativeLandingTypeCombo)?.SelectedItem as NativeStairElementOption;
		StairRailingOption stairRailingOption = ((Selector)NativeRailingCombo)?.SelectedItem as StairRailingOption;
		NativeStairOptions nativeStairOptions2;
		object obj;
		if (nativeStairElementOption2 != null && nativeStairElementOption3 != null && nativeStairElementOption4 != null && nativeStairElementOption5 != null && nativeStairElementOption6 != null)
		{
			if (nativeStairElementOption3.ElevationInternal > nativeStairElementOption2.ElevationInternal + 1E-09)
			{
				nativeStairOptions2 = new NativeStairOptions();
				NativeStairRevitOptions vRTcu6Amg9u = VRTcu6Amg9u;
				if (vRTcu6Amg9u != null)
				{
					obj = vRTcu6Amg9u.DocumentTitle;
					if (obj != null)
					{
						goto IL_00e3;
					}
				}
				else
				{
					obj = null;
				}
				obj = string.Empty;
				goto IL_00e3;
			}
			throw new InvalidOperationException("Top Level phải cao hơn Base Level.");
		}
		throw new InvalidOperationException("Hãy chọn đầy đủ Level và các Type của thang Revit.");
		IL_00e3:
		nativeStairOptions2.DocumentTitle = (string)obj;
		nativeStairOptions2.BaseLevelId = nativeStairElementOption2.Id;
		nativeStairOptions2.TopLevelId = nativeStairElementOption3.Id;
		nativeStairOptions2.StairTypeId = nativeStairElementOption4.Id;
		nativeStairOptions2.RunTypeId = nativeStairElementOption5.Id;
		nativeStairOptions2.LandingTypeId = nativeStairElementOption6.Id;
		nativeStairOptions2.RailingMode = stairRailingOption?.Mode ?? NativeStairRailingMode.KeepDefault;
		object obj2;
		if (stairRailingOption != null)
		{
			obj2 = stairRailingOption.TypeId;
			if (obj2 != null)
			{
				goto IL_01ab;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = ElementId.InvalidElementId;
		goto IL_01ab;
		IL_01ab:
		nativeStairOptions2.RailingTypeId = (ElementId)obj2;
		return nativeStairOptions2;
	}

	private void ODYcyhiHmV1(UIApplication uiapplication_1)
	{
		try
		{
			X65cufQw8AB = StairRevitContextLoader.avAcd0oSHes(uiapplication_1);
			if (StairPlanTypeCombo != null)
			{
				((ItemsControl)StairPlanTypeCombo).ItemsSource = X65cufQw8AB.StructuralPlanTypes;
			}
			if (StairSectionTypeCombo != null)
			{
				((ItemsControl)StairSectionTypeCombo).ItemsSource = X65cufQw8AB.DetailViewTypes;
			}
			if (StairPlanTemplateCombo != null)
			{
				((ItemsControl)StairPlanTemplateCombo).ItemsSource = X65cufQw8AB.PlanTemplates;
			}
			if (StairSectionTemplateCombo != null)
			{
				((ItemsControl)StairSectionTemplateCombo).ItemsSource = X65cufQw8AB.SectionTemplates;
			}
			if (StairTextTypeCombo != null)
			{
				((ItemsControl)StairTextTypeCombo).ItemsSource = X65cufQw8AB.TextNoteTypes;
			}
			if (StairPathLineStyleCombo != null)
			{
				((ItemsControl)StairPathLineStyleCombo).ItemsSource = X65cufQw8AB.LineStyles;
			}
			if (StairPlanTypeCombo != null && ((ItemsControl)StairPlanTypeCombo).Items.Count > 0)
			{
				((Selector)StairPlanTypeCombo).SelectedIndex = 0;
			}
			if (StairSectionTypeCombo != null && ((ItemsControl)StairSectionTypeCombo).Items.Count > 0)
			{
				((Selector)StairSectionTypeCombo).SelectedIndex = 0;
			}
			if (StairTextTypeCombo != null && ((ItemsControl)StairTextTypeCombo).Items.Count > 0)
			{
				((Selector)StairTextTypeCombo).SelectedIndex = 0;
			}
			if (StairPathLineStyleCombo == null || ((ItemsControl)StairPathLineStyleCombo).Items.Count <= 0)
			{
				return;
			}
			int num = -1;
			for (int i = 0; i < X65cufQw8AB.LineStyles.Count; i++)
			{
				string text = X65cufQw8AB.LineStyles[i].Name.ToLowerInvariant();
				if (text.Contains("hidden") || text.Contains("overhead") || text.Contains("dut") || text.Contains("đứt"))
				{
					num = i;
					break;
				}
			}
			((Selector)StairPathLineStyleCombo).SelectedIndex = ((num >= 0) ? num : 0);
		}
		catch (Exception ex)
		{
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Không đọc được danh mục View Revit: " + ex.Message;
			}
		}
	}

	private StairViewCreationOptions hbJcywHugVd()
	{
		bPecy9vTc1r();
		StairViewCreationOptions stairViewCreationOptions2 = new StairViewCreationOptions();
		StairRevitContext x65cufQw8AB = X65cufQw8AB;
		object obj;
		if (x65cufQw8AB != null)
		{
			obj = x65cufQw8AB.DocumentTitle;
			if (obj != null)
			{
				goto IL_0026;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0026;
		IL_00cb:
		object obj2;
		stairViewCreationOptions2.SectionTemplateId = (ElementId)obj2;
		NamedElementIdOption obj3 = ((Selector)StairTextTypeCombo)?.SelectedItem as NamedElementIdOption;
		object obj4;
		if (obj3 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = obj3.Id;
			if (obj4 != null)
			{
				goto IL_00f2;
			}
		}
		obj4 = ElementId.InvalidElementId;
		goto IL_00f2;
		IL_011f:
		object obj5;
		stairViewCreationOptions2.PathLineStyleId = (ElementId)obj5;
		stairViewCreationOptions2.PlanScale = KAjcyrNqxhb(StairPlanScaleBox?.Text, 50);
		stairViewCreationOptions2.SectionScale = KAjcyrNqxhb(StairSectionScaleBox?.Text, 25);
		stairViewCreationOptions2.CropMarginMm = t0Ycy6Gpti2(StairCropMarginBox?.Text, 500.0);
		stairViewCreationOptions2.FarClipOffsetMm = t0Ycy6Gpti2(StairFarClipOffsetBox?.Text, 1500.0);
		stairViewCreationOptions2.TextOffsetMm = t0Ycy6Gpti2(StairTextOffsetBox?.Text, 250.0);
		stairViewCreationOptions2.PlanNamePattern = (string.IsNullOrWhiteSpace(StairPlanNamePatternBox?.Text) ? "MẶT BẰNG THANG {Level}" : StairPlanNamePatternBox.Text.Trim());
		stairViewCreationOptions2.SectionNamePattern = (string.IsNullOrWhiteSpace(StairSectionNamePatternBox?.Text) ? "THANG {Level} _ MC{Index}" : StairSectionNamePatternBox.Text.Trim());
		stairViewCreationOptions2.AddStepNumbers = ((System.Windows.Controls.Primitives.ToggleButton)AddStepNumbersCheckBox)?.IsChecked ?? true;
		stairViewCreationOptions2.AddStairPath = ((System.Windows.Controls.Primitives.ToggleButton)AddStairPathCheckBox)?.IsChecked ?? true;
		return stairViewCreationOptions2;
		IL_00f2:
		stairViewCreationOptions2.TextTypeId = (ElementId)obj4;
		NamedElementIdOption obj6 = ((Selector)StairPathLineStyleCombo)?.SelectedItem as NamedElementIdOption;
		if (obj6 != null)
		{
			obj5 = obj6.Id;
			if (obj5 != null)
			{
				goto IL_011f;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = ElementId.InvalidElementId;
		goto IL_011f;
		IL_0026:
		stairViewCreationOptions2.DocumentTitle = (string)obj;
		NamedElementIdOption obj7 = ((Selector)StairPlanTypeCombo)?.SelectedItem as NamedElementIdOption;
		object obj8;
		if (obj7 == null)
		{
			obj8 = null;
		}
		else
		{
			obj8 = obj7.Id;
			if (obj8 != null)
			{
				goto IL_0050;
			}
		}
		obj8 = ElementId.InvalidElementId;
		goto IL_0050;
		IL_0077:
		object obj9;
		stairViewCreationOptions2.SectionTypeId = (ElementId)obj9;
		NamedElementIdOption obj10 = ((Selector)StairPlanTemplateCombo)?.SelectedItem as NamedElementIdOption;
		object obj11;
		if (obj10 == null)
		{
			obj11 = null;
		}
		else
		{
			obj11 = obj10.Id;
			if (obj11 != null)
			{
				goto IL_00a1;
			}
		}
		obj11 = ElementId.InvalidElementId;
		goto IL_00a1;
		IL_00a1:
		stairViewCreationOptions2.PlanTemplateId = (ElementId)obj11;
		NamedElementIdOption obj12 = ((Selector)StairSectionTemplateCombo)?.SelectedItem as NamedElementIdOption;
		if (obj12 != null)
		{
			obj2 = obj12.Id;
			if (obj2 != null)
			{
				goto IL_00cb;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = ElementId.InvalidElementId;
		goto IL_00cb;
		IL_0050:
		stairViewCreationOptions2.FloorPlanTypeId = (ElementId)obj8;
		NamedElementIdOption obj13 = ((Selector)StairSectionTypeCombo)?.SelectedItem as NamedElementIdOption;
		if (obj13 == null)
		{
			obj9 = null;
		}
		else
		{
			obj9 = obj13.Id;
			if (obj9 != null)
			{
				goto IL_0077;
			}
		}
		obj9 = ElementId.InvalidElementId;
		goto IL_0077;
	}

	private void bp4cyQgY1Md(object sender, RoutedEventArgs e)
	{
		if (qplcu5B7ySW != null)
		{
			qplcu5B7ySW.ReverseDirection();
		}
		Calculate();
	}

	private static double t0Ycy6Gpti2(string string_30, double double_19)
	{
		if (!string.IsNullOrWhiteSpace(string_30))
		{
			string_30 = string_30.Trim().Replace(',', '.');
			if (double.TryParse(string_30, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			return double_19;
		}
		return double_19;
	}

	private static int KAjcyrNqxhb(string string_30, int int_11)
	{
		if (string.IsNullOrWhiteSpace(string_30))
		{
			return int_11;
		}
		string_30 = string_30.Trim();
		if (int.TryParse(string_30, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return int_11;
	}

	private void nF7cyXjsx85(object sender, SelectionChangedEventArgs e)
	{
		Calculate();
	}

	private void h1ocy0sWfQQ(object sender, RoutedEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		m4Qc1ev38dR = 1.0;
		YmFc1MZvuWF = default;
		try
		{
			SlScWixfAbl(hO1cSnhc9D7());
		}
		catch
		{
		}
	}

	private void MVMcy2ZC8LR(object sender, RoutedEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Xk5c1iDOU4i = 1.0;
		xAKc1lHFoym = default;
		try
		{
			qoscS2wnAsS(hO1cSnhc9D7());
		}
		catch
		{
		}
	}

	private void M1fcyfUCild(object sender, RoutedEventArgs e)
	{
		StairImportedPlan stairImportedPlan = qplcu5B7ySW;
		if ((stairImportedPlan != null && stairImportedPlan.IsValid) || (((Selector)PresetCombo)?.SelectedIndex ?? 0) != 6)
		{
			mC1cOMREp7d = !mC1cOMREp7d;
			if (PickLandingBeamButton != null)
			{
				((FrameworkElement)PickLandingBeamButton).Style = TryFindResource((!mC1cOMREp7d) ? "DefaultButtonStyle" : "PrimaryButtonStyle") as Style;
			}
			if (!mC1cOMREp7d)
			{
				StatusFooter.StatusText = $"Đã chọn {AcNcOlVH2fe.Count} đoạn dầm chiếu nghỉ.";
			}
			else
			{
				((Selector)MainTabControl).SelectedIndex = 0;
				if (Plan3DSubTabControl != null)
				{
					((Selector)Plan3DSubTabControl).SelectedIndex = 0;
				}
				if (ProfileViewModeCombo != null)
				{
					StairImportedPlan stairImportedPlan2 = qplcu5B7ySW;
					if (stairImportedPlan2 != null && stairImportedPlan2.IsValid)
					{
						((Selector)ProfileViewModeCombo).SelectedIndex = 1;
					}
				}
				StatusFooter.StatusText = "Nhấp vào các cạnh trên mặt bằng để đặt dầm. Nhấp lại vào cạnh đã chọn để bỏ. Bấm nút lần nữa để dừng.";
			}
			Calculate();
		}
		else
		{
			StatusFooter.StatusText = "Hãy đọc mặt bằng cầu thang trước khi chọn cạnh đặt dầm.";
		}
	}

	private void djDcyIZTR7v(object sender, RoutedEventArgs e)
	{
		AcNcOlVH2fe.Clear();
		StatusFooter.StatusText = "Đã xoá hết dầm chiếu nghỉ.";
		Calculate();
	}

	private void G35cyym4sBx(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
		if ((sender as System.Windows.Shapes.Line)?.Tag is int num && num >= 0 && num < z2ScO9FHfE1.Count)
		{
			StairImportedEdge UVRhnNm3Oci = z2ScO9FHfE1[num];
			StairLandingBeam stairLandingBeam = AcNcOlVH2fe.FirstOrDefault((StairLandingBeam beam) => IDPcySpV3EL(beam.Start, UVRhnNm3Oci.Start) && IDPcySpV3EL(beam.End, UVRhnNm3Oci.End));
			if (stairLandingBeam != null)
			{
				AcNcOlVH2fe.Remove(stairLandingBeam);
				StatusFooter.StatusText = $"Đã bỏ 1 đoạn dầm. Còn {AcNcOlVH2fe.Count} đoạn.";
			}
			else
			{
				StairLayout stairLayout2 = hO1cSnhc9D7();
				AcNcOlVH2fe.Add(new StairLandingBeam
				{
					Start = UVRhnNm3Oci.Start,
					End = UVRhnNm3Oci.End,
					WidthMm = stairLayout2.LandingBeamWidthMm,
					HeightMm = stairLayout2.LandingBeamHeightMm,
					StructureTopMm = UVRhnNm3Oci.StructureTopMm,
					OutwardX = UVRhnNm3Oci.OutwardX,
					OutwardY = UVRhnNm3Oci.OutwardY,
					TopProfile = UVRhnNm3Oci.TopProfile
				});
				StatusFooter.StatusText = $"Đã đặt {AcNcOlVH2fe.Count} đoạn dầm chiếu nghỉ.";
			}
			Calculate();
		}
	}

	private static bool IDPcySpV3EL(StairPlanPoint stairPlanPoint_3, StairPlanPoint stairPlanPoint_4)
	{
		if (Math.Abs(stairPlanPoint_3.X - stairPlanPoint_4.X) >= 0.5)
		{
			return false;
		}
		return Math.Abs(stairPlanPoint_3.Y - stairPlanPoint_4.Y) < 0.5;
	}

	private void iujcyWN1feR(object sender, SelectionChangedEventArgs e)
	{
		if (PlanPreviewCanvas == null)
		{
			return;
		}
		bool flag;
		if (!(flag = (((Selector)ProfileViewModeCombo)?.SelectedIndex ?? 0) == 0))
		{
			if (RJycuEtqPnr && sVRcu4kwSe0.Count > 0)
			{
				dsvcu1APRAE = true;
				if (ProfileViewModeCombo != null && ((Selector)ProfileViewModeCombo).SelectedIndex != 0)
				{
					((Selector)ProfileViewModeCombo).SelectedIndex = 0;
				}
				StatusFooter.StatusText = "Polygon chiếu nghỉ chưa khép kín. Click điểm đầu/Enter để hoàn tất hoặc ESC để hủy.";
				return;
			}
			if (Xsbcu7t6c6c)
			{
				dsvcu1APRAE = true;
				if (ProfileViewModeCombo != null && ((Selector)ProfileViewModeCombo).SelectedIndex != 0)
				{
					((Selector)ProfileViewModeCombo).SelectedIndex = 0;
				}
				StatusFooter.StatusText = "Profile gốc đã thay đổi. Hãy bấm Dựng lại trước khi xem kết quả.";
				return;
			}
			bool num = qplcu5B7ySW?.IsValid ?? false;
			bool flag2 = num;
			if (!num)
			{
				flag2 = QeRcy5RlDp4();
			}
			if (!flag2)
			{
				string text = StatusFooter?.StatusText;
				dsvcu1APRAE = true;
				if (ProfileViewModeCombo != null && ((Selector)ProfileViewModeCombo).SelectedIndex != 0)
				{
					((Selector)ProfileViewModeCombo).SelectedIndex = 0;
				}
				if (string.IsNullOrWhiteSpace(text))
				{
					text = "Profile nhận diện chưa hợp lệ. Hãy kiểm tra và phân loại profile gốc trước.";
				}
				StatusFooter.StatusText = text;
				return;
			}
		}
		dsvcu1APRAE = flag;
		jfGcykH1TVO();
		qoscS2wnAsS(hO1cSnhc9D7());
	}

	private void TbGcy8nmlra(object sender, RoutedEventArgs e)
	{
		StairRawProfile stairRawProfile = qplcu5B7ySW?.RawProfile;
		Button button = sender as Button;
		if (!Enum.TryParse<StairRawProfileKind>(button?.Tag?.ToString(), out var result))
		{
			return;
		}
		if (result != StairRawProfileKind.LandingBoundary)
		{
			if (stairRawProfile != null && LaucuqeVwbH.Count != 0)
			{
				RJycuEtqPnr = false;
				sVRcu4kwSe0.Clear();
				YpocuoLDuUC = null;
				LYMcudn2sBh = result;
				iMacup9CDem = null;
				tqGcyCqahFo(button);
				List<StairRawProfileSegment> list = zE2cy1mHmcA(stairRawProfile, LaucuqeVwbH);
				foreach (StairRawProfileSegment item in list)
				{
					item.Kind = result;
				}
				if (list.Count > 0)
				{
					Xsbcu7t6c6c = true;
				}
				StatusFooter.StatusText = ((list.Count > 0) ? ($"Đã gán {list.Count} đường thành {A3TcyKXgHBS(result)}. " + "Bấm tiếp đường khác để gán, ESC để thoát.") : ("Đang gán: " + A3TcyKXgHBS(result) + ". Bấm vào đường để gán, ESC để thoát."));
				qoscS2wnAsS(hO1cSnhc9D7());
			}
			else
			{
				RJycuEtqPnr = false;
				sVRcu4kwSe0.Clear();
				YpocuoLDuUC = null;
				StatusFooter.StatusText = "Chọn đường trên profile gốc trước khi gán loại. Giữ Shift để quét cả dải, Ctrl để thêm/bớt từng đường.";
			}
		}
		else if (stairRawProfile == null || !stairRawProfile.IsValid)
		{
			StatusFooter.StatusText = "Chưa có Profile gốc để vẽ polygon chiếu nghỉ.";
		}
		else
		{
			LYMcudn2sBh = null;
			iMacup9CDem = null;
			RJycuEtqPnr = true;
			sVRcu4kwSe0.Clear();
			YpocuoLDuUC = null;
			LaucuqeVwbH.Clear();
			tqGcyCqahFo(button);
			StatusFooter.StatusText = "Vẽ chiếu nghỉ: click lần lượt các đỉnh. Click lại điểm đầu hoặc Enter để khép kín; Backspace bỏ điểm cuối; ESC hủy.";
			qoscS2wnAsS(hO1cSnhc9D7());
		}
	}

	private bool QeRcy5RlDp4(bool bool_35 = false)
	{
		StairImportedPlan stairImportedPlan = qplcu5B7ySW;
		if (stairImportedPlan?.RawProfile == null || !stairImportedPlan.RawProfile.IsValid)
		{
			return false;
		}
		if (stairImportedPlan.SourceKind == StairImportedPlanSource.RevitStair && stairImportedPlan.IsValid && !stairImportedPlan.UsesRawProfileRecognition && !bool_35)
		{
			return false;
		}
		if (!StairPlanImporter.cPsc47j0ybV(stairImportedPlan, out var string_))
		{
			StatusFooter.StatusText = string_;
			return false;
		}
		stairImportedPlan.UsesRawProfileRecognition = true;
		Xsbcu7t6c6c = false;
		uZOcuzqc3QO.Clear();
		dUHcutdFgvX = -1;
		StatusFooter.StatusText = string_;
		return true;
	}

	private void Cxscyux2h3t(object sender, RoutedEventArgs e)
	{
		StairRawProfile stairRawProfile = qplcu5B7ySW?.RawProfile;
		if (stairRawProfile == null || LaucuqeVwbH.Count == 0)
		{
			StatusFooter.StatusText = "Chọn cạnh chiếu nghỉ (hoặc cạnh bất kỳ) rồi bấm nút này để thêm đường chia bậc trùng vị trí.";
			return;
		}
		List<StairRawProfileSegment> list = stairRawProfile.Segments.Where((StairRawProfileSegment stairRawProfileSegment_0) => LaucuqeVwbH.Contains(stairRawProfileSegment_0.Id)).ToList();
		int num = 0;
		foreach (StairRawProfileSegment C1ohnTawaWK in list)
		{
			if (!stairRawProfile.Segments.Any((StairRawProfileSegment segment) => segment.Kind == StairRawProfileKind.Riser && IDPcySpV3EL(segment.Start, C1ohnTawaWK.Start) && IDPcySpV3EL(segment.End, C1ohnTawaWK.End)))
			{
				stairRawProfile.Segments.Add(new StairRawProfileSegment
				{
					SourceUniqueId = C1ohnTawaWK.SourceUniqueId,
					OriginalKind = StairRawProfileKind.Riser,
					Kind = StairRawProfileKind.Riser,
					Start = new StairPlanPoint(C1ohnTawaWK.Start.X, C1ohnTawaWK.Start.Y),
					End = new StairPlanPoint(C1ohnTawaWK.End.X, C1ohnTawaWK.End.Y)
				});
				num++;
			}
		}
		if (num > 0)
		{
			Xsbcu7t6c6c = true;
		}
		StatusFooter.StatusText = ((num != 0) ? $"Đã thêm {num} đường chia bậc trùng cạnh đã chọn. Bấm Dựng lại để cập nhật kết quả." : "Các cạnh đã chọn đều đã có đường chia bậc trùng vị trí.");
		qoscS2wnAsS(hO1cSnhc9D7());
	}

	private static List<StairRawProfileSegment> zE2cy1mHmcA(StairRawProfile stairRawProfile_0, IReadOnlyCollection<string> ireadOnlyCollection_0)
	{
		List<StairRawProfileSegment> XojhnRHue7Z = stairRawProfile_0.Segments.Where((StairRawProfileSegment segment) => ireadOnlyCollection_0.Contains(segment.Id)).ToList();
		return stairRawProfile_0.Segments.Where((StairRawProfileSegment segment) => ireadOnlyCollection_0.Contains(segment.Id) || XojhnRHue7Z.Any((StairRawProfileSegment selected) => selected.Kind == segment.Kind && !string.IsNullOrEmpty(selected.SourceUniqueId) && string.Equals(selected.SourceUniqueId, segment.SourceUniqueId, StringComparison.Ordinal))).ToList();
	}

	private string N1Gcy7wqMsc(StairRawProfileSegment stairRawProfileSegment_0)
	{
		StairRawProfile stairRawProfile = qplcu5B7ySW?.RawProfile;
		if (stairRawProfile == null || LaucuqeVwbH.Count == 0)
		{
			return string.Empty;
		}
		List<StairRawProfileSegment> list = stairRawProfile.Segments.Where((StairRawProfileSegment stairRawProfileSegment) => LaucuqeVwbH.Contains(stairRawProfileSegment.Id)).ToList();
		if (list.Count != 0)
		{
			double value = list.Sum((StairRawProfileSegment segment) => segment.LengthMm);
			int num = list.Select((StairRawProfileSegment segment) => (!string.IsNullOrEmpty(segment.SourceUniqueId)) ? $"{(int)segment.Kind}|{segment.SourceUniqueId}" : segment.Id).Distinct(StringComparer.Ordinal).Count();
			string value2 = ((stairRawProfileSegment_0 != null) ? A3TcyKXgHBS(stairRawProfileSegment_0.Kind) : "đường");
			if (num <= 1)
			{
				if (list.Count <= 1)
				{
					return $"Đã chọn {value2}, dài {value:N0} mm.";
				}
				return $"Đã chọn {value2} — cung gồm {list.Count} đoạn, dài {value:N0} mm.";
			}
			return $"Đã chọn {num} đường, tổng dài {value:N0} mm.";
		}
		return string.Empty;
	}

	private static List<string> j3EcyOjENC8(StairRawProfile stairRawProfile_0, string string_30)
	{
		List<string> result = new List<string> { string_30 };
		StairRawProfileSegment k9ohnG1fppD = stairRawProfile_0?.Segments?.FirstOrDefault((StairRawProfileSegment segment) => string.Equals(segment.Id, string_30, StringComparison.Ordinal));
		if (k9ohnG1fppD == null || string.IsNullOrEmpty(k9ohnG1fppD.SourceUniqueId))
		{
			return result;
		}
		return (from segment in stairRawProfile_0.Segments
			where segment.Kind == k9ohnG1fppD.Kind && string.Equals(segment.SourceUniqueId, k9ohnG1fppD.SourceUniqueId, StringComparison.Ordinal)
			select segment.Id).ToList();
	}

	private void BLocyqeBhu7()
	{
		StairRawProfile stairRawProfile = qplcu5B7ySW?.RawProfile;
		if (stairRawProfile == null || LaucuqeVwbH.Count == 0)
		{
			return;
		}
		List<StairRawProfileSegment> list = zE2cy1mHmcA(stairRawProfile, LaucuqeVwbH);
		LaucuqeVwbH.Clear();
		foreach (StairRawProfileSegment item in list)
		{
			LaucuqeVwbH.Add(item.Id);
		}
	}

	private void xNicyg01lts(object sender, RoutedEventArgs e)
	{
		StairRawProfile stairRawProfile = qplcu5B7ySW?.RawProfile;
		if (stairRawProfile != null)
		{
			stairRawProfile.Segments.RemoveAll((StairRawProfileSegment segment) => (segment.SourceUniqueId ?? string.Empty).StartsWith("manual-landing:", StringComparison.Ordinal));
			stairRawProfile.ResetClassification();
			sVRcu4kwSe0.Clear();
			YpocuoLDuUC = null;
			Xsbcu7t6c6c = true;
			LAscuO4lBDE = string.Empty;
			StatusFooter.StatusText = "Đã khôi phục phân loại ban đầu của profile Revit.";
			qoscS2wnAsS(hO1cSnhc9D7());
		}
	}

	private void yhvcyaKeePn(object sender, RoutedEventArgs e)
	{
		StairRawProfile stairRawProfile = qplcu5B7ySW?.RawProfile;
		if (stairRawProfile == null || !stairRawProfile.IsValid)
		{
			StatusFooter.StatusText = "Chưa có profile gốc để kiểm tra.";
		}
		else if (!RJycuEtqPnr || sVRcu4kwSe0.Count <= 0)
		{
			G4gcyiWGXTh();
			if (QeRcy5RlDp4(bool_35: true))
			{
				int num = stairRawProfile.Count(StairRawProfileKind.RunBoundary);
				int num2 = stairRawProfile.Count(StairRawProfileKind.Riser);
				int num3 = stairRawProfile.Count(StairRawProfileKind.StairPath);
				int value = stairRawProfile.Count(StairRawProfileKind.LandingBoundary);
				int num4 = stairRawProfile.Count(StairRawProfileKind.Unclassified);
				int num5 = Enumerable.Count(stairRawProfile.Segments, (StairRawProfileSegment segment) => segment.LengthMm < 1.0);
				string value2 = ((num4 <= 0 && num5 <= 0 && num >= 2 && num2 >= 2 && num3 >= 1) ? "Profile gốc hợp lệ để chuyển sang bước nhận diện" : "Cần hiệu chỉnh");
				int value3 = (from segment in stairRawProfile.Segments
					where !string.IsNullOrEmpty(segment.SourceRunUniqueId)
					select segment.SourceRunUniqueId).Distinct(StringComparer.Ordinal).Count();
				string text = (qplcu5B7ySW.IsValid ? $" Nhận diện: {value3} Run Revit, {qplcu5B7ySW.SourceFlightCount} vế, {qplcu5B7ySW.LandingIntervalIndices.Count} chiếu nghỉ ({qplcu5B7ySW.FootprintLandingCount} suy ra từ footprint Run), {qplcu5B7ySW.WinderIntervalIndices.Count} bậc rẻ quạt." : " Chưa dựng được profile nhận diện.");
				StatusFooter.StatusText = $"{value2}: Boundary {num}, Riser {num2}, Path {num3}, Landing {value}, chưa phân loại {num4}, đường quá ngắn {num5}." + text;
				dsvcu1APRAE = false;
				if (ProfileViewModeCombo != null)
				{
					((Selector)ProfileViewModeCombo).SelectedIndex = 1;
				}
			}
		}
		else
		{
			StatusFooter.StatusText = "Polygon chiếu nghỉ chưa khép kín. Click điểm đầu/Enter để hoàn tất hoặc ESC để hủy.";
		}
	}

	private static string A3TcyKXgHBS(StairRawProfileKind stairRawProfileKind_0)
	{
		return stairRawProfileKind_0 switch
		{
			StairRawProfileKind.LandingBoundary => "Biên chiếu nghỉ", 
			StairRawProfileKind.RunBoundary => "Biên Run", 
			StairRawProfileKind.Riser => "Riser", 
			StairRawProfileKind.StairPath => "Stair Path", 
			_ => "Chưa phân loại", 
		};
	}

	private void APYcyESJrc5()
	{
		if (InputModeCombo == null || RiserBox == null)
		{
			return;
		}
		int selectedIndex = ((Selector)InputModeCombo).SelectedIndex;
		int num = Math.Max(1, zwmcScGlo2j(FlightCountBox?.Text));
		int num2 = ((Selector)PresetCombo)?.SelectedIndex ?? 0;
		bool flag = num2 == 4 || num2 == 5;
		((UIElement)RiserBox).Visibility = ((selectedIndex != 0) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		((UIElement)Flight1RisersBox).Visibility = ((selectedIndex != 1) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		((UIElement)Flight2RisersBox).Visibility = ((selectedIndex != 1 || num <= 1) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		((UIElement)Flight3RisersBox).Visibility = ((!((selectedIndex == 1) & flag)) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		((UIElement)Flight1LengthBox).Visibility = ((selectedIndex != 2) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		((UIElement)Flight2LengthBox).Visibility = ((selectedIndex != 2 || num <= 1) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		((UIElement)Flight3LengthBox).Visibility = ((!((selectedIndex == 2) & flag)) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		((UIElement)WinderStepBox).Visibility = ((num2 != 3) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		((UIElement)FirstWinderStepBox).Visibility = ((num2 != 4) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		((UIElement)SecondWinderStepBox).Visibility = ((num2 != 4) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		if (hrRcOCcGJKg != null)
		{
			int num3;
			if (num2 != 6)
			{
				num3 = 0;
			}
			else
			{
				StairImportedPlan stairImportedPlan = qplcu5B7ySW;
				num3 = ((stairImportedPlan != null && stairImportedPlan.SourceKind == StairImportedPlanSource.RevitStair) ? 1 : 0);
			}
			bool flag2 = (byte)num3 != 0;
			hrRcOCcGJKg.Visibility = (flag2 ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
	}

	private void HgCcy4nvw8V(object sender, SelectionChangedEventArgs e)
	{
		if (!oT9cOn6tqVj && !POIcuuwQNlB)
		{
			Calculate();
		}
	}

	private void CuEcyo5trpC()
	{
		if (RawProfileToolsPanel == null)
		{
			return;
		}
		bool valueOrDefault = qplcu5B7ySW?.RawProfile?.IsValid == true;
		((UIElement)RawProfileToolsPanel).Visibility = ((!valueOrDefault) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		if (!valueOrDefault)
		{
			dsvcu1APRAE = false;
			LAscuO4lBDE = string.Empty;
			dUHcutdFgvX = -1;
			jfGcykH1TVO();
			if (PlanLegendText != null)
			{
				PlanLegendText.Text = "Cyan: Vế thang  •  Purple: Chiếu nghỉ & Bậc quạt  •  Đỏ/Cam: Dim  •  Mũi tên: Hướng đi lên  •  Số: Thứ tự bậc";
			}
		}
		else
		{
			jfGcykH1TVO();
		}
	}

	private void jfGcykH1TVO()
	{
		if (IntervalRoleToolsPanel != null)
		{
			bool flag = !dsvcu1APRAE && (qplcu5B7ySW?.IsValid ?? false);
			((UIElement)IntervalRoleToolsPanel).Visibility = ((!flag) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			if (IntervalRoleLabel != null)
			{
				TextBlock intervalRoleLabel = IntervalRoleLabel;
				string text;
				if (uZOcuzqc3QO.Count > 1)
				{
					text = $"{uZOcuzqc3QO.Count} ô:";
				}
				else
				{
					text = ((uZOcuzqc3QO.Count != 1) ? "Chọn ô (Shift: cả dải):" : $"Ô {uZOcuzqc3QO[0] + 1}:");
				}
				intervalRoleLabel.Text = text;
			}
			if (!flag)
			{
				dUHcutdFgvX = -1;
				uZOcuzqc3QO.Clear();
			}
		}
	}

	private static string uBAcyAO8D5B(StairImportedPlan.StairIntervalRole stairIntervalRole_0)
	{
		return stairIntervalRole_0 switch
		{
			StairImportedPlan.StairIntervalRole.Curved => "Cong (arc)", 
			StairImportedPlan.StairIntervalRole.Landing => "Chiếu nghỉ", 
			StairImportedPlan.StairIntervalRole.Winder => "Bậc rẻ quạt", 
			StairImportedPlan.StairIntervalRole.Step => "Bậc thường", 
			_ => "Tự động", 
		};
	}

	private static string bBFcyFJrgEH(StairImportedPlan stairImportedPlan_1, int int_11)
	{
		string text = ((stairImportedPlan_1.GetIntervalRole(int_11) != StairImportedPlan.StairIntervalRole.Auto) ? "đã gán" : "tự động");
		string text2;
		if (stairImportedPlan_1.IsLandingInterval(int_11))
		{
			text2 = "Chiếu nghỉ";
		}
		else if (stairImportedPlan_1.IsWinderInterval(int_11))
		{
			text2 = "Bậc rẻ quạt";
		}
		else
		{
			text2 = ((!stairImportedPlan_1.IsCurvedInterval(int_11)) ? "Bậc thường" : "Cong (arc)");
		}
		return text2 + " (" + text + ")";
	}

	private void sDncyYgag3H(object sender, MouseButtonEventArgs e)
	{
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Invalid comparison between Unknown and I4
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Invalid comparison between Unknown and I4
		if (!((sender as Polygon)?.Tag is int num))
		{
			return;
		}
		e.Handled = true;
		bool flag = (Keyboard.Modifiers & (ModifierKeys)4) == (ModifierKeys)4;
		bool flag2 = (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2;
		if (flag && dUHcutdFgvX >= 0)
		{
			int num2 = Math.Min(dUHcutdFgvX, num);
			int num3 = Math.Max(dUHcutdFgvX, num);
			uZOcuzqc3QO.Clear();
			for (int i = num2; i <= num3; i++)
			{
				uZOcuzqc3QO.Add(i);
			}
		}
		else if (!flag2)
		{
			uZOcuzqc3QO.Clear();
			uZOcuzqc3QO.Add(num);
			dUHcutdFgvX = num;
		}
		else
		{
			if (!uZOcuzqc3QO.Contains(num))
			{
				uZOcuzqc3QO.Add(num);
			}
			else
			{
				uZOcuzqc3QO.Remove(num);
			}
			dUHcutdFgvX = num;
		}
		StairImportedPlan stairImportedPlan = qplcu5B7ySW;
		if (!iMacup9CDem.HasValue || stairImportedPlan == null)
		{
			if (stairImportedPlan != null)
			{
				StatusFooter.StatusText = ((uZOcuzqc3QO.Count <= 1) ? $"Đã chọn khoảng {num + 1} — {bBFcyFJrgEH(stairImportedPlan, num)}." : ($"Đã chọn {uZOcuzqc3QO.Count} ô: " + string.Join(", ", from cell in uZOcuzqc3QO
					orderby cell
					select cell + 1)));
			}
			jfGcykH1TVO();
			qoscS2wnAsS(hO1cSnhc9D7());
			return;
		}
		foreach (int item in uZOcuzqc3QO)
		{
			stairImportedPlan.SetIntervalRole(item, iMacup9CDem.Value);
		}
		StatusFooter.StatusText = $"Đã gán {uZOcuzqc3QO.Count} ô: {bBFcyFJrgEH(stairImportedPlan, num)}. Bấm tiếp để gán, ESC để thoát.";
		jfGcykH1TVO();
		Calculate();
	}

	private void qZXcydBLFTc(object sender, RoutedEventArgs e)
	{
		StairImportedPlan plan = qplcu5B7ySW;
		if (plan != null && plan.IsValid)
		{
			Button button = sender as Button;
			if (!Enum.TryParse<StairImportedPlan.StairIntervalRole>(button?.Tag?.ToString(), out var result))
			{
				return;
			}
			iMacup9CDem = result;
			LYMcudn2sBh = null;
			tqGcyCqahFo(button);
			List<int> list = (from cell in uZOcuzqc3QO.Where((int cell) => cell >= 0 && cell < plan.IntervalCount).Distinct()
				orderby cell
				select cell).ToList();
			if (list.Count != 0)
			{
				foreach (int item in list)
				{
					plan.SetIntervalRole(item, result);
				}
				StatusFooter.StatusText = $"Đã gán {list.Count} ô: {bBFcyFJrgEH(plan, list[0])}. " + "Bấm tiếp để gán, ESC để thoát.";
				jfGcykH1TVO();
				Calculate();
			}
			else
			{
				StatusFooter.StatusText = "Đang gán: " + uBAcyAO8D5B(result) + ". Bấm vào ô để gán, ESC để thoát.";
			}
		}
		else
		{
			StatusFooter.StatusText = "Chưa có mặt bằng nhận diện để gán vai trò.";
		}
	}

	private void gSAcypOPKuX(object sender, RoutedEventArgs e)
	{
		StairImportedPlan plan = qplcu5B7ySW;
		if (plan != null && plan.IsValid)
		{
			List<int> list = (from cell in uZOcuzqc3QO.Where((int cell) => cell >= 0 && cell < plan.IntervalCount).Distinct()
				orderby cell descending
				select cell).ToList();
			if (list.Count == 0)
			{
				StatusFooter.StatusText = "Bấm chọn ô quay đầu cần tách trước.";
				return;
			}
			List<string> list2 = new List<string>();
			foreach (int item in list)
			{
				plan.SplitIntervalByDiagonal(item, out var message);
				list2.Add(message);
			}
			uZOcuzqc3QO.Clear();
			dUHcutdFgvX = -1;
			StatusFooter.StatusText = string.Join(" ", list2);
			jfGcykH1TVO();
			Calculate();
		}
		else
		{
			StatusFooter.StatusText = "Chưa có mặt bằng nhận diện để tách ô.";
		}
	}

	private void B6Bcyt77ChZ()
	{
		if (SectionSelectorCombo == null)
		{
			return;
		}
		int num = ((Selector)PresetCombo)?.SelectedIndex ?? 0;
		int selectedIndex = ((Selector)SectionSelectorCombo).SelectedIndex;
		((ItemsControl)SectionSelectorCombo).Items.Clear();
		switch (num)
		{
		case 4:
		case 5:
			((ItemsControl)SectionSelectorCombo).Items.Add("Mặt cắt 1-1 (Vế 1 & Chiếu nghỉ 1)");
			((ItemsControl)SectionSelectorCombo).Items.Add("Mặt cắt 2-2 (Vế 2 Giữa 2 Chiếu nghỉ)");
			((ItemsControl)SectionSelectorCombo).Items.Add("Mặt cắt 3-3 (Vế 3 & Chiếu nghỉ 2)");
			break;
		default:
			((ItemsControl)SectionSelectorCombo).Items.Add("Mặt cắt 1-1 (Vế 1 & Chiếu nghỉ)");
			((ItemsControl)SectionSelectorCombo).Items.Add("Mặt cắt 2-2 (Ngang Chiếu nghỉ & Bậc quạt)");
			((ItemsControl)SectionSelectorCombo).Items.Add("Mặt cắt 3-3 (Vế 2 & Chiếu nghỉ)");
			break;
		case 6:
			((ItemsControl)SectionSelectorCombo).Items.Add("Mặt cắt triển khai theo tuyến mặt bằng đã nhập");
			if (qplcu5B7ySW != null && qplcu5B7ySW.IsValid)
			{
				List<StairSectionBuilder.NajRTRhL3NXQFKk4gihb> list = StairSectionBuilder.UX7cqOR1NtI(qplcu5B7ySW, 165.0, qplcu5B7ySW.SourceTreadFinishMm);
				for (int i = 0; i < list.Count; i++)
				{
					((ItemsControl)SectionSelectorCombo).Items.Add($"Mặt cắt {i + 1}-{i + 1} (Vế {i + 1} — {list[i].RiserCount} bậc)");
				}
			}
			break;
		case 1:
			((ItemsControl)SectionSelectorCombo).Items.Add("Mặt cắt 1-1 (Vế 1 & Chiếu nghỉ)");
			((ItemsControl)SectionSelectorCombo).Items.Add("Mặt cắt 2-2 (Vế 2 & Chiếu nghỉ)");
			break;
		case 0:
			((ItemsControl)SectionSelectorCombo).Items.Add("Mặt cắt 1-1 (Vế thang & Chiếu nghỉ)");
			break;
		case 3:
			((ItemsControl)SectionSelectorCombo).Items.Add("Mặt cắt 1-1 (Vế 1 và vùng rẻ quạt)");
			((ItemsControl)SectionSelectorCombo).Items.Add("Mặt cắt 2-2 (Vế 2 và mặt chuyển tiếp)");
			((ItemsControl)SectionSelectorCombo).Items.Add("Mặt cắt triển khai theo đường đi lên");
			break;
		}
		((Selector)SectionSelectorCombo).SelectedIndex = Math.Max(0, Math.Min(selectedIndex, ((ItemsControl)SectionSelectorCombo).Items.Count - 1));
	}

	private void xaVcyzkoFv9(object sender, SelectionChangedEventArgs e)
	{
		if (!oT9cOn6tqVj && e.OriginalSource == Plan3DSubTabControl)
		{
			Calculate();
		}
	}

	private void MPgcSVxvKPe(object sender, SelectionChangedEventArgs e)
	{
		if (!oT9cOn6tqVj && e.OriginalSource == MainTabControl)
		{
			int num = ((Selector)MainTabControl)?.SelectedIndex ?? 0;
			r8lc5zZx0Nw(num);
			if (num == 1)
			{
				DP1cyxuoUOQ();
			}
			if (num == 1)
			{
				DP1cyxuoUOQ();
			}
			Calculate();
		}
	}

	private void Calculate()
	{
		if (oT9cOn6tqVj || POIcuuwQNlB)
		{
			return;
		}
		try
		{
			StairLayout stairLayout2 = hO1cSnhc9D7();
			string text = stairLayout2.Validate();
			IReadOnlyList<int> readOnlyList = stairLayout2.RuATVT3QXrT();
			IReadOnlyList<int> values = stairLayout2.UWLTV370J76();
			string text2;
			if (stairLayout2.Preset == StairPreset.ThreeFlightUWinder)
			{
				text2 = $"CN1: {stairLayout2.FirstWinderStepCount} bậc / CN2: {stairLayout2.SecondWinderStepCount} bậc";
			}
			else
			{
				text2 = ((stairLayout2.Preset != StairPreset.LShapeWinder) ? $"{Math.Max(0, readOnlyList.Count - 1)} bậc" : $"{stairLayout2.WinderStepCount} bậc rẻ quạt");
			}
			CalculationSummary.Text = string.Format(CultureInfo.InvariantCulture, "• Tổng số cổ bậc: {0}\n• Cổ bậc thực h = {1:N1} mm\n• Mặt bậc b = {2:N0} mm\n• Phân bổ cổ bậc: {3}\n• Mặt bậc thực vẽ: {4}\n• Chiếu nghỉ / rẻ quạt: {5}\n• Công thức 2h + b = {6:N0} mm {7}\n• Khẩu độ mặt bằng: {8:N0} x {9:N0} mm", stairLayout2.TotalRisers, stairLayout2.ActualRiserMm, stairLayout2.TreadMm, string.Join(" / ", readOnlyList), string.Join(" / ", values), text2, 2.0 * stairLayout2.ActualRiserMm + stairLayout2.TreadMm, (!string.IsNullOrEmpty(text)) ? ("- " + text) : "(Đạt)", stairLayout2.TotalWidthMm, stairLayout2.TotalDepthMm);
			if (stairLayout2.HasImportedPlan)
			{
				StairImportedPlan importedPlan = stairLayout2.ImportedPlan;
				CalculationSummary.Text += string.Format(CultureInfo.InvariantCulture, "\n• Nhận diện: {0} vế, {1} chiếu nghỉ ({2} suy ra từ footprint Run), {3} bậc rẻ quạt", Math.Max(StairSectionBuilder.UX7cqOR1NtI(importedPlan, stairLayout2.ActualRiserMm, stairLayout2.TreadFinishMm).Count, Math.Max(importedPlan.SourceFlightCount, importedPlan.EstimateFlightCount())), importedPlan.LandingIntervalIndices.Count, importedPlan.FootprintLandingCount, importedPlan.WinderIntervalIndices.Count);
			}
			if (!IsNativeStairMode && (!(stairLayout2.TreadFinishMm <= 0.0) || stairLayout2.RiserFinishMm > 0.0))
			{
				CalculationSummary.Text += string.Format(CultureInfo.InvariantCulture, "\n• Hoàn thiện: lát {0:N0} / ốp {1:N0} / mũi bậc {2:N0} mm\n• Cote kết cấu thấp hơn cote hoàn thiện: {0:N0} mm", stairLayout2.TreadFinishMm, stairLayout2.RiserFinishMm, stairLayout2.NosingLengthMm);
			}
			bool flag = !IsNativeStairMode || NativeStairGeometryBuilder.mKDcYjS5ghf(stairLayout2.Preset);
			StatusFooter statusFooter = StatusFooter;
			string statusText;
			if (flag)
			{
				if (string.IsNullOrEmpty(text))
				{
					statusText = (IsNativeStairMode ? "Thông số hợp lệ. Sẵn sàng tạo thang Revit." : "Thông số hợp lệ. Sẵn sàng tạo Family.");
				}
				else
				{
					statusText = text;
				}
			}
			else
			{
				statusText = "Mẫu này chưa được hỗ trợ khi tạo thang Revit native trong đợt hiện tại.";
			}
			statusFooter.StatusText = statusText;
			if (MainTabControl == null)
			{
				return;
			}
			switch (((Selector)MainTabControl).SelectedIndex)
			{
			case 2:
				SBgcuVsuYrc(stairLayout2);
				break;
			case -2:
				yF3cW6R1RLT(stairLayout2);
				break;
			case 0:
				if ((((Selector)Plan3DSubTabControl)?.SelectedIndex ?? 0) != 1)
				{
					qoscS2wnAsS(stairLayout2);
				}
				else
				{
					yF3cW6R1RLT(stairLayout2);
				}
				break;
			case -1:
				SlScWixfAbl(stairLayout2);
				break;
			case 1:
				ThFc5I38UGs(stairLayout2);
				break;
			}
		}
		catch
		{
			if (CalculationSummary != null)
			{
				CalculationSummary.Text = "Vui long kiem tra lai cac o nhap du lieu.";
			}
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Thong so nhap vao chua phu hop.";
			}
		}
	}

	private StairLayout hO1cSnhc9D7()
	{
		StairPreset stairPreset = (StairPreset)Math.Max(0, ((Selector)PresetCombo)?.SelectedIndex ?? 0);
		int num;
		if (stairPreset == StairPreset.CustomDetailPlan)
		{
			StairImportedPlan stairImportedPlan = qplcu5B7ySW;
			if (stairImportedPlan != null && stairImportedPlan.SourceKind == StairImportedPlanSource.RevitStair)
			{
				num = 0;
				goto IL_0025;
			}
		}
		System.Windows.Controls.ComboBox wuocOi9dLDf = WuocOi9dLDf;
		num = ((wuocOi9dLDf != null && wuocOi9dLDf.SelectedIndex == 1) ? 1 : 0);
		goto IL_0025;
		IL_0025:
		bool topStepAtFloorLevel = (byte)num != 0;
		StairLayout stairLayout2 = new StairLayout
		{
			Preset = stairPreset,
			InputMode = (StairInputMode)Math.Max(0, ((Selector)InputModeCombo)?.SelectedIndex ?? 0),
			TopStepAtFloorLevel = topStepAtFloorLevel,
			FlightCount = Math.Max(1, zwmcScGlo2j(FlightCountBox?.Text)),
			FloorToFloorMm = Math.Max(100.0, zvwcSNY7l0U(((LabeledTextBox)FloorToFloorBox)?.Text)),
			StairWidthMm = Math.Max(100.0, zvwcSNY7l0U(WidthBox?.Text))
		};
		object typeNameBox = TypeNameBox;
		object obj;
		if (typeNameBox == null)
		{
			obj = null;
		}
		else
		{
			string text = ((LabeledTextBox)typeNameBox).Text;
			if (text == null)
			{
				obj = null;
			}
			else
			{
				obj = text.Trim();
				if (obj != null)
				{
					goto IL_00d5;
				}
			}
		}
		obj = string.Empty;
		goto IL_00d5;
		IL_00d5:
		stairLayout2.TypeNameOverride = (string)obj;
		stairLayout2.DesignId = SLEcuSifGNB;
		stairLayout2.SourceFamilyName = JMOcuWmwjVp;
		stairLayout2.SourceTypeName = l1Pcu8ajQCU;
		stairLayout2.ImportedPlan = qplcu5B7ySW;
		stairLayout2.PreferredRiserMm = Math.Max(50.0, zvwcSNY7l0U(((LabeledTextBox)RiserBox)?.Text));
		stairLayout2.TreadMm = Math.Max(100.0, zvwcSNY7l0U(((LabeledTextBox)TreadBox)?.Text));
		stairLayout2.LandingDepthMm = Math.Max(100.0, zvwcSNY7l0U(LandingBox?.Text));
		stairLayout2.WaistThicknessMm = Math.Max(50.0, zvwcSNY7l0U(((LabeledTextBox)WaistBox)?.Text));
		stairLayout2.MortarThicknessMm = Math.Max(0.0, zvwcSNY7l0U(((LabeledTextBox)MortarBox)?.Text));
		stairLayout2.FlightGapMm = Math.Max(0.0, zvwcSNY7l0U(FlightGapBox?.Text));
		stairLayout2.PlanRotationDeg = zvwcSNY7l0U(PlanRotationBox?.Text);
		stairLayout2.PlanMirrored = ((System.Windows.Controls.Primitives.ToggleButton)PlanMirroredCheckBox)?.IsChecked.GetValueOrDefault() ?? false;
		stairLayout2.TreadFinishMm = Math.Max(0.0, zvwcSNY7l0U(((LabeledTextBox)TreadFinishBox)?.Text));
		stairLayout2.RiserFinishMm = Math.Max(0.0, zvwcSNY7l0U(((LabeledTextBox)RiserFinishBox)?.Text));
		stairLayout2.NosingLengthMm = Math.Max(0.0, zvwcSNY7l0U(((LabeledTextBox)NosingBox)?.Text));
		stairLayout2.LandingBeamWidthMm = Math.Max(50.0, zvwcSNY7l0U(((LabeledTextBox)LandingBeamWidthBox)?.Text));
		stairLayout2.LandingBeamHeightMm = Math.Max(50.0, zvwcSNY7l0U(((LabeledTextBox)LandingBeamHeightBox)?.Text));
		stairLayout2.LandingBeams = AcNcOlVH2fe;
		stairLayout2.WinderStepCount = ((stairPreset != StairPreset.ThreeFlightUWinder) ? Math.Max(2, zwmcScGlo2j(((LabeledTextBox)WinderStepBox)?.Text)) : (Math.Max(1, zwmcScGlo2j(((LabeledTextBox)FirstWinderStepBox)?.Text)) + Math.Max(1, zwmcScGlo2j(((LabeledTextBox)SecondWinderStepBox)?.Text))));
		stairLayout2.FirstWinderStepCount = Math.Max(1, zwmcScGlo2j(((LabeledTextBox)FirstWinderStepBox)?.Text));
		stairLayout2.SecondWinderStepCount = Math.Max(1, zwmcScGlo2j(((LabeledTextBox)SecondWinderStepBox)?.Text));
		stairLayout2.CustomRisersFlight1 = Math.Max(1, zwmcScGlo2j(((LabeledTextBox)Flight1RisersBox)?.Text));
		stairLayout2.CustomRisersFlight2 = Math.Max(1, zwmcScGlo2j(((LabeledTextBox)Flight2RisersBox)?.Text));
		stairLayout2.CustomRisersFlight3 = Math.Max(1, zwmcScGlo2j(((LabeledTextBox)Flight3RisersBox)?.Text));
		stairLayout2.CustomLengthFlight1Mm = Math.Max(100.0, zvwcSNY7l0U(((LabeledTextBox)Flight1LengthBox)?.Text));
		stairLayout2.CustomLengthFlight2Mm = Math.Max(100.0, zvwcSNY7l0U(((LabeledTextBox)Flight2LengthBox)?.Text));
		stairLayout2.CustomLengthFlight3Mm = Math.Max(100.0, zvwcSNY7l0U(((LabeledTextBox)Flight3LengthBox)?.Text));
		stairLayout2.IsZigzag = ((System.Windows.Controls.Primitives.ToggleButton)IsZigzagCheckBox)?.IsChecked.GetValueOrDefault() ?? false;
		stairLayout2.ZigzagThicknessMm = Math.Max(50.0, zvwcSNY7l0U(((LabeledTextBox)ZigzagThicknessBox)?.Text));
		stairLayout2.Rebar2D = Wlgc83PfUU4();
		return stairLayout2;
	}

	private void mYqcSsBrE7F(object sender, RoutedEventArgs e)
	{
		try
		{
			EPjcuwwScGQ.ActionMode = StairFamilyHandlerAction.ReadExisting;
			StatusFooter.StatusText = "Chon mot Stair Family da tao trong Project...";
			WindowState = WindowState.Minimized;
			q2VcuQ6yZjC.Raise();
		}
		catch (Exception ex)
		{
			WindowState = WindowState.Normal;
			StatusFooter.StatusText = ex.Message;
		}
	}

	private void nb4cSHcrHBD(object sender, RoutedEventArgs e)
	{
		try
		{
			EPjcuwwScGQ.ActionMode = StairFamilyHandlerAction.ImportDetailPlan;
			StatusFooter.StatusText = "Chọn các Detail Line chia bậc theo thứ tự từ dưới lên trên...";
			WindowState = WindowState.Minimized;
			q2VcuQ6yZjC.Raise();
		}
		catch (Exception ex)
		{
			WindowState = WindowState.Normal;
			StatusFooter.StatusText = ex.Message;
		}
	}

	private void OH2cSUNIq6G(object sender, RoutedEventArgs e)
	{
		try
		{
			EPjcuwwScGQ.ActionMode = StairFamilyHandlerAction.ImportRevitStair;
			StatusFooter.StatusText = "Chọn một Stair, Stair Run hoặc Stair Landing trong Project...";
			WindowState = WindowState.Minimized;
			q2VcuQ6yZjC.Raise();
		}
		catch (Exception ex)
		{
			WindowState = WindowState.Normal;
			StatusFooter.StatusText = ex.Message;
		}
	}

	private void GudcSL337T9(object sender, RoutedEventArgs e)
	{
		try
		{
			EPjcuwwScGQ.ActionMode = StairFamilyHandlerAction.ImportLinkedRevitStair;
			StatusFooter.StatusText = "Chọn một Stair, Stair Run hoặc Stair Landing trong Revit Link...";
			WindowState = WindowState.Minimized;
			q2VcuQ6yZjC.Raise();
		}
		catch (Exception ex)
		{
			WindowState = WindowState.Normal;
			StatusFooter.StatusText = ex.Message;
		}
	}

	private void MrqcSCUZG2E(StairImportedPlan stairImportedPlan_1, string string_30)
	{
		WindowState = WindowState.Normal;
		if (stairImportedPlan_1 == null)
		{
			StatusFooter.StatusText = string_30;
			return;
		}
		POIcuuwQNlB = true;
		try
		{
			SLEcuSifGNB = string.Empty;
			JMOcuWmwjVp = string.Empty;
			l1Pcu8ajQCU = string.Empty;
			EPjcuwwScGQ.LastCreatedStairId = ElementId.InvalidElementId;
			qplcu5B7ySW = stairImportedPlan_1;
			Xsbcu7t6c6c = false;
			dsvcu1APRAE = stairImportedPlan_1.RawProfile?.IsValid ?? false;
			LAscuO4lBDE = string.Empty;
			((Selector)PresetCombo).SelectedIndex = 6;
			((Selector)InputModeCombo).SelectedIndex = 0;
			int val = ((stairImportedPlan_1.SourceFlightCount <= 0) ? stairImportedPlan_1.EstimateFlightCount() : stairImportedPlan_1.SourceFlightCount);
			val = Math.Max(StairSectionBuilder.UX7cqOR1NtI(stairImportedPlan_1, (stairImportedPlan_1.SourceActualRiserMm <= 0.0) ? 165.0 : stairImportedPlan_1.SourceActualRiserMm, stairImportedPlan_1.SourceTreadFinishMm).Count, val);
			FlightCountBox.Text = Math.Max(1, val).ToString(CultureInfo.InvariantCulture);
			if (!(stairImportedPlan_1.SourceFloorToFloorMm <= 0.0))
			{
				((LabeledTextBox)FloorToFloorBox).Text = bgmcSeotpJd(stairImportedPlan_1.SourceFloorToFloorMm);
			}
			WidthBox.Text = bgmcSeotpJd((stairImportedPlan_1.SourceStairWidthMm <= 0.0) ? stairImportedPlan_1.TypicalWidthMm() : stairImportedPlan_1.SourceStairWidthMm);
			if (!(stairImportedPlan_1.SourceActualRiserMm <= 0.0))
			{
				((LabeledTextBox)RiserBox).Text = bgmcSeotpJd(stairImportedPlan_1.SourceActualRiserMm);
			}
			((LabeledTextBox)TreadBox).Text = bgmcSeotpJd((stairImportedPlan_1.SourceActualTreadMm <= 0.0) ? stairImportedPlan_1.TypicalTreadMm() : stairImportedPlan_1.SourceActualTreadMm);
			((LabeledTextBox)TreadFinishBox).Text = bgmcSeotpJd(stairImportedPlan_1.SourceTreadFinishMm);
			((LabeledTextBox)RiserFinishBox).Text = bgmcSeotpJd(stairImportedPlan_1.SourceRiserFinishMm);
			((LabeledTextBox)NosingBox).Text = bgmcSeotpJd(stairImportedPlan_1.SourceNosingLengthMm);
			if (stairImportedPlan_1.SourceStructuralDepthMm > 50.0)
			{
				((LabeledTextBox)WaistBox).Text = bgmcSeotpJd(stairImportedPlan_1.SourceStructuralDepthMm);
			}
			((LabeledTextBox)TypeNameBox).Text = string.Empty;
		}
		finally
		{
			POIcuuwQNlB = false;
		}
		APYcyESJrc5();
		CuEcyo5trpC();
		if (ProfileViewModeCombo != null)
		{
			((Selector)ProfileViewModeCombo).SelectedIndex = ((!dsvcu1APRAE) ? 1 : 0);
		}
		mWZcSl46s4N();
		B6Bcyt77ChZ();
		jU2cyTDY7BC();
		Calculate();
		StatusFooter.StatusText = string_30;
	}

	private void d2ncSiNqrdE(StairLayout stairLayout_0, string string_30)
	{
		WindowState = WindowState.Normal;
		if (stairLayout_0 != null)
		{
			POIcuuwQNlB = true;
			try
			{
				SLEcuSifGNB = stairLayout_0.DesignId ?? string.Empty;
				JMOcuWmwjVp = stairLayout_0.SourceFamilyName ?? string.Empty;
				l1Pcu8ajQCU = stairLayout_0.SourceTypeName ?? string.Empty;
				qplcu5B7ySW = stairLayout_0.ImportedPlan;
				Xsbcu7t6c6c = false;
				dsvcu1APRAE = qplcu5B7ySW?.RawProfile?.IsValid == true;
				LAscuO4lBDE = string.Empty;
				((Selector)PresetCombo).SelectedIndex = (int)stairLayout_0.Preset;
				((Selector)InputModeCombo).SelectedIndex = (int)stairLayout_0.InputMode;
				FlightCountBox.Text = stairLayout_0.FlightCount.ToString(CultureInfo.InvariantCulture);
				((LabeledTextBox)FloorToFloorBox).Text = bgmcSeotpJd(stairLayout_0.FloorToFloorMm);
				WidthBox.Text = bgmcSeotpJd(stairLayout_0.StairWidthMm);
				((LabeledTextBox)TypeNameBox).Text = stairLayout_0.TypeNameOverride ?? string.Empty;
				((LabeledTextBox)RiserBox).Text = bgmcSeotpJd(stairLayout_0.PreferredRiserMm);
				((LabeledTextBox)TreadBox).Text = bgmcSeotpJd(stairLayout_0.TreadMm);
				LandingBox.Text = bgmcSeotpJd(stairLayout_0.LandingDepthMm);
				((LabeledTextBox)WaistBox).Text = bgmcSeotpJd(stairLayout_0.WaistThicknessMm);
				((LabeledTextBox)MortarBox).Text = bgmcSeotpJd(stairLayout_0.MortarThicknessMm);
				FlightGapBox.Text = bgmcSeotpJd(stairLayout_0.FlightGapMm);
				PlanRotationBox.Text = bgmcSeotpJd(stairLayout_0.PlanRotationDeg);
				((System.Windows.Controls.Primitives.ToggleButton)PlanMirroredCheckBox).IsChecked = stairLayout_0.PlanMirrored;
				((LabeledTextBox)TreadFinishBox).Text = bgmcSeotpJd(stairLayout_0.TreadFinishMm);
				((LabeledTextBox)RiserFinishBox).Text = bgmcSeotpJd(stairLayout_0.RiserFinishMm);
				((LabeledTextBox)NosingBox).Text = bgmcSeotpJd(stairLayout_0.NosingLengthMm);
				((LabeledTextBox)LandingBeamWidthBox).Text = bgmcSeotpJd(stairLayout_0.LandingBeamWidthMm);
				((LabeledTextBox)LandingBeamHeightBox).Text = bgmcSeotpJd(stairLayout_0.LandingBeamHeightMm);
				AcNcOlVH2fe.Clear();
				if (stairLayout_0.LandingBeams != null)
				{
					AcNcOlVH2fe.AddRange(stairLayout_0.LandingBeams);
				}
				((LabeledTextBox)WinderStepBox).Text = stairLayout_0.WinderStepCount.ToString(CultureInfo.InvariantCulture);
				((LabeledTextBox)FirstWinderStepBox).Text = stairLayout_0.FirstWinderStepCount.ToString(CultureInfo.InvariantCulture);
				((LabeledTextBox)SecondWinderStepBox).Text = stairLayout_0.SecondWinderStepCount.ToString(CultureInfo.InvariantCulture);
				((LabeledTextBox)Flight1RisersBox).Text = stairLayout_0.CustomRisersFlight1.ToString(CultureInfo.InvariantCulture);
				((LabeledTextBox)Flight2RisersBox).Text = stairLayout_0.CustomRisersFlight2.ToString(CultureInfo.InvariantCulture);
				((LabeledTextBox)Flight3RisersBox).Text = stairLayout_0.CustomRisersFlight3.ToString(CultureInfo.InvariantCulture);
				((LabeledTextBox)Flight1LengthBox).Text = bgmcSeotpJd(stairLayout_0.CustomLengthFlight1Mm);
				((LabeledTextBox)Flight2LengthBox).Text = bgmcSeotpJd(stairLayout_0.CustomLengthFlight2Mm);
				((LabeledTextBox)Flight3LengthBox).Text = bgmcSeotpJd(stairLayout_0.CustomLengthFlight3Mm);
				if (WuocOi9dLDf != null)
				{
					WuocOi9dLDf.SelectedIndex = (stairLayout_0.TopStepAtFloorLevel ? 1 : 0);
				}
				if (IsZigzagCheckBox != null)
				{
					((System.Windows.Controls.Primitives.ToggleButton)IsZigzagCheckBox).IsChecked = stairLayout_0.IsZigzag;
				}
				if (ZigzagThicknessBox != null)
				{
					((LabeledTextBox)ZigzagThicknessBox).Text = bgmcSeotpJd((stairLayout_0.ZigzagThicknessMm <= 0.0) ? 100.0 : stairLayout_0.ZigzagThicknessMm);
					((UIElement)ZigzagThicknessBox).Visibility = ((!stairLayout_0.IsZigzag) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
				}
				YRPc8ZgxG75(stairLayout_0.Rebar2D);
				string text = ((LabeledTextBox)TypeNameBox).Text;
				object obj;
				if (text != null)
				{
					obj = text.Trim();
					if (obj != null)
					{
						goto IL_044c;
					}
				}
				else
				{
					obj = null;
				}
				obj = string.Empty;
				goto IL_044c;
				IL_044c:
				wy2cuyILoX2 = (string)obj;
			}
			finally
			{
				POIcuuwQNlB = false;
			}
			APYcyESJrc5();
			CuEcyo5trpC();
			if (ProfileViewModeCombo != null)
			{
				((Selector)ProfileViewModeCombo).SelectedIndex = ((!dsvcu1APRAE) ? 1 : 0);
			}
			mWZcSl46s4N();
			B6Bcyt77ChZ();
			Calculate();
			StatusFooter.StatusText = string_30;
		}
		else
		{
			StatusFooter.StatusText = string_30;
		}
	}

	private static string bgmcSeotpJd(double double_19)
	{
		return double_19.ToString("0.###", CultureInfo.InvariantCulture);
	}

	private void mWZcSl46s4N()
	{
		if (AutoGenerate3DRebarCheckBox != null)
		{
			((UIElement)AutoGenerate3DRebarCheckBox).Visibility = (IsNativeStairMode ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
		if (PlaceAtSourceCheckBox == null)
		{
			return;
		}
		if (!IsNativeStairMode)
		{
			StairImportedPlan stairImportedPlan = qplcu5B7ySW;
			bool flag = stairImportedPlan != null && stairImportedPlan.SourceKind == StairImportedPlanSource.RevitStair;
			((UIElement)PlaceAtSourceCheckBox).Visibility = ((!flag) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			if (flag && !POIcuuwQNlB)
			{
				((System.Windows.Controls.Primitives.ToggleButton)PlaceAtSourceCheckBox).IsChecked = true;
			}
		}
		else
		{
			((UIElement)PlaceAtSourceCheckBox).Visibility = System.Windows.Visibility.Collapsed;
		}
	}

	private void rpqcSMxIbu4(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!IsNativeStairMode)
			{
				MJFcuXB0Pul = false;
				Nwccu0vppkK = false;
				EPjcuwwScGQ.Layout = hO1cSnhc9D7();
				SLEcuSifGNB = StairDesignDataSerializer.zX3c4rrXUHh(EPjcuwwScGQ.Layout);
				EPjcuwwScGQ.TemplatePath = null;
				EPjcuwwScGQ.OutputPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), StairFamilyBuilder.H6GcKyAd9ml(EPjcuwwScGQ.Layout) + ".rfa");
				EPjcuwwScGQ.LoadDirectlyToProject = true;
				StairFamilyHandler ePjcuwwScGQ = EPjcuwwScGQ;
				object placeAtSourceCheckBox = PlaceAtSourceCheckBox;
				int placeAtSourceLocation;
				if (placeAtSourceCheckBox == null || ((System.Windows.Controls.Primitives.ToggleButton)placeAtSourceCheckBox).IsChecked != true)
				{
					placeAtSourceLocation = 0;
				}
				else
				{
					StairImportedPlan importedPlan = EPjcuwwScGQ.Layout.ImportedPlan;
					placeAtSourceLocation = ((importedPlan != null && importedPlan.SourceKind == StairImportedPlanSource.RevitStair) ? 1 : 0);
				}
				ePjcuwwScGQ.PlaceAtSourceLocation = (byte)placeAtSourceLocation != 0;
				EPjcuwwScGQ.Generate3DRebarAfterPlace = ((System.Windows.Controls.Primitives.ToggleButton)AutoGenerate3DRebarCheckBox)?.IsChecked.GetValueOrDefault() ?? false;
				EPjcuwwScGQ.ActionMode = StairFamilyHandlerAction.Generate;
				StatusFooter.StatusText = (EPjcuwwScGQ.PlaceAtSourceLocation ? "Dang tao va dat dung vi tri, cao do Stair nguon..." : "Dang tao va cho nhap chuot chon diem dat trong Revit...");
				WindowState = WindowState.Minimized;
				q2VcuQ6yZjC.Raise();
			}
			else
			{
				Nwccu0vppkK = false;
				StairLayout stairLayout2 = hO1cSnhc9D7();
				if (!NativeStairGeometryBuilder.mKDcYjS5ghf(stairLayout2.Preset))
				{
					throw new InvalidOperationException("Mẫu này chưa được hỗ trợ khi tạo thang Revit native trong đợt hiện tại.");
				}
				string text = stairLayout2.Validate();
				if (!string.IsNullOrWhiteSpace(text))
				{
					throw new InvalidOperationException(text);
				}
				EPjcuwwScGQ.Layout = stairLayout2;
				EPjcuwwScGQ.NativeOptions = kticyGFPGZ3();
				EPjcuwwScGQ.ActionMode = StairFamilyHandlerAction.GenerateNativeStair;
				MJFcuXB0Pul = true;
				StatusFooter.StatusText = "Chọn điểm gốc để tạo thang Revit...";
				WindowState = WindowState.Minimized;
				q2VcuQ6yZjC.Raise();
			}
		}
		catch (Exception ex)
		{
			WindowState = WindowState.Normal;
			StatusFooter.StatusText = ex.Message;
		}
	}

	private void UyKcS9L2eeb(object sender, RoutedEventArgs e)
	{
		try
		{
			EPjcuwwScGQ.Layout = hO1cSnhc9D7();
			SLEcuSifGNB = StairDesignDataSerializer.zX3c4rrXUHh(EPjcuwwScGQ.Layout);
			EPjcuwwScGQ.TemplatePath = null;
			EPjcuwwScGQ.OutputPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), StairFamilyBuilder.H6GcKyAd9ml(EPjcuwwScGQ.Layout) + ".rfa");
			EPjcuwwScGQ.LoadDirectlyToProject = false;
			EPjcuwwScGQ.ActionMode = StairFamilyHandlerAction.Generate;
			StatusFooter.StatusText = "Dang xuat file Family .rfa...";
			q2VcuQ6yZjC.Raise();
		}
		catch (Exception ex)
		{
			StatusFooter.StatusText = ex.Message;
		}
	}

	private void oeWcSxV0Lnp(bool bool_35, string string_30)
	{
		WindowState = WindowState.Normal;
		StatusFooter statusFooter = StatusFooter;
		string statusText;
		if (bool_35)
		{
			statusText = string_30;
		}
		else if (Nwccu0vppkK)
		{
			statusText = "Không tạo được View thang: " + string_30;
		}
		else
		{
			statusText = (MJFcuXB0Pul ? ("Không tạo được thang Revit: " + string_30) : ("Không tạo được Family: " + string_30));
		}
		statusFooter.StatusText = statusText;
		if (bool_35)
		{
			string messageBoxText = string_30;
			string caption;
			if (Nwccu0vppkK)
			{
				caption = "HT Stair View";
			}
			else
			{
				caption = (MJFcuXB0Pul ? "HT Architectural Stair Designer" : "HT Stair Family Designer");
			}
			MessageBox.Show(messageBoxText, caption, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void BKNcSmGg1s6(object sender, RoutedEventArgs e)
	{
		try
		{
			EPjcuwwScGQ.Layout = hO1cSnhc9D7();
			EPjcuwwScGQ.ViewOptions = hbJcywHugVd();
			EPjcuwwScGQ.ActionMode = StairFamilyHandlerAction.CreateStairViews;
			Nwccu0vppkK = true;
			StatusFooter.StatusText = "Đang tạo mặt bằng, số bậc, đường dẫn và mặt cắt thang...";
			WindowState = WindowState.Minimized;
			q2VcuQ6yZjC.Raise();
		}
		catch (Exception ex)
		{
			WindowState = WindowState.Normal;
			StatusFooter.StatusText = ex.Message;
		}
	}

	private void wr7cSjnlu8f(object sender, RoutedEventArgs e)
	{
		try
		{
			StairLayout stairLayout2 = hO1cSnhc9D7();
			if (!NativeStairGeometryBuilder.mKDcYjS5ghf(stairLayout2.Preset))
			{
				throw new InvalidOperationException("Mẫu này chưa có sketch native để vẽ Detail Line kiểm tra.");
			}
			string text = stairLayout2.Validate();
			if (!string.IsNullOrWhiteSpace(text))
			{
				throw new InvalidOperationException(text);
			}
			EPjcuwwScGQ.Layout = stairLayout2;
			EPjcuwwScGQ.ActionMode = StairFamilyHandlerAction.DrawNativeStairDetailLines;
			MJFcuXB0Pul = true;
			StatusFooter.StatusText = "Chọn điểm gốc để vẽ Detail Line kiểm tra sketch thang...";
			WindowState = WindowState.Minimized;
			q2VcuQ6yZjC.Raise();
		}
		catch (Exception ex)
		{
			WindowState = WindowState.Normal;
			StatusFooter.StatusText = ex.Message;
		}
	}

	private static double zvwcSNY7l0U(string string_30)
	{
		if (string.IsNullOrWhiteSpace(string_30))
		{
			return 0.0;
		}
		double.TryParse(string_30, NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
		return result;
	}

	private static int zwmcScGlo2j(string string_30)
	{
		if (string.IsNullOrWhiteSpace(string_30))
		{
			return 0;
		}
		int.TryParse(string_30, NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
		return result;
	}

	private void jptcSTuh0Di(object sender, SizeChangedEventArgs e)
	{
		try
		{
			qoscS2wnAsS(hO1cSnhc9D7());
		}
		catch
		{
		}
	}

	private void XsVcS39XTh4(object sender, SizeChangedEventArgs e)
	{
		try
		{
			SlScWixfAbl(hO1cSnhc9D7());
		}
		catch
		{
		}
	}

	private void AyQcSZjts87(object sender, SizeChangedEventArgs e)
	{
		try
		{
			yF3cW6R1RLT(hO1cSnhc9D7());
		}
		catch
		{
		}
	}

	private void XjWcSPeoi9q(object sender, MouseWheelEventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Xk5c1iDOU4i = nrscSXQLLHd(Xk5c1iDOU4i * ((e.Delta <= 0) ? 0.8928571428571428 : 1.12));
		lpKcS0ILSNX(PlanPreviewCanvas, Xk5c1iDOU4i, xAKc1lHFoym);
		e.Handled = true;
	}

	private void z7icSRhUC2A(object sender, MouseWheelEventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		m4Qc1ev38dR = nrscSXQLLHd(m4Qc1ev38dR * ((e.Delta <= 0) ? 0.8928571428571428 : 1.12));
		lpKcS0ILSNX(SectionPreviewCanvas, m4Qc1ev38dR, YmFc1MZvuWF);
		e.Handled = true;
	}

	private void IqfcSJdDySS(object sender, MouseButtonEventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton != MouseButton.Left || !RJycuEtqPnr || !gKdcSDCSUcl())
		{
			if (e.ChangedButton != MouseButton.Left || !gKdcSDCSUcl())
			{
				if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Left)
				{
					o7kc1xbhNWL = true;
					Sqyc192yFff = e.GetPosition((IInputElement)PlanPreviewCanvas);
					((UIElement)PlanPreviewCanvas).CaptureMouse();
					e.Handled = true;
				}
			}
			else
			{
				LFncugq5Hkp = true;
				pp3cuaBwU1Y = e.GetPosition((IInputElement)PlanPreviewCanvas);
				((UIElement)PlanPreviewCanvas).CaptureMouse();
				e.Handled = true;
			}
		}
		else
		{
			y4tcSS76Nnw(e.GetPosition((IInputElement)PlanPreviewCanvas), e.ClickCount);
			e.Handled = true;
		}
	}

	private bool gKdcSDCSUcl()
	{
		if (!dsvcu1APRAE)
		{
			return false;
		}
		return qplcu5B7ySW?.RawProfile?.IsValid == true;
	}

	private void kvccSbLbpyi(object sender, MouseButtonEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Left)
		{
			Jgcc1mwNR45 = true;
			Sqyc192yFff = e.GetPosition((IInputElement)SectionPreviewCanvas);
			((UIElement)SectionPreviewCanvas).CaptureMouse();
			e.Handled = true;
		}
	}

	private void vOicSvefeV4(object sender, MouseEventArgs e)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (!RJycuEtqPnr || !gKdcSDCSUcl())
		{
			if (LFncugq5Hkp)
			{
				B6gcShA6nGX(e.GetPosition((IInputElement)PlanPreviewCanvas));
			}
			else if (o7kc1xbhNWL)
			{
				Point position = e.GetPosition((IInputElement)PlanPreviewCanvas);
				xAKc1lHFoym += position - Sqyc192yFff;
				Sqyc192yFff = position;
				lpKcS0ILSNX(PlanPreviewCanvas, Xk5c1iDOU4i, xAKc1lHFoym);
			}
		}
		else
		{
			YpocuoLDuUC = qpccSWCHB5b(e.GetPosition((IInputElement)PlanPreviewCanvas));
			qoscS2wnAsS(hO1cSnhc9D7());
		}
	}

	private void VgZcSBnOa1Z(object sender, MouseEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (Jgcc1mwNR45)
		{
			Point position = e.GetPosition((IInputElement)SectionPreviewCanvas);
			YmFc1MZvuWF += position - Sqyc192yFff;
			Sqyc192yFff = position;
			lpKcS0ILSNX(SectionPreviewCanvas, m4Qc1ev38dR, YmFc1MZvuWF);
		}
	}

	private void o5VcSGK7rlC(object sender, MouseButtonEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (LFncugq5Hkp)
		{
			LFncugq5Hkp = false;
			((UIElement)PlanPreviewCanvas).ReleaseMouseCapture();
			ihncSwjwcIM(e.GetPosition((IInputElement)PlanPreviewCanvas));
		}
		else if (o7kc1xbhNWL)
		{
			o7kc1xbhNWL = false;
			((UIElement)PlanPreviewCanvas).ReleaseMouseCapture();
		}
	}

	private void B6gcShA6nGX(Point point_21)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (hqScuKFZIxM == null)
		{
			hqScuKFZIxM = new System.Windows.Shapes.Rectangle
			{
				Stroke = Brushes.Gold,
				StrokeThickness = 1.2,
				StrokeDashArray = new DoubleCollection { 4.0, 3.0 },
				Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(30, byte.MaxValue, 215, 0)),
				IsHitTestVisible = false
			};
		}
		if (!((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Contains(hqScuKFZIxM))
		{
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(hqScuKFZIxM);
		}
		Rect val = new Rect(pp3cuaBwU1Y, point_21);
		Canvas.SetLeft(hqScuKFZIxM, val.X);
		Canvas.SetTop(hqScuKFZIxM, val.Y);
		hqScuKFZIxM.Width = val.Width;
		hqScuKFZIxM.Height = val.Height;
	}

	private void ihncSwjwcIM(Point point_21)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Invalid comparison between Unknown and I4
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		Rect rect_ = new Rect(pp3cuaBwU1Y, point_21);
		if (hqScuKFZIxM != null)
		{
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Remove(hqScuKFZIxM);
		}
		if (!(rect_.Width >= 3.0) && rect_.Height < 3.0)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (UIElement child in ((System.Windows.Controls.Panel)PlanPreviewCanvas).Children)
		{
			System.Windows.Shapes.Line line = child as System.Windows.Shapes.Line;
			string text = line?.Tag as string;
			if (!string.IsNullOrEmpty(text) && !list.Contains(text) && DGucSQ49jAS(new Point(line.X1, line.Y1), new Point(line.X2, line.Y2), rect_))
			{
				list.Add(text);
			}
		}
		if ((Keyboard.Modifiers & (ModifierKeys)6) <= 0)
		{
			LaucuqeVwbH.Clear();
		}
		foreach (string item in list)
		{
			if (!LaucuqeVwbH.Contains(item))
			{
				LaucuqeVwbH.Add(item);
			}
		}
		BLocyqeBhu7();
		if (!LYMcudn2sBh.HasValue || qplcu5B7ySW?.RawProfile == null || LaucuqeVwbH.Count <= 0)
		{
			StatusFooter.StatusText = N1Gcy7wqMsc(null);
		}
		else
		{
			StairRawProfileKind value = LYMcudn2sBh.Value;
			List<StairRawProfileSegment> list2 = qplcu5B7ySW.RawProfile.Segments.Where((StairRawProfileSegment stairRawProfileSegment_0) => LaucuqeVwbH.Contains(stairRawProfileSegment_0.Id)).ToList();
			foreach (StairRawProfileSegment item2 in list2)
			{
				item2.Kind = value;
			}
			if (list2.Count > 0)
			{
				Xsbcu7t6c6c = true;
			}
			StatusFooter.StatusText = $"Đã gán {list2.Count} đoạn thành {A3TcyKXgHBS(value)}. Quét tiếp để gán, ESC để thoát.";
		}
		qoscS2wnAsS(hO1cSnhc9D7());
	}

	private static bool DGucSQ49jAS(Point point_21, Point point_22, Rect rect_0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (rect_0.Contains(point_21) || rect_0.Contains(point_22))
		{
			return true;
		}
		if (!lhCcS6ax2HS(point_21, point_22, rect_0.TopLeft, rect_0.TopRight) && !lhCcS6ax2HS(point_21, point_22, rect_0.TopRight, rect_0.BottomRight) && !lhCcS6ax2HS(point_21, point_22, rect_0.BottomRight, rect_0.BottomLeft))
		{
			return lhCcS6ax2HS(point_21, point_22, rect_0.BottomLeft, rect_0.TopLeft);
		}
		return true;
	}

	private static bool lhCcS6ax2HS(Point point_21, Point point_22, Point point_23, Point point_24)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		double num = Cross(point_23, point_24, point_21);
		double num2 = Cross(point_23, point_24, point_22);
		double num3 = Cross(point_21, point_22, point_23);
		double num4 = Cross(point_21, point_22, point_24);
		if ((num <= 0.0 || !(num2 < 0.0)) && (num >= 0.0 || !(num2 > 0.0)))
		{
			return false;
		}
		if (num3 <= 0.0 || num4 >= 0.0)
		{
			if (num3 >= 0.0)
			{
				return false;
			}
			return num4 > 0.0;
		}
		return true;
	}

	private static double Cross(Point origin, Point to, Point point)
	{
		return (to.X - origin.X) * (point.Y - origin.Y) - (to.Y - origin.Y) * (point.X - origin.X);
	}

	private void ImkcSr8icQt(object sender, MouseButtonEventArgs e)
	{
		if (Jgcc1mwNR45)
		{
			Jgcc1mwNR45 = false;
			((UIElement)SectionPreviewCanvas).ReleaseMouseCapture();
		}
	}

	private static double nrscSXQLLHd(double double_19)
	{
		return Math.Max(0.35, Math.Min(4.0, double_19));
	}

	private static void lpKcS0ILSNX(object object_16, double double_19, Vector vector_4)
	{
		if (object_16 != null)
		{
			((UIElement)object_16).RenderTransform = new TransformGroup
			{
				Children = new TransformCollection
				{
					new ScaleTransform(double_19, double_19, ((FrameworkElement)object_16).ActualWidth / 2.0, ((FrameworkElement)object_16).ActualHeight / 2.0),
					new TranslateTransform(vector_4.X, vector_4.Y)
				}
			};
		}
	}

	private void qoscS2wnAsS(StairLayout stairLayout_0)
	{
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		if (PlanPreviewCanvas == null || ((FrameworkElement)PlanPreviewCanvas).ActualWidth < 20.0 || !(((FrameworkElement)PlanPreviewCanvas).ActualHeight >= 20.0))
		{
			return;
		}
		((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Clear();
		if (!dsvcu1APRAE || qplcu5B7ySW?.RawProfile?.IsValid != true)
		{
			if (!stairLayout_0.HasImportedPlan)
			{
				if (PlanLegendText != null)
				{
					PlanLegendText.Text = "Cyan: Vế thang  •  Purple: Chiếu nghỉ & Bậc quạt  •  Đỏ/Cam: Dim  •  Mũi tên: Hướng đi lên  •  Số: Thứ tự bậc";
				}
				List<StairFootprintHelper.XTEcbDhxh0e12LTdepbK> list = StairFootprintHelper.nmgcFznFOfo(stairLayout_0);
				double num = stairLayout_0.PlanRotationDeg * Math.PI / 180.0;
				double lgihn2x6k8R = Math.Cos(num);
				double mYLhnfLUtx5 = Math.Sin(num);
				bool Ojkhn0VW7NQ = stairLayout_0.PlanMirrored;
				Func<Point, Point> MP5hnI04ZTY = (Point p) =>
				{
					//IL_0044: Unknown result type (might be due to invalid IL or missing references)
					double num10 = ((!Ojkhn0VW7NQ) ? p.X : (0.0 - p.X));
					double y = p.Y;
					return new Point(num10 * lgihn2x6k8R - y * mYLhnfLUtx5, num10 * mYLhnfLUtx5 + y * lgihn2x6k8R);
				};
				double GGPhnShWFaV = double.MaxValue;
				double kiohn5ydr2Z = double.MaxValue;
				double num2 = double.MinValue;
				double num3 = double.MinValue;
				foreach (StairFootprintHelper.XTEcbDhxh0e12LTdepbK item in list)
				{
					Point[] array = StairFootprintHelper.Corners(item);
					foreach (Point arg in array)
					{
						Point val = MP5hnI04ZTY(arg);
						GGPhnShWFaV = Math.Min(GGPhnShWFaV, val.X);
						kiohn5ydr2Z = Math.Min(kiohn5ydr2Z, val.Y);
						num2 = Math.Max(num2, val.X);
						num3 = Math.Max(num3, val.Y);
					}
				}
				double RRVhny94gcy = 100.0;
				double num5 = Math.Max(100.0, num2 - GGPhnShWFaV);
				double num6 = Math.Max(100.0, num3 - kiohn5ydr2Z);
				double UCAhnWl43bS = Math.Min((((FrameworkElement)PlanPreviewCanvas).ActualWidth - 2.0 * RRVhny94gcy) / num5, (((FrameworkElement)PlanPreviewCanvas).ActualHeight - 2.0 * RRVhny94gcy) / num6);
				Func<Point, Point> GV5hnu081HT = (Point raw) =>
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0056: Unknown result type (might be due to invalid IL or missing references)
					Point val4 = MP5hnI04ZTY(raw);
					return new Point(RRVhny94gcy + (val4.X - GGPhnShWFaV) * UCAhnWl43bS, ((FrameworkElement)PlanPreviewCanvas).ActualHeight - (RRVhny94gcy + (val4.Y - kiohn5ydr2Z) * UCAhnWl43bS));
				};
				Brush brush = (TryFindResource("PrimaryBrush") as Brush) ?? Brushes.Teal;
				Brush brush2 = (TryFindResource("AccentBrush") as Brush) ?? Brushes.MediumPurple;
				Brush brush_ = (TryFindResource("TextPrimaryBrush") as Brush) ?? Brushes.White;
				Brush brush_2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 140, 0));
				Brush brush_3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 191, byte.MaxValue));
				Brush brush3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 220, byte.MaxValue));
				Brush brush_4 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(235, 60, 60));
				int num7 = 1;
				foreach (StairFootprintHelper.XTEcbDhxh0e12LTdepbK item2 in list)
				{
					Point[] array2 = StairFootprintHelper.Corners(item2);
					Polygon polygon = new Polygon
					{
						Stroke = (item2.l87hx6lLV7q ? brush2 : brush),
						StrokeThickness = 2.0,
						Fill = new SolidColorBrush(((SolidColorBrush)((!item2.l87hx6lLV7q) ? brush : brush2)).Color)
						{
							Opacity = ((!item2.l87hx6lLV7q) ? 0.2 : 0.35)
						}
					};
					Point[] array = array2;
					foreach (Point arg2 in array)
					{
						polygon.Points.Add(GV5hnu081HT(arg2));
					}
					((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(polygon);
					if (!item2.l87hx6lLV7q)
					{
						Point point_ = new Point(0.0 - item2.Direction.Y, item2.Direction.X);
						for (int num8 = 1; num8 <= item2.W9chxQ7Wo2v; num8++)
						{
							if (num8 < item2.W9chxQ7Wo2v)
							{
								Point val2 = N20cuUeEDLw(Add(item2.N2Hhxw1E94J, RN4cuLCGd8L(item2.Direction, (double)num8 * stairLayout_0.TreadMm)), RN4cuLCGd8L(point_, item2.Width / 2.0));
								Point arg3 = Add(val2, RN4cuLCGd8L(point_, item2.Width));
								UIElementCollection children = ((System.Windows.Controls.Panel)PlanPreviewCanvas).Children;
								System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
								Point val3 = GV5hnu081HT(val2);
								line.X1 = val3.X;
								val3 = GV5hnu081HT(val2);
								line.Y1 = val3.Y;
								val3 = GV5hnu081HT(arg3);
								line.X2 = val3.X;
								val3 = GV5hnu081HT(arg3);
								line.Y2 = val3.Y;
								line.Stroke = brush;
								line.StrokeThickness = 1.0;
								line.Opacity = 0.7;
								children.Add(line);
							}
							Point a = Add(item2.N2Hhxw1E94J, RN4cuLCGd8L(item2.Direction, ((double)num8 - 0.5) * stairLayout_0.TreadMm));
							int num9 = ((item2.KTxhx06ce8D <= 0) ? num7 : (item2.KTxhx06ce8D + num8 - 1));
							Point point_2 = new Point(0.0 - item2.Direction.Y, item2.Direction.X);
							Point arg4 = Add(a, RN4cuLCGd8L(point_2, item2.Width * 0.18));
							qMacSdb2ACy((System.Windows.Controls.Panel)PlanPreviewCanvas, GV5hnu081HT(arg4), num9, brush3);
							num7 = Math.Max(num7 + 1, num9 + 1);
						}
					}
					else if (item2.yTAhx2JyFBW > 0)
					{
						Point arg5 = new Point((array2[0].X + array2[1].X + array2[2].X + array2[3].X) / 4.0, (array2[0].Y + array2[1].Y + array2[2].Y + array2[3].Y) / 4.0);
						qMacSdb2ACy((System.Windows.Controls.Panel)PlanPreviewCanvas, GV5hnu081HT(arg5), item2.yTAhx2JyFBW, brush3);
						num7 = Math.Max(num7, item2.yTAhx2JyFBW + 1);
					}
				}
				if (stairLayout_0.Preset != StairPreset.LShapeWinder)
				{
					if (stairLayout_0.Preset == StairPreset.ThreeFlightUWinder)
					{
						xG6cSogGcGP(stairLayout_0, GV5hnu081HT, brush2, brush3);
					}
				}
				else
				{
					XV5cS4Db7tX(stairLayout_0, GV5hnu081HT, brush2, brush3);
				}
				kAIcWVB1mxG(stairLayout_0, list, GV5hnu081HT, brush_3);
				xhWcSpsPbyp((System.Windows.Controls.Panel)PlanPreviewCanvas, stairLayout_0, list, GV5hnu081HT, brush_4);
				SnAcWnQwMmv(stairLayout_0, list, GV5hnu081HT, brush_2, brush_);
				if (mC1cOMREp7d)
				{
					KSxcSE7T0d2(jTWcWLbg21c(stairLayout_0), (StairPlanPoint planPoint) =>
					{
						//IL_0012: Unknown result type (might be due to invalid IL or missing references)
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						return GV5hnu081HT(new Point(planPoint.X, planPoint.Y));
					});
				}
				lpKcS0ILSNX(PlanPreviewCanvas, Xk5c1iDOU4i, xAKc1lHFoym);
			}
			else
			{
				cB1cSKua1DJ(stairLayout_0);
			}
		}
		else
		{
			AeDcSfoJh5p(qplcu5B7ySW.RawProfile);
		}
	}

	private void AeDcSfoJh5p(StairRawProfile stairRawProfile_0)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		stairRawProfile_0.GetBounds(out var cRehnOMx1DD, out var zqxhnaj5XUv, out var maxX, out var maxY);
		double S7dhnqCZo7T = Math.Min((((FrameworkElement)PlanPreviewCanvas).ActualWidth - 140.0) / Math.Max(100.0, maxX - cRehnOMx1DD), (((FrameworkElement)PlanPreviewCanvas).ActualHeight - 140.0) / Math.Max(100.0, maxY - zqxhnaj5XUv));
		Func<StairPlanPoint, Point> func = (hRIcukskYlo = (StairPlanPoint point) =>
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			return new Point(70.0 + (point.X - cRehnOMx1DD) * S7dhnqCZo7T, ((FrameworkElement)PlanPreviewCanvas).ActualHeight - 70.0 - (point.Y - zqxhnaj5XUv) * S7dhnqCZo7T);
		});
		xD1cuAPrYma = (Point point) => new StairPlanPoint(cRehnOMx1DD + (point.X - 70.0) / S7dhnqCZo7T, zqxhnaj5XUv + (((FrameworkElement)PlanPreviewCanvas).ActualHeight - 70.0 - point.Y) / S7dhnqCZo7T);
		G4CcuFTVN6O = WbYcS53SGjg(stairRawProfile_0);
		foreach (StairRawProfileSegment segment in stairRawProfile_0.Segments)
		{
			Point val = func(segment.Start);
			Point val2 = func(segment.End);
			bool flag;
			Brush stroke = ((flag = LaucuqeVwbH.Contains(segment.Id)) ? Brushes.Gold : PF2cSakjtNw(segment.Kind));
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Stroke = stroke,
				StrokeThickness = (flag ? 4.0 : ((segment.Kind != StairRawProfileKind.StairPath) ? 1.8 : 2.5)),
				StrokeDashArray = ((segment.Kind != StairRawProfileKind.StairPath) ? null : new DoubleCollection { 6.0, 3.0 }),
				IsHitTestVisible = false
			};
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(element);
			System.Windows.Shapes.Line line = new System.Windows.Shapes.Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Stroke = Brushes.Transparent,
				StrokeThickness = 12.0,
				Cursor = Cursors.Hand,
				Tag = segment.Id,
				ToolTip = $"{A3TcyKXgHBS(segment.Kind)} | {segment.LengthMm:N0} mm"
			};
			line.MouseLeftButtonDown += oVccSgNZ6jD;
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(line);
		}
		if (RJycuEtqPnr)
		{
			iMMcSIlmRuc(func);
		}
		if (PlanLegendText != null)
		{
			PlanLegendText.Text = ((!RJycuEtqPnr) ? "Profile gốc — Xanh lá: Boundary  •  Trắng: Riser  •  Xanh dương: Stair Path  •  Cam: Chiếu nghỉ  •  Đỏ: Chưa phân loại  •  Vàng: Đường đang chọn" : "Vẽ chiếu nghỉ — Click các đỉnh • Click điểm đầu/Enter: khép kín • Backspace: bỏ điểm • ESC: hủy");
		}
		lpKcS0ILSNX(PlanPreviewCanvas, Xk5c1iDOU4i, xAKc1lHFoym);
	}

	private void iMMcSIlmRuc(Func<StairPlanPoint, Point> func_2)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		Brush fill = (TryFindResource("SecondaryTextBrush") as Brush) ?? Brushes.Gray;
		foreach (StairPlanPoint item in G4CcuFTVN6O)
		{
			Point val = func_2(item);
			System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
			{
				Width = 5.0,
				Height = 5.0,
				Fill = fill,
				Opacity = 0.7,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element, val.X - 2.5);
			Canvas.SetTop(element, val.Y - 2.5);
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(element);
		}
		Brush darkOrange = Brushes.DarkOrange;
		for (int i = 0; i < sVRcu4kwSe0.Count - 1; i++)
		{
			kR3cSymkoM8(func_2(sVRcu4kwSe0[i]), func_2(sVRcu4kwSe0[i + 1]), darkOrange, bool_35: false);
		}
		if (sVRcu4kwSe0.Count > 0 && YpocuoLDuUC != null)
		{
			kR3cSymkoM8(func_2(sVRcu4kwSe0[sVRcu4kwSe0.Count - 1]), func_2(YpocuoLDuUC), darkOrange, bool_35: true);
		}
		for (int j = 0; j < sVRcu4kwSe0.Count; j++)
		{
			Point val2 = func_2(sVRcu4kwSe0[j]);
			System.Windows.Shapes.Ellipse ellipse = new System.Windows.Shapes.Ellipse
			{
				Width = ((j != 0) ? 8 : 11),
				Height = ((j != 0) ? 8 : 11),
				Fill = ((j != 0) ? darkOrange : Brushes.LimeGreen),
				Stroke = Brushes.White,
				StrokeThickness = 1.0,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(ellipse, val2.X - ellipse.Width / 2.0);
			Canvas.SetTop(ellipse, val2.Y - ellipse.Height / 2.0);
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(ellipse);
		}
	}

	private void kR3cSymkoM8(Point point_21, Point point_22, Brush brush_17, bool bool_35)
	{
		((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
		{
			X1 = point_21.X,
			Y1 = point_21.Y,
			X2 = point_22.X,
			Y2 = point_22.Y,
			Stroke = brush_17,
			StrokeThickness = 3.0,
			StrokeDashArray = ((!bool_35) ? null : new DoubleCollection { 5.0, 3.0 }),
			IsHitTestVisible = false
		});
	}

	private void y4tcSS76Nnw(Point point_21, int int_11)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		StairPlanPoint stairPlanPoint = qpccSWCHB5b(point_21);
		if (stairPlanPoint == null)
		{
			return;
		}
		if (sVRcu4kwSe0.Count < 3 || hRIcukskYlo == null || It9cSOxdtxt(hRIcukskYlo(stairPlanPoint), hRIcukskYlo(sVRcu4kwSe0[0])) > 14.0)
		{
			if (sVRcu4kwSe0.Count <= 0 || !(FiGcS71VN8Q(sVRcu4kwSe0[sVRcu4kwSe0.Count - 1], stairPlanPoint) <= 1.0))
			{
				sVRcu4kwSe0.Add(new StairPlanPoint(stairPlanPoint.X, stairPlanPoint.Y));
				YpocuoLDuUC = stairPlanPoint;
				if (int_11 > 1 && sVRcu4kwSe0.Count >= 3)
				{
					agOcS8l31jq();
					return;
				}
				StatusFooter.StatusText = $"Đã chọn {sVRcu4kwSe0.Count} điểm. " + "Click lại điểm đầu hoặc Enter để khép kín; Backspace bỏ điểm cuối.";
				qoscS2wnAsS(hO1cSnhc9D7());
			}
			else if (int_11 > 1 && sVRcu4kwSe0.Count >= 3)
			{
				agOcS8l31jq();
			}
		}
		else
		{
			agOcS8l31jq();
		}
	}

	private StairPlanPoint qpccSWCHB5b(Point point_21)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (hRIcukskYlo == null || xD1cuAPrYma == null)
		{
			return null;
		}
		StairPlanPoint stairPlanPoint = null;
		double num = 14.0;
		foreach (StairPlanPoint item in G4CcuFTVN6O)
		{
			double num2 = It9cSOxdtxt(point_21, hRIcukskYlo(item));
			if (!(num2 > num))
			{
				stairPlanPoint = item;
				num = num2;
			}
		}
		StairPlanPoint stairPlanPoint2 = stairPlanPoint ?? xD1cuAPrYma(point_21);
		return new StairPlanPoint(stairPlanPoint2.X, stairPlanPoint2.Y);
	}

	private void agOcS8l31jq()
	{
		StairRawProfile stairRawProfile = qplcu5B7ySW?.RawProfile;
		if (stairRawProfile == null || sVRcu4kwSe0.Count < 3)
		{
			StatusFooter.StatusText = "Cần ít nhất 3 điểm để tạo chiếu nghỉ kín.";
		}
		else if (StairPolygonHelper.VWCcFImgxNB(sVRcu4kwSe0))
		{
			string sourceUniqueId = "manual-landing:" + Guid.NewGuid().ToString("N");
			for (int i = 0; i < sVRcu4kwSe0.Count; i++)
			{
				StairPlanPoint stairPlanPoint = sVRcu4kwSe0[i];
				StairPlanPoint stairPlanPoint2 = sVRcu4kwSe0[(i + 1) % sVRcu4kwSe0.Count];
				stairRawProfile.Segments.Add(new StairRawProfileSegment
				{
					SourceUniqueId = sourceUniqueId,
					OriginalKind = StairRawProfileKind.LandingBoundary,
					Kind = StairRawProfileKind.LandingBoundary,
					Start = new StairPlanPoint(stairPlanPoint.X, stairPlanPoint.Y),
					End = new StairPlanPoint(stairPlanPoint2.X, stairPlanPoint2.Y)
				});
			}
			Xsbcu7t6c6c = true;
			sVRcu4kwSe0.Clear();
			YpocuoLDuUC = null;
			StatusFooter.StatusText = "Đã tạo một polygon chiếu nghỉ kín. Có thể vẽ tiếp polygon khác; ESC kết thúc, sau đó bấm Dựng lại.";
			qoscS2wnAsS(hO1cSnhc9D7());
		}
		else
		{
			StatusFooter.StatusText = "Polygon chiếu nghỉ đang tự cắt. Backspace và chọn lại điểm.";
		}
	}

	private static List<StairPlanPoint> WbYcS53SGjg(StairRawProfile stairRawProfile_0)
	{
		List<StairPlanPoint> list = new List<StairPlanPoint>();
		object obj;
		if (stairRawProfile_0 != null)
		{
			obj = stairRawProfile_0.Segments;
			if (obj != null)
			{
				goto IL_0018;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<StairRawProfileSegment>();
		goto IL_0018;
		IL_0018:
		List<StairRawProfileSegment> list2 = (List<StairRawProfileSegment>)obj;
		foreach (StairRawProfileSegment item in list2)
		{
			NkGcS19E46g(list, item.Start);
			NkGcS19E46g(list, item.End);
		}
		for (int i = 0; i < list2.Count; i++)
		{
			for (int j = i + 1; j < list2.Count; j++)
			{
				if (EPxcSunwEC0(list2[i], list2[j], out var stairPlanPoint_))
				{
					NkGcS19E46g(list, stairPlanPoint_);
				}
			}
		}
		return list;
	}

	private static bool EPxcSunwEC0(StairRawProfileSegment stairRawProfileSegment_0, StairRawProfileSegment stairRawProfileSegment_1, out StairPlanPoint stairPlanPoint_3)
	{
		stairPlanPoint_3 = null;
		double num = stairRawProfileSegment_0.End.X - stairRawProfileSegment_0.Start.X;
		double num2 = stairRawProfileSegment_0.End.Y - stairRawProfileSegment_0.Start.Y;
		double num3 = stairRawProfileSegment_1.End.X - stairRawProfileSegment_1.Start.X;
		double num4 = stairRawProfileSegment_1.End.Y - stairRawProfileSegment_1.Start.Y;
		double num5 = num * num4 - num2 * num3;
		if (Math.Abs(num5) > 1E-09)
		{
			double num6 = stairRawProfileSegment_1.Start.X - stairRawProfileSegment_0.Start.X;
			double num7 = stairRawProfileSegment_1.Start.Y - stairRawProfileSegment_0.Start.Y;
			double num8 = (num6 * num4 - num7 * num3) / num5;
			double num9 = (num6 * num2 - num7 * num) / num5;
			if (!(num8 >= -1E-06) || num8 > 1.000001 || num9 < -1E-06 || !(num9 <= 1.000001))
			{
				return false;
			}
			stairPlanPoint_3 = new StairPlanPoint(stairRawProfileSegment_0.Start.X + num8 * num, stairRawProfileSegment_0.Start.Y + num8 * num2);
			return true;
		}
		return false;
	}

	private static void NkGcS19E46g(ICollection<StairPlanPoint> icollection_0, StairPlanPoint stairPlanPoint_3)
	{
		if (stairPlanPoint_3 != null && !icollection_0.Any((StairPlanPoint existing) => FiGcS71VN8Q(existing, stairPlanPoint_3) <= 1.0))
		{
			icollection_0.Add(new StairPlanPoint(stairPlanPoint_3.X, stairPlanPoint_3.Y));
		}
	}

	private static double FiGcS71VN8Q(StairPlanPoint stairPlanPoint_3, StairPlanPoint stairPlanPoint_4)
	{
		return Math.Sqrt(Math.Pow(stairPlanPoint_4.X - stairPlanPoint_3.X, 2.0) + Math.Pow(stairPlanPoint_4.Y - stairPlanPoint_3.Y, 2.0));
	}

	private static double It9cSOxdtxt(Point point_21, Point point_22)
	{
		double num = point_22.X - point_21.X;
		double num2 = point_22.Y - point_21.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	private void UTgcSqcK7Qx(StairImportedPlan stairImportedPlan_1, StairLayout stairLayout_0, Func<StairPlanPoint, Point> func_2)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		Brush stroke = (TryFindResource("WarningBrush") as Brush) ?? Brushes.Orange;
		for (int i = 1; i < stairImportedPlan_1.IntervalCount; i++)
		{
			if (stairImportedPlan_1.IsFlatInterval(i) || !stairImportedPlan_1.IsWinderInterval(i - 1))
			{
				continue;
			}
			IReadOnlyList<StairPlanPoint> intervalPolygonStartPart = stairImportedPlan_1.GetIntervalPolygonStartPart(i, stairLayout_0.WaistThicknessMm);
			if (intervalPolygonStartPart.Count < 3)
			{
				continue;
			}
			Polygon polygon = new Polygon
			{
				Stroke = stroke,
				StrokeThickness = 2.0,
				Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(38, 0, 160, 220)),
				IsHitTestVisible = false,
				ToolTip = "Bản đứng nối bản xiên với bản góc rẻ quạt"
			};
			foreach (StairPlanPoint item in intervalPolygonStartPart)
			{
				polygon.Points.Add(func_2(item));
			}
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(polygon);
		}
	}

	private void oVccSgNZ6jD(object sender, MouseButtonEventArgs e)
	{
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		object obj2;
		if (!RJycuEtqPnr)
		{
			System.Windows.Shapes.Line obj = sender as System.Windows.Shapes.Line;
			if (obj != null)
			{
				object tag = obj.Tag;
				if (tag == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = tag.ToString();
					if (obj2 != null)
					{
						goto IL_0038;
					}
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = string.Empty;
			goto IL_0038;
		}
		y4tcSS76Nnw(e.GetPosition((IInputElement)PlanPreviewCanvas), e.ClickCount);
		e.Handled = true;
		return;
		IL_0038:
		string mx2hnAo0UDV = (string)obj2;
		if (string.IsNullOrEmpty(mx2hnAo0UDV))
		{
			return;
		}
		e.Handled = true;
		List<StairRawProfileSegment> list = qplcu5B7ySW?.RawProfile?.Segments;
		bool flag = (Keyboard.Modifiers & (ModifierKeys)4) == (ModifierKeys)4;
		bool flag2 = (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2;
		int num = list?.FindIndex((StairRawProfileSegment segment) => string.Equals(segment.Id, mx2hnAo0UDV, StringComparison.Ordinal)) ?? (-1);
		int num2 = list?.FindIndex((StairRawProfileSegment segment) => string.Equals(segment.Id, LAscuO4lBDE, StringComparison.Ordinal)) ?? (-1);
		if (!flag || list == null || num < 0 || num2 < 0)
		{
			if (!flag2)
			{
				LaucuqeVwbH.Clear();
				LaucuqeVwbH.Add(mx2hnAo0UDV);
				LAscuO4lBDE = mx2hnAo0UDV;
			}
			else
			{
				List<string> list2 = j3EcyOjENC8(qplcu5B7ySW?.RawProfile, mx2hnAo0UDV);
				if (!LaucuqeVwbH.Contains(mx2hnAo0UDV))
				{
					foreach (string item in list2)
					{
						if (!LaucuqeVwbH.Contains(item))
						{
							LaucuqeVwbH.Add(item);
						}
					}
				}
				else
				{
					foreach (string item2 in list2)
					{
						LaucuqeVwbH.Remove(item2);
					}
				}
				LAscuO4lBDE = mx2hnAo0UDV;
			}
		}
		else
		{
			int num3 = Math.Min(num2, num);
			int num4 = Math.Max(num2, num);
			LaucuqeVwbH.Clear();
			for (int num5 = num3; num5 <= num4; num5++)
			{
				LaucuqeVwbH.Add(list[num5].Id);
			}
		}
		BLocyqeBhu7();
		StairRawProfileSegment stairRawProfileSegment_ = ((list != null) ? list.FirstOrDefault((StairRawProfileSegment segment) => string.Equals(segment.Id, mx2hnAo0UDV, StringComparison.Ordinal)) : null);
		if (!LYMcudn2sBh.HasValue || qplcu5B7ySW?.RawProfile == null)
		{
			StatusFooter.StatusText = N1Gcy7wqMsc(stairRawProfileSegment_);
			qoscS2wnAsS(hO1cSnhc9D7());
			return;
		}
		StairRawProfileKind value = LYMcudn2sBh.Value;
		List<StairRawProfileSegment> list3 = zE2cy1mHmcA(qplcu5B7ySW.RawProfile, LaucuqeVwbH);
		foreach (StairRawProfileSegment item3 in list3)
		{
			item3.Kind = value;
		}
		if (list3.Count > 0)
		{
			Xsbcu7t6c6c = true;
		}
		int count = list3.Count;
		StatusFooter.StatusText = $"Đã gán {count} đường thành {A3TcyKXgHBS(value)}. " + "Bấm tiếp để gán, ESC để thoát.";
		qoscS2wnAsS(hO1cSnhc9D7());
	}

	private static Brush PF2cSakjtNw(StairRawProfileKind stairRawProfileKind_0)
	{
		return stairRawProfileKind_0 switch
		{
			StairRawProfileKind.LandingBoundary => (Brush)Brushes.DarkOrange, 
			StairRawProfileKind.RunBoundary => Brushes.MediumSeaGreen, 
			StairRawProfileKind.Riser => Brushes.Gainsboro, 
			StairRawProfileKind.StairPath => Brushes.DodgerBlue, 
			_ => Brushes.IndianRed, 
		};
	}

	private void cB1cSKua1DJ(StairLayout stairLayout_0)
	{
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0744: Unknown result type (might be due to invalid IL or missing references)
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0985: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		if (PlanLegendText != null)
		{
			PlanLegendText.Text = "Kết quả nhận diện — Cyan: Vế thang  •  Purple: Chiếu nghỉ  •  Cam: Bậc rẻ quạt  •  Lục: Cong (arc)  •  Vàng: Ô đang chọn  •  Viền cam: Bản đứng nối sau góc rẻ quạt  •  Mũi tên: Hướng đi lên  •  Số: Thứ tự bậc";
		}
		StairImportedPlan importedPlan = stairLayout_0.ImportedPlan;
		importedPlan.GetBounds(out var dixhndYAbVw, out var ULshnzLHD9j, out var maxX, out var maxY);
		double mXthnp9e0jJ = Math.Min((((FrameworkElement)PlanPreviewCanvas).ActualWidth - 140.0) / Math.Max(100.0, maxX - dixhndYAbVw), (((FrameworkElement)PlanPreviewCanvas).ActualHeight - 140.0) / Math.Max(100.0, maxY - ULshnzLHD9j));
		Func<StairPlanPoint, Point> func = (StairPlanPoint point) =>
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			return new Point(70.0 + (point.X - dixhndYAbVw) * mXthnp9e0jJ, ((FrameworkElement)PlanPreviewCanvas).ActualHeight - 70.0 - (point.Y - ULshnzLHD9j) * mXthnp9e0jJ);
		};
		Brush brush = (TryFindResource("PrimaryBrush") as Brush) ?? Brushes.Teal;
		Brush brush2 = (TryFindResource("AccentBrush") as Brush) ?? Brushes.MediumPurple;
		Brush brush3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 152, 48));
		Brush brush4 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(96, 220, 160));
		Brush brush_ = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 220, byte.MaxValue));
		List<Point> list = new List<Point>();
		int num = 0;
		for (int num2 = 0; num2 < importedPlan.IntervalCount; num2++)
		{
			IReadOnlyList<StairPlanPoint> intervalPolygon = importedPlan.GetIntervalPolygon(num2);
			bool flag = importedPlan.IsLandingInterval(num2);
			bool flag2 = importedPlan.IsWinderInterval(num2);
			bool flag3 = importedPlan.IsCurvedInterval(num2);
			bool flag4 = uZOcuzqc3QO.Contains(num2);
			Brush brush5;
			if (flag3)
			{
				brush5 = brush4;
			}
			else if (flag2)
			{
				brush5 = brush3;
			}
			else
			{
				brush5 = (flag ? brush2 : brush);
			}
			Polygon polygon = new Polygon
			{
				Stroke = (flag4 ? Brushes.Gold : brush5),
				StrokeThickness = ((!flag4) ? 1.5 : 3.0),
				Fill = new SolidColorBrush(((SolidColorBrush)brush5).Color)
				{
					Opacity = (flag ? 0.32 : ((!(flag2 | flag3)) ? 0.18 : 0.3))
				}
			};
			foreach (StairPlanPoint item in intervalPolygon)
			{
				polygon.Points.Add(func(item));
			}
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(polygon);
			Polygon polygon2 = new Polygon
			{
				Fill = Brushes.Transparent,
				Stroke = null,
				Cursor = Cursors.Hand,
				Tag = num2,
				ToolTip = $"Khoảng {num2 + 1} — {bBFcyFJrgEH(importedPlan, num2)}"
			};
			foreach (StairPlanPoint item2 in intervalPolygon)
			{
				polygon2.Points.Add(func(item2));
			}
			polygon2.MouseLeftButtonDown += sDncyYgag3H;
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(polygon2);
			StairPlanPoint midPoint = importedPlan.Divisions[num2].MidPoint;
			StairPlanPoint midPoint2 = importedPlan.Divisions[num2 + 1].MidPoint;
			StairPlanPoint arg = new StairPlanPoint(midPoint.X * 0.35 + midPoint2.X * 0.65, midPoint.Y * 0.35 + midPoint2.Y * 0.65);
			if (importedPlan.IntervalHasRise(num2))
			{
				num++;
				qMacSdb2ACy((System.Windows.Controls.Panel)PlanPreviewCanvas, func(arg), num, brush_);
			}
			if (num2 == 0)
			{
				list.Add(func(midPoint));
			}
			list.Add(func(midPoint2));
		}
		UTgcSqcK7Qx(importedPlan, stairLayout_0, func);
		for (int num3 = 0; num3 < list.Count - 1; num3++)
		{
			UIElementCollection children = ((System.Windows.Controls.Panel)PlanPreviewCanvas).Children;
			System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
			Point val = list[num3];
			line.X1 = val.X;
			val = list[num3];
			line.Y1 = val.Y;
			val = list[num3 + 1];
			line.X2 = val.X;
			val = list[num3 + 1];
			line.Y2 = val.Y;
			line.Stroke = Brushes.DeepSkyBlue;
			line.StrokeThickness = 1.5;
			line.StrokeDashArray = new DoubleCollection { 5.0, 3.0 };
			children.Add(line);
		}
		if (list.Count >= 2)
		{
			jVEcWU0XEGt((System.Windows.Controls.Panel)PlanPreviewCanvas, list[list.Count - 2], list[list.Count - 1], Brushes.DeepSkyBlue);
		}
		List<StairSectionBuilder.NajRTRhL3NXQFKk4gihb> list2 = StairSectionBuilder.UX7cqOR1NtI(importedPlan, stairLayout_0.ActualRiserMm, stairLayout_0.TreadFinishMm);
		SolidColorBrush brush_2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 200, 60));
		for (int num4 = 0; num4 < list2.Count; num4++)
		{
			StairSectionBuilder.NajRTRhL3NXQFKk4gihb najRTRhL3NXQFKk4gihb = list2[num4];
			if (najRTRhL3NXQFKk4gihb.StartMid != null && najRTRhL3NXQFKk4gihb.EndMid != null)
			{
				s4acStINEdP((System.Windows.Controls.Panel)PlanPreviewCanvas, func(najRTRhL3NXQFKk4gihb.StartMid), func(najRTRhL3NXQFKk4gihb.EndMid), $"{num4 + 1}-{num4 + 1}", brush_2);
			}
		}
		if (mC1cOMREp7d)
		{
			z2ScO9FHfE1 = importedPlan.GetBeamCandidateEdges(stairLayout_0.MortarThicknessMm, stairLayout_0.TreadFinishMm, stairLayout_0.ActualRiserMm);
		}
		if (mC1cOMREp7d)
		{
			for (int num5 = 0; num5 < z2ScO9FHfE1.Count; num5++)
			{
				StairImportedEdge IjChsnJJSDg = z2ScO9FHfE1[num5];
				Point val2 = func(IjChsnJJSDg.Start);
				Point val3 = func(IjChsnJJSDg.End);
				bool flag5 = AcNcOlVH2fe.Any((StairLandingBeam existing) => IDPcySpV3EL(existing.Start, IjChsnJJSDg.Start) && IDPcySpV3EL(existing.End, IjChsnJJSDg.End));
				((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = val2.X,
					Y1 = val2.Y,
					X2 = val3.X,
					Y2 = val3.Y,
					Stroke = ((!flag5) ? Brushes.OrangeRed : Brushes.Gold),
					StrokeThickness = ((!flag5) ? 2.0 : 4.0),
					StrokeDashArray = ((!flag5) ? new DoubleCollection { 4.0, 3.0 } : null),
					IsHitTestVisible = false
				});
				System.Windows.Shapes.Line line2 = new System.Windows.Shapes.Line
				{
					X1 = val2.X,
					Y1 = val2.Y,
					X2 = val3.X,
					Y2 = val3.Y,
					Stroke = Brushes.Transparent,
					StrokeThickness = 14.0,
					Cursor = Cursors.Hand,
					Tag = num5,
					ToolTip = ((!flag5) ? "Nhấp để đặt dầm ở cạnh này" : "Nhấp để bỏ dầm ở cạnh này")
				};
				line2.MouseLeftButtonDown += G35cyym4sBx;
				((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(line2);
			}
		}
		SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 210, 60));
		foreach (StairLandingBeam item3 in AcNcOlVH2fe)
		{
			if (!item3.IsValid)
			{
				continue;
			}
			Polygon polygon3 = new Polygon
			{
				Stroke = stroke,
				StrokeThickness = 2.0,
				Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(70, byte.MaxValue, 210, 60))
			};
			foreach (StairPlanPoint item4 in item3.BuildPlanSection())
			{
				polygon3.Points.Add(func(item4));
			}
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(polygon3);
		}
		lpKcS0ILSNX(PlanPreviewCanvas, Xk5c1iDOU4i, xAKc1lHFoym);
	}

	private void KSxcSE7T0d2(List<StairImportedEdge> list_14, Func<StairPlanPoint, Point> func_2)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		z2ScO9FHfE1 = list_14 ?? new List<StairImportedEdge>();
		if (!mC1cOMREp7d)
		{
			return;
		}
		for (int i = 0; i < z2ScO9FHfE1.Count; i++)
		{
			StairImportedEdge MlMhsHk5WjM = z2ScO9FHfE1[i];
			Point val = func_2(MlMhsHk5WjM.Start);
			Point val2 = func_2(MlMhsHk5WjM.End);
			bool flag = AcNcOlVH2fe.Any((StairLandingBeam existing) => IDPcySpV3EL(existing.Start, MlMhsHk5WjM.Start) && IDPcySpV3EL(existing.End, MlMhsHk5WjM.End));
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Stroke = ((!flag) ? Brushes.OrangeRed : Brushes.Gold),
				StrokeThickness = ((!flag) ? 2.0 : 4.0),
				StrokeDashArray = ((!flag) ? new DoubleCollection { 4.0, 3.0 } : null),
				IsHitTestVisible = false
			});
			System.Windows.Shapes.Line line = new System.Windows.Shapes.Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Stroke = Brushes.Transparent,
				StrokeThickness = 14.0,
				Cursor = Cursors.Hand,
				Tag = i,
				ToolTip = $"Đặt dầm tại cạnh này\nDài {MlMhsHk5WjM.LengthMm:N0} mm\nMặt bê tông: đầu {MlMhsHk5WjM.StartTopMm:N1} mm → cuối {MlMhsHk5WjM.EndTopMm:N1} mm"
			};
			line.MouseLeftButtonDown += G35cyym4sBx;
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(line);
		}
	}

	private void XV5cS4Db7tX(StairLayout stairLayout_0, Func<Point, Point> func_2, Brush brush_17, Brush brush_18)
	{
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		TwoFlightStairGeometry twoFlightStairGeometry2 = StairPresetGeometryBuilder.iU6cFeeZVkJ(stairLayout_0);
		for (int i = 0; i < twoFlightStairGeometry2.WinderSteps.Count; i++)
		{
			StairStepGeometry stairStepGeometry = twoFlightStairGeometry2.WinderSteps[i];
			Polygon polygon = new Polygon
			{
				Stroke = brush_17,
				StrokeThickness = ((i != 0) ? 1.5 : 2.0),
				Fill = ((i != 0) ? Brushes.Transparent : new SolidColorBrush(System.Windows.Media.Color.FromArgb(55, 0, 160, 220)))
			};
			foreach (StairPoint3 item in stairStepGeometry.PlanPolygon)
			{
				polygon.Points.Add(func_2(new Point(item.X, item.Y)));
			}
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(polygon);
			qMacSdb2ACy((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(new Point(stairStepGeometry.LabelPoint.X, stairStepGeometry.LabelPoint.Y)), stairStepGeometry.StepNumber, brush_18);
		}
		Polygon polygon2 = new Polygon
		{
			Stroke = ((TryFindResource("WarningBrush") as Brush) ?? Brushes.Orange),
			StrokeThickness = 2.0,
			Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(45, 0, 160, 220))
		};
		foreach (StairPoint3 item2 in twoFlightStairGeometry2.VerticalConnectorBoundary)
		{
			polygon2.Points.Add(func_2(new Point(item2.X, item2.Y)));
		}
		((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(polygon2);
		if (!string.IsNullOrEmpty(twoFlightStairGeometry2.ValidationError))
		{
			StatusFooter.StatusText = twoFlightStairGeometry2.ValidationError;
			StatusFooter.StatusType = StatusLevel.Error;
		}
		vvFcSkJn6Ut(stairLayout_0, func_2, brush_17);
	}

	private void xG6cSogGcGP(StairLayout stairLayout_0, Func<Point, Point> func_2, Brush brush_17, Brush brush_18)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry2 = StairPresetGeometryBuilder.eNGcFlGicui(stairLayout_0);
		foreach (StairStepGeometry item in threeFlightWinderStairGeometry2.FirstWinderSteps.Concat(threeFlightWinderStairGeometry2.SecondWinderSteps))
		{
			bool flag = item == threeFlightWinderStairGeometry2.FirstWinderSteps.FirstOrDefault() || item == threeFlightWinderStairGeometry2.SecondWinderSteps.FirstOrDefault();
			Polygon polygon = new Polygon
			{
				Stroke = brush_17,
				StrokeThickness = ((!flag) ? 1.5 : 2.0),
				Fill = ((!flag) ? Brushes.Transparent : new SolidColorBrush(System.Windows.Media.Color.FromArgb(55, 0, 160, 220)))
			};
			foreach (StairPoint3 item2 in item.PlanPolygon)
			{
				polygon.Points.Add(func_2(new Point(item2.X, item2.Y)));
			}
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(polygon);
			qMacSdb2ACy((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(new Point(item.LabelPoint.X, item.LabelPoint.Y)), item.StepNumber, brush_18);
		}
		Brush brush_19 = (TryFindResource("WarningBrush") as Brush) ?? Brushes.Orange;
		V0JcSY02WgI(threeFlightWinderStairGeometry2.FirstConnectorBoundary, func_2, brush_19);
		V0JcSY02WgI(threeFlightWinderStairGeometry2.SecondConnectorBoundary, func_2, brush_19);
		if (!string.IsNullOrEmpty(threeFlightWinderStairGeometry2.ValidationError))
		{
			StatusFooter.StatusText = threeFlightWinderStairGeometry2.ValidationError;
			StatusFooter.StatusType = StatusLevel.Error;
		}
		vvFcSkJn6Ut(stairLayout_0, func_2, brush_17);
	}

	private void vvFcSkJn6Ut(StairLayout stairLayout_0, Func<Point, Point> func_2, Brush brush_17)
	{
		try
		{
			StairSketchData stairSketchData = NativeStairGeometryBuilder.Pl4cYNrh12y(stairLayout_0).Runs.FirstOrDefault()?.Sketch;
			if (stairSketchData == null)
			{
				return;
			}
			Brush brush_18 = (TryFindResource("PrimaryBrush") as Brush) ?? Brushes.Teal;
			Brush brush_19 = (TryFindResource("AccentBrush") as Brush) ?? Brushes.MediumPurple;
			foreach (StairSketchCurve boundary in stairSketchData.Boundaries)
			{
				wDxcSAQKI5y(boundary, func_2, brush_18, 2.0);
			}
			foreach (StairSketchCurve path in stairSketchData.Paths)
			{
				wDxcSAQKI5y(path, func_2, brush_19, 2.0, bool_35: false);
			}
			foreach (StairSketchCurve riser in stairSketchData.Risers)
			{
				wDxcSAQKI5y(riser, func_2, brush_17, 1.5);
			}
		}
		catch (Exception ex)
		{
			StatusFooter.StatusText = ex.Message;
			StatusFooter.StatusType = StatusLevel.Error;
		}
	}

	private void wDxcSAQKI5y(StairSketchCurve stairSketchCurve_0, Func<Point, Point> func_2, Brush brush_17, double double_19, bool bool_35 = true)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		if (!stairSketchCurve_0.IsArc || stairSketchCurve_0.ArcCenter == null || stairSketchCurve_0.ArcPoint == null)
		{
			Point val = func_2(new Point(stairSketchCurve_0.Start.X, stairSketchCurve_0.Start.Y));
			Point val2 = func_2(new Point(stairSketchCurve_0.End.X, stairSketchCurve_0.End.Y));
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Stroke = brush_17,
				StrokeThickness = double_19,
				IsHitTestVisible = false
			});
			return;
		}
		double num = Math.Atan2(stairSketchCurve_0.Start.Y - stairSketchCurve_0.ArcCenter.Y, stairSketchCurve_0.Start.X - stairSketchCurve_0.ArcCenter.X);
		double num2 = Math.Atan2(stairSketchCurve_0.ArcPoint.Y - stairSketchCurve_0.ArcCenter.Y, stairSketchCurve_0.ArcPoint.X - stairSketchCurve_0.ArcCenter.X);
		double num3 = Math.Atan2(stairSketchCurve_0.End.Y - stairSketchCurve_0.ArcCenter.Y, stairSketchCurve_0.End.X - stairSketchCurve_0.ArcCenter.X);
		double num4 = dI5cSFegg8T(num3 - num);
		double num5 = ((!(dI5cSFegg8T(num2 - num) <= num4 + 1E-09)) ? (0.0 - dI5cSFegg8T(num - num3)) : num4);
		double num6 = Math.Sqrt(Math.Pow(stairSketchCurve_0.Start.X - stairSketchCurve_0.ArcCenter.X, 2.0) + Math.Pow(stairSketchCurve_0.Start.Y - stairSketchCurve_0.ArcCenter.Y, 2.0));
		Polyline polyline = new Polyline
		{
			Stroke = brush_17,
			StrokeThickness = Math.Max(2.5, double_19),
			IsHitTestVisible = false
		};
		for (int i = 0; i <= 12; i++)
		{
			double num7 = num + num5 * (double)i / 12.0;
			polyline.Points.Add(func_2(new Point(stairSketchCurve_0.ArcCenter.X + Math.Cos(num7) * num6, stairSketchCurve_0.ArcCenter.Y + Math.Sin(num7) * num6)));
		}
		((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(polyline);
		if (bool_35)
		{
			Point val3 = func_2(new Point(stairSketchCurve_0.ArcPoint.X, stairSketchCurve_0.ArcPoint.Y));
			System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
			{
				Width = 16.0,
				Height = 16.0,
				Stroke = ((TryFindResource("WarningBrush") as Brush) ?? Brushes.Orange),
				StrokeThickness = 1.5,
				Fill = Brushes.Transparent,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element, val3.X - 8.0);
			Canvas.SetTop(element, val3.Y - 8.0);
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(element);
			TextBlock element2 = new TextBlock
			{
				Text = "R5",
				Foreground = ((TryFindResource("WarningBrush") as Brush) ?? Brushes.Orange),
				FontSize = 10.0,
				FontWeight = FontWeights.SemiBold,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element2, val3.X + 9.0);
			Canvas.SetTop(element2, val3.Y - 14.0);
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(element2);
		}
	}

	private static double dI5cSFegg8T(double double_19)
	{
		double num = Math.PI * 2.0;
		double_19 %= num;
		if (!(double_19 >= 0.0))
		{
			return double_19 + num;
		}
		return double_19;
	}

	private void V0JcSY02WgI(IReadOnlyList<StairPoint3> ireadOnlyList_0, Func<Point, Point> func_2, Brush brush_17)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count < 3)
		{
			return;
		}
		Polygon polygon = new Polygon
		{
			Stroke = brush_17,
			StrokeThickness = 2.0,
			Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(38, 0, 160, 220))
		};
		foreach (StairPoint3 item in ireadOnlyList_0)
		{
			polygon.Points.Add(func_2(new Point(item.X, item.Y)));
		}
		((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(polygon);
	}

	private static void qMacSdb2ACy(System.Windows.Controls.Panel panel_0, Point point_21, int int_11, Brush brush_17)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = int_11.ToString(),
			FontSize = 11.0,
			FontWeight = FontWeights.Bold,
			Foreground = brush_17,
			Background = Brushes.Transparent,
			Padding = new Thickness(0.0)
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		double x = point_21.X;
		Size desiredSize = textBlock.DesiredSize;
		Canvas.SetLeft(textBlock, x - desiredSize.Width / 2.0);
		double y = point_21.Y;
		desiredSize = textBlock.DesiredSize;
		Canvas.SetTop(textBlock, y - desiredSize.Height / 2.0);
		panel_0.Children.Add(textBlock);
	}

	private static void xhWcSpsPbyp(System.Windows.Controls.Panel panel_0, StairLayout stairLayout_0, List<StairFootprintHelper.XTEcbDhxh0e12LTdepbK> list_14, Func<Point, Point> func_2, Brush brush_17)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		if (list_14.Count == 0)
		{
			return;
		}
		double stairWidthMm = stairLayout_0.StairWidthMm;
		double depth = list_14[0].Depth;
		Point arg = new Point(stairWidthMm / 2.0, -300.0);
		s4acStINEdP(point_22: func_2(new Point(stairWidthMm / 2.0, depth + stairLayout_0.LandingDepthMm + 300.0)), panel_0: panel_0, point_21: func_2(arg), string_30: "1-1", brush_17: brush_17);
		if ((stairLayout_0.Preset != StairPreset.LShape && stairLayout_0.Preset != StairPreset.LShapeWinder) || list_14.Count < 3)
		{
			if (stairLayout_0.Preset != StairPreset.ThreeFlightUWinder || list_14.Count < 5)
			{
				if (stairLayout_0.Preset != StairPreset.ThreeFlightU || list_14.Count < 5)
				{
					if (stairLayout_0.Preset == StairPreset.UShape && list_14.Count >= 3)
					{
						Point arg2 = new Point(-300.0, depth + stairLayout_0.LandingDepthMm / 2.0);
						s4acStINEdP(point_22: func_2(new Point(2.0 * stairWidthMm + stairLayout_0.FlightGapMm + 300.0, depth + stairLayout_0.LandingDepthMm / 2.0)), panel_0: panel_0, point_21: func_2(arg2), string_30: "2-2", brush_17: brush_17);
						Point arg3 = new Point(stairWidthMm + stairLayout_0.FlightGapMm + stairWidthMm / 2.0, -300.0);
						s4acStINEdP(point_22: func_2(new Point(stairWidthMm + stairLayout_0.FlightGapMm + stairWidthMm / 2.0, depth + stairLayout_0.LandingDepthMm + 300.0)), panel_0: panel_0, point_21: func_2(arg3), string_30: "3-3", brush_17: brush_17);
					}
				}
				else
				{
					ThreeFlightStairGeometry threeFlightStairGeometry2 = StairPresetGeometryBuilder.RCwcFMDoaBH(stairLayout_0);
					Point arg4 = new Point(-300.0, depth + stairWidthMm / 2.0);
					s4acStINEdP(point_22: func_2(new Point(stairLayout_0.TotalWidthMm + 300.0, depth + stairWidthMm / 2.0)), panel_0: panel_0, point_21: func_2(arg4), string_30: "2-2", brush_17: brush_17);
					double x = threeFlightStairGeometry2.Flight3StartCenter.X;
					Point arg5 = new Point(x, depth - threeFlightStairGeometry2.Flight3LengthMm - 300.0);
					s4acStINEdP(point_22: func_2(new Point(x, depth + stairWidthMm + 300.0)), panel_0: panel_0, point_21: func_2(arg5), string_30: "3-3", brush_17: brush_17);
				}
			}
			else
			{
				double depth2 = list_14[2].Depth;
				Point arg6 = new Point(-300.0, depth + stairWidthMm / 2.0);
				s4acStINEdP(point_22: func_2(new Point(2.0 * stairWidthMm + depth2 + 300.0, depth + stairWidthMm / 2.0)), panel_0: panel_0, point_21: func_2(arg6), string_30: "2-2", brush_17: brush_17);
				double num = stairWidthMm + depth2 + stairWidthMm / 2.0;
				Point arg7 = new Point(num, depth - list_14[4].Depth - 300.0);
				s4acStINEdP(point_22: func_2(new Point(num, depth + stairWidthMm + 300.0)), panel_0: panel_0, point_21: func_2(arg7), string_30: "3-3", brush_17: brush_17);
			}
		}
		else
		{
			Point arg8 = new Point(-300.0, depth + stairWidthMm / 2.0);
			s4acStINEdP(point_22: func_2(new Point(stairWidthMm + list_14[2].Depth + 300.0, depth + stairWidthMm / 2.0)), panel_0: panel_0, point_21: func_2(arg8), string_30: "2-2", brush_17: brush_17);
		}
	}

	private static void s4acStINEdP(System.Windows.Controls.Panel panel_0, Point point_21, Point point_22, string string_30, Brush brush_17)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		panel_0.Children.Add(new System.Windows.Shapes.Line
		{
			X1 = point_21.X,
			Y1 = point_21.Y,
			X2 = point_22.X,
			Y2 = point_22.Y,
			Stroke = brush_17,
			StrokeThickness = 1.8,
			StrokeDashArray = new DoubleCollection { 6.0, 4.0 }
		});
		MmHcSzuCGDn(panel_0, point_21, string_30, brush_17);
		MmHcSzuCGDn(panel_0, point_22, string_30, brush_17);
	}

	private static void MmHcSzuCGDn(System.Windows.Controls.Panel panel_0, Point point_21, string string_30, Brush brush_17)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		TextBlock child = new TextBlock
		{
			Text = string_30,
			FontSize = 10.0,
			FontWeight = FontWeights.Bold,
			Foreground = Brushes.White
		};
		Border border = new Border
		{
			Background = brush_17,
			CornerRadius = new CornerRadius(10.0),
			Padding = new Thickness(4.0, 2.0, 4.0, 2.0),
			Child = child
		};
		border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		double x = point_21.X;
		Size desiredSize = border.DesiredSize;
		Canvas.SetLeft(border, x - desiredSize.Width / 2.0);
		double y = point_21.Y;
		desiredSize = border.DesiredSize;
		Canvas.SetTop(border, y - desiredSize.Height / 2.0);
		panel_0.Children.Add(border);
	}

	private void kAIcWVB1mxG(StairLayout stairLayout_0, List<StairFootprintHelper.XTEcbDhxh0e12LTdepbK> list_14, Func<Point, Point> func_2, Brush brush_17)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0821: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_0870: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_087e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_0899: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08de: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_092e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_0938: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		if (list_14.Count == 0)
		{
			return;
		}
		StairFootprintHelper.XTEcbDhxh0e12LTdepbK xTEcbDhxh0e12LTdepbK = list_14[0];
		Point arg = Add(xTEcbDhxh0e12LTdepbK.N2Hhxw1E94J, RN4cuLCGd8L(xTEcbDhxh0e12LTdepbK.Direction, xTEcbDhxh0e12LTdepbK.Depth * 0.1));
		Point val = Add(xTEcbDhxh0e12LTdepbK.N2Hhxw1E94J, RN4cuLCGd8L(xTEcbDhxh0e12LTdepbK.Direction, xTEcbDhxh0e12LTdepbK.Depth));
		if (list_14.Count == 1 || stairLayout_0.Preset == StairPreset.Straight)
		{
			Point arg2 = val;
			if (list_14.Count <= 2)
			{
				if (list_14.Count > 1)
				{
					arg2 = Add(list_14[1].N2Hhxw1E94J, RN4cuLCGd8L(list_14[1].Direction, list_14[1].Depth));
				}
			}
			else
			{
				arg2 = Add(list_14[2].N2Hhxw1E94J, RN4cuLCGd8L(list_14[2].Direction, list_14[2].Depth * 0.9));
			}
			jVEcWU0XEGt((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(arg), func_2(arg2), brush_17);
		}
		else if (stairLayout_0.Preset != StairPreset.LShapeWinder || list_14.Count < 3)
		{
			if (stairLayout_0.Preset != StairPreset.ThreeFlightU || list_14.Count < 5)
			{
				if (stairLayout_0.Preset != StairPreset.ThreeFlightUWinder || list_14.Count < 5)
				{
					Point val2;
					if (stairLayout_0.Preset != StairPreset.LShape || list_14.Count < 3)
					{
						if (stairLayout_0.Preset == StairPreset.UShape && list_14.Count >= 3)
						{
							StairFootprintHelper.XTEcbDhxh0e12LTdepbK xTEcbDhxh0e12LTdepbK2 = list_14[1];
							StairFootprintHelper.XTEcbDhxh0e12LTdepbK xTEcbDhxh0e12LTdepbK3 = list_14[2];
							Point arg3 = new Point(xTEcbDhxh0e12LTdepbK.N2Hhxw1E94J.X, xTEcbDhxh0e12LTdepbK2.N2Hhxw1E94J.Y + stairLayout_0.LandingDepthMm / 2.0);
							Point arg4 = new Point(xTEcbDhxh0e12LTdepbK3.N2Hhxw1E94J.X, xTEcbDhxh0e12LTdepbK2.N2Hhxw1E94J.Y + stairLayout_0.LandingDepthMm / 2.0);
							Point arg5 = Add(xTEcbDhxh0e12LTdepbK3.N2Hhxw1E94J, RN4cuLCGd8L(xTEcbDhxh0e12LTdepbK3.Direction, xTEcbDhxh0e12LTdepbK3.Depth * 0.9));
							UIElementCollection children = ((System.Windows.Controls.Panel)PlanPreviewCanvas).Children;
							System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
							val2 = func_2(arg);
							line.X1 = val2.X;
							val2 = func_2(arg);
							line.Y1 = val2.Y;
							val2 = func_2(arg3);
							line.X2 = val2.X;
							val2 = func_2(arg3);
							line.Y2 = val2.Y;
							line.Stroke = brush_17;
							line.StrokeThickness = 2.0;
							children.Add(line);
							UIElementCollection children2 = ((System.Windows.Controls.Panel)PlanPreviewCanvas).Children;
							System.Windows.Shapes.Line line2 = new System.Windows.Shapes.Line();
							val2 = func_2(arg3);
							line2.X1 = val2.X;
							val2 = func_2(arg3);
							line2.Y1 = val2.Y;
							val2 = func_2(arg4);
							line2.X2 = val2.X;
							val2 = func_2(arg4);
							line2.Y2 = val2.Y;
							line2.Stroke = brush_17;
							line2.StrokeThickness = 2.0;
							children2.Add(line2);
							jVEcWU0XEGt((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(arg4), func_2(arg5), brush_17);
						}
					}
					else
					{
						StairFootprintHelper.XTEcbDhxh0e12LTdepbK xTEcbDhxh0e12LTdepbK4 = list_14[1];
						StairFootprintHelper.XTEcbDhxh0e12LTdepbK xTEcbDhxh0e12LTdepbK5 = list_14[2];
						Point arg6 = new Point(xTEcbDhxh0e12LTdepbK.N2Hhxw1E94J.X, xTEcbDhxh0e12LTdepbK4.N2Hhxw1E94J.Y + stairLayout_0.StairWidthMm / 2.0);
						Point arg7 = Add(xTEcbDhxh0e12LTdepbK5.N2Hhxw1E94J, RN4cuLCGd8L(xTEcbDhxh0e12LTdepbK5.Direction, xTEcbDhxh0e12LTdepbK5.Depth * 0.9));
						UIElementCollection children3 = ((System.Windows.Controls.Panel)PlanPreviewCanvas).Children;
						System.Windows.Shapes.Line line3 = new System.Windows.Shapes.Line();
						val2 = func_2(arg);
						line3.X1 = val2.X;
						val2 = func_2(arg);
						line3.Y1 = val2.Y;
						val2 = func_2(arg6);
						line3.X2 = val2.X;
						val2 = func_2(arg6);
						line3.Y2 = val2.Y;
						line3.Stroke = brush_17;
						line3.StrokeThickness = 2.0;
						children3.Add(line3);
						jVEcWU0XEGt((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(arg6), func_2(arg7), brush_17);
					}
				}
				else
				{
					ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry2 = StairPresetGeometryBuilder.eNGcFlGicui(stairLayout_0);
					for (int i = 0; i < threeFlightWinderStairGeometry2.WalkLine.Count - 2; i++)
					{
						Point val3 = func_2(new Point(threeFlightWinderStairGeometry2.WalkLine[i].X, threeFlightWinderStairGeometry2.WalkLine[i].Y));
						Point val4 = func_2(new Point(threeFlightWinderStairGeometry2.WalkLine[i + 1].X, threeFlightWinderStairGeometry2.WalkLine[i + 1].Y));
						((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
						{
							X1 = val3.X,
							Y1 = val3.Y,
							X2 = val4.X,
							Y2 = val4.Y,
							Stroke = brush_17,
							StrokeThickness = 2.0
						});
					}
					int num = threeFlightWinderStairGeometry2.WalkLine.Count - 1;
					jVEcWU0XEGt((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(new Point(threeFlightWinderStairGeometry2.WalkLine[num - 1].X, threeFlightWinderStairGeometry2.WalkLine[num - 1].Y)), func_2(new Point(threeFlightWinderStairGeometry2.WalkLine[num].X, threeFlightWinderStairGeometry2.WalkLine[num].Y)), brush_17);
				}
			}
			else
			{
				ThreeFlightStairGeometry threeFlightStairGeometry2 = StairPresetGeometryBuilder.RCwcFMDoaBH(stairLayout_0);
				for (int j = 0; j < threeFlightStairGeometry2.WalkLine.Count - 2; j++)
				{
					Point val5 = func_2(new Point(threeFlightStairGeometry2.WalkLine[j].X, threeFlightStairGeometry2.WalkLine[j].Y));
					Point val6 = func_2(new Point(threeFlightStairGeometry2.WalkLine[j + 1].X, threeFlightStairGeometry2.WalkLine[j + 1].Y));
					((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
					{
						X1 = val5.X,
						Y1 = val5.Y,
						X2 = val6.X,
						Y2 = val6.Y,
						Stroke = brush_17,
						StrokeThickness = 2.0
					});
				}
				int num2 = threeFlightStairGeometry2.WalkLine.Count - 1;
				jVEcWU0XEGt((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(new Point(threeFlightStairGeometry2.WalkLine[num2 - 1].X, threeFlightStairGeometry2.WalkLine[num2 - 1].Y)), func_2(new Point(threeFlightStairGeometry2.WalkLine[num2].X, threeFlightStairGeometry2.WalkLine[num2].Y)), brush_17);
			}
		}
		else
		{
			TwoFlightStairGeometry twoFlightStairGeometry2 = StairPresetGeometryBuilder.iU6cFeeZVkJ(stairLayout_0);
			for (int k = 0; k < twoFlightStairGeometry2.WalkLine.Count - 2; k++)
			{
				Point val7 = func_2(new Point(twoFlightStairGeometry2.WalkLine[k].X, twoFlightStairGeometry2.WalkLine[k].Y));
				Point val8 = func_2(new Point(twoFlightStairGeometry2.WalkLine[k + 1].X, twoFlightStairGeometry2.WalkLine[k + 1].Y));
				((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = val7.X,
					Y1 = val7.Y,
					X2 = val8.X,
					Y2 = val8.Y,
					Stroke = brush_17,
					StrokeThickness = 2.0
				});
			}
			int num3 = twoFlightStairGeometry2.WalkLine.Count - 1;
			jVEcWU0XEGt((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(new Point(twoFlightStairGeometry2.WalkLine[num3 - 1].X, twoFlightStairGeometry2.WalkLine[num3 - 1].Y)), func_2(new Point(twoFlightStairGeometry2.WalkLine[num3].X, twoFlightStairGeometry2.WalkLine[num3].Y)), brush_17);
		}
	}

	private void SnAcWnQwMmv(StairLayout stairLayout_0, List<StairFootprintHelper.XTEcbDhxh0e12LTdepbK> list_14, Func<Point, Point> func_2, Brush brush_17, Brush brush_18)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0913: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09df: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a25: Unknown result type (might be due to invalid IL or missing references)
		if (list_14.Count == 0)
		{
			return;
		}
		StairFootprintHelper.XTEcbDhxh0e12LTdepbK xTEcbDhxh0e12LTdepbK = list_14[0];
		Point val = new Point(0.0, 0.0);
		Point val2 = new Point(stairLayout_0.StairWidthMm, 0.0);
		Point b = new Point(0.0, -500.0);
		FdhcWsRaNf5((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(val), func_2(val2), func_2(Add(val, b)), func_2(Add(val2, b)), $"{stairLayout_0.StairWidthMm:N0} mm", brush_17, brush_18);
		Point val3 = new Point(0.0, 0.0);
		Point val4 = new Point(0.0, xTEcbDhxh0e12LTdepbK.Depth);
		Point b2 = new Point(-550.0, 0.0);
		FdhcWsRaNf5((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(val3), func_2(val4), func_2(Add(val3, b2)), func_2(Add(val4, b2)), $"{xTEcbDhxh0e12LTdepbK.W9chxQ7Wo2v}x{stairLayout_0.TreadMm:N0} = {xTEcbDhxh0e12LTdepbK.Depth:N0} mm", brush_17, brush_18);
		if (list_14.Count > 1 && list_14[1].l87hx6lLV7q)
		{
			StairFootprintHelper.XTEcbDhxh0e12LTdepbK xTEcbDhxh0e12LTdepbK2 = list_14[1];
			Point val5 = new Point(0.0, xTEcbDhxh0e12LTdepbK.Depth);
			Point val6 = new Point(0.0, xTEcbDhxh0e12LTdepbK.Depth + xTEcbDhxh0e12LTdepbK2.Depth);
			FdhcWsRaNf5((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(val5), func_2(val6), func_2(Add(val5, b2)), func_2(Add(val6, b2)), (stairLayout_0.Preset != StairPreset.LShapeWinder) ? $"CN: {xTEcbDhxh0e12LTdepbK2.Depth:N0} mm" : $"Vùng rẻ quạt: {xTEcbDhxh0e12LTdepbK2.Depth:N0} mm", brush_17, brush_18);
		}
		if (list_14.Count < 3)
		{
			return;
		}
		StairFootprintHelper.XTEcbDhxh0e12LTdepbK xTEcbDhxh0e12LTdepbK3 = list_14[2];
		if (stairLayout_0.Preset == StairPreset.LShape || stairLayout_0.Preset == StairPreset.LShapeWinder)
		{
			Point val7 = new Point(stairLayout_0.StairWidthMm, xTEcbDhxh0e12LTdepbK.Depth + stairLayout_0.StairWidthMm);
			Point val8 = new Point(stairLayout_0.StairWidthMm + xTEcbDhxh0e12LTdepbK3.Depth, xTEcbDhxh0e12LTdepbK.Depth + stairLayout_0.StairWidthMm);
			Point b3 = new Point(0.0, 550.0);
			FdhcWsRaNf5((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(val7), func_2(val8), func_2(Add(val7, b3)), func_2(Add(val8, b3)), $"{xTEcbDhxh0e12LTdepbK3.W9chxQ7Wo2v}x{stairLayout_0.TreadMm:N0} = {xTEcbDhxh0e12LTdepbK3.Depth:N0} mm", brush_17, brush_18);
			if (stairLayout_0.Preset == StairPreset.LShapeWinder)
			{
				Point arg = new Point(0.0, xTEcbDhxh0e12LTdepbK.Depth);
				Point arg2 = new Point(stairLayout_0.StairWidthMm, xTEcbDhxh0e12LTdepbK.Depth + stairLayout_0.StairWidthMm);
				FdhcWsRaNf5((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(arg), func_2(arg2), func_2(new Point(arg.X - 250.0, arg.Y + 250.0)), func_2(new Point(arg2.X - 250.0, arg2.Y + 250.0)), $"Rẻ quạt: {stairLayout_0.WinderStepCount} bậc", brush_17, brush_18);
			}
		}
		else if (stairLayout_0.Preset != StairPreset.UShape)
		{
			if (stairLayout_0.Preset != StairPreset.ThreeFlightUWinder || list_14.Count < 5)
			{
				if (stairLayout_0.Preset == StairPreset.ThreeFlightU && list_14.Count >= 5)
				{
					ThreeFlightStairGeometry threeFlightStairGeometry2 = StairPresetGeometryBuilder.RCwcFMDoaBH(stairLayout_0);
					IReadOnlyList<int> readOnlyList = stairLayout_0.UWLTV370J76();
					Point arg3 = new Point(threeFlightStairGeometry2.LandingSizeMm, xTEcbDhxh0e12LTdepbK.Depth + stairLayout_0.StairWidthMm);
					Point arg4 = new Point(threeFlightStairGeometry2.LandingSizeMm + threeFlightStairGeometry2.Flight2LengthMm, arg3.Y);
					FdhcWsRaNf5((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(arg3), func_2(arg4), func_2(new Point(arg3.X, arg3.Y + 550.0)), func_2(new Point(arg4.X, arg4.Y + 550.0)), $"{readOnlyList[1]}x{stairLayout_0.TreadMm:N0} = {threeFlightStairGeometry2.Flight2LengthMm:N0} mm", brush_17, brush_18);
					Point arg5 = new Point(threeFlightStairGeometry2.Flight3StartCenter.X + stairLayout_0.StairWidthMm / 2.0, xTEcbDhxh0e12LTdepbK.Depth);
					Point arg6 = new Point(arg5.X, xTEcbDhxh0e12LTdepbK.Depth - threeFlightStairGeometry2.Flight3LengthMm);
					FdhcWsRaNf5((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(arg5), func_2(arg6), func_2(new Point(arg5.X + 550.0, arg5.Y)), func_2(new Point(arg6.X + 550.0, arg6.Y)), $"{readOnlyList[2]}x{stairLayout_0.TreadMm:N0} = {threeFlightStairGeometry2.Flight3LengthMm:N0} mm", brush_17, brush_18);
				}
			}
			else
			{
				ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry2 = StairPresetGeometryBuilder.eNGcFlGicui(stairLayout_0);
				Point arg7 = new Point(stairLayout_0.StairWidthMm, xTEcbDhxh0e12LTdepbK.Depth + stairLayout_0.StairWidthMm);
				Point arg8 = new Point(stairLayout_0.StairWidthMm + threeFlightWinderStairGeometry2.Flight2LengthMm, arg7.Y);
				FdhcWsRaNf5((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(arg7), func_2(arg8), func_2(new Point(arg7.X, arg7.Y + 550.0)), func_2(new Point(arg8.X, arg8.Y + 550.0)), $"{threeFlightWinderStairGeometry2.Flight2Risers}x{stairLayout_0.TreadMm:N0} = {threeFlightWinderStairGeometry2.Flight2LengthMm:N0} mm", brush_17, brush_18);
				Point arg9 = new Point(2.0 * stairLayout_0.StairWidthMm + threeFlightWinderStairGeometry2.Flight2LengthMm, xTEcbDhxh0e12LTdepbK.Depth);
				Point arg10 = new Point(arg9.X, xTEcbDhxh0e12LTdepbK.Depth - threeFlightWinderStairGeometry2.Flight3LengthMm);
				FdhcWsRaNf5((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(arg9), func_2(arg10), func_2(new Point(arg9.X + 550.0, arg9.Y)), func_2(new Point(arg10.X + 550.0, arg10.Y)), $"{threeFlightWinderStairGeometry2.Flight3Risers}x{stairLayout_0.TreadMm:N0} = {threeFlightWinderStairGeometry2.Flight3LengthMm:N0} mm", brush_17, brush_18);
			}
		}
		else
		{
			Point val9 = new Point(2.0 * stairLayout_0.StairWidthMm + stairLayout_0.FlightGapMm, xTEcbDhxh0e12LTdepbK.Depth);
			Point val10 = new Point(2.0 * stairLayout_0.StairWidthMm + stairLayout_0.FlightGapMm, xTEcbDhxh0e12LTdepbK.Depth - xTEcbDhxh0e12LTdepbK3.Depth);
			Point b4 = new Point(550.0, 0.0);
			FdhcWsRaNf5((System.Windows.Controls.Panel)PlanPreviewCanvas, func_2(val9), func_2(val10), func_2(Add(val9, b4)), func_2(Add(val10, b4)), $"{xTEcbDhxh0e12LTdepbK3.W9chxQ7Wo2v}x{stairLayout_0.TreadMm:N0} = {xTEcbDhxh0e12LTdepbK3.Depth:N0} mm", brush_17, brush_18);
		}
	}

	private static void FdhcWsRaNf5(System.Windows.Controls.Panel panel_0, Point point_21, Point point_22, Point point_23, Point point_24, string string_30, Brush brush_17, object object_16)
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		panel_0.Children.Add(new System.Windows.Shapes.Line
		{
			X1 = point_21.X,
			Y1 = point_21.Y,
			X2 = point_23.X,
			Y2 = point_23.Y,
			Stroke = brush_17,
			StrokeThickness = 1.0,
			Opacity = 0.5
		});
		panel_0.Children.Add(new System.Windows.Shapes.Line
		{
			X1 = point_22.X,
			Y1 = point_22.Y,
			X2 = point_24.X,
			Y2 = point_24.Y,
			Stroke = brush_17,
			StrokeThickness = 1.0,
			Opacity = 0.5
		});
		panel_0.Children.Add(new System.Windows.Shapes.Line
		{
			X1 = point_23.X,
			Y1 = point_23.Y,
			X2 = point_24.X,
			Y2 = point_24.Y,
			Stroke = brush_17,
			StrokeThickness = 1.5
		});
		kcGcWHFlS2e(panel_0, point_23, brush_17);
		kcGcWHFlS2e(panel_0, point_24, brush_17);
		double x = point_24.X - point_23.X;
		double num = Math.Atan2(point_24.Y - point_23.Y, x) * 180.0 / Math.PI;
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
		TextBlock child = new TextBlock
		{
			Text = string_30,
			FontSize = 11.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = brush_17
		};
		Border border = new Border
		{
			Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(20, 24, 30)),
			BorderBrush = brush_17,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(3.0),
			Padding = new Thickness(4.0, 2.0, 4.0, 2.0),
			Child = child,
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new RotateTransform(num)
		};
		border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		double num2 = (point_23.X + point_24.X) / 2.0;
		Size desiredSize = border.DesiredSize;
		double length = num2 - desiredSize.Width / 2.0;
		double num3 = (point_23.Y + point_24.Y) / 2.0;
		desiredSize = border.DesiredSize;
		double length2 = num3 - desiredSize.Height / 2.0;
		Canvas.SetLeft(border, length);
		Canvas.SetTop(border, length2);
		panel_0.Children.Add(border);
	}

	private static void kcGcWHFlS2e(System.Windows.Controls.Panel panel_0, Point point_21, Brush brush_17)
	{
		panel_0.Children.Add(new System.Windows.Shapes.Line
		{
			X1 = point_21.X - 4.0,
			Y1 = point_21.Y + 4.0,
			X2 = point_21.X + 4.0,
			Y2 = point_21.Y - 4.0,
			Stroke = brush_17,
			StrokeThickness = 1.5
		});
	}

	private static void jVEcWU0XEGt(System.Windows.Controls.Panel panel_0, Point point_21, Point point_22, Brush brush_17)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		panel_0.Children.Add(new System.Windows.Shapes.Line
		{
			X1 = point_21.X,
			Y1 = point_21.Y,
			X2 = point_22.X,
			Y2 = point_22.Y,
			Stroke = brush_17,
			StrokeThickness = 2.0
		});
		Vector val = point_22 - point_21;
		if (val.Length > 0.001)
		{
			val.Normalize();
			Vector val2 = new Vector(0.0 - val.Y, val.X);
			Point value = point_22 - val * 10.0 + val2 * 5.0;
			Point value2 = point_22 - val * 10.0 - val2 * 5.0;
			Polygon polygon = new Polygon
			{
				Fill = brush_17
			};
			polygon.Points.Add(point_22);
			polygon.Points.Add(value);
			polygon.Points.Add(value2);
			panel_0.Children.Add(polygon);
		}
	}

	private static List<StairImportedEdge> jTWcWLbg21c(StairLayout stairLayout_0)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		double actualRiserMm = stairLayout_0.ActualRiserMm;
		double mortarThicknessMm = stairLayout_0.MortarThicknessMm;
		double treadFinishMm = stairLayout_0.TreadFinishMm;
		List<StairImportedEdge> list = new List<StairImportedEdge>();
		int num = 0;
		foreach (StairFootprintHelper.XTEcbDhxh0e12LTdepbK item in StairFootprintHelper.nmgcFznFOfo(stairLayout_0))
		{
			double num4;
			double num5;
			if (!item.l87hx6lLV7q)
			{
				double num2 = ((!(item.Depth <= 1.0) && item.W9chxQ7Wo2v > 0) ? ((double)item.W9chxQ7Wo2v * actualRiserMm / item.Depth) : 0.0);
				double num3 = mortarThicknessMm * Math.Sqrt(1.0 + num2 * num2);
				num4 = (double)num * actualRiserMm - treadFinishMm - num3;
				num5 = (double)(num + item.W9chxQ7Wo2v) * actualRiserMm - treadFinishMm - num3;
				num += item.W9chxQ7Wo2v;
			}
			else
			{
				num4 = (num5 = (double)(num + 1) * actualRiserMm - treadFinishMm - mortarThicknessMm);
				num += Math.Max(1, item.mPohxXm5Q8r);
			}
			Point[] array = StairFootprintHelper.Corners(item);
			double num6 = array.Average((Point point) => point.X);
			double num7 = array.Average((Point point) => point.Y);
			for (int num8 = 0; num8 < array.Length; num8++)
			{
				Point point_ = array[num8];
				Point point_2 = array[(num8 + 1) % array.Length];
				double num9 = point_2.X - point_.X;
				double num10 = point_2.Y - point_.Y;
				double num11 = Math.Sqrt(num9 * num9 + num10 * num10);
				if (num11 >= 1.0)
				{
					double num12 = (0.0 - num10) / num11;
					double num13 = num9 / num11;
					double num14 = (point_.X + point_2.X) / 2.0 - num6;
					double num15 = (point_.Y + point_2.Y) / 2.0 - num7;
					if (!(num12 * num14 + num13 * num15 >= 0.0))
					{
						num12 = 0.0 - num12;
						num13 = 0.0 - num13;
					}
					list.Add(new StairImportedEdge
					{
						Start = new StairPlanPoint(point_.X, point_.Y),
						End = new StairPlanPoint(point_2.X, point_2.Y),
						StartTopMm = PX3cWCKjfE7(item, point_, num4, num5),
						EndTopMm = PX3cWCKjfE7(item, point_2, num4, num5),
						StructureTopMm = Math.Max(num4, num5),
						OutwardX = num12,
						OutwardY = num13
					});
				}
			}
		}
		List<StairImportedEdge> list2 = StairImportedPlan.FinishBeamCandidateEdges(list);
		for (int num16 = 0; num16 < list2.Count; num16++)
		{
			StairImportedEdge stairImportedEdge = list2[num16];
			string.Join(" ", stairImportedEdge.TopProfile.Select((StairPlanPoint point) => string.Format(CultureInfo.InvariantCulture, "({0:F0}|{1:F1})", point.X, point.Y)));
		}
		return list2;
	}

	private static double PX3cWCKjfE7(object object_16, Point point_21, double double_19, double double_20)
	{
		if (((StairFootprintHelper.XTEcbDhxh0e12LTdepbK)object_16).Depth >= 1.0)
		{
			double num = (point_21.X - ((StairFootprintHelper.XTEcbDhxh0e12LTdepbK)object_16).N2Hhxw1E94J.X) * ((StairFootprintHelper.XTEcbDhxh0e12LTdepbK)object_16).Direction.X + (point_21.Y - ((StairFootprintHelper.XTEcbDhxh0e12LTdepbK)object_16).N2Hhxw1E94J.Y) * ((StairFootprintHelper.XTEcbDhxh0e12LTdepbK)object_16).Direction.Y;
			double num2 = Math.Max(0.0, Math.Min(1.0, num / ((StairFootprintHelper.XTEcbDhxh0e12LTdepbK)object_16).Depth));
			return double_19 + (double_20 - double_19) * num2;
		}
		return double_20;
	}

	private void SlScWixfAbl(StairLayout stairLayout_0)
	{
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		if (SectionPreviewCanvas == null || !(((FrameworkElement)SectionPreviewCanvas).ActualWidth >= 20.0) || ((FrameworkElement)SectionPreviewCanvas).ActualHeight < 20.0)
		{
			return;
		}
		((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Clear();
		if (stairLayout_0.HasImportedPlan)
		{
			KtPcWx4cTwj(stairLayout_0);
			return;
		}
		int num = ((Selector)SectionSelectorCombo)?.SelectedIndex ?? 0;
		IReadOnlyList<int> readOnlyList = stairLayout_0.RuATVT3QXrT();
		int num2 = readOnlyList[0];
		int int_ = ((readOnlyList.Count > 1) ? readOnlyList[1] : 0);
		double treadMm = stairLayout_0.TreadMm;
		double actualRiserMm = stairLayout_0.ActualRiserMm;
		double waistThicknessMm = stairLayout_0.WaistThicknessMm;
		double mortarThicknessMm = stairLayout_0.MortarThicknessMm;
		double landingDepthMm = stairLayout_0.LandingDepthMm;
		if (stairLayout_0.Preset != StairPreset.LShapeWinder || num != 2)
		{
			if (stairLayout_0.Preset == StairPreset.ThreeFlightUWinder)
			{
				ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry2 = StairPresetGeometryBuilder.eNGcFlGicui(stairLayout_0);
				switch (num)
				{
				case 2:
					KMscWNo5Hil(stairLayout_0, threeFlightWinderStairGeometry2.Flight1Risers + threeFlightWinderStairGeometry2.FirstWinderRisers - 1 + threeFlightWinderStairGeometry2.Flight2Risers + threeFlightWinderStairGeometry2.SecondWinderRisers - 1, threeFlightWinderStairGeometry2.Flight3Risers, actualRiserMm, treadMm, waistThicknessMm, mortarThicknessMm, stairLayout_0.StairWidthMm, threeFlightWinderStairGeometry2.SecondConnectorBottomElevationMm);
					lpKcS0ILSNX(SectionPreviewCanvas, m4Qc1ev38dR, YmFc1MZvuWF);
					return;
				case 1:
					KMscWNo5Hil(stairLayout_0, threeFlightWinderStairGeometry2.Flight1Risers + threeFlightWinderStairGeometry2.FirstWinderRisers - 1, threeFlightWinderStairGeometry2.Flight2Risers, actualRiserMm, treadMm, waistThicknessMm, mortarThicknessMm, stairLayout_0.StairWidthMm, threeFlightWinderStairGeometry2.FirstConnectorBottomElevationMm, bool_35: true);
					lpKcS0ILSNX(SectionPreviewCanvas, m4Qc1ev38dR, YmFc1MZvuWF);
					return;
				}
			}
			if (stairLayout_0.Preset != StairPreset.ThreeFlightU)
			{
				if ((num != 1 || (stairLayout_0.Preset != StairPreset.LShape && stairLayout_0.Preset != StairPreset.LShapeWinder)) && (num != 2 || stairLayout_0.Preset != StairPreset.UShape))
				{
					if (num != 1 || stairLayout_0.Preset != StairPreset.UShape)
					{
						EhicWjtTZSt(stairLayout_0, num2, actualRiserMm, treadMm, waistThicknessMm, mortarThicknessMm, landingDepthMm, readOnlyList.Count > 1 && (!stairLayout_0.IsWinder || stairLayout_0.Preset == StairPreset.LShapeWinder || stairLayout_0.Preset == StairPreset.ThreeFlightUWinder));
						lpKcS0ILSNX(SectionPreviewCanvas, m4Qc1ev38dR, YmFc1MZvuWF);
					}
					else
					{
						rLQcWc6p9EX(stairLayout_0, (double)num2 * actualRiserMm, waistThicknessMm, mortarThicknessMm);
						lpKcS0ILSNX(SectionPreviewCanvas, m4Qc1ev38dR, YmFc1MZvuWF);
					}
				}
				else
				{
					int int_2 = num2 + ((stairLayout_0.Preset == StairPreset.LShapeWinder) ? (stairLayout_0.WinderStepCount - 1) : 0);
					KMscWNo5Hil(stairLayout_0, int_2, int_, actualRiserMm, treadMm, waistThicknessMm, mortarThicknessMm, landingDepthMm);
					lpKcS0ILSNX(SectionPreviewCanvas, m4Qc1ev38dR, YmFc1MZvuWF);
				}
				return;
			}
			ThreeFlightStairGeometry threeFlightStairGeometry2 = StairPresetGeometryBuilder.RCwcFMDoaBH(stairLayout_0);
			switch (num)
			{
			default:
				EhicWjtTZSt(stairLayout_0, threeFlightStairGeometry2.Flight1Risers, actualRiserMm, treadMm, waistThicknessMm, mortarThicknessMm, threeFlightStairGeometry2.LandingSizeMm, bool_35: true);
				lpKcS0ILSNX(SectionPreviewCanvas, m4Qc1ev38dR, YmFc1MZvuWF);
				break;
			case 2:
				KMscWNo5Hil(stairLayout_0, threeFlightStairGeometry2.Flight1Risers + threeFlightStairGeometry2.Flight2Risers, threeFlightStairGeometry2.Flight3Risers, actualRiserMm, treadMm, waistThicknessMm, mortarThicknessMm, threeFlightStairGeometry2.LandingSizeMm);
				lpKcS0ILSNX(SectionPreviewCanvas, m4Qc1ev38dR, YmFc1MZvuWF);
				break;
			case 1:
				KMscWNo5Hil(stairLayout_0, threeFlightStairGeometry2.Flight1Risers, threeFlightStairGeometry2.Flight2Risers, actualRiserMm, treadMm, waistThicknessMm, mortarThicknessMm, threeFlightStairGeometry2.LandingSizeMm, null, bool_35: true);
				lpKcS0ILSNX(SectionPreviewCanvas, m4Qc1ev38dR, YmFc1MZvuWF);
				break;
			}
		}
		else
		{
			JkqcWeMvJOZ(stairLayout_0);
		}
	}

	private void JkqcWeMvJOZ(StairLayout stairLayout_0)
	{
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		TwoFlightStairGeometry twoFlightStairGeometry2 = StairPresetGeometryBuilder.iU6cFeeZVkJ(stairLayout_0);
		double actualRiserMm = stairLayout_0.ActualRiserMm;
		double num = Math.PI * stairLayout_0.StairWidthMm * 0.25 / (double)Math.Max(1, stairLayout_0.WinderStepCount);
		List<double> list = new List<double>();
		List<double> list2 = new List<double>();
		List<int> list3 = new List<int>();
		int num2 = stairLayout_0.UWLTV370J76()[0];
		for (int i = 0; i < num2; i++)
		{
			list.Add(stairLayout_0.TreadMm);
			list2.Add((double)(i + 1) * actualRiserMm);
			list3.Add(i + 1);
		}
		foreach (StairStepGeometry winderStep in twoFlightStairGeometry2.WinderSteps)
		{
			list.Add(num);
			list2.Add(winderStep.TopElevationMm);
			list3.Add(winderStep.StepNumber);
		}
		double num3 = (double)(twoFlightStairGeometry2.Flight1Risers + stairLayout_0.WinderStepCount - 1) * actualRiserMm;
		for (int j = 0; j < twoFlightStairGeometry2.Flight2Risers; j++)
		{
			list.Add(stairLayout_0.TreadMm);
			list2.Add(num3 + (double)(j + 1) * actualRiserMm);
			list3.Add(twoFlightStairGeometry2.Flight1Risers + stairLayout_0.WinderStepCount + j);
		}
		double val = list.Sum();
		double num4 = ((list2.Count <= 0) ? 0.0 : list2.Max());
		double RcUhsLfvfuq = 70.0;
		double DGYhsCcZdKB = Math.Min((((FrameworkElement)SectionPreviewCanvas).ActualWidth - 2.0 * RcUhsLfvfuq) / Math.Max(1.0, val), (((FrameworkElement)SectionPreviewCanvas).ActualHeight - 2.0 * RcUhsLfvfuq) / Math.Max(1.0, num4 + 500.0));
		Func<Point, Point> func = (Point p) =>
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			return new Point(RcUhsLfvfuq + p.X * DGYhsCcZdKB, ((FrameworkElement)SectionPreviewCanvas).ActualHeight - (RcUhsLfvfuq + p.Y * DGYhsCcZdKB));
		};
		Brush brush = (TryFindResource("PrimaryBrush") as Brush) ?? Brushes.Teal;
		Brush brush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 160, 220));
		Brush brush3 = (TryFindResource("WarningBrush") as Brush) ?? Brushes.Orange;
		Brush brush_ = (TryFindResource("TextPrimaryBrush") as Brush) ?? Brushes.White;
		int num5 = num2;
		double num6 = 0.0;
		double num7 = 0.0;
		for (int num8 = 0; num8 < list.Count; num8++)
		{
			double num9 = num6 + list[num8];
			double num10 = list2[num8];
			Point val2 = func(new Point(num6, num7));
			Point val3 = func(new Point(num6, num10));
			Point val4 = func(new Point(num9, num10));
			bool flag = num8 == num5;
			Brush brush4 = ((!flag) ? brush : brush2);
			double strokeThickness = (flag ? 2.5 : 1.5);
			((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = val2.X,
				Y1 = val2.Y,
				X2 = val3.X,
				Y2 = val3.Y,
				Stroke = brush4,
				StrokeThickness = strokeThickness
			});
			((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = val3.X,
				Y1 = val3.Y,
				X2 = val4.X,
				Y2 = val4.Y,
				Stroke = brush4,
				StrokeThickness = strokeThickness
			});
			qMacSdb2ACy((System.Windows.Controls.Panel)SectionPreviewCanvas, func(new Point((num6 + num9) / 2.0, num10 + 35.0)), list3[num8], brush4);
			if (flag)
			{
				TextBlock element = new TextBlock
				{
					Text = "Ô quạt đầu: mặt bản BTCT phẳng",
					Foreground = brush2,
					FontSize = 11.0,
					FontWeight = FontWeights.SemiBold
				};
				Point val5 = func(new Point((num6 + num9) / 2.0, num10 + 120.0));
				Canvas.SetLeft(element, val5.X + 5.0);
				Canvas.SetTop(element, val5.Y - 8.0);
				((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(element);
			}
			num7 = num10;
			num6 = num9;
		}
		double flight1LengthMm = twoFlightStairGeometry2.Flight1LengthMm;
		double num11 = flight1LengthMm + (double)stairLayout_0.WinderStepCount * num;
		double num12 = num11 + twoFlightStairGeometry2.Flight2ConcreteOffsetMm;
		double verticalConnectorBottomElevationMm = twoFlightStairGeometry2.VerticalConnectorBottomElevationMm;
		double verticalConnectorTopElevationMm = twoFlightStairGeometry2.VerticalConnectorTopElevationMm;
		double num13 = stairLayout_0.ActualRiserMm / stairLayout_0.TreadMm;
		double num14 = Math.Sqrt(1.0 + num13 * num13);
		double num15 = twoFlightStairGeometry2.VerticalConnectorTopElevationMm - stairLayout_0.WaistThicknessMm * num14 + twoFlightStairGeometry2.Flight2ConcreteOffsetMm * num13;
		Polygon element2 = new Polygon
		{
			Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(190, 0, 160, 220)),
			Stroke = brush3,
			StrokeThickness = 1.5,
			Points = new PointCollection
			{
				func(new Point(num11, verticalConnectorBottomElevationMm)),
				func(new Point(num12, verticalConnectorBottomElevationMm)),
				func(new Point(num12, num15)),
				func(new Point(num11, verticalConnectorTopElevationMm))
			}
		};
		((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(element2);
		N7IcWlQGYlN((System.Windows.Controls.Panel)SectionPreviewCanvas, func(new Point(flight1LengthMm, 0.0)), func(new Point(flight1LengthMm, num4 + 200.0)), "Cuối vế 1 / Bắt đầu rẻ quạt", brush3, brush_);
		N7IcWlQGYlN((System.Windows.Controls.Panel)SectionPreviewCanvas, func(new Point(num11, 0.0)), func(new Point(num11, num4 + 200.0)), "Bậc rẻ quạt cuối / Bậc thẳng đầu", brush3, brush_, 24.0);
		N7IcWlQGYlN((System.Windows.Controls.Panel)SectionPreviewCanvas, func(new Point(num12, 0.0)), func(new Point(num12, num4 + 200.0)), $"Mép trim chân đứng {twoFlightStairGeometry2.Flight2ConcreteOffsetMm:N0} mm", brush3, brush_, 48.0);
		lpKcS0ILSNX(SectionPreviewCanvas, m4Qc1ev38dR, YmFc1MZvuWF);
	}

	private static void N7IcWlQGYlN(System.Windows.Controls.Panel panel_0, Point point_21, Point point_22, string string_30, Brush brush_17, Brush brush_18, double double_19 = 0.0)
	{
		panel_0.Children.Add(new System.Windows.Shapes.Line
		{
			X1 = point_21.X,
			Y1 = point_21.Y,
			X2 = point_22.X,
			Y2 = point_22.Y,
			Stroke = brush_17,
			StrokeThickness = 1.5,
			StrokeDashArray = new DoubleCollection { 5.0, 3.0 }
		});
		TextBlock element = new TextBlock
		{
			Text = string_30,
			Foreground = brush_18,
			FontSize = 11.0,
			FontWeight = FontWeights.SemiBold
		};
		Canvas.SetLeft(element, point_22.X + 5.0);
		Canvas.SetTop(element, point_22.Y + 4.0 + double_19);
		panel_0.Children.Add(element);
	}

	private static Polygon aMUcWM2ax0D(IReadOnlyList<Point> ireadOnlyList_0, IReadOnlyList<Point> ireadOnlyList_1, Func<Point, Point> func_2, Brush brush_17, Brush brush_18, double double_19)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Polygon polygon = new Polygon
		{
			Fill = brush_17,
			Stroke = brush_18,
			StrokeThickness = double_19,
			StrokeLineJoin = PenLineJoin.Round
		};
		foreach (Point item in ireadOnlyList_0)
		{
			polygon.Points.Add(func_2(item));
		}
		for (int num = ireadOnlyList_1.Count - 1; num >= 0; num--)
		{
			polygon.Points.Add(func_2(ireadOnlyList_1[num]));
		}
		return polygon;
	}

	private void Em4cW9N5pP9(StairLayout stairLayout_0, StairSectionBuilder.NajRTRhL3NXQFKk4gihb najRTRhL3NXQFKk4gihb_0)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		double double_ = Math.Max(150.0, najRTRhL3NXQFKk4gihb_0.RunLengthMm / (double)Math.Max(1, najRTRhL3NXQFKk4gihb_0.TreadCount));
		double double_2 = Math.Max(100.0, stairLayout_0.ActualRiserMm);
		double waistThicknessMm = stairLayout_0.WaistThicknessMm;
		double mortarThicknessMm = stairLayout_0.MortarThicknessMm;
		double double_3 = Math.Max(800.0, stairLayout_0.LandingDepthMm);
		int int_ = Math.Max(2, najRTRhL3NXQFKk4gihb_0.RiserCount);
		EhicWjtTZSt(stairLayout_0, int_, double_2, double_, waistThicknessMm, mortarThicknessMm, double_3, bool_35: true);
		lpKcS0ILSNX(SectionPreviewCanvas, m4Qc1ev38dR, YmFc1MZvuWF);
	}

	private void KtPcWx4cTwj(StairLayout stairLayout_0)
	{
		int num = ((Selector)SectionSelectorCombo)?.SelectedIndex ?? 0;
		if (num > 0 && stairLayout_0?.ImportedPlan != null && stairLayout_0.ImportedPlan.IsValid)
		{
			List<StairSectionBuilder.NajRTRhL3NXQFKk4gihb> list = StairSectionBuilder.UX7cqOR1NtI(stairLayout_0.ImportedPlan, stairLayout_0.ActualRiserMm, stairLayout_0.TreadFinishMm);
			if (num - 1 < list.Count)
			{
				Em4cW9N5pP9(stairLayout_0, list[num - 1]);
				return;
			}
		}
		KaFcWmW3qqd(stairLayout_0);
	}

	private void KaFcWmW3qqd(StairLayout stairLayout_0)
	{
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		StairImportedPlan importedPlan = stairLayout_0.ImportedPlan;
		double num = 0.0;
		for (int i = 0; i < importedPlan.IntervalCount; i++)
		{
			num += importedPlan.GetIntervalRunMm(i);
		}
		double H9xhslScdKV = 80.0;
		double HuOhsMRuZR7 = Math.Min((((FrameworkElement)SectionPreviewCanvas).ActualWidth - 2.0 * H9xhslScdKV) / Math.Max(100.0, num), (((FrameworkElement)SectionPreviewCanvas).ActualHeight - 2.0 * H9xhslScdKV) / Math.Max(100.0, stairLayout_0.FloorToFloorMm + stairLayout_0.WaistThicknessMm + 300.0));
		Func<Point, Point> func = (Point point) =>
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			return new Point(H9xhslScdKV + point.X * HuOhsMRuZR7, ((FrameworkElement)SectionPreviewCanvas).ActualHeight - H9xhslScdKV - point.Y * HuOhsMRuZR7);
		};
		Brush brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 160, 220));
		Brush brush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 140, 0));
		Brush fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(138, 43, 226));
		Brush fill2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(214, 116, 60));
		Brush fill3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(168, 88, 48));
		double num2 = 0.0;
		double actualRiserMm = stairLayout_0.ActualRiserMm;
		double treadFinishMm = stairLayout_0.TreadFinishMm;
		double riserFinishMm = stairLayout_0.RiserFinishMm;
		double nosingLengthMm = stairLayout_0.NosingLengthMm;
		int num3 = 0;
		List<double> list = new List<double>();
		List<Point> list2 = new List<Point>();
		List<Point> list3 = new List<Point>();
		List<Point> list4 = new List<Point>();
		for (int num4 = 0; num4 < importedPlan.IntervalCount; num4++)
		{
			list.Add(num2);
			double intervalRunMm = importedPlan.GetIntervalRunMm(num4);
			double divisionElevationMm = importedPlan.GetDivisionElevationMm(num4 + 1, actualRiserMm);
			double num5 = importedPlan.GetDivisionElevationMm(num4, actualRiserMm) - treadFinishMm;
			double num6 = divisionElevationMm - treadFinishMm;
			bool flag = importedPlan.IsLandingInterval(num4);
			bool flag2 = importedPlan.IntervalHasRise(num4);
			double num7 = (flag ? (num2 + riserFinishMm) : num2);
			double num8 = (flag ? Math.Max(1.0, intervalRunMm - riserFinishMm) : intervalRunMm);
			double intervalSlopeFactor = importedPlan.GetIntervalSlopeFactor(num4, actualRiserMm);
			double num9 = stairLayout_0.MortarThicknessMm * intervalSlopeFactor;
			double num10 = stairLayout_0.WaistThicknessMm * intervalSlopeFactor;
			double flightStartTrimMm = importedPlan.GetFlightStartTrimMm(num4, stairLayout_0.WaistThicknessMm, stairLayout_0.MortarThicknessMm, actualRiserMm);
			double num11 = ((!flag) ? num5 : num6) - num9;
			double num12 = num6 - num9;
			list2.Add(new Point(num7, num11));
			list2.Add(new Point(num7 + num8, num12));
			if (flightStartTrimMm <= 0.01)
			{
				list3.Add(new Point(num7, num11 - num10));
			}
			else
			{
				double num13 = num5 - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm;
				list3.Add(new Point(num7, num13));
				list3.Add(new Point(num7 + flightStartTrimMm, num13));
			}
			list3.Add(new Point(num7 + num8, num12 - num10));
			list4.Add(new Point(num7, flag ? num6 : num5));
			list4.Add(new Point(num7 + num8, num6));
			if (!flag & flag2)
			{
				double num14 = num2 + riserFinishMm;
				Polygon element = new Polygon
				{
					Fill = fill,
					Stroke = Brushes.White,
					StrokeThickness = 1.0,
					Points = new PointCollection
					{
						func(new Point(num14, num5)),
						func(new Point(num14, num6)),
						func(new Point(num2 + intervalRunMm, num6))
					}
				};
				((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(element);
			}
			if ((riserFinishMm > 0.0) & flag2)
			{
				double num15 = num5;
				Polygon element2 = new Polygon
				{
					Fill = fill3,
					Stroke = Brushes.White,
					StrokeThickness = 0.8,
					Points = new PointCollection
					{
						func(new Point(num2, num15)),
						func(new Point(num2 + riserFinishMm, num15)),
						func(new Point(num2 + riserFinishMm, num6)),
						func(new Point(num2, num6))
					}
				};
				((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(element2);
			}
			if (!(treadFinishMm <= 0.0))
			{
				double num16 = ((!flag2) ? num2 : (num2 - nosingLengthMm));
				Polygon element3 = new Polygon
				{
					Fill = fill2,
					Stroke = Brushes.White,
					StrokeThickness = 0.8,
					Points = new PointCollection
					{
						func(new Point(num16, num6)),
						func(new Point(num2 + intervalRunMm, num6)),
						func(new Point(num2 + intervalRunMm, divisionElevationMm)),
						func(new Point(num16, divisionElevationMm))
					}
				};
				((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(element3);
			}
			if (flag2)
			{
				num3++;
				qMacSdb2ACy((System.Windows.Controls.Panel)SectionPreviewCanvas, func(new Point(num2 + intervalRunMm * 0.55, divisionElevationMm + 25.0)), num3, Brushes.Cyan);
			}
			num2 += intervalRunMm;
		}
		if (stairLayout_0.MortarThicknessMm > 0.0 && list4.Count >= 2)
		{
			((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Insert(0, aMUcWM2ax0D(list4, list2, func, brush2, brush2, 0.0));
		}
		if (list2.Count >= 2)
		{
			((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Insert(0, aMUcWM2ax0D(list2, list3, func, brush, Brushes.White, 1.2));
		}
		foreach (StairLandingSlab item in importedPlan.BuildLandingConnectors(stairLayout_0.WaistThicknessMm, stairLayout_0.MortarThicknessMm, treadFinishMm, actualRiserMm))
		{
			int landingIntervalIndex = item.LandingIntervalIndex;
			if (landingIntervalIndex < list.Count)
			{
				double num17 = list[landingIntervalIndex];
				double num18 = item.TopElevationsMm.Max();
				double num19 = item.BottomElevationsMm.Min();
				double num20 = item.BottomElevationsMm.Max();
				Polygon element4 = new Polygon
				{
					Fill = brush,
					Stroke = Brushes.White,
					StrokeThickness = 1.0,
					Points = new PointCollection
					{
						func(new Point(num17, num18)),
						func(new Point(num17 + item.DepthMm, num18)),
						func(new Point(num17 + item.DepthMm, num20)),
						func(new Point(num17, num19))
					}
				};
				((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(element4);
			}
		}
		lpKcS0ILSNX(SectionPreviewCanvas, m4Qc1ev38dR, YmFc1MZvuWF);
	}

	private void EhicWjtTZSt(StairLayout stairLayout_0, int int_11, double double_19, double double_20, double double_21, double double_22, double double_23, bool bool_35)
	{
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0851: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08da: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08de: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0944: Unknown result type (might be due to invalid IL or missing references)
		//IL_095c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0977: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Unknown result type (might be due to invalid IL or missing references)
		//IL_099f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09af: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		int num = (bool_35 ? Math.Max(1, int_11 - 1) : int_11);
		double num2 = (double)num * double_20;
		double num3 = (double)num * double_19;
		double num4 = (double)int_11 * double_19;
		double num5 = num4;
		double val = Math.Cos(Math.Atan2(num3, num2));
		double num6 = double_21 / Math.Max(0.001, val);
		double num7 = double_22 / Math.Max(0.001, val);
		double num8 = double_19 / double_20;
		double num9 = ((num8 <= 1E-09) ? 0.0 : Math.Max(0.0, (num7 - double_22) / num8));
		double num10 = ((num8 <= 1E-09) ? 0.0 : Math.Max(0.0, (num7 + num6 - double_22 - double_21) / num8));
		double fDahsj0I9yn = 300.0;
		double val2 = fDahsj0I9yn + num2 + double_23;
		double JKdhsmnACME = 80.0;
		double H20hsNSthYq = Math.Min((((FrameworkElement)SectionPreviewCanvas).ActualWidth - 2.0 * JKdhsmnACME) / Math.Max(100.0, val2), (((FrameworkElement)SectionPreviewCanvas).ActualHeight - 2.0 * JKdhsmnACME) / Math.Max(100.0, num5 + num6 + 500.0));
		Func<Point, Point> func = (Point p) =>
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			return new Point(JKdhsmnACME + (p.X + fDahsj0I9yn) * H20hsNSthYq, ((FrameworkElement)SectionPreviewCanvas).ActualHeight - (JKdhsmnACME + p.Y * H20hsNSthYq));
		};
		Brush fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 160, 220));
		Brush stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 110, 160));
		Brush brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 140, 0));
		Brush fill2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(138, 43, 226));
		Brush brush_ = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 140, 0));
		Brush brush2 = (TryFindResource("TextPrimaryBrush") as Brush) ?? Brushes.White;
		Polygon polygon = new Polygon
		{
			Fill = fill,
			Stroke = stroke,
			StrokeThickness = 1.5,
			Opacity = 0.85
		};
		polygon.Points.Add(func(new Point(0.0 - fDahsj0I9yn, 0.0 - double_22)));
		polygon.Points.Add(func(new Point(0.0, 0.0 - num7)));
		if (!bool_35)
		{
			polygon.Points.Add(func(new Point(num2 + num9, num5 - double_22)));
			polygon.Points.Add(func(new Point(num2 + double_23, num5 - double_22)));
			polygon.Points.Add(func(new Point(num2 + double_23, num5 - double_22 - double_21)));
			polygon.Points.Add(func(new Point(num2 + num10, num5 - double_22 - double_21)));
		}
		else
		{
			double num11 = num4 - double_22 - double_21;
			double num12 = num3 - num7 - num6;
			double num13 = Math.Max(1.0, (num11 - num12) / num8);
			polygon.Points.Add(func(new Point(num2, num3 - num7)));
			polygon.Points.Add(func(new Point(num2, num4 - double_22)));
			polygon.Points.Add(func(new Point(num2 + double_23, num4 - double_22)));
			polygon.Points.Add(func(new Point(num2 + double_23, num4 - double_22 - double_21)));
			polygon.Points.Add(func(new Point(num2 + num13, num11)));
		}
		polygon.Points.Add(func(new Point(0.0, 0.0 - num7 - num6)));
		polygon.Points.Add(func(new Point(0.0 - fDahsj0I9yn, 0.0 - double_22 - double_21)));
		((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(polygon);
		if (!(double_22 <= 0.0))
		{
			Polygon polygon2 = new Polygon
			{
				Fill = brush,
				Stroke = brush,
				StrokeThickness = 1.0,
				Opacity = 0.9
			};
			polygon2.Points.Add(func(new Point(0.0 - fDahsj0I9yn, 0.0)));
			polygon2.Points.Add(func(new Point(0.0, 0.0)));
			polygon2.Points.Add(func(new Point(num2, (!bool_35) ? num5 : num3)));
			polygon2.Points.Add(func(new Point(num2, bool_35 ? (num3 - num7) : (num5 - num7))));
			polygon2.Points.Add(func(new Point(0.0, 0.0 - num7)));
			polygon2.Points.Add(func(new Point(0.0 - fDahsj0I9yn, 0.0 - double_22)));
			((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(polygon2);
			Polygon polygon3 = new Polygon
			{
				Fill = brush,
				Stroke = brush,
				StrokeThickness = 1.0,
				Opacity = 0.9
			};
			polygon3.Points.Add(func(new Point(num2, num4)));
			polygon3.Points.Add(func(new Point(num2 + double_23, num4)));
			polygon3.Points.Add(func(new Point(num2 + double_23, num4 - double_22)));
			polygon3.Points.Add(func(new Point(num2, num4 - double_22)));
			((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(polygon3);
		}
		for (int num14 = 1; num14 <= num; num14++)
		{
			Point arg = new Point((double)(num14 - 1) * double_20, (double)(num14 - 1) * double_19);
			Point arg2 = new Point((double)(num14 - 1) * double_20, (double)num14 * double_19);
			Point arg3 = new Point((double)num14 * double_20, (double)num14 * double_19);
			Polygon polygon4 = new Polygon
			{
				Fill = fill2,
				Stroke = Brushes.White,
				StrokeThickness = 1.0,
				Opacity = 0.85
			};
			polygon4.Points.Add(func(arg));
			polygon4.Points.Add(func(arg2));
			polygon4.Points.Add(func(arg3));
			((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(polygon4);
			qMacSdb2ACy(point_21: func(new Point(((double)num14 - 0.5) * double_20, (double)num14 * double_19 + 30.0)), panel_0: (System.Windows.Controls.Panel)SectionPreviewCanvas, int_11: num14, brush_17: Brushes.Cyan);
		}
		if (bool_35)
		{
			qMacSdb2ACy((System.Windows.Controls.Panel)SectionPreviewCanvas, func(new Point(num2 + double_23 / 2.0, num4 + 30.0)), int_11, Brushes.Cyan);
		}
		Point val3 = new Point(0.0, 0.0);
		Point val4 = new Point(0.0, double_19);
		Point val5 = new Point(double_20, double_19);
		Point b = new Point(-250.0, 0.0);
		FdhcWsRaNf5((System.Windows.Controls.Panel)SectionPreviewCanvas, func(val3), func(val4), func(Add(val3, b)), func(Add(val4, b)), $"h = {double_19:F1} mm", brush_, brush2);
		Point b2 = new Point(0.0, 250.0);
		FdhcWsRaNf5((System.Windows.Controls.Panel)SectionPreviewCanvas, func(val4), func(val5), func(Add(val4, b2)), func(Add(val5, b2)), $"b = {double_20:N0} mm", brush_, brush2);
		Point val6 = new Point(num2 * 0.4, num3 * 0.4);
		Point val7 = new Point(val6.X, val6.Y - num7);
		Point val8 = new Point(val6.X, val6.Y - num7 - num6);
		Point b3 = new Point(-350.0, -350.0);
		FdhcWsRaNf5((System.Windows.Controls.Panel)SectionPreviewCanvas, func(val7), func(val8), func(Add(val7, b3)), func(Add(val8, b3)), $"BTCT = {double_21:N0} mm", brush_, brush2);
		LK5cWT6EBPs(SectionPreviewCanvas, func(new Point(double_20 * 1.5, double_19 * 1.5)), func(new Point(num2 * 0.5, num3 * 0.5 - 100.0)), brush2);
	}

	private void KMscWNo5Hil(StairLayout stairLayout_0, int int_11, int int_12, double double_19, double double_20, double double_21, double double_22, double double_23, double? nullable_9 = null, bool bool_35 = false)
	{
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0773: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0836: Unknown result type (might be due to invalid IL or missing references)
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_085b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0883: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_095c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0961: Unknown result type (might be due to invalid IL or missing references)
		//IL_097d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0beb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
		double HTvhsRpW3yf = (double)int_11 * double_19;
		int num = ((!bool_35) ? int_12 : Math.Max(1, int_12 - 1));
		double num2 = (double)num * double_20;
		double num3 = (double)num * double_19;
		double num4 = (double)int_12 * double_19;
		double num5 = HTvhsRpW3yf + num4;
		double num6 = HTvhsRpW3yf + num3;
		double val = Math.Cos(Math.Atan2(num3, num2));
		double num7 = double_21 / Math.Max(0.001, val);
		double num8 = double_22 / Math.Max(0.001, val);
		double num9 = double_19 / double_20;
		double num10 = ((num9 <= 1E-09) ? 0.0 : Math.Max(0.0, (num8 - double_22) / num9));
		double num11 = ((num9 <= 1E-09) ? 0.0 : Math.Max(0.0, (num8 + num7 - double_22 - double_21) / num9));
		double num12 = 600.0;
		double val2 = double_23 + num2 + num12;
		double cjAhs3TDfpd = 80.0;
		double ATshsZnYLA2 = Math.Min((((FrameworkElement)SectionPreviewCanvas).ActualWidth - 2.0 * cjAhs3TDfpd) / Math.Max(100.0, val2), (((FrameworkElement)SectionPreviewCanvas).ActualHeight - 2.0 * cjAhs3TDfpd) / Math.Max(100.0, num4 + num7 + 500.0));
		Func<Point, Point> func = (Point p) =>
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			return new Point(cjAhs3TDfpd + p.X * ATshsZnYLA2, ((FrameworkElement)SectionPreviewCanvas).ActualHeight - (cjAhs3TDfpd + (p.Y - HTvhsRpW3yf) * ATshsZnYLA2));
		};
		Brush fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 160, 220));
		Brush stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 110, 160));
		Brush brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 140, 0));
		Brush fill2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(138, 43, 226));
		Brush brush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 140, 0));
		Brush brush3 = (TryFindResource("TextPrimaryBrush") as Brush) ?? Brushes.White;
		Polygon polygon = new Polygon
		{
			Fill = fill,
			Stroke = stroke,
			StrokeThickness = 1.5,
			Opacity = 0.85
		};
		polygon.Points.Add(func(new Point(0.0, HTvhsRpW3yf - double_22)));
		polygon.Points.Add(func(new Point(double_23, HTvhsRpW3yf - double_22)));
		polygon.Points.Add(func(new Point(double_23 + num10, HTvhsRpW3yf - double_22)));
		if (!bool_35)
		{
			polygon.Points.Add(func(new Point(double_23 + num2 + num10, num5 - double_22)));
			polygon.Points.Add(func(new Point(double_23 + num2 + num12, num5 - double_22)));
			polygon.Points.Add(func(new Point(double_23 + num2 + num12, num5 - double_22 - double_21)));
			polygon.Points.Add(func(new Point(double_23 + num2 + num11, num5 - double_22 - double_21)));
		}
		else
		{
			double num13 = num5 - double_22 - double_21;
			double num14 = num6 - num8 - num7;
			double num15 = Math.Max(1.0, (num13 - num14) / num9);
			polygon.Points.Add(func(new Point(double_23 + num2, num6 - num8)));
			polygon.Points.Add(func(new Point(double_23 + num2, num5 - double_22)));
			polygon.Points.Add(func(new Point(double_23 + num2 + num12, num5 - double_22)));
			polygon.Points.Add(func(new Point(double_23 + num2 + num12, num5 - double_22 - double_21)));
			polygon.Points.Add(func(new Point(double_23 + num2 + num15, num13)));
		}
		polygon.Points.Add(func(new Point(double_23 + num11, HTvhsRpW3yf - double_22 - double_21)));
		polygon.Points.Add(func(new Point(double_23, HTvhsRpW3yf - double_22 - double_21)));
		polygon.Points.Add(func(new Point(0.0, HTvhsRpW3yf - double_22 - double_21)));
		((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(polygon);
		if (nullable_9.HasValue)
		{
			double num16 = double_23 + double_21;
			Polygon element = new Polygon
			{
				Fill = fill,
				Stroke = brush2,
				StrokeThickness = 1.8,
				Opacity = 0.9,
				Points = new PointCollection
				{
					func(new Point(double_23, HTvhsRpW3yf - num8)),
					func(new Point(num16, HTvhsRpW3yf - num8 - num7 + double_21 * num9)),
					func(new Point(num16, nullable_9.Value)),
					func(new Point(double_23, nullable_9.Value))
				}
			};
			((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(element);
			N7IcWlQGYlN((System.Windows.Controls.Panel)SectionPreviewCanvas, func(new Point(double_23, nullable_9.Value - 150.0)), func(new Point(double_23, HTvhsRpW3yf + double_19 + 180.0)), $"Bản đứng BTCT dày {double_21:N0} mm", brush2, brush3);
		}
		if (!(double_22 <= 0.0))
		{
			Polygon polygon2 = new Polygon
			{
				Fill = brush,
				Stroke = brush,
				StrokeThickness = 1.0,
				Opacity = 0.9
			};
			polygon2.Points.Add(func(new Point(0.0, HTvhsRpW3yf)));
			polygon2.Points.Add(func(new Point(double_23, HTvhsRpW3yf)));
			polygon2.Points.Add(func(new Point(double_23 + num2, (!bool_35) ? num5 : num6)));
			polygon2.Points.Add(func(new Point(double_23 + num2, (!bool_35) ? (num5 - num8) : (num6 - num8))));
			polygon2.Points.Add(func(new Point(double_23 + num10, HTvhsRpW3yf - double_22)));
			polygon2.Points.Add(func(new Point(double_23, HTvhsRpW3yf - double_22)));
			polygon2.Points.Add(func(new Point(0.0, HTvhsRpW3yf - double_22)));
			((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(polygon2);
			Polygon polygon3 = new Polygon
			{
				Fill = brush,
				Stroke = brush,
				StrokeThickness = 1.0,
				Opacity = 0.9
			};
			polygon3.Points.Add(func(new Point(double_23 + num2, num5)));
			polygon3.Points.Add(func(new Point(double_23 + num2 + num12, num5)));
			polygon3.Points.Add(func(new Point(double_23 + num2 + num12, num5 - double_22)));
			polygon3.Points.Add(func(new Point(double_23 + num2, num5 - double_22)));
			((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(polygon3);
		}
		for (int num17 = 1; num17 <= num; num17++)
		{
			Point arg = new Point(double_23 + (double)(num17 - 1) * double_20, HTvhsRpW3yf + (double)(num17 - 1) * double_19);
			Point arg2 = new Point(double_23 + (double)(num17 - 1) * double_20, HTvhsRpW3yf + (double)num17 * double_19);
			Point arg3 = new Point(double_23 + (double)num17 * double_20, HTvhsRpW3yf + (double)num17 * double_19);
			Polygon polygon4 = new Polygon
			{
				Fill = fill2,
				Stroke = Brushes.White,
				StrokeThickness = 1.0,
				Opacity = 0.85
			};
			polygon4.Points.Add(func(arg));
			polygon4.Points.Add(func(arg2));
			polygon4.Points.Add(func(arg3));
			((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(polygon4);
			qMacSdb2ACy(point_21: func(new Point(double_23 + ((double)num17 - 0.5) * double_20, HTvhsRpW3yf + (double)num17 * double_19 + 30.0)), panel_0: (System.Windows.Controls.Panel)SectionPreviewCanvas, int_11: int_11 + num17, brush_17: Brushes.Cyan);
		}
		if (bool_35)
		{
			qMacSdb2ACy((System.Windows.Controls.Panel)SectionPreviewCanvas, func(new Point(double_23 + num2 + num12 / 2.0, num5 + 30.0)), int_11 + int_12, Brushes.Cyan);
		}
		Point val3 = new Point(double_23, HTvhsRpW3yf);
		Point val4 = new Point(double_23, HTvhsRpW3yf + double_19);
		Point val5 = new Point(double_23 + double_20, HTvhsRpW3yf + double_19);
		Point b = new Point(-250.0, 0.0);
		FdhcWsRaNf5((System.Windows.Controls.Panel)SectionPreviewCanvas, func(val3), func(val4), func(Add(val3, b)), func(Add(val4, b)), $"h = {double_19:F1} mm", brush2, brush3);
		Point b2 = new Point(0.0, 250.0);
		FdhcWsRaNf5((System.Windows.Controls.Panel)SectionPreviewCanvas, func(val4), func(val5), func(Add(val4, b2)), func(Add(val5, b2)), $"b = {double_20:N0} mm", brush2, brush3);
		Point val6 = new Point(double_23 + num2 * 0.4, HTvhsRpW3yf + num3 * 0.4);
		Point val7 = new Point(val6.X, val6.Y - num8);
		Point val8 = new Point(val6.X, val6.Y - num8 - num7);
		Point b3 = new Point(-350.0, -350.0);
		FdhcWsRaNf5((System.Windows.Controls.Panel)SectionPreviewCanvas, func(val7), func(val8), func(Add(val7, b3)), func(Add(val8, b3)), $"BTCT = {double_21:N0} mm", brush2, brush3);
		LK5cWT6EBPs(SectionPreviewCanvas, func(new Point(double_23 + double_20 * 1.5, HTvhsRpW3yf + double_19 * 1.5)), func(new Point(double_23 + num2 * 0.5, HTvhsRpW3yf + num3 * 0.5 - 100.0)), brush3);
	}

	private void rLQcWc6p9EX(StairLayout stairLayout_0, double double_19, double double_20, double double_21)
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		double stairWidthMm = stairLayout_0.StairWidthMm;
		double flightGapMm = stairLayout_0.FlightGapMm;
		double num = 2.0 * stairWidthMm + flightGapMm;
		double CDChsDod2Xf = 80.0;
		double f1VhsbroPYV = Math.Min((((FrameworkElement)SectionPreviewCanvas).ActualWidth - 2.0 * CDChsDod2Xf) / Math.Max(100.0, num), (((FrameworkElement)SectionPreviewCanvas).ActualHeight - 2.0 * CDChsDod2Xf) / Math.Max(100.0, double_20 + double_21 + 500.0));
		Func<Point, Point> func = (Point p) =>
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			return new Point(CDChsDod2Xf + p.X * f1VhsbroPYV, ((FrameworkElement)SectionPreviewCanvas).ActualHeight / 2.0 - (p.Y - double_19) * f1VhsbroPYV);
		};
		Brush fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 160, 220));
		Brush brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 140, 0));
		Brush brush_ = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 140, 0));
		Brush object_ = (TryFindResource("TextPrimaryBrush") as Brush) ?? Brushes.White;
		Polygon polygon = new Polygon
		{
			Fill = fill,
			Stroke = Brushes.White,
			StrokeThickness = 1.5,
			Opacity = 0.85
		};
		polygon.Points.Add(func(new Point(0.0, double_19 - double_21)));
		polygon.Points.Add(func(new Point(num, double_19 - double_21)));
		polygon.Points.Add(func(new Point(num, double_19 - double_21 - double_20)));
		polygon.Points.Add(func(new Point(0.0, double_19 - double_21 - double_20)));
		((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(polygon);
		if (double_21 > 0.0)
		{
			Polygon polygon2 = new Polygon
			{
				Fill = brush,
				Stroke = brush,
				StrokeThickness = 1.0,
				Opacity = 0.9
			};
			polygon2.Points.Add(func(new Point(0.0, double_19)));
			polygon2.Points.Add(func(new Point(num, double_19)));
			polygon2.Points.Add(func(new Point(num, double_19 - double_21)));
			polygon2.Points.Add(func(new Point(0.0, double_19 - double_21)));
			((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Add(polygon2);
		}
		FdhcWsRaNf5((System.Windows.Controls.Panel)SectionPreviewCanvas, func(new Point(0.0, double_19)), func(new Point(stairWidthMm, double_19)), func(new Point(0.0, double_19 + 250.0)), func(new Point(stairWidthMm, double_19 + 250.0)), $"Vế 1: {stairWidthMm:N0}mm", brush_, object_);
		FdhcWsRaNf5((System.Windows.Controls.Panel)SectionPreviewCanvas, func(new Point(stairWidthMm, double_19)), func(new Point(stairWidthMm + flightGapMm, double_19)), func(new Point(stairWidthMm, double_19 + 250.0)), func(new Point(stairWidthMm + flightGapMm, double_19 + 250.0)), $"Khe: {flightGapMm:N0}mm", brush_, object_);
		FdhcWsRaNf5((System.Windows.Controls.Panel)SectionPreviewCanvas, func(new Point(stairWidthMm + flightGapMm, double_19)), func(new Point(num, double_19)), func(new Point(stairWidthMm + flightGapMm, double_19 + 250.0)), func(new Point(num, double_19 + 250.0)), $"Vế 2: {stairWidthMm:N0}mm", brush_, object_);
	}

	private static void LK5cWT6EBPs(object object_16, Point point_21, Point point_22, object object_17)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Point val = new Point(((FrameworkElement)object_16).ActualWidth - 260.0, 40.0);
		Border border = new Border
		{
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, 20, 25, 35)),
			BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 191, byte.MaxValue)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(5.0),
			Padding = new Thickness(10.0, 8.0, 10.0, 8.0)
		};
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(new TextBlock
		{
			Text = "CẤU TẠO BẢN THANG (TỪ TRÊN XUỐNG):",
			FontWeight = FontWeights.Bold,
			FontSize = 11.0,
			Foreground = Brushes.White,
			Margin = new Thickness(0.0, 0.0, 0.0, 4.0)
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = "1. Bậc gạch xây / lót (Step Topping)",
			FontSize = 10.5,
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(200, 160, byte.MaxValue)),
			Margin = new Thickness(0.0, 0.0, 0.0, 2.0)
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = "2. Lớp vữa lót 20mm (Mortar Bedding)",
			FontSize = 10.5,
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 160, 50)),
			Margin = new Thickness(0.0, 0.0, 0.0, 2.0)
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = "3. Bản BTCT 150mm (Structural Slab)",
			FontSize = 10.5,
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 210, byte.MaxValue))
		});
		border.Child = stackPanel;
		Canvas.SetLeft(border, val.X);
		Canvas.SetTop(border, val.Y);
		((System.Windows.Controls.Panel)object_16).Children.Add(border);
	}

	private void go8cW3HRZh6(object sender, RoutedEventArgs e)
	{
		TVpc1jhkFm0 = !TVpc1jhkFm0;
		if (ToggleBgButton != null)
		{
			((ContentControl)ToggleBgButton).Content = ((!TVpc1jhkFm0) ? "Nền sáng" : "Nền tối");
		}
		yF3cW6R1RLT(hO1cSnhc9D7());
	}

	private void uTycWZCDLjA(object sender, MouseButtonEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (e.LeftButton == MouseButtonState.Pressed || e.MiddleButton == MouseButtonState.Pressed)
		{
			VDec1CmVuX0 = true;
			xTXc1LfSETl = e.GetPosition((IInputElement)IsometricPreviewCanvas);
			((UIElement)IsometricPreviewCanvas).CaptureMouse();
		}
	}

	private void AhncWPP3JOC(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (VDec1CmVuX0)
		{
			Point position = e.GetPosition((IInputElement)IsometricPreviewCanvas);
			Vector val = position - xTXc1LfSETl;
			xTXc1LfSETl = position;
			ga4c1Vs5WI7 += val.X * 0.5;
			XoTc1nZd68Z = Math.Max(-89.0, Math.Min(89.0, XoTc1nZd68Z - val.Y * 0.5));
			diHcWXeYD45();
		}
	}

	private void WVRcWROFnRq(object sender, MouseButtonEventArgs e)
	{
		if (VDec1CmVuX0)
		{
			VDec1CmVuX0 = false;
			((UIElement)IsometricPreviewCanvas).ReleaseMouseCapture();
		}
	}

	private void nFjcWJACKYi(object sender, MouseButtonEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Middle)
		{
			VDec1CmVuX0 = true;
			xTXc1LfSETl = e.GetPosition((IInputElement)IsometricPreviewCanvas);
			((UIElement)IsometricPreviewCanvas).CaptureMouse();
			e.Handled = true;
		}
	}

	private void s2icWD1isgI(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Middle)
		{
			VDec1CmVuX0 = false;
			((UIElement)IsometricPreviewCanvas).ReleaseMouseCapture();
			e.Handled = true;
		}
	}

	private void sMJcWbiSYYe(object sender, MouseWheelEventArgs e)
	{
		if (e.Delta <= 0)
		{
			if (e.Delta < 0)
			{
				xKbc1sKNawt /= 1.1;
			}
		}
		else
		{
			xKbc1sKNawt *= 1.1;
		}
		xKbc1sKNawt = Math.Max(0.2, Math.Min(5.0, xKbc1sKNawt));
		diHcWXeYD45();
	}

	private void btVcWvmUnMD(object sender, RoutedEventArgs e)
	{
		ga4c1Vs5WI7 = 35.0;
		XoTc1nZd68Z = 30.0;
		xKbc1sKNawt = 1.0;
		diHcWXeYD45();
	}

	private static tyNG70hVaHffpAZYTD2M TLYcWB3AVva(tyNG70hVaHffpAZYTD2M tyNG70hVaHffpAZYTD2M_0, tyNG70hVaHffpAZYTD2M tyNG70hVaHffpAZYTD2M_1)
	{
		return new tyNG70hVaHffpAZYTD2M(tyNG70hVaHffpAZYTD2M_0.Y * tyNG70hVaHffpAZYTD2M_1.Z - tyNG70hVaHffpAZYTD2M_0.Z * tyNG70hVaHffpAZYTD2M_1.Y, tyNG70hVaHffpAZYTD2M_0.Z * tyNG70hVaHffpAZYTD2M_1.X - tyNG70hVaHffpAZYTD2M_0.X * tyNG70hVaHffpAZYTD2M_1.Z, tyNG70hVaHffpAZYTD2M_0.X * tyNG70hVaHffpAZYTD2M_1.Y - tyNG70hVaHffpAZYTD2M_0.Y * tyNG70hVaHffpAZYTD2M_1.X);
	}

	private static double KpCcWG2cEk7(tyNG70hVaHffpAZYTD2M tyNG70hVaHffpAZYTD2M_0, tyNG70hVaHffpAZYTD2M tyNG70hVaHffpAZYTD2M_1)
	{
		return tyNG70hVaHffpAZYTD2M_0.X * tyNG70hVaHffpAZYTD2M_1.X + tyNG70hVaHffpAZYTD2M_0.Y * tyNG70hVaHffpAZYTD2M_1.Y + tyNG70hVaHffpAZYTD2M_0.Z * tyNG70hVaHffpAZYTD2M_1.Z;
	}

	private static tyNG70hVaHffpAZYTD2M XffcWhOWYMQ(tyNG70hVaHffpAZYTD2M tyNG70hVaHffpAZYTD2M_0)
	{
		double num = Math.Sqrt(tyNG70hVaHffpAZYTD2M_0.X * tyNG70hVaHffpAZYTD2M_0.X + tyNG70hVaHffpAZYTD2M_0.Y * tyNG70hVaHffpAZYTD2M_0.Y + tyNG70hVaHffpAZYTD2M_0.Z * tyNG70hVaHffpAZYTD2M_0.Z);
		if (num >= 1E-06)
		{
			return new tyNG70hVaHffpAZYTD2M(tyNG70hVaHffpAZYTD2M_0.X / num, tyNG70hVaHffpAZYTD2M_0.Y / num, tyNG70hVaHffpAZYTD2M_0.Z / num);
		}
		return new tyNG70hVaHffpAZYTD2M(0.0, 0.0, 1.0);
	}

	private static bool HvmcWwOw7ms(System.Windows.Media.Color color_5)
	{
		if (color_5.R != 138 || color_5.G != 43)
		{
			return false;
		}
		return color_5.B == 226;
	}

	private static bool WdTcWQUL499(System.Windows.Media.Color color_5)
	{
		if (color_5.R != byte.MaxValue || color_5.G != 140)
		{
			return false;
		}
		return color_5.B == 0;
	}

	private void yF3cW6R1RLT(StairLayout stairLayout_0)
	{
		if (IsometricViewport == null || IsometricPreviewCanvas == null || ((FrameworkElement)IsometricPreviewCanvas).ActualWidth < 20.0 || ((FrameworkElement)IsometricPreviewCanvas).ActualHeight < 20.0)
		{
			return;
		}
		((System.Windows.Controls.Panel)IsometricPreviewCanvas).Children.Clear();
		if (IsometricCanvasBorder != null)
		{
			IsometricCanvasBorder.Background = ((!TVpc1jhkFm0) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(20, 21, 27)) : Brushes.White);
			IsometricCanvasBorder.BorderBrush = (TVpc1jhkFm0 ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(208, 208, 208)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(58, 60, 64)));
		}
		if (IsometricHelpText != null)
		{
			IsometricHelpText.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(185, 190, 205));
		}
		List<y4WFt8hVSl38KSfX1kV6> list = NCbcWya8Qit(stairLayout_0);
		IsometricViewport.Children.Clear();
		if (list.Count == 0)
		{
			return;
		}
		double num = list.SelectMany((y4WFt8hVSl38KSfX1kV6 f) => f.Vertices).Min((fncZTohVg8O99guJsG9K p) => p.X);
		double num2 = list.SelectMany((y4WFt8hVSl38KSfX1kV6 f) => f.Vertices).Min((fncZTohVg8O99guJsG9K p) => p.Y);
		double num3 = list.SelectMany((y4WFt8hVSl38KSfX1kV6 f) => f.Vertices).Min((fncZTohVg8O99guJsG9K p) => p.Z);
		double num4 = list.SelectMany((y4WFt8hVSl38KSfX1kV6 f) => f.Vertices).Max((fncZTohVg8O99guJsG9K p) => p.X);
		double num5 = list.SelectMany((y4WFt8hVSl38KSfX1kV6 f) => f.Vertices).Max((fncZTohVg8O99guJsG9K p) => p.Y);
		double num6 = list.SelectMany((y4WFt8hVSl38KSfX1kV6 f) => f.Vertices).Max((fncZTohVg8O99guJsG9K p) => p.Z);
		wMFc1HZpfFX = new Point3D((num + num4) / 2.0, (num2 + num5) / 2.0, (num3 + num6) / 2.0);
		double num7 = Math.Sqrt(Math.Pow(num4 - num, 2.0) + Math.Pow(num5 - num2, 2.0) + Math.Pow(num6 - num3, 2.0));
		double val = ((FrameworkElement)IsometricPreviewCanvas).ActualWidth / Math.Max(1.0, ((FrameworkElement)IsometricPreviewCanvas).ActualHeight);
		q3Gc1UhXxUI = Math.Max(100.0, num7 * 1.18 * Math.Max(1.0, val));
		Model3DGroup model3DGroup = new Model3DGroup();
		model3DGroup.Children.Add(new AmbientLight(System.Windows.Media.Color.FromRgb(125, 125, 125)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(235, 235, 235), new Vector3D(-0.4, 0.55, -1.0)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(105, 105, 105), new Vector3D(0.7, -0.3, -0.25)));
		foreach (y4WFt8hVSl38KSfX1kV6 item in list)
		{
			if (item.Vertices == null || item.Vertices.Count < 3)
			{
				continue;
			}
			List<int> list2 = bKQcW0VCDKE(item.Vertices);
			if (list2.Count < 3)
			{
				continue;
			}
			MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
			foreach (fncZTohVg8O99guJsG9K vertex in item.Vertices)
			{
				meshGeometry3D.Positions.Add(new Point3D(vertex.X, vertex.Y, vertex.Z));
			}
			foreach (int item2 in list2)
			{
				meshGeometry3D.TriangleIndices.Add(item2);
			}
			SolidColorBrush solidColorBrush = new SolidColorBrush(item.BaseColor);
			object isoShowRebar3DCheck = IsoShowRebar3DCheck;
			SolidColorBrush solidColorBrush2 = solidColorBrush;
			double opacity;
			if (isoShowRebar3DCheck != null && ((System.Windows.Controls.Primitives.ToggleButton)isoShowRebar3DCheck).IsChecked == true)
			{
				opacity = ((!HvmcWwOw7ms(item.BaseColor) && !WdTcWQUL499(item.BaseColor)) ? 0.24 : 0.08);
			}
			else
			{
				opacity = 1.0;
			}
			solidColorBrush2.Opacity = opacity;
			SolidColorBrush brush = solidColorBrush;
			MaterialGroup materialGroup = new MaterialGroup();
			materialGroup.Children.Add(new DiffuseMaterial(brush));
			materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(225, 225, 225)), 18.0));
			GeometryModel3D value = new GeometryModel3D(meshGeometry3D, materialGroup)
			{
				BackMaterial = materialGroup
			};
			model3DGroup.Children.Add(value);
		}
		object isoShowRebar3DCheck2 = IsoShowRebar3DCheck;
		if (isoShowRebar3DCheck2 != null && ((System.Windows.Controls.Primitives.ToggleButton)isoShowRebar3DCheck2).IsChecked == true)
		{
			int num8 = 3;
			int count = model3DGroup.Children.Count;
			KcRc80JVmGV((Freezable)(object)model3DGroup, stairLayout_0, new Vector3D(0.0, 0.0, 0.0), bool_35: false, bool_36: true, bool_37: true, bool_38: true);
			int num9 = model3DGroup.Children.Count - count;
			for (int num10 = 0; num10 < num9; num10++)
			{
				if (model3DGroup.Children.Count <= num8)
				{
					break;
				}
				Model3D value2 = model3DGroup.Children[model3DGroup.Children.Count - 1];
				model3DGroup.Children.RemoveAt(model3DGroup.Children.Count - 1);
				model3DGroup.Children.Insert(num8, value2);
			}
		}
		IsometricViewport.Children.Add(new ModelVisual3D
		{
			Content = model3DGroup
		});
		diHcWXeYD45();
	}

	private void qKucWrSNwFG(object sender, RoutedEventArgs e)
	{
		if (POIcuuwQNlB || rrpc7zTR3wq)
		{
			return;
		}
		try
		{
			yF3cW6R1RLT(hO1cSnhc9D7());
		}
		catch (Exception ex)
		{
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Lỗi hiển thị thép 3D: " + ex.Message;
			}
		}
	}

	private void diHcWXeYD45()
	{
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		if (dK9cOgw5uEj != null && IsometricPreviewCanvas != null)
		{
			double num = ga4c1Vs5WI7 * Math.PI / 180.0;
			double num2 = XoTc1nZd68Z * Math.PI / 180.0;
			double num3 = Math.Cos(num2);
			Vector3D vector3D = new Vector3D((0.0 - num3) * Math.Cos(num), (0.0 - num3) * Math.Sin(num), 0.0 - Math.Sin(num2));
			if (!(vector3D.Length >= 1E-06))
			{
				vector3D = new Vector3D(-1.0, -1.0, -1.0);
			}
			vector3D.Normalize();
			double num4 = Math.Max(1000.0, q3Gc1UhXxUI * 2.5);
			((ProjectionCamera)dK9cOgw5uEj).Position = wMFc1HZpfFX - vector3D * num4;
			((ProjectionCamera)dK9cOgw5uEj).LookDirection = vector3D * num4;
			Vector3D upDirection = ((Math.Abs(Vector3D.DotProduct(vector3D, new Vector3D(0.0, 0.0, 1.0))) <= 0.97) ? new Vector3D(0.0, 0.0, 1.0) : new Vector3D(0.0, 1.0, 0.0));
			((ProjectionCamera)dK9cOgw5uEj).UpDirection = upDirection;
			((OrthographicCamera)dK9cOgw5uEj).Width = Math.Max(10.0, q3Gc1UhXxUI / Math.Max(0.05, xKbc1sKNawt));
			((ProjectionCamera)dK9cOgw5uEj).NearPlaneDistance = 1.0;
			((ProjectionCamera)dK9cOgw5uEj).FarPlaneDistance = num4 * 4.0;
			((System.Windows.Controls.Panel)IsometricPreviewCanvas).Children.Clear();
			plGc8Mde6W7((System.Windows.Controls.Panel)IsometricPreviewCanvas, new Point(45.0, ((FrameworkElement)IsometricPreviewCanvas).ActualHeight - 45.0), ga4c1Vs5WI7, TVpc1jhkFm0);
		}
	}

	private static List<int> bKQcW0VCDKE(IReadOnlyList<fncZTohVg8O99guJsG9K> ireadOnlyList_0)
	{
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count < 3)
		{
			return list;
		}
		if (ireadOnlyList_0.Count != 3)
		{
			tyNG70hVaHffpAZYTD2M tyNG70hVaHffpAZYTD2M2 = default;
			for (int i = 0; i < ireadOnlyList_0.Count; i++)
			{
				fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K2 = ireadOnlyList_0[i];
				fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K3 = ireadOnlyList_0[(i + 1) % ireadOnlyList_0.Count];
				tyNG70hVaHffpAZYTD2M2.X += (fncZTohVg8O99guJsG9K2.Y - fncZTohVg8O99guJsG9K3.Y) * (fncZTohVg8O99guJsG9K2.Z + fncZTohVg8O99guJsG9K3.Z);
				tyNG70hVaHffpAZYTD2M2.Y += (fncZTohVg8O99guJsG9K2.Z - fncZTohVg8O99guJsG9K3.Z) * (fncZTohVg8O99guJsG9K2.X + fncZTohVg8O99guJsG9K3.X);
				tyNG70hVaHffpAZYTD2M2.Z += (fncZTohVg8O99guJsG9K2.X - fncZTohVg8O99guJsG9K3.X) * (fncZTohVg8O99guJsG9K2.Y + fncZTohVg8O99guJsG9K3.Y);
			}
			int EZAhsh8GNQ3 = ((Math.Abs(tyNG70hVaHffpAZYTD2M2.X) < Math.Abs(tyNG70hVaHffpAZYTD2M2.Y) || Math.Abs(tyNG70hVaHffpAZYTD2M2.X) < Math.Abs(tyNG70hVaHffpAZYTD2M2.Z)) ? ((!(Math.Abs(tyNG70hVaHffpAZYTD2M2.Y) < Math.Abs(tyNG70hVaHffpAZYTD2M2.Z))) ? 1 : 2) : 0);
			List<Point> UcPhswyKQTD = ((IEnumerable<fncZTohVg8O99guJsG9K>)ireadOnlyList_0).Select((Func<fncZTohVg8O99guJsG9K, Point>)((fncZTohVg8O99guJsG9K p) =>
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				if (EZAhsh8GNQ3 == 0)
				{
					return new Point(p.Y, p.Z);
				}
				return (EZAhsh8GNQ3 == 1) ? new Point(p.X, p.Z) : new Point(p.X, p.Y);
			})).ToList();
			double num = 0.0;
			for (int num2 = 0; num2 < UcPhswyKQTD.Count; num2++)
			{
				Point val = UcPhswyKQTD[num2];
				Point val2 = UcPhswyKQTD[(num2 + 1) % UcPhswyKQTD.Count];
				num += val.X * val2.Y - val2.X * val.Y;
			}
			double num3 = ((num < 0.0) ? (-1.0) : 1.0);
			List<int> list2 = Enumerable.Range(0, ireadOnlyList_0.Count).ToList();
			int num4 = ireadOnlyList_0.Count * ireadOnlyList_0.Count;
			while (list2.Count > 3 && num4-- > 0)
			{
				bool flag = false;
				for (int num5 = 0; num5 < list2.Count; num5++)
				{
					int oTIhs6XEWFy = list2[(num5 - 1 + list2.Count) % list2.Count];
					int PxahsrLfmQ5 = list2[num5];
					int TrDhsXkMxWk = list2[(num5 + 1) % list2.Count];
					Point a = UcPhswyKQTD[oTIhs6XEWFy];
					Point b = UcPhswyKQTD[PxahsrLfmQ5];
					Point c = UcPhswyKQTD[TrDhsXkMxWk];
					if (((b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X)) * num3 > 1E-07 && !list2.Any((int index) =>
					{
						//IL_002f: Unknown result type (might be due to invalid IL or missing references)
						//IL_0035: Unknown result type (might be due to invalid IL or missing references)
						//IL_003b: Unknown result type (might be due to invalid IL or missing references)
						//IL_0041: Unknown result type (might be due to invalid IL or missing references)
						return index != oTIhs6XEWFy && index != PxahsrLfmQ5 && index != TrDhsXkMxWk && YEEcW2A1Qge(UcPhswyKQTD[index], a, b, c);
					}))
					{
						list.Add(oTIhs6XEWFy);
						list.Add(PxahsrLfmQ5);
						list.Add(TrDhsXkMxWk);
						list2.RemoveAt(num5);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					break;
				}
			}
			if (list2.Count == 3)
			{
				list.Add(list2[0]);
				list.Add(list2[1]);
				list.Add(list2[2]);
			}
			if (list.Count < 3)
			{
				list.Clear();
				for (int num6 = 1; num6 < ireadOnlyList_0.Count - 1; num6++)
				{
					list.Add(0);
					list.Add(num6);
					list.Add(num6 + 1);
				}
			}
			return list;
		}
		return new List<int> { 0, 1, 2 };
	}

	private static bool YEEcW2A1Qge(Point point_21, Point point_22, Point point_23, Point point_24)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		double num = lXdcWfE60b6(point_21, point_22, point_23);
		double num2 = lXdcWfE60b6(point_21, point_23, point_24);
		double num3 = lXdcWfE60b6(point_21, point_24, point_22);
		bool flag = !(num >= -1E-07) || num2 < -1E-07 || num3 < -1E-07;
		bool flag2 = !(num <= 1E-07) || num2 > 1E-07 || num3 > 1E-07;
		return !(flag & flag2);
	}

	private static double lXdcWfE60b6(Point point_21, Point point_22, Point point_23)
	{
		return (point_21.X - point_23.X) * (point_22.Y - point_23.Y) - (point_22.X - point_23.X) * (point_21.Y - point_23.Y);
	}

	private void k8mcWI7gZQG(StairLayout stairLayout_0)
	{
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a4: Unknown result type (might be due to invalid IL or missing references)
		if (IsometricPreviewCanvas == null || ((FrameworkElement)IsometricPreviewCanvas).ActualWidth < 20.0 || ((FrameworkElement)IsometricPreviewCanvas).ActualHeight < 20.0)
		{
			return;
		}
		((System.Windows.Controls.Panel)IsometricPreviewCanvas).Children.Clear();
		if (IsometricCanvasBorder != null)
		{
			IsometricCanvasBorder.Background = (TVpc1jhkFm0 ? Brushes.White : new SolidColorBrush(System.Windows.Media.Color.FromRgb(20, 21, 27)));
			IsometricCanvasBorder.BorderBrush = (TVpc1jhkFm0 ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(208, 208, 208)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(58, 60, 64)));
		}
		if (IsometricHelpText != null)
		{
			IsometricHelpText.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(185, 190, 205));
		}
		List<y4WFt8hVSl38KSfX1kV6> list = NCbcWya8Qit(stairLayout_0);
		if (list.Count == 0)
		{
			return;
		}
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MinValue;
		double num6 = double.MinValue;
		foreach (y4WFt8hVSl38KSfX1kV6 item in list)
		{
			foreach (fncZTohVg8O99guJsG9K vertex in item.Vertices)
			{
				num = Math.Min(num, vertex.X);
				num2 = Math.Min(num2, vertex.Y);
				num3 = Math.Min(num3, vertex.Z);
				num4 = Math.Max(num4, vertex.X);
				num5 = Math.Max(num5, vertex.Y);
				num6 = Math.Max(num6, vertex.Z);
			}
		}
		double PIOhsyRd2KC = (num + num4) / 2.0;
		double sGkhsSWdWTX = (num2 + num5) / 2.0;
		double UabhsW9TkPc = (num3 + num6) / 2.0;
		double num7 = ga4c1Vs5WI7 * Math.PI / 180.0;
		double num8 = XoTc1nZd68Z * Math.PI / 180.0;
		double m6Vhs86XSN5 = Math.Cos(num7);
		double HBBhs5RRuih = Math.Sin(num7);
		double KIhhsu34p4u = Math.Cos(num8);
		double hLqhs1RYMoi = Math.Sin(num8);
		tyNG70hVaHffpAZYTD2M tyNG70hVaHffpAZYTD2M_ = XffcWhOWYMQ(new tyNG70hVaHffpAZYTD2M(0.4, -0.6, 0.9));
		Func<fncZTohVg8O99guJsG9K, fncZTohVg8O99guJsG9K> zjchs7tLH5Q = (fncZTohVg8O99guJsG9K pt) =>
		{
			double num14 = pt.X - PIOhsyRd2KC;
			double num15 = pt.Y - sGkhsSWdWTX;
			double num16 = pt.Z - UabhsW9TkPc;
			double num17 = num14 * m6Vhs86XSN5 - num15 * HBBhs5RRuih;
			double num18 = num14 * HBBhs5RRuih + num15 * m6Vhs86XSN5;
			double num19 = num16;
			double double_ = num17;
			double double_2 = num18 * KIhhsu34p4u - num19 * hLqhs1RYMoi;
			double double_3 = num18 * hLqhs1RYMoi + num19 * KIhhsu34p4u;
			return new fncZTohVg8O99guJsG9K(double_, double_2, double_3);
		};
		double DvrhsqSgXA0 = double.MaxValue;
		double ARQhsKBgFuB = double.MaxValue;
		double QTahsgK2VU7 = double.MinValue;
		double LSqhsEoVJSG = double.MinValue;
		System.Windows.Media.Color strokeColor = ((!TVpc1jhkFm0) ? System.Windows.Media.Color.FromRgb(180, 180, 180) : System.Windows.Media.Color.FromRgb(34, 34, 34));
		foreach (y4WFt8hVSl38KSfX1kV6 item2 in list)
		{
			List<fncZTohVg8O99guJsG9K> list2 = (item2.TransformedVertices = item2.Vertices.Select((fncZTohVg8O99guJsG9K v) => zjchs7tLH5Q(v)).ToList());
			item2.AvgZ = list2.Average((fncZTohVg8O99guJsG9K v) => v.Y);
			item2.RenderLayer = (HvmcWwOw7ms(item2.BaseColor) ? 3 : ((!WdTcWQUL499(item2.BaseColor)) ? 1 : 2));
			foreach (fncZTohVg8O99guJsG9K item3 in list2)
			{
				DvrhsqSgXA0 = Math.Min(DvrhsqSgXA0, item3.X);
				ARQhsKBgFuB = Math.Min(ARQhsKBgFuB, item3.Z);
				QTahsgK2VU7 = Math.Max(QTahsgK2VU7, item3.X);
				LSqhsEoVJSG = Math.Max(LSqhsEoVJSG, item3.Z);
			}
			if (item2.Vertices.Count < 3)
			{
				item2.ShadedColor = item2.BaseColor;
			}
			else
			{
				tyNG70hVaHffpAZYTD2M tyNG70hVaHffpAZYTD2M2 = new tyNG70hVaHffpAZYTD2M(item2.Vertices[0].X, item2.Vertices[0].Y, item2.Vertices[0].Z);
				tyNG70hVaHffpAZYTD2M tyNG70hVaHffpAZYTD2M3 = new tyNG70hVaHffpAZYTD2M(item2.Vertices[1].X, item2.Vertices[1].Y, item2.Vertices[1].Z);
				tyNG70hVaHffpAZYTD2M tyNG70hVaHffpAZYTD2M_2 = XffcWhOWYMQ(TLYcWB3AVva(tyNG70hVaHffpAZYTD2M_1: new tyNG70hVaHffpAZYTD2M(item2.Vertices[2].X, item2.Vertices[2].Y, item2.Vertices[2].Z) - tyNG70hVaHffpAZYTD2M2, tyNG70hVaHffpAZYTD2M_0: tyNG70hVaHffpAZYTD2M3 - tyNG70hVaHffpAZYTD2M2));
				item2.IsStructuralSide = !HvmcWwOw7ms(item2.BaseColor) && !WdTcWQUL499(item2.BaseColor) && Math.Abs(tyNG70hVaHffpAZYTD2M_2.Z) < 0.8;
				double num9 = Math.Max(0.0, KpCcWG2cEk7(tyNG70hVaHffpAZYTD2M_2, tyNG70hVaHffpAZYTD2M_));
				double num10 = (TVpc1jhkFm0 ? (0.68 + 0.32 * num9) : (0.58 + 0.42 * num9));
				item2.ShadedColor = System.Windows.Media.Color.FromRgb((byte)Math.Min(255.0, (double)(int)item2.BaseColor.R * num10), (byte)Math.Min(255.0, (double)(int)item2.BaseColor.G * num10), (byte)Math.Min(255.0, (double)(int)item2.BaseColor.B * num10));
			}
			if (TVpc1jhkFm0)
			{
				item2.StrokeColor = strokeColor;
			}
		}
		double num11 = Math.Max(100.0, QTahsgK2VU7 - DvrhsqSgXA0);
		double num12 = Math.Max(100.0, LSqhsEoVJSG - ARQhsKBgFuB);
		double num13 = Math.Min((((FrameworkElement)IsometricPreviewCanvas).ActualWidth - 140.0) / num11, (((FrameworkElement)IsometricPreviewCanvas).ActualHeight - 140.0) / num12);
		double D8ohsafjpTn = num13 * xKbc1sKNawt;
		Func<fncZTohVg8O99guJsG9K, Point> func = (fncZTohVg8O99guJsG9K pt) =>
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			return new Point(((FrameworkElement)IsometricPreviewCanvas).ActualWidth / 2.0 + (pt.X - (DvrhsqSgXA0 + QTahsgK2VU7) / 2.0) * D8ohsafjpTn, ((FrameworkElement)IsometricPreviewCanvas).ActualHeight / 2.0 - (pt.Z - (ARQhsKBgFuB + LSqhsEoVJSG) / 2.0) * D8ohsafjpTn);
		};
		List<y4WFt8hVSl38KSfX1kV6> list4 = (from f in list
			orderby f.AvgZ, f.RenderLayer, (f.TransformedVertices.Count != 0) ? f.TransformedVertices.Max((fncZTohVg8O99guJsG9K v) => v.Y) : double.MinValue
			select f).ToList();
		foreach (y4WFt8hVSl38KSfX1kV6 item4 in list4)
		{
			Polygon polygon = new Polygon
			{
				Fill = new SolidColorBrush(item4.ShadedColor)
				{
					Opacity = 1.0
				},
				Stroke = new SolidColorBrush(item4.StrokeColor),
				StrokeThickness = (TVpc1jhkFm0 ? 1.2 : 1.0),
				StrokeLineJoin = PenLineJoin.Round
			};
			foreach (fncZTohVg8O99guJsG9K transformedVertex in item4.TransformedVertices)
			{
				polygon.Points.Add(func(transformedVertex));
			}
			((System.Windows.Controls.Panel)IsometricPreviewCanvas).Children.Add(polygon);
		}
		foreach (y4WFt8hVSl38KSfX1kV6 item5 in list4.Where((y4WFt8hVSl38KSfX1kV6 f) => f.IsStructuralSide))
		{
			Polygon polygon2 = new Polygon
			{
				Fill = new SolidColorBrush(item5.ShadedColor)
				{
					Opacity = 1.0
				},
				Stroke = new SolidColorBrush(item5.StrokeColor),
				StrokeThickness = (TVpc1jhkFm0 ? 1.2 : 1.0),
				StrokeLineJoin = PenLineJoin.Round
			};
			foreach (fncZTohVg8O99guJsG9K transformedVertex2 in item5.TransformedVertices)
			{
				polygon2.Points.Add(func(transformedVertex2));
			}
			((System.Windows.Controls.Panel)IsometricPreviewCanvas).Children.Add(polygon2);
		}
		plGc8Mde6W7((System.Windows.Controls.Panel)IsometricPreviewCanvas, new Point(45.0, ((FrameworkElement)IsometricPreviewCanvas).ActualHeight - 45.0), ga4c1Vs5WI7, TVpc1jhkFm0);
	}

	private static List<y4WFt8hVSl38KSfX1kV6> NCbcWya8Qit(StairLayout stairLayout_0)
	{
		M6TcWqS0Ff2(stairLayout_0);
		List<y4WFt8hVSl38KSfX1kV6> list = new List<y4WFt8hVSl38KSfX1kV6>();
		zuocW7ZvPAC(list, stairLayout_0);
		System.Windows.Media.Color color = System.Windows.Media.Color.FromRgb(0, 160, 220);
		System.Windows.Media.Color color2 = System.Windows.Media.Color.FromRgb(0, 100, 150);
		System.Windows.Media.Color color3 = System.Windows.Media.Color.FromRgb(byte.MaxValue, 140, 0);
		System.Windows.Media.Color color4 = System.Windows.Media.Color.FromRgb(180, 90, 0);
		System.Windows.Media.Color color5 = System.Windows.Media.Color.FromRgb(138, 43, 226);
		System.Windows.Media.Color color6 = System.Windows.Media.Color.FromRgb(90, 20, 160);
		System.Windows.Media.Color color_ = color;
		System.Windows.Media.Color color_2 = color2;
		if (!stairLayout_0.HasImportedPlan)
		{
			if (!stairLayout_0.IsZigzag)
			{
				double stairWidthMm = stairLayout_0.StairWidthMm;
				double treadMm = stairLayout_0.TreadMm;
				double landingDepthMm = stairLayout_0.LandingDepthMm;
				double actualRiserMm = stairLayout_0.ActualRiserMm;
				double waistThicknessMm = stairLayout_0.WaistThicknessMm;
				double mortarThicknessMm = stairLayout_0.MortarThicknessMm;
				double flightGapMm = stairLayout_0.FlightGapMm;
				fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_ = new fncZTohVg8O99guJsG9K(stairWidthMm / 2.0, 0.0, 0.0);
				fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_2 = new fncZTohVg8O99guJsG9K(0.0, 1.0, 0.0);
				int num = 0;
				IReadOnlyList<int> readOnlyList = stairLayout_0.RuATVT3QXrT();
				IReadOnlyList<int> readOnlyList2 = stairLayout_0.UWLTV370J76();
				if (stairLayout_0.Preset != StairPreset.ThreeFlightU)
				{
					if (stairLayout_0.Preset != StairPreset.ThreeFlightUWinder)
					{
						if (stairLayout_0.Preset != StairPreset.LShapeWinder)
						{
							for (int i = 0; i < readOnlyList.Count; i++)
							{
								int num2 = readOnlyList[i];
								G0ScW1YcZ44(list, fncZTohVg8O99guJsG9K_, fncZTohVg8O99guJsG9K_2, stairWidthMm, treadMm, actualRiserMm, waistThicknessMm, mortarThicknessMm, num2, num, color, color2, color3, color4, color5, color6, bool_35: true, i > 0, i < readOnlyList.Count - 1);
								num += num2;
								int num3 = readOnlyList2[i];
								fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_3 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_.X + fncZTohVg8O99guJsG9K_2.X * ((double)num3 * treadMm), fncZTohVg8O99guJsG9K_.Y + fncZTohVg8O99guJsG9K_2.Y * ((double)num3 * treadMm), (double)num * actualRiserMm);
								if (i >= readOnlyList.Count - 1)
								{
									continue;
								}
								PcwcWK9vHc8(list, fncZTohVg8O99guJsG9K_3, fncZTohVg8O99guJsG9K_2, stairWidthMm, landingDepthMm, fncZTohVg8O99guJsG9K_3.Z, waistThicknessMm, mortarThicknessMm, stairLayout_0.Preset, flightGapMm, color_, color_2, color3, color4);
								if (stairLayout_0.Preset != StairPreset.Straight)
								{
									if (stairLayout_0.Preset != StairPreset.LShape)
									{
										if (stairLayout_0.Preset == StairPreset.UShape)
										{
											fncZTohVg8O99guJsG9K_2 = new fncZTohVg8O99guJsG9K(0.0, -1.0, 0.0);
											fncZTohVg8O99guJsG9K_ = new fncZTohVg8O99guJsG9K(stairWidthMm + flightGapMm + stairWidthMm / 2.0, fncZTohVg8O99guJsG9K_3.Y, fncZTohVg8O99guJsG9K_3.Z);
										}
									}
									else
									{
										fncZTohVg8O99guJsG9K_2 = new fncZTohVg8O99guJsG9K(1.0, 0.0, 0.0);
										fncZTohVg8O99guJsG9K_ = new fncZTohVg8O99guJsG9K(stairWidthMm, fncZTohVg8O99guJsG9K_3.Y + stairWidthMm / 2.0, fncZTohVg8O99guJsG9K_3.Z);
									}
								}
								else
								{
									fncZTohVg8O99guJsG9K_ = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X + fncZTohVg8O99guJsG9K_2.X * landingDepthMm, fncZTohVg8O99guJsG9K_3.Y + fncZTohVg8O99guJsG9K_2.Y * landingDepthMm, fncZTohVg8O99guJsG9K_3.Z);
								}
							}
							return list;
						}
						TwoFlightStairGeometry twoFlightStairGeometry2 = StairPresetGeometryBuilder.iU6cFeeZVkJ(stairLayout_0);
						i4QcWEYpR2h(list, twoFlightStairGeometry2, stairLayout_0, color, color2);
						G0ScW1YcZ44(list, new fncZTohVg8O99guJsG9K(stairWidthMm / 2.0, 0.0, 0.0), new fncZTohVg8O99guJsG9K(0.0, 1.0, 0.0), stairWidthMm, treadMm, actualRiserMm, waistThicknessMm, mortarThicknessMm, twoFlightStairGeometry2.Flight1Risers, 0, color, color2, color3, color4, color5, color6, bool_35: false, bool_36: false, bool_37: true);
						double double_ = (double)twoFlightStairGeometry2.Flight1Risers * actualRiserMm;
						TTac8lOuV2a(list, twoFlightStairGeometry2.WinderSteps, double_, mortarThicknessMm, color3, color4, color5, color6);
						apjcW4YZ9I1(list, twoFlightStairGeometry2, stairLayout_0, color, color2);
						G0ScW1YcZ44(list, new fncZTohVg8O99guJsG9K(twoFlightStairGeometry2.Flight2StartCenter.X, twoFlightStairGeometry2.Flight2StartCenter.Y, twoFlightStairGeometry2.Flight2StartCenter.Z), new fncZTohVg8O99guJsG9K(1.0, 0.0, 0.0), stairWidthMm, treadMm, actualRiserMm, waistThicknessMm, mortarThicknessMm, twoFlightStairGeometry2.Flight2Risers, twoFlightStairGeometry2.Flight1Risers + stairLayout_0.WinderStepCount - 1, color, color2, color3, color4, color5, color6, bool_35: false);
						return list;
					}
					ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry2 = StairPresetGeometryBuilder.eNGcFlGicui(stairLayout_0);
					nBfcWoHvMOA(list, threeFlightWinderStairGeometry2, stairLayout_0, color, color2);
					G0ScW1YcZ44(list, new fncZTohVg8O99guJsG9K(stairWidthMm / 2.0, 0.0, 0.0), new fncZTohVg8O99guJsG9K(0.0, 1.0, 0.0), stairWidthMm, treadMm, actualRiserMm, waistThicknessMm, mortarThicknessMm, threeFlightWinderStairGeometry2.Flight1Risers, 0, color, color2, color3, color4, color5, color6, bool_35: false, bool_36: false, bool_37: true);
					double double_2 = (double)threeFlightWinderStairGeometry2.Flight1Risers * actualRiserMm;
					TTac8lOuV2a(list, threeFlightWinderStairGeometry2.FirstWinderSteps, double_2, mortarThicknessMm, color3, color4, color5, color6);
					int num4 = threeFlightWinderStairGeometry2.Flight1Risers + threeFlightWinderStairGeometry2.FirstWinderRisers - 1;
					UGYcWktmXpO(list, threeFlightWinderStairGeometry2, stairLayout_0, color, color2);
					G0ScW1YcZ44(list, new fncZTohVg8O99guJsG9K(threeFlightWinderStairGeometry2.Flight2StartCenter.X, threeFlightWinderStairGeometry2.Flight2StartCenter.Y, threeFlightWinderStairGeometry2.Flight2StartCenter.Z), new fncZTohVg8O99guJsG9K(1.0, 0.0, 0.0), stairWidthMm, treadMm, actualRiserMm, waistThicknessMm, mortarThicknessMm, threeFlightWinderStairGeometry2.Flight2Risers, num4, color, color2, color3, color4, color5, color6, bool_35: false, bool_36: false, bool_37: true);
					double double_3 = (double)(num4 + threeFlightWinderStairGeometry2.Flight2Risers) * actualRiserMm;
					TTac8lOuV2a(list, threeFlightWinderStairGeometry2.SecondWinderSteps, double_3, mortarThicknessMm, color3, color4, color5, color6);
					int int_ = num4 + threeFlightWinderStairGeometry2.Flight2Risers + threeFlightWinderStairGeometry2.SecondWinderRisers - 1;
					zwPcWAKP1GQ(list, threeFlightWinderStairGeometry2, stairLayout_0, color, color2);
					G0ScW1YcZ44(list, new fncZTohVg8O99guJsG9K(threeFlightWinderStairGeometry2.Flight3StartCenter.X, threeFlightWinderStairGeometry2.Flight3StartCenter.Y, threeFlightWinderStairGeometry2.Flight3StartCenter.Z), new fncZTohVg8O99guJsG9K(0.0, -1.0, 0.0), stairWidthMm, treadMm, actualRiserMm, waistThicknessMm, mortarThicknessMm, threeFlightWinderStairGeometry2.Flight3Risers, int_, color, color2, color3, color4, color5, color6, bool_35: false);
					return list;
				}
				ThreeFlightStairGeometry threeFlightStairGeometry2 = StairPresetGeometryBuilder.RCwcFMDoaBH(stairLayout_0);
				G0ScW1YcZ44(list, new fncZTohVg8O99guJsG9K(stairWidthMm / 2.0, 0.0, 0.0), new fncZTohVg8O99guJsG9K(0.0, 1.0, 0.0), stairWidthMm, treadMm, actualRiserMm, waistThicknessMm, mortarThicknessMm, threeFlightStairGeometry2.Flight1Risers, 0, color, color2, color3, color4, color5, color6, bool_35: true, bool_36: false, bool_37: true);
				double num5 = (double)threeFlightStairGeometry2.Flight1Risers * actualRiserMm - KoPcOxi2fPa;
				GUYc8e0YHus(list, threeFlightStairGeometry2.FirstLandingBoundary, num5 - mortarThicknessMm - waistThicknessMm, num5 - mortarThicknessMm, color_, color_2);
				if (!(mortarThicknessMm <= 0.0))
				{
					GUYc8e0YHus(list, threeFlightStairGeometry2.FirstLandingBoundary, num5 - mortarThicknessMm, num5, color3, color4);
				}
				if (!(KoPcOxi2fPa <= 0.0))
				{
					GUYc8e0YHus(list, threeFlightStairGeometry2.FirstLandingBoundary, num5, num5 + KoPcOxi2fPa, kh9cONPlJon, S6scOcigN1E);
				}
				G0ScW1YcZ44(list, new fncZTohVg8O99guJsG9K(threeFlightStairGeometry2.Flight2StartCenter.X, threeFlightStairGeometry2.Flight2StartCenter.Y, threeFlightStairGeometry2.Flight2StartCenter.Z), new fncZTohVg8O99guJsG9K(1.0, 0.0, 0.0), stairWidthMm, treadMm, actualRiserMm, waistThicknessMm, mortarThicknessMm, threeFlightStairGeometry2.Flight2Risers, threeFlightStairGeometry2.Flight1Risers, color, color2, color3, color4, color5, color6, bool_35: true, bool_36: true, bool_37: true);
				double num6 = (double)(threeFlightStairGeometry2.Flight1Risers + threeFlightStairGeometry2.Flight2Risers) * actualRiserMm - KoPcOxi2fPa;
				GUYc8e0YHus(list, threeFlightStairGeometry2.SecondLandingBoundary, num6 - mortarThicknessMm - waistThicknessMm, num6 - mortarThicknessMm, color_, color_2);
				if (!(mortarThicknessMm <= 0.0))
				{
					GUYc8e0YHus(list, threeFlightStairGeometry2.SecondLandingBoundary, num6 - mortarThicknessMm, num6, color3, color4);
				}
				if (!(KoPcOxi2fPa <= 0.0))
				{
					GUYc8e0YHus(list, threeFlightStairGeometry2.SecondLandingBoundary, num6, num6 + KoPcOxi2fPa, kh9cONPlJon, S6scOcigN1E);
				}
				G0ScW1YcZ44(list, new fncZTohVg8O99guJsG9K(threeFlightStairGeometry2.Flight3StartCenter.X, threeFlightStairGeometry2.Flight3StartCenter.Y, threeFlightStairGeometry2.Flight3StartCenter.Z), new fncZTohVg8O99guJsG9K(0.0, -1.0, 0.0), stairWidthMm, treadMm, actualRiserMm, waistThicknessMm, mortarThicknessMm, threeFlightStairGeometry2.Flight3Risers, threeFlightStairGeometry2.Flight1Risers + threeFlightStairGeometry2.Flight2Risers, color, color2, color3, color4, color5, color6, bool_35: true, bool_36: true);
				return list;
			}
			pOJcWS8kONW(list, stairLayout_0, color, color2, color3, color4, color5, color6);
			return list;
		}
		T6Ac8n4yXjX(list, stairLayout_0, color, color2, color3, color4, color5, color6);
		return list;
	}

	private static void pOJcWS8kONW(List<y4WFt8hVSl38KSfX1kV6> list_14, StairLayout stairLayout_0, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6, System.Windows.Media.Color color_7, System.Windows.Media.Color color_8, System.Windows.Media.Color color_9, System.Windows.Media.Color color_10)
	{
		double stairWidthMm = stairLayout_0.StairWidthMm;
		double treadMm = stairLayout_0.TreadMm;
		double actualRiserMm = stairLayout_0.ActualRiserMm;
		double num = ((stairLayout_0.ZigzagThicknessMm <= 0.0) ? 100.0 : stairLayout_0.ZigzagThicknessMm);
		double flightGapMm = stairLayout_0.FlightGapMm;
		IReadOnlyList<int> readOnlyList = stairLayout_0.RuATVT3QXrT();
		IReadOnlyList<int> readOnlyList2 = stairLayout_0.UWLTV370J76();
		if (stairLayout_0.Preset != StairPreset.LShapeWinder)
		{
			if (stairLayout_0.Preset != StairPreset.ThreeFlightUWinder)
			{
				if (stairLayout_0.Preset != StairPreset.ThreeFlightU)
				{
					fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_ = new fncZTohVg8O99guJsG9K(stairWidthMm / 2.0, 0.0, 0.0);
					fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_2 = new fncZTohVg8O99guJsG9K(0.0, 1.0, 0.0);
					int num2 = 0;
					for (int i = 0; i < readOnlyList.Count; i++)
					{
						int num3 = readOnlyList[i];
						int num4 = readOnlyList2[i];
						bool flag = i == readOnlyList.Count - 1;
						C6LcWWOnZ0l(list_14, fncZTohVg8O99guJsG9K_, fncZTohVg8O99guJsG9K_2, stairWidthMm, treadMm, actualRiserMm, num, num3, num4, num2, i > 0, !flag, color_5, color_6);
						num2 += num3;
						fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_3 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_.X + fncZTohVg8O99guJsG9K_2.X * ((double)num4 * treadMm), fncZTohVg8O99guJsG9K_.Y + fncZTohVg8O99guJsG9K_2.Y * ((double)num4 * treadMm), (double)num2 * actualRiserMm);
						if (flag)
						{
							continue;
						}
						double landingDepthMm = stairLayout_0.LandingDepthMm;
						tgTcWulH73j(list_14, fncZTohVg8O99guJsG9K_3, fncZTohVg8O99guJsG9K_2, stairWidthMm, landingDepthMm, fncZTohVg8O99guJsG9K_3.Z, num, stairLayout_0.Preset, flightGapMm, color_5, color_6);
						if (stairLayout_0.Preset != StairPreset.Straight)
						{
							if (stairLayout_0.Preset != StairPreset.LShape)
							{
								if (stairLayout_0.Preset == StairPreset.UShape)
								{
									fncZTohVg8O99guJsG9K_2 = new fncZTohVg8O99guJsG9K(0.0, -1.0, 0.0);
									fncZTohVg8O99guJsG9K_ = new fncZTohVg8O99guJsG9K(stairWidthMm + flightGapMm + stairWidthMm / 2.0, fncZTohVg8O99guJsG9K_3.Y, 0.0);
								}
							}
							else
							{
								fncZTohVg8O99guJsG9K_2 = new fncZTohVg8O99guJsG9K(1.0, 0.0, 0.0);
								fncZTohVg8O99guJsG9K_ = new fncZTohVg8O99guJsG9K(stairWidthMm, fncZTohVg8O99guJsG9K_3.Y + stairWidthMm / 2.0, 0.0);
							}
						}
						else
						{
							fncZTohVg8O99guJsG9K_ = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X + fncZTohVg8O99guJsG9K_2.X * landingDepthMm, fncZTohVg8O99guJsG9K_3.Y + fncZTohVg8O99guJsG9K_2.Y * landingDepthMm, 0.0);
						}
					}
				}
				else
				{
					ThreeFlightStairGeometry threeFlightStairGeometry2 = StairPresetGeometryBuilder.RCwcFMDoaBH(stairLayout_0);
					IReadOnlyList<int> readOnlyList3 = stairLayout_0.UWLTV370J76();
					C6LcWWOnZ0l(list_14, new fncZTohVg8O99guJsG9K(stairWidthMm / 2.0, 0.0, 0.0), new fncZTohVg8O99guJsG9K(0.0, 1.0, 0.0), stairWidthMm, treadMm, actualRiserMm, num, threeFlightStairGeometry2.Flight1Risers, readOnlyList3[0], 0, bool_35: false, bool_36: true, color_5, color_6);
					double num5 = (double)threeFlightStairGeometry2.Flight1Risers * actualRiserMm - KoPcOxi2fPa;
					GUYc8e0YHus(list_14, threeFlightStairGeometry2.FirstLandingBoundary, num5 - num, num5, color_5, color_6);
					if (!(KoPcOxi2fPa <= 0.0))
					{
						GUYc8e0YHus(list_14, threeFlightStairGeometry2.FirstLandingBoundary, num5, num5 + KoPcOxi2fPa, kh9cONPlJon, S6scOcigN1E);
					}
					fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_4 = new fncZTohVg8O99guJsG9K(threeFlightStairGeometry2.Flight2StartCenter.X, threeFlightStairGeometry2.Flight2StartCenter.Y, 0.0);
					C6LcWWOnZ0l(list_14, fncZTohVg8O99guJsG9K_4, new fncZTohVg8O99guJsG9K(1.0, 0.0, 0.0), stairWidthMm, treadMm, actualRiserMm, num, threeFlightStairGeometry2.Flight2Risers, readOnlyList3[1], threeFlightStairGeometry2.Flight1Risers, bool_35: true, bool_36: true, color_5, color_6);
					double num6 = (double)(threeFlightStairGeometry2.Flight1Risers + threeFlightStairGeometry2.Flight2Risers) * actualRiserMm - KoPcOxi2fPa;
					GUYc8e0YHus(list_14, threeFlightStairGeometry2.SecondLandingBoundary, num6 - num, num6, color_5, color_6);
					if (!(KoPcOxi2fPa <= 0.0))
					{
						GUYc8e0YHus(list_14, threeFlightStairGeometry2.SecondLandingBoundary, num6, num6 + KoPcOxi2fPa, kh9cONPlJon, S6scOcigN1E);
					}
					fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_5 = new fncZTohVg8O99guJsG9K(threeFlightStairGeometry2.Flight3StartCenter.X, threeFlightStairGeometry2.Flight3StartCenter.Y, 0.0);
					C6LcWWOnZ0l(list_14, fncZTohVg8O99guJsG9K_5, new fncZTohVg8O99guJsG9K(0.0, -1.0, 0.0), stairWidthMm, treadMm, actualRiserMm, num, threeFlightStairGeometry2.Flight3Risers, readOnlyList3[2], threeFlightStairGeometry2.Flight1Risers + threeFlightStairGeometry2.Flight2Risers, bool_35: true, bool_36: false, color_5, color_6);
				}
			}
			else
			{
				ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry2 = StairPresetGeometryBuilder.eNGcFlGicui(stairLayout_0);
				IReadOnlyList<int> readOnlyList4 = stairLayout_0.UWLTV370J76();
				C6LcWWOnZ0l(list_14, new fncZTohVg8O99guJsG9K(stairWidthMm / 2.0, 0.0, 0.0), new fncZTohVg8O99guJsG9K(0.0, 1.0, 0.0), stairWidthMm, treadMm, actualRiserMm, num, threeFlightWinderStairGeometry2.Flight1Risers, readOnlyList4[0], 0, bool_35: false, bool_36: true, color_5, color_6);
				Bo4cW5Y39GR(list_14, threeFlightWinderStairGeometry2.FirstWinderSteps, num, color_5, color_6);
				int num7 = threeFlightWinderStairGeometry2.Flight1Risers + threeFlightWinderStairGeometry2.FirstWinderRisers - 1;
				fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_6 = new fncZTohVg8O99guJsG9K(threeFlightWinderStairGeometry2.Flight2StartCenter.X, threeFlightWinderStairGeometry2.Flight2StartCenter.Y, 0.0);
				C6LcWWOnZ0l(list_14, fncZTohVg8O99guJsG9K_6, new fncZTohVg8O99guJsG9K(1.0, 0.0, 0.0), stairWidthMm, treadMm, actualRiserMm, num, threeFlightWinderStairGeometry2.Flight2Risers, readOnlyList4[1], num7, bool_35: true, bool_36: true, color_5, color_6);
				Bo4cW5Y39GR(list_14, threeFlightWinderStairGeometry2.SecondWinderSteps, num, color_5, color_6);
				int int_ = num7 + threeFlightWinderStairGeometry2.Flight2Risers + threeFlightWinderStairGeometry2.SecondWinderRisers - 1;
				fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_7 = new fncZTohVg8O99guJsG9K(threeFlightWinderStairGeometry2.Flight3StartCenter.X, threeFlightWinderStairGeometry2.Flight3StartCenter.Y, 0.0);
				C6LcWWOnZ0l(list_14, fncZTohVg8O99guJsG9K_7, new fncZTohVg8O99guJsG9K(0.0, -1.0, 0.0), stairWidthMm, treadMm, actualRiserMm, num, threeFlightWinderStairGeometry2.Flight3Risers, readOnlyList4[2], int_, bool_35: true, bool_36: false, color_5, color_6);
			}
		}
		else
		{
			TwoFlightStairGeometry twoFlightStairGeometry2 = StairPresetGeometryBuilder.iU6cFeeZVkJ(stairLayout_0);
			IReadOnlyList<int> readOnlyList5 = stairLayout_0.UWLTV370J76();
			C6LcWWOnZ0l(list_14, new fncZTohVg8O99guJsG9K(stairWidthMm / 2.0, 0.0, 0.0), new fncZTohVg8O99guJsG9K(0.0, 1.0, 0.0), stairWidthMm, treadMm, actualRiserMm, num, twoFlightStairGeometry2.Flight1Risers, readOnlyList5[0], 0, bool_35: false, bool_36: true, color_5, color_6);
			Bo4cW5Y39GR(list_14, twoFlightStairGeometry2.WinderSteps, num, color_5, color_6);
			int int_2 = twoFlightStairGeometry2.Flight1Risers + stairLayout_0.WinderStepCount - 1;
			fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_8 = new fncZTohVg8O99guJsG9K(twoFlightStairGeometry2.Flight2StartCenter.X, twoFlightStairGeometry2.Flight2StartCenter.Y, 0.0);
			C6LcWWOnZ0l(list_14, fncZTohVg8O99guJsG9K_8, new fncZTohVg8O99guJsG9K(1.0, 0.0, 0.0), stairWidthMm, treadMm, actualRiserMm, num, twoFlightStairGeometry2.Flight2Risers, readOnlyList5[1], int_2, bool_35: true, bool_36: false, color_5, color_6);
		}
	}

	private static void C6LcWWOnZ0l(List<y4WFt8hVSl38KSfX1kV6> list_14, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_1, double double_19, double double_20, double double_21, double double_22, int int_11, int int_12, int int_13, bool bool_35, bool bool_36, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6)
	{
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_2 = new fncZTohVg8O99guJsG9K(0.0 - fncZTohVg8O99guJsG9K_1.Y, fncZTohVg8O99guJsG9K_1.X, 0.0);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_3 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_0.X + fncZTohVg8O99guJsG9K_2.X * ((0.0 - double_19) / 2.0), fncZTohVg8O99guJsG9K_0.Y + fncZTohVg8O99guJsG9K_2.Y * ((0.0 - double_19) / 2.0), 0.0);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K2 = JySc8mUOcW7(fncZTohVg8O99guJsG9K_2, double_19);
		double num = (double)int_13 * double_21 - KoPcOxi2fPa;
		double num2 = num + (double)int_11 * double_21;
		double num3 = num + (double)int_12 * double_21;
		List<fncZTohVg8O99guJsG9K> list = new List<fncZTohVg8O99guJsG9K>();
		fncZTohVg8O99guJsG9K item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X, fncZTohVg8O99guJsG9K_3.Y, num);
		list.Add(item);
		for (int i = 0; i < int_12; i++)
		{
			item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X + fncZTohVg8O99guJsG9K_1.X * ((double)i * double_20), fncZTohVg8O99guJsG9K_3.Y + fncZTohVg8O99guJsG9K_1.Y * ((double)i * double_20), num + (double)(i + 1) * double_21);
			list.Add(item);
			item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X + fncZTohVg8O99guJsG9K_1.X * ((double)(i + 1) * double_20), fncZTohVg8O99guJsG9K_3.Y + fncZTohVg8O99guJsG9K_1.Y * ((double)(i + 1) * double_20), num + (double)(i + 1) * double_21);
			list.Add(item);
		}
		if (int_11 <= int_12)
		{
			item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X + fncZTohVg8O99guJsG9K_1.X * ((double)int_12 * double_20), fncZTohVg8O99guJsG9K_3.Y + fncZTohVg8O99guJsG9K_1.Y * ((double)int_12 * double_20), num3 - double_22);
			list.Add(item);
		}
		else
		{
			item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X + fncZTohVg8O99guJsG9K_1.X * ((double)int_12 * double_20), fncZTohVg8O99guJsG9K_3.Y + fncZTohVg8O99guJsG9K_1.Y * ((double)int_12 * double_20), num2);
			list.Add(item);
			if (!bool_36)
			{
				item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X + fncZTohVg8O99guJsG9K_1.X * ((double)int_12 * double_20 + double_22), fncZTohVg8O99guJsG9K_3.Y + fncZTohVg8O99guJsG9K_1.Y * ((double)int_12 * double_20 + double_22), num2 - double_22);
				list.Add(item);
			}
			else
			{
				item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X + fncZTohVg8O99guJsG9K_1.X * ((double)int_12 * double_20 + double_22), fncZTohVg8O99guJsG9K_3.Y + fncZTohVg8O99guJsG9K_1.Y * ((double)int_12 * double_20 + double_22), num2);
				list.Add(item);
				item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X + fncZTohVg8O99guJsG9K_1.X * ((double)int_12 * double_20 + double_22), fncZTohVg8O99guJsG9K_3.Y + fncZTohVg8O99guJsG9K_1.Y * ((double)int_12 * double_20 + double_22), num2 - double_22);
				list.Add(item);
			}
			item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X + fncZTohVg8O99guJsG9K_1.X * ((double)int_12 * double_20 + double_22), fncZTohVg8O99guJsG9K_3.Y + fncZTohVg8O99guJsG9K_1.Y * ((double)int_12 * double_20 + double_22), num3 - double_22);
			list.Add(item);
		}
		for (int num4 = int_12 - 1; num4 >= 1; num4--)
		{
			item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X + fncZTohVg8O99guJsG9K_1.X * ((double)num4 * double_20 + double_22), fncZTohVg8O99guJsG9K_3.Y + fncZTohVg8O99guJsG9K_1.Y * ((double)num4 * double_20 + double_22), num + (double)(num4 + 1) * double_21 - double_22);
			list.Add(item);
			item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X + fncZTohVg8O99guJsG9K_1.X * ((double)num4 * double_20 + double_22), fncZTohVg8O99guJsG9K_3.Y + fncZTohVg8O99guJsG9K_1.Y * ((double)num4 * double_20 + double_22), num + (double)num4 * double_21 - double_22);
			list.Add(item);
		}
		item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X + fncZTohVg8O99guJsG9K_1.X * double_22, fncZTohVg8O99guJsG9K_3.Y + fncZTohVg8O99guJsG9K_1.Y * double_22, num + double_21 - double_22);
		list.Add(item);
		item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X + fncZTohVg8O99guJsG9K_1.X * double_22, fncZTohVg8O99guJsG9K_3.Y + fncZTohVg8O99guJsG9K_1.Y * double_22, num - double_22);
		list.Add(item);
		item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X, fncZTohVg8O99guJsG9K_3.Y, num - double_22);
		list.Add(item);
		heWcWFOh8wf(list_14, list, fncZTohVg8O99guJsG9K2, color_5, color_6);
		if (!(KoPcOxi2fPa <= 0.0) || !(VJtcOmFnnKt <= 0.0))
		{
			fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_4 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_3, fncZTohVg8O99guJsG9K2);
			double double_23 = (double)int_13 * double_21;
			for (int j = 1; j <= int_12; j++)
			{
				dZecW8UOLvO(list_14, fncZTohVg8O99guJsG9K_3, fncZTohVg8O99guJsG9K_4, fncZTohVg8O99guJsG9K_1, j, double_20, double_21, num, double_23);
			}
		}
	}

	private static void dZecW8UOLvO(List<y4WFt8hVSl38KSfX1kV6> list_14, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_1, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_2, int int_11, double double_19, double double_20, double double_21, double double_22)
	{
		if (!(VJtcOmFnnKt <= 0.0))
		{
			double double_23 = double_21 + (double)(int_11 - 1) * double_20;
			double double_24 = double_21 + (double)int_11 * double_20;
			VSJcWau7hvE(list_14, fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K_1, fncZTohVg8O99guJsG9K_2, (double)(int_11 - 1) * double_19 - VJtcOmFnnKt, (double)(int_11 - 1) * double_19, double_23, double_24, tFncOTPTUUU, NyMcO3b3kdw);
		}
		if (KoPcOxi2fPa > 0.0)
		{
			double double_25 = double_21 + (double)int_11 * double_20;
			double double_26 = double_22 + (double)int_11 * double_20;
			VSJcWau7hvE(list_14, fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K_1, fncZTohVg8O99guJsG9K_2, (double)(int_11 - 1) * double_19 - VIDcOj0eLR8, (double)int_11 * double_19, double_25, double_26, kh9cONPlJon, S6scOcigN1E);
		}
	}

	private static void Bo4cW5Y39GR(List<y4WFt8hVSl38KSfX1kV6> list_14, IReadOnlyList<StairStepGeometry> ireadOnlyList_0, double double_19, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6)
	{
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
		{
			return;
		}
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			StairStepGeometry stairStepGeometry = ireadOnlyList_0[i];
			double topElevationMm = stairStepGeometry.TopElevationMm;
			double num = topElevationMm - KoPcOxi2fPa;
			double element = num - double_19;
			List<StairPlanPoint> list = new List<StairPlanPoint>(stairStepGeometry.PlanPolygon.Count);
			foreach (StairPoint3 item in stairStepGeometry.PlanPolygon)
			{
				list.Add(new StairPlanPoint(item.X, item.Y));
			}
			List<double> list2 = Enumerable.Repeat(num, list.Count).ToList();
			List<double> ireadOnlyList_1 = Enumerable.Repeat(element, list.Count).ToList();
			NUCc8CI4sEd(list_14, list, ireadOnlyList_1, list2, color_5, color_6, bool_35: true);
			if (!(KoPcOxi2fPa <= 0.0))
			{
				List<double> ireadOnlyList_2 = Enumerable.Repeat(topElevationMm, list.Count).ToList();
				NUCc8CI4sEd(list_14, list, list2, ireadOnlyList_2, kh9cONPlJon, S6scOcigN1E, bool_35: true);
			}
			if (i <= 0 || list.Count < 2)
			{
				continue;
			}
			double num2 = ireadOnlyList_0[i - 1].TopElevationMm - KoPcOxi2fPa;
			double num3 = num2 - double_19;
			if (!(num - num3 <= 1.0))
			{
				StairPlanPoint stairPlanPoint = list[0];
				StairPlanPoint stairPlanPoint2 = list[1];
				double num4 = stairPlanPoint2.X - stairPlanPoint.X;
				double num5 = stairPlanPoint2.Y - stairPlanPoint.Y;
				double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
				if (num6 > 10.0)
				{
					double num7 = (0.0 - num5) / num6;
					double num8 = num4 / num6;
					List<StairPlanPoint> ireadOnlyList_3 = new List<StairPlanPoint>
					{
						stairPlanPoint,
						stairPlanPoint2,
						new StairPlanPoint(stairPlanPoint2.X + num7 * double_19, stairPlanPoint2.Y + num8 * double_19),
						new StairPlanPoint(stairPlanPoint.X + num7 * double_19, stairPlanPoint.Y + num8 * double_19)
					};
					List<double> ireadOnlyList_4 = Enumerable.Repeat(num, 4).ToList();
					List<double> ireadOnlyList_5 = Enumerable.Repeat(num3, 4).ToList();
					NUCc8CI4sEd(list_14, ireadOnlyList_3, ireadOnlyList_5, ireadOnlyList_4, color_5, color_6, bool_35: true);
				}
			}
			if (VJtcOmFnnKt > 0.0)
			{
				StairPlanPoint stairPlanPoint3 = list[0];
				StairPlanPoint stairPlanPoint4 = list[1];
				double num9 = stairPlanPoint4.X - stairPlanPoint3.X;
				double num10 = stairPlanPoint4.Y - stairPlanPoint3.Y;
				double num11 = Math.Sqrt(num9 * num9 + num10 * num10);
				if (num11 > 10.0)
				{
					double num12 = (0.0 - num10) / num11;
					double num13 = num9 / num11;
					double vJtcOmFnnKt = VJtcOmFnnKt;
					List<StairPlanPoint> ireadOnlyList_6 = new List<StairPlanPoint>
					{
						stairPlanPoint3,
						stairPlanPoint4,
						new StairPlanPoint(stairPlanPoint4.X - num12 * vJtcOmFnnKt, stairPlanPoint4.Y - num13 * vJtcOmFnnKt),
						new StairPlanPoint(stairPlanPoint3.X - num12 * vJtcOmFnnKt, stairPlanPoint3.Y - num13 * vJtcOmFnnKt)
					};
					List<double> ireadOnlyList_7 = Enumerable.Repeat(num, 4).ToList();
					List<double> ireadOnlyList_8 = Enumerable.Repeat(num2, 4).ToList();
					NUCc8CI4sEd(list_14, ireadOnlyList_6, ireadOnlyList_8, ireadOnlyList_7, tFncOTPTUUU, NyMcO3b3kdw, bool_35: true);
				}
			}
		}
	}

	private static void tgTcWulH73j(List<y4WFt8hVSl38KSfX1kV6> list_14, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_1, double double_19, double double_20, double double_21, double double_22, StairPreset stairPreset_0, double double_23, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6)
	{
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_2 = new fncZTohVg8O99guJsG9K(0.0 - fncZTohVg8O99guJsG9K_1.Y, fncZTohVg8O99guJsG9K_1.X, 0.0);
		double num;
		if (stairPreset_0 == StairPreset.UShape)
		{
			num = 2.0 * double_19 + double_23;
		}
		else
		{
			num = ((stairPreset_0 != StairPreset.LShape) ? double_19 : Math.Max(double_19, double_20));
		}
		double num2 = ((stairPreset_0 != StairPreset.LShape) ? double_20 : Math.Max(double_19, double_20));
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_3 = fncZTohVg8O99guJsG9K_0;
		if (stairPreset_0 == StairPreset.UShape)
		{
			fncZTohVg8O99guJsG9K_3 = new fncZTohVg8O99guJsG9K((2.0 * double_19 + double_23) / 2.0, fncZTohVg8O99guJsG9K_0.Y, 0.0);
		}
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_4 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_3, JySc8mUOcW7(fncZTohVg8O99guJsG9K_2, (0.0 - num) / 2.0));
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K2 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_3, JySc8mUOcW7(fncZTohVg8O99guJsG9K_2, num / 2.0));
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K3 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_4, JySc8mUOcW7(fncZTohVg8O99guJsG9K_1, num2));
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K4 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K2, JySc8mUOcW7(fncZTohVg8O99guJsG9K_1, num2));
		double num3 = double_21 - KoPcOxi2fPa;
		double double_24 = num3 - double_22;
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_5 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_4.X, fncZTohVg8O99guJsG9K_4.Y, num3);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_6 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K2.X, fncZTohVg8O99guJsG9K2.Y, num3);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_7 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K4.X, fncZTohVg8O99guJsG9K4.Y, num3);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_8 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K3.X, fncZTohVg8O99guJsG9K3.Y, num3);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_9 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_4.X, fncZTohVg8O99guJsG9K_4.Y, double_24);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_10 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K2.X, fncZTohVg8O99guJsG9K2.Y, double_24);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_11 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K4.X, fncZTohVg8O99guJsG9K4.Y, double_24);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_12 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K3.X, fncZTohVg8O99guJsG9K3.Y, double_24);
		uJbcWYgaTwS(list_14, fncZTohVg8O99guJsG9K_5, fncZTohVg8O99guJsG9K_6, fncZTohVg8O99guJsG9K_7, fncZTohVg8O99guJsG9K_8, fncZTohVg8O99guJsG9K_9, fncZTohVg8O99guJsG9K_10, fncZTohVg8O99guJsG9K_11, fncZTohVg8O99guJsG9K_12, color_5, color_6);
		if (KoPcOxi2fPa > 0.0)
		{
			VSJcWau7hvE(list_14, fncZTohVg8O99guJsG9K_4, fncZTohVg8O99guJsG9K2, fncZTohVg8O99guJsG9K_1, 0.0, num2, double_21 - KoPcOxi2fPa, double_21, kh9cONPlJon, S6scOcigN1E);
		}
	}

	private static void G0ScW1YcZ44(List<y4WFt8hVSl38KSfX1kV6> list_14, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_1, double double_19, double double_20, double double_21, double double_22, double double_23, int int_11, int int_12, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6, System.Windows.Media.Color color_7, System.Windows.Media.Color color_8, System.Windows.Media.Color color_9, System.Windows.Media.Color color_10, bool bool_35 = true, bool bool_36 = false, bool bool_37 = false)
	{
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_2 = new fncZTohVg8O99guJsG9K(0.0 - fncZTohVg8O99guJsG9K_1.Y, fncZTohVg8O99guJsG9K_1.X, 0.0);
		int num = ((!bool_37) ? int_11 : Math.Max(1, int_11 - 1));
		double num2 = (double)int_12 * double_21;
		double num3 = num2 - KoPcOxi2fPa;
		double num4 = num3 + (double)int_11 * double_21;
		double num5 = num3 + (double)num * double_21;
		double num6 = Math.Sqrt(1.0 + Math.Pow(double_21 / double_20, 2.0));
		double num7 = double_22 * num6;
		double num8 = double_23 * num6;
		double num9 = double_21 / double_20;
		double num10 = ((num9 <= 1E-09) ? 0.0 : Math.Max(0.0, (num8 - double_23) / num9));
		double num11 = ((num9 <= 1E-09) ? 0.0 : Math.Max(0.0, (num8 + num7 - double_23 - double_22) / num9));
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_3 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_0, JySc8mUOcW7(fncZTohVg8O99guJsG9K_2, (0.0 - double_19) / 2.0));
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K2 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_0, JySc8mUOcW7(fncZTohVg8O99guJsG9K_2, double_19 / 2.0));
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_4 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_3, JySc8mUOcW7(fncZTohVg8O99guJsG9K_1, (double)num * double_20));
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K3 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K2, JySc8mUOcW7(fncZTohVg8O99guJsG9K_1, (double)num * double_20));
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K4 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X, fncZTohVg8O99guJsG9K_3.Y, num3 - num8);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_5 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K2.X, fncZTohVg8O99guJsG9K2.Y, num3 - num8);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_6 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K3.X, fncZTohVg8O99guJsG9K3.Y, num5 - num8);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K5 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_4.X, fncZTohVg8O99guJsG9K_4.Y, num5 - num8);
		fncZTohVg8O99guJsG9K item = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K4.X, fncZTohVg8O99guJsG9K4.Y, fncZTohVg8O99guJsG9K4.Z - num7);
		fncZTohVg8O99guJsG9K item2 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K5.X, fncZTohVg8O99guJsG9K5.Y, fncZTohVg8O99guJsG9K5.Z - num7);
		if (bool_35)
		{
			List<fncZTohVg8O99guJsG9K> list = new List<fncZTohVg8O99guJsG9K>();
			if (!bool_36)
			{
				list.Add(fncZTohVg8O99guJsG9K4);
			}
			else
			{
				list.Add(new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X, fncZTohVg8O99guJsG9K_3.Y, num3 - double_23));
				if (num10 > 0.01)
				{
					fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K6 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_3, JySc8mUOcW7(fncZTohVg8O99guJsG9K_1, num10));
					list.Add(new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K6.X, fncZTohVg8O99guJsG9K6.Y, num3 - double_23));
				}
			}
			if (!bool_37)
			{
				list.Add(fncZTohVg8O99guJsG9K5);
				list.Add(item2);
			}
			else
			{
				list.Add(fncZTohVg8O99guJsG9K5);
				double num12 = num4 - double_23 - double_22;
				double double_24 = Math.Max(1.0, (num12 - item2.Z) / num9);
				fncZTohVg8O99guJsG9K item3 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_4.X, fncZTohVg8O99guJsG9K_4.Y, num4 - double_23);
				fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K7 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_4, JySc8mUOcW7(fncZTohVg8O99guJsG9K_1, double_24));
				fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K8 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_4, JySc8mUOcW7(fncZTohVg8O99guJsG9K_1, double_24));
				list.Add(item3);
				list.Add(new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K7.X, fncZTohVg8O99guJsG9K7.Y, num4 - double_23));
				list.Add(new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K8.X, fncZTohVg8O99guJsG9K8.Y, num12));
			}
			if (!bool_36)
			{
				list.Add(item);
			}
			else
			{
				if (!(num11 <= 0.01))
				{
					fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K9 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_3, JySc8mUOcW7(fncZTohVg8O99guJsG9K_1, num11));
					list.Add(new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K9.X, fncZTohVg8O99guJsG9K9.Y, num3 - double_23 - double_22));
				}
				list.Add(new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X, fncZTohVg8O99guJsG9K_3.Y, num3 - double_23 - double_22));
			}
			heWcWFOh8wf(list_14, list, JySc8mUOcW7(fncZTohVg8O99guJsG9K_2, double_19), color_5, color_6);
		}
		if (!(double_23 <= 0.0))
		{
			fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_7 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_3.X, fncZTohVg8O99guJsG9K_3.Y, num3);
			fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_8 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K2.X, fncZTohVg8O99guJsG9K2.Y, num3);
			fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_9 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K3.X, fncZTohVg8O99guJsG9K3.Y, num5);
			fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_10 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_4.X, fncZTohVg8O99guJsG9K_4.Y, num5);
			uJbcWYgaTwS(list_14, fncZTohVg8O99guJsG9K_7, fncZTohVg8O99guJsG9K_8, fncZTohVg8O99guJsG9K_9, fncZTohVg8O99guJsG9K_10, fncZTohVg8O99guJsG9K4, fncZTohVg8O99guJsG9K_5, fncZTohVg8O99guJsG9K_6, fncZTohVg8O99guJsG9K5, color_7, color_8);
		}
		for (int i = 1; i <= num; i++)
		{
			double double_25 = (double)(i - 1) * double_20 + VJtcOmFnnKt;
			double double_26 = num3 + (double)(i - 1) * double_21 + VJtcOmFnnKt * num9;
			double double_27 = num3 + (double)i * double_21;
			fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K10 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_3, JySc8mUOcW7(fncZTohVg8O99guJsG9K_1, double_25));
			fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K11 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_3, JySc8mUOcW7(fncZTohVg8O99guJsG9K_1, (double)i * double_20));
			fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K12 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K2, JySc8mUOcW7(fncZTohVg8O99guJsG9K_1, double_25));
			fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K13 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K2, JySc8mUOcW7(fncZTohVg8O99guJsG9K_1, (double)i * double_20));
			xadcWgnHDJp(list_14, fncZTohVg8O99guJsG9K_3, fncZTohVg8O99guJsG9K2, fncZTohVg8O99guJsG9K_1, i, double_20, double_21, num3, num2);
			fncZTohVg8O99guJsG9K item4 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K10.X, fncZTohVg8O99guJsG9K10.Y, double_26);
			fncZTohVg8O99guJsG9K item5 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K10.X, fncZTohVg8O99guJsG9K10.Y, double_27);
			fncZTohVg8O99guJsG9K item6 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K11.X, fncZTohVg8O99guJsG9K11.Y, double_27);
			fncZTohVg8O99guJsG9K item7 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K12.X, fncZTohVg8O99guJsG9K12.Y, double_26);
			fncZTohVg8O99guJsG9K item8 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K12.X, fncZTohVg8O99guJsG9K12.Y, double_27);
			fncZTohVg8O99guJsG9K item9 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K13.X, fncZTohVg8O99guJsG9K13.Y, double_27);
			list_14.Add(new y4WFt8hVSl38KSfX1kV6
			{
				Vertices = new List<fncZTohVg8O99guJsG9K> { item5, item8, item9, item6 },
				BaseColor = color_9,
				StrokeColor = color_10
			});
			list_14.Add(new y4WFt8hVSl38KSfX1kV6
			{
				Vertices = new List<fncZTohVg8O99guJsG9K> { item4, item7, item8, item5 },
				BaseColor = color_9,
				StrokeColor = color_10
			});
			list_14.Add(new y4WFt8hVSl38KSfX1kV6
			{
				Vertices = new List<fncZTohVg8O99guJsG9K> { item4, item5, item6 },
				BaseColor = color_9,
				StrokeColor = color_10
			});
			list_14.Add(new y4WFt8hVSl38KSfX1kV6
			{
				Vertices = new List<fncZTohVg8O99guJsG9K> { item7, item8, item9 },
				BaseColor = color_9,
				StrokeColor = color_10
			});
			list_14.Add(new y4WFt8hVSl38KSfX1kV6
			{
				Vertices = new List<fncZTohVg8O99guJsG9K> { item4, item7, item9, item6 },
				BaseColor = color_9,
				StrokeColor = color_10
			});
		}
	}

	private static void zuocW7ZvPAC(List<y4WFt8hVSl38KSfX1kV6> list_14, StairLayout stairLayout_0)
	{
		if (stairLayout_0.LandingBeams == null)
		{
			return;
		}
		System.Windows.Media.Color color_ = System.Windows.Media.Color.FromRgb(byte.MaxValue, 196, 40);
		System.Windows.Media.Color color_2 = System.Windows.Media.Color.FromRgb(150, 110, 10);
		foreach (StairLandingBeam landingBeam in stairLayout_0.LandingBeams)
		{
			if (!landingBeam.IsValid)
			{
				continue;
			}
			List<StairPlanPoint> list = landingBeam.BuildTopPolyline();
			List<StairPlanPoint> list2 = landingBeam.BuildBottomPolyline();
			double double_ = (landingBeam.End.X - landingBeam.Start.X) / landingBeam.LengthMm;
			double double_2 = (landingBeam.End.Y - landingBeam.Start.Y) / landingBeam.LengthMm;
			List<double> list3 = (from value in (from value in list.Select((StairPlanPoint point) => point.X).Concat(list2.Select((StairPlanPoint point) => point.X))
					select Math.Round(value, 3)).Distinct()
				orderby value
				select value).ToList();
			for (int num = 0; num + 1 < list3.Count; num++)
			{
				double num2 = list3[num];
				double num3 = list3[num + 1];
				if (num3 - num2 >= 1.0)
				{
					double num4 = Math.Min(0.01, (num3 - num2) / 100.0);
					double item = StairLandingBeam.EvaluateProfile(list, num2 + num4);
					double item2 = StairLandingBeam.EvaluateProfile(list, num3 - num4);
					double item3 = StairLandingBeam.EvaluateProfile(list2, num2 + num4);
					double item4 = StairLandingBeam.EvaluateProfile(list2, num3 - num4);
					List<StairPlanPoint> ireadOnlyList_ = new List<StairPlanPoint>
					{
						tKxcWODCDWw(landingBeam, double_, double_2, num2, 0.0),
						tKxcWODCDWw(landingBeam, double_, double_2, num3, 0.0),
						tKxcWODCDWw(landingBeam, double_, double_2, num3, landingBeam.WidthMm),
						tKxcWODCDWw(landingBeam, double_, double_2, num2, landingBeam.WidthMm)
					};
					NUCc8CI4sEd(list_14, ireadOnlyList_, new List<double> { item3, item4, item4, item3 }, new List<double> { item, item2, item2, item }, color_, color_2, bool_35: true);
				}
			}
		}
	}

	private static StairPlanPoint tKxcWODCDWw(StairLandingBeam stairLandingBeam_0, double double_19, double double_20, double double_21, double double_22)
	{
		return new StairPlanPoint(stairLandingBeam_0.Start.X + double_19 * double_21 + stairLandingBeam_0.OutwardX * double_22, stairLandingBeam_0.Start.Y + double_20 * double_21 + stairLandingBeam_0.OutwardY * double_22);
	}

	private static void M6TcWqS0Ff2(StairLayout stairLayout_0)
	{
		KoPcOxi2fPa = Math.Max(0.0, stairLayout_0.TreadFinishMm);
		VJtcOmFnnKt = Math.Max(0.0, stairLayout_0.RiserFinishMm);
		VIDcOj0eLR8 = Math.Max(0.0, stairLayout_0.NosingLengthMm);
	}

	private static void xadcWgnHDJp(List<y4WFt8hVSl38KSfX1kV6> list_14, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_1, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_2, int int_11, double double_19, double double_20, double double_21, double double_22)
	{
		if (!(VJtcOmFnnKt <= 0.0))
		{
			double double_23 = double_21 + (double)(int_11 - 1) * double_20;
			double double_24 = double_21 + (double)int_11 * double_20;
			VSJcWau7hvE(list_14, fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K_1, fncZTohVg8O99guJsG9K_2, (double)(int_11 - 1) * double_19, (double)(int_11 - 1) * double_19 + VJtcOmFnnKt, double_23, double_24, tFncOTPTUUU, NyMcO3b3kdw);
		}
		if (KoPcOxi2fPa > 0.0)
		{
			double double_25 = double_21 + (double)int_11 * double_20;
			double double_26 = double_22 + (double)int_11 * double_20;
			VSJcWau7hvE(list_14, fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K_1, fncZTohVg8O99guJsG9K_2, (double)(int_11 - 1) * double_19 - VIDcOj0eLR8, (double)int_11 * double_19, double_25, double_26, kh9cONPlJon, S6scOcigN1E);
		}
	}

	private static void VSJcWau7hvE(List<y4WFt8hVSl38KSfX1kV6> list_14, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_1, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_2, double double_19, double double_20, double double_21, double double_22, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6)
	{
		if (double_22 - double_21 > 0.01 && double_20 - double_19 > 0.01)
		{
			fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K2 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_0, JySc8mUOcW7(fncZTohVg8O99guJsG9K_2, double_19));
			fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K3 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_0, JySc8mUOcW7(fncZTohVg8O99guJsG9K_2, double_20));
			fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K4 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_1, JySc8mUOcW7(fncZTohVg8O99guJsG9K_2, double_19));
			fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K5 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_1, JySc8mUOcW7(fncZTohVg8O99guJsG9K_2, double_20));
			uJbcWYgaTwS(list_14, new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K2.X, fncZTohVg8O99guJsG9K2.Y, double_22), new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K4.X, fncZTohVg8O99guJsG9K4.Y, double_22), new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K5.X, fncZTohVg8O99guJsG9K5.Y, double_22), new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K3.X, fncZTohVg8O99guJsG9K3.Y, double_22), new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K2.X, fncZTohVg8O99guJsG9K2.Y, double_21), new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K4.X, fncZTohVg8O99guJsG9K4.Y, double_21), new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K5.X, fncZTohVg8O99guJsG9K5.Y, double_21), new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K3.X, fncZTohVg8O99guJsG9K3.Y, double_21), color_5, color_6);
		}
	}

	private static void PcwcWK9vHc8(List<y4WFt8hVSl38KSfX1kV6> list_14, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_1, double double_19, double double_20, double double_21, double double_22, double double_23, StairPreset stairPreset_0, double double_24, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6, System.Windows.Media.Color color_7, System.Windows.Media.Color color_8, bool bool_35 = true)
	{
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_2 = new fncZTohVg8O99guJsG9K(0.0 - fncZTohVg8O99guJsG9K_1.Y, fncZTohVg8O99guJsG9K_1.X, 0.0);
		double num;
		if (stairPreset_0 == StairPreset.UShape)
		{
			num = 2.0 * double_19 + double_24;
		}
		else
		{
			num = ((stairPreset_0 != StairPreset.LShape) ? double_19 : Math.Max(double_19, double_20));
		}
		double num2 = ((stairPreset_0 != StairPreset.LShape) ? double_20 : Math.Max(double_19, double_20));
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_3 = fncZTohVg8O99guJsG9K_0;
		if (stairPreset_0 == StairPreset.UShape)
		{
			fncZTohVg8O99guJsG9K_3 = new fncZTohVg8O99guJsG9K((2.0 * double_19 + double_24) / 2.0, fncZTohVg8O99guJsG9K_0.Y, 0.0);
		}
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_4 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_3, JySc8mUOcW7(fncZTohVg8O99guJsG9K_2, (0.0 - num) / 2.0));
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K2 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_3, JySc8mUOcW7(fncZTohVg8O99guJsG9K_2, num / 2.0));
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K3 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K_4, JySc8mUOcW7(fncZTohVg8O99guJsG9K_1, num2));
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K4 = pt6c8xZwBb2(fncZTohVg8O99guJsG9K2, JySc8mUOcW7(fncZTohVg8O99guJsG9K_1, num2));
		if (!(KoPcOxi2fPa <= 0.0))
		{
			VSJcWau7hvE(list_14, fncZTohVg8O99guJsG9K_4, fncZTohVg8O99guJsG9K2, fncZTohVg8O99guJsG9K_1, 0.0, num2, double_21 - KoPcOxi2fPa, double_21, kh9cONPlJon, S6scOcigN1E);
		}
		double_21 -= KoPcOxi2fPa;
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_5 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_4.X, fncZTohVg8O99guJsG9K_4.Y, double_21);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_6 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K2.X, fncZTohVg8O99guJsG9K2.Y, double_21);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_7 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K4.X, fncZTohVg8O99guJsG9K4.Y, double_21);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_8 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K3.X, fncZTohVg8O99guJsG9K3.Y, double_21);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K5 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_4.X, fncZTohVg8O99guJsG9K_4.Y, double_21 - double_23);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K6 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K2.X, fncZTohVg8O99guJsG9K2.Y, double_21 - double_23);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K7 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K4.X, fncZTohVg8O99guJsG9K4.Y, double_21 - double_23);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K8 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K3.X, fncZTohVg8O99guJsG9K3.Y, double_21 - double_23);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_9 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_4.X, fncZTohVg8O99guJsG9K_4.Y, double_21 - double_23 - double_22);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_10 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K2.X, fncZTohVg8O99guJsG9K2.Y, double_21 - double_23 - double_22);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_11 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K4.X, fncZTohVg8O99guJsG9K4.Y, double_21 - double_23 - double_22);
		fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_12 = new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K3.X, fncZTohVg8O99guJsG9K3.Y, double_21 - double_23 - double_22);
		if (!(double_23 <= 0.0))
		{
			uJbcWYgaTwS(list_14, fncZTohVg8O99guJsG9K_5, fncZTohVg8O99guJsG9K_6, fncZTohVg8O99guJsG9K_7, fncZTohVg8O99guJsG9K_8, fncZTohVg8O99guJsG9K5, fncZTohVg8O99guJsG9K6, fncZTohVg8O99guJsG9K7, fncZTohVg8O99guJsG9K8, color_7, color_8);
		}
		if (bool_35)
		{
			uJbcWYgaTwS(list_14, fncZTohVg8O99guJsG9K5, fncZTohVg8O99guJsG9K6, fncZTohVg8O99guJsG9K7, fncZTohVg8O99guJsG9K8, fncZTohVg8O99guJsG9K_9, fncZTohVg8O99guJsG9K_10, fncZTohVg8O99guJsG9K_11, fncZTohVg8O99guJsG9K_12, color_5, color_6);
		}
	}

	private static void i4QcWEYpR2h(List<y4WFt8hVSl38KSfX1kV6> list_14, TwoFlightStairGeometry twoFlightStairGeometry_0, StairLayout stairLayout_0, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6)
	{
		double actualRiserMm = stairLayout_0.ActualRiserMm;
		double num = Math.Sqrt(1.0 + Math.Pow(actualRiserMm / stairLayout_0.TreadMm, 2.0));
		double num2 = stairLayout_0.WaistThicknessMm * num;
		double num3 = stairLayout_0.MortarThicknessMm * num;
		int num4 = stairLayout_0.UWLTV370J76()[0];
		double num5 = actualRiserMm / stairLayout_0.TreadMm;
		double num6 = (double)num4 * actualRiserMm - KoPcOxi2fPa;
		double num7 = (double)twoFlightStairGeometry_0.Flight1Risers * actualRiserMm - KoPcOxi2fPa;
		double flight1LengthMm = twoFlightStairGeometry_0.Flight1LengthMm;
		double num8 = num6 - num3 - num2;
		double num9 = num7 - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm;
		double num10 = Math.Max(1.0, (num9 - num8) / num5);
		List<fncZTohVg8O99guJsG9K> ireadOnlyList_ = new List<fncZTohVg8O99guJsG9K>
		{
			new fncZTohVg8O99guJsG9K(0.0, 0.0, 0.0 - num3),
			new fncZTohVg8O99guJsG9K(0.0, flight1LengthMm, num6 - num3),
			new fncZTohVg8O99guJsG9K(0.0, flight1LengthMm, num7 - stairLayout_0.MortarThicknessMm),
			new fncZTohVg8O99guJsG9K(0.0, flight1LengthMm + stairLayout_0.StairWidthMm, num7 - stairLayout_0.MortarThicknessMm),
			new fncZTohVg8O99guJsG9K(0.0, flight1LengthMm + stairLayout_0.StairWidthMm, num7 - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm),
			new fncZTohVg8O99guJsG9K(0.0, flight1LengthMm + num10, num9),
			new fncZTohVg8O99guJsG9K(0.0, 0.0, 0.0 - num3 - num2)
		};
		heWcWFOh8wf(list_14, ireadOnlyList_, new fncZTohVg8O99guJsG9K(stairLayout_0.StairWidthMm, 0.0, 0.0), color_5, color_6);
	}

	private static void apjcW4YZ9I1(List<y4WFt8hVSl38KSfX1kV6> list_14, TwoFlightStairGeometry twoFlightStairGeometry_0, StairLayout stairLayout_0, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6)
	{
		double actualRiserMm = stairLayout_0.ActualRiserMm;
		double num = actualRiserMm / stairLayout_0.TreadMm;
		double num2 = Math.Sqrt(1.0 + num * num);
		double num3 = stairLayout_0.WaistThicknessMm * num2;
		double num4 = stairLayout_0.MortarThicknessMm * num2;
		double x = twoFlightStairGeometry_0.Flight2StartCenter.X;
		double flight1LengthMm = twoFlightStairGeometry_0.Flight1LengthMm;
		double num5 = (double)(twoFlightStairGeometry_0.Flight1Risers + stairLayout_0.WinderStepCount - 1) * actualRiserMm - KoPcOxi2fPa;
		double double_ = x + twoFlightStairGeometry_0.Flight2LengthMm;
		double num6 = num5 + (double)twoFlightStairGeometry_0.Flight2Risers * actualRiserMm;
		double double_2 = x + twoFlightStairGeometry_0.Flight2ConcreteOffsetMm;
		double double_3 = twoFlightStairGeometry_0.VerticalConnectorBottomElevationMm - KoPcOxi2fPa;
		List<fncZTohVg8O99guJsG9K> ireadOnlyList_ = new List<fncZTohVg8O99guJsG9K>
		{
			new fncZTohVg8O99guJsG9K(x, flight1LengthMm, num5 - num4),
			new fncZTohVg8O99guJsG9K(double_, flight1LengthMm, num6 - num4),
			new fncZTohVg8O99guJsG9K(double_, flight1LengthMm, num6 - num4 - num3),
			new fncZTohVg8O99guJsG9K(double_2, flight1LengthMm, num5 - num4 - num3 + twoFlightStairGeometry_0.Flight2ConcreteOffsetMm * num),
			new fncZTohVg8O99guJsG9K(double_2, flight1LengthMm, double_3),
			new fncZTohVg8O99guJsG9K(x, flight1LengthMm, double_3)
		};
		heWcWFOh8wf(list_14, ireadOnlyList_, new fncZTohVg8O99guJsG9K(0.0, stairLayout_0.StairWidthMm, 0.0), color_5, color_6);
	}

	private static void nBfcWoHvMOA(List<y4WFt8hVSl38KSfX1kV6> list_14, ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry_0, StairLayout stairLayout_0, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6)
	{
		double actualRiserMm = stairLayout_0.ActualRiserMm;
		double num = Math.Sqrt(1.0 + Math.Pow(actualRiserMm / stairLayout_0.TreadMm, 2.0));
		double num2 = stairLayout_0.WaistThicknessMm * num;
		double num3 = stairLayout_0.MortarThicknessMm * num;
		double num4 = (double)stairLayout_0.UWLTV370J76()[0] * actualRiserMm - KoPcOxi2fPa;
		double num5 = (double)threeFlightWinderStairGeometry_0.Flight1Risers * actualRiserMm - KoPcOxi2fPa;
		double flight1LengthMm = threeFlightWinderStairGeometry_0.Flight1LengthMm;
		double num6 = num4 - num3 - num2;
		double num7 = num5 - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm;
		double num8 = Math.Max(1.0, (num7 - num6) / (actualRiserMm / stairLayout_0.TreadMm));
		List<fncZTohVg8O99guJsG9K> ireadOnlyList_ = new List<fncZTohVg8O99guJsG9K>
		{
			new fncZTohVg8O99guJsG9K(0.0, 0.0, 0.0 - num3),
			new fncZTohVg8O99guJsG9K(0.0, flight1LengthMm, num4 - num3),
			new fncZTohVg8O99guJsG9K(0.0, flight1LengthMm, num5 - stairLayout_0.MortarThicknessMm),
			new fncZTohVg8O99guJsG9K(0.0, flight1LengthMm + stairLayout_0.StairWidthMm, num5 - stairLayout_0.MortarThicknessMm),
			new fncZTohVg8O99guJsG9K(0.0, flight1LengthMm + stairLayout_0.StairWidthMm, num5 - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm),
			new fncZTohVg8O99guJsG9K(0.0, flight1LengthMm + num8, num7),
			new fncZTohVg8O99guJsG9K(0.0, 0.0, 0.0 - num3 - num2)
		};
		heWcWFOh8wf(list_14, ireadOnlyList_, new fncZTohVg8O99guJsG9K(stairLayout_0.StairWidthMm, 0.0, 0.0), color_5, color_6);
	}

	private static void UGYcWktmXpO(List<y4WFt8hVSl38KSfX1kV6> list_14, ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry_0, StairLayout stairLayout_0, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6)
	{
		double actualRiserMm = stairLayout_0.ActualRiserMm;
		double num = actualRiserMm / stairLayout_0.TreadMm;
		double num2 = Math.Sqrt(1.0 + num * num);
		double num3 = stairLayout_0.WaistThicknessMm * num2;
		double num4 = stairLayout_0.MortarThicknessMm * num2;
		double num5 = (double)(threeFlightWinderStairGeometry_0.Flight1Risers + threeFlightWinderStairGeometry_0.FirstWinderRisers - 1) * actualRiserMm - KoPcOxi2fPa;
		int num6 = stairLayout_0.UWLTV370J76()[1];
		double num7 = num5 + (double)num6 * actualRiserMm;
		double num8 = num5 + (double)threeFlightWinderStairGeometry_0.Flight2Risers * actualRiserMm;
		double double_ = threeFlightWinderStairGeometry_0.FirstConnectorBottomElevationMm - KoPcOxi2fPa;
		double stairWidthMm = stairLayout_0.StairWidthMm;
		double num9 = stairWidthMm + threeFlightWinderStairGeometry_0.Flight2LengthMm;
		double double_2 = num9 + stairLayout_0.StairWidthMm;
		double num10 = threeFlightWinderStairGeometry_0.FirstConnectorBoundary[1].X - threeFlightWinderStairGeometry_0.FirstConnectorBoundary[0].X;
		double num11 = num5 - num4 - num3;
		double num12 = num7 - num4 - num3;
		double num13 = num8 - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm;
		double num14 = Math.Max(1.0, (num13 - num12) / num);
		double double_3 = num11 + num10 * num;
		double flight1LengthMm = threeFlightWinderStairGeometry_0.Flight1LengthMm;
		List<fncZTohVg8O99guJsG9K> ireadOnlyList_ = new List<fncZTohVg8O99guJsG9K>
		{
			new fncZTohVg8O99guJsG9K(stairWidthMm, flight1LengthMm, num5 - num4),
			new fncZTohVg8O99guJsG9K(num9, flight1LengthMm, num7 - num4),
			new fncZTohVg8O99guJsG9K(num9, flight1LengthMm, num8 - stairLayout_0.MortarThicknessMm),
			new fncZTohVg8O99guJsG9K(double_2, flight1LengthMm, num8 - stairLayout_0.MortarThicknessMm),
			new fncZTohVg8O99guJsG9K(double_2, flight1LengthMm, num13),
			new fncZTohVg8O99guJsG9K(num9 + num14, flight1LengthMm, num13),
			new fncZTohVg8O99guJsG9K(stairWidthMm + num10, flight1LengthMm, double_3),
			new fncZTohVg8O99guJsG9K(stairWidthMm + num10, flight1LengthMm, double_),
			new fncZTohVg8O99guJsG9K(stairWidthMm, flight1LengthMm, double_)
		};
		heWcWFOh8wf(list_14, ireadOnlyList_, new fncZTohVg8O99guJsG9K(0.0, stairLayout_0.StairWidthMm, 0.0), color_5, color_6);
	}

	private static void zwPcWAKP1GQ(List<y4WFt8hVSl38KSfX1kV6> list_14, ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry_0, StairLayout stairLayout_0, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6)
	{
		double actualRiserMm = stairLayout_0.ActualRiserMm;
		double num = actualRiserMm / stairLayout_0.TreadMm;
		double num2 = Math.Sqrt(1.0 + num * num);
		double num3 = stairLayout_0.WaistThicknessMm * num2;
		double num4 = stairLayout_0.MortarThicknessMm * num2;
		double num5 = (double)(threeFlightWinderStairGeometry_0.Flight1Risers + threeFlightWinderStairGeometry_0.FirstWinderRisers - 1 + threeFlightWinderStairGeometry_0.Flight2Risers + threeFlightWinderStairGeometry_0.SecondWinderRisers - 1) * actualRiserMm - KoPcOxi2fPa;
		double num6 = num5 + (double)threeFlightWinderStairGeometry_0.Flight3Risers * actualRiserMm;
		double flight1LengthMm = threeFlightWinderStairGeometry_0.Flight1LengthMm;
		double double_ = flight1LengthMm - threeFlightWinderStairGeometry_0.Flight3LengthMm;
		double num7 = threeFlightWinderStairGeometry_0.SecondConnectorBoundary[1].Y - threeFlightWinderStairGeometry_0.SecondConnectorBoundary[2].Y;
		double double_2 = stairLayout_0.StairWidthMm + threeFlightWinderStairGeometry_0.Flight2LengthMm;
		double double_3 = threeFlightWinderStairGeometry_0.SecondConnectorBottomElevationMm - KoPcOxi2fPa;
		List<fncZTohVg8O99guJsG9K> ireadOnlyList_ = new List<fncZTohVg8O99guJsG9K>
		{
			new fncZTohVg8O99guJsG9K(double_2, flight1LengthMm, num5 - num4),
			new fncZTohVg8O99guJsG9K(double_2, double_, num6 - num4),
			new fncZTohVg8O99guJsG9K(double_2, double_, num6 - num4 - num3),
			new fncZTohVg8O99guJsG9K(double_2, flight1LengthMm - num7, num5 - num4 - num3 + num7 * num),
			new fncZTohVg8O99guJsG9K(double_2, flight1LengthMm - num7, double_3),
			new fncZTohVg8O99guJsG9K(double_2, flight1LengthMm, double_3)
		};
		heWcWFOh8wf(list_14, ireadOnlyList_, new fncZTohVg8O99guJsG9K(stairLayout_0.StairWidthMm, 0.0, 0.0), color_5, color_6);
	}

	private static void heWcWFOh8wf(List<y4WFt8hVSl38KSfX1kV6> list_14, IReadOnlyList<fncZTohVg8O99guJsG9K> ireadOnlyList_0, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_0, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6)
	{
		List<fncZTohVg8O99guJsG9K> list = ireadOnlyList_0.Select((fncZTohVg8O99guJsG9K p) => pt6c8xZwBb2(p, fncZTohVg8O99guJsG9K_0)).ToList();
		list_14.Add(new y4WFt8hVSl38KSfX1kV6
		{
			Vertices = ireadOnlyList_0.Reverse().ToList(),
			BaseColor = color_5,
			StrokeColor = color_6
		});
		list_14.Add(new y4WFt8hVSl38KSfX1kV6
		{
			Vertices = list,
			BaseColor = color_5,
			StrokeColor = color_6
		});
		for (int num = 0; num < ireadOnlyList_0.Count; num++)
		{
			int index = (num + 1) % ireadOnlyList_0.Count;
			list_14.Add(new y4WFt8hVSl38KSfX1kV6
			{
				Vertices = new List<fncZTohVg8O99guJsG9K>
				{
					ireadOnlyList_0[num],
					ireadOnlyList_0[index],
					list[index],
					list[num]
				},
				BaseColor = color_5,
				StrokeColor = color_6
			});
		}
	}

	private static void uJbcWYgaTwS(List<y4WFt8hVSl38KSfX1kV6> list_14, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_1, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_2, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_3, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_4, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_5, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_6, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_7, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6)
	{
		list_14.Add(new y4WFt8hVSl38KSfX1kV6
		{
			Vertices = new List<fncZTohVg8O99guJsG9K> { fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K_1, fncZTohVg8O99guJsG9K_2, fncZTohVg8O99guJsG9K_3 },
			BaseColor = color_5,
			StrokeColor = color_6
		});
		list_14.Add(new y4WFt8hVSl38KSfX1kV6
		{
			Vertices = new List<fncZTohVg8O99guJsG9K> { fncZTohVg8O99guJsG9K_7, fncZTohVg8O99guJsG9K_6, fncZTohVg8O99guJsG9K_5, fncZTohVg8O99guJsG9K_4 },
			BaseColor = color_5,
			StrokeColor = color_6
		});
		list_14.Add(new y4WFt8hVSl38KSfX1kV6
		{
			Vertices = new List<fncZTohVg8O99guJsG9K> { fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K_1, fncZTohVg8O99guJsG9K_5, fncZTohVg8O99guJsG9K_4 },
			BaseColor = color_5,
			StrokeColor = color_6
		});
		list_14.Add(new y4WFt8hVSl38KSfX1kV6
		{
			Vertices = new List<fncZTohVg8O99guJsG9K> { fncZTohVg8O99guJsG9K_1, fncZTohVg8O99guJsG9K_2, fncZTohVg8O99guJsG9K_6, fncZTohVg8O99guJsG9K_5 },
			BaseColor = color_5,
			StrokeColor = color_6
		});
		list_14.Add(new y4WFt8hVSl38KSfX1kV6
		{
			Vertices = new List<fncZTohVg8O99guJsG9K> { fncZTohVg8O99guJsG9K_2, fncZTohVg8O99guJsG9K_3, fncZTohVg8O99guJsG9K_7, fncZTohVg8O99guJsG9K_6 },
			BaseColor = color_5,
			StrokeColor = color_6
		});
		list_14.Add(new y4WFt8hVSl38KSfX1kV6
		{
			Vertices = new List<fncZTohVg8O99guJsG9K> { fncZTohVg8O99guJsG9K_3, fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K_4, fncZTohVg8O99guJsG9K_7 },
			BaseColor = color_5,
			StrokeColor = color_6
		});
	}

	private static double oKocWdOqeWT(StairImportedPlan stairImportedPlan_1, int int_11, double double_19)
	{
		if ((stairImportedPlan_1.HasArcGeometry(int_11) || stairImportedPlan_1.IsCurvedInterval(int_11)) && !stairImportedPlan_1.IsWinderInterval(int_11))
		{
			return stairImportedPlan_1.GetDivisionElevationMm(int_11 + 1, double_19);
		}
		return stairImportedPlan_1.GetFlatIntervalStructureTopMm(int_11, double_19);
	}

	private static Dictionary<int, StairFlightProfile> T8ocWp3Vn4h(List<y4WFt8hVSl38KSfX1kV6> list_14, StairLayout stairLayout_0, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6, System.Windows.Media.Color color_7, System.Windows.Media.Color color_8)
	{
		StairImportedPlan importedPlan = stairLayout_0.ImportedPlan;
		double actualRiserMm = stairLayout_0.ActualRiserMm;
		double treadFinishMm = stairLayout_0.TreadFinishMm;
		Dictionary<int, StairFlightProfile> dictionary = new Dictionary<int, StairFlightProfile>();
		List<Tuple<int, int>> list_15;
		List<int> list_16;
		List<Tuple<int, int>> list_17;
		foreach (StairFamilyBuilder.hRrNpwheo5JIujDZ56OR item in StairFlightProfileFacade.hlTcFFqXJiF(importedPlan, actualRiserMm, treadFinishMm, out list_15, out list_16, out list_17))
		{
			StairFlightProfile stairFlightProfile = StairFlightProfileFacade.QqtcFdoyG1e(stairLayout_0, item, importedPlan, actualRiserMm, treadFinishMm);
			if (stairFlightProfile == null || !stairFlightProfile.IsValid)
			{
				continue;
			}
			List<fncZTohVg8O99guJsG9K> list = new List<fncZTohVg8O99guJsG9K>();
			foreach (double[] item2 in stairFlightProfile.TopLine)
			{
				list.Add(YHDcWthXyY2(stairFlightProfile.QrRcF14SC3c(item2[0], item2[1])));
			}
			foreach (double[] item3 in stairFlightProfile.TopTail)
			{
				list.Add(YHDcWthXyY2(stairFlightProfile.QrRcF14SC3c(item3[0], item3[1])));
			}
			for (int num = stairFlightProfile.BottomLine.Count - 1; num >= 0; num--)
			{
				double[] array = stairFlightProfile.BottomLine[num];
				list.Add(YHDcWthXyY2(stairFlightProfile.QrRcF14SC3c(array[0], array[1])));
			}
			heWcWFOh8wf(list_14, list, YHDcWthXyY2(item.WidthVector * item.WidthInternal), color_5, color_6);
			if (!(stairLayout_0.MortarThicknessMm <= 0.0))
			{
				double num2 = UnitUtils.ConvertToInternalUnits(0.5, UnitTypeId.Millimeters);
				int num3 = 0;
				for (int i = 0; i < stairFlightProfile.WalkLine.Count; i++)
				{
					if (i + 1 >= stairFlightProfile.WalkLine.Count || (!(Math.Abs(stairFlightProfile.WalkLine[i + 1][0] - stairFlightProfile.WalkLine[i][0]) > num2) && Math.Abs(stairFlightProfile.WalkLine[i + 1][1] - stairFlightProfile.WalkLine[i][1]) > num2))
					{
						List<fncZTohVg8O99guJsG9K> list2 = new List<fncZTohVg8O99guJsG9K>();
						for (int j = num3; j <= i; j++)
						{
							double[] array2 = stairFlightProfile.WalkLine[j];
							list2.Add(YHDcWthXyY2(stairFlightProfile.QrRcF14SC3c(array2[0], array2[1])));
						}
						for (int num4 = i; num4 >= num3; num4--)
						{
							double[] array3 = stairFlightProfile.TopLine[num4];
							list2.Add(YHDcWthXyY2(stairFlightProfile.QrRcF14SC3c(array3[0], array3[1])));
						}
						if (list2.Count >= 3)
						{
							heWcWFOh8wf(list_14, list2, YHDcWthXyY2(item.WidthVector * item.WidthInternal), color_7, color_8);
						}
						num3 = i + 1;
					}
				}
			}
			for (int k = 0; k < item.StepCount; k++)
			{
				dictionary[item.FirstInterval + k] = stairFlightProfile;
			}
		}
		return dictionary;
	}

	private static fncZTohVg8O99guJsG9K YHDcWthXyY2(XYZ xyz_0)
	{
		return new fncZTohVg8O99guJsG9K(UnitUtils.ConvertFromInternalUnits(xyz_0.X, UnitTypeId.Millimeters), UnitUtils.ConvertFromInternalUnits(xyz_0.Y, UnitTypeId.Millimeters), UnitUtils.ConvertFromInternalUnits(xyz_0.Z, UnitTypeId.Millimeters));
	}

	private static List<double> mLsc8VZdsmI(StairFlightProfile stairFlightProfile_0, IReadOnlyList<StairPlanPoint> ireadOnlyList_0)
	{
		List<double> list = new List<double>(ireadOnlyList_0.Count);
		foreach (StairPlanPoint item in ireadOnlyList_0)
		{
			double double_ = (new XYZ(UnitUtils.ConvertToInternalUnits(item.X, UnitTypeId.Millimeters), UnitUtils.ConvertToInternalUnits(item.Y, UnitTypeId.Millimeters), 0.0) - stairFlightProfile_0.Frame.Origin).DotProduct(stairFlightProfile_0.Frame.Direction);
			list.Add(UnitUtils.ConvertFromInternalUnits(stairFlightProfile_0.SimcFqt6kbQ(double_), UnitTypeId.Millimeters));
		}
		return list;
	}

	private static void T6Ac8n4yXjX(List<y4WFt8hVSl38KSfX1kV6> list_14, StairLayout stairLayout_0, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6, System.Windows.Media.Color color_7, System.Windows.Media.Color color_8, System.Windows.Media.Color color_9, System.Windows.Media.Color color_10)
	{
		StairImportedPlan plan = stairLayout_0.ImportedPlan;
		double actualRiserMm = stairLayout_0.ActualRiserMm;
		double treadFinishMm = stairLayout_0.TreadFinishMm;
		double riserFinishMm = stairLayout_0.RiserFinishMm;
		System.Windows.Media.Color color_11 = System.Windows.Media.Color.FromRgb(214, 116, 60);
		System.Windows.Media.Color color_12 = System.Windows.Media.Color.FromRgb(120, 60, 24);
		System.Windows.Media.Color color_13 = System.Windows.Media.Color.FromRgb(168, 88, 48);
		System.Windows.Media.Color color_14 = System.Windows.Media.Color.FromRgb(96, 46, 18);
		Dictionary<int, StairFlightProfile> dictionary = T8ocWp3Vn4h(list_14, stairLayout_0, color_5, color_6, color_7, color_8);
		for (int STbhsAl1JLd = 0; STbhsAl1JLd < plan.IntervalCount; STbhsAl1JLd++)
		{
			IReadOnlyList<StairPlanPoint> intervalPolygon = plan.GetIntervalPolygon(STbhsAl1JLd);
			bool flag = plan.IsLandingInterval(STbhsAl1JLd);
			double num = plan.GetDivisionElevationMm(STbhsAl1JLd, actualRiserMm) - treadFinishMm;
			double num2 = plan.GetDivisionElevationMm(STbhsAl1JLd + 1, actualRiserMm) - treadFinishMm;
			IReadOnlyList<StairPlanPoint> readOnlyList = ((riserFinishMm <= 0.0) ? intervalPolygon : plan.GetIntervalPolygonSetBack(STbhsAl1JLd, riserFinishMm));
			IReadOnlyList<StairPlanPoint> readOnlyList2 = intervalPolygon;
			double intervalSlopeFactor = plan.GetIntervalSlopeFactor(STbhsAl1JLd, actualRiserMm);
			bool flag2 = flag || plan.IsWinderInterval(STbhsAl1JLd);
			double LAahHVqJioG = stairLayout_0.MortarThicknessMm * ((!flag2) ? intervalSlopeFactor : 1.0);
			double RlShHn07CPK = stairLayout_0.WaistThicknessMm * ((!flag2) ? intervalSlopeFactor : 1.0);
			bool flag3 = plan.IsWinderInterval(STbhsAl1JLd);
			bool flag4 = dictionary.TryGetValue(STbhsAl1JLd, out var value);
			double num3 = ((!flag3) ? num2 : (oKocWdOqeWT(plan, STbhsAl1JLd, actualRiserMm) - treadFinishMm));
			double num4 = num2;
			List<double> list = ((!flag3) ? F8Lc8svgqpC(plan, STbhsAl1JLd, readOnlyList2, num, num2, flag) : Enumerable.Repeat(num3, readOnlyList2.Count).ToList());
			List<double> list2 = list.Select((double num9) => num9 - LAahHVqJioG).ToList();
			List<double> ireadOnlyList_ = list2.Select((double num9) => num9 - RlShHn07CPK).ToList();
			double flightStartTrimMm = plan.GetFlightStartTrimMm(STbhsAl1JLd, stairLayout_0.WaistThicknessMm, stairLayout_0.MortarThicknessMm, actualRiserMm);
			IReadOnlyList<StairPlanPoint> readOnlyList3;
			if (!(flightStartTrimMm <= 0.01))
			{
				readOnlyList3 = plan.GetIntervalPolygonStartPart(STbhsAl1JLd, flightStartTrimMm);
			}
			else
			{
				IReadOnlyList<StairPlanPoint> readOnlyList4 = new List<StairPlanPoint>();
				readOnlyList3 = readOnlyList4;
			}
			IReadOnlyList<StairPlanPoint> readOnlyList5 = readOnlyList3;
			IReadOnlyList<StairPlanPoint> readOnlyList6;
			if (readOnlyList5.Count >= 3)
			{
				readOnlyList6 = plan.GetIntervalPolygonAfterPart(STbhsAl1JLd, flightStartTrimMm);
			}
			else
			{
				IReadOnlyList<StairPlanPoint> readOnlyList4 = new List<StairPlanPoint>();
				readOnlyList6 = readOnlyList4;
			}
			IReadOnlyList<StairPlanPoint> readOnlyList7 = readOnlyList6;
			if (flag4 || readOnlyList5.Count < 3 || readOnlyList7.Count < 3)
			{
				if (!flag4)
				{
					NUCc8CI4sEd(list_14, readOnlyList2, ireadOnlyList_, list2, color_5, color_6, bool_35: true);
				}
			}
			else
			{
				double element = num - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm;
				List<double> ireadOnlyList_2 = (from num9 in F8Lc8svgqpC(plan, STbhsAl1JLd, readOnlyList5, num, num2, bool_35: false)
					select num9 - LAahHVqJioG).ToList();
				NUCc8CI4sEd(list_14, readOnlyList5, Enumerable.Repeat(element, readOnlyList5.Count).ToList(), ireadOnlyList_2, color_5, color_6, bool_35: true);
				List<double> list3 = (from num9 in F8Lc8svgqpC(plan, STbhsAl1JLd, readOnlyList7, num, num2, bool_35: false)
					select num9 - LAahHVqJioG).ToList();
				NUCc8CI4sEd(list_14, readOnlyList7, list3.Select((double num9) => num9 - RlShHn07CPK).ToList(), list3, color_5, color_6, bool_35: true);
			}
			if (flag3 && num4 - num3 > 0.5)
			{
				NUCc8CI4sEd(list_14, readOnlyList, Enumerable.Repeat(num3, readOnlyList.Count).ToList(), Enumerable.Repeat(num4, readOnlyList.Count).ToList(), color_9, color_10, bool_35: false);
			}
			if (!flag4 && STbhsAl1JLd > 0 && plan.IsWinderInterval(STbhsAl1JLd - 1))
			{
				double num5 = plan.GetFlatIntervalStructureTopMm(STbhsAl1JLd - 1, actualRiserMm) - treadFinishMm;
				IReadOnlyList<StairPlanPoint> intervalPolygonStartPart = plan.GetIntervalPolygonStartPart(STbhsAl1JLd, stairLayout_0.WaistThicknessMm);
				if (num - num5 > 0.5 && intervalPolygonStartPart.Count >= 3)
				{
					double element2 = num5 - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm;
					List<double> ireadOnlyList_3 = (from num9 in F8Lc8svgqpC(plan, STbhsAl1JLd, intervalPolygonStartPart, num, num2, bool_35: false)
						select num9 - LAahHVqJioG).ToList();
					NUCc8CI4sEd(list_14, intervalPolygonStartPart, Enumerable.Repeat(element2, intervalPolygonStartPart.Count).ToList(), ireadOnlyList_3, color_5, color_6, bool_35: true);
				}
			}
			if (!flag4 && !flag && STbhsAl1JLd + 1 < plan.IntervalCount && plan.IsLandingInterval(STbhsAl1JLd + 1))
			{
				double num6 = plan.GetDivisionElevationMm(STbhsAl1JLd + 2, actualRiserMm) - treadFinishMm;
				double num7 = num6 - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm;
				double j9bhHUUEYuZ = num2 - LAahHVqJioG - RlShHn07CPK;
				double zINhHLZmbuA = plan.GetIntervalSlope(STbhsAl1JLd, actualRiserMm);
				double num8 = ((zINhHLZmbuA <= 1E-09) ? 0.0 : ((num7 - j9bhHUUEYuZ) / zINhHLZmbuA));
				if (num8 > 1.0)
				{
					IReadOnlyList<StairPlanPoint> readOnlyList8 = plan.GetIntervalPolygonStartPart(STbhsAl1JLd + 1, num8);
					if (readOnlyList8.Count < 3)
					{
						readOnlyList8 = plan.BuildRiserFaceStrip(STbhsAl1JLd + 1, num8);
					}
					if (readOnlyList8.Count >= 3)
					{
						List<double> ireadOnlyList_4 = readOnlyList8.Select((StairPlanPoint point) => j9bhHUUEYuZ + zINhHLZmbuA * plan.GetDistanceFromRiserFaceMm(STbhsAl1JLd + 1, point)).ToList();
						List<double> ireadOnlyList_5 = Enumerable.Repeat(num6 - stairLayout_0.MortarThicknessMm, readOnlyList8.Count).ToList();
						NUCc8CI4sEd(list_14, readOnlyList8, ireadOnlyList_4, ireadOnlyList_5, color_5, color_6, bool_35: true);
					}
				}
			}
			if (!flag4 && stairLayout_0.MortarThicknessMm > 0.0)
			{
				NUCc8CI4sEd(list_14, readOnlyList2, list2, list, color_7, color_8, bool_35: false);
			}
			if (!flag && !flag3 && plan.IntervalHasRise(STbhsAl1JLd))
			{
				List<double> ireadOnlyList_6 = ((!flag4) ? F8Lc8svgqpC(plan, STbhsAl1JLd, readOnlyList, num, num2, bool_35: false) : mLsc8VZdsmI(value, readOnlyList));
				List<double> ireadOnlyList_7 = Enumerable.Repeat(num2, readOnlyList.Count).ToList();
				NUCc8CI4sEd(list_14, readOnlyList, ireadOnlyList_6, ireadOnlyList_7, color_9, color_10, bool_35: false);
			}
			StairPolygonVolume stairPolygonVolume = plan.BuildTreadFinishLayer(STbhsAl1JLd, treadFinishMm, stairLayout_0.NosingLengthMm, actualRiserMm);
			if (stairPolygonVolume != null && stairPolygonVolume.IsValid)
			{
				o7wc8HSSbmE(list_14, stairPolygonVolume, color_11, color_12);
			}
			StairPolygonVolume stairPolygonVolume2 = plan.BuildRiserFinishLayer(STbhsAl1JLd, riserFinishMm, treadFinishMm, actualRiserMm);
			if (stairPolygonVolume2 != null && stairPolygonVolume2.IsValid)
			{
				o7wc8HSSbmE(list_14, stairPolygonVolume2, color_13, color_14);
			}
		}
		foreach (StairLandingSlab item in plan.BuildLandingConnectors(stairLayout_0.WaistThicknessMm, stairLayout_0.MortarThicknessMm, treadFinishMm, actualRiserMm))
		{
			if (plan.IsFlatInterval(item.LowerIntervalIndex))
			{
				NUCc8CI4sEd(list_14, item.Polygon, item.BottomElevationsMm, item.TopElevationsMm, color_5, color_6, bool_35: true);
			}
		}
	}

	private static List<double> F8Lc8svgqpC(StairImportedPlan stairImportedPlan_1, int int_11, IReadOnlyList<StairPlanPoint> ireadOnlyList_0, double double_19, double double_20, bool bool_35)
	{
		List<double> list = new List<double>(ireadOnlyList_0.Count);
		foreach (StairPlanPoint item in ireadOnlyList_0)
		{
			double num = StairPolygonHelper.amCcFQdW9uM(item, stairImportedPlan_1.Divisions[int_11], stairImportedPlan_1.Divisions[int_11 + 1], (!stairImportedPlan_1.IsCurvedInterval(int_11)) ? null : ireadOnlyList_0);
			list.Add((!bool_35) ? (double_19 + (double_20 - double_19) * num) : double_20);
		}
		return list;
	}

	private static void o7wc8HSSbmE(List<y4WFt8hVSl38KSfX1kV6> list_14, StairPolygonVolume stairPolygonVolume_0, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6)
	{
		List<double> ireadOnlyList_ = Enumerable.Repeat(stairPolygonVolume_0.BottomMm, stairPolygonVolume_0.Polygon.Count).ToList();
		List<double> ireadOnlyList_2 = Enumerable.Repeat(stairPolygonVolume_0.TopMm, stairPolygonVolume_0.Polygon.Count).ToList();
		NUCc8CI4sEd(list_14, stairPolygonVolume_0.Polygon, ireadOnlyList_, ireadOnlyList_2, color_5, color_6, bool_35: false);
	}

	private static double bcdc8UYS6SB(StairPlanPoint stairPlanPoint_3, StairPlanDivision stairPlanDivision_0, StairPlanDivision stairPlanDivision_1)
	{
		StairPlanPoint midPoint = stairPlanDivision_0.MidPoint;
		StairPlanPoint midPoint2 = stairPlanDivision_1.MidPoint;
		double num = midPoint2.X - midPoint.X;
		double num2 = midPoint2.Y - midPoint.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			return ((stairPlanPoint_3.X - midPoint.X) * num + (stairPlanPoint_3.Y - midPoint.Y) * num2) / num3;
		}
		return 0.5;
	}

	private static double aKEc8LB2bkI(StairPlanPoint stairPlanPoint_3, StairPlanPoint stairPlanPoint_4, StairPlanPoint stairPlanPoint_5)
	{
		double num = stairPlanPoint_5.X - stairPlanPoint_4.X;
		double num2 = stairPlanPoint_5.Y - stairPlanPoint_4.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 0.001)
		{
			return Math.Abs(num2 * stairPlanPoint_3.X - num * stairPlanPoint_3.Y + stairPlanPoint_5.X * stairPlanPoint_4.Y - stairPlanPoint_5.Y * stairPlanPoint_4.X) / num3;
		}
		return Math.Sqrt(Math.Pow(stairPlanPoint_3.X - stairPlanPoint_4.X, 2.0) + Math.Pow(stairPlanPoint_3.Y - stairPlanPoint_4.Y, 2.0));
	}

	private static void NUCc8CI4sEd(List<y4WFt8hVSl38KSfX1kV6> list_14, IReadOnlyList<StairPlanPoint> ireadOnlyList_0, IReadOnlyList<double> ireadOnlyList_1, IReadOnlyList<double> ireadOnlyList_2, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6, bool bool_35)
	{
		List<fncZTohVg8O99guJsG9K> list = new List<fncZTohVg8O99guJsG9K>(ireadOnlyList_0.Count);
		List<fncZTohVg8O99guJsG9K> list2 = new List<fncZTohVg8O99guJsG9K>(ireadOnlyList_0.Count);
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			list.Add(new fncZTohVg8O99guJsG9K(ireadOnlyList_0[i].X, ireadOnlyList_0[i].Y, ireadOnlyList_2[i]));
			list2.Add(new fncZTohVg8O99guJsG9K(ireadOnlyList_0[i].X, ireadOnlyList_0[i].Y, ireadOnlyList_1[i]));
		}
		if (ireadOnlyList_0.Count <= 4)
		{
			list_14.Add(new y4WFt8hVSl38KSfX1kV6
			{
				Vertices = list,
				BaseColor = color_5,
				StrokeColor = color_6
			});
			List<fncZTohVg8O99guJsG9K> list3 = new List<fncZTohVg8O99guJsG9K>(list2);
			list3.Reverse();
			list_14.Add(new y4WFt8hVSl38KSfX1kV6
			{
				Vertices = list3,
				BaseColor = color_5,
				StrokeColor = color_6
			});
		}
		else
		{
			TcQc8iTbtIk(list_14, list, bool_35: false, color_5, color_6);
			TcQc8iTbtIk(list_14, list2, bool_35: true, color_5, color_6);
		}
		for (int j = 0; j < ireadOnlyList_0.Count; j++)
		{
			int index = (j + 1) % ireadOnlyList_0.Count;
			list_14.Add(new y4WFt8hVSl38KSfX1kV6
			{
				Vertices = new List<fncZTohVg8O99guJsG9K>
				{
					new fncZTohVg8O99guJsG9K(ireadOnlyList_0[j].X, ireadOnlyList_0[j].Y, ireadOnlyList_1[j]),
					new fncZTohVg8O99guJsG9K(ireadOnlyList_0[index].X, ireadOnlyList_0[index].Y, ireadOnlyList_1[index]),
					new fncZTohVg8O99guJsG9K(ireadOnlyList_0[index].X, ireadOnlyList_0[index].Y, ireadOnlyList_2[index]),
					new fncZTohVg8O99guJsG9K(ireadOnlyList_0[j].X, ireadOnlyList_0[j].Y, ireadOnlyList_2[j])
				},
				BaseColor = color_5,
				StrokeColor = color_6,
				IsStructuralSide = bool_35
			});
		}
	}

	private static void TcQc8iTbtIk(List<y4WFt8hVSl38KSfX1kV6> list_14, List<fncZTohVg8O99guJsG9K> list_15, bool bool_35, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6)
	{
		if (list_15.Count >= 3)
		{
			if (bool_35)
			{
				list_15.Reverse();
			}
			fncZTohVg8O99guJsG9K item = list_15[0];
			for (int i = 1; i < list_15.Count - 1; i++)
			{
				list_14.Add(new y4WFt8hVSl38KSfX1kV6
				{
					Vertices = new List<fncZTohVg8O99guJsG9K>
					{
						item,
						list_15[i],
						list_15[i + 1]
					},
					BaseColor = color_5,
					StrokeColor = color_6
				});
			}
		}
	}

	private static void GUYc8e0YHus(List<y4WFt8hVSl38KSfX1kV6> list_14, IReadOnlyList<StairPoint3> ireadOnlyList_0, double double_19, double double_20, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6)
	{
		List<fncZTohVg8O99guJsG9K> vertices = ireadOnlyList_0.Select((StairPoint3 p) => new fncZTohVg8O99guJsG9K(p.X, p.Y, double_20)).ToList();
		List<fncZTohVg8O99guJsG9K> vertices2 = (from p in ireadOnlyList_0.Reverse()
			select new fncZTohVg8O99guJsG9K(p.X, p.Y, double_19)).ToList();
		list_14.Add(new y4WFt8hVSl38KSfX1kV6
		{
			Vertices = vertices,
			BaseColor = color_5,
			StrokeColor = color_6
		});
		list_14.Add(new y4WFt8hVSl38KSfX1kV6
		{
			Vertices = vertices2,
			BaseColor = color_5,
			StrokeColor = color_6
		});
		for (int num = 0; num < ireadOnlyList_0.Count; num++)
		{
			int index = (num + 1) % ireadOnlyList_0.Count;
			list_14.Add(new y4WFt8hVSl38KSfX1kV6
			{
				Vertices = new List<fncZTohVg8O99guJsG9K>
				{
					new fncZTohVg8O99guJsG9K(ireadOnlyList_0[num].X, ireadOnlyList_0[num].Y, double_19),
					new fncZTohVg8O99guJsG9K(ireadOnlyList_0[index].X, ireadOnlyList_0[index].Y, double_19),
					new fncZTohVg8O99guJsG9K(ireadOnlyList_0[index].X, ireadOnlyList_0[index].Y, double_20),
					new fncZTohVg8O99guJsG9K(ireadOnlyList_0[num].X, ireadOnlyList_0[num].Y, double_20)
				},
				BaseColor = color_5,
				StrokeColor = color_6
			});
		}
	}

	private static void TTac8lOuV2a(List<y4WFt8hVSl38KSfX1kV6> list_14, IReadOnlyList<StairStepGeometry> ireadOnlyList_0, double double_19, double double_20, System.Windows.Media.Color color_5, System.Windows.Media.Color color_6, System.Windows.Media.Color color_7, System.Windows.Media.Color color_8)
	{
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
		{
			return;
		}
		double num = double_19 - KoPcOxi2fPa;
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			StairStepGeometry stairStepGeometry = ireadOnlyList_0[i];
			double num2 = stairStepGeometry.TopElevationMm - KoPcOxi2fPa;
			if (!(double_20 <= 0.0))
			{
				GUYc8e0YHus(list_14, stairStepGeometry.PlanPolygon, num - double_20, num, color_5, color_6);
			}
			if (i > 0)
			{
				GUYc8e0YHus(list_14, stairStepGeometry.PlanPolygon, num, num2, color_7, color_8);
			}
			if (!(KoPcOxi2fPa <= 0.0))
			{
				GUYc8e0YHus(list_14, stairStepGeometry.PlanPolygon, num2, stairStepGeometry.TopElevationMm, kh9cONPlJon, S6scOcigN1E);
			}
		}
	}

	private static void plGc8Mde6W7(System.Windows.Controls.Panel panel_0, Point point_21, double double_19, bool bool_35)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		double num = 25.0;
		double num2 = double_19 * Math.PI / 180.0;
		Point point_22 = new Point(point_21.X + num * Math.Cos(num2), point_21.Y - num * Math.Sin(num2));
		Point point_23 = new Point(point_21.X - num * Math.Cos(num2), point_21.Y - num * Math.Sin(num2));
		Point point_24 = new Point(point_21.X, point_21.Y - num);
		Brush brush = (bool_35 ? Brushes.Green : Brushes.LightGreen);
		Brush brush2 = (bool_35 ? Brushes.Blue : Brushes.DeepSkyBlue);
		panel_0.Children.Add(new System.Windows.Shapes.Line
		{
			X1 = point_21.X,
			Y1 = point_21.Y,
			X2 = point_22.X,
			Y2 = point_22.Y,
			Stroke = Brushes.Red,
			StrokeThickness = 2.0
		});
		panel_0.Children.Add(new System.Windows.Shapes.Line
		{
			X1 = point_21.X,
			Y1 = point_21.Y,
			X2 = point_23.X,
			Y2 = point_23.Y,
			Stroke = brush,
			StrokeThickness = 2.0
		});
		panel_0.Children.Add(new System.Windows.Shapes.Line
		{
			X1 = point_21.X,
			Y1 = point_21.Y,
			X2 = point_24.X,
			Y2 = point_24.Y,
			Stroke = brush2,
			StrokeThickness = 2.0
		});
		E7Gc89upsgf(panel_0, point_22, "X", Brushes.Red);
		E7Gc89upsgf(panel_0, point_23, "Y", brush);
		E7Gc89upsgf(panel_0, point_24, "Z", brush2);
	}

	private static void E7Gc89upsgf(System.Windows.Controls.Panel panel_0, Point point_21, string string_30, Brush brush_17)
	{
		TextBlock element = new TextBlock
		{
			Text = string_30,
			FontSize = 10.0,
			FontWeight = FontWeights.Bold,
			Foreground = brush_17
		};
		Canvas.SetLeft(element, point_21.X - 3.0);
		Canvas.SetTop(element, point_21.Y - 6.0);
		panel_0.Children.Add(element);
	}

	private static fncZTohVg8O99guJsG9K pt6c8xZwBb2(fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_0, fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_1)
	{
		return new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_0.X + fncZTohVg8O99guJsG9K_1.X, fncZTohVg8O99guJsG9K_0.Y + fncZTohVg8O99guJsG9K_1.Y, fncZTohVg8O99guJsG9K_0.Z + fncZTohVg8O99guJsG9K_1.Z);
	}

	private static fncZTohVg8O99guJsG9K JySc8mUOcW7(fncZTohVg8O99guJsG9K fncZTohVg8O99guJsG9K_0, double double_19)
	{
		return new fncZTohVg8O99guJsG9K(fncZTohVg8O99guJsG9K_0.X * double_19, fncZTohVg8O99guJsG9K_0.Y * double_19, fncZTohVg8O99guJsG9K_0.Z * double_19);
	}

	private void zqIc8jj5S8u(UIApplication uiapplication_1)
	{
		if (Stair2DTitleBlockCombo == null)
		{
			return;
		}
		try
		{
			Document document = uiapplication_1?.ActiveUIDocument?.Document;
			List<TitleBlockOption> list = new List<TitleBlockOption>();
			int val = 0;
			if (document != null)
			{
				List<ViewSheet> list2 = (from ViewSheet s in new FilteredElementCollector(document).OfClass(typeof(ViewSheet))
					where s != null && !s.IsTemplate && !s.IsPlaceholder
					select s).OrderBy((ViewSheet s) => s.SheetNumber, StringComparer.OrdinalIgnoreCase).ToList();
				Dictionary<long, FamilyInstance> dictionary = new Dictionary<long, FamilyInstance>();
				foreach (FamilyInstance item in new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().OfClass(typeof(FamilyInstance))
					.Cast<FamilyInstance>())
				{
					if (item.OwnerViewId != null && item.OwnerViewId != ElementId.InvalidElementId)
					{
						long key = item.OwnerViewId.bqynAg4Pog4();
						if (!dictionary.ContainsKey(key))
						{
							dictionary[key] = item;
						}
					}
				}
				long num = ((!(uiapplication_1?.ActiveUIDocument?.ActiveView is ViewSheet viewSheet)) ? (-1) : viewSheet.Id.bqynAg4Pog4());
				int num2 = -1;
				int num3 = -1;
				for (int num4 = 0; num4 < list2.Count; num4++)
				{
					ViewSheet viewSheet2 = list2[num4];
					ElementId elementId = ElementId.InvalidElementId;
					string text = "Sheet";
					string typeName = viewSheet2.SheetNumber ?? "";
					TitleBlockOption titleBlockOption2 = new TitleBlockOption
					{
						TargetSheetId = viewSheet2.Id,
						IsExistingSheet = true,
						OuterWidthMm = 420.0,
						OuterHeightMm = 297.0,
						PadLeftMm = 25.0,
						PadBottomMm = 10.0,
						PadRightMm = 30.0,
						PadTopMm = 10.0,
						DefaultPadLeftMm = 25.0,
						DefaultPadBottomMm = 10.0,
						DefaultPadRightMm = 30.0,
						DefaultPadTopMm = 10.0
					};
					object obj;
					if (dictionary.TryGetValue(viewSheet2.Id.bqynAg4Pog4(), out var value) && value != null)
					{
						elementId = value.GetTypeId();
						FamilySymbol symbol = value.Symbol;
						if (symbol == null)
						{
							obj = null;
						}
						else
						{
							obj = symbol.FamilyName;
							if (obj != null)
							{
								goto IL_015f;
							}
						}
						obj = "TitleBlock";
						goto IL_015f;
					}
					goto IL_01b0;
					IL_015f:
					text = (string)obj;
					typeName = value.Name ?? "";
					long num5 = ((!(elementId != null)) ? (-1) : elementId.bqynAg4Pog4());
					if (num5 <= 0L || !J0dc7d9TLWG.TryGetValue(num5, out var value2) || value2 == null)
					{
						yq6c8cvgHL7(viewSheet2, value, titleBlockOption2);
						if (num5 > 0L)
						{
							TitleBlockOption titleBlockOption3 = new TitleBlockOption();
							LSAc8NFUPJ9(titleBlockOption2, titleBlockOption3);
							J0dc7d9TLWG[num5] = titleBlockOption3;
						}
					}
					else
					{
						LSAc8NFUPJ9(value2, titleBlockOption2);
					}
					goto IL_01b0;
					IL_01b0:
					string value3 = viewSheet2.SheetNumber ?? "";
					string text2 = viewSheet2.Name ?? "";
					titleBlockOption2.TitleBlockSymbolId = elementId;
					titleBlockOption2.FamilyName = text;
					titleBlockOption2.TypeName = typeName;
					titleBlockOption2.DisplayName = $"{value3} - {text2} ({titleBlockOption2.OuterWidthMm:0}×{titleBlockOption2.OuterHeightMm:0} mm)";
					list.Add(titleBlockOption2);
					if (viewSheet2.Id.bqynAg4Pog4() == num)
					{
						val = num4;
					}
					if (num3 < 0 && text2.IndexOf("THANG", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						num3 = num4;
					}
					if (num2 < 0 && text2.IndexOf("BÌA", StringComparison.OrdinalIgnoreCase) < 0 && text2.IndexOf("BIA", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("BIA", StringComparison.OrdinalIgnoreCase) < 0)
					{
						num2 = num4;
					}
				}
				if (num < 0L)
				{
					if (num3 < 0)
					{
						if (num2 >= 0)
						{
							val = num2;
						}
					}
					else
					{
						val = num3;
					}
				}
			}
			if (list.Count == 0)
			{
				List<TitleBlockOption> list3 = PolylineBeam2DExternalHandler.s8IeTrxlEmC(document);
				if (list3 == null || list3.Count <= 0)
				{
					list.Add(new TitleBlockOption
					{
						TitleBlockSymbolId = ElementId.InvalidElementId,
						IsExistingSheet = false,
						FamilyName = "Khung A3 chuẩn",
						TypeName = "420x297",
						DisplayName = "[Mặc định] Khung giấy A3 ngang (420×297 mm)",
						OuterWidthMm = 420.0,
						OuterHeightMm = 297.0,
						PadLeftMm = 25.0,
						PadBottomMm = 10.0,
						PadRightMm = 30.0,
						PadTopMm = 10.0,
						DefaultPadLeftMm = 25.0,
						DefaultPadBottomMm = 10.0,
						DefaultPadRightMm = 30.0,
						DefaultPadTopMm = 10.0
					});
				}
				else
				{
					list.AddRange(list3);
				}
			}
			((ItemsControl)Stair2DTitleBlockCombo).ItemsSource = list;
			((Selector)Stair2DTitleBlockCombo).SelectedIndex = Math.Max(0, Math.Min(val, list.Count - 1));
		}
		catch
		{
		}
	}

	private static void LSAc8NFUPJ9(TitleBlockOption titleBlockOption_0, TitleBlockOption titleBlockOption_1)
	{
		if (titleBlockOption_0 != null && titleBlockOption_1 != null)
		{
			titleBlockOption_1.OuterWidthMm = titleBlockOption_0.OuterWidthMm;
			titleBlockOption_1.OuterHeightMm = titleBlockOption_0.OuterHeightMm;
			titleBlockOption_1.PadLeftMm = titleBlockOption_0.PadLeftMm;
			titleBlockOption_1.PadBottomMm = titleBlockOption_0.PadBottomMm;
			titleBlockOption_1.PadRightMm = titleBlockOption_0.PadRightMm;
			titleBlockOption_1.PadTopMm = titleBlockOption_0.PadTopMm;
			titleBlockOption_1.DefaultPadLeftMm = titleBlockOption_0.DefaultPadLeftMm;
			titleBlockOption_1.DefaultPadBottomMm = titleBlockOption_0.DefaultPadBottomMm;
			titleBlockOption_1.DefaultPadRightMm = titleBlockOption_0.DefaultPadRightMm;
			titleBlockOption_1.DefaultPadTopMm = titleBlockOption_0.DefaultPadTopMm;
			titleBlockOption_1.PreviewLinesMm.Clear();
			if (titleBlockOption_0.PreviewLinesMm != null && titleBlockOption_0.PreviewLinesMm.Count > 0)
			{
				titleBlockOption_1.PreviewLinesMm.AddRange(titleBlockOption_0.PreviewLinesMm);
			}
		}
	}

	private static void yq6c8cvgHL7(View view_0, Element element_0, TitleBlockOption titleBlockOption_0)
	{
		if (view_0 == null || element_0 == null || titleBlockOption_0 == null)
		{
			return;
		}
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0) ?? element_0.get_BoundingBox((View)null);
			double num = element_0.get_Parameter(BuiltInParameter.SHEET_WIDTH)?.AsDouble() ?? 0.0;
			double num2 = element_0.get_Parameter(BuiltInParameter.SHEET_HEIGHT)?.AsDouble() ?? 0.0;
			double WYehHT29XwR = boundingBoxXYZ?.Min.X ?? 0.0;
			double OmphHZdeH4h = boundingBoxXYZ?.Min.Y ?? 0.0;
			double tK7hHRPigVT = boundingBoxXYZ?.Max.X ?? num;
			double jBGhHPAmLa8 = boundingBoxXYZ?.Max.Y ?? num2;
			double gCuhHJSGmj9 = (tK7hHRPigVT - WYehHT29XwR) * 304.8;
			double num3 = (jBGhHPAmLa8 - OmphHZdeH4h) * 304.8;
			if (!(gCuhHJSGmj9 >= 100.0) && num > 0.1)
			{
				gCuhHJSGmj9 = num * 304.8;
				tK7hHRPigVT = WYehHT29XwR + num;
			}
			if (!(num3 >= 100.0) && num2 > 0.1)
			{
				num3 = num2 * 304.8;
				jBGhHPAmLa8 = OmphHZdeH4h + num2;
			}
			if (!(gCuhHJSGmj9 >= 100.0) || num3 < 100.0)
			{
				return;
			}
			List<(double, double, double)> list = new List<(double, double, double)>();
			List<(double, double, double)> list2 = new List<(double, double, double)>();
			List<(double, double, double, double)> list3 = new List<(double, double, double, double)>();
			Options options = new Options
			{
				View = view_0,
				ComputeReferences = false,
				IncludeNonVisibleObjects = false
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement == null || !geometryElement.Any())
			{
				Options options2 = new Options
				{
					DetailLevel = ViewDetailLevel.Fine,
					ComputeReferences = false,
					IncludeNonVisibleObjects = false
				};
				geometryElement = element_0.get_Geometry(options2);
			}
			if (geometryElement != null)
			{
				MLlc8TSMw3Y(geometryElement, Autodesk.Revit.DB.Transform.Identity, list, list2, list3);
			}
			double num4 = WYehHT29XwR;
			double num5 = OmphHZdeH4h;
			double num6 = tK7hHRPigVT;
			double num7 = jBGhHPAmLa8;
			if (list3.Count > 0)
			{
				num4 = list3.Min(((double X1, double Y1, double X2, double Y2) l) => Math.Min(l.X1, l.X2));
				num6 = list3.Max(((double X1, double Y1, double X2, double Y2) l) => Math.Max(l.X1, l.X2));
				num5 = list3.Min(((double X1, double Y1, double X2, double Y2) l) => Math.Min(l.Y1, l.Y2));
				num7 = list3.Max(((double X1, double Y1, double X2, double Y2) l) => Math.Max(l.Y1, l.Y2));
				double num8 = (num6 - num4) * 304.8;
				double num9 = (num7 - num5) * 304.8;
				if (num8 > 100.0 && !(num9 <= 100.0))
				{
					WYehHT29XwR = num4;
					tK7hHRPigVT = num6;
					OmphHZdeH4h = num5;
					jBGhHPAmLa8 = num7;
					gCuhHJSGmj9 = num8;
					num3 = num9;
				}
			}
			titleBlockOption_0.PreviewLinesMm.Clear();
			foreach (var item in list3)
			{
				titleBlockOption_0.PreviewLinesMm.Add(new Tuple<double, double, double, double>((item.Item1 - WYehHT29XwR) * 304.8, (item.Item2 - OmphHZdeH4h) * 304.8, (item.Item3 - WYehHT29XwR) * 304.8, (item.Item4 - OmphHZdeH4h) * 304.8));
			}
			double Rx7hH32wqI8 = tK7hHRPigVT - WYehHT29XwR;
			double NldhHc8pUwO = jBGhHPAmLa8 - OmphHZdeH4h;
			double num10 = WYehHT29XwR + 15.0 / 254.0;
			List<double> list4 = (from x in list.Where(((double X, double Y1, double Y2) l) => !(l.Y2 - l.Y1 < NldhHc8pUwO * 0.72) && (l.X - WYehHT29XwR) * 304.8 >= 4.0 && (l.X - WYehHT29XwR) * 304.8 <= 38.0).Select(((double X, double Y1, double Y2) l) => l.X)
				orderby x descending
				select x).ToList();
			if (list4.Count > 0)
			{
				num10 = list4.First();
			}
			double num11 = OmphHZdeH4h + 10.0 / 381.0;
			List<double> list5 = (from y in list2.Where(((double Y, double X1, double X2) l) => !(l.X2 - l.X1 < Rx7hH32wqI8 * 0.55) && (l.Y - OmphHZdeH4h) * 304.8 >= 3.0 && (l.Y - OmphHZdeH4h) * 304.8 <= 28.0).Select(((double Y, double X1, double X2) l) => l.Y)
				orderby y descending
				select y).ToList();
			if (list5.Count > 0)
			{
				num11 = list5.First();
			}
			double num12 = jBGhHPAmLa8 - 10.0 / 381.0;
			List<double> list6 = (from y in list2.Where(((double Y, double X1, double X2) l) => !(l.X2 - l.X1 < Rx7hH32wqI8 * 0.55) && (jBGhHPAmLa8 - l.Y) * 304.8 >= 3.0 && (jBGhHPAmLa8 - l.Y) * 304.8 <= 28.0).Select(((double Y, double X1, double X2) l) => l.Y)
				orderby y
				select y).ToList();
			if (list6.Count > 0)
			{
				num12 = list6.First();
			}
			double num13 = tK7hHRPigVT - 0.18044619422572178;
			List<double> list7 = (from x in list.Where(((double X, double Y1, double Y2) l) => !(l.Y2 - l.Y1 < NldhHc8pUwO * 0.55) && (tK7hHRPigVT - l.X) * 304.8 >= 28.0 && (tK7hHRPigVT - l.X) * 304.8 <= gCuhHJSGmj9 * 0.36).Select(((double X, double Y1, double Y2) l) => l.X)
				orderby x
				select x).ToList();
			if (list7.Count <= 0)
			{
				List<double> list8 = (from x in list.Where(((double X, double Y1, double Y2) l) => !(l.Y2 - l.Y1 < NldhHc8pUwO * 0.72) && (tK7hHRPigVT - l.X) * 304.8 >= 3.0 && (tK7hHRPigVT - l.X) * 304.8 <= 28.0).Select(((double X, double Y1, double Y2) l) => l.X)
					orderby x
					select x).ToList();
				if (list8.Count > 0)
				{
					num13 = list8.First();
				}
			}
			else
			{
				num13 = list7.First();
			}
			double num14 = Math.Max(5.0, (num10 - WYehHT29XwR) * 304.8 + 3.0);
			double num15 = Math.Max(8.0, (tK7hHRPigVT - num13) * 304.8 + 3.0);
			double num16 = Math.Max(5.0, (num11 - OmphHZdeH4h) * 304.8 + 3.0);
			double num17 = Math.Max(5.0, (jBGhHPAmLa8 - num12) * 304.8 + 3.0);
			Math.Max(150.0, gCuhHJSGmj9 - num14 - num15);
			Math.Max(120.0, num3 - num16 - num17);
			titleBlockOption_0.OuterWidthMm = Math.Round(gCuhHJSGmj9, 1);
			titleBlockOption_0.OuterHeightMm = Math.Round(num3, 1);
			titleBlockOption_0.PadLeftMm = Math.Round(num14, 1);
			titleBlockOption_0.PadBottomMm = Math.Round(num16, 1);
			titleBlockOption_0.PadRightMm = Math.Round(num15, 1);
			titleBlockOption_0.PadTopMm = Math.Round(num17, 1);
			titleBlockOption_0.DefaultPadLeftMm = titleBlockOption_0.PadLeftMm;
			titleBlockOption_0.DefaultPadBottomMm = titleBlockOption_0.PadBottomMm;
			titleBlockOption_0.DefaultPadRightMm = titleBlockOption_0.PadRightMm;
			titleBlockOption_0.DefaultPadTopMm = titleBlockOption_0.PadTopMm;
		}
		catch
		{
		}
	}

	private static void MLlc8TSMw3Y(object object_16, Autodesk.Revit.DB.Transform transform_0, List<(double, double, double)> list_14, List<(double, double, double)> list_15, List<(double, double, double, double)> list_16)
	{
		if ((GeometryObject)object_16 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_16)
		{
			if (!(item is GeometryInstance geometryInstance))
			{
				if (!(item is Autodesk.Revit.DB.Line line))
				{
					if (!(item is Curve curve))
					{
						if (!(item is PolyLine polyLine))
						{
							continue;
						}
						IList<XYZ> coordinates = polyLine.GetCoordinates();
						for (int i = 0; i + 1 < coordinates.Count; i++)
						{
							XYZ xYZ = transform_0.OfPoint(coordinates[i]);
							XYZ xYZ2 = transform_0.OfPoint(coordinates[i + 1]);
							double num = Math.Abs(xYZ2.X - xYZ.X);
							double num2 = Math.Abs(xYZ2.Y - xYZ.Y);
							if (!(num + num2 <= 0.002))
							{
								list_16?.Add((xYZ.X, xYZ.Y, xYZ2.X, xYZ2.Y));
							}
							if (num >= 0.004 || !(num2 > 0.05))
							{
								if (!(num2 >= 0.004) && num > 0.05)
								{
									list_15.Add(((xYZ.Y + xYZ2.Y) * 0.5, Math.Min(xYZ.X, xYZ2.X), Math.Max(xYZ.X, xYZ2.X)));
								}
							}
							else
							{
								list_14.Add(((xYZ.X + xYZ2.X) * 0.5, Math.Min(xYZ.Y, xYZ2.Y), Math.Max(xYZ.Y, xYZ2.Y)));
							}
						}
						continue;
					}
					try
					{
						IList<XYZ> list = curve.Tessellate();
						for (int j = 0; j + 1 < list.Count; j++)
						{
							XYZ xYZ3 = transform_0.OfPoint(list[j]);
							XYZ xYZ4 = transform_0.OfPoint(list[j + 1]);
							list_16?.Add((xYZ3.X, xYZ3.Y, xYZ4.X, xYZ4.Y));
						}
					}
					catch
					{
					}
					continue;
				}
				XYZ xYZ5 = transform_0.OfPoint(line.GetEndPoint(0));
				XYZ xYZ6 = transform_0.OfPoint(line.GetEndPoint(1));
				double num3 = Math.Abs(xYZ6.X - xYZ5.X);
				double num4 = Math.Abs(xYZ6.Y - xYZ5.Y);
				if (!(num3 + num4 <= 0.002))
				{
					list_16?.Add((xYZ5.X, xYZ5.Y, xYZ6.X, xYZ6.Y));
				}
				if (num3 >= 0.004 || !(num4 > 0.05))
				{
					if (num4 < 0.004 && num3 > 0.05)
					{
						list_15.Add(((xYZ5.Y + xYZ6.Y) * 0.5, Math.Min(xYZ5.X, xYZ6.X), Math.Max(xYZ5.X, xYZ6.X)));
					}
				}
				else
				{
					list_14.Add(((xYZ5.X + xYZ6.X) * 0.5, Math.Min(xYZ5.Y, xYZ6.Y), Math.Max(xYZ5.Y, xYZ6.Y)));
				}
			}
			else
			{
				MLlc8TSMw3Y(geometryInstance.GetSymbolGeometry(), transform_0.Multiply(geometryInstance.Transform), list_14, list_15, list_16);
			}
		}
	}

	private Stair2DRebarConfig Wlgc83PfUU4()
	{
		int value = fyac8J5ZCtH(Stair2DBotMainDiaCombo, 12);
		int value2 = Math.Max(50, KAjcyrNqxhb(((System.Windows.Controls.TextBox)Stair2DBotMainSpBox)?.Text, 150));
		int value3 = fyac8J5ZCtH(Stair2DTopMainDiaCombo, 12);
		int value4 = Math.Max(50, KAjcyrNqxhb(((System.Windows.Controls.TextBox)Stair2DTopMainSpBox)?.Text, 150));
		int value5 = fyac8J5ZCtH(Stair2DDistDiaCombo, 10);
		int value6 = Math.Max(50, KAjcyrNqxhb(((System.Windows.Controls.TextBox)Stair2DDistSpBox)?.Text, 200));
		int value7 = Math.Max(2, KAjcyrNqxhb(((System.Windows.Controls.TextBox)Stair2DDcnTopCountBox)?.Text, 2));
		int value8 = fyac8J5ZCtH(Stair2DDcnTopDiaCombo, 16);
		int value9 = Math.Max(2, KAjcyrNqxhb(((System.Windows.Controls.TextBox)Stair2DDcnBotCountBox)?.Text, 2));
		int value10 = fyac8J5ZCtH(Stair2DDcnBotDiaCombo, 16);
		int value11 = fyac8J5ZCtH(Stair2DDcnStirrupDiaCombo, 8);
		int value12 = Math.Max(50, KAjcyrNqxhb(((System.Windows.Controls.TextBox)Stair2DDcnStirrupSpBox)?.Text, 150));
		bool enableDcnTopAddRebar = ((System.Windows.Controls.Primitives.ToggleButton)Stair2DDcnTopAddCheck)?.IsChecked.GetValueOrDefault() ?? false;
		int value13 = Math.Max(2, KAjcyrNqxhb(((System.Windows.Controls.TextBox)Stair2DDcnTopAddCountBox)?.Text, 2));
		int value14 = fyac8J5ZCtH(Stair2DDcnTopAddDiaCombo, 16);
		bool enableDcnBotAddRebar = ((System.Windows.Controls.Primitives.ToggleButton)Stair2DDcnBotAddCheck)?.IsChecked.GetValueOrDefault() ?? false;
		int value15 = Math.Max(2, KAjcyrNqxhb(((System.Windows.Controls.TextBox)Stair2DDcnBotAddCountBox)?.Text, 2));
		int value16 = fyac8J5ZCtH(Stair2DDcnBotAddDiaCombo, 16);
		string dcnSupportKind = "BEAM";
		if (((Selector)Stair2DDcnSupportKindCombo)?.SelectedItem is ComboBoxItem { Tag: not null } comboBoxItem)
		{
			dcnSupportKind = comboBoxItem.Tag.ToString();
		}
		double dcnSupportWidthMm = Math.Max(100.0, t0Ycy6Gpti2(Stair2DDcnSupportWidthBox?.Text, 200.0));
		double dcnSupportHeightMm = Math.Max(150.0, t0Ycy6Gpti2(Stair2DDcnSupportHeightBox?.Text, 350.0));
		string dcnMcnCountMode = "AUTO";
		if (((Selector)Stair2DDcnMcnModeCombo)?.SelectedItem is ComboBoxItem { Tag: not null } comboBoxItem2)
		{
			dcnMcnCountMode = comboBoxItem2.Tag.ToString();
		}
		double anchorageFactor = Math.Max(20.0, t0Ycy6Gpti2(Stair2DAnchorageFactorBox?.Text, 35.0));
		double num = t0Ycy6Gpti2(Stair2DSupportRatioBox?.Text, 0.25);
		double supportRatio = ((num <= 10.0) ? Math.Max(0.12, Math.Min(0.48, (num <= 0.01) ? 0.25 : num)) : Math.Min(3000.0, num));
		Dictionary<string, StairPlanPoint> dictionary = new Dictionary<string, StairPlanPoint>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, double> item in sfNc1AoYkEO)
		{
			double y = ((!sUwc1FH9aWi.TryGetValue(item.Key, out var value17)) ? 0.0 : value17);
			dictionary[item.Key] = new StairPlanPoint(item.Value, y);
		}
		if (string.IsNullOrEmpty(K1ec1bI1xMG))
		{
			double x = t0Ycy6Gpti2(Stair2DDcnOffXBox?.Text, 0.0);
			double y2 = t0Ycy6Gpti2(Stair2DDcnOffYBox?.Text, 0.0);
			FCuc1YkuiP8["BEAM_DCN"] = new StairPlanPoint(x, y2);
			double x2 = t0Ycy6Gpti2(Stair2DDctOffXBox?.Text, 0.0);
			double y3 = t0Ycy6Gpti2(Stair2DDctOffYBox?.Text, 0.0);
			FCuc1YkuiP8["BEAM_DCT"] = new StairPlanPoint(x2, y3);
			double x3 = t0Ycy6Gpti2(Stair2DDdtOffXBox?.Text, 0.0);
			double y4 = t0Ycy6Gpti2(Stair2DDdtOffYBox?.Text, 0.0);
			FCuc1YkuiP8["BEAM_DDT"] = new StairPlanPoint(x3, y4);
		}
		Dictionary<string, StairPlanPoint> dictionary2 = new Dictionary<string, StairPlanPoint>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, StairPlanPoint> item2 in FCuc1YkuiP8)
		{
			if (item2.Value != null)
			{
				dictionary2[item2.Key] = new StairPlanPoint(item2.Value.X, item2.Value.Y);
			}
		}
		Dictionary<string, StairPlanPoint> dictionary3 = new Dictionary<string, StairPlanPoint>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, StairPlanPoint> item3 in SrUc1djuSxj)
		{
			if (item3.Value != null)
			{
				dictionary3[item3.Key] = new StairPlanPoint(item3.Value.X, item3.Value.Y);
			}
		}
		Dictionary<string, StairPlanPoint> dictionary4 = new Dictionary<string, StairPlanPoint>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, StairPlanPoint> item4 in VVNc1pEMt1K)
		{
			if (item4.Value != null)
			{
				dictionary4[item4.Key] = new StairPlanPoint(item4.Value.X, item4.Value.Y);
			}
		}
		List<Stair2DCustomTagItem> list = new List<Stair2DCustomTagItem>();
		foreach (Stair2DCustomTagItem item5 in bhgc1zvopYC)
		{
			if (item5 != null)
			{
				list.Add(item5.Clone());
			}
		}
		List<Stair2DCustomDimItem> list2 = new List<Stair2DCustomDimItem>();
		foreach (Stair2DCustomDimItem item6 in pmZc7VME1EC)
		{
			if (item6 != null)
			{
				list2.Add(item6.Clone());
			}
		}
		Dictionary<string, double> dictionary5 = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, double> item7 in L6Kc7nNV0SK)
		{
			dictionary5[item7.Key] = item7.Value;
		}
		List<Stair2DDcnSegment> list3 = new List<Stair2DDcnSegment>();
		foreach (Stair2DDcnSegment item8 in c4Ac7bO9RJV)
		{
			if (item8 != null)
			{
				list3.Add(item8.Clone());
			}
		}
		List<StairPlanPoint> list4 = new List<StairPlanPoint>();
		foreach (StairPlanPoint item9 in KhHc7BZ8DET)
		{
			if (item9 != null)
			{
				list4.Add(new StairPlanPoint(item9.X, item9.Y));
			}
		}
		Dictionary<string, Stair2DRebarItemOverride> dictionary6 = new Dictionary<string, Stair2DRebarItemOverride>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, Stair2DRebarItemOverride> item10 in JDTc7aNGj4d)
		{
			if (item10.Value != null)
			{
				dictionary6[item10.Key] = item10.Value.Clone();
			}
		}
		string dcnProfileMode = "AUTO";
		if (((Selector)Stair2DDcnProfileModeCombo)?.SelectedItem is ComboBoxItem { Tag: not null } comboBoxItem3)
		{
			dcnProfileMode = comboBoxItem3.Tag.ToString();
		}
		LabeledTextBox stair2DElevStartBox = Stair2DElevStartBox;
		object obj;
		if (stair2DElevStartBox == null)
		{
			obj = null;
		}
		else
		{
			obj = stair2DElevStartBox.Text;
			if (obj != null)
			{
				goto IL_06cf;
			}
		}
		obj = "0";
		goto IL_06cf;
		IL_06cf:
		double bottomElevM = t0Ycy6Gpti2(((string)obj).Replace("+", string.Empty).Trim(), 0.0);
		return new Stair2DRebarConfig
		{
			StairName = ((!string.IsNullOrWhiteSpace(Stair2DStairNameBox?.Text)) ? Stair2DStairNameBox.Text.Trim() : "CT1"),
			BottomElevM = bottomElevM,
			SectionScale = fyac8J5ZCtH(Stair2DSectionScaleCombo, 25),
			PlanScale = fyac8J5ZCtH(Stair2DPlanScaleCombo, 50),
			CoverMm = Math.Max(10.0, t0Ycy6Gpti2(Stair2DCoverBox?.Text, 20.0)),
			MainBotSpec = $"d{value}a{value2}",
			MainTopSpec = $"d{value3}a{value4}",
			DistFlightSpec = $"d{value5}a{value6}",
			DistLandingSpec = $"d{value}a{value2}",
			ContinuousTwoLayer = (((System.Windows.Controls.Primitives.ToggleButton)Stair2DTwoLayerRebarCheck)?.IsChecked.GetValueOrDefault() ?? false),
			SupportRatio = supportRatio,
			AnchorageFactor = anchorageFactor,
			BeamTopSpec = $"{value7}d{value8}",
			BeamBotSpec = $"{value9}d{value10}",
			BeamStirrupSpec = $"d{value11}a{value12}",
			EnableDcnTopAddRebar = enableDcnTopAddRebar,
			DcnTopAddSpec = $"{value13}d{value14}",
			EnableDcnBotAddRebar = enableDcnBotAddRebar,
			DcnBotAddSpec = $"{value15}d{value16}",
			DcnSupportKind = dcnSupportKind,
			DcnSupportWidthMm = dcnSupportWidthMm,
			DcnSupportHeightMm = dcnSupportHeightMm,
			DcnMcnCountMode = dcnMcnCountMode,
			DcnProfileMode = dcnProfileMode,
			DcnPickedSectionBlockKey = (m3pc7vWda1f ?? string.Empty),
			CustomDcnSectionPointsLocal = list4,
			CustomDcnSegments = list3,
			ShowPlanView = (((System.Windows.Controls.Primitives.ToggleButton)Stair2DShowPlanCheck)?.IsChecked ?? true),
			ShowBeamSection = (((System.Windows.Controls.Primitives.ToggleButton)Stair2DShowDcnCheck)?.IsChecked ?? true),
			ShowScheduleTable = (((System.Windows.Controls.Primitives.ToggleButton)Stair2DShowBomCheck)?.IsChecked ?? true),
			BlockOffsetsMm = dictionary,
			PlanElementOffsetsMm = dictionary2,
			TagOffsetsMm = dictionary3,
			TagPickOverridesMm = dictionary4,
			HiddenTagKeys = new List<string>(QjZc1tEEVF3),
			CustomTags = list,
			CustomDims = list2,
			DimOffsetsMm = dictionary5,
			HiddenDimKeys = new List<string>(sOic7sADlct),
			RebarItemOverrides = dictionary6
		};
	}

	private void YRPc8ZgxG75(Stair2DRebarConfig stair2DRebarConfig_1)
	{
		if (stair2DRebarConfig_1 == null)
		{
			return;
		}
		rrpc7zTR3wq = true;
		try
		{
			Stair2DRebarConfig.ParseSpacingSpec(stair2DRebarConfig_1.MainBotSpec, 12, 150.0, out var diaMm, out var spacingMm);
			CuIc8D5uTEZ(Stair2DBotMainDiaCombo, diaMm);
			if (Stair2DBotMainSpBox != null)
			{
				((System.Windows.Controls.TextBox)Stair2DBotMainSpBox).Text = ((int)Math.Round(spacingMm)).ToString(CultureInfo.InvariantCulture);
			}
			Stair2DRebarConfig.ParseSpacingSpec(stair2DRebarConfig_1.MainTopSpec, 12, 150.0, out var diaMm2, out var spacingMm2);
			CuIc8D5uTEZ(Stair2DTopMainDiaCombo, diaMm2);
			if (Stair2DTopMainSpBox != null)
			{
				((System.Windows.Controls.TextBox)Stair2DTopMainSpBox).Text = ((int)Math.Round(spacingMm2)).ToString(CultureInfo.InvariantCulture);
			}
			Stair2DRebarConfig.ParseSpacingSpec(stair2DRebarConfig_1.DistFlightSpec, 10, 200.0, out var diaMm3, out var spacingMm3);
			CuIc8D5uTEZ(Stair2DDistDiaCombo, diaMm3);
			if (Stair2DDistSpBox != null)
			{
				((System.Windows.Controls.TextBox)Stair2DDistSpBox).Text = ((int)Math.Round(spacingMm3)).ToString(CultureInfo.InvariantCulture);
			}
			if (Stair2DCoverBox != null)
			{
				Stair2DCoverBox.Text = bgmcSeotpJd(stair2DRebarConfig_1.CoverMm);
			}
			if (Stair2DTwoLayerRebarCheck != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)Stair2DTwoLayerRebarCheck).IsChecked = stair2DRebarConfig_1.ContinuousTwoLayer;
			}
			if (Stair2DZigzagStepStirrupCheck != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)Stair2DZigzagStepStirrupCheck).IsChecked = ((System.Windows.Controls.Primitives.ToggleButton)IsZigzagCheckBox)?.IsChecked.GetValueOrDefault() ?? false;
			}
			Stair2DRebarConfig.ParseCountSpec(stair2DRebarConfig_1.BeamTopSpec, 2, 16, out var count, out var diaMm4);
			if (Stair2DDcnTopCountBox != null)
			{
				((System.Windows.Controls.TextBox)Stair2DDcnTopCountBox).Text = count.ToString(CultureInfo.InvariantCulture);
			}
			CuIc8D5uTEZ(Stair2DDcnTopDiaCombo, diaMm4);
			Stair2DRebarConfig.ParseCountSpec(stair2DRebarConfig_1.BeamBotSpec, 2, 16, out var count2, out var diaMm5);
			if (Stair2DDcnBotCountBox != null)
			{
				((System.Windows.Controls.TextBox)Stair2DDcnBotCountBox).Text = count2.ToString(CultureInfo.InvariantCulture);
			}
			CuIc8D5uTEZ(Stair2DDcnBotDiaCombo, diaMm5);
			Stair2DRebarConfig.ParseSpacingSpec(stair2DRebarConfig_1.BeamStirrupSpec, 8, 150.0, out var diaMm6, out var spacingMm4);
			CuIc8D5uTEZ(Stair2DDcnStirrupDiaCombo, diaMm6);
			if (Stair2DDcnStirrupSpBox != null)
			{
				((System.Windows.Controls.TextBox)Stair2DDcnStirrupSpBox).Text = ((int)Math.Round(spacingMm4)).ToString(CultureInfo.InvariantCulture);
			}
			if (Stair2DDcnTopAddCheck != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)Stair2DDcnTopAddCheck).IsChecked = stair2DRebarConfig_1.EnableDcnTopAddRebar;
			}
			Stair2DRebarConfig.ParseCountSpec(stair2DRebarConfig_1.DcnTopAddSpec, 2, 16, out var count3, out var diaMm7);
			if (Stair2DDcnTopAddCountBox != null)
			{
				((System.Windows.Controls.TextBox)Stair2DDcnTopAddCountBox).Text = count3.ToString(CultureInfo.InvariantCulture);
			}
			CuIc8D5uTEZ(Stair2DDcnTopAddDiaCombo, diaMm7);
			if (Stair2DDcnBotAddCheck != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)Stair2DDcnBotAddCheck).IsChecked = stair2DRebarConfig_1.EnableDcnBotAddRebar;
			}
			Stair2DRebarConfig.ParseCountSpec(stair2DRebarConfig_1.DcnBotAddSpec, 2, 16, out var count4, out var diaMm8);
			if (Stair2DDcnBotAddCountBox != null)
			{
				((System.Windows.Controls.TextBox)Stair2DDcnBotAddCountBox).Text = count4.ToString(CultureInfo.InvariantCulture);
			}
			CuIc8D5uTEZ(Stair2DDcnBotAddDiaCombo, diaMm8);
			pIpc8RVjXUZ(Stair2DDcnSupportKindCombo, string.IsNullOrWhiteSpace(stair2DRebarConfig_1.DcnSupportKind) ? "BEAM" : stair2DRebarConfig_1.DcnSupportKind);
			if (Stair2DDcnSupportWidthBox != null)
			{
				Stair2DDcnSupportWidthBox.Text = bgmcSeotpJd((stair2DRebarConfig_1.DcnSupportWidthMm <= 0.0) ? 200.0 : stair2DRebarConfig_1.DcnSupportWidthMm);
			}
			if (Stair2DDcnSupportHeightBox != null)
			{
				Stair2DDcnSupportHeightBox.Text = bgmcSeotpJd((stair2DRebarConfig_1.DcnSupportHeightMm <= 0.0) ? 350.0 : stair2DRebarConfig_1.DcnSupportHeightMm);
			}
			pIpc8RVjXUZ(Stair2DDcnMcnModeCombo, string.IsNullOrWhiteSpace(stair2DRebarConfig_1.DcnMcnCountMode) ? "AUTO" : stair2DRebarConfig_1.DcnMcnCountMode);
			if (Stair2DAnchorageFactorBox != null && stair2DRebarConfig_1.AnchorageFactor > 0.0)
			{
				Stair2DAnchorageFactorBox.Text = bgmcSeotpJd(stair2DRebarConfig_1.AnchorageFactor);
			}
			if (Stair2DSupportRatioBox != null && stair2DRebarConfig_1.SupportRatio > 0.0)
			{
				Stair2DSupportRatioBox.Text = bgmcSeotpJd(stair2DRebarConfig_1.SupportRatio);
			}
			pIpc8RVjXUZ(Stair2DDcnProfileModeCombo, string.IsNullOrWhiteSpace(stair2DRebarConfig_1.DcnProfileMode) ? "AUTO" : stair2DRebarConfig_1.DcnProfileMode);
			m3pc7vWda1f = stair2DRebarConfig_1.DcnPickedSectionBlockKey ?? string.Empty;
			KhHc7BZ8DET.Clear();
			if (stair2DRebarConfig_1.CustomDcnSectionPointsLocal != null)
			{
				foreach (StairPlanPoint item in stair2DRebarConfig_1.CustomDcnSectionPointsLocal)
				{
					if (item != null)
					{
						KhHc7BZ8DET.Add(new StairPlanPoint(item.X, item.Y));
					}
				}
			}
			c4Ac7bO9RJV.Clear();
			if (stair2DRebarConfig_1.CustomDcnSegments != null)
			{
				foreach (Stair2DDcnSegment customDcnSegment in stair2DRebarConfig_1.CustomDcnSegments)
				{
					if (customDcnSegment != null)
					{
						c4Ac7bO9RJV.Add(customDcnSegment.Clone());
					}
				}
			}
			CuIc8D5uTEZ(Stair2DSectionScaleCombo, stair2DRebarConfig_1.SectionScale);
			CuIc8D5uTEZ(Stair2DPlanScaleCombo, stair2DRebarConfig_1.PlanScale);
			if (Stair2DShowPlanCheck != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)Stair2DShowPlanCheck).IsChecked = stair2DRebarConfig_1.ShowPlanView;
			}
			if (Stair2DShowDcnCheck != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)Stair2DShowDcnCheck).IsChecked = stair2DRebarConfig_1.ShowBeamSection;
			}
			if (Stair2DShowBomCheck != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)Stair2DShowBomCheck).IsChecked = stair2DRebarConfig_1.ShowScheduleTable;
			}
			if (Stair2DStairNameBox != null && !string.IsNullOrWhiteSpace(stair2DRebarConfig_1.StairName))
			{
				Stair2DStairNameBox.Text = stair2DRebarConfig_1.StairName;
			}
			if (Stair2DElevStartBox != null)
			{
				Stair2DElevStartBox.Text = ((stair2DRebarConfig_1.BottomElevM < 0.0) ? $"{stair2DRebarConfig_1.BottomElevM:0.000}" : $"+{stair2DRebarConfig_1.BottomElevM:0.000}");
			}
			sfNc1AoYkEO.Clear();
			sUwc1FH9aWi.Clear();
			if (stair2DRebarConfig_1.BlockOffsetsMm != null)
			{
				foreach (KeyValuePair<string, StairPlanPoint> item2 in stair2DRebarConfig_1.BlockOffsetsMm)
				{
					if (item2.Value != null)
					{
						sfNc1AoYkEO[item2.Key] = item2.Value.X;
						sUwc1FH9aWi[item2.Key] = item2.Value.Y;
					}
				}
			}
			FCuc1YkuiP8.Clear();
			if (stair2DRebarConfig_1.PlanElementOffsetsMm != null)
			{
				foreach (KeyValuePair<string, StairPlanPoint> item3 in stair2DRebarConfig_1.PlanElementOffsetsMm)
				{
					if (item3.Value != null)
					{
						FCuc1YkuiP8[item3.Key] = new StairPlanPoint(item3.Value.X, item3.Value.Y);
					}
				}
			}
			WkDc8PkqIqn();
			SrUc1djuSxj.Clear();
			if (stair2DRebarConfig_1.TagOffsetsMm != null)
			{
				foreach (KeyValuePair<string, StairPlanPoint> item4 in stair2DRebarConfig_1.TagOffsetsMm)
				{
					if (item4.Value != null)
					{
						SrUc1djuSxj[item4.Key] = new StairPlanPoint(item4.Value.X, item4.Value.Y);
					}
				}
			}
			VVNc1pEMt1K.Clear();
			if (stair2DRebarConfig_1.TagPickOverridesMm != null)
			{
				foreach (KeyValuePair<string, StairPlanPoint> item5 in stair2DRebarConfig_1.TagPickOverridesMm)
				{
					if (item5.Value != null)
					{
						VVNc1pEMt1K[item5.Key] = new StairPlanPoint(item5.Value.X, item5.Value.Y);
					}
				}
			}
			QjZc1tEEVF3.Clear();
			if (stair2DRebarConfig_1.HiddenTagKeys != null)
			{
				foreach (string hiddenTagKey in stair2DRebarConfig_1.HiddenTagKeys)
				{
					if (!string.IsNullOrWhiteSpace(hiddenTagKey))
					{
						QjZc1tEEVF3.Add(hiddenTagKey);
					}
				}
			}
			bhgc1zvopYC.Clear();
			if (stair2DRebarConfig_1.CustomTags != null)
			{
				foreach (Stair2DCustomTagItem customTag in stair2DRebarConfig_1.CustomTags)
				{
					if (customTag != null)
					{
						bhgc1zvopYC.Add(customTag.Clone());
					}
				}
			}
			pmZc7VME1EC.Clear();
			if (stair2DRebarConfig_1.CustomDims != null)
			{
				foreach (Stair2DCustomDimItem customDim in stair2DRebarConfig_1.CustomDims)
				{
					if (customDim != null)
					{
						pmZc7VME1EC.Add(customDim.Clone());
					}
				}
			}
			L6Kc7nNV0SK.Clear();
			if (stair2DRebarConfig_1.DimOffsetsMm != null)
			{
				foreach (KeyValuePair<string, double> item6 in stair2DRebarConfig_1.DimOffsetsMm)
				{
					L6Kc7nNV0SK[item6.Key] = item6.Value;
				}
			}
			sOic7sADlct.Clear();
			if (stair2DRebarConfig_1.HiddenDimKeys != null)
			{
				foreach (string hiddenDimKey in stair2DRebarConfig_1.HiddenDimKeys)
				{
					if (!string.IsNullOrWhiteSpace(hiddenDimKey))
					{
						sOic7sADlct.Add(hiddenDimKey);
					}
				}
			}
			JDTc7aNGj4d.Clear();
			if (stair2DRebarConfig_1.RebarItemOverrides == null)
			{
				return;
			}
			foreach (KeyValuePair<string, Stair2DRebarItemOverride> rebarItemOverride in stair2DRebarConfig_1.RebarItemOverrides)
			{
				if (rebarItemOverride.Value != null)
				{
					JDTc7aNGj4d[rebarItemOverride.Key] = rebarItemOverride.Value.Clone();
				}
			}
		}
		finally
		{
			rrpc7zTR3wq = false;
		}
	}

	private void WkDc8PkqIqn()
	{
		bool flag = rrpc7zTR3wq;
		rrpc7zTR3wq = true;
		try
		{
			StairPlanPoint stairPlanPoint = ((FCuc1YkuiP8.TryGetValue("BEAM_DCN", out var value) && value != null) ? value : new StairPlanPoint(0.0, 0.0));
			StairPlanPoint stairPlanPoint2 = ((!FCuc1YkuiP8.TryGetValue("BEAM_DCT", out var value2) || value2 == null) ? new StairPlanPoint(0.0, 0.0) : value2);
			StairPlanPoint stairPlanPoint3 = ((!FCuc1YkuiP8.TryGetValue("BEAM_DDT", out var value3) || value3 == null) ? new StairPlanPoint(0.0, 0.0) : value3);
			if (Stair2DDcnOffXBox != null)
			{
				Stair2DDcnOffXBox.Text = Math.Round(stairPlanPoint.X, 0).ToString(CultureInfo.InvariantCulture);
			}
			if (Stair2DDcnOffYBox != null)
			{
				Stair2DDcnOffYBox.Text = Math.Round(stairPlanPoint.Y, 0).ToString(CultureInfo.InvariantCulture);
			}
			if (Stair2DDctOffXBox != null)
			{
				Stair2DDctOffXBox.Text = Math.Round(stairPlanPoint2.X, 0).ToString(CultureInfo.InvariantCulture);
			}
			if (Stair2DDctOffYBox != null)
			{
				Stair2DDctOffYBox.Text = Math.Round(stairPlanPoint2.Y, 0).ToString(CultureInfo.InvariantCulture);
			}
			if (Stair2DDdtOffXBox != null)
			{
				Stair2DDdtOffXBox.Text = Math.Round(stairPlanPoint3.X, 0).ToString(CultureInfo.InvariantCulture);
			}
			if (Stair2DDdtOffYBox != null)
			{
				Stair2DDdtOffYBox.Text = Math.Round(stairPlanPoint3.Y, 0).ToString(CultureInfo.InvariantCulture);
			}
		}
		finally
		{
			rrpc7zTR3wq = flag;
		}
	}

	private static void pIpc8RVjXUZ(object object_16, string string_30)
	{
		if (object_16 == null || string.IsNullOrWhiteSpace(string_30))
		{
			return;
		}
		int num = 0;
		while (true)
		{
			if (num >= ((ItemsControl)object_16).Items.Count)
			{
				return;
			}
			if (!(((ItemsControl)object_16).Items[num] is ComboBoxItem { Tag: not null } comboBoxItem) || !string.Equals(comboBoxItem.Tag.ToString(), string_30, StringComparison.OrdinalIgnoreCase))
			{
				num++;
				continue;
			}
			break;
		}
		((Selector)object_16).SelectedIndex = num;
	}

	private static int fyac8J5ZCtH(object object_16, int int_11)
	{
		if (object_16 != null)
		{
			if (((System.Windows.Controls.ComboBox)object_16).IsEditable && !string.IsNullOrWhiteSpace(((System.Windows.Controls.ComboBox)object_16).Text))
			{
				string text = ((System.Windows.Controls.ComboBox)object_16).Text.Trim();
				int num = text.IndexOf(':');
				if (num < 0 || num + 1 >= text.Length)
				{
					if (text.StartsWith("1/", StringComparison.OrdinalIgnoreCase) && text.Length > 2)
					{
						text = text.Substring(2).Trim();
					}
				}
				else
				{
					text = text.Substring(num + 1).Trim();
				}
				if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result >= 2 && result <= 1000)
				{
					return result;
				}
			}
			if (!(((Selector)object_16).SelectedItem is ComboBoxItem { Tag: not null } comboBoxItem) || !int.TryParse(comboBoxItem.Tag.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
			{
				return int_11;
			}
			return result2;
		}
		return int_11;
	}

	private static void CuIc8D5uTEZ(object object_16, int int_11)
	{
		if (object_16 == null)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			if (num >= ((ItemsControl)object_16).Items.Count)
			{
				if (((System.Windows.Controls.ComboBox)object_16).IsEditable && int_11 > 0)
				{
					((Selector)object_16).SelectedIndex = -1;
					((System.Windows.Controls.ComboBox)object_16).Text = $"1:{int_11}";
				}
				return;
			}
			if (!(((ItemsControl)object_16).Items[num] is ComboBoxItem { Tag: not null } comboBoxItem) || !int.TryParse(comboBoxItem.Tag.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result != int_11)
			{
				num++;
				continue;
			}
			break;
		}
		((Selector)object_16).SelectedIndex = num;
	}

	private void ikZc8bbfSRT(object sender, RoutedEventArgs e)
	{
		if (rrpc7zTR3wq || POIcuuwQNlB)
		{
			return;
		}
		if (sender is System.Windows.Controls.ComboBox { IsEditable: not false } comboBox)
		{
			int value = fyac8J5ZCtH(comboBox, 25);
			if (!comboBox.Text.StartsWith("1:", StringComparison.OrdinalIgnoreCase))
			{
				comboBox.Text = $"1:{value}";
			}
		}
		object mainTabControl = MainTabControl;
		if (mainTabControl != null && ((Selector)mainTabControl).SelectedIndex == 1)
		{
			ThFc5I38UGs(hO1cSnhc9D7());
		}
	}

	private void PMCc8vcVLGQ(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key != 6 || rrpc7zTR3wq || POIcuuwQNlB)
		{
			return;
		}
		if (sender is System.Windows.Controls.ComboBox { IsEditable: not false } comboBox)
		{
			int value = fyac8J5ZCtH(comboBox, 25);
			if (!comboBox.Text.StartsWith("1:", StringComparison.OrdinalIgnoreCase))
			{
				comboBox.Text = $"1:{value}";
			}
		}
		object mainTabControl = MainTabControl;
		if (mainTabControl != null && ((Selector)mainTabControl).SelectedIndex == 1)
		{
			ThFc5I38UGs(hO1cSnhc9D7());
		}
	}

	private void Mh1c8BhJoh4(object sender, SelectionChangedEventArgs e)
	{
		if (!rrpc7zTR3wq && !POIcuuwQNlB)
		{
			object mainTabControl = MainTabControl;
			if (mainTabControl != null && ((Selector)mainTabControl).SelectedIndex == 1)
			{
				ThFc5I38UGs(hO1cSnhc9D7());
			}
		}
	}

	private void RoCc8GPm1mX(object sender, SelectionChangedEventArgs e)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (rrpc7zTR3wq || POIcuuwQNlB)
		{
			return;
		}
		S48c1crPZFm = 1.0;
		My1c1Tkl3om = default;
		bool flag = string.Equals(Kquc8fHA0K5(), "REBAR_3D", StringComparison.OrdinalIgnoreCase);
		HRfc8wci3nH(flag, bool_36: false);
		object mainTabControl = MainTabControl;
		if (mainTabControl != null && ((Selector)mainTabControl).SelectedIndex == 1 && !flag)
		{
			ThFc5I38UGs(hO1cSnhc9D7());
			if (StatusFooter != null && ((Selector)Stair2DViewFocusCombo)?.SelectedItem is ComboBoxItem comboBoxItem)
			{
				StatusFooter.StatusText = $"Đang xem: {comboBoxItem.Content} (Kéo thả điều chỉnh Dầm/Cột/Lưới/Mặt cắt/Tag sẽ tự động lưu vào Sheet tổng).";
			}
		}
	}

	private void YgMc8hk8I4C(object sender, RoutedEventArgs e)
	{
		bool flag = Stair2DRebar3DPanel != null && ((UIElement)Stair2DRebar3DPanel).Visibility == System.Windows.Visibility.Visible;
		HRfc8wci3nH(!flag, bool_36: true);
	}

	private void HRfc8wci3nH(bool bool_35, bool bool_36)
	{
		if (Stair2DRebar3DPanel == null)
		{
			return;
		}
		if (bool_35)
		{
			string a = Kquc8fHA0K5();
			if (!string.Equals(a, "REBAR_3D", StringComparison.OrdinalIgnoreCase))
			{
				m7gcOZZojKH = a;
			}
			if (bool_36 && Stair2DViewFocusCombo != null)
			{
				rrpc7zTR3wq = true;
				try
				{
					pIpc8RVjXUZ(Stair2DViewFocusCombo, "REBAR_3D");
				}
				finally
				{
					rrpc7zTR3wq = false;
				}
			}
			((UIElement)Stair2DRebar3DPanel).Visibility = System.Windows.Visibility.Visible;
			if (Stair2DPreviewCanvas != null)
			{
				((UIElement)Stair2DPreviewCanvas).Visibility = System.Windows.Visibility.Collapsed;
			}
			if (Stair2DRebar3DToggleButton != null)
			{
				((FrameworkElement)Stair2DRebar3DToggleButton).Style = TryFindResource("PrimaryButtonStyle") as Style;
			}
			if (Stair2DRebar3DToggleText != null)
			{
				Stair2DRebar3DToggleText.Text = "Về 2D";
			}
			D1ec8X876Xg(hO1cSnhc9D7(), bool_35: true);
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Đang xem 3D Thép cầu thang — Xoay: chuột trái | Pan: chuột giữa/phải | Zoom: lăn chuột | Nháy đúp: vừa khung.";
			}
			return;
		}
		if (bool_36 && Stair2DViewFocusCombo != null && string.Equals(Kquc8fHA0K5(), "REBAR_3D", StringComparison.OrdinalIgnoreCase))
		{
			rrpc7zTR3wq = true;
			try
			{
				pIpc8RVjXUZ(Stair2DViewFocusCombo, (!string.IsNullOrWhiteSpace(m7gcOZZojKH)) ? m7gcOZZojKH : "SHEET");
			}
			finally
			{
				rrpc7zTR3wq = false;
			}
		}
		((UIElement)Stair2DRebar3DPanel).Visibility = System.Windows.Visibility.Collapsed;
		if (Stair2DPreviewCanvas != null)
		{
			((UIElement)Stair2DPreviewCanvas).Visibility = System.Windows.Visibility.Visible;
		}
		if (Stair2DRebar3DToggleButton != null)
		{
			((FrameworkElement)Stair2DRebar3DToggleButton).Style = TryFindResource("DefaultButtonStyle") as Style;
		}
		if (Stair2DRebar3DToggleText != null)
		{
			Stair2DRebar3DToggleText.Text = "3D Thép";
		}
		ThFc5I38UGs(hO1cSnhc9D7());
	}

	private void MNEc8QyyDDJ(object sender, RoutedEventArgs e)
	{
		if (!rrpc7zTR3wq && !POIcuuwQNlB && Stair2DRebar3DPanel != null && ((UIElement)Stair2DRebar3DPanel).Visibility == System.Windows.Visibility.Visible)
		{
			D1ec8X876Xg(hO1cSnhc9D7());
		}
	}

	private void SyPc86Jl3yx(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: string tag })
		{
			StairRebar3DView?.K7XiF08GpDe(tag);
		}
	}

	private void ajdc8rWsD5Z(object sender, RoutedEventArgs e)
	{
		StairRebar3DView?.rGSiFX2lXQY();
	}

	private void D1ec8X876Xg(StairLayout stairLayout_0, bool bool_35 = false)
	{
		if (StairRebar3DView == null || stairLayout_0 == null)
		{
			return;
		}
		try
		{
			bool bool_36 = ((System.Windows.Controls.Primitives.ToggleButton)Stair3DColorByBarCheck)?.IsChecked.GetValueOrDefault() ?? false;
			object stair3DShowConcreteCheck = Stair3DShowConcreteCheck;
			bool flag = stair3DShowConcreteCheck == null || ((System.Windows.Controls.Primitives.ToggleButton)stair3DShowConcreteCheck).IsChecked != false;
			object stair3DShowMainRebarCheck = Stair3DShowMainRebarCheck;
			bool bool_37 = stair3DShowMainRebarCheck == null || ((System.Windows.Controls.Primitives.ToggleButton)stair3DShowMainRebarCheck).IsChecked != false;
			object stair3DShowDistRebarCheck = Stair3DShowDistRebarCheck;
			bool bool_38 = stair3DShowDistRebarCheck == null || ((System.Windows.Controls.Primitives.ToggleButton)stair3DShowDistRebarCheck).IsChecked != false;
			object stair3DShowBeamRebarCheck = Stair3DShowBeamRebarCheck;
			bool bool_39 = stair3DShowBeamRebarCheck == null || ((System.Windows.Controls.Primitives.ToggleButton)stair3DShowBeamRebarCheck).IsChecked != false;
			List<y4WFt8hVSl38KSfX1kV6> list = NCbcWya8Qit(stairLayout_0);
			List<StairRebar3DGenerator.ocZZCshL4A5m0RsgjkAs> list2 = StairRebar3DGenerator.sQrcgBMCkZh(stairLayout_0, out var int_, out var int_2, out var int_3);
			double iOlhHD7KKmG = double.MaxValue;
			double ONKhHvFI8wS = double.MaxValue;
			double SmGhHGfLTNy = double.MaxValue;
			double x3OhHbnhQbk = double.MinValue;
			double FhChHBbyC6X = double.MinValue;
			double kHyhHhWTVyU = double.MinValue;
			foreach (y4WFt8hVSl38KSfX1kV6 item in list)
			{
				if (item.Vertices == null)
				{
					continue;
				}
				foreach (fncZTohVg8O99guJsG9K vertex in item.Vertices)
				{
					bhXcuRVAAcT(vertex.X, vertex.Y, vertex.Z);
				}
			}
			foreach (StairRebar3DGenerator.ocZZCshL4A5m0RsgjkAs item2 in list2)
			{
				if (item2?.PointsMm == null)
				{
					continue;
				}
				foreach (XYZ item3 in item2.PointsMm)
				{
					bhXcuRVAAcT(item3.X, item3.Y, item3.Z);
				}
			}
			Vector3D vector3D = ((iOlhHD7KKmG >= x3OhHbnhQbk) ? new Vector3D(0.0, 0.0, 0.0) : new Vector3D(-0.5 * (iOlhHD7KKmG + x3OhHbnhQbk), -0.5 * (ONKhHvFI8wS + FhChHBbyC6X), -0.5 * (SmGhHGfLTNy + kHyhHhWTVyU)));
			Model3DGroup model3DGroup = new Model3DGroup();
			V5qc82L3aUS(model3DGroup, list2, vector3D, bool_36, bool_37, bool_38, bool_39);
			if (flag)
			{
				SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(62, 120, 175, 215));
				((Freezable)solidColorBrush).Freeze();
				DiffuseMaterial diffuseMaterial = new DiffuseMaterial(solidColorBrush);
				((Freezable)diffuseMaterial).Freeze();
				MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
				foreach (y4WFt8hVSl38KSfX1kV6 item4 in list)
				{
					if (item4.Vertices == null || item4.Vertices.Count < 3 || HvmcWwOw7ms(item4.BaseColor) || WdTcWQUL499(item4.BaseColor))
					{
						continue;
					}
					List<int> list3 = bKQcW0VCDKE(item4.Vertices);
					if (list3.Count < 3)
					{
						continue;
					}
					int count = meshGeometry3D.Positions.Count;
					foreach (fncZTohVg8O99guJsG9K vertex2 in item4.Vertices)
					{
						meshGeometry3D.Positions.Add(new Point3D(vertex2.X, vertex2.Y, vertex2.Z) + vector3D);
					}
					foreach (int item5 in list3)
					{
						meshGeometry3D.TriangleIndices.Add(count + item5);
					}
				}
				if (meshGeometry3D.Positions.Count >= 3 && meshGeometry3D.TriangleIndices.Count >= 3)
				{
					((Freezable)meshGeometry3D).Freeze();
					GeometryModel3D geometryModel3D = new GeometryModel3D(meshGeometry3D, diffuseMaterial)
					{
						BackMaterial = diffuseMaterial
					};
					((Freezable)geometryModel3D).Freeze();
					model3DGroup.Children.Add(geometryModel3D);
				}
			}
			((Freezable)model3DGroup).Freeze();
			bool flag2 = StairRebar3DView.Scene == null;
			StairRebar3DView.Scene = model3DGroup;
			if (bool_35 | flag2)
			{
				StairRebar3DView.rGSiFX2lXQY();
			}
			if (StairRebar3DInfoText != null)
			{
				StairRebar3DInfoText.Text = $"Thép dọc: {int_} thanh · Thép phân bố: {int_2} thanh · Thép Dầm DCN: {int_3} thanh";
			}
			void bhXcuRVAAcT(double double_19, double double_20, double double_21)
			{
				if (!(double_19 >= iOlhHD7KKmG))
				{
					iOlhHD7KKmG = double_19;
				}
				if (!(double_19 <= x3OhHbnhQbk))
				{
					x3OhHbnhQbk = double_19;
				}
				if (!(double_20 >= ONKhHvFI8wS))
				{
					ONKhHvFI8wS = double_20;
				}
				if (!(double_20 <= FhChHBbyC6X))
				{
					FhChHBbyC6X = double_20;
				}
				if (!(double_21 >= SmGhHGfLTNy))
				{
					SmGhHGfLTNy = double_21;
				}
				if (double_21 > kHyhHhWTVyU)
				{
					kHyhHhWTVyU = double_21;
				}
			}
		}
		catch (Exception ex)
		{
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Lỗi dựng cảnh 3D Thép cầu thang: " + ex.Message;
			}
		}
	}

	private static void KcRc80JVmGV(Freezable freezable_0, StairLayout stairLayout_0, Vector3D vector3D_0, bool bool_35, bool bool_36, bool bool_37, bool bool_38)
	{
		if (freezable_0 == null || stairLayout_0 == null || freezable_0.IsFrozen)
		{
			return;
		}
		try
		{
			List<StairRebar3DGenerator.ocZZCshL4A5m0RsgjkAs> ireadOnlyList_ = StairRebar3DGenerator.sQrcgBMCkZh(stairLayout_0, out var _, out var _, out var _);
			V5qc82L3aUS(freezable_0, ireadOnlyList_, vector3D_0, bool_35, bool_36, bool_37, bool_38);
		}
		catch
		{
		}
	}

	private static void V5qc82L3aUS(object object_16, IReadOnlyList<StairRebar3DGenerator.ocZZCshL4A5m0RsgjkAs> ireadOnlyList_0, Vector3D vector3D_0, bool bool_35, bool bool_36, bool bool_37, bool bool_38)
	{
		if (object_16 == null || ((Freezable)object_16).IsFrozen || ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
		{
			return;
		}
		Stair3DPreviewBuilder stair3DPreviewBuilder2 = new Stair3DPreviewBuilder
		{
			Offset = vector3D_0
		};
		foreach (StairRebar3DGenerator.ocZZCshL4A5m0RsgjkAs item in ireadOnlyList_0)
		{
			if (item?.PointsMm != null && item.PointsMm.Count >= 2 && (!item.IsBeamRebar || bool_38) && (!item.IsDistribution || bool_37) && (item.IsBeamRebar || item.IsDistribution || bool_36))
			{
				System.Windows.Media.Color color_;
				if (bool_35 && item.Mark > 0)
				{
					color_ = pmNcOPtqU1j[(item.Mark - 1) % pmNcOPtqU1j.Length];
				}
				else if (item.IsBeamRebar)
				{
					color_ = ((!item.IsStirrup) ? System.Windows.Media.Color.FromRgb(0, 230, 118) : System.Windows.Media.Color.FromRgb(byte.MaxValue, 193, 7));
				}
				else if (item.IsDistribution)
				{
					color_ = System.Windows.Media.Color.FromRgb(byte.MaxValue, 0, byte.MaxValue);
				}
				else if (item.IsStirrup)
				{
					color_ = System.Windows.Media.Color.FromRgb(byte.MaxValue, 215, 0);
				}
				else
				{
					color_ = ((!item.IsTopLayer) ? System.Windows.Media.Color.FromRgb(0, 191, byte.MaxValue) : System.Windows.Media.Color.FromRgb(byte.MaxValue, 69, 0));
				}
				double double_ = Math.Max(4.0, item.DiameterMm * 0.65);
				for (int i = 0; i + 1 < item.PointsMm.Count; i++)
				{
					XYZ xYZ = item.PointsMm[i];
					XYZ xYZ2 = item.PointsMm[i + 1];
					stair3DPreviewBuilder2.XTpiFRB1wED(new Point3D(xYZ.X, xYZ.Y, xYZ.Z), new Point3D(xYZ2.X, xYZ2.Y, xYZ2.Z), double_, color_, 6);
				}
			}
		}
		Model3DGroup model3DGroup = stair3DPreviewBuilder2.fHdiFDcuUsY();
		for (int j = 0; j < model3DGroup.Children.Count; j++)
		{
			if (model3DGroup.Children[j] is GeometryModel3D value)
			{
				((Model3DGroup)object_16).Children.Add(value);
			}
		}
	}

	private string Kquc8fHA0K5()
	{
		if (((Selector)Stair2DViewFocusCombo)?.SelectedItem is ComboBoxItem { Tag: not null } comboBoxItem)
		{
			return comboBoxItem.Tag.ToString();
		}
		return "SHEET";
	}

	private bool LI5c8Iekg2j()
	{
		string text = Kquc8fHA0K5();
		if (!string.IsNullOrWhiteSpace(text))
		{
			return string.Equals(text, "SHEET", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private void Pn1c8ynMSgh(UIApplication uiapplication_1)
	{
		if (Stair2DRevitSectionCombo == null)
		{
			return;
		}
		try
		{
			Document document = uiapplication_1?.ActiveUIDocument?.Document;
			List<ysFomchVKQRJyGcbh42t> list = new List<ysFomchVKQRJyGcbh42t>
			{
				new ysFomchVKQRJyGcbh42t
				{
					ViewId = ElementId.InvalidElementId,
					DisplayName = "[View hiện hành trong Revit]"
				}
			};
			int num = 0;
			if (document != null)
			{
				long num2 = uiapplication_1?.ActiveUIDocument?.ActiveView?.Id?.bqynAg4Pog4() ?? (-1);
				List<ViewSection> list2 = (from ViewSection v in new FilteredElementCollector(document).OfClass(typeof(ViewSection))
					where v != null && !v.IsTemplate
					select v).OrderBy((ViewSection v) => v.Name, StringComparer.OrdinalIgnoreCase).ToList();
				int num3 = -1;
				for (int num4 = 0; num4 < list2.Count; num4++)
				{
					ViewSection viewSection = list2[num4];
					list.Add(new ysFomchVKQRJyGcbh42t
					{
						ViewId = viewSection.Id,
						DisplayName = $"{viewSection.Name} (TL 1:{viewSection.Scale})"
					});
					int num5 = list.Count - 1;
					if (viewSection.Id.bqynAg4Pog4() == num2)
					{
						num = num5;
					}
					if (num3 < 0 && (viewSection.Name.IndexOf("THANG", StringComparison.OrdinalIgnoreCase) >= 0 || viewSection.Name.IndexOf("ST", StringComparison.OrdinalIgnoreCase) >= 0 || viewSection.Name.IndexOf("CT", StringComparison.OrdinalIgnoreCase) >= 0))
					{
						num3 = num5;
					}
				}
				if (num == 0 && num3 > 0)
				{
					num = num3;
				}
			}
			((ItemsControl)Stair2DRevitSectionCombo).ItemsSource = list;
			((Selector)Stair2DRevitSectionCombo).SelectedIndex = Math.Max(0, Math.Min(num, list.Count - 1));
		}
		catch
		{
		}
	}

	private void ciBc8S8EiPc(object sender, RoutedEventArgs e)
	{
		MZhcym4SOGJ();
		ysFomchVKQRJyGcbh42t ysFomchVKQRJyGcbh42t2 = ((Selector)Stair2DRevitSectionCombo)?.SelectedItem as ysFomchVKQRJyGcbh42t;
		if (ysFomchVKQRJyGcbh42t2 == null || ysFomchVKQRJyGcbh42t2.ViewId == null || ysFomchVKQRJyGcbh42t2.ViewId == ElementId.InvalidElementId)
		{
			Pn1c8ynMSgh(iktcOVEuLeN);
			ysFomchVKQRJyGcbh42t2 = ((Selector)Stair2DRevitSectionCombo)?.SelectedItem as ysFomchVKQRJyGcbh42t;
		}
		if (ysFomchVKQRJyGcbh42t2 == null || ysFomchVKQRJyGcbh42t2.ViewId == null || ysFomchVKQRJyGcbh42t2.ViewId == ElementId.InvalidElementId)
		{
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Hãy chọn 1 View Mặt cắt cụ thể trong danh sách 'View MC Revit' để mở.";
			}
			return;
		}
		EPjcuwwScGQ.TargetViewIdToActivate = ysFomchVKQRJyGcbh42t2.ViewId;
		EPjcuwwScGQ.ActionMode = StairFamilyHandlerAction.ActivateRevitView;
		if (StatusFooter != null)
		{
			StatusFooter.StatusText = "Đang mở View Mặt cắt '" + ysFomchVKQRJyGcbh42t2.DisplayName + "' trong Revit...";
		}
		q2VcuQ6yZjC.Raise();
	}

	private void wutc8W1mTrN(object sender, RoutedEventArgs e)
	{
		MZhcym4SOGJ();
		Fqwc87xdaE6();
		ysFomchVKQRJyGcbh42t ysFomchVKQRJyGcbh42t2 = ((Selector)Stair2DRevitSectionCombo)?.SelectedItem as ysFomchVKQRJyGcbh42t;
		StairFamilyHandler ePjcuwwScGQ = EPjcuwwScGQ;
		object obj;
		if (ysFomchVKQRJyGcbh42t2 == null)
		{
			obj = null;
		}
		else
		{
			obj = ysFomchVKQRJyGcbh42t2.ViewId;
			if (obj != null)
			{
				goto IL_002d;
			}
		}
		obj = ElementId.InvalidElementId;
		goto IL_002d;
		IL_002d:
		ePjcuwwScGQ.TargetViewIdToActivate = (ElementId)obj;
		EPjcuwwScGQ.ActionMode = StairFamilyHandlerAction.PickDcnProfileInRevit;
		if (StatusFooter != null)
		{
			StatusFooter.StatusText = "Chuyển sang màn hình Revit: Click lần lượt các điểm P1 → P2 → P3... tạo đường trục Dầm chiếu nghỉ trên Mặt cắt (ESC để kết thúc).";
		}
		q2VcuQ6yZjC.Raise();
	}

	private void JpRc882goD9(List<Stair2DDcnSegment> list_14, string string_30)
	{
		if (list_14 != null && list_14.Count > 0)
		{
			c4Ac7bO9RJV.Clear();
			foreach (Stair2DDcnSegment item in list_14)
			{
				if (item != null)
				{
					c4Ac7bO9RJV.Add(item.Clone());
				}
			}
			rrpc7zTR3wq = true;
			try
			{
				pIpc8RVjXUZ(Stair2DDcnProfileModeCombo, "CUSTOM");
			}
			finally
			{
				rrpc7zTR3wq = false;
			}
			object mainTabControl = MainTabControl;
			if (mainTabControl != null && ((Selector)mainTabControl).SelectedIndex == 1)
			{
				ThFc5I38UGs(hO1cSnhc9D7());
			}
		}
		if (StatusFooter != null && !string.IsNullOrWhiteSpace(string_30))
		{
			StatusFooter.StatusText = string_30;
		}
	}

	private void iyYc853i8Rn(object sender, RoutedEventArgs e)
	{
		if (iBUc7XKljYa)
		{
			if (oZyc70VP3cW.Count < 2)
			{
				Fqwc87xdaE6();
			}
			else
			{
				tH8c8uDvnag();
			}
			return;
		}
		R5uc8dqMQ7A();
		eCcc8tRPV1w();
		EUjc5VRLWEf();
		ibPc8oQKVYf();
		iBUc7XKljYa = true;
		oZyc70VP3cW.Clear();
		yHTc726xWyr = null;
		PiXc7fuBIBR = null;
		tJqc7I030Za = null;
		X8Oc7ygZu86 = 0;
		VwGc7S9o2HU = string.Empty;
		NhWc7WK3nM9.Clear();
		Wbxc78u5gNs.Clear();
		DnGc75WRGXg = null;
		if (PickDcnOnCanvasButton != null)
		{
			((FrameworkElement)PickDcnOnCanvasButton).Style = TryFindResource("PrimaryButtonStyle") as Style;
		}
		if (PickDcnOnCanvasButtonText != null)
		{
			PickDcnOnCanvasButtonText.Text = "Xong (Enter)";
		}
		if (Stair2DPreviewCanvas != null)
		{
			((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.Cross;
			((UIElement)Stair2DPreviewCanvas).Focusable = true;
			((UIElement)Stair2DPreviewCanvas).Focus();
		}
		if (StatusFooter != null)
		{
			StatusFooter.StatusText = "Vẽ Dầm DCN trên MC: Bắt điểm END/MID/INT/PERP/PAR/GRID | Shift: Khóa ngang-đứng | Ctrl+Click cạnh: Chép đoạn | Gõ số: Nhập L (mm) | Backspace: Undo | Enter/Chuột phải: Hoàn tất.";
		}
		OOgc58Gw3W2();
	}

	private void tH8c8uDvnag()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		if (oZyc70VP3cW.Count >= 2)
		{
			List<Point> list = new List<Point>(oZyc70VP3cW);
			List<Point> list2 = new List<Point>(list.Count) { list[0] };
			for (int i = 1; i < list.Count; i++)
			{
				Vector val = list[i] - list2[list2.Count - 1];
				if (val.Length >= 5.0)
				{
					list2.Add(list[i]);
				}
			}
			if (list2.Count >= 2)
			{
				Point val2 = list2[list2.Count - 1];
				double x = val2.X;
				val2 = list2[0];
				if (x < val2.X)
				{
					list2.Reverse();
				}
				ItEc5jRTWXZ(list2[0], out var string_, out var point_, out var _);
				double num = Math.Max(150.0, t0Ycy6Gpti2(((LabeledTextBox)LandingBeamWidthBox)?.Text, 200.0));
				double num2 = Math.Max(200.0, t0Ycy6Gpti2(((LabeledTextBox)LandingBeamHeightBox)?.Text, 300.0));
				List<Stair2DDcnSegment> list3 = new List<Stair2DDcnSegment>();
				Point val3 = list2[0];
				for (int j = 1; j < list2.Count; j++)
				{
					Point val4 = list2[j];
					double value = Math.Round(val4.X - val3.X);
					double num3 = Math.Round(val4.Y - val3.Y);
					if (Math.Abs(value) >= 5.0 || !(Math.Abs(num3) < 5.0))
					{
						double horizontalLengthMm = ((Math.Abs(value) >= 5.0) ? Math.Abs(value) : 0.0);
						list3.Add(new Stair2DDcnSegment
						{
							HorizontalLengthMm = horizontalLengthMm,
							ElevationDeltaMm = num3,
							WidthMm = num,
							HeightMm = num2
						});
						val3 = val4;
					}
				}
				Fqwc87xdaE6();
				if (list3.Count <= 0)
				{
					return;
				}
				ijWc5nZT2TP();
				c4Ac7bO9RJV.Clear();
				c4Ac7bO9RJV.AddRange(list3);
				m3pc7vWda1f = ((string_ != null && string_.StartsWith("MC_", StringComparison.OrdinalIgnoreCase)) ? string_ : string.Empty);
				KhHc7BZ8DET.Clear();
				foreach (Point item in list2)
				{
					Point current = item;
					KhHc7BZ8DET.Add(new StairPlanPoint(Math.Round(current.X - point_.X, 1), Math.Round(current.Y - point_.Y, 1)));
				}
				eF3c81LDycs(list3, num, num2);
				rrpc7zTR3wq = true;
				try
				{
					pIpc8RVjXUZ(Stair2DDcnProfileModeCombo, "CUSTOM");
				}
				finally
				{
					rrpc7zTR3wq = false;
				}
				ThFc5I38UGs(hO1cSnhc9D7());
				if (StatusFooter != null)
				{
					StatusFooter.StatusText = $"Đã tạo biên dạng Dầm chiếu nghỉ (DCN) gồm {list3.Count} đoạn đúng 100% theo vị trí điểm Pick trên Mặt cắt.";
				}
			}
			else
			{
				Fqwc87xdaE6();
			}
		}
		else
		{
			Fqwc87xdaE6();
		}
	}

	private void eF3c81LDycs(List<Stair2DDcnSegment> list_14, double double_19, double double_20)
	{
		if (AcNcOlVH2fe == null || AcNcOlVH2fe.Count == 0 || list_14 == null || list_14.Count == 0)
		{
			return;
		}
		double uxDhHrSmp9C = list_14.Sum((Stair2DDcnSegment s) => Math.Max(0.0, s.HorizontalLengthMm));
		double pavhH6uey8F = list_14.Sum((Stair2DDcnSegment s) => s.ElevationDeltaMm);
		if (!(uxDhHrSmp9C >= 50.0))
		{
			return;
		}
		StairLandingBeam stairLandingBeam = AcNcOlVH2fe.OrderBy((StairLandingBeam b) =>
		{
			List<StairPlanPoint> list3 = b.BuildTopPolyline();
			double num10 = Math.Abs(((list3 != null && list3.Count >= 2) ? Math.Abs(list3[list3.Count - 1].Y - list3[0].Y) : 0.0) - Math.Abs(pavhH6uey8F));
			double num11 = Math.Abs(b.LengthMm - uxDhHrSmp9C);
			return num10 * 2.0 + num11;
		}).FirstOrDefault();
		if (stairLandingBeam == null)
		{
			return;
		}
		List<StairPlanPoint> list = stairLandingBeam.BuildTopPolyline();
		double num = ((list != null && list.Count > 0) ? list[0].Y : stairLandingBeam.StructureTopMm);
		double num2 = ((list != null && list.Count > 0) ? list[list.Count - 1].Y : stairLandingBeam.StructureTopMm);
		double num3 = ((list != null && list.Count > 0) ? list.Max((StairPlanPoint p) => p.Y) : stairLandingBeam.StructureTopMm);
		bool flag = (num2 - num) * pavhH6uey8F < -1.0;
		double num4 = stairLandingBeam.LengthMm / Math.Max(1.0, uxDhHrSmp9C);
		List<StairPlanPoint> list2 = new List<StairPlanPoint>
		{
			new StairPlanPoint(0.0, 0.0)
		};
		double num5 = 0.0;
		double num6 = 0.0;
		if (flag)
		{
			for (int num7 = list_14.Count - 1; num7 >= 0; num7--)
			{
				num5 += Math.Max(0.0, list_14[num7].HorizontalLengthMm) * num4;
				num6 -= list_14[num7].ElevationDeltaMm;
				list2.Add(new StairPlanPoint(num5, num6));
			}
		}
		else
		{
			for (int num8 = 0; num8 < list_14.Count; num8++)
			{
				num5 += Math.Max(0.0, list_14[num8].HorizontalLengthMm) * num4;
				num6 += list_14[num8].ElevationDeltaMm;
				list2.Add(new StairPlanPoint(num5, num6));
			}
		}
		double num9 = list2.Max((StairPlanPoint p) => p.Y);
		double Y1ghHXwyy0q = num3 - num9;
		stairLandingBeam.TopProfile = list2.Select((StairPlanPoint p) => new StairPlanPoint(Math.Round(p.X, 1), Math.Round(p.Y + Y1ghHXwyy0q, 1))).ToList();
		stairLandingBeam.WidthMm = double_19;
		stairLandingBeam.HeightMm = double_20;
	}

	private void Fqwc87xdaE6()
	{
		iBUc7XKljYa = false;
		oZyc70VP3cW.Clear();
		yHTc726xWyr = null;
		PiXc7fuBIBR = null;
		tJqc7I030Za = null;
		X8Oc7ygZu86 = 0;
		VwGc7S9o2HU = string.Empty;
		NhWc7WK3nM9.Clear();
		Wbxc78u5gNs.Clear();
		DnGc75WRGXg = null;
		if (PickDcnOnCanvasButton != null)
		{
			((FrameworkElement)PickDcnOnCanvasButton).Style = TryFindResource("DefaultButtonStyle") as Style;
		}
		if (PickDcnOnCanvasButtonText != null)
		{
			PickDcnOnCanvasButtonText.Text = "Vẽ trên MC";
		}
		if (Stair2DPreviewCanvas != null)
		{
			((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.SizeAll;
		}
		OOgc58Gw3W2();
	}

	private Point H0Yc8OiCUyg(Point point_21, out string string_30, string string_31 = null, System.Windows.Point? nullable_9 = null)
	{
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_096f: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_098c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0993: Unknown result type (might be due to invalid IL or missing references)
		//IL_0998: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_0933: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a98: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_100d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1014: Unknown result type (might be due to invalid IL or missing references)
		//IL_1019: Unknown result type (might be due to invalid IL or missing references)
		//IL_101e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1052: Unknown result type (might be due to invalid IL or missing references)
		//IL_1059: Unknown result type (might be due to invalid IL or missing references)
		//IL_105e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1065: Unknown result type (might be due to invalid IL or missing references)
		//IL_106a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1092: Unknown result type (might be due to invalid IL or missing references)
		//IL_1099: Unknown result type (might be due to invalid IL or missing references)
		//IL_109e: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1301: Unknown result type (might be due to invalid IL or missing references)
		//IL_1308: Unknown result type (might be due to invalid IL or missing references)
		//IL_130f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0faf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d97: Unknown result type (might be due to invalid IL or missing references)
		//IL_1110: Unknown result type (might be due to invalid IL or missing references)
		//IL_1117: Unknown result type (might be due to invalid IL or missing references)
		//IL_111e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1125: Unknown result type (might be due to invalid IL or missing references)
		//IL_1320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_126f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1270: Unknown result type (might be due to invalid IL or missing references)
		//IL_1272: Unknown result type (might be due to invalid IL or missing references)
		//IL_1277: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_128c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1405: Unknown result type (might be due to invalid IL or missing references)
		//IL_1406: Unknown result type (might be due to invalid IL or missing references)
		//IL_1408: Unknown result type (might be due to invalid IL or missing references)
		//IL_140d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1158: Unknown result type (might be due to invalid IL or missing references)
		//IL_115f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1166: Unknown result type (might be due to invalid IL or missing references)
		//IL_116d: Unknown result type (might be due to invalid IL or missing references)
		//IL_117e: Unknown result type (might be due to invalid IL or missing references)
		//IL_117f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1181: Unknown result type (might be due to invalid IL or missing references)
		//IL_1186: Unknown result type (might be due to invalid IL or missing references)
		//IL_1825: Unknown result type (might be due to invalid IL or missing references)
		//IL_1844: Unknown result type (might be due to invalid IL or missing references)
		//IL_224f: Unknown result type (might be due to invalid IL or missing references)
		//IL_119a: Unknown result type (might be due to invalid IL or missing references)
		//IL_119e: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1965: Unknown result type (might be due to invalid IL or missing references)
		//IL_1984: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aac: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1865: Unknown result type (might be due to invalid IL or missing references)
		//IL_1867: Unknown result type (might be due to invalid IL or missing references)
		//IL_186b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1872: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ace: Unknown result type (might be due to invalid IL or missing references)
		//IL_120f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1213: Unknown result type (might be due to invalid IL or missing references)
		//IL_121a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1221: Unknown result type (might be due to invalid IL or missing references)
		//IL_1226: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_148b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1490: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1548: Unknown result type (might be due to invalid IL or missing references)
		//IL_1581: Unknown result type (might be due to invalid IL or missing references)
		//IL_1242: Unknown result type (might be due to invalid IL or missing references)
		//IL_1246: Unknown result type (might be due to invalid IL or missing references)
		//IL_124d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1254: Unknown result type (might be due to invalid IL or missing references)
		//IL_1259: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_18fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_190e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b75: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b84: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_15af: Unknown result type (might be due to invalid IL or missing references)
		//IL_1695: Unknown result type (might be due to invalid IL or missing references)
		//IL_169a: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_16aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b95: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1704: Unknown result type (might be due to invalid IL or missing references)
		//IL_171a: Unknown result type (might be due to invalid IL or missing references)
		//IL_171f: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15db: Unknown result type (might be due to invalid IL or missing references)
		//IL_15dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1622: Unknown result type (might be due to invalid IL or missing references)
		//IL_1624: Unknown result type (might be due to invalid IL or missing references)
		//IL_1756: Unknown result type (might be due to invalid IL or missing references)
		//IL_175b: Unknown result type (might be due to invalid IL or missing references)
		//IL_176c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1771: Unknown result type (might be due to invalid IL or missing references)
		//IL_1780: Unknown result type (might be due to invalid IL or missing references)
		//IL_1785: Unknown result type (might be due to invalid IL or missing references)
		//IL_1786: Unknown result type (might be due to invalid IL or missing references)
		//IL_1788: Unknown result type (might be due to invalid IL or missing references)
		//IL_178d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c05: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_179d: Unknown result type (might be due to invalid IL or missing references)
		//IL_179f: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c13: Unknown result type (might be due to invalid IL or missing references)
		//IL_17bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e01: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1caa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e32: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e37: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e90: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e96: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e98: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ed3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ed5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f57: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f81: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f83: Unknown result type (might be due to invalid IL or missing references)
		//IL_200f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2014: Unknown result type (might be due to invalid IL or missing references)
		//IL_201f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2024: Unknown result type (might be due to invalid IL or missing references)
		//IL_202d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2032: Unknown result type (might be due to invalid IL or missing references)
		//IL_2033: Unknown result type (might be due to invalid IL or missing references)
		//IL_2035: Unknown result type (might be due to invalid IL or missing references)
		//IL_203a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2046: Unknown result type (might be due to invalid IL or missing references)
		//IL_205c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2061: Unknown result type (might be due to invalid IL or missing references)
		//IL_206f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2074: Unknown result type (might be due to invalid IL or missing references)
		//IL_209b: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_20cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_215d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2162: Unknown result type (might be due to invalid IL or missing references)
		//IL_216b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2171: Unknown result type (might be due to invalid IL or missing references)
		//IL_2187: Unknown result type (might be due to invalid IL or missing references)
		//IL_218c: Unknown result type (might be due to invalid IL or missing references)
		//IL_213a: Unknown result type (might be due to invalid IL or missing references)
		//IL_213c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d76: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d79: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d80: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d87: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d98: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dc9: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass420_0 CS_0024_003C_003E8__locals70 = new _003C_003Ec__DisplayClass420_0();
		CS_0024_003C_003E8__locals70.n0RhHILrMgb = string_31;
		string_30 = null;
		NhWc7WK3nM9.Clear();
		DnGc75WRGXg = null;
		DrawingScene drawingScene = wWPc1NyUQ3j?.Scene;
		if (drawingScene != null)
		{
			double num = Math.Max(0.0001, VbCc1kEXNNJ);
			double num2 = 15.0 / num;
			double num3 = 11.5 / num;
			double num4 = 8.5 / num;
			CS_0024_003C_003E8__locals70.UZ7hHyZUyw7 = null;
			if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals70.n0RhHILrMgb) && wWPc1NyUQ3j?.PlanElementHandles != null)
			{
				PlanElementHandle planElementHandle2 = wWPc1NyUQ3j.PlanElementHandles.FirstOrDefault((PlanElementHandle h) => h != null && string.Equals(h.ElementKey, CS_0024_003C_003E8__locals70.n0RhHILrMgb, StringComparison.OrdinalIgnoreCase));
				if (planElementHandle2 != null)
				{
					if (planElementHandle2.OutlinePointsScene == null || planElementHandle2.OutlinePointsScene.Count < 3)
					{
						Rect hitBoundsMm = planElementHandle2.HitBoundsMm;
						if (!hitBoundsMm.IsEmpty)
						{
							Rect hitBoundsMm2 = planElementHandle2.HitBoundsMm;
							hitBoundsMm2.Inflate(2.5, 2.5);
							CS_0024_003C_003E8__locals70.UZ7hHyZUyw7 = hitBoundsMm2;
						}
					}
					else
					{
						double num5 = planElementHandle2.OutlinePointsScene.Min((Point p) => p.X) - 2.5;
						double num6 = planElementHandle2.OutlinePointsScene.Max((Point p) => p.X) + 2.5;
						double num7 = planElementHandle2.OutlinePointsScene.Min((Point p) => p.Y) - 2.5;
						double num8 = planElementHandle2.OutlinePointsScene.Max((Point p) => p.Y) + 2.5;
						CS_0024_003C_003E8__locals70.UZ7hHyZUyw7 = new Rect(new Point(num5, num7), new Point(num6, num8));
					}
				}
			}
			CS_0024_003C_003E8__locals70.yoVhHWl6Sbe = new List<KeyValuePair<Point, Point>>(192);
			CS_0024_003C_003E8__locals70.JFOhH5tZMEO = new List<KeyValuePair<Point, Point>>(256);
			CS_0024_003C_003E8__locals70.yephHS8vy0k = new List<KeyValuePair<Point, Point>>(32);
			List<Point> list = new List<Point>(64);
			CS_0024_003C_003E8__locals70.p9nhH8M3cjI = new List<Vector>(8);
			if (drawingScene.Polys != null)
			{
				foreach (ScenePolyline poly in drawingScene.Polys)
				{
					if (poly == null || poly.gl8sm2foyLO == null || poly.gl8sm2foyLO.Count < 2 || poly.Symbol)
					{
						continue;
					}
					string a = poly.Layer ?? string.Empty;
					bool flag = string.Equals(a, "HT_net cat", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "HT_net thay", StringComparison.OrdinalIgnoreCase);
					bool flag2 = string.Equals(a, "HT_manh", StringComparison.OrdinalIgnoreCase);
					bool flag3 = !iBUc7XKljYa && (string.Equals(a, "HT_net khuat", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "HT_thep chu", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "HT_thep dai", StringComparison.OrdinalIgnoreCase));
					if (flag || flag2 || flag3)
					{
						int segCategory = ((!flag) ? 1 : 0);
						int num9 = ((!poly.kjdsmf7ri0R) ? (poly.gl8sm2foyLO.Count - 1) : poly.gl8sm2foyLO.Count);
						for (int num10 = 0; num10 < num9; num10++)
						{
							CS_0024_003C_003E8__locals70.tYyhH2m2QTe(poly.gl8sm2foyLO[num10], poly.gl8sm2foyLO[(num10 + 1) % poly.gl8sm2foyLO.Count], segCategory);
						}
					}
				}
			}
			if (drawingScene.Lines != null)
			{
				foreach (SceneLine line in drawingScene.Lines)
				{
					if (line != null && !line.Symbol)
					{
						string a2 = line.Layer ?? string.Empty;
						bool flag4 = string.Equals(a2, "HT_truc", StringComparison.OrdinalIgnoreCase) || string.Equals(a2, "HT_grid", StringComparison.OrdinalIgnoreCase) || string.Equals(line.fswsmQdDQEI, "CENTER", StringComparison.OrdinalIgnoreCase);
						bool flag5 = string.Equals(a2, "HT_net cat", StringComparison.OrdinalIgnoreCase) || string.Equals(a2, "HT_net thay", StringComparison.OrdinalIgnoreCase);
						bool flag6 = string.Equals(a2, "HT_manh", StringComparison.OrdinalIgnoreCase);
						bool flag7 = !iBUc7XKljYa && (string.Equals(a2, "HT_net khuat", StringComparison.OrdinalIgnoreCase) || string.Equals(a2, "HT_thep chu", StringComparison.OrdinalIgnoreCase) || string.Equals(a2, "HT_thep dai", StringComparison.OrdinalIgnoreCase));
						if (flag4 || flag5 || flag6 || flag7)
						{
							int segCategory2 = ((!flag4) ? ((!flag5) ? 1 : 0) : 2);
							CS_0024_003C_003E8__locals70.tYyhH2m2QTe(new Point(line.X1, line.Y1), new Point(line.X2, line.Y2), segCategory2);
						}
					}
				}
			}
			if (!iBUc7XKljYa && drawingScene.Dims != null)
			{
				foreach (SceneDimension dim in drawingScene.Dims)
				{
					if (dim != null)
					{
						list.Add(new Point(dim.X1, dim.Y1));
						list.Add(new Point(dim.X2, dim.Y2));
					}
				}
			}
			Vector val;
			if (((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)2))
			{
				double num11 = num2 * 1.45;
				KeyValuePair<Point, Point>? keyValuePair = null;
				Point result = point_21;
				foreach (KeyValuePair<Point, Point> item in CS_0024_003C_003E8__locals70.yoVhHWl6Sbe)
				{
					val = item.Value - item.Key;
					if (!(val.Length < 70.0))
					{
						Point val2 = d4qc5JtmlGW(point_21, item.Key, item.Value, out var double_);
						if (double_ < num11)
						{
							num11 = double_;
							keyValuePair = item;
							result = val2;
						}
					}
				}
				if (!keyValuePair.HasValue)
				{
					foreach (KeyValuePair<Point, Point> item2 in CS_0024_003C_003E8__locals70.JFOhH5tZMEO)
					{
						val = item2.Value - item2.Key;
						if (!(val.Length < 90.0))
						{
							Point val3 = d4qc5JtmlGW(point_21, item2.Key, item2.Value, out var double_2);
							if (double_2 < num11)
							{
								num11 = double_2;
								keyValuePair = item2;
								result = val3;
							}
						}
					}
				}
				if (keyValuePair.HasValue)
				{
					DnGc75WRGXg = keyValuePair.Value;
					string_30 = "CLONE-EDGE";
					return result;
				}
			}
			bool flag8 = nullable_9.HasValue || oZyc70VP3cW.Count > 0;
			Point val4 = nullable_9 ?? ((!flag8) ? point_21 : oZyc70VP3cW[oZyc70VP3cW.Count - 1]);
			if (!flag8 || !((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)4))
			{
				CS_0024_003C_003E8__locals70.FOhhHuOYdTJ = new List<GJy7FAhVo0u48JecurNi>(48);
				double num12 = num2 * 1.15;
				double num13 = num3 * 1.15;
				Point val5;
				foreach (KeyValuePair<Point, Point> item3 in CS_0024_003C_003E8__locals70.yoVhHWl6Sbe)
				{
					val = point_21 - item3.Key;
					double length = val.Length;
					if (length <= num12)
					{
						CS_0024_003C_003E8__locals70.YnAhHfPsUlw(item3.Key, "END", length * 0.22);
						if (length <= num2 * 0.5)
						{
							q1ac8qxamEa(item3.Key);
						}
					}
					val = point_21 - item3.Value;
					double length2 = val.Length;
					if (length2 <= num12)
					{
						CS_0024_003C_003E8__locals70.YnAhHfPsUlw(item3.Value, "END", length2 * 0.22);
						if (length2 <= num2 * 0.5)
						{
							q1ac8qxamEa(item3.Value);
						}
					}
					val = item3.Value - item3.Key;
					if (val.Length >= 20.0)
					{
						val5 = item3.Key;
						double x = val5.X;
						val5 = item3.Value;
						double num14 = 0.5 * (x + val5.X);
						val5 = item3.Key;
						double y = val5.Y;
						val5 = item3.Value;
						Point val6 = new Point(num14, 0.5 * (y + val5.Y));
						val = point_21 - val6;
						double length3 = val.Length;
						if (length3 <= num2 * 0.95)
						{
							CS_0024_003C_003E8__locals70.YnAhHfPsUlw(val6, "MID", length3 * 0.34);
						}
					}
				}
				if (wWPc1NyUQ3j?.PlanElementHandles != null)
				{
					foreach (PlanElementHandle planElementHandle in wWPc1NyUQ3j.PlanElementHandles)
					{
						if (planElementHandle == null || !planElementHandle.IsStructuralMember || (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals70.n0RhHILrMgb) && string.Equals(planElementHandle.ElementKey, CS_0024_003C_003E8__locals70.n0RhHILrMgb, StringComparison.OrdinalIgnoreCase)))
						{
							continue;
						}
						val = point_21 - planElementHandle.CenterPointScene;
						double length4 = val.Length;
						if (!(length4 > num12))
						{
							CS_0024_003C_003E8__locals70.YnAhHfPsUlw(planElementHandle.CenterPointScene, "CEN", length4 * 0.25);
							if (length4 <= num2 * 0.5)
							{
								q1ac8qxamEa(planElementHandle.CenterPointScene);
							}
						}
						val = point_21 - planElementHandle.SegStartScene;
						double length5 = val.Length;
						if (!(length5 > num12))
						{
							CS_0024_003C_003E8__locals70.YnAhHfPsUlw(planElementHandle.SegStartScene, "MID", length5 * 0.32);
						}
						val = point_21 - planElementHandle.SegEndScene;
						double length6 = val.Length;
						if (length6 <= num12)
						{
							CS_0024_003C_003E8__locals70.YnAhHfPsUlw(planElementHandle.SegEndScene, "MID", length6 * 0.32);
						}
					}
				}
				for (int num15 = 0; num15 < CS_0024_003C_003E8__locals70.yephHS8vy0k.Count; num15++)
				{
					KeyValuePair<Point, Point> keyValuePair2 = CS_0024_003C_003E8__locals70.yephHS8vy0k[num15];
					for (int num16 = num15 + 1; num16 < CS_0024_003C_003E8__locals70.yephHS8vy0k.Count; num16++)
					{
						KeyValuePair<Point, Point> keyValuePair3 = CS_0024_003C_003E8__locals70.yephHS8vy0k[num16];
						if (!V0Yc8aUt5A9(keyValuePair2.Key, keyValuePair2.Value, keyValuePair3.Key, keyValuePair3.Value, out var point_22))
						{
							continue;
						}
						val = point_21 - point_22;
						double length7 = val.Length;
						if (length7 <= num12)
						{
							CS_0024_003C_003E8__locals70.YnAhHfPsUlw(point_22, "INT", length7 * 0.24);
							if (length7 <= num2 * 0.5)
							{
								q1ac8qxamEa(point_22);
							}
						}
					}
					foreach (KeyValuePair<Point, Point> item4 in CS_0024_003C_003E8__locals70.yoVhHWl6Sbe)
					{
						if (V0Yc8aUt5A9(keyValuePair2.Key, keyValuePair2.Value, item4.Key, item4.Value, out var point_23))
						{
							val = point_21 - point_23;
							double length8 = val.Length;
							if (length8 <= num12)
							{
								CS_0024_003C_003E8__locals70.YnAhHfPsUlw(point_23, "INT", length8 * 0.26);
							}
						}
					}
					Point pt = d4qc5JtmlGW(point_21, keyValuePair2.Key, keyValuePair2.Value, out var double_3);
					if (!(double_3 > num3))
					{
						CS_0024_003C_003E8__locals70.YnAhHfPsUlw(pt, "GRID", double_3 * 0.52);
					}
				}
				for (int num17 = 0; num17 < CS_0024_003C_003E8__locals70.yoVhHWl6Sbe.Count; num17++)
				{
					KeyValuePair<Point, Point> keyValuePair4 = CS_0024_003C_003E8__locals70.yoVhHWl6Sbe[num17];
					val = keyValuePair4.Value - keyValuePair4.Key;
					double length9 = val.Length;
					if (!(length9 >= 30.0))
					{
						continue;
					}
					Vector val7 = (keyValuePair4.Value - keyValuePair4.Key) / length9;
					for (int num18 = num17 + 1; num18 < CS_0024_003C_003E8__locals70.yoVhHWl6Sbe.Count; num18++)
					{
						KeyValuePair<Point, Point> keyValuePair5 = CS_0024_003C_003E8__locals70.yoVhHWl6Sbe[num18];
						val = keyValuePair5.Value - keyValuePair5.Key;
						double length10 = val.Length;
						if (!(length10 >= 30.0))
						{
							continue;
						}
						Vector val8 = (keyValuePair5.Value - keyValuePair5.Key) / length10;
						if (Math.Abs(val7.X * val8.Y - val7.Y * val8.X) < 0.08)
						{
							continue;
						}
						if (!V0Yc8aUt5A9(keyValuePair4.Key, keyValuePair4.Value, keyValuePair5.Key, keyValuePair5.Value, out var point_24))
						{
							if (!(length9 >= 80.0) || !(length10 >= 80.0) || !NwBc8gss6Vj(keyValuePair4.Key, keyValuePair4.Value, keyValuePair5.Key, keyValuePair5.Value, out var point_25))
							{
								continue;
							}
							val = point_21 - point_25;
							double length11 = val.Length;
							if (length11 <= num12)
							{
								d4qc5JtmlGW(point_25, keyValuePair4.Key, keyValuePair4.Value, out var double_4);
								d4qc5JtmlGW(point_25, keyValuePair5.Key, keyValuePair5.Value, out var double_5);
								if (double_4 <= 450.0 && double_5 <= 450.0)
								{
									CS_0024_003C_003E8__locals70.YnAhHfPsUlw(point_25, "INT", length11 * 0.3, (double_4 <= 5.0) ? ((KeyValuePair<Point, Point>?)null) : new KeyValuePair<Point, Point>?(new KeyValuePair<Point, Point>(d4qc5JtmlGW(point_25, keyValuePair4.Key, keyValuePair4.Value, out var double_6), point_25)), (double_5 <= 5.0) ? ((KeyValuePair<Point, Point>?)null) : new KeyValuePair<Point, Point>?(new KeyValuePair<Point, Point>(d4qc5JtmlGW(point_25, keyValuePair5.Key, keyValuePair5.Value, out double_6), point_25)));
								}
							}
						}
						else
						{
							val = point_21 - point_24;
							double length12 = val.Length;
							if (length12 <= num12)
							{
								CS_0024_003C_003E8__locals70.YnAhHfPsUlw(point_24, "INT", length12 * 0.26);
							}
						}
					}
				}
				double num19 = num13;
				System.Windows.Point? val9 = null;
				foreach (KeyValuePair<Point, Point> item5 in CS_0024_003C_003E8__locals70.yoVhHWl6Sbe)
				{
					Point value = d4qc5JtmlGW(point_21, item5.Key, item5.Value, out var double_7);
					if (double_7 < num19)
					{
						num19 = double_7;
						val9 = value;
					}
				}
				bool hasValue = val9.HasValue;
				if (val9.HasValue)
				{
					CS_0024_003C_003E8__locals70.YnAhHfPsUlw(val9.Value, "NEAR", num19 * 0.46);
				}
				if (flag8)
				{
					val = point_21 - val4;
					if (val.Length >= 25.0)
					{
						double num20 = Math.Abs(point_21.Y - val4.Y);
						if (!(num20 > num4 * 1.15))
						{
							Point point_26 = new Point(val4.X - 10000.0, val4.Y);
							Point point_27 = new Point(val4.X + 10000.0, val4.Y);
							foreach (KeyValuePair<Point, Point> item6 in CS_0024_003C_003E8__locals70.yoVhHWl6Sbe)
							{
								if (V0Yc8aUt5A9(point_26, point_27, item6.Key, item6.Value, out var point_28))
								{
									double num21 = Math.Abs(point_21.X - point_28.X);
									if (num21 <= num12 && Math.Abs(point_28.X - val4.X) >= 20.0)
									{
										CS_0024_003C_003E8__locals70.YnAhHfPsUlw(new Point(point_28.X, val4.Y), "ORT+INT", (num20 * 0.4 + num21 * 0.6) * 0.4, new KeyValuePair<Point, Point>(val4, new Point(point_28.X, val4.Y)));
									}
								}
							}
						}
						double num22 = Math.Abs(point_21.X - val4.X);
						if (!(num22 > num4 * 1.15))
						{
							Point point_29 = new Point(val4.X, val4.Y - 10000.0);
							Point point_30 = new Point(val4.X, val4.Y + 10000.0);
							foreach (KeyValuePair<Point, Point> item7 in CS_0024_003C_003E8__locals70.yoVhHWl6Sbe)
							{
								if (V0Yc8aUt5A9(point_29, point_30, item7.Key, item7.Value, out var point_31))
								{
									double num23 = Math.Abs(point_21.Y - point_31.Y);
									if (num23 <= num12 && Math.Abs(point_31.Y - val4.Y) >= 20.0)
									{
										CS_0024_003C_003E8__locals70.YnAhHfPsUlw(new Point(val4.X, point_31.Y), "ORT+INT", (num22 * 0.4 + num23 * 0.6) * 0.4, new KeyValuePair<Point, Point>(val4, new Point(val4.X, point_31.Y)));
									}
								}
							}
						}
						foreach (Vector item8 in CS_0024_003C_003E8__locals70.p9nhH8M3cjI)
						{
							Vector current12 = item8;
							double num24 = (point_21.X - val4.X) * current12.X + (point_21.Y - val4.Y) * current12.Y;
							Point val10 = new Point(val4.X + num24 * current12.X, val4.Y + num24 * current12.Y);
							val = point_21 - val10;
							double length13 = val.Length;
							if (!(length13 <= num4 * 1.15))
							{
								continue;
							}
							Point point_32 = new Point(val4.X - 8000.0 * current12.X, val4.Y - 8000.0 * current12.Y);
							Point point_33 = new Point(val4.X + 8000.0 * current12.X, val4.Y + 8000.0 * current12.Y);
							foreach (KeyValuePair<Point, Point> item9 in CS_0024_003C_003E8__locals70.yoVhHWl6Sbe)
							{
								if (!V0Yc8aUt5A9(point_32, point_33, item9.Key, item9.Value, out var point_34))
								{
									continue;
								}
								val = point_21 - point_34;
								double length14 = val.Length;
								if (length14 <= num12)
								{
									val = point_34 - val4;
									if (val.Length >= 25.0)
									{
										CS_0024_003C_003E8__locals70.YnAhHfPsUlw(point_34, "PAR+INT", (length13 * 0.4 + length14 * 0.6) * 0.4, new KeyValuePair<Point, Point>(val4, point_34));
									}
								}
							}
						}
						foreach (KeyValuePair<Point, Point> item10 in CS_0024_003C_003E8__locals70.yoVhHWl6Sbe)
						{
							val5 = item10.Value;
							double x2 = val5.X;
							val5 = item10.Key;
							double num25 = x2 - val5.X;
							val5 = item10.Value;
							double y2 = val5.Y;
							val5 = item10.Key;
							double num26 = y2 - val5.Y;
							double num27 = num25 * num25 + num26 * num26;
							if (num27 < 400.0)
							{
								continue;
							}
							double x3 = val4.X;
							val5 = item10.Key;
							double num28 = (x3 - val5.X) * num25;
							double y3 = val4.Y;
							val5 = item10.Key;
							double num29 = (num28 + (y3 - val5.Y) * num26) / num27;
							if (!(num29 >= -0.02) || !(num29 <= 1.02))
							{
								continue;
							}
							val5 = item10.Key;
							double num30 = val5.X + num29 * num25;
							val5 = item10.Key;
							Point val11 = new Point(num30, val5.Y + num29 * num26);
							val = point_21 - val11;
							double length15 = val.Length;
							if (length15 <= num2)
							{
								val = val11 - val4;
								if (val.Length >= 40.0)
								{
									CS_0024_003C_003E8__locals70.YnAhHfPsUlw(val11, "PERP", length15 * 0.42, new KeyValuePair<Point, Point>(val4, val11));
								}
							}
						}
					}
				}
				if (!hasValue)
				{
					foreach (KeyValuePair<Point, Point> item11 in CS_0024_003C_003E8__locals70.JFOhH5tZMEO)
					{
						val = point_21 - item11.Key;
						double length16 = val.Length;
						if (!(length16 > num2))
						{
							CS_0024_003C_003E8__locals70.YnAhHfPsUlw(item11.Key, "END", length16 * 0.68);
						}
						val = point_21 - item11.Value;
						double length17 = val.Length;
						if (length17 <= num2)
						{
							CS_0024_003C_003E8__locals70.YnAhHfPsUlw(item11.Value, "END", length17 * 0.68);
						}
					}
					foreach (Point item12 in list)
					{
						val = point_21 - item12;
						double length18 = val.Length;
						if (length18 <= num2)
						{
							CS_0024_003C_003E8__locals70.YnAhHfPsUlw(item12, "END", length18 * 0.7);
						}
					}
					foreach (KeyValuePair<Point, Point> item13 in CS_0024_003C_003E8__locals70.yephHS8vy0k)
					{
						Point pt2 = d4qc5JtmlGW(point_21, item13.Key, item13.Value, out var double_8);
						if (double_8 <= num3)
						{
							CS_0024_003C_003E8__locals70.YnAhHfPsUlw(pt2, "GRID", double_8 * 0.8);
						}
					}
					if (flag8)
					{
						val = point_21 - val4;
						if (val.Length >= 35.0)
						{
							foreach (Vector item14 in CS_0024_003C_003E8__locals70.p9nhH8M3cjI)
							{
								Vector current18 = item14;
								double num31 = (point_21.X - val4.X) * current18.X + (point_21.Y - val4.Y) * current18.Y;
								Point val12 = new Point(val4.X + num31 * current18.X, val4.Y + num31 * current18.Y);
								val = point_21 - val12;
								double length19 = val.Length;
								if (length19 <= num4)
								{
									CS_0024_003C_003E8__locals70.YnAhHfPsUlw(val12, "PAR //", Math.Max(num2 * 0.78, length19) * 0.92, new KeyValuePair<Point, Point>(val4, val12));
								}
							}
							double num32 = Math.Abs(point_21.Y - val4.Y);
							if (!(num32 > num4))
							{
								Point val13 = new Point(point_21.X, val4.Y);
								CS_0024_003C_003E8__locals70.YnAhHfPsUlw(val13, "ORT 0°", Math.Max(num2 * 0.78, num32) * 0.94, new KeyValuePair<Point, Point>(val4, val13));
							}
							double num33 = Math.Abs(point_21.X - val4.X);
							if (num33 <= num4)
							{
								Point val14 = new Point(val4.X, point_21.Y);
								CS_0024_003C_003E8__locals70.YnAhHfPsUlw(val14, "ORT 90°", Math.Max(num2 * 0.78, num33) * 0.94, new KeyValuePair<Point, Point>(val4, val14));
							}
						}
					}
					List<Point> list2 = new List<Point>(oZyc70VP3cW);
					list2.AddRange(Wbxc78u5gNs);
					System.Windows.Point? val15 = null;
					double num34 = num4;
					System.Windows.Point? val16 = null;
					double num35 = num4;
					foreach (Point item15 in list2)
					{
						Point current19 = item15;
						val = point_21 - current19;
						if (!(val.Length < 20.0))
						{
							double num36 = Math.Abs(point_21.X - current19.X);
							if (!(num36 >= num34))
							{
								num34 = num36;
								val15 = current19;
							}
							double num37 = Math.Abs(point_21.Y - current19.Y);
							if (num37 < num35)
							{
								num35 = num37;
								val16 = current19;
							}
						}
					}
					if (!val15.HasValue || !val16.HasValue)
					{
						if (!val15.HasValue)
						{
							if (val16.HasValue)
							{
								double x4 = point_21.X;
								if (flag8 && Math.Abs(point_21.X - val4.X) <= num4 * 1.2)
								{
									x4 = val4.X;
								}
								double num38 = x4;
								val5 = val16.Value;
								Point val17 = new Point(num38, val5.Y);
								CS_0024_003C_003E8__locals70.YnAhHfPsUlw(val17, "ALIGN-Y", num35 * 0.88, new KeyValuePair<Point, Point>(val16.Value, val17), (flag8 && !(Math.Abs(x4 - val4.X) >= 0.001)) ? new KeyValuePair<Point, Point>?(new KeyValuePair<Point, Point>(val4, val17)) : ((KeyValuePair<Point, Point>?)null));
							}
						}
						else
						{
							double y4 = point_21.Y;
							if (flag8 && Math.Abs(point_21.Y - val4.Y) <= num4 * 1.2)
							{
								y4 = val4.Y;
							}
							val5 = val15.Value;
							Point val18 = new Point(val5.X, y4);
							CS_0024_003C_003E8__locals70.YnAhHfPsUlw(val18, "ALIGN-X", num34 * 0.88, new KeyValuePair<Point, Point>(val15.Value, val18), (flag8 && !(Math.Abs(y4 - val4.Y) >= 0.001)) ? new KeyValuePair<Point, Point>?(new KeyValuePair<Point, Point>(val4, val18)) : ((KeyValuePair<Point, Point>?)null));
						}
					}
					else
					{
						val5 = val15.Value;
						double x5 = val5.X;
						val5 = val16.Value;
						Point val19 = new Point(x5, val5.Y);
						val = point_21 - val19;
						double length20 = val.Length;
						CS_0024_003C_003E8__locals70.YnAhHfPsUlw(val19, "TRACK-INT", length20 * 0.78, new KeyValuePair<Point, Point>(val15.Value, val19), new KeyValuePair<Point, Point>(val16.Value, val19));
					}
					double num39 = num3;
					System.Windows.Point? val20 = null;
					foreach (KeyValuePair<Point, Point> item16 in CS_0024_003C_003E8__locals70.JFOhH5tZMEO)
					{
						Point value2 = d4qc5JtmlGW(point_21, item16.Key, item16.Value, out var double_9);
						if (double_9 < num39)
						{
							num39 = double_9;
							val20 = value2;
						}
					}
					if (val20.HasValue)
					{
						CS_0024_003C_003E8__locals70.YnAhHfPsUlw(val20.Value, "NEAR", num39 * 1.05);
					}
				}
				if (CS_0024_003C_003E8__locals70.FOhhHuOYdTJ.Count != 0)
				{
					CS_0024_003C_003E8__locals70.FOhhHuOYdTJ.Sort((GJy7FAhVo0u48JecurNi gJy7FAhVo0u48JecurNi2, GJy7FAhVo0u48JecurNi b) => gJy7FAhVo0u48JecurNi2.Score.CompareTo(b.Score));
					int index = Math.Abs(X8Oc7ygZu86) % CS_0024_003C_003E8__locals70.FOhhHuOYdTJ.Count;
					GJy7FAhVo0u48JecurNi gJy7FAhVo0u48JecurNi = CS_0024_003C_003E8__locals70.FOhhHuOYdTJ[index];
					string_30 = gJy7FAhVo0u48JecurNi.Kind;
					if (gJy7FAhVo0u48JecurNi.TrackLines != null && gJy7FAhVo0u48JecurNi.TrackLines.Count > 0)
					{
						NhWc7WK3nM9.AddRange(gJy7FAhVo0u48JecurNi.TrackLines);
					}
					return gJy7FAhVo0u48JecurNi.Pt;
				}
				return point_21;
			}
			double value3 = point_21.X - val4.X;
			double value4 = point_21.Y - val4.Y;
			bool flag9;
			Point val21 = ((!(flag9 = Math.Abs(value3) >= Math.Abs(value4))) ? new Point(val4.X, point_21.Y) : new Point(point_21.X, val4.Y));
			string text = ((!flag9) ? "ORT 90°" : "ORT 0°");
			double num40 = num2;
			foreach (KeyValuePair<Point, Point> item17 in CS_0024_003C_003E8__locals70.yoVhHWl6Sbe.Concat(CS_0024_003C_003E8__locals70.yephHS8vy0k))
			{
				Point[] array = new Point[2] { item17.Key, item17.Value };
				for (int num41 = 0; num41 < array.Length; num41++)
				{
					Point key = array[num41];
					if (!flag9)
					{
						double num42 = Math.Abs(point_21.Y - key.Y);
						if (!(num42 >= num40))
						{
							num40 = num42;
							val21 = new Point(val4.X, key.Y);
							text = "ORT+ALIGN";
							NhWc7WK3nM9.Clear();
							NhWc7WK3nM9.Add(new KeyValuePair<Point, Point>(key, val21));
						}
					}
					else
					{
						double num43 = Math.Abs(point_21.X - key.X);
						if (num43 < num40)
						{
							num40 = num43;
							val21 = new Point(key.X, val4.Y);
							text = "ORT+ALIGN";
							NhWc7WK3nM9.Clear();
							NhWc7WK3nM9.Add(new KeyValuePair<Point, Point>(key, val21));
						}
					}
				}
			}
			NhWc7WK3nM9.Add(new KeyValuePair<Point, Point>(val4, val21));
			string_30 = text;
			return val21;
		}
		return point_21;
	}

	private void q1ac8qxamEa(Point point_21)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Wbxc78u5gNs.Count; i++)
		{
			Vector val = Wbxc78u5gNs[i] - point_21;
			if (!(val.Length >= 5.0))
			{
				return;
			}
		}
		if (Wbxc78u5gNs.Count >= 6)
		{
			Wbxc78u5gNs.RemoveAt(0);
		}
		Wbxc78u5gNs.Add(point_21);
	}

	private static bool NwBc8gss6Vj(Point point_21, Point point_22, Point point_23, Point point_24, out Point point_25)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		point_25 = default;
		double num = point_22.X - point_21.X;
		double num2 = point_22.Y - point_21.Y;
		double num3 = point_24.X - point_23.X;
		double num4 = point_24.Y - point_23.Y;
		double num5 = num * num4 - num2 * num3;
		if (Math.Abs(num5) >= 1E-05)
		{
			double num6 = point_23.X - point_21.X;
			double num7 = point_23.Y - point_21.Y;
			double num8 = (num6 * num4 - num7 * num3) / num5;
			point_25 = new Point(point_21.X + num8 * num, point_21.Y + num8 * num2);
			return true;
		}
		return false;
	}

	private static bool V0Yc8aUt5A9(Point point_21, Point point_22, Point point_23, Point point_24, out Point point_25)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		point_25 = default;
		double num = point_22.X - point_21.X;
		double num2 = point_22.Y - point_21.Y;
		double num3 = point_24.X - point_23.X;
		double num4 = point_24.Y - point_23.Y;
		double num5 = num * num4 - num2 * num3;
		if (Math.Abs(num5) >= 1E-06)
		{
			double num6 = point_23.X - point_21.X;
			double num7 = point_23.Y - point_21.Y;
			double num8 = (num6 * num4 - num7 * num3) / num5;
			double num9 = (num6 * num2 - num7 * num) / num5;
			if (num8 < -0.02 || !(num8 <= 1.02) || !(num9 >= -0.02) || !(num9 <= 1.02))
			{
				return false;
			}
			point_25 = new Point(point_21.X + num8 * num, point_21.Y + num8 * num2);
			return true;
		}
		return false;
	}

	private void B5qc8KJ9eXx(object sender, RoutedEventArgs e)
	{
		if (!rrpc7zTR3wq && !POIcuuwQNlB)
		{
			SMGc8E6yFJS(sender);
			if (sender == Stair2DZigzagStepStirrupCheck && IsZigzagCheckBox != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)IsZigzagCheckBox).IsChecked = ((System.Windows.Controls.Primitives.ToggleButton)Stair2DZigzagStepStirrupCheck).IsChecked == true;
			}
			object mainTabControl = MainTabControl;
			if (mainTabControl != null && ((Selector)mainTabControl).SelectedIndex == 1)
			{
				ThFc5I38UGs(hO1cSnhc9D7());
			}
		}
	}

	private void Stair2DConfig_TextChanged(object sender, RoutedEventArgs e)
	{
		if (rrpc7zTR3wq || POIcuuwQNlB)
		{
			return;
		}
		SMGc8E6yFJS(sender);
		if (VK8c7tl1Cr1 == null)
		{
			object mainTabControl = MainTabControl;
			if (mainTabControl != null && ((Selector)mainTabControl).SelectedIndex == 1)
			{
				ThFc5I38UGs(hO1cSnhc9D7());
			}
		}
		else
		{
			VK8c7tl1Cr1.Stop();
			VK8c7tl1Cr1.Start();
		}
	}

	private void SMGc8E6yFJS(object object_16)
	{
		if (object_16 == null || JDTc7aNGj4d == null || JDTc7aNGj4d.Count == 0)
		{
			return;
		}
		bool flag = object_16 == Stair2DBotMainDiaCombo;
		bool flag2 = object_16 == Stair2DBotMainSpBox;
		bool flag3 = object_16 == Stair2DTopMainDiaCombo;
		bool flag4 = object_16 == Stair2DTopMainSpBox;
		bool flag5 = object_16 == Stair2DDistDiaCombo;
		bool flag6 = object_16 == Stair2DDistSpBox;
		if (!flag && !flag2 && !flag3 && !flag4 && !flag5 && !flag6)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, Stair2DRebarItemOverride> item in JDTc7aNGj4d)
		{
			string text = item.Key ?? string.Empty;
			Stair2DRebarItemOverride value = item.Value;
			if (value == null)
			{
				list.Add(text);
				continue;
			}
			bool flag7 = text.IndexOf(":BOT_", StringComparison.OrdinalIgnoreCase) >= 0 || text.EndsWith(":DIST_LD1_BOT", StringComparison.OrdinalIgnoreCase) || text.EndsWith(":DIST_LD2_BOT", StringComparison.OrdinalIgnoreCase) || text.EndsWith(":ZIGZAG_TREAD", StringComparison.OrdinalIgnoreCase);
			bool flag8 = text.IndexOf(":TOP_", StringComparison.OrdinalIgnoreCase) >= 0 || text.EndsWith(":DIST_LD1_TOP", StringComparison.OrdinalIgnoreCase) || text.EndsWith(":DIST_LD2_TOP", StringComparison.OrdinalIgnoreCase) || text.EndsWith(":ZIGZAG_RISER", StringComparison.OrdinalIgnoreCase);
			bool flag9 = text.IndexOf(":DIST_FL_", StringComparison.OrdinalIgnoreCase) >= 0;
			if ((flag & flag7) || (flag3 & flag8) || (flag5 & flag9))
			{
				value.DiameterMm = 0;
			}
			if ((flag2 & flag7) || (flag4 & flag8) || (flag6 & flag9))
			{
				value.SpacingMm = 0.0;
			}
			bool flag10 = value.CustomPoints != null && value.CustomPoints.Count > 0;
			if (value.DiameterMm <= 0 && value.SpacingMm <= 0.0 && !flag10)
			{
				list.Add(text);
			}
		}
		foreach (string item2 in list)
		{
			JDTc7aNGj4d.Remove(item2);
		}
	}

	private void EaHc84xJpVA(object sender, RoutedEventArgs e)
	{
		if (qsKc1a8RrQI)
		{
			ibPc8oQKVYf();
			return;
		}
		R5uc8dqMQ7A();
		eCcc8tRPV1w();
		EUjc5VRLWEf();
		Fqwc87xdaE6();
		OY6c5T3qP98(bool_35: false);
		qsKc1a8RrQI = true;
		g97c1KMoleq = false;
		oM5c14cS0XH = null;
		R0Wc1o2j0T1 = null;
		if (PickStair2DRegionButton != null)
		{
			((FrameworkElement)PickStair2DRegionButton).Style = TryFindResource("PrimaryButtonStyle") as Style;
		}
		if (PickStair2DRegionButtonText != null)
		{
			PickStair2DRegionButtonText.Text = "Hủy Pick";
		}
		if (Stair2DPreviewCanvas != null)
		{
			((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.Cross;
		}
		if (StatusFooter != null)
		{
			StatusFooter.StatusText = "Chọn vùng vẽ trong khung tên: Click điểm góc thứ 1 trên khung tên (Tự động bắt dính END/NEAR, bấm chuột phải hoặc ESC để hủy).";
		}
		OOgc58Gw3W2();
	}

	private void ibPc8oQKVYf()
	{
		qsKc1a8RrQI = false;
		g97c1KMoleq = false;
		oM5c14cS0XH = null;
		R0Wc1o2j0T1 = null;
		if (PickStair2DRegionButton != null)
		{
			((FrameworkElement)PickStair2DRegionButton).Style = TryFindResource("DefaultButtonStyle") as Style;
		}
		if (PickStair2DRegionButtonText != null)
		{
			PickStair2DRegionButtonText.Text = "Pick vùng";
		}
		if (Stair2DPreviewCanvas != null)
		{
			((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.SizeAll;
		}
		OOgc58Gw3W2();
	}

	private void cZhc8kNRSBL(object sender, RoutedEventArgs e)
	{
		ibPc8oQKVYf();
		if (((Selector)Stair2DTitleBlockCombo)?.SelectedItem is TitleBlockOption titleBlockOption2)
		{
			titleBlockOption2.PadLeftMm = titleBlockOption2.DefaultPadLeftMm;
			titleBlockOption2.PadBottomMm = titleBlockOption2.DefaultPadBottomMm;
			titleBlockOption2.PadRightMm = titleBlockOption2.DefaultPadRightMm;
			titleBlockOption2.PadTopMm = titleBlockOption2.DefaultPadTopMm;
			titleBlockOption2.HasCustomPickedRegion = false;
			ThFc5I38UGs(hO1cSnhc9D7());
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = $"Đã khôi phục vùng vẽ tự động của khung tên ({titleBlockOption2.InnerWidthMm:0}×{titleBlockOption2.InnerHeightMm:0} mm).";
			}
		}
	}

	private Point nnXc8Ab7dwN(Point point_21, out string string_30)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		string_30 = null;
		if (!(((Selector)Stair2DTitleBlockCombo)?.SelectedItem is TitleBlockOption { PreviewLinesMm: not null } titleBlockOption2) || titleBlockOption2.PreviewLinesMm.Count == 0)
		{
			return point_21;
		}
		double num = Math.Max(0.0001, VbCc1kEXNNJ);
		double num2 = 12.0 / num;
		double num3 = 9.0 / num;
		double num4 = num2;
		System.Windows.Point? val = null;
		foreach (Tuple<double, double, double, double> item in titleBlockOption2.PreviewLinesMm)
		{
			double num5 = Math.Sqrt((point_21.X - item.Item1) * (point_21.X - item.Item1) + (point_21.Y - item.Item2) * (point_21.Y - item.Item2));
			if (!(num5 >= num4))
			{
				num4 = num5;
				val = new Point(item.Item1, item.Item2);
			}
			double num6 = Math.Sqrt((point_21.X - item.Item3) * (point_21.X - item.Item3) + (point_21.Y - item.Item4) * (point_21.Y - item.Item4));
			if (num6 < num4)
			{
				num4 = num6;
				val = new Point(item.Item3, item.Item4);
			}
		}
		if (val.HasValue)
		{
			string_30 = "END";
			return val.Value;
		}
		double num7 = num3;
		double? num8 = null;
		double num9 = num3;
		double? num10 = null;
		foreach (Tuple<double, double, double, double> item2 in titleBlockOption2.PreviewLinesMm)
		{
			double num11 = Math.Abs(item2.Item3 - item2.Item1);
			double num12 = Math.Abs(item2.Item4 - item2.Item2);
			if (num11 >= 0.8 || !(num12 > 5.0))
			{
				if (!(num12 < 0.8) || !(num11 > 5.0))
				{
					continue;
				}
				double num13 = Math.Min(item2.Item1, item2.Item3) - num3;
				double num14 = Math.Max(item2.Item1, item2.Item3) + num3;
				if (point_21.X >= num13 && point_21.X <= num14)
				{
					double num15 = (item2.Item2 + item2.Item4) * 0.5;
					double num16 = Math.Abs(point_21.Y - num15);
					if (num16 < num9)
					{
						num9 = num16;
						num10 = num15;
					}
				}
				continue;
			}
			double num17 = Math.Min(item2.Item2, item2.Item4) - num3;
			double num18 = Math.Max(item2.Item2, item2.Item4) + num3;
			if (point_21.Y >= num17 && point_21.Y <= num18)
			{
				double num19 = (item2.Item1 + item2.Item3) * 0.5;
				double num20 = Math.Abs(point_21.X - num19);
				if (num20 < num7)
				{
					num7 = num20;
					num8 = num19;
				}
			}
		}
		if (num8.HasValue || num10.HasValue)
		{
			string_30 = ((num8.HasValue && num10.HasValue) ? "INT" : "NEAR");
			return new Point(num8 ?? point_21.X, num10 ?? point_21.Y);
		}
		return point_21;
	}

	private void sGpc8FjXy1u(Point point_21, Point point_22)
	{
		if (!(((Selector)Stair2DTitleBlockCombo)?.SelectedItem is TitleBlockOption titleBlockOption2))
		{
			return;
		}
		double num = ((titleBlockOption2.OuterWidthMm <= 100.0) ? 420.0 : titleBlockOption2.OuterWidthMm);
		double num2 = ((titleBlockOption2.OuterHeightMm <= 100.0) ? 297.0 : titleBlockOption2.OuterHeightMm);
		double num3 = Math.Max(0.0, Math.Min(point_21.X, point_22.X));
		double num4 = Math.Min(num, Math.Max(point_21.X, point_22.X));
		double num5 = Math.Max(0.0, Math.Min(point_21.Y, point_22.Y));
		double num6 = Math.Min(num2, Math.Max(point_21.Y, point_22.Y));
		double num7 = num4 - num3;
		double num8 = num6 - num5;
		if (!(num7 >= 80.0) || num8 < 60.0)
		{
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Vùng chọn quá nhỏ (< 80×60 mm), vui lòng chọn lại 2 góc đối diện rộng hơn.";
			}
			return;
		}
		titleBlockOption2.PadLeftMm = Math.Round(num3, 1);
		titleBlockOption2.PadRightMm = Math.Round(Math.Max(2.0, num - num4), 1);
		titleBlockOption2.PadBottomMm = Math.Round(num5, 1);
		titleBlockOption2.PadTopMm = Math.Round(Math.Max(2.0, num2 - num6), 1);
		titleBlockOption2.HasCustomPickedRegion = true;
		ThFc5I38UGs(hO1cSnhc9D7());
		if (StatusFooter != null)
		{
			StatusFooter.StatusText = $"Đã cập nhật vùng bố trí bản vẽ trong khung tên: {titleBlockOption2.InnerWidthMm:0}×{titleBlockOption2.InnerHeightMm:0} mm.";
		}
	}

	private void eKic8Ye79do(object sender, RoutedEventArgs e)
	{
		if (r3Hc1uYw5MB)
		{
			R5uc8dqMQ7A();
			return;
		}
		ibPc8oQKVYf();
		eCcc8tRPV1w();
		EUjc5VRLWEf();
		Fqwc87xdaE6();
		OY6c5T3qP98(bool_35: false);
		r3Hc1uYw5MB = true;
		iWHc11tapiB = null;
		rDmc1qqef8o = null;
		if (AddStair2DTagButton != null)
		{
			((FrameworkElement)AddStair2DTagButton).Style = TryFindResource("PrimaryButtonStyle") as Style;
		}
		if (AddStair2DTagButtonText != null)
		{
			AddStair2DTagButtonText.Text = "Hủy thêm";
		}
		if (Stair2DPreviewCanvas != null)
		{
			((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.Cross;
		}
		if (StatusFooter != null)
		{
			StatusFooter.StatusText = "Chế độ Thêm Tag thép: Click chọn bất kỳ thanh thép hoặc chấm thép nào trên Mặt cắt / DCN (ESC để thoát).";
		}
		OOgc58Gw3W2();
	}

	private void R5uc8dqMQ7A()
	{
		r3Hc1uYw5MB = false;
		iWHc11tapiB = null;
		rDmc1qqef8o = null;
		if (AddStair2DTagButton != null)
		{
			((FrameworkElement)AddStair2DTagButton).Style = TryFindResource("DefaultButtonStyle") as Style;
		}
		if (AddStair2DTagButtonText != null)
		{
			AddStair2DTagButtonText.Text = "Thêm Tag";
		}
		if (Stair2DPreviewCanvas != null)
		{
			((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.SizeAll;
		}
		if (StatusFooter != null)
		{
			StatusFooter.StatusText = "Đã thoát chế độ Thêm Tag thép.";
		}
		OOgc58Gw3W2();
	}

	private void omfc8pU82xZ(object sender, RoutedEventArgs e)
	{
		if (qdic7N425Zq)
		{
			eCcc8tRPV1w();
			return;
		}
		R5uc8dqMQ7A();
		EUjc5VRLWEf();
		ibPc8oQKVYf();
		Fqwc87xdaE6();
		OY6c5T3qP98(bool_35: false);
		qdic7N425Zq = true;
		tnuc7cHafJ2 = 0;
		tKYc7Zg7dwJ = null;
		JUbc7Pt6eOk = null;
		X8Oc7ygZu86 = 0;
		NhWc7WK3nM9.Clear();
		Wbxc78u5gNs.Clear();
		if (AddStair2DDimButton != null)
		{
			((FrameworkElement)AddStair2DDimButton).Style = TryFindResource("PrimaryButtonStyle") as Style;
		}
		if (AddStair2DDimButtonText != null)
		{
			AddStair2DDimButtonText.Text = "Hủy Dim";
		}
		if (Stair2DPreviewCanvas != null)
		{
			((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.Cross;
			((UIElement)Stair2DPreviewCanvas).Focusable = true;
			((UIElement)Stair2DPreviewCanvas).Focus();
		}
		if (StatusFooter != null)
		{
			StatusFooter.StatusText = "Chế độ Thêm Dim: Click điểm thứ 1 (P1) → điểm thứ 2 (P2) → vị trí đặt đường Dim trên Mặt bằng hoặc Mặt cắt (Giữ Shift = Dim xiên theo 2 điểm, Chuột phải = lùi/thoát).";
		}
		OOgc58Gw3W2();
	}

	private void eCcc8tRPV1w()
	{
		qdic7N425Zq = false;
		tnuc7cHafJ2 = 0;
		tKYc7Zg7dwJ = null;
		JUbc7Pt6eOk = null;
		NhWc7WK3nM9.Clear();
		Wbxc78u5gNs.Clear();
		if (AddStair2DDimButton != null)
		{
			((FrameworkElement)AddStair2DDimButton).Style = TryFindResource("DefaultButtonStyle") as Style;
		}
		if (AddStair2DDimButtonText != null)
		{
			AddStair2DDimButtonText.Text = "Thêm Dim";
		}
		if (Stair2DPreviewCanvas != null)
		{
			((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.SizeAll;
		}
		OOgc58Gw3W2();
	}

	private void wh2c8zpYSQD(object sender, RoutedEventArgs e)
	{
		if (!yjKc7G6t7oW)
		{
			R5uc8dqMQ7A();
			eCcc8tRPV1w();
			ibPc8oQKVYf();
			Fqwc87xdaE6();
			OY6c5T3qP98(bool_35: false);
			yjKc7G6t7oW = true;
			pv7c7hnpAyB = null;
			bfOc7wgHD5u = null;
			if (DeleteStair2DAnnotButton != null)
			{
				((FrameworkElement)DeleteStair2DAnnotButton).Style = TryFindResource("PrimaryButtonStyle") as Style;
			}
			if (DeleteStair2DAnnotButtonText != null)
			{
				DeleteStair2DAnnotButtonText.Text = "Hủy xóa";
			}
			if (Stair2DPreviewCanvas != null)
			{
				((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.Cross;
			}
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Chế độ Xóa Tag/Dim: Di chuột và Click trái vào Tag thép hoặc đường Dim cần xóa (Hoặc bấm phím Delete / Chuột phải vào Tag, Dim bất kỳ lúc nào; ESC để thoát).";
			}
			OOgc58Gw3W2();
		}
		else
		{
			EUjc5VRLWEf();
		}
	}

	private void EUjc5VRLWEf()
	{
		if (yjKc7G6t7oW || pv7c7hnpAyB != null || bfOc7wgHD5u != null)
		{
			yjKc7G6t7oW = false;
			pv7c7hnpAyB = null;
			bfOc7wgHD5u = null;
			if (DeleteStair2DAnnotButton != null)
			{
				((FrameworkElement)DeleteStair2DAnnotButton).Style = TryFindResource("DefaultButtonStyle") as Style;
			}
			if (DeleteStair2DAnnotButtonText != null)
			{
				DeleteStair2DAnnotButtonText.Text = "Xóa";
			}
			if (Stair2DPreviewCanvas != null)
			{
				((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.SizeAll;
			}
			OOgc58Gw3W2();
		}
	}

	private void ijWc5nZT2TP(Stair2DRebarConfig stair2DRebarConfig_1 = null)
	{
		if (rrpc7zTR3wq || POIcuuwQNlB)
		{
			return;
		}
		Stair2DRebarConfig item = ((stair2DRebarConfig_1 != null) ? stair2DRebarConfig_1.Clone() : Wlgc83PfUU4().Clone());
		if (s89c7Qx71l7.Count >= 40)
		{
			Stair2DRebarConfig[] array = s89c7Qx71l7.ToArray();
			s89c7Qx71l7.Clear();
			for (int num = array.Length - 39; num >= 0; num--)
			{
				s89c7Qx71l7.Push(array[num]);
			}
		}
		s89c7Qx71l7.Push(item);
		Smhc76d0R9o.Clear();
		Gdyc5spZtDU();
	}

	private void Gdyc5spZtDU()
	{
		if (UndoStair2DButton != null)
		{
			((UIElement)UndoStair2DButton).IsEnabled = s89c7Qx71l7.Count > 0;
		}
		if (RedoStair2DButton != null)
		{
			((UIElement)RedoStair2DButton).IsEnabled = Smhc76d0R9o.Count > 0;
		}
	}

	private void i8ec5HTHDR9(object sender, RoutedEventArgs e)
	{
		if (s89c7Qx71l7.Count != 0)
		{
			Stair2DRebarConfig item = Wlgc83PfUU4().Clone();
			Smhc76d0R9o.Push(item);
			Stair2DRebarConfig stair2DRebarConfig_ = s89c7Qx71l7.Pop();
			YRPc8ZgxG75(stair2DRebarConfig_);
			Gdyc5spZtDU();
			ThFc5I38UGs(hO1cSnhc9D7());
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = $"Đã quay lại bước trước (Còn {s89c7Qx71l7.Count} bước Undo | Ctrl+Z).";
			}
		}
		else if (StatusFooter != null)
		{
			StatusFooter.StatusText = "Không còn bước thao tác nào trước đó để quay lại.";
		}
	}

	private void jLac5UDsKus(object sender, RoutedEventArgs e)
	{
		if (Smhc76d0R9o.Count != 0)
		{
			Stair2DRebarConfig item = Wlgc83PfUU4().Clone();
			s89c7Qx71l7.Push(item);
			Stair2DRebarConfig stair2DRebarConfig_ = Smhc76d0R9o.Pop();
			YRPc8ZgxG75(stair2DRebarConfig_);
			Gdyc5spZtDU();
			ThFc5I38UGs(hO1cSnhc9D7());
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = $"Đã đi tiếp bước thao tác (Còn {Smhc76d0R9o.Count} bước Redo | Ctrl+Y).";
			}
		}
		else if (StatusFooter != null)
		{
			StatusFooter.StatusText = "Không có bước thao tác nào để đi tiếp.";
		}
	}

	private bool f6Wc5LALc0h()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (Stair2DPreviewCanvas != null)
		{
			Point position = Mouse.GetPosition((IInputElement)Stair2DPreviewCanvas);
			if (!(position.X >= 0.0) || position.Y < 0.0 || position.X > ((FrameworkElement)Stair2DPreviewCanvas).ActualWidth || position.Y > ((FrameworkElement)Stair2DPreviewCanvas).ActualHeight)
			{
				return false;
			}
			Point point_ = o9uc52AIe4t(position);
			RebarTagPlacement qYFhHOFWwQY = YQyc5MSqlpE(point_);
			if (qYFhHOFWwQY == null)
			{
				DimensionHandle t8UhHqBSOPi = Nhhc5m3WbsU(point_);
				if (t8UhHqBSOPi != null)
				{
					ijWc5nZT2TP();
					if (!t8UhHqBSOPi.IsCustom)
					{
						sOic7sADlct.Add(t8UhHqBSOPi.DimKey);
					}
					else
					{
						pmZc7VME1EC.RemoveAll((Stair2DCustomDimItem d) => string.Equals(d.DimKey, t8UhHqBSOPi.DimKey, StringComparison.OrdinalIgnoreCase));
					}
					bfOc7wgHD5u = null;
					ThFc5I38UGs(hO1cSnhc9D7());
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã xóa đường Dim '" + t8UhHqBSOPi.DisplayText + "'. Bấm 'Quay lại' (Ctrl+Z) nếu muốn hoàn tác.";
					}
					return true;
				}
				return false;
			}
			ijWc5nZT2TP();
			if (qYFhHOFWwQY.IsCustom)
			{
				bhgc1zvopYC.RemoveAll((Stair2DCustomTagItem t) => string.Equals(t.TagKey, qYFhHOFWwQY.TagKey, StringComparison.OrdinalIgnoreCase));
			}
			else
			{
				QjZc1tEEVF3.Add(qYFhHOFWwQY.TagKey);
			}
			pv7c7hnpAyB = null;
			ThFc5I38UGs(hO1cSnhc9D7());
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = $"Đã xóa Tag thép #{qYFhHOFWwQY.Mark} ({qYFhHOFWwQY.SpecText}). Bấm 'Quay lại' (Ctrl+Z) nếu muốn hoàn tác.";
			}
			return true;
		}
		return false;
	}

	private void bGKc5Cd8Yxb(object sender, RoutedEventArgs e)
	{
		R5uc8dqMQ7A();
		eCcc8tRPV1w();
		EUjc5VRLWEf();
		ibPc8oQKVYf();
		Fqwc87xdaE6();
		ijWc5nZT2TP();
		sfNc1AoYkEO.Clear();
		sUwc1FH9aWi.Clear();
		FCuc1YkuiP8.Clear();
		WkDc8PkqIqn();
		SrUc1djuSxj.Clear();
		VVNc1pEMt1K.Clear();
		QjZc1tEEVF3.Clear();
		bhgc1zvopYC.Clear();
		pmZc7VME1EC.Clear();
		L6Kc7nNV0SK.Clear();
		sOic7sADlct.Clear();
		JDTc7aNGj4d.Clear();
		ThFc5I38UGs(hO1cSnhc9D7());
		if (StatusFooter != null)
		{
			StatusFooter.StatusText = "Đã đặt lại vị trí mặc định các cụm hình, Lưới/Dầm/Mặt cắt, Tag thép, đường Dim và cấu hình thép tùy chỉnh (Bấm 'Quay lại' / Ctrl+Z nếu muốn hoàn tác).";
		}
	}

	private void cLKc5iRMLc0(object sender, RoutedEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		S48c1crPZFm = 1.0;
		My1c1Tkl3om = default;
		OOgc58Gw3W2();
	}

	private void EQSc5eK44Tu(object sender, SizeChangedEventArgs e)
	{
		object mainTabControl = MainTabControl;
		if (mainTabControl != null && ((Selector)mainTabControl).SelectedIndex == 1)
		{
			try
			{
				ThFc5I38UGs(hO1cSnhc9D7());
			}
			catch
			{
			}
		}
	}

	private void vaBc5lOYnE4(object sender, MouseWheelEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		if (Stair2DPreviewCanvas != null && wWPc1NyUQ3j != null)
		{
			Point position = e.GetPosition((IInputElement)Stair2DPreviewCanvas);
			Point val = o9uc52AIe4t(position);
			double num = ((e.Delta > 0) ? 1.16 : 0.8620689655172414);
			double s48c1crPZFm = Math.Max(0.25, Math.Min(12.0, S48c1crPZFm * num));
			S48c1crPZFm = s48c1crPZFm;
			double num2 = Math.Max(30.0, ((FrameworkElement)Stair2DPreviewCanvas).ActualWidth);
			double num3 = Math.Max(30.0, ((FrameworkElement)Stair2DPreviewCanvas).ActualHeight);
			double num4 = Math.Max(100.0, wWPc1NyUQ3j.OuterWidthMm);
			double num5 = Math.Max(100.0, wWPc1NyUQ3j.OuterHeightMm);
			double num6 = Math.Max(0.002, Math.Min((num2 - 48.0) / num4, (num3 - 48.0) / num5));
			double num7 = Math.Max(0.002, num6 * S48c1crPZFm);
			double num8 = (num2 - num4 * num7) * 0.5;
			double num9 = (num3 - num5 * num7) * 0.5;
			My1c1Tkl3om = new Vector(position.X - (num8 + val.X * num7), position.Y - (num9 + (num5 - val.Y) * num7));
			OOgc58Gw3W2();
			e.Handled = true;
		}
	}

	private RebarTagPlacement YQyc5MSqlpE(Point point_21)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (wWPc1NyUQ3j?.TagHandles != null)
		{
			double num = Math.Max(6.0, 4.0 / Math.Max(1E-06, VbCc1kEXNNJ));
			RebarTagPlacement result = null;
			double num2 = double.MaxValue;
			for (int num3 = wWPc1NyUQ3j.TagHandles.Count - 1; num3 >= 0; num3--)
			{
				RebarTagPlacement rebarTagPlacement2 = wWPc1NyUQ3j.TagHandles[num3];
				if (rebarTagPlacement2 != null)
				{
					Rect hitBoundsMm = rebarTagPlacement2.HitBoundsMm;
					if (!hitBoundsMm.IsEmpty)
					{
						Rect hitBoundsMm2 = rebarTagPlacement2.HitBoundsMm;
						hitBoundsMm2.Inflate(num, num);
						if (hitBoundsMm2.Contains(point_21))
						{
							Point val = new Point(hitBoundsMm2.Left + hitBoundsMm2.Width * 0.5, hitBoundsMm2.Top + hitBoundsMm2.Height * 0.5);
							Vector val2 = point_21 - val;
							double length = val2.Length;
							if (length < num2)
							{
								num2 = length;
								result = rebarTagPlacement2;
							}
						}
					}
				}
			}
			return result;
		}
		return null;
	}

	private bool JKQc59hbD12(Point point_21, out RebarTagPlacement rebarTagPlacement_1, out int int_11)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		rebarTagPlacement_1 = null;
		int_11 = -1;
		if (wWPc1NyUQ3j?.TagHandles == null || wWPc1NyUQ3j.TagHandles.Count == 0)
		{
			return false;
		}
		double num = Math.Max(22.0, 8.5 / Math.Max(1E-06, VbCc1kEXNNJ));
		for (int num2 = wWPc1NyUQ3j.TagHandles.Count - 1; num2 >= 0; num2--)
		{
			RebarTagPlacement rebarTagPlacement2 = wWPc1NyUQ3j.TagHandles[num2];
			if (rebarTagPlacement2 != null && rebarTagPlacement2.PickPointsScene != null && rebarTagPlacement2.PickPointsScene.Count != 0)
			{
				bool flag = !string.IsNullOrEmpty(Iwbc716DwMr) && string.Equals(rebarTagPlacement2.BlockKey, Iwbc716DwMr, StringComparison.OrdinalIgnoreCase) && rebarTagPlacement2.Mark == H3bc77tXclu;
				for (int i = 0; i < rebarTagPlacement2.PickPointsScene.Count; i++)
				{
					Point val = rebarTagPlacement2.PickPointsScene[i];
					double num3 = Math.Sqrt((point_21.X - val.X) * (point_21.X - val.X) + (point_21.Y - val.Y) * (point_21.Y - val.Y));
					if (flag)
					{
						num3 *= 0.65;
					}
					if (!(num3 > num))
					{
						num = num3;
						rebarTagPlacement_1 = rebarTagPlacement2;
						int_11 = i;
					}
				}
			}
		}
		if (rebarTagPlacement_1 == null)
		{
			return false;
		}
		return int_11 >= 0;
	}

	private Point Wv4c5xDsSFe(Point point_21, string string_30, int int_11, bool bool_35)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (wWPc1NyUQ3j?.RebarTargets == null || wWPc1NyUQ3j.RebarTargets.Count == 0)
		{
			return point_21;
		}
		double num = Math.Max(75.0, 26.0 / Math.Max(1E-06, VbCc1kEXNNJ));
		double num2 = num;
		System.Windows.Point? val = null;
		Vector val2;
		foreach (StairRebarTagAnchor rebarTarget in wWPc1NyUQ3j.RebarTargets)
		{
			if (rebarTarget == null || !string.Equals(rebarTarget.BlockKey, string_30, StringComparison.OrdinalIgnoreCase) || rebarTarget.Mark != int_11)
			{
				continue;
			}
			if (!rebarTarget.IsDot)
			{
				if (!bool_35)
				{
					Point value = d4qc5JtmlGW(point_21, rebarTarget.SegStartScene, rebarTarget.SegEndScene, out var double_);
					if (double_ <= num2)
					{
						num2 = double_;
						val = value;
					}
				}
				continue;
			}
			val2 = point_21 - rebarTarget.DotCenterScene;
			double num3 = val2.Length;
			if (bool_35)
			{
				num3 *= 0.7;
			}
			if (num3 <= num2)
			{
				num2 = num3;
				val = rebarTarget.DotCenterScene;
			}
		}
		if (!val.HasValue)
		{
			foreach (StairRebarTagAnchor rebarTarget2 in wWPc1NyUQ3j.RebarTargets)
			{
				if (rebarTarget2 == null || !string.Equals(rebarTarget2.BlockKey, string_30, StringComparison.OrdinalIgnoreCase) || rebarTarget2.Mark != int_11)
				{
					continue;
				}
				if (rebarTarget2.IsDot)
				{
					val2 = point_21 - rebarTarget2.DotCenterScene;
					double length = val2.Length;
					if (length <= num * 1.4 && length < num2)
					{
						num2 = length;
						val = rebarTarget2.DotCenterScene;
					}
				}
				else
				{
					Point value2 = d4qc5JtmlGW(point_21, rebarTarget2.SegStartScene, rebarTarget2.SegEndScene, out var double_2);
					if (double_2 <= num * 1.4 && double_2 < num2)
					{
						num2 = double_2;
						val = value2;
					}
				}
			}
			return val ?? point_21;
		}
		return val.Value;
	}

	private DimensionHandle Nhhc5m3WbsU(Point point_21)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (wWPc1NyUQ3j?.DimHandles == null || wWPc1NyUQ3j.DimHandles.Count == 0)
		{
			return null;
		}
		double num = Math.Max(20.0, 7.0 / Math.Max(1E-06, VbCc1kEXNNJ));
		DimensionHandle result = null;
		double num2 = num;
		for (int num3 = wWPc1NyUQ3j.DimHandles.Count - 1; num3 >= 0; num3--)
		{
			DimensionHandle dimensionHandle2 = wWPc1NyUQ3j.DimHandles[num3];
			if (dimensionHandle2 != null)
			{
				d4qc5JtmlGW(point_21, dimensionHandle2.DimLineP1Scene, dimensionHandle2.DimLineP2Scene, out var double_);
				if (!(double_ > num2))
				{
					num2 = double_;
					result = dimensionHandle2;
				}
				else
				{
					Rect hitBoundsMm = dimensionHandle2.HitBoundsMm;
					if (!hitBoundsMm.IsEmpty)
					{
						Rect hitBoundsMm2 = dimensionHandle2.HitBoundsMm;
						hitBoundsMm2.Inflate(num * 0.35, num * 0.35);
						if (hitBoundsMm2.Contains(point_21) && double_ <= num * 1.6 && double_ < num2)
						{
							num2 = double_;
							result = dimensionHandle2;
						}
					}
				}
			}
		}
		return result;
	}

	private void ItEc5jRTWXZ(Point point_21, out string string_30, out Point point_22, out double double_19)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		string_30 = "MC_1";
		point_22 = new Point(0.0, 0.0);
		double_19 = 1.0;
		if (wWPc1NyUQ3j?.BlockHandles == null || wWPc1NyUQ3j.BlockHandles.Count == 0)
		{
			return;
		}
		DrawingBlockFrame cMh7dkctSC5QkWpAI127 = null;
		double num = double.MaxValue;
		foreach (DrawingBlockFrame blockHandle in wWPc1NyUQ3j.BlockHandles)
		{
			if (blockHandle != null && !string.Equals(blockHandle.BlockKey, "BOM", StringComparison.OrdinalIgnoreCase))
			{
				Rect boundsMm = blockHandle.BoundsMm;
				if (boundsMm.Contains(point_21))
				{
					cMh7dkctSC5QkWpAI127 = blockHandle;
					break;
				}
				boundsMm = blockHandle.BoundsMm;
				double left = boundsMm.Left;
				boundsMm = blockHandle.BoundsMm;
				double num2 = (left + boundsMm.Right) * 0.5;
				boundsMm = blockHandle.BoundsMm;
				double top = boundsMm.Top;
				boundsMm = blockHandle.BoundsMm;
				double num3 = (top + boundsMm.Bottom) * 0.5;
				double num4 = Math.Sqrt((point_21.X - num2) * (point_21.X - num2) + (point_21.Y - num3) * (point_21.Y - num3));
				if (num4 < num)
				{
					num = num4;
					cMh7dkctSC5QkWpAI127 = blockHandle;
				}
			}
		}
		if (cMh7dkctSC5QkWpAI127 != null)
		{
			string_30 = cMh7dkctSC5QkWpAI127.BlockKey;
			point_22 = cMh7dkctSC5QkWpAI127.OriginScene;
			double_19 = ((cMh7dkctSC5QkWpAI127.LinearScale <= 0.0001) ? 1.0 : cMh7dkctSC5QkWpAI127.LinearScale);
		}
	}

	private PlanElementHandle ztSc5N0ZFA5(Point point_21)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		if (wWPc1NyUQ3j?.PlanElementHandles == null || wWPc1NyUQ3j.PlanElementHandles.Count == 0)
		{
			return null;
		}
		double num = Math.Max(22.0, 7.5 / Math.Max(1E-06, VbCc1kEXNNJ));
		PlanElementHandle result = null;
		double num2 = double.MaxValue;
		for (int num3 = wWPc1NyUQ3j.PlanElementHandles.Count - 1; num3 >= 0; num3--)
		{
			PlanElementHandle planElementHandle2 = wWPc1NyUQ3j.PlanElementHandles[num3];
			if (planElementHandle2 == null)
			{
				continue;
			}
			double num4 = 0.0;
			if (planElementHandle2.ElementKey != null)
			{
				if (planElementHandle2.ElementKey.StartsWith("COL_", StringComparison.OrdinalIgnoreCase))
				{
					num4 = -12.0;
				}
				else if (planElementHandle2.ElementKey.StartsWith("GRID_", StringComparison.OrdinalIgnoreCase))
				{
					num4 = 6.0;
				}
			}
			Rect hitBoundsMm = planElementHandle2.HitBoundsMm;
			if (!hitBoundsMm.IsEmpty)
			{
				Rect hitBoundsMm2 = planElementHandle2.HitBoundsMm;
				hitBoundsMm2.Inflate(num * 0.45, num * 0.45);
				if (hitBoundsMm2.Contains(point_21))
				{
					d4qc5JtmlGW(point_21, planElementHandle2.SegStartScene, planElementHandle2.SegEndScene, out var double_);
					double num5 = double_ + num4;
					if (num5 < num2)
					{
						num2 = num5;
						result = planElementHandle2;
					}
					continue;
				}
			}
			d4qc5JtmlGW(point_21, planElementHandle2.SegStartScene, planElementHandle2.SegEndScene, out var double_2);
			if (double_2 <= num)
			{
				double num6 = double_2 + num4;
				if (num6 < num2)
				{
					num2 = num6;
					result = planElementHandle2;
				}
			}
		}
		return result;
	}

	private PlanElementHandle jHNc5coqhJR()
	{
		if (string.IsNullOrEmpty(gGHc1XpfhrB) || wWPc1NyUQ3j?.PlanElementHandles == null)
		{
			return null;
		}
		return wWPc1NyUQ3j.PlanElementHandles.FirstOrDefault((PlanElementHandle planElementHandle_0) => planElementHandle_0 != null && string.Equals(planElementHandle_0.ElementKey, gGHc1XpfhrB, StringComparison.OrdinalIgnoreCase));
	}

	private void OY6c5T3qP98(bool bool_35 = true)
	{
		bool num = !string.IsNullOrEmpty(gGHc1XpfhrB) || nRvc10W42DH;
		gGHc1XpfhrB = null;
		nRvc10W42DH = false;
		W1Bc12waw6D = 0;
		C01c1I4aBhg = null;
		dp2c1yUx3M1 = null;
		FGKc1SFxyjr = string.Empty;
		NhWc7WK3nM9.Clear();
		if (num && Stair2DPreviewCanvas != null && !qdic7N425Zq && !r3Hc1uYw5MB && !yjKc7G6t7oW && !qsKc1a8RrQI && !iBUc7XKljYa)
		{
			((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.SizeAll;
		}
		if (num & bool_35)
		{
			OOgc58Gw3W2();
		}
	}

	private void KRuc53MX1n3(PlanElementHandle planElementHandle_0, bool bool_35 = true)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (planElementHandle_0 == null || !planElementHandle_0.IsStructuralMember)
		{
			return;
		}
		Rapc5DsBgTM();
		gGHc1XpfhrB = planElementHandle_0.ElementKey;
		nRvc10W42DH = bool_35;
		W1Bc12waw6D = 0;
		C01c1I4aBhg = null;
		dp2c1yUx3M1 = null;
		FGKc1SFxyjr = string.Empty;
		X8Oc7ygZu86 = 0;
		NhWc7WK3nM9.Clear();
		Wbxc78u5gNs.Clear();
		q1ac8qxamEa(planElementHandle_0.CenterPointScene);
		if (Stair2DPreviewCanvas != null)
		{
			((UIElement)Stair2DPreviewCanvas).Focusable = true;
			((UIElement)Stair2DPreviewCanvas).Focus();
			if (bool_35)
			{
				((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.Cross;
			}
		}
		OOgc58Gw3W2();
		if (StatusFooter != null)
		{
			StatusFooter.StatusText = ((!bool_35) ? ("Đã chọn '" + planElementHandle_0.DisplayTitle + "' trên Mặt bằng — Bấm phím M hoặc nút 'Move 2 điểm (MV)' để di chuyển có truy bắt điểm.") : ("Đang chọn '" + planElementHandle_0.DisplayTitle + "' — Click chọn Điểm gốc (P1) → Điểm đích (P2) để Move như Revit (Có truy bắt điểm END/MID/CEN/INT/PERP/GRID, giữ Shift khóa ngang/dọc, hoặc nhấn giữ kéo trực tiếp)."));
		}
	}

	private void v5ec5Zl3KUr(Point point_21, Point point_22)
	{
		PlanElementHandle planElementHandle2 = jHNc5coqhJR();
		if (planElementHandle2 == null || string.IsNullOrEmpty(planElementHandle2.ElementKey))
		{
			return;
		}
		double num = Math.Max(0.1, planElementHandle2.PlanScaleRatio);
		double num2 = (point_22.X - point_21.X) * num;
		double num3 = (point_22.Y - point_21.Y) * num;
		if (!string.Equals(planElementHandle2.ConstrainAxis, "X", StringComparison.OrdinalIgnoreCase))
		{
			if (string.Equals(planElementHandle2.ConstrainAxis, "Y", StringComparison.OrdinalIgnoreCase))
			{
				num2 = 0.0;
			}
		}
		else
		{
			num3 = 0.0;
		}
		StairPlanPoint stairPlanPoint = ((FCuc1YkuiP8.TryGetValue(planElementHandle2.ElementKey, out var value) && value != null) ? new StairPlanPoint(value.X, value.Y) : new StairPlanPoint(0.0, 0.0));
		double num4 = Math.Round(stairPlanPoint.X + num2, 1);
		double num5 = Math.Round(stairPlanPoint.Y + num3, 1);
		ijWc5nZT2TP();
		FCuc1YkuiP8[planElementHandle2.ElementKey] = new StairPlanPoint(num4, num5);
		if (string.Equals(planElementHandle2.ElementKey, "BEAM_DCN", StringComparison.OrdinalIgnoreCase) || string.Equals(planElementHandle2.ElementKey, "BEAM_DCT", StringComparison.OrdinalIgnoreCase) || string.Equals(planElementHandle2.ElementKey, "BEAM_DDT", StringComparison.OrdinalIgnoreCase))
		{
			WkDc8PkqIqn();
		}
		string displayTitle = planElementHandle2.DisplayTitle;
		W1Bc12waw6D = 0;
		C01c1I4aBhg = null;
		dp2c1yUx3M1 = null;
		FGKc1SFxyjr = string.Empty;
		NhWc7WK3nM9.Clear();
		ThFc5I38UGs(hO1cSnhc9D7());
		if (StatusFooter != null)
		{
			StatusFooter.StatusText = $"Đã Move '{displayTitle}' thêm (ΔX = {num2:0.#} mm, ΔY = {num3:0.#} mm) → Tổng độ lệch: ({num4:0.#}, {num5:0.#}) mm. Click P1 để Move tiếp hoặc bấm ESC để hoàn tất.";
		}
	}

	private Border VbNc5Pgcnx7(PlanElementHandle planElementHandle_0)
	{
		StairPlanPoint stairPlanPoint = ((FCuc1YkuiP8.TryGetValue(planElementHandle_0.ElementKey, out var value) && value != null) ? value : new StairPlanPoint(0.0, 0.0));
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		string value2;
		if (nRvc10W42DH)
		{
			value2 = ((W1Bc12waw6D == 0) ? "Move (MV): Click chọn Điểm gốc P1 (END/MID/CEN/INT/GRID) hoặc nhấn giữ kéo trực tiếp" : "Move (MV): Click chọn Điểm đích P2 hoặc gõ khoảng cách (mm) + Enter (Giữ Shift khóa phương)");
		}
		else
		{
			value2 = "Bấm phím M hoặc nút Move để di chuyển 2 điểm";
		}
		stackPanel.Children.Add(new TextBlock
		{
			Text = $"ĐANG CHỌN: {planElementHandle_0.DisplayTitle}   |   Độ lệch: ΔX = {stairPlanPoint.X:0.#} mm, ΔY = {stairPlanPoint.Y:0.#} mm   |   {value2}",
			Foreground = FtwcOWYSnvH,
			FontSize = 11.1,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		});
		Button button = new Button
		{
			Content = ((!nRvc10W42DH) ? "Move 2 điểm (MV)" : "Chọn lại P1 (MV)"),
			Height = 22.0,
			Padding = new Thickness(8.0, 0.0, 8.0, 0.0),
			Margin = new Thickness(10.0, 0.0, 0.0, 0.0),
			FontSize = 10.8,
			Cursor = Cursors.Hand,
			Tag = "REBAR_HUD"
		};
		if (TryFindResource(nRvc10W42DH ? "PrimaryButtonStyle" : "DefaultButtonStyle") is Style style)
		{
			button.Style = style;
		}
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			nRvc10W42DH = true;
			W1Bc12waw6D = 0;
			FGKc1SFxyjr = string.Empty;
			OOgc58Gw3W2();
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Chế độ Move '" + planElementHandle_0.DisplayTitle + "': Click chọn Điểm gốc P1 → Điểm đích P2 (hỗ trợ truy bắt điểm OSNAP).";
			}
		};
		stackPanel.Children.Add(button);
		if (!(Math.Abs(stairPlanPoint.X) <= 0.1) || Math.Abs(stairPlanPoint.Y) > 0.1)
		{
			Button button2 = new Button
			{
				Content = "Đặt lại (0,0)",
				Height = 22.0,
				Padding = new Thickness(8.0, 0.0, 8.0, 0.0),
				Margin = new Thickness(6.0, 0.0, 0.0, 0.0),
				FontSize = 10.8,
				Cursor = Cursors.Hand,
				Tag = "REBAR_HUD"
			};
			if (TryFindResource("DefaultButtonStyle") is Style style2)
			{
				button2.Style = style2;
			}
			button2.Click += (object sender, RoutedEventArgs e) =>
			{
				ijWc5nZT2TP();
				FCuc1YkuiP8.Remove(planElementHandle_0.ElementKey);
				WkDc8PkqIqn();
				ThFc5I38UGs(hO1cSnhc9D7());
				if (StatusFooter != null)
				{
					StatusFooter.StatusText = "Đã khôi phục vị trí gốc (0, 0) cho '" + planElementHandle_0.DisplayTitle + "'.";
				}
			};
			stackPanel.Children.Add(button2);
		}
		return new Border
		{
			Tag = "REBAR_HUD",
			Background = NETcOubHNY0,
			BorderBrush = FtwcOWYSnvH,
			BorderThickness = new Thickness(1.2),
			CornerRadius = new CornerRadius(4.0),
			Padding = new Thickness(10.0, 4.0, 10.0, 4.0),
			IsHitTestVisible = true,
			Child = stackPanel
		};
	}

	private StairRebarTagAnchor JGRc5RamYI2(Point point_21, out Point point_22)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		point_22 = point_21;
		if (wWPc1NyUQ3j?.RebarTargets == null || wWPc1NyUQ3j.RebarTargets.Count == 0)
		{
			return null;
		}
		double num = Math.Max(34.0, 12.5 / Math.Max(1E-06, VbCc1kEXNNJ));
		StairRebarTagAnchor stairRebarTagAnchor = null;
		Point dotCenterScene;
		foreach (StairRebarTagAnchor rebarTarget in wWPc1NyUQ3j.RebarTargets)
		{
			if (rebarTarget != null && rebarTarget.IsDot)
			{
				double x = point_21.X;
				dotCenterScene = rebarTarget.DotCenterScene;
				double num2 = x - dotCenterScene.X;
				double x2 = point_21.X;
				dotCenterScene = rebarTarget.DotCenterScene;
				double num3 = num2 * (x2 - dotCenterScene.X);
				double y = point_21.Y;
				dotCenterScene = rebarTarget.DotCenterScene;
				double num4 = y - dotCenterScene.Y;
				double y2 = point_21.Y;
				dotCenterScene = rebarTarget.DotCenterScene;
				double num5 = Math.Sqrt(num3 + num4 * (y2 - dotCenterScene.Y));
				if (num5 <= num)
				{
					num = num5;
					stairRebarTagAnchor = rebarTarget;
					point_22 = rebarTarget.DotCenterScene;
				}
			}
		}
		if (stairRebarTagAnchor != null)
		{
			return stairRebarTagAnchor;
		}
		double num6 = Math.Max(45.0, 18.0 / Math.Max(1E-06, VbCc1kEXNNJ));
		StairRebarTagAnchor result = null;
		foreach (StairRebarTagAnchor rebarTarget2 in wWPc1NyUQ3j.RebarTargets)
		{
			if (rebarTarget2 == null)
			{
				continue;
			}
			if (rebarTarget2.IsDot)
			{
				double x3 = point_21.X;
				dotCenterScene = rebarTarget2.DotCenterScene;
				double num7 = x3 - dotCenterScene.X;
				double x4 = point_21.X;
				dotCenterScene = rebarTarget2.DotCenterScene;
				double num8 = num7 * (x4 - dotCenterScene.X);
				double y3 = point_21.Y;
				dotCenterScene = rebarTarget2.DotCenterScene;
				double num9 = y3 - dotCenterScene.Y;
				double y4 = point_21.Y;
				dotCenterScene = rebarTarget2.DotCenterScene;
				double num10 = Math.Sqrt(num8 + num9 * (y4 - dotCenterScene.Y)) * 0.65;
				if (num10 <= num6)
				{
					num6 = num10;
					result = rebarTarget2;
					point_22 = rebarTarget2.DotCenterScene;
				}
			}
			else
			{
				Point val = d4qc5JtmlGW(point_21, rebarTarget2.SegStartScene, rebarTarget2.SegEndScene, out var double_);
				if (double_ <= num6)
				{
					num6 = double_;
					result = rebarTarget2;
					point_22 = val;
				}
			}
		}
		return result;
	}

	private static Point d4qc5JtmlGW(Point point_21, Point point_22, Point point_23, out double double_19)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		double num = point_23.X - point_22.X;
		double num2 = point_23.Y - point_22.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double val = ((point_21.X - point_22.X) * num + (point_21.Y - point_22.Y) * num2) / num3;
			val = Math.Max(0.0, Math.Min(1.0, val));
			Point result = new Point(point_22.X + val * num, point_22.Y + val * num2);
			double_19 = Math.Sqrt((point_21.X - result.X) * (point_21.X - result.X) + (point_21.Y - result.Y) * (point_21.Y - result.Y));
			return result;
		}
		double_19 = Math.Sqrt((point_21.X - point_22.X) * (point_21.X - point_22.X) + (point_21.Y - point_22.Y) * (point_21.Y - point_22.Y));
		return point_22;
	}

	private void Rapc5DsBgTM(bool bool_35 = true)
	{
		ONgc7uLyGI7 = null;
		Iwbc716DwMr = null;
		H3bc77tXclu = 0;
		CkXcOR6xqC6 = null;
		if (bool_35)
		{
			OOgc58Gw3W2();
		}
	}

	private List<StairRebarDefinition> G0Qc5bkTsaK(Point point_21)
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		List<StairRebarDefinition> list = new List<StairRebarDefinition>();
		if (wWPc1NyUQ3j?.SelectableRebars == null || wWPc1NyUQ3j.SelectableRebars.Count == 0)
		{
			return list;
		}
		double num = Math.Max(38.0, 12.5 / Math.Max(1E-06, VbCc1kEXNNJ));
		List<KeyValuePair<StairRebarDefinition, double>> list2 = new List<KeyValuePair<StairRebarDefinition, double>>();
		foreach (StairRebarDefinition selectableRebar in wWPc1NyUQ3j.SelectableRebars)
		{
			if (selectableRebar == null)
			{
				continue;
			}
			double num2 = double.MaxValue;
			if (!selectableRebar.IsDotGroup)
			{
				if (selectableRebar.PointsScene == null || selectableRebar.PointsScene.Count < 2)
				{
					continue;
				}
				for (int i = 0; i + 1 < selectableRebar.PointsScene.Count; i++)
				{
					d4qc5JtmlGW(point_21, selectableRebar.PointsScene[i], selectableRebar.PointsScene[i + 1], out var double_);
					if (!(double_ >= num2))
					{
						num2 = double_;
					}
				}
			}
			else
			{
				if (selectableRebar.DotCentersScene == null)
				{
					continue;
				}
				for (int j = 0; j < selectableRebar.DotCentersScene.Count; j++)
				{
					Point val = selectableRebar.DotCentersScene[j];
					double num3 = Math.Sqrt((point_21.X - val.X) * (point_21.X - val.X) + (point_21.Y - val.Y) * (point_21.Y - val.Y)) * 0.85;
					if (!(num3 >= num2))
					{
						num2 = num3;
					}
				}
			}
			if (num2 <= num)
			{
				list2.Add(new KeyValuePair<StairRebarDefinition, double>(selectableRebar, num2));
			}
		}
		if (list2.Count != 0)
		{
			list2.Sort((KeyValuePair<StairRebarDefinition, double> a, KeyValuePair<StairRebarDefinition, double> b) => a.Value.CompareTo(b.Value));
			double value = list2[0].Value;
			double num4 = Math.Max(22.0, num * 0.65);
			for (int num5 = 0; num5 < list2.Count; num5++)
			{
				if (!(list2[num5].Value > value + num4))
				{
					list.Add(list2[num5].Key);
				}
			}
			return list;
		}
		return list;
	}

	private string YHBc5vjXJbx(StairRebarDefinition stairRebarDefinition_0, int int_11, int int_12)
	{
		if (stairRebarDefinition_0 != null)
		{
			string value = (string.IsNullOrWhiteSpace(stairRebarDefinition_0.Note) ? stairRebarDefinition_0.Role : stairRebarDefinition_0.Note);
			string value2 = ((int_12 <= 1) ? string.Empty : $" [Click tiếp tại chỗ để đổi thanh trùng ({int_11 + 1}/{int_12})]");
			if (!stairRebarDefinition_0.IsDotGroup)
			{
				string value3 = ((stairRebarDefinition_0.SegmentLengthsMm != null && stairRebarDefinition_0.SegmentLengthsMm.Count > 0) ? string.Join(" + ", stairRebarDefinition_0.SegmentLengthsMm.Select((int x) => x.ToString("0", CultureInfo.InvariantCulture))) : "0");
				return $"Đang chọn thép #{stairRebarDefinition_0.Mark} ({stairRebarDefinition_0.SpecText}) — {value} | Các đoạn: {value3} = {stairRebarDefinition_0.TotalLengthMm:0} mm{value2} (ESC hoặc click ra ngoài để bỏ chọn).";
			}
			int value4 = stairRebarDefinition_0.DotCentersScene?.Count ?? 0;
			return $"Đang chọn thép #{stairRebarDefinition_0.Mark} ({stairRebarDefinition_0.SpecText}) — {value} | Nhóm {value4} chấm thép phân bố ngang{value2} (ESC hoặc click ra ngoài để bỏ chọn).";
		}
		return string.Empty;
	}

	private bool OYMc5B4y1vL(Point point_21)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		List<StairRebarDefinition> list = G0Qc5bkTsaK(point_21);
		if (list.Count == 0)
		{
			return false;
		}
		double num = Math.Max(42.0, 14.0 / Math.Max(1E-06, VbCc1kEXNNJ));
		Vector val = point_21 - yuEc7OqmnNw;
		if (!(val.Length <= num) || string.IsNullOrEmpty(ONgc7uLyGI7))
		{
			zLXc7qDf5L9 = 0;
		}
		else
		{
			zLXc7qDf5L9++;
		}
		yuEc7OqmnNw = point_21;
		int num2 = zLXc7qDf5L9 % list.Count;
		StairRebarDefinition stairRebarDefinition2 = list[num2];
		ONgc7uLyGI7 = stairRebarDefinition2.RebarKey;
		Iwbc716DwMr = stairRebarDefinition2.BlockKey;
		H3bc77tXclu = stairRebarDefinition2.Mark;
		CkXcOR6xqC6 = stairRebarDefinition2.OverrideKey;
		OOgc58Gw3W2();
		if (StatusFooter != null)
		{
			StatusFooter.StatusText = YHBc5vjXJbx(stairRebarDefinition2, num2, list.Count);
		}
		return true;
	}

	private void JNsc5GHJBCg(RebarTagPlacement rebarTagPlacement_1)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		if (rebarTagPlacement_1 == null || wWPc1NyUQ3j?.SelectableRebars == null)
		{
			return;
		}
		StairRebarDefinition stairRebarDefinition2 = null;
		if (!string.IsNullOrEmpty(rebarTagPlacement_1.TagKey))
		{
			stairRebarDefinition2 = wWPc1NyUQ3j.SelectableRebars.FirstOrDefault((StairRebarDefinition r) => r != null && string.Equals(r.BlockKey, rebarTagPlacement_1.BlockKey, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(r.Role) && rebarTagPlacement_1.TagKey.IndexOf(r.Role, StringComparison.OrdinalIgnoreCase) >= 0);
		}
		if (stairRebarDefinition2 == null && rebarTagPlacement_1.PickPointsScene != null && rebarTagPlacement_1.PickPointsScene.Count > 0)
		{
			Point val = rebarTagPlacement_1.PickPointsScene[0];
			double num = double.MaxValue;
			foreach (StairRebarDefinition selectableRebar in wWPc1NyUQ3j.SelectableRebars)
			{
				if (selectableRebar == null || !string.Equals(selectableRebar.BlockKey, rebarTagPlacement_1.BlockKey, StringComparison.OrdinalIgnoreCase) || selectableRebar.Mark != rebarTagPlacement_1.Mark)
				{
					continue;
				}
				double num2 = double.MaxValue;
				if (!selectableRebar.IsDotGroup || selectableRebar.DotCentersScene == null)
				{
					if (!selectableRebar.IsDotGroup && selectableRebar.PointsScene != null && selectableRebar.PointsScene.Count >= 2)
					{
						for (int num3 = 0; num3 + 1 < selectableRebar.PointsScene.Count; num3++)
						{
							d4qc5JtmlGW(val, selectableRebar.PointsScene[num3], selectableRebar.PointsScene[num3 + 1], out var double_);
							if (!(double_ >= num2))
							{
								num2 = double_;
							}
						}
					}
				}
				else
				{
					for (int num4 = 0; num4 < selectableRebar.DotCentersScene.Count; num4++)
					{
						Vector val2 = selectableRebar.DotCentersScene[num4] - val;
						double length = val2.Length;
						if (length < num2)
						{
							num2 = length;
						}
					}
				}
				if (num2 < num)
				{
					num = num2;
					stairRebarDefinition2 = selectableRebar;
				}
			}
		}
		if (stairRebarDefinition2 == null)
		{
			stairRebarDefinition2 = wWPc1NyUQ3j.SelectableRebars.FirstOrDefault((StairRebarDefinition r) => r != null && string.Equals(r.BlockKey, rebarTagPlacement_1.BlockKey, StringComparison.OrdinalIgnoreCase) && r.Mark == rebarTagPlacement_1.Mark && !r.IsDotGroup) ?? wWPc1NyUQ3j.SelectableRebars.FirstOrDefault((StairRebarDefinition r) => r != null && string.Equals(r.BlockKey, rebarTagPlacement_1.BlockKey, StringComparison.OrdinalIgnoreCase) && r.Mark == rebarTagPlacement_1.Mark);
		}
		if (stairRebarDefinition2 != null)
		{
			ONgc7uLyGI7 = stairRebarDefinition2.RebarKey;
			Iwbc716DwMr = stairRebarDefinition2.BlockKey;
			H3bc77tXclu = stairRebarDefinition2.Mark;
			CkXcOR6xqC6 = stairRebarDefinition2.OverrideKey;
			OOgc58Gw3W2();
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = YHBc5vjXJbx(stairRebarDefinition2, 0, 1);
			}
		}
	}

	private static bool FVNc5hw6kiY(DependencyObject dependencyObject_0)
	{
		while (true)
		{
			if (dependencyObject_0 == null)
			{
				return false;
			}
			if (dependencyObject_0 is FrameworkElement frameworkElement && string.Equals(frameworkElement.Tag as string, "REBAR_HUD", StringComparison.OrdinalIgnoreCase))
			{
				break;
			}
			if (dependencyObject_0 is ButtonBase || dependencyObject_0 is System.Windows.Controls.ComboBox || dependencyObject_0 is ComboBoxItem || dependencyObject_0 is System.Windows.Controls.TextBox)
			{
				return true;
			}
			DependencyObject val = null;
			try
			{
				if (dependencyObject_0 is Visual || dependencyObject_0 is Visual3D)
				{
					val = VisualTreeHelper.GetParent(dependencyObject_0);
				}
			}
			catch
			{
			}
			if (val == null)
			{
				try
				{
					val = LogicalTreeHelper.GetParent(dependencyObject_0);
				}
				catch
				{
				}
			}
			dependencyObject_0 = val;
		}
		return true;
	}

	private StairRebarDefinition gCyc5wSXYhq()
	{
		if (!string.IsNullOrEmpty(ONgc7uLyGI7) && wWPc1NyUQ3j?.SelectableRebars != null)
		{
			StairRebarDefinition stairRebarDefinition2 = wWPc1NyUQ3j.SelectableRebars.FirstOrDefault((StairRebarDefinition stairRebarDefinition_0) => stairRebarDefinition_0 != null && string.Equals(stairRebarDefinition_0.RebarKey, ONgc7uLyGI7, StringComparison.OrdinalIgnoreCase));
			if (stairRebarDefinition2 == null && !string.IsNullOrEmpty(CkXcOR6xqC6))
			{
				stairRebarDefinition2 = wWPc1NyUQ3j.SelectableRebars.FirstOrDefault((StairRebarDefinition stairRebarDefinition_0) => stairRebarDefinition_0 != null && string.Equals(stairRebarDefinition_0.BlockKey, Iwbc716DwMr, StringComparison.OrdinalIgnoreCase) && string.Equals(stairRebarDefinition_0.OverrideKey, CkXcOR6xqC6, StringComparison.OrdinalIgnoreCase));
			}
			if (stairRebarDefinition2 == null)
			{
				stairRebarDefinition2 = wWPc1NyUQ3j.SelectableRebars.FirstOrDefault((StairRebarDefinition stairRebarDefinition_0) => stairRebarDefinition_0 != null && string.Equals(stairRebarDefinition_0.BlockKey, Iwbc716DwMr, StringComparison.OrdinalIgnoreCase) && stairRebarDefinition_0.Mark == H3bc77tXclu);
			}
			if (stairRebarDefinition2 == null && !string.IsNullOrEmpty(CkXcOR6xqC6))
			{
				List<string> list = StairRebarLayoutBuilder.hVFcajMrPOh(CkXcOR6xqC6, wWPc1NyUQ3j.Sections);
				for (int num = 0; num < list.Count; num++)
				{
					if (stairRebarDefinition2 != null)
					{
						break;
					}
					string tnHhHYs67rM = list[num];
					stairRebarDefinition2 = wWPc1NyUQ3j.SelectableRebars.FirstOrDefault((StairRebarDefinition r) => r != null && string.Equals(r.OverrideKey, tnHhHYs67rM, StringComparison.OrdinalIgnoreCase));
				}
			}
			return stairRebarDefinition2;
		}
		return null;
	}

	private bool JNEc5Q1AcD1(Point point_21, out StairRebarDefinition stairRebarDefinition_0, out int int_11, out int int_12)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		stairRebarDefinition_0 = gCyc5wSXYhq();
		int_11 = -1;
		int_12 = -1;
		if (stairRebarDefinition_0 == null || stairRebarDefinition_0.IsDotGroup || string.IsNullOrEmpty(stairRebarDefinition_0.OverrideKey))
		{
			return false;
		}
		if (stairRebarDefinition_0.PointsScene != null && stairRebarDefinition_0.PointsScene.Count >= 2 && stairRebarDefinition_0.LocalPointsUz != null && stairRebarDefinition_0.LocalPointsUz.Count == stairRebarDefinition_0.PointsScene.Count)
		{
			double num = Math.Max(26.0, 9.5 / Math.Max(1E-06, VbCc1kEXNNJ));
			for (int i = 0; i < stairRebarDefinition_0.PointsScene.Count; i++)
			{
				Point val = stairRebarDefinition_0.PointsScene[i];
				double num2 = Math.Sqrt((point_21.X - val.X) * (point_21.X - val.X) + (point_21.Y - val.Y) * (point_21.Y - val.Y));
				if (!(num2 > num))
				{
					num = num2;
					int_11 = i;
				}
			}
			if (int_11 >= 0)
			{
				return true;
			}
			double num3 = Math.Max(28.0, 9.5 / Math.Max(1E-06, VbCc1kEXNNJ));
			for (int j = 0; j + 1 < stairRebarDefinition_0.PointsScene.Count; j++)
			{
				d4qc5JtmlGW(point_21, stairRebarDefinition_0.PointsScene[j], stairRebarDefinition_0.PointsScene[j + 1], out var double_);
				if (!(double_ > num3))
				{
					num3 = double_;
					int_12 = j;
				}
			}
			return int_12 >= 0;
		}
		return false;
	}

	private bool vWfc56mya3U(Point point_21, out string string_30)
	{
		//IL_0911: Unknown result type (might be due to invalid IL or missing references)
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0935: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Unknown result type (might be due to invalid IL or missing references)
		//IL_0995: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0655: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0def: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1000: Unknown result type (might be due to invalid IL or missing references)
		//IL_100f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1014: Unknown result type (might be due to invalid IL or missing references)
		//IL_101d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a91: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d68: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Unknown result type (might be due to invalid IL or missing references)
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_086e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0873: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0890: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Unknown result type (might be due to invalid IL or missing references)
		string_30 = string.Empty;
		if (string.IsNullOrEmpty(IESc7KtbofH) || m6rc7k4TZUQ == null || m6rc7k4TZUQ.Count < 2)
		{
			return false;
		}
		double num = point_21.X - FH2c7oRG9SG.X;
		double num2 = point_21.Y - FH2c7oRG9SG.Y;
		double num3 = ((!vmjc7FRCEF2) ? num : (0.0 - num));
		double num4 = num2;
		List<Point> list = new List<Point>(m6rc7k4TZUQ.Count);
		Point val;
		for (int i = 0; i < m6rc7k4TZUQ.Count; i++)
		{
			val = m6rc7k4TZUQ[i];
			double x = val.X;
			val = m6rc7k4TZUQ[i];
			list.Add(new Point(x, val.Y));
		}
		int count = list.Count;
		if (M1vc74CJGRu >= 0 && M1vc74CJGRu < count)
		{
			int m1vc74CJGRu = M1vc74CJGRu;
			if (m1vc74CJGRu == 0 || m1vc74CJGRu == count - 1)
			{
				int index = ((m1vc74CJGRu == 0) ? 1 : (count - 2));
				val = list[m1vc74CJGRu];
				double x2 = val.X;
				val = list[index];
				double num5 = x2 - val.X;
				val = list[m1vc74CJGRu];
				double y = val.Y;
				val = list[index];
				double num6 = y - val.Y;
				double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
				if (num7 > 0.001)
				{
					double num8 = num5 / num7;
					double num9 = num6 / num7;
					double num10 = num3 * num8 + num4 * num9;
					double num11 = Math.Max(25.0, Math.Round((num7 + num10) / 5.0) * 5.0);
					val = list[index];
					double num12 = val.X + num8 * num11;
					val = list[index];
					list[m1vc74CJGRu] = new Point(num12, val.Y + num9 * num11);
					string_30 = $"Đang kéo đầu mút đoạn thép: L = {num11:0} mm";
				}
			}
			else if (m1vc74CJGRu == count - 2 && count >= 3)
			{
				val = list[m1vc74CJGRu];
				double x3 = val.X;
				val = list[m1vc74CJGRu - 1];
				double num13 = x3 - val.X;
				val = list[m1vc74CJGRu];
				double y2 = val.Y;
				val = list[m1vc74CJGRu - 1];
				double num14 = y2 - val.Y;
				double num15 = Math.Sqrt(num13 * num13 + num14 * num14);
				if (num15 > 0.001)
				{
					double num16 = num13 / num15;
					double num17 = num14 / num15;
					double num18 = num3 * num16 + num4 * num17;
					double num19 = Math.Max(60.0, Math.Round((num15 + num18) / 5.0) * 5.0);
					double num20 = num16 * (num19 - num15);
					double num21 = num17 * (num19 - num15);
					val = list[m1vc74CJGRu];
					double num22 = val.X + num20;
					val = list[m1vc74CJGRu];
					list[m1vc74CJGRu] = new Point(num22, val.Y + num21);
					int index2 = count - 1;
					val = list[count - 1];
					double num23 = val.X + num20;
					val = list[count - 1];
					list[index2] = new Point(num23, val.Y + num21);
					string_30 = $"Đang điều chỉnh chiều dài đoạn vươn thép: L = {num19:0} mm";
				}
			}
			else if (m1vc74CJGRu != 1 || count < 3)
			{
				double num24 = Math.Round(num3 / 5.0) * 5.0;
				double num25 = Math.Round(num4 / 5.0) * 5.0;
				val = list[m1vc74CJGRu];
				double num26 = val.X + num24;
				val = list[m1vc74CJGRu];
				list[m1vc74CJGRu] = new Point(num26, val.Y + num25);
				string_30 = $"Đang dịch đỉnh uốn thép: ΔU = {num24:0} mm, ΔZ = {num25:0} mm";
			}
			else
			{
				val = list[1];
				double x4 = val.X;
				val = list[2];
				double num27 = x4 - val.X;
				val = list[1];
				double y3 = val.Y;
				val = list[2];
				double num28 = y3 - val.Y;
				double num29 = Math.Sqrt(num27 * num27 + num28 * num28);
				if (num29 > 0.001)
				{
					double num30 = num27 / num29;
					double num31 = num28 / num29;
					double num32 = num3 * num30 + num4 * num31;
					double num33 = Math.Max(60.0, Math.Round((num29 + num32) / 5.0) * 5.0);
					double num34 = num30 * (num33 - num29);
					double num35 = num31 * (num33 - num29);
					val = list[1];
					double num36 = val.X + num34;
					val = list[1];
					list[1] = new Point(num36, val.Y + num35);
					val = list[0];
					double num37 = val.X + num34;
					val = list[0];
					list[0] = new Point(num37, val.Y + num35);
					string_30 = $"Đang điều chỉnh chiều dài đoạn vươn thép: L = {num33:0} mm";
				}
			}
		}
		else if (BFkc7EpLoDX >= 0 && BFkc7EpLoDX + 1 < count)
		{
			int bFkc7EpLoDX = BFkc7EpLoDX;
			Point val2 = list[bFkc7EpLoDX];
			Point val3 = list[bFkc7EpLoDX + 1];
			double num38 = val3.X - val2.X;
			double num39 = val3.Y - val2.Y;
			double num40 = Math.Sqrt(num38 * num38 + num39 * num39);
			Vector val4;
			if (Math.Abs(num39) > 4.0)
			{
				if (Math.Abs(num38) > 4.0)
				{
					if (num40 > 10.0)
					{
						double num41 = num38 / num40;
						double num42 = num39 / num40;
						double num43 = num3 * num41 + num4 * num42;
						if (bFkc7EpLoDX == count - 2 && count >= 3)
						{
							double num44 = Math.Max(60.0, Math.Round((num40 + num43) / 5.0) * 5.0);
							double num45 = num44 - num40;
							int index3 = bFkc7EpLoDX + 1;
							val = list[bFkc7EpLoDX + 1];
							double num46 = val.X + num41 * num45;
							val = list[bFkc7EpLoDX + 1];
							list[index3] = new Point(num46, val.Y + num42 * num45);
							int index4 = count - 1;
							val = list[count - 1];
							double num47 = val.X + num41 * num45;
							val = list[count - 1];
							list[index4] = new Point(num47, val.Y + num42 * num45);
							string_30 = $"Đang kéo chỉnh chiều dài đoạn nghiêng: L = {num44:0} mm";
						}
						else if (bFkc7EpLoDX != 1 || count < 3)
						{
							double num48 = 0.0 - num42;
							double num49 = num41;
							double num50 = Math.Round((num3 * num48 + num4 * num49) / 5.0) * 5.0;
							val = list[bFkc7EpLoDX];
							double num51 = val.X + num48 * num50;
							val = list[bFkc7EpLoDX];
							list[bFkc7EpLoDX] = new Point(num51, val.Y + num49 * num50);
							int index5 = bFkc7EpLoDX + 1;
							val = list[bFkc7EpLoDX + 1];
							double num52 = val.X + num48 * num50;
							val = list[bFkc7EpLoDX + 1];
							list[index5] = new Point(num52, val.Y + num49 * num50);
							string_30 = $"Đang dịch tịnh tiến đoạn nghiêng: ΔN = {num50:0} mm";
						}
						else
						{
							double num53 = Math.Max(60.0, Math.Round((num40 - num43) / 5.0) * 5.0);
							double num54 = num53 - num40;
							val = list[1];
							double num55 = val.X - num41 * num54;
							val = list[1];
							list[1] = new Point(num55, val.Y - num42 * num54);
							val = list[0];
							double num56 = val.X - num41 * num54;
							val = list[0];
							list[0] = new Point(num56, val.Y - num42 * num54);
							string_30 = $"Đang kéo chỉnh chiều dài đoạn nghiêng: L = {num53:0} mm";
						}
					}
				}
				else
				{
					double num57 = Math.Round(num3 / 5.0) * 5.0;
					val = list[bFkc7EpLoDX];
					double num58 = val.X + num57;
					val = list[bFkc7EpLoDX];
					list[bFkc7EpLoDX] = new Point(num58, val.Y);
					int index6 = bFkc7EpLoDX + 1;
					val = list[bFkc7EpLoDX + 1];
					double num59 = val.X + num57;
					val = list[bFkc7EpLoDX + 1];
					list[index6] = new Point(num59, val.Y);
					if (bFkc7EpLoDX == 1)
					{
						val4 = m6rc7k4TZUQ[0] - m6rc7k4TZUQ[1];
						if (!(val4.Length > 220.0))
						{
							val = list[0];
							double num60 = val.X + num57;
							val = list[0];
							list[0] = new Point(num60, val.Y);
						}
					}
					if (bFkc7EpLoDX == count - 3)
					{
						val4 = m6rc7k4TZUQ[count - 1] - m6rc7k4TZUQ[count - 2];
						if (val4.Length <= 220.0)
						{
							int index7 = count - 1;
							val = list[count - 1];
							double num61 = val.X + num57;
							val = list[count - 1];
							list[index7] = new Point(num61, val.Y);
						}
					}
					string_30 = $"Đang dịch ngang đoạn đứng ({num40:0} mm): ΔU = {num57:0} mm";
				}
			}
			else
			{
				double num62 = val2.Y + num4;
				bool flag = false;
				if (rEGc7AqDefs != null)
				{
					foreach (double rEGc7AqDef in rEGc7AqDefs)
					{
						if (!(Math.Abs(num62 - rEGc7AqDef) > 14.0))
						{
							num62 = rEGc7AqDef;
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					num62 = val2.Y + Math.Round(num4 / 5.0) * 5.0;
				}
				double num63 = num62 - val2.Y;
				double num64 = 0.0;
				if (bFkc7EpLoDX != 0 || count < 3)
				{
					if (bFkc7EpLoDX == count - 2 && count >= 3)
					{
						val = list[bFkc7EpLoDX];
						double x5 = val.X;
						val = list[bFkc7EpLoDX - 1];
						double num65 = x5 - val.X;
						val = list[bFkc7EpLoDX];
						double y4 = val.Y;
						val = list[bFkc7EpLoDX - 1];
						double num66 = y4 - val.Y;
						if (Math.Abs(num66) > 15.0 && Math.Abs(num65) > 5.0)
						{
							num64 = num63 * (num65 / num66);
						}
					}
				}
				else
				{
					val = list[1];
					double x6 = val.X;
					val = list[2];
					double num67 = x6 - val.X;
					val = list[1];
					double y5 = val.Y;
					val = list[2];
					double num68 = y5 - val.Y;
					if (Math.Abs(num68) > 15.0 && Math.Abs(num67) > 5.0)
					{
						num64 = num63 * (num67 / num68);
					}
				}
				val = list[bFkc7EpLoDX];
				double num69 = val.X + num64;
				val = list[bFkc7EpLoDX];
				list[bFkc7EpLoDX] = new Point(num69, val.Y + num63);
				int index8 = bFkc7EpLoDX + 1;
				val = list[bFkc7EpLoDX + 1];
				double num70 = val.X + num64;
				val = list[bFkc7EpLoDX + 1];
				list[index8] = new Point(num70, val.Y + num63);
				if (bFkc7EpLoDX == 1)
				{
					val4 = list[0] - m6rc7k4TZUQ[1];
					if (val4.Length <= 220.0)
					{
						val = list[0];
						double num71 = val.X + num64;
						val = list[0];
						list[0] = new Point(num71, val.Y + num63);
					}
				}
				if (bFkc7EpLoDX == count - 3)
				{
					val4 = list[count - 1] - m6rc7k4TZUQ[count - 2];
					if (val4.Length <= 220.0)
					{
						int index9 = count - 1;
						val = list[count - 1];
						double num72 = val.X + num64;
						val = list[count - 1];
						list[index9] = new Point(num72, val.Y + num63);
					}
				}
				string value = ((!flag) ? string.Empty : " [Bắt dính lớp thép chuẩn]");
				string_30 = $"Đang kéo tịnh tiến đoạn ngang ({num40:0} mm): ΔZ = {num63:0} mm{value}";
			}
		}
		if (!JDTc7aNGj4d.TryGetValue(IESc7KtbofH, out var value2) || value2 == null)
		{
			value2 = new Stair2DRebarItemOverride
			{
				OverrideKey = IESc7KtbofH
			};
			JDTc7aNGj4d[IESc7KtbofH] = value2;
		}
		value2.CustomPoints = list.Select((Point p) => new StairPlanPoint(Math.Round(p.X, 1), Math.Round(p.Y, 1))).ToList();
		return true;
	}

	private void hBhc5rmWAwD(object sender, MouseButtonEventArgs e)
	{
		//IL_10f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe4: Unknown result type (might be due to invalid IL or missing references)
		//IL_091d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_0924: Unknown result type (might be due to invalid IL or missing references)
		//IL_0926: Unknown result type (might be due to invalid IL or missing references)
		//IL_092f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0931: Unknown result type (might be due to invalid IL or missing references)
		//IL_078a: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_0964: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e69: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1201: Unknown result type (might be due to invalid IL or missing references)
		//IL_1206: Unknown result type (might be due to invalid IL or missing references)
		//IL_120b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_190e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1547: Unknown result type (might be due to invalid IL or missing references)
		//IL_1223: Unknown result type (might be due to invalid IL or missing references)
		//IL_1225: Unknown result type (might be due to invalid IL or missing references)
		//IL_122b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1246: Unknown result type (might be due to invalid IL or missing references)
		//IL_148c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1491: Unknown result type (might be due to invalid IL or missing references)
		//IL_1493: Unknown result type (might be due to invalid IL or missing references)
		//IL_1495: Unknown result type (might be due to invalid IL or missing references)
		//IL_1497: Unknown result type (might be due to invalid IL or missing references)
		//IL_149c: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_1718: Unknown result type (might be due to invalid IL or missing references)
		//IL_192c: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1404: Unknown result type (might be due to invalid IL or missing references)
		//IL_1409: Unknown result type (might be due to invalid IL or missing references)
		//IL_140b: Unknown result type (might be due to invalid IL or missing references)
		//IL_140e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1413: Unknown result type (might be due to invalid IL or missing references)
		//IL_1418: Unknown result type (might be due to invalid IL or missing references)
		//IL_180b: Unknown result type (might be due to invalid IL or missing references)
		//IL_180d: Unknown result type (might be due to invalid IL or missing references)
		//IL_180f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1811: Unknown result type (might be due to invalid IL or missing references)
		//IL_172c: Unknown result type (might be due to invalid IL or missing references)
		//IL_172e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1730: Unknown result type (might be due to invalid IL or missing references)
		//IL_1732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a72: Unknown result type (might be due to invalid IL or missing references)
		//IL_184e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1850: Unknown result type (might be due to invalid IL or missing references)
		//IL_1878: Unknown result type (might be due to invalid IL or missing references)
		//IL_187d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_182a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1431: Unknown result type (might be due to invalid IL or missing references)
		//IL_1436: Unknown result type (might be due to invalid IL or missing references)
		//IL_114c: Unknown result type (might be due to invalid IL or missing references)
		//IL_114e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1150: Unknown result type (might be due to invalid IL or missing references)
		//IL_1155: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0801: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Unknown result type (might be due to invalid IL or missing references)
		//IL_0809: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0811: Unknown result type (might be due to invalid IL or missing references)
		//IL_0837: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1172: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1500: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_12bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1191: Unknown result type (might be due to invalid IL or missing references)
		//IL_119e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1311: Unknown result type (might be due to invalid IL or missing references)
		//IL_1316: Unknown result type (might be due to invalid IL or missing references)
		//IL_164f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_19df: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ded: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d37: Unknown result type (might be due to invalid IL or missing references)
		if (Stair2DPreviewCanvas == null)
		{
			return;
		}
		object originalSource = e.OriginalSource;
		if (FVNc5hw6kiY((DependencyObject)((originalSource is DependencyObject) ? originalSource : null)))
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)Stair2DPreviewCanvas);
		Point val = o9uc52AIe4t(position);
		double num = Math.Max(1.0, ((double?)wWPc1NyUQ3j?.BaseScale) ?? 25.0);
		Vector val7;
		if (iBUc7XKljYa)
		{
			((UIElement)Stair2DPreviewCanvas).Focus();
			if (e.ChangedButton == MouseButton.Right)
			{
				if (oZyc70VP3cW.Count < 2)
				{
					Fqwc87xdaE6();
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã hủy vẽ biên dạng dầm chiếu nghỉ trên mặt cắt.";
					}
				}
				else
				{
					tH8c8uDvnag();
				}
				e.Handled = true;
				return;
			}
			if (e.ChangedButton == MouseButton.Left)
			{
				Point val2 = H0Yc8OiCUyg(val, out tJqc7I030Za);
				VwGc7S9o2HU = string.Empty;
				X8Oc7ygZu86 = 0;
				if (!((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)2) || !DnGc75WRGXg.HasValue)
				{
					oZyc70VP3cW.Add(val2);
					PiXc7fuBIBR = val2;
					string value = (string.IsNullOrEmpty(tJqc7I030Za) ? string.Empty : (" [" + tJqc7I030Za + "]"));
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = $"Đã chọn điểm P{oZyc70VP3cW.Count}{value} — Click tiếp P{oZyc70VP3cW.Count + 1}, gõ chiều dài L (mm), Backspace để Undo, hoặc Enter / Chuột phải để hoàn tất.";
					}
					goto IL_090e;
				}
				Point val3 = DnGc75WRGXg.Value.Key;
				Point val4 = DnGc75WRGXg.Value.Value;
				if (oZyc70VP3cW.Count <= 0)
				{
					if (!(val4.X >= val3.X))
					{
						Point val5 = val3;
						val3 = val4;
						val4 = val5;
					}
					oZyc70VP3cW.Add(val3);
					oZyc70VP3cW.Add(val4);
				}
				else
				{
					Point val6 = oZyc70VP3cW[oZyc70VP3cW.Count - 1];
					val7 = val4 - val6;
					double length = val7.Length;
					val7 = val3 - val6;
					if (!(length >= val7.Length))
					{
						Point val8 = val3;
						val3 = val4;
						val4 = val8;
					}
					if (oZyc70VP3cW.Count >= 2 && NwBc8gss6Vj(oZyc70VP3cW[oZyc70VP3cW.Count - 2], val6, val3, val4, out var point_))
					{
						val7 = point_ - val6;
						if (val7.Length <= 420.0)
						{
							oZyc70VP3cW[oZyc70VP3cW.Count - 1] = point_;
							oZyc70VP3cW.Add(val4);
							goto IL_0a79;
						}
					}
					val7 = val3 - val6;
					if (!(val7.Length <= 10.0))
					{
						oZyc70VP3cW.Add(val3);
					}
					oZyc70VP3cW.Add(val4);
				}
				goto IL_0a79;
			}
		}
		if (qsKc1a8RrQI)
		{
			if (e.ChangedButton == MouseButton.Right)
			{
				ibPc8oQKVYf();
				if (StatusFooter != null)
				{
					StatusFooter.StatusText = "Đã hủy chọn vùng khung tên.";
				}
				e.Handled = true;
				return;
			}
			if (e.ChangedButton == MouseButton.Left)
			{
				Point point_2 = new Point(val.X / num, val.Y / num);
				Point val9 = nnXc8Ab7dwN(point_2, out var string_);
				R0Wc1o2j0T1 = string_;
				if (!g97c1KMoleq)
				{
					g97c1KMoleq = true;
					LXPc1Edue0n = val9;
					oM5c14cS0XH = val9;
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã chọn góc thứ 1 — Di chuột và Click góc đối diện thứ 2 để xác định vùng bố trí (Chuột phải / ESC để hủy).";
					}
					OOgc58Gw3W2();
				}
				else
				{
					Point lXPc1Edue0n = LXPc1Edue0n;
					Point point_3 = val9;
					ibPc8oQKVYf();
					sGpc8FjXy1u(lXPc1Edue0n, point_3);
				}
				e.Handled = true;
				return;
			}
		}
		if (qdic7N425Zq)
		{
			((UIElement)Stair2DPreviewCanvas).Focus();
			if (e.ChangedButton == MouseButton.Right)
			{
				if (tnuc7cHafJ2 > 0)
				{
					tnuc7cHafJ2--;
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = ((tnuc7cHafJ2 != 0) ? "Đã quay lại chọn điểm thứ 2 (P2) của đường Dim." : "Đã hủy điểm P1. Click chọn lại điểm thứ 1 (P1) của đường Dim.");
					}
					OOgc58Gw3W2();
				}
				else
				{
					eCcc8tRPV1w();
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã thoát chế độ Thêm Dim thủ công.";
					}
				}
				e.Handled = true;
				return;
			}
			if (e.ChangedButton == MouseButton.Left)
			{
				if (tnuc7cHafJ2 == 0)
				{
					Point val10 = H0Yc8OiCUyg(val, out JUbc7Pt6eOk);
					ItEc5jRTWXZ(val10, out i7fc7RqhANa, out reCc7JZkJWm, out VVpc7DqOjb2);
					oRYc7TSh3PN = val10;
					tKYc7Zg7dwJ = val10;
					tnuc7cHafJ2 = 1;
					X8Oc7ygZu86 = 0;
					q1ac8qxamEa(val10);
					string text = ((!string.IsNullOrEmpty(JUbc7Pt6eOk)) ? (" [" + JUbc7Pt6eOk + "]") : string.Empty);
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã chọn điểm P1" + text + " — Di chuột và Click chọn điểm thứ 2 (P2) cần đo (Chuột phải / Backspace để chọn lại).";
					}
					OOgc58Gw3W2();
				}
				else if (tnuc7cHafJ2 != 1)
				{
					Point point_4 = oRYc7TSh3PN;
					Point ud2c73IqvRf = Ud2c73IqvRf;
					Point point_5 = val;
					string orientation = vKWc55luxxq(point_4, ud2c73IqvRf, point_5, ((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)4));
					Point val11 = reCc7JZkJWm;
					Stair2DCustomDimItem item = new Stair2DCustomDimItem
					{
						DimKey = $"CUSTDIM_{i7fc7RqhANa}_{Guid.NewGuid():N}",
						BlockKey = i7fc7RqhANa,
						P1Local = new StairPlanPoint(Math.Round(point_4.X - val11.X, 1), Math.Round(point_4.Y - val11.Y, 1)),
						P2Local = new StairPlanPoint(Math.Round(ud2c73IqvRf.X - val11.X, 1), Math.Round(ud2c73IqvRf.Y - val11.Y, 1)),
						DimLinePointLocal = new StairPlanPoint(Math.Round(point_5.X - val11.X, 1), Math.Round(point_5.Y - val11.Y, 1)),
						Orientation = orientation,
						LinearScale = VVpc7DqOjb2
					};
					ijWc5nZT2TP();
					pmZc7VME1EC.Add(item);
					tnuc7cHafJ2 = 0;
					tKYc7Zg7dwJ = null;
					ThFc5I38UGs(hO1cSnhc9D7());
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã thêm đường Dim mới. Click chọn điểm P1 tiếp theo để đo thêm, hoặc bấm ESC / Chuột phải để hoàn tất.";
					}
				}
				else
				{
					q1ac8qxamEa(oRYc7TSh3PN);
					Point val12 = H0Yc8OiCUyg(val, out JUbc7Pt6eOk, null, oRYc7TSh3PN);
					val7 = val12 - oRYc7TSh3PN;
					if (val7.Length >= 5.0)
					{
						Ud2c73IqvRf = val12;
						tKYc7Zg7dwJ = val12;
						tnuc7cHafJ2 = 2;
						X8Oc7ygZu86 = 0;
						q1ac8qxamEa(val12);
						string text2 = ((!string.IsNullOrEmpty(JUbc7Pt6eOk)) ? (" [" + JUbc7Pt6eOk + "]") : string.Empty);
						if (StatusFooter != null)
						{
							StatusFooter.StatusText = "Đã chọn P2" + text2 + " — Di chuột ra vị trí đặt đường Dim và Click lần 3 để chốt (Giữ Shift = Dim xiên theo phương P1-P2).";
						}
						OOgc58Gw3W2();
					}
					else if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Điểm P2 trùng với P1, vui lòng chọn điểm P2 cách P1 tối thiểu 5 mm.";
					}
				}
				e.Handled = true;
				return;
			}
		}
		if (nRvc10W42DH && !string.IsNullOrEmpty(gGHc1XpfhrB))
		{
			((UIElement)Stair2DPreviewCanvas).Focus();
			if (e.ChangedButton == MouseButton.Right)
			{
				if (W1Bc12waw6D > 0)
				{
					W1Bc12waw6D = 0;
					FGKc1SFxyjr = string.Empty;
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã hủy điểm gốc P1. Click chọn lại Điểm gốc P1 (trên Dầm/Cột, Lưới trục hoặc Bậc thang), hoặc Chuột phải / ESC lần nữa để bỏ chọn.";
					}
					OOgc58Gw3W2();
				}
				else
				{
					OY6c5T3qP98();
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã thoát chế độ Move Dầm/Cột trên Mặt bằng.";
					}
				}
				e.Handled = true;
				return;
			}
			if (e.ChangedButton == MouseButton.Left)
			{
				if (W1Bc12waw6D == 1)
				{
					q1ac8qxamEa(Ntoc1fwodwt);
					Point val13 = H0Yc8OiCUyg(val, out dp2c1yUx3M1, gGHc1XpfhrB, Ntoc1fwodwt);
					val7 = val13 - Ntoc1fwodwt;
					if (!(val7.Length >= 1.5))
					{
						if (StatusFooter != null)
						{
							StatusFooter.StatusText = "Điểm đích P2 trùng với điểm gốc P1, vui lòng chọn điểm P2 cách P1 tối thiểu 5 mm.";
						}
					}
					else
					{
						v5ec5Zl3KUr(Ntoc1fwodwt, val13);
					}
					e.Handled = true;
					return;
				}
				PlanElementHandle planElementHandle2 = ztSc5N0ZFA5(val);
				if (planElementHandle2 == null || !planElementHandle2.IsStructuralMember)
				{
					Point val14 = (Ntoc1fwodwt = H0Yc8OiCUyg(val, out dp2c1yUx3M1));
					C01c1I4aBhg = val14;
					W1Bc12waw6D = 1;
					FGKc1SFxyjr = string.Empty;
					X8Oc7ygZu86 = 0;
					q1ac8qxamEa(val14);
					string text3 = ((!string.IsNullOrEmpty(dp2c1yUx3M1)) ? (" [" + dp2c1yUx3M1 + "]") : string.Empty);
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã chọn Điểm gốc P1" + text3 + " — Di chuột tới Điểm đích P2 (hoặc gõ khoảng cách mm + Enter, giữ Shift khóa ngang/dọc).";
					}
					OOgc58Gw3W2();
					e.Handled = true;
					return;
				}
			}
		}
		if (yjKc7G6t7oW)
		{
			if (e.ChangedButton == MouseButton.Right)
			{
				EUjc5VRLWEf();
				if (StatusFooter != null)
				{
					StatusFooter.StatusText = "Đã thoát chế độ Xóa Tag/Dim.";
				}
				e.Handled = true;
				return;
			}
			if (e.ChangedButton == MouseButton.Left)
			{
				RebarTagPlacement c7rhHtRKDTh = YQyc5MSqlpE(val);
				if (c7rhHtRKDTh == null)
				{
					DimensionHandle SnLhHzEFHm2 = Nhhc5m3WbsU(val);
					if (SnLhHzEFHm2 == null)
					{
						if (StatusFooter != null)
						{
							StatusFooter.StatusText = "Chế độ Xóa: Hãy click trúng vào chữ/kệ Tag thép hoặc đường Dim cần xóa (Chuột phải / ESC để thoát).";
						}
						e.Handled = true;
						return;
					}
					ijWc5nZT2TP();
					if (SnLhHzEFHm2.IsCustom)
					{
						pmZc7VME1EC.RemoveAll((Stair2DCustomDimItem d) => string.Equals(d.DimKey, SnLhHzEFHm2.DimKey, StringComparison.OrdinalIgnoreCase));
					}
					else
					{
						sOic7sADlct.Add(SnLhHzEFHm2.DimKey);
					}
					bfOc7wgHD5u = null;
					ThFc5I38UGs(hO1cSnhc9D7());
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã xóa đường Dim '" + SnLhHzEFHm2.DisplayText + "'. Click tiếp để xóa Tag/Dim khác, hoặc bấm 'Quay lại' (Ctrl+Z) để hoàn tác.";
					}
					e.Handled = true;
					return;
				}
				ijWc5nZT2TP();
				if (c7rhHtRKDTh.IsCustom)
				{
					bhgc1zvopYC.RemoveAll((Stair2DCustomTagItem t) => string.Equals(t.TagKey, c7rhHtRKDTh.TagKey, StringComparison.OrdinalIgnoreCase));
				}
				else
				{
					QjZc1tEEVF3.Add(c7rhHtRKDTh.TagKey);
				}
				pv7c7hnpAyB = null;
				ThFc5I38UGs(hO1cSnhc9D7());
				if (StatusFooter != null)
				{
					StatusFooter.StatusText = $"Đã xóa Tag thép #{c7rhHtRKDTh.Mark} ({c7rhHtRKDTh.SpecText}). Click tiếp để xóa Tag/Dim khác, hoặc bấm 'Quay lại' (Ctrl+Z) để hoàn tác.";
				}
				e.Handled = true;
				return;
			}
		}
		if (!r3Hc1uYw5MB || e.ChangedButton != MouseButton.Left)
		{
			if (r3Hc1uYw5MB && e.ChangedButton == MouseButton.Right)
			{
				if (iWHc11tapiB == null)
				{
					R5uc8dqMQ7A();
				}
				else
				{
					iWHc11tapiB = null;
					OOgc58Gw3W2();
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã hủy điểm chạm hiện tại. Click chọn thanh thép hoặc chấm thép khác.";
					}
				}
				e.Handled = true;
				return;
			}
			if (e.ChangedButton == MouseButton.Right)
			{
				RebarTagPlacement CsphUsEZZWt = YQyc5MSqlpE(val);
				if (CsphUsEZZWt != null)
				{
					ijWc5nZT2TP();
					if (!CsphUsEZZWt.IsCustom)
					{
						QjZc1tEEVF3.Add(CsphUsEZZWt.TagKey);
					}
					else
					{
						bhgc1zvopYC.RemoveAll((Stair2DCustomTagItem t) => string.Equals(t.TagKey, CsphUsEZZWt.TagKey, StringComparison.OrdinalIgnoreCase));
					}
					ThFc5I38UGs(hO1cSnhc9D7());
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = $"Đã xóa Tag thép #{CsphUsEZZWt.Mark} ({CsphUsEZZWt.SpecText}). Bấm 'Quay lại' (Ctrl+Z) nếu muốn hoàn tác.";
					}
					e.Handled = true;
					return;
				}
				DimensionHandle zlThUH0FXdu = Nhhc5m3WbsU(val);
				if (zlThUH0FXdu != null)
				{
					ijWc5nZT2TP();
					if (zlThUH0FXdu.IsCustom)
					{
						pmZc7VME1EC.RemoveAll((Stair2DCustomDimItem d) => string.Equals(d.DimKey, zlThUH0FXdu.DimKey, StringComparison.OrdinalIgnoreCase));
					}
					else
					{
						sOic7sADlct.Add(zlThUH0FXdu.DimKey);
					}
					ThFc5I38UGs(hO1cSnhc9D7());
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đã xóa đường Dim '" + zlThUH0FXdu.DisplayText + "'. Bấm 'Quay lại' (Ctrl+Z) nếu muốn hoàn tác.";
					}
					e.Handled = true;
					return;
				}
			}
			if (e.ChangedButton == MouseButton.Left && JKQc59hbD12(val, out var d3TaIgctOdvjfPBVntrg_, out var int_))
			{
				bool num2 = !string.IsNullOrEmpty(Iwbc716DwMr) && string.Equals(d3TaIgctOdvjfPBVntrg_.BlockKey, Iwbc716DwMr, StringComparison.OrdinalIgnoreCase) && d3TaIgctOdvjfPBVntrg_.Mark == H3bc77tXclu;
				val7 = val - d3TaIgctOdvjfPBVntrg_.PickPointsScene[int_];
				double length2 = val7.Length;
				if (num2 || length2 <= Math.Max(14.0, 6.0 / Math.Max(1E-06, VbCc1kEXNNJ)))
				{
					bx6c7r3Hs83 = Wlgc83PfUU4().Clone();
					JNsc5GHJBCg(d3TaIgctOdvjfPBVntrg_);
					zBBc7HBAUp6 = d3TaIgctOdvjfPBVntrg_.TagKey;
					YeHc7U6Jejm = int_;
					DKLc7LkTD4Z = d3TaIgctOdvjfPBVntrg_.BlockOriginScene;
					SNxc7CBGNxO = d3TaIgctOdvjfPBVntrg_.Mark;
					LGLc7i4iOSB = d3TaIgctOdvjfPBVntrg_.BlockKey;
					MT1c7eT81yy = d3TaIgctOdvjfPBVntrg_.IsCustom;
					((UIElement)Stair2DPreviewCanvas).CaptureMouse();
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = $"Đang dời chân mũi tên Leader của Tag #{d3TaIgctOdvjfPBVntrg_.Mark} ({d3TaIgctOdvjfPBVntrg_.SpecText}) — Kéo dọc thanh thép, nhảy sang chấm thép khác hoặc đặt tại vị trí bất kỳ.";
					}
					e.Handled = true;
					return;
				}
			}
			if (e.ChangedButton == MouseButton.Left)
			{
				RebarTagPlacement rebarTagPlacement2 = YQyc5MSqlpE(val);
				if (rebarTagPlacement2 != null)
				{
					bx6c7r3Hs83 = Wlgc83PfUU4().Clone();
					JNsc5GHJBCg(rebarTagPlacement2);
					q1sc1W7eWq6 = rebarTagPlacement2.TagKey;
					PPgc18j2Ixn = val;
					baHc15qA4Uh = ((!SrUc1djuSxj.TryGetValue(rebarTagPlacement2.TagKey, out var value2) || value2 == null) ? new StairPlanPoint(0.0, 0.0) : new StairPlanPoint(value2.X, value2.Y));
					((UIElement)Stair2DPreviewCanvas).CaptureMouse();
					e.Handled = true;
					return;
				}
			}
			if (e.ChangedButton == MouseButton.Left)
			{
				DimensionHandle dimensionHandle2 = Nhhc5m3WbsU(val);
				if (dimensionHandle2 != null)
				{
					bx6c7r3Hs83 = Wlgc83PfUU4().Clone();
					JgJc7lX0Mc8 = dimensionHandle2.DimKey;
					R3uc7MmHtgi = dimensionHandle2.Orientation ?? "H";
					G6Ic79ovAPU = dimensionHandle2.P1Scene;
					gnIc7xoBl7G = dimensionHandle2.P2Scene;
					ELnc7mLW4N8 = val;
					f9wc7jXl8mw = ((!L6Kc7nNV0SK.TryGetValue(dimensionHandle2.DimKey, out var value3)) ? 0.0 : value3);
					((UIElement)Stair2DPreviewCanvas).CaptureMouse();
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đang kéo chỉnh vị trí đường Dim '" + dimensionHandle2.DisplayText + "' (Click chuột phải hoặc nút Xóa nếu muốn xóa).";
					}
					e.Handled = true;
					return;
				}
			}
			if (e.ChangedButton == MouseButton.Left)
			{
				PlanElementHandle planElementHandle3 = ztSc5N0ZFA5(val);
				if (planElementHandle3 != null)
				{
					bx6c7r3Hs83 = Wlgc83PfUU4().Clone();
					K1ec1bI1xMG = planElementHandle3.ElementKey;
					B3Yc1vVoBBy = planElementHandle3.DisplayTitle;
					ck1c1B04vuP = planElementHandle3.ConstrainAxis ?? "XY";
					bvcc1GKaRSi = Math.Max(0.1, planElementHandle3.PlanScaleRatio);
					EStc1huFqSY = (planElementHandle3.IsStructuralMember ? H0Yc8OiCUyg(val, out loic1rM9Xo8) : val);
					otKc1QiPuSt = false;
					PDmc16MrfxF = null;
					jgtc1w8AGVL = ((!FCuc1YkuiP8.TryGetValue(planElementHandle3.ElementKey, out var value4) || value4 == null) ? new StairPlanPoint(0.0, 0.0) : new StairPlanPoint(value4.X, value4.Y));
					((UIElement)Stair2DPreviewCanvas).CaptureMouse();
					if (StatusFooter != null)
					{
						StatusFooter.StatusText = "Đang chọn '" + planElementHandle3.DisplayTitle + "' — Nhả chuột để Move 2 điểm (P1 → P2) như Revit, hoặc giữ chuột kéo trực tiếp có truy bắt điểm OSNAP.";
					}
					e.Handled = true;
					return;
				}
			}
			if (e.ChangedButton == MouseButton.Left && JNEc5Q1AcD1(val, out var bboDKRczDI3JNtrZ2vnf_, out var int_2, out var int_3))
			{
				bx6c7r3Hs83 = Wlgc83PfUU4().Clone();
				IESc7KtbofH = bboDKRczDI3JNtrZ2vnf_.OverrideKey;
				M1vc74CJGRu = int_2;
				BFkc7EpLoDX = int_3;
				FH2c7oRG9SG = val;
				m6rc7k4TZUQ = ((IEnumerable<StairPlanPoint>)bboDKRczDI3JNtrZ2vnf_.LocalPointsUz).Select((Func<StairPlanPoint, Point>)((StairPlanPoint p) =>
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					return new Point(p.X, p.Y);
				})).ToList();
				rEGc7AqDefs = ((bboDKRczDI3JNtrZ2vnf_.SnapElevationsZ != null) ? new List<double>(bboDKRczDI3JNtrZ2vnf_.SnapElevationsZ) : new List<double>());
				vmjc7FRCEF2 = bboDKRczDI3JNtrZ2vnf_.SectionRightToLeft;
				CX8c7Y9RaiB = false;
				((UIElement)Stair2DPreviewCanvas).CaptureMouse();
				e.Handled = true;
				return;
			}
			if (e.ChangedButton == MouseButton.Left && OYMc5B4y1vL(val))
			{
				e.Handled = true;
				return;
			}
			if (e.ChangedButton == MouseButton.Left && wWPc1NyUQ3j?.BlockHandles != null)
			{
				foreach (DrawingBlockFrame blockHandle in wWPc1NyUQ3j.BlockHandles)
				{
					Rect boundsMm = blockHandle.BoundsMm;
					if (boundsMm.Contains(val))
					{
						bx6c7r3Hs83 = Wlgc83PfUU4().Clone();
						aO7c1PTBeQu = blockHandle.BlockKey;
						dhFc7gS8rDE = false;
						e6Dc1RGYsGO = val;
						pEVc1JVy82k = (sfNc1AoYkEO.TryGetValue(blockHandle.BlockKey, out var value5) ? value5 : 0.0);
						MJBc1DGfFKy = ((!sUwc1FH9aWi.TryGetValue(blockHandle.BlockKey, out var value6)) ? 0.0 : value6);
						((UIElement)Stair2DPreviewCanvas).CaptureMouse();
						e.Handled = true;
						return;
					}
				}
			}
			if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right || e.ChangedButton == MouseButton.Left)
			{
				H24c13EhmtG = true;
				p4vc1Ztyisx = e.GetPosition(this);
				y4kcOJ8iWh4 = new Vector(0.0, 0.0);
				((UIElement)Stair2DPreviewCanvas).CaptureMouse();
				e.Handled = true;
			}
			return;
		}
		if (iWHc11tapiB != null)
		{
			Point blockOriginScene = iWHc11tapiB.BlockOriginScene;
			Stair2DCustomTagItem stair2DCustomTagItem = new Stair2DCustomTagItem
			{
				TagKey = $"CUST_{iWHc11tapiB.BlockKey}_{iWHc11tapiB.Mark}_{Guid.NewGuid():N}",
				BlockKey = iWHc11tapiB.BlockKey,
				Mark = iWHc11tapiB.Mark,
				SpecText = iWHc11tapiB.SpecText,
				PickPointLocal = new StairPlanPoint(Math.Round(qKGc172xK2d.X - blockOriginScene.X, 1), Math.Round(qKGc172xK2d.Y - blockOriginScene.Y, 1)),
				ShelfPointLocal = new StairPlanPoint(Math.Round(val.X - blockOriginScene.X, 1), Math.Round(val.Y - blockOriginScene.Y, 1)),
				CircleOnRight = (val.X >= qKGc172xK2d.X),
				IsDotTag = iWHc11tapiB.IsDot
			};
			ijWc5nZT2TP();
			bhgc1zvopYC.Add(stair2DCustomTagItem);
			iWHc11tapiB = null;
			ThFc5I38UGs(hO1cSnhc9D7());
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = $"Đã thêm Tag thép #{stair2DCustomTagItem.Mark} ({stair2DCustomTagItem.SpecText}). Chọn tiếp thanh/chấm thép khác hoặc bấm ESC để hoàn tất.";
			}
		}
		else
		{
			StairRebarTagAnchor stairRebarTagAnchor = JGRc5RamYI2(val, out var point_6);
			if (stairRebarTagAnchor != null)
			{
				iWHc11tapiB = stairRebarTagAnchor;
				qKGc172xK2d = point_6;
				XE8c1OOWYZT = new Point(point_6.X + 220.0, point_6.Y + 150.0);
				string value7 = (stairRebarTagAnchor.IsDot ? "chấm thép" : "thanh thép");
				if (StatusFooter != null)
				{
					StatusFooter.StatusText = $"Đã chọn {value7} #{stairRebarTagAnchor.Mark} ({stairRebarTagAnchor.SpecText}) — Di chuột và Click vị trí đặt kệ Tag (Chuột phải / ESC để hủy).";
				}
				OOgc58Gw3W2();
			}
			else if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Hãy click gần thanh thép đỏ/màu tím hoặc chấm thép phân bố để gắn Tag.";
			}
		}
		e.Handled = true;
		return;
		IL_0a79:
		PiXc7fuBIBR = oZyc70VP3cW[oZyc70VP3cW.Count - 1];
		if (StatusFooter != null)
		{
			StatusFooter.StatusText = $"Đã chép nhanh đoạn cạnh vào Dầm DCN (tổng {oZyc70VP3cW.Count} điểm) — Click tiếp hoặc Enter / Chuột phải để hoàn tất.";
		}
		goto IL_090e;
		IL_090e:
		OOgc58Gw3W2();
		e.Handled = true;
	}

	private void U0mc5XRgLlS(object sender, MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_0809: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09df: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0867: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_086e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a38: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec5: Unknown result type (might be due to invalid IL or missing references)
		//IL_094d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0958: Unknown result type (might be due to invalid IL or missing references)
		//IL_095d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0962: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f58: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		if (Stair2DPreviewCanvas == null)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)Stair2DPreviewCanvas);
		if (iBUc7XKljYa)
		{
			Point val = o9uc52AIe4t(position);
			yHTc726xWyr = val;
			PiXc7fuBIBR = H0Yc8OiCUyg(val, out tJqc7I030Za);
			int tickCount = Environment.TickCount;
			if (tickCount - qEgcODHav8Y >= 20)
			{
				qEgcODHav8Y = tickCount;
				OOgc58Gw3W2();
			}
			return;
		}
		if (qsKc1a8RrQI)
		{
			Point val2 = o9uc52AIe4t(position);
			double num = Math.Max(1.0, ((double?)wWPc1NyUQ3j?.BaseScale) ?? 25.0);
			Point point_ = new Point(val2.X / num, val2.Y / num);
			oM5c14cS0XH = nnXc8Ab7dwN(point_, out var string_);
			R0Wc1o2j0T1 = string_;
			int tickCount2 = Environment.TickCount;
			if (tickCount2 - qEgcODHav8Y >= 24)
			{
				qEgcODHav8Y = tickCount2;
				OOgc58Gw3W2();
			}
			return;
		}
		if (qdic7N425Zq)
		{
			Point val3 = o9uc52AIe4t(position);
			yHTc726xWyr = val3;
			if (tnuc7cHafJ2 >= 2)
			{
				tKYc7Zg7dwJ = val3;
				JUbc7Pt6eOk = null;
			}
			else
			{
				if (tnuc7cHafJ2 == 1)
				{
					q1ac8qxamEa(oRYc7TSh3PN);
				}
				tKYc7Zg7dwJ = H0Yc8OiCUyg(val3, out JUbc7Pt6eOk, null, (tnuc7cHafJ2 != 1) ? ((System.Windows.Point?)null) : new System.Windows.Point?(oRYc7TSh3PN));
			}
			int tickCount3 = Environment.TickCount;
			if (tickCount3 - qEgcODHav8Y >= 20)
			{
				qEgcODHav8Y = tickCount3;
				OOgc58Gw3W2();
			}
			return;
		}
		if (nRvc10W42DH && !string.IsNullOrEmpty(gGHc1XpfhrB) && string.IsNullOrEmpty(K1ec1bI1xMG))
		{
			Point val4 = o9uc52AIe4t(position);
			yHTc726xWyr = val4;
			if (W1Bc12waw6D == 1)
			{
				q1ac8qxamEa(Ntoc1fwodwt);
			}
			C01c1I4aBhg = H0Yc8OiCUyg(val4, out dp2c1yUx3M1, (W1Bc12waw6D != 1) ? null : gGHc1XpfhrB, (W1Bc12waw6D != 1) ? ((System.Windows.Point?)null) : new System.Windows.Point?(Ntoc1fwodwt));
			((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.Cross;
			int tickCount4 = Environment.TickCount;
			if (tickCount4 - qEgcODHav8Y >= 20)
			{
				qEgcODHav8Y = tickCount4;
				OOgc58Gw3W2();
			}
			return;
		}
		if (r3Hc1uYw5MB)
		{
			Point val5 = o9uc52AIe4t(position);
			if (iWHc11tapiB == null)
			{
				rDmc1qqef8o = JGRc5RamYI2(val5, out SQkc1gGaxOH);
			}
			else
			{
				XE8c1OOWYZT = val5;
			}
			int tickCount5 = Environment.TickCount;
			if (tickCount5 - qEgcODHav8Y >= 24)
			{
				qEgcODHav8Y = tickCount5;
				OOgc58Gw3W2();
			}
			return;
		}
		if (yjKc7G6t7oW)
		{
			Point point_2 = o9uc52AIe4t(position);
			RebarTagPlacement rebarTagPlacement2 = YQyc5MSqlpE(point_2);
			DimensionHandle dimensionHandle2 = ((rebarTagPlacement2 != null) ? null : Nhhc5m3WbsU(point_2));
			bool num2 = rebarTagPlacement2 != pv7c7hnpAyB || dimensionHandle2 != bfOc7wgHD5u;
			pv7c7hnpAyB = rebarTagPlacement2;
			bfOc7wgHD5u = dimensionHandle2;
			((FrameworkElement)Stair2DPreviewCanvas).Cursor = ((rebarTagPlacement2 == null && dimensionHandle2 == null) ? Cursors.Cross : Cursors.Hand);
			if (num2)
			{
				OOgc58Gw3W2();
			}
			return;
		}
		if (string.IsNullOrEmpty(IESc7KtbofH))
		{
			if (!string.IsNullOrEmpty(zBBc7HBAUp6))
			{
				Point point_3 = o9uc52AIe4t(position);
				bool bool_ = false;
				if (wWPc1NyUQ3j?.TagHandles != null)
				{
					RebarTagPlacement rebarTagPlacement3 = wWPc1NyUQ3j.TagHandles.FirstOrDefault((RebarTagPlacement rebarTagPlacement4) => rebarTagPlacement4 != null && string.Equals(rebarTagPlacement4.TagKey, zBBc7HBAUp6, StringComparison.OrdinalIgnoreCase));
					if (rebarTagPlacement3 != null)
					{
						bool_ = rebarTagPlacement3.IsDotTag;
					}
				}
				Point val6 = Wv4c5xDsSFe(point_3, LGLc7i4iOSB, SNxc7CBGNxO, bool_);
				StairPlanPoint stairPlanPoint = new StairPlanPoint(Math.Round(val6.X - DKLc7LkTD4Z.X, 1), Math.Round(val6.Y - DKLc7LkTD4Z.Y, 1));
				if (MT1c7eT81yy)
				{
					Stair2DCustomTagItem stair2DCustomTagItem = bhgc1zvopYC.FirstOrDefault((Stair2DCustomTagItem stair2DCustomTagItem_0) => stair2DCustomTagItem_0 != null && string.Equals(stair2DCustomTagItem_0.TagKey, zBBc7HBAUp6, StringComparison.OrdinalIgnoreCase));
					if (stair2DCustomTagItem != null)
					{
						stair2DCustomTagItem.PickPointLocal = stairPlanPoint;
					}
				}
				else
				{
					string key = Stair2DRebarConfig.FormatTagPickKey(zBBc7HBAUp6, YeHc7U6Jejm);
					VVNc1pEMt1K[key] = stairPlanPoint;
				}
				int tickCount6 = Environment.TickCount;
				if (tickCount6 - qEgcODHav8Y >= 28)
				{
					qEgcODHav8Y = tickCount6;
					ThFc5I38UGs(hO1cSnhc9D7());
				}
			}
			else if (!string.IsNullOrEmpty(q1sc1W7eWq6))
			{
				Point val7 = o9uc52AIe4t(position);
				double num3 = val7.X - PPgc18j2Ixn.X;
				double num4 = val7.Y - PPgc18j2Ixn.Y;
				SrUc1djuSxj[q1sc1W7eWq6] = new StairPlanPoint(Math.Round(baHc15qA4Uh.X + num3, 1), Math.Round(baHc15qA4Uh.Y + num4, 1));
				int tickCount7 = Environment.TickCount;
				if (tickCount7 - qEgcODHav8Y >= 28)
				{
					qEgcODHav8Y = tickCount7;
					ThFc5I38UGs(hO1cSnhc9D7());
				}
			}
			else if (!string.IsNullOrEmpty(JgJc7lX0Mc8))
			{
				Point val8 = o9uc52AIe4t(position);
				double num5 = val8.X - ELnc7mLW4N8.X;
				double num6 = val8.Y - ELnc7mLW4N8.Y;
				double num7 = num6;
				if (string.Equals(R3uc7MmHtgi, "V", StringComparison.OrdinalIgnoreCase))
				{
					num7 = num5;
				}
				else if (string.Equals(R3uc7MmHtgi, "A", StringComparison.OrdinalIgnoreCase))
				{
					double num8 = gnIc7xoBl7G.X - G6Ic79ovAPU.X;
					double num9 = gnIc7xoBl7G.Y - G6Ic79ovAPU.Y;
					double num10 = Math.Sqrt(num8 * num8 + num9 * num9);
					if (!(num10 <= 0.0001))
					{
						double num11 = (0.0 - num9) / num10;
						double num12 = num8 / num10;
						num7 = num5 * num11 + num6 * num12;
					}
				}
				L6Kc7nNV0SK[JgJc7lX0Mc8] = Math.Round(f9wc7jXl8mw + num7, 1);
				int tickCount8 = Environment.TickCount;
				if (tickCount8 - qEgcODHav8Y >= 28)
				{
					qEgcODHav8Y = tickCount8;
					ThFc5I38UGs(hO1cSnhc9D7());
				}
			}
			else if (!string.IsNullOrEmpty(K1ec1bI1xMG))
			{
				Point val9 = o9uc52AIe4t(position);
				double num13 = val9.X - EStc1huFqSY.X;
				double num14 = val9.Y - EStc1huFqSY.Y;
				if (!otKc1QiPuSt && !(Math.Sqrt(num13 * num13 + num14 * num14) * VbCc1kEXNNJ >= 3.5))
				{
					return;
				}
				otKc1QiPuSt = true;
				bool num15 = K1ec1bI1xMG.StartsWith("BEAM_", StringComparison.OrdinalIgnoreCase) || K1ec1bI1xMG.StartsWith("COL_", StringComparison.OrdinalIgnoreCase);
				Point value = val9;
				if (num15)
				{
					q1ac8qxamEa(EStc1huFqSY);
					value = H0Yc8OiCUyg(val9, out loic1rM9Xo8, K1ec1bI1xMG, EStc1huFqSY);
					PDmc16MrfxF = value;
				}
				else
				{
					loic1rM9Xo8 = null;
					PDmc16MrfxF = null;
				}
				double num16 = (value.X - EStc1huFqSY.X) * bvcc1GKaRSi;
				double num17 = (value.Y - EStc1huFqSY.Y) * bvcc1GKaRSi;
				if (!string.Equals(ck1c1B04vuP, "X", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(ck1c1B04vuP, "Y", StringComparison.OrdinalIgnoreCase))
					{
						num16 = 0.0;
					}
				}
				else
				{
					num17 = 0.0;
				}
				bool flag;
				double num18 = ((flag = !string.IsNullOrEmpty(loic1rM9Xo8)) ? Math.Round(jgtc1w8AGVL.X + num16, 1) : (Math.Round((jgtc1w8AGVL.X + num16) / 5.0) * 5.0));
				double num19 = (flag ? Math.Round(jgtc1w8AGVL.Y + num17, 1) : (Math.Round((jgtc1w8AGVL.Y + num17) / 5.0) * 5.0));
				FCuc1YkuiP8[K1ec1bI1xMG] = new StairPlanPoint(num18, num19);
				if (string.Equals(K1ec1bI1xMG, "BEAM_DCN", StringComparison.OrdinalIgnoreCase) || string.Equals(K1ec1bI1xMG, "BEAM_DCT", StringComparison.OrdinalIgnoreCase) || string.Equals(K1ec1bI1xMG, "BEAM_DDT", StringComparison.OrdinalIgnoreCase))
				{
					WkDc8PkqIqn();
				}
				int tickCount9 = Environment.TickCount;
				if (tickCount9 - qEgcODHav8Y >= 28)
				{
					qEgcODHav8Y = tickCount9;
					ThFc5I38UGs(hO1cSnhc9D7());
					if (StatusFooter != null)
					{
						string value2 = ((!flag) ? string.Empty : (" [" + loic1rM9Xo8 + "]"));
						StatusFooter.StatusText = $"Đang dịch '{B3Yc1vVoBBy}'{value2}: ΔX = {num18:0.#} mm, ΔY = {num19:0.#} mm";
					}
				}
			}
			else if (!string.IsNullOrEmpty(aO7c1PTBeQu))
			{
				Point val10 = o9uc52AIe4t(position);
				double num20 = val10.X - e6Dc1RGYsGO.X;
				double num21 = val10.Y - e6Dc1RGYsGO.Y;
				if (dhFc7gS8rDE || Math.Sqrt(num20 * num20 + num21 * num21) * VbCc1kEXNNJ >= 3.5)
				{
					dhFc7gS8rDE = true;
					sfNc1AoYkEO[aO7c1PTBeQu] = Math.Round(pEVc1JVy82k + num20, 1);
					sUwc1FH9aWi[aO7c1PTBeQu] = Math.Round(MJBc1DGfFKy + num21, 1);
					int tickCount10 = Environment.TickCount;
					if (tickCount10 - qEgcODHav8Y >= 32)
					{
						qEgcODHav8Y = tickCount10;
						ThFc5I38UGs(hO1cSnhc9D7());
					}
				}
			}
			else if (H24c13EhmtG)
			{
				Point position2 = e.GetPosition(this);
				y4kcOJ8iWh4 = position2 - p4vc1Ztyisx;
				((UIElement)Stair2DPreviewCanvas).RenderTransform = new TranslateTransform(y4kcOJ8iWh4.X, y4kcOJ8iWh4.Y);
			}
			else
			{
				if (r3Hc1uYw5MB || qdic7N425Zq || qsKc1a8RrQI || iBUc7XKljYa)
				{
					return;
				}
				Point val11 = o9uc52AIe4t(position);
				if (JKQc59hbD12(val11, out var d3TaIgctOdvjfPBVntrg_, out var int_))
				{
					bool num22 = !string.IsNullOrEmpty(Iwbc716DwMr) && string.Equals(d3TaIgctOdvjfPBVntrg_.BlockKey, Iwbc716DwMr, StringComparison.OrdinalIgnoreCase) && d3TaIgctOdvjfPBVntrg_.Mark == H3bc77tXclu;
					Vector val12 = val11 - d3TaIgctOdvjfPBVntrg_.PickPointsScene[int_];
					double length = val12.Length;
					if (num22 || length <= Math.Max(14.0, 6.0 / Math.Max(1E-06, VbCc1kEXNNJ)))
					{
						((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.Cross;
						return;
					}
				}
				if (YQyc5MSqlpE(val11) != null)
				{
					((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.Hand;
					return;
				}
				DimensionHandle dimensionHandle3 = Nhhc5m3WbsU(val11);
				if (dimensionHandle3 != null)
				{
					object stair2DPreviewCanvas = Stair2DPreviewCanvas;
					Cursor cursor;
					if (string.Equals(dimensionHandle3.Orientation, "V", StringComparison.OrdinalIgnoreCase))
					{
						cursor = Cursors.SizeWE;
					}
					else
					{
						cursor = (string.Equals(dimensionHandle3.Orientation, "H", StringComparison.OrdinalIgnoreCase) ? Cursors.SizeNS : Cursors.Hand);
					}
					((FrameworkElement)stair2DPreviewCanvas).Cursor = cursor;
					return;
				}
				PlanElementHandle planElementHandle2 = ztSc5N0ZFA5(val11);
				if (planElementHandle2 == null)
				{
					if (JNEc5Q1AcD1(val11, out var bboDKRczDI3JNtrZ2vnf_, out var int_2, out var int_3))
					{
						if (int_2 >= 0)
						{
							((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.Cross;
							return;
						}
						if (int_3 >= 0 && bboDKRczDI3JNtrZ2vnf_.LocalPointsUz != null && int_3 + 1 < bboDKRczDI3JNtrZ2vnf_.LocalPointsUz.Count)
						{
							double num23 = Math.Abs(bboDKRczDI3JNtrZ2vnf_.LocalPointsUz[int_3 + 1].X - bboDKRczDI3JNtrZ2vnf_.LocalPointsUz[int_3].X);
							double num24 = Math.Abs(bboDKRczDI3JNtrZ2vnf_.LocalPointsUz[int_3 + 1].Y - bboDKRczDI3JNtrZ2vnf_.LocalPointsUz[int_3].Y);
							object stair2DPreviewCanvas2 = Stair2DPreviewCanvas;
							Cursor cursor2;
							if (num24 > 4.0)
							{
								cursor2 = ((num23 > 4.0) ? Cursors.SizeAll : Cursors.SizeWE);
							}
							else
							{
								cursor2 = Cursors.SizeNS;
							}
							((FrameworkElement)stair2DPreviewCanvas2).Cursor = cursor2;
							return;
						}
					}
					if (G0Qc5bkTsaK(val11).Count <= 0)
					{
						((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.SizeAll;
					}
					else
					{
						((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.Hand;
					}
				}
				else if (string.Equals(planElementHandle2.ConstrainAxis, "X", StringComparison.OrdinalIgnoreCase))
				{
					((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.SizeWE;
				}
				else if (!string.Equals(planElementHandle2.ConstrainAxis, "Y", StringComparison.OrdinalIgnoreCase))
				{
					((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.Hand;
				}
				else
				{
					((FrameworkElement)Stair2DPreviewCanvas).Cursor = Cursors.SizeNS;
				}
			}
			return;
		}
		Point point_4 = o9uc52AIe4t(position);
		double num25 = point_4.X - FH2c7oRG9SG.X;
		double num26 = point_4.Y - FH2c7oRG9SG.Y;
		if (!CX8c7Y9RaiB && Math.Sqrt(num25 * num25 + num26 * num26) * VbCc1kEXNNJ < 3.5)
		{
			return;
		}
		CX8c7Y9RaiB = true;
		if (!vWfc56mya3U(point_4, out var string_2))
		{
			return;
		}
		int tickCount11 = Environment.TickCount;
		if (tickCount11 - qEgcODHav8Y >= 28)
		{
			qEgcODHav8Y = tickCount11;
			ThFc5I38UGs(hO1cSnhc9D7());
			if (StatusFooter != null && !string.IsNullOrEmpty(string_2))
			{
				StatusFooter.StatusText = string_2;
			}
		}
	}

	private void Gnyc502JxYw(object sender, MouseButtonEventArgs e)
	{
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(IESc7KtbofH))
		{
			if (!string.IsNullOrEmpty(zBBc7HBAUp6))
			{
				if (bx6c7r3Hs83 != null)
				{
					ijWc5nZT2TP(bx6c7r3Hs83);
					bx6c7r3Hs83 = null;
				}
				zBBc7HBAUp6 = null;
				YeHc7U6Jejm = -1;
				((UIElement)Stair2DPreviewCanvas).ReleaseMouseCapture();
				ThFc5I38UGs(hO1cSnhc9D7());
				if (StatusFooter != null)
				{
					StatusFooter.StatusText = "Đã cập nhật vị trí chân Leader của Tag thép.";
				}
			}
			else if (!string.IsNullOrEmpty(q1sc1W7eWq6))
			{
				if (bx6c7r3Hs83 != null)
				{
					ijWc5nZT2TP(bx6c7r3Hs83);
					bx6c7r3Hs83 = null;
				}
				q1sc1W7eWq6 = null;
				((UIElement)Stair2DPreviewCanvas).ReleaseMouseCapture();
				ThFc5I38UGs(hO1cSnhc9D7());
			}
			else if (string.IsNullOrEmpty(JgJc7lX0Mc8))
			{
				if (!string.IsNullOrEmpty(K1ec1bI1xMG))
				{
					bool flag = otKc1QiPuSt;
					string ctfhULnvCCg = K1ec1bI1xMG;
					string b3Yc1vVoBBy = B3Yc1vVoBBy;
					Point eStc1huFqSY = EStc1huFqSY;
					string text = loic1rM9Xo8;
					K1ec1bI1xMG = null;
					B3Yc1vVoBBy = null;
					otKc1QiPuSt = false;
					PDmc16MrfxF = null;
					loic1rM9Xo8 = null;
					NhWc7WK3nM9.Clear();
					((UIElement)Stair2DPreviewCanvas).ReleaseMouseCapture();
					PlanElementHandle planElementHandle2 = wWPc1NyUQ3j?.PlanElementHandles?.FirstOrDefault((PlanElementHandle h) => h != null && string.Equals(h.ElementKey, ctfhULnvCCg, StringComparison.OrdinalIgnoreCase));
					if (flag)
					{
						if (bx6c7r3Hs83 != null)
						{
							ijWc5nZT2TP(bx6c7r3Hs83);
							bx6c7r3Hs83 = null;
						}
						if (planElementHandle2 != null && planElementHandle2.IsStructuralMember)
						{
							gGHc1XpfhrB = ctfhULnvCCg;
							nRvc10W42DH = true;
							W1Bc12waw6D = 0;
						}
						WkDc8PkqIqn();
						ThFc5I38UGs(hO1cSnhc9D7());
						if (StatusFooter != null)
						{
							StatusFooter.StatusText = "Đã cập nhật vị trí '" + b3Yc1vVoBBy + "' trên Mặt bằng. Click P1 để Move tiếp hoặc bấm ESC để bỏ chọn.";
						}
						return;
					}
					bx6c7r3Hs83 = null;
					if (planElementHandle2 != null && planElementHandle2.IsStructuralMember)
					{
						KRuc53MX1n3(planElementHandle2);
						Ntoc1fwodwt = eStc1huFqSY;
						C01c1I4aBhg = eStc1huFqSY;
						dp2c1yUx3M1 = text;
						W1Bc12waw6D = 1;
						FGKc1SFxyjr = string.Empty;
						q1ac8qxamEa(eStc1huFqSY);
						OOgc58Gw3W2();
						if (StatusFooter != null)
						{
							string value = ((!string.IsNullOrEmpty(text)) ? (" [" + text + "]") : string.Empty);
							StatusFooter.StatusText = $"Đang Move '{planElementHandle2.DisplayTitle}' từ P1{value} — Di chuột tới Điểm đích P2 và Click để đặt (Có OSNAP END/MID/CEN/INT/PERP/GRID, giữ Shift khóa ngang/dọc, gõ khoảng cách mm + Enter, Chuột phải để chọn lại P1).";
						}
					}
				}
				else if (!string.IsNullOrEmpty(aO7c1PTBeQu))
				{
					bool flag2 = dhFc7gS8rDE;
					aO7c1PTBeQu = null;
					dhFc7gS8rDE = false;
					((UIElement)Stair2DPreviewCanvas).ReleaseMouseCapture();
					if (flag2)
					{
						if (bx6c7r3Hs83 != null)
						{
							ijWc5nZT2TP(bx6c7r3Hs83);
							bx6c7r3Hs83 = null;
						}
						ThFc5I38UGs(hO1cSnhc9D7());
						if (StatusFooter != null)
						{
							StatusFooter.StatusText = "Đã cập nhật vị trí cụm hình trên khung giấy.";
						}
						return;
					}
					bx6c7r3Hs83 = null;
					if (!string.IsNullOrEmpty(gGHc1XpfhrB))
					{
						OY6c5T3qP98();
						if (StatusFooter != null)
						{
							StatusFooter.StatusText = "Đã bỏ chọn Dầm/Cột trên Mặt bằng.";
						}
					}
					else if (!string.IsNullOrEmpty(ONgc7uLyGI7))
					{
						Rapc5DsBgTM();
						if (StatusFooter != null)
						{
							StatusFooter.StatusText = "Đã bỏ chọn thanh thép trên mặt cắt.";
						}
					}
				}
				else
				{
					if (!H24c13EhmtG)
					{
						return;
					}
					H24c13EhmtG = false;
					((UIElement)Stair2DPreviewCanvas).ReleaseMouseCapture();
					if (Math.Abs(y4kcOJ8iWh4.X) > 2.0 || Math.Abs(y4kcOJ8iWh4.Y) > 2.0)
					{
						My1c1Tkl3om += y4kcOJ8iWh4;
						y4kcOJ8iWh4 = new Vector(0.0, 0.0);
						OOgc58Gw3W2();
						return;
					}
					((UIElement)Stair2DPreviewCanvas).RenderTransform = System.Windows.Media.Transform.Identity;
					if (e.ChangedButton != MouseButton.Left || string.IsNullOrEmpty(gGHc1XpfhrB))
					{
						if (e.ChangedButton == MouseButton.Left && !string.IsNullOrEmpty(ONgc7uLyGI7))
						{
							Rapc5DsBgTM();
							if (StatusFooter != null)
							{
								StatusFooter.StatusText = "Đã bỏ chọn thanh thép trên mặt cắt.";
							}
						}
					}
					else
					{
						OY6c5T3qP98();
						if (StatusFooter != null)
						{
							StatusFooter.StatusText = "Đã bỏ chọn Dầm/Cột trên Mặt bằng.";
						}
					}
				}
			}
			else
			{
				if (bx6c7r3Hs83 != null)
				{
					ijWc5nZT2TP(bx6c7r3Hs83);
					bx6c7r3Hs83 = null;
				}
				JgJc7lX0Mc8 = null;
				((UIElement)Stair2DPreviewCanvas).ReleaseMouseCapture();
				ThFc5I38UGs(hO1cSnhc9D7());
				if (StatusFooter != null)
				{
					StatusFooter.StatusText = "Đã cập nhật vị trí đường Dim.";
				}
			}
			return;
		}
		bool cX8c7Y9RaiB = CX8c7Y9RaiB;
		Point fH2c7oRG9SG = FH2c7oRG9SG;
		IESc7KtbofH = null;
		M1vc74CJGRu = -1;
		BFkc7EpLoDX = -1;
		CX8c7Y9RaiB = false;
		((UIElement)Stair2DPreviewCanvas).ReleaseMouseCapture();
		if (cX8c7Y9RaiB)
		{
			if (bx6c7r3Hs83 != null)
			{
				ijWc5nZT2TP(bx6c7r3Hs83);
				bx6c7r3Hs83 = null;
			}
			Point point_ = o9uc52AIe4t(e.GetPosition((IInputElement)Stair2DPreviewCanvas));
			vWfc56mya3U(point_, out var _);
			ThFc5I38UGs(hO1cSnhc9D7());
			StairRebarDefinition stairRebarDefinition2 = gCyc5wSXYhq();
			if (StatusFooter != null && stairRebarDefinition2 != null)
			{
				StatusFooter.StatusText = YHBc5vjXJbx(stairRebarDefinition2, 0, 1);
			}
		}
		else
		{
			bx6c7r3Hs83 = null;
			OYMc5B4y1vL(fH2c7oRG9SG);
		}
	}

	private Point o9uc52AIe4t(Point point_21)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(1E-06, VbCc1kEXNNJ);
		double num2 = (point_21.X - idVcObsY12Q) / num;
		double num3 = t3gcOBnLH6H - (point_21.Y - T2dcOv8ouuU) / num;
		return new Point(num2, num3);
	}

	private Stair2DDrawingResult PWDc5fQjIwP(StairLayout stairLayout_0, bool bool_35 = false)
	{
		DP1cyxuoUOQ();
		TitleBlockOption titleBlockOption2 = ((Selector)Stair2DTitleBlockCombo)?.SelectedItem as TitleBlockOption;
		double double_ = ((titleBlockOption2 == null || titleBlockOption2.OuterWidthMm <= 100.0) ? 420.0 : titleBlockOption2.OuterWidthMm);
		double double_2 = ((titleBlockOption2 == null || titleBlockOption2.OuterHeightMm <= 100.0) ? 297.0 : titleBlockOption2.OuterHeightMm);
		double double_3 = titleBlockOption2?.PadLeftMm ?? 25.0;
		double double_4 = titleBlockOption2?.PadBottomMm ?? 10.0;
		double double_5 = titleBlockOption2?.PadRightMm ?? 30.0;
		double double_6 = titleBlockOption2?.PadTopMm ?? 10.0;
		bool flag = titleBlockOption2?.PreviewLinesMm != null && titleBlockOption2.PreviewLinesMm.Count > 0;
		string string_ = ((!bool_35) ? Kquc8fHA0K5() : "SHEET");
		return StairDrawingBuilder.t3XcabZDw6l(stairLayout_0, double_, double_2, double_3, double_4, double_5, double_6, !flag, string_);
	}

	private void ThFc5I38UGs(StairLayout stairLayout_0)
	{
		if (Stair2DRebar3DPanel != null && ((UIElement)Stair2DRebar3DPanel).Visibility == System.Windows.Visibility.Visible)
		{
			D1ec8X876Xg(stairLayout_0);
		}
		if (Stair2DPreviewCanvas != null && ((FrameworkElement)Stair2DPreviewCanvas).ActualWidth >= 30.0 && !(((FrameworkElement)Stair2DPreviewCanvas).ActualHeight < 30.0))
		{
			wWPc1NyUQ3j = PWDc5fQjIwP(stairLayout_0);
			OOgc58Gw3W2();
		}
	}

	private static Brush LFtc5yHxx8v(byte byte_0, byte byte_1, byte byte_2)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte_0, byte_1, byte_2));
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	private static Brush Ex1c5SbbvNC(byte byte_0, byte byte_1, byte byte_2, byte byte_3)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(byte_0, byte_1, byte_2, byte_3));
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	private static DoubleCollection Yrjc5W4D8xQ(params double[] values)
	{
		DoubleCollection doubleCollection = new DoubleCollection(values);
		((Freezable)doubleCollection).Freeze();
		return doubleCollection;
	}

	private void OOgc58Gw3W2()
	{
		//IL_1c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c39: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c58: Unknown result type (might be due to invalid IL or missing references)
		//IL_3990: Unknown result type (might be due to invalid IL or missing references)
		//IL_3995: Unknown result type (might be due to invalid IL or missing references)
		//IL_39a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_39a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4239: Unknown result type (might be due to invalid IL or missing references)
		//IL_4260: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_220a: Unknown result type (might be due to invalid IL or missing references)
		//IL_220f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2220: Unknown result type (might be due to invalid IL or missing references)
		//IL_2225: Unknown result type (might be due to invalid IL or missing references)
		//IL_1faf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d32: Unknown result type (might be due to invalid IL or missing references)
		//IL_2259: Unknown result type (might be due to invalid IL or missing references)
		//IL_225b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e13: Unknown result type (might be due to invalid IL or missing references)
		//IL_2060: Unknown result type (might be due to invalid IL or missing references)
		//IL_2065: Unknown result type (might be due to invalid IL or missing references)
		//IL_207f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2084: Unknown result type (might be due to invalid IL or missing references)
		//IL_2396: Unknown result type (might be due to invalid IL or missing references)
		//IL_239b: Unknown result type (might be due to invalid IL or missing references)
		//IL_23b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_23b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_23bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_23d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_23d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2188: Unknown result type (might be due to invalid IL or missing references)
		//IL_2195: Unknown result type (might be due to invalid IL or missing references)
		//IL_28c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_28ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_28df: Unknown result type (might be due to invalid IL or missing references)
		//IL_28e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_28f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_28fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_290b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2910: Unknown result type (might be due to invalid IL or missing references)
		//IL_2919: Unknown result type (might be due to invalid IL or missing references)
		//IL_291b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2929: Unknown result type (might be due to invalid IL or missing references)
		//IL_292b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2939: Unknown result type (might be due to invalid IL or missing references)
		//IL_293b: Unknown result type (might be due to invalid IL or missing references)
		//IL_295d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2976: Unknown result type (might be due to invalid IL or missing references)
		//IL_299b: Unknown result type (might be due to invalid IL or missing references)
		//IL_29b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_29e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_29ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_29f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2586: Unknown result type (might be due to invalid IL or missing references)
		//IL_258b: Unknown result type (might be due to invalid IL or missing references)
		//IL_259c: Unknown result type (might be due to invalid IL or missing references)
		//IL_25a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_25a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_25ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_25b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_25b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_25c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_25c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_25d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_25d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_25e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_25e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2606: Unknown result type (might be due to invalid IL or missing references)
		//IL_261f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2644: Unknown result type (might be due to invalid IL or missing references)
		//IL_265d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2756: Unknown result type (might be due to invalid IL or missing references)
		//IL_275b: Unknown result type (might be due to invalid IL or missing references)
		//IL_276c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2771: Unknown result type (might be due to invalid IL or missing references)
		//IL_2782: Unknown result type (might be due to invalid IL or missing references)
		//IL_2787: Unknown result type (might be due to invalid IL or missing references)
		//IL_2798: Unknown result type (might be due to invalid IL or missing references)
		//IL_279d: Unknown result type (might be due to invalid IL or missing references)
		//IL_27a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_27a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_27b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_27b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_27c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_27c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_2803: Unknown result type (might be due to invalid IL or missing references)
		//IL_2828: Unknown result type (might be due to invalid IL or missing references)
		//IL_2841: Unknown result type (might be due to invalid IL or missing references)
		//IL_2876: Unknown result type (might be due to invalid IL or missing references)
		//IL_287b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2885: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_2715: Unknown result type (might be due to invalid IL or missing references)
		//IL_271a: Unknown result type (might be due to invalid IL or missing references)
		//IL_271f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bba: Unknown result type (might be due to invalid IL or missing references)
		//IL_2be9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c17: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c69: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c72: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d75: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2da3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2df5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1410: Unknown result type (might be due to invalid IL or missing references)
		//IL_142f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1438: Unknown result type (might be due to invalid IL or missing references)
		//IL_1462: Unknown result type (might be due to invalid IL or missing references)
		//IL_146b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1323: Unknown result type (might be due to invalid IL or missing references)
		//IL_1328: Unknown result type (might be due to invalid IL or missing references)
		//IL_1370: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a73: Unknown result type (might be due to invalid IL or missing references)
		//IL_56eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_56f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5707: Unknown result type (might be due to invalid IL or missing references)
		//IL_570c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a65: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ecd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ed2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2edd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ee2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ef0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ef5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2efa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f05: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f13: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f18: Unknown result type (might be due to invalid IL or missing references)
		//IL_5839: Unknown result type (might be due to invalid IL or missing references)
		//IL_583e: Unknown result type (might be due to invalid IL or missing references)
		//IL_585b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5860: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ae7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4aec: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b22: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b49: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b66: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4370: Unknown result type (might be due to invalid IL or missing references)
		//IL_4375: Unknown result type (might be due to invalid IL or missing references)
		//IL_4340: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed7: Unknown result type (might be due to invalid IL or missing references)
		//IL_586e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5873: Unknown result type (might be due to invalid IL or missing references)
		//IL_5890: Unknown result type (might be due to invalid IL or missing references)
		//IL_5895: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a55: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d22: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d48: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d64: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_414a: Unknown result type (might be due to invalid IL or missing references)
		//IL_444a: Unknown result type (might be due to invalid IL or missing references)
		//IL_444f: Unknown result type (might be due to invalid IL or missing references)
		//IL_44f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_44fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4500: Unknown result type (might be due to invalid IL or missing references)
		//IL_4518: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c74: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c79: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c98: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4300: Unknown result type (might be due to invalid IL or missing references)
		//IL_430b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4310: Unknown result type (might be due to invalid IL or missing references)
		//IL_4315: Unknown result type (might be due to invalid IL or missing references)
		//IL_362f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ce4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ce9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cf2: Unknown result type (might be due to invalid IL or missing references)
		//IL_5bd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_33da: Unknown result type (might be due to invalid IL or missing references)
		//IL_33df: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_33f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_33fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3402: Unknown result type (might be due to invalid IL or missing references)
		//IL_3407: Unknown result type (might be due to invalid IL or missing references)
		//IL_3412: Unknown result type (might be due to invalid IL or missing references)
		//IL_3417: Unknown result type (might be due to invalid IL or missing references)
		//IL_3420: Unknown result type (might be due to invalid IL or missing references)
		//IL_3425: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e06: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e31: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e54: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e59: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e72: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e77: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e80: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e85: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ec9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f59: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_179b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5340: Unknown result type (might be due to invalid IL or missing references)
		//IL_5345: Unknown result type (might be due to invalid IL or missing references)
		//IL_5356: Unknown result type (might be due to invalid IL or missing references)
		//IL_535b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5364: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_5aff: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b25: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1804: Unknown result type (might be due to invalid IL or missing references)
		//IL_1809: Unknown result type (might be due to invalid IL or missing references)
		//IL_181a: Unknown result type (might be due to invalid IL or missing references)
		//IL_181f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1822: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_18bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_18fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1934: Unknown result type (might be due to invalid IL or missing references)
		//IL_193d: Unknown result type (might be due to invalid IL or missing references)
		//IL_193f: Unknown result type (might be due to invalid IL or missing references)
		//IL_51ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_51f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_5204: Unknown result type (might be due to invalid IL or missing references)
		//IL_5209: Unknown result type (might be due to invalid IL or missing references)
		//IL_5385: Unknown result type (might be due to invalid IL or missing references)
		//IL_538a: Unknown result type (might be due to invalid IL or missing references)
		//IL_539e: Unknown result type (might be due to invalid IL or missing references)
		//IL_53a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_53ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_5738: Unknown result type (might be due to invalid IL or missing references)
		//IL_50d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_5767: Unknown result type (might be due to invalid IL or missing references)
		//IL_195a: Unknown result type (might be due to invalid IL or missing references)
		//IL_188a: Unknown result type (might be due to invalid IL or missing references)
		//IL_50d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_197d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_19cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a08: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_50f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_50fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_5109: Unknown result type (might be due to invalid IL or missing references)
		//IL_510e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5117: Unknown result type (might be due to invalid IL or missing references)
		//IL_511c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5121: Unknown result type (might be due to invalid IL or missing references)
		//IL_5126: Unknown result type (might be due to invalid IL or missing references)
		//IL_5131: Unknown result type (might be due to invalid IL or missing references)
		//IL_5136: Unknown result type (might be due to invalid IL or missing references)
		//IL_513f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3673: Unknown result type (might be due to invalid IL or missing references)
		//IL_3678: Unknown result type (might be due to invalid IL or missing references)
		//IL_368d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3692: Unknown result type (might be due to invalid IL or missing references)
		//IL_369b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1965: Unknown result type (might be due to invalid IL or missing references)
		//IL_1967: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3091: Unknown result type (might be due to invalid IL or missing references)
		//IL_3096: Unknown result type (might be due to invalid IL or missing references)
		//IL_47ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_47b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_47b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_569c: Unknown result type (might be due to invalid IL or missing references)
		//IL_56a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_56ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_56b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_56c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_56c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_126d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_30a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_30ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_30c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_30c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_30d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_30de: Unknown result type (might be due to invalid IL or missing references)
		//IL_30e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_30e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_30fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3102: Unknown result type (might be due to invalid IL or missing references)
		//IL_3115: Unknown result type (might be due to invalid IL or missing references)
		//IL_311a: Unknown result type (might be due to invalid IL or missing references)
		//IL_153d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1542: Unknown result type (might be due to invalid IL or missing references)
		//IL_1553: Unknown result type (might be due to invalid IL or missing references)
		//IL_1558: Unknown result type (might be due to invalid IL or missing references)
		//IL_36c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_36c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_36dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_36e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_36eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_49f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_49f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a07: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a15: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a21: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a31: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_37fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3800: Unknown result type (might be due to invalid IL or missing references)
		//IL_381e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3823: Unknown result type (might be due to invalid IL or missing references)
		//IL_382c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3831: Unknown result type (might be due to invalid IL or missing references)
		//IL_3841: Unknown result type (might be due to invalid IL or missing references)
		//IL_3846: Unknown result type (might be due to invalid IL or missing references)
		//IL_385c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3861: Unknown result type (might be due to invalid IL or missing references)
		//IL_386a: Unknown result type (might be due to invalid IL or missing references)
		//IL_386f: Unknown result type (might be due to invalid IL or missing references)
		//IL_38a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_4038: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_320b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3210: Unknown result type (might be due to invalid IL or missing references)
		//IL_3222: Unknown result type (might be due to invalid IL or missing references)
		//IL_3227: Unknown result type (might be due to invalid IL or missing references)
		//IL_3230: Unknown result type (might be due to invalid IL or missing references)
		//IL_3235: Unknown result type (might be due to invalid IL or missing references)
		//IL_5824: Unknown result type (might be due to invalid IL or missing references)
		//IL_5829: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e58: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e73: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f32: Unknown result type (might be due to invalid IL or missing references)
		//IL_47f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_47fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_481f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4824: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fe0: Unknown result type (might be due to invalid IL or missing references)
		//IL_35e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_48c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_48c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_48d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_48d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_48e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_48e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4908: Unknown result type (might be due to invalid IL or missing references)
		//IL_490d: Unknown result type (might be due to invalid IL or missing references)
		//IL_45a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_45a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_45b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_45be: Unknown result type (might be due to invalid IL or missing references)
		//IL_45d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_45d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_45eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_45f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_45f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_45fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_460f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4614: Unknown result type (might be due to invalid IL or missing references)
		//IL_4627: Unknown result type (might be due to invalid IL or missing references)
		//IL_462c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d48: Unknown result type (might be due to invalid IL or missing references)
		//IL_5528: Unknown result type (might be due to invalid IL or missing references)
		//IL_552d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5544: Unknown result type (might be due to invalid IL or missing references)
		//IL_5549: Unknown result type (might be due to invalid IL or missing references)
		//IL_5560: Unknown result type (might be due to invalid IL or missing references)
		//IL_5565: Unknown result type (might be due to invalid IL or missing references)
		//IL_557c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5581: Unknown result type (might be due to invalid IL or missing references)
		//IL_55da: Unknown result type (might be due to invalid IL or missing references)
		//IL_55df: Unknown result type (might be due to invalid IL or missing references)
		//IL_55f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_55fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_5612: Unknown result type (might be due to invalid IL or missing references)
		//IL_5617: Unknown result type (might be due to invalid IL or missing references)
		//IL_562e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5633: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass505_0 CS_0024_003C_003E8__locals47 = new _003C_003Ec__DisplayClass505_0();
		if (Stair2DPreviewCanvas == null || !(((FrameworkElement)Stair2DPreviewCanvas).ActualWidth >= 30.0) || ((FrameworkElement)Stair2DPreviewCanvas).ActualHeight < 30.0)
		{
			return;
		}
		((UIElement)Stair2DPreviewCanvas).RenderTransform = System.Windows.Media.Transform.Identity;
		((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Clear();
		if (wWPc1NyUQ3j?.Scene == null)
		{
			return;
		}
		double num = Math.Max(100.0, wWPc1NyUQ3j.OuterWidthMm);
		CS_0024_003C_003E8__locals47.fwAhU9KqciZ = Math.Max(100.0, wWPc1NyUQ3j.OuterHeightMm);
		double num2 = Math.Max(1.0, wWPc1NyUQ3j.BaseScale);
		t3gcOBnLH6H = CS_0024_003C_003E8__locals47.fwAhU9KqciZ;
		double val = Math.Min((((FrameworkElement)Stair2DPreviewCanvas).ActualWidth - 48.0) / num, (((FrameworkElement)Stair2DPreviewCanvas).ActualHeight - 48.0) / CS_0024_003C_003E8__locals47.fwAhU9KqciZ);
		val = Math.Max(0.002, val);
		CS_0024_003C_003E8__locals47.PtNhUlcseAq = Math.Max(0.002, val * S48c1crPZFm);
		VbCc1kEXNNJ = CS_0024_003C_003E8__locals47.PtNhUlcseAq;
		CS_0024_003C_003E8__locals47.GknhUerqbNS = (((FrameworkElement)Stair2DPreviewCanvas).ActualWidth - num * CS_0024_003C_003E8__locals47.PtNhUlcseAq) * 0.5 + My1c1Tkl3om.X;
		CS_0024_003C_003E8__locals47.ORKhUMK3peQ = (((FrameworkElement)Stair2DPreviewCanvas).ActualHeight - CS_0024_003C_003E8__locals47.fwAhU9KqciZ * CS_0024_003C_003E8__locals47.PtNhUlcseAq) * 0.5 + My1c1Tkl3om.Y;
		idVcObsY12Q = CS_0024_003C_003E8__locals47.GknhUerqbNS;
		T2dcOv8ouuU = CS_0024_003C_003E8__locals47.ORKhUMK3peQ;
		Func<double, double, Point> func = (double sx, double sy) =>
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			return new Point(CS_0024_003C_003E8__locals47.GknhUerqbNS + sx * CS_0024_003C_003E8__locals47.PtNhUlcseAq, CS_0024_003C_003E8__locals47.ORKhUMK3peQ + (CS_0024_003C_003E8__locals47.fwAhU9KqciZ - sy) * CS_0024_003C_003E8__locals47.PtNhUlcseAq);
		};
		if (((Selector)Stair2DTitleBlockCombo)?.SelectedItem is TitleBlockOption titleBlockOption2 && LI5c8Iekg2j())
		{
			if (titleBlockOption2.PreviewLinesMm != null && titleBlockOption2.PreviewLinesMm.Count > 0)
			{
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					foreach (Tuple<double, double, double, double> item in titleBlockOption2.PreviewLinesMm)
					{
						streamGeometryContext.BeginFigure(func(item.Item1 * num2, item.Item2 * num2), isFilled: false, isClosed: false);
						streamGeometryContext.LineTo(func(item.Item3 * num2, item.Item4 * num2), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry).Freeze();
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Path
				{
					Data = streamGeometry,
					Stroke = if4cO2J21xV,
					StrokeThickness = 0.85,
					IsHitTestVisible = false
				});
			}
			double num3 = ((titleBlockOption2.OuterWidthMm <= 100.0) ? (num / num2) : titleBlockOption2.OuterWidthMm);
			double num4 = ((titleBlockOption2.OuterHeightMm <= 100.0) ? (CS_0024_003C_003E8__locals47.fwAhU9KqciZ / num2) : titleBlockOption2.OuterHeightMm);
			double num5 = titleBlockOption2.PadLeftMm * num2;
			double num6 = titleBlockOption2.PadBottomMm * num2;
			double arg = Math.Max(num5 + 20.0, (num3 - titleBlockOption2.PadRightMm) * num2);
			double arg2 = Math.Max(num6 + 20.0, (num4 - titleBlockOption2.PadTopMm) * num2);
			Point val2 = func(num5, arg2);
			Point val3 = func(arg, num6);
			System.Windows.Shapes.Rectangle element = new System.Windows.Shapes.Rectangle
			{
				Width = Math.Max(4.0, val3.X - val2.X),
				Height = Math.Max(4.0, val3.Y - val2.Y),
				Stroke = PS8cOfUIWVu,
				StrokeThickness = 1.0,
				StrokeDashArray = fkocOqA8u4F,
				Fill = Brushes.Transparent,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element, val2.X);
			Canvas.SetTop(element, val2.Y);
			((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element);
		}
		DrawingScene scene = wWPc1NyUQ3j.Scene;
		Point val4;
		foreach (ScenePolyline poly in scene.Polys)
		{
			if (poly.gl8sm2foyLO == null || poly.gl8sm2foyLO.Count < 2)
			{
				continue;
			}
			Brush stroke = Sbqc5AN9VVw(poly.Layer);
			double strokeThickness = NU2c5F21AEc(poly.Layer);
			StreamGeometry streamGeometry2 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				bool isFilled = !string.IsNullOrEmpty(poly.Fill) && !string.Equals(poly.Fill, "HATCH_BRICK", StringComparison.OrdinalIgnoreCase);
				val4 = poly.gl8sm2foyLO[0];
				double x = val4.X;
				val4 = poly.gl8sm2foyLO[0];
				streamGeometryContext2.BeginFigure(func(x, val4.Y), isFilled, poly.kjdsmf7ri0R);
				int num7 = ((!poly.kjdsmf7ri0R) ? (poly.gl8sm2foyLO.Count - 1) : poly.gl8sm2foyLO.Count);
				for (int num8 = 0; num8 < num7; num8++)
				{
					Point val5 = poly.gl8sm2foyLO[num8];
					Point val6 = poly.gl8sm2foyLO[(num8 + 1) % poly.gl8sm2foyLO.Count];
					double num9 = 0.0;
					if (poly.PeIsmy7IOYS != null)
					{
						foreach (KeyValuePair<int, double> peIsmy7IOY in poly.PeIsmy7IOYS)
						{
							if (peIsmy7IOY.Key == num8)
							{
								num9 = peIsmy7IOY.Value;
								break;
							}
						}
					}
					if (!(Math.Abs(num9) > 0.0001))
					{
						streamGeometryContext2.LineTo(func(val6.X, val6.Y), isStroked: true, isSmoothJoin: false);
						continue;
					}
					double num10 = Math.Sqrt((val6.X - val5.X) * (val6.X - val5.X) + (val6.Y - val5.Y) * (val6.Y - val5.Y)) * (1.0 + num9 * num9) / (4.0 * Math.Abs(num9));
					double num11 = Math.Max(1.0, num10 * CS_0024_003C_003E8__locals47.PtNhUlcseAq);
					streamGeometryContext2.ArcTo(func(val6.X, val6.Y), new Size(num11, num11), 0.0, isLargeArc: false, (!(num9 >= 0.0)) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise, isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry2).Freeze();
			System.Windows.Shapes.Path path = new System.Windows.Shapes.Path
			{
				Data = streamGeometry2,
				Stroke = stroke,
				StrokeThickness = strokeThickness,
				IsHitTestVisible = false
			};
			if (string.Equals(poly.JSxsmINC5fp, "DASHED", StringComparison.OrdinalIgnoreCase))
			{
				path.StrokeDashArray = SY9cO1P1jnn;
			}
			((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(path);
		}
		CS_0024_003C_003E8__locals47.SjrhUxlu746 = new Dictionary<string, List<KeyValuePair<Point, Point>>>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, List<KeyValuePair<Point, double>>> dictionary = new Dictionary<string, List<KeyValuePair<Point, double>>>(StringComparer.OrdinalIgnoreCase);
		List<KeyValuePair<Point, double>> list = new List<KeyValuePair<Point, double>>();
		double num12 = Math.Max(35.0, 2.2 * (double)Math.Max(10, wWPc1NyUQ3j.BaseScale));
		foreach (ScenePolyline poly2 in scene.Polys)
		{
			if (!poly2.kjdsmf7ri0R || poly2.gl8sm2foyLO == null || poly2.gl8sm2foyLO.Count < 3 || !string.Equals(poly2.Fill, "HATCH_BRICK", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			double num13 = double.MaxValue;
			double num14 = double.MinValue;
			for (int num15 = 0; num15 < poly2.gl8sm2foyLO.Count; num15++)
			{
				val4 = poly2.gl8sm2foyLO[num15];
				double y = val4.Y;
				val4 = poly2.gl8sm2foyLO[num15];
				double num16 = y - val4.X;
				if (!(num16 >= num13))
				{
					num13 = num16;
				}
				if (!(num16 <= num14))
				{
					num14 = num16;
				}
			}
			double num17 = Math.Ceiling(num13 / num12) * num12;
			List<double> list2 = new List<double>(8);
			for (double num18 = num17; !(num18 > num14 - 0.001); num18 += num12)
			{
				list2.Clear();
				for (int num19 = 0; num19 < poly2.gl8sm2foyLO.Count; num19++)
				{
					Point val7 = poly2.gl8sm2foyLO[num19];
					Point val8 = poly2.gl8sm2foyLO[(num19 + 1) % poly2.gl8sm2foyLO.Count];
					double num20 = val7.Y - val7.X - num18;
					double num21 = val8.Y - val8.X - num18;
					if ((!(num20 > 0.0) && num21 > 0.0) || (num20 > 0.0 && num21 <= 0.0))
					{
						double num22 = (0.0 - num20) / (num21 - num20);
						list2.Add(val7.X + num22 * (val8.X - val7.X));
					}
				}
				if (list2.Count < 2)
				{
					continue;
				}
				list2.Sort();
				for (int num23 = 0; num23 + 1 < list2.Count; num23 += 2)
				{
					double num24 = list2[num23];
					double num25 = list2[num23 + 1];
					if (!(Math.Abs(num25 - num24) <= 1.0))
					{
						CS_0024_003C_003E8__locals47.paChUiM4wy9(poly2.Layer, func(num24, num24 + num18), func(num25, num25 + num18));
					}
				}
			}
		}
		foreach (SceneLine line3 in scene.Lines)
		{
			Point a = func(line3.X1, line3.Y1);
			Point b = func(line3.X2, line3.Y2);
			if (!string.Equals(line3.fswsmQdDQEI, "DASHED", StringComparison.OrdinalIgnoreCase) && !string.Equals(line3.fswsmQdDQEI, "CENTER", StringComparison.OrdinalIgnoreCase))
			{
				CS_0024_003C_003E8__locals47.paChUiM4wy9(line3.Layer, a, b);
				continue;
			}
			System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
			{
				X1 = a.X,
				Y1 = a.Y,
				X2 = b.X,
				Y2 = b.Y,
				Stroke = Sbqc5AN9VVw(line3.Layer),
				StrokeThickness = NU2c5F21AEc(line3.Layer),
				StrokeDashArray = (string.Equals(line3.fswsmQdDQEI, "DASHED", StringComparison.OrdinalIgnoreCase) ? SY9cO1P1jnn : GnQcO7GMb7y),
				IsHitTestVisible = false
			};
			((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element2);
		}
		foreach (SceneLeader leader in scene.Leaders)
		{
			if (leader.gY6smd5Z7uL != null && leader.gY6smd5Z7uL.Count >= 2)
			{
				for (int num26 = 0; num26 < leader.gY6smd5Z7uL.Count - 1; num26++)
				{
					string layer = leader.Layer;
					val4 = leader.gY6smd5Z7uL[num26];
					double x2 = val4.X;
					val4 = leader.gY6smd5Z7uL[num26];
					Point a2 = func(x2, val4.Y);
					val4 = leader.gY6smd5Z7uL[num26 + 1];
					double x3 = val4.X;
					val4 = leader.gY6smd5Z7uL[num26 + 1];
					CS_0024_003C_003E8__locals47.paChUiM4wy9(layer, a2, func(x3, val4.Y));
				}
			}
		}
		double num27 = Math.Max(1.8, Math.Min(6.0, 20.0 * CS_0024_003C_003E8__locals47.PtNhUlcseAq));
		double double_ = Math.Max(4.0, Math.Min(12.5, 42.0 * CS_0024_003C_003E8__locals47.PtNhUlcseAq));
		foreach (SceneDimension dim in scene.Dims)
		{
			if (string.Equals(dim.Orientation, "A", StringComparison.OrdinalIgnoreCase))
			{
				double num28 = dim.X2 - dim.X1;
				double num29 = dim.Y2 - dim.Y1;
				double num30 = Math.Sqrt(num28 * num28 + num29 * num29);
				if (!(num30 < 0.001))
				{
					double num31 = (0.0 - num29) / num30;
					double num32 = num28 / num30;
					double num33 = dim.X1 + num31 * dim.N0AsmoeEyRh;
					double num34 = dim.Y1 + num32 * dim.N0AsmoeEyRh;
					double num35 = dim.X2 + num31 * dim.N0AsmoeEyRh;
					double num36 = dim.Y2 + num32 * dim.N0AsmoeEyRh;
					Point a3 = func(dim.X1, dim.Y1);
					Point a4 = func(dim.X2, dim.Y2);
					Point val9 = func(num33, num34);
					Point b2 = func(num35, num36);
					CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", a3, val9);
					CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", a4, b2);
					CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", val9, b2);
					CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", new Point(val9.X - num27, val9.Y + num27), new Point(val9.X + num27, val9.Y - num27));
					CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", new Point(b2.X - num27, b2.Y + num27), new Point(b2.X + num27, b2.Y - num27));
					string string_ = ((!string.IsNullOrWhiteSpace(dim.Text)) ? dim.Text : Math.Round(num30 * dim.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture));
					double num37 = Math.Atan2(num29, num28) * 180.0 / Math.PI;
					if (!(num37 <= 90.0))
					{
						num37 -= 180.0;
					}
					if (!(num37 >= -90.0))
					{
						num37 += 180.0;
					}
					Point point_ = func(0.5 * (num33 + num35) + num31 * 32.0, 0.5 * (num34 + num36) + num32 * 32.0);
					YPZc5kNUfBl(string_, point_, double_, z1NcOXPmmMx, "CENTER", 0.0 - num37);
				}
			}
			else if (string.Equals(dim.Orientation, "V", StringComparison.OrdinalIgnoreCase))
			{
				Point a5 = func(dim.X1, dim.Y1);
				Point a6 = func(dim.X2, dim.Y2);
				Point val10 = func(dim.N0AsmoeEyRh, dim.Y1);
				Point b3 = func(dim.N0AsmoeEyRh, dim.Y2);
				CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", a5, val10);
				CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", a6, b3);
				CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", val10, b3);
				CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", new Point(val10.X - num27, val10.Y + num27), new Point(val10.X + num27, val10.Y - num27));
				CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", new Point(b3.X - num27, b3.Y + num27), new Point(b3.X + num27, b3.Y - num27));
				Point point_2 = func(dim.N0AsmoeEyRh - 34.0, (dim.Y1 + dim.Y2) * 0.5);
				YPZc5kNUfBl(dim.Text, point_2, double_, z1NcOXPmmMx, "CENTER", -90.0);
			}
			else
			{
				Point a7 = func(dim.X1, dim.Y1);
				Point a8 = func(dim.X2, dim.Y2);
				Point val11 = func(dim.X1, dim.N0AsmoeEyRh);
				Point b4 = func(dim.X2, dim.N0AsmoeEyRh);
				CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", a7, val11);
				CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", a8, b4);
				CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", val11, b4);
				CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", new Point(val11.X - num27, val11.Y + num27), new Point(val11.X + num27, val11.Y - num27));
				CS_0024_003C_003E8__locals47.paChUiM4wy9("HT_dim", new Point(b4.X - num27, b4.Y + num27), new Point(b4.X + num27, b4.Y - num27));
				Point point_3 = func((dim.X1 + dim.X2) * 0.5, dim.N0AsmoeEyRh + 32.0);
				YPZc5kNUfBl(dim.Text, point_3, double_, z1NcOXPmmMx, "CENTER", 0.0);
			}
		}
		foreach (SceneCircle circle in scene.Circles)
		{
			Point key = func(circle.CX, circle.CY);
			double value = Math.Max(1.6, circle.R * CS_0024_003C_003E8__locals47.PtNhUlcseAq);
			if (!string.IsNullOrEmpty(circle.Fill))
			{
				list.Add(new KeyValuePair<Point, double>(key, value));
				continue;
			}
			string key2 = ((!string.IsNullOrEmpty(circle.Layer)) ? circle.Layer : "HT_manh");
			if (!dictionary.TryGetValue(key2, out var value2))
			{
				value2 = (dictionary[key2] = new List<KeyValuePair<Point, double>>(32));
			}
			value2.Add(new KeyValuePair<Point, double>(key, value));
		}
		foreach (KeyValuePair<string, List<KeyValuePair<Point, Point>>> item2 in CS_0024_003C_003E8__locals47.SjrhUxlu746)
		{
			string key3 = item2.Key;
			List<KeyValuePair<Point, Point>> value3 = item2.Value;
			dictionary.TryGetValue(key3, out var value4);
			StreamGeometry streamGeometry3 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
			{
				for (int num38 = 0; num38 < value3.Count; num38++)
				{
					streamGeometryContext3.BeginFigure(value3[num38].Key, isFilled: false, isClosed: false);
					streamGeometryContext3.LineTo(value3[num38].Value, isStroked: true, isSmoothJoin: false);
				}
				if (value4 != null)
				{
					for (int num39 = 0; num39 < value4.Count; num39++)
					{
						Point key4 = value4[num39].Key;
						double value5 = value4[num39].Value;
						streamGeometryContext3.BeginFigure(new Point(key4.X - value5, key4.Y), isFilled: false, isClosed: true);
						streamGeometryContext3.ArcTo(new Point(key4.X + value5, key4.Y), new Size(value5, value5), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
						streamGeometryContext3.ArcTo(new Point(key4.X - value5, key4.Y), new Size(value5, value5), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
					}
				}
			}
			((Freezable)streamGeometry3).Freeze();
			((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Path
			{
				Data = streamGeometry3,
				Stroke = Sbqc5AN9VVw(key3),
				StrokeThickness = NU2c5F21AEc(key3),
				IsHitTestVisible = false
			});
		}
		foreach (KeyValuePair<string, List<KeyValuePair<Point, double>>> item3 in dictionary)
		{
			if (CS_0024_003C_003E8__locals47.SjrhUxlu746.ContainsKey(item3.Key))
			{
				continue;
			}
			List<KeyValuePair<Point, double>> value6 = item3.Value;
			StreamGeometry streamGeometry4 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext4 = streamGeometry4.Open())
			{
				for (int num40 = 0; num40 < value6.Count; num40++)
				{
					Point key5 = value6[num40].Key;
					double value7 = value6[num40].Value;
					streamGeometryContext4.BeginFigure(new Point(key5.X - value7, key5.Y), isFilled: false, isClosed: true);
					streamGeometryContext4.ArcTo(new Point(key5.X + value7, key5.Y), new Size(value7, value7), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
					streamGeometryContext4.ArcTo(new Point(key5.X - value7, key5.Y), new Size(value7, value7), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry4).Freeze();
			((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Path
			{
				Data = streamGeometry4,
				Stroke = Sbqc5AN9VVw(item3.Key),
				StrokeThickness = 0.85,
				IsHitTestVisible = false
			});
		}
		if (list.Count > 0)
		{
			StreamGeometry streamGeometry5 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext5 = streamGeometry5.Open())
			{
				for (int num41 = 0; num41 < list.Count; num41++)
				{
					Point key6 = list[num41].Key;
					double value8 = list[num41].Value;
					streamGeometryContext5.BeginFigure(new Point(key6.X - value8, key6.Y), isFilled: true, isClosed: true);
					streamGeometryContext5.ArcTo(new Point(key6.X + value8, key6.Y), new Size(value8, value8), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
					streamGeometryContext5.ArcTo(new Point(key6.X - value8, key6.Y), new Size(value8, value8), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry5).Freeze();
			((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Path
			{
				Data = streamGeometry5,
				Fill = IUbcOGXd9hf,
				Stroke = IUbcOGXd9hf,
				StrokeThickness = 0.5,
				IsHitTestVisible = false
			});
		}
		foreach (SceneText text2 in scene.Texts)
		{
			if (!string.IsNullOrWhiteSpace(text2.Text))
			{
				Point point_4 = func(text2.X, text2.Y);
				double double_2 = Math.Max(3.5, Math.Min(13.5, text2.Height * CS_0024_003C_003E8__locals47.PtNhUlcseAq * 1.18));
				YPZc5kNUfBl(text2.Text, point_4, double_2, Sbqc5AN9VVw(text2.Layer), text2.Align, 0.0 - text2.omusmaMeFcL);
			}
		}
		Rect val17;
		if (!string.IsNullOrEmpty(ONgc7uLyGI7) && wWPc1NyUQ3j.SelectableRebars != null)
		{
			StairRebarDefinition TZshUjpk0iR = gCyc5wSXYhq();
			if (TZshUjpk0iR != null)
			{
				ONgc7uLyGI7 = TZshUjpk0iR.RebarKey;
				Iwbc716DwMr = TZshUjpk0iR.BlockKey;
				H3bc77tXclu = TZshUjpk0iR.Mark;
				CkXcOR6xqC6 = TZshUjpk0iR.OverrideKey;
				Point point_5 = new Point(120.0, 120.0);
				bool flag = false;
				if (!TZshUjpk0iR.IsDotGroup && TZshUjpk0iR.PointsScene != null && TZshUjpk0iR.PointsScene.Count >= 2)
				{
					StreamGeometry streamGeometry6 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext6 = streamGeometry6.Open())
					{
						val4 = TZshUjpk0iR.PointsScene[0];
						double x4 = val4.X;
						val4 = TZshUjpk0iR.PointsScene[0];
						streamGeometryContext6.BeginFigure(func(x4, val4.Y), isFilled: false, isClosed: false);
						for (int num42 = 1; num42 < TZshUjpk0iR.PointsScene.Count; num42++)
						{
							val4 = TZshUjpk0iR.PointsScene[num42];
							double x5 = val4.X;
							val4 = TZshUjpk0iR.PointsScene[num42];
							streamGeometryContext6.LineTo(func(x5, val4.Y), isStroked: true, isSmoothJoin: false);
						}
					}
					((Freezable)streamGeometry6).Freeze();
					((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Path
					{
						Data = streamGeometry6,
						Stroke = bfEcOSsRrcN,
						StrokeThickness = 8.0,
						StrokeStartLineCap = PenLineCap.Round,
						StrokeEndLineCap = PenLineCap.Round,
						StrokeLineJoin = PenLineJoin.Round,
						IsHitTestVisible = false
					});
					((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Path
					{
						Data = streamGeometry6,
						Stroke = FtwcOWYSnvH,
						StrokeThickness = 3.2,
						StrokeStartLineCap = PenLineCap.Round,
						StrokeEndLineCap = PenLineCap.Round,
						StrokeLineJoin = PenLineJoin.Round,
						IsHitTestVisible = false
					});
					int num43 = TZshUjpk0iR.PointsScene.Count / 2;
					val4 = TZshUjpk0iR.PointsScene[Math.Max(0, num43 - 1)];
					double x6 = val4.X;
					val4 = TZshUjpk0iR.PointsScene[Math.Max(0, num43 - 1)];
					Point val12 = func(x6, val4.Y);
					val4 = TZshUjpk0iR.PointsScene[num43];
					double x7 = val4.X;
					val4 = TZshUjpk0iR.PointsScene[num43];
					Point val13 = func(x7, val4.Y);
					point_5 = new Point(0.5 * (val12.X + val13.X), Math.Min(val12.Y, val13.Y) - 18.0);
					flag = true;
					double double_3 = Math.Max(8.5, Math.Min(11.5, 38.0 * CS_0024_003C_003E8__locals47.PtNhUlcseAq));
					for (int num44 = 0; num44 < TZshUjpk0iR.PointsScene.Count; num44++)
					{
						val4 = TZshUjpk0iR.PointsScene[num44];
						double x8 = val4.X;
						val4 = TZshUjpk0iR.PointsScene[num44];
						Point val14 = func(x8, val4.Y);
						System.Windows.Shapes.Ellipse element3 = new System.Windows.Shapes.Ellipse
						{
							Width = 6.4,
							Height = 6.4,
							Fill = D8ucO5WCiZy,
							Stroke = FtwcOWYSnvH,
							StrokeThickness = 1.7,
							IsHitTestVisible = false
						};
						Canvas.SetLeft(element3, val14.X - 3.2);
						Canvas.SetTop(element3, val14.Y - 3.2);
						((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element3);
						if (num44 + 1 >= TZshUjpk0iR.PointsScene.Count || TZshUjpk0iR.SegmentLengthsMm == null || num44 >= TZshUjpk0iR.SegmentLengthsMm.Count)
						{
							continue;
						}
						val4 = TZshUjpk0iR.PointsScene[num44 + 1];
						double x9 = val4.X;
						val4 = TZshUjpk0iR.PointsScene[num44 + 1];
						Point val15 = func(x9, val4.Y);
						double num45 = val15.X - val14.X;
						double num46 = val15.Y - val14.Y;
						double num47 = Math.Sqrt(num45 * num45 + num46 * num46);
						if (!(num47 < 18.0))
						{
							double num48 = num46 / num47;
							double num49 = (0.0 - num45) / num47;
							if (!(num49 <= 0.0))
							{
								num48 = 0.0 - num48;
								num49 = 0.0 - num49;
							}
							Point point_6 = new Point(0.5 * (val14.X + val15.X) + num48 * 10.5, 0.5 * (val14.Y + val15.Y) + num49 * 10.5);
							double num50 = Math.Atan2(num46, num45) * 180.0 / Math.PI;
							if (num50 > 90.0)
							{
								num50 -= 180.0;
							}
							if (num50 < -90.0)
							{
								num50 += 180.0;
							}
							string string_2 = $"{TZshUjpk0iR.SegmentLengthsMm[num44]:0}";
							YPZc5kNUfBl(string_2, point_6, double_3, sZKcO8AIv2y, "CENTER", num50);
						}
					}
				}
				else if (TZshUjpk0iR.IsDotGroup)
				{
					double num51 = Math.Max(3.2, 16.0 * CS_0024_003C_003E8__locals47.PtNhUlcseAq + 1.6);
					double num52 = num51 + 3.2;
					if (TZshUjpk0iR.DotCentersScene != null && TZshUjpk0iR.DotCentersScene.Count > 0)
					{
						double num53 = 0.0;
						double num54 = double.MaxValue;
						for (int num55 = 0; num55 < TZshUjpk0iR.DotCentersScene.Count; num55++)
						{
							val4 = TZshUjpk0iR.DotCentersScene[num55];
							double x10 = val4.X;
							val4 = TZshUjpk0iR.DotCentersScene[num55];
							Point val16 = func(x10, val4.Y);
							num53 += val16.X;
							if (!(val16.Y >= num54))
							{
								num54 = val16.Y;
							}
							System.Windows.Shapes.Ellipse element4 = new System.Windows.Shapes.Ellipse
							{
								Width = num52 * 2.0,
								Height = num52 * 2.0,
								Fill = bfEcOSsRrcN,
								IsHitTestVisible = false
							};
							Canvas.SetLeft(element4, val16.X - num52);
							Canvas.SetTop(element4, val16.Y - num52);
							((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element4);
							System.Windows.Shapes.Ellipse element5 = new System.Windows.Shapes.Ellipse
							{
								Width = num51 * 2.0,
								Height = num51 * 2.0,
								Fill = FtwcOWYSnvH,
								Stroke = D8ucO5WCiZy,
								StrokeThickness = 1.1,
								IsHitTestVisible = false
							};
							Canvas.SetLeft(element5, val16.X - num51);
							Canvas.SetTop(element5, val16.Y - num51);
							((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element5);
						}
						point_5 = new Point(num53 / (double)TZshUjpk0iR.DotCentersScene.Count, num54 - 16.0);
						flag = true;
					}
				}
				if (flag && !string.IsNullOrEmpty(TZshUjpk0iR.LayerSide))
				{
					string string_3 = $"ĐANG CHỌN #{TZshUjpk0iR.Mark} ({TZshUjpk0iR.SpecText}) | {SPdc57o5fw6(TZshUjpk0iR)}";
					seRc5guF6uX(point_5, string_3, FtwcOWYSnvH, FtwcOWYSnvH, NETcOubHNY0, TZshUjpk0iR.LayerSide != "BOT");
				}
				if (wWPc1NyUQ3j.TagHandles != null)
				{
					bool flag2 = TZshUjpk0iR.IsDotGroup && !string.IsNullOrEmpty(TZshUjpk0iR.Role) && wWPc1NyUQ3j.TagHandles.Any((RebarTagPlacement th) => th != null && string.Equals(th.BlockKey, TZshUjpk0iR.BlockKey, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(th.TagKey) && th.TagKey.IndexOf(TZshUjpk0iR.Role, StringComparison.OrdinalIgnoreCase) >= 0);
					foreach (RebarTagPlacement tagHandle in wWPc1NyUQ3j.TagHandles)
					{
						if (tagHandle == null || !string.Equals(tagHandle.BlockKey, TZshUjpk0iR.BlockKey, StringComparison.OrdinalIgnoreCase))
						{
							continue;
						}
						if (flag2)
						{
							if (string.IsNullOrEmpty(tagHandle.TagKey) || tagHandle.TagKey.IndexOf(TZshUjpk0iR.Role, StringComparison.OrdinalIgnoreCase) < 0)
							{
								continue;
							}
						}
						else if (tagHandle.Mark != TZshUjpk0iR.Mark)
						{
							continue;
						}
						val17 = tagHandle.HitBoundsMm;
						if (!val17.IsEmpty)
						{
							val17 = tagHandle.HitBoundsMm;
							double arg3 = val17.Left - 3.5;
							val17 = tagHandle.HitBoundsMm;
							Point val18 = func(arg3, val17.Bottom + 3.5);
							val17 = tagHandle.HitBoundsMm;
							double arg4 = val17.Right + 3.5;
							val17 = tagHandle.HitBoundsMm;
							Point val19 = func(arg4, val17.Top - 3.5);
							System.Windows.Shapes.Rectangle element6 = new System.Windows.Shapes.Rectangle
							{
								Width = Math.Max(8.0, val19.X - val18.X),
								Height = Math.Max(8.0, val19.Y - val18.Y),
								Stroke = FtwcOWYSnvH,
								StrokeThickness = 1.4,
								StrokeDashArray = SY9cO1P1jnn,
								RadiusX = 3.0,
								RadiusY = 3.0,
								Fill = Brushes.Transparent,
								IsHitTestVisible = false
							};
							Canvas.SetLeft(element6, val18.X);
							Canvas.SetTop(element6, val18.Y);
							((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element6);
						}
						if (tagHandle.PickPointsScene != null)
						{
							for (int num56 = 0; num56 < tagHandle.PickPointsScene.Count; num56++)
							{
								val4 = tagHandle.PickPointsScene[num56];
								double x11 = val4.X;
								val4 = tagHandle.PickPointsScene[num56];
								Point val20 = func(x11, val4.Y);
								System.Windows.Shapes.Ellipse element7 = new System.Windows.Shapes.Ellipse
								{
									Width = 13.0,
									Height = 13.0,
									Stroke = z1NcOXPmmMx,
									StrokeThickness = 1.4,
									Fill = Ex1c5SbbvNC(65, 245, 200, 75),
									IsHitTestVisible = false
								};
								Canvas.SetLeft(element7, val20.X - 6.5);
								Canvas.SetTop(element7, val20.Y - 6.5);
								((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element7);
								System.Windows.Shapes.Ellipse element8 = new System.Windows.Shapes.Ellipse
								{
									Width = 7.0,
									Height = 7.0,
									Fill = z1NcOXPmmMx,
									Stroke = D8ucO5WCiZy,
									StrokeThickness = 1.2,
									IsHitTestVisible = false
								};
								Canvas.SetLeft(element8, val20.X - 3.5);
								Canvas.SetTop(element8, val20.Y - 3.5);
								((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element8);
							}
						}
					}
				}
				Brush brush = Ex1c5SbbvNC(95, 0, 229, byte.MaxValue);
				List<StairRebarDefinition> list4 = PTGc5q4i9Hj(TZshUjpk0iR);
				HashSet<int> hashSet = new HashSet<int> { TZshUjpk0iR.Mark };
				HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				if (!string.IsNullOrEmpty(TZshUjpk0iR.BlockKey) && TZshUjpk0iR.BlockKey.StartsWith("MC_", StringComparison.OrdinalIgnoreCase))
				{
					hashSet2.Add("CUT_" + TZshUjpk0iR.BlockKey.Substring(3));
				}
				for (int num57 = 0; num57 < list4.Count; num57++)
				{
					StairRebarDefinition IdihUcYfCsN = list4[num57];
					if (IdihUcYfCsN == null)
					{
						continue;
					}
					hashSet.Add(IdihUcYfCsN.Mark);
					if (!string.IsNullOrEmpty(IdihUcYfCsN.BlockKey) && IdihUcYfCsN.BlockKey.StartsWith("MC_", StringComparison.OrdinalIgnoreCase))
					{
						hashSet2.Add("CUT_" + IdihUcYfCsN.BlockKey.Substring(3));
					}
					Point point_7 = new Point(120.0, 120.0);
					bool flag3 = false;
					if (IdihUcYfCsN.IsDotGroup || IdihUcYfCsN.PointsScene == null || IdihUcYfCsN.PointsScene.Count < 2)
					{
						if (IdihUcYfCsN.IsDotGroup && IdihUcYfCsN.DotCentersScene != null && IdihUcYfCsN.DotCentersScene.Count > 0)
						{
							double num58 = Math.Max(3.2, 16.0 * CS_0024_003C_003E8__locals47.PtNhUlcseAq + 1.6);
							double num59 = num58 + 3.2;
							double num60 = 0.0;
							double num61 = double.MaxValue;
							for (int num62 = 0; num62 < IdihUcYfCsN.DotCentersScene.Count; num62++)
							{
								val4 = IdihUcYfCsN.DotCentersScene[num62];
								double x12 = val4.X;
								val4 = IdihUcYfCsN.DotCentersScene[num62];
								Point val21 = func(x12, val4.Y);
								num60 += val21.X;
								if (!(val21.Y >= num61))
								{
									num61 = val21.Y;
								}
								System.Windows.Shapes.Ellipse element9 = new System.Windows.Shapes.Ellipse
								{
									Width = num59 * 2.0,
									Height = num59 * 2.0,
									Fill = brush,
									IsHitTestVisible = false
								};
								Canvas.SetLeft(element9, val21.X - num59);
								Canvas.SetTop(element9, val21.Y - num59);
								((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element9);
								System.Windows.Shapes.Ellipse element10 = new System.Windows.Shapes.Ellipse
								{
									Width = num58 * 2.0,
									Height = num58 * 2.0,
									Fill = sZKcO8AIv2y,
									Stroke = D8ucO5WCiZy,
									StrokeThickness = 1.1,
									IsHitTestVisible = false
								};
								Canvas.SetLeft(element10, val21.X - num58);
								Canvas.SetTop(element10, val21.Y - num58);
								((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element10);
							}
							point_7 = new Point(num60 / (double)IdihUcYfCsN.DotCentersScene.Count, num61 - 16.0);
							flag3 = true;
						}
					}
					else
					{
						StreamGeometry streamGeometry7 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext7 = streamGeometry7.Open())
						{
							val4 = IdihUcYfCsN.PointsScene[0];
							double x13 = val4.X;
							val4 = IdihUcYfCsN.PointsScene[0];
							streamGeometryContext7.BeginFigure(func(x13, val4.Y), isFilled: false, isClosed: false);
							for (int num63 = 1; num63 < IdihUcYfCsN.PointsScene.Count; num63++)
							{
								val4 = IdihUcYfCsN.PointsScene[num63];
								double x14 = val4.X;
								val4 = IdihUcYfCsN.PointsScene[num63];
								streamGeometryContext7.LineTo(func(x14, val4.Y), isStroked: true, isSmoothJoin: false);
							}
						}
						((Freezable)streamGeometry7).Freeze();
						((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Path
						{
							Data = streamGeometry7,
							Stroke = brush,
							StrokeThickness = 8.0,
							StrokeStartLineCap = PenLineCap.Round,
							StrokeEndLineCap = PenLineCap.Round,
							StrokeLineJoin = PenLineJoin.Round,
							IsHitTestVisible = false
						});
						((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Path
						{
							Data = streamGeometry7,
							Stroke = sZKcO8AIv2y,
							StrokeThickness = 3.0,
							StrokeStartLineCap = PenLineCap.Round,
							StrokeEndLineCap = PenLineCap.Round,
							StrokeLineJoin = PenLineJoin.Round,
							IsHitTestVisible = false
						});
						int num64 = IdihUcYfCsN.PointsScene.Count / 2;
						val4 = IdihUcYfCsN.PointsScene[Math.Max(0, num64 - 1)];
						double x15 = val4.X;
						val4 = IdihUcYfCsN.PointsScene[Math.Max(0, num64 - 1)];
						Point val22 = func(x15, val4.Y);
						val4 = IdihUcYfCsN.PointsScene[num64];
						double x16 = val4.X;
						val4 = IdihUcYfCsN.PointsScene[num64];
						Point val23 = func(x16, val4.Y);
						point_7 = new Point(0.5 * (val22.X + val23.X), Math.Min(val22.Y, val23.Y) - 18.0);
						flag3 = true;
					}
					if (flag3)
					{
						bool num65 = !string.IsNullOrEmpty(TZshUjpk0iR.LayerSide) && string.Equals(TZshUjpk0iR.LayerSide, IdihUcYfCsN.LayerSide, StringComparison.OrdinalIgnoreCase);
						bool flag4 = !string.IsNullOrEmpty(TZshUjpk0iR.SubLayerOrder) && string.Equals(TZshUjpk0iR.SubLayerOrder, IdihUcYfCsN.SubLayerOrder, StringComparison.OrdinalIgnoreCase);
						bool flag5 = string.Equals(TZshUjpk0iR.SpecText, IdihUcYfCsN.SpecText, StringComparison.OrdinalIgnoreCase);
						string value9 = ((num65 & flag4) ? "✓ ĐÚNG " : string.Empty);
						string string_4 = $"ĐỒNG BỘ VỚI #{TZshUjpk0iR.Mark} ({rPic51ZeFat(TZshUjpk0iR.BlockKey)}) | {value9}{SPdc57o5fw6(IdihUcYfCsN)} | {IdihUcYfCsN.SpecText}{(flag5 ? " ✓" : " ⚠")}";
						seRc5guF6uX(point_7, string_4, sZKcO8AIv2y, sZKcO8AIv2y, NETcOubHNY0, IdihUcYfCsN.LayerSide != "BOT");
					}
					if (wWPc1NyUQ3j.TagHandles == null)
					{
						continue;
					}
					bool flag6 = IdihUcYfCsN.IsDotGroup && !string.IsNullOrEmpty(IdihUcYfCsN.Role) && wWPc1NyUQ3j.TagHandles.Any((RebarTagPlacement th) => th != null && string.Equals(th.BlockKey, IdihUcYfCsN.BlockKey, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(th.TagKey) && th.TagKey.IndexOf(IdihUcYfCsN.Role, StringComparison.OrdinalIgnoreCase) >= 0);
					foreach (RebarTagPlacement tagHandle2 in wWPc1NyUQ3j.TagHandles)
					{
						if (tagHandle2 == null || !string.Equals(tagHandle2.BlockKey, IdihUcYfCsN.BlockKey, StringComparison.OrdinalIgnoreCase))
						{
							continue;
						}
						if (flag6)
						{
							if (string.IsNullOrEmpty(tagHandle2.TagKey) || tagHandle2.TagKey.IndexOf(IdihUcYfCsN.Role, StringComparison.OrdinalIgnoreCase) < 0)
							{
								continue;
							}
						}
						else if (tagHandle2.Mark != IdihUcYfCsN.Mark)
						{
							continue;
						}
						val17 = tagHandle2.HitBoundsMm;
						if (!val17.IsEmpty)
						{
							val17 = tagHandle2.HitBoundsMm;
							double arg5 = val17.Left - 3.5;
							val17 = tagHandle2.HitBoundsMm;
							Point val24 = func(arg5, val17.Bottom + 3.5);
							val17 = tagHandle2.HitBoundsMm;
							double arg6 = val17.Right + 3.5;
							val17 = tagHandle2.HitBoundsMm;
							Point val25 = func(arg6, val17.Top - 3.5);
							System.Windows.Shapes.Rectangle element11 = new System.Windows.Shapes.Rectangle
							{
								Width = Math.Max(8.0, val25.X - val24.X),
								Height = Math.Max(8.0, val25.Y - val24.Y),
								Stroke = sZKcO8AIv2y,
								StrokeThickness = 1.4,
								StrokeDashArray = SY9cO1P1jnn,
								RadiusX = 3.0,
								RadiusY = 3.0,
								Fill = Brushes.Transparent,
								IsHitTestVisible = false
							};
							Canvas.SetLeft(element11, val24.X);
							Canvas.SetTop(element11, val24.Y);
							((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element11);
						}
					}
				}
				if (wWPc1NyUQ3j.ScheduleRowBoundsByMark != null && wWPc1NyUQ3j.ScheduleRowBoundsByMark.Count > 0)
				{
					Brush fill = Ex1c5SbbvNC(36, 0, 229, byte.MaxValue);
					foreach (int item4 in hashSet)
					{
						if (wWPc1NyUQ3j.ScheduleRowBoundsByMark.TryGetValue(item4, out var value10) && !value10.IsEmpty)
						{
							Point val26 = func(value10.Left, value10.Bottom);
							Point val27 = func(value10.Right, value10.Top);
							System.Windows.Shapes.Rectangle element12 = new System.Windows.Shapes.Rectangle
							{
								Width = Math.Max(10.0, val27.X - val26.X),
								Height = Math.Max(6.0, val27.Y - val26.Y),
								Stroke = ((item4 != TZshUjpk0iR.Mark) ? sZKcO8AIv2y : FtwcOWYSnvH),
								StrokeThickness = 1.6,
								Fill = fill,
								IsHitTestVisible = false
							};
							Canvas.SetLeft(element12, val26.X);
							Canvas.SetTop(element12, val26.Y);
							((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element12);
						}
					}
				}
				if (wWPc1NyUQ3j.PlanElementHandles != null && hashSet2.Count > 0)
				{
					foreach (PlanElementHandle planElementHandle in wWPc1NyUQ3j.PlanElementHandles)
					{
						if (planElementHandle != null && !string.IsNullOrEmpty(planElementHandle.ElementKey) && hashSet2.Contains(planElementHandle.ElementKey))
						{
							val4 = planElementHandle.SegStartScene;
							double x17 = val4.X;
							val4 = planElementHandle.SegStartScene;
							Point val28 = func(x17, val4.Y);
							val4 = planElementHandle.SegEndScene;
							double x18 = val4.X;
							val4 = planElementHandle.SegEndScene;
							Point val29 = func(x18, val4.Y);
							((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
							{
								X1 = val28.X,
								Y1 = val28.Y,
								X2 = val29.X,
								Y2 = val29.Y,
								Stroke = sZKcO8AIv2y,
								StrokeThickness = 2.4,
								StrokeDashArray = SY9cO1P1jnn,
								IsHitTestVisible = false
							});
						}
					}
				}
				Border element13 = hAKc5KR6DTp(TZshUjpk0iR);
				Canvas.SetLeft(element13, 12.0);
				Canvas.SetTop(element13, 10.0);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element13);
			}
		}
		if (wWPc1NyUQ3j.BlockHandles != null && !string.IsNullOrEmpty(aO7c1PTBeQu))
		{
			foreach (DrawingBlockFrame blockHandle in wWPc1NyUQ3j.BlockHandles)
			{
				if (string.Equals(blockHandle.BlockKey, aO7c1PTBeQu, StringComparison.OrdinalIgnoreCase))
				{
					val17 = blockHandle.BoundsMm;
					double left = val17.Left;
					val17 = blockHandle.BoundsMm;
					Point val30 = func(left, val17.Bottom);
					val17 = blockHandle.BoundsMm;
					double right = val17.Right;
					val17 = blockHandle.BoundsMm;
					Point val31 = func(right, val17.Top);
					double width = Math.Max(8.0, val31.X - val30.X);
					double height = Math.Max(8.0, val31.Y - val30.Y);
					System.Windows.Shapes.Rectangle element14 = new System.Windows.Shapes.Rectangle
					{
						Width = width,
						Height = height,
						Stroke = aI6cOyPfPyi,
						StrokeThickness = 0.7,
						StrokeDashArray = Tb7cOO8P9Hi,
						Fill = Brushes.Transparent,
						IsHitTestVisible = false
					};
					Canvas.SetLeft(element14, val30.X);
					Canvas.SetTop(element14, val30.Y);
					((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element14);
				}
			}
		}
		if (r3Hc1uYw5MB)
		{
			if (iWHc11tapiB != null || rDmc1qqef8o == null)
			{
				if (iWHc11tapiB != null)
				{
					Point val32 = func(qKGc172xK2d.X, qKGc172xK2d.Y);
					Point val33 = func(qKGc172xK2d.X, XE8c1OOWYZT.Y);
					Point val34 = func(XE8c1OOWYZT.X, XE8c1OOWYZT.Y);
					((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
					{
						X1 = val32.X,
						Y1 = val32.Y,
						X2 = val33.X,
						Y2 = val33.Y,
						Stroke = T0BcOwZJLay,
						StrokeThickness = 1.1,
						StrokeDashArray = SY9cO1P1jnn,
						IsHitTestVisible = false
					});
					((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
					{
						X1 = val33.X,
						Y1 = val33.Y,
						X2 = val34.X,
						Y2 = val34.Y,
						Stroke = T0BcOwZJLay,
						StrokeThickness = 1.1,
						StrokeDashArray = SY9cO1P1jnn,
						IsHitTestVisible = false
					});
					YPZc5kNUfBl($"{iWHc11tapiB.SpecText} (#{iWHc11tapiB.Mark})", new Point(val34.X, val34.Y - 10.0), 11.0, T0BcOwZJLay, "CENTER", 0.0);
				}
			}
			else
			{
				Point val35 = func(SQkc1gGaxOH.X, SQkc1gGaxOH.Y);
				System.Windows.Shapes.Ellipse element15 = new System.Windows.Shapes.Ellipse
				{
					Width = 14.0,
					Height = 14.0,
					Stroke = T0BcOwZJLay,
					StrokeThickness = 2.0,
					Fill = Ex1c5SbbvNC(55, 80, 225, 120),
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element15, val35.X - 7.0);
				Canvas.SetTop(element15, val35.Y - 7.0);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element15);
				string value11 = ((!rDmc1qqef8o.IsDot) ? "Thanh thép" : "Chấm thép");
				YPZc5kNUfBl($"{value11} #{rDmc1qqef8o.Mark} ({rDmc1qqef8o.SpecText})", new Point(val35.X + 12.0, val35.Y - 12.0), 10.5, T0BcOwZJLay, "LEFT", 0.0);
			}
		}
		Vector val38;
		if (qdic7N425Zq && tKYc7Zg7dwJ.HasValue)
		{
			Point value12 = tKYc7Zg7dwJ.Value;
			Point point_8 = func(value12.X, value12.Y);
			if (!string.IsNullOrEmpty(JUbc7Pt6eOk))
			{
				oDvc5on0uYw(point_8, JUbc7Pt6eOk);
			}
			if (tnuc7cHafJ2 >= 1)
			{
				Point val36 = func(oRYc7TSh3PN.X, oRYc7TSh3PN.Y);
				System.Windows.Shapes.Ellipse element16 = new System.Windows.Shapes.Ellipse
				{
					Width = 7.0,
					Height = 7.0,
					Fill = z1NcOXPmmMx,
					Stroke = D8ucO5WCiZy,
					StrokeThickness = 1.1,
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element16, val36.X - 3.5);
				Canvas.SetTop(element16, val36.Y - 3.5);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element16);
				if (tnuc7cHafJ2 != 1)
				{
					if (tnuc7cHafJ2 == 2)
					{
						Point val37 = func(Ud2c73IqvRf.X, Ud2c73IqvRf.Y);
						System.Windows.Shapes.Ellipse element17 = new System.Windows.Shapes.Ellipse
						{
							Width = 7.0,
							Height = 7.0,
							Fill = z1NcOXPmmMx,
							Stroke = D8ucO5WCiZy,
							StrokeThickness = 1.1,
							IsHitTestVisible = false
						};
						Canvas.SetLeft(element17, val37.X - 3.5);
						Canvas.SetTop(element17, val37.Y - 3.5);
						((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element17);
						N1Tc5uZN40J(oRYc7TSh3PN, Ud2c73IqvRf, value12, Math.Max(0.1, VVpc7DqOjb2), ((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)4), func);
					}
				}
				else
				{
					((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
					{
						X1 = val36.X,
						Y1 = val36.Y,
						X2 = point_8.X,
						Y2 = point_8.Y,
						Stroke = z1NcOXPmmMx,
						StrokeThickness = 1.3,
						StrokeDashArray = SY9cO1P1jnn,
						IsHitTestVisible = false
					});
					double num66 = Math.Max(0.1, VVpc7DqOjb2);
					val38 = value12 - oRYc7TSh3PN;
					double value13 = val38.Length / num66;
					YPZc5kNUfBl($"L = {value13:0} mm", new Point(point_8.X + 14.0, point_8.Y - 12.0), 10.5, z1NcOXPmmMx, "LEFT", 0.0);
				}
			}
		}
		if (yjKc7G6t7oW)
		{
			if (pv7c7hnpAyB != null)
			{
				val17 = pv7c7hnpAyB.HitBoundsMm;
				if (!val17.IsEmpty)
				{
					val17 = pv7c7hnpAyB.HitBoundsMm;
					double arg7 = val17.Left - 5.0;
					val17 = pv7c7hnpAyB.HitBoundsMm;
					Point val39 = func(arg7, val17.Bottom + 5.0);
					val17 = pv7c7hnpAyB.HitBoundsMm;
					double arg8 = val17.Right + 5.0;
					val17 = pv7c7hnpAyB.HitBoundsMm;
					Point val40 = func(arg8, val17.Top - 5.0);
					System.Windows.Shapes.Rectangle element18 = new System.Windows.Shapes.Rectangle
					{
						Width = Math.Max(10.0, val40.X - val39.X),
						Height = Math.Max(10.0, val40.Y - val39.Y),
						Stroke = IUbcOGXd9hf,
						StrokeThickness = 1.8,
						StrokeDashArray = SY9cO1P1jnn,
						Fill = Ex1c5SbbvNC(45, byte.MaxValue, 85, 85),
						RadiusX = 3.0,
						RadiusY = 3.0,
						IsHitTestVisible = false
					};
					Canvas.SetLeft(element18, val39.X);
					Canvas.SetTop(element18, val39.Y);
					((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element18);
					YPZc5kNUfBl($"Click để xóa Tag #{pv7c7hnpAyB.Mark}", new Point(val39.X, val39.Y - 12.0), 10.2, IUbcOGXd9hf, "LEFT", 0.0);
					goto IL_0c2a;
				}
			}
			if (bfOc7wgHD5u != null)
			{
				val4 = bfOc7wgHD5u.DimLineStartScene;
				double x19 = val4.X;
				val4 = bfOc7wgHD5u.DimLineStartScene;
				Point val41 = func(x19, val4.Y);
				val4 = bfOc7wgHD5u.DimLineEndScene;
				double x20 = val4.X;
				val4 = bfOc7wgHD5u.DimLineEndScene;
				Point val42 = func(x20, val4.Y);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = val41.X,
					Y1 = val41.Y,
					X2 = val42.X,
					Y2 = val42.Y,
					Stroke = IUbcOGXd9hf,
					StrokeThickness = 3.2,
					IsHitTestVisible = false
				});
				YPZc5kNUfBl(point_21: new Point(0.5 * (val41.X + val42.X), 0.5 * (val41.Y + val42.Y) - 14.0), string_30: "Click để xóa Dim '" + bfOc7wgHD5u.DisplayText + "'", double_19: 10.2, brush_17: IUbcOGXd9hf, string_31: "CENTER", double_20: 0.0);
			}
		}
		goto IL_0c2a;
		IL_0c2a:
		if (qsKc1a8RrQI && oM5c14cS0XH.HasValue)
		{
			Point value14 = oM5c14cS0XH.Value;
			Point val43 = func(value14.X * num2, value14.Y * num2);
			if (g97c1KMoleq)
			{
				Point lXPc1Edue0n = LXPc1Edue0n;
				Point val44 = func(lXPc1Edue0n.X * num2, lXPc1Edue0n.Y * num2);
				double num67 = Math.Min(val44.X, val43.X);
				double num68 = Math.Min(val44.Y, val43.Y);
				double num69 = Math.Max(2.0, Math.Abs(val43.X - val44.X));
				double num70 = Math.Max(2.0, Math.Abs(val43.Y - val44.Y));
				System.Windows.Shapes.Rectangle element19 = new System.Windows.Shapes.Rectangle
				{
					Width = num69,
					Height = num70,
					Stroke = PS8cOfUIWVu,
					StrokeThickness = 1.4,
					StrokeDashArray = SY9cO1P1jnn,
					Fill = MGocOI59dNP,
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element19, num67);
				Canvas.SetTop(element19, num68);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element19);
				double value15 = Math.Abs(value14.X - lXPc1Edue0n.X);
				double value16 = Math.Abs(value14.Y - lXPc1Edue0n.Y);
				YPZc5kNUfBl($"{value15:0} × {value16:0} mm", new Point(num67 + num69 * 0.5, num68 + num70 * 0.5), 11.5, T0BcOwZJLay, "CENTER", 0.0);
			}
			if (!string.IsNullOrEmpty(R0Wc1o2j0T1))
			{
				System.Windows.Shapes.Rectangle element20 = new System.Windows.Shapes.Rectangle
				{
					Width = 8.0,
					Height = 8.0,
					Stroke = T0BcOwZJLay,
					StrokeThickness = 1.4,
					Fill = Brushes.Transparent,
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element20, val43.X - 4.0);
				Canvas.SetTop(element20, val43.Y - 4.0);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element20);
				YPZc5kNUfBl(R0Wc1o2j0T1, new Point(val43.X + 14.0, val43.Y - 10.0), 9.5, T0BcOwZJLay, "LEFT", 0.0);
			}
		}
		if (!iBUc7XKljYa)
		{
			goto IL_0c4d;
		}
		if (NhWc7WK3nM9.Count > 0)
		{
			foreach (KeyValuePair<Point, Point> item5 in NhWc7WK3nM9)
			{
				val4 = item5.Key;
				double x21 = val4.X;
				val4 = item5.Key;
				Point val45 = func(x21, val4.Y);
				val4 = item5.Value;
				double x22 = val4.X;
				val4 = item5.Value;
				Point val46 = func(x22, val4.Y);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = val45.X,
					Y1 = val45.Y,
					X2 = val46.X,
					Y2 = val46.Y,
					Stroke = TVEcOQjkjFg,
					StrokeThickness = 0.95,
					StrokeDashArray = SY9cO1P1jnn,
					IsHitTestVisible = false
				});
			}
		}
		if (DnGc75WRGXg.HasValue)
		{
			val4 = DnGc75WRGXg.Value.Key;
			double x23 = val4.X;
			val4 = DnGc75WRGXg.Value.Key;
			Point val47 = func(x23, val4.Y);
			val4 = DnGc75WRGXg.Value.Value;
			double x24 = val4.X;
			val4 = DnGc75WRGXg.Value.Value;
			Point val48 = func(x24, val4.Y);
			((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = val47.X,
				Y1 = val47.Y,
				X2 = val48.X,
				Y2 = val48.Y,
				Stroke = z1NcOXPmmMx,
				StrokeThickness = 3.2,
				IsHitTestVisible = false
			});
		}
		List<Point> list5 = new List<Point>(oZyc70VP3cW);
		if (PiXc7fuBIBR.HasValue)
		{
			if (list5.Count != 0)
			{
				val38 = list5[list5.Count - 1] - PiXc7fuBIBR.Value;
				if (!(val38.Length > 15.0))
				{
					goto IL_34e6;
				}
			}
			list5.Add(PiXc7fuBIBR.Value);
		}
		goto IL_34e6;
		IL_0c4d:
		PlanElementHandle planElementHandle2 = jHNc5coqhJR();
		if (planElementHandle2 != null && planElementHandle2.IsStructuralMember)
		{
			if (planElementHandle2.OutlinePointsScene != null && planElementHandle2.OutlinePointsScene.Count >= 3)
			{
				StreamGeometry streamGeometry8 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext8 = streamGeometry8.Open())
				{
					val4 = planElementHandle2.OutlinePointsScene[0];
					double x25 = val4.X;
					val4 = planElementHandle2.OutlinePointsScene[0];
					streamGeometryContext8.BeginFigure(func(x25, val4.Y), isFilled: false, isClosed: true);
					for (int num71 = 1; num71 < planElementHandle2.OutlinePointsScene.Count; num71++)
					{
						val4 = planElementHandle2.OutlinePointsScene[num71];
						double x26 = val4.X;
						val4 = planElementHandle2.OutlinePointsScene[num71];
						streamGeometryContext8.LineTo(func(x26, val4.Y), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry8).Freeze();
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Path
				{
					Data = streamGeometry8,
					Stroke = bfEcOSsRrcN,
					StrokeThickness = 6.5,
					StrokeLineJoin = PenLineJoin.Round,
					IsHitTestVisible = false
				});
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Path
				{
					Data = streamGeometry8,
					Stroke = FtwcOWYSnvH,
					StrokeThickness = 2.2,
					StrokeLineJoin = PenLineJoin.Round,
					IsHitTestVisible = false
				});
			}
			if (string.IsNullOrEmpty(ONgc7uLyGI7))
			{
				Border element21 = VbNc5Pgcnx7(planElementHandle2);
				Canvas.SetLeft(element21, 12.0);
				Canvas.SetTop(element21, 10.0);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element21);
			}
		}
		bool flag7 = nRvc10W42DH && planElementHandle2 != null && C01c1I4aBhg.HasValue && string.IsNullOrEmpty(K1ec1bI1xMG);
		bool flag8 = otKc1QiPuSt && !string.IsNullOrEmpty(K1ec1bI1xMG) && PDmc16MrfxF.HasValue;
		if (!(flag7 | flag8))
		{
			return;
		}
		if (NhWc7WK3nM9.Count > 0)
		{
			foreach (KeyValuePair<Point, Point> item6 in NhWc7WK3nM9)
			{
				val4 = item6.Key;
				double x27 = val4.X;
				val4 = item6.Key;
				Point val49 = func(x27, val4.Y);
				val4 = item6.Value;
				double x28 = val4.X;
				val4 = item6.Value;
				Point val50 = func(x28, val4.Y);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = val49.X,
					Y1 = val49.Y,
					X2 = val50.X,
					Y2 = val50.Y,
					Stroke = TVEcOQjkjFg,
					StrokeThickness = 0.95,
					StrokeDashArray = SY9cO1P1jnn,
					IsHitTestVisible = false
				});
			}
		}
		Point val51 = (flag7 ? C01c1I4aBhg.Value : PDmc16MrfxF.Value);
		string text = ((!flag7) ? loic1rM9Xo8 : dp2c1yUx3M1);
		Point point_9 = func(val51.X, val51.Y);
		if (!string.IsNullOrEmpty(text))
		{
			oDvc5on0uYw(point_9, text);
		}
		if (!flag7 || W1Bc12waw6D != 1 || planElementHandle2 == null)
		{
			if (!string.IsNullOrEmpty(text))
			{
				YPZc5kNUfBl("[" + text + "]", new Point(point_9.X + 14.0, point_9.Y - 12.0), 10.0, T0BcOwZJLay, "LEFT", 0.0);
			}
			return;
		}
		Point ntoc1fwodwt = Ntoc1fwodwt;
		Point val52 = func(ntoc1fwodwt.X, ntoc1fwodwt.Y);
		System.Windows.Shapes.Ellipse element22 = new System.Windows.Shapes.Ellipse
		{
			Width = 7.4,
			Height = 7.4,
			Fill = z1NcOXPmmMx,
			Stroke = D8ucO5WCiZy,
			StrokeThickness = 1.2,
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element22, val52.X - 3.7);
		Canvas.SetTop(element22, val52.Y - 3.7);
		((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element22);
		YPZc5kNUfBl("P1", new Point(val52.X + 10.0, val52.Y - 10.0), 10.0, z1NcOXPmmMx, "LEFT", 0.0);
		double num72 = val51.X - ntoc1fwodwt.X;
		double num73 = val51.Y - ntoc1fwodwt.Y;
		if (!string.Equals(planElementHandle2.ConstrainAxis, "X", StringComparison.OrdinalIgnoreCase))
		{
			if (string.Equals(planElementHandle2.ConstrainAxis, "Y", StringComparison.OrdinalIgnoreCase))
			{
				num72 = 0.0;
			}
		}
		else
		{
			num73 = 0.0;
		}
		Point val53 = new Point(ntoc1fwodwt.X + num72, ntoc1fwodwt.Y + num73);
		Point val54 = func(val53.X, val53.Y);
		((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
		{
			X1 = val52.X,
			Y1 = val52.Y,
			X2 = val54.X,
			Y2 = val54.Y,
			Stroke = z1NcOXPmmMx,
			StrokeThickness = 1.4,
			StrokeDashArray = SY9cO1P1jnn,
			IsHitTestVisible = false
		});
		if (planElementHandle2.OutlinePointsScene != null && planElementHandle2.OutlinePointsScene.Count >= 3 && (Math.Abs(num72) > 0.5 || Math.Abs(num73) > 0.5))
		{
			Polygon polygon = new Polygon
			{
				Stroke = z1NcOXPmmMx,
				StrokeThickness = 1.6,
				StrokeDashArray = SY9cO1P1jnn,
				Fill = Ex1c5SbbvNC(38, byte.MaxValue, 215, 70),
				IsHitTestVisible = false
			};
			for (int num74 = 0; num74 < planElementHandle2.OutlinePointsScene.Count; num74++)
			{
				Point val55 = planElementHandle2.OutlinePointsScene[num74];
				polygon.Points.Add(func(val55.X + num72, val55.Y + num73));
			}
			((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(polygon);
			if (planElementHandle2.ElementKey != null && planElementHandle2.ElementKey.StartsWith("COL_", StringComparison.OrdinalIgnoreCase) && polygon.Points.Count >= 4)
			{
				UIElementCollection children = ((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children;
				System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
				val4 = polygon.Points[0];
				line.X1 = val4.X;
				val4 = polygon.Points[0];
				line.Y1 = val4.Y;
				val4 = polygon.Points[2];
				line.X2 = val4.X;
				val4 = polygon.Points[2];
				line.Y2 = val4.Y;
				line.Stroke = z1NcOXPmmMx;
				line.StrokeThickness = 1.0;
				line.StrokeDashArray = SY9cO1P1jnn;
				line.IsHitTestVisible = false;
				children.Add(line);
				UIElementCollection children2 = ((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children;
				System.Windows.Shapes.Line line2 = new System.Windows.Shapes.Line();
				val4 = polygon.Points[1];
				line2.X1 = val4.X;
				val4 = polygon.Points[1];
				line2.Y1 = val4.Y;
				val4 = polygon.Points[3];
				line2.X2 = val4.X;
				val4 = polygon.Points[3];
				line2.Y2 = val4.Y;
				line2.Stroke = z1NcOXPmmMx;
				line2.StrokeThickness = 1.0;
				line2.StrokeDashArray = SY9cO1P1jnn;
				line2.IsHitTestVisible = false;
				children2.Add(line2);
			}
		}
		double num75 = Math.Max(0.1, planElementHandle2.PlanScaleRatio);
		double num76 = num72 * num75;
		double num77 = num73 * num75;
		double value17 = Math.Sqrt(num76 * num76 + num77 * num77);
		string value18 = (string.IsNullOrEmpty(text) ? string.Empty : ("[" + text + "] "));
		string value19 = ((!string.IsNullOrEmpty(FGKc1SFxyjr)) ? (" | Nhập L=" + FGKc1SFxyjr + "mm (Enter)") : string.Empty);
		YPZc5kNUfBl($"{value18}Move L={value17:0.#} mm (ΔX={num76:0.#}, ΔY={num77:0.#}){value19}", new Point(val54.X + 14.0, val54.Y - 14.0), 10.5, z1NcOXPmmMx, "LEFT", 0.0);
		return;
		IL_34e6:
		if (list5.Count >= 2)
		{
			double num78 = Math.Max(180.0, t0Ycy6Gpti2(((LabeledTextBox)LandingBeamHeightBox)?.Text, 300.0));
			int num79 = list5.Count - 1;
			Vector[] array = new Vector[num79];
			Vector[] array2 = new Vector[num79];
			val4 = list5[num79];
			double x29 = val4.X;
			val4 = list5[0];
			bool flag9 = x29 >= val4.X;
			for (int num80 = 0; num80 < num79; num80++)
			{
				val4 = list5[num80 + 1];
				double x30 = val4.X;
				val4 = list5[num80];
				double num81 = x30 - val4.X;
				val4 = list5[num80 + 1];
				double y2 = val4.Y;
				val4 = list5[num80];
				double num82 = y2 - val4.Y;
				double num83 = Math.Max(1.0, Math.Sqrt(num81 * num81 + num82 * num82));
				Vector val56 = (array[num80] = new Vector(num81 / num83, num82 / num83));
				Vector val57 = ((!flag9) ? new Vector(0.0 - val56.Y, val56.X) : new Vector(val56.Y, 0.0 - val56.X));
				if (val57.Y > 0.0)
				{
					val57 = -val57;
				}
				array2[num80] = val57;
			}
			Point[] array3 = new Point[num79 + 1];
			if (!(Math.Abs(array[0].X) <= 0.25))
			{
				double num84 = num78 / Math.Abs(array[0].X);
				val4 = list5[0];
				double x31 = val4.X;
				val4 = list5[0];
				array3[0] = new Point(x31, val4.Y - num84);
			}
			else
			{
				val4 = list5[0];
				double num85 = val4.X + num78 * array2[0].X;
				val4 = list5[0];
				array3[0] = new Point(num85, val4.Y + num78 * array2[0].Y);
			}
			if (Math.Abs(array[num79 - 1].X) <= 0.25)
			{
				val4 = list5[num79];
				double num86 = val4.X + num78 * array2[num79 - 1].X;
				val4 = list5[num79];
				array3[num79] = new Point(num86, val4.Y + num78 * array2[num79 - 1].Y);
			}
			else
			{
				double num87 = num78 / Math.Abs(array[num79 - 1].X);
				val4 = list5[num79];
				double x32 = val4.X;
				val4 = list5[num79];
				array3[num79] = new Point(x32, val4.Y - num87);
			}
			for (int num88 = 1; num88 < num79; num88++)
			{
				val4 = list5[num88];
				double num89 = val4.X + num78 * array2[num88 - 1].X;
				val4 = list5[num88];
				Point val58 = new Point(num89, val4.Y + num78 * array2[num88 - 1].Y);
				val4 = list5[num88];
				double num90 = val4.X + num78 * array2[num88].X;
				val4 = list5[num88];
				Point val59 = new Point(num90, val4.Y + num78 * array2[num88].Y);
				double num91 = array[num88 - 1].X * array[num88].Y - array[num88 - 1].Y * array[num88].X;
				if (Math.Abs(num91) <= 0.0001)
				{
					array3[num88] = val58;
					continue;
				}
				double val60 = ((val59.X - val58.X) * array[num88].Y - (val59.Y - val58.Y) * array[num88].X) / num91;
				val60 = Math.Max((0.0 - num78) * 2.5, Math.Min(num78 * 2.5, val60));
				array3[num88] = new Point(val58.X + val60 * array[num88 - 1].X, val58.Y + val60 * array[num88 - 1].Y);
			}
			for (int num92 = 0; num92 < num79; num92++)
			{
				Point val61 = func(array3[num92].X, array3[num92].Y);
				Point val62 = func(array3[num92 + 1].X, array3[num92 + 1].Y);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = val61.X,
					Y1 = val61.Y,
					X2 = val62.X,
					Y2 = val62.Y,
					Stroke = TVEcOQjkjFg,
					StrokeThickness = 1.2,
					StrokeDashArray = SY9cO1P1jnn,
					IsHitTestVisible = false
				});
			}
			for (int num93 = 0; num93 <= num79; num93++)
			{
				val4 = list5[num93];
				double x33 = val4.X;
				val4 = list5[num93];
				Point val63 = func(x33, val4.Y);
				Point val64 = func(array3[num93].X, array3[num93].Y);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = val63.X,
					Y1 = val63.Y,
					X2 = val64.X,
					Y2 = val64.Y,
					Stroke = TVEcOQjkjFg,
					StrokeThickness = 0.9,
					StrokeDashArray = SY9cO1P1jnn,
					IsHitTestVisible = false
				});
			}
		}
		for (int num94 = 0; num94 < oZyc70VP3cW.Count; num94++)
		{
			val4 = oZyc70VP3cW[num94];
			double x34 = val4.X;
			val4 = oZyc70VP3cW[num94];
			Point val65 = func(x34, val4.Y);
			System.Windows.Shapes.Rectangle element23 = new System.Windows.Shapes.Rectangle
			{
				Width = 7.0,
				Height = 7.0,
				Stroke = T0BcOwZJLay,
				Fill = T0BcOwZJLay,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element23, val65.X - 3.5);
			Canvas.SetTop(element23, val65.Y - 3.5);
			((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element23);
			YPZc5kNUfBl($"P{num94 + 1}", new Point(val65.X + 12.0, val65.Y - 10.0), 10.0, T0BcOwZJLay, "LEFT", 0.0);
			if (num94 + 1 < oZyc70VP3cW.Count)
			{
				val4 = oZyc70VP3cW[num94 + 1];
				double x35 = val4.X;
				val4 = oZyc70VP3cW[num94 + 1];
				Point val66 = func(x35, val4.Y);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = val65.X,
					Y1 = val65.Y,
					X2 = val66.X,
					Y2 = val66.Y,
					Stroke = T0BcOwZJLay,
					StrokeThickness = 1.8,
					IsHitTestVisible = false
				});
			}
		}
		if (PiXc7fuBIBR.HasValue)
		{
			Point value20 = PiXc7fuBIBR.Value;
			Point point_10 = func(value20.X, value20.Y);
			oDvc5on0uYw(point_10, tJqc7I030Za);
			if (oZyc70VP3cW.Count <= 0)
			{
				if (!string.IsNullOrEmpty(tJqc7I030Za))
				{
					YPZc5kNUfBl("[" + tJqc7I030Za + "]", new Point(point_10.X + 14.0, point_10.Y - 12.0), 10.0, T0BcOwZJLay, "LEFT", 0.0);
				}
			}
			else
			{
				Point val67 = oZyc70VP3cW[oZyc70VP3cW.Count - 1];
				Point val68 = func(val67.X, val67.Y);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = val68.X,
					Y1 = val68.Y,
					X2 = point_10.X,
					Y2 = point_10.Y,
					Stroke = T0BcOwZJLay,
					StrokeThickness = 1.5,
					StrokeDashArray = SY9cO1P1jnn,
					IsHitTestVisible = false
				});
				double num95 = Math.Abs(value20.X - val67.X);
				double num96 = value20.Y - val67.Y;
				double value21 = Math.Sqrt(num95 * num95 + num96 * num96);
				double value22 = Math.Atan2(num96, Math.Max(0.001, value20.X - val67.X)) * 180.0 / Math.PI;
				string value23 = ((!string.IsNullOrEmpty(tJqc7I030Za)) ? ("[" + tJqc7I030Za + "] ") : string.Empty);
				string value24 = (string.IsNullOrEmpty(VwGc7S9o2HU) ? string.Empty : (" | Nhập L=" + VwGc7S9o2HU + "mm (Enter)"));
				string string_5 = $"{value23}L={value21:0}mm (ΔL={num95:0}, ΔH={num96:0}, ∠={value22:0.0}°){value24}";
				YPZc5kNUfBl(string_5, new Point(point_10.X + 16.0, point_10.Y - 16.0), 10.5, z1NcOXPmmMx, "LEFT", 0.0);
			}
		}
		goto IL_0c4d;
	}

	private static string vKWc55luxxq(Point point_21, Point point_22, Point point_23, bool bool_35)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (bool_35)
		{
			return "A";
		}
		double num = Math.Abs(point_22.X - point_21.X);
		double num2 = Math.Abs(point_22.Y - point_21.Y);
		if (!(num < 2.0))
		{
			if (!(num2 < 2.0))
			{
				Point val = new Point(0.5 * (point_21.X + point_22.X), 0.5 * (point_21.Y + point_22.Y));
				double num3 = Math.Abs(point_23.X - val.X);
				double num4 = Math.Abs(point_23.Y - val.Y);
				if (!(num3 > num4 * 1.15) || !(num2 >= 5.0))
				{
					if (num4 <= num3 * 1.15 || !(num >= 5.0))
					{
						if (num >= num2)
						{
							return "H";
						}
						return "V";
					}
					return "H";
				}
				return "V";
			}
			return "H";
		}
		return "V";
	}

	private void N1Tc5uZN40J(Point point_21, Point point_22, Point point_23, double double_19, bool bool_35, Func<double, double, Point> func_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		string a = vKWc55luxxq(point_21, point_22, point_23, bool_35);
		Point val;
		Point val2;
		double a2;
		if (!string.Equals(a, "V", StringComparison.OrdinalIgnoreCase))
		{
			if (!string.Equals(a, "A", StringComparison.OrdinalIgnoreCase))
			{
				val = new Point(point_21.X, point_23.Y);
				val2 = new Point(point_22.X, point_23.Y);
				a2 = Math.Abs(point_22.X - point_21.X) / Math.Max(0.0001, double_19);
			}
			else
			{
				double num = point_22.X - point_21.X;
				double num2 = point_22.Y - point_21.Y;
				double num3 = Math.Sqrt(num * num + num2 * num2);
				if (!(num3 >= 0.001))
				{
					return;
				}
				double num4 = (0.0 - num2) / num3;
				double num5 = num / num3;
				double num6 = (point_23.X - point_21.X) * num4 + (point_23.Y - point_21.Y) * num5;
				val = new Point(point_21.X + num4 * num6, point_21.Y + num5 * num6);
				val2 = new Point(point_22.X + num4 * num6, point_22.Y + num5 * num6);
				a2 = num3 / Math.Max(0.0001, double_19);
			}
		}
		else
		{
			val = new Point(point_23.X, point_21.Y);
			val2 = new Point(point_23.X, point_22.Y);
			a2 = Math.Abs(point_22.Y - point_21.Y) / Math.Max(0.0001, double_19);
		}
		Point val3 = func_2(point_21.X, point_21.Y);
		Point val4 = func_2(point_22.X, point_22.Y);
		Point val5 = func_2(val.X, val.Y);
		Point val6 = func_2(val2.X, val2.Y);
		((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
		{
			X1 = val3.X,
			Y1 = val3.Y,
			X2 = val5.X,
			Y2 = val5.Y,
			Stroke = z1NcOXPmmMx,
			StrokeThickness = 0.9,
			StrokeDashArray = SY9cO1P1jnn,
			IsHitTestVisible = false
		});
		((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
		{
			X1 = val4.X,
			Y1 = val4.Y,
			X2 = val6.X,
			Y2 = val6.Y,
			Stroke = z1NcOXPmmMx,
			StrokeThickness = 0.9,
			StrokeDashArray = SY9cO1P1jnn,
			IsHitTestVisible = false
		});
		((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
		{
			X1 = val5.X,
			Y1 = val5.Y,
			X2 = val6.X,
			Y2 = val6.Y,
			Stroke = z1NcOXPmmMx,
			StrokeThickness = 1.4,
			IsHitTestVisible = false
		});
		Point point_24 = new Point(0.5 * (val5.X + val6.X), 0.5 * (val5.Y + val6.Y) - 9.0);
		string value = ((!string.Equals(a, "A", StringComparison.OrdinalIgnoreCase)) ? string.Empty : " [Xiên]");
		YPZc5kNUfBl($"{Math.Round(a2):0}{value}", point_24, 11.0, z1NcOXPmmMx, "CENTER", 0.0);
	}

	private static string rPic51ZeFat(string string_30)
	{
		if (string.IsNullOrWhiteSpace(string_30))
		{
			return string.Empty;
		}
		if (!string_30.StartsWith("MC_", StringComparison.OrdinalIgnoreCase))
		{
			if (!string.Equals(string_30, "DCN", StringComparison.OrdinalIgnoreCase))
			{
				return string_30;
			}
			return "Dầm DCN";
		}
		string text = string_30.Substring(3);
		return "MC " + text + "-" + text;
	}

	private static string SPdc57o5fw6(StairRebarDefinition stairRebarDefinition_0)
	{
		if (stairRebarDefinition_0 != null)
		{
			return y1Gc5OHIn2E(stairRebarDefinition_0.LayerSide, stairRebarDefinition_0.SubLayerOrder);
		}
		return string.Empty;
	}

	private static string y1Gc5OHIn2E(string string_30, string string_31)
	{
		string text;
		if (string.Equals(string_30, "BOT", StringComparison.OrdinalIgnoreCase))
		{
			text = "LỚP DƯỚI";
		}
		else
		{
			text = (string.Equals(string_30, "TOP", StringComparison.OrdinalIgnoreCase) ? "LỚP TRÊN" : "LỚP GIỮA");
		}
		string text2 = string.Empty;
		if (string.Equals(string_31, "L1_OUTER", StringComparison.OrdinalIgnoreCase))
		{
			text2 = (string.Equals(string_30, "BOT", StringComparison.OrdinalIgnoreCase) ? "Lớp 1 - Sát đáy ván khuôn" : "Lớp 1 - Sát mặt trên");
		}
		else if (string.Equals(string_31, "L2_INNER", StringComparison.OrdinalIgnoreCase))
		{
			text2 = "Lớp 2 - Kê bên trong";
		}
		if (!string.IsNullOrEmpty(text2))
		{
			return text + " (" + text2 + ")";
		}
		return text;
	}

	private List<StairRebarDefinition> PTGc5q4i9Hj(StairRebarDefinition stairRebarDefinition_0)
	{
		List<StairRebarDefinition> list = new List<StairRebarDefinition>();
		if (stairRebarDefinition_0 == null || wWPc1NyUQ3j?.SelectableRebars == null)
		{
			return list;
		}
		HashSet<string> hashSet = new HashSet<string>(StairRebarLayoutBuilder.hVFcajMrPOh(stairRebarDefinition_0.OverrideKey, wWPc1NyUQ3j.Sections), StringComparer.OrdinalIgnoreCase);
		foreach (StairRebarDefinition selectableRebar in wWPc1NyUQ3j.SelectableRebars)
		{
			if (selectableRebar == null || string.Equals(selectableRebar.RebarKey, stairRebarDefinition_0.RebarKey, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			bool flag = false;
			if (string.IsNullOrEmpty(selectableRebar.OverrideKey) || !hashSet.Contains(selectableRebar.OverrideKey))
			{
				if (string.IsNullOrEmpty(stairRebarDefinition_0.OverrideKey) || !stairRebarDefinition_0.OverrideKey.StartsWith("DCN:", StringComparison.OrdinalIgnoreCase) || !string.Equals(selectableRebar.OverrideKey, stairRebarDefinition_0.OverrideKey, StringComparison.OrdinalIgnoreCase))
				{
					if (string.IsNullOrEmpty(stairRebarDefinition_0.OverrideKey) && selectableRebar.Mark == stairRebarDefinition_0.Mark && !string.Equals(selectableRebar.BlockKey, stairRebarDefinition_0.BlockKey, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				list.Add(selectableRebar);
			}
		}
		return list;
	}

	private void seRc5guF6uX(Point point_21, string string_30, Brush brush_17, Brush brush_18, Brush brush_19, bool bool_35 = true)
	{
		if (!string.IsNullOrWhiteSpace(string_30) && Stair2DPreviewCanvas != null)
		{
			TextBlock child = new TextBlock
			{
				Text = string_30,
				Foreground = brush_18,
				FontSize = 10.2,
				FontWeight = FontWeights.SemiBold,
				VerticalAlignment = VerticalAlignment.Center
			};
			Border element = new Border
			{
				Background = brush_19,
				BorderBrush = brush_17,
				BorderThickness = new Thickness(1.1),
				CornerRadius = new CornerRadius(3.0),
				Padding = new Thickness(6.0, 2.0, 6.0, 2.0),
				IsHitTestVisible = false,
				Child = child
			};
			double num = (double)string_30.Length * 5.8 + 16.0;
			double num2 = 20.0;
			double num3 = Math.Max(200.0, ((FrameworkElement)Stair2DPreviewCanvas).ActualWidth);
			double num4 = Math.Max(150.0, ((FrameworkElement)Stair2DPreviewCanvas).ActualHeight);
			double length = Math.Max(8.0, Math.Min(num3 - num - 8.0, point_21.X - num * 0.5));
			double val = (bool_35 ? (point_21.Y - num2 - 4.0) : (point_21.Y + 18.0));
			val = Math.Max(68.0, Math.Min(num4 - num2 - 8.0, val));
			Canvas.SetLeft(element, length);
			Canvas.SetTop(element, val);
			((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element);
		}
	}

	private StackPanel SOtc5aid4C3(StairRebarDefinition stairRebarDefinition_0)
	{
		if (stairRebarDefinition_0 != null && wWPc1NyUQ3j != null)
		{
			string value = SPdc57o5fw6(stairRebarDefinition_0);
			string value2 = ((Math.Abs(stairRebarDefinition_0.LandingSlabWorldZMm) <= 0.5 && string.IsNullOrEmpty(stairRebarDefinition_0.LandingZone)) ? string.Empty : $", Z = {stairRebarDefinition_0.LandingSlabWorldZMm / 1000.0:+0.000;-0.000;±0.000}m");
			List<string> list = StairRebarLayoutBuilder.hVFcajMrPOh(stairRebarDefinition_0.OverrideKey, wWPc1NyUQ3j.Sections);
			string text = null;
			string text2 = null;
			bool flag = true;
			if (list.Count <= 0 || wWPc1NyUQ3j.Sections == null)
			{
				if (!string.IsNullOrEmpty(stairRebarDefinition_0.OverrideKey) && stairRebarDefinition_0.OverrideKey.StartsWith("DCN:", StringComparison.OrdinalIgnoreCase))
				{
					List<StairRebarDefinition> list2 = PTGc5q4i9Hj(stairRebarDefinition_0);
					if (list2.Count > 0)
					{
						text2 = $"Đối chiếu MCD ⇄ MCN Dầm chiếu nghỉ: #{stairRebarDefinition_0.Mark} ({stairRebarDefinition_0.SpecText}) — {value}   [✓ ĐỒNG BỘ TRÊN {list2.Count} MẶT CẮT NGANG DCN]";
					}
				}
			}
			else
			{
				double double_ = Math.Max(16.0, Math.Min(50.0, t0Ycy6Gpti2(Stair2DCoverBox?.Text, 20.0)));
				int count = wWPc1NyUQ3j.Sections.Count;
				for (int i = 0; i < list.Count; i++)
				{
					string text3 = list[i];
					int num = text3.IndexOf(':');
					if (num <= 0)
					{
						continue;
					}
					string text4 = text3.Substring(0, num);
					string cRdhURZ6wUP = text3.Substring(num + 1);
					if (!text4.StartsWith("MC_", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					int HcNhUPkhRUZ = KAjcyrNqxhb(text4.Substring(3), 0);
					StairSectionData stairSectionData2 = wWPc1NyUQ3j.Sections.FirstOrDefault((StairSectionData s) => s != null && s.SectionIndex == HcNhUPkhRUZ);
					if (stairSectionData2 != null)
					{
						text = text4;
						StairPlanRebarOverride hFwTolcpKwU6BPGhtu55 = stairSectionData2.LongitudinalBars?.FirstOrDefault((StairPlanRebarOverride b) => b != null && string.Equals(b.Role, cRdhURZ6wUP, StringComparison.OrdinalIgnoreCase));
						StairSectionRebarOverride stairSectionRebarOverride2 = stairSectionData2.DistributionGroups?.FirstOrDefault((StairSectionRebarOverride g) => g != null && string.Equals(g.ZoneRole, cRdhURZ6wUP, StringComparison.OrdinalIgnoreCase));
						if (hFwTolcpKwU6BPGhtu55 != null || stairSectionRebarOverride2 != null)
						{
							bool flag2;
							int value3 = ((!(flag2 = stairSectionRebarOverride2 != null)) ? hFwTolcpKwU6BPGhtu55.Mark : stairSectionRebarOverride2.Mark);
							string text5 = (flag2 ? stairSectionRebarOverride2.SpecLabel : hFwTolcpKwU6BPGhtu55.SpecLabel);
							string value4 = ((!flag2) ? "Thanh dọc" : "Chấm thép");
							StairRebarLayoutBuilder.aKBcaNBeyeu(stairSectionData2, count, cRdhURZ6wUP, flag2, double_, out var string_, out var string_2, out var _, out var double_2);
							bool flag3 = string.Equals(stairRebarDefinition_0.LayerSide, string_, StringComparison.OrdinalIgnoreCase);
							bool flag4 = string.Equals(stairRebarDefinition_0.SubLayerOrder, string_2, StringComparison.OrdinalIgnoreCase);
							bool flag5 = string.Equals(stairRebarDefinition_0.SpecText, text5, StringComparison.OrdinalIgnoreCase);
							flag = flag3 & flag4 & flag5;
							string value5 = y1Gc5OHIn2E(string_, string_2);
							string value6 = ((!flag) ? ("[⚠ Kiểm tra lại thông số " + text5 + "]") : $"[✓ ĐỒNG BỘ ĐÚNG {((!(string_ == "BOT")) ? "LỚP TRÊN" : "LỚP DƯỚI")} & ĐÚNG {text5}]");
							text2 = $"Đối chiếu sang {rPic51ZeFat(text4)}: {value4} #{value3} ({text5}) — {value5} (Z = {double_2 / 1000.0:+0.000;-0.000;±0.000}m)   {value6}";
							break;
						}
					}
				}
			}
			if (string.IsNullOrEmpty(text2) && string.IsNullOrEmpty(stairRebarDefinition_0.LayerSide))
			{
				return null;
			}
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(0.0, 4.0, 0.0, 0.0)
			};
			string text6 = $"Phân tích lớp tại {rPic51ZeFat(stairRebarDefinition_0.BlockKey)}: {value}{value2}";
			if (!string.IsNullOrEmpty(text2))
			{
				text6 = text6 + "   ⇄   " + text2;
			}
			stackPanel.Children.Add(new TextBlock
			{
				Text = text6,
				Foreground = (flag ? sZKcO8AIv2y : z1NcOXPmmMx),
				FontSize = 10.8,
				FontWeight = FontWeights.SemiBold,
				VerticalAlignment = VerticalAlignment.Center
			});
			string a = Kquc8fHA0K5();
			if (!string.IsNullOrEmpty(text) && !string.Equals(a, text, StringComparison.OrdinalIgnoreCase))
			{
				Button button = new Button
				{
					Content = "Mở " + rPic51ZeFat(text),
					Height = 22.0,
					Padding = new Thickness(8.0, 0.0, 8.0, 0.0),
					Margin = new Thickness(10.0, 0.0, 0.0, 0.0),
					FontSize = 10.5,
					Cursor = Cursors.Hand,
					Tag = "REBAR_HUD"
				};
				if (TryFindResource("PrimaryButtonStyle") is Style style)
				{
					button.Style = style;
				}
				string b8xhUD7mlLp = text;
				button.Click += (object sender, RoutedEventArgs e) =>
				{
					pIpc8RVjXUZ(Stair2DViewFocusCombo, b8xhUD7mlLp);
				};
				stackPanel.Children.Add(button);
			}
			if (!LI5c8Iekg2j())
			{
				Button button2 = new Button
				{
					Content = "Xem toàn Sheet",
					Height = 22.0,
					Padding = new Thickness(8.0, 0.0, 8.0, 0.0),
					Margin = new Thickness(6.0, 0.0, 0.0, 0.0),
					FontSize = 10.5,
					Cursor = Cursors.Hand,
					Tag = "REBAR_HUD"
				};
				if (TryFindResource("DefaultButtonStyle") is Style style2)
				{
					button2.Style = style2;
				}
				button2.Click += (object sender, RoutedEventArgs e) =>
				{
					pIpc8RVjXUZ(Stair2DViewFocusCombo, "SHEET");
				};
				stackPanel.Children.Add(button2);
			}
			return stackPanel;
		}
		return null;
	}

	private Border hAKc5KR6DTp(StairRebarDefinition stairRebarDefinition_0)
	{
		string WPrhU61UrvP = (string.IsNullOrWhiteSpace(stairRebarDefinition_0.Note) ? stairRebarDefinition_0.Role : stairRebarDefinition_0.Note);
		string value = ((!stairRebarDefinition_0.IsDotGroup) ? $"Các đoạn: {string.Join(" + ", (stairRebarDefinition_0.SegmentLengthsMm ?? new List<int>()).Select((int x) => x.ToString(CultureInfo.InvariantCulture)))} = {stairRebarDefinition_0.TotalLengthMm} mm" : $"Nhóm {stairRebarDefinition_0.DotCentersScene?.Count ?? 0} chấm");
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = $"ĐANG CHỌN THÉP #{stairRebarDefinition_0.Mark} ({stairRebarDefinition_0.SpecText}) — {WPrhU61UrvP}   |   {value}",
			Foreground = FtwcOWYSnvH,
			FontSize = 11.2,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		});
		string leUhUQyH0uk = stairRebarDefinition_0.OverrideKey;
		if (!string.IsNullOrEmpty(leUhUQyH0uk))
		{
			int AXkhUSTig5n = ((stairRebarDefinition_0.DiameterMm <= 0) ? 10 : stairRebarDefinition_0.DiameterMm);
			double uEbhUWr3g4V = ((stairRebarDefinition_0.SpacingMm <= 0.0) ? 200.0 : stairRebarDefinition_0.SpacingMm);
			stackPanel.Children.Add(new TextBlock
			{
				Text = "   |   Đường kính:",
				Foreground = hwucO0hsa5P,
				FontSize = 11.0,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(6.0, 0.0, 4.0, 0.0)
			});
			System.Windows.Controls.ComboBox dQghUyCqw8t = new System.Windows.Controls.ComboBox
			{
				Width = 60.0,
				Height = 22.0,
				FontSize = 11.0,
				Padding = new Thickness(4.0, 1.0, 4.0, 1.0),
				VerticalAlignment = VerticalAlignment.Center,
				VerticalContentAlignment = VerticalAlignment.Center,
				Tag = "REBAR_HUD"
			};
			int[] array = new int[8] { 6, 8, 10, 12, 14, 16, 18, 20 };
			foreach (int value2 in array)
			{
				dQghUyCqw8t.Items.Add($"d{value2}");
			}
			string text = $"d{AXkhUSTig5n}";
			if (!dQghUyCqw8t.Items.Contains(text))
			{
				dQghUyCqw8t.Items.Add(text);
			}
			dQghUyCqw8t.SelectedItem = text;
			dQghUyCqw8t.SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				int roQhU7SInR7 = KAjcyrNqxhb((dQghUyCqw8t.SelectedItem as string)?.TrimStart('d', 'D'), AXkhUSTig5n);
				bool flag = bhgc1zvopYC != null && bhgc1zvopYC.Any((Stair2DCustomTagItem ct) => ct != null && string.Equals(ct.BlockKey, stairRebarDefinition_0.BlockKey, StringComparison.OrdinalIgnoreCase) && ct.Mark == stairRebarDefinition_0.Mark && !string.Equals(ct.SpecText, stairRebarDefinition_0.SpecText, StringComparison.OrdinalIgnoreCase));
				if (roQhU7SInR7 != AXkhUSTig5n || flag)
				{
					AXkhUSTig5n = roQhU7SInR7;
					ijWc5nZT2TP();
					if (!JDTc7aNGj4d.TryGetValue(leUhUQyH0uk, out var value3) || value3 == null)
					{
						value3 = new Stair2DRebarItemOverride
						{
							OverrideKey = leUhUQyH0uk
						};
						JDTc7aNGj4d[leUhUQyH0uk] = value3;
					}
					value3.DiameterMm = roQhU7SInR7;
					UDwc5EhIaLE(leUhUQyH0uk, roQhU7SInR7, null);
					((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
					{
						ThFc5I38UGs(hO1cSnhc9D7());
						StairRebarDefinition stairRebarDefinition2 = gCyc5wSXYhq();
						if (StatusFooter != null && stairRebarDefinition2 != null)
						{
							StatusFooter.StatusText = $"Đã đổi đường kính '{WPrhU61UrvP}' sang d{roQhU7SInR7} ({stairRebarDefinition2.SpecText}).";
						}
					}), Array.Empty<object>());
				}
			};
			stackPanel.Children.Add(dQghUyCqw8t);
			stackPanel.Children.Add(new TextBlock
			{
				Text = "Khoảng cách a:",
				Foreground = hwucO0hsa5P,
				FontSize = 11.0,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(8.0, 0.0, 4.0, 0.0)
			});
			System.Windows.Controls.ComboBox BRuhU8mBrZO = new System.Windows.Controls.ComboBox
			{
				Width = 64.0,
				Height = 22.0,
				FontSize = 11.0,
				IsEditable = true,
				Padding = new Thickness(4.0, 1.0, 4.0, 1.0),
				VerticalAlignment = VerticalAlignment.Center,
				VerticalContentAlignment = VerticalAlignment.Center,
				Tag = "REBAR_HUD"
			};
			array = new int[8] { 100, 120, 125, 150, 175, 200, 250, 300 };
			foreach (int num2 in array)
			{
				BRuhU8mBrZO.Items.Add(num2.ToString(CultureInfo.InvariantCulture));
			}
			BRuhU8mBrZO.Text = Math.Round(uEbhUWr3g4V).ToString("0", CultureInfo.InvariantCulture);
			Action<string> CVnhU5a7N3K = (string rawText) =>
			{
				double yowhUg4BnEJ = Math.Max(50.0, Math.Min(500.0, t0Ycy6Gpti2(rawText, uEbhUWr3g4V)));
				if (Math.Abs(yowhUg4BnEJ - uEbhUWr3g4V) >= 0.5)
				{
					uEbhUWr3g4V = yowhUg4BnEJ;
					ijWc5nZT2TP();
					if (!JDTc7aNGj4d.TryGetValue(leUhUQyH0uk, out var value3) || value3 == null)
					{
						value3 = new Stair2DRebarItemOverride
						{
							OverrideKey = leUhUQyH0uk
						};
						JDTc7aNGj4d[leUhUQyH0uk] = value3;
					}
					value3.SpacingMm = yowhUg4BnEJ;
					UDwc5EhIaLE(leUhUQyH0uk, null, yowhUg4BnEJ);
					((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
					{
						ThFc5I38UGs(hO1cSnhc9D7());
						StairRebarDefinition stairRebarDefinition2 = gCyc5wSXYhq();
						if (StatusFooter != null && stairRebarDefinition2 != null)
						{
							StatusFooter.StatusText = $"Đã đổi khoảng cách rải '{WPrhU61UrvP}' sang a = {yowhUg4BnEJ:0} mm ({stairRebarDefinition2.SpecText}).";
						}
					}), Array.Empty<object>());
				}
			};
			BRuhU8mBrZO.SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (BRuhU8mBrZO.SelectedItem is string obj)
				{
					CVnhU5a7N3K(obj);
				}
			};
			BRuhU8mBrZO.KeyDown += (object sender, KeyEventArgs e) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				if ((int)e.Key == 6)
				{
					CVnhU5a7N3K(BRuhU8mBrZO.Text);
					e.Handled = true;
				}
			};
			stackPanel.Children.Add(BRuhU8mBrZO);
			stackPanel.Children.Add(new TextBlock
			{
				Text = "mm",
				Foreground = hwucO0hsa5P,
				FontSize = 10.5,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(3.0, 0.0, 4.0, 0.0)
			});
			if (!stairRebarDefinition_0.IsDotGroup)
			{
				stackPanel.Children.Add(new TextBlock
				{
					Text = "  (Kéo đoạn ngang để tịnh tiến lên/xuống, kéo đầu mút để chỉnh dài)",
					Foreground = sZKcO8AIv2y,
					FontSize = 10.5,
					VerticalAlignment = VerticalAlignment.Center,
					Margin = new Thickness(4.0, 0.0, 4.0, 0.0)
				});
			}
			if (JDTc7aNGj4d.ContainsKey(leUhUQyH0uk))
			{
				Button button = new Button
				{
					Content = "Khôi phục",
					Height = 22.0,
					Padding = new Thickness(8.0, 0.0, 8.0, 0.0),
					Margin = new Thickness(6.0, 0.0, 0.0, 0.0),
					FontSize = 10.8,
					Cursor = Cursors.Hand,
					Tag = "REBAR_HUD"
				};
				if (TryFindResource("DefaultButtonStyle") is Style style)
				{
					button.Style = style;
				}
				button.Click += (object sender, RoutedEventArgs e) =>
				{
					ijWc5nZT2TP();
					JDTc7aNGj4d.Remove(leUhUQyH0uk);
					Wnpc540Migj(leUhUQyH0uk);
					((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
					{
						ThFc5I38UGs(hO1cSnhc9D7());
						StairRebarDefinition stairRebarDefinition2 = gCyc5wSXYhq();
						if (StatusFooter != null && stairRebarDefinition2 != null)
						{
							StatusFooter.StatusText = "Đã khôi phục mặc định cho '" + WPrhU61UrvP + "'.";
						}
					}), Array.Empty<object>());
				};
				stackPanel.Children.Add(button);
			}
		}
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Vertical
		};
		stackPanel2.Children.Add(stackPanel);
		StackPanel stackPanel3 = SOtc5aid4C3(stairRebarDefinition_0);
		if (stackPanel3 != null)
		{
			stackPanel2.Children.Add(stackPanel3);
		}
		return new Border
		{
			Tag = "REBAR_HUD",
			Background = NETcOubHNY0,
			BorderBrush = FtwcOWYSnvH,
			BorderThickness = new Thickness(1.2),
			CornerRadius = new CornerRadius(4.0),
			Padding = new Thickness(10.0, 4.0, 10.0, 4.0),
			IsHitTestVisible = true,
			Child = stackPanel2
		};
	}

	private void UDwc5EhIaLE(string string_30, int? nullable_9, double? nullable_10)
	{
		if (string.IsNullOrWhiteSpace(string_30))
		{
			return;
		}
		List<string> list = StairRebarLayoutBuilder.pNFcamQa6xt(string_30, 4);
		for (int i = 0; i < list.Count; i++)
		{
			string text = list[i];
			if (!string.IsNullOrWhiteSpace(text) && (string_30.IndexOf(":DIST_LD", StringComparison.OrdinalIgnoreCase) < 0 || (!text.EndsWith(":BOT_FLIGHT", StringComparison.OrdinalIgnoreCase) && !text.EndsWith(":TOP_FLIGHT", StringComparison.OrdinalIgnoreCase))))
			{
				if (!JDTc7aNGj4d.TryGetValue(text, out var value) || value == null)
				{
					value = new Stair2DRebarItemOverride
					{
						OverrideKey = text
					};
					JDTc7aNGj4d[text] = value;
				}
				if (nullable_9.HasValue && nullable_9.Value >= 6)
				{
					value.DiameterMm = nullable_9.Value;
				}
				if (nullable_10.HasValue && nullable_10.Value >= 50.0)
				{
					value.SpacingMm = nullable_10.Value;
				}
			}
		}
	}

	private void Wnpc540Migj(string string_30)
	{
		if (string.IsNullOrWhiteSpace(string_30))
		{
			return;
		}
		List<string> list = StairRebarLayoutBuilder.pNFcamQa6xt(string_30, 4);
		for (int i = 0; i < list.Count; i++)
		{
			string text = list[i];
			if (!string.IsNullOrWhiteSpace(text) && JDTc7aNGj4d.TryGetValue(text, out var value) && value != null)
			{
				value.DiameterMm = 0;
				value.SpacingMm = 0.0;
				if (value.CustomPoints == null || value.CustomPoints.Count <= 0)
				{
					JDTc7aNGj4d.Remove(text);
				}
			}
		}
	}

	private void oDvc5on0uYw(Point point_21, string string_30)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(string_30) || Stair2DPreviewCanvas == null)
		{
			return;
		}
		Brush stroke = ((!string_30.StartsWith("PAR", StringComparison.OrdinalIgnoreCase) && !string_30.StartsWith("CLONE", StringComparison.OrdinalIgnoreCase)) ? T0BcOwZJLay : z1NcOXPmmMx);
		if (!string.Equals(string_30, "END", StringComparison.OrdinalIgnoreCase))
		{
			if (string.Equals(string_30, "MID", StringComparison.OrdinalIgnoreCase))
			{
				Polygon element = new Polygon
				{
					Points = new PointCollection
					{
						new Point(point_21.X, point_21.Y - 5.0 - 1.0),
						new Point(point_21.X - 5.0 - 1.0, point_21.Y + 5.0),
						new Point(point_21.X + 5.0 + 1.0, point_21.Y + 5.0)
					},
					Stroke = stroke,
					StrokeThickness = 1.6,
					Fill = Brushes.Transparent,
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element);
			}
			else if (!string.Equals(string_30, "CEN", StringComparison.OrdinalIgnoreCase))
			{
				if (string_30.IndexOf("INT", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (string.Equals(string_30, "PERP", StringComparison.OrdinalIgnoreCase))
					{
						((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
						{
							X1 = point_21.X - 5.0,
							Y1 = point_21.Y + 5.0,
							X2 = point_21.X + 5.0,
							Y2 = point_21.Y + 5.0,
							Stroke = stroke,
							StrokeThickness = 1.6,
							IsHitTestVisible = false
						});
						((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
						{
							X1 = point_21.X - 5.0,
							Y1 = point_21.Y + 5.0,
							X2 = point_21.X - 5.0,
							Y2 = point_21.Y - 5.0,
							Stroke = stroke,
							StrokeThickness = 1.6,
							IsHitTestVisible = false
						});
						System.Windows.Shapes.Rectangle element2 = new System.Windows.Shapes.Rectangle
						{
							Width = 5.0,
							Height = 5.0,
							Stroke = stroke,
							StrokeThickness = 1.2,
							Fill = Brushes.Transparent,
							IsHitTestVisible = false
						};
						Canvas.SetLeft(element2, point_21.X - 5.0);
						Canvas.SetTop(element2, point_21.Y);
						((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element2);
					}
					else if (!string_30.StartsWith("PAR", StringComparison.OrdinalIgnoreCase))
					{
						Polygon element3 = new Polygon
						{
							Points = new PointCollection
							{
								new Point(point_21.X, point_21.Y - 5.0),
								new Point(point_21.X + 5.0, point_21.Y),
								new Point(point_21.X, point_21.Y + 5.0),
								new Point(point_21.X - 5.0, point_21.Y)
							},
							Stroke = stroke,
							StrokeThickness = 1.5,
							Fill = Brushes.Transparent,
							IsHitTestVisible = false
						};
						((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element3);
					}
					else
					{
						((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
						{
							X1 = point_21.X - 5.0,
							Y1 = point_21.Y + 5.0,
							X2 = point_21.X + 1.0,
							Y2 = point_21.Y - 5.0,
							Stroke = stroke,
							StrokeThickness = 1.8,
							IsHitTestVisible = false
						});
						((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
						{
							X1 = point_21.X - 1.0,
							Y1 = point_21.Y + 5.0,
							X2 = point_21.X + 5.0,
							Y2 = point_21.Y - 5.0,
							Stroke = stroke,
							StrokeThickness = 1.8,
							IsHitTestVisible = false
						});
					}
				}
				else
				{
					((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
					{
						X1 = point_21.X - 5.0,
						Y1 = point_21.Y - 5.0,
						X2 = point_21.X + 5.0,
						Y2 = point_21.Y + 5.0,
						Stroke = stroke,
						StrokeThickness = 1.8,
						IsHitTestVisible = false
					});
					((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
					{
						X1 = point_21.X - 5.0,
						Y1 = point_21.Y + 5.0,
						X2 = point_21.X + 5.0,
						Y2 = point_21.Y - 5.0,
						Stroke = stroke,
						StrokeThickness = 1.8,
						IsHitTestVisible = false
					});
				}
			}
			else
			{
				System.Windows.Shapes.Ellipse element4 = new System.Windows.Shapes.Ellipse
				{
					Width = 12.0,
					Height = 12.0,
					Stroke = stroke,
					StrokeThickness = 1.6,
					Fill = Brushes.Transparent,
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element4, point_21.X - 5.0 - 1.0);
				Canvas.SetTop(element4, point_21.Y - 5.0 - 1.0);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element4);
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = point_21.X - 3.0,
					Y1 = point_21.Y,
					X2 = point_21.X + 3.0,
					Y2 = point_21.Y,
					Stroke = stroke,
					StrokeThickness = 1.3,
					IsHitTestVisible = false
				});
				((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = point_21.X,
					Y1 = point_21.Y - 3.0,
					X2 = point_21.X,
					Y2 = point_21.Y + 3.0,
					Stroke = stroke,
					StrokeThickness = 1.3,
					IsHitTestVisible = false
				});
			}
		}
		else
		{
			System.Windows.Shapes.Rectangle element5 = new System.Windows.Shapes.Rectangle
			{
				Width = 10.0,
				Height = 10.0,
				Stroke = stroke,
				StrokeThickness = 1.6,
				Fill = Brushes.Transparent,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element5, point_21.X - 5.0);
			Canvas.SetTop(element5, point_21.Y - 5.0);
			((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(element5);
		}
	}

	private void YPZc5kNUfBl(string string_30, Point point_21, double double_19, Brush brush_17, string string_31, double double_20)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(string_30))
		{
			return;
		}
		TextBlock textBlock = new TextBlock
		{
			Text = string_30,
			FontSize = double_19,
			Foreground = brush_17,
			IsHitTestVisible = false
		};
		double num = (double)string_30.Length * double_19 * 0.56;
		double num2 = double_19 * 1.24;
		double length = point_21.X;
		if (!string.Equals(string_31, "CENTER", StringComparison.OrdinalIgnoreCase))
		{
			if (string.Equals(string_31, "RIGHT", StringComparison.OrdinalIgnoreCase))
			{
				length = point_21.X - num;
			}
		}
		else
		{
			length = point_21.X - num * 0.5;
		}
		double length2 = point_21.Y - num2 * 0.5;
		if (Math.Abs(double_20) > 0.1)
		{
			textBlock.RenderTransformOrigin = new Point(0.5, 0.5);
			textBlock.RenderTransform = new RotateTransform(double_20);
		}
		Canvas.SetLeft(textBlock, length);
		Canvas.SetTop(textBlock, length2);
		((System.Windows.Controls.Panel)Stair2DPreviewCanvas).Children.Add(textBlock);
	}

	private static Brush Sbqc5AN9VVw(string string_30)
	{
		string text = string_30 ?? string.Empty;
		if (text != null)
		{
			switch (text.Length)
			{
			case 7:
			{
				char c = text[3];
				if ((uint)c > 84u)
				{
					if (c == 'g')
					{
						if (!(text == "HT_grid"))
						{
							break;
						}
					}
					else if (c == 'm')
					{
						if (!(text == "HT_manh"))
						{
							break;
						}
					}
					else if (c != 't' || !(text == "HT_truc"))
					{
						break;
					}
					return j5BcOrn9IdQ;
				}
				if (c != 'L')
				{
					if (c != 'T' || !(text == "HT_THEP"))
					{
						break;
					}
					goto IL_00aa;
				}
				if (!(text == "HT_Link"))
				{
					break;
				}
				goto IL_0044;
			}
			case 9:
				if (!(text == "HT_THEP D"))
				{
					break;
				}
				goto IL_0089;
			case 6:
				if (!(text == "HT_dim"))
				{
					break;
				}
				goto IL_0044;
			case 12:
			{
				char c = text[10];
				if (c == 'a')
				{
					if (!(text == "HT_net khuat"))
					{
						break;
					}
					return oxZcO6iSIAw;
				}
				if (c != 'n' || !(text == "HT_net khung"))
				{
					break;
				}
				goto IL_0044;
			}
			case 11:
			{
				char c = text[8];
				if ((uint)c > 100u)
				{
					if (c == 'h')
					{
						if (text == "HT_net thay")
						{
							return TVEcOQjkjFg;
						}
						break;
					}
					if (c != 'u' || !(text == "HT_TK_khung"))
					{
						break;
					}
					goto IL_0044;
				}
				if (c != 'c')
				{
					if (c != 'd' || !(text == "HT_thep dai"))
					{
						break;
					}
					goto IL_0089;
				}
				if (!(text == "HT_thep chu"))
				{
					break;
				}
				goto IL_00aa;
			}
			case 10:
				{
					if (text == "HT_net cat")
					{
						return T0BcOwZJLay;
					}
					break;
				}
				IL_00aa:
				return IUbcOGXd9hf;
				IL_0044:
				return z1NcOXPmmMx;
				IL_0089:
				return V4UcOhd1QFe;
			}
		}
		return hwucO0hsa5P;
	}

	private static double NU2c5F21AEc(string string_30)
	{
		if (!string.Equals(string_30, "HT_THEP", StringComparison.OrdinalIgnoreCase) && !string.Equals(string_30, "HT_thep chu", StringComparison.OrdinalIgnoreCase))
		{
			if (!string.Equals(string_30, "HT_THEP D", StringComparison.OrdinalIgnoreCase) && !string.Equals(string_30, "HT_thep dai", StringComparison.OrdinalIgnoreCase))
			{
				if (string.Equals(string_30, "HT_net cat", StringComparison.OrdinalIgnoreCase) || string.Equals(string_30, "HT_net thay", StringComparison.OrdinalIgnoreCase))
				{
					return 1.0;
				}
				if (string.Equals(string_30, "HT_net khuat", StringComparison.OrdinalIgnoreCase))
				{
					return 0.92;
				}
				return 0.72;
			}
			return 1.05;
		}
		return 1.25;
	}

	private void oi4c5YivryY(object sender, RoutedEventArgs e)
	{
		xlHc5pgeLTo(bool_35: false);
	}

	private void dFoc5d5xrOB(object sender, RoutedEventArgs e)
	{
		xlHc5pgeLTo(bool_35: true);
	}

	private void xlHc5pgeLTo(bool bool_35)
	{
		try
		{
			StairLayout stairLayout2 = hO1cSnhc9D7();
			SLEcuSifGNB = StairDesignDataSerializer.zX3c4rrXUHh(stairLayout2);
			SBgcuVsuYrc(stairLayout2);
			TitleBlockOption titleBlockOption2 = ((Selector)Stair2DTitleBlockCombo)?.SelectedItem as TitleBlockOption;
			Stair2DDrawingResult drafting2DPage = PWDc5fQjIwP(stairLayout2, bool_35: true);
			object obj;
			if (stairLayout2 != null)
			{
				obj = stairLayout2.Rebar2D;
				if (obj != null)
				{
					goto IL_0056;
				}
			}
			else
			{
				obj = null;
			}
			obj = new Stair2DRebarConfig();
			goto IL_0056;
			IL_0056:
			Stair2DRebarConfig stair2DRebarConfig = (Stair2DRebarConfig)obj;
			string NA6hUEaGagK = ShopDrawingNamingHelper.WOFsN9rLANE(stair2DRebarConfig.StairName, "CT1");
			string drafting2DStoryName = (stair2DRebarConfig.BottomFloorName ?? "TẦNG 1") + " -> " + (stair2DRebarConfig.TopFloorName ?? "TẦNG 2");
			EPjcuwwScGQ.Drafting2DPage = drafting2DPage;
			EPjcuwwScGQ.Drafting2DViewOnly = bool_35;
			EPjcuwwScGQ.Drafting2DStairName = NA6hUEaGagK;
			EPjcuwwScGQ.Drafting2DDesignId = SLEcuSifGNB;
			EPjcuwwScGQ.Drafting2DStoryName = drafting2DStoryName;
			EPjcuwwScGQ.Drafting2DComponentCount = IyAcOe5KuPB?.AllRows?.FirstOrDefault((RebarScheduleRowItem r) => r != null && !r.IsGroupHeaderRow && !r.IsSubtotalRow)?.NumComps ?? 1;
			EPjcuwwScGQ.Drafting2DScheduleRows = IyAcOe5KuPB?.AllRows?.Where((RebarScheduleRowItem r) => r != null && !r.IsGroupHeaderRow && !r.IsSubtotalRow && string.Equals(ShopDrawingNamingHelper.WOFsN9rLANE(r.CompName, NA6hUEaGagK), NA6hUEaGagK, StringComparison.OrdinalIgnoreCase)).ToList();
			StairFamilyHandler ePjcuwwScGQ = EPjcuwwScGQ;
			object obj2;
			if (titleBlockOption2 != null)
			{
				obj2 = titleBlockOption2.TitleBlockSymbolId;
				if (obj2 != null)
				{
					goto IL_0168;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = ElementId.InvalidElementId;
			goto IL_0168;
			IL_0168:
			ePjcuwwScGQ.Drafting2DTitleBlockSymbolId = (ElementId)obj2;
			EPjcuwwScGQ.Drafting2DTargetSheetId = ((titleBlockOption2 != null && titleBlockOption2.IsExistingSheet) ? (titleBlockOption2.TargetSheetId ?? ElementId.InvalidElementId) : ElementId.InvalidElementId);
			EPjcuwwScGQ.ActionMode = StairFamilyHandlerAction.ExportDrafting2D;
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = (bool_35 ? "Đang tạo/cập nhật Drafting View 2D cầu thang trong Revit..." : "Đang tạo/cập nhật Drafting View và dàn lên Sheet Revit...");
			}
			q2VcuQ6yZjC.Raise();
		}
		catch (Exception ex)
		{
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Lỗi xuất bản vẽ 2D Revit: " + ex.Message;
			}
		}
	}

	private void zGvc5tfvfOx(ScheduleExportRequest scheduleExportRequest_0)
	{
		if (scheduleExportRequest_0 == null)
		{
			return;
		}
		try
		{
			StairLayout stairLayout2 = hO1cSnhc9D7();
			SLEcuSifGNB = StairDesignDataSerializer.zX3c4rrXUHh(stairLayout2);
			if (scheduleExportRequest_0.Rows == null || scheduleExportRequest_0.Rows.Count == 0)
			{
				SBgcuVsuYrc(stairLayout2);
				scheduleExportRequest_0.Rows = IyAcOe5KuPB.AllRows.ToList();
				if (scheduleExportRequest_0.CheckedComponentNames == null || scheduleExportRequest_0.CheckedComponentNames.Count == 0)
				{
					scheduleExportRequest_0.CheckedComponentNames = (from c in IyAcOe5KuPB.ComponentExportItems
						where c != null && c.IsChecked && !string.IsNullOrWhiteSpace(c.CompName)
						select c.CompName).ToList();
				}
			}
			TitleBlockOption titleBlockOption2 = ((Selector)Stair2DTitleBlockCombo)?.SelectedItem as TitleBlockOption;
			if (scheduleExportRequest_0.PlaceOnSheet && (titleBlockOption2 == null || titleBlockOption2.TitleBlockSymbolId == null || titleBlockOption2.TitleBlockSymbolId == ElementId.InvalidElementId) && iktcOVEuLeN?.ActiveUIDocument?.Document == null)
			{
				if (StatusFooter != null)
				{
					StatusFooter.StatusText = "Chưa mở dự án Revit.";
				}
				return;
			}
			double drafting2DFrameScale = ((wWPc1NyUQ3j == null || (double)wWPc1NyUQ3j.BaseScale <= 1.0) ? Math.Max(15.0, ((double?)PWDc5fQjIwP(stairLayout2, bool_35: true)?.BaseScale) ?? 25.0) : ((double)wWPc1NyUQ3j.BaseScale));
			EPjcuwwScGQ.Drafting2DStairName = ShopDrawingNamingHelper.WOFsN9rLANE(stairLayout2.Rebar2D?.StairName, "CT1");
			EPjcuwwScGQ.Drafting2DDesignId = SLEcuSifGNB;
			EPjcuwwScGQ.Drafting2DFrameScale = drafting2DFrameScale;
			EPjcuwwScGQ.Drafting2DPaperInnerWidthMm = ((titleBlockOption2 != null) ? Math.Max(200.0, titleBlockOption2.OuterWidthMm - titleBlockOption2.PadLeftMm - titleBlockOption2.PadRightMm) : 390.0);
			EPjcuwwScGQ.Drafting2DPaperInnerHeightMm = ((titleBlockOption2 == null) ? 277.0 : Math.Max(150.0, titleBlockOption2.OuterHeightMm - titleBlockOption2.PadBottomMm - titleBlockOption2.PadTopMm));
			EPjcuwwScGQ.Drafting2DPaperPadLeftMm = titleBlockOption2?.PadLeftMm ?? 20.0;
			EPjcuwwScGQ.Drafting2DPaperPadBottomMm = titleBlockOption2?.PadBottomMm ?? 10.0;
			StairFamilyHandler ePjcuwwScGQ = EPjcuwwScGQ;
			object obj;
			if (scheduleExportRequest_0.PlaceOnSheet)
			{
				if (titleBlockOption2 != null)
				{
					obj = titleBlockOption2.TitleBlockSymbolId;
					if (obj != null)
					{
						goto IL_0217;
					}
				}
				else
				{
					obj = null;
				}
				obj = ElementId.InvalidElementId;
			}
			else
			{
				obj = ElementId.InvalidElementId;
			}
			goto IL_0217;
			IL_0217:
			ePjcuwwScGQ.Drafting2DTitleBlockSymbolId = (ElementId)obj;
			EPjcuwwScGQ.Drafting2DTargetSheetId = ((!scheduleExportRequest_0.PlaceOnSheet || titleBlockOption2 == null || !titleBlockOption2.IsExistingSheet) ? ElementId.InvalidElementId : (titleBlockOption2.TargetSheetId ?? ElementId.InvalidElementId));
			EPjcuwwScGQ.ScheduleExportRequest = scheduleExportRequest_0;
			EPjcuwwScGQ.ActionMode = StairFamilyHandlerAction.ExportScheduleDrafting2D;
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = ((!scheduleExportRequest_0.PlaceOnSheet) ? "Đang xuất/cập nhật Drafting View Bảng thống kê thép cầu thang trong Revit..." : "Đang xuất/cập nhật Sheet Bảng thống kê thép cầu thang trong Revit...");
			}
			q2VcuQ6yZjC.Raise();
		}
		catch (Exception ex)
		{
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Lỗi xuất Bảng thống kê 2D Revit: " + ex.Message;
			}
		}
	}

	private void r8lc5zZx0Nw(int int_11)
	{
		bool flag = int_11 == 1 || int_11 == 2;
		if (LeftSidebarColumn != null)
		{
			LeftSidebarColumn.Width = (flag ? new GridLength(0.0) : new GridLength(345.0));
		}
		if (LeftSidebarGapColumn != null)
		{
			LeftSidebarGapColumn.Width = ((!flag) ? new GridLength(10.0) : new GridLength(0.0));
		}
		if (LeftSidebarScrollViewer != null)
		{
			((UIElement)LeftSidebarScrollViewer).Visibility = (flag ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
	}

	private void SBgcuVsuYrc(StairLayout stairLayout_0)
	{
		if (IyAcOe5KuPB == null)
		{
			return;
		}
		try
		{
			if (stairLayout_0 == null)
			{
				stairLayout_0 = hO1cSnhc9D7();
			}
			string text = (SLEcuSifGNB = StairDesignDataSerializer.zX3c4rrXUHh(stairLayout_0));
			object obj;
			if (stairLayout_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = stairLayout_0.Rebar2D;
				if (obj != null)
				{
					goto IL_003a;
				}
			}
			obj = new Stair2DRebarConfig();
			goto IL_003a;
			IL_003a:
			Stair2DRebarConfig stair2DRebarConfig = (Stair2DRebarConfig)obj;
			string g0thUoUenaS = ShopDrawingNamingHelper.WOFsN9rLANE(stair2DRebarConfig.StairName, "CT1");
			string text2 = (stair2DRebarConfig.BottomFloorName ?? "TẦNG 1") + " -> " + (stair2DRebarConfig.TopFloorName ?? "TẦNG 2");
			List<StairSectionData> list_ = StairSectionBuilder.BkMcq1dCxeS(stairLayout_0);
			StairRebarLayoutBuilder.sOmcaUvnjme(stairLayout_0, list_, out var list_2);
			List<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
			Dictionary<string, (string, string, int, List<RebarScheduleRowItem>)> dictionary = new Dictionary<string, (string, string, int, List<RebarScheduleRowItem>)>(StringComparer.OrdinalIgnoreCase);
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (list_2 != null && list_2.Count > 0)
			{
				foreach (IGrouping<string, StairRebarScheduleRow> item3 in from r in list_2
					group r by (!string.IsNullOrWhiteSpace(r.ComponentName)) ? r.ComponentName.Trim() : g0thUoUenaS)
				{
					string text3 = ShopDrawingNamingHelper.WOFsN9rLANE(item3.Key, g0thUoUenaS);
					List<StairRebarScheduleRow> list2 = item3.OrderBy((StairRebarScheduleRow r) => r.Mark).ToList();
					int num = Math.Max(1, list2.First().ComponentCount);
					string text4;
					if (string.IsNullOrWhiteSpace(text))
					{
						text4 = "STAIR:" + text3;
					}
					else
					{
						text4 = ((!string.Equals(text3, g0thUoUenaS, StringComparison.OrdinalIgnoreCase)) ? ("DESIGN:" + text.Trim() + "|" + text3) : ("DESIGN:" + text.Trim()));
					}
					hashSet.Add(text4);
					hashSet.Add(text3);
					List<RebarScheduleRowItem> list3 = new List<RebarScheduleRowItem>();
					RebarScheduleRowItem item = new RebarScheduleRowItem
					{
						IsGroupHeaderRow = true,
						CompName = text3,
						StoryName = text2,
						GroupTitle = $"CẤU KIỆN: {text3} (SL: {num}) - {text2}"
					};
					list.Add(item);
					list3.Add(item);
					foreach (StairRebarScheduleRow item4 in list2)
					{
						string shapeCode = RebarShapeFormatter.voDsZ1Ajtcs(item4.ShapeBlockName ?? "HT_01");
						List<int> list4 = item4.SegmentLengthsMm ?? new List<int>();
						string l1Text = ((list4.Count > 0 && list4[0] > 0) ? list4[0].ToString(CultureInfo.InvariantCulture) : "");
						string l2Text = ((list4.Count > 1 && list4[1] > 0) ? list4[1].ToString(CultureInfo.InvariantCulture) : "");
						string l3Text = ((list4.Count > 2 && list4[2] > 0) ? list4[2].ToString(CultureInfo.InvariantCulture) : "");
						string l4Text = ((list4.Count > 3 && list4[3] > 0) ? list4[3].ToString(CultureInfo.InvariantCulture) : "");
						string l5Text = ((list4.Count > 4 && list4[4] > 0) ? list4[4].ToString(CultureInfo.InvariantCulture) : "");
						string gocText = ((item4.AngleDeg <= 0) ? "" : $"{item4.AngleDeg}°");
						string text5 = item4.Mark.ToString(CultureInfo.InvariantCulture);
						RebarScheduleRowItem item2 = new RebarScheduleRowItem
						{
							CompName = text3,
							StoryName = text2,
							BarMark = text5,
							OriginBarMark = text5,
							OriginKey = ShopDomainSyncService.jDOsNQmQaB8(text3, text2, text5),
							ShapeCode = shapeCode,
							DiaMm = Math.Max(6, item4.DiameterMm),
							LengthMm = Math.Max(0, item4.LengthPerBarMm),
							NumComps = Math.Max(1, item4.ComponentCount),
							CountPerComp = Math.Max(1, item4.CountPerComponent),
							L1Text = l1Text,
							L2Text = l2Text,
							L3Text = l3Text,
							L4Text = l4Text,
							L5Text = l5Text,
							GocText = gocText,
							CustomSegmentLengthsMm = ((IEnumerable<int>)list4).Select((Func<int, double>)((int x) => x)).ToList(),
							CustomPreviewPoints = ((item4.PreviewPoints != null) ? ((IEnumerable<StairPlanPoint>)item4.PreviewPoints).Select((Func<StairPlanPoint, Point>)((StairPlanPoint p) =>
							{
								//IL_000c: Unknown result type (might be due to invalid IL or missing references)
								return new Point(p.X, p.Y);
							})).ToList() : new List<Point>())
						};
						list.Add(item2);
						list3.Add(item2);
					}
					dictionary[text4] = (text3, text2, num, list3);
				}
			}
			Document document = iktcOVEuLeN?.ActiveUIDocument?.Document;
			if (document != null)
			{
				ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(string.Empty, document, "STAIR");
				foreach (KeyValuePair<string, (string, string, int, List<RebarScheduleRowItem>)> item5 in dictionary)
				{
					ShopDomainSyncService.mSEsN7Lfwu8(shopDomainSyncState, item5.Key, item5.Value.Item1, item5.Value.Item2, item5.Value.Item3, item5.Value.Item4);
				}
				List<RebarScheduleRowItem> list5 = ShopDomainSyncService.bxwsNOIqdXy(shopDomainSyncState, hashSet);
				if (list5.Count > 0)
				{
					list.AddRange(list5);
				}
				ShopDomainSyncService.AG6sN0MK9ei(list, shopDomainSyncState.ScheduleOverrides);
				foreach (RebarScheduleRowItem item6 in list)
				{
					if (item6 != null)
					{
						item6.IsLoading = false;
					}
				}
				ShopDomainSyncService.txQsNhpcOuh(string.Empty, document, shopDomainSyncState);
			}
			IyAcOe5KuPB.Y4gsTtxB1Hs(list, "BẢNG THỐNG KÊ CỐT THÉP CẦU THANG", "TỔNG CỘNG KHỐI LƯỢNG THÉP CẦU THANG", "ThongKeThep_" + g0thUoUenaS + "_2D.xlsx");
		}
		catch (Exception ex)
		{
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Lỗi đồng bộ bảng thống kê thép cầu thang: " + ex.Message;
			}
		}
	}

	private void pXRcunChOqF(object sender, RoutedEventArgs e)
	{
		try
		{
			StairLayout vhuFOwTVNoCaN7jEGYxK_ = hO1cSnhc9D7();
			SBgcuVsuYrc(vhuFOwTVNoCaN7jEGYxK_);
			if (MainTabControl != null)
			{
				((Selector)MainTabControl).SelectedIndex = 2;
			}
		}
		catch (Exception ex)
		{
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Lỗi mở thống kê Excel: " + ex.Message;
			}
		}
	}

	private void uDPcusODPKp(object sender, RoutedEventArgs e)
	{
		try
		{
			StairLayout stairLayout2 = hO1cSnhc9D7();
			Stair2DDrawingResult vn0f4JcztE4H64RSLZQ2_ = PWDc5fQjIwP(stairLayout2, bool_35: true);
			Stair2DRebarConfig rebar2D = stairLayout2.Rebar2D;
			object obj;
			if (rebar2D != null)
			{
				obj = rebar2D.StairName;
				if (obj != null)
				{
					goto IL_0021;
				}
			}
			else
			{
				obj = null;
			}
			obj = "CT1";
			goto IL_0021;
			IL_0021:
			string statusText = Stair2DAutoCadExporter.hYmcKJlJ5Gs(vn0f4JcztE4H64RSLZQ2_, (string)obj);
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = statusText;
			}
		}
		catch (Exception ex)
		{
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Lỗi xuất AutoCAD: " + ex.Message;
			}
		}
	}

	private void PEHcuH7mGn2(object sender, RoutedEventArgs e)
	{
		try
		{
			MJFcuXB0Pul = false;
			Nwccu0vppkK = false;
			EPjcuwwScGQ.Layout = hO1cSnhc9D7();
			SLEcuSifGNB = StairDesignDataSerializer.zX3c4rrXUHh(EPjcuwwScGQ.Layout);
			EPjcuwwScGQ.ActionMode = StairFamilyHandlerAction.Generate3DRebar;
			bool flag = EPjcuwwScGQ.LastCreatedStairId != null && EPjcuwwScGQ.LastCreatedStairId != ElementId.InvalidElementId;
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = (flag ? "Đang vẽ/cập nhật cốt thép 3D trên cầu thang trong Revit..." : "Chọn đối tượng Stair Family (HT_Stair_...) trong Revit để vẽ thép 3D...");
			}
			if (!flag)
			{
				WindowState = WindowState.Minimized;
			}
			q2VcuQ6yZjC.Raise();
		}
		catch (Exception ex)
		{
			WindowState = WindowState.Normal;
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = "Lỗi vẽ thép 3D: " + ex.Message;
			}
		}
	}

	private static Point Add(Point a, Point b)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(a.X + b.X, a.Y + b.Y);
	}

	private static Point N20cuUeEDLw(Point point_21, Point point_22)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(point_21.X - point_22.X, point_21.Y - point_22.Y);
	}

	private static Point RN4cuLCGd8L(Point point_21, double double_19)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return new Point(point_21.X * double_19, point_21.Y * double_19);
	}


	static StairFamilyDesignerWindow()
	{
		kh9cONPlJon = System.Windows.Media.Color.FromRgb(214, 116, 60);
		S6scOcigN1E = System.Windows.Media.Color.FromRgb(120, 60, 24);
		tFncOTPTUUU = System.Windows.Media.Color.FromRgb(168, 88, 48);
		NyMcO3b3kdw = System.Windows.Media.Color.FromRgb(96, 46, 18);
		pmNcOPtqU1j = new System.Windows.Media.Color[10]
		{
			System.Windows.Media.Color.FromRgb(byte.MaxValue, 99, 71),
			System.Windows.Media.Color.FromRgb(30, 144, byte.MaxValue),
			System.Windows.Media.Color.FromRgb(50, 205, 50),
			System.Windows.Media.Color.FromRgb(byte.MaxValue, 215, 0),
			System.Windows.Media.Color.FromRgb(byte.MaxValue, 105, 180),
			System.Windows.Media.Color.FromRgb(0, 206, 209),
			System.Windows.Media.Color.FromRgb(byte.MaxValue, 140, 0),
			System.Windows.Media.Color.FromRgb(186, 85, 211),
			System.Windows.Media.Color.FromRgb(127, byte.MaxValue, 212),
			System.Windows.Media.Color.FromRgb(240, 128, 128)
		};
		IUbcOGXd9hf = LFtc5yHxx8v(byte.MaxValue, 85, 85);
		V4UcOhd1QFe = LFtc5yHxx8v(byte.MaxValue, 85, 85);
		T0BcOwZJLay = LFtc5yHxx8v(80, 225, 120);
		TVEcOQjkjFg = LFtc5yHxx8v(0, 210, 245);
		oxZcO6iSIAw = LFtc5yHxx8v(95, 195, 225);
		j5BcOrn9IdQ = LFtc5yHxx8v(145, 152, 170);
		z1NcOXPmmMx = LFtc5yHxx8v(245, 200, 75);
		hwucO0hsa5P = LFtc5yHxx8v(230, 234, 242);
		if4cO2J21xV = LFtc5yHxx8v(59, 89, 120);
		PS8cOfUIWVu = Ex1c5SbbvNC(175, 0, 230, 118);
		MGocOI59dNP = Ex1c5SbbvNC(26, 0, 230, 118);
		aI6cOyPfPyi = Ex1c5SbbvNC(80, 100, 110, 133);
		bfEcOSsRrcN = Ex1c5SbbvNC(90, 0, byte.MaxValue, 145);
		FtwcOWYSnvH = LFtc5yHxx8v(0, byte.MaxValue, 136);
		sZKcO8AIv2y = LFtc5yHxx8v(0, 238, byte.MaxValue);
		D8ucO5WCiZy = LFtc5yHxx8v(byte.MaxValue, byte.MaxValue, byte.MaxValue);
		NETcOubHNY0 = Ex1c5SbbvNC(225, 18, 24, 34);
		SY9cO1P1jnn = Yrjc5W4D8xQ(4.0, 2.0);
		GnQcO7GMb7y = Yrjc5W4D8xQ(6.0, 2.0, 1.5, 2.0);
		Tb7cOO8P9Hi = Yrjc5W4D8xQ(3.0, 3.0);
		fkocOqA8u4F = Yrjc5W4D8xQ(6.0, 4.0);
	}

	[CompilerGenerated]
	private void hx2cuCIxZoD()
	{
		SBgcuVsuYrc(hO1cSnhc9D7());
	}

	[CompilerGenerated]
	private void UurcuiuBjM2(IReadOnlyList<RebarScheduleRowItem> ireadOnlyList_0)
	{
		Document document = iktcOVEuLeN?.ActiveUIDocument?.Document;
		if (document != null)
		{
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(string.Empty, document, "STAIR");
			object obj;
			if (ireadOnlyList_0 != null)
			{
				obj = (ireadOnlyList_0 as IList<RebarScheduleRowItem>) ?? ireadOnlyList_0.ToList();
			}
			else
			{
				IList<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
				obj = list;
			}
			IList<RebarScheduleRowItem> ilist_ = (IList<RebarScheduleRowItem>)obj;
			shopDomainSyncState.ScheduleOverrides = ShopDomainSyncService.PcesN29V71f(ilist_, shopDomainSyncState.ScheduleOverrides);
			ShopDomainSyncService.txQsNhpcOuh(string.Empty, document, shopDomainSyncState);
		}
	}

	[CompilerGenerated]
	private void gvwcueQhWpM()
	{
		Document document = iktcOVEuLeN?.ActiveUIDocument?.Document;
		if (document != null)
		{
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(string.Empty, document, "STAIR");
			shopDomainSyncState.ScheduleOverrides?.Clear();
			ShopDomainSyncService.txQsNhpcOuh(string.Empty, document, shopDomainSyncState);
		}
		SBgcuVsuYrc(hO1cSnhc9D7());
	}

	[CompilerGenerated]
	private void RPpculeUwu8(Window window_0, ScheduleExportRequest scheduleExportRequest_0)
	{
		zGvc5tfvfOx(scheduleExportRequest_0);
	}

	[CompilerGenerated]
	private void qsecuMOdg1B(Window window_0)
	{
		IyAcOe5KuPB.ExportRevitScheduleDraftingCommand?.Execute(window_0);
	}

	[CompilerGenerated]
	private void PH1cu93N4O7(object? sender, EventArgs e)
	{
		O29c7pG7rFS.Stop();
		Calculate();
	}

	[CompilerGenerated]
	private void WY5cuxN5PBm(object? sender, EventArgs e)
	{
		VK8c7tl1Cr1.Stop();
		object mainTabControl = MainTabControl;
		if (mainTabControl != null && ((Selector)mainTabControl).SelectedIndex == 1)
		{
			ThFc5I38UGs(hO1cSnhc9D7());
			return;
		}
		object mainTabControl2 = MainTabControl;
		if (mainTabControl2 != null && ((Selector)mainTabControl2).SelectedIndex == 2)
		{
			SBgcuVsuYrc(hO1cSnhc9D7());
		}
	}

	[CompilerGenerated]
	private void NKEcumAGass(bool bool_35, string string_30)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			oeWcSxV0Lnp(bool_35, string_30);
		}));
	}

	[CompilerGenerated]
	private void oAvcuj12bDn(bool bool_35, string string_30)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			WindowState = WindowState.Normal;
			if (StatusFooter != null)
			{
				StatusFooter.StatusText = string_30;
			}
		}));
	}

	[CompilerGenerated]
	private void FQxcuNmK280(StairLayout stairLayout_0, string string_30)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			d2ncSiNqrdE(stairLayout_0, string_30);
		}));
	}

	[CompilerGenerated]
	private void F8icuc0ZmI4(StairImportedPlan stairImportedPlan_1, string string_30)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			MrqcSCUZG2E(stairImportedPlan_1, string_30);
		}));
	}

	[CompilerGenerated]
	private void APHcuTce446(List<Stair2DDcnSegment> list_14, string string_30)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			JpRc882goD9(list_14, string_30);
		}));
	}

	[CompilerGenerated]
	private bool qDtcu3aZ2uy(StairRawProfileSegment stairRawProfileSegment_0)
	{
		return LaucuqeVwbH.Contains(stairRawProfileSegment_0.Id);
	}

	[CompilerGenerated]
	private bool Y01cuZxmTVT(StairRawProfileSegment stairRawProfileSegment_0)
	{
		return LaucuqeVwbH.Contains(stairRawProfileSegment_0.Id);
	}

	[CompilerGenerated]
	private bool TOBcuPGYvwT(StairRawProfileSegment stairRawProfileSegment_0)
	{
		return LaucuqeVwbH.Contains(stairRawProfileSegment_0.Id);
	}

	[CompilerGenerated]
	private bool a5RcuJRT5Ag(PlanElementHandle planElementHandle_0)
	{
		if (planElementHandle_0 != null)
		{
			return string.Equals(planElementHandle_0.ElementKey, gGHc1XpfhrB, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	[CompilerGenerated]
	private bool B0EcuDM6C7m(StairRebarDefinition stairRebarDefinition_0)
	{
		if (stairRebarDefinition_0 != null)
		{
			return string.Equals(stairRebarDefinition_0.RebarKey, ONgc7uLyGI7, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	[CompilerGenerated]
	private bool frucubVWEtH(StairRebarDefinition stairRebarDefinition_0)
	{
		if (stairRebarDefinition_0 == null || !string.Equals(stairRebarDefinition_0.BlockKey, Iwbc716DwMr, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return string.Equals(stairRebarDefinition_0.OverrideKey, CkXcOR6xqC6, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool qg1cuv3GtCv(StairRebarDefinition stairRebarDefinition_0)
	{
		if (stairRebarDefinition_0 != null && string.Equals(stairRebarDefinition_0.BlockKey, Iwbc716DwMr, StringComparison.OrdinalIgnoreCase))
		{
			return stairRebarDefinition_0.Mark == H3bc77tXclu;
		}
		return false;
	}

	[CompilerGenerated]
	private bool f7WcuBmxww4(RebarTagPlacement rebarTagPlacement_1)
	{
		if (rebarTagPlacement_1 == null)
		{
			return false;
		}
		return string.Equals(rebarTagPlacement_1.TagKey, zBBc7HBAUp6, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool S09cuGXxgk9(Stair2DCustomTagItem stair2DCustomTagItem_0)
	{
		if (stair2DCustomTagItem_0 != null)
		{
			return string.Equals(stair2DCustomTagItem_0.TagKey, zBBc7HBAUp6, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	[CompilerGenerated]
	private void Ecncuhis3dg(object sender, RoutedEventArgs e)
	{
		pIpc8RVjXUZ(Stair2DViewFocusCombo, "SHEET");
	}

	internal static bool IygKDlrH6Bb7n4xYUraj()
	{
		return qjtOdNrHQCbhnEuo32Wd == null;
	}
}
