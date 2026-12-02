using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.Management;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "LicenseManager", Text = "Quản lý tài khoản", Tooltip = "Nhập thông tin người dùng, lấy mã máy và kích hoạt bằng key.", Panel = "General", Order = 5)]
public class LicenseManagerCommand : IExternalCommand
{
	private static object u4gpC1wRYqHeBo7c0Ech;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIApplication application = externalCommandData_0.Application;
			LicenseManagerWindow licenseManagerWindow = new LicenseManagerWindow(application);
			WindowOwnerHelper.SetRevitOwner(licenseManagerWindow, application);
			licenseManagerWindow.ShowDialog();
			LicenseCommandAvailability.zQcn3fGe0is();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool Et5eKNwRdoL1fPkKpVOK()
	{
		return u4gpC1wRYqHeBo7c0Ech == null;
	}
}
