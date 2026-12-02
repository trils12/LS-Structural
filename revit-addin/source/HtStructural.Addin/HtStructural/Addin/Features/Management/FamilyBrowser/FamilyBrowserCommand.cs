using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Management.FamilyBrowser;

[Transaction(TransactionMode.Manual)]
public class FamilyBrowserCommand : IExternalCommand
{
	private static FamilyBrowserWindow ElWLvWxAiVh;

	private static object ayI7mswSbgndGeZjmi6S;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (ElWLvWxAiVh == null || !ElWLvWxAiVh.IsLoaded)
			{
				ElWLvWxAiVh = new FamilyBrowserWindow();
				ElWLvWxAiVh.Closed += (object? sender, EventArgs e) =>
				{
					ElWLvWxAiVh = null;
				};
				ElWLvWxAiVh.Show();
			}
			else
			{
				ElWLvWxAiVh.Activate();
			}
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool BlTxDSwSv8VhAXWE1scW()
	{
		return ayI7mswSbgndGeZjmi6S == null;
	}
}
