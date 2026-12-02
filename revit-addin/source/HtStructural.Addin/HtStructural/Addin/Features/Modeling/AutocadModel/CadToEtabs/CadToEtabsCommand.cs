using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToEtabs;

[Transaction(TransactionMode.Manual)]
public class CadToEtabsCommand : IExternalCommand
{
	internal static object ljK1COrV5UmXOPdxiqcb;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		try
		{
			CadToEtabsWindow cadToEtabsWindow = new CadToEtabsWindow(new CadToEtabsViewModel(application));
			WindowOwnerHelper.SetRevitOwner(cadToEtabsWindow, application);
			cadToEtabsWindow.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool gXG55RrVurOZmJi0V7sA()
	{
		return ljK1COrV5UmXOPdxiqcb == null;
	}
}
