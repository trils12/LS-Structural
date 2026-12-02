using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

[Regeneration(RegenerationOption.Manual)]
[Transaction(TransactionMode.Manual)]
public sealed class HtSteelSpikeSilentCommand : IExternalCommand
{
	private static object lu2sx3QS1UW1KeQqhZvR;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		return HtSteelSpikeCommand.kypMsFRaWQI(externalCommandData_0, ref string_0, bool_0: false);
	}

	internal static bool x9Rj5yQS7EliRuNW7E8q()
	{
		return lu2sx3QS1UW1KeQqhZvR == null;
	}
}
