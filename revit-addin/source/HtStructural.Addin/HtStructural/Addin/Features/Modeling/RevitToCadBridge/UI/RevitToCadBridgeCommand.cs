using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.UI;

[Transaction(TransactionMode.Manual)]
public sealed class RevitToCadBridgeCommand : IExternalCommand
{
	private static RevitToCadBridgeWindow NwKeGTearnd;

	private static RevitToCadBridgeViewModel SOkeG3ix2au;

	private static RevitToCadBridgeHandler C4jeGZY6q9h;

	private static ExternalEvent RHTeGPXQiCU;

	private static object iiyjxlQj6tWorK0c2dKf;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument uIDocument = ((externalCommandData_0 != null && externalCommandData_0.Application != null) ? externalCommandData_0.Application.ActiveUIDocument : null);
		Document document = uIDocument?.Document;
		if (document == null || document.IsFamilyDocument)
		{
			string_0 = "Vui lòng mở dự án kết cấu Revit (.rvt) trước khi đẩy mô hình 3D sang AutoCAD.";
			return Result.Cancelled;
		}
		try
		{
			if (NwKeGTearnd != null && NwKeGTearnd.IsLoaded)
			{
				if (SOkeG3ix2au != null && SOkeG3ix2au.IsIdle)
				{
					List<BridgeLevelItem> ilist_ = RevitToCadBridgeHandler.Wc0ebdPjtHe(document);
					List<long> ilist_2 = RevitToCadBridgeHandler.uZ1ebphAmfl(document, uIDocument);
					SOkeG3ix2au.lmXevw2vASZ(document.Title ?? "RevitProject", ilist_, ilist_2, bool_10: true);
					SOkeG3ix2au.VN7evGpRDkd();
				}
				NwKeGTearnd.Show();
				if (NwKeGTearnd.WindowState == WindowState.Minimized)
				{
					NwKeGTearnd.WindowState = WindowState.Normal;
				}
				NwKeGTearnd.Activate();
				return Result.Succeeded;
			}
			C4jeGZY6q9h = new RevitToCadBridgeHandler();
			RHTeGPXQiCU = ExternalEvent.Create(C4jeGZY6q9h);
			SOkeG3ix2au = new RevitToCadBridgeViewModel(C4jeGZY6q9h, RHTeGPXQiCU, document, uIDocument);
			NwKeGTearnd = new RevitToCadBridgeWindow(SOkeG3ix2au);
			new WindowInteropHelper(NwKeGTearnd).Owner = externalCommandData_0.Application.MainWindowHandle;
			C4jeGZY6q9h.ytTebosGNee(SOkeG3ix2au, NwKeGTearnd);
			NwKeGTearnd.Closed += (object? sender, EventArgs e) =>
			{
				try
				{
					RHTeGPXQiCU?.Dispose();
				}
				catch
				{
				}
				RHTeGPXQiCU = null;
				C4jeGZY6q9h = null;
				SOkeG3ix2au = null;
				NwKeGTearnd = null;
			};
			NwKeGTearnd.Show();
			SOkeG3ix2au.VN7evGpRDkd();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool NV8xmiQjroSW8xoh3abR()
	{
		return iiyjxlQj6tWorK0c2dKf == null;
	}
}
