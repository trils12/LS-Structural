using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Utility.AssignPartition;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "AssignPartitionFromHostMark", Text = "Gán Partition", Tooltip = "Gán Partition cho thép từ parameter Host Mark", Panel = "Rebar", Order = 102)]
[Transaction(TransactionMode.Manual)]
public class AssignPartitionFromHostMarkCommand : IExternalCommand
{
	internal static object qlHGUmwPpMuiHAMfhJM5;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				string_0 = Strings.Common_Msg_NoDocOpen;
				return Result.Cancelled;
			}
			AssignPartitionFromHostMarkWindow assignPartitionFromHostMarkWindow2 = new AssignPartitionFromHostMarkWindow(activeUIDocument)
			{
				WindowStartupLocation = WindowStartupLocation.CenterScreen
			};
			nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
			if (mainWindowHandle != IntPtr.Zero)
			{
				new WindowInteropHelper(assignPartitionFromHostMarkWindow2).Owner = mainWindowHandle;
			}
			assignPartitionFromHostMarkWindow2.ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool GwyUfjwPtDKnXwhv92ZU()
	{
		return qlHGUmwPpMuiHAMfhJM5 == null;
	}
}
