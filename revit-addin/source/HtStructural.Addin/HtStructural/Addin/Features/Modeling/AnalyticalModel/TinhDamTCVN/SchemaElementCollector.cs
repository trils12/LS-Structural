using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class SchemaElementCollector
{
	internal static object IA1VbiwidTWQSSNHj50a;

	public static FilteredElementCollector VMAsPJPAQ7C(Document document_0, Guid guid_0)
	{
		if (document_0 == null)
		{
			throw new ArgumentNullException("doc");
		}
		ExtensibleStorageFilter filter = new ExtensibleStorageFilter(guid_0);
		return new FilteredElementCollector(document_0).WherePasses(filter);
	}

	public static ICollection<ElementId> J4LsPDxHspZ(Document document_0, Guid guid_0)
	{
		if (document_0 != null)
		{
			ExtensibleStorageFilter filter = new ExtensibleStorageFilter(guid_0);
			return new FilteredElementCollector(document_0).WherePasses(filter).ToElementIds();
		}
		return new List<ElementId>();
	}

	internal static bool pBPBwgwipBjAlHSCPdVE()
	{
		return IA1VbiwidTWQSSNHj50a == null;
	}
}
