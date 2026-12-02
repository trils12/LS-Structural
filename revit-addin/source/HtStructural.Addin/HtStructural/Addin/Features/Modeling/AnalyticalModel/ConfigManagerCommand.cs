using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Utility.Config;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "ConfigManager", Text = "Quản lý Cấu hình", Tooltip = "Quản lý tập trung file cấu hình (Dầm, Cột, Móng, Vách) và Excel Import/Export.", Panel = "Rebar", Order = 80)]
[Transaction(TransactionMode.Manual)]
public class ConfigManagerCommand : IExternalCommand
{
	private static ConfigManagerWindow h1MeCgyJ5QQ;

	private static ExternalEvent dKTeCabbvQS;

	private static ConfigManagerHandler P4eeCKMuTYU;

	private static object IbFA0yQMS03rdEAoeMad;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIApplication application = externalCommandData_0.Application;
			if (h1MeCgyJ5QQ == null || !h1MeCgyJ5QQ.IsLoaded)
			{
				P4eeCKMuTYU = new ConfigManagerHandler();
				dKTeCabbvQS = ExternalEvent.Create(P4eeCKMuTYU);
				h1MeCgyJ5QQ = new ConfigManagerWindow(application, P4eeCKMuTYU, dKTeCabbvQS)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				WindowOwnerHelper.SetRevitOwner(h1MeCgyJ5QQ, application);
				h1MeCgyJ5QQ.Closed += (object? sender, EventArgs e) =>
				{
					h1MeCgyJ5QQ = null;
					dKTeCabbvQS?.Dispose();
					dKTeCabbvQS = null;
					P4eeCKMuTYU = null;
				};
				h1MeCgyJ5QQ.Show();
				return Result.Succeeded;
			}
			h1MeCgyJ5QQ.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool FZ80KpQMWSEq0xPESWro()
	{
		return IbFA0yQMS03rdEAoeMad == null;
	}
}
