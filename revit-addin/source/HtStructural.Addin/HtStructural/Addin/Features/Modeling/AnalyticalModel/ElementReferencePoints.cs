using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class ElementReferencePoints
{
	[CompilerGenerated]
	private Element KIUnP4Hb17d;

	[CompilerGenerated]
	private List<FaceReferencePoint> yl7nPo6Gu04 = new List<FaceReferencePoint>();

	internal static object wBVUpmh4p99dtJUAQPUq;

	public Element Element
	{
		[CompilerGenerated]
		get
		{
			return KIUnP4Hb17d;
		}
		[CompilerGenerated]
		set
		{
			KIUnP4Hb17d = value;
		}
	}

	public List<FaceReferencePoint> ReferenceAndPoints
	{
		[CompilerGenerated]
		get
		{
			return yl7nPo6Gu04;
		}
		[CompilerGenerated]
		set
		{
			yl7nPo6Gu04 = value;
		}
	}

	public ElementReferencePoints(GridReferenceInfo gridReferenceInfo_0)
	{
		XYZ endPoint = gridReferenceInfo_0.Line.GetEndPoint(0);
		XYZ normal = gridReferenceInfo_0.Direct.CrossProduct(XYZ.BasisZ);
		Reference reference = gridReferenceInfo_0.Reference;
		FaceReferencePoint item = new FaceReferencePoint
		{
			Reference = reference,
			Point = endPoint,
			Normal = normal
		};
		ReferenceAndPoints.Add(item);
		Element = gridReferenceInfo_0.Grid;
	}

	internal static bool fgQiMRh4tF0hw2dV5fVN()
	{
		return wBVUpmh4p99dtJUAQPUq == null;
	}
}
