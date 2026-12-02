using System;
using System.Diagnostics;
using System.Windows.Interop;
using HtStructural.Addin.Features.Estimation.Quantity;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "JoinCauKien", Text = "Join Cấu Kiện", Tooltip = "Công cụ Auto Join/Switch Join Geometry cho Revit.", Panel = "Du Toan", Order = 50)]
public class JoinCauKienCommand : IExternalCommand
{
	internal static object eTaOYaw3SqvIDfhA3Q2V;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			JoinCaukienWindow sBDynKhCOPOAdgdwY87 = new JoinCaukienWindow(externalCommandData_0.Application);
			new WindowInteropHelper(sBDynKhCOPOAdgdwY87).Owner = Process.GetCurrentProcess().MainWindowHandle;
			sBDynKhCOPOAdgdwY87.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = $"{ex.GetType().Name}: {ex.Message}\n{ex.StackTrace}";
			return Result.Failed;
		}
	}

	internal static bool JT9D1gw3W6Si3FQkmcT0()
	{
		return eTaOYaw3SqvIDfhA3Q2V == null;
	}
}
