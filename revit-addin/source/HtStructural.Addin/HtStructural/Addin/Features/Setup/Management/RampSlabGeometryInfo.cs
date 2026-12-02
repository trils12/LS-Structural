using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Setup.Management;

public class RampSlabGeometryInfo
{
	[CompilerGenerated]
	private Face K0Vn1ZIAqjg;

	[CompilerGenerated]
	private XYZ jatn1PLPsCc;

	[CompilerGenerated]
	private XYZ QSNn1RgpPuA;

	[CompilerGenerated]
	private XYZ oCrn1JZ3563;

	[CompilerGenerated]
	private Plane UMPn1DB7HXg;

	[CompilerGenerated]
	private bool PiFn1bXEZQk;

	[CompilerGenerated]
	private XYZ dWpn1vhovKf;

	[CompilerGenerated]
	private XYZ QvRn1Bqk0Uk;

	[CompilerGenerated]
	private View afWn1GXe5u4;

	[CompilerGenerated]
	private List<Element> J2Rn1hWpAPG = new List<Element>();

	[CompilerGenerated]
	private List<Curve> Egcn1wt1IWJ = new List<Curve>();

	[CompilerGenerated]
	private List<Curve> HTLn1Q1EUVb = new List<Curve>();

	[CompilerGenerated]
	private List<XYZ> S5Zn165GwTe = new List<XYZ>();

	[CompilerGenerated]
	private double wLkn1rAtKHC;

	private static object yI4OP7hdDQ3yAtdkkhcP;

	public Face TopFace
	{
		[CompilerGenerated]
		get
		{
			return K0Vn1ZIAqjg;
		}
		[CompilerGenerated]
		set
		{
			K0Vn1ZIAqjg = value;
		}
	}

	public XYZ Normal
	{
		[CompilerGenerated]
		get
		{
			return jatn1PLPsCc;
		}
		[CompilerGenerated]
		set
		{
			jatn1PLPsCc = value;
		}
	}

	public XYZ LongDir
	{
		[CompilerGenerated]
		get
		{
			return QSNn1RgpPuA;
		}
		[CompilerGenerated]
		set
		{
			QSNn1RgpPuA = value;
		}
	}

	public XYZ TransDir
	{
		[CompilerGenerated]
		get
		{
			return oCrn1JZ3563;
		}
		[CompilerGenerated]
		set
		{
			oCrn1JZ3563 = value;
		}
	}

	public Plane CuttingPlane
	{
		[CompilerGenerated]
		get
		{
			return UMPn1DB7HXg;
		}
		[CompilerGenerated]
		set
		{
			UMPn1DB7HXg = value;
		}
	}

	public bool HasPickedSection
	{
		[CompilerGenerated]
		get
		{
			return PiFn1bXEZQk;
		}
		[CompilerGenerated]
		set
		{
			PiFn1bXEZQk = value;
		}
	}

	public XYZ PickedStartPoint
	{
		[CompilerGenerated]
		get
		{
			return dWpn1vhovKf;
		}
		[CompilerGenerated]
		set
		{
			dWpn1vhovKf = value;
		}
	}

	public XYZ PickedEndPoint
	{
		[CompilerGenerated]
		get
		{
			return QvRn1Bqk0Uk;
		}
		[CompilerGenerated]
		set
		{
			QvRn1Bqk0Uk = value;
		}
	}

	public View ActiveSectionView
	{
		[CompilerGenerated]
		get
		{
			return afWn1GXe5u4;
		}
		[CompilerGenerated]
		set
		{
			afWn1GXe5u4 = value;
		}
	}

	public List<Element> Supports
	{
		[CompilerGenerated]
		get
		{
			return J2Rn1hWpAPG;
		}
		[CompilerGenerated]
		set
		{
			J2Rn1hWpAPG = value;
		}
	}

	public List<Curve> TopPath
	{
		[CompilerGenerated]
		get
		{
			return Egcn1wt1IWJ;
		}
		[CompilerGenerated]
		set
		{
			Egcn1wt1IWJ = value;
		}
	}

	public List<Curve> BottomPath
	{
		[CompilerGenerated]
		get
		{
			return HTLn1Q1EUVb;
		}
		[CompilerGenerated]
		set
		{
			HTLn1Q1EUVb = value;
		}
	}

	public List<XYZ> Profile3DPoints
	{
		[CompilerGenerated]
		get
		{
			return S5Zn165GwTe;
		}
		[CompilerGenerated]
		set
		{
			S5Zn165GwTe = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return wLkn1rAtKHC;
		}
		[CompilerGenerated]
		set
		{
			wLkn1rAtKHC = value;
		}
	}

	internal static bool Ow8sT7hdbEgPYBOMdbM7()
	{
		return yI4OP7hdDQ3yAtdkkhcP == null;
	}
}
