using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Management.Lookup;

[Transaction(TransactionMode.Manual)]
public class StructuralLookupCommand : IExternalCommand
{
	private static StructuralLookupWindow vKCLR8YV6Vm;

	private static object NsmtR5wywooKam8hyv3L;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (vKCLR8YV6Vm == null || !vKCLR8YV6Vm.IsLoaded)
			{
				vKCLR8YV6Vm = new StructuralLookupWindow();
				vKCLR8YV6Vm.Closed += (object? sender, EventArgs e) =>
				{
					vKCLR8YV6Vm = null;
				};
				vKCLR8YV6Vm.Show();
			}
			else
			{
				vKCLR8YV6Vm.Activate();
			}
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool AsTjMJwyQr6vJbPAbnba()
	{
		return NsmtR5wywooKam8hyv3L == null;
	}
}
