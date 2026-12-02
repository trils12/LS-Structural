using System;
using System.Diagnostics;
using System.Windows.Interop;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "AnalyticalWallLoad", Text = "Tải Tường", Tooltip = "Tự động tính và gán tải phân bố đều lên sơ đồ tính", Panel = "Analytical Model", Order = 20)]
public class AnalyticalWallLoadCommand : IExternalCommand
{
	internal static object F80jslQY2cM6igIZETOH;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				CsiApiAssemblyResolver.Dq7MaVQPbYH();
				UIDocument uIDocument = externalCommandData_0?.Application?.ActiveUIDocument;
				if (uIDocument != null)
				{
					AnalyticalWallLoadWindow analyticalWallLoadWindow2 = new AnalyticalWallLoadWindow(externalCommandData_0.Application, uIDocument);
					new WindowInteropHelper(analyticalWallLoadWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
					analyticalWallLoadWindow2.Show();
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
		return Result.Cancelled;
	}

	internal static bool oNeRCyQYfZQChyPZJLUA()
	{
		return F80jslQY2cM6igIZETOH == null;
	}
}
