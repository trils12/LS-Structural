using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Beam.RoofPurlins;

public class PurlinSegment
{
	[CompilerGenerated]
	private XYZ jYjlQLtvo2b;

	[CompilerGenerated]
	private XYZ xZplQCKMU7T;

	internal static object vXicjXQ6HGbDUv9qetXB;

	public XYZ Start
	{
		[CompilerGenerated]
		get
		{
			return jYjlQLtvo2b;
		}
		[CompilerGenerated]
		set
		{
			jYjlQLtvo2b = value;
		}
	}

	public XYZ End
	{
		[CompilerGenerated]
		get
		{
			return xZplQCKMU7T;
		}
		[CompilerGenerated]
		set
		{
			xZplQCKMU7T = value;
		}
	}

	public PurlinSegment(XYZ xyz_2, XYZ xyz_3)
	{
		Start = xyz_2;
		End = xyz_3;
	}

	internal static bool W18CrdQ6UD3obMd5LX9u()
	{
		return vXicjXQ6HGbDUv9qetXB == null;
	}
}
