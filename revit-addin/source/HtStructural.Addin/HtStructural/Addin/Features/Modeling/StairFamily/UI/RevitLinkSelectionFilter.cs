using System;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public sealed class RevitLinkSelectionFilter : ISelectionFilter
{
	private readonly Document RRsckzufAsS;

	internal static object RdNkRerUcytbhUmcCawb;

	public RevitLinkSelectionFilter(Document document_1)
	{
		RRsckzufAsS = document_1 ?? throw new ArgumentNullException("hostDocument");
	}

	public bool AllowElement(Element element_0)
	{
		return (element_0 as RevitLinkInstance)?.GetLinkDocument() != null;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		RevitLinkInstance obj = RRsckzufAsS.GetElement(reference_0.ElementId) as RevitLinkInstance;
		object obj2;
		object obj3;
		if (obj != null)
		{
			obj2 = obj.GetLinkDocument();
			if (obj2 != null)
			{
				obj3 = ((Document)obj2).GetElement(reference_0.LinkedElementId);
				goto IL_0023;
			}
		}
		else
		{
			obj2 = null;
		}
		obj3 = null;
		goto IL_0023;
		IL_0023:
		Element element = (Element)obj3;
		if (element is Stairs || element is StairsRun)
		{
			return true;
		}
		return element is StairsLanding;
	}

	internal static bool OUhc5vrUTVwbsYQkMpNW()
	{
		return RdNkRerUcytbhUmcCawb == null;
	}
}
