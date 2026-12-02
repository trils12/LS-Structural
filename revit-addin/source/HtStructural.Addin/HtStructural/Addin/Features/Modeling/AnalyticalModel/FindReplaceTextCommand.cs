using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Annotation.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "FindReplaceText", Text = "Find & Replace Text", Tooltip = "T\ufffdm ki?m v\ufffd thay th? van b?n trong t\ufffdi li?u hi?n t?i.", Panel = "Ti?n \ufffdch", Order = 70)]
[Transaction(TransactionMode.Manual)]
public class FindReplaceTextCommand : IExternalCommand
{
	private static object PGM6r3w3bKoDQXfNeiMC;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			if (externalCommandData_0.Application.ActiveUIDocument == null)
			{
				string_0 = "No active document.";
				return Result.Cancelled;
			}
			new FindAndReplaceTextWindow(externalCommandData_0.Application).ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool V3wIUtw3vO7wxLHe3NU2()
	{
		return PGM6r3w3bKoDQXfNeiMC == null;
	}
}
