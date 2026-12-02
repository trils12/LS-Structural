using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Beam.DamCong;

public class CurvedBeamModel
{
	[CompilerGenerated]
	private Element EH9e9IrOwjv;

	[CompilerGenerated]
	private List<Element> dgme9ywG38r = new List<Element>();

	[CompilerGenerated]
	private List<Curve> utTe9SkKF5p = new List<Curve>();

	[CompilerGenerated]
	private string hJbe9WjZquy = "DC1";

	[CompilerGenerated]
	private double UDYe98vHxtb;

	[CompilerGenerated]
	private double Aqle95COkSn;

	[CompilerGenerated]
	private double bLce9ur5WNd;

	[CompilerGenerated]
	private double aZqe91bd3Hj;

	[CompilerGenerated]
	private Level tIRe97OlC4o;

	[CompilerGenerated]
	private double w4qe9OYfGJf = 25.0;

	[CompilerGenerated]
	private int Pv9e9qdvc5n = 3;

	[CompilerGenerated]
	private string jwie9gRAEJG = "D18";

	[CompilerGenerated]
	private int cLQe9aNicW0 = 3;

	[CompilerGenerated]
	private string gZve9K91hPT = "D18";

	[CompilerGenerated]
	private bool wmve9EN990D = true;

	[CompilerGenerated]
	private int K03e94RYpFl = 2;

	[CompilerGenerated]
	private string lT7e9oopMPd = "D12";

	[CompilerGenerated]
	private string c1ke9kc3R0G = "D8";

	[CompilerGenerated]
	private double WcTe9AnaQF8 = 100.0;

	[CompilerGenerated]
	private double LS6e9F3xRoP = 200.0;

	[CompilerGenerated]
	private double T9fe9YqnDJv = 0.25;

	[CompilerGenerated]
	private bool dPMe9d1hMOK;

	[CompilerGenerated]
	private bool QSne9pq4eRv;

	[CompilerGenerated]
	private double ncce9tlp7Sm = 400.0;

	[CompilerGenerated]
	private bool XAue9zDsZb3;

	[CompilerGenerated]
	private int HjtexVbqeZX;

	[CompilerGenerated]
	private string DQ7exn1cc0F = "D18";

	[CompilerGenerated]
	private double H7aexsin2Ul = 0.25;

	[CompilerGenerated]
	private bool uUPexHR0PaX;

	[CompilerGenerated]
	private double VcMexUykMN5 = 1500.0;

	[CompilerGenerated]
	private bool kIcexLrE5yp = true;

	[CompilerGenerated]
	private double gyPexCQWh5e = 300.0;

	[CompilerGenerated]
	private double o3dexiKXNNf = 300.0;

	[CompilerGenerated]
	private double WfgexetOXOK = 300.0;

	[CompilerGenerated]
	private double Ltuexl6LmdV = 300.0;

	[CompilerGenerated]
	private string jD3exMYZPsl = "DC1";

	[CompilerGenerated]
	private bool RSqex9dGJsG = true;

	[CompilerGenerated]
	private bool g97exx9L2ht = true;

	[CompilerGenerated]
	private bool UZnexmyqu0w;

	[CompilerGenerated]
	private bool rVkexjkJyxD;

	[CompilerGenerated]
	private Reference JCrexN3AwDv;

	[CompilerGenerated]
	private Reference zEXexcKFWaN;

	internal static object mIrlPbQ9aQ8cRHCMx73m;

	public Element BeamElement
	{
		[CompilerGenerated]
		get
		{
			return EH9e9IrOwjv;
		}
		[CompilerGenerated]
		set
		{
			EH9e9IrOwjv = value;
		}
	}

	public List<Element> BeamElements
	{
		[CompilerGenerated]
		get
		{
			return dgme9ywG38r;
		}
		[CompilerGenerated]
		set
		{
			dgme9ywG38r = value;
		}
	}

	public List<Curve> OrientedCurves
	{
		[CompilerGenerated]
		get
		{
			return utTe9SkKF5p;
		}
		[CompilerGenerated]
		set
		{
			utTe9SkKF5p = value;
		}
	}

