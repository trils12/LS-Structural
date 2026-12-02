using System;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

[RibbonCommandAttribute(Name = "PinnedBaseDesignCommand", Text = "Chân Cột Khớp", Tooltip = "Kiểm toán chân cột khớp I/H theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 36)]
[Transaction(TransactionMode.Manual)]
public sealed class PinnedBaseDesignCommand : IExternalCommand
{
	private static PinnedBaseDesignWindow dH1xuT9cODT;

	internal static object vXOloZ6cLZMU1rThMeC7;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (dH1xuT9cODT != null)
			{
				dH1xuT9cODT.Activate();
				return Result.Succeeded;
			}
			PinnedBaseDesignViewModel aWbbvWmu9fP = new PinnedBaseDesignViewModel();
			PinnedBaseLoadConnectionHandler ALmbv887pmH = new PinnedBaseLoadConnectionHandler
			{
				Report = (string text) =>
				{
					aWbbvWmu9fP.Status = text;
				}
			};
			ExternalEvent Miwbv5u0Dq3 = ExternalEvent.Create(ALmbv887pmH);
			try
			{
				dH1xuT9cODT = new PinnedBaseDesignWindow(aWbbvWmu9fP, (PinnedBaseConnectionItem item) =>
				{
					if (ALmbv887pmH.PendingItem != null)
					{
						aWbbvWmu9fP.Status = "Đang chờ Revit xử lý yêu cầu trước.";
					}
					else
					{
						ALmbv887pmH.PendingItem = item;
						if (Miwbv5u0Dq3.Raise() != ExternalEventRequest.Accepted)
						{
							ALmbv887pmH.PendingItem = null;
							aWbbvWmu9fP.Status = "Revit chưa nhận yêu cầu, hãy thử lại.";
						}
					}
				});
				new WindowInteropHelper(dH1xuT9cODT).Owner = externalCommandData_0.Application.MainWindowHandle;
				dH1xuT9cODT.Closed += (object? sender, EventArgs e) =>
				{
					ALmbv887pmH.PendingItem = null;
					Miwbv5u0Dq3.Dispose();
					dH1xuT9cODT = null;
				};
				aWbbvWmu9fP.Add(new PinnedBaseDesignInput());
				dH1xuT9cODT.Show();
			}
			catch
			{
				Miwbv5u0Dq3.Dispose();
				dH1xuT9cODT = null;
				aWbbvWmu9fP.Dispose();
				throw;
			}
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool MshOCG6cCt01vP1MxgJF()
	{
		return vXOloZ6cLZMU1rThMeC7 == null;
	}
}
