using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.AnHienAnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "LoadVisibility", Text = "Ẩn/Hiện Tải", Tooltip = "Quản lý bật tắt hiển thị tải trọng trên mô hình sơ đồ tính", Panel = "Analytical Model", Order = 25)]
[Transaction(TransactionMode.Manual)]
public class LoadVisibilityCommand : IExternalCommand
{
	internal static object cPx95I60DqOOuUuxaYcn;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				if (externalCommandData_0?.Application?.ActiveUIDocument == null)
				{
					string_0 = Strings.Common_Msg_NoDocOpen;
					return Result.Cancelled;
				}
				LoadVisibilityWindow loadVisibilityWindow2 = new LoadVisibilityWindow(externalCommandData_0.Application);
				new WindowInteropHelper(loadVisibilityWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
				loadVisibilityWindow2.Show();
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool eN70gC60bHmL98U3ZKGU()
	{
		return cPx95I60DqOOuUuxaYcn == null;
	}
}
