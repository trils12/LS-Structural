using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToRevit;

[Transaction(TransactionMode.Manual)]
public class CadToRevitCommand : IExternalCommand
{
	private static CadToRevitWindow kuXch9ng4ek;

	internal static object sUict4rVHUUmj42iVeav;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIApplication application = externalCommandData_0.Application;
			_ = application.ActiveUIDocument.Document;
			if (kuXch9ng4ek == null || !kuXch9ng4ek.IsLoaded)
			{
				kuXch9ng4ek = new CadToRevitWindow(new CadToRevitViewModel(application));
				new WindowInteropHelper(kuXch9ng4ek).Owner = Process.GetCurrentProcess().MainWindowHandle;
				kuXch9ng4ek.Show();
			}
			else
			{
				kuXch9ng4ek.Focus();
			}
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool QNXO3LrVUiMU9RKyYQZD()
	{
		return sUict4rVHUUmj42iVeav == null;
	}
}
