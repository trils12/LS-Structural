using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ChuyenViKetCau.UI;

[Regeneration(RegenerationOption.Manual)]
[Transaction(TransactionMode.Manual)]
public class ChuyenViKetCauCommand : IExternalCommand
{
	internal static object fxBF806XJmCoaFxPAUOq;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			TaskDialog taskDialog = new TaskDialog("Kiểm tra chuyển vị");
			taskDialog.MainInstruction = "Lựa chọn nguồn dữ liệu phân tích";
			taskDialog.MainContent = "Sử dụng dữ liệu nội lực và chuyển vị từ phần mềm nào?";
			taskDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink1, "Trích xuất từ ETABS");
			taskDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink2, "Trích xuất từ Robot Structural Analysis");
			TaskDialogResult taskDialogResult = taskDialog.Show();
			if (taskDialogResult == TaskDialogResult.CommandLink1 || taskDialogResult == TaskDialogResult.CommandLink2)
			{
				bool bool_ = taskDialogResult == TaskDialogResult.CommandLink1;
				ekcjlSMecye(bool_);
				return Result.Succeeded;
			}
			return Result.Cancelled;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi: " + ex.Message + "\n\n" + ex.StackTrace, "CheckDisplacement Error", MessageBoxButton.OK, MessageBoxImage.Hand);
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	private void ekcjlSMecye(bool bool_0)
	{
		new MainWindow(new ChuyenViKetCauViewModel(new DisplacementCheckConfig(), bool_0)).ShowDialog();
	}

	internal static bool M29GkM6XDL9PdFflL0AN()
	{
		return fxBF806XJmCoaFxPAUOq == null;
	}
}
