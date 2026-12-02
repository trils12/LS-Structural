using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.Beam.RoofPurlins;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "ModelVietnameseRoofPurlins", Text = "Xà Gồ Mái", Tooltip = "Dựng hệ xà gồ, cầu phong, li tô 2-3 lớp cho mái Thái, mái Nhật.", Panel = "Model", Order = 25)]
[Transaction(TransactionMode.Manual)]
public class ModelVietnameseRoofPurlinsCommand : IExternalCommand
{
	internal static object hF2LdywDPrFpkmO8L3Z6;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIApplication uIApplication = externalCommandData_0?.Application;
				VietnameseRoofPurlinsWindow vietnameseRoofPurlinsWindow = new VietnameseRoofPurlinsWindow(uIApplication?.ActiveUIDocument)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				if (uIApplication != null)
				{
					WindowOwnerHelper.SetRevitOwner(vietnameseRoofPurlinsWindow, uIApplication);
					vietnameseRoofPurlinsWindow.Topmost = true;
					vietnameseRoofPurlinsWindow.ShowActivated = true;
					vietnameseRoofPurlinsWindow.Activate();
					vietnameseRoofPurlinsWindow.ShowDialog();
				}
				else
				{
					WindowOwnerHelper.XIAnpcgOwgV(vietnameseRoofPurlinsWindow, uIApplication);
				}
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

	internal static bool tfPBpLwDR4X8YmI5Gm5o()
	{
		return hF2LdywDPrFpkmO8L3Z6 == null;
	}
}
