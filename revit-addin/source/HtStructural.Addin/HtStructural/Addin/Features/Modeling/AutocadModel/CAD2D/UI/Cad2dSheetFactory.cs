using System;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

internal static class Cad2dSheetFactory
{
	internal static object J5FLFSrsquSdHC2us5a5;

	public static ViewSheet IDMcIelDW9p(Document document_0, CadFrame cadFrame_0, CadSettings cadSettings_0)
	{
		if (string.IsNullOrEmpty(cadSettings_0.TargetSheetUniqueId))
		{
			if (!string.IsNullOrWhiteSpace(cadFrame_0.SheetNumber))
			{
				ViewSheet viewSheet = new FilteredElementCollector(document_0).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().FirstOrDefault((ViewSheet s) => s.SheetNumber.Equals(cadFrame_0.SheetNumber, StringComparison.OrdinalIgnoreCase));
				if (viewSheet == null)
				{
					if (cadSettings_0.AutoCreateSheet)
					{
						FamilySymbol familySymbol = (string.IsNullOrEmpty(cadSettings_0.TitleBlockUniqueId) ? null : (document_0.GetElement(cadSettings_0.TitleBlockUniqueId) as FamilySymbol));
						if (familySymbol == null || familySymbol.Category == null)
						{
							throw new InvalidOperationException("Chon Title Block hop le truoc khi tao Sheet.");
						}
						ViewSheet viewSheet2 = ViewSheet.Create(document_0, familySymbol.Id);
						viewSheet2.SheetNumber = cadFrame_0.SheetNumber;
						if (!string.IsNullOrWhiteSpace(cadFrame_0.SheetName))
						{
							viewSheet2.Name = cadFrame_0.SheetName;
						}
						return viewSheet2;
					}
					return null;
				}
				return viewSheet;
			}
			return null;
		}
		return (document_0.GetElement(cadSettings_0.TargetSheetUniqueId) as ViewSheet) ?? throw new InvalidOperationException("Sheet da chon khong con ton tai.");
	}

	internal static bool OQXTdHrsg1dVXFrHUcDw()
	{
		return J5FLFSrsquSdHC2us5a5 == null;
	}
}
