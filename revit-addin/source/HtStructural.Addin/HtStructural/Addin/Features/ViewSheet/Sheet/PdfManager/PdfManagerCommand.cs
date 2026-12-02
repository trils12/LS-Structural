using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.PdfManager;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "PdfManager", Text = "Xuat & Gop\nPDF", Tooltip = "Xuat ban ve ra PDF, quan ly sap xep gop file va tao Bookmark tu dong theo ten va so hieu sheet.", Panel = "Ban Ve", Order = 95)]
public class PdfManagerCommand : IExternalCommand
{
	private static object LG4mSww0mOJfGiR57fNU;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIApplication application = externalCommandData_0.Application;
				UIDocument activeUIDocument = application.ActiveUIDocument;
				if (activeUIDocument != null)
				{
					Document document = activeUIDocument.Document;
					if (!PdfExportSupport.IsSupported(document))
					{
						TaskDialog.Show("HT Structural - PDF Manager", "Chuc nang xuat PDF truc tiep chi duoc ho tro tu phien ban Revit 2022 tro len.\nPhien ban hien tai cua ban la Revit " + document.Application.VersionNumber + " chua duoc ho tro.");
						return Result.Cancelled;
					}
					new PdfManagerWindow(application).ShowDialog();
					return Result.Succeeded;
				}
				string_0 = "Khong tim thay tai lieu Revit active.";
				return Result.Failed;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool RPkTjKw0jRLJ7SPkBu30()
	{
		return LG4mSww0mOJfGiR57fNU == null;
	}
}