	public string BeamMark
	{
		[CompilerGenerated]
		get
		{
			return hJbe9WjZquy;
		}
		[CompilerGenerated]
		set
		{
			hJbe9WjZquy = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return UDYe98vHxtb;
		}
		[CompilerGenerated]
		set
		{
			UDYe98vHxtb = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return Aqle95COkSn;
		}
		[CompilerGenerated]
		set
		{
			Aqle95COkSn = value;
		}
	}

	public double Length
	{
		[CompilerGenerated]
		get
		{
			return bLce9ur5WNd;
		}
		[CompilerGenerated]
		set
		{
			bLce9ur5WNd = value;
		}
	}

	public double Radius
	{
		[CompilerGenerated]
		get
		{
			return aZqe91bd3Hj;
		}
		[CompilerGenerated]
		set
		{
			aZqe91bd3Hj = value;
		}
	}

	public Level Level
	{
		[CompilerGenerated]
		get
		{
			return tIRe97OlC4o;
		}
		[CompilerGenerated]
		set
		{
			tIRe97OlC4o = value;
		}
	}

	public double Cover
	{
		[CompilerGenerated]
		get
		{
			return w4qe9OYfGJf;
		}
		[CompilerGenerated]
		set
		{
			w4qe9OYfGJf = value;
		}
	}

	public int TopCount
	{
		[CompilerGenerated]
		get
		{
			return Pv9e9qdvc5n;
		}
		[CompilerGenerated]
		set
		{
			Pv9e9qdvc5n = value;
		}
	}

	public string TopDiameter
	{
		[CompilerGenerated]
		get
		{
			return jwie9gRAEJG;
		}
		[CompilerGenerated]
		set
		{
			jwie9gRAEJG = value;
		}
	}

	public int BottomCount
	{
		[CompilerGenerated]
		get
		{
			return cLQe9aNicW0;
		}
		[CompilerGenerated]
		set
		{
			cLQe9aNicW0 = value;
		}
	}

	public string BottomDiameter
	{
		[CompilerGenerated]
		get
		{
			return gZve9K91hPT;
		}
		[CompilerGenerated]
		set
		{
			gZve9K91hPT = value;
		}
	}

	public bool CreateSideBars
	{
		[CompilerGenerated]
		get
		{
			return wmve9EN990D;
		}
		[CompilerGenerated]
		set
		{
			wmve9EN990D = value;
		}
	}

	public int SideCount
	{
		[CompilerGenerated]
		get
		{
			return K03e94RYpFl;
		}
		[CompilerGenerated]
		set
		{
			K03e94RYpFl = value;
		}
	}

	public string SideDiameter
	{
		[CompilerGenerated]
		get
		{
			return lT7e9oopMPd;
		}
		[CompilerGenerated]
		set
		{
			lT7e9oopMPd = value;
		}
	}

	public string StirrupDiameter
	{
		[CompilerGenerated]
		get
		{
			return c1ke9kc3R0G;
		}
		[CompilerGenerated]
		set
		{
			c1ke9kc3R0G = value;
		}
	}

	public double StirrupSpacingGoi
	{
		[CompilerGenerated]
		get
		{
			return WcTe9AnaQF8;
		}
		[CompilerGenerated]
		set
		{
			WcTe9AnaQF8 = value;
		}
	}

	public double StirrupSpacingNhip
	{
		[CompilerGenerated]
		get
		{
			return LS6e9F3xRoP;
		}
		[CompilerGenerated]
		set
		{
			LS6e9F3xRoP = value;
		}
	}

	public double StirrupZoneFactor
	{
		[CompilerGenerated]
		get
		{
			return T9fe9YqnDJv;
		}
		[CompilerGenerated]
		set
		{
			T9fe9YqnDJv = value;
		}
	}

	public bool IsStirrupUniform
	{
		[CompilerGenerated]
		get
		{
			return dPMe9d1hMOK;
		}
		[CompilerGenerated]
		set
		{
			dPMe9d1hMOK = value;
		}
	}

	public bool CreateSideStirrups
	{
		[CompilerGenerated]
		get
		{
			return QSne9pq4eRv;
		}
		[CompilerGenerated]
		set
		{
			QSne9pq4eRv = value;
		}
	}

	public double SideStirrupSpacing
	{
		[CompilerGenerated]
		get
		{
			return ncce9tlp7Sm;
		}
		[CompilerGenerated]
		set
		{
			ncce9tlp7Sm = value;
		}
	}

