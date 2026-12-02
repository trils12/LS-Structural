using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Selection.ColorManager;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Panel = "Select", Name = "ColorManager", Text = "Quản lý màu", Tooltip = "Quản lý gán màu cho đối tượng theo category và parameter")]
public class ColorManagerCommand : IExternalCommand
{
	private static ColorManagerWindow jtwUJN6gjTu;

	internal static object z6Qmi2wRfby7CjSxYKmt;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIApplication application = externalCommandData_0.Application;
			if (jtwUJN6gjTu == null || !jtwUJN6gjTu.IsLoaded)
			{
				ColorManagerHandler colorManagerHandler2 = new ColorManagerHandler();
				ExternalEvent KmXZzxriHGo = ExternalEvent.Create(colorManagerHandler2);
				jtwUJN6gjTu = new ColorManagerWindow(application, colorManagerHandler2, KmXZzxriHGo)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				WindowOwnerHelper.SetRevitOwner(jtwUJN6gjTu, application);
				jtwUJN6gjTu.Closed += (object? sender, EventArgs e) =>
				{
					jtwUJN6gjTu = null;
					KmXZzxriHGo?.Dispose();
				};
				jtwUJN6gjTu.Show();
				return Result.Succeeded;
			}
			jtwUJN6gjTu.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool f00GG3wRItUq8XCk1xJ1()
	{
		return z6Qmi2wRfby7CjSxYKmt == null;
	}
}
