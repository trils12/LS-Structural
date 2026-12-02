using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Management.SubcategoryPainter.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class SubcategoryPainterCommand : IExternalCommand
{
	private static SubcategoryPainterWindow FVxLGlUtVbY;

	internal static object CsQ3mHwSYaXGRSfQAH4k;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIDocument uIDocument = externalCommandData_0?.Application.ActiveUIDocument;
			if (uIDocument == null || uIDocument.Document == null)
			{
				string_0 = "Chưa mở project Revit nào.";
				return Result.Cancelled;
			}
			if (!uIDocument.Document.IsFamilyDocument)
			{
				if (FVxLGlUtVbY != null && FVxLGlUtVbY.IsLoaded)
				{
					FVxLGlUtVbY.Activate();
				}
				else
				{
					FVxLGlUtVbY = new SubcategoryPainterWindow();
					FVxLGlUtVbY.Closed += (object? sender, EventArgs e) =>
					{
						FVxLGlUtVbY = null;
					};
					FVxLGlUtVbY.Show();
				}
				return Result.Succeeded;
			}
			TaskDialog.Show("HT-Structural", "Lệnh này chạy trong project, không chạy trong Family Editor.");
			return Result.Cancelled;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool hlweMMwSd35ckJxIgLhR()
	{
		return CsQ3mHwSYaXGRSfQAH4k == null;
	}
}
