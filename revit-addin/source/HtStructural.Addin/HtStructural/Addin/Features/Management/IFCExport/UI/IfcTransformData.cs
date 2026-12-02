using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

public class IfcTransformData
{
	[CompilerGenerated]
	private IfcVector3 yjGL6Z9DwUZ = new IfcVector3();

	[CompilerGenerated]
	private IfcVector3 zWiL6PONW5O = new IfcVector3();

	[CompilerGenerated]
	private IfcVector3 ECuL6RGjM1w = new IfcVector3();

	[CompilerGenerated]
	private IfcVector3 w0ZL6J005ss = new IfcVector3();

	private static object wCskj1wWAsjKrTQmGmga;

	public IfcVector3 Origin
	{
		[CompilerGenerated]
		get
		{
			return yjGL6Z9DwUZ;
		}
		[CompilerGenerated]
		set
		{
			yjGL6Z9DwUZ = value;
		}
	}

	public IfcVector3 BasisX
	{
		[CompilerGenerated]
		get
		{
			return zWiL6PONW5O;
		}
		[CompilerGenerated]
		set
		{
			zWiL6PONW5O = value;
		}
	}

	public IfcVector3 BasisY
	{
		[CompilerGenerated]
		get
		{
			return ECuL6RGjM1w;
		}
		[CompilerGenerated]
		set
		{
			ECuL6RGjM1w = value;
		}
	}

	public IfcVector3 BasisZ
	{
		[CompilerGenerated]
		get
		{
			return w0ZL6J005ss;
		}
		[CompilerGenerated]
		set
		{
			w0ZL6J005ss = value;
		}
	}

	public double RotationDegrees => Math.Atan2(BasisX.Y, BasisX.X) * 180.0 / Math.PI;

	internal static bool lR8MMiwWFmW7N5b8v0jV()
	{
		return wCskj1wWAsjKrTQmGmga == null;
	}
}
