using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public sealed class GussetMemberStub
{
	[CompilerGenerated]
	private int SbQlRjfvRDo;

	[CompilerGenerated]
	private string xJ1lRNG21FJ;

	[CompilerGenerated]
	private string rTFlRcdSUZQ;

	[CompilerGenerated]
	private TrussMemberType iXclRT36La2;

	[CompilerGenerated]
	private double bS3lR3kdFNn;

	[CompilerGenerated]
	private double hUolRZKyrF8;

	[CompilerGenerated]
	private double ABalRPRkqxe;

	[CompilerGenerated]
	private double kB8lRRbabEK;

	[CompilerGenerated]
	private TrussPoint2D[] O7JlRJH2UuO;

	[CompilerGenerated]
	private TrussPoint2D HpelRDYAp5M;

	[CompilerGenerated]
	private TrussPoint2D UlulRbcLMb2;

	[CompilerGenerated]
	private string IvNlRvmdvLa;

	[CompilerGenerated]
	private double lCQlRB6mkos;

	[CompilerGenerated]
	private double qZLlRGYe1to;

	[CompilerGenerated]
	private double MVMlRhl26mC;

	[CompilerGenerated]
	private GussetChordAttachment F9RlRwpD84K;

	internal static object LWcoBrQhbpgxtiAl2fPe;

	public int MemberId
	{
		[CompilerGenerated]
		get
		{
			return SbQlRjfvRDo;
		}
		[CompilerGenerated]
		set
		{
			SbQlRjfvRDo = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return xJ1lRNG21FJ;
		}
		[CompilerGenerated]
		set
		{
			xJ1lRNG21FJ = value;
		}
	}

	public string ProfileName
	{
		[CompilerGenerated]
		get
		{
			return rTFlRcdSUZQ;
		}
		[CompilerGenerated]
		set
		{
			rTFlRcdSUZQ = value;
		}
	}

	public TrussMemberType Type
	{
		[CompilerGenerated]
		get
		{
			return iXclRT36La2;
		}
		[CompilerGenerated]
		set
		{
			iXclRT36La2 = value;
		}
	}

	public double AngleDeg
	{
		[CompilerGenerated]
		get
		{
			return bS3lR3kdFNn;
		}
		[CompilerGenerated]
		set
		{
			bS3lR3kdFNn = value;
		}
	}

	public double SetbackMm
	{
		[CompilerGenerated]
		get
		{
			return hUolRZKyrF8;
		}
		[CompilerGenerated]
		set
		{
			hUolRZKyrF8 = value;
		}
	}

	public double LapLengthMm
	{
		[CompilerGenerated]
		get
		{
			return ABalRPRkqxe;
		}
		[CompilerGenerated]
		set
		{
			ABalRPRkqxe = value;
		}
	}

	public double WeldContactLengthMm
	{
		[CompilerGenerated]
		get
		{
			return kB8lRRbabEK;
		}
		[CompilerGenerated]
		set
		{
			kB8lRRbabEK = value;
		}
	}

	public TrussPoint2D[] Corners
	{
		[CompilerGenerated]
		get
		{
			return O7JlRJH2UuO;
		}
		[CompilerGenerated]
		set
		{
			O7JlRJH2UuO = value;
		}
	}

	public TrussPoint2D AxisStart
	{
		[CompilerGenerated]
		get
		{
			return HpelRDYAp5M;
		}
		[CompilerGenerated]
		set
		{
			HpelRDYAp5M = value;
		}
	}

	public TrussPoint2D AxisEnd
	{
		[CompilerGenerated]
		get
		{
			return UlulRbcLMb2;
		}
		[CompilerGenerated]
		set
		{
			UlulRbcLMb2 = value;
		}
	}

	public string ProfileCategory
	{
		[CompilerGenerated]
		get
		{
			return IvNlRvmdvLa;
		}
		[CompilerGenerated]
		set
		{
			IvNlRvmdvLa = value;
		}
	}

	public double ProfileHeightMm
	{
		[CompilerGenerated]
		get
		{
			return lCQlRB6mkos;
		}
		[CompilerGenerated]
		set
		{
			lCQlRB6mkos = value;
		}
	}

	public double LegThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return qZLlRGYe1to;
		}
		[CompilerGenerated]
		set
		{
			qZLlRGYe1to = value;
		}
	}

	public double GapMm
	{
		[CompilerGenerated]
		get
		{
			return MVMlRhl26mC;
		}
		[CompilerGenerated]
		set
		{
			MVMlRhl26mC = value;
		}
	}

	public GussetChordAttachment Attachment
	{
		[CompilerGenerated]
		get
		{
			return F9RlRwpD84K;
		}
		[CompilerGenerated]
		set
		{
			F9RlRwpD84K = value;
		}
	}

	public bool IsDoubleAngle => string.Equals(ProfileCategory, "LL_DOUBLE_ANGLE", StringComparison.OrdinalIgnoreCase);

	internal static bool LU8eP5QhvSBvyI5GmjLB()
	{
		return LWcoBrQhbpgxtiAl2fPe == null;
	}
}
