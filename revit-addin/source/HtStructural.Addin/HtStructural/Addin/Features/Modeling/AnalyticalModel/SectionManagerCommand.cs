using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.Create;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SectionManager", Text = "Quản lý Tiết diện", Tooltip = "Quản lý và tạo danh sách tiết diện: Dầm, Cột, Móng, Sàn, Tường", Panel = "Create", Order = 1)]
public class SectionManagerCommand : IExternalCommand
{
	internal static object G1pX5vwZmDDXEEJZ1Acs;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIApplication uIApplication = externalCommandData_0?.Application;
			UIDocument uIDocument = uIApplication?.ActiveUIDocument;
			if (uIApplication != null && uIDocument != null)
			{
				SectionManagerWindow sectionManagerWindow = new SectionManagerWindow(uIApplication)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				WindowOwnerHelper.SetRevitOwner(sectionManagerWindow, uIApplication);
				sectionManagerWindow.ShowDialog();
				return Result.Succeeded;
			}
			string_0 = Strings.Common_Msg_NoDocOpen;
			return Result.Cancelled;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool MMs0tiwZjc68quCj4GQf()
	{
		return G1pX5vwZmDDXEEJZ1Acs == null;
	}
}
