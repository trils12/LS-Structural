using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.PierNumber;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class PierNumberingCommand : IExternalCommand
{
	internal static object napuPv6G4SZK7binO4TW;

	public static string Title => "Đánh số Pier";

	public static string Tooltip => "Đánh số tên Pier cho Vách trong ETABS đang chạy. Hỗ trợ gom nhóm theo tọa độ, đồng bộ Pier xuyên tầng.";

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				CsiApiAssemblyResolver.Dq7MaVQPbYH();
				PierNumberWindow pierNumberWindow2 = new PierNumberWindow();
				pierNumberWindow2.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				new WindowInteropHelper(pierNumberWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
				pierNumberWindow2.Show();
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

	internal static bool PYn0yR6Gouf85H5TkcBf()
	{
		return napuPv6G4SZK7binO4TW == null;
	}
}
