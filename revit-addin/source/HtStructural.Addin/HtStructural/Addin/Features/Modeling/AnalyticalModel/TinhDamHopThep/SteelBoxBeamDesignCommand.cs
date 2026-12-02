using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamHopThep;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class SteelBoxBeamDesignCommand : IExternalCommand
{
	internal static object HCGWSP6TbQ7uXhUymrCD;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			new SteelBoxBeamDesignWindow(new SteelBoxBeamDesignViewModel(externalCommandData_0.Application.ActiveUIDocument)).Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool J5PaFW6TviLqqcExkVY7()
	{
		return HCGWSP6TbQ7uXhUymrCD == null;
	}
}
