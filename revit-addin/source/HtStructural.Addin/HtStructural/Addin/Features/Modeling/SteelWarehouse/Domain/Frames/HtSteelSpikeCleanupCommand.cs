using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public sealed class HtSteelSpikeCleanupCommand : IExternalCommand
{
	private static object iAogEdQSqLtq6kOTlIFN;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		Document document = externalCommandData_0.Application.ActiveUIDocument.Document;
		try
		{
			int num;
			int num2;
			int count;
			using (Transaction transaction = new Transaction(document, "HT Steel - Dọn spike"))
			{
				transaction.Start();
				HtSteelFailuresPreprocessor.WCAMHEVbJsJ(transaction);
				num = new HtSteelDirectShapeSync(document).DeleteAll("HTSTEEL-SPIKE");
				num2 = HtSteelModelStore.Delete(document, "HTSTEEL-SPIKE");
				List<ElementId> list = (from item in new FilteredElementCollector(document).OfClass(typeof(ViewSchedule))
					where item.Name == "HT Steel - Spike BOM (Framing)"
					select item.Id).ToList();
				count = list.Count;
				if (list.Count > 0)
				{
					document.Delete(list);
				}
				transaction.Commit();
			}
			string contents = string.Format(CultureInfo.InvariantCulture, "Đã xoá {0} DirectShape, {1} DataStorage, {2} schedule của spike.", num, num2, count);
			File.WriteAllText(Path.Combine(Path.GetTempPath(), "HtSteelSpike.log"), contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool K5jc8gQSgL6RQHlonB54()
	{
		return iAogEdQSqLtq6kOTlIFN == null;
	}
}
