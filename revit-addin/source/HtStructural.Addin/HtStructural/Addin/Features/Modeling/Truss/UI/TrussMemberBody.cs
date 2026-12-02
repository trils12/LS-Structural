using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public sealed class TrussMemberBody
{
	[CompilerGenerated]
	private int W0ZlPPRFo2A;

	[CompilerGenerated]
	private TrussMemberType YKllPRuyMqd;

	[CompilerGenerated]
	private string JIrlPJSs8cC;

	[CompilerGenerated]
	private string ggNlPDRc9QW;

	[CompilerGenerated]
	private double dHqlPb4eyyA;

	[CompilerGenerated]
	private TrussPoint2D wLVlPvORZma;

	[CompilerGenerated]
	private TrussPoint2D xsflPBNQ2JY;

	[CompilerGenerated]
	private TrussPoint2D KpjlPGJoIRQ;

	[CompilerGenerated]
	private TrussPoint2D OsZlPhf7hf6;

	[CompilerGenerated]
	private TrussPoint2D[] jTWlPwhP3Tl;

	[CompilerGenerated]
	private double J4RlPQSGOrP;

	[CompilerGenerated]
	private double ydulP6CdqTt;

	[CompilerGenerated]
	private double ALolPryfZN1;

	[CompilerGenerated]
	private double Wi1lPXXMhBT;

	[CompilerGenerated]
	private double vCWlP04r6hR;

	[CompilerGenerated]
	private double jpmlP2KaMdT;

	private static object DfYAc5Qhxr1IcQmpWCKp;

	public int MemberId
	{
		[CompilerGenerated]
		get
		{
			return W0ZlPPRFo2A;
		}
		[CompilerGenerated]
		set
		{
			W0ZlPPRFo2A = value;
		}
	}

	public TrussMemberType Type
	{
		[CompilerGenerated]
		get
		{
			return YKllPRuyMqd;
		}
		[CompilerGenerated]
		set
		{
			YKllPRuyMqd = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return JIrlPJSs8cC;
		}
		[CompilerGenerated]
		set
		{
			JIrlPJSs8cC = value;
		}
	}

	public string ProfileName
	{
		[CompilerGenerated]
		get
		{
			return ggNlPDRc9QW;
		}
		[CompilerGenerated]
		set
		{
			ggNlPDRc9QW = value;
		}
	}

	public double ProfileDepthMm
	{
		[CompilerGenerated]
		get
		{
			return dHqlPb4eyyA;
		}
		[CompilerGenerated]
		set
		{
			dHqlPb4eyyA = value;
		}
	}

	public TrussPoint2D CenterStart
	{
		[CompilerGenerated]
		get
		{
			return wLVlPvORZma;
		}
		[CompilerGenerated]
		set
		{
			wLVlPvORZma = value;
		}
	}

	public TrussPoint2D CenterEnd
	{
		[CompilerGenerated]
		get
		{
			return xsflPBNQ2JY;
		}
		[CompilerGenerated]
		set
		{
			xsflPBNQ2JY = value;
		}
	}

	public TrussPoint2D CutStart
	{
		[CompilerGenerated]
		get
		{
			return KpjlPGJoIRQ;
		}
		[CompilerGenerated]
		set
		{
			KpjlPGJoIRQ = value;
		}
	}

	public TrussPoint2D CutEnd
	{
		[CompilerGenerated]
		get
		{
			return OsZlPhf7hf6;
		}
		[CompilerGenerated]
		set
		{
			OsZlPhf7hf6 = value;
		}
	}

	public TrussPoint2D[] Corners
	{
		[CompilerGenerated]
		get
		{
			return jTWlPwhP3Tl;
		}
		[CompilerGenerated]
		set
		{
			jTWlPwhP3Tl = value;
		}
	}

	public double AngleDeg
	{
		[CompilerGenerated]
		get
		{
			return J4RlPQSGOrP;
		}
		[CompilerGenerated]
		set
		{
			J4RlPQSGOrP = value;
		}
	}

	public double GeomLengthMm
	{
		[CompilerGenerated]
		get
		{
			return ydulP6CdqTt;
		}
		[CompilerGenerated]
		set
		{
			ydulP6CdqTt = value;
		}
	}

	public double CutLengthMm
	{
		[CompilerGenerated]
		get
		{
			return ALolPryfZN1;
		}
		[CompilerGenerated]
		set
		{
			ALolPryfZN1 = value;
		}
	}

	public double SetbackStartMm
	{
		[CompilerGenerated]
		get
		{
			return Wi1lPXXMhBT;
		}
		[CompilerGenerated]
		set
		{
			Wi1lPXXMhBT = value;
		}
	}

	public double SetbackEndMm
	{
		[CompilerGenerated]
		get
		{
			return vCWlP04r6hR;
		}
		[CompilerGenerated]
		set
		{
			vCWlP04r6hR = value;
		}
	}

	public double ExtensionMm
	{
		[CompilerGenerated]
		get
		{
			return jpmlP2KaMdT;
		}
		[CompilerGenerated]
		set
		{
			jpmlP2KaMdT = value;
		}
	}

	public TrussPoint2D MidPoint => new TrussPoint2D((CutStart.X + CutEnd.X) / 2.0, (CutStart.Y + CutEnd.Y) / 2.0);

	internal static bool JbvSthQhmiKBLK56J8OB()
	{
		return DfYAc5Qhxr1IcQmpWCKp == null;
	}
}
