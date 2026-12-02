using System;
using System.IO;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

internal static class Cad2dLinkFactory
{
	internal static object j2BCpXrs1hug4NKisxMV;

	public static ImportInstance Create(Document doc, object view, string cache)
	{
		using DWGImportOptions options = new DWGImportOptions
		{
			ThisViewOnly = true,
			Placement = ImportPlacement.Origin,
			Unit = ImportUnit.Millimeter,
			ColorMode = ImportColorMode.Preserved,
			VisibleLayersOnly = false
		};
		if (doc.Link(cache, options, (View)view, out var elementId))
		{
			if (!(doc.GetElement(elementId) is ImportInstance { IsLinked: not false } importInstance) || importInstance.OwnerViewId != ((Element)view).Id)
			{
				throw new InvalidOperationException("CAD link khong thuoc Drafting View yeu cau.");
			}
			return importInstance;
		}
		throw new InvalidOperationException("Revit tu choi Link CAD.");
	}

	public static void Validate(Document doc, CadViewMapping map)
	{
		if (map == null || string.IsNullOrEmpty(map.RevitViewUniqueId) || string.IsNullOrEmpty(map.InstanceUniqueId) || string.IsNullOrEmpty(map.LinkTypeUniqueId) || string.IsNullOrEmpty(map.CacheFile))
		{
			throw new InvalidOperationException("Mapping CAD2D thieu UniqueId / CacheFile.");
		}
		ViewDrafting viewDrafting = doc.GetElement(map.RevitViewUniqueId) as ViewDrafting;
		ImportInstance importInstance = doc.GetElement(map.InstanceUniqueId) as ImportInstance;
		CADLinkType cADLinkType = doc.GetElement(map.LinkTypeUniqueId) as CADLinkType;
		if (viewDrafting == null || importInstance == null || cADLinkType == null || !importInstance.IsLinked || importInstance.OwnerViewId != viewDrafting.Id || importInstance.GetTypeId() != cADLinkType.Id)
		{
			throw new InvalidOperationException("Mapping View / CAD Link bi mat hoac khong khop. Can sua mapping, khong tu tao lai.");
		}
		if (string.Equals(Path.GetFullPath(ModelPathUtils.ConvertModelPathToUserVisiblePath(cADLinkType.GetExternalFileReference().GetAbsolutePath())), Path.GetFullPath(map.CacheFile), StringComparison.OrdinalIgnoreCase))
		{
			if (string.IsNullOrEmpty(map.ViewportUniqueId) || !string.IsNullOrEmpty(map.SheetUniqueId))
			{
				if (!string.IsNullOrEmpty(map.ViewportUniqueId) && (!(doc.GetElement(map.ViewportUniqueId) is Viewport viewport) || viewport.ViewId != viewDrafting.Id || !(doc.GetElement(map.SheetUniqueId) is ViewSheet viewSheet) || viewport.SheetId != viewSheet.Id))
				{
					throw new InvalidOperationException("Mapping Viewport / Sheet da thay doi. Can kiem tra truoc sync.");
				}
				return;
			}
			throw new InvalidOperationException("Mapping CAD2D thieu SheetUniqueId cho Viewport.");
		}
		throw new InvalidOperationException("CAD Link da doi duong dan ben ngoai CAD2D.");
	}

	public static void OLOcILeHWrc(Document document_0, CadViewMapping cadViewMapping_0)
	{
		using LinkLoadResult linkLoadResult = ((CADLinkType)document_0.GetElement(cadViewMapping_0.LinkTypeUniqueId)).Reload();
		if (linkLoadResult == null || linkLoadResult.LoadResult != LinkLoadResultType.LinkLoaded)
		{
			throw new InvalidOperationException("Reload CAD that bai: " + ((linkLoadResult == null) ? "null" : linkLoadResult.LoadResult.ToString()));
		}
	}

	internal static bool cXuw2Drs7sv6d9qapRcR()
	{
		return j2BCpXrs1hug4NKisxMV == null;
	}
}
