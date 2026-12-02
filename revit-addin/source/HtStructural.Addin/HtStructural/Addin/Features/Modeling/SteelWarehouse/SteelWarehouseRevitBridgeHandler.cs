using System;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Application.Commit;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

internal sealed class SteelWarehouseRevitBridgeHandler : IExternalEventHandler
{
	private readonly SteelWarehouseWorkspaceViewModel bWdMyLSbl1o;

	private readonly Dispatcher OaBMyCX2lg6;

	private readonly object EJ1Myiu8Nhy = new object();

	private SteelWarehouseRevitRequestKind p7HMyewbHrI;

	private WarehouseRevitPayload? g5IMylssHNZ;

	internal static object AKj8VvQ1uqsLnG23nW2y;

	public SteelWarehouseRevitBridgeHandler(SteelWarehouseWorkspaceViewModel steelWarehouseWorkspaceViewModel_1)
	{
		bWdMyLSbl1o = steelWarehouseWorkspaceViewModel_1 ?? throw new ArgumentNullException("viewModel");
		OaBMyCX2lg6 = Dispatcher.CurrentDispatcher;
	}

	public bool h2yMyHBToKD(SteelWarehouseRevitRequestKind steelWarehouseRevitRequestKind_1, WarehouseRevitPayload warehouseRevitPayload_1)
	{
		if (warehouseRevitPayload_1 != null)
		{
			lock (EJ1Myiu8Nhy)
			{
				if (p7HMyewbHrI == SteelWarehouseRevitRequestKind.None)
				{
					p7HMyewbHrI = steelWarehouseRevitRequestKind_1;
					g5IMylssHNZ = warehouseRevitPayload_1;
					return true;
				}
				return false;
			}
		}
		throw new ArgumentNullException("payload");
	}

	public void Execute(UIApplication uiapplication_0)
	{
		SteelWarehouseRevitRequestKind steelWarehouseRevitRequestKind;
		WarehouseRevitPayload warehouseRevitPayload2;
		lock (EJ1Myiu8Nhy)
		{
			steelWarehouseRevitRequestKind = p7HMyewbHrI;
			warehouseRevitPayload2 = g5IMylssHNZ;
			p7HMyewbHrI = SteelWarehouseRevitRequestKind.None;
			g5IMylssHNZ = null;
		}
		if (steelWarehouseRevitRequestKind == SteelWarehouseRevitRequestKind.None || warehouseRevitPayload2 == null)
		{
			return;
		}
		try
		{
			Document document = uiapplication_0.ActiveUIDocument?.Document;
			if (document == null || document.IsFamilyDocument)
			{
				throw new InvalidOperationException("Hãy mở một Project Revit trước khi dựng nhà xưởng.");
			}
			switch (steelWarehouseRevitRequestKind)
			{
			default:
			{
				WarehouseCommitResult RV8DV3eF1uB = new WarehouseDrawingPackageGenerator().Generate(document, warehouseRevitPayload2);
				I7OMyUVWkSH(() =>
				{
					bWdMyLSbl1o.lY7M2DTOek5(RV8DV3eF1uB);
				});
				break;
			}
			case SteelWarehouseRevitRequestKind.Commit:
			{
				WarehouseCommitResult fwuDVN6DMcB = new WarehouseFrameCommitService().p6kMIko2JV1(document, warehouseRevitPayload2);
				I7OMyUVWkSH(() =>
				{
					bWdMyLSbl1o.lY7M2DTOek5(fwuDVN6DMcB);
				});
				break;
			}
			case SteelWarehouseRevitRequestKind.Preflight:
			{
				WarehousePreflightResult oh4DVxJT2vV = new WarehousePreflightService().VMOMyxPDj0M(document, warehouseRevitPayload2);
				I7OMyUVWkSH(() =>
				{
					bWdMyLSbl1o.exbM2JEofo1(oh4DVxJT2vV);
				});
				break;
			}
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception vOwDVREcFsT = ex2;
			I7OMyUVWkSH(() =>
			{
				bWdMyLSbl1o.iuHM2b3381A(vOwDVREcFsT.Message);
			});
		}
	}

	public string GetName()
	{
		return "HT Steel Warehouse Revit Bridge";
	}

	private void I7OMyUVWkSH(Action action_0)
	{
		OaBMyCX2lg6.BeginInvoke((Delegate)action_0, (DispatcherPriority)4, Array.Empty<object>());
	}

	internal static bool S87kXPQ11lmo43fgxEPW()
	{
		return AKj8VvQ1uqsLnG23nW2y == null;
	}
}