	public bool CreateTopExtraBars
	{
		[CompilerGenerated]
		get
		{
			return XAue9zDsZb3;
		}
		[CompilerGenerated]
		set
		{
			XAue9zDsZb3 = value;
		}
	}

	public int TopExtraCount
	{
		[CompilerGenerated]
		get
		{
			return HjtexVbqeZX;
		}
		[CompilerGenerated]
		set
		{
			HjtexVbqeZX = value;
		}
	}

	public string TopExtraDiameter
	{
		[CompilerGenerated]
		get
		{
			return DQ7exn1cc0F;
		}
		[CompilerGenerated]
		set
		{
			DQ7exn1cc0F = value;
		}
	}

	public double TopExtraLengthFactor
	{
		[CompilerGenerated]
		get
		{
			return H7aexsin2Ul;
		}
		[CompilerGenerated]
		set
		{
			H7aexsin2Ul = value;
		}
	}

	public bool UseCustomTopExtraLength
	{
		[CompilerGenerated]
		get
		{
			return uUPexHR0PaX;
		}
		[CompilerGenerated]
		set
		{
			uUPexHR0PaX = value;
		}
	}

	public double CustomTopExtraLength
	{
		[CompilerGenerated]
		get
		{
			return VcMexUykMN5;
		}
		[CompilerGenerated]
		set
		{
			VcMexUykMN5 = value;
		}
	}

	public bool UseAnchorageHook
	{
		[CompilerGenerated]
		get
		{
			return kIcexLrE5yp;
		}
		[CompilerGenerated]
		set
		{
			kIcexLrE5yp = value;
		}
	}

	public double AnchorageLengthTop
	{
		[CompilerGenerated]
		get
		{
			return gyPexCQWh5e;
		}
		[CompilerGenerated]
		set
		{
			gyPexCQWh5e = value;
		}
	}

	public double AnchorageLengthBottom
	{
		[CompilerGenerated]
		get
		{
			return o3dexiKXNNf;
		}
		[CompilerGenerated]
		set
		{
			o3dexiKXNNf = value;
		}
	}

	public double AnchorageExtensionTop
	{
		[CompilerGenerated]
		get
		{
			return WfgexetOXOK;
		}
		[CompilerGenerated]
		set
		{
			WfgexetOXOK = value;
		}
	}

	public double AnchorageExtensionBottom
	{
		[CompilerGenerated]
		get
		{
			return Ltuexl6LmdV;
		}
		[CompilerGenerated]
		set
		{
			Ltuexl6LmdV = value;
		}
	}

	public string Partition
	{
		[CompilerGenerated]
		get
		{
			return jD3exMYZPsl;
		}
		[CompilerGenerated]
		set
		{
			jD3exMYZPsl = value;
		}
	}

	public bool Enable3DViewOverrides
	{
		[CompilerGenerated]
		get
		{
			return RSqex9dGJsG;
		}
		[CompilerGenerated]
		set
		{
			RSqex9dGJsG = value;
		}
	}

	public bool EnableColorByDiameter
	{
		[CompilerGenerated]
		get
		{
			return g97exx9L2ht;
		}
		[CompilerGenerated]
		set
		{
			g97exx9L2ht = value;
		}
	}

	public bool InvertVector
	{
		[CompilerGenerated]
		get
		{
			return UZnexmyqu0w;
		}
		[CompilerGenerated]
		set
		{
			UZnexmyqu0w = value;
		}
	}

	public bool UseCustomEdges
	{
		[CompilerGenerated]
		get
		{
			return rVkexjkJyxD;
		}
		[CompilerGenerated]
		set
		{
			rVkexjkJyxD = value;
		}
	}

	public Reference CustomEdgeRef1
	{
		[CompilerGenerated]
		get
		{
			return JCrexN3AwDv;
		}
		[CompilerGenerated]
		set
		{
			JCrexN3AwDv = value;
		}
	}

	public Reference CustomEdgeRef2
	{
		[CompilerGenerated]
		get
		{
			return zEXexcKFWaN;
		}
		[CompilerGenerated]
		set
		{
			zEXexcKFWaN = value;
		}
	}

	internal static bool CGYU1DQ9KPfgLmyIFVox()
	{
		return mIrlPbQ9aQ8cRHCMx73m == null;
	}
}
