using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.HtTank.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
[RibbonCommandAttribute(Name = "HtTankWorkspaceCommand", Text = "HT Tank", Tooltip = "Triển khai bể nước ngầm và bể tự hoại: thông số, bản vẽ 2D, bảng thép, xuất Revit/DXF/CSV", Tab = "LSTool-3D", Panel = "Tank", Order = 50)]
public sealed class HtTankWorkspaceCommand : IExternalCommand
{
	internal static object vyGMtjQNFac06fRQpjrY;

	static HtTankWorkspaceCommand()
	{
		CsiAssemblyLoader.Initialize();
	}

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			new HtTankWorkspaceWindow(externalCommandData_0.Application).Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool SIextnQNYDG4Igxk9t0j()
	{
		return vyGMtjQNFac06fRQpjrY == null;
	}
}
