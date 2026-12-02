using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.StripModeling;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Regeneration(RegenerationOption.Manual)]
[Transaction(TransactionMode.Manual)]
public class StripModelingCommand : IExternalCommand
{
	internal static object anaI2q6BgFVD5bQKcSo1;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			StripModelingWindow stripModelingWindow2 = new StripModelingWindow(new StripModelingViewModel(externalCommandData_0.Application.ActiveUIDocument.Document));
			new WindowInteropHelper(stripModelingWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
			stripModelingWindow2.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool eff1LF6Ba5oL8BRdJL0N()
	{
		return anaI2q6BgFVD5bQKcSo1 == null;
	}
}
