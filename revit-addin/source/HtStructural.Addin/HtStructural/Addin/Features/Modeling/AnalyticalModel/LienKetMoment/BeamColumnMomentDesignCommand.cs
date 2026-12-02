using System;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

[RibbonCommandAttribute(Name = "BeamColumnMomentDesignCommand", Text = "Moment Cột-Dầm", Tooltip = "Kiểm toán liên kết moment Cột - Dầm (Mặt bích) theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 38)]
[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public sealed class BeamColumnMomentDesignCommand : IExternalCommand
{
	private static BeamColumnMomentDesignWindow G0HxrfnE6Xt;

	private static object DfZqBf6xdLNvbCWB7jnU;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (G0HxrfnE6Xt != null)
			{
				G0HxrfnE6Xt.Activate();
				return Result.Succeeded;
			}
			BeamColumnMomentDesignViewModel ybPtcKx6B9MyQFAkYdQP_ = new BeamColumnMomentDesignViewModel();
			BeamColumnMomentDesignExternalEventHandler beamColumnMomentDesignExternalEventHandler = new BeamColumnMomentDesignExternalEventHandler();
			ExternalEvent mhAbDv2GnHI = ExternalEvent.Create(beamColumnMomentDesignExternalEventHandler);
			try
			{
				G0HxrfnE6Xt = new BeamColumnMomentDesignWindow(ybPtcKx6B9MyQFAkYdQP_, mhAbDv2GnHI, beamColumnMomentDesignExternalEventHandler);
				new WindowInteropHelper(G0HxrfnE6Xt).Owner = externalCommandData_0.Application.MainWindowHandle;
				G0HxrfnE6Xt.Closed += (object? sender, EventArgs e) =>
				{
					mhAbDv2GnHI.Dispose();
					G0HxrfnE6Xt = null;
				};
				G0HxrfnE6Xt.Show();
			}
			catch
			{
				mhAbDv2GnHI.Dispose();
				G0HxrfnE6Xt = null;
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

	internal static bool NvAQGM6xpROe8k9fgKen()
	{
		return DfZqBf6xdLNvbCWB7jnU == null;
	}
}
