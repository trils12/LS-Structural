using System;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "FixedBaseDesignCommand", Text = "Chân Cột Ngàm", Tooltip = "Kiểm toán chân cột ngàm I/H theo TCVN 5575:2024 & TCVN 5574:2018", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 37)]
public sealed class FixedBaseDesignCommand : IExternalCommand
{
	private static FixedBaseDesignWindow Eo4xIdh58x0;

	private static object miKNlD6jGfsrfm61Savr;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (Eo4xIdh58x0 == null)
			{
				FixedBaseDesignViewModel omEbD7imv61 = new FixedBaseDesignViewModel();
				FixedBaseRevitHandler handler = new FixedBaseRevitHandler
				{
					Report = (string text) =>
					{
						omEbD7imv61.Status = text;
					}
				};
				ExternalEvent ArRbDOc9jXh = ExternalEvent.Create(handler);
				try
				{
					Eo4xIdh58x0 = new FixedBaseDesignWindow(omEbD7imv61);
					new WindowInteropHelper(Eo4xIdh58x0).Owner = externalCommandData_0.Application.MainWindowHandle;
					Eo4xIdh58x0.Closed += (object? sender, EventArgs e) =>
					{
						ArRbDOc9jXh.Dispose();
						Eo4xIdh58x0 = null;
					};
					Eo4xIdh58x0.Show();
				}
				catch
				{
					ArRbDOc9jXh.Dispose();
					Eo4xIdh58x0 = null;
					omEbD7imv61.Dispose();
					throw;
				}
				return Result.Succeeded;
			}
			Eo4xIdh58x0.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool V7h1Rb6jhLVpPjWFOeW3()
	{
		return miKNlD6jGfsrfm61Savr == null;
	}
}
