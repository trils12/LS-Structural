using System;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.MergeAutoCAD.UI;

[Transaction(TransactionMode.ReadOnly)]
[Regeneration(RegenerationOption.Manual)]
public class MergeAutoCadCommand : IExternalCommand
{
	internal static object FHGThyw0A3A1NwoTdsUW;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			MergerWindow mergerWindow = new MergerWindow();
			nint mainWindowHandle = externalCommandData_0.Application.MainWindowHandle;
			new WindowInteropHelper(mergerWindow).Owner = mainWindowHandle;
			mergerWindow.ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool XiilX7w0Fng5RJde6G0W()
	{
		return FHGThyw0A3A1NwoTdsUW == null;
	}
}
