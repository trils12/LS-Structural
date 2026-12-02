using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Column.McnCot;

[Transaction(TransactionMode.Manual)]
public class AutoDimRebarMcnColumnCommand : IExternalCommand
{
	internal static object YWhFmlwkl4nJ4LPLVtP5;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			AutoDimRebarMcnColumnViewModel autoDimRebarMcnColumnViewModel2 = new AutoDimRebarMcnColumnViewModel(externalCommandData_0.Application.ActiveUIDocument);
			AutoDimRebarMcnColumnWindow autoDimRebarMcnColumnWindow = new AutoDimRebarMcnColumnWindow(autoDimRebarMcnColumnViewModel2);
			new WindowInteropHelper(autoDimRebarMcnColumnWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
			if (autoDimRebarMcnColumnViewModel2.HasExternalEvent)
			{
				autoDimRebarMcnColumnWindow.Show();
			}
			else
			{
				autoDimRebarMcnColumnWindow.ShowDialog();
			}
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool wSDBIGwkM8xrnqkkBe0W()
	{
		return YWhFmlwkl4nJ4LPLVtP5 == null;
	}
}
