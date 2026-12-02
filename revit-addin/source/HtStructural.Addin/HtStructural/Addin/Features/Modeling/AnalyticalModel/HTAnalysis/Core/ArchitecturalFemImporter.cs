using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Threading;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class ArchitecturalFemImporter
{
	private sealed class VakkhKGQmZ6uGZnO35PL
	{
		[CompilerGenerated]
		private readonly List<string> FbOGQjBVyLN = new List<string>();

		[CompilerGenerated]
		private readonly List<double> BctGQNgpRWM = new List<double>();

		[CompilerGenerated]
		private readonly List<string> e2vGQcTfDOX = new List<string>();

		[CompilerGenerated]
		private readonly List<double> YRJGQTCA62k = new List<double>();

		private static object ytCdrNIATy4kAjhr9VeQ;

		public List<string> NamesX
		{
			[CompilerGenerated]
			get
			{
				return FbOGQjBVyLN;
			}
		}

		public List<double> CoordsX
		{
			[CompilerGenerated]
			get
			{
				return BctGQNgpRWM;
			}
		}

		public List<string> NamesY
		{
			[CompilerGenerated]
			get
			{
				return e2vGQcTfDOX;
			}
		}

		public List<double> CoordsY
		{
			[CompilerGenerated]
			get
			{
				return YRJGQTCA62k;
			}
		}

		internal static bool GLVjNFIA3OCZLc1VaQ2A()
		{
			return ytCdrNIATy4kAjhr9VeQ == null;
		}
	}

	private sealed class DWBjYFGQ3BO8soHeB39m
	{
		[CompilerGenerated]
		private int tcXGQZsykJG;

		[CompilerGenerated]
		private string g7dGQPhxUyQ = string.Empty;

		[CompilerGenerated]
		private double v2QGQRGtab8;

		[CompilerGenerated]
		private double LxVGQJh2Iw5;

		[CompilerGenerated]
		private bool QDZGQDZegTB;

		private static object UEK24iIAP6bTavW2h9y6;

		public int StoryIndex
		{
			[CompilerGenerated]
			get
			{
				return tcXGQZsykJG;
			}
			[CompilerGenerated]
			set
			{
				tcXGQZsykJG = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return g7dGQPhxUyQ;
			}
			[CompilerGenerated]
			set
			{
				g7dGQPhxUyQ = value;
			}
		}

		public double ElevationM
		{
			[CompilerGenerated]
			get
			{
				return v2QGQRGtab8;
			}
			[CompilerGenerated]
			set
			{
				v2QGQRGtab8 = value;
			}
		}

		public double StoryHeightM
		{
			[CompilerGenerated]
			get
			{
				return LxVGQJh2Iw5;
			}
			[CompilerGenerated]
			set
			{
				LxVGQJh2Iw5 = value;
			}
		}

		public bool IsBase
		{
			[CompilerGenerated]
			get
			{
				return QDZGQDZegTB;
			}
			[CompilerGenerated]
			set
			{
				QDZGQDZegTB = value;
			}
		}

		internal static bool LsXhtyIARis4kEGKHh2k()
		{
			return UEK24iIAP6bTavW2h9y6 == null;
		}
	}

	private sealed class NGplGNGQbRl3ic1QSIBF
	{
		[CompilerGenerated]
		private string kRfGQvuCorv = string.Empty;

		[CompilerGenerated]
		private double AgaGQBSJQLp;

		[CompilerGenerated]
		private double FMJGQGXs9kl;

		[CompilerGenerated]
		private string zZtGQhWwxOU = string.Empty;

		[CompilerGenerated]
		private string QsfGQwybhMc = string.Empty;

		[CompilerGenerated]
		private double OmeGQQLoivG;

		[CompilerGenerated]
		private double BBOGQ6EML7d;

		[CompilerGenerated]
		private double b1YGQr3kgAa;

		[CompilerGenerated]
		private string t4YGQXBlWEi = "Y";

		[CompilerGenerated]
		private string dQ5GQ0bjmTk = string.Empty;

		internal static object AKCeYyIADVspbFN4dnkJ;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return kRfGQvuCorv;
			}
			[CompilerGenerated]
			set
			{
				kRfGQvuCorv = value;
			}
		}

		public double X
		{
			[CompilerGenerated]
			get
			{
				return AgaGQBSJQLp;
			}
			[CompilerGenerated]
			set
			{
				AgaGQBSJQLp = value;
			}
		}

		public double Y
		{
			[CompilerGenerated]
			get
			{
				return FMJGQGXs9kl;
			}
			[CompilerGenerated]
			set
			{
				FMJGQGXs9kl = value;
			}
		}

		public string FromLevel
		{
			[CompilerGenerated]
			get
			{
				return zZtGQhWwxOU;
			}
			[CompilerGenerated]
			set
			{
				zZtGQhWwxOU = value;
			}
		}

		public string ToLevel
		{
			[CompilerGenerated]
			get
			{
				return QsfGQwybhMc;
			}
			[CompilerGenerated]
			set
			{
				QsfGQwybhMc = value;
			}
		}

		public double BMm
		{
			[CompilerGenerated]
			get
			{
				return OmeGQQLoivG;
			}
			[CompilerGenerated]
			set
			{
				OmeGQQLoivG = value;
			}
		}

		public double HMm
		{
			[CompilerGenerated]
			get
			{
				return BBOGQ6EML7d;
			}
			[CompilerGenerated]
			set
			{
				BBOGQ6EML7d = value;
			}
		}

		public double RotationDeg
		{
			[CompilerGenerated]
			get
			{
				return b1YGQr3kgAa;
			}
			[CompilerGenerated]
			set
			{
				b1YGQr3kgAa = value;
			}
		}

		public string WallDirection
		{
			[CompilerGenerated]
			get
			{
				return t4YGQXBlWEi;
			}
			[CompilerGenerated]
			set
			{
				t4YGQXBlWEi = value;
			}
		}

		public string SizingNote
		{
			[CompilerGenerated]
			get
			{
				return dQ5GQ0bjmTk;
			}
			[CompilerGenerated]
			set
			{
				dQ5GQ0bjmTk = value;
			}
		}

		internal static bool qKjDd0IAb5vRl3DWYNO0()
		{
			return AKCeYyIADVspbFN4dnkJ == null;
		}
	}

	private sealed class bnT8W8GQ2tYGUQw103nl
	{
		[CompilerGenerated]
		private string lMbGQffdaTE = string.Empty;

		[CompilerGenerated]
		private int AEkGQIm7C9R;

		[CompilerGenerated]
		private string DYaGQyBCCS1 = string.Empty;

		[CompilerGenerated]
		private string aCiGQS2kv5c = "primary";

		[CompilerGenerated]
		private double y2kGQW8C3Tf;

		[CompilerGenerated]
		private double v1RGQ853Q64;

		[CompilerGenerated]
		private double UMcGQ5VrgeO;

		[CompilerGenerated]
		private double ibuGQus8jJX;

		[CompilerGenerated]
		private double VteGQ1iCG2I;

		[CompilerGenerated]
		private double FoAGQ76dufk;

		[CompilerGenerated]
		private double paEGQOgEsFh;

		[CompilerGenerated]
		private string vpEGQq5JQOI = string.Empty;

		private static object IijJxNIABpKUX3RGn16J;

		public string LevelName
		{
			[CompilerGenerated]
			get
			{
				return lMbGQffdaTE;
			}
			[CompilerGenerated]
			set
			{
				lMbGQffdaTE = value;
			}
		}

		public int StoryIndex
		{
			[CompilerGenerated]
			get
			{
				return AEkGQIm7C9R;
			}
			[CompilerGenerated]
			set
			{
				AEkGQIm7C9R = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return DYaGQyBCCS1;
			}
			[CompilerGenerated]
			set
			{
				DYaGQyBCCS1 = value;
			}
		}

		public string Role
		{
			[CompilerGenerated]
			get
			{
				return aCiGQS2kv5c;
			}
			[CompilerGenerated]
			set
			{
				aCiGQS2kv5c = value;
			}
		}

		public double X1
		{
			[CompilerGenerated]
			get
			{
				return y2kGQW8C3Tf;
			}
			[CompilerGenerated]
			set
			{
				y2kGQW8C3Tf = value;
			}
		}

		public double Y1
		{
			[CompilerGenerated]
			get
			{
				return v1RGQ853Q64;
			}
			[CompilerGenerated]
			set
			{
				v1RGQ853Q64 = value;
			}
		}

		public double X2
		{
			[CompilerGenerated]
			get
			{
				return UMcGQ5VrgeO;
			}
			[CompilerGenerated]
			set
			{
				UMcGQ5VrgeO = value;
			}
		}

		public double Y2
		{
			[CompilerGenerated]
			get
			{
				return ibuGQus8jJX;
			}
			[CompilerGenerated]
			set
			{
				ibuGQus8jJX = value;
			}
		}

		public double LengthM
		{
			[CompilerGenerated]
			get
			{
				return VteGQ1iCG2I;
			}
			[CompilerGenerated]
			set
			{
				VteGQ1iCG2I = value;
			}
		}

		public double BMm
		{
			[CompilerGenerated]
			get
			{
				return FoAGQ76dufk;
			}
			[CompilerGenerated]
			set
			{
				FoAGQ76dufk = value;
			}
		}

		public double HMm
		{
			[CompilerGenerated]
			get
			{
				return paEGQOgEsFh;
			}
			[CompilerGenerated]
			set
			{
				paEGQOgEsFh = value;
			}
		}

		public string SizingNote
		{
			[CompilerGenerated]
			get
			{
				return vpEGQq5JQOI;
			}
			[CompilerGenerated]
			set
			{
				vpEGQq5JQOI = value;
			}
		}

		internal static bool wZgnTHIAGnhEhdnHHKjj()
		{
			return IijJxNIABpKUX3RGn16J == null;
		}
	}

	private sealed class lEbTJcGQgWDAPlGcFF7D
	{
		[CompilerGenerated]
		private string BrQGQaN0deK = string.Empty;

		[CompilerGenerated]
		private string zWeGQKRShQi = string.Empty;

		[CompilerGenerated]
		private string BmYGQEFX1rf = string.Empty;

		[CompilerGenerated]
		private readonly List<HtVec> cnSGQ4lwjla = new List<HtVec>();

		[CompilerGenerated]
		private double nsrGQoAr9Ry;

		[CompilerGenerated]
		private double AXHGQkSB37P;

		[CompilerGenerated]
		private double Bt6GQA0qpOu;

		[CompilerGenerated]
		private string ffRGQFZgCEE = string.Empty;

		internal static object I0otAXIAwhNXBgGsZHF9;

		public string LevelName
		{
			[CompilerGenerated]
			get
			{
				return BrQGQaN0deK;
			}
			[CompilerGenerated]
			set
			{
				BrQGQaN0deK = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return zWeGQKRShQi;
			}
			[CompilerGenerated]
			set
			{
				zWeGQKRShQi = value;
			}
		}

		public string RoomType
		{
			[CompilerGenerated]
			get
			{
				return BmYGQEFX1rf;
			}
			[CompilerGenerated]
			set
			{
				BmYGQEFX1rf = value;
			}
		}

		public List<HtVec> Polygon
		{
			[CompilerGenerated]
			get
			{
				return cnSGQ4lwjla;
			}
		}

		public double AreaM2
		{
			[CompilerGenerated]
			get
			{
				return nsrGQoAr9Ry;
			}
			[CompilerGenerated]
			set
			{
				nsrGQoAr9Ry = value;
			}
		}

		public double SdlKnM2
		{
			[CompilerGenerated]
			get
			{
				return AXHGQkSB37P;
			}
			[CompilerGenerated]
			set
			{
				AXHGQkSB37P = value;
			}
		}

		public double LiveKnM2
		{
			[CompilerGenerated]
			get
			{
				return Bt6GQA0qpOu;
			}
			[CompilerGenerated]
			set
			{
				Bt6GQA0qpOu = value;
			}
		}

		public string Note
		{
			[CompilerGenerated]
			get
			{
				return ffRGQFZgCEE;
			}
			[CompilerGenerated]
			set
			{
				ffRGQFZgCEE = value;
			}
		}

		internal static bool GIssoAIAQF7cJuLjUHHH()
		{
			return I0otAXIAwhNXBgGsZHF9 == null;
		}
	}

	private sealed class ipr5ZsGQYYvl9K3Dbaf2
	{
		[CompilerGenerated]
		private string JRYGQdfVXn0 = string.Empty;

		[CompilerGenerated]
		private int mWqGQpubh28;

		[CompilerGenerated]
		private string TUpGQta63PY = string.Empty;

		[CompilerGenerated]
		private readonly List<HtVec> aBBGQzvC15V = new List<HtVec>();

		[CompilerGenerated]
		private double G41G6VP7yIZ;

		[CompilerGenerated]
		private double cmQG6nOcuFn;

		[CompilerGenerated]
		private string a02G6sWE2th = string.Empty;

		[CompilerGenerated]
		private double iZ8G6HBmsxw;

		[CompilerGenerated]
		private double exBG6U4enCS;

		[CompilerGenerated]
		private double QXCG6L9x04N;

		[CompilerGenerated]
		private string p3sG6CudFOc = string.Empty;

		[CompilerGenerated]
		private readonly List<WSMqmiG6eunJ3srIZ3lB> TYCG6iLFe6j = new List<WSMqmiG6eunJ3srIZ3lB>();

		internal static object v8IhHRIArskZkENDwBur;

		public string LevelName
		{
			[CompilerGenerated]
			get
			{
				return JRYGQdfVXn0;
			}
			[CompilerGenerated]
			set
			{
				JRYGQdfVXn0 = value;
			}
		}

		public int StoryIndex
		{
			[CompilerGenerated]
			get
			{
				return mWqGQpubh28;
			}
			[CompilerGenerated]
			set
			{
				mWqGQpubh28 = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return TUpGQta63PY;
			}
			[CompilerGenerated]
			set
			{
				TUpGQta63PY = value;
			}
		}

		public List<HtVec> Boundary
		{
			[CompilerGenerated]
			get
			{
				return aBBGQzvC15V;
			}
		}

		public double AreaM2
		{
			[CompilerGenerated]
			get
			{
				return G41G6VP7yIZ;
			}
			[CompilerGenerated]
			set
			{
				G41G6VP7yIZ = value;
			}
		}

		public double ThicknessMm
		{
			[CompilerGenerated]
			get
			{
				return cmQG6nOcuFn;
			}
			[CompilerGenerated]
			set
			{
				cmQG6nOcuFn = value;
			}
		}

		public string RoomType
		{
			[CompilerGenerated]
			get
			{
				return a02G6sWE2th;
			}
			[CompilerGenerated]
			set
			{
				a02G6sWE2th = value;
			}
		}

		public double SdlKnM2
		{
			[CompilerGenerated]
			get
			{
				return iZ8G6HBmsxw;
			}
			[CompilerGenerated]
			set
			{
				iZ8G6HBmsxw = value;
			}
		}

		public double LiveKnM2
		{
			[CompilerGenerated]
			get
			{
				return exBG6U4enCS;
			}
			[CompilerGenerated]
			set
			{
				exBG6U4enCS = value;
			}
		}

		public double PartitionWallKnM2
		{
			[CompilerGenerated]
			get
			{
				return QXCG6L9x04N;
			}
			[CompilerGenerated]
			set
			{
				QXCG6L9x04N = value;
			}
		}

		public string LoadNote
		{
			[CompilerGenerated]
			get
			{
				return p3sG6CudFOc;
			}
			[CompilerGenerated]
			set
			{
				p3sG6CudFOc = value;
			}
		}

		public List<WSMqmiG6eunJ3srIZ3lB> Holes
		{
			[CompilerGenerated]
			get
			{
				return TYCG6iLFe6j;
			}
		}

		internal static bool dGUos1IAXNxL7blDI5Lk()
		{
			return v8IhHRIArskZkENDwBur == null;
		}
	}

	private sealed class WSMqmiG6eunJ3srIZ3lB
	{
		[CompilerGenerated]
		private string aJ8G6lxyy50 = string.Empty;

		[CompilerGenerated]
		private string gatG6MsAOJg = string.Empty;

		[CompilerGenerated]
		private string D2AG69DOClr = "void";

		[CompilerGenerated]
		private readonly List<HtVec> Y74G6xT1xGU = new List<HtVec>();

		[CompilerGenerated]
		private double cUtG6m5UdpS;

		[CompilerGenerated]
		private bool RmSG6j2Httc;

		internal static object fm3y8BIA2cDmEExShmT9;

		public string LevelName
		{
			[CompilerGenerated]
			get
			{
				return aJ8G6lxyy50;
			}
			[CompilerGenerated]
			set
			{
				aJ8G6lxyy50 = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return gatG6MsAOJg;
			}
			[CompilerGenerated]
			set
			{
				gatG6MsAOJg = value;
			}
		}

		public string Kind
		{
			[CompilerGenerated]
			get
			{
				return D2AG69DOClr;
			}
			[CompilerGenerated]
			set
			{
				D2AG69DOClr = value;
			}
		}

		public List<HtVec> Polygon
		{
			[CompilerGenerated]
			get
			{
				return Y74G6xT1xGU;
			}
		}

		public double AreaM2
		{
			[CompilerGenerated]
			get
			{
				return cUtG6m5UdpS;
			}
			[CompilerGenerated]
			set
			{
				cUtG6m5UdpS = value;
			}
		}

		public bool MatchedHostSlab
		{
			[CompilerGenerated]
			get
			{
				return RmSG6j2Httc;
			}
			[CompilerGenerated]
			set
			{
				RmSG6j2Httc = value;
			}
		}

		internal static bool bbPccOIAfNAOAUodSHcU()
		{
			return fm3y8BIA2cDmEExShmT9 == null;
		}
	}

	private sealed class p7Smj1G6NKXM5gkrStIW
	{
		[CompilerGenerated]
		private string eTdG6car6TW = string.Empty;

		[CompilerGenerated]
		private string AFdG6T1nNqI = string.Empty;

		[CompilerGenerated]
		private bnT8W8GQ2tYGUQw103nl? tTpG63wUENs;

		[CompilerGenerated]
		private double? NBdG6Z9X7SF;

		[CompilerGenerated]
		private double? ygoG6PTFQM5;

		[CompilerGenerated]
		private double? UqjG6R5UZ3H;

		[CompilerGenerated]
		private double? hbWG6JqhpKu;

		[CompilerGenerated]
		private string NdoG6DYMo8n = "brick_100";

		[CompilerGenerated]
		private double Yk9G6bxx3XP;

		[CompilerGenerated]
		private double W35G6vfMho2;

		[CompilerGenerated]
		private double xHDG6BGOxAK;

		[CompilerGenerated]
		private double jk6G6GfpQYo;

		[CompilerGenerated]
		private double TdZG6hA6xWr;

		[CompilerGenerated]
		private double UMYG6wdL34C;

		[CompilerGenerated]
		private bool lCyG6QsH2Ay;

		[CompilerGenerated]
		private bool AEwG66lu2NS = true;

		[CompilerGenerated]
		private double cN3G6r7wbmo;

		[CompilerGenerated]
		private double v8KG6Xb7A1h = 1.0;

		[CompilerGenerated]
		private string bZAG60k3VP1 = string.Empty;

		internal static object MLw5aFIAyJv2JEcx6WGr;

		public string LevelName
		{
			[CompilerGenerated]
			get
			{
				return eTdG6car6TW;
			}
			[CompilerGenerated]
			set
			{
				eTdG6car6TW = value;
			}
		}

		public string TargetBeamQuery
		{
			[CompilerGenerated]
			get
			{
				return AFdG6T1nNqI;
			}
			[CompilerGenerated]
			set
			{
				AFdG6T1nNqI = value;
			}
		}

		public bnT8W8GQ2tYGUQw103nl? MatchedBeam
		{
			[CompilerGenerated]
			get
			{
				return tTpG63wUENs;
			}
			[CompilerGenerated]
			set
			{
				tTpG63wUENs = value;
			}
		}

		public double? X1
		{
			[CompilerGenerated]
			get
			{
				return NBdG6Z9X7SF;
			}
			[CompilerGenerated]
			set
			{
				NBdG6Z9X7SF = value;
			}
		}

		public double? Y1
		{
			[CompilerGenerated]
			get
			{
				return ygoG6PTFQM5;
			}
			[CompilerGenerated]
			set
			{
				ygoG6PTFQM5 = value;
			}
		}

		public double? X2
		{
			[CompilerGenerated]
			get
			{
				return UqjG6R5UZ3H;
			}
			[CompilerGenerated]
			set
			{
				UqjG6R5UZ3H = value;
			}
		}

		public double? Y2
		{
			[CompilerGenerated]
			get
			{
				return hbWG6JqhpKu;
			}
			[CompilerGenerated]
			set
			{
				hbWG6JqhpKu = value;
			}
		}

		public string WallType
		{
			[CompilerGenerated]
			get
			{
				return NdoG6DYMo8n;
			}
			[CompilerGenerated]
			set
			{
				NdoG6DYMo8n = value;
			}
		}

		public double QUnitKnM2
		{
			[CompilerGenerated]
			get
			{
				return Yk9G6bxx3XP;
			}
			[CompilerGenerated]
			set
			{
				Yk9G6bxx3XP = value;
			}
		}

		public double HStoryM
		{
			[CompilerGenerated]
			get
			{
				return W35G6vfMho2;
			}
			[CompilerGenerated]
			set
			{
				W35G6vfMho2 = value;
			}
		}

		public double HBeamM
		{
			[CompilerGenerated]
			get
			{
				return xHDG6BGOxAK;
			}
			[CompilerGenerated]
			set
			{
				xHDG6BGOxAK = value;
			}
		}

		public double HNetM
		{
			[CompilerGenerated]
			get
			{
				return jk6G6GfpQYo;
			}
			[CompilerGenerated]
			set
			{
				jk6G6GfpQYo = value;
			}
		}

		public double OpeningRatio
		{
			[CompilerGenerated]
			get
			{
				return TdZG6hA6xWr;
			}
			[CompilerGenerated]
			set
			{
				TdZG6hA6xWr = value;
			}
		}

		public double QNetKnM
		{
			[CompilerGenerated]
			get
			{
				return UMYG6wdL34C;
			}
			[CompilerGenerated]
			set
			{
				UMYG6wdL34C = value;
			}
		}

		public bool IsPartial
		{
			[CompilerGenerated]
			get
			{
				return lCyG6QsH2Ay;
			}
			[CompilerGenerated]
			set
			{
				lCyG6QsH2Ay = value;
			}
		}

		public bool IsRelative
		{
			[CompilerGenerated]
			get
			{
				return AEwG66lu2NS;
			}
			[CompilerGenerated]
			set
			{
				AEwG66lu2NS = value;
			}
		}

		public double Dist1
		{
			[CompilerGenerated]
			get
			{
				return cN3G6r7wbmo;
			}
			[CompilerGenerated]
			set
			{
				cN3G6r7wbmo = value;
			}
		}

		public double Dist2
		{
			[CompilerGenerated]
			get
			{
				return v8KG6Xb7A1h;
			}
			[CompilerGenerated]
			set
			{
				v8KG6Xb7A1h = value;
			}
		}

		public string Breakdown
		{
			[CompilerGenerated]
			get
			{
				return bZAG60k3VP1;
			}
			[CompilerGenerated]
			set
			{
				bZAG60k3VP1 = value;
			}
		}

		internal static bool JYedaVIASu7BWCl2nFvv()
		{
			return MLw5aFIAyJv2JEcx6WGr == null;
		}
	}

	private sealed class akYCubG625vGwhnWnCFX
	{
		[CompilerGenerated]
		private string Mc6G6fEx5yS = string.Empty;

		[CompilerGenerated]
		private string LOeG6IZlxBD = string.Empty;

		[CompilerGenerated]
		private ipr5ZsGQYYvl9K3Dbaf2? yeGG6y28UXl;

		[CompilerGenerated]
		private double? n9oG6S7dYga;

		[CompilerGenerated]
		private double? X0ZG6WisyDe;

		[CompilerGenerated]
		private string h6qG68Ya8NM = "brick_100";

		[CompilerGenerated]
		private double onFG65isAPN;

		[CompilerGenerated]
		private double os2G6uuij1P;

		[CompilerGenerated]
		private double TVaG613tjIo;

		[CompilerGenerated]
		private double aHYG67rs19q;

		[CompilerGenerated]
		private double CySG6OgcNnp;

		[CompilerGenerated]
		private double eoZG6qtFXjR;

		[CompilerGenerated]
		private string EkjG6g3R6OE = string.Empty;

		internal static object CuvsLHIA8T8YA0p2oSFf;

		public string LevelName
		{
			[CompilerGenerated]
			get
			{
				return Mc6G6fEx5yS;
			}
			[CompilerGenerated]
			set
			{
				Mc6G6fEx5yS = value;
			}
		}

		public string TargetSlabQuery
		{
			[CompilerGenerated]
			get
			{
				return LOeG6IZlxBD;
			}
			[CompilerGenerated]
			set
			{
				LOeG6IZlxBD = value;
			}
		}

		public ipr5ZsGQYYvl9K3Dbaf2? MatchedSlab
		{
			[CompilerGenerated]
			get
			{
				return yeGG6y28UXl;
			}
			[CompilerGenerated]
			set
			{
				yeGG6y28UXl = value;
			}
		}

		public double? XP
		{
			[CompilerGenerated]
			get
			{
				return n9oG6S7dYga;
			}
			[CompilerGenerated]
			set
			{
				n9oG6S7dYga = value;
			}
		}

		public double? YP
		{
			[CompilerGenerated]
			get
			{
				return X0ZG6WisyDe;
			}
			[CompilerGenerated]
			set
			{
				X0ZG6WisyDe = value;
			}
		}

		public string WallType
		{
			[CompilerGenerated]
			get
			{
				return h6qG68Ya8NM;
			}
			[CompilerGenerated]
			set
			{
				h6qG68Ya8NM = value;
			}
		}

		public double LengthM
		{
			[CompilerGenerated]
			get
			{
				return onFG65isAPN;
			}
			[CompilerGenerated]
			set
			{
				onFG65isAPN = value;
			}
		}

		public double HNetM
		{
			[CompilerGenerated]
			get
			{
				return os2G6uuij1P;
			}
			[CompilerGenerated]
			set
			{
				os2G6uuij1P = value;
			}
		}

		public double OpeningRatio
		{
			[CompilerGenerated]
			get
			{
				return TVaG613tjIo;
			}
			[CompilerGenerated]
			set
			{
				TVaG613tjIo = value;
			}
		}

		public double TotalWeightKn
		{
			[CompilerGenerated]
			get
			{
				return aHYG67rs19q;
			}
			[CompilerGenerated]
			set
			{
				aHYG67rs19q = value;
			}
		}

		public double ZoneAreaM2
		{
			[CompilerGenerated]
			get
			{
				return CySG6OgcNnp;
			}
			[CompilerGenerated]
			set
			{
				CySG6OgcNnp = value;
			}
		}

		public double QEqKnM2
		{
			[CompilerGenerated]
			get
			{
				return eoZG6qtFXjR;
			}
			[CompilerGenerated]
			set
			{
				eoZG6qtFXjR = value;
			}
		}

		public string Breakdown
		{
			[CompilerGenerated]
			get
			{
				return EkjG6g3R6OE;
			}
			[CompilerGenerated]
			set
			{
				EkjG6g3R6OE = value;
			}
		}

		internal static bool g25dBMIA5dET5aBdU37B()
		{
			return CuvsLHIA8T8YA0p2oSFf == null;
		}
	}

	private sealed class yZ5RUyG6ach7Skvuh6hg
	{
		[CompilerGenerated]
		private string tUvG6KnMQDy = string.Empty;

		[CompilerGenerated]
		private string ELNG6ERNKhx = string.Empty;

		[CompilerGenerated]
		private string vf4G64CaSJ2 = string.Empty;

		[CompilerGenerated]
		private bnT8W8GQ2tYGUQw103nl? FAfG6olMKMO;

		[CompilerGenerated]
		private double? hRCG6kCUO1x;

		[CompilerGenerated]
		private double? gxhG6AFF1Vs;

		[CompilerGenerated]
		private double? QFEG6FiKo9Z;

		[CompilerGenerated]
		private double? WX8G6YKG8ta;

		[CompilerGenerated]
		private double jyhG6dh7ecb;

		[CompilerGenerated]
		private double UgtG6pe2jKs;

		[CompilerGenerated]
		private bool Q37G6tR7FEt;

		[CompilerGenerated]
		private bool v6aG6zQH79t = true;

		[CompilerGenerated]
		private double snOGrV6qo9s;

		[CompilerGenerated]
		private double VERGrnlAgRn = 1.0;

		[CompilerGenerated]
		private string reOGrsO0vHr = string.Empty;

		internal static object tVutciIA1MDKTarkbM4K;

		public string LevelName
		{
			[CompilerGenerated]
			get
			{
				return tUvG6KnMQDy;
			}
			[CompilerGenerated]
			set
			{
				tUvG6KnMQDy = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return ELNG6ERNKhx;
			}
			[CompilerGenerated]
			set
			{
				ELNG6ERNKhx = value;
			}
		}

		public string TargetBeamQuery
		{
			[CompilerGenerated]
			get
			{
				return vf4G64CaSJ2;
			}
			[CompilerGenerated]
			set
			{
				vf4G64CaSJ2 = value;
			}
		}

		public bnT8W8GQ2tYGUQw103nl? MatchedBeam
		{
			[CompilerGenerated]
			get
			{
				return FAfG6olMKMO;
			}
			[CompilerGenerated]
			set
			{
				FAfG6olMKMO = value;
			}
		}

		public double? X1
		{
			[CompilerGenerated]
			get
			{
				return hRCG6kCUO1x;
			}
			[CompilerGenerated]
			set
			{
				hRCG6kCUO1x = value;
			}
		}

		public double? Y1
		{
			[CompilerGenerated]
			get
			{
				return gxhG6AFF1Vs;
			}
			[CompilerGenerated]
			set
			{
				gxhG6AFF1Vs = value;
			}
		}

		public double? X2
		{
			[CompilerGenerated]
			get
			{
				return QFEG6FiKo9Z;
			}
			[CompilerGenerated]
			set
			{
				QFEG6FiKo9Z = value;
			}
		}

		public double? Y2
		{
			[CompilerGenerated]
			get
			{
				return WX8G6YKG8ta;
			}
			[CompilerGenerated]
			set
			{
				WX8G6YKG8ta = value;
			}
		}

		public double DeadLineKnM
		{
			[CompilerGenerated]
			get
			{
				return jyhG6dh7ecb;
			}
			[CompilerGenerated]
			set
			{
				jyhG6dh7ecb = value;
			}
		}

		public double LiveLineKnM
		{
			[CompilerGenerated]
			get
			{
				return UgtG6pe2jKs;
			}
			[CompilerGenerated]
			set
			{
				UgtG6pe2jKs = value;
			}
		}

		public bool IsPartial
		{
			[CompilerGenerated]
			get
			{
				return Q37G6tR7FEt;
			}
			[CompilerGenerated]
			set
			{
				Q37G6tR7FEt = value;
			}
		}

		public bool IsRelative
		{
			[CompilerGenerated]
			get
			{
				return v6aG6zQH79t;
			}
			[CompilerGenerated]
			set
			{
				v6aG6zQH79t = value;
			}
		}

		public double Dist1
		{
			[CompilerGenerated]
			get
			{
				return snOGrV6qo9s;
			}
			[CompilerGenerated]
			set
			{
				snOGrV6qo9s = value;
			}
		}

		public double Dist2
		{
			[CompilerGenerated]
			get
			{
				return VERGrnlAgRn;
			}
			[CompilerGenerated]
			set
			{
				VERGrnlAgRn = value;
			}
		}

		public string Breakdown
		{
			[CompilerGenerated]
			get
			{
				return reOGrsO0vHr;
			}
			[CompilerGenerated]
			set
			{
				reOGrsO0vHr = value;
			}
		}

		internal static bool rIXdNBIA7TeA63G61jDV()
		{
			return tVutciIA1MDKTarkbM4K == null;
		}
	}

	private sealed class ernry6GrHuHLpMWP7Syh
	{
		[CompilerGenerated]
		private string YasGrUdPlFc = "Du an Kien truc -> FEM";

		[CompilerGenerated]
		private string kLPGrLcwnvi = "B25";

		[CompilerGenerated]
		private string HCuGrC5ZHTi = "C2";

		[CompilerGenerated]
		private bool n8qGri3gELa;

		[CompilerGenerated]
		private readonly VakkhKGQmZ6uGZnO35PL Q6FGreeanaS = new VakkhKGQmZ6uGZnO35PL();

		[CompilerGenerated]
		private readonly List<DWBjYFGQ3BO8soHeB39m> N6VGrlL5CWX = new List<DWBjYFGQ3BO8soHeB39m>();

		[CompilerGenerated]
		private readonly List<NGplGNGQbRl3ic1QSIBF> PyoGrMreJrs = new List<NGplGNGQbRl3ic1QSIBF>();

		[CompilerGenerated]
		private readonly List<bnT8W8GQ2tYGUQw103nl> Wi9Gr9aZiY8 = new List<bnT8W8GQ2tYGUQw103nl>();

		[CompilerGenerated]
		private readonly List<ipr5ZsGQYYvl9K3Dbaf2> yZ3GrxNHZqX = new List<ipr5ZsGQYYvl9K3Dbaf2>();

		[CompilerGenerated]
		private readonly List<WSMqmiG6eunJ3srIZ3lB> Hp5GrmJts0s = new List<WSMqmiG6eunJ3srIZ3lB>();

		[CompilerGenerated]
		private readonly List<lEbTJcGQgWDAPlGcFF7D> rT8Grjf98sy = new List<lEbTJcGQgWDAPlGcFF7D>();

		[CompilerGenerated]
		private readonly List<p7Smj1G6NKXM5gkrStIW> OMsGrNC1Swa = new List<p7Smj1G6NKXM5gkrStIW>();

		[CompilerGenerated]
		private readonly List<akYCubG625vGwhnWnCFX> TbOGrcGEoMA = new List<akYCubG625vGwhnWnCFX>();

		[CompilerGenerated]
		private readonly List<yZ5RUyG6ach7Skvuh6hg> FiXGrTwwRE3 = new List<yZ5RUyG6ach7Skvuh6hg>();

		[CompilerGenerated]
		private readonly List<string> d4vGr3C5lok = new List<string>();

		[CompilerGenerated]
		private readonly List<string> YUgGrZBwc4h = new List<string>();

		internal static object hZwdocIAqdeB0eV5xyG6;

		public string ProjectName
		{
			[CompilerGenerated]
			get
			{
				return YasGrUdPlFc;
			}
			[CompilerGenerated]
			set
			{
				YasGrUdPlFc = value;
			}
		}

		public string ConcreteGrade
		{
			[CompilerGenerated]
			get
			{
				return kLPGrLcwnvi;
			}
			[CompilerGenerated]
			set
			{
				kLPGrLcwnvi = value;
			}
		}

		public string ConsequenceClass
		{
			[CompilerGenerated]
			get
			{
				return HCuGrC5ZHTi;
			}
			[CompilerGenerated]
			set
			{
				HCuGrC5ZHTi = value;
			}
		}

		public bool IncludeWindCases
		{
			[CompilerGenerated]
			get
			{
				return n8qGri3gELa;
			}
			[CompilerGenerated]
			set
			{
				n8qGri3gELa = value;
			}
		}

		public VakkhKGQmZ6uGZnO35PL Grids
		{
			[CompilerGenerated]
			get
			{
				return Q6FGreeanaS;
			}
		}

		public List<DWBjYFGQ3BO8soHeB39m> Stories
		{
			[CompilerGenerated]
			get
			{
				return N6VGrlL5CWX;
			}
		}

		public List<NGplGNGQbRl3ic1QSIBF> Columns
		{
			[CompilerGenerated]
			get
			{
				return PyoGrMreJrs;
			}
		}

		public List<bnT8W8GQ2tYGUQw103nl> Beams
		{
			[CompilerGenerated]
			get
			{
				return Wi9Gr9aZiY8;
			}
		}

		public List<ipr5ZsGQYYvl9K3Dbaf2> Slabs
		{
			[CompilerGenerated]
			get
			{
				return yZ3GrxNHZqX;
			}
		}

		public List<WSMqmiG6eunJ3srIZ3lB> Openings
		{
			[CompilerGenerated]
			get
			{
				return Hp5GrmJts0s;
			}
		}

		public List<lEbTJcGQgWDAPlGcFF7D> RoomZones
		{
			[CompilerGenerated]
			get
			{
				return rT8Grjf98sy;
			}
		}

		public List<p7Smj1G6NKXM5gkrStIW> WallLoads
		{
			[CompilerGenerated]
			get
			{
				return OMsGrNC1Swa;
			}
		}

		public List<akYCubG625vGwhnWnCFX> Partitions
		{
			[CompilerGenerated]
			get
			{
				return TbOGrcGEoMA;
			}
		}

		public List<yZ5RUyG6ach7Skvuh6hg> Stairs
		{
			[CompilerGenerated]
			get
			{
				return FiXGrTwwRE3;
			}
		}

		public List<string> Errors
		{
			[CompilerGenerated]
			get
			{
				return d4vGr3C5lok;
			}
		}

		public List<string> Warnings
		{
			[CompilerGenerated]
			get
			{
				return YUgGrZBwc4h;
			}
		}

		internal static bool UkgsJdIAgsAtMZ8rWgFD()
		{
			return hZwdocIAqdeB0eV5xyG6 == null;
		}
	}

	private static readonly List<FloorUsageLoadPreset> zKPNaYv4y36;

	private static readonly List<WallLoadPreset> p9KNadcxZpn;

	internal static object zKq0Sm6dBZOKBVEkgM8P;

	public static IReadOnlyList<FloorUsageLoadPreset> t1eNgY4bWwN()
	{
		return zKPNaYv4y36;
	}

	public static IReadOnlyList<WallLoadPreset> vGHNgdvSDxV()
	{
		return p9KNadcxZpn;
	}

	public static FloorUsageLoadPreset? qmqNgpWnRGf(string? string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		string text = kgDNaaucNEi(string_0);
		if (!string.IsNullOrEmpty(text))
		{
			int num = 0;
			FloorUsageLoadPreset floorUsageLoadPreset;
			while (true)
			{
				if (num >= zKPNaYv4y36.Count)
				{
					int num2 = 0;
					while (true)
					{
						if (num2 < zKPNaYv4y36.Count)
						{
							floorUsageLoadPreset = zKPNaYv4y36[num2];
							if (text.IndexOf(kgDNaaucNEi(floorUsageLoadPreset.Key), StringComparison.Ordinal) >= 0)
							{
								break;
							}
							for (int i = 0; i < floorUsageLoadPreset.Aliases.Length; i++)
							{
								string text2 = kgDNaaucNEi(floorUsageLoadPreset.Aliases[i]);
								if (text2.Length >= 3 && text.IndexOf(text2, StringComparison.Ordinal) >= 0)
								{
									return floorUsageLoadPreset;
								}
							}
							num2++;
							continue;
						}
						return null;
					}
					break;
				}
				FloorUsageLoadPreset floorUsageLoadPreset2 = zKPNaYv4y36[num];
				if (!(kgDNaaucNEi(floorUsageLoadPreset2.Key) == text))
				{
					for (int j = 0; j < floorUsageLoadPreset2.Aliases.Length; j++)
					{
						if (kgDNaaucNEi(floorUsageLoadPreset2.Aliases[j]) == text)
						{
							return floorUsageLoadPreset2;
						}
					}
					num++;
					continue;
				}
				return floorUsageLoadPreset2;
			}
			return floorUsageLoadPreset;
		}
		return null;
	}

	public static WallLoadPreset? hLtNgtwys4T(string? string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		string text = kgDNaaucNEi(string_0);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		for (int i = 0; i < p9KNadcxZpn.Count; i++)
		{
			WallLoadPreset wmfK9GNgDUtbOgxsYuZ3 = p9KNadcxZpn[i];
			if (kgDNaaucNEi(wmfK9GNgDUtbOgxsYuZ3.Key) == text)
			{
				return wmfK9GNgDUtbOgxsYuZ3;
			}
			for (int j = 0; j < wmfK9GNgDUtbOgxsYuZ3.Aliases.Length; j++)
			{
				if (kgDNaaucNEi(wmfK9GNgDUtbOgxsYuZ3.Aliases[j]) == text)
				{
					return wmfK9GNgDUtbOgxsYuZ3;
				}
			}
		}
		for (int k = 0; k < p9KNadcxZpn.Count; k++)
		{
			WallLoadPreset wmfK9GNgDUtbOgxsYuZ4 = p9KNadcxZpn[k];
			if (text.IndexOf(kgDNaaucNEi(wmfK9GNgDUtbOgxsYuZ4.Key), StringComparison.Ordinal) < 0)
			{
				for (int l = 0; l < wmfK9GNgDUtbOgxsYuZ4.Aliases.Length; l++)
				{
					string text2 = kgDNaaucNEi(wmfK9GNgDUtbOgxsYuZ4.Aliases[l]);
					if (text2.Length >= 4 && text.IndexOf(text2, StringComparison.Ordinal) >= 0)
					{
						return wmfK9GNgDUtbOgxsYuZ4;
					}
				}
				continue;
			}
			return wmfK9GNgDUtbOgxsYuZ4;
		}
		return null;
	}

	public static JObject srbNgzEXoH7()
	{
		return new JObject
		{
			["units"] = new JObject
			{
				["coordinates_m"] = "m (met)",
				["spacings_dim_mm"] = "mm (milimet)",
				["sections_mm"] = "mm (b x h, slab thickness_mm)",
				["area_loads"] = "kN/m2",
				["line_loads"] = "kN/m",
				["column_rotation_rule"] = "RectangleColumn: Width b doc Truc 2, Height h doc Truc 3 => RotationDeg=0 de canh dai h doc phuong Y; RotationDeg=90 de canh dai h doc phuong X"
			},
			["room_load_catalog_tcvn_2737_2023"] = new JArray(zKPNaYv4y36.Select((FloorUsageLoadPreset r) => new JObject
			{
				["key"] = r.Key,
				["name"] = r.DisplayName,
				["sdl_knm2"] = r.SdlKnM2,
				["live_knm2"] = r.LiveKnM2,
				["long_term_ratio"] = r.LongTermRatio,
				["is_roof"] = r.IsRoof,
				["is_void"] = r.IsVoid,
				["notes"] = r.Notes
			})),
			["wall_load_catalog"] = new JArray(p9KNadcxZpn.Select((WallLoadPreset w) => new JObject
			{
				["key"] = w.Key,
				["name"] = w.DisplayName,
				["thickness_m"] = w.ThicknessM,
				["q_unit_knm2"] = w.QUnitKnM2,
				["default_height_m"] = w.DefaultHeightM,
				["is_direct_line_load"] = w.IsDirectLineLoad,
				["formula"] = ((!w.IsDirectLineLoad) ? "q_wall = q_unit_knm2 * (H_story - h_beam) * (1 - opening_ratio) [kN/m]" : "q_wall = q_unit_knm2 * (1 - opening_ratio) [kN/m]"),
				["notes"] = w.Notes
			})),
			["preliminary_sizing_heuristics"] = new JObject
			{
				["slab_thickness_mm"] = "L_short / 38 (lam tron len boi 10mm, toi thieu 100-120mm; cong xon L_cant / 10..12)",
				["primary_beam_h_mm"] = "L_span / 10..12 (mac dinh L/11.5 lam tron 50mm, toi thieu 300mm; b=200..300mm)",
				["secondary_beam_h_mm"] = "L_span / 14..16 (mac dinh L/15 lam tron 50mm, toi thieu 250mm; b=150..200mm)",
				["cantilever_beam_h_mm"] = "L_cant / 6..8 (mac dinh L/7 lam tron 50mm, toi thieu 300mm)",
				["column_section_mm"] = "N_ed ~ 13.5 * n_stories_above * A_trib (kN); A_col >= N_ed / (0.65 * Rb); nha pho >= 200x200 hoac 220x300, canh dai h om theo chieu tuong"
			},
			["blueprint_json_schema_template"] = mS8NaVLtavW()
		};
	}

	public static JObject mS8NaVLtavW()
	{
		JObject jObject = new JObject();
		jObject["project_name"] = "Nha pho 4 tang 5x15m";
		jObject["concrete_grade"] = "B25";
		jObject["consequence_class"] = "C2";
		jObject["include_wind_cases"] = false;
		jObject["grids"] = new JObject
		{
			["axis_names_x"] = new JArray("1", "2"),
			["spacings_x_mm"] = new JArray(5000),
			["total_x_mm"] = 5000,
			["axis_names_y"] = new JArray("A", "B", "C", "D"),
			["spacings_y_mm"] = new JArray(5000, 4500, 5500),
			["total_y_mm"] = 15000
		};
		jObject["stories"] = new JArray(new JObject
		{
			["name"] = "Mong",
			["elevation_m"] = 0.0
		}, new JObject
		{
			["name"] = "Tang 1",
			["height_m"] = 3.8
		}, new JObject
		{
			["name"] = "Tang 2",
			["height_m"] = 3.4
		}, new JObject
		{
			["name"] = "Mai",
			["height_m"] = 3.4
		});
		jObject["columns"] = new JArray(new JObject
		{
			["name"] = "C1",
			["grid"] = "A-1",
			["from_level"] = "Mong",
			["to_level"] = "Mai",
			["b_mm"] = 220,
			["h_mm"] = 350,
			["wall_direction"] = "Y",
			["tributary_area_m2"] = 12.0
		});
		jObject["floor_layouts"] = new JArray(new JObject
		{
			["level"] = "Tang 1",
			["levels"] = new JArray("Tang 1", "Tang 2"),
			["slab_thickness_mm"] = 120,
			["beams"] = new JArray(new JObject
			{
				["name"] = "D1",
				["role"] = "primary",
				["from"] = "A-1",
				["to"] = "A-2",
				["b_mm"] = 220,
				["h_mm"] = 400
			}, new JObject
			{
				["name"] = "DP1",
				["role"] = "secondary",
				["x1_m"] = 0.0,
				["y1_m"] = 7.2,
				["x2_m"] = 5.0,
				["y2_m"] = 7.2
			}),
			["slabs"] = new JArray(new JObject
			{
				["name"] = "S1",
				["x1_m"] = 0.0,
				["y1_m"] = 0.0,
				["x2_m"] = 5.0,
				["y2_m"] = 5.0,
				["thickness_mm"] = 120,
				["room_type"] = "living_room"
			}),
			["openings"] = new JArray(new JObject
			{
				["name"] = "THANG",
				["x1_m"] = 2.6,
				["y1_m"] = 5.0,
				["x2_m"] = 5.0,
				["y2_m"] = 9.5
			}),
			["room_zones"] = new JArray(new JObject
			{
				["name"] = "WC am T2",
				["room_type"] = "wc_sunken",
				["x1_m"] = 0.0,
				["y1_m"] = 5.0,
				["x2_m"] = 2.6,
				["y2_m"] = 7.2
			}),
			["wall_loads"] = new JArray(new JObject
			{
				["beam"] = "D1",
				["wall_type"] = "brick_200",
				["opening_ratio"] = 0.25,
				["start_ratio"] = 0.0,
				["end_ratio"] = 1.0
			}),
			["slab_partitions"] = new JArray(new JObject
			{
				["slab"] = "S1",
				["wall_type"] = "brick_100",
				["length_m"] = 3.5,
				["opening_ratio"] = 0.2
			}),
			["stairs"] = new JArray(new JObject
			{
				["name"] = "Thang T1",
				["beam"] = "DP1",
				["flight_length_m"] = 3.6,
				["waist_thickness_mm"] = 130,
				["sdl_knm2"] = 1.8,
				["live_knm2"] = 3.0
			})
		});
		return jObject;
	}

	public static ArchitecturalImportResult cUaNanHKlWN(HtFemEngine yju4XAN5B8vaWQyoLta7_0, JObject jobject_0, string string_0 = "preview", bool bool_0 = true, bool bool_1 = false, HTAnalysisViewModel? uiVm = null)
	{
		string text = ((!string.Equals(string_0?.Trim(), "build", StringComparison.OrdinalIgnoreCase)) ? "preview" : "build");
		ArchitecturalImportResult architecturalImportResult2 = new ArchitecturalImportResult
		{
			Mode = text
		};
		if (jobject_0 != null)
		{
			ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh2 = IoRNaHGrJOk(jobject_0);
			architecturalImportResult2.ProjectName = ernry6GrHuHLpMWP7Syh2.ProjectName;
			architecturalImportResult2.ValidationErrors.AddRange(ernry6GrHuHLpMWP7Syh2.Errors);
			architecturalImportResult2.ValidationWarnings.AddRange(ernry6GrHuHLpMWP7Syh2.Warnings);
			JXrNasJPmCm(architecturalImportResult2, ernry6GrHuHLpMWP7Syh2);
			if (ernry6GrHuHLpMWP7Syh2.Errors.Count > 0)
			{
				architecturalImportResult2.Success = false;
				architecturalImportResult2.AuditMarkdown = H7bNaZXQmW2(ernry6GrHuHLpMWP7Syh2, architecturalImportResult2, bool_0: true);
				architecturalImportResult2.AuditJson = d6KNaP6bJI3(ernry6GrHuHLpMWP7Syh2, architecturalImportResult2);
				return architecturalImportResult2;
			}
			if (text == "preview")
			{
				architecturalImportResult2.Success = true;
				architecturalImportResult2.AuditMarkdown = H7bNaZXQmW2(ernry6GrHuHLpMWP7Syh2, architecturalImportResult2, bool_0: true);
				architecturalImportResult2.AuditJson = d6KNaP6bJI3(ernry6GrHuHLpMWP7Syh2, architecturalImportResult2);
				return architecturalImportResult2;
			}
			if (yju4XAN5B8vaWQyoLta7_0 == null)
			{
				architecturalImportResult2.ValidationErrors.Add("HtBuildingSolverEngine la null, khong the build.");
				architecturalImportResult2.Success = false;
				architecturalImportResult2.AuditMarkdown = H7bNaZXQmW2(ernry6GrHuHLpMWP7Syh2, architecturalImportResult2, bool_0: true);
				architecturalImportResult2.AuditJson = d6KNaP6bJI3(ernry6GrHuHLpMWP7Syh2, architecturalImportResult2);
				return architecturalImportResult2;
			}
			km9NaTWXw1k(yju4XAN5B8vaWQyoLta7_0, ernry6GrHuHLpMWP7Syh2, bool_0, bool_1, uiVm, architecturalImportResult2);
			architecturalImportResult2.Success = architecturalImportResult2.ValidationErrors.Count == 0;
			architecturalImportResult2.AuditMarkdown = H7bNaZXQmW2(ernry6GrHuHLpMWP7Syh2, architecturalImportResult2, bool_0: false);
			architecturalImportResult2.AuditJson = d6KNaP6bJI3(ernry6GrHuHLpMWP7Syh2, architecturalImportResult2);
			return architecturalImportResult2;
		}
		architecturalImportResult2.ValidationErrors.Add("blueprintJson rong hoac khong dung dinh dang JSON object.");
		architecturalImportResult2.AuditMarkdown = "### Lỗi đầu vào\n- `blueprintJson` rỗng hoặc không hợp lệ.";
		return architecturalImportResult2;
	}

	private static void JXrNasJPmCm(ArchitecturalImportResult architecturalImportResult_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0)
	{
		architecturalImportResult_0.GridsXCount = ernry6GrHuHLpMWP7Syh_0.Grids.CoordsX.Count;
		architecturalImportResult_0.GridsYCount = ernry6GrHuHLpMWP7Syh_0.Grids.CoordsY.Count;
		architecturalImportResult_0.StoriesCount = ernry6GrHuHLpMWP7Syh_0.Stories.Count;
		architecturalImportResult_0.ColumnsCount = ernry6GrHuHLpMWP7Syh_0.Columns.Count;
		architecturalImportResult_0.BeamsCount = ernry6GrHuHLpMWP7Syh_0.Beams.Count;
		architecturalImportResult_0.SlabsCount = ernry6GrHuHLpMWP7Syh_0.Slabs.Count;
		architecturalImportResult_0.OpeningsCount = ernry6GrHuHLpMWP7Syh_0.Openings.Count;
		architecturalImportResult_0.WallLoadsCount = ernry6GrHuHLpMWP7Syh_0.WallLoads.Count;
		architecturalImportResult_0.PartitionLoadsCount = ernry6GrHuHLpMWP7Syh_0.Partitions.Count;
		architecturalImportResult_0.StairLoadsCount = ernry6GrHuHLpMWP7Syh_0.Stairs.Count;
	}

	private static ernry6GrHuHLpMWP7Syh IoRNaHGrJOk(JObject jobject_0)
	{
		ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh2 = new ernry6GrHuHLpMWP7Syh();
		ernry6GrHuHLpMWP7Syh2.ProjectName = WM8Na4FZSeB(jobject_0, "project_name", "projectName", "name") ?? "Dự án Kiến trúc -> FEM 3D";
		ernry6GrHuHLpMWP7Syh2.ConcreteGrade = mxQNaqHo5bq(WM8Na4FZSeB(jobject_0, "concrete_grade", "concreteGrade", "material") ?? "B25");
		ernry6GrHuHLpMWP7Syh2.ConsequenceClass = MJKNags3mtS(WM8Na4FZSeB(jobject_0, "consequence_class", "consequenceClass") ?? "C2");
		ernry6GrHuHLpMWP7Syh2.IncludeWindCases = RyGNak0I6CE(jobject_0, "include_wind_cases", "includeWindCases") == true;
		ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh3 = ernry6GrHuHLpMWP7Syh2;
		RDQNaUeCTgB(jobject_0, ernry6GrHuHLpMWP7Syh3);
		wHMNaLPiGF7(jobject_0, ernry6GrHuHLpMWP7Syh3);
		if (ernry6GrHuHLpMWP7Syh3.Errors.Count > 0)
		{
			return ernry6GrHuHLpMWP7Syh3;
		}
		vq0NaCm8YYB(jobject_0, ernry6GrHuHLpMWP7Syh3);
		EE5Nai5MPOO(jobject_0, ernry6GrHuHLpMWP7Syh3);
		CD1NacRWUgx(ernry6GrHuHLpMWP7Syh3);
		return ernry6GrHuHLpMWP7Syh3;
	}

	private static void RDQNaUeCTgB(JObject jobject_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0)
	{
		JObject jobject_1 = M7iNaKwVjy8(jobject_0, "grids", "grid") ?? jobject_0;
		List<double> list = AeFNaA4kksM(jobject_1, "spacings_x_mm", "spacingsXMm", "spacings_x", "x_spacings_mm");
		List<double> list2 = AeFNaA4kksM(jobject_1, "spacings_y_mm", "spacingsYMm", "spacings_y", "y_spacings_mm");
		double? num = T2pNaohOig0(jobject_1, "total_x_mm", "totalXMm", "total_length_x_mm");
		double? num2 = T2pNaohOig0(jobject_1, "total_y_mm", "totalYMm", "total_length_y_mm");
		List<double> list3 = AeFNaA4kksM(jobject_1, "coords_x_m", "coordsXM", "grid_x_m", "grid_x");
		List<double> list4 = AeFNaA4kksM(jobject_1, "coords_y_m", "coordsYM", "grid_y_m", "grid_y");
		List<string> list5 = lgtNaFHZByP(jobject_1, "axis_names_x", "axisNamesX", "grid_x_names", "names_x");
		List<string> list6 = lgtNaFHZByP(jobject_1, "axis_names_y", "axisNamesY", "grid_y_names", "names_y");
		if (list.Count > 0)
		{
			double num3 = list.Sum();
			if (num.HasValue && !(num.Value <= 0.001))
			{
				double value = num3 - num.Value;
				if (Math.Abs(value) > 20.0)
				{
					ernry6GrHuHLpMWP7Syh_0.Warnings.Add($"Chuỗi kích thước trục X có sai lệch > {20.0:0}mm: sum(spacings_x_mm) = {num3:0.#} mm vs total_x_mm = {num.Value:0.#} mm (chênh {value:+0.#;-0.#;0} mm, tỷ lệ {num3 / num.Value:F4}). Đề nghị kiểm tra lại dim bản vẽ kiến trúc.");
				}
			}
			if (list3.Count == 0)
			{
				double num4 = 0.0;
				list3.Add(0.0);
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i] <= 50.0)
					{
						ernry6GrHuHLpMWP7Syh_0.Errors.Add($"Khoảng cách nhịp X thứ {i + 1} = {list[i]:0.#} mm quá nhỏ (<= 50 mm).");
					}
					num4 += list[i] / 1000.0;
					list3.Add(Math.Round(num4, 4));
				}
			}
		}
		if (list2.Count > 0)
		{
			double num5 = list2.Sum();
			if (num2.HasValue && num2.Value > 0.001)
			{
				double value2 = num5 - num2.Value;
				if (Math.Abs(value2) > 20.0)
				{
					ernry6GrHuHLpMWP7Syh_0.Warnings.Add($"Chuỗi kích thước trục Y có sai lệch > {20.0:0}mm: sum(spacings_y_mm) = {num5:0.#} mm vs total_y_mm = {num2.Value:0.#} mm (chênh {value2:+0.#;-0.#;0} mm, tỷ lệ {num5 / num2.Value:F4}). Đề nghị kiểm tra lại dim bản vẽ kiến trúc.");
				}
			}
			if (list4.Count == 0)
			{
				double num6 = 0.0;
				list4.Add(0.0);
				for (int j = 0; j < list2.Count; j++)
				{
					if (!(list2[j] > 50.0))
					{
						ernry6GrHuHLpMWP7Syh_0.Errors.Add($"Khoảng cách nhịp Y thứ {j + 1} = {list2[j]:0.#} mm quá nhỏ (<= 50 mm).");
					}
					num6 += list2[j] / 1000.0;
					list4.Add(Math.Round(num6, 4));
				}
			}
		}
		if (list3.Count >= 2)
		{
			if (list4.Count >= 2)
			{
				for (int k = 0; k < list3.Count; k++)
				{
					string item = ((k < list5.Count && !string.IsNullOrWhiteSpace(list5[k])) ? list5[k].Trim() : (k + 1).ToString(CultureInfo.InvariantCulture));
					ernry6GrHuHLpMWP7Syh_0.Grids.NamesX.Add(item);
					ernry6GrHuHLpMWP7Syh_0.Grids.CoordsX.Add(Math.Round(list3[k], 4));
				}
				for (int l = 0; l < list4.Count; l++)
				{
					string item2 = ((l >= list6.Count || string.IsNullOrWhiteSpace(list6[l])) ? rNNNaOnOMU6(l) : list6[l].Trim());
					ernry6GrHuHLpMWP7Syh_0.Grids.NamesY.Add(item2);
					ernry6GrHuHLpMWP7Syh_0.Grids.CoordsY.Add(Math.Round(list4[l], 4));
				}
			}
			else
			{
				ernry6GrHuHLpMWP7Syh_0.Errors.Add("Thiếu hệ lưới trục Y hợp lệ (cần ít nhất 2 trục từ spacings_y_mm hoặc coords_y_m).");
			}
		}
		else
		{
			ernry6GrHuHLpMWP7Syh_0.Errors.Add("Thiếu hệ lưới trục X hợp lệ (cần ít nhất 2 trục từ spacings_x_mm hoặc coords_x_m).");
		}
	}

	private static void wHMNaLPiGF7(JObject jobject_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0)
	{
		JArray jArray = kymNaESABXN(jobject_0, "stories", "levels");
		List<(string, double?, double?, bool)> list = new List<(string, double?, double?, bool)>();
		if (jArray != null)
		{
			foreach (JToken item4 in jArray)
			{
				if (item4 is JObject jobject_1)
				{
					string item = WM8Na4FZSeB(jobject_1, "name", "level_name", "levelName") ?? string.Empty;
					double? item2 = T2pNaohOig0(jobject_1, "elevation_m", "elevationM", "elevation", "z_m");
					double? item3 = T2pNaohOig0(jobject_1, "height_m", "heightM", "story_height_m");
					bool valueOrDefault = RyGNak0I6CE(jobject_1, "is_base", "isBase") == true;
					list.Add((item, item2, item3, valueOrDefault));
				}
			}
		}
		if (list.Count == 0)
		{
			ernry6GrHuHLpMWP7Syh_0.Errors.Add("Thiếu danh sách cao trình tầng ('stories'). Cần tối thiểu 2 cao trình (ví dụ Móng 0.0m và Tầng 1).");
			return;
		}
		double num = 0.0;
		if (list[0].Item2.HasValue || !list[0].Item3.HasValue || list[0].Item3.Value <= 0.2)
		{
			if (list[0].Item2.HasValue && list[0].Item2.Value > 0.2 && list[0].Item3.HasValue)
			{
				double num2 = Math.Round(list[0].Item2.Value - list[0].Item3.Value, 4);
				ernry6GrHuHLpMWP7Syh_0.Stories.Add(new DWBjYFGQ3BO8soHeB39m
				{
					StoryIndex = 0,
					Name = "Móng",
					ElevationM = num2,
					StoryHeightM = 0.0,
					IsBase = true
				});
				num = num2;
			}
		}
		else
		{
			ernry6GrHuHLpMWP7Syh_0.Stories.Add(new DWBjYFGQ3BO8soHeB39m
			{
				StoryIndex = 0,
				Name = "Móng",
				ElevationM = 0.0,
				StoryHeightM = 0.0,
				IsBase = true
			});
		}
		for (int i = 0; i < list.Count; i++)
		{
			(string, double?, double?, bool) tuple = list[i];
			double num3;
			if (!tuple.Item2.HasValue)
			{
				if (tuple.Item3.HasValue)
				{
					num = Math.Round(num + tuple.Item3.Value, 4);
					num3 = num;
				}
				else
				{
					num3 = ((ernry6GrHuHLpMWP7Syh_0.Stories.Count == 0) ? 0.0 : Math.Round(num + 3.3, 4));
					num = num3;
					ernry6GrHuHLpMWP7Syh_0.Warnings.Add("Tầng '" + tuple.Item1 + "' không khai báo elevation_m/height_m, tạm lấy bước tầng 3.3m.");
				}
			}
			else
			{
				num3 = Math.Round(tuple.Item2.Value, 4);
				num = num3;
			}
			string name;
			if (string.IsNullOrWhiteSpace(tuple.Item1))
			{
				name = ((ernry6GrHuHLpMWP7Syh_0.Stories.Count == 0) ? "Móng" : $"Tầng {ernry6GrHuHLpMWP7Syh_0.Stories.Count}");
			}
			else
			{
				name = tuple.Item1.Trim();
			}
			ernry6GrHuHLpMWP7Syh_0.Stories.Add(new DWBjYFGQ3BO8soHeB39m
			{
				StoryIndex = ernry6GrHuHLpMWP7Syh_0.Stories.Count,
				Name = name,
				ElevationM = num3,
				StoryHeightM = 0.0,
				IsBase = (tuple.Item4 || ernry6GrHuHLpMWP7Syh_0.Stories.Count == 0)
			});
		}
		ernry6GrHuHLpMWP7Syh_0.Stories.Sort((DWBjYFGQ3BO8soHeB39m a, DWBjYFGQ3BO8soHeB39m b) => a.ElevationM.CompareTo(b.ElevationM));
		for (int num4 = 0; num4 < ernry6GrHuHLpMWP7Syh_0.Stories.Count; num4++)
		{
			ernry6GrHuHLpMWP7Syh_0.Stories[num4].StoryIndex = num4;
			ernry6GrHuHLpMWP7Syh_0.Stories[num4].IsBase = num4 == 0;
			ernry6GrHuHLpMWP7Syh_0.Stories[num4].StoryHeightM = ((num4 != 0) ? Math.Round(ernry6GrHuHLpMWP7Syh_0.Stories[num4].ElevationM - ernry6GrHuHLpMWP7Syh_0.Stories[num4 - 1].ElevationM, 4) : 0.0);
			if (num4 > 0 && ernry6GrHuHLpMWP7Syh_0.Stories[num4].StoryHeightM <= 0.1)
			{
				ernry6GrHuHLpMWP7Syh_0.Errors.Add($"Chiều cao tầng '{ernry6GrHuHLpMWP7Syh_0.Stories[num4].Name}' không hợp lệ ({ernry6GrHuHLpMWP7Syh_0.Stories[num4].StoryHeightM:0.###}m <= 0.1m).");
			}
		}
		if (ernry6GrHuHLpMWP7Syh_0.Stories.Count < 2)
		{
			ernry6GrHuHLpMWP7Syh_0.Errors.Add("Mô hình kết cấu cần ít nhất 2 cao trình (Chân cột/Móng và tối thiểu 1 sàn tầng trên).");
		}
	}

	private static void vq0NaCm8YYB(JObject jobject_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0)
	{
		JArray jArray = kymNaESABXN(jobject_0, "columns");
		string name = ernry6GrHuHLpMWP7Syh_0.Stories[0].Name;
		string name2 = ernry6GrHuHLpMWP7Syh_0.Stories[ernry6GrHuHLpMWP7Syh_0.Stories.Count - 1].Name;
		if (jArray != null && jArray.Count != 0)
		{
			int num = 1;
			{
				foreach (JToken item4 in jArray)
				{
					if (!(item4 is JObject jobject_1))
					{
						continue;
					}
					if (!aCKNa6vNtA9(jobject_1, ernry6GrHuHLpMWP7Syh_0.Grids, out double double_, out double double_2, out string string_))
					{
						ernry6GrHuHLpMWP7Syh_0.Errors.Add($"Cột thứ {num}: {string_}");
						num++;
						continue;
					}
					string text = WM8Na4FZSeB(jobject_1, "from_level", "fromLevel") ?? name;
					string text2 = WM8Na4FZSeB(jobject_1, "to_level", "toLevel") ?? name2;
					DWBjYFGQ3BO8soHeB39m dWBjYFGQ3BO8soHeB39m = PD3NaQUi3On(ernry6GrHuHLpMWP7Syh_0, text);
					DWBjYFGQ3BO8soHeB39m dWBjYFGQ3BO8soHeB39m2 = PD3NaQUi3On(ernry6GrHuHLpMWP7Syh_0, text2);
					if (dWBjYFGQ3BO8soHeB39m == null)
					{
						ernry6GrHuHLpMWP7Syh_0.Errors.Add($"Cột thứ {num}: Không tìm thấy tầng chân cột '{text}'.");
						num++;
					}
					else if (dWBjYFGQ3BO8soHeB39m2 != null)
					{
						int int_ = Math.Max(1, dWBjYFGQ3BO8soHeB39m2.StoryIndex - dWBjYFGQ3BO8soHeB39m.StoryIndex);
						double double_3 = T2pNaohOig0(jobject_1, "tributary_area_m2", "tributaryAreaM2") ?? VUBNaboHKuH(ernry6GrHuHLpMWP7Syh_0.Grids, double_, double_2);
						double? num2 = T2pNaohOig0(jobject_1, "b_mm", "bMm", "width_mm", "b");
						double? num3 = T2pNaohOig0(jobject_1, "h_mm", "hMm", "height_mm", "h");
						(double, double, string) tuple = bpmNaRt6OSS(double_3, int_);
						double item = tuple.Item1;
						double item2 = tuple.Item2;
						string item3 = tuple.Item3;
						double num4 = ((num2.HasValue && !(num2.Value <= 50.0)) ? rT6Na7LRwIE(num2.Value, 10.0) : item);
						double num5 = ((!num3.HasValue || num3.Value <= 50.0) ? item2 : rT6Na7LRwIE(num3.Value, 10.0));
						if (!(num4 <= num5))
						{
							double num6 = num4;
							num4 = num5;
							num5 = num6;
						}
						string text3 = (WM8Na4FZSeB(jobject_1, "wall_direction", "wallDirection", "align_wall") ?? "Y").Trim().ToUpperInvariant();
						double? num7 = T2pNaohOig0(jobject_1, "rotation_deg", "rotationDeg", "rotation");
						double rotationDeg;
						if (num7.HasValue)
						{
							rotationDeg = num7.Value;
						}
						else
						{
							switch (text3)
							{
							default:
								text3 = "Y";
								rotationDeg = 0.0;
								break;
							case "X":
							case "H_ALONG_X":
							case "HORIZONTAL":
								text3 = "X";
								rotationDeg = 90.0;
								break;
							}
						}
						string name3 = WM8Na4FZSeB(jobject_1, "name", "mark") ?? $"C{num}";
						ernry6GrHuHLpMWP7Syh_0.Columns.Add(new NGplGNGQbRl3ic1QSIBF
						{
							Name = name3,
							X = double_,
							Y = double_2,
							FromLevel = dWBjYFGQ3BO8soHeB39m.Name,
							ToLevel = dWBjYFGQ3BO8soHeB39m2.Name,
							BMm = num4,
							HMm = num5,
							RotationDeg = rotationDeg,
							WallDirection = text3,
							SizingNote = ((num2.HasValue && num3.HasValue) ? "Theo chỉ định" : item3)
						});
						num++;
					}
					else
					{
						ernry6GrHuHLpMWP7Syh_0.Errors.Add($"Cột thứ {num}: Không tìm thấy tầng đỉnh cột '{text2}'.");
						num++;
					}
				}
				return;
			}
		}
		ernry6GrHuHLpMWP7Syh_0.Warnings.Add("Không thấy danh sách 'columns' riêng; hệ thống tự đặt cột tại toàn bộ giao trục lưới.");
		for (int i = 0; i < ernry6GrHuHLpMWP7Syh_0.Grids.CoordsX.Count; i++)
		{
			for (int j = 0; j < ernry6GrHuHLpMWP7Syh_0.Grids.CoordsY.Count; j++)
			{
				var (bMm, hMm, sizingNote) = bpmNaRt6OSS(VUBNaboHKuH(ernry6GrHuHLpMWP7Syh_0.Grids, ernry6GrHuHLpMWP7Syh_0.Grids.CoordsX[i], ernry6GrHuHLpMWP7Syh_0.Grids.CoordsY[j]), Math.Max(1, ernry6GrHuHLpMWP7Syh_0.Stories.Count - 1));
				ernry6GrHuHLpMWP7Syh_0.Columns.Add(new NGplGNGQbRl3ic1QSIBF
				{
					Name = "C_" + ernry6GrHuHLpMWP7Syh_0.Grids.NamesY[j] + ernry6GrHuHLpMWP7Syh_0.Grids.NamesX[i],
					X = ernry6GrHuHLpMWP7Syh_0.Grids.CoordsX[i],
					Y = ernry6GrHuHLpMWP7Syh_0.Grids.CoordsY[j],
					FromLevel = name,
					ToLevel = name2,
					BMm = bMm,
					HMm = hMm,
					RotationDeg = 0.0,
					WallDirection = "Y",
					SizingNote = sizingNote
				});
			}
		}
	}

	private static void EE5Nai5MPOO(JObject jobject_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0)
	{
		JArray jArray = kymNaESABXN(jobject_0, "floor_layouts", "floorLayouts", "layouts");
		if (jArray != null)
		{
			foreach (JToken item in jArray)
			{
				if (!(item is JObject jobject_1))
				{
					continue;
				}
				List<DWBjYFGQ3BO8soHeB39m> list = PUfNahy6lD7(jobject_1, ernry6GrHuHLpMWP7Syh_0);
				if (list.Count == 0)
				{
					ernry6GrHuHLpMWP7Syh_0.Errors.Add("Một mục trong 'floor_layouts' không xác định được tầng mục tiêu hợp lệ.");
					continue;
				}
				double? nullable_ = T2pNaohOig0(jobject_1, "slab_thickness_mm", "slabThicknessMm", "default_slab_thickness_mm");
				foreach (DWBjYFGQ3BO8soHeB39m item2 in list)
				{
					O62NaedvSgR(jobject_1, item2, ernry6GrHuHLpMWP7Syh_0, nullable_);
				}
			}
		}
		if (kymNaESABXN(jobject_0, "beams") == null && kymNaESABXN(jobject_0, "slabs") == null && kymNaESABXN(jobject_0, "openings") == null && kymNaESABXN(jobject_0, "room_zones") == null && kymNaESABXN(jobject_0, "wall_loads") == null && kymNaESABXN(jobject_0, "slab_partitions") == null && kymNaESABXN(jobject_0, "stairs") == null)
		{
			return;
		}
		foreach (JToken item3 in kymNaESABXN(jobject_0, "beams") ?? new JArray())
		{
			if (!(item3 is JObject jobject_2))
			{
				continue;
			}
			foreach (DWBjYFGQ3BO8soHeB39m item4 in BDkNawDgWaa(jobject_2, ernry6GrHuHLpMWP7Syh_0))
			{
				LAsNalR1XD4(jobject_2, item4, ernry6GrHuHLpMWP7Syh_0);
			}
		}
		foreach (JToken item5 in kymNaESABXN(jobject_0, "slabs") ?? new JArray())
		{
			if (!(item5 is JObject jobject_3))
			{
				continue;
			}
			foreach (DWBjYFGQ3BO8soHeB39m item6 in BDkNawDgWaa(jobject_3, ernry6GrHuHLpMWP7Syh_0))
			{
				FfiNaMwlWV3(jobject_3, item6, ernry6GrHuHLpMWP7Syh_0, null);
			}
		}
		foreach (JToken item7 in kymNaESABXN(jobject_0, "openings") ?? new JArray())
		{
			if (!(item7 is JObject jobject_4))
			{
				continue;
			}
			foreach (DWBjYFGQ3BO8soHeB39m item8 in BDkNawDgWaa(jobject_4, ernry6GrHuHLpMWP7Syh_0))
			{
				T9WNa9VNc0a(jobject_4, item8, ernry6GrHuHLpMWP7Syh_0);
			}
		}
		foreach (JToken item9 in kymNaESABXN(jobject_0, "room_zones") ?? new JArray())
		{
			if (!(item9 is JObject jobject_5))
			{
				continue;
			}
			foreach (DWBjYFGQ3BO8soHeB39m item10 in BDkNawDgWaa(jobject_5, ernry6GrHuHLpMWP7Syh_0))
			{
				iBSNaxFOJAl(jobject_5, item10, ernry6GrHuHLpMWP7Syh_0);
			}
		}
		foreach (JToken item11 in kymNaESABXN(jobject_0, "wall_loads") ?? new JArray())
		{
			if (!(item11 is JObject jobject_6))
			{
				continue;
			}
			foreach (DWBjYFGQ3BO8soHeB39m item12 in BDkNawDgWaa(jobject_6, ernry6GrHuHLpMWP7Syh_0))
			{
				ULkNamGvKjp(jobject_6, item12, ernry6GrHuHLpMWP7Syh_0);
			}
		}
		foreach (JToken item13 in kymNaESABXN(jobject_0, "slab_partitions") ?? new JArray())
		{
			if (!(item13 is JObject jobject_7))
			{
				continue;
			}
			foreach (DWBjYFGQ3BO8soHeB39m item14 in BDkNawDgWaa(jobject_7, ernry6GrHuHLpMWP7Syh_0))
			{
				p7uNajVUPkM(jobject_7, item14, ernry6GrHuHLpMWP7Syh_0);
			}
		}
		foreach (JToken item15 in kymNaESABXN(jobject_0, "stairs") ?? new JArray())
		{
			if (!(item15 is JObject jobject_8))
			{
				continue;
			}
			foreach (DWBjYFGQ3BO8soHeB39m item16 in BDkNawDgWaa(jobject_8, ernry6GrHuHLpMWP7Syh_0))
			{
				vFtNaNQ2cq9(jobject_8, item16, ernry6GrHuHLpMWP7Syh_0);
			}
		}
	}

	private static void O62NaedvSgR(JObject jobject_0, DWBjYFGQ3BO8soHeB39m dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0, double? nullable_0)
	{
		foreach (JToken item in kymNaESABXN(jobject_0, "beams") ?? new JArray())
		{
			if (item is JObject jobject_1)
			{
				LAsNalR1XD4(jobject_1, dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh_0);
			}
		}
		foreach (JToken item2 in kymNaESABXN(jobject_0, "slabs") ?? new JArray())
		{
			if (item2 is JObject jobject_2)
			{
				FfiNaMwlWV3(jobject_2, dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh_0, nullable_0);
			}
		}
		foreach (JToken item3 in kymNaESABXN(jobject_0, "openings") ?? new JArray())
		{
			if (item3 is JObject jobject_3)
			{
				T9WNa9VNc0a(jobject_3, dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh_0);
			}
		}
		foreach (JToken item4 in kymNaESABXN(jobject_0, "room_zones", "rooms") ?? new JArray())
		{
			if (item4 is JObject jobject_4)
			{
				iBSNaxFOJAl(jobject_4, dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh_0);
			}
		}
		foreach (JToken item5 in kymNaESABXN(jobject_0, "wall_loads", "walls") ?? new JArray())
		{
			if (item5 is JObject jobject_5)
			{
				ULkNamGvKjp(jobject_5, dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh_0);
			}
		}
		foreach (JToken item6 in kymNaESABXN(jobject_0, "slab_partitions", "partitions") ?? new JArray())
		{
			if (item6 is JObject jobject_6)
			{
				p7uNajVUPkM(jobject_6, dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh_0);
			}
		}
		foreach (JToken item7 in kymNaESABXN(jobject_0, "stairs") ?? new JArray())
		{
			if (item7 is JObject jobject_7)
			{
				vFtNaNQ2cq9(jobject_7, dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh_0);
			}
		}
	}

	private static void LAsNalR1XD4(JObject jobject_0, DWBjYFGQ3BO8soHeB39m dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0)
	{
		if (sMsNardF3VK(jobject_0, ernry6GrHuHLpMWP7Syh_0.Grids, out double double_, out double double_2, out double double_3, out double double_4, out string string_))
		{
			double num = w0FNa1ME05G(double_, double_2, double_3, double_4);
			if (num >= 0.15)
			{
				string text = (WM8Na4FZSeB(jobject_0, "role", "beam_type", "beamType") ?? "primary").Trim().ToLowerInvariant();
				if (text != "secondary" && text != "cantilever")
				{
					text = "primary";
				}
				double? num2 = T2pNaohOig0(jobject_0, "b_mm", "bMm", "width_mm", "b");
				double? num3 = T2pNaohOig0(jobject_0, "h_mm", "hMm", "height_mm", "h");
				(double, double, string) tuple = ScONaJUdqGR(num, text);
				double item = tuple.Item1;
				double item2 = tuple.Item2;
				string item3 = tuple.Item3;
				double bMm = ((num2.HasValue && !(num2.Value <= 50.0)) ? rT6Na7LRwIE(num2.Value, 10.0) : item);
				double hMm = ((num3.HasValue && !(num3.Value <= 50.0)) ? rT6Na7LRwIE(num3.Value, 10.0) : item2);
				string name = WM8Na4FZSeB(jobject_0, "name", "mark") ?? $"B_{dwbjYFGQ3BO8soHeB39m_0.StoryIndex}_{ernry6GrHuHLpMWP7Syh_0.Beams.Count + 1}";
				ernry6GrHuHLpMWP7Syh_0.Beams.Add(new bnT8W8GQ2tYGUQw103nl
				{
					LevelName = dwbjYFGQ3BO8soHeB39m_0.Name,
					StoryIndex = dwbjYFGQ3BO8soHeB39m_0.StoryIndex,
					Name = name,
					Role = text,
					X1 = double_,
					Y1 = double_2,
					X2 = double_3,
					Y2 = double_4,
					LengthM = Math.Round(num, 4),
					BMm = bMm,
					HMm = hMm,
					SizingNote = ((num2.HasValue && num3.HasValue) ? "Theo chỉ định" : item3)
				});
			}
			else
			{
				ernry6GrHuHLpMWP7Syh_0.Warnings.Add("Bỏ qua dầm quá ngắn (<0.15m) tại tầng '" + dwbjYFGQ3BO8soHeB39m_0.Name + "'.");
			}
		}
		else
		{
			ernry6GrHuHLpMWP7Syh_0.Errors.Add("Dầm tầng '" + dwbjYFGQ3BO8soHeB39m_0.Name + "': " + string_);
		}
	}

	private static void FfiNaMwlWV3(JObject jobject_0, DWBjYFGQ3BO8soHeB39m dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0, double? nullable_0)
	{
		FloorUsageLoadPreset floorUsageLoadPreset;
		double value;
		double value2;
		ipr5ZsGQYYvl9K3Dbaf2 ipr5ZsGQYYvl9K3Dbaf3;
		object obj;
		if (F3XNaXVVGXG(jobject_0, ernry6GrHuHLpMWP7Syh_0.Grids, out List<HtVec> list_, out string string_))
		{
			double num = lGNNaWInZlG(list_);
			if (num >= 0.05)
			{
				string text = WM8Na4FZSeB(jobject_0, "room_type", "roomType", "occupancy") ?? string.Empty;
				floorUsageLoadPreset = qmqNgpWnRGf(text);
				if (floorUsageLoadPreset == null || !floorUsageLoadPreset.IsVoid)
				{
					double num2 = list_.Min((HtVec p) => p.X);
					double num3 = list_.Max((HtVec p) => p.X);
					double num4 = list_.Min((HtVec p) => p.Y);
					double num5 = list_.Max((HtVec p) => p.Y);
					double double_ = Math.Min(num3 - num2, num5 - num4);
					bool bool_ = RyGNak0I6CE(jobject_0, "is_cantilever", "isCantilever") == true || string.Equals(floorUsageLoadPreset?.Key, "balcony", StringComparison.OrdinalIgnoreCase) || string.Equals(floorUsageLoadPreset?.Key, "balcony_crowd", StringComparison.OrdinalIgnoreCase);
					double? num6 = T2pNaohOig0(jobject_0, "thickness_mm", "thicknessMm", "thickness") ?? nullable_0;
					double thicknessMm = ((num6.HasValue && !(num6.Value <= 40.0)) ? rT6Na7LRwIE(num6.Value, 10.0) : Bm3NaD2pcyS(double_, bool_));
					value = T2pNaohOig0(jobject_0, "sdl_knm2", "sdlKnM2", "dead_load") ?? ((floorUsageLoadPreset == null) ? 1.25 : d7ONaBfmXTG(floorUsageLoadPreset, jobject_0));
					value2 = T2pNaohOig0(jobject_0, "live_knm2", "liveKnM2", "live_load") ?? floorUsageLoadPreset?.LiveKnM2 ?? 1.5;
					string name = WM8Na4FZSeB(jobject_0, "name", "mark") ?? $"S_{dwbjYFGQ3BO8soHeB39m_0.StoryIndex}_{ernry6GrHuHLpMWP7Syh_0.Slabs.Count + 1}";
					ipr5ZsGQYYvl9K3Dbaf3 = new ipr5ZsGQYYvl9K3Dbaf2
					{
						LevelName = dwbjYFGQ3BO8soHeB39m_0.Name,
						StoryIndex = dwbjYFGQ3BO8soHeB39m_0.StoryIndex,
						Name = name,
						AreaM2 = Math.Round(num, 3),
						ThicknessMm = thicknessMm
					};
					if (floorUsageLoadPreset != null)
					{
						obj = floorUsageLoadPreset.Key;
						if (obj != null)
						{
							goto IL_0231;
						}
					}
					else
					{
						obj = null;
					}
					obj = text;
					goto IL_0231;
				}
				ernry6GrHuHLpMWP7Syh_0.Openings.Add(new WSMqmiG6eunJ3srIZ3lB
				{
					LevelName = dwbjYFGQ3BO8soHeB39m_0.Name,
					Name = (WM8Na4FZSeB(jobject_0, "name") ?? $"OP_{ernry6GrHuHLpMWP7Syh_0.Openings.Count + 1}"),
					Kind = floorUsageLoadPreset.Key,
					AreaM2 = Math.Round(num, 3)
				});
				ernry6GrHuHLpMWP7Syh_0.Openings[ernry6GrHuHLpMWP7Syh_0.Openings.Count - 1].Polygon.AddRange(list_);
				return;
			}
			ernry6GrHuHLpMWP7Syh_0.Warnings.Add("Bỏ qua ô sàn diện tích quá nhỏ (<0.05m2) tại tầng '" + dwbjYFGQ3BO8soHeB39m_0.Name + "'.");
			return;
		}
		ernry6GrHuHLpMWP7Syh_0.Errors.Add("Sàn tầng '" + dwbjYFGQ3BO8soHeB39m_0.Name + "': " + string_);
		return;
		IL_0231:
		ipr5ZsGQYYvl9K3Dbaf3.RoomType = (string)obj;
		ipr5ZsGQYYvl9K3Dbaf3.SdlKnM2 = Math.Round(value, 3);
		ipr5ZsGQYYvl9K3Dbaf3.LiveKnM2 = Math.Round(value2, 3);
		ipr5ZsGQYYvl9K3Dbaf3.LoadNote = ((floorUsageLoadPreset == null) ? "Mặc định sàn ở (SDL 1.25, LIVE 1.5)" : floorUsageLoadPreset.DisplayName);
		ipr5ZsGQYYvl9K3Dbaf2 ipr5ZsGQYYvl9K3Dbaf4 = ipr5ZsGQYYvl9K3Dbaf3;
		ipr5ZsGQYYvl9K3Dbaf4.Boundary.AddRange(list_);
		ernry6GrHuHLpMWP7Syh_0.Slabs.Add(ipr5ZsGQYYvl9K3Dbaf4);
	}

	private static void T9WNa9VNc0a(JObject jobject_0, DWBjYFGQ3BO8soHeB39m dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0)
	{
		if (F3XNaXVVGXG(jobject_0, ernry6GrHuHLpMWP7Syh_0.Grids, out List<HtVec> list_, out string string_))
		{
			double num = lGNNaWInZlG(list_);
			if (num >= 0.02)
			{
				WSMqmiG6eunJ3srIZ3lB wSMqmiG6eunJ3srIZ3lB = new WSMqmiG6eunJ3srIZ3lB();
				wSMqmiG6eunJ3srIZ3lB.LevelName = dwbjYFGQ3BO8soHeB39m_0.Name;
				wSMqmiG6eunJ3srIZ3lB.Name = WM8Na4FZSeB(jobject_0, "name") ?? $"OP_{dwbjYFGQ3BO8soHeB39m_0.StoryIndex}_{ernry6GrHuHLpMWP7Syh_0.Openings.Count + 1}";
				wSMqmiG6eunJ3srIZ3lB.Kind = WM8Na4FZSeB(jobject_0, "kind", "type") ?? "void";
				wSMqmiG6eunJ3srIZ3lB.AreaM2 = Math.Round(num, 3);
				WSMqmiG6eunJ3srIZ3lB wSMqmiG6eunJ3srIZ3lB2 = wSMqmiG6eunJ3srIZ3lB;
				wSMqmiG6eunJ3srIZ3lB2.Polygon.AddRange(list_);
				ernry6GrHuHLpMWP7Syh_0.Openings.Add(wSMqmiG6eunJ3srIZ3lB2);
			}
		}
		else
		{
			ernry6GrHuHLpMWP7Syh_0.Errors.Add("Lỗ mở tầng '" + dwbjYFGQ3BO8soHeB39m_0.Name + "': " + string_);
		}
	}

	private static void iBSNaxFOJAl(JObject jobject_0, DWBjYFGQ3BO8soHeB39m dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0)
	{
		if (!F3XNaXVVGXG(jobject_0, ernry6GrHuHLpMWP7Syh_0.Grids, out List<HtVec> list_, out string string_))
		{
			ernry6GrHuHLpMWP7Syh_0.Warnings.Add($"Phân vùng phòng tầng '{dwbjYFGQ3BO8soHeB39m_0.Name}' không đủ tọa độ ({string_}), bỏ qua.");
			return;
		}
		double num = lGNNaWInZlG(list_);
		if (num < 0.05)
		{
			return;
		}
		string text = WM8Na4FZSeB(jobject_0, "room_type", "roomType", "occupancy", "name") ?? "living_room";
		FloorUsageLoadPreset floorUsageLoadPreset = qmqNgpWnRGf(text);
		if (floorUsageLoadPreset != null && floorUsageLoadPreset.IsVoid)
		{
			WSMqmiG6eunJ3srIZ3lB wSMqmiG6eunJ3srIZ3lB = new WSMqmiG6eunJ3srIZ3lB();
			wSMqmiG6eunJ3srIZ3lB.LevelName = dwbjYFGQ3BO8soHeB39m_0.Name;
			wSMqmiG6eunJ3srIZ3lB.Name = WM8Na4FZSeB(jobject_0, "name") ?? $"VOID_{ernry6GrHuHLpMWP7Syh_0.Openings.Count + 1}";
			wSMqmiG6eunJ3srIZ3lB.Kind = "void";
			wSMqmiG6eunJ3srIZ3lB.AreaM2 = Math.Round(num, 3);
			WSMqmiG6eunJ3srIZ3lB wSMqmiG6eunJ3srIZ3lB2 = wSMqmiG6eunJ3srIZ3lB;
			wSMqmiG6eunJ3srIZ3lB2.Polygon.AddRange(list_);
			ernry6GrHuHLpMWP7Syh_0.Openings.Add(wSMqmiG6eunJ3srIZ3lB2);
			return;
		}
		double value = T2pNaohOig0(jobject_0, "sdl_knm2", "sdlKnM2", "dead_load") ?? ((floorUsageLoadPreset == null) ? 1.25 : d7ONaBfmXTG(floorUsageLoadPreset, jobject_0));
		double value2 = T2pNaohOig0(jobject_0, "live_knm2", "liveKnM2", "live_load") ?? floorUsageLoadPreset?.LiveKnM2 ?? 1.5;
		lEbTJcGQgWDAPlGcFF7D lEbTJcGQgWDAPlGcFF7D2 = new lEbTJcGQgWDAPlGcFF7D();
		lEbTJcGQgWDAPlGcFF7D2.LevelName = dwbjYFGQ3BO8soHeB39m_0.Name;
		object obj = WM8Na4FZSeB(jobject_0, "name");
		if (obj == null)
		{
			if (floorUsageLoadPreset == null)
			{
				obj = null;
			}
			else
			{
				obj = floorUsageLoadPreset.DisplayName;
				if (obj != null)
				{
					goto IL_00a7;
				}
			}
			obj = text;
		}
		goto IL_00a7;
		IL_00a7:
		lEbTJcGQgWDAPlGcFF7D2.Name = (string)obj;
		object obj2;
		if (floorUsageLoadPreset != null)
		{
			obj2 = floorUsageLoadPreset.Key;
			if (obj2 != null)
			{
				goto IL_00c0;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = text;
		goto IL_00c0;
		IL_00c0:
		lEbTJcGQgWDAPlGcFF7D2.RoomType = (string)obj2;
		lEbTJcGQgWDAPlGcFF7D2.AreaM2 = Math.Round(num, 3);
		lEbTJcGQgWDAPlGcFF7D2.SdlKnM2 = Math.Round(value, 3);
		lEbTJcGQgWDAPlGcFF7D2.LiveKnM2 = Math.Round(value2, 3);
		object obj3;
		if (floorUsageLoadPreset == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = floorUsageLoadPreset.Notes;
			if (obj3 != null)
			{
				goto IL_0102;
			}
		}
		obj3 = "Tải trọng phòng tùy chỉnh";
		goto IL_0102;
		IL_0102:
		lEbTJcGQgWDAPlGcFF7D2.Note = (string)obj3;
		lEbTJcGQgWDAPlGcFF7D lEbTJcGQgWDAPlGcFF7D3 = lEbTJcGQgWDAPlGcFF7D2;
		lEbTJcGQgWDAPlGcFF7D3.Polygon.AddRange(list_);
		ernry6GrHuHLpMWP7Syh_0.RoomZones.Add(lEbTJcGQgWDAPlGcFF7D3);
	}

	private static void ULkNamGvKjp(JObject jobject_0, DWBjYFGQ3BO8soHeB39m dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0)
	{
		string text = WM8Na4FZSeB(jobject_0, "wall_type", "wallType", "type") ?? "brick_100";
		WallLoadPreset wmfK9GNgDUtbOgxsYuZ3 = hLtNgtwys4T(text);
		double num = T2pNaohOig0(jobject_0, "q_unit_knm2", "qUnitKnM2") ?? wmfK9GNgDUtbOgxsYuZ3?.QUnitKnM2 ?? 2.2;
		double valueOrDefault = T2pNaohOig0(jobject_0, "opening_ratio", "openingRatio").GetValueOrDefault();
		valueOrDefault = Math.Max(0.0, Math.Min(0.95, valueOrDefault));
		double? num2 = T2pNaohOig0(jobject_0, "start_ratio", "startRatio");
		double? num3 = T2pNaohOig0(jobject_0, "end_ratio", "endRatio");
		double? num4 = T2pNaohOig0(jobject_0, "start_m", "startM");
		double? num5 = T2pNaohOig0(jobject_0, "end_m", "endM");
		double? num6 = T2pNaohOig0(jobject_0, "length_m", "lengthM");
		bool isPartial = false;
		bool isRelative = true;
		double num7 = 0.0;
		double num8 = 1.0;
		if (!num2.HasValue && !num3.HasValue)
		{
			if (num4.HasValue || num5.HasValue || num6.HasValue)
			{
				num7 = Math.Max(0.0, num4.GetValueOrDefault());
				num8 = num5 ?? (num7 + Math.Max(0.1, num6 ?? 1.0));
				isPartial = true;
				isRelative = false;
			}
		}
		else
		{
			num7 = Math.Max(0.0, Math.Min(1.0, num2.GetValueOrDefault()));
			num8 = Math.Max(num7 + 0.01, Math.Min(1.0, num3 ?? 1.0));
			isPartial = !(num7 <= 0.005) || num8 < 0.995;
			isRelative = true;
		}
		double? x = null;
		double? y = null;
		double? x2 = null;
		double? y2 = null;
		if (sMsNardF3VK(jobject_0, ernry6GrHuHLpMWP7Syh_0.Grids, out double double_, out double double_2, out double double_3, out double double_4, out string _))
		{
			x = double_;
			y = double_2;
			x2 = double_3;
			y2 = double_4;
		}
		p7Smj1G6NKXM5gkrStIW p7Smj1G6NKXM5gkrStIW2 = new p7Smj1G6NKXM5gkrStIW();
		p7Smj1G6NKXM5gkrStIW2.LevelName = dwbjYFGQ3BO8soHeB39m_0.Name;
		p7Smj1G6NKXM5gkrStIW2.TargetBeamQuery = WM8Na4FZSeB(jobject_0, "beam", "beam_name", "beamName") ?? string.Empty;
		p7Smj1G6NKXM5gkrStIW2.X1 = x;
		p7Smj1G6NKXM5gkrStIW2.Y1 = y;
		p7Smj1G6NKXM5gkrStIW2.X2 = x2;
		p7Smj1G6NKXM5gkrStIW2.Y2 = y2;
		object obj;
		if (wmfK9GNgDUtbOgxsYuZ3 == null)
		{
			obj = null;
		}
		else
		{
			obj = wmfK9GNgDUtbOgxsYuZ3.Key;
			if (obj != null)
			{
				goto IL_02b0;
			}
		}
		obj = text;
		goto IL_02b0;
		IL_02b0:
		p7Smj1G6NKXM5gkrStIW2.WallType = (string)obj;
		p7Smj1G6NKXM5gkrStIW2.QUnitKnM2 = num;
		p7Smj1G6NKXM5gkrStIW2.HStoryM = dwbjYFGQ3BO8soHeB39m_0.StoryHeightM;
		p7Smj1G6NKXM5gkrStIW2.OpeningRatio = valueOrDefault;
		p7Smj1G6NKXM5gkrStIW2.IsPartial = isPartial;
		p7Smj1G6NKXM5gkrStIW2.IsRelative = isRelative;
		p7Smj1G6NKXM5gkrStIW2.Dist1 = num7;
		p7Smj1G6NKXM5gkrStIW2.Dist2 = num8;
		p7Smj1G6NKXM5gkrStIW p7Smj1G6NKXM5gkrStIW3 = p7Smj1G6NKXM5gkrStIW2;
		double? num9 = T2pNaohOig0(jobject_0, "wall_height_m", "wallHeightM", "height_m") ?? wmfK9GNgDUtbOgxsYuZ3?.DefaultHeightM;
		double? num10 = T2pNaohOig0(jobject_0, "q_line_knm", "qLineKnm");
		if (num10.HasValue)
		{
			p7Smj1G6NKXM5gkrStIW3.QNetKnM = Math.Round(num10.Value, 3);
			p7Smj1G6NKXM5gkrStIW3.HNetM = num9 ?? dwbjYFGQ3BO8soHeB39m_0.StoryHeightM;
			p7Smj1G6NKXM5gkrStIW3.Breakdown = $"Chỉ định trực tiếp q_wall = {p7Smj1G6NKXM5gkrStIW3.QNetKnM:0.##} kN/m";
		}
		else if (wmfK9GNgDUtbOgxsYuZ3 == null || !wmfK9GNgDUtbOgxsYuZ3.IsDirectLineLoad)
		{
			p7Smj1G6NKXM5gkrStIW3.HNetM = ((!num9.HasValue) ? (-1.0) : Math.Max(0.2, num9.Value));
		}
		else
		{
			p7Smj1G6NKXM5gkrStIW3.HNetM = num9 ?? wmfK9GNgDUtbOgxsYuZ3.DefaultHeightM ?? 1.0;
			p7Smj1G6NKXM5gkrStIW3.QNetKnM = Math.Round(num * (1.0 - valueOrDefault), 3);
			p7Smj1G6NKXM5gkrStIW3.Breakdown = $"{wmfK9GNgDUtbOgxsYuZ3.Key}: {num:0.##}*(1-{valueOrDefault:0.##}) = {p7Smj1G6NKXM5gkrStIW3.QNetKnM:0.##} kN/m";
		}
		ernry6GrHuHLpMWP7Syh_0.WallLoads.Add(p7Smj1G6NKXM5gkrStIW3);
	}

	private static void p7uNajVUPkM(JObject jobject_0, DWBjYFGQ3BO8soHeB39m dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0)
	{
		string text = WM8Na4FZSeB(jobject_0, "wall_type", "wallType", "type") ?? "brick_100";
		WallLoadPreset wmfK9GNgDUtbOgxsYuZ3 = hLtNgtwys4T(text);
		double totalWeightKn = T2pNaohOig0(jobject_0, "q_unit_knm2", "qUnitKnM2") ?? wmfK9GNgDUtbOgxsYuZ3?.QUnitKnM2 ?? 2.2;
		double openingRatio = Math.Max(0.0, Math.Min(0.95, T2pNaohOig0(jobject_0, "opening_ratio", "openingRatio").GetValueOrDefault()));
		double num = T2pNaohOig0(jobject_0, "length_m", "lengthM").GetValueOrDefault();
		if (!(num > 0.01) && sMsNardF3VK(jobject_0, ernry6GrHuHLpMWP7Syh_0.Grids, out double double_, out double double_2, out double double_3, out double double_4, out string string_))
		{
			num = w0FNa1ME05G(double_, double_2, double_3, double_4);
		}
		double? num2;
		double? num3;
		List<akYCubG625vGwhnWnCFX> partitions;
		akYCubG625vGwhnWnCFX akYCubG625vGwhnWnCFX2;
		object obj;
		if (num > 0.05)
		{
			double? xP = T2pNaohOig0(jobject_0, "x_m", "xM", "x");
			double? yP = T2pNaohOig0(jobject_0, "y_m", "yM", "y");
			if (!xP.HasValue && sMsNardF3VK(jobject_0, ernry6GrHuHLpMWP7Syh_0.Grids, out double double_5, out double double_6, out double double_7, out double double_8, out string_))
			{
				xP = 0.5 * (double_5 + double_7);
				yP = 0.5 * (double_6 + double_8);
			}
			num2 = T2pNaohOig0(jobject_0, "wall_height_m", "wallHeightM", "height_m") ?? wmfK9GNgDUtbOgxsYuZ3?.DefaultHeightM;
			num3 = T2pNaohOig0(jobject_0, "zone_area_m2", "zoneAreaM2", "area_m2");
			partitions = ernry6GrHuHLpMWP7Syh_0.Partitions;
			akYCubG625vGwhnWnCFX2 = new akYCubG625vGwhnWnCFX
			{
				LevelName = dwbjYFGQ3BO8soHeB39m_0.Name,
				TargetSlabQuery = (WM8Na4FZSeB(jobject_0, "slab", "slab_name", "slabName") ?? string.Empty),
				XP = xP,
				YP = yP
			};
			if (wmfK9GNgDUtbOgxsYuZ3 == null)
			{
				obj = null;
			}
			else
			{
				obj = wmfK9GNgDUtbOgxsYuZ3.Key;
				if (obj != null)
				{
					goto IL_024f;
				}
			}
			obj = text;
			goto IL_024f;
		}
		ernry6GrHuHLpMWP7Syh_0.Warnings.Add("Tường xây trên sàn tầng '" + dwbjYFGQ3BO8soHeB39m_0.Name + "' thiếu chiều dài 'length_m' hợp lệ, bỏ qua.");
		return;
		IL_024f:
		akYCubG625vGwhnWnCFX2.WallType = (string)obj;
		akYCubG625vGwhnWnCFX2.LengthM = Math.Round(num, 3);
		akYCubG625vGwhnWnCFX2.HNetM = ((!num2.HasValue) ? (-1.0) : Math.Max(0.2, num2.Value));
		akYCubG625vGwhnWnCFX2.OpeningRatio = openingRatio;
		akYCubG625vGwhnWnCFX2.ZoneAreaM2 = num3.GetValueOrDefault();
		akYCubG625vGwhnWnCFX2.TotalWeightKn = totalWeightKn;
		partitions.Add(akYCubG625vGwhnWnCFX2);
	}

	private static void vFtNaNQ2cq9(JObject jobject_0, DWBjYFGQ3BO8soHeB39m dwbjYFGQ3BO8soHeB39m_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0)
	{
		double? num = T2pNaohOig0(jobject_0, "dead_line_knm", "deadLineKnm", "sdl_line_knm");
		double? num2 = T2pNaohOig0(jobject_0, "live_line_knm", "liveLineKnm");
		double? x = null;
		double? y = null;
		double? x2 = null;
		double? y2 = null;
		if (sMsNardF3VK(jobject_0, ernry6GrHuHLpMWP7Syh_0.Grids, out double double_, out double double_2, out double double_3, out double double_4, out string _))
		{
			x = double_;
			y = double_2;
			x2 = double_3;
			y2 = double_4;
		}
		double num3;
		double num4;
		string breakdown;
		if (num.HasValue || num2.HasValue)
		{
			num3 = Math.Max(0.0, num.GetValueOrDefault());
			num4 = Math.Max(0.0, num2.GetValueOrDefault());
			breakdown = $"Chỉ định trực tiếp: SDL_line={num3:0.##} kN/m, LIVE_line={num4:0.##} kN/m";
		}
		else
		{
			double num5 = Math.Max(0.5, T2pNaohOig0(jobject_0, "flight_length_m", "flightLengthM", "length_m") ?? 3.6);
			double num6 = Math.Max(0.08, (T2pNaohOig0(jobject_0, "waist_thickness_mm", "waistThicknessMm") ?? 130.0) / 1000.0);
			double num7 = Math.Max(0.1, T2pNaohOig0(jobject_0, "step_rise_m", "stepRiseM") ?? 0.17);
			double num8 = Math.Max(0.18, T2pNaohOig0(jobject_0, "step_run_m", "stepRunM") ?? 0.26);
			double num9 = Math.Max(0.0, T2pNaohOig0(jobject_0, "sdl_knm2", "sdlKnM2") ?? 1.8);
			double num10 = Math.Max(0.0, T2pNaohOig0(jobject_0, "live_knm2", "liveKnM2") ?? 3.0);
			int num11 = Math.Max(1, (int)Math.Round(T2pNaohOig0(jobject_0, "num_supports", "numSupports") ?? 2.0));
			double val = num8 / Math.Sqrt(num8 * num8 + num7 * num7);
			double num12 = 25.0 * (num6 / Math.Max(0.5, val)) + 20.0 * (0.5 * num7);
			num3 = Math.Round((num12 + num9) * num5 / (double)num11, 3);
			num4 = Math.Round(num10 * num5 / (double)num11, 3);
			breakdown = $"Nhịp chiếu L={num5:0.##}m, bản t={num6 * 1000.0:0}mm, g_proj={num12 + num9:0.##} kN/m2 / {num11} gối => SDL={num3:0.##} kN/m, LIVE={num4:0.##} kN/m";
		}
		ernry6GrHuHLpMWP7Syh_0.Stairs.Add(new yZ5RUyG6ach7Skvuh6hg
		{
			LevelName = dwbjYFGQ3BO8soHeB39m_0.Name,
			Name = (WM8Na4FZSeB(jobject_0, "name") ?? $"Stair_{dwbjYFGQ3BO8soHeB39m_0.StoryIndex}_{ernry6GrHuHLpMWP7Syh_0.Stairs.Count + 1}"),
			TargetBeamQuery = (WM8Na4FZSeB(jobject_0, "beam", "beam_name", "beamName") ?? string.Empty),
			X1 = x,
			Y1 = y,
			X2 = x2,
			Y2 = y2,
			DeadLineKnM = num3,
			LiveLineKnM = num4,
			Breakdown = breakdown
		});
	}

	private static void CD1NacRWUgx(ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0)
	{
		for (int i = 0; i < ernry6GrHuHLpMWP7Syh_0.Openings.Count; i++)
		{
			WSMqmiG6eunJ3srIZ3lB wSMqmiG6eunJ3srIZ3lB = ernry6GrHuHLpMWP7Syh_0.Openings[i];
			ipr5ZsGQYYvl9K3Dbaf2 ipr5ZsGQYYvl9K3Dbaf3 = mF8NaSORy1i(ernry6GrHuHLpMWP7Syh_0.Slabs, wSMqmiG6eunJ3srIZ3lB.LevelName, wSMqmiG6eunJ3srIZ3lB.Polygon);
			if (ipr5ZsGQYYvl9K3Dbaf3 == null)
			{
				ernry6GrHuHLpMWP7Syh_0.Warnings.Add($"Lỗ mở '{wSMqmiG6eunJ3srIZ3lB.Name}' tại tầng '{wSMqmiG6eunJ3srIZ3lB.LevelName}' không nằm trong ô sàn nào được khai báo.");
			}
			else
			{
				ipr5ZsGQYYvl9K3Dbaf3.Holes.Add(wSMqmiG6eunJ3srIZ3lB);
				wSMqmiG6eunJ3srIZ3lB.MatchedHostSlab = true;
			}
		}
		foreach (ipr5ZsGQYYvl9K3Dbaf2 slab in ernry6GrHuHLpMWP7Syh_0.Slabs)
		{
			List<lEbTJcGQgWDAPlGcFF7D> list = ernry6GrHuHLpMWP7Syh_0.RoomZones.Where((lEbTJcGQgWDAPlGcFF7D z) => string.Equals(z.LevelName, slab.LevelName, StringComparison.OrdinalIgnoreCase) && yakNa5dKtOp(C1QNa8q9swt(z.Polygon), slab.Boundary)).ToList();
			if (list.Count != 1 || !(list[0].AreaM2 >= slab.AreaM2 * 0.45))
			{
				if (list.Count <= 1)
				{
					continue;
				}
				double num = list.Sum((lEbTJcGQgWDAPlGcFF7D z) => z.AreaM2);
				if (num > 0.1)
				{
					double value = list.Sum((lEbTJcGQgWDAPlGcFF7D z) => z.SdlKnM2 * z.AreaM2) / num;
					double value2 = list.Sum((lEbTJcGQgWDAPlGcFF7D z) => z.LiveKnM2 * z.AreaM2) / num;
					slab.SdlKnM2 = Math.Round(value, 3);
					slab.LiveKnM2 = Math.Round(value2, 3);
					slab.LoadNote = $"Tổng hợp {list.Count} phòng ({string.Join(", ", list.Select((lEbTJcGQgWDAPlGcFF7D z) => z.Name).Take(3))})";
				}
			}
			else
			{
				slab.SdlKnM2 = list[0].SdlKnM2;
				slab.LiveKnM2 = list[0].LiveKnM2;
				slab.RoomType = list[0].RoomType;
				slab.LoadNote = "Vùng phòng '" + list[0].Name + "'";
			}
		}
		for (int num2 = 0; num2 < ernry6GrHuHLpMWP7Syh_0.WallLoads.Count; num2++)
		{
			p7Smj1G6NKXM5gkrStIW p7Smj1G6NKXM5gkrStIW2 = ernry6GrHuHLpMWP7Syh_0.WallLoads[num2];
			bnT8W8GQ2tYGUQw103nl bnT8W8GQ2tYGUQw103nl2 = g1qNafAgv9h(ernry6GrHuHLpMWP7Syh_0.Beams, p7Smj1G6NKXM5gkrStIW2.LevelName, p7Smj1G6NKXM5gkrStIW2.TargetBeamQuery, p7Smj1G6NKXM5gkrStIW2.X1, p7Smj1G6NKXM5gkrStIW2.Y1, p7Smj1G6NKXM5gkrStIW2.X2, p7Smj1G6NKXM5gkrStIW2.Y2);
			if (bnT8W8GQ2tYGUQw103nl2 != null)
			{
				p7Smj1G6NKXM5gkrStIW2.MatchedBeam = bnT8W8GQ2tYGUQw103nl2;
				p7Smj1G6NKXM5gkrStIW2.HBeamM = bnT8W8GQ2tYGUQw103nl2.HMm / 1000.0;
				if (string.IsNullOrEmpty(p7Smj1G6NKXM5gkrStIW2.Breakdown))
				{
					double value3 = ((!(p7Smj1G6NKXM5gkrStIW2.HNetM <= 0.0)) ? p7Smj1G6NKXM5gkrStIW2.HNetM : Math.Max(0.2, p7Smj1G6NKXM5gkrStIW2.HStoryM - p7Smj1G6NKXM5gkrStIW2.HBeamM));
					p7Smj1G6NKXM5gkrStIW2.HNetM = Math.Round(value3, 3);
					p7Smj1G6NKXM5gkrStIW2.QNetKnM = Math.Round(p7Smj1G6NKXM5gkrStIW2.QUnitKnM2 * p7Smj1G6NKXM5gkrStIW2.HNetM * (1.0 - p7Smj1G6NKXM5gkrStIW2.OpeningRatio), 3);
					p7Smj1G6NKXM5gkrStIW2.Breakdown = $"{p7Smj1G6NKXM5gkrStIW2.WallType}: {p7Smj1G6NKXM5gkrStIW2.QUnitKnM2:0.##} * ({p7Smj1G6NKXM5gkrStIW2.HStoryM:0.##}-{p7Smj1G6NKXM5gkrStIW2.HBeamM:0.##}={p7Smj1G6NKXM5gkrStIW2.HNetM:0.##}m) * (1-{p7Smj1G6NKXM5gkrStIW2.OpeningRatio:0.##}) = {p7Smj1G6NKXM5gkrStIW2.QNetKnM:0.##} kN/m";
				}
			}
			else
			{
				ernry6GrHuHLpMWP7Syh_0.Warnings.Add($"Tải tường '{p7Smj1G6NKXM5gkrStIW2.WallType}' tại tầng '{p7Smj1G6NKXM5gkrStIW2.LevelName}' (beam='{p7Smj1G6NKXM5gkrStIW2.TargetBeamQuery}') không khớp với dầm nào — bỏ qua khi dựng.");
			}
		}
		for (int num3 = 0; num3 < ernry6GrHuHLpMWP7Syh_0.Partitions.Count; num3++)
		{
			akYCubG625vGwhnWnCFX akYCubG625vGwhnWnCFX2 = ernry6GrHuHLpMWP7Syh_0.Partitions[num3];
			double totalWeightKn = akYCubG625vGwhnWnCFX2.TotalWeightKn;
			ipr5ZsGQYYvl9K3Dbaf2 ipr5ZsGQYYvl9K3Dbaf4 = sgwNayDgcsD(ernry6GrHuHLpMWP7Syh_0.Slabs, akYCubG625vGwhnWnCFX2.LevelName, akYCubG625vGwhnWnCFX2.TargetSlabQuery, akYCubG625vGwhnWnCFX2.XP, akYCubG625vGwhnWnCFX2.YP);
			if (ipr5ZsGQYYvl9K3Dbaf4 == null)
			{
				ernry6GrHuHLpMWP7Syh_0.Warnings.Add($"Vách ngăn trên sàn '{akYCubG625vGwhnWnCFX2.WallType}' tại tầng '{akYCubG625vGwhnWnCFX2.LevelName}' không tìm thấy ô sàn chứa.");
				continue;
			}
			double num4 = PD3NaQUi3On(ernry6GrHuHLpMWP7Syh_0, akYCubG625vGwhnWnCFX2.LevelName)?.StoryHeightM ?? 3.3;
			double num5 = ipr5ZsGQYYvl9K3Dbaf4.ThicknessMm / 1000.0;
			double num6 = ((!(akYCubG625vGwhnWnCFX2.HNetM <= 0.0)) ? akYCubG625vGwhnWnCFX2.HNetM : Math.Max(0.2, num4 - num5));
			double num7 = Math.Round(akYCubG625vGwhnWnCFX2.LengthM * totalWeightKn * num6 * (1.0 - akYCubG625vGwhnWnCFX2.OpeningRatio), 2);
			double num8 = ((!(akYCubG625vGwhnWnCFX2.ZoneAreaM2 <= 0.2)) ? akYCubG625vGwhnWnCFX2.ZoneAreaM2 : Math.Max(0.5, ipr5ZsGQYYvl9K3Dbaf4.AreaM2));
			double num9 = Math.Round(num7 / num8, 3);
			akYCubG625vGwhnWnCFX2.MatchedSlab = ipr5ZsGQYYvl9K3Dbaf4;
			akYCubG625vGwhnWnCFX2.HNetM = Math.Round(num6, 3);
			akYCubG625vGwhnWnCFX2.TotalWeightKn = num7;
			akYCubG625vGwhnWnCFX2.ZoneAreaM2 = Math.Round(num8, 2);
			akYCubG625vGwhnWnCFX2.QEqKnM2 = num9;
			akYCubG625vGwhnWnCFX2.Breakdown = $"L={akYCubG625vGwhnWnCFX2.LengthM:0.##}m * H={akYCubG625vGwhnWnCFX2.HNetM:0.##}m * {totalWeightKn:0.##} * (1-{akYCubG625vGwhnWnCFX2.OpeningRatio:0.##}) = {num7:0.##} kN / {num8:0.##} m2 = {num9:0.##} kN/m2";
			ipr5ZsGQYYvl9K3Dbaf4.PartitionWallKnM2 = Math.Round(ipr5ZsGQYYvl9K3Dbaf4.PartitionWallKnM2 + num9, 3);
		}
		for (int num10 = 0; num10 < ernry6GrHuHLpMWP7Syh_0.Stairs.Count; num10++)
		{
			yZ5RUyG6ach7Skvuh6hg yZ5RUyG6ach7Skvuh6hg2 = ernry6GrHuHLpMWP7Syh_0.Stairs[num10];
			bnT8W8GQ2tYGUQw103nl bnT8W8GQ2tYGUQw103nl3 = g1qNafAgv9h(ernry6GrHuHLpMWP7Syh_0.Beams, yZ5RUyG6ach7Skvuh6hg2.LevelName, yZ5RUyG6ach7Skvuh6hg2.TargetBeamQuery, yZ5RUyG6ach7Skvuh6hg2.X1, yZ5RUyG6ach7Skvuh6hg2.Y1, yZ5RUyG6ach7Skvuh6hg2.X2, yZ5RUyG6ach7Skvuh6hg2.Y2);
			if (bnT8W8GQ2tYGUQw103nl3 != null)
			{
				yZ5RUyG6ach7Skvuh6hg2.MatchedBeam = bnT8W8GQ2tYGUQw103nl3;
				continue;
			}
			ernry6GrHuHLpMWP7Syh_0.Warnings.Add($"Phản lực cầu thang '{yZ5RUyG6ach7Skvuh6hg2.Name}' tại tầng '{yZ5RUyG6ach7Skvuh6hg2.LevelName}' không khớp dầm đích.");
		}
	}

	private static void km9NaTWXw1k(HtFemEngine yju4XAN5B8vaWQyoLta7_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0, bool bool_0, bool bool_1, HTAnalysisViewModel? uiVm, ArchitecturalImportResult architecturalImportResult_0)
	{
		FemLoadToolExecutor.iYoCUHRZkF2("Arch Blueprint: " + ernry6GrHuHLpMWP7Syh_0.ProjectName);
		if (bool_0)
		{
			yju4XAN5B8vaWQyoLta7_0.I6yN56wk26Q(1);
			yju4XAN5B8vaWQyoLta7_0.Grids.Clear();
			yju4XAN5B8vaWQyoLta7_0.Levels.Clear();
		}
		FemMaterialLibrary.DTRNIPNUej2(yju4XAN5B8vaWQyoLta7_0);
		HtMaterialDefinition? htMaterialDefinition2 = FemMaterialLibrary.qFMNIb6bvUq(yju4XAN5B8vaWQyoLta7_0, ernry6GrHuHLpMWP7Syh_0.ConcreteGrade);
		if (htMaterialDefinition2 == null)
		{
			htMaterialDefinition2 = FemMaterialLibrary.qFMNIb6bvUq(yju4XAN5B8vaWQyoLta7_0, "B25");
			if (htMaterialDefinition2 == null)
			{
				goto IL_0067;
			}
		}
		else if (htMaterialDefinition2 == null)
		{
			goto IL_0067;
		}
		object obj = htMaterialDefinition2.Name;
		if (obj == null)
		{
			goto IL_0069;
		}
		goto IL_0070;
		IL_0067:
		obj = null;
		goto IL_0069;
		IL_0069:
		obj = "B25";
		goto IL_0070;
		IL_0070:
		string materialName = (string)obj;
		List<double> coordsX = ernry6GrHuHLpMWP7Syh_0.Grids.CoordsX;
		List<double> coordsY = ernry6GrHuHLpMWP7Syh_0.Grids.CoordsY;
		List<double> ilist_ = ernry6GrHuHLpMWP7Syh_0.Stories.Select((DWBjYFGQ3BO8soHeB39m s) => s.ElevationM).ToList();
		List<string> namesX = ernry6GrHuHLpMWP7Syh_0.Grids.NamesX;
		List<string> namesY = ernry6GrHuHLpMWP7Syh_0.Grids.NamesY;
		List<string> levelNames = ernry6GrHuHLpMWP7Syh_0.Stories.Select((DWBjYFGQ3BO8soHeB39m s) => s.Name).ToList();
		FemGridHelper.U5oNSsfjV9g(yju4XAN5B8vaWQyoLta7_0, coordsX, coordsY, ilist_, namesX, namesY, levelNames);
		foreach (NGplGNGQbRl3ic1QSIBF column in ernry6GrHuHLpMWP7Syh_0.Columns)
		{
			HtLevel htLevel = FemGridHelper.YncNSCI2Lrq(yju4XAN5B8vaWQyoLta7_0, column.FromLevel) ?? FemGridHelper.wZVNSLFFZ1x(yju4XAN5B8vaWQyoLta7_0).FirstOrDefault();
			HtLevel htLevel2 = FemGridHelper.YncNSCI2Lrq(yju4XAN5B8vaWQyoLta7_0, column.ToLevel) ?? FemGridHelper.wZVNSLFFZ1x(yju4XAN5B8vaWQyoLta7_0).LastOrDefault();
			if (htLevel == null || htLevel2 == null)
			{
				continue;
			}
			HtSectionCatalogItem htSectionCatalogItem_ = FemMaterialLibrary.JvJNIyWRyrT(yju4XAN5B8vaWQyoLta7_0, "Column", column.BMm, column.HMm, materialName);
			int count = yju4XAN5B8vaWQyoLta7_0.Columns.Count;
			FemModelEditResult femModelEditResult = FemGridHelper.wSxNSe721MG(yju4XAN5B8vaWQyoLta7_0, column.X, column.Y, htLevel, htLevel2, htSectionCatalogItem_, column.RotationDeg);
			if (!femModelEditResult.Ok && femModelEditResult.Errors.Count > 0)
			{
				architecturalImportResult_0.ValidationWarnings.AddRange(femModelEditResult.Errors);
			}
			for (int num = count; num < yju4XAN5B8vaWQyoLta7_0.Columns.Count; num++)
			{
				HtColumn htColumn = yju4XAN5B8vaWQyoLta7_0.Columns[num];
				if (htColumn != null && !string.IsNullOrWhiteSpace(column.Name))
				{
					htColumn.Name = ((yju4XAN5B8vaWQyoLta7_0.Columns.Count - count != 1) ? $"{column.Name}_T{htColumn.Story}" : column.Name);
				}
			}
		}
		Dictionary<bnT8W8GQ2tYGUQw103nl, HtBeam> dictionary = new Dictionary<bnT8W8GQ2tYGUQw103nl, HtBeam>();
		foreach (bnT8W8GQ2tYGUQw103nl beam in ernry6GrHuHLpMWP7Syh_0.Beams)
		{
			HtLevel htLevel3 = FemGridHelper.YncNSCI2Lrq(yju4XAN5B8vaWQyoLta7_0, beam.LevelName);
			if (htLevel3 == null)
			{
				continue;
			}
			HtSectionCatalogItem section = FemMaterialLibrary.JvJNIyWRyrT(yju4XAN5B8vaWQyoLta7_0, "Beam", beam.BMm, beam.HMm, materialName);
			int count2 = yju4XAN5B8vaWQyoLta7_0.Beams.Count;
			FemModelEditResult femModelEditResult2 = FemModelEditHelper.AddBeam(yju4XAN5B8vaWQyoLta7_0, beam.X1, beam.Y1, htLevel3.Elevation, beam.X2, beam.Y2, htLevel3.Elevation, section, beam.Name);
			if (!femModelEditResult2.Ok && femModelEditResult2.Errors.Count > 0)
			{
				architecturalImportResult_0.ValidationWarnings.AddRange(femModelEditResult2.Errors);
			}
			if (yju4XAN5B8vaWQyoLta7_0.Beams.Count <= count2)
			{
				HtBeam htBeam = t8nNaIae4uc(yju4XAN5B8vaWQyoLta7_0, beam.LevelName, htLevel3.StoryIndex, beam.X1, beam.Y1, beam.X2, beam.Y2);
				if (htBeam != null)
				{
					dictionary[beam] = htBeam;
				}
			}
			else
			{
				dictionary[beam] = yju4XAN5B8vaWQyoLta7_0.Beams[yju4XAN5B8vaWQyoLta7_0.Beams.Count - 1];
			}
		}
		FemLoadToolExecutor.Pk9CUeqwt4H(yju4XAN5B8vaWQyoLta7_0);
		e0NNaG0V7Qa(yju4XAN5B8vaWQyoLta7_0, "WALL", "Dead", 0.0);
		e0NNaG0V7Qa(yju4XAN5B8vaWQyoLta7_0, "SDL", "Dead", 0.0);
		e0NNaG0V7Qa(yju4XAN5B8vaWQyoLta7_0, "LIVE", "Live", 0.0);
		foreach (ipr5ZsGQYYvl9K3Dbaf2 slab in ernry6GrHuHLpMWP7Syh_0.Slabs)
		{
			HtLevel QwoGrbjjxoX = FemGridHelper.YncNSCI2Lrq(yju4XAN5B8vaWQyoLta7_0, slab.LevelName);
			if (QwoGrbjjxoX == null)
			{
				continue;
			}
			HtSectionCatalogItem htSectionCatalogItem_2 = FemMaterialLibrary.aLmNISU3BSZ(yju4XAN5B8vaWQyoLta7_0, slab.ThicknessMm, materialName);
			int count3 = yju4XAN5B8vaWQyoLta7_0.Slabs.Count;
			FemModelEditResult femModelEditResult3 = FemModelEditHelper.q9YNyQqpJMp(yju4XAN5B8vaWQyoLta7_0, slab.Boundary, QwoGrbjjxoX.StoryIndex, htSectionCatalogItem_2, slab.SdlKnM2, slab.LiveKnM2, slab.Name);
			if (!femModelEditResult3.Ok && femModelEditResult3.Errors.Count > 0)
			{
				architecturalImportResult_0.ValidationWarnings.AddRange(femModelEditResult3.Errors);
			}
			if (yju4XAN5B8vaWQyoLta7_0.Slabs.Count <= count3)
			{
				continue;
			}
			HtSlab htSlab = yju4XAN5B8vaWQyoLta7_0.Slabs[yju4XAN5B8vaWQyoLta7_0.Slabs.Count - 1];
			htSlab.IsPureOpening = false;
			htSlab.QDead = slab.SdlKnM2;
			htSlab.QLive = slab.LiveKnM2;
			htSlab.CaseLoads["SDL"] = slab.SdlKnM2;
			htSlab.CaseLoads["LIVE"] = slab.LiveKnM2;
			if (!(slab.PartitionWallKnM2 <= 0.0001))
			{
				htSlab.CaseLoads["WALL"] = slab.PartitionWallKnM2;
			}
			for (int num2 = 0; num2 < slab.Holes.Count; num2++)
			{
				List<HtVec> item = slab.Holes[num2].Polygon.Select((HtVec p) => new HtVec(Math.Round(p.X, 4), Math.Round(p.Y, 4), QwoGrbjjxoX.Elevation)).ToList();
				htSlab.Holes.Add(item);
			}
		}
		foreach (p7Smj1G6NKXM5gkrStIW wallLoad in ernry6GrHuHLpMWP7Syh_0.WallLoads)
		{
			if (wallLoad.MatchedBeam != null && !(wallLoad.QNetKnM <= 0.0001) && dictionary.TryGetValue(wallLoad.MatchedBeam, out var value) && value != null)
			{
				value.FrameLoads.Add(new HtFrameLoadAssignment
				{
					LoadCase = "WALL",
					Kind = (wallLoad.IsPartial ? HtFrameLoadKind.Partial : HtFrameLoadKind.Uniform),
					CoordSys = HtFrameLoadCoordSys.GravityZ,
					Q1 = wallLoad.QNetKnM,
					Q2 = wallLoad.QNetKnM,
					Dist1 = ((!wallLoad.IsPartial) ? 0.0 : wallLoad.Dist1),
					Dist2 = (wallLoad.IsPartial ? wallLoad.Dist2 : 1.0),
					IsRelative = (!wallLoad.IsPartial || wallLoad.IsRelative),
					SourceTag = "ARCH_BLUEPRINT"
				});
				double num3 = value.FrameLoads.Where((HtFrameLoadAssignment fl) => fl.LoadCase.Equals("WALL", StringComparison.OrdinalIgnoreCase) && fl.Kind == HtFrameLoadKind.Uniform && fl.CoordSys == HtFrameLoadCoordSys.GravityZ).Sum((HtFrameLoadAssignment fl) => fl.Q1);
				if (num3 > 0.0)
				{
					value.CaseLineLoads["WALL"] = num3;
					value.QWall = num3;
				}
			}
		}
		foreach (yZ5RUyG6ach7Skvuh6hg stair in ernry6GrHuHLpMWP7Syh_0.Stairs)
		{
			if (stair.MatchedBeam != null && dictionary.TryGetValue(stair.MatchedBeam, out var value2) && value2 != null)
			{
				if (!(stair.DeadLineKnM <= 0.0001))
				{
					value2.FrameLoads.Add(new HtFrameLoadAssignment
					{
						LoadCase = "SDL",
						Kind = (stair.IsPartial ? HtFrameLoadKind.Partial : HtFrameLoadKind.Uniform),
						CoordSys = HtFrameLoadCoordSys.GravityZ,
						Q1 = stair.DeadLineKnM,
						Q2 = stair.DeadLineKnM,
						Dist1 = ((!stair.IsPartial) ? 0.0 : stair.Dist1),
						Dist2 = ((!stair.IsPartial) ? 1.0 : stair.Dist2),
						IsRelative = (!stair.IsPartial || stair.IsRelative),
						SourceTag = "ARCH_BLUEPRINT_STAIR"
					});
				}
				if (stair.LiveLineKnM > 0.0001)
				{
					value2.FrameLoads.Add(new HtFrameLoadAssignment
					{
						LoadCase = "LIVE",
						Kind = (stair.IsPartial ? HtFrameLoadKind.Partial : HtFrameLoadKind.Uniform),
						CoordSys = HtFrameLoadCoordSys.GravityZ,
						Q1 = stair.LiveLineKnM,
						Q2 = stair.LiveLineKnM,
						Dist1 = (stair.IsPartial ? stair.Dist1 : 0.0),
						Dist2 = ((!stair.IsPartial) ? 1.0 : stair.Dist2),
						IsRelative = (!stair.IsPartial || stair.IsRelative),
						SourceTag = "ARCH_BLUEPRINT_STAIR"
					});
				}
			}
		}
		double num4 = ((yju4XAN5B8vaWQyoLta7_0.Levels.Count <= 0) ? 0.0 : yju4XAN5B8vaWQyoLta7_0.Levels.Min((HtLevel l) => l.Elevation));
		yju4XAN5B8vaWQyoLta7_0.Diaphragms.Clear();
		foreach (HtLevel item2 in yju4XAN5B8vaWQyoLta7_0.Levels.OrderBy((HtLevel l) => l.Elevation))
		{
			if (!(item2.Elevation <= num4 + 0.05))
			{
				yju4XAN5B8vaWQyoLta7_0.Diaphragms.Add(new StoryDiaphragm
				{
					Name = "D1",
					Story = item2.StoryIndex,
					Z = item2.Elevation,
					Mode = HtDiaphragmMode.Rigid,
					AutoCenter = true
				});
			}
		}
		foreach (HtColumn column2 in yju4XAN5B8vaWQyoLta7_0.Columns)
		{
			if (column2?.NBot != null && Math.Abs(column2.NBot.Z - num4) <= 0.05)
			{
				column2.NBot.Restraints = new bool[6] { true, true, true, true, true, true };
			}
		}
		if (ernry6GrHuHLpMWP7Syh_0.IncludeWindCases)
		{
			e0NNaG0V7Qa(yju4XAN5B8vaWQyoLta7_0, "WindX+", "Wind", 0.0);
			e0NNaG0V7Qa(yju4XAN5B8vaWQyoLta7_0, "WindX-", "Wind", 0.0);
			e0NNaG0V7Qa(yju4XAN5B8vaWQyoLta7_0, "WindY+", "Wind", 0.0);
			e0NNaG0V7Qa(yju4XAN5B8vaWQyoLta7_0, "WindY-", "Wind", 0.0);
		}
		List<HtRevitLoadCombination> list = FemLoadToolExecutor.pPFCUfauWmR(yju4XAN5B8vaWQyoLta7_0, ernry6GrHuHLpMWP7Syh_0.ConsequenceClass);
		architecturalImportResult_0.CombosCount = list.Count;
		yju4XAN5B8vaWQyoLta7_0.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(yju4XAN5B8vaWQyoLta7_0);
		FemLoadToolExecutor.paZCUUrBLbT(yju4XAN5B8vaWQyoLta7_0);
		HTAnalysisViewModel bFTGrJaH1cL = uiVm ?? HTAnalysisViewModel.ActiveInstance;
		if (bFTGrJaH1cL != null && bFTGrJaH1cL.Engine == yju4XAN5B8vaWQyoLta7_0)
		{
			Action action = () =>
			{
				LoadCombinationHelper.L2RNgneymhi(bFTGrJaH1cL);
			};
			Application current8 = Application.Current;
			Dispatcher val = ((current8 != null) ? ((DispatcherObject)current8).Dispatcher : null);
			if (val == null || val.CheckAccess())
			{
				action();
			}
			else
			{
				val.Invoke(action);
			}
		}
		if (bool_1)
		{
			w9FNa3NJW6m(yju4XAN5B8vaWQyoLta7_0, bFTGrJaH1cL, architecturalImportResult_0);
		}
	}

	private static void w9FNa3NJW6m(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HTAnalysisViewModel? activeVm, ArchitecturalImportResult architecturalImportResult_0)
	{
		try
		{
			if (activeVm == null || activeVm.Engine != yju4XAN5B8vaWQyoLta7_0)
			{
				List<string> list = (from c in yju4XAN5B8vaWQyoLta7_0.RevitCombinations
					where c.IsRun && !string.Equals(c.Type, "Envelope", StringComparison.OrdinalIgnoreCase)
					select c.Name).ToList();
				List<string> list2 = (from c in yju4XAN5B8vaWQyoLta7_0.RevitCombinations
					where c.IsRun && string.Equals(c.Type, "Envelope", StringComparison.OrdinalIgnoreCase)
					select c.Name).ToList();
				int num = 0;
				foreach (HtRevitLoadCase revitLoadCase in yju4XAN5B8vaWQyoLta7_0.RevitLoadCases)
				{
					HtFemAnalysisRunner.tpmN8YRlftp(yju4XAN5B8vaWQyoLta7_0, revitLoadCase.Name);
					num++;
				}
				foreach (string item in list)
				{
					HtFemAnalysisRunner.tpmN8YRlftp(yju4XAN5B8vaWQyoLta7_0, item);
					num++;
				}
				foreach (string item2 in list2)
				{
					HtFemAnalysisRunner.tpmN8YRlftp(yju4XAN5B8vaWQyoLta7_0, item2);
					num++;
				}
				architecturalImportResult_0.SolverExecuted = num > 0;
				architecturalImportResult_0.SolverSummary = $"Đã giải FEM Headless ({num} bước, cache {yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.Count} tổ hợp).";
				return;
			}
			Application current4 = Application.Current;
			Dispatcher val = ((current4 != null) ? ((DispatcherObject)current4).Dispatcher : null);
			if (val == null || val.CheckAccess())
			{
				activeVm.RunAnalysis();
			}
			else
			{
				val.Invoke((Action)(() =>
				{
					activeVm.RunAnalysis();
				}));
			}
			architecturalImportResult_0.SolverExecuted = true;
			architecturalImportResult_0.SolverSummary = $"Đã giải FEM qua UI ViewModel ({yju4XAN5B8vaWQyoLta7_0.CaseResultsCache.Count} trường hợp/tổ hợp).";
		}
		catch (Exception ex)
		{
			architecturalImportResult_0.ValidationWarnings.Add("Cảnh báo khi giải FEM sau dựng hình: " + ex.Message);
		}
	}

	private static string H7bNaZXQmW2(ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0, ArchitecturalImportResult architecturalImportResult_0, bool bool_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
		handler.AppendLiteral("### ");
		handler.AppendFormatted(bool_0 ? "KIỂM ĐỊNH PHƯƠNG ÁN KẾT CẤU TỪ MẶT BẰNG KIẾN TRÚC (PREVIEW)" : "ĐÃ DỰNG MÔ HÌNH KẾT CẤU 3D FEM TỪ MẶT BẰNG KIẾN TRÚC");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(48, 3, stringBuilder2);
		handler.AppendLiteral("- **Công trình:** ");
		handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.ProjectName);
		handler.AppendLiteral(" | Bê tông `");
		handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.ConcreteGrade);
		handler.AppendLiteral("` | Cấp hậu quả `");
		handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.ConsequenceClass);
		handler.AppendLiteral("`");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(51, 5, stringBuilder2);
		handler.AppendLiteral("- **Hệ lưới:** ");
		handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.Grids.CoordsX.Count);
		handler.AppendLiteral(" trục X (");
		handler.AppendFormatted(string.Join(", ", ernry6GrHuHLpMWP7Syh_0.Grids.NamesX));
		handler.AppendLiteral(") x ");
		handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.Grids.CoordsY.Count);
		handler.AppendLiteral(" trục Y (");
		handler.AppendFormatted(string.Join(", ", ernry6GrHuHLpMWP7Syh_0.Grids.NamesY));
		handler.AppendLiteral(") | ");
		handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.Stories.Count);
		handler.AppendLiteral(" cao trình");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(101, 7, stringBuilder2);
		handler.AppendLiteral("- **Quy mô:** ");
		handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.Columns.Count);
		handler.AppendLiteral(" cột trục, ");
		handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.Beams.Count);
		handler.AppendLiteral(" dầm, ");
		handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.Slabs.Count);
		handler.AppendLiteral(" ô sàn, ");
		handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.Openings.Count);
		handler.AppendLiteral(" lỗ mở, ");
		handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.WallLoads.Count);
		handler.AppendLiteral(" đoạn tường trên dầm, ");
		handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.Partitions.Count);
		handler.AppendLiteral(" vách trên sàn, ");
		handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.Stairs.Count);
		handler.AppendLiteral(" nhịp cầu thang.");
		stringBuilder6.AppendLine(ref handler);
		if (architecturalImportResult_0.ValidationErrors.Count > 0)
		{
			stringBuilder.AppendLine("\n#### Lỗi cần hiệu chỉnh trước khi dựng:");
			foreach (string validationError in architecturalImportResult_0.ValidationErrors)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
				handler.AppendLiteral("- [ERROR] ");
				handler.AppendFormatted(validationError);
				stringBuilder7.AppendLine(ref handler);
			}
		}
		if (architecturalImportResult_0.ValidationWarnings.Count > 0)
		{
			stringBuilder.AppendLine("\n#### Cảnh báo kỹ thuật & chuỗi kích thước:");
			foreach (string validationWarning in architecturalImportResult_0.ValidationWarnings)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("- [WARN] ");
				handler.AppendFormatted(validationWarning);
				stringBuilder8.AppendLine(ref handler);
			}
		}
		if (ernry6GrHuHLpMWP7Syh_0.Columns.Count > 0)
		{
			stringBuilder.AppendLine("\n#### 1. Cột & Định hướng tiết diện theo chiều tường:");
			foreach (NGplGNGQbRl3ic1QSIBF item in ernry6GrHuHLpMWP7Syh_0.Columns.Take(12))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder9 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(54, 10, stringBuilder2);
				handler.AppendLiteral("- `");
				handler.AppendFormatted(item.Name);
				handler.AppendLiteral("` (");
				handler.AppendFormatted(item.X, "0.##");
				handler.AppendLiteral(", ");
				handler.AppendFormatted(item.Y, "0.##");
				handler.AppendLiteral(") `");
				handler.AppendFormatted(item.FromLevel);
				handler.AppendLiteral("->");
				handler.AppendFormatted(item.ToLevel);
				handler.AppendLiteral("`: **");
				handler.AppendFormatted(item.BMm, "0");
				handler.AppendLiteral("x");
				handler.AppendFormatted(item.HMm, "0");
				handler.AppendLiteral(" mm**, tường phương `");
				handler.AppendFormatted(item.WallDirection);
				handler.AppendLiteral("` (Rot `");
				handler.AppendFormatted(item.RotationDeg, "0");
				handler.AppendLiteral("°`) — ");
				handler.AppendFormatted(item.SizingNote);
				stringBuilder9.AppendLine(ref handler);
			}
			if (ernry6GrHuHLpMWP7Syh_0.Columns.Count > 12)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder10 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(17, 1, stringBuilder2);
				handler.AppendLiteral("- ... (+");
				handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.Columns.Count - 12);
				handler.AppendLiteral(" cột nữa)");
				stringBuilder10.AppendLine(ref handler);
			}
		}
		if (ernry6GrHuHLpMWP7Syh_0.Slabs.Count > 0)
		{
			stringBuilder.AppendLine("\n#### 2. Sàn & Tải trọng phòng (TCVN 2737:2023):");
			foreach (ipr5ZsGQYYvl9K3Dbaf2 item2 in ernry6GrHuHLpMWP7Syh_0.Slabs.Take(12))
			{
				string value = ((item2.PartitionWallKnM2 <= 0.0001) ? string.Empty : $", WALL_vách={item2.PartitionWallKnM2:0.##} kN/m2");
				string value2 = ((item2.Holes.Count <= 0) ? string.Empty : $" [cắt {item2.Holes.Count} lỗ mở]");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder11 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(57, 9, stringBuilder2);
				handler.AppendLiteral("- `");
				handler.AppendFormatted(item2.Name);
				handler.AppendLiteral("` (");
				handler.AppendFormatted(item2.LevelName);
				handler.AppendLiteral("): dày **");
				handler.AppendFormatted(item2.ThicknessMm, "0");
				handler.AppendLiteral("mm**, diện tích ");
				handler.AppendFormatted(item2.AreaM2, "0.##");
				handler.AppendLiteral(" m2 | SDL=");
				handler.AppendFormatted(item2.SdlKnM2, "0.##");
				handler.AppendLiteral(", LIVE=");
				handler.AppendFormatted(item2.LiveKnM2, "0.##");
				handler.AppendLiteral(" kN/m2");
				handler.AppendFormatted(value);
				handler.AppendFormatted(value2);
				handler.AppendLiteral(" — ");
				handler.AppendFormatted(item2.LoadNote);
				stringBuilder11.AppendLine(ref handler);
			}
			if (ernry6GrHuHLpMWP7Syh_0.Slabs.Count > 12)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder12 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder2);
				handler.AppendLiteral("- ... (+");
				handler.AppendFormatted(ernry6GrHuHLpMWP7Syh_0.Slabs.Count - 12);
				handler.AppendLiteral(" ô sàn nữa)");
				stringBuilder12.AppendLine(ref handler);
			}
		}
		if (ernry6GrHuHLpMWP7Syh_0.WallLoads.Count > 0 || ernry6GrHuHLpMWP7Syh_0.Partitions.Count > 0 || ernry6GrHuHLpMWP7Syh_0.Stairs.Count > 0)
		{
			stringBuilder.AppendLine("\n#### 3. Tải tường ròng trên dầm, vách trên sàn & phản lực cầu thang:");
			foreach (p7Smj1G6NKXM5gkrStIW item3 in ernry6GrHuHLpMWP7Syh_0.WallLoads.Where((p7Smj1G6NKXM5gkrStIW x) => x.MatchedBeam != null).Take(10))
			{
				string value3 = ((!item3.IsPartial) ? " (cả nhịp)" : $" (đoạn {item3.Dist1:0.##}..{item3.Dist2:0.##}{((!item3.IsRelative) ? "m" : "L")})");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(38, 5, stringBuilder2);
				handler.AppendLiteral("- Tường trên dầm `");
				handler.AppendFormatted(item3.MatchedBeam.Name);
				handler.AppendLiteral("` (");
				handler.AppendFormatted(item3.LevelName);
				handler.AppendLiteral(")");
				handler.AppendFormatted(value3);
				handler.AppendLiteral(": **");
				handler.AppendFormatted(item3.QNetKnM, "0.##");
				handler.AppendLiteral(" kN/m** — `");
				handler.AppendFormatted(item3.Breakdown);
				handler.AppendLiteral("`");
				stringBuilder13.AppendLine(ref handler);
			}
			foreach (akYCubG625vGwhnWnCFX item4 in ernry6GrHuHLpMWP7Syh_0.Partitions.Where((akYCubG625vGwhnWnCFX x) => x.MatchedSlab != null).Take(8))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder14 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(39, 4, stringBuilder2);
				handler.AppendLiteral("- Vách trên sàn `");
				handler.AppendFormatted(item4.MatchedSlab.Name);
				handler.AppendLiteral("` (");
				handler.AppendFormatted(item4.LevelName);
				handler.AppendLiteral("): **+");
				handler.AppendFormatted(item4.QEqKnM2, "0.##");
				handler.AppendLiteral(" kN/m2** — `");
				handler.AppendFormatted(item4.Breakdown);
				handler.AppendLiteral("`");
				stringBuilder14.AppendLine(ref handler);
			}
			foreach (yZ5RUyG6ach7Skvuh6hg item5 in ernry6GrHuHLpMWP7Syh_0.Stairs.Where((yZ5RUyG6ach7Skvuh6hg x) => x.MatchedBeam != null).Take(6))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder15 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(29, 4, stringBuilder2);
				handler.AppendLiteral("- Cầu thang `");
				handler.AppendFormatted(item5.Name);
				handler.AppendLiteral("` -> dầm `");
				handler.AppendFormatted(item5.MatchedBeam.Name);
				handler.AppendLiteral("` (");
				handler.AppendFormatted(item5.LevelName);
				handler.AppendLiteral("): ");
				handler.AppendFormatted(item5.Breakdown);
				stringBuilder15.AppendLine(ref handler);
			}
		}
		if (!bool_0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder16 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(116, 1, stringBuilder2);
			handler.AppendLiteral("\n- **Tổ hợp tải trọng:** Đã sinh ");
			handler.AppendFormatted(architecturalImportResult_0.CombosCount);
			handler.AppendLiteral(" tổ hợp TCVN 2737:2023 và kích hoạt chọn tổ hợp ULS/SLS chuẩn cho Cột/Dầm/Sàn/Móng.");
			stringBuilder16.AppendLine(ref handler);
			if (architecturalImportResult_0.SolverExecuted)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder17 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder2);
				handler.AppendLiteral("- **Bộ giải FEM:** ");
				handler.AppendFormatted(architecturalImportResult_0.SolverSummary);
				stringBuilder17.AppendLine(ref handler);
			}
		}
		return stringBuilder.ToString();
	}

	private static JObject d6KNaP6bJI3(ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0, ArchitecturalImportResult architecturalImportResult_0)
	{
		return new JObject
		{
			["project_name"] = ernry6GrHuHLpMWP7Syh_0.ProjectName,
			["mode"] = architecturalImportResult_0.Mode,
			["success"] = architecturalImportResult_0.Success,
			["concrete_grade"] = ernry6GrHuHLpMWP7Syh_0.ConcreteGrade,
			["consequence_class"] = ernry6GrHuHLpMWP7Syh_0.ConsequenceClass,
			["validation_errors"] = new JArray(architecturalImportResult_0.ValidationErrors),
			["validation_warnings"] = new JArray(architecturalImportResult_0.ValidationWarnings),
			["counts"] = new JObject
			{
				["grids_x"] = architecturalImportResult_0.GridsXCount,
				["grids_y"] = architecturalImportResult_0.GridsYCount,
				["stories"] = architecturalImportResult_0.StoriesCount,
				["columns"] = architecturalImportResult_0.ColumnsCount,
				["beams"] = architecturalImportResult_0.BeamsCount,
				["slabs"] = architecturalImportResult_0.SlabsCount,
				["openings"] = architecturalImportResult_0.OpeningsCount,
				["wall_loads"] = architecturalImportResult_0.WallLoadsCount,
				["partitions"] = architecturalImportResult_0.PartitionLoadsCount,
				["stairs"] = architecturalImportResult_0.StairLoadsCount,
				["combos"] = architecturalImportResult_0.CombosCount
			},
			["wall_loads_detail"] = new JArray(from w in ernry6GrHuHLpMWP7Syh_0.WallLoads
				where w.MatchedBeam != null
				select new JObject
				{
					["level"] = w.LevelName,
					["beam"] = w.MatchedBeam.Name,
					["wall_type"] = w.WallType,
					["q_net_knm"] = w.QNetKnM,
					["is_partial"] = w.IsPartial,
					["breakdown"] = w.Breakdown
				}),
			["partitions_detail"] = new JArray(from p in ernry6GrHuHLpMWP7Syh_0.Partitions
				where p.MatchedSlab != null
				select new JObject
				{
					["level"] = p.LevelName,
					["slab"] = p.MatchedSlab.Name,
					["q_eq_knm2"] = p.QEqKnM2,
					["breakdown"] = p.Breakdown
				}),
			["stairs_detail"] = new JArray(from s in ernry6GrHuHLpMWP7Syh_0.Stairs
				where s.MatchedBeam != null
				select new JObject
				{
					["level"] = s.LevelName,
					["beam"] = s.MatchedBeam.Name,
					["sdl_line_knm"] = s.DeadLineKnM,
					["live_line_knm"] = s.LiveLineKnM,
					["breakdown"] = s.Breakdown
				})
		};
	}

	private static (double, double, string) bpmNaRt6OSS(double double_0, int int_0)
	{
		double num = 13.5 * (double)Math.Max(1, int_0) * Math.Max(2.0, double_0);
		double num2 = num / 9425.0 * 1000000.0;
		double num3 = ((int_0 < 4) ? 200.0 : 220.0);
		double num4 = Math.Max((int_0 < 3) ? 200.0 : 300.0, rT6Na7LRwIE(num2 / num3, 50.0));
		if (num4 > num3 * 2.5)
		{
			num3 = rT6Na7LRwIE(Math.Sqrt(num2 / 1.8), 20.0);
			num3 = Math.Max(220.0, num3);
			num4 = Math.Max(num3, rT6Na7LRwIE(num2 / num3, 50.0));
		}
		return (num3, num4, $"Sơ bộ A_trib={double_0:0.#}m2, {int_0} tầng trên (N~{num:0} kN)");
	}

	private static (double, double, string) ScONaJUdqGR(double double_0, string string_0)
	{
		double num;
		if (string_0 == "cantilever")
		{
			num = 7.0;
		}
		else
		{
			num = ((!(string_0 == "secondary")) ? 11.5 : 15.0);
		}
		double num2 = Math.Max((!(string_0 == "secondary")) ? 300.0 : 250.0, rT6Na7LRwIE(double_0 * 1000.0 / num, 50.0));
		double item;
		if (num2 < 600.0)
		{
			if (num2 < 450.0)
			{
				item = ((string_0 == "secondary" && !(num2 > 300.0)) ? 200.0 : 200.0);
			}
			else
			{
				item = 220.0;
			}
		}
		else
		{
			item = 300.0;
		}
		return (item, num2, $"Sơ bộ {string_0} L={double_0:0.##}m (~L/{num:0.#})");
	}

	private static double Bm3NaD2pcyS(double double_0, bool bool_0)
	{
		double num = ((!bool_0) ? 38.0 : 11.0);
		double val;
		if (bool_0)
		{
			val = 120.0;
		}
		else
		{
			val = ((double_0 < 3.0) ? 100.0 : 120.0);
		}
		return Math.Max(val, rT6Na7LRwIE(double_0 * 1000.0 / num, 10.0));
	}

	private static double VUBNaboHKuH(VakkhKGQmZ6uGZnO35PL vakkhKGQmZ6uGZnO35PL_0, double double_0, double double_1)
	{
		double num = pJHNav0uwSu(vakkhKGQmZ6uGZnO35PL_0.CoordsX, double_0);
		double num2 = pJHNav0uwSu(vakkhKGQmZ6uGZnO35PL_0.CoordsY, double_1);
		return Math.Max(2.0, num * num2);
	}

	private static double pJHNav0uwSu(List<double> list_2, double double_0)
	{
		if (list_2.Count >= 2)
		{
			int num = 0;
			double num2 = double.MaxValue;
			for (int i = 0; i < list_2.Count; i++)
			{
				double num3 = Math.Abs(list_2[i] - double_0);
				if (!(num3 >= num2))
				{
					num2 = num3;
					num = i;
				}
			}
			double num4 = ((num <= 0) ? 0.0 : Math.Abs(list_2[num] - list_2[num - 1]));
			double num5 = ((num + 1 >= list_2.Count) ? 0.0 : Math.Abs(list_2[num + 1] - list_2[num]));
			return Math.Max(1.0, 0.5 * (num4 + num5));
		}
		return 4.0;
	}

	private static double d7ONaBfmXTG(FloorUsageLoadPreset floorUsageLoadPreset_0, JObject jobject_0)
	{
		double? num = T2pNaohOig0(jobject_0, "sunken_fill_mm", "sunkenFillMm", "fill_thickness_mm");
		if (!num.HasValue || !(num.Value > 10.0) || !string.Equals(floorUsageLoadPreset_0.Key, "wc_sunken", StringComparison.OrdinalIgnoreCase))
		{
			return floorUsageLoadPreset_0.SdlKnM2;
		}
		double num2 = T2pNaohOig0(jobject_0, "fill_unit_weight_knm3", "fillUnitWeightKnm3") ?? 9.0;
		return Math.Round(num.Value / 1000.0 * num2 + 1.5, 3);
	}

	private static void e0NNaG0V7Qa(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string string_0, string string_1, double double_0)
	{
		if (!yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Any((HtRevitLoadCase c) => c.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase)))
		{
			int id = ((yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Count <= 0) ? 1 : (yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Max((HtRevitLoadCase c) => c.Id) + 1));
			yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
			{
				Id = id,
				Name = string_0,
				Nature = string_1,
				IsSelfWeight = (double_0 > 1E-06),
				SelfWeightMultiplier = double_0
			});
		}
	}

	private static List<DWBjYFGQ3BO8soHeB39m> PUfNahy6lD7(JObject jobject_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0)
	{
		List<DWBjYFGQ3BO8soHeB39m> list = new List<DWBjYFGQ3BO8soHeB39m>();
		JArray jArray = kymNaESABXN(jobject_0, "levels", "stories");
		if (jArray == null || jArray.Count <= 0)
		{
			string text = WM8Na4FZSeB(jobject_0, "level", "story", "level_name") ?? string.Empty;
			if (!string.IsNullOrWhiteSpace(text))
			{
				if (text.Equals("all", StringComparison.OrdinalIgnoreCase))
				{
					return ernry6GrHuHLpMWP7Syh_0.Stories.Where((DWBjYFGQ3BO8soHeB39m s) => !s.IsBase).ToList();
				}
				DWBjYFGQ3BO8soHeB39m dWBjYFGQ3BO8soHeB39m = PD3NaQUi3On(ernry6GrHuHLpMWP7Syh_0, text);
				if (dWBjYFGQ3BO8soHeB39m != null)
				{
					list.Add(dWBjYFGQ3BO8soHeB39m);
				}
			}
			return list;
		}
		foreach (JToken item in jArray)
		{
			DWBjYFGQ3BO8soHeB39m dWBjYFGQ3BO8soHeB39m2 = PD3NaQUi3On(ernry6GrHuHLpMWP7Syh_0, item?.ToString());
			if (dWBjYFGQ3BO8soHeB39m2 != null && !list.Contains(dWBjYFGQ3BO8soHeB39m2))
			{
				list.Add(dWBjYFGQ3BO8soHeB39m2);
			}
		}
		return list;
	}

	private static List<DWBjYFGQ3BO8soHeB39m> BDkNawDgWaa(JObject jobject_0, ernry6GrHuHLpMWP7Syh ernry6GrHuHLpMWP7Syh_0)
	{
		List<DWBjYFGQ3BO8soHeB39m> list = PUfNahy6lD7(jobject_0, ernry6GrHuHLpMWP7Syh_0);
		if (list.Count <= 0)
		{
			return ernry6GrHuHLpMWP7Syh_0.Stories.Where((DWBjYFGQ3BO8soHeB39m s) => !s.IsBase).ToList();
		}
		return list;
	}

	private static DWBjYFGQ3BO8soHeB39m? PD3NaQUi3On(ernry6GrHuHLpMWP7Syh plan, string? string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		string q = string_0.Trim();
		DWBjYFGQ3BO8soHeB39m dWBjYFGQ3BO8soHeB39m = plan.Stories.FirstOrDefault((DWBjYFGQ3BO8soHeB39m s) => s.Name.Equals(q, StringComparison.OrdinalIgnoreCase));
		if (dWBjYFGQ3BO8soHeB39m == null)
		{
			string ypiGrXLSG4w = kgDNaaucNEi(q);
			DWBjYFGQ3BO8soHeB39m dWBjYFGQ3BO8soHeB39m2 = plan.Stories.FirstOrDefault((DWBjYFGQ3BO8soHeB39m s) => kgDNaaucNEi(s.Name) == ypiGrXLSG4w);
			if (dWBjYFGQ3BO8soHeB39m2 != null)
			{
				return dWBjYFGQ3BO8soHeB39m2;
			}
			if (double.TryParse(q, NumberStyles.Any, CultureInfo.InvariantCulture, out var dICGr0QsmBR))
			{
				DWBjYFGQ3BO8soHeB39m dWBjYFGQ3BO8soHeB39m3 = plan.Stories.OrderBy((DWBjYFGQ3BO8soHeB39m s) => Math.Abs(s.ElevationM - dICGr0QsmBR)).FirstOrDefault();
				if (dWBjYFGQ3BO8soHeB39m3 != null && Math.Abs(dWBjYFGQ3BO8soHeB39m3.ElevationM - dICGr0QsmBR) <= 0.15)
				{
					return dWBjYFGQ3BO8soHeB39m3;
				}
			}
			return null;
		}
		return dWBjYFGQ3BO8soHeB39m;
	}

	private static bool aCKNa6vNtA9(JObject jobject_0, VakkhKGQmZ6uGZnO35PL vakkhKGQmZ6uGZnO35PL_0, out double double_0, out double double_1, out string string_0)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		string_0 = string.Empty;
		double? num = T2pNaohOig0(jobject_0, "x_m", "xM", "x");
		double? num2 = T2pNaohOig0(jobject_0, "y_m", "yM", "y");
		if (!num.HasValue || !num2.HasValue)
		{
			string text = WM8Na4FZSeB(jobject_0, "grid", "grid_ref", "gridRef");
			if (string.IsNullOrWhiteSpace(text) || !KU4Na06uD19(text, vakkhKGQmZ6uGZnO35PL_0, out double_0, out double_1))
			{
				string text2 = WM8Na4FZSeB(jobject_0, "grid_x", "gridX");
				string text3 = WM8Na4FZSeB(jobject_0, "grid_y", "gridY");
				if (string.IsNullOrWhiteSpace(text2) || string.IsNullOrWhiteSpace(text3) || !rs3Na2v8Fg6(vakkhKGQmZ6uGZnO35PL_0.NamesX, vakkhKGQmZ6uGZnO35PL_0.CoordsX, text2, out double_0) || !rs3Na2v8Fg6(vakkhKGQmZ6uGZnO35PL_0.NamesY, vakkhKGQmZ6uGZnO35PL_0.CoordsY, text3, out double_1))
				{
					string_0 = "Thiếu tọa độ (x_m, y_m) hoặc giao trục hợp lệ (grid='A-1').";
					return false;
				}
				return true;
			}
			return true;
		}
		double_0 = Math.Round(num.Value, 4);
		double_1 = Math.Round(num2.Value, 4);
		return true;
	}

	private static bool sMsNardF3VK(JObject jobject_0, VakkhKGQmZ6uGZnO35PL vakkhKGQmZ6uGZnO35PL_0, out double double_0, out double double_1, out double double_2, out double double_3, out string string_0)
	{
		double num = 0.0;
		double_3 = 0.0;
		double num2 = num;
		num = 0.0;
		double_2 = num2;
		double num3 = num;
		num = 0.0;
		double_1 = num3;
		double_0 = num;
		string_0 = string.Empty;
		double? num4 = T2pNaohOig0(jobject_0, "x1_m", "x1M", "x1");
		double? num5 = T2pNaohOig0(jobject_0, "y1_m", "y1M", "y1");
		double? num6 = T2pNaohOig0(jobject_0, "x2_m", "x2M", "x2");
		double? num7 = T2pNaohOig0(jobject_0, "y2_m", "y2M", "y2");
		if (!num4.HasValue || !num5.HasValue || !num6.HasValue || !num7.HasValue)
		{
			string text = WM8Na4FZSeB(jobject_0, "from");
			string text2 = WM8Na4FZSeB(jobject_0, "to");
			string text3 = WM8Na4FZSeB(jobject_0, "along");
			if (!string.IsNullOrWhiteSpace(text3))
			{
				string string_1 = text3.Trim();
				if (rs3Na2v8Fg6(vakkhKGQmZ6uGZnO35PL_0.NamesX, vakkhKGQmZ6uGZnO35PL_0.CoordsX, string_1, out var double_4))
				{
					double_0 = (double_2 = double_4);
					double_1 = ((!string.IsNullOrWhiteSpace(text) && rs3Na2v8Fg6(vakkhKGQmZ6uGZnO35PL_0.NamesY, vakkhKGQmZ6uGZnO35PL_0.CoordsY, text, out var double_5)) ? double_5 : vakkhKGQmZ6uGZnO35PL_0.CoordsY.First());
					double_3 = ((!string.IsNullOrWhiteSpace(text2) && rs3Na2v8Fg6(vakkhKGQmZ6uGZnO35PL_0.NamesY, vakkhKGQmZ6uGZnO35PL_0.CoordsY, text2, out var double_6)) ? double_6 : vakkhKGQmZ6uGZnO35PL_0.CoordsY.Last());
					return true;
				}
				if (rs3Na2v8Fg6(vakkhKGQmZ6uGZnO35PL_0.NamesY, vakkhKGQmZ6uGZnO35PL_0.CoordsY, string_1, out var double_7))
				{
					double_1 = (double_3 = double_7);
					double_0 = ((!string.IsNullOrWhiteSpace(text) && rs3Na2v8Fg6(vakkhKGQmZ6uGZnO35PL_0.NamesX, vakkhKGQmZ6uGZnO35PL_0.CoordsX, text, out var double_8)) ? double_8 : vakkhKGQmZ6uGZnO35PL_0.CoordsX.First());
					double_2 = ((string.IsNullOrWhiteSpace(text2) || !rs3Na2v8Fg6(vakkhKGQmZ6uGZnO35PL_0.NamesX, vakkhKGQmZ6uGZnO35PL_0.CoordsX, text2, out var double_9)) ? vakkhKGQmZ6uGZnO35PL_0.CoordsX.Last() : double_9);
					return true;
				}
			}
			if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(text2) || !KU4Na06uD19(text, vakkhKGQmZ6uGZnO35PL_0, out double_0, out double_1) || !KU4Na06uD19(text2, vakkhKGQmZ6uGZnO35PL_0, out double_2, out double_3))
			{
				string_0 = "Thiếu tọa độ đoạn (x1_m, y1_m, x2_m, y2_m) hoặc khai báo trục (from, to, along).";
				return false;
			}
			return true;
		}
		double_0 = Math.Round(num4.Value, 4);
		double_1 = Math.Round(num5.Value, 4);
		double_2 = Math.Round(num6.Value, 4);
		double_3 = Math.Round(num7.Value, 4);
		return true;
	}

	private static bool F3XNaXVVGXG(JObject jobject_0, VakkhKGQmZ6uGZnO35PL vakkhKGQmZ6uGZnO35PL_0, out List<HtVec> list_2, out string string_0)
	{
		list_2 = new List<HtVec>();
		string_0 = string.Empty;
		JArray jArray = kymNaESABXN(jobject_0, "points_m", "pointsM", "points", "boundary");
		if (jArray != null && jArray.Count >= 3)
		{
			foreach (JToken item in jArray)
			{
				double double_;
				double double_2;
				if (item is JArray { Count: >=2 } jArray2)
				{
					list_2.Add(new HtVec(Math.Round(jArray2[0].Value<double>(), 4), Math.Round(jArray2[1].Value<double>(), 4)));
				}
				else if (item != null && item.Type == JTokenType.String && KU4Na06uD19(item.ToString(), vakkhKGQmZ6uGZnO35PL_0, out double_, out double_2))
				{
					list_2.Add(new HtVec(double_, double_2));
				}
			}
			if (list_2.Count >= 3)
			{
				return true;
			}
		}
		double? num = T2pNaohOig0(jobject_0, "x1_m", "x1M", "x1");
		double? num2 = T2pNaohOig0(jobject_0, "y1_m", "y1M", "y1");
		double? num3 = T2pNaohOig0(jobject_0, "x2_m", "x2M", "x2");
		double? num4 = T2pNaohOig0(jobject_0, "y2_m", "y2M", "y2");
		if (num.HasValue && num2.HasValue && num3.HasValue && num4.HasValue)
		{
			double num5 = Math.Round(Math.Min(num.Value, num3.Value), 4);
			double num6 = Math.Round(Math.Max(num.Value, num3.Value), 4);
			double num7 = Math.Round(Math.Min(num2.Value, num4.Value), 4);
			double num8 = Math.Round(Math.Max(num2.Value, num4.Value), 4);
			if (num6 - num5 > 0.05 && num8 - num7 > 0.05)
			{
				list_2.Add(new HtVec(num5, num7));
				list_2.Add(new HtVec(num6, num7));
				list_2.Add(new HtVec(num6, num8));
				list_2.Add(new HtVec(num5, num8));
				return true;
			}
		}
		string_0 = "Thiếu danh sách đỉnh 'points_m' (>= 3 điểm) hoặc hộp 'x1_m, y1_m, x2_m, y2_m'.";
		return false;
	}

	private static bool KU4Na06uD19(string string_0, VakkhKGQmZ6uGZnO35PL vakkhKGQmZ6uGZnO35PL_0, out double double_0, out double double_1)
	{
		double num = 0.0;
		double_1 = 0.0;
		double_0 = num;
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string[] array = string_0.Trim().Split(new char[4] { '-', '/', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 2)
			{
				if (!rs3Na2v8Fg6(vakkhKGQmZ6uGZnO35PL_0.NamesX, vakkhKGQmZ6uGZnO35PL_0.CoordsX, array[0], out double_0) || !rs3Na2v8Fg6(vakkhKGQmZ6uGZnO35PL_0.NamesY, vakkhKGQmZ6uGZnO35PL_0.CoordsY, array[1], out double_1))
				{
					if (!rs3Na2v8Fg6(vakkhKGQmZ6uGZnO35PL_0.NamesY, vakkhKGQmZ6uGZnO35PL_0.CoordsY, array[0], out double_1) || !rs3Na2v8Fg6(vakkhKGQmZ6uGZnO35PL_0.NamesX, vakkhKGQmZ6uGZnO35PL_0.CoordsX, array[1], out double_0))
					{
						return false;
					}
					return true;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool rs3Na2v8Fg6(List<string> list_2, List<double> list_3, string string_0, out double double_0)
	{
		double_0 = 0.0;
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string b = string_0.Trim();
			int num = 0;
			while (true)
			{
				if (num >= list_2.Count || num >= list_3.Count)
				{
					return false;
				}
				if (string.Equals(list_2[num], b, StringComparison.OrdinalIgnoreCase))
				{
					break;
				}
				num++;
			}
			double_0 = list_3[num];
			return true;
		}
		return false;
	}

	private static bnT8W8GQ2tYGUQw103nl? g1qNafAgv9h(List<bnT8W8GQ2tYGUQw103nl> list_2, string string_0, string string_1, double? nullable_0, double? nullable_1, double? nullable_2, double? nullable_3)
	{
		List<bnT8W8GQ2tYGUQw103nl> list = list_2.Where((bnT8W8GQ2tYGUQw103nl b) => string.Equals(b.LevelName, string_0, StringComparison.OrdinalIgnoreCase)).ToList();
		if (list.Count != 0)
		{
			if (!string.IsNullOrWhiteSpace(string_1))
			{
				bnT8W8GQ2tYGUQw103nl bnT8W8GQ2tYGUQw103nl2 = list.FirstOrDefault((bnT8W8GQ2tYGUQw103nl b) => string.Equals(b.Name, string_1.Trim(), StringComparison.OrdinalIgnoreCase));
				if (bnT8W8GQ2tYGUQw103nl2 != null)
				{
					return bnT8W8GQ2tYGUQw103nl2;
				}
			}
			if (!nullable_0.HasValue || !nullable_1.HasValue || !nullable_2.HasValue || !nullable_3.HasValue)
			{
				return null;
			}
			double double_ = 0.5 * (nullable_0.Value + nullable_2.Value);
			double double_2 = 0.5 * (nullable_1.Value + nullable_3.Value);
			bnT8W8GQ2tYGUQw103nl result = null;
			double num = 0.45;
			{
				foreach (bnT8W8GQ2tYGUQw103nl item in list)
				{
					double num2 = V4NNauyoTa4(double_, double_2, item.X1, item.Y1, item.X2, item.Y2);
					if (num2 < num)
					{
						num = num2;
						result = item;
					}
				}
				return result;
			}
		}
		return null;
	}

	private static HtBeam? t8nNaIae4uc(HtFemEngine yju4XAN5B8vaWQyoLta7_0, object object_1, int int_0, double double_0, double double_1, double double_2, double double_3)
	{
		double double_4 = 0.5 * (double_0 + double_2);
		double double_5 = 0.5 * (double_1 + double_3);
		foreach (HtBeam beam in yju4XAN5B8vaWQyoLta7_0.Beams)
		{
			if (beam != null && beam.Story == int_0 && beam.N1 != null && beam.N2 != null)
			{
				double double_6 = 0.5 * (beam.N1.X + beam.N2.X);
				double double_7 = 0.5 * (beam.N1.Y + beam.N2.Y);
				if (!(w0FNa1ME05G(double_4, double_5, double_6, double_7) > 0.15))
				{
					return beam;
				}
			}
		}
		return null;
	}

	private static ipr5ZsGQYYvl9K3Dbaf2? sgwNayDgcsD(List<ipr5ZsGQYYvl9K3Dbaf2> list_2, string string_0, string string_1, double? nullable_0, double? nullable_1)
	{
		List<ipr5ZsGQYYvl9K3Dbaf2> list = list_2.Where((ipr5ZsGQYYvl9K3Dbaf2 s) => string.Equals(s.LevelName, string_0, StringComparison.OrdinalIgnoreCase)).ToList();
		if (list.Count != 0)
		{
			if (!string.IsNullOrWhiteSpace(string_1))
			{
				ipr5ZsGQYYvl9K3Dbaf2 ipr5ZsGQYYvl9K3Dbaf3 = list.FirstOrDefault((ipr5ZsGQYYvl9K3Dbaf2 s) => string.Equals(s.Name, string_1.Trim(), StringComparison.OrdinalIgnoreCase));
				if (ipr5ZsGQYYvl9K3Dbaf3 != null)
				{
					return ipr5ZsGQYYvl9K3Dbaf3;
				}
			}
			if (nullable_0.HasValue && nullable_1.HasValue)
			{
				HtVec e4bGr1UQJFr = new HtVec(nullable_0.Value, nullable_1.Value);
				ipr5ZsGQYYvl9K3Dbaf2 ipr5ZsGQYYvl9K3Dbaf4 = list.FirstOrDefault((ipr5ZsGQYYvl9K3Dbaf2 s) => yakNa5dKtOp(e4bGr1UQJFr, s.Boundary));
				if (ipr5ZsGQYYvl9K3Dbaf4 != null)
				{
					return ipr5ZsGQYYvl9K3Dbaf4;
				}
			}
			if (list.Count == 1)
			{
				return list[0];
			}
			return null;
		}
		return null;
	}

	private static ipr5ZsGQYYvl9K3Dbaf2? mF8NaSORy1i(List<ipr5ZsGQYYvl9K3Dbaf2> list_2, string string_0, List<HtVec> list_3)
	{
		HtVec htVec_ = C1QNa8q9swt(list_3);
		foreach (ipr5ZsGQYYvl9K3Dbaf2 item in list_2)
		{
			if (string.Equals(item.LevelName, string_0, StringComparison.OrdinalIgnoreCase) && yakNa5dKtOp(htVec_, item.Boundary))
			{
				return item;
			}
		}
		return null;
	}

	private static double lGNNaWInZlG(List<HtVec> list_2)
	{
		if (list_2 == null || list_2.Count < 3)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int i = 0; i < list_2.Count; i++)
		{
			HtVec htVec = list_2[i];
			HtVec htVec2 = list_2[(i + 1) % list_2.Count];
			num += htVec.X * htVec2.Y - htVec2.X * htVec.Y;
		}
		return Math.Abs(num) * 0.5;
	}

	private static HtVec C1QNa8q9swt(List<HtVec> list_2)
	{
		if (list_2 == null || list_2.Count == 0)
		{
			return default;
		}
		double num = 0.0;
		double num2 = 0.0;
		for (int i = 0; i < list_2.Count; i++)
		{
			num += list_2[i].X;
			num2 += list_2[i].Y;
		}
		return new HtVec(num / (double)list_2.Count, num2 / (double)list_2.Count);
	}

	private static bool yakNa5dKtOp(HtVec htVec_0, List<HtVec> list_2)
	{
		if (list_2 == null || list_2.Count < 3)
		{
			return false;
		}
		double num = list_2.Min((HtVec p) => p.X) - 0.05;
		double num2 = list_2.Max((HtVec p) => p.X) + 0.05;
		double num3 = list_2.Min((HtVec p) => p.Y) - 0.05;
		double num4 = list_2.Max((HtVec p) => p.Y) + 0.05;
		if (!(htVec_0.X >= num) || htVec_0.X > num2 || htVec_0.Y < num3 || !(htVec_0.Y <= num4))
		{
			return false;
		}
		bool flag = false;
		int num5 = 0;
		int index = list_2.Count - 1;
		while (num5 < list_2.Count)
		{
			double x = list_2[num5].X;
			double y = list_2[num5].Y;
			double x2 = list_2[index].X;
			double y2 = list_2[index].Y;
			if (y > htVec_0.Y != y2 > htVec_0.Y && htVec_0.X < (x2 - x) * (htVec_0.Y - y) / ((y2 - y != 0.0) ? (y2 - y) : 1E-12) + x)
			{
				flag = !flag;
			}
			index = num5++;
		}
		return flag;
	}

	private static double V4NNauyoTa4(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		double num = double_4 - double_2;
		double num2 = double_5 - double_3;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-09)
		{
			double num4 = Math.Max(0.0, Math.Min(1.0, ((double_0 - double_2) * num + (double_1 - double_3) * num2) / num3));
			return w0FNa1ME05G(double_0, double_1, double_2 + num4 * num, double_3 + num4 * num2);
		}
		return w0FNa1ME05G(double_0, double_1, double_2, double_3);
	}

	private static double w0FNa1ME05G(double double_0, double double_1, double double_2, double double_3)
	{
		return Math.Sqrt((double_2 - double_0) * (double_2 - double_0) + (double_3 - double_1) * (double_3 - double_1));
	}

	private static double rT6Na7LRwIE(double double_0, double double_1)
	{
		if (double_1 > 0.0)
		{
			return Math.Ceiling(double_0 / double_1) * double_1;
		}
		return double_0;
	}

	private static string rNNNaOnOMU6(int int_0)
	{
		if (int_0 < 0 || int_0 >= 26)
		{
			return "Y" + (int_0 + 1).ToString(CultureInfo.InvariantCulture);
		}
		return ((char)(65 + int_0)).ToString();
	}

	private static string mxQNaqHo5bq(string string_0)
	{
		string text = (string_0 ?? "B25").Trim().ToUpperInvariant();
		switch (text)
		{
		case "B15":
		case "B20":
		case "B22.5":
		case "B25":
		case "B30":
		case "B35":
		case "B40":
			return text;
		default:
			return "B25";
		}
	}

	private static string MJKNags3mtS(object object_1)
	{
		string text = ((string)(object_1 ?? "C2")).Trim().ToUpperInvariant();
		switch (text)
		{
		default:
			return "C2";
		case "C1":
		case "C2":
		case "C3":
			return text;
		}
	}

	private static string kgDNaaucNEi(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return string.Empty;
		}
		string text = raw.Trim().Normalize(NormalizationForm.FormD);
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		string text2 = text;
		foreach (char c in text2)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
			{
				char c2 = ((c != 'đ' && c != 'Đ') ? char.ToLowerInvariant(c) : 'd');
				if (char.IsLetterOrDigit(c2))
				{
					stringBuilder.Append(c2);
				}
				else if ((c2 == '_' || c2 == '-' || c2 == ' ') && stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] != '_')
				{
					stringBuilder.Append('_');
				}
			}
		}
		return stringBuilder.ToString().Trim('_');
	}

	private static JObject? M7iNaKwVjy8(JObject jobject_0, params string[] keys)
	{
		int num = 0;
		JObject jObject;
		while (true)
		{
			if (num >= keys.Length)
			{
				return null;
			}
			string propertyName = keys[num];
			jObject = jobject_0[propertyName] as JObject;
			if (jObject != null)
			{
				break;
			}
			num++;
		}
		return jObject;
	}

	private static JArray? kymNaESABXN(JObject jobject_0, params string[] keys)
	{
		int num = 0;
		JArray jArray;
		while (true)
		{
			if (num >= keys.Length)
			{
				return null;
			}
			string propertyName = keys[num];
			jArray = jobject_0[propertyName] as JArray;
			if (jArray != null)
			{
				break;
			}
			num++;
		}
		return jArray;
	}

	private static string? WM8Na4FZSeB(JObject jobject_0, params string[] keys)
	{
		foreach (string propertyName in keys)
		{
			JToken jToken = jobject_0[propertyName];
			if (jToken != null && jToken.Type != JTokenType.Null)
			{
				string text = jToken.ToString().Trim();
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
		}
		return null;
	}

	private static double? T2pNaohOig0(JObject jobject_0, params string[] keys)
	{
		foreach (string propertyName in keys)
		{
			JToken jToken = jobject_0[propertyName];
			if (jToken != null && jToken.Type != JTokenType.Null)
			{
				if (jToken.Type == JTokenType.Float || jToken.Type == JTokenType.Integer)
				{
					return jToken.Value<double>();
				}
				if (double.TryParse(jToken.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
				{
					return result;
				}
			}
		}
		return null;
	}

	private static bool? RyGNak0I6CE(JObject jobject_0, params string[] keys)
	{
		foreach (string propertyName in keys)
		{
			JToken jToken = jobject_0[propertyName];
			if (jToken != null && jToken.Type != JTokenType.Null)
			{
				if (jToken.Type == JTokenType.Boolean)
				{
					return jToken.Value<bool>();
				}
				if (bool.TryParse(jToken.ToString(), out var result))
				{
					return result;
				}
			}
		}
		return null;
	}

	private static List<double> AeFNaA4kksM(JObject jobject_0, params string[] keys)
	{
		List<double> list = new List<double>();
		JArray jArray = kymNaESABXN(jobject_0, keys);
		if (jArray != null)
		{
			foreach (JToken item in jArray)
			{
				if (item != null && item.Type != JTokenType.Null)
				{
					double result;
					if (item.Type == JTokenType.Float || item.Type == JTokenType.Integer)
					{
						list.Add(item.Value<double>());
					}
					else if (double.TryParse(item.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out result))
					{
						list.Add(result);
					}
				}
			}
			return list;
		}
		return list;
	}

	private static List<string> lgtNaFHZByP(JObject jobject_0, params string[] keys)
	{
		List<string> list = new List<string>();
		JArray jArray = kymNaESABXN(jobject_0, keys);
		if (jArray != null)
		{
			foreach (JToken item in jArray)
			{
				if (item != null && item.Type != JTokenType.Null)
				{
					list.Add(item.ToString().Trim());
				}
			}
			return list;
		}
		return list;
	}

	static ArchitecturalFemImporter()
	{
		zKPNaYv4y36 = new List<FloorUsageLoadPreset>
		{
			new FloorUsageLoadPreset
			{
				Key = "bedroom",
				DisplayName = "Phòng ngủ / Phòng làm việc gia đình",
				SdlKnM2 = 1.2,
				LiveKnM2 = 1.5,
				LongTermRatio = 0.35,
				Notes = "TCVN 2737:2023 Bảng 4 (Nhà ở): Hoạt tải 1.5 kN/m2; SDL lát gạch/sàn gỗ + vữa + trần 1.2 kN/m2.",
				Aliases = new string[4] { "phong_ngu", "ngu", "master_bedroom", "sleeping" }
			},
			new FloorUsageLoadPreset
			{
				Key = "living_room",
				DisplayName = "Phòng khách / Sinh hoạt chung",
				SdlKnM2 = 1.25,
				LiveKnM2 = 1.5,
				LongTermRatio = 0.35,
				Notes = "TCVN 2737:2023 Bảng 4 (Nhà ở căn hộ): 1.5 kN/m2 (nếu phòng khách lớn/hội họp đông nâng lên 2.0 kN/m2).",
				Aliases = new string[6] { "phong_khach", "khach", "living", "dining", "phong_an", "sinh_hoat_chung" }
			},
			new FloorUsageLoadPreset
			{
				Key = "kitchen",
				DisplayName = "Bếp & Phòng ăn",
				SdlKnM2 = 1.35,
				LiveKnM2 = 1.5,
				LongTermRatio = 0.35,
				Notes = "TCVN 2737:2023 Bảng 4: Hoạt tải 1.5 kN/m2; SDL gạch + chống thấm bếp 1.35 kN/m2.",
				Aliases = new string[4] { "bep", "phong_bep", "bep_an", "pantry" }
			},
			new FloorUsageLoadPreset
			{
				Key = "wc_flat",
				DisplayName = "WC sàn phẳng (không hạ cốt)",
				SdlKnM2 = 1.5,
				LiveKnM2 = 2.0,
				LongTermRatio = 0.35,
				Notes = "Chống thấm + vữa tạo dốc 30-50mm + lát gạch chống trơn; hoạt tải WC 2.0 kN/m2.",
				Aliases = new string[5] { "wc", "toilet", "bathroom", "nha_ve_sinh", "vs" }
			},
			new FloorUsageLoadPreset
			{
				Key = "wc_sunken",
				DisplayName = "WC sàn âm hạ cốt (lấp xỉ than / bê tông nhẹ)",
				SdlKnM2 = 3.8,
				LiveKnM2 = 2.0,
				LongTermRatio = 0.35,
				Notes = "Sàn âm sâu 250-300mm lấp xỉ than/BT bọt (~2.3 kN/m2) + cán nền lát gạch (~1.5 kN/m2) = 3.8 kN/m2 (hỗ trợ sunken_fill_mm).",
				Aliases = new string[5] { "wc_am", "ve_sinh_am", "san_am", "sunken_wc", "bathroom_sunken" }
			},
			new FloorUsageLoadPreset
			{
				Key = "corridor_residential",
				DisplayName = "Hành lang / Sảnh tầng nhà ở",
				SdlKnM2 = 1.3,
				LiveKnM2 = 2.0,
				LongTermRatio = 0.35,
				Notes = "TCVN 2737:2023: Hành lang nội bộ căn hộ/nhà ở 2.0 kN/m2.",
				Aliases = new string[2] { "hanh_lang_nha_o", "sanh_tang" }
			},
			new FloorUsageLoadPreset
			{
				Key = "corridor",
				DisplayName = "Hành lang / Sảnh chung thoát nạn",
				SdlKnM2 = 1.3,
				LiveKnM2 = 3.0,
				LongTermRatio = 0.35,
				Notes = "TCVN 2737:2023 Bảng 4: Hành lang công cộng/chung cư/văn phòng 3.0 kN/m2.",
				Aliases = new string[5] { "corridor_public", "hanh_lang", "lobby", "sanh", "hallway" }
			},
			new FloorUsageLoadPreset
			{
				Key = "stair",
				DisplayName = "Chiếu nghỉ / Bản thang bộ",
				SdlKnM2 = 1.8,
				LiveKnM2 = 3.0,
				LongTermRatio = 0.35,
				Notes = "TCVN 2737:2023 Bảng 4: Cầu thang, chiếu nghỉ 3.0 kN/m2; SDL đá ốp bậc + trát đáy 1.8 kN/m2.",
				Aliases = new string[4] { "cau_thang", "stair_landing", "chieu_nghi", "thang_bo" }
			},
			new FloorUsageLoadPreset
			{
				Key = "balcony",
				DisplayName = "Ban công / Lô gia nhà ở",
				SdlKnM2 = 1.6,
				LiveKnM2 = 2.0,
				LongTermRatio = 0.35,
				Notes = "TCVN 2737:2023 Bảng 4: Ban công/lô gia phân bố đều 2.0 kN/m2 (dải 0.8m mép ngoài 4.0 kN/m2 kiểm tra cục bộ).",
				Aliases = new string[4] { "ban_cong", "loggia", "lo_gia", "terrace_small" }
			},
			new FloorUsageLoadPreset
			{
				Key = "balcony_crowd",
				DisplayName = "Ban công / Sân tụ tập đông người",
				SdlKnM2 = 1.8,
				LiveKnM2 = 4.0,
				LongTermRatio = 0.35,
				Notes = "TCVN 2737:2023 Bảng 4: Ban công/logia tập trung đông người 4.0 kN/m2.",
				Aliases = new string[2] { "ban_cong_cong_cong", "sanh_ngoai_troi" }
			},
			new FloorUsageLoadPreset
			{
				Key = "office",
				DisplayName = "Văn phòng làm việc tiêu chuẩn",
				SdlKnM2 = 1.3,
				LiveKnM2 = 2.0,
				LongTermRatio = 0.35,
				Notes = "TCVN 2737:2023 Bảng 4: Phòng làm việc, văn phòng thông thường 2.0 kN/m2.",
				Aliases = new string[4] { "van_phong", "working", "workspace", "study" }
			},
			new FloorUsageLoadPreset
			{
				Key = "meeting_room",
				DisplayName = "Phòng họp / Lớp học",
				SdlKnM2 = 1.3,
				LiveKnM2 = 2.5,
				LongTermRatio = 0.35,
				Notes = "TCVN 2737:2023 Bảng 4: Phòng họp, phòng học không gắn ghế cố định 2.5 kN/m2.",
				Aliases = new string[4] { "phong_hop", "classroom", "lop_hoc", "hoi_truong_nho" }
			},
			new FloorUsageLoadPreset
			{
				Key = "commercial_retail",
				DisplayName = "Sàn thương mại / Cửa hàng / Showroom",
				SdlKnM2 = 1.5,
				LiveKnM2 = 4.0,
				LongTermRatio = 0.35,
				Notes = "TCVN 2737:2023 Bảng 4: Gian bán hàng, siêu thị, showroom 4.0 kN/m2.",
				Aliases = new string[6] { "thuong_mai", "shop", "showroom", "retail", "cua_hang", "sieu_thi" }
			},
			new FloorUsageLoadPreset
			{
				Key = "garage_moto",
				DisplayName = "Khu để xe máy tầng trệt / bán hầm",
				SdlKnM2 = 1.5,
				LiveKnM2 = 2.5,
				LongTermRatio = 0.35,
				Notes = "Khu vực để xe máy nhà phố 2.5 kN/m2; SDL lớp bê tông tạo dốc + sơn epoxy 1.5 kN/m2.",
				Aliases = new string[3] { "de_xe_may", "gara_xe_may", "san_xe_may" }
			},
			new FloorUsageLoadPreset
			{
				Key = "parking_car",
				DisplayName = "Gara ô tô con <= 2.5 tấn",
				SdlKnM2 = 1.6,
				LiveKnM2 = 4.0,
				LongTermRatio = 0.35,
				Notes = "TCVN 2737:2023: Đường dốc và sàn đỗ xe ô tô con (<=2.5T) 3.5 - 5.0 kN/m2 (mặc định 4.0 kN/m2).",
				Aliases = new string[5] { "garage", "gara", "parking", "o_to", "bai_do_xe" }
			},
			new FloorUsageLoadPreset
			{
				Key = "storage",
				DisplayName = "Phòng kho / Lưu trữ hồ sơ nhẹ",
				SdlKnM2 = 1.2,
				LiveKnM2 = 5.0,
				LongTermRatio = 0.8,
				Notes = "TCVN 2737:2023 Bảng 4: Kho lưu trữ nhẹ >= 5.0 kN/m2 (tỷ lệ dài hạn cao 0.8); kho nặng cần nhập live_knm2 thực tế.",
				Aliases = new string[4] { "kho", "warehouse", "archive", "luu_tru" }
			},
			new FloorUsageLoadPreset
			{
				Key = "technical",
				DisplayName = "Phòng kỹ thuật / Cơ điện MEP",
				SdlKnM2 = 1.5,
				LiveKnM2 = 4.0,
				LongTermRatio = 0.5,
				Notes = "Phòng máy kỹ thuật/HVAC/tủ điện >= 4.0 kN/m2 (hoặc theo trọng lượng thiết bị thực tế).",
				Aliases = new string[4] { "ky_thuat", "mep_room", "server_room", "phong_may" }
			},
			new FloorUsageLoadPreset
			{
				Key = "roof_inaccessible",
				DisplayName = "Mái BTCT không sử dụng (chỉ bảo trì)",
				SdlKnM2 = 1.8,
				LiveKnM2 = 0.75,
				LongTermRatio = 0.0,
				IsRoof = true,
				Notes = "TCVN 2737:2023 Mục 8.4: Hoạt tải mái không sử dụng 0.75 kN/m2; SDL chống nóng + chống thấm + vữa tạo dốc 1.8 kN/m2.",
				Aliases = new string[5] { "mai_khong_su_dung", "mai_betong", "mai", "roof", "flat_roof" }
			},
			new FloorUsageLoadPreset
			{
				Key = "roof_accessible",
				DisplayName = "Sân thượng có người sử dụng / Vườn mái nhẹ",
				SdlKnM2 = 2.2,
				LiveKnM2 = 2.0,
				LongTermRatio = 0.35,
				IsRoof = true,
				Notes = "TCVN 2737:2023: Sân thượng sử dụng 2.0 kN/m2; SDL cách nhiệt + chống thấm + gạch sân 2.2 kN/m2.",
				Aliases = new string[4] { "san_thuong", "mai_su_dung", "rooftop_terrace", "san_phoi" }
			},
			new FloorUsageLoadPreset
			{
				Key = "roof_water_tank",
				DisplayName = "Sàn mái đặt bồn nước / Thiết bị nặng",
				SdlKnM2 = 1.8,
				LiveKnM2 = 6.0,
				LongTermRatio = 0.8,
				IsRoof = true,
				Notes = "Vùng đặt bồn nước mái (~6.0 kN/m2 quy đổi cho bồn 1.5-2.0m3 hoặc nhập live_knm2 theo thể tích bồn).",
				Aliases = new string[4] { "mai_bon_nuoc", "san_bon_nuoc", "bon_nuoc", "water_tank" }
			},
			new FloorUsageLoadPreset
			{
				Key = "void",
				DisplayName = "Lỗ mở thông tầng / Ô thang / Hộp kỹ thuật",
				SdlKnM2 = 0.0,
				LiveKnM2 = 0.0,
				LongTermRatio = 0.0,
				IsVoid = true,
				Notes = "Không bố trí bản sàn hoặc cắt lỗ mở vào slab.Holes.",
				Aliases = new string[6] { "thong_tang", "shaft", "lo_mo", "opening", "atrium", "gieng_troi" }
			}
		};
		p9KNadcxZpn = new List<WallLoadPreset>
		{
			new WallLoadPreset
			{
				Key = "brick_100",
				DisplayName = "Tường gạch 100mm (trát 2 mặt)",
				ThicknessM = 0.1,
				QUnitKnM2 = 2.2,
				Notes = "Gạch ống 100mm (~1.7 kN/m2) + vữa trát 2 mặt 30mm (~0.5 kN/m2) = 2.20 kN/m2 mặt tường.",
				Aliases = new string[4] { "tuong_100", "gach_100", "wall_100", "100mm" }
			},
			new WallLoadPreset
			{
				Key = "brick_110",
				DisplayName = "Tường gạch 110mm (trát 2 mặt)",
				ThicknessM = 0.11,
				QUnitKnM2 = 2.35,
				Notes = "Tường 110mm trát 2 mặt ~ 2.35 kN/m2 mặt tường.",
				Aliases = new string[4] { "tuong_110", "gach_110", "wall_110", "110mm" }
			},
			new WallLoadPreset
			{
				Key = "brick_solid_110",
				DisplayName = "Tường gạch đặc 110mm (trát 2 mặt)",
				ThicknessM = 0.11,
				QUnitKnM2 = 2.55,
				Notes = "Gạch đất sét nung đặc 110mm (18 kN/m3 * 0.11 + vữa 0.54) = 2.55 kN/m2.",
				Aliases = new string[2] { "tuong_dac_110", "gach_dac_110" }
			},
			new WallLoadPreset
			{
				Key = "brick_200",
				DisplayName = "Tường gạch 200mm (trát 2 mặt)",
				ThicknessM = 0.2,
				QUnitKnM2 = 3.8,
				Notes = "Gạch ống 200mm (~3.3 kN/m2) + vữa trát 2 mặt (~0.5 kN/m2) = 3.80 kN/m2 mặt tường.",
				Aliases = new string[4] { "tuong_200", "gach_200", "wall_200", "200mm" }
			},
			new WallLoadPreset
			{
				Key = "brick_220",
				DisplayName = "Tường gạch 220mm (trát 2 mặt)",
				ThicknessM = 0.22,
				QUnitKnM2 = 4.2,
				Notes = "Tường 220mm trát 2 mặt ~ 4.20 kN/m2 mặt tường.",
				Aliases = new string[4] { "tuong_220", "gach_220", "wall_220", "220mm" }
			},
			new WallLoadPreset
			{
				Key = "brick_solid_220",
				DisplayName = "Tường gạch đặc 220mm (trát 2 mặt)",
				ThicknessM = 0.22,
				QUnitKnM2 = 4.5,
				Notes = "Gạch đặc 220mm (18 kN/m3 * 0.22 + vữa 0.54) = 4.50 kN/m2.",
				Aliases = new string[2] { "tuong_dac_220", "gach_dac_220" }
			},
			new WallLoadPreset
			{
				Key = "aac_100",
				DisplayName = "Tường gạch nhẹ AAC 100mm",
				ThicknessM = 0.1,
				QUnitKnM2 = 0.9,
				Notes = "Bê tông khí chưng áp AAC 700-800 kg/m3 + bả skimcoat ~ 0.90 kN/m2.",
				Aliases = new string[3] { "gach_nhe_100", "tuong_aac_100", "alc_100" }
			},
			new WallLoadPreset
			{
				Key = "aac_200",
				DisplayName = "Tường gạch nhẹ AAC 200mm",
				ThicknessM = 0.2,
				QUnitKnM2 = 1.65,
				Notes = "Bê tông khí chưng áp AAC 200mm + vữa mỏng ~ 1.65 kN/m2.",
				Aliases = new string[3] { "gach_nhe_200", "tuong_aac_200", "alc_200" }
			},
			new WallLoadPreset
			{
				Key = "drywall",
				DisplayName = "Vách thạch cao / Tấm nhẹ khung xương",
				ThicknessM = 0.1,
				QUnitKnM2 = 0.45,
				Notes = "Vách nhẹ thạch cao / cemboard 2 mặt ~ 0.45 kN/m2.",
				Aliases = new string[4] { "thach_cao", "vach_nhe", "gypsum", "cemboard" }
			},
			new WallLoadPreset
			{
				Key = "parapet_110",
				DisplayName = "Tường lan can / Tường mái 110mm (H mặc định 1.1m)",
				ThicknessM = 0.11,
				QUnitKnM2 = 2.35,
				DefaultHeightM = 1.1,
				Notes = "Tường xây 110mm trát 2 mặt chiều cao mặc định 1.1m (2.35 kN/m2).",
				Aliases = new string[4] { "parapet", "tuong_thu_hoi", "tuong_mai_110", "tuong_ban_cong" }
			},
			new WallLoadPreset
			{
				Key = "glass_facade",
				DisplayName = "Vách kính mặt dựng / Cửa kính lớn",
				ThicknessM = 0.05,
				QUnitKnM2 = 0.65,
				Notes = "Hệ vách kính cường lực + khung nhôm ~ 0.65 kN/m2.",
				Aliases = new string[4] { "vach_kinh", "curtain_wall", "mat_dung_kinh", "kinh" }
			},
			new WallLoadPreset
			{
				Key = "railing_metal",
				DisplayName = "Lan can sắt / Kính ban công (tải rải trực tiếp)",
				ThicknessM = 0.05,
				QUnitKnM2 = 0.5,
				DefaultHeightM = 1.0,
				IsDirectLineLoad = true,
				Notes = "Lan can sắt/inox/kính ban công lấy trực tiếp 0.50 kN/m theo chiều dài.",
				Aliases = new string[4] { "lan_can", "railing", "lan_can_sat", "lan_can_kinh" }
			}
		};
	}

	internal static bool qI8LfM6dGdVlOW8Sa5PY()
	{
		return zKq0Sm6dBZOKBVEkgM8P == null;
	}
}
