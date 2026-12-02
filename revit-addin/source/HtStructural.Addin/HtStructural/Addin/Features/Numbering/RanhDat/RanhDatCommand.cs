using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Numbering.RanhDat;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "Vẽ Ranh\nĐất", Text = "Vẽ Ranh Đất", Tooltip = "Dựng ranh giới đất từ danh sách tọa độ nhập tay hoặc copy từ Excel.")]
public class RanhDatCommand : IExternalCommand
{
	internal static object BK1R8owbERZMvQmg6Hur;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		try
		{
			qGlUB42vcv3("--- KHOI DONG CONG CU RANH DAT (MODELESS) ---");
			RanhDatWindow ranhDatWindow2 = new RanhDatWindow(new RanhDatViewModel(activeUIDocument));
			new WindowInteropHelper(ranhDatWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
			ranhDatWindow2.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			qGlUB42vcv3("Loi khi khoi dong cua so Modeless: " + ex.Message + "\nStacktrace: " + ex.StackTrace);
			TaskDialog.Show("Loi", "Co loi xay ra: " + ex.Message);
			return Result.Failed;
		}
	}

	private static void qGlUB42vcv3(string string_0)
	{
		try
		{
			string contents = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {string_0}\r\n";
			File.AppendAllText("f:\\00_HtCode\\RanhDat_Log.txt", contents, Encoding.UTF8);
		}
		catch
		{
		}
	}

	internal static bool TNxsXYwb4g1xv12qhLf1()
	{
		return BK1R8owbERZMvQmg6Hur == null;
	}
}
