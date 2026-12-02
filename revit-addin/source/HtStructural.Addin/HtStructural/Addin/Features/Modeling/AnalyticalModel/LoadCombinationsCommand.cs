using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Regeneration(RegenerationOption.Manual)]
[Transaction(TransactionMode.Manual)]
public class LoadCombinationsCommand : IExternalCommand
{
	private static object FFMYOc6QWT64rfuHSgPF;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		Document document = externalCommandData_0.Application.ActiveUIDocument.Document;
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			new LoadCombinationsWindow(document).ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool U4O5lM6Q8gFk3qXlSXnU()
	{
		return FFMYOc6QWT64rfuHSgPF == null;
	}
}
