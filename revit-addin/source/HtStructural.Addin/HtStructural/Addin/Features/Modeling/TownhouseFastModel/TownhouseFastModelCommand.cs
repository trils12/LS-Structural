#define TRACE
using System;
using System.Diagnostics;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Revit;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Views;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

[RibbonCommandAttribute(Name = "TownhouseFastModel", Text = "Dựng\nNhà Phố", Tooltip = "Dựng nhanh kết cấu nhà phố trên canvas, kiểm tra và đồng bộ vào Revit.", Panel = "Tạo Mới", Order = 20)]
[Transaction(TransactionMode.Manual)]
public sealed class TownhouseFastModelCommand : IExternalCommand
{
	private static ExternalEvent? f78lKUaOnQW;

	private static TownhouseRevitBridgeHandler? G1QlKLXH92y;

	private static TownhouseWorkspaceWindow? wfUlKCwPu0L;

	internal static object d2c7thQ0XHX0gMb8e5kB;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			if (wfUlKCwPu0L == null || !wfUlKCwPu0L.IsLoaded)
			{
				UIApplication application = externalCommandData_0.Application;
				Document document = application.ActiveUIDocument?.Document;
				TownhouseWorkspaceViewModel townhouseWorkspaceViewModel = new TownhouseWorkspaceViewModel();
				if (document != null)
				{
					try
					{
						RevitProjectCatalog yfOp0xMnUmm2hWK3ds8R_ = new RevitTypeCatalogReader().Fenl7RisjII(document);
						townhouseWorkspaceViewModel.RpQl0xi4qrw(yfOp0xMnUmm2hWK3ds8R_);
					}
					catch (Exception ex)
					{
						Trace.WriteLine("[TownhouseFastModel] Harvest Revit error: " + ex.Message);
					}
				}
				G1QlKLXH92y = new TownhouseRevitBridgeHandler(townhouseWorkspaceViewModel);
				f78lKUaOnQW = ExternalEvent.Create(G1QlKLXH92y);
				townhouseWorkspaceViewModel.SgCl0978f3J((TownhouseRevitRequestKind kind, TownhouseCommitSnapshot? snapshot) =>
				{
					if (G1QlKLXH92y != null && f78lKUaOnQW != null)
					{
						if (!G1QlKLXH92y.dfhlOnJrae6(kind, snapshot))
						{
							throw new InvalidOperationException("Đang có một yêu cầu Revit chưa xử lý.");
						}
						f78lKUaOnQW.Raise();
					}
				});
				TownhouseWorkspaceWindow townhouseWorkspaceWindow2 = new TownhouseWorkspaceWindow(townhouseWorkspaceViewModel);
				WindowOwnerHelper.SetRevitOwner(townhouseWorkspaceWindow2, application);
				townhouseWorkspaceWindow2.Closed += (object? sender, EventArgs e) =>
				{
					try
					{
						f78lKUaOnQW?.Dispose();
					}
					catch
					{
					}
					f78lKUaOnQW = null;
					G1QlKLXH92y = null;
					wfUlKCwPu0L = null;
				};
				wfUlKCwPu0L = townhouseWorkspaceWindow2;
				townhouseWorkspaceWindow2.Show();
				return Result.Succeeded;
			}
			wfUlKCwPu0L.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex2)
		{
			Trace.WriteLine($"[TownhouseFastModel] Error: {ex2}");
			string_0 = ex2.Message;
			Exception ex3 = ex2;
			while (ex3.InnerException != null)
			{
				ex3 = ex3.InnerException;
			}
			string text = ((ex3 != ex2) ? (ex2.Message + "\n\nNguyên nhân: " + ex3.Message) : ex2.Message);
			TaskDialog.Show("Dựng nhanh kết cấu", "Không thể mở workspace: " + text);
			return Result.Failed;
		}
	}

	internal static bool Ls1bEAQ00Wf8k62hi3GM()
	{
		return d2c7thQ0XHX0gMb8e5kB == null;
	}
}
