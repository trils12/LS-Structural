using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Setup.About;

[Transaction(TransactionMode.Manual)]
public class AboutCommand : IExternalCommand
{
	internal static object sLSK6XwRgbyNMKeNFC4I;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			new AboutWindow().ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool WdgF3AwRaP3pq6jpyMtf()
	{
		return sLSK6XwRgbyNMKeNFC4I == null;
	}
}
