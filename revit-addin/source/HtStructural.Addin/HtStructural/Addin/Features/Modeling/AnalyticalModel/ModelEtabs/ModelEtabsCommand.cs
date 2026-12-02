using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class ModelEtabsCommand : IExternalCommand
{
	private static ModelEtabsWindow CTbmOSy3ZOk;

	private static object WPSxtA6hDqUiBWipBT0I;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			Document document = externalCommandData_0.Application.ActiveUIDocument.Document;
			if (CTbmOSy3ZOk == null || !CTbmOSy3ZOk.IsLoaded)
			{
				CTbmOSy3ZOk = new ModelEtabsWindow(document);
				CTbmOSy3ZOk.Closed += (object? sender, EventArgs e) =>
				{
					CTbmOSy3ZOk = null;
				};
				CTbmOSy3ZOk.Show();
				return Result.Succeeded;
			}
			CTbmOSy3ZOk.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool cOj22P6hbiEnOJ3Lh7c0()
	{
		return WPSxtA6hDqUiBWipBT0I == null;
	}
}
