using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "HtAnalysisCommand", Text = "HT-Analysis", Tooltip = "Phan tich FEM khung-san va doi chieu noi luc ETABS", Panel = "Revit - Etabs", Order = 30)]
[Transaction(TransactionMode.Manual)]
public class HtAnalysisCommand : IExternalCommand
{
	private static object AivBBG64TKMBX9gC33ni;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			if (externalCommandData_0?.Application?.ActiveUIDocument == null)
			{
				string_0 = "No active document.";
				return Result.Cancelled;
			}
			HtAnalysisSession.o34N1Sw9EPX(externalCommandData_0.Application);
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ((ex.InnerException != null) ? (ex.Message + " --> " + ex.InnerException.Message) : ex.Message);
			return Result.Failed;
		}
	}

	internal static bool uA3Dku643kO5VipYcveM()
	{
		return AivBBG64TKMBX9gC33ni == null;
	}
}
