using System;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Windows;

namespace HtStructural.Addin.Features.Setup.Management;

[Transaction(TransactionMode.Manual)]
public class TabManagerCommand : IExternalCommand
{
	private static TabManagerWindow H4sUJfxEO0O;

	private static object HC9gZEwRtnJsLXHsOhCD;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (H4sUJfxEO0O == null || !H4sUJfxEO0O.IsLoaded)
			{
				H4sUJfxEO0O = new TabManagerWindow(externalCommandData_0.Application)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				new WindowInteropHelper(H4sUJfxEO0O).Owner = ComponentManager.ApplicationWindow;
				H4sUJfxEO0O.Show();
				return Result.Succeeded;
			}
			H4sUJfxEO0O.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool ihoEMnwRzqEgD3oaannL()
	{
		return HC9gZEwRtnJsLXHsOhCD == null;
	}
}
