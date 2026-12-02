using System;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

[Regeneration(RegenerationOption.Manual)]
[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "BeamSplicePlateDesignCommand", Text = "Bản Bích\nDầm-Dầm", Tooltip = "Kiểm toán liên kết bản bích Dầm - Dầm (Nối kèo thép) theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 39)]
public sealed class BeamSplicePlateDesignCommand : IExternalCommand
{
	private static BeamSplicePlateDesignWindow pO7xJKJ43Oy;

	internal static object CHR6Z86MjYATPAAmE3hi;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (pO7xJKJ43Oy != null)
			{
				pO7xJKJ43Oy.Activate();
				return Result.Succeeded;
			}
			BeamSplicePlateDesignViewModel nH6nHZxR75l60O2KQe9U_ = new BeamSplicePlateDesignViewModel();
			BeamSplicePlateDesignExternalEventHandler beamSplicePlateDesignExternalEventHandler2 = new BeamSplicePlateDesignExternalEventHandler();
			ExternalEvent vpPbR2nB1GD = ExternalEvent.Create(beamSplicePlateDesignExternalEventHandler2);
			try
			{
				pO7xJKJ43Oy = new BeamSplicePlateDesignWindow(nH6nHZxR75l60O2KQe9U_, vpPbR2nB1GD, beamSplicePlateDesignExternalEventHandler2);
				new WindowInteropHelper(pO7xJKJ43Oy).Owner = externalCommandData_0.Application.MainWindowHandle;
				pO7xJKJ43Oy.Closed += (object? sender, EventArgs e) =>
				{
					vpPbR2nB1GD.Dispose();
					pO7xJKJ43Oy = null;
				};
				pO7xJKJ43Oy.Show();
			}
			catch
			{
				vpPbR2nB1GD.Dispose();
				pO7xJKJ43Oy = null;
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

	internal static bool e8CFtC6MNGgwsU2GAYZ5()
	{
		return CHR6Z86MjYATPAAmE3hi == null;
	}
}
