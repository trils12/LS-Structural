using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public class MongBangStripInstance
{
	[CompilerGenerated]
	private List<long> bm4C4eo2eZ0 = new List<long>();

	[CompilerGenerated]
	private double xmRC4lgNhIH;

	[CompilerGenerated]
	private double wFJC4MoryuD;

	[CompilerGenerated]
	private double VEDC491WRnQ;

	[CompilerGenerated]
	private double f9MC4xMsXUx;

	[CompilerGenerated]
	private double IFEC4m1R9p7;

	[CompilerGenerated]
	private double kVZC4jMacL7;

	[CompilerGenerated]
	private double QWdC4N3dkKi;

	[CompilerGenerated]
	private double dh7C4ci7elH;

	[CompilerGenerated]
	private double gBUC4TbrPIw;

	[CompilerGenerated]
	private double L9xC431U4uu;

	[CompilerGenerated]
	private string W5hC4Zsx0Vr = string.Empty;

	internal static object D7AQSBwpralt2Y059qGP;

	public List<long> HostElementIds
	{
		[CompilerGenerated]
		get
		{
			return bm4C4eo2eZ0;
		}
		[CompilerGenerated]
		set
		{
			bm4C4eo2eZ0 = value;
		}
	}

	public long PrimaryHostId
	{
		get
		{
			if (HostElementIds == null || HostElementIds.Count <= 0)
			{
				return 0L;
			}
			return HostElementIds[0];
		}
	}

	public double StartWorldXMm
	{
		[CompilerGenerated]
		get
		{
			return xmRC4lgNhIH;
		}
		[CompilerGenerated]
		set
		{
			xmRC4lgNhIH = value;
		}
	}

	public double StartWorldYMm
	{
		[CompilerGenerated]
		get
		{
			return wFJC4MoryuD;
		}
		[CompilerGenerated]
		set
		{
			wFJC4MoryuD = value;
		}
	}

	public double EndWorldXMm
	{
		[CompilerGenerated]
		get
		{
			return VEDC491WRnQ;
		}
		[CompilerGenerated]
		set
		{
			VEDC491WRnQ = value;
		}
	}

	public double EndWorldYMm
	{
		[CompilerGenerated]
		get
		{
			return f9MC4xMsXUx;
		}
		[CompilerGenerated]
		set
		{
			f9MC4xMsXUx = value;
		}
	}

	public double Length
	{
		[CompilerGenerated]
		get
		{
			return IFEC4m1R9p7;
		}
		[CompilerGenerated]
		set
		{
			IFEC4m1R9p7 = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return kVZC4jMacL7;
		}
		[CompilerGenerated]
		set
		{
			kVZC4jMacL7 = value;
		}
	}

	public double BeamWidth
	{
		[CompilerGenerated]
		get
		{
			return QWdC4N3dkKi;
		}
		[CompilerGenerated]
		set
		{
			QWdC4N3dkKi = value;
		}
	}

	public double B1
	{
		[CompilerGenerated]
		get
		{
			return dh7C4ci7elH;
		}
		[CompilerGenerated]
		set
		{
			dh7C4ci7elH = value;
		}
	}

	public double B2
	{
		[CompilerGenerated]
		get
		{
			return gBUC4TbrPIw;
		}
		[CompilerGenerated]
		set
		{
			gBUC4TbrPIw = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return L9xC431U4uu;
		}
		[CompilerGenerated]
		set
		{
			L9xC431U4uu = value;
		}
	}

	public string AxisLabel
	{
		[CompilerGenerated]
		get
		{
			return W5hC4Zsx0Vr;
		}
		[CompilerGenerated]
		set
		{
			W5hC4Zsx0Vr = value;
		}
	}

	public static MongBangStripInstance OJgC4iQDVay(MongBangStripModel akwrFHC4PUYRcdoe76H6_0)
	{
		if (akwrFHC4PUYRcdoe76H6_0 == null)
		{
			return new MongBangStripInstance();
		}
		return new MongBangStripInstance
		{
			HostElementIds = ((akwrFHC4PUYRcdoe76H6_0.HostElementIds == null) ? new List<long>() : new List<long>(akwrFHC4PUYRcdoe76H6_0.HostElementIds)),
			StartWorldXMm = akwrFHC4PUYRcdoe76H6_0.StartWorldXMm,
			StartWorldYMm = akwrFHC4PUYRcdoe76H6_0.StartWorldYMm,
			EndWorldXMm = akwrFHC4PUYRcdoe76H6_0.EndWorldXMm,
			EndWorldYMm = akwrFHC4PUYRcdoe76H6_0.EndWorldYMm,
			Length = akwrFHC4PUYRcdoe76H6_0.Length,
			Width = akwrFHC4PUYRcdoe76H6_0.Width,
			BeamWidth = akwrFHC4PUYRcdoe76H6_0.BeamWidth,
			B1 = akwrFHC4PUYRcdoe76H6_0.B1,
			B2 = akwrFHC4PUYRcdoe76H6_0.B2,
			Height = akwrFHC4PUYRcdoe76H6_0.TotalHeight,
			AxisLabel = (akwrFHC4PUYRcdoe76H6_0.AxisLabel ?? string.Empty)
		};
	}

	internal static bool aSoIBKwpXRuScv1ODaYZ()
	{
		return D7AQSBwpralt2Y059qGP == null;
	}
}
