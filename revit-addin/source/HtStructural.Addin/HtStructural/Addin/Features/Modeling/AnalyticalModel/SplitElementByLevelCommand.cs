using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.SplitByLevel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "SplitElementByLevel", Text = "Chia Cột/Vách Theo Tầng", Tooltip = "Chia cột và vách kết cấu tại ranh giới tầng, giữ nguyên cấu kiện gốc làm đoạn dưới cùng", Panel = "Model", Order = 15)]
[Transaction(TransactionMode.Manual)]
public class SplitElementByLevelCommand : IExternalCommand
{
	private static SplitByLevelWindow? jEeUTuj6KXn;

	internal static object E8UlkEwZM7N3Jd1sJ6UI;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			SplitByLevelDiagnosticLogger.lodlDmEikAl();
			try
			{
				UIApplication application = externalCommandData_0.Application;
				UIDocument uIDocument = application?.ActiveUIDocument;
				if (application == null || uIDocument == null)
				{
					string_0 = Strings.Common_Msg_NoDocOpen;
					return Result.Cancelled;
				}
				if (jEeUTuj6KXn == null || !jEeUTuj6KXn.IsLoaded)
				{
					SplitByLevelDiagnosticLogger.sIflD3Pcyx1("STEP", "Tao window (InitializeComponent + 2 ViewModel)");
					jEeUTuj6KXn = new SplitByLevelWindow(application);
					SplitByLevelDiagnosticLogger.sIflD3Pcyx1("STEP", "SetRevitOwner");
					WindowOwnerHelper.SetRevitOwner(jEeUTuj6KXn, application);
					jEeUTuj6KXn.Closed += (object? sender, EventArgs e) =>
					{
						jEeUTuj6KXn = null;
						LogHelper.fNHndsZyglE();
					};
					SplitByLevelDiagnosticLogger.sIflD3Pcyx1("STEP", "Show()");
					jEeUTuj6KXn.Show();
					SplitByLevelDiagnosticLogger.sIflD3Pcyx1("STEP", "Show() da tra ve - Execute ket thuc binh thuong");
					return Result.Succeeded;
				}
				jEeUTuj6KXn.Activate();
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				SplitByLevelDiagnosticLogger.BrBlDTbJ0pK("CAUGHT trong Execute", ex);
				LogHelper.dJPnYzDI6v1("SplitElementByLevelCommand: loi khi mo cua so", ex);
				string_0 = ex.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool md5OC2wZ9Md3OJBOUo07()
	{
		return E8UlkEwZM7N3Jd1sJ6UI == null;
	}
}
