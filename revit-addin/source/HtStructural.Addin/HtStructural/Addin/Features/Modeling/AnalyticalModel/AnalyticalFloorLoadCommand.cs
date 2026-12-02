using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "AnalyticalFloorLoad", Text = "Tải Sàn", Tooltip = "Tự động thiết lập cấu tạo và gán tải phân bố đều lên sàn giải tích", Panel = "Analytical Model", Order = 21)]
public class AnalyticalFloorLoadCommand : IExternalCommand
{
	internal static object lXyeEY60pqP3egV7YI09;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				CsiApiAssemblyResolver.Dq7MaVQPbYH();
				if (externalCommandData_0?.Application?.ActiveUIDocument == null)
				{
					string_0 = Strings.Common_Msg_NoDocOpen;
					return Result.Cancelled;
				}
				AnalyticalFloorLoadWindow analyticalFloorLoadWindow = new AnalyticalFloorLoadWindow(externalCommandData_0.Application);
				new WindowInteropHelper(analyticalFloorLoadWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
				analyticalFloorLoadWindow.Show();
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

	internal static bool OtwEJP60tkyaOStifM57()
	{
		return lXyeEY60pqP3egV7YI09 == null;
	}
}
