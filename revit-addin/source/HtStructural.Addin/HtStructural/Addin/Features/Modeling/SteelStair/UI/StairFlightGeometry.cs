using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairFlightGeometry
{
	[CompilerGenerated]
	private int S5setMeVPxr;

	[CompilerGenerated]
	private int LWmet9Zrc0l;

	[CompilerGenerated]
	private bool g2xetxKSmbu;

	[CompilerGenerated]
	private int Mw8etmhoYc0;

	[CompilerGenerated]
	private int JepetjNZjPJ;

	[CompilerGenerated]
	private double YiAetNpGsAe;

	[CompilerGenerated]
	private double SOfetc8hvZt;

	[CompilerGenerated]
	private double nPQetTTZ1rX;

	[CompilerGenerated]
	private double F98et3D6Mah;

	[CompilerGenerated]
	private double z5uetZtlW0J;

	[CompilerGenerated]
	private double WPNetPNj304;

	[CompilerGenerated]
	private double jtSetROCTpc;

	[CompilerGenerated]
	private double RKVetJnUHXW;

	[CompilerGenerated]
	private double OmketDKF2Xw;

	[CompilerGenerated]
	private double yIbetbtw4p5;

	[CompilerGenerated]
	private int aA1etveDqRS;

	[CompilerGenerated]
	private int aHPetB2Q2i0;

	internal static object CjlxRpQJ3QaFiEBJRbGh;

	public int StoryIndex
	{
		[CompilerGenerated]
		get
		{
			return S5setMeVPxr;
		}
		[CompilerGenerated]
		set
		{
			S5setMeVPxr = value;
		}
	}

	public int FlightIndex
	{
		[CompilerGenerated]
		get
		{
			return LWmet9Zrc0l;
		}
		[CompilerGenerated]
		set
		{
			LWmet9Zrc0l = value;
		}
	}

	public bool StartsAtBaseFoot
	{
		[CompilerGenerated]
		get
		{
			return g2xetxKSmbu;
		}
		[CompilerGenerated]
		set
		{
			g2xetxKSmbu = value;
		}
	}

	public int RiserCount
	{
		[CompilerGenerated]
		get
		{
			return Mw8etmhoYc0;
		}
		[CompilerGenerated]
		set
		{
			Mw8etmhoYc0 = value;
		}
	}

	public int TreadCount
	{
		[CompilerGenerated]
		get
		{
			return JepetjNZjPJ;
		}
		[CompilerGenerated]
		set
		{
			JepetjNZjPJ = value;
		}
	}

	public double ActualRiserMm
	{
		[CompilerGenerated]
		get
		{
			return YiAetNpGsAe;
		}
		[CompilerGenerated]
		set
		{
			YiAetNpGsAe = value;
		}
	}

	public double ActualTreadMm
	{
		[CompilerGenerated]
		get
		{
			return SOfetc8hvZt;
		}
		[CompilerGenerated]
		set
		{
			SOfetc8hvZt = value;
		}
	}

	public double StartX
	{
		[CompilerGenerated]
		get
		{
			return nPQetTTZ1rX;
		}
		[CompilerGenerated]
		set
		{
			nPQetTTZ1rX = value;
		}
	}

	public double EndX
	{
		[CompilerGenerated]
		get
		{
			return F98et3D6Mah;
		}
		[CompilerGenerated]
		set
		{
			F98et3D6Mah = value;
		}
	}

	public double LaneMinY
	{
		[CompilerGenerated]
		get
		{
			return z5uetZtlW0J;
		}
		[CompilerGenerated]
		set
		{
			z5uetZtlW0J = value;
		}
	}

	public double LaneMaxY
	{
		[CompilerGenerated]
		get
		{
			return WPNetPNj304;
		}
		[CompilerGenerated]
		set
		{
			WPNetPNj304 = value;
		}
	}

	public double StringerYA
	{
		[CompilerGenerated]
		get
		{
			return jtSetROCTpc;
		}
		[CompilerGenerated]
		set
		{
			jtSetROCTpc = value;
		}
	}

	public double StringerYB
	{
		[CompilerGenerated]
		get
		{
			return RKVetJnUHXW;
		}
		[CompilerGenerated]
		set
		{
			RKVetJnUHXW = value;
		}
	}

	public double BottomZ
	{
		[CompilerGenerated]
		get
		{
			return OmketDKF2Xw;
		}
		[CompilerGenerated]
		set
		{
			OmketDKF2Xw = value;
		}
	}

	public double TopZ
	{
		[CompilerGenerated]
		get
		{
			return yIbetbtw4p5;
		}
		[CompilerGenerated]
		set
		{
			yIbetbtw4p5 = value;
		}
	}

	public int FromLandingIndex
	{
		[CompilerGenerated]
		get
		{
			return aA1etveDqRS;
		}
		[CompilerGenerated]
		set
		{
			aA1etveDqRS = value;
		}
	}

	public int ToLandingIndex
	{
		[CompilerGenerated]
		get
		{
			return aHPetB2Q2i0;
		}
		[CompilerGenerated]
		set
		{
			aHPetB2Q2i0 = value;
		}
	}

	public double Direction
	{
		get
		{
			if (!(EndX < StartX))
			{
				return 1.0;
			}
			return -1.0;
		}
	}

	internal static bool x5vH2eQJZHQxUNrqq9gV()
	{
		return CjlxRpQJ3QaFiEBJRbGh == null;
	}
}
