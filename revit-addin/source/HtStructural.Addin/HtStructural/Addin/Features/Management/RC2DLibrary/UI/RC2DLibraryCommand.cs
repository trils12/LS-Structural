using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

[RibbonCommandAttribute(Name = "Rc2DLibraryCommand", Text = "Thư viện RC 2D", Tooltip = "Sinh Family Detail Item từ gói thư viện RC 2D", Panel = "Thư viện", Order = 30)]
[Transaction(TransactionMode.Manual)]
public sealed class RC2DLibraryCommand : IExternalCommand
{
	private static RC2DLibraryWindow? sxrL0JhshQl;

	internal static object Hv4fcZw8oTU6bGJ35GEc;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				if (sxrL0JhshQl == null || !sxrL0JhshQl.IsLoaded)
				{
					UIApplication application = externalCommandData_0.Application;
					string string_1 = "";
					string familyTemplatePath = application.Application.FamilyTemplatePath;
					if (Directory.Exists(familyTemplatePath))
					{
						List<string> list = Directory.EnumerateFiles(familyTemplatePath, "Metric Detail Item.rft", SearchOption.AllDirectories).Take(2).ToList();
						if (list.Count == 1)
						{
							string_1 = list[0];
						}
					}
					RC2DLibraryHandler rC2DLibraryHandler = new RC2DLibraryHandler();
					ExternalEvent externalEvent_ = ExternalEvent.Create(rC2DLibraryHandler);
					RC2DLibraryViewModel model = new RC2DLibraryViewModel(rC2DLibraryHandler, externalEvent_, string_1);
					sxrL0JhshQl = new RC2DLibraryWindow(model);
					new WindowInteropHelper(sxrL0JhshQl).Owner = application.MainWindowHandle;
					sxrL0JhshQl.Closed += (object? sender, EventArgs e) =>
					{
						model.Dispose();
						sxrL0JhshQl = null;
					};
					sxrL0JhshQl.Show();
					return Result.Succeeded;
				}
				sxrL0JhshQl.Activate();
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

	internal static bool moofJSw8ktc87u23g7Kx()
	{
		return Hv4fcZw8oTU6bGJ35GEc == null;
	}
}
